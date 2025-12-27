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

public partial class ExportOrder_Entry_ThreadCalculation_Default : System.Web.UI.Page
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

        string OB_Stage = "", Garment = "";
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

    #region "ACCESSORY TYPE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindAccType(string BuyerID, string StyleID, string KeyNumber, string SampleStage, string Size, string ThreadType)
    {

        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
        string strget = String.Empty;
        strget = "Sp_Thread_Calculation_ADD_Edit '2','" + BuyerID + "','" + StyleID + "','" + KeyNumber + "','" + SampleStage + "','" + Size + "','" + ThreadType + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataID = dtrow["id"].ToString().ToUpper();
            Obj.DataValue = dtrow["TYPE"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "COLOUR"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindColour(string BuyerID, string StyleID, string KeyNumber, string SampleStage, string Size, string ThreadType)
    {

        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
        string strget = String.Empty;
        strget = "Sp_Thread_Calculation_ADD_Edit '3','" + BuyerID + "','" + StyleID + "','" + KeyNumber + "','" + SampleStage + "','" + Size + "','" + ThreadType + "'";
        //strget = "Select id,NAME from COLOUR where Active =1 ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataID = dtrow["Colour"].ToString().ToUpper();
            Obj.DataValue = dtrow["Colour"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "MAC TYPE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindMacType()
    {

        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
        string strget = String.Empty;
        strget = "Sp_OparationBreak 4,'',''";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataID = dtrow["MachineType"].ToString().ToUpper();
            Obj.DataValue = dtrow["MachineType"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "BUYRE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindBuyer(string Type, string CompCode)
    {
        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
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
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataID = dtrow["Id"].ToString().ToUpper();
            Obj.DataValue = dtrow["buyer"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "STYLE"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindStyle(string Type, string BuyerID, string CompCode)
    {
        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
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
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataID = dtrow["id"].ToString().ToUpper();
            Obj.DataValue = dtrow["Styleno"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "Sample Size"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindSampleSize(string KeyNo, string StyleID)
    {

        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
        string strget = String.Empty;

        strget = " Select C.* from SIZE_MA S cross apply ( ";
        strget += "  values  ";
        strget += "  ('S1',S.S1 ), ";
        strget += "  ('S2',S.S2 ), ";
        strget += "  ('S3',S.S3 ), ";
        strget += "  ('S4',S.S4 ), ";
        strget += "  ('S5',S.S5 ), ";
        strget += "  ('S6',S.S6 ), ";
        strget += "  ('S7',S.S7 ), ";
        strget += "  ('S8',S.S8 ), ";
        strget += "  ('S9',S.S9 ), ";
        strget += "  ('S10',S.S10), ";
        strget += "  ('S11',S.S11), ";
        strget += "  ('S12',S.S12),  ";
        strget += "  ('S13',S.S13), ";
        strget += "  ('S14',S.S14), ";
        strget += "  ('S15',S.S15) ";
        strget += "   ) c (SizeRow,Size)  ";
        strget += "  where id =  (Select distinct SSD.SIZE_TYPE from STYLE_SIZE_DELIVERY SSD  ";
        strget += "                     Left Join Export_Order_Detail EOD on SSD.EDP_NUMBER = EOD.EDP_NUMBER ";
        strget += "               where SSD.KEY_NUMBER = '" + KeyNo + "' and EOD.STYLE = " + StyleID + " and SSD.STATUS <>'Cancelled' ";
        strget += "  ) and C.Size <> '' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataValue = dtrow["Size"].ToString().ToUpper();
            Obj.DataID = dtrow["Size"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "ForStyle"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindForStyle(string KeyNo, string StyleID)
    {

        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
        string strget = String.Empty;

        strget = " Select Styleno,StyleID from VW_FR_SubStyle where Key_Number = '" + KeyNo + "' ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataValue = dtrow["Styleno"].ToString().ToUpper();
            Obj.DataID = dtrow["StyleID"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "Thread_Cal"
    [WebMethod]
    public static List<Dictionary<string, object>> Thread_Cal(string BuyerID, string StyleID, string KeyNumber, string SampleStage, string Size, string ThreadType,int CopyType)
    {
        DataTable dt = null;
        string strget = "";

        strget = "Sp_Thread_Calculation_ADD_Edit '1','" + BuyerID + "','" + StyleID + "','" + KeyNumber + "','" + SampleStage + "','" + Size + "','" + ThreadType + "','" + CopyType + "'";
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

    #region "SAVE::UPDATE
    [WebMethod]
    public static int ThreadCalSave(ThreadCal_Cl[] ThreadCal_Cl, string UserName, string Compcode)
    {
        int ret = 0;
        //    string Mret = "0";
        //       string AlogID = "0";
        //    string BlogId = "0";
        int CheckLog = 0;
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        string CUserName = Environment.UserName;

        ip = addr[1].ToString();


        try
        {
            string log = "";
            string KeyNumber = "";
            int cnt = 0;
            foreach (ThreadCal_Cl Cmp in ThreadCal_Cl.ToList())
            {
                Cmp.ThreadType = Cmp.ThreadType.Replace("'", "`");
                if (Cmp.KeyNumber != "")
                    KeyNumber = Cmp.KeyNumber;
                log = "Sp_Thread_Cal_Log " + Cmp.Srno + ",'" + UserName + "'," + Cmp.BuyerID + ",'" + Cmp.StyleId + "','" + Cmp.KeyNumber + "','"
                   + Cmp.SampleStage + "','" + Cmp.SampleSize + "','" + Cmp.Machine + "','" + Cmp.Type + "','" + Cmp.ThreadType + "','"
                   + Cmp.Colour + "'," + Cmp.SeamLength + "," + Cmp.Conversion + "," + Cmp.ThreadUsed + "," + Cmp.ThreadAvg + ",'" + Cmp.Remark + "','" + Compcode + "','Before','" + Cmp.TType + "'";

                if (cnt == 0)
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, log);

                if (Cmp.MarkDelete == "1")
                {
                    log = " Delete from ThreadCalDetails where id = " + Cmp.D_id;
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, log);
                }

                if (Cmp.ThreadType != "")
                {
                    string str = "Sp_Thread_Cal_Insert " + Cmp.Srno + ",'" + UserName + "'," + Cmp.BuyerID + ",'" + Cmp.StyleId + "','" + Cmp.KeyNumber + "','"
                        + Cmp.SampleStage + "','" + Cmp.SampleSize + "','" + Cmp.Machine + "','" + Cmp.Type + "','" + Cmp.ThreadType + "','"
                        + Cmp.Colour + "'," + Cmp.SeamLength + "," + Cmp.Conversion + "," + Cmp.ThreadUsed + "," + Cmp.ThreadAvg + ",'" + Cmp.Remark + "','" + Compcode + "','" + Cmp.TType + "'";

                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                }

                CheckLog = ret;

                cnt++;

                if (ThreadCal_Cl.ToList().Count == cnt)
                    log = "Sp_Thread_Cal_Log " + Cmp.Srno + ",'" + UserName + "'," + Cmp.BuyerID + ",'" + Cmp.StyleId + "','" + Cmp.KeyNumber + "','"
                      + Cmp.SampleStage + "','" + Cmp.SampleSize + "','" + Cmp.Machine + "','" + Cmp.Type + "','" + Cmp.ThreadType + "','"
                      + Cmp.Colour + "'," + Cmp.SeamLength + "," + Cmp.Conversion + "," + Cmp.ThreadUsed + "," + Cmp.ThreadAvg + ",'" + Cmp.Remark + "','" + Compcode + "','After','" + Cmp.TType + "'";
            }

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, log);

            log = "  Update SA Set ThreadTypeTag = null from Style_Accessory SA  ";
            log += "         Left Join Style_Ref_Key_Tag RT on SA.Style_Ref_id = RT.Style_Ref_Id  ";
            log += "where isnull(SA.ThreadTypeTag,'') <> '' and RT.Key_Number = '"+ KeyNumber + "'  ";
            log += "and SA.ThreadTypeTag in (Select ThreadType from ThreadCalDetails where TASrno in (Select TASrno from ThreadCalMaster where KeyNumber =  '" + KeyNumber + "'))  ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, log);

        }
        catch (Exception e)
        {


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


    public class ThreadCal_Cl
    {
        public string DataValue { get; set; }
        public string DataID { get; set; }

        public string Srno { get; set; }
        public string UserName { get; set; }
        public string BuyerID { get; set; }
        public string StyleId { get; set; }
        public string KeyNumber { get; set; }
        public string SampleStage { get; set; }
        public string SampleSize { get; set; }
        public string TType { get; set; }
        public string Machine { get; set; }
        public string Type { get; set; }
        public string ThreadType { get; set; }
        public string Colour { get; set; }
        public string SeamLength { get; set; }
        public string Conversion { get; set; }
        public string ThreadUsed { get; set; }
        public string ThreadAvg { get; set; }
        public string Remark { get; set; }
        public string MarkDelete { get; set; }
        public string D_id { get; set; }

    }
    #endregion

}