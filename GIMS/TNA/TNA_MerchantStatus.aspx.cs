using Microsoft.ApplicationBlocks.Data;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TNA_TNA_MerchantStatus : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        string UserProfile = Session["UserProfile"].ToString().ToUpper();

        string CompCode = Session["CookieConnection"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "');", true);
    }

    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCom[] BindBuyer(string Compcode, string Status, string DateCheck, string DateFrom, string DateTo
        , string Segment, string Buyer, string Brand, string ProdPremises, string BindType)
    {
        DataTable dt = new DataTable();
        List<CCom> details = new List<CCom>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "", StyleStatus = "";

            if (Status == "0")
                StyleStatus = "'Un Shipped','Partial'";

            if (Status == "1")
                StyleStatus = "'Short Shipped','Shipped'";

            if (BindType == "0")
            {
                str = " Select PM.Id DataID,PM.Alias DataValue from EXPORT_ORDER EO ";
                str += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                str += "     left Join PTY_MT PM on PM.Id = EO.BUYER_NAME ";
                str += "where EO.Job_Buyer ='B' and EO.P_CompCode ='" + Compcode + "'  ";

                if (StyleStatus != "")
                    str += " and SSD.[STATUS] in (" + StyleStatus + ") ";

                if (DateCheck == "1")
                    str += " and SSD.FIRST_DELIVERY_DATE Between '" + DateFrom + "' and '" + DateTo + "' ";

                str += "     and SSD.[STATUS] <> 'Cancelled'  ";
                str += "Group by PM.Id,PM.Alias  ";
                str += "Order by 2  ";
            }

            if (BindType == "1")
            {
                str = " Select PM.Id DataID,PM.Brand DataValue from EXPORT_ORDER EO ";
                str += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                str += "     left Join Brand PM on PM.Id = EO.BUYER_NAME ";
                str += "where EO.Job_Buyer ='B' and EO.P_CompCode ='" + Compcode + "'  ";

                if (StyleStatus != "")
                    str += " and SSD.[STATUS] in (" + StyleStatus + ") ";

                if (DateCheck == "1")
                    str += " and SSD.FIRST_DELIVERY_DATE Between '" + DateFrom + "' and '" + DateTo + "' ";

                str += "     and SSD.[STATUS] <> 'Cancelled'  ";
                str += "Group by PM.Id,PM.Brand  ";
                str += "Order by 2  ";
            }

            if (BindType == "2")
            {
                str = " Select PM.CompCode DataID,PM.N_CompCode DataValue from EXPORT_ORDER EO ";
                str += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                str += "     left Join PREMISES PM on PM.PREMISES = SSD.PREMISES ";
                str += "where EO.Job_Buyer ='B' and EO.P_CompCode ='" + Compcode + "'  ";

                if (StyleStatus != "")
                    str += " and SSD.[STATUS] in (" + StyleStatus + ") ";

                if (DateCheck == "1")
                    str += " and SSD.FIRST_DELIVERY_DATE Between '" + DateFrom + "' and '" + DateTo + "' ";

                str += "     and SSD.[STATUS] <> 'Cancelled'  ";
                str += "Group by PM.CompCode,PM.N_CompCode  ";
                str += "Order by 2  ";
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