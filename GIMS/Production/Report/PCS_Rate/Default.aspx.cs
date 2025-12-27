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

public partial class Production_New_Entry_Order_PCS_Rate_Default : System.Web.UI.Page
{
    #region Load Event
    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {


        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string UserId = "0";


        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        UserId = Session["UID"].ToString();

        int EditRight = 0;

        DataTable dtt = ggService.GetPermissions("PCSRATE", Username);
        DataView EditPermission = new DataView();
        EditPermission = dtt.DefaultView;
        EditPermission.RowFilter = "PermissionName = 'EDIT' ";
        if (EditPermission.Count > 0)
        {
            EditRight = 1;
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "','" + Company + "','" + Factory + "','" + Username + "','" + Compname + "','" + UserId + "','" + EditRight + "');", true);

    }
    #endregion
    #region Bind  Line No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindLineNo(string CompCode, string Date)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            //str = "Select P.[lineNo] Id,L.[lineNo] from Production P ";
            //str += " Left Join [lineNo] L on P.[lineNo]=L.Id ";
            //str += " where P.Compcode='" + CompCode + "' and  Ch_Ord_Dt='" + Date + "' and ISNULL(P.[lineNo],0)<>0 and P.poprocesstype=5 Group by P.[lineNo],L.[lineNo]";

            str = " Select id,[lineNo] from [lineNo] where Process = 'Sewing' and compcode ='" + CompCode + "' and isnull(LineClose,0) = 0 Order By [lineNo]";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon DComonDet = new CCommon();
                    DComonDet.DataId = dtrow["Id"].ToString();
                    DComonDet.DataValue = dtrow["lineNo"].ToString();

                    details.Add(DComonDet);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind  Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle(string CompCode, string Date, string LineId)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " Select EOD.Style Id,S.STYLENO  from Production P ";
            str += "Left Join Export_Order_Detail EOD ON P.edpNo=EOD.EDP_NUMBER ";
            str += " Left Join  Style S on S.id=EOD.Style ";
            str += " Where P.Compcode='" + CompCode + "' and  P.[lineNo]=" + LineId + " and Ch_Ord_Dt='" + Date + "' and P.poprocesstype=5 ";
            str += " Group by EOD.Style ,S.STYLENO ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon DComonDet = new CCommon();
                    DComonDet.DataId = dtrow["Id"].ToString();
                    DComonDet.DataValue = dtrow["STYLENO"].ToString();
                    details.Add(DComonDet);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind  Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer(string CompCode, string Date, string LineId, string Style)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            //str = " Select EO.BUYER_NAME Id,PMT.Alias from Production P ";
            //str += " Left Join Export_Order EO ON P.keyNo=EO.KEY_NUMBER ";
            //str += " Left Join Export_Order_Detail EOD ON P.edpNo=EOD.EDP_NUMBER ";
            //str += " Left Join  PTY_MT PMT on PMT.id=EO.BUYER_NAME ";
            //str += " Where P.CompCode='" + CompCode + "' and P.[lineNo]=" + LineId + " and Ch_Ord_Dt='" + Date + "'  and EOD.Style='" + Style + "' and P.poprocesstype=5 ";
            //str += " Group by  EO.BUYER_NAME ,PMT.Alias ";

            str = " Select EO.BUYER_NAME Id,PMT.Alias from  Export_Order EO ";
            str += " Left Join  PTY_MT PMT on PMT.id=EO.BUYER_NAME ";
            str += " Where EO.ORDER_DATE >= '01-Apr-2018' ";
            str += " Group by EO.BUYER_NAME ,PMT.Alias Order by PMT.Alias ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon DComonDet = new CCommon();
                    DComonDet.DataId = dtrow["Id"].ToString();
                    DComonDet.DataValue = dtrow["Alias"].ToString();

                    details.Add(DComonDet);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind  Operator
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindOperator(string CompCode, string Date, string LineId, string Style, string Buyer)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " Select ltrim(Rtrim(PayCode)) PayCode, Empl_Name +' ( ' + ltrim(Rtrim(PayCode)) +' ) ' Empl_Name  from  ";
            str += "  Vw_SaviorTimeRegister where DateOffice  = '" + Date + "' And compCode = '" + CompCode + "' ";
            str += "  and Costing_Head = 'SEWING' and descrip2 like '%OPERATOR%' order by Empl_Name ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon DComonDet = new CCommon();
                    DComonDet.DataId = dtrow["PayCode"].ToString();
                    DComonDet.DataValue = dtrow["Empl_Name"].ToString();

                    details.Add(DComonDet);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind  Operation
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindOperation(string CompCode, string Date, string LineId, string Style, string Buyer)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " Select Operation from VIEW_OPERATION_BREAKDOWN1 WHERE SPLAttach <> 'N' ";
            str += "  and BUYERId ='" + Buyer + "' AND   STYLEId =" + Style + " ";
            str += " Group by Operation ";
            str += " ORDER BY Operation ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon DComonDet = new CCommon();
                    DComonDet.DataId = dtrow["Operation"].ToString();
                    DComonDet.DataValue = dtrow["Operation"].ToString();

                    details.Add(DComonDet);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind  M/C
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindMC(string CompCode, string Date, string LineId, string Style, string Buyer)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " Select MacType from VIEW_OPERATION_BREAKDOWN1 WHERE SPLAttach <> 'N' and  isnull(MacType,'')<>'' ";
            str += "  and BUYERId ='" + Buyer + "' AND   STYLEId =" + Style + " ";
            str += " Group by MacType ";
            str += " ORDER BY MacType ";



            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon DComonDet = new CCommon();
                    DComonDet.DataId = dtrow["MacType"].ToString();
                    DComonDet.DataValue = dtrow["MacType"].ToString();

                    details.Add(DComonDet);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Save Record
    [WebMethod]
    public static string SaveRecord(string Compcode, string Date, string LineNo, string Style, string Buyer, string OperatorCode, string OperationName
        , string MCHead, string Qty, string Price, string TotalAmt, string Mode, string Username, string OldOperatorCode, string OldOperationName
        , string OldMCHead)
    {
        string ret = "0", str = "";
        if (Mode == "0")
        {
            string strDup = "Select Count(*) from TblPCSRate where Operator_Code='" + OperatorCode + "' and Operation_Name=";
            strDup += "'" + OperationName + "' and MCHead='" + MCHead + "' and Prod_Date = '" + Date + "' and Compcode = '" + Compcode + "' and Line_No = '" + LineNo + "' ";
            int CountRec = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDup).ToString());
            if (CountRec > 0)
            {
                return ret.ToString() + "#1";
            }
        }

        if (Mode == "0")
        {
            string[] split = OperatorCode.Split(',', ' ');

            foreach (string item in split)
            {

                str = " insert into TblPCSRate (Compcode,Prod_Date,Line_No,Style,Buyer,Operator_Code,Operation_Name,MCHead,Qty,Price,Total_Amt,Username,DTTM) ";
                str += " values ('" + Compcode + "','" + Date + "','" + LineNo + "','" + Style + "','" + Buyer + "', '" + item + "','" + OperationName + "' ";
                str += ",'" + MCHead + "', '" + Qty + "', '" + Price + "','" + TotalAmt + "','" + Username + "',getdate()) ";

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            }
        }
        else
        {
            str = " Update TblPCSRate set Line_No='" + LineNo + "' ,Style='" + Style + "',Buyer='" + Buyer + "',Operation_Name='" + OperationName + "'";
            str += ",Operator_Code='" + OperatorCode + "',MCHead='" + MCHead + "',Qty='" + Qty + "',Price='" + Price + "',Total_Amt='" + TotalAmt + "'";
            //str += " where Operator_Code='" + OperatorCode + "'  and Compcode='" + Compcode + "'";
            str += " where Operator_Code='" + OldOperatorCode + "' and Operation_Name=";
            str += "'" + OldOperationName + "' and MCHead='" + OldMCHead + "' and Prod_Date = '" + Date + "' and Compcode = '" + Compcode + "' and Line_No = '" + LineNo + "' ";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            str = " insert into [TblPCSRatelog]( MainID,Prod_Date,Line_No,Style,Buyer,Operator_Code,Operation_Name,MCHead,Qty,Price ";
            str += " ,Total_Amt,Compcode,Username,DTTM,UpdateDate,UpdateUser) ";
            str += " Select id,Prod_Date,Line_No,Style,Buyer,Operator_Code,Operation_Name,MCHead,Qty,Price,Total_Amt ";
            str += " ,Compcode,Username,DTTM,GETDATE(),'" + Username + "' from TblPCSRate where ";
            str += "  Operator_Code='" + OperatorCode + "' and Operation_Name=";
            str += "'" + OperationName + "' and MCHead='" + MCHead + "' and Prod_Date = '" + Date + "' and Compcode = '" + Compcode + "' and Line_No = '" + LineNo + "' ";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        }

        //str = " insert into TblPCSRate (Prod_Date,Line_No,Style,Buyer,Operator_Code,Operation_Name,MCHead,Qty,Price,Total_Amt) ";
        //str += " values ('" + Date + "','" + LineNo + "','" + Style + "','" + Buyer + "', '" + OperatorCode + "','" + OperationName + "' ";
        //str += ",'" + MCHead + "', '" + Qty + "', '" + Price + "','" + TotalAmt + "') ";




        return ret.ToString() + "#0";
    }
    #endregion
    #region Bind Grid
    [WebMethod]

    public static List<Dictionary<string, object>> BindGrid(string Compcode,
         string Date, string LineNo, string Style, string Buyer, string OperatorCode, string OperationName, string MCHead)
    {

        DataTable dt = null;
        string str = "";

        str = " Select Convert(varchar(15),M.Prod_Date,106) Prod_Date ,M.Line_No LineId,M.Style StyleId ,M.Buyer";
        str += " BuyerId,M.Operator_Code,M.Operation_Name,M.MCHead,M.Qty,M.Price,M.Total_Amt , ";
        str += " S.STYLENO,P.Alias Buyer,L.[lineNo],V.Empl_name  ";
        str += " ,case when convert(varchar(15),Dttm,106)=convert(varchar(15),getdate(),106) then 1 else 0 end Valid ";
        str += " ,M.Operator_Code OldOperator_Code,M.MCHead OldMCHead,Operation_Name OldOperation_Name ";
        str += " ,MCHead OldMCHead ";
        str += " from TblPCSRate	 M ";
        str += " Left Join Style	 S   on M.Style=S.Id ";
        str += " Left Join PTY_MT    P      on M.Buyer=P.Id ";
        str += " Left Join [lineNo]  L      on M.Line_No=L.Id ";
        str += " Left Join Vw_SaviorTimeRegister	V on M.Operator_Code=v.Paycode  and Costing_Head = 'SEWING' and descrip2 ='OPERATOR' and M.Prod_Date=V.DateOffice";
        str += " Where M.Compcode='" + Compcode + "' and  Prod_Date='" + Date + "' and ('" + LineNo + "'='' or  M.Line_No='" + LineNo + "')";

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
    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Compcode,
         string Date, string LineNo, string Style, string Buyer, string OperatorCode, string OperationName, string MCHead, string RepType, string FDate, string TDate)
    {
        string strRep = "";
        if (RepType == "0")
            strRep = DetailedReport(Compcode, Date, LineNo, Style, Buyer, OperatorCode, OperationName, MCHead, RepType, FDate, TDate);
        else
            strRep = MonthWiseReport(Compcode, Date, LineNo, Style, Buyer, OperatorCode, OperationName, MCHead, RepType, FDate, TDate);

        return strRep;
    }

    public static string DetailedReport(string Compcode,
         string Date, string LineNo, string Style, string Buyer, string OperatorCode, string OperationName, string MCHead, string RepType, string FDate, string TDate)
    {
        DataTable dt = null;
        string str = "";

        str = " Select Convert(varchar(15),M.Prod_Date,106) Prod_Date ,M.Line_No LineId,M.Style StyleId ,M.Buyer";
        str += " BuyerId,M.Operator_Code,M.Operation_Name,M.MCHead,M.Qty,M.Price,M.Total_Amt , ";
        str += " S.STYLENO,P.Alias Buyer,L.[lineNo],V.Empl_name  ";
        str += " from TblPCSRate	 M ";
        str += " Left Join Style	 S   on M.Style=S.Id ";
        str += " Left Join PTY_MT    P      on M.Buyer=P.Id ";
        str += " Left Join [lineNo]  L      on M.Line_No=L.Id ";
        str += " Left Join Vw_SaviorTimeRegister	V on M.Operator_Code=v.Paycode  and Costing_Head = 'SEWING' and descrip2 ='OPERATOR' and M.Prod_Date=V.DateOffice";
        str += " Where Prod_Date='" + Date + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder st = new StringBuilder();
        st.AppendLine("<div style='width:100%;height:30px;font-size:15px;font-weight:bold;font-family:Arial;text-align:center;'> Daily Basis Report</div>");

        st.AppendLine("  <table id='Tblmain'  border='0' cellspacing='0' cellpadding='3'  class='cell-border tblGD' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width:100% '> ");

        st.AppendLine(" <thead border='1' > <tr style='background-color: #C0C0C0;border-bottom: 2px solid #000;' class='tablehead'> ");
        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; width:85px;min-width:80px;'>Date</th>");

        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:100px; width=100px'>Optr.Name</th>");
        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Code</th>");
        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Style#</th>");

        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; width: 180px;'>Operation Name</th>");

        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>M/C</th>");

        st.AppendLine(" <th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Out Put</th>");

        st.AppendLine(" <th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Rate</th>");

        st.AppendLine(" <th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Total Amt.</th>");

        st.AppendLine("</tr></thead><tbody>");
        decimal TotallQty = 0, TotalPrice = 0, TotTotal_Amt = 0;
        foreach (DataRow dtrow in dt.Rows)
        {
            st.AppendLine("<tr>");
            st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dtrow["Prod_Date"] + " </td>");

            st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dtrow["Empl_name"] + " </td>");

            st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dtrow["Operator_Code"] + " </td>");

            st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dtrow["STYLENO"] + " </td>");

            st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dtrow["Operation_Name"] + " </td>");

            st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dtrow["MCHead"] + " </td>");

            st.AppendLine("<td valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + float.Parse(dtrow["Qty"].ToString()).ToString("#####0.00") + " </td>");

            st.AppendLine("<td  valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + float.Parse(dtrow["Price"].ToString()).ToString("#####0.00") + " </td>");

            st.AppendLine("<td valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + float.Parse(dtrow["Total_Amt"].ToString()).ToString("#####0.00") + " </td>");

            st.AppendLine("</tr>");

            TotallQty += Convert.ToDecimal(dtrow["Qty"].ToString());
            TotalPrice += Convert.ToDecimal(dtrow["Price"].ToString());
            TotTotal_Amt += Convert.ToDecimal(dtrow["Total_Amt"].ToString());

        }

        st.AppendLine("<tr style='background: #C0C0C0'>");
        st.AppendLine("<td align='right' valign='left' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' colspan='6'>Total </td>");

        //st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'></td>");

        //st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'> </td>");

        //st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'></td>");

        //st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'> </td>");

        //st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'></td>");

        st.AppendLine("<td valign='left' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + TotallQty.ToString("#####0.00") + " </td>");

        st.AppendLine("<td  valign='left' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + TotalPrice.ToString("#####0.00") + " </td>");

        st.AppendLine("<td valign='left' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + TotTotal_Amt.ToString("#####0.00") + " </td>");

        st.AppendLine("</tr>");

        st.AppendLine("</table>");


        return st.ToString();
    }

    public static string MonthWiseReport(string Compcode,
      string Date, string LineNo, string Style, string Buyer, string OperatorCode, string OperationName, string MCHead, string RepType, string FDate, string TDate)
    {
        DataTable dt = null;
        string str = "";



        str = " Select * into #Vw_SaviorTimeRegister from Vw_SaviorTimeRegister where Compcode ='" + Compcode + "' ";
        str += " 	and DateOffice between '" + FDate + "'  and '" + TDate + "' and descrip2 ='OPERATOR'  and Costing_Head = 'SEWING'  ";

        str += "   Select S.STYLENO +' - Line : ' +L.[lineNo] Style, M.Operator_Code,V.Empl_name,sum(M.Total_Amt) Total_Amt   ";
        str += " from TblPCSRate	 M  ";
        str += " Left Join Style	 S   on M.Style=S.Id  ";
        str += " Left Join PTY_MT    P      on M.Buyer=P.Id  ";
        str += " Left Join [lineNo]  L      on M.Line_No=L.Id  ";
        str += " Left Join #Vw_SaviorTimeRegister	V on M.Operator_Code=v.Paycode  and Costing_Head = 'SEWING' and descrip2 ='OPERATOR' and M.Prod_Date=V.DateOffice  ";
        str += " Where M.Compcode ='" + Compcode + "' and Prod_Date between '" + FDate + "' and '" + TDate + "'";
        str += " Group by S.STYLENO,L.[lineNo],M.Operator_Code,V.Empl_name";

        //str = " Select Convert(varchar(15),M.Prod_Date,106) Prod_Date ,M.Line_No LineId,M.Style StyleId ,M.Buyer";
        //str += " BuyerId,M.Operator_Code,M.Operation_Name,M.MCHead,M.Qty,M.Price,M.Total_Amt , ";
        //str += " S.STYLENO,P.Alias Buyer,L.[lineNo],V.Empl_name  ";
        //str += " ,case when convert(varchar(15),Dttm,106)=convert(varchar(15),getdate(),106) then 1 else 0 end Valid ";
        //str += " ,M.Operator_Code OldOperator_Code,M.MCHead OldMCHead,Operation_Name OldOperation_Name ";
        //str += " ,MCHead OldMCHead ";
        //str += " from TblPCSRate	 M ";
        //str += " Left Join Style	 S   on M.Style=S.Id ";
        //str += " Left Join PTY_MT    P      on M.Buyer=P.Id ";
        //str += " Left Join [lineNo]  L      on M.Line_No=L.Id ";
        //str += " Left Join Vw_SaviorTimeRegister	V on M.Operator_Code=v.Paycode  and Costing_Head = 'SEWING' and descrip2 ='OPERATOR' and M.Prod_Date=V.DateOffice";
        //str += " Where M.Compcode='" + Compcode + "' and  Prod_Date='" + Date + "' and ('" + LineNo + "'='' or  M.Line_No='" + LineNo + "')";



        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder st = new StringBuilder();
        st.AppendLine("<div style='width:500px;height:30px;font-size:15px;font-weight:bold;font-family:Arial;text-align:center'> <div Style='width:150px;float:left;text-align:left;'> Summary Report </div> <div Style='width:190px;float:right;text-align:right;'>" + FDate + "-" + TDate + "</div></div>");

        st.AppendLine("  <table id='Tblmain'  border='0' cellspacing='0' cellpadding='3'  class='cell-border tblGD' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width:500px '> ");

        st.AppendLine(" <thead border='1' > <tr style='background-color: #C0C0C0;border-bottom: 1px solid #000;' class='tablehead'> ");

        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=250px>Operator Name</th>");

        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:100px; width=100px'>Empl. Code</th>");

        st.AppendLine(" <th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Total Amount</th>");

        st.AppendLine("</tr></thead><tbody>");

        decimal TotalAmt = 0, Amt = 0;
        string StyleGroup = "";
        foreach (DataRow dtrow in dt.Rows)
        {
            if (StyleGroup != dtrow["Style"].ToString())
            {
                if (StyleGroup != "")
                {
                    st.AppendLine("<tr>");
                    st.AppendLine("<td align='left' colspan=2 valign='left' style='font-weight: bold;text-align:right;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>Total </td>");
                    st.AppendLine("<td valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + Amt.ToString("#####0.00") + " </td>");
                    st.AppendLine("</tr>");
                    Amt = 0;
                }

                StyleGroup = dtrow["Style"].ToString();

                st.AppendLine("<tr style='background-color: #C0C0C0;'>");
                st.AppendLine("<td align='left' colspan=3 valign='left' style='font-weight:bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + StyleGroup + " </td>");
                st.AppendLine("</tr>");

            }
            st.AppendLine("<tr>");
            st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dtrow["Empl_name"] + " </td>");
            st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dtrow["Operator_Code"] + " </td>");
            st.AppendLine("<td valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + float.Parse(dtrow["Total_Amt"].ToString()).ToString("#####0.00") + " </td>");
            st.AppendLine("</tr>");

            Amt += Convert.ToDecimal(dtrow["Total_Amt"].ToString());
            TotalAmt += Convert.ToDecimal(dtrow["Total_Amt"].ToString());

        }

        st.AppendLine("<tr>");
        st.AppendLine("<td align='left' colspan=2 valign='left' style='font-weight: bold;text-align:right;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>Total </td>");
        st.AppendLine("<td valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + Amt.ToString("#####0.00") + " </td>");
        st.AppendLine("</tr>");


        st.AppendLine("<tr style='background-color: #C0C0C0;border: 1px solid #000;'>");
        st.AppendLine("<td align='right' valign='left' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' colspan='2'> Grand Total </td>");
        //st.AppendLine("<td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'> </td>");
        st.AppendLine("<td valign='left' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;text-align:right'>" + TotalAmt.ToString("#####0.00") + " </td>");
        st.AppendLine("</tr>");

        return st.ToString();
    }
    #endregion
    #region Get Production Qty
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetQty(string Compcode,
         string Date, string LineNo, string Style, string Buyer, string OperatorCode, string OperationName, string MCHead, string Mode)
    {

        DataTable dt = new DataTable();
        string str = "", Prod_Qty = "0";

        str = " Select EOD.Style Id,S.STYLENO";
        // str += "  ,Sum(P.s1+P.s2+P.s3+P.s4+P.s5+p.s6+P.S7+P.S8+P.S9+P.s10+P.S11+P.S12+P.S13+P.S14+P.S15) Qty,isnull(TPR.CurrTotQty,0)  CurrTotQty  ";
        str += " ,Sum( 	(case when P.poProcessType=4 then P.s1+P.s2+P.s3+P.s4+P.s5+p.s6+P.S7+P.S8+P.S9+P.s10+P.S11+P.S12+P.S13+P.S14+P.S15 else 0 end) ";
        str += "- (case when P.poProcessType in (40,45) then P.s1+P.s2+P.s3+P.s4+P.s5+p.s6+P.S7+P.S8+P.S9+P.s10+P.S11+P.S12+P.S13+P.S14+P.S15 else 0 end) ) Qty ";
        str += " ,isnull(TPR.CurrTotQty,0)  CurrTotQty    ";

        str += "  from Production P  ";
        str += "  Left join PTY_MT PM on PM.Id = P.party ";
        str += "  Left join PREMISES PR on PR.Id = PM.PREMISES ";
        str += "  Left Join Export_Order_Detail EOD ON P.edpNo=EOD.EDP_NUMBER   ";
        str += "  Left Join  Style S on S.id=EOD.Style  ";

        str += "  left join (Select Style,sum(Qty) CurrTotQty from TblPCSRate where Compcode='" + Compcode + "' and Prod_Date <= '" + Date + "' ";
        str += "    and Style='" + Style + "' and Buyer='" + Buyer + "'";
        str += "  and  Operation_Name='" + OperationName + "'  and  MCHead='" + MCHead + "'  and ";
        str += "  ('" + Mode + "'='0'  or ( Operator_Code<>'" + OperatorCode + "'))   ";

        //str += "  ('" + Mode + "'='0'  or (Style<>'" + Style + "' or Line_No<>" + LineNo + " ";
        //str += "  or Operation_Name<>'" + OperationName + "' or MCHead<>'" + MCHead + "' )) ";

        str += " Group by Style) TPR on TPR.Style= EOD.Style ";
        str += "  Where PR.Compcode='" + Compcode + "' ";
        //str += "  and Ch_Ord_Dt <= '" + Date + "' and ('" + Style + "'='' or EOD.Style='" + Style + "')  and P.poProcessType in (4,40,45)     ";
        str += "  and Ch_Ord_Dt <= '" + Date + "' and  EOD.Style='" + Style + "' and P.poProcessType in (4,40,45)     ";
        str += "  Group by EOD.Style ,S.STYLENO,isnull(TPR.CurrTotQty,0) ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        return dt.Rows[0]["Qty"].ToString() + "#" + dt.Rows[0]["CurrTotQty"].ToString();
    }
    #endregion

    #region Common Class
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Qty { get; set; }
    }
    #endregion
}