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

public partial class ExportOrder_Entry_IssueChallan_IssueChallan_Fab : System.Web.UI.Page
{

    #region  Load Event
    public static string LoginName { get; set; }
    public static string Compcode { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {

        //  string Compcode = string.Empty;
        //string LoginName = string.Empty;
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string MatType = "F";
        string IssueType = "0";
        string YarnType = "0";

        //DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;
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
        IssueType = Request.QueryString["IssueType"].ToString();

        if (Request.QueryString["YarnType"] != null)
            YarnType = Request.QueryString["YarnType"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + MatType + "','" + LoginName + "','"
            + CompanyName + "','" + softUserName + "','" + CompID + "','" + IssueType + "','" + YarnType + "','" + ValidDate(DateTime.Now, Compcode).ToString("dd-MMM-yyyy") + "','"
            + ValidDate(DateTime.Now.AddDays(-20), Compcode).ToString("dd-MMM-yyyy") + "');", true);

    }
    #endregion

    #region  Validate Date
    DateTime ValidDate(DateTime Dttime, string Compcode)
    {
        string str = " Select FChallanHoliday from PREMISES where CompCode = '" + Compcode + "'";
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
    public static string GenerateGRNNo(string CompCode, string Process, string MatType, string Party, string YarnType, string DDLStatus)
    {
        string str = String.Empty;
        string NewGRNNO = String.Empty;
        if (YarnType == "1")
            YarnType = "Y";
        else
            YarnType = "N";

        var Type = "";
        if (DDLStatus == "5")
            Type = "Y";
        //str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','','')";
        str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','" + Type + "','','" + YarnType + "'," + Party + ")";
        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewGRNNO;

    }
    #endregion
    #region Bind GST ChallanType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GSTChallanType[] BindGST_ChallanType()
    {
        List<GSTChallanType> details = new List<GSTChallanType>();
        DataTable dt = new DataTable();
        string str = "Select Challan_Type,ID from GSTChallan_Type";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            GSTChallanType GSTDet = new GSTChallanType();
            GSTDet.Id = dtrow["Challan_Type"].ToString();
            GSTDet.Challan_Type = dtrow["Challan_Type"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }

    public class GSTChallanType
    {
        public string Id { get; set; }
        public string Challan_Type { get; set; }
    }

    #endregion
    #region Bind GST Bill Head
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetGST_BillHead(string compcode, int partyid)
    {
        string str = " Select dbo.GetGST_Bill_HeadNAme('" + compcode + "'," + partyid + ")";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str;
    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CVendor[] BindVendor(string Status, string Compcode, string Type, string Vendor)
    {
        List<CVendor> details = new List<CVendor>();
        DataTable dt = new DataTable();
        string str = "Ol_BindVendor '" + Compcode + "','','" + Type + "'," + Status + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            if (((HttpContext.Current.Session["LoginName"].ToString().ToUpper() == "RAMANP".ToUpper() || HttpContext.Current.Session["LoginName"].ToString().ToUpper() == "Developer".ToUpper() || HttpContext.Current.Session["LoginName"].ToString().ToUpper() == "Dillip".ToUpper()) && dtrow["PID"].ToString() == "3061") || dtrow["PID"].ToString() != "3061")
            {
                CVendor VendorDet = new CVendor();
                VendorDet.Id = dtrow["Id"].ToString();
                VendorDet.Vendor = dtrow["Vendor"].ToString();
                VendorDet.PID = dtrow["PID"].ToString();
                details.Add(VendorDet);
            }
        }
        return details.ToArray();
    }

    //public static CVendor[] BindVendor(string Status, string Compcode)
    //{

    //    List<CVendor> details = new List<CVendor>();
    //    DataTable dt = new DataTable();
    //    string str = "OL_SPBindIssueFVendor " + Status + ",'" + Compcode + "','F'";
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

        string str = "OL_SPBindChallanNO " + Vendor + ",'" + Compcode + "'";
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
    public static CCommonDDL[] BindCommonControlDropDown(string Compcode, string FilterType, string Type, string Fabric, string Print, string Colour, string Quality, string Process
        , string GRNNo, string Style, string YarnType)
    {
        string str = "";
        DataTable dt = new DataTable();
        List<CCommonDDL> details = new List<CCommonDDL>();
        str = "OL_SPBindIssueChallanBalData '" + Compcode + "','" + Type + "','" + Fabric + "','" + Print + "','" + Colour + "','" + Quality + "','" + Process + "','" + GRNNo + "','" + Style + "'," + FilterType + ",0,'" + YarnType + "'";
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
    public static List<Dictionary<string, object>> GetBalanceData(string FilterType, string Type, string Fabric, string Print, string Colour, string Quality
        , string Process, string GRNNo, string Style, string ComCode, string Challanno, string EdtiType, string FDate, string TDate, string txtChallano, string MID, string YarnType)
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
            str = "OL_SPBindIssueChallanBalData '" + ComCode + "','" + Type + "','" + Fabric + "','" + Print + "','" + Colour + "','" + Quality + "','" + CProcess + "','"
                  + GRNNo + "','" + Style + "'," + FilterType + ",'0','" + YarnType + "'";
            //if (MID == "")
            //{
            //    str = "OL_SPBindIssueChallanBalData '" + ComCode + "','" + Type + "','" + Fabric + "','" + Print + "','" + Colour + "','" + Quality + "','" + CProcess + "','"
            //        + GRNNo + "','" + Style + "'," + FilterType + "";
            //}
            //else
            //{
            //    str = "OL_SPBindIssueChallanBalData '" + ComCode + "','" + Type + "','" + Fabric + "','" + Print + "','" + Colour + "','" + Quality + "','" + CProcess + "','"
            //           + GRNNo + "','" + Style + "'," + FilterType + "," + MID + "";
            //}
        }
        else
        {
            str = "OL_SPBindIssueChallanBalEdit '" + ComCode + "','" + Challanno + "',0,'" + FDate + "','" + TDate + "','" + YarnType + "'";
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
    public static string SavedIssueChallane(GridJdata[] GridJdata, string CompCode, string ADDEDIT, string YarnType, string TCSPer)
    {
        General objGen = new General();
        string ret = "0", ChallanNo = "", ICompcode = "", Vendor = "";
        if (ADDEDIT.Trim().ToUpper() == "ADD")
        {
            try
            {
                int i = 0;
                string Challan = "";


                string qry = " Select ISNULL(Max(TranNo),0) +1 from IssueF_Log";
                var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();

                foreach (GridJdata row in GridJdata.ToList())
                {
                    if (row.ChallanNo != "")
                    {
                        if (i == 0)//&& row.Vendor == "3061")
                        {
                            string YType = "N";
                            if (YarnType == "1")
                                YType = "Y";

                            var Type = "";
                            if (row.Status == "Debit Note")
                                Type = "Y";

                            Challan = "Select dbo.OL_GenrateIssueChallan('" + row.Process + "','" + CompCode + "','F','" + Type + "','','" + YType + "'," + row.Vendor + ")";
                            Challan = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Challan).ToString();

                            ChallanNo = Challan;
                            string str = "insert into IssueF_M(ChallanNo,CompCode) values('" + Challan + "','" + CompCode + "')";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();


                            qry = "Sp_IssueLog '" + ChallanNo + "','" + Compcode + "','Before','IssueFab','" + objGen.GetUser() + "','F','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);


                        }

                        i++;
                        SqlParameter[] paramsToStore = new SqlParameter[43];

                        paramsToStore[0] = new SqlParameter("@Challanno", SqlDbType.VarChar);
                        paramsToStore[0].Value = Challan;
                        ChallanNo = Challan;// row.ChallanNo;

                        paramsToStore[1] = new SqlParameter("@ChallannDt", SqlDbType.VarChar);
                        paramsToStore[1].Value = row.ChallanDate;

                        paramsToStore[2] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                        paramsToStore[2].Value = row.Fabric;

                        paramsToStore[3] = new SqlParameter("@Print", SqlDbType.VarChar);
                        paramsToStore[3].Value = row.Print;

                        paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
                        paramsToStore[4].Value = row.Colour;

                        paramsToStore[5] = new SqlParameter("@Quality", SqlDbType.VarChar);
                        paramsToStore[5].Value = row.Quality;

                        paramsToStore[6] = new SqlParameter("@Process", SqlDbType.VarChar);
                        paramsToStore[6].Value = row.Process;

                        paramsToStore[7] = new SqlParameter("@BalQty", SqlDbType.VarChar);
                        paramsToStore[7].Value = row.TotalQty;

                        paramsToStore[8] = new SqlParameter("@TotalQty", SqlDbType.VarChar);
                        paramsToStore[8].Value = row.TotalQty;

                        paramsToStore[9] = new SqlParameter("@import", SqlDbType.VarChar);
                        paramsToStore[9].Value = row.Import;

                        paramsToStore[10] = new SqlParameter("@uom", SqlDbType.VarChar);
                        paramsToStore[10].Value = row.UOM;

                        paramsToStore[11] = new SqlParameter("@Vendor", SqlDbType.VarChar);
                        paramsToStore[11].Value = row.Vendor;
                        Vendor = row.Vendor;
                        paramsToStore[12] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                        paramsToStore[12].Value = row.Buyer;

                        paramsToStore[13] = new SqlParameter("@Style", SqlDbType.VarChar);
                        paramsToStore[13].Value = row.Style;

                        paramsToStore[14] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                        paramsToStore[14].Value = row.Key_Number;

                        paramsToStore[15] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                        paramsToStore[15].Value = row.LoginName;

                        paramsToStore[16] = new SqlParameter("@Compname", SqlDbType.VarChar);
                        paramsToStore[16].Value = HttpContext.Current.Request.UserHostAddress;

                        paramsToStore[17] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                        paramsToStore[17].Value = row.CompCode;
                        ICompcode = row.CompCode;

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

                        paramsToStore[23] = new SqlParameter("@width", SqlDbType.VarChar);
                        paramsToStore[23].Value = row.width;

                        paramsToStore[24] = new SqlParameter("@l_size", SqlDbType.VarChar);
                        paramsToStore[24].Value = row.l_size;

                        paramsToStore[25] = new SqlParameter("@Tar_Buyer", SqlDbType.VarChar);
                        paramsToStore[25].Value = row.FROMBUYER;

                        paramsToStore[26] = new SqlParameter("@Tar_Style", SqlDbType.VarChar);
                        paramsToStore[26].Value = row.FROMSTYLE;

                        paramsToStore[27] = new SqlParameter("@Tar_KeyNumber", SqlDbType.VarChar);
                        paramsToStore[27].Value = row.FromKeyNo;

                        paramsToStore[28] = new SqlParameter("@Rack", SqlDbType.VarChar);
                        paramsToStore[28].Value = row.Rack;

                        paramsToStore[29] = new SqlParameter("@Bin", SqlDbType.VarChar);
                        paramsToStore[29].Value = row.BinNo;

                        paramsToStore[30] = new SqlParameter("@Bale_no", SqlDbType.VarChar);
                        paramsToStore[30].Value = row.Bale_no;

                        paramsToStore[31] = new SqlParameter("@Iss_type", SqlDbType.VarChar);
                        paramsToStore[31].Value = row.Iss_type;

                        paramsToStore[32] = new SqlParameter("@GST_HEADNAME", SqlDbType.VarChar);
                        paramsToStore[32].Value = row.GST_HEADNAME;

                        paramsToStore[33] = new SqlParameter("@GSTChallanValue", SqlDbType.VarChar);
                        paramsToStore[33].Value = row.GSTChallanValue;

                        paramsToStore[34] = new SqlParameter("@Rate", SqlDbType.VarChar);
                        paramsToStore[34].Value = row.Rate;

                        paramsToStore[35] = new SqlParameter("@Remark", SqlDbType.VarChar);
                        paramsToStore[35].Value = row.Remark;

                        paramsToStore[36] = new SqlParameter("@GSTPer", SqlDbType.VarChar);
                        paramsToStore[36].Value = row.GSTPer;

                        paramsToStore[37] = new SqlParameter("@TotalValue", SqlDbType.VarChar);
                        paramsToStore[37].Value = row.TotalValue;

                        paramsToStore[38] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                        paramsToStore[38].Value = row.HSNCode;

                        paramsToStore[39] = new SqlParameter("@SACCode", SqlDbType.VarChar);
                        paramsToStore[39].Value = row.SACCode;

                        paramsToStore[40] = new SqlParameter("@YarnType", SqlDbType.VarChar);
                        paramsToStore[40].Value = YarnType;

                        paramsToStore[41] = new SqlParameter("@TCSPer", SqlDbType.Float);
                        paramsToStore[41].Value = TCSPer;

                        paramsToStore[42] = new SqlParameter("@TCS_Value", SqlDbType.Float);
                        paramsToStore[42].Value = (row.TCS_Value == "" ? "0" : row.TCS_Value);

                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SaveIssueChallnna", paramsToStore).ToString();
                    }
                }

                qry = "Sp_IssueLog '" + ChallanNo + "','" + Compcode + "','After','IssueFab','" + objGen.GetUser() + "','F','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);


                if (Vendor == "9041")
                {
                    int Fabric = 3;
                    if (YarnType == "1")
                    {
                        Fabric = 2646;
                    }
                    string str = "insert into Grn_Fab(Grn_no,Vendor,Challanno,Challandt,Fabric,[PRINT],Colour,quality,Recvd_qty,Grn_dt,Order_Type,Buyer,Style,Key_Number,Process, ";
                    str += " width,rate,uom,remark,Import,GENERAL,Company,factory,Usernm,DTTM,username, ";
                    str += " compname,CompCode,Entry_dt ,grn_Status,Yarn_Flag,Web_flag) ";
                    str += " Select dbo.ol_GenrateGRN_No('Assorted',CompCode,'F','',Vendor,ChallanDt),Vendor,Challanno,ChallanDt," + Fabric + ",0,0,0,sum(Qty_issue),Convert(varchar(20),Challandt,106) ";
                    str += "    ,'Ge',246,322,'1111111111','Assorted' ";
                    str += "    ,0,0,UOM,'',2,'G',company,factory,username,GETDATE(),username,compname,CompCode,GETDATE(),'AssortedAssorted'," + YarnType + ",1   ";
                    str += "  from IssueF where Challanno = '" + ChallanNo + "' ";
                    str += "  Group by Vendor,Challanno,ChallanDt,UOM,company,factory,username,username,compname,CompCode ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                }
                if (Vendor == "3061" || ICompcode == "RC18/2")
                {
                    string str = "Sp_Genrate_AutoGRN '" + ChallanNo + "','" + ICompcode + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                }
            }
            catch (Exception e)
            {
                ChallanNo = e.Message;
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
                        ChallanNo = row.ChallanNo;
                        SqlParameter[] paramsToStore = new SqlParameter[41];

                        paramsToStore[0] = new SqlParameter("@Challanno", SqlDbType.VarChar);
                        paramsToStore[0].Value = row.ChallanNo;

                        paramsToStore[1] = new SqlParameter("@ChallannDt", SqlDbType.VarChar);
                        paramsToStore[1].Value = row.ChallanDate;

                        paramsToStore[2] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                        paramsToStore[2].Value = row.Fabric;

                        paramsToStore[3] = new SqlParameter("@Print", SqlDbType.VarChar);
                        paramsToStore[3].Value = row.Print;

                        paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
                        paramsToStore[4].Value = row.Colour;

                        paramsToStore[5] = new SqlParameter("@Quality", SqlDbType.VarChar);
                        paramsToStore[5].Value = row.Quality;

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
                        paramsToStore[16].Value = HttpContext.Current.Request.UserHostAddress;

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

                        paramsToStore[23] = new SqlParameter("@width", SqlDbType.VarChar);
                        paramsToStore[23].Value = row.width;

                        paramsToStore[24] = new SqlParameter("@l_size", SqlDbType.VarChar);
                        paramsToStore[24].Value = row.l_size;

                        paramsToStore[25] = new SqlParameter("@Tar_Buyer", SqlDbType.VarChar);
                        paramsToStore[25].Value = row.FROMBUYER;

                        paramsToStore[26] = new SqlParameter("@Tar_Style", SqlDbType.VarChar);
                        paramsToStore[26].Value = row.FROMSTYLE;

                        paramsToStore[27] = new SqlParameter("@Tar_KeyNumber", SqlDbType.VarChar);
                        paramsToStore[27].Value = row.FromKeyNo;

                        paramsToStore[28] = new SqlParameter("@Rack", SqlDbType.VarChar);
                        paramsToStore[28].Value = row.Rack;

                        paramsToStore[29] = new SqlParameter("@Bin", SqlDbType.VarChar);
                        paramsToStore[29].Value = row.BinNo;

                        paramsToStore[30] = new SqlParameter("@Bale_no", SqlDbType.VarChar);
                        paramsToStore[30].Value = row.Bale_no;

                        paramsToStore[31] = new SqlParameter("@Iss_type", SqlDbType.VarChar);
                        paramsToStore[31].Value = row.Iss_type;

                        paramsToStore[32] = new SqlParameter("@GSTPer", SqlDbType.VarChar);
                        paramsToStore[32].Value = row.GSTPer;

                        paramsToStore[33] = new SqlParameter("@TotalValue", SqlDbType.VarChar);
                        paramsToStore[33].Value = row.TotalValue;

                        paramsToStore[34] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                        paramsToStore[34].Value = row.HSNCode;

                        paramsToStore[35] = new SqlParameter("@SACCode", SqlDbType.VarChar);
                        paramsToStore[35].Value = row.SACCode;

                        paramsToStore[36] = new SqlParameter("@Rate", SqlDbType.VarChar);
                        paramsToStore[36].Value = row.Rate;

                        paramsToStore[37] = new SqlParameter("@GST_HEADNAME", SqlDbType.VarChar);
                        paramsToStore[37].Value = row.GST_HEADNAME;

                        paramsToStore[38] = new SqlParameter("@GSTChallanValue", SqlDbType.VarChar);
                        paramsToStore[38].Value = row.GSTChallanValue;

                        paramsToStore[39] = new SqlParameter("@TCSPer", SqlDbType.Float);
                        paramsToStore[39].Value = TCSPer;

                        paramsToStore[40] = new SqlParameter("@TCS_Value", SqlDbType.Float);
                        paramsToStore[40].Value = row.TCS_Value;


                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SaveIssueChallnUpdate", paramsToStore).ToString();
                    }
                }


            }
            catch(Exception e)
            {
                ChallanNo = e.Message;
            }
        }
        return ChallanNo.ToString();
    }

    public class GridJdata
    {

        public string ChallanNo { get; set; }
        public string ChallanDate { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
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
        public string width { get; set; }
        public string l_size { get; set; }

        public string FROMBUYER { get; set; }
        public string FROMSTYLE { get; set; }
        public string FromKeyNo { get; set; }
        public string Rack { get; set; }
        public string BinNo { get; set; }
        public string Bale_no { get; set; }
        public string Iss_type { get; set; }
        public string OldGRNID { get; set; }

        public string GST_HEADNAME { get; set; }
        public string GSTChallanValue { get; set; }
        public string Rate { get; set; }
        public string Remark { get; set; }

        public string GSTPer { get; set; }
        public string TotalValue { get; set; }
        public string HSNCode { get; set; }
        public string SACCode { get; set; }
        public string TCS_Value { get; set; }
    }

    #endregion
    #region Bind ChallNaNo
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDLE[] BindChallNOEdit(string compCode, string FDate, string TDate, string YarnType)
    {
        string str = "";
        DataTable dt = new DataTable();
        List<CCommonDDLE> details = new List<CCommonDDLE>();

        str = "OL_SPBindIssueChallanBalEdit '" + compCode + "','0',1,'" + FDate + "','" + TDate + "','" + YarnType + "'";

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
        dt = WService.GetPermissions("ISSUE FABRIC", LoginName);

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
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";


        //if (Compcode == "" || Compcode == null || LoginName == null || LoginName == "")
        //{
        //    retVal = "0";
        //}
        //else 
        if (HttpContext.Current.Session.Count == 0)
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
    #region Bind GST %
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindGSTPer()
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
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

}