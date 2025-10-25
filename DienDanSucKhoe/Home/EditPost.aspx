<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="EditPost.aspx.cs" Inherits="DienDanSucKhoe.Home.EditPost" %>
<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Chỉnh sửa bài viết</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <uc:Header ID="Header1" runat="server" />
    <form id="form1" runat="server" class="container mt-5">
        <h3 class="text-primary">Chỉnh sửa bài viết</h3>

        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger"></asp:Label>

        <div class="mb-3">
            <label>Tiêu đề</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label>Chuyên mục</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
        </div>

        <div class="mb-3">
            <label>Nội dung</label>
            <asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" Rows="8" CssClass="form-control" />
        </div>

        <asp:Button ID="btnSave" runat="server" Text="Lưu thay đổi" CssClass="btn btn-primary" OnClick="btnSave_Click" />
        <a href="Default.aspx" class="btn btn-primary d-inline-flex align-items-center gap-2 shadow-sm"
   style="background: linear-gradient(90deg, #28a745, #218838); border: none;">
  <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="white" class="bi bi-arrow-left" viewBox="0 0 16 16">
    <path fill-rule="evenodd" d="M15 8a.5.5 0 0 1-.5.5H3.707l4.147 4.146a.5.5 0 0 1-.708.708l-5-5a.5.5 0 0 1 0-.708l5-5a.5.5 0 1 1 .708.708L3.707 7.5H14.5A.5.5 0 0 1 15 8z"/>
  </svg>
  Quay về trang chủ
</a>
    </form>
</body>
</html>
