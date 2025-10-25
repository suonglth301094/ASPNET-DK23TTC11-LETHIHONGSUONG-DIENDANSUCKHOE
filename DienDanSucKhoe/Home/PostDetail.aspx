<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PostDetail.aspx.cs" Inherits="DienDanSucKhoe.Home.PostDetail" %>

<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Chi tiết bài viết</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <uc:Header ID="Header1" runat="server" />
    <form id="form1" runat="server" class="container mt-5">
        <!-- Phần bài viết -->
        <asp:Panel ID="pnlPost" runat="server" CssClass="mb-4">
            <h3 class="text-primary">
                <asp:Label ID="lblTitle" runat="server" />
            </h3>
            <p class="text-muted">
                <asp:Label ID="lblCategory" runat="server" />
                | 
                Tác giả:
                <asp:Label ID="lblAuthor" runat="server" />
                | 
                Ngày đăng:
                <asp:Label ID="lblDate" runat="server" />
            </p>
            <!-- Nút Like -->
            <div class="mb-3">
                <asp:Button ID="btnLike" runat="server" CssClass="btn btn-outline-primary me-2"
                    OnClick="btnLike_Click" />
                <asp:Label ID="lblLikeCount" runat="server" CssClass="text-muted" />
            </div>
            <!-- Nút chỉnh sửa/xóa nếu là tác giả -->
            <div class="mb-3">
                <asp:HyperLink ID="lnkEdit" runat="server" CssClass="btn btn-sm btn-outline-secondary me-2" Visible="false">
                    ✏️ Chỉnh sửa bài viết
                </asp:HyperLink>
                <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-sm btn-outline-danger" Text="🗑️ Xóa bài viết" OnClick="btnDelete_Click" Visible="false" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa bài viết này không?');" />
            </div>
            <div class="border p-3 rounded bg-light">
                <asp:Literal ID="litContent" runat="server" />
            </div>
        </asp:Panel>

        <!-- Phần bình luận -->
        <h5>Bình luận</h5>

        <asp:Repeater ID="rptComments" runat="server">
            <ItemTemplate>
                <div class="mb-3 border-bottom pb-2 d-flex">


                    <img src='<%# ResolveUrl(string.IsNullOrEmpty(Eval("Avatar").ToString()) ? "~/images/default-avatar.png" : "~/" + Eval("Avatar")) %>'
                        class="user-avatar rounded-circle me-2" style="width: 40px; height: 40px;" alt="Avatar" />

                    <div>
                        <strong><%# Eval("Username") %></strong> - 
                <small class="text-muted"><%# Eval("CreatedAt", "{0:dd/MM/yyyy HH:mm}") %></small>
                        <p class="mb-1"><%# Eval("Content") %></p>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Label ID="lblNoComments" runat="server" CssClass="text-muted" Visible="false" Text="Chưa có bình luận nào."></asp:Label>

        <!-- Form bình luận -->
        <asp:Panel ID="pnlCommentForm" runat="server" CssClass="mt-4" Visible="false">
            <h6>Thêm bình luận</h6>
            <asp:TextBox ID="txtComment" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" Placeholder="Nhập nội dung bình luận..."></asp:TextBox>
            <asp:Button ID="btnComment" runat="server" Text="Gửi bình luận" CssClass="btn btn-primary mt-2" OnClick="btnComment_Click" />
            <asp:Label ID="lblCommentMessage" runat="server" CssClass="ms-3 text-danger"></asp:Label>
        </asp:Panel>

        <br />
        <br />
        <br />
        <div class="mb-3">
            <a href="Default.aspx" class="btn btn-primary d-inline-flex align-items-center gap-2 shadow-sm"
                style="background: linear-gradient(90deg, #28a745, #218838); border: none;">
                <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="white" class="bi bi-arrow-left" viewBox="0 0 16 16">
                    <path fill-rule="evenodd" d="M15 8a.5.5 0 0 1-.5.5H3.707l4.147 4.146a.5.5 0 0 1-.708.708l-5-5a.5.5 0 0 1 0-.708l5-5a.5.5 0 1 1 .708.708L3.707 7.5H14.5A.5.5 0 0 1 15 8z" />
                </svg>
                Quay về trang chủ
            </a>
        </div>

    </form>

</body>
</html>
