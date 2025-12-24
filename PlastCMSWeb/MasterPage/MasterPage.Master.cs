using MVPClassLib.General;
using PlastCMSWeb.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlastCMSWeb.MasterPage
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMenu();
            }
            if (PlastERPUser.UserId <= 0)
            {
                Session.Abandon();
                Response.Redirect("~/Login.aspx", false);
            }

            // lblUserName.InnerHtml="sdfsdf";
            Logout.ServerClick += new EventHandler(LogoutSession);
        }
        protected void LogoutSession(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Login.aspx", false);
        }
        public void BindMenu()
        {
            if (PlastERPUser.MenuDataTablePlastERP.Rows.Count > 0)
            {
                string str = string.Empty;
                dvMenu.InnerHtml = string.Empty;
                foreach (DataRow dr in PlastERPUser.MenuDataTablePlastERP.Rows)
                {
                    str += "<li class=\"nav-item\">";
                    str += "<a class=\"nav-link\" href=\"javascript:;\" id=\"MenuId_" + dr["MenuID"] + "\" title=" + dr["MENUNAME"].ToString() + ">" + dr["MENUNAME"].ToString() + "</a>";
                    str += "</li>";
                }
                dvMenu.InnerHtml = str;
            }
        }
        protected void btnMenu_Click(object sender, EventArgs e)
        {
            int ID = Util.String2Int(hddMenuId.Value);
            if (PlastERPUser.MenuDataTablePlastERP.Select("MenuId=" + ID).Length > 0)
            {
                PlastERPUser.MenuId = ID;
                string formname = PlastERPUser.MenuDataTablePlastERP.Select("MenuId=" + ID)[0]["URI"].ToString();
                Response.Redirect(formname, false);
            }

        }
    }
}