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
    public partial class ChangePassword : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }


        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2")); // chuyển sang dạng hex

                return sb.ToString();
            }
        }
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
            {
                lblMessage.CssClass = "text-danger ms-3";
                lblMessage.Text = "❌ Mật khẩu mới và xác nhận không khớp.";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string checkQuery = "SELECT PasswordHash FROM Users WHERE UserID = @UserID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                conn.Open();
                string currentPasswordInDb = checkCmd.ExecuteScalar()?.ToString();
                conn.Close();

                string hashedInputPassword = HashPassword(txtCurrentPassword.Text.Trim());

                if (currentPasswordInDb != hashedInputPassword)
                {
                    lblMessage.CssClass = "text-danger ms-3";
                    lblMessage.Text = "❌ Mật khẩu hiện tại không đúng.";
                    return;
                }

                string hashedNewPassword = HashPassword(txtNewPassword.Text.Trim());

                string updateQuery = "UPDATE Users SET PasswordHash = @NewPassword WHERE UserID = @UserID";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@NewPassword", hashedNewPassword);
                updateCmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                conn.Open();
                int rows = updateCmd.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                {
                    lblMessage.CssClass = "text-success ms-3";
                    lblMessage.Text = "✅ Đổi mật khẩu thành công!";
                    txtCurrentPassword.Text = "";
                    txtNewPassword.Text = "";
                    txtConfirmPassword.Text = "";
                }
                else
                {
                    lblMessage.CssClass = "text-danger ms-3";
                    lblMessage.Text = "❌ Đã có lỗi xảy ra khi cập nhật.";
                }
            }
        }
    }
}