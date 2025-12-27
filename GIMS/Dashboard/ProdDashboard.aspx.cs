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
using DataAccess;

public partial class Dashboard_ProdDashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckOnline()
    {
        string OnlinePort = ConfigurationManager.AppSettings["OnlinePort"].ToString();
        return OnlinePort;
    }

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
    public static CKeyDet[] BindUnshippedOrderPremiseswise()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "";
        //str = " Select	SSD.PREMISES, sum(FIRST_QUANTITY - isnull(Shipped_Quantity,0))  Qty ";
        //str += " from Style_Size_Delivery SSD  		 ";
        //str += " 	Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number 		 ";
        //str += " 	Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
        //str += " where SSD.Status in ('Un shipped','Partial') and Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0 ";
        //str += " 	and MONTH(SSD.BUYER_DELIVERY_DATE) = MONTH(Getdate()) ";
        //str += " 	and Year(SSD.BUYER_DELIVERY_DATE) = Year(Getdate()) ";
        //str += " Group by SSD.PREMISES";

        str = " Select case when SSD.PREMISES ='RC-17/22' then case when ActSegments = Segments and Segments ='Knitted' then  PR.N_CompCode + '(2nd)' else  PR.N_CompCode + '(1st)' End else PR.N_CompCode end  PREMISES";
        str += "       , sum( case when (MONTH(SSD.BUYER_DELIVERY_DATE) = MONTH(Getdate())  and Year(SSD.BUYER_DELIVERY_DATE) = Year(Getdate()) ) then  FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Qty  ";
        str += "       , sum( case when (MONTH(SSD.BUYER_DELIVERY_DATE) = MONTH(DateAdd(mm,1,Getdate())) and Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(mm,1,Getdate())) ) then  FIRST_QUANTITY - isnull(Shipped_Quantity,0) else 0 end)  Qty2  ";
        str += "      ,Left(DateNAme(month,Getdate()),3) Name1 ";
        str += "     ,Left(DateNAme(month,DateAdd(mm,1,Getdate())),3) Name2 ";
        str += "  from Style_Size_Delivery SSD  		 ";
        str += "    Left Join EXPORT_ORDER Eo on SSD.Key_number = EO.Key_number 		  ";
        str += "    Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
        str += "    Left Join Premises PR on PR.Premises =SSD.PREMISES ";
        str += "   where SSD.Status in ('Un shipped','Partial') and Eo.Job_Buyer = 'B' and isnull(PM.Local_Sale,0) = 0  ";
        str += "  and  ";
        str += "  ( ";
        str += "      (MONTH(SSD.BUYER_DELIVERY_DATE) = MONTH(Getdate())  and Year(SSD.BUYER_DELIVERY_DATE) = Year(Getdate()) ) ";
        str += "     OR ";
        str += "     (MONTH(SSD.BUYER_DELIVERY_DATE) = MONTH(DateAdd(mm,1,Getdate())) and Year(SSD.BUYER_DELIVERY_DATE) = Year(DateAdd(mm,1,Getdate())) ) ";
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
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindAvailableMinute(string LinePlanDate)
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "";
        str = " Select  DDATE,compcode,[lineNo],machine ";
        str += " 	into #Days ";
        str += " 	from DaysList, [lineNo]   ";
        str += " where  DDAte >= Convert(varchar,GetDate(),106)  and DDAte <= '" + LinePlanDate + "' and Process ='Sewing' and LineClose = 0 and Holiday  =0 ";

        str += " Select PR.N_CompCode,sum(machine * 8 *60) TotalMin , sum(case when (isnull(minu,0)*60) <= (machine * 8 *60) then (isnull(minu,0)*60) else (machine * 8 *60) end) PlanMin    ";
        str += " 	,round(sum(case when (isnull(minu,0)*60) <= (machine * 8 *60) then (isnull(minu,0)*60) else (machine * 8 *60) end)*100/ sum(machine * 8 *60),2)  	 PlanPer  ";
        str += " 	,sum(machine * 8 *60)  - sum(case when isnull(minu,0)*60 <= machine * 8 *60 then isnull(minu,0)*60 else machine * 8 *60 end)	 Avi  ";
        str += " 	,round((sum(machine * 8 *60)  - sum(case when isnull(minu,0)*60 <= machine * 8 *60 then isnull(minu,0)*60 else machine * 8 *60 end))*100/ sum(machine * 8 *60) ,2)	 AviPer  ";
        str += " 	,PR.CompCode ,Convert(varchar,Min(DDATE),106) MinDate, '" + LinePlanDate + "' MaxDate ";// Convert(varchar,Max(DDATE),106) MaxDate ";
        str += " from   #Days D  ";
        str += " 	Left Join	(Select PlanDate,Pre.Compcode,Line,sum(No_of_Hours * No_Of_Operator) minu   ";
        str += " 					from (Select CompCode from [LineNO] where Process ='Sewing' and compcode <> 'GG198' and LineClose = 0 Group by CompCode)  Pre ";
        str += "                    Left join Ol_FR_PlaningData P on Pre.CompCode = P.CompCode  ";
        str += " 				Group by PlanDate,Pre.Compcode,Line) PP on D.DDate = PP.Plandate and D.Compcode = PP.Compcode and D.[lineNo] = PP.Line ";
        str += " 	Left join PREMISES PR on PR.CompCode = D.compcode where PR.CompCode <> 'GG198' ";
        str += " Group by PR.N_CompCode,PR.CompCode ";
        str += " Order by 1,2 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["N_CompCode"].ToString().Trim();
            StKey.Amount = Convert.ToSingle(dtrow["PlanPer"].ToString());
            StKey.Amount2 = Convert.ToSingle(dtrow["AviPer"].ToString());
            StKey.Name1 = dtrow["CompCode"].ToString();
            StKey.Name2 = dtrow["MinDate"].ToString();
            StKey.Name3 = dtrow["MaxDate"].ToString();
            details.Add(StKey);
        }
        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindAvailableMinuteLineWise(string LinePlanDate)
    {
        string CompCode = "GGNOIDA001";
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "";
        str = " Select  DDATE,compcode,[lineNo],machine ";
        str += " 	into #Days ";
        str += " 	from DaysList, [lineNo]   ";
        str += " where  DDAte >= Convert(varchar,GetDate(),106)  and DDAte <= '" + LinePlanDate + "' and Process ='Sewing' and LineClose = 0 and Holiday  =0 ";

        str += " Select PR.N_CompCode,sum(machine * 8 *60) TotalMin , sum(case when (isnull(minu,0)*60) <= (machine * 8 *60) then (isnull(minu,0)*60) else (machine * 8 *60) end) PlanMin    ";
        str += " 	,round(sum(case when (isnull(minu,0)*60) <= (machine * 8 *60) then (isnull(minu,0)*60) else (machine * 8 *60) end)*100/ sum(machine * 8 *60),2)  	 PlanPer  ";
        str += " 	,sum(machine * 8 *60)  - sum(case when isnull(minu,0)*60 <= machine * 8 *60 then isnull(minu,0)*60 else machine * 8 *60 end)	 Avi  ";
        str += " 	,round((sum(machine * 8 *60)  - sum(case when isnull(minu,0)*60 <= machine * 8 *60 then isnull(minu,0)*60 else machine * 8 *60 end))*100/ sum(machine * 8 *60) ,2)	 AviPer  ";
        str += " 	,PR.CompCode ,Convert(varchar,Min(DDATE),106) MinDate, '" + LinePlanDate + "' MaxDate ";// Convert(varchar,Max(DDATE),106) MaxDate ";
        str += " from   #Days D  ";
        str += " 	Left Join	(Select PlanDate,Pre.Compcode,Line,sum(No_of_Hours * No_Of_Operator) minu   ";
        str += " 					from (Select CompCode from [LineNO] where Process ='Sewing' and compcode <> 'GG198' and LineClose = 0 Group by CompCode)  Pre ";
        str += "                    Left join Ol_FR_PlaningData P on Pre.CompCode = P.CompCode  ";
        str += " 				Group by PlanDate,Pre.Compcode,Line) PP on D.DDate = PP.Plandate and D.Compcode = PP.Compcode and D.[lineNo] = PP.Line ";
        str += " 	Left join PREMISES PR on PR.CompCode = D.compcode where PR.CompCode = '" + CompCode + "' ";
        str += " Group by PR.N_CompCode,PR.CompCode ";
        str += " Order by 1,2 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["N_CompCode"].ToString().Trim();
            StKey.Amount = Convert.ToSingle(dtrow["PlanPer"].ToString());
            StKey.Amount2 = Convert.ToSingle(dtrow["AviPer"].ToString());
            StKey.Name1 = dtrow["CompCode"].ToString();
            StKey.Name2 = dtrow["MinDate"].ToString();
            StKey.Name3 = dtrow["MaxDate"].ToString();
            details.Add(StKey);
        }
        return details.ToArray();
    }



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindSaleYear()
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "Declare @MaxDate varchar(50) ";
        str += " Select @MaxDate = Convert(varchar, Max(Challan_Date),106) from Shipment_Confirm where Status = 'Confirm'  ";
        str += " Select Year(Ch_Ord_Dt) Yr,round(sum(amt_inr),0) amt_inr,sum(case when Month(Ch_Ord_Dt)  = Month(GetDate()) then  amt_inr else 0 end ) MnthTotal ";
        str += "     , DateName(Month,GetDate() )  MonthName,sum(case when Ch_Ord_Dt  =   @MaxDate then  amt_inr else 0 end ) YesterdayTotal  ";
        str += "  , @MaxDate CurrentDate ";
        str += " from ( ";
        str += "	Select  P.Ch_Ord_Dt,sum(S.amt_inr) amt_inr from Production P Left join SHP_DETAIL S on S.prod_ref_id = P.id ";
        str += "	where P.poProcessType = 31 ";
        str += "	Group by P.Ch_Ord_Dt ";
        str += "	Union ";
        str += "	Select S.Challan_Dt,sum(S.amt_inr) amt_inr from ShipTab S ";
        str += "	Group by S.Challan_Dt ";
        str += " ) a where Year(Ch_Ord_Dt)  = Year(GetDate()) ";
        str += " Group by  Year(Ch_Ord_Dt)  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["Yr"].ToString();
            StKey.Amount = Convert.ToInt64(dtrow["amt_inr"].ToString()) / 10000000;
            StKey.Amount2 = Math.Round(Convert.ToSingle(dtrow["MnthTotal"].ToString()) / 10000000, 2);
            StKey.Amount3 = Math.Round(Convert.ToSingle(dtrow["YesterdayTotal"].ToString()) / 10000000, 2);
            StKey.Name2 = dtrow["MonthName"].ToString();
            StKey.Name1 = dtrow["CurrentDate"].ToString().Replace(" ", "-");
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
        str += " from  ( 	 ";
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

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["MnthName"].ToString().Trim();
            StKey.Amount = Math.Round(Convert.ToSingle(dtrow["Curr_amt_inr"].ToString()), 2);
            StKey.Amount2 = Math.Round(Convert.ToSingle(dtrow["Pre_amt_inr"].ToString()), 2);
            StKey.Name1 = dtrow["Curr_Yr"].ToString();
            StKey.Name2 = dtrow["Pre_Yr"].ToString();
            details.Add(StKey);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindSummaryEff(string EffDate)
    {
        // if (EffDate == "")
        //      EffDate = "10-Aug-2021";

        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = " ";//Select case when Pre.CompCode ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when  Pre.CompCode  ='RC17/22' and S.Shift ='Knitted' then PR.N_CompCode + ' (2nd Floor)' else PR.N_CompCode end Premises ,CONVERT(varchar, S.PlanDate,106) DateName , ";
        // str += "	round(  sum(ProdQty * Eo.SMV * 100) / (sum( (WH_Hrs*  isnull((S.Emp_Count_OP_Per),0)) + (isnull(OT_HRS,0) * isnull(S.Emp_Count_OP_OT_Per,0) )) *60),0) Eff,PR.CompCode ";

        //str += " round(  sum(ProdQty * Eo.SMV * 100) / ";
        //str += "  ((sum( (WH_Hrs*  isnull((S.Emp_Count_OP_Per),0)) + (isnull(OT_HRS,0) * isnull(S.Emp_Count_OP_OT_Per,0) )) *60)+";
        //str += "  (MAX( Isnull(Fixed_Count_op,0)) * (MAX(ISNULL(WH_Hrs,0))+ MAX(ISNULL(OT_HRS,0))) * 60))";
        //str += "  ,0) EFF,PR.CompCode ";

        //str += " , Convert(varchar,S.PlanDate,106) PlanDate,S.Shift ";
        //str += " from  (Select CompCode from [LineNO] where Process ='Sewing' and compcode <> 'GG198' and LineClose = 0 Group by CompCode) Pre ";
        //str += "    Left join Vw_IE_Cst_Summary_Cost S  on Pre.CompCode = S.Premises   and Department  ='SEWING'    ";
        //if (EffDate != "")
        //    str += " and S.PlanDate = '" + EffDate + "'  ";
        //else
        //    str += " and S.PlanDate = (Select Convert(varchar, Max(DDate),106) from DaysList where Holiday = 0 and  DateAdd(dd,2,DDate)  < Convert(date,GetDate(),106))   ";
        //str += "    Left Join EXPORT_ORDER EO on S.Key_Number = EO.KEY_NUMBER		 ";
        //str += "    Left join PREMISES PR on PR.CompCode = Pre.CompCode		 ";

        //str += " Group by  case when Pre.CompCode ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when Pre.CompCode ='RC17/22' and S.Shift ='Knitted' then PR.N_CompCode + ' (2nd Floor)' else PR.N_CompCode end , S.PlanDate,PR.CompCode,S.Shift ";
        //str += " Order by 1 ";

        if (EffDate == "")
        {
            str = " Select Convert(varchar, Max(DDate),106) from DaysList where Holiday = 0 and  DateAdd(dd,(case when  GETDATE() > Convert(varchar,GETDATE(),106) + ' 12:00' then 0 else 1 end),DDate)  < Convert(date,GetDate(),106) ";
            EffDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }

        str = " sp_Lost_Summary '" + EffDate + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table  style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width: 1100px;color: black;'  cellspacing='0' cellpadding=3' bordercolor='#7e7e7e' border='1'  >");
        strReport.Append("<thead >");
        strReport.Append("<tr style='background-color: #c0c0c0;height: 30px;' >");
        foreach (DataColumn dtrow in dt.Columns)
        {
            if (dtrow.ColumnName != "Sr_no")
            {
                string cls = "";
                if (dtrow.ColumnName != "Description")
                    cls = "text-align:right;";

                if (dtrow.ColumnName.Contains("RC17/22 (1st Floor)"))
                    strReport.Append("<th style='border:1px solid black;" + cls + "' >RC17/22 <br/>(1st Floor)</th>");
                else if (dtrow.ColumnName.Contains("RC17/22 (2nd Floor)"))
                    strReport.Append("<th style='border:1px solid black;" + cls + "' >RC17/22 <br/>(2nd Floor)</th>");
                else
                    strReport.Append("<th style='border:1px solid black;" + cls + "' >" + dtrow.ColumnName + "</th>");
            }
        }
        strReport.Append("</tr>");
        strReport.Append("</thead >");
        strReport.Append("<tbody>");
        foreach (DataRow dtrow in dt.Rows)
        {
            strReport.Append("<tr style='height: 30px;' >");
            foreach (DataColumn dtCol in dt.Columns)
            {
                string cls = "";
                if (dtCol.ColumnName != "Description")
                    cls = "text-align:right;";

                if (dtCol.ColumnName != "Sr_no")
                {
                    strReport.Append("<td style='border:1px solid black;" + cls + "' >" + dtrow[dtCol.ColumnName] + "</td>");
                }
            }
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString() + "*" + EffDate;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindDailySummaryEff(string EffDate)
    {

        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = " ";

        if (EffDate == "")
        {
            str = " Select Convert(varchar, Max(DDate),106) from DaysList where Holiday = 0 and  DateAdd(dd,(case when  GETDATE() > Convert(varchar,GETDATE(),106) + ' 12:00' then 0 else 1 end),DDate)  < Convert(date,GetDate(),106) ";
            EffDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }

        str = " sp_Lost_Summary '" + EffDate + "',1 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table  style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width: 1100px;color: black;border:1px solid black;'  cellspacing='0' cellpadding=3' bordercolor='#7e7e7e' border='1'  >");
        StrRep.Append("<thead >");
        StrRep.Append("<tr style='background-color: #c0c0c0;height: 30px;' >");

        StrRep.Append("<th style='text-align:left;border:1px solid black;' rowspan='2' >Unit</th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' rowspan='2' > Line </th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' rowspan='2' > Tailor </th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' rowspan='2' > Checker </th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' rowspan='2' > Helper </th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' rowspan='2' > Helper(%) </th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' rowspan='2' > Recutter </th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' rowspan='2' > Pcs Made </th>");
        StrRep.Append("<th style='text-align:center;border:1px solid black;' colspan='2' > Eff </th>");
        
        StrRep.Append("<th style='text-align:left;border:1px solid black;'  rowspan='2' >Remarks</th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;'  rowspan='2' >Lost Revenue</th>");

        StrRep.Append("<th style='text-align:center;border:1px solid black;' Colspan=2 >Costing Data</th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;'   rowspan='2' >Avg Sam</th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' rowspan='2' > Months Eff </th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");


        StrRep.Append("<th style='text-align:right;border:1px solid black;' >Target</th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' >Actual</th>");

        StrRep.Append("<th style='text-align:right;border:1px solid black;' >Per PC Cost</th>");
        StrRep.Append("<th style='text-align:right;border:1px solid black;' >Per Min Cost</th>");

        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");


        float Line_Total = 0, tailor_Total = 0, Checker_Total = 0, Helper_Total = 0, ReCutting_Total = 0, ProdQty_Total = 0, TargetEff_Total = 0
            , Effy_Total = 0, Months_avg_Total = 0, cnt_Total = 0, Revenue_Total = 0;
        string Shift = "";
        string Style = "";

        if (dt.Rows.Count > 0)
        {
            // Shift = dt.Rows[1]["Shift"].ToString();
        }

        for (int i = 0; i < dt.Rows.Count; i++)
        {


            cnt_Total++;


            Line_Total += ConvertToFloat(dt.Rows[i]["Line"].ToString());
            tailor_Total += ConvertToFloat(dt.Rows[i]["tailor"].ToString());
            Checker_Total += ConvertToFloat(dt.Rows[i]["Checker"].ToString());
            Helper_Total += ConvertToFloat(dt.Rows[i]["Helper"].ToString());
            ReCutting_Total += ConvertToFloat(dt.Rows[i]["ReCutting"].ToString());
            ProdQty_Total += ConvertToFloat(dt.Rows[i]["ProdQty"].ToString());
            TargetEff_Total += ConvertToFloat(dt.Rows[i]["TargetEff"].ToString());
            Effy_Total += ConvertToFloat(dt.Rows[i]["Eff"].ToString());
            Months_avg_Total += ConvertToFloat(dt.Rows[i]["Months_avg"].ToString());
            Revenue_Total += ConvertToFloat(dt.Rows[i]["Revenue"].ToString());

            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:left;border:1px solid black;'>" + dt.Rows[i]["N_Compcode"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["Line"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["tailor"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["Checker"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["Helper"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["Helper_per"].ToString() + "% </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["ReCutting"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["ProdQty"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["TargetEff"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["Eff"].ToString() + " </td>");            
            StrRep.Append("<td style='text-align:left;border:1px solid black;'>" + dt.Rows[i]["Remark"].ToString() + "</td>");

            if (ConvertToFloat(dt.Rows[i]["Revenue"].ToString()) > 0)
            {
                Style = "color: green;";
                StrRep.Append("<td style='text-align:right;border-top: 1px solid black;" + Style + "'" + SetColor(dt.Rows[i]["Revenue"].ToString()) + "'>" + CommonModule.ConvertStringToFloat(dt.Rows[i]["Revenue"].ToString()).ToString("#####") + "</td>");
            }
            else
            {
                Style = "color: red;";
                StrRep.Append("<td style='text-align:right;border-top: 1px solid black;" + Style + "'" + SetColor(dt.Rows[i]["Revenue"].ToString()) + "'>" + CommonModule.ConvertStringToFloat(dt.Rows[i]["Revenue"].ToString()).ToString("#####") + "</td>");
            }
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["Per_Pc_Swg"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + CommonModule.ConvertStringToFloat(dt.Rows[i]["Per_Min_Swg_Cost"].ToString()).ToString("#####.00") + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + CommonModule.ConvertStringToFloat(dt.Rows[i]["AvgSAM"].ToString()).ToString("#####.00") + " </td>");
            StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + dt.Rows[i]["Months_avg"].ToString() + " </td>");
            StrRep.Append("</tr>");
        }



        StrRep.Append("<tr  style='background-color: #c0c0c0; border-bottom: solid 1px #000000;font-weight: bold;' >");
        StrRep.Append("<td style='text-align:left;border:1px solid black;'> Total </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + Line_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + tailor_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + Checker_Total.ToString() + " </td>");        
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + Helper_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + (Helper_Total * 100 / tailor_Total).ToString("#####") + " </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + ReCutting_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + ProdQty_Total.ToString() + " </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + (TargetEff_Total / cnt_Total).ToString("#####") + " </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + (Effy_Total / cnt_Total).ToString("#####") + " </td>");
        
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > </td>");
        if (Revenue_Total > 0)
        {
            Style = "color: green;";
            StrRep.Append("<td style='text-align:right;border-top: 1px solid black;" + Style + "'" + SetColor(Revenue_Total.ToString()) + "'>" + Revenue_Total.ToString("#####") + "</td>");
        }
        else
        {
            Style = "color: red;";
            StrRep.Append("<td style='text-align:right;border-top: 1px solid black;" + Style + "'" + SetColor(Revenue_Total.ToString()) + "'>" + Revenue_Total.ToString("#####") + "</td>");
        }
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > </td>");
        StrRep.Append("<td style='text-align:right;border:1px solid black;' > " + (Months_avg_Total / cnt_Total).ToString("#####") + " </td>");
        StrRep.Append("</tr>");

        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        return StrRep.ToString() + "*" + EffDate;
    }

    public static float ConvertToFloat(string val)
    {
        if (val == "")
            return Convert.ToSingle(0);
        else
            return Convert.ToSingle(val);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindEff(string EffDate)
    {
        // if (EffDate == "")
        //      EffDate = "10-Aug-2021";

        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = " Select case when Pre.CompCode ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when  Pre.CompCode  ='RC17/22' and S.Shift ='Knitted' then PR.N_CompCode + ' (2nd Floor)' else PR.N_CompCode end Premises ,CONVERT(varchar, S.PlanDate,106) DateName , ";

        //str += " round(  sum(ProdQty * Eo.SMV * 100) / ";
        //str += "  ((sum( (WH_Hrs*  isnull((S.Emp_Count_OP_Per),0)) + (isnull(OT_HRS,0) * isnull(S.Emp_Count_OP_OT_Per,0) )) *60)+";
        //str += "  (MAX( Isnull(Fixed_Count_op,0)) * (MAX(ISNULL(WH_Hrs,0))+ MAX(ISNULL(OT_HRS,0))) * 60))";
        //str += "  ,0) EFF,PR.CompCode ";

        //str += " , Convert(varchar,S.PlanDate,106) PlanDate,S.Shift ";
        //str += " from  (Select CompCode from [LineNO] where Process ='Sewing' and compcode <> 'GG198' and LineClose = 0 Group by CompCode) Pre ";
        //str += "    Left join Vw_IE_Cst_Summary_Cost S  on Pre.CompCode = S.Premises   and Department  ='SEWING'    ";
        //if (EffDate != "")
        //    str += " and S.PlanDate = '" + EffDate + "'  ";
        //else
        //    str += " and S.PlanDate = (Select Convert(varchar, Max(DDate),106) from DaysList where Holiday = 0 and  DateAdd(dd,(case when  GETDATE() > Convert(varchar,GETDATE(),106) + ' 12:00' then 0 else 1 end),DDate)  < Convert(date,GetDate(),106))   ";
        //str += "    Left Join EXPORT_ORDER EO on S.Key_Number = EO.KEY_NUMBER		 ";
        //str += "    Left join PREMISES PR on PR.CompCode = Pre.CompCode		 ";

        //str += " Group by  case when Pre.CompCode ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when Pre.CompCode ='RC17/22' and S.Shift ='Knitted' then PR.N_CompCode + ' (2nd Floor)' else PR.N_CompCode end , S.PlanDate,PR.CompCode,S.Shift ";
        //str += " Order by 1 ";



        str = " Select  S.Premises ,CONVERT(varchar, S.PlanDate,106) DateName  ";
        str += " , FR.Main_Key_Number ,S.Line_no, S.Main_Revenue,S.Main_PlanPcs	  ";
        str += " , Sum(DayCost + s.OtherCost) DayCost ";
        str += " ,SUM(ProdQty) ProdQty,Eo.SMV,Max(WH_Hrs) WH_Hrs,MAX(OT_HRS) OT_HRS ";
        str += " ,SUM(Emp_Count_OP_Per) Emp_Count_OP_Per,SUM(Emp_Count_OP_OT_Per) Emp_Count_OP_OT_Per,Max(Fixed_Count_op) Fixed_Count_op,PlanDate ";
        str += " ,S.Shift ";
        str += " into #TempCST ";
        str += " from  Vw_IE_Cst_Summary_Cost S     ";
        str += "         Left Join EXPORT_ORDER EO on S.Key_Number = EO.KEY_NUMBER    ";
        str += "         Left join PREMISES PR on PR.CompCode = S.Premises ";
        str += "         Left Join [lineNo] L on S.Line_no = L.[lineNo] and L.Process ='Sewing' and PR.CompCode = L.compcode ";
        str += "         left Join VW_FR_Style FR on FR.Key_number  = S.Key_Number ";
        str += " where Department  ='SEWING'   and  isnull(L.Exclue_report,0) = 0 ";
        if (EffDate != "")
            str += " and S.PlanDate = '" + EffDate + "'  ";
        else
            str += " and S.PlanDate = (Select Convert(varchar, Max(DDate),106) from DaysList where Holiday = 0 and  DateAdd(dd,(case when  GETDATE() > Convert(varchar,GETDATE(),106) + ' 12:00' then 0 else 1 end),DDate)  < Convert(date,GetDate(),106))   ";
        str += " Group by   S.Premises  , S.PlanDate,PR.CompCode,S.Shift ,S.premises ";
        str += " 			        , FR.Main_Key_Number ,S.Line_no, S.Main_Revenue,S.Main_PlanPcs ";
        str += " 			        ,PlanDate,Eo.SMV,S.Shift ";

        str += " Select case when Pre.CompCode ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when  Pre.CompCode  ='RC17/22' and S.Shift ='Knitted' then PR.N_CompCode + ' (2nd Floor)' " +
            "   when  Pre.CompCode  ='RCMAN8' then PR.N_CompCode + ' (' + S.Shift + ')'  else PR.N_CompCode end Premises ,CONVERT(varchar, S.PlanDate,106) DateName ,   ";
        str += "     round(  sum(ProdQty * S.SMV * 100) /   ";
        str += "     ((sum( (WH_Hrs*  isnull((S.Emp_Count_OP_Per),0)) + (isnull(OT_HRS,0) * isnull(S.Emp_Count_OP_OT_Per,0) )) *60)+  ";
        str += "     (MAX( Isnull(Fixed_Count_op,0)) * (MAX(ISNULL(WH_Hrs,0))+ MAX(ISNULL(OT_HRS,0))) * 60)),0) EFF,PR.CompCode   ";
        str += "     , Convert(varchar,S.PlanDate,106) PlanDate,S.Shift   ";
        str += "  , round(sum(SMV * Main_PlanPcs) *100 / sum((S.Emp_Count_OP_Per * 8*60) + (S.Emp_Count_OP_OT_Per * S.OT_HRS * 60)),0) PlanEff ";
        str += " from  (Select CompCode from [LineNO] where Process ='Sewing' and compcode <> 'GG198' and LineClose = 0 Group by CompCode) Pre   ";
        str += "     Left join #TempCST S  on Pre.CompCode = S.Premises           ";
        // str += "     and S.PlanDate = (Select Convert(varchar, Max(DDate),106) from DaysList where Holiday = 0 and  DateAdd(dd,(case when  GETDATE() > Convert(varchar,GETDATE(),106) + ' 12:00' then 0 else 1 end),DDate)  < Convert(date,GetDate(),106))          	   ";
        str += "     Left join PREMISES PR on PR.CompCode = Pre.CompCode		  ";
        str += " Group by  case when Pre.CompCode ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when Pre.CompCode ='RC17/22' and S.Shift ='Knitted' then  PR.N_CompCode + ' (2nd Floor)' " +
            " when  Pre.CompCode  ='RCMAN8' then PR.N_CompCode + ' (' + S.Shift + ')'  else PR.N_CompCode end , S.PlanDate,PR.CompCode,S.Shift   ";
        str += " Order by 1  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            // if (dtrow["Eff"].ToString() != "" && dtrow["Eff"].ToString() != "0")
            // {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["Premises"].ToString().Trim();
            StKey.Amount = Convert.ToSingle(dtrow["Eff"].ToString() == "" ? "0" : dtrow["Eff"].ToString());
            StKey.Amount2 = Convert.ToSingle(dtrow["PlanEff"].ToString() == "" ? "0" : dtrow["PlanEff"].ToString());
            StKey.Name1 = dtrow["DateName"].ToString().Replace(" ", "-");

            StKey.Name2 = dtrow["CompCode"].ToString();
            StKey.Name3 = dtrow["PlanDate"].ToString().Replace(" ", "-");
            StKey.Name4 = dtrow["Shift"].ToString();
            details.Add(StKey);
            //}
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindLossRevenue(string PlanDate)
    {
        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        //     if (PlanDate == "")
        //     PlanDate = "10-Aug-2021";

        //string str = "    Select case when Pre.CompCode ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when Pre.CompCode ='RC17/22' and S.Shift ='Knitted' then PR.N_CompCode + ' (2nd Floor)' else PR.N_CompCode end  Premises,CONVERT(varchar, S.PlanDate,106) DateName  ";
        //str += "	 ,round(sum(isnull(Main_Revenue,0))/1000,1) Revenue ,PR.CompCode ";
        //str += " , Convert(varchar,S.PlanDate,106) PlanDate ";
        //str += " , round(sum(EO.SMV * S.PlanPcs) *100 / sum((S.Emp_Count_OP_Per * 8*60) + (S.Emp_Count_OP_OT_Per * S.OT_HRS * 60)),2) PlaningPer ";
        //str += " , sum(S.PlanPcs) PlanPcs, sum(S.ProdQty) ProdQty ";
        //str += " ,round(  sum(ProdQty * Eo.SMV * 100) / ";
        //str += "  ((sum( (WH_Hrs*  isnull((S.Emp_Count_OP_Per),0)) + (isnull(OT_HRS,0) * isnull(S.Emp_Count_OP_OT_Per,0) )) *60)+";
        //str += "  (MAX( Isnull(Fixed_Count_op,0)) * (MAX(ISNULL(WH_Hrs,0))+ MAX(ISNULL(OT_HRS,0))) * 60))";
        //str += "  ,0) EFF";
        //str += "  ,sum(S.DayCost) + sum(S.OtherCost) TotalDayCost ";
        //str += "  ,count(distinct  Line_no ) Line_Cnt ";
        //str += "  ,(sum(S.DayCost) + sum(S.OtherCost) ) / count(distinct  Line_no ) Per_line_cost  ";
        //str += "  ,case when isnull(sum(S.PlanPcs),0) = 0 then 0 else (sum(S.DayCost) + sum(S.OtherCost) ) / sum(S.PlanPcs) end  Target_PER_PCS_Cost ";
        //str += "  ,(sum(S.DayCost) + sum(S.OtherCost) ) / sum(S.ProdQty) Actual_PER_PCS_Cost ";
        //str += " from  (Select CompCode from [LineNO] where Process ='Sewing' and compcode <> 'GG198' and LineClose = 0 Group by CompCode) Pre ";
        //str += "    Left join Vw_IE_Cst_Summary_Cost S  on Pre.CompCode = S.Premises   and Department  ='SEWING'    ";
        //if (PlanDate != "")
        //    str += " and S.PlanDate = '" + PlanDate + "'  ";
        //else
        //    str += " and S.PlanDate = (Select Convert(varchar, Max(DDate),106) from DaysList where Holiday = 0 and  DateAdd(dd,2,DDate)  < Convert(date,GetDate(),106))   ";
        //str += "    Left Join EXPORT_ORDER EO on S.Key_Number = EO.KEY_NUMBER		 ";
        //str += "    Left join PREMISES PR on PR.CompCode = Pre.CompCode		 "; 
        //str += " Group by case when Pre.CompCode ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when Pre.CompCode ='RC17/22' and S.Shift ='Knitted' then PR.N_CompCode + ' (2nd Floor)' else PR.N_CompCode end , S.PlanDate,PR.CompCode ";


        string str = "   Select case when S.Premises ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when  S.Premises  ='RC17/22' and S.Shift ='Knitted' then PR.N_CompCode  ";
        str += "     + ' (2nd Floor)' when  Pre.CompCode  ='RCMAN8' then PR.N_CompCode + ' (' + S.Shift + ')'  else PR.N_CompCode end Premises , S.PlanDate ";
        str += "     , FR.Main_Key_Number Key_Number,S.Line_no, S.Main_Revenue,S.Main_PlanPcs	  ";
        str += "     , Sum(DayCost + s.OtherCost) DayCost ";
        str += "     ,SUM(ProdQty) ProdQty,Eo.SMV,Max(WH_Hrs) WH_Hrs,MAX(OT_HRS) OT_HRS ";
        str += "     ,SUM(Emp_Count_OP_Per) Emp_Count_OP_Per,SUM(Emp_Count_OP_OT_Per) Emp_Count_OP_OT_Per,Max(Fixed_Count_op) Fixed_Count_op ";
        str += "     ,PR.CompCode ";
        str += "     into #TempCST ";
        str += " from   (Select CompCode from [LineNO] where Process ='Sewing' and compcode <> 'GG198' and LineClose = 0  and  isnull(Exclue_report,0) = 0 Group by CompCode) Pre       ";
        str += "      left join Vw_IE_Cst_Summary_Cost S   on Pre.CompCode = S.Premises   and Department  ='SEWING'   ";
        if (PlanDate != "")
            str += " and S.PlanDate = '" + PlanDate + "'  ";
        else
            str += " and S.PlanDate = (Select Convert(varchar, Max(DDate),106) from DaysList where Holiday = 0 and  DateAdd(dd,(case when  GETDATE() > Convert(varchar,GETDATE(),106) + ' 12:00' then 0 else 1 end),DDate)  < Convert(date,GetDate(),106))   ";
        str += "      Left Join EXPORT_ORDER EO on S.Key_Number = EO.KEY_NUMBER    ";
        str += "      Left join PREMISES PR on PR.CompCode = Pre.compcode ";
        str += "      left Join VW_FR_Style FR on FR.Key_number  = S.Key_Number ";
        str += " Group by  case when S.Premises ='RC17/22' and S.Shift ='Knits-389' then PR.N_CompCode + ' (1st Floor)' when S.Premises ='RC17/22' and S.Shift ='Knitted'  ";
        str += " 			        then PR.N_CompCode + ' (2nd Floor)' when  Pre.CompCode  ='RCMAN8' then PR.N_CompCode + ' (' + S.Shift + ')'  else PR.N_CompCode end , S.PlanDate,PR.CompCode,S.Shift ,S.premises, FR.Main_Key_Number ,S.Line_no, S.Main_Revenue,S.Main_PlanPcs ";
        str += " 			        ,Eo.SMV ";

        str += " Select   Premises,CONVERT(varchar, S.PlanDate,106) DateName ";
        str += " 	,round(sum(isnull(Main_Revenue,0))/1000,1) Revenue ";
        str += " 	,CompCode ";
        str += " 	, CONVERT(varchar, S.PlanDate,106)  PlanDate    		         ";
        str += " 	, round(sum(SMV * Main_PlanPcs) *100 / sum((S.Emp_Count_OP_Per * 8*60) + (S.Emp_Count_OP_OT_Per * S.OT_HRS * 60)),2) PlaningPer  ";
        str += " 	, Sum(Main_PlanPcs) PlanPcs ";
        str += " 	, Sum(ProdQty) ProdQty ";
        str += " 	,round(  sum(ProdQty * SMV * 100) /  ";
        str += "           		((sum( (WH_Hrs*  isnull((S.Emp_Count_OP_Per),0)) + (isnull(OT_HRS,0) * isnull(S.Emp_Count_OP_OT_Per,0) )) *60)+ ";
        str += "           		(MAX( Isnull(Fixed_Count_op,0)) * (MAX(ISNULL(WH_Hrs,0))+ MAX(ISNULL(OT_HRS,0))) * 60)) ";
        str += "           		,0) EFF ";
        str += " 	, Sum(DayCost) TotalDayCost ";
        str += " 		,count(distinct  Line_no ) Line_Cnt    ";
        str += " 	,(sum(S.DayCost) ) / count(distinct  Line_no ) Per_line_cost    ";
        str += " 	,case when isnull(sum(S.Main_PlanPcs),0) = 0 then 0 else (sum(S.DayCost)  ) / sum(S.Main_PlanPcs) end  Target_PER_PCS_Cost   ";
        str += " 	,(sum(S.DayCost) ) / sum(S.ProdQty) Actual_PER_PCS_Cost ";

        str += "      from  #TempCST  S ";
        str += "      Group by  Premises , S.PlanDate  ,CompCode ";
        str += " Order by 1 ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            //   if (dtrow["Revenue"].ToString() != "" && dtrow["Revenue"].ToString() != "0")
            //   {
            CKeyDet StKey = new CKeyDet();
            StKey.Name = dtrow["Premises"].ToString().Trim();
            StKey.Amount = Convert.ToSingle(dtrow["Revenue"].ToString() == "" ? "0" : dtrow["Revenue"].ToString());
            StKey.Amount2 = Convert.ToSingle(dtrow["PlaningPer"].ToString() == "" ? "0" : dtrow["PlaningPer"].ToString());
            StKey.Name1 = dtrow["DateName"].ToString().Replace(" ", "-");
            StKey.Name2 = dtrow["CompCode"].ToString();
            StKey.Name3 = dtrow["PlanDate"].ToString().Replace(" ", "-");
            StKey.Name4 = dtrow["PlanPcs"].ToString();
            StKey.Name5 = dtrow["ProdQty"].ToString();
            StKey.Name6 = dtrow["EFF"].ToString();
            StKey.Name7 = dtrow["TotalDayCost"].ToString();
            StKey.Name8 = dtrow["Line_Cnt"].ToString();
            StKey.Name9 = Convert.ToSingle(dtrow["Per_line_cost"].ToString() == "" ? "0" : dtrow["Per_line_cost"].ToString()).ToString("#######");
            StKey.Name10 = Convert.ToSingle(dtrow["Target_PER_PCS_Cost"].ToString() == "" ? "0" : dtrow["Target_PER_PCS_Cost"].ToString()).ToString("#######");
            StKey.Name11 = Convert.ToSingle(dtrow["Actual_PER_PCS_Cost"].ToString() == "" ? "0" : dtrow["Actual_PER_PCS_Cost"].ToString()).ToString("#######");
            details.Add(StKey);
            // }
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

        str = "Sp_SaleGraph '" + fromDate + "' ,'" + toDate + "' ,'" + ReportType + "','" + Compcode + "','"
         + Buyer + "','" + Merchandiser + "','" + ProdMerchant + "','" + Brand + "','" + Division + "','" + Season + "','" + DESCRIPTION + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            // StKey.Amount = Math.Round(Convert.ToSingle(dtrow["Sale"].ToString()),2);
            StKey.Amount2 = Math.Round(Convert.ToSingle(dtrow["Profit"].ToString()), 2);
            StKey.Amount3 = Math.Abs(Math.Round(Convert.ToSingle(dtrow["Loss"].ToString()), 2));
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
    }

    public static string SetColor(string Value)
    {
        float Curr = ConvertToFloat(Value);
        if (Curr < 0)
        {
            return "color: green;";
        }
        else
            return "color: red;";
    }

    #endregion

}