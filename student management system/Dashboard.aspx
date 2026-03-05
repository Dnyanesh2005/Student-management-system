<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
         CodeBehind="Dashboard.aspx.cs" Inherits="StudentManagementSystem.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <h2 class="mb-4">📊 Admin Dashboard</h2>
    <p class="text-muted">Welcome to the Student Management System</p>

    <!-- Statistics Cards -->
    <div class="row">
        <!-- Total Students -->
        <div class="col-md-3 mb-4">
            <div class="card text-white bg-primary h-100">
                <div class="card-body">
                    <h6 class="card-title">Total Students</h6>
                    <h2><asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label></h2>
                    <a href="StudentManagement.aspx" class="text-white small">View Details →</a>
                </div>
            </div>
        </div>

        <!-- Total Courses -->
        <div class="col-md-3 mb-4">
            <div class="card text-white bg-success h-100">
                <div class="card-body">
                    <h6 class="card-title">Total Courses</h6>
                    <h2><asp:Label ID="lblTotalCourses" runat="server" Text="0"></asp:Label></h2>
                    <a href="CourseManagement.aspx" class="text-white small">View Details →</a>
                </div>
            </div>
        </div>

        <!-- Total Teachers -->
        <div class="col-md-3 mb-4">
            <div class="card text-white bg-warning h-100">
                <div class="card-body">
                    <h6 class="card-title">Total Teachers</h6>
                    <h2><asp:Label ID="lblTotalTeachers" runat="server" Text="0"></asp:Label></h2>
                    <a href="TeacherManagement.aspx" class="text-white small">View Details →</a>
                </div>
            </div>
        </div>

        <!-- Total Attendance -->
        <div class="col-md-3 mb-4">
            <div class="card text-white bg-info h-100">
                <div class="card-body">
                    <h6 class="card-title">Attendance Records</h6>
                    <h2><asp:Label ID="lblTotalAttendance" runat="server" Text="0"></asp:Label></h2>
                    <a href="Attendance.aspx" class="text-white small">View Details →</a>
                </div>
            </div>
        </div>
    </div>

    <!-- Quick Actions -->
    <div class="row mt-3">
        <div class="col-md-12">
            <div class="card">
                <div class="card-header bg-dark text-white">
                    <h5 class="mb-0">Quick Actions</h5>
                </div>
                <div class="card-body">
                    <a href="StudentManagement.aspx" class="btn btn-primary me-2">
                        <i class="bi bi-plus-circle"></i> Add Student
                    </a>
                    <a href="CourseManagement.aspx" class="btn btn-success me-2">
                        <i class="bi bi-plus-circle"></i> Add Course
                    </a>
                    <a href="TeacherManagement.aspx" class="btn btn-warning me-2">
                        <i class="bi bi-plus-circle"></i> Add Teacher
                    </a>
                    <a href="Attendance.aspx" class="btn btn-info">
                        <i class="bi bi-calendar-check"></i> Mark Attendance
                    </a>
                </div>
            </div>
        </div>
    </div>

    <!-- Recent Students -->
    <div class="row mt-4">
        <div class="col-md-12">
            <div class="card">
                <div class="card-header bg-primary text-white">
                    <h5 class="mb-0">Recent Students</h5>
                </div>
                <div class="card-body">
                    <asp:GridView ID="gvRecentStudents" runat="server" 
                                  CssClass="table table-striped table-hover" 
                                  AutoGenerateColumns="False" 
                                  EmptyDataText="No students found.">
                        <Columns>
                            <asp:BoundField DataField="Name" HeaderText="Student Name" />
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:BoundField DataField="CourseName" HeaderText="Course" />
                            <asp:BoundField DataField="EnrollmentDate" HeaderText="Enrolled On" 
                                            DataFormatString="{0:dd-MMM-yyyy}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

</asp:Content>