using DaJet.Data;
using DaJet.TypeSystem;

namespace DaJet.Scripting.Model
{
    public sealed class ColumnReference : SyntaxNode
    {
        private string _identifier = string.Empty;
        private string _table = string.Empty;
        private string _column = string.Empty;
        private string _value = string.Empty;
        public ColumnReference() { Token = Token.Column; }
        /// <summary>
        /// SELECT clause column expression assigned by parser.
        /// <br>See: <see cref="Parser.column()"/></br>
        /// </summary>
        public ColumnExpression Parent { get; set; }
        ///<summary>Полный идентификатор колонки, например:<br/>
        ///1. Колонка [column name]<br/>
        ///2. Таблица.Колонка [table alias].[column name]<br/>
        ///3. Перечисление.СтавкиНДС.БезНДС [enumeration value]</summary>
        public string Identifier
        {
            get { return _identifier; }
            set
            {
                _identifier = value ?? string.Empty;

                StringSplitOptions TrimAndRemoveEmpty = StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries;

                Span<Range> names = stackalloc Range[3];

                int count = _identifier.Split(names, '.', TrimAndRemoveEmpty);

                if (count == 1)
                {
                    _column = _identifier[names[0]];
                }
                else if (count > 1)
                {
                    _table = _identifier[names[0]];
                    _column = _identifier[names[1]];
                }
                
                _value = count > 2 ? _identifier[names[2]] : string.Empty;
            }
        }
        ///<summary>Синоним или имя таблицы, которой принадлежит колонка<br/>
        ///Может быть не указано (выводится из контекста)</summary>
        public string TableAlias { get { return _table; } }
        ///<summary>Собственное имя колонки или ссылка на колонку другой таблицы</summary>
        public string ColumnName { get { return _column; } }
        ///<summary>Имя значения перечисления</summary>
        public string ValueName { get { return _value; } }
        public object Binding { get; set; } // PropertyDefinition | ColumnExpression | Entity (enumeration value)
        public override string ToString()
        {
            return $"[{Token}: {Identifier}]";
        }

        /// <summary>
        /// Трансформирует колонку составного типа в колонку одного заданного типа.
        /// </summary>
        /// <param name="source">Метаданные конкретной колонки составного типа.</param>
        /// <returns></returns>
        public ColumnReference ToSingleColumnReference(in ColumnDefinition source)
        {
            string columnName = this.ColumnName;
            string identifier = this.Identifier;

            if (source.Purpose != ColumnPurpose.Value)
            {
                string suffix = source.Purpose.GetSuffix();

                columnName = string.Format("{0}_{1}", columnName, suffix);
                identifier = string.Format("{0}_{1}", identifier, suffix);
            }

            PropertyDefinition binding = new()
            {
                Columns =
                [
                    new ColumnDefinition()
                    {
                        Name = columnName,
                        Type = source.Type,
                        Purpose = source.Purpose
                    }
                ]
            };

            return new ColumnReference()
            {
                Binding = binding,
                Identifier = identifier
            };
        }

        private ColumnReference ToSingleColumnReference(ColumnPurpose purpose)
        {
            throw new NotImplementedException();

            //ColumnDefinition source;
            //ColumnReference identity = null;

            //if (column.Binding is PropertyDefinition property) // Прямой источник данных
            //{
            //    source = property.GetColumnByPurpose(ColumnPurpose.Value);

            //    source ??= property.GetColumnByPurpose(ColumnPurpose.Identity);

            //    if (source is not null)
            //    {
            //        PropertyDefinition binding = new() { Columns = [source] };

            //        identity = new ColumnReference()
            //        {
            //            Binding = binding,
            //            Identifier = column.Identifier
            //        };
            //    }
            //}
            //else if (column.Binding is ColumnExpression derived) // Наследуемый источник данных
            //{
            //    if (derived.Source is not null)
            //    {
            //        property = derived.Source;

            //        source = property.GetColumnByPurpose(ColumnPurpose.Value);

            //        source ??= property.GetColumnByPurpose(ColumnPurpose.Identity);

            //        if (source is not null)
            //        {
            //            identity = column.ToSingleColumnReference(in source);
            //        }
            //    }
            //    else // Константа, параметр, функция или выражение
            //    {
            //        throw new InvalidOperationException("[UUID1C] The function parameter must be a database column reference.");
            //    }
            //}
            //else if (column.Binding is Entity value) // enumeration value
            //{
            //    //TODO: create scalar value !?
            //}

            //if (identity is null)
            //{
            //    throw new InvalidOperationException($"Database column '{this.Identifier}' must be of either 'entity' or 'uuid' data type.");
            //}

            //return identity;
        }

        /// <summary>
        /// Метод аналогичен <see cref="SelectTranspiler.Visit(in ColumnReference, in System.Text.StringBuilder)"/>
        /// </summary>
        public PropertyDefinition PrepareTranspilation(DataSourceType dialect)
        {
            if (Binding is PropertyDefinition property) // Прямой источник данных
            {
                return TranspileTableColumn(in property);
            }
            
            if (Binding is ColumnExpression derived) // Наследуемый источник данных
            {
                if (derived.Source is not null) 
                {
                    return TranspileDerivedColumn(derived.Source);
                }

                // CASE, константа, параметр, функция или выражение
                return TranspileDerivedExpression(in derived);
            }
            
            if (Binding is Entity value) // enumeration value
            {
                return TranspileConstantValue(value, dialect);
            }

            return null; // column reference is not bound to data source
        }
        private PropertyDefinition TranspileTableColumn(in PropertyDefinition source)
        {
            PropertyDefinition property = new()
            {
                Name = source.Name,
                Type = source.Type,
                Purpose = source.Purpose
            };

            string name;
            ColumnDefinition column;
            List<ColumnDefinition> columns = source.Columns;

            for (int i = 0; i < columns.Count; i++)
            {
                column = columns[i];

                name = string.IsNullOrEmpty(TableAlias)
                    ? column.Name
                    : string.Format("{0}.{1}", TableAlias, column.Name);

                if (Parent is ColumnExpression parent) // SELECT clause column
                {
                    string alias = string.IsNullOrEmpty(parent.Alias) ? source.Name : parent.Alias;

                    if (columns.Count == 1) // single column
                    {
                        name = string.Format("{0} AS {1}", name, alias);
                    }
                    else // multiple columns
                    {
                        name = string.Format("{0} AS {1}_{2}", name, alias, column.Purpose.GetSuffix());
                    }
                }

                property.Columns.Add(new ColumnDefinition()
                {
                    Name = name,
                    Type = column.Type,
                    Purpose = column.Purpose
                });
            }

            return property;
        }
        private PropertyDefinition TranspileDerivedColumn(in PropertyDefinition source)
        {
            PropertyDefinition property = new()
            {
                Name = source.Name,
                Type = source.Type,
                Purpose = source.Purpose
            };

            ColumnDefinition column;
            List<ColumnDefinition> columns = source.Columns;

            for (int i = 0; i < columns.Count; i++)
            {
                column = columns[i];

                string name;
                string alias = null;

                if (Parent is ColumnExpression parent) // SELECT clause column
                {
                    alias = parent.Alias;
                }

                if (columns.Count == 1) // single column
                {
                    name = Identifier;

                    if (!string.IsNullOrEmpty(alias))
                    {
                        name = string.Format("{0} AS {1}", name, alias);
                    }
                }
                else // multiple columns
                {
                    name = string.Format("{0}_{1}", Identifier, column.Purpose.GetSuffix());

                    if (!string.IsNullOrEmpty(alias))
                    {
                        name = string.Format("{0} AS {1}_{2}", name, alias, column.Purpose.GetSuffix());
                    }
                }

                property.Columns.Add(new ColumnDefinition()
                {
                    Name = name,
                    Type = column.Type,
                    Purpose = column.Purpose
                });
            }

            return property;
        }
        private PropertyDefinition TranspileDerivedExpression(in ColumnExpression derived)
        {
            //NOTE: Должно возвращать простое значение (одна колонка)

            //TODO: Выражение CASE может возвращать свойства объектов составного типа (несколько полей).
            // Плюс следует учитывать (не реализовано) специфичную для 1С операцию "расширения типа",
            // когда CASE возвращает разные типы данных в THEN и ELSE, они образуют составной тип данных.

            PropertyDefinition property = new()
            {
                Name = Identifier,
                Type = DataType.Undefined, // derived.InferType()
                Purpose = PropertyPurpose.Property
            };

            string name = Identifier;

            if (Parent is ColumnExpression parent) // SELECT clause column
            {
                if (!string.IsNullOrEmpty(parent.Alias))
                {
                    name = string.Format("{0} AS {1}", name, parent.Alias);
                }
            }
            
            property.Columns.Add(new ColumnDefinition()
            {
                Name = name,
                Type = DataType.Undefined, // derived.InferType()
                Purpose = ColumnPurpose.Value
            });

            return property;
        }
        private PropertyDefinition TranspileConstantValue(Entity value, DataSourceType dialect)
        {
            PropertyDefinition property = new()
            {
                Name = Identifier,
                Purpose = PropertyPurpose.Property
            };

            // Значения перечислений хранятся в метаданных в формате 1С, а не базы данных

            Guid uuid = UuidConverter.CONVERT_UUID_1C_TO_DB(value);

            string name = (dialect == DataSourceType.PostgreSql)
                ? $"E'\\\\x{Convert.ToHexStringLower(uuid.ToByteArray())}'::bytea"
                : $"0x{Convert.ToHexStringLower(uuid.ToByteArray())}"; // MS SQL Server

            if (Parent is ColumnExpression parent) // SELECT clause column
            {
                if (!string.IsNullOrEmpty(parent.Alias))
                {
                    name = string.Format("{0} AS {1}", name, parent.Alias);
                }
            }
            
            property.Columns.Add(new ColumnDefinition()
            {
                Name = name,
                Type = DataType.Uuid(),
                Purpose = ColumnPurpose.Value
            });

            return property;
        }
    }
}