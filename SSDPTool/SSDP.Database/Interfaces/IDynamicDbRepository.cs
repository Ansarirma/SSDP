using System.Data;

namespace SSDP.Database.Interfaces;

public interface IDynamicDbRepository
{
    Task<DataTable> ExecuteStoredProcedureAsync(string connectionString, string procedureName, IDictionary<string, object>? parameters = null);
    Task<int> ExecuteNonQueryAsync(string connectionString, string procedureName, IDictionary<string, object>? parameters = null);
}
