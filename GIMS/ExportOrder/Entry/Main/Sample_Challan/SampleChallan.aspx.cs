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

public partial class ExportOrder_Entry_Main_SampleChallan : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string Compcode = string.Empty;
        string LoginName = string.Empty;
        string CompanyName = string.Empty;
        string softUserName = string.Empty;
        string CompID = string.Empty;
        string Factory = string.Empty;
        string ChallanDate = string.Empty;


        string str = "Select top 1 convert(varchar(20),DDate, 106)  CDate from DaysList";
        str += " where Holiday=0  and DDate<=GETDATE() order by DDate desc";
        ChallanDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        Compcode = Session["CookieConnection"].ToString();
        LoginName = Session["LoginName"].ToString();
        CompanyName = System.Environment.MachineName + "-" + Request.UserHostAddress;
        softUserName = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString().Substring(11, System.Security.Principal.WindowsIdentity.GetCurrent().Name.Length - 11);
        CompID = Session["CompanyID"].ToString();


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + LoginName + "','" + CompanyName + "','" + softUserName + "','" + CompID + "','" + Factory + "','" + ChallanDate + "');", true);

    }

    #region Generate GRN NO
    [WebMethod]
    public static string GenerateSampleChallan(string CompCode, string Party)
    {

        string str = String.Empty;
        string NewChallan = String.Empty;
        str = "Select dbo.[OL_GenerateSampleChallan]('" + CompCode + "'," + Party + ",'Order')";
        NewChallan = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewChallan;

    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindEditableMainGrid(string Challan_no, string Compcode)
    {
        DataTable dt = null;
        string str = "OL_SPBindEditSampleChallan 2,'" + Compcode + "','" + Challan_no + "'";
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
    #region Bind All Dropdown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindCommonDownControl(string BindType, string FilterValue, string Dependval)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Ol_SPBindSampleOrderDropDown " + BindType + ",'" + FilterValue + "','" + Dependval + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            DropDownDet.Title = dtrow["title"].ToString();
            details.Add(DropDownDet);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Title { get; set; }

    }
    #endregion
    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Grddata[] GridMaindata, string ChallanNo, string ChallanDate, string Vendor, string Compcode, string Company,
        string Factory, string Username, string Compname, string Status, string softUserName, string mode)
    {
        string ret = "0";

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                if (mode == "0")
                {
                    ChallanNo = GenerateSampleChallan(Compcode, Vendor);
                }
                else
                {
                    string str = "";
                    str = " if exists(Select * from SampleOrderChallan  where ChallanNo='" + ChallanNo + "' and CompCode='" + Compcode + "')";
                    str += " Delete from SampleOrderChallan where ChallanNo='" + ChallanNo + "' and CompCode='" + Compcode + "'";
                    ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                }

                int ccnt = 0;
                foreach (Grddata row in GridMaindata.ToList())
                {

                    if (Vendor != "0" && Vendor != "" && row.BuyerId != "0" && row.BuyerId != "" && row.StyleId != "0" && row.StyleId != ""
                        && row.Key_Number != "0" && row.Key_Number != "" && row.SamplingTypeID != "0" && row.SamplingTypeID != ""
                        && row.Qty != "0" && row.Qty != "" && row.Rate != "")
                    {
                        SqlParameter[] paramsToStore = new SqlParameter[23];

                        paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                        paramsToStore[0].Value = Compcode;

                        paramsToStore[1] = new SqlParameter("@ChallanType", SqlDbType.NVarChar);
                        paramsToStore[1].Value = "C";

                        paramsToStore[2] = new SqlParameter("@ChallanNo", SqlDbType.NVarChar);
                        paramsToStore[2].Value = ChallanNo;

                        paramsToStore[3] = new SqlParameter("@ChallanDt", SqlDbType.NVarChar);
                        paramsToStore[3].Value = ChallanDate;

                        paramsToStore[4] = new SqlParameter("@Vendor", SqlDbType.NVarChar);
                        paramsToStore[4].Value = Vendor;

                        paramsToStore[5] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
                        paramsToStore[5].Value = row.BuyerId;

                        paramsToStore[6] = new SqlParameter("@Style", SqlDbType.NVarChar);
                        paramsToStore[6].Value = row.StyleId;

                        paramsToStore[7] = new SqlParameter("@Key_number", SqlDbType.NVarChar);
                        paramsToStore[7].Value = row.Key_Number;

                        paramsToStore[8] = new SqlParameter("@Sampling_Type", SqlDbType.NVarChar);
                        paramsToStore[8].Value = row.SamplingTypeID;

                        paramsToStore[9] = new SqlParameter("@Merchant", SqlDbType.NVarChar);
                        paramsToStore[9].Value = row.MerchantId;

                        paramsToStore[10] = new SqlParameter("@Type", SqlDbType.NVarChar);
                        paramsToStore[10].Value = row.Type;

                        paramsToStore[11] = new SqlParameter("@Fab_Acc", SqlDbType.NVarChar);
                        paramsToStore[11].Value = row.FabAccId;

                        paramsToStore[12] = new SqlParameter("@Sample_Desc", SqlDbType.NVarChar);
                        paramsToStore[12].Value = row.Item;

                        paramsToStore[13] = new SqlParameter("@Colour", SqlDbType.NVarChar);
                        paramsToStore[13].Value = row.ColourId;

                        paramsToStore[14] = new SqlParameter("@Qty", SqlDbType.NVarChar);
                        paramsToStore[14].Value = row.Qty;

                        paramsToStore[15] = new SqlParameter("@UOM", SqlDbType.NVarChar);
                        paramsToStore[15].Value = row.UOMID;

                        paramsToStore[16] = new SqlParameter("@Rate", SqlDbType.NVarChar);
                        paramsToStore[16].Value = row.Rate;

                        paramsToStore[17] = new SqlParameter("@Remarks", SqlDbType.NVarChar);
                        paramsToStore[17].Value = row.Remarks;

                        paramsToStore[18] = new SqlParameter("@CUserName", SqlDbType.NVarChar);
                        paramsToStore[18].Value = Username;

                        paramsToStore[19] = new SqlParameter("@SUserName", SqlDbType.NVarChar);
                        paramsToStore[19].Value = softUserName;

                        paramsToStore[20] = new SqlParameter("@CompName", SqlDbType.NVarChar);
                        paramsToStore[20].Value = Compname;

                        paramsToStore[21] = new SqlParameter("@Company", SqlDbType.NVarChar);
                        paramsToStore[21].Value = Company;

                        paramsToStore[22] = new SqlParameter("@Status", SqlDbType.NVarChar);
                        paramsToStore[22].Value = Status;

                        ret = SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "OL_SPSaveSampleChallan", paramsToStore).ToString();

                    }
                    else
                    {
                        ccnt = 1;
                        trans.Rollback();
                        ChallanNo = "0";
                        break;
                    }
                }
                if (ccnt != 1)
                {
                    trans.Commit();
                }
            }
            catch
            {
                ChallanNo = "0";
                trans.Rollback();
            }
        }
        return ChallanNo.ToString();

    }
    public class Grddata
    {
        public string CompCode { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string Key_Number { get; set; }
        public string SamplingType { get; set; }
        public string Merchant { get; set; }
        public string Type { get; set; }
        public string Item { get; set; }
        public string Colour { get; set; }
        public string Qty { get; set; }
        public string UOM { get; set; }
        public string Rate { get; set; }
        public string Remarks { get; set; }
        public string BuyerId { get; set; }
        public string StyleId { get; set; }
        public string MerchantId { get; set; }
        public string UOMID { get; set; }
        public string SamplingTypeID { get; set; }
        public string FabAccId { get; set; }
        public string ColourId { get; set; }


    }
    #endregion
    #region Bind All Dropdown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindEditableCommonDownControl(string BindType, string Compcode, string Challan_no, string Dependval)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindEditSampleChallan " + BindType + ",'" + Compcode + "','" + Challan_no + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();

            details.Add(DropDownDet);
        }

        return details.ToArray();
    }

    #endregion
    #region Bind Editable  Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindEditableGrid(string Challan_no, string Compcode)
    {
        DataTable dt = null;
        string str = "OL_SPBindEditSampleChallan 1,'" + Compcode + "','" + Challan_no + "'";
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

    #region Lock Check
    [WebMethod]
    public static string CheckChallan(string ChallanNo)
    {
        string str = String.Empty;
        string LockStatus = String.Empty;
        str = "Select top 1 [Lock] from Vw_Sample_Challan   where ChallanNo =  '" + ChallanNo + "'";
        LockStatus = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return LockStatus;

    }
    #endregion

}