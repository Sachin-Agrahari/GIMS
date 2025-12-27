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

public partial class LinePlanEdit : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string Style = "0";
        string Key_no = Request.QueryString["KeyNumber"].ToString();
        //string Key_no = "15-9469";

        if (Request.QueryString["Style"] != null)
        {
            Style = Request.QueryString["Style"].ToString();
        }
        string Compcode = Request.QueryString["Compcode"] != null ? Request.QueryString["Compcode"].ToString() : "";
        string Date = Request.QueryString["Date"] != null ? Request.QueryString["Date"].ToString() : "0";
        string Line = Request.QueryString["Line"] != null ? Request.QueryString["Line"].ToString() : "";

        if (!IsPostBack)
        {
            string str = "Sp_PlanTransfer_Temp '" + Key_no + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Key_no + "','" + Compcode + "','" + Date + "','" + Line + "','" + Style + "');", true);
    }
    #endregion


    #region Bind Main Grid
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindData(string KeyNO, string Style)
    {
        DataSet dt = new DataSet();
        //string str = "Sp_LinePlan_FRStyle_GIMS '" + KeyNO + "','','" + Style + "'";
        string str = "Sp_LinePlan_FRStyle_GIMS '" + KeyNO + "','',0";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        if (dt.Tables.Count < 3)
            return "0";

        DateTime NewExfactDate = Convert.ToDateTime(dt.Tables[2].Rows[0]["MaxExFactoryDate"]);

        //string tbl = string.Empty;
        StringBuilder tbl = new StringBuilder();
        tbl.Append(" <thead>");
        tbl.Append("<th></th>");
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            tbl.Append("<th colspan=" + (int.Parse(dt.Tables[1].Rows[i][1].ToString()) * 4) + ">" + dt.Tables[1].Rows[i][0].ToString() + "</th>");
        }
       tbl.Append("</thead>");

       tbl.Append("<thead>");
       tbl.Append("<th style='Width:90px;min-width:90px; max-width:100px' nowrap>Plan Date</th>");
        int MainCol = 1;
        string Style_Split1 = "";
        int Col = 1;

        for (int c = 1; c < dt.Tables[0].Columns.Count; c = c + 9)
        {

            string str_Line = dt.Tables[0].Columns[c].ColumnName;
            int LineIndex = str_Line.IndexOf("-");
            string Compcode = str_Line.Substring(0, LineIndex);
            str_Line = str_Line.Substring(LineIndex + 1, (str_Line.Length - LineIndex) - 1);

            string LineName = str_Line;

            //            string QtyColumn = "Convert( [Q" + dt.Tables[0].Columns[c].ColumnName.ToString() + "], 'System.Int32') ";
            string QtyColumn = "Q" + dt.Tables[0].Columns[c].ColumnName.ToString() + "";



            int iResult = dt.Tables[0].AsEnumerable().Sum(x => Convert.ToInt32((x[QtyColumn] == System.DBNull.Value ? 0 : x[QtyColumn])));

            string ActColumn = "K" + dt.Tables[0].Columns[c].ColumnName.ToString() + "";

            int ActualQty = dt.Tables[0].AsEnumerable().Sum(x => Convert.ToInt32((x[ActColumn] == System.DBNull.Value ? "0" : x[ActColumn].ToString().Split('*')[1] )));

            str_Line += " - " + iResult.ToString() + " (" + ActualQty.ToString() + ")";
            //  str_Line += " (" + dt.Tables[0].Compute("Sum(" + QtyColumn + ")", "" + QtyColumn + " <> '' ").ToString() + ")";

            if (Style_Split1 == "")
            {
                Style_Split1 = dt.Tables[0].Rows[0][c].ToString();
                int ColorIndex = dt.Tables[0].Rows[0][c].ToString().IndexOf(",");
                try
                {
                    Style_Split1 = Style_Split1.Substring(0, ColorIndex);
                }
                catch { }
            }

           tbl.Append("<th colspan=2>" + str_Line + " <br/> <img src ='../../../images/Row_Add.png' id='ImgAddLinewiseLine" + c + "' value='Add' width='12px' onclick='AddLinewiseLine(\"" + Compcode + "\",\"" + LineName + "\",\"" + Style_Split1 + "\"," + Col + ");' title='Add  Plan date'></img>&nbsp;&nbsp;<img src ='/images/Row_Delete.png' id='ImgDelLinewiseLine" + MainCol + "' value='Add' width='14px' onclick='DeleteLinewiseLine(" + Col + ");' title='Delete record'></img>&nbsp;&nbsp;<img src ='/images/Row_refresh.png' id='ImgRefreshLinewiseLine" + MainCol + "' value='Add' width='14px' onclick='RefreshCurrCol(" + MainCol + ");' title='Refresh changed data'></img>&nbsp;&nbsp;<img src ='/images/UpDateICon.png' id='ImgUpdateLine" + MainCol + "' value='Add' width='14px' onclick='UpdateRecordFR(\"" + Compcode + "\",\"" + LineName + "\",\"" + Style_Split1 + "\"," + MainCol + ");' title='Update Record'></img></th>");
            Col++;
           tbl.Append("<th > OP. <br/><img src ='../../../images/down.png' id='ImgChkPlan" + Col + "' value='Add' width='12px' height='14px' onclick='ChangePlan(this," + MainCol + "," + Col + ");' title='Copy to first entered value to all below fields'></img></th>");
            Col++;
           tbl.Append("<th > Hours/Eff % <br/><img src ='../../../images/down.png' id='ImgChkHour" + Col + "' value='Add' width='12px' height='14px' onclick='ChangeHour(this," + MainCol + "," + Col + ");' title='Copy to first entered value to all below fields'></img></th>");
            Col++;


            MainCol += 2;
        }
       tbl.Append("</thead>");

        int row = 1;

        string strdt = "Select DDate from (Select  ROW_NUMBER() over(ORder by DDATE Desc) row,DDate from DaysList where Holiday = 0 and DDate <= GETDATE() ) r where row = 5";
        DateTime CDate = Convert.ToDateTime(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strdt).ToString());

        foreach (DataRow dr in dt.Tables[0].Rows)
        {
            Col = 1;
           tbl.Append("<tr>");

            int daysDiff = ((TimeSpan)(NewExfactDate - Convert.ToDateTime(dr[0]))).Days;
            var OutDateCss = "";
            if (daysDiff <= 3 && daysDiff >= 0)
            {
                OutDateCss = " CAbouttoReach";
            }
            else if (NewExfactDate < Convert.ToDateTime(dr[0]))
            {
                OutDateCss = " CoutDated";
            }

           tbl.Append("<td style='text-align:left;padding-left:5px' > <label id='LblPlanDate" + row + "'  class='" + OutDateCss + "'>" + dr[0] + "</td>");

            DateTime Pdate = Convert.ToDateTime(dr[0].ToString());
            int dateChk = 0;
            if (Pdate >= CDate)
                dateChk = 1;

            for (int c = 1; c < dt.Tables[0].Columns.Count; c = c + 9)
            {


                string Style_Split = dr[c].ToString();
                int ColorIndex = dr[c].ToString().IndexOf(",");
                string styleNo = String.Empty;
                string ColorCode = String.Empty;
                string SplitEff = "";
                string SplitSMV = "";

                string effSMV = string.Empty;

                try
                {
                    styleNo = dr[c].ToString().Substring(0, ColorIndex);
                    ColorCode = dr[c].ToString().Substring(ColorIndex + 1, (dr[c].ToString().Length - styleNo.Length) - 1);

                    if (styleNo.Length < 10)
                        Style_Split = styleNo;
                    else
                        Style_Split = styleNo.Substring(0, 10);


                }
                catch { }

                try
                {
                    string[] EffSmv = dr[c + 8].ToString().Split('~');
                    SplitSMV = EffSmv[0];
                    SplitEff = EffSmv[1];
                }
                catch
                {

                }


                if (Style_Split == "" && ColorCode == "")
                {
                   tbl.Append("<td style='width:50px' class='HasTD' ></td>");
                   tbl.Append("<td style='width:40px' class='HasTD' ></td>");
                   tbl.Append("<td style='width:40px' class='HasTD' ></td>");
                   tbl.Append("<td style='width:40px' class='HasTD' ></td>");
                    Col += 3;
                }
                else
                {
                    string[] KeyQty = dr[c + 1].ToString().Split('*');
                   tbl.Append("<td style='background-color:" + ColorCode + ";text-align:left;padding-left:5px;width:50px' ><span onclick='OpenActPlanedReport(\"" + KeyQty[0] + "\", \""
                        + dr[c + 6] + "\", \"" + dr[c + 5] + "\");'><u>" + Style_Split + " </u><label id='lblDescript-" + row + "-" + Col + "'> " + KeyQty[3] + "</label></span></td>");


                    string DisableEnable = "";
                    if (KeyQty[1] != "0" && dateChk == 0)
                        DisableEnable = "disabled=disabled";

                   tbl.Append("<td style='background-color:" + ColorCode + ";text-align:left;padding-right:2px;min-width:65px'  >");
                    if (KeyQty[1] == "0")
                       tbl.Append("<span id='SPN" + row + "-" + Col + "' onclick='CallCurrTD(" + row + "," + Col + ");' class='hide'>X</span>");

                   tbl.Append("<input id='TextQty" + row + "-" + Col + "' type='text' class='mainQty' value=" + (dr[c + 7].ToString().Trim() == "1" ? "LS" : dr[c + 2]) + " data-tooltip='" + KeyQty[0] + "*" + KeyQty[2] + "*" + KeyQty[3] + "' title='Press L for LINE SETTING !' style='width: 30px; text-align: right' " + DisableEnable + " onchange='validateQtyKeyWise(this,\"" + KeyQty[0] + "\"," + row + "," + Col + ")' />&nbsp;&nbsp;");
                   tbl.Append("<span id='SpnOrdQty" + row + "-" + Col + "'>" + (KeyQty[1] == "0" ? "" : KeyQty[1]) + " </span></td>");

                    Col++;
                    DisableEnable = "";
                    if (KeyQty[1] != "0" && dr[c + 4].ToString() != "0" && dr[c + 4].ToString() != "" && dateChk == 0)
                        DisableEnable = "disabled=disabled";

                   tbl.Append("<td style='background-color:" + ColorCode + ";text-align:right;padding-right:5px;width:40px' > <input id='TxtOP" + row + "-" + Col + "' type='text' value='" + dr[c + 4] + "'  title='" + dr[c + 5] + "' style='width: 30px; text-align: right;' class='Operator" + Col + "'  onkeypress='return restrictInput(this, event, integerOnly);' " + DisableEnable + " onchange='ReplicateOperator(" + row + "," + Col + ",this.value);'/> </td>");
                    Col++;
                   tbl.Append("<td style='background-color:" + ColorCode + ";text-align:right;padding-right:5px;min-width:80px' >");

                    DisableEnable = "";
                    if (KeyQty[1] != "0" && dr[c + 3].ToString() != "0" && dr[c + 3].ToString() != "" && dateChk == 0)
                        DisableEnable = "disabled=disabled";

                   tbl.Append("<input id='TxtHR" + row + "-" + Col + "' type='text' value='" + dr[c + 3] + "'  title=" + dr[c + 6] + " style='width: 30px; text-align: right;' class='HourNo" + Col + "'  onkeypress='return restrictInput(this, event, integerOnly);' " + DisableEnable + " onchange='ReplicateHour(" + row + "," + Col + ",this.value);'/>");

                    DisableEnable = "";
                    if (KeyQty[1] != "0" && SplitEff != "0" && SplitEff != "" && dateChk == 0)
                        DisableEnable = "disabled=disabled";

                   tbl.Append("<input id='TxtEff" + row + "-" + Col + "' type='text' value='" + SplitEff + "'  title='" + SplitSMV + "' style='width: 30px; text-align: right;' class='CEff" + Col + "'  onkeypress='return restrictInput(this, event, integerOnly);' " + DisableEnable + " onchange='EffChange(" + row + "," + Col + ",this);'/>");
                   tbl.Append("</td>");
                    Col++;
                }
            }
            row++;
           tbl.Append("</tr>");
        }
        return tbl.ToString();
    }
    #endregion

    #region Transfer Data TO GIMS
    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int TransferToGIMS(string LineNO, string Compcode, string KeyNo, string Style)
    {
        int ret = 0;
        string Str = string.Empty;

        Str = "OL_SPInsertProdPlanGIMS '" + KeyNo + "','" + Compcode + "','" + LineNO + "','" + Style + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        return ret;
    }
    #endregion

    #region Validate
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
    #endregion

    #region Bind PopUpCompcode
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static Copcode[] BindCompCode()
    {

        DataTable dt = new DataTable();
        List<Copcode> details = new List<Copcode>();

        string str = "Select compcode from [lineNo] where  Process='Sewing' and isnull(compcode,'')<>'' group by compcode";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Copcode CmpCode = new Copcode();
            CmpCode.Compcode = dtrow["compcode"].ToString();

            details.Add(CmpCode);
        }

        return details.ToArray();
    }
    public class Copcode
    {
        public string Compcode { get; set; }

    }
    #endregion
    #region Bind PopUp StyleKey
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindStyleKeyNo(string KeyNo)
    {

        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "SELECT Styleno +' (' +ltrim(rtrim(kEY_nuMBER)) +')' KeyStyle,kEY_nuMBER,kEY_nuMBER+'*'+ cast(StyleID as varchar(10)) StyleKey  FROM   VW_FR_SubStyle  ";
        str += " WHERE FR_KeyNumber in(Select FR_KeyNumber from VW_FR_SubStyle where key_number='" + KeyNo + "'  ) ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //if (dt.Rows.Count == 0)
        //{
        //    str = "Select S.Styleno +' (' +ltrim(rtrim(EO.kEY_nuMBER)) +')' KeyStyle,EO.kEY_nuMBER	 from EXPORT_ORDER EO   ";
        //    str += " Left Join  Style S on EO.Style=S.id  where key_number='" + KeyNo + "' ";
        //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //}

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.StyleKey = dtrow["KeyStyle"].ToString();
            StKey.KeyNO = dtrow["kEY_nuMBER"].ToString();
            StKey.KeyStyleID = dtrow["StyleKey"].ToString();
            details.Add(StKey);
        }

        return details.ToArray();
    }
    public class CKeyDet
    {
        public string StyleKey { get; set; }
        public string KeyNO { get; set; }
        public string KeyStyleID { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindDescript(string KeyNo, string Style)
    {

        DataTable dt = new DataTable();
        List<CKeyDet> details = new List<CKeyDet>();

        string str = "Select distinct DESCRIPTION from Export_Order_Detail where KEY_NUMBER ='" + KeyNo + "' and STYLE = '" + Style + "'  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.StyleKey = dtrow["DESCRIPTION"].ToString();
            StKey.KeyNO = dtrow["DESCRIPTION"].ToString();
            StKey.KeyStyleID = dtrow["DESCRIPTION"].ToString();
            details.Add(StKey);
        }

        return details.ToArray();
    }

    #region Bind PopUp Line No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CLine[] BindLineNo(string CompCode)
    {
        DataTable dt = new DataTable();
        List<CLine> details = new List<CLine>();

        string str = "Select [lineNo] from [lineNo] where compcode='" + CompCode + "' and   Process='Sewing' and isnull(compcode,'')<>'' group by [lineNo]";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CLine StLIne = new CLine();
            StLIne.Lineno = dtrow["lineNo"].ToString();
            details.Add(StLIne);
        }

        return details.ToArray();
    }
    public class CLine
    {
        public string Lineno { get; set; }
    }
    #endregion

    #region Insert line
    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int InsertLIne(string CompCode, string KeyNo, string Lineno, string FDate, string TDate, string Style, string description)
    {
        int ret = 0;
        string Str = string.Empty;
        Str = "OL_SPInsertLinePlan '" + CompCode + "','" + KeyNo + "','" + Lineno + "','" + FDate + "','" + TDate + "',0,0,0,'" + Style + "','" + description + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        return ret;
    }
    #endregion

    #region insert all line plan Data
    [WebMethod]
    public static string InsertAlllineData(GridJdata[] GridJdata, string MainKeyNo)
    {
        string retCondKeyNo = "";
        try
        {
            int ret = 0;
            // string FinalStr = string.Empty;
            string FinalStr = "OL_SPDeleteTempdata '" + MainKeyNo + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, FinalStr);

            foreach (GridJdata row in GridJdata.ToList())
            {

                SqlParameter[] paramsToStore = new SqlParameter[10];

                paramsToStore[0] = new SqlParameter("@PlanDate", SqlDbType.VarChar);
                paramsToStore[0].Value = row.PlanDate;

                paramsToStore[1] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[1].Value = row.KeyNumber;

                paramsToStore[2] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[2].Value = row.CompCode;

                paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Lineno;

                paramsToStore[4] = new SqlParameter("@PlanQty", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Quantity.Trim().ToUpper();

                paramsToStore[5] = new SqlParameter("@OpValue", SqlDbType.Int);
                paramsToStore[5].Value = (row.NoOperator == "" ? "0" : row.NoOperator);

                paramsToStore[6] = new SqlParameter("@HourValue", SqlDbType.Float);
                paramsToStore[6].Value = (row.NoHour == "" ? "0" : row.NoHour);

                paramsToStore[7] = new SqlParameter("@eff", SqlDbType.Float);
                paramsToStore[7].Value = (row.Eff == "" ? "0" : row.Eff);

                paramsToStore[8] = new SqlParameter("@Style", SqlDbType.Float);
                paramsToStore[8].Value = (row.Style == "" ? "0" : row.Style);

                paramsToStore[9] = new SqlParameter("@description", SqlDbType.VarChar);
                paramsToStore[9].Value = row.description;

                ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_Sp_insertPlan_Temp", paramsToStore).ToString());
            }

            FinalStr = "Sp_PlanTransfer_TempToMain '" + MainKeyNo + "'";
            retCondKeyNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, FinalStr).ToString();
        }
        catch
        {
        }
        return retCondKeyNo;
    }
    public class GridJdata
    {
        public string PlanDate { get; set; }
        public string KeyNumber { get; set; }
        public string CompCode { get; set; }
        public string Lineno { get; set; }
        public string Quantity { get; set; }
        public string NoOperator { get; set; }
        public string NoHour { get; set; }
        public string Eff { get; set; }
        public string Style { get; set; }
        public string description { get; set; }

    }
    #endregion

    #region Validate Order Qty
    [WebMethod]
    public static float ValidateOrderQty(string KeyNo)
    {

        string str = string.Empty;
        //str = "SeLeCT Sum(S1+s2+s3+s4+s5+s6+s7+s8+s9+s10+S11+S12+S13+S14+S15) + ((Sum(S1+s2+s3+s4+s5+s6+s7+s8+s9+s10+S11+S12+S13+S14+S15) *50)/100) OrderQty FROM Production  where poProcessType=2  and keyNo ='"+ KeyNo +"'  group by keyNo";

        str = "Declare @OrderQty int,@PQty int ";

        str += " Select @OrderQty=SUM(FIRST_QUANTITY) from STYLE_SIZE_DELIVERY where KEY_NUMBER  = '" + KeyNo + "'  ";
        str += " and STATUS <> 'Cancelled' ";

        str += " SeLeCT @PQty= Sum(S1+s2+s3+s4+s5+s6+s7+s8+s9+s10+S11+S12+S13+S14+S15) ";
        str += " FROM Production  where poProcessType=2 ";
        str += " and keyNo = '" + KeyNo + "'  ";


        str += " if(@OrderQty  <@PQty ) ";
        str += " begin	";
        str += " SeLeCT Sum(S1+s2+s3+s4+s5+s6+s7+s8+s9+s10+S11+S12+S13+S14+S15)+ ((Sum(S1+s2+s3+s4+s5+s6+s7+s8+s9+s10+S11+S12+S13+S14+S15) ";
        str += " *(Select isnull(Extra,0) from ol_ProdExtraPlanRatio where Sum(S1+s2+s3+s4+s5+s6+s7+s8+s9+s10+S11+S12+S13+S14+S15) between FrmQty and ToQty))/100) OrderQty  ";
        str += " FROM Production  where poProcessType=2  and keyNo ='" + KeyNo + "'  group by keyNo";
        str += " end ";
        str += " else ";
        str += " begin ";
        str += "   Select SUM(FIRST_QUANTITY) + (( ";
        str += " SUM(FIRST_QUANTITY)* (Select isnull(Extra,0) from ol_ProdExtraPlanRatio where SUM(FIRST_QUANTITY) between FrmQty and ToQty) )/100)  ";
        str += " from STYLE_SIZE_DELIVERY  where Key_Number  ='" + KeyNo + "' and STATUS <> 'Cancelled'  ";
        str += "	end";

        //str = "Select OrderQty from OrderCalcQty where Key_Number ='" + KeyNo + "'";
        float OrderQty = float.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());
        return OrderQty;
    }
    #endregion

    #region Insert line Plan Date Wise
    [WebMethod]
    public static int InsertLIneDateWiseEntry(string CompCode, string KeyNo, string Lineno, string FDate, string PlanQty, string NoOP, string NoHour
        , string Style, string description)
    {
        int ret = 0;
        string Str = string.Empty;

        Str = "OL_SPInsertLinePlan '" + CompCode + "','" + KeyNo + "','" + Lineno + "','" + FDate + "','" + FDate + "','" + PlanQty + "','" +
            NoOP + "','" + NoHour + "','" + Style + "','" + description + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        return ret;
    }
    #endregion

    #region Bind PopUp Learning Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static CLearningCurv[] BindLearningPremises()
    {

        DataTable dt = new DataTable();
        List<CLearningCurv> details = new List<CLearningCurv>();

        DataTable dtLearningCurv = new DataTable();

        dtLearningCurv = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select PREMISES,CompCode from PREMISes where Work_Online='Y' order by PREMISES").Tables[0];

        foreach (DataRow dtrow in dtLearningCurv.Rows)
        {
            CLearningCurv LearningCurvDet = new CLearningCurv();
            LearningCurvDet.Premises = dtrow["PREMISES"].ToString();
            LearningCurvDet.CompCode = dtrow["CompCode"].ToString();


            details.Add(LearningCurvDet);
        }

        return details.ToArray();
    }
    public class CLearningCurv
    {
        public string Premises { get; set; }
        public string CompCode { get; set; }

    }
    #endregion
    #region Bind PopUp Learning Desc
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static CLearningCurvDesc[] BindLearningDesc(string Compcode, string KeyNo)
    {

        DataTable dt = new DataTable();
        List<CLearningCurvDesc> details = new List<CLearningCurvDesc>();

        DataTable dtLearningCurv = new DataTable();

        string str = "OL_SPGetLearningCurvDesc '" + Compcode + "','" + KeyNo + "'";
        dtLearningCurv = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dtLearningCurv.Rows)
        {
            CLearningCurvDesc LearningCurvDet = new CLearningCurvDesc();
            LearningCurvDet.LC_ID = dtrow["LC_ID"].ToString();
            LearningCurvDet.LCDescription = dtrow["LCDescription"].ToString();


            details.Add(LearningCurvDet);
        }

        return details.ToArray();
    }
    public class CLearningCurvDesc
    {
        public string LC_ID { get; set; }
        public string LCDescription { get; set; }

    }
    #endregion
    #region Bind PopUp Learning  Line No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CLearningCurvLineno[] BindLearningLinenO(string Compcode)
    {

        DataTable dt = new DataTable();
        List<CLearningCurvLineno> details = new List<CLearningCurvLineno>();
        DataTable dtLearningCurv = new DataTable();
        dtLearningCurv = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select id,[lineNo] Line from [lineNo] where compcode='" + Compcode + "' and Process='Sewing' order by [lineNo]").Tables[0];

        foreach (DataRow dtrow in dtLearningCurv.Rows)
        {
            CLearningCurvLineno LearningCurvLine = new CLearningCurvLineno();
            LearningCurvLine.Id = dtrow["id"].ToString();
            LearningCurvLine.Line = dtrow["Line"].ToString();


            details.Add(LearningCurvLine);
        }

        return details.ToArray();
    }
    public class CLearningCurvLineno
    {
        public string Id { get; set; }
        public string Line { get; set; }

    }
    #endregion
    #region Append or import Plan
    [WebMethod]
    public static int ImportAppend(string LineNO, string Compcode, string KeyNo, string TransferType)
    {
        int ret = 0;
        string Str = string.Empty;

        Str = "OL_SPInsertProdPlanGIMS '" + KeyNo + "','" + Compcode + "','" + LineNO + "'," + TransferType + "";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        return ret;
    }
    #endregion
    #region Get Learning Curv Balance
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetLarningCurvBAlQty(string KeyNo, string Style)
    {
        DataTable dt = new DataTable();

        string Str = string.Empty;
        Str = "OL_SPStyleBalPlan '" + KeyNo + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

        return dt.Rows[0]["BalQty"].ToString() + "@" + dt.Rows[0]["SMV"].ToString();
    }
    #endregion
    #region Generate Learning Curv
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int GenerateLearningCurvPlan(string Key, string Compcode, string Desc, string SMV, string Hour, string Operator, string LineNo, string StartDate, string BalQty, string CurrPlan, string Style)
    {
        int ret = 0;
        string Str = string.Empty;

        Str = "Ol_SPLearningCurvSetPlan '" + Key + "','" + Compcode + "','" + Desc + "','" + SMV + "','" + Hour + "','" + Operator + "','" + LineNo + "','" + StartDate + "','" + BalQty + "','" + CurrPlan + "','" + Style + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        return ret;
    }
    #endregion
    #region Delete OldPlan
    [WebMethod]
    public static int DeleteOldPlan(string CompCode, string KeyNo, string PlanDate, string Lineno, string Style)
    {
        int ret = 0;
        string Str = string.Empty;

        Str = "Delete Ol_ProdPlan_GIMS where CompCode='" + CompCode + "' and Key_Number='" + KeyNo + "' and Plandate='" + PlanDate + "'";
        Str += " and Line='" + Lineno + "' and style='" + Style + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        return ret;
    }
    #endregion

}