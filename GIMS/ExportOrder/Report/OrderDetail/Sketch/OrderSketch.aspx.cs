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

public partial class ExportOrder_Report_OrderDetail_Sketch_OrderSketch : System.Web.UI.Page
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
        
        //str = " Select  P.Alias Buyer,S.StyleNo,EO.key_Number ,convert(varchar(15),EO.Order_date,106) Order_date,EO.Style,";
        //str += " Sss.Id,CASE when spec_sheet2 IS NULL THEN null else spec_sheet2 end spec_sheet,b.Brand from style_specsheet  Sss";
        //str += " left join Export_order EO on Sss.StyleId=EO.Style";
        //str += " Left Join Pty_Mt P on EO.buyer_Name=P.id";
        //str += " Left Join Style S on EO.Style=S.id";
        //str += " Left Join Brand b on EO.Brand=b.id";
        //str += " where EO.key_Number in(select item from dbo.split('" + SelStyleId.TrimEnd(',') + "',','))";
        //str += " order by EO.key_Number ";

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
    #endregion
}