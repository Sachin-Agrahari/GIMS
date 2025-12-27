using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Script.Services;

public partial class ExportOrder_UpDation_IEStyleSMVUpdation_Style_Master : System.Web.UI.Page
{
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string Username = Session["LoginName"].ToString();
        string CompCode = Session["CookieConnection"].ToString();
        int FlagSMVGRid = 0;

        DataTable dt = new DataTable();
        dt = WService.GetPermissions("STYLECREATION", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'SMV' ";
        if (Dv.Count > 0)
        {
            FlagSMVGRid = 1;
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "OnLoadCallEditMethod('" + Username + "','" +
            CompCode + "','" + FlagSMVGRid + "');", true);

    }
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string CompCode)
    {

        DataSet ds = new DataSet();

        string str = "";
        str = "Sp_OL_StyleDetail '" + CompCode + "'";

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(con.ConnectionString);
        connectionStringBuilder.ConnectTimeout = 0;

        SqlCommand cmd = new SqlCommand(str, con);
        cmd.CommandType = CommandType.Text;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(ds);

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        foreach (DataRow dr in ds.Tables[0].Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in ds.Tables[0].Columns)
            {

                row.Add(col.ColumnName, dr[col]);

            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #region Bind IE Target
    [WebMethod]
    public static List<Dictionary<string, object>> BindIEtargetGrid(string Style)
    {

        DataSet ds = new DataSet();

        string str = "";
        str = " Select Id UniqueId,Style_No,convert(varchar(15),Date,106) IEDate ,Qty_Up_to,IE_Target";
        str += " , Row_number() OVER (ORDER BY id DESC) AS Rownumber ";
        str += "  from Style_IE_Target where style_no=" + Style + " order by Date";

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(con.ConnectionString);
        connectionStringBuilder.ConnectTimeout = 0;

        SqlCommand cmd = new SqlCommand(str, con);
        cmd.CommandType = CommandType.Text;
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        da.Fill(ds);

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        foreach (DataRow dr in ds.Tables[0].Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in ds.Tables[0].Columns)
            {

                row.Add(col.ColumnName, dr[col]);

            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #region Bind DropDown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindDropDown(int Type, string BuyerId)
    {
        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
        SqlConnectionStringBuilder Strcon = new SqlConnectionStringBuilder(con.ConnectionString);

        string str = "";
        if (Type == 0)
        {
            str = "SELECT ID DataId, CASE WHEN Style_Group='Y' THEN PTY_MT.NAME+' (Y)' ELSE PTY_MT.NAME END as DataValue ";
            str += " FROM pty_mt where [type]='Buyer'  Order by 2";
        }
        else if (Type == 1)
        {
            str = " Select id DataId,STYLENO DataValue from Style  WHERE Buyer in(select item from dbo.split('" + BuyerId + "',','))  Order by 2";
        }
        else if (Type == 2)
        {
            str = " Select id DataId,[description] DataValue from styledesc where [description] is not null  Order by 2";
        }
        else if (Type == 3)
        {
            str = "Select id DataId,GarmentType DataValue from GarmentType where GarmentType is not null  Order by 2 ";
        }
        else if (Type == 4)
        {
            str = "Select id DataId,[User] DataValue from User_Right where Mflag='S' or Mflag='P' Order by 2 ";
        }
        else if (Type == 5)
        {
            str = "Select id DataId,[User] DataValue from User_Right where Mflag='S' or Mflag='P' Order by 2 ";
        }

        SqlCommand cmd = new SqlCommand(str, con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass CMaster = new CCommonClass();
            CMaster.DataId = dtrow["DataId"].ToString();
            CMaster.DataValue = dtrow["DataValue"].ToString();
            details.Add(CMaster);
        }

        return details.ToArray();
    }

    #endregion
    #region Common Class
    public class CCommonClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Save Goods Receiving  GridData
    [WebMethod]
    public static string _SaveIEData(CMainGrid[] GridMaindata, string Style)
    {
        int ret = 0;
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        string str = "";
        str = " delete Style_IE_Target where style_no='" + Style + "'";
        SqlCommand Cmd = new SqlCommand(str, conn);
        Cmd.ExecuteNonQuery();

        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {

            str = "OL_SP_StyleIETarget_Insert    ";
            str += "'" + Mainrow.IEDate + "','" + Mainrow.Qty_Up_to + "','" + Mainrow.IE_Target + "',";
            str += "'" + Style + "','" + Mainrow.UniqueId + "'";
            Cmd = new SqlCommand(str, conn);
            ret += Cmd.ExecuteNonQuery();

        }

        return ret.ToString();
    }

    public class CMainGrid
    {

        public string IEDate { get; set; }
        public string Qty_Up_to { get; set; }
        public string IE_Target { get; set; }
        public string UniqueId { get; set; }
    }
    #endregion

}