using MySql.Data.MySqlClient;

namespace POPS.SQL
{
    public interface IDatabaseService
    {
        Task<MySqlDataReader> ExecuteReaderAsync(string query);
        Task<int> ExecuteNonQueryAsync(string query);
    }

}
