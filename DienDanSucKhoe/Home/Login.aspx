<%@ Page Language="C#"   AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DienDanSucKhoe.Home.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Đăng nhập</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .login-box {
            max-width: 400px;
            margin: auto;
            margin-top: 80px;
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 0 15px rgba(0,0,0,0.1);
            background-color: #ffffff;
        }
    </style>
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="login-box">
            <h3 class="text-center text-primary mb-4">🔐 Đăng nhập</h3>

            <div class="mb-3">
                <asp:TextBox ID="txtUsername" CssClass="form-control" runat="server" Placeholder="Tên đăng nhập"></asp:TextBox>
            </div>
            <div class="mb-3">
                <asp:TextBox ID="txtPassword" TextMode="Password" CssClass="form-control" runat="server" Placeholder="Mật khẩu"></asp:TextBox>
            </div>
            <div class="d-grid mb-3">
                <asp:Button ID="btnLogin" CssClass="btn btn-primary" runat="server" Text="Đăng nhập" OnClick="btnLogin_Click" />
            </div>
            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger d-block text-center mb-2"></asp:Label>

            <div class="text-center">
                Chưa có tài khoản? 
                <a href="Register.aspx" class="text-decoration-none">Đăng ký ngay</a>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>