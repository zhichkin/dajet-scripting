using DaJet.Scripting.Model;
using DaJet.TypeSystem;

namespace DaJet.Scripting
{
    public sealed class Binder
    {
        private Scope _scope;
        private List<string> _errors;
        private ISchemaProvider _schema;
        public bool TryBind(in Script script, in ISchemaProvider schema, out List<string> errors)
        {
            ArgumentNullException.ThrowIfNull(script, nameof(script));
            ArgumentNullException.ThrowIfNull(schema, nameof(schema));

            _schema = schema;

            _errors = new List<string>();

            try
            {
                Bind(in script);
            }
            catch (Exception exception)
            {
                _errors.Add(ExceptionHelper.GetErrorMessage(exception));
            }

            errors = _errors;

            _errors = null;

            return (errors.Count == 0);
        }
        private static void BindOutputSchema(in SqlStatement statement, in IntoClause into)
        {
            if (into is null) { return; }

            // Define and apply schema to object or array variable

            if (into.Value is VariableReference variable &&
                variable.Binding is DeclareStatement declare &&
                (declare.Type.IsArray || declare.Type.IsObject))
            {
                DefineStatement schema = statement.InferSchema();

                if (declare.Binding is DefineStatement binding)
                {
                    foreach (DefineProperty property in schema.Properties)
                    {
                        if (binding.GetPropertyByName(property.Name) is null)
                        {
                            binding.Properties.Add(property); // extend anonymous schema
                        }
                    }
                }
                else // this is the first time of binding variable to SELECT INTO output
                {
                    // Script processor property name - see compiler
                    // Variable name is used in case schema is not defined
                    // New type is compiled and added to AnonymousDataSchema

                    schema.Identifier = declare.Identifier;

                    declare.Binding = schema;
                }
            }
        }

        #region "Binding and syntax errors"
        private void RegisterSyntaxError(Token token, string message)
        {
            _errors.Add($"[{token}] Syntax error: {message}");
        }
        private void RegisterBindingError(Token token, string identifier)
        {
            _errors.Add($"Failed to bind [{token}: {identifier}]");
        }
        private void DuplicateTableIdentifierError(Type type, string identifier)
        {
            _errors.Add($"Duplicate table name or alias [{type.Name}: {identifier}]");
        }
        private void DuplicateColumnAliasError(Type table, string alias)
        {
            _errors.Add($"Duplicate SELECT column alias [{table.Name}: {alias}]");
        }
        private void DuplicateStarColumnError(string alias)
        {
            _errors.Add($"Duplicate star column alias [{alias}]");
        }
        private void ColumnAliasIsNotDefinedError()
        {
            _errors.Add("[SELECT] expression column alias must be defined");
        }
        private void AmbiguousColumnNameError(string name)
        {
            _errors.Add($"Ambiguous сolumn name [{name}]");
        }
        private void TableAliasIsNotFound(string alias, string column)
        {
            _errors.Add($"Table alias [{alias}] is not found for column identifier [{column}]");
        }
        #endregion

        private void Bind(in SyntaxNode node)
        {
            if (node is null) { return; }

            if (node is Script script) { Bind(in script); } // ? EXECUTE вложенный скрипт

            else if (node is TypeReference type) { Bind(in type); }
            else if (node is DeclareStatement declare) { Bind(in declare); }
            else if (node is VariableReference variable) { Bind(in variable); }
            else if (node is MemberAccessExpression member) { Bind(in member); }
            else if (node is AssignmentOperator set) { Bind(in set); }

            else if (node is UseStatement use) { Bind(in use); }
            
            else if (node is SelectStatement select_statement) { Bind(in select_statement); }
            else if (node is CommonTableExpression cte) { Bind(in cte); }
            else if (node is SelectExpression select) { Bind(in select); }
            else if (node is TableExpression derived) { Bind(in derived); }
            else if (node is TableJoinOperator join) { Bind(in join); }
            else if (node is TableUnionOperator union) { Bind(in union); }
            else if (node is TableReference table) { Bind(in table); }
            
            //else if (node is TemporaryTableExpression temporary_table) { Bind(in temporary_table); }

            else if (node is CaseExpression case_when_then_else) { Bind(in case_when_then_else); }
            else if (node is WhenClause when) { Bind(in when); }
            else if (node is FunctionExpression function) { Bind(in function); }
            else if (node is OverClause over) { Bind(in over); }
            else if (node is PartitionClause partition) { Bind(in partition); }
            else if (node is WindowFrame frame) { Bind(in frame); }

            else if (node is OnClause join_on) { Bind(in join_on); }
            else if (node is WhereClause where) { Bind(in where); }
            else if (node is ValuesExpression values) { Bind(in values); }
            else if (node is GroupClause group_by) { Bind(in group_by); }
            else if (node is HavingClause having) { Bind(in having); }
            else if (node is OrderClause order_by) { Bind(in order_by); }
            else if (node is OrderExpression order_expression) { Bind(in order_expression); }

            else if (node is ColumnExpression column) { Bind(in column); }
            else if (node is ColumnReference reference) { Bind(in reference); }

            else if (node is GroupOperator group) { Bind(in group); }
            else if (node is UnaryOperator unary) { Bind(in unary); } // NOT | Minus
            else if (node is BinaryOperator binary) { Bind(in binary); } // AND | OR
            else if (node is MultiplyOperator multiply) { Bind(in multiply); }
            else if (node is AdditionOperator addition) { Bind(in addition); }
            else if (node is ComparisonOperator comparison) { Bind(in comparison); }

            else if (node is InsertStatement insert) { Bind(in insert); }
            //else if (node is UpdateStatement update) { Bind(in update); }
            //else if (node is UpsertStatement upsert) { Bind(in upsert); }
            //else if (node is DeleteStatement delete) { Bind(in delete); }
            //else if (node is SetClause set_clause) { Bind(in set_clause); }
            //else if (node is SetExpression set_expression) { Bind(in set_expression); }
            //else if (node is OutputClause output) { Bind(in output); }

            else if (node is ConsumeStatement consume_statement) { Bind(in consume_statement); }
            //else if (node is ProduceStatement produce_statement) { Bind(in produce_statement); }
            //else if (node is RequestStatement request_statement) { Bind(in request_statement); }
            //else if (node is ImportStatement import_statement) { Bind(in import_statement); }
            
            else if (node is ApplySequenceStatement apply_sequence) { Bind(in apply_sequence); }
            else if (node is RevokeSequenceStatement revoke_sequence) { Bind(in revoke_sequence); }
                       
            //else if (node is ProcessStatement process) { Bind(in process); }
            //else if (node is ExecuteStatement execute) { Bind(in execute); } // nothing to bind

            else if (node is PrintStatement print) { Bind(in print); }
            else if (node is ReturnStatement return_statement) { Bind(in return_statement); }

            else if (node is IfStatement _if) { Bind(in _if); }
            else if (node is ForStatement _for) { Bind(in _for); }
            else if (node is WhileStatement _while) { Bind(in _while); }
            else if (node is BreakStatement _break) { Bind(in _break); }
            else if (node is ContinueStatement _continue) { Bind(in _continue); }
            else if (node is TryStatement _try) { Bind(in _try); }
            else if (node is ThrowStatement _throw) { Bind(in _throw); }

            else if (node is DropTypeStatement drop_type) { Bind(in drop_type); }
            else if (node is CreateTypeStatement create_type) { Bind(in create_type); }
        }
        private void Bind(in Script node)
        {
            if (_scope is null) // root Script
            {
                _scope = new Scope() { Owner = node };
            }
            else // nested Script - EXECUTE statement
            {
                _scope = _scope.OpenScope(node); 
            }

            //TODO: process IMPORT statements

            Bind(node.Statements);

            _scope = _scope.CloseScope();
        }
        private void Bind(in StatementBlock node)
        {
            foreach (SyntaxNode statement in node)
            {
                Bind(in statement);
            }
        }
        private void Bind(in TypeReference node)
        {
            if (string.IsNullOrEmpty(node.Schema))
            {
                return; // Простой тип данных
            }

            // Объект метаданных (базы данных)

            Scope scope = _scope.Ancestor<UseStatement>();

            if (scope is not null)
            {
                if (scope.Owner is UseStatement use)
                {
                    MetadataEntry entity = _schema.GetEntry(use.Source, node.Schema);

                    if (entity is not null)
                    {
                        node.Binding = entity;
                    }
                }
            }

            if (node.Binding is null)
            {
                RegisterBindingError(node.Token, node.Schema);
            }
        }
        private void Bind(in DeclareStatement node)
        {
            _scope.Variables.Add(node.Identifier, node);

            if (!string.IsNullOrEmpty(node.Schema))
            {
                if (!SchemaRegistry.TryGet(node.Schema, out _))
                {
                    RegisterBindingError(node.Token, node.Schema);
                }
            }
        }
        private void Bind(in VariableReference node)
        {
            node.Binding = _scope.GetVariable(node.Identifier);

            if (node.Binding is null)
            {
                RegisterBindingError(node.Token, node.Identifier);
            }
        }
        private void Bind(in MemberAccessExpression node)
        {
            List<string> members = node.GetAccessMembers();

            string target = members[0];

            node.Binding = _scope.GetVariable(target);

            if (node.Binding is null)
            {
                RegisterBindingError(node.Token, node.Identifier);
            }
        }
        private void Bind(in AssignmentOperator node)
        {
            if (node.Target is not null)
            {
                Bind(node.Target);
            }

            if (node.Initializer is not null)
            {
                Bind(node.Initializer);
            }

            if (node.Target is MemberAccessExpression member &&
                member.Binding is DeclareStatement declare)
            {
                if (declare.Binding is DefineStatement binding)
                {
                    List<string> members = member.GetAccessMembers();

                    string memberName = members[1];

                    DefineProperty property = binding.GetPropertyByName(memberName);

                    if (property is null && node.Initializer is not null) // Добавляем свойство в анонимную схему, если оно отсутствует
                    {
                        DataType type = node.Initializer.InferType(); // Выводим тип свойства

                        if (type.IsObject || type.IsArray)
                        {
                            if (node.Initializer is VariableReference variable)
                            {
                                if (variable.Binding is DeclareStatement source)
                                {
                                    if (string.IsNullOrEmpty(source.Schema))
                                    {
                                        binding.Properties.Add(new DefineProperty()
                                        {
                                            Name = memberName,
                                            Schema = $"AnonymousDataSchema.{source.Identifier.TrimStart('@')}",
                                            Type = source.Type
                                        });
                                    }
                                    else
                                    {
                                        binding.Properties.Add(new DefineProperty()
                                        {
                                            Name = memberName,
                                            Schema = source.Schema,
                                            Type = source.Type
                                        });
                                    }
                                }
                            }
                            else if (node.Initializer is MemberAccessExpression memberAccess)
                            {
                                //TODO:
                            }
                        }
                    }
                }
            }
        }

        #region "ARITHMETIC AND LOGICAL OPERATORS"
        private void Bind(in GroupOperator node)
        {
            Bind(node.Expression);
        }
        private void Bind(in UnaryOperator node)
        {
            Bind(node.Expression);
        }
        private void Bind(in BinaryOperator node)
        {
            Bind(node.Expression1);
            Bind(node.Expression2);
        }
        private void Bind(in AdditionOperator node)
        {
            Bind(node.Expression1);
            Bind(node.Expression2);
        }
        private void Bind(in MultiplyOperator node)
        {
            Bind(node.Expression1);
            Bind(node.Expression2);
        }
        private void Bind(in ComparisonOperator node)
        {
            Bind(node.Expression1);
            Bind(node.Expression2);

            if (!node.TryValidate(out string error))
            {
                _errors.Add(error);
            }
        }
        #endregion

        private void Bind(in UseStatement node)
        {
            _scope = _scope.OpenScope(node);

            Bind(node.Statements);

            _scope = _scope.CloseScope();
        }
        private void Bind(in SelectStatement node)
        {
            _scope = _scope.OpenScope(node);

            Scope scope = _scope.Ancestor<UseStatement>();

            if (scope is not null && scope.Owner is UseStatement use)
            {
                node.Use = use;
            }

            if (node.CommonTables is not null)
            {
                Bind(node.CommonTables);
            }

            Bind(node.Expression); //NOTE: SelectExpression | TableUnionOperator

            //NOTE: INTO columns are derived from the host SELECT expression

            BindOutputSchema(node, node.GetIntoClause()); //NOTE: SELECT columns are bound already

            if (node.IsStream)
            {
                if (node.Statements is not null)
                {
                    Bind(node.Statements);
                }
            }

            _scope = _scope.CloseScope();
        }
        private void BindOrderByClause(in SelectExpression select, in Dictionary<string, ColumnExpression> aliases)
        {
            if (select.Order is not OrderClause order)
            {
                return;
            }

            OrderExpression expression;

            List<OrderExpression> expressions = order.Expressions;

            if (expressions is null)
            {
                return;
            }

            int count = expressions.Count;

            for (int i = 0; i < count; i++)
            {
                expression = expressions[i];

                if (expression.Expression is ColumnReference column)
                {
                    if (string.IsNullOrEmpty(column.TableAlias))
                    {
                        // Check for special SELECT ... ORDER BY <alias> case
                        if (aliases.TryGetValue(column.ColumnName, out ColumnExpression property))
                        {
                            column.Binding = property; // successful binding
                        }
                        else
                        {
                            Bind(in column);
                        }
                    }
                    else
                    {
                        Bind(in column);
                    }
                }
                else
                {
                    Bind(in expression);
                }
            }
        }
        
        #region "TABLE BINDING"
        private void Bind(in CommonTableExpression node)
        {
            //NOTE: common table expression can be recursive and reference itself

            if (node.Next is not null)
            {
                Bind(node.Next);
            }

            // Join current statement scope

            if (!_scope.Tables.TryAdd(node.Name, node))
            {
                DuplicateTableIdentifierError(node.GetType(), node.Name);
            }

            Bind(node.Expression); //NOTE: { SelectExpression | TableUnionOperator | INSERT | UPDATE | DELETE }
        }
        private void Bind(in FromClause node) { Bind(node.Expression); }
        private void Bind(in SelectExpression node)
        {
            _scope = _scope.OpenScope(node);
            
            if (node.Top is not null) { Bind(node.Top); }
            if (node.From is not null) { Bind(node.From); }
            if (node.Where is not null) { Bind(node.Where); }
            if (node.Group is not null) { Bind(node.Group); }
            if (node.Having is not null) { Bind(node.Having); }
            if (node.Into is not null) { Bind(node.Into.Value); }

            TransformStarColumns(in node);

            ColumnExpression column;
            List<ColumnExpression> columns = node.Columns;
            int count = columns.Count;
            Dictionary<string, ColumnExpression> aliases = new(count);

            bool ignoreAlias = node.Into is null || node.IsIntoScalar(); // SELECT COUNT(*) INTO @integer

            for (int i = 0; i < count; i++)
            {
                column = columns[i];

                Bind(in column);

                if (!node.IsUnionSubordinate)
                {
                    if (string.IsNullOrEmpty(column.Alias))
                    {
                        if (column.Expression is not ColumnReference reference)
                        {
                            if (!ignoreAlias)
                            {
                                ColumnAliasIsNotDefinedError(); // Выражения должны иметь синоним (имя свойства)
                            }
                        }
                        else if (reference.Binding is Entity) // enumeration value
                        {
                            if (!ignoreAlias)
                            {
                                ColumnAliasIsNotDefinedError(); // Скалярное выражение должно иметь синоним (имя свойства)
                            }
                        }
                        else
                        {
                            if (reference.Binding is PropertyDefinition) // Это колонка таблицы базы данных
                            {
                                column.Alias = reference.ColumnName; // Неявная нормализация имён свойств схемы данных
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(column.Alias))
                    {
                        // Проверка на дублирование имён свойств и подготовка синонимов для ORDER BY

                        if (!aliases.TryAdd(column.Alias, column))
                        {
                            Type type = _scope.Parent?.Owner?.GetType();

                            DuplicateColumnAliasError(type is null ? node.GetType() : type, column.Alias);
                        }
                    }
                }
            }

            if (node.Order is not null)
            {
                BindOrderByClause(in node, in aliases);
            }

            _scope = _scope.CloseScope();
        }
        private void Bind(in TableExpression node) //NOTE: this is subquery
        {
            Bind(node.Expression); //NOTE: SelectExpression - opens new scope inside current

            if (!string.IsNullOrWhiteSpace(node.Alias))
            {
                if (!_scope.Tables.TryAdd(node.Alias, node)) // join current SelectExpression scope
                {
                    DuplicateTableIdentifierError(node.GetType(), node.Alias);
                }
            }
        }
        private void Bind(in TableJoinOperator node)
        {
            Bind(node.Expression1); //NOTE: { TableReference | TableExpression | TableJoinOperator }

            Bind(node.Expression2);

            if (node.On is not null) { Bind(node.On); }
        }
        private void Bind(in TableUnionOperator node)
        {
            if (node.Expression1 is SelectExpression select1)
            {
                Bind(in select1);
            }

            if (node.Expression2 is SelectExpression select2)
            {
                Bind(in select2);
            }
            else if (node.Expression2 is TableUnionOperator union)
            {
                Bind(in union);
            }

            if (node.Order is OrderClause order)
            {
                for (int i = 0; i < order.Expressions.Count; i++)
                {
                    if (order.Expressions[i].Expression is ColumnReference column)
                    {
                        BindColumn(in node, column.ColumnName, in column);

                        if (column.Binding is null)
                        {
                            RegisterBindingError(column.Token, column.Identifier);
                        }
                    }
                }

                if (order.Offset is not null)
                {
                    Bind(order.Offset);

                    if (order.Fetch is not null)
                    {
                        Bind(order.Fetch);
                    }
                }
            }
        }
        private void Bind(in TableReference node)
        {
            node.Binding = _scope.GetTableBinding(node.Identifier);
            
            if (node.Binding is null) // Try bind database schema table
            {
                Scope scope = _scope.Ancestor<UseStatement>();

                if (scope is not null)
                {
                    if (scope.Owner is UseStatement use)
                    {
                        EntityDefinition entity = _schema.GetSchema(use.Source, node.Identifier);

                        if (entity is not null)
                        {
                            if (!string.IsNullOrWhiteSpace(entity.DbName))
                            {
                                node.Binding = entity; // successful binding
                            }
                        }
                    }
                }
            }

            if (node.Binding is null)
            {
                RegisterBindingError(node.Token, node.Identifier);
            }
            else // successful binding - join current SelectExpression scope
            {
                if (!string.IsNullOrWhiteSpace(node.Alias))
                {
                    if (!_scope.Tables.TryAdd(node.Alias, node.Binding))
                    {
                        DuplicateTableIdentifierError(node.GetType(), node.Alias);
                    }
                }
                else
                {
                    if (!_scope.Tables.TryAdd(node.Identifier, node.Binding))
                    {
                        DuplicateTableIdentifierError(node.GetType(), node.Identifier);
                    }
                }
            }
        }
        #endregion

        #region "SELECT CLAUSES"
        private void Bind(in TopClause node)
        {
            Bind(node.Expression);
        }
        private void Bind(in WhereClause node)
        {
            Bind(node.Expression);
        }
        private void Bind(in GroupClause node)
        {
            for (int i = 0; i < node.Expressions.Count; i++)
            {
                Bind(node.Expressions[i]);
            }
        }
        private void Bind(in HavingClause node)
        {
            Bind(node.Expression);
        }
        private void Bind(in OnClause node)
        {
            Bind(node.Expression);
        }
        private void Bind(in OrderClause node)
        {
            for (int i = 0; i < node.Expressions.Count; i++)
            {
                Bind(node.Expressions[i]);
            }

            if (node.Offset is not null)
            {
                Bind(node.Offset);

                if (node.Fetch is not null)
                {
                    Bind(node.Fetch);
                }
            }
        }
        private void Bind(in OrderExpression node)
        {
            Bind(node.Expression);
        }
        private void Bind(in CaseExpression node)
        {
            foreach (WhenClause when in node.CASE)
            {
                Bind(in when);
            }

            if (node.ELSE is not null)
            {
                Bind(node.ELSE);
            }
        }
        private void Bind(in WhenClause node)
        {
            Bind(node.WHEN);
            Bind(node.THEN);
        }
        private void Bind(in FunctionExpression node)
        {
            SyntaxNode parameter;

            if (node.Parameters is not null)
            {
                int count = node.Parameters.Count;

                for (int i = 0; i < count; i++)
                {
                    parameter = node.Parameters[i];

                    Bind(in parameter);
                }
            }

            if (node.Over is not null)
            {
                Bind(node.Over);
            }
        }
        private void Bind(in OverClause node)
        {
            if (node.Partition is not null)
            {
                Bind(node.Partition);
            }
            if (node.Order is not null)
            {
                Bind(node.Order);
            }
            if (node.Preceding is not null || node.Following is not null)
            {
                if (node.Preceding is not null && node.Following is not null)
                {
                    Bind(node.Preceding);
                    Bind(node.Following);
                }
                else if (node.Preceding is not null)
                {
                    Bind(node.Preceding);
                }
            }
        }
        private void Bind(in WindowFrame node) { }
        private void Bind(in PartitionClause node)
        {
            for (int i = 0; i < node.Columns.Count; i++)
            {
                Bind(node.Columns[i]);
            }
        }
        private void Bind(in ValuesExpression node)
        {
            foreach (SyntaxNode value in node.Values)
            {
                Bind(in value);
            }
        }
        #endregion

        #region "COLUMN BINDING"
        private void Bind(in ColumnExpression node)
        {
            Bind(node.Expression);

            if (node.Expression is ColumnReference column)
            {
                // Поднимаем наверх источник данных для ColumnExpression

                if (column.Binding is PropertyDefinition property)
                {
                    node.Source = property; // Прямой источник данных
                }
                else if (column.Binding is ColumnExpression derived)
                {
                    node.Source = derived.Source; // Наследуемый по ссылочной иерархии источник данных
                }
            }
        }
        private void Bind(in ColumnReference node)
        {
            if (TryBindEnumValue(in node))
            {
                return; //NOTE: Функция возвращает true только в том случае, когда значение перечисления найдено
            }

            //NOTE: ColumnReference can be bound to either PropertyDefinition (direct) or ColumnExpression (derived)

            if (_scope.Columns.TryGetValue(node.Identifier, out object binding))
            {
                node.Binding = binding; // Сolumn identifier is already bound in the current scope
            }
            else
            {
                BindColumn(in node);

                if (node.Binding is not null) // successful binding
                {
                    _ = _scope.Columns.TryAdd(node.Identifier, node.Binding);
                }
            }
        }
        private void BindColumn(in ColumnReference column)
        {
            if (string.IsNullOrEmpty(column.TableAlias))
            {
                BindColumnToMultipleTables(in column); // Если синоним таблицы не указан
            }
            else
            {
                if (_scope.TryGetTableByAlias(column.TableAlias, out object table))
                {
                    BindColumn(in table, column.ColumnName, in column);
                }
                else
                {
                    TableAliasIsNotFound(column.TableAlias, column.Identifier);
                }
            }

            if (column.Binding is null)
            {
                RegisterBindingError(column.Token, column.Identifier);
            }
        }
        private bool TryBindEnumValue(in ColumnReference column)
        {
            if (string.IsNullOrEmpty(column.ValueName))
            {
                return false; // Перечисление.СтавкиНДС.БезНДС
            }

            Scope scope = _scope.Ancestor<UseStatement>();

            if (scope is not null)
            {
                if (scope.Owner is UseStatement use)
                {
                    Entity entity;

                    try
                    {
                        entity = _schema.GetEnumerationEntity(use.Source, column.Identifier);
                    }
                    catch
                    {
                        entity = Entity.Undefined;
                    }

                    if (entity.IsUndefined) // Перечисление не найдено
                    {
                        RegisterBindingError(column.Token, column.Identifier);

                        return false;
                    }
                    else if (entity.IsEmpty) // Значение перечисления не найдено
                    {
                        RegisterBindingError(column.Token, column.Identifier);

                        return false;
                    }

                    // successful binding

                    column.Binding = entity;

                    return true;
                }
            }

            return false;
        }
        private void BindColumnToMultipleTables(in ColumnReference column)
        {
            string columnName = column.Identifier;

            List<object> bound = new();
            List<object> tables = _scope.GetScopedTables();

            foreach (object item in tables)
            {
                column.Binding = null;

                BindColumn(in item, in columnName, in column);

                if (column.Binding is not null)
                {
                    bound.Add(column.Binding);
                }
            }

            if (bound.Count == 0)
            {
                column.Binding = null; // Failed to bind
            }
            else if (bound.Count > 1)
            {
                column.Binding = null;

                AmbiguousColumnNameError(columnName);
            }
            else // successful binding
            {
                column.Binding = bound[0];
            }
        }
        private void BindColumn(in object source, in string identifier, in ColumnReference column)
        {
            if (source is CommonTableExpression common)
            {
                BindColumn(in common, in identifier, in column);
            }
            else if (source is EntityDefinition entity)
            {
                BindColumn(in entity, in identifier, in column);
            }
            else if (source is TableExpression derived)
            {
                BindColumn(in derived, in identifier, in column);
            }
            else if (source is TableVariableExpression variable)
            {
                BindColumn(in variable, in identifier, in column);
            }
            else if (source is TemporaryTableExpression temporary)
            {
                BindColumn(in temporary, in identifier, in column);
            }
            else if (source is TableUnionOperator union)
            {
                BindColumn(in union, in identifier, in column); // ORDER BY clause columns of the UNION operator
            }
        }
        private void BindColumn(in TableExpression table, in string identifier, in ColumnReference column)
        {
            if (table.Expression is SelectExpression select)
            {
                BindColumn(in select, in identifier, in column);
            }
            else if (table.Expression is TableUnionOperator union)
            {
                BindColumn(in union, in identifier, in column);
            }
        }
        private void BindColumn(in TableUnionOperator union, in string identifier, in ColumnReference column)
        {
            // Used to bind ORDER BY clause columns of the UNION operator

            if (union.Expression1 is SelectExpression select)
            {
                BindColumn(in select, in identifier, in column);
            }
        }
        private void BindColumn(in CommonTableExpression table, in string identifier, in ColumnReference column)
        {
            if (table.Expression is SelectExpression select)
            {
                BindColumn(in select, in identifier, in column);
            }
            else if (table.Expression is TableUnionOperator union)
            {
                BindColumn(in union, in identifier, in column);
            }
        }
        private void BindColumn(in TableVariableExpression table, in string identifier, in ColumnReference column)
        {
            if (table.Expression is SelectExpression select)
            {
                BindColumn(in select, in identifier, in column);
            }
            else if (table.Expression is TableUnionOperator union)
            {
                BindColumn(in union, in identifier, in column);
            }
        }
        private void BindColumn(in TemporaryTableExpression table, in string identifier, in ColumnReference column)
        {
            if (table.Expression is SelectExpression select)
            {
                BindColumn(in select, in identifier, in column);
            }
            else if (table.Expression is TableUnionOperator union)
            {
                BindColumn(in union, in identifier, in column);
            }
        }
        private void BindColumn(in SelectExpression table, in string identifier, in ColumnReference column)
        {
            string columnName = string.Empty;

            foreach (ColumnExpression expression in table.Columns)
            {
                if (!string.IsNullOrEmpty(expression.Alias))
                {
                    columnName = expression.Alias;
                }
                else if (expression.Expression is ColumnReference reference)
                {
                    columnName = reference.ColumnName;
                }

                if (columnName == identifier)
                {
                    column.Binding = expression; return;
                }
            }
        }
        private void BindColumn(in EntityDefinition entity, in string identifier, in ColumnReference column)
        {
            foreach (PropertyDefinition property in entity.Properties)
            {
                if (property.Name == identifier)
                {
                    column.Binding = property; return;
                }
            }
        }

        //private void BindColumn(in OutputClause output, in string identifier, in ColumnReference column)
        //{
        //    if (output is null) { return; }

        //    string columnName = string.Empty;

        //    foreach (ColumnExpression expression in output.Columns)
        //    {
        //        if (!string.IsNullOrEmpty(expression.Alias))
        //        {
        //            columnName = expression.Alias;
        //        }
        //        else if (expression.Expression is ColumnReference reference)
        //        {
        //            reference.GetColumnIdentifiers(out string _, out columnName);
        //        }

        //        if (columnName == identifier)
        //        {
        //            column.Binding = expression; return; // success
        //        }
        //    }
        //}
        //private void BindColumn(in InsertStatement table, in string identifier, in ColumnReference column)
        //{
        //    if (table.Output is not null) { BindColumn(table.Output, in identifier, in column); }
        //}
        //private void BindColumn(in UpdateStatement table, in string identifier, in ColumnReference column)
        //{
        //    if (table.Output is not null) { BindColumn(table.Output, in identifier, in column); }
        //}
        //private void BindColumn(in DeleteStatement table, in string identifier, in ColumnReference column)
        //{
        //    if (table.Output is not null) { BindColumn(table.Output, in identifier, in column); }
        //}

        #endregion

        private void Bind(in PrintStatement node)
        {
            Bind(node.Expression);
        }
        private void Bind(in ReturnStatement node)
        {
            Scope scope = _scope.Ancestor<TryStatement>();

            if (scope is not null)
            {
                RegisterSyntaxError(node.Token, "Control cannot leave the body of a FINALLY clause");
            }

            Bind(node.Expression);
        }

        private void Bind(in InsertStatement node)
        {
            _scope = _scope.OpenScope(node);

            Scope scope = _scope.Ancestor<UseStatement>();

            if (scope is not null && scope.Owner is UseStatement use)
            {
                node.Use = use;
                node.YearOffset = _schema.GetYearOffset(use.Source);
            }

            if (node.CommonTables is not null)
            {
                Bind(node.CommonTables);
            }

            if (node.Source is not null) { Bind(node.Source); }
            if (node.Target is not null) { Bind(node.Target); }

            foreach (ColumnExpression mapping in node.Values)
            {
                Bind(in mapping);
            }

            if (node.Order is not null && node.Order.Expressions is not null)
            {
                foreach (OrderExpression order in node.Order.Expressions)
                {
                    if (order.Expression is ColumnReference column)
                    {
                        Bind(in column);
                    }
                }
            }

            _scope = _scope.CloseScope();
        }
        private void Bind(in ConsumeStatement node)
        {
            if (node.IsDatabaseSource)
            {
                _scope = _scope.OpenScope(node);

                Scope scope = _scope.Ancestor<UseStatement>();

                if (scope is not null && scope.Owner is UseStatement use)
                {
                    node.Use = use;
                }

                if (node.From is not null) { Bind(node.From); }

                for (int i = 0; i < node.Columns.Count; i++)
                {
                    Bind(node.Columns[i]);
                }

                if (node.Top is not null) { Bind(node.Top); }
                if (node.Into is not null) { Bind(node.Into.Value); }
                if (node.Where is not null) { Bind(node.Where); }
                if (node.Order is not null) { Bind(node.Order); }

                BindOutputSchema(node, node.Into); //NOTE: defines INTO variable data schema

                _scope = _scope.CloseScope();
            }
            else // RabbitMQ or Apache Kafka
            {
                if (node.Into is not null) { Bind(node.Into.Value); }
            }
            
            if (node.Statements is not null)
            {
                Bind(node.Statements);
            }
        }
        
        #region "APPLY AND REVOKE SEQUENCE"
        private void Bind(in ApplySequenceStatement node)
        {
            Bind(node.Table);

            BindColumn(node.Table.Binding, node.Column.Identifier, node.Column);
        }
        private void Bind(in RevokeSequenceStatement node)
        {
            Bind(node.Table);
        }
        #endregion

        #region "CREATE AND DROP TABLE TYPE"
        private void Bind(in CreateTypeStatement node)
        {
            Bind(node.Table);
        }
        private void Bind(in DropTypeStatement node)
        {
            Bind(node.Table);
        }
        #endregion

        #region "ALGORITHMIC STATEMENTS - CODE FLOW CONTROL"
        private void Bind(in IfStatement node)
        {
            Bind(node.IF);

            DataType condition = node.IF.InferType();

            if (!condition.IsBoolean)
            {
                RegisterBindingError(node.Token, "Condition expression must evaluate to boolean type");
            }
            
            Bind(node.THEN);

            if (node.ELSE is not null)
            {
                Bind(node.ELSE);
            }
        }
        private void Bind(in ForStatement node)
        {
            _scope = _scope.OpenScope(node);

            Bind(node.Iterator);
            Bind(node.Variable);
            Bind(node.Statements);

            _scope = _scope.CloseScope();
        }
        private void Bind(in WhileStatement node)
        {
            _scope = _scope.OpenScope(node);

            Bind(node.Condition);

            DataType condition = node.Condition.InferType();

            if (!condition.IsBoolean)
            {
                RegisterBindingError(node.Token, "Condition expression must evaluate to boolean type");
            }

            Bind(node.Statements);

            _scope = _scope.CloseScope();
        }
        private void Bind(in BreakStatement node)
        {
            Scope scope = _scope.Ancestor<ForStatement>();

            scope ??= _scope.Ancestor<WhileStatement>();

            if (scope is null)
            {
                RegisterSyntaxError(node.Token, "FOR or WHILE scope missing");
            }

            scope = _scope.Ancestor<TryStatement>();

            if (scope is not null)
            {
                RegisterSyntaxError(node.Token, "Control cannot leave the body of a FINALLY clause");
            }
        }
        private void Bind(in ContinueStatement node)
        {
            Scope scope = _scope.Ancestor<ForStatement>();

            scope ??= _scope.Ancestor<WhileStatement>();

            if (scope is null)
            {
                RegisterSyntaxError(node.Token, "FOR or WHILE scope missing");
            }

            scope = _scope.Ancestor<TryStatement>();

            if (scope is not null)
            {
                RegisterSyntaxError(node.Token, "Control cannot leave the body of a FINALLY clause");
            }
        }
        private void Bind(in TryStatement node)
        {
            Bind(node.TRY);

            if (node.CATCH is not null) { Bind(node.CATCH); }

            if (node.FINALLY is not null && node.FINALLY.Count > 0)
            {
                _scope = _scope.OpenScope(node);
                
                Bind(node.FINALLY); // CS0157: cannot leave finally clause 

                _scope = _scope.CloseScope();
            }
        }
        private void Bind(in ThrowStatement node)
        {
            Scope scope = _scope.Ancestor<TryStatement>();

            if (scope is not null)
            {
                RegisterSyntaxError(node.Token, "Control cannot leave the body of a FINALLY clause");
            }

            Bind(node.Expression);

            DataType expression = node.Expression.InferType();

            if (!expression.IsString)
            {
                RegisterBindingError(node.Token, "THROW expression must evaluate to string type");
            }
        }
        #endregion

        #region "SELECT STAR COLUMNS"
        private void TransformStarColumns(in SelectExpression select)
        {
            ColumnExpression column;
            List<ColumnExpression> columns = select.Columns;
            
            Dictionary<string, int> stars = new();

            for (int i = 0; i < columns.Count; i++)
            {
                column = columns[i];

                if (column.Expression is StarExpression)
                {
                    if (!stars.TryAdd("*", i))
                    {
                        DuplicateStarColumnError("*");
                    }
                }
                else if (column.Expression is ColumnReference reference)
                {
                    if (reference.ColumnName.Equals("*", StringComparison.Ordinal))
                    {
                        if (!stars.TryAdd(reference.TableAlias, i))
                        {
                            DuplicateStarColumnError(reference.Identifier);
                        }
                    }
                }
            }

            if (stars.Count == 0) { return; } // star columns not found

            if (stars.Count > 1) //FIXME: allow multiple aliased star columns
            {
                RegisterSyntaxError(Token.SELECT, "Only one star column is allowed."); return;
            }

            foreach (var star in stars)
            {
                string alias = star.Key == "*" ? null : star.Key;

                List<object> tables = null;

                if (alias is not null)
                {
                    if (!_scope.TryGetTableByAlias(in alias, out object target))
                    {
                        TableAliasIsNotFound(alias, $"{alias}.*"); return;
                    }

                    tables = new List<object>() { target };
                }
                else
                {
                    tables = _scope.GetScopedTables();
                }

                if (tables.Count == 0)
                {
                    RegisterBindingError(Token.SELECT, alias is null ? "*" : string.Format("{0}.*", alias));
                }

                columns = new List<ColumnExpression>();

                foreach (object table in tables)
                {
                    if (table is EntityDefinition entity)
                    {
                        GetStarColumns(in entity, in alias, in columns);
                    }
                    else if (table is TableExpression derived)
                    {
                        GetStarColumns(in derived, in alias, in columns);
                    }
                    else if (table is CommonTableExpression common)
                    {
                        GetStarColumns(in common, in alias, in columns);
                    }
                }

                if (columns.Count > 0)
                {
                    select.Columns.RemoveAt(star.Value);

                    select.Columns.InsertRange(star.Value, columns);
                }
            }
        }
        private void GetStarColumns(in EntityDefinition table, in string alias, in List<ColumnExpression> columns)
        {
            foreach (PropertyDefinition property in table.Properties)
            {
                ColumnReference reference = new()
                {
                    //Binding = property,
                    Identifier = string.IsNullOrEmpty(alias)
                        ? property.Name
                        : string.Format("{0}.{1}", alias, property.Name)
                };

                ColumnExpression column = new()
                {
                    //Source = property,
                    //Alias = property.Name,
                    Expression = reference
                };

                // Для стандартных колонок устанавливается парсером: see Parser.column()
                // Нужно для доступа к Alias при генерации SQL
                reference.Parent = column;

                columns.Add(column);
            }
        }
        private void GetStarColumns(in CommonTableExpression table, in string alias, in List<ColumnExpression> columns)
        {
            if (table.Expression is SelectExpression select)
            {
                GetStarColumns(in select, in alias, in columns);
            }
            else if (table.Expression is TableUnionOperator union)
            {
                GetStarColumns(in union, in alias, in columns);
            }
        }
        private void GetStarColumns(in TableExpression table, in string alias, in List<ColumnExpression> columns)
        {
            if (table.Expression is SelectExpression select)
            {
                GetStarColumns(in select, in alias, in columns);
            }
            else if (table.Expression is TableUnionOperator union)
            {
                GetStarColumns(in union, in alias, in columns);
            }
        }
        private void GetStarColumns(in TableUnionOperator table, in string alias, in List<ColumnExpression> columns)
        {
            if (table.Expression1 is SelectExpression select)
            {
                GetStarColumns(in select, in alias, in columns);
            }
        }
        private void GetStarColumns(in SelectExpression table, in string alias, in List<ColumnExpression> columns)
        {
            string columnName = string.Empty;

            foreach (ColumnExpression source in table.Columns)
            {
                if (!string.IsNullOrEmpty(source.Alias))
                {
                    columnName = source.Alias;
                }
                else if (source.Expression is ColumnReference reference)
                {
                    columnName = reference.ColumnName;
                }

                ColumnReference target = new()
                {
                    //Binding = column,
                    Identifier = string.IsNullOrEmpty(alias)
                        ? columnName
                        : string.Format("{0}.{1}", alias, columnName)
                };

                ColumnExpression column = new()
                {
                    //Source = property,
                    //Alias = property.Name,
                    Expression = target
                };

                // Для стандартных колонок устанавливается парсером: see Parser.column()
                // Нужно для доступа к Alias при генерации SQL
                target.Parent = column;

                columns.Add(column);
            }
        }
        #endregion
    }
}