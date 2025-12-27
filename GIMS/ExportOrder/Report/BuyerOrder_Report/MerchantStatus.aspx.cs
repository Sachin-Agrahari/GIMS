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

public partial class ExportOrder_Reports__BuyerOrder_Report_MerchantStatus : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string UserProfile = Session["UserProfile"].ToString().ToUpper();

        string CompCode = Session["CookieConnection"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "');", true);
    }
    #endregion
    #region Bind All Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCom[] BindDropDownCommon(string Compcode, string Status, string DateFrom, string DateTo
        , string Segment, string Buyer, string Brand, string ProdPremises, string BindType, string Group)
    {

        DataTable dt = new DataTable();
        List<CCom> details = new List<CCom>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "", StyleStatus = "";

            if (Status == "0")
                StyleStatus = "'Hold','Un Shipped','Partial'";

            if (Status == "1")
                StyleStatus = "'Short Shipped','Shipped'";

            if (Status == "2")
                StyleStatus = "'Cancelled'";

            if (BindType == "0")
            {
                str = " Select PM.Id DataID,PM.Alias DataValue from EXPORT_ORDER EO ";
                str += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                str += "     left Join PTY_MT PM on PM.Id = EO.BUYER_NAME ";
                str += "where EO.Job_Buyer ='B' and EO.P_CompCode ='" + Compcode + "'  ";
                str += " AND ('" + Segment + "'  ='All' or  EO.SEGMENTS='" + Segment + "' )";

                if (StyleStatus != "")
                    str += " and SSD.[STATUS] in (" + StyleStatus + ") ";

                if (DateFrom != "")
                    str += " and SSD.FIRST_DELIVERY_DATE Between '" + DateFrom + "' and '" + DateTo + "' ";

                if (Status != "2")
                    str += "     and SSD.[STATUS] <> 'Cancelled'  ";
                else
                    str += "   and EO.ShippedStatus = 2 ";
                str += "Group by PM.Id,PM.Alias  ";
                str += "Order by 2  ";
            }

            if (BindType == "1")
            {
                str = " Select PM.Id DataID,PM.Brand DataValue from EXPORT_ORDER EO ";
                str += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                str += "     left Join Brand PM on PM.Id = EO.Brand ";
                str += "where EO.Job_Buyer ='B' and EO.P_CompCode ='" + Compcode + "' and EO.Buyer_Name='" + Buyer + "'  ";
                str += " AND ('" + Segment + "'  ='All' or  EO.SEGMENTS='" + Segment + "' )";

                if (StyleStatus != "")
                    str += " and SSD.[STATUS] in (" + StyleStatus + ") ";

                if (DateFrom != "")
                    str += " and SSD.FIRST_DELIVERY_DATE Between '" + DateFrom + "' and '" + DateTo + "' ";

                if (Status != "2")
                    str += "     and SSD.[STATUS] <> 'Cancelled'  ";
                str += "Group by PM.Id,PM.Brand  ";
                str += "Order by 2  ";
            }
            if (BindType == "2")
            {

                string str1 = " Select distinct EO.KEY_NUMBER,EOD.STYLE from EXPORT_ORDER EO ";
                str1 += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                str1 += "     Left Join Export_Order_Detail EOD on EOD.EDP_NUMBER = SSD.EDP_NUMBER and EOD.CompCode = SSD.CompCode ";

                str1 += "    where EO.Job_Buyer ='B' and EO.P_CompCode ='" + Compcode + "' and EO.Buyer_Name='" + Buyer + "' ";
                str1 += " AND ('" + Segment + "'  ='All' or  EO.SEGMENTS='" + Segment + "' )";

                if (DateFrom != "")
                    str1 += " and SSD.FIRST_DELIVERY_DATE Between '" + DateFrom + "' and '" + DateTo + "' ";
                if (Brand != "0")
                    str1 += " and EO.Brand = '" + Brand + "' ";
                if (ProdPremises != "")
                    str1 += " and SSD.Premises = '" + ProdPremises + "' ";
                if (Status != "2")
                    str1 += "    and SSD.[STATUS] <> 'Cancelled'  ";




                str = " Select distinct S.Id DataID,S.StyleNo DataValue ,EO.KEY_NUMBER from EXPORT_ORDER EO ";
                str += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                str += "     Left Join Export_Order_Detail EOD on EOD.EDP_NUMBER = SSD.EDP_NUMBER and EOD.CompCode = SSD.CompCode ";
                if (Group == "Y")
                    str += "     left Join Style S on S.id = EO.Style ";
                else
                    str += "     left Join Style S on S.id = EOD.Style ";
                str += " Inner join (" + str1 + ") T On T.KEY_NUMBER = EO.KEY_NUMBER and EOD.STYLE  =T.STYLE ";

                if (StyleStatus != "" && Status != "2")
                    str += " where SSD.[STATUS] in (" + StyleStatus + ") ";
                str += "Group by S.Id,S.StyleNo,EO.KEY_NUMBER ";
                if (Status == "2")
                    str += " HAVING SUM(CASE WHEN SSD.[STATUS] in ('Cancelled') THEN 0 ELSE SSD.FIRST_QUANTITY END) = 0 ";

                str += " Order by 2  ";


                //str = " Select distinct S.Id DataID,S.StyleNo DataValue from EXPORT_ORDER EO ";
                //str += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                //str += "     Left Join Export_Order_Detail EOD on EOD.KEY_NUMBER = SSD.KEY_NUMBER and EOD.CompCode = SSD.CompCode ";
                //if (Group == "Y")
                //    str += "     left Join Style S on S.id = EO.Style ";
                //else
                //    str += "     left Join Style S on S.id = EOD.Style ";

                //str += "    where EO.Job_Buyer ='B' and EO.P_CompCode ='" + Compcode + "' and EO.Buyer_Name='" + Buyer + "' ";
                //str += " AND ('" + Segment + "'  ='All' or  EO.SEGMENTS='" + Segment + "' )";

                //if (StyleStatus != "" && Status != "2")
                //    str += " and SSD.[STATUS] in (" + StyleStatus + ") ";

                //if (DateFrom != "")
                //    str += " and SSD.FIRST_DELIVERY_DATE Between '" + DateFrom + "' and '" + DateTo + "' ";

                //if (Brand != "0")
                //    str += " and EO.Brand = '" + Brand + "' ";

                //if (ProdPremises != "")
                //    str += " and SSD.Premises = '" + ProdPremises + "' ";

                //if (Status != "2")
                //    str += "    and SSD.[STATUS] <> 'Cancelled'  ";
                //str += "Group by S.Id,S.StyleNo,EO.KEY_NUMBER ";

                //if (Status == "2")
                //    str += " HAVING SUM(CASE WHEN SSD.[STATUS] in ('Cancelled') THEN 0 ELSE SSD.FIRST_QUANTITY END) = 0 ";
                //str += " Order by 2  ";

            }

            if (BindType == "3")
            {
                str = " Select SSD.PREMISES DataID,SSD.PREMISES DataValue from EXPORT_ORDER EO ";
                str += "     Left Join STYLE_SIZE_DELIVERY SSD on EO.KEY_NUMBER = SSD.KEY_NUMBER and EO.CompCode = SSD.CompCode ";
                str += "     left Join PREMISES PM on PM.PREMISES = SSD.PREMISES ";
                str += "    where EO.Job_Buyer ='B' and EO.P_CompCode ='" + Compcode + "' and EO.Buyer_Name='" + Buyer + "' ";
                str += " AND ('" + Segment + "'  ='All' or  EO.SEGMENTS='" + Segment + "' )";
                if (StyleStatus != "")
                    str += " and SSD.[STATUS] in (" + StyleStatus + ") ";

                if (DateFrom != "")
                    str += " and SSD.FIRST_DELIVERY_DATE Between '" + DateFrom + "' and '" + DateTo + "' ";

                if (Brand != "0")
                    str += " and EO.Brand = '" + Brand + "' ";

                if (Status != "2")
                    str += "     and SSD.[STATUS] <> 'Cancelled'  ";
                str += "Group by SSD.PREMISES  ";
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