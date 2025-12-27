using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard_SalePremises_Wise : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var GraphType = "0";
        if (Request.QueryString["GraphType"] != null)
            GraphType = Request.QueryString["GraphType"].ToString();

        var ReportType = "";
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        var CompCode = "";
        if (Request.QueryString["CompCode"] != null)
            CompCode = Request.QueryString["CompCode"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + GraphType + "','" + ReportType + "','" + CompCode + "');", true);
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSaleGraphPremises(string fromDate, string toDate, string GraphType, string ReportType, string Compcode
        , string Buyer, string Merchandiser, string ProdMerchant, string Brand, string Division, string Season, string DESCRIPTION)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = " ";


        //str += " Select PR.Premises, round(sum(InvoiceAmt - isnull(SD.Discount,0)) /10000000,2) Sale,sum((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty) /10000000 Cost ";
        //str += " ,	 round(sum(case when  (InvoiceAmt - isnull(SD.Discount,0)) >= ((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty)  then (InvoiceAmt - isnull(SD.Discount,0)) - ((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty) else 0 end)/10000000,2) Profit ";
        //str += " ,	 round(sum(case when  (InvoiceAmt - isnull(SD.Discount,0)) < ((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty)  then  (InvoiceAmt - isnull(SD.Discount,0)) - ((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty) else 0 end)/10000000,2) Loss ";
        //str += " from BudgetingSummary VS   ";
        //str += " Left Join EXPORT_ORDER Eo on EO.Key_number = VS.Key_number ";
        //str += " Left join tblShip_data SD on VS.KEY_NUMBER = SD.Key_No ";
        //str += " Left join Premises PR on PR.CompCode = Eo.CompCode ";
        //str += " where EO.Final_Ship_Date Between  '" + fromDate + "' and '" + toDate + "'  ";
        //str += " Group by PR.Premises ";

        str = "Sp_SaleGraph '" + fromDate + "' ,'" + toDate + "' ,'" + ReportType + "','" + Compcode + "','"
            + Buyer + "','" + Merchandiser + "','" + ProdMerchant + "','" + Brand + "','" + Division + "','" + Season + "','" + DESCRIPTION + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Common = new CCommon();
            Common.DataText = dtrow["DataHead"].ToString();
            Common.DataValue1 = Math.Round(Convert.ToSingle(dtrow["Sale"].ToString()), 2);
            if (GraphType == "1" || GraphType == "0")
                Common.DataValue2 = Math.Round(Convert.ToSingle(dtrow["Profit"].ToString()), 2);
            if (GraphType == "2" || GraphType == "0")
                Common.DataValue3 = Math.Round(Convert.ToSingle(dtrow["Loss"].ToString()), 2);
            Common.DataValue4 = Math.Round(Convert.ToSingle(dtrow["ProfitPer"].ToString()), 2);
            Common.DataValue5 = Math.Round(Convert.ToSingle(dtrow["LossPer"].ToString()), 2);

            Common.DataValue6 = Math.Round(Convert.ToSingle(dtrow["Net"].ToString()), 2);
            Common.DataValue7 = Math.Round(Convert.ToSingle(dtrow["NetPer"].ToString()), 2);

            Common.DataID = dtrow["DataID"].ToString();
            details.Add(Common);
        }

        return details.ToArray();

    }

    public class CCommon
    {
        public string DataText { get; set; }
        public double DataValue1 { get; set; }
        public double DataValue2 { get; set; }
        public double DataValue3 { get; set; }
        public double DataValue4 { get; set; }
        public double DataValue5 { get; set; }
        public double DataValue6 { get; set; }
        public double DataValue7 { get; set; }
        public string DataID { get; set; }
    }

}