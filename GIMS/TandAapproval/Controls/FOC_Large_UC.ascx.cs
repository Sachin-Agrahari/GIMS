using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Controls_FOC_Large_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

        }
    }

    public void BindGrid(string MaterialType, string EntryType, string CompCode, int Style, string Key_Number, int MaterialID, string Print, string Quality, string AccType, int ColorID, string Process)
    {
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[12];

            paramsToStore[0] = new SqlParameter("@MaterialType", SqlDbType.NVarChar);
            paramsToStore[0].Size = 10;
            paramsToStore[0].Value = MaterialType;
            paramsToStore[1] = new SqlParameter("@EntryType", SqlDbType.NVarChar);
            paramsToStore[1].Size = 20;
            paramsToStore[1].Value = EntryType;
            paramsToStore[2] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[2].Size = 50;
            paramsToStore[2].Value = CompCode;
            paramsToStore[3] = new SqlParameter("@Process", SqlDbType.NVarChar);
            paramsToStore[3].Size = 20;
            paramsToStore[3].Value = Process;
            paramsToStore[4] = new SqlParameter("@Style", SqlDbType.Int);
            paramsToStore[4].Value = Style;
            paramsToStore[5] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[5].Size = 20;
            paramsToStore[5].Value = Key_Number;
            paramsToStore[6] = new SqlParameter("@MaterialID", SqlDbType.Int);
            paramsToStore[6].Value = MaterialID;
            paramsToStore[7] = new SqlParameter("@Print", SqlDbType.NVarChar);
            paramsToStore[7].Size = 10;
            paramsToStore[7].Value = Print;
            paramsToStore[8] = new SqlParameter("@Quality", SqlDbType.NVarChar);
            paramsToStore[8].Size = 10;
            paramsToStore[8].Value = Quality;
            paramsToStore[9] = new SqlParameter("@AccType", SqlDbType.NVarChar);
            paramsToStore[9].Size = 10;
            paramsToStore[9].Value = AccType;
            paramsToStore[10] = new SqlParameter("@ColorID", SqlDbType.Int);
            paramsToStore[10].Value = ColorID;
           

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectFabAcc_BreakUpQty", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {

                gvFOC.DataSource = dt;
                gvFOC.DataBind();
                //Panel1.Visible = true;
            }
        }
        catch
        {
        }
    }

}