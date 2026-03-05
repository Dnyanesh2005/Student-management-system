<%@ Page Title="Student Dashboard" Language="C#" MasterPageFile="~/Site.Master" 
         AutoEventWireup="true" CodeBehind="StudentDashboard.aspx.cs" Inherits="StudentManagementSystem.StudentDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <!-- Welcome Section -->
    <div class="alert alert-primary">
        <h4 class="mb-0">👋 Welcome, <asp:Label ID="lblStudentName" runat="server" Text="Student"></asp:Label>!</h4>
        <p class="mb-0 mt-2">Here's your academic overview</p>
    </div>

    <!-- Statistics Cards -->
    <div class="row mb-4">
        <!-- Total Present -->
        <div class="col-md-3 mb-3">
            <div class="card text-white bg-success h-100">
                <div class="card-body text-center">
                    <i class="bi bi-check-circle mb-2" style="font-size: 30px;"></i>
                    <h6 class="card-title">Total Present</h6>
                    <h2 class="mb-2"><asp:Label ID="lblTotalPresent" runat="server" Text="0"></asp:Label></h2>
                    <small>Days attended</small>
                </div>
            </div>
        </div>

        <!-- Total Absent -->
        <div class="col-md-3 mb-3">
            <div class="card text-white bg-danger h-100">
                <div class="card-body text-center">
                    <i class="bi bi-x-circle mb-2" style="font-size: 30px;"></i>
                    <h6 class="card-title">Total Absent</h6>
                    <h2 class="mb-2"><asp:Label ID="lblTotalAbsent" runat="server" Text="0"></asp:Label></h2>
                    <small>Days missed</small>
                </div>
            </div>
        </div>

        <!-- Attendance Percentage -->
        <div class="col-md-3 mb-3">
            <div class="card text-white bg-primary h-100">
                <div class="card-body text-center">
                    <i class="bi bi-percent mb-2" style="font-size: 30px;"></i>
                    <h6 class="card-title">Attendance %</h6>
                    <h2 class="mb-2"><asp:Label ID="lblAttendancePercent" runat="server" Text="0"></asp:Label>%</h2>
                    <small>Overall percentage</small>
                </div>
            </div>
        </div>

        <!-- Enrolled Course -->
        <div class="col-md-3 mb-3">
            <div class="card text-white bg-warning h-100">
                <div class="card-body text-center">
                    <i class="bi bi-book mb-2" style="font-size: 30px;"></i>
                    <h6 class="card-title">Enrolled Course</h6>
                    <h5 class="mb-2"><asp:Label ID="lblCourseName" runat="server" Text="N/A"></asp:Label></h5>
                    <small>Current program</small>
                </div>
            </div>
        </div>
    </div>

    <div class="row mb-4">
        <!-- Student Profile -->
        <div class="col-md-6 mb-3">
            <div class="card h-100">
                <div class="card-header bg-primary text-white">
                    <h5 class="mb-0"><i class="bi bi-person-circle"></i> My Profile</h5>
                </div>
                <div class="card-body">
                    <table class="table table-borderless mb-3">
                        <tr>
                            <th width="40%">Student ID:</th>
                            <td><asp:Label ID="lblStudentId" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Name:</th>
                            <td><asp:Label ID="lblName" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Email:</th>
                            <td><asp:Label ID="lblEmail" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Phone:</th>
                            <td><asp:Label ID="lblPhone" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Course:</th>
                            <td><asp:Label ID="lblCourse" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Enrollment Date:</th>
                            <td><asp:Label ID="lblEnrollmentDate" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                    </table>
                    <a href="Profile.aspx" class="btn btn-primary btn-sm">
                        <i class="bi bi-pencil"></i> Edit Profile
                    </a>
                </div>
            </div>
        </div>

        <!-- Course Details -->
        <div class="col-md-6 mb-3">
            <div class="card h-100">
                <div class="card-header bg-success text-white">
                    <h5 class="mb-0"><i class="bi bi-book"></i> Course Details</h5>
                </div>
                <div class="card-body">
                    <table class="table table-borderless">
                        <tr>
                            <th width="40%">Course Name:</th>
                            <td><asp:Label ID="lblCourseNameDetail" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Duration:</th>
                            <td><asp:Label ID="lblDuration" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Fees:</th>
                            <td><asp:Label ID="lblFees" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                        <tr>
                            <th>Description:</th>
                            <td><asp:Label ID="lblDescription" runat="server" Text="N/A"></asp:Label></td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </div>

    <!-- Recent Attendance -->
    <div class="card">
        <div class="card-header bg-info text-white">
            <h5 class="mb-0"><i class="bi bi-calendar-check"></i> Recent Attendance (Last 10 Records)</h5>
        </div>
        <div class="card-body">
            <div class="table-responsive">
                <asp:GridView ID="gvRecentAttendance" runat="server" 
                              CssClass="table table-bordered table-striped table-hover" 
                              AutoGenerateColumns="False" 
                              EmptyDataText="No attendance records found.">
                    <Columns>
                        <asp:BoundField DataField="AttendanceDate" HeaderText="Date" 
                                        DataFormatString="{0:dd-MMM-yyyy (dddd)}" ItemStyle-Width="180px" />
                        
                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="120px">
                            <ItemTemplate>
                                <span class='badge p-2 <%# Eval("Status").ToString() == "Present" ? "bg-success" : "bg-danger" %>'>
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                    </Columns>
                    <HeaderStyle CssClass="table-dark" />
                </asp:GridView>
            </div>

            <div class="text-center mt-3">
                <a href="MyAttendance.aspx" class="btn btn-primary">
                    <i class="bi bi-calendar3"></i> View Full Attendance History
                </a>
            </div>
        </div>
    </div>

</asp:Content>