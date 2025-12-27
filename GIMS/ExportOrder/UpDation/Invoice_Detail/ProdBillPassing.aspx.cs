using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_Invoice_Detail_ProdBillPassing : System.Web.UI.Page
{

    #region Page_Load
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string Mode = "0";
        string DeletePer = "0";

        if (Request.QueryString["Mode"] != null)
            Mode = Request.QueryString["Mode"].ToString();

        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();

        DataTable dt = new DataTable();
        dt = WService.GetPermissions("PRODBILL", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'DELETE' ";
        if (Dv.Count != 0)
        {
            DeletePer = "1";

        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + Company + "','" + Factory + "','" + Username + "','" + Compname + "','" + Mode + "','" + DeletePer + "');", true);

        if (!IsPostBack)
        {
        }
    }
    #endregion

    #region Generate Challan No
    [WebMethod]
    public static string GenerateChallanNo(string CompCode, string Prodledgdate)
    {
        string str = String.Empty;
        string NewProdNo = String.Empty;

        str = "Select  dbo.OL_GenrateProdLedgNo('" + CompCode + "','" + Prodledgdate + "')";
        NewProdNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewProdNo;
    }
    #endregion

    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCommonDropDown(string Compcode, string Buyer, string Style, string KeyNumber, string Jobber, string BindType)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "OL_SPBindProdCommon '" + Compcode + "','" + Buyer + "','" + Style + "','" + KeyNumber + "','" + Jobber + "','" + BindType + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Common = new CCommon();
                    Common.DataId = dtrow["DataId"].ToString();
                    Common.DataValue = dtrow["Datavalue"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindSummaryGrid(string CompCode, string Buyer, string Style, string KeyNumber, string Jobber, string PoProcessType, string BindType, string SelKeyNo, string SelProcessCode, string Mode, string ProdChallanNo)
    {
        DataTable dt = null;
        string str = "";

        if (Mode == "0")
            str = "Ol_SPBindProdBillGrid '" + KeyNumber + "','" + Jobber + "','" + PoProcessType + "','" + SelKeyNo + "','" + SelProcessCode + "'," + BindType + ",'" + Style + "'";
        else if (Mode == "1")
        {
            str = "OL_BindEditProdBill '" + CompCode + "','" + ProdChallanNo + "','" + KeyNumber + "','" + PoProcessType + "','" + Jobber + "','" + SelKeyNo + "'," + BindType + "";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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

    #region Save GridData
    [WebMethod]
    public static string SaveProdReceiving(GridJdata[] GridJdata, GrdSummary[] GrdSummary, GridInv[] GridInv1, GridInv[] GridInv2
        , GridInv[] GridInvSum3, string ProdLedgerNo, string ProdLedgerDate, string CompCode, string BillNo, string BillDate
        , string EXBillQty, string EXOther, string EXTotDisc, string EXTotValue, string EXRemarks
       , string Company, string Factory, string Username, string Compname, string MainProcessCode, string MainProcessName, string BillAmt
       , string HSN_CODE, string SAC_CODE, string GST_Per, string SGST_VAlue, string CGST_VAlue, string IGST_VAlue, string SGST_Per, string CGST_Per
       , string IGST_Per, string Others_NT, string Round_Off
        )
    {
        string ret = "0";

        if (ProdLedgerNo != "")
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            conn.Open();
            using (SqlTransaction trans = conn.BeginTransaction())
            {
                try
                {

                    #region Main Receiving Grid Production_Bill

                    foreach (GridJdata row in GridJdata.ToList())
                    {
                        SqlParameter[] paramsToStore = new SqlParameter[40];

                        paramsToStore[0] = new SqlParameter("@ProdLedgerNo", SqlDbType.VarChar);
                        paramsToStore[0].Value = ProdLedgerNo;

                        paramsToStore[1] = new SqlParameter("@ProdLedgerDate", SqlDbType.VarChar);
                        paramsToStore[1].Value = ProdLedgerDate;

                        paramsToStore[2] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        paramsToStore[2].Value = CompCode;

                        paramsToStore[3] = new SqlParameter("@BillNo", SqlDbType.VarChar);
                        paramsToStore[3].Value = BillNo;

                        paramsToStore[4] = new SqlParameter("@BillDate", SqlDbType.VarChar);
                        paramsToStore[4].Value = BillDate;

                        paramsToStore[5] = new SqlParameter("@EXBillQty", SqlDbType.VarChar);
                        paramsToStore[5].Value = EXBillQty;

                        paramsToStore[6] = new SqlParameter("@Rate", SqlDbType.VarChar);
                        paramsToStore[6].Value = row.Rate;

                        paramsToStore[7] = new SqlParameter("@EXOther", SqlDbType.VarChar);
                        paramsToStore[7].Value = EXOther;

                        paramsToStore[8] = new SqlParameter("@EXRecQty", SqlDbType.VarChar);
                        paramsToStore[8].Value = 0;

                        paramsToStore[9] = new SqlParameter("@EXTotDisc", SqlDbType.VarChar);
                        paramsToStore[9].Value = EXTotDisc;

                        paramsToStore[10] = new SqlParameter("@EXTotValue", SqlDbType.VarChar);
                        paramsToStore[10].Value = EXTotValue;

                        paramsToStore[11] = new SqlParameter("@EXRemarks", SqlDbType.VarChar);
                        paramsToStore[11].Value = EXRemarks;

                        paramsToStore[12] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                        paramsToStore[12].Value = row.ChallanNo;

                        paramsToStore[13] = new SqlParameter("@ChallanDate", SqlDbType.VarChar);
                        paramsToStore[13].Value = row.ChallanDate;

                        paramsToStore[14] = new SqlParameter("@PartChallan", SqlDbType.VarChar);
                        paramsToStore[14].Value = row.PartChallan;

                        paramsToStore[15] = new SqlParameter("@ProdBillQty", SqlDbType.VarChar);
                        paramsToStore[15].Value = row.ProdBillQty;

                        paramsToStore[16] = new SqlParameter("@RecQty", SqlDbType.VarChar);
                        paramsToStore[16].Value = row.RecQty;

                        paramsToStore[17] = new SqlParameter("@TagBill", SqlDbType.VarChar);
                        paramsToStore[17].Value = row.TagBill;

                        paramsToStore[18] = new SqlParameter("@poProcessType", SqlDbType.VarChar);
                        paramsToStore[18].Value = row.poProcessType;

                        paramsToStore[19] = new SqlParameter("@Party", SqlDbType.VarChar);
                        paramsToStore[19].Value = row.Party;

                        paramsToStore[20] = new SqlParameter("@Company", SqlDbType.VarChar);
                        paramsToStore[20].Value = Company;

                        paramsToStore[21] = new SqlParameter("@Factory", SqlDbType.VarChar);
                        paramsToStore[21].Value = Factory;

                        paramsToStore[22] = new SqlParameter("@Username", SqlDbType.VarChar);
                        paramsToStore[22].Value = Username;


                        paramsToStore[23] = new SqlParameter("@Compname", SqlDbType.VarChar);
                        paramsToStore[23].Value = Compname;

                        paramsToStore[24] = new SqlParameter("@Style", SqlDbType.VarChar);
                        paramsToStore[24].Value = row.Style;

                        paramsToStore[25] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                        paramsToStore[25].Value = row.Buyer;

                        paramsToStore[26] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                        paramsToStore[26].Value = row.Key_Number;

                        paramsToStore[27] = new SqlParameter("@MainProcessCode", SqlDbType.VarChar);
                        paramsToStore[27].Value = MainProcessCode;

                        paramsToStore[28] = new SqlParameter("@MainProcessName", SqlDbType.VarChar);
                        paramsToStore[28].Value = MainProcessName;

                        paramsToStore[29] = new SqlParameter("@HSN_CODE", SqlDbType.VarChar);
                        paramsToStore[29].Value = HSN_CODE;

                        paramsToStore[30] = new SqlParameter("@SAC_CODE", SqlDbType.VarChar);
                        paramsToStore[30].Value = SAC_CODE;
                        /////

                        paramsToStore[31] = new SqlParameter("@GST_Per", SqlDbType.VarChar);
                        paramsToStore[31].Value = GST_Per;

                        paramsToStore[32] = new SqlParameter("@SGST_VAlue", SqlDbType.VarChar);
                        paramsToStore[32].Value = SGST_VAlue;

                        paramsToStore[33] = new SqlParameter("@CGST_VAlue", SqlDbType.VarChar);
                        paramsToStore[33].Value = CGST_VAlue;

                        paramsToStore[34] = new SqlParameter("@IGST_VAlue", SqlDbType.VarChar);
                        paramsToStore[34].Value = IGST_VAlue;

                        paramsToStore[35] = new SqlParameter("@SGST_Per", SqlDbType.VarChar);
                        paramsToStore[35].Value = SGST_Per;

                        paramsToStore[36] = new SqlParameter("@CGST_Per", SqlDbType.VarChar);
                        paramsToStore[36].Value = CGST_Per;

                        paramsToStore[37] = new SqlParameter("@IGST_Per", SqlDbType.VarChar);
                        paramsToStore[37].Value = IGST_Per;

                        paramsToStore[38] = new SqlParameter("@Others_NT", SqlDbType.VarChar);
                        paramsToStore[38].Value = Others_NT;

                        paramsToStore[39] = new SqlParameter("@Round_Off", SqlDbType.VarChar);
                        paramsToStore[39].Value = Round_Off;

                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "OL_SaveProdBill", paramsToStore).ToString();
                    }
                    #endregion
                    #region Second Grid Summary  1entry ProdBill
                    if (GridInvSum3.Length == 0)
                    {
                        foreach (GrdSummary row in GrdSummary.ToList())
                        {
                            SqlParameter[] paramsToStore = new SqlParameter[18];

                            paramsToStore[0] = new SqlParameter("@Style", SqlDbType.VarChar);
                            paramsToStore[0].Value = row.Style;

                            paramsToStore[1] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                            paramsToStore[1].Value = row.KeyNo;

                            paramsToStore[2] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
                            paramsToStore[2].Value = row.Code;

                            paramsToStore[3] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                            paramsToStore[3].Value = row.Buyer;

                            paramsToStore[4] = new SqlParameter("@party", SqlDbType.VarChar);
                            paramsToStore[4].Value = row.party;

                            paramsToStore[5] = new SqlParameter("@ProdLedgerNo", SqlDbType.VarChar);
                            paramsToStore[5].Value = ProdLedgerNo;

                            paramsToStore[6] = new SqlParameter("@ProdLedgerDate", SqlDbType.VarChar);
                            paramsToStore[6].Value = ProdLedgerDate;

                            paramsToStore[7] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            paramsToStore[7].Value = CompCode;

                            paramsToStore[8] = new SqlParameter("@ProcessName", SqlDbType.VarChar);
                            paramsToStore[8].Value = row.Job;
                            
                            paramsToStore[9] = new SqlParameter("@BillNo", SqlDbType.VarChar);
                            paramsToStore[9].Value = BillNo;

                            paramsToStore[10] = new SqlParameter("@BillDate", SqlDbType.VarChar);
                            paramsToStore[10].Value = BillDate;

                            paramsToStore[11] = new SqlParameter("@EXBillQty", SqlDbType.VarChar);
                            paramsToStore[11].Value = EXBillQty;

                            paramsToStore[12] = new SqlParameter("@EXOther", SqlDbType.VarChar);
                            paramsToStore[12].Value = EXOther;

                            paramsToStore[13] = new SqlParameter("@EXRecQty", SqlDbType.VarChar);
                            paramsToStore[13].Value = 0;

                            paramsToStore[14] = new SqlParameter("@EXTotDisc", SqlDbType.VarChar);
                            paramsToStore[14].Value = EXTotDisc;

                            paramsToStore[15] = new SqlParameter("@EXTotValue", SqlDbType.VarChar);
                            paramsToStore[15].Value = EXTotValue;

                            paramsToStore[16] = new SqlParameter("@EXRemarks", SqlDbType.VarChar);
                            paramsToStore[16].Value = EXRemarks;

                            paramsToStore[17] = new SqlParameter("@BillAmt", SqlDbType.VarChar);
                            paramsToStore[17].Value = BillAmt;

                            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "OL_SaveProdSummaryBill", paramsToStore).ToString();
                        }
                    }
                    #endregion
                    #region Second Tab Issue Data Save
                    foreach (GridInv row in GridInv1.ToList())
                    {
                        var NewledgerNo = (row.Tag == "True" ? ProdLedgerNo : "");

                        string Str = "Update issueA set Prod_No='" + NewledgerNo + "' where ChallanNo='" + row.ChallanNo + "' ";
                        Str += " and ACCESSORY=" + row.AccId + " and [Type]='" + row.TypeId + "' and Size='" + row.SizeId + "' and Colour='" + row.ColourId + "'";
                        Str += " and  CompCode='" + CompCode + "'  ";

                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, Str).ToString();

                    }
                    #endregion
                    #region GRN Data Save
                    foreach (GridInv row in GridInv2.ToList())
                    {
                        var NewledgerNo = (row.Tag == "True" ? ProdLedgerNo : "");

                        string Str = "Update Grn_acc set Prod_No='" + NewledgerNo + "' where Grn_no='" + row.Grn_no + "' ";
                        Str += " and ACCESSORY=" + row.AccId + " and [Type]='" + row.TypeId + "' and Size='" + row.SizeId + "' and Colour='" + row.ColourId + "'";
                        Str += " and  CompCode='" + CompCode + "'  ";

                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, Str).ToString();

                    }
                    #endregion
                    #region Third Tab Grid Inventory Summary
                    foreach (GridInv row in GridInvSum3.ToList())
                    {
                        SqlParameter[] paramsToStore = new SqlParameter[37];

                        paramsToStore[0] = new SqlParameter("@Style", SqlDbType.VarChar);
                        paramsToStore[0].Value = row.Style;

                        paramsToStore[1] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                        paramsToStore[1].Value = row.Key_number;

                        paramsToStore[2] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
                        paramsToStore[2].Value = row.MainProcessCode;

                        paramsToStore[3] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                        paramsToStore[3].Value = row.Buyer;

                        paramsToStore[4] = new SqlParameter("@party", SqlDbType.VarChar);
                        paramsToStore[4].Value = row.Party;

                        paramsToStore[5] = new SqlParameter("@ProdLedgerNo", SqlDbType.VarChar);
                        paramsToStore[5].Value = ProdLedgerNo;

                        paramsToStore[6] = new SqlParameter("@ProdLedgerDate", SqlDbType.VarChar);
                        paramsToStore[6].Value = ProdLedgerDate;

                        paramsToStore[7] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        paramsToStore[7].Value = CompCode;

                        paramsToStore[8] = new SqlParameter("@ProcessName", SqlDbType.VarChar);
                        paramsToStore[8].Value = row.MainProcessName;

                        paramsToStore[9] = new SqlParameter("@BillNo", SqlDbType.VarChar);
                        paramsToStore[9].Value = BillNo;

                        paramsToStore[10] = new SqlParameter("@BillDate", SqlDbType.VarChar);
                        paramsToStore[10].Value = BillDate;

                        paramsToStore[11] = new SqlParameter("@EXOther", SqlDbType.VarChar);
                        paramsToStore[11].Value = EXOther;

                        paramsToStore[12] = new SqlParameter("@EXTotDisc", SqlDbType.VarChar);
                        paramsToStore[12].Value = EXTotDisc;

                        paramsToStore[13] = new SqlParameter("@EXTotValue", SqlDbType.VarChar);
                        paramsToStore[13].Value = EXTotValue;

                        paramsToStore[14] = new SqlParameter("@EXRemarks", SqlDbType.VarChar);
                        paramsToStore[14].Value = EXRemarks;

                        paramsToStore[15] = new SqlParameter("@BillAmt", SqlDbType.VarChar);
                        paramsToStore[15].Value = BillAmt;

                        paramsToStore[16] = new SqlParameter("@Aid", SqlDbType.VarChar);
                        paramsToStore[16].Value = row.AccId;

                        paramsToStore[17] = new SqlParameter("@Tid", SqlDbType.VarChar);
                        paramsToStore[17].Value = row.TypeId;

                        paramsToStore[18] = new SqlParameter("@Sid", SqlDbType.VarChar);
                        paramsToStore[18].Value = row.SizeId;

                        paramsToStore[19] = new SqlParameter("@Cid", SqlDbType.VarChar);
                        paramsToStore[19].Value = row.ColourId;

                        paramsToStore[20] = new SqlParameter("@Con", SqlDbType.VarChar);
                        paramsToStore[20].Value = row.consumption;

                        paramsToStore[21] = new SqlParameter("@UOM", SqlDbType.VarChar);
                        paramsToStore[21].Value = row.UOMId;

                        paramsToStore[22] = new SqlParameter("@IssQty", SqlDbType.VarChar);
                        paramsToStore[22].Value = row.IssuedQty;

                        paramsToStore[23] = new SqlParameter("@RetQty", SqlDbType.VarChar);
                        paramsToStore[23].Value = row.RetQty;

                        paramsToStore[24] = new SqlParameter("@BalQty", SqlDbType.VarChar);
                        paramsToStore[24].Value = row.Balance;

                        paramsToStore[25] = new SqlParameter("@Rate", SqlDbType.VarChar);
                        paramsToStore[25].Value = row.Rate;

                        paramsToStore[26] = new SqlParameter("@Amount", SqlDbType.VarChar);
                        paramsToStore[26].Value = row.Amount;

                        paramsToStore[27] = new SqlParameter("@DrQty", SqlDbType.VarChar);
                        paramsToStore[27].Value = 0;

                        paramsToStore[28] = new SqlParameter("@DrRate", SqlDbType.VarChar);
                        paramsToStore[28].Value = row.DrRate;

                        paramsToStore[29] = new SqlParameter("@DrAmt", SqlDbType.VarChar);
                        paramsToStore[29].Value = row.DrAmountRate;

                        paramsToStore[30] = new SqlParameter("@DrNo", SqlDbType.VarChar);
                        paramsToStore[30].Value = row.DrNo;

                        paramsToStore[31] = new SqlParameter("@DrDt", SqlDbType.VarChar);
                        paramsToStore[31].Value = row.DrDt;

                        paramsToStore[32] = new SqlParameter("@DrTAmt", SqlDbType.VarChar);
                        paramsToStore[32].Value = row.DrTAmt;

                        paramsToStore[33] = new SqlParameter("@ReqQty", SqlDbType.VarChar);
                        paramsToStore[33].Value = row.ReqQty;

                        paramsToStore[34] = new SqlParameter("@Wastage", SqlDbType.VarChar);
                        paramsToStore[34].Value = row.Wastage;

                        paramsToStore[35] = new SqlParameter("@EXBillQty", SqlDbType.VarChar);
                        paramsToStore[35].Value = EXBillQty;

                        paramsToStore[36] = new SqlParameter("@PUOMID", SqlDbType.VarChar);
                        paramsToStore[36].Value = row.PUOMID;

                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "OL_SaveprodInventorySumm", paramsToStore).ToString();
                    }

                    #endregion

                    trans.Commit();
                    conn.Close();

                }
                catch
                {
                    trans.Rollback();
                    conn.Close();
                }
            }

        }


        return ret.ToString();
    }
    public class GridJdata
    {

        public string ChallanNo { get; set; }
        public string ChallanDate { get; set; }
        public string PartChallan { get; set; }
        public string ProdBillQty { get; set; }
        public string RecQty { get; set; }
        public string TagBill { get; set; }
        public string poProcessType { get; set; }
        public string Party { get; set; }
        public string Style { get; set; }
        public string Buyer { get; set; }
        public string Key_Number { get; set; }
        public string Rate { get; set; }


    }
    public class GridInv
    {
        public string ChallanNo { get; set; }
        public string Grn_no { get; set; }
        public string AccId { get; set; }
        public string TypeId { get; set; }
        public string SizeId { get; set; }
        public string ColourId { get; set; }
        public string Tag { get; set; }


        public string UOMId { get; set; }
        public string PUOMID { get; set; }
        public string consumption { get; set; }
        public string ReqQty { get; set; }
        public string IssuedQty { get; set; }
        public string RetQty { get; set; }
        public string Wastage { get; set; }
        public string Balance { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string DrBal { get; set; }
        public string DrRate { get; set; }
        public string DrAmountRate { get; set; }

        public string Party { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string Key_number { get; set; }
        public string DrNo { get; set; }
        public string DrDt { get; set; }
        public string DrTAmt { get; set; }

        public string MainProcessCode { get; set; }
        public string MainProcessName { get; set; }


    }
    public class GrdSummary
    {

        public string Style { get; set; }
        public string KeyNo { get; set; }
        public string Code { get; set; }
        public string Buyer { get; set; }
        public string party { get; set; }
        public string Job { get; set; }

    }
    #endregion

    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CProcess[] BindProcessName(string ProcessCode)
    {
        DataTable dt = new DataTable();
        List<CProcess> details = new List<CProcess>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";


            str = "Select J.JOB Process1,J1.JOB Process2,J2.JOB Process3,J3.JOB Process4,J4.JOB Process5,J5.JOB Process6 from ol_ProcessTab O ";
            str += " left Join JOBCODE J on O.BillProcess1 = J.CODE";
            str += " left Join JOBCODE J1 on O.BillProcess2 = J1.CODE";
            str += " left Join JOBCODE J2 on O.BillProcess3 = J2.CODE";
            str += " left Join JOBCODE J3 on O.BillProcess4 = J3.CODE";
            str += " left Join JOBCODE J4 on O.BillProcess5 = J4.CODE";
            str += " left Join JOBCODE J5 on O.BillProcess6 = J5.CODE";
            str += " Where ProcessCode in(select item from dbo.split('" + ProcessCode + "',','))";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CProcess Common = new CProcess();
                    Common.Process1 = dtrow["Process1"].ToString();
                    Common.Process2 = dtrow["Process2"].ToString();
                    Common.Process3 = dtrow["Process3"].ToString();
                    Common.Process4 = dtrow["Process4"].ToString();
                    Common.Process5 = dtrow["Process5"].ToString();
                    Common.Process6 = dtrow["Process6"].ToString();


                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }
    public class CProcess
    {
        public string Process1 { get; set; }
        public string Process2 { get; set; }
        public string Process3 { get; set; }
        public string Process4 { get; set; }
        public string Process5 { get; set; }
        public string Process6 { get; set; }
    }
    #endregion

    #region Edit
    #region Bind Challan No

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindEditChallan(string Compcode, string ChallanNo)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "OL_BindEditProdBill '" + Compcode + "','" + ChallanNo.Trim() + "','','','','',0";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Common = new CCommon();
                    Common.DataId = dtrow["Prod_no"].ToString();
                    Common.DataValue = dtrow["Prod_no"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindEditGrid(string Compcode, string ChallanNo, string Buyer, string style, string KeyNo, string PoProcessCode)
    {
        DataTable dt = null;
        string str = "";
        str = "OL_BindEditProdBill '" + Compcode + "','" + ChallanNo.Trim() + "','','" + PoProcessCode + "','','',1,'" + Buyer + "','" + style + "','" + KeyNo + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    #region Bind Editable field at Modify Time
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CEditableFields[] BindEditableFields(string Compcode, string ChallanNo)
    {
        DataTable dt = new DataTable();
        List<CEditableFields> details = new List<CEditableFields>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "OL_BindEditProdBill '" + Compcode + "','" + ChallanNo.Trim() + "','','','','',9";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CEditableFields Common = new CEditableFields();
                    Common.Buyer = dtrow["Buyer"].ToString();
                    Common.BuyerName = dtrow["BuyerName"].ToString();
                    Common.StyleIds = dtrow["StyleIds"].ToString();
                    Common.Styles = dtrow["Styles"].ToString();
                    Common.Keys = dtrow["Keys"].ToString();
                    Common.Jobber = dtrow["Jobber"].ToString();
                    Common.JobberName = dtrow["JobberName"].ToString();
                    Common.PoprocessCode = dtrow["PoprocessCodes"].ToString();
                    Common.Process = dtrow["Process"].ToString();
                    Common.BillNO = dtrow["BillNO"].ToString();
                    Common.BillDate = dtrow["BillDate"].ToString();
                    Common.LedgerNo = dtrow["LedgerNo"].ToString();
                    Common.LedgerDate = dtrow["LedgerDate"].ToString();
                    Common.BillQty = dtrow["BillQty"].ToString();
                    Common.OtherCharges = dtrow["OtherCharges"].ToString();
                    Common.TotDisc = dtrow["TotDisc"].ToString();
                    Common.TotValue = dtrow["TotValue"].ToString();
                    Common.Remarks = dtrow["Remarks"].ToString();
                    Common.TC_Flag = dtrow["TC_Flag"].ToString();
                    Common.HSN_CODE = dtrow["HSN_CODE"].ToString();
                    Common.SAC_CODE = dtrow["SAC_CODE"].ToString();

                    Common.GST_Per = dtrow["GST_Per"].ToString();
                    Common.SGST_VAlue = dtrow["SGST_VAlue"].ToString();
                    Common.CGST_VAlue = dtrow["CGST_VAlue"].ToString();
                    Common.IGST_VAlue = dtrow["IGST_VAlue"].ToString();
                    Common.SGST_Per = dtrow["SGST_Per"].ToString();
                    Common.CGST_Per = dtrow["CGST_Per"].ToString();
                    Common.IGST_Per = dtrow["IGST_Per"].ToString();
                    Common.Others_NT = dtrow["Others_NT"].ToString();
                    Common.Round_Off = dtrow["Round_Off"].ToString();


                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }

    public class CEditableFields
    {
        public string Buyer { get; set; }
        public string BuyerName { get; set; }
        public string StyleIds { get; set; }
        public string Styles { get; set; }
        public string Keys { get; set; }
        public string JobberName { get; set; }
        public string Jobber { get; set; }
        public string PoprocessCode { get; set; }
        public string Process { get; set; }
        public string BillNO { get; set; }
        public string BillDate { get; set; }
        public string LedgerNo { get; set; }
        public string LedgerDate { get; set; }
        public string BillQty { get; set; }
        public string Rate { get; set; }
        public string OtherCharges { get; set; }
        public string TotRecQty { get; set; }
        public string TotDisc { get; set; }
        public string TotValue { get; set; }
        public string Remarks { get; set; }
        public string TC_Flag { get; set; }
        public string HSN_CODE { get; set; }
        public string SAC_CODE { get; set; }


        public string GST_Per { get; set; }
        public string SGST_VAlue { get; set; }
        public string CGST_VAlue { get; set; }
        public string IGST_VAlue { get; set; }
        public string SGST_Per { get; set; }
        public string CGST_Per { get; set; }
        public string IGST_Per { get; set; }
        public string Others_NT { get; set; }
        public string Round_Off { get; set; }




    }
    #endregion
    #endregion

    #region Delete Challan  Details
    [WebMethod]
    public static string DeleteChallan(string CompCode, string ProdChallanNo, string Mode)
    {
        string str = String.Empty;
        string Ret = "0";

        str = "OL_SPDeleteProdBill '" + CompCode + "','" + ProdChallanNo.Trim() + "','" + Mode + "'";
        Ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return Ret;
    }
    #endregion

    #region Inventory Detail
    #region Bind inventory issued Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindInvGrid(string CompCode, string Buyer, string Style, string KeyNumber, string Jobber, string PoProcessType, string BindType, string SelKeyNo, string SelProcessCode, string Mode, string ProdChallanNo)
    {
        DataTable dt = null;
        string str = "";
        str = "Ol_SPBindInventory  '" + CompCode + "','" + KeyNumber + "','" + Jobber + "','" + PoProcessType + "'," + BindType + ",'" + ProdChallanNo + "','" + Mode + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    #endregion

    #region Bind Edit Like Buyer Style Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindAllCommanEditCtrl(string Compcode, string Buyer, string Style, string KeyNumber, string Process, string BindType)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (BindType == "1")
            {
                str = " Select PB.Buyer dataId,P.Alias datavalue from ProdBill  PB Left Join PTY_MT P  on PB.Buyer=P.id ";
                str += "  where CompCode='" + Compcode + "' and P.Alias like '" + Buyer + "%'   group By PB.Buyer,P.Alias";
            }

            if (BindType == "2")
            {
                str = " Select PB.style dataId,S.STYLENO datavalue from ProdBill  PB Left Join Style S  on PB.style=S.id ";
                str += "  where CompCode='" + Compcode + "' and S.STYLENO like '" + Style + "%'   group By PB.style,S.STYLENO";
            }

            if (BindType == "3")
            {
                str = " Select Key_Number dataId,Key_Number datavalue from ProdBill PB Left Join Style S  on PB.style=S.id ";
                str += "  where CompCode='" + Compcode + "' and S.STYLENO like '" + Style + "%'    and Key_Number like '" + KeyNumber + "%'   group By Key_Number";
            }

            if (BindType == "4")
            {
                str = " Select PoProcessCode dataId,PoProcessType datavalue from ProdBill ";
                str += "  where CompCode='" + Compcode + "' and Key_Number like '" + KeyNumber + "%'  and PoProcessType like '" + Process + "%'   group By PoProcessType,PoProcessCode";
            }

            if (BindType == "5")
            {
                str = " Select Prod_no dataId,Prod_no datavalue from ProdBill ";
                str += "  where CompCode='" + Compcode + "' and Key_Number like '" + KeyNumber + "%'  and PoProcessType like '" + Process + "%'   group By Prod_no";
            }


            //  str = "OL_SPBindProdCommon '" + Compcode + "','" + Buyer + "','" + Style + "','" + KeyNumber + "','" + Jobber + "','" + BindType + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Common = new CCommon();
                    Common.DataId = dtrow["DataId"].ToString();
                    Common.DataValue = dtrow["Datavalue"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }

    #endregion

    #region Check Duplicate Bill No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckDuplicateBill(string Compcode, string ChallanNo, string Vendor, string BillNo, string BillDt)
    {
        string Check = "";
        DataTable dt = new DataTable();
        List<CEditableFields> details = new List<CEditableFields>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "Ol_SPCheckProdDuplicateBill '" + Vendor + "','" + ChallanNo.Trim() + "','" + BillNo + "','" + BillDt + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                Check = dt.Rows[0]["pROD_NO"].ToString();
            }
            else
            {
                Check = "";
            }

        }
        return Check.ToString();
    }
    #endregion

    #region Bind Taxes
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindTaxSlab()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "Select PerType from Tax_Per where TAXTYPE='GST'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon Common = new CCommon();
                    Common.DataId = dtrow["PerType"].ToString();
                    Common.DataValue = dtrow["PerType"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }

    #endregion

    #region Check Which type of Tax
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckTaxType(string Jobber, string Compcode)
    {
        DataTable dt = new DataTable();

        string str = "";
        string Taxtype = "0";
        str = " select Case	when (Select left(isnull(GST_No,''),2) from PTY_MT where  Id='" + Jobber + "') = ";
        str += " (Select GST_NO_1 from Company where id =(SELECT CompanyId from PREMISES where  CompCode='" + Compcode + "')) then 1 else 0 end TaxType";

        Taxtype = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return Taxtype;
    }

    #endregion
}