using System;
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

public partial class ExportOrder_Report_POSummary_PO_Revision : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string Key_Number = "";
        if (Request.QueryString["Key_Number"] != null)
        {
            Key_Number = Request.QueryString["Key_Number"].ToString();
        }

        string LoginName = Session["LoginName"].ToString();
        string Compcode = Session["CookieConnection"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "CallMethod", "LoadEvent('" + Key_Number + "','" + LoginName + "','" + Compcode + "')", true);

        //ExportOrder_Report_POSummary_PO_Revision foo = new ExportOrder_Report_POSummary_PO_Revision();

        //    GetReportData(Key_Number);
    }
    #endregion
    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetReportData(string Key_Number)
    {
        string CutOfDate = "20-OCT-2020";

        string RepData = "";
        string StrQuery = "Sp_BindPO_RevisionReport '" + Key_Number + "'";

        StrQuery = " Select Distinct POR.Id,P.Alias Buyer,B.brand,POR.Style,S.STYLENO,EOD.KEY_NUMBER,POR.Vendor_Name COMPANY,";
        StrQuery += " convert(varchar(15),File_Date,106) UpdationDate,";
        StrQuery += " Count(*) Over (Partition By P.Alias,B.brand,POR.Style,S.STYLENO,EOD.KEY_NUMBER) As CountPO ,sm.[user] Merchant,";
        StrQuery += " POR.COMPANY Customer	,POR.Order_no PONo,POR.First_Cost,POR.Dept,POR.Collection,POR.Floor_Set,POR.Selling_Channel,";
        StrQuery += " POR.Comments from Buyer_Po_Revision  POR ";
        StrQuery += " Left join Export_Order  EO  On  POR.Key_number=EO.KEY_NUMBER ";
        StrQuery += " Left join (Select Style,PONUMBER,Key_Number from Export_Order_Detail";
        StrQuery += " Group by Style,PONUMBER,Key_Number";
        StrQuery += " )  EOD  On POR.Order_no=EOD.PONUMBER and POR.Key_number=EOD.KEY_NUMBER";
        StrQuery += " Left join PTY_MT  P  On  EO.BUYER_NAME=P.Id";
        StrQuery += " Left join Brand   B  On  EO.brand=B.Id";
        StrQuery += " Left join Style   S  On  EOD.Style=S.Id";
        StrQuery += " Left Join User_right        sm on sm.id = eo.merchandiser ";
        StrQuery += " where EOD.KEY_NUMBER is not null ";
        StrQuery += " And POR.KEY_NUMBER='" + Key_Number + "' and File_Date >= '" + CutOfDate + "'";
        StrQuery += " and ISNULL(POR.Revised,'N')<>'Y'";
        StrQuery += " Order by  P.Alias,B.brand,POR.Style,S.STYLENO,EOD.KEY_NUMBER";

        DataTable dt = new DataTable();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        Con.Open();
        SqlDataAdapter da = new SqlDataAdapter(StrQuery, Con);
        da.Fill(dt);
        RepData = HTMLDataBoth(dt);



        StrQuery = " Select Distinct POR.Id,P.Alias Buyer,B.brand,POR.Style,S.STYLENO,EOD.KEY_NUMBER,POR.Vendor_Name COMPANY,";
        StrQuery += " convert(varchar(15),File_Date,106) UpdationDate,";
        StrQuery += " Count(*) Over (Partition By P.Alias,B.brand,POR.Style,S.STYLENO,EOD.KEY_NUMBER) As CountPO ,sm.[user] Merchant,";
        StrQuery += " POR.COMPANY Customer	,POR.Order_no PONo,POR.First_Cost,POR.Dept,POR.Collection,POR.Floor_Set,POR.Selling_Channel,";
        StrQuery += " POR.Comments from Buyer_Po_Revision  POR ";
        StrQuery += " Left join Export_Order  EO  On  POR.Key_number=EO.KEY_NUMBER ";
        StrQuery += " Left join (Select Style,PONUMBER,Key_Number from Export_Order_Detail";
        StrQuery += " Group by Style,PONUMBER,Key_Number";
        StrQuery += " )  EOD  On POR.Order_no=EOD.PONUMBER and POR.Key_number=EOD.KEY_NUMBER";
        StrQuery += " Left join PTY_MT  P  On  EO.BUYER_NAME=P.Id";
        StrQuery += " Left join Brand   B  On  EO.brand=B.Id";
        StrQuery += " Left join Style   S  On  EOD.Style=S.Id";
        StrQuery += " Left Join User_right        sm on sm.id = eo.merchandiser ";
        StrQuery += " where EOD.KEY_NUMBER is null  and File_Date >= '" + CutOfDate + "'";
        StrQuery += " and ISNULL(POR.Revised,'N')<>'Y'";
     //    StrQuery += " And POR.KEY_NUMBER='" + Key_Number + "'";
        StrQuery += " Order by  P.Alias,B.brand,POR.Style,S.STYLENO,EOD.KEY_NUMBER";

        da = new SqlDataAdapter(StrQuery, Con);
        dt = new DataTable();
        da.Fill(dt);
        RepData = RepData + "<br/><hr><b> Mismatch Records </b><br/><br/>" + HTMLDataPO(dt);



        Con.Close();

        return RepData;

    }
    #endregion
    #region Save/Update Record
    [WebMethod]
    public static int SaveRecord(Tabledata1[] Tabledata1, Tabledata2[] Tabledata2, string Key_Number, string LoginName, string Compcode)
    {
        string Compname = HttpContext.Current.Request.UserHostAddress;
        int Ret = 0;
        foreach (Tabledata1 Row in Tabledata1.ToList())
        {
            string StrQ = " Update Buyer_Po_Revision set ";
            StrQ += " Revised_Date=(case when isnull(Revised_Date,'')='' then Getdate() else  Revised_Date end) ";
            StrQ += " ,Revised='" + Row.RevisedStatus + "',UserName='" + LoginName + "',ComputerName='" + Compname + "'";
            StrQ += " Where Id='" + Row.TblId + "'";

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            con.Open();
            SqlCommand Cmd = new SqlCommand(StrQ, con);

            Ret += Cmd.ExecuteNonQuery();

        }

        foreach (Tabledata2 Row in Tabledata2.ToList())
        {
            string StrQ = " Update Buyer_Po_Revision set ";
            StrQ += " Revised_Date=(case when isnull(Revised_Date,'')='' then Getdate() else  Revised_Date end) ";
            StrQ += " ,Revised='" + Row.RevisedStatus + "',UserName='" + LoginName + "',ComputerName='" + Compname + "'";
            StrQ += " Where Id='" + Row.TblId + "'";

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            con.Open();
            SqlCommand Cmd = new SqlCommand(StrQ, con);

            Ret += Cmd.ExecuteNonQuery();

        }


        return Ret;
    }

    public class Tabledata1
    {
        public string TblId { get; set; }
        public string RevisedStatus { get; set; }

    }
    public class Tabledata2
    {
        public string TblId { get; set; }
        public string RevisedStatus { get; set; }

    }
    #endregion

    public static string HTMLDataBoth(DataTable dt)
    {
        StringBuilder Str = new StringBuilder();
        Str.Append("<div style='height:250px;overflow-y:auto'>");
        Str.Append("<table id='TblPORevision1' class='G_FixedTableHeader' border=1 cellpadding=3 width=100% ");
        Str.Append(" style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
        Str.Append("<thead>");
        Str.Append("<tr>");
        Str.Append("<th nowrap align=left>Buyer</th>");
        Str.Append("<th nowrap align=left>Brand</th>");
        Str.Append("<th nowrap align=left>Style#</th>");
        Str.Append("<th nowrap align=left>GIMS Style#</th>");
        Str.Append("<th nowrap align=left>GIMS Key#</th>");
        Str.Append("<th nowrap align=left>Company</th>");
        Str.Append("<th nowrap align=left>Updation Dt.</th>");
        Str.Append("<th nowrap align=left>Customer</th>");
        Str.Append("<th nowrap align=left>PO#</th>");
        Str.Append("<th nowrap align=right>First Cost</th>");
        Str.Append("<th nowrap align=left>Dept</th>");
        Str.Append("<th nowrap align=left>Collection</th>");
        Str.Append("<th nowrap align=left>Floor Set</th>");
        Str.Append("<th nowrap align=left>Selling Channel</th>");
        Str.Append("<th align=left>Comments</th>");
        Str.Append("<th align=left>Revised</th>");
        Str.Append("</tr>");
        Str.Append("</thead>");
        Str.Append("<tbody>");
        string GroupMerchant = "";
        string GroupBuyer = "";
        int RowNo = 1;
        foreach (DataRow dRow in dt.Rows)
        {
            string Rowspan = dRow["CountPO"].ToString();
            string Merchant = dRow["Merchant"].ToString();

            if (GroupMerchant != Merchant)
            {
                Str.Append("<tr>");
                Str.Append("<td nowrap align=Left colspan=15>" + Merchant + "</td>");
                Str.Append("</tr>");
            }



            Str.Append("<tr>");
            string NewGroup = dRow["Buyer"].ToString() + dRow["brand"].ToString() + dRow["Style"].ToString() + dRow["STYLENO"].ToString() + dRow["KEY_NUMBER"].ToString();
            if (GroupBuyer != NewGroup)
            {
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + " style='vertical-align:top'>" + dRow["Buyer"].ToString() + "</td>");
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + " style='vertical-align:top'>" + dRow["brand"].ToString() + "</td>");
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + " style='vertical-align:top'>" + dRow["Style"].ToString() + "</td>");
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + " style='vertical-align:top'>" + dRow["STYLENO"].ToString() + "</td>");
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + " style='vertical-align:top'>" + dRow["KEY_NUMBER"].ToString() + "</td>");
            }

            Str.Append("<td nowrap align=Left>" + dRow["COMPANY"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["UpdationDate"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Customer"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["PONo"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["First_Cost"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Dept"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Collection"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Floor_Set"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Selling_Channel"].ToString() + "</td>");
            Str.Append("<td  align=Left>" + dRow["Comments"].ToString() + "</td>");


            Str.Append("<td nowrap align=Left>");

            Str.Append("<input type='hidden' id='HMainId1-" + RowNo + "' value=" + dRow["Id"].ToString() + ">");
            Str.Append("<input type='checkbox' id='ChkSel1-" + RowNo + "' style='display:none''>");
            Str.Append("<select id='DDLRevisedStatus1-" + RowNo + "' style='width:99%;' onchange='RevisedStatusChange1(" + RowNo + ");'>'");
            Str.Append("<option value='Y'>Y</option>");
            Str.Append("<option value='N' selected='selected'>N</option>");
            Str.Append(" </select>");
            Str.Append("</td>");

            Str.Append("</tr>");
            GroupMerchant = Merchant;
            GroupBuyer = NewGroup;
            RowNo += 1;
        }

        Str.Append("</tbody>");
        Str.Append("</table>");
        Str.Append("</div>");
        return Str.ToString();

    }
    public static string HTMLDataPO(DataTable dt)
    {
        StringBuilder Str = new StringBuilder();
        Str.Append("<div style='height:250px;overflow-y:auto'>");
        Str.Append("<table id='TblPORevision2' class='G_FixedTableHeader' border=1 cellpadding=3 width=100% ");
        Str.Append(" style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
        Str.Append("<thead>");
        Str.Append("<tr>");
        Str.Append("<th nowrap align=left>Buyer</th>");
        Str.Append("<th nowrap align=left>Brand</th>");
        Str.Append("<th nowrap align=left>Style#</th>");
        Str.Append("<th nowrap align=left>GIMS Style#</th>");
        Str.Append(" <th nowrap align=left>GIMS Key#</th>");
        Str.Append("<th nowrap align=left>Company</th>");
        Str.Append("<th nowrap align=left>Updation Dt.</th>");
        Str.Append("<th nowrap align=left>Customer</th>");
        Str.Append("<th nowrap align=left>PO#</th>");
        Str.Append("<th nowrap align=right>First Cost</th>");
        Str.Append("<th nowrap align=left>Dept</th>");
        Str.Append("<th nowrap align=left>Collection</th>");
        Str.Append("<th nowrap align=left>Floor Set</th>");
        Str.Append("<th nowrap align=left>Selling Channel</th>");
        Str.Append("<th align=left>Comments</th>");
        Str.Append("<th align=left>Revised</th>");
        Str.Append("</tr>");
        Str.Append("</thead>");
        Str.Append("<tbody>");
        string GroupMerchant = "";
        string GroupBuyer = "";
        int RowNo = 1;
        foreach (DataRow dRow in dt.Rows)
        {
            string Rowspan = dRow["CountPO"].ToString();
            string Merchant = dRow["Merchant"].ToString();

            if (GroupMerchant != Merchant)
            {
                Str.Append("<tr>");
                Str.Append("<td nowrap align=Left colspan=15>" + Merchant + "</td>");
                Str.Append("</tr>");
            }



            Str.Append("<tr>");
            string NewGroup = dRow["Buyer"].ToString() + dRow["brand"].ToString() + dRow["Style"].ToString() + dRow["STYLENO"].ToString() + dRow["KEY_NUMBER"].ToString();
            if (GroupBuyer != NewGroup)
            {
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + ">" + dRow["Buyer"].ToString() + "</td>");
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + ">" + dRow["brand"].ToString() + "</td>");
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + ">" + dRow["Style"].ToString() + "</td>");
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + ">" + dRow["STYLENO"].ToString() + "</td>");
                Str.Append("<td nowrap align=Left rowspan=" + Rowspan + ">" + dRow["KEY_NUMBER"].ToString() + "</td>");
            }

            Str.Append("<td nowrap align=Left>" + dRow["COMPANY"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["UpdationDate"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Customer"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["PONo"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["First_Cost"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Dept"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Collection"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Floor_Set"].ToString() + "</td>");
            Str.Append("<td nowrap align=Left>" + dRow["Selling_Channel"].ToString() + "</td>");
            Str.Append("<td  align=Left>" + dRow["Comments"].ToString() + "</td>");

            Str.Append("<td nowrap align=Left>");

            Str.Append("<input type='hidden' id='HMainId2-" + RowNo + "' value=" + dRow["Id"].ToString() + ">");
            Str.Append("<input type='checkbox' id='ChkSel2-" + RowNo + "' style='display:none''>");
            Str.Append("<select id='DDLRevisedStatus2-" + RowNo + "' style='width:99%;' onchange='RevisedStatusChange2(" + RowNo + ");'>'");
            Str.Append("<option value='Y'>Y</option>");
            Str.Append("<option value='N' selected='selected'>N</option>");
            Str.Append(" </select>");
            Str.Append("</td>");

            Str.Append("</tr>");
            GroupMerchant = Merchant;
            GroupBuyer = NewGroup;
            RowNo += 1;
        }
        Str.Append("</tbody>");
        Str.Append("</table>");
        Str.Append("</div>");
        return Str.ToString();

    }

}