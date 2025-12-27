using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_Production_Detail_DPR : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
    }
    #region BindGrid
    public void BindGrid(int PoProcessType, string Key_Number)
    {
        try
        {
            string str = string.Empty;
            if (PoProcessType == 5)
            {
                str = "Select poProcessType,Ch_Ord_No challanNo,convert(varchar,Ch_Ord_Dt,106) ChallanDate,Production.compcode,[LineNo].[lineNo],sum(isnull(s1,0)+isnull(s2,0)+isnull(s3,0)+isnull(s4,0)";
                str += "+isnull(s5,0)+isnull(s6,0)+isnull(s7,0)+isnull(s8,0)+isnull(s9,0)+isnull(s10,0)+isnull(s11,0)+isnull(s12,0)+isnull(s13,0)+isnull(s14,0)+isnull(s15,0)) 'Qty' ";
                str += " ,  (Select top(1) STYLENO from Style where id=(select top(1) style from export_order where KEY_NUMBER=KeyNO)) as 'StyleNo' ";
                str += "from Production  inner Join [LineNo] on Production.[lineNo] =  [LineNo].ID   where  ";
                str += " KeyNO ='" + Key_Number + "' and poProcessType=" + PoProcessType + " Group By poProcessType,Ch_Ord_No,Ch_Ord_Dt,Production.compcode,[LineNo].[lineNo],KeyNO";
            }
            else
            {
                str = "Select poProcessType,Ch_Ord_No challanNo,convert(varchar,Ch_Ord_Dt,106) ChallanDate,Production.compcode,'' [lineNo],sum(isnull(s1,0)+isnull(s2,0)+isnull(s3,0)+isnull(s4,0)";
                str += "+isnull(s5,0)+isnull(s6,0)+isnull(s7,0)+isnull(s8,0)+isnull(s9,0)+isnull(s10,0)+isnull(s11,0)+isnull(s12,0)+isnull(s13,0)+isnull(s14,0)+isnull(s15,0)) 'Qty' ";
                str += " ,  (Select top(1) STYLENO from Style where id=(select top(1) style from export_order where KEY_NUMBER=KeyNO)) as 'StyleNo' ";
                str += "from Production  where  ";
                str += " KeyNO ='" + Key_Number + "' and poProcessType=" + PoProcessType + " Group By poProcessType,Ch_Ord_No,Ch_Ord_Dt,Production.compcode,KeyNO";
            }
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                          CommandType.Text, str).Tables[0];
            GrdProdDet.DataSource = dt;
            GrdProdDet.DataBind();
            ((Label)this.Parent.FindControl("lbl_Style")).Text = dt.Rows[0]["StyleNo"].ToString();

            GridFooterItem footerItem = (GridFooterItem)GrdProdDet.MasterTableView.GetItems(GridItemType.Footer)[0];
            Label LblTQty = (Label)footerItem.FindControl("LblTQty");
            LblTQty.Text = dt.Compute("sum(Qty)","1=1").ToString();

        }
        catch
        {

        }

    }
    #endregion

    public void ExportToExcel(int PoProcessType, string Key_Number)
    {
        try
        {
            DataTable dt = new DataTable();

            //Get the data from database into datatable
            #region Get Datattable
            try
            {
                string str = string.Empty;
                str = "Select Ch_Ord_No challanNo,convert(varchar,Ch_Ord_Dt,106) ChallanDate,compcode,[lineNo],sum(isnull(s1,0)+isnull(s2,0)+isnull(s3,0)+isnull(s4,0)";
                str += "+isnull(s5,0)+isnull(s6,0)+isnull(s7,0)+isnull(s8,0)+isnull(s9,0)+isnull(s10,0)+isnull(s11,0)+isnull(s12,0)+isnull(s13,0)+isnull(s14,0)+isnull(s15,0)) 'Qty' ";
                str += "from Production where  ";
                str += " KeyNO ='" + Key_Number + "' and poProcessType=" + PoProcessType + " Group By poProcessType,Ch_Ord_No,Ch_Ord_Dt,compcode,[lineNo]";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                              CommandType.Text, str).Tables[0];
            }
            catch
            {

            }
            #endregion

            //Create a dummy GridView

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition","attachment;filename=Production_Summary(Key_Number=" + Key_Number + ").xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
            GridView1.RenderControl(hw);
            //style to format numbers to string
            string style = @"<style> .textmode { mso-number-format:\@; } </style>";
            Response.Write(style);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();

        }
        catch
        {

        }
    }

}