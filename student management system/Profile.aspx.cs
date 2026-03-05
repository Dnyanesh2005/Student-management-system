using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Xml.Linq;

namespace StudentManagementSystem
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);

                // Load user account information
                string userQuery = "SELECT * FROM Users WHERE UserId = @UserId";
                SqlParameter[] userParams = { new SqlParameter("@UserId", userId) };
                DataTable userDt = DBHelper.ExecuteQuery(userQuery, userParams);

                if (userDt.Rows.Count > 0)
                {
                    DataRow userRow = userDt.Rows[0];
                    txtUsername.Text = userRow["Username"].ToString();
                    txtEmail.Text = userRow["Email"].ToString();
                    lblUserId.Text = userRow["UserId"].ToString();
                    lblRole.Text = userRow["Role"].ToString();

                    if (userRow["CreatedDate"] != DBNull.Value)
                        lblCreatedDate.Text = Convert.ToDateTime(userRow["CreatedDate"]).ToString("dd-MMM-yyyy");

                    // If student, load additional info
                    if (userRow["Role"].ToString() == "Student")
                    {
                        pnlStudentInfo.Visible = true;
                        LoadStudentInfo(userId);
                    }
                    else
                    {
                        pnlStudentInfo.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowProfileMessage("Error: " + ex.Message, "danger");
            }
        }

        private void LoadStudentInfo(int userId)
        {
            try
            {
                string query = "SELECT * FROM Students WHERE UserId = @UserId AND IsActive = 1";
                SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };
                DataTable dt = DBHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtName.Text = row["Name"].ToString();
                    txtPhone.Text = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : "";
                    txtAddress.Text = row["Address"] != DBNull.Value ? row["Address"].ToString() : "";

                    if (row["DateOfBirth"] != DBNull.Value)
                        txtDOB.Text = Convert.ToDateTime(row["DateOfBirth"]).ToString("yyyy-MM-dd");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading student info: " + ex.Message);
            }
        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string role = Session["Role"].ToString();

                if (role == "Student")
                {
                    string query = @"UPDATE Students 
                                    SET Name = @Name, Phone = @Phone, Address = @Address, 
                                        DateOfBirth = @DOB
                                    WHERE UserId = @UserId";

                    SqlParameter[] parameters = {
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@Name", txtName.Text.Trim()),
                        new SqlParameter("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                        new SqlParameter("@Address", string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim()),
                        new SqlParameter("@DOB", string.IsNullOrEmpty(txtDOB.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtDOB.Text))
                    };

                    DBHelper.ExecuteNonQuery(query, parameters);
                    ShowProfileMessage("Profile updated successfully!", "success");

                    // Update session username if name changed
                    Session["Username"] = txtName.Text.Trim();
                }
                else
                {
                    ShowProfileMessage("Admin profile update not available.", "info");
                }
            }
            catch (Exception ex)
            {
                ShowProfileMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);

                // Verify old password
                string verifyQuery = @"SELECT COUNT(*) FROM Users 
                                      WHERE UserId = @UserId 
                                      AND Password = HASHBYTES('SHA2_256', @OldPassword)";

                SqlParameter[] verifyParams = {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@OldPassword", txtOldPassword.Text)
                };

                int count = Convert.ToInt32(DBHelper.ExecuteScalar(verifyQuery, verifyParams));

                if (count == 0)
                {
                    ShowPasswordMessage("Current password is incorrect!", "danger");
                    return;
                }

                // Update password
                string updateQuery = @"UPDATE Users 
                                      SET Password = HASHBYTES('SHA2_256', @NewPassword)
                                      WHERE UserId = @UserId";

                SqlParameter[] updateParams = {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@NewPassword", txtNewPassword.Text)
                };

                DBHelper.ExecuteNonQuery(updateQuery, updateParams);

                ShowPasswordMessage("Password changed successfully!", "success");
                ClearPasswordFields();
            }
            catch (Exception ex)
            {
                ShowPasswordMessage("Error: " + ex.Message, "danger");
            }
        }

        private void ClearPasswordFields()
        {
            txtOldPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
        }

        private void ShowProfileMessage(string message, string type)
        {
            lblProfileMessage.Text = message;
            // Fixed: Using string concatenation instead of interpolated string
            lblProfileMessage.CssClass = "alert alert-" + type + " d-block mb-3";
            lblProfileMessage.Visible = true;
        }

        private void ShowPasswordMessage(string message, string type)
        {
            lblPasswordMessage.Text = message;
            // Fixed: Using string concatenation instead of interpolated string
            lblPasswordMessage.CssClass = "alert alert-" + type + " d-block mb-3";
            lblPasswordMessage.Visible = true;
        }
    }
}