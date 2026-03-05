<%@ Page Title="Course Management" Language="C#" MasterPageFile="~/Site.Master" 
         AutoEventWireup="true" CodeBehind="CourseManagement.aspx.cs" Inherits="StudentManagementSystem.CourseManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">📚 Course Management</h2>

    <!-- Add/Edit Course Section -->
    <div class="card mb-4">
        <div class="card-header bg-success text-white">
            <h5 class="mb-0"><asp:Label ID="lblFormTitle" runat="server" Text="Add New Course"></asp:Label></h5>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-6">
                    <div class="mb-3">
                        <label class="form-label">Course Name *</label>
                        <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" 
                                     placeholder="Enter course name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCourseName" runat="server" 
                            ControlToValidate="txtCourseName" ErrorMessage="Course name is required" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="CourseValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="mb-3">
                        <label class="form-label">Duration</label>
                        <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" 
                                     placeholder="e.g., 6 Months"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="mb-3">
                        <label class="form-label">Fees</label>
                        <asp:TextBox ID="txtFees" runat="server" CssClass="form-control" 
                                     placeholder="0.00"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-12">
                    <div class="mb-3">
                        <label class="form-label">Description</label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" 
                                     TextMode="MultiLine" Rows="3" 
                                     placeholder="Enter course description"></asp:TextBox>
                    </div>
                </div>
            </div>

            <asp:HiddenField ID="hfCourseId" runat="server" Value="0" />
            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" Visible="false"></asp:Label>

            <asp:Button ID="btnSave" runat="server" Text="Save Course" 
                        CssClass="btn btn-success" OnClick="btnSave_Click" 
                        ValidationGroup="CourseValidation" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" 
                        CssClass="btn btn-secondary ms-2" OnClick="btnCancel_Click" 
                        CausesValidation="false" />
        </div>
    </div>

    <!-- Courses List -->
    <div class="card">
        <div class="card-header bg-primary text-white">
            <h5 class="mb-0">Courses List</h5>
        </div>
        <div class="card-body">
            <div class="table-responsive">
                <asp:GridView ID="gvCourses" runat="server" CssClass="table table-bordered table-hover table-striped" 
                              AutoGenerateColumns="False" DataKeyNames="CourseId"
                              OnRowCommand="gvCourses_RowCommand"
                              EmptyDataText="No courses found.">
                    <Columns>
                        <asp:BoundField DataField="CourseId" HeaderText="ID" ItemStyle-Width="50px" />
                        <asp:BoundField DataField="CourseName" HeaderText="Course Name" />
                        <asp:BoundField DataField="Duration" HeaderText="Duration" ItemStyle-Width="120px" />
                        <asp:BoundField DataField="Fees" HeaderText="Fees" DataFormatString="{0:C}" ItemStyle-Width="100px" />
                        <asp:BoundField DataField="Description" HeaderText="Description" />
                        <asp:BoundField DataField="CreatedDate" HeaderText="Created On" 
                                        DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Width="120px" />
                        
                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" 
                                    CommandName="EditCourse" 
                                    CommandArgument='<%# Eval("CourseId") %>'
                                    CssClass="btn btn-sm btn-warning me-1"
                                    CausesValidation="false"
                                    ToolTip="Edit Course">
                                    <i class="bi bi-pencil"></i>
                                </asp:LinkButton>
                                
                                <asp:LinkButton ID="btnDelete" runat="server" 
                                    CommandName="DeleteCourse" 
                                    CommandArgument='<%# Eval("CourseId") %>'
                                    CssClass="btn btn-sm btn-danger"
                                    OnClientClick="return confirm('Are you sure you want to delete this course?');"
                                    CausesValidation="false"
                                    ToolTip="Delete Course">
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