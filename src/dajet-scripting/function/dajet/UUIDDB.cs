using DaJet.Scripting.Model;
using DaJet.TypeSystem;

namespace DaJet.Scripting
{
    public sealed class UUIDDB : Function
    {
        public override DataType GetReturnType(in FunctionExpression node)
        {
            return DataType.Uuid();
        }
        public override PropertyDefinition InferProperty(in FunctionExpression node)
        {
            PropertyDefinition property = new()
            {
                Type = GetReturnType(in node),
                Purpose = PropertyPurpose.Property
            };

            property.Columns.Add(new ColumnDefinition()
            {
                Type = DataType.Binary(16),
                Purpose = ColumnPurpose.Value
            });

            return property;
        }
    }
}