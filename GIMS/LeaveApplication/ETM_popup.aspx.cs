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

public partial class Forms_LeaveApplication_ETM_popup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string DDate = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + DDate + "');", true);
    }

    #region  "Bind" "Employee Details"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindEmpDetails(string EmpCode, string FromDate)
    {

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string strget = String.Empty;

        strget = " Select E.CODE,E.EMPL_NAME,DE.DEPARTMENT_NAME,DS.DESIGNATION_NAME,isnull(P.N_CompCode,L.LOCATION_NAME) N_CompCode";
        strget += " ,E.CompanyName,case when ISNULL(E.Reporting_Head_Name,'') <> '' then E.Reporting_Head_Name ";
        strget += " else REP.TITLE_Name + ' ' + REP.EMPL_NAME end  Report_To_Name,isnull(Tmp.Temp1,'') Temp1,isnull(Tmp.Temp2,'') Temp2    ";
        strget += " ,replace(convert(varchar(15),Tmp.DateOffice,106),' ','-') DateOffice";
        strget += ",convert(varchar(10), Tmp.InTime, 108) InTime ,convert(varchar(10), Tmp.OutTime, 108) OutTime ";

        strget += " from Pads..View_EmpPersonalDetail E ";
        strget += " Left join Pads..View_PADSDepartment DE on E.DEPARTMENT = DE.ID and E.CompanyName = DE.CompanyName ";
        strget += " Left join Pads..View_PADSDesignation DS on E.DESIGNATION = DS.ID and E.CompanyName = DS.CompanyName ";
        strget += " left Join Pads..View_PADSLocation L on E.LOCATION = L.ID and E.CompanyName = L.CompanyName  ";
        strget += " Left Join PREMISES P on P.CompCode = L.CompCode  ";
        strget += " Left join Pads..View_EmpPersonalDetail REP on REP.Code = E.Reporting_Head_Code and REP.CompanyName  = E.Reporting_Head_Company  ";
        strget += " Left Join Pads..tblEmpTemperatureRec Tmp on E.Code=Tmp.Empcode and Tmp.DateOffice = '" + FromDate + "'";
        strget += " where E.CODE = '" + EmpCode + "'  and E.STATUS <> '2' ";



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
            user.Temp1 = dtrow["Temp1"].ToString();
            user.Temp2 = dtrow["Temp2"].ToString();
            user.DateOffice = dtrow["DateOffice"].ToString();
            user.InTime = dtrow["InTime"].ToString();
            user.OutTime = dtrow["OutTime"].ToString();
            details.Add(user);

        }
        return details.ToArray();
    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static int SaveDetail(string JEmpCode, string FromDate, int CompanyID, string TempIn, string TempOut)
    {
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        ip = addr[1].ToString();
        JEmpCode = JEmpCode.ToUpper();

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        int Ret = 0;
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                string str = "";
                str = "if not exists(Select * from pads..tblEmpTemperatureRec where EmpCode='" + JEmpCode + "' and DateOffice='" + FromDate + "')";
                str += " begin";
                str += " insert pads..tblEmpTemperatureRec(EmpCode,DateOffice,Temp1,InTime,Company,EntryDate,EntryIPAdd) ";
                str += " values('" + JEmpCode + "','" + FromDate + "','" + TempIn + "',getdate(),'" + CompanyID + "'";
                str += ",getdate(), '" + ip + "')";

                str += " end";

                str += " else Begin";
                str += " update pads..tblEmpTemperatureRec set EntryBy=null";

                if (TempOut != "")
                {
                    str += ", Temp2='" + TempOut + "',OutTime=getdate()";
                }

                str += " where EmpCode='" + JEmpCode + "' and DateOffice='" + FromDate + "'";
                str += " end";

                Ret = int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                trans.Commit();
                conn.Close();

                return Ret;


            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
        }



        return Ret;
    }
    #endregion
    #region Employee :: Details

    [WebMethod]
    public static List<Dictionary<string, object>> BindLeaveData(string EmpCode, string FDate, string CompanyID)
    {
       // string userName = "DIRECT";// HttpContext.Current.Session["USER_NAME"].ToString();
        DataTable dt = null;
        string strget = "";

        strget = " Select E.CODE,E.EMPL_NAME,DE.DEPARTMENT_NAME,DS.DESIGNATION_NAME,isnull(P.N_CompCode,L.LOCATION_NAME) N_CompCode";
        strget += " ,E.CompanyName,case when ISNULL(E.Reporting_Head_Name,'') <> '' then E.Reporting_Head_Name ";
        strget += " else REP.TITLE_Name + ' ' + REP.EMPL_NAME end  Report_To_Name,isnull(Tmp.Temp1,'') Temp1,isnull(Tmp.Temp2,'') Temp2    ";
        strget += " from Pads..View_EmpPersonalDetail E ";
        strget += " Left join Pads..View_PADSDepartment DE on E.DEPARTMENT = DE.ID and E.CompanyName = DE.CompanyName ";
        strget += " Left join Pads..View_PADSDesignation DS on E.DESIGNATION = DS.ID and E.CompanyName = DS.CompanyName ";
        strget += " left Join Pads..View_PADSLocation L on E.LOCATION = L.ID and E.CompanyName = L.CompanyName  ";
        strget += " Left Join PREMISES P on P.CompCode = L.CompCode  ";
        strget += " Left join Pads..View_EmpPersonalDetail REP on REP.Code = E.Reporting_Head_Code and REP.CompanyName  = E.Reporting_Head_Company  ";
        strget += " Left Join Pads..tblEmpTemperatureRec Tmp on E.Code=Tmp.Empcode";
        strget += " where Tmp.DateOffice = '" + FDate + "' and E.CompanyName='" + CompanyID + "'  and E.STATUS <> '2'  Order By Tmp.id Desc";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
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
        public string CODE { get; set; }
        public string EMPL_NAME { get; set; }
        public string DESIGNATION_NAME { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string FName { get; set; }
        public string DDate { get; set; }
        public string LeaveCode { get; set; }
        public string LeaveType { get; set; }
        public string LeaveValue { get; set; }
        public string Reason { get; set; }
        public string AttchName { get; set; }
        public string CompanyID { get; set; }
        public string Report_To_Name { get; set; }
        public string Temp1 { get; set; }
        public string Temp2 { get; set; }
        public string DateOffice { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region  "Bind" "Company"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindCompany()
    {

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string strget = String.Empty;

        strget = "select ID DataId,CompanyName DataValue from pads..Master_Company";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.DataId = dtrow["DataId"].ToString();
            user.DataValue = dtrow["DataValue"].ToString();           
            details.Add(user);

        }
        return details.ToArray();
    }
    #endregion
}