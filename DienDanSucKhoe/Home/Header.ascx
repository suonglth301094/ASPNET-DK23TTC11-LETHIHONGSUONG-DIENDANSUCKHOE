<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Header.ascx.cs" Inherits="DienDanSucKhoe.Home.Header" %>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

<div class="bg-light border-bottom py-2 px-4 d-flex justify-content-between align-items-center">
    <div>
        <h5 class="mb-0">🩺 Diễn đàn sức khỏe</h5>
    </div>

    <div class="d-flex align-items-center">
        <span class="me-3 text-dark">👤 <asp:Label ID="lblUserFullName" runat="server" /></span>
        <span class="me-4 text-muted"><%= DateTime.Now.ToString("dd/MM/yyyy") %></span>

        <div class="dropdown">
            <button class="btn btn-outline-primary dropdown-toggle" type="button" data-bs-toggle="dropdown">
                ☰ Cài Đặt
            </button>
            <ul class="dropdown-menu dropdown-menu-end">
                <li><a class="dropdown-item" href="Profile.aspx">👤 Thông tin cá nhân</a></li>
                <li><a class="dropdown-item" href="ChangePassword.aspx">🔐 Đổi mật khẩu</a></li>
                <li><hr class="dropdown-divider" /></li>
                <li><a class="dropdown-item text-danger" href="Logout.aspx">🚪 Đăng xuất</a></li>
            </ul>
        </div>
    </div>
</div>