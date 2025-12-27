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

public partial class TNA_TnaGeneration_Tna_Generetion : System.Web.UI.Page
{
    #region Load Event
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string Compcode = string.Empty;
        string UName = string.Empty;
        string UId = string.Empty;
        string Mode = "0";
        string Temp_Type = "P";
        string DeletePer = "1";
        string KeyNo = "";
        string StyleID = "0";
        string BuyerID = "0";
        string Temp_Name = "";
        string AutoSave = "0";

        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Session Expired !');", true);
            return;
        }

        DataTable dt = new DataTable();
        dt = WService.GetPermissions("TNA", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'DELETE' ";
        if (Dv.Count != 0)
        {
            DeletePer = "1";
        }

        Compcode = Session["CookieConnection"].ToString();
        UName = Session["LoginName"].ToString();
        CompanyName = Session["CompanyName"].ToString();
        softUserName = Request.UserHostAddress;
        CompID = Session["CompanyID"].ToString();
        UId = Session["UID"].ToString();

        if (Request.QueryString["Compcode"] != null)
            Compcode = Request.QueryString["Compcode"].ToString();

        if (Request.QueryString["Mode"] != null)
            Mode = Request.QueryString["Mode"].ToString();

        if (Request.QueryString["Temp_Type"] != null)
            Temp_Type = Request.QueryString["Temp_Type"].ToString();

        if (Request.QueryString["KeyNo"] != null)
            KeyNo = Request.QueryString["KeyNo"].ToString();

        if (Request.QueryString["StyleID"] != null)
            StyleID = Request.QueryString["StyleID"].ToString();

        if (Request.QueryString["AutoSave"] != null)
            AutoSave = Request.QueryString["AutoSave"].ToString();

       
        string strget = String.Empty;

        strget = "Select Eo.Buyer_Name, Isnull(T.Tem_nm,'COMMON') Tem_nm ";
        strget += "From Export_order_Detail eod ";
        strget += "Left Join Export_order Eo On Eod.Key_number = eo.Key_number And Eod.CompCode = eo.CompCode ";
        strget += "Left Join BuyerTemplate B On B.BuyerID = Eo.Buyer_name And B.Segments = Eo.Segments ";
        strget += "And Case When Isnull(Eod.Style_type,'') = '' Then 'Missy' Else Eod.Style_type End = b.Style_type ";
        strget += "Left Join Template T On T.tem_nm = B.tem_name ";
        strget += "Where eod.Key_number = '" + KeyNo + "' ";
        strget += "and eod.style = " + StyleID + " ";
        strget += "Group by Eo.Buyer_Name, T.Tem_nm  ";
        DataTable dtTemp = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dtTemp.Rows)
        {
            BuyerID = dtrow["Buyer_Name"].ToString().ToUpper();
            Temp_Name = dtrow["Tem_nm"].ToString().Trim().ToUpper();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnloadJsTnaGeneration('" + Compcode + "','" + UName + "','"
            + CompanyName + "','" + softUserName + "','" + CompID + "','" + UId + "','" + Mode + "','" + DeletePer + "','"
            + Temp_Type + "','" + KeyNo + "','" + StyleID + "','" + BuyerID + "','" + Temp_Name + "','" + AutoSave + "');", true);

    }
    #endregion
    #region "PREMISES"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] Bindpremises()
    {

        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OrderWiseTnaGeneration 1";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["PREMISES"].ToString().ToUpper();
            Obj.values = dtrow["COMPCODE"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    #endregion
    #region "BUYER"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] BindBuyer(string CompCode, string ShippedStatus, string Mode, string Temp_Type)
    {

        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OrderWiseTnaGeneration 2,'" + CompCode + "','" + ShippedStatus + "','0','0','',''," + Mode + ",'','','" + Temp_Type + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["ID"].ToString();
            Obj.values = dtrow["Buyer"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    #endregion

    #region "STYLE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] BindStyle(string CompCode, string Buyer, string Mode, string SelStyle, string Temp_Type)
    {
        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OrderWiseTnaGeneration 3,'" + CompCode + "','0','" + Buyer + "','0','',''," + Mode + ",'','" + SelStyle + "','" + Temp_Type + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["ID"].ToString();
            Obj.values = dtrow["STYLENO"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "KEY_NUMBER"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] BindKeyNumber(string CompCode, string Buyer, string Style, string Mode, string Temp_Type)
    {
        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OrderWiseTnaGeneration 4,'" + CompCode + "','0','" + Buyer + "','" + Style + "','',''," + Mode + ",'','','" + Temp_Type + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["KEY_NUMBER"].ToString();
            Obj.values = dtrow["KEY_NUMBER"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    #endregion

    #region "TEMPLATE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] Bindtemplate(string Temp_Type)
    {

        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OrderWiseTnaGeneration 5,'',0,0,0,'','',0,'','','" + Temp_Type + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["TEM_NM"].ToString();
            Obj.values = dtrow["TEM_NM"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    #endregion
    #region "ACTIVITY NAME"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] ActivityName(string Temp_Type)
    {
        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OrderWiseTnaGeneration 7,'',0,0,0,'','',0,'','','" + Temp_Type + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["ID"].ToString();
            Obj.values = dtrow["ACt_Name"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    #endregion

    #region "Bind Department"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] BindDepartment()
    {
        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OrderWiseTnaGeneration 8 ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["ID"].ToString();
            Obj.values = dtrow["Department"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    #endregion

    #region "USER_RIGHT"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] BindUSER_RIGHT(string UserclassName)
    {
        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OrderWiseTnaGeneration 9 ,'',0,0,0,'','',0,'" + UserclassName + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["ID"].ToString();
            Obj.values = dtrow["User"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> OrderWiseTimeandAction(string Template, string BUYER, string STYLE_NO, string KEY_NO, string Edit, string CopyFlag, string Temp_Type)
    {
        DataTable dt = null;
        string strget = "";
        if (CopyFlag == "0")
        {
            if (Edit == "0")
            {
                strget = "OrderWiseTnaGeneration 6,'',0," + BUYER + "," + STYLE_NO + ",'" + Template + "','" + KEY_NO + "',0,'','','" + Temp_Type + "'";
            }
            else
            {
                strget = "OrderWiseTnaGeneration 10,'',0," + BUYER + "," + STYLE_NO + ",'0','" + KEY_NO + "',0,'','','" + Temp_Type + "'";
            }
        }
        else
        {
            strget = "OrderWiseTnaGeneration 11,'',0," + BUYER + "," + STYLE_NO + ",'0','" + KEY_NO + "',0,'','','" + Temp_Type + "'";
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
    #endregion

    #region BIndk Small Grid
    [WebMethod]
    public static List<Dictionary<string, object>> OrderWiseTimeandAction1(string KEY_NO, string Style)
    {
        DataTable dt = null;
        string strget = "";

        //strget = "SELECT Fabric,  isnull([Print],'') [Print] ,isnull(Colour,'') Color,PrintID,ColourID FROM Vw_EOD_FPCQ WHERE key_number = '" + KEY_NO + "'  Order By Lin";
        //strget = " SELECT Fabric,  isnull(VEF.[Print],'') [Print] ,isnull(VEF.Colour,'') Color,PrintID,ColourID  ";
        //strget += " ,case when OrderColor.Colour > 0 then 1 else 0 end ChkColor  ";
        //strget += " ,case when OrderColor.[Print] > 0 then 1 else 0 end ChkPrint  ";
        //strget += " FROM Vw_EOD_FPCQ VEF Left join   ";
        //strget += " (Select Key_No,Colour,[Print]   from ORDERWISE where  (Colour + [Print]) > 0 Group by Key_No,Colour,[Print] ) OrderColor  ";
        //strget += " on VEF.key_number = OrderColor.Key_No and VEF.ColourID = OrderColor.Colour and VEF.PrintID = OrderColor.[Print]  ";
        //strget += "WHERE key_number = '" + KEY_NO + "' Order By Lin  ";


        strget = " SELECT Fabric,  isnull(VEF.[Print],'') [Print] ,isnull(VEF.Colour,'') Color,PrintID,ColourID  ";
        strget += " ,case when OrderColor.Colour > 0 then 1 else 0 end ChkColor  ";
        strget += " ,case when OrderColor.[Print] > 0 then 1 else 0 end ChkPrint  ";
        strget += " FROM Vw_EOD_FPCQ VEF Left join   ";
        strget += " (Select Key_No,Colour,[Print],Style_No   from ORDERWISE where  (Colour + [Print]) > 0 Group by Key_No,Colour,[Print],Style_No ) OrderColor  ";
        strget += " on VEF.key_number = OrderColor.Key_No and VEF.Style = OrderColor.Style_No and VEF.ColourID = OrderColor.Colour and VEF.PrintID = OrderColor.[Print]  ";
        strget += "WHERE key_number = '" + KEY_NO + "' and Style='" + Style + "' Order By Lin  ";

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

    public class OrderWiseTimeAction
    {
        public string idval { get; set; }
        public string values { get; set; }
        public string ORDER_DATE { get; set; }
        public string TNAOrder_Date { get; set; }
        public string pcd { get; set; }
        public string pcd_Bulk { get; set; }
        public string ExfactoryDAte { get; set; }
        public string ExfactoryDate_Bulk { get; set; }

        public string ExCountryDate { get; set; }
        public string Qty { get; set; }
        public string FRStyle { get; set; }

        public string DaysType { get; set; }
        public string Default_Status { get; set; }
        public string TEM_NM { get; set; }
        public string CAD { get; set; }
        public string RBD { get; set; }
        public string MERCHANDISER { get; set; }
        public string prodMerchandiser { get; set; }
        public string Days { get; set; }
    }
    #endregion
    #region "Bind Merchant"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] BindMerchant(string KeyNo, string Type)
    {
        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        if (Type == "Acc")
            strget = "  SELECT  id DataId,[User] DataValue FROM USER_RIGHT WHERE PO_ACC_COORDINATOR = 1 Order BY [User] ";
        if (Type == "Fabric")
            strget = "  SELECT  id DataId,[User] DataValue FROM USER_RIGHT WHERE Po_Fab_Coordinator = 1 Order BY [User] ";
        if (Type == "PD")
            strget = "  Select id DataId,[User] DataValue from user_right where Dept = 12 and  mFlag in('P','S') Order BY [User] ";//-- Sampling
        if (Type == "Prod")
        {
            strget = "  Select id DataId,[User] DataValue from user_right where mFlag in('P','S') or ID=1197 Order BY [User] ";//Prod
        }
        if (Type == "FACTORY QA")
            strget = "  Select id DataId,[User] DataValue from user_right where Dept = 66 Order BY [User] ";//-- Sampling

        if (Type == "DQA")
            strget = "  Select id DataId,[User] DataValue from user_right where Dept = 67 Order BY [User] ";

        //strget = "Select id DataId,[User] DataValue from User_right where TNA=1 and USER_STATUS=1";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {

            OrderWiseTimeAction Obj = new OrderWiseTimeAction();

            Obj.idval = dtrow["DataId"].ToString();

            Obj.values = dtrow["DataValue"].ToString();

            details.Add(Obj);

        }

        return details.ToArray();

    }
    #endregion

    #region "Bind  Tna Detail"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] BindTNADetail(string KeyNo, string Compcode, string Style)
    {

        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "OL_SPBindTNAKeyWiseDet '" + KeyNo + "','" + Compcode + "','" + Style + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.ORDER_DATE = dtrow["ORDER_DATE"].ToString();
            Obj.TNAOrder_Date = dtrow["TNAOrder_Date"].ToString();
            Obj.pcd = dtrow["pcd"].ToString();
            Obj.pcd_Bulk = dtrow["pcd_Bulk"].ToString();
            Obj.ExfactoryDAte = dtrow["ExfactoryDAte"].ToString();
            Obj.ExfactoryDate_Bulk = dtrow["ExfactoryDate_Bulk"].ToString();
            Obj.ExCountryDate = dtrow["ExCountryDate"].ToString();
            Obj.Qty = dtrow["Qty"].ToString();
            Obj.FRStyle = dtrow["FRStyle"].ToString();
            Obj.MERCHANDISER = dtrow["MERCHANDISER"].ToString();
            Obj.prodMerchandiser = dtrow["prodMerchandiser"].ToString();
            Obj.Days = dtrow["Days"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    #endregion
    #region Save Confirmation date
    [WebMethod]
    public static string SaveConfirmDate(string KeyNumber, string Style, string Compcode, string ConfirmationDate)
    {
        string ret = "0";

        string str = "update Export_order  set TNAOrder_Date='" + ConfirmationDate + "' where key_number='" + KeyNumber + "' and Style='" + Style + "' and Compcode='" + Compcode + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        str = "update Export_Order_Detail  set TNAOrder_Date='" + ConfirmationDate + "' where key_number='" + KeyNumber + "' and Style='" + Style + "' and Compcode='" + Compcode + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return ret.ToString();
    }
    #endregion

    #region Save GridData
    [WebMethod]
    public static string SaveRecord(CMainGrid[] GridMaindata, string Temp_Type)
    {
        string ret = "0", KeyNo = "0", Style = "0";
        try
        {
            foreach (CMainGrid Mainrow in GridMaindata.ToList())
            {
                SqlParameter[] paramsToMain = new SqlParameter[38];

                paramsToMain[0] = new SqlParameter("@KEY_NO", SqlDbType.VarChar);
                paramsToMain[0].Value = Mainrow.KEY_NO;
                KeyNo = Mainrow.KEY_NO;
                Style = Mainrow.STYLE_NO;

                paramsToMain[1] = new SqlParameter("@EDPNO", SqlDbType.VarChar);
                paramsToMain[1].Value = Mainrow.EDPNO;

                paramsToMain[2] = new SqlParameter("@COMPANY", SqlDbType.Int);
                paramsToMain[2].Value = Mainrow.COMPANY;

                paramsToMain[3] = new SqlParameter("@BUYER", SqlDbType.Int);
                paramsToMain[3].Value = Mainrow.BUYER;

                paramsToMain[4] = new SqlParameter("@MERCHANDISER", SqlDbType.Int);
                paramsToMain[4].Value = Mainrow.MERCHANDISER;

                paramsToMain[5] = new SqlParameter("@QUANTITY", SqlDbType.Decimal);
                paramsToMain[5].Value = Mainrow.QUANTITY;

                paramsToMain[6] = new SqlParameter("@STYLE_NO", SqlDbType.Int);
                paramsToMain[6].Value = Mainrow.STYLE_NO;

                paramsToMain[7] = new SqlParameter("@PONO", SqlDbType.VarChar);
                paramsToMain[7].Value = Mainrow.PONO;

                paramsToMain[8] = new SqlParameter("@ORDERDATE", SqlDbType.VarChar);
                paramsToMain[8].Value = Mainrow.ORDERDATE;

                paramsToMain[9] = new SqlParameter("@SHIPMENTDATE", SqlDbType.VarChar);
                paramsToMain[9].Value = Mainrow.SHIPMENTDATE; ;

                paramsToMain[10] = new SqlParameter("@TEM_NM", SqlDbType.VarChar);
                paramsToMain[10].Value = Mainrow.TEM_NM;

                paramsToMain[11] = new SqlParameter("@SRNO", SqlDbType.Int);
                paramsToMain[11].Value = Mainrow.SRNO;

                paramsToMain[12] = new SqlParameter("@ACT_NAME", SqlDbType.VarChar);
                paramsToMain[12].Value = Mainrow.ACT_NAME;

                paramsToMain[13] = new SqlParameter("@DEPT_NM", SqlDbType.Int);
                paramsToMain[13].Value = Mainrow.DEPT_NM;

                paramsToMain[14] = new SqlParameter("@USER_NM", SqlDbType.VarChar);
                paramsToMain[14].Value = Mainrow.USER_NM;

                paramsToMain[15] = new SqlParameter("@TARGETDATE", SqlDbType.VarChar);
                paramsToMain[15].Value = Mainrow.TARGETDATE;

                paramsToMain[16] = new SqlParameter("@RBD", SqlDbType.Int);
                paramsToMain[16].Value = Mainrow.RBD;

                paramsToMain[17] = new SqlParameter("@CAD", SqlDbType.Int);
                paramsToMain[17].Value = Mainrow.CAD;

                paramsToMain[18] = new SqlParameter("@CDATE", SqlDbType.VarChar);
                paramsToMain[18].Value = Mainrow.CDATE;

                paramsToMain[19] = new SqlParameter("@DAYS", SqlDbType.Int);
                paramsToMain[19].Value = Mainrow.DAYS;

                paramsToMain[20] = new SqlParameter("@start_date", SqlDbType.VarChar);
                paramsToMain[20].Value = Mainrow.start_date;

                paramsToMain[21] = new SqlParameter("@reminddate", SqlDbType.VarChar);
                paramsToMain[21].Value = Mainrow.reminddate;

                paramsToMain[22] = new SqlParameter("@Status", SqlDbType.VarChar);
                paramsToMain[22].Value = Mainrow.Status;

                paramsToMain[23] = new SqlParameter("@First_Del_Date", SqlDbType.VarChar);
                paramsToMain[23].Value = Mainrow.First_Del_Date; ;

                paramsToMain[24] = new SqlParameter("@Second_Del_Date", SqlDbType.VarChar);
                paramsToMain[24].Value = Mainrow.Second_Del_Date;

                paramsToMain[25] = new SqlParameter("@ActPlannedDate", SqlDbType.VarChar);
                paramsToMain[25].Value = "";

                paramsToMain[26] = new SqlParameter("@PCD", SqlDbType.VarChar);
                paramsToMain[26].Value = Mainrow.PCD;

                paramsToMain[27] = new SqlParameter("@DaysType", SqlDbType.VarChar);
                paramsToMain[27].Value = Mainrow.DaysType;

                paramsToMain[28] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToMain[28].Value = Mainrow.CompCode;

                paramsToMain[29] = new SqlParameter("@D_Dependent", SqlDbType.Int);
                paramsToMain[29].Value = Mainrow.D_Dependent;

                paramsToMain[30] = new SqlParameter("@Colour", SqlDbType.Int);
                paramsToMain[30].Value = Mainrow.Colour;

                paramsToMain[31] = new SqlParameter("@Print", SqlDbType.Int);
                paramsToMain[31].Value = Mainrow.Print;

                paramsToMain[32] = new SqlParameter("@Pcd_Bulk", SqlDbType.VarChar);
                paramsToMain[32].Value = Mainrow.Pcd_Bulk;

                paramsToMain[33] = new SqlParameter("@Ex_Factory_Bulk", SqlDbType.VarChar);
                paramsToMain[33].Value = Mainrow.Ex_Factory_Bulk;

                paramsToMain[34] = new SqlParameter("@Res_per_type", SqlDbType.VarChar);
                paramsToMain[34].Value = Mainrow.Res_per_type;

                paramsToMain[35] = new SqlParameter("@OrderID", SqlDbType.Int);
                paramsToMain[35].Value = Mainrow.OrderID;

                paramsToMain[36] = new SqlParameter("@Tem_Type", SqlDbType.VarChar);
                paramsToMain[36].Value = Temp_Type;

                paramsToMain[37] = new SqlParameter("@UserName", SqlDbType.VarChar);
                paramsToMain[37].Value = HttpContext.Current.Session["LoginName"].ToString(); ;

                ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
                    , CommandType.StoredProcedure, "OL_SPInsertOrderWiseTNA", paramsToMain).ToString();

            }

            if (Temp_Type != "D")
            {
                string str = "Sp_UpdateTNA '" + KeyNo + "','" + Style + "'";
                ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            }
        }
        catch
        {
        }
        return ret.ToString();
    }

    public class CMainGrid
    {
        public string KEY_NO { get; set; }
        public string EDPNO { get; set; }
        public string COMPANY { get; set; }
        public string BUYER { get; set; }
        public string MERCHANDISER { get; set; }
        public string QUANTITY { get; set; }
        public string STYLE_NO { get; set; }
        public string PONO { get; set; }
        public string ORDERDATE { get; set; }
        public string SHIPMENTDATE { get; set; }
        public string TEM_NM { get; set; }
        public string SRNO { get; set; }
        public string ACT_NAME { get; set; }
        public string DEPT_NM { get; set; }
        public string USER_NM { get; set; }
        public string TARGETDATE { get; set; }
        public string RBD { get; set; }
        public string CAD { get; set; }
        public string CDATE { get; set; }
        public string start_date { get; set; }
        public string DAYS { get; set; }
        public string reminddate { get; set; }
        public string Status { get; set; }
        public string First_Del_Date { get; set; }
        public string Second_Del_Date { get; set; }
        public string Act_Complete_DatyType { get; set; }
        public string ActPlannedDate { get; set; }
        public string PCD { get; set; }
        public string DaysType { get; set; }
        public string CompCode { get; set; }
        public string D_Dependent { get; set; }
        public string Colour { get; set; }
        public string Print { get; set; }
        public string Pcd_Bulk { get; set; }
        public string Ex_Factory_Bulk { get; set; }
        public string Res_per_type { get; set; }
        public string OrderID { get; set; }
    }
    #endregion

    #region "Get Hidden Value On Change of Activity"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static OrderWiseTimeAction[] ActivityDetail(string ActivityId)
    {

        DataTable dtPremises = new DataTable();
        List<OrderWiseTimeAction> details = new List<OrderWiseTimeAction>();
        string strget = String.Empty;
        strget = "Select * from Activity where ID=" + ActivityId + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            OrderWiseTimeAction Obj = new OrderWiseTimeAction();
            Obj.idval = dtrow["KEY_NUMBER"].ToString();
            Obj.values = dtrow["KEY_NUMBER"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region Delete TNA
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Deleterecord(string KeyNo, string Style, string Compcode, string Temp_Type)
    {
        string ret = "0";
        string str = "0";
        try
        {
            str = "Delete from ORDERWISE where KEY_NO='" + KeyNo + "' and STYLE_NO='" + Style + "' and CompCode='" + Compcode + "' and Tem_Type='" + Temp_Type + "'";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        catch
        {
        }
        return ret;
    }
    #endregion
}
