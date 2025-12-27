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

public partial class SampleOrder_OtherBillPassing_FabricDesign : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Compcode = string.Empty;
        string LoginName = string.Empty;
        string IPAddress = string.Empty;
        int BoughtOwn = 5;
        DropDownList DDL_Premisis = this.Master.FindControl("DDL_Premisis") as DropDownList;

        //if (DDL_Premisis.SelectedValue != Compcode && DDL_Premisis.SelectedValue != "")
        // {
        // Compcode = GetCompCode_PremisesID(DDL_Premisis.SelectedValue);
        //}
        //else if (DDL_Premisis.SelectedValue == "")
        //{
        Compcode = Session["CookieConnection"].ToString();
        //}

      //  if (Request.QueryString["BoughtOwn"] != null)
        BoughtOwn = 5;
        LoginName = Session["LoginName"].ToString();

        IPAddress = Request.UserHostAddress;
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + LoginName + "','" + IPAddress + "'," + BoughtOwn + ");", true);
    }

    #region Generate Reference No
    [WebMethod]
    public static string GenerateRefNo()
    {

        string str = String.Empty;
        string NewRefNo = String.Empty;
        str = "Select dbo.ol_GenrateSampleOrder()";
        NewRefNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return NewRefNo;

    }
    #endregion
    #region Bind All Dropdown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindDropDownControl(string BindType, string FilterValue, string Dependval)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Ol_SPBindSample_Merch_order " + BindType + ",'" + FilterValue + "','" + Dependval + "'";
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
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }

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
    #region Save Sample GridData
    [WebMethod]
    public static string SaveSampleOrder(GeneralGridJdata[] GridJdata, string Save, string BoughtOwn)
    {
        string ret = "0";

        DataTable dt = new DataTable();

        try
        {
            string RefNo = "";

            foreach (GeneralGridJdata row in GridJdata.ToList())
            {

                if (Save == "Save")
                {
                    RefNo = GenerateRefNo();
                }
                else
                    RefNo = row.RefNo;

                SqlParameter[] paramsToStore = new SqlParameter[21];

                paramsToStore[0] = new SqlParameter("@Ref_No", SqlDbType.VarChar);
                paramsToStore[0].Value = RefNo;// row.RefNo;

                paramsToStore[1] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[1].Value = row.BuyerId;

                paramsToStore[2] = new SqlParameter("@Brand", SqlDbType.VarChar);
                paramsToStore[2].Value = row.BrandId;

                paramsToStore[3] = new SqlParameter("@Desc", SqlDbType.VarChar);
                paramsToStore[3].Value = row.DescId;

                paramsToStore[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Size;

                paramsToStore[5] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                paramsToStore[5].Value = row.FabricId;

                paramsToStore[6] = new SqlParameter("@Print", SqlDbType.VarChar);
                paramsToStore[6].Value = row.PrintId;

                paramsToStore[7] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[7].Value = row.ColourId;

                paramsToStore[8] = new SqlParameter("@Quality", SqlDbType.VarChar);
                paramsToStore[8].Value = row.QualityId;

                paramsToStore[9] = new SqlParameter("@Style", SqlDbType.VarChar);
                paramsToStore[9].Value = row.Style;

                paramsToStore[10] = new SqlParameter("@PurchaseBy", SqlDbType.VarChar);
                paramsToStore[10].Value = row.PurById;

                paramsToStore[11] = new SqlParameter("@Price", SqlDbType.VarChar);
                paramsToStore[11].Value = row.Price;

                paramsToStore[12] = new SqlParameter("@Currency", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Currency;

                paramsToStore[13] = new SqlParameter("@DOP", SqlDbType.VarChar);
                paramsToStore[13].Value = row.DateOfPurchase;

                paramsToStore[14] = new SqlParameter("@UserName", SqlDbType.VarChar);
                paramsToStore[14].Value = row.LoginName;

                paramsToStore[15] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
                paramsToStore[15].Value = row.IPAddress;

                paramsToStore[16] = new SqlParameter("@Save", SqlDbType.VarChar);
                paramsToStore[16].Value = Save;

                paramsToStore[17] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[17].Value = row.CompCode;


                paramsToStore[18] = new SqlParameter("@remarks", SqlDbType.VarChar);
                paramsToStore[18].Value = row.remarks.ToUpper();

                paramsToStore[19] = new SqlParameter("@Season", SqlDbType.VarChar);
                paramsToStore[19].Value = row.Season;

                paramsToStore[20] = new SqlParameter("@BoughtOwn", SqlDbType.Int);
                paramsToStore[20].Value = BoughtOwn;

                ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPinsertSampleOrder", paramsToStore).ToString();

            }

        }
        catch
        {
        }
        return ret.ToString();

    }
    public class GeneralGridJdata
    {

        public string BuyerId { get; set; }
        public string BrandId { get; set; }
        public string FabricId { get; set; }
        public string PrintId { get; set; }
        public string ColourId { get; set; }
        public string QualityId { get; set; }
        public string DescId { get; set; }
        public string PurById { get; set; }
        public string Size { get; set; }

        public string Style { get; set; }
        public string Price { get; set; }
        public string Currency { get; set; }
        public string DateOfPurchase { get; set; }
        public string RefNo { get; set; }

        public string CompCode { get; set; }
        public string LoginName { get; set; }
        public string IPAddress { get; set; }
        public string Qty { get; set; }
        public string remarks { get; set; }
        public string Season { get; set; }
    }
    #endregion

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindSampleOrder(string Universalsearch, string BoughtOwn, string Selbuyer, string SelBrand, string SelStyle, string SelMerchant)
    {
        DataTable dt = null;
        string str = "";
        string Compcode = HttpContext.Current.Session["CookieConnection"].ToString();

        str = " Select Grn_no,Convert(varchar,Grn_dt,106) grndt,PM.NAME Vendor,Invoice_no,Convert(varchar,invoice_dt,106)  invoice_dt,Bill_Amount ";
        str += " ,case when Convert(varchar,DTTM,106) = Convert(varchar,getdate(),106) and isnull(TC,'')  ='' then 1 else 0 end Edit ";
        str += " from Receive_Bill R ";
        str += " Left join PTY_MT PM on R.Vendor = PM.Id ";
        str += " where Bill_Type = 7 and R.Web_Flag=1 and isnull(TC,'') ='' and R.CompCode ='" + Compcode + "' ";
        str += " Order by Grn_dt desc ";
        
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

    #region Bind Image
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]//string Ref_no
    public static Bind_table[] BindImage(string RefID)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";
        str = "Select * from Ol_SampleStyleImage where RefID = '" + RefID + "'  order by ID ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.Pic1 = dtrow["ID"].ToString();
            details.Add(tbl);
        }
        return details.ToArray();
    }
    #endregion


    #region Bind Table
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]//string Ref_no
    public static Bind_table[] BindDatatable(string Refno)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";


        str = "Select * from OL_TblSampleBuyerOrder where Ref_No='" + Refno + "'  order by Ref_No asc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.Ref_no = dtrow["Ref_no"].ToString();
            tbl.Pic1 = dtrow["Pic1"].ToString();
            tbl.Pic2 = dtrow["Pic2"].ToString();
            tbl.Pic3 = dtrow["Pic3"].ToString();
            tbl.Id = dtrow["Id"].ToString();
            details.Add(tbl);
        }
        return details.ToArray();
    }
    public class Bind_table
    {
        public string Ref_no { get; set; }
        public string Pic1 { get; set; }
        public string Pic2 { get; set; }
        public string Pic3 { get; set; }
        public string Id { get; set; }
    }
    #endregion

}