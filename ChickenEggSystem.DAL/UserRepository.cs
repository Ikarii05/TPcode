
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ChickenEggSystem.DAL
{
    public class UserRepository
    {

        public string RegisterUser(
            string fullName,
            string username,
            string password)
        {
            try
            {
                using (SqlConnection connection =
                       DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.Users
                        WHERE Username = @Username;";

                    using (SqlCommand checkCommand =
                           new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue(
                            "@Username", username);

                        int count = Convert.ToInt32(
                            checkCommand.ExecuteScalar());

                        if (count > 0)
                        {
                            return "Username already exists!";
                        }

                        string insertQuery = @"
                        INSERT INTO dbo.Users
                        (
                            RoleID,
                            FullName,
                            Username,
                            PasswordHash,
                            IsActive,
                            ApprovalStatus,
                            DateCreated
                        )
                        VALUES
                        (
                            NULL,
                            @FullName,
                            @Username,
                            @Password,
                            0,
                            'Pending',
                            SYSDATETIME()
                        );";

                        using (SqlCommand insertCommand =
                               new SqlCommand(insertQuery, connection))
                        {
                            insertCommand.Parameters.AddWithValue(
                                "@FullName", fullName);

                            insertCommand.Parameters.AddWithValue(
                                "@Username", username);

                            insertCommand.Parameters.AddWithValue(
                                "@Password", password);

                            int rows = insertCommand.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                return "Registration successful! " +
                                       "Please wait for Administrator approval.";
                            }
                        }
                    }

                    return "Registration failed.";
                }
            }
            catch (Exception ex)
            {
                return "Registration error: " + ex.Message;
            }
        }


        public DataTable LoginUser(string username, string password)
        {
            DataTable userTable = new DataTable();

            try
            {
                using (SqlConnection connection =
                       DatabaseConnection.GetConnection())
                {
                    string query = @"
                SELECT
                    U.UserID,
                    U.FullName,
                    U.Username,
                    R.RoleID,
                    R.RoleName
                FROM dbo.Users AS U
                INNER JOIN dbo.Roles AS R
                    ON U.RoleID = R.RoleID
                WHERE U.Username = @Username
                  AND U.PasswordHash = @Password
                  AND U.IsActive = 1
                  AND U.ApprovalStatus = 'Approved';";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username", username);

                        command.Parameters.AddWithValue(
                            "@Password", password);

                        using (SqlDataAdapter adapter =
                               new SqlDataAdapter(command))
                        {
                            adapter.Fill(userTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Login failed: " + ex.Message, ex);
            }

            return userTable;
        }

        public DataTable GetAllUsers()
        {
            DataTable userTable = new DataTable();

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                U.UserID,
                U.FullName,
                U.Username,
                ISNULL(R.RoleName, 'Not Assigned') AS RoleName,
                U.IsActive,
                U.ApprovalStatus,
                U.DateCreated
            FROM dbo.Users AS U
            LEFT JOIN dbo.Roles AS R
                ON U.RoleID = R.RoleID
            ORDER BY
                CASE
                    WHEN U.ApprovalStatus = 'Pending' THEN 0
                    ELSE 1
                END,
                U.DateCreated DESC;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(command))
                    {
                        adapter.Fill(userTable);
                    }
                }
            }

            return userTable;
        }

        public bool ApproveUser(int userID)
        {
            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.Users
            SET ApprovalStatus = 'Approved',
                IsActive = 1
            WHERE UserID = @UserID
              AND ApprovalStatus = 'Pending'
              AND (
                  RoleID IS NULL
                  OR RoleID <> (
                      SELECT RoleID
                      FROM dbo.Roles
                      WHERE RoleName = 'Administrator'
                  )
              );";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool RejectUser(int userID)
        {
            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.Users
            SET ApprovalStatus = 'Rejected',
                IsActive = 0
            WHERE UserID = @UserID
              AND ApprovalStatus = 'Pending'
              AND (
                  RoleID IS NULL
                  OR RoleID <> (
                      SELECT RoleID
                      FROM dbo.Roles
                      WHERE RoleName = 'Administrator'
                  )
              );";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllRoles()
        {
            DataTable roleTable = new DataTable();

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT RoleID, RoleName
            FROM dbo.Roles
            ORDER BY RoleName;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(command))
                    {
                        adapter.Fill(roleTable);
                    }
                }
            }

            return roleTable;
        }

        public bool AssignRole(int userID, int roleID)
        {
            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.Users
            SET RoleID = @RoleID
            WHERE UserID = @UserID
              AND ApprovalStatus = 'Approved'
              AND (
    RoleID IS NULL
    OR RoleID <> (
        SELECT RoleID
        FROM dbo.Roles
        WHERE RoleName = 'Administrator'
    )
)
              AND @RoleID <> (
                  SELECT RoleID
                  FROM dbo.Roles
                  WHERE RoleName = 'Administrator'
              );";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@RoleID", roleID);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }


        public bool ActivateUser(int userID)
        {
            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.Users
            SET IsActive = 1
            WHERE UserID = @UserID
              AND ApprovalStatus = 'Approved'
              AND RoleID IS NOT NULL
              AND RoleID <> (
                  SELECT RoleID
                  FROM dbo.Roles
                  WHERE RoleName = 'Administrator'
              );";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }


        public bool DeactivateUser(int userID)
        {
            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.Users
            SET IsActive = 0
            WHERE UserID = @UserID
              AND RoleID <> (
                  SELECT RoleID
                  FROM dbo.Roles
                  WHERE RoleName = 'Administrator'
              );";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool IsActiveAdministrator(int userID)
        {
            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT COUNT(*)
            FROM dbo.Users U
            INNER JOIN dbo.Roles R
                ON U.RoleID = R.RoleID
            WHERE U.UserID = @UserID
              AND U.IsActive = 1
              AND U.ApprovalStatus = 'Approved'
              AND R.RoleName = 'Administrator';";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    int count = Convert.ToInt32(
                        command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

    }
}
