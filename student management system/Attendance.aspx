<%@ Page Title="Attendance Management" Language="C#" MasterPageFile="~/Site.Master" 
         AutoEventWireup="true" CodeBehind="Attendance.aspx.cs" Inherits="StudentManagementSystem.Attendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">📅 Attendance Management</h2>

    <!-- Mark Attendance Section -->
    <div class="card mb-4">
        <div class="card-header bg-info text-white">
            <h5 class="mb-0">Mark Attendance</h5>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-4">
                    <div class="mb-3">
                        <label class="form-label">Select Student *</label>
                        <asp:DropDownList ID="ddlStudent" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvStudent" runat="server" 
                            ControlToValidate="ddlStudent" InitialValue="0"
                            ErrorMessage="Please select a student" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="AttendanceValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-4">
                    <div class="mb-3">
                        <label class="form-label">Date *</label>
                        <asp:TextBox ID="txtDate" runat="server" TextMode="Date" 
                                     CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDate" runat="server" 
                            ControlToValidate="txtDate" ErrorMessage="Date is required" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="AttendanceValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-4">
                    <div class="mb-3">
                        <label class="form-label">Status *</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="">-- Select Status --</asp:ListItem>
                            <asp:ListItem Value="Present">Present</asp:ListItem>
                            <asp:ListItem Value="Absent">Absent</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
                            ControlToValidate="ddlStatus" InitialValue=""
                            ErrorMessage="Please select status" 
                            ForeColor="Red" Display="Dynamic" ValidationGroup="AttendanceValidation"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-12">
                    <div class="mb-3">
                        <label class="form-label">Remarks</label>
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" 
                                     placeholder="Optional remarks"></asp:TextBox>
                    </div>
                </div>
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" Visible="false"></asp:Label>

            <asp:Button ID="btnMarkAttendance" runat="server" Text="Mark Attendance" 
                        CssClass="btn btn-primary" OnClick="btnMarkAttendance_Click" 
                        ValidationGroup="AttendanceValidation" />
            <asp:Button ID="btnReset" runat="server" Text="Reset" 
                        CssClass="btn btn-secondary ms-2" OnClick="btnReset_Click" 
                        CausesValidation="false" />
        </div>
    </div>

    <!-- Bulk Attendance -->
    <div class="card mb-4">
        <div class="card-header bg-success text-white">
            <h5 class="mb-0">Bulk Attendance (Mark All Students)</h5>
        </div>
        <div class="card-body">
            <div class="row align-items-end">
                <div class="col-md-3">
                    <label class="form-label">Select Date</label>
                    <asp:TextBox ID="txtBulkDate" runat="server" TextMode="Date" 
                                 CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="form-label">Filter by Course</label>
                    <asp:DropDownList ID="ddlBulkCourse" runat="server" CssClass="form-select">
                        <asp:ListItem Value="0">-- All Courses --</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label class="form-label">&nbsp;</label>
                    <asp:Button ID="btnLoadStudents" runat="server" Text="Load Students" 
                                CssClass="btn btn-info d-block" OnClick="btnLoadStudents_Click" 
                                CausesValidation="false" />
                </div>
            </div>

            <hr />

            <asp:Panel ID="pnlBulkAttendance" runat="server" Visible="false">
                <div class="table-responsive">
                    <asp:GridView ID="gvBulkAttendance" runat="server" CssClass="table table-bordered table-striped" 
                                  AutoGenerateColumns="False" DataKeyNames="StudentId">
                        <Columns>
                            <asp:BoundField DataField="StudentId" HeaderText="ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="Name" HeaderText="Student Name" />
                            <asp:BoundField DataField="CourseName" HeaderText="Course" />
                            
                            <asp:TemplateField HeaderText="Status" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlBulkStatus" runat="server" CssClass="form-select form-select-sm">
                                        <asp:ListItem Value="Present" Selected="True">Present</asp:ListItem>
                                        <asp:ListItem Value="Absent">Absent</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="table-dark" />
                    </asp:GridView>
                </div>

                <asp:Button ID="btnSaveBulk" runat="server" Text="Save Bulk Attendance" 
                            CssClass="btn btn-success mt-3" OnClick="btnSaveBulk_Click" 
                            CausesValidation="false" />
            </asp:Panel>
        </div>
    </div>

    <!-- View Attendance Records -->
    <div class="card">
        <div class="card-header bg-warning text-dark">
            <h5 class="mb-0">Attendance Records</h5>
        </div>
        <div class="card-body">
            <div class="row mb-3">
                <div class="col-md-4">
                    <label class="form-label">Filter by Student</label>
                    <asp:DropDownList ID="ddlFilterStudent" runat="server" CssClass="form-select"
                                      AutoPostBack="true" OnSelectedIndexChanged="ddlFilterStudent_SelectedIndexChanged">
                        <asp:ListItem Value="0">-- All Students --</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label class="form-label">From Date</label>
                    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" 
                                 CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="form-label">To Date</label>
                    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" 
                                 CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-2">
                    <label class="form-label">&nbsp;</label>
                    <asp:Button ID="btnFilter" runat="server" Text="Filter" 
                                CssClass="btn btn-primary d-block" OnClick="btnFilter_Click" 
                                CausesValidation="false" />
                </div>
            </div>

            <div class="table-responsive">
                <asp:GridView ID="gvAttendance" runat="server" CssClass="table table-bordered table-hover table-striped" 
                              AutoGenerateColumns="False" AllowPaging="True" PageSize="15"
                              DataKeyNames="AttendanceId"
                              OnPageIndexChanging="gvAttendance_PageIndexChanging"
                              OnRowCommand="gvAttendance_RowCommand"
                              EmptyDataText="No attendance records found.">
                    <Columns>
                        <asp:BoundField DataField="AttendanceId" HeaderText="ID" ItemStyle-Width="50px" />
                        <asp:BoundField DataField="StudentName" HeaderText="Student" />
                        <asp:BoundField DataField="CourseName" HeaderText="Course" />
                        <asp:BoundField DataField="AttendanceDate" HeaderText="Date" 
                                        DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Width="120px" />
                        
                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <span class='badge p-2 <%# Eval("Status").ToString() == "Present" ? "bg-success" : "bg-danger" %>'>
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                        
                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="80px">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnDelete" runat="server" 
                                    CommandName="DeleteAttendance" 
                                    CommandArgument='<%# Eval("AttendanceId") %>'
                                    CssClass="btn btn-sm btn-danger"
                                    OnClientClick="return confirm('Are you sure you want to delete this record?');"
                                    CausesValidation="false"
                                    ToolTip="Delete Record">
                                    <i class="bi bi-trash"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="table-dark" />
                    <PagerStyle CssClass="pagination justify-content-center" HorizontalAlign="Center" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>