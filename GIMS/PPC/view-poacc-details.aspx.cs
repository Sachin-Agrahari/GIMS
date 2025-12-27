using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using System.Text;

public partial class PPC_view_poacc_details : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Req_No"] != null)
        {
            if (Request.QueryString["type"] == "Acc")
            {
                string reqno = Request.QueryString["Req_No"].ToString();
                string BuyerID = Request.QueryString["BuyerID"].ToString();
                string StyleID = Request.QueryString["StyleID"].ToString();
                string UnitID = Request.QueryString["UnitID"].ToString();
                string SizeID = Request.QueryString["SizeID"].ToString();
                string ColorID = Request.QueryString["ColorID"].ToString();
                string AccessoryID = Request.QueryString["AccessoryID"].ToString();
                bindgrid(reqno, BuyerID, StyleID, UnitID, SizeID, ColorID, AccessoryID);
            }
            else
           
                if (Request.QueryString["type"] == "Fab")
                {
                    string reqno = Request.QueryString["Req_No"].ToString();
                    string BuyerID = Request.QueryString["BuyerID"].ToString();
                    string StyleID = Request.QueryString["StyleID"].ToString();
                    string FabricID = Request.QueryString["FabricID"].ToString();
                    string PrintID = Request.QueryString["PrintID"].ToString();
                    string ColorID = Request.QueryString["ColorID"].ToString();
                    string QualityID = Request.QueryString["QualityID"].ToString();
                    //bindgridFab(reqno, BuyerID, StyleID, FabricID, PrintID, ColorID, QualityID);
                }

            

        }
    }


    private void bindgrid(string reqno, string buyerID, string styleID, string unitID, string sizeID, string colorID, string accessoryID)
    {
        try
        {
            List<PPCEntity> le = new List<PPCEntity>();

            le = PPC.BIND_Detail_PO_ACC(reqno, Convert .ToInt32 (buyerID), Convert .ToInt32 (styleID), Convert .ToInt32 (unitID),Convert .ToInt32 ( sizeID), Convert .ToInt32 (colorID),Convert .ToInt32 ( accessoryID));

            GV_poDtls.AllowCustomPaging = false;
            GV_poDtls.DataSource = le;
            GV_poDtls.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }


    //private void bindgridFab(string reqno, string buyerID, string styleID, string fabricID, string printID, string colorID, string qualityID)
    //{
    //    try
    //    {
    //        List<PPCEntity> le = new List<PPCEntity>();

    //        le = PPC.BIND_Detail_PO_FAB(reqno, Convert.ToInt32(buyerID), Convert.ToInt32(fabricID), Convert.ToInt32(printID), Convert.ToInt32(colorID), Convert.ToInt32(qualityID), Convert.ToInt32(styleID));

    //        GV_poDtls.AllowCustomPaging = false;
    //        GV_poDtls.DataSource = le;
    //        GV_poDtls.DataBind();
    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write(ex.ToString());
    //    }
    //}
    
}
