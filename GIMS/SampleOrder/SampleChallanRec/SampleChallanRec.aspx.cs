using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SampleOrder_SampleChallanRec : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string Compcode = string.Empty;
        string LoginName = string.Empty;
        string IPAddress = string.Empty;
        int BoughtOwn = 3;
        string WindowUsername = string.Empty;
        string Company = string.Empty;
        string EditRight = "1";

        Compcode = Session["CookieConnection"].ToString();
        if (Request.QueryString["BoughtOwn"] != null)
            BoughtOwn = int.Parse(Request.QueryString["BoughtOwn"].ToString());

        LoginName = Session["LoginName"].ToString();
        IPAddress = HttpContext.Current.Request.UserHostAddress;// System.Windows.Forms.SystemInformation.ComputerName + "-" + Request.UserHostAddress;

        WindowUsername = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString().Substring(11, System.Security.Principal.WindowsIdentity.GetCurrent().Name.Length - 11);
        Company = Session["CompanyID"].ToString();

        string str = String.Empty;
        string MaxInvDt = String.Empty;

        string DesignType = "0";

        if (Request.QueryString["DesignType"] != null)
            DesignType = Request.QueryString["DesignType"].ToString();

        //str = "Select convert(varchar(15),isnull(MAX(invoice_dt),getdate()),102) from SampleOrderReceive  ";
        // MaxInvDt = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        if (LoginName.ToUpper() == "DILLIP" || LoginName.ToUpper() == "DEVELOPER")
            EditRight = "1";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + Compcode + "','" + LoginName + "','" + IPAddress +
            "'," + BoughtOwn + ",'" + WindowUsername + "','" + Company + "','" + MaxInvDt + "','" + EditRight + "','" + DesignType + "');", true);
    }
    #endregion

    #region Generate Reference No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateRefNo(string CompCode, string PartyId, string Date)
    {
        string str = String.Empty;
        string NewRefNo = String.Empty;
        str = "Select dbo.[OL_GenerateSampleChallan]('" + CompCode + "'," + PartyId + ",'Recieve','" + Date + "')";
        NewRefNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewRefNo;
    }
    #endregion

    #region Bind All Dropdown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindDropDownControl(string BindType, string FilterValue, string Dependval)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Ol_SPBindSample_Merch_order " + BindType + ",'" + FilterValue + "','" + Dependval + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();

            details.Add(DropDownDet);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }

    }
    #endregion
    #region Get CompCode
    public static string GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();

    }
    #endregion

    [WebMethod]
    public static string SaveDesignReceiving(string Challan, string CompCode, string PartyId)
    {
        var grnno = GenerateRefNo(CompCode, PartyId, DateTime.Now.ToString("dd-MMM-yyyy"));
        string str = " insert into SampleOrderReceive(CompCode,Grn_no,Grn_dt,Vendor,Buyer,Style,Key_number,Sampling_Type ,Merchant,Colour,Qty,UOM,Remarks ";
        str += " ,DTTM,CUserName,SUserName,CompName,Company,Iss_Chl_No,[TYPE],Fab_Acc,Rate,DesignType,Sample_Desc,OrderId) ";
        str += " Select '" + CompCode + "','" + grnno + "',convert(varchar,Getdate(),106),Vendor,Buyer,Style,Key_number,Sampling_Type ,Merchant,Colour,Qty,UOM,Remarks,DTTM,CUserName,SUserName,CompName,Company ";
        str += " ,ChallanNo,[TYPE],Fab_Acc,Rate,1,Sample_Desc,ID ";
        str += " from SampleOrderChallan where ChallanNo = '" + Challan + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = " update SampleOrderChallan Set DesignType=2 where ChallanNo = '" + Challan + "'  ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        return "";
    }

    #region Save Sample GridData
    [WebMethod]
    public static string SaveSampleReceiving(GeneralGridJdata[] GridJdata, string CompCode, string LoginName, string IPAddress, string remarks,
        string Status, string ChallanNo, string ChallanDate, string Company, string WindowUsername, string InvNo, string InvDate, string RoundOff
        , string GateEntryNO, string GateEntryDate, string PartyChallanNo, string PartyChallanDate, string Discount, string Billable, string AllSelIds
        , string Other_GSTPer, string OthtaxAmt, string OthNonTaxableAmt, string InvAmt
        )
    {
        string ret = "0", CheckFound = "0";

        DataTable dt = new DataTable();

        try
        {
            string strCheck = "";

            strCheck = " Declare @Fiscal_Year int";
            strCheck += " Declare @First as varchar(20) ";
            strCheck += " Declare @Second as varchar(20) ";
            strCheck += "  set @Fiscal_Year=(SELECT ( CASE WHEN DatePart(Month, getdate()) <= 3 THEN DatePart(Year, getdate()) - 1 ELSE DatePart(Year, getdate()) END))   ";
            strCheck += " set @First=(cast(@Fiscal_Year as varchar(20)) )+'-04-01' ";
            strCheck += " set @Second=(cast(@Fiscal_Year + 1 as varchar(20)) )+'-03-31' ";

            strCheck += "Select Count(*) CountRec from SampleOrderReceive where Invoice_no='" + InvNo + "'";
            strCheck += " and  Vendor='" + GridJdata[0].PartyId + "' and ('" + Status + "' = '1' or id not in(select item from dbo.split('" + AllSelIds + "',',')))";

            strCheck += "And Invoice_DT >= @First And Invoice_DT <= @Second ";

            CheckFound = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strCheck).ToString();
            if (int.Parse(CheckFound) > 0)
            {
                return "01";
            }

            foreach (GeneralGridJdata row in GridJdata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[32];

                paramsToStore[0] = new SqlParameter("@PartyId", SqlDbType.VarChar);
                paramsToStore[0].Value = row.PartyId;

                paramsToStore[1] = new SqlParameter("@Order_ID", SqlDbType.VarChar);
                paramsToStore[1].Value = row.Order_ID;

                paramsToStore[2] = new SqlParameter("@RecQty", SqlDbType.VarChar);
                paramsToStore[2].Value = row.RecQty;

                paramsToStore[3] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                paramsToStore[3].Value = ChallanNo;

                paramsToStore[4] = new SqlParameter("@Challandate", SqlDbType.VarChar);
                paramsToStore[4].Value = ChallanDate;

                paramsToStore[5] = new SqlParameter("@remarks", SqlDbType.VarChar);
                paramsToStore[5].Value = remarks.ToUpper();

                paramsToStore[6] = new SqlParameter("@Status", SqlDbType.VarChar);
                paramsToStore[6].Value = Status;

                paramsToStore[7] = new SqlParameter("@UserName", SqlDbType.VarChar);
                paramsToStore[7].Value = LoginName;

                paramsToStore[8] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
                paramsToStore[8].Value = IPAddress;

                paramsToStore[9] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[9].Value = CompCode;

                paramsToStore[10] = new SqlParameter("@Company", SqlDbType.VarChar);
                paramsToStore[10].Value = Company;

                paramsToStore[11] = new SqlParameter("@WindowUsername", SqlDbType.VarChar);
                paramsToStore[11].Value = WindowUsername;

                paramsToStore[12] = new SqlParameter("@CloseChallan", SqlDbType.VarChar);
                paramsToStore[12].Value = row.CloseChallan;

                paramsToStore[13] = new SqlParameter("@Rate", SqlDbType.Float);
                paramsToStore[13].Value = row.Rate;

                paramsToStore[14] = new SqlParameter("@GSTPer", SqlDbType.Float);
                paramsToStore[14].Value = row.GSTPer;

                paramsToStore[15] = new SqlParameter("@TotalValue", SqlDbType.Float);
                paramsToStore[15].Value = row.TotalValue;

                paramsToStore[16] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                paramsToStore[16].Value = row.HSNCode;

                paramsToStore[17] = new SqlParameter("@SACCode", SqlDbType.VarChar);
                paramsToStore[17].Value = row.SACCode;

                paramsToStore[18] = new SqlParameter("@InvNo", SqlDbType.VarChar);
                paramsToStore[18].Value = InvNo;

                paramsToStore[19] = new SqlParameter("@InvDate", SqlDbType.VarChar);
                paramsToStore[19].Value = InvDate;

                paramsToStore[20] = new SqlParameter("@RoundOff", SqlDbType.Float);
                paramsToStore[20].Value = RoundOff;

                paramsToStore[21] = new SqlParameter("@GateEntryNO", SqlDbType.VarChar);
                paramsToStore[21].Value = GateEntryNO;

                paramsToStore[22] = new SqlParameter("@GateEntryDate", SqlDbType.VarChar);
                paramsToStore[22].Value = GateEntryDate;

                paramsToStore[23] = new SqlParameter("@PartyChallanNo", SqlDbType.VarChar);
                paramsToStore[23].Value = PartyChallanNo;

                paramsToStore[24] = new SqlParameter("@PartyChallanDate", SqlDbType.VarChar);
                paramsToStore[24].Value = PartyChallanDate;

                paramsToStore[25] = new SqlParameter("@Discount", SqlDbType.Float);
                paramsToStore[25].Value = Discount;

                paramsToStore[26] = new SqlParameter("@Billable", SqlDbType.Char);
                paramsToStore[26].Value = row.Billable;

                paramsToStore[27] = new SqlParameter("@RecId", SqlDbType.Int);
                paramsToStore[27].Value = (Status == "1" ? "0" : row.RecId);

                paramsToStore[28] = new SqlParameter("@Other_GSTPer", SqlDbType.Int);
                paramsToStore[28].Value = Other_GSTPer;

                paramsToStore[29] = new SqlParameter("@OthtaxAmt", SqlDbType.Float);
                paramsToStore[29].Value = OthtaxAmt;

                paramsToStore[30] = new SqlParameter("@OthNonTaxableAmt", SqlDbType.Float);
                paramsToStore[30].Value = OthNonTaxableAmt;

                paramsToStore[31] = new SqlParameter("@InvAmt", SqlDbType.Float);
                paramsToStore[31].Value = InvAmt;


                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Ol_SPRecieveSampleChallan", paramsToStore).ToString();

            }

        }
        catch
        {
        }
        return ret.ToString();

    }
    public class GeneralGridJdata
    {
        public string PartyId { get; set; }
        public string Order_ID { get; set; }
        public string RecQty { get; set; }
        public string CloseChallan { get; set; }
        public string Rate { get; set; }
        public string GSTPer { get; set; }
        public string TotalValue { get; set; }
        public string HSNCode { get; set; }
        public string SACCode { get; set; }
        public string RecId { get; set; }
        public string Billable { get; set; }

    }
    #endregion

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindSampleOrder(string Status, string FromDate, string ToDate
        , string CompCode, string DesignType)
    {
        string NewStatus = "Pending";

        if (Status == "2")
        {
            NewStatus = "Returnable";
        }
        if (Status == "3")
        {
            NewStatus = "Posted";
        }
        DataTable dt = null;
        string str = "OL_SPBindSampleRecChallan '" + CompCode + "','" + NewStatus + "','" + FromDate + "','" + ToDate + "','','" + DesignType + "'";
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

    #region Bind Table
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]//string Ref_no
    public static Bind_table[] BindDatatable(string Refno)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";


        str = "Select * from OL_TblSampleBuyerOrder where Ref_No='" + Refno + "'  order by Ref_No asc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.Ref_no = dtrow["Ref_no"].ToString();
            tbl.Pic1 = dtrow["Pic1"].ToString();
            tbl.Pic2 = dtrow["Pic2"].ToString();
            tbl.Pic3 = dtrow["Pic3"].ToString();
            tbl.Id = dtrow["Id"].ToString();
            details.Add(tbl);
        }
        return details.ToArray();
    }
    public class Bind_table
    {
        public string Ref_no { get; set; }
        public string Pic1 { get; set; }
        public string Pic2 { get; set; }
        public string Pic3 { get; set; }
        public string Id { get; set; }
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
    #region Close challan
    [WebMethod]
    public static string CloseChallan(string Order_ID)
    {
        string str = "update SampleOrderChallan set Challan_Close='Y' where ID='" + Order_ID + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return "1";
    }
    #endregion
    #region Class Declaration
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind:Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string FromDate, string ToDate, string CompCode, string ChallanNo)
    {
        DataTable dt = new DataTable();
        string NewStatus = "Pending";
        NewStatus = "Returnable";

        string strQuery = "OL_SPBindSampleRecChallan '" + CompCode + "','" + NewStatus + "','" + FromDate + "','" + ToDate + "','" + ChallanNo + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).Tables[0];

        if (dt.Rows.Count == 0)
            return "0";

        StringBuilder str = new StringBuilder();

        str.Append("<table id='TblReport'  border='1' cellspacing='0' cellpadding='0'");
        str.Append("style='font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse; border-bottom: solid; min-width:1100px;width:1200px'>");

        str.Append("<tr style='background: #c7c7c7;height:20px;'>");
        str.Append("<th style='text-align:left;font-size:12px' rowspan='2'>Challan No<br/>Challan Dt</th>");
        str.Append("<th style='text-align:left;font-size:12px' rowspan='2'>Buyer</th>");
        str.Append("<th style='text-align:left;font-size:12px' rowspan='2'>Style</th>");
        str.Append("<th style='text-align:left;font-size:12px' rowspan='2'>Key Number</th>");
        str.Append("<th style='text-align:left;font-size:12px' rowspan='2'>SamplingType</th>");
        str.Append("<th style='text-align:left;font-size:12px' rowspan='2'>Merchant</th>");
        str.Append("<th style='text-align:left;font-size:12px' rowspan='2'>Item</th>");
        str.Append("<th style='text-align:right;font-size:12px' rowspan='2'>Rate</th>");
        str.Append("<th style='text-align:right;font-size:12px' rowspan='2'>Qty</th>");
        str.Append("<th style='text-align:center;font-size:12px' colspan='4'>GST</th>");
        str.Append("<th style='text-align:left;font-size:12px' rowspan='2'>HSN Code <br/>SAC Code</th>");

        //  str.Append("<th style='text-align:center;font-size:12px;min-width:75px;'>Inv# <br/>Inv. Date<br/>Inv. Amt.</th>");

        str.Append("</tr>");
        str.Append("<tr style='background: #c7c7c7;height:20px;'>");
        str.Append("<th style='text-align:right;font-size:12px'>GST</th>");
        str.Append("<th style='text-align:right;font-size:12px'>CGST</th>");
        str.Append("<th style='text-align:right;font-size:12px'>SGST</th>");
        str.Append("<th style='text-align:right;font-size:12px'>IGST</th>");
        str.Append("</tr>");


        string MainInvNo = "";
        string MainInvDate = "";
        string MainInvAmt = "";
        string MainParty = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {

            //  MainInvNo != dt.Rows[i]["Inv_No"].ToString() && MainInvDate != dt.Rows[i]["Inv_Dt"].ToString() && MainParty != dt.Rows[i]["Party"].ToString()
            //  && MainInvAmt != dt.Rows[i]["Inv_Amt"].ToString()

            //  if (MainParty != dt.Rows[i]["Party"].ToString())

            if (MainParty != dt.Rows[i]["Party"].ToString() && MainInvNo != dt.Rows[i]["Inv_No"].ToString() && MainInvDate != dt.Rows[i]["Inv_Dt"].ToString() && MainParty != dt.Rows[i]["Party"].ToString() && MainInvAmt != dt.Rows[i]["Inv_Amt"].ToString() || i == 0)
            {

                str.Append("<tr style='height:20px;'>");
                str.Append("<td style='text-align:left;font-size: 12px;border:none;font-weight:bold;' colspan='2'>Invoice No : " + dt.Rows[i]["Inv_No"].ToString() + " </td>");
                str.Append("<td style='text-align:left;font-size: 12px;border:none;font-weight:bold;' colspan='2'>Invoice Date : " + dt.Rows[i]["Inv_Dt"].ToString() + "</td>");
                str.Append("<td style='text-align:left;font-size: 12px;border:none;font-weight:bold;'>Invoice Amt. : " + dt.Rows[i]["Inv_Amt"].ToString() + "</td>");
                str.Append("<td style='text-align:left;font-size: 12px;border:none;font-weight:bold;' colspan='9'>Party : " + dt.Rows[i]["Party"].ToString() + "</td>");
                str.Append("</tr>");


            }

            MainInvNo = dt.Rows[i]["Inv_No"].ToString();
            MainInvDate = dt.Rows[i]["Inv_Dt"].ToString();
            MainParty = dt.Rows[i]["Party"].ToString();
            MainInvAmt = dt.Rows[i]["Inv_Amt"].ToString();

            str.Append("<tr style='height:20px;'>");


            str.Append("<td style='text-align:left;font-size: 12px;'>" + dt.Rows[i]["ChallanNo"].ToString() + "<br/>" + dt.Rows[i]["ChallanDt"].ToString() + "</td>");
            str.Append("<td style='text-align:left;font-size: 12px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            str.Append("<td style='text-align:left;font-size: 12px;'>" + dt.Rows[i]["Style"].ToString() + "</td>");
            str.Append("<td style='text-align:left;font-size: 12px;'> " + dt.Rows[i]["Key_Number"].ToString() + "</td>");
            str.Append("<td style='text-align:left;font-size: 12px;'>" + dt.Rows[i]["SamplingType"].ToString() + "</td>");
            str.Append("<td style='text-align:left;font-size: 12px;'>" + dt.Rows[i]["Merchant"].ToString() + "</td>");
            str.Append("<td style='text-align:left;font-size: 12px;'>" + dt.Rows[i]["Item"].ToString() + "</td>");
            str.Append("<td style='text-align:right;font-size: 12px;'>" + dt.Rows[i]["RecRate"].ToString() + "</td>");
            str.Append("<td style='text-align:right;font-size: 12px;'>" + dt.Rows[i]["Qty"].ToString() + "</td>");
            str.Append("<td style='text-align:right;font-size: 12px;'>" + dt.Rows[i]["GSTPer"].ToString() + "</td>");
            str.Append("<td style='text-align:right;font-size: 12px;'>" + dt.Rows[i]["CGST_VAlue"].ToString() + "</td>");
            str.Append("<td style='text-align:right;font-size: 12px;'>" + dt.Rows[i]["SGST_VAlue"].ToString() + "</td>");
            str.Append("<td style='text-align:right;font-size: 12px;'>" + dt.Rows[i]["IGST_VAlue"].ToString() + "</td>");
            str.Append("<td style='text-align:left;font-size: 12px;'>" + dt.Rows[i]["HSNCode"].ToString() + "<br/>" + dt.Rows[i]["SACCode"].ToString() + "</td>");
            //  str.Append("<td style='text-align:left;font-size: 12px;'>" + dt.Rows[i]["Inv_No"].ToString() + " <br/>" + dt.Rows[i]["Inv_Dt"].ToString() + "<br/>" + dt.Rows[i]["Inv_Amt"].ToString() + "</td>");
            str.Append("</tr>");


        }

        str.Append("</table>");

        return str.ToString();
    }

    #endregion

    #region Set Dynamic Round
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string RoundNumber(decimal number, int precision)
    {
        //Double XX = Math.Round(float.Parse(number), 2, MidpointRounding.AwayFromZero);

        //return XX.ToString();

        //decimal factor = Convert.ToDecimal(Math.Pow(10, precision));
        //int sign = Math.Sign(number);
        //return (Decimal.Truncate(number * factor + 0.5m * sign) / factor).ToString();

        string str = " Select round(" + number + "," + precision + ")";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str.ToString();

    }

    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallanDate[] BindChallanDate()
    {
        List<CChallanDate> details = new List<CChallanDate>();
        DataTable dt = new DataTable();
        string str = "";
        //str = " Select Top 2 Convert(varchar,DDate,106) DDate1  from (Select GETDATE() DDate ";
        //      str += " Union All ";
        //      str += " Select MAX(Grn_dt) DDate from SampleOrderReceive  ";
        //      str += " Group by YEAR(Grn_dt),Month(Grn_dt) ";
        //      str += " ) D where DDate not in (Select DaysList.DDate from DaysList  where Holiday <> 0) ";
        //      str += " Order By DDate desc ";

        str = " Select Top 2 Convert(varchar,DDate,106) DDate1  from (Select GETDATE() DDate ";
        str += " Union All ";
        str += " Select MAX(DDate) from DaysList where DDate < DATEADD(s,-1,DATEADD(mm, DATEDIFF(m,0,DateAdd(m,-1,GETDATE()))+1,0))   ";
        str += " ) D where DDate not in (Select DaysList.DDate from DaysList  where Holiday <> 0) ";
        str += " Order By DDate desc ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CChallanDate GSTDet = new CChallanDate();
        foreach (DataRow dtrow in dt.Rows)
        {
            GSTDet = new CChallanDate();
            GSTDet.DDate = dtrow["DDate1"].ToString();
            details.Add(GSTDet);
        }
        GSTDet = new CChallanDate();
        GSTDet.DDate = "31-Mar-2020";
        details.Add(GSTDet);
        return details.ToArray();
    }

    public class CChallanDate
    {
        public string DDate { get; set; }

    }

}