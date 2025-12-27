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

public partial class SampleOrder_FabricDevelopment_Sketch_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Ref_No"] != null)
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Request.QueryString["Ref_No"] + "');", true);
    }
    #region Bind Table
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Bind_table[] BindDatatable(string FDate, string TDate, string Buyers, string Styles, string Fabrics, string UniversalSearch)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";

        string AllrefNos = HttpContext.Current.Request.Cookies["AllrefNos"].Value;

        string Compcode = HttpContext.Current.Session["CookieConnection"].ToString();

        //   str = "Select Ref_no,Pic1,Pic2,Pic3,Id,Buyer,Brand,[Desc],Size,Fabric,[Print],Colour,Quality,Style,Price,PurchaseBy from OL_TblSampleBuyerOrder order by Ref_no desc";
        str = "Ol_SPBindCatalog '" + FDate + "','" + TDate + "','" + Buyers + "','" + Styles + "','" + Fabrics + "','" + UniversalSearch + "','" + AllrefNos + "'";

        str = " Select RB.*,RBI.img,PM.Alias BuyerName,F.FABRIC FabricName ,RBI.id Pic1 ";
        str += " from Receive_Bill RB  ";
        str += " 	Left Join PTY_MT PM on PM.Id = RB.Buyer ";
        str += " Left Join FABRIC F on F.id = RB.[fabric] ";
        str += " inner join VGEMS_LOG..Receive_Bill_Images RBI on RB.Grn_no = RBI.Grn_no  ";
        str += " and RB.Fabric = RBI.FabricID  and RB.Buyer = RBI.BuyerID ";
        str += " where isnull(Web_Flag,0)=1 and RB.Compcode ='" + Compcode + "' and RB.Grn_dt Between '" + FDate + "' and '" + TDate + "'  ";
        if (Buyers != "")
        {
            str += " and   RB.Buyer  in (Select item from dbo.split('" + Buyers + "',',')) ";
        }
        if (Fabrics != "")
        {
            str += " and  F.FABRIC in (Select item from dbo.split('" + Fabrics + "',',')) ";
        }
        if (UniversalSearch != "")
        {
            str += " and  (RB.Grn_no Like '%" + UniversalSearch + "%' OR  RB.Invoice_no Like '%" + UniversalSearch + "%' OR  F.FABRIC  Like '%" + UniversalSearch + "%' ) ";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.Ref_no = dtrow["Grn_no"].ToString();
            tbl.Pic1 = dtrow["Pic1"].ToString();
            tbl.Buyer = dtrow["BuyerName"].ToString();
            tbl.Fabric = dtrow["FabricName"].ToString();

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
    public static CDropDown[] BindDropDownControl(string BindType, string FDate, string TDate)
    {
        string Compcode = HttpContext.Current.Session["CookieConnection"].ToString();
        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "OL_SPBindSketchDropDown " + BindType + "";

        if (BindType == "3")
        {
            str = " Select F.FABRIC DataId,F.FABRIC DataValue ";
            str += " from Receive_Bill RB  ";
            str += " 	Left Join PTY_MT PM on PM.Id = RB.Buyer ";
            str += " Left Join FABRIC F on F.id = RB.[fabric] ";
            str += " inner join VGEMS_LOG..Receive_Bill_Images RBI on RB.Grn_no = RBI.Grn_no  ";
            str += " and RB.Fabric = RBI.FabricID  and RB.Buyer = RBI.BuyerID ";
            str += " where isnull(Web_Flag,0)=1 and RB.Compcode ='" + Compcode + "' and RB.Grn_dt Between '" + FDate + "' and '" + TDate + "' Group by  F.id,F.FABRIC Order by F.FABRIC ";
        }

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