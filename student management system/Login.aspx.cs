using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Clear();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text)
                };

                DataTable dt = DBHelper.ExecuteStoredProcedure("sp_UserLogin", parameters);

                if (dt.Rows.Count > 0)
                {
                    string userRole = dt.Rows[0]["Role"].ToString();
                    string selectedRole = ddlRole.SelectedValue;

                    if (userRole == selectedRole)
                    {
                        Session["UserId"] = dt.Rows[0]["UserId"];
                        Session["Username"] = dt.Rows[0]["Username"];
                        Session["Email"] = dt.Rows[0]["Email"];
                        Session["Role"] = userRole;

                        if (userRole == "Admin")
                            Response.Redirect("Dashboard.aspx");
                        else
                            Response.Redirect("StudentDashboard.aspx");
                    }
                    else
                    {
                        ShowMessage("Invalid role selection!");
                    }
                }
                else
                {
                    ShowMessage("Invalid username or password!");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
        }
    }
}