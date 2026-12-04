
using Microsoft.Data.SqlClient;

namespace ChickenEggSystem.DAL
{
    public class DatabaseConnection
    {
        private static readonly string connectionString =
            @"Data Source=IKARIMSI\SQLEXPRESS;
              Initial Catalog=ChickenEggSystemNotfinal;
              Integrated Security=True;
              Encrypt=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
