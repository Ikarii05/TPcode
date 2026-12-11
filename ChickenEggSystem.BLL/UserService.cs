using ChickenEggSystem.DAL;
using System.Data;
namespace ChickenEggSystem.BLL
{
    public class UserService
    {
        public DataTable GetAllUsers(int adminUserID)
        {
            if (adminUserID <= 0)
                throw new ArgumentException("Invalid Administrator User ID.");

            if (!userRepository.IsActiveAdministrator(adminUserID))
                throw new UnauthorizedAccessException(
                    "Only an active Administrator can view user accounts.");

            return userRepository.GetAllUsers();
        }
        private readonly UserRepository userRepository = new UserRepository();
        private readonly AuditLogRepository auditLogRepository = new AuditLogRepository();
        public string RegisterUser(
            string fullName,
            string username,
            string password,
            string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return "Please complete all required fields.";
            }

            if (password != confirmPassword)
            {
                return "Passwords do not match!";
            }

            return userRepository.RegisterUser(fullName, username, password);
        }

        public string RegisterCustomer(
            string fullName,
            string firstName,
            string middleName,
            string lastName,
            string username,
            string password,
            string confirmPassword,
            string email,
            string phoneNumber,
            string region,
            string province,
            string municipality,
            string barangay,
            string street,
            string postalCode)
        {
            if (new[] { fullName, firstName, lastName, username, password, email,
                        phoneNumber, region, province, municipality, barangay, street, postalCode }
                .Any(string.IsNullOrWhiteSpace))
            {
                return "Please complete all required fields.";
            }

            if (password != confirmPassword)
            {
                return "Passwords do not match!";
            }

            return userRepository.RegisterCustomer(
                fullName.Trim(), firstName.Trim(), middleName.Trim(), lastName.Trim(),
                username.Trim(), password, email.Trim(), phoneNumber.Trim(), region.Trim(), province.Trim(),
                municipality.Trim(), barangay.Trim(), street.Trim(), postalCode.Trim());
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
            if (userID <= 0)
            {
                throw new ArgumentException("Invalid User ID.");
            }

            if (new[] { contactNumber, region, province, municipality, barangay, street, postalCode }
                .Any(string.IsNullOrWhiteSpace))
            {
                return "Please complete all required address fields.";
            }

            return userRepository.SaveCustomerAddress(
                userID, contactNumber.Trim(), region.Trim(), province.Trim(), municipality.Trim(),
                barangay.Trim(), street.Trim(), postalCode.Trim());
        }

        public DataTable GetCustomerProfile(int userID)
        {
            if (userID <= 0)
            {
                throw new ArgumentException("Invalid User ID.");
            }

            return userRepository.GetCustomerProfile(userID);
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
            if (userID <= 0)
                throw new ArgumentException("Invalid User ID.");

            string[] requiredFields = { firstName, lastName, contactNumber, email, username };
            if (requiredFields.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("Please complete all required personal information fields.");

            userRepository.SaveCustomerPersonalInfo(
                userID,
                firstName.Trim(),
                middleName?.Trim() ?? string.Empty,
                lastName.Trim(),
                contactNumber.Trim(),
                email.Trim(),
                username.Trim());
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
            if (userID <= 0)
                throw new ArgumentException("Invalid User ID.");

            string[] requiredFields =
            {
                firstName, lastName, contactNumber, email, street,
                region, province, municipality, barangay, postalCode
            };
            if (requiredFields.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("Please complete all required profile and address fields.");

            userRepository.SaveCustomerProfile(
                userID,
                firstName.Trim(),
                middleName?.Trim() ?? string.Empty,
                lastName.Trim(),
                contactNumber.Trim(),
                email.Trim(),
                street.Trim(),
                region.Trim(),
                province.Trim(),
                municipality.Trim(),
                barangay.Trim(),
                postalCode.Trim());
        }

        public string GetCustomerPaymentMethod(int userID)
        {
            if (userID <= 0)
            {
                throw new ArgumentException("Invalid User ID.");
            }

            return userRepository.GetCustomerPaymentMethod(userID);
        }

        public void SaveCustomerPaymentMethod(int userID, string paymentMethod)
        {
            if (userID <= 0)
            {
                throw new ArgumentException("Invalid User ID.");
            }

            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                throw new ArgumentException("Select a payment method.");
            }

            userRepository.SaveCustomerPaymentMethod(userID, paymentMethod.Trim());
        }

        public DataTable LoginUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "Please enter your username and password.");
            }

            return userRepository.LoginUser(
                username.Trim(),
                password
            );
        }

        public bool ApproveUser(int adminUserID, int userID)
        {
            if (adminUserID <= 0)
                throw new ArgumentException("Invalid Administrator User ID.");

            if (userID <= 0)
                throw new ArgumentException("Invalid User ID.");

            if (!userRepository.IsActiveAdministrator(adminUserID))
                throw new UnauthorizedAccessException(
                    "Only an active Administrator can approve accounts.");

            if (adminUserID == userID)
                throw new InvalidOperationException(
                    "You cannot approve your own account.");

            return userRepository.ApproveUser(userID);
        }

        public bool RejectUser(int adminUserID, int userID)
        {
            if (adminUserID <= 0)
                throw new ArgumentException("Invalid Administrator User ID.");

            if (userID <= 0)
                throw new ArgumentException("Invalid User ID.");

            if (!userRepository.IsActiveAdministrator(adminUserID))
                throw new UnauthorizedAccessException(
                    "Only an active Administrator can reject accounts.");

            if (adminUserID == userID)
                throw new InvalidOperationException(
                    "You cannot reject your own account.");

            return userRepository.RejectUser(userID);
        }

        public DataTable GetAllRoles(int adminUserID)
        {
            if (adminUserID <= 0)
                throw new ArgumentException("Invalid Administrator User ID.");

            if (!userRepository.IsActiveAdministrator(adminUserID))
                throw new UnauthorizedAccessException(
                    "Only an active Administrator can view available roles.");

            return userRepository.GetAllRoles();
        }

        public bool AssignRole(int adminUserID, int userID, int roleID)
        {
            if (adminUserID <= 0)
                throw new ArgumentException("Invalid Administrator User ID.");

            if (userID <= 0)
                throw new ArgumentException("Invalid User ID.");

            if (roleID <= 0)
                throw new ArgumentException("Invalid Role ID.");

            if (!userRepository.IsActiveAdministrator(adminUserID))
                throw new UnauthorizedAccessException(
                    "Only an active Administrator can assign user roles.");

            if (adminUserID == userID)
                throw new InvalidOperationException(
                    "You cannot change your own role.");

            DataTable roles = userRepository.GetAllRoles();

            foreach (DataRow row in roles.Rows)
            {
                int currentRoleID = Convert.ToInt32(row["RoleID"]);
                string roleName = row["RoleName"].ToString();

                if (currentRoleID == roleID &&
                    roleName == "Administrator")
                {
                    throw new InvalidOperationException(
                        "Administrator privileges cannot be assigned through role management.");
                }
            }

            return userRepository.AssignRole(userID, roleID);
        }


        public bool ActivateUser(int adminUserID, int userID)
        {
            if (adminUserID <= 0)
                throw new ArgumentException("Invalid Administrator User ID.");

            if (userID <= 0)
                throw new ArgumentException("Invalid User ID.");

            if (!userRepository.IsActiveAdministrator(adminUserID))
                throw new UnauthorizedAccessException(
                    "Only an active Administrator can activate accounts.");

            if (adminUserID == userID)
                throw new InvalidOperationException(
                    "You cannot activate your own account through this screen.");

            return userRepository.ActivateUser(userID);
        }

        public bool DeactivateUser(int adminUserID, int userID)
        {
            if (adminUserID <= 0)
                throw new ArgumentException("Invalid Administrator User ID.");

            if (userID <= 0)
                throw new ArgumentException("Invalid User ID.");

            if (!userRepository.IsActiveAdministrator(adminUserID))
                throw new UnauthorizedAccessException(
                    "Only an active Administrator can deactivate accounts.");

            if (adminUserID == userID)
                throw new InvalidOperationException(
                    "You cannot deactivate your own account.");

            return userRepository.DeactivateUser(userID);
        }

        public void LogUserAction(
    int adminUserID,
    string actionType,
    int affectedUserID,
    string description,
    string oldValue,
    string newValue)
        {
            if (adminUserID <= 0)
                throw new ArgumentException(
                    "Invalid Administrator User ID.");

            if (affectedUserID <= 0)
                throw new ArgumentException(
                    "Invalid affected User ID.");

            if (string.IsNullOrWhiteSpace(actionType))
                throw new ArgumentException(
                    "Action type is required.");

            if (!userRepository.IsActiveAdministrator(adminUserID))
                throw new UnauthorizedAccessException(
                    "Only an active Administrator can record administrative actions.");

            auditLogRepository.AddLog(
                adminUserID,
                actionType,
                "Users",
                affectedUserID.ToString(),
                description,
                oldValue,
                newValue
            );
        }
    }
}
