using CommonLogic;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_New_Entry_IEManPowerEntry_IEManPowerEntry : System.Web.UI.Page
{

    #region "CONNECTION"::"STRING"
    static string cs = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
    public static DataTable DTData = new DataTable();
    #endregion

    #region "PAGE"::"LOAD"
    protected void Page_Load(object sender, EventArgs e)
    {
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string Compcode = string.Empty;
        string UName = string.Empty;
        if (Session["CookieConnection"] != "")
        {
            Compcode = Session["CookieConnection"].ToString();
        }
        if (Session["LoginName"] != "")
        {
            UName = Session["LoginName"].ToString();
        }
        if (Session["CompanyName"] != "")
        {
            CompanyName = Session["CompanyName"].ToString();
        }
        if (Session["CompanyID"] != "")
        {
            CompID = Session["CompanyID"].ToString();
        }

        string ApprovePermission = "0";
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        dt = WService.GetPermissions("IEMANPOWER", UName);
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = "PermissionName = 'APPROVE' ";
        if (Dv.Count != 0)
        {
            ApprovePermission = "1";
        }

        softUserName = Request.UserHostAddress;
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnloadJsIEManPower('" + Compcode + "','" + UName + "','" + CompanyName + "','" + softUserName + "','" + CompID + "','" + ApprovePermission + "');", true);

    }
    #endregion

    #region "DLL"::"DROPDOWN"

    #region "sHIFT"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] BindShift(string CompCode)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Select Shift from linker..Ol_ShiftMaster where Compcode='" + CompCode + "' and ISNULL(Active,0) = 1 order by [TYPE] desc,Shift";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["Shift"].ToString();
            Obj.VALUES = dtrow["Shift"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "PREMISES"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] BindPremises(string CompCode)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 1,'" + CompCode + "',''";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["cd"].ToString().ToUpper();
            Obj.VALUES = dtrow["nam"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "BINDDEPT"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] BindDept(string CompCode, string unit_cd)
    {
        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 2,'" + CompCode + "','" + unit_cd + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["dept_id"].ToString().ToUpper();
            Obj.VALUES = dtrow["dept_name"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "STYLE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] BindStyle(string CompCode, string LineNo, string Date, string Dept)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 9,'','" + CompCode + "','" + Date + "','','" + Dept + "','','" + LineNo + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        DataView view = dt.DefaultView;
        view.Sort = "STYLENO ASC";
        DataTable sortedDate = view.ToTable();

        foreach (DataRow dtrow in sortedDate.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["StyleID"].ToString().ToUpper();
            Obj.VALUES = dtrow["STYLENO"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion


    #region "KEYNUMBER"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] Bindkeynumber(string CompCode, string LineNo, string Date, string Dept, string Style, string Shift)
    {
        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 10,'','" + CompCode + "','" + Date + "','" + Shift + "','" + Dept + "','" + Style + "','" + LineNo + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        DataView view = dt.DefaultView;
        view.Sort = "keyNo ASC";
        DataTable sortedDate = view.ToTable();
        foreach (DataRow dtrow in sortedDate.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["keyNo"].ToString().ToUpper();
            Obj.VALUES = dtrow["keyNo"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();

    }
    #endregion

    #region "LINE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] BindLine(string CompCode, string LineNo, string Date, string Dept, string Style, string KEY_NUMBER, string Shift)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 17,'','" + CompCode + "','" + Date + "','" + Shift + "','" + Dept + "','" + Style + "','" + LineNo + "','" + KEY_NUMBER + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["line_id"].ToString().ToUpper();
            Obj.VALUES = dtrow["line_lbl"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion


    #region "DESCRIPTION"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] BindDESCRIPTION(string CompCode, string LineNo, string Date, string Dept, string Style, string KEY_NUMBER, string Shift)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 11,'','" + CompCode + "','" + Date + "','" + Shift + "','" + Dept + "','" + Style + "','" + LineNo + "','" + KEY_NUMBER + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["DESCRIPTION"].ToString().ToUpper();
            Obj.VALUES = dtrow["DESCRIPTION"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "Cost"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] GetTarGetMerchentCost(string CompCode, string Style, string KEY_NUMBER)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 12,'','" + CompCode + "','','','','" + Style + "','','" + KEY_NUMBER + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["Mer_TargetCost"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "PROCESS"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] BindProcess(string Dept)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        if (Dept == "SEWING")
        {
            strget = "select Process from LINKER..IE_Process where Dept='" + Dept + "' Order by Process";
        }
        else
        {
            strget = "select Process from LINKER..IE_Process where Dept is null and Process is not null Order by Process ";
        }

        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        DataView view = dt.DefaultView;
        view.Sort = "Process ASC";
        DataTable sortedDate = view.ToTable();
        foreach (DataRow dtrow in sortedDate.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["Process"].ToString().ToUpper();
            Obj.VALUES = dtrow["Process"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion
    #endregion

    #region "Get::"Qty"::"SmV"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] GetQtySmV(string CompCode, string Style, string KEY_NUMBER)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 13,'','" + CompCode + "','','','','" + Style + "','','" + KEY_NUMBER + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.IDVAL = dtrow["Qty"].ToString();
            Obj.ID = dtrow["SMV"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "HEADER"::"BIND"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IE_Class[] BindHeader(string Date, string shift, string compCd, string deptId, string Refresh)
    {

        DataTable dtPremises = new DataTable();
        List<IE_Class> details = new List<IE_Class>();
        string strget = String.Empty;
        // strget = "Sp_Bind_IEManPower 3,'','" + compCd + "','" + Date + "','" + shift + "','" + deptId + "'";
        // DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        // if (dt.Rows.Count <= 0)
        // {
        string strget1 = "";
        //if (deptId == "CUTTING")
        //{
        //    strget1 = "Sp_Bind_IEManPower 7,'','" + compCd + "','" + Date + "','" + shift + "','" + deptId + "'";
        //}
        //else
        //{
        strget1 = "Sp_Bind_IEManPower 5,'','" + compCd + "','" + Date + "','" + shift + "','" + deptId + "','','',''," + Refresh + "";
        //}
        DataTable dt  = SqlData.GetDataTable(cs, strget1);
        //DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget1).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            IE_Class Obj = new IE_Class();
            Obj.col1 = dtrow["lineNo"].ToString();
            Obj.col2 = dtrow["Qty"].ToString();
            Obj.col3 = dtrow["SMV"].ToString();
            Obj.col4 = dtrow["Eff"].ToString();
            Obj.col5 = dtrow["STYLENO"].ToString();
            Obj.col6 = dtrow["keyNo"].ToString();
            Obj.col7 = dtrow["StyleID"].ToString();
            Obj.col8 = dtrow["DESCRIPTION"].ToString();
            Obj.col9 = dtrow["Per"].ToString();
            Obj.col10 = dtrow["RowData"].ToString();
            Obj.ID = "";
            details.Add(Obj);
        }
        //}

        return details.ToArray();

    }
    #endregion

    #region "GRID"::"BIND"
    #region "BINDMANPOWERDETAILS"
    [WebMethod]
    public static List<Dictionary<string, object>> BindManPowerDetails(string Date, string shift, string compCd, string deptId, string GrdType)
    {
        List<IE_Class> details = new List<IE_Class>();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        if (Date != "" && deptId != "-Select-" && deptId != "" && compCd != "-Select-" && compCd != "")
        {
            string strget1 = "";
            if (GrdType == "1")
            {
                strget1 = "Sp_Bind_IEManPower 6,'','" + compCd + "','" + Date + "','" + shift + "','" + deptId + "'";
                DTData = SqlData.GetDataTable(cs, strget1);
               // DTData = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget1).Tables[0];
            }
            foreach (DataRow dr in DTData.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in DTData.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }
        return rows;
    }
    #endregion

    #region "STYLE DETAILS"
    [WebMethod]
    public static List<Dictionary<string, object>> BindStyledetails(string LineNo, string Style, string DDLUnit, string Shift, string Date, string deptId)
    {

        List<IE_Class> details = new List<IE_Class>();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        string strget = String.Empty;
        //if (deptId == "WASHING")
        //{
        //    strget = "Sp_Bind_IEManPower 14,'','" + DDLUnit + "','" + Date + "','','','" + Style.Trim() + "','" + LineNo + "'";
        //}
        //else
        //{
        strget = "Sp_Bind_IEManPower 8,'','" + DDLUnit + "','" + Date + "','','" + deptId + "','" + Style.Trim() + "','" + LineNo + "'";
        //}

        //DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];
        DataTable dt  = SqlData.GetDataTable(cs, strget);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }
        return rows;
    }
    #endregion

    #region "STYLE LINE SETTING"
    [WebMethod]
    public static List<Dictionary<string, object>> BindStyleLineSetting(string LineNo, string Style, string DDLUnit, string Shift, string Date, string deptId)
    {
        //BindDESCRIPTION
        List<IE_Class> details = new List<IE_Class>();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        string strget = String.Empty;
        strget = "Sp_Bind_IEManPower 16,'','" + DDLUnit + "','" + Date + "','" + Shift + "','" + deptId + "','" + Style.Trim() + "','" + LineNo + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }
        return rows;
    }
    #endregion

    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static List<Dictionary<string, object>> GetCalcData(string DDLUnit, string deptId, string Date, string Line, string WH_hrs
        , string OT_hrs, string OP, string OP_OT, string Style)
    {
        List<IE_Class> details = new List<IE_Class>();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        string strget = String.Empty;
        if (deptId == "SEWING")
        {
            strget = "sp_LineTarget '" + Date + "','" + DDLUnit + "','" + Line + "'," + WH_hrs + "," + OT_hrs + "," + OP + "," + OP_OT + ",'" + Style + "'";
            DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
            }
        }
        return rows;
    }

    #region "BIND GRID FOR  MERCHANT TARGET COST"
    [WebMethod]
    public static List<Dictionary<string, object>> BindMerchantTargetCost(string DDLUnit, string deptId, string Date)
    {
        List<IE_Class> details = new List<IE_Class>();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        string strget = String.Empty;

        strget = "Sp_Bind_IEManPower 15,'','" + DDLUnit + "','" + Date + "','','" + deptId + "','',''";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, strget).Tables[0];

        if (dt.Rows.Count > 0)
        {      
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }

        return rows;
    }
    #endregion

    #region "SESSION"::"EXPIRED"
    [WebMethod]
    public static string SessionExpired()
    {

        string ret = "1";
        //if (HttpContext.Current.Session["CookieConnection"] != null)
        //{
        //    ret = "0";
        //}
        return ret.ToString();
    }
    #endregion

    #region "SAVE"::"UPDATE"
    [WebMethod]
    public static int LineWiseManSave(IE_Class[] IE_Class, string section, IE_Header[] IE_Header, string date, string shift, string compCd, string deptId, string dept
        , string tot_line, IelineStyle[] IelineStyle)
    {


        int ret = 0, Num = 0, ccount = 0;
        string ip = "", grdRoId = string.Empty;
        int C = 1, D = 1, E = 1, B = 1, F = 1, G = 1;
        DataTable Trrow = SqlHelper.ExecuteDataset(cs, CommandType.Text, "select  convert(varchar(50), GETDATE(),126) Tr").Tables[0];
        CommanClass commanclass = new CommanClass();
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        string TrrowID = Trrow.Rows[0]["Tr"].ToString();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                foreach (IE_Header H in IE_Header.ToList())
                {
                    string DelLineStyles = "";
                    if (section == "2")
                    {
                        string SelTbl = "Select top 1 tblRoId  from LINKER..ie_cst where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                        TrrowID = SqlHelper.ExecuteScalar(trans, CommandType.Text, SelTbl).ToString();

                    }
                    DelLineStyles = "delete from  LINKER..IE_Cst_Summary  where tblRowID  in (Select tblRoId  from LINKER..ie_cst where compCd='"
                           + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "')";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelLineStyles);

                    string DelIECst = "delete from LINKER..ie_cst where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelIECst);

                    DelLineStyles = "delete from LINKER..line_styles where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelLineStyles);


                    section = "1";
                    //}

                    string header = " insert into LINKER..ie_cst(tblRoId,dt,shift,compCd,deptId,dept,grdRoId,descrip1,descrip2,descrip3,col1,col2,col3,col4,col5,col6 ";
                    header += " ,col7,col8,col9,col10,col11,col12,col13,col14,col15,col16,col17,col18,col19,col20,col21,col22,col23,col24,col25,col26,col27,col28";
                    header += "  ,ContCost,ForAllLines,FixSal,per_Pcs,Lock,others_total,others_salary,others_ot,Type,P_type,Remarks,Pads,tot_line,sncton_std,OTEmp,OTFixedEmp) ";
                    header += " values ('" + TrrowID + "','" + date + "','" + shift + "','" + compCd + "','"
                          + deptId + "','" + dept + "','A1','Type','Lines','Salary','" + H.col1 + "','" + H.col2 + "','" + H.col3 + "','" + H.col4 + "','"
                          + H.col5 + "','" + H.col6 + "','" + H.col7 + "','" + H.col8 + "','" + H.col9 + "','" + H.col10 + "','" + H.col11 + "','" + H.col12 + "','"
                          + H.col13 + "','" + H.col14 + "','" + H.col15 + "','" + H.col16 + "','" + H.col17 + "','" + H.col18 + "','" + H.col19 + "','" + H.col20 + "','"
                          + H.col21 + "','" + H.col22 + "','" + H.col23 + "','" + H.col24 + "','" + H.col25 + "','" + H.col26 + "','" + H.col27 + "','"
                          + H.col28 + "',null,null,0,0,1,null,null,null,null,'','',''," + tot_line + ",0,0,0)";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, header);

                    //if (section == "1")
                    //{
                    //    string header = "insert into LINKER..ie_cst values ('" + Trrow.Rows[0]["Tr"].ToString() + "','" + date + "','" + shift + "','" + compCd + "','"
                    //        + deptId + "','" + dept + "','A1','Type','Lines','Salary','" + H.col1 + "','" + H.col2 + "','" + H.col3 + "','" + H.col4 + "','"
                    //        + H.col5 + "','" + H.col6 + "','" + H.col7 + "','" + H.col8 + "','" + H.col9 + "','" + H.col10 + "','" + H.col11 + "','" + H.col12 + "','"
                    //        + H.col13 + "','" + H.col14 + "','" + H.col15 + "','" + H.col16 + "','" + H.col17 + "','" + H.col18 + "','" + H.col19 + "','" + H.col20 + "','"
                    //        + H.col21 + "','" + H.col22 + "','" + H.col23 + "','" + H.col24 + "','" + H.col25 + "','" + H.col26 + "','" + H.col27 + "','"
                    //        + H.col28 + "',null,null,0,0,1,null,null,null,null,'','',''," + tot_line + ",0)";
                    //    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, header);
                    //}
                    //else if (section == "2")
                    //{
                    //    string DelIECst = "delete from LINKER..ie_cst where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                    //    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelIECst);
                    //    string DelLineStyles = "delete from LINKER..line_styles where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                    //    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelLineStyles);
                    //    section = "1";
                    //}
                }

                foreach (IE_Class IE in IE_Class.ToList())
                {
                    if (section == "1")
                    {
                        if (IE.descrip2 == "WORKING HOURS" || IE.descrip2 == "WORKING HOURS(OT)")
                        {
                            grdRoId = "C" + C + "";
                            C += 1;
                        }
                        else if (IE.descrip2 == "QTY PRODUCED")
                        {
                            grdRoId = "D1";

                        }
                        else if (IE.descrip2 == "STYLES")
                        {
                            grdRoId = "D2";

                        }
                        else if (IE.descrip2 == "CONSUMABLE COST")
                        {
                            grdRoId = "E" + E + "";
                            E += 1;
                        }
                        else if (IE.descrip2 == "SAM" || IE.descrip2 == "TARGET EFF% GIVEN BY IE" || IE.descrip2 == "TARGET QTY" || IE.descrip2 == "ACTUAL EFF%" || IE.descrip2 == "REMARKS" || IE.descrip2 == "TOTAL COST")
                        {
                            grdRoId = "F" + F + "";
                            if (F == 4)
                                F = 6;
                            else
                                F += 1;
                        }
                        else if (IE.descrip2 == "RECOMMENDED")
                        {
                            grdRoId = "G" + G + "";
                            G += 1;
                        }
                        else
                        {
                            grdRoId = "B" + B + "";
                            B += 1;
                        }
                    }
                    else
                    {
                        grdRoId = IE.grdRoId;
                    }
                    if (IE.descrip2.Trim() != "OTHRES" && IE.descrip2.Trim() != "GRAND TOTAL" && IE.descrip2.Trim() != "LINE COST" && IE.descrip2.Trim() != "ADDL. FIXED COST ON LINE" && IE.descrip2.Trim() != "AVG. COST PER GERMENT")
                    {
                        SqlParameter[] Param = new SqlParameter[67];
                        Param[0] = new SqlParameter("@section", SqlDbType.Int);
                        Param[0].Value = Convert.ToInt64(section);
                        Param[1] = new SqlParameter("@tblRoId", SqlDbType.VarChar);
                        Param[1].Value = TrrowID;
                        Param[2] = new SqlParameter("@dt", SqlDbType.VarChar);
                        Param[2].Value = IE.dt;
                        Param[3] = new SqlParameter("@shift", SqlDbType.VarChar);
                        Param[3].Value = IE.shift;
                        Param[4] = new SqlParameter("@compCd", SqlDbType.VarChar);
                        Param[4].Value = IE.compCd;
                        Param[5] = new SqlParameter("@deptId", SqlDbType.Int);
                        Param[5].Value = Convert.ToInt64(IE.deptId);
                        Param[6] = new SqlParameter("@dept", SqlDbType.VarChar);
                        Param[6].Value = IE.dept;
                        Param[7] = new SqlParameter("@grdRoId", SqlDbType.VarChar);
                        Param[7].Value = grdRoId.ToUpper();
                        Param[8] = new SqlParameter("@descrip1", SqlDbType.VarChar);
                        Param[8].Value = IE.descrip1;
                        Param[9] = new SqlParameter("@descrip2", SqlDbType.VarChar);
                        Param[9].Value = IE.descrip2;
                        Param[10] = new SqlParameter("@descrip3", SqlDbType.VarChar);
                        Param[10].Value = IE.descrip3;
                        Param[11] = new SqlParameter("@col1", SqlDbType.VarChar);
                        Param[11].Value = (IE.col1 == "NaN" ? "0" : IE.col1);
                        Param[12] = new SqlParameter("@col2", SqlDbType.VarChar);
                        Param[12].Value = (IE.col2 == "NaN" ? "0" : IE.col2);
                        Param[13] = new SqlParameter("@col3", SqlDbType.VarChar);
                        Param[13].Value = (IE.col3 == "NaN" ? "0" : IE.col3);
                        Param[14] = new SqlParameter("@col4", SqlDbType.VarChar);
                        Param[14].Value = (IE.col4 == "NaN" ? "0" : IE.col4);
                        Param[15] = new SqlParameter("@col5", SqlDbType.VarChar);
                        Param[15].Value = (IE.col5 == "NaN" ? "0" : IE.col5);
                        Param[16] = new SqlParameter("@col6", SqlDbType.VarChar);
                        Param[16].Value = (IE.col6 == "NaN" ? "0" : IE.col6);
                        Param[17] = new SqlParameter("@col7", SqlDbType.VarChar);
                        Param[17].Value = (IE.col7 == "NaN" ? "0" : IE.col7);
                        Param[18] = new SqlParameter("@col8", SqlDbType.VarChar);
                        Param[18].Value = (IE.col8 == "NaN" ? "0" : IE.col8);
                        Param[19] = new SqlParameter("@col9", SqlDbType.VarChar);
                        Param[19].Value = (IE.col9 == "NaN" ? "0" : IE.col9);
                        Param[20] = new SqlParameter("@col10", SqlDbType.VarChar);
                        Param[20].Value = (IE.col10 == "NaN" ? "0" : IE.col10);
                        Param[21] = new SqlParameter("@col11", SqlDbType.VarChar);
                        Param[21].Value = (IE.col11 == "NaN" ? "0" : IE.col11);
                        Param[22] = new SqlParameter("@col12", SqlDbType.VarChar);
                        Param[22].Value = (IE.col12 == "NaN" ? "0" : IE.col12);
                        Param[23] = new SqlParameter("@col13", SqlDbType.VarChar);
                        Param[23].Value = (IE.col13 == "NaN" ? "0" : IE.col13);
                        Param[24] = new SqlParameter("@col14", SqlDbType.VarChar);
                        Param[24].Value = (IE.col14 == "NaN" ? "0" : IE.col14);
                        Param[25] = new SqlParameter("@col15", SqlDbType.VarChar);
                        Param[25].Value = (IE.col15 == "NaN" ? "0" : IE.col15);
                        Param[26] = new SqlParameter("@col16", SqlDbType.VarChar);
                        Param[26].Value = (IE.col16 == "NaN" ? "0" : IE.col16);
                        Param[27] = new SqlParameter("@col17", SqlDbType.VarChar);
                        Param[27].Value = (IE.col17 == "NaN" ? "0" : IE.col17);
                        Param[28] = new SqlParameter("@col18", SqlDbType.VarChar);
                        Param[28].Value = (IE.col18 == "NaN" ? "0" : IE.col18);
                        Param[29] = new SqlParameter("@col19", SqlDbType.VarChar);
                        Param[29].Value = (IE.col19 == "NaN" ? "0" : IE.col19);
                        Param[30] = new SqlParameter("@col20", SqlDbType.VarChar);
                        Param[30].Value = (IE.col20 == "NaN" ? "0" : IE.col20);
                        Param[31] = new SqlParameter("@col21", SqlDbType.VarChar);
                        Param[31].Value = (IE.col21 == "NaN" ? "0" : IE.col21);
                        Param[32] = new SqlParameter("@col22", SqlDbType.VarChar);
                        Param[32].Value = (IE.col22 == "NaN" ? "0" : IE.col22);
                        Param[33] = new SqlParameter("@col23", SqlDbType.VarChar);
                        Param[33].Value = (IE.col23 == "NaN" ? "0" : IE.col23);
                        Param[34] = new SqlParameter("@col24", SqlDbType.VarChar);
                        Param[34].Value = (IE.col24 == "NaN" ? "0" : IE.col24);
                        Param[35] = new SqlParameter("@col25", SqlDbType.VarChar);
                        Param[35].Value = (IE.col25 == "NaN" ? "0" : IE.col25);
                        Param[36] = new SqlParameter("@col26", SqlDbType.VarChar);
                        Param[36].Value = (IE.col26 == "NaN" ? "0" : IE.col26);
                        Param[37] = new SqlParameter("@col27", SqlDbType.VarChar);
                        Param[37].Value = (IE.col27 == "NaN" ? "0" : IE.col27);
                        Param[38] = new SqlParameter("@col28", SqlDbType.VarChar);
                        Param[38].Value = (IE.col28 == "NaN" ? "0" : IE.col28);
                        Param[39] = new SqlParameter("@ContCost", SqlDbType.Int);
                        Param[39].Value = Convert.ToInt64(0);
                        Param[40] = new SqlParameter("@ForAllLines", SqlDbType.Int);
                        Param[40].Value = Convert.ToInt64(0);
                        Param[41] = new SqlParameter("@FixSal", SqlDbType.Int);
                        Param[41].Value = Convert.ToInt64((IE.FixSal.Trim() == "" ? "0" : (IE.FixSal == "NaN" ? "0" : IE.FixSal)));
                        Param[42] = new SqlParameter("@per_Pcs", SqlDbType.Int);
                        Param[42].Value = Convert.ToInt64(IE.per_Pcs);
                        Param[43] = new SqlParameter("@Lock", SqlDbType.Int);
                        Param[43].Value = Convert.ToInt64(IE.Lock);
                        Param[44] = new SqlParameter("@others_total", SqlDbType.Int);
                        Param[44].Value = Convert.ToInt64(0);
                        Param[45] = new SqlParameter("@others_salary", SqlDbType.Int);
                        Param[45].Value = Convert.ToInt64(0);
                        Param[46] = new SqlParameter("@others_ot", SqlDbType.Int);
                        Param[46].Value = Convert.ToInt64(0);
                        Param[47] = new SqlParameter("@Type", SqlDbType.Int);
                        Param[47].Value = Convert.ToInt64(0);
                        Param[48] = new SqlParameter("@P_type", SqlDbType.VarChar);
                        Param[48].Value = IE.P_type;
                        Param[49] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                        Param[49].Value = IE.Remarks;
                        Param[50] = new SqlParameter("@Pads", SqlDbType.Int);
                        Param[50].Value = Convert.ToInt64(IE.Pads == "" ? "0" : IE.Pads);
                        Param[51] = new SqlParameter("@tot_line", SqlDbType.Int);
                        Param[51].Value = Convert.ToInt64(tot_line);
                        Param[52] = new SqlParameter("@sncton_std", SqlDbType.Int);
                        Param[52].Value = Convert.ToInt64(0);
                        Param[53] = new SqlParameter("@ID", SqlDbType.Int);
                        Param[53].Value = Convert.ToInt64(IE.ID == "" ? "0" : IE.ID);

                        Param[54] = new SqlParameter("@OTEmp", SqlDbType.Float);
                        Param[54].Value = Convert.ToSingle(IE.OTEmp == "" ? "0" : IE.OTEmp);

                        Param[55] = new SqlParameter("@OTFixedEmp", SqlDbType.Float);
                        Param[55].Value = Convert.ToInt64(IE.OTFixedEmp == "" ? "0" : IE.OTFixedEmp);

                        Param[56] = new SqlParameter("@OT_R", SqlDbType.Float);
                        Param[56].Value = Convert.ToInt64(IE.OT_R == "" ? "0" : IE.OT_R);
                        Param[57] = new SqlParameter("@OtDurationWithDouble", SqlDbType.Float);
                        Param[57].Value = Convert.ToInt64(IE.OtDurationWithDouble == "" ? "0" : IE.OtDurationWithDouble);

                        Param[58] = new SqlParameter("@Basic", SqlDbType.Float);
                        Param[58].Value = Convert.ToInt64(IE.Basic == "" ? "0" : IE.Basic);

                        Param[59] = new SqlParameter("@PF_COUNT", SqlDbType.Float);
                        Param[59].Value = Convert.ToInt64(IE.PF_COUNT == "" ? "0" : IE.PF_COUNT);

                        Param[60] = new SqlParameter("@PF_Limit", SqlDbType.Float);
                        Param[60].Value = Convert.ToInt64(IE.PF_Limit == "" ? "0" : IE.PF_Limit);

                        Param[61] = new SqlParameter("@ESI_COUNT", SqlDbType.Float);
                        Param[61].Value = Convert.ToInt64(IE.ESI_COUNT == "" ? "0" : IE.ESI_COUNT);

                        Param[62] = new SqlParameter("@ESI_Limit", SqlDbType.Float);
                        Param[62].Value = Convert.ToInt64(IE.ESI_Limit == "" ? "0" : IE.ESI_Limit);

                        Param[63] = new SqlParameter("@ESI_OT", SqlDbType.Float);
                        Param[63].Value = Convert.ToInt64(IE.ESI_OT == "" ? "0" : IE.ESI_OT);

                        Param[64] = new SqlParameter("@BONUS_COUNT", SqlDbType.Float);
                        Param[64].Value = Convert.ToInt64(IE.BONUS_COUNT == "" ? "0" : IE.BONUS_COUNT);

                        Param[65] = new SqlParameter("@BONUS_Limit", SqlDbType.Float);
                        Param[65].Value = Convert.ToInt64(IE.BONUS_Limit == "" ? "0" : IE.BONUS_Limit);

                        Param[66] = new SqlParameter("@Gratuity_COUNT", SqlDbType.Float);
                        Param[66].Value = Convert.ToInt64(IE.Gratuity_COUNT == "" ? "0" : IE.Gratuity_COUNT);

                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "LINKER_IE_CST_INSERT_UPDATE", Param);
                    }
                }

                foreach (IelineStyle Sr in IelineStyle.ToList())
                {

                    SqlParameter[] ParamStyle = new SqlParameter[21];
                    ParamStyle[0] = new SqlParameter("@section", SqlDbType.Int);
                    ParamStyle[0].Value = Convert.ToInt64(4);
                    ParamStyle[1] = new SqlParameter("@compCd", SqlDbType.VarChar);
                    ParamStyle[1].Value = Sr.compCd;
                    ParamStyle[2] = new SqlParameter("@tblRoId", SqlDbType.VarChar);
                    ParamStyle[2].Value = TrrowID;
                    ParamStyle[3] = new SqlParameter("@colnum", SqlDbType.VarChar);
                    ParamStyle[3].Value = Sr.colnum;
                    ParamStyle[4] = new SqlParameter("@prod_pcs", SqlDbType.Int);
                    ParamStyle[4].Value = Convert.ToInt64(Sr.prod_pcs);
                    ParamStyle[5] = new SqlParameter("@time_percent", SqlDbType.Float);
                    ParamStyle[5].Value = Sr.time_percent;
                    ParamStyle[6] = new SqlParameter("@style_id", SqlDbType.Int);
                    ParamStyle[6].Value = Convert.ToInt64(Sr.style_id);
                    ParamStyle[7] = new SqlParameter("@style", SqlDbType.VarChar);
                    ParamStyle[7].Value = Sr.style;
                    ParamStyle[8] = new SqlParameter("@Key_no", SqlDbType.VarChar);
                    ParamStyle[8].Value = Sr.Key_no;
                    ParamStyle[9] = new SqlParameter("@mc_no", SqlDbType.Float);
                    ParamStyle[9].Value = float.Parse(Sr.mc_no == "" ? "0" : Sr.mc_no);
                    ParamStyle[10] = new SqlParameter("@ContCost", SqlDbType.Float);
                    ParamStyle[10].Value = float.Parse(Sr.ContCost == "" ? "0" : Sr.ContCost);
                    ParamStyle[11] = new SqlParameter("@Sam", SqlDbType.Float);
                    ParamStyle[11].Value = float.Parse(Sr.Sam == "" ? "0" : Sr.Sam);
                    ParamStyle[12] = new SqlParameter("@dt", SqlDbType.VarChar);
                    ParamStyle[12].Value = Sr.dt;
                    ParamStyle[13] = new SqlParameter("@dept", SqlDbType.VarChar);
                    ParamStyle[13].Value = Sr.Dept;
                    ParamStyle[14] = new SqlParameter("@shift", SqlDbType.VarChar);
                    ParamStyle[14].Value = Sr.Shift;
                    ParamStyle[15] = new SqlParameter("@ConsCost", SqlDbType.Float);
                    ParamStyle[15].Value = float.Parse(Sr.ConsCost == "" ? "0" : Sr.ConsCost);
                    ParamStyle[16] = new SqlParameter("@ExcludeCost", SqlDbType.Int);
                    ParamStyle[16].Value = Sr.ExcludeCost;
                    ParamStyle[17] = new SqlParameter("@Description", SqlDbType.VarChar);
                    ParamStyle[17].Value = Sr.Description;
                    ParamStyle[18] = new SqlParameter("@Other", SqlDbType.VarChar);
                    ParamStyle[18].Value = Sr.Other;
                    ParamStyle[19] = new SqlParameter("@TargetCost_Merch", SqlDbType.VarChar);
                    ParamStyle[19].Value = Sr.TargetCost_Merch;
                    ParamStyle[20] = new SqlParameter("@ContCostType", SqlDbType.VarChar);
                    ParamStyle[20].Value = Sr.ContCostType;
                    SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "LINKER_IE_CST_INSERT_UPDATE", ParamStyle);
                    ccount++;

                }
                string str = "Sp_Insert_IE_CST_INCT '" + TrrowID + "','" + date + "','" + shift + "','" + compCd + "','" + dept + "'";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                str = "insert into LINKER..IE_Cst_Mail(TblRoID,Key_number) Select distinct tblRoId,Key_no from LINKER..line_styles where tblRoId = '" + TrrowID + "'";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);

                if (ccount > 0)
                    trans.Commit();
                else
                    trans.Rollback();

                conn.Close();
            }
            catch (Exception ex)
            {
                string Log = "insert into ol_ProductionLOg(TransType,ChallanNo,Detail,UserName,DTTM,Party) ";
                Log += " values('IE DATA','" + shift + dept + date + "','" + ex.ToString() + "','" + compCd + "',getdate(),'0')";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Log);

                trans.Rollback();
                conn.Close();
                ret = 0;
            }
        }
        return ret;
    }
    #endregion

    #region "Marchant Target SAVE"::"UPDATE"
    [WebMethod]
    public static int SaveMerchantTargetCost(IelineStyle[] Ieline_Style)
    {
        int ret = 0;
        string str = "";
        foreach (IelineStyle IE in Ieline_Style.ToList())
        {
            str = "Select * TALinePlanMaster where Garment = '" + IE.Description + "' and STYLE='" + IE.style_id + "' ";
            DataTable DTR = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                 , CommandType.Text, str).Tables[0];

            if (DTR.Rows.Count > 0)
            {
                str = "update Export_Order_Detail Set Mer_TargetCost ='" + IE.TargetCost_Merch + "' where Key_Number ='" + IE.Key_no
                        + "' and Style ='" + IE.style_id + "' and DESCRIPTION = '" + IE.Description + "'  ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                     , CommandType.Text, str);

                str = "update TALinePlanMaster Set Mer_TargetCost='" + IE.TargetCost_Merch + "' where Garment = '" + IE.Description + "' and STYLE='" + IE.style_id + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                   , CommandType.Text, str);
            }

        }
        return ret;
    }
    #endregion

    #region "SAVE"::"APPROVE"
    [WebMethod]
    public static int SaveApproveUnAProve(SetLock[] IE_Class, string date, string shift, string compCd, string dept, string App)
    {
        int ret = 0;
        string str = "update LINKER..ie_cst set [Lock]=" + App + " where Compcd='" + compCd + "' and dt='" + date + "' ";
        str += " and shift='" + shift + "' and dept='" + dept + "'";
        ret = SqlHelper.ExecuteNonQuery(cs, CommandType.Text, str);

        return ret;
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int ValidKey_number(string Style, string KeyNumber)
    {
        int ret = 0;
        string str = "	 Select count(*)  from VW_FR_subStyle  where Key_number = '" + KeyNumber + "' and StyleID = '" + Style + "'  ";
        ret = Convert.ToInt32(SqlHelper.ExecuteScalar(cs, CommandType.Text, str).ToString());
        return ret;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int CheckAttendanceConfirm(string DDate, string DDLUnit, string DDLDept)
    {
        int ret = 0;
        string str = "		Select count(*) from  Pads..Atten_Confirm A Left Join Pads..View_PADSLocation L on A.Location_Name = L.LOCATION_NAME where A.Atten_Date ='" + DDate + "' and ((STATUS ='Confirm'  and L.CompCode ='" + DDLUnit + "') or  A.Atten_Date <= '10-Oct-2021') ";
        ret = Convert.ToInt32(SqlHelper.ExecuteScalar(cs, CommandType.Text, str).ToString());
        if (ret == 0)
        {
            return 0;//Attendance not confirmed. Contact HR Department.";
        }

        if (DDLDept == "SEWING")
        {
            str = " SELECT  count(*)  FROM OL_FR_PLANINGDATA WHERE PLAnDATE = '" + DDate + "' And CompCode in (Select CompCode from dbo.FunPremisesAliasTransfer('" + DDLUnit + "', '" + DDate + "'))  or (PLAnDATE <=  '" + DDate + "' And 'GINOIDA001' = '" + DDLUnit + "' ) ";
            ret = Convert.ToInt32(SqlHelper.ExecuteScalar(cs, CommandType.Text, str).ToString());
            if (ret == 0)
            {
                return 2;// "Planning Not Found";
            }
        }
        return 0;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int CheckProductionEntry(string DDate, string DDLUnit, string DDLDept)
    {
        int ret = 0;
        if (DDLDept == "SEWING")
        {
            string str = " ";// Select P.CompCode ";
            //str += "  from Production P ";
            //str += " Left Join[lineNo] L on P.[lineNo] = L.id ";
            //str += " LEFT Join( ";
            //str += "     Select ProdDate, CompCode, Line_no, Key_Number, SUM(Qty) Qty, max(Updatedt) Updatedt ";

            //str += "         from Ol_ProductionTracker  Group by  ProdDate, CompCode, Line_no , Key_Number ";
            //str += " ) T on T.CompCode = P.CompCode and T.ProdDate = P.Ch_Ord_Dt and T.Key_Number = P.keyno  and T.[Line_no] = L.[lineNo] ";
            //str += " where P.CompCode=  '" + DDLUnit + "' and ";
            //str += " poProcessType = 5 and Ch_Ord_Dt = '" + DDate + "' and P.UserName = 'Auto'    ";
            //str += " Group by P.CompCode, L.[LineNO] , P.[lineNo], P.keyNo, T.Qty, Updatedt ";
            //str += " having sum(s1+s2+s3+s4+s5+s6+s7+s8+s9+s10+S11+S12+S13+s14) <> T.Qty ";

            str = " Select P.CompCode, L.[LineNO] ,P.[lineNo],P.keyNo, sum(s1 + s2 + s3 + s4 + s5 + s6 + s7 + s8 + s9 + s10 + S11 + S12 + S13 + s14+s15) PQty,T.Qty ";
            str += " ,Updatedt ";
            str += " from Production P ";
            str += " Left Join[lineNo] L on P.[lineNo] = L.id ";
            str += " LEFT Join( ";
            str += "     Select isnull(Actual_Ch_Ord_Dt,ProdDate) ProdDate, CompCode, Line_no, Key_Number, SUM(Qty) Qty, max(Updatedt) Updatedt ";

            str += "         from Ol_ProductionTracker  Group by   isnull(Actual_Ch_Ord_Dt,ProdDate) , CompCode, Line_no , Key_Number ";
            str += " ) T on T.CompCode = P.CompCode and T.ProdDate = P.Ch_Ord_Dt and T.Key_Number = P.keyno  and T.[Line_no] = L.[lineNo] ";
            str += " where  P.CompCode= '" + DDLUnit + "'and ";
            str += " poProcessType = 5 and Ch_Ord_Dt = '" + DDate + "'";
            str += " Group by P.CompCode,L.[LineNO] ,P.[lineNo],P.keyNo,T.Qty,Updatedt ";
            str += " having sum(s1+s2+s3+s4+s5+s6+s7+s8+s9+s10+S11+S12+S13+s14+s15) <> T.Qty ";



            //DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, str).Tables[0];
            //if (dt.Rows.Count > 0)
            //{
            //    return 1;
            //}
        }
        return 0;
    }

    #region DELETE::METHOD

    [WebMethod]
    public static int DeleteAll(string date, string shift, string compCd, string deptId, string dept)
    {
        int ret = 0;
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                string DelLineStyles = "delete from  LINKER..IE_Cst_Summary  where tblRowID  in (Select tblRoId  from LINKER..ie_cst where compCd='"
                            + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "')";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelLineStyles);

                string DelIECst = "delete from LINKER..ie_cst where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelIECst);

                DelLineStyles = "delete from LINKER..line_styles where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelLineStyles);


                DelLineStyles = "delete from Ol_FR_PlaningData where CompCode='" + compCd + "' and PlanDate='" + date + "' and  ManualEntry= 1";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelLineStyles);

                //string DelIECst = "delete from LINKER..ie_cst where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                //ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelIECst);
                //string DelLineStyles = "delete from LINKER..line_styles where compCd='" + compCd + "' and dt='" + date + "' and dept='" + dept + "' and [shift]='" + shift + "'";
                //ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, DelLineStyles);

                trans.Commit();
                conn.Close();
                ret = 1;
            }
            catch
            {
                trans.Rollback();
                conn.Close();
                ret = 0;
            }

        }
        return ret;
    }
    #endregion

    [WebMethod]
    public static List<Dictionary<string, object>> Insert_CST_TempStyle(IE_CST_TempStyle[] IE_Class, string Date, string compcd, string Shift)
    {
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        int ret = 0;
        int i = 0;
        string str = "";
        str = " delete from tblIE_CST_TempStyle where dt ='" + Date + "' and compcd='" + compcd + "' and [Shift] ='" + Shift + "'  ";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        foreach (IE_CST_TempStyle Sr in IE_Class.ToList())
        {
            str = " insert into tblIE_CST_TempStyle(dt,compcd,[Shift],Key_no,Style,[Desc],Line_No,OP,OP_OT,Wrk_Hr,Wrk_Hr_OT,time_per,ProdQty) ";
            str += " values('" + Sr.dt + "','" + Sr.compcd + "','" + Sr.Shift + "','" + Sr.Key_no
                + "','" + Sr.Style + "','" + Sr.Desc + "','" + Sr.Line_No + "','" + Sr.OP + "','" + Sr.OP_OT
                + "','" + Sr.Wrk_Hr + "','" + Sr.Wrk_Hr_OT + "','" + Sr.time_per + "','" + Sr.ProdQty + "') ";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        str = "sp_PlanManual '" + compcd + "', '" + Shift + "' ,'" + Date + "'";
        DataTable dt = SqlHelper.ExecuteDataset(cs, CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }
        return rows;
    }

    [WebMethod]
    public static int SaveManualPlan(IE_CST_TempStyle[] Manual_Plan)
    {
        int ret = 0;
        string str = "";
        foreach (IE_CST_TempStyle IE in Manual_Plan.ToList())
        {
            if (IE.ManualPlan == "1")
            {
                str = " insert into Ol_FR_PlaningData(PlanDate,CompCode,Line,StyleNo,PLanQty,No_of_hours,Eff,No_of_Operator,Style,Key_Number,ManualEntry,description,Days)";
                str += "values ('" + IE.dt + "','" + IE.compcd + "','" + IE.Line_No + "','" + IE.StyleNo + "','" + IE.PlanPCS + "','" + IE.Wrk_Hr
                    + "','" + IE.Eff + "','" + IE.OP + "','" + IE.Style + "','" + IE.Key_no + "',1,'" + IE.Desc + "','" + IE.Days + "')";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                           , CommandType.Text, str);
            }

            if ((IE.OldSMV == "" || IE.OldSMV == "0") && IE.SAM != "" && IE.SAM != "0")
            {
                str = " Update Export_ORder Set SMV = '" + IE.SAM + "' where key_Number = '" + IE.Key_no + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                       , CommandType.Text, str);

                str = " Update Export_ORder_Detail Set SMV = '" + IE.SAM + "' where key_Number = '" + IE.Key_no + "' and Style = '" + IE.Style + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                       , CommandType.Text, str);
            }

        }
        return ret;
    }

    [WebMethod]
    public static int SaveLineSetting(IE_CST_TempStyle[] LineSetting, string Date, string compcd, string Shift)
    {
        int ret = 0;
        string str = "";
        str = " Delete from Production where Ch_Ord_Dt = '" + Date + "' and CID = 1 and Compcode = '" +
            compcd + "' and PoprocessType = 5 and[lineNo] in (Select id from[lineNo] L where Compcode = '" +
            compcd + "'  and LineClose = 0 and((L.FloorCheck = 1 and L.[FLOOR] = '" + Shift + "') or isnull(L.FloorCheck,0) = 0) ) ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                          , CommandType.Text, str);
        foreach (IE_CST_TempStyle IE in LineSetting.ToList())
        {
            str = " Declare @EdpNo varchar(50)  ";
            str += "  Select  top 1 @EdpNo = EDP_NUMBER from Export_Order_Detail where KEY_NUMBER= '" + IE.Key_no + "' and STYLE = '" + IE.Style + "' ";
            str += " insert into Production([year],Ch_Ord_Dt,CompCode,poProcessType,party,keyNo,edpNo,[lineNo],CID,LineSetting,GimsUsr,Add_UserName) ";
            str += "values (Year('" + IE.dt + "'),'" + IE.dt + "','" + IE.compcd + "',5,0,'" + IE.Key_no + "',@EdpNo,'" + IE.Line_No + "',1,1,'" + HttpContext.Current.Session["LoginName"]
                + "','" + HttpContext.Current.Session["LoginName"] + "')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                       , CommandType.Text, str);
        }
        return ret;
    }


    #region "IE"::"CLASS"
    public class IE_Class
    {
        public string section { get; set; }
        public string tblRoId { get; set; }
        public string dt { get; set; }
        public string shift { get; set; }
        public string compCd { get; set; }
        public string deptId { get; set; }
        public string dept { get; set; }
        public string grdRoId { get; set; }
        public string descrip1 { get; set; }
        public string descrip2 { get; set; }
        public string descrip3 { get; set; }
        public string DesType { get; set; }
        public string RowID { get; set; }
        public string Designation { get; set; }
        public string col1 { get; set; }
        public string col2 { get; set; }
        public string col3 { get; set; }
        public string col4 { get; set; }
        public string col5 { get; set; }
        public string col6 { get; set; }
        public string col7 { get; set; }
        public string col8 { get; set; }
        public string col9 { get; set; }
        public string col10 { get; set; }
        public string col11 { get; set; }
        public string col12 { get; set; }
        public string col13 { get; set; }
        public string col14 { get; set; }
        public string col15 { get; set; }
        public string col16 { get; set; }
        public string col17 { get; set; }
        public string col18 { get; set; }
        public string col19 { get; set; }
        public string col20 { get; set; }
        public string col21 { get; set; }
        public string col22 { get; set; }
        public string col23 { get; set; }
        public string col24 { get; set; }
        public string col25 { get; set; }
        public string col26 { get; set; }
        public string col27 { get; set; }
        public string col28 { get; set; }
        public string ContCost { get; set; }
        public string ForAllLines { get; set; }
        public string FixSal { get; set; }
        public string per_Pcs { get; set; }
        public string Lock { get; set; }
        public string others_total { get; set; }
        public string others_salary { get; set; }
        public string others_ot { get; set; }
        public string Type { get; set; }
        public string P_type { get; set; }
        public string Remarks { get; set; }
        public string Pads { get; set; }
        public string tot_line { get; set; }
        public string sncton_std { get; set; }
        public string ID { get; set; }
        public string IDVAL { get; set; }
        public string VALUES { get; set; }
        public string Mer_TargetCost { get; set; }
        public string OTEmp { get; set; }
        public string OTFixedEmp { get; set; }
        public string OT_R { get; set; }
        public string OtDurationWithDouble { get; set; }

        public string Basic { get; set; }
        public string PF_COUNT { get; set; }
        public string PF_Limit { get; set; }
        public string ESI_COUNT { get; set; }
        public string ESI_Limit { get; set; }
        public string ESI_OT { get; set; }
        public string BONUS_COUNT { get; set; }
        public string BONUS_Limit { get; set; }
        public string Gratuity_COUNT { get; set; }

    }
    public class IE_Header
    {

        public string col1 { get; set; }
        public string col2 { get; set; }
        public string col3 { get; set; }
        public string col4 { get; set; }
        public string col5 { get; set; }
        public string col6 { get; set; }
        public string col7 { get; set; }
        public string col8 { get; set; }
        public string col9 { get; set; }
        public string col10 { get; set; }
        public string col11 { get; set; }
        public string col12 { get; set; }
        public string col13 { get; set; }
        public string col14 { get; set; }
        public string col15 { get; set; }
        public string col16 { get; set; }
        public string col17 { get; set; }
        public string col18 { get; set; }
        public string col19 { get; set; }
        public string col20 { get; set; }
        public string col21 { get; set; }
        public string col22 { get; set; }
        public string col23 { get; set; }
        public string col24 { get; set; }
        public string col25 { get; set; }
        public string col26 { get; set; }
        public string col27 { get; set; }
        public string col28 { get; set; }
        public string ID { get; set; }


    }
    public class IelineStyle
    {

        public string compCd { get; set; }
        public string tblRoId { get; set; }
        public string colnum { get; set; }
        public string prod_pcs { get; set; }
        public string time_percent { get; set; }
        public string style_id { get; set; }
        public string style { get; set; }
        public string Other { get; set; }
        public string Key_no { get; set; }
        public string mc_no { get; set; }
        public string ContCost { get; set; }
        public string Sam { get; set; }
        public string dt { get; set; }
        public string Dept { get; set; }
        public string Shift { get; set; }
        public string ConsCost { get; set; }
        public string ExcludeCost { get; set; }
        public string Description { get; set; }
        public string ID { get; set; }
        public string TargetCost_Merch { get; set; }
        public string ContCostType { get; set; }

    }

    public class IE_CST_TempStyle
    {

        public string dt { get; set; }
        public string compcd { get; set; }
        public string Shift { get; set; }
        public string Key_no { get; set; }
        public string Style { get; set; }
        public string StyleNo { get; set; }
        public string Desc { get; set; }
        public string Line_No { get; set; }
        public string OP { get; set; }
        public string OP_OT { get; set; }
        public string Wrk_Hr { get; set; }
        public string Wrk_Hr_OT { get; set; }
        public string time_per { get; set; }
        public string ProdQty { get; set; }
        public string Eff { get; set; }
        public string PlanPCS { get; set; }
        public string Days { get; set; }
        public string SAM { get; set; }
        public string OldSMV { get; set; }
        public string ManualPlan { get; set; }
        public string EDP_NUMBER { get; set; }
    }

    public class SetLock
    {
        public string ID { get; set; }
    }
    #endregion

}