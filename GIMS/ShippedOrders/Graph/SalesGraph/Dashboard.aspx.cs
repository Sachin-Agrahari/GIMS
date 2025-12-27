using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Graph_SalesGraph_Default2 : System.Web.UI.Page
{
   
  
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LoginName"] == null)
        {
            Session["RedirectURL"] = Request.Url.ToString();
            Response.Redirect("/LoginNew.aspx");
        }
        string LoginName = Session["LoginName"].ToString();
        //  ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod();", true);          
        string Domain = Request.Url.Authority;
        lblPage.Text = screenscrape("http://" + Domain + "/ShippedOrders/Graph/SalesGraph/_GraphPage.html");

        string ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        //  ApiPort = "http://localhost:50229/api/Dashboard/";

        string FromDate = DateTime.Now.AddDays(-15).ToString("dd-MMM-yyyy");
        string ToDate = DateTime.Now.ToString("dd-MMM-yyyy");

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "ShowGraph(\"" + ApiPort + "\",0,\"" + FromDate + "\",\"" + ToDate + "\",\"" + LoginName + "\");", true);
    }

    private string screenscrape(string url)
    {
        WebRequest objRequest = System.Net.HttpWebRequest.Create(url);
        StreamReader sr = new StreamReader(objRequest.GetResponse().GetResponseStream());
        string result = sr.ReadToEnd();
        sr.Close();
        return result;
    }

//    static void Calculate(float MaxValue, string CurrValue, out float DivHeight, out float DivMargin, int Height, int margin)
//    {
//        float DivPer = float.Parse(CurrValue.ToString()) * 100 / MaxValue;
//        DivHeight = Math.Abs((Height * Convert.ToInt16(DivPer)) / 100);
//        DivMargin = Math.Abs(margin - DivHeight);
//        //return CurrValue;
//    }

//    [WebMethod]   
//    public static TBL[] BindSalesGraph(string FDate, string TDate, string Neg, int project, string Bar1, string Bar2, string CompCode
//            , string Buyer, string PDMerch, string ProdMerch, string RepGroup, string ExcelType, string Segment)
//    {

//        DataSet ds = new DataSet();
//        DataTable dt = new DataTable();
//        List<CData> details = new List<CData>();
//        List<TBL> TBLdetail = new List<TBL>();
//        TBL StKey = new TBL();

//        string str = "[SP_GenrateGraph] '" + FDate + "','" + TDate + "'," + Neg + "," + project + ",'" + CompCode
//                    + "','" + Buyer + "','" + PDMerch + "','" + ProdMerch + "','" + RepGroup + "'," + ExcelType + ",'" + Segment + "'";

//        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
//        dt = ds.Tables[0];

//        if (CompCode != "" || RepGroup != "Premises")
//            StKey.table1 = BindSalesGraphDetail(dt, Bar1, Bar2, FDate, TDate,"","");
//        else
//        {
//            int CountColumn = Convert.ToInt32(dt.Compute("Count(CompCode)", ""));
//            int MaxHeigth = 200;
//            float MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar1 + ")", ""));
//            string CurrValue = "";
//            float DivPer = 29 * 100 / MaxValue;
//            float DivHeight = 200 * DivPer / 100;
//            float DivMargin = 300 - DivHeight;

//            StringBuilder str1 = new StringBuilder();
//            StringBuilder _trBottom = new StringBuilder();

//            _trBottom.Append("<tr>");

//            string header = "", URL = "";      

//            str1.Append("<table style='border:1px solid; height:" + MaxHeigth + "px' >");

//            //str1.Append(" <tr><td Colspan=" + CountColumn + " style='text-align:center'> <b>" + header + "</b> <td></tr> ");
//            str1.Append(" <tr> ");
//            for (int i = 0; i < dt.Rows.Count; i++)
//            {

//                str1.Append(" <td style='border-bottom:1px solid grey;width:100px'>");

//                CurrValue = dt.Rows[i][Bar1].ToString();
//                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 150,200);
//                var OnClickEvent = "onClick='FirstGraphClick(\"" + dt.Rows[i]["Compcode"].ToString() + "\",\"" + dt.Rows[i]["BuyerName"].ToString()
//                    + "\",\"" + dt.Rows[i]["PDMerchant"].ToString() + "\",\"" + dt.Rows[i]["ProdMerchant"].ToString() + "\",\"" 
//                    + Bar1.ToUpper() + "\",\"" + FDate + "\",\"" + TDate + "\",1)'";

//                str1.Append(" <div id='lblBar_A" + i + "' " + OnClickEvent + "  class='DashDiv' style='background:#4573A7;Float:Left;margin-top:" + DivMargin
//                    + "px;width:10px;height:" + DivHeight + "px'>");

//                str1.Append(" <label class='TopHeader rotate'  " + OnClickEvent + " >" + CurrValue + "</label> ");

//                str1.Append(" </div>");

//                if (Bar2 != "")
//                {
//                    CurrValue = dt.Rows[i][Bar2].ToString();
//                    Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 150, 200);
//                    string Color = "";
//                    if (float.Parse(CurrValue) < 0)
//                        Color = "#AA4644";
//                    else
//                        Color = "Green";
//                    str1.Append(" <div id='lblBar_B1' onClick='SecondGraphClick()' class='DashDiv' style='background:" + Color + ";Float:Left;margin-top:" + DivMargin + "px;width:10px;height:" + DivHeight + "px'>");
//                    str1.Append(" <label class='TopHeader rotate' style='Color:" + Color + "'  onClick='SecondGraphClick() '>" + CurrValue + "</label>");
//                    str1.Append(" </div>");
//                }
//                str += " </td> ";
//                str1.Append(" </td>");

//                _trBottom.Append("<td style='height:30px'>");

//                string Q_str = dt.Rows[i][0].ToString();

//                if (dt.Rows[i]["KEy_Number"].ToString() != "")
//                {
////                    URL = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + dt.Rows[i]["KEy_Number"].ToString() + ",&KeyVisibility=1";
//                    URL = "/ExportOrder/Entry/Main/Default.aspx?key_Number=" + dt.Rows[i]["KEy_Number"].ToString() + "&FinId=1";
//                    Q_str = "<a href=\"#\" onClick=\"javascript:window.open('" + URL + "','mywind1ow','width=1024,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][0].ToString() + "</a>";
//                }
//                else
//                {
//                    Q_str = dt.Rows[i][0].ToString();                    
//                }
//                float Val_Per = 0;
//                if (Bar2 != "")
//                {
//                    float val1 = Convert.ToSingle(dt.Rows[i][Bar1].ToString());
//                    float val2 = Convert.ToSingle(dt.Rows[i][Bar2].ToString());
//                    Val_Per = val2 * 100 / val1;
//                    _trBottom.Append(" <label class='BottomHeader' " + OnClickEvent + " > <u> " + Q_str + " <br/>" + (CompCode == "" ? Math.Round(Val_Per, 1) + "%" : "") + " </u> </label>");
//                }
//                else
//                    _trBottom.Append(" <label class='BottomHeader' " + OnClickEvent + ">  <u> " + Q_str + " </u>  </label>");
//                _trBottom.Append(" </td>");


//            }
//            str1.Append("  </tr> ");
//            _trBottom.Append(" </tr>");

//            str1.Append(_trBottom.ToString());

//            str1.Append("  <tr> <td colspan=" + dt.Rows.Count + "> ");
//            str1.Append("  <div> ");
//            CurrValue = ds.Tables[1].Rows[0][Bar1].ToString();
//            MaxValue = float.Parse(ds.Tables[1].Rows[0][Bar1].ToString());
//            if (Bar2 != "")
//            {
                
//                if (float.Parse(ds.Tables[1].Rows[0][Bar2].ToString()) > float.Parse(CurrValue)) 
//                    MaxValue = float.Parse(ds.Tables[1].Rows[0][Bar2].ToString());
//            }

//            Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 250, 300);
//            str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
//            str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:#4573A7;Float:Left;width:" + DivHeight + "px;height:10px'>");
//            str1.Append(" </div>");
//            str1.Append("  </div>  ");//<br/>

           
//            if (Bar2 != "")
//            {        
//                str1.Append("  <div> ");
//                CurrValue = ds.Tables[1].Rows[0][Bar2].ToString();
//                string Color = "";
//                if (float.Parse(CurrValue) < 0)
//                    Color = "#AA4644";
//                else
//                    Color = "Green";
//                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 250, 300);
//                str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
//                str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:" + Color + ";Float:Left;width:" + DivHeight + "px;height:10px'>");
//                str1.Append(" </div>"); 
                
//            }
//            else
//            {
//                str1.Append("  <div style='height: 12px;'> ");
//                str1.Append("  </div> ");
//            }            

//            str1.Append(" </td> </tr> ");        
            
//            StKey.table1 = str1.ToString() +  " </table>";
           
//        }

//        string TScript = string.Empty;
//        TScript = ExcelScript(ds.Tables[3], FDate, TDate, project, CompCode.Trim(), Buyer.Trim(), PDMerch.Trim(), ProdMerch.Trim(), RepGroup.Trim(), Segment.Trim());
//        StKey.table2 = TScript;

//        TBLdetail.Add(StKey);
//        //return str1.ToString() + _trBottom.ToString() + " </table>";

//        return TBLdetail.ToArray(); ;
//    }


//    [WebMethod]  
//    public static string BindSalesGraphDetail(DataTable dt,string Bar1,string Bar2,string FDate1, string TDate1,string FDate2, string TDate2  )
//    {
//        int CountColumn = Convert.ToInt32(dt.Compute("Count(CompCode)", ""));
//        int MaxHeigth = 200;
//        float MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar1 + ")", ""));


//        MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar1 + ")", ""));
//        if (Bar2 != "")
//        {
//            if (Convert.ToSingle(dt.Compute("MAX(" + Bar2 + ")", "")) > MaxValue)
//                MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar2 + ")", ""));
//        }

//        if(FDate2 == "")
//        {
//            FDate2 = FDate1;
//            TDate2 = TDate1;
//        }
//        string CurrValue = "";
//        float DivPer = 29 * 100 / MaxValue;
//        float DivHeight = 200 * DivPer / 100;
//        float DivMargin = 300 - DivHeight;

//        StringBuilder str1 = new StringBuilder();
//        StringBuilder _trBottom = new StringBuilder();

//        _trBottom.Append("<tr>");

//        string header = "", URL = ""; 

//        str1.Append("<table style='border:1px solid; width:100%' >");        
        
//        for (int i = 0; i < dt.Rows.Count; i++)
//        {
//            str1.Append(" <tr> ");

//            string OnClick = "";
//            if (dt.Rows[i]["KEy_Number"].ToString() != "")
//            {
//                //URL = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + dt.Rows[i]["KEy_Number"].ToString() + ",&KeyVisibility=1";
//                URL = "/ExportOrder/Entry/Main/Default.aspx?key_Number=" + dt.Rows[i]["KEy_Number"].ToString() + "&FinId=1";
//                OnClick = "onClick=\"javascript:window.open('" + URL + "','mywind1ow','width=1024,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" ";
//            }
//            else
//            {
//                OnClick = " onClick='FirstGraphClick(\"" + dt.Rows[i]["Compcode"].ToString() + "\",\"" + dt.Rows[i]["BuyerName"].ToString()
//                + "\",\"" + dt.Rows[i]["PdMerchant"].ToString() + "\",\"" + dt.Rows[i]["ProdMerchant"].ToString() + "\",\"" + Bar1.ToUpper() 
//                + "\",\"" + FDate1 + "\",\"" + TDate1 + "\",1)' ";
//            }

//            string Q_str = dt.Rows[i][0].ToString();

//            str1.Append("<td style='width:200px' >");
//            str1.Append(" <label class='BottomHeader' " + OnClick + " > <u> " + Q_str + " </u> </label>");
//            str1.Append("</td>");

//            str1.Append(" <td style='border-bottom:1px solid grey;'>");
//            CurrValue = dt.Rows[i][Bar1].ToString();
//            Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin,500,450);
//            str1.Append(" <label class='TopHeaderDetail' " + OnClick + " ><u> " + CurrValue + " </u> </label> ");
//            str1.Append(" <div id='lblBar_C" + i + "'  class='DashDivDetail' " + OnClick + "  style='background:#FF9933;Float:Left;width:" + DivHeight + "px;height:10px'>");           
//            str1.Append(" </div>");
        
//            if (Bar2 != "")
//            {
//                OnClick = " onClick='FirstGraphClick(\"" + dt.Rows[i]["Compcode"].ToString() + "\",\"" + dt.Rows[i]["BuyerName"].ToString()
//                + "\",\"" + dt.Rows[i]["PdMerchant"].ToString() + "\",\"" + dt.Rows[i]["ProdMerchant"].ToString() + "\",\"" 
//                + Bar1.ToUpper() + "\",\"" + FDate2 + "\",\"" + TDate2 + "\",1)' ";

//                CurrValue = dt.Rows[i][Bar2].ToString();
//                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 500, 450);
//                string Color = "";
//                if (float.Parse(CurrValue) < 0)
//                    Color = "#AA4644";
//                else
//                    Color = "Green";
//                str1.Append(" <br/> <label  class='TopHeaderDetail' style='Color:" + Color + "'  " + OnClick + " > <u> " + CurrValue + " </u> </label>");
//                str1.Append("  <div id='lblBar_B1'  " + OnClick + " class='DashDivDetail' style='background:" + Color + ";Float:Left;width:" + DivHeight + "px;height:10px'>");                
//                str1.Append(" </div>");
                
//            }
            
//            str1.Append(" </td>");

//            str1.Append("  </tr> ");

//        }
//        str1.Append("</table>");
//        return str1.ToString() ;
//    }
    
//    public class TBL
//    {
//        public string table1 { get; set; }
//        public string table2 { get; set; }
//        public string table3 { get; set; }  
//    }

//    public static string ExcelScript(DataTable table, string FDate, string TDate, int project, string Premises , string Buyer, string PDMerchant, string ProdMerchant, string ReportType, string Segment)
//    {
//        StringBuilder str = new StringBuilder();
//        str.Append("<table border='1' bgColor='#ffffff' " +
//          "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
//          "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> ");

//        //str.Append("<tr>");
//        //str.Append("<td colspan=11 align='center' style='font-size:14.0pt;'>");
//        //str.Append("<strong>");
//        //str.Append("    " + FDate + " - " + TDate);
//        //str.Append("</strong>");
//        //str.Append("</td>");
//        //str.Append("</tr>");

        

//        str.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000' >");
//        for (int i = 0; i < table.Columns.Count; i++)
//        {
//            if(i < 2)
//                str.Append("<td Style='text-align:left;padding-left:5px;'>");
//            else
//                str.Append("<td Style='text-align:right;padding-right:5px;'>");
//            str.Append("<B>");
//            str.Append(table.Columns[i].ColumnName);
//            str.Append("</B>");
//            str.Append("</td>");
//        }
//        str.Append("</tr>");

//        string FirstCell = "", rowspan = "rowspan=2";
//        int GCount = 0;
//        foreach (DataRow row in table.Rows)
//        {
//            str.Append("<tr>");

//            if (FirstCell != row[0].ToString())
//            {
//                if (GCount < 2 && FirstCell != "")
//                {
//                    str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");       
//                    for (int i = 2; i < table.Columns.Count; i++)
//                    {
//                        str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");                        
//                    }
//                    str.Append("</tr>");
//                    str.Append("<tr>");
                   
//                }
//                FirstCell = row[0].ToString();

//                if (ReportType == "Premises")
//                    Premises = FirstCell;
//                else if (ReportType == "Buyer")
//                    Buyer = FirstCell;
//                else if (ReportType == "PD Merchant")
//                    PDMerchant = FirstCell;
//                else if (ReportType == "Prod Merchant")
//                    ProdMerchant = FirstCell;

               
//                rowspan = "rowspan=2";
//                GCount = 0;
//            }

//            GCount++;
//            for (int i = 0; i < table.Columns.Count; i++)
//            {

//                if (i == 0  )
//                {
//                    if (rowspan != "")
//                        str.Append("<td Style='text-align:left;padding-left:5px;' " + rowspan + ">");
//                }
//                else if (i == 1)
//                {
//                    str.Append("<td Style='text-align:left;padding-left:5px;' >");
//                }
//                else
//                    str.Append("<td Style='text-align:right;padding-right:5px;'>");

//                if (i != 0 || rowspan != "")
//                {

//                    if (i > 1 && i < table.Columns.Count)
//                    {
//                        string td_Data = "", FDat = "", TDat = "";
//                        if (i == 2 && table.Columns[i].ColumnName.Substring(0, 6) == "Before")
//                        {
//                            FDat = row[1].ToString().Split('*')[1] ;
//                            TDat = FDate;
//                        }
//                        else if (i == table.Columns.Count - 2)
//                        {
//                            FDat = "1-" + table.Columns[i].ColumnName.Trim();
//                            TDat = TDate;
//                        }
//                        else if (i == table.Columns.Count - 1)
//                        {
//                            FDat = row[1].ToString().Split('*')[1]; 
//                            TDat = TDate;
//                        }
//                        else
//                        {
//                            int monthindex = Convert.ToDateTime("15-" + table.Columns[i].ColumnName.Trim()).Month;
//                            int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(table.Columns[i].ColumnName.Trim().Substring(4)), monthindex);

//                            if (project == 1 && i == 2)
//                                FDat = FDate;
//                            else 
//                                FDat = "1-" + table.Columns[i].ColumnName.Trim();
//                            TDat = totalDays + "-" + table.Columns[i].ColumnName.Trim();
//                        }
                  
//                        Buyer = Buyer.Replace("&", "~");


//                        td_Data = " <a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
//                              + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&CompCode=" + Premises.Trim();
//                         if(Buyer != "")
//                              td_Data += "&Buyer=" + Buyer ;

//                         if(PDMerchant != "")
//                              td_Data += "&Merchant=" + PDMerchant;
                         
//                         if(ProdMerchant != "")
//                              td_Data += "&ProdMerchant=" + ProdMerchant;

//                         if (project != 0 && project != 2)      
//                                td_Data +="&ReportType=" + ReportType + "&Segment=" + Segment;

//                          td_Data += "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
//                              + row[i].ToString() + "</a> ";
                    
//                         //td_Data = " <a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
//                         //     + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&CompCode=" + Premises + "&Buyer=" + Buyer + "&Merchant=" + PDMerchant
//                         //     + "&ProdMerchant=" + ProdMerchant + "&ReportType=" + ReportType + "&Segment=" + Segment
//                         //     + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
//                         //     + row[i].ToString() + "</a> ";

//                        str.Append(td_Data);
//                    }
//                    else
//                        str.Append(row[i].ToString().Split('*')[0]);

//                    str.Append("</td>");

//                }
//            }
//            rowspan = "";
//            str.Append("</tr>");
//        }

//        if (GCount < 2)
//        {
//            str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
//            for (int i = 2; i < table.Columns.Count; i++)
//            {
//                str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
//            }
//            str.Append("</tr>");
//            str.Append("<tr>");

//        }

//        str.Append("</table>");

//        return str.ToString();
//    }


//    [WebMethod]
//    public static string BindSalesComparison(string Bar1, string Bar2, string FDate1, string TDate1, string FDate2, string TDate2,string State,string compcode)
//    {

//        DataSet ds = new DataSet();
//        DataTable dt = new DataTable();
//        List<CData> details = new List<CData>();
//        List<TBL> TBLdetail = new List<TBL>();
//        TBL StKey = new TBL();

    
//        string str = " sp_CompareOrderQtyGraph  '" + FDate1 + "','" + TDate1 + "','" + FDate2 + "','" + TDate2 + "'," + State + ",'" + compcode.Trim() + "'";
//        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
//        dt = ds.Tables[0];

//        if (State == "2")
//            return BindSalesGraphDetail(dt, Bar1, Bar2, FDate1, TDate1, FDate2, TDate2);

//            int CountColumn = Convert.ToInt32(dt.Compute("Count(" + Bar1 + ")", ""));
//            int MaxHeigth = 200;
//            float MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar1 + ")", ""));
//            string CurrValue = "";
//            float DivPer = 29 * 100 / MaxValue;
//            float DivHeight = 200 * DivPer / 100;
//            float DivMargin = 300 - DivHeight;

//            StringBuilder str1 = new StringBuilder();
//            StringBuilder _trBottom = new StringBuilder();

//            _trBottom.Append("<tr>");

//            string header = "", URL = "";
      
//            str1.Append("<table style='border:1px solid; height:" + MaxHeigth + "px' >");

//            //str1.Append(" <tr><td Colspan=" + CountColumn + " style='text-align:center'> <b>" + header + "</b> <td></tr> ");
//            str1.Append(" <tr> ");
//            for (int i = 0; i < dt.Rows.Count; i++)
//            {

//                str1.Append(" <td style='border-bottom:1px solid grey;width:100px'>");

//                CurrValue = dt.Rows[i][Bar1].ToString();
//                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 150, 200);
//                str1.Append(" <div id='lblBar_A" + i + "'  onClick='FirstGraphClick(\"" + dt.Rows[i][0].ToString().Trim()
//                        + "\",\"\",\"\",\"\",\"OrderQty\",\"" + FDate1 + "\",\"" + TDate1
//                        + "\",2)'   class='DashDiv' style='background:#FF9933;Float:Left;margin-top:" + DivMargin
//                    + "px;width:10px;height:" + DivHeight + "px'>");
//                str1.Append(" <label class='TopHeader rotate' style='margin-left: -12px;'>" + CurrValue + "</label> ");
//                str1.Append(" </div>");

//                if (Bar2 != "")
//                {
//                    CurrValue = dt.Rows[i][Bar2].ToString();
//                    Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 150, 200);
//                    string Color = "";
//                    if (float.Parse(CurrValue) < 0)
//                        Color = "#AA4644";
//                    else
//                        Color = "Green";
//                    str1.Append(" <div id='lblBar_B1' onClick='FirstGraphClick(\"" + dt.Rows[i][0].ToString().Trim()
//                        + "\",\"\",\"\",\"\",\"OrderQty\",\"" + FDate2 + "\",\"" + TDate2
//                        + "\",2)'class='DashDiv' style='background:" + Color + ";Float:Left;margin-top:" + DivMargin + "px;width:10px;height:" + DivHeight + "px'>");
//                    str1.Append(" <label class='TopHeader rotate' style='Color:" + Color + "'>" + CurrValue + "</label>");
//                    str1.Append(" </div>");
//                }
//                str += " </td> ";
//                str1.Append(" </td>");

//                _trBottom.Append("<td style='height:30px'>");

//                string Q_str = dt.Rows[i][0].ToString();

//                float Val_Per = 0;
//                if (Bar2 != "")
//                {
//                    float val1 = Convert.ToSingle(dt.Rows[i][Bar1].ToString());
//                    float val2 = Convert.ToSingle(dt.Rows[i][Bar2].ToString());
//                    Val_Per = val2 * 100 / val1;
//                    _trBottom.Append(" <label class='BottomHeader'>  " + Q_str + " </label>");
//                }
//                else
//                    _trBottom.Append(" <label class='BottomHeader'>  " + Q_str + " </label>");
//                _trBottom.Append(" </td>");


//            }
//            str1.Append("  </tr> ");
//            _trBottom.Append(" </tr>");

//            str1.Append(_trBottom.ToString());

//            str1.Append("  <tr> <td colspan=" + dt.Rows.Count + "> ");
//            str1.Append("  <div> ");
//            CurrValue = ds.Tables[1].Rows[0][Bar1].ToString();
//            MaxValue = float.Parse(ds.Tables[1].Rows[0][Bar1].ToString());
//            if (Bar2 != "")
//            {

//                if (float.Parse(ds.Tables[1].Rows[0][Bar2].ToString()) > float.Parse(CurrValue))
//                    MaxValue = float.Parse(ds.Tables[1].Rows[0][Bar2].ToString());
//            }

//            Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 300, 100);
//            str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
//            str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:#FF9933;Float:Left;width:" + DivHeight + "px;height:10px'>");
//            str1.Append(" </div>");
//            str1.Append("  </div> ");// <br/>

//            str1.Append("  <div> ");
//            if (Bar2 != "")
//            {
//                CurrValue = ds.Tables[1].Rows[0][Bar2].ToString();
//                string Color = "";
//                if (float.Parse(CurrValue) < 0)
//                    Color = "#AA4644";
//                else
//                    Color = "Green";
//                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 300, 100);
//                str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
//                str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:" + Color + ";Float:Left;width:" + DivHeight + "px;height:10px'>");
//                str1.Append(" </div>");
//            }
//            str1.Append("  </div> ");

//            str1.Append(" </td> </tr> ");



//            StKey.table1 = str1.ToString() + " </table>";

//            return str1.ToString() + " </table>";
//    }

//    #region Bind Data
//    [WebMethod]
//    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
//    public static CData[] BindCost()
//    {

//        DataTable dt = new DataTable();
//        List<CData> details = new List<CData>();

//        string str = "SP_PremiseswiseGraphStatus '16-Feb-2017','18-Mar-2017',1,'',3";

//        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


//        foreach (DataRow dtrow in dt.Rows)
//        {
//            CData StKey = new CData();
//            StKey.Compcode = dtrow["Compcode"].ToString();
//            StKey.Cost = dtrow["Cost"].ToString();
//            StKey.Net = dtrow["Net"].ToString();
//            details.Add(StKey);
//        }

//        return details.ToArray();
//    }
//    public class CData
//    {
//        public string Compcode { get; set; }
//        public string Cost { get; set; }
//        public string Net { get; set; }
//    }
//    #endregion

}