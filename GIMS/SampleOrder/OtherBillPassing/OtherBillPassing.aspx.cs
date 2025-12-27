using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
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

public partial class SampleOrder_OtherBillPassing_OtherBillPassing : System.Web.UI.Page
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
        string DelPer = "0", PrintPer = "0", SavePer = "0";
        string Grn_no = "";

        if (Request.QueryString["MatType"] != null)
            MatType = Request.QueryString["MatType"].ToString();
        if (Request.QueryString["GRNType"] != null)
            GRNType = Request.QueryString["GRNType"].ToString();

        if (Request.QueryString["Knits_Flag"] != null)
            Knits_Flag = Request.QueryString["Knits_Flag"].ToString();

        if (Request.QueryString["Grn_no"] != null)
            Grn_no = Request.QueryString["Grn_no"].ToString();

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

        if (Username == "DEVELOPER")
        {
            PrintPer = "1";
            SavePer = "1";
            DelPer = "1";
        }
        string ActualDate = RetActualDate(DateTime.Now.ToString("dd-MMM-yyyy"));

        string str = "Select Grn_no,Convert(varchar,Grn_dt,106) Grn_dt,Vendor,Invoice_no,Convert(varchar,invoice_dt,106) invoice_dt,Others OtherTaxAmt,Other_GST_Per OtherTaxPer";
        str += ",Others_NT OthNonTaxableAmt,RoundOff,Bill_Amount  from Receive_Bill where Grn_no = '" + Grn_no + "' ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        string Grn_dt = "", Vendor = "0", Invoice_no = "", invoice_dt = "", gst_type = ""
        , OtherTaxAmt = "", OtherTaxPer = "", OthNonTaxableAmt = "", RoundOff = "", Bill_Amount = "";
        foreach (DataRow row in dt.Rows)
        {
            Grn_dt = row["Grn_dt"].ToString();
            Vendor = row["Vendor"].ToString();
            Invoice_no = row["Invoice_no"].ToString();
            invoice_dt = row["invoice_dt"].ToString();
            gst_type = GetPartyGSTType(Vendor, CompCode);

            OtherTaxAmt = row["OtherTaxAmt"].ToString();
            OtherTaxPer = row["OtherTaxPer"].ToString();
            OthNonTaxableAmt = row["OthNonTaxableAmt"].ToString();
            RoundOff = row["RoundOff"].ToString();
            Bill_Amount = row["Bill_Amount"].ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + MatType + "','" + Company + "','"
            + Factory + "','" + Username + "','" + Compname + "','" + GRNType + "','" + UserId +
            "','" + Knits_Flag + "','" + DelPer + "','" + ActualDate + "','" + PrintPer + "','" + SavePer + "','" +
            Grn_no + "','" + Grn_dt + "','" + Vendor + "','" + Invoice_no + "','" + invoice_dt + "','" + gst_type
            + "','" + OtherTaxAmt + "','" + OtherTaxPer + "','" + OthNonTaxableAmt + "','" + RoundOff + "','" + Bill_Amount + "');", true);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindRequestNo(string compcode, string BuyerID, string Ref_no)
    {
        DataTable dt = new DataTable();
        List<CDropDown> details = new List<CDropDown>();
        string str = "";
        str = " Select * from ol_tblTestRequest where Compcode= '" + compcode + "' and BuyerID = " + BuyerID + " ";
        str += " and (Request_No ='" + Ref_no + "'  OR  Request_No not in (Select TRFRef from Receive_Bill where  isnull(TRFRef,'') <> '')) ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CDropDown Detail = new CDropDown();
        Detail.DataId = "";
        Detail.DataValue = "-Select-";
        details.Add(Detail);
        foreach (DataRow dtrow in dt.Rows)
        {
            Detail = new CDropDown();
            Detail.DataId = dtrow["Request_No"].ToString();
            Detail.DataValue = dtrow["Request_No"].ToString();
            details.Add(Detail);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Title { get; set; }
    }

    #region Generate GRN NO
    [WebMethod]
    public static string GenerateGrnNo(string Compcode, string PartyId, string Date)
    {
        string str = String.Empty;
        string NewGrnNo = String.Empty;
        //  str = "Select dbo.ol_GenrateGRN_NoN('" + Process + "','" + Compcode + "','" + MatType + "','" + Knits_Flag + "','" + Date + "','" + PartyId + "')";
        str = "Select dbo.ol_GenrateBillGrnNo('" + Compcode + "','" + Date + "',338)";
        NewGrnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewGrnNo;
    }
    #endregion
    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindParty()
    {
        string Search = "";
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            strbind = "Select ID DataId,Alias DataValue from  PTY_MT where  NAME Like'BUREAU VERITAS CONSUMER%' Order By 2";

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
    public static List<Dictionary<string, object>> BindGrid(string GRN_No)
    {

        DataTable dt = null;
        string str = "";

        str = "  Select RB.Grn_no,Grn_dt,PM.NAME Buyer,S.STYLENO Style,RB.Key_number,F.FABRIC Fabric,P.Name [Print],C.NAME Colour,Q.Quality,RB.Process,";
        str += " RB.Rate,RB.Qty CurrRecv,U.UNITS UOM,RB.Remarks Remark,RB.UOM UOMId,RB.Fabric FabricId,RB.[Print] PrintID,RB.Quality QualityId,  ";
        str += " RB.Buyer BuyerId,RB.Style StyleId,RB.ID UniqueId,RB.HSN_CODE HSNCode,RB.SAC_CODE SACCode,RB.GST_Per GSTPer,RB.CGST_Per GSTPer, ";
        str += " RB.SGST_Per SGST,RB.IGST_Per IGST,0 TaxablePer, 0 DelFlag,TRFRef TRFNO,	";
        str += " Vendor,Invoice_no,invoice_dt,Bill_Amount,RBI.id ImageID";
        str += " from Receive_Bill RB  ";
        str += " Left Join PTY_MT		PM on PM.Id = RB.Buyer ";
        str += " Left Join FABRIC		F on F.id = RB.[fabric] ";
        str += " Left Join [PRINT]		P on P.id = RB.[Print] ";
        str += " Left Join COLOUR		C on C.id = RB.Colour ";
        str += " Left Join QUALITY		Q on Q.id = RB.Quality ";
        str += " Left Join Style		S on S.id = RB.Style";
        str += " Left Join UNIT		U on U.id = RB.UOM";
        str += " Left Join VGEMS_LOG..Receive_Bill_Images RBI on RBI.Grn_no = RB.Grn_no and RBI.BuyerID = RB.Buyer and RBI.FabricID = RB.Fabric ";
        str += " where RB.Grn_no = '" + GRN_No + "' ";
        //str += " and isnull(Web_Flag,0)=1 ";


        //str = " Select RB.Grn_no,Grn_dt,Vendor,Invoice_no,invoice_dt,Bill_Amount ";
        //str += " ,Buyer BuyerId,RB.Style StyleId,RB.ID UniqueId,RB.Fabric FabricId ";
        //str += " ,RB.[Print] PrintID,RB.Quality QualityId ";
        //str += " ,PM.NAME Buyer,F.FABRIC Fabric,P.Name [Print],C.NAME Colour,RB.Rate ,RB.UOM UOMId ";
        //str += " ,RB.Qty CurrRecv,Q.Quality,RB.ID UniqueId,RB.HSN_CODE HSNCode,RB.SAC_CODE SACCode,RBI.id ImageID,RB.GST_Per GSTPer ";
        //str += " from Receive_Bill RB  ";
        //str += " Left Join PTY_MT PM on PM.Id = RB.Buyer ";
        //str += " Left Join FABRIC F on F.id = RB.[fabric] ";
        //str += " Left Join [PRINT] P on P.id = RB.[Print] ";
        //str += " Left Join COLOUR C on C.id = RB.Colour ";
        //str += " Left Join QUALITY Q on Q.id = RB.Quality ";
        //str += " Left Join VGEMS_LOG..Receive_Bill_Images RBI on RBI.Grn_no = RB.Grn_no and RBI.BuyerID = RB.Buyer and RBI.FabricID = RB.Fabric ";
        //str += " where RB.Grn_no = '" + GRN_No + "' ";
        ////str += " and isnull(Web_Flag,0)=1 ";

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
    public static string ValidateGrndate(string PONos, string Grndate, string MatType)
    {

        string str = string.Empty;
        string retVal = "1";
        string PoDate = "0";

        DataTable dt = new DataTable();
        //str = " Select Convert(varchar,min(PF.Po_date),105) Pdate  from grn_fab GF inner join po_fab PF on GF.PO_ID = PF.Id where PF.po_no in (Select item from dbo.split('"
        //        + PONos + "',',')) having min(PF.Po_date)  > '" + Grndate + "'";

        str = "   Select Convert(varchar,min(PF.Po_date),106) Pdate  from po_fab PF ";
        str += "   where PF.po_no in (Select item from dbo.split('" + PONos + "',','))  ";
        str += " And PF.Po_date  >  '" + Grndate + "' ";

        //str += "   having min(PF.Po_date)  > '" + Grndate + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            PoDate = dt.Rows[0][0].ToString();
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
        , string MatType, string StyleNo)
    {
        DataTable dt = new DataTable();
        string str = "OL_SPBindSearch_RCPT_GRN '" + UserId + "','" + GRNNo.Trim() + "','" + StyleNo + "'";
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
    public static string SaveRecord(CMainGrid[] GridMaindata, string Grn_No, string GrnDate
        , string Party, string InvNO, string InvDate, string AuditRemarks, string UserId, string Compcode, string Company
        , string Factory, string Username, string Compname, int Mode)
    {

        string ret = "0";
        int Mainret = 0;
        string FinalRet = "";
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
        {
            try
            {
                if (Mode == 0)
                {
                    Grn_No = GenerateGrnNo(Compcode, Party, GrnDate);
                    string str = " Proc_CheckRCPT_DuplicateInvoice " + Party + ",'" + InvNO + "','" + InvDate + "','" + Grn_No + "' ";
                    int Counter = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());
                    if (Counter > 0)
                    {
                        Grn_No = "0";
                        return Grn_No;
                    }
                }
                #region Main Grid DataSaving ***************1

                foreach (CMainGrid Mainrow in GridMaindata.ToList())
                {
                    SqlParameter[] paramsToMain = new SqlParameter[42];

                    paramsToMain[0] = new SqlParameter("@Grn_No", SqlDbType.VarChar);
                    paramsToMain[0].Value = Grn_No;

                    paramsToMain[1] = new SqlParameter("@GrnDate", SqlDbType.VarChar);
                    paramsToMain[1].Value = GrnDate;

                    paramsToMain[2] = new SqlParameter("@Party", SqlDbType.Int);
                    paramsToMain[2].Value = Party;

                    paramsToMain[3] = new SqlParameter("@InvNO", SqlDbType.VarChar);
                    paramsToMain[3].Value = InvNO;

                    paramsToMain[4] = new SqlParameter("@InvDate", SqlDbType.VarChar);
                    paramsToMain[4].Value = InvDate;

                    paramsToMain[5] = new SqlParameter("@AuditRemarks", SqlDbType.VarChar);
                    paramsToMain[5].Value = AuditRemarks;

                    paramsToMain[6] = new SqlParameter("@UserId", SqlDbType.VarChar);
                    paramsToMain[6].Value = UserId;

                    paramsToMain[7] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                    paramsToMain[7].Value = Compcode;

                    paramsToMain[8] = new SqlParameter("@Company", SqlDbType.VarChar);
                    paramsToMain[8].Value = Company;

                    paramsToMain[9] = new SqlParameter("@Factory", SqlDbType.VarChar);
                    paramsToMain[9].Value = Factory;

                    paramsToMain[10] = new SqlParameter("@Username", SqlDbType.VarChar);
                    paramsToMain[10].Value = Username;

                    paramsToMain[11] = new SqlParameter("@Compname", SqlDbType.VarChar);
                    paramsToMain[11].Value = Compname;

                    paramsToMain[12] = new SqlParameter("@Mode", SqlDbType.VarChar);
                    paramsToMain[12].Value = Mode;

                    paramsToMain[13] = new SqlParameter("@FabricId", SqlDbType.Int);
                    paramsToMain[13].Value = Mainrow.FabricId;

                    paramsToMain[14] = new SqlParameter("@PrintId", SqlDbType.Int);
                    paramsToMain[14].Value = (Mainrow.PrintId == "" ? "0" : Mainrow.PrintId);

                    paramsToMain[15] = new SqlParameter("@ColourId", SqlDbType.Int);
                    paramsToMain[15].Value = (Mainrow.ColourId == "" ? "0" : Mainrow.ColourId);

                    paramsToMain[16] = new SqlParameter("@QualityId", SqlDbType.Int);
                    paramsToMain[16].Value = Mainrow.QualityId;

                    paramsToMain[17] = new SqlParameter("@BuyerId", SqlDbType.Int);
                    paramsToMain[17].Value = Mainrow.BuyerId;

                    paramsToMain[18] = new SqlParameter("@StyleId", SqlDbType.Int);
                    paramsToMain[18].Value = Mainrow.StyleId;

                    paramsToMain[19] = new SqlParameter("@Key_number", SqlDbType.VarChar);
                    paramsToMain[19].Value = Mainrow.Key_number;

                    paramsToMain[20] = new SqlParameter("@UniqueId", SqlDbType.VarChar);
                    paramsToMain[20].Value = Mainrow.UniqueId;

                    paramsToMain[21] = new SqlParameter("@Rate", SqlDbType.Decimal);
                    paramsToMain[21].Value = Mainrow.Rate;

                    paramsToMain[22] = new SqlParameter("@CurrQty", SqlDbType.Decimal);
                    paramsToMain[22].Value = Mainrow.CurrQty;

                    paramsToMain[23] = new SqlParameter("@Remark", SqlDbType.VarChar);
                    paramsToMain[23].Value = Mainrow.Remark;

                    paramsToMain[24] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                    paramsToMain[24].Value = Mainrow.HSNCode;

                    paramsToMain[25] = new SqlParameter("@SACCode", SqlDbType.VarChar);
                    paramsToMain[25].Value = Mainrow.SACCode;

                    paramsToMain[26] = new SqlParameter("@GSTPer", SqlDbType.Decimal);
                    paramsToMain[26].Value = (Mainrow.GSTPer == "" ? "0" : Mainrow.GSTPer);

                    paramsToMain[27] = new SqlParameter("@CGST", SqlDbType.Decimal);
                    paramsToMain[27].Value = (Mainrow.CGST == "" ? "0" : Mainrow.CGST);

                    paramsToMain[28] = new SqlParameter("@SGST", SqlDbType.Decimal);
                    paramsToMain[28].Value = (Mainrow.SGST == "" ? "0" : Mainrow.SGST);

                    paramsToMain[29] = new SqlParameter("@IGST", SqlDbType.Decimal);
                    paramsToMain[29].Value = (Mainrow.IGST == "" ? "0" : Mainrow.IGST);

                    paramsToMain[30] = new SqlParameter("@TaxablePer", SqlDbType.Decimal);
                    paramsToMain[30].Value = (Mainrow.TaxablePer == "" ? "0" : Mainrow.TaxablePer);

                    paramsToMain[31] = new SqlParameter("@OthtaxAmt", SqlDbType.Decimal);
                    paramsToMain[31].Value = (Mainrow.OthtaxAmt == "" ? "0" : Mainrow.OthtaxAmt);

                    paramsToMain[32] = new SqlParameter("@totalTaxableAmt", SqlDbType.Decimal);
                    paramsToMain[32].Value = (Mainrow.totalTaxableAmt == "" ? "0" : Mainrow.totalTaxableAmt);

                    paramsToMain[33] = new SqlParameter("@OthNonTaxableAmt", SqlDbType.Decimal);
                    paramsToMain[33].Value = (Mainrow.OthNonTaxableAmt == "" ? "0" : Mainrow.OthNonTaxableAmt);

                    paramsToMain[34] = new SqlParameter("@RoundOff", SqlDbType.Decimal);
                    paramsToMain[34].Value = (Mainrow.RoundOff == "" ? "0" : Mainrow.RoundOff);

                    paramsToMain[35] = new SqlParameter("@Discount", SqlDbType.Decimal);
                    paramsToMain[35].Value = (Mainrow.Discount == "" ? "0" : Mainrow.Discount);

                    paramsToMain[36] = new SqlParameter("@InvAmt", SqlDbType.Decimal);
                    paramsToMain[36].Value = (Mainrow.InvAmt == "" ? "0" : Mainrow.InvAmt);

                    paramsToMain[37] = new SqlParameter("@Process", SqlDbType.VarChar);
                    paramsToMain[37].Value = Mainrow.Process;

                    paramsToMain[38] = new SqlParameter("@ProcessWF", SqlDbType.VarChar);
                    paramsToMain[38].Value = Mainrow.ProcessWF;

                    paramsToMain[39] = new SqlParameter("@UOMId", SqlDbType.Int);
                    paramsToMain[39].Value = Mainrow.UOMId;

                    paramsToMain[40] = new SqlParameter("@DelFlag", SqlDbType.Int);
                    paramsToMain[40].Value = (Mainrow.DelFlag == "" ? "0" : Mainrow.DelFlag);

                    paramsToMain[41] = new SqlParameter("@TRFRef", SqlDbType.VarChar);
                    paramsToMain[41].Value = (Mainrow.TRFNO == "" ? "0" : Mainrow.TRFNO);

                    SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "Sp_SaveFabricDesign", paramsToMain);

                }

                #endregion
                trans.Commit();
                Mainret = 1;

            }
            catch
            {
                Grn_No = "";
                Mainret = 0;
                trans.Rollback();
            }
            finally
            {
                conn.Close();
            }
        }

        //FinalRet = Mainret.ToString(); ;
        //if (Mainret == 0)
        //    FinalRet = "DELETED";

        //try
        //{

        //    #region Delete ALl Entry if GRN No Found
        //    string strDelM = "if(not exists(select * from Grn_Fab where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'))   Begin";
        //    strDelM += "  Delete Grn_Fab_M where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'";
        //    strDelM += "  Delete GRN_FAB_GST where Grn_no ='" + Grn_No + "' and compcode='" + Compcode + "'  ";
        //    strDelM += "  Delete IssueF_Breakup where GRN_NO='" + Grn_No + "' ";
        //    strDelM += "  Delete Bale_detail where GRN_NO='" + Grn_No + "' ";
        //    strDelM += "  Delete from  Bale_Detail  where Grn_no='" + Grn_No + "'";
        //    strDelM += " End";

        //    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelM).ToString();
        //    #endregion
        //}
        //catch
        //{

        //}


        return (Grn_No).ToString();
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
        public string TRFNO { get; set; }

    }
    public class BaleDetail
    {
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
        str = "Ol_SPCheckPOLock_For_GRN '" + PONo + "','" + Compcode + "','" + MatType + "','" + GRNNO + "','" + Grn_date + "','" + Process + "'";
        AlertMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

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
            str += "Grn_ag,Vendor,Bill_in,Status2,Challanno,convert(varchar(15),Challandt,106) Challandt, ";
            str += "Invoice_No,convert(varchar(15),Invoice_dt,106) Invoice_dt ";
            str += ",geno GateEntryNo,convert(varchar(15),GEdate,106) GateEntryDt, ";
            str += "IMP_FOB_Value,IMP_Conv_Rate,IMP_PORT,IMP_BOE,convert(varchar(15),IMP_BOE_DATE,106) IMP_BOE_DATE ,";
            str += "Ship_Mode,Transporter,SB_No,convert(varchar(15),SB_Dt,106) SB_Dt ,isnull(Width_Wise,0) Width_Wise";

            str += "  into #Grn_fab  ";
            str += " from Grn_fab where Grn_no='" + Grn_No + "' ";

            str += "  Select top 1 Grn_No,Remark,Audit_remarks,Fabric_Type,Import,status,case when isnull(Billable,'N')='N' then '0' else '1' end Billable,Width_Wise , ";
            str += "  Grn_ag,Vendor,Bill_in,Status2,Challanno,Challandt ,Invoice_No,Invoice_dt,GateEntryNo,GateEntryDt, ";
            str += "  isnull(IMP_FOB_Value,0) IMP_FOB_Value,isnull(IMP_Conv_Rate,0) IMP_Conv_Rate,IMP_PORT,IMP_BOE,IMP_BOE_DATE ,";
            str += "  Ship_Mode,Transporter,SB_No,SB_Dt ,Width_Wise,";

            str += "  STUFF((SELECT ','+PO_No ";
            str += "  FROM #Grn_fab T1 ";
            str += "  WHERE T1.Grn_No=T2.Grn_No ";
            str += "  Group by T1.PO_No";
            str += "  FOR XML PATH('')),1,1,'') PO_No";
            str += "  from #Grn_fab  T2 ";
            str += "  Group  by Remark,Audit_remarks,Fabric_Type,Import,[status],Billable,Width_Wise , ";
            str += "  Grn_ag,Vendor,Bill_in,Status2,Challanno,Challandt,Grn_No,Invoice_No,Invoice_dt,GateEntryNo,GateEntryDt, ";
            str += "  IMP_FOB_Value,IMP_Conv_Rate,IMP_PORT,IMP_BOE,IMP_BOE_DATE, ";
            str += "  Ship_Mode,Transporter,SB_No,SB_Dt";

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
                    Common.Grn_ag = dtrow["Grn_ag"].ToString();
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


                    details.Add(Common);
                }
            }
        }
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

        BCCAddress += ",developer@richagroup.com";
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
        if (Grn_No == "")
        {
            dt.Clear();
            dt.Columns.Add("Bale_No");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Passed_Qty");
            dt.Columns.Add("Rejected_Qty");
            dt.Columns.Add("Un_InspectedQty");
            dt.Columns.Add("Shortage_Qty");


            for (int i = 0; i < 5; i++)
            {
                DataRow _Sanjay = dt.NewRow();
                _Sanjay["Bale_No"] = "0";
                _Sanjay["Quantity"] = "0";
                _Sanjay["Passed_Qty"] = "0";
                _Sanjay["Rejected_Qty"] = "0";
                _Sanjay["Un_InspectedQty"] = "0";
                _Sanjay["Shortage_Qty"] = "0";
                dt.Rows.Add(_Sanjay);
            }
        }
        else
        {
            str = "Select bale_no Bale_No,quantity Quantity,bale_pass_qty Passed_Qty,bale_rej_qty Rejected_Qty,bale_uni_qty Un_InspectedQty,shortage Shortage_Qty                                                                                  from Bale_Detail  where Grn_no='" + Grn_No + "' Order by bale_id";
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
        string retVal = "1";
        int Counter = 0;
        str = " SP_OLCheckDuplicateInvoice '" + NewchallanNo + "','" + InvoiceDate + "','" + AllIds + "','F','" + Vendor + "'";
        Counter = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

        if (Counter > 0)
        {
            retVal = "1";
        }
        else
        {
            retVal = "0";

        }
        return retVal;
    }
    #endregion
    #region Bind:Bind PO Help
    [WebMethod]
    public static List<Dictionary<string, object>> BindPOHelp(string Compcode, string PONos, string PartyId)
    {
        DataTable dt = new DataTable();

        string str = "  Select PO.po_no,convert(varchar(15),PO.po_date,106) po_date, F.Fabric,P.[Print],Q.Quality,C.NAME Colour,PO.ordered_qty";
        str += "  ,G.recvd_Qty ,Round((PO.ordered_qty-G.recvd_Qty),3) BalQty,po.po_date SortDate from PO_Fab PO ";
        str += " Left  join( ";
        str += " Select PO_id,Po_No,Sum(recvd_Qty)recvd_Qty from Grn_Fab  ";
        str += " Group By Po_No,PO_id";
        str += " )G On PO.po_no=G.Po_no and PO.id=G.PO_id ";
        str += " Left Join Fabric		F on Po.Fabric=F.id";
        str += " Left Join [Print]		P on Po.[Print]=P.id";
        str += " Left Join Quality		Q on Po.Quality=Q.id ";
        str += " Left Join COLOUR		C on Po.Colour=C.id ";
        //str += " where PO.Po_no in(select item from dbo.split('" + PONos + "',',')) 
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
        str += " select case when Left(GST_NO,2)=@CheckGST1 then 'C' ";
        str += " else 'I' end CheckGSTType from PTY_MT where id=" + Vendor + " ";

        string GstType = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return GstType;
    }
    #endregion
}