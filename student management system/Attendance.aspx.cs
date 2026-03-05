using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class Attendance : System.Web.UI.Page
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
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtBulkDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                LoadStudents();
                LoadCourses();
                LoadAttendanceRecords();
            }
        }

        private void LoadStudents()
        {
            try
            {
                string query = @"SELECT s.StudentId, s.Name + ' (' + ISNULL(c.CourseName, 'No Course') + ')' as DisplayName 
                                FROM Students s
                                LEFT JOIN Courses c ON s.CourseId = c.CourseId
                                WHERE s.IsActive = 1
                                ORDER BY s.Name";

                DataTable dt = DBHelper.ExecuteQuery(query);

                // For single attendance dropdown
                ddlStudent.DataSource = dt;
                ddlStudent.DataTextField = "DisplayName";
                ddlStudent.DataValueField = "StudentId";
                ddlStudent.DataBind();
                ddlStudent.Items.Insert(0, new ListItem("-- Select Student --", "0"));

                // For filter dropdown
                ddlFilterStudent.DataSource = dt;
                ddlFilterStudent.DataTextField = "DisplayName";
                ddlFilterStudent.DataValueField = "StudentId";
                ddlFilterStudent.DataBind();
                ddlFilterStudent.Items.Insert(0, new ListItem("-- All Students --", "0"));
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading students: " + ex.Message, "danger");
            }
        }

        private void LoadCourses()
        {
            try
            {
                string query = "SELECT CourseId, CourseName FROM Courses WHERE IsActive = 1 ORDER BY CourseName";
                DataTable dt = DBHelper.ExecuteQuery(query);

                ddlBulkCourse.DataSource = dt;
                ddlBulkCourse.DataTextField = "CourseName";
                ddlBulkCourse.DataValueField = "CourseId";
                ddlBulkCourse.DataBind();
                ddlBulkCourse.Items.Insert(0, new ListItem("-- All Courses --", "0"));
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading courses: " + ex.Message, "danger");
            }
        }

        protected void btnMarkAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@StudentId", ddlStudent.SelectedValue),
                    new SqlParameter("@AttendanceDate", txtDate.Text),
                    new SqlParameter("@Status", ddlStatus.SelectedValue),
                    new SqlParameter("@Remarks", string.IsNullOrEmpty(txtRemarks.Text) ? (object)DBNull.Value : txtRemarks.Text.Trim())
                };

                DBHelper.ExecuteStoredProcedure("sp_MarkAttendance", parameters);

                ShowMessage("Attendance marked successfully!", "success");
                ClearForm();
                LoadAttendanceRecords();
            }
            catch (Exception)
            {
                // If stored procedure doesn't exist, use direct insert
                try
                {
                    string checkQuery = @"SELECT COUNT(*) FROM Attendance 
                                         WHERE StudentId = @StudentId AND AttendanceDate = @Date";

                    SqlParameter[] checkParams = {
                        new SqlParameter("@StudentId", ddlStudent.SelectedValue),
                        new SqlParameter("@Date", txtDate.Text)
                    };

                    int exists = Convert.ToInt32(DBHelper.ExecuteScalar(checkQuery, checkParams));

                    string query;
                    if (exists > 0)
                    {
                        query = @"UPDATE Attendance SET Status = @Status, Remarks = @Remarks 
                                 WHERE StudentId = @StudentId AND AttendanceDate = @Date";
                    }
                    else
                    {
                        query = @"INSERT INTO Attendance (StudentId, AttendanceDate, Status, Remarks, CreatedDate)
                                 VALUES (@StudentId, @Date, @Status, @Remarks, GETDATE())";
                    }

                    SqlParameter[] parameters = {
                        new SqlParameter("@StudentId", ddlStudent.SelectedValue),
                        new SqlParameter("@Date", txtDate.Text),
                        new SqlParameter("@Status", ddlStatus.SelectedValue),
                        new SqlParameter("@Remarks", string.IsNullOrEmpty(txtRemarks.Text) ? (object)DBNull.Value : txtRemarks.Text.Trim())
                    };

                    DBHelper.ExecuteNonQuery(query, parameters);
                    ShowMessage("Attendance marked successfully!", "success");
                    ClearForm();
                    LoadAttendanceRecords();
                }
                catch (Exception ex)
                {
                    ShowMessage("Error: " + ex.Message, "danger");
                }
            }
        }

        protected void btnLoadStudents_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT s.StudentId, s.Name, ISNULL(c.CourseName, 'No Course') as CourseName 
                                FROM Students s
                                LEFT JOIN Courses c ON s.CourseId = c.CourseId
                                WHERE s.IsActive = 1";

                if (ddlBulkCourse.SelectedValue != "0")
                {
                    query += " AND s.CourseId = @CourseId";
                }

                query += " ORDER BY s.Name";

                SqlParameter[] parameters = null;
                if (ddlBulkCourse.SelectedValue != "0")
                {
                    parameters = new SqlParameter[] {
                        new SqlParameter("@CourseId", ddlBulkCourse.SelectedValue)
                    };
                }

                DataTable dt = DBHelper.ExecuteQuery(query, parameters);
                gvBulkAttendance.DataSource = dt;
                gvBulkAttendance.DataBind();

                pnlBulkAttendance.Visible = dt.Rows.Count > 0;

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("No students found for the selected course.", "warning");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnSaveBulk_Click(object sender, EventArgs e)
        {
            try
            {
                int savedCount = 0;

                foreach (GridViewRow row in gvBulkAttendance.Rows)
                {
                    int studentId = Convert.ToInt32(gvBulkAttendance.DataKeys[row.RowIndex].Value);
                    DropDownList ddlStatus = (DropDownList)row.FindControl("ddlBulkStatus");

                    // Check if already exists
                    string checkQuery = @"SELECT COUNT(*) FROM Attendance 
                                         WHERE StudentId = @StudentId AND AttendanceDate = @Date";

                    SqlParameter[] checkParams = {
                        new SqlParameter("@StudentId", studentId),
                        new SqlParameter("@Date", txtBulkDate.Text)
                    };

                    int exists = Convert.ToInt32(DBHelper.ExecuteScalar(checkQuery, checkParams));

                    string query;
                    if (exists > 0)
                    {
                        query = @"UPDATE Attendance SET Status = @Status 
                                 WHERE StudentId = @StudentId AND AttendanceDate = @Date";
                    }
                    else
                    {
                        query = @"INSERT INTO Attendance (StudentId, AttendanceDate, Status, CreatedDate)
                                 VALUES (@StudentId, @Date, @Status, GETDATE())";
                    }

                    SqlParameter[] parameters = {
                        new SqlParameter("@StudentId", studentId),
                        new SqlParameter("@Date", txtBulkDate.Text),
                        new SqlParameter("@Status", ddlStatus.SelectedValue)
                    };

                    DBHelper.ExecuteNonQuery(query, parameters);
                    savedCount++;
                }

                ShowMessage($"Bulk attendance saved successfully! ({savedCount} records)", "success");
                pnlBulkAttendance.Visible = false;
                LoadAttendanceRecords();
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        private void LoadAttendanceRecords(int? studentId = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                string query = @"SELECT a.AttendanceId, s.Name as StudentName, 
                                ISNULL(c.CourseName, 'No Course') as CourseName, 
                                a.AttendanceDate, a.Status, a.Remarks
                                FROM Attendance a
                                INNER JOIN Students s ON a.StudentId = s.StudentId
                                LEFT JOIN Courses c ON s.CourseId = c.CourseId
                                WHERE 1=1";

                var paramList = new System.Collections.Generic.List<SqlParameter>();

                if (studentId.HasValue && studentId.Value > 0)
                {
                    query += " AND a.StudentId = @StudentId";
                    paramList.Add(new SqlParameter("@StudentId", studentId.Value));
                }

                if (fromDate.HasValue)
                {
                    query += " AND a.AttendanceDate >= @FromDate";
                    paramList.Add(new SqlParameter("@FromDate", fromDate.Value));
                }

                if (toDate.HasValue)
                {
                    query += " AND a.AttendanceDate <= @ToDate";
                    paramList.Add(new SqlParameter("@ToDate", toDate.Value));
                }

                query += " ORDER BY a.AttendanceDate DESC, s.Name";

                DataTable dt = DBHelper.ExecuteQuery(query, paramList.Count > 0 ? paramList.ToArray() : null);
                gvAttendance.DataSource = dt;
                gvAttendance.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading attendance records: " + ex.Message, "danger");
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            int? studentId = ddlFilterStudent.SelectedValue != "0" ?
                            (int?)Convert.ToInt32(ddlFilterStudent.SelectedValue) : null;

            DateTime? fromDate = !string.IsNullOrEmpty(txtFromDate.Text) ?
                                (DateTime?)Convert.ToDateTime(txtFromDate.Text) : null;

            DateTime? toDate = !string.IsNullOrEmpty(txtToDate.Text) ?
                              (DateTime?)Convert.ToDateTime(txtToDate.Text) : null;

            LoadAttendanceRecords(studentId, fromDate, toDate);
        }

        protected void ddlFilterStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnFilter_Click(sender, e);
        }

        protected void gvAttendance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteAttendance")
            {
                try
                {
                    int attendanceId = Convert.ToInt32(e.CommandArgument);
                    string query = "DELETE FROM Attendance WHERE AttendanceId = @AttendanceId";
                    SqlParameter[] parameters = { new SqlParameter("@AttendanceId", attendanceId) };
                    DBHelper.ExecuteNonQuery(query, parameters);

                    ShowMessage("Attendance record deleted successfully!", "success");
                    LoadAttendanceRecords();
                }
                catch (Exception ex)
                {
                    ShowMessage("Error: " + ex.Message, "danger");
                }
            }
        }

        protected void gvAttendance_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAttendance.PageIndex = e.NewPageIndex;

            int? studentId = ddlFilterStudent.SelectedValue != "0" ?
                            (int?)Convert.ToInt32(ddlFilterStudent.SelectedValue) : null;

            DateTime? fromDate = !string.IsNullOrEmpty(txtFromDate.Text) ?
                                (DateTime?)Convert.ToDateTime(txtFromDate.Text) : null;

            DateTime? toDate = !string.IsNullOrEmpty(txtToDate.Text) ?
                              (DateTime?)Convert.ToDateTime(txtToDate.Text) : null;

            LoadAttendanceRecords(studentId, fromDate, toDate);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            ddlStudent.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtRemarks.Text = "";
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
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