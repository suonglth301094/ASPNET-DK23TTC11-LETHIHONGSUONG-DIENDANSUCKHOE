using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DienDanSucKhoe.Home
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();       // Xóa toàn bộ session
            Session.Abandon();     // Hủy session hiện tại
            Response.Redirect("~/Home/Login.aspx");  // Chuyển về trang đăng nhập
        }
    }
}
