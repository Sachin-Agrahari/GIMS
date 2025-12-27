using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_IE_STOCKREPORT_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region Bind All Dropdown
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    public static CDropDown[] BindDropDownItem(string BindType, string Item, string Type, string Size, string Brand, string Premises, string Date)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Sp_IE_Stock_Data " + BindType + ",'" + Item + "','" + Type + "','" + Size + "','" + Brand + "','" + Premises + "','" + Date + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();

            details.Add(DropDownDet);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }

    }
    #endregion
    #region BindGrid
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindGrid(string BindType, string Item, string Type, string Size, string Brand, string Premises, string Date, string StockType)
    {
      //  string strtable = "";
        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();



        string str = "Sp_IE_Stock_Data " + BindType + ",'" + Item + "','" + Type + "','" + Size + "','" + Brand + "','" + Premises + "','" + Date + "','" + StockType + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        //strtable = "  <table id='Tblmain'  border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '> ";

        //strtable += " <tr style='background-color: #C0C0C0;border-bottom: 2px solid #000;' class='tablehead'> ";
        //strtable += " <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>IE_Item</th>";
        //strtable += " <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:200px; width=200px'>Type</th>";
        //strtable += " <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Size</th>";
        //strtable += " <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Brand</th>";


        //for (int i = 8; i < dt.Columns.Count; i++)
        //{
        //    strtable += " <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=20px>" + dt.Columns[i].ColumnName + "</th>";

        //}
        //strtable += " </tr> ";


        //for (int i = 0; i < dt.Rows.Count; i++)
        //{
        //    strtable += " <tr> ";
        //    strtable += " <td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dt.Rows[i]["ACCESSORY"] + " </td>";
        //    strtable += " <td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'  >" + dt.Rows[i]["TYPE"] + "</td>";
        //    strtable += " <td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' >" + dt.Rows[i]["Size"] + "</td>";
        //    strtable += " <td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' >" + dt.Rows[i]["ColorName"] + "</td>";

        //    for (int j = 8; j < dt.Columns.Count; j++)
        //    {
        //        string Compcode = dt.Columns[j].ColumnName;
        //        string Accid = (dt.Rows[i]["AccID"].ToString() == "" ? "0" : dt.Rows[i]["AccID"].ToString());
        //        string Colourid = (dt.Rows[i]["Colorid"].ToString() == "" ? "0" : dt.Rows[i]["Colorid"].ToString());
        //        string Sizeid = (dt.Rows[i]["SizeID"].ToString() == "" ? "0" : dt.Rows[i]["SizeID"].ToString());
        //        string TypeID = (dt.Rows[i]["TypeID"].ToString() == "" ? "0" : dt.Rows[i]["TypeID"].ToString());

        //        string URL = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=0&Key_Number=0&Fab_ID=" + Accid + "&PrintID=0&ColorID=" + Colourid + "&QualityID=&MType=A&Size=" + Sizeid + "&AccType=" + TypeID + "&Filter=&Process=&Import=&Units=&compcode=" + Compcode + "&Date=" + Date + "";

        //        strtable += " <td align='right' valign='right' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; '> <a  style='cursor: pointer;' herf=\"#\"  onClick=\"" + URL + "','ieSTOCK +" + i + "','width=1100,height=600,Left=100 ,Top=100, scrollbars=yes,resizable=yes')\"> " + dt.Rows[i][j].ToString() + " </a></td>";

        //    }

        //    strtable += " </tr> ";

        //}
        //strtable += " </table> ";


        StringBuilder st = new StringBuilder();

        st.AppendLine("  <table id='Tblmain'  border='0' cellspacing='0' cellpadding='3'  class='cell-border tblGD' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width:100% '> ");

        st.AppendLine(" <thead border='1'  > <tr style='background-color: #C0C0C0;border-bottom: 2px solid #000;' class='tablehead'> ");
        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>IE_Item</th>");
        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:200px; width=200px'>Type</th>");
        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Size</th>");
        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=80px>Brand</th>");


        for (int i = 8; i < dt.Columns.Count; i++)
        {
            st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=20px>" + dt.Columns[i].ColumnName + "</th>");
        }

        st.AppendLine(" <th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' width=20px>Total</th>");

        st.AppendLine(" </tr> </thead> <tbody> ");


        for (int i = 0; i < dt.Rows.Count; i++)
        {
            st.AppendLine(" <tr> ");
            st.AppendLine(" <td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'>" + dt.Rows[i]["ACCESSORY"] + " </td>");
            st.AppendLine(" <td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;'  >" + dt.Rows[i]["TYPE"] + "</td>");
            st.AppendLine(" <td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' >" + dt.Rows[i]["Size"] + "</td>");
            st.AppendLine(" <td align='left' valign='left' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' >" + dt.Rows[i]["ColorName"] + "</td>");

            float Tot = 0;
            string Compcode = "";
            string Accid = "";
            string Colourid = "";
            string Sizeid = "";
            string TypeID = "";
            string URL = "";
            Accid = (dt.Rows[i]["AccID"].ToString() == "" ? "0" : dt.Rows[i]["AccID"].ToString());
            Colourid = (dt.Rows[i]["Colorid"].ToString() == "" ? "0" : dt.Rows[i]["Colorid"].ToString());
            Sizeid = (dt.Rows[i]["SizeID"].ToString() == "" ? "0" : dt.Rows[i]["SizeID"].ToString());
            TypeID = (dt.Rows[i]["TypeID"].ToString() == "" ? "0" : dt.Rows[i]["TypeID"].ToString());

            for (int j = 8; j < dt.Columns.Count; j++)
            {
                Tot += float.Parse((dt.Rows[i][j].ToString() == "" ? "0" : dt.Rows[i][j].ToString()));
                Compcode = dt.Columns[j].ColumnName;

                URL = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=0&Key_Number=0&Fab_ID=" + Accid + "&PrintID=0&ColorID=" + Colourid + "&QualityID=&MType=A&Size=" + Sizeid + "&AccType=" + TypeID + "&Filter=&Process=&Import=&Units=&compcode=" + Compcode + "&Date=" + Date + "&IE=1&StockType=" + StockType + "";

                st.AppendLine(" <td align='right' valign='right' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; '> <u> <a  style='cursor: pointer;' herf=\"#\"  onClick=\"" + URL + "','ieSTOCK +" + i + "','width=1100,height=600,Left=100 ,Top=100, scrollbars=yes,resizable=yes')\"> " + dt.Rows[i][j].ToString() + " </a> </u> </td>");

            }
            Compcode = "";
            URL = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=0&Key_Number=0&Fab_ID=" + Accid + "&PrintID=0&ColorID=" + Colourid + "&QualityID=&MType=A&Size=" + Sizeid + "&AccType=" + TypeID + "&Filter=&Process=&Import=&Units=&compcode=" + Compcode + "&Date=" + Date + "&IE=1&StockType=" + StockType + "";
            st.AppendLine(" <td align='right' valign='right' style='font-weight: normal;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; '> <u> <a  style='cursor: pointer;' herf=\"#\"  onClick=\"" + URL + "','ieSTOCK +" + i + "','width=1100,height=600,Left=100 ,Top=100, scrollbars=yes,resizable=yes')\"> " + Tot + " </a> </u> </td>");

            st.AppendLine(" </tr> ");

        }
        st.AppendLine(" </tbody></table> ");

        return st.ToString();
    }

    #endregion
}