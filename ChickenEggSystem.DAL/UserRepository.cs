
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

                        string insertQuery = @"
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
                            );";

                        using (SqlCommand insertCommand =
                               new SqlCommand(insertQuery, connection, transaction))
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
                                transaction.Commit();
                                return "Registration successful! " +
                                       "Please wait for Administrator approval.";
                            }

                            transaction.Rollback();
                            return "Registration failed.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Registration error: " + ex.Message;
            }
        }


        public string RegisterCustomer(
            string fullName,
            string firstName,
            string middleName,
            string lastName,
            string username,
            string password,
            string email,
            string phoneNumber,
            string region,
            string province,
            string municipality,
            string barangay,
            string street,
            string postalCode)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        string checkQuery = @"
                            SELECT COUNT(*)
                            FROM dbo.Users
                            WHERE Username = @Username;";

                        using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@Username", username);
                            if (Convert.ToInt32(checkCommand.ExecuteScalar()) > 0)
                            {
                                transaction.Rollback();
                                return "Username already exists!";
                            }
                        }

                        int userID;
                        string userQuery = @"
                            INSERT INTO dbo.Users
                                (FullName, Username, PasswordHash, Email, PhoneNumber,
                                 IsActive, ApprovalStatus, DateCreated)
                            VALUES
                                (@FullName, @Username, @Password, @Email, @PhoneNumber,
                                 0, 'Pending', SYSDATETIME());
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand userCommand = new SqlCommand(userQuery, connection, transaction))
                        {
                            userCommand.Parameters.AddWithValue("@FullName", fullName);
                            userCommand.Parameters.AddWithValue("@Username", username);
                            userCommand.Parameters.AddWithValue("@Password", password);
                            userCommand.Parameters.AddWithValue("@Email", email);
                            userCommand.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                            userID = Convert.ToInt32(userCommand.ExecuteScalar());
                        }

                        int customerID;
                        string customerQuery = @"
                            INSERT INTO dbo.Customers
                                (UserID, FullName, FirstName, MiddleName, LastName,
                                 ContactNumber, Email, DateRegistered, IsActive)
                            VALUES
                                (@UserID, @FullName, @FirstName, @MiddleName, @LastName,
                                 @PhoneNumber, @Email, SYSDATETIME(), 1);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand customerCommand = new SqlCommand(customerQuery, connection, transaction))
                        {
                            customerCommand.Parameters.AddWithValue("@UserID", userID);
                            customerCommand.Parameters.AddWithValue("@FullName", fullName);
                            customerCommand.Parameters.AddWithValue("@FirstName", firstName);
                            customerCommand.Parameters.AddWithValue("@MiddleName", middleName);
                            customerCommand.Parameters.AddWithValue("@LastName", lastName);
                            customerCommand.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                            customerCommand.Parameters.AddWithValue("@Email", email);
                            customerID = Convert.ToInt32(customerCommand.ExecuteScalar());
                        }

                        string addressQuery = @"
                            INSERT INTO dbo.CustomerAddresses
                                (CustomerID, RecipientName, ContactNumber, Street, Barangay,
                                 Municipality, Province, Region, PostalCode, IsDefault)
                            VALUES
                                (@CustomerID, @RecipientName, @PhoneNumber, @Street, @Barangay,
                                 @Municipality, @Province, @Region, @PostalCode, 1);";

                        using (SqlCommand addressCommand = new SqlCommand(addressQuery, connection, transaction))
                        {
                            addressCommand.Parameters.AddWithValue("@CustomerID", customerID);
                            addressCommand.Parameters.AddWithValue("@RecipientName", fullName);
                            addressCommand.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                            addressCommand.Parameters.AddWithValue("@Street", street);
                            addressCommand.Parameters.AddWithValue("@Barangay", barangay);
                            addressCommand.Parameters.AddWithValue("@Municipality", municipality);
                            addressCommand.Parameters.AddWithValue("@Province", province);
                            addressCommand.Parameters.AddWithValue("@Region", region);
                            addressCommand.Parameters.AddWithValue("@PostalCode", postalCode);
                            addressCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return "Registration successful! Please wait for Administrator approval.";
                    }
                }
            }
            catch (Exception ex)
            {
                return "Registration error: " + ex.Message;
            }
        }

        public string SaveCustomerAddress(
            int userID,
            string contactNumber,
            string region,
            string province,
            string municipality,
            string barangay,
            string street,
            string postalCode)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        int customerID;
                        string fullName;
                        using (SqlCommand customerCommand = new SqlCommand(
                            @"SELECT CustomerID, FullName
                              FROM dbo.Customers
                              WHERE UserID = @UserID;", connection, transaction))
                        {
                            customerCommand.Parameters.AddWithValue("@UserID", userID);
                            using (SqlDataReader reader = customerCommand.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    transaction.Rollback();
                                    return "No customer profile is linked to this account. Contact support before adding an address.";
                                }

                                customerID = reader.GetInt32(0);
                                fullName = reader.GetString(1);
                            }
                        }

                        using (SqlCommand updateCommand = new SqlCommand(
                            "UPDATE dbo.CustomerAddresses SET IsDefault = 0 WHERE CustomerID = @CustomerID;",
                            connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@CustomerID", customerID);
                            updateCommand.ExecuteNonQuery();
                        }

                        const string insertQuery = @"
                            INSERT INTO dbo.CustomerAddresses
                                (CustomerID, RecipientName, ContactNumber, Street, Barangay,
                                 Municipality, Province, Region, PostalCode, IsDefault)
                            VALUES
                                (@CustomerID, @RecipientName, @ContactNumber, @Street, @Barangay,
                                 @Municipality, @Province, @Region, @PostalCode, 1);";
                        using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@CustomerID", customerID);
                            insertCommand.Parameters.AddWithValue("@RecipientName", fullName);
                            insertCommand.Parameters.AddWithValue("@ContactNumber", contactNumber);
                            insertCommand.Parameters.AddWithValue("@Street", street);
                            insertCommand.Parameters.AddWithValue("@Barangay", barangay);
                            insertCommand.Parameters.AddWithValue("@Municipality", municipality);
                            insertCommand.Parameters.AddWithValue("@Province", province);
                            insertCommand.Parameters.AddWithValue("@Region", region);
                            insertCommand.Parameters.AddWithValue("@PostalCode", postalCode);
                            insertCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return "Address saved successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                return "Address save error: " + ex.Message;
            }
        }

        public DataTable GetCustomerProfile(int userID)
        {
            DataTable profile = new DataTable();
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT TOP (1)
                        U.Username,
                        U.FullName,
                        C.CustomerID,
                        C.FirstName,
                        C.MiddleName,
                        C.LastName,
                        COALESCE(A.ContactNumber, C.ContactNumber, U.PhoneNumber) AS ContactNumber,
                        COALESCE(C.Email, U.Email) AS Email,
                        A.AddressID,
                        A.Street,
                        A.Region,
                        A.Province,
                        A.Municipality,
                        A.Barangay,
                        A.PostalCode
                    FROM dbo.Users AS U
                    LEFT JOIN dbo.Customers AS C ON C.UserID = U.UserID
                    OUTER APPLY (
                        SELECT TOP (1) CA.AddressID, CA.ContactNumber, CA.Street, CA.Region, CA.Province,
                                       CA.Municipality, CA.Barangay, CA.PostalCode
                        FROM dbo.CustomerAddresses AS CA
                        WHERE CA.CustomerID = C.CustomerID
                        ORDER BY CA.IsDefault DESC, CA.AddressID DESC
                    ) AS A
                    WHERE U.UserID = @UserID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(profile);
                    }
                }
            }

            return profile;
        }

        public void SaveCustomerPersonalInfo(
            int userID,
            string firstName,
            string middleName,
            string lastName,
            string contactNumber,
            string email,
            string username)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();
            using (SqlCommand usernameCommand = new SqlCommand(
                @"IF EXISTS (
                      SELECT 1 FROM dbo.Users
                      WHERE Username = @Username AND UserID <> @UserID
                  ) SELECT CAST(1 AS BIT);
                  ELSE SELECT CAST(0 AS BIT);",
                connection,
                transaction))
            {
                usernameCommand.Parameters.AddWithValue("@Username", username);
                usernameCommand.Parameters.AddWithValue("@UserID", userID);
                if (Convert.ToBoolean(usernameCommand.ExecuteScalar()))
                    throw new InvalidOperationException("That username is already in use.");
            }

            int customerID;
            using (SqlCommand customerCommand = new SqlCommand(
                "SELECT CustomerID FROM dbo.Customers WHERE UserID = @UserID;",
                connection,
                transaction))
            {
                customerCommand.Parameters.AddWithValue("@UserID", userID);
                object? customerResult = customerCommand.ExecuteScalar();
                if (customerResult == null || customerResult == DBNull.Value)
                    throw new InvalidOperationException("No customer profile is linked to this account.");

                customerID = Convert.ToInt32(customerResult);
            }

            string fullName = string.Join(" ", new[]
                { firstName, middleName, lastName }
                .Where(part => !string.IsNullOrWhiteSpace(part)));

            using SqlCommand updateCommand = new SqlCommand(
                @"UPDATE dbo.Customers
                  SET FirstName = @FirstName,
                      MiddleName = @MiddleName,
                      LastName = @LastName,
                      FullName = @FullName,
                      ContactNumber = @ContactNumber,
                      Email = @Email
                  WHERE CustomerID = @CustomerID;

                  UPDATE dbo.Users
                  SET Username = @Username,
                      FullName = @FullName,
                      PhoneNumber = @ContactNumber,
                      Email = @Email
                  WHERE UserID = @UserID;",
                connection,
                transaction);
            updateCommand.Parameters.AddWithValue("@FirstName", firstName);
            updateCommand.Parameters.AddWithValue(
                "@MiddleName",
                string.IsNullOrWhiteSpace(middleName) ? DBNull.Value : middleName);
            updateCommand.Parameters.AddWithValue("@LastName", lastName);
            updateCommand.Parameters.AddWithValue("@FullName", fullName);
            updateCommand.Parameters.AddWithValue("@ContactNumber", contactNumber);
            updateCommand.Parameters.AddWithValue("@Email", email);
            updateCommand.Parameters.AddWithValue("@Username", username);
            updateCommand.Parameters.AddWithValue("@CustomerID", customerID);
            updateCommand.Parameters.AddWithValue("@UserID", userID);
            updateCommand.ExecuteNonQuery();
            transaction.Commit();
        }

        public void SaveCustomerProfile(
            int userID,
            string firstName,
            string middleName,
            string lastName,
            string contactNumber,
            string email,
            string street,
            string region,
            string province,
            string municipality,
            string barangay,
            string postalCode)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();
            int customerID;
            using (SqlCommand customerCommand = new SqlCommand(
                "SELECT CustomerID FROM dbo.Customers WHERE UserID = @UserID;",
                connection,
                transaction))
            {
                customerCommand.Parameters.AddWithValue("@UserID", userID);
                object? customerResult = customerCommand.ExecuteScalar();
                if (customerResult == null || customerResult == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "No customer profile is linked to this account.");
                }

                customerID = Convert.ToInt32(customerResult);
            }

            string fullName = string.Join(" ", new[]
                { firstName, middleName, lastName }
                .Where(part => !string.IsNullOrWhiteSpace(part)));

            using (SqlCommand customerUpdate = new SqlCommand(
                @"UPDATE dbo.Customers
                  SET FirstName = @FirstName,
                      MiddleName = @MiddleName,
                      LastName = @LastName,
                      FullName = @FullName,
                      ContactNumber = @ContactNumber,
                      Email = @Email
                  WHERE CustomerID = @CustomerID;

                  UPDATE dbo.Users
                  SET FullName = @FullName,
                      PhoneNumber = @ContactNumber,
                      Email = @Email
                  WHERE UserID = @UserID;",
                connection,
                transaction))
            {
                customerUpdate.Parameters.AddWithValue("@FirstName", firstName);
                customerUpdate.Parameters.AddWithValue(
                    "@MiddleName",
                    string.IsNullOrWhiteSpace(middleName)
                        ? DBNull.Value
                        : middleName);
                customerUpdate.Parameters.AddWithValue("@LastName", lastName);
                customerUpdate.Parameters.AddWithValue("@FullName", fullName);
                customerUpdate.Parameters.AddWithValue("@ContactNumber", contactNumber);
                customerUpdate.Parameters.AddWithValue("@Email", email);
                customerUpdate.Parameters.AddWithValue("@CustomerID", customerID);
                customerUpdate.Parameters.AddWithValue("@UserID", userID);
                customerUpdate.ExecuteNonQuery();
            }

            object? addressResult;
            using (SqlCommand addressCommand = new SqlCommand(
                @"SELECT TOP (1) AddressID
                  FROM dbo.CustomerAddresses WITH (UPDLOCK, HOLDLOCK)
                  WHERE CustomerID = @CustomerID
                  ORDER BY IsDefault DESC, AddressID DESC;",
                connection,
                transaction))
            {
                addressCommand.Parameters.AddWithValue("@CustomerID", customerID);
                addressResult = addressCommand.ExecuteScalar();
            }

            if (addressResult != null && addressResult != DBNull.Value)
            {
                using SqlCommand addressUpdate = new SqlCommand(
                    @"UPDATE dbo.CustomerAddresses
                      SET RecipientName = @FullName,
                          ContactNumber = @ContactNumber,
                          Street = @Street,
                          Region = @Region,
                          Province = @Province,
                          Municipality = @Municipality,
                          Barangay = @Barangay,
                          PostalCode = @PostalCode
                      WHERE AddressID = @AddressID;",
                    connection,
                    transaction);
                AddAddressParameters(
                    addressUpdate,
                    customerID,
                    fullName,
                    contactNumber,
                    street,
                    region,
                    province,
                    municipality,
                    barangay,
                    postalCode);
                addressUpdate.Parameters.AddWithValue(
                    "@AddressID", Convert.ToInt32(addressResult));
                addressUpdate.ExecuteNonQuery();
            }
            else
            {
                using SqlCommand addressInsert = new SqlCommand(
                    @"INSERT INTO dbo.CustomerAddresses
                          (CustomerID, RecipientName, ContactNumber, Street, Barangay,
                           Municipality, Province, Region, PostalCode, IsDefault)
                      VALUES
                          (@CustomerID, @FullName, @ContactNumber, @Street, @Barangay,
                           @Municipality, @Province, @Region, @PostalCode, 1);",
                    connection,
                    transaction);
                AddAddressParameters(
                    addressInsert,
                    customerID,
                    fullName,
                    contactNumber,
                    street,
                    region,
                    province,
                    municipality,
                    barangay,
                    postalCode);
                addressInsert.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        private static void AddAddressParameters(
            SqlCommand command,
            int customerID,
            string fullName,
            string contactNumber,
            string street,
            string region,
            string province,
            string municipality,
            string barangay,
            string postalCode)
        {
            command.Parameters.AddWithValue("@CustomerID", customerID);
            command.Parameters.AddWithValue("@FullName", fullName);
            command.Parameters.AddWithValue("@ContactNumber", contactNumber);
            command.Parameters.AddWithValue("@Street", street);
            command.Parameters.AddWithValue("@Region", region);
            command.Parameters.AddWithValue("@Province", province);
            command.Parameters.AddWithValue("@Municipality", municipality);
            command.Parameters.AddWithValue("@Barangay", barangay);
            command.Parameters.AddWithValue("@PostalCode", postalCode);
        }

        public string GetCustomerPaymentMethod(int userID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            EnsureCustomerPaymentMethodsTable(connection);

            const string query = @"
                SELECT CPM.PaymentMethod
                FROM dbo.CustomerPaymentMethods AS CPM
                INNER JOIN dbo.Customers AS C
                    ON CPM.CustomerID = C.CustomerID
                WHERE C.UserID = @UserID;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", userID);
            object? result = command.ExecuteScalar();
            return result == null || result == DBNull.Value
                ? string.Empty
                : Convert.ToString(result) ?? string.Empty;
        }

        public void SaveCustomerPaymentMethod(int userID, string paymentMethod)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            EnsureCustomerPaymentMethodsTable(connection);

            const string query = @"
                DECLARE @CustomerID INT = (
                    SELECT CustomerID FROM dbo.Customers WHERE UserID = @UserID
                );

                IF @CustomerID IS NULL
                    THROW 50001, 'No customer profile is linked to this account.', 1;

                UPDATE dbo.CustomerPaymentMethods
                SET PaymentMethod = @PaymentMethod,
                    DateUpdated = SYSDATETIME()
                WHERE CustomerID = @CustomerID;

                IF @@ROWCOUNT = 0
                BEGIN
                    INSERT INTO dbo.CustomerPaymentMethods (CustomerID, PaymentMethod)
                    VALUES (@CustomerID, @PaymentMethod);
                END;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", userID);
            command.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
            command.ExecuteNonQuery();
        }

        private static void EnsureCustomerPaymentMethodsTable(SqlConnection connection)
        {
            const string query = @"
                IF OBJECT_ID(N'dbo.CustomerPaymentMethods', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.CustomerPaymentMethods
                    (
                        CustomerID INT NOT NULL PRIMARY KEY,
                        PaymentMethod NVARCHAR(50) NOT NULL,
                        DateUpdated DATETIME2 NOT NULL
                            CONSTRAINT DF_CustomerPaymentMethods_DateUpdated DEFAULT SYSDATETIME()
                    );
                END;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.ExecuteNonQuery();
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
                        LEFT JOIN dbo.UserRoles AS UR
                            ON U.UserID = UR.UserID
                        LEFT JOIN dbo.Roles AS R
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
