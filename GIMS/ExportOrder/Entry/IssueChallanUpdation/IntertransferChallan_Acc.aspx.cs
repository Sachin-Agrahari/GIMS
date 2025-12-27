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

public partial class ExportOrder_Entry_IssueChallan_IntertransferChallan_Acc : System.Web.UI.Page
{
    #region LoadEvent
    public void VirtualPath()
    {
        string ppt = Request.Url.Authority;
        Session["RedirectURL"] = Request.Url.AbsoluteUri.ToString();
        Response.Redirect("../../../LoginRedirect.aspx");
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        string Accessory = string.Empty;
        string Type = string.Empty;
        string Size = string.Empty;
        string Color = string.Empty;
        string KeyNumber = string.Empty;
        string Style = string.Empty;
        string Rack = string.Empty;
        string Bin = string.Empty;
        string Width = string.Empty;
        string Qty = string.Empty;
        string Process = string.Empty;
        string StyleNo = string.Empty;
        string Item = string.Empty;
        string Buyername = string.Empty;
        string UOM = string.Empty;
        string Import = string.Empty;

        if (Session["LoginName"] == null)
        {
            VirtualPath();
        }
        if (Request.QueryString["Accessory"] != null)
        {
            Accessory = Request.QueryString["Accessory"].ToString();
        }
        if (Request.QueryString["Type"] != null)
        {
            Type = Request.QueryString["Type"].ToString();
        }
        if (Request.QueryString["Size"] != null)
        {
            Size = Request.QueryString["Size"].ToString();
        }
        if (Request.QueryString["Color"] != null)
        {
            Color = Request.QueryString["Color"].ToString();
        }
        if (Request.QueryString["KeyNumber"] != null)
        {
            KeyNumber = Request.QueryString["KeyNumber"].ToString();
        }
        if (Request.QueryString["Style"] != null)
        {
            Style = Request.QueryString["Style"].ToString();
        }
        if (Request.QueryString["Rack"] != null)
        {
            Rack = Request.QueryString["Rack"].ToString();
        }
        if (Request.QueryString["Bin"] != null)
        {
            Bin = Request.QueryString["Bin"].ToString();
        }
        if (Request.QueryString["Width"] != null)
        {
            Width = Request.QueryString["Width"].ToString();
        }
        if (Request.QueryString["Qty"] != null)
        {
            Qty = Request.QueryString["Qty"].ToString();
        }
        if (Request.QueryString["Process"] != null)
        {
            Process = Request.QueryString["Process"].ToString();
        }
        if (Request.QueryString["StyleNO"] != null)
        {
            StyleNo = Request.QueryString["StyleNO"].ToString();
        }
        if (Request.QueryString["Item"] != null)
        {
            Item = Request.QueryString["Item"].ToString();
        }
        if (Request.QueryString["Buyername"] != null)
        {
            Buyername = Request.QueryString["Buyername"].ToString();
        }
        if (Request.QueryString["UOM"] != null)
        {
            UOM = Request.QueryString["UOM"].ToString();
        }
        if (Request.QueryString["Import"] != null)
        {
            Import = Request.QueryString["Import"].ToString();
        }
        string LoginName = Session["LoginName"].ToString();
        string ComPcode = Session["CookieConnection"].ToString();
        string CompanyName = Session["CompanyName"].ToString();
        string CompanyID = Session["CompanyID"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Accessory + "','" + Type + "','" + Size + "','" + Color + "','" + KeyNumber
            + "','" + Style + "','" + Rack + "','" + Bin + "','" + Width + "','" + Qty + "','" + LoginName + "','" + ComPcode + "','"
            + CompanyName + "','" + CompanyID + "','" + Process + "','" + Item + "','" + StyleNo + "','" + Buyername + "','" + UOM + "','" + Import + "');", true);
    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CVendor[] BindVendor()
    {

        List<CVendor> details = new List<CVendor>();
        DataTable dt = new DataTable();

        string str = "Select P.ID,P.NAME Vendor from PTY_MT P  where isnull(P.UnitInHouse,0)=1 and isnull(UnitInterTransfer,0)=1 and [TYPE]<> 'NOT IN USE' order by  P.NAME ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CVendor VendorDet = new CVendor();
            VendorDet.Id = dtrow["Id"].ToString();
            VendorDet.Vendor = dtrow["Vendor"].ToString();
            details.Add(VendorDet);
        }
        return details.ToArray();
    }
    public class CVendor
    {
        public string Id { get; set; }
        public string Vendor { get; set; }

    }
    #endregion
    #region Bind Reqno
    [WebMethod]
    public static List<Dictionary<string, object>> BindReqNO(string CompCode, string Vendor, string Fabric, string Print, string Colour, string Quality)
    {
        DataTable dt = new DataTable();
        string str = "SP_BindReq_NO'" + CompCode + "'," + Fabric + " ," + Print + "," + Colour + "," + Quality + "";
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
    public class CReqNo
    {
        public string Req_no { get; set; }
    }
    #endregion
    #region SaveChallan
    [WebMethod]
    public static string SaveChallan(GridJdata[] GridJdata, string Cart)
    {
        string ret = "1";
        DataTable dt = new DataTable();

        try
        {
            foreach (GridJdata row in GridJdata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[23];

                paramsToStore[0] = new SqlParameter("@Key_number", SqlDbType.NVarChar);
                paramsToStore[0].Value = row.KeyNumber;

                paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                paramsToStore[1].Value = row.Style;

                paramsToStore[2] = new SqlParameter("@MatId", SqlDbType.VarChar);
                paramsToStore[2].Value = row.Fabric == "" ? "0" : row.Fabric;

                paramsToStore[3] = new SqlParameter("@Type", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Print == "" ? "0" : row.Print;

                paramsToStore[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Colour == "" ? "0" : row.Colour;

                paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[5].Value = row.Quality == "" ? "0" : row.Quality;

                paramsToStore[6] = new SqlParameter("@Rack", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Rack;

                paramsToStore[7] = new SqlParameter("@Bin", SqlDbType.VarChar);
                paramsToStore[7].Value = row.Bin;

                paramsToStore[8] = new SqlParameter("@Party", SqlDbType.VarChar);
                paramsToStore[8].Value = row.Party == "" ? "0" : row.Party;

                paramsToStore[9] = new SqlParameter("@ReQNos", SqlDbType.VarChar);
                paramsToStore[9].Value = row.AllreqNo;

                paramsToStore[10] = new SqlParameter("@ChallanQty", SqlDbType.Int);
                paramsToStore[10].Value = int.Parse(row.ChallanQty == "" ? "0" : row.ChallanQty);

                paramsToStore[11] = new SqlParameter("@Mattype", SqlDbType.VarChar);
                paramsToStore[11].Value = "A";

                paramsToStore[12] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                paramsToStore[12].Value = "RCACCSTR";// row.CompId;

                paramsToStore[13] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[13].Value = row.Process;

                paramsToStore[14] = new SqlParameter("@company", SqlDbType.VarChar);
                paramsToStore[14].Value = row.CompanyName;

                paramsToStore[15] = new SqlParameter("@factory", SqlDbType.VarChar);
                paramsToStore[15].Value = row.CompanyID;

                paramsToStore[16] = new SqlParameter("@username", SqlDbType.NVarChar);
                paramsToStore[16].Value = row.LoginName;

                paramsToStore[17] = new SqlParameter("@compname", SqlDbType.NVarChar);
                paramsToStore[17].Value = HttpContext.Current.Request.UserHostAddress;

                paramsToStore[18] = new SqlParameter("@UOM", SqlDbType.NVarChar);
                paramsToStore[18].Value = row.UOM;

                paramsToStore[19] = new SqlParameter("@Import", SqlDbType.NVarChar);
                paramsToStore[19].Value = row.Import;

                paramsToStore[20] = new SqlParameter("@Coureir", SqlDbType.NVarChar);
                paramsToStore[20].Value = row.CoureirType;

                paramsToStore[21] = new SqlParameter("@Remark", SqlDbType.NVarChar);
                paramsToStore[21].Value = row.Remark;

                paramsToStore[22] = new SqlParameter("@Cart", SqlDbType.Int);
                paramsToStore[22].Value = Cart;

                if (row.Style != "0" && row.KeyNumber != "")
                {
                    ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "InterTranferWithOutReq_no_Acc", paramsToStore).ToString();
                }
                else
                {
                    ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLCreateInterTransferChallan_Acc", paramsToStore).ToString();
                }
            }
        }
        catch
        {
        }
        return ret;
    }
    public class GridJdata
    {

        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string KeyNumber { get; set; }
        public string Style { get; set; }
        public string Rack { get; set; }
        public string Bin { get; set; }
        public string Width { get; set; }
        public string Qty { get; set; }
        public string AllreqNo { get; set; }
        public string Party { get; set; }
        public string ChallanQty { get; set; }
        public string Process { get; set; }
        public string CompId { get; set; }
        public string LoginName { get; set; }
        public string CompanyName { get; set; }
        public string CompanyID { get; set; }
        public string UOM { get; set; }
        public string Import { get; set; }
        public string CoureirType { get; set; }
        public string Remark { get; set; }


    }
    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetPremisesID(string CompCode)
    {

        DataTable dt = new DataTable();
        string str = "Select P.Id From Pty_mt p Inner Join Premises Pm On P.Premises = pm.ID Where Pm.CompCode ='" + CompCode + "' And Type <> 'NOT IN USE' And p.UnitInterTransfer = 1 ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt.Rows[0]["Id"].ToString();

    }


    #endregion
    [WebMethod]
    public static string FinalSaveChallan(GridJdata[] GridJdata, string Cart)
    {
        string ret = "";
        DataTable dt = new DataTable();


        try
        {
            foreach (GridJdata row in GridJdata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[23];

                paramsToStore[0] = new SqlParameter("@Key_number", SqlDbType.NVarChar);
                paramsToStore[0].Value = row.KeyNumber;

                paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                paramsToStore[1].Value = row.Style;

                paramsToStore[2] = new SqlParameter("@MatId", SqlDbType.VarChar);
                paramsToStore[2].Value = row.Fabric == "" ? "0" : row.Fabric;

                paramsToStore[3] = new SqlParameter("@Type", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Print == "" ? "0" : row.Print;

                paramsToStore[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Colour == "" ? "0" : row.Colour;

                paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[5].Value = row.Quality == "" ? "0" : row.Quality;

                paramsToStore[6] = new SqlParameter("@Rack", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Rack;

                paramsToStore[7] = new SqlParameter("@Bin", SqlDbType.VarChar);
                paramsToStore[7].Value = row.Bin;

                paramsToStore[8] = new SqlParameter("@Party", SqlDbType.VarChar);
                paramsToStore[8].Value = row.Party == "" ? "0" : row.Party;

                paramsToStore[9] = new SqlParameter("@ReQNos", SqlDbType.VarChar);
                paramsToStore[9].Value = row.AllreqNo;

                paramsToStore[10] = new SqlParameter("@ChallanQty", SqlDbType.Int);
                paramsToStore[10].Value = int.Parse(row.ChallanQty == "" ? "0" : row.ChallanQty);

                paramsToStore[11] = new SqlParameter("@Mattype", SqlDbType.VarChar);
                paramsToStore[11].Value = "F";

                paramsToStore[12] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                paramsToStore[12].Value = "RCMAN25";// row.CompId;

                paramsToStore[13] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[13].Value = row.Process;

                paramsToStore[14] = new SqlParameter("@company", SqlDbType.VarChar);
                paramsToStore[14].Value = row.CompanyName;

                paramsToStore[15] = new SqlParameter("@factory", SqlDbType.VarChar);
                paramsToStore[15].Value = row.CompanyID;

                paramsToStore[16] = new SqlParameter("@username", SqlDbType.NVarChar);
                paramsToStore[16].Value = row.LoginName;

                paramsToStore[17] = new SqlParameter("@compname", SqlDbType.NVarChar);
                paramsToStore[17].Value = HttpContext.Current.Request.UserHostAddress;

                paramsToStore[18] = new SqlParameter("@UOM", SqlDbType.NVarChar);
                paramsToStore[18].Value = row.UOM;

                paramsToStore[19] = new SqlParameter("@Import", SqlDbType.NVarChar);
                paramsToStore[19].Value = row.Import;

                paramsToStore[20] = new SqlParameter("@Coureir", SqlDbType.NVarChar);
                paramsToStore[20].Value = row.CoureirType;

                paramsToStore[21] = new SqlParameter("@Remark", SqlDbType.NVarChar);
                paramsToStore[21].Value = row.Remark;

                paramsToStore[22] = new SqlParameter("@Cart", SqlDbType.Int);
                paramsToStore[22].Value = Cart;

                if (row.Style != "0" && row.KeyNumber != "")
                {
                    ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "InterTranferWithOutReq_no_Acc", paramsToStore).ToString();
                }
                else
                {
                    ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLCreateInterTransferChallan_Acc", paramsToStore).ToString();

                }
            }
        }
        catch
        {
        }
        return ret;
    }
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]//string Print,string Colour,string Quality,string Process,string Width,string Import,string UOM
    public static string GetIssueBalanceWithCart(string Key_Number, string Style, string Accessory, string Type, string Size, string Colour, string Process,  string Import, string UOM)
    {

        DataTable dt = new DataTable();
        string str = "Select isnull(Sum(QTY_ISSUE),0) CartQty from CartissueA where  Accessory='" + Accessory + "' and [Type]='" + Type + "'and Size='" + Size + "' and Colour='" + Colour + "' and style='" + Style + "' and Key_number='" + Key_Number + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt.Rows[0]["CartQty"].ToString();

    }


    #endregion
    #region Get Pending Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPendingChallan[] GetPendingChallan()
    {

        List<CPendingChallan> details = new List<CPendingChallan>();


        string CurrentIpAddess = HttpContext.Current.Request.UserHostAddress;//"192.168.41.22";// 
        string str = "Ol_SPGetCartIssueDetail_Acc '" + CurrentIpAddess + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CPendingChallan Pobj = new CPendingChallan();
            Pobj.Item = dtrow["Item"].ToString();
            Pobj.Qty = dtrow["QTY_ISSUE"].ToString();
            Pobj.FabricID = dtrow["FabricID"].ToString();
            Pobj.PRINTID = dtrow["PrintID"].ToString();
            Pobj.COLOURID = dtrow["ColourId"].ToString();
            Pobj.QualityID = dtrow["QualityId"].ToString();
            Pobj.Process = dtrow["Process"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();

    }

    public class CPendingChallan
    {
        public string Item { get; set; }
        public string Qty { get; set; }
        public string FabricID { get; set; }
        public string PRINTID { get; set; }
        public string COLOURID { get; set; }
        public string QualityID { get; set; }
        public string Process { get; set; }
    }

    #endregion


}