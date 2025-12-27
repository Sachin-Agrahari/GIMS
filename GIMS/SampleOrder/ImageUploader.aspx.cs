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

public partial class SampleOrder_ImageUploader : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string RefID = "0", Type = "";
        if (Request.QueryString["RefID"] != null)
            RefID = Request.QueryString["RefID"].ToString();

        if (Request.QueryString["Type"] != null)
            Type = Request.QueryString["Type"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + RefID + "','" + Type + "');", true);

    }

    #region Bind Image
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]//string Ref_no
    public static Bind_table[] BindImage(string RefID, string Type)
    {
        DataTable dt = new DataTable();
        List<Bind_table> details = new List<Bind_table>();
        string str = "";
        str = "Select * from Ol_SampleStyleImage where RefID = '" + RefID + "' and IType = '" + Type + "'  order by ID ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Bind_table tbl = new Bind_table();
            tbl.Pic1 = dtrow["ID"].ToString();
            tbl.Description = dtrow["Description"].ToString();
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
        public string Description { get; set; }
    }
    #endregion
    #region Bind Description
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDesc[] BindDesc(string StyleId)
    {
        DataTable dt = new DataTable();
        List<CDesc> details = new List<CDesc>();
        string str = "";
        str = "Select Distinct DESCRIPTION from Export_Order_Detail EOD Inner Join EXPORT_ORDER EO on EO.KEY_NUMBER = EOD.KEY_NUMBER and EO.Job_Buyer ='B' where EOD.style='" + StyleId + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDesc tbl = new CDesc();
            tbl.Desc = dtrow["DESCRIPTION"].ToString();
            details.Add(tbl);
        }
        return details.ToArray();
    }
    public class CDesc
    {
        public string Desc { get; set; }
        public string Id { get; set; }
    }
    #endregion

}