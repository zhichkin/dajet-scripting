using DaJet.TypeSystem;

namespace DaJet.Scripting.Model
{
    public sealed class ComparisonOperator : SyntaxNode
    {
        public Token Modifier { get; set; } // NOT, ALL, ANY
        public SyntaxNode Expression1 { get; set; }
        public SyntaxNode Expression2 { get; set; }

        internal bool TryValidate(out string error)
        {
            error = null;

            if (Token == Token.IS) // IS NULL или IS <type>
            {
                return TryValidate_IS(out error); //FIXME: always returns true (not implemented)
            }

            if (Token == Token.IN)
            {
                return TryValidate_IN(out error);
            }

            if (Token == Token.LIKE)
            {
                return TryValidate_LIKE(out error);
            }
            
            if (Token == Token.BETWEEN)
            {
                return TryValidate_BETWEEN(out error);
            }

            // Обычные операторы сравнения: ==, !=, >, >=, <, <=

            DataType left = Expression1.InferType();
            DataType right = Expression2.InferType();

            if (!IsComparable(left, right))
            {
                error = $"[{Token}] Types '{left}' and '{right}' are not comparable.";
            }

            return error is null;
        }
        private static bool IsComparable(DataType left, DataType right)
        {
            if (left.IsArray || right.IsArray)
            {
                return false;
            }

            if (left.IsObject || right.IsObject)
            {
                return false;
            }

            if (left.IsUndefined || right.IsUndefined)
            {
                return false; // One or both operands have the NULL value
            }

            if (left.IsUnion || right.IsUnion)
            {
                return (left.IsBoolean && right.IsBoolean)
                    || ((left.IsDecimal || left.IsInteger) && (right.IsDecimal || right.IsInteger))
                    || (left.IsDateTime && right.IsDateTime)
                    || (left.IsString && right.IsString)
                    || (left.IsEntity && right.IsEntity);
            }

            return left.Equals(right)
                || ((left.IsDecimal || left.IsInteger) && (right.IsDecimal || right.IsInteger))
                || ((left.IsEntity || left.IsUuid) && (right.IsEntity || right.IsUuid));
        }
        internal bool TryValidate_IS(out string error)
        {
            error = null;

            //TODO: Comparison operator IS validation

            return error is null;
        }
        internal bool TryValidate_IN(out string error)
        {
            error = null;

            DataType left = Expression1.InferType();

            if (Expression2 is TableExpression table)
            {
                //return true;

                if (table.Expression is SelectExpression select)
                {
                    if (!IsComparable(left, select.Columns[0].InferType()))
                    {
                        error = "[IN] Values expression expected."; return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }

            if (Expression2 is not ValuesExpression values)
            {
                error = "[IN] Values expression expected."; return false;
            }
            
            if (values.Values.Count == 1 &&
                values.Values[0] is VariableReference variable &&
                variable.Binding is DeclareStatement declare &&
                declare.Type.IsArray && !declare.Type.IsUnion)
            {
                DataType array = declare.Type;

                if (!left.IsArray && !left.IsUnion)
                {
                    bool comparable = (left.IsBoolean && array.IsBoolean)
                        || ((left.IsDecimal || left.IsInteger) && (array.IsDecimal || array.IsInteger))
                        || (left.IsDateTime && array.IsDateTime)
                        || (left.IsString && array.IsString)
                        || ((left.IsEntity || left.IsUuid) && (array.IsEntity || array.IsUuid));

                    if (!comparable)
                    {
                        error = $"[IN] The values expression {array} is not comparable to {left}.";
                    }

                    return comparable;
                }
            }

            foreach (SyntaxNode value in values.Values)
            {
                DataType right = value.InferType();

                if (!IsComparable(left, right))
                {
                    error = $"[IN] The values expression contains a value, which is not comparable to {left}."; break;
                }
            }

            return error is null;
        }
        internal bool TryValidate_LIKE(out string error)
        {
            error = null;

            DataType left = Expression1.InferType();
            DataType right = Expression2.InferType();

            if (left.IsArray || right.IsArray)
            {
                error = "[LIKE] Array operands are not supported.";
            }
            else if (left.IsUnion || right.IsUnion)
            {
                error = "[LIKE] Union operands are not supported.";
            }
            else if (!(left.IsString && right.IsString))
            {
                error = "[LIKE] Both operands must be string values.";
            }
            
            return error is null;
        }
        internal bool TryValidate_BETWEEN(out string error)
        {
            error = null;

            if (Expression2 is not BinaryOperator and || and.Token != Token.AND)
            {
                error = "[BETWEEN] Operator AND missing."; return false;
            }

            DataType test = Expression1.InferType();

            // <test> BETWEEN <start> AND <end>
            // <test> BETWEEN <start> AND <end> OR <column> = <value>
            // (<test> BETWEEN <start> AND <end>) AND <column> = <value>
            // <test> BETWEEN <start> AND <end> AND <column> = <value>
            // <test> BETWEEN <start> AND <end> AND (<column> = <value>)
            
            while (and.Expression1 is BinaryOperator between)
            {
                and = between; // Always AND operator
            }

            DataType start = and.Expression1.InferType();
            DataType end = and.Expression2.InferType();
            
            if (test.IsArray || start.IsArray || end.IsArray)
            {
                error = "[BETWEEN] Array operands are not supported.";
            }
            else if (test.IsUnion || start.IsUnion || end.IsUnion)
            {
                error = "[BETWEEN] Union operands are not supported.";
            }

            bool comparable = (test.IsDateTime && start.IsDateTime && end.IsDateTime)
                || ((test.IsInteger || test.IsDecimal) && (start.IsInteger || start.IsDecimal) && (end.IsInteger || end.IsDecimal));

            if (!comparable)
            {
                error = "[BETWEEN] All operands must be datetime or numeric values.";
            }
            
            return error is null;
        }
    }
}