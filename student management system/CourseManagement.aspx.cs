using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class CourseManagement : System.Web.UI.Page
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
            }
        }

        private void LoadCourses()
        {
            try
            {
                string query = @"SELECT CourseId, CourseName, Duration, Fees, Description, CreatedDate 
                                FROM Courses 
                                WHERE IsActive = 1 
                                ORDER BY CourseName";

                DataTable dt = DBHelper.ExecuteQuery(query);
                gvCourses.DataSource = dt;
                gvCourses.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading courses: " + ex.Message, "danger");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int courseId = Convert.ToInt32(hfCourseId.Value);

                if (courseId == 0) // Add new course
                {
                    string query = @"INSERT INTO Courses (CourseName, Duration, Fees, Description, CreatedDate, IsActive)
                                    VALUES (@CourseName, @Duration, @Fees, @Description, GETDATE(), 1)";

                    SqlParameter[] parameters = {
                        new SqlParameter("@CourseName", txtCourseName.Text.Trim()),
                        new SqlParameter("@Duration", string.IsNullOrEmpty(txtDuration.Text) ? (object)DBNull.Value : txtDuration.Text.Trim()),
                        new SqlParameter("@Fees", string.IsNullOrEmpty(txtFees.Text) ? (object)DBNull.Value : Convert.ToDecimal(txtFees.Text)),
                        new SqlParameter("@Description", string.IsNullOrEmpty(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text.Trim())
                    };

                    DBHelper.ExecuteNonQuery(query, parameters);
                    ShowMessage("Course added successfully!", "success");
                }
                else // Update existing course
                {
                    string query = @"UPDATE Courses 
                                    SET CourseName = @CourseName, Duration = @Duration, 
                                        Fees = @Fees, Description = @Description
                                    WHERE CourseId = @CourseId";

                    SqlParameter[] parameters = {
                        new SqlParameter("@CourseId", courseId),
                        new SqlParameter("@CourseName", txtCourseName.Text.Trim()),
                        new SqlParameter("@Duration", string.IsNullOrEmpty(txtDuration.Text) ? (object)DBNull.Value : txtDuration.Text.Trim()),
                        new SqlParameter("@Fees", string.IsNullOrEmpty(txtFees.Text) ? (object)DBNull.Value : Convert.ToDecimal(txtFees.Text)),
                        new SqlParameter("@Description", string.IsNullOrEmpty(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text.Trim())
                    };

                    DBHelper.ExecuteNonQuery(query, parameters);
                    ShowMessage("Course updated successfully!", "success");
                }

                ClearForm();
                LoadCourses();
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int courseId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditCourse")
            {
                LoadCourseForEdit(courseId);
            }
            else if (e.CommandName == "DeleteCourse")
            {
                DeleteCourse(courseId);
            }
        }

        private void LoadCourseForEdit(int courseId)
        {
            try
            {
                string query = "SELECT * FROM Courses WHERE CourseId = @CourseId";
                SqlParameter[] parameters = { new SqlParameter("@CourseId", courseId) };
                DataTable dt = DBHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    hfCourseId.Value = courseId.ToString();
                    txtCourseName.Text = row["CourseName"].ToString();
                    txtDuration.Text = row["Duration"] != DBNull.Value ? row["Duration"].ToString() : "";
                    txtFees.Text = row["Fees"] != DBNull.Value ? row["Fees"].ToString() : "";
                    txtDescription.Text = row["Description"] != DBNull.Value ? row["Description"].ToString() : "";

                    lblFormTitle.Text = "Edit Course";
                    btnSave.Text = "Update Course";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        private void DeleteCourse(int courseId)
        {
            try
            {
                // Soft delete - mark as inactive
                string query = "UPDATE Courses SET IsActive = 0 WHERE CourseId = @CourseId";
                SqlParameter[] parameters = { new SqlParameter("@CourseId", courseId) };
                DBHelper.ExecuteNonQuery(query, parameters);

                ShowMessage("Course deleted successfully!", "success");
                LoadCourses();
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
            hfCourseId.Value = "0";
            txtCourseName.Text = "";
            txtDuration.Text = "";
            txtFees.Text = "";
            txtDescription.Text = "";

            lblFormTitle.Text = "Add New Course";
            btnSave.Text = "Save Course";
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