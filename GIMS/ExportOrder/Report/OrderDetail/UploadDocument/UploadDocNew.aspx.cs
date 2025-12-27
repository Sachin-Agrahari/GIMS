using Microsoft.ApplicationBlocks.Data;
//using Microsoft.SqlServer.Management.Smo;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;



public partial class ExportOrder_OrderDetail_UploadDocument_UploadDocNew : System.Web.UI.Page
{
 
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {

        string RefNo = string.Empty;

        if (Request.QueryString["RefNo"] != null)
        {
            RefNo = Request.QueryString["RefNo"].ToString().Trim();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + RefNo + "');", true);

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



