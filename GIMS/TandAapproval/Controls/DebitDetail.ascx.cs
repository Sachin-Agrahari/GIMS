using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Controls_DebitDetail : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void BindData(string KeyNumber)
    {
        try
        {
            string str = " Select B.INVOICE_NO,convert(varchar(15),B.INVOICE_DT,106) INVOICE_DT,B.Key_number, E.V_Name, cast(Sum(B.Amount) as numeric(10,2)) As Amount From  VFM_2014_15.dbo.Books B Left Join VFM_2014_15.dbo.Entity E On B.CompNo = E.V_CompNo And B.Fac_Code = E.V_Ecode Where B.Key_number = '" + HDKeyNumber.Value + "' And B.D_C = 'D' Group by B.Key_number, E.V_Name,B.INVOICE_NO,B.INVOICE_DT  ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                           CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                RDDebit.DataSource = dt;
                RDDebit.DataBind();
            }
        }
        catch
        {
        }
    }

}