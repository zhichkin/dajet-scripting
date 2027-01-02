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

            if (Token == Token.IS)
            {
                return true; /// IS [NOT] NULL или IS <type> <see cref="TypeReference"/>
            }

            if (Token == Token.IN || Modifier == Token.ALL || Modifier == Token.ANY)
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

            if (!Expression1.TryInfer(out DataType left, out error))
            {
                return false;
            }

            if (!Expression2.TryInfer(out DataType right, out error))
            {
                return false;
            }

            if (!IsComparable(left, right))
            {
                error = $"[{Token}] Types '{left}' and '{right}' are not comparable.";
            }

            return error is null;
        }
        private static bool IsComparable(DataType left, DataType right) //FIXME: Перенести в библиотеку DaJet.TypeSystem !?
        {
            if (left.IsUndefined || right.IsUndefined)
            {
                return false;
            }

            if (left.IsArray || right.IsArray)
            {
                return false;
            }

            if (left.IsObject || right.IsObject)
            {
                return false;
            }
            
            if (left.IsUnion || right.IsUnion)
            {
                return (left.IsType || right.IsType) // TYPEOF function
                    || (left.IsBoolean && right.IsBoolean)
                    || (left.IsNumeric && right.IsNumeric) // decimal || integer
                    || (left.IsDateTime && right.IsDateTime)
                    || (left.IsString && right.IsString)
                    || ((left.IsEntity || left.IsUuid) && (right.IsEntity || right.IsUuid)); // implicit conversion
            }

            return left.Equals(right)
                || (left.IsNumeric && right.IsNumeric) // decimal || integer
                || ((left.IsEntity || left.IsUuid) && (right.IsEntity || right.IsUuid)); // implicit conversion
        }
        internal bool TryValidate_IN(out string error)
        {
            error = null;

            if (!Expression1.TryInfer(out DataType left, out error))
            {
                return false;
            }

            if (Expression2 is ValuesExpression list) // <expression> IN (@array) | <expression> IN (<value_1>, ... , <value_N>)
            {
                List<SyntaxNode> values = list.Values;

                if (values.Count == 0)
                {
                    error = "[IN] The values expression is empty."; return false;
                }

                if (values.Count > 1000) // it's too much =)
                {
                    error = "[IN] The values expression contains too many values."; return false;
                }

                if (values.Count == 1)
                {
                    if (!values[0].TryInfer(out DataType right, out error))
                    {
                        return false;
                    }

                    DataType item = right;

                    if (right.IsArray) // <expression> IN (@array)
                    {
                        item = right.GetArrayItem();

                        if (item.IsUnion && !item.IsEntityUnion)
                        {
                            error = $"[IN] Array of union type '{right}' is not supported."; return false;
                        }
                    }

                    if (!IsComparable(left, item))
                    {
                        error = $"[IN] Types '{left}' and '{right}' are not comparable."; return false;
                    }

                    return true;
                }

                foreach (SyntaxNode value in values)
                {
                    if (!value.TryInfer(out DataType test, out error))
                    {
                        return false;
                    }

                    if (test.IsArray)
                    {
                        error = "[IN] Array operand must be the only element in the IN list."; return false;
                    }

                    if (!IsComparable(left, test))
                    {
                        error = $"[IN] The values expression contains a value of type {test}, which is not comparable to {left}.";

                        return false;
                    }
                }

                return true;
            }

            // <expression> IN (SELECT ...) / <expression> <op> ALL|ANY (SELECT ...)

            if (!Expression2.TryInfer(out DataType subquery, out error))
            {
                return false;
            }

            if (!IsComparable(left, subquery))
            {
                error = $"[IN] Types '{left}' and '{subquery}' are not comparable."; return false;
            }

            return true;
        }
        internal bool TryValidate_LIKE(out string error)
        {
            error = null;

            if (!Expression1.TryInfer(out DataType left, out error))
            {
                return false;
            }

            if (!Expression2.TryInfer(out DataType right, out error))
            {
                return false;
            }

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

            if (!Expression1.TryInfer(out DataType test, out error))
            {
                return false;
            }

            // <test> BETWEEN <start> AND <end>
            // <test> BETWEEN <start> AND <end> OR <column> = <value>
            // (<test> BETWEEN <start> AND <end>) AND <column> = <value>
            // <test> BETWEEN <start> AND <end> AND <column> = <value>
            // <test> BETWEEN <start> AND <end> AND (<column> = <value>)

            while (and.Expression1 is BinaryOperator between)
            {
                and = between; // Always AND operator
            }
            
            if (!and.Expression1.TryInfer(out DataType start, out error))
            {
                return false;
            }

            if (!and.Expression2.TryInfer(out DataType end, out error))
            {
                return false;
            }

            if (test.IsArray || start.IsArray || end.IsArray)
            {
                error = "[BETWEEN] Array operands are not supported.";
            }
            else if (test.IsUnion || start.IsUnion || end.IsUnion)
            {
                error = "[BETWEEN] Union operands are not supported.";
            }
            else if (test.IsObject || start.IsObject || end.IsObject)
            {
                error = "[BETWEEN] Object operands are not supported.";
            }

            if (error is not null)
            {
                return false;
            }

            bool comparable = (test.IsDateTime && start.IsDateTime && end.IsDateTime)
                || (test.IsNumeric && start.IsNumeric && end.IsNumeric) // decimal || integer
                || (test.IsString && start.IsString && end.IsString);

            if (!comparable)
            {
                error = "[BETWEEN] All operands must be datetime, numeric or string values.";
            }
            
            return error is null;
        }
    }
}