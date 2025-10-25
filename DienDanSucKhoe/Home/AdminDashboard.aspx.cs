using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DienDanSucKhoe.Home
{
    public partial class AdminDashboard : System.Web.UI.Page
    {

        string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserRole"].ToString() != "Admin")
            {
                Response.Redirect("~/Home/Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadStatistics();
            }
        }

        private void LoadStatistics()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM BaiViet", conn);
                lblTotalPosts.Text = cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM BaiViet WHERE IsApproved = 0", conn);
                lblPendingPosts.Text = cmd2.ExecuteScalar().ToString();

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
                lblTotalUsers.Text = cmd3.ExecuteScalar().ToString();

                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Users  where UserRole = 'Admin'", conn);
                lblAdminCount.Text = cmd4.ExecuteScalar().ToString();
            }
        }
    }
}