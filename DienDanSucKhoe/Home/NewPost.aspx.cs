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
    public partial class NewPost : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check login successfully: login fail will be return DangKy, login success will return Home and NewPost:
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadCategories();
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

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string content = txtContent.Text.Trim();
            int categoryId = int.Parse(ddlCategory.SelectedValue);
            int userId = Convert.ToInt32(Session["UserID"]);

            if (title == "" || content == "")
            {
                lblMessage.Text = "Vui lòng nhập đầy đủ tiêu đề và nội dung.";
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO BaiViet (Title, Content, UserID, CategoryID, CreatedAt)
                                 VALUES (@Title, @Content, @UserID, @CategoryID, GETDATE())";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Content", content);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "showSuccessModal", @"
    $(document).ready(function() {
        $('#successModal').modal('show');
    });
", true);
                    //Response.Redirect("~/Home/Default.aspx");
                }
                catch
                {
                    lblMessage.Text = "Đã có lỗi khi lưu bài viết.";
                }
            }
        }
    }
}