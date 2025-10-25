<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminPosts.aspx.cs" Inherits="DienDanSucKhoe.Home.AdminPosts" %>
<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>


<!DOCTYPE html>
<html>
<head runat="server">
    <title>Quản lý bài viết</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <uc:Header ID="Header2" runat="server" />
    <form id="form1" runat="server" class="container mt-5">

        <h3 class="text-primary">👮 Quản lý bài viết</h3>

        <!-- Bộ lọc tìm kiếm -->
        <div class="row mb-3">
            <div class="col-md-4">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Placeholder="Tìm theo tiêu đề hoặc người viết..." />
            </div>
            <div class="col-md-3">
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" AppendDataBoundItems="true">
                    <asp:ListItem Text="-- Tất cả chuyên mục --" Value="" />
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnFilter" runat="server" Text="🔍 Lọc" CssClass="btn btn-primary w-100" OnClick="btnFilter_Click" />
            </div>
        </div>

        <!-- Danh sách bài viết -->
        <asp:GridView ID="gvPosts" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False" OnRowCommand="gvPosts_RowCommand">
            <Columns>
                <asp:BoundField DataField="PostID" HeaderText="ID" />
                <asp:BoundField DataField="Title" HeaderText="Tiêu đề" />
                <asp:BoundField DataField="Username" HeaderText="Tác giả" />
                <asp:BoundField DataField="CategoryName" HeaderText="Chuyên mục" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Ngày đăng" DataFormatString="{0:dd/MM/yyyy}" />

                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:Button ID="btnDelete" runat="server" Text="🗑 Xóa" CommandName="DeletePost" CommandArgument='<%# Eval("PostID") %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('Xác nhận xóa bài viết này?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <a href="AdminDashboard.aspx" class="btn btn-primary d-inline-flex align-items-center gap-2 shadow-sm"
   style="background: linear-gradient(90deg, #28a745, #218838); border: none;">
  <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="white" class="bi bi-arrow-left" viewBox="0 0 16 16">
    <path fill-rule="evenodd" d="M15 8a.5.5 0 0 1-.5.5H3.707l4.147 4.146a.5.5 0 0 1-.708.708l-5-5a.5.5 0 0 1 0-.708l5-5a.5.5 0 1 1 .708.708L3.707 7.5H14.5A.5.5 0 0 1 15 8z"/>
  </svg>
  Quay về trang chủ
</a>
    </form>
</body>
</html>
