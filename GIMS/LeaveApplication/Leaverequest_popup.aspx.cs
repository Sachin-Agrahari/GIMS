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

public partial class Forms_LeaveApplication_Leaverequest_popup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string DDate = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");

        var PayCode = "";
        if (Request.QueryString["PayCode"] != null)
            PayCode = Request.QueryString["PayCode"].ToString();

        if (Request.QueryString["DDate"] != null)
            DDate = Request.QueryString["DDate"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + DDate + "','" + PayCode + "');", true);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindLeaveCode(string Code, string DateOffice, string CompID, string ApplyType)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        var SaviorIP = ConfigurationManager.AppSettings["SaviorIP"].ToString();
        cmdstr = "[" + SaviorIP + "].Saviorsgaurav.dbo.[Sp_GetLeaveData_User] '" + Code + "','" + DateOffice + "'," + CompID + " ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        CommonClass _leaveCode = new CommonClass();
        if (ApplyType != "MIS")
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                _leaveCode = new CommonClass();
                _leaveCode.DataID = dtrow["LeaveName"].ToString();
                _leaveCode.DataValue = dtrow["LeaveCode"].ToString();
                details.Add(_leaveCode);
            }
        }
        else
        {
            _leaveCode = new CommonClass();
            _leaveCode.DataID = "MIS";
            _leaveCode.DataValue = "MISPUNCH";
            details.Add(_leaveCode);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindPremises(string CompCode)
    {

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string strget = String.Empty;
        strget = " Select N_CompCode,CompCode from Premises where Active = 1 and CompCode <> '" + CompCode + "' Order by 1 ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        CommonClass user = new CommonClass();
        user = new CommonClass();
        user.N_Compcode = "OUTSIDE";
        user.Compcode = "OUTSIDE";
        details.Add(user);
        foreach (DataRow dtrow in dt.Rows)
        {
            user = new CommonClass();
            user.N_Compcode = dtrow["N_CompCode"].ToString();
            user.Compcode = dtrow["CompCode"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }

    #region  "Bind" "Employee Details"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindEmpDetails(string EmpCode)
    {

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string strget = String.Empty;
        //    String Comp_id = HttpContext.Current.Session["CompanyID"].ToString();

        //   strget = " Sp_Emp_Master_Details '" + EmpCode + "','2','','' ,'','developer',0,''," + Comp_id + "";

        strget = " Select E.CODE,E.EMPL_NAME,DE.DEPARTMENT_NAME,DS.DESIGNATION_NAME,isnull(P.N_CompCode,L.LOCATION_NAME) N_CompCode,E.CompanyName,case when ISNULL(E.Reporting_Head_Name,'') <> '' then E.Reporting_Head_Name else REP.TITLE_Name + ' ' + REP.EMPL_NAME end  Report_To_Name ";
        //strget += " ,case when isnull(E.LeaveAllowDays,0) = 0 then  isnull((Select DATEDIFF(d, DateAdd(dd,0,MAX(DateOffice) ),GETDATE())  from Vw_SaviorTimeRegister where PAyCode =E.CODE and CompanyID =  E.CompanyName  and Status= 'P'),0) else E.LeaveAllowDays end BackDay";
        strget += " ,case when isnull(E.LeaveAllowDays,0) = 0 then  isnull((Select DATEDIFF(d,MAX(DDate),GETDATE()) from DaysList where DDate < Convert(date,GETDATE()) and Holiday = 0  ),0) else E.LeaveAllowDays end BackDay,P.Compcode";
        strget += " from Pads..View_EmpPersonalDetail E ";
        strget += " Left join Pads..View_PADSDepartment DE on E.DEPARTMENT = DE.ID and E.CompanyName = DE.CompanyName";
        strget += " Left join Pads..View_PADSDesignation DS on E.DESIGNATION = DS.ID and E.CompanyName = DS.CompanyName ";
        strget += " left Join Pads..View_PADSLocation L on E.LOCATION = L.ID and E.CompanyName = L.CompanyName ";
        strget += " Left Join PREMISES P on P.CompCode = L.CompCode ";
        strget += " Left join Pads..View_EmpPersonalDetail REP on REP.Code = E.Reporting_Head_Code and REP.CompanyName  = E.Reporting_Head_Company ";
        strget += " where E.CODE = '" + EmpCode + "'  and E.STATUS <> '2' and E.CompanyName in (1,2,3,4) ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.CODE = dtrow["CODE"].ToString();
            user.EMPL_NAME = dtrow["EMPL_NAME"].ToString();
            user.DESIGNATION_NAME = dtrow["DESIGNATION_NAME"].ToString();
            user.DEPARTMENT_NAME = dtrow["DEPARTMENT_NAME"].ToString();
            user.N_Compcode = dtrow["N_CompCode"].ToString();
            user.CompanyID = dtrow["CompanyName"].ToString();
            user.Report_To_Name = dtrow["Report_To_Name"].ToString();
            user.Compcode = dtrow["Compcode"].ToString();
            // user.BackDay = dtrow["BackDay"].ToString();
            user.BackDay = DateTime.Now.AddDays(-Int32.Parse(dtrow["BackDay"].ToString())).ToString("yyyy-MM-dd");
            details.Add(user);

        }
        return details.ToArray();
    }
    #endregion

    #region Save GridData
    [WebMethod]
    public static string Save(CommonClass[] GridJdata)
    {
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;

        ip = addr[1].ToString();

        string User = "DIRECT";// HttpContext.Current.Session["USER_NAME"].ToString();

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                // String Comp_id = HttpContext.Current.Session["CompanyID"].ToString();
                string str = " select isnull(Max(RefNo),0)+1 from  Pads..tblLeaveRequest ";
                str = SqlHelper.ExecuteScalar(trans, CommandType.Text, str).ToString();

                foreach (CommonClass row in GridJdata.ToList())
                {

                    SqlParameter[] paramsToStore = new SqlParameter[16];

                    paramsToStore[0] = new SqlParameter("@RefNo", SqlDbType.VarChar);
                    paramsToStore[0].Value = str;

                    paramsToStore[1] = new SqlParameter("@CompanyID", SqlDbType.VarChar);
                    paramsToStore[1].Value = row.CompanyID;

                    paramsToStore[2] = new SqlParameter("@EmpCode", SqlDbType.VarChar);
                    paramsToStore[2].Value = row.CODE.ToString().ToUpper();

                    paramsToStore[3] = new SqlParameter("@DateOffice", SqlDbType.VarChar);
                    paramsToStore[3].Value = row.DDate;

                    paramsToStore[4] = new SqlParameter("@LeaveCode", SqlDbType.VarChar);
                    paramsToStore[4].Value = row.LeaveCode;

                    paramsToStore[5] = new SqlParameter("@LeaveType", SqlDbType.VarChar);
                    paramsToStore[5].Value = row.LeaveType;

                    paramsToStore[6] = new SqlParameter("@LeaveValue", SqlDbType.VarChar);
                    paramsToStore[6].Value = row.LeaveValue;

                    paramsToStore[7] = new SqlParameter("@Reason", SqlDbType.VarChar);
                    paramsToStore[7].Value = row.Reason;

                    paramsToStore[8] = new SqlParameter("@AttchName", SqlDbType.VarChar);
                    paramsToStore[8].Value = row.FName;

                    paramsToStore[9] = new SqlParameter("@EntryBy", SqlDbType.VarChar);
                    paramsToStore[9].Value = User;

                    paramsToStore[10] = new SqlParameter("@EntryIPNo", SqlDbType.VarChar);
                    paramsToStore[10].Value = ip;

                    paramsToStore[11] = new SqlParameter("@UpdateBy", SqlDbType.VarChar);
                    paramsToStore[11].Value = User;

                    paramsToStore[12] = new SqlParameter("@UpdateIPNo", SqlDbType.VarChar);
                    paramsToStore[12].Value = ip;

                    paramsToStore[13] = new SqlParameter("@WFH", SqlDbType.VarChar);
                    paramsToStore[13].Value = (row.LeaveName.Trim() == "WFH" ? 1 : 0);

                    paramsToStore[14] = new SqlParameter("@VisitLocation", SqlDbType.VarChar);
                    paramsToStore[14].Value = row.VisitLocation;

                    paramsToStore[15] = new SqlParameter("@Punch_In_Date", SqlDbType.DateTime);
                    paramsToStore[15].Value = ((row.Punch_In_Date == "" || row.LeaveCode != "MIS" ) ? null : row.Punch_In_Date);

                    SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Pads..Ol_SpLeaveRequest", paramsToStore).ToString();

                }
                trans.Commit();
                conn.Close();

                return "1";


            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
        }



        return "0";
    }
    #endregion

    #region Employee :: Details

    [WebMethod]
    public static List<Dictionary<string, object>> BindLeaveData(string EmpCode, string FDate, string TDate, string ShowType, string CompanyID, string ApplyType)
    {
        string userName = "DIRECT";// HttpContext.Current.Session["USER_NAME"].ToString();
        DataTable dt = null;

        string str = "  Pads..Sp_GetLeaveRequestData " + CompanyID + ",'" + EmpCode + "','" + FDate + "','" + TDate + "','" + userName + "','" + ShowType + "','" + ApplyType + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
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

    #region "CommonClass"
    public class CommonClass
    {
        HttpContext context { get; set; }
        public string N_Compcode { get; set; }
        public string Compcode { get; set; }
        public string CODE { get; set; }
        public string EMPL_NAME { get; set; }
        public string DESIGNATION_NAME { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string FName { get; set; }
        public string DDate { get; set; }
        public string LeaveName { get; set; }
        public string LeaveCode { get; set; }
        public string LeaveType { get; set; }
        public string LeaveValue { get; set; }
        public string Reason { get; set; }
        public string AttchName { get; set; }
        public string CompanyID { get; set; }
        public string Report_To_Name { get; set; }
        public string BackDay { get; set; }
        public string VisitLocation { get; set; }

        public string DataValue { get; set; }
        public string DataID { get; set; }
        public string Punch_In_Date { get; set; }

    }
    #endregion


}