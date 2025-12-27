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

public partial class Production_New_View_Palla_PallaStyleBalanceLineWise : System.Web.UI.Page
{

    #region "Web" "Service"
    CommanClass commanclass = new CommanClass();
    CommonProduction Cl_Production = new CommonProduction();
    #endregion

    #region "Page_Load"
    protected void Page_Load(object sender, EventArgs e)
    {        
        string Compcode = string.Empty;
        string DepartName = string.Empty;
        string dept_id = string.Empty;
        string LoginName = string.Empty;
        string ProcessType = string.Empty;
        string ActProType = string.Empty;
        if (Session["CookieConnection"] != null)
        {
            Compcode = Session["CookieConnection"].ToString();
        }
        if (Session["LoginName"] != null)
        {
            LoginName = Session["LoginName"].ToString();
        }
        if (Request.QueryString["dept_id"] != null && Request.QueryString["dept_id"] != "")
        {
            dept_id = Request.QueryString["dept_id"].ToString();
            DepartName = commanclass.GetProcess_Name(dept_id);
            ProcessType = Cl_Production.GetProcessType(dept_id);
            ActProType = GetActualProcesstype(dept_id);
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadData('" + dept_id + "','" + Compcode + "','" + DepartName + "','" + LoginName
            + "','" + ProcessType + "','" + ActProType + "','" + Session["CompanyID"].ToString() + "');", true);

    }
    #endregion
    #region "Bind" "Premises :"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] Premises(string Loginname)
    {
        DataTable dt = new DataTable();
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommonProduction Cl_Production = new CommonProduction();
        dt = Cl_Production.BindPremises(Loginname);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                PallCommonClass Obj = new PallCommonClass();
                Obj.PREMISES = dtrow["PREMISES"].ToString();
                Obj.CompCode = dtrow["CompCode"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }

    #endregion
    #region "Bind" "Date :"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] BindDate(string Dep_id, string CompCode)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        DataTable dt = new DataTable();

        CommonProduction Cl_Production = new CommonProduction();
        dt = Cl_Production.BindDaysList(Dep_id, CompCode);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                PallCommonClass Obj = new PallCommonClass();
                Obj.SDate = dtrow["DDate1"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }

    #endregion
    #region "Bind" "EnbType :"

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] BindEmbType()
    {

        List<PallCommonClass> details = new List<PallCommonClass>();
        DataTable dt = new DataTable();
        string str = "Sp_OlBindEmbType ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                PallCommonClass Obj = new PallCommonClass();
                Obj.EmbType = dtrow["EmbType"].ToString();
                Obj.EmbValue = dtrow["EmbValue"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }

    #endregion
    #region "Bind" "Grid Production"
    
    //public static List<Dictionary<string, object>> CommProductionGrd(string Dep_id, string Premises, string Styleid, string DDLType, string ProcessType)
    //{

    //    CommanClass commanclass = new CommanClass();
    //    DataTable Dtt = new DataTable();
    //    SqlParameter[] param = new SqlParameter[6];

    //    param[0] = new SqlParameter("@DeptId", SqlDbType.VarChar);
    //    param[0].Value = Dep_id;

    //    param[1] = new SqlParameter("@StyleId", SqlDbType.VarChar);
    //    param[1].Value = Styleid;

    //    param[2] = new SqlParameter("@key_number", SqlDbType.VarChar);
    //    param[2].Value = "";

    //    param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
    //    param[3].Value = Premises;

    //    param[4] = new SqlParameter("@EmbType", SqlDbType.VarChar);
    //    param[4].Value = DDLType;

    //    param[5] = new SqlParameter("@ProdType", SqlDbType.VarChar);
    //    param[5].Value = ProcessType;

    //    if (ProcessType == "ORDER" || ProcessType == "DISPATCH")
    //    {
    //        Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaorderBal", param).Tables[0];
    //    }
    //    else
    //    {

    //        Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaBal", param).Tables[0];

    //    }


    //    DataView dv = Dtt.DefaultView;
    //    dv.Sort = "BuyerName Asc";
    //    Dtt = dv.ToTable();

    //    List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
    //    Dictionary<string, object> row;
    //    if (Dtt.Rows.Count > 0)
    //    {
    //        foreach (DataRow dr in Dtt.Rows)
    //        {
    //            row = new Dictionary<string, object>();
    //            foreach (DataColumn col in Dtt.Columns)
    //            {
    //                row.Add(col.ColumnName, dr[col]);
    //            }
    //            rows.Add(row);
    //        }
    //    }

    //    return rows;
    //}
    #endregion
    #region "CommonClass"  "For all functions Production"
    public class PallCommonClass
    {

        public string PREMISES { get; set; }
        public string CompCode { get; set; }
        public string SDate { get; set; }
        public string EmbType { get; set; }
        public string EmbValue { get; set; }
        public string NAME { get; set; }
        public string ptyName { get; set; }
        public string Ch_Ord_No { get; set; }
        public string Ch_Ord_No1 { get; set; }
        public string stylename { get; set; }
        public string styleid { get; set; }
    }
    #endregion
    #region "Bind" "Check" "Session"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession(string CompCode, string LoginName, string dept_id)
    {
        string retVal = "1";


        if (CompCode == "" || CompCode == null || LoginName == null || LoginName == "" || dept_id == "" || dept_id == null)
        {
            retVal = "0";
        }
        else if (HttpContext.Current.Session.Count == 0)
        {
            retVal = "0";
        }

        else if (HttpContext.Current.Session.Count > 0)
        {
            retVal = "1";
        }

        return retVal;

    }
    #endregion
    #region "Edit" "Process"
    #region Bind Jobber :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] Jobber(string Dep_id, string Style, string Compcode, string Date, string EmbType)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommanClass commanclass = new CommanClass();
        string str = string.Empty;

        if (Style == "0")
        {
            str += "select * from (select '0' as ptyName, '- Select -' as NAME,0 Id union select  ";
            str += "ptyName,NAME,PTY_MT.ID from jobberPro left join  PTY_MT on PTY_MT.Id=jobberPro.ptyName";
            str += " left Join Production p on P.party=PTY_MT.Id ";
            str += "where  poProcessType = " + Dep_id + " and NAME is not null and NAME <> '' and P.Ch_Ord_Dt='" + Date + "' AND P.embType='" + EmbType + "')p order by NAME";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    PallCommonClass Obj = new PallCommonClass();
                    Obj.NAME = dtrow["NAME"].ToString();
                    Obj.ptyName = dtrow["ptyName"].ToString();
                    details.Add(Obj);
                }
            }
        }
        else
        {

            str += "  select * from(select '0' as Id, '- Select -' as NAME union select distinct PTY_MT.Id,PTY_MT.NAME  from Production left join PTY_MT on PTY_MT.Id=Production.party   ";
            str += "left join Export_Order_Detail eod on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
            str += " left join [STYLE] on [STYLE].id=eod.[STYLE] ";
            str += " where poProcessType='" + Dep_id + "'  and Production.CompCode='" + Compcode + "'  and eod.[STYLE]= 	'" + Style + "')p   order by NAME ";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    PallCommonClass Obj = new PallCommonClass();
                    Obj.NAME = dtrow["NAME"].ToString();
                    Obj.ptyName = dtrow["Id"].ToString();
                    details.Add(Obj);
                }
            }

        }


        return details.ToArray();
    }

    #endregion
    #region Bind Ch_Ord_No :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] Ch_Ord_No(string Dep_id, string CompCode, string Style, string Date, string EmdType)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommanClass commanclass = new CommanClass();
        string str = string.Empty;
        if (Style == "0")
        {
            str += " select distinct Ch_Ord_No from  Production";
            str += " where poProcessType=" + Dep_id + " and  Production.CompCode='" + CompCode + "' and Ch_Ord_Dt='" + Date + "' and Production.embType='" + EmdType + "'";
            str += " and Ch_Ord_No not in (select isnull(p.orderNo ,'') from Production p where Production.keyNo = p.keyNo)";
            str += " order by Ch_Ord_No desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    PallCommonClass Obj = new PallCommonClass();
                    Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                    Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                    details.Add(Obj);
                }
            }
        }
        else
        {
            str += " select distinct   Ch_Ord_No from Production   left join Export_Order_Detail eod on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
            str += " where poProcessType  ='" + Dep_id + "'    and  Production.CompCode='" + CompCode + "' and eod.STYLE ='" + Style + "' and Production.embType='" + EmdType + "'";
            str += " and Production.Ch_Ord_Dt='" + Date + "' and Ch_Ord_No not in (select isnull(p.orderNo ,'') from Production p where Production.keyNo = p.keyNo)";
            str += " order by Ch_Ord_No  desc";
            DataTable dtchallan = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dtchallan.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dtchallan.Rows)
                {
                    PallCommonClass Obj = new PallCommonClass();
                    Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                    Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                    details.Add(Obj);
                }
            }
        }


        return details.ToArray();
    }

    #endregion
    #region Bind Style :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] ChStyle(string Dep_id, string CompCode, string Date, string EmdType)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommanClass commanclass = new CommanClass();

        DataTable dt = new DataTable();
        string str = string.Empty;

        str += " select distinct eod.STYLE styleid,[STYLE].STYLENO stylename from Production inner join EXPORT_ORDER EO on EO.KEY_NUMBER = Production.keyNo and EO.ShippedStatus <> 1 ";
        str += " left join  Export_Order_Detail eod on eod.KEY_NUMBER =Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
        str += " left join [STYLE] on [STYLE].id=eod.[STYLE]  where poProcessType='" + Dep_id + "'   and production.CompCode='" + CompCode + "' ";
        if(EmdType != "")
        str += " and Production.embType='" + EmdType + "' ";
    //    str += " and Ch_Ord_No not in (select isnull(p.orderNo ,'') from Production p where Production.keyNo = p.keyNo)";
        str += " order by [STYLE].STYLENO desc  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                PallCommonClass Obj = new PallCommonClass();
                Obj.stylename = dtrow["stylename"].ToString();
                Obj.styleid = dtrow["styleid"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind JobbWiseCh_Ord_No :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] JobbWiseCh_Ord_No(string Dep_id, string Style, string DDLJobbr, string Compcode)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommanClass commanclass = new CommanClass();
        try
        {
            if (DDLJobbr != "0")
            {
                if (Style != "0")
                {
                    DataTable dt = new DataTable();
                    dt = commanclass.FillOrderNo(Style, DDLJobbr, Dep_id);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dtrow in dt.Rows)
                        {
                            PallCommonClass Obj = new PallCommonClass();
                            Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                            Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                            details.Add(Obj);
                        }
                    }
                }
                else if (Style == "0")
                {
                    DataTable dt = commanclass.GetOrderNo(Compcode, int.Parse(DDLJobbr), Dep_id);

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dtrow in dt.Rows)
                        {
                            PallCommonClass Obj = new PallCommonClass();
                            Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                            Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                            details.Add(Obj);
                        }
                    }
                }
            }
        }
        catch { }


        return details.ToArray();
    }

    #endregion
    #region Bind FindJobberChaNOWise :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string FindJobberChaNOWise(string ddl_ChallanNo, string dep_id)
    {
        string jobber = "";


        CommanClass commanclass = new CommanClass();
        DataTable dt = commanclass.GetJobberCodeBasedOnChallan(ddl_ChallanNo, dep_id);
        if (dt.Rows.Count > 0)
        {
            jobber = dt.Rows[0]["Id"].ToString();
        }

        return jobber;
    }

    #endregion
    #endregion
    #region "Actual" "Process"
    public string GetActualProcesstype(string Dept_id)
    {
        string str = "Select EmbType from ol_ProcessTab where ProcessCode='" + Dept_id + "'";
        string ProcessType = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return ProcessType;
    }
    #endregion

    #region  BindGrid
    public DataTable GetHourGird_new(string CompCode, string Date, string Depart, string Mode, string dept_name, string Emb_type)
    {
        DataTable dtRecipie = null;
        string str = "sp_SelectHourDateWiseProd_new '" + CompCode + "','" + Date + "'," + Depart + "," + Mode + " ,'" + dept_name + "','" + Emb_type + "' ";
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dtRecipie;
    }
    #endregion

    #region Methods : Add Total Row
    public void AddLastRow(DataTable dt)
    {
        if (dt.Rows.Count > 1)
        {


            DataRow dr_Total = dt.NewRow();

            #region Set Initial Value To Cells
            try
            {
                dr_Total["Compcode"] = "Total";
            }
            catch
            {
            }
            try
            { dr_Total["H1"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H2"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H3"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H4"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H5"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H6"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H7"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H8"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H9"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H10"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H11"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["H12"] = "0"; }
            catch
            {
            }
            try
            { dr_Total["Total"] = "0"; }
            catch
            {
            }

            #endregion
            dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

            int Count = dt.Rows.Count;
            for (int i = 0; i < Count - 1; i++)
            {
                #region set Total Manpoer row values
                try
                {
                    dt.Rows[Count - 1]["H1"] = (Convert.ToInt32(dt.Rows[Count - 1]["H1"]) + Convert.ToInt32(dt.Rows[i]["H1"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H2"] = (Convert.ToInt32(dt.Rows[Count - 1]["H2"]) + Convert.ToInt32(dt.Rows[i]["H2"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H3"] = (Convert.ToInt32(dt.Rows[Count - 1]["H3"]) + Convert.ToInt32(dt.Rows[i]["H3"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H4"] = (Convert.ToInt32(dt.Rows[Count - 1]["H4"]) + Convert.ToInt32(dt.Rows[i]["H4"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H5"] = (Convert.ToInt32(dt.Rows[Count - 1]["H5"]) + Convert.ToInt32(dt.Rows[i]["H5"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H6"] = (Convert.ToInt32(dt.Rows[Count - 1]["H6"]) + Convert.ToInt32(dt.Rows[i]["H6"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H7"] = (Convert.ToInt32(dt.Rows[Count - 1]["H7"]) + Convert.ToInt32(dt.Rows[i]["H7"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H8"] = (Convert.ToInt32(dt.Rows[Count - 1]["H8"]) + Convert.ToInt32(dt.Rows[i]["H8"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H9"] = (Convert.ToInt32(dt.Rows[Count - 1]["H9"]) + Convert.ToInt32(dt.Rows[i]["H9"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H10"] = (Convert.ToInt32(dt.Rows[Count - 1]["H10"]) + Convert.ToInt32(dt.Rows[i]["H10"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H11"] = (Convert.ToInt32(dt.Rows[Count - 1]["H11"]) + Convert.ToInt32(dt.Rows[i]["H11"])).ToString();
                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["H12"] = (Convert.ToInt32(dt.Rows[Count - 1]["H12"]) + Convert.ToInt32(dt.Rows[i]["H12"])).ToString();
                }
                catch
                { }
                try
                {
                    dt.Rows[Count - 1]["Total"] = (Convert.ToInt32(dt.Rows[Count - 1]["Total"]) + Convert.ToInt32(dt.Rows[i]["Total"])).ToString();
                }
                catch
                { }
                #endregion
            }
        }
    }
    #endregion

    #region Methods : Filter Datatable Premises Wise
    public DataTable AddTotalRow(DataTable dt)
    {
        DataTable dt_merged = new DataTable();
        try
        {
            DataTable dt_uniqe = new DataTable();
            dt_uniqe = dt.DefaultView.ToTable(true, "Compcode");

            for (int j = 0; j < dt_uniqe.Rows.Count; j++)
            {

                DataView dv = new DataView(dt);
                dv.RowFilter = "CompCode='" + dt_uniqe.Rows[j]["Compcode"].ToString() + "'";
                DataTable dt_filtered = dv.ToTable();
                AddLastRow(dt_filtered);
                dt_merged.Merge(dt_filtered);

            }
        }
        catch
        {
        }
        return dt_merged;
    }
    #endregion

    #region Methods : Bind Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CommProductionGrd(string CompanyID, string Dep_id, string Premises, string Styleid, string DDLType, string ProcessType,string Ddate)
    {            
            StringBuilder SB_table = new StringBuilder();      
            DataTable dtpcode = new DataTable();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
            param[0].Value = Dep_id;
            dtpcode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", param).Tables[0];
            string processcode = string.Empty;
            processcode = dtpcode.Rows[0]["orderAdd"].ToString() + "," + dtpcode.Rows[0]["OrderSub"].ToString();
            string Dep_Name = dtpcode.Rows[0]["Depart_Alias"].ToString();


            string ret_hour = "";
            DataTable Dt = new DataTable();

            string strt = "Select Show_Hour from Company where id=" + CompanyID + "";
            ret_hour = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strt).ToString();

            string str = "sp_SelectHourDateWiseProd_new '" + Premises + "','" + Ddate + "'," + Dep_id + "," + ret_hour + " ,'" + Dep_Name + "','" + DDLType + "' ";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];
        
            //if no record
            if (Dt.Rows.Count == 0)
            {
                SB_table.AppendLine("<table width='550px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");
                SB_table.AppendLine("<tr><td style=' font-size:14px; font-weight:bold; font-family:Calibri'>Status</td></tr>");
                SB_table.AppendLine("<tr style='background:#F1F9FE; text-align:left'><td>No Records Found.</td>");

                return SB_table.ToString();
            }
        
            var URL = "";

            URL = "javascript:window.open('LineWise/ProductionStyleBal.aspx?Type=entry&Department=" 
                    + Dep_Name + "&Date=" + Ddate + "&DeptId=" + Dep_id + "";

         
                SB_table.AppendLine("<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");
                SB_table.AppendLine("<tr><th class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >  Permises </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > LineNo </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H1 </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H2 </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H3 </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H4 </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H5 </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H6 </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H7 </th> ");
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H8 </th> ");

                if (ret_hour != "8")
                {
                    SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H9 </th> ");
                    SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H10 </th> ");
                    SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H11 </th> ");
                    SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H12 </th> ");
                }
                SB_table.AppendLine("<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Total </th> </tr> ");

                string compcode = "";

                if (Dt.Rows.Count > 0)
                {
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {                      
                            #region Edit Permission
                            if (i != 0)//Grouping of Permises(Rowspan exculde first row)
                            {
                                if (Dt.Rows[i]["CompCode"].ToString() == compcode)//Grouping of Permises 
                                {
                                    if ((i % 2) == 0)//Chnaging Alternate Row Color
                                        SB_table.AppendLine("<tr style='background:#F1F9FE'> ");
                                    else
                                        SB_table.AppendLine("<tr>  ");
                                }
                                else
                                {
                                    compcode = Dt.Rows[i]["CompCode"].ToString();
                                    DataView dv = new DataView(Dt);//For getting Grouping row count
                                    dv.RowFilter = "CompCode='" + compcode + "'";
                                    string rowspan_count = "";
                                    if (compcode != "Total" && compcode.Trim() != "Grand Total")
                                    {
                                        rowspan_count = dv.Count.ToString();
                                        if ((i % 2) == 0)//Chnaging Alternate Row Color
                                            SB_table.AppendLine("<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ");
                                        else
                                            SB_table.AppendLine("<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ");
                                    }
                                    else
                                    {
                                        rowspan_count = "1";
                                        if (compcode.Trim() == "Total")
                                            SB_table.AppendLine("<tr style='background:#bfbbbb; border-bottom: solid 2px #000000'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ");
                                        else
                                            SB_table.AppendLine("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000' ><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ");
                                    }
                                }
                            }
                            else//Grouping of Permises(First Rowspan)
                            {
                                compcode = Dt.Rows[i]["CompCode"].ToString();
                                DataView dv = new DataView(Dt);//For getting Grouping row count
                                dv.RowFilter = "CompCode='" + compcode + "'";
                                string rowspan_count = "";

                                rowspan_count = dv.Count.ToString();
                                if ((i % 2) == 0)//Chnaging Alternate Row Color
                                    SB_table.AppendLine("<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ");
                                else
                                    SB_table.AppendLine("<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ");
                            }
                            //Loop on columns for seting values
                            for (int c = 1; c < Dt.Columns.Count; c++)
                            {
                                if (c != Dt.Columns.Count - 1)// For Last column design
                                {
                                    if (c == 1)// For line No left align
                                    {
                                        if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total")//Set Total Row Design
                                        {
                                            //SB_table.AppendLine(" <td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='left' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>");
                                            SB_table.AppendLine(" <td style='border:1px solid black;  padding-right: 5px;' align='left' > " + Dt.Rows[i][c].ToString() + "</td>");
                                        }
                                        else
                                            SB_table.AppendLine(" <td style='border:1px solid black;  padding-right: 5px;font-weight:Bold' align='left' > " + Dt.Rows[i][c].ToString() + " </td>");
                                    }
                                    else
                                    {
                                        if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total") //Set Total Row Design
                                            SB_table.AppendLine(" <td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>");
                                        else
                                            SB_table.AppendLine(" <td style='border:1px solid black;   padding-right: 5px;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + " </td>");
                                    }
                                }
                                else
                                {
                                    if (c == 1)// For line No left align
                                        SB_table.AppendLine(" <td style='border:1px solid black; padding-right: 5px;text-align:right;font-weight:Bold' align='left' > " + Dt.Rows[i][c].ToString() + "</td>");
                                    else if (Dt.Rows[i][0].ToString().Trim() != "Total" && Dt.Rows[i][0].ToString().Trim() != "Grand Total")
                                        SB_table.AppendLine(" <td style='border:1px solid black;text-decoration: underline;  padding-right: 5px;text-align:right;font-weight:Bold' align='right' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=0&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,left=250,top=150,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>");
                                    else
                                        SB_table.AppendLine(" <td style='border:1px solid black;  padding-right: 5px;text-align:right;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + "</td>");

                                }
                            }
                            SB_table.AppendLine(" </tr>");
                            #endregion                     
                    }
                }
                else
                {
                    SB_table.AppendLine("<tr style='background:#F1F9FE'><td colspan='15'>No Records Found.</td>");
                }
                SB_table.AppendLine(" </tr></table>");

                return SB_table.ToString();
    }
    #endregion

                   

}