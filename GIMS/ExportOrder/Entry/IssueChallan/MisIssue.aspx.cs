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

public partial class ExportOrder_Entry_IssueChallan_Issue : System.Web.UI.Page
{
    #region  Load Event


    protected void Page_Load(object sender, EventArgs e)
    {

        string LoginName = string.Empty;
        string Compcode = string.Empty;
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string MatType = "A";
        string IssueType = "0";


        Compcode = Session["CookieConnection"].ToString();

        LoginName = Session["LoginName"].ToString();
        CompanyName = Session["CompanyName"].ToString();
        softUserName = Request.UserHostAddress;
        CompID = Session["CompanyID"].ToString();

        if (Request.QueryString["MatType"] != null)
            MatType = Request.QueryString["MatType"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + MatType + "','" + LoginName + "','"
            + CompanyName + "','" + softUserName + "','" + CompID + "','" + ValidDate(DateTime.Now, Compcode).ToString("dd-MMM-yyyy") + "','"
            + ValidDate(DateTime.Now.AddDays(-2), Compcode).ToString("dd-MMM-yyyy") + "');", true);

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
    public static string GenerateChallan(string CompCode, string Process, string MatType, string Party)
    {
        string str = String.Empty;
        string NewGRNNO = String.Empty;
        str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','M','','N','" + Party + "')";
        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewGRNNO;

    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CVendor[] BindVendor(string Status, string Compcode, string Type)
    {
        List<CVendor> details = new List<CVendor>();
        DataTable dt = new DataTable();
        string str = "Ol_BindVendor '" + Compcode + "','','" + Type + "'";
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

    public class CVendor
    {
        public string Id { get; set; }
        public string Vendor { get; set; }
        public string PID { get; set; }

    }
    #endregion
    #region Bind DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindMetarial(string Material)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "Select ID DataId,Accessory DataValue from Accessory where IE_Item = 2 and Accessory like '" + Material + "%' order by DataValue";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass CommonDet = new CommonClass();
            CommonDet.DataId = dtrow["DataId"].ToString();
            CommonDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommonDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindUOM(string FilterUOM)
    {

        List<CommonClass> details = new List<CommonClass>();
        DataTable dt = new DataTable();
        string str = "Select ID DataId,Units DataValue from unit where Units like '" + FilterUOM + "%' order by DataValue";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass CommonDet = new CommonClass();
            CommonDet.DataId = dtrow["DataId"].ToString();
            CommonDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommonDet);
        }

        return details.ToArray();
    }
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
    #endregion
    #region Save GridData
    [WebMethod]
    public static string SaveRecord(GridJdata[] GridJdata, string CompCode, string Vendor, string TaxtInvoice, string ChallanNO
        , string challanDate, string Status, string MatType, string LoginName, string CompName, string CompID
        , string SaveEdit, string EwayBillNo, string TCS_Per)
    {
        string ret = "0";

        try
        {

            if (SaveEdit == "Save")
            {
                ChallanNO = GenerateChallan(CompCode, "Process", "A", Vendor);
            }
            else
            {
                string str = "";
                str = " Delete from IssueA where ChallanNo='" + ChallanNO + "' and Compcode='" + CompCode + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            }

            foreach (GridJdata row in GridJdata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[22];

                paramsToStore[0] = new SqlParameter("@Challanno", SqlDbType.VarChar);
                paramsToStore[0].Value = ChallanNO;

                paramsToStore[1] = new SqlParameter("@ChallannDt", SqlDbType.VarChar);
                paramsToStore[1].Value = challanDate;

                paramsToStore[2] = new SqlParameter("@TaxtInvoice", SqlDbType.VarChar);
                paramsToStore[2].Value = TaxtInvoice;

                paramsToStore[3] = new SqlParameter("@Vendor", SqlDbType.VarChar);
                paramsToStore[3].Value = Vendor;

                paramsToStore[4] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[4].Value = CompCode;

                paramsToStore[5] = new SqlParameter("@Status", SqlDbType.VarChar);
                paramsToStore[5].Value = Status;

                paramsToStore[6] = new SqlParameter("@MetarialName", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Metarial;

                paramsToStore[7] = new SqlParameter("@MetarialId", SqlDbType.VarChar);
                paramsToStore[7].Value = row.MetarialId;

                paramsToStore[8] = new SqlParameter("@UOM", SqlDbType.VarChar);
                paramsToStore[8].Value = row.UOM;

                paramsToStore[9] = new SqlParameter("@UOMID", SqlDbType.VarChar);
                paramsToStore[9].Value = row.UOMId;

                paramsToStore[10] = new SqlParameter("@Qty", SqlDbType.Float);
                paramsToStore[10].Value = row.Qty;

                paramsToStore[11] = new SqlParameter("@Rate", SqlDbType.Float);
                paramsToStore[11].Value = row.Rate;

                paramsToStore[12] = new SqlParameter("@GSTPer", SqlDbType.Float);
                paramsToStore[12].Value = row.GSTPer;

                paramsToStore[13] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                paramsToStore[13].Value = row.HSNCode;

                paramsToStore[14] = new SqlParameter("@SACCode", SqlDbType.VarChar);
                paramsToStore[14].Value = row.SACCode;

                paramsToStore[15] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                paramsToStore[15].Value = LoginName;

                paramsToStore[16] = new SqlParameter("@Compname", SqlDbType.VarChar);
                paramsToStore[16].Value = HttpContext.Current.Request.UserHostAddress;

                paramsToStore[17] = new SqlParameter("@CompID", SqlDbType.VarChar);
                paramsToStore[17].Value = CompID;

                paramsToStore[18] = new SqlParameter("@Remark", SqlDbType.VarChar);
                paramsToStore[18].Value = row.Remark;

                paramsToStore[19] = new SqlParameter("@EwayBillNo", SqlDbType.VarChar);
                paramsToStore[19].Value = EwayBillNo;

                paramsToStore[20] = new SqlParameter("@TCS_Per", SqlDbType.VarChar);
                paramsToStore[20].Value = TCS_Per;

                paramsToStore[21] = new SqlParameter("@TCS_Value", SqlDbType.VarChar);
                paramsToStore[21].Value = row.TCS_Value;

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure
                    , "Ol_SaveIssuescrab", paramsToStore).ToString();

            }
        }
        catch
        {
        }

        return ret.ToString();
    }

    public class GridJdata
    {

        public string Metarial { get; set; }
        public string UOM { get; set; }
        public string Qty { get; set; }
        public string Rate { get; set; }
        public string GSTPer { get; set; }
        public string TotalValue { get; set; }
        public string HSNCode { get; set; }
        public string SACCode { get; set; }
        public string MetarialId { get; set; }
        public string UOMId { get; set; }
        public string Remark { get; set; }
        public string TCS_Value { get; set; }

    }

    #endregion
    #region Bind Editable challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindEditChallanNO(string FDate, string TDate, string compcode)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "Select  ChallanNO from IssueA where challandt between '" + FDate + "' and '" + TDate + "' and Compcode = '" + compcode + "' and General='M' group by ChallanNO ORder by ChallanNO desc";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CommonClass Common = new CommonClass();
                    Common.DataId = dtrow["ChallanNO"].ToString();
                    Common.DataValue = dtrow["ChallanNO"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Challanno, string Type, string CompCode)
    {
        DataTable dt = null;
        string str = "Ol_BinIssueScrab '" + Challanno + "','" + Type + "','" + CompCode + "'";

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
}