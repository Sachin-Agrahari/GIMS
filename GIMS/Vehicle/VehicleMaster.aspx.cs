using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Vehicle_VehicleMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //var Paycode = "";
        //var CompanyID = "";

        //if (Request.QueryString["Paycode"] != null)
        //    Paycode = Request.QueryString["Paycode"].ToString();

        //if (Request.QueryString["CompanyID"] != null)
        //    CompanyID = Request.QueryString["CompanyID"].ToString();

        //   ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "Loadform('" + Paycode + "', '" + CompanyID + "');", true);

    }

    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    [WebMethod]
    public static int SaveRecord(string VechicleCategory, string REGNUMBER, string DATEOFPURCHASE, string MAKE, string VEHICLETYPE, string FuelType
        , string CompanyID, string CompCode, string InsuranceNo, string InsuranceDue, string InsuranceType, string EMPCODE, string EMPCompanyID
        , string EMPDesig, string Pollution, string InsuranceCompany, string InsuranceAmount, string InsurancePremium)
    {
        int ret = 0;
        string IP_NO = HttpContext.Current.Request.UserHostAddress;

        DataSet ds = new DataSet();
        string str = " Select * from vehicle..VEHICLE_MASTER where REGNUMBER = '" + REGNUMBER + "' ";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                   CommandType.Text, str);
        if (ds.Tables[0].Rows.Count > 0)
        {
            str = " update vehicle..VEHICLE_MASTER Set ";
            str += " VechicleCategory =  '" + VechicleCategory + "',REGNUMBER =  '" + REGNUMBER + "' ,DATEOFPURCHASE =  '" + DATEOFPURCHASE + "',MAKE =  '"
                + MAKE + "',VEHICLETYPE =  '" + VEHICLETYPE + "',FuelType =  '" + FuelType + "',CompanyID =  '" + CompanyID + "',CompCode =  '" + CompCode + "',InsuranceNo =  '"
                + InsuranceNo + "',InsuranceType =  '" + InsuranceType + "',InsuranceDue =  " + (InsuranceDue == "" ? "null" : "'" + InsuranceDue + "'") + ",EMPCODE =  '" + EMPCODE
                + "',EMPCompanyID =  '" + EMPCompanyID + "',EMPDesig =  '" + EMPDesig + "',UpdateBy =  '" + HttpContext.Current.Session["LoginName"] + "',UpdateDate=getdate()";
            str += ",Pollution =  " + (Pollution == "" ? "null" : "'" + Pollution + "'") + ",InsuranceCompany='" + InsuranceCompany
                + "',InsurancePremium='" + InsurancePremium + "',InsuranceAmount='" + InsuranceAmount + "' where    REGNUMBER = '" + REGNUMBER + "' ";

        }
        else
        {
            str = " insert into vehicle..VEHICLE_MASTER(VechicleCategory,REGNUMBER,DATEOFPURCHASE,MAKE,VEHICLETYPE,FuelType,CompanyID,CompCode,InsuranceNo,InsuranceDue,InsuranceType,EMPCODE, ";
            str += " EMPCompanyID,EMPDesig,Entryby,EntryDate,Pollution,InsuranceCompany,InsurancePremium,InsuranceAmount) ";
            str += "  values('" + VechicleCategory + "','" + REGNUMBER + "','" + DATEOFPURCHASE + "','" + MAKE + "','" + VEHICLETYPE + "','" + FuelType + "','" + CompanyID + "','" + CompCode
                + "','" + InsuranceNo + "'," + (InsuranceDue == "" ? "null" : "'" + InsuranceDue + "'") + ",'" + InsuranceType + "','" + EMPCODE + "','" + EMPCompanyID
                + "','" + EMPDesig + "','" + HttpContext.Current.Session["LoginName"] + "',GetDate()," + (Pollution == "" ? "null" : "'" + Pollution + "'")
                + ",'" + InsuranceCompany + "','" + InsurancePremium + "','" + InsuranceAmount + "')";
        }
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);



        return ret;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetData(string REGNUMBER)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = " Select VechicleCategory,REGNUMBER,Convert(varchar,DATEOFPURCHASE,106) DATEOFPURCHASE,MAKE,VEHICLETYPE,CompanyID,CompCode,";
            strvalt += " InsuranceNo,Convert(varchar,InsuranceDue,106) InsuranceDue,InsuranceType,EMPCODE, ";
            strvalt += " EMPCompanyID,EMPDesig,P.EMPL_Name,Convert(varchar,Pollution,106) Pollution,InsuranceCompany,InsurancePremium,InsuranceAmount from vehicle..VEHICLE_MASTER V  ";
            strvalt += " Left join  Pads..PADS_EmpPersonalDetail P on V.EMPCODE = P.Code and V.EMPCompanyID = P.CompanyName ";
            strvalt += " where REGNUMBER = '" + REGNUMBER + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.Text, strvalt);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.VechicleCategory = dtrow["VechicleCategory"].ToString();
                Common.REGNUMBER = dtrow["REGNUMBER"].ToString();
                Common.DATEOFPURCHASE = dtrow["DATEOFPURCHASE"].ToString();
                Common.MAKE = dtrow["MAKE"].ToString();
                Common.VEHICLETYPE = dtrow["VEHICLETYPE"].ToString();
                Common.CompanyID = dtrow["CompanyID"].ToString();
                Common.CompCode = dtrow["CompCode"].ToString();
                Common.InsuranceNo = dtrow["InsuranceNo"].ToString();
                Common.InsuranceDue = dtrow["InsuranceDue"].ToString();
                Common.InsuranceType = dtrow["InsuranceType"].ToString();
                Common.EMPCODE = dtrow["EMPCODE"].ToString();
                Common.EMPCompanyID = dtrow["EMPCompanyID"].ToString();
                Common.EMPDesig = dtrow["EMPDesig"].ToString();
                Common.EMPL_Name = dtrow["EMPL_Name"].ToString();
                Common.Pollution = dtrow["Pollution"].ToString();
                Common.InsuranceCompany = dtrow["InsuranceCompany"].ToString();
                Common.InsurancePremium = dtrow["InsurancePremium"].ToString();
                Common.InsuranceAmount = dtrow["InsuranceAmount"].ToString();
                details.Add(Common);
            }

        }
        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] VehCategory()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = "  Select * from vehicle..VehCategory ORder by 3";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataValue = dtrow["name"].ToString().Trim();
            StKey.DataID = dtrow["Code"].ToString().Trim();
            details.Add(StKey);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCompany()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = "  Select * from Company where ShowInLoginForm = 1  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataValue = dtrow["Company"].ToString().Trim();
            StKey.DataID = dtrow["id"].ToString().Trim();
            details.Add(StKey);
        }

        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises(string companyid)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = " Select * from Premises where companyid =  " + companyid + " and Work_Asset='Y'  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataValue = dtrow["Premises"].ToString().Trim();
            StKey.DataID = dtrow["CompCode"].ToString().Trim();
            details.Add(StKey);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindInsuranceCompany()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = " Select InsuranceCompany From vehicle..VEHICLE_MASTER  Group by InsuranceCompany  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataValue = dtrow["InsuranceCompany"].ToString().Trim();
            StKey.DataID = dtrow["InsuranceCompany"].ToString().Trim();
            details.Add(StKey);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindMake()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = " Select MAKE From vehicle..VEHICLE_MASTER  Group by MAKE  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataValue = dtrow["MAKE"].ToString().Trim();
            StKey.DataID = dtrow["MAKE"].ToString().Trim();
            details.Add(StKey);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindVEHICLETYPE()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = " Select VEHICLETYPE From vehicle..VEHICLE_MASTER  Group by VEHICLETYPE  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataValue = dtrow["VEHICLETYPE"].ToString().Trim();
            StKey.DataID = dtrow["VEHICLETYPE"].ToString().Trim();
            details.Add(StKey);
        }
        return details.ToArray();
    }


    [WebMethod]
    public static List<Dictionary<string, object>> BindData(string EmpName, string EmployeeStatus, string F_Name, string PF_Number, string ESI_number, string CompID, string Premises)
    {
        DataTable dt = null;
        string User = "dEVELOPER";// HttpContext.Current.Session["USER_NAME"].ToString();
        string str = " PADS..Sp_Emp_Master_Details '" + EmpName + "','" + EmployeeStatus + "','" + F_Name + "','" + PF_Number + "'";
        str += " ,'" + ESI_number + "','" + User + "','0','" + Premises + "'";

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

    [WebMethod]
    public static List<Dictionary<string, object>> BindVehicleData(string Search)
    {
        DataTable dt = null;

        string str = "";
        str = " Select VC.Name VechicleCategory,REGNUMBER,Convert(varchar,DATEOFPURCHASE,106) DATEOFPURCHASE,MAKE,VEHICLETYPE,CompanyID,CompCode,InsuranceNo";
        str += "  ,Convert(varchar,InsuranceDue,106) InsuranceDue,InsuranceType,EMPCODE, ";
        str += " EMPCompanyID,EMPDesig,P.EMPL_Name from vehicle..VEHICLE_MASTER V 	Left Join vehicle..VehCategory VC on VC.Code = V.VechicleCategory ";
        str += " Left join  Pads..PADS_EmpPersonalDetail P on V.EMPCODE = P.Code and V.EMPCompanyID = P.CompanyName ";
        str += "  where REGNUMBER Like '%" + Search + "%' OR  EMPCODE = '" + Search + "' OR EMPL_Name Like '" + Search + "%'   ";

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


    public class CCommon
    {
        public string DataValue { get; set; }
        public string DataID { get; set; }

        public string VechicleCategory { get; set; }
        public string REGNUMBER { get; set; }
        public string DATEOFPURCHASE { get; set; }
        public string MAKE { get; set; }
        public string VEHICLETYPE { get; set; }
        public string CompanyID { get; set; }
        public string CompCode { get; set; }
        public string InsuranceNo { get; set; }
        public string InsuranceDue { get; set; }
        public string InsuranceType { get; set; }
        public string EMPCODE { get; set; }
        public string EMPCompanyID { get; set; }
        public string EMPL_Name { get; set; }
        public string EMPDesig { get; set; }
        public string Entryby { get; set; }
        public string EntryDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateDate { get; set; }
        public string Pollution { get; set; }
        public string InsuranceCompany { get; set; }

        public string InsurancePremium { get; set; }
        public string InsuranceAmount { get; set; }

    }
}