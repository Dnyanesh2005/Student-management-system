using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class MyAttendance : System.Web.UI.Page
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
                LoadAttendanceStats();
                LoadAttendanceRecords();
                LoadMonthlySummary();
            }
        }

        private void LoadAttendanceStats()
        {
            try
            {
                if (Session["StudentId"] == null)
                {
                    // Try to get StudentId from database using UserId
                    int userId = Convert.ToInt32(Session["UserId"]);
                    string query = "SELECT StudentId FROM Students WHERE UserId = @UserId";
                    SqlParameter[] param = { new SqlParameter("@UserId", userId) };
                    object result = DBHelper.ExecuteScalar(query, param);

                    if (result != null)
                    {
                        Session["StudentId"] = result;
                    }
                    else
                    {
                        lblTotalPresent.Text = "0";
                        lblTotalAbsent.Text = "0";
                        lblTotalDays.Text = "0";
                        lblPercentage.Text = "0";
                        return;
                    }
                }

                int studentId = Convert.ToInt32(Session["StudentId"]);

                string statsQuery = @"SELECT 
                                        ISNULL(SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END), 0) AS TotalPresent,
                                        ISNULL(SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END), 0) AS TotalAbsent,
                                        COUNT(*) AS TotalDays
                                     FROM Attendance
                                     WHERE StudentId = @StudentId";

                SqlParameter[] parameters = { new SqlParameter("@StudentId", studentId) };
                DataTable dt = DBHelper.ExecuteQuery(statsQuery, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int totalPresent = Convert.ToInt32(row["TotalPresent"]);
                    int totalAbsent = Convert.ToInt32(row["TotalAbsent"]);
                    int totalDays = Convert.ToInt32(row["TotalDays"]);

                    lblTotalPresent.Text = totalPresent.ToString();
                    lblTotalAbsent.Text = totalAbsent.ToString();
                    lblTotalDays.Text = totalDays.ToString();

                    if (totalDays > 0)
                    {
                        double percentage = (totalPresent * 100.0) / totalDays;
                        lblPercentage.Text = percentage.ToString("F1");
                    }
                    else
                    {
                        lblPercentage.Text = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading stats: " + ex.Message);
                lblTotalPresent.Text = "0";
                lblTotalAbsent.Text = "0";
                lblTotalDays.Text = "0";
                lblPercentage.Text = "0";
            }
        }

        private void LoadAttendanceRecords(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                if (Session["StudentId"] == null)
                    return;

                int studentId = Convert.ToInt32(Session["StudentId"]);

                string query = @"SELECT AttendanceDate, Status, ISNULL(Remarks, '-') as Remarks, CreatedDate
                                FROM Attendance
                                WHERE StudentId = @StudentId";

                var paramList = new System.Collections.Generic.List<SqlParameter>();
                paramList.Add(new SqlParameter("@StudentId", studentId));

                if (fromDate.HasValue)
                {
                    query += " AND AttendanceDate >= @FromDate";
                    paramList.Add(new SqlParameter("@FromDate", fromDate.Value));
                }

                if (toDate.HasValue)
                {
                    query += " AND AttendanceDate <= @ToDate";
                    paramList.Add(new SqlParameter("@ToDate", toDate.Value));
                }

                query += " ORDER BY AttendanceDate DESC";

                DataTable dt = DBHelper.ExecuteQuery(query, paramList.ToArray());
                gvAttendance.DataSource = dt;
                gvAttendance.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading records: " + ex.Message);
            }
        }

        private void LoadMonthlySummary()
        {
            try
            {
                if (Session["StudentId"] == null)
                    return;

                int studentId = Convert.ToInt32(Session["StudentId"]);

                string query = @"SELECT 
                                    FORMAT(AttendanceDate, 'MMMM yyyy') as Month,
                                    SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) as TotalPresent,
                                    SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END) as TotalAbsent,
                                    COUNT(*) as Total,
                                    CAST(SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) * 100.0 / COUNT(*) as DECIMAL(5,1)) as Percentage
                                FROM Attendance
                                WHERE StudentId = @StudentId
                                GROUP BY FORMAT(AttendanceDate, 'MMMM yyyy'), YEAR(AttendanceDate), MONTH(AttendanceDate)
                                ORDER BY YEAR(AttendanceDate) DESC, MONTH(AttendanceDate) DESC";

                SqlParameter[] parameters = { new SqlParameter("@StudentId", studentId) };
                DataTable dt = DBHelper.ExecuteQuery(query, parameters);

                gvMonthlySummary.DataSource = dt;
                gvMonthlySummary.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading monthly summary: " + ex.Message);
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = !string.IsNullOrEmpty(txtFromDate.Text) ?
                                (DateTime?)Convert.ToDateTime(txtFromDate.Text) : null;

            DateTime? toDate = !string.IsNullOrEmpty(txtToDate.Text) ?
                              (DateTime?)Convert.ToDateTime(txtToDate.Text) : null;

            LoadAttendanceRecords(fromDate, toDate);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            LoadAttendanceRecords();
        }

        protected void gvAttendance_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAttendance.PageIndex = e.NewPageIndex;

            DateTime? fromDate = !string.IsNullOrEmpty(txtFromDate.Text) ?
                                (DateTime?)Convert.ToDateTime(txtFromDate.Text) : null;

            DateTime? toDate = !string.IsNullOrEmpty(txtToDate.Text) ?
                              (DateTime?)Convert.ToDateTime(txtToDate.Text) : null;

            LoadAttendanceRecords(fromDate, toDate);
        }
    }
}