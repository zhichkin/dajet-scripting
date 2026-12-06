using System.Text;

namespace DaJet.Scripting.Model
{
    public sealed class FunctionExpression : SyntaxNode
    {
        public string Name { get; set; } = string.Empty;
        public List<SyntaxNode> Parameters { get; set; } = new();
        public OverClause Over { get; set; }
        public Token Modifier { get; set; }
        public string GetVariableIdentifier()
        {
            StringBuilder identifier = new();

            identifier.Append('@').Append(Name.Replace('.', '_'));

            for (int i = 0; i < Parameters.Count; i++)
            {
                if (Parameters[i] is VariableReference variable)
                {
                    identifier.Append('_').Append(variable.Identifier[1..]);
                }
            }

            return identifier.ToString().ToLowerInvariant();
        }
        public override string ToString()
        {
            if (Parameters is null || Parameters.Count == 0)
            {
                return string.Format("{0}()", Name);
            }
            
            StringBuilder view = new();

            view.Append(Name).Append('(');

            for (int i = 0; i < Parameters.Count; i++)
            {
                SyntaxNode parameter = Parameters[i];

                if (i > 0) { view.Append(','); }

                if (parameter is not null)
                {
                    view.Append(parameter);
                }
            }

            return view.Append(')').ToString();
        }
    }
}