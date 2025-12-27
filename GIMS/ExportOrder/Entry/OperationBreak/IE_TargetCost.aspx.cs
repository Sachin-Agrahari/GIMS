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

public partial class ExportOrder_Entry_OperationBreak_IE_TargetCost : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region "SAVE::UPDATE
    [WebMethod]
    public static int IECostSave(string fQty, string TQty, string Cost)
    {
        int ret = 0;
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[3];
            paramsToStore[0] = new SqlParameter("@FromQty", SqlDbType.Float);
            paramsToStore[0].Value = float.Parse(fQty);
            paramsToStore[1] = new SqlParameter("@ToQty", SqlDbType.Float);
            paramsToStore[1].Value = float.Parse(TQty);
            paramsToStore[2] = new SqlParameter("@Cost", SqlDbType.Float);
            paramsToStore[2].Value = float.Parse(Cost);
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_IE_Target_Cost", paramsToStore);
        }
        catch
        {
            ret = 0;
        }

        return ret;

    }

    #endregion
}