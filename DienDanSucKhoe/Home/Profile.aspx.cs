using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DienDanSucKhoe.Home
{
    public partial class Profile : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT FullName, Email, Avatar  FROM Users WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtFullName.Text = reader["FullName"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    imgAvatar.ImageUrl = string.IsNullOrEmpty(reader["Avatar"].ToString()) ? "images/default-avatar.png" : reader["Avatar"].ToString();

                }
                conn.Close();
            }
        }


        private bool IsValidImage(FileUpload fileUpload)
        {
            string[] validExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            string ext = System.IO.Path.GetExtension(fileUpload.FileName).ToLower();

            return validExtensions.Contains(ext) && fileUpload.PostedFile.ContentLength < 2 * 1024 * 1024; // < 2MB
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string avatarPath = null;

                // Nếu có upload ảnh
                if (fuAvatar.HasFile)
                {
                    if (IsValidImage(fuAvatar))
                    {
                        string fileName = "user_" + Session["UserID"] + System.IO.Path.GetExtension(fuAvatar.FileName);
                        avatarPath = "~/images/users/" + fileName;
                        string savePath = Server.MapPath(avatarPath);
                        fuAvatar.SaveAs(savePath);

                        // Đổi đường dẫn tương đối
                        avatarPath = "images/users/" + fileName;
                    }
                    else
                    {
                        lblMessage.CssClass = "text-danger ms-3";
                        lblMessage.Text = "❌ Ảnh không hợp lệ! Chỉ hỗ trợ JPG/PNG/GIF < 2MB.";
                        return;
                    }
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Users SET FullName = @FullName, Email = @Email";

                    if (avatarPath != null)
                    {
                        query += ", Avatar = @Avatar";
                    }

                    query += " WHERE UserID = @UserID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);
                    if (avatarPath != null)
                    {
                        cmd.Parameters.AddWithValue("@Avatar", avatarPath);
                    }

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        Session["FullName"] = txtFullName.Text.Trim();
                        lblMessage.CssClass = "text-success ms-3";
                        lblMessage.Text = "✅ Cập nhật thành công!";
                        imgAvatar.ImageUrl = avatarPath ?? imgAvatar.ImageUrl; // Cập nhật lại ảnh hiển thị
                    }
                    else
                    {
                        lblMessage.CssClass = "text-danger ms-3";
                        lblMessage.Text = "❌ Không thể cập nhật!";
                    }
                }
            }
        }
    }
}