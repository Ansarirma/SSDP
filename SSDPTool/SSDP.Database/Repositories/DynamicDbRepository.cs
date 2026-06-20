using Microsoft.Data.SqlClient;
using System.Data;
using SSDP.Database.Interfaces;

namespace SSDP.Database.Repositories;

public class DynamicDbRepository : IDynamicDbRepository
{
    public async Task<DataTable> ExecuteStoredProcedureAsync(string connectionString, string procedureName, IDictionary<string, object>? parameters = null)
    {
        var dataTable = new DataTable();
        using (var connection = new SqlConnection(connectionString))
        {
            using (var command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }

                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    dataTable.Load(reader);
                }
            }
        }
        return dataTable;
    }

    public async Task<int> ExecuteNonQueryAsync(string connectionString, string procedureName, IDictionary<string, object>? parameters = null)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            using (var command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }

                await connection.OpenAsync();
                return await command.ExecuteNonQueryAsync();
            }
        }
    }
}
