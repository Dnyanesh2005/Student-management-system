using System;
using System.Web.UI;

namespace StudentManagementSystem
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["UserId"] == null)
            {
                // Redirect to login if not logged in
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Display username
                if (Session["Username"] != null)
                {
                    lblUsername.Text = Session["Username"].ToString();
                }
                else
                {
                    lblUsername.Text = "User";
                }

                // Display role and show appropriate menu
                if (Session["Role"] != null)
                {
                    string role = Session["Role"].ToString();
                    lblRole.Text = role;

                    // Show menu based on role
                    if (role == "Admin")
                    {
                        phAdminMenu.Visible = true;
                        phStudentMenu.Visible = false;
                    }
                    else if (role == "Student")
                    {
                        phAdminMenu.Visible = false;
                        phStudentMenu.Visible = true;
                    }
                    else
                    {
                        // Invalid role - logout
                        Session.Clear();
                        Response.Redirect("Login.aspx");
                    }
                }
                else
                {
                    // No role in session - logout
                    Session.Clear();
                    Response.Redirect("Login.aspx");
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // Clear all session data
            Session.Clear();
            Session.Abandon();

            // Clear authentication cookie if exists
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
            }

            // Redirect to login page
            Response.Redirect("Login.aspx");
        }
    }
}