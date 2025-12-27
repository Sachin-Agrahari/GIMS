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

public partial class ExportOrder_Report_BuyerOrder_Report_OrderStatus : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

        string CompCode = Session["CookieConnection"].ToString();
        var ApiPort = "http://localhost:50229/api/";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        string LoginName = Session["LoginName"].ToString();
        int admin = 0;
        if (LoginName == "AJAYGUPTA" || LoginName == "DEVELOPER")
            admin = 1;
        var DataType = "0";
        if (Request.QueryString["DataType"] != null)
            DataType = Request.QueryString["DataType"].ToString();

        var Buyer = "0";
        if (Request.QueryString["Buyer"] != null)
            Buyer = Request.QueryString["Buyer"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "','" + ApiPort + "'," + DataType + "," + admin + "," + Buyer + ");", true);
    }
    #endregion

    #region Bind Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindWashProcess(string DataType)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select 0 id,'' WashName union All Select id,WashName from Wash_Process where " + DataType + " = 701 Order by 2  ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["id"].ToString();
                Common.DataValue = dtrow["WashName"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select 0 id,'' PREMISES,'' PREMISES1,'' CompCode union All select id,PREMISES PREMISES,RTRIM(LTRIM(PREMISES)) PREMISES1,CompCode from Premises where  Active=1  Or id = 59   Order by PREMISES ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["CompCode"].ToString(); //dtrow["PREMISES1"].ToString();
                Common.DataValue = dtrow["PREMISES"].ToString();
                Common.CompCode = dtrow["CompCode"].ToString();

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
            str = " Select ID,Division from Division   where Buyer in(select item from dbo.Split('" + Buyers + "',','))";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["ID"].ToString();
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
            str = "Select id DataId,season DataValue from season where season<>'' Order by Season";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["DataId"].ToString();
                Common.DataValue = dtrow["DataValue"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    public class CCommon
    {
        public string DataId { get; set; }
        public string CompCode { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle(string BuyerIds)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select S.StyleNo DataValue,S.id DataId ";
            str += " from EXPORT_ORDER EO  ";
            str += "     Left JOIN Export_Order_Detail EOD on EO.KEY_NUMBER = EOD.KEY_NUMBER ";
            str += "     Left Join STYLE S on S.id = EOD.STYLE ";
            str += " where EO.ShippedStatus  <> 1 and EO.Job_Buyer = 'B' and  S.StyleNo <> '' ";
            str += "     and EO.BUYER_NAME in (Select Item from dbo.split('" + BuyerIds + "',','))  ";
            str += " Group by S.StyleNo,S.id ";
            str += " Order by S.StyleNo ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["DataId"].ToString();
                Common.DataValue = dtrow["DataValue"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKey(string StyleIds)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select EO.KEY_NUMBER DataValue,EO.KEY_NUMBER DataId ";
            str += " from EXPORT_ORDER EO  ";
            str += "     Left JOIN Export_Order_Detail EOD on EO.KEY_NUMBER = EOD.KEY_NUMBER ";
            str += " where EO.ShippedStatus  <> 1 and EO.Job_Buyer = 'B'   ";
            str += "     and EOD.Style in (Select Item from dbo.split('" + StyleIds + "',','))  ";
            str += " Group by EO.KEY_NUMBER ";
            str += " Order by EO.KEY_NUMBER ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["DataId"].ToString();
                Common.DataValue = dtrow["DataValue"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }


    #endregion
    #region Worst Code Here
    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Status, string DataType)
    {
        string modal = "";
        System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        var result = js.Deserialize<List<DashBoard>>(modal);

        //string ReportType = result[0].ReportType;
        //string ReportGroup = result[0].ReportGroup;
        //string CompCode = result[0].Premises;
        //string BuyerIds = result[0].BuyerIds;
        //string Buyers = result[0].Buyers;
        //string FromDate = result[0].Fromdate;
        //string ToDate = result[0].ToDate;
        ////string Status = result[0].Status;
        //string Segment = result[0].SegmentText;
        //string Brand = result[0].Brand;
        //string Division = result[0].Division;
        //string SampleMerchant = result[0].SMerchandiser;
        //string ProdMerchant = result[0].ProdMerchandiser;
        //string GroupDate = result[0].GroupDate;
        //string DataGroupBy = result[0].DataGroupBy;
        //string WithData = (result[0].WithData == "" ? "0" : result[0].WithData);
        //string ChkQC_Qty = result[0].ChkQC_Qty;
        //string DelDateType = result[0].DelDateType;
        //string Season = result[0].Season;
        //string SampleMerchantName = result[0].SampleMerchantName;
        //string ProdMerchandiserName = result[0].ProdMerchandiserName;
        //string Key_Numbers = result[0].Key_Numbers;
        //string StyleIds = result[0].StyleIds;
        //string txtKeyNo = result[0].txtKeyNo;


        //if (CompCode == "-Select-" || CompCode == "0")
        //    CompCode = "";

        // int project = result[0].project;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();

        string TScript = string.Empty;

        string strQry = "";
        //  SampleMerchantName = "";
        //Sp_FabAccReport
        //strQry = "Sp_PendingDashboard_Detail " + DataType + ",'" + FromDate + "','" + ToDate + "'," + Status + ",'" + Segment + "','" + CompCode + "','" + Buyers + "','" + Brand + "','"
        //    + Division + "','" + SampleMerchantName + "','" + ProdMerchandiserName + "','" + DelDateType + "','" + Season + "','" + Key_Numbers + "','"
        //    + StyleIds + "','" + txtKeyNo + "','" + HttpContext.Current.Session["LoginName"] + "',1,'" + HttpContext.Current.Session["CookieConnection"] + "'";
        string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
        strQry = "  Sp_PendingDashboard_Detail " + DataType + ",'01-Apr-2020','31-Mar-2021'," + Status + ",'Accessories,Home Furnishing,Knitted,Woven,','','','0','0','','0','2','0','','','','DEVELOPER',1,'" + CompCode + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry).Tables[0];

        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> Buyer </th>");
        strReport.Append("<th> StyleNo </th>");
        strReport.Append("<th> KeyNo </th>");
        strReport.Append("<th style='text-align:right;' > QTY </th>");
        strReport.Append("<th> Description </th>");
        //  strReport.Append("<th> Season </th>");
        strReport.Append("<th> Segment </th>");
        //strReport.Append("<th> FOB </th>");
        //strReport.Append("<th> Currency</th>");
        //  strReport.Append("<th> Mode</th>");
        // strReport.Append("<th> Country </th>");
        strReport.Append("<th> Prod. Premises </th>");
        //  strReport.Append("<th> Status </th>");
        strReport.Append("<th> PCD </th>");
        strReport.Append("<th> Ex-Fact </th>");

        strReport.Append("<th> WashProcess </th>");
        strReport.Append("<th> Wash Premises </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["ptymt"] + " </td>");
            strReport.Append("<td> " + row["Styleno"] + " </td>");
            strReport.Append("<td> " + row["Key_number"] + " </td>");
            strReport.Append("<td style='text-align:right;' > " + row["QTY"] + " </td>");
            strReport.Append("<td>  " + row["Description"] + " </td>");

            //strReport.Append("<td>  " + row["Season"] + " </td>");
            strReport.Append("<td>  " + row["Segments"] + " </td>");
            // strReport.Append("<td>  " + row["First_mode"] + " </td>");
            // strReport.Append("<td>  " + row["Country"] + " </td>");
            strReport.Append("<td>  " + row["PREMISES"] + " </td>");
            //strReport.Append("<td>  " + row["Status"] + " </td>");
            strReport.Append("<td>  " + row["PCD"] + " </td>");
            strReport.Append("<td>  " + row["FIRST_DELIVERY_DATE"] + " </td>");

            strReport.Append("<td>  " + row["WashName"] + " </td>");
            strReport.Append("<td>  " + row["WashPremises"] + " </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }
    #endregion

    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindmainGrid(string modal, string DataType)
    {
        System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        var result = js.Deserialize<List<DashBoard>>(modal);

        string ReportType = result[0].ReportType;
        string ReportGroup = result[0].ReportGroup;
        string CompCode = result[0].Premises;
        string BuyerIds = result[0].BuyerIds;
        string Buyers = result[0].Buyers;
        string FromDate = result[0].Fromdate;
        string ToDate = result[0].ToDate;
        string Status = result[0].Status;
        string Segment = result[0].SegmentText;
        string Brand = result[0].Brand;
        string Division = result[0].Division;
        string SampleMerchant = result[0].SMerchandiser;
        string ProdMerchant = result[0].ProdMerchandiser;
        string GroupDate = result[0].GroupDate;
        string DataGroupBy = result[0].DataGroupBy;
        string WithData = (result[0].WithData == "" ? "0" : result[0].WithData);
        string ChkQC_Qty = result[0].ChkQC_Qty;
        string DelDateType = result[0].DelDateType;
        string Season = result[0].Season;
        string SampleMerchantName = result[0].SampleMerchantName;
        string ProdMerchandiserName = result[0].ProdMerchandiserName;
        string Key_Numbers = result[0].Key_Numbers;
        string StyleIds = result[0].StyleIds;
        string txtKeyNo = result[0].txtKeyNo;
        string History = result[0].History;


        if (CompCode == "-Select-" || CompCode == "0")
            CompCode = "";

        int project = result[0].project;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();

        string TScript = string.Empty;

        string strQry = "";
        SampleMerchantName = "";
        //Sp_FabAccReport
        strQry = "Sp_PendingDashboard_Detail " + DataType + ",'" + FromDate + "','" + ToDate + "'," + Status + ",'" + Segment + "','" + CompCode + "','" + BuyerIds + "','" + Brand + "','"
            + Division + "','" + SampleMerchantName + "','" + ProdMerchandiserName + "','" + DelDateType + "','" + Season + "','" + Key_Numbers + "','"
            + StyleIds + "','" + txtKeyNo + "','" + HttpContext.Current.Session["LoginName"] + "',1,'" + HttpContext.Current.Session["CookieConnection"] + "','" + History + "'";
       // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry).Tables[0];


        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        //DataSet ds = new DataSet();
        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        //connection.Open();
        SqlCommand command = new SqlCommand(strQry, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);
        //command.ExecuteNonQuery();            
        //  connection.Close();                  
        da.Fill(dt);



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
        if (DataType == "701")
        {
            CommanClass o = new CommanClass();
            o.CheckStatusT();
        }
        return rows;
    }
    #endregion

    [WebMethod]
    public static string SaveRecord(GridJdata[] GridJdata, string DataType)
    {
        var Username = HttpContext.Current.Session["LoginName"].ToString();
        try
        {
            foreach (GridJdata row in GridJdata.ToList())
            {
                var status1_Back = "";
                if (row.StatusNew == "Cancelled")
                    status1_Back = "Cancelled1";
                if (row.StatusNew == "Hold")
                    status1_Back = "Hold";

                string Qry = "";


                Qry = "Sp_CreateExportOrder_OldLog '" + row.Key_number + "','OrderBreakup','" + Username + "'";
                //  SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                //if (row.StatusNew != "")
                //{
                //    Qry = "  Update Style_Size_Delivery Set Status = '" + row.StatusNew + "',Status1 = '" + row.StatusNew + "',status1_Back = '" + status1_Back + "',";
                //    Qry += " Remarks1 = '" + row.Remarks + "' Where Edp_number In (Select item from dbo.split('" + row.EDP_NO + "',','))";
                //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                //}

                //if (row.NewProdPremises != "")
                //{
                //    Qry = " Update Style_Size_Delivery Set Premises = '" + row.NewProdPremises + "' Where Edp_number In (Select item from dbo.split('" + row.EDP_NO + "',','))";
                //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                //}


                if (DataType == "735")
                {
                    if (row.ExFactory != "")
                    {
                        Qry = " Update Style_Size_Delivery Set First_Delivery_Date = '" + row.ExFactory + "' Where Edp_number In (Select item from dbo.split('" + row.EDP_NO + "',','))";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                        Qry = " Update Style_Size_Delivery Set SECOND_DELIVERY_DATE = First_Delivery_Date + 7,BUYER_DELIVERY_DATE = First_Delivery_Date + 7   Where Edp_number In (Select item from dbo.split('" + row.EDP_NO + "',','))";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                    }

                    if (row.ExCountry != "")
                    {
                        Qry = " Update Style_Size_Delivery Set SECOND_DELIVERY_DATE = '" + row.ExCountry + "',BUYER_DELIVERY_DATE = '" + row.ExCountry + "' Where Edp_number In (Select item from dbo.split('" + row.EDP_NO + "',','))";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                    }
                }



                if (DataType == "701")
                {
                    if (row.WashProcess != "" && row.WashProcess != "0")
                    {
                        Qry = " Update EXPORT_ORDER Set Wash_Process = " + row.WashProcess + " where Key_Number = '" + row.Key_number + "'";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                    }
                }

                if (DataType == "702")
                {
                    if (row.Approxstitches != "" && row.Approxstitches != "0")
                    {
                        Qry = " Update EXPORT_ORDER Set Approxstitches = " + row.Approxstitches + " where Key_Number = '" + row.Key_number + "'";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                    }
                }


                if (DataType == "703")
                {

                    Qry = " update SSD Set SSD.Approx=" + row.RateType + "  from Style_Size_Delivery SSD  ";
                    Qry += "    left join Export_Order_Detail EOD on SSD.EDP_NUMBER = EOD.EDP_NUMBER ";
                    Qry += " where EOD.KEY_NUMBER ='" + row.Key_number + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);


                    Qry = " update SSD Set  SSD.ord_rate=" + row.ApproxRate + ",SSD.RateConfirm_date=" + (row.ApproxRateDate == "" ? "NULL" : "'" + row.ApproxRateDate + "'") + "  from Style_Size_Delivery SSD  ";
                    Qry += "    left join Export_Order_Detail EOD on SSD.EDP_NUMBER = EOD.EDP_NUMBER ";
                    Qry += " where STATUS IN ('Un Shipped', 'Partial') and EOD.STYLE =" + row.StyleID + " and EOD.KEY_NUMBER ='" + row.Key_number + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                    Qry = " Update EXPORT_ORDER Set Avg_Rate = " + row.ApproxRate + ", Approx =" + row.RateType + "    where Key_Number = '" + row.Key_number + "' ";//and  Style = '" + row.StyleID + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                    Qry = " update Eo Set Eo.RateConfirm_date = min(SSD.RateConfirm_date) from EXPORT_ORDER Eo ";
                    Qry += "  left join STYLE_SIZE_DELIVERY SSD on SSD.KEY_NUMBER = Eo.KEY_NUMBER ";
                    Qry += "  where    EO.KEY_NUMBER ='" + row.Key_number + "' and SSD.RateConfirm_date is not null ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                }

                if (DataType == "727")
                {
                    if (row.WashPremises != "")
                    {
                        Qry = " Update Style_Size_Delivery Set WashPremises = '" + row.WashPremises + "',WashStartDate = '" + row.WashStartDate + "',WashEndDate = '" + row.WashEndDate + "' Where Edp_number In (Select item from dbo.split('" + row.EDP_NO + "',','))";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                    }

                }

                if (DataType == "756")
                { 
                        Qry = " Update TALinePlanMaster Set Download_DTTM =GetDate(),Download_UserName = '" + Username + "'  Where TASrno = '" + row.TASrno + "' ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);     
                }

                if (DataType == "770")
                { 
                        Qry = " update Export_Bom_Accessory Set Lock_Reviese_Rate=2 where id =  '" + row.TASrno + "' ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);     
                }

                //if (row.NewMode != "")
                //{
                //    Qry = " Update Style_Size_Delivery Set First_MODE = '" + row.NewMode + "' Where Edp_number In (Select item from dbo.split('" + row.EDP_NO + "',','))";
                //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                //}

                //if (row.NewQty != "" && row.NewQty != "0")
                //{
                //    int OldQty = 0, NewQty = 0, BalQty = 0, CanQty = 0;
                //    string LastEDP_No = "";
                //    string NewEDP_NO = "";
                //    OldQty = Int32.Parse(row.Qty);
                //    NewQty = Int32.Parse(row.NewQty);
                //    BalQty = NewQty;

                //    CanQty = OldQty - NewQty;

                //    if (CanQty > 0)
                //    {
                //        Qry = "Select Item  from dbo.split('" + row.EDP_NO + "',',') ";
                //        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry).Tables[0];
                //        foreach (DataRow EDPRow in dt.Rows)
                //        {
                //            Qry = "Select case when Status ='Partial' then First_Quantity - isnull(Shipped_Quantity,0) else First_Quantity end First_Quantity  From Style_Size_Delivery Where Edp_number = '" + EDPRow["Item"] + "'";
                //            DataTable SSD_dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry).Tables[0];
                //            foreach (DataRow SSD_Row in SSD_dt.Rows)
                //            {
                //                if (BalQty == 0)
                //                {
                //                    Qry = " Update Style_Size_Delivery Set Status ='Cancelled',Status1 ='Cancelled',Status1_Back ='Cancelled1' Where Edp_number = '" + EDPRow["Item"] + "'";
                //                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                //                }
                //                else
                //                {
                //                    if (BalQty >= Int32.Parse(SSD_Row["First_Quantity"].ToString()))
                //                    {
                //                        BalQty = BalQty - Int32.Parse(SSD_Row["First_Quantity"].ToString());
                //                    }
                //                    else
                //                    {
                //                        Qry = " Update Style_Size_Delivery Set First_Quantity = " + BalQty + " Where Edp_number = '" + EDPRow["Item"] + "'";
                //                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                //                        Qry = " Update Export_order_Detail Set Quantity = " + BalQty + " Where Edp_number = '" + EDPRow["Item"] + "'";
                //                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                //                        BalQty = 0;
                //                    }
                //                }



                //                LastEDP_No = EDPRow["Item"].ToString();
                //            }
                //        }

                //        NewEDP_NO = "";
                //        Qry = "Select '" + row.Key_number + "-'+REPLICATE('0',2-Len( Max(cast(REPLACE(EDP_NUMBER,'" + row.Key_number
                //            + "-',0) as int)))) + cast(Max(cast(REPLACE(EDP_NUMBER,'" + row.Key_number + "-',0) as int))+1 as varchar) NewEDPNo  ";
                //        Qry += "       from Export_Order_Detail where KEY_NUMBER = '" + row.Key_number + "'";
                //        NewEDP_NO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry).ToString();


                //        if (NewEDP_NO != "")
                //        {
                //            Qry = " insert into STYLE_SIZE_DELIVERY(KEY_NUMBER,EDP_NUMBER,SIZE_TYPE,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,FIRST_DELIVERY_DATE,FIRST_MODE,  ";
                //            Qry += " FIRST_QUANTITY,SECOND_DELIVERY_DATE,SECOND_MODE,SECOND_QUANTITY,PREMISES,STATUS,PARTIAL_QTY,  ";
                //            Qry += " Refrence_No,Shipped_Status,Shipped_Quantity,Shipped_Date,S11,S12,S13,S14,S15,shipped_mode,  ";
                //            Qry += " previous_mode,pcd,del_term,ord_rate,transfer_Dt,BUYER_DELIVERY_DATE,Approx,CompCode,Curr_Rate,  ";
                //            Qry += " Ship_Rate,Vessel_Date,Cutof_Date,QC_Status,QC_Quantity,New_Ex_Factory,UnitId,KEY_NUMBER100,  ";
                //            Qry += " EDP_NUMBER100,DC_Date,PD_Date,CD_SHEET,ACTUALDATE,ML_PlannedStitchingDt,EffPer_ML,ProdEndDt,  ";
                //            Qry += " SHIP_Destination,SHIP_Booking_No,SHIP_Booking_Date,SHIP_Description,Ship_Colour,SHIP_Import,  ";
                //            Qry += " Ship_Remarks,Forward_Book_Date,Cancel_Dt,Cut_Qty,P_CompCode,Cancel_reason,Ship_CompCode,End_PCD,  ";
                //            Qry += " T_CompCode,STATUS1,Remarks1,Status1_back)  ";
                //            Qry += " Select KEY_NUMBER,'" + NewEDP_NO + "',SIZE_TYPE,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,FIRST_DELIVERY_DATE,FIRST_MODE,  ";
                //            Qry += " " + CanQty + ",SECOND_DELIVERY_DATE,SECOND_MODE,SECOND_QUANTITY,PREMISES,'Cancelled',PARTIAL_QTY,  ";
                //            Qry += " Refrence_No,Shipped_Status,Shipped_Quantity,Shipped_Date,S11,S12,S13,S14,S15,shipped_mode,  ";
                //            Qry += " previous_mode,pcd,del_term,ord_rate,transfer_Dt,BUYER_DELIVERY_DATE,Approx,CompCode,Curr_Rate,  ";
                //            Qry += " Ship_Rate,Vessel_Date,Cutof_Date,QC_Status,QC_Quantity,New_Ex_Factory,UnitId,KEY_NUMBER100,  ";
                //            Qry += " EDP_NUMBER100,DC_Date,PD_Date,CD_SHEET,ACTUALDATE,ML_PlannedStitchingDt,EffPer_ML,ProdEndDt,  ";
                //            Qry += " SHIP_Destination,SHIP_Booking_No,SHIP_Booking_Date,SHIP_Description,Ship_Colour,SHIP_Import,  ";
                //            Qry += " Ship_Remarks,Forward_Book_Date,Cancel_Dt,Cut_Qty,P_CompCode,Cancel_reason,Ship_CompCode,End_PCD,  ";
                //            Qry += " T_CompCode , 'Cancelled', 'Cancelled', 'Cancelled1'  ";
                //            Qry += " From STYLE_SIZE_DELIVERY  ";
                //            Qry += " where EDP_NUMBER = '" + LastEDP_No + "' ";
                //            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                //            Qry = " insert into Export_Order_Detail(KEY_NUMBER,EDP_NUMBER,STYLE,PONUMBER,COUNTRY,EXTRA_PER,Fabric,[PRINT],COLOUR,QUALTITY,QUANTITY ";
                //            Qry += " ,[TYPE],GROUP_NM,[DESCRIPTION],[GROUP],ENT_DATE,width,QUOTA,Item_Number,long_fabric,long_description ";
                //            Qry += " ,KEY_NUMBER1,EDP_NUMBER1,KEY_NUMBER2,EDP_NUMBER2,group_nm1,orderBreak,CompCode,UnitId,Store,Final_Quantity ";
                //            Qry += " ,MPremises,MKey_Number,MEdp_Number,Remarks,Canceldate,[Count],GSM,Tube,Order_Dt,ORDER_DATE,KEY_NUMBER100,EDP_NUMBER100 ";
                //            Qry += " ,Colour_Type,SMV,Show,P_CompCode,PO_TYPE,PO_Date,Style_Type,T_CompCode,Fabric_Cost,Accessory_Cost,Other_Cost ";
                //            Qry += " ,Production_Cost,JW_Ref_No,Ex_Factory_Bulk,PCD_Bulk,TNAOrder_Date,TNA_Rpt_flag,TNA_Rpt_Flag_date,ShippedStatus_EOD ";
                //            Qry += " ,Mer_TargetCost,LearningCurve,Fin_SMV ) ";
                //            Qry += " Select KEY_NUMBER,'" + NewEDP_NO + "',STYLE,PONUMBER,COUNTRY,EXTRA_PER,Fabric,[PRINT],COLOUR,QUALTITY," + CanQty + "";
                //            Qry += " ,[TYPE],'" + NewEDP_NO + "',[DESCRIPTION],[GROUP],ENT_DATE,width,QUOTA,Item_Number,long_fabric,long_description ";
                //            Qry += " ,KEY_NUMBER1,EDP_NUMBER1,KEY_NUMBER2,EDP_NUMBER2,group_nm1,orderBreak,CompCode,UnitId,Store," + CanQty + " ";
                //            Qry += " ,MPremises,MKey_Number,MEdp_Number,Remarks,Canceldate,[Count],GSM,Tube,Order_Dt,ORDER_DATE,KEY_NUMBER100,EDP_NUMBER100 ";
                //            Qry += " ,Colour_Type,SMV,Show,P_CompCode,PO_TYPE,PO_Date,Style_Type,T_CompCode,Fabric_Cost,Accessory_Cost,Other_Cost ";
                //            Qry += " ,Production_Cost,JW_Ref_No,Ex_Factory_Bulk,PCD_Bulk,TNAOrder_Date,TNA_Rpt_flag,TNA_Rpt_Flag_date,ShippedStatus_EOD ";
                //            Qry += " ,Mer_TargetCost,LearningCurve,Fin_SMV ";
                //            Qry += " From Export_Order_Detail ";
                //            Qry += " where EDP_NUMBER = '" + LastEDP_No + "' ";
                //            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                //            Qry = " SP_AutoEDPSizeBreakupWithRation '" + row.Key_number + "' ";
                //            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                //        }
                //    }
                //    else
                //    {

                //        if (CanQty < 0)
                //        {
                //            Qry = "Select '" + row.Key_number + "-'+REPLICATE('0',2-Len( Max(cast(REPLACE(EDP_NUMBER,'" + row.Key_number
                //                + "-',0) as int)))) + cast(Max(cast(REPLACE(EDP_NUMBER,'" + row.Key_number + "-',0) as int))+1 as varchar) NewEDPNo  ";
                //            Qry += "       from Export_Order_Detail where KEY_NUMBER = '" + row.Key_number + "'";
                //            NewEDP_NO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry).ToString();


                //            if (NewEDP_NO != "")
                //            {
                //                Qry = " insert into STYLE_SIZE_DELIVERY(KEY_NUMBER,EDP_NUMBER,SIZE_TYPE,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,FIRST_DELIVERY_DATE,FIRST_MODE,  ";
                //                Qry += " FIRST_QUANTITY,SECOND_DELIVERY_DATE,SECOND_MODE,SECOND_QUANTITY,PREMISES,STATUS,PARTIAL_QTY,  ";
                //                Qry += " Refrence_No,Shipped_Status,Shipped_Quantity,Shipped_Date,S11,S12,S13,S14,S15,shipped_mode,  ";
                //                Qry += " previous_mode,pcd,del_term,ord_rate,transfer_Dt,BUYER_DELIVERY_DATE,Approx,CompCode,Curr_Rate,  ";
                //                Qry += " Ship_Rate,Vessel_Date,Cutof_Date,QC_Status,QC_Quantity,New_Ex_Factory,UnitId,KEY_NUMBER100,  ";
                //                Qry += " EDP_NUMBER100,DC_Date,PD_Date,CD_SHEET,ACTUALDATE,ML_PlannedStitchingDt,EffPer_ML,ProdEndDt,  ";
                //                Qry += " SHIP_Destination,SHIP_Booking_No,SHIP_Booking_Date,SHIP_Description,Ship_Colour,SHIP_Import,  ";
                //                Qry += " Ship_Remarks,Forward_Book_Date,Cancel_Dt,Cut_Qty,P_CompCode,Cancel_reason,Ship_CompCode,End_PCD,  ";
                //                Qry += " T_CompCode,STATUS1,Remarks1,Status1_back)  ";
                //                Qry += " Select KEY_NUMBER,'" + NewEDP_NO + "',SIZE_TYPE,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,FIRST_DELIVERY_DATE,FIRST_MODE,  ";
                //                Qry += " " + Math.Abs(CanQty) + ",SECOND_DELIVERY_DATE,SECOND_MODE,SECOND_QUANTITY,PREMISES,'Un Shipped',PARTIAL_QTY,  ";
                //                Qry += " Refrence_No,Shipped_Status,Shipped_Quantity,Shipped_Date,S11,S12,S13,S14,S15,shipped_mode,  ";
                //                Qry += " previous_mode,pcd,del_term,ord_rate,transfer_Dt,BUYER_DELIVERY_DATE,Approx,CompCode,Curr_Rate,  ";
                //                Qry += " Ship_Rate,Vessel_Date,Cutof_Date,QC_Status,QC_Quantity,New_Ex_Factory,UnitId,KEY_NUMBER100,  ";
                //                Qry += " EDP_NUMBER100,DC_Date,PD_Date,CD_SHEET,ACTUALDATE,ML_PlannedStitchingDt,EffPer_ML,ProdEndDt,  ";
                //                Qry += " SHIP_Destination,SHIP_Booking_No,SHIP_Booking_Date,SHIP_Description,Ship_Colour,SHIP_Import,  ";
                //                Qry += " Ship_Remarks,Forward_Book_Date,Cancel_Dt,Cut_Qty,P_CompCode,Cancel_reason,Ship_CompCode,End_PCD,  ";
                //                Qry += " T_CompCode , 'Un Shipped', '', ''  ";
                //                Qry += " From STYLE_SIZE_DELIVERY  ";
                //                Qry += " where EDP_NUMBER  in (Select top 1 Item  from dbo.split('" + row.EDP_NO + "',',')) ";
                //                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                //                Qry = " insert into Export_Order_Detail(KEY_NUMBER,EDP_NUMBER,STYLE,PONUMBER,COUNTRY,EXTRA_PER,Fabric,[PRINT],COLOUR,QUALTITY,QUANTITY ";
                //                Qry += " ,[TYPE],GROUP_NM,[DESCRIPTION],[GROUP],ENT_DATE,width,QUOTA,Item_Number,long_fabric,long_description ";
                //                Qry += " ,KEY_NUMBER1,EDP_NUMBER1,KEY_NUMBER2,EDP_NUMBER2,group_nm1,orderBreak,CompCode,UnitId,Store,Final_Quantity ";
                //                Qry += " ,MPremises,MKey_Number,MEdp_Number,Remarks,Canceldate,[Count],GSM,Tube,Order_Dt,ORDER_DATE,KEY_NUMBER100,EDP_NUMBER100 ";
                //                Qry += " ,Colour_Type,SMV,Show,P_CompCode,PO_TYPE,PO_Date,Style_Type,T_CompCode,Fabric_Cost,Accessory_Cost,Other_Cost ";
                //                Qry += " ,Production_Cost,JW_Ref_No,Ex_Factory_Bulk,PCD_Bulk,TNAOrder_Date,TNA_Rpt_flag,TNA_Rpt_Flag_date,ShippedStatus_EOD ";
                //                Qry += " ,Mer_TargetCost,LearningCurve,Fin_SMV ) ";
                //                Qry += " Select KEY_NUMBER,'" + NewEDP_NO + "',STYLE,PONUMBER,COUNTRY,EXTRA_PER,Fabric,[PRINT],COLOUR,QUALTITY," + Math.Abs(CanQty) + "";
                //                Qry += " ,[TYPE],'" + NewEDP_NO + "',[DESCRIPTION],[GROUP],ENT_DATE,width,QUOTA,Item_Number,long_fabric,long_description ";
                //                Qry += " ,KEY_NUMBER1,EDP_NUMBER1,KEY_NUMBER2,EDP_NUMBER2,group_nm1,orderBreak,CompCode,UnitId,Store," + Math.Abs(CanQty) + " ";
                //                Qry += " ,MPremises,MKey_Number,MEdp_Number,Remarks,Canceldate,[Count],GSM,Tube,Order_Dt,ORDER_DATE,KEY_NUMBER100,EDP_NUMBER100 ";
                //                Qry += " ,Colour_Type,SMV,Show,P_CompCode,PO_TYPE,PO_Date,Style_Type,T_CompCode,Fabric_Cost,Accessory_Cost,Other_Cost ";
                //                Qry += " ,Production_Cost,JW_Ref_No,Ex_Factory_Bulk,PCD_Bulk,TNAOrder_Date,TNA_Rpt_flag,TNA_Rpt_Flag_date,ShippedStatus_EOD ";
                //                Qry += " ,Mer_TargetCost,LearningCurve,Fin_SMV ";
                //                Qry += " From Export_Order_Detail ";
                //                Qry += " where EDP_NUMBER  in (Select top 1 Item  from dbo.split('" + row.EDP_NO + "',',')) ";
                //                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);

                //                Qry = " SP_AutoEDPSizeBreakupWithRation '" + row.Key_number + "' ";
                //                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                //            }
                //        }
                //    }

                //}

            }

        }
        catch
        {
        }
        return "";
    }

    public class GridJdata
    {
        public string Styleno { get; set; }
        public string Key_number { get; set; }
        public string PoNumber { get; set; }
        public string Qty { get; set; }
        public string StatusNew { get; set; }
        public string ExFactory { get; set; }
        public string ExCountry { get; set; }
        public string NewQty { get; set; }
        public string NewMode { get; set; }
        public string NewProdPremises { get; set; }
        public string Remarks { get; set; }
        public string EDP_NO { get; set; }
        public string WashProcess { get; set; }
        public string Approxstitches { get; set; }
        public string StyleID { get; set; }
        public string RateType { get; set; }
        public string ApproxRate { get; set; }
        public string ApproxRateDate { get; set; }

        public string WashPremises { get; set; }
        public string WashStartDate { get; set; }
        public string WashEndDate { get; set; }
        public string TASrno { get; set; }

    }

    public class DashBoard
    {

        public string FDate { get; set; }
        public string TDate { get; set; }

        public string FDate1 { get; set; }
        public string TDate1 { get; set; }
        public string FDate2 { get; set; }
        public string TDate2 { get; set; }

        public string Neg { get; set; }
        public int project { get; set; }
        public string Bar1 { get; set; }
        public string Bar2 { get; set; }
        public string CompCode { get; set; }
        public string Buyer { get; set; }
        public string PDMerch { get; set; }
        public string ProdMerch { get; set; }
        public string RepGroup { get; set; }
        public string ExcelType { get; set; }
        public string Segment { get; set; }
        public string State { get; set; }
        public string LoginName { get; set; }
        public string BuyerID { get; set; }
        //Buyer Order

        public string ReportType { get; set; }
        public string ReportGroup { get; set; }
        public string Premises { get; set; }
        public string BuyerIds { get; set; }
        public string Buyers { get; set; }
        public string Fromdate { get; set; }
        public string ToDate { get; set; }
        public string Status { get; set; }
        public string Brand { get; set; }
        public string Division { get; set; }
        public string SMerchandiser { get; set; }
        public string ProdMerchandiser { get; set; }
        public string GroupDate { get; set; }
        public string SegmentText { get; set; }
        public string DataGroupBy { get; set; }
        public string WithData { get; set; }
        public string ChkQC_Qty { get; set; }
        public string DelDateType { get; set; }
        public string Season { get; set; }
        public string SampleMerchantName { get; set; }
        public string ProdMerchandiserName { get; set; }
        public string Key_Numbers { get; set; }
        public string StyleIds { get; set; }
        public string txtKeyNo { get; set; }
        public string History { get; set; }
    }
}