using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.RegularExpressions;

namespace SSDP.Database;

public class NolockInterceptor : DbCommandInterceptor
{
    private static readonly Regex TableAliasRegex = new Regex(@"(?<tableAlias>FROM \[.*?\] AS \[.*?\]|JOIN \[.*?\] AS \[.*?\])", RegexOptions.IgnoreCase | RegexOptions.Multiline);

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command, 
        CommandEventData eventData, 
        InterceptionResult<DbDataReader> result)
    {
        if (command.CommandText.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
        {
            // Simple heuristic to add WITH (NOLOCK) to SELECT statements
            // Note: This is a basic implementation and might need refinement for complex queries
            command.CommandText = command.CommandText.Replace(" FROM ", " FROM ", StringComparison.OrdinalIgnoreCase);
            
            // This is a more robust way to append NOLOCK to tables in EF Core generated SQL
            command.CommandText = TableAliasRegex.Replace(command.CommandText, "${tableAlias} WITH (NOLOCK)");
        }
        
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, 
        CommandEventData eventData, 
        InterceptionResult<DbDataReader> result, 
        CancellationToken cancellationToken = default)
    {
        if (command.CommandText.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
        {
            command.CommandText = TableAliasRegex.Replace(command.CommandText, "${tableAlias} WITH (NOLOCK)");
        }
        
        return new ValueTask<InterceptionResult<DbDataReader>>(result);
    }
}
