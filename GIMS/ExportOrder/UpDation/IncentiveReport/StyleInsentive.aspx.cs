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

public partial class ExportOrder_UpDation_IncentiveReport_StyleInsentive : System.Web.UI.Page
{

    #region "Page"::"Load"
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #endregion
    #region "Bind"::"Incentive Main Grid"
    [WebMethod]
    public static List<Dictionary<string, object>> BindIncentiveGrid(string compcode, string FromDate, string ToDate, string FinalDataID)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(con.ConnectionString);
            connectionStringBuilder.ConnectTimeout = 0;
            con.ConnectionString = connectionStringBuilder.ConnectionString;

            using (SqlCommand cmd = new SqlCommand("Sp_IncentiveDetail '" + FromDate.Trim() + "','" + ToDate.Trim() + "','" + compcode.Trim()
                + "','',''," + FinalDataID + " ", con))
            {
                con.Open();
                cmd.CommandTimeout = con.ConnectionTimeout;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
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
        }
    }
    #endregion

    #region "Bind"::"Mechanic Grid"
    [WebMethod]
    public static List<Dictionary<string, object>> BindMechanicGrid(string UniqueID)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand("Sp_BindMechanic '" + UniqueID.Trim() + "'", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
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
        }
    }
    #endregion

    #region "Bind"::"Premises"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PremisesName[] BindPremises()
    {
        DataTable dt = new DataTable();
        List<PremisesName> details = new List<PremisesName>();

        string str = " Select PREMISES.N_CompCode,PREMISES.CompCode  from Production P inner join PREMISES on P.CompCode = PREMISES.CompCode ";
        str += " where PREMISES.N_CompCode <> '' and ISNULL(PREMISES.Work_Online ,'') = 'Y' ";
        str += " Group By PREMISES.N_CompCode,PREMISES.CompCode  Order By PREMISES.N_CompCode,PREMISES.CompCode ";

        str = "Select N_CompCode,CompCode from PREMISES where Work_Incentive = 'Y' ORder By 1  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            PremisesName Premises = new PremisesName();
            Premises.CompCode = dtrow["CompCode"].ToString();
            Premises.N_CompCode = dtrow["N_CompCode"].ToString();
            details.Add(Premises);
        }

        return details.ToArray();
    }
    #endregion

    #region "Bind"::"BindFloorIncharge"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CFloorIncharge[] BindFloorIncharge(string Compcode, string FromDate, string ToDate)
    {

        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //String str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','FLOOR INCHARGE'";
            using (SqlCommand cmd = new SqlCommand("Sp_IncentiveDetail '" + FromDate + "','" + ToDate + "','" + Compcode.Trim() + "','','FLOOR INCHARGE',0", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                // System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                List<CFloorIncharge> details = new List<CFloorIncharge>();
                foreach (DataRow dtrow in dt.Rows)
                {
                    CFloorIncharge Pobj = new CFloorIncharge();
                    Pobj.FEmpl_Name = dtrow["Empl_Name"].ToString();
                    Pobj.FCode = dtrow["Code"].ToString();
                    details.Add(Pobj);
                }
                return details.ToArray();
            }
        }

    }
    #endregion
    #region "Bind"::"BindSUPERVISOR"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CSUPERVISOR[] BindSUPERVISOR(string Compcode, string FromDate, string ToDate)
    {

        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //String str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','FLOOR INCHARGE'";
            using (SqlCommand cmd = new SqlCommand("Sp_IncentiveDetail '" + FromDate + "','" + ToDate + "','" + Compcode.Trim() + "','','SUPERVISOR',0", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                // System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                List<CSUPERVISOR> details = new List<CSUPERVISOR>();
                foreach (DataRow dtrow in dt.Rows)
                {
                    CSUPERVISOR Pobj = new CSUPERVISOR();
                    Pobj.SEmpl_Name = dtrow["Empl_Name"].ToString();
                    Pobj.SCode = dtrow["Code"].ToString();
                    details.Add(Pobj);
                }
                return details.ToArray();
            }
        }

    }

    #endregion
    #region "Bind"::"BindQC"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CQC[] BindQC(string Compcode, string FromDate, string ToDate)
    {

        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //String str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','FLOOR INCHARGE'";
            using (SqlCommand cmd = new SqlCommand("Sp_IncentiveDetail '" + FromDate + "','" + ToDate + "','" + Compcode.Trim() + "','','QC',0", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                // System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                List<CQC> details = new List<CQC>();
                foreach (DataRow dtrow in dt.Rows)
                {
                    CQC Pobj = new CQC();
                    Pobj.QCEmpl_Name = dtrow["Empl_Name"].ToString();
                    Pobj.QCCode = dtrow["Code"].ToString();
                    details.Add(Pobj);
                }
                return details.ToArray();
            }
        }

    }

    #endregion
    #region "Bind"::"BindQC"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CQA[] BindCQA(string Compcode, string FromDate, string ToDate)
    {

        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //String str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','FLOOR INCHARGE'";
            using (SqlCommand cmd = new SqlCommand("Sp_IncentiveDetail '" + FromDate + "','" + ToDate + "','" + Compcode.Trim() + "','','QA',0", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                List<CQA> details = new List<CQA>();
                foreach (DataRow dtrow in dt.Rows)
                {
                    CQA Pobj = new CQA();
                    Pobj.QAEmpl_Name = dtrow["Empl_Name"].ToString();
                    Pobj.QACode = dtrow["Code"].ToString();
                    details.Add(Pobj);
                }
                return details.ToArray();
            }
        }

    }

    #endregion

    #region "Bind"::"BindMC"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CMC[] BindCMC(string Compcode, string FromDate, string ToDate)
    {

        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            //String str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','FLOOR INCHARGE'";
            using (SqlCommand cmd = new SqlCommand("Sp_IncentiveDetail '" + FromDate + "','" + ToDate + "','" + Compcode.Trim() + "','','M/C MECHANIC',0", con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                List<CMC> details = new List<CMC>();
                foreach (DataRow dtrow in dt.Rows)
                {
                    CMC Pobj = new CMC();
                    Pobj.MCEmpl_Name = dtrow["Empl_Name"].ToString();
                    Pobj.MCCode = dtrow["Code"].ToString();
                    details.Add(Pobj);
                }
                return details.ToArray();
            }
        }

    }
    #endregion

    #region "Update"::"Confirm"
    [WebMethod]
    public static string Confirm(string UniqID)
    {
        string str = "Select Count(*) from Ol_IncentiveEmp_IE  where UniqueID = " + UniqID;
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        if (str != "0")
        {
            str = "Update Ol_StyleInsentive Set MailFlag  = 'N' where UniQueID =" + UniqID;
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            return "0";
        }
        else
        {
            return "1";
        }
    }
    #endregion
    #region "Save"::"Incentive Main"
    [WebMethod]
    public static string InsertGridValue(GridJdata[] GridJdata)
    {
        int ret = 0;
        string strMax = "";
        try
        {

            int i = 0;
            strMax = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select isnull(max(UniQueID),0)+1  from Ol_StyleInsentive").ToString();

            foreach (GridJdata row in GridJdata.ToList())
            {
                if (i == 0)//&& int.Parse(row.UniqID) != 0)
                {
                    //strMax = row.UniqID;
                    DataTable Dt = new DataTable();
                    string str = "Select UniQueID from Ol_StyleInsentive where Unit ='" + row.Unit + "' and ('" + row.ReportFDate + "' between ReportFromDate and ReportTODate Or '" + row.ReportFDate + "' between ReportFromDate and ReportTODate )";
                    Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    if (Dt.Rows.Count > 0)
                    {
                        str = "update  Ol_Incentive_Mechanic Set UniqeID = " + strMax + " where UniqeID= " + Dt.Rows[0][0].ToString() + " ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                    }

                    str = "Delete from Ol_StyleInsentive where Unit ='" + row.Unit + "' and ('" + row.ReportFDate + "' between ReportFromDate and ReportTODate Or '" + row.ReportFDate + "' between ReportFromDate and ReportTODate )";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                }

                i++;
                SqlParameter[] paramsToStore = new SqlParameter[37];

                paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[0].Value = row.KeyNo;

                paramsToStore[1] = new SqlParameter("@Unit", SqlDbType.VarChar);
                paramsToStore[1].Value = row.Unit;

                paramsToStore[2] = new SqlParameter("@Line_Id", SqlDbType.Int);
                paramsToStore[2].Value = row.lineId;

                paramsToStore[3] = new SqlParameter("@Line_No", SqlDbType.VarChar);
                paramsToStore[3].Value = row.lineNo;

                paramsToStore[4] = new SqlParameter("@StyleId", SqlDbType.Int);
                paramsToStore[4].Value = row.STYLEId;

                paramsToStore[5] = new SqlParameter("@StyleNo", SqlDbType.VarChar);
                paramsToStore[5].Value = row.STYLENO;

                paramsToStore[6] = new SqlParameter("@PlanQty", SqlDbType.Float);
                paramsToStore[6].Value = row.PlanQty;

                paramsToStore[7] = new SqlParameter("@QtyTobeMade", SqlDbType.Float);
                paramsToStore[7].Value = row.Qty_Made;

                paramsToStore[8] = new SqlParameter("@Eff_Per", SqlDbType.Float);
                paramsToStore[8].Value = row.Efficency;

                paramsToStore[9] = new SqlParameter("@Prod_Start_dt", SqlDbType.VarChar);
                paramsToStore[9].Value = row.Prod_Start_dt;

                paramsToStore[10] = new SqlParameter("@Prod_Comp_dt", SqlDbType.VarChar);
                paramsToStore[10].Value = row.Prod_End_dt;

                paramsToStore[11] = new SqlParameter("@Floor_InchargeName", SqlDbType.VarChar);
                paramsToStore[11].Value = row.FloorInChName;

                paramsToStore[12] = new SqlParameter("@Floor_InchargeCardNo", SqlDbType.VarChar);
                paramsToStore[12].Value = row.FlCardno;

                paramsToStore[13] = new SqlParameter("@Superviser_Name", SqlDbType.VarChar);
                paramsToStore[13].Value = row.SupName;

                paramsToStore[14] = new SqlParameter("@Superviser_CardNo", SqlDbType.VarChar);
                paramsToStore[14].Value = row.SupCardno;

                paramsToStore[15] = new SqlParameter("@QC_Name", SqlDbType.VarChar);
                paramsToStore[15].Value = (row.QcName == null ? "" : row.QcName);

                paramsToStore[16] = new SqlParameter("@QC_CardNo", SqlDbType.VarChar);
                paramsToStore[16].Value = row.QcCardno;

                paramsToStore[17] = new SqlParameter("@QA_Name", SqlDbType.VarChar);
                paramsToStore[17].Value = (row.QAName == null ? "" : row.QAName);

                paramsToStore[18] = new SqlParameter("@QA_CardNo", SqlDbType.VarChar);
                paramsToStore[18].Value = row.QACardno;

                paramsToStore[19] = new SqlParameter("@Amount", SqlDbType.Float);
                paramsToStore[19].Value = row.Amount;

                paramsToStore[20] = new SqlParameter("@MaxID", SqlDbType.Int);
                paramsToStore[20].Value = strMax;

                paramsToStore[21] = new SqlParameter("@ReportFromDate", SqlDbType.VarChar);
                paramsToStore[21].Value = row.ReportFDate;

                paramsToStore[22] = new SqlParameter("@ReportTODate", SqlDbType.VarChar);
                paramsToStore[22].Value = row.ReportTDate;

                paramsToStore[23] = new SqlParameter("@FR_STYLENO", SqlDbType.VarChar);
                paramsToStore[23].Value = row.FR_STYLENO;

                paramsToStore[24] = new SqlParameter("@PlanHour", SqlDbType.Float);
                paramsToStore[24].Value = (row.PlanHour == "" ? "0" : row.PlanHour);

                paramsToStore[25] = new SqlParameter("@ActualHour", SqlDbType.Float);
                paramsToStore[25].Value = (row.ActualHour == "" ? "0" : row.ActualHour);

                paramsToStore[26] = new SqlParameter("@Incentive", SqlDbType.VarChar);
                paramsToStore[26].Value = row.Incentive;

                paramsToStore[27] = new SqlParameter("@Status", SqlDbType.VarChar);
                paramsToStore[27].Value = row.Status;

                paramsToStore[28] = new SqlParameter("@CumPlanhr", SqlDbType.Int);
                paramsToStore[28].Value = row.CumPlanhr;

                paramsToStore[29] = new SqlParameter("@GroupStyle", SqlDbType.VarChar);
                paramsToStore[29].Value = row.selgroupStyle;

                paramsToStore[30] = new SqlParameter("@Floor_Incharge_Amt", SqlDbType.VarChar);
                paramsToStore[30].Value = row.Floor_Incharge_Amt;

                paramsToStore[31] = new SqlParameter("@Superviser_Amt", SqlDbType.VarChar);
                paramsToStore[31].Value = row.Superviser_Amt;

                paramsToStore[32] = new SqlParameter("@QC_Amt", SqlDbType.VarChar);
                paramsToStore[32].Value = row.QC_Amt;

                paramsToStore[33] = new SqlParameter("@QA_Amt", SqlDbType.VarChar);
                paramsToStore[33].Value = row.QA_Amt;

                paramsToStore[34] = new SqlParameter("@MC_Name", SqlDbType.VarChar);
                paramsToStore[34].Value = (row.MC_Name == null ? "" : row.MC_Name);

                paramsToStore[35] = new SqlParameter("@MC_CardNo", SqlDbType.VarChar);
                paramsToStore[35].Value = (row.MC_CardNo == null ? "" : row.MC_CardNo);

                paramsToStore[36] = new SqlParameter("@MC_Amt", SqlDbType.VarChar);
                paramsToStore[36].Value = (String.IsNullOrEmpty(row.MC_Amt.ToString()) ? 0 : row.MC_Amt);

                ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SP_OLInsertStyleInsentive", paramsToStore).ToString());
            }

            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "SP_OLUpdateGroupStyleInsentive " + strMax + "");
        }
        catch
        {
        }

        return strMax;
    }
    #endregion

    #region "Bind"::"FinalInsentiva"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static FinalInsentivename[] BindFinalInsentive(string Unit)
    {

        DataTable dt = new DataTable();
        List<FinalInsentivename> details = new List<FinalInsentivename>();

        string str = " BindFinalInsentive '" + Unit + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            FinalInsentivename InsentiveName = new FinalInsentivename();
            InsentiveName.FinalInsentiveDate = dtrow["FinalInsentiveDate"].ToString();
            InsentiveName.UniQueID = dtrow["UniQueID"].ToString();
            details.Add(InsentiveName);
        }

        return details.ToArray();
    }
    #endregion

    #region "Bind"::"Lastdate"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static FinalInsentivename[] Lastdate(string Unit)
    {

        DataTable dt = new DataTable();
        List<FinalInsentivename> details = new List<FinalInsentivename>();

        string str = "GetLastDate '" + Unit.Trim() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            FinalInsentivename LastDates = new FinalInsentivename();
            LastDates.LastDate = dtrow["ReportFromDate"].ToString().Replace(' ', '-');
            LastDates.Pre = dtrow["Pre"].ToString();
            details.Add(LastDates);
        }

        return details.ToArray();
    }
    #endregion

    #region "Check"::"Duplicate"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckDuplicateDataInFY(string Compcode, string FromDate, string ToDate)
    {

        string retVal = "0";
        string Str = "Sp_incentiveDateCheck '" + Compcode + "','" + FromDate + "','" + ToDate + "'";
        retVal = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str).ToString();

        return retVal;

    }
    #endregion

    #region "Bind"::"EmployeeDetail"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static EmployeeDetail[] BindEmpDetail(string Premises, string EmpCode, string Fdate, string TDate)
    {

        DataTable dt = new DataTable();
        List<EmployeeDetail> details = new List<EmployeeDetail>();

        string str = " Select EMPL_NAME,Final_Designation from pads..PADS_EmpPersonalDetail E inner Join pads..View_PADSLocation V on E.LOCATION = V.ID ";
        str += "where Final_Status = 'active' and V.COmpcode = '" + Premises + "' and  E.Code = '" + EmpCode + "'";
        str += "  and E.Code  not in (";
        str += "Select IE.Code  from LINKER.dbo.IE_CST_Inct IE where dt between '" + Fdate + "' and '" + TDate + "' and compCd='" + Premises + "')";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            EmployeeDetail EmpDet = new EmployeeDetail();
            EmpDet.EmpName = dtrow["EMPL_NAME"].ToString();
            EmpDet.Designation = dtrow["Final_Designation"].ToString();
            details.Add(EmpDet);
        }

        return details.ToArray();

    }
    #endregion
    #region "Save"::"SuperWiser"

    [WebMethod]
    public static string DeleteMerch(string MID, string UniqueID)
    {
        string ret = "0";
        string str = "";
        try
        {
            str = " Sp_Delete_Merchanic '" + MID + "','" + UniqueID + "' ";
            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        catch
        {
        }
        return ret;
    }


    [WebMethod]
    public static string SaveSuperWiser(string FDate, string TDate, string Compcode, string Desg, string EmpCode, string Empname)
    {
        string ret = "0";
        string str = "";
        try
        {
            str = "Ol_SPSaveSuperWiserDetail '" + FDate + "','" + TDate + "','" + Compcode + "','" + Desg + "','" + EmpCode + "','" + Empname + "'";
            ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        catch
        {
        }

        return ret;
    }
    #endregion

    #region "Bind"::"Employee"::"Incentive"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static EmpIncentive[] BindIncentiveEmployee(string UniQueID)
    {
        string str = "Select * from vw_IncentiveEmp where UniQueID =  " + UniQueID + " Order By OT,Degination  ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //DataView dv = dt.DefaultView;
        //dv.Sort = "Degination Asc";
        //dt = dv.ToTable();


        List<EmpIncentive> details = new List<EmpIncentive>();
        foreach (DataRow dtrow in dt.Rows)
        {
            EmpIncentive Pobj = new EmpIncentive();
            Pobj.UniQueID = dtrow["UniQueID"].ToString();
            Pobj.Degination = dtrow["Degination"].ToString();
            Pobj.Code = dtrow["Code"].ToString();
            Pobj.EMPName = dtrow["EMPName"].ToString();
            Pobj.Amt = dtrow["Amt"].ToString();
            Pobj.ActAmt = dtrow["ActAmt"].ToString();
            Pobj.Unit = dtrow["Unit"].ToString();
            Pobj.OT = dtrow["OT"].ToString();
            Pobj.Status = dtrow["Status"].ToString();
            Pobj.CompanyName = dtrow["CompanyName"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();



    }
    #endregion
    #region "Save"::"Incentive" and "Transfer Incentive"
    [WebMethod]
    public static int InsertDataIncentive(EmpIncentive[] EmpIncentive)
    {
        int ret = 0;
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                string UniqueID = EmpIncentive[0].UniQueID;

                if (UniqueID != "0")
                {
                    string Strdelete = "delete from Ol_IncentiveEmp_IE where UniqueID=" + UniqueID + "";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, Strdelete).ToString();


                    foreach (EmpIncentive row in EmpIncentive.ToList())
                    {

                        SqlParameter[] param = new SqlParameter[10];
                        param[0] = new SqlParameter("@UniqueID", SqlDbType.Int);
                        param[0].Value = row.UniQueID;
                        param[1] = new SqlParameter("@Degination", SqlDbType.VarChar);
                        param[1].Value = row.Degination;
                        param[2] = new SqlParameter("@EmpCode", SqlDbType.VarChar);
                        param[2].Value = row.Code;
                        param[3] = new SqlParameter("@EmpName", SqlDbType.VarChar);
                        param[3].Value = row.EMPName;
                        param[4] = new SqlParameter("@Amt", SqlDbType.Float);
                        param[4].Value = row.Amt;

                        param[5] = new SqlParameter("@ActAmt", SqlDbType.Float);
                        param[5].Value = row.ActAmt;

                        param[6] = new SqlParameter("@Unit", SqlDbType.VarChar);
                        param[6].Value = row.Unit;

                        param[7] = new SqlParameter("@OT", SqlDbType.VarChar);
                        param[7].Value = row.OT;

                        param[8] = new SqlParameter("@Status", SqlDbType.VarChar);
                        param[8].Value = row.Status;

                        param[9] = new SqlParameter("@CompanyName", SqlDbType.Float);
                        param[9].Value = row.CompanyName;

                        ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Sp_Ol_IncentiveEmp_IE", param);

                    }

                }
                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                ret = 0;
            }
            finally
            {
                conn.Close();
            }
        }
        return ret;

    }

    [WebMethod]
    public static string TransferIncentive(string UniQID)
    {
        string ret = "Data Not Saved";

        if (UniQID != "" || UniQID != "0")
        {

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@UniqID", SqlDbType.Int);
            param[0].Value = UniQID;
            //Sp_TransferIncentive
            //ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_TransferIncentive", param);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_TransferIncentive", param).Tables[0];
            if (dt.Rows.Count > 0)
                ret = dt.Rows[0][0].ToString();
        }
        return ret;
    }

    [WebMethod]
    public static int SaveMechanic(string UniQID, string Line_no, string Mech_Code, string Mech_Name)
    {
        int ret = 0;
        if (UniQID != "" || UniQID != "0")
        {
            String str = "Sp_SaveMechanic  " + UniQID + ",'" + Line_no + "','" + Mech_Code + "','" + Mech_Name + "'";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        return ret;
    }
    #endregion

    #region  "All"::"Class"
    public class PremisesName
    {
        public string CompCode { get; set; }
        public string N_CompCode { get; set; }
    }
    public class CFloorIncharge
    {
        public string FEmpl_Name { get; set; }
        public string FCode { get; set; }
    }
    public class CSUPERVISOR
    {
        public string SEmpl_Name { get; set; }
        public string SCode { get; set; }
    }
    public class CMC
    {
        public string MCEmpl_Name { get; set; }
        public string MCCode { get; set; }
    }
    public class CQC
    {
        public string QCEmpl_Name { get; set; }
        public string QCCode { get; set; }
    }
    public class CQA
    {
        public string QAEmpl_Name { get; set; }
        public string QACode { get; set; }
    }
    public class FinalInsentivename
    {
        public string FinalInsentiveDate { get; set; }
        public string UniQueID { get; set; }
        public string LastDate { get; set; }
        public string Pre { get; set; }
    }
    public class EmployeeDetail
    {
        public string EmpName { get; set; }
        public string Designation { get; set; }

    }
    public class EmpIncentive
    {
        public string UniQueID { get; set; }
        public string Degination { get; set; }
        public string Code { get; set; }
        public string EMPName { get; set; }
        public string Amt { get; set; }
        public string ActAmt { get; set; }
        public string Unit { get; set; }
        public string OT { get; set; }
        public string Status { get; set; }
        public string CompanyName { get; set; }
    }

    public class GridJdata
    {
        public string KeyNo { get; set; }
        public string Unit { get; set; }
        public string lineNo { get; set; }
        public string lineId { get; set; }
        public string STYLENO { get; set; }
        public string FR_STYLENO { get; set; }
        public string STYLEId { get; set; }
        public string PlanQty { get; set; }
        public string Qty_Made { get; set; }
        public string Efficency { get; set; }
        public string Prod_Start_dt { get; set; }
        public string Prod_End_dt { get; set; }
        public string FlCardno { get; set; }
        public string FloorInChName { get; set; }
        public string SupCardno { get; set; }
        public string SupName { get; set; }
        public string QcCardno { get; set; }
        public string QcName { get; set; }
        public string QACardno { get; set; }
        public string QAName { get; set; }
        public string Amount { get; set; }
        public string ReportFDate { get; set; }
        public string ReportTDate { get; set; }

        public string PlanHour { get; set; }
        public string ActualHour { get; set; }
        public string Incentive { get; set; }
        public string Status { get; set; }
        public int CumPlanhr { get; set; }
        public string UniqID { get; set; }
        public string selgroupStyle { get; set; }
        public int Floor_Incharge_Amt { get; set; }
        public int Superviser_Amt { get; set; }
        public int QC_Amt { get; set; }
        public int QA_Amt { get; set; }
        public int MC_Amt { get; set; }
        public string MC_CardNo { get; set; }
        public string MC_Name { get; set; }
    }
    #endregion


}