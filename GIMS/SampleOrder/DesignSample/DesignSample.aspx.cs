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

public partial class SampleOrder_DesignSample_DesignSample : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Compcode = string.Empty;
        string LoginName = string.Empty;
        string IPAddress = string.Empty;
        int BoughtOwn = 2;
        Compcode = Session["CookieConnection"].ToString();
        if (Request.QueryString["BoughtOwn"] != null)
            BoughtOwn = int.Parse(Request.QueryString["BoughtOwn"].ToString());
        LoginName = Session["LoginName"].ToString();

        string str = "Select top 1 convert(varchar(20),DDate, 106)  CDate from DaysList";
        str += " where Holiday=0  and DDate<=GETDATE() order by DDate desc";
        var ChallanDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        IPAddress = Request.UserHostAddress;
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + LoginName + "','"
            + IPAddress + "'," + BoughtOwn + ",'" + ChallanDate + "');", true);
    }

    #region Generate Reference No
    [WebMethod]
    public static string GenerateRefNo()
    {

        string str = String.Empty;
        string NewRefNo = String.Empty;
        str = "Select dbo.ol_GenrateSampleOrder()";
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

    #region Save Sample GridData
    [WebMethod]
    public static string SaveSampleOrder(GeneralGridJdata[] GridJdata, string Save, string BoughtOwn)
    {
        string ret = "0";

        string RefNo = GridJdata[0].RefNo;
        string BuyerId = GridJdata[0].BuyerId;
        string CompCode = GridJdata[0].CompCode;
        string str = "UPDATE EXPORT_ORDER SET Sample_Buyer='" + BuyerId + "' WHERE KEY_NUMBER='" + RefNo + "' and Compcode='" + CompCode + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        DataTable dt = new DataTable();

        try
        {
            foreach (GeneralGridJdata row in GridJdata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[21];

                paramsToStore[0] = new SqlParameter("@Ref_No", SqlDbType.VarChar);
                paramsToStore[0].Value = row.RefNo;

                paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[1].Value = row.BuyerName;

                paramsToStore[2] = new SqlParameter("@Brand", SqlDbType.VarChar);
                paramsToStore[2].Value = row.BrandId;

                paramsToStore[3] = new SqlParameter("@Desc", SqlDbType.VarChar);
                paramsToStore[3].Value = row.DescId;

                paramsToStore[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Size;

                paramsToStore[5] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                paramsToStore[5].Value = row.FabricId;

                paramsToStore[6] = new SqlParameter("@Print", SqlDbType.VarChar);
                paramsToStore[6].Value = row.PrintId;

                paramsToStore[7] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[7].Value = row.ColourId;

                paramsToStore[8] = new SqlParameter("@Quality", SqlDbType.VarChar);
                paramsToStore[8].Value = row.QualityId;

                paramsToStore[9] = new SqlParameter("@Style", SqlDbType.VarChar);
                paramsToStore[9].Value = row.Style;

                paramsToStore[10] = new SqlParameter("@PurchaseBy", SqlDbType.VarChar);
                paramsToStore[10].Value = row.PurById;

                paramsToStore[11] = new SqlParameter("@Price", SqlDbType.VarChar);
                paramsToStore[11].Value = row.Price;

                paramsToStore[12] = new SqlParameter("@Currency", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Currency;

                paramsToStore[13] = new SqlParameter("@DOP", SqlDbType.VarChar);
                paramsToStore[13].Value = row.DateOfPurchase;

                paramsToStore[14] = new SqlParameter("@UserName", SqlDbType.VarChar);
                paramsToStore[14].Value = row.LoginName;

                paramsToStore[15] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
                paramsToStore[15].Value = row.IPAddress;

                paramsToStore[16] = new SqlParameter("@Save", SqlDbType.VarChar);
                paramsToStore[16].Value = Save;

                paramsToStore[17] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[17].Value = row.CompCode;
                
                paramsToStore[18] = new SqlParameter("@remarks", SqlDbType.VarChar);
                paramsToStore[18].Value = row.remarks.ToUpper();

                paramsToStore[19] = new SqlParameter("@Season", SqlDbType.VarChar);
                paramsToStore[19].Value = row.Season;

                paramsToStore[20] = new SqlParameter("@BoughtOwn", SqlDbType.Int);
                paramsToStore[20].Value = BoughtOwn;

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPinsertSampleOrder", paramsToStore).ToString();
            }

        }
        catch
        {
        }
        return ret.ToString();

    }
    public class GeneralGridJdata
    {

        public string BuyerId { get; set; }
        public string BrandId { get; set; }
        public string FabricId { get; set; }
        public string PrintId { get; set; }
        public string ColourId { get; set; }
        public string QualityId { get; set; }
        public string DescId { get; set; }
        public string PurById { get; set; }
        public string Size { get; set; }

        public string Style { get; set; }
        public string Price { get; set; }
        public string Currency { get; set; }
        public string DateOfPurchase { get; set; }
        public string RefNo { get; set; }

        public string CompCode { get; set; }
        public string LoginName { get; set; }
        public string IPAddress { get; set; }
        public string Qty { get; set; }
        public string remarks { get; set; }
        public string Season { get; set; }
        public string BuyerName { get; set; }
    }
    #endregion

    #region Generate GRN NO
    [WebMethod]
    public static string GenerateSampleChallan(string CompCode, string Party)
    {
        string str = String.Empty;
        string NewChallan = String.Empty;
        str = "Select dbo.[OL_GenerateSampleChallan]('" + CompCode + "'," + Party + ",'Order','')";
        NewChallan = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewChallan;
    }
    #endregion

    #region Save Sample GridData
    [WebMethod]
    public static string SaveChallan(ChallanDetail[] challandetail, string Party, string Date, string Compcode,string LoginName)
    {
        string ret = "0";
        var challanno = GenerateSampleChallan(Compcode, Party);
        DataTable dt = new DataTable();
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                foreach (ChallanDetail row in challandetail.ToList())
                {
                    SqlParameter[] paramsToStore = new SqlParameter[15];
                    paramsToStore[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                    paramsToStore[0].Value = challanno;
                    paramsToStore[1] = new SqlParameter("@Party", SqlDbType.VarChar);
                    paramsToStore[1].Value = Party;
                    paramsToStore[2] = new SqlParameter("@Issue_Date", SqlDbType.VarChar);
                    paramsToStore[2].Value = Date;
                    paramsToStore[3] = new SqlParameter("@Ref_By", SqlDbType.VarChar);
                    paramsToStore[3].Value = row.RefBy;
                    paramsToStore[4] = new SqlParameter("@Returnable", SqlDbType.VarChar);
                    paramsToStore[4].Value = row.retvalue;
                    paramsToStore[5] = new SqlParameter("@RetDate", SqlDbType.VarChar);
                    paramsToStore[5].Value = null;
                    paramsToStore[6] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                    paramsToStore[6].Value = row.Remarks;
                    paramsToStore[7] = new SqlParameter("@UserName", SqlDbType.VarChar);
                    paramsToStore[7].Value = LoginName;
                    paramsToStore[8] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
                    paramsToStore[8].Value = HttpContext.Current.Request.UserHostAddress;
                    paramsToStore[9] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                    paramsToStore[9].Value = Compcode;
                    paramsToStore[10] = new SqlParameter("@EmailId", SqlDbType.VarChar);
                    paramsToStore[10].Value = "";
                    paramsToStore[11] = new SqlParameter("@RefNo", SqlDbType.VarChar);
                    paramsToStore[11].Value = row.RefNo;
                    paramsToStore[12] = new SqlParameter("@SampleType", SqlDbType.VarChar);
                    paramsToStore[12].Value = row.SampleType;
                    paramsToStore[13] = new SqlParameter("@Qty", SqlDbType.VarChar);
                    paramsToStore[13].Value = row.Qty;
                    paramsToStore[14] = new SqlParameter("@Rate", SqlDbType.VarChar);
                    paramsToStore[14].Value = row.Rate;
                    ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "OL_SPinsertIssueChallan", paramsToStore).ToString();
                }
                trans.Commit();
            }
            catch
            {
                trans.Rollback();
            }
        }
        conn.Close();

        return challanno.ToString();
    }

    public class ChallanDetail
    {
        public string challanno { get; set; }
        public string Party { get; set; }
        public string IssueDate { get; set; }
        public string RefBy { get; set; }
        public string retvalue { get; set; }
        public string Remarks { get; set; }
        public string Compcode { get; set; }
        public string EmailId { get; set; }
        public string RefNo { get; set; }
        public string SampleType { get; set; }
        public string Qty { get; set; }
        public string Rate { get; set; }
        public string Returnable { get; set; }
    }

    #endregion

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindSampleOrder(string Universalsearch, string BoughtOwn, string Selbuyer, string SelBrand
        , string SelStyle, string SelMerchant, string FromDate, string ToDate, string Unit, string Type)
    {
        var LoginName = HttpContext.Current.Session["LoginName"].ToString();
        Unit = HttpContext.Current.Session["CookieConnection"].ToString();
        //  SelMerchant += "," + LoginName; TOTAL_QUANTITY

        DataTable dt = new DataTable();
        GGWebService WService = new GGWebService();
        dt = WService.GetPermissions("DESIGNSAMPLE", LoginName);

        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'VIEWALL' ";
        var RT = (Dv.Count == 0 ? 0 : 1);
        if (RT == 0)
            SelMerchant += "," + LoginName;

        string str = "OL_SPBindOrderDetail '" + FromDate + "','" + ToDate + "','" + Universalsearch + "','" + Selbuyer + "','" + SelBrand
            + "','" + SelStyle + "','" + SelMerchant + "','','" + Unit + "','1'," + Type;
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
    public static Bind_table[] BindDatatable(string Refno, string CompCode)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";

        str = "Select * from OL_TblSampleBuyerOrder where Ref_No='" + Refno + "' and Compcode ='" + CompCode + "'  order by Ref_No asc";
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

    #region view history
    [WebMethod]
    public static string ViewHistory(string CompCode, string Refno)
    {
        string ret = "0";
        StringBuilder ReportString = new StringBuilder();
        try
        {
            ////string str = "Select PR.N_CompCode,P.Alias,O.challanNo,convert(varchar,O.challandt,106) challandt,convert(varchar,O.TransDate,106) EntryDate,S.UserName  ";
            ////str += " from Ol_SampleIssueTransaction O ";
            ////str += " 	left join PREMISES PR on PR.CompCode = O.Compcode ";
            ////str += " 	left join Ol_SampleIssue S on O.challanNo = S.ChallanNo ";
            ////str += " 	Left join PTY_MT P on P.Id = S.Party ";
            ////str += " where S.Ref_No ='" + Refno + "' ";//and S.CompCode ='" + CompCode + "'";


            string str = " Select case when O.RecDate is null then  PR.N_CompCode else P.Alias end N_CompCode ";
            str += ", case when O.RecDate is null then P.Alias else PR.N_CompCode end Alias";
            str += ",case when O.RecDate is null then O.challanNo else '' end challanNo";
            str += ",case when O.RecDate is null then convert(varchar,O.challandt,106) else '' end challandt";
            str += ",convert(varchar,O.RecDate,106) RecDate ,O.Remark,convert(varchar,O.TransDate,106) EntryDate,S.UserName  ";
            str += "from Ol_SampleIssueTransaction O ";
            str += " 	left join PREMISES PR on PR.CompCode = O.Compcode ";
            str += " 	left join Ol_SampleIssue S on O.challanNo = S.ChallanNo";
            str += " 	Left join PTY_MT P on P.Id = S.Party ";
            str += " where S.Ref_No ='" + Refno + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            ReportString.Append(" <table id='MainTable' width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
            ReportString.Append(" <thead>");
            ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
            ReportString.Append(" <td align='right' valign='top' style='font-weight: bold;'></td>");
            ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>From</td>");
            ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>To</td>");
            ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Challan#</td>");
            ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Challan dt</td>");
            ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Return dt</td>");
            ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Remark</td>");
            ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Entry dt</td>");
            ReportString.Append(" <td align='left' valign='top' style='font-weight: bold;'>Entry By</td>");
            ReportString.Append(" </tr> </thead> <tbody>");
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' > </td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["N_CompCode"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Alias"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["challanNo"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["challandt"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["RecDate"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Remark"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["EntryDate"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["UserName"].ToString() + "</td>");
                ReportString.Append(" </tr> ");
            }
            ReportString.Append("</tbody></table>");
        }
        catch
        {
        }
        return ReportString.ToString();
    }
    #endregion

}