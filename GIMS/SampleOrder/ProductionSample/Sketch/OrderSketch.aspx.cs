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

public partial class SampleOrder_ProductionSample_Sketch_OrderSketch : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {    

        if (Request.QueryString["KEY_NUMBER"] != null)
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Request.QueryString["KEY_NUMBER"] + "');", true);
    }
    #region Bind Table
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Bind_table[] BindDatatable()
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";
        string SelStyleId = "";

        SelStyleId = HttpContext.Current.Request.Cookies["SelStyleId"].Value;

        str = "Ol_SPBindProductionSketch '" + SelStyleId.TrimEnd(',') + "'";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.key_Number = dtrow["key_Number"].ToString();
            tbl.Buyer = dtrow["Buyer"].ToString();
            tbl.Brand = dtrow["Brand"].ToString();
            tbl.Style = dtrow["StyleNo"].ToString();
            tbl.Order_date = dtrow["Order_date"].ToString();
            tbl.Id = dtrow["Id"].ToString();
            tbl.Pic = dtrow["spec_sheet"].ToString();
            tbl.StyleId = dtrow["Style"].ToString();
            tbl.ExFactDate = dtrow["ExFactDate"].ToString();
            details.Add(tbl);
        }
        return details.ToArray();
    }

    public class Bind_table
    {
        public string key_Number { get; set; }
        public string Id { get; set; }
        public string Buyer { get; set; }
        public string Brand { get; set; }
        public string Order_date { get; set; }
        public string Style { get; set; }
        public string Pic { get; set; }
        public string StyleId { get; set; }
        public string ExFactDate { get; set; }
    }
    #endregion

    #region Bind All Dropdown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindDropDownControl(string BindType)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindSketchDropDown " + BindType + "";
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

    #region Bind StyelGrid
    [WebMethod]
    public static List<Dictionary<string, object>> GridStyle(string StyleID, string CustomStyle)
    {
        DataTable dt = new DataTable();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "sp_SelectOnStyleEntering '" + StyleID + "','" + StyleID + "'").Tables[0];
        //DataView dv = new DataView();
        //string Condition = "STYLENO like '" + CustomStyle.Trim() + "%'";

        //if (CustomStyle != "")
        //{
        //    dv = dt.DefaultView;
        //    dv.RowFilter = Condition;
        //    dt = dv.ToTable();
        //}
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

    #endregion
}