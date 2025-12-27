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

public partial class Production_Report_LinePlan_LinePlanEditUnitWise : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Username = Session["LoginName"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Username + "');", true);

    }
    #region Bind Main Grid

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindData(string FromDate, string Premises)
    {
        DataSet dt = new DataSet();
        string str = "[Sp_LinePlan_FRStyle_GIMS_UnitWise] '" + FromDate + "','" + Premises + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        string tbl = string.Empty;
        ///////////////////
        #region Begin Bind Header




        tbl += "<thead id='Head2'>";
        tbl += "<tr>";
        for (int i = 2; i < dt.Tables[0].Columns.Count - 3; i++)
        {

            string[] Header = dt.Tables[0].Columns[i].ToString().Split(',');
            if (i == 2)
                tbl += "<th colspan=3 ></th>";

            else if (Header.Contains("Holiday"))
            {
                tbl += "<th style='width:36px' colspan=2>" + Header[0].ToString() + "</th>";
            }
            else
            {
                //tbl += "<th style='min-width: 25px;' colspan=2>" + Header[0].ToString() + "</th>";
                tbl += "<th style='min-width: 25px;text-align:center' colspan=4><label id='LblPlanDate-" + i + "'>" + Header[0].ToString() + "</label></th>";
            }
        }
        tbl += "</tr>";


        //tbl += "<thead id='Head3'>";
        tbl += "<tr>";

        for (int i = 0; i <= dt.Tables[0].Columns.Count - 4; i++)
        {
            string[] Header = dt.Tables[0].Columns[i].ToString().Split(',');

            if (i < 3)
            {
                tbl += "<th style='min-width: 25px;'>" + Header[0].ToString() + "</th>";
            }
            else
            {
                tbl += "<th style='min-width: 25px;'>OP</th>";
                tbl += "<th style='min-width: 25px;'>Plan Qty</th>";
                tbl += "<th style='min-width: 25px;'>Eff</th>";
                tbl += "<th style='min-width: 25px;'>Hour</th>";

            }

        }
        tbl += "</tr></thead>";

        #endregion


        tbl += "<tbody>";

        string compcode = "", style = "", StyleCss = "", borderT = "";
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

                        borderT = "borderT";
                    }
                    tbl += "<td id='tbl-" + rowid + "-" + c + "' class='trans " + borderT + "' data-tooltip=" + dr[c] + " style='" + style + "'  rowspan=" + CountRowSpan + ">" + dr[c] + "</td>";
                }
                else if (c == 1)
                    tbl += "<td id='tbl-" + rowid + "-" + c + "' class='" + borderT + "' data-tooltip=" + dr[c] + "  style='font-weight:bold;" + style + "'>" + dr[c] + "</td>";
                else
                {
                    string[] css = dr[c].ToString().Split('~');
                    string FilterData = (c.ToString() + "$" + dr["FilterData"].ToString());
                    string[] Header = dt.Tables[0].Columns[c].ColumnName.Split(',');

                    if (Header.Length == 1)
                    {

                        if (css.Length > 1)
                        {

                            var Opvalue = (css[5] == "0" ? "" : css[5]);
                            var PlanQtyvalue = (css[0] == "0" ? "" : css[0]);
                            var Effvalue = (css[11] == "0" ? "" : css[11]);
                            var HourValue = (css[4] == "0" ? "" : css[4]);

                            tbl += "<td id='tbl-" + rowid + "-" + c + "'  class='special " + borderT + "' >";
                            tbl += "  <input type='hidden' id='HEffectedOP-" + rowid + "-" + c + "' value='0' /> ";

                            tbl += "  <input type='text' id='TxtOP-" + rowid + "-" + c + "' value='" + Opvalue + "' class='CsmallCss' onkeypress='return restrictInput(this, event,  integerOnly,3);' title=" + FilterData + " /> ";
                            tbl += " </td>";

                            tbl += "<td id='tbl-" + rowid + "-" + c + "'  class='special " + borderT + "' >";
                            tbl += "  <input type='text' id='TxtQty-" + rowid + "-" + c + "' value='" + PlanQtyvalue + "' class='CsmallQtyCss' onkeypress='return restrictInput(this, event,  integerOnly,3);'/> ";
                            tbl += " </td>";

                            tbl += "<td id='tbl-" + rowid + "-" + c + "'  class='special " + borderT + "' >";
                            tbl += "  <input type='text' id='TxtEff-" + rowid + "-" + c + "' value='" + Effvalue + "' class='CsmallCss' onkeypress='return restrictInput(this, event,  integerOnly,3);'/> ";
                            tbl += " </td>";

                            tbl += "<td id='tbl-" + rowid + "-" + c + "'  class='special " + borderT + "' >";
                            tbl += "  <input type='text' id='TxtHour-" + rowid + "-" + c + "' value='" + HourValue + "' class='CsmallCss' onkeypress='return restrictInput(this, event,  integerOnly,3);'/> ";
                            tbl += " </td>";


                        }
                        else if (Header[0] == "StyleNO")
                        {
                            tbl += "<td id='tbl-" + rowid + "-" + c + "' data-tooltip='' class='special " + borderT + "'  onmouseover='AddTooltip(event," + rowid + "," + c + ")' ";
                            tbl += " onclick='CellClick(" + rowid + "," + c + ",event)' ";

                            tbl += " style='text-align:Left;min-width:25px;" + style + "' ondrop='drop(event,\"tbl-" + rowid + "-" + c + "\")' ondragover='allowDrop(event)'  >  ";
                            tbl += " <span style='Font-size:10px;'> " + dr[c].ToString() + " </span> </td>";
                        }
                        else
                        {

                            tbl += "<td id='tbl-" + rowid + "-" + c + "'  class='special " + borderT + "' >";
                            tbl += "  <input type='text' id='TxtOP-" + rowid + "-" + c + "' value='' class='CsmallCss' onkeypress='return restrictInput(this, event,  integerOnly,3);' title=" + FilterData + " /> ";
                            tbl += "  <input type='hidden' id='HEffectedOP-" + rowid + "-" + c + "' value='0' /> ";
                            tbl += " </td>";

                            tbl += "<td id='tbl-" + rowid + "-" + c + "'  class='special " + borderT + "' >";
                            tbl += "  <input type='text' id='TxtQty-" + rowid + "-" + c + "' value='' class='CsmallQtyCss' onkeypress='return restrictInput(this, event,  integerOnly,3);'/> ";
                            tbl += " </td>";

                            tbl += "<td id='tbl-" + rowid + "-" + c + "'  class='special " + borderT + "' >";
                            tbl += "  <input type='text' id='TxtEff-" + rowid + "-" + c + "' value='' class='CsmallCss' onkeypress='return restrictInput(this, event,  integerOnly,3);'/> ";
                            tbl += " </td>";

                            tbl += "<td id='tbl-" + rowid + "-" + c + "'  class='special " + borderT + "' >";
                            tbl += "  <input type='text' id='TxtHour-" + rowid + "-" + c + "' value='' class='CsmallCss' onkeypress='return restrictInput(this, event,  integerOnly,3);'/> ";
                            tbl += " </td>";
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
    #region Save GridData
    [WebMethod]
    public static string SaveRecord(GridMaindata[] GridMaindata, string Username)
    {
        string StrQry = "", str = "";
        int ret = 0;
        foreach (GridMaindata Mainrow in GridMaindata.ToList())
        {
            StrQry = " insert into Ol_ProdPlan_GIMS_Log(Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty";
            StrQry += "  ,No_OF_Hours,No_Of_Operator,Eff,EntryDt,Style,[Learning Curve],DTTM,Username)";
            StrQry += " Select Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty,No_OF_Hours,No_Of_Operator";
            StrQry += " ,Eff,EntryDt,Style,[Learning Curve] Curve,Getdate(),'" + Username + "'  from Ol_ProdPlan_GIMS";
            StrQry += " where planDate='" + Mainrow.PlanDate + "' and Compcode='" + Mainrow.CompCode + "'";
            StrQry += "  and Key_number='" + Mainrow.Key_number + "' and Style='" + Mainrow.StyleId + "'  and [Line]='" + Mainrow.Line + "'";


            if (float.Parse((Mainrow.PlanQty.Trim() == "" ? "0" : Mainrow.PlanQty)) != 0)
            {
            
                StrQry += " if not exists( Select Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty,No_OF_Hours,No_Of_Operator";
                StrQry += " ,Eff,EntryDt,Style,[Learning Curve] Curve,Getdate(),'" + Username + "'  from Ol_ProdPlan_GIMS";
                StrQry += " where planDate='" + Mainrow.PlanDate + "' and Compcode='" + Mainrow.CompCode + "'";
                StrQry += "  and Key_number='" + Mainrow.Key_number + "' and Style='" + Mainrow.StyleId + "'  and [Line]='" + Mainrow.Line + "') ";
                StrQry += " Begin";

                StrQry += " insert into Ol_ProdPlan_GIMS(Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty";
                StrQry += "  ,No_OF_Hours,No_Of_Operator,Eff,EntryDt,Style,[Learning Curve],DTTM,Username)";

                StrQry += " values( '" + Mainrow.PlanDate + "','" + Mainrow.CompCode + "','" + Mainrow.Key_number + "',0,0, ";
                StrQry += "(Select top 1 [DESCRIPTION] from Export_Order_Detail where KEY_NUMBER='" + Mainrow.Key_number + "' and Style='" + Mainrow.StyleId + "'),";

                StrQry += " '" + Mainrow.Line + "','" + Mainrow.PlanQty + "','" + Mainrow.Hour + "','" + Mainrow.OP + "','" + Mainrow.Eff + "',";
                StrQry += "Getdate(),'" + Mainrow.StyleId + "',NULL,Getdate(),'" + Username + "')";

                StrQry += " End Else Begin";
                StrQry += " Update Ol_ProdPlan_GIMS set No_Of_Operator='" + Mainrow.OP + "',PlanQty='" + Mainrow.PlanQty + "' ";
                StrQry += ",Eff='" + Mainrow.Eff + "',No_OF_Hours='" + Mainrow.Hour + "',Username='" + Username + "',DTTM=getdate()";
                StrQry += " where planDate='" + Mainrow.PlanDate + "' and Compcode='" + Mainrow.CompCode + "'";
                StrQry += "  and Key_number='" + Mainrow.Key_number + "' and Style='" + Mainrow.StyleId + "'  and [Line]='" + Mainrow.Line + "'";
                StrQry += " End ";

            
            }
            else
            {

                StrQry += " Delete Ol_ProdPlan_GIMS";
                StrQry += " where planDate='" + Mainrow.PlanDate + "' and Compcode='" + Mainrow.CompCode + "'";
                StrQry += "  and Key_number='" + Mainrow.Key_number + "' and Style='" + Mainrow.StyleId + "'  and [Line]='" + Mainrow.Line + "'";

            }

            StrQry += " insert into Ol_ProdPlan_GIMS_Log(Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty";
            StrQry += "  ,No_OF_Hours,No_Of_Operator,Eff,EntryDt,Style,[Learning Curve],DTTM,Username)";
            StrQry += " Select Plandate,CompCode,Key_Number,ColorId,PrintId,Descr,Line,PlanQty,No_OF_Hours,No_Of_Operator";
            StrQry += " ,Eff,EntryDt,Style,[Learning Curve] Curve,Getdate(),'" + Username + "'  from Ol_ProdPlan_GIMS";
            StrQry += " where planDate='" + Mainrow.PlanDate + "' and Compcode='" + Mainrow.CompCode + "'";
            StrQry += "  and Key_number='" + Mainrow.Key_number + "' and Style='" + Mainrow.StyleId + "'  and [Line]='" + Mainrow.Line + "'";

            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrQry);
        }

        return ret.ToString();
    }

    public class GridMaindata
    {
        public string PlanDate { get; set; }
        public string CompCode { get; set; }
        public string Line { get; set; }
        public string Key_number { get; set; }
        public string StyleId { get; set; }
        public string OP { get; set; }
        public string PlanQty { get; set; }
        public string Eff { get; set; }
        public string Hour { get; set; }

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
    }
    #endregion

}