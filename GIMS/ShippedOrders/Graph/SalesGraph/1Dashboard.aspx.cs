using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Graph_SalesGraph_Dashboard : System.Web.UI.Page
{
    static void Calculate(float MaxValue, string CurrValue, out float DivHeight, out float DivMargin)
    {
        float DivPer = float.Parse(CurrValue.ToString()) * 100 / MaxValue;
        DivHeight = Math.Abs((200 * Convert.ToInt16(DivPer)) / 100);
        DivMargin =  Math.Abs(250 - DivHeight);
        //return CurrValue;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod();", true);
        //Literal1.Text = "<div class='ZoomR' >" + BindSalesGraph("16-Feb-2017", "18-Mar-2017", "1", 1, "Cost", "Net", "Compcode") + "</div>";
        //Literal2.Text = "<div class='ZoomR' >" + BindSalesGraph("16-Feb-2017","18-Mar-2017","1",2,"Cost","Net","Compcode") + "</div>";
        //Literal3.Text = "<div class='ZoomR' >" + BindSalesGraph("16-Feb-2017", "18-Mar-2017", "1", 3, "Cost", "Net", "Compcode") + "</div>";
    }

    [WebMethod]
    public static string BindSalesGraph(string FDate, string TDate, string Neg, int project, string Bar1, string Bar2, string CompCode, string Buyer)
    {
      
        DataTable dt = new DataTable();
        List<CData> details = new List<CData>();

        string str = "[SP_GenrateGraph] '" + FDate + "','" + TDate + "'," + Neg + "," + project + ",'" + CompCode + "','" + Buyer + "'";
         
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        int CountColumn = Convert.ToInt32(dt.Compute("Count(CompCode)", ""));
        int MaxHeigth = 250;
        float MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar1 + ")", ""));
        string CurrValue = "";
        float DivPer = 29 * 100 / MaxValue;
        float DivHeight = 200 * DivPer / 100;
        float DivMargin = 300 - DivHeight;

        StringBuilder str1 = new StringBuilder();
        StringBuilder _trBottom = new StringBuilder();

        _trBottom.Append("<tr>");

        string header = "", URL = "";
        if (CompCode == "" && Buyer == "")
        {
           // header = "Premises Wise Sales Graph";
        }

        if (CompCode != "" && Buyer == "")
        {
            header = CompCode + " SALES GRAPH ";
        }

        if (CompCode != "" && Buyer != "")
        {   
            header = CompCode + " : " + Buyer + " SALES GRAPH ";
        }

        str1.Append("<center> <b>" + header + " </b></center>");

        str1.Append("<table style='border:1px solid; height:" + MaxHeigth + "px' >");

        //str1.Append(" <tr><td Colspan=" + CountColumn + " style='text-align:center'> <b>" + header + "</b> <td></tr> ");
        str1.Append(" <tr> ");
        for (int i = 0; i < dt.Rows.Count; i++)
        {
       
            str1.Append(" <td style='border-bottom:1px solid grey;width:100px'>");

            CurrValue = dt.Rows[i][Bar1].ToString();
            Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin);
            str1.Append(" <div id='lblBar_A" + i + "' onClick='FirstGraphClick(\"" + dt.Rows[i]["Compcode"].ToString() + "\",\"" + dt.Rows[i]["BuyerName"].ToString() + "\")' class='DashDiv' style='background:#4573A7;Float:Left;margin-top:" + DivMargin + "px;width:10px;height:" + DivHeight + "px'>");
            str1.Append(" <label class='TopHeader rotate'>" + CurrValue + "</label> ");
            str1.Append(" </div>");

            if (Bar2 != "")
            {
                CurrValue = dt.Rows[i][Bar2].ToString();
                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin);
                string Color = "";
                if (float.Parse(CurrValue) < 0)
                    Color = "#AA4644";
                else
                    Color = "Green";
                str1.Append(" <div id='lblBar_B1' onClick='SecondGraphClick()' class='DashDiv' style='background:" + Color + ";Float:Left;margin-top:" + DivMargin + "px;width:10px;height:" + DivHeight + "px'>");
                str1.Append(" <label class='TopHeader rotate' style='Color:"+Color+"'>" + CurrValue + "</label>");
                str1.Append(" </div>");
            }
            str += " </td> ";

            _trBottom.Append("<td style='height:30px'>");

            string Q_str =  dt.Rows[i][0].ToString() ;

            if (CompCode != "" && Buyer != "")
            {
                URL = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + dt.Rows[i]["KEy_Number"].ToString() + ",&KeyVisibility=1";
                Q_str = "<a href=\"#\" onClick=\"javascript:window.open('" + URL + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][0].ToString() + "</a>";
            }


            _trBottom.Append(" <label class='BottomHeader'>  " + Q_str + "</label>");
            _trBottom.Append(" </td>");


        }
        str1.Append("  </tr> ");
        _trBottom.Append(" </tr>");
        return  str1.ToString() + _trBottom.ToString() + " </table>"; ;
    }



    #region Bind Data
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CData[] BindCost()
    {

        DataTable dt = new DataTable();
        List<CData> details = new List<CData>();

        string str = "SP_PremiseswiseGraphStatus '16-Feb-2017','18-Mar-2017',1,'',3";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {
            CData StKey = new CData();
            StKey.Compcode = dtrow["Compcode"].ToString();
            StKey.Cost = dtrow["Cost"].ToString();
            StKey.Net = dtrow["Net"].ToString();
            details.Add(StKey);
        }

        return details.ToArray();
    }
    public class CData
    {
        public string Compcode { get; set; }
        public string Cost { get; set; }
        public string Net { get; set; }
    }
    #endregion

      
}