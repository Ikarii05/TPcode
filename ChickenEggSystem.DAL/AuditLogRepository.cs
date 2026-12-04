
using System;
using Microsoft.Data.SqlClient;

namespace ChickenEggSystem.DAL
{
    public class AuditLogRepository
    {
        public void AddLog(
            int userID,
            string actionType,
            string tableName,
            string recordID,
            string description,
            string oldValue,
            string newValue)
        {
            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO dbo.AuditLogs
                    (
                        UserID,
                        ActionType,
                        TableName,
                        RecordID,
                        Description,
                        OldValue,
                        NewValue,
                        ActionDate
                    )
                    VALUES
                    (
                        @UserID,
                        @ActionType,
                        @TableName,
                        @RecordID,
                        @Description,
                        @OldValue,
                        @NewValue,
                        SYSDATETIME()
                    );";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    command.Parameters.AddWithValue(
                        "@ActionType", actionType);

                    command.Parameters.AddWithValue(
                        "@TableName", tableName);

                    command.Parameters.AddWithValue(
                        "@RecordID", recordID);

                    command.Parameters.AddWithValue(
                        "@Description", description);

                    command.Parameters.AddWithValue(
                        "@OldValue", (object)oldValue ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@NewValue", (object)newValue ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
