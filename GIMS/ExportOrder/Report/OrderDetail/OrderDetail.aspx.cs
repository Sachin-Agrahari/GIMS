using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_OrderDetail_OrderDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindOrderDetail(string Universalsearch, string FromDate, string ToDate, string Selbuyer, string SelBrand, string SelStyle, string SelMerchant, string Status)
    {
        DataTable dt = null;
        string str = "OL_SPBindOrderDetail '" + FromDate + "','" + @ToDate + "','" + Universalsearch + "','" + Selbuyer + "','" + SelBrand + "','" + SelStyle + "','" + SelMerchant + "'," + Status + "";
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
    #endregion

}