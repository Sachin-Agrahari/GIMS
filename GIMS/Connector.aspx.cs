using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GIMS
{
    public partial class Connector : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int PageType = 0;
            if(Request.QueryString["PageType"] != null)
            {
                 PageType = Convert.ToInt32(Request.QueryString["PageType"].ToString());
                 if (PageType == 1)
                     Masteriframe.Src = "/ConsumptionSheet";

                 if (PageType == 2)
                     Masteriframe.Src = "/ConsumptionSheet/PendingApproval";

                 if (PageType == 3)
                     Masteriframe.Src = "/ConsumptionSheet/ConsumptionSheetData";

                if (PageType == 4)
                    Masteriframe.Src = "/PerformaInvoice/FabricImportStatus";
                if (PageType == 5)
                {
                    Masteriframe.Src = "/BuyerOrder/StyleDetail";
                    
                }
                
            }

            

        }
    }
}