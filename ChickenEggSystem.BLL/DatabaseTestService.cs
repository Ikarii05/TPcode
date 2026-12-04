 
using System;
using ChickenEggSystem.DAL;

namespace ChickenEggSystem.BLL
{
    public class DatabaseTestService
    {
        public string TestConnection()
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    return "Database connection successful!";
                }
            }
            catch (Exception ex)
            {
                return "Database connection failed: " + ex.Message;
            }
        }
    }
}
