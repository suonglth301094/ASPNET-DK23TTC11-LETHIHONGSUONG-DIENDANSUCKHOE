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
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string hashedPassword = HashPassword(password);
            string userRole = null;

            string connStr = ConfigurationManager.ConnectionStrings["HealthForumDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT UserID, Role,UserRole,FullName FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash AND Status = 1";
                
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Session["UserID"] = reader["UserID"].ToString();
                    Session["Username"] = username;
                    Session["Role"] = reader["Role"].ToString();
                    Session["UserRole"] = reader["UserRole"].ToString();
                    Session["FullName"] = reader["FullName"].ToString();
                    userRole = Session["UserRole"].ToString();
                    if (userRole == "Admin")
                    {
                        Response.Redirect("~/Home/AdminDashboard.aspx");
                    }
                    else
                    { 
                    Response.Redirect("Default.aspx");
                }
                }
                else
                {
                    lblMessage.Text = "Sai tên đăng nhập hoặc mật khẩu!";
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}