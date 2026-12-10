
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

                    using (SqlTransaction transaction =
                           connection.BeginTransaction())
                    {
                        string checkQuery = @"
                            SELECT COUNT(*)
                            FROM dbo.Users
                            WHERE Username = @Username;";

                        using (SqlCommand checkCommand =
                               new SqlCommand(checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue(
                                "@Username", username);

                            int count = Convert.ToInt32(
                                checkCommand.ExecuteScalar());

                            if (count > 0)
                            {
                                transaction.Rollback();
                                return "Username already exists!";
                            }
                        }

                        string insertUserQuery = @"
                            INSERT INTO dbo.Users
                            (
                                FullName,
                                Username,
                                PasswordHash,
                                IsActive,
                                ApprovalStatus,
                                DateCreated
                            )
                            VALUES
                            (
                                @FullName,
                                @Username,
                                @Password,
                                0,
                                'Pending',
                                SYSDATETIME()
                            );
                            SELECT CAST(SCOPE_IDENTITY() AS int);";

                        int userID;
                        using (SqlCommand insertUserCommand =
                               new SqlCommand(insertUserQuery, connection, transaction))
                        {
                            insertUserCommand.Parameters.AddWithValue(
                                "@FullName", fullName);
                            insertUserCommand.Parameters.AddWithValue(
                                "@Username", username);
                            insertUserCommand.Parameters.AddWithValue(
                                "@Password", password);
                            userID = Convert.ToInt32(
                                insertUserCommand.ExecuteScalar());
                        }

                        string insertRoleQuery = @"
                            INSERT INTO dbo.UserRoles (UserID, RoleID, AssignedAt)
                            SELECT @UserID, RoleID, SYSDATETIME()
                            FROM dbo.Roles
                            WHERE RoleName = @RoleName;";

                        using (SqlCommand insertRoleCommand =
                               new SqlCommand(insertRoleQuery, connection, transaction))
                        {
                            insertRoleCommand.Parameters.AddWithValue(
                                "@UserID", userID);
                            insertRoleCommand.Parameters.AddWithValue(
                                "@RoleName", "Customer");

                            if (insertRoleCommand.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException(
                                    "The Customer role is not configured in the database.");
                            }
                        }

                        transaction.Commit();
                    }

                    return "Registration successful! " +
                           "Please wait for Administrator approval.";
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
                            UR.RoleID,
                            R.RoleName
                        FROM dbo.Users AS U
                        INNER JOIN dbo.UserRoles AS UR
                            ON U.UserID = UR.UserID
                        INNER JOIN dbo.Roles AS R
                            ON UR.RoleID = R.RoleID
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
            LEFT JOIN dbo.UserRoles AS UR
                ON U.UserID = UR.UserID
            LEFT JOIN dbo.Roles AS R
                ON UR.RoleID = R.RoleID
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
            UPDATE U
            SET ApprovalStatus = 'Approved',
                IsActive = 1
            FROM dbo.Users AS U
            WHERE U.UserID = @UserID
              AND U.ApprovalStatus = 'Pending'
              AND NOT EXISTS (
                  SELECT 1
                  FROM dbo.UserRoles AS UR
                  INNER JOIN dbo.Roles AS R ON UR.RoleID = R.RoleID
                  WHERE UR.UserID = U.UserID
                    AND R.RoleName = 'Administrator'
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
            UPDATE U
            SET ApprovalStatus = 'Rejected',
                IsActive = 0
            FROM dbo.Users AS U
            WHERE U.UserID = @UserID
              AND U.ApprovalStatus = 'Pending'
              AND NOT EXISTS (
                  SELECT 1
                  FROM dbo.UserRoles AS UR
                  INNER JOIN dbo.Roles AS R ON UR.RoleID = R.RoleID
                  WHERE UR.UserID = U.UserID
                    AND R.RoleName = 'Administrator'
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

                using (SqlTransaction transaction =
                       connection.BeginTransaction())
                {
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.Users AS U
                        INNER JOIN dbo.Roles AS NewRole
                            ON NewRole.RoleID = @RoleID
                        WHERE U.UserID = @UserID
                          AND U.ApprovalStatus = 'Approved'
                          AND NewRole.RoleName <> 'Administrator'
                          AND NOT EXISTS (
                              SELECT 1
                              FROM dbo.UserRoles AS UR
                              INNER JOIN dbo.Roles AS ExistingRole
                                  ON UR.RoleID = ExistingRole.RoleID
                              WHERE UR.UserID = U.UserID
                                AND ExistingRole.RoleName = 'Administrator'
                          );";

                    using (SqlCommand checkCommand =
                           new SqlCommand(checkQuery, connection, transaction))
                    {
                        checkCommand.Parameters.AddWithValue("@UserID", userID);
                        checkCommand.Parameters.AddWithValue("@RoleID", roleID);

                        if (Convert.ToInt32(checkCommand.ExecuteScalar()) == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    string deleteQuery = @"
                        DELETE FROM dbo.UserRoles
                        WHERE UserID = @UserID;";

                    using (SqlCommand deleteCommand =
                           new SqlCommand(deleteQuery, connection, transaction))
                    {
                        deleteCommand.Parameters.AddWithValue("@UserID", userID);
                        deleteCommand.ExecuteNonQuery();
                    }

                    string insertQuery = @"
                        INSERT INTO dbo.UserRoles (UserID, RoleID, AssignedAt)
                        VALUES (@UserID, @RoleID, SYSDATETIME());";

                    using (SqlCommand insertCommand =
                           new SqlCommand(insertQuery, connection, transaction))
                    {
                        insertCommand.Parameters.AddWithValue("@UserID", userID);
                        insertCommand.Parameters.AddWithValue("@RoleID", roleID);
                        insertCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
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
            UPDATE U
            SET IsActive = 1
            FROM dbo.Users AS U
            WHERE U.UserID = @UserID
              AND U.ApprovalStatus = 'Approved'
              AND EXISTS (
                  SELECT 1
                  FROM dbo.UserRoles AS UR
                  WHERE UR.UserID = U.UserID
              )
              AND NOT EXISTS (
                  SELECT 1
                  FROM dbo.UserRoles AS UR
                  INNER JOIN dbo.Roles AS R ON UR.RoleID = R.RoleID
                  WHERE UR.UserID = U.UserID
                    AND R.RoleName = 'Administrator'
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
            UPDATE U
            SET IsActive = 0
            FROM dbo.Users AS U
            WHERE U.UserID = @UserID
              AND NOT EXISTS (
                  SELECT 1
                  FROM dbo.UserRoles AS UR
                  INNER JOIN dbo.Roles AS R ON UR.RoleID = R.RoleID
                  WHERE UR.UserID = U.UserID
                    AND R.RoleName = 'Administrator'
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
            FROM dbo.Users AS U
            INNER JOIN dbo.UserRoles AS UR
                ON U.UserID = UR.UserID
            INNER JOIN dbo.Roles AS R
                ON UR.RoleID = R.RoleID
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
