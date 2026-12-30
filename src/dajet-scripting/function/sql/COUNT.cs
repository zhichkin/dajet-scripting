using DaJet.Data;
using DaJet.Scripting.Model;
using DaJet.TypeSystem;
using System.Runtime.CompilerServices;
using System.Text;

namespace DaJet.Scripting
{
    internal sealed class COUNT : Function
    {
        private const string FORMAT_TYPE = "COUNT(DISTINCT CASE WHEN {0} = {1} THEN {2} END)";
        private const string FORMAT_TREF_RREF = "COUNT(DISTINCT {0} {1} {2})"; // _TRef + _RRef
        private const string FORMAT_TYPE_TREF_RREF = "COUNT(DISTINCT CASE WHEN {0} = {1} THEN {2} {3} {4} END)"; // _TYEP = 0x08 THEN _TRef + _RRef
        private static readonly List<string> MS_TAGS = new() { "+", "0x01", "0x02", "0x03", "0x04", "0x05", "0x08" };
        private static readonly List<string> PG_TAGS = new() { "||", "E'\\\\x01'::bytea", "E'\\\\x02'::bytea", "E'\\\\x03'::bytea", "E'\\\\x04'::bytea", "E'\\\\x05'::bytea", "E'\\\\x08'::bytea" };
        public override DataType GetReturnType(in FunctionExpression node)
        {
            return DataType.Integer(); //TODO: COUNT_BIG -> DataType.Integer(8)
        }
        public override void Transpile(in SqlTranspiler statement, in FunctionExpression node, in StringBuilder script)
        {
            DataSourceType dialect = statement.Dialect;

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
                script.Append("COUNT(*)"); TranspileOverClause(in statement, in node, in script); return;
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
                TranspileColumn(in column, (node.Modifier == Token.DISTINCT), in script, dialect);
            }

            TranspileOverClause(in statement, in node, in script);
        }

        /// <summary>
        /// Метод аналогичен <see cref="SelectTranspiler.Visit(in ColumnReference, in StringBuilder)"/>
        /// </summary>
        private static void TranspileColumn(in ColumnReference node, bool distinct, in StringBuilder script, DataSourceType dialect)
        {
            PropertyDefinition source = node.PrepareTranspilation(dialect);

            if (source is null)
            {
                throw new InvalidOperationException("[COUNT] Column parameter is not bound to data source.");
            }

            if (source.Columns.Count == 1)
            {
                TranspileSingleColumn(in source, distinct, in script, dialect);
            }
            else
            {
                TranspileUnionColumn(in source, distinct, in script, dialect);
            }
        }
        private static void TranspileSingleColumn(in PropertyDefinition source, bool distinct, in StringBuilder script, DataSourceType dialect)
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
        private static void TranspileUnionColumn(in PropertyDefinition source, bool distinct, in StringBuilder script, DataSourceType dialect)
        {
            // Последовательность колонок гарантируется библиотекой DaJet.Metadata:
            // _TYPE - может отсутствовать, тогда используется только (_TRef + _RRef)
            // _L    - может отсутствовать, используется только в сочетании с _TYPE
            // _N    - может отсутствовать, используется только в сочетании с _TYPE
            // _T    - может отсутствовать, используется только в сочетании с _TYPE
            // _S    - может отсутствовать, используется только в сочетании с _TYPE
            // _TRef - может отсутствовать, тогда используется (_TYPE + _RRef)
            // _RRef - может отсутствовать, используется только в сочетании с (_TYPE + _RRef) или (_TRef + _RRef)

            List<string> tags = dialect == DataSourceType.PostgreSql ? PG_TAGS : MS_TAGS;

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
                if (column.Purpose == ColumnPurpose.Tag) // "0x01"
                {
                    tag = column;
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, tags[1], tags[1]));
                }
                else if (column.Purpose == ColumnPurpose.Boolean) // "0x02"
                {
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, tags[2], column.Name));
                }
                else if (column.Purpose == ColumnPurpose.Numeric) // "0x03"
                {
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, tags[3], column.Name));
                }
                else if (column.Purpose == ColumnPurpose.DateTime) // "0x04"
                {
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, tags[4], column.Name));
                }
                else if (column.Purpose == ColumnPurpose.String) // "0x05"
                {
                    expressions.Add(string.Format(FORMAT_TYPE, tag.Name, tags[5], column.Name));
                }
                else if (column.Purpose == ColumnPurpose.TypeCode) // "0x08"
                {
                    tref = column;
                }
                else if (column.Purpose == ColumnPurpose.Identity) // "0x08"
                {
                    if (tag is null)
                    {
                        expressions.Add(string.Format(FORMAT_TREF_RREF, tref.Name, tags[0], column.Name));
                    }
                    else if (tref is null)
                    {
                        expressions.Add(string.Format(FORMAT_TYPE, tag.Name, tags[6], column.Name));
                    }
                    else
                    {
                        expressions.Add(string.Format(FORMAT_TYPE_TREF_RREF, tag.Name, tags[6], tref.Name, tags[0], column.Name));
                    }
                }
            }

            script.Append('(');
            script.Append(string.Join(" + ", expressions));
            script.Append(')');
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void TranspileOverClause(in SqlTranspiler statement, in FunctionExpression node, in StringBuilder script)
        {
            if (node.Over is not null)
            {
                script.Append(' ');

                statement.Visit(node.Over, in script);
            }
        }
    }
}