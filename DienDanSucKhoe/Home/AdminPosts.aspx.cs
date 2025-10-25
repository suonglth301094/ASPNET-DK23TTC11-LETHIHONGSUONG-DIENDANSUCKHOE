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
    public partial class AdminPosts : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin()) Response.Redirect("Default.aspx");

            if (!IsPostBack)
            {
                LoadCategories();
                LoadPosts();
            }
        }
        private bool IsAdmin()
        {
            return Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin";
        }

        private void LoadCategories()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM ChuyenMuc";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                ddlCategory.DataSource = cmd.ExecuteReader();
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();
            }
        }

        private void LoadPosts()
        {
            string keyword = txtSearch.Text.Trim();
            string categoryID = ddlCategory.SelectedValue;

            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT P.PostID, P.Title, U.Username, C.CategoryName, P.CreatedAt 
                                 FROM BaiViet P
                                 JOIN Users U ON P.UserID = U.UserID
                                 JOIN ChuyenMuc C ON P.CategoryID = C.CategoryID
                                 WHERE (@Keyword = '' OR P.Title LIKE '%' + @Keyword + '%' OR U.Username LIKE '%' + @Keyword + '%')
                                 AND (@CatID = '' OR C.CategoryID = @CatID)
                                 ORDER BY P.CreatedAt DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Keyword", keyword);
                cmd.Parameters.AddWithValue("@CatID", categoryID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvPosts.DataSource = dt;
                gvPosts.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadPosts();
        }

        protected void gvPosts_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeletePost")
            {
                int postId = Convert.ToInt32(e.CommandArgument);
                string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Xóa bình luận trước
                    SqlCommand deleteComments = new SqlCommand("DELETE FROM Comments WHERE PostID = @PostID", conn);
                    deleteComments.Parameters.AddWithValue("@PostID", postId);
                    deleteComments.ExecuteNonQuery();

                    // Xóa bài viết
                    SqlCommand deletePost = new SqlCommand("DELETE FROM Baiviet WHERE PostID = @PostID", conn);
                    deletePost.Parameters.AddWithValue("@PostID", postId);
                    deletePost.ExecuteNonQuery();
                }

                LoadPosts(); // refresh lại danh sách
            }
        }
    }
}