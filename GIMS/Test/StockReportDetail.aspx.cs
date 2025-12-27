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

public partial class StockReportDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static CStockReport[] BindStock(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality)
    {
        DataTable dt = new DataTable();
        List<CStockReport> details = new List<CStockReport>();
        string str = "OL_SpStockReportDetail";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CStockReport StockDet = new CStockReport();
            StockDet.ImgID = dtrow["ImgID"].ToString();
            StockDet.STYLE = dtrow["STYLE"].ToString();
            StockDet.Key_Number = dtrow["Key_Number"].ToString();
            StockDet.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            StockDet.RackNo = dtrow["RackNo"].ToString();
            StockDet.BinNo = dtrow["BinNo"].ToString();          

            details.Add(StockDet);
        }

        return details.ToArray();
    }
    public class CStockReport    {                                        

        public string ImgID { get; set; }
        public string STYLE { get; set; }
        public string Key_Number { get; set; }
        public string Act_LeftOver { get; set; }
        public string RackNo { get; set; }
        public string BinNo { get; set; }    
        
    }
    #endregion
}