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
    public partial class PostDetail : System.Web.UI.Page
    {
        protected int PostID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["PostID"], out PostID))
            {
                Response.Redirect("Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadPost();
                LoadComments();
                LoadLikes();
                pnlCommentForm.Visible = Session["UserID"] != null;
            }
        }

        private void LoadPost()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT P.Title, P.Content, P.CreatedAt, P.UserID, U.Username, C.CategoryName 
                                 FROM BaiViet P
                                 JOIN Users U ON P.UserID = U.UserID
                                 JOIN ChuyenMuc C ON P.CategoryID = C.CategoryID
                                 WHERE P.PostID = @PostID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PostID", PostID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int authorId = Convert.ToInt32(reader["UserID"]);
                    lblTitle.Text = reader["Title"].ToString();
                    lblAuthor.Text = reader["Username"].ToString();
                    lblCategory.Text = reader["CategoryName"].ToString();
                    lblDate.Text = Convert.ToDateTime(reader["CreatedAt"]).ToString("dd/MM/yyyy HH:mm");
                    litContent.Text = reader["Content"].ToString();

                    // Hiển thị nút chỉnh sửa nếu là tác giả
                    if (Session["UserID"] != null && Convert.ToInt32(Session["UserID"]) == authorId)
                    {
                        lnkEdit.Visible = true;
                        lnkEdit.NavigateUrl = "EditPost.aspx?PostID=" + PostID;
                        btnDelete.Visible = true;

                    }
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        private void LoadComments()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT C.Content, C.CreatedAt, U.Username, U.Avatar
                 FROM Comments C
                 JOIN Users U ON C.UserID = U.UserID
                 WHERE C.PostID = @PostID
                 ORDER BY C.CreatedAt ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PostID", PostID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    rptComments.DataSource = dt;
                    rptComments.DataBind();
                    lblNoComments.Visible = false;
                }
                else
                {
                    lblNoComments.Visible = true;
                }
            }
        }

        protected void btnComment_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            string content = txtComment.Text.Trim();
            if (string.IsNullOrEmpty(content))
            {
                lblCommentMessage.Text = "Bạn chưa nhập nội dung bình luận.";
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO Comments (PostID, UserID, Content, CreatedAt) 
                                 VALUES (@PostID, @UserID, @Content, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PostID", PostID);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@Content", content);

                conn.Open();
                cmd.ExecuteNonQuery();

                txtComment.Text = "";
                lblCommentMessage.Text = "";
                LoadComments();
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Home/Login.aspx");
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Xóa bình luận trước
                SqlCommand deleteComments = new SqlCommand("DELETE FROM Comments WHERE PostID = @PostID", conn);
                deleteComments.Parameters.AddWithValue("@PostID", PostID);
                deleteComments.ExecuteNonQuery();

                // Sau đó xóa bài viết
                SqlCommand deletePost = new SqlCommand("DELETE FROM BaiViet WHERE PostID = @PostID AND UserID = @UserID", conn);
                deletePost.Parameters.AddWithValue("@PostID", PostID);
                deletePost.Parameters.AddWithValue("@UserID", Convert.ToInt32(Session["UserID"]));
                int rowsAffected = deletePost.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    Response.Redirect("~/Home/Default.aspx");
                }
                else
                {
                    // Có thể không phải chủ bài hoặc lỗi DB
                    Response.Write("<script>alert('Không thể xóa bài viết. Bạn không phải tác giả hoặc xảy ra lỗi.');</script>");
                }
            }
        }

        private void LoadLikes()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Đếm số lượng like
                SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Likes WHERE PostID = @PostID", conn);
                countCmd.Parameters.AddWithValue("@PostID", PostID);
                int likeCount = (int)countCmd.ExecuteScalar();
                lblLikeCount.Text = $"{likeCount} lượt thích";

                // Kiểm tra user đã like chưa
                if (Session["UserID"] != null)
                {
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Likes WHERE PostID = @PostID AND UserID = @UserID", conn);
                    checkCmd.Parameters.AddWithValue("@PostID", PostID);
                    checkCmd.Parameters.AddWithValue("@UserID", Convert.ToInt32(Session["UserID"]));
                    int alreadyLiked = (int)checkCmd.ExecuteScalar();

                    btnLike.Visible = true;
                    btnLike.Text = alreadyLiked > 0 ? "💔 Bỏ thích" : "❤️ Thích";
                }
                else
                {
                    btnLike.Visible = false;
                }
            }
        }

        protected void btnLike_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Home/Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);
            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Kiểm tra đã like chưa
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Likes WHERE PostID = @PostID AND UserID = @UserID", conn);
                checkCmd.Parameters.AddWithValue("@PostID", PostID);
                checkCmd.Parameters.AddWithValue("@UserID", userId);
                int liked = (int)checkCmd.ExecuteScalar();

                if (liked > 0)
                {
                    // Đã like => Bỏ thích
                    SqlCommand deleteCmd = new SqlCommand("DELETE FROM Likes WHERE PostID = @PostID AND UserID = @UserID", conn);
                    deleteCmd.Parameters.AddWithValue("@PostID", PostID);
                    deleteCmd.Parameters.AddWithValue("@UserID", userId);
                    deleteCmd.ExecuteNonQuery();
                }
                else
                {
                    // Chưa like => Thêm like
                    SqlCommand insertCmd = new SqlCommand("INSERT INTO Likes (PostID, UserID, CreatedAt) VALUES (@PostID, @UserID, GETDATE())", conn);
                    insertCmd.Parameters.AddWithValue("@PostID", PostID);
                    insertCmd.Parameters.AddWithValue("@UserID", userId);
                    insertCmd.ExecuteNonQuery();
                }
            }

            // Cập nhật lại giao diện like
            LoadLikes();
        }
    }
}