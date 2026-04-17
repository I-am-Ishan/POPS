using MySql.Data.MySqlClient;
using System.Data;

namespace POPS.SQL
{
    public class DatabaseService : IDatabaseService
    {
        private readonly string connString =
            "Server=misdb.wright.edu;Database=w054ixd_POPS;Uid=w054ixd;Pwd=vhYx2osqVSI;";

        public async Task<MySqlDataReader> ExecuteReaderAsync(string query)
        {
            var connection = new MySqlConnection(connString);
            await connection.OpenAsync();
            var command = new MySqlCommand(query, connection);
            return await command.ExecuteReaderAsync(CommandBehavior.CloseConnection);
        }

        public async Task<int> ExecuteNonQueryAsync(string query)
        {
            using var connection = new MySqlConnection(connString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(query, connection);
            return await command.ExecuteNonQueryAsync();
        }
    }

}
