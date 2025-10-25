<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="DienDanSucKhoe.Home.Default" %>

<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Trang chủ - Diễn đàn sức khỏe</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background-color: #f0f2f5;
        }

        .post-card {
            border-radius: 12px;
            background-color: #fff;
            padding: 20px;
            margin-bottom: 20px;
            box-shadow: 0 2px 6px rgba(0,0,0,0.05);
        }

        .user-avatar {
            width: 40px;
            height: 40px;
            border-radius: 50%;
            object-fit: cover;
            margin-right: 10px;
        }

        .username {
            font-weight: 600;
        }

        .post-meta {
            font-size: 0.875rem;
            color: #888;
        }

        .post-title {
            font-size: 1.2rem;
            font-weight: 500;
        }

        .post-content {
            color: #555;
        }
    </style>
</head>
<body>
    <uc:Header ID="Header2" runat="server" />

    <form id="form1" runat="server">
        <div class="container mt-4" style="max-width: 700px;">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <h3 class="text-primary m-0">📝 Bài viết mới nhất</h3>
                <asp:HyperLink ID="lnkNewPost" runat="server" NavigateUrl="NewPost.aspx" CssClass="btn btn-success" Visible="false">
                    + Đăng bài mới
                </asp:HyperLink>
            </div>

            <asp:Repeater ID="rptPosts" runat="server">
                <ItemTemplate>
                    <div class="card mb-3 shadow-sm">
                        <div class="card-body">
                            <div class="d-flex align-items-center mb-2">
                               <img src='<%# ResolveUrl(string.IsNullOrEmpty(Eval("Avatar").ToString()) ? "~/images/default-avatar.png" : "~/" + Eval("Avatar")) %>'
     class="user-avatar rounded-circle me-2" style="width: 40px; height: 40px;" alt="Avatar" />
                                <strong><%# Eval("Username") %></strong>
                            </div>
                            <h5 class="card-title">
                                <a href='PostDetail.aspx?PostID=<%# Eval("PostID") %>' class="text-dark text-decoration-none">
                                    <%# Eval("Title") %>
                                </a>
                            </h5>
                            <p class="card-text text-muted"><%# Eval("ShortContent") %></p>
                            <p class="card-text">
                                <small class="text-muted">Chuyên mục: <%# Eval("CategoryName") %> | Ngày đăng: <%# Eval("CreatedAt", "{0:dd/MM/yyyy HH:mm}") %></small>
                            </p>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Label ID="lblEmpty" runat="server" CssClass="text-muted text-center d-block" Visible="false" Text="Chưa có bài viết nào."></asp:Label>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
