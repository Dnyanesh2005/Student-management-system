<%@ Page Title="My Attendance" Language="C#" MasterPageFile="~/Site.Master" 
         AutoEventWireup="true" CodeBehind="MyAttendance.aspx.cs" Inherits="StudentManagementSystem.MyAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">📊 My Attendance History</h2>

    <!-- Statistics Summary -->
    <div class="row mb-4">
        <div class="col-md-3 mb-3">
            <div class="card bg-success text-white h-100">
                <div class="card-body text-center">
                    <i class="bi bi-check-circle" style="font-size: 30px;"></i>
                    <h2 class="mt-2"><asp:Label ID="lblTotalPresent" runat="server" Text="0"></asp:Label></h2>
                    <p class="mb-0">Total Present</p>
                </div>
            </div>
        </div>
        <div class="col-md-3 mb-3">
            <div class="card bg-danger text-white h-100">
                <div class="card-body text-center">
                    <i class="bi bi-x-circle" style="font-size: 30px;"></i>
                    <h2 class="mt-2"><asp:Label ID="lblTotalAbsent" runat="server" Text="0"></asp:Label></h2>
                    <p class="mb-0">Total Absent</p>
                </div>
            </div>
        </div>
        <div class="col-md-3 mb-3">
            <div class="card bg-info text-white h-100">
                <div class="card-body text-center">
                    <i class="bi bi-calendar3" style="font-size: 30px;"></i>
                    <h2 class="mt-2"><asp:Label ID="lblTotalDays" runat="server" Text="0"></asp:Label></h2>
                    <p class="mb-0">Total Days</p>
                </div>
            </div>
        </div>
        <div class="col-md-3 mb-3">
            <div class="card bg-primary text-white h-100">
                <div class="card-body text-center">
                    <i class="bi bi-percent" style="font-size: 30px;"></i>
                    <h2 class="mt-2"><asp:Label ID="lblPercentage" runat="server" Text="0"></asp:Label>%</h2>
                    <p class="mb-0">Attendance %</p>
                </div>
            </div>
        </div>
    </div>

    <!-- Filter Section -->
    <div class="card mb-4">
        <div class="card-header bg-secondary text-white">
            <h5 class="mb-0">Filter Records</h5>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-4">
                    <label class="form-label">From Date</label>
                    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" 
                                 CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label class="form-label">To Date</label>
                    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" 
                                 CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label class="form-label">&nbsp;</label><br />
                    <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" 
                                CssClass="btn btn-primary" OnClick="btnFilter_Click" 
                                CausesValidation="false" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" 
                                CssClass="btn btn-secondary" OnClick="btnReset_Click" 
                                CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <!-- Attendance Records -->
    <div class="card mb-4">
        <div class="card-header bg-primary text-white">
            <h5 class="mb-0">Attendance History</h5>
        </div>
        <div class="card-body">
            <div class="table-responsive">
                <asp:GridView ID="gvAttendance" runat="server" 
                              CssClass="table table-bordered table-striped table-hover" 
                              AutoGenerateColumns="False" 
                              AllowPaging="True" 
                              PageSize="20"
                              OnPageIndexChanging="gvAttendance_PageIndexChanging"
                              EmptyDataText="No attendance records found.">
                    <Columns>
                        <asp:BoundField DataField="AttendanceDate" HeaderText="Date" 
                                        DataFormatString="{0:dd-MMM-yyyy (dddd)}" ItemStyle-Width="200px" />
                        
                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="120px">
                            <ItemTemplate>
                                <span class='badge p-2 <%# Eval("Status").ToString() == "Present" ? "bg-success" : "bg-danger" %>'>
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                        <asp:BoundField DataField="CreatedDate" HeaderText="Marked On" 
                                        DataFormatString="{0:dd-MMM-yyyy HH:mm}" ItemStyle-Width="150px" />
                    </Columns>
                    <HeaderStyle CssClass="table-dark" />
                    <PagerStyle CssClass="pagination justify-content-center" HorizontalAlign="Center" />
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Monthly Summary -->
    <div class="row">
        <div class="col-md-12">
            <div class="card">
                <div class="card-header bg-info text-white">
                    <h5 class="mb-0">Monthly Summary</h5>
                </div>
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvMonthlySummary" runat="server" 
                                      CssClass="table table-bordered table-striped" 
                                      AutoGenerateColumns="False"
                                      EmptyDataText="No monthly data available.">
                            <Columns>
                                <asp:BoundField DataField="Month" HeaderText="Month" ItemStyle-Width="150px" />
                                <asp:BoundField DataField="TotalPresent" HeaderText="Present" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="TotalAbsent" HeaderText="Absent" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="Total" HeaderText="Total Days" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="Percentage" HeaderText="Attendance %" 
                                                DataFormatString="{0:F1}%" ItemStyle-Width="120px" />
                            </Columns>
                            <HeaderStyle CssClass="table-dark" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>