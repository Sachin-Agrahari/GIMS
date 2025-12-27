using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.ApplicationBlocks.Data;

public partial class TandAapproval_ProductionActualDetail : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Key_Number.Value != null && Department.Value != null)
        {
            DataTable dt = new DataTable();
            string strSelect = " Select Row_Number() over (Order By PlanDate)Srno,convert(varchar(20),Plandate,106) PlanDate,Department,Premises,ProdQty Qty,DayCost Cost,round(DayCost/case when ProdQty = 0 then 1 else  ProdQty end,2)  Avg from  [192.168.41.13,1433].LINKER.dbo.IE_Cst_Summary S where Key_Number = '" + Key_Number.Value + "' and Department ='" + Department.Value + "' Order by Plandate ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, strSelect).Tables[0];
            GVProductionDetail.DataSource = dt;
            GVProductionDetail.DataBind();

        } 
    }
}
