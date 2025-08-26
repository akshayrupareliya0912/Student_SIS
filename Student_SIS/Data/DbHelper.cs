using Microsoft.Data.SqlClient;

namespace Student_SIS.Data
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration c)
        {
            _connectionString = c.GetConnectionString("DefaultConnection");
        }

        public SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);
            return connection;
        }
    }
}
