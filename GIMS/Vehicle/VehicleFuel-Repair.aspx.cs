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

public partial class Vehicle_VehicleFuel_Repair : System.Web.UI.Page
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
    public static int SaveRecord(string VehicleServiceType, string TransactDate, CCommonDetail[] Grddata, int AddType)
    {
        int ret = 0;
        string IP_NO = HttpContext.Current.Request.UserHostAddress;
        string str = "";

        foreach (CCommonDetail row in Grddata.ToList())
        {
            if (row.VehicleNo != "")
            {
                if (row.Edit == "1")
                {
                    if (VehicleServiceType == "Fuel")
                    {
                        str = " update vehicle..FUELTRANSACT Set ";
                        str += " VEHICLECODE =  '" + row.VehicleCode + "',EMPCODE =  '" + row.EMPCODE + "' ,SLIPNO =  '" + row.SlipBillNo + "',TRXDATE =  '"
                            + TransactDate + "',PARTYCODE =  '" + row.Party + "',FUELQTY =  '" + row.Quantity + "',RATE =  '" + row.Rate + "'"
                            + ",AMOUNT =  '" + row.Amount + "',Rdescription =  '" + VehicleServiceType + "',FUELTYPE =  '" + row.Type + "',MILEAGE =  " + row.Vehicle_KM
                            + ",CASHSLIP =  '" + row.SlipType + "',SLIPDATE =  '" + row.SlipBillDate + "'";
                        str += " where    TRXNO = '" + row.TransactNo + "'  and   TRXDATE = '" + TransactDate + "' ";
                    }
                    else
                    {
                        str = " update vehicle..FUELTRANSACT Set ";
                        str += " VEHICLECODE =  '" + row.VehicleCode + "',EMPCODE =  '" + row.EMPCODE + "' ,SLIPNO =  '" + row.SlipBillNo + "',TRXDATE =  '"
                            + TransactDate + "',PARTYCODE =  '" + row.Party + "',FUELQTY =  '" + row.Quantity + "',RATE =  '" + row.Rate + "'"
                            + ",AMOUNT =  '" + row.Amount + "',Rdescription =  '" + VehicleServiceType + "',FUELTYPE =  '" + row.Type + "',MILEAGE =  " + row.Vehicle_KM
                            + ",CASHSLIP =  '" + row.SlipType + "',SLIPDATE =  '" + row.SlipBillDate + "'";
                        str += " where    TRXNO = '" + row.TransactNo + "'  and   TRXDATE = '" + TransactDate + "' ";
                    }

                }
                else
                {
                    var TransactNo = GenerateTaxNo(TransactDate);

                    if (VehicleServiceType == "Fuel")
                    {
                        str = " insert into vehicle..FUELTRANSACT(TRXNO,VEHICLECODE,EMPCODE,BILLNO,TRXDATE,PARTYCODE,FUELQTY,RATE,AMOUNT,Rdescription,FUELTYPE ";
                        str += " ,MILEAGE,REMARKS,CASHSLIP,SLIPDATE,Entry_Dt,Dttm) ";
                        str += "  values('" + TransactNo + "','" + row.VehicleCode + "','" + row.EMPCODE + "','" + row.SlipBillNo + "','" + TransactDate + "','" + row.Party
                            + "','" + row.Quantity + "','" + row.Rate + "'," + row.Amount + ",'" + VehicleServiceType + "','" + row.Type + "','" + row.Vehicle_KM
                            + "','" + row.Remarks + "','" + row.SlipType + "','" + row.SlipBillDate + "',GetDate(),GetDate())";
                    }
                    else
                    {
                        str = " insert into vehicle..FUELTRANSACT(TRXNO,VEHICLECODE,EMPCODE,TRXDATE,PARTYCODE,FUELQTY,RATE,AMOUNT,Rdescription,FUELTYPE ";
                        str += " ,MILEAGE,REMARKS,CASHSLIP,BILLNO,SLIPDATE,Entry_Dt,Dttm) ";
                        str += "  values('" + TransactNo + "','" + row.VehicleCode + "','" + row.EMPCODE + "','" + TransactDate + "','" + row.Party
                            + "','" + row.Quantity + "','" + row.Rate + "'," + row.Amount + ",'" + VehicleServiceType + "','" + row.Type + "','" + row.Vehicle_KM
                            + "','" + row.Remarks + "','" + row.SlipType + "','" + row.SlipBillNo + "','" + row.SlipBillDate + "',GetDate(),GetDate())";
                    }
                    //str = " insert into vehicle..FUELTRANSACT(TRXNO,VEHICLECODE,EMPCODE,SLIPNO,TRXDATE,PARTYCODE,FUELQTY,RATE,AMOUNT,REPTYPE,Rdescription,FUELTYPE ";
                    //str += " ,MILEAGE,REMARKS,CASHSLIP,BILLNO,SLIPDATE,Entry_Dt,Dttm) ";
                    //str += "  values('" + TransactNo + "','" + row.VehicleNo + "','" + row.EMPCODE + "','" + row.SlipBillNo + "','" + TransactDate + "','" + row.Party
                    //    + "','" + row.SlipType + "','" + row.SlipBillNo + "'," + (row.SlipBillDate == "" ? "null" : "'" + row.SlipBillDate + "'")
                    //    + ",'" + row.Type + "','" + row.Quantity + "','" + row.Rate + "','" + row.Amount + "','" + HttpContext.Current.Session["LoginName"] + "',GetDate())";
                }

                //if (row.Edit == "1")
                //{
                //    str = " update vehicle..Tbl_VEHICLE_EXPENCES Set ";
                //    str += " Service_Type =  '" + VehicleServiceType + "',VEHICLENO =  '" + row.VehicleNo + "' ,VEHICLE_KM =  '" + row.Vehicle_KM + "',PartyID =  '"
                //        + row.PartyID + "',SlipType =  '" + row.SlipType + "',SlipBillNo =  '" + row.SlipBillNo + "',SlipBillDate =  " + (row.SlipBillDate == "" ? "null" : "'" + row.SlipBillDate + "'")
                //        + ",ServiceType =  '" + row.Type + "',Qty =  '" + row.Quantity + "',RATE =  '" + row.Rate + "',AMOUNT =  " + row.Amount
                //        + ",Update_User =  '" + HttpContext.Current.Session["LoginName"] + "',Update_Dt=getdate()";
                //    str += " where    TRXNO = '" + row.TransactNo + "' ";
                //}
                //else
                //{
                //    var TransactNo = GenerateTaxNo(TransactDate);
                //    str = " insert into vehicle..Tbl_VEHICLE_EXPENCES(TRXNO,TRX_DATE,Service_Type,VEHICLENO,VEHICLE_KM,PartyID,SlipType,SlipBillNo";
                //    str += "  ,SlipBillDate,ServiceType,Qty,RATE,AMOUNT,Entry_User,Entry_Dt) ";
                //    str += "  values('" + TransactNo + "','" + TransactDate + "','" + VehicleServiceType + "','" + row.VehicleNo + "','" + row.Vehicle_KM + "','" + row.PartyID
                //        + "','" + row.SlipType + "','" + row.SlipBillNo + "'," + (row.SlipBillDate == "" ? "null" : "'" + row.SlipBillDate + "'")
                //        + ",'" + row.Type + "','" + row.Quantity + "','" + row.Rate + "','" + row.Amount + "','" + HttpContext.Current.Session["LoginName"] + "',GetDate())";
                //}

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = "  vehicle..SP_Update_KMS   '" + row.VehicleCode + "' ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

        }

        return ret;
    }

    public class CCommonDetail
    {
        public string TransactNo { get; set; }
        public string VehicleCode { get; set; }
        public string VehicleNo { get; set; }
        public string Vehicle_KM { get; set; }
        public string Party { get; set; }
        public string SlipType { get; set; }
        public string SlipBillNo { get; set; }
        public string SlipBillDate { get; set; }
        public string EMPCODE { get; set; }
        public string Remarks { get; set; }

        public string Type { get; set; }
        public string Quantity { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string Edit { get; set; }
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
            strvalt += " EMPCompanyID,EMPDesig,P.EMPL_Name,Convert(varchar,Pollution,106) Pollution,InsuranceCompany from vehicle..VEHICLE_MASTER V  ";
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
                details.Add(Common);
            }

        }
        return details.ToArray();
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindParty()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        // string str = " Select ID,NAME from PTY_MT where id in (Select PTY_MTID from PTY_MT_Type where [TYPE] = 'Vehicle') ORder by 2";

        string str = " Select * from  vehicle..PartyMast where  Active =1 and case when ServiceType not in ('Repair','SERVICE') then 'Fuel' else 'Repair' end = 'Fuel' or ServiceType ='CASH' Order by PartyName ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataValue = dtrow["PartyName"].ToString().Trim();
            StKey.DataID = dtrow["ID"].ToString().Trim();
            details.Add(StKey);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindType(string type)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = " SELECT  Repair FROM  vehicle..RepairMast where Type='" + type + "'  Order by 1  ";
        if (type != "Fuel")
            str = " SELECT  Repair FROM  vehicle..RepairMast where isnull(Type,'') <> '" + type + "'  Order by 1  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon StKey = new CCommon();
            StKey.DataValue = dtrow["Repair"].ToString().Trim();
            StKey.DataID = dtrow["Repair"].ToString().Trim();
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
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateTaxNo(string DDate)
    {
        string ret = "";
        string str = "Select vehicle.dbo.[OL_Fun_Generate_Trans_No] ('" + DDate + "')  ";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return ret;
    }


    [WebMethod]
    public static List<Dictionary<string, object>> BindData(string Search)
    {
        DataTable dt = null;

        string str = " Select  V.TRXNo,Convert(varchar,V.TRXDATE ,106) TRX_DATE,V.FUELTYPE Service_Type, VM.REGNUMBER  VehicleNo,MILEAGE Vehicle_KM, P.PartyName PartyName, (Amount) Amount ";
        str += " ,V.CASHSLIP SlipType,V.SLIPNO,Convert(varchar,V.SLIPDATE ,106)  SlipBillDate,P.Id PartyID  ";
        str += " from vehicle..FUELTRANSACT V  ";
        str += "   Left Join vehicle..PartyMast P on  V.PARTYCODE = P.PartyName   ";
        str += "  Left Join  vehicle..VEHICLEMAST VM on VM.VECHICLECODE = V.VEHICLECODE  ";
        str += " where V.TRXNo Like '%" + Search + "%' ";
        str += " Or  VM.REGNUMBER   Like '%" + Search + "%'  ";
        str += " Or P.Name  Like '%" + Search + "%'  Order by V.SLIPNO desc ";

        //string str = " Select  V.TRXNo,Convert(varchar,V.TRX_DATE ,106) TRX_DATE,Service_Type,VehicleNo,Vehicle_KM, P.Name PartyName, sum(Amount) Amount";
        //str += ",V.SlipType,V.SlipBillNo,Convert(varchar,V.SlipBillDate ,106)  SlipBillDate,V.PartyID ";
        //str += " from vehicle..FUELTRANSACT V ";
        //str += " 	Left Join PTY_MT P on V.PartyID = P.ID ";
        //str += " where V.TRXNO Like '%" + Search + "%' ";
        //str += " Or VEHICLENO  Like '%" + Search + "%'  ";
        //str += " Or P.Name  Like '%" + Search + "%' ";
        //str += " Group by  V.TRXNo,Convert(varchar,V.TRX_DATE ,106),Service_Type,VehicleNo,Vehicle_KM, P.Name,V.SlipType,V.SlipBillNo,Convert(varchar,V.SlipBillDate ,106),V.PartyID   ";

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
    public static List<Dictionary<string, object>> TransDetail(string TRXNo, string TransactDt, string TRXType)
    {
        DataTable dt = null;

        //string str = " Select ROW_NUMBER() Over (Order by ServiceType) SrNo,VehicleNo,Vehicle_KM,V.SlipType,V.SlipBillNo,Convert(varchar,V.SlipBillDate ,106) SlipBillDate ";
        //str += "    ,  ServiceType [Type],Qty Quantity,Rate,Amount, P.Name PartyName,V.PartyID,V.TRXNO TransactNo,V.TRX_DATE  TransactDt,1 Edit ";
        //str += " from vehicle..Tbl_VEHICLE_EXPENCES V ";
        //str += " 	Left Join PTY_MT P on V.PartyID = P.ID ";
        //str += " where 1=1 ";
        //if (TRXNo != "")
        //    str += " and TRXNO = '" + TRXNo + "'";
        //else
        //    str += " and TRX_DATE = '" + TransactDt + "'";

        string str = " Select ROW_NUMBER() Over (Order by V.SLIPNO desc) SrNo,VEHICLECODE ,MILEAGE Vehicle_KM,V.CASHSLIP SlipType,V.SLIPNO SlipBillNo,Convert(varchar,V.SLIPDATE ,106) SlipBillDate  ";
        str += " ,V.FUELTYPE [Type],FUELQTY Quantity,RATE Rate,AMOUNT Amount, P.PartyName PartyName,P.Id PartyID,V.TRXNO TransactNo,V.TRXDATE  TransactDt,1 Edit ,VM.REGNUMBER VehicleNo,V.EMPCODE EmpCode  ";
        str += " from vehicle..FUELTRANSACT V  ";
        str += "	 Left Join vehicle..PartyMast P on  V.PARTYCODE = P.PartyName     ";
        str += "	Left Join  vehicle..VEHICLEMAST VM on VM.VECHICLECODE = V.VEHICLECODE ";
        str += " where 1=1 ";
        if (TRXNo != "")
            str += " and TRXNO = '" + TRXNo + "'";
        else
            str += " and TRXDATE = '" + TransactDt + "'";
        str += "  and  case when V.FUELTYPE  not in ('Repair','SERVICE')  then 'Fuel' else 'Repair' end = '" + TRXType + "'";
        str += " Order by V.SLIPNO desc ";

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
        //str = " Select VC.Name VechicleCategory,REGNUMBER,Convert(varchar,DATEOFPURCHASE,106) DATEOFPURCHASE,MAKE,VEHICLETYPE,CompanyID,CompCode,InsuranceNo";
        //str += "  ,Convert(varchar,InsuranceDue,106) InsuranceDue,InsuranceType,EMPCODE, ";
        //str += " EMPCompanyID,EMPDesig,P.EMPL_Name from vehicle..VEHICLE_MASTER V 	Left Join vehicle..VehCategory VC on VC.Code = V.VechicleCategory ";
        //str += " Left join  Pads..PADS_EmpPersonalDetail P on V.EMPCODE = P.Code and V.EMPCompanyID = P.CompanyName ";
        //str += "  where REGNUMBER Like '%" + Search + "%' OR  EMPCODE = '%" + Search + "%' OR EMPL_Name Like '" + Search + "%'   ";

        str = " Select V.VechicleCategory,REGNUMBER,Convert(varchar,DATEOFPURCHASE,106) DATEOFPURCHASE,MAKE,VEHICLETYPE,CompanyID,Premises CompCode,InsuranceNo";
        str += ",Convert(varchar,InsuranceDue,106) InsuranceDue,''InsuranceType,V.EMPCODE";
        str += ", '' EMPCompanyID, DESIGNATION EMPDesig,P.EMPNAME EMPL_Name,V.VECHICLECODE ";
        str += "from vehicle..VEHICLEMAST V 		";
        str += "	Left join   vehicle..EMPLOYEEMAST P on V.EMPCODE = P.EMPCODE   ";
        str += " where REGNUMBER Like '%" + Search + "%' OR  V.EMPCODE = '%" + Search + "%' OR P.EMPNAME Like '" + Search + "%'";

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
    }

}