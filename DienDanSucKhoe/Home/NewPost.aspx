<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="NewPost.aspx.cs" Inherits="DienDanSucKhoe.Home.NewPost" %>
<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>
<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Đăng bài viết mới</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
     <uc:Header ID="Header1" runat="server" />
    <form id="form1" runat="server" class="container mt-5">
        <h3 class="text-primary">Đăng bài viết mới</h3>

        <div class="mb-3">
            <label>Tiêu đề</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" Placeholder="Nhập tiêu đề bài viết"></asp:TextBox>
        </div>

        <div class="mb-3">
            <label>Chuyên mục</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select"></asp:DropDownList>
        </div>

        <div class="mb-3">
            <label>Nội dung</label>
            <asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" Rows="8" CssClass="form-control" Placeholder="Nhập nội dung bài viết"></asp:TextBox>
        </div>

        <div class="mb-3">
            <asp:Button ID="btnSubmit" runat="server" Text="Đăng bài" CssClass="btn btn-success" OnClick="btnSubmit_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="ms-3 text-danger"></asp:Label>
        </div>
   <div class="modal fade" id="successModal" tabindex="-1" aria-labelledby="successModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered">
    <div class="modal-content text-center p-4">
      <div class="mb-3">
        <!-- SVG checkmark -->
        <svg width="60" height="60" fill="green" viewBox="0 0 16 16">
          <path d="M16 8A8 8 0 1 1 0 8a8 8 0 0 1 16 0zM6.97 11.03a.75.75 0 0 0 1.06 0l4.242-4.242a.75.75 0 1 0-1.06-1.06L7.5 9.44 5.788 7.727a.75.75 0 0 0-1.06 1.06l2.242 2.243z"/>
        </svg>
      </div>
      <h5 class="modal-title mb-2 text-success" id="successModalLabel">Đăng bài thành công!</h5>
      <p class="text-muted">Bài viết của bạn đã được ghi nhận và chờ phê duyệt.</p>
      <button type="button" class="btn btn-success" onclick="window.location.href='Default.aspx'">Về trang chính</button>
    </div>
  </div>
</div>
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
