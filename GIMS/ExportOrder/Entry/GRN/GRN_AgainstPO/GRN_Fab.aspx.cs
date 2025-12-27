using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
//using System.Windows.Forms;


public partial class ExportOrder_Entry_GRN_GRN_Fab : System.Web.UI.Page
{
    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
        string MatType = "";
        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string GRNType = "PO";
        string UserId = "0";
        string Knits_Flag = "N";
        string DelPer = "0", PrintPer = "0", SavePer = "0", RatePer = "1", BreakGRNPer = "0";

        if (Request.QueryString["MatType"] != null)
            MatType = Request.QueryString["MatType"].ToString();
        if (Request.QueryString["GRNType"] != null)
            GRNType = Request.QueryString["GRNType"].ToString();

        if (Request.QueryString["Knits_Flag"] != null)
            Knits_Flag = Request.QueryString["Knits_Flag"].ToString();


        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        UserId = Session["UID"].ToString();

        DataTable dtt = new DataTable();

        dtt = ggService.GetPermissions("GRN", Username);
        DataView DVGRNFab = new DataView();
        DVGRNFab = dtt.DefaultView;
        DVGRNFab.RowFilter = "PermissionName = 'FAB_DEL' ";
        if (DVGRNFab.Count > 0)
        {
            DelPer = "1";
        }

        DataView DVGRNFabPrint = dtt.DefaultView;
        DVGRNFabPrint.RowFilter = "PermissionName = 'FAB_PRINT' ";
        if (DVGRNFabPrint.Count > 0)
        {
            PrintPer = "1";
        }

        DataView DVGRNFabSave = dtt.DefaultView;
        DVGRNFabSave.RowFilter = "PermissionName = 'FAB_SAVE' ";
        if (DVGRNFabSave.Count > 0)
        {
            SavePer = "1";
        }

        DataView DVGRNFabRate = dtt.DefaultView;
        DVGRNFabRate.RowFilter = "PermissionName = 'FAB_RATE' ";
        if (DVGRNFabRate.Count > 0)
        {
            RatePer = "1";
        }

        DataView DVBreakGRN = dtt.DefaultView;
        DVBreakGRN.RowFilter = "PermissionName = 'BREAKGRNFAB'";
        if (DVBreakGRN.Count > 0)
        {
            BreakGRNPer = "1";
        }

        string PendingIssueCheckAcc = "N";
        string str = "Select top 1 PendingIssueCheckAcc from stylecheck where CompCode ='" + CompCode + "' ";
        PendingIssueCheckAcc = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();


        var ApiPort = "http://localhost:50229/api/";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        string ActualDate = RetActualDate(DateTime.Now.ToString("dd-MMM-yyyy"));

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + MatType + "','" + Company + "','" + Factory + "','" + Username + "','" + Compname + "','" + GRNType + "','" + UserId +
          "','" + Knits_Flag + "','" + DelPer + "','" + ActualDate + "','" + PrintPer + "','" + SavePer +
          "','" + RatePer + "','" + BreakGRNPer + "','" + ApiPort + "','" + PendingIssueCheckAcc + "');", true);

        //  GRNMailSend("RC72", "P1901-86-I-W-0017", "09-Jan-2019", "YOGESH");
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] GetEntryMinMaxDate(string Grn_Date)
    {
        List<CCommonClass> details = new List<CCommonClass>();

        CCommonClass Common = new CCommonClass();
        DateTime MinDate = Convert.ToDateTime(Grn_Date).AddDays(-30);
        DateTime MaxDate = Convert.ToDateTime(Grn_Date).AddDays(10);

        MaxDate = DateTime.Now < MaxDate ? DateTime.Now : MaxDate;

        Common.DataId = MinDate.ToString("yyyy-MM-dd");
        Common.DataValue = MaxDate.ToString("yyyy-MM-dd");

        details.Add(Common);

        return details.ToArray();
    }

    #region Generate GRN NO
    [WebMethod]
    public static string GenerateGrnNo(string Process, string PurchaseType, string Compcode, string PartyId, string PurchaseStatus, string MatType, string Date, string Knits_Flag)
    {

        string str = String.Empty;
        string NewGrnNo = String.Empty;
        str = "Select dbo.ol_GenrateGRN_NoN('" + Process + "','" + Compcode + "','" + MatType + "','" + Knits_Flag + "','" + Date + "','" + PartyId + "')";
        NewGrnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewGrnNo;

    }
    #endregion
    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindParty(string Compcode, string Status, string Mattype, string GRNType, string FabricType, string Sample, string Billable
        , string WidthWise, string PurchaseType, string Knits_Flag, string RecvdAgainst, string PO_No)
    {
        string Search = "";
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //string strbind = "";
            //strbind = "OL_SPBindAllGRNDropDown '" + Mattype + "','0', '" + Compcode + "','" + Status + "','" + FabricType + "'";
            //strbind += " ,'" + Sample + "','" + Billable + "','" + WidthWise + "',0,'" + PurchaseType + "','" + Knits_Flag + "','" + RecvdAgainst + "','" + GRNType + "' ";

            string strbind = "";
            strbind = "OL_SPBindAllGRNDropDown'" + Mattype + "','0', '" + Compcode + "','" + Status + "','" + FabricType + "'";
            strbind += " ,'" + Sample + "','" + Billable + "','" + WidthWise + "',0,'" + PurchaseType + "','" + Knits_Flag + "'";
            strbind += " ,'" + RecvdAgainst + "','" + GRNType + "' ,'" + PO_No + "'";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                CParty Party = new CParty();
                Party.DataId = "0";
                Party.DataValue = " ";
                details.Add(Party);

                foreach (DataRow dtrow in dt.Rows)
                {
                    Party = new CParty();
                    Party.DataId = dtrow["DataId"].ToString();
                    Party.DataValue = dtrow["DataValue"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindBill_In(string Compcode, string Status, string Mattype, string GRNType, string FabricType, string Sample, string Billable
        , string WidthWise, string PurchaseType, string Knits_Flag, string RecvdAgainst, string PO_No)
    {
        string Search = "";
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            strbind = "OL_SPBindAllGRNDropDown '" + Mattype + "','0', '" + Compcode + "','" + Status + "','" + FabricType + "'";
            strbind += " ,'" + Sample + "','" + Billable + "','" + WidthWise + "',3,'" + PurchaseType + "','" + Knits_Flag + "'";
            strbind += " ,'" + RecvdAgainst + "','" + GRNType + "' ,'" + PO_No + "'";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                CParty Party = new CParty();
                Party.DataId = "0";
                Party.DataValue = " ";
                details.Add(Party);

                foreach (DataRow dtrow in dt.Rows)
                {
                    Party = new CParty();
                    Party.DataId = dtrow["DataId"].ToString();
                    Party.DataValue = dtrow["DataValue"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }

    public class CParty
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind All Po Nos
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindPO_Nos(string CompCode, string Status, string FabricType, string GRNType, string Mattype, string Mode, string PartyId, string PurchaseType, string Knits_Flag, string RecvdAgainst, string PO_No)
    {
        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "OL_SPBindAllGRNDropDown '" + Mattype + "','" + PartyId + "', '" + CompCode + "','" + Status + "','" + FabricType + "','0','0','0',1,'" + PurchaseType + "' ";
            str += ",'" + Knits_Flag + "','" + RecvdAgainst + "','" + GRNType + "','" + PO_No + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass CMaster = new CCommonClass();
                    CMaster.DataId = dtrow["PO_No"].ToString();
                    CMaster.DataValue = dtrow["PO_No"].ToString();
                    CMaster.VendorAddress = dtrow["VendorAddress"].ToString();
                    details.Add(CMaster);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Po Coordinator
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCordinator[] BindPOCordinator(string MatType, string PoCoordiantor, string Compcode, string PurchaseType)
    {
        DataTable dt = new DataTable();
        List<CCordinator> details = new List<CCordinator>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //  string strbind = "OL_SP_FabricPOCordinator '" + UserId + "','" + MatType + "'";

            string strbind = "OL_SP_FabricPOCordinator '" + MatType + "','" + PoCoordiantor + "','" + Compcode + "','" + PurchaseType + "'";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCordinator Cordinator = new CCordinator();
                    Cordinator.id = dtrow["DataId"].ToString();
                    Cordinator.UserName = dtrow["DataValue"].ToString();

                    details.Add(Cordinator);
                }
            }
        }
        return details.ToArray();
    }
    public class CCordinator
    {
        public string id { get; set; }
        public string UserName { get; set; }
    }
    #endregion
    #region Bind Both Normal & Editable GRN against PO Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string CompCode, string PO_Nos, string Knits_Flag, string MatType,
        string GRN_No, string GroupType, string RecvdAgainst, string GRNType, string ChkWithoutBalOpen, string PurchaseStatus,
        string WidthWise, string PurchaseType
        )
    {

        DataTable dt = null;
        string str = "";
        if (GRN_No == "")
        {
            str = "OL_BindGrnAgainstPO '" + CompCode + "','" + MatType + "','" + PO_Nos.Trim() + "','" + GroupType + "'";
            str += " ,'" + RecvdAgainst + "','" + ChkWithoutBalOpen + "','" + PurchaseStatus + "' ";
            str += " ,'" + WidthWise + "','" + PurchaseType + "'";
        }
        else
        {
            str = "OL_BindEditGrn '" + CompCode + "','" + MatType + "','" + GRN_No + "','" + GroupType + "'";
            str += " ,'" + RecvdAgainst + "','" + GRNType + "'";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                // if ((col.DataType == typeof(System.Decimal) || col.DataType == typeof(System.Double)) && GRN_No == "")
                //{
                //    if (dr[col] is DBNull || dr[col] == "")
                //        dr[col] = 0;

                //    if (Convert.ToDecimal(dr[col]) > 0)
                //        row.Add(col.ColumnName, Convert.ToDecimal(dr[col]).ToString("####.00"));
                //    else
                //        row.Add(col.ColumnName, Convert.ToDecimal(dr[col]).ToString("00.00"));
                //}
                //else
                //{
                row.Add(col.ColumnName, dr[col]);
                //}
            }
            rows.Add(row);
        }
        CommanClass o = new CommanClass();
        o.CheckStatusT();
        return rows;
    }
    #endregion
    #region Bind Currency
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Currency[] BindCurrency()
    {

        DataTable dt = new DataTable();
        List<Currency> details = new List<Currency>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from (Select  '- Select -' as 'Currency' Union  select distinct Currency from COUNTRY where Currency <>'' ) p Order by Currency asc").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Currency CurrencyDetail = new Currency();
            CurrencyDetail.CurrencyName = dtrow["Currency"].ToString();
            details.Add(CurrencyDetail);
        }


        return details.ToArray();
    }
    public class Currency
    {

        public string CurrencyName { get; set; }
    }
    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";

        if (HttpContext.Current.Session["CompanyID"] == null || HttpContext.Current.Session["PrmisesID"] == null || HttpContext.Current.Session["LoginName"] == null || HttpContext.Current.Session["CookieConnection"] == null)
        {
            retVal = "0";
        }

        else if (HttpContext.Current.Session.Count == 0)
        {
            retVal = "0";
        }

        else if (HttpContext.Current.Session.Count > 0)
        {
            retVal = "1";
        }

        return retVal;

    }
    #endregion
    #region Bind extra Reason
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindExtraReason()
    {
        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {


            string strbind = "Select ID,Extra_Reason from Extra_Reason";
            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass CommonClass = new CCommonClass();
                    CommonClass.DataId = dtrow["ID"].ToString();
                    CommonClass.DataValue = dtrow["Extra_Reason"].ToString();

                    details.Add(CommonClass);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Set Dynamic Round
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string RoundNumber(decimal number, int precision)
    {
        //Double XX = Math.Round(float.Parse(number), 2, MidpointRounding.AwayFromZero);

        //return XX.ToString();

        decimal factor = Convert.ToDecimal(Math.Pow(10, precision));
        int sign = Math.Sign(number);
        return (Decimal.Truncate(number * factor + 0.5m * sign) / factor).ToString();

    }

    #endregion
    #region Bind GST Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindGSTPer()
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "Select PerType DataId,PerType DataValue from Tax_Per where TAXTYPE='GST'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CommonClass Common = new CommonClass();
                    Common.DataId = dtrow["DataId"].ToString();
                    Common.DataValue = dtrow["Datavalue"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }
    public class CommonClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind Fabric All Common DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDDL[] BindCommonDropDown(string Bind, string Fabric, string FabricType, string Buyer, string style, string Quality)
    {
        DataTable dt = new DataTable();
        List<CCommonDDDL> details = new List<CCommonDDDL>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "OL_SPBindGRNFabDropDown '" + Bind + "','" + Fabric + "','" + FabricType + "','" + Buyer + "','" + style + "','" + Quality + "'";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonDDDL CommonDDL = new CCommonDDDL();
                    CommonDDL.Dataid = dtrow["DataId"].ToString();
                    CommonDDL.DataValue = dtrow["Datavalue"].ToString();
                    CommonDDL.Title = dtrow["Title"].ToString();

                    details.Add(CommonDDL);
                }
            }
        }
        return details.ToArray();
    }
    public class CCommonDDDL
    {
        public string Dataid { get; set; }
        public string DataValue { get; set; }
        public string Title { get; set; }
    }
    #endregion
    #region Bind IGST BreakUp
    [WebMethod]
    public static List<Dictionary<string, object>> BindIGSTBreakup(string Grn_No)
    {

        string str = "";
        //  Grn_No = "P1709-08-E-W-0174";

        DataTable dt = new DataTable();
        if (Grn_No == "")
        {
            dt.Clear();
            dt.Columns.Add("TaxableValue");
            dt.Columns.Add("IGST_per");
            dt.Columns.Add("IGST_Amount");


            for (int i = 0; i < 10; i++)
            {
                DataRow _Sanjay = dt.NewRow();
                _Sanjay["TaxableValue"] = "0";
                _Sanjay["IGST_per"] = "0";
                _Sanjay["IGST_Amount"] = "0";

                dt.Rows.Add(_Sanjay);
            }
        }
        else
        {
            str = "Select * from Grn_Fab_Gst  where Grn_no='" + Grn_No + "' Order by id";

            str = " SELECT  a.Id,a.Grn_no,a.CompCode,a.TaxableValue,a.IGST_per,a.IGST_Amount,a.InvoiceNo,1 Sort ";
            str += "  FROM Grn_Fab_Gst a";
            str += "  where a.Grn_no='" + Grn_No + "'";
            str += " Union ";
            str += " SELECT TOp (select 10-Count(*) FROM Grn_Fab_Gst a where a.Grn_no='" + Grn_No + "')";
            str += " Id,Grn_no,CompCode,0,0,0,'',2 Sort			";
            str += " FROM Grn_Fab_Gst ";
            str += " Order by Sort,Id  ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        }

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
    #region Bind Port Type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPOrtType[] BindPortType()
    {

        DataTable dt = new DataTable();
        List<CPOrtType> details = new List<CPOrtType>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "select * from Port_type order by Port_type").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CPOrtType CPOrtTypeDetail = new CPOrtType();
            CPOrtTypeDetail.Id = dtrow["Id"].ToString();
            CPOrtTypeDetail.Port_Type = dtrow["Port_Type"].ToString();
            details.Add(CPOrtTypeDetail);
        }


        return details.ToArray();
    }
    public class CPOrtType
    {
        public string Id { get; set; }
        public string Port_Type { get; set; }
    }
    #endregion
    #region Validate Grn Date
    [WebMethod]
    // [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ValidateGrndate(string PONos, string Grndate, string MatType, string Compcode)
    {

        string str = string.Empty;
        string retVal = "1";
        string PoDate = "0";

        DataTable dt = new DataTable();

        //str = "   Select Convert(varchar,min(PF.Po_date),106) Pdate  from po_fab PF ";
        //str += "   where PF.po_no in (Select item from dbo.split('" + PONos + "',','))  ";
        //str += "  And PF.Po_date  >  '" + Grndate + "' ";
        //str += "  and (case when isnull(PF.Delv_At,'')='' then  PF.Compcode else PF.Delv_At End)='" + Compcode + "'";

        str = "   Select PF.po_no,Po_date into #POFAB  from po_fab PF ";
        str += "   where PF.po_no in (Select item from dbo.split('" + PONos + "',','))  ";
        str += "  And PF.Po_date  >  '" + Grndate + "' and PF.po_no not in ('PL22-21798','PL22-21797','PL22-21796','PL22-21802','PL22-21795','PI22-21798','PI22-21797','PI22-21796','PI22-21802','PI22-21795') ";
        str += "  and (case when isnull(PF.Delv_At,'')='' then  PF.Compcode else PF.Delv_At End)='" + Compcode + "'";


        str += "    SELECT Convert(varchar,min(Po_date),106) Pdate ";
        str += "   , STUFF( ";
        str += "   (SELECT ',' + po_NO ";
        str += "   FROM #POFAB t1 ";
        str += "   Group BY 	po_NO		 ";
        str += "   FOR XML PATH ('')";
        str += "   )";
        str += "  , 1, 1, '') po_NOS from #POFAB t2";



        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
        {
            PoDate = dt.Rows[0][0].ToString() + " - ( " + dt.Rows[0][1].ToString() + " )";
        }
        else
        {
            PoDate = "";
        }


        return PoDate;
    }
    #endregion
    #region Bind:Bind Edit GRN
    [WebMethod]
    public static List<Dictionary<string, object>> BindSearchGRN(string Compcode, string UserId, string GRNNo, string Bind
        , string MatType, string StyleNo, string FabricTypeEdit, string PurchaseTypeEdit, string PurchaseStatusEdit, string RecvdAgainstEdit, string GRNType)
    {
        DataTable dt = new DataTable();
        string str = "OL_SPBindSearchGRN '" + UserId + "','" + GRNNo.Trim() + "','" + StyleNo + "'";
        str += ",'" + FabricTypeEdit + "','" + PurchaseTypeEdit + "','" + PurchaseStatusEdit + "','" + RecvdAgainstEdit + "','" + GRNType + "' ";
        str += " ,'" + Compcode + "','" + MatType + "','" + Bind + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    #region Save Goods Receiving  GridData
    [WebMethod]
    public static string SaveRecord(CMainGrid[] GridMaindata, string Grn_No, string GrnDate, string Fabrictype
        , string PurchaseType, string PurStatus, string Billable, string WidthWise, string RecvdAgainst, string Party
        , string BillIn, string Sample, string ChallanNO, string ChallanDate
        , string AllPO_No, string InvNO, string InvDate, string GateEntryNo, string GateEntryDate
        , string PartyChallanNo, string PartyChallanDate, string AuditRemarks, string UserId, string Compcode, string Mattype, string Company
        , string Factory, string Username, string Compname, string GRNType, int Mode, string ImportGSTstr, string ImportValueINUSB, string ImportExchRateB
        , string ImportValueININRB, string ImportPort, string ImportBillOfEntry, string ImportBillOfEntryDate, string ShipMode, string TransporterName
        , string ShipBillNo, string ShipBillDate, BaleDetail[] BaleDetail, string Knits_Flag, string TotalAmt, string AliasCompany

         )
    {

        General objGen = new General();
        string ret = "0";
        int Mainret = 0;
        string FinalRet = "", MsgBudLock = "";
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        string qry = " Select ISNULL(Max(TranNo),0) +1 from Grn_fab_Log";
        var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();


        using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
        {

            try
            {
                if (Mode == 0)
                    Grn_No = GenerateGrnNo(Fabrictype, PurchaseType, Compcode, Party, PurStatus, Mattype, GrnDate, Knits_Flag);

                #region Main Grid DataSaving ***************1

                qry = "Sp_GrnLog '" + Grn_No + "','" + Compcode + "','Before','GRN FAB','" + Username + "','F','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);


                string strGRN_M = "if(not exists(select * from Grn_Fab_M where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'))  ";
                strGRN_M += "  insert into Grn_Fab_M(Grn_No,CompCode)   values('" + Grn_No + "','" + Compcode + "')";

                ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strGRN_M).ToString();



                foreach (CMainGrid Mainrow in GridMaindata.ToList())
                {
                    SqlParameter[] paramsToMain = new SqlParameter[115];

                    paramsToMain[0] = new SqlParameter("@Grn_No", SqlDbType.VarChar);
                    paramsToMain[0].Value = Grn_No;

                    paramsToMain[1] = new SqlParameter("@GrnDate", SqlDbType.VarChar);
                    paramsToMain[1].Value = GrnDate;

                    paramsToMain[2] = new SqlParameter("@Fabrictype", SqlDbType.VarChar);
                    paramsToMain[2].Value = Fabrictype;

                    paramsToMain[3] = new SqlParameter("@PurchaseType", SqlDbType.Int);
                    paramsToMain[3].Value = PurchaseType;

                    paramsToMain[4] = new SqlParameter("@PurStatus", SqlDbType.VarChar);
                    paramsToMain[4].Value = PurStatus;

                    paramsToMain[5] = new SqlParameter("@Billable", SqlDbType.Char);
                    paramsToMain[5].Value = (Billable == "0" ? "N" : "Y");

                    paramsToMain[6] = new SqlParameter("@WidthWise", SqlDbType.Int);
                    paramsToMain[6].Value = WidthWise;

                    paramsToMain[7] = new SqlParameter("@RecvdAgainst", SqlDbType.VarChar);
                    paramsToMain[7].Value = RecvdAgainst;

                    paramsToMain[8] = new SqlParameter("@Party", SqlDbType.Int);
                    paramsToMain[8].Value = Party;

                    paramsToMain[9] = new SqlParameter("@BillIn", SqlDbType.Int);
                    paramsToMain[9].Value = BillIn;

                    paramsToMain[10] = new SqlParameter("@Sample", SqlDbType.VarChar);
                    paramsToMain[10].Value = Sample;

                    paramsToMain[11] = new SqlParameter("@ChallanNO", SqlDbType.VarChar);
                    paramsToMain[11].Value = ChallanNO;

                    paramsToMain[12] = new SqlParameter("@ChallanDate", SqlDbType.VarChar);
                    paramsToMain[12].Value = ChallanDate;

                    paramsToMain[13] = new SqlParameter("@AllPO_No", SqlDbType.VarChar);
                    paramsToMain[13].Value = AllPO_No;

                    paramsToMain[14] = new SqlParameter("@InvNO", SqlDbType.VarChar);
                    paramsToMain[14].Value = InvNO;

                    paramsToMain[15] = new SqlParameter("@InvDate", SqlDbType.VarChar);
                    paramsToMain[15].Value = InvDate;

                    paramsToMain[16] = new SqlParameter("@GateEntryNo", SqlDbType.VarChar);
                    paramsToMain[16].Value = GateEntryNo;

                    paramsToMain[17] = new SqlParameter("@GateEntryDate", SqlDbType.VarChar);
                    paramsToMain[17].Value = GateEntryDate;

                    paramsToMain[18] = new SqlParameter("@PartyChallanNo", SqlDbType.VarChar);
                    paramsToMain[18].Value = PartyChallanNo;

                    paramsToMain[19] = new SqlParameter("@PartyChallanDate", SqlDbType.VarChar);
                    paramsToMain[19].Value = PartyChallanDate;

                    paramsToMain[19] = new SqlParameter("@AuditRemarks", SqlDbType.VarChar);
                    paramsToMain[19].Value = AuditRemarks;

                    paramsToMain[20] = new SqlParameter("@UserId", SqlDbType.VarChar);
                    paramsToMain[20].Value = UserId;

                    paramsToMain[21] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                    paramsToMain[21].Value = Compcode;

                    paramsToMain[22] = new SqlParameter("@Mattype", SqlDbType.VarChar);
                    paramsToMain[22].Value = Mattype;

                    paramsToMain[23] = new SqlParameter("@Company", SqlDbType.VarChar);
                    paramsToMain[23].Value = Company;

                    paramsToMain[24] = new SqlParameter("@Factory", SqlDbType.VarChar);
                    paramsToMain[24].Value = Factory;

                    paramsToMain[25] = new SqlParameter("@Username", SqlDbType.VarChar);
                    paramsToMain[25].Value = Username;

                    paramsToMain[26] = new SqlParameter("@Compname", SqlDbType.VarChar);
                    paramsToMain[26].Value = Compname;

                    paramsToMain[27] = new SqlParameter("@GRNType", SqlDbType.VarChar);
                    paramsToMain[27].Value = GRNType;

                    paramsToMain[28] = new SqlParameter("@Mode", SqlDbType.VarChar);
                    paramsToMain[28].Value = Mode;

                    paramsToMain[29] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                    paramsToMain[29].Value = Mainrow.PO_No;

                    paramsToMain[30] = new SqlParameter("@FabricId", SqlDbType.Int);
                    paramsToMain[30].Value = Mainrow.FabricId;

                    paramsToMain[31] = new SqlParameter("@PrintId", SqlDbType.Int);
                    paramsToMain[31].Value = Mainrow.PrintId;

                    paramsToMain[32] = new SqlParameter("@ColourId", SqlDbType.Int);
                    paramsToMain[32].Value = Mainrow.ColourId;

                    paramsToMain[33] = new SqlParameter("@QualityId", SqlDbType.Int);
                    paramsToMain[33].Value = Mainrow.QualityId;

                    paramsToMain[34] = new SqlParameter("@BuyerId", SqlDbType.Int);
                    paramsToMain[34].Value = Mainrow.BuyerId;

                    paramsToMain[35] = new SqlParameter("@StyleId", SqlDbType.Int);
                    paramsToMain[35].Value = Mainrow.StyleId;

                    paramsToMain[36] = new SqlParameter("@Key_number", SqlDbType.VarChar);
                    paramsToMain[36].Value = Mainrow.Key_number;

                    paramsToMain[37] = new SqlParameter("@UniqueId", SqlDbType.VarChar);
                    paramsToMain[37].Value = Mainrow.UniqueId;

                    paramsToMain[38] = new SqlParameter("@Rate", SqlDbType.Decimal);
                    paramsToMain[38].Value = Mainrow.Rate;

                    paramsToMain[39] = new SqlParameter("@POQty", SqlDbType.Decimal);
                    paramsToMain[39].Value = (Mainrow.POQty == "" ? "0" : Mainrow.POQty);

                    paramsToMain[40] = new SqlParameter("@ExtraQty", SqlDbType.Decimal);
                    paramsToMain[40].Value = Mainrow.ExtraQty;

                    paramsToMain[41] = new SqlParameter("@TotalRequired", SqlDbType.Decimal);
                    paramsToMain[41].Value = (Mainrow.TotalRequired == "" ? "0" : Mainrow.TotalRequired);

                    paramsToMain[42] = new SqlParameter("@AlreadyRecvd", SqlDbType.Decimal);
                    paramsToMain[42].Value = Mainrow.AlreadyRecvd;

                    paramsToMain[43] = new SqlParameter("@ToBeRecvdQty", SqlDbType.Decimal);
                    paramsToMain[43].Value = Mainrow.ToBeRecvdQty;

                    paramsToMain[44] = new SqlParameter("@CurrQty", SqlDbType.Decimal);
                    paramsToMain[44].Value = Mainrow.CurrQty;

                    paramsToMain[45] = new SqlParameter("@Remark", SqlDbType.VarChar);
                    paramsToMain[45].Value = Mainrow.Remark;

                    paramsToMain[46] = new SqlParameter("@Width", SqlDbType.VarChar);
                    paramsToMain[46].Value = (Mainrow.Width == "" ? "0" : Mainrow.Width);

                    paramsToMain[47] = new SqlParameter("@ExtraReason", SqlDbType.VarChar);
                    paramsToMain[47].Value = Mainrow.ExtraReason;

                    paramsToMain[48] = new SqlParameter("@FreshQty", SqlDbType.Decimal);
                    paramsToMain[48].Value = Mainrow.FreshQty;

                    paramsToMain[49] = new SqlParameter("@FreeOfCost", SqlDbType.Decimal);
                    paramsToMain[49].Value = Mainrow.FreeOfCost;

                    paramsToMain[50] = new SqlParameter("@FreeOfCostDebitNoteno", SqlDbType.VarChar);
                    paramsToMain[50].Value = Mainrow.FreeOfCostDebitNoteno;

                    paramsToMain[51] = new SqlParameter("@FreeOfCostDebitNoteDate", SqlDbType.VarChar);
                    paramsToMain[51].Value = Mainrow.FreeOfCostDebitNoteDate;

                    paramsToMain[52] = new SqlParameter("@DebitQty", SqlDbType.Decimal);
                    paramsToMain[52].Value = Mainrow.DebitQty;

                    paramsToMain[53] = new SqlParameter("@DebitReturn", SqlDbType.VarChar);
                    paramsToMain[53].Value = Mainrow.DebitReturn;

                    paramsToMain[54] = new SqlParameter("@DebitChallanNo", SqlDbType.VarChar);
                    paramsToMain[54].Value = Mainrow.DebitChallanNo;

                    paramsToMain[55] = new SqlParameter("@DebitChallanDate", SqlDbType.VarChar);
                    paramsToMain[55].Value = Mainrow.DebitChallanDate;

                    paramsToMain[56] = new SqlParameter("@DebitNoteNo", SqlDbType.VarChar);
                    paramsToMain[56].Value = Mainrow.DebitNoteNo;

                    paramsToMain[57] = new SqlParameter("@DebitNoteDate", SqlDbType.VarChar);
                    paramsToMain[57].Value = Mainrow.DebitNoteDate;

                    paramsToMain[58] = new SqlParameter("@CutandWaste", SqlDbType.Decimal);
                    paramsToMain[58].Value = Mainrow.CutandWaste;

                    paramsToMain[59] = new SqlParameter("@CutandWasteReturn", SqlDbType.VarChar);
                    paramsToMain[59].Value = Mainrow.CutandWasteReturn;

                    paramsToMain[60] = new SqlParameter("@CutandWasteChallanNo", SqlDbType.VarChar);
                    paramsToMain[60].Value = Mainrow.CutandWasteChallanNo;

                    paramsToMain[61] = new SqlParameter("@CutandWasteChallanDate", SqlDbType.VarChar);
                    paramsToMain[61].Value = Mainrow.CutandWasteChallanDate;

                    paramsToMain[62] = new SqlParameter("@CutandWasteDebitNoteNo", SqlDbType.VarChar);
                    paramsToMain[62].Value = Mainrow.CutandWasteDebitNoteNo;

                    paramsToMain[63] = new SqlParameter("@CutandWasteDebitNoteDate", SqlDbType.VarChar);
                    paramsToMain[63].Value = Mainrow.CutandWasteDebitNoteDate;

                    paramsToMain[64] = new SqlParameter("@CheckGSTType", SqlDbType.VarChar);
                    paramsToMain[64].Value = Mainrow.CheckGSTType;

                    paramsToMain[65] = new SqlParameter("@GrossQty", SqlDbType.Decimal);
                    paramsToMain[65].Value = (Mainrow.GrossQty == "" ? "0" : Mainrow.GrossQty);

                    paramsToMain[66] = new SqlParameter("@NetQty", SqlDbType.Decimal);
                    paramsToMain[66].Value = (Mainrow.NetQty == "" ? "0" : Mainrow.NetQty);

                    paramsToMain[67] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                    paramsToMain[67].Value = Mainrow.HSNCode;

                    paramsToMain[68] = new SqlParameter("@SACCode", SqlDbType.VarChar);
                    paramsToMain[68].Value = Mainrow.SACCode;

                    paramsToMain[69] = new SqlParameter("@GSTPer", SqlDbType.Decimal);
                    paramsToMain[69].Value = (Mainrow.GSTPer == "" ? "0" : Mainrow.GSTPer);

                    paramsToMain[70] = new SqlParameter("@CurrConv", SqlDbType.VarChar);
                    paramsToMain[70].Value = (Mainrow.CurrConv == "- Select -" ? "" : Mainrow.CurrConv);

                    paramsToMain[71] = new SqlParameter("@ExeRate", SqlDbType.Decimal);
                    paramsToMain[71].Value = (Mainrow.ExeRate == "" ? "0" : Mainrow.ExeRate);

                    paramsToMain[72] = new SqlParameter("@CurrRate", SqlDbType.Decimal);
                    paramsToMain[72].Value = (Mainrow.CurrRate == "" ? "0" : Mainrow.CurrRate);

                    paramsToMain[73] = new SqlParameter("@CurrValue", SqlDbType.Decimal);
                    paramsToMain[73].Value = (Mainrow.CurrValue == "" ? "0" : Mainrow.CurrValue);

                    paramsToMain[74] = new SqlParameter("@RateINR", SqlDbType.Decimal);
                    paramsToMain[74].Value = (Mainrow.RateINR == "" ? "0" : Mainrow.RateINR);

                    paramsToMain[75] = new SqlParameter("@CGST", SqlDbType.Decimal);
                    paramsToMain[75].Value = (Mainrow.CGST == "" ? "0" : Mainrow.CGST);

                    paramsToMain[76] = new SqlParameter("@SGST", SqlDbType.Decimal);
                    paramsToMain[76].Value = (Mainrow.SGST == "" ? "0" : Mainrow.SGST);

                    paramsToMain[77] = new SqlParameter("@IGST", SqlDbType.Decimal);
                    paramsToMain[77].Value = (Mainrow.IGST == "" ? "0" : Mainrow.IGST);

                    paramsToMain[78] = new SqlParameter("@TaxablePer", SqlDbType.Decimal);
                    paramsToMain[78].Value = (Mainrow.TaxablePer == "" ? "0" : Mainrow.TaxablePer);

                    paramsToMain[79] = new SqlParameter("@OthtaxAmt", SqlDbType.Decimal);
                    paramsToMain[79].Value = (Mainrow.OthtaxAmt == "" ? "0" : Mainrow.OthtaxAmt);

                    paramsToMain[80] = new SqlParameter("@totalTaxableAmt", SqlDbType.Decimal);
                    paramsToMain[80].Value = (Mainrow.totalTaxableAmt == "" ? "0" : Mainrow.totalTaxableAmt);

                    paramsToMain[81] = new SqlParameter("@OthNonTaxableAmt", SqlDbType.Decimal);
                    paramsToMain[81].Value = (Mainrow.OthNonTaxableAmt == "" ? "0" : Mainrow.OthNonTaxableAmt);

                    paramsToMain[82] = new SqlParameter("@RoundOff", SqlDbType.Decimal);
                    paramsToMain[82].Value = (Mainrow.RoundOff == "" ? "0" : Mainrow.RoundOff);

                    paramsToMain[83] = new SqlParameter("@Discount", SqlDbType.Decimal);
                    paramsToMain[83].Value = (Mainrow.Discount == "" ? "0" : Mainrow.Discount);

                    paramsToMain[84] = new SqlParameter("@InvAmt", SqlDbType.Decimal);
                    paramsToMain[84].Value = (Mainrow.InvAmt == "" ? "0" : Mainrow.InvAmt);

                    paramsToMain[85] = new SqlParameter("@Edp_no", SqlDbType.VarChar);
                    paramsToMain[85].Value = Mainrow.Edp_no;

                    paramsToMain[86] = new SqlParameter("@Process", SqlDbType.VarChar);
                    paramsToMain[86].Value = Mainrow.Process;

                    paramsToMain[87] = new SqlParameter("@ProcessWF", SqlDbType.VarChar);
                    paramsToMain[87].Value = Mainrow.ProcessWF;

                    paramsToMain[88] = new SqlParameter("@UOMId", SqlDbType.Int);
                    paramsToMain[88].Value = Mainrow.UOMId;

                    paramsToMain[89] = new SqlParameter("@L_size", SqlDbType.VarChar);
                    paramsToMain[89].Value = Mainrow.L_size;

                    paramsToMain[90] = new SqlParameter("@Style_fab_id", SqlDbType.Int);
                    paramsToMain[90].Value = (Mainrow.Style_fab_id == "" ? "0" : Mainrow.Style_fab_id);

                    paramsToMain[91] = new SqlParameter("@Req_no", SqlDbType.VarChar);
                    paramsToMain[91].Value = Mainrow.Req_no;

                    paramsToMain[92] = new SqlParameter("@pounit", SqlDbType.VarChar);
                    paramsToMain[92].Value = Mainrow.pounit;

                    paramsToMain[93] = new SqlParameter("@PO_Id", SqlDbType.Int);
                    paramsToMain[93].Value = Mainrow.PO_Id;

                    paramsToMain[94] = new SqlParameter("@Grn_Id", SqlDbType.Int);
                    paramsToMain[94].Value = Mainrow.Grn_Id;

                    paramsToMain[95] = new SqlParameter("@WithFab", SqlDbType.VarChar);
                    paramsToMain[95].Value = Mainrow.WithFab;

                    paramsToMain[96] = new SqlParameter("@PurchaseTypeRowWise", SqlDbType.Int);
                    paramsToMain[96].Value = Mainrow.PurchaseTypeRowWise;

                    paramsToMain[97] = new SqlParameter("@DelFlag", SqlDbType.Int);
                    paramsToMain[97].Value = Mainrow.DelFlag;

                    paramsToMain[98] = new SqlParameter("@ShipMode", SqlDbType.VarChar);
                    paramsToMain[98].Value = ShipMode;

                    paramsToMain[99] = new SqlParameter("@TransporterName", SqlDbType.VarChar);
                    paramsToMain[99].Value = TransporterName;

                    paramsToMain[100] = new SqlParameter("@ShipBillNo", SqlDbType.VarChar);
                    paramsToMain[100].Value = ShipBillNo;

                    paramsToMain[101] = new SqlParameter("@ShipBillDate", SqlDbType.VarChar);
                    paramsToMain[101].Value = ShipBillDate;

                    paramsToMain[102] = new SqlParameter("@ImportValueINUSB", SqlDbType.Decimal);
                    paramsToMain[102].Value = (ImportValueINUSB.Trim() == "" ? "0" : ImportValueINUSB);

                    paramsToMain[103] = new SqlParameter("@ImportExchRateB", SqlDbType.Decimal);
                    paramsToMain[103].Value = (ImportExchRateB.Trim() == "" ? "0" : ImportExchRateB);

                    paramsToMain[104] = new SqlParameter("@ImportValueININRB", SqlDbType.Decimal);
                    paramsToMain[104].Value = Math.Round(float.Parse(ImportValueININRB.Trim() == "" ? "0" : ImportValueININRB), 3);

                    paramsToMain[105] = new SqlParameter("@ImportPort", SqlDbType.VarChar);
                    paramsToMain[105].Value = ImportPort;

                    paramsToMain[106] = new SqlParameter("@ImportBillOfEntry", SqlDbType.VarChar);
                    paramsToMain[106].Value = ImportBillOfEntry;

                    paramsToMain[107] = new SqlParameter("@ImportBillOfEntryDate", SqlDbType.VarChar);
                    paramsToMain[107].Value = ImportBillOfEntryDate;

                    paramsToMain[108] = new SqlParameter("@Emb_type", SqlDbType.Int);
                    paramsToMain[108].Value = (Mainrow.Emb_type == "" ? "0" : Mainrow.Emb_type);

                    paramsToMain[109] = new SqlParameter("@Shrink_Per", SqlDbType.Decimal);
                    paramsToMain[109].Value = (Mainrow.Shrink_Per == "" ? "0" : Mainrow.Shrink_Per);

                    paramsToMain[110] = new SqlParameter("@Knits_Flag", SqlDbType.VarChar);
                    paramsToMain[110].Value = Knits_Flag;

                    paramsToMain[111] = new SqlParameter("@TCS_per", SqlDbType.VarChar);
                    paramsToMain[111].Value = Mainrow.TCS_per;

                    paramsToMain[112] = new SqlParameter("@TCS_Value", SqlDbType.VarChar);
                    paramsToMain[112].Value = Mainrow.TCS_Value;

                    paramsToMain[113] = new SqlParameter("@TotalAmt", SqlDbType.Float);
                    paramsToMain[113].Value = TotalAmt;

                    paramsToMain[114] = new SqlParameter("@AliasCompany", SqlDbType.Float);
                    paramsToMain[114].Value = AliasCompany;

                    //paramsToMain[115] = new SqlParameter("@A_TaxableValue", SqlDbType.VarChar);
                    //paramsToMain[115].Value = Mainrow.A_TaxableValue;

                    //paramsToMain[116] = new SqlParameter("@A_IGST_Per", SqlDbType.VarChar);
                    //paramsToMain[116].Value = Mainrow.A_IGST_Per;

                    //paramsToMain[117] = new SqlParameter("@A_IGST_Amount", SqlDbType.VarChar);
                    //paramsToMain[117].Value = Mainrow.A_IGST_Amount;

                    Mainret += int.Parse(SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "Ol_SPCreateGRN_Fab", paramsToMain).ToString());


                    #region GST Detail Entry

                    string strDelGST = "if(exists(select * from GRN_FAB_GST where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'))   Begin";
                    strDelGST += "  Delete GRN_FAB_GST where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'  End";
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelGST).ToString();

                    string[] ItemsRows = (ImportGSTstr).Split('$');

                    for (int row = 0; row < ItemsRows.Length; row++)
                    {
                        if (ItemsRows[row] != "")
                        {
                            string[] ItemsCol = ItemsRows[row].Split('#');

                            float TaxableValue = float.Parse(ItemsCol[0].ToString());
                            float IGST_per = float.Parse(ItemsCol[1].ToString());
                            float IGST_Amount = float.Parse(ItemsCol[2].ToString());

                            string strImportGST = "insert into GRN_FAB_GST (Grn_no,CompCode,TaxableValue,IGST_per,IGST_Amount,InvoiceNo)";
                            strImportGST += " values('" + Grn_No + "','" + Compcode + "','" + TaxableValue + "' ,'" + IGST_per + "','" + IGST_Amount + "','" + InvNO + "' ) ";

                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strImportGST).ToString();
                        }
                    }
                    #endregion
                }

                #endregion

                trans.Commit();
                CommanClass o = new CommanClass();
                o.CheckStatusT();
            }
            catch(Exception e)
            {
                trans.Rollback();
            }
            finally
            {
                conn.Close();
            }
        }

        FinalRet = Mainret.ToString(); ;
        if (Mainret == 0)
            FinalRet = "DELETED";


        try
        {
            //#region Bale Entry
            //try
            //{

            //    string strDelBale = "Delete from  Bale_Detail  where Grn_no='" + Grn_No + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelBale).ToString();

            //    foreach (BaleDetail Balerow in BaleDetail.ToList())
            //    {

            //        if (Balerow.Bale_No != "" && Balerow.Bale_No != "0")
            //        {

            //            string strBale = " insert into Bale_detail(grn_id,Role_No,bale_no,quantity,bale_pass_qty,bale_rej_qty, ";
            //            strBale += " bale_uni_qty,Width,grn_no,code,Fabric,[Print],Colour,quality,unit,Yardqty,layerlength,shortage,CompCode,Npo_no,UnitId) ";

            //            strBale += " values(NULL,'" + Balerow.Role_No + "','" + Balerow.Bale_No + "','" + Balerow.Quantity + "','" + Balerow.Passed_Qty + "','" + Balerow.Rejected_Qty + "'";
            //            strBale += " ,'" + Balerow.Un_InspectedQty + "','0','" + Grn_No + "','0','" + GridMaindata[0].FabricId + "'";
            //            strBale += " ,'0','0','" + GridMaindata[0].QualityId + "',NULL,0,0,0,'" + Compcode + "',NULL,NULL)";

            //            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strBale).ToString();
            //        }
            //    }
            //}
            //catch { }

            //#endregion
            #region Calculate GST
            string StrGST = "sp_Calculate_GRN_GST 'F','" + Compcode + "','" + Grn_No + "' ";
            string retGST = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrGST).ToString();
            #endregion
            #region Debit Status Updation
            try
            {
                string StrDebit = "OL_SPDebitStatusUpdate '" + Grn_No + "','" + Compcode + "','F' ";
                string retDebit = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrDebit).ToString();
            }
            catch { }
            #endregion
            #region Lock Extra Qty
            try
            {
                string StrExtraLock = "OL_SPLockExtrQtyGrn '" + Grn_No + "','" + Compcode + "','F' ";
                string retExtralock = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrExtraLock).ToString();
            }
            catch
            { }
            #endregion
            #region Unlock Extra GRN
            try
            {
                string StrExtraUnLock = "OL_SPGrnUnlockExtra '" + Grn_No + "','" + Compcode + "','F' ";
                string retExtraUnlock = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrExtraUnLock).ToString();
            }
            catch { }
            #endregion
            #region Stock Rate
            try
            {
                string StrOther = "OL_SPStockRateOther '" + Grn_No + "','" + Compcode + "','F','" + RecvdAgainst + "','" + GrnDate + "','" + GrnDate + "','" + Factory + "'  ";
                StrOther += ",'" + Username + "','" + Username + "','" + Compname + "'";
                string retOther = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrOther).ToString();
            }
            catch { }
            #endregion
            #region Breakup Data FOC DEBIT Breakup Liability
            try
            {
                string StrIssBrkUp = "OL_SPBreakUpData_po 'F','" + Grn_No + "'";
                string retBrk = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrIssBrkUp).ToString();

                string StrLib = "SP_Grn_FAB_Libility_BreakUp '" + Grn_No + "'";
                string retlib = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrLib).ToString();

                if (Mode == 0)
                {

                    string StrBreak = "OL_SPGRN_BreaKup '" + Grn_No + "','" + Compcode + "'";
                    string retBreak = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrBreak).ToString();
                }
            }
            catch { }
            #endregion
            #region Delete ALl Entry if GRN No Found
            string strDelM = "if(not exists(select * from Grn_Fab where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'))   Begin";
            strDelM += "  Delete Grn_Fab_M where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'";
            strDelM += "  Delete GRN_FAB_GST where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'  ";
            strDelM += "  Delete IssueF_Breakup where GRN_NO='" + Grn_No + "' ";
           // strDelM += "  Delete Bale_detail where GRN_NO='" + Grn_No + "' ";
          //  strDelM += "  Delete from  Bale_Detail  where Grn_no='" + Grn_No + "'";
            strDelM += " End";

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelM).ToString();

            qry = "Sp_GrnLog '" + Grn_No + "','" + Compcode + "','After','GRN FAB','" + Username + "','F','" + objGen.GetUserIP() + "','" + TranNo + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

            #endregion
            #region Again  Locked PO for Exceeding Budget
            if (Mode == 0 && GRNType == "BO" && RecvdAgainst == "Purchase Order")
            {
                try
                {
                    string strLock = "";

                    strLock = " Declare @NewPono Varchar(20)='',@NewCompcode Varchar(20)='',@Count int =1";


                    strLock += " Select ROW_NUMBER() Over(Order by  (case when isnull(PO.Delv_At,'')='' then PO.CompCode ELse PO.Delv_At end) ";
                    strLock += ",PO.Po_no) RowNo, (case when isnull(PO.Delv_At,'')='' then PO.CompCode ELse PO.Delv_At end) CompCode,PO.Po_no ";
                    strLock += " into #TempPOdet ";
                    strLock += " from  PO_Fab	PO";
                    strLock += " Left Join  Grn_Fab  G  On G.Po_no=PO.Po_no  ";
                    strLock += " and G.CompCode=(case when isnull(PO.Delv_At,'')='' then PO.CompCode ELse PO.Delv_At end) ";
                    strLock += " where G.Grn_no='" + Grn_No + "' and G.CompCode='" + Compcode + "'";
                    strLock += " Group by (case when isnull(PO.Delv_At,'')='' then PO.CompCode ELse PO.Delv_At end),PO.Po_no";

                    strLock += " select @Count=count(*) from #TempPOdet";
                    strLock += " While(@Count>0)";
                    strLock += " Begin";
                    strLock += " Select @NewPono=PO_No,@NewCompcode=Compcode from #TempPOdet where RowNo=@Count";
                    strLock += "  exec  Sp_PoLock  @NewPono , @NewCompcode ,'F'";
                    strLock += " set @Count-=1";
                    strLock += " ENd";
                    MsgBudLock = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strLock).ToString();

                }
                catch { }
            }

            #endregion

            //if (Mode == 0 && Username.Trim().ToUpper() != "SUBHENDU")
            //    GRNMailSend(Compcode, Grn_No, GrnDate, Username);


        }
        catch
        {

        }

        return (FinalRet + "$" + Grn_No).ToString();
    }

    public class CMainGrid
    {

        public string PO_No { get; set; }
        public string FabricId { get; set; }
        public string PrintId { get; set; }
        public string ColourId { get; set; }
        public string QualityId { get; set; }
        public string BuyerId { get; set; }
        public string StyleId { get; set; }
        public string Key_number { get; set; }
        public string UniqueId { get; set; }
        public string Rate { get; set; }
        public string POQty { get; set; }
        public string ExtraQty { get; set; }
        public string TotalRequired { get; set; }
        public string AlreadyRecvd { get; set; }
        public string ToBeRecvdQty { get; set; }
        public string CurrQty { get; set; }
        public string Remark { get; set; }
        public string Width { get; set; }
        public string ExtraReason { get; set; }
        public string FreshQty { get; set; }
        public string FreeOfCost { get; set; }
        public string FreeOfCostDebitNoteno { get; set; }
        public string FreeOfCostDebitNoteDate { get; set; }
        public string DebitQty { get; set; }
        public string DebitReturn { get; set; }
        public string DebitChallanNo { get; set; }
        public string DebitChallanDate { get; set; }
        public string DebitNoteNo { get; set; }
        public string DebitNoteDate { get; set; }
        public string CutandWaste { get; set; }
        public string CutandWasteReturn { get; set; }
        public string CutandWasteChallanNo { get; set; }
        public string CutandWasteChallanDate { get; set; }
        public string CutandWasteDebitNoteNo { get; set; }
        public string CutandWasteDebitNoteDate { get; set; }
        public string CheckGSTType { get; set; }
        public string GrossQty { get; set; }
        public string NetQty { get; set; }
        public string HSNCode { get; set; }
        public string SACCode { get; set; }

        public string CurrConv { get; set; }
        public string ExeRate { get; set; }
        public string CurrRate { get; set; }
        public string CurrValue { get; set; }
        public string RateINR { get; set; }

        public string GSTPer { get; set; }
        public string CGST { get; set; }
        public string SGST { get; set; }
        public string IGST { get; set; }
        public string TaxablePer { get; set; }
        public string OthtaxAmt { get; set; }
        public string totalTaxableAmt { get; set; }
        public string OthNonTaxableAmt { get; set; }
        public string RoundOff { get; set; }
        public string Discount { get; set; }
        public string InvAmt { get; set; }

        public string Edp_no { get; set; }
        public string Process { get; set; }
        public string ProcessWF { get; set; }
        public string UOMId { get; set; }
        public string L_size { get; set; }
        public string Style_fab_id { get; set; }
        public string Req_no { get; set; }
        public string pounit { get; set; }
        public string PO_Id { get; set; }
        public string Grn_Id { get; set; }
        public string WithFab { get; set; }
        public string PurchaseTypeRowWise { get; set; }
        public string DelFlag { get; set; }
        public string Emb_type { get; set; }
        public string Shrink_Per { get; set; }
        public string TCS_per { get; set; }
        public string TCS_Value { get; set; }

        public string A_TaxableValue { get; set; }
        public string A_IGST_Per { get; set; }
        public string A_IGST_Amount { get; set; }

    }
    public class BaleDetail
    {
        public string Role_No { get; set; }
        public string Bale_No { get; set; }
        public string Quantity { get; set; }
        public string Passed_Qty { get; set; }
        public string Rejected_Qty { get; set; }
        public string Un_InspectedQty { get; set; }
        public string Shortage_Qty { get; set; }
    }
    #endregion SaveRecord
    #region Check PO Lock
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckReqLock(string Compcode, string PONo, string MatType, string GRNNO, string Grn_date, string Process)
    {

        string str = "";
        var AlertMsg = "";
        //str = "Ol_SPCheckPOLock_For_GRN '" + PONo + "','" + Compcode + "','" + MatType + "','" + GRNNO + "','" + Grn_date + "','" + Process + "'";
        //AlertMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return AlertMsg;
    }
    #endregion
    #region Bind Edit Grn Fields
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindEditGrnFields(string Grn_No, string Compcode)
    {
        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " Select Grn_No,po_no,Remark,Audit_remarks ";
            str += "  ,case when (case when isnull(ProcessWF,'')='' then Process  ";
            str += " Else  ";
            str += " isnull(ProcessWF,'')  ";
            str += " end ";
            str += " )<>'Grey' then 'Process' else 'Grey' end  Fabric_Type";
            str += " ,Import,status,Billable,";
            str += "Grn_ag,Vendor,Bill_in,ltrim(rtrim(isnull(Status2,''))) Status2,Challanno,convert(varchar(15),Challandt,106) Challandt, ";
            str += "Invoice_No,convert(varchar(15),Invoice_dt,106) Invoice_dt ";
            str += ",geno GateEntryNo,convert(varchar(15),GEdate,106) GateEntryDt, ";
            str += "IMP_FOB_Value,IMP_Conv_Rate,IMP_PORT,IMP_BOE,convert(varchar(15),IMP_BOE_DATE,106) IMP_BOE_DATE ,";
            str += "Ship_Mode,Transporter,SB_No,convert(varchar(15),SB_Dt,106) SB_Dt ,isnull(Width_Wise,0) Width_Wise,isnull(AliasCompany,Company) AliasCompany  ";

            str += "  into #Grn_fab  ";
            str += " from Grn_fab where Grn_no='" + Grn_No + "' ";

            str += "  Select top 1 Grn_No,Remark,Audit_remarks,Fabric_Type,Import,status,case when isnull(Billable,'N')='N' then '0' else '1' end Billable,Width_Wise , ";
            str += "  Grn_ag,Vendor,Bill_in,Status2,Challanno,Challandt ,Invoice_No,Invoice_dt,GateEntryNo,GateEntryDt, ";
            str += "  isnull(IMP_FOB_Value,0) IMP_FOB_Value,isnull(IMP_Conv_Rate,0) IMP_Conv_Rate,IMP_PORT,IMP_BOE,IMP_BOE_DATE ,";
            str += "  Ship_Mode,Transporter,SB_No,SB_Dt ,Width_Wise,AliasCompany,";

            str += "  STUFF((SELECT ','+PO_No ";
            str += "  FROM #Grn_fab T1 ";
            str += "  WHERE T1.Grn_No=T2.Grn_No ";
            str += "  Group by T1.PO_No";
            str += "  FOR XML PATH('')),1,1,'') PO_No";
            str += "  from #Grn_fab  T2 ";
            str += "  Group  by Remark,Audit_remarks,Fabric_Type,Import,[status],Billable,Width_Wise , ";
            str += "  Grn_ag,Vendor,Bill_in,Status2,Challanno,Challandt,Grn_No,Invoice_No,Invoice_dt,GateEntryNo,GateEntryDt, ";
            str += "  IMP_FOB_Value,IMP_Conv_Rate,IMP_PORT,IMP_BOE,IMP_BOE_DATE, ";
            str += "  Ship_Mode,Transporter,SB_No,SB_Dt,AliasCompany";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass Common = new CCommonClass();
                    Common.Remark = dtrow["Remark"].ToString();
                    Common.Audit_remarks = dtrow["Audit_remarks"].ToString();
                    Common.Fabric_Type = dtrow["Fabric_Type"].ToString();
                    Common.Import = dtrow["Import"].ToString();
                    Common.status = dtrow["status"].ToString();
                    Common.Billable = dtrow["Billable"].ToString();
                    Common.Width_Wise = dtrow["Width_Wise"].ToString();
                    Common.Grn_ag = dtrow["Grn_ag"].ToString().Trim();
                    Common.Vendor = dtrow["Vendor"].ToString();
                    Common.Bill_in = dtrow["Bill_in"].ToString();
                    Common.Sample = dtrow["Status2"].ToString();
                    Common.Challanno = dtrow["Challanno"].ToString();
                    Common.Challandt = dtrow["Challandt"].ToString();

                    Common.Invoice_No = dtrow["Invoice_No"].ToString();
                    Common.Invoice_dt = dtrow["Invoice_dt"].ToString();
                    Common.GateEntryNo = dtrow["GateEntryNo"].ToString();
                    Common.GateEntryDt = dtrow["GateEntryDt"].ToString();
                    Common.PO_No = dtrow["PO_No"].ToString();
                    Common.IMP_FOB_Value = dtrow["IMP_FOB_Value"].ToString();
                    Common.IMP_Conv_Rate = dtrow["IMP_Conv_Rate"].ToString();
                    Common.IMP_PORT = dtrow["IMP_PORT"].ToString();
                    Common.IMP_BOE = dtrow["IMP_BOE"].ToString();
                    Common.IMP_BOE_DATE = dtrow["IMP_BOE_DATE"].ToString();

                    Common.Ship_Mode = dtrow["Ship_Mode"].ToString();
                    Common.Transporter = dtrow["Transporter"].ToString();
                    Common.SB_No = dtrow["SB_No"].ToString();
                    Common.SB_Dt = dtrow["SB_Dt"].ToString();
                    Common.AliasCompany = dtrow["AliasCompany"].ToString();

                    details.Add(Common);
                }
            }
        }
        CommanClass o = new CommanClass();
        o.CheckStatusT();
        return details.ToArray();
    }

    #endregion
    #region Common Class
    public class CCommonClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string VendorAddress { get; set; }

        public string Remark { get; set; }
        public string Audit_remarks { get; set; }
        public string Fabric_Type { get; set; }
        public string Import { get; set; }
        public string status { get; set; }
        public string Billable { get; set; }
        public string Width_Wise { get; set; }
        public string Grn_ag { get; set; }
        public string Vendor { get; set; }
        public string Bill_in { get; set; }
        public string Sample { get; set; }
        public string Challanno { get; set; }
        public string Challandt { get; set; }
        public string Invoice_No { get; set; }
        public string Invoice_dt { get; set; }
        public string GateEntryNo { get; set; }
        public string GateEntryDt { get; set; }
        public string PO_No { get; set; }

        public string IMP_FOB_Value { get; set; }
        public string IMP_Conv_Rate { get; set; }
        public string IMP_PORT { get; set; }
        public string IMP_BOE { get; set; }
        public string IMP_BOE_DATE { get; set; }

        public string Ship_Mode { get; set; }
        public string Transporter { get; set; }
        public string SB_No { get; set; }
        public string SB_Dt { get; set; }
        public string AliasCompany { get; set; }
    }
    #endregion
    #region Bind All Printing DropDown
    #region Bind:Print Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindPrintBuyer_Cs(string Filtertext, string Compcode, string MatType)
    {

        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            //and Web_flag=1
            strbind = "Select P.id DataId,P.Alias DataValue from GRN_Fab R Left Join Pty_Mt P on R.Buyer=P.Id ";
            strbind += " where Compcode='" + Compcode + "'  Group by P.id,P.Alias Order by 2";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass user = new CCommonClass();
                    user.DataId = dtrow["DataId"].ToString();
                    user.DataValue = dtrow["DataValue"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind: Print Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindStyle_Cs(string Filtertext, string BuyerId, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            //and Web_flag=1
            strbind = "Select S.id DataId,S.Styleno DataValue from GRN_Fab R Left Join Style S on R.Style=S.Id  ";
            strbind += " where Compcode='" + Compcode + "' and R.Buyer='" + BuyerId + "'  Group by S.id,S.Styleno Order by 2";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass Style = new CCommonClass();
                    Style.DataId = dtrow["DataId"].ToString();
                    Style.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind:Print Key  Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindKeyNumber_Cs(string Filtertext, string BuyerId, string StyleIds, string MatType, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            //and Web_flag=1

            strbind = "Select R.Key_Number from GRN_Fab R";
            strbind += " where Compcode='" + Compcode + "' and Style='" + StyleIds + "'  Group by R.Key_Number Order by 1";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass Style = new CCommonClass();
                    Style.DataId = dtrow["Key_Number"].ToString();
                    Style.DataValue = dtrow["Key_Number"].ToString();
                    details.Add(Style);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #endregion
    #region Get All UNlocked GRN
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] GetAllTypeGRN(string Buyer, string Style, string Key_Number, string MatType, string Compcode, string FromPrintGRNNo, string TOPrintGRNNo, string StyleWise)
    {

        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (StyleWise == "1")
            {

                strbind = " Select Max(isnull(ExtraQtyLock,'')) ExtraQtyLock ,GRN_No,Left(isNull(C.Gst_no,''),2) CompGST, ";
                strbind += "    Left(Isnull(V.Gst_no,''),2) PTYGST into #TempGRN ";
                strbind += "    from GRN_Fab g ";
                strbind += "  Left Join PREMISES p On G.CompCode = P.CompCode ";
                strbind += "  Left Join company c on P.CompanyID = C.ID  ";
                strbind += "  Left Join PTY_MT  v on V.Id = (Case When isnull(g.bill_in,0) = 0 Then G.Vendor Else g.Bill_In End) ";
                strbind += "  where Key_number in('" + Key_Number + "') and Order_Type='Bo' ";
                strbind += "   Group by GRN_No,Left(isNull(C.Gst_no,''),2) ,Left(Isnull(V.Gst_no,''),2)  ";
                strbind += "  Having Max(isnull(ExtraQtyLock,'')) <> 'Y' ";

                strbind += "  Select  distinct  ";
                strbind += "  STUFF(( SELECT ',' +    GRN_No   FROM #TempGRN T1   ";
                strbind += "  Where  CompGST =PTYGST  ";
                strbind += "  group by T1.GRN_No,CompGST,PTYGST ";
                strbind += "  FOR XML PATH('')), 1, 1, '') CGSTGRN   ";
                strbind += " ,STUFF(( SELECT ',' +    GRN_No   FROM #TempGRN T1   ";
                strbind += "  Where  CompGST <>PTYGST  ";
                strbind += "  group by T1.GRN_No,CompGST,PTYGST ";
                strbind += "  FOR XML PATH('')), 1, 1, '') SGSTGRN  ";
                strbind += " from #TempGRN ";
            }
            else
            {

                strbind = " Select Max(isnull(ExtraQtyLock,'')) ExtraQtyLock ,GRN_No,Left(isNull(C.Gst_no,''),2) CompGST, ";
                strbind += "  Left(Isnull(V.Gst_no,''),2) PTYGST into #TempGRN ";
                strbind += "    from GRN_Fab g ";
                strbind += "  Left Join PREMISES p On G.CompCode = P.CompCode ";
                strbind += "  Left Join company c on P.CompanyID = C.ID  ";
                strbind += "  Left Join PTY_MT  v on V.Id = (Case When isnull(g.bill_in,0) = 0 Then G.Vendor Else g.Bill_In End) ";
                strbind += "  where GRN_No between '" + FromPrintGRNNo + "'  and '" + TOPrintGRNNo + "'  ";
                strbind += "   Group by GRN_No,Left(isNull(C.Gst_no,''),2) ,Left(Isnull(V.Gst_no,''),2)  ";
                strbind += "  Having  Max(isnull(ExtraQtyLock,'')) <> 'Y' ";

                strbind += "  Select  distinct  ";
                strbind += "  STUFF(( SELECT ',' +    GRN_No   FROM #TempGRN T1   ";
                strbind += "  Where  CompGST =PTYGST  ";
                strbind += "  group by T1.GRN_No,CompGST,PTYGST ";
                strbind += "  FOR XML PATH('')), 1, 1, '') CGSTGRN   ";
                strbind += " ,STUFF(( SELECT ',' +    GRN_No   FROM #TempGRN T1   ";
                strbind += "  Where  CompGST <>PTYGST  ";
                strbind += "  group by T1.GRN_No,CompGST,PTYGST ";
                strbind += "  FOR XML PATH('')), 1, 1, '') SGSTGRN  ";
                strbind += " from #TempGRN ";

            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass user = new CCommonClass();
                    user.DataId = dtrow["CGSTGRN"].ToString();
                    user.DataValue = dtrow["SGSTGRN"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Get All Locked GRN
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] GetAllLockedGRN(string Buyer, string Style, string Key_Number, string MatType, string Compcode, string FromPrintGRNNo, string TOPrintGRNNo, string StyleWise)
    {

        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (StyleWise == "1")
            {
                strbind = " Select GRN_No into #TempLockedGRN";
                strbind += "   from GRN_Fab where Key_number in('" + Key_Number + "') and Order_Type='Bo'  ";
                strbind += "    and isnull(ExtraQtyLock,'')='Y'  Group by GRN_No";
                strbind += "   Select Distinct  STUFF(( SELECT ',' + GRN_No FROM #TempLockedGRN T1  ";
                strbind += "  group by T1.GRN_No FOR XML PATH('')), 1, 1, '') AllGRN  ";
            }
            else
            {
                strbind = " Select GRN_No into #TempLockedGRN";
                strbind += "   from GRN_Fab where GRN_No between '" + FromPrintGRNNo + "'  and '" + TOPrintGRNNo + "' ";
                strbind += "    and isnull(ExtraQtyLock,'')='Y'  Group by GRN_No";
                strbind += "   Select Distinct  STUFF(( SELECT ',' + GRN_No FROM #TempLockedGRN T1  ";
                strbind += "  group by T1.GRN_No FOR XML PATH('')), 1, 1, '') AllGRN  ";
            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass user = new CCommonClass();
                    user.DataId = dtrow["AllGRN"].ToString();
                    user.DataValue = dtrow["AllGRN"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Print Criteria
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrintCriteria[] BindPrintCriteria()
    {
        DataTable dt = new DataTable();
        List<CPrintCriteria> details = new List<CPrintCriteria>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "  Select case when Print_Type='Record Copy'  then 1 else 0 end Sel ,Print_Type From Print_Type Where ";
            str += "   Print_For = 'GRN_FAB' And Isnull(CompCode,'') = '' Order by Top_Down";

            //str = "  Select * From Print_Type Where Print_For = 'GRN_FAB' And Isnull(CompCode,'') = '' Order by Top_Down";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPrintCriteria LPrintCriteria = new CPrintCriteria();
                    LPrintCriteria.Sel = dtrow["Sel"].ToString();
                    LPrintCriteria.Print_Type = dtrow["Print_Type"].ToString();

                    details.Add(LPrintCriteria);
                }
            }
        }
        return details.ToArray();
    }
    public class CPrintCriteria
    {
        public string Sel { get; set; }
        public string Print_Type { get; set; }
    }
    #endregion
    #region Bind Party Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindPartyAddress(string Vendor)
    {
        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " Select top 1 isnull(P.ADDRESS_1,'') +' ' + isnull(P.ADDRESS_2,'') +' '+ isnull(P.ADDRESS_3,'') +'</br>' + isnull(City,'')  ";
            str += "  +' '+ isnull([State],'') +' '+ isnull(Country,'')  ";
            str += "  +'</br>  Phone:- '+ isnull(TELEPHONE,'') ";
            str += " +'</br>  Email:- '+ isnull(EMAIL,'') ";
            str += " +'</br>  GSTIN:- '+ isnull(GST_No,'') VendorAddress  from PTY_MT P where  P.id='" + Vendor + "'";


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass LTaxt = new CCommonClass();

                    LTaxt.DataValue = dtrow["VendorAddress"].ToString();

                    details.Add(LTaxt);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Transporter
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindTransPorter(string CompCode, string Status, string FabricType, string GRNType, string Mode, string PurchaseType, string Knits_Flag, string RecvdAgainst)
    {
        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "  Select P.Id DataId,P.Name DataValue from Pty_mt P  ";
            str += " Left Join Pty_mt_type  PT on P.Id=PT.pTY_MTid ";
            str += " where  PT.[Type]='Transporter' or P.[Type]='Transporter' ";
            str += " Group by  P.Id,P.Name ";
            str += " Order by 2";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass CMaster = new CCommonClass();
                    CMaster.DataId = dtrow["DataId"].ToString();
                    CMaster.DataValue = dtrow["DataValue"].ToString();
                    details.Add(CMaster);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Send Mail
    public static void GRNMailSend(string CompCode, string GRN_No, string GRN_Date, string UserName)
    {
        string body = "", ToMail = "", toAddress = "", subject = "", BCC = "", BCCAddress = "";
        string fromAddress = "gimsmail@richagroup.com";
        string fromPassword = "gimsmail";

        string str = "OL_GRNMail '" + UserName + "','F','" + CompCode + "','" + GRN_No + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        if (ds.Tables[1].Rows[0]["DemoComp"].ToString() == "Y")
            return;

        MailMessage msg = new MailMessage();

        body = ds.Tables[0].Rows[0][0].ToString();
        ToMail = ds.Tables[1].Rows[0][1].ToString();
        BCC = ds.Tables[1].Rows[0][2].ToString();
        subject = ds.Tables[2].Rows[0][0].ToString();

        if (body == "")
            return;

        toAddress = ToMail.Replace(';', ',');
        toAddress = toAddress.TrimStart(',').TrimEnd(',').Replace(",,", ",").Replace(",,,", ",");

        BCCAddress = BCC.Replace(';', ',');
        BCCAddress = BCCAddress.TrimStart(',').TrimEnd(',').Replace(",,", ",").Replace(",,,", ",");

        BCCAddress += ",developer@richagroup.com,pnagar@richagroup.com";
        //toAddress = "developer@richagroup.com";
        //  BCCAddress = "subhendu@richagroup.com,dagarwal@richagroup.com,developer@richagroup.com";

        var smtp = new System.Net.Mail.SmtpClient();
        {
            smtp.Host = "192.168.41.11";
            smtp.Port = 25;
            smtp.EnableSsl = false;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
            smtp.Timeout = 20000;
        }

        msg = new MailMessage(fromAddress, toAddress, subject, body);
        string[] AllBcc = BCCAddress.Split(',');
        for (int i = 0; i < AllBcc.Length; i++)
        {
            if (AllBcc[i] != "")
            {
                MailAddress bcc1 = new MailAddress(AllBcc[i]);
                msg.Bcc.Add(bcc1);
            }
        }


        msg.IsBodyHtml = true;
        smtp.Send(msg);


    }
    #endregion
    #region Bind Bale Entry
    [WebMethod]
    public static List<Dictionary<string, object>> BindBaleEntry(string Grn_No)
    {

        string str = "";
        //  Grn_No = "P1709-08-E-W-0174";    

        DataTable dt = new DataTable();
        if (Grn_No != "")
        {
            str = "Select isnull(Role_No,0) Role_No, bale_no Bale_No,quantity Quantity,bale_pass_qty Passed_Qty,bale_rej_qty Rejected_Qty,bale_uni_qty Un_InspectedQty,shortage Shortage_Qty   from Bale_Detail  where Grn_no='" + Grn_No + "' Order by bale_id";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //if (dt.Rows.Count <= 0)
            //{
            
                for (int i = 0; i < 5; i++)
                {
                    DataRow _Sanjay = dt.NewRow();
                    _Sanjay["Role_No"] = "0";
                    _Sanjay["Bale_No"] = "0";
                    _Sanjay["Quantity"] = "0";
                    _Sanjay["Passed_Qty"] = "0";
                    _Sanjay["Rejected_Qty"] = "0";
                    _Sanjay["Un_InspectedQty"] = "0";
                    _Sanjay["Shortage_Qty"] = "0";
                    dt.Rows.Add(_Sanjay);
                }

            //}

        }
        else if (Grn_No == "")
        {
            dt.Clear(); 
            dt.Columns.Add("Role_No");
            dt.Columns.Add("Bale_No");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Passed_Qty");
            dt.Columns.Add("Rejected_Qty");
            dt.Columns.Add("Un_InspectedQty");
            dt.Columns.Add("Shortage_Qty");


            for (int i = 0; i < 5; i++)
            {
                DataRow _Sanjay = dt.NewRow();
                _Sanjay["Role_No"] = "0";
                _Sanjay["Bale_No"] = "0";
                _Sanjay["Quantity"] = "0";
                _Sanjay["Passed_Qty"] = "0";
                _Sanjay["Rejected_Qty"] = "0";
                _Sanjay["Un_InspectedQty"] = "0";
                _Sanjay["Shortage_Qty"] = "0";
                dt.Rows.Add(_Sanjay);
            }
        }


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
    #region Validate Grn Perfect Date Located
    [WebMethod]
    public static string ValidatePerfectDate(string GRNNO, string GRNType, string GrnDate, string Compcode)
    {
        string str = string.Empty;
        string retVal = "1";

        str = " OL_CheckBlakGRNNo '" + GRNNO + "','" + GrnDate + "','" + GRNType + "','" + Compcode + "','F'";
        retVal = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return retVal;
    }
    #endregion
    #region CheckDuplicateInvoiceNo
    [WebMethod]
    public static string CheckDuplicateInvoiceNo(string NewchallanNo, string InvoiceDate, string Vendor, string AllIds)
    {
        string str = string.Empty;
        string AlertMsg = "";
        str = " SP_OLCheckDuplicateInvoice '" + NewchallanNo + "','" + InvoiceDate + "','" + AllIds + "','F','" + Vendor + "',1";
        AlertMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return AlertMsg;
    }
    #endregion
    #region Bind:Bind PO Help
    [WebMethod]
    public static List<Dictionary<string, object>> BindPOHelp(string Compcode, string PONos, string PartyId)
    {
        DataTable dt = new DataTable();

        string str = "  Select PO.po_no,convert(varchar(15),PO.po_date,106) po_date, F.Fabric,P.[Print],Q.Quality,C.NAME Colour,PO.ordered_qty";
        str += "  ,G.recvd_Qty ,Round((PO.ordered_qty-G.recvd_Qty),3) BalQty,po.po_date SortDate,PO.Remark,ST.STYLENO from PO_Fab PO ";
        str += " Left  join( ";
        str += " Select PO_id,Po_No,Sum(recvd_Qty)recvd_Qty from Grn_Fab  ";
        str += " Group By Po_No,PO_id";
        str += " )G On PO.po_no=G.Po_no and PO.id=G.PO_id ";
        str += " Left Join Fabric		F on Po.Fabric=F.id";
        str += " Left Join [Print]		P on Po.[Print]=P.id";
        str += " Left Join Quality		Q on Po.Quality=Q.id ";
        str += " Left Join COLOUR		C on Po.Colour=C.id ";
        str += " Left Join Style		ST on Po.Style=ST.id  ";
        str += " where PO.vendor='" + PartyId + "' and isnull(fpoclose,'N')<>'Y' ";
        str += "  and (PO.ordered_qty-G.recvd_Qty)>0 ";
        str += " Order by SortDate ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    #region Validate Po. No. for Editable
    [WebMethod]
    public static string CheckPONoDaysValid(string GRNNO, string GrnDate, string Compcode, string Username, string Mattype, string Form_Type)
    {
        string str = String.Empty;
        int Count = 0;
        int check = 0;
        str = "Ol_SPGetEditRecordDays '" + Form_Type + "','" + Mattype + "', '" + Compcode + "', '" + Username + "'";
        Count = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

        string CalDate = DateTime.Now.AddDays(-Count).ToString("dd-MMM-yyyy");
        string ActualPODate = RetActualDate(GrnDate);

        if (Convert.ToDateTime(GrnDate) >= Convert.ToDateTime(CalDate))
        {
            check = 1;
            if (Convert.ToDateTime(GrnDate) != Convert.ToDateTime(ActualPODate))
            {
                check = 0;
            }
        }
        else
        {
            check = 0;
        }

        return check + "$" + ActualPODate;

    }
    #endregion
    #region Get Actual date
    public static string RetActualDate(string PODate)
    {
        string retActDate = "";
        string str = "  Select top 1 replace(convert(varchar(15),DDate,106),' ','-') PODate from DaysList ";
        str += "  where  Holiday=0 and DDate <= '" + PODate + "' order by DDate desc ";
        retActDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return retActDate;
    }
    #endregion
    #region Get Gst Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetPartyGSTType(string Vendor, string Compcode)
    {
        string str = "";
        str = " declare @CheckGST1 varchar(5),@CheckGST2 varchar(5) ";
        str += " Select @CheckGST1=C.GST_NO_1  from PREMISES P  ";
        str += "  inner Join company C on C.id = P.companyid  where P.CompCode = '" + Compcode + "' ";

        str += " select (case when LEFt(dbo.CalcInhouseFunda(" + Vendor + ",'" + Compcode + "' ),1)='E' ";
        str += "  then 'C' else 'I' end) +'$'+ cast(Pimport as char) ";
        str += "      from PTY_MT where id=" + Vendor + " ";

        string GSTType = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString(); ;

        return GSTType;
    }
    #endregion
    #region Stock Balance
    [WebMethod]
    public static string StockDetail(GridSummarydata[] GridMaindata, string Compcode, string Knits_Flag, string IssueType
        , string GRN_No, string ToBeBreakQty, int Type, int Mode
        )
    {

        string StockBal = "", ret = "";
        int cnt = 0;

        StringBuilder Msg = new StringBuilder();
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        //Grouping Because IN General GRN MUltiple ROw of Same Item
        var lstitemList = GridMaindata
       .GroupBy(x => new { x.StyleId, x.Key_Number, x.FabID, x.PrintID, x.ColorID, x.QualityID, x.UOM, x.Width, x.Process, x.ShowItem, x.PurchaseType, x.PO_No })
              .Select(grp => new
              {
                  StyleId = grp.Key.StyleId,
                  Key_Number = grp.Key.Key_Number,
                  FabID = grp.Key.FabID,
                  PrintID = grp.Key.PrintID,
                  ColorID = grp.Key.ColorID,
                  QualityID = grp.Key.QualityID,
                  UOM = grp.Key.UOM,
                  Width = grp.Key.Width,
                  Process = grp.Key.Process,
                  ShowItem = grp.Key.ShowItem,
                  PurchaseType = grp.Key.PurchaseType,
                  PO_No = grp.Key.PO_No,
                  CurrQty = Math.Round(grp.Sum(s => float.Parse(s.CurrQty)), 3),
              }).ToList();

        foreach (var rowS in lstitemList.ToList())
        {

            float NewQty = 0;
            if (Type == 0)
            {
                NewQty = float.Parse(rowS.CurrQty.ToString());
            }
            else
            {
                NewQty = float.Parse(rowS.CurrQty.ToString()) - float.Parse(ToBeBreakQty);
            }

            if (float.Parse(rowS.CurrQty.ToString()) > 0 || Type == 0)
            {
                StockBal = "OL_SP_Fab_Stock_GRN '" + Compcode + "','" + rowS.StyleId + "','" + rowS.Key_Number + "' ";
                StockBal += ",'" + rowS.FabID + "','" + rowS.PrintID + "'";
                StockBal += ",'" + rowS.ColorID + "','" + rowS.QualityID + "',";
                StockBal += "'" + rowS.PurchaseType + "','" + rowS.UOM + "','" + rowS.Process + "','" + NewQty + "','" + GRN_No + "'";
                StockBal += ",'" + Knits_Flag + "','" + IssueType + "',1,'" + rowS.PO_No + "'";

                DataSet dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StockBal);


                if (dtt.Tables.Count > 1)
                {
                    if (dtt.Tables[0].Rows.Count > 0)
                    {
                        if (float.Parse(dtt.Tables[0].Rows[0]["ClosingBal"].ToString()) < 0)
                        {
                            //if (float.Parse(dtt.Tables[0].Rows[0]["ClosingBal"].ToString()) < float.Parse(ToBeBreakQty))
                            // {

                            if (Msg.ToString().IndexOf("Item  Wise Stock") == -1)
                                Msg.Append(" " + "Item  Wise Stock Available in item -");
                            Msg.Append(" ( " + rowS.ShowItem + " )  is  ");
                            Msg.Append(dtt.Tables[0].Rows[0]["ClosingBal"].ToString());
                            Msg.Append("\r\n");

                            ret = "A";
                            cnt = 1;
                            return Msg.ToString();
                            // }
                        }
                        else
                        {

                            Msg.Append("");
                        }

                        if (float.Parse(dtt.Tables[1].Rows[0]["Qty"].ToString()) < 0)
                        {

                            // if (float.Parse(dtt.Tables[1].Rows[0]["Qty"].ToString()) < float.Parse(ToBeBreakQty))
                            //{

                            if (Msg.ToString().IndexOf("Style  Wise Stock") == -1)
                                Msg.Append(" " + "Style  Wise Stock Available in item -");
                            Msg.Append(" ( " + rowS.ShowItem + " )  is  ");
                            Msg.Append(dtt.Tables[1].Rows[0]["Qty"].ToString());
                            Msg.Append("\r\n");

                            ret = "A";
                            cnt = 1;
                            return Msg.ToString();
                            //}

                        }
                        else
                        {

                            Msg.Append("");
                        }
                    }
                    else
                    {
                        Msg.Append("");

                    }
                }
                else
                {
                    Msg.Append("");

                }


                if (cnt == 0) // Width Wise Stock Checking
                {
                    DataSet DsWidth = new DataSet();

                    StockBal = "OL_SP_Fab_Stock_Jobber_Width_GRN '" + Compcode + "','" + rowS.StyleId + "','" + rowS.Key_Number + "' ";
                    StockBal += ",'" + rowS.FabID + "','" + rowS.PrintID + "'";
                    StockBal += ",'" + rowS.ColorID + "','" + rowS.QualityID + "',";
                    StockBal += "'" + rowS.PurchaseType + "','" + rowS.UOM + "','" + rowS.Width + "','" + rowS.Process + "'";
                    StockBal += ",'" + rowS.CurrQty + "','" + GRN_No + "', '" + Knits_Flag + "','" + IssueType + "',1,'" + rowS.PO_No + "'";

                    DsWidth = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StockBal);

                    if (DsWidth.Tables[0].Rows.Count > 0)
                    {

                        if (DsWidth.Tables.Count >= 2)
                        {
                            if (float.Parse(DsWidth.Tables[0].Rows[0]["CloseBal"].ToString()) < 0)
                            {
                                //if (float.Parse(DsWidth.Tables[0].Rows[0]["CloseBal"].ToString()) < float.Parse(ToBeBreakQty))
                                // {
                                if (Msg.ToString().IndexOf("Item Width Wise Stock") == -1)
                                    Msg.Append(" " + "Item Width Wise Stock Available in item -");
                                Msg.Append(" ( " + rowS.ShowItem + " )  is  ");
                                Msg.Append(DsWidth.Tables[0].Rows[0]["CloseBal"].ToString());

                                ret = "A";
                                cnt = 1;
                                return Msg.ToString();
                                // }
                            }
                            else if (float.Parse(DsWidth.Tables[1].Rows[0]["Qty"].ToString()) < 0)
                            {
                                // if (float.Parse(DsWidth.Tables[1].Rows[0]["Qty"].ToString()) < float.Parse(ToBeBreakQty))
                                //{
                                if (Msg.ToString().IndexOf("Style Width Wise Stock") == -1)
                                    Msg.Append(" " + "Style Width Wise Stock Available in item -");
                                Msg.Append(" ( " + rowS.ShowItem + " )  is  ");
                                Msg.Append(DsWidth.Tables[1].Rows[0]["Qty"].ToString());

                                ret = "A";
                                cnt = 1;
                                return Msg.ToString();
                                // }
                            }

                        }
                        else
                        {

                            if (Msg.ToString().IndexOf("Width Wise Stock") == -1)
                                Msg.Append(" " + "Width Wise Stock Available in item -");
                            Msg.Append(" ( " + rowS.ShowItem + " )  is  ");
                            Msg.Append("0");

                            ret = "A";
                            cnt = 1;
                            return Msg.ToString();
                        }

                    }
                }


            }
        }

        return Msg.ToString();
    }

    public class GridSummarydata
    {

        public string Key_Number { get; set; }
        public string StyleId { get; set; }
        public string FabID { get; set; }
        public string PrintID { get; set; }
        public string QualityID { get; set; }
        public string Width { get; set; }
        public string ColorID { get; set; }
        public string CurrQty { get; set; }
        public string Remarks { get; set; }
        public string Process { get; set; }
        public string UOM { get; set; }
        public string PO_No { get; set; }
        public string Style_fab_id { get; set; }
        public string ShowItem { get; set; }
        public string PurchaseType { get; set; }


    }
    #endregion
    #region Break GRN Data
    [WebMethod]
    public static string BreakGRN(CMainGrid[] GridMaindata, string Grn_No, string Compcode, string UserId, string Username
        , string NewBuyer, string NewStyle, string NewKeyNumber, string TransferGRNType, float ToBeBreakQty
         )
    {


        int Mainret = 0;

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
        {

            try
            {

                foreach (CMainGrid Mainrow in GridMaindata.ToList())
                {
                    SqlParameter[] paramsToMain = new SqlParameter[21];

                    paramsToMain[0] = new SqlParameter("@Grn_No", SqlDbType.VarChar);
                    paramsToMain[0].Value = Grn_No;

                    paramsToMain[1] = new SqlParameter("@UserId", SqlDbType.VarChar);
                    paramsToMain[1].Value = UserId;

                    paramsToMain[2] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                    paramsToMain[2].Value = Compcode;

                    paramsToMain[3] = new SqlParameter("@Username", SqlDbType.VarChar);
                    paramsToMain[3].Value = Username;

                    paramsToMain[4] = new SqlParameter("@FabricId", SqlDbType.Int);
                    paramsToMain[4].Value = Mainrow.FabricId;

                    paramsToMain[5] = new SqlParameter("@PrintId", SqlDbType.Int);
                    paramsToMain[5].Value = Mainrow.PrintId;

                    paramsToMain[6] = new SqlParameter("@ColourId", SqlDbType.Int);
                    paramsToMain[6].Value = Mainrow.ColourId;

                    paramsToMain[7] = new SqlParameter("@QualityId", SqlDbType.Int);
                    paramsToMain[7].Value = Mainrow.QualityId;

                    paramsToMain[8] = new SqlParameter("@Process", SqlDbType.VarChar);
                    paramsToMain[8].Value = Mainrow.Process;

                    paramsToMain[9] = new SqlParameter("@UOM", SqlDbType.VarChar);
                    paramsToMain[9].Value = Mainrow.UOMId;

                    paramsToMain[10] = new SqlParameter("@Import", SqlDbType.Int);
                    paramsToMain[10].Value = Mainrow.PurchaseTypeRowWise;

                    paramsToMain[11] = new SqlParameter("@BuyerId", SqlDbType.Int);
                    paramsToMain[11].Value = Mainrow.BuyerId;

                    paramsToMain[12] = new SqlParameter("@StyleId", SqlDbType.Int);
                    paramsToMain[12].Value = Mainrow.StyleId;

                    paramsToMain[13] = new SqlParameter("@Key_number", SqlDbType.VarChar);
                    paramsToMain[13].Value = Mainrow.Key_number;

                    paramsToMain[14] = new SqlParameter("@Grn_Id", SqlDbType.Int);
                    paramsToMain[14].Value = Mainrow.Grn_Id;

                    paramsToMain[15] = new SqlParameter("@NewBuyer", SqlDbType.Int);
                    paramsToMain[15].Value = NewBuyer;

                    paramsToMain[16] = new SqlParameter("@NewStyle", SqlDbType.Int);
                    paramsToMain[16].Value = NewStyle;

                    paramsToMain[17] = new SqlParameter("@NewKeyNumber", SqlDbType.VarChar);
                    paramsToMain[17].Value = NewKeyNumber;

                    paramsToMain[18] = new SqlParameter("@TransferGRNType", SqlDbType.Int);
                    paramsToMain[18].Value = TransferGRNType;

                    paramsToMain[19] = new SqlParameter("@ToBeBreakQty", SqlDbType.Float);
                    paramsToMain[19].Value = ToBeBreakQty;

                    paramsToMain[20] = new SqlParameter("@Mattype", SqlDbType.Char);
                    paramsToMain[20].Value = "F";

                    string StrArr = "";
                    for (int i = 0; i < paramsToMain.Length; i++)
                    {
                        if (paramsToMain[i].SqlDbType == SqlDbType.Float || paramsToMain[i].SqlDbType == SqlDbType.Int)
                            StrArr += paramsToMain[i].SqlValue + ",";
                        else
                            StrArr += "'" + paramsToMain[i].SqlValue + "',";
                    }
                    StrArr = "Ol_SpBreakGRN_OtherStyle " + StrArr;

                    Mainret += int.Parse(SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "Ol_SpBreakGRN_OtherStyle", paramsToMain).ToString());

                }

                trans.Commit();
                conn.Close();

            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
        }

        return Mainret.ToString();
    }


    #endregion SaveRecord
    #region HSN CODE
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetHSN_CODE(string HSN_Code)
    {
        string str = "";
        string mvRet = "0";
        DataTable dt = new DataTable();
        str = " Select HSN_Code From HSN_SAC_CODE Where HSN_COde = '" + HSN_Code + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            mvRet = "1";
        }
        return mvRet;
    }
    #endregion
}