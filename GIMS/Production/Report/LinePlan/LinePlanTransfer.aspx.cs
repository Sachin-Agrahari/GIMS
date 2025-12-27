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

public partial class LinePlanTransfer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Key_no = Request.QueryString["KeyNumber"].ToString();
        //"15-8791"
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Key_no + "');", true);

    }

    #region Bind Main Grid
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindData(string KeyNO)
    {
        DataSet dt = new DataSet();
        string str = "Sp_LinePlan_FRStyle '" + KeyNO + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        string tbl = string.Empty;

        tbl = "<thead>";
        tbl += "<th></th>";
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            tbl += "<th colspan=" + (int.Parse(dt.Tables[1].Rows[i][1].ToString()) * 2) + ">" + dt.Tables[1].Rows[i][0].ToString() + "</th>";
        }
        tbl += "</thead>";

        tbl += "<thead>";
        tbl += "<th>Plan Date</th>";
        for (int c = 1; c < dt.Tables[0].Columns.Count; c = c + 2)
        {
            string str_Line = dt.Tables[0].Columns[c].ColumnName;
            int LineIndex = str_Line.IndexOf("-");
            string Compcode = str_Line.Substring(0, LineIndex);
            str_Line = str_Line.Substring(LineIndex + 1, (str_Line.Length - LineIndex) - 1);
            string LineName = str_Line;
            string QtyColumn = "[Q" + dt.Tables[0].Columns[c].ColumnName.ToString() + "]";
            str_Line += " (" + dt.Tables[0].Compute("Sum(" + QtyColumn + ")", "" + QtyColumn + " IS NOT NULL ").ToString() + ")";
            string ImageString = "<img  onclick='ImportGIMS(\"" + LineName + "\",\"" + Compcode + "\",\"" + KeyNO + "\",this);'  src='/images/Export.png' width='20px' title='Transfer to GIMS' id='IMGExport" + c + "'></img>";
            int CheckValidate = Validate(LineName, Compcode, KeyNO);
            if (CheckValidate == 1)
                tbl += "<th colspan=2>" + str_Line + " " + ImageString + "</th>";
            else
                tbl += "<th colspan=2>" + str_Line + "</th>";

        }
        tbl += "</thead>";

        foreach (DataRow dr in dt.Tables[0].Rows) 
        {
            tbl += "<tr>";
            tbl += "<td style='text-align:left;padding-left:5px' >" + dr[0] + "</td>";
            for (int c = 1; c < dt.Tables[0].Columns.Count; c = c + 2)
            {
                string Style_Split = dr[c].ToString();
                int ColorIndex = dr[c].ToString().IndexOf(",");
                string styleNo = String.Empty;
                string ColorCode = String.Empty;
                string Description = String.Empty;

                try
                {
                    styleNo = dr[c].ToString().Substring(0, ColorIndex);
                    //ColorCode = dr[c].ToString().Substring(ColorIndex + 1, (dr[c].ToString().Length - styleNo.Length) - 1);
                    ColorCode = dr[c].ToString().Split(',')[1];
                    Description = dr[c].ToString().Split(',')[2];
                    if (styleNo.Length < 10)
                        Style_Split = styleNo;
                    else
                        Style_Split = styleNo.Substring(0, 10);

                    Style_Split = Style_Split + " " + Description;

                }
                catch { }

                if (Style_Split == "" && ColorCode == "")
                {
                    tbl += "<td style='width:50px' class='HasTD' ></td>";
                    tbl += "<td style='width:40px' class='HasTD' ></td>";
                }
                else
                {
                    tbl += "<td style='background-color:" + ColorCode + ";text-align:left;padding-left:5px;width:50px' >" + Style_Split + "</td>";
                    tbl += "<td style='background-color:" + ColorCode + ";text-align:right;padding-right:5px;width:40px' >" + dr[c + 1] + "</td>";
                }
            }

            tbl += "</tr>";
        }
        return tbl;
    }
    #endregion

    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int TransferToGIMS(string LineNO, string Compcode, string KeyNo)
    {
        int ret = 0;
        string Str = string.Empty;

        Str = "OL_SPInsertProdPlanGIMS '" + KeyNo + "','" + Compcode + "','" + LineNO + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        return ret;
    }

    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int Validate(string LineNO, string Compcode, string KeyNo)
    {
        int ret = 1;
        string Str = string.Empty;

        Str = "Select count(*) from Ol_ProdPlan_GIMS where Key_Number in (Select Key_number from VW_FR_Style where FR_KeyNumber in (Select FR_KeyNumber from VW_FR_Style where Key_number = '" + KeyNo + "')) and CompCode='" + Compcode + "' and [line]='" + LineNO + "'";
        if (int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).ToString()) > 0)
            ret = 0;

        return ret;

    }
}