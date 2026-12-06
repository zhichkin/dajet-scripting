using DaJet.Data;
using DaJet.Scripting.Model;
using DaJet.TypeSystem;
using DaJet.Utilities;
using Microsoft.Data.SqlClient;
using Npgsql;
using System.Data.Common;

namespace DaJet.Scripting
{
    public sealed class QueryContext : ScriptContext
    {
        private readonly ExpressionInterpreter _context;
        private readonly Dictionary<string, object> _data;
        public QueryContext()
        {
            _data = new Dictionary<string, object>
            {
                { "@@ROW_COUNT", 0 },
                { "@@ERROR_MESSAGE", string.Empty }
            };

            _context = new ExpressionInterpreter(in _data);
        }
        public QueryContext(in DataObject parameters) : this()
        {
            ArgumentNullException.ThrowIfNull(parameters, nameof(parameters));

            foreach (KeyValuePair<string, object> item in parameters)
            {
                Declare(item.Key, item.Value);
            }
        }
        public void Declare(in string name, in object value)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(name, nameof(name));

            string variableName = name.StartsWith('@') ? name : string.Format("@{0}", name);

            if (!_data.TryAdd(variableName, value))
            {
                _data[variableName] = value;
            }
        }
        public override object Evaluate(in SyntaxNode expression)
        {
            return _context.Evaluate(in expression); // used by DataMapper to evaluate input parameters
        }
        public bool TryPrepare(in SqlStatement statement, out DbCommand command, out string error)
        {
            error = null;
            command = null;

            try
            {
                if (statement.Dialect == DataSourceType.SqlServer)
                {
                    command = PrepareSqlServer(in statement);
                }
                else if (statement.Dialect == DataSourceType.PostgreSql)
                {
                    command = PreparePostgreSql(in statement);
                }
                else
                {
                    error = $"Unsupported dialect {statement.Dialect}.";
                }
            }
            catch (Exception exception)
            {
                error = ExceptionHelper.GetErrorMessage(exception);
            }

            return command is not null;
        }
        private SqlCommand PrepareSqlServer(in SqlStatement statement)
        {
            MsDataMapper mapper = new(this, in statement);

            SqlCommand command = new();

            mapper.ProcessInput(in command);

            command.CommandText = mapper.CommandText;

            return command;
        }
        private NpgsqlCommand PreparePostgreSql(in SqlStatement statement)
        {
            PgDataMapper mapper = new(this, in statement);

            NpgsqlCommand command = new();

            mapper.ProcessInput(in command);

            command.CommandText = mapper.CommandText;

            return command;
        }

        #region "Unused ScriptContext methods"
        public override DataSourceScope GetDataSource() { throw new NotImplementedException(); }
        public override CancellationToken GetCancellationToken() { throw new NotImplementedException(); }
        public override ExitCode Callback(in StatementBlock statements) { throw new NotImplementedException(); }
        public override object GetValue(in string name) { throw new NotImplementedException(); }
        public override void SetValue(in string name, in object value) { throw new NotImplementedException(); }
        public override bool CreateVariable(in string name) { throw new NotImplementedException(); }
        public override void RemoveVariable(in string name) { throw new NotImplementedException(); }
        #endregion
    }
}