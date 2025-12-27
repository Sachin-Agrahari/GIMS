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

public partial class SampleOrder_Sketch_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Ref_No"] != null)
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Request.QueryString["Ref_No"] + "');", true);
    }
    #region Bind Table
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Bind_table[] BindDatatable(string FDate, string TDate, string Buyers, string Styles, string Fabrics, string UniversalSearch)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";

        string AllrefNos = HttpContext.Current.Request.Cookies["AllrefNos"].Value;

        //   str = "Select Ref_no,Pic1,Pic2,Pic3,Id,Buyer,Brand,[Desc],Size,Fabric,[Print],Colour,Quality,Style,Price,PurchaseBy from OL_TblSampleBuyerOrder order by Ref_no desc";
        str = "Ol_SPBindCatalog '" + FDate + "','" + TDate + "','" + Buyers + "','" + Styles + "','" + Fabrics + "','" + UniversalSearch + "','" + AllrefNos + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.Ref_no = dtrow["Ref_no"].ToString();
            tbl.Pic1 = dtrow["Pic1"].ToString();
            tbl.Pic2 = dtrow["Pic2"].ToString();
            tbl.Pic3 = dtrow["Pic3"].ToString();
            tbl.Id = dtrow["Id"].ToString();

            tbl.Buyer = dtrow["Buyer"].ToString();
            tbl.Brand = dtrow["Brand"].ToString();
            tbl.DescName = dtrow["Desc"].ToString();
            tbl.Size = dtrow["Size"].ToString();
            tbl.Fabric = dtrow["Fabric"].ToString();
            tbl.PrintName = dtrow["Print"].ToString();
            tbl.Colour = dtrow["Colour"].ToString();
            tbl.Quality = dtrow["Quality"].ToString();
            tbl.Style = dtrow["Style"].ToString();
            tbl.Price = dtrow["Price"].ToString();
            tbl.PurchaseBy = dtrow["PurchaseBy"].ToString();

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

        public string Buyer { get; set; }
        public string Brand { get; set; }
        public string DescName { get; set; }
        public string Size { get; set; }
        public string Fabric { get; set; }
        public string PrintName { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Style { get; set; }
        public string Price { get; set; }
        public string PurchaseBy { get; set; }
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