using MVPClassLibrary.General;
using System.Data;
using System.Collections;
using System.Web;

namespace PlastCMSWeb.General
{
    // Create Required prperties except from mvpclasslibrary user class
    public class PlastERPUser : CurrentUser
    {
        public static string CurrentConnectionString
        {
            get
            {
                if (StateManager.Exist("CurrentConnectionString") == false)
                {
                    StateManager.SaveState("CurrentConnectionString", "");
                }
                return StateManager.GetState<string>("CurrentConnectionString");
            }
            set { StateManager.SaveState("CurrentConnectionString", value); }
        }

        public static int LoginLevel
        {
            get
            {
                if (StateManager.Exist("LoginLevel") == false)
                {
                    StateManager.SaveState("LoginLevel", 0);
                }
                return StateManager.GetState<int>("LoginLevel");
            }
            set { StateManager.SaveState("LoginLevel", value); }
        }

        //changes by neha ,change password form add property
        public static int IsDefault
        {
            get
            {
                if (StateManager.Exist("IsDefault") == false)
                {
                    StateManager.SaveState("IsDefault", 0);
                }
                return StateManager.GetState<int>("IsDefault");
            }
            set { StateManager.SaveState("IsDefault", value); }
        }


        // Created By Sajjan Goswami for Required as from previous Projects

        public static int YearID
        {
            get { return StateManager.GetState<int>("YearID"); }
            set { StateManager.SaveState("YearID", value); }
        }

        public static DataTable dtUserRights
        {
            get
            {
                if (StateManager.Exist("dtUserRights") == false)
                {
                    StateManager.SaveState("dtUserRights", new DataTable());
                }
                return StateManager.GetState<DataTable>("dtUserRights");

            }
            set { StateManager.SaveState("dtUserRights", value); }
        }
        public static DataTable dtPackingListParty
        {
            get
            {
                if (StateManager.Exist("dtPackingListParty") == false)
                {
                    StateManager.SaveState("dtPackingListParty", new DataTable());
                }
                return StateManager.GetState<DataTable>("dtPackingListParty");

            }
            set { StateManager.SaveState("dtPackingListParty", value); }
        }

        public static int DeptID
        {
            get
            {
                if (StateManager.Exist("DeptID") == false)
                {
                    StateManager.SaveState("DeptID", "");
                }
                return StateManager.GetState<int>("DeptID");
            }
            set { StateManager.SaveState("DeptID", value); }
        }

        public static string DeptName
        {
            get
            {
                if (StateManager.Exist("DeptName") == false)
                {
                    StateManager.SaveState("DeptName", "");
                }
                return StateManager.GetState<string>("DeptName");
            }
            set { StateManager.SaveState("DeptName", value); }
        }

        public static System.DateTime SysDate
        {
            get { return StateManager.GetState<System.DateTime>("getSysDate"); }
            set { StateManager.SaveState("getSysDate", value); }
        }

        public static string SessionStartYear
        {
            get { return StateManager.GetState<string>("StartYear"); }
            set { StateManager.SaveState("StartYear", value); }
        }

        public static string SessionEndYear
        {
            get { return StateManager.GetState<string>("EndYear"); }
            set { StateManager.SaveState("EndYear", value); }
        }

        public static int Session_FactoryCode
        {
            get { return StateManager.GetState<int>("Session_FactoryCode"); }
            set { StateManager.SaveState("Session_FactoryCode", value); }
        }

        public static string Session_FactoryName
        {
            get { return StateManager.GetState<string>("Session_FactoryName"); }
            set { StateManager.SaveState("Session_FactoryName", value); }
        }

        public static string CompanyName
        {
            get { return StateManager.GetState<string>("CompanyName"); }
            set { StateManager.SaveState("CompanyName", value); }
        }

        public static string CompanyFullName
        {
            get { return StateManager.GetState<string>("CompanyFullName"); }
            set { StateManager.SaveState("CompanyFullName", value); }
        }

        public static string CompanyRegdAddress
        {
            get { return StateManager.GetState<string>("RegdAddress"); }
            set { StateManager.SaveState("RegdAddress", value); }
        }

        public static string CompanyFactoryAddress
        {
            get { return StateManager.GetState<string>("FactoryAddress"); }
            set { StateManager.SaveState("FactoryAddress", value); }
        }

        public static string CompanyYear
        {
            get { return StateManager.GetState<string>("CompanyYear"); }
            set { StateManager.SaveState("CompanyYear", value); }
        }

        public static int CompanyID
        {
            get { return StateManager.GetState<int>("CompanyID"); }
            set { StateManager.SaveState("CompanyID", value); }
        }

        public static int DivisionID
        {
            get { return StateManager.GetState<int>("DivisionID"); }
            set { StateManager.SaveState("DivisionID", value); }
        }

        public static string Userip
        {
            get { return StateManager.GetState<string>("IpAddress"); }
            set { StateManager.SaveState("IpAddress", value); }
        }

        public static string PageHeader
        {
            get { return StateManager.GetState<string>("PageHeader"); }
            set { StateManager.SaveState("PageHeader", value); }
        }

        public static int BranchId
        {
            get { return StateManager.GetState<int>("BranchId"); }
            set { StateManager.SaveState("BranchId", value); }
        }

        public static string BranchName
        {
            get { return StateManager.GetState<string>("BranchName"); }
            set { StateManager.SaveState("BranchName", value); }
        }
        public static string PermittedDept
        {
            get { return StateManager.GetState<string>("PermittedDept"); }
            set { StateManager.SaveState("PermittedDept", value); }
        }
        public static string DefaultFactory
        {
            get { return StateManager.GetState<string>("DefaultFactory"); }
            set { StateManager.SaveState("DefaultFactory", value); }
        }
        public static string PermittedFactory
        {
            get { return StateManager.GetState<string>("PermittedFactory"); }
            set { StateManager.SaveState("PermittedFactory", value); }
        }

        //public static DataTable UserRightsData
        //{
        //    get
        //    {
        //        if (StateManager.Exist("_UserRightsData") == false)
        //        {
        //            StateManager.SaveState("_UserRightsData", ApplicationUsersRights.Select("UserID = " + UserId.ToString()).CopyToDataTable());
        //        }
        //        return StateManager.GetState<DataTable>("_UserRightsData");
        //    }
        //    set
        //    {
        //        StateManager.SaveState("_UserRightsData", value);
        //    }
        //}

        public static DataTable MenuDataTablePlastERP
        {
            get
            {
                if (StateManager.Exist("_MenuDataTablePlastERP") == false)
                {
                    StateManager.SaveState("_MenuDataTablePlastERP", new DataTable());
                }
                return StateManager.GetState<DataTable>("_MenuDataTablePlastERP");
            }
            set { StateManager.SaveState("_MenuDataTablePlastERP", value); }
        }

        public static string RefUrl
        {
            get { return StateManager.GetState<string>("RefUrl"); }
            set { StateManager.SaveState("RefUrl", value); }
        }

        public static ArrayList RptParmName
        {
            get { return StateManager.GetState<ArrayList>("RptParmName"); }
            set { StateManager.SaveState("RptParmName", value); }
        }

        public static ArrayList RptParmValue
        {
            get { return StateManager.GetState<ArrayList>("RptParmValue"); }
            set { StateManager.SaveState("RptParmValue", value); }
        }

        public static string RptName
        {
            get
            {
                if (StateManager.Exist("RptName") == false)
                {
                    StateManager.SaveState("RptName", "");
                }
                return StateManager.GetState<string>("RptName");
            }
            set { StateManager.SaveState("RptName", value); }
        }


        public static string EmployeeName
        {
            get { return StateManager.GetState<string>("EmployeeName"); }
            set { StateManager.SaveState("EmployeeName", value); }
        }

        // code changed by rahul vishwakarma for application pool on 11-06-2015

       


        //code changed by rahul vishwakarma for application pool on 12-06-2015

        // appliation variable For login

        public static DataSet dscompanydtl
        {
            get
            { return (DataSet)HttpContext.Current.Application["dscompanydtl"]; }
            set
            { HttpContext.Current.Application["dscompanydtl"] = value; }
        }

        //for switch menu by rahul vishwakama on 19-06-2015

        public static bool UserType
        {
            get
            {
                if (StateManager.Exist("UserType") == false)
                {
                    StateManager.SaveState("UserType", false);
                }
                return StateManager.GetState<bool>("UserType");
            }
            set { StateManager.SaveState("UserType", value); }
        }
        //Added props by Rahul Vishwakarma for Combine projects on 30-06-2015
        public static string UserCode
        {
            get
            {
                if (StateManager.Exist("User") == false)
                {
                    StateManager.SaveState("User", "0");
                }
                return StateManager.GetState<string>("User");
            }
            set
            {
                StateManager.SaveState("User", value);
            }
        }

        public static string ERRORMESSG
        {
            get
            {
                if (StateManager.Exist("Error") == false)
                {
                    StateManager.SaveState("Error", "");
                }
                return StateManager.GetState<string>("Error");
            }
            set
            {
                StateManager.SaveState("Error", value);
            }
        }

        public static string PartyId
        {
            get
            {
                if (StateManager.Exist("PartyId") == false)
                {
                    StateManager.SaveState("PartyId", "");
                }
                return StateManager.GetState<string>("PartyId");
            }
            set
            {
                StateManager.SaveState("PartyId", value);
            }
        }

        public static string UserBranches
        {
            get
            {
                if (StateManager.Exist("UserBranches") == false)
                {
                    StateManager.SaveState("UserBranches", "");
                }
                return StateManager.GetState<string>("UserBranches");
            }
            set
            {
                StateManager.SaveState("UserBranches", value);
            }
        }

        public static DataTable ReportDataTable
        {
            get { return StateManager.GetState<DataTable>("_ReportDataTable"); }
            set { StateManager.SaveState("_ReportDataTable", value); }
        }

        public static DataTable ReportDatatable1
        {
            get { return StateManager.GetState<DataTable>("_ReportDatatable1"); }
            set { StateManager.SaveState("_ReportDatatable1", value); }
        }

        public static DataTable ReportDatatable2
        {
            get { return StateManager.GetState<DataTable>("_ReportDatatable2"); }
            set { StateManager.SaveState("_ReportDatatable2", value); }
        }

        public static DataTable ReportDatatable3
        {
            get { return StateManager.GetState<DataTable>("_ReportDatatable3"); }
            set { StateManager.SaveState("_ReportDatatable3", value); }
        }

        public static DataSet ReportDataSet
        {
            get { return StateManager.GetState<DataSet>("_ReportDataSet"); }
            set { StateManager.SaveState("_ReportDataSet", value); }
        }

        public static DataTable SubReportDataTable
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable"); }
            set { StateManager.SaveState("SubReportDataTable", value); }
        }

        public static DataTable SubReportDataTable1
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable1"); }
            set { StateManager.SaveState("SubReportDataTable1", value); }
        }

        public static DataTable SubReportDataTable2
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable2"); }
            set { StateManager.SaveState("SubReportDataTable2", value); }
        }

        public static DataTable SubReportDataTable3
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable3"); }
            set { StateManager.SaveState("SubReportDataTable3", value); }
        }
        public static DataTable SubReportDataTable4
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable4"); }
            set { StateManager.SaveState("SubReportDataTable4", value); }
        }
        public static DataTable SubReportDataTable5
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable5"); }
            set { StateManager.SaveState("SubReportDataTable5", value); }
        }
        public static DataTable SubReportDataTable6
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable6"); }
            set { StateManager.SaveState("SubReportDataTable6", value); }
        }
        public static DataTable SubReportDataTable7
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable7"); }
            set { StateManager.SaveState("SubReportDataTable7", value); }
        }
        public static DataTable SubReportDataTable8
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable8"); }
            set { StateManager.SaveState("SubReportDataTable8", value); }
        }
        public static DataTable SubReportDataTable9
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable9"); }
            set { StateManager.SaveState("SubReportDataTable9", value); }
        }
        public static DataTable SubReportDataTable10
        {
            get { return StateManager.GetState<DataTable>("SubReportDataTable10"); }
            set { StateManager.SaveState("SubReportDataTable10", value); }
        }

        public static bool AdminUser
        {
            get { return StateManager.GetState<bool>("IsAdminUser"); }
            set { StateManager.SaveState("IsAdminUser", value); }
        }
        public static bool ClientActive
        {
            get { return StateManager.GetState<bool>("ClientActive"); }
            set { StateManager.SaveState("ClientActive", value); }
        }
        public static string Designation
        {
            get { return StateManager.GetState<string>("Designation"); }
            set { StateManager.SaveState("Designation", value); }
        }
        public static string Client
        {
            get { return StateManager.GetState<string>("Client"); }
            set { StateManager.SaveState("Client", value); }
        }
        public static int ClientId
        {
            get { return StateManager.GetState<int>("ClientId"); }
            set { StateManager.SaveState("ClientId", value); }
        }
        public static string Role
        {
            get { return StateManager.GetState<string>("Role"); }
            set { StateManager.SaveState("Role", value); }
        }

        public static string SysDateFormat
        {
            get
            {
                if (HttpContext.Current.Application["SysDateFormat"] == null)
                    return "dd/MMM/yyyy";
                return (string)HttpContext.Current.Application["SysDateFormat"];
            }
            set
            {
                HttpContext.Current.Application["SysDateFormat"] = value;
            }
        }

        public static decimal POApprovalLimit
        {
            get
            {
                if (HttpContext.Current.Session["POApprovalLimit"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POApprovalLimit"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POApprovalLimit"] = value;
            }
        }

        public static decimal PRApprovalLimit
        {
            get
            {
                if (HttpContext.Current.Session["PRApprovalLimit"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["PRApprovalLimit"].ToString());
            }
            set
            {
                HttpContext.Current.Session["PRApprovalLimit"] = value;
            }
        }

        public static decimal POCreationLimit
        {
            get
            {
                if (HttpContext.Current.Session["POCreationLimit"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POCreationLimit"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POCreationLimit"] = value;
            }
        }

        public static decimal POPlasticPowderCreation
        {
            get
            {
                if (HttpContext.Current.Session["POPlasticPowderCreation"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POPlasticPowderCreation"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POPlasticPowderCreation"] = value;
            }
        }

        public static decimal POPlasticPowderApproval
        {
            get
            {
                if (HttpContext.Current.Session["POPlasticPowderApproval"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POPlasticPowderApproval"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POPlasticPowderApproval"] = value;
            }
        }

        public static decimal POServiceCreation
        {
            get
            {
                if (HttpContext.Current.Session["POServiceCreation"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POServiceCreation"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POServiceCreation"] = value;
            }
        }

        public static decimal POServiceApproval
        {

            get
            {
                if (HttpContext.Current.Session["POServiceApproval"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POServiceApproval"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POServiceApproval"] = value;
            }
        }

        public static decimal POLabourCreation
        {
            get
            {
                if (HttpContext.Current.Session["POLabourCreationLimit"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POLabourCreationLimit"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POLabourCreationLimit"] = value;
            }
        }

        public static decimal POLabourApproval
        {
            get
            {
                if (HttpContext.Current.Session["POLabourApprovalLimit"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POLabourApprovalLimit"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POLabourApprovalLimit"] = value;
            }
        }

        public static string POItemTypes
        {
            get
            {
                if (HttpContext.Current.Session["POItemTypes"] == null)
                    return string.Empty;
                return HttpContext.Current.Session["POItemTypes"].ToString();
            }
            set
            {
                HttpContext.Current.Session["POItemTypes"] = value;
            }
        }

        public static decimal POCapitalCreation
        {
            get
            {
                if (HttpContext.Current.Session["POCapitalCreation"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POCapitalCreation"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POCapitalCreation"] = value;
            }
        }

        public static decimal POCapitalApproval
        {
            get
            {
                if (HttpContext.Current.Session["POCapitalApproval"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POCapitalApproval"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POCapitalApproval"] = value;
            }
        }

        public static decimal POStoresSparesCreation
        {
            get
            {
                if (HttpContext.Current.Session["POStoresSparesCreation"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POStoresSparesCreation"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POStoresSparesCreation"] = value;
            }
        }

        public static decimal POStoresSparesApproval
        {
            get
            {
                if (HttpContext.Current.Session["POStoresSparesApproval"] == null)
                    return 0;
                return Util.String2Decimal(HttpContext.Current.Session["POStoresSparesApproval"].ToString());
            }
            set
            {
                HttpContext.Current.Session["POStoresSparesApproval"] = value;
            }
        }

        public static DataTable SearchField
        {
            get
            {
                return (DataTable)HttpContext.Current.Application["_SearchField"];
            }
            set
            {
                HttpContext.Current.Application["_SearchField"] = value;
            }
        }

        public static DataTable PermittedIPAddress
        {
            get
            {
                return (DataTable)HttpContext.Current.Application["PermittedIPAddress"];
            }
            set
            {
                HttpContext.Current.Application["PermittedIPAddress"] = value;
            }
        }

        public static string ProcedureName
        {
            //get { return StateManager.GetState<string>("ProcedureName"); }

            get
            {
                if (StateManager.Exist("ProcedureName") == false)
                {
                    return string.Empty;
                }
                return StateManager.GetState<string>("ProcedureName");
            }

            set { StateManager.SaveState("ProcedureName", value); }
        }
        public static string SubReportProcedureName
        {
            get
            {
                if (StateManager.Exist("SubReportProcedureName") == false)
                {
                    return string.Empty;
                }
                return StateManager.GetState<string>("SubReportProcedureName");
            }
            set { StateManager.SaveState("SubReportProcedureName", value); }
        }
        public static bool SuperAdminUser
        {
            get { return StateManager.GetState<bool>("SuperAdminUser"); }
            set { StateManager.SaveState("SuperAdminUser", value); }
        }
        public static string UserPic
        {
            get
            {
                if (StateManager.Exist("UserPic") == false)
                {
                    return string.Empty;
                }
                return StateManager.GetState<string>("UserPic");
            }
            set { StateManager.SaveState("UserPic", value); }
        }
        
    }

}

public class ClsResponseMsgWithData
{
    public int messageID
    {
        get { return StateManager.GetState<int>("_messageID"); }
        set { StateManager.SaveState("_messageID", value); }
    }
    public string message
    {
        get { return StateManager.GetState<string>("_message"); }
        set { StateManager.SaveState("_message", value); }
    }
    public int NewId
    {
        get { return StateManager.GetState<int>("_NewId"); }
        set { StateManager.SaveState("_NewId", value); }
    }

    public DataTable retdt
    {
        get
        {
            if (StateManager.Exist("_retdt") == false)
            {
                StateManager.SaveState("_retdt", new DataTable());
            }
            return StateManager.GetState<DataTable>("_retdt");

        }
        set { StateManager.SaveState("_retdt", value); }
    }
    public DataSet retds
    {
        get
        {
            if (StateManager.Exist("_retds") == false)
            {
                StateManager.SaveState("_retds", new DataSet());
            }
            return StateManager.GetState<DataSet>("_retds");

        }
        set { StateManager.SaveState("_retds", value); }
    }
}
public class ApiResponse
{
    public object data { get; set; }
    public int statusID { get; set; }
    public string status { get; set; }
    // Add other properties as needed
}
public class DataItem
{
    public int ErrorId { get; set; }
    public int ErrorId1 { get; set; }
    public string ErrorMsg { get; set; }
}



