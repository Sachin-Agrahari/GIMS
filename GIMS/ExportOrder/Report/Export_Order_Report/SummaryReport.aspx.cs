using DataAccess;
using GIMS.Models;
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

public partial class ExportOrder_Report_ExportOrderReport_SummaryReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string FDate = DateTime.Now.AddDays(60).ToString("dd-MMM-yyyy");
        string ReportType = "0";
        string DDate = DateTime.Now.AddDays(60).ToString("dd-MMM-yyyy");

        string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
        var ApiPort = "";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();
        if (ReportType == "1")
        {
            DDate = DateTime.Now.ToString("dd-MMM-yyyy");
            FDate = "01-Apr" + DateTime.Now.Year;
        }

        var Bud_Dashboard = "0";
        if (Request.QueryString["Bud_Dashboard"] != null)
        {
            Bud_Dashboard = Request.QueryString["Bud_Dashboard"].ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + DDate + "','" + FDate + "','"
            + ApiPort + "','" + ReportType + "','" + Bud_Dashboard + "');", true);

    }

    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCommonDropDown(string BindType, string IsBuyer, string Compcode, string FromDate,
        string ToDate, string DateFillter, string ShippedStatus, string BuyerID, string BrandID, string StyleNo, string KeyNo)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (BindType == "1")
            {
                string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
                str = "Select ID DataId, PREMISES Datavalue  from PREMISES ";
                if (HttpContext.Current.Session["UserGroupPremises"] != null && HttpContext.Current.Session["UserGroupPremises"].ToString() != "")
                    str = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in ("
                        + HttpContext.Current.Session["UserGroupPremises"].ToString() + ") order by case when Compcode = '" + CompCode + "' then 0 else 1 end, [select] desc";
                else
                    str = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by case when Compcode = '" + CompCode + "' then 0 else 1 end, [select] desc";
                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            if (BindType == "2")
            {
                //if (HttpContext.Current.Session["UserProfile"].ToString().ToUpper() == "ADMIN")
                //{
                SqlParameter[] paramsToStore = new SqlParameter[6];
                paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
                paramsToStore[0].Value = IsBuyer;
                paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[1].Size = 500;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.VarChar);
                paramsToStore[2].Value = FromDate;
                paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.VarChar);
                paramsToStore[3].Value = ToDate;
                paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
                paramsToStore[4].Value = DateFillter;
                paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[5].Value = ShippedStatus;
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "sp_SelectBuyerMarchant", paramsToStore).Tables[0];
                //}
                //else
                //{
                //    dt = GetBuyerwiseDtls_DropDown();
                //}        
            }

            if (BindType == "3")
            {
                SqlParameter[] paramsToStore = new SqlParameter[7];

                paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
                paramsToStore[0].Value = IsBuyer;
                paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[1].Size = 500;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
                paramsToStore[2].Value = FromDate;
                paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
                paramsToStore[3].Value = ToDate;
                paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
                paramsToStore[4].Value = DateFillter;
                paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[5].Value = ShippedStatus;
                paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
                paramsToStore[6].Size = 1000;
                paramsToStore[6].Value = BuyerID;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "sp_SelectBrandForBuyerWise", paramsToStore).Tables[0];

            }
            if (BindType == "4")
            {
                SqlParameter[] paramsToStore = new SqlParameter[8];
                paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
                paramsToStore[0].Value = IsBuyer;
                paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[1].Size = 500;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
                paramsToStore[2].Value = FromDate;
                paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
                paramsToStore[3].Value = ToDate;
                paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
                paramsToStore[4].Value = DateFillter;
                paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[5].Value = ShippedStatus;
                paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
                paramsToStore[6].Size = 1000;
                paramsToStore[6].Value = BuyerID;
                paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.NVarChar);
                paramsToStore[7].Value = BrandID;
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "sp_SelectStyleForBuyerWise", paramsToStore).Tables[0];
            }

            if (BindType == "5")
            {
                SqlParameter[] paramsToStore = new SqlParameter[9];

                paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
                paramsToStore[0].Value = IsBuyer;
                paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[1].Size = 500;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.VarChar);
                paramsToStore[2].Value = FromDate;
                paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.VarChar);
                paramsToStore[3].Value = ToDate;
                paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
                paramsToStore[4].Value = DateFillter;
                paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
                paramsToStore[5].Value = ShippedStatus;
                paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
                paramsToStore[6].Size = 1000;
                paramsToStore[6].Value = BuyerID;
                paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.NVarChar);
                paramsToStore[7].Value = BrandID;
                paramsToStore[8] = new SqlParameter("@Style", SqlDbType.NVarChar);
                paramsToStore[8].Size = 50;
                paramsToStore[8].Value = StyleNo;
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "sp_SelectKey_NumberForBuyerWise", paramsToStore).Tables[0];
            }


            foreach (DataRow dtrow in dt.Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow[0].ToString();
                Common.DataValue = dtrow[1].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string ShippedStatus, string RadioBtn_Buyer, string Compcode, string txt_DateFrom, string txt_DateTo, string RadioBtn_Dates
        , string BuyerID, string BrandID, string StyleID, string KeyNo)
    {
        string Key_Nos = String.Empty;

        try
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();

            cmd.Parameters.AddWithValue("@ShippedStatus", ShippedStatus);
            cmd.Parameters.AddWithValue("@Premisses", Compcode);
            cmd.Parameters.AddWithValue("@Date", txt_DateFrom);
            // if (span_DateFrom.Visible == true)
            cmd.Parameters.AddWithValue("@DateFrom", "");
            //   else
            //  cmd.Parameters.AddWithValue("@DateFrom", null);
            if (RadioBtn_Dates == "0")
                cmd.Parameters.AddWithValue("@IsPCD", 1);
            else if (RadioBtn_Dates == "1")
                cmd.Parameters.AddWithValue("@IsPCD", 2);
            else if (RadioBtn_Dates == "2")
                cmd.Parameters.AddWithValue("@IsPCD", 4);

            if (BuyerID != null && BuyerID != "0")
                cmd.Parameters.AddWithValue("@Buyer", BuyerID);
            else
                cmd.Parameters.AddWithValue("@Buyer", "");
            if (BrandID != null && BrandID != "0" && BrandID != "-Select-")
                cmd.Parameters.AddWithValue("@Brand", BrandID);
            else
                cmd.Parameters.AddWithValue("@Brand", "");

            if ((StyleID != "" && StyleID != " - Select -" && StyleID != "0"))
                cmd.Parameters.AddWithValue("@Style", StyleID);
            else
                cmd.Parameters.AddWithValue("@Style", "");

            cmd.Parameters.AddWithValue("@Key_NUmber", "");

            cmd.Parameters.AddWithValue("@ProductionPremises", "");
            cmd.Parameters.AddWithValue("@Description", "");
            cmd.Parameters.AddWithValue("@Fabric", "");
            cmd.Parameters.AddWithValue("@IDType", 1);
            cmd.Parameters.AddWithValue("@FillterType", RadioBtn_Buyer);
            Key_Nos = cmd.ExecuteScalar().ToString();
            con.Close();

        }
        catch
        {
        }

        if (KeyNo != "")
            Key_Nos = KeyNo;

        return Key_Nos.TrimEnd(',');
    }

    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    // public static Budgeting[] Get_BudgetingSummary(string Key_Numbers)
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Get_BudgetingSummary(string ShippedStatus, string RadioBtn_Buyer, string Compcode,
        string txt_DateFrom, string txt_DateTo, string RadioBtn_Dates
        , string BuyerID, string BrandID, string StyleID, string KeyNo, string RateType, string BudgetType, string BudPer, string Bud_Dashboard
        , string QtyType, string Qty, string BudgetFilter
        )
    {

        string Key_Numbers = String.Empty;

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber", con);
        cmd.CommandType = CommandType.StoredProcedure;
        con.Open();
        DataTable dt = new DataTable();

        cmd.Parameters.AddWithValue("@ShippedStatus", ShippedStatus);
        cmd.Parameters.AddWithValue("@Premisses", Compcode);
        cmd.Parameters.AddWithValue("@Date", txt_DateFrom);
        // if (span_DateFrom.Visible == true)
        cmd.Parameters.AddWithValue("@DateFrom", "");
        //   else
        //  cmd.Parameters.AddWithValue("@DateFrom", null);
        if (RadioBtn_Dates == "0")
            cmd.Parameters.AddWithValue("@IsPCD", 1);
        else if (RadioBtn_Dates == "1")
            cmd.Parameters.AddWithValue("@IsPCD", 2);
        else if (RadioBtn_Dates == "2")
            cmd.Parameters.AddWithValue("@IsPCD", 4);

        if (BuyerID != null && BuyerID != "0")
            cmd.Parameters.AddWithValue("@Buyer", BuyerID);
        else
            cmd.Parameters.AddWithValue("@Buyer", "");
        if (BrandID != null && BrandID != "0" && BrandID != "-Select-")
            cmd.Parameters.AddWithValue("@Brand", BrandID);
        else
            cmd.Parameters.AddWithValue("@Brand", "");

        if ((StyleID != "" && StyleID != " - Select -" && StyleID != "0"))
            cmd.Parameters.AddWithValue("@Style", StyleID);
        else
            cmd.Parameters.AddWithValue("@Style", "");

        //if(KeyNo != "")
        cmd.Parameters.AddWithValue("@Key_NUmber", KeyNo);

        cmd.Parameters.AddWithValue("@ProductionPremises", "");
        cmd.Parameters.AddWithValue("@Description", "");
        cmd.Parameters.AddWithValue("@Fabric", "");
        cmd.Parameters.AddWithValue("@IDType", 1);
        cmd.Parameters.AddWithValue("@FillterType", RadioBtn_Buyer);
        cmd.Parameters.AddWithValue("@Approx", RateType);

        cmd.Parameters.AddWithValue("@BudgetType", BudgetType);
        cmd.Parameters.AddWithValue("@BudPer", BudPer);

        cmd.Parameters.AddWithValue("@QtyType", QtyType);
        cmd.Parameters.AddWithValue("@Qty", Qty);
        cmd.Parameters.AddWithValue("@BudgetFilter", BudgetFilter);


        Key_Numbers = cmd.ExecuteScalar().ToString();
        con.Close();

        List<Budgeting> details = new List<Budgeting>();
        // DataTable dt = new DataTable();
        DataTable dtAllocate = new DataTable();
        string str = string.Empty;

        //str = " Select KEY_NUMBER,BuyerAlias,Merchant,sum(TOTAL_QUANTITY) TOTAL_QUANTITY,Qty_Unit,Currency_Type,DELVERY_TERM,CONVERT(varchar(15),ORDER_DATE,106) ORDER_DATE,Approx ";
        //str += " ,STYLENO,FABRIC,long_description,ProdMerchant,CONVERT(varchar(15),MIN(Ex_Factory_Date),106) Ex_Factory_Date,SMV,SpecSheetID,Ccurr_conv,Avg_Rate_Nu ";
        //str += " from ol_ExportOrder ";
        //str += " WHERE  KEY_NUMBER in (select item from dbo.split('" + Key_Numbers + "',',')) ";
        //str += " Group by  KEY_NUMBER,BuyerAlias,Merchant,Qty_Unit,Currency_Type,DELVERY_TERM,ORDER_DATE,SMV,Approx ";
        //str += " ,STYLENO,FABRIC,long_description,ProdMerchant,SpecSheetID,Ccurr_conv,Avg_Rate_Nu ";

        if (KeyNo != "")
            Key_Numbers = KeyNo;
        var LoginID = HttpContext.Current.Session["UID"].ToString();
        if (Bud_Dashboard == "1")
        {
            str = " Select * from dbo.[Fun_GetPermissions]('" + HttpContext.Current.Session["LoginName"].ToString() + "','PENDING ACTIVITY','') where PermissionName = 'ADMIN'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            int admin = 0;
            if (dt.Rows.Count > 0)
                admin = 1;

            str = "  Select Eo.Key_number + ',' ";
            str += "  From Export_Order                 Eo  ";
            str += "  Left Join Style_Size_Delivery     SSD On Eo.Key_number = SSD.Key_number And Eo.CompCode = SSD.CompCode  ";
            str += "  Where SSD.Status In ('Un Shipped', 'Partial')  ";
            str += "  And Eo.Job_buyer = 'B'  ";
            str += "  aND EO.aPPROX = 0  ";
            str += "  aND (isnull(eo.Avg_Rate_Nu,0) * isnull(Eo.ECurr_Conv,0)) > 0  ";
            str += "  And ( EO.MERCHANDISER = " + LoginID + " 	or EO.prodMerchandiser = " + LoginID + " Or " + admin + " = 1 ) ";
            str += "  AND ( ROUND((isnull(eo.Fabric_Cost,0) + isnull(eo.Accessory_Cost,0) + isnull(eo.Production_Cost,0) + isnull(eo.Other_Cost,0)) / (isnull(eo.Avg_Rate_Nu,0) * isnull(Eo.ECurr_Conv,0)) * 100,0)  > 100) ";
            str += "  Group By Eo.Key_number  ";
            str += "  Having        Max(SSD.First_delivery_Date) <= DateAdd(d,30,Convert(Date,GETDATE(),106)) ";
            str += "  And           Max(SSD.First_delivery_Date) >= Convert(Date,GETDATE(),106) ";
            str += "  For xml path('') ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                Key_Numbers = dt.Rows[0][0].ToString();
            }
        }

        str = "  Sp_BudgetingReport '" + Key_Numbers + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder Reportstr = new StringBuilder();

        Reportstr.Append("<table id='tblBugetingData' style='width: 1250px; font-size: 11px;text-align:left' cellspacing='0' cellpadding='2' >");

        foreach (DataRow dtrow in dt.Rows)
        {
            Reportstr.Append("<tr> ");
            Reportstr.Append("<td style='width:80px;border-left:1px solid;border-top:1px solid;border-bottom:1px dashed;font-weight: bold; ' >Our Ref. No.</td>");

            Reportstr.Append(" <td style='width:190px;border-top:1px solid;border-bottom:1px dashed;'>" + dtrow["KEY_NUMBER"].ToString() + " " + dtrow["ORDER_DATE"].ToString() + " - " + dtrow["B_Premises"].ToString() + "</td> ");
            Reportstr.Append(" <td class='InHead' style='width:65px;border-top:1px solid;border-left:1px solid;border-bottom:1px dashed;font-weight: bold;' >Fabric</td> ");
            Reportstr.Append(" <td class='InHead' style='width:240px;border-top:1px solid;border-bottom:1px dashed;' >" + dtrow["FABRIC"].ToString() + " <span style='float: right;width: 100px;'> <b> Desc.  </b>" + dtrow["long_description"].ToString() + " </span> </td> ");
            Reportstr.Append(" <td class='InHead' style='width:150px;border-top:1px solid;border-left:1px solid;border-bottom:1px solid;text-align:center;font-weight: bold;' rowspan='4'> ");

            if (dtrow["SpecSheetID"].ToString() != "")
                Reportstr.Append(" <img alt='Sketch' style='height: 112px;width: 110px;' src='/ImageGenerator/getBOMimg.aspx?id=" + dtrow["SpecSheetID"].ToString() + "' /> ");
            else
                Reportstr.Append(" Sketch ");

            Reportstr.Append(" </td> ");
            Reportstr.Append(" <td class='InHead' style='width:150px;border-top:1px solid;border-left:1px solid;border-bottom:1px solid;text-align:center;font-weight: bold;' rowspan='4'> ");

            if (dtrow["SpecSheetID"].ToString() != "")
                Reportstr.Append(" <img alt='Garment Image' style='height: 112px;width: 110px' src='/ImageGenerator/getBOMimg2.aspx?id=" + dtrow["SpecSheetID"].ToString() + "'  /> ");
            else
                Reportstr.Append(" Garment Image ");

            Reportstr.Append(" </td> ");

            float FabAllocate = 0, AccAllocate = 0, ProdAllocate = 0, OtherAllocate = 0, TotalAllocate = 0
                   , FabAllocatePer = 0, AccAllocatePer = 0, ProdAllocatePer = 0, OtherAllocatePer = 0, TotalAllocatePer = 0;

            FabAllocate = CommonModule.ConvertStringToFloat(dtrow["fab"].ToString());
            AccAllocate = CommonModule.ConvertStringToFloat(dtrow["Acc"].ToString());
            ProdAllocate = CommonModule.ConvertStringToFloat(dtrow["PRod"].ToString());
            OtherAllocate = CommonModule.ConvertStringToFloat(dtrow["Other"].ToString());
            TotalAllocate = FabAllocate + AccAllocate + ProdAllocate + OtherAllocate;

            var AvgCurr = Convert.ToSingle(dtrow["Ccurr_conv"].ToString()) * Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString());
            if (AvgCurr > 0)
            {
                FabAllocatePer = ((FabAllocate * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString())));
                AccAllocatePer = (AccAllocate * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
                ProdAllocatePer = (ProdAllocate * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
                OtherAllocatePer = (OtherAllocate * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
                TotalAllocatePer = FabAllocatePer + AccAllocatePer + ProdAllocatePer + OtherAllocatePer;
            }

            float FabActual = 0, AccActual = 0, ProdActual = 0, OtherActual = 0, TotalActual = 0
                , FabActualPer = 0, AccActualPer = 0, ProdActualPer = 0, OtherActualPer = 0, TotalActualPer = 0;

            FabActual = CommonModule.ConvertStringToFloat(dtrow["FabricActual"].ToString());
            AccActual = CommonModule.ConvertStringToFloat(dtrow["AccessoryActual"].ToString());
            ProdActual = CommonModule.ConvertStringToFloat(dtrow["ProductionActual"].ToString());
            OtherActual = CommonModule.ConvertStringToFloat(dtrow["OtherActual"].ToString());
            TotalActual = FabActual + AccActual + ProdActual + OtherActual;


            if (AvgCurr > 0)
            {
                FabActualPer = ((FabActual * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString())));
                AccActualPer = (AccActual * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
                ProdActualPer = (ProdActual * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
                OtherActualPer = (OtherActual * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
                TotalActualPer = FabActualPer + AccActualPer + ProdActualPer + OtherActualPer;
            }



            Reportstr.Append(" <td class='InHead'  style='border-bottom:1px solid;' rowspan='4'> ");
            Reportstr.Append(" <table style='width: 100%; font-size: 9px;text-align:left; ' class='main' border='1' cellspacing='0' cellpadding='1' > ");
            Reportstr.Append(" <tr style='font-weight:bold;'> ");
            Reportstr.Append(" <td >Cost</td> ");
            Reportstr.Append(" <td style='text-align:right;'>Allocated</td> ");
            Reportstr.Append(" <td style='text-align:right;'>%</td> ");
            Reportstr.Append(" <td style='text-align:right;'>Actual</td> ");
            Reportstr.Append(" <td style='text-align:right;'>%</td> ");
            Reportstr.Append(" </tr> ");
            Reportstr.Append(" <tr>");
            Reportstr.Append(" <td onclick=AutoOpen(\'" + dtrow["KEY_NUMBER"].ToString() + "\',\'F\') ><u>Fabric</u></td>");
            Reportstr.Append(" <td style='text-align:right;'>" + FabAllocate.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + FabAllocatePer.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + FabActual.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + FabActualPer.ToString("#.00") + "</td> ");
            Reportstr.Append(" </tr> ");
            Reportstr.Append(" <tr>");
            Reportstr.Append(" <td  onclick=AutoOpen(\'" + dtrow["KEY_NUMBER"].ToString() + "\',\'A\') ><u>Accessory</u></td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + AccAllocate.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + AccAllocatePer.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + AccActual.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + AccActualPer.ToString("#.00") + "</td> ");
            Reportstr.Append(" </tr> ");
            Reportstr.Append(" <tr> ");
            Reportstr.Append(" <td  onclick=AutoOpen(\'" + dtrow["KEY_NUMBER"].ToString() + "\',\'P\') ><u>Production</u></td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + ProdAllocate.ToString("#.00") + " </td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + ProdAllocatePer.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + ProdActual.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + ProdActualPer.ToString("#.00") + "</td> ");
            Reportstr.Append(" </tr> ");
            Reportstr.Append(" <tr> ");
            Reportstr.Append(" <td  onclick=AutoOpen(\'" + dtrow["KEY_NUMBER"].ToString() + "\',\'O\') ><u>Other</u></td>");
            Reportstr.Append(" <td style='text-align:right;'>" + OtherAllocate.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + OtherAllocatePer.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + OtherActual.ToString("#.00") + "</td> ");
            Reportstr.Append(" <td style='text-align:right;'>" + OtherActualPer.ToString("#.00") + "</td> ");
            Reportstr.Append(" </tr> ");
            General objGen = new General();
            if (objGen.GetAdmin() == 1)
                Reportstr.Append(" <tr   style='background-color: #c0c0c0;font-weight:bold;' onclick=AutoOpen(\'" + dtrow["KEY_NUMBER"].ToString() + "\',\'B\') > ");// 
            else
                Reportstr.Append(" <tr   style='background-color: #c0c0c0;font-weight:bold;'> ");
            Reportstr.Append(" <td><u>Total</u></td> ");
            Reportstr.Append(" <td style='text-align:right;'> " + TotalAllocate.ToString("#.00") + " </td> ");
            Reportstr.Append(" <td style='text-align:right;'> <u>" + TotalAllocatePer.ToString("#.00") + "</u> </td> ");
            Reportstr.Append(" <td style='text-align:right;'> " + TotalActual.ToString("#.00") + " </td> ");
            Reportstr.Append(" <td style='text-align:right;'> <u>" + TotalActualPer.ToString("#.00") + "</u> </td> ");
            Reportstr.Append("  </tr> ");
            Reportstr.Append(" </table> ");
            Reportstr.Append(" </td>");
            Reportstr.Append(" </tr>");

            Reportstr.Append(" <tr >");
            Reportstr.Append(" <td style='border-left:1px solid;font-weight: bold;border-bottom:1px dashed;' >Buyer</td>");
            Reportstr.Append(" <td style='border-bottom:1px dashed;'> " + dtrow["BuyerAlias"].ToString() + " </td>");
            Reportstr.Append(" <td class='InHead' style='border-left:1px solid;font-weight: bold;border-bottom:1px dashed;' >Ex-Factory</td>");
            Reportstr.Append(" <td class='InHead' style='border-bottom:1px dashed;' > " + dtrow["Ex_Factory_Date"].ToString() + " - " + dtrow["Premises"].ToString() + "  <span style='float: right;width:100px;'> <b>Qty  </b> " + dtrow["TOTAL_QUANTITY"].ToString() + "  " + dtrow["Qty_Unit"].ToString() + " </span> </td>");
            Reportstr.Append(" </tr>");

            Reportstr.Append(" <tr >");
            Reportstr.Append(" <td style='border-left:1px solid;font-weight: bold;border-bottom:1px dashed;'  >Style</td>");
            Reportstr.Append(" <td style='border-bottom:1px dashed;'>  " + dtrow["STYLENO"].ToString() + " </td>");
            Reportstr.Append(" <td class='InHead' style='border-left:1px solid;font-weight: bold;border-bottom:1px dashed;' >Avg. Rate </td>");
            Reportstr.Append(" <td class='InHead' style='border-bottom:1px dashed;width:235px;' >  " + dtrow["Avg_Rate_Nu"].ToString() + "  " + dtrow["Currency_Type"].ToString() + " " + dtrow["DELVERY_TERM"].ToString() + "  " + (dtrow["Approx"].ToString() == "1" ? "(TBD)" : "") + "  <span style='float: right;width: 100px;'><b> Conv.  </b>" + dtrow["Ccurr_conv"].ToString() + " </span> </td>");
            Reportstr.Append(" </tr>");

            Reportstr.Append(" <tr >");
            Reportstr.Append(" <td style='border-left:1px solid;border-bottom:1px solid;font-weight: bold;'  >Samp / Prod.</td>");
            Reportstr.Append(" <td Style='border-bottom:1px solid;' > " + dtrow["Merchant"].ToString() + "/" + dtrow["ProdMerchant"].ToString() + " </td>");
            Reportstr.Append(" <td Style='border-bottom:1px solid;border-left:1px solid;font-weight: bold;' class='InHead' >SMV</td>");
            Reportstr.Append(" <td Style='border-bottom:1px solid;' class='InHead' > " + dtrow["SMV"].ToString() + " <span style='float: right;width: 100px;'><b> IE Target</b>  " + dtrow["IE_Target"].ToString() + " </span> </td>");
            Reportstr.Append(" </tr>");

            //str = "  Select  isnull(case when (Select sum(Case when Type = 'Fabric' then VF.rate else 0 end) fab from Vw_Export_Bom_Fabric VF WHERE VF.KEY_NUMBER='" + dtrow["KEY_NUMBER"].ToString() + "') = 0 then   ";
            //str += "  Fabric_Cost else (Select sum(Case when Type = 'Fabric' then VF.rate else 0 end) fab from Vw_Export_Bom_Fabric VF  ";
            //str += "        WHERE VF.KEY_NUMBER='" + dtrow["KEY_NUMBER"].ToString() + "') end,0) fab,  ";
            //str += "   case when isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'A' then VA.Rate Else 0 end),0)= 0 then Accessory_Cost else  isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'A' then VA.Rate Else 0 end),0) end  Acc ,   ";
            //str += "   case when isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod = 'P' then VA.Rate Else Production_Cost end),0) = 0 then Production_Cost else isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod = 'P' then VA.Rate Else 0 end),0) end  PRod,   ";
            //str += "   case when isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod <> 'P'then Rate Else Other_Cost end),0) = 0 then Other_Cost else isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod <> 'P'then Rate Else 0 end),0) end  Other    ";
            //str += "   From Vw_Export_Bom_Accessory VA Left Join EXPORT_ORDER Eo on Eo.KEY_NUMBER = VA.Key_number   ";
            //str += "   WHERE  VA.KEY_NUMBER='" + dtrow["KEY_NUMBER"].ToString() + "' ";
            //str += "   group By Fabric_Cost,Accessory_Cost,Production_Cost,Other_Cost  ";

            //dtAllocate = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            //if (dtAllocate.Rows.Count > 0)
            //{
            //    float FabAllocate = 0, AccAllocate = 0, ProdAllocate = 0, OtherAllocate = 0, TotalAllocate = 0
            //        , FabAllocatePer = 0, AccAllocatePer = 0, ProdAllocatePer = 0, OtherAllocatePer = 0, TotalAllocatePer = 0;

            //    FabAllocate = Convert.ToSingle(dtAllocate.Rows[0]["fab"].ToString());
            //    AccAllocate = Convert.ToSingle(dtAllocate.Rows[0]["Acc"].ToString());
            //    ProdAllocate = Convert.ToSingle(dtAllocate.Rows[0]["PRod"].ToString());
            //    OtherAllocate = Convert.ToSingle(dtAllocate.Rows[0]["Other"].ToString());
            //    TotalAllocate = FabAllocate + AccAllocate + ProdAllocate + OtherAllocate;

            //    var AvgCurr = Convert.ToSingle(dtrow["Ccurr_conv"].ToString()) * Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString());
            //    if (AvgCurr > 0)
            //    {
            //        FabAllocatePer = ((FabAllocate * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString())));
            //        AccAllocatePer = (AccAllocate * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
            //        ProdAllocatePer = (ProdAllocate * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
            //        OtherAllocatePer = (OtherAllocate * 100) / (Convert.ToSingle(dtrow["Avg_Rate_Nu"].ToString()) * Convert.ToSingle(dtrow["Ccurr_conv"].ToString()));
            //        TotalAllocatePer = FabAllocatePer + AccAllocatePer + ProdAllocatePer + OtherAllocatePer;
            //    }


            //    Reportstr.Append(" <td class='InHead'  style='border-bottom:1px solid;' rowspan='4'> ");
            //    Reportstr.Append(" <table style='width: 100%; font-size: 9px;text-align:left; ' class='main' border='1' cellspacing='0' cellpadding='1' > ");
            //    Reportstr.Append(" <tr style='font-weight:bold;'> ");
            //    Reportstr.Append(" <td >Cost</td> ");
            //    Reportstr.Append(" <td style='text-align:right;'>Allocated</td> ");
            //    Reportstr.Append(" <td style='text-align:right;'>%</td> ");
            //    Reportstr.Append(" </tr> ");
            //    Reportstr.Append(" <tr>");
            //    Reportstr.Append(" <td onclick=AutoOpen(\'" + dtrow["KEY_NUMBER"].ToString() + "\',\'F\") ><u>Fabric</u></td>");
            //    //Reportstr.Append(" <td onClick=AutoOpen(" + item.KEY_NUMBER + ',F) >Fabric</td>");
            //    Reportstr.Append(" <td style='text-align:right;'>" + FabAllocate + "</td> ");
            //    Reportstr.Append(" <td style='text-align:right;'>" + FabAllocatePer + "</td> ");
            //    Reportstr.Append(" </tr> ");
            //    Reportstr.Append(" <tr>");
            //    Reportstr.Append(" <td  onclick=AutoOpen(\'" + dtrow["KEY_NUMBER"].ToString() + "\',\'A\") ><u>Accessory</u></td> ");
            //    Reportstr.Append(" <td style='text-align:right;'>" + AccAllocate.ToString() + "</td> ");
            //    Reportstr.Append(" <td style='text-align:right;'>" + AccAllocatePer.ToString() + "</td> ");
            //    Reportstr.Append(" </tr> ");
            //    Reportstr.Append(" <tr> ");
            //    Reportstr.Append(" <td  onclick=AutoOpen(\'" + dtrow["KEY_NUMBER"].ToString() + "\',\'P\") ><u>Production</u></td> ");
            //    Reportstr.Append(" <td style='text-align:right;'>" + ProdAllocate.ToString() + " </td> ");
            //    Reportstr.Append(" <td style='text-align:right;'>" + ProdAllocatePer.ToString() + "</td> ");
            //    Reportstr.Append(" </tr> ");
            //    Reportstr.Append(" <tr> ");
            //    Reportstr.Append(" <td  onclick=AutoOpen(\' " + dtrow["KEY_NUMBER"].ToString() + "\',\'O\") ><u>Other</u></td>");
            //    Reportstr.Append(" <td style='text-align:right;'>" + OtherAllocate.ToString() + "</td> ");
            //    Reportstr.Append(" <td style='text-align:right;'>" + OtherAllocatePer.ToString() + "</td> ");
            //    Reportstr.Append(" </tr> ");
            //    Reportstr.Append(" <tr style='background-color: #c0c0c0;font-weight:bold;'> ");
            //    Reportstr.Append(" <td>Total</td> ");
            //    Reportstr.Append(" <td style='text-align:right;'> " + TotalAllocate.ToString() + " </td> ");
            //    Reportstr.Append(" <td style='text-align:right;'> " + TotalAllocatePer.ToString() + " </td> ");
            //    Reportstr.Append("  </tr> ");
            //    Reportstr.Append(" </table> ");
            //    Reportstr.Append(" </td>");
            //    Reportstr.Append(" </tr>");

            //}


        }
        Reportstr.Append("</table>");
        //return details.ToArray();

        return Reportstr.ToString();
    }

    public class Budgeting
    {
        public string KEY_NUMBER { get; set; }
        public string Buyer_Name { get; set; }
        public string BuyerAlias { get; set; }
        public string Merchant { get; set; }
        public string brand { get; set; }
        public string ORDER_TYPE { get; set; }
        public string TOTAL_QUANTITY { get; set; }
        public string Qty_Unit { get; set; }
        public string Avg_Rate { get; set; }
        public string Currency_Type { get; set; }
        public string DELVERY_TERM { get; set; }
        public string ORDER_DATE { get; set; }
        public string SEGMENTS { get; set; }
        public string FIRST_QUANTITY { get; set; }
        public string TCut_Qty { get; set; }
        public string Edp_Number { get; set; }
        public string shipped_mode { get; set; }
        public string COUNTRY { get; set; }
        public string StyleID { get; set; }
        public string STYLENO { get; set; }
        public string season { get; set; }
        public string PREMISES { get; set; }
        public string AGDesc { get; set; }
        public string FABRIC { get; set; }
        public string FabPrint { get; set; }
        public string FabColor { get; set; }
        public string QUALITY { get; set; }
        public string long_description { get; set; }
        public string ProdMerchant { get; set; }
        public string add1 { get; set; }
        public string add2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string phoneNo { get; set; }
        public string CompCode { get; set; }
        public string First_delivery_date { get; set; }
        public string ord_rate { get; set; }
        public string SECOND_DELIVERY_DATE { get; set; }
        public string Ex_Factory_Date { get; set; }
        public string Sample_TNA { get; set; }
        public string Sampling_TYPE { get; set; }
        public string SoftUser { get; set; }
        public string Remark { get; set; }
        public string PCD { get; set; }
        public string SMV { get; set; }
        public string Approx { get; set; }
        public string SpecSheetID { get; set; }
        public string Ecurr_conv { get; set; }
        public string Ccurr_conv { get; set; }
        public string Min_Ch_ord_Dt { get; set; }
        public string PONUMBER { get; set; }
        public string Shipped_Quantity { get; set; }
        public string StoreName { get; set; }
        public string Avg_Rate_Nu { get; set; }

        public decimal FabAllocate { get; set; }
        public decimal AccAllocate { get; set; }
        public decimal ProdAllocate { get; set; }
        public decimal OtherAllocate { get; set; }
        public decimal TotalAllocate { get; set; }

        public decimal FabAllocatePer { get; set; }
        public decimal AccAllocatePer { get; set; }
        public decimal ProdAllocatePer { get; set; }
        public decimal OtherAllocatePer { get; set; }
        public decimal TotalAllocatePer { get; set; }

        public string Item { get; set; }
        public decimal AllocateQty { get; set; }
        public decimal Allocateper { get; set; }
        public decimal BalQty { get; set; }
        public string ShippedDate { get; set; }
        public string Status { get; set; }
        public string Company { get; set; }

    }

}