using System;
using System.Data;
using System.Web.UI;

namespace StudentManagementSystem
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDashboardStats();
                LoadRecentStudents();
            }
        }

        private void LoadDashboardStats()
        {
            try
            {
                DataTable dt = DBHelper.ExecuteStoredProcedure("sp_GetDashboardStats");

                if (dt.Rows.Count > 0)
                {
                    lblTotalStudents.Text = dt.Rows[0]["TotalStudents"].ToString();
                    lblTotalCourses.Text = dt.Rows[0]["TotalCourses"].ToString();
                    lblTotalTeachers.Text = dt.Rows[0]["TotalTeachers"].ToString();
                    lblTotalAttendance.Text = dt.Rows[0]["TotalAttendance"].ToString();
                }
            }
            catch (Exception)
            {
                lblTotalStudents.Text = "0";
                lblTotalCourses.Text = "0";
                lblTotalTeachers.Text = "0";
                lblTotalAttendance.Text = "0";
            }
        }

        private void LoadRecentStudents()
        {
            try
            {
                string query = @"SELECT TOP 5 s.Name, s.Email, c.CourseName, s.EnrollmentDate
                                FROM Students s
                                LEFT JOIN Courses c ON s.CourseId = c.CourseId
                                WHERE s.IsActive = 1
                                ORDER BY s.EnrollmentDate DESC";

                DataTable dt = DBHelper.ExecuteQuery(query);
                gvRecentStudents.DataSource = dt;
                gvRecentStudents.DataBind();
            }
            catch (Exception)
            {
                // Table doesn't exist yet
            }
        }
    }
}