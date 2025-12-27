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
using DataAccess;

public partial class Dashboard_DashboardProfitLoss : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        //var FromDate = "01-Jan-" + DateTime.Now.Year.ToString();
        //var ToDate = DateTime.Now.ToString("dd-MMM-yyyy");
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Session["LoginName"].ToString() + "','" + FromDate + "','" + ToDate + "');", true);
    }

    #region Bind Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            //Select 0 id,'' PREMISES,'' CompCode union All
            str = "  select id,PREMISES PREMISES,CompCode  from Premises where Work_Prod = 'Y' Or id = 59   Order by PREMISES ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["CompCode"].ToString();
                Common.DataValue = dtrow["PREMISES"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select id,Alias from PTY_MT where [TYPE] ='Buyer' Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["Alias"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] Bindbrand(string Buyers)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select id,brand from brand where buyer  in(select item from dbo.Split('" + Buyers + "',',')) Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["brand"].ToString();
                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDivision(string Buyers)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select ID,Division from Division   where Buyer in(select item from dbo.Split('" + Buyers + "',',')) Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["Division"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSeason()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select * from season Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["season"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDESC()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = "Select id,DESC_1 from [DESCRIPTION] where isnull(Locked,'') <> 'Y'  Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["DESC_1"].ToString();
                Common.DataValue = dtrow["DESC_1"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindProdMerchant()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = "Select id,[User] from user_right where Dept=12 Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["id"].ToString();
                Common.DataValue = dtrow["User"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPdMerchant()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = "Select id,[User] from user_right where Dept=12 Order by 2";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["id"].ToString();
                Common.DataValue = dtrow["User"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    public class CCommon
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    #region Bind Dashboard
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindUnshippedOrder()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "";
        str = " Select	Case when Year(SSD.BUYER_DELIVERY_DATE) <= Year(GETDATE()) and Month(SSD.BUYER_DELIVERY_DATE) <= Month(GETDATE()) then 'Current Month' ";
        str += " 	when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then DATENAME(month,SSD.BUYER_DELIVERY_DATE) ";
        str += " 		when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then DATENAME(month,SSD.BUYER_DELIVERY_DATE) ";
        str += " 		when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then DATENAME(month,SSD.BUYER_DELIVERY_DATE) ";
        str += " 		else 'After '+ DATENAME(month,DateAdd(m,3,GETDATE()))  end DName";
        str += " 		, sum(FIRST_QUANTITY - isnull(Shipped_Quantity,0))  Qty ";
        str += " , Max(Case when Year(SSD.BUYER_DELIVERY_DATE) <= Year(GETDATE()) and Month(SSD.BUYER_DELIVERY_DATE) <= Month(GETDATE()) then 0  	";
        str += " when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then 1  ";
        str += " when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then 2 ";
        str += " when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then 3  ";
        str += " else 4 end ) ";
        str += "  ,Convert(varchar, min(SSD.BUYER_DELIVERY_DATE),106) + ' To ' + CONVERT(varchar,max(SSD.BUYER_DELIVERY_DATE),106) Duration ";
        str += "from Style_Size_Delivery SSD ";
        str += " 		Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number";
        str += " 		Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
        str += "where SSD.Status in ('Un shipped','Partial') and Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0";
        str += "Group by Case when Year(SSD.BUYER_DELIVERY_DATE) <= Year(GETDATE()) and Month(SSD.BUYER_DELIVERY_DATE) <= Month(GETDATE()) then 'Current Month' ";
        str += " 		when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then DATENAME(month,SSD.BUYER_DELIVERY_DATE) ";
        str += " 		when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then DATENAME(month,SSD.BUYER_DELIVERY_DATE) ";
        str += " 		when Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.BUYER_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then DATENAME(month,SSD.BUYER_DELIVERY_DATE)  ";
        str += " 		else 'After '+ DATENAME(month,DateAdd(m,3,GETDATE()))  end ";
        str += "Order by 3";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["DName"].ToString();
            StKey.Amount = Convert.ToInt64(dtrow["Qty"].ToString()) / 100000;
            StKey.Name1 = dtrow["Duration"].ToString();
            details.Add(StKey);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindBuyerUnshippedOrder()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "";
        str = " Select	PM.Alias buyer ";
        str += " 	 ,sum(FIRST_QUANTITY - isnull(Shipped_Quantity,0))  Qty   ";
        str += " 	 ,min(SSD.BUYER_DELIVERY_DATE) MinBuyerDate";
        str += " 			 ,Max(SSD.BUYER_DELIVERY_DATE) MaxBuyerDate ,PM.id BuyerID ";
        str += " into #Buyer";
        str += " from Style_Size_Delivery SSD  	";
        str += " Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number 	";
        str += " Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME where SSD.Status in ('Un shipped','Partial') and Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0 ";
        str += " Group by PM.Alias,PM.id			";
        str += " Order by 2 desc ";

        str += " Select buyer ,Qty,Convert(varchar, (MinBuyerDate),106) + ' To ' + CONVERT(varchar,(MaxBuyerDate),106) Duration,cast(BuyerID as varchar)  BuyerID, 1 srno from #Buyer where Qty >= 100000 ";
        str += " Union All";
        str += " Select 'Other' Buyer,sum(Qty) Qty,Convert(varchar, min(MinBuyerDate),106) + ' To ' + CONVERT(varchar,max(MaxBuyerDate),106) Duration";
        str += " ,stuff( (Select ','  +cast(BuyerID as varchar) from #Buyer where Qty < 100000 for xml path('')),1,1,'') BuyerID ,2 srno from #Buyer where Qty < 100000";
        str += " ORder by srno,Qty desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["buyer"].ToString();
            StKey.Amount = Convert.ToInt64(dtrow["Qty"].ToString()) / 100000;
            StKey.Name1 = dtrow["Duration"].ToString();
            StKey.Name2 = dtrow["BuyerID"].ToString();
            details.Add(StKey);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindYearRevenue()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "Select DateName(month,Ch_Ord_Dt) MnthName ";
        str += " ,round(sum(case when Year(Ch_Ord_Dt) = Year(GetDate()) then round(amt_inr,0) else 0 end) / 10000000,2) Curr_amt_inr  ";
        str += " 	,round(sum(case when Year(Ch_Ord_Dt) = Year(GetDate())-1 then round(amt_inr,0) else 0 end) / 10000000,2) Pre_amt_inr  ";
        str += " ,Month(Ch_Ord_Dt) Mtnh  ";
        str += " ,Year(GetDate()) Curr_Yr ";
        str += " ,Year(GetDate())-1 Pre_Yr ";
        str += "  into #Data from  ( 	 ";
        str += " Select  P.Ch_Ord_Dt,sum(S.amt_inr) amt_inr  ";
        str += " from Production P  ";
        str += " 	Left join SHP_DETAIL S on S.prod_ref_id = P.id 	 ";
        str += " where P.poProcessType = 31 	Group by P.Ch_Ord_Dt  ";
        str += " Union 	 ";
        str += " Select S.Challan_Dt,sum(S.amt_inr) amt_inr  ";
        str += " from ShipTab S 	 ";
        str += " Group by S.Challan_Dt   ";
        str += " ) a  ";
        str += " where Year(Ch_Ord_Dt)  >= Year(GetDate())-1  ";//and Month(Ch_Ord_Dt) <= Month(GetDate())  ";
        str += " Group by  DateName(month,Ch_Ord_Dt),Month(Ch_Ord_Dt) ";
        str += " Order by 4 ";
        str += "  Select *,sum(Curr_amt_inr) over (partition by Curr_Yr) Total_Curr,sum(Pre_amt_inr) over (partition by Pre_Yr) Total_Pre  from #Data  Order by 4  ";

        str = " Sp_SaleGraph '01-Jan-2016' ,'18-Aug-2022' ,'Revenue','','','','','','','',''";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["MnthName"].ToString().Trim();

            //StKey.Amount = Math.Round(Convert.ToSingle(dtrow["Pre_amt_inr"].ToString()), 2);
            StKey.Amount2 = Math.Round(Convert.ToSingle(dtrow["Curr_amt_inr"].ToString()), 2);
            StKey.Amount = Math.Round(Convert.ToSingle(dtrow["Pre_amt_inr"].ToString()), 2);

            StKey.Name1 = dtrow["Curr_Yr"].ToString() + " (" + dtrow["Total_Curr"].ToString() + ")";
            StKey.Name2 = dtrow["Pre_Yr"].ToString() + " (" + dtrow["Total_Pre"].ToString() + ")";
            StKey.Name3 = " with In Hand-" + dtrow["Total_UnShippedValue"].ToString();//dtrow["Total_Curr"].ToString();
            StKey.Name4 = Convert.ToSingle(dtrow["ShipQty"].ToString() == "" ? "0" : dtrow["ShipQty"].ToString()) <= 0 ? "(UnShip. Qty " + dtrow["UnShipQty"].ToString() + "L)" : "(Ship. Qty " + dtrow["ShipQty"].ToString() + "L)";

            //    StKey.Name4 = dtrow["Total_Pre"].ToString();
            // StKey.Amount3 = Math.Round(Convert.ToSingle(dtrow["ShipQty"].ToString()), 2);
            details.Add(StKey);
        }

        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindProfitLoss(string fromDate, string toDate, string GraphType, string ReportType, string Compcode
        , string Buyer, string Merchandiser, string ProdMerchant, string Brand, string Division, string Season, string DESCRIPTION)
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = " ";
        //str += " Select round(sum(InvoiceAmt - isnull(SD.Discount,0)) /10000000,2) Sale,sum((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty) /10000000 Cost ";
        //str += " ,	 round(sum(case when  (InvoiceAmt - isnull(SD.Discount,0)) >= ((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty)  then (InvoiceAmt - isnull(SD.Discount,0)) - ((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty) else 0 end)/10000000,2) Profit ";
        //str += " ,	 round(sum(case when  (InvoiceAmt - isnull(SD.Discount,0)) < ((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty)  then  ((isnull(round(FabricActual, 0), 0) + isnull(round(AccessoryActual, 0), 0) + isnull(round(ProductionActual, 0), 0) + isnull(round(OtherActual, 0), 0)) * ShippedQty) - (InvoiceAmt - isnull(SD.Discount,0)) else 0 end)/10000000,2) Loss ";
        //str += " from BudgetingSummary VS   ";
        //str += " Left Join EXPORT_ORDER Eo on EO.Key_number = VS.Key_number ";
        //str += " Left join tblShip_data SD on VS.KEY_NUMBER = SD.Key_No ";
        //str += " where EO.Final_Ship_Date Between  '" + fromDate + "' and '" + ToDate  + "'  ";

        if (ReportType == "All")
        {

            fromDate = "01-Jan-" + (DateTime.Now.Year - 5).ToString();
            toDate = DateTime.Now.AddYears(1).ToString("dd-MMM-yyyy");
        }
        //else
        //{
        //    fromDate = "01-Jan-" + ReportType;
        //    toDate = "31-Dec-" + ReportType;
        //    ReportType = "Month";

        //}
        str = "Sp_SaleGraph '" + fromDate + "' ,'" + toDate + "' ,'" + ReportType + "','" + Compcode + "','"
         + Buyer + "','" + Merchandiser + "','" + ProdMerchant + "','" + Brand + "','" + Division + "','" + Season + "','" + DESCRIPTION + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            // StKey.Amount = Math.Round(Convert.ToSingle(dtrow["Sale"].ToString()),2);
            StKey.Amount2 = Math.Round(Convert.ToSingle(dtrow["Profit"].ToString() == "" ? "0" : dtrow["Profit"].ToString()), 2);
            StKey.Amount3 = Math.Abs(Math.Round(Convert.ToSingle(dtrow["Loss"].ToString() == "" ? "0" : dtrow["Loss"].ToString()), 2));
            StKey.Amount = Math.Abs(Math.Round(Convert.ToSingle(dtrow["Sale"].ToString() == "" ? "0" : dtrow["Sale"].ToString()), 2));
            // if (ReportType == "month")
            StKey.Name = dtrow["DataHead"].ToString();
            if (ReportType == "All")
            {
                StKey.Amount4 = Math.Abs(Math.Round(Convert.ToSingle(dtrow["UnShippedValue"].ToString() == "" ? "0" : dtrow["UnShippedValue"].ToString()), 2));
                StKey.Amount5 = Math.Abs(Math.Round(Convert.ToSingle(dtrow["ShipQty"].ToString() == "" ? "0" : dtrow["ShipQty"].ToString()), 0));
                StKey.Amount6 = Math.Abs(Math.Round(Convert.ToSingle(dtrow["UnShipQty"].ToString() == "" ? "0" : dtrow["UnShipQty"].ToString()), 0));
            }

            details.Add(StKey);
        }

        return details.ToArray();
    }

    public class CKeyDet
    {
        public string Name { get; set; }
        public string Name1 { get; set; }
        public string Name2 { get; set; }
        public string Name3 { get; set; }
        public string Name4 { get; set; }
        public string Name5 { get; set; }
        public string Name6 { get; set; }
        public string Name7 { get; set; }

        public string Name8 { get; set; }
        public string Name9 { get; set; }
        public string Name10 { get; set; }
        public string Name11 { get; set; }

        public double Amount { get; set; }
        public double Amount2 { get; set; }
        public double Amount3 { get; set; }
        public double Amount4 { get; set; }
        public double Amount5 { get; set; }
        public double Amount6 { get; set; }
    }

    #endregion

}