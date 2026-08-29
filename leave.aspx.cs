using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LeaveApplication
{
    public partial class leave : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                txtEmployeeId.Text = Session["UserID"].ToString();

                if (Session["date"] != null)
                {
                    lbldate.Text = Session["date"].ToString();
                }
                else
                {
                    Response.Redirect("default.aspx");
                    return;
                }
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            Page.Validate();

            if (!Page.IsValid)
            {
                pnlSummary.Visible = false;
                return;
            }

            lblSummaryEmployeeId.Text = txtEmployeeId.Text;
            lblSummaryDate.Text = lbldate.Text;
            lblSummaryLeaveType.Text = ddlLeaveType.SelectedValue;
            lblSummaryReason.Text = string.IsNullOrWhiteSpace(txtreason.Text) ? "Not specified" : txtreason.Text.Trim();
            lblSummaryLoad.Text = txtLoadAdjusted.Text.Trim();

            pnlSummary.Visible = true;
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("login.aspx");
        }
    }
}