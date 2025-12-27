using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_TaxInvoice_SurPlus_StockTransfer : System.Web.UI.Page
{
    GGWebService ggService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {


        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string UserId = "0";


        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        UserId = Session["UID"].ToString();

        int EditRight = 0;

        //DataTable dtt = ggService.GetPermissions("", Username);
        //DataView EditPermission = new DataView();
        //EditPermission = dtt.DefaultView;
        //EditPermission.RowFilter = "PermissionName = 'EDIT' ";
        //if (EditPermission.Count > 0)
        //{
        //    EditRight = 1;
        //}

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "','" + Company + "','" + Factory + "','" + Username + "','" + Compname + "','" + UserId + "','" + EditRight + "');", true);


    }
    #region Generate Challan No
    [WebMethod]
    public static string GenerateChallanNo(string CompCode, string Premises, string Date)
    {

        string str = String.Empty;
        string NewChallanNo = String.Empty;
        str = "Select dbo.ol_SurPlusChallaNo('" + Premises + "','" + Date + "')	";
        NewChallanNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();


        return NewChallanNo;

    }
    #endregion
    #region Bind Company
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Company[] BindCompany()
    {
        List<Company> details = new List<Company>();
        DataTable dt = new DataTable();
        string str = " ";
        string CompanyID = HttpContext.Current.Session["CompanyID"].ToString();
        str = "Select distinct N_Compcode, Compcode  from PREMISES where Work_Prod  ='Y' and CompanyID = " + CompanyID ;//and ((" + CompanyID + " = 1 and CompanyID= 1) or (" + CompanyID + " <> 1 and CompanyID <> 1))  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Company GSTDet = new Company();
            GSTDet.Id = dtrow["Compcode"].ToString();
            GSTDet.CompanyName = dtrow["N_Compcode"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class Company
    {
        public string Id { get; set; }
        public string CompanyName { get; set; }
    }

    #endregion
    #region Transfer Qty
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string TransferStock(string Date, string Premises, string CompCode, string Username, string Qty, string ChallanNo, string Remark, string Mode)
    {
        List<Company> details = new List<Company>();
        DataTable dt = new DataTable();
        string str = " ", ret = "0";
      //  string strAlready = "";

        if (Mode == "0")
        {
            ChallanNo = GenerateChallanNo(CompCode, Premises, Date);
        }
        //strAlready = " Select count(*) from TblSurPlusStock where ChallanNo='" + ChallanNo + "') ";
        //if (int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strAlready).ToString()) > 0)
        //{
        //    return "##";
        //}
        if (Mode == "0")
        {
            str = " insert into TblSurPlusStock(ChallanNo,Challan_Date,Qty,Remark,CompCode,Username,DTTM)";
            str += " values('" + ChallanNo + "', '" + Date + "','" + Qty + "','" + Remark + "','" + Premises + "','" + Username + "',getdate())";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        else
        {
            str = " Update TblSurPlusStock set Challan_Date ='" + Date + "',Qty='" + Qty + "',Remark='" + Remark + "',Username='" + Username + "',DTTM=getdate()";
            str += " where ChallanNo='" + ChallanNo + "' and CompCode ='" + Premises + "' ";

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }

        return ret;
    }


    #endregion
    #region Bind grid

    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Date, string Premises, string CompCode, string Username, string Qty, string ChallanNo
        , string Remark
        //, string Mode
        )
    {

        DataTable dt = null;
        string str = "";
        string CompanyID = HttpContext.Current.Session["CompanyID"].ToString();
        str = "Select T.ChallanNo,convert(varchar(15),T.Challan_Date,106) Challan_Date,T.Qty,T.Remark,T.CompCode,T.Username,convert(varchar(15),T.DTTM,106) DTTM,P.N_Compcode  from TblSurPlusStock T";
        str += " left join Premises P on P.Compcode = T.CompCode ";
        str += " where ((" + CompanyID + " = 1 and P.CompanyID= 1) or (" + CompanyID + " <> 1 and P.CompanyID <> 1))  ORder By T.CompCode,T.Challan_Date Desc ";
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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Challan_Class[] GetChallanDetail(string Compcode, string ChallanNo)
    {
        List<Challan_Class> details = new List<Challan_Class>();
        DataTable dt = new DataTable();

        string str = "";
        str = "Select ChallanNO,convert(varchar(15),Challan_Date,106) Challan_date,Qty,Remark,Compcode from TblSurPlusStock where ChallanNO='" + ChallanNo + "' and Compcode ='" + Compcode + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Challan_Class _Challan = new Challan_Class();
            _Challan.ChallanNo = dtrow["ChallanNO"].ToString();
            _Challan.ChallanDt = dtrow["Challan_date"].ToString();
            _Challan.Remark = dtrow["Remark"].ToString();
            _Challan.Compcode = dtrow["Compcode"].ToString();
            _Challan.Qty = dtrow["Qty"].ToString();
            details.Add(_Challan);
        }

        return details.ToArray();
    }

    public class Challan_Class
    {
        public string ChallanNo { get; set; }
        public string ChallanDt { get; set; }
        public string Remark { get; set; }
        public string Qty { get; set; }
        public string Compcode { get; set; }
    }
    #endregion
}