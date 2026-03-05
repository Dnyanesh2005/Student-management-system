using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class TeacherManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is admin
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadTeachers();
            }
        }

        private void LoadTeachers()
        {
            try
            {
                string query = @"SELECT TeacherId, Name, Subject, Email, Phone, Address 
                                FROM Teachers 
                                WHERE IsActive = 1 
                                ORDER BY Name";

                DataTable dt = DBHelper.ExecuteQuery(query);
                gvTeachers.DataSource = dt;
                gvTeachers.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading teachers: " + ex.Message, "danger");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int teacherId = Convert.ToInt32(hfTeacherId.Value);

                if (teacherId == 0) // Add new teacher
                {
                    string query = @"INSERT INTO Teachers (Name, Subject, Email, Phone, Address, CreatedDate, IsActive)
                                    VALUES (@Name, @Subject, @Email, @Phone, @Address, GETDATE(), 1)";

                    SqlParameter[] parameters = {
                        new SqlParameter("@Name", txtName.Text.Trim()),
                        new SqlParameter("@Subject", string.IsNullOrEmpty(txtSubject.Text) ? (object)DBNull.Value : txtSubject.Text.Trim()),
                        new SqlParameter("@Email", txtEmail.Text.Trim()),
                        new SqlParameter("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                        new SqlParameter("@Address", string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim())
                    };

                    DBHelper.ExecuteNonQuery(query, parameters);
                    ShowMessage("Teacher added successfully!", "success");
                }
                else // Update existing teacher
                {
                    string query = @"UPDATE Teachers 
                                    SET Name = @Name, Subject = @Subject, Email = @Email, 
                                        Phone = @Phone, Address = @Address
                                    WHERE TeacherId = @TeacherId";

                    SqlParameter[] parameters = {
                        new SqlParameter("@TeacherId", teacherId),
                        new SqlParameter("@Name", txtName.Text.Trim()),
                        new SqlParameter("@Subject", string.IsNullOrEmpty(txtSubject.Text) ? (object)DBNull.Value : txtSubject.Text.Trim()),
                        new SqlParameter("@Email", txtEmail.Text.Trim()),
                        new SqlParameter("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                        new SqlParameter("@Address", string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim())
                    };

                    DBHelper.ExecuteNonQuery(query, parameters);
                    ShowMessage("Teacher updated successfully!", "success");
                }

                ClearForm();
                LoadTeachers();
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void gvTeachers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int teacherId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditTeacher")
            {
                LoadTeacherForEdit(teacherId);
            }
            else if (e.CommandName == "DeleteTeacher")
            {
                DeleteTeacher(teacherId);
            }
        }

        private void LoadTeacherForEdit(int teacherId)
        {
            try
            {
                string query = "SELECT * FROM Teachers WHERE TeacherId = @TeacherId";
                SqlParameter[] parameters = { new SqlParameter("@TeacherId", teacherId) };
                DataTable dt = DBHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    hfTeacherId.Value = teacherId.ToString();
                    txtName.Text = row["Name"].ToString();
                    txtSubject.Text = row["Subject"] != DBNull.Value ? row["Subject"].ToString() : "";
                    txtEmail.Text = row["Email"].ToString();
                    txtPhone.Text = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : "";
                    txtAddress.Text = row["Address"] != DBNull.Value ? row["Address"].ToString() : "";

                    lblFormTitle.Text = "Edit Teacher";
                    btnSave.Text = "Update Teacher";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        private void DeleteTeacher(int teacherId)
        {
            try
            {
                // Soft delete - mark as inactive
                string query = "UPDATE Teachers SET IsActive = 0 WHERE TeacherId = @TeacherId";
                SqlParameter[] parameters = { new SqlParameter("@TeacherId", teacherId) };
                DBHelper.ExecuteNonQuery(query, parameters);

                ShowMessage("Teacher deleted successfully!", "success");
                LoadTeachers();
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfTeacherId.Value = "0";
            txtName.Text = "";
            txtSubject.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";

            lblFormTitle.Text = "Add New Teacher";
            btnSave.Text = "Save Teacher";
            lblMessage.Visible = false;
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = $"alert alert-{type} d-block mb-3";
            lblMessage.Visible = true;
        }
    }
}