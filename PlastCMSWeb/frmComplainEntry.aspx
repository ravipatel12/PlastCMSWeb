<%@ Page Title="Complain Entry" Language="C#" MasterPageFile="~/MasterPage/MasterPage.Master" AutoEventWireup="true" CodeBehind="frmComplainEntry.aspx.cs" Inherits="PlastCMSWeb.frmComplainEntry" %>

<asp:Content ID="headContent" ContentPlaceHolderID="head" runat="server">
    <link rel="icon" type="image/png" href="img/favicon.png" />
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <!-- Styles -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" />
    <link rel="stylesheet" href="Content/css/style.css" />
    <link href='<%= ResolveUrl("~/Content/css/calenderstyle2.css") %>' rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.6.0/css/all.min.css" />

    <style>
        .bodyCon {
            font-size: 13px !important;
            color: #555;
        }

        .custom-floating {
            position: relative;
            margin-top: 1rem;
        }

            .custom-floating .custom-label {
                position: absolute;
                top: -0.65rem;
                left: 0.75rem;
                background: #fff;
                padding: 0 5px;
                font-size: 0.8rem;
                color: #555;
                z-index: 1;
            }

        /*.custom-Field {
            width: 100%;
            border: 1px solid #ccc;
            border-radius: 4px;
            background-color: #fff;
        }*/


        select.form-select.custom-Field {
            width: 100% !important;
            max-width: 100%;
            height: 35px;
            font-size: 14px;
            box-sizing: border-box;
        }

        .custom-floating select {
            padding-right: 1rem; /* Leave space for arrow */
        }



        .custom-input {
            height: 35px !important;
            font-size: 15px !important;
        }

        .custom-Field {
            height: 35px !important;
            font-size: 15px !important;
        }

        .custom-label {
            font-size: 13px !important;
        }

        .custom-input,
        .file-upload-text {
            width: 100% !important;
            box-sizing: border-box;
        }

        .Custombtn {
            background-color: #3697D9;
            color: #ffffff;
            border: none;
            border-radius: 5px;
            margin: 3px;
            padding: 6px;
        }

        .custom-area {
            height: 100px;
        }

        .fa-download {
            padding-right: 15px;
            padding-left: 15px;
            font-size: 15px;
            background-color: #3697D9;
            color: #ffffff;
        }

        .Download {
            background-color: #3697D9 !important;
            border: none;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container bodyCon">
        <div class="container">

            <asp:HiddenField ID="hdnCurrentUserID" runat="server" />
            <asp:HiddenField ID="hdnSelectedComplaintID" runat="server" />
            <asp:HiddenField ID="hdnCurrentComplaintId" runat="server" />
            <%--<asp:HiddenField ID="hdnFilePaths" runat="server" ClientIDMode="Static" />--%>
            <asp:HiddenField ID="hdnFileNames" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hdnClient" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hdnComplainUserId" runat="server" ClientIDMode="Static" />

            <asp:HiddenField ID="hdnClientUser" runat="server" Value="0" ClientIDMode="Static" />
            <asp:HiddenField ID="hdnStatus" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hdnUserRole" runat="server" />



            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <asp:Button ID="btnAdd" class="Custombtn" runat="server" Enabled="false" Visible="false" Text="Add" OnClick="btnAdd_Click" />
                        <asp:Button ID="btnEdit" class="Custombtn" runat="server" Enabled="false" Visible="false" Text="Edit" OnClick="btnEdit_Click" />
                        <asp:Button ID="btnSave" class="Custombtn" runat="server" Enabled="false" Visible="false" Text="Save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" class="Custombtn" runat="server" Enabled="false" Visible="false" Text="Cancel" OnClick="btnCancel_Click" />
                        <asp:Button ID="btnDelete" class="Custombtn" runat="server" Enabled="false" Visible="false" Text="Delete" OnClick="btnDelete_Click" />
                        <asp:Button ID="btnSearch" class="Custombtn" runat="server" Enabled="false" Visible="false" Text="Search" OnClick="btnSearch_Click" />
                    </div>
                </div>
            </div>

            <!-- Row 1: Client Info -->
            <div class="row">

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblComplainNo" AssociatedControlID="txtComplainNo" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Complaint No"></asp:Label>
                        <asp:TextBox ID="txtComplainNo" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input" />

                    </div>
                </div>
                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblComplainDate" AssociatedControlID="txtComplainDate" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Complaint Date"></asp:Label>
                        <asp:TextBox ID="txtComplainDate" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input" />
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblClient" AssociatedControlID="txtClient" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Client"></asp:Label>

                        <asp:DropDownList ID="ddlClient" runat="server" CssClass="form-select custom-Field" Visible="false" />
                        <asp:TextBox ID="txtClient" runat="server" CssClass="form-control custom-input" Visible="false" Enabled="false" />
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblUser" AssociatedControlID="txtUser" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="User"></asp:Label>
                        <asp:TextBox ID="txtUser" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input"></asp:TextBox>
                    </div>
                </div>




                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblModule" AssociatedControlID="ddlModule" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Module"></asp:Label>
                        <asp:DropDownList ID="ddlModule" Enabled="false" Visible="false" CssClass="form-select custom-Field" runat="server"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblType" AssociatedControlID="ddlType" CssClass="custom-label" runat="server" Text="Type"></asp:Label>
                        <asp:DropDownList ID="ddlType" Enabled="false" CssClass="form-select custom-Field" runat="server"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblErrorType" AssociatedControlID="ddlErrorType" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Error Type"></asp:Label>
                        <asp:DropDownList ID="ddlErrorType" Enabled="false" Visible="false" CssClass="form-select custom-Field w-100" runat="server"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblForm" AssociatedControlID="txtForm" CssClass="custom-label" runat="server" Text="Form"></asp:Label>
                        <asp:TextBox ID="txtForm" Enabled="false" runat="server" CssClass="form-control custom-input" />
                    </div>
                </div>



                <div class="col-md-6">
                    <div class="custom-floating">
                        <asp:Label ID="lblComplain" AssociatedControlID="txtComplain" CssClass="custom-label" runat="server" Text="Complaint"></asp:Label>
                        <asp:TextBox ID="txtComplain" Enabled="false" runat="server" CssClass="form-control custom-area" TextMode="MultiLine" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="custom-floating">
                        <div class="file-upload-wrapper" style="position: relative;">
                            <div style="position: relative;">
                                <asp:Label ID="lblFileName" for="fileUpload" runat="server"
                                    CssClass="form-label custom-label" Enabled="false" Visible="false">Upload Files</asp:Label>

                                <asp:TextBox ID="txtFileName" runat="server"
                                    CssClass="form-control custom-input file-upload-text"
                                    ReadOnly="true" ClientIDMode="Static" Enabled="false" Visible="false" />

                                <asp:HiddenField ID="hdnFilePaths" runat="server" ClientIDMode="Static" />

                                <asp:FileUpload ID="fileUpload" runat="server" Enabled="false" Visible="false"
                                    CssClass="file-upload-hidden" AllowMultiple="true" ClientIDMode="Static"
                                    onchange="onFilesSelected()" />
                                <asp:LinkButton ID="btnViewFile" runat="server" Enabled="false" Visible="false" OnClick="btnViewFile_Click"
                                    CssClass="btn btn-sm btn-outline-primary float-end Download">
                                    <i class="fa fa-download"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="BtnViewDoc" runat="server" OnClick="BtnViewDoc_Click" CssClass="btn btn-sm btn-outline-success float-end"><i class="fa fa-eye"></i> View</asp:LinkButton>


                            </div>

                        </div>
                    </div>
                </div>




                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblCPerson" Enabled="false" Visible="false" AssociatedControlID="txtCPerson" CssClass="custom-label" runat="server" Text="Concern Person"></asp:Label>
                        <asp:TextBox ID="txtCPerson" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input" />
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblEmail" AssociatedControlID="txtEmail" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Email"></asp:Label>
                        <asp:TextBox ID="txtEmail" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input" />
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblContactNo" AssociatedControlID="txtContactNo" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Contact No"></asp:Label>
                        <asp:TextBox ID="txtContactNo" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="custom-floating">
                        <asp:Label ID="lblRootCause" Enabled="false" Visible="false" AssociatedControlID="txtRootCause" CssClass="custom-label" runat="server" Text="Root Cause"></asp:Label>
                        <asp:TextBox ID="txtRootCause" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-area" TextMode="MultiLine" Style="height: 90px;" />
                    </div>
                </div>

                <div class="col-md-3">
                    <div>

                        <div class="custom-floating">
                            <asp:Label ID="lblRootCauseBy" Enabled="false" Visible="false" AssociatedControlID="ddlRootCauseBy" CssClass="custom-label" runat="server" Text="Root Cause By"></asp:Label>
                            <asp:DropDownList ID="ddlRootCauseBy" Enabled="false" Visible="false" CssClass="form-select custom-Field" runat="server"></asp:DropDownList>

                        </div>

                        <div class="custom-floating">
                            <asp:Label ID="lblRootCauseDate" for="txtRootCauseDate" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Root Cause Date"></asp:Label>
                            <asp:TextBox ID="txtRootCauseDate" runat="server" Enabled="false" Visible="false" CssClass="form-control custom-input date-input p-1" />
                        </div>

                    </div>
                </div>



                <div class="col-md-3">
                    &nbsp;
               
                </div>

                <div class="col-md-6">
                    <div class="custom-floating">
                        <asp:Label ID="lblCorrectiveaction" for="txtCorrectiveaction" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Corrective Action"></asp:Label>
                        <asp:TextBox ID="txtCorrectiveaction" runat="server" Enabled="false" Visible="false" CssClass="form-control custom-area" TextMode="MultiLine" />
                    </div>
                </div>

                <div class="col-md-3">
                    <div>
                        <div class="custom-floating">
                            <asp:Label ID="lblCorrectActioniveBy" Enabled="false" Visible="false" AssociatedControlID="ddlCorrectActioniveBy" CssClass="custom-label" runat="server" Text="Corrective Action By"></asp:Label>
                            <asp:DropDownList ID="ddlCorrectActioniveBy" Enabled="false" Visible="false" CssClass="form-select custom-Field" runat="server"></asp:DropDownList>
                        </div>

                        <div class="custom-floating">
                            <asp:Label ID="lblCorrectActioniveDate" Enabled="false" Visible="false" for="txtCorrectActioniveDate" CssClass="custom-label" runat="server" Text="Corrective Action Date"></asp:Label>
                            <asp:TextBox ID="txtCorrectActioniveDate" runat="server" Enabled="false" Visible="false" CssClass="form-control custom-input date-input" />
                        </div>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="custom-floating">
                        <asp:Label ID="lblPreventiveaction" AssociatedControlID="txtPreventiveaction" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Preventive Action"></asp:Label>
                        <asp:TextBox ID="txtPreventiveaction" runat="server" Enabled="false" Visible="false" CssClass="form-control custom-area" TextMode="MultiLine" />
                    </div>
                </div>

                <div class="col-md-3">
                    <div>
                        <div class="custom-floating">
                            <asp:Label ID="lblPreventiveActionBy" Enabled="false" Visible="false" AssociatedControlID="ddlPreventiveActionBy" CssClass="custom-label" runat="server" Text="Preventive Action By"></asp:Label>
                            <asp:DropDownList ID="ddlPreventiveActionBy" Enabled="false" Visible="false" CssClass="form-select custom-Field" runat="server"></asp:DropDownList>
                        </div>
                        <div class="custom-floating">
                            <asp:Label ID="lblPreventiveActionDate" Enabled="false" Visible="false" for="txtPreventiveActionDate" CssClass="custom-label" runat="server" Text="Preventive Action Date"></asp:Label>
                            <asp:TextBox ID="txtPreventiveActionDate" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input date-input" />
                        </div>

                    </div>
                </div>

                <div class="col-md-12">
                    <div class="custom-floating">
                        <asp:Label ID="lblInternalaction" for="txtInternalaction" Enabled="false" Visible="false" CssClass="custom-label" runat="server" Text="Internal Remark"></asp:Label>
                        <asp:TextBox ID="txtInternalaction" runat="server" Enabled="false" Visible="false" CssClass="form-control" TextMode="MultiLine" Style="height: 200px;" />
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <%--<asp:Label AssociatedControlID="ddlClosedBy" runat="server" CssClass="custom-label" Text="Closed By"></asp:Label>
                        <asp:DropDownList ID="ddlClosedBy" Enabled="false" runat="server" CssClass="form-select custom-Field"></asp:DropDownList>--%>
                        <%--<asp:CheckBox ID="chkIsClosed" Enabled="false" runat="server" />--%>

                        <asp:CheckBox ID="chkIsClosed" Enabled="false" Visible="false" runat="server" onclick="return validateCloseCheckbox(this);" />
                        <asp:Label ID="lblIsClosed" Enabled="false" Visible="false" for="chkClosed" runat="server" Text="Close"></asp:Label>
                    </div>
                </div>


            </div>




        </div>

        <!-- Office Panel -->

        <div class="container mt-4 mb-5 OfficePanel">
            <div class="row border p-2">

                <div class="col-md-3">
                    <div class="custom-floating mb-3">
                        <asp:Label ID="lblDeveloper1" AssociatedControlID="ddlDeveloper1" Enabled="false" Visible="false" runat="server" CssClass="custom-label" Text="Developer 1"></asp:Label>
                        <asp:DropDownList ID="ddlDeveloper1" Enabled="false" Visible="false" runat="server" CssClass="form-select custom-Field"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblDeveloper2" AssociatedControlID="ddlDeveloper2" Enabled="false" Visible="false" runat="server" CssClass="custom-label" Text="Developer 2"></asp:Label>
                        <asp:DropDownList ID="ddlDeveloper2" Enabled="false" Visible="false" runat="server" CssClass="form-select custom-Field"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblSupport1" AssociatedControlID="ddlSupport1" runat="server" Enabled="false" Visible="false" CssClass="custom-label" Text="Support 1"></asp:Label>
                        <asp:DropDownList ID="ddlSupport1" Enabled="false" Visible="false" runat="server" CssClass="form-select custom-Field"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblSupport2" AssociatedControlID="ddlSupport2" Enabled="false" Visible="false" runat="server" CssClass="custom-label" Text="Support 2"></asp:Label>
                        <asp:DropDownList ID="ddlSupport2" runat="server" Enabled="false" Visible="false" CssClass="form-select custom-Field"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblQA" AssociatedControlID="ddlQA" runat="server" Enabled="false" Visible="false" CssClass="custom-label" Text="QAUser"></asp:Label>
                        <asp:DropDownList ID="ddlQA" runat="server" Enabled="false" Visible="false" CssClass="form-select custom-Field"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating mb-3">
                        <asp:Label ID="lblDeveloperFromDate" AssociatedControlID="txtDeveloperFromDate" Enabled="false" Visible="false" runat="server" CssClass="custom-label" Text="DeveloperFromDate"></asp:Label>
                        <asp:TextBox ID="txtDeveloperFromDate" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input date-input"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblDeveloperToDate" AssociatedControlID="txtDeveloperToDate" Enabled="false" Visible="false" runat="server" CssClass="custom-label" Text="Developer ToDate"></asp:Label>
                        <asp:TextBox ID="txtDeveloperToDate" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input date-input"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating">
                        <asp:Label ID="lblClientCommitmentDate" AssociatedControlID="txtClientCommitmentDate" Enabled="false" Visible="false" runat="server" CssClass="custom-label" Text="Client Commitment Date"></asp:Label>
                        <asp:TextBox ID="txtClientCommitmentDate" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input date-input"></asp:TextBox>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="custom-floating mb-3">
                        <asp:Label ID="lblClientPublishDate" AssociatedControlID="txtClientPublishDate" Enabled="false" Visible="false" runat="server" CssClass="custom-label" Text="Client Publish Date"></asp:Label>
                        <asp:TextBox ID="txtClientPublishDate" Enabled="false" Visible="false" runat="server" CssClass="form-control custom-input date-input"></asp:TextBox>
                    </div>
                </div>

            </div>
        </div>



        <!-- Search Modal -->
        <div class="modal fade" id="searchModal" tabindex="-1" aria-labelledby="searchModalLabel" aria-hidden="true">
            <div class="modal-dialog" style="max-width: 95%;">
                <div class="modal-content">
                    <div class="modal-header px-3 py-2" style="padding: 0px; margin: 0px;">
                        <h5 class="modal-title" id="searchModalLabel">Search Complaints</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div id="complainGridContainer" style="margin-top: -10px;">
                            <div id="dxComplainGrid"></div>
                        </div>
                    </div>
                </div>
            </div>
        </div>


        <!-- Gallery Modal -->
<div id="galleryModal" class="modal fade">
  <div class="modal-dialog modal-lg">
    <div class="modal-content">
      <div class="modal-body text-center" id="galleryBody"></div>
    </div>
  </div>
</div>


    </div>


    <!-- Scripts -->


    <script src='<%= ResolveUrl("~/Content/js/jquery-3.6.1.min.js") %>'></script>
    <link href='<%= ResolveUrl("~/Scripts/Select2/select2.min.css") %>' rel="stylesheet" />
    <script src='<%= ResolveUrl("~/Scripts/Select2/select2.min.js") %>'></script>



    <!-- DevExpress CSS -->
    <link rel="stylesheet" href='<%= ResolveUrl("~/DevExpress/css/dx.common.css") %>' />
    <link rel="stylesheet" href='<%= ResolveUrl("~/DevExpress/css/dx.light.css") %>' />

    <!-- DevExpress JS dependencies -->
    <script src='<%= ResolveUrl("~/DevExpress/js/jszip.min.js") %>'></script>
    <script src='<%= ResolveUrl("~/DevExpress/js/exceljs.min.js") %>'></script>
    <script src='<%= ResolveUrl("~/DevExpress/js/FileSaver.min.js") %>'></script>
    <script src='<%= ResolveUrl("~/DevExpress/js/dx.all.js") %>'></script>

    <!-- Zebra DatePicker (after jQuery) -->
    <script src='<%= ResolveUrl("~/Content/js/zebra_datepicker.js") %>'></script>


    <script type="text/javascript">


        $(function () {
            // Automatically apply Select2 to all dropdowns with your custom class
            $('select.form-select.custom-Field').each(function () {
                $(this).select2({
                    width: '100%' // ensures it stays responsive
                });
            });
        });



        function validateCloseCheckbox(chk) {
            debugger;
            var hdnCurrentUserID = document.getElementById('<%= hdnCurrentUserID.ClientID %>').value.trim();
            var hdnComplainUserId = document.getElementById('<%= hdnComplainUserId.ClientID %>').value.trim();
            var Support1 = document.getElementById('<%= ddlSupport1.ClientID %>').value.trim();
            var Support2 = document.getElementById('<%= ddlSupport2.ClientID %>').value.trim();

            // Allow if current user is either the complain user or support users
            if (hdnCurrentUserID === hdnComplainUserId || hdnCurrentUserID === Support1 || hdnCurrentUserID === Support2) {
                return true;
            }

            alert("You cannot close this complaint.");
            chk.checked = false; // Revert the checkbox
            return false;
        }



        window.onload = function () {
            debugger
            var hdnClient = document.getElementById("hdnClient");
            var clientValue = parseInt(hdnClient.value || "0", 10);

            if (clientValue > 0) {
                var officePanels = document.querySelectorAll(".OfficePanel");
                officePanels.forEach(function (el) {
                    el.style.display = "none";
                });
            }
        };


        var CURRENT_USER_ID = $('#<%= hdnCurrentUserID.ClientID %>').val();

        $(document).ready(function () {




            console.log("jQuery loaded:", typeof $);
            console.log("Zebra loaded:", typeof $.fn.Zebra_DatePicker);

            // ✅ Initialize Zebra DatePickers
            $('.date-input').each(function () {
                const input = this;
                $(input).Zebra_DatePicker({
                    format: 'd M,Y',
                    onSelect: function () {
                        $(input).trigger('change');
                    }
                });
            });

            // ✅ Floating labels for selects
            document.querySelectorAll('.custom-floating select').forEach(select => {
                const parent = select.closest('.custom-floating');

                select.addEventListener('focus', () => parent.classList.add('active'));
                select.addEventListener('blur', () => {
                    if (!select.value) parent.classList.remove('active');
                });
                select.addEventListener('change', () => {
                    if (select.value) parent.classList.add('active');
                    else parent.classList.remove('active');
                });

                if (select.value) parent.classList.add('active');
            });

            // ✅ File upload logic (single function, reliable)
            const fileInput = document.getElementById("fileUpload");
            const txtBox = document.getElementById("txtFileName");

            if (fileInput && txtBox) {
                fileInput.addEventListener("change", function () {
                    if (fileInput.files.length > 0) {
                        const now = new Date();
                        const day = String(now.getDate()).padStart(2, '0');
                        const month = now.toLocaleString('en-GB', { month: 'short' });
                        const year = now.getFullYear();
                        const hour = String(now.getHours()).padStart(2, '0');
                        const minute = String(now.getMinutes()).padStart(2, '0');
                        const timestamp = `${day}${month}${year}_${hour}${minute}`;

                        const names = Array.from(fileInput.files).map(f => {
                            const parts = f.name.split('.');
                            const base = parts.slice(0, -1).join('.') || 'file';
                            const ext = parts.length > 1 ? '.' + parts.pop() : '';
                            return `${base}_${timestamp}${ext}`;
                        }).join(', ');

                        txtBox.value = names;
                        txtBox.classList.add("filled");

                        document.getElementById('hdnFileNames').value = names;
                    } else {
                        txtBox.value = "";
                        txtBox.classList.remove("filled");
                    }
                });

                // Optional: click on textbox opens file dialog
                txtBox.addEventListener("click", () => fileInput.click());
            }
        });




        var clientDropdownLoaded = false;


        var allComplaintData = [];

        $(function () {
            $('#<%= btnSearch.ClientID %>').on('click', function (e) {
                e.preventDefault();
                $('#searchModal').modal('show');
                $("#dxComplainGrid").html('');
                var CURRENT_USER_ID = $('#<%= hdnCurrentUserID.ClientID %>').val();

                $.ajax({
                    type: "POST",
                    url: "frmComplainEntry.aspx/GetComplaintDetails",
                    data: JSON.stringify({ ComplaintID: '-1', User: CURRENT_USER_ID }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        allComplaintData = response.d || [];

                        // By default, show only Active complaints
                        var activeData = allComplaintData.filter(x => x.Closed !== 'Yes');
                        bindComplainGrid(activeData);
                    },
                    error: function (xhr) {
                        console.error(xhr);
                    }
                });
            });
        });

        $(document).on('change', 'input[name="statusFilter"]', function () {
            var selected = $(this).val(); // 'active' or 'all'
            var filteredData = selected === 'all'
                ? allComplaintData
                : allComplaintData.filter(x => x.Closed !== 'Yes');

            // Refresh the grid instantly
            $("#dxComplainGrid").dxDataGrid("option", "dataSource", filteredData);
        });

        function bindComplainGrid(data) {
            debugger;
            if ($("#dxComplainGrid").data("dxDataGrid")) {
                $("#dxComplainGrid").dxDataGrid("dispose");
            }

            var userRole = document.getElementById('<%= hdnUserRole.ClientID %>').value.trim().toLowerCase();
            var columns = [];

            // Common Edit Button
            columns.push({
                caption: "Edit",
                type: "buttons",
                width: 40,
                buttons: [{
                    icon: "edit",
                    hint: "Edit Complaint",
                    onClick: function (e) {
                        onComplainSelected(e.row.data);
                    }
                }]
            });

            // Client-only view
            if (userRole === "client") {
                columns.push({ dataField: "ComplainDate", caption: "Complain Date", dataType: "date", minWidth: 120 });
                columns.push({ dataField: "Module", caption: "Module", minWidth: 100 });
                columns.push({ dataField: "Client", caption: "Client", minWidth: 120 });
                columns.push({ dataField: "CreatedBy", caption: "User", minWidth: 120 });
                columns.push({ dataField: "FormName", caption: "Form", minWidth: 120 });
                columns.push({ dataField: "CorrectiveActionDate", caption: "Corrective Date", dataType: "date", minWidth: 140 });
                columns.push({ dataField: "Support1UserName", caption: "Support One", minWidth: 120 });
                columns.push({ dataField: "Support2UserName", caption: "Support Two", minWidth: 120 });
                columns.push({ dataField: "Closed", caption: "Closed", minWidth: 100 });
            } else {
                // Support, Developer, QA, Admin
                columns.push({ dataField: "ComplainDate", caption: "Complain Date", dataType: "date", minWidth: 120 });
                columns.push({ dataField: "Module", caption: "Module", minWidth: 100 });
                columns.push({ dataField: "Client", caption: "Client", minWidth: 120 });
                columns.push({ dataField: "CreatedBy", caption: "User", minWidth: 120 });
                columns.push({ dataField: "FormName", caption: "Form", minWidth: 120 });
                columns.push({ dataField: "InternalRemarks", caption: "Internal Remarks", minWidth: 180 });
                columns.push({ dataField: "Developer1UserName", caption: "Developer 1", minWidth: 120 });
                columns.push({ dataField: "Developer2UserName", caption: "Developer 2", minWidth: 120 });
                columns.push({ dataField: "QAUserName", caption: "QA", minWidth: 100 });
                columns.push({ dataField: "DevelopmentFromDate", caption: "Dev From", dataType: "date", minWidth: 130 });
                columns.push({ dataField: "DevelopmentToDate", caption: "Dev To", dataType: "date", minWidth: 130 });
                columns.push({ dataField: "ClientCommitmentDate", caption: "Client Commitment", dataType: "date", minWidth: 150 });
                columns.push({ dataField: "ClientPublishDate", caption: "Client Publish", dataType: "date", minWidth: 150 });
                columns.push({ dataField: "RootCauseBy", caption: "Root Cause By", minWidth: 130 });
                columns.push({ dataField: "CorrectiveActionBy", caption: "Corrective Action By", minWidth: 150 });
                columns.push({ dataField: "PreventiveActionBy", caption: "Preventive Action By", minWidth: 150 });
                columns.push({ dataField: "Support1UserName", caption: "Support One", minWidth: 120 });
                columns.push({ dataField: "Support2UserName", caption: "Support Two", minWidth: 120 });
                columns.push({ dataField: "Closed", caption: "Closed", minWidth: 100 });
            }

            // Initialize Grid
            $("#dxComplainGrid").dxDataGrid({
                dataSource: data,
                columns: columns,
                columnAutoWidth: false,           // Let minWidth control layout
                wordWrapEnabled: true,
                showBorders: true,
                scrolling: {
                    mode: "standard",
                    useNative: true,
                    scrollByContent: true,
                    scrollByThumb: true,
                    showScrollbar: "always"
                },
                width: "100%",
                searchPanel: { visible: true, width: 240 },
                filterRow: { visible: true },
                paging: { pageSize: 10 },
                export: {
                    enabled: true,
                    fileName: "Complaints",
                    allowExportSelectedData: true
                },
                height: 550,
                toolbar: {
                    items: [
                        {
                            location: 'before',
                            template: function () {
                                return $("<div>")
                                    .append(`<label class='me-2'>
                                        <input type='radio' name='statusFilter' value='active' checked /> Active
                                    </label>
                                    <label>
                                        <input type='radio' name='statusFilter' value='all' /> All
                                    </label>`);
                            }
                        },
                        "searchPanel",
                        "exportButton"
                    ]
                }
            });
        }

        //function bindComplainGrid(data) {
        //    if ($("#dxComplainGrid").data("dxDataGrid")) {
        //        $("#dxComplainGrid").dxDataGrid("dispose");
        //    }

        //    $("#dxComplainGrid").dxDataGrid({
        //        dataSource: data,
        //        columns: [
        //            {
        //                caption: "Edit",
        //                type: "buttons",
        //                width: 30,
        //                buttons: [{
        //                    icon: "edit",
        //                    hint: "Edit Complaint",
        //                    onClick: function (e) {
        //                        onComplainSelected(e.row.data);
        //                    }
        //                }]
        //            },
        //            { dataField: "ComplainDate", caption: "Complain Date", dataType: "date" },
        //            { dataField: "Module", caption: "Module" },
        //            { dataField: "Client", caption: "Client" },
        //            { dataField: "CreatedBy", caption: "User" },
        //            { dataField: "FormName", caption: "Form" },
        //            { dataField: "CorrectiveActionDate", caption: "Corrective Date", dataType: "date" },
        //            { dataField: "Support1UserName", caption: "Support One" },
        //            { dataField: "Support2UserName", caption: "Support Two" },
        //            { dataField: "Closed", caption: "Closed" }
        //        ],
        //        toolbar: {
        //            items: [
        //                {
        //                    location: 'before',
        //                    template: function () {
        //                        return $("<div>")
        //                            .append(`
        //                        <label class='me-2'>
        //                            <input type='radio' name='statusFilter' value='active' checked /> Active
        //                        </label>
        //                        <label>
        //                            <input type='radio' name='statusFilter' value='all' /> All
        //                        </label>`);
        //                    }
        //                },
        //                "searchPanel",
        //                "exportButton"
        //            ]
        //        },
        //        columnAutoWidth: true,
        //        searchPanel: { visible: true },
        //        filterRow: { visible: true },
        //        paging: { pageSize: 10 },
        //        export: { enabled: true, fileName: "Complaints" },
        //        height: 550
        //    });
        //}


        function onComplainSelected(rowData) {
            $('#searchModal').modal('hide');
            $('#<%= hdnSelectedComplaintID.ClientID %>').val(rowData.ClientComplaintID);
            __doPostBack('LoadComplaintToForm', '');
        }




    </script>


    <script type="text/javascript">
        function openDocument() {
            var filePath = document.getElementById('hdnFilePaths').value;
            if (filePath) {
                window.open(filePath, '_blank');
            } else {
                alert("No file available to view.");
            }
        }
    </script>


</asp:Content>
