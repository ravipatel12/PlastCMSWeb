using Microsoft.Ajax.Utilities;
using MVPClassLibrary.General;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PlastCMSWeb.General;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlastCMSWeb
{
    public partial class Login : System.Web.UI.Page
    {
        string apiUrl = ConfigurationManager.AppSettings["APIURL"];
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.Cookies["UserName"] != null)
                    txtUserName.Value = Request.Cookies["UserName"].Value;

                if (Request.Cookies["Password"] != null)
                {
                    string password = Request.Cookies["Password"].Value;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetPassword",
                        $"document.getElementById('{txtPassword.ClientID}').value = '{password}';", true);
                }
            }
        }


        //protected void btnLogin_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string Username = txtUserName.Value;
        //        string password = (txtPassword.Value);
        //        string encodedValue = Uri.EscapeDataString(password); // encodedValue becomes "my value with a %2B sign"

        //        //string encodedValue = HttpUtility.UrlEncode(parameterValue, Encoding.UTF8);
        //        var client = new RestClient(apiUrl + "GetLoginDetails?UserName=" + Username + "&Password=" + encodedValue + "&factoryID=0");
        //        client.Timeout = -1;
        //        var request = new RestRequest(Method.GET);
        //        IRestResponse response = client.Execute(request);
        //        if (response.StatusCode.ToString().ToLower() == "ok")
        //        {
        //            dynamic array = JsonConvert.DeserializeObject<ApiResponse>(response.Content);
        //            if (Util.String2Int(array.statusID.ToString()) == 200)
        //            {
        //                if (((DataTable)JsonConvert.DeserializeObject(array.data.ToString(), (typeof(DataTable)))).Rows.Count <= 0)
        //                {
        //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('Invalid UserName/Password');</script>", false);
        //                    return;
        //                }
        //                else
        //                {
        //                    dtLogin = (DataTable)JsonConvert.DeserializeObject(array.data.ToString(), (typeof(DataTable)));

        //                    if (Util.String2Bool(dtLogin.Rows[0]["IsActive"].ToString()))
        //                    {
        //                        if (Util.String2Date(dtLogin.Rows[0]["PasswordExpiryDate"].ToString()) < Util.String2Date(DateTime.Now.ToString()))
        //                        {
        //                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('Password has been expired. Please contact to Administrator');</script>", false);
        //                            return;
        //                        }
        //                        else
        //                        {
        //                            string IP = Request.ServerVariables["REMOTE_ADDR"].ToString();

        //                            PlastERPUser.UserId = MVPClassLibrary.General.Util.String2Int(dtLogin.Rows[0]["UserId"].ToString());
        //                            PlastERPUser.UserEmailID = dtLogin.Rows[0]["EmailID"].ToString();
        //                            PlastERPUser.UserName = dtLogin.Rows[0]["UserName"].ToString();
        //                            PlastERPUser.DeptName = dtLogin.Rows[0]["Department"].ToString();
        //                            PlastERPUser.Designation = dtLogin.Rows[0]["Designation"].ToString();
        //                            PlastERPUser.Client = dtLogin.Rows[0]["Client"].ToString();
        //                            PlastERPUser.ClientId = MVPClassLibrary.General.Util.String2Int(dtLogin.Rows[0]["ClientID"].ToString());
        //                            PlastERPUser.ClientActive = MVPClassLibrary.General.Util.String2Bool(dtLogin.Rows[0]["ClientActive"].ToString());
        //                            PlastERPUser.DeptName = dtLogin.Rows[0]["Department"].ToString();
        //                            Response.Redirect("Home.aspx", false);
        //                            Response.Redirect("frmComplainEntry.aspx", false);

        //                            return;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('User is not Active');</script>", false);
        //                        return;
        //                    }
        //                }

        //            }
        //            else
        //            {
        //                if (Util.String2Int(array.statusID.ToString()) == 400)
        //                {
        //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('" + "Error : " + array.status.ToString() + "" + "');</script>", false);
        //                }
        //                else
        //                {
        //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('" + "Error : " + response.StatusCode.ToString() + "" + "');</script>", false);
        //                    return;
        //                }
        //            }
        //        }
        //        else
        //        {

        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('" + "Error : " + response.StatusCode.ToString() + "" + "');</script>", false);
        //            return;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('" + ex.Message + "');</script>", false);
        //        //Response.Write(ex.Message);
        //    }
        //}



        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string Username = txtUserName.Value;
                string password = (txtPassword.Value);
                string encodedValue = Uri.EscapeDataString(password); // encodedValue becomes "my value with a %2B sign"

                //string encodedValue = HttpUtility.UrlEncode(parameterValue, Encoding.UTF8);
                var client = new RestClient(apiUrl + "GetUserCredentials?UserName=" + Username + "&Password=" + encodedValue + "&factoryID=0");
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                IRestResponse response = client.Execute(request);
                if (response.StatusCode.ToString().ToLower() == "ok")
                {
                    dynamic array = JsonConvert.DeserializeObject<ApiResponse>(response.Content);
                    if (Util.String2Int(array.statusID.ToString()) == 200)
                    {
                        if (((DataTable)JsonConvert.DeserializeObject(array.data.ToString(), (typeof(DataTable)))).Rows.Count <= 0)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('Invalid UserName/Password');</script>", false);
                            return;
                        }
                        else
                        {
                            dtLogin = (DataTable)JsonConvert.DeserializeObject(array.data.ToString(), (typeof(DataTable)));

                            if (Util.String2Bool(dtLogin.Rows[0]["IsActive"].ToString()))
                            {
                                if (Util.String2Date(dtLogin.Rows[0]["PasswordExpiryDate"].ToString()) < Util.String2Date(DateTime.Now.ToString()))
                                {
                                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('Password has been expired. Please contact to Administrator');</script>", false);
                                    return;
                                }
                                else
                                {
                                    string IP = Request.ServerVariables["REMOTE_ADDR"].ToString();

                                    PlastERPUser.UserName = dtLogin.Rows[0]["UserName"].ToString();
                                    PlastERPUser.UserId = MVPClassLibrary.General.Util.String2Int(dtLogin.Rows[0]["UserId"].ToString());
                                    PlastERPUser.UserEmailID = dtLogin.Rows[0]["EmailID"].ToString();
                                    PlastERPUser.DeptName = dtLogin.Rows[0]["Department"].ToString();
                                    PlastERPUser.Designation = dtLogin.Rows[0]["Designation"].ToString();
                                    PlastERPUser.Client = dtLogin.Rows[0]["Client"].ToString();
                                    PlastERPUser.ClientId = MVPClassLibrary.General.Util.String2Int(dtLogin.Rows[0]["ClientID"].ToString());
                                    PlastERPUser.ClientActive = MVPClassLibrary.General.Util.String2Bool(dtLogin.Rows[0]["ClientActive"].ToString());
                                    PlastERPUser.DeptName = dtLogin.Rows[0]["Department"].ToString();


                                    // Assign role based on client or department
                                    if (PlastERPUser.ClientId > 0)
                                        PlastERPUser.Role = "Client";
                                    else if (PlastERPUser.DeptName?.ToLower() == "support")
                                        PlastERPUser.Role = "Support";
                                    else if (PlastERPUser.DeptName?.ToLower() == "development" || PlastERPUser.DeptName?.ToLower() == "qa")
                                        PlastERPUser.Role = "DeveloperOrQA";
                                    else if (PlastERPUser.UserName?.ToLower() == "lalit" || PlastERPUser.UserName?.ToLower() == "sajjan")
                                        PlastERPUser.Role = "Admin";
                                    else
                                        PlastERPUser.Role = "Other";



                                    if (chkRemember.Checked)
                                    {
                                        Response.Cookies["UserName"].Value = Username;
                                        Response.Cookies["UserName"].Expires = DateTime.Now.AddDays(15);
                                        Response.Cookies["Password"].Value = password;
                                        Response.Cookies["Password"].Expires = DateTime.Now.AddDays(15);
                                    }
                                    

                                    Response.Redirect("Home.aspx", false);

                                    return;
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('User is not Active');</script>", false);
                                return;
                            }
                        }

                    }
                    else
                    {
                        if (Util.String2Int(array.statusID.ToString()) == 400)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('" + "Error : " + array.status.ToString() + "" + "');</script>", false);
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('" + "Error : " + response.StatusCode.ToString() + "" + "');</script>", false);
                            return;
                        }
                    }
                }
                else
                {

                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('" + "Error : " + response.StatusCode.ToString() + "" + "');</script>", false);
                    return;
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", "<script type='text/javascript'>alert('" + ex.Message + "');</script>", false);
                //Response.Write(ex.Message);
            }
        }



        public static DataTable dtLogin
        {
            get
            {
                if (StateManager.Exist("_dtLogin") == false)
                    StateManager.SaveState("_dtLogin", new DataTable());
                return StateManager.GetState<DataTable>("_dtLogin");
            }
            set
            {
                StateManager.SaveState("_dtLogin", value);
            }
        }


    }
}