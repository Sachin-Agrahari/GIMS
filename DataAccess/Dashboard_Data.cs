using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class Dashboard_Data
    {

      

        public List<En_Dashboard> BindUnshippedOrder()
        {
            DataTable dt = new DataTable();
            List<En_Dashboard> details = new List<En_Dashboard>();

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
                En_Dashboard StKey = new En_Dashboard();
                StKey.Name = dtrow["DName"].ToString();
                StKey.Amount = Convert.ToInt64(dtrow["Qty"].ToString()) / 100000;
                StKey.Name1 = dtrow["Duration"].ToString();
                details.Add(StKey);
            }
            return details;
        }

        public List<En_Dashboard> BindBuyerUnshippedOrder()
        {
            DataTable dt = new DataTable();
            List<En_Dashboard> details = new List<En_Dashboard>();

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
                En_Dashboard StKey = new En_Dashboard();
                StKey.Name = dtrow["buyer"].ToString();
                StKey.Amount = Convert.ToInt64(dtrow["Qty"].ToString()) / 100000;
                StKey.Name1 = dtrow["Duration"].ToString();
                StKey.Name2 = dtrow["BuyerID"].ToString();
                details.Add(StKey);
            }
            return details;
        }

        public List<En_Dashboard> BindYearRevenue()
        {
            DataTable dt = new DataTable();
            List<En_Dashboard> details = new List<En_Dashboard>();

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
                En_Dashboard StKey = new En_Dashboard();
                StKey.Name = dtrow["MnthName"].ToString().Trim();
                StKey.Amount2 = Math.Round(Convert.ToSingle(dtrow["Curr_amt_inr"].ToString()), 2);
                StKey.Amount = Math.Round(Convert.ToSingle(dtrow["Pre_amt_inr"].ToString()), 2);
                StKey.Name1 = dtrow["Curr_Yr"].ToString() + " (" + dtrow["Total_Curr"].ToString() + ")";
                StKey.Name2 = dtrow["Pre_Yr"].ToString() + " (" + dtrow["Total_Pre"].ToString() + ")";
                StKey.Name3 = " with In Hand-" + dtrow["Total_UnShippedValue"].ToString();//dtrow["Total_Curr"].ToString();
                //    StKey.Name4 = dtrow["Total_Pre"].ToString();
                details.Add(StKey);
            }

            return details;
        }



        public List<En_Dashboard> BindProfitLoss(string fromDate, string toDate, string GraphType, string ReportType, string Compcode
            , string Buyer, string Merchandiser, string ProdMerchant, string Brand, string Division, string Season, string DESCRIPTION)
        {
            DataTable dt = new DataTable();
            List<En_Dashboard> details = new List<En_Dashboard>();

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
                En_Dashboard StKey = new En_Dashboard();
                // StKey.Amount = Math.Round(Convert.ToSingle(dtrow["Sale"].ToString()),2);
                StKey.Amount2 = Math.Round(Convert.ToSingle(dtrow["Profit"].ToString() == "" ? "0" : dtrow["Profit"].ToString()), 2);
                StKey.Amount3 = Math.Abs(Math.Round(Convert.ToSingle(dtrow["Loss"].ToString() == "" ? "0" : dtrow["Loss"].ToString()), 2));
                StKey.Amount = Math.Abs(Math.Round(Convert.ToSingle(dtrow["Sale"].ToString() == "" ? "0" : dtrow["Sale"].ToString()), 2));
                // if (ReportType == "month")
                StKey.Name = dtrow["DataHead"].ToString();
                if (ReportType == "All")
                    StKey.Amount4 = Math.Abs(Math.Round(Convert.ToSingle(dtrow["UnShippedValue"].ToString() == "" ? "0" : dtrow["UnShippedValue"].ToString()), 2));

                details.Add(StKey);
            }

            return details;
        }



    }
}