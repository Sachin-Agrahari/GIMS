using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_IEStyleSMVUpdation_StyleSMVPManagePopUp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //StyleFilter1.BindStyleGrid(Session["CookieConnection"].ToString());
            //StyleFilter1.SetPermissionWiseDisplay();
            //StyleSMV1.BindGrid(0);
            //StyleSMV1.First_Row();
        }

        //StyleFilter1.BindStyleGrid(Session["CookieConnection"].ToString());
        //StyleFilter1.SetPermissionWiseDisplay();

    }

    public static string GetCompCode_PremisesID(string premisesid)
    {

        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();


    }

    //public void CallCommonMethod(string styleid)
    //{
    //    ViewState["StyleNo"] = styleid;
    //    StyleSMV1.BindGrid(int.Parse(styleid));
    //    StyleSMV1.First_Row();
    //}
   
}