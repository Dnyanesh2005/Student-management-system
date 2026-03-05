<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/Site.Master" 
         AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="StudentManagementSystem.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">👤 My Profile</h2>

    <div class="row">
        <!-- Profile Information -->
        <div class="col-md-6 mb-4">
            <div class="card">
                <div class="card-header bg-primary text-white">
                    <h5 class="mb-0">Profile Information</h5>
                </div>
                <div class="card-body">
                    <!-- Student Info Panel (Only visible for students) -->
                    <asp:Panel ID="pnlStudentInfo" runat="server" Visible="false">
                        <div class="mb-3">
                            <label class="form-label">Full Name</label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                                ControlToValidate="txtName" ErrorMessage="Name is required" 
                                ForeColor="Red" Display="Dynamic" ValidationGroup="ProfileValidation"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Phone</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" 
                                         placeholder="Enter phone number"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Address</label>
                            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" 
                                         TextMode="MultiLine" Rows="3" placeholder="Enter address"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Date of Birth</label>
                            <asp:TextBox ID="txtDOB" runat="server" TextMode="Date" 
                                         CssClass="form-control"></asp:TextBox>
                        </div>
                    </asp:Panel>

                    <div class="mb-3">
                        <label class="form-label">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" 
                                     CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Username</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" 
                                     ReadOnly="true"></asp:TextBox>
                    </div>

                    <asp:Label ID="lblProfileMessage" runat="server" CssClass="d-block mb-3" 
                               Visible="false"></asp:Label>

                    <asp:Button ID="btnUpdateProfile" runat="server" Text="Update Profile" 
                                CssClass="btn btn-primary" OnClick="btnUpdateProfile_Click"
                                ValidationGroup="ProfileValidation" />
                </div>
            </div>
        </div>

        <!-- Change Password & Account Info -->
        <div class="col-md-6 mb-4">
            <!-- Change Password -->
            <div class="card mb-4">
                <div class="card-header bg-warning text-dark">
                    <h5 class="mb-0">Change Password</h5>
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label">Current Password</label>
                        <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password" 
                                     CssClass="form-control" placeholder="Enter current password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvOldPassword" runat="server" 
                            ControlToValidate="txtOldPassword" ErrorMessage="Current password required" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="PasswordValidation"></asp:RequiredFieldValidator>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">New Password</label>
                        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" 
                                     CssClass="form-control" placeholder="Enter new password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" 
                            ControlToValidate="txtNewPassword" ErrorMessage="New password required" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="PasswordValidation"></asp:RequiredFieldValidator>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Confirm New Password</label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" 
                                     CssClass="form-control" placeholder="Re-enter new password"></asp:TextBox>
                        <asp:CompareValidator ID="cvPassword" runat="server" 
                            ControlToValidate="txtConfirmPassword" 
                            ControlToCompare="txtNewPassword" 
                            ErrorMessage="Passwords don't match" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="PasswordValidation"></asp:CompareValidator>
                    </div>

                    <asp:Label ID="lblPasswordMessage" runat="server" CssClass="d-block mb-3" 
                               Visible="false"></asp:Label>

                    <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" 
                                CssClass="btn btn-warning" OnClick="btnChangePassword_Click"
                                ValidationGroup="PasswordValidation" />
                </div>
            </div>

            <!-- Account Information -->
            <div class="card">
                <div class="card-header bg-info text-white">
                    <h5 class="mb-0">Account Information</h5>
                </div>
                <div class="card-body">
                    <table class="table table-borderless mb-0">
                        <tr>
                            <th width="40%">User ID:</th>
                            <td><asp:Label ID="lblUserId" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Role:</th>
                            <td>
                                <span class="badge bg-primary p-2">
                                    <asp:Label ID="lblRole" runat="server" Text="N/A"></asp:Label>
                                </span>
                            </td>
                        </tr>
                        <tr>
                            <th>Account Created:</th>
                            <td><asp:Label ID="lblCreatedDate" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Status:</th>
                            <td>
                                <span class="badge bg-success p-2">
                                    <asp:Label ID="lblStatus" runat="server" Text="Active"></asp:Label>
                                </span>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </div>
</asp:Content>