using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace DienDanSucKhoe.Home
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                lnkNewPost.Visible = true;
            }

            if (!IsPostBack)
            {
                LoadPosts();
            }
        }

        private void LoadPosts()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
    SELECT p.PostID, p.Title, 
           LEFT(p.Content, 150) + '...' AS ShortContent,
           c.CategoryName, u.Username, u.Avatar, p.CreatedAt
    FROM BaiViet p
    JOIN Users u ON p.UserID = u.UserID
    JOIN ChuyenMuc c ON p.CategoryID = c.CategoryID
    WHERE p.IsApproved = 1
    ORDER BY p.CreatedAt DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    rptPosts.DataSource = dt;
                    rptPosts.DataBind();
                }
                else
                {
                    lblEmpty.Visible = true;
                }
            }
        }

        public string GetAvatar(object avatar)
        {
            if (avatar == DBNull.Value || avatar == null || string.IsNullOrEmpty(avatar.ToString()))
                return "images/default-avatar.png";
            else
                return avatar.ToString();
        }
    }
}