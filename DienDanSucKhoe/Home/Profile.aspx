<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="DienDanSucKhoe.Home.Profile" %>

<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>


<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Thông tin cá nhân</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <uc:Header ID="Header2" runat="server" />
    <form id="form1" runat="server">

        <div class="container mt-4">
            <h4 class="mb-3">👤 Thông tin cá nhân</h4>

            <div class="mb-3">
                <label class="form-label">Họ tên</label>
                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" />
            </div>

            <div class="mb-3">
                <label class="form-label">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
            </div>
            <div class="mb-3">
                <label class="form-label">Ảnh đại diện</label><br />
                <asp:Image ID="imgAvatar" runat="server" Width="100" Height="100" CssClass="rounded-circle mb-2" />
                <asp:FileUpload ID="fuAvatar" runat="server" CssClass="form-control" />
                <small class="text-muted">Hỗ trợ ảnh JPG, PNG, dung lượng < 2MB</small>
            </div>


            <asp:Button ID="btnUpdate" runat="server" Text="Cập nhật" CssClass="btn btn-success" OnClick="btnUpdate_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="text-success ms-3" />

             <a href="Default.aspx" class="btn btn-primary d-inline-flex align-items-center gap-2 shadow-sm"
   style="background: linear-gradient(90deg, #28a745, #218838); border: none;">
  <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="white" class="bi bi-arrow-left" viewBox="0 0 16 16">
    <path fill-rule="evenodd" d="M15 8a.5.5 0 0 1-.5.5H3.707l4.147 4.146a.5.5 0 0 1-.708.708l-5-5a.5.5 0 0 1 0-.708l5-5a.5.5 0 1 1 .708.708L3.707 7.5H14.5A.5.5 0 0 1 15 8z"/>
  </svg>
  Quay về trang chủ
</a>
        </div>
        
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>

