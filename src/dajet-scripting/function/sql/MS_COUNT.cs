using DaJet.Scripting.Model;
using DaJet.TypeSystem;
using System.Text;

namespace DaJet.Scripting
{
    internal sealed class MS_COUNT : Function
    {
        private const string FORMAT_TYPE = "COUNT(DISTINCT CASE WHEN {0} = {1} THEN {2} END)";
        private const string FORMAT_TREF_RREF = "COUNT(DISTINCT {0} + {1})";
        private const string FORMAT_TYPE_TREF_RREF = "COUNT(DISTINCT CASE WHEN {0} = 0x08 THEN {1} + {2} END)";
        public override DataType GetReturnType(in FunctionExpression node)
        {
            return DataType.Integer(); //TODO: COUNT_BIG -> DataType.Integer(8)
        }
        public override void Transpile(in SqlTranspiler statement, in FunctionExpression node, in StringBuilder script)
        {
            if (node.Token != Token.COUNT)
            {
                throw new InvalidOperationException($"[COUNT] Wrong SQL function name: {node.Name}.");
            }

            List<SyntaxNode> parameters = node.Parameters;

            if (parameters is null || parameters.Count == 0)
            {
                throw new InvalidOperationException("[COUNT] Parameter is missing.");
            }

            if (parameters.Count > 1)
            {
                throw new InvalidOperationException("[COUNT] Too many parameters.");
            }

            SyntaxNode parameter = node.Parameters[0];

            StarExpression star = parameter as StarExpression;

            if (node.Modifier == Token.DISTINCT)
            {
                if (star is not null)
                {
                    throw new InvalidOperationException("[COUNT] DISTINCT modifier is not allowed for star column.");
                }

                if (node.Over is not null)
                {
                    throw new InvalidOperationException("[COUNT] DISTINCT modifier is not allowed for OVER clause.");
                }
            }
            else if (star is not null)
            {
                script.Append("COUNT(*)"); return;
            }

            if (parameter is not ColumnReference column)
            {
                script.Append("COUNT").Append('(');

                if (node.Modifier == Token.DISTINCT)
                {
                    script.Append("DISTINCT ");
                }

                statement.Visit(in parameter, in script);

                script.Append(')');
            }
            else // Колонка таблицы, табличного выражения или общего табличного выражения
            {
                TranspileColumn(in column, (node.Modifier == Token.DISTINCT), in script);
            }

            if (node.Over is not null)
            {
                script.Append(' ');

                statement.Visit(node.Over, in script);
            }
        }

        /// <summary>
        /// Метод аналогичен <see cref="SelectTranspiler.Visit(in ColumnReference, in StringBuilder)"/>
        /// </summary>
        private static void TranspileColumn(in ColumnReference node, bool distinct, in StringBuilder script)
        {
            PropertyDefinition source = node.PrepareTranspilation();

            if (source is null)
            {
                throw new InvalidOperationException("[COUNT] Column parameter is not bound to data source.");
            }

            if (source.Columns.Count == 1)
            {
                TranspileSingleColumn(in source, distinct, in script);
            }
            else
            {
                TranspileUnionColumn(in source, distinct, in script);
            }
        }
        private static void TranspileSingleColumn(in PropertyDefinition source, bool distinct, in StringBuilder script)
        {
            ColumnDefinition column = source.GetColumnByPurpose(ColumnPurpose.Value);

            column ??= source.GetColumnByPurpose(ColumnPurpose.Binary); // На всякий случай: пока что не используется

            if (column is null)
            {
                throw new InvalidOperationException("[COUNT] Single column parameter is not bound to data source.");
            }

            script.Append("COUNT").Append('(');

            if (distinct)
            {
                script.Append("DISTINCT ");
            }

            script.Append(column.Name).Append(')');
        }
        private static void TranspileUnionColumn(in PropertyDefinition source, bool distinct, in StringBuilder script)
        {
            // Последовательность колонок гарантируется библиотекой DaJet.Metadata:
            // _TYPE - может отсутствовать, тогда используется только (_TRef + _RRef)
            // _L    - может отсутствовать, используется только в сочетании с _TYPE
            // _N    - может отсутствовать, используется только в сочетании с _TYPE
            // _T    - может отсутствовать, используется только в сочетании с _TYPE
            // _S    - может отсутствовать, используется только в сочетании с _TYPE
            // _TRef - может отсутствовать, тогда используется (_TYPE + _RRef)
            // _RRef - может отсутствовать, используется только в сочетании с (_TYPE + _RRef) или (_TRef + _RRef)

            if (!distinct)
            {
                ColumnDefinition column = source.GetColumnByPurpose(ColumnPurpose.Tag);

                column ??= source.GetColumnByPurpose(ColumnPurpose.TypeCode);

                if (column is null)
                {
                    throw new InvalidOperationException("[COUNT] Union column parameter is not bound to data source.");
                }

                script.Append("COUNT").Append('(').Append(column.Name).Append(')');

                return;
            }
            
            List<string> expressions = new();
            
            List<ColumnDefinition> columns = source.Columns;

            ColumnDefinition tag = null;
            ColumnDefinition tref = null;

            foreach (ColumnDefinition column in columns)
            {
                if (column.Purpose == ColumnPurpose.Tag)
                {
                    tag = column;
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, "0x01", "0x01"));
                }
                else if (column.Purpose == ColumnPurpose.Boolean)
                {
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, "0x02", column.Name));
                }
                else if (column.Purpose == ColumnPurpose.Numeric)
                {
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, "0x03", column.Name));
                }
                else if (column.Purpose == ColumnPurpose.DateTime)
                {
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, "0x04", column.Name));
                }
                else if (column.Purpose == ColumnPurpose.String)
                {
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, "0x05", column.Name));
                }
                else if (column.Purpose == ColumnPurpose.TypeCode)
                {
                    tref = column;
                }
                else if (column.Purpose == ColumnPurpose.Identity)
                {
                    if (tag is null)
                    {
                        expressions.Add(string.Format(FORMAT_TREF_RREF, tref.Name, column.Name));
                    }
                    else if (tref is null)
                    {
                        expressions.Add(string.Format(FORMAT_TYPE, tag.Name, "0x08", column.Name));
                    }
                    else
                    {
                        expressions.Add(string.Format(FORMAT_TYPE_TREF_RREF, tag.Name, tref.Name, column.Name));
                    }
                }
            }

            script.Append('(');
            script.Append(string.Join(" + ", expressions));
            script.Append(')');
        }
    }
}

//ВЫБРАТЬ КОЛИЧЕСТВО(РАЗЛИЧНЫЕ *) КАК COUNT ИЗ Справочник.Тестовый
//Ошибка синтаксиса (!)

//ВЫБРАТЬ КОЛИЧЕСТВО(РАЗЛИЧНЫЕ СоставнойПлюсСсылка) КАК COUNT ИЗ Справочник.Тестовый
//SELECT
//CAST((COUNT(DISTINCT CASE WHEN T1._Fld69_TYPE = 0x01 THEN 0x01 END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld69_TYPE = 0x02 THEN T1._Fld69_L END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld69_TYPE = 0x03 THEN T1._Fld69_N END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld69_TYPE = 0x04 THEN T1._Fld69_T END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld69_TYPE = 0x05 THEN T1._Fld69_S END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld69_TYPE = 0x08 THEN T1._Fld69_RRRef END)) AS NUMERIC(12))
//FROM dbo._Reference53 T1

//ВЫБРАТЬ КОЛИЧЕСТВО(РАЗЛИЧНЫЕ СоставнойТолькоСсылки) КАК COUNT ИЗ Справочник.Тестовый
//SELECT
//CAST((COUNT(DISTINCT CASE WHEN T1._Fld71_TYPE = 0x01 THEN 0x01 END) + COUNT(DISTINCT CASE WHEN T1._Fld71_TYPE = 0x08 THEN T1._Fld71_RTRef + T1._Fld71_RRRef END)) AS NUMERIC(12))
//FROM dbo._Reference53 T1

//ВЫБРАТЬ КОЛИЧЕСТВО(СоставнойТолькоСсылки) КАК COUNT ИЗ Справочник.Тестовый
//SELECT
//CAST(COUNT_BIG(T1._Fld71_TYPE) AS NUMERIC(12))
//FROM dbo._Reference53 T1

//ВЫБРАТЬ КОЛИЧЕСТВО(СоставнойПлюсСсылка) КАК COUNT ИЗ Справочник.Тестовый
//SELECT
//CAST(COUNT_BIG(T1._Fld69_TYPE) AS NUMERIC(12))
//FROM dbo._Reference53 T1

// ***

//ВЫБРАТЬ КОЛИЧЕСТВО(Регистратор) КАК COUNT ИЗ РегистрНакопления.РегистрНакопления1
//SELECT
//CAST(COUNT_BIG(T1._RecorderTRef) AS NUMERIC(12))
//FROM dbo._AccumRg74 T1

//ВЫБРАТЬ КОЛИЧЕСТВО(РАЗЛИЧНЫЕ Регистратор) КАК COUNT ИЗ РегистрНакопления.РегистрНакопления1
//SELECT
//CAST(COUNT(DISTINCT T1._RecorderTRef + T1._RecorderRRef) AS NUMERIC(12))
//FROM dbo._AccumRg74 T1