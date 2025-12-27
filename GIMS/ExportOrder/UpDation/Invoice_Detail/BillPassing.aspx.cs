using GIMS.Models;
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

public partial class ExportOrder_UpDation_Invoice_Detail_BillPassing : System.Web.UI.Page
{

    #region GlobalVariable
    public static string Compcode { get; set; }
    public static string MatType { get; set; }
    public static string LoginName { get; set; }
    public static string CompanyName { get; set; }
    public static string softUserName { get; set; }

    #endregion
    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        //   DropDownList DDL_Premisis = (DropDownList)Parent.FindControl("DDL_Premisis");
        // DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;

        MatType = Request.QueryString["Mattype"].ToString(); //"F";
        //if (DDL_Premisis.SelectedValue != Compcode && DDL_Premisis.SelectedValue != "")
        //{
        //    Compcode = GetCompCode_PremisesID(DDL_Premisis.SelectedValue);
        //}
        //else if (DDL_Premisis.SelectedValue == "")
        //{
        Compcode = Session["CookieConnection"].ToString();// "GG225";
        //}

        LoginName = Session["LoginName"].ToString();
        CompanyName = Session["CompanyName"].ToString();
        softUserName = Request.UserHostAddress;

        string CDate = DateTime.Now.ToString("d-M-yyyy");


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + MatType + "','" + Compcode + "','" + LoginName + "','" + CompanyName + "','" + softUserName + "','" + CDate + "');", true);

        if (!IsPostBack)
        {



        }
    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindVendor(string CompCode, string Mtype)
    {

        DataTable dt = new DataTable();
        List<VendorName> details = new List<VendorName>();
        string str = "SP_OLBindVendor_New '" + CompCode + "' ,'" + Mtype + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder sBulid = new StringBuilder();

        foreach (DataRow dtrow in dt.Rows)
        {
            sBulid.Append("<option value=" + dtrow["Id"].ToString() + ">" + dtrow["Name"].ToString() + "</option>");
            //VendorName user = new VendorName();
            //user.Id = dtrow["Id"].ToString();
            //user.Name = dtrow["Name"].ToString();
            //details.Add(user);       
        }

        return sBulid.ToString();
    }
    public class VendorName
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    #endregion
    #region Bind GSTPer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindGSTPer()
    {

        DataTable dt = new DataTable();
        List<VendorName> details = new List<VendorName>();
        string str = "Select PerType from Tax_Per where TAXTYPE = 'GST' Order By PerType ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder sBulid = new StringBuilder();

        foreach (DataRow dtrow in dt.Rows)
        {
            sBulid.Append("<option value=" + dtrow["PerType"].ToString() + ">" + dtrow["PerType"].ToString() + "</option>");
        }
        return sBulid.ToString();
    }

    #endregion
    #region Bind And Set Permisssion
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PermisssionNameDet[] SetPermission()
    {

        GGWebService WService = new GGWebService();
        List<PermisssionNameDet> details = new List<PermisssionNameDet>();
        DataTable dtt = new DataTable();
        dtt = WService.GetPermissions("Bill Passing", LoginName);
        foreach (DataRow dtrow in dtt.Rows)
        {
            PermisssionNameDet user = new PermisssionNameDet();
            user.PermisssionName = dtrow["PermissionName"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    public class PermisssionNameDet
    {
        public string PermisssionName { get; set; }
    }
    #endregion
    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindmainGrid(string vendor, string Filtreid, string BillType, string Compcode, string Mattype)
    {

        DataTable dt = new DataTable();
        SqlParameter[] paramsToStore = new SqlParameter[5];

        paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        paramsToStore[0].Value = Compcode;

        paramsToStore[1] = new SqlParameter("@MatType", SqlDbType.VarChar);
        paramsToStore[1].Value = Mattype;

        paramsToStore[2] = new SqlParameter("@Filtreid", SqlDbType.VarChar);
        paramsToStore[2].Value = Filtreid;

        paramsToStore[3] = new SqlParameter("@Vendor", SqlDbType.Int);
        paramsToStore[3].Value = vendor;

        paramsToStore[4] = new SqlParameter("@BillType", SqlDbType.VarChar);
        paramsToStore[4].Value = BillType;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SP_OLBindTagGRn_New", paramsToStore).Tables[0];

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
    #region Bind IGST Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static IGSTInfo[] GetGRN_IGSTDetail(string GRN_NO, string Compcode, string InvoiceNo, string MatType)
    {
        DataSet ds = new DataSet();
        List<IGSTInfo> details = new List<IGSTInfo>();

        string CompanyID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text
            , "Select Companyid from Premises where compcode ='" + Compcode + "'").ToString();


        string str = "";
        if (MatType == "F")
        {
            str = " select GG.Grn_no,GG.CompCode,GG.TaxableValue,GG.IGST_per,GG.IGST_Amount from Grn_Fab_Gst GG ";
            str += " Left Join PREMISES PR on GG.CompCode = PR.CompCode where PR.Companyid ='" + CompanyID
                + "' and ( GG.Grn_no = '" + GRN_NO + "' or (GG.invoiceNo = '" + InvoiceNo + "' and  '" + InvoiceNo + "' <> '') )";
        }

        if (MatType == "A")
        {
            str = " select GG.Grn_no,GG.CompCode,GG.TaxableValue,GG.IGST_per,GG.IGST_Amount from Grn_acc_Gst GG ";
            str += " Left Join PREMISES PR on GG.CompCode = PR.CompCode where PR.Companyid ='" + CompanyID
                + "' and ( GG.Grn_no = '" + GRN_NO + "' or (GG.invoiceNo = '" + InvoiceNo + "' and  '" + InvoiceNo + "' <> '') )";

            //str = "select Grn_no,CompCode,TaxableValue,IGST_per,IGST_Amount from Grn_acc_Gst where Compcode ='" + Compcode
            //    + "' and ( Grn_no = '" + GRN_NO + "' or (invoiceNo = '" + InvoiceNo + "' and  '" + InvoiceNo + "' <> '') )";
        }

        str = " Sp_Get_GRN_IGSTDetail '" + GRN_NO + "',''," + CompanyID + ",'" + MatType + "' ";

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        foreach (DataRow dtrow in ds.Tables[0].Rows)
        {
            IGSTInfo _Det = new IGSTInfo();
            _Det.TaxableValue = dtrow["TaxableValue"].ToString();
            _Det.IGST_per = dtrow["IGST_per"].ToString();
            _Det.IGST_Amount = dtrow["IGST_Amount"].ToString();
            _Det.Grn_no = dtrow["Grn_no"].ToString();
            _Det.All_Grnno = dtrow["All_Grnno"].ToString();
            details.Add(_Det);
        }
        return details.ToArray();
    }

    public class IGSTInfo
    {
        public string TaxableValue { get; set; }
        public string IGST_per { get; set; }
        public string IGST_Amount { get; set; }
        public string Grn_no { get; set; }
        public string All_Grnno { get; set; }

    }
    #endregion
    #region Bind Currency Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static CurrencyName[] BindCurrencyConversion(string GRNDate, string CurrencyType)
    {

        DataSet ds = new DataSet();
        List<CurrencyName> details = new List<CurrencyName>();

        SqlParameter[] paramsToStore = new SqlParameter[2];
        paramsToStore[0] = new SqlParameter("@GRNDate", SqlDbType.VarChar);
        paramsToStore[0].Value = GRNDate;
        paramsToStore[1] = new SqlParameter("@Currency", SqlDbType.VarChar);
        paramsToStore[1].Value = CurrencyType;
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SP_OL_GetCurrencyConversionRate", paramsToStore);

        foreach (DataRow dtrow in ds.Tables[1].Rows)
        {
            CurrencyName CurrencyDet = new CurrencyName();
            CurrencyDet.Currency = dtrow["X_DESC"].ToString();

            details.Add(CurrencyDet);
        }

        return details.ToArray();

    }

    public class CurrencyName
    {
        public string Currency { get; set; }

    }
    #endregion
    #region Bind Popup Grid Search Criteria
    [WebMethod]
    public static List<Dictionary<string, object>> BindSearchGrid(string Vendor, string InvoiceNO, string RBInvoiceNo, string GRNNo, string ChallanNo, string BillType, string MType, string CmpCode, string FinID)
    {
        DataTable dt = new DataTable();
        if (Vendor != "0")
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];

            paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[0].Value = CmpCode;

            paramsToStore[1] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[1].Value = MType;

            paramsToStore[2] = new SqlParameter("@Filtreid", SqlDbType.VarChar);
            paramsToStore[2].Value = "";// HSelectedIds.Value;

            paramsToStore[3] = new SqlParameter("@Vendor", SqlDbType.Int);
            paramsToStore[3].Value = Vendor;

            paramsToStore[4] = new SqlParameter("@invoiceNo", SqlDbType.VarChar);
            paramsToStore[4].Value = "";// InvoiceNO;

            paramsToStore[5] = new SqlParameter("@FinancialId", SqlDbType.Int);
            paramsToStore[5].Value = FinID;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SP_OLBindTagGRnPopup_New", paramsToStore).Tables[0];

            if (RBInvoiceNo != "" || GRNNo != "" || ChallanNo != "")
            {
                DataView DtV = dt.DefaultView;
                if (RBInvoiceNo != "")
                {
                    DtV.RowFilter = "Invoice_no like '" + RBInvoiceNo.Trim() + "%' ";
                }
                else if (GRNNo != "")
                {
                    DtV.RowFilter = "Grn_no like '" + GRNNo.Trim() + "%' ";
                }
                else if (ChallanNo != "")
                {
                    DtV.RowFilter = "Challanno like '" + ChallanNo.Trim() + "%' ";
                }
                dt = DtV.ToTable();
            }



        }
        else
        {
            string str = "";
            str = "SP_OLBindSearchGRNAll '" + CmpCode + "','" + MType + "','" + RBInvoiceNo.Trim() + "','" + GRNNo.Trim() + "','" + ChallanNo.Trim() + "' ,'" + BillType.Trim() + "' ," + Vendor + "," + FinID + "";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        }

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
    #region Save IGSTData
    [WebMethod]
    public static string InsertIGSTData(GridJdata[] GridJdata, string MatType)
    {
        string ret = "0";
        string str = "", CompanyID = "";
        foreach (GridJdata row in GridJdata.ToList())
        {
            str = " Select companyid  from PREMISES where CompCode = '" + row.Compcode + "'";
            CompanyID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            if (MatType == "A")
            {
                str = " insert into grn_acc_gstlog(Grn_no,CompCode,TaxableValue,IGST_per,IGST_Amount,InvoiceNo,DTTM) Select Grn_no,CompCode,TaxableValue,IGST_per,IGST_Amount,InvoiceNo,GETDATE() from grn_acc_gst ";
                str += " where grn_No = '" + row.Grn_no + "' and Compcode = '" + row.Compcode + "' ";
                //str += " where grn_No = '" + row.Grn_no + "' and Compcode = '" + row.Compcode + "'  and ( invoiceNo = '" + row.InvoiceNo + "' Or isnull(invoiceNo,'') ='') ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

                str = " Delete from grn_acc_gst where InvoiceNo = '" + row.InvoiceNo + "' and Compcode in (Select CompCode from PREMISES where companyid =" + CompanyID + ") ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

                //str = " Delete from grn_acc_gst where grn_No = '" + row.Grn_no + "' and Compcode = '" + row.Compcode + "'  and ( invoiceNo = '" + row.InvoiceNo + "' Or isnull(invoiceNo,'') ='') ";
                str = " Delete from grn_acc_gst where grn_No = '" + row.Grn_no + "' ";//and Compcode = '" + row.Compcode + "'  ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            }
            else
            {
                str = " insert into grn_fab_gstlog(Grn_no,CompCode,TaxableValue,IGST_per,IGST_Amount,InvoiceNo,DTTM) Select Grn_no,CompCode,TaxableValue,IGST_per,IGST_Amount,InvoiceNo,GETDATE() from grn_Fab_gst ";
                //str += " where grn_No = '" + row.Grn_no + "' and Compcode = '" + row.Compcode + "'  and ( invoiceNo = '" + row.InvoiceNo + "' Or isnull(invoiceNo,'') ='') ";
                str += " where grn_No = '" + row.Grn_no + "' and Compcode = '" + row.Compcode + "' ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

                str = " Delete from grn_fab_gst where InvoiceNo = '" + row.InvoiceNo + "' and Compcode in (Select CompCode from PREMISES where companyid =" + CompanyID + ") ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

                //str = " Delete from grn_fab_gst where grn_No = '" + row.Grn_no + "' and Compcode = '" + row.Compcode + "'  and ( invoiceNo = '" + row.InvoiceNo + "' Or isnull(invoiceNo,'') ='')  ";
                str = " Delete from grn_fab_gst where grn_No = '" + row.Grn_no + "' ";//and Compcode = '" + row.Compcode + "' ";
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            }
        }

        foreach (GridJdata row in GridJdata.ToList())
        {
            if (MatType == "A")
                str = " insert into grn_acc_gst (Grn_no,CompCode,TaxableValue,IGST_Per,IGST_Amount,InvoiceNo) values ('"
                    + row.Grn_no + "','" + row.Compcode + "','" + row.TaxableValue + "','" + row.IGSTPer + "','" + row.IGSTvalue + "','" + row.InvoiceNo + "')";
            else
                str = " insert into grn_fab_gst (Grn_no,CompCode,TaxableValue,IGST_Per,IGST_Amount,InvoiceNo) values ('"
                    + row.Grn_no + "','" + row.Compcode + "','" + row.TaxableValue + "','" + row.IGSTPer + "','" + row.IGSTvalue + "','" + row.InvoiceNo + "')";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }
        return ret;

    }
    #endregion

    #region Save GridData
    [WebMethod]
    public static string InsertGridValue(GridJdata[] GridJdata, string PassDate, string Remarks, string MatType, string CompanyName, string LoginName
        , string softUserName, string Compcode, string PendingDebitAmt, string PendingDebitRemark)
    {

        string IP = "";
        string strHostName = "";
        DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        IP = addr[1].ToString();
        General objGen = new General();

        string UserName = Environment.UserName;
        string ChkGRN_No = string.Empty;
        string qry = " Select ISNULL(Max(TranNo),0) +1 from Grn_Acc_Log";
        if (MatType == "F")
        {
            qry = " Select ISNULL(Max(TranNo),0) +1 from Grn_fab_Log";
        }
        else
        {
            qry = " Select ISNULL(Max(TranNo),0) +1 from Grn_Acc_Log";
        }
        var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();

        foreach (GridJdata Mainrow in GridJdata.ToList())
        {
            if (!ChkGRN_No.Contains(Mainrow.Grn_no))
            {
                qry = "Sp_GrnLog '" + Mainrow.Grn_no + "','" + Mainrow.Compcode + "','Before','Bill Passing','" + objGen.GetUser() + "','"+ MatType + "','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                ChkGRN_No += Mainrow.Grn_no + ",";
            }
        }

        try
        {
            int ret = 0;
        

            foreach (GridJdata row in GridJdata.ToList())
            {

                var Grn_no = row.Grn_no;
                var Item = row.Item;
                var Recvd_qty = row.Recvd_qty;
                var UOM = row.UOM;
                var PO_Rate = row.PO_Rate;
                var Inv_UOM = row.Inv_UOM;
                var Inv_Rate = row.Inv_Rate;
                var Inv_Qty = row.Inv_Qty;
                var Currency = row.Currency;
                var ConvRate = row.ConvRate;
                var rate = row.rate;
                var CutWaste = row.CutWaste;
                var D_Qty = row.D_Qty;
                var FOC_Qty = row.FOC_Qty;
                var Allids = row.Allids;
                var Billable = row.Billabel;

                SqlParameter[] paramsToStore = new SqlParameter[22];

                paramsToStore[0] = new SqlParameter("@Id", SqlDbType.VarChar);
                paramsToStore[0].Value = Allids;

                paramsToStore[1] = new SqlParameter("@Currency", SqlDbType.VarChar);
                paramsToStore[1].Value = Currency;

                paramsToStore[2] = new SqlParameter("@Rec_Qty", SqlDbType.Float);
                paramsToStore[2].Value = Convert.ToDecimal(Recvd_qty == "" ? 0 : Convert.ToDecimal(Recvd_qty));

                paramsToStore[3] = new SqlParameter("@Rate", SqlDbType.Float);
                paramsToStore[3].Value = Convert.ToDecimal(PO_Rate == "" ? 0 : Convert.ToDecimal(PO_Rate));

                paramsToStore[4] = new SqlParameter("@RateINR", SqlDbType.Float);
                paramsToStore[4].Value = Convert.ToDecimal(rate == "" ? 0 : Convert.ToDecimal(rate));   //TxtRateINR.Text;

                paramsToStore[5] = new SqlParameter("@ConvRate", SqlDbType.Float);
                paramsToStore[5].Value = Convert.ToDecimal(ConvRate == "" ? 0 : Convert.ToDecimal(ConvRate)); //TxtConvert.Text;

                paramsToStore[6] = new SqlParameter("@MatType", SqlDbType.VarChar);
                paramsToStore[6].Value = MatType;

                paramsToStore[7] = new SqlParameter("@delId", SqlDbType.VarChar);
                paramsToStore[7].Value = "";

                paramsToStore[8] = new SqlParameter("@PassDate", SqlDbType.VarChar);
                paramsToStore[8].Value = PassDate;

                paramsToStore[9] = new SqlParameter("@Inv_Qty", SqlDbType.Float);
                paramsToStore[9].Value = Convert.ToDecimal(Inv_Qty == "" ? 0 : Convert.ToDecimal(Inv_Qty));

                paramsToStore[10] = new SqlParameter("@Inv_UOM", SqlDbType.VarChar);
                paramsToStore[10].Value = (Inv_UOM == "-Select-" ? "" : Inv_UOM);

                paramsToStore[11] = new SqlParameter("@Inv_Rate", SqlDbType.Float);
                paramsToStore[11].Value = Convert.ToDecimal(Inv_Qty == "" ? 0 : Convert.ToDecimal(Inv_Qty));

                paramsToStore[12] = new SqlParameter("@PASS_CompName", SqlDbType.VarChar);
                paramsToStore[12].Value = CompanyName;

                paramsToStore[13] = new SqlParameter("@PASS_CUserName", SqlDbType.VarChar);
                paramsToStore[13].Value = LoginName;

                paramsToStore[14] = new SqlParameter("@PASS_REMARKS", SqlDbType.VarChar);
                paramsToStore[14].Value = Remarks;

                paramsToStore[15] = new SqlParameter("@PASS_SUserName", SqlDbType.VarChar);
                paramsToStore[15].Value = softUserName;

                paramsToStore[16] = new SqlParameter("@Billable", SqlDbType.VarChar);
                paramsToStore[16].Value = Billable;

                paramsToStore[17] = new SqlParameter("@Emb_Qty", SqlDbType.Float);
                paramsToStore[17].Value = row.Emb_Qty;

                paramsToStore[18] = new SqlParameter("@PendingDebitAmt", SqlDbType.VarChar);
                paramsToStore[18].Value = PendingDebitAmt;

                paramsToStore[19] = new SqlParameter("@PendingDebitRemark", SqlDbType.VarChar);
                paramsToStore[19].Value = PendingDebitRemark;

                paramsToStore[20] = new SqlParameter("@HSN_CODE", SqlDbType.VarChar);
                paramsToStore[20].Value = row.HSN_CODE;

                paramsToStore[21] = new SqlParameter("@SAC_CODE", SqlDbType.VarChar);
                paramsToStore[21].Value = row.SAC_CODE;

                ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SP_OLUpdateGRNRecord", paramsToStore).ToString());
            }
        }
        catch
        {
        }

        ChkGRN_No = "";
        foreach (GridJdata Mainrow in GridJdata.ToList())
        {
            if (!ChkGRN_No.Contains(Mainrow.Grn_no))
            {
                qry = "Sp_GrnLog '" + Mainrow.Grn_no + "','" + Mainrow.Compcode + "','After','Bill Passing','" + objGen.GetUser() + "','" + MatType + "','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                ChkGRN_No += Mainrow.Grn_no + ",";
            }
        }


        return "1";
    }
    public class GridJdata
    {

        public string Grn_no { get; set; }
        public string Item { get; set; }
        public string Recvd_qty { get; set; }
        public string UOM { get; set; }
        public string PO_Rate { get; set; }
        public string Inv_UOM { get; set; }
        public string Inv_Rate { get; set; }
        public string Inv_Qty { get; set; }
        public string Currency { get; set; }
        public string ConvRate { get; set; }
        public string rate { get; set; }
        public string CutWaste { get; set; }
        public string D_Qty { get; set; }
        public string FOC_Qty { get; set; }
        public string Allids { get; set; }
        public string Grn_dt { get; set; }
        public string OldRate { get; set; }
        public string Billabel { get; set; }
        public string Emb_Qty { get; set; }
        public string HSN_CODE { get; set; }
        public string SAC_CODE { get; set; }

        public string InvoiceNo { get; set; }
        public string Compcode { get; set; }
        public string TaxableValue { get; set; }
        public string IGSTPer { get; set; }
        public string IGSTvalue { get; set; }

    }

    [WebMethod]
    public static string InsertMainData(string InvoiceNo, string InvoiceDate, string PassDate, string BillType, string Vendor,
        string TotalAmount, string SalTax, string Excise, string Freight, string Other, string Discount, string CalInvamount,
        string remark, string Debit, string HID, string MatType, string CompanyName, string LoginName, string softUserName
        , string Compcode, string Other_NT, string FreightOthers, string RoundOff
       , string ImpAssessable, string ImpFreight, string ImpInsurance, string ImpOther, string ImpIGSTPer, string ImpIGSTAmount, string ImpTotalAmount
        , string IMP_FOB_Value, string IMP_Conv_Rate, string Other_GST_Per, string AllSelectedid
        )
    {

        string qry = "  ";
        General objGen = new General();
        if (MatType == "F")
        {
            string str = " Select  Count(*) from grn_fab  where Grn_No in (Select Item from dbo.Split('" + AllSelectedid + "',',')) and Po_no = ''";
            str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            if (int.Parse(str) > 0 && float.Parse(CalInvamount) > 20000)
                return "4";

            qry = " Select ISNULL(Max(TranNo),0) +1 from Grn_fab_Log";
        }
        else
        {
            qry = " Select ISNULL(Max(TranNo),0) +1 from Grn_Acc_Log";
        }
        var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();

        qry = "Sp_GrnLog '','" + Compcode + "','Before','Bill Passing','" + objGen.GetUser() + "','" + MatType + "','" + objGen.GetUserIP() + "','" + TranNo + "' ,'" + HID + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

        int ret = 0;
        try
        {
            // string Other_NT = "0";
            // string FreightOthers = "0";
            SqlParameter[] paramsToStore = new SqlParameter[31];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[0].Value = Compcode;
            paramsToStore[1] = new SqlParameter("@InvoiceNo", SqlDbType.VarChar);
            paramsToStore[1].Value = InvoiceNo;

            paramsToStore[2] = new SqlParameter("@InvoiceDate", SqlDbType.NVarChar);
            paramsToStore[2].Value = InvoiceDate;

            paramsToStore[3] = new SqlParameter("@Vendor", SqlDbType.NVarChar);
            paramsToStore[3].Value = Vendor;

            paramsToStore[4] = new SqlParameter("@TotAmount", SqlDbType.Float);
            paramsToStore[4].Value = (TotalAmount == "" ? "0" : TotalAmount);

            paramsToStore[5] = new SqlParameter("@SalesTax", SqlDbType.Float);
            paramsToStore[5].Value = (SalTax == "" ? "0" : SalTax);

            paramsToStore[6] = new SqlParameter("@Excise", SqlDbType.Float);
            paramsToStore[6].Value = (Excise == "" ? "0" : Excise);

            paramsToStore[7] = new SqlParameter("@Freight", SqlDbType.Float);
            paramsToStore[7].Value = (Freight == "" ? "0" : Freight);

            paramsToStore[8] = new SqlParameter("@Other", SqlDbType.Float);
            paramsToStore[8].Value = (Other == "" ? "0" : Other);

            paramsToStore[9] = new SqlParameter("@Discount", SqlDbType.Float);
            paramsToStore[9].Value = (Discount == "" ? "0" : Discount);

            paramsToStore[10] = new SqlParameter("@InvoiceAmount", SqlDbType.Float);
            paramsToStore[10].Value = (CalInvamount == "" ? "0" : CalInvamount);

            paramsToStore[11] = new SqlParameter("@Remark", SqlDbType.VarChar);
            paramsToStore[11].Value = remark;

            paramsToStore[12] = new SqlParameter("@UserName", SqlDbType.VarChar);
            paramsToStore[12].Value = LoginName;

            paramsToStore[13] = new SqlParameter("@UpdatableGRNId", SqlDbType.VarChar);
            paramsToStore[13].Value = HID; //AllSelectedid;

            paramsToStore[14] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[14].Value = MatType; //hidmatType.Value;

            paramsToStore[15] = new SqlParameter("@PassDate", SqlDbType.VarChar);
            paramsToStore[15].Value = PassDate;

            paramsToStore[16] = new SqlParameter("@SaveType", SqlDbType.VarChar);
            paramsToStore[16].Value = BillType == "PURCHASE" ? "P" : "S";

            paramsToStore[17] = new SqlParameter("@DebitAmt", SqlDbType.Float);
            paramsToStore[17].Value = (Debit == "" ? "0" : Debit);

            paramsToStore[18] = new SqlParameter("@Other_NT", SqlDbType.Float);
            paramsToStore[18].Value = (Other_NT == "" ? "0" : Other_NT);

            paramsToStore[19] = new SqlParameter("@FreightOthers", SqlDbType.Float);
            paramsToStore[19].Value = (FreightOthers == "" ? "0" : FreightOthers);

            paramsToStore[20] = new SqlParameter("@RoundOff", SqlDbType.Float);
            paramsToStore[20].Value = (RoundOff == "" ? "0" : RoundOff);

            paramsToStore[21] = new SqlParameter("@ImpAssessable", SqlDbType.Float);
            paramsToStore[21].Value = (ImpAssessable == "" ? "0" : ImpAssessable);

            paramsToStore[22] = new SqlParameter("@ImpFreight", SqlDbType.Float);
            paramsToStore[22].Value = (ImpFreight == "" ? "0" : ImpFreight);

            paramsToStore[23] = new SqlParameter("@ImpInsurance", SqlDbType.Float);
            paramsToStore[23].Value = (ImpInsurance == "" ? "0" : ImpInsurance);

            paramsToStore[24] = new SqlParameter("@ImpOther", SqlDbType.Float);
            paramsToStore[24].Value = (ImpOther == "" ? "0" : ImpOther);

            paramsToStore[25] = new SqlParameter("@ImpIGSTPer", SqlDbType.Float);
            paramsToStore[25].Value = (ImpIGSTPer == "" ? "0" : ImpIGSTPer);

            paramsToStore[26] = new SqlParameter("@ImpIGSTAmount", SqlDbType.Float);
            paramsToStore[26].Value = (ImpIGSTAmount == "" ? "0" : ImpIGSTAmount);

            paramsToStore[27] = new SqlParameter("@ImpTotalAmount", SqlDbType.Float);
            paramsToStore[27].Value = (ImpTotalAmount == "" ? "0" : ImpTotalAmount);

            paramsToStore[28] = new SqlParameter("@IMP_FOB_Value", SqlDbType.Float);
            paramsToStore[28].Value = (IMP_FOB_Value == "" ? "0" : IMP_FOB_Value);

            paramsToStore[29] = new SqlParameter("@IMP_Conv_Rate", SqlDbType.Float);
            paramsToStore[29].Value = (IMP_Conv_Rate == "" ? "0" : IMP_Conv_Rate);

            paramsToStore[30] = new SqlParameter("@Other_GST_Per", SqlDbType.Float);
            paramsToStore[30].Value = (Other_GST_Per == "" ? "0" : Other_GST_Per);

            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SP_OLInsertGRNHeadTag", paramsToStore).ToString());

            string[] strGRN = AllSelectedid.Split(',');
            for (int i = 0; i < strGRN.Length; i++)
            {
                if (strGRN[i] != "")
                {
                    string StrGST = "sp_Calculate_GRN_GST '" + MatType + "','" + Compcode + "','" + strGRN[i] + "' ";
                    string retGST = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrGST).ToString();
                }
            }

            qry = "Sp_GrnLog '','" + Compcode + "','After','Bill Passing','" + objGen.GetUser() + "','" + MatType + "','" + objGen.GetUserIP() + "','" + TranNo + "' ,'" + HID + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);


        }
        catch
        {
        }
        return "1";
    }
    #endregion
    #region Bind Currency Rate
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CurrencyRate[] BindCurrencyConversionRate(string GRNDate, string CurrencyType)
    {

        DataSet ds = new DataSet();
        List<CurrencyRate> details = new List<CurrencyRate>();

        SqlParameter[] paramsToStore = new SqlParameter[2];
        paramsToStore[0] = new SqlParameter("@GRNDate", SqlDbType.VarChar);
        paramsToStore[0].Value = GRNDate;
        paramsToStore[1] = new SqlParameter("@Currency", SqlDbType.VarChar);
        paramsToStore[1].Value = CurrencyType;
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SP_OL_GetCurrencyConversionRate", paramsToStore);

        foreach (DataRow dtrow in ds.Tables[0].Rows)
        {
            CurrencyRate CurrencyDet = new CurrencyRate();
            CurrencyDet.CONV_RATE = dtrow["CONV_RATE"].ToString();

            details.Add(CurrencyDet);
        }

        return details.ToArray();

    }

    public class CurrencyRate
    {
        public string CONV_RATE { get; set; }

    }
    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {

        string retVal = "1";
        if (Compcode == "" || Compcode == null || LoginName == "" || LoginName == null || MatType == "" || MatType == null)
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
    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckDate(string invDate, string AllIds, string MatType)
    {
        string Ret = "";
        Ret = CheckPODate("", invDate, "0", AllIds, MatType);

        string retVal = "0";

        if (Ret == "")
        {
            if (invDate != "")
            {
                if (Convert.ToDateTime(invDate) >= Convert.ToDateTime("01-July-2017"))
                    retVal = "1";
            }
        }
        else
            retVal = Ret;

        return retVal;
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Round(decimal Value, int Round)
    {
        //double Dr = Math.Round(Value, Round, MidpointRounding.AwayFromZero);

        string str = " Select round(" + Value + "," + Round + ")";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str.ToString();

        //decimal factor = Convert.ToDecimal(Math.Pow(10, Round));
        //int sign = Math.Sign(Value);
        //return (Decimal.Truncate(Value * factor + 0.5m * sign) / factor).ToString();

    }

    #region Validate Po. Date.
    [WebMethod]
    public static string CheckPODate(string NewchallanNo, string InvoiceDate, string Vendor, string AllIds, string MatType)
    {
        string str = string.Empty;
        //  string retVal = "1";
        string PoDate = "0";


        DataTable dt = new DataTable();
        if (MatType == "F")
        {
            //str = " Select Convert(varchar,min(PF.Po_date),105) Pdate  from grn_fab GF inner join po_fab PF on GF.PO_ID = PF.Id where GF.Id in (Select item from dbo.split('"
            //        + AllIds + "',',')) having min(PF.Po_date)  > '" + InvoiceDate + "'";

            str = " Select Convert(varchar,min(PF.Po_date),105) Pdate  from grn_fab GF inner join po_fab PF on GF.PO_ID = PF.Id where GF.Id in (Select item from dbo.split('"
                    + AllIds + "',','))  and PF.Po_date  > '" + InvoiceDate + "'";
        }
        else if (MatType == "A")
        {
            str = " Select Convert(varchar,min(PF.Po_date),105) Pdate  from grn_acc GF inner join po_acc PF on GF.PO_ID = PF.Id where GF.Id in (Select item from dbo.split('"
                    + AllIds + "',',')) and PF.Po_date  > '" + InvoiceDate + "'";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            PoDate = dt.Rows[0][0].ToString();
        }
        else
        {
            //   str = str;
        }

        return PoDate;

    }
    #endregion
    #region CheckDuplicateInvoiceNo
    [WebMethod]
    public static string CheckDuplicateInvoiceNo(string NewchallanNo, string InvoiceDate, string Vendor, string AllIds)
    {
        string str = string.Empty;
        string retVal = "1";
        int Counter = 0;

        if (MatType == "F")
        {
            //  str = "Select count(*) count from Grn_Fab_Head where InvoiceNo='" + NewchallanNo + "'";
            str = " SP_OLCheckDuplicateInvoice '" + NewchallanNo + "','" + InvoiceDate + "','" + AllIds + "','" + MatType + "','" + Vendor + "'";
        }
        else if (MatType == "A")
        {
            str = " SP_OLCheckDuplicateInvoice '" + NewchallanNo + "','" + InvoiceDate + "','" + AllIds + "','" + MatType + "','" + Vendor + "'";
            //   str = "Select count(*) count from Grn_Acc_Head where InvoiceNo='" + NewchallanNo + "'";
        }

        Counter = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());
        if (Counter > 0)
        {
            retVal = "1";
        }
        else
        {
            retVal = "0";
            //scrp
        }
        return retVal;
    }


    [WebMethod]
    public static string CheckDuplicateInvoiceNoinSameFinancialYear(string NewchallanNo, string InvoiceDate, string Vendor)
    {
        string str = string.Empty;
        int mode = 1;
        int Counter = 0;
        string retVal = "1";
        if (MatType == "F")
        {
            str = " SELECT Case when";
            str += " (CASE WHEN DatePart(Month, GETDATE()) >= 4";
            str += " THEN DatePart(Year, GETDATE()) + 1";
            str += " ELSE DatePart(Year, GETDATE())";
            str += " END ) = ";
            str += " (CASE WHEN DatePart(Month, InvoiceDate) >= 4";
            str += " THEN DatePart(Year, InvoiceDate) + 1";
            str += " ELSE DatePart(Year, InvoiceDate)";
            str += " END) ";
            str += " Then 1 else 0 end";
            str += " from Grn_Fab_Head  where InvoiceNo='" + NewchallanNo + "'";
        }
        else if (MatType == "A")
        {
            str = " SELECT Case when";
            str += " (CASE WHEN DatePart(Month, GETDATE()) >= 4";
            str += " THEN DatePart(Year, GETDATE()) + 1";
            str += " ELSE DatePart(Year, GETDATE())";
            str += " END ) = ";
            str += " (CASE WHEN DatePart(Month, InvoiceDate) >= 4";
            str += " THEN DatePart(Year, InvoiceDate) + 1";
            str += " ELSE DatePart(Year, InvoiceDate)";
            str += " END) ";
            str += " Then 1 else 0 end";
            str += " from Grn_Acc_Head  where InvoiceNo='" + NewchallanNo + "'";
        }

        try
        {
            Counter = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());
        }
        catch
        {
            Counter = 0;
        }
        if (Counter > 1)
        {
            // return Json(new { Success = false, Message = "Email already exists" }, JsonRequestBehavior.AllowGet);
            retVal = "1";
        }
        else if (mode == 1)
        {
            retVal = "1";

        }
        else
            retVal = "0";

        return retVal;
    }
    #endregion
    #region   Select Premises Id
    public static string GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();

    }
    #endregion
    #region Bind Financial Year
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static FinDetail[] BindFinDetail()
    {

        DataTable dt = new DataTable();
        List<FinDetail> details = new List<FinDetail>();

        string str = "Select Id,Short_name,cast(Active as varchar(2)) Active from Financial_Master";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            FinDetail FinDet = new FinDetail();
            FinDet.Id = dtrow["Id"].ToString();
            FinDet.FinYear = dtrow["Short_name"].ToString();
            FinDet.Active = dtrow["Active"].ToString();
            details.Add(FinDet);
        }

        return details.ToArray();
    }
    public class FinDetail
    {
        public string Id { get; set; }
        public string FinYear { get; set; }
        public string Active { get; set; }
    }
    #endregion

    #region Bind Taxes
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CTaxDetail[] BindTaxes(string HeadID)
    {
        DataTable dt = new DataTable();
        List<CTaxDetail> details = new List<CTaxDetail>();

        string str = "Select Total_Amount,SalesTax,Excise,Freight,Other,Discount,InvoiceAmount,Remarks from Grn_Fab_Head where Id='" + HeadID + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CTaxDetail TaxDet = new CTaxDetail();
            TaxDet.Total_Amount = dtrow["Total_Amount"].ToString();
            TaxDet.SalesTax = dtrow["SalesTax"].ToString();
            TaxDet.Excise = dtrow["Excise"].ToString();
            TaxDet.Freight = dtrow["Freight"].ToString();
            TaxDet.Other = dtrow["Other"].ToString();
            TaxDet.Discount = dtrow["Discount"].ToString();
            TaxDet.InvoiceAmount = dtrow["InvoiceAmount"].ToString();
            TaxDet.Remarks = dtrow["Remarks"].ToString();
            details.Add(TaxDet);
        }

        return details.ToArray();
    }
    public class CTaxDetail
    {
        public string Total_Amount { get; set; }
        public string SalesTax { get; set; }
        public string Excise { get; set; }
        public string Freight { get; set; }
        public string Other { get; set; }
        public string InvoiceAmount { get; set; }
        public string Discount { get; set; }
        public string Remarks { get; set; }

    }
    #endregion

    #region Check PO status
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckPOLock(string MatType, string CompCode, string GRNNOs)
    {

        string retVal = "0";

        DataTable dt = new DataTable();
        string str = "";
        if (MatType == "A")
        {
            str = " Select * from Grn_Acc GA";
            str += " where isnull(GA.Po_No,'')   in (Select Distinct PO_NO  From PO_Acc ";
            str += " Where CompCode = '" + CompCode + "' And Isnull(Order_type,'') <> 'St' And IsNull(rate_type,'') = 'M' And Isnull(Rate_Type_App,'') <> 'Y'";
            str += " And Convert(Varchar, PO_Date, 112) >= '20130701' And Accessory In (Select ID From Accessory Where Isnull(mv_Lock,0) = 1) ";
            str += " And Not Vendor in (Select id From pty_mt Where trf_party = 'Y')) and GA.Grn_no in (Select item from dbo.split('" + GRNNOs + "',','))";
        }
        else if (MatType == "F")
        {
            str += " Select * from grn_fab where Grn_no in (Select item from dbo.split('" + GRNNOs + "',',')) and CompCode = '" +
                CompCode + "'  and isnull(ExtraQtyLock,'')='Y'";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (MatType == "A")
        {
            if (dt.Rows.Count > 0)
                retVal = "3";
        }
        else if (MatType == "F")
        {
            if (dt.Rows.Count > 0)
                retVal = "2";
        }

        if (MatType == "A")
        {
            str = " Select * from PO_Acc PO inner join grn_Acc G on G.PO_ID = PO.Id  where RateApproval = 1 and G.Grn_no in (Select item from dbo.split('" + GRNNOs + "',','))";
        }
        else if (MatType == "F")
        {
            str = " Select * from PO_Fab PO inner join grn_fab G on G.PO_ID = PO.Id  where RateApproval = 1 and G.Grn_no in (Select item from dbo.split('" + GRNNOs + "',','))";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (MatType == "A")
        {
            if (dt.Rows.Count > 0)
                retVal = "3";
        }
        else if (MatType == "F")
        {
            if (dt.Rows.Count > 0)
                retVal = "1";
        }

        return retVal;
    }
    #endregion
    #region Bind Debit Note
    [WebMethod]
    public static List<Dictionary<string, object>> BindDebitNote(string MType, string GRNIDs)
    {
        DataTable dt = new DataTable();

        string str = "OL_SpBindDebitNoteData '" + GRNIDs + "','" + MType + "'";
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
    #region Bind Debit Invoice
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static invoice_nos[] BindDebitInvoice(string CompCode, string vendor, string MatType)
    {

        DataTable dt = new DataTable();
        List<invoice_nos> details = new List<invoice_nos>();
        string Str = "Sp_VaildDebit " + vendor + ",'','" + CompCode + "','" + MatType + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str).Tables[0];

        foreach (DataRow dr in dt.Rows)
        {
            invoice_nos invoice = new invoice_nos();
            invoice.invoice_no = dr["invoice_no"].ToString();
            invoice.Invoice_dt = dr["Invoice_dt"].ToString();
            invoice.Amount = dr["Amount"].ToString();

            details.Add(invoice);
        }

        return details.ToArray();

    }
    public class invoice_nos
    {
        public string invoice_no { get; set; }
        public string Invoice_dt { get; set; }
        public string Amount { get; set; }
        public string ChallanNo { get; set; }
        public string CompCode { get; set; }
        public string DN_No { get; set; }
        public string DN_Dt { get; set; }
        public string DN_Amt { get; set; }
        public string MatType { get; set; }
    }
    #endregion

    #region Update DebitNoteno
    [WebMethod]
    public static string UpdateDebitNoteNo(invoice_nos[] invoice_nos)
    {
        try
        {
            int ret = 0;

            foreach (invoice_nos row in invoice_nos.ToList())
            {

                SqlParameter[] paramsToStore = new SqlParameter[6];

                paramsToStore[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                paramsToStore[0].Value = row.ChallanNo;

                paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[1].Value = row.CompCode;

                paramsToStore[2] = new SqlParameter("@DN_No", SqlDbType.VarChar);
                paramsToStore[2].Value = row.DN_No;

                paramsToStore[3] = new SqlParameter("@DN_Dt", SqlDbType.VarChar);
                paramsToStore[3].Value = row.DN_Dt;

                paramsToStore[4] = new SqlParameter("@DN_Amt", SqlDbType.Float);
                paramsToStore[4].Value = row.DN_Amt;

                paramsToStore[5] = new SqlParameter("@MatType", SqlDbType.VarChar);
                paramsToStore[5].Value = row.MatType;

                ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "ol_Sp_UpdateDebitNo", paramsToStore).ToString());
            }
        }
        catch
        {
        }
        return "1";
    }
    #endregion

}