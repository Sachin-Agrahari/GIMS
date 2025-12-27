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

public partial class ExportOrder_Entry_IssueChallan_IssueChallan_Acc : System.Web.UI.Page
{
    #region  Load Event
    public static string LoginName { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {

        string Compcode = string.Empty;
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string MatType = "A";
        string IssueType = "0";

       // DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;
        //if (DDL_Premisis.SelectedValue != Compcode && DDL_Premisis.SelectedValue != "")
        //{
        //    Compcode = GetCompCode_PremisesID(DDL_Premisis.SelectedValue);
        //}
        //else if (DDL_Premisis.SelectedValue == "")
        //{
            Compcode = Session["CookieConnection"].ToString();
       // }

        LoginName = Session["LoginName"].ToString();
        CompanyName = Session["CompanyName"].ToString();
        softUserName = Request.UserHostAddress;
        CompID = Session["CompanyID"].ToString();
        if (Request.QueryString["IssueType"] != null)
            IssueType = Request.QueryString["IssueType"].ToString();

        string str = " Select isnull(Acc_Iss_Days,0)  from USER_RIGHT where [LOGIN] = '" + LoginName + "'";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + MatType + "','" + LoginName + "','"
            + CompanyName + "','" + softUserName + "','" + CompID + "','" + IssueType + "','" + ValidDate(DateTime.Now, Compcode).ToString("dd-MMM-yyyy")
            + "','" + ValidDate(DateTime.Now.AddDays(- int.Parse(str)), Compcode).ToString("dd-MMM-yyyy") + "');", true);
    }



    [WebMethod]
    DateTime ValidDate(DateTime Dttime, string Compcode)
    {
        string str = " Select AChallanHoliday from PREMISES where CompCode = '" + Compcode + "'";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        if (str == "Y")
        {
            str = "Select top 1 Convert(varchar(20), DDate,106) DDate1,DDate from daysList where Holiday = 0  and   DDate <= '" + Dttime.ToString("dd-MMM-yyyy") + "' ORder By DDate desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    Dttime = Convert.ToDateTime(dtrow["DDate1"].ToString());
                }
            }
        }

        



        return Dttime;
    }

    #endregion
    #region Generate Challan No
    [WebMethod]
    public static string GenerateGRNNo(string CompCode, string Process, string MatType, string IssueType, string party)
    {
        string str = String.Empty;
        string NewGRNNO = String.Empty;
        if (IssueType == "2")
        {

            str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','IE','','N'," + party + ")";
         //   str = "Select dbo.[OL_GenerateSampleChallan]('" + CompCode + "'," + party + ",'Order')";
        }
        else
        {
            str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','','','N'," + party + ")";
            //str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','','')";
        }

        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewGRNNO;
    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static CVendor[] BindVendor(string Status, string Compcode)
    //{

    //    List<CVendor> details = new List<CVendor>();
    //    DataTable dt = new DataTable();
    //    string str = "OL_SPBindIssueFVendor " + Status + ",'" + Compcode + "','A'";
    //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

    //    foreach (DataRow dtrow in dt.Rows)
    //    {
    //        CVendor VendorDet = new CVendor();
    //        VendorDet.Id = dtrow["Id"].ToString();
    //        VendorDet.Vendor = dtrow["Vendor"].ToString();
    //        VendorDet.PID = dtrow["PID"].ToString();


    //        details.Add(VendorDet);
    //    }

    //    return details.ToArray();
    //}


    public static CVendor[] BindVendor(string Status, string Compcode, string IssueType)
    {

        List<CVendor> details = new List<CVendor>();
        DataTable dt = new DataTable();
        string str = "";
        str = "Ol_BindVendor '" + Compcode + "','','" + IssueType + "'";   
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CVendor VendorDet = new CVendor();
            VendorDet.Id = dtrow["Id"].ToString();
            VendorDet.Vendor = dtrow["Vendor"].ToString();
            VendorDet.PID = dtrow["PID"].ToString();


            details.Add(VendorDet);
        }

        return details.ToArray();
    }

    public class CVendor
    {
        public string Id { get; set; }
        public string Vendor { get; set; }
        public string PID { get; set; }

    }
    #endregion
    #region Bind Reference  NO
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CRefNo[] BindReferenceNo(string Vendor, string Compcode)
    {

        List<CRefNo> details = new List<CRefNo>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindChallanNO_acc " + Vendor + ",'" + Compcode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CRefNo RefDet = new CRefNo();
            RefDet.ChallanNo = dtrow["Challanno"].ToString();
            RefDet.CompCode = dtrow["CompCode"].ToString();
            details.Add(RefDet);
        }

        return details.ToArray();
    }
    public class CRefNo
    {
        public string ChallanNo { get; set; }
        public string CompCode { get; set; }
    }
    #endregion
    #region Get CompCode
    public static string GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();

    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetIssueData(string Challanno, string ChallanCompcode, string GRnID, string Type)
    {
        DataTable dt = null;
        string str = "";
        str = "";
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
    #region Bind Common DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDL[] BindCommonControlDropDown(string Compcode, string FilterType, string Type, string Accessory, string AType, string Size, string Colour, string Process
        , string GRNNo, string Style, string FilteredText, string IssueType)
    {

        string str = "";
        DataTable dt = new DataTable();
        List<CCommonDDL> details = new List<CCommonDDL>();
        str = "OL_SPBindIssueChallanAcc '" + Compcode + "','" + Type + "','" + Accessory + "','" + AType + "','" + Size + "','" + Colour + "','" + Process + "','" + GRNNo + "','" + Style + "'," + FilterType + ",'','" + FilteredText + "','" + (IssueType == "2" ? "IE" : "") + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonDDL DDLCommonDet = new CCommonDDL();
            DDLCommonDet.DataId = dtrow["Value"].ToString();
            DDLCommonDet.Datavalue = dtrow["Data"].ToString();


            details.Add(DDLCommonDet);
        }

        return details.ToArray();
    }
    public class CCommonDDL
    {
        public string DataId { get; set; }
        public string Datavalue { get; set; }
    }
    #endregion
    #region Bind Balance Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetBalanceData(string FilterType, string Type, string Accessory, string AType, string Size, string Colour
        , string Process, string GRNNo, string Style, string ComCode, string Challanno, string EdtiType, string FDate, string TDate, string txtChallano, string IssueType,string ItemStatus)
    {
        string CProcess = "";
        DataTable dt = null;
        string str = "";

        if (Process != "0")
        {
            CProcess = Process;
        }
        else
        {
            CProcess = "";
        }

        if (EdtiType == "1")
        {
            str = "OL_SPBindIssueChallanAcc '" + ComCode + "','" + Type + "','" + Accessory + "','" + AType + "','" + Size + "','" + Colour + "','" + CProcess + "','"
                + GRNNo + "','" + Style + "'," + FilterType + ",'','','" + (IssueType == "2" ? "IE" : "") + "','" + ItemStatus + "'";
        }
        else
        {
            str = "OL_SPBindIssueChallanAcc_Edit '" + ComCode + "','" + Challanno + "',0,'" + FDate + "','" + TDate + "','" + (IssueType == "2" ? "IE" : "") + "'";

        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        DataView DtV = dt.DefaultView;
        if (txtChallano.Trim().ToUpper() != "-SELECT-" && txtChallano.Trim().ToUpper() != "0")
        {
            DtV.RowFilter = "Grn_no like '" + txtChallano.ToUpper().Trim() + "%' ";
        }
        dt = DtV.ToTable();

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
    public static string SavedIssueChallane(GridJdata[] GridJdata, string CompCode, string ADDEDIT, string Req_TaxInvoice, string IssueType, string TCSPer)
    {
        string qry = " Select ISNULL(Max(TranNo),0) +1 from IssueA_Log";
        var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();
        General objGen = new General();
        string ret = "0", ChallanNo="";
        if (ADDEDIT.Trim().ToUpper() == "ADD")
        {
            try
            {
                string General = "";
                if (IssueType == "2")
                    General = "I";
                foreach (GridJdata row in GridJdata.ToList())
                {
                    if (row.ChallanNo != "")
                    {
                        ChallanNo = row.ChallanNo;

                        SqlParameter[] paramsToStore = new SqlParameter[39];

                        paramsToStore[0] = new SqlParameter("@Challanno", SqlDbType.VarChar);
                        paramsToStore[0].Value = row.ChallanNo;

                        paramsToStore[1] = new SqlParameter("@ChallannDt", SqlDbType.VarChar);
                        paramsToStore[1].Value = row.ChallanDate;

                        paramsToStore[2] = new SqlParameter("@Accessory", SqlDbType.VarChar);
                        paramsToStore[2].Value = row.Accessory;

                        paramsToStore[3] = new SqlParameter("@AType", SqlDbType.VarChar);
                        paramsToStore[3].Value = row.AType;

                        paramsToStore[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                        paramsToStore[4].Value = row.Size;

                        paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                        paramsToStore[5].Value = row.Colour;

                        paramsToStore[6] = new SqlParameter("@Process", SqlDbType.VarChar);
                        paramsToStore[6].Value = row.Process;

                        paramsToStore[7] = new SqlParameter("@BalQty", SqlDbType.VarChar);
                        paramsToStore[7].Value = row.BalQty;

                        paramsToStore[8] = new SqlParameter("@TotalQty", SqlDbType.VarChar);
                        paramsToStore[8].Value = row.TotalQty;

                        paramsToStore[9] = new SqlParameter("@import", SqlDbType.VarChar);
                        paramsToStore[9].Value = row.Import;

                        paramsToStore[10] = new SqlParameter("@uom", SqlDbType.VarChar);
                        paramsToStore[10].Value = row.UOM;

                        paramsToStore[11] = new SqlParameter("@Vendor", SqlDbType.VarChar);
                        paramsToStore[11].Value = row.Vendor;

                        paramsToStore[12] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                        paramsToStore[12].Value = row.Buyer;

                        paramsToStore[13] = new SqlParameter("@Style", SqlDbType.VarChar);
                        paramsToStore[13].Value = row.Style;

                        paramsToStore[14] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                        paramsToStore[14].Value = row.Key_Number;

                        paramsToStore[15] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                        paramsToStore[15].Value = row.LoginName;

                        paramsToStore[16] = new SqlParameter("@Compname", SqlDbType.VarChar);
                        paramsToStore[16].Value = row.CompName;

                        paramsToStore[17] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        paramsToStore[17].Value = row.CompCode;

                        paramsToStore[18] = new SqlParameter("@Factory", SqlDbType.VarChar);
                        paramsToStore[18].Value = row.CompID;

                        paramsToStore[19] = new SqlParameter("@CompID", SqlDbType.VarChar);
                        paramsToStore[19].Value = row.CompID;

                        paramsToStore[20] = new SqlParameter("@Edp_number", SqlDbType.VarChar);
                        paramsToStore[20].Value = "";

                        paramsToStore[21] = new SqlParameter("@Grn_ID", SqlDbType.VarChar);
                        paramsToStore[21].Value = row.Grn_ID;

                        paramsToStore[22] = new SqlParameter("@Status", SqlDbType.VarChar);
                        paramsToStore[22].Value = row.Status;


                        paramsToStore[23] = new SqlParameter("@Tar_Buyer", SqlDbType.VarChar);
                        paramsToStore[23].Value = row.FROMBUYER;

                        paramsToStore[24] = new SqlParameter("@Tar_Style", SqlDbType.VarChar);
                        paramsToStore[24].Value = row.FROMSTYLE;

                        paramsToStore[25] = new SqlParameter("@Tar_KeyNumber", SqlDbType.VarChar);
                        paramsToStore[25].Value = row.FromKeyNo;

                        paramsToStore[26] = new SqlParameter("@Rack", SqlDbType.VarChar);
                        paramsToStore[26].Value = row.Rack;

                        paramsToStore[27] = new SqlParameter("@Bin", SqlDbType.VarChar);
                        paramsToStore[27].Value = row.BinNo;

                        paramsToStore[28] = new SqlParameter("@Bale_no", SqlDbType.VarChar);
                        paramsToStore[28].Value = row.Bale_no;

                        paramsToStore[29] = new SqlParameter("@Iss_type", SqlDbType.VarChar);
                        paramsToStore[29].Value = row.Iss_type;


                        paramsToStore[30] = new SqlParameter("@ItemWiseRemarks", SqlDbType.VarChar);
                        paramsToStore[30].Value = row.ItemWiseRemarks;

                        paramsToStore[31] = new SqlParameter("@Rate", SqlDbType.VarChar);
                        paramsToStore[31].Value = row.Rate;

                        paramsToStore[32] = new SqlParameter("@Req_TaxInvoice", SqlDbType.VarChar);
                        paramsToStore[32].Value = Req_TaxInvoice;

                        paramsToStore[33] = new SqlParameter("@General", SqlDbType.VarChar);
                        paramsToStore[33].Value = General;

                        paramsToStore[34] = new SqlParameter("@GSTPer", SqlDbType.VarChar);
                        paramsToStore[34].Value = row.GSTPer;

                        paramsToStore[35] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                        paramsToStore[35].Value = row.HSNCode;

                        paramsToStore[36] = new SqlParameter("@SACCode", SqlDbType.VarChar);
                        paramsToStore[36].Value = row.SACCode;

                        paramsToStore[37] = new SqlParameter("@TCSPer", SqlDbType.VarChar);
                        paramsToStore[37].Value = TCSPer; 

                        paramsToStore[38] = new SqlParameter("@TCS_Value", SqlDbType.VarChar);
                        paramsToStore[38].Value = row.TCS_Value; 

                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SaveIssueChallnna_Acc", paramsToStore).ToString();
                    }
                }

                qry = "Sp_IssueLog '" + ChallanNo + "','" + CompCode + "','After','IssueAcc','" + objGen.GetUser() + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
            }
            catch
            {
            }
        }
        else
        {
            try
            {
                foreach (GridJdata row in GridJdata.ToList())
                {
                    if (row.ChallanNo != "")
                    {
                        if(ChallanNo == "")
                        {
                            ChallanNo = row.ChallanNo;
                            qry = "Sp_IssueLog '" + ChallanNo + "','" + CompCode + "','Before','IssueAcc','" + objGen.GetUser() + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                        }
                        SqlParameter[] paramsToStore = new SqlParameter[34];

                        paramsToStore[0] = new SqlParameter("@Challanno", SqlDbType.VarChar);
                        paramsToStore[0].Value = row.ChallanNo;

                        paramsToStore[1] = new SqlParameter("@ChallannDt", SqlDbType.VarChar);
                        paramsToStore[1].Value = row.ChallanDate;

                        paramsToStore[2] = new SqlParameter("@Accessory", SqlDbType.VarChar);
                        paramsToStore[2].Value = row.Accessory;

                        paramsToStore[3] = new SqlParameter("@AType", SqlDbType.VarChar);
                        paramsToStore[3].Value = row.AType;

                        paramsToStore[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                        paramsToStore[4].Value = row.Size;

                        paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                        paramsToStore[5].Value = row.Colour;

                        paramsToStore[6] = new SqlParameter("@Process", SqlDbType.VarChar);
                        paramsToStore[6].Value = row.Process;

                        paramsToStore[7] = new SqlParameter("@BalQty", SqlDbType.VarChar);
                        paramsToStore[7].Value = row.BalQty;

                        paramsToStore[8] = new SqlParameter("@TotalQty", SqlDbType.VarChar);
                        paramsToStore[8].Value = row.TotalQty;

                        paramsToStore[9] = new SqlParameter("@import", SqlDbType.VarChar);
                        paramsToStore[9].Value = row.Import;

                        paramsToStore[10] = new SqlParameter("@uom", SqlDbType.VarChar);
                        paramsToStore[10].Value = row.UOM;

                        paramsToStore[11] = new SqlParameter("@Vendor", SqlDbType.VarChar);
                        paramsToStore[11].Value = row.Vendor;

                        paramsToStore[12] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                        paramsToStore[12].Value = row.Buyer;

                        paramsToStore[13] = new SqlParameter("@Style", SqlDbType.VarChar);
                        paramsToStore[13].Value = row.Style;

                        paramsToStore[14] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                        paramsToStore[14].Value = row.Key_Number;

                        paramsToStore[15] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                        paramsToStore[15].Value = row.LoginName;

                        paramsToStore[16] = new SqlParameter("@Compname", SqlDbType.VarChar);
                        paramsToStore[16].Value = row.CompName;

                        paramsToStore[17] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        paramsToStore[17].Value = row.CompCode;

                        paramsToStore[18] = new SqlParameter("@Factory", SqlDbType.VarChar);
                        paramsToStore[18].Value = row.CompID;

                        paramsToStore[19] = new SqlParameter("@CompID", SqlDbType.VarChar);
                        paramsToStore[19].Value = row.CompID;

                        paramsToStore[20] = new SqlParameter("@Edp_number", SqlDbType.VarChar);
                        paramsToStore[20].Value = "";

                        paramsToStore[21] = new SqlParameter("@Grn_ID", SqlDbType.VarChar);
                        paramsToStore[21].Value = row.Grn_ID;

                        paramsToStore[22] = new SqlParameter("@Status", SqlDbType.VarChar);
                        paramsToStore[22].Value = row.Status;


                        paramsToStore[23] = new SqlParameter("@Tar_Buyer", SqlDbType.VarChar);
                        paramsToStore[23].Value = row.FROMBUYER;

                        paramsToStore[24] = new SqlParameter("@Tar_Style", SqlDbType.VarChar);
                        paramsToStore[24].Value = row.FROMSTYLE;

                        paramsToStore[25] = new SqlParameter("@Tar_KeyNumber", SqlDbType.VarChar);
                        paramsToStore[25].Value = row.FromKeyNo;

                        paramsToStore[26] = new SqlParameter("@Rack", SqlDbType.VarChar);
                        paramsToStore[26].Value = row.Rack;

                        paramsToStore[27] = new SqlParameter("@Bin", SqlDbType.VarChar);
                        paramsToStore[27].Value = row.BinNo;

                        paramsToStore[28] = new SqlParameter("@Bale_no", SqlDbType.VarChar);
                        paramsToStore[28].Value = row.Bale_no;

                        paramsToStore[29] = new SqlParameter("@Iss_type", SqlDbType.VarChar);
                        paramsToStore[29].Value = row.Iss_type;

                        paramsToStore[30] = new SqlParameter("@OldGRNID", SqlDbType.VarChar);
                        paramsToStore[30].Value = row.OldGRNID;

                        paramsToStore[30] = new SqlParameter("@CurrIssueId", SqlDbType.VarChar);
                        paramsToStore[30].Value = row.CurrIssueId;

                        paramsToStore[31] = new SqlParameter("@ItemWiseRemarks", SqlDbType.VarChar);
                        paramsToStore[31].Value = row.ItemWiseRemarks;

                        paramsToStore[32] = new SqlParameter("@Rate", SqlDbType.VarChar);
                        paramsToStore[32].Value = row.Rate;

                        paramsToStore[33] = new SqlParameter("@Req_TaxInvoice", SqlDbType.VarChar);
                        paramsToStore[33].Value = Req_TaxInvoice;

                      //  ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SaveIssueChallnUpdateAcc", paramsToStore).ToString();

                    }
                }

                qry = "Sp_IssueLog '" + ChallanNo + "','" + CompCode + "','After','IssueAcc','" + objGen.GetUser() + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

            }
            catch
            {
            }
        }
        return ret.ToString();
    }

    public class GridJdata
    {

        public string ChallanNo { get; set; }
        public string ChallanDate { get; set; }
        public string Accessory { get; set; }
        public string AType { get; set; }
        public string Size { get; set; }
        public string Colour { get; set; }
        public string Process { get; set; }
        public string BalQty { get; set; }
        public string TotalQty { get; set; }
        public string Import { get; set; }
        public string UOM { get; set; }
        public string Vendor { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string Key_Number { get; set; }
        public string LoginName { get; set; }
        public string CompName { get; set; }
        public string CompCode { get; set; }
        public string Factory { get; set; }
        public string CompID { get; set; }
        public string Edp_number { get; set; }
        public string Grn_ID { get; set; }
        public string Status { get; set; }

        public string FROMBUYER { get; set; }
        public string FROMSTYLE { get; set; }
        public string FromKeyNo { get; set; }
        public string Rack { get; set; }
        public string BinNo { get; set; }
        public string Bale_no { get; set; }
        public string Iss_type { get; set; }
        public string OldGRNID { get; set; }
        public string CurrIssueId { get; set; }
        public string ItemWiseRemarks { get; set; }

        public string Rate { get; set; }
        public string GSTPer { get; set; }
        public string HSNCode { get; set; }
        public string SACCode { get; set; }
        public string TCS_Value { get; set; }



    }
    #endregion
    #region Bind ChallNaNo
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDLE[] BindChallNOEdit(string compCode, string FDate, string TDate, string IssueType)
    {

        string str = "";
        DataTable dt = new DataTable();
        List<CCommonDDLE> details = new List<CCommonDDLE>();

        //  str = "OL_SPBindIssueChallanBalEdit_acc '" + compCode + "','0',1,'" + FDate + "','" + TDate + "'";
        str = "OL_SPBindIssueChallanBalEdit_acc '" + compCode + "','0',1,'" + FDate + "','" + TDate + "','" + (IssueType == "2" ? "IE" : "") + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonDDLE DDLCommonDet = new CCommonDDLE();
            DDLCommonDet.EDataId = dtrow["Value"].ToString();
            DDLCommonDet.EDatavalue = dtrow["Data"].ToString();


            details.Add(DDLCommonDet);
        }

        return details.ToArray();
    }
    public class CCommonDDLE
    {
        public string EDataId { get; set; }
        public string EDatavalue { get; set; }
    }
    #endregion
    #region Permission Check

    [WebMethod]
    public static PermisssionNameDet[] SetPermission()
    {

        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        List<PermisssionNameDet> details = new List<PermisssionNameDet>();
        PermisssionNameDet Permision = new PermisssionNameDet();
        dt = WService.GetPermissions("ISSUE Accessory", LoginName);
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = "PermissionName = 'EDIT' ";
        Permision.Edit = Dv.Count == 0 ? "0" : "1";
        Dv.RowFilter = " PermissionName = 'SPECIAL PERMISSION' ";
        Permision.SPLPermission = Dv.Count == 0 ? "0" : "1";
        details.Add(Permision);
        return details.ToArray();
    }

    public class PermisssionNameDet
    {
        public string Edit { get; set; }
        public string SPLPermission { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindGSTPer()
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "Select PerType DataId,PerType DataValue from Tax_Per where TAXTYPE='GST'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CommonClass Common = new CommonClass();
                    Common.DataId = dtrow["DataId"].ToString();
                    Common.DataValue = dtrow["Datavalue"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }
    public class CommonClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    public static string Holiday(string CDate)
    {

        string lblholidays = "";
        CommanClass commanclass = new CommanClass();
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate);
        if (holidays != "")
        {
            DataTable dtholi = commanclass.HoliDays(CDate);
            if (dtholi.Rows.Count > 0)
            {
                lblholidays = "1";
            }
            else
            {
                lblholidays = "0";
            }
        }
        return lblholidays;
    }
    #region AddDaysCheck
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string AddDaysCheck(string Dep_ID)
    {
        string DayCheck = "";
        string str = "";
        DataTable dt = new DataTable();
        str = "select AddDays from JOBCODE where code=" + Dep_ID + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return DayCheck = dt.Rows[0]["AddDays"].ToString();

    }
    #endregion


}