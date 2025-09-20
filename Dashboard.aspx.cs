using System;

namespace MyWebApp
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Email"] != null)
            {
                lblDashboardUser.Text = Session["Email"].ToString();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
}
