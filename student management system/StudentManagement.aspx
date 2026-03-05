<%@ Page Title="Student Management" Language="C#" MasterPageFile="~/Site.Master" 
         AutoEventWireup="true" CodeBehind="StudentManagement.aspx.cs" Inherits="StudentManagementSystem.StudentManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">👨‍🎓 Student Management</h2>

    <!-- Add/Edit Student Section -->
    <div class="card mb-4">
        <div class="card-header bg-primary text-white">
            <h5 class="mb-0"><asp:Label ID="lblFormTitle" runat="server" Text="Add New Student"></asp:Label></h5>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Student Name *</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" 
                                     placeholder="Enter full name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                            ControlToValidate="txtName" ErrorMessage="Name is required" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="StudentValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Email *</label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" 
                                     CssClass="form-control" placeholder="student@email.com"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" 
                            ControlToValidate="txtEmail" ErrorMessage="Email is required" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="StudentValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Phone</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" 
                                     placeholder="1234567890"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Course *</label>
                        <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvCourse" runat="server" 
                            ControlToValidate="ddlCourse" InitialValue="0" 
                            ErrorMessage="Please select a course" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="StudentValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Date of Birth</label>
                        <asp:TextBox ID="txtDOB" runat="server" TextMode="Date" 
                                     CssClass="form-control"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" 
                                     placeholder="Enter address"></asp:TextBox>
                    </div>
                </div>

                <!-- Username and Password for new students -->
                <asp:Panel ID="pnlCredentials" runat="server" Visible="true">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Username (for login) *</label>
                                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" 
                                             placeholder="Create username"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Password *</label>
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" 
                                             CssClass="form-control" placeholder="Create password"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>

            <asp:HiddenField ID="hfStudentId" runat="server" Value="0" />
            <asp:HiddenField ID="hfUserId" runat="server" Value="0" />

            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" Visible="false"></asp:Label>

            <asp:Button ID="btnSave" runat="server" Text="Save Student" 
                        CssClass="btn btn-success" OnClick="btnSave_Click" 
                        ValidationGroup="StudentValidation" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" 
                        CssClass="btn btn-secondary ms-2" OnClick="btnCancel_Click" 
                        CausesValidation="false" />
        </div>
    </div>

    <!-- Search & Filter Section -->
    <div class="card mb-4">
        <div class="card-header bg-secondary text-white">
            <h5 class="mb-0">Search & Filter</h5>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-4">
                    <div class="input-group">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" 
                                     placeholder="Search by name..."></asp:TextBox>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" 
                                    CssClass="btn btn-primary" OnClick="btnSearch_Click" 
                                    CausesValidation="false" />
                    </div>
                </div>

                <div class="col-md-4">
                    <asp:DropDownList ID="ddlFilterCourse" runat="server" CssClass="form-select" 
                                      AutoPostBack="true" OnSelectedIndexChanged="ddlFilterCourse_SelectedIndexChanged">
                        <asp:ListItem Value="0">-- All Courses --</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-md-4">
                    <asp:Button ID="btnReset" runat="server" Text="Reset Filters" 
                                CssClass="btn btn-warning" OnClick="btnReset_Click" 
                                CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <!-- Students List -->
    <div class="card">
        <div class="card-header bg-info text-white">
            <h5 class="mb-0">Students List</h5>
        </div>
        <div class="card-body">
            <div class="table-responsive">
                <asp:GridView ID="gvStudents" runat="server" CssClass="table table-bordered table-hover table-striped" 
                              AutoGenerateColumns="False" DataKeyNames="StudentId"
                              OnRowCommand="gvStudents_RowCommand" AllowPaging="True" 
                              PageSize="10" OnPageIndexChanging="gvStudents_PageIndexChanging"
                              EmptyDataText="No students found.">
                    <Columns>
                        <asp:BoundField DataField="StudentId" HeaderText="ID" />
                        <asp:BoundField DataField="Name" HeaderText="Student Name" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" />
                        <asp:BoundField DataField="CourseName" HeaderText="Course" />
                        <asp:BoundField DataField="EnrollmentDate" HeaderText="Enrolled On" 
                                        DataFormatString="{0:dd-MMM-yyyy}" />
                        
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" 
                                    CommandName="EditStudent" 
                                    CommandArgument='<%# Eval("StudentId") %>'
                                    CssClass="btn btn-sm btn-warning me-1"
                                    CausesValidation="false"
                                    ToolTip="Edit Student">
                                    <i class="bi bi-pencil"></i> Edit
                                </asp:LinkButton>
                                
                                <asp:LinkButton ID="btnDelete" runat="server" 
                                    CommandName="DeleteStudent" 
                                    CommandArgument='<%# Eval("StudentId") %>'
                                    CssClass="btn btn-sm btn-danger"
                                    OnClientClick="return confirm('Are you sure you want to delete this student?');"
                                    CausesValidation="false"
                                    ToolTip="Delete Student">
                                    <i class="bi bi-trash"></i> Delete
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    
                    <HeaderStyle CssClass="table-dark" />
                    <PagerStyle CssClass="pagination justify-content-center" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>