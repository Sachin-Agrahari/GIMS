using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Telerik.Web.UI;
using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System.IO;

public partial class TandAapproval_ProductionDetail_UC : System.Web.UI.UserControl
{
    string Dept = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    //public void FillData(string Key_Number, string Department)
    //{
    //    try
    //    {
    //        DataTable dtt = new DataTable();
    //        string strSelect = " Select Row_Number() over (Order By Premises,convert(dATE,Plandate,106) )Srno,convert(varchar(20),Plandate,106) PlanDate,Department, ";
    //        strSelect += "  (Select top(1) STYLENO from Style where id=(select top(1) style from export_order where KEY_NUMBER= S.Key_Number)) as 'StyleNo' , ";
    //        strSelect += " Premises,Line_no,ProdQty Qty,DayCost Cost,round(DayCost/case when ProdQty = 0 then 1 else  ProdQty end,2)  Avg,(Select count(*) from ";
    //        strSelect += " Export_Order where ShippedStatus  =1 and Key_Number = S.Key_Number) Status,OrderQty, ShippedQty from  LINKER.dbo.IE_Cst_Summary S inner Join dbo.OrderCalcQty on OrderCalcQty.Key_number = S.Key_Number where ";
    //        strSelect += "  S.Key_Number = '" + Key_Number + "' and Department =  case when '" + Department + "' like 'EMBROIDERY%' then 'EMBROIDERY' else '" + Department + "' end  Order by Premises,convert(dATE,Plandate,106)  ";
    //        dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
    //         CommandType.Text, strSelect).Tables[0];
    //        GVProductionDetail.DataSource = dtt;
    //        GVProductionDetail.DataBind();

    //        ((Label)this.Parent.FindControl("lbl_Style")).Text = dtt.Rows[0]["StyleNo"].ToString();
    //        ViewState["Style"] = dtt.Rows[0]["StyleNo"].ToString();

    //        float Cost = 0, ProdQty = 0, Rate = 0, SumOFCost = 0;
    //        foreach (GridDataItem item in GVProductionDetail.MasterTableView.Items)
    //        {
    //            Cost += Convert.ToSingle(item["Cost"].Text);
    //            ProdQty += Convert.ToSingle(item["Qty"].Text);
    //        }
    //        LblTotalCost.Text = Cost.ToString();
    //        float ShippedQty = Convert.ToSingle(dtt.Rows[0]["ShippedQty"].ToString());
    //        float OrderQty = Convert.ToSingle(dtt.Rows[0]["OrderQty"].ToString());

    //        DataTable dt = new DataTable();
    //        strSelect = "Select * from BuyerCostCls where Department ='" + Department + "'";
    //        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
    //        CommandType.Text, strSelect).Tables[0];
    //        if (dt.Rows.Count > 0)
    //        {
    //            LblExtra.Text = ((Convert.ToSingle(dt.Rows[0]["Per"].ToString()) * Cost) / 100).ToString();
    //            lblTotal.Text = (Cost + Convert.ToSingle(LblExtra.Text)).ToString();

    //            if (dtt.Rows[0]["Status"].ToString() == "0")
    //            {
    //                if (OrderQty > ProdQty)
    //                {
    //                    Rate = (Cost + Convert.ToSingle(LblExtra.Text)) / ProdQty;
    //                }
    //                else
    //                {
    //                    Rate = (Cost + Convert.ToSingle(LblExtra.Text)) / OrderQty;
    //                }
    //                SumOFCost = Rate * OrderQty;
    //            }
    //            else
    //            {
    //                if (ShippedQty > ProdQty)
    //                {
    //                    if (ProdQty == 0)
    //                        Rate = 0;
    //                    else
    //                        Rate = (Cost + Convert.ToSingle(LblExtra.Text)) / ProdQty;
    //                }
    //                else
    //                {
    //                    Rate = (Cost + Convert.ToSingle(LblExtra.Text)) / ShippedQty;
    //                }
    //                SumOFCost = Rate * ShippedQty;
    //            }

    //            LblTotalCost.Text = Cost.ToString();

    //            lblPer.Text = dt.Rows[0]["Per"].ToString();
    //            lblFixed.Text = dt.Rows[0]["Fixed"].ToString();
    //            lblAvg.Text = (Math.Round(Rate + Convert.ToSingle(dt.Rows[0]["Fixed"].ToString()), 2)).ToString();

    //            LblTotQty.Text = Convert.ToSingle(ProdQty).ToString();

    //            lblAvg.ToolTip = "Rate+Fixed";
    //            lblTotal.ToolTip = "(Cost + Extra)";
    //            LblTotQty.ToolTip = "ProductQty";
    //            LblTotalCost.ToolTip = "Cost";
    //        }
    //    }
    //    catch { }
    //}

    //protected void GVProductionDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    //{

    //}

    //float Cost, Qty, CostPerPCS;

    //protected void GVProductionDetail_ItemDataBound(object sender, GridItemEventArgs e)
    //{
    //    if (e.Item is GridDataItem)
    //    {
    //        GridDataItem dataItem = e.Item as GridDataItem;
    //        float fieldValue = float.Parse(dataItem["Cost"].Text);
    //        try
    //        { Cost += fieldValue; }
    //        catch { }

    //        if (dataItem["Line_no"].Text != "Fabric" || dataItem["Line_no"].Text != "FABRIC")
    //        {
    //            float QtyValue = float.Parse(dataItem["Qty"].Text);
    //            try
    //            { Qty += QtyValue; }
    //            catch { }
    //        }

    //        float CostPerPCSValue = float.Parse(dataItem["CostPerPCS"].Text);
    //        try
    //        { CostPerPCS += CostPerPCSValue; }
    //        catch { }
    //    }
    //    if (e.Item is GridFooterItem)
    //    {
    //        GridFooterItem footerItem = e.Item as GridFooterItem;
    //        footerItem["Premises"].Text = "Total: ";
    //        footerItem["Cost"].Text = Cost.ToString();
    //        footerItem["Qty"].Text = Qty.ToString();
    //        //  footerItem["CostPerPCS"].Text = CostPerPCS.ToString();

    //        Cost = 0;
    //        Qty = 0;
    //        CostPerPCS = 0;
    //    }
    //}

    //public void ExportToExcel(string Key_Number, string Department)
    //{
    //    try
    //    {


    //        //Get the data from database into datatable
    //        #region Get Datattable
    //        DataTable dt = new DataTable();
    //        string strSelect = " Select Row_Number() over (Order By Premises,convert(dATE,Plandate,106) )Srno,convert(varchar(20),Plandate,106) PlanDate,Department, ";
    //        strSelect += " Premises,Line_no,ProdQty Qty,DayCost Cost,round(DayCost/case when ProdQty = 0 then 1 else  ProdQty end,2)  Avg,(Select count(*) from ";
    //        strSelect += " Export_Order where ShippedStatus  =1 and Key_Number = S.Key_Number) Status,OrderQty, ShippedQty from  LINKER.dbo.IE_Cst_Summary S inner Join dbo.OrderCalcQty on OrderCalcQty.Key_number = S.Key_Number where ";
    //        strSelect += "  S.Key_Number = '" + Key_Number + "' and Department =  case when '" + Department + "' like 'EMBROIDERY%' then 'EMBROIDERY' else '" + Department + "' end  Order by Premises,convert(dATE,Plandate,106)  ";

    //        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
    //  CommandType.Text, strSelect).Tables[0];

    //        dt.Columns["Srno"].ColumnName = "S. No.";
    //        dt.Columns["PlanDate"].ColumnName = "Date";
    //        dt.Columns["Premises"].ColumnName = "Permises";
    //        dt.Columns["Line_no"].ColumnName = "Line No";
    //        dt.Columns["Avg"].ColumnName = "Cost Per PCS";

    //        dt.Columns.Remove("Department");
    //        dt.Columns.Remove("Status");
    //        dt.Columns.Remove("OrderQty");
    //        dt.Columns.Remove("ShippedQty");

    //        #endregion

    //        //Create a dummy GridView

    //        GridView GridView1 = new GridView();
    //        GridView1.AllowPaging = false;
    //        GridView1.DataSource = dt;
    //        GridView1.DataBind();

    //        Response.Clear();
    //        Response.Buffer = true;
    //        Response.AddHeader("content-disposition",
    //         "attachment;filename=Production_Detailed_Summary(Key_Number=" + Key_Number + ").xls");

    //        Response.Charset = "";
    //        Response.ContentType = "application/vnd.ms-excel";
    //        StringWriter sw = new StringWriter();
    //        HtmlTextWriter hw = new HtmlTextWriter(sw);
    //        GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
    //        //for (int i = 0; i < GridView1.Rows.Count; i++)
    //        //{
    //        //    //Apply text style to each Row
    //        //    GridView1.Rows[i].Attributes.Add("class", "textmode");
    //        //}

    //        GridView1.RenderControl(hw);
    //        //style to format numbers to string
    //        string style = @"<style> .textmode { mso-number-format:\@; } </style>";
    //        Response.Write(style);
    //        Response.Output.Write(sw.ToString());
    //        Response.Flush();
    //        Response.End();

    //    }
    //    catch
    //    {

    //    }
    //}

    //protected void lnkbtn_Date_Click(object sender, EventArgs e)
    //{
    //    LinkButton lnkbtn = (LinkButton)sender;
    //    GridDataItem gvItem = (GridDataItem)lnkbtn.NamingContainer;
    //    Label lbl_Premises = (Label)gvItem.FindControl("lbl_Premises");

    //    string Date = lnkbtn.Text;
    //    string Dept = Request.QueryString["Department"].ToString();

    //    string url = "Popup/ProductionManPowerStatus.aspx?Date=" + Date + "&Dept=" + Dept + "&Premises=" + lbl_Premises.Text + "&Style=" + ViewState["Style"].ToString() + "";

    //    string s = "window.open('" + url + "', 'popup_ProdutionManPowerStatus', 'width=700,height=600,left=100,top=100,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";


    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", s, true);
    //}


    //protected void lnkbtn_LineNo_Click(object sender, EventArgs e)
    //{
    //    LinkButton lnkbtn_LineNo = (LinkButton)sender;
    //    GridDataItem gvItem = (GridDataItem)lnkbtn_LineNo.NamingContainer;
    //    Label lbl_Premises = (Label)gvItem.FindControl("lbl_Premises");
    //    LinkButton lnkbtn_Date = (LinkButton)gvItem.FindControl("lnkbtn_Date");

    //    string Date = lnkbtn_Date.Text;
    //    string Dept = Request.QueryString["Department"].ToString();

    //    string url = "Popup/ProductionManPowerStatus.aspx?Date=" + Date + "&Dept=" + Dept + "&Premises=" + lbl_Premises.Text + "&Style=" + ViewState["Style"].ToString() + "&Lineno=" + lnkbtn_LineNo.Text + "";
    //    string s = "window.open('" + url + "', 'popup_ProdutionMfanPowerStatus', 'width=700,height=600,left=100,top=100,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";

    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", s, true);
    //}

    public void FillData(string Key_Number, string Department)
    {
        Dept = Department;
        string style = "";
        try
        {
            style = ((Label)this.Page.FindControl("lbl_Style")).Text;
        }
        catch
        {
        }
        try
        {
            DataTable dtt = new DataTable();
            string strSelect = " Select Row_Number() over (Order By Premises,convert(dATE,Plandate,106) )Srno,convert(varchar(20),Plandate,106) PlanDate,Department, ";
            strSelect += "  (Select top(1) STYLENO from Style where id=(select top(1) style from export_order where KEY_NUMBER= S.Key_Number)) as 'StyleNo' , ";
            strSelect += " Premises,Line_no,ProdQty Qty,DayCost Cost, cast(round(DayCost/case when ProdQty = 0 then 1 else  ProdQty end,2) as varchar(10))  Avg,(Select count(*) from ";
            strSelect += " Export_Order where ShippedStatus  =1 and Key_Number = S.Key_Number) Status,OrderQty, ShippedQty from  LINKER.dbo.IE_Cst_Summary S inner Join dbo.OrderCalcQty on OrderCalcQty.Key_number = S.Key_Number where ";
            strSelect += "  S.Key_Number = '" + Key_Number + "' and Department =  case when '" + Department + "' like 'EMBROIDERY%' then 'EMBROIDERY' else '" + Department + "' end  Order by Premises,convert(dATE,Plandate,106)  ";
            dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, strSelect).Tables[0];

            DataTable Dt = AddTotalRow(dtt);
            //DataTable Dt = dtt;
            Label lbl_StyleNo = new Label();
            try
            {
                lbl_StyleNo = (Label)this.Parent.FindControl("lbl_Style");
                lbl_StyleNo.Text = Dt.Rows[0]["StyleNo"].ToString();
            }
            catch
            {
            }

            string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
            str += "<tr><td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  > Premises  </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > S.No  </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Date </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Line No </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Cost </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Qty </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >Avg Cost</td> ";
            str += "</tr><tr> ";

            string Premises = "";
            string LineNO = "";
            HTotCost.Value = "0";
            hTotQty.Value = "0";
            if (Dt.Rows.Count > 0)
            {
                string URL_EmpDetail = "javascript:window.open('../TandAapproval/Popup/ProductionManPowerStatus.aspx?Dept=" + Dept + "";

                for (int i = 0; i < Dt.Rows.Count; i++)
                {



                    if (i != 0)//Grouping of Permises(Rowspan exculde first row)
                    {
                        if (Dt.Rows[i]["Premises"].ToString() == Premises)//Grouping of Permises                        
                        {
                            str += "<tr>  ";
                        }
                        else
                        {
                            Premises = Dt.Rows[i]["Premises"].ToString();
                            LineNO = Dt.Rows[i]["Line_no"].ToString();
                            DataView dv = new DataView(Dt);//For getting Grouping row count
                            dv.RowFilter = "Premises='" + Premises + "'";
                            string rowspan_count = "";
                            if (LineNO.Trim() != "<b>Total</b>" && LineNO.Trim() != "<b>Grand Total</b>" && LineNO.Trim() != "<b>(Extra 20%)</b>" && LineNO.Trim() != "<b>Total Cost</b>")
                            {
                                rowspan_count = dv.Count.ToString();
                                str += "<tr >";
                                if (rowspan_count == "0")
                                    str += " <td style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["Premises"].ToString() + " </td> ";
                                else
                                    str += " <td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["Premises"].ToString() + " </td> ";

                            }
                            else if (LineNO.Trim() == "<b>Total</b>")
                            {
                                rowspan_count = "1";
                                str += "<tr style='background:#bfacba' >";
                                str += " <td  rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px;' >  " + Dt.Rows[i]["Premises"].ToString() + " </td> ";

                                HTotCost.Value = (Convert.ToInt64(HTotCost.Value) + Convert.ToInt64(Dt.Rows[i]["Cost"])).ToString();
                                hTotQty.Value = (Convert.ToInt64(hTotQty.Value) + Convert.ToInt64(Dt.Rows[i]["Qty"])).ToString();

                            }

                            else
                            {
                                rowspan_count = "1";
                                str += "<tr style='background:#bfbbbb' >";
                                str += " <td  rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px;' >  " + Dt.Rows[i]["Premises"].ToString() + " </td> ";

                            }


                        }
                    }

                    else
                    {
                        Premises = Dt.Rows[i]["Premises"].ToString();
                        LineNO = Dt.Rows[i]["Line_no"].ToString();
                        DataView dv = new DataView(Dt);//For getting Grouping row count
                        dv.RowFilter = "Premises='" + Premises + "'";
                        string rowspan_count = "";
                        rowspan_count = dv.Count.ToString();
                        str += " <td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["Premises"].ToString() + " </td> ";

                    }
                    str += "  <td  style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["Srno"].ToString() + " </td>";
                    str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises=" + Dt.Rows[i]["Premises"].ToString() + "&Lineno=" + Dt.Rows[i]["Line_no"].ToString() + "&Style=" + lbl_StyleNo.Text + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + Dt.Rows[i]["PlanDate"].ToString() + "</a></td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Dt.Rows[i]["Line_no"].ToString() + "</td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + Dt.Rows[i]["Cost"].ToString() + "  </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Dt.Rows[i]["Qty"].ToString() + " </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Dt.Rows[i]["AVg"].ToString() + " </td></tr>";


                }

                AddTotalCostRow(Dt);

                str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px' >   </td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px' >   </td>";
                str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > <b>Total produced </b></td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HTotCost.Value + "  </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + hTotQty.Value + " </td>";


                if (HShipqty.Value == "0")
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(Convert.ToDecimal(HTotCost.Value) / Convert.ToDecimal(hTotQty.Value), 0) + "</td>";
                else
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
                str += "</tr>";
                str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px ' >   </td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px' >   </td>";
                str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ></td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td></tr>";




                if (HShipqty.Value != "0")
                {
                    str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Shipped Qty  </b> </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HTotCost.Value + " </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HShipqty.Value + " </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(Convert.ToDecimal(HTotCost.Value) / Convert.ToDecimal(HShipqty.Value), 0) + " </td></tr>";
                }


                str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b> Extra(20%) on above</b> </td>";
                decimal ExtraTot = 0;
                ExtraTot = Math.Round((Convert.ToDecimal(HTotCost.Value) * 20) / 100, 0);
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + ExtraTot + " </td>";
                if (HShipqty.Value != "0")
                {
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HShipqty.Value + "   </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(ExtraTot / Convert.ToDecimal(HShipqty.Value), 0) + " </td>";
                }
                else
                {
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + Hprod.Value + "   </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(ExtraTot / Convert.ToDecimal(Hprod.Value), 0) + " </td>";
                }
                str += " </tr>";


                str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Fix cost per pcs</b> </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + HFCPcs.Value + "</td></tr>";

                str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Avg.</b> </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";

                decimal Gtot = 0;
                if (HShipqty.Value != "0")
                    Gtot = Math.Round(ExtraTot / Convert.ToDecimal(HShipqty.Value), 0) + Math.Round(Convert.ToDecimal(HTotCost.Value) / Convert.ToDecimal(HShipqty.Value), 0);
                else
                    Gtot = Math.Round(ExtraTot / Convert.ToDecimal(Hprod.Value), 0) + Math.Round(Convert.ToDecimal(HTotCost.Value) / Convert.ToDecimal(Hprod.Value), 0);

                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + (Gtot + Convert.ToDecimal(HFCPcs.Value)) + " </td></tr>";

                str += " </table>";
                Literal1.Text = str;

            }
        }
        catch
        {
        }
    }
    public void AddLastRow(DataTable dt)
    {
        DataRow dr_Total = dt.NewRow();

        #region Set Initial Value To Cells
        try
        {
            dr_Total["Line_no"] = "<B>Total<B>";
        }
        catch
        {
        }
        try
        {
            dr_Total["Line_No"] = "";
        }
        catch
        { }

        try
        { dr_Total["Cost"] = "0"; }
        catch
        {
        }

        try
        { dr_Total["Qty"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["AVg"] = "0"; }
        catch
        {
        }


        #endregion
        dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

        int Count = dt.Rows.Count;
        for (int i = 0; i < Count - 1; i++)
        {
            #region set Total Qty row values
            try
            {
                dt.Rows[Count - 1]["Line_No"] = "<b>Total</b>";
            }
            catch
            {
            }

            try
            {
                dt.Rows[Count - 1]["Cost"] = (Convert.ToInt32(dt.Rows[Count - 1]["Cost"]) + Convert.ToInt32(dt.Rows[i]["Cost"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["Qty"] = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();
            }
            catch
            {
            } try
            {
                // dt.Rows[Count - 1]["AVg"] = (Convert.ToInt32(dt.Rows[Count - 1]["AVg"]) + Convert.ToInt32(dt.Rows[i]["AVg"])).ToString();
                dt.Rows[Count - 1]["AVg"] = "";
            }
            catch
            {
            }

            #endregion
        }
    }
    public DataTable AddTotalRow(DataTable dt)
    {
        DataTable dt_merged = new DataTable();
        try
        {
            DataTable dt_uniqe = new DataTable();
            dt_uniqe = dt.DefaultView.ToTable(true, "Premises");

            for (int j = 0; j < dt_uniqe.Rows.Count; j++)
            {

                DataView dv = new DataView(dt);
                dv.RowFilter = "Premises='" + dt_uniqe.Rows[j]["Premises"].ToString() + "'";
                DataTable dt_filtered = dv.ToTable();
                AddLastRow(dt_filtered);
                dt_merged.Merge(dt_filtered);

            }
        }
        catch
        {
        }
        return dt_merged;
    }
    public void AddGranTotalRow(DataTable dt)
    {
        DataRow dr_Total = dt.NewRow();

        #region Set Initial Value To Cells

        try
        {
            //dr_Total["Premises"] = "Grand Total";
            dr_Total["Premises"] = "";
        }
        catch
        {
        }
        try
        {
            dr_Total["Line_No"] = "<B>Grand Total<B>";
        }
        catch
        {

        }
        try
        { dr_Total["Cost"] = "0"; }
        catch
        {
        }

        try
        { dr_Total["Qty"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["AVg"] = "0"; }
        catch
        {
        }



        #endregion
        dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

        int Count = dt.Rows.Count;
        for (int i = 0; i < Count - 1; i++)
        {
            if (dt.Rows[i]["Line_no"].ToString().Trim() == "<B>Total<B>")
            {


                #region set Total Qty row values
                try
                {
                    dt.Rows[Count - 1]["Line_No"] = "<b>Grand Total</b>";

                }
                catch
                {
                }

                try
                {
                    dt.Rows[Count - 1]["Cost"] = (Convert.ToInt32(dt.Rows[Count - 1]["Cost"]) + Convert.ToInt32(dt.Rows[i]["Cost"])).ToString();
                    HTotCost.Value = dt.Rows[Count - 1]["Cost"].ToString();
                }
                catch
                {
                } try
                {
                    hTotQty.Value = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();

                }
                catch
                {
                } try
                {
                    dt.Rows[Count - 1]["AVg"] = (Convert.ToInt32(dt.Rows[Count - 1]["AVg"]) + Convert.ToInt32(dt.Rows[i]["AVg"])).ToString();
                }
                catch
                {
                }

                #endregion


            }
        }
    }
    public void AddNewAVGExtraRow(DataTable dt)
    {
        DataRow dr_Total = dt.NewRow();

        #region Set Initial Value To Cells

        try
        {
            dr_Total["Line_no"] = "<B>(Extra 20%)<B>";
        }
        catch
        {
        }

        try
        {

        }
        catch
        {
            dr_Total["Line_No"] = "";
        }
        try
        { dr_Total["Cost"] = "0"; }
        catch
        {
        }

        try
        { dr_Total["Qty"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["AVg"] = "0"; }
        catch
        {
        }



        #endregion
        dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

        int Count = dt.Rows.Count;
        for (int i = 0; i < Count - 1; i++)
        {
            if (dt.Rows[i]["Line_no"].ToString().Trim() == "<B>Grand Total<B>".Trim())
            {


                #region set Total Qty row values
                try
                {

                    dt.Rows[Count - 1]["Line_No"] = "<b>(Extra 20%)</b>";
                }
                catch
                {
                }


                try
                {
                    decimal ExtrQty = 0;

                    ExtrQty = (Convert.ToInt32(dt.Rows[Count - 1]["Cost"]) + Convert.ToInt32(dt.Rows[i]["Cost"]));
                    dt.Rows[Count - 1]["Cost"] = (ExtrQty * 20) / 100;
                }
                catch
                {
                } try
                {
                    // dt.Rows[Count - 1]["Qty"] = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();
                }
                catch
                {
                } try
                {
                    //  dt.Rows[Count - 1]["AVg"] = (Convert.ToInt32(dt.Rows[Count - 1]["AVg"]) + Convert.ToInt32(dt.Rows[i]["AVg"])).ToString();
                }
                catch
                {
                }

                #endregion


            }
        }
    }
    public string AddTotalCostRow(DataTable dt)
    {
        int Count = dt.Rows.Count;
      

        float OrderQty = Convert.ToSingle(dt.Rows[0]["OrderQty"].ToString());
        float Cost = Convert.ToSingle(HTotCost.Value);
        float ProdQty = Convert.ToSingle(hTotQty.Value);
        float Rate = 0, SumOFCost = 0;
        DataTable dtnew = new DataTable();

        for (int i = 0; i < Count - 1; i++)
        {
            //try
            //{


            string strSelect;


            strSelect = "Select * from BuyerCostCls where Department ='" + Dept + "'";
            dtnew = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, strSelect).Tables[0];
            if (dtnew.Rows.Count > 0)
            {
                float LblExtra = ((Convert.ToSingle(dtnew.Rows[0]["Per"].ToString()) * Cost) / 100);
                float ShippedQty = Convert.ToSingle(dt.Rows[0]["ShippedQty"].ToString());
                HFCPcs.Value = dtnew.Rows[0]["Fixed"].ToString();
                HPer.Value = dtnew.Rows[0]["Per"].ToString();
                if (dt.Rows[0]["Status"].ToString() == "0")
                {

                    HShipqty.Value = "0";
                    Hprod.Value = ProdQty.ToString();
                    if (OrderQty > ProdQty)
                    {
                        if (ProdQty != 0)
                        {
                            Rate = (Cost + Convert.ToSingle(LblExtra)) / ProdQty;
                        }
                        HOrdQty.Value = OrderQty.ToString();
                    }
                    else
                    {
                        Rate = (Cost + Convert.ToSingle(LblExtra)) / OrderQty;
                    }
                    SumOFCost = Rate * OrderQty;
                }
                else
                {
                    HShipqty.Value = dt.Rows[0]["ShippedQty"].ToString();

                    if (ShippedQty > ProdQty)
                    {
                        if (ProdQty == 0)
                            Rate = 0;
                        else
                            Rate = (Cost + Convert.ToSingle(LblExtra)) / ProdQty;


                    }
                    else
                    {
                        Rate = (Cost + Convert.ToSingle(LblExtra)) / ShippedQty;
                    }
                    SumOFCost = Rate * ShippedQty;
                }

            }

        }
        HFixed.Value = dtnew.Rows[0]["Fixed"].ToString();

        return (Convert.ToSingle(Math.Round(Rate + Convert.ToSingle(dtnew.Rows[0]["Fixed"].ToString()), 0))).ToString();




    }

}
