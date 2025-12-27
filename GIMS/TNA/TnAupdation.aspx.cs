using DataAccess;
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

public partial class TNA_TnAupdation : System.Web.UI.Page
{
    public string Compcode;
    public string LoginUser;
    public string LoginID;
    #region Page Load Event
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        Compcode = Session["CookieConnection"].ToString();
        LoginID = Session["UID"].ToString();
        LoginUser = Session["LoginName"].ToString();
        string Permission = "";
        Permission = Permisssion(LoginUser);
        string[] PerAll = Permission.Split('$');

        string Buyer = "";
        string Brand = "";
        string Style = "";
        string KeyNo = "";
        string ShippedType = "0";

        string fromDate = DateTime.Now.AddMonths(-4).ToString("dd-MMM-yyyy");
        string ToDate = DateTime.Now.ToString("dd-MMM-yyyy");

        string Activity = "";

        if (Session["Buyer"] != null)
        {
            Buyer = Session["Buyer"].ToString();
            Session["Buyer"] = "";
        }
        if (Session["Brand"] != null)
        {
            Brand = Session["Brand"].ToString();
            Session["Brand"] = "";
        }

        if (Session["Style"] != null)
        {
            Style = Session["Style"].ToString();
            Session["Style"] = "";
        }
        if (Session["KeyNo"] != null)
        {
            KeyNo = Session["KeyNo"].ToString();
            Session["KeyNo"] = "";
        }
        if (Session["TNAType"] != null)
        {
            Activity = Session["TNAType"].ToString();
        }

        if (Session["ShippedType"] != null)
        {
            ShippedType = Session["ShippedType"].ToString();
        }

        if (Request.QueryString["FromShipDate"] != null)
        {
            ShippedType = Request.QueryString["ShipStatus"].ToString();
            fromDate = Request.QueryString["FromShipDate"].ToString();
            ToDate = Request.QueryString["ToFromShipDate"].ToString();
        }

        string styleid = "";
        if (Request.QueryString["StyleID"] != null)
        {
            styleid = Request.QueryString["StyleID"].ToString();
        }
        string StyleNo = "";
        if (Request.QueryString["StyleNo"] != null)
        {
            StyleNo = Request.QueryString["StyleNo"].ToString();
        }

        string OrderType = "";
        if (Request.QueryString["OrderType"] != null)
        {
            OrderType = Request.QueryString["OrderType"].ToString();
        }

        if (Request.QueryString["TnaType"] != null)
        {
            Activity = Request.QueryString["TnaType"].ToString();
        }

        string ReportType = "";
        if (Request.QueryString["ReportType"] != null)
        {
            ReportType = Request.QueryString["ReportType"].ToString();
        }

        string profile = HttpContext.Current.Session["UserProfile"].ToString().Trim();

        string CurrentDate = DateTime.Now.ToString("dd-MM-yyyy");

        string ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        //CommanClass o = new CommanClass();
        //o.CheckStatusT();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + LoginID + "','" + LoginUser
            + "'," + PerAll[0] + "," + PerAll[1] + "," + PerAll[2] + ",'" + Buyer + "','" + Brand + "','" + Style
            + "','" + KeyNo + "','" + Activity + "','" + profile + "','" + CurrentDate + "','" + ShippedType
            + "','" + fromDate + "','" + ToDate + "','" + styleid + "','" + StyleNo + "','" + OrderType + "','" + ReportType + "','" + ApiPort + "');", true);

    }

    #endregion
    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> Bindtimeaction(int Status, int OrderTypeSelected, int TypeSelected, string Compcode
        , string LoginID, string DueDate, string FDate, string TDate, string Style, string ReportType)
    {
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            if (TypeSelected != 1)
            {
                FDate = "";
                TDate = "";
            }
            string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
            string str = "";
            if (ReportType == "1")
            {
                if (HttpContext.Current.Session["UserProfile"].ToString().Trim() == "ADMIN")
                {
                    str = "USP_GET_T_AND_A_REPORT_FOR_ADMIN_NewSt '" + DueDate + "','" + Compcode + "'," + LoginID + "," + TypeSelected + ","
                        + Status + "," + OrderTypeSelected + ",'" + FDate + "','" + TDate + "','" + Style + "' ";
                }
                else
                {
                    str = "[USP_GET_T_AND_A_REPORT_FOR_USER_NewSt] '" + LoginID + "','" + DueDate + "','" + Compcode + "'," + TypeSelected + ","
                        + Status + "," + OrderTypeSelected + ",'" + FDate + "','" + TDate + "','" + Style + "' ";
                }
            }
            else
            {
                if (HttpContext.Current.Session["UserProfile"].ToString().Trim() == "ADMIN")
                {
                    str = "USP_GET_T_AND_A_REPORT_FOR_ADMIN_test '" + DueDate + "','" + Compcode + "'," + LoginID + "," + TypeSelected + ","
                        + Status + "," + OrderTypeSelected + ",'" + FDate + "','" + TDate + "','" + Style + "' ";
                }
                else
                {
                    str = "[USP_GET_T_AND_A_REPORT_FOR_USER_Test] '" + LoginID + "','" + DueDate + "','" + Compcode + "'," + TypeSelected + ","
                        + Status + "," + OrderTypeSelected + ",'" + FDate + "','" + TDate + "','" + Style + "' ";
                }
                CommanClass o = new CommanClass();
                o.CheckStatusT();
                o.CheckStatusT();
            }

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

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

            }


        }
        return rows;
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string StyleTooltipData(string Key_number, string compcode, string OrderType)
    {
        DataTable dt = null;
        string str = "";
        string tooltip = "";

        if (OrderType == "1")
        {
            str = " Select  Eo.KEY_NUMBER ,S.STYLENO, UR.[User], Eo.Sampling_Type, C.NAME Colour ,EOD.[DESCRIPTION],EO.Job_Buyer ";
            str += "from EXPORT_ORDER EO  ";
            str += " Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER and EOD.CompCode = Eo.CompCode ";
            str += " Left join USER_RIGHT UR on UR.id = Eo.MERCHANDISER ";
            str += " Left join COLOUR C on C.id = EOD.COLOUR  ";
            str += " Left join STYLE S on S.id = Eo.Style ";
            str += "where Eo.KEY_NUMBER = '" + Key_number + "' and Eo.compcode = '" + compcode + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                tooltip = " Reference :-    " + dtrow["KEY_NUMBER"].ToString() + "\n\n ";
                tooltip += "Style :-    " + dtrow["STYLENO"].ToString() + "\n\n ";
                tooltip += "Sample Merchant :-    " + dtrow["User"].ToString() + "\n\n ";
                tooltip += "Sample Type :-    " + dtrow["Sampling_Type"].ToString() + "\n\n ";
                tooltip += "Colour :-    " + dtrow["Colour"].ToString() + "\n\n ";
                tooltip += "DESCRIPTION :-    " + dtrow["DESCRIPTION"].ToString() + "\n\n ";

            }
        }
        else if (OrderType == "4")
        {
            str = " Select  Eo.KEY_NUMBER ,S.STYLENO, UR.[User], Eo.Sampling_Type, C.NAME Colour ,EOD.[DESCRIPTION],EO.Job_Buyer,Eo.sPatternStage ";
            str += "from EXPORT_ORDER EO  ";
            str += " Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER and EOD.CompCode = Eo.CompCode ";
            str += " Left join USER_RIGHT UR on UR.id = Eo.MERCHANDISER ";
            str += " Left join COLOUR C on C.id = EOD.COLOUR  ";
            str += " Left join STYLE S on S.id = Eo.Style ";
            str += "where Eo.KEY_NUMBER = '" + Key_number + "' and Eo.compcode = '" + compcode + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                tooltip = " Reference :-    " + dtrow["KEY_NUMBER"].ToString() + "\n\n ";
                tooltip += "Style :-    " + dtrow["STYLENO"].ToString() + "\n\n ";
                tooltip += "Sample Merchant :-    " + dtrow["User"].ToString() + "\n\n ";
                tooltip += "Sample Type :-    " + dtrow["sPatternStage"].ToString() + "\n\n ";
                tooltip += "DESCRIPTION :-    " + dtrow["DESCRIPTION"].ToString() + "\n\n ";

            }
        }
        else
        {
            str = " Select S.STYLENO, UR.[User], Eo.Sampling_Type, C.NAME Colour ,EOD.[DESCRIPTION],EO.Job_Buyer,Prod_UR.[User] ProdMerch ";
            str += "from EXPORT_ORDER EO  ";
            str += " Left join Export_Order_Detail EOD on EOD.KEY_NUMBER = Eo.KEY_NUMBER and EOD.CompCode = Eo.CompCode ";
            str += " Left join USER_RIGHT UR on UR.id = Eo.MERCHANDISER ";
            str += " Left join USER_RIGHT Prod_UR on Prod_UR.id = Eo.prodMerchandiser ";
            str += " Left join COLOUR C on C.id = EOD.COLOUR  ";
            str += " Left join STYLE S on S.id = Eo.Style ";
            str += "where Eo.KEY_NUMBER = '" + Key_number + "' and Eo.compcode = '" + compcode + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                tooltip = " Style :-    " + dtrow["STYLENO"].ToString() + "\n\n ";
                tooltip += "PD Merchant :-    " + dtrow["User"].ToString() + "\n\n ";
                tooltip += "Prod Merchant :-    " + dtrow["ProdMerch"].ToString() + "\n\n ";
                tooltip += "Colour :-    " + dtrow["Colour"].ToString() + "\n\n ";
                tooltip += "DESCRIPTION :-    " + dtrow["DESCRIPTION"].ToString() + "\n\n ";

            }
        }
        return tooltip;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindActResposible(string UserID, string ActivityID)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();

            if (UserID == "")
                UserID = "0";

            str = "Select U.id,U.[User] From User_Right U Left Join Department D On U.Dept = D.ID ";
            str += " Where ( (D.Department = 'Pattern' Or D.Department = 'Sampling' Or D.Department = 'Sample')  And IsNull(U.User_Status,0) = 0) OR U.id =  " + UserID;
            str += "   Order By U.[User] ";

            //str = " Select id,[User] from  USER_RIGHT where id in (Select User_NM from ORDERWISE where CompCode = 'GG239' and ACT_NAME = 390) ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["id"].ToString();
                Common.DataValue = dtrow["User"].ToString();

                details.Add(Common);
            }
        }
        return details.ToArray();
    }

    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    public static string UpdateTailor(string LineNo, string QAName, string Tailor, string OrderWiseID)
    {
        string str = " update Orderwise Set  [LineNo] = '"+ LineNo + "', QA_ID = '" + QAName + "',Tailor= '" + Tailor + "' where id = " + OrderWiseID;
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, str);
        return "0";
    }

    #region Bind TNA log
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CLog[] BindTNALog(string OrderWiseId)
    {
        DataTable dt = null;
        string str = "";
        List<CLog> details = new List<CLog>();
        str = " Select PreviousStatus,CONVERT(varchar(15),TargetDate,103) TargetDate ,CONVERT(varchar(15),ReviseDate,103) ReviseDate";
        str += " , CONVERT(varchar(15),StatusReviseDate,103) StatusReviseDate, CONVERT(varchar(15),StatusRevisedOn,103) StatusRevisedOn ,Status_Remark ";
        str += " from  TBL_T_AND_A_REVISED where ORDERWISEID=" + OrderWiseId + " ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CLog LogDetail = new CLog();
            LogDetail.PreStatus = dtrow["PreviousStatus"].ToString();
            LogDetail.TargetDate = dtrow["TargetDate"].ToString();
            LogDetail.RevisedDate = dtrow["ReviseDate"].ToString();
            LogDetail.CompleteDate = dtrow["StatusReviseDate"].ToString();
            LogDetail.UpdatedDate = dtrow["StatusRevisedOn"].ToString();
            LogDetail.Remark = dtrow["Status_Remarks"].ToString();
            details.Add(LogDetail);
        }
        return details.ToArray();
    }
    public class CLog
    {
        public string PreStatus { get; set; }
        public string TargetDate { get; set; }
        public string RevisedDate { get; set; }
        public string CompleteDate { get; set; }
        public string UpdatedDate { get; set; }
        public string Remark { get; set; }
    }
    #endregion
    #region Update Record
    [WebMethod]
    public static string Updaterecord(CMainGrid[] GridMaindata)
    {
        int ret = 0;
        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {
            string str = " Select isnull(Fit_Lock,'N')  from Export_ORder Where Key_NUmber = '" + Mainrow.KeyNo + "'";

            if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString() == "N" && Mainrow.activId == "1124" && Mainrow.completionDt != "")
            {
                return "1$" + Mainrow.KeyNo; //only For alert msg
            }

            if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString() == "N" && Mainrow.activId == "1137" && Mainrow.completionDt != "")
            {

                return "2$" + Mainrow.KeyNo; //only For alert msg
            }

            SqlParameter[] paramsToMain = new SqlParameter[12];

            paramsToMain[0] = new SqlParameter("@Key_number", SqlDbType.VarChar);
            paramsToMain[0].Value = Mainrow.KeyNo;

            paramsToMain[1] = new SqlParameter("@ActivityId", SqlDbType.Int);
            paramsToMain[1].Value = Mainrow.activId;

            paramsToMain[2] = new SqlParameter("@TargetDate", SqlDbType.VarChar);
            paramsToMain[2].Value = Mainrow.targetDate;

            paramsToMain[3] = new SqlParameter("@ExclosureDate", SqlDbType.VarChar);
            paramsToMain[3].Value = Mainrow.ExpDate;

            paramsToMain[4] = new SqlParameter("@CompleteDate", SqlDbType.VarChar);
            paramsToMain[4].Value = Mainrow.completionDt;

            paramsToMain[5] = new SqlParameter("@Remark", SqlDbType.VarChar);
            paramsToMain[5].Value = Mainrow.Statusremark;

            paramsToMain[6] = new SqlParameter("@OrderId", SqlDbType.Int);
            paramsToMain[6].Value = Mainrow.RID;

            paramsToMain[7] = new SqlParameter("@Status", SqlDbType.VarChar);
            paramsToMain[7].Value = Mainrow.CurrentStatus;

            paramsToMain[8] = new SqlParameter("@ClosureRemark", SqlDbType.VarChar);
            paramsToMain[8].Value = Mainrow.ClosureRemark;

            paramsToMain[9] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
            paramsToMain[9].Value = HttpContext.Current.Request.UserHostAddress;

            paramsToMain[10] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToMain[10].Value = Mainrow.Compcode;

            paramsToMain[11] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToMain[11].Value = Mainrow.LoginUser;

            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPUpdateTNA", paramsToMain).ToString());

        }

        //CommanClass o = new CommanClass();
        //o.CheckStatusT();
        //o.CheckStatusT();

        return "0";

    }

    public class CMainGrid
    {
        public string KeyNo { get; set; }
        public string ExpDate { get; set; }
        public string CurrentStatus { get; set; }
        public string Statusremark { get; set; }
        public string completionDt { get; set; }
        public string ClosureRemark { get; set; }
        public string activId { get; set; }
        public string RID { get; set; }
        public string targetDate { get; set; }
        public string Compcode { get; set; }
        public string LoginUser { get; set; }
    }

    #endregion
    #region Removeh Ex closure Date
    [WebMethod]
    public static int DeleteExCloseDate(CMainGrid[] GridMaindata)
    {
        int outresult = 0;
        //int LogID;
        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {
            outresult = ReviseTandA(Convert.ToInt32(Mainrow.RID), Mainrow.ExpDate, Mainrow.targetDate.ToString(), "01-Jan-2014", Mainrow.Statusremark, Mainrow.ClosureRemark.ToUpper(), Mainrow.CurrentStatus, Mainrow.CurrentStatus, false, Mainrow.Compcode, 0);
        }
        return outresult;
    }
    #endregion
    #region Remove Complete Date
    [WebMethod]
    public static int DeleteCompltionDate(CMainGrid[] GridMaindata)
    {
        int outresult = 0;
        // int LogID;
        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {
            outresult = ReviseTandA(Convert.ToInt32(Mainrow.RID), Mainrow.ExpDate
                , Mainrow.targetDate, "01-Jan-2014", Mainrow.Statusremark, Mainrow.ClosureRemark.ToUpper(), Mainrow.CurrentStatus, Mainrow.CurrentStatus, false, Mainrow.Compcode, 1);

        }
        return outresult;
    }
    #endregion
    #region Permisssion Page
    public string Permisssion(string UserName)
    {

        DataTable dt = new DataTable();

        // string Perminame = "";
        string TargetPer = "0";
        string CComplPer = "0";
        string CExpectedPer = "0";
        TargetPer = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
           , CommandType.Text, "Select Isnull(TargateDtUpdation,0) from    USER_RIGHT where [User]='" + UserName + "'").ToString();
        dt = WService.GetPermissions("TNA UPDATION", Session["LoginName"].ToString());

        DataView Dv = dt.DefaultView;
        DataView Dv1 = dt.DefaultView;

        Dv.RowFilter = "PermissionName = 'CLEAR COMPLETION DT' ";
        if (Dv.Count > 0)
            CComplPer = "1";

        Dv1.RowFilter = " PermissionName = 'CLEAR EXPECTED DT' ";
        if (Dv1.Count > 0)
            CExpectedPer = "1";

        //  return "Targer#" + TargetPer + "$" + "Completion#" + CComplPer + "$" + "Expected#" + CExpectedPer + "$";
        return TargetPer + "$" + CComplPer + "$" + CExpectedPer + "$";


    }
    #endregion
    #region Clear Main Function
    public static int ReviseTandA(int orderWiseID, string TarGetDate, string ReviseDate, string StatusReviseDate,
       string StatusRemark, string APDReason, string CurrentStatus, string CurrentUpdatedStatus, bool StatusChanged, string compcode, int ClearFlag)
    {
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[19];

            paramsToStore[0] = new SqlParameter("@OrderWiseID", SqlDbType.Int);
            paramsToStore[0].Value = orderWiseID;
            paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.Int);
            paramsToStore[1].Value = 0;
            paramsToStore[2] = new SqlParameter("@StyleID", SqlDbType.Int);
            paramsToStore[2].Value = 0;
            paramsToStore[3] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            paramsToStore[3].Size = 30;
            paramsToStore[3].Value = "";
            paramsToStore[4] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
            paramsToStore[4].Size = 30;
            paramsToStore[4].Value = "";
            paramsToStore[5] = new SqlParameter("@TarGetDate", SqlDbType.VarChar);
            paramsToStore[5].Value = TarGetDate;
            paramsToStore[6] = new SqlParameter("@ReviseDate", SqlDbType.VarChar);
            paramsToStore[6].Value = ReviseDate;
            paramsToStore[7] = new SqlParameter("@StatusReviseDate", SqlDbType.VarChar);
            if (StatusReviseDate.ToString() == "1/1/0001 12:00:00 AM")
                paramsToStore[7].Value = DBNull.Value;
            else
                paramsToStore[7].Value = StatusReviseDate;
            paramsToStore[8] = new SqlParameter("@ActivityID", SqlDbType.Int);
            paramsToStore[8].Value = 0;
            paramsToStore[9] = new SqlParameter("@StatusRemark", SqlDbType.VarChar);
            paramsToStore[9].Size = 500;
            paramsToStore[9].Value = StatusRemark.Replace("'", "''");
            paramsToStore[10] = new SqlParameter("@APDReason", SqlDbType.VarChar);
            paramsToStore[10].Size = 500;
            paramsToStore[10].Value = APDReason.Replace("'", "''");
            paramsToStore[11] = new SqlParameter("@CurrentStatus", SqlDbType.VarChar);
            paramsToStore[11].Size = 50;
            paramsToStore[11].Value = CurrentStatus.Replace("'", "''");
            paramsToStore[12] = new SqlParameter("@CurrentUpdatedStatus", SqlDbType.VarChar);
            paramsToStore[12].Size = 50;
            paramsToStore[12].Value = CurrentUpdatedStatus.Replace("'", "''");
            paramsToStore[13] = new SqlParameter("@StatusChanged", SqlDbType.Bit);
            paramsToStore[13].Value = StatusChanged;
            paramsToStore[14] = new SqlParameter("@compcode", SqlDbType.VarChar);
            paramsToStore[14].Size = 50;
            paramsToStore[14].Value = compcode.Replace("'", "''");

            paramsToStore[15] = new SqlParameter("@PageURL", SqlDbType.VarChar);
            paramsToStore[15].Value = HttpContext.Current.Request.Url.ToString();

            paramsToStore[16] = new SqlParameter("@IPaddress", SqlDbType.VarChar);
            paramsToStore[16].Value = HttpContext.Current.Request.UserHostAddress;

            paramsToStore[17] = new SqlParameter("@ClearFlag", SqlDbType.Int);
            paramsToStore[17].Value = ClearFlag;

            paramsToStore[18] = new SqlParameter("@id", SqlDbType.Int);
            paramsToStore[18].Direction = ParameterDirection.Output;

            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_InsertRevised_T_and_A_NEW1_test", paramsToStore);
            if (a > 0)
                return a;
            else
                return 0;
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
            return 0;
        }

    }
    #endregion
    #region Check Session
    [WebMethod]
    public static string CheckSession()
    {
        string retVal = "1";

        if (HttpContext.Current.Session.Count == 0 || HttpContext.Current.Session["UID"] == null || HttpContext.Current.Session["CookieConnection"] == null || HttpContext.Current.Session["LoginName"] == null || HttpContext.Current.Session["UserProfile"] == null)
        {
            retVal = "0";
        }

        return retVal;

    }
    #endregion
}