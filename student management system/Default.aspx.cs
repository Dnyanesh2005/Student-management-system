using System;
using System.Web.UI;

namespace StudentManagementSystem
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is already logged in
            if (Session["UserId"] != null)
            {
                string role = Session["Role"].ToString();

                if (role == "Admin")
                {
                    Response.Redirect("Dashboard.aspx");
                }
                else if (role == "Student")
                {
                    Response.Redirect("StudentDashboard.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }
    }
}