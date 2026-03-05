using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace StudentManagementSystem
{
    public partial class Register : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@Email", txtEmail.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text),
                    new SqlParameter("@Role", ddlRole.SelectedValue)
                };

                var result = DBHelper.ExecuteStoredProcedure("sp_RegisterUser", parameters);

                if (result.Rows.Count > 0)
                {
                    int userId = Convert.ToInt32(result.Rows[0]["UserId"]);

                    // If student, create student record
                    if (ddlRole.SelectedValue == "Student")
                    {
                        CreateStudentRecord(userId);
                    }

                    ShowMessage("Registration successful! Redirecting to login...", "success");
                    Response.AddHeader("REFRESH", "2;URL=Login.aspx");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("UNIQUE") || ex.Message.Contains("duplicate"))
                {
                    ShowMessage("Username or Email already exists!", "danger");
                }
                else
                {
                    ShowMessage("Error: " + ex.Message, "danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        private void CreateStudentRecord(int userId)
        {
            try
            {
                string query = @"INSERT INTO Students (UserId, Name, Email, EnrollmentDate) 
                                VALUES (@UserId, @Name, @Email, GETDATE())";

                SqlParameter[] parameters = {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@Name", txtUsername.Text.Trim()),
                    new SqlParameter("@Email", txtEmail.Text.Trim())
                };

                DBHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception)
            {
                // Student record creation failed, but user account exists
            }
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = $"alert alert-{type} d-block mb-3";
            lblMessage.Visible = true;
        }
    }
}