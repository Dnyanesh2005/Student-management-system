<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="StudentManagementSystem.Register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register - Student Management System</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); min-height: 100vh; padding: 50px 0; }
        .card { border-radius: 15px; box-shadow: 0 10px 25px rgba(0,0,0,0.3); }
    </style>
</head>
<body>
    <div class="container">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card">
                    <div class="card-body p-5">
                        <h3 class="text-center mb-4">📝 Create Account</h3>
                        <form id="form1" runat="server">
                            <div class="mb-3">
                                <label class="form-label">Username</label>
                                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" 
                                             placeholder="Choose username"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" 
                                    ControlToValidate="txtUsername" ErrorMessage="Username is required" 
                                    ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Email</label>
                                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" 
                                             CssClass="form-control" placeholder="your@email.com"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" 
                                    ControlToValidate="txtEmail" ErrorMessage="Email is required" 
                                    ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revEmail" runat="server" 
                                    ControlToValidate="txtEmail" 
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                    ErrorMessage="Invalid email format" ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Password</label>
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" 
                                             CssClass="form-control" placeholder="Create password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" 
                                    ControlToValidate="txtPassword" ErrorMessage="Password is required" 
                                    ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Confirm Password</label>
                                <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" 
                                             CssClass="form-control" placeholder="Re-enter password"></asp:TextBox>
                                <asp:CompareValidator ID="cvPassword" runat="server" 
                                    ControlToValidate="txtConfirmPassword" 
                                    ControlToCompare="txtPassword" 
                                    ErrorMessage="Passwords don't match" ForeColor="Red" Display="Dynamic"></asp:CompareValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Register As</label>
                                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="Student" Selected="True">Student</asp:ListItem>
                                    <asp:ListItem Value="Admin">Admin</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" 
                                       Visible="false"></asp:Label>

                            <asp:Button ID="btnRegister" runat="server" Text="Register" 
                                        CssClass="btn btn-success w-100 mb-3" OnClick="btnRegister_Click" />

                            <div class="text-center">
                                <a href="Login.aspx">Already have an account? Login</a>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
</body>
</html>