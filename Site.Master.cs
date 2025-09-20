using System;

namespace MyWebApp
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Email"] != null)
            {
                lblUser.Text = Session["Email"].ToString();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        // 🔥 Add this missing logout method
        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();   // clear all sessions
            Session.Abandon(); // abandon session
            Response.Redirect("Login.aspx"); // go back to login
        }
    }
}
