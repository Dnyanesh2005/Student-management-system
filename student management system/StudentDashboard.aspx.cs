using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace StudentManagementSystem
{
    public partial class StudentDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in as Student
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStudentProfile();
                LoadAttendanceStats();
                LoadRecentAttendance();
            }
        }

        private void LoadStudentProfile()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);

                string query = @"SELECT s.StudentId, s.Name, s.Email, s.Phone, s.Address, 
                                s.DateOfBirth, s.EnrollmentDate,
                                c.CourseId, c.CourseName, c.Duration, c.Fees, c.Description
                                FROM Students s
                                LEFT JOIN Courses c ON s.CourseId = c.CourseId
                                WHERE s.UserId = @UserId AND s.IsActive = 1";

                SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };
                DataTable dt = DBHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // Store StudentId in Session for use in other pages
                    Session["StudentId"] = row["StudentId"];

                    // Profile Information
                    lblStudentId.Text = row["StudentId"].ToString();
                    lblStudentName.Text = row["Name"].ToString();
                    lblName.Text = row["Name"].ToString();
                    lblEmail.Text = row["Email"].ToString();
                    lblPhone.Text = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : "Not Provided";

                    // Course Information
                    if (row["CourseName"] != DBNull.Value)
                    {
                        lblCourse.Text = row["CourseName"].ToString();
                        lblCourseName.Text = row["CourseName"].ToString();
                        lblCourseNameDetail.Text = row["CourseName"].ToString();
                        lblDuration.Text = row["Duration"] != DBNull.Value ? row["Duration"].ToString() : "N/A";
                        lblFees.Text = row["Fees"] != DBNull.Value ? Convert.ToDecimal(row["Fees"]).ToString("C") : "N/A";
                        lblDescription.Text = row["Description"] != DBNull.Value ? row["Description"].ToString() : "N/A";
                    }
                    else
                    {
                        lblCourse.Text = "Not Enrolled";
                        lblCourseName.Text = "Not Enrolled";
                        lblCourseNameDetail.Text = "Not Enrolled";
                        lblDuration.Text = "N/A";
                        lblFees.Text = "N/A";
                        lblDescription.Text = "Please contact admin to enroll in a course.";
                    }

                    // Enrollment Date
                    if (row["EnrollmentDate"] != DBNull.Value)
                    {
                        lblEnrollmentDate.Text = Convert.ToDateTime(row["EnrollmentDate"]).ToString("dd-MMM-yyyy");
                    }
                    else
                    {
                        lblEnrollmentDate.Text = "N/A";
                    }
                }
                else
                {
                    // Student record not found - use session data
                    lblStudentName.Text = Session["Username"] != null ? Session["Username"].ToString() : "Student";
                    lblName.Text = Session["Username"] != null ? Session["Username"].ToString() : "N/A";
                    lblEmail.Text = Session["Email"] != null ? Session["Email"].ToString() : "N/A";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading profile: " + ex.Message);
            }
        }

        private void LoadAttendanceStats()
        {
            try
            {
                if (Session["StudentId"] == null)
                    return;

                int studentId = Convert.ToInt32(Session["StudentId"]);

                string query = @"SELECT 
                                    ISNULL(SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END), 0) AS TotalPresent,
                                    ISNULL(SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END), 0) AS TotalAbsent,
                                    COUNT(*) AS TotalDays
                                FROM Attendance
                                WHERE StudentId = @StudentId";

                SqlParameter[] parameters = { new SqlParameter("@StudentId", studentId) };
                DataTable dt = DBHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int totalPresent = Convert.ToInt32(row["TotalPresent"]);
                    int totalAbsent = Convert.ToInt32(row["TotalAbsent"]);
                    int totalDays = Convert.ToInt32(row["TotalDays"]);

                    lblTotalPresent.Text = totalPresent.ToString();
                    lblTotalAbsent.Text = totalAbsent.ToString();

                    if (totalDays > 0)
                    {
                        double percentage = (totalPresent * 100.0) / totalDays;
                        lblAttendancePercent.Text = percentage.ToString("F1");
                    }
                    else
                    {
                        lblAttendancePercent.Text = "0";
                    }
                }
                else
                {
                    lblTotalPresent.Text = "0";
                    lblTotalAbsent.Text = "0";
                    lblAttendancePercent.Text = "0";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading attendance stats: " + ex.Message);
                lblTotalPresent.Text = "0";
                lblTotalAbsent.Text = "0";
                lblAttendancePercent.Text = "0";
            }
        }

        private void LoadRecentAttendance()
        {
            try
            {
                if (Session["StudentId"] == null)
                    return;

                int studentId = Convert.ToInt32(Session["StudentId"]);

                string query = @"SELECT TOP 10 AttendanceDate, Status, ISNULL(Remarks, '-') as Remarks
                                FROM Attendance
                                WHERE StudentId = @StudentId
                                ORDER BY AttendanceDate DESC";

                SqlParameter[] parameters = { new SqlParameter("@StudentId", studentId) };
                DataTable dt = DBHelper.ExecuteQuery(query, parameters);

                gvRecentAttendance.DataSource = dt;
                gvRecentAttendance.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading attendance: " + ex.Message);
            }
        }
    }
}