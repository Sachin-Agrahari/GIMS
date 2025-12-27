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

public partial class TandAapproval_Controls_FOC_Large_UC_Second : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        string str1 = "select  Company.COMPANY,PREMISES.Address1  from export_order inner join   PREMISES  on  PREMISES.CompCode=export_order.CompCode inner join Company on PREMISES.companyid = Company.id where KEY_NUMBER='" + Request.QueryString["Key_Number"].ToString() + "' ";
        DataTable dtCompany = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];

        lbl_CompanyName.Text = dtCompany.Rows[0]["COMPANY"].ToString();
        lbl_Address.Text = dtCompany.Rows[0]["ADDRESS1"].ToString();
        if (Request.QueryString["EntryType"].ToString() == "DEBIT")
            lbl_ReportName.Text = "Debit Detail";
        if (Request.QueryString["EntryType"].ToString() == "FOC")
            lbl_ReportName.Text = "FOC Detail";
        if (Request.QueryString["EntryType"].ToString() == "CUT & WASTE")
            lbl_ReportName.Text = "CUT & WASTE Detail";
    }

    public void BindGrid(string MaterialType, string EntryType, string CompCode, int Style, string Key_Number, int MaterialID, string Print, string Quality, string AccType, int ColorID, string Process, string Buyer)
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
            paramsToStore[11] = new SqlParameter("@Buyer", SqlDbType.Int);
            paramsToStore[11].Value = Buyer;

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectFabAcc_CLR", paramsToStore).Tables[0];

            string str = "select  Company.COMPANY,PREMISES.Address1  from Export_Order ";
            str += " Left join   PREMISES  on  PREMISES.CompCode=export_order.CompCode ";
            str += "Left join Company on PREMISES.companyid = Company.id where KEY_NUMBER='20-7058' ";
            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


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