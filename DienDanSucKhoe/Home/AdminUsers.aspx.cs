using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DienDanSucKhoe.Home
{
    public partial class AdminUsers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin()) Response.Redirect("Default.aspx");
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private bool IsAdmin()
        {
            return Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin";
        }

        private void LoadUsers()
        {
            string keyword = txtSearch.Text.Trim();
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT * FROM Users
                                 WHERE (@Keyword = '' OR Username LIKE '%' + @Keyword + '%' OR Email LIKE '%' + @Keyword + '%')
                                 ORDER BY CreatedAt DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Keyword", keyword);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        protected void gvUsers_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteUser")
            {
                int userId = Convert.ToInt32(e.CommandArgument);
                string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Xóa bình luận của user
                    SqlCommand deleteComments = new SqlCommand("DELETE FROM Comments WHERE UserID = @UserID", conn);
                    deleteComments.Parameters.AddWithValue("@UserID", userId);
                    deleteComments.ExecuteNonQuery();

                    // Xóa bài viết của user (cùng lúc cũng xóa bình luận của các post đó nếu FK ON DELETE CASCADE)
                    SqlCommand deletePosts = new SqlCommand("DELETE FROM Baiviet WHERE UserID = @UserID", conn);
                    deletePosts.Parameters.AddWithValue("@UserID", userId);
                    deletePosts.ExecuteNonQuery();

                    // Xóa user
                    SqlCommand deleteUser = new SqlCommand("DELETE FROM Users WHERE UserID = @UserID", conn);
                    deleteUser.Parameters.AddWithValue("@UserID", userId);
                    deleteUser.ExecuteNonQuery();
                }

                LoadUsers();
            }
        }
    }
}