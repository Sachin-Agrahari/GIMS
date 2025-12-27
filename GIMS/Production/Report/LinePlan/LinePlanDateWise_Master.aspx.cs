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
using System.Data.SqlClient;

public partial class Production_Report_LinePlan_LinePlanDateWise_Master : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

        string FDate = DateTime.Now.AddDays(-15).ToString("dd-MMM-yyyy");
        string TDate = DateTime.Now.AddDays(15).ToString("dd-MMM-yyyy");
        String FRKey = string.Empty, BlinkKey_Number = "";
        if (Request.QueryString["FromDate"] != null)
            FDate = Request.QueryString["FromDate"].ToString();
        if (Request.QueryString["ToDate"] != null)
            TDate = Request.QueryString["ToDate"].ToString();
        if (Request.QueryString["FRKey"] != null)
            FRKey = Request.QueryString["FRKey"].ToString();

        if (Request.QueryString["BlinkKey_Number"] != null)
            BlinkKey_Number = Request.QueryString["BlinkKey_Number"].ToString();

        string Username = Session["LoginName"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + FDate + "','" + TDate + "','" + FRKey
            + "','" + Username + "','" + BlinkKey_Number + "');", true);

    }
    #endregion
    #region Bind Main Grid
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindData(string id, string FromDate, string ToDate, string Premises, string keyNumber, string BlinkkeyNumber, string BlinkStyle)
    {
        DataSet dt = new DataSet();

        string str = "[Sp_LinePlan_DateWise_Test1] '" + FromDate + "','" + ToDate + "','" + keyNumber + "','" + Premises + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        StringBuilder tbl = new StringBuilder();

        tbl.Append("<thead>");
        tbl.Append("<tr>");

        tbl.Append("<th colspan='2' ></th>");
        foreach (DataRow Row in dt.Tables[1].Rows)
        {
            tbl.Append("<th colspan='" + Row["colspn"] + "' style='text-align:center' >" + Row["Mnth"] + "</th>");
        }

        tbl.Append("</tr>");

        tbl.Append("<tr>");
        for (int i = 1; i < dt.Tables[0].Columns.Count - 3; i++)
        {

            string[] Header = dt.Tables[0].Columns[i].ToString().Split(',');
            if (i == 1)
                tbl.Append("<th colspan='2' ></th>");
            else
                tbl.Append("<th id='head-" + i + "' data-tooltip='" + Convert.ToDateTime(Header[0]).ToString("dd-MMM-yyyy") + "'  style='text-align:center'>" + Convert.ToDateTime(Header[0]).Day.ToString() + "</th>");
        }
        tbl.Append("</tr>");
        tbl.Append("</thead>");
        tbl.Append("<tbody>");

        string compcode = "", style = "", StyleCss = "", borderT = "";
        int rowid = 0;

        foreach (DataRow dr in dt.Tables[0].Rows)
        {

            rowid++;

            if (rowid > 8)
                StyleCss = " tooltips ";
            else
                StyleCss = " tooltipsTop ";

            tbl.Append("<tr>");
            borderT = "";
            style = "height:10px;";
            string TdId = "#tbl-";
            string TableId = "#personDataTable";

            try
            {
                for (int c = 0; c < dt.Tables[0].Columns.Count - 3; c++)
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
                            borderT = "borderT";
                        }

                        tbl.Append("<td id='tbl-" + rowid + "-" + c + "' class='trans " + borderT + "' data-tooltip='" + dr[c] + "' style='" + style + "min-width:60px;max-width:60px;'  rowspan='" + CountRowSpan + "'>" + dr[c] + "</td>");
                    }
                    else if (c == 1)
                    {
                        tbl.Append("<td id='tbl-" + rowid + "-" + c + "' class='" + borderT + "' data-tooltip='" + dr[c] + "'");
                        tbl.Append(" style='font-weight:bold;" + style + " width:25px'>" + dr[c] + "");
                        tbl.Append("<input type='hidden' id='HCompcode-" + rowid + "-" + c + "' value='" + dr["UpCompCode"].ToString() + "' />");
                        tbl.Append("<input type='hidden' id='HPerHourCost-" + rowid + "-" + c + "' value='" + dr["PerHourCost"].ToString() + "' />");
                        tbl.Append("</td>");

                    }
                    else
                    {


                        string[] ArrStyle = dr[c].ToString().Split('@');

                        string[] css = ArrStyle[0].Split('~');
                        string[] css1 = { };
                        if (ArrStyle.Length > 1)
                        {
                            css1 = ArrStyle[1].Split('~');
                        }


                        var tdId = "tbl-" + rowid + "-" + c + "";
                        var Spn1Id = "";
                        var Spn2Id = "";


                        string[] Header = dt.Tables[0].Columns[c].ColumnName.Split(',');

                        int Valid = 0;
                        string ExfactDate = "", PlanDate = "";

                        if (css.Length >= 13)
                        {
                            Valid = int.Parse(css[13]);
                            ExfactDate = css[14];
                            PlanDate = dt.Tables[0].Columns[c].ToString();
                        }

                        if (Header.Length == 1)
                        {

                            var backgroundCol = "";
                            var backgroundCol1 = "";
                            var backgroundCol2 = "";

                            if (css.Length > 1)
                            {
                                Spn1Id = "dragtarget" + rowid + "-" + c + "-" + css[11] + "";


                                if (css1.Length > 0)
                                {
                                    backgroundCol1 = "text-align:right;min-width:25px;background-color:" + css1[1] + "";
                                    Spn2Id = "dragtarget" + rowid + "-" + c + "-" + css1[11] + "";
                                }

                                backgroundCol = ";background-color:" + css[1] + "";
                                backgroundCol2 = "text-align:right;min-width:25px;background-color:" + css[1] + "";

                                if (backgroundCol1 != "")
                                {
                                    backgroundCol = "";
                                }

                                if (backgroundCol1 == "")
                                {
                                    backgroundCol2 = "";

                                }

                                if ((keyNumber != "" && css[3] != keyNumber))
                                {
                                    backgroundCol = ";background-color:#515551";
                                }

                                string blink_me = "";
                                if (BlinkkeyNumber == css[3] && BlinkStyle == css[11])
                                    blink_me = " blink_me";

                                if (Valid == 1)
                                {
                                    if (ExfactDate != "")
                                    {
                                        int BuyerWiseDelay = int.Parse(css[15]);

                                        DateTime NewExfactDate = Convert.ToDateTime(ExfactDate).AddDays(-BuyerWiseDelay);

                                        int daysDiff = ((TimeSpan)(NewExfactDate - Convert.ToDateTime(PlanDate))).Days;

                                        if (daysDiff <= 3 && daysDiff >= 0)
                                        {

                                            var OutDateCss = " CAbouttoReach";

                                            if (keyNumber != "" && css[3] != keyNumber)
                                            {
                                                tbl.Append("<td id='" + tdId + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                                tbl.Append(" style='text-align:right;min-width:25px;" + style + backgroundCol + "'");
                                                tbl.Append(">");
                                                tbl.Append(" </td>");
                                            }
                                            else
                                            {

                                                tbl.Append("<td id='" + tdId + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                                tbl.Append(" style='text-align:right;min-width:25px;" + style + backgroundCol + "'");
                                                tbl.Append(" onclick='CellClick(" + rowid + "," + c + ",event)' ");
                                                tbl.Append(" ondrop='drop(event,\"tbl-" + rowid + "-" + c + "\"," + rowid + "," + c + ",0,\"" + TdId + "\",\"" + TableId + "\")' ");
                                                tbl.Append(" ondragover='allowDrop(event)' ");

                                                if (css1.Length == 0)
                                                {
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css[11] + ",\"" + css[3] + "\")' ");
                                                }
                                                tbl.Append(">");

                                                tbl.Append("  <span id='" + Spn1Id + "' style='" + backgroundCol2 + "' class='" + StyleCss + OutDateCss + blink_me + "' ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' ");

                                                if (css1.Length > 0)
                                                {
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css[11] + ",\"" + css[3] + "\")' ");
                                                }

                                                tbl.Append(" >" + css[0] + "   </span> ");

                                                if (css1.Length > 0)
                                                {
                                                    tbl.Append("  <span id='" + Spn2Id + "' style='" + backgroundCol1 + "' class='" + StyleCss + OutDateCss + blink_me + "' ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' ");
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css1[11] + ",\"" + css[3] + "\")' ");
                                                    tbl.Append(" >" + css1[0] + "  </span> ");
                                                }

                                                tbl.Append(" </td>");
                                            }
                                        }

                                        else if (NewExfactDate < Convert.ToDateTime(PlanDate))
                                        {
                                            var OutDateCss = " CoutDated";

                                            if (keyNumber != "" && css[3] != keyNumber)
                                            {
                                                tbl.Append("<td id='" + tdId + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                                tbl.Append(" style='text-align:right;min-width:25px;" + style + backgroundCol + "'");
                                                tbl.Append(">");
                                                tbl.Append(" </td>");
                                            }
                                            else
                                            {
                                                tbl.Append("<td id='" + tdId + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                                tbl.Append(" style='text-align:right;min-width:25px;" + backgroundCol + ";" + style + "'");
                                                tbl.Append(" onclick='CellClick(" + rowid + "," + c + ",event)' ");
                                                tbl.Append(" ondrop='drop(event,\"tbl-" + rowid + "-" + c + "\"," + rowid + "," + c + ",0,\"" + TdId + "\",\"" + TableId + "\")' ");
                                                tbl.Append(" ondragover='allowDrop(event)' ");

                                                if (css1.Length == 0)
                                                {
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css[11] + ",\"" + css[3] + "\")'  ");
                                                }
                                                tbl.Append(">");

                                                tbl.Append("  <span id='" + Spn1Id + "' class='" + OutDateCss + StyleCss + blink_me + "' style='" + backgroundCol2 + "'  ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true'");

                                                if (css1.Length > 0)
                                                {
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css[11] + ",\"" + css[3] + "\")'  ");
                                                }
                                                tbl.Append(" >" + css[0] + "  </span> ");

                                                if (css1.Length > 0)
                                                {
                                                    tbl.Append("  <span id='" + Spn2Id + "'  class='" + OutDateCss + StyleCss + blink_me + "' style='" + backgroundCol1 + "' ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' ");
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css1[11] + ",\"" + css[3] + "\")' ");
                                                    tbl.Append(" >" + css1[0] + " </span> ");
                                                }

                                                tbl.Append(" </td>");
                                            }
                                        }
                                        else
                                        {
                                            if (keyNumber != "" && css[3] != keyNumber)
                                            {
                                                tbl.Append("<td id='" + tdId + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                                tbl.Append(" style='text-align:right;min-width:25px;" + style + backgroundCol + "'");
                                                tbl.Append(">");
                                                tbl.Append(" </td>");
                                            }
                                            else
                                            {
                                                //   tbl.Length = 0;


                                                tbl.Append("<td id='" + tdId + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                                tbl.Append(" style='text-align:right;min-width:25px;" + backgroundCol + ";" + style + "'");
                                                tbl.Append(" onclick='CellClick(" + rowid + "," + c + ",event)' ");
                                                tbl.Append(" ondrop='drop(event,\"tbl-" + rowid + "-" + c + "\"," + rowid + "," + c + ",0,\"" + TdId + "\",\"" + TableId + "\")' ");
                                                tbl.Append(" ondragover='allowDrop(event)' ");

                                                if (css1.Length == 0)
                                                {
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css[11] + ",\"" + css[3] + "\")'  ");
                                                }

                                                tbl.Append(" > ");


                                                tbl.Append("  <span id='" + Spn1Id + "'  style='" + backgroundCol2 + "'");
                                                tbl.Append(" ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' class='" + StyleCss + blink_me + "'");

                                                if (css1.Length > 0)
                                                {
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css[11] + ",\"" + css[3] + "\")'");
                                                }

                                                tbl.Append(" >" + css[0] + "</span> ");

                                                if (css1.Length > 0)
                                                {
                                                    tbl.Append("  <span  id='" + Spn2Id + "' ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' style='" + backgroundCol1 + "'  class='" + StyleCss + blink_me + "' ");
                                                    tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css1[11] + ",\"" + css[3] + "\")'");
                                                    tbl.Append(" >" + css1[0] + " </span> ");
                                                }


                                                tbl.Append(" </td>");
                                            }

                                        }
                                    }
                                }
                                else
                                {
                                    if (keyNumber != "" && css[3] != keyNumber)
                                    {
                                        backgroundCol = ";background-color:#515551";
                                        tbl.Append("<td id='" + tdId + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                        tbl.Append(" style='text-align:right;min-width:25px;" + backgroundCol + ";" + style + "'");
                                        tbl.Append("  <span id='" + Spn1Id + "'  class='" + StyleCss + blink_me + "'  >  </span> ");

                                        tbl.Append(" </td>");
                                    }
                                    else
                                    {

                                        tbl.Append("<td id='" + tdId + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                        tbl.Append(" style='text-align:right;min-width:25px;background-color:" + css[1] + ";" + style + "'");
                                        tbl.Append(" onclick='CellClick(" + rowid + "," + c + ",event)' ");
                                        tbl.Append(" ondrop='drop(event,\"tbl-" + rowid + "-" + c + "\"," + rowid + "," + c + ",0,\"" + TdId + "\",\"" + TableId + "\")' ");
                                        tbl.Append(" ondragover='allowDrop(event)' ");
                                        tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + "," + css[11] + ",\"" + css[3] + "\")'>  ");

                                        tbl.Append("  <span id='" + Spn1Id + "' ondragstart='Alertmsg(event)' draggable='true' class='" + StyleCss + blink_me + "'  >" + css[0] + "  </span> ");

                                        tbl.Append(" </td>");
                                    }

                                }
                            }
                            else
                            {
                                if (css.Length > 5)
                                {
                                    if (keyNumber != "" && css[3] != keyNumber)
                                    {
                                        backgroundCol = ";background-color:#515551";
                                    }

                                }
                                Spn1Id = "dragtarget" + rowid + "-" + c + "-" + "";


                                tbl.Append("<td id='" + tdId + "' data-tooltip='' class='special " + borderT + "'");
                                tbl.Append(" onmouseover='AddTooltip(event," + rowid + "," + c + ",0,'')' ");
                                tbl.Append(" onclick='CellClick(" + rowid + "," + c + ",event)' ");
                                tbl.Append(" style='text-align:right;min-width:25px;" + style + "'");
                                tbl.Append(" ondrop='drop(event,\"tbl-" + rowid + "-" + c + "\"," + rowid + "," + c + ",0,\"" + TdId + "\",\"" + TableId + "\")' ondragover='allowDrop(event)'  >  ");

                                tbl.Append(" <span id='" + Spn1Id + "' ondragstart='dragStart(event)' ondrag='dragging(event)' draggable='true'> " + dr[c].ToString() + "  </span></td>");


                            }
                        }
                        else if (rowid == 1)
                        {
                            //Spn1Id = "dragtarget" + rowid + "-" + c + "-" + css[11] + "";
                            Spn1Id = "dragtarget" + rowid + "-" + c + "-" + "";

                            tbl.Append("<td  id='" + tdId + "' class='trans " + borderT + "' data-tooltip='Holiday' style='width:30px'  rowspan='" + dt.Tables[0].Rows.Count + "'>Holiday</td>");
                        }
                    }
                }
                tbl.Append("</tr>");
            }
            catch
            {

            }
        }


        tbl.Append("</tbody>");
        return tbl.ToString();
    }
    #endregion
    #region Transfer into GIMS
    [WebMethod]
    public static int TransferToGIMS(string LineNO, string Compcode, string KeyNo)
    {
        int ret = 0;
        string Str = string.Empty;
        Str = "OL_SPInsertProdPlanGIMS_Test '" + KeyNo + "','" + Compcode + "','" + LineNO + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        return ret;
    }
    #endregion
    #region Get Operator Cost
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetOperatorCost(string Compcode)
    {
        string ret = "0";
        string Str = string.Empty;
        DataSet ds = new DataSet();
        Str = " [pads]..OperatorCost '" + Compcode + "'";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        if (ds.Tables[0].Rows.Count > 0)
            ret = ds.Tables[0].Rows[0][2].ToString();


        return ret;
    }
    #endregion
    #region Validate
    [WebMethod]
    public static int Validate(string LineNO, string Compcode, string KeyNo)
    {
        int ret = 1;
        string Str = string.Empty;
        Str = "Select count(*) from Ol_ProdPlan_GIMS_TEST where Key_Number='" + KeyNo + "' and CompCode='" + Compcode + "' and [line]='" + LineNO + "'";
        if (int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).ToString()) > 0)
            ret = 0;
        return ret;
    }
    #endregion
    #region Bind ToolTip
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CTooltip[] BindMaintooltip(string Compcode, string LineNo, string Plandate)
    {
        string str = "sp_PlanData_test '" + Compcode + "','" + LineNo + "','" + Plandate + "'";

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
    #region Bind add tooltip data
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStylePlanQty[] GetStylePlanQty(string KeyNumber, string CompCode, string PDate, string Line, string StyleId, string Per_HourCost)
    {

        List<CStylePlanQty> details = new List<CStylePlanQty>();
        DataTable dt = new DataTable();
        string str = "";
        DataSet ds = new DataSet();

        str = "OL_SPGetLinePlanStyleDet '" + KeyNumber + "','" + CompCode + "','" + PDate + "','" + Line + "','" + StyleId + "','" + Per_HourCost + "'";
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
            CStylePlanQtyDet.DateValid = Convert.ToDateTime(PDate) > DateTime.Now ? 1 : 0;
            CStylePlanQtyDet.IE_Target = (dtrow["IE_Target"].ToString() == "" ? "0" : dtrow["IE_Target"].ToString());
            CStylePlanQtyDet.TotalDayCost = (dtrow["TotalDayCost"].ToString() == "" ? "0" : dtrow["TotalDayCost"].ToString());
            CStylePlanQtyDet.TotalLineCost = (dtrow["TotalLineCost"].ToString() == "" ? "0" : dtrow["TotalLineCost"].ToString());
            CStylePlanQtyDet.FROrderQty = dtrow["FROrderQty"].ToString();
            CStylePlanQtyDet.MinExfactoryDate = dtrow["MinExfactoryDate"].ToString();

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
        public int DateValid { get; set; }
        public string IE_Target { get; set; }
        public string TotalDayCost { get; set; }
        public string TotalLineCost { get; set; }
        public string FROrderQty { get; set; }
        public string MinExfactoryDate { get; set; }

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

        str = "OL_SPStyleBalPlan_test '" + FilterText + "','" + StyleFrStyle + "'";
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
    #region Save Data On Move cells
    [WebMethod]
    public static string MovableDataInsert(CCommon[] Pre_Maindata, CCommon[] New_Maindata, string Username)
    {


        string ret = "0";
        string str = "";

        DataManipulate(Pre_Maindata, Username);

        DataManipulate(New_Maindata, Username);

        //foreach (CCommon Mainrow in Pre_Maindata.ToList())
        //{

        //    str = " Delete  Ol_ProdPlan_GIMS_Test ";
        //    str += " where Plandate='" + Mainrow.OldPlanDate + "' and Compcode='" + Mainrow.OldCompcode + "' and";
        //    str += " [Line]='" + Mainrow.OldLineNo + "'";
        //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);



        //}

        //foreach (CCommon Newrow in New_Maindata.ToList())
        //{

        //    if (Newrow.NewCellData != "")
        //    {
        //        string[] ArrData = Newrow.NewCellData.Split('~');

        //        string Plandate = Newrow.NewPlanDate;
        //        string CompCode = Newrow.NewCompcode;
        //        string Key_Number = ArrData[3];
        //        string Descr = ArrData[12];
        //        string Line = Newrow.NewLineNo;
        //        string PlanQty = ArrData[0];
        //        string No_OF_Hours = ArrData[4];
        //        string No_Of_Operator = ArrData[5];
        //        string Eff = ArrData[8];
        //        string StyleId = ArrData[11];

        //        str = " if exists(select * from Ol_ProdPlan_GIMS_Test  ";
        //        str += " where Plandate='" + Plandate + "' and Compcode='" + CompCode + "' and";
        //        str += " [Line]='" + Line + "') Begin";

        //        str += " Update  Ol_ProdPlan_GIMS_Test set PlanQty='" + PlanQty + "',No_OF_Hours='" + No_OF_Hours + "' ";
        //        str += " where Plandate='" + Plandate + "' and Compcode='" + CompCode + "' and";
        //        str += " [Line]='" + Line + "' end  else  Begin";

        //        str += " insert into Ol_ProdPlan_GIMS_Test (Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty,No_OF_Hours,";
        //        str += " No_Of_Operator,Eff,EntryDt,Style,[Learning Curve],DTTM,Username)";

        //        str += " values('" + Plandate + "','" + CompCode + "','" + Key_Number + "',0,0,'" + Descr + "','" + Line + "','" + PlanQty + "',";
        //        str += " '" + No_OF_Hours + "','" + No_Of_Operator + "','" + Eff + "',Getdate(),'" + StyleId + "',NULL,getdate(),'" + Username + "')";
        //        str += " end";

        //        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        //    }
        //}


        return ret;
    }
    public static void DataManipulate(CCommon[] Maindata, string Username)
    {
        string str = "";
        foreach (CCommon Mainrow in Maindata.ToList())
        {
            if (Mainrow.CellData.Trim() == "")
            {
                str = " Delete  Ol_ProdPlan_GIMS_Test ";
                str += " where Plandate='" + Mainrow.Plandate + "' and Compcode='" + Mainrow.CompCode + "' and";
                str += " [Line]='" + Mainrow.Line + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                continue;
            }

            string[] ArrMain = Mainrow.CellData.Split('@');
            string[] ArrData;


            str = " Delete  Ol_ProdPlan_GIMS_Test ";
            str += " where Plandate='" + Mainrow.Plandate + "' and Compcode='" + Mainrow.CompCode + "' and";
            str += " [Line]='" + Mainrow.Line + "' ";

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            for (int i = 0; i < ArrMain.Length; i++)
            {

                ArrData = ArrMain[i].Split('~');


                string Plandate = Mainrow.Plandate;
                string CompCode = Mainrow.CompCode;
                string Key_Number = ArrData[3];
                string Descr = ArrData[12];
                string Line = Mainrow.Line;
                string PlanQty = ArrData[0];
                string No_OF_Hours = ArrData[4];
                string No_Of_Operator = ArrData[5];
                string Eff = ArrData[8];
                string StyleId = ArrData[11];




                str = " insert into Ol_ProdPlan_GIMS_Test (Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty,No_OF_Hours,";
                str += " No_Of_Operator,Eff,EntryDt,Style,[Learning Curve],DTTM,Username)";

                str += " values('" + Plandate + "','" + CompCode + "','" + Key_Number + "',0,0,'" + Descr + "','" + Line + "','" + PlanQty + "',";
                str += " '" + No_OF_Hours + "','" + No_Of_Operator + "','" + Eff + "',Getdate(),'" + StyleId + "',NULL,getdate(),'" + Username + "')";


                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            }

        }
    }
    #endregion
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

        public string CompCode { get; set; }
        public string Line { get; set; }
        public string Plandate { get; set; }
        public string SMV { get; set; }
        public string PerHourCOst { get; set; }
        //public string NewCompcode { get; set; }
        //public string NewLineNo { get; set; }
        //public string NewPlanDate { get; set; }

        public string CellData { get; set; }
        // public string NewCellData { get; set; }


    }
    #endregion
    #region Bind PopUpCompcode
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static CCommon[] BindCompCode()
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = "Select compcode from [lineNo] where  Process='Sewing' and isnull(compcode,'')<>'' group by compcode";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon CmpCode = new CCommon();
            CmpCode.DataId = dtrow["compcode"].ToString();
            CmpCode.DataValue = dtrow["compcode"].ToString();

            details.Add(CmpCode);
        }

        return details.ToArray();
    }

    #endregion
    #region Bind PopUp StyleKey
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle()
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = "";

        str = " Select Id DataId,StyleNo DataValue from  Style where id in(";
        str += " select Distinct EOD.STYLE  from STYLE_SIZE_DELIVERY SSD";
        str += " Left Join Export_Order_Detail EOD on SSD.EDP_NUMBER=EOD.EDP_NUMBER";
        str += " Where SSD.[STATUS]='Un Shipped'";
        str += " ) Order By 2";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataId = dtrow["DataId"].ToString();
            StKey.DataValue = dtrow["DataValue"].ToString();
            details.Add(StKey);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind Description
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDescript(string Style)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = "Select distinct DESCRIPTION from Export_Order_Detail where  STYLE = '" + Style + "'  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataId = dtrow["DESCRIPTION"].ToString();
            StKey.DataValue = dtrow["DESCRIPTION"].ToString();
            details.Add(StKey);
        }

        return details.ToArray();
    }

    #endregion
    #region Bind Key_Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKey_Number(string Style, string Compcode)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = "Select distinct EOD.Key_number,EOD.SMV from Export_Order_Detail  EOD";
        str += " Left Join Export_Order EO On EOD.Key_Number=EO.Key_Number ";
        str += " where  EOD.STYLE = '" + Style + "' and EO.Job_Buyer='B' and EO.ShippedStatus = 0 ";

        string str1 = "pads..OperatorCost '" + Compcode + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        DataTable dt1 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.PerHourCOst = dt1.Rows[0]["PerHourCOst"].ToString();
            StKey.DataId = dtrow["Key_number"].ToString();
            StKey.DataValue = dtrow["Key_number"].ToString();
            StKey.SMV = dtrow["SMV"].ToString();
            details.Add(StKey);
        }

        return details.ToArray();
    }

    #endregion
    #region Bind PopUp Line No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindLineNo(string Compcode)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = "Select [lineNo] DataId,[lineNo] DataValue from [lineNo] where  Process='Sewing' and isnull(compcode,'')='"+ Compcode + "' group by [lineNo]";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StLIne = new CCommon();
            StLIne.DataId = dtrow["DataId"].ToString();
            StLIne.DataValue = dtrow["DataValue"].ToString();
            details.Add(StLIne);
        }

        return details.ToArray();
    }

    #endregion
    #region Bind PopUp Learning Curve
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindLearningCurve()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = "Select Distinct LC_ID DataId,LCDescription DataValue from LearningCurve Order by LCDescription";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StLIne = new CCommon();
            StLIne.DataId = dtrow["DataId"].ToString();
            StLIne.DataValue = dtrow["DataValue"].ToString();
            details.Add(StLIne);
        }

        return details.ToArray();
    }

    #endregion
    #region Save Edit Plan Detail
    [WebMethod]
    public static string SaveEditDetail(string Premises, string Style, string KeyNumber, string Desc, string LineNo, string FDate, string TDate
        , string PlanQty, string Hour, string OP, string Eff, string Username, int SaveType, string LearningCurve, int WholeLine)
    {
        int ret = 0;
        string str = "";

        var FromDate = Convert.ToDateTime(FDate);
        var ToDate = Convert.ToDateTime(TDate);

        if (SaveType == 2)
        {
            str = " Ol_SPSaveLinePlanLear_Curve '" + KeyNumber + "','" + Premises + "','" + LearningCurve + "','" + Hour + "','" + OP + "','" + LineNo + "',";
            str += "'" + FDate + "','" + PlanQty + "','" + Style + "','" + Username + "'";
            //  ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        }
        else
        {
            if (SaveType == 0)
            {

                while (FromDate <= ToDate)
                {
                    if (WholeLine == 1)
                    {
                        str = " Update Ol_ProdPlan_GIMS_Test set PlanQty='" + PlanQty + "',No_OF_Hours='" + Hour + "',No_Of_Operator='" + OP + "',Eff='" + Eff + "'";
                        str += " Where  CompCode='" + Premises + "' and [Line]='" + LineNo + "'";
                    }
                    else
                    {
                        str = " Update Ol_ProdPlan_GIMS_Test set PlanQty='" + PlanQty + "',No_OF_Hours='" + Hour + "',No_Of_Operator='" + OP + "',Eff='" + Eff + "'";
                        str += " Where Plandate='" + FromDate.ToString("dd-MMM-yyyy") + "' and CompCode='" + Premises + "' and [Line]='" + LineNo + "'";
                    }
                    ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                    FromDate = FromDate.AddDays(1);
                }
            }

            if (SaveType == 1)
            {
                while (FromDate <= ToDate)
                {
                    str = "insert into Ol_ProdPlan_GIMS_Test (Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty,No_OF_Hours,";
                    str += "No_Of_Operator,Eff,EntryDt,Style,[Learning Curve],DTTM,Username)";

                    str += " values('" + FromDate.ToString("dd-MMM-yyyy") + "','" + Premises + "','" + KeyNumber + "',0,0,'" + Desc + "','" + LineNo + "','" + PlanQty + "',";
                    str += "'" + Hour + "','" + OP + "','" + Eff + "',Getdate(),'" + Style + "','" + LearningCurve + "',getdate(),'" + Username + "')";

                    ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                    FromDate = FromDate.AddDays(1);
                }
            }

        }
        return ret.ToString();
    }
    #endregion
    #region Validate Ordered  Qty
    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ValidateOrderQty(float PlanQty, string KeyNumber, string Compcode, string LineNo, string Style,
        string FDate, string TDate, string Mode, string LearningCurve)
    {

        DataTable dt = new DataTable();
        string RetMsg = "";
        string str = "";

        str = "Sp_OL_PlanQtyValidate_test '" + Mode + "','" + KeyNumber + "','" + Style + "','" + LineNo + "','" + PlanQty + "'";
        str += ",'" + FDate + "','" + TDate + "','" + Compcode + "','" + LearningCurve + "'";

        RetMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        return RetMsg;

    }
    #endregion
    #region Get Eff from Learning Curve
    [WebMethod]
    // [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetEff_LearningCurve(string Key_Number, string Compcode, string LineNo, string StyleId, string NewStatDate, float SMV, int CurrDays)
    {

        DataTable dt = new DataTable();
        string PeakQty = "0", Eff = "0";
        string str = "";
        // str = "Select max(PlanQty) PeakQty,MAX(Eff) Eff from Ol_ProdPlan_GIMS  ";
        //str += " where  Key_Number='" + Key_Number + "' ";//and Style='" + StyleId + "'";

        str = "OL_GetStyleRunningDays '" + NewStatDate + "','" + Compcode + "','" + LineNo + "','" + Key_Number + "','" + SMV + "','" + CurrDays + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            // PeakQty = dt.Rows[0]["Eff"].ToString();
            Eff = dt.Rows[0]["Eff"].ToString();
        }
        return Eff;
    }

    #endregion
    #region Bind Mini strip
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindMinistrip(string FDate, string TDate, string Compcode, string Style, string Line, string ColourCode)
    {
        DataSet dt = new DataSet();

        string str = "Sp_LinePlanStyleWise '" + FDate + "','" + TDate + "','" + Compcode + "','" + Style + "','" + Line + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        StringBuilder tbl = new StringBuilder();

        tbl.Append("<thead >");
        tbl.Append("<tr style='display:none'>");

        tbl.Append("<th colspan='2' ></th>");
        foreach (DataRow Row in dt.Tables[1].Rows)
        {
            tbl.Append("<th colspan='" + Row["colspn"] + "' style='text-align:center' >" + Row["Mnth"] + "</th>");
        }

        tbl.Append("</tr>");

        tbl.Append("<tr id='TRHeading2' DisplayData>");
        for (int i = 1; i < dt.Tables[0].Columns.Count - 2; i++)
        {

            string[] Header = dt.Tables[0].Columns[i].ToString().Split(',');
            if (i == 1)
                tbl.Append("<th colspan='2' ></th>");
            else
                tbl.Append("<th id='headPlanDate1-" + i + "' data-tooltip='" + Convert.ToDateTime(Header[0]).ToString("dd-MMM-yyyy") + "'  style='text-align:center'>" + Convert.ToDateTime(Header[0]).Day.ToString() + "</th>");
        }
        tbl.Append("</tr>");
        tbl.Append("</thead>");

        tbl.Append("<tbody>");

        string compcode = "", style = "", StyleCss = "", borderT = "";
        int rowid = 0;

        StringBuilder TrPlanQty = new StringBuilder();
        StringBuilder TrHour = new StringBuilder();
        StringBuilder TrOP = new StringBuilder();


        string rest = "onkeypress='return restrictInput(this, event,\"digitsOnly\",0);'";

        foreach (DataRow dr in dt.Tables[0].Rows)
        {

            rowid++;

            if (rowid > 8)
                StyleCss = "tooltips";
            else
                StyleCss = "tooltipsTop";

            tbl.Append("<tr>");
            borderT = "";
            style = "height:10px;";
            try
            {
                for (int c = 0; c < dt.Tables[0].Columns.Count - 2; c++)
                {
                    string PlaKeyUp = "onKeyup='PlanChange(" + rowid + "," + c + ");'";
                    string HourKeyUp = "onKeyup='HourChange(" + rowid + "," + c + ");'";
                    string OpKeyUp = "onKeyup='OperatorChange(" + rowid + "," + c + ");'";


                    if (c == 0)
                    {
                        int CountRowSpan = 0;
                        if (compcode != dr[c].ToString())
                        {
                            compcode = dr[c].ToString();

                            DataView dv = dt.Tables[0].DefaultView;
                            dv.RowFilter = "Compcode='" + compcode + "'";
                            CountRowSpan = dv.ToTable().Rows.Count;
                            borderT = "borderT";
                        }

                        tbl.Append("<td id='tblMini1-" + rowid + "-" + c + "' class='trans " + borderT + "' data-tooltip='" + dr[c] + "' style='" + style + "min-width:60px;max-width:60px;'  rowspan='" + CountRowSpan + "'>" + dr[c] + "</td>");
                    }
                    else if (c == 1)
                    {
                        tbl.Append("<td id='tblMini1-" + rowid + "-" + c + "' class='" + borderT + "' data-tooltip='" + dr[c] + "'");
                        tbl.Append(" style='font-weight:bold;" + style + " width:25px'>" + dr[c] + "");
                        tbl.Append("<input type='hidden' id='HCompcodeNew-" + rowid + "-" + c + "' value='" + dr["UpCompCode"].ToString() + "' />");
                        tbl.Append("</td>");


                    }
                    else
                    {


                        string[] css = dr[c].ToString().Split('~');
                        string[] Header = dt.Tables[0].Columns[c].ColumnName.Split(',');

                        int Valid = 0;
                        string ExfactDate = "", PlanDate = "";
                        if (css.Length >= 13)
                        {
                            Valid = int.Parse(css[13]);
                            ExfactDate = css[14];
                            PlanDate = dt.Tables[0].Columns[c].ToString();
                        }

                        if (Header.Length == 1)
                        {

                            if (css.Length > 1)
                            {
                                if (Valid == 1)
                                {
                                    if (ExfactDate != "")
                                    {
                                        if (Convert.ToDateTime(ExfactDate) < Convert.ToDateTime(PlanDate))
                                        {
                                            var OutDateCss = "style='text-decoration: line-through;'";

                                            tbl.Append("<td id='tblMini1-" + rowid + "-" + c + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                            tbl.Append(" style='text-align:right;min-width:25px;background-color:" + ColourCode + ";" + style + "'>");

                                            tbl.Append("  <span class='" + StyleCss + "' " + OutDateCss + "  id='dragtarget" + rowid + "-" + c + "'>" + css[0] + "   </span> ");
                                            tbl.Append(" </td>");


                                            TrHour.Append("<td><input type='text' id='TblHour1-" + rowid + "-" + c + "' value=" + css[4] + " class='TxtSmall' " + rest + HourKeyUp + "></td>");
                                            TrOP.Append("<td><input type='text' id='TblOP1-" + rowid + "-" + c + "' value=" + css[5] + " class='TxtSmall' " + rest + OpKeyUp + "></td>");


                                        }

                                        else
                                        {
                                            tbl.Append("<td id='tblMini1-" + rowid + "-" + c + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                            tbl.Append(" style='text-align:right;min-width:25px;background-color:" + ColourCode + ";" + style + "'>");

                                            tbl.Append("  <span class='" + StyleCss + "'  id='dragtarget" + rowid + "-" + c + "'>" + css[0] + "</span> ");
                                            tbl.Append(" </td>");

                                            if (css.Length > 1)
                                            {
                                                TrHour.Append("<td>  <input type='text' id='TblHour1-" + rowid + "-" + c + "' value=" + css[4] + " class='TxtSmall' " + rest + HourKeyUp + "></td>");
                                                TrOP.Append("<td>  <input type='text' id='TblOP1-" + rowid + "-" + c + "' value=" + css[5] + " class='TxtSmall' " + rest + OpKeyUp + "></td>");
                                            }
                                            else
                                            {
                                                TrHour.Append("<td>  <input type='text' id='TblHour1-" + rowid + "-" + c + "' value='0' class='TxtSmall' " + rest + HourKeyUp + "></td>");
                                                TrOP.Append("<td>  <input type='text' id='TblOP1-" + rowid + "-" + c + "' value='0' class='TxtSmall' " + rest + OpKeyUp + "></td>");

                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    tbl.Append("<td id='tblMini1-" + rowid + "-" + c + "' data-tooltip='" + dr[c].ToString() + "' class='special " + borderT + " " + css[10] + "'");
                                    tbl.Append(" style='text-align:right;min-width:25px;background-color:" + ColourCode + ";" + style + "'>");

                                    tbl.Append("  <span   class='" + StyleCss + "'  id='dragtarget" + rowid + "-" + c + "'>" + css[0] + "   </span> ");
                                    tbl.Append(" </td>");

                                    if (css.Length > 1)
                                    {
                                        TrHour.Append("<td>  <input type='text' id='TblHour1-" + rowid + "-" + c + "' value=" + css[4] + " class='TxtSmall' " + rest + HourKeyUp + "></td>");
                                        TrOP.Append("<td>  <input type='text' id='TblOP1-" + rowid + "-" + c + "' value=" + css[5] + " class='TxtSmall' " + rest + OpKeyUp + "></td>");
                                    }
                                    else
                                    {
                                        TrHour.Append("<td>  <input type='text' id='TblHour1-" + rowid + "-" + c + "' value='0' class='TxtSmall' " + rest + HourKeyUp + "></td>");
                                        TrOP.Append("<td>  <input type='text' id='TblOP1-" + rowid + "-" + c + "' value='0' class='TxtSmall' " + rest + OpKeyUp + "></td>");
                                    }
                                }
                            }
                            else
                            {

                                tbl.Append("<td id='tblMini1-" + rowid + "-" + c + "' data-tooltip='' class='special " + borderT + "'  onmouseover='AddTooltip(event," + rowid + "," + c + ")' ");
                                tbl.Append(" style='text-align:right;min-width:25px;" + style + "' >  ");
                                tbl.Append(" <span   id='dragtarget" + rowid + "-" + c + "'> " + dr[c].ToString() + " </span> </td>");

                                if (css.Length > 1)
                                {
                                    TrHour.Append("<td>  <input type='text' id='TblHour1-" + rowid + "-" + c + "' value=" + css[4] + " class='TxtSmall' " + rest + HourKeyUp + "></td>");
                                    TrOP.Append("<td>  <input type='text' id='TblOP1-" + rowid + "-" + c + "' value=" + css[5] + " class='TxtSmall' " + rest + OpKeyUp + "></td>");
                                }
                                else
                                {
                                    TrHour.Append("<td>  <input type='text' id='TblHour1-" + rowid + "-" + c + "' value='0' class='TxtSmall' " + rest + HourKeyUp + "></td>");
                                    TrOP.Append("<td>  <input type='text' id='TblOP1-" + rowid + "-" + c + "' value='0' class='TxtSmall' " + rest + OpKeyUp + "></td>");
                                }
                            }
                        }
                        else if (rowid == 1)
                        {
                            tbl.Append("<td  id='tblMini1-" + rowid + "-" + c + "' class='trans " + borderT + "' data-tooltip='Holiday' style='width:30px'  rowspan='" + dt.Tables[0].Rows.Count + "'>Holiday</td>");

                            // TrPlanQty.Append("<td> </td>");
                            TrHour.Append("<td> </td>");
                            TrOP.Append("<td> </td>");
                        }
                    }
                }
                tbl.Append("</tr>");

                //  tbl.Append("<tr><td colspan='2'><b>Plan Qty </b></td>" + TrPlanQty.ToString() + "</tr>");
                tbl.Append("<tr><td colspan='2'><b>Hour </b></td>" + TrHour.ToString() + "</tr>");
                tbl.Append("<tr><td colspan='2'><b>Operator</b> </td>" + TrOP.ToString() + "</tr>");

            }
            catch
            {

            }
        }

        tbl.Append("</tbody>");
        return tbl.ToString();
    }
    #endregion
    #region Data Compare Saving
    [WebMethod]
    public static int DataApplied(string TableString)
    {
        int Ret = 0;
        var ArrRow = TableString.Split('@');

        for (int r = 0; r < ArrRow.Length; r++)
        {
            try
            {
                if (ArrRow[r] != "")
                {
                    var ArrCols = ArrRow[r].Split('~');

                    string Compcode = ArrCols[0];
                    string PlanDate = ArrCols[1];
                    string LineNo = ArrCols[2];
                    string StyleId = ArrCols[3];
                    string PlanQty = ArrCols[4];
                    string Hour = ArrCols[5];
                    string Opr = ArrCols[6];

                    if (PlanQty.Trim() != "" && PlanQty.Trim() != "0")
                    {
                        string str = " Update  Ol_ProdPlan_GIMS_Test  set ";
                        str += "  PlanQty='" + PlanQty + "' , No_OF_Hours='" + Hour + "' , No_Of_Operator='" + Opr + "'";

                        str += " where Plandate='" + PlanDate + "' and Compcode='" + Compcode + "' and";
                        str += " [Line]='" + LineNo + "' and Style='" + StyleId + "'";

                        Ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                    }
                }
            }
            catch { }

        }

        return Ret;

    }
    #endregion
    #region Compare Dates
    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int CompareDates(string ExfactDate, string PlanDate, int Days, int Type)
    {
        int Valid = 1;
        DateTime ExfactDateNew = Convert.ToDateTime(ExfactDate);
        DateTime PlanDateNew = Convert.ToDateTime(PlanDate);

        if (Type == 0)
        {
            DateTime FinExfactDate = ExfactDateNew.AddDays(-Days);
            if (FinExfactDate < PlanDateNew)
            {
                Valid = 0;
            }

        }
        else if (Type == 1)
        {

            DateTime FinExfactDate = ExfactDateNew.AddDays(-Days);
            int daysDiff = ((TimeSpan)(FinExfactDate - PlanDateNew)).Days;

            if (daysDiff <= 3 && daysDiff >= 0)
            {
                Valid = 0;
            }

        }


        return Valid;
    }

    #endregion
}