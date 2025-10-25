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
    public partial class EditPost : System.Web.UI.Page
    {

        //Check the post for user:
        protected int PostID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!int.TryParse(Request.QueryString["PostID"], out PostID))
            {
                Response.Redirect("Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCategories();
                LoadPost();
            }
        }


        private void LoadCategories()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT CategoryID, CategoryName FROM ChuyenMuc ORDER BY CategoryName";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();
            }
        }

        private void LoadPost()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT Title, Content, CategoryID, UserID FROM BaiViet WHERE PostID = @PostID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PostID", PostID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int authorId = Convert.ToInt32(reader["UserID"]);
                    if (authorId != Convert.ToInt32(Session["UserID"]))
                    {
                        lblMessage.Text = "Bạn không có quyền sửa bài viết này.";
                        btnSave.Visible = false;
                        return;
                    }

                    txtTitle.Text = reader["Title"].ToString();
                    txtContent.Text = reader["Content"].ToString();
                    ddlCategory.SelectedValue = reader["CategoryID"].ToString();
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string content = txtContent.Text.Trim();
            int categoryId = int.Parse(ddlCategory.SelectedValue);
            int userId = Convert.ToInt32(Session["UserID"]);

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(content))
            {
                lblMessage.Text = "Tiêu đề và nội dung không được để trống.";
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"UPDATE BaiViet 
                                 SET Title = @Title, Content = @Content, CategoryID = @CategoryID, UpdatedAt = GETDATE() 
                                 WHERE PostID = @PostID AND UserID = @UserID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Content", content);
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                cmd.Parameters.AddWithValue("@PostID", PostID);
                cmd.Parameters.AddWithValue("@UserID", userId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    Response.Redirect("~/Home/PostDetail.aspx?PostID=" + PostID);
                }
                else
                {
                    lblMessage.Text = "Cập nhật thất bại. Hãy thử lại.";
                }
            }
        }
    }
}