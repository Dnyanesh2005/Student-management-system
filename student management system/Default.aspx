<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Default" %>

<!DOCTYPE html>
<html>
<head>
    <title>Student Management System</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <style>
        body {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .welcome-card {
            background: white;
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
            padding: 50px;
            text-align: center;
        }
        .logo {
            font-size: 80px;
            margin-bottom: 20px;
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="welcome-card">
                    <div class="logo">🎓</div>
                    <h1 class="mb-4">Student Management System</h1>
                    <p class="lead mb-4">Manage students, courses, teachers, and attendance efficiently</p>
                    
                    <div class="d-grid gap-2">
                        <a href="Login.aspx" class="btn btn-primary btn-lg">
                            <i class="bi bi-box-arrow-in-right"></i> Login
                        </a>
                        <a href="Register.aspx" class="btn btn-outline-primary btn-lg">
                            <i class="bi bi-person-plus"></i> Register
                        </a>
                    </div>

                    <hr class="my-4" />

                    <div class="row text-center">
                        <div class="col-md-4">
                            <h3>👨‍🎓</h3>
                            <small>Student Portal</small>
                        </div>
                        <div class="col-md-4">
                            <h3>👨‍🏫</h3>
                            <small>Teacher Management</small>
                        </div>
                        <div class="col-md-4">
                            <h3>📊</h3>
                            <small>Attendance Tracking</small>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</body>
</html>