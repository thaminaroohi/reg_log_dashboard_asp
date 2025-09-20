using mywebapp;
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace MyWebApp
{
    public partial class Login : System.Web.UI.Page
    {
        private string cs = ConfigurationManager.ConnectionStrings["MyDbConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblLoginMsg.Text = "";
            string email = txtEmailLogin.Text.Trim();
            string pass = txtPasswordLogin.Text;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string query = "SELECT PasswordHash FROM Users WHERE Email=@Email";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string storedHash = result.ToString();

                    // ✅ Correct call to PasswordHelper
                    bool isValid = PasswordHelper.VerifyPassword(pass, storedHash);

                    if (isValid)
                    {
                        Session["Email"] = email;
                        Response.Redirect("Dashboard.aspx");
                    }
                    else
                    {
                        lblLoginMsg.Text = "Invalid password!";
                    }
                }
                else
                {
                    lblLoginMsg.Text = "User not found!";
                }
            }
        }
    }
}