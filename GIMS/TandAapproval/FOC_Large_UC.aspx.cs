using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class TandAapproval_FOC_Large_UC : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #region Get Data For Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string MaterialType, string EntryType, string CompCode, int Style, string Key_Number, int MaterialID, string Print, string Quality, string AccType, int ColorID, string Process, string Buyer)
    {

        SqlParameter[] paramsToStore = new SqlParameter[12];

        paramsToStore[0] = new SqlParameter("@MaterialType", SqlDbType.NVarChar);
        paramsToStore[0].Value = MaterialType;

        paramsToStore[1] = new SqlParameter("@EntryType", SqlDbType.NVarChar);
        paramsToStore[1].Value = EntryType;

        paramsToStore[2] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[2].Value = CompCode;

        paramsToStore[3] = new SqlParameter("@Process", SqlDbType.NVarChar);
        paramsToStore[3].Value = Process;

        paramsToStore[4] = new SqlParameter("@Style", SqlDbType.Int);
        paramsToStore[4].Value = Style;

        paramsToStore[5] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[5].Value = Key_Number;

        paramsToStore[6] = new SqlParameter("@MaterialID", SqlDbType.Int);
        paramsToStore[6].Value = MaterialID;

        paramsToStore[7] = new SqlParameter("@Print", SqlDbType.NVarChar);
        paramsToStore[7].Value = Print;

        paramsToStore[8] = new SqlParameter("@Quality", SqlDbType.NVarChar);
        paramsToStore[8].Value = Quality;

        paramsToStore[9] = new SqlParameter("@AccType", SqlDbType.NVarChar);
        paramsToStore[9].Value = AccType;

        paramsToStore[10] = new SqlParameter("@ColorID", SqlDbType.Int);
        paramsToStore[10].Value = ColorID;

        paramsToStore[11] = new SqlParameter("@Buyer", SqlDbType.Int);
        paramsToStore[11].Value = Buyer;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectFabAcc_CLR", paramsToStore).Tables[0];


        string str = "select  Company.COMPANY,PREMISES.Address1  from Export_Order ";
        str += " Left join   PREMISES  on  PREMISES.CompCode=export_order.CompCode ";
        str += "Left join Company on PREMISES.companyid = Company.id where KEY_NUMBER='" + Key_Number + "' ";

        DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count == 0)
        {
            DataRow row1 = dt.NewRow();
            row1 = dt.NewRow();
            foreach (DataColumn c in dt.Columns)
            {                
                if (c.DataType == typeof(string))
                {
                    row1[c.ColumnName] = "";
                }
                else
                {
                    row1[c.ColumnName] = "0";
                }                
            }
            dt.Rows.Add(row1);
        }


        string HeaderName = "";
        if (EntryType == "DEBIT")
            HeaderName = "Debit Detail";
        if (EntryType == "FOC")
            HeaderName = "FOC Detail";
        if (EntryType == "CUT & WASTE")
            HeaderName = "CUT & WASTE Detail";

        DataColumn dc1 = new DataColumn("Company");
        dc1.DataType = typeof(string);
        dc1.DefaultValue = dtt.Rows[0]["COMPANY"].ToString();

        DataColumn dc2 = new DataColumn("Address");
        dc2.DataType = typeof(string);
        dc2.DefaultValue = dtt.Rows[0]["Address1"].ToString();

        DataColumn dc3 = new DataColumn("Header");
        dc3.DataType = typeof(string);
        dc3.DefaultValue = HeaderName;

        dt.Columns.Add(dc1);
        dt.Columns.Add(dc2);
        dt.Columns.Add(dc3);


        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn Col in dt.Columns)
            {
                row.Add(Col.ColumnName, dr[Col]);
            }

            rows.Add(row);
        }

        return rows;
    }
    #endregion
}