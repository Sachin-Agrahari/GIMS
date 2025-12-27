using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard_Vaccination : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var Paycode = "";
        var CompanyID = "";

        if (Request.QueryString["Paycode"] != null)
            Paycode = Request.QueryString["Paycode"].ToString();

        if (Request.QueryString["CompanyID"] != null)
            CompanyID = Request.QueryString["CompanyID"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "Loadform('" + Paycode + "', '" + CompanyID + "');", true);

    }

    [WebMethod]
    public static int SaveRecord(string Code, string Name, string Companyid, string Dose1, string Dose1_date
            , string Dose1_Type, string Dose1_Center, string Dose2, string Dose2_date, string Dose2_Type, string Dose2_Center)
    {
        int ret = 0;
        string IP_NO = HttpContext.Current.Request.UserHostAddress;

        DataSet ds = new DataSet();
        string str = " Select * from Pads..tbl_VaccinationInfo where Code = '" + Code + "' and  Companyid = " + Companyid + " ";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                   CommandType.Text, str);
        if (ds.Tables[0].Rows.Count > 0)
        {
            str = " update Pads..tbl_VaccinationInfo Set ";
            str += " Dose1 =  '" + Dose1 + "',Dose1_date =  " + (Dose1_date == "" ? "null" : "'" + Dose1_date + "'") + " ,Dose1_Center =  '" + Dose1_Center + "',Dose1_Type =  '"
                + Dose1_Type + "',Dose2 =  '" + Dose2 + "',Dose2_date =  " + (Dose2_date == "" ? "null" : "'" + Dose2_date + "'") + ",Dose2_Type =  '" + Dose2_Type
                + "',Dose2_Center =  '" + Dose2_Center + "',UpdateDate=getdate()";
            str += " where    Code = '" + Code + "' and  Companyid = " + Companyid + "  ";

        }
        else
        {
            str = " insert into Pads..tbl_VaccinationInfo(Code,Companyid,Dose1,Dose1_date,Dose1_Center,Dose1_Type,Dose2,Dose2_date,";
            str += "  Dose2_Type,Dose2_Center,EntryDate) ";
            str += "  values('" + Code + "','" + Companyid + "','" + Dose1 + "'," + (Dose1_date == "" ? "null" : "'" + Dose1_date+ "'") + ",'" + Dose1_Center + "','" + Dose1_Type
                + "','" + Dose2 + "'," + (Dose2_date == "" ? "null" : "'" + Dose2_date + "'") + ",'" + Dose2_Type + "','" + Dose2_Center + "',getdate())";
        }
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
       


        return ret;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetData(string Code, string CompanyID)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = " Pads..sp_GetVaccinationInfo  '" + Code + "'," + CompanyID + "";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.Code = dtrow["Code"].ToString();
                Common.Name = dtrow["Empl_name"].ToString();
                Common.Companyid = CompanyID;
                Common.Dose1 = dtrow["Dose1"].ToString() == "" ? "No" : dtrow["Dose1"].ToString();
                Common.Dose1_date = dtrow["Dose1_date"].ToString();
                Common.Dose1_Type = dtrow["Dose1_Type"].ToString();
                Common.Dose1_Center = dtrow["Dose1_Center"].ToString();
                Common.Dose2 = dtrow["Dose2"].ToString() == "" ? "No" : dtrow["Dose2"].ToString();
                Common.Dose2_date = dtrow["Dose2_date"].ToString();
                Common.Dose2_Type = dtrow["Dose2_Type"].ToString();
                Common.Dose2_Center = dtrow["Dose2_Center"].ToString();
                
                details.Add(Common);
            }

        }
        return details.ToArray();
    }



    public class CCommon
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Companyid { get; set; }
        public string Dose1 { get; set; }
        public string Dose1_date { get; set; }
        public string Dose1_Type { get; set; }
        public string Dose1_Center { get; set; }
        public string Dose2 { get; set; }
        public string Dose2_date { get; set; }
        public string Dose2_Type { get; set; }
        public string Dose2_Center { get; set; }
    }

}