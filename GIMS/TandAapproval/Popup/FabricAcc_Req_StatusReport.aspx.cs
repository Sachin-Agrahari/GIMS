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

public partial class TandAapproval_Popup_FabricAcc_Req_StatusReportNew : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //   string ReqCompcode = "", Reorder = "", Key_Number = "", MaterialType = "F", MaterialID = "0", Print = "0", Quality = "0", Colour = "0", Process = "";
        //   string Import = "0", Style_Fab_ID = "0", StyleID = "0";


        //if (Request.QueryString["ReqCompcode"] != null)
        //{
        //    ReqCompcode = Request.QueryString["ReqCompcode"].ToString();
        //}

        //if (Request.QueryString["Reorder"] != null)
        //{
        //    Reorder = Request.QueryString["Reorder"].ToString();
        //}

        //if (Request.QueryString["Key_Number"] != null)
        //{
        //    Key_Number = Request.QueryString["Key_Number"].ToString();
        //}

        //if (Request.QueryString["MaterialType"] != null)
        //{
        //    MaterialType = Request.QueryString["MaterialType"].ToString();
        //}
        //if (Request.QueryString["MaterialID"] != null)
        //{
        //    MaterialID = Request.QueryString["MaterialID"].ToString();
        //}

        //if (Request.QueryString["Print"] != null)
        //{
        //    Print = Request.QueryString["Print"].ToString();
        //}
        //if (Request.QueryString["Type"] != null)
        //{
        //    Print = Request.QueryString["Type"].ToString();
        //}

        //if (Request.QueryString["Quality"] != null)
        //{
        //    Quality = Request.QueryString["Quality"].ToString();
        //}
        //if (Request.QueryString["Size"] != null)
        //{
        //    Quality = Request.QueryString["Size"].ToString();
        //}

        //if (Request.QueryString["Colour"] != null)
        //{
        //    Colour = Request.QueryString["Colour"].ToString();
        //}

        //if (Request.QueryString["Process"] != null)
        //{
        //    Process = Request.QueryString["Process"].ToString();
        //}

        //if (Request.QueryString["Import"] != null)
        //{
        //    Import = Request.QueryString["Import"].ToString();
        //}

        //if (Request.QueryString["Style_Fab_ID"] != null)
        //{
        //    Style_Fab_ID = Request.QueryString["Style_Fab_ID"].ToString();
        //}

        //if (Request.QueryString["StyleID"] != null)
        //{
        //    StyleID = Request.QueryString["StyleID"].ToString();
        //}



    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Key_Number, string MatType, string MatID,
        string PrintType, string QualitySize, string Colour, string Process, string Import, string Style_Fab_ID, string StyleID, string Compcode)
    {


        SqlParameter[] paramsToStore = new SqlParameter[13];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Value = Key_Number;

        paramsToStore[1] = new SqlParameter("@MaterialType", SqlDbType.NVarChar);
        paramsToStore[1].Value = MatType;

        paramsToStore[2] = new SqlParameter("@MaterialID", SqlDbType.NVarChar);
        paramsToStore[2].Value = MatID;

        paramsToStore[3] = new SqlParameter("@Type", SqlDbType.NVarChar);
        paramsToStore[3].Value = PrintType;

        paramsToStore[4] = new SqlParameter("@Size", SqlDbType.NVarChar);
        paramsToStore[4].Value = QualitySize;

        paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.NVarChar);
        paramsToStore[5].Value = Colour;

        paramsToStore[6] = new SqlParameter("@Print", SqlDbType.NVarChar);
        paramsToStore[6].Value = PrintType;

        paramsToStore[7] = new SqlParameter("@Quality", SqlDbType.NVarChar);
        paramsToStore[7].Value = QualitySize;

        paramsToStore[8] = new SqlParameter("@Process", SqlDbType.NVarChar);
        paramsToStore[8].Value = Process;

        paramsToStore[9] = new SqlParameter("@Import", SqlDbType.NVarChar);
        paramsToStore[9].Value = Import;

        paramsToStore[10] = new SqlParameter("@ReqCompcode", SqlDbType.NVarChar);
        paramsToStore[10].Value = "";//Compcode

        paramsToStore[11] = new SqlParameter("@Style_Fab_id", SqlDbType.NVarChar);
        paramsToStore[11].Value = Style_Fab_ID;

        paramsToStore[12] = new SqlParameter("@StyleID", SqlDbType.NVarChar);
        paramsToStore[12].Value = StyleID;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectFab_Acc_Requisition", paramsToStore).Tables[0];
        
        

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