
using DataAccess;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Services;
using System.Web.Services;

namespace GIMS.Controllers
{
    public class DashBoardOrderController : Controller
    {
        General objGen = new General();
        CommanClass ObjCom = new CommanClass();
        // GET: /DashBoardOrder/
        public ActionResult Index()
        {
            ViewBag.AllowDrillDown = objGen.GetAllowDrillDown();
            return View();
        }

        //[WebMethod]
        //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
        public ActionResult BindBuyerUnshippedOrder(string ReportType, int projected)
        {
            DataTable dt = new DataTable();
            List<CKeyDet> details = new List<CKeyDet>();

            string str = "";
            str = " Sp_OrderGraph '01-Jan-2021' ,'15-jul-2021' ,'" + ReportType + "','','','','','','','','',2 ," + projected + "";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                CKeyDet StKey = new CKeyDet();
                StKey.Name = dtrow["DataValue"].ToString();
                if (projected == 0)
                    StKey.Amount = Math.Round(Convert.ToInt64(dtrow["Qty"].ToString()) / 100000.0, 0);
                else
                    StKey.Amount = Math.Round(Convert.ToInt64(dtrow["Qty"].ToString()) / 100000.0, 1);
                StKey.Amount2 = Convert.ToInt64(dtrow["Qty"].ToString());
                StKey.Name1 = dtrow["Duration"].ToString();
                StKey.Name2 = dtrow["DataID"].ToString();
                details.Add(StKey);
            }

            return Json(new { aaData = details.ToArray() }, JsonRequestBehavior.AllowGet); 
        }

        //[WebMethod]
        //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
        public ActionResult BindUnshippedOrder(int Projected)
        {
            DataTable dt = new DataTable();
            List<CKeyDet> details = new List<CKeyDet>();

            string SetPermission = " and  1=2 ";
            //if(ObjCom.CheckPermission("DASHBOARD BUYERORDER GRAPH", string Permission))
            //{

            //}

            string str = "";
            if (Projected == 0)
            {

                str = " Select	Case when Year(SSD.FIRST_DELIVERY_DATE) <= Year(GETDATE()) and Month(SSD.FIRST_DELIVERY_DATE) <= Month(GETDATE()) then 'Current Month' ";
                str += " 	when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
                str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
                str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
                str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,4,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,4,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
                str += " 		else 'After '+ DATENAME(month,DateAdd(m,4,GETDATE()))  end DName";
                str += " 		, sum(case when SSD.Status in ('Un shipped','Partial') then FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Qty ";
                str += " 		, sum(case when SSD.Status in ('Projected') then FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Projected ";
                str += " 		, sum(case when SSD.Status in ('Hold') then FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Hold ";
                str += " , Max(Case when Year(SSD.FIRST_DELIVERY_DATE) <= Year(GETDATE()) and Month(SSD.FIRST_DELIVERY_DATE) <= Month(GETDATE()) then 0  	";
                str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then 1  ";
                str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then 2 ";
                str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then 3  ";
                str += " when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,4,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,4,GETDATE())) then 4  ";
                str += " else 5 end ) ";
                str += "  ,Convert(varchar, min(SSD.FIRST_DELIVERY_DATE),106) + ' To ' + CONVERT(varchar,max(SSD.FIRST_DELIVERY_DATE),106) Duration ";
                str += "from Style_Size_Delivery SSD ";
                str += " 		Left Join Export_Order_Detail EOD on EOD.EDP_NUMBER = SSD.EDP_NUMBER and EOD.Compcode = SSD.Compcode ";
                str += " 		Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number";
                str += " 		Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
                str += "where SSD.Status in ('Un shipped','Partial','Projected','Hold') and Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0 and  EOD.Edp_number = EOD.Group_nm    ";
                str += "Group by Case when Year(SSD.FIRST_DELIVERY_DATE) <= Year(GETDATE()) and Month(SSD.FIRST_DELIVERY_DATE) <= Month(GETDATE()) then 'Current Month' ";
                str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,1,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,1,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
                str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,2,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,2,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE) ";
                str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,3,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,3,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  ";
                str += " 		when Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(m,4,GETDATE())) and Month(SSD.FIRST_DELIVERY_DATE) = Month(DateAdd(m,4,GETDATE())) then DATENAME(month,SSD.FIRST_DELIVERY_DATE)  ";
                str += " 		else 'After '+ DATENAME(month,DateAdd(m,4,GETDATE()))  end ";
                str += "Order by 5";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                foreach (DataRow dtrow in dt.Rows)
                {
                    CKeyDet StKey = new CKeyDet();
                    StKey.Name = dtrow["DName"].ToString();
                    StKey.Amount = Math.Round(Convert.ToInt64(dtrow["Qty"].ToString()) / 100000.0, 0);
                    StKey.Amount2 = Convert.ToInt64(dtrow["Qty"].ToString());
                    StKey.Amount3 = Convert.ToInt64(dtrow["Projected"].ToString());
                    StKey.Amount4 = Convert.ToInt64(dtrow["Hold"].ToString());
                    StKey.Name1 = dtrow["Duration"].ToString();
                    details.Add(StKey);
                }

            }

            if (Projected == 1)
            {
                str += " Select		Left(DATENAME(month,SSD.FIRST_DELIVERY_DATE),3)+'-' + cast(year(SSD.FIRST_DELIVERY_DATE) -2000 as varchar(5))  DName ";
                str += "     , sum(case when SSD.Status in ('Un shipped','Partial') then FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Qty  ";
                str += "     , sum(case when SSD.Status in ('Projected','Hold') then FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Projected   ";
                str += "     ,Convert(varchar, min(SSD.FIRST_DELIVERY_DATE),106) MinDuration  ";
                str += "     ,CONVERT(varchar,max(SSD.FIRST_DELIVERY_DATE),106) MaxDuration  ";
                str += "     ,month(SSD.FIRST_DELIVERY_DATE) Mnth ,year(SSD.FIRST_DELIVERY_DATE) Yr ,Left(DATENAME(month,SSD.FIRST_DELIVERY_DATE),3) MName ";
                str += " from Style_Size_Delivery SSD  		 ";
                str += " Left Join Export_Order_Detail EOD on EOD.EDP_NUMBER = SSD.EDP_NUMBER and EOD.Compcode = SSD.Compcode  		 ";
                str += " Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number 		 ";
                str += " Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME  ";
                str += " where SSD.Status in ('Projected','Hold') and Eo.Job_Buyer = 'B'  ";
                str += "    and isnull(PM.Local_Sale,0) = 0 and  EOD.Edp_number = EOD.Group_nm     ";
                str += " Group by  Left(DATENAME(month,SSD.FIRST_DELIVERY_DATE),3)+'-' + cast(year(SSD.FIRST_DELIVERY_DATE)-2000  as varchar(5)) ";
                str += "  ,month(SSD.FIRST_DELIVERY_DATE)  ,year(SSD.FIRST_DELIVERY_DATE) ,Left(DATENAME(month,SSD.FIRST_DELIVERY_DATE),3) ";
                str += " Order by year(SSD.FIRST_DELIVERY_DATE)  ,month(SSD.FIRST_DELIVERY_DATE)  ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                string MinDuration = "", MaxDuration = "";
                int CntRow = 1;
                double Amount = 0, Amount2 = 0, Amount3 = 0;
                CKeyDet StKey = new CKeyDet();
                foreach (DataRow dtrow in dt.Rows)
                {
                    StKey = new CKeyDet();
                    MaxDuration = dtrow["MaxDuration"].ToString();

                    Amount += Math.Round(Convert.ToInt64(dtrow["Qty"].ToString()) / 100000.0, 0);
                    Amount2 += Convert.ToInt64(dtrow["Qty"].ToString());
                    Amount3 += Convert.ToInt64(dtrow["Projected"].ToString());

                    if (CntRow <= 6)
                    {
                        MinDuration = dtrow["MinDuration"].ToString();
                        StKey.Name = dtrow["DName"].ToString();
                        StKey.Amount = Amount;
                        StKey.Amount2 = Amount2;
                        StKey.Amount3 = Amount3;
                        StKey.Name1 = MinDuration + " To " + MaxDuration;
                        Amount = 0; Amount2 = 0; Amount3 = 0;
                    }

                    details.Add(StKey);
                    CntRow++;
                }

                if (Amount3 > 0)
                {
                    StKey = new CKeyDet();
                    StKey.Name = "After";
                    StKey.Amount = Amount;
                    StKey.Amount2 = Amount2;
                    StKey.Amount3 = Amount3;
                    StKey.Name1 = MinDuration + " To " + MaxDuration;
                    details.Add(StKey);
                }

            }
           // return details.ToArray();
            return Json(new { aaData = details.ToArray() }, JsonRequestBehavior.AllowGet); 
        }

        //[WebMethod]
        //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
        public ActionResult BindUnshippedOrderPremiseswise()
        {
            DataTable dt = new DataTable();
            List<CKeyDet> details = new List<CKeyDet>();

            string str = "";
            //str = " Select	SSD.PREMISES, sum(FIRST_QUANTITY - isnull(Shipped_Quantity,0))  Qty ";
            //str += " from Style_Size_Delivery SSD  		 ";
            //str += " 	Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number 		 ";
            //str += " 	Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
            //str += " where SSD.Status in ('Un shipped','Partial') and Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0 ";
            //str += " 	and MONTH(SSD.FIRST_DELIVERY_DATE) = MONTH(Getdate()) ";
            //str += " 	and Year(SSD.BUYER_DELIVERY_DATE) = Year(Getdate()) ";
            //str += " Group by SSD.PREMISES";

            str = " Select case when SSD.PREMISES ='RC-17/22' then case when ActSegments = Segments and Segments ='Knitted' then  PR.N_CompCode + '(2nd)' else  PR.N_CompCode + '(1st)' End else PR.N_CompCode end  PREMISES";
            str += "       , sum( case when (MONTH(SSD.FIRST_DELIVERY_DATE) = MONTH(Getdate())  and Year(SSD.FIRST_DELIVERY_DATE) = Year(Getdate()) ) then  FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Qty  ";
            str += "       , sum( case when (MONTH(SSD.FIRST_DELIVERY_DATE) = MONTH(DateAdd(mm,1,Getdate())) and Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(mm,1,Getdate())) ) then  FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Qty2  ";
            str += "      ,Left(DateNAme(month,Getdate()),3) Name1 ";
            str += "     ,Left(DateNAme(month,DateAdd(mm,1,Getdate())),3) Name2 ";
            str += "  from Style_Size_Delivery SSD  		 ";
            str += "    Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number 		  ";
            str += "    Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
            str += "    Left Join Premises PR on PR.Premises =SSD.PREMISES ";
            str += "   where SSD.Status in ('Un shipped','Partial') and Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0  ";
            str += "  and  ";
            str += "  ( ";
            str += "      (MONTH(SSD.FIRST_DELIVERY_DATE) = MONTH(Getdate())  and Year(SSD.FIRST_DELIVERY_DATE) = Year(Getdate()) ) ";
            str += "     OR ";
            str += "     (MONTH(SSD.FIRST_DELIVERY_DATE) = MONTH(DateAdd(mm,1,Getdate())) and Year(SSD.FIRST_DELIVERY_DATE) = Year(DateAdd(mm,1,Getdate())) ) ";
            str += "  ) ";
            str += "  Group by case when SSD.PREMISES ='RC-17/22' then case when ActSegments = Segments and Segments ='Knitted' then  PR.N_CompCode + '(2nd)' else PR.N_CompCode + '(1st)' End else PR.N_CompCode end  ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                CKeyDet StKey = new CKeyDet();
                StKey.Name = dtrow["PREMISES"].ToString();
                StKey.Amount = Convert.ToSingle(dtrow["Qty"].ToString()) / 100000.0;
                StKey.Amount2 = Convert.ToSingle(dtrow["Qty2"].ToString()) / 100000.0;
                StKey.Name1 = dtrow["Name1"].ToString();
                StKey.Name2 = dtrow["Name2"].ToString();
                details.Add(StKey);
            }
           // return details.ToArray();
            return Json(new { aaData = details.ToArray() }, JsonRequestBehavior.AllowGet); 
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
        }
	}
}