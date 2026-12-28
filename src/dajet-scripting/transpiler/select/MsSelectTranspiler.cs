using DaJet.Data;

namespace DaJet.Scripting
{
    public sealed class MsSelectTranspiler : SelectTranspiler
    {
        // the implementation is based on Microsoft SQL Server syntax
        public override DataSourceType Dialect { get { return DataSourceType.SqlServer; } }
    }
}