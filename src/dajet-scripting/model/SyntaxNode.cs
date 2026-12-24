using DaJet.TypeSystem;

namespace DaJet.Scripting.Model
{
    public abstract class SyntaxNode
    {
        public Token Token { get; set; } = Token.Ignore;
        public override string ToString()
        {
            return $"{Token}: {GetType()}";
        }

        ///<summary>Вспомогательный метод, перехватывающий InvalidCastException.</summary>
        public bool TryInfer(out DataType type, out string error)
        {
            error = null;
            type = DataType.Undefined;

            try
            {
                type = InferType();
            }
            catch (InvalidCastException invalid)
            {
                error = invalid.Message;
            }
            catch (Exception exception)
            {
                error = exception.Message; // На всякий случай
            }

            return error is null;
        }

        ///<summary>Выводит тип данных выражения, представленного данным узлом синтаксического дерева.</summary>
        public DataType InferType()
        {
            PropertyDefinition property = Infer(this);

            if (property is null)
            {
                throw new InvalidCastException($"Failed to infer data type from {GetType()} expression.");
            }

            return property.Type;
        }

        ///<summary>
        ///Используется для выведения источника данных ColumnExpression или ColumnReference.<br/>
        ///Источником данных в таком случае могут быть колонки таблицы базы данных или выражения, например функции.<br/>
        ///Если источником данных является выражение, а не колонка таблицы, то выводится только тип его значения,<br/>
        ///а имя возвращаемого PropertyDefinition при этом остаётся пустым (имя возвращается как оно задано в метаданных).<br/>
        ///<b>Пример использования:</b> определение схемы данных предложения SELECT или OUTPUT соответствующей SQL-команды.
        ///</summary>
        public PropertyDefinition InferSource() { return Infer(this); }
        private static PropertyDefinition Infer(in SyntaxNode node)
        {
            if (node is ColumnExpression column) { return Infer(in column); }
            else if (node is ColumnReference identifier) { return Infer(in identifier); }
            else if (node is ScalarExpression scalar) { return Infer(in scalar); }
            else if (node is VariableReference variable) { return Infer(in variable); }
            else if (node is MemberAccessExpression member) { return Infer(in member); }
            else if (node is FunctionExpression function) { return Infer(in function); }
            else if (node is GroupOperator group) { return Infer(in group); }
            else if (node is UnaryOperator unary) { return Infer(in unary); }
            else if (node is BinaryOperator binary) { return Infer(in binary); }
            else if (node is ComparisonOperator comparison) { return Infer(in comparison); }
            else if (node is AdditionOperator addition) { return Infer(in addition); }
            else if (node is MultiplyOperator multiply) { return Infer(in multiply); }
            else if (node is CaseExpression _case) { return Infer(in _case); }
            else if (node is TableExpression table) { return Infer(in table); }
            else if (node is ValuesExpression values) { return Infer(in values); }
            else if (node is TypeReference type) { return Infer(in type); }
            
            throw new InvalidCastException($"Unknown expression type: {node.GetType()}");
        }
        private static PropertyDefinition Infer(in ColumnExpression node)
        {
            return Infer(node.Expression);
        }
        private static PropertyDefinition Infer(in ColumnReference node)
        {
            if (node.Binding is PropertyDefinition property)
            {
                return Infer(in property);
            }
            else if (node.Binding is ColumnExpression column)
            {
                return Infer(in column);
            }
            else if (node.Binding is Entity entity) // Значение перечисления
            {
                return new PropertyDefinition()
                {
                    Type = DataType.Entity(entity.TypeCode) // scalar value
                };
            }

            throw new InvalidCastException($"Invalid binding of ColumnReference [{node.Identifier}]");
        }

        private static PropertyDefinition Infer(in TypeReference node)
        {
            PropertyDefinition property = new();

            if (node.Binding is MetadataEntry entity)
            {
                property.Type = DataType.Entity(entity.Code);
            }
            else
            {
                property.Type = node.Type;
            }

            return property;
        }
        private static PropertyDefinition Infer(in ScalarExpression node)
        {
            PropertyDefinition property = new();

            if (node.Token == Token.Boolean)
            {
                property.Type = DataType.Boolean;
            }
            else if (node.Token == Token.Integer)
            {
                property.Type = DataType.Integer();
            }
            else if (node.Token == Token.Decimal)
            {
                property.Type = DataType.Decimal();
            }
            else if (node.Token == Token.DateTime)
            {
                property.Type = DataType.DateTime;
            }
            else if (node.Token == Token.String)
            {
                property.Type = DataType.String();
            }
            else if (node.Token == Token.Binary)
            {
                property.Type = DataType.Binary();
            }
            else if (node.Token == Token.Uuid)
            {
                property.Type = DataType.Uuid();
            }
            else if (node.Token == Token.Entity)
            {
                if (Entity.TryParse(node.Literal, out Entity entity))
                {
                    property.Type = DataType.Entity(entity.TypeCode);
                }
            }
            else if (node.Token == Token.NULL)
            {
                property.Type = DataType.Undefined;
            }

            return property;
        }
        private static PropertyDefinition Infer(in VariableReference node)
        {
            if (node.Binding is not DeclareStatement variable)
            {
                throw new InvalidCastException($"Invalid binding of VariableReference [{node.Identifier}]");
            }

            return new PropertyDefinition()
            {
                Type = variable.Type
            };
        }
        private static PropertyDefinition Infer(in MemberAccessExpression node)
        {
            if (node.Binding is not DeclareStatement declare)
            {
                throw new InvalidCastException($"Invalid binding of MemberAccessExpression [{node.Identifier}]");
            }

            if (declare.Binding is not DefineStatement schema)
            {
                throw new InvalidCastException($"Failed to get data type schema of MemberAccessExpression [{node.Identifier}]");
            }

            DefineProperty property = new();

            List<string> members = node.GetAccessMembers();

            string member;

            for (int i = 1; i < members.Count; i++)
            {
                member = members[i];

                property = schema.GetPropertyByName(in member);

                if (property is not null)
                {
                    return new PropertyDefinition()
                    {
                        Type = property.Type
                    };
                }

                //TODO: get schema by name : schema = property.Schema
                //entity = entity.Entities.Where(e => e.Name == member).FirstOrDefault();
            }

            return new PropertyDefinition();
        }
        private static PropertyDefinition Infer(in FunctionExpression node)
        {
            Function function;

            if (node.Token == Token.UDF) // Built-in DaJet functions
            {
                if (!DaJetFunctions.TryGet(node.Name, out function))
                {
                    throw new InvalidCastException($"Unknown UDF function name: {node.Name}");
                }
            }
            else // Built-in SQL functions
            {
                if (!SqlFunctions.TryGet(node.Token, out function))
                {
                    throw new InvalidCastException($"Unknown SQL function name: {node.Name}");
                }
            }
            
            return function.InferProperty(in node);
        }
        private static PropertyDefinition Infer(in PropertyDefinition property)
        {
            return property;
        }

        private static PropertyDefinition Infer(in GroupOperator node)
        {
            return Infer(node.Expression);
        }
        private static PropertyDefinition Infer(in UnaryOperator node)
        {
            //NOTE: выполнение логических операторов и, как следствие, возврат булевых значений
            //NOTE: для колонок, получаемых операцией проекции SELECT, не поддерживается T-SQL

            PropertyDefinition property = Infer(node.Expression);

            if (node.Token == Token.NOT) // Логический унарный оператор отрицания
            {
                if (!property.Type.IsBoolean)
                {
                    throw new InvalidCastException("Failed to infer data type from unary operator [NOT]");
                }
            }
            else if (node.Token == Token.Minus)
            {
                if (!(property.Type.IsInteger || property.Type.IsDecimal))
                {
                    throw new InvalidCastException("Failed to infer data type from unary operator [-]");
                }
            }

            return property;
        }
        private static PropertyDefinition Infer(in BinaryOperator node)
        {
            PropertyDefinition left = Infer(node.Expression1);
            PropertyDefinition right = Infer(node.Expression2);

            //FIXME: <test> BETWEEN <start> AND <end>
            //NOTE: ComparisonOperator has TryValidate method, which is invoked by the Binder class.
            //NOTE: BETWEEN operands <start> and <end> are 'datetime', 'decimal' or 'integer' values.

            if (!(left.Type.IsBoolean && right.Type.IsBoolean))
            {
                throw new InvalidCastException($"[{node.Token}] Boolean values expected.");
            }

            return new PropertyDefinition() { Type = DataType.Boolean };
        }
        private static PropertyDefinition Infer(in ComparisonOperator node)
        {
            return new PropertyDefinition() { Type = DataType.Boolean };
        }
        private static PropertyDefinition Infer(in AdditionOperator node)
        {
            PropertyDefinition property1 = Infer(node.Expression1);
            PropertyDefinition property2 = Infer(node.Expression2);

            //TODO: check if data types are convertible and use one, which has highest precedence

            return property1;
        }
        private static PropertyDefinition Infer(in MultiplyOperator node)
        {
            PropertyDefinition property1 = Infer(node.Expression1);
            PropertyDefinition property2 = Infer(node.Expression2);

            //TODO: check if data types are convertible and use one, which has highest precedence

            return property1;
        }
        private static PropertyDefinition Infer(in CaseExpression node)
        {
            if (node.CASE is null || node.CASE.Count == 0)
            {
                throw new InvalidCastException("Failed to infer CASE expression return type");
            }

            WhenClause when = node.CASE[0];

            return Infer(when.THEN);

            //TODO: 1C uses data type extension to union and transforms CASE expression to multiple columns

            //foreach (WhenClause when in node.CASE)
            //{
            //    Visit(when.THEN, in union, ref propertyName);
            //}
            //if (node.ELSE is not null)
            //{
            //    Visit(node.ELSE, in union, ref propertyName);
            //}
        }

        private static PropertyDefinition Infer(in ValuesExpression node)
        {
            // <expression> IN (@array)
            // <expression> IN (<scalar1>, ... , <scalarN>)

            SyntaxNode value = node.Values.FirstOrDefault();

            if (value is null)
            {
                throw new InvalidCastException("Values expression is empty");
            }

            return Infer(in value);
        }
        private static PropertyDefinition Infer(in TableExpression table)
        {
            return Infer(GetFirstColumnExpression(in table));
        }
        private static ColumnExpression GetFirstColumnExpression(in SyntaxNode node)
        {
            if (node is TableExpression table)
            {
                return GetFirstColumnExpression(in table);
            }
            else if (node is SelectExpression select)
            {
                return GetFirstColumnExpression(in select);
            }
            else if (node is TableUnionOperator union)
            {
                return GetFirstColumnExpression(in union);
            }

            return null;
        }
        private static ColumnExpression GetFirstColumnExpression(in TableExpression table)
        {
            return GetFirstColumnExpression(table.Expression);
        }
        private static ColumnExpression GetFirstColumnExpression(in SelectExpression select)
        {
            return select.Columns.FirstOrDefault();
        }
        private static ColumnExpression GetFirstColumnExpression(in TableUnionOperator union)
        {
            return GetFirstColumnExpression(union.Expression1);
        }

        public List<T> GetStatements<T>() where T : SyntaxNode
        {
            List<T> statements = new();

            if (this is T statement)
            {
                statements.Add(statement);
            }

            Extract(this, in statements);

            return statements;
        }
        private static void Extract<T>(in SyntaxNode node, in List<T> statements) where T : SyntaxNode
        {
            if (node is Script script) { Extract(in script, in statements); }
            else if (node is StatementBlock block) { Extract(in block, in statements); }
            else if (node is IfStatement _if) { Extract(in _if, in statements); }
            else if (node is ForStatement _for) { Extract(in _for, in statements); }
            else if (node is WhileStatement _while) { Extract(in _while, in statements); }
            else if (node is TryStatement _try) { Extract(in _try, in statements); }
            else if (node is UseStatement use) { Extract(in use, in statements); }
            else if (node is SelectStatement select) { Extract(in select, in statements); }
            else if (node is ConsumeStatement consume) { Extract(in consume, in statements); }
        }
        private static void Extract<T>(in Script node, in List<T> statements) where T : SyntaxNode
        {
            Extract(node.Statements, in statements);
        }
        private static void Extract<T>(in StatementBlock block, in List<T> statements) where T : SyntaxNode
        {
            foreach (SyntaxNode node in block)
            {
                if (node is T statement)
                {
                    statements.Add(statement);
                }

                Extract(in node, in statements);
            }
        }
        private static void Extract<T>(in IfStatement node, in List<T> statements) where T : SyntaxNode
        {
            Extract(node.THEN, in statements);

            if (node.ELSE is not null)
            {
                Extract(node.ELSE, in statements);
            }
        }
        private static void Extract<T>(in ForStatement node, in List<T> statements) where T : SyntaxNode
        {
            Extract(node.Statements, in statements);
        }
        private static void Extract<T>(in WhileStatement node, in List<T> statements) where T : SyntaxNode
        {
            Extract(node.Statements, in statements);
        }
        private static void Extract<T>(in TryStatement node, in List<T> statements) where T : SyntaxNode
        {
            Extract(node.TRY, in statements);

            if (node.CATCH is not null) { Extract(node.CATCH, in statements); }

            if (node.FINALLY is not null) { Extract(node.FINALLY, in statements); }
        }
        private static void Extract<T>(in UseStatement use, in List<T> statements) where T : SyntaxNode
        {
            Extract(use.Statements, in statements);
        }
        private static void Extract<T>(in SelectStatement select, in List<T> statements) where T : SyntaxNode
        {
            if (select.IsStream)
            {
                Extract(select.Statements, in statements);
            }
        }
        private static void Extract<T>(in ConsumeStatement consume, in List<T> statements) where T : SyntaxNode
        {
            if (consume.Statements is not null)
            {
                Extract(consume.Statements, in statements);
            }
        }
    }
}