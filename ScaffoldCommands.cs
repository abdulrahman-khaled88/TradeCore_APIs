namespace TradeCore_APIs
{
    using System.Diagnostics;

    public class ScaffoldCommands
    {
        public const string ScaffoldDbContextCommand =
            "dotnet ef dbcontext scaffold \"Name=DefaultConnection\" Microsoft.EntityFrameworkCore.SqlServer --output-dir Entities --context TradeCoreDbContext --context-dir Data --force";
    }

}

