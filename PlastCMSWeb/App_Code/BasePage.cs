using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MVPClassLib.General;
using System.Configuration;
using MVPClassLib.Views;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using PlastCMSWeb.General;


/// <summary>
/// Summary description for BasePage
/// </summary>
public class BasePage : System.Web.UI.Page
{


    public static string ApiUrl = ConfigurationManager.AppSettings["APIURL"];
    

   
    public string LoginRedirect
    {
        get
        {
            if (StateManager.Exist("LoginRedirect") == false)
            {
                Session["LoginRedirect"] = "";
            }
            return Session["LoginRedirect"].ToString();
        }
        set
        {
            Session["LoginRedirect"] = value;
        }
    }
    public Boolean RequireLogin
    {
        get
        {
            if (ViewState["bolRequireLogin"] == null)
            {
                ViewState["bolRequireLogin"] = true;
            }
            return (Boolean)ViewState["bolRequireLogin"];
        }
        set
        {
            ViewState["bolRequireLogin"] = value;
        }
    }


    void Page_Preinit()
    {
        //this.Theme = "1024";
    }
    void Page_InitComplete()
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        CheckRequired(RequireLogin, PlastERPUser.UserId, "RedirectTo", ConfigurationManager.AppSettings["DefaultLoginPage"]);
       
    }


    protected void CheckRequired(Boolean bolCheckWhat, int intValue, string strKey, string strDefault)
    {
        if (bolCheckWhat == true)
        {
            if (intValue <= 0)
            {
                LoginRedirect = Request.RawUrl;
                string strRedirectTo = strDefault;
                try
                {
                    strRedirectTo = ConfigurationManager.AppSettings.Get(strKey).ToString();
                }
                catch
                {
                }
                Response.Redirect(strRedirectTo);
            }
        }
    }

    public void DisplayMessageBox(string strMessage)
    {
        strMessage = strMessage.Replace("'", "\'");
        ScriptManager sc = ScriptManager.GetCurrent(this);
        if (sc == null)
        {
            ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "alert('" + strMessage + "');", true);
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('" + strMessage + "');", true);
        }
    }

    public void SetFocusToConrol(Control objCtrl)
    {
        ScriptManager sc = ScriptManager.GetCurrent(this);
        if (sc == null)
        {
            objCtrl.Focus();
        }
        else
        {
            sc.SetFocus(objCtrl);
        }
    }

    public void CallJavaScriptFunction(string strFunction)
    {
        ScriptManager sc = ScriptManager.GetCurrent(this);
        if (sc == null)
        {
            ClientScript.RegisterClientScriptBlock(this.GetType(), "CallFunction", strFunction, true);
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallFunction", strFunction, true);
        }
    }



    public BasePage()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public ListItem GiveSelectItem()
    {
        return new ListItem(" --- Select --- ", "0");
    }

    
    public string DecodeFrom64(string encodedData)
    {
        var encoding = Encoding.GetEncoding(encodedData);
        string strRetu = "";
        for (int b = Byte.MinValue; b <= Byte.MaxValue; b++)
        {
            var data = new[] { (byte)b };
            string text = encoding.GetString(data);
            var roundTripped = encoding.GetBytes(text);
            strRetu = roundTripped.ToString();
        }
        return strRetu;
    }
  

    public string WebSitePath(string strPageName)
    {
        string baseUrl = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + "/" + strPageName;
        return baseUrl;
    }
  
    public string BrowserName()
    {
        return Request.Browser.Browser;
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

    public void DownLoadfile(string strPath, string strFile)
    {
        string fname = Server.MapPath(strPath) + "/";
        string filePath = fname + strFile;

        Response.ContentType = "image/cdr";
        Response.AddHeader("Content-Disposition",
                string.Format("attachment; filename = {0}",
                System.IO.Path.GetFileName(filePath)));
        Response.AddHeader("Content-Length", filePath.Length.ToString("F0"));
        Response.TransmitFile(filePath);
        Response.End();
    }
    public static string SmartGetXMLWithCData(DataSet Ds, bool DatimeTimeWithAPPM = false)
    {
        string createXml = string.Empty;

        createXml += "<NEWDATASET>";
        foreach (DataTable dt in Ds.Tables)
        {
            //writer.WriteStartElement(dt.TableName.ToUpper()); //root tag
            int j = 0;
            foreach (DataRow row in dt.Select("", "", DataViewRowState.CurrentRows))
            {
                j = j + 1;
                //if (dt.Rows.Count > 1 && j != 1 )
                //writer.WriteStartElement(dt.TableName.ToUpper()); //root tag for a row
                createXml += "<" + dt.TableName.ToUpper() + ">";
                //writer.WriteStartElement(dt.TableName.ToUpper() + row[0].ToString()); //root tag for a row
                int colcount = dt.Columns.Count;
                for (int i = 0; i < colcount; i++)
                {
                    string colName = dt.Columns[i].ColumnName.ToUpper();
                    //writer.WriteStartElement(colName); //child tag for column
                    createXml += "<" + colName + ">";
                    if (dt.Columns[i].DataType == System.Type.GetType("System.DateTime"))
                    {
                        try
                        {
                            if (DatimeTimeWithAPPM)
                                //writer.WriteString(((DateTime)row[i]).ToString("dd-MMM-yyyy hh:mm:ss tt")); //data to the child tag
                                createXml += "<![CDATA[" + ((DateTime)row[i]).ToString("dd-MMM-yyyy hh:mm:ss tt") + "]]>";
                            else
                                //writer.WriteString(((DateTime)row[i]).ToString("dd-MMM-yyyy hh:mm:ss")); //data to the child tag
                                createXml += "<![CDATA[" + ((DateTime)row[i]).ToString("dd-MMM-yyyy hh:mm:ss") + "]]>";
                        }
                        catch
                        {
                            //writer.WriteString(row[i].ToString()); //data to the child tag
                            createXml += "<![CDATA[" + row[i].ToString() + "]]>";
                        }
                    }
                    else
                    {
                        //writer.WriteString("<![CDATA[" + row[i].ToString() + "]]>"); //data to the child tag
                        createXml += "<![CDATA[" + row[i].ToString() + "]]>";
                    }
                    //writer.WriteEndElement(); //Ending Child tag
                    createXml += "</" + colName + ">";
                }
                //if (dt.Rows.Count > 1 && j != 1 )
                //writer.WriteEndElement(); //Ending elemet
                createXml += "</" + dt.TableName.ToUpper() + ">";
            }
            //writer.WriteEndElement(); //ending elemet
        }
        //writer.WriteEndElement();
        createXml += "</NEWDATASET>";
        //writer.WriteEndDocument(); //ending Document
        //writer.Close();
        //sw.Close();
        //return sw.ToString();
        return createXml;
    }



}