using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LeaveApplication
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                Response.Redirect("default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblMessage.Text = "";

                HttpCookie cookie = Request.Cookies["UserID"];

                if (cookie != null && !string.IsNullOrEmpty(cookie.Value))
                {
                    txtUserId.Text = cookie.Value;
                    chkRememberMe.Checked = true;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string user_id = txtUserId.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (user_id == "Deep" && password == "12345")
            {
                Session["UserID"] = user_id;

                if (chkRememberMe.Checked)
                {
                    HttpCookie cookie = new HttpCookie("UserID");
                    cookie.Value = user_id;
                    cookie.Expires = DateTime.Now.AddDays(30);
                    Response.Cookies.Add(cookie);
                }
                else
                {
                    HttpCookie cookie = new HttpCookie("UserID");
                    cookie.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(cookie);
                }

                Response.Redirect("default.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid User ID or Password.!!";
                Session.Clear();
                Session.Abandon();
            }
        }
    }
}