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

public partial class ExportOrder_Entry_OperationBreak_OperationBreak : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string Compcode = string.Empty;
        string UName = string.Empty;
        string Buyer = "0";
        string Style = "0";
        string Key_Number = "";

        Compcode = Session["CookieConnection"].ToString();
        UName = Session["LoginName"].ToString();
        CompanyName = Session["CompanyName"].ToString();
        softUserName = Request.UserHostAddress;
        CompID = Session["CompanyID"].ToString();

        if (Request.QueryString["Buyer"] != null)
        {
            Buyer = Request.QueryString["Buyer"].ToString();
        }
        if (Request.QueryString["Style"] != null)
        {
            Style = Request.QueryString["Style"].ToString();
        }
        if (Request.QueryString["Key_Number"] != null)
        {
            Key_Number = Request.QueryString["Key_Number"].ToString();
        }
        if (Request.QueryString["Compcode"] != null)
        {
            Compcode = Request.QueryString["Compcode"].ToString();
        }

        string OB_Stage = "", Garment="";
        string str = " Select top 1 (isnull(OB_Stage,'')) OB_Stage,Garment from TALinePlanMaster where STYLE = " + Style + " and buyer =" + Buyer + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            OB_Stage = dt.Rows[0][0].ToString();
            Garment = dt.Rows[0][1].ToString();
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnloadJsOparationBreak('" + Compcode + "','" + UName + "','" + CompanyName + "','"
            + softUserName + "','" + CompID + "','" + Buyer + "','" + Style + "','" + Key_Number + "','" + OB_Stage + "','" + Garment + "');", true);
    }

    #region "Save Operation"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string IE_Operation(string Operation)
    {
        string Qty = "0";
        string strget = String.Empty;
        strget = " Select * from operation where OPDesc ='"+ Operation + "' and Department =5 ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        if (dt.Rows.Count == 0)
        {
            strget = " insert into operation(Department,OPDesc) values(5,'" + Operation + "')  SELECT SCOPE_IDENTITY() ";
            Qty = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).ToString();
        }
        return Qty;
    }
    #endregion

    #region "Process"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] BindProcess()
    {
        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;
        strget = "Sp_TALineProcessDetails_OB 2";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["CODE"].ToString().ToUpper();
            Obj.VALUES = dtrow["JOB"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "IE_TargetCost"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string IE_TargetCost(string Total)
    {
        string Qty = "0";
        string strget = String.Empty;
        strget = "select top 1 isnull(Cost,0) Cost from IE_Target_Cost where  " + Total + " < ToQty order by id";
      //  DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        //if (dt.Rows.Count > 0)
        //{
        //    Qty = dt.Rows[0]["Cost"].ToString();
        //}
        return Qty;
    }
    #endregion

    #region "SECTION"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] BindSECTION(string CompCode)
    {

        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;
        strget = "Sp_OparationBreak 2,'" + CompCode + "',''";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["Section"].ToString().ToUpper();
            Obj.VALUES = dtrow["Section"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "OPERATION"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] Bindoperation(string SearchText, string CompCode, string Tasrno, string Type)
    {
        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;
        if (SearchText != "" || Type == "0")
        {
            strget = "Sp_OparationBreak 6,'','" + SearchText + "'";
        }
        else
        {
            strget = "Sp_OparationBreak 3,'" + CompCode + "',''," + Tasrno + "";
        }
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["OPDesc"].ToString().ToUpper();
            Obj.VALUES = dtrow["OPDesc"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "MAC TYPE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] BindMacType(string CompCode)
    {

        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;
        strget = "Sp_OparationBreak 4,'" + CompCode + "',''";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["MachineType"].ToString().ToUpper();
            Obj.VALUES = dtrow["MachineType"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "Attach"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] BindAttach(string CompCode)
    {

        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;
        strget = "Sp_OparationBreak 5,'" + CompCode + "',''";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["SplAttach"].ToString().ToUpper();
            Obj.VALUES = dtrow["SplAttach"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "BUYRE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] BindBuyer(string Type, string CompCode)
    {
        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;
        if (Type == "1")
        {
            strget = "Sp_TALinePlanMaster_ADD_Edit 1,'" + CompCode + "',''";
        }
        else
        {
            strget = "Sp_TALinePlanMaster_ADD_Edit 2,'" + CompCode + "',''";
        }
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["Id"].ToString().ToUpper();
            Obj.VALUES = dtrow["buyer"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "STYLE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] BindStyle(string Type, string BuyerID, string CompCode)
    {
        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;
        if (Type == "1")
        {
            strget = "Sp_TALinePlanMaster_ADD_Edit 3,'" + CompCode + "','" + BuyerID + "'";
        }
        else
        {
            strget = "Sp_TALinePlanMaster_ADD_Edit 4,'" + CompCode + "','" + BuyerID + "'";
        }
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["id"].ToString().ToUpper();
            Obj.VALUES = dtrow["Styleno"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "DESCRIPTION"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] BindDESCRIPTION(string Type, string BuyerID, string StyleID, string CompCode)
    {

        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;
        if (Type == "1")
        {
            strget = "Sp_TALinePlanMaster_ADD_Edit 5,'" + CompCode + "','" + BuyerID + "','" + StyleID + "'";
        }
        else
        {
            strget = "Sp_TALinePlanMaster_ADD_Edit 6,'" + CompCode + "','" + BuyerID + "','" + StyleID + "'";
        }
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["DESCRIPTION"].ToString().ToUpper();
            Obj.VALUES = dtrow["DESCRIPTION"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "OB STAGE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl[] BindOBStage(string Type, string BuyerID, string StyleID, string CompCode, string DESC)
    {

        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl> details = new List<OparationBreak_Cl>();
        string strget = String.Empty;

        strget = "Sp_TALinePlanMaster_ADD_Edit 10,'" + CompCode + "','" + BuyerID + "','" + StyleID + "','" + DESC + "'";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl Obj = new OparationBreak_Cl();
            Obj.IDVAL = dtrow["OB_Stage"].ToString().ToUpper();
            Obj.VALUES = dtrow["OB_Stage"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "OPARATION" :: BREAK
    [WebMethod]
    public static List<Dictionary<string, object>> OparationBreak(string Type, string BuyerID, string StyleID, string CompCode, string DESC, string ObStage)
    {
        DataTable dt = null;
        string strget = "";
        if (Type == "1")
        {
            strget = "";
        }
        else
        {
            strget = "Sp_TALinePlanMaster_ADD_Edit 8,'" + CompCode + "','" + BuyerID + "','" + StyleID + "','" + DESC + "','" + ObStage + "'";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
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
        return rows;
    }

    [WebMethod]
    public static List<Dictionary<string, object>> ProcessFlow(string TASrno, string CompCode)
    {
        DataTable dt = null;
        string strget = "";
        strget = "Sp_TALineProcessDetails_OB 1,'" + TASrno + "','" + CompCode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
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
        return rows;
    }
    #endregion

    #region "Print / Color" ::
    [WebMethod]
    public static List<Dictionary<string, object>> GridPrintColor(string BuyreID, string DDLStyle, string DDLGarment, string Compcode)
    {
        DataTable dt = null;
        string strget = "";
        //strget = "Sp_TALinePlanMaster_ADD_Edit 7,'GG236','" + BuyreID + "','" + DDLStyle + "','" + DDLGarment + "'";
        strget = "Sp_TALinePlanMaster_ADD_Edit 7,'" + Compcode + "','" + BuyreID + "','" + DDLStyle + "','" + DDLGarment + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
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
        return rows;
    }
    #endregion
    #region "TALinePlanMaster"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OparationBreak_Cl_Master[] TALinePlanMasterEdit(string Type, string BuyerID, string StyleID, string CompCode, string DESC, string ObStage)
    {

        DataTable dtPremises = new DataTable();
        List<OparationBreak_Cl_Master> details = new List<OparationBreak_Cl_Master>();
        string strget = String.Empty;
        strget = "Sp_TALinePlanMaster_ADD_Edit 9,'" + CompCode + "','" + BuyerID + "','" + StyleID + "','" + DESC + "','" + ObStage + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OparationBreak_Cl_Master Obj = new OparationBreak_Cl_Master();
            Obj.TotalHeads = dtrow["TotalHeads"].ToString().ToUpper();
            Obj.SMV = dtrow["SMV"].ToString().ToUpper();
            Obj.compcode = dtrow["compcode"].ToString().ToUpper();
            Obj.Eff = dtrow["Eff"].ToString().ToUpper();
            Obj.Helper = dtrow["Helper"].ToString().ToUpper();
            Obj.UserName = dtrow["UserName"].ToString().ToUpper();
            Obj.DailyTarget = dtrow["DailyTarget"].ToString().ToUpper();
            Obj.TargetHR = dtrow["TargetHR"].ToString().ToUpper();
            Obj.MachineCount = dtrow["MachineCount"].ToString().ToUpper();
            Obj.PlannedMinute = dtrow["PlannedMinute"].ToString().ToUpper();
            Obj.Entry_dt = dtrow["Entry_dt"].ToString().ToUpper();
            Obj.Hours = dtrow["Hours"].ToString().ToUpper();
            Obj.Per_Min_Cost = dtrow["Per_Min_Cost"].ToString().ToUpper();
            Obj.TargetEff = dtrow["TargetEff"].ToString().ToUpper();
            Obj.TargetCost = dtrow["TargetCost"].ToString().ToUpper();
            Obj.TASrno = dtrow["TASrno"].ToString().ToUpper();
            Obj.OB_Final = dtrow["OB_Final"].ToString().ToUpper();
            Obj.OB_Stage = dtrow["OB_Stage"].ToString().ToUpper();
            Obj.Mer_TargetCost = dtrow["Mer_TargetCost"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion
    #region "SAVE::UPDATE
    [WebMethod]
    public static int TALinePlanMaster(OparationBreak_Cl[] OparationBreak_Cl, ProcessFlow_cl[] ProcessFlow_cl, string Type, string TASrno, string Garment, string UserName, string buyer
        , string style, string compcode, string SMV, string Eff, string DailyTarget, string TargetHR, string MachineCount, string PlannedMinute
        , string Helper, string Entry_dt, string Hours, string Update_Dt, string OB_Stage, string Per_Min_Cost, string TargetEff, string TargetCost, string OB_Final, string ProcFlow, string Mer_TargetCost)
    {
        int ret = 0;
        string Mret = "0";
        string AlogID = "0";
        string BlogId = "0";
        int CheckLog = 0;
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        string CUserName = Environment.UserName;

        ip = addr[1].ToString();

        if (Type == "1")
        {
            string Check = "select OB_Stage from TALinePlanMaster where buyer=" + buyer + " and style=" + style + " and Garment='" + Garment + "' and compcode='" + compcode + "' and OB_Stage='" + OB_Stage + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Check).Tables[0];
            if (dt.Rows.Count > 0)
            {
                ret = 88;
                return ret;
            }
        }

        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[26];
            paramsToStore[0] = new SqlParameter("@Type", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt64(Type);
            paramsToStore[1] = new SqlParameter("@TASrno", SqlDbType.Int);
            paramsToStore[1].Value = Convert.ToInt64(TASrno);
            paramsToStore[2] = new SqlParameter("@Garment", SqlDbType.VarChar);
            paramsToStore[2].Value = Garment;
            paramsToStore[3] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToStore[3].Value = UserName;
            paramsToStore[4] = new SqlParameter("@buyer", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt64(buyer);
            paramsToStore[5] = new SqlParameter("@style", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt64(style);
            paramsToStore[6] = new SqlParameter("@compcode", SqlDbType.VarChar);
            paramsToStore[6].Value = compcode;
            paramsToStore[7] = new SqlParameter("@SMV", SqlDbType.Float);
            paramsToStore[7].Value = float.Parse(SMV);
            paramsToStore[8] = new SqlParameter("@Eff", SqlDbType.Float);
            paramsToStore[8].Value = float.Parse(Eff);
            paramsToStore[9] = new SqlParameter("@DailyTarget", SqlDbType.Float);
            paramsToStore[9].Value = Convert.ToDouble(DailyTarget);
            paramsToStore[10] = new SqlParameter("@TargetHR", SqlDbType.Float);
            paramsToStore[10].Value = Convert.ToDouble(TargetHR);
            paramsToStore[11] = new SqlParameter("@MachineCount", SqlDbType.Float);
            paramsToStore[11].Value = Convert.ToDouble(MachineCount);
            paramsToStore[12] = new SqlParameter("@PlannedMinute", SqlDbType.Float);
            paramsToStore[12].Value = Convert.ToDouble(PlannedMinute);
            paramsToStore[13] = new SqlParameter("@Helper", SqlDbType.Float);
            paramsToStore[13].Value = Convert.ToDouble(Helper);
            paramsToStore[14] = new SqlParameter("@Entry_dt", SqlDbType.VarChar);
            paramsToStore[14].Value = Entry_dt;
            paramsToStore[15] = new SqlParameter("@Hours", SqlDbType.Float);
            paramsToStore[15].Value = Convert.ToDouble(Hours);
            paramsToStore[16] = new SqlParameter("@OB_Stage", SqlDbType.VarChar);
            paramsToStore[16].Value = OB_Stage;
            paramsToStore[17] = new SqlParameter("@Per_Min_Cost", SqlDbType.Float);
            paramsToStore[17].Value = Convert.ToDouble(Per_Min_Cost);
            paramsToStore[18] = new SqlParameter("@TargetEff", SqlDbType.Float);
            paramsToStore[18].Value = Convert.ToDouble(TargetEff);
            paramsToStore[19] = new SqlParameter("@TargetCost", SqlDbType.Float);
            paramsToStore[19].Value = Convert.ToDouble(TargetCost);
            paramsToStore[20] = new SqlParameter("@OB_Final", SqlDbType.Char);
            paramsToStore[20].Value = OB_Final;
            paramsToStore[21] = new SqlParameter("@Tran_Type", SqlDbType.VarChar);
            paramsToStore[21].Value = "Before";
            paramsToStore[22] = new SqlParameter("@Tran_CompName", SqlDbType.VarChar);
            paramsToStore[22].Value = strHostName + '-' + ip; ;
            paramsToStore[23] = new SqlParameter("@Tran_SUserName", SqlDbType.VarChar);
            paramsToStore[23].Value = UserName.ToUpper();
            paramsToStore[24] = new SqlParameter("@Tran_CUserName", SqlDbType.VarChar);
            paramsToStore[24].Value = CUserName.ToUpper();
            paramsToStore[25] = new SqlParameter("@Mer_TargetCost", SqlDbType.Float);
            paramsToStore[25].Value = float.Parse(Mer_TargetCost);

            DataTable dtret = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_TALinePlanMaster_Insert", paramsToStore).Tables[0];
            if (dtret.Rows.Count > 0)
            {
                Mret = dtret.Rows[0]["TblId"].ToString();
                BlogId = dtret.Rows[0]["BlogId"].ToString();
                AlogID = dtret.Rows[0]["AlogId"].ToString();
            }

            if (Type == "2")
            {

                string LOg = "Sp_TALinePlanDetails_Log '2','" + BlogId + "','" + strHostName + '-' + ip + "','" + UserName.ToUpper() + "','" + CUserName.ToUpper() + "','" + compcode + "','" + TASrno + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LOg);

                string Delete = "delete from TALinePlanDetails where TASrno = '" + TASrno + "' and compcode='" + compcode + "'";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Delete);
                if (ProcessFlow_cl.Length > 0)
                {
                    string Delete1 = "delete from TALineProcessDetails where TASrno = '" + TASrno + "' and compcode='" + compcode + "'";
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Delete1);
                }
                Type = "1";
                Mret = TASrno;
            }

            foreach (OparationBreak_Cl Cmp in OparationBreak_Cl.ToList())
            {
                if (Cmp.Operation != "")
                {
                    SqlParameter[] paramsToStoreD = new SqlParameter[26];
                    paramsToStoreD[0] = new SqlParameter("@type", SqlDbType.Int);
                    paramsToStoreD[0].Value = Convert.ToInt64(Type);
                    paramsToStoreD[1] = new SqlParameter("@TASrno", SqlDbType.Int);
                    paramsToStoreD[1].Value = Convert.ToInt64(Mret);
                    paramsToStoreD[2] = new SqlParameter("@Sno", SqlDbType.Int);
                    paramsToStoreD[2].Value = Convert.ToInt64(Cmp.Sno);
                    paramsToStoreD[3] = new SqlParameter("@Operation", SqlDbType.VarChar);
                    paramsToStoreD[3].Value = Cmp.Operation;
                    paramsToStoreD[4] = new SqlParameter("@MacType", SqlDbType.VarChar);
                    paramsToStoreD[4].Value = Cmp.MacType;
                    paramsToStoreD[5] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                    paramsToStoreD[5].Value = Cmp.Remarks;
                    paramsToStoreD[6] = new SqlParameter("@SMV", SqlDbType.Decimal);
                    paramsToStoreD[6].Value = Convert.ToDouble(Cmp.SMV); ;
                    paramsToStoreD[7] = new SqlParameter("@UserName", SqlDbType.VarChar);
                    paramsToStoreD[7].Value = UserName;
                    paramsToStoreD[8] = new SqlParameter("@compcode", SqlDbType.VarChar);
                    paramsToStoreD[8].Value = compcode;
                    paramsToStoreD[9] = new SqlParameter("@Section", SqlDbType.VarChar);
                    paramsToStoreD[9].Value = Cmp.Section;
                    paramsToStoreD[10] = new SqlParameter("@SPLAttach", SqlDbType.VarChar);
                    paramsToStoreD[10].Value = Cmp.SPLAttach;
                    paramsToStoreD[11] = new SqlParameter("@Req_Machine", SqlDbType.Decimal);
                    paramsToStoreD[11].Value = Convert.ToDouble(Cmp.Req_Machine);
                    paramsToStoreD[12] = new SqlParameter("@Act_Machine", SqlDbType.Decimal);
                    paramsToStoreD[12].Value = Convert.ToDouble(Cmp.Act_Machine);
                    paramsToStoreD[13] = new SqlParameter("@Manual_SMV", SqlDbType.Decimal);
                    paramsToStoreD[13].Value = Convert.ToDouble(Cmp.Manual_SMV);
                    paramsToStoreD[14] = new SqlParameter("@Req_Man", SqlDbType.Decimal);
                    paramsToStoreD[14].Value = Convert.ToDouble(Cmp.Req_Man);
                    paramsToStoreD[15] = new SqlParameter("@Act_Man", SqlDbType.Decimal);
                    paramsToStoreD[15].Value = Convert.ToDouble(Cmp.Act_Man);
                    paramsToStoreD[16] = new SqlParameter("@Pot_Cap", SqlDbType.Decimal);
                    paramsToStoreD[16].Value = Convert.ToDouble(Cmp.Pot_Cap);
                    paramsToStoreD[17] = new SqlParameter("@SPLAttach_Code", SqlDbType.VarChar);
                    paramsToStoreD[17].Value = Cmp.SPLAttach_Code;
                    paramsToStoreD[18] = new SqlParameter("@GroupSno", SqlDbType.Int);
                    paramsToStoreD[18].Value = Convert.ToInt64(Cmp.GroupSno);
                    paramsToStoreD[19] = new SqlParameter("@Tran_Type", SqlDbType.VarChar);
                    paramsToStoreD[19].Value = "Before";
                    paramsToStoreD[20] = new SqlParameter("@Tran_CompName", SqlDbType.VarChar);
                    paramsToStoreD[20].Value = strHostName + '-' + ip;
                    paramsToStoreD[21] = new SqlParameter("@Tran_SUserName", SqlDbType.VarChar);
                    paramsToStoreD[21].Value = UserName.ToUpper();
                    paramsToStoreD[22] = new SqlParameter("@Tran_CUserName", SqlDbType.VarChar);
                    paramsToStoreD[22].Value = CUserName.ToUpper();
                    paramsToStoreD[23] = new SqlParameter("@ATASrnoLog", SqlDbType.Int);
                    paramsToStoreD[23].Value = Convert.ToUInt64(AlogID);
                    paramsToStoreD[24] = new SqlParameter("@BTASrnoLog", SqlDbType.Int);
                    paramsToStoreD[24].Value = Convert.ToUInt64(BlogId);
                    paramsToStoreD[25] = new SqlParameter("@OP_Type", SqlDbType.VarChar);
                    paramsToStoreD[25].Value = Cmp.OP_Type;

                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Insert_TALinePlanDetails", paramsToStoreD);

                }
                CheckLog = ret;

            }
            string LOgg = "Sp_TALinePlanDetails_Log '1','" + AlogID + "','" + strHostName + '-' + ip + "','" + UserName.ToUpper() + "','" + CUserName.ToUpper() + "','" + compcode + "','" + Mret + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LOgg);
            if (CheckLog != 0)
            {
                string Exue = "Sp_Update_SMV_EO " + Mret + ",'" + compcode + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Exue);

            }

            if (ProcessFlow_cl.Length > 0)
            {
                foreach (ProcessFlow_cl Cmp in ProcessFlow_cl.ToList())
                {
                    SqlParameter[] paramsToStoreD = new SqlParameter[7];
                    paramsToStoreD[0] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStoreD[0].Value = Convert.ToInt64(3);
                    paramsToStoreD[1] = new SqlParameter("@TASrno", SqlDbType.Int);
                    paramsToStoreD[1].Value = Convert.ToInt64(Mret);
                    paramsToStoreD[2] = new SqlParameter("@Sno", SqlDbType.Int);
                    paramsToStoreD[2].Value = Convert.ToInt64(Cmp.Sno);
                    paramsToStoreD[3] = new SqlParameter("@JobCode", SqlDbType.Int);
                    paramsToStoreD[3].Value = Convert.ToInt64(Cmp.JobCode);
                    paramsToStoreD[4] = new SqlParameter("@TargetCost", SqlDbType.Int);
                    paramsToStoreD[4].Value = Convert.ToInt64(Cmp.TargetCost);
                    paramsToStoreD[5] = new SqlParameter("@Process_Final", SqlDbType.VarChar);
                    paramsToStoreD[5].Value = Cmp.Process_Final;
                    paramsToStoreD[6] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                    paramsToStoreD[6].Value = compcode;

                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_TALineProcessDetails_OB", paramsToStoreD);

                }

            }


        }
        catch
        {
            if (Type != "2")
            {
                string Delete = "delete from TALinePlanMaster where TASrno = '" + Mret + "' and compcode='" + compcode + "'";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Delete);
                string Delete1 = "delete from TALineProcessDetails where TASrno = '" + Mret + "' and compcode='" + compcode + "'";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Delete1);
                ret = 0;
            }

        }
        return ret;

    }

    #endregion
    #region "DELETE
    [WebMethod]
    public static int DeleteMasterAnddetails(string TASrno, string compcode)
    {
        int ret = 0;

        string Delete = "delete from TALinePlanMaster where TASrno = '" + TASrno + "' and compcode='" + compcode + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Delete);
        string Delete1 = "delete from TALinePlanDetails where TASrno = '" + TASrno + "' and compcode='" + compcode + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Delete1);
        return ret;

    }

    #endregion
    #region "Session_Expired"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Session_Expired()
    {
        //  Session["CookieConnection"].ToString();
        // Session["LoginName"].ToString();
        //Session["CompanyName"].ToString();

        string ret = "1";
        if (HttpContext.Current.Session["CookieConnection"] == null)
        {
            ret = "0";
        }

        return ret.ToString();
    }
    #endregion
    #region "All"::"Class"
    public class OparationBreak_Cl
    {

        public string TASrno { get; set; }
        public string Sno { get; set; }
        public string Side { get; set; }
        public string Operation { get; set; }
        public string MacType { get; set; }
        public string Remarks { get; set; }
        public string SMV { get; set; }
        public string TargetPercent { get; set; }
        public string ActTarget { get; set; }
        public string Heads { get; set; }
        public string TypeofSeam { get; set; }
        public string colourtemp { get; set; }
        public string length { get; set; }
        public string waist { get; set; }
        public string repeat { get; set; }
        public string Total { get; set; }
        public string Companytemp { get; set; }
        public string Unittemp { get; set; }
        public string UserName { get; set; }
        public string Machine { get; set; }
        public string DateTimeStamp { get; set; }
        public string DateTimeStampNo { get; set; }
        public string colour { get; set; }
        public string compcode { get; set; }
        public string Section { get; set; }
        public string SPLAttach { get; set; }
        public string Req_Machine { get; set; }
        public string Act_Machine { get; set; }
        public string Manual_SMV { get; set; }
        public string Req_Man { get; set; }
        public string Act_Man { get; set; }
        public string Pot_Cap { get; set; }
        public string SPLAttach_Code { get; set; }
        public string GroupSno { get; set; }
        public string IDVAL { get; set; }
        public string VALUES { get; set; }
        public string OP_Type { get; set; }

    }
    public class ProcessFlow_cl
    {

        public string TASrno { get; set; }
        public string Sno { get; set; }
        public string JobCode { get; set; }
        public string TargetCost { get; set; }
        public string Process_Final { get; set; }
    }
    public class OparationBreak_Cl_Master
    {
        public string Type { get; set; }
        public string TASrno { get; set; }
        public string Buyertemp { get; set; }
        public string Styletemp { get; set; }
        public string Garment { get; set; }
        public string PoQty { get; set; }
        public string DailyOutput { get; set; }
        public string DaysPerLine { get; set; }
        public string ToFinish { get; set; }
        public string NoOfLines { get; set; }
        public string ActTargetPerc { get; set; }
        public string Companytemp { get; set; }
        public string Unittemp { get; set; }
        public string UserName { get; set; }
        public string Machine { get; set; }
        public string DateTimeStamp { get; set; }
        public string DatetimeStampNo { get; set; }
        public string buyer { get; set; }
        public string style { get; set; }
        public string compcode { get; set; }
        public string TotalHeads { get; set; }
        public string SMV { get; set; }
        public string Eff { get; set; }
        public string DailyTarget { get; set; }
        public string TargetHR { get; set; }
        public string MachineCount { get; set; }
        public string PlannedMinute { get; set; }
        public string Helper { get; set; }
        public string Entry_dt { get; set; }
        public string Hours { get; set; }
        public string Mail_Flag { get; set; }
        public string Mail_Flag_Date { get; set; }
        public string PreSMV { get; set; }
        public string Update_Dt { get; set; }
        public string Update_Flag { get; set; }
        public string OB_Mail_flag { get; set; }
        public string OB_mail_Flag_date { get; set; }
        public string OB_Final { get; set; }
        public string OB_Stage { get; set; }
        public string Mer_TargetCost { get; set; }
        public string FlagSample { get; set; }
        public string Per_Min_Cost { get; set; }
        public string TargetEff { get; set; }
        public string TargetCost { get; set; }
        public string IDVAL { get; set; }
        public string VALUES { get; set; }

    }
    #endregion

}