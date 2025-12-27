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


public partial class TandAapproval_POStatusPopUp_New : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Key_Number, string MatID, string ColorId, string SizeID, string AccType, string Style_Fab_ID, string StyleID, string MatType, string Units, string Process, string PoNo, string Grey)
    {


        string str = "";
        string retCompcode = "";
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        string str_CompCode = "select CompCode from EXPORT_ORDER where KEY_NUMBER in (Select item from dbo.split('" + Key_Number.Trim() + "',','))";
        retCompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();

        if (MatType == "A")
        {

            SqlParameter[] paramsToStore = new SqlParameter[7];

            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Size = 50;
            paramsToStore[0].Value = Key_Number;

            paramsToStore[1] = new SqlParameter("@materialID", SqlDbType.Int);
            paramsToStore[1].Value = MatID;

            paramsToStore[2] = new SqlParameter("@colorID", SqlDbType.Int);
            paramsToStore[2].Value = ColorId;

            paramsToStore[3] = new SqlParameter("@Size", SqlDbType.Int);
            paramsToStore[3].Value = SizeID;

            paramsToStore[4] = new SqlParameter("@Acctype", SqlDbType.Int);
            paramsToStore[4].Value = AccType;

            paramsToStore[5] = new SqlParameter("@Style_Fab_ID", SqlDbType.Int);
            paramsToStore[5].Value = Style_Fab_ID;

            paramsToStore[6] = new SqlParameter("@StyleID", SqlDbType.Int);
            paramsToStore[6].Value = StyleID;


            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectAccPoStatusReport", paramsToStore);

            dt = ds.Tables[0];

            if (ds.Tables.Count > 0)
            {


                str = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; '> ";
                str += "<tr> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Style# </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Accessory </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Units </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 80px;' > Ordered Qty </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Value </td> ";
                str += "</tr> ";

                decimal Amount = 0, Avg = 0, Qty = 0;
                foreach (DataRow Drow in ds.Tables[1].Rows)
                {
                    str += "<tr> ";
                    str += " <td  style='border:1px solid black;  padding-Left: 5px' align='left'>  " + Drow["Styleno"].ToString() + "  </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  " + Drow["Accessory"].ToString() + "  </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'> " + Drow["UNITS"].ToString() + "  </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Convert.ToDecimal(Drow["ordered_qty"].ToString() == "" ? "0" : Drow["ordered_qty"].ToString()).ToString("#####") + " </td>";
                    Amount += Convert.ToDecimal(Drow["Amount"].ToString() == "" ? "0" : Drow["Amount"].ToString());
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Convert.ToDecimal(Drow["Amount"].ToString() == "" ? "0" : Drow["Amount"].ToString()).ToString("#####") + " </td>";
                    Qty = Convert.ToDecimal(Drow["BO_qty"].ToString() == "" ? "0" : Drow["BO_qty"].ToString());
                    Avg = Amount / Qty;
                    str += "</tr> ";
                }

                str += "<tr> ";
                str += " <td  style='border:1px solid black;  padding-Left: 5px' align='right' colspan=4> Bo Qty : " + Qty + "  </td>";
                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'  >  " + Amount.ToString("####") + "  </td>";
                str += "</tr> ";

                str += "<tr> ";
                str += " <td  style='border:1px solid black;  padding-Left: 5px' align='right' colspan=4> Avg   </td>";
                Avg = Amount / Qty;
                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Avg.ToString("####.00") + " </td>";
                str += "</tr> ";

                str += "</table>";
            }
        }
        else if (MatType == "F")
        {
            SqlParameter[] paramsToStore = new SqlParameter[11];


            paramsToStore[0] = new SqlParameter("@Key", SqlDbType.NVarChar);
            paramsToStore[0].Size = 1000;
            if (Key_Number != "")
                paramsToStore[0].Value = Key_Number;
            paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
            paramsToStore[1].Value = MatID == "" ? "0" : MatID;

            paramsToStore[2] = new SqlParameter("@ColorId", SqlDbType.Int);
            paramsToStore[2].Value = ColorId;

            paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
            paramsToStore[3].Value = AccType;

            paramsToStore[4] = new SqlParameter("@QualityId", SqlDbType.Int);
            paramsToStore[4].Value = SizeID;

            paramsToStore[5] = new SqlParameter("@Units", SqlDbType.NVarChar);
            paramsToStore[5].Size = 10;
            paramsToStore[5].Value = Units;

            paramsToStore[6] = new SqlParameter("@Process", SqlDbType.NVarChar);
            paramsToStore[6].Size = 50;
            paramsToStore[6].Value = Process;

            paramsToStore[7] = new SqlParameter("@PO_No", SqlDbType.NVarChar);
            paramsToStore[7].Value = (PoNo == "0" ? "" : PoNo);

            paramsToStore[8] = new SqlParameter("@Vendor", SqlDbType.NVarChar);
            paramsToStore[8].Value = 0;

            paramsToStore[9] = new SqlParameter("@Grey", SqlDbType.NVarChar);
            if (Grey == null || Grey == "")
                paramsToStore[9].Value = 0;
            else
                paramsToStore[9].Value = 1;

            paramsToStore[10] = new SqlParameter("@Style_Fab_ID", SqlDbType.NVarChar);
            paramsToStore[10].Value = Style_Fab_ID;

            try
            {
                    ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                    , "sp_Fab_Po_StatusRep_test", paramsToStore);
            }
            catch(Exception e)
            {

            }

            dt = ds.Tables[0];

            if (ds.Tables.Count > 0)
            {
                int CntKey = Key_Number.Split(',').Length;
                if (CntKey == 1)
                {

                    string StrBoQty = "";
                    StrBoQty = " <table style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; ' > <tr> <td><b> Bo Qty : " + SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
                       , " Select OrderQty from OrderCalcQty where KEY_NUMBER = '" + Key_Number + "'").ToString();


                    str = StrBoQty + " </b> </td><td></td><td> <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; '> ";
                    str += "<tr> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Fabric </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Units </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 80px;' > Ordered Qty </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Value </td> ";
                    str += "</tr> ";
                    decimal Amount = 0;
                    foreach (DataRow Drow in ds.Tables[1].Rows)
                    {
                        str += "<tr> ";
                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  " + Drow["Fabric"].ToString() + "  </td>";
                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'> " + Drow["UNITS"].ToString() + "  </td>";
                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Drow["ordered_qty"].ToString() + " </td>";
                        Amount = Convert.ToDecimal(Drow["Amount"].ToString() == "" ? "0" : Drow["Amount"].ToString());
                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Amount.ToString("####") + " </td>";
                        str += "</tr> ";
                    }
                    str += "</table> </td> </tr> </table> ";

                }
            }
        }
        DataColumn dc = new DataColumn("secondtbl");
        dc.DataType = typeof(string);
        dc.DefaultValue = str;

        dt.Columns.Add(dc);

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

}