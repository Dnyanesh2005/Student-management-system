<%@ Page Title="Teacher Management" Language="C#" MasterPageFile="~/Site.Master" 
         AutoEventWireup="true" CodeBehind="TeacherManagement.aspx.cs" Inherits="StudentManagementSystem.TeacherManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">👨‍🏫 Teacher Management</h2>

    <!-- Add/Edit Teacher Section -->
    <div class="card mb-4">
        <div class="card-header bg-warning text-dark">
            <h5 class="mb-0"><asp:Label ID="lblFormTitle" runat="server" Text="Add New Teacher"></asp:Label></h5>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Teacher Name *</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" 
                                     placeholder="Enter full name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                            ControlToValidate="txtName" ErrorMessage="Name is required" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="TeacherValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Subject</label>
                        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" 
                                     placeholder="e.g., Mathematics"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Email *</label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" 
                                     CssClass="form-control" placeholder="teacher@email.com"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" 
                            ControlToValidate="txtEmail" ErrorMessage="Email is required" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="TeacherValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Phone</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" 
                                     placeholder="1234567890"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-12">
                    <div class="mb-3">
                        <label class="form-label">Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" 
                                     TextMode="MultiLine" Rows="2" 
                                     placeholder="Enter address"></asp:TextBox>
                    </div>
                </div>
            </div>

            <asp:HiddenField ID="hfTeacherId" runat="server" Value="0" />
            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" Visible="false"></asp:Label>

            <asp:Button ID="btnSave" runat="server" Text="Save Teacher" 
                        CssClass="btn btn-success" OnClick="btnSave_Click" 
                        ValidationGroup="TeacherValidation" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" 
                        CssClass="btn btn-secondary ms-2" OnClick="btnCancel_Click" 
                        CausesValidation="false" />
        </div>
    </div>

    <!-- Teachers List -->
    <div class="card">
        <div class="card-header bg-primary text-white">
            <h5 class="mb-0">Teachers List</h5>
        </div>
        <div class="card-body">
            <div class="table-responsive">
                <asp:GridView ID="gvTeachers" runat="server" CssClass="table table-bordered table-hover table-striped" 
                              AutoGenerateColumns="False" DataKeyNames="TeacherId"
                              OnRowCommand="gvTeachers_RowCommand"
                              EmptyDataText="No teachers found.">
                    <Columns>
                        <asp:BoundField DataField="TeacherId" HeaderText="ID" ItemStyle-Width="50px" />
                        <asp:BoundField DataField="Name" HeaderText="Teacher Name" />
                        <asp:BoundField DataField="Subject" HeaderText="Subject" ItemStyle-Width="150px" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" ItemStyle-Width="120px" />
                        <asp:BoundField DataField="Address" HeaderText="Address" />
                        
                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" 
                                    CommandName="EditTeacher" 
                                    CommandArgument='<%# Eval("TeacherId") %>'
                                    CssClass="btn btn-sm btn-warning me-1"
                                    CausesValidation="false"
                                    ToolTip="Edit Teacher">
                                    <i class="bi bi-pencil"></i>
                                </asp:LinkButton>
                                
                                <asp:LinkButton ID="btnDelete" runat="server" 
                                    CommandName="DeleteTeacher" 
                                    CommandArgument='<%# Eval("TeacherId") %>'
                                    CssClass="btn btn-sm btn-danger"
                                    OnClientClick="return confirm('Are you sure you want to delete this teacher?');"
                                    CausesValidation="false"
                                    ToolTip="Delete Teacher">
                                    <i class="bi bi-trash"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="table-dark" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>