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

public partial class ExportOrder_Entry_IssueChallan_Default : System.Web.UI.Page
{

    #region  Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

        string Compcode = string.Empty;
        string LoginName = string.Empty;
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string MatType = "F";
        string IssueType = "0";
        DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;
        //if (DDL_Premisis.SelectedValue != Compcode && DDL_Premisis.SelectedValue != "")
        //{
        //    Compcode = GetCompCode_PremisesID(DDL_Premisis.SelectedValue);
        //}
        //else if (DDL_Premisis.SelectedValue == "")
        //{
            Compcode = Session["CookieConnection"].ToString();
        //}
        LoginName = Session["LoginName"].ToString();
        CompanyName = Session["CompanyName"].ToString();
        softUserName = Request.UserHostAddress;
        CompID = Session["CompanyID"].ToString();
        IssueType = Request.QueryString["IssueType"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + MatType + "','" + LoginName + "','" + CompanyName + "','" + softUserName + "','" + CompID + "','" + IssueType + "');", true);
    }
    #endregion
    #region Generate Challan No
    [WebMethod]
    public static string GenerateGRNNo(string CompCode, string Process, string MatType, string Party)
    {

        string str = String.Empty;
        string NewGRNNO = String.Empty;
        str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','','','N'," + Party + ")";
        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewGRNNO;

    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CVendor[] BindVendor(string Status, string Compcode)
    {

        List<CVendor> details = new List<CVendor>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindGRNVendor " + Status + ",'" + Compcode + "','A'";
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
        str = "OL_SPBindIssueChallanBalDataAdd ''," + Type + ",'0','0','0','0','0','','',0,'" + GRnID + "'";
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
    public static CCommonDDL[] BindCommonControlDropDown(string FilterType, string Type, string Fabric, string Print, string Colour, string Quality, string Process
        , string GRNNo, string Style)
    {

        string str = "";
        DataTable dt = new DataTable();
        List<CCommonDDL> details = new List<CCommonDDL>();
        str = "OL_SPBindIssueChallanBalData '','" + Type + "','" + Fabric + "','" + Print + "','" + Colour + "','" + Quality + "','" + Process + "','" + GRNNo + "','" + Style + "'," + FilterType + "";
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
        , string Process, string GRNNo, string Style, string ComCode, string Challanno, string EdtiType)
    {
        DataTable dt = null;
        string str = "";
        if (EdtiType == "1")
        {
            str = "OL_SPBindIssueChallanBalData '" + ComCode + "','" + Type + "','" + Fabric + "','" + Print + "','" + Colour + "','" + Quality + "','" + Process + "','"
                + GRNNo + "','" + Style + "'," + FilterType + "";
        }
        else
        {
            str = "OL_SPBindIssueChallanBalEdit '" + ComCode + "','" + Challanno + "',0";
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
    public static string SavedIssueChallane(GridJdata[] GridJdata, string CompCode, string ADDEDIT)
    {
        string ret = "0";
        if (ADDEDIT.Trim().ToUpper() == "ADD")
        {
            try
            {
                foreach (GridJdata row in GridJdata.ToList())
                {
                    SqlParameter[] paramsToStore = new SqlParameter[32];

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



                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SaveIssueChallnna", paramsToStore).ToString();

                }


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
                    SqlParameter[] paramsToStore = new SqlParameter[33];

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

                    paramsToStore[32] = new SqlParameter("@OldGRNID", SqlDbType.VarChar);
                    paramsToStore[32].Value = row.OldGRNID;


                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SaveIssueChallnUpdate", paramsToStore).ToString();

                }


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
    }

    #endregion
    #region Bind Common DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonDDLE[] BindChallNOEdit(string compCode)
    {

        string str = "";
        DataTable dt = new DataTable();
        List<CCommonDDLE> details = new List<CCommonDDLE>();

        str = "OL_SPBindIssueChallanBalEdit '" + compCode + "','0',1";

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

}