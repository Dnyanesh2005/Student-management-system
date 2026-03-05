using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class StudentManagement : System.Web.UI.Page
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
                LoadCourses();
                LoadStudents();
            }
        }

        private void LoadCourses()
        {
            try
            {
                string query = "SELECT CourseId, CourseName FROM Courses WHERE IsActive = 1 ORDER BY CourseName";
                DataTable dt = DBHelper.ExecuteQuery(query);

                // For Add/Edit form dropdown
                ddlCourse.DataSource = dt;
                ddlCourse.DataTextField = "CourseName";
                ddlCourse.DataValueField = "CourseId";
                ddlCourse.DataBind();
                ddlCourse.Items.Insert(0, new ListItem("-- Select Course --", "0"));

                // For Filter dropdown
                ddlFilterCourse.DataSource = dt;
                ddlFilterCourse.DataTextField = "CourseName";
                ddlFilterCourse.DataValueField = "CourseId";
                ddlFilterCourse.DataBind();
                ddlFilterCourse.Items.Insert(0, new ListItem("-- All Courses --", "0"));
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading courses: " + ex.Message, "danger");
            }
        }

        private void LoadStudents(string searchText = null, int? courseId = null)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchText", (object)searchText ?? DBNull.Value),
                    new SqlParameter("@CourseId", courseId.HasValue && courseId.Value > 0 ? (object)courseId.Value : DBNull.Value)
                };

                DataTable dt = DBHelper.ExecuteStoredProcedure("sp_SearchStudents", parameters);
                gvStudents.DataSource = dt;
                gvStudents.DataBind();
            }
            catch (Exception)
            {
                // If stored procedure doesn't exist, use direct query
                try
                {
                    string query = @"SELECT s.StudentId, s.Name, s.Email, s.Phone, 
                                    ISNULL(c.CourseName, 'Not Assigned') as CourseName, s.EnrollmentDate
                                    FROM Students s
                                    LEFT JOIN Courses c ON s.CourseId = c.CourseId
                                    WHERE s.IsActive = 1";

                    if (!string.IsNullOrEmpty(searchText))
                    {
                        query += " AND s.Name LIKE @SearchText";
                    }

                    if (courseId.HasValue && courseId.Value > 0)
                    {
                        query += " AND s.CourseId = @CourseId";
                    }

                    query += " ORDER BY s.Name";

                    SqlParameter[] directParams = {
                        new SqlParameter("@SearchText", "%" + (searchText ?? "") + "%"),
                        new SqlParameter("@CourseId", courseId ?? 0)
                    };

                    DataTable dt = DBHelper.ExecuteQuery(query, directParams);
                    gvStudents.DataSource = dt;
                    gvStudents.DataBind();
                }
                catch (Exception ex)
                {
                    ShowMessage("Error loading students: " + ex.Message, "danger");
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int studentId = Convert.ToInt32(hfStudentId.Value);

                if (studentId == 0) // Add new student
                {
                    // First create user account
                    SqlParameter[] userParams = {
                        new SqlParameter("@Username", txtUsername.Text.Trim()),
                        new SqlParameter("@Email", txtEmail.Text.Trim()),
                        new SqlParameter("@Password", txtPassword.Text),
                        new SqlParameter("@Role", "Student")
                    };

                    DataTable userResult = DBHelper.ExecuteStoredProcedure("sp_RegisterUser", userParams);

                    if (userResult.Rows.Count > 0)
                    {
                        int userId = Convert.ToInt32(userResult.Rows[0]["UserId"]);

                        // Then create student record
                        string query = @"INSERT INTO Students (UserId, Name, Email, Phone, CourseId, Address, DateOfBirth, EnrollmentDate, IsActive)
                                        VALUES (@UserId, @Name, @Email, @Phone, @CourseId, @Address, @DOB, GETDATE(), 1)";

                        SqlParameter[] studentParams = {
                            new SqlParameter("@UserId", userId),
                            new SqlParameter("@Name", txtName.Text.Trim()),
                            new SqlParameter("@Email", txtEmail.Text.Trim()),
                            new SqlParameter("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                            new SqlParameter("@CourseId", ddlCourse.SelectedValue),
                            new SqlParameter("@Address", string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim()),
                            new SqlParameter("@DOB", string.IsNullOrEmpty(txtDOB.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtDOB.Text))
                        };

                        DBHelper.ExecuteNonQuery(query, studentParams);
                        ShowMessage("Student added successfully!", "success");
                    }
                }
                else // Update existing student
                {
                    string query = @"UPDATE Students 
                                    SET Name = @Name, Email = @Email, Phone = @Phone, 
                                        CourseId = @CourseId, Address = @Address, DateOfBirth = @DOB
                                    WHERE StudentId = @StudentId";

                    SqlParameter[] parameters = {
                        new SqlParameter("@StudentId", studentId),
                        new SqlParameter("@Name", txtName.Text.Trim()),
                        new SqlParameter("@Email", txtEmail.Text.Trim()),
                        new SqlParameter("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                        new SqlParameter("@CourseId", ddlCourse.SelectedValue),
                        new SqlParameter("@Address", string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim()),
                        new SqlParameter("@DOB", string.IsNullOrEmpty(txtDOB.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtDOB.Text))
                    };

                    DBHelper.ExecuteNonQuery(query, parameters);
                    ShowMessage("Student updated successfully!", "success");
                }

                ClearForm();
                LoadStudents();
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void gvStudents_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int studentId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditStudent")
            {
                LoadStudentForEdit(studentId);
            }
            else if (e.CommandName == "DeleteStudent")
            {
                DeleteStudent(studentId);
            }
        }

        private void LoadStudentForEdit(int studentId)
        {
            try
            {
                string query = @"SELECT s.*, u.UserId FROM Students s
                                LEFT JOIN Users u ON s.UserId = u.UserId
                                WHERE s.StudentId = @StudentId";

                SqlParameter[] parameters = { new SqlParameter("@StudentId", studentId) };
                DataTable dt = DBHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    hfStudentId.Value = studentId.ToString();
                    hfUserId.Value = row["UserId"] != DBNull.Value ? row["UserId"].ToString() : "0";

                    txtName.Text = row["Name"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtPhone.Text = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : "";

                    if (row["CourseId"] != DBNull.Value)
                        ddlCourse.SelectedValue = row["CourseId"].ToString();

                    txtAddress.Text = row["Address"] != DBNull.Value ? row["Address"].ToString() : "";

                    if (row["DateOfBirth"] != DBNull.Value)
                        txtDOB.Text = Convert.ToDateTime(row["DateOfBirth"]).ToString("yyyy-MM-dd");

                    lblFormTitle.Text = "Edit Student";
                    pnlCredentials.Visible = false; // Hide username/password when editing
                    btnSave.Text = "Update Student";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        private void DeleteStudent(int studentId)
        {
            try
            {
                // Soft delete - just mark as inactive
                string query = "UPDATE Students SET IsActive = 0 WHERE StudentId = @StudentId";
                SqlParameter[] parameters = { new SqlParameter("@StudentId", studentId) };
                DBHelper.ExecuteNonQuery(query, parameters);

                ShowMessage("Student deleted successfully!", "success");
                LoadStudents();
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int? courseId = ddlFilterCourse.SelectedValue != "0" ?
                            (int?)Convert.ToInt32(ddlFilterCourse.SelectedValue) : null;

            LoadStudents(txtSearch.Text.Trim(), courseId);
        }

        protected void ddlFilterCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            int? courseId = ddlFilterCourse.SelectedValue != "0" ?
                            (int?)Convert.ToInt32(ddlFilterCourse.SelectedValue) : null;

            LoadStudents(txtSearch.Text.Trim(), courseId);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlFilterCourse.SelectedIndex = 0;
            LoadStudents();
        }

        protected void gvStudents_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvStudents.PageIndex = e.NewPageIndex;

            int? courseId = ddlFilterCourse.SelectedValue != "0" ?
                            (int?)Convert.ToInt32(ddlFilterCourse.SelectedValue) : null;

            LoadStudents(txtSearch.Text.Trim(), courseId);
        }

        private void ClearForm()
        {
            hfStudentId.Value = "0";
            hfUserId.Value = "0";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            txtDOB.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            ddlCourse.SelectedIndex = 0;

            lblFormTitle.Text = "Add New Student";
            pnlCredentials.Visible = true;
            btnSave.Text = "Save Student";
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