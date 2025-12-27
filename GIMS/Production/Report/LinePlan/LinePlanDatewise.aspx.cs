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

public partial class Production_Report_LinePlanDateWise : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //  string Key_no = Request.QueryString["KeyNumber"].ToString();
        //"15-8791"
        string FDate = DateTime.Now.AddDays(-15).ToString("dd-MMM-yyyy");
        string TDate = DateTime.Now.AddDays(15).ToString("dd-MMM-yyyy"); 
        String FRKey = string.Empty;
        if (Request.QueryString["FromDate"] != null)
            FDate = Request.QueryString["FromDate"].ToString();
        if (Request.QueryString["ToDate"] != null)
            TDate = Request.QueryString["ToDate"].ToString();
        if (Request.QueryString["FRKey"] != null)
            FRKey = Request.QueryString["FRKey"].ToString();

       // txtFrom.Text = FDate;
       // txtTo.Text = TDate;
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + FDate + "','" + TDate + "','" + FRKey + "');", true);

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindDataHeader(string id, string FromDate, string ToDate, string FRKey, string Premises)
    {
        DataSet dt = new DataSet();
        string str = "[Sp_LinePlan_DateWise_Show] '" + id + "','" + FromDate + "','" + ToDate + "','" + FRKey + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        string tbl = string.Empty;

        string width = "";
        string width1 = "";

        foreach (DataRow Row in dt.Tables[1].Rows)
        {
            if (dt.Tables[1].Rows.Count > 1)
            {
                width = "width:90px";
                width1 = "width:62px";
            }
            else
            {

                width = "width:57px";
                width1 = "width:57px";
            }
        }


        tbl = "<thead id='Head1'>";
        tbl += "<tr>";

        tbl += "<th style='" + width + "' colspan=2 ></th>";
        foreach (DataRow Row in dt.Tables[1].Rows)
        {
            tbl += "<th colspan=" + Row["colspn"] + " >" + Row["Mnth"] + "</th>";           
        }

        tbl += "</tr>";

        tbl += "<tr>";
        for (int i = 1; i < dt.Tables[0].Columns.Count - 1; i++)
        {

            string[] Header = dt.Tables[0].Columns[i].ToString().Split(',');
            if (i == 1)
                tbl += "<th colspan=2 ></th>";
            else if (Header.Contains("Holiday"))
            {
                tbl += "<th style='width:36px'>" + Convert.ToDateTime(Header[0]).Day.ToString() + "</th>";
            }
            else
            {
                tbl += "<th style='min-width: 25px;'>" + Convert.ToDateTime(Header[0]).Day.ToString() + "</th>";
            }
        }
        tbl += "</tr>";
        tbl += "</thead>";

        return tbl;
    }

    #region Bind Main Grid
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static void GenrateData(string FromDate, string ToDate, string FRKey, string Premises)
    {
        DataSet dt = new DataSet();
        string str = "[Sp_LinePlan_DateWise] '" + FromDate + "','" + ToDate + "','" + FRKey + "','" + Premises + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindData(string id, string FromDate, string ToDate, string Premises)
    {
        DataSet dt = new DataSet();
        string str = "[Sp_LinePlan_DateWise_Show] '" + id + "','" + FromDate + "','" + ToDate + "',''";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        string tbl = string.Empty;

        tbl = "<thead style='display:none'>";
        for (int i = 0; i < dt.Tables[0].Columns.Count; i++)
        {
           if (i == 0)
               tbl += "<th colspan=2 ></th>";
            else

        foreach (DataRow Row in dt.Tables[1].Rows)
        {
            tbl += "<th colspan=" + Row["colspn"] + " >" + Row["Mnth"] + "</th>";
            tbl += "<th colspan=30 >" + dt.Tables[0].Columns[3].ToString().Substring(2, dt.Tables[0].Columns[3].ToString().Length - 2) + "</th>";
        }
         }
        tbl += "</thead>";


        tbl += "<thead style='display:none'>";
        for (int i = 1; i < dt.Tables[0].Columns.Count - 1; i++)
        {

            string[] Header = dt.Tables[0].Columns[i].ToString().Split(',');
            if (i == 1)
                tbl += "<th colspan=2 ></th>";
            else
                tbl += "<th id='head-" + i + "' data-tooltip='" + Convert.ToDateTime(Header[0]).ToString("dd-MMM-yyyy") + "' >" + Convert.ToDateTime(Header[0]).Day.ToString() + "</th>";
        }
        tbl += "</thead><tbody>";

        tbl += "<tbody>";

        string compcode = "", style = "", StyleCss = "", borderT="";
        int rowid = 0;
        foreach (DataRow dr in dt.Tables[0].Rows)
        {
            rowid++;

            if (rowid > 8)
                StyleCss = "tooltips";
            else
                StyleCss = "tooltipsTop";


            tbl += "<tr>";
            borderT = "";
            style = "height:10px;";
            for (int c = 0; c < dt.Tables[0].Columns.Count - 1; c++)
            {
                if (c == 0)
                {
                    int CountRowSpan = 0;
                    if (compcode != dr[c].ToString())
                    {
                        compcode = dr[c].ToString();

                        DataView dv = dt.Tables[0].DefaultView;
                        dv.RowFilter = "Compcode='" + compcode + "'";
                        CountRowSpan = dv.ToTable().Rows.Count;
                        //style += "border-top:solid;";
                        borderT =  "borderT";
                    }
                    tbl += "<td id='tbl-" + rowid + "-" + c + "' class='trans " + borderT + "' data-tooltip=" + dr[c] + " style='" + style + "min-width:60px;max-width:60px;'  rowspan=" + CountRowSpan + ">" + dr[c] + "</td>";
                }
                else if (c == 1)
                    tbl += "<td id='tbl-" + rowid + "-" + c + "' class='" + borderT + "' data-tooltip=" + dr[c] + "  style='font-weight:bold;" + style + ";width:25px'>" + dr[c] + "</td>";
                else
                {
                    string[] css = dr[c].ToString().Split('~');
                    string[] Header = dt.Tables[0].Columns[c].ColumnName.Split(',');
                    if (Header.Length == 1)
                    {
                        //if (css.Length > 1)
                        //{
                        //    tbl += "<td id='tbl"+rowid+"-"+c+"' style='text-align:right;min-width:25px;background-color:" + css[1] + ";" + style + "' ";
                        //    tbl += " onclick='MouseCouse(\"" + compcode + "\",\"" + dr[1] + "\",\"" + Header[0] + "\",event);' class='special'  ondrop='drop(event,\"tbl" + rowid + "-" + c + "\")' ondragover='allowDrop(event)'>  ";
                        //    tbl += "  <p ondragstart='dragStart(event)'  title='" + css[2] + "' ondrag='dragging(event)' draggable='true' id='dragtarget" + rowid + "-" + c + "'> " + css[0] + " </p></td>";
                        //}
                        //else
                        //{
                        //    tbl += "<td id='tbl" + rowid + "-" + c + "' style='text-align:right;min-width:25px;" + style + "' ondrop='drop(event,\"tbl" + rowid + "-" + c + "\")' ondragover='allowDrop(event)'>  ";
                        //    tbl += " <p ondragstart='dragStart(event)' ondrag='dragging(event)' draggable='true' id='dragtarget" + rowid + "-" + c + "'> " + dr[c].ToString() + " </p> </td>";
                        //}

                        if (css.Length > 1)
                        {
                            tbl += "<td id='tbl-" + rowid + "-" + c + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "' ";                            
                            tbl += " style='text-align:right;min-width:25px;background-color:" + css[1] + ";" + style + "'   ";
                           // tbl += " onmousedown='ContextMenu(" + rowid + "," + c + ",event)' ";
                            tbl += " onclick='CellClick(" + rowid + "," + c + ",event)' ";
                            //tbl += " onclick='MouseCouse(\"" + compcode + "\",\"" + dr[1] + "\",\"" + Header[0] + "\",\"" + css[3] + "\",event);' ";
                            tbl += " ondrop='drop(event,\"tbl-" + rowid + "-" + c + "\")' ";
                            tbl += " ondragover='allowDrop(event)' ";
                            tbl += " onmouseover='AddTooltip(event," + rowid + "," + c + ")'>  "; 
                           
                            tbl += "  <span class='" + StyleCss + "' ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' id='dragtarget" + rowid + "-" + c + "'>" + css[0] + "   </span> ";
                            tbl += " </td>";
                        }
                        else
                        {
                            tbl += "<td id='tbl-" + rowid + "-" + c + "' data-tooltip='' class='special " + borderT + "'  onmouseover='AddTooltip(event," + rowid + "," + c + ")' ";
                            //tbl += " onmousedown='ContextMenu(" + rowid + "," + c + ",event)' ";
                            tbl += " onclick='CellClick(" + rowid + "," + c + ",event)' ";
                            //tbl += " onclick='OpenBalancePopup(\"" + compcode + "\",\"" + Header[0] + "\",\"" + dr[1].ToString() + "\")' ";
                            tbl += " style='text-align:right;min-width:25px;" + style + "' ondrop='drop(event,\"tbl-" + rowid + "-" + c + "\")' ondragover='allowDrop(event)'  >  ";
                            tbl += " <span  ondragstart='dragStart(event)' ondrag='dragging(event)'   draggable='true' id='dragtarget" + rowid + "-" + c + "'> " + dr[c].ToString() + " </span> </td>";
                        }
                    }
                    else if (rowid == 1)
                    {
                        tbl += "<td  id='tbl-" + rowid + "-" + c + "' class='trans " + borderT + "' data-tooltip='Holiday' style='width:30px'  rowspan=" + dt.Tables[0].Rows.Count + ">Holiday</td>";
                    }
                }
            }
            tbl += "</tr>";
        }
        tbl += "</tbody>";
        return tbl;
    }
    #endregion

    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int TransferToGIMS(string LineNO, string Compcode, string KeyNo)
    {
        int ret = 0;
        string Str = string.Empty;
        Str = "OL_SPInsertProdPlanGIMS '" + KeyNo + "','" + Compcode + "','" + LineNO + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        return ret;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetOperatorCost(string Compcode)
    {
        string  ret = "0";
        string Str = string.Empty;
        DataSet ds = new DataSet();
        Str = " [pads]..OperatorCost '" + Compcode + "'";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        
        if(ds.Tables[0].Rows.Count > 0)
            ret = ds.Tables[0].Rows[0][2].ToString();


        return ret;
    }

    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int Validate(string LineNO, string Compcode, string KeyNo)
    {
        int ret = 1;
        string Str = string.Empty;
        Str = "Select count(*) from Ol_ProdPlan_GIMS where Key_Number='" + KeyNo + "' and CompCode='" + Compcode + "' and [line]='" + LineNO + "'";
        if (int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).ToString()) > 0)
            ret = 0;
        return ret;
    }

    #region Bind ToolTip
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CTooltip[] BindMaintooltip(string Compcode, string LineNo, string Plandate)
    {
        string str = "sp_PlanData '" + Compcode + "','" + LineNo + "','" + Plandate + "'";

        List<CTooltip> details = new List<CTooltip>();

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CTooltip Tooltipdet = new CTooltip();
            //Tooltipdet.compcode = dtrow["compcode"].ToString().Trim();
            Tooltipdet.Key_number = dtrow["Key_number"].ToString();
            Tooltipdet.PlanQty = dtrow["PlanQty"].ToString();
            // Tooltipdet.Pdays = dtrow["Pdays"].ToString();
            // Tooltipdet.CurrentQty = dtrow["CurrentQty"].ToString();
            Tooltipdet.FR_StyleNO = dtrow["FR_StyleNO"].ToString();
            details.Add(Tooltipdet);
        }

        return details.ToArray();
    }

    public class CTooltip
    {
        public string compcode { get; set; }
        public string Key_number { get; set; }
        public string PlanQty { get; set; }
        public string Pdays { get; set; }
        public string CurrentQty { get; set; }

        public string FR_StyleNO { get; set; }


    }
    #endregion

    #region Bind Style Plan Qty Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStylePlanQty[] GetStylePlanQty(string KeyNumber, string CompCode, string PDate, string Line)
    {

        List<CStylePlanQty> details = new List<CStylePlanQty>();
        DataTable dt = new DataTable();
        string str = "";

        str = "OL_SPGetLinePlanStyleDet '" + KeyNumber + "','" + CompCode + "','" + PDate + "','" + Line + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CStylePlanQty CStylePlanQtyDet = new CStylePlanQty();
            CStylePlanQtyDet.Style = dtrow["styleNo"].ToString();
            CStylePlanQtyDet.Key_Number = dtrow["Key_Number"].ToString();
            CStylePlanQtyDet.Buyer = dtrow["BuyerName"].ToString();
            CStylePlanQtyDet.Desc = dtrow["DESCRIPTION"].ToString();
            CStylePlanQtyDet.ExfactoryDate = dtrow["ExfactoryDate"].ToString();
            CStylePlanQtyDet.SMV = dtrow["SMV"].ToString();
            CStylePlanQtyDet.OrderQty = dtrow["OrderQty"].ToString();
            CStylePlanQtyDet.ShippedQty = dtrow["ShippedQty"].ToString();
            CStylePlanQtyDet.ShippedDate = dtrow["Shipped_Date"].ToString();
            CStylePlanQtyDet.ActualProduction = dtrow["ActQty"].ToString();
            details.Add(CStylePlanQtyDet);
        }

        return details.ToArray();
    }
    public class CStylePlanQty
    {
        public string Style { get; set; }
        public string Key_Number { get; set; }
        public string Buyer { get; set; }
        public string Desc { get; set; }
        public string ExfactoryDate { get; set; }
        public string SMV { get; set; }
        public string OrderQty { get; set; }
        public string ShippedQty { get; set; }
        public string ShippedDate { get; set; }
        public string ActualProduction { get; set; }
    }
    #endregion

    #region Bind Style Balance Qty
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStyleBalQty[] GetStyleBalQty(string FilterText, string StyleFrStyle)
    {

        List<CStyleBalQty> details = new List<CStyleBalQty>();
        DataTable dt = new DataTable();
        string str = "";

        str = "OL_SPStyleBalPlan '" + FilterText + "','" + StyleFrStyle + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CStyleBalQty CStyleBalDet = new CStyleBalQty();
            CStyleBalDet.Buyer = dtrow["Buyer"].ToString();
            CStyleBalDet.STYLENO = dtrow["STYLENO"].ToString();
            CStyleBalDet.KEY_NUMBER = dtrow["KEY_NUMBER"].ToString();
            CStyleBalDet.FR_KEYNUMBER = dtrow["FR_KEYNUMBER"].ToString();
            CStyleBalDet.OrderQty = dtrow["OrderQty"].ToString();
            CStyleBalDet.PlanQty = dtrow["PlanQty"].ToString();
            CStyleBalDet.BalQty = dtrow["BalQty"].ToString();

            details.Add(CStyleBalDet);
        }

        return details.ToArray();
    }
    public class CStyleBalQty
    {
        public string Buyer { get; set; }
        public string STYLENO { get; set; }
        public string KEY_NUMBER { get; set; }
        public string OrderQty { get; set; }
        public string PlanQty { get; set; }
        public string BalQty { get; set; }
        public string FR_KEYNUMBER { get; set; }

    }
    #endregion

    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int MovableDataInsert(string TableString)
    {
        int ret = 0;
        string Str = string.Empty;

        string[] Allrows = TableString.Split('@');
        for (int i = 0; i < Allrows.Length-1; i++)
        {
            
            string Rowstring = Allrows[i].Replace('$', ',').Replace("undefined", "").Replace("Holiday", "");

            //string[] AllCols = Rowstring.Split('$');
            //for (int j = 0; j < AllCols.Length; j++)
            //{

            //}
            string str = "insert into Temp_Lineplan_datewise values(" + Rowstring + ",'2')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            

        }
        //  string[] AllCols = Allrows.Split('$');

        //Str = "OL_SPInsertProdPlanGIMS '" + KeyNo + "','" + Compcode + "','" + LineNO + "'";
        //ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        return ret;
    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "select id ,PREMISES DataValue , CompCode DataId from PREMISES where SHOWINLOGIN ='1' ";
            str += " and CompCode in (Select Distinct Compcode from Ol_ProdPlan_GIMS)";
            str += " order by [select] desc";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon PList = new CCommon();
                    PList.DataId = dtrow["DataId"].ToString();
                    PList.DataValue = dtrow["DataValue"].ToString();
                    details.Add(PList);
                }
            }
        }
        return details.ToArray();
    }
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

}