<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="DienDanSucKhoe.Home.Register" %>

<!-- SuongLe: Add page to register the account from database -->
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Đăng ký</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-5">
        <h3 class="text-primary">Tạo tài khoản</h3>
        <div class="mb-3">
            <asp:TextBox ID="txtUsername" CssClass="form-control" runat="server" Placeholder="Tên đăng nhập"></asp:TextBox>
        </div>
        <div class="mb-3">
            <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server" Placeholder="Email"></asp:TextBox>
        </div>
        <div class="mb-3">
            <asp:TextBox ID="txtFullName" CssClass="form-control" runat="server" Placeholder="Họ tên đầy đủ"></asp:TextBox>
        </div>
        <div class="mb-3">
            <asp:TextBox ID="txtPassword" TextMode="Password" CssClass="form-control" runat="server" Placeholder="Mật khẩu"></asp:TextBox>
        </div>
        <div class="mb-3">
            <asp:Button ID="btnRegister" CssClass="btn btn-success" runat="server" Text="Đăng ký" OnClick="btnRegister_Click" />
        </div>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
    </form>
</body>
</html>
