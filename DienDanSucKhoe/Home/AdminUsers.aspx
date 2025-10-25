<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminUsers.aspx.cs" Inherits="DienDanSucKhoe.Home.AdminUsers" %>
<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Quản lý người dùng</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <uc:Header ID="Header2" runat="server" />
    <form id="form1" runat="server" class="container mt-5">
        <h3 class="text-primary">👤 Quản lý người dùng</h3>

        <!-- Tìm kiếm người dùng -->
        <div class="row mb-3">
            <div class="col-md-4">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Placeholder="Tìm theo tên hoặc email..." />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnSearch" runat="server" Text="🔍 Tìm" CssClass="btn btn-primary w-100" OnClick="btnSearch_Click" />
            </div>
        </div>

        <!-- Danh sách người dùng -->
        <asp:GridView ID="gvUsers" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False" OnRowCommand="gvUsers_RowCommand">
            <Columns>
                <asp:BoundField DataField="UserID" HeaderText="ID" />
                <asp:BoundField DataField="Username" HeaderText="Tên đăng nhập" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="UserRole" HeaderText="Vai trò" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Ngày tạo" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:Button ID="btnDelete" runat="server" Text="🗑 Xóa" CommandName="DeleteUser" CommandArgument='<%# Eval("UserID") %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('Xóa người dùng này?');" />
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