<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="DienDanSucKhoe.Home.AdminDashboard" %>
<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Trang quản trị</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <uc:Header ID="Header2" runat="server" />
    <form id="form1" runat="server" class="container mt-5">
        <h3 class="text-center text-primary mb-4">👨‍⚕️ Trang quản trị</h3>

        <ul class="nav nav-tabs mb-4">
            <li class="nav-item">
                <a class="nav-link" href="AdminPosts.aspx">📄 Quản lý bài viết</a>
            </li>
            <li class="nav-item">
                <a class="nav-link" href="AdminUsers.aspx">👤 Quản lý người dùng</a>
            </li>
        </ul>

        <div class="row text-center">
            <div class="col-md-3">
                <div class="card text-white bg-primary mb-3 shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">📄 Tổng bài viết</h5>
                        <asp:Label ID="lblTotalPosts" runat="server" CssClass="display-6 fw-bold" />
                    </div>
                </div>
            </div>

            <div class="col-md-3">
                <div class="card text-white bg-warning mb-3 shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">⏳ Chờ duyệt</h5>
                        <asp:Label ID="lblPendingPosts" runat="server" CssClass="display-6 fw-bold" />
                    </div>
                </div>
            </div>

            <div class="col-md-3">
                <div class="card text-white bg-success mb-3 shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">👥 Người dùng</h5>
                        <asp:Label ID="lblTotalUsers" runat="server" CssClass="display-6 fw-bold" />
                    </div>
                </div>
            </div>

            <div class="col-md-3">
                <div class="card text-white bg-dark mb-3 shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">🧑‍⚕️ Admin</h5>
                        <asp:Label ID="lblAdminCount" runat="server" CssClass="display-6 fw-bold" />
                    </div>
                </div>
            </div>
        </div>

    </form>
</body>
</html>