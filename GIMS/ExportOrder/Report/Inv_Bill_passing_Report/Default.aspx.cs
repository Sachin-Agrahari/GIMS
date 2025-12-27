using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Inv_Bill_passing_Report_Default : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string Mattype = "F";

        string UserProfile = Session["UserProfile"].ToString().ToUpper();

        string CompCode = Session["CookieConnection"].ToString();
        if (Request.QueryString["Mattype"] != null)
            Mattype = Request.QueryString["Mattype"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "','" + Mattype + "');", true);
    }
    #endregion

    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    #region Bind All Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCom[] BindDropDownCommon(int BindType, string Compcode, string Mattype)
    {

        DataTable dt = new DataTable();
        List<CCom> details = new List<CCom>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (BindType == 0)
            {
                str = " select id,PREMISES DataValue,CompCode DataID from PREMISES where SHOWINLOGIN ='1'   order by Companyid  ";
            }
            else if (BindType == 1)
            {
                if (Mattype == "F")
                {
                    str = " select ID DataID,Name DataValue from Pty_mt  where id in ( ";
                    str += "    select distinct Vendor  from Grn_Fab ";
                    str += "    where Compcode in(select item from dbo.split('" + Compcode + "',',')))  ";
                    str += "  Order By 2  ";
                }
                else
                {
                    str = " select ID DataID,Name DataValue from Pty_mt  where id in ( ";
                    str += "    select distinct Vendor  from Grn_Acc ";
                    str += "    where Compcode in(select item from dbo.split('" + Compcode + "',',')))  ";
                    str += "  Order By 2  ";

                }
            }
            else if (BindType == 2)
            {
                if (Mattype == "F")
                {
                    str = " select ID DataID,Name DataValue from Pty_mt  where id in ( ";
                    str += "    select distinct Buyer  from Grn_Fab ";
                    str += "    where Compcode in(select item from dbo.split('" + Compcode + "',',')))  ";
                    str += "  Order By 2  ";
                }
                else
                {
                    str = " select ID DataID,Name DataValue from Pty_mt  where id in ( ";
                    str += "    select distinct Buyer  from Grn_Acc ";
                    str += "    where Compcode in(select item from dbo.split('" + Compcode + "',',')))  ";
                    str += "  Order By 2  ";

                }
            }

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCom _ccom = new CCom();
                    _ccom.DataID = dtrow["DataID"].ToString();
                    _ccom.DataValue = dtrow["DataValue"].ToString();
                    details.Add(_ccom);
                }
            }
        }
        return details.ToArray();
    }
    public class CCom
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
}