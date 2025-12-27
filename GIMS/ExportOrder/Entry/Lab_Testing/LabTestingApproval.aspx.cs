using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Forms_Employee_RequestApproval : System.Web.UI.Page
{
    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string User = "";

        if (Session["LoginName"] != null)
            User = Session["LoginName"].ToString();

        DataTable dtt = ggService.GetPermissions("LABTESTING", User);

        int CompletePer = 0;
        int ALLPer = 0;
        int InternalPer = 0;
        int ExternalPer = 0;

        DataView DVInternal = new DataView();
        DVInternal = dtt.DefaultView;
        DVInternal.RowFilter = "PermissionName = 'INTERNAL' ";
        if (DVInternal.Count > 0)
        {
            InternalPer = 1;
        }

        DataView DVExternal = new DataView();
        DVExternal = dtt.DefaultView;
        DVExternal.RowFilter = "PermissionName = 'EXTERNAL' ";
        if (DVExternal.Count > 0)
        {
            ExternalPer = 1;
        }

        DataView DVComple = new DataView();
        DVComple = dtt.DefaultView;
        DVComple.RowFilter = "PermissionName = 'COMPLETE' ";

        if (DVComple.Count > 0)
        {
            CompletePer = 1;
        }
        DataView DVALL = dtt.DefaultView;
        DVALL.RowFilter = "PermissionName = 'ALL' ";

        if (DVALL.Count > 0)
        {
            ALLPer = 1;
        }



        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "LoadEventCalling('" + User + "','" + CompletePer +
            "','" + ALLPer + "','" + InternalPer + "','" + ExternalPer + "');", true);


    }
    #region Approval ::BindGrid
    [WebMethod]
    public static List<Dictionary<string, object>> BindData(string Status, string FromDate, string ToDate, string CompID, string User, string EmpCode, string InternalPer, string ExternalPer)
    {
        DataTable dt = null;

        string str = " OL_SPBindLabTestingApprval '" + Status + "','" + FromDate + "','" + ToDate + "','" + InternalPer + "','" + ExternalPer + "'";


        //string str = " Select N_CompCode, RequestNo,RequestDt,Buyer,StyleDetails Style,Brand,Vendor,TypeofTesting ";
        //str += " ,SampleType,SubmittedBy ,Status,isnull(CloseRemark,'') CloseRemark,CompCode, ExpectedDate";
        //str += " ,isnull(AcceptRequest,'N') AcceptRequest,isnull(SampleStatus,'Pending') SampleStatus,FileName1,convert(varchar(15), CloseDate,106) CloseDate  ";
        //str += " from View_LabTesting ";
        //str += " where 1=1";

        //if (Status.Trim().ToUpper() == "ACCEPTENCEPENDING")
        //{
        //    str += " and isnull(AcceptRequest,'N') ='N' ";
        //}
        //if (Status.Trim().ToUpper() == "FABRICPENDING")
        //{
        //    str += " and isnull(AcceptRequest,'N') ='Y'  and isnull(SampleStatus,'Pending')='Pending'";
        //}

        //if (Status.Trim().ToUpper() == "REPORTPENDING")
        //{
        //    str += " and isnull(AcceptRequest,'N') ='Y'  and isnull(SampleStatus,'Pending')='Received' and Status<>'Complete'";
        //}

        //if (Status.Trim().ToUpper() == "HOLD")
        //{
        //    str += " and and Status=='Hold'";
        //}
        //if (Status.Trim().ToUpper() == "COMPLETE")
        //    str += " and convert(date, CloseDate,106)  between '" + FromDate + "' and '" + ToDate + "'  ";

        //str += "  Order by Compcode,RequestDt ";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];


        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #region "Save"::"Employee Details"
    [WebMethod]
    public static string ApprovedRecord(CommonData[] LabTesting, string CompID, string User, string InternalPer, string ExternalPer)
    {
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;

        ip = addr[1].ToString();

        string str = "";
        int Ret = 0;
        if (InternalPer == "1")
        {
            foreach (CommonData Testing in LabTesting.ToList())
            {
                str = "update  TblLabTesting set Status='" + Testing.Status + "'";

                if (Testing.Status.ToUpper() != "PENDING" && Testing.Status.ToUpper() != "HOLD")
                {
                    str += ",CloseRemark='" + Testing.CloseRemark + "',CloseBY='" + User + "'";
                    str += " ,CloseDate=getdate() ";
                }
                str += ",ExpectedDate=" + (Testing.ExpectedDate == "" ? "null" : "'" + Testing.ExpectedDate + "'") + "  ";
                if (Testing.AcceptRequest == "Y")
                {
                    str += ",AcceptDate=case when AcceptDate is null then getdate() else AcceptDate end ";
                }
                str += ",AcceptRequest='" + Testing.AcceptRequest + "',SampleStatus='" + Testing.SampleStatus + "',FileName1='" + Testing.FileName1 + "'";
                str += " where RequestNo='" + Testing.RequestNo + "'  ";

                Ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

            }
        }
        else if (ExternalPer == "1")
        {

            foreach (CommonData Testing in LabTesting.ToList())
            {
                str = "update  ol_tblTestRequest set Status='" + Testing.Status + "'";

                if (Testing.Status.ToUpper() != "PENDING" && Testing.Status.ToUpper() != "HOLD")
                {
                    str += ",CloseRemark='" + Testing.CloseRemark + "',CloseBY='" + User + "'";
                    str += " ,CloseDate=getdate() ";
                }
                str += ",ExpectedDate=" + (Testing.ExpectedDate == "" ? "null" : "'" + Testing.ExpectedDate + "'") + "  ";
                if (Testing.AcceptRequest == "Y")
                {
                    str += ",AcceptDate=case when AcceptDate is null then getdate() else AcceptDate end ";
                }
                str += ",AcceptRequest='" + Testing.AcceptRequest + "',SampleStatus='" + Testing.SampleStatus + "',FileName1='" + Testing.FileName1 + "'";
                str += " where Request_No='" + Testing.RequestNo + "'  ";

                Ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

            }
        }
        return Ret.ToString();
    }

    public class CommonData
    {
        public string CloseRemark { get; set; }
        public string Status { get; set; }
        public string RequestNo { get; set; }
        public string ExpectedDate { get; set; }
        public string AcceptRequest { get; set; }
        public string SampleStatus { get; set; }
        public string FileName1 { get; set; }

    }
    #endregion

}