using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ChickenEggSystem.BLL;
namespace ChickenEggSystem.UI
{
    public partial class AdminUserManagementForm : Form
    {
        private int loggedInUserID;
        private string loggedInRole;
        public AdminUserManagementForm(int userID, string role)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            LayoutUserManagement();
            if (Controls["AppFormContent"] is Control contentPanel)
                contentPanel.SizeChanged += (_, _) => LayoutUserManagement();

            loggedInUserID = userID;
            loggedInRole = role;
        }

        private void LayoutUserManagement()
        {
            if (Controls["AppFormContent"] is not Control contentPanel)
                return;

            int contentWidth = contentPanel.ClientSize.Width;
            int contentHeight = contentPanel.ClientSize.Height;
            const int horizontalMargin = 44;
            const int controlGap = 12;
            const int buttonHeight = 36;

            lblTitle.Location = new Point((contentWidth - lblTitle.Width) / 2, 10);

            cmbApprovalFilter.Size = new Size(200, cmbApprovalFilter.Height);
            btnRefresh.Size = new Size(135, buttonHeight);
            int filterGroupWidth = lblFilter.Width + controlGap + cmbApprovalFilter.Width + controlGap + btnRefresh.Width;
            int filterLeft = (contentWidth - filterGroupWidth) / 2;
            lblFilter.Location = new Point(filterLeft, 48);
            cmbApprovalFilter.Location = new Point(lblFilter.Right + controlGap, 44);
            btnRefresh.Location = new Point(cmbApprovalFilter.Right + controlGap, 44);

            dgvUsers.Location = new Point(horizontalMargin, 84);
            dgvUsers.Size = new Size(contentWidth - horizontalMargin * 2, Math.Max(180, contentHeight - 250));
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AppIcon.ApplyLavenderDataGridViewStyle(dgvUsers);

            int firstRowWidth = lblRole.Width + controlGap + 160 + controlGap + 160 + controlGap + 130 + controlGap + 130;
            int firstRowLeft = (contentWidth - firstRowWidth) / 2;
            int firstRowTop = contentHeight - 112;
            lblRole.Location = new Point(firstRowLeft, firstRowTop + (buttonHeight - lblRole.Height) / 2);
            cmbRole.Size = new Size(160, buttonHeight);
            cmbRole.Location = new Point(lblRole.Right + controlGap, firstRowTop);
            btnAssignRole.Size = new Size(160, buttonHeight);
            btnAssignRole.Location = new Point(cmbRole.Right + controlGap, firstRowTop);
            btnApprove.Size = new Size(130, buttonHeight);
            btnApprove.Location = new Point(btnAssignRole.Right + controlGap, firstRowTop);
            btnReject.Size = new Size(130, buttonHeight);
            btnReject.Location = new Point(btnApprove.Right + controlGap, firstRowTop);

            int secondRowWidth = 160 + controlGap + 160 + controlGap + 230;
            int secondRowLeft = (contentWidth - secondRowWidth) / 2;
            int secondRowTop = contentHeight - 66;
            btnActivate.Size = new Size(160, buttonHeight);
            btnActivate.Location = new Point(secondRowLeft, secondRowTop);
            btnDeactivate.Size = new Size(160, buttonHeight);
            btnDeactivate.Location = new Point(btnActivate.Right + controlGap, secondRowTop);
            btnClose.Size = new Size(230, buttonHeight);
            btnClose.Location = new Point(btnDeactivate.Right + controlGap, secondRowTop);
        }

        private readonly UserService userService = new UserService();
        private void LoadUsers()
        {
            try
            {
                DataTable users = userService.GetAllUsers(loggedInUserID);

                dgvUsers.DataSource = users;

                if (dgvUsers.Columns["UserID"] != null)
                {
                    dgvUsers.Columns["UserID"].HeaderText = "User ID";
                }

                if (dgvUsers.Columns["FullName"] != null)
                {
                    dgvUsers.Columns["FullName"].HeaderText = "Full Name";
                }

                if (dgvUsers.Columns["Username"] != null)
                {
                    dgvUsers.Columns["Username"].HeaderText = "Username";
                }

                if (dgvUsers.Columns["RoleName"] != null)
                {
                    dgvUsers.Columns["RoleName"].HeaderText = "Assigned Role";
                }

                if (dgvUsers.Columns["IsActive"] != null)
                {
                    dgvUsers.Columns["IsActive"].HeaderText = "Active";
                }

                if (dgvUsers.Columns["ApprovalStatus"] != null)
                {
                    dgvUsers.Columns["ApprovalStatus"].HeaderText =
                        "Approval Status";
                }

                if (dgvUsers.Columns["DateCreated"] != null)
                {
                    dgvUsers.Columns["DateCreated"].HeaderText =
                        "Registration Date";
                }

                dgvUsers.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load users: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void SetupApprovalFilter()
        {
            cmbApprovalFilter.Items.Clear();

            cmbApprovalFilter.Items.Add("All Accounts");
            cmbApprovalFilter.Items.Add("Pending");
            cmbApprovalFilter.Items.Add("Approved");
            cmbApprovalFilter.Items.Add("Rejected");

            cmbApprovalFilter.SelectedIndex = 0;
        }
        private void AdminUserManagementForm_Load(object sender, EventArgs e)
        {
            if (loggedInRole != "Administrator")
            {
                MessageBox.Show(
                    "Access denied. Only Administrators can access User Management.",
                    "Unauthorized Access",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                this.Close();
                return;
            }

            SetupApprovalFilter();
            LoadRoles();
            LoadUsers();
        }
        private void FilterUsers()
        {
            try
            {
                DataTable users = userService.GetAllUsers(loggedInUserID);

                if (cmbApprovalFilter.SelectedItem.ToString()
                    != "All Accounts")
                {
                    DataView view = users.DefaultView;

                    view.RowFilter =
                        "ApprovalStatus = '" +
                        cmbApprovalFilter.SelectedItem.ToString() + "'";

                    dgvUsers.DataSource = view;
                }
                else
                {
                    dgvUsers.DataSource = users;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Filtering error: " + ex.Message
                );
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void cmbApprovalFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterUsers();

        }
        private int GetSelectedUserID()
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a user first.",
                    "No User Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return -1;
            }

            return Convert.ToInt32(
                dgvUsers.CurrentRow.Cells["UserID"].Value
            );
        }



        private void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                int userID = GetSelectedUserID();

                if (userID == -1)
                    return;

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to approve this account?",
                    "Confirm Approval",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    bool success = userService.ApproveUser(
                        loggedInUserID,
                        userID
                    );

                    if (success)
                    {
                        userService.LogUserAction(
                            loggedInUserID,
                            "Approve Account",
                            userID,
                            "Administrator approved a user account.",
                            "ApprovalStatus: Pending, IsActive: False",
                            "ApprovalStatus: Approved, IsActive: True"
                        );

                        MessageBox.Show(
                            "Account approved successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadUsers();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Account was not approved. It may no longer be pending.",
                            "Notice"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Approval error: " + ex.Message,
                    "Error"
                );
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                int userID = GetSelectedUserID();

                if (userID == -1)
                    return;

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to reject this account?",
                    "Confirm Rejection",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm == DialogResult.Yes)
                {
                    bool success = userService.RejectUser(
                        loggedInUserID,
                        userID
                    );

                    if (success)
                    {
                        userService.LogUserAction(
                            loggedInUserID,
                            "Reject Account",
                            userID,
                            "Administrator rejected a user account.",
                            "ApprovalStatus: Pending, IsActive: False",
                            "ApprovalStatus: Rejected, IsActive: False"
                        );

                        MessageBox.Show(
                            "Account rejected successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadUsers();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Account was not rejected. It may no longer be pending.",
                            "Notice"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Rejection error: " + ex.Message,
                    "Error"
                );
            }
        }

        private void LoadRoles()
        {
            try
            {
                DataTable roles = userService.GetAllRoles(loggedInUserID);

                cmbRole.DataSource = roles;
                cmbRole.DisplayMember = "RoleName";
                cmbRole.ValueMember = "RoleID";
                cmbRole.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load roles: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void btnAssignRole_Click(object sender, EventArgs e)
        {
            try
            {
                int userID = GetSelectedUserID();

                if (userID == -1)
                    return;

                if (cmbRole.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Please select a role first.",
                        "Missing Role",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                string approvalStatus =
                    dgvUsers.CurrentRow.Cells["ApprovalStatus"]
                    .Value.ToString();

                if (approvalStatus != "Approved")
                {
                    MessageBox.Show(
                        "Only approved accounts can receive roles.",
                        "Account Not Approved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                string newRole = cmbRole.Text;

                if (newRole == "Administrator")
                {
                    MessageBox.Show(
                        "Administrator privileges cannot be assigned through this screen.",
                        "Role Assignment Restricted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                string oldRole =
                    dgvUsers.CurrentRow.Cells["RoleName"]
                    .Value.ToString();

                // Prevent changing an existing Administrator's role.
                if (oldRole == "Administrator")
                {
                    MessageBox.Show(
                        "An Administrator account cannot have its role changed here.",
                        "Role Change Restricted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }


                int roleID = Convert.ToInt32(cmbRole.SelectedValue);
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to assign this role?",
                    "Confirm Role Assignment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    bool success = userService.AssignRole(
    loggedInUserID,
    userID,
    roleID
);

                    if (success)
                    {
                        userService.LogUserAction(
                            loggedInUserID,
                            "Assign Role",
                            userID,
                            "Administrator assigned a new user role.",
                            "Previous Role: " + oldRole,
                            "New Role: " + newRole
                        );

                        MessageBox.Show(
                            "Role assigned successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadUsers();
                        cmbRole.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show(
                            "Role assignment failed.",
                            "Notice",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Role assignment error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            int userID = GetSelectedUserID();

            if (userID <= 0)
                return;

            string approvalStatus =
                dgvUsers.CurrentRow.Cells["ApprovalStatus"].Value.ToString();

            string roleName =
                dgvUsers.CurrentRow.Cells["RoleName"].Value.ToString();

            if (approvalStatus != "Approved" || roleName == "Not Assigned")
            {
                MessageBox.Show(
                    "Only approved users with an assigned role can be activated.",
                    "Cannot Activate",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to activate this account?",
                "Confirm Activation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                bool result = userService.ActivateUser(loggedInUserID, userID
);

                if (result)
                {
                    userService.LogUserAction(
                        loggedInUserID,
                        "Activate Account",
                        userID,
                        "Administrator activated a user account.",
                        "IsActive: False",
                        "IsActive: True"
                    );

                    MessageBox.Show("User account activated successfully.");
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show("Account could not be activated.");
                }
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            int userID = GetSelectedUserID();

            if (userID == loggedInUserID)
            {
                MessageBox.Show(
                    "You cannot deactivate your own account while logged in.",
                    "Action Not Allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to deactivate this account?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                bool result = userService.DeactivateUser(
    loggedInUserID,
    userID
);

                if (result)
                {
                    userService.LogUserAction(
                        loggedInUserID,
                        "Deactivate Account",
                        userID,
                        "Administrator deactivated a user account.",
                        "IsActive: True",
                        "IsActive: False"
                    );

                    MessageBox.Show(
                        "User account deactivated successfully.");

                    LoadUsers();
                }
                else
                {
                    MessageBox.Show(
                        "Account could not be deactivated.");
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
