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
using System.Net;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.IO;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Xml;
using System.IO.Compression;
using System.Net.Mail;
using System.Net;
using System.Net.Mail;


namespace PlastCMSWeb
{
    public partial class frmComplainEntry : System.Web.UI.Page
    {

        private string UserRole => PlastERPUser.Role?.ToLower();
        private bool IsClient => UserRole == "client";
        private bool IsSupport => UserRole == "support";
        private bool IsDeveloperOrQA => UserRole == "developerorqa";
        private bool IsAdmin => UserRole == "admin";


        string apiUrl = ConfigurationManager.AppSettings["APIURL"];
        private DataTable CurrentComplaintData
        {
            get { return ViewState["CurrentComplaintData"] as DataTable; }
            set { ViewState["CurrentComplaintData"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Filled"] = "";
                GetErpSuppportClient(PlastERPUser.UserId);
                LoadModule();
                LoadModuleType();
                GetUserMaster();
                LoadErrorType();

                txtComplainDate.Text = System.DateTime.Now.ToString("dd/MMM/yyyy HH:mm");
                txtUser.Text = PlastERPUser.UserName.ToString();
                txtClient.Text = PlastERPUser.Client.ToString();
                hdnClient.Value = PlastERPUser.ClientId.ToString();
                txtCPerson.Text = PlastERPUser.UserName.ToString();
                txtEmail.Text = PlastERPUser.UserEmailID.ToString();
                hdnCurrentUserID.Value = PlastERPUser.UserId.ToString();
                hdnUserRole.Value = PlastERPUser.Role?.ToLower();

                if (Convert.ToInt32(hdnClient.Value) > 0)
                {
                    hdnClientUser.Value = PlastERPUser.UserId.ToString();
                }

                if (IsClient)
                {

                    EnableClientBrowseFields();
                }
                else
                {
                    EnableFullBrowseFields();
                }


            }
            else
            {

                string eventTarget = Request["__EVENTTARGET"];

                if (eventTarget == "LoadComplaintToForm")
                {
                    string complaintId = hdnSelectedComplaintID.Value;
                    string url = apiUrl + "GetComplaintDetails?ComplaintID=" + complaintId + "&User=" + PlastERPUser.UserId;

                    btnDelete.Enabled = false;

                    DataSet ds = GetDataSetFromApi(url);
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        CurrentComplaintData = ds.Tables[0];

                        GetErpSuppportClient(PlastERPUser.UserId);
                        LoadModule();
                        LoadModuleType();
                        LoadErrorType();
                        GetUserMaster();
                        LoadComplaintToForm(ds.Tables[0].Rows[0]);


                        if (ds.Tables.Count > 1)
                        {
                            Session["Filled"] = "Filled";
                            if (IsClient)
                            {
                                EnableClientBrowseFieldsForEdit();
                            }
                            else
                            {
                                EnableFullBrowseFields();
                                //lblIsClosed.Visible = false;
                                //chkIsClosed.Visible = false;
                            }
                            FillDocumentInfo(ds.Tables[1]);
                            if (chkIsClosed.Checked)
                            {
                                btnEdit.Enabled = false;
                            }
                        }

                    }
                }


            }
        }



        public void EditEnableAllFields()
        {

            txtComplainDate.Enabled = false;
            txtClient.Enabled = false;
            txtUser.Enabled = false;
            ddlModule.Enabled = true;
            ddlErrorType.Enabled = true;
            ddlType.Enabled = true;
            txtForm.Enabled = true;
            txtComplain.Enabled = true;
            txtFileName.Enabled = true;
            fileUpload.Enabled = true;
            btnViewFile.Enabled = true;
            txtCPerson.Enabled = true;
            txtEmail.Enabled = true;
            txtContactNo.Enabled = true;
            txtRootCause.Enabled = true;
            ddlRootCauseBy.Enabled = true;
            txtRootCauseDate.Enabled = true;
            txtCorrectiveaction.Enabled = true;
            ddlCorrectActioniveBy.Enabled = true;
            txtCorrectActioniveDate.Enabled = true;
            txtPreventiveaction.Enabled = true;
            ddlPreventiveActionBy.Enabled = true;
            txtPreventiveActionDate.Enabled = true;
            txtInternalaction.Enabled = true;
            //ddlClosedBy.Enabled = true;
            chkIsClosed.Enabled = true;
            ddlDeveloper1.Enabled = true;
            ddlDeveloper2.Enabled = true;
            ddlSupport1.Enabled = true;
            ddlSupport2.Enabled = true;
            ddlQA.Enabled = true;
            txtDeveloperFromDate.Enabled = true;
            txtDeveloperToDate.Enabled = true;
            txtClientCommitmentDate.Enabled = true;
            txtClientPublishDate.Enabled = true;
            btnCancel.Enabled = true;
            btnViewFile.Enabled = true;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
            btnSearch.Enabled = false;
        }

        public void AddEnableAllFields()
        {

            txtComplainDate.Enabled = false;
            txtClient.Enabled = false;
            txtUser.Enabled = false;
            ddlModule.Enabled = true;
            ddlErrorType.Enabled = true;
            ddlType.Enabled = true;
            txtForm.Enabled = true;
            txtComplain.Enabled = true;
            txtFileName.Enabled = true;
            fileUpload.Enabled = true;
            btnViewFile.Enabled = true;
            txtCPerson.Enabled = true;
            txtEmail.Enabled = true;
            txtContactNo.Enabled = true;

            //txtRootCause.Enabled = false;
            //ddlRootCauseBy.Enabled = false;
            //txtRootCauseDate.Enabled = false;
            //txtCorrectiveaction.Enabled = false;
            //ddlCorrectActioniveBy.Enabled = false;
            //txtCorrectActioniveDate.Enabled = false;
            //txtPreventiveaction.Enabled = false;
            //ddlPreventiveActionBy.Enabled = false;
            //txtPreventiveActionDate.Enabled = false;
            //txtInternalaction.Enabled = false;


            //ddlClosedBy.Enabled = false;
            chkIsClosed.Enabled = false;
            ddlDeveloper1.Enabled = false;
            ddlDeveloper2.Enabled = false;
            ddlSupport1.Enabled = false;
            ddlSupport2.Enabled = false;
            ddlQA.Enabled = false;
            txtDeveloperFromDate.Enabled = false;
            txtDeveloperToDate.Enabled = false;
            txtClientCommitmentDate.Enabled = false;
            txtClientPublishDate.Enabled = false;
            btnCancel.Enabled = true;
            btnViewFile.Enabled = true;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
            btnSearch.Enabled = false;
        }

        public void clearAllFields()
        {

            Session["Filled"] = "";
            txtComplainNo.Text = string.Empty;
            CurrentComplaintData = null;
            ddlModule.SelectedIndex = 0;
            ddlErrorType.SelectedIndex = 0;
            ddlType.SelectedIndex = 0;
            txtForm.Text = string.Empty;
            txtComplain.Text = string.Empty;
            txtFileName.Text = string.Empty;
            txtContactNo.Text = string.Empty;
            txtRootCause.Text = string.Empty;
            ddlRootCauseBy.SelectedIndex = 0;
            txtRootCauseDate.Text = string.Empty;
            txtCorrectiveaction.Text = string.Empty;
            ddlCorrectActioniveBy.SelectedIndex = 0;
            txtCorrectActioniveDate.Text = string.Empty;
            txtPreventiveaction.Text = string.Empty;
            ddlPreventiveActionBy.SelectedIndex = 0;
            txtPreventiveActionDate.Text = string.Empty;
            txtInternalaction.Text = string.Empty;
            //ddlClosedBy.SelectedIndex = 0;
            chkIsClosed.Checked = false;
            ddlDeveloper1.SelectedIndex = 0;
            ddlDeveloper2.SelectedIndex = 0;
            ddlSupport1.SelectedIndex = 0;
            ddlSupport2.SelectedIndex = 0;
            ddlQA.SelectedIndex = 0;
            txtDeveloperFromDate.Text = string.Empty;
            txtDeveloperToDate.Text = string.Empty;
            txtClientCommitmentDate.Text = string.Empty;
            txtClientPublishDate.Text = string.Empty;
            // Optionally reset hidden fields or ViewState
            // ViewState["EditID"] = null;

            txtComplainDate.Text = System.DateTime.Now.ToString("dd/MMM/yyyy HH:mm");
            txtUser.Text = PlastERPUser.UserName.ToString();
            txtClient.Text = PlastERPUser.Client.ToString();
            hdnClient.Value = PlastERPUser.ClientId.ToString();
            txtCPerson.Text = PlastERPUser.UserName.ToString();
            txtEmail.Text = PlastERPUser.UserEmailID.ToString();
            hdnCurrentUserID.Value = PlastERPUser.UserId.ToString();
            hdnUserRole.Value = PlastERPUser.Role?.ToLower();

        }


        public void disableAllFields()
        {
            txtComplainNo.Enabled = false;
            txtComplainDate.Enabled = false;
            txtClient.Enabled = false;
            txtUser.Enabled = false;
            ddlModule.Enabled = false;
            ddlErrorType.Enabled = false;
            ddlType.Enabled = false;
            txtForm.Enabled = false;
            txtComplain.Enabled = false;
            txtFileName.Enabled = false;
            fileUpload.Enabled = false;
            btnViewFile.Enabled = false;
            txtCPerson.Enabled = false;
            txtEmail.Enabled = false;
            txtContactNo.Enabled = false;
            txtRootCause.Enabled = false;
            ddlRootCauseBy.Enabled = false;
            txtRootCauseDate.Enabled = false;
            txtCorrectiveaction.Enabled = false;
            ddlCorrectActioniveBy.Enabled = false;
            txtCorrectActioniveDate.Enabled = false;
            txtPreventiveaction.Enabled = false;
            ddlPreventiveActionBy.Enabled = false;
            txtPreventiveActionDate.Enabled = false;
            txtInternalaction.Enabled = false;
            //ddlClosedBy.Enabled = false;
            chkIsClosed.Enabled = false;
            ddlDeveloper1.Enabled = false;
            ddlDeveloper2.Enabled = false;
            ddlSupport1.Enabled = false;
            ddlSupport2.Enabled = false;
            ddlQA.Enabled = false;
            txtDeveloperFromDate.Enabled = false;
            txtDeveloperToDate.Enabled = false;
            txtClientCommitmentDate.Enabled = false;
            txtClientPublishDate.Enabled = false;
            btnCancel.Enabled = true;
            btnSave.Enabled = false;
            btnViewFile.Enabled = false;
            btnEdit.Enabled = true;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
            btnSearch.Enabled = true;
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            clearAllFields();
            if (IsDeveloperOrQA)
            {
                ShowMessage("Only clients or support team can add new complaints.");
            }
            else
            {
                if (IsClient)
                {
                    EnableClientAddFields();
                }
                else
                {
                    EnableFullAddFields();
                    lblIsClosed.Visible = false;
                    chkIsClosed.Visible = false;
                }

                //AddEnableAllFields();
                //txtComplainNo.Text = ""; // or generate new if needed
                //txtComplainDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                //txtComplainDate.Enabled = false;
                //txtUser.Text = PlastERPUser.UserName;
                //txtUser.Enabled = false;
                //// Clear all other fields...
                //CurrentComplaintData = null;
                //clearAllFields();
                //VisableFalse();
                //txtCPerson.Text = PlastERPUser.UserName.ToString();
                //txtEmail.Text = PlastERPUser.UserEmailID.ToString();
            }
        }
        public void VisableFalse()
        {
            lblRootCause.Visible = false;
            lblRootCauseBy.Visible = false;
            lblRootCauseDate.Visible = false;
            lblCorrectiveaction.Visible = false;
            lblCorrectActioniveBy.Visible = false;
            lblCorrectActioniveDate.Visible = false;
            lblPreventiveaction.Visible = false;
            lblPreventiveActionBy.Visible = false;
            lblPreventiveActionDate.Visible = false;
            lblInternalaction.Visible = false;
            lblInternalaction.Visible = false;
            lblIsClosed.Visible = false;

            txtRootCause.Visible = false;
            ddlRootCauseBy.Visible = false;
            txtRootCauseDate.Visible = false;
            txtCorrectiveaction.Visible = false;
            ddlCorrectActioniveBy.Visible = false;
            txtCorrectActioniveDate.Visible = false;
            txtPreventiveaction.Visible = false;
            ddlPreventiveActionBy.Visible = false;
            txtPreventiveActionDate.Visible = false;
            txtInternalaction.Visible = false;
            txtInternalaction.Visible = false;
            chkIsClosed.Visible = false;

        }


        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (CurrentComplaintData != null && CurrentComplaintData.Rows.Count > 0)
            {
                if (IsClient)
                {
                    EnableClientEditFields();
                }
                else
                {
                    EnableFullAddFields();

                }
            }
            else
            {
                ShowMessage("No record found.");
            }
        }

        public void Cancel()
        {
            disableAllFields();
            clearAllFields();
            VisableTrue();
            btnAdd.Enabled = true;
            if (hdnClient.Value != "0")
            {
                lblRootCause.Visible = false;
                txtRootCause.Visible = false;

                lblRootCauseBy.Visible = false;
                ddlRootCauseBy.Visible = false;

                lblRootCauseDate.Visible = false;
                txtRootCauseDate.Visible = false;

                lblInternalaction.Visible = false;
                txtInternalaction.Visible = false;

            }
            txtCPerson.Text = PlastERPUser.UserName.ToString();
            txtEmail.Text = PlastERPUser.UserEmailID.ToString();
            txtComplainDate.Text = System.DateTime.Now.ToString("dd/MMM/yyyy HH:MM");
            txtUser.Text = PlastERPUser.UserName.ToString();
            txtClient.Text = PlastERPUser.Client.ToString();
            hdnClient.Value = PlastERPUser.ClientId.ToString();

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAllFields();
            if (IsClient)
                EnableClientBrowseFields();
            else
                EnableFullBrowseFields();

            txtComplainDate.Text = System.DateTime.Now.ToString("dd/MMM/yyyy HH:mm");
            txtUser.Text = PlastERPUser.UserName.ToString();
            txtClient.Text = PlastERPUser.Client.ToString();
            hdnClient.Value = PlastERPUser.ClientId.ToString();
            txtCPerson.Text = PlastERPUser.UserName.ToString();
            txtEmail.Text = PlastERPUser.UserEmailID.ToString();
            hdnCurrentUserID.Value = PlastERPUser.UserId.ToString();
        }

        public void VisableTrue()
        {
            lblRootCause.Visible = true;
            lblRootCauseBy.Visible = true;
            lblRootCauseDate.Visible = true;
            lblCorrectiveaction.Visible = true;
            lblCorrectActioniveBy.Visible = true;
            lblCorrectActioniveDate.Visible = true;
            lblPreventiveaction.Visible = true;
            lblPreventiveActionBy.Visible = true;
            lblPreventiveActionDate.Visible = true;
            lblInternalaction.Visible = true;
            lblIsClosed.Visible = true;

            txtRootCause.Visible = true;
            ddlRootCauseBy.Visible = true;
            txtRootCauseDate.Visible = true;
            txtCorrectiveaction.Visible = true;
            ddlCorrectActioniveBy.Visible = true;
            txtCorrectActioniveDate.Visible = true;
            txtPreventiveaction.Visible = true;
            ddlPreventiveActionBy.Visible = true;
            txtPreventiveActionDate.Visible = true;
            txtInternalaction.Visible = true;
            chkIsClosed.Visible = true;
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

        }


        public void EnableClientBrowseFields()
        {
            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnSearch.Visible = true;
            btnSave.Visible = true;
            btnCancel.Visible = true;

            btnAdd.Enabled = true;
            btnEdit.Enabled = true;
            btnSearch.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;

            // Show allowed fields
            lblComplainNo.Visible = true;
            txtComplainNo.Visible = true;

            lblComplainDate.Visible = true;
            txtComplainDate.Visible = true;

            lblClient.Visible = true;
            txtClient.Visible = true;

            lblUser.Visible = true;
            txtUser.Visible = true;

            lblErrorType.Visible = true;
            ddlErrorType.Visible = true;

            lblModule.Visible = true;
            ddlModule.Visible = true;

            lblType.Visible = true;
            ddlType.Visible = true;

            lblForm.Visible = true;
            txtForm.Visible = true;

            lblComplain.Visible = true;
            txtComplain.Visible = true;

            lblFileName.Visible = true;
            fileUpload.Visible = true;
            txtFileName.Visible = true;
            btnViewFile.Visible = true;

            lblCPerson.Visible = true;
            txtCPerson.Visible = true;

            lblEmail.Visible = true;
            txtEmail.Visible = true;

            lblContactNo.Visible = true;
            txtContactNo.Visible = true;



            // Disable allowed fields
            lblComplainNo.Enabled = false;
            txtComplainNo.Enabled = false;

            lblComplainDate.Enabled = false;
            txtComplainDate.Enabled = false;

            lblClient.Enabled = false;
            txtClient.Enabled = false;

            lblUser.Enabled = false;
            txtUser.Enabled = false;

            lblErrorType.Enabled = false;
            ddlErrorType.Enabled = false;

            lblModule.Enabled = false;
            ddlModule.Enabled = false;

            lblType.Enabled = false;
            ddlType.Enabled = false;

            lblForm.Enabled = false;
            txtForm.Enabled = false;

            lblComplain.Enabled = false;
            txtComplain.Enabled = false;

            lblFileName.Enabled = false;
            fileUpload.Enabled = false;
            txtFileName.Enabled = false;
            btnViewFile.Enabled = false;

            lblCPerson.Enabled = false;
            txtCPerson.Enabled = false;

            lblEmail.Enabled = false;
            txtEmail.Enabled = false;

            lblContactNo.Enabled = false;
            txtContactNo.Enabled = false;


            txtCorrectiveaction.Enabled = false;
            txtCorrectiveaction.Visible = false;
            lblCorrectiveaction.Enabled = false;
            lblCorrectiveaction.Visible = false;


            txtCorrectActioniveDate.Enabled = false;
            txtCorrectActioniveDate.Visible = false;
            lblCorrectActioniveDate.Enabled = false;
            lblCorrectActioniveDate.Visible = false;

            ddlCorrectActioniveBy.Enabled = false;
            ddlCorrectActioniveBy.Visible = false;
            lblCorrectActioniveBy.Enabled = false;
            lblCorrectActioniveBy.Visible = false;


            txtPreventiveaction.Enabled = false;
            txtPreventiveaction.Visible = false;
            lblPreventiveaction.Enabled = false;
            lblPreventiveaction.Visible = false;


            txtPreventiveActionDate.Enabled = false;
            txtPreventiveActionDate.Visible = false;
            lblPreventiveActionDate.Enabled = false;
            lblPreventiveActionDate.Visible = false;

            ddlPreventiveActionBy.Enabled = false;
            ddlPreventiveActionBy.Visible = false;
            lblPreventiveActionBy.Enabled = false;
            lblPreventiveActionBy.Visible = false;

            chkIsClosed.Visible = false;
            chkIsClosed.Enabled = false;
            lblIsClosed.Visible = false;
            lblIsClosed.Enabled = false;


        }


        public void EnableClientBrowseFieldsForEdit()
        {
            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnSearch.Visible = true;
            btnSave.Visible = true;
            btnCancel.Visible = true;

            btnAdd.Enabled = true;
            btnEdit.Enabled = true;
            btnSearch.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;

            // Show allowed fields
            lblComplainNo.Visible = true;
            txtComplainNo.Visible = true;

            lblComplainDate.Visible = true;
            txtComplainDate.Visible = true;

            lblClient.Visible = true;
            txtClient.Visible = true;

            lblUser.Visible = true;
            txtUser.Visible = true;

            lblErrorType.Visible = true;
            ddlErrorType.Visible = true;

            lblModule.Visible = true;
            ddlModule.Visible = true;

            lblType.Visible = true;
            ddlType.Visible = true;

            lblForm.Visible = true;
            txtForm.Visible = true;

            lblComplain.Visible = true;
            txtComplain.Visible = true;

            lblFileName.Visible = true;
            fileUpload.Visible = true;
            txtFileName.Visible = true;
            btnViewFile.Visible = true;
            btnViewFile.Enabled = true;


            lblCPerson.Visible = true;
            txtCPerson.Visible = true;

            lblEmail.Visible = true;
            txtEmail.Visible = true;

            lblContactNo.Visible = true;
            txtContactNo.Visible = true;



            // Disable allowed fields
            lblComplainNo.Enabled = false;
            txtComplainNo.Enabled = false;

            lblComplainDate.Enabled = false;
            txtComplainDate.Enabled = false;

            lblClient.Enabled = false;
            txtClient.Enabled = false;

            lblUser.Enabled = false;
            txtUser.Enabled = false;

            lblErrorType.Enabled = false;
            ddlErrorType.Enabled = false;

            lblModule.Enabled = false;
            ddlModule.Enabled = false;

            lblType.Enabled = false;
            ddlType.Enabled = false;

            lblForm.Enabled = false;
            txtForm.Enabled = false;

            lblComplain.Enabled = false;
            txtComplain.Enabled = false;

            lblFileName.Enabled = false;
            fileUpload.Enabled = false;
            txtFileName.Enabled = false;
            btnViewFile.Enabled = false;

            lblCPerson.Enabled = false;
            txtCPerson.Enabled = false;

            lblEmail.Enabled = false;
            txtEmail.Enabled = false;

            lblContactNo.Enabled = false;
            txtContactNo.Enabled = false;


            txtCorrectiveaction.Enabled = false;
            txtCorrectiveaction.Visible = true;
            lblCorrectiveaction.Enabled = false;
            lblCorrectiveaction.Visible = true;


            txtCorrectActioniveDate.Enabled = false;
            txtCorrectActioniveDate.Visible = true;
            lblCorrectActioniveDate.Enabled = false;
            lblCorrectActioniveDate.Visible = true;

            ddlCorrectActioniveBy.Enabled = false;
            ddlCorrectActioniveBy.Visible = true;
            lblCorrectActioniveBy.Enabled = false;
            lblCorrectActioniveBy.Visible = true;


            txtPreventiveaction.Enabled = false;
            txtPreventiveaction.Visible = true;
            lblPreventiveaction.Enabled = false;
            lblPreventiveaction.Visible = true;


            txtPreventiveActionDate.Enabled = false;
            txtPreventiveActionDate.Visible = true;
            lblPreventiveActionDate.Enabled = false;
            lblPreventiveActionDate.Visible = true;

            ddlPreventiveActionBy.Enabled = false;
            ddlPreventiveActionBy.Visible = true;
            lblPreventiveActionBy.Enabled = false;
            lblPreventiveActionBy.Visible = true;

            chkIsClosed.Visible = true;
            chkIsClosed.Enabled = false;
            lblIsClosed.Visible = true;
            lblIsClosed.Enabled = false;


        }

        public void EnableFullBrowseFields()
        {
            //lblClient.Visible = false;
            //chkIsClosed.Visible = false;


            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnSearch.Visible = true;
            btnSave.Visible = true;
            if (Session["Filled"].ToString() == "Filled")
                btnCancel.Visible = true;
            else
                btnCancel.Visible = false;
            btnAdd.Enabled = true;
            btnEdit.Enabled = true;
            btnSearch.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;

            // Show allowed fields
            lblComplainNo.Visible = true;
            lblComplainNo.Enabled = false;
            txtComplainNo.Visible = true;
            txtComplainNo.Enabled = false;

            lblComplainDate.Visible = true;
            txtComplainDate.Visible = true;
            lblComplainDate.Enabled = false;
            txtComplainDate.Enabled = false;

            lblClient.Visible = true;
            txtClient.Visible = true;

            lblClient.Enabled = false;
            txtClient.Enabled = false;

            ddlClient.Visible = false;


            lblUser.Visible = true;
            txtUser.Visible = true;
            lblUser.Enabled = false;
            txtUser.Enabled = false;


            lblErrorType.Visible = true;
            ddlErrorType.Visible = true;
            lblErrorType.Enabled = false;
            ddlErrorType.Enabled = false;

            lblModule.Visible = true;
            ddlModule.Visible = true;
            lblModule.Enabled = false;
            ddlModule.Enabled = false;


            lblType.Visible = true;
            ddlType.Visible = true;
            lblType.Enabled = false;
            ddlType.Enabled = false;

            lblForm.Visible = true;
            txtForm.Visible = true;
            lblForm.Enabled = false;
            txtForm.Enabled = false;


            lblComplain.Visible = true;
            txtComplain.Visible = true;
            lblComplain.Enabled = false;
            txtComplain.Enabled = false;

            lblFileName.Visible = true;
            fileUpload.Visible = true;
            txtFileName.Visible = true;
            btnViewFile.Visible = true;

            lblCPerson.Visible = true;
            txtCPerson.Visible = true;
            lblCPerson.Enabled = false;
            txtCPerson.Enabled = false;

            lblEmail.Visible = true;
            txtEmail.Visible = true;
            lblEmail.Enabled = false;
            txtEmail.Enabled = false;

            lblContactNo.Visible = true;
            txtContactNo.Visible = true;
            lblContactNo.Enabled = false;
            txtContactNo.Enabled = false;

            lblFileName.Enabled = false;
            fileUpload.Enabled = false;
            txtFileName.Enabled = false;
            btnViewFile.Enabled = true;

            txtCorrectiveaction.Enabled = false;
            txtCorrectiveaction.Visible = true;
            lblCorrectiveaction.Enabled = false;
            lblCorrectiveaction.Visible = true;

            txtRootCause.Enabled = false;
            txtRootCause.Visible = true;
            lblRootCause.Enabled = false;
            lblRootCause.Visible = true;

            txtRootCauseDate.Enabled = false;
            txtRootCauseDate.Visible = true;
            lblRootCauseDate.Enabled = false;
            lblRootCauseDate.Visible = true;

            ddlRootCauseBy.Enabled = false;
            ddlRootCauseBy.Visible = true;
            lblRootCauseBy.Enabled = false;
            lblRootCauseBy.Visible = true;

            txtCorrectActioniveDate.Enabled = false;
            txtCorrectActioniveDate.Visible = true;
            lblCorrectActioniveDate.Enabled = false;
            lblCorrectActioniveDate.Visible = true;

            ddlCorrectActioniveBy.Enabled = false;
            ddlCorrectActioniveBy.Visible = true;
            lblCorrectActioniveBy.Enabled = false;
            lblCorrectActioniveBy.Visible = true;


            txtPreventiveaction.Enabled = false;
            txtPreventiveaction.Visible = true;
            lblPreventiveaction.Enabled = false;
            lblPreventiveaction.Visible = true;


            txtPreventiveActionDate.Enabled = false;
            txtPreventiveActionDate.Visible = true;
            lblPreventiveActionDate.Enabled = false;
            lblPreventiveActionDate.Visible = true;

            ddlPreventiveActionBy.Enabled = false;
            ddlPreventiveActionBy.Visible = true;
            lblPreventiveActionBy.Enabled = false;
            lblPreventiveActionBy.Visible = true;

            txtInternalaction.Enabled = false;
            txtInternalaction.Visible = true;
            lblInternalaction.Enabled = false;
            lblInternalaction.Visible = true;

            chkIsClosed.Visible = true;
            chkIsClosed.Enabled = false;
            lblIsClosed.Visible = true;
            lblIsClosed.Enabled = false;

            lblDeveloper1.Visible = true;
            lblDeveloper1.Enabled = false;
            ddlDeveloper1.Visible = true;
            ddlDeveloper1.Enabled = false;

            lblDeveloper2.Visible = true;
            lblDeveloper2.Enabled = false;
            ddlDeveloper2.Visible = true;
            ddlDeveloper2.Enabled = false;


            lblSupport1.Visible = true;
            lblSupport1.Enabled = false;
            ddlSupport1.Visible = true;
            ddlSupport1.Enabled = false;


            lblSupport2.Visible = true;
            lblSupport2.Enabled = false;
            ddlSupport2.Visible = true;
            ddlSupport2.Enabled = false;

            lblQA.Visible = true;
            lblQA.Enabled = false;
            ddlQA.Visible = true;
            ddlQA.Enabled = false;

            txtDeveloperFromDate.Visible = true;
            txtDeveloperFromDate.Enabled = false;
            lblDeveloperFromDate.Visible = true;
            lblDeveloperFromDate.Enabled = false;

            txtDeveloperToDate.Visible = true;
            txtDeveloperToDate.Enabled = false;
            lblDeveloperToDate.Visible = true;
            lblDeveloperToDate.Enabled = false;

            lblClientCommitmentDate.Visible = true;
            lblClientCommitmentDate.Enabled = false;
            txtClientCommitmentDate.Visible = true;
            txtClientCommitmentDate.Enabled = false;

            txtClientPublishDate.Visible = true;
            txtClientPublishDate.Enabled = false;
            lblClientPublishDate.Visible = true;
            lblClientPublishDate.Enabled = false;




        }

        public void EnableFullAddFields()
        {

            //lblIsClosed.Visible = false;
            //chkIsClosed.Visible = false;

            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnSearch.Visible = true;
            btnSave.Visible = true;
            btnCancel.Visible = true;

            btnAdd.Enabled = false;
            btnEdit.Enabled = false;
            btnSearch.Enabled = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;

            // Show allowed fields
            lblComplainNo.Visible = true;
            lblComplainNo.Enabled = false;
            txtComplainNo.Visible = true;
            txtComplainNo.Enabled = false;

            lblComplainDate.Visible = true;
            txtComplainDate.Visible = true;
            lblComplainDate.Enabled = false;
            txtComplainDate.Enabled = false;

            lblClient.Visible = true;
            lblClient.Enabled = false;

            if (IsSupport)
            {
                if (Session["Filled"] == "Filled")
                {
                    ddlClient.Visible = true;
                    ddlClient.Enabled = false;
                }
                else
                {
                    ddlClient.Visible = true;
                    ddlClient.Enabled = true;
                }

                txtClient.Visible = false;
                txtClient.Enabled = false;
            }
            else
            {
                txtClient.Visible = true;
                txtClient.Enabled = false;
                ddlClient.Visible = false;
                ddlClient.Enabled = false;
            }

            lblUser.Visible = true;
            txtUser.Visible = true;
            lblUser.Enabled = false;
            txtUser.Enabled = false;


            lblErrorType.Visible = true;
            ddlErrorType.Visible = true;
            lblErrorType.Enabled = true;
            ddlErrorType.Enabled = true;

            lblModule.Visible = true;
            ddlModule.Visible = true;
            lblModule.Enabled = true;
            ddlModule.Enabled = true;


            lblType.Visible = true;
            ddlType.Visible = true;
            lblType.Enabled = true;
            ddlType.Enabled = true;

            lblForm.Visible = true;
            txtForm.Visible = true;
            lblForm.Enabled = true;
            txtForm.Enabled = true;


            lblComplain.Visible = true;
            txtComplain.Visible = true;
            lblComplain.Enabled = true;
            txtComplain.Enabled = true;

            lblFileName.Visible = true;
            fileUpload.Visible = true;
            txtFileName.Visible = true;
            btnViewFile.Visible = true;
            btnViewFile.Enabled = true;


            lblCPerson.Visible = true;
            txtCPerson.Visible = true;
            lblCPerson.Enabled = true;
            txtCPerson.Enabled = true;

            lblEmail.Visible = true;
            txtEmail.Visible = true;
            lblEmail.Enabled = true;
            txtEmail.Enabled = true;

            lblContactNo.Visible = true;
            txtContactNo.Visible = true;
            lblContactNo.Enabled = true;
            txtContactNo.Enabled = true;

            lblFileName.Enabled = true;
            fileUpload.Enabled = true;
            txtFileName.Enabled = true;
            btnViewFile.Enabled = true;

            txtCorrectiveaction.Enabled = true;
            txtCorrectiveaction.Visible = true;
            lblCorrectiveaction.Enabled = true;
            lblCorrectiveaction.Visible = true;

            txtRootCause.Enabled = true;
            txtRootCause.Visible = true;
            lblRootCause.Enabled = true;
            lblRootCause.Visible = true;

            txtRootCauseDate.Enabled = true;
            txtRootCauseDate.Visible = true;
            lblRootCauseDate.Enabled = true;
            lblRootCauseDate.Visible = true;

            ddlRootCauseBy.Enabled = true;
            ddlRootCauseBy.Visible = true;
            lblRootCauseBy.Enabled = true;
            lblRootCauseBy.Visible = true;

            txtCorrectActioniveDate.Enabled = true;
            txtCorrectActioniveDate.Visible = true;
            lblCorrectActioniveDate.Enabled = true;
            lblCorrectActioniveDate.Visible = true;

            ddlCorrectActioniveBy.Enabled = true;
            ddlCorrectActioniveBy.Visible = true;
            lblCorrectActioniveBy.Enabled = true;
            lblCorrectActioniveBy.Visible = true;


            txtPreventiveaction.Enabled = true;
            txtPreventiveaction.Visible = true;
            lblPreventiveaction.Enabled = true;
            lblPreventiveaction.Visible = true;


            txtPreventiveActionDate.Enabled = true;
            txtPreventiveActionDate.Visible = true;
            lblPreventiveActionDate.Enabled = true;
            lblPreventiveActionDate.Visible = true;

            ddlPreventiveActionBy.Enabled = true;
            ddlPreventiveActionBy.Visible = true;
            lblPreventiveActionBy.Enabled = true;
            lblPreventiveActionBy.Visible = true;

            txtInternalaction.Enabled = true;
            txtInternalaction.Visible = true;
            lblInternalaction.Enabled = true;
            lblInternalaction.Visible = true;

            chkIsClosed.Visible = true;
            chkIsClosed.Enabled = true;
            lblIsClosed.Visible = true;
            lblIsClosed.Enabled = true;

            lblDeveloper1.Visible = true;
            lblDeveloper1.Enabled = true;
            ddlDeveloper1.Visible = true;
            ddlDeveloper1.Enabled = true;

            lblDeveloper2.Visible = true;
            lblDeveloper2.Enabled = true;
            ddlDeveloper2.Visible = true;
            ddlDeveloper2.Enabled = true;


            lblSupport1.Visible = true;
            lblSupport1.Enabled = true;
            ddlSupport1.Visible = true;
            ddlSupport1.Enabled = true;


            lblSupport2.Visible = true;
            lblSupport2.Enabled = true;
            ddlSupport2.Visible = true;
            ddlSupport2.Enabled = true;

            lblQA.Visible = true;
            lblQA.Enabled = true;
            ddlQA.Visible = true;
            ddlQA.Enabled = true;

            txtDeveloperFromDate.Visible = true;
            txtDeveloperFromDate.Enabled = true;
            lblDeveloperFromDate.Visible = true;
            lblDeveloperFromDate.Enabled = true;

            txtDeveloperToDate.Visible = true;
            txtDeveloperToDate.Enabled = true;
            lblDeveloperToDate.Visible = true;
            lblDeveloperToDate.Enabled = true;

            lblClientCommitmentDate.Visible = true;
            lblClientCommitmentDate.Enabled = true;
            txtClientCommitmentDate.Visible = true;
            txtClientCommitmentDate.Enabled = true;

            txtClientPublishDate.Visible = true;
            txtClientPublishDate.Enabled = true;
            lblClientPublishDate.Visible = true;
            lblClientPublishDate.Enabled = true;

        }


        public void EnableClientAddFields()
        {
            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnSearch.Visible = true;
            btnSave.Visible = true;
            btnCancel.Visible = true;

            btnAdd.Enabled = false;
            btnEdit.Enabled = false;
            btnSearch.Enabled = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;

            // Show and enable basic fields
            txtComplainNo.Visible = true;
            txtComplainDate.Visible = true;
            txtClient.Visible = true;
            txtUser.Visible = true;

            ddlErrorType.Visible = true;
            ddlModule.Visible = true;
            ddlType.Visible = true;
            txtForm.Visible = true;
            txtComplain.Visible = true;

            fileUpload.Visible = true;
            txtFileName.Visible = true;
            btnViewFile.Visible = true;

            txtCPerson.Visible = true;
            txtEmail.Visible = true;
            txtContactNo.Visible = true;

            lblCorrectiveaction.Visible = false;
            txtCorrectiveaction.Visible = false;
            lblCorrectActioniveDate.Visible = false;
            txtCorrectActioniveDate.Visible = false;
            lblCorrectActioniveBy.Visible = false;
            ddlCorrectActioniveBy.Visible = false;

            lblPreventiveaction.Visible = false;
            txtPreventiveaction.Visible = false;
            lblPreventiveActionDate.Visible = false;
            txtPreventiveActionDate.Visible = false;
            lblPreventiveActionBy.Visible = false;
            ddlPreventiveActionBy.Visible = false;

            lblIsClosed.Visible = false;
            chkIsClosed.Visible = false;

            // Enable fields
            txtComplainNo.Enabled = false;
            txtComplainDate.Enabled = false;
            txtClient.Enabled = false;
            txtUser.Enabled = false;

            ddlErrorType.Enabled = true;
            ddlModule.Enabled = true;
            ddlType.Enabled = true;
            txtForm.Enabled = true;
            txtComplain.Enabled = true;

            fileUpload.Enabled = true;
            txtFileName.Enabled = true;
            btnViewFile.Enabled = true;

            txtCPerson.Enabled = true;
            txtEmail.Enabled = true;
            txtContactNo.Enabled = true;



        }
        public void EnableClientEditFields()
        {
            // Show allowed fields
            VisableTrue();

            btnCancel.Enabled = true;
            btnCancel.Visible = true;
            btnEdit.Enabled = false;
            btnSave.Enabled = true;

            txtComplainNo.Visible = true;
            txtComplainDate.Visible = true;
            txtClient.Visible = true;
            txtUser.Visible = true;
            ddlErrorType.Visible = true;
            ddlModule.Visible = true;
            ddlType.Visible = true;
            txtForm.Visible = true;
            txtComplain.Visible = true;
            fileUpload.Visible = true;
            txtFileName.Visible = true;
            btnViewFile.Visible = true;
            txtCPerson.Visible = true;
            txtEmail.Visible = true;
            txtContactNo.Visible = true;

            // Also show Corrective, Preventive, Internal Remark, Close
            lblCorrectiveaction.Visible = true;
            txtCorrectiveaction.Visible = true;
            lblCorrectActioniveBy.Visible = true;
            ddlCorrectActioniveBy.Visible = true;
            lblCorrectActioniveDate.Visible = true;
            txtCorrectActioniveDate.Visible = true;

            lblPreventiveaction.Visible = true;
            txtPreventiveaction.Visible = true;
            lblPreventiveActionBy.Visible = true;
            ddlPreventiveActionBy.Visible = true;
            lblPreventiveActionDate.Visible = true;
            txtPreventiveActionDate.Visible = true;

            lblInternalaction.Visible = false;
            txtInternalaction.Visible = false;
            lblIsClosed.Visible = true;
            chkIsClosed.Visible = true;

            // Enable all those fields

            ddlErrorType.Enabled = true;
            ddlModule.Enabled = true;
            ddlType.Enabled = true;
            txtForm.Enabled = true;
            txtComplain.Enabled = true;
            fileUpload.Enabled = true;
            txtFileName.Enabled = true;
            btnViewFile.Enabled = true;
            txtCPerson.Enabled = true;
            txtEmail.Enabled = true;
            txtContactNo.Enabled = true;

            txtCorrectiveaction.Enabled = true;
            ddlCorrectActioniveBy.Enabled = true;
            txtCorrectActioniveDate.Enabled = true;

            txtPreventiveaction.Enabled = true;
            ddlPreventiveActionBy.Enabled = true;
            txtPreventiveActionDate.Enabled = true;

            txtInternalaction.Enabled = true;
            chkIsClosed.Enabled = true;

            // ❌ Disable or hide restricted fields
            txtRootCause.Visible = false;
            ddlRootCauseBy.Visible = false;
            txtRootCauseDate.Visible = false;
            lblRootCause.Visible = false;
            lblRootCauseBy.Visible = false;
            lblRootCauseDate.Visible = false;

            ddlDeveloper1.Visible = false;
            ddlDeveloper2.Visible = false;
            ddlSupport1.Visible = false;
            ddlSupport2.Visible = false;
            ddlQA.Visible = false;
            txtDeveloperFromDate.Visible = false;
            txtDeveloperToDate.Visible = false;
            txtClientCommitmentDate.Visible = false;
            txtClientPublishDate.Visible = false;

            // Disable them too just to be safe
            txtRootCause.Enabled = false;
            ddlRootCauseBy.Enabled = false;
            txtRootCauseDate.Enabled = false;
            ddlDeveloper1.Enabled = false;
            ddlDeveloper2.Enabled = false;
            ddlSupport1.Enabled = false;
            ddlSupport2.Enabled = false;
            ddlQA.Enabled = false;
            txtDeveloperFromDate.Enabled = false;
            txtDeveloperToDate.Enabled = false;
            txtClientCommitmentDate.Enabled = false;
            txtClientPublishDate.Enabled = false;
        }


        private void FillDocumentInfo(DataTable docTable)
        {
            List<string> fileNames = new List<string>();
            List<string> filePaths = new List<string>();

            foreach (DataRow row in docTable.Rows)
            {
                //hdnFileNames
                //hdnFilePaths
                string fileName = row["DocumentFileName"].ToString(); // Should already include complaintNo_date
                string filePath = row["DocumentPath"].ToString();

                if (!string.IsNullOrEmpty(fileName)) fileNames.Add(fileName);
                if (!string.IsNullOrEmpty(filePath)) filePaths.Add(filePath);
            }

            txtFileName.Text = string.Join(", ", fileNames);
            hdnFilePaths.Value = string.Join(",", filePaths);
            hdnFileNames.Value = string.Join(", ", fileNames);

        }

        public static DataTable GetDataTableFromApi(string url)
        {
            var client = new RestSharp.RestClient(url);
            var request = new RestSharp.RestRequest(RestSharp.Method.GET);
            RestSharp.IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                ApiResponse apiResponse = JsonConvert.DeserializeObject<ApiResponse>(response.Content);

                if (apiResponse.statusID == 200 && apiResponse.data != null && !string.IsNullOrWhiteSpace(apiResponse.data.ToString()))
                {
                    return JsonConvert.DeserializeObject<DataTable>(apiResponse.data.ToString());
                }
            }
            return null;
        }


        public static DataSet GetDataSetFromApi(string url)
        {
            try
            {
                var client = new RestSharp.RestClient(url);
                var request = new RestSharp.RestRequest(RestSharp.Method.GET);
                RestSharp.IRestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    ApiResponse apiResponse = JsonConvert.DeserializeObject<ApiResponse>(response.Content);

                    if (apiResponse.statusID == 200 && apiResponse.data != null)
                    {
                        // ✅ Directly serialize 'data' into JSON string, then into DataSet
                        string jsonData = apiResponse.data.ToString();
                        var ds = JsonConvert.DeserializeObject<DataSet>(jsonData);
                        return ds;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void ShowMessage(string message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert", $"<script>alert('{message}');</script>", false);
        }


        //protected void LoadClient()
        //{

        //    string url = apiUrl + "GetClientMaster";
        //    DataTable dtClients = GetDataTableFromApi(url);
        //    if (dtClients == null || dtClients.Rows.Count == 0)
        //    {
        //        ShowMessage("No client data found.");
        //        return;
        //    }
        //    ddlClient.DataSource = dtClients;
        //    ddlClient.DataTextField = "ClientName";
        //    ddlClient.DataValueField = "ClientID";
        //    ddlClient.DataBind();
        //    ddlClient.Items.Insert(0, new ListItem("--Select--", ""));

        //    //ddlSearchClient.DataSource = dtClients;
        //    //ddlSearchClient.DataTextField = "ClientName";
        //    //ddlSearchClient.DataValueField = "ClientID";
        //    //ddlSearchClient.DataBind();
        //    //ddlSearchClient.Items.Insert(0, new ListItem("--Select--", ""));

        //}

        protected void GetErpSuppportClient(int userId)
        {
            string url = apiUrl;
            url += "GetErpSuppportClient?UserId=" + userId;
            DataTable dtClients = GetDataTableFromApi(url);

            if (dtClients == null || dtClients.Rows.Count == 0)
            {
                //ShowMessage("No client data found.");
                return;
            }

            ddlClient.DataSource = dtClients;
            ddlClient.DataTextField = "Client";
            ddlClient.DataValueField = "ClientID";
            ddlClient.DataBind();
            ddlClient.Items.Insert(0, new ListItem("--Select--", ""));
        }



        protected void LoadModule()
        {
            string url = apiUrl + "GetModuleMasterAsync";
            DataTable dtModule = GetDataTableFromApi(url);
            if (dtModule == null || dtModule.Rows.Count == 0)
            {
                ShowMessage("No Module data found.");
                return;
            }
            ddlModule.DataSource = dtModule;
            ddlModule.DataTextField = "Module";
            ddlModule.DataValueField = "ModuleID";
            ddlModule.DataBind();
            ddlModule.Items.Insert(0, new ListItem("--Select--", ""));
        }

        protected void LoadErrorType()
        {
            string url = apiUrl + "GetComplaintypeMaster";
            DataTable dtModule = GetDataTableFromApi(url);
            if (dtModule == null || dtModule.Rows.Count == 0)
            {
                ShowMessage("No ErrorType data found.");
                return;
            }
            ddlErrorType.DataSource = dtModule;
            ddlErrorType.DataTextField = "ErrorType";
            ddlErrorType.DataValueField = "id";
            ddlErrorType.DataBind();
            ddlErrorType.Items.Insert(0, new ListItem("--Select--", ""));
        }

        protected void LoadModuleType()
        {
            string url = apiUrl + "GetModuleTypeMaster";
            DataTable dtModuleType = GetDataTableFromApi(url);
            if (dtModuleType == null || dtModuleType.Rows.Count == 0)
            {
                ShowMessage("No Type data found.");
                return;
            }
            ddlType.DataSource = dtModuleType;
            ddlType.DataTextField = "ModuleType";
            ddlType.DataValueField = "ModuleTypeID";
            ddlType.DataBind();
            ddlType.Items.Insert(0, new ListItem("--Select--", ""));
        }

        //protected void GetUserMaster()
        //{
        //    string url = apiUrl + "GetUserMaster";
        //    DataTable dtUserMaster = GetDataTableFromApi(url);
        //    if (dtUserMaster == null || dtUserMaster.Rows.Count == 0)
        //    {
        //        ShowMessage("No Type data found.");
        //        return;
        //    }
        //    ddlRootCauseBy.DataSource = dtUserMaster;
        //    ddlRootCauseBy.DataTextField = "UserName";
        //    ddlRootCauseBy.DataValueField = "UserID";
        //    ddlRootCauseBy.DataBind();
        //    ddlRootCauseBy.Items.Insert(0, new ListItem("--Select--", ""));


        //    //ddlClosedBy.DataSource = dtUserMaster;
        //    //ddlClosedBy.DataTextField = "UserName";
        //    //ddlClosedBy.DataValueField = "UserID";  
        //    //ddlClosedBy.DataBind();
        //    //ddlClosedBy.Items.Insert(0, new ListItem("--Select--", ""));

        //    ddlCorrectActioniveBy.DataSource = dtUserMaster;
        //    ddlCorrectActioniveBy.DataTextField = "UserName";
        //    ddlCorrectActioniveBy.DataValueField = "UserID";
        //    ddlCorrectActioniveBy.DataBind();
        //    ddlCorrectActioniveBy.Items.Insert(0, new ListItem("--Select--", ""));

        //    ddlPreventiveActionBy.DataSource = dtUserMaster;
        //    ddlPreventiveActionBy.DataTextField = "UserName";
        //    ddlPreventiveActionBy.DataValueField = "UserID";
        //    ddlPreventiveActionBy.DataBind();
        //    ddlPreventiveActionBy.Items.Insert(0, new ListItem("--Select--", ""));

        //    DataView dvDev = new DataView(dtUserMaster);
        //    dvDev.RowFilter = "Department = 'Development'";
        //    ddlDeveloper1.DataSource = dvDev;
        //    ddlDeveloper1.DataTextField = "UserName";
        //    ddlDeveloper1.DataValueField = "UserID";
        //    ddlDeveloper1.DataBind();
        //    ddlDeveloper1.Items.Insert(0, new ListItem("--Select--", ""));
        //    ddlDeveloper2.DataSource = dvDev;
        //    ddlDeveloper2.DataTextField = "UserName";
        //    ddlDeveloper2.DataValueField = "UserID";
        //    ddlDeveloper2.DataBind();
        //    ddlDeveloper2.Items.Insert(0, new ListItem("--Select--", ""));


        //    DataView dvSup = new DataView(dtUserMaster);
        //    dvSup.RowFilter = "Department = 'Support'";
        //    ddlSupport1.DataSource = dvSup;
        //    ddlSupport1.DataTextField = "UserName";
        //    ddlSupport1.DataValueField = "UserID";
        //    ddlSupport1.DataBind();
        //    ddlSupport1.Items.Insert(0, new ListItem("--Select--", ""));
        //    ddlSupport2.DataSource = dvSup;
        //    ddlSupport2.DataTextField = "UserName";
        //    ddlSupport2.DataValueField = "UserID";
        //    ddlSupport2.DataBind();
        //    ddlSupport2.Items.Insert(0, new ListItem("--Select--", ""));

        //    DataView dvQA = new DataView(dtUserMaster);
        //    dvQA.RowFilter = "Department = 'QA'";
        //    ddlQA.DataSource = dvQA;
        //    ddlQA.DataTextField = "UserName";
        //    ddlQA.DataValueField = "UserID";
        //    ddlQA.DataBind();
        //    ddlQA.Items.Insert(0, new ListItem("--Select--", ""));


        //}

        protected void GetUserMaster()
        {
            string url = apiUrl + "GetUserMaster";
            DataTable dtUserMaster = GetDataTableFromApi(url);
            if (dtUserMaster == null || dtUserMaster.Rows.Count == 0)
            {
                ShowMessage("No Type data found.");
                return;
            }

            // ✅ Filter users where ClientID = 0
            DataView dvInternalUsers = new DataView(dtUserMaster);
            dvInternalUsers.RowFilter = "ClientID = 0";

            ddlRootCauseBy.DataSource = dvInternalUsers;
            ddlRootCauseBy.DataTextField = "UserName";
            ddlRootCauseBy.DataValueField = "UserID";
            ddlRootCauseBy.DataBind();
            ddlRootCauseBy.Items.Insert(0, new ListItem("--Select--", ""));

            ddlCorrectActioniveBy.DataSource = dvInternalUsers;
            ddlCorrectActioniveBy.DataTextField = "UserName";
            ddlCorrectActioniveBy.DataValueField = "UserID";
            ddlCorrectActioniveBy.DataBind();
            ddlCorrectActioniveBy.Items.Insert(0, new ListItem("--Select--", ""));

            ddlPreventiveActionBy.DataSource = dvInternalUsers;
            ddlPreventiveActionBy.DataTextField = "UserName";
            ddlPreventiveActionBy.DataValueField = "UserID";
            ddlPreventiveActionBy.DataBind();
            ddlPreventiveActionBy.Items.Insert(0, new ListItem("--Select--", ""));

            // ✅ Development department
            DataView dvDev = new DataView(dtUserMaster);
            dvDev.RowFilter = "Department = 'Development'";
            ddlDeveloper1.DataSource = dvDev;
            ddlDeveloper1.DataTextField = "UserName";
            ddlDeveloper1.DataValueField = "UserID";
            ddlDeveloper1.DataBind();
            ddlDeveloper1.Items.Insert(0, new ListItem("--Select--", ""));

            ddlDeveloper2.DataSource = dvDev;
            ddlDeveloper2.DataTextField = "UserName";
            ddlDeveloper2.DataValueField = "UserID";
            ddlDeveloper2.DataBind();
            ddlDeveloper2.Items.Insert(0, new ListItem("--Select--", ""));

            // ✅ Support department
            DataView dvSup = new DataView(dtUserMaster);
            dvSup.RowFilter = "Department = 'Support'";
            ddlSupport1.DataSource = dvSup;
            ddlSupport1.DataTextField = "UserName";
            ddlSupport1.DataValueField = "UserID";
            ddlSupport1.DataBind();
            ddlSupport1.Items.Insert(0, new ListItem("--Select--", ""));

            ddlSupport2.DataSource = dvSup;
            ddlSupport2.DataTextField = "UserName";
            ddlSupport2.DataValueField = "UserID";
            ddlSupport2.DataBind();
            ddlSupport2.Items.Insert(0, new ListItem("--Select--", ""));

            // ✅ QA department
            DataView dvQA = new DataView(dtUserMaster);
            dvQA.RowFilter = "Department = 'QA'";
            ddlQA.DataSource = dvQA;
            ddlQA.DataTextField = "UserName";
            ddlQA.DataValueField = "UserID";
            ddlQA.DataBind();
            ddlQA.Items.Insert(0, new ListItem("--Select--", ""));
        }


        public class ComplaintDTO
        {
            public int ClientComplaintID { get; set; }
            public int ClientID { get; set; }
            public string Client { get; set; }

            public string ComplainNo { get; set; }
            public string ComplainDate { get; set; }
            public int ModuleTypeID { get; set; }
            public int ModuleID { get; set; }
            public string ModuleType { get; set; }
            public string Module { get; set; }
            public string FormName { get; set; }
            public string ComplainDescription { get; set; }
            public string ContactName { get; set; }
            public string ContactEmail { get; set; }
            public string ContactMobileNo { get; set; }
            public string RootCause { get; set; }
            public string RootCauseDate { get; set; }
            public string CorrectiveAction { get; set; }
            public string CorrectiveActionDate { get; set; }
            public string PreventiveAction { get; set; }
            public string PreventiveActionDate { get; set; }
            public string InternalRemarks { get; set; }
            public bool IsClosed { get; set; }
            public int ClosedBy { get; set; }
            public string ClosedByUserName { get; set; }
            public string ClosedByDatetime { get; set; }
            public int Support1UserID { get; set; }
            public int Support2UserID { get; set; }

            public string Support1UserName { get; set; }
            public string Support2UserName { get; set; }
            public string Developer1UserName { get; set; }
            public string Developer2UserName { get; set; }
            public string QAUserID { get; set; }
            public string DevelopmentFromDate { get; set; }
            public string DevelopmentToDate { get; set; }
            public string QAFromDate { get; set; }
            public string QAToDate { get; set; }
            public string ClientCommitmentDate { get; set; }
            public string ClientPublishDate { get; set; }
            public string Status { get; set; }
            public string RootCauseBy { get; set; }
            public string CorrectiveActionBy { get; set; }
            public string PreventiveActionBy { get; set; }
            public string CreatedBy { get; set; }
            public string Image { get; set; }
            public int Userid { get; set; }
            public string Closed { get; set; }
        }


        public class MailSettings
        {
            public string FromID { get; set; }
            public string Password { get; set; }
            public string MailServer { get; set; }
            public string MailUser { get; set; }
            public int PortNo { get; set; }
            public bool EnableSSL { get; set; }
        }



        public MailSettings GetMailSettings(int mailTypeId)
        {
            // Ideally get this from DB
            return new MailSettings
            {
                FromID = "Plasterpautomailer@plasterp.in",
                Password = "6A2za%2z3",
                //Password = EncriptDecript("6A26a%263", "D"),
                MailServer = "mail.plasterp.in",
                MailUser = "Plasterpautomailer@plasterp.in",
                PortNo = 25,
                EnableSSL = true
            };
        }

        public string EncriptDecript(string Pwd, string ED)
        {
            int intCtr = 0;
            int value = 0;
            string strPassword = "";
            char[] strTmp = Pwd.ToCharArray();
            if (ED == "E")
            {
                for (intCtr = 0; intCtr < strTmp.Length; intCtr++)
                {
                    value = (int)strTmp[intCtr] + Pwd.Length;
                    strPassword = strPassword + Convert.ToChar(value);
                }
            }
            else
            {
                for (intCtr = 0; intCtr < strTmp.Length; intCtr++)
                {
                    value = (int)strTmp[intCtr] - Pwd.Length;
                    strPassword = strPassword + Convert.ToChar(value);
                }
            }
            return strPassword;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {

            try
            {

                // === VALIDATIONS START ===

                if (ddlModule.SelectedIndex == 0)
                {
                    ShowMessage("Please select a Module.");
                    ddlModule.Focus();
                    return;
                }
                if (IsSupport)
                {
                    if (ddlClient.SelectedIndex == 0 || txtClient.Text == "")
                    {
                        ShowMessage("Please select a Client.");
                        ddlModule.Focus();
                        return;
                    }
                }


                if (ddlErrorType.SelectedIndex == 0)
                {
                    ShowMessage("Please select an Error Type.");
                    ddlErrorType.Focus();
                    return;
                }

                if (ddlType.SelectedIndex == 0)
                {
                    ShowMessage("Please select a Type.");
                    ddlType.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtForm.Text))
                {
                    ShowMessage("Please enter a Form name.");
                    txtForm.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtComplain.Text))
                {
                    ShowMessage("Please enter a Complaint description.");
                    txtComplain.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCPerson.Text))
                {
                    ShowMessage("Please enter a Concern Person.");
                    txtCPerson.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    ShowMessage("Please enter an Email.");
                    txtEmail.Focus();
                    return;
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    ShowMessage("Please enter a valid Email.");
                    txtEmail.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtContactNo.Text))
                {
                    ShowMessage("Please enter a Contact No.");
                    txtContactNo.Focus();
                    return;
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(txtContactNo.Text, @"^\d{10}$"))
                {
                    ShowMessage("Please enter a valid 10-digit Contact No.");
                    txtContactNo.Focus();
                    return;
                }

                // === VALIDATIONS END ===


                if (CurrentComplaintData == null || CurrentComplaintData.Rows.Count == 0)
                {
                    CurrentComplaintData = new DataTable();

                    // Primary key
                    CurrentComplaintData.Columns.Add("ClientComplaintID", typeof(long));

                    // Foreign keys and IDs
                    CurrentComplaintData.Columns.Add("ClientID", typeof(long));
                    CurrentComplaintData.Columns.Add("ModuleID", typeof(long));
                    CurrentComplaintData.Columns.Add("ErrorType", typeof(long));

                    CurrentComplaintData.Columns.Add("ModuleTypeID", typeof(long));
                    CurrentComplaintData.Columns.Add("RootCauseBy", typeof(long));
                    CurrentComplaintData.Columns.Add("CorrectiveActionBy", typeof(long));
                    CurrentComplaintData.Columns.Add("PreventiveActionBy", typeof(long));
                    CurrentComplaintData.Columns.Add("ClosedBy", typeof(long));
                    CurrentComplaintData.Columns.Add("Support1UserID", typeof(long));
                    CurrentComplaintData.Columns.Add("Support2UserID", typeof(long));
                    CurrentComplaintData.Columns.Add("Developer1UserID", typeof(long));
                    CurrentComplaintData.Columns.Add("Developer2UserID", typeof(long));
                    CurrentComplaintData.Columns.Add("QAUserID", typeof(long));
                    CurrentComplaintData.Columns.Add("CreatedBy", typeof(long));

                    // String fields
                    CurrentComplaintData.Columns.Add("ComplainNo", typeof(string));
                    CurrentComplaintData.Columns.Add("FormName", typeof(string));
                    CurrentComplaintData.Columns.Add("ComplainDescription", typeof(string));
                    CurrentComplaintData.Columns.Add("ContactName", typeof(string));
                    CurrentComplaintData.Columns.Add("ContactEmail", typeof(string));
                    CurrentComplaintData.Columns.Add("ContactMobileNo", typeof(string));
                    CurrentComplaintData.Columns.Add("RootCause", typeof(string));
                    CurrentComplaintData.Columns.Add("CorrectiveAction", typeof(string));
                    CurrentComplaintData.Columns.Add("PreventiveAction", typeof(string));
                    CurrentComplaintData.Columns.Add("InternalRemarks", typeof(string));
                    CurrentComplaintData.Columns.Add("Module", typeof(string));
                    CurrentComplaintData.Columns.Add("ModuleType", typeof(string));
                    CurrentComplaintData.Columns.Add("UserName", typeof(string));

                    // Dates
                    CurrentComplaintData.Columns.Add("ComplainDate", typeof(object));
                    CurrentComplaintData.Columns.Add("RootCauseDate", typeof(object));
                    CurrentComplaintData.Columns.Add("CorrectiveActionDate", typeof(object));
                    CurrentComplaintData.Columns.Add("PreventiveActionDate", typeof(object));
                    CurrentComplaintData.Columns.Add("DevelopmentFromDate", typeof(object));
                    CurrentComplaintData.Columns.Add("DevelopmentToDate", typeof(object));
                    CurrentComplaintData.Columns.Add("QAFromDate", typeof(object));
                    CurrentComplaintData.Columns.Add("QAToDate", typeof(object));
                    CurrentComplaintData.Columns.Add("ClientCommitmentDate", typeof(object));
                    CurrentComplaintData.Columns.Add("ClientPublishDate", typeof(object));
                    CurrentComplaintData.Columns.Add("ClosedByDatetime", typeof(object));

                    // Other
                    CurrentComplaintData.Columns.Add("IsClosed", typeof(bool));
                    CurrentComplaintData.Columns.Add("Status", typeof(int));

                    // Add a new empty row
                    CurrentComplaintData.Rows.Add(CurrentComplaintData.NewRow());
                }


                // Update DataTable with form values
                DataRow dr = CurrentComplaintData.Rows[0];




                // Integers (IDs)
                if (dr["ClientComplaintID"].ToString() == "")
                {
                    dr["ClientComplaintID"] = "-1";
                }
                if (IsSupport)
                    dr["ClientID"] = ddlClient.SelectedValue;
                else
                    dr["ClientID"] = hdnClient.Value.ToString();

                dr["ModuleID"] = GetSelectedLongValue(ddlModule);
                dr["ErrorType"] = GetSelectedLongValue(ddlErrorType);
                dr["ModuleTypeID"] = GetSelectedLongValue(ddlType);
                dr["RootCauseBy"] = GetSelectedLongValue(ddlRootCauseBy);
                dr["CorrectiveActionBy"] = GetSelectedLongValue(ddlCorrectActioniveBy);
                dr["PreventiveActionBy"] = GetSelectedLongValue(ddlPreventiveActionBy);



                dr["Support1UserID"] = GetSelectedLongValue(ddlSupport1);
                dr["Support2UserID"] = GetSelectedLongValue(ddlSupport2);
                dr["Developer1UserID"] = GetSelectedLongValue(ddlDeveloper1);
                dr["Developer2UserID"] = GetSelectedLongValue(ddlDeveloper2);
                dr["QAUserID"] = GetSelectedLongValue(ddlQA);
                dr["CreatedBy"] = PlastERPUser.UserId.ToString();


                // Strings
                dr["ComplainNo"] = txtComplainNo.Text;
                dr["FormName"] = txtForm.Text;
                dr["ComplainDescription"] = txtComplain.Text;
                dr["ContactName"] = txtCPerson.Text;
                dr["ContactEmail"] = txtEmail.Text;
                dr["ContactMobileNo"] = txtContactNo.Text;
                dr["RootCause"] = txtRootCause.Text;
                dr["CorrectiveAction"] = txtCorrectiveaction.Text;
                dr["PreventiveAction"] = txtPreventiveaction.Text;
                dr["InternalRemarks"] = txtInternalaction.Text;

                // Dates
                dr["ComplainDate"] = GetDateOrDbNull(txtComplainDate.Text);
                dr["RootCauseDate"] = GetDateOrDbNull(txtRootCauseDate.Text);
                dr["CorrectiveActionDate"] = GetDateOrDbNull(txtCorrectActioniveDate.Text);
                dr["PreventiveActionDate"] = GetDateOrDbNull(txtPreventiveActionDate.Text);
                dr["DevelopmentFromDate"] = GetDateOrDbNull(txtDeveloperFromDate.Text);
                dr["DevelopmentToDate"] = GetDateOrDbNull(txtDeveloperToDate.Text);
                dr["ClientCommitmentDate"] = GetDateOrDbNull(txtClientCommitmentDate.Text);
                dr["ClientPublishDate"] = GetDateOrDbNull(txtClientPublishDate.Text);

                // Boolean
                dr["IsClosed"] = chkIsClosed.Checked;
                if (chkIsClosed.Checked)
                {
                    dr["ClosedBy"] = hdnClientUser.Value.ToString();
                    dr["ClosedByDatetime"] = DateTime.Now.ToString("dd/MMM/yyyy");
                    dr["Status"] = 0;
                }

                // Clone updated DataTable
                DataTable complaintTable = CurrentComplaintData.Copy();

                // Handle file uploads
                List<string> savedFileNames = new List<string>();
                List<string> savedFilePaths = new List<string>();
                string uploadDir = Server.MapPath("~/Uploads/Complaints/");

                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                //if (fileUpload.HasFiles)
                //{
                //    string complaintNo = txtComplainNo.Text.Trim().Replace(" ", "_");
                //    string complaintDate = txtComplainDate.Text.Trim();

                //    // Ensure date is in safe format
                //    string safeDate = "";
                //    DateTime dt;
                //    if (DateTime.TryParse(complaintDate, out dt))
                //        safeDate = dt.ToString("yyyyMMdd");

                //    foreach (HttpPostedFile uploadedFile in fileUpload.PostedFiles)
                //    {
                //        string originalFileName = Path.GetFileName(uploadedFile.FileName);
                //        string newFileName = $"{complaintNo}_{safeDate}_{originalFileName}";
                //        string savePath = Path.Combine(uploadDir, newFileName);

                //        uploadedFile.SaveAs(savePath);

                //        savedFileNames.Add(newFileName); // this will include complain info
                //        savedFilePaths.Add("/Uploads/Complaints/" + newFileName);
                //    }
                //}


                if (fileUpload.HasFiles)
                {
                    // Handle newly uploaded files
                    string complaintNo = txtComplainNo.Text.Trim().Replace(" ", "_");
                    string complaintDate = txtComplainDate.Text.Trim();

                    string safeDate = "";
                    DateTime dt;
                    if (DateTime.TryParse(complaintDate, out dt))
                        safeDate = dt.ToString("yyyyMMdd");

                    foreach (HttpPostedFile uploadedFile in fileUpload.PostedFiles)
                    {
                        string originalFileName = Path.GetFileName(uploadedFile.FileName);
                        string newFileName = $"{complaintNo}_{safeDate}_{originalFileName}";
                        string savePath = Path.Combine(uploadDir, newFileName);

                        uploadedFile.SaveAs(savePath);

                        savedFileNames.Add(newFileName);
                        savedFilePaths.Add("/Uploads/Complaints/" + newFileName);
                    }
                }
                else
                {
                    // No new uploads: fallback to previously uploaded file details
                    string[] fileNames = hdnFileNames.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    string[] filePaths = hdnFilePaths.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int i = 0; i < fileNames.Length; i++)
                    {
                        savedFileNames.Add(fileNames[i].Trim());
                        if (i < filePaths.Length)
                            savedFilePaths.Add(filePaths[i].Trim());
                    }
                }


                hdnFileNames.Value = string.Join(",", savedFileNames);
                hdnFilePaths.Value = string.Join(",", savedFilePaths);

                // Create document list
                var documents = new List<ComplainDocumentDTO>();
                int complaintId = 0;
                if (dr["ClientComplaintID"].ToString() != "")
                {
                    complaintId = Convert.ToInt32(dr["ClientComplaintID"].ToString());
                }
                int.TryParse(hdnCurrentComplaintId.Value, out complaintId);

                for (int i = 0; i < savedFileNames.Count; i++)
                {
                    documents.Add(new ComplainDocumentDTO
                    {
                        ComplainDocumentID = 0,
                        ComplainID = complaintId,
                        FileName = savedFileNames[i].Trim(),
                        Path = savedFilePaths[i].Trim()
                    });
                }

                DataTable documentTable = ToDataTable(documents);

                // Serialize DataTables individually to JSON strings
                string complaintJson = Newtonsoft.Json.JsonConvert.SerializeObject(complaintTable);
                string documentJson = Newtonsoft.Json.JsonConvert.SerializeObject(documentTable);

                string apiUrl = ConfigurationManager.AppSettings["APIURL"] + "SaveComplaintData";
                var client = new RestSharp.RestClient(apiUrl);
                var request = new RestSharp.RestRequest(RestSharp.Method.POST);

                // IMPORTANT: Send two separate JSON strings as two parameters
                request.AddParameter("ComplaintJson", complaintJson);
                request.AddParameter("DocumentJson", documentJson);

                RestSharp.IRestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    ShowMessage("Saved successfully!");
                    //disableAllFields();
                    if (IsClient)
                    {
                        EnableClientBrowseFields();
                        clearAllFields();
                    }
                    else
                    {
                        EnableFullBrowseFields();
                        clearAllFields();
                    }
                }
                else
                {
                    ShowMessage("Error saving data.");
                }

            }
            catch (Exception ex)
            {
                ShowMessage("Exception: " + ex.Message);
            }



            try
            {
                string complaintId = hdnSelectedComplaintID.Value;
                string url = apiUrl + "GetComplaintDetails?ComplaintID=" + complaintId + "&User=" + PlastERPUser.UserId;

                DataSet ds = GetDataSetFromApi(url);
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return;

                DataRow dr = ds.Tables[0].Rows[0];

                // 1. Get complaint info
                string clientName = dr["Client"].ToString();
                string complaintDatetime = dr["ComplainDate"].ToString();
                string module = dr["Module"].ToString();
                string complaintType = dr["ModuleType"].ToString();
                string formName = dr["FormName"].ToString();
                string contactPerson = dr["ContactName"].ToString();
                string contactNumber = dr["ContactMobileNo"].ToString();
                string remarks = dr["InternalRemarks"].ToString();

                //// 2. Get assigned user IDs
                //List<string> allUserIds = new List<string>();
                //foreach (string col in new[] { "Support1UserID", "Support2UserID", "Developer1UserID", "Developer2UserID" })
                //{
                //    string uid = dr[col]?.ToString();
                //    if (!string.IsNullOrEmpty(uid))
                //        allUserIds.Add(uid);
                //}

                //if (allUserIds.Count == 0)
                //    return;


                //// 3. Get Email IDs
                //string userIdList = string.Join(",", allUserIds.Distinct());
                //string emailApiUrl = apiUrl + "GetUserMaster";

                //// GetDataTableFromApi should return a DataTable now
                //DataTable emailTable = GetDataTableFromApi(emailApiUrl);

                //List<string> toList = new List<string>();
                //List<string> ccList = new List<string> { "sajjan@plastemart.com", "lalit@plastemart.com" }; // Optional CC

                //if (emailTable != null && emailTable.Rows.Count > 0)
                //{
                //    foreach (string uid in allUserIds.Distinct())
                //    {
                //        DataRow[] userRows = emailTable.Select($"UserID = '{uid}'");

                //        foreach (DataRow userRow in userRows)
                //        {
                //            string email = userRow["EmailID"]?.ToString().Trim();
                //            if (!string.IsNullOrWhiteSpace(email) && !toList.Contains(email))
                //            {
                //                toList.Add(email);
                //            }
                //        }
                //    }
                //}


                //if (toList.Count == 0)
                //    return; // No valid email to send
                string support1Id = dr["Support1UserID"]?.ToString();
                List<string> allUserIds = new List<string>();
                List<string> ccUserIds = new List<string>();

                foreach (string col in new[] { "Support1UserID", "Support2UserID", "Developer1UserID", "Developer2UserID" })
                {
                    string uid = dr[col]?.ToString();
                    if (!string.IsNullOrEmpty(uid))
                    {
                        allUserIds.Add(uid);

                        if (col == "Support1UserID")
                            continue; // Will add to TO below
                        else
                            ccUserIds.Add(uid);
                    }
                }

                if (allUserIds.Count == 0)
                    return;

                string emailApiUrl = apiUrl + "GetUserMaster";
                DataTable emailTable = GetDataTableFromApi(emailApiUrl);

                List<string> toList = new List<string>();
                List<string> ccList = new List<string> { "sajjan@plastemart.com", "lalit@plastemart.com" }; // Optional hard-coded CC

                if (emailTable != null && emailTable.Rows.Count > 0)
                {
                    if (!string.IsNullOrWhiteSpace(support1Id))
                    {
                        DataRow[] support1Rows = emailTable.Select($"UserID = '{support1Id}'");
                        foreach (DataRow row in support1Rows)
                        {
                            string email = row["EmailID"]?.ToString().Trim();
                            if (!string.IsNullOrWhiteSpace(email))
                                toList.Add(email);
                        }
                    }

                    foreach (string uid in ccUserIds.Distinct())
                    {
                        DataRow[] userRows = emailTable.Select($"UserID = '{uid}'");
                        foreach (DataRow row in userRows)
                        {
                            string email = row["EmailID"]?.ToString().Trim();
                            if (!string.IsNullOrWhiteSpace(email) && !ccList.Contains(email) && !toList.Contains(email))
                                ccList.Add(email);
                        }
                    }
                }

                if (toList.Count == 0)
                    return; // No recipient to send


                // 4. Email body
                string body = $@"
        <p><strong>Complaint Updated:</strong></p>
        <table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse; font-family: Arial; font-size: 13px;'>
            <tr><th align='left'>Client Name</th><td>{clientName}</td></tr>
            <tr><th align='left'>Complaint Date</th><td>{complaintDatetime}</td></tr>
            <tr><th align='left'>Module</th><td>{module}</td></tr>
            <tr><th align='left'>Type</th><td>{complaintType}</td></tr>
            <tr><th align='left'>Form Name</th><td>{formName}</td></tr>
            <tr><th align='left'>Contact Person</th><td>{contactPerson}</td></tr>
            <tr><th align='left'>Contact No</th><td>{contactNumber}</td></tr>
        </table>
        <p><strong>Internal Remarks:</strong><br>{remarks}</p>";

                string subject = $"Complaint Update - {clientName} - {module}";

                // 5. Send mail
                var mailSettings = GetMailSettings(1); // assuming 1 is 'Accounts' or as needed
                bool sent = SendMail(toList, ccList, subject, body, mailSettings);


                if (!sent)
                {
                    // Optionally log error
                }
            }
            catch (Exception ex)
            {
                // Log error
            }



        }

        public bool SendMail(List<string> toList, List<string> ccList, string subject, string body, MailSettings settings)
        {
            try
            {
                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(settings.FromID, "ERP AutoMailer"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                foreach (string to in toList.Distinct())
                    mail.To.Add(to);

                foreach (string cc in ccList.Distinct())
                    mail.CC.Add(cc);

                SmtpClient smtp = new SmtpClient
                {
                    Host = settings.MailServer,
                    Port = settings.PortNo,
                    EnableSsl = true, // ✅ Set this to true for port 587
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(settings.MailUser, settings.Password),
                    DeliveryMethod = SmtpDeliveryMethod.Network
                };

                // Optional: only use for test/staging
                ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, sslPolicyErrors) => true;

                smtp.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                // ✅ Log full error
                Console.WriteLine("Mail send failed: " + ex.ToString());
                return false;
            }
        }


        private object GetSelectedLongValue(DropDownList ddl)
        {
            if (string.IsNullOrEmpty(ddl.SelectedValue))
                return DBNull.Value;
            else
                return Convert.ToInt64(ddl.SelectedValue);
        }

        private object GetDateOrDbNull(string dateText)
        {
            if (string.IsNullOrWhiteSpace(dateText))
                return DBNull.Value;
            else
                return dateText;
        }


        public static DataTable ToDataTable<T>(List<T> items)
        {
            var table = new DataTable(typeof(T).Name);
            var props = typeof(T).GetProperties();

            foreach (var prop in props)
            {
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            foreach (var item in items)
            {
                var row = table.NewRow();
                foreach (var prop in props)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }


        [System.Web.Services.WebMethod]
        public static List<ComplaintDTO> GetComplaintDetails(string ComplaintID, string User)
        {
            try
            {
                string apiUrl = ConfigurationManager.AppSettings["APIURL"];
                string url = apiUrl + "GetComplaintDetails?ComplaintID=" + ComplaintID + "&User=" + User;

                DataSet ds = GetDataSetFromApi(url);  // ✅ Now returns a DataSet
                DataTable dt = ds.Tables.Count > 0 ? ds.Tables[0] : null; // ✅ Extract the main table

                var list = new List<ComplaintDTO>();
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new ComplaintDTO
                        {
                            ClientComplaintID = row["ClientComplaintID"] != DBNull.Value ? Convert.ToInt32(row["ClientComplaintID"]) : 0,
                            ModuleID = row["ModuleID"] != DBNull.Value ? Convert.ToInt32(row["ModuleID"]) : 0,
                            ModuleTypeID = row["ModuleTypeID"] != DBNull.Value ? Convert.ToInt32(row["ModuleTypeID"]) : 0,
                            ComplainNo = row["ComplainNo"]?.ToString(),
                            ModuleType = row["ModuleType"]?.ToString(),
                            Module = row["Module"]?.ToString(),
                            FormName = row["FormName"]?.ToString(),
                            ComplainDescription = row["ComplainDescription"]?.ToString(),
                            ContactName = row["ContactName"]?.ToString(),
                            ContactEmail = row["ContactEmail"]?.ToString(),
                            ContactMobileNo = row["ContactMobileNo"]?.ToString(),
                            RootCause = row["RootCause"]?.ToString(),
                            CorrectiveAction = row["CorrectiveAction"]?.ToString(),
                            PreventiveAction = row["PreventiveAction"]?.ToString(),
                            InternalRemarks = row["InternalRemarks"]?.ToString(),
                            IsClosed = row["IsClosed"] != DBNull.Value && Convert.ToBoolean(row["IsClosed"]),
                            Closed = row["Closed"]?.ToString(),
                            ClosedBy = row["ClosedBy"] != DBNull.Value ? Convert.ToInt32(row["ClosedBy"]) : 0,
                            ClosedByUserName = row["ClosedByUserName"]?.ToString(),
                            Support1UserID = row["Support1UserID"] != DBNull.Value ? Convert.ToInt32(row["Support1UserID"]) : 0,
                            Support2UserID = row["Support2UserID"] != DBNull.Value ? Convert.ToInt32(row["Support2UserID"]) : 0,
                            Support1UserName = row["Support1UserName"]?.ToString(),
                            Support2UserName = row["Support2UserName"]?.ToString(),
                            Developer1UserName = row["Developer1UserName"]?.ToString(),
                            Developer2UserName = row["Developer2UserName"]?.ToString(),
                            QAUserID = row["QAUserName"]?.ToString(),
                            Status = row["Status"]?.ToString(),
                            RootCauseBy = row["RootCauseBy"]?.ToString(),
                            CorrectiveActionBy = row["CorrectiveActionBy"]?.ToString(),
                            PreventiveActionBy = row["PreventiveActionBy"]?.ToString(),
                            Image = row.Table.Columns.Contains("Image") ? row["Image"]?.ToString() : null,
                            CreatedBy = row["UserName"]?.ToString(),
                            Userid = row["CreatedBy"] != DBNull.Value ? Convert.ToInt32(row["CreatedBy"]) : 0,
                            Client = row["Client"]?.ToString(),
                            ComplainDate = GetSafeDate(row["ComplainDate"]),
                            RootCauseDate = GetSafeDate(row["RootCauseDate"]),
                            CorrectiveActionDate = GetSafeDate(row["CorrectiveActionDate"]),
                            PreventiveActionDate = GetSafeDate(row["PreventiveActionDate"]),
                            ClosedByDatetime = GetSafeDate(row["ClosedByDatetime"]),
                            DevelopmentFromDate = GetSafeDate(row["DevelopmentFromDate"]),
                            DevelopmentToDate = GetSafeDate(row["DevelopmentToDate"]),
                            ClientCommitmentDate = GetSafeDate(row["ClientCommitmentDate"]),
                            ClientPublishDate = GetSafeDate(row["ClientPublishDate"]),

                        });
                    }
                }

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //private static string GetSafeDate(object value)
        //{
        //    return DateTime.TryParse(value?.ToString(), out DateTime dt)
        //        ? dt.ToString("yyyy-MM-dd")
        //        : "";
        //}

        private static string GetSafeDate(object value)
        {
            DateTime dt;
            return DateTime.TryParse(value?.ToString(), out dt)
                ? dt.ToString("yyyy-MM-dd")
                : "";
        }



        public class ComplainDocumentDTO
        {
            public int ComplainDocumentID { get; set; }
            public int ComplainID { get; set; }
            public string FileName { get; set; }
            public string Path { get; set; }
        }

        public string GenerateClientComplaintdetailsXml(ComplaintDTO complaint)
        {
            var xml = new XElement("ClientComplaintdetails",
                new XElement("Complaint",
                    new XElement("ComplainNo", complaint.ComplainNo),
                    new XElement("ComplainDate", complaint.ComplainDate),
                    new XElement("ModuleTypeID", complaint.ModuleType),
                    new XElement("ModuleID", complaint.Module),
                    new XElement("FormName", complaint.FormName),
                    new XElement("ComplainDescription", complaint.ComplainDescription),
                    new XElement("ContactName", complaint.ContactName),
                    new XElement("ContactEmail", complaint.ContactEmail),
                    new XElement("ContactMobileNo", complaint.ContactMobileNo),
                    new XElement("RootCause", complaint.RootCause),
                    new XElement("RootCauseDate", complaint.RootCauseDate),
                    new XElement("CorrectiveAction", complaint.CorrectiveAction),
                    new XElement("CorrectiveActionDate", complaint.CorrectiveActionDate),
                    new XElement("PreventiveAction", complaint.PreventiveAction),
                    new XElement("PreventiveActionDate", complaint.PreventiveActionDate),
                    new XElement("InternalRemarks", complaint.InternalRemarks),
                    new XElement("IsClosed", complaint.IsClosed),
                    new XElement("ClosedBy", complaint.ClosedBy),
                    new XElement("ClosedByDatetime", complaint.ClosedByDatetime),
                    new XElement("Support1UserID", complaint.Support1UserID),
                    new XElement("Support2UserID", complaint.Support2UserID),
                    new XElement("Developer1UserID", complaint.Developer1UserName),
                    new XElement("Developer2UserID", complaint.Developer2UserName),
                    new XElement("QAUserID", complaint.QAUserID),
                    new XElement("DevelopmentFromDate", complaint.DevelopmentFromDate),
                    new XElement("DevelopmentToDate", complaint.DevelopmentToDate),
                    new XElement("RootCauseBy", complaint.RootCauseBy),
                    new XElement("CorrectiveActionBy", complaint.CorrectiveActionBy),
                    new XElement("PreventiveActionBy", complaint.PreventiveActionBy),
                    new XElement("CreatedBy", complaint.CreatedBy)
                )
            );
            return xml.ToString();
        }

        public string GenerateComplainDocumentDetailsXml(List<ComplainDocumentDTO> documents)
        {
            if (documents == null || documents.Count == 0)
                return "<ComplainDocumentDetails />";

            XElement root = new XElement("ComplainDocumentDetails",
                documents.Select(doc =>
                    new XElement("Document",
                        new XElement("ComplainDocumentID", doc.ComplainDocumentID),
                        new XElement("ComplainID", doc.ComplainID),
                        new XElement("FileName", doc.FileName),
                        new XElement("Path", doc.Path)
                    )
                )
            );
            return root.ToString();
        }

        public void LoadComplaintToForm(DataRow dr)
        {
            try
            {
                txtComplainNo.Text = dr["ComplainNo"].ToString();
                //txtComplainDate.Text = dr["ComplainDate"].ToString("dd/MMM/yyyy HH:mm");
                DateTime complainDate;
                if (DateTime.TryParse(dr["ComplainDate"].ToString(), out complainDate))
                {
                    txtComplainDate.Text = complainDate.ToString("dd/MMM/yyyy HH:mm");
                }
                else
                {
                    txtComplainDate.Text = ""; // or some default/fallback
                }

                txtClient.Text = dr["Client"].ToString();
                if (IsSupport)
                    ddlClient.Text = dr["ClientID"].ToString();

                hdnComplainUserId.Value = dr["CreatedBy"].ToString();
                hdnStatus.Value = dr["Status"].ToString();
                txtUser.Text = dr["UserName"].ToString();
                ddlModule.SelectedValue = dr["ModuleID"].ToString();
                ddlErrorType.SelectedValue = dr["ErrorType"].ToString();
                ddlType.SelectedValue = dr["ModuleTypeID"].ToString();
                txtForm.Text = dr["FormName"].ToString();
                txtComplain.Text = dr["ComplainDescription"].ToString();
                txtCPerson.Text = dr["ContactName"].ToString();
                txtEmail.Text = dr["ContactEmail"].ToString();
                txtContactNo.Text = dr["ContactMobileNo"].ToString();
                txtRootCause.Text = dr["RootCause"].ToString();
                ddlRootCauseBy.SelectedValue = dr["RootCauseBy"].ToString();
                txtRootCauseDate.Text = dr["RootCauseDate"] != DBNull.Value ?
                    Convert.ToDateTime(dr["RootCauseDate"]).ToString("dd/MMM/yyyy") : ""; txtCorrectiveaction.Text = dr["CorrectiveAction"].ToString();
                ddlCorrectActioniveBy.SelectedValue = dr["CorrectiveActionBy"].ToString();
                txtCorrectActioniveDate.Text = dr["CorrectiveActionDate"] != DBNull.Value ?
                    Convert.ToDateTime(dr["CorrectiveActionDate"]).ToString("dd/MMM/yyyy") : ""; txtPreventiveaction.Text = dr["PreventiveAction"].ToString();
                ddlPreventiveActionBy.SelectedValue = dr["PreventiveActionBy"].ToString();
                txtPreventiveActionDate.Text = dr["PreventiveActionDate"] != DBNull.Value ?
                    Convert.ToDateTime(dr["PreventiveActionDate"]).ToString("dd/MMM/yyyy") : ""; txtInternalaction.Text = dr["InternalRemarks"].ToString();
                chkIsClosed.Checked = dr["IsClosed"] != DBNull.Value && Convert.ToBoolean(dr["IsClosed"]);
                //ddlClosedBy.SelectedValue = dr["ClosedBy"].ToString();
                txtDeveloperFromDate.Text = dr["DevelopmentFromDate"] != DBNull.Value ?
                    Convert.ToDateTime(dr["DevelopmentFromDate"]).ToString("dd/MMM/yyyy") : ""; txtDeveloperToDate.Text = dr["DevelopmentToDate"].ToString();
                txtClientCommitmentDate.Text = dr["ClientCommitmentDate"] != DBNull.Value ?
                    Convert.ToDateTime(dr["ClientCommitmentDate"]).ToString("dd/MMM/yyyy") : ""; txtClientPublishDate.Text = dr["ClientPublishDate"].ToString();
                ddlSupport2.SelectedValue = dr["Support2UserID"].ToString();
                if (Util.String2Int(dr["ERPSupportUserID"].ToString()) > 0)
                    ddlSupport1.SelectedValue = dr["ERPSupportUserID"].ToString();

                ddlDeveloper1.SelectedValue = dr["Developer1UserID"].ToString();
                ddlDeveloper2.SelectedValue = dr["Developer2UserID"].ToString();
                ddlQA.SelectedValue = dr["QAUserID"].ToString();

                // ... fill any other fields as needed
                disableAllFields(); // Set form to browse mode
                if (hdnStatus.Value == "0")
                {
                    btnEdit.Enabled = false;
                }
                if (PlastERPUser.ClientId.ToString() == "0")
                {
                    btnAdd.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void DownloadAllFilesAsZip(string filePathsCsv)
        {
            string[] files = filePathsCsv.Split(',');
            string zipName = "AllFiles_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip";
            string tempFolder = Server.MapPath("~/Temp/");
            string zipPath = Path.Combine(tempFolder, zipName);

            // Ensure Temp folder exists
            if (!Directory.Exists(tempFolder))
                Directory.CreateDirectory(tempFolder);

            using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                foreach (string fileRelPath in files)
                {
                    string fullPath = Server.MapPath(fileRelPath.Trim());
                    if (File.Exists(fullPath))
                    {
                        string displayName = Path.GetFileName(fullPath); // Already has complaint info
                        zip.CreateEntryFromFile(fullPath, displayName);
                    }
                }
            }

            Response.Clear();
            Response.ContentType = "application/zip";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + zipName);
            Response.TransmitFile(zipPath);
            Response.Flush();
            Response.End();
        }

        protected void btnViewFile_Click(object sender, EventArgs e)
        {
            if (hdnFilePaths.Value != "")
                DownloadAllFilesAsZip(hdnFilePaths.Value);
            else
            {
                ShowMessage("No files found for download.");
            }
        }

        protected void BtnViewDoc_Click(object sender, EventArgs e)
        {
            string files = hdnFilePaths.Value; // example: "~/Uploads/a.pdf,~/Uploads/b.pdf"
            if (!string.IsNullOrEmpty(files))
            {
                string[] fileArray = files.Split(',');
                string firstFile = fileArray[0];

                string script = "window.open('" + ResolveUrl(firstFile.Trim()) + "', '_blank');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenDoc", script, true);
            }
            else
            {
                ShowMessage("No files found.");
            }
        }






        //protected void fileUpload_FileUploaded(object sender, FileUploadedEventArgs e)
        //{
        //    if (fileUpload.HasFiles)
        //    {
        //        foreach (HttpPostedFile uploadedFile in fileUpload.PostedFiles)
        //        {
        //            string fileName = Path.GetFileName(uploadedFile.FileName);
        //            string savePath = Server.MapPath("~/Uploads/Complaints/" + fileName);
        //            uploadedFile.SaveAs(savePath);
        //            // Add to your file paths list here
        //        }
        //    }
        //}
    }
}