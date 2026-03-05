<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="StudentManagementSystem.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - Student Management System</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { 
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); 
            height: 100vh; 
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .card { 
            border-radius: 15px; 
            box-shadow: 0 10px 25px rgba(0,0,0,0.3); 
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="row justify-content-center">
            <div class="col-md-5">
                <div class="card">
                    <div class="card-body p-5">
                        <h3 class="text-center mb-4">🎓 Student Management</h3>
                        <form id="form1" runat="server">
                            <div class="mb-3">
                                <label class="form-label">Username / Email</label>
                                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" 
                                             placeholder="Enter username"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" 
                                    ControlToValidate="txtUsername" ErrorMessage="Username required" 
                                    ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Password</label>
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" 
                                             CssClass="form-control" placeholder="Enter password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" 
                                    ControlToValidate="txtPassword" ErrorMessage="Password required" 
                                    ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Login As</label>
                                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="Admin">Admin</asp:ListItem>
                                    <asp:ListItem Value="Student">Student</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger d-block mb-3" 
                                       Visible="false"></asp:Label>

                            <asp:Button ID="btnLogin" runat="server" Text="Login" 
                                        CssClass="btn btn-primary w-100 mb-3" OnClick="btnLogin_Click" />

                            <div class="text-center">
                                <a href="Register.aspx">Don't have an account? Register</a>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
</body>
</html>