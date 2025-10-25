<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="DienDanSucKhoe.Home.Home" %>
<%@ Register TagPrefix="uc" TagName="Header" Src="~/Home/Header.ascx" %>


<!DOCTYPE html>
<html>
<head runat="server">
    <title>Diễn Đàn Sức Khỏe</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <uc:Header ID="Header1" runat="server" />
        <div class="container mt-4">
            <h2 class="text-primary mb-4">Diễn đàn sức khỏe</h2>

            <asp:Repeater ID="rptPosts" runat="server">
                <ItemTemplate>
                    <div class="card mb-3">
                        <div class="card-body">
                            <h5 class="card-title"><%# Eval("Title") %></h5>
                            <p class="card-text"><%# Eval("Content").ToString().Substring(0, 150) + "..." %></p>
                            <a href='PostDetail.aspx?PostID=<%# Eval("PostID") %>' class="btn btn-sm btn-outline-primary">Xem chi tiết</a>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </form>
</body>
</html>