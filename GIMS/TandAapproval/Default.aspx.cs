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
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;

public partial class TandAapproval_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session.Abandon();
            //DataTable dt = new DataTable();
           
            //if ((Request.QueryString["KeyNo"] != null) )
            //{
            //    dt = GetBOMFabDtls("12-3277", "");               
            //}
       
            //if (dt.Rows.Count > 0)
            //{
            //    GV_BOMFab.Visible = true;
            //    GV_BOMFab.DataSource = dt;
            //    GV_BOMFab.DataBind();
            //}
           
        }

    }

    public static DataTable GetBOMFabDtls(string KeyNo, string Fabtype)
    {
        DataTable dt = new DataTable();
        try
        {
            string strSelect = "";            
            strSelect = "select *,(case purchase_typeStr when 'indian' then 'LOCAL' else purchase_typeStr end) purchase_typeStr1 from VWGetBOMFABDtlNew where key_number='" + KeyNo + "'";           
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, strSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }


    protected void GV_BOMFab_ItemCommand(object source, GridCommandEventArgs e)
    {
      
        if (e.CommandName.ToString() == "ProcessType")
        {

            //   divProcessType.InnerHtml = "<uc1:FabricProcessControl ID='FabricProcessControl1' runat='server' />";
            ModalPopupExtender1.Show();
        }
    }
}
