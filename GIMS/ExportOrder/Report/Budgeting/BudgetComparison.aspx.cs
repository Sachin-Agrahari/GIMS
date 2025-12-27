using DataAccess;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Budgeting_BudgetComparison : System.Web.UI.Page
{
    CommanClass obj = new CommanClass();


    protected void Page_Load(object sender, EventArgs e)
    {
        GGWebService WService = new GGWebService();
        if (!IsPostBack)
        {
            var FrStyle = 0;
            if (Request.QueryString["MailEnable"] == null)
            {
                var Username = Session["LoginName"].ToString();
                DataTable dtt = WService.GetPermissions("ADMIN", Username);

                DataView Dv = dtt.DefaultView;
                Dv.RowFilter = " PermissionName = 'COSTING' ";
                if (Dv.Count == 0)
                {
                    return;
                }
                dvCost.Visible = false;
            }
            else
            {
                dvCost.Visible = false;
                FrStyle = 0;
            }


            //if (Request.QueryString["shipped"] != null)
            //{
            //    if (Request.QueryString["shipped"].ToString() == "1")
            //        rdShippedQty.Checked = true;
            //}


            if (Request.QueryString["KeyNumber"] != null)
            {
                string strS = " Select ROW_NUMBER() Over(Order by Key_number) RowID, Key_number Keyno, FR_StyleNO    from VW_FR_SubStyle V where V.Main_Key_Number in (Select F.Main_Key_Number from VW_FR_SubStyle F where F.Key_Number =  '" + Request.QueryString["KeyNumber"].ToString() + "' ) " +
                   "Group by Key_number ,FR_StyleNO  ";
                DataTable dtS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strS).Tables[0];
                if (dtS.Rows.Count > 1)
                    dvCost.Visible = true;

                //var NReport = 0;
                //if (Request.QueryString["NReport"] != null)
                //{
                //    //dvCost.Visible = true;
                //    //budReport_new(Request.QueryString["KeyNumber"].ToString());
                //    NReport = 1;
                //}
                //else
                budReport_FR(Request.QueryString["KeyNumber"].ToString(), 0);
            }
        }

    }

    //void budReport_new(string Keynumber)
    //{
    //    General objG = new General();
    //    rdShippedQty.Visible = false;
    //    string str = "Sp_BudComp '" + Keynumber + "',0," + (rdOrderQty.Checked == true ? 0 : (rdShippedQty.Checked == true ? 2 : 1)) + ",1";
    //    //  DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

    //    SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
    //    SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
    //    DataSet ds = new DataSet();
    //    connectionStringBuilder.ConnectTimeout = 0;
    //    connection.ConnectionString = connectionStringBuilder.ConnectionString;
    //    //connection.Open();
    //    SqlCommand command = new SqlCommand(str, connection);
    //    command.CommandType = CommandType.Text;
    //    command.CommandTimeout = connection.ConnectionTimeout;
    //    SqlDataAdapter da = new SqlDataAdapter(command);
    //    //command.ExecuteNonQuery();            
    //    //  connection.Close();                  
    //    da.Fill(ds);


    //    int shipped = 0;
    //    shipped = Convert.ToInt32(ds.Tables[1].Rows[0]["ShippedStatus"].ToString());

    //    string strHTML = "";

    //    //strHTML = strHTML + "<span style='color:MyMyRed'><B>Buyer : </B>" + ds.Tables[1].Rows[0]["Alias"] + ", <B>Style# : </B>" + obj.ReplaceStyleText(ds.Tables[1].Rows[0]["StyleNo"].ToString(), ds.Tables[1].Rows[0]["StyleNo"].ToString(), Keynumber)        
    //    strHTML = strHTML + "<div style='text-align:left;width:720px;'><span style='color:MyMyRed'><B>Buyer : </B>" + ds.Tables[1].Rows[0]["Alias"] + ", <B>Style# : </B>" + ds.Tables[1].Rows[0]["StyleNo"].ToString()
    //            + ", <B>Key# : </B> " + Keynumber + ", <B>FOB : </B>" + ds.Tables[1].Rows[0]["Avg_rate_Nu"] + "" + ds.Tables[1].Rows[0]["Currency_Type"]
    //            + "";

    //    if (ds.Tables[1].Rows[0]["Approx"].ToString() == "1")
    //        strHTML = strHTML + "<B> (Approx)</B>";

    //    strHTML = strHTML + ", <B>Qty : " + ds.Tables[1].Rows[0]["Qty"] + "</B>";
    //    if (ds.Tables[2].Rows.Count > 0)
    //    {
    //        if (ds.Tables[2].Rows[0]["Cancelled_Qty"].ToString() != "" && ds.Tables[2].Rows[0]["Cancelled_Qty"].ToString() != "0")
    //            strHTML = strHTML + " (<B>Cancelled : " + ds.Tables[2].Rows[0]["Cancelled_Qty"] + "</B>) ";
    //    }
    //    strHTML = strHTML + ", <B>" + ds.Tables[1].Rows[0]["Segments"] + "</B></span>";
    //    strHTML = strHTML + ", <B> Order Date : </B> " + ds.Tables[1].Rows[0]["ORDER_DATE"] + ", <B>Del. Date : </B> " + ds.Tables[1].Rows[0]["First_delivery_Date"] + ", " + ds.Tables[1].Rows[0]["PDMerchant"] + " / " + ds.Tables[1].Rows[0]["ProdMerchant"] + "";
    //    if (ds.Tables[2].Rows.Count > 0 && shipped == 1)
    //    {
    //        rdShippedQty.Visible = true;
    //        if (ds.Tables[2].Rows[0]["Final_Ship_Date"].ToString() != "")
    //            strHTML = strHTML + ", <br/><B>Ship Date : </B> " + ds.Tables[2].Rows[0]["Final_Ship_Date"] + "";
    //    }
    //    strHTML = strHTML + "</div><br><br>";


    //    strHTML = strHTML + "<table border=1 cellpadding=3 style='width:720px; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'  >";

    //    strHTML = strHTML + "<TR>";
    //    strHTML = strHTML + "<TH Width = 80px nowrap align=left Rowspan=2>Head</TH>";
    //    strHTML = strHTML + "<TH Width = 50px nowrap align=right Rowspan=2>Total Budgeted</TH>";
    //    strHTML = strHTML + "<TH Width = 230px nowrap align=Center colspan = 6>Budgeted</TH>";
    //    if (shipped == 1)
    //        strHTML = strHTML + "<TH Width = 90px nowrap align=Center colspan = 2>Actual</TH>";
    //    else
    //    {
    //        strHTML = strHTML + "<TH Width = 90px nowrap align=Center colspan = 2>PO/GRN</TH>";
    //        strHTML = strHTML + "<TH Width = 90px nowrap align=Center rowspan = 2></TH>";
    //    }
    //    strHTML = strHTML + "</TR>";

    //    strHTML = strHTML + "<TR>";
    //    strHTML = strHTML + "<TD Width = 80px nowrap align=left colspan=2><B>Item</B></TD>";
    //    strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>Cost Sheet</B></TD>";
    //    strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>%</B></TD>";
    //    strHTML = strHTML + "<TD Width = 70px nowrap align=right><B>Budget</B></TD>";
    //    strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>%</B></TD>";
    //    //   if (shipped == 1)
    //    //  {
    //    strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>Actual cost </B></TD>";
    //    strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>%</B></TD>";
    //    // }
    //    //  strHTML = strHTML + "</TR>";



    //    float TotalAllocated = 0, FOB = 0, TotalActual = 0;
    //    foreach (DataRow row in ds.Tables[0].Rows)
    //    {

    //        var url = "";
    //        if (row["Srno"].ToString() == "1")
    //            url = @"/TandAapproval/FabricPop.aspx?Key=" + Keynumber + "&Key1=F";
    //        if (row["Srno"].ToString() == "2")
    //        {
    //            if (row["PORemark"].ToString().Trim() == "PO")
    //                url = @"/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + Keynumber + "&Type=A&MatId=" + row["itemID"].ToString();
    //            else
    //                url = @"/TandAapproval/FabricPop.aspx?Key=" + Keynumber + "&Key1=A&MatId=" + row["itemID"].ToString();
    //        }
    //        if (row["Srno"].ToString() == "3")
    //        {
    //            if (row["PORemark"].ToString().Trim() != "" || shipped == 1)
    //            {
    //                if (row["ItemName"].ToString().ToUpper().Contains("(J)"))
    //                    url = @"/Production/Report/JobWork/DefaultPopup.aspx?UserControlID=2&Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper() + "&Buyer=&JOBPOP=1";
    //                else
    //                    url = @"/Production/Report/ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper() + "&IE=1&Buyer=&ItemDesc=TEST&Fabric=0&CostShow=0&Detail=";
    //            }
    //        }
    //        if (row["Srno"].ToString() == "4")
    //        {
    //            if (row["PORemark"].ToString().Trim() != "" || shipped == 1)
    //            {
    //                url = @"/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper();
    //            }
    //        }

    //        strHTML = strHTML + "<TR>";
    //        if (row["RowNo"].ToString() == "1")
    //        {
    //            strHTML = strHTML + "<TD nowrap align=Left rowSpan=" + row["RowCnt"].ToString() + ">" + row["Head"].ToString() + "</TD>";
    //            strHTML = strHTML + "<TD nowrap align=Right rowSpan=" + row["RowCnt"].ToString() + ">" + Convert.ToSingle(row["Allocated"].ToString()).ToString("#####0.00") + "</TD>";
    //            TotalAllocated = TotalAllocated + Convert.ToSingle(row["Allocated"].ToString());
    //        }

    //        string NoBreakCss = "", DiffCss = "";

    //        if (row["ItemName"].ToString() == "No Breakup")
    //            NoBreakCss = " background-color:silver; ";

    //        if (row["Colour"].ToString() == "1")
    //            DiffCss = " background-color:silver; ";

    //        if (row["Srno"].ToString() == "3")
    //            strHTML = strHTML + "<TD nowrap align=Left Style='" + NoBreakCss + "' >" + row["ItemName"].ToString().ToUpper() + "";
    //        else
    //            strHTML = strHTML + "<TD nowrap align=Left Style='" + NoBreakCss + "' colspan='2' >" + row["ItemName"].ToString().ToUpper() + "";

    //        if (row["ItemName"].ToString().ToUpper() == "SEWING" && row["IE_Target"].ToString() == "1")// && row["IE_Target"].ToString() != ""
    //        {
    //            if (Convert.ToSingle(row["IE_Target"].ToString()) > Convert.ToSingle(row["Rate"].ToString()) || Convert.ToSingle(row["IE_Target"].ToString()) == 0)
    //                strHTML = strHTML + " <font size=1><B><span style='color:red'>IE Target = " + Convert.ToSingle(row["IE_Target"].ToString()).ToString("#####0.00") + " </B></font> ";
    //            else
    //                strHTML = strHTML + " <font size=1><B><span style='color:red'>*</B></font> ";

    //        }
    //        strHTML = strHTML + "</TD>";
    //        var URL_EmpDetail = "javascript:window.open('" + url + "";
    //        if (row["Srno"].ToString() == "3")
    //            strHTML = strHTML + "<TD nowrap align=Right  > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + row["WIP"].ToString() + " @ " + Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString()).ToString("####00.00") + " </a> </u>  </TD>";

    //        //if (Convert.ToSingle(row["GroupCnt"].ToString()) > 1 && Convert.ToSingle(row["GroupSrno"].ToString()) == 1)
    //        //   strHTML = strHTML + "<TD nowrap align=Left Style='" + NoBreakCss + "' Rowspan='" + row["GroupCnt"].ToString() + "' >" + row["AvgCost"].ToString().ToUpper() + "</TD>";

    //        //strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + DiffCss + "' >" + Convert.ToSingle(row["PreRate"].ToString()).ToString("#####0.00") + "</TD>";
    //        //strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + "' >" + Convert.ToSingle(row["PreRate_Per"].ToString()).ToString("#####0.00") + "</TD>";
    //        strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + "' > </TD>";
    //        strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + "' > </TD>";

    //        var urlHistory = "";
    //        urlHistory = @"/ExportOrder/Report/Budgeting/BudHistory.aspx?KeyNo=" + Keynumber + "&Accessory=" + row["itemID"].ToString() + "&Process=" + row["Process"].ToString() + "&MatType=" + (row["Srno"].ToString() == "1" ? "F" : "A");
    //        URL_EmpDetail = "javascript:window.open('" + urlHistory + "";

    //        if (Convert.ToSingle(row["GroupCnt"].ToString()) > 1 && row["Srno"].ToString() == "3")
    //        {
    //            if (Convert.ToSingle(row["GroupSrno"].ToString()) == 1)
    //            {
    //                strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + DiffCss + "'  rowspan=" + row["GroupCnt"].ToString() + "  >" + Convert.ToSingle(row["Rate"].ToString()).ToString("#####0.00") + "  <u style='float: right;' > <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=300,height=300,scrollbars=1')\"> <img src='/images/Log.png' style='width:20px;display:" + (row["ShowHistory"].ToString().Trim() == "1" ? "Block" : "none") + "' /> </a> </u> </TD>";
    //                strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + "'  rowspan=" + row["GroupCnt"].ToString() + "  >" + Convert.ToSingle(row["Rate_Per"].ToString()).ToString("#####0.00") + "</TD>";
    //            }
    //        }
    //        else
    //        {
    //            strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + DiffCss + "' >" + Convert.ToSingle(row["Rate"].ToString()).ToString("#####0.00") + "  <u style='float: right;' > <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=300,height=300,scrollbars=1')\"> <img src='/images/Log.png' style='width:20px;display:" + (row["ShowHistory"].ToString().Trim() == "1" ? "Block" : "none") + "' /> </a> </u> </TD>";
    //            strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + "' >" + Convert.ToSingle(row["Rate_Per"].ToString()).ToString("#####0.00") + "</TD>";
    //        }


    //        URL_EmpDetail = "javascript:window.open('" + url + "";

    //        string Colour_Css = "";
    //        float Rate = Convert.ToSingle(row["Rate"].ToString());
    //        float ActRate = 0;
    //        foreach (DataRow rowColor in ds.Tables[0].Rows)
    //        {
    //            if (row["ItemName"].ToString().ToUpper().Contains(rowColor["ItemName"].ToString().ToUpper().Replace(" (J)", "")))
    //            {
    //                ActRate += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());

    //            }
    //        }
    //        if ((Rate * 1.20) < ActRate && Rate > 0)
    //        {
    //            // Colour_Css = "Style='background-color: yellow;'";
    //        }


    //        if (shipped == 1)
    //        {
    //            if (row["Srno"].ToString() == "1")
    //            {
    //                if (row["RowNo"].ToString() == "1")
    //                {
    //                    strHTML = strHTML + "<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " " + Colour_Css + "> <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString()).ToString("#####0.00") + " </a> </u> </TD>";
    //                    strHTML = strHTML + "<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " >" + row["ActualRate_Per"].ToString() + "</TD>";

    //                    TotalActual += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());
    //                }
    //            }
    //            else
    //            {
    //                //if (row["Srno"].ToString() == "2" || row["Srno"].ToString() == "3")

    //                if (row["Srno"].ToString() == "3")
    //                {
    //                    if (Convert.ToSingle(row["GroupCnt"].ToString()) > 1)
    //                    {
    //                        if (Convert.ToSingle(row["GroupSrno"].ToString()) == 1)
    //                        {
    //                            strHTML = strHTML + "<TD nowrap align=Right Rowspan='" + row["GroupCnt"].ToString() + "' " + Colour_Css + ">" + Convert.ToSingle(row["AvgCost"].ToString() == "" ? "0" : row["AvgCost"].ToString()).ToString("#####0.00") + "</TD>";
    //                            strHTML = strHTML + "<TD nowrap align=Right Rowspan='" + row["GroupCnt"].ToString() + "' >" + Convert.ToSingle(row["AvgCost_Per"].ToString() == "" ? "0" : row["AvgCost_Per"].ToString()).ToString("#####0.00") + "</TD>";
    //                        }
    //                    }
    //                    else
    //                    {
    //                        strHTML = strHTML + "<TD nowrap align=Right " + Colour_Css + " >" + Convert.ToSingle(row["AvgCost"].ToString() == "" ? "0" : row["AvgCost"].ToString()).ToString("#####0.00") + "</TD>";
    //                        strHTML = strHTML + "<TD nowrap align=Right >" + Convert.ToSingle(row["AvgCost_Per"].ToString() == "" ? "0" : row["AvgCost_Per"].ToString()).ToString("#####0.00") + "</TD>";
    //                    }
    //                    TotalActual += Convert.ToSingle(row["AvgCost"].ToString() == "" ? "0" : row["AvgCost"].ToString());
    //                }
    //                else
    //                {
    //                    strHTML = strHTML + "<TD nowrap align=Right " + Colour_Css + " > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString()).ToString("#####0.00") + " </a> </u> </TD>";
    //                    //   else
    //                    //      strHTML = strHTML + "<TD nowrap align=Right>" + row["ActualRate"].ToString() + "</TD>";

    //                    strHTML = strHTML + "<TD nowrap align=Right>" + row["ActualRate_Per"].ToString() + "</TD>";
    //                    TotalActual += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());
    //                }
    //            }
    //        }
    //        else
    //        {
    //            if (row["Srno"].ToString() == "1")
    //            {
    //                if (row["RowNo"].ToString() == "1")
    //                {
    //                    strHTML = strHTML + "<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + "  " + Colour_Css + "> <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString()).ToString("#####0.00") + " </a> </u>  </TD>";
    //                    strHTML = strHTML + "<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " >" + Convert.ToSingle(row["POACT_Per"].ToString() == "" ? "0" : row["POACT_Per"].ToString()).ToString("#####0.00") + "</TD>";

    //                    TotalActual += Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString());
    //                }
    //            }
    //            else
    //            {
    //                if (row["Srno"].ToString() == "3")
    //                {
    //                    if (Convert.ToSingle(row["GroupCnt"].ToString()) > 1)
    //                    {
    //                        if (Convert.ToSingle(row["GroupSrno"].ToString()) == 1)
    //                        {
    //                            strHTML = strHTML + "<TD nowrap align=Right Rowspan='" + row["GroupCnt"].ToString() + "' " + Colour_Css + ">" + Convert.ToSingle(row["AvgCost"].ToString() == "" ? "0" : row["AvgCost"].ToString()).ToString("#####0.00") + "</TD>";
    //                            strHTML = strHTML + "<TD nowrap align=Right Rowspan='" + row["GroupCnt"].ToString() + "' >" + Convert.ToSingle(row["AvgCost_Per"].ToString() == "" ? "0" : row["AvgCost_Per"].ToString()).ToString("#####0.00") + "</TD>";
    //                        }
    //                    }
    //                    else
    //                    {
    //                        strHTML = strHTML + "<TD nowrap align=Right " + Colour_Css + " >" + Convert.ToSingle(row["AvgCost"].ToString() == "" ? "0" : row["AvgCost"].ToString()).ToString("#####0.00") + "</TD>";
    //                        strHTML = strHTML + "<TD nowrap align=Right  >" + Convert.ToSingle(row["AvgCost_Per"].ToString() == "" ? "0" : row["AvgCost_Per"].ToString()).ToString("#####0.00") + "</TD>";
    //                    }
    //                    TotalActual += Convert.ToSingle(row["AvgCost"].ToString() == "" ? "0" : row["AvgCost"].ToString());
    //                }
    //                else
    //                {
    //                    if ((row["Srno"].ToString() == "2" || row["Srno"].ToString() == "4") && row["PORemark"].ToString().Trim() != "")
    //                        strHTML = strHTML + "<TD nowrap align=Right  > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString()).ToString("#####0.00") + " </a> </u>  </TD>";
    //                    else
    //                        strHTML = strHTML + "<TD nowrap align=Right  >" + Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString()).ToString("#####0.00") + "</TD>";

    //                    strHTML = strHTML + "<TD nowrap align=Right  >" + Convert.ToSingle(row["POACT_Per"].ToString() == "" ? "0" : row["POACT_Per"].ToString()).ToString("#####0.00") + "</TD>";

    //                    TotalActual += Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString());
    //                }

    //            }
    //            strHTML = strHTML + "<TD nowrap align=Right>" + row["PORemark"].ToString() + "</TD>";

    //        }


    //        strHTML = strHTML + "</TR>";

    //        FOB = Convert.ToSingle(row["FOB"].ToString());
    //    }


    //    strHTML = strHTML + "<TR>";
    //    strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;'><B>Total</B></TD>";
    //    strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;'><B>" + TotalAllocated.ToString("#######.00") + "</B></TD>";
    //    strHTML = strHTML + "<TD nowrap align=Left Style='background-color:silver;' colspan=2></TD>";
    //    //strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + ds.Tables[0].Compute("sum(PreRate)", "") + "</B></TD>";
    //    //strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (Convert.ToSingle(ds.Tables[0].Compute("sum(PreRate)", "")) * 100 / FOB).ToString("######.00") + "</B></TD>";
    //    strHTML = strHTML + "<TD nowrap align=Left Style='background-color:silver;color:MyMyRed;'><B>Order Qty</B></TD>";
    //    strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + ds.Tables[1].Rows[0]["Qty"] + " </B></TD>";

    //    strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + ds.Tables[0].Compute("sum(Rate)", "") + "</B></TD>";
    //    strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (Convert.ToSingle(ds.Tables[0].Compute("sum(Rate)", "")) * 100 / FOB).ToString("######.00") + "</B></TD>";
    //    //if (shipped == 1)
    //    //{
    //    strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + TotalActual.ToString("######.00") + "</B></TD>";
    //    strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (TotalActual * 100 / FOB).ToString("######.00") + "</B></TD>";
    //    strHTML = strHTML + "<TD nowrap align=Left Style='background-color:silver;'></TD>";
    //    //}
    //    strHTML = strHTML + "</TR>";


    //    //if (ds.Tables.Count == 6)
    //    //{
    //    //    if (ds.Tables[5].Rows.Count > 0)
    //    //    {
    //    //        strHTML = strHTML + "<TR>";

    //    //        //if (ds.Tables[5].Rows[0]["ShotShip_Remark"].ToString() != "")
    //    //        //    strHTML = strHTML + "<TD nowrap align=Left  colspan='3' >'<b>Short Ship Remark :</b> '  <label>" + HttpUtility.HtmlDecode(ds.Tables[5].Rows[0]["ShotShip_Remark"].ToString()) + "  </label></TD>";
    //    //        //else
    //    //        strHTML = strHTML + "<TD nowrap align=Left  colspan='3' > </TD>";

    //    //        strHTML = strHTML + "<TD nowrap align=Left colspan='7' > ";

    //    //        strHTML = strHTML + " <b>SMV : </b>" + ds.Tables[5].Rows[0]["SMV"].ToString() + ",";

    //    //        strHTML = strHTML + " <b>Peak Target : </b>" + (ds.Tables[5].Rows[0]["TargetQty"].ToString() == "" ? "0" : ds.Tables[5].Rows[0]["TargetQty"].ToString()) + ",";


    //    //        strHTML = strHTML + " <b>Achieved  : </b>" + ds.Tables[5].Rows[0]["Achieved"].ToString() + " , ";

    //    //        if (ds.Tables[5].Rows[0]["TotalActEff"].ToString() != "")
    //    //            strHTML = strHTML + " <b>Eff  : </b>" + ds.Tables[5].Rows[0]["TotalActEff"].ToString() + "% ";

    //    //        strHTML = strHTML + "</TD>";
    //    //        strHTML = strHTML + "</TR>";
    //    //    }
    //    //}


    //    if (shipped == 1)
    //    {

    //        //strHTML = strHTML + "<TR>";
    //        //strHTML = strHTML + "<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["Cost"] + " " + ds.Tables[2].Rows[0]["CostDiff"] + "</b></TD>";
    //        //strHTML = strHTML + "</TR>";

    //        //strHTML = strHTML + "<TR>";
    //        //strHTML = strHTML + "<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["ActCost"] + "</b></TD>";
    //        //strHTML = strHTML + "</TR>";

    //        // if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0")
    //        //{
    //        //strHTML = strHTML + "<TR>";
    //        //strHTML = strHTML + "<TD Colspan=4><b>Fabric</b> => ";
    //        //if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0")
    //        //    strHTML = strHTML + " In Store : " + ds.Tables[2].Rows[0]["leftOver"];

    //        //if (ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "")
    //        //    strHTML = strHTML + " Reusable : " + ds.Tables[2].Rows[0]["ReusableFab"];

    //        //if (ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "")
    //        //    strHTML = strHTML + " Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockFabAmt"];
    //        //strHTML = strHTML + "</TD>";

    //        //strHTML = strHTML + "<TD><b>Cut Qty :</b></td>";
    //        //strHTML = strHTML + "<TD style='text-align:right;' >" + ds.Tables[2].Rows[0]["Cut_Qty"].ToString() + "</td>";

    //        //if (Request.QueryString["Booked"] == null)
    //        //    strHTML = strHTML + "<TD Colspan=5><b>Booked @" + ds.Tables[2].Rows[0]["Avg_Rate"] + "/" + ds.Tables[2].Rows[0]["Ecurr_Conv"] + "</b></td>";
    //        //else
    //        //    strHTML = strHTML + "<TD Colspan=5><b>Realized @" + ds.Tables[2].Rows[0]["rate"] + "/" + ds.Tables[2].Rows[0]["cur_rate"] + "</b></td>";

    //        //strHTML = strHTML + "</TR>";
    //        //}

    //        // if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0")
    //        //  {
    //        //strHTML = strHTML + "<TR>";
    //        //strHTML = strHTML + "<TD Colspan=4><b>Accessory</b> => ";
    //        //if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0")
    //        //    strHTML = strHTML + " In Store : " + ds.Tables[2].Rows[0]["leftOverAcc"];
    //        //if (ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "")
    //        //    strHTML = strHTML + " Reusable : " + ds.Tables[2].Rows[0]["ReusableAcc"];
    //        //if (ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "")
    //        //    strHTML = strHTML + "  Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockAccAmt"];
    //        //strHTML = strHTML + "  <div style='float:right;' > <b>Cut To Ship :</b> " + ds.Tables[2].Rows[0]["CutToShipPer"].ToString() + "% </div>";
    //        //strHTML = strHTML + "</TD>";
    //        //strHTML = strHTML + "<TD> <div style='width:80px;' > <b>Ship Qty :</b>  </div> </td>";
    //        //strHTML = strHTML + "<TD  style='text-align:right;' >" + ds.Tables[2].Rows[0]["Shipped_Quantity"].ToString() + "</td>";

    //        //strHTML = strHTML + "<TD Colspan=3><b>Cost Per PCS</b></td>";
    //        //strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;'><b> " + ds.Tables[2].Rows[0]["SaleA"] + "</b></td>";
    //        //strHTML = strHTML + "</TR>";
    //        //  }

    //        strHTML = strHTML + "<TR>";
    //        strHTML = strHTML + "<TD Colspan=3><b>Fabric</b> => ";
    //        if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0")
    //            strHTML = strHTML + " In Store : " + ds.Tables[2].Rows[0]["leftOver"];

    //        if (ds.Tables[2].Rows[0]["FOCFabAmount"].ToString() != "0")
    //            strHTML = strHTML + " FOC : " + ds.Tables[2].Rows[0]["FOCFabAmount"];

    //        if (ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "")
    //            strHTML = strHTML + " Reusable : " + ds.Tables[2].Rows[0]["ReusableFab"];

    //        if (ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "")
    //            strHTML = strHTML + " Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockFabAmt"];
    //        strHTML = strHTML + "</TD>";
    //        strHTML = strHTML + "<TD nowrap align=Left  colspan='3' > ";
    //        strHTML = strHTML + " Cut To Ship :</b> " + ds.Tables[2].Rows[0]["CutToShipPer"].ToString() + "%  ";
    //        strHTML = strHTML + "</TD>";
    //        strHTML = strHTML + "</TR>";
    //        //  }

    //        //  if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0")
    //        //   {
    //        strHTML = strHTML + "<TR>";
    //        strHTML = strHTML + "<TD Colspan=3><b>Accessory</b> => ";
    //        if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0")
    //            strHTML = strHTML + " In Store : " + ds.Tables[2].Rows[0]["leftOverAcc"];
    //        if (ds.Tables[2].Rows[0]["FOCAccAmount"].ToString() != "0")
    //            strHTML = strHTML + " FOC : " + ds.Tables[2].Rows[0]["FOCAccAmount"];

    //        if (ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "")
    //            strHTML = strHTML + " Reusable : " + ds.Tables[2].Rows[0]["ReusableAcc"];
    //        if (ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "")
    //            strHTML = strHTML + "  Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockAccAmt"];


    //        strHTML = strHTML + "</TD>";
    //        strHTML = strHTML + "<TD><b>Cut :</b></td>";
    //        strHTML = strHTML + "<TD style='text-align:right;' >" + ds.Tables[2].Rows[0]["Cut_Qty"].ToString() + "</td>";
    //        strHTML = strHTML + "<TD Colspan=5><b>Booked @" + ds.Tables[2].Rows[0]["Avg_Rate"] + "/" + ds.Tables[2].Rows[0]["Ecurr_Conv"] + "</b></td>";
    //        strHTML = strHTML + "</TR>";
    //        // }

    //        strHTML = strHTML + "<TR>";


    //        if (ds.Tables[5].Rows.Count > 0)
    //        {
    //            strHTML = strHTML + "<TR>";

    //            //if (ds.Tables[5].Rows[0]["ShotShip_Remark"].ToString() != "")
    //            //    strHTML = strHTML + "<TD nowrap align=Left  colspan='3' >'<b>Short Ship Remark :</b> '  <label>" + HttpUtility.HtmlDecode(ds.Tables[5].Rows[0]["ShotShip_Remark"].ToString()) + "  </label></TD>";
    //            //else

    //            strHTML = strHTML + "<TD nowrap align=Left colspan='3' > <b>Production</b> => ";
    //            strHTML = strHTML + " <b>SMV : </b>" + ds.Tables[5].Rows[0]["SMV"].ToString() + ",";
    //            strHTML = strHTML + " <b>Peak Target : </b>" + (ds.Tables[5].Rows[0]["TargetQty"].ToString() == "" ? "0" : ds.Tables[5].Rows[0]["TargetQty"].ToString()) + ",";
    //            strHTML = strHTML + " <b>Achieved  : </b>" + ds.Tables[5].Rows[0]["Achieved"].ToString() + " , ";
    //            if (ds.Tables[5].Rows[0]["TotalActEff"].ToString() != "")
    //                strHTML = strHTML + " <b>Eff  : </b>" + ds.Tables[5].Rows[0]["TotalActEff"].ToString() + "% ";

    //            strHTML = strHTML + "</TD>";

    //            strHTML = strHTML + "<TD> <div style='width:80px;' > <b>Ship Qty :</b>   </td>";
    //            strHTML = strHTML + "<TD  style='text-align:right;' >" + ds.Tables[2].Rows[0]["Shipped_Quantity"].ToString() + "</td>";

    //            strHTML = strHTML + "<TD Colspan=3><b>Cost Per PCS</b></td>";
    //            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;'><b> " + ds.Tables[2].Rows[0]["SaleA"] + "</b></td>";
    //            strHTML = strHTML + "</TR>";


    //        }

    //        strHTML = strHTML + "<TR>";
    //        //strHTML = strHTML + "<TD Colspan=4 RowSpan=6><b>" + StripTagsRegex(ds.Tables[2].Rows[0]["Remarks"].ToString().Replace("<div>", "<div> ")) + "</b></TD>";


    //        str = " Select [dbo].[GetProductionGM]('" + Keynumber + "')  ";
    //        DataTable dt_Prod = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
    //        string ProdGM = "";
    //        if (dt_Prod.Rows.Count > 0)
    //        {
    //            ProdGM = dt_Prod.Rows[0][0].ToString();
    //        }

    //        strHTML = strHTML + "<TD Colspan=3 >" + ProdGM + "</TD>";


    //        if (ds.Tables[2].Rows[0]["specSheetID"].ToString() == "0")
    //            strHTML = strHTML + "<td class='ts_Class' Rowspan='7' Colspan='2' > <img src='/images/No_Image_Available.png' style='width:120px;' /> </td>";
    //        else
    //            strHTML = strHTML + "<td class='ts_Class' Rowspan='7' Colspan='2' ><div class='zoom'> <img src='/ImageGenerator/getBOMimgBoth.aspx?id=" + ds.Tables[2].Rows[0]["specSheetID"].ToString() + "' style='width:130px;height:130px' /> </div> </td>";

    //        if (Request.QueryString["Booked"] == null)
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>Realized @" + ds.Tables[2].Rows[0]["rate"] + "/" + ds.Tables[2].Rows[0]["cur_rate"] + "</b></td>";
    //            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;'><b> " + ds.Tables[2].Rows[0]["PreCost"] + "</b></td>";
    //        }
    //        else
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>Booked @" + ds.Tables[2].Rows[0]["Avg_Rate"] + "/" + ds.Tables[2].Rows[0]["Ecurr_Conv"] + "</b></td>";
    //            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;'><b> " + ds.Tables[2].Rows[0]["Booked"] + "</b></td>";

    //        }

    //        strHTML = strHTML + "</TR>";

    //        strHTML = strHTML + "<TR>";
    //        str = " Select cutQty-isnull(ShippedQty,0) SurQty, C.* from OrderCalcQty O ";
    //        str += " Left Join ( ";
    //        str += " 			Select Key_Number,sum(Fresh_First) F, + sum(Fresh_Second) S ";
    //        str += " ,isnull(sum(Reject),0) + isnull(sum(PCS_Reject),0)  Reject ";
    //        str += " ,isnull(Sum(Top_Sample),0)  Top_Sample , isnull(sum(Short),0) + isnull(sum(Others),0)  Others";
    //        str += " from Costing_Surplus Group by Key_Number ";
    //        str += " ) C ";
    //        str += " on O.KEY_NUMBER = C.Key_Number ";
    //        str += " where O.KEY_NUMBER = '" + Keynumber + "' ";
    //        DataTable dt_Sup = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

    //        strHTML = strHTML + "<TD Colspan=3 rowspan='2' >";

    //        strHTML = strHTML + "<table border=1 cellpadding=3 style='width:100%; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
    //        strHTML = strHTML + "<Tr Style='background-color:silver;text-align:right;font-weight:bold;'>";
    //        strHTML = strHTML + "<TD>Surplus Qty </TD>";
    //        strHTML = strHTML + "<TD>Fresh (First) </TD>";
    //        strHTML = strHTML + "<TD>Fresh (Second) </TD>";
    //        strHTML = strHTML + "<TD>Top/Sample </TD>";
    //        strHTML = strHTML + "<TD>Reject </TD>";
    //        strHTML = strHTML + "<TD>Other </TD>";
    //        strHTML = strHTML + "</Tr>";
    //        foreach (DataRow row in dt_Sup.Rows)
    //        {
    //            strHTML = strHTML + "<Tr style='text-align:right;'>";
    //            strHTML = strHTML + "<TD>" + row["SurQty"].ToString() + "</TD>";
    //            strHTML = strHTML + "<TD>" + row["F"].ToString() + "</TD>";
    //            strHTML = strHTML + "<TD>" + row["S"].ToString() + "</TD>";
    //            strHTML = strHTML + "<TD>" + row["Top_Sample"].ToString() + "</TD>";
    //            strHTML = strHTML + "<TD>" + row["Reject"].ToString() + "</TD>";
    //            strHTML = strHTML + "<TD>" + row["Others"].ToString() + "</TD>";
    //            strHTML = strHTML + "</Tr>";
    //        }
    //        strHTML = strHTML + "</table>";

    //        strHTML = strHTML + "</TD>";

    //        if (Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString() == "" ? "0" : ds.Tables[2].Rows[0]["Discount"].ToString()) > 0)
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>Discount Per PCS </b></TD>";
    //            if (objG.GetAdmin() == 1)
    //            {
    //                var url = "/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + Keynumber + "&Department=DISCOUNT";
    //                var URL_EmpDetail = "javascript:window.open('" + url + "";
    //                strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> <u><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=700,height=600,scrollbars=1')\"> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + " </a> </u></b></TD> ";
    //            }
    //            else
    //            {
    //                strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + "</b></TD>";
    //            }
    //        }
    //        strHTML = strHTML + "</TR>";


    //        strHTML = strHTML + "<TR>";

    //        if (Request.QueryString["Booked"] == null)
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>" + (Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString()) < 0 ? "Loss" : "Profit") + " Per PCS </b></TD>";
    //            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString())) + "</b></TD>";
    //        }
    //        else
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>" + (Convert.ToSingle(ds.Tables[2].Rows[0]["Booked_vs_Sale"].ToString()) < 0 ? "Loss" : "Profit") + " Per PCS </b></TD>";
    //            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Booked_vs_Sale"].ToString())) + "</b></TD>";
    //        }
    //        //  strHTML = strHTML + "</TD>";
    //        strHTML = strHTML + "</TR>";


    //        strHTML = strHTML + "<TR>";
    //        strHTML = strHTML + "<TD Colspan=3 RowSpan=4>" + ds.Tables[2].Rows[0]["Remarks"].ToString().Replace("<br>", " ").Replace("</div>", "<Br/> ").Replace("<div>", " ") + "</TD>";
    //        if (Request.QueryString["Booked"] == null)
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>% of " + (Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString()) < 0 ? "Loss" : "Profit") + " </b></TD>";
    //            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["SaleC"] + "</b></TD>";
    //        }
    //        else
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>% of " + (Convert.ToSingle(ds.Tables[2].Rows[0]["Booked_vs_Sale"].ToString()) < 0 ? "Loss" : "Profit") + " </b></TD>";
    //            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Booked_vs_Sale_per"].ToString())) + "</b></TD>";
    //        }
    //        //strHTML = strHTML + "</TD>";
    //        strHTML = strHTML + "</TR>";

    //        strHTML = strHTML + "<TR>";
    //        strHTML = strHTML + "<TD Colspan=3><b>Sale </b></TD>";
    //        strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["Sale"] + "</b></TD>";
    //        strHTML = strHTML + "</TR>";

    //        strHTML = strHTML + "<TR>";
    //        strHTML = strHTML + "<TD Colspan=3><b>Cost </b></TD>";
    //        strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["MainCost"] + "</b></TD>";
    //        strHTML = strHTML + "</TR>";

    //        strHTML = strHTML + "<TR>";
    //        if (Request.QueryString["Booked"] == null)
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>Net  " + (Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString()) < 0 ? "Loss" : "Profit") + " </b></TD>";
    //        }
    //        else
    //        {
    //            strHTML = strHTML + "<TD Colspan=3><b>Net " + (Convert.ToSingle(ds.Tables[2].Rows[0]["Booked_vs_Sale"].ToString()) < 0 ? "Loss" : "Profit") + " </b></TD>";
    //        }
    //        // strHTML = strHTML + "<TD Colspan=4><b>Net </b></TD>";
    //        strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["NetProfit"] + "</b></TD>";
    //        strHTML = strHTML + "</TR>";


    //    }

    //    strHTML = strHTML + "</table>";


    //    str = " sp_ShippedRemark '" + Keynumber + "'";
    //    DataTable dt_Remark_ = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[1];

    //    StringBuilder strRemark = new StringBuilder();

    //    if (dt_Remark_.Rows.Count > 0)
    //    {
    //        strRemark.Append("<div class='pagebreak'>.</div> <table border=1 cellpadding=3 style='width:720px; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
    //        strRemark.Append("<TR>");
    //        strRemark.Append("<TH Width = 80px nowrap align=left >Style</TH>");
    //        strRemark.Append("<TH Width = 50px nowrap align=left > Colour</TH>");
    //        strRemark.Append("<TH Width = 50px nowrap align=right > PO Qty <br/><br/>  Ship Qty</TH>");
    //        strRemark.Append("<TH Width = 50px nowrap align=left > Shipment Remark</TH>");
    //        strRemark.Append("<TH Width = 50px nowrap align=left > " + (dt_Remark_.Rows[0]["CheckGm"] == "" ? "" : "Short Ship Remark") + "</TH>");
    //        strRemark.Append("</TR>");
    //        foreach (DataRow row in dt_Remark_.Rows)
    //        {
    //            strRemark.Append("<TR>");
    //            strRemark.Append("<Td Width = 80px nowrap align=left >" + row["StyleNo"] + "</Td>");
    //            strRemark.Append("<Td Width = 50px nowrap align=left >" + row["Colour"] + "</Td>");
    //            strRemark.Append("<Td Width = 50px nowrap align=right > " + row["Po_Qty"] + " <br/><br/><br/><br/> " + row["ShpOrd"] + " </Td>");
    //            strRemark.Append("<Td Width = 50px nowrap align=left > " + row["Shipment_Remark"] + "</Td>");
    //            strRemark.Append("<Td Width = 50px nowrap align=left > " + row["GM_Remarks"] + "</Td>");
    //            strRemark.Append("</TR>");
    //        }
    //        strRemark.Append("</table>");
    //    }


    //    ltrReport.Text = strHTML + strRemark.ToString();
    //}

    void budReport_FR(string Keynumber, int FRStyle)
    {
        General objG = new General();
        string str = "Sp_BudComp_FR '" + Keynumber + "'," + FRStyle;

        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        DataSet ds = new DataSet();
        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        //connection.Open();
        SqlCommand command = new SqlCommand(str, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);
        da.Fill(ds);

        int shipped = 0;
        shipped = Convert.ToInt32(ds.Tables[1].Rows[0]["ShippedStatus"].ToString());

        StringBuilder strHTML = new StringBuilder();

        if (FRStyle == 1)
        {
            strHTML.Append("<div style='text-align:left;width:100%;'><span style='color:MyMyRed'><B>Buyer : </B>" + ds.Tables[1].Rows[0]["Alias"] + ", <B>FR Style# : </B>" + ds.Tables[1].Rows[0]["StyleNo"].ToString()
            + ", <B>FR Key# : </B> " + ds.Tables[1].Rows[0]["Key_number"].ToString() + ", <B>FOB : </B>" + ds.Tables[1].Rows[0]["Avg_Rate"] + "" + ds.Tables[1].Rows[0]["Currency_Type"]
            + "");
        }
        else
        {
            strHTML.Append("<div style='text-align:left;width:100%;'><span style='color:MyMyRed'><B>Buyer : </B>" + ds.Tables[1].Rows[0]["Alias"] + ", <B>Style# : </B>" + ds.Tables[1].Rows[0]["StyleNo"].ToString()
            + ", <B>Key# : </B> " + Keynumber + ", <B>FOB : </B>" + ds.Tables[1].Rows[0]["Avg_Rate"] + "" + ds.Tables[1].Rows[0]["Currency_Type"]
            + "");
        }

        if (ds.Tables[1].Rows[0]["Approx"].ToString() == "1")
            strHTML.Append("<B> (Approx)</B>");

        strHTML.Append(", <B>Qty : " + ds.Tables[1].Rows[0]["Quantity"] + "</B>");
        if (CommonModule.ConvertStringToFloat(ds.Tables[1].Rows[0]["CancelledQty"].ToString()) > 0)
        {
            if (ds.Tables[1].Rows[0]["CancelledQty"].ToString() != "" && ds.Tables[1].Rows[0]["CancelledQty"].ToString() != "0")
                strHTML.Append(" (<B>Cancelled : " + ds.Tables[1].Rows[0]["CancelledQty"] + "</B>) ");
        }
        strHTML.Append(", <B>" + ds.Tables[1].Rows[0]["Segments"] + "</B></span>");
        strHTML.Append(", <br/><B> Order Date : </B> " + ds.Tables[1].Rows[0]["ORDER_DATE"] + ", <B>Del. Date : </B> " + ds.Tables[1].Rows[0]["First_delivery_Date"] + ", " + ds.Tables[1].Rows[0]["PDMerchant"] + " / " + ds.Tables[1].Rows[0]["ProdMerchant"] + "");
        if (ds.Tables[1].Rows.Count > 0)
        {
            if (ds.Tables[1].Rows[0]["Final_Ship_Date"].ToString() != "")
                strHTML.Append(", <br/><B>Ship Date : </B> " + ds.Tables[1].Rows[0]["Final_Ship_Date"] + "");
        }
        strHTML.Append("</div>");


        strHTML.Append("<table border=1 cellpadding=3 style='width:100%; font: 13px Arial, Helvetica, sans-serif; font-weight: 500; border-collapse: collapse;'>");
        strHTML.Append("<TR>");
        strHTML.Append("<TH   nowrap align=left width=80px  >Head</TH>");
        strHTML.Append("<TH nowrap align=right  width=80px >Budgeted<br/>/Actual</TH>");
        strHTML.Append("<TH  nowrap align=left><B>Item</B></TH>");
        strHTML.Append("<TH  nowrap align=right width=80px >Budgeted</TH>");
        if (shipped == 1)
            strHTML.Append("<TH nowrap align=right width=80px >Actual</TH>");
        else
        {
            strHTML.Append("<TH   nowrap align=right width=80px>PO/GRN</TH>");
        }
        strHTML.Append("<TH   nowrap align=right width=80px > Variance</TH>");
        strHTML.Append("</TR>");

        float Variance = 0;
        float TotalAllocated = 0, FOB = 0, TotalActual = 0;
        float Exchange = 0;

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            if (row["ItemName"].ToString().Contains("MARK UP"))
                continue;

            if (shipped == 1 && row["ItemName"].ToString().Contains("FACTORY OVERHEAD"))
            {
                if (Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString())) > 0)
                {
                    strHTML.Append("<TR  style='height:30px'>");

                    strHTML.Append("<TD nowrap align=Left  > DISCOUNT </TD>");
                    if (ds.Tables[1].Rows[0]["Alias"].ToString().ToUpper().Contains("LUCKY"))
                        strHTML.Append("<TD nowrap align=Right ><B>" + Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString())) + "</B></TD>");
                    else
                        strHTML.Append("<TD nowrap align=Right ><B> </B></TD>");
                    strHTML.Append("<TD nowrap align=Right ><B>" + Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString())) + "</B></TD>");

                    if (ds.Tables[1].Rows[0]["Alias"].ToString().ToUpper().Contains("LUCKY"))
                        strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' >   </TD>");
                    else
                        strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' >  <B>(-" + Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString())) + ")</B>  </TD>");
                    strHTML.Append("</TR>");

                    Variance += (Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString())) * -1);
                    TotalActual += Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString()));
                }
            }

            strHTML.Append(" ");
            var url = "";
            // if (NReport == 1)
            // {
            if (row["Srno"].ToString() == "1")
                url = @"/TandAapproval/FabricPop.aspx?Key=" + Keynumber + "&Key1=F";
            if (row["Srno"].ToString() == "2")
            {
                if (row["PORemark"].ToString().Trim() == "PO" && shipped == 0)
                    url = @"/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + Keynumber + "&Type=A&MatId=" + row["itemID"].ToString();
                else
                    url = @"/TandAapproval/FabricPop.aspx?Key=" + Keynumber + "&Key1=A&MatId=" + row["itemID"].ToString();
            }
            if (row["Srno"].ToString() == "3")
            {
                if (row["PORemark"].ToString().Trim() != "" || shipped == 1)
                {
                    if (row["ItemName"].ToString().ToUpper().Contains("(J)"))
                        url = @"/Production/Report/JobWork/DefaultPopup.aspx?UserControlID=2&Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper() + "&Buyer=&JOBPOP=1";
                    else
                    {
                        if (FRStyle == 1)
                            url = @"/Production/Report/ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + Keynumber + "&MainKey=1&Department=" + row["ItemName"].ToString().ToUpper() + "&IE=1&Buyer=&ItemDesc=TEST&Fabric=0&CostShow=0&Detail=";
                        else
                            url = @"/Production/Report/ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper() + "&IE=1&Buyer=&ItemDesc=TEST&Fabric=0&CostShow=0&Detail=";
                    }
                }
            }
            if (row["Srno"].ToString() == "4")
            {
                if (row["PORemark"].ToString().Trim() != "" || shipped == 1)
                {
                    url = @"/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper();
                }
            }
            // }

            strHTML.Append("<TR style='height:30px'>");
            if (row["RowNo"].ToString() == "1")
            {
                if (row["Head"].ToString() == "Other")
                {
                    float rowspan = Convert.ToSingle(row["RowCnt"].ToString());
                    if (shipped == 1)
                    {
                        //  rowspan++;
                        if (Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString())) > 0)
                            rowspan++;
                    }
                    strHTML.Append("<TD nowrap align=Left rowSpan=" + rowspan + ">" + row["Head"].ToString() + "</TD>");
                    strHTML.Append("<TD nowrap align=Right rowSpan=" + rowspan + ">" + Convert.ToSingle(row["Allocated"].ToString()).ToString("#####0"));
                }
                else
                {
                    strHTML.Append("<TD nowrap align=Left rowSpan=" + row["RowCnt"].ToString() + ">" + row["Head"].ToString() + "</TD>");
                    strHTML.Append("<TD nowrap align=Right rowSpan=" + row["RowCnt"].ToString() + ">" + Convert.ToSingle(row["Allocated"].ToString()).ToString("#####0"));
                }
                if (shipped == 1)
                    if (row["Head"].ToString() == "Other")
                        strHTML.Append("<br/>/ " + (Convert.ToSingle(row["ActualRate_GroupTotal"].ToString()) + (Exchange * -1) + Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString()))).ToString("#####0"));
                    else
                        strHTML.Append("<br/>/ " + (Convert.ToSingle(row["ActualRate_GroupTotal"].ToString())).ToString("#####0"));
                else
                    strHTML.Append("<br/>/ " + Convert.ToSingle(row["POACT_GroupTotal"].ToString()).ToString("#####0"));

                strHTML.Append("</TD>");
                TotalAllocated = TotalAllocated + Convert.ToSingle(row["Allocated"].ToString());
            }


            string NoBreakCss = "", DiffCss = "";

            if (row["ItemName"].ToString() == "TESTING CHARGES")
            {
                NoBreakCss = "";
            }

            if (row["ItemName"].ToString() == "No Breakup")
                NoBreakCss = " background-color:silver; ";

            if (row["Colour"].ToString() == "1" && Convert.ToSingle(row["PreRate"].ToString()) > 0)
                DiffCss = " background-color:silver; ";

            strHTML.Append("<TD nowrap align=Left Style='" + NoBreakCss + "' >" + row["ItemName"].ToString().ToUpper() + "");
            if (row["ItemName"].ToString().ToUpper() == "SEWING" && row["IE_Target"].ToString() == "1")// && row["IE_Target"].ToString() != ""
            {
                if (Convert.ToSingle(row["IE_Target"].ToString()) > Convert.ToSingle(row["Rate"].ToString()) || Convert.ToSingle(row["IE_Target"].ToString()) == 0)
                    strHTML.Append(" <font size=1><B><span style='color:red'>IE Target = " + Convert.ToSingle(row["IE_Target"].ToString()).ToString("#####0.00") + " </B></font> ");
                else
                    strHTML.Append(" <font size=1><B><span style='color:red'>*</B></font> ");
            }

            strHTML.Append("</TD>");
            if (row["Srno"].ToString() == "1" && FRStyle == 1)
            {
                if (row["RowNo"].ToString() == "1")
                {
                    strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + "   >    " + (CommonModule.ConvertStringToFloat(row["ActualRate"].ToString()) == 0 ? "" : CommonModule.ConvertStringToFloat(row["ActualRate"].ToString()).ToString("#####0")) + "   </TD>");
                }
            }
            else
                strHTML.Append("<TD nowrap align=Right >" + (Convert.ToSingle(row["Rate"].ToString()) == 0 ? "" : Convert.ToSingle(row["Rate"].ToString()).ToString("#####0")) + "</TD>");

            var URL_EmpDetail = "javascript:window.open('" + url + "";

            string Colour_Css = "";
            float TotalRate = 0;
            float Color_per = Convert.ToSingle(row["Color_per"].ToString());
            float ActRate = 0;

            foreach (DataRow rowColor in ds.Tables[0].Rows)
            {
                if (row["Head"].ToString() == "Fabric" && rowColor["Head"].ToString() == "Fabric")
                {
                    TotalRate += Convert.ToSingle(row["Allocated"].ToString());// Convert.ToSingle(rowColor["Rate"].ToString() == "" ? "0" : rowColor["Rate"].ToString());

                    if (rowColor["RowNo"].ToString() == "1")
                    {
                        if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 1)
                            ActRate += Convert.ToSingle(rowColor["ActualRate"].ToString() == "" ? "0" : rowColor["ActualRate"].ToString());

                        if (shipped == 0)
                            ActRate += Convert.ToSingle(rowColor["POACT"].ToString() == "" ? "0" : rowColor["POACT"].ToString());
                    }

                }
                else if (row["ItemName"].ToString().ToUpper().Replace(" (J)", "").Contains(rowColor["ItemName"].ToString().ToUpper().Replace(" (J)", "")) && row["ItemName"].ToString() == "3")
                {
                    TotalRate += Convert.ToSingle(rowColor["Rate"].ToString() == "" ? "0" : rowColor["Rate"].ToString());

                    if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 1)
                        ActRate += Convert.ToSingle(rowColor["ActualRate"].ToString() == "" ? "0" : rowColor["ActualRate"].ToString());

                    if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 0)
                        ActRate += Convert.ToSingle(rowColor["POACT"].ToString() == "" ? "0" : rowColor["POACT"].ToString());

                    if (Color_per == 0)
                        Color_per = Convert.ToSingle(rowColor["Color_per"].ToString());
                }
                else if (row["ItemName"].ToString().ToUpper() == rowColor["ItemName"].ToString().ToUpper() && row["ItemName"].ToString() != "3")
                {
                    TotalRate += Convert.ToSingle(rowColor["Rate"].ToString() == "" ? "0" : rowColor["Rate"].ToString());

                    if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 1)
                        ActRate += Convert.ToSingle(rowColor["ActualRate"].ToString() == "" ? "0" : rowColor["ActualRate"].ToString());

                    if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 0)
                        ActRate += Convert.ToSingle(rowColor["POACT"].ToString() == "" ? "0" : rowColor["POACT"].ToString());

                    if (Color_per == 0)
                        Color_per = Convert.ToSingle(rowColor["Color_per"].ToString());
                }




            }

            var VarianceRowSpan = "";
            if (CommonModule.ConvertStringToFloat(row["GroupItemCount"].ToString()) > 1)
                VarianceRowSpan = "Rowspan=" + CommonModule.ConvertStringToFloat(row["GroupItemCount"].ToString());

            if (shipped == 1)
            {
                if (TotalRate > 0)
                {
                    if (((TotalRate + (TotalRate * Color_per) / 100)) < ActRate)
                        Colour_Css = "Style='background-color: yellow;'";
                }

                if (row["Srno"].ToString() == "1")
                {
                    if (row["RowNo"].ToString() == "1")
                    {
                        strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + "   > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + (CommonModule.ConvertStringToFloat(row["ActualRate"].ToString()) == 0 ? "" : CommonModule.ConvertStringToFloat(row["ActualRate"].ToString()).ToString("#####0")) + " </a> </u> </TD>");

                        if (CommonModule.ConvertStringToFloat(CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####")) < 0)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' rowspan=" + row["RowCnt"].ToString() + " ><B> (" + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + ") </TD>");
                        else
                            strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " > " + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + "</TD>");
                        TotalActual += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());
                    }
                }
                else
                {
                    if (CommonModule.ConvertStringToFloat(row["ActualRate"].ToString()) > 1)
                        strHTML.Append("<TD nowrap align=Right   ><u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + CommonModule.ConvertStringToFloat(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString()).ToString("#####0") + " </a> </u> </TD>");
                    else
                        strHTML.Append("<TD nowrap align=Right   ><u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + CommonModule.ConvertStringToFloat(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString()).ToString("#####0.0") + " </a> </u> </TD>");

                    if (row["GroupItemRowNo"].ToString() == "1")
                    {
                        if (CommonModule.ConvertStringToFloat(row["Variance"].ToString()) < 0.8 && CommonModule.ConvertStringToFloat(row["Variance"].ToString()) > -0.8)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' " + VarianceRowSpan + " >  </TD>");
                        else if (CommonModule.ConvertStringToFloat(CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####")) < 0)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' " + VarianceRowSpan + " ><B> (" + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + ") </TD>");
                        else
                            strHTML.Append("<TD nowrap align=Right " + VarianceRowSpan + "  > " + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + "</TD>");
                    }
                    TotalActual += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());
                }
            }
            else
            {
                if (TotalRate < ActRate)
                    Colour_Css = "Style='background-color: yellow;'";

                if (row["Srno"].ToString() == "1")
                {
                    if (row["RowNo"].ToString() == "1")
                    {
                        strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + "   > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + (CommonModule.ConvertStringToFloat(row["POACT"].ToString()) == 0 ? "" : Convert.ToSingle(row["POACT"].ToString()).ToString("#####0")) + " </a> </u> </TD>");
                        if (CommonModule.ConvertStringToFloat(CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####")) < 0)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' rowspan=" + row["RowCnt"].ToString() + " ><B> (" + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + ") </TD>");
                        else
                            strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " > " + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + "</TD>");

                        TotalActual += Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString());
                    }
                }
                else
                {
                    strHTML.Append("<TD nowrap align=Right   > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + (CommonModule.ConvertStringToFloat(row["POACT"].ToString()) == 0 ? "" : Convert.ToSingle(row["POACT"].ToString()).ToString("#####0")) + " </a> </u> </TD>");

                    if (row["GroupItemRowNo"].ToString() == "1")
                    {
                        if (CommonModule.ConvertStringToFloat(row["Variance"].ToString()) < 0.8 && CommonModule.ConvertStringToFloat(row["Variance"].ToString()) > -0.8)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' " + VarianceRowSpan + " > </TD>");
                        else if (CommonModule.ConvertStringToFloat(CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####")) < 0)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' " + VarianceRowSpan + " ><B> (" + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + ") </TD>");
                        else
                            strHTML.Append("<TD nowrap align=Right  " + VarianceRowSpan + " > " + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + "</TD>");
                    }
                    TotalActual += Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString());
                }
                strHTML.Append("<TD nowrap align=Right>" + row["PORemark"].ToString() + "</TD>");

            }

            Variance += CommonModule.ConvertStringToFloat(row["Variance"].ToString());
            strHTML.Append("</TR>");

            FOB = Convert.ToSingle(row["FOB"].ToString());
        }

        var BudMarkup = (Convert.ToSingle(ds.Tables[1].Rows[0]["Booked"])
            - (
            Convert.ToSingle(ds.Tables[0].Compute("sum(Rate)", " ItemName <> 'MARK UP' ")) + (ds.Tables[1].Rows[0]["Alias"].ToString().ToUpper().Contains("LUCKY") ? Math.Abs(Convert.ToSingle(ds.Tables[1].Rows[0]["Discount"].ToString())) : 0)
            ));
        var Markup_per = BudMarkup > 0 ? (BudMarkup * 100 / Convert.ToSingle(ds.Tables[1].Rows[0]["Booked"])) : 0;
        var ActMarkup = Convert.ToSingle(ds.Tables[1].Rows[0]["Booked"]) - (TotalActual);
        var ActMarkup_per = ActMarkup != 0 ? (ActMarkup * 100 / Convert.ToSingle(ds.Tables[1].Rows[0]["Booked"])) : 0;

        strHTML.Append("<TR style='border-top: 2px solid;border-left: 2px solid;border-right: 2px solid;font-size: 14px;' >");
        strHTML.Append("<TD nowrap align=left rowspan=2 > MARK UP </TD>");
        if ((ActMarkup) < 0)
            strHTML.Append("<TD nowrap align=Right rowspan=2  > " + (BudMarkup).ToString("#####") + " / (" + (ActMarkup).ToString("#####") + ") </TD>");
        else
            strHTML.Append("<TD nowrap align=Right rowspan=2  > " + (BudMarkup).ToString("#####") + " / " + (ActMarkup).ToString("#####") + "</TD>");

        strHTML.Append("<TD nowrap align=Left  ><B>MARK UP IN RS.</B> </TD>");
        strHTML.Append("<TD nowrap align=Right ><B>" + BudMarkup.ToString("#####") + "</B></TD>");
        strHTML.Append("<TD nowrap align=Right ><B>" + ActMarkup.ToString("#####") + "</B></TD>");
        if ((ActMarkup - BudMarkup) < 0)
            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' ><B> (" + (ActMarkup - BudMarkup).ToString("#####") + ") </TD>");
        else
            strHTML.Append("<TD nowrap align=Right ><B> " + (ActMarkup - BudMarkup).ToString("#####") + " </TD>");
        strHTML.Append("");
        strHTML.Append("</TR>");

        strHTML.Append("<TR  style='border-bottom: 2px solid;border-left: 2px solid;border-right: 2px solid;font-size: 14px;' >");

        strHTML.Append("<TD nowrap align=Left  ><B>MARK UP IN % </B></TD>");
        strHTML.Append("<TD nowrap align=Right ><B>" + Markup_per.ToString("#####") + "%</B></TD>");
        strHTML.Append("<TD nowrap align=Right ><B>" + ActMarkup_per.ToString("#####") + "%</B></TD>");
        if ((ActMarkup_per - Markup_per) < 0)
            strHTML.Append("<TD nowrap align=Right Style='color: red;' ><B> (" + (ActMarkup_per - Markup_per).ToString("#####") + "%) </TD>");
        else
            strHTML.Append("<TD nowrap align=Right ><B> " + (ActMarkup_per - Markup_per).ToString("#####") + "% </TD>");
        strHTML.Append("");
        strHTML.Append("</TR>");

        Variance += (ActMarkup - BudMarkup);

        strHTML.Append("<TR>");
        strHTML.Append("<TD nowrap align=Right Style='background-color:silver;' colspan=3><b>Booked  " + ds.Tables[1].Rows[0]["Currency_Type"] + " "
            + CommonModule.ConvertStringToFloat(ds.Tables[1].Rows[0]["Avg_Rate"].ToString()).ToString("####.##"));//+ " @ " + ds.Tables[2].Rows[0]["Ecurr_Conv"]
        if (shipped == 1)
            strHTML.Append(", Shipped  " + ds.Tables[1].Rows[0]["Currency_Type"] + " " + CommonModule.ConvertStringToFloat(ds.Tables[1].Rows[0]["ShipRate"].ToString()).ToString("####.##"));                                                                                                                                                                                                                                                                                                                                                                                                                                  //   strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + ds.Tables[0].Compute("sum(PreRate)", "") + "</B></TD>");
        strHTML.Append("</b></TD>");                                                                                                                                                                                                                                                                                                                                                                                                                                   //   strHTML.Append(" < TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (Convert.ToSingle(ds.Tables[0].Compute("sum(PreRate)", "")) * 100 / FOB).ToString("######.00") + "</B></TD>");Convert.ToSingle(ds.Tables[0].Compute("sum(Rate)", " ItemName <> 'MARK UP' ")).ToString("######") 
        strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + Convert.ToSingle(ds.Tables[1].Rows[0]["Booked"]).ToString("######") + "</B></TD>");

        strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + Convert.ToSingle(ds.Tables[1].Rows[0]["Booked"]).ToString("######") + "</B></TD>");
        strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B></B></TD>");//" + Variance.ToString("######") + "
        strHTML.Append("");

        strHTML.Append("</TR>");


        if (shipped == 1)
        {

            StringBuilder objStrShip = new StringBuilder();
            objStrShip.Append("<Table border=1 cellpadding=3 style='width:100%; font: 13px Arial, Helvetica, sans-serif; border-collapse: collapse;' >");
            objStrShip.Append("<Tr  style='height:28px'>");
            objStrShip.Append("<TD style=width:50%><b>Fabric</b> => ");
            if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0")
                objStrShip.Append(" In Store : " + ds.Tables[2].Rows[0]["leftOver"]);

            if (ds.Tables[2].Rows[0]["FOCFabAmount"].ToString() != "0")
                objStrShip.Append(" FOC : " + ds.Tables[2].Rows[0]["FOCFabAmount"]);

            if (ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "")
                objStrShip.Append(" Reusable : " + ds.Tables[2].Rows[0]["ReusableFab"]);

            if (ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "")
                objStrShip.Append(" Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockFabAmt"]);
            objStrShip.Append("</TD>");

            objStrShip.Append("<TD><b>Order Qty :</b></td>");
            objStrShip.Append("<TD style='text-align:right;' >" + ds.Tables[1].Rows[0]["Quantity"].ToString() + "</td>");
            if (ds.Tables[1].Rows[0]["specSheetID"].ToString() == "0")
                objStrShip.Append("<td class='ts_Class' Rowspan='6' Colspan='2' > <img src='http://192.168.41.4:89/images/No_Image_Available.png' style='width:120px;' /> </td>");
            else
                objStrShip.Append("<td class='ts_Class' Rowspan='6' Colspan='2' ><div class='zoom'> <img src='http://192.168.41.4:89/ImageGenerator/getBOMimgBoth.aspx?id=" + ds.Tables[1].Rows[0]["specSheetID"].ToString() + "' style='width:130px;height:130px' /> </div> </td>");

            objStrShip.Append("</TR>");


            objStrShip.Append("<Tr style='height:28px;'>");
            objStrShip.Append("<TD ><b>Accessory</b> => ");
            if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0")
                objStrShip.Append(" In Store : " + ds.Tables[2].Rows[0]["leftOverAcc"]);


            if (ds.Tables[2].Rows[0]["FOCAccAmount"].ToString() != "0")
                objStrShip.Append(" FOC : " + ds.Tables[2].Rows[0]["FOCAccAmount"]);

            if (ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "")
                objStrShip.Append(" Reusable : " + ds.Tables[2].Rows[0]["ReusableAcc"]);
            if (ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "")
                objStrShip.Append("  Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockAccAmt"]);

            objStrShip.Append("</TD>");

            objStrShip.Append("<TD><b>Cut Qty:</b></td>");
            objStrShip.Append("<TD style='text-align:right;' >" + ds.Tables[1].Rows[0]["Cut_Qty"].ToString() + "</td>");

            objStrShip.Append("</Tr>");

            objStrShip.Append("<Tr style='height:28px'>");

            objStrShip.Append("<TD align=Left   >");
            if (ds.Tables[3].Rows.Count > 0)
            {
                objStrShip.Append(" <b>Production</b> => ");
                objStrShip.Append(" <b>SMV : </b>" + ds.Tables[3].Rows[0]["SMV"].ToString() + ",");
                objStrShip.Append(" <b>Peak Target : </b>" + (ds.Tables[3].Rows[0]["TargetQty"].ToString() == "" ? "0" : ds.Tables[3].Rows[0]["TargetQty"].ToString()) + ",");
                objStrShip.Append(" <b>Achieved  : </b>" + ds.Tables[3].Rows[0]["Achieved"].ToString() + " , ");
                if (ds.Tables[3].Rows[0]["TotalActEff"].ToString() != "")
                    objStrShip.Append(" <b>Eff  : </b>" + ds.Tables[3].Rows[0]["TotalActEff"].ToString() + "% ");

            }
            objStrShip.Append("</TD>");

            objStrShip.Append("<TD> <div style='width:80px;' > <b>Ship Qty :</b>   </td>");
            var url = "/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + Keynumber + "&Department=DISCOUNT";
            var URL_EmpDetail = "javascript:window.open('" + url + "";
            objStrShip.Append("<TD  style='text-align:right;' > <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=700,height=600,scrollbars=1')\"> " + ds.Tables[1].Rows[0]["Shipped_Quantity"].ToString() + " </a> </td>");

            objStrShip.Append("</Tr>");

            str = " Select [dbo].[GetProductionGM]('" + Keynumber + "')  ";
            DataTable dt_Prod = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            string ProdGM = "";
            if (dt_Prod.Rows.Count > 0)
            {
                ProdGM = dt_Prod.Rows[0][0].ToString();
            }


            objStrShip.Append("<Tr>");
            objStrShip.Append("<TD >" + ProdGM + "</TD>");
            objStrShip.Append("<td> <b> Order To Ship :</b> </td>");
            objStrShip.Append("<td  style='text-align:right;'> <b>" + ds.Tables[1].Rows[0]["OrderToShipPer"].ToString() + "% </b> </td>");
            objStrShip.Append("</Tr>");


            objStrShip.Append("<Tr>");
            objStrShip.Append("<TD rowspan=2 >");

            if (FRStyle != 1)
            {
                str = " Select cutQty-isnull(ShippedQty,0) SurQty, C.* from OrderCalcQty O ";
                str += " Left Join ( ";
                str += " 			Select Key_Number,sum(Fresh_First) F, + sum(Fresh_Second) S ";
                str += " ,isnull(sum(Reject),0) + isnull(sum(PCS_Reject),0)  Reject ";
                str += " ,isnull(Sum(Top_Sample),0)  Top_Sample , isnull(sum(Short),0) + isnull(sum(Others),0)  Others";
                str += " from Costing_Surplus Group by Key_Number ";
                str += " ) C ";
                str += " on O.KEY_NUMBER = C.Key_Number ";
                str += " where O.KEY_NUMBER = '" + Keynumber + "' ";
                DataTable dt_Sup = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];


                objStrShip.Append("<table border=1 cellpadding=3 style='width:100%; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
                objStrShip.Append("<Tr Style='background-color:silver;text-align:right;font-weight:bold;'>");
                objStrShip.Append("<TD>Surplus<br/>Qty </TD>");
                objStrShip.Append("<TD>Fresh<br/>(First) </TD>");
                objStrShip.Append("<TD>Fresh<br/>(Second) </TD>");
                objStrShip.Append("<TD>Top/Sample </TD>");
                objStrShip.Append("<TD>Reject </TD>");
                objStrShip.Append("<TD>Other </TD>");
                objStrShip.Append("</Tr>");
                foreach (DataRow row in dt_Sup.Rows)
                {
                    objStrShip.Append("<Tr style='text-align:right;'>");
                    objStrShip.Append("<TD>" + row["SurQty"].ToString() + "</TD>");
                    objStrShip.Append("<TD>" + row["F"].ToString() + "</TD>");
                    objStrShip.Append("<TD>" + row["S"].ToString() + "</TD>");
                    objStrShip.Append("<TD>" + row["Top_Sample"].ToString() + "</TD>");
                    objStrShip.Append("<TD>" + row["Reject"].ToString() + "</TD>");
                    objStrShip.Append("<TD>" + row["Others"].ToString() + "</TD>");
                    objStrShip.Append("</Tr>");
                }
                objStrShip.Append("</table>");
            }
            objStrShip.Append("</TD>");


            objStrShip.Append("<td  colspan='2'  > ");
            if (CommonModule.ConvertStringToInt(ds.Tables[1].Rows[0]["ShortExcess"].ToString()) < 0)
            {
                objStrShip.Append("Excess Ship :  " + Math.Abs(CommonModule.ConvertStringToInt(ds.Tables[1].Rows[0]["ShortExcess"].ToString())) + " >  ");
            }
            else if (CommonModule.ConvertStringToInt(ds.Tables[1].Rows[0]["ShortExcess"].ToString()) > 0)
            {
                objStrShip.Append("Short Ship :<span style='color:red'> " + Math.Abs(CommonModule.ConvertStringToInt(ds.Tables[1].Rows[0]["ShortExcess"].ToString())) + "</span>  ");
            }
            objStrShip.Append("</TD>");
            objStrShip.Append("</Tr>");
            objStrShip.Append("<Tr  >");
            objStrShip.Append("<td  colspan='2'  > </td>");
            objStrShip.Append("</Tr>");

            objStrShip.Append("<Tr  >");
            objStrShip.Append("<TD >" + ds.Tables[1].Rows[0]["Remarks"].ToString().Replace("<br>", " ").Replace("</div>", "<Br/> ").Replace("<div>", " ") + "</TD>");
            objStrShip.Append("<td  colspan='2'  > </td>");

            objStrShip.Append("</Tr>");

            objStrShip.Append("</Table>");

            strHTML.Append("<TR>");
            strHTML.Append("<TD colspan=6  >" + objStrShip.ToString() + "</TD>");
            strHTML.Append("</Tr>");

        }

        strHTML.Append("</table>");

        str = " sp_ShippedRemark '" + Keynumber + "'";
        DataTable dt_Remark_ = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[1];

        StringBuilder strRemark = new StringBuilder();

        if (dt_Remark_.Rows.Count > 0)
        {
            strRemark.Append("<div class='pagebreak'>.</div> <table border=1 cellpadding=3 style='width:780px; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
            strRemark.Append("<TR>");
            strRemark.Append("<TH Width = 80px nowrap align=left >Style</TH>");
            strRemark.Append("<TH Width = 50px nowrap align=left > Colour</TH>");
            strRemark.Append("<TH Width = 50px nowrap align=right > PO Qty <br/><br/>  Ship Qty</TH>");
            strRemark.Append("<TH Width = 50px nowrap align=left > Shipment Remark</TH>");
            strRemark.Append("<TH style='max-width: 200px !important;'  align=left > " + (dt_Remark_.Rows[0]["CheckGm"] == "" ? "" : "Short Ship Remark") + "</TH>");
            strRemark.Append("</TR>");
            foreach (DataRow row in dt_Remark_.Rows)
            {
                strRemark.Append("<TR>");
                strRemark.Append("<Td Width = 80px nowrap align=left >" + row["StyleNo"] + "</Td>");
                strRemark.Append("<Td Width = 50px nowrap align=left >" + row["Colour"] + "</Td>");
                strRemark.Append("<Td Width = 50px nowrap align=right > " + row["Po_Qty"] + " <br/><br/><br/><br/> " + row["ShpOrd"] + " </Td>");
                strRemark.Append("<Td Width = 50px nowrap align=left > " + row["Shipment_Remark"] + "</Td>");
                strRemark.Append("<Td  align=left > " + row["GM_Remarks"] + "</Td>");
                strRemark.Append("</TR>");
            }
            strRemark.Append("</table>");
        }

        ltrReport.Text = strHTML + strRemark.ToString() + "<div style='font-size: 10px;  text-align: left;'>*     J- Job Work</div>";
    }

    void budReport(string Keynumber, int NReport)
    {
        General objG = new General();
        string str = "Sp_BudComp '" + Keynumber + "',0";
        //DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        DataSet ds = new DataSet();
        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        //connection.Open();
        SqlCommand command = new SqlCommand(str, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);
        //command.ExecuteNonQuery();            
        //  connection.Close();                  
        da.Fill(ds);

        int shipped = 0;
        shipped = Convert.ToInt32(ds.Tables[1].Rows[0]["ShippedStatus"].ToString());

        //string strHTML = "";
        StringBuilder strHTML = new StringBuilder();

        //strHTML = strHTML + "<span style='color:MyMyRed'><B>Buyer : </B>" + ds.Tables[1].Rows[0]["Alias"] + ", <B>Style# : </B>" + obj.ReplaceStyleText(ds.Tables[1].Rows[0]["StyleNo"].ToString(), ds.Tables[1].Rows[0]["StyleNo"].ToString(), Keynumber)        
        //strHTML.Append("<div style='text-align:left;width:100%;padding-left:50px;'><span style='color:MyMyRed'><B>Buyer : </B>" + ds.Tables[1].Rows[0]["Alias"] + ", <B>Style# : </B>" + ds.Tables[1].Rows[0]["StyleNo"].ToString()
        //        + ", <B>Key# : </B> " + Keynumber + ", <B>FOB : </B>" + ds.Tables[1].Rows[0]["Avg_rate_Nu"] + "" + ds.Tables[1].Rows[0]["Currency_Type"]
        //        + "");

        //if (ds.Tables[1].Rows[0]["Approx"].ToString() == "1")
        //    strHTML.Append("<B> (Approx)</B>");

        //strHTML.Append(", <B>Qty : " + ds.Tables[1].Rows[0]["Qty"] + "</B>");
        //if (ds.Tables[2].Rows.Count > 0)
        //{
        //    if (ds.Tables[2].Rows[0]["Cancelled_Qty"].ToString() != "" && ds.Tables[2].Rows[0]["Cancelled_Qty"].ToString() != "0")
        //        strHTML.Append(" (<B>Cancelled : " + ds.Tables[2].Rows[0]["Cancelled_Qty"] + "</B>) ");
        //}
        //strHTML.Append(", <B>" + ds.Tables[1].Rows[0]["Segments"] + "</B></span>");
        //strHTML.Append(", <br/><B> Order Date : </B> " + ds.Tables[1].Rows[0]["ORDER_DATE"] + ", <B>Del. Date : </B> " + ds.Tables[1].Rows[0]["First_delivery_Date"] + ", " + ds.Tables[1].Rows[0]["PDMerchant"] + " / " + ds.Tables[1].Rows[0]["ProdMerchant"] + "");
        //if (ds.Tables[2].Rows.Count > 0)
        //{
        //    if (ds.Tables[2].Rows[0]["Final_Ship_Date"].ToString() != "")
        //        strHTML.Append(", <br/><B>Ship Date : </B> " + ds.Tables[2].Rows[0]["Final_Ship_Date"] + "");
        //}
        //strHTML.Append("</div>");


        strHTML.Append("<div style='text-align:left;width:100%;'><span style='color:MyMyRed'><B>Buyer : </B>" + ds.Tables[1].Rows[0]["Alias"] + ", <B>Style# : </B>" + ds.Tables[1].Rows[0]["StyleNo"].ToString()
        + ", <B>Key# : </B> " + Keynumber + ", <B>FOB : </B>" + ds.Tables[1].Rows[0]["Avg_rate_Nu"] + "" + ds.Tables[1].Rows[0]["Currency_Type"]
        + "");

        if (ds.Tables[1].Rows[0]["Approx"].ToString() == "1")
            strHTML.Append("<B> (Approx)</B>");

        strHTML.Append(", <B>Qty : " + ds.Tables[1].Rows[0]["Qty"] + "</B>");
        if (CommonModule.ConvertStringToFloat(ds.Tables[1].Rows[0]["CancelledQty"].ToString()) > 0)
        {
            if (ds.Tables[1].Rows[0]["CancelledQty"].ToString() != "" && ds.Tables[1].Rows[0]["CancelledQty"].ToString() != "0")
                strHTML.Append(" (<B>Cancelled : " + ds.Tables[1].Rows[0]["CancelledQty"] + "</B>) ");
        }
        strHTML.Append(", <B>" + ds.Tables[1].Rows[0]["Segments"] + "</B></span>");
        strHTML.Append(", <br/><B> Order Date : </B> " + ds.Tables[1].Rows[0]["ORDER_DATE"] + ", <B>Del. Date : </B> " + ds.Tables[1].Rows[0]["First_delivery_Date"] + ", " + ds.Tables[1].Rows[0]["PDMerchant"] + " / " + ds.Tables[1].Rows[0]["ProdMerchant"] + "");
        if (ds.Tables[1].Rows.Count > 0)
        {
            if (ds.Tables[1].Rows[0]["Final_Ship_Date"].ToString() != "")
                strHTML.Append(", <br/><B>Ship Date : </B> " + ds.Tables[1].Rows[0]["Final_Ship_Date"] + "");
        }
        strHTML.Append("</div>");


        strHTML.Append("<table border=1 cellpadding=3 style='width:790px; font: 13px Arial, Helvetica, sans-serif; font-weight: 500; border-collapse: collapse;'>");



        strHTML.Append("<TR>");
        strHTML.Append("<TH   nowrap align=left width=80px  >Head</TH>");
        strHTML.Append("<TH nowrap align=right  width=80px >Budgeted<br/>/Actual</TH>");
        strHTML.Append("<TH  nowrap align=left><B>Item</B></TH>");
        strHTML.Append("<TH  nowrap align=right width=80px >Budgeted</TH>");
        if (shipped == 1)
            strHTML.Append("<TH nowrap align=right width=80px >Actual</TH>");
        else
        {
            strHTML.Append("<TH   nowrap align=right width=80px>PO/GRN</TH>");
        }
        strHTML.Append("<TH   nowrap align=right width=80px > Variance</TH>");
        strHTML.Append("</TR>");

        //strHTML.Append("<TR>");

        ////strHTML.Append("<TD Width = 50px nowrap align=right><B>Initial budget</B></TD>");
        ////strHTML.Append("<TD Width = 50px nowrap align=right><B>%</B></TD>");
        //strHTML.Append("<TD   nowrap align=right><B> Budget</B></TD>");
        ////  strHTML.Append("<TD Width = 50px nowrap align=right><B>%</B></TD>");
        ////   if (shipped == 1)
        ////  {
        //strHTML.Append("<TD  nowrap align=right><B>Actual<br/> cost </B></TD>");
        //strHTML.Append("<TD  nowrap align=right><B>%</B></TD>");
        // }
        //  strHTML.Append("</TR>";


        float Variance = 0;
        float TotalAllocated = 0, FOB = 0, TotalActual = 0;
        float Exchange = 0;
        Exchange = CommonModule.ConvertStringToFloat((CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["Avg_Rate"].ToString()) * CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["cur_rate"].ToString())).ToString("#####"))
              - CommonModule.ConvertStringToFloat((CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["Avg_Rate"].ToString()) * CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["Ecurr_Conv"].ToString())).ToString("#####"));

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            if (row["ItemName"].ToString().Contains("MARK UP"))
                continue;

            if (shipped == 1 && row["ItemName"].ToString().Contains("FACTORY OVERHEAD"))
            {
                if (Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) > 0)
                {
                    strHTML.Append("<TR  style='height:30px'>");

                    strHTML.Append("<TD nowrap align=Left  > DISCOUNT </TD>");
                    if (ds.Tables[1].Rows[0]["Alias"].ToString().ToUpper().Contains("LUCKY"))
                        strHTML.Append("<TD nowrap align=Right ><B>" + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + "</B></TD>");
                    else
                        strHTML.Append("<TD nowrap align=Right ><B> </B></TD>");
                    strHTML.Append("<TD nowrap align=Right ><B>" + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + "</B></TD>");
                    //if (Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) < 0)
                    //    strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' ><B> (" + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + ") </TD>");
                    //else
                    if (ds.Tables[1].Rows[0]["Alias"].ToString().ToUpper().Contains("LUCKY"))
                        strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' >   </TD>");
                    else
                        strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' >  <B>(-" + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + ")</B>  </TD>");
                    strHTML.Append("</TR>");

                    Variance += (Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) * -1);

                    TotalActual += Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString()));

                }
            }

            strHTML.Append(" ");
            var url = "";
            // if (NReport == 1)
            {
                if (row["Srno"].ToString() == "1")
                    url = @"/TandAapproval/FabricPop.aspx?Key=" + Keynumber + "&Key1=F";
                if (row["Srno"].ToString() == "2")
                {
                    if (row["PORemark"].ToString().Trim() == "PO" && shipped == 0)
                        url = @"/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + Keynumber + "&Type=A&MatId=" + row["itemID"].ToString();
                    else
                        url = @"/TandAapproval/FabricPop.aspx?Key=" + Keynumber + "&Key1=A&MatId=" + row["itemID"].ToString();
                }
                if (row["Srno"].ToString() == "3")
                {
                    if (row["PORemark"].ToString().Trim() != "" || shipped == 1)
                    {
                        if (row["ItemName"].ToString().ToUpper().Contains("(J)"))
                            url = @"/Production/Report/JobWork/DefaultPopup.aspx?UserControlID=2&Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper() + "&Buyer=&JOBPOP=1";
                        else
                            url = @"/Production/Report/ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper() + "&IE=1&Buyer=&ItemDesc=TEST&Fabric=0&CostShow=0&Detail=";
                    }
                }
                if (row["Srno"].ToString() == "4")
                {
                    if (row["PORemark"].ToString().Trim() != "" || shipped == 1)
                    {
                        url = @"/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + Keynumber + "&Department=" + row["ItemName"].ToString().ToUpper();
                    }
                }
            }

            strHTML.Append("<TR style='height:30px'>");
            if (row["RowNo"].ToString() == "1")
            {
                if (row["Head"].ToString() == "Other")
                {
                    float rowspan = Convert.ToSingle(row["RowCnt"].ToString());
                    if (shipped == 1)
                    {
                        //  rowspan++;
                        if (Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) > 0)
                            rowspan++;
                    }
                    strHTML.Append("<TD nowrap align=Left rowSpan=" + rowspan + ">" + row["Head"].ToString() + "</TD>");
                    strHTML.Append("<TD nowrap align=Right rowSpan=" + rowspan + ">" + Convert.ToSingle(row["Allocated"].ToString()).ToString("#####0"));
                }
                else
                {
                    strHTML.Append("<TD nowrap align=Left rowSpan=" + row["RowCnt"].ToString() + ">" + row["Head"].ToString() + "</TD>");
                    strHTML.Append("<TD nowrap align=Right rowSpan=" + row["RowCnt"].ToString() + ">" + Convert.ToSingle(row["Allocated"].ToString()).ToString("#####0"));
                }
                if (shipped == 1)
                    if (row["Head"].ToString() == "Other")
                        strHTML.Append("<br/>/ " + (Convert.ToSingle(row["ActualRate_GroupTotal"].ToString()) + (Exchange * -1) + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString()))).ToString("#####0"));
                    else
                        strHTML.Append("<br/>/ " + (Convert.ToSingle(row["ActualRate_GroupTotal"].ToString())).ToString("#####0"));
                else
                    strHTML.Append("<br/>/ " + Convert.ToSingle(row["POACT_GroupTotal"].ToString()).ToString("#####0"));

                strHTML.Append("</TD>");
                TotalAllocated = TotalAllocated + Convert.ToSingle(row["Allocated"].ToString());
            }


            string NoBreakCss = "", DiffCss = "";

            if (row["ItemName"].ToString() == "TESTING CHARGES")
            {
                NoBreakCss = "";
            }

            if (row["ItemName"].ToString() == "No Breakup")
                NoBreakCss = " background-color:silver; ";

            if (row["Colour"].ToString() == "1" && Convert.ToSingle(row["PreRate"].ToString()) > 0)
                DiffCss = " background-color:silver; ";

            strHTML.Append("<TD nowrap align=Left Style='" + NoBreakCss + "' >" + row["ItemName"].ToString().ToUpper() + "");
            if (row["ItemName"].ToString().ToUpper() == "SEWING" && row["IE_Target"].ToString() == "1")// && row["IE_Target"].ToString() != ""
            {
                if (Convert.ToSingle(row["IE_Target"].ToString()) > Convert.ToSingle(row["Rate"].ToString()) || Convert.ToSingle(row["IE_Target"].ToString()) == 0)
                    strHTML.Append(" <font size=1><B><span style='color:red'>IE Target = " + Convert.ToSingle(row["IE_Target"].ToString()).ToString("#####0.00") + " </B></font> ");
                else
                    strHTML.Append(" <font size=1><B><span style='color:red'>*</B></font> ");
            }

            strHTML.Append("</TD>");

            //  strHTML.Append("<TD nowrap align=Right Style='" + NoBreakCss + DiffCss + "' >" + Convert.ToSingle(row["PreRate"].ToString()).ToString("#####0.00") + "</TD>");
            // strHTML.Append("<TD nowrap align=Right Style='" + NoBreakCss + "' >" + Convert.ToSingle(row["PreRate_Per"].ToString()).ToString("#####0.00") + "</TD>");  Style='" + NoBreakCss + DiffCss + "'
            strHTML.Append("<TD nowrap align=Right >" + (Convert.ToSingle(row["Rate"].ToString()) == 0 ? "" : Convert.ToSingle(row["Rate"].ToString()).ToString("#####0")) + "</TD>");
            //   strHTML.Append("<TD nowrap align=Right Style='" + NoBreakCss + "' >" + Convert.ToSingle(row["Rate_Per"].ToString()).ToString("#####0.00") + "</TD>");

            var URL_EmpDetail = "javascript:window.open('" + url + "";

            string Colour_Css = "";
            float TotalRate = 0;
            float Color_per = Convert.ToSingle(row["Color_per"].ToString());
            float ActRate = 0;

            foreach (DataRow rowColor in ds.Tables[0].Rows)
            {
                if (row["Head"].ToString() == "Fabric" && rowColor["Head"].ToString() == "Fabric")
                {
                    TotalRate += Convert.ToSingle(row["Allocated"].ToString());// Convert.ToSingle(rowColor["Rate"].ToString() == "" ? "0" : rowColor["Rate"].ToString());

                    if (rowColor["RowNo"].ToString() == "1")
                    {
                        if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 1)
                            ActRate += Convert.ToSingle(rowColor["ActualRate"].ToString() == "" ? "0" : rowColor["ActualRate"].ToString());

                        if (shipped == 0)
                            ActRate += Convert.ToSingle(rowColor["POACT"].ToString() == "" ? "0" : rowColor["POACT"].ToString());
                    }

                }
                else if (row["ItemName"].ToString().ToUpper().Replace(" (J)", "").Contains(rowColor["ItemName"].ToString().ToUpper().Replace(" (J)", "")) && row["ItemName"].ToString() == "3")
                {
                    TotalRate += Convert.ToSingle(rowColor["Rate"].ToString() == "" ? "0" : rowColor["Rate"].ToString());

                    if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 1)
                        ActRate += Convert.ToSingle(rowColor["ActualRate"].ToString() == "" ? "0" : rowColor["ActualRate"].ToString());

                    if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 0)
                        ActRate += Convert.ToSingle(rowColor["POACT"].ToString() == "" ? "0" : rowColor["POACT"].ToString());

                    if (Color_per == 0)
                        Color_per = Convert.ToSingle(rowColor["Color_per"].ToString());
                }
                else if (row["ItemName"].ToString().ToUpper() == rowColor["ItemName"].ToString().ToUpper() && row["ItemName"].ToString() != "3")
                {
                    TotalRate += Convert.ToSingle(rowColor["Rate"].ToString() == "" ? "0" : rowColor["Rate"].ToString());

                    if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 1)
                        ActRate += Convert.ToSingle(rowColor["ActualRate"].ToString() == "" ? "0" : rowColor["ActualRate"].ToString());

                    if (((ActRate == 0 && row["Head"].ToString() == "Fabric") || row["Head"].ToString() != "Fabric") && shipped == 0)
                        ActRate += Convert.ToSingle(rowColor["POACT"].ToString() == "" ? "0" : rowColor["POACT"].ToString());

                    if (Color_per == 0)
                        Color_per = Convert.ToSingle(rowColor["Color_per"].ToString());
                }




            }

            var VarianceRowSpan = "";
            if (CommonModule.ConvertStringToFloat(row["GroupItemCount"].ToString()) > 1)
                VarianceRowSpan = "Rowspan=" + CommonModule.ConvertStringToFloat(row["GroupItemCount"].ToString());

            if (shipped == 1)
            {
                if (TotalRate > 0)
                {
                    if (((TotalRate + (TotalRate * Color_per) / 100)) < ActRate)
                        Colour_Css = "Style='background-color: yellow;'";
                }

                if (row["Srno"].ToString() == "1")
                {
                    if (row["RowNo"].ToString() == "1")
                    {
                        strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + "   > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + (CommonModule.ConvertStringToFloat(row["ActualRate"].ToString()) == 0 ? "" : CommonModule.ConvertStringToFloat(row["ActualRate"].ToString()).ToString("#####0")) + " </a> </u> </TD>");
                        // strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " >" + (CommonModule.ConvertStringToFloat(row["ActualRate_Per"].ToString()) == 0 ? "" : CommonModule.ConvertStringToFloat(row["ActualRate_Per"].ToString()).ToString()) + "</TD>");

                        if (CommonModule.ConvertStringToFloat(CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####")) < 0)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' rowspan=" + row["RowCnt"].ToString() + " ><B> (" + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + ") </TD>");
                        else
                            strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " > " + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + "</TD>");
                        TotalActual += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());
                    }
                }
                else
                {
                    if (CommonModule.ConvertStringToFloat(row["ActualRate"].ToString()) > 1)
                        strHTML.Append("<TD nowrap align=Right   ><u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + CommonModule.ConvertStringToFloat(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString()).ToString("#####0") + " </a> </u> </TD>");
                    else
                        strHTML.Append("<TD nowrap align=Right   ><u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + CommonModule.ConvertStringToFloat(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString()).ToString("#####0.0") + " </a> </u> </TD>");
                    // strHTML.Append("<TD nowrap align=Right>" + (CommonModule.ConvertStringToFloat(row["ActualRate_Per"].ToString()) == 0 ? "" : CommonModule.ConvertStringToFloat(row["ActualRate_Per"].ToString()).ToString()) + "</TD>");

                    if (row["GroupItemRowNo"].ToString() == "1")
                    {
                        if (CommonModule.ConvertStringToFloat(row["Variance"].ToString()) < 0.8 && CommonModule.ConvertStringToFloat(row["Variance"].ToString()) > -0.8)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' " + VarianceRowSpan + " >  </TD>");
                        else if (CommonModule.ConvertStringToFloat(CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####")) < 0)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' " + VarianceRowSpan + " ><B> (" + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + ") </TD>");
                        else
                            strHTML.Append("<TD nowrap align=Right " + VarianceRowSpan + "  > " + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + "</TD>");
                    }
                    TotalActual += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());
                }
            }
            else
            {
                //if (Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString()) > TotalRate)
                //    Colour_Css = "Style='background-color: yellow;'";
                if (TotalRate < ActRate)
                    Colour_Css = "Style='background-color: yellow;'";

                if (row["Srno"].ToString() == "1")
                {
                    if (row["RowNo"].ToString() == "1")
                    {
                        strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + "   > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + (CommonModule.ConvertStringToFloat(row["POACT"].ToString()) == 0 ? "" : Convert.ToSingle(row["POACT"].ToString()).ToString("#####0")) + " </a> </u> </TD>");
                        //if (Convert.ToSingle(row["POACT_Per"].ToString() == "" ? "0" : row["POACT_Per"].ToString()) > 1)
                        //    strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " >" + (CommonModule.ConvertStringToFloat(row["POACT_Per"].ToString()) == 0 ? "" : Convert.ToSingle(row["POACT_Per"].ToString()).ToString("#####0")) + "</TD>");
                        //else
                        //    strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " > </TD>");


                        if (CommonModule.ConvertStringToFloat(CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####")) < 0)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' rowspan=" + row["RowCnt"].ToString() + " ><B> (" + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + ") </TD>");
                        else
                            strHTML.Append("<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " > " + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + "</TD>");

                        TotalActual += Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString());
                    }
                }
                else
                {
                    strHTML.Append("<TD nowrap align=Right   > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + (CommonModule.ConvertStringToFloat(row["POACT"].ToString()) == 0 ? "" : Convert.ToSingle(row["POACT"].ToString()).ToString("#####0")) + " </a> </u> </TD>");
                    //if (Convert.ToSingle(row["POACT_Per"].ToString() == "" ? "0" : row["POACT_Per"].ToString()) > 1) " + Colour_Css + "
                    //    strHTML.Append("<TD nowrap align=Right>" + (CommonModule.ConvertStringToFloat(row["POACT_Per"].ToString()) == 0 ? "" : Convert.ToSingle(row["POACT_Per"].ToString()).ToString("#####0")) + "</TD>");
                    //else
                    //    strHTML.Append("<TD nowrap align=Right> </TD>");
                    if (row["GroupItemRowNo"].ToString() == "1")
                    {
                        if (CommonModule.ConvertStringToFloat(row["Variance"].ToString()) < 0.8 && CommonModule.ConvertStringToFloat(row["Variance"].ToString()) > -0.8)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' " + VarianceRowSpan + " > </TD>");
                        else if (CommonModule.ConvertStringToFloat(CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####")) < 0)
                            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' " + VarianceRowSpan + " ><B> (" + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + ") </TD>");
                        else
                            strHTML.Append("<TD nowrap align=Right  " + VarianceRowSpan + " > " + CommonModule.ConvertStringToFloat(row["Variance"].ToString()).ToString("#####") + "</TD>");
                    }
                    TotalActual += Convert.ToSingle(row["POACT"].ToString() == "" ? "0" : row["POACT"].ToString());
                }
                strHTML.Append("<TD nowrap align=Right>" + row["PORemark"].ToString() + "</TD>");

            }

            Variance += CommonModule.ConvertStringToFloat(row["Variance"].ToString());
            strHTML.Append("</TR>");

            FOB = Convert.ToSingle(row["FOB"].ToString());
        }

        if (shipped == 1)
        {


            //strHTML.Append("<TR  style='height:30px'>");

            //strHTML.Append("<TD nowrap align=Left  > EXCHANGE FLACTUATION </TD>");
            //strHTML.Append("<TD nowrap align=Left ><B>" + (CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["Avg_Rate"].ToString()) * CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["Ecurr_Conv"].ToString())).ToString("######") + "</B></TD>");
            //strHTML.Append("<TD nowrap align=Left ><B>" + (CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["Avg_Rate"].ToString()) * CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["cur_rate"].ToString())).ToString("######") + "</B></TD>");
            //if (Exchange < 0)
            //    strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' ><B> (" + Exchange.ToString("#####") + ") </TD>");
            //else
            //    strHTML.Append("<TD nowrap align=Right ><B> " + Exchange.ToString("#####") + " </TD>");
            //strHTML.Append("");
            //strHTML.Append("</TR>");


            //Variance += Exchange;
            //TotalActual += (Exchange * -1);



            //if (Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) > 0)
            //{
            //    strHTML.Append("<TR  style='height:30px'>");

            //    strHTML.Append("<TD nowrap align=Left  > DISCOUNT </TD>");
            //    if (ds.Tables[1].Rows[0]["Alias"].ToString().ToUpper().Contains("LUCKY"))
            //        strHTML.Append("<TD nowrap align=Right ><B>" + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + "</B></TD>");
            //    else
            //        strHTML.Append("<TD nowrap align=Right ><B> </B></TD>");
            //    strHTML.Append("<TD nowrap align=Right ><B>" + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + "</B></TD>");
            //    //if (Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) < 0)
            //    //    strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' ><B> (" + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + ") </TD>");
            //    //else
            //    if (ds.Tables[1].Rows[0]["Alias"].ToString().ToUpper().Contains("LUCKY"))
            //        strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' >   </TD>");
            //    else
            //        strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' >  <B>(-" + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + ")</B>  </TD>");
            //    strHTML.Append("</TR>");

            //    Variance += (Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) * -1);

            //    TotalActual += Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString()));

            //}
        }



        var BudMarkup = (Convert.ToSingle(ds.Tables[2].Rows[0]["Booked"])
            - (
            Convert.ToSingle(ds.Tables[0].Compute("sum(Rate)", " ItemName <> 'MARK UP' ")) + (ds.Tables[1].Rows[0]["Alias"].ToString().ToUpper().Contains("LUCKY") ? Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) : 0)
            ));
        var Markup_per = BudMarkup > 0 ? (BudMarkup * 100 / Convert.ToSingle(ds.Tables[2].Rows[0]["Booked"])) : 0;
        var ActMarkup = Convert.ToSingle(ds.Tables[2].Rows[0]["Booked"]) - (TotalActual);
        var ActMarkup_per = ActMarkup != 0 ? (ActMarkup * 100 / Convert.ToSingle(ds.Tables[2].Rows[0]["Booked"])) : 0;

        strHTML.Append("<TR style='border-top: 2px solid;border-left: 2px solid;border-right: 2px solid;font-size: 14px;' >");
        strHTML.Append("<TD nowrap align=left rowspan=2 > MARK UP </TD>");
        if ((ActMarkup) < 0)
            strHTML.Append("<TD nowrap align=Right rowspan=2  > " + (BudMarkup).ToString("#####") + " / (" + (ActMarkup).ToString("#####") + ") </TD>");
        else
            strHTML.Append("<TD nowrap align=Right rowspan=2  > " + (BudMarkup).ToString("#####") + " / " + (ActMarkup).ToString("#####") + "</TD>");

        strHTML.Append("<TD nowrap align=Left  ><B>MARK UP IN RS.</B> </TD>");
        strHTML.Append("<TD nowrap align=Right ><B>" + BudMarkup.ToString("#####") + "</B></TD>");
        strHTML.Append("<TD nowrap align=Right ><B>" + ActMarkup.ToString("#####") + "</B></TD>");
        if ((ActMarkup - BudMarkup) < 0)
            strHTML.Append("<TD nowrap align=Right Style='color: red;font-weight: bold;' ><B> (" + (ActMarkup - BudMarkup).ToString("#####") + ") </TD>");
        else
            strHTML.Append("<TD nowrap align=Right ><B> " + (ActMarkup - BudMarkup).ToString("#####") + " </TD>");
        strHTML.Append("");
        strHTML.Append("</TR>");

        strHTML.Append("<TR  style='border-bottom: 2px solid;border-left: 2px solid;border-right: 2px solid;font-size: 14px;' >");

        strHTML.Append("<TD nowrap align=Left  ><B>MARK UP IN % </B></TD>");
        strHTML.Append("<TD nowrap align=Right ><B>" + Markup_per.ToString("#####") + "%</B></TD>");
        strHTML.Append("<TD nowrap align=Right ><B>" + ActMarkup_per.ToString("#####") + "%</B></TD>");
        if ((ActMarkup_per - Markup_per) < 0)
            strHTML.Append("<TD nowrap align=Right Style='color: red;' ><B> (" + (ActMarkup_per - Markup_per).ToString("#####") + "%) </TD>");
        else
            strHTML.Append("<TD nowrap align=Right ><B> " + (ActMarkup_per - Markup_per).ToString("#####") + "% </TD>");
        strHTML.Append("");
        strHTML.Append("</TR>");

        Variance += (ActMarkup - BudMarkup);


        //ds.Tables[2].Rows[0]["cur_rate"]
        if (shipped == 1)
        {
            strHTML.Append("<TR>");
            strHTML.Append("<TD nowrap align=Right Style='background-color:silver;' colspan=3><b>Booked  " + ds.Tables[1].Rows[0]["Currency_Type"] + " " + CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["Avg_Rate"].ToString()).ToString("####.##") + ", Shipped  " + ds.Tables[1].Rows[0]["Currency_Type"] + " " + CommonModule.ConvertStringToFloat(ds.Tables[2].Rows[0]["rate"].ToString()).ToString("####.##") + "</b></TD>");//+ " @ " + ds.Tables[2].Rows[0]["Ecurr_Conv"]
                                                                                                                                                                                                                                                                                                                                                                                                                                            // strHTML.Append("<TD nowrap align=Right Style='background-color:silver;'><B></B></TD>");//" + TotalAllocated.ToString("#######") + "
                                                                                                                                                                                                                                                                                                                                                                                                                                            //strHTML.Append("<TD nowrap align=Left Style='background-color:silver;'></TD>");
                                                                                                                                                                                                                                                                                                                                                                                                                                            //   strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + ds.Tables[0].Compute("sum(PreRate)", "") + "</B></TD>");
                                                                                                                                                                                                                                                                                                                                                                                                                                            //   strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (Convert.ToSingle(ds.Tables[0].Compute("sum(PreRate)", "")) * 100 / FOB).ToString("######.00") + "</B></TD>");Convert.ToSingle(ds.Tables[0].Compute("sum(Rate)", " ItemName <> 'MARK UP' ")).ToString("######") 
            strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + Convert.ToSingle(ds.Tables[2].Rows[0]["Booked"]).ToString("######") + "</B></TD>");
            //    strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (Convert.ToSingle(ds.Tables[0].Compute("sum(Rate)", "")) * 100 / FOB).ToString("######.00") + "</B></TD>");
            //if (shipped == 1)
            //{
            strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + Convert.ToSingle(ds.Tables[2].Rows[0]["Booked"]).ToString("######") + "</B></TD>");
            strHTML.Append("<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B></B></TD>");//" + Variance.ToString("######") + "
            strHTML.Append("");
            //}
            strHTML.Append("</TR>");




            //strHTML.Append("<TR>";
            //strHTML.Append("<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["Cost"] + " " + ds.Tables[2].Rows[0]["CostDiff"] + "</b></TD>";
            //strHTML.Append("</TR>";

            //strHTML.Append("<TR>";
            //strHTML.Append("<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["ActCost"] + "</b></TD>";
            //strHTML.Append("</TR>";

            //if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0")
            //    {
            //strHTML.Append("<TR  style='height:28px;font-size:13px;'>");
            //strHTML.Append("<TD Colspan=3><b>Fabric</b> => ");
            //if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0")
            //    strHTML.Append(" In Store : " + ds.Tables[2].Rows[0]["leftOver"]);

            //if (ds.Tables[2].Rows[0]["FOCFabAmount"].ToString() != "0")
            //    strHTML.Append(" FOC : " + ds.Tables[2].Rows[0]["FOCFabAmount"]);

            //if (ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "")
            //    strHTML.Append(" Reusable : " + ds.Tables[2].Rows[0]["ReusableFab"]);

            //if (ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "")
            //    strHTML.Append(" Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockFabAmt"]);
            //strHTML.Append("</TD>");

            StringBuilder objStrShip = new StringBuilder();
            objStrShip.Append("<Table border=1 cellpadding=3 style='width:100%; font: 13px Arial, Helvetica, sans-serif; border-collapse: collapse;' >");
            objStrShip.Append("<Tr  style='height:28px'>");
            objStrShip.Append("<TD style=width:50%><b>Fabric</b> => ");
            if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0")
                objStrShip.Append(" In Store : " + ds.Tables[2].Rows[0]["leftOver"]);

            if (ds.Tables[2].Rows[0]["FOCFabAmount"].ToString() != "0")
                objStrShip.Append(" FOC : " + ds.Tables[2].Rows[0]["FOCFabAmount"]);

            if (ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "")
                objStrShip.Append(" Reusable : " + ds.Tables[2].Rows[0]["ReusableFab"]);

            if (ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "")
                objStrShip.Append(" Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockFabAmt"]);
            objStrShip.Append("</TD>");

            objStrShip.Append("<TD><b>Order Qty :</b></td>");
            objStrShip.Append("<TD style='text-align:right;' >" + ds.Tables[2].Rows[0]["Quantity"].ToString() + "</td>");
            if (ds.Tables[2].Rows[0]["specSheetID"].ToString() == "0")
                objStrShip.Append("<td class='ts_Class' Rowspan='6' Colspan='2' > <img src='http://192.168.41.4:89/images/No_Image_Available.png' style='width:120px;' /> </td>");
            else
                objStrShip.Append("<td class='ts_Class' Rowspan='6' Colspan='2' ><div class='zoom'> <img src='http://192.168.41.4:89/ImageGenerator/getBOMimgBoth.aspx?id=" + ds.Tables[2].Rows[0]["specSheetID"].ToString() + "' style='width:130px;height:130px' /> </div> </td>");

            objStrShip.Append("</TR>");

            //objStrShip.Append("<Tr  style='height:28px'>");
            //objStrShip.Append("<td  colspan='4' > <b> Cut To Ship :</b> " + ds.Tables[2].Rows[0]["CutToShipPer"].ToString() + "%  ");
            //if (CommonModule.ConvertStringToInt(ds.Tables[2].Rows[0]["ShortExcess"].ToString()) < 0)
            //{
            //    objStrShip.Append(" ,Excess Ship :  " + Math.Abs(CommonModule.ConvertStringToInt(ds.Tables[2].Rows[0]["ShortExcess"].ToString())) + "  ");
            //}
            //else if (CommonModule.ConvertStringToInt(ds.Tables[2].Rows[0]["ShortExcess"].ToString()) > 0)
            //{
            //    objStrShip.Append(" ,Short Ship :<span style='color:red'> " + Math.Abs(CommonModule.ConvertStringToInt(ds.Tables[2].Rows[0]["ShortExcess"].ToString())) + "</span>  ");
            //}
            //objStrShip.Append("</TD>");
            //objStrShip.Append("</TR>");

            //objStrShip.Append("</Tr>");

            objStrShip.Append("<Tr style='height:28px;'>");
            objStrShip.Append("<TD ><b>Accessory</b> => ");
            if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0")
                objStrShip.Append(" In Store : " + ds.Tables[2].Rows[0]["leftOverAcc"]);


            if (ds.Tables[2].Rows[0]["FOCAccAmount"].ToString() != "0")
                objStrShip.Append(" FOC : " + ds.Tables[2].Rows[0]["FOCAccAmount"]);

            if (ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "")
                objStrShip.Append(" Reusable : " + ds.Tables[2].Rows[0]["ReusableAcc"]);
            if (ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "")
                objStrShip.Append("  Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockAccAmt"]);

            objStrShip.Append("</TD>");

            objStrShip.Append("<TD><b>Cut Qty:</b></td>");
            objStrShip.Append("<TD style='text-align:right;' >" + ds.Tables[2].Rows[0]["Cut_Qty"].ToString() + "</td>");

            //objStrShip.Append("<TD ><b>Cost Per PCS</b></td>");
            //objStrShip.Append("<TD Style='text-align:right;'><b> " + ds.Tables[2].Rows[0]["SaleA"] + "</b></td>");
            objStrShip.Append("</Tr>");

            objStrShip.Append("<Tr style='height:28px'>");

            objStrShip.Append("<TD align=Left   >");
            if (ds.Tables[5].Rows.Count > 0)
            {
                //if (ds.Tables[5].Rows[0]["ShotShip_Remark"].ToString() != "")
                //    strHTML.Append("<TD nowrap align=Left  colspan='3' >'<b>Short Ship Remark :</b> '  <label>" + HttpUtility.HtmlDecode(ds.Tables[5].Rows[0]["ShotShip_Remark"].ToString()) + "  </label></TD>";
                //else

                objStrShip.Append(" <b>Production</b> => ");
                objStrShip.Append(" <b>SMV : </b>" + ds.Tables[5].Rows[0]["SMV"].ToString() + ",");
                objStrShip.Append(" <b>Peak Target : </b>" + (ds.Tables[5].Rows[0]["TargetQty"].ToString() == "" ? "0" : ds.Tables[5].Rows[0]["TargetQty"].ToString()) + ",");
                objStrShip.Append(" <b>Achieved  : </b>" + ds.Tables[5].Rows[0]["Achieved"].ToString() + " , ");
                if (ds.Tables[5].Rows[0]["TotalActEff"].ToString() != "")
                    objStrShip.Append(" <b>Eff  : </b>" + ds.Tables[5].Rows[0]["TotalActEff"].ToString() + "% ");

            }
            objStrShip.Append("</TD>");

            objStrShip.Append("<TD> <div style='width:80px;' > <b>Ship Qty :</b>   </td>");
            var url = "/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + Keynumber + "&Department=DISCOUNT";
            var URL_EmpDetail = "javascript:window.open('" + url + "";
            objStrShip.Append("<TD  style='text-align:right;' > <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=700,height=600,scrollbars=1')\"> " + ds.Tables[2].Rows[0]["Shipped_Quantity"].ToString() + " </a> </td>");
            //objStrShip.Append("<TD style='height:28px'><b>Realized " + ds.Tables[1].Rows[0]["Currency_Type"] + " " + ds.Tables[2].Rows[0]["rate"] + " @ " + ds.Tables[2].Rows[0]["cur_rate"] + "</b></td>");
            //objStrShip.Append("<TD  Style='text-align:right;height:28px'><b> " + ds.Tables[2].Rows[0]["PreCost"] + "</b></td>");
            objStrShip.Append("</Tr>");

            str = " Select [dbo].[GetProductionGM]('" + Keynumber + "')  ";
            DataTable dt_Prod = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            string ProdGM = "";
            if (dt_Prod.Rows.Count > 0)
            {
                ProdGM = dt_Prod.Rows[0][0].ToString();
            }


            objStrShip.Append("<Tr>");
            objStrShip.Append("<TD >" + ProdGM + "</TD>");
            objStrShip.Append("<td> <b> Order To Ship :</b> </td>");
            objStrShip.Append("<td  style='text-align:right;'> <b>" + ds.Tables[2].Rows[0]["OrderToShipPer"].ToString() + "% </b> </td>");
            objStrShip.Append("</Tr>");



            str = " Select cutQty-isnull(ShippedQty,0) SurQty, C.* from OrderCalcQty O ";
            str += " Left Join ( ";
            str += " 			Select Key_Number,sum(Fresh_First) F, + sum(Fresh_Second) S ";
            str += " ,isnull(sum(Reject),0) + isnull(sum(PCS_Reject),0)  Reject ";
            str += " ,isnull(Sum(Top_Sample),0)  Top_Sample , isnull(sum(Short),0) + isnull(sum(Others),0)  Others";
            str += " from Costing_Surplus Group by Key_Number ";
            str += " ) C ";
            str += " on O.KEY_NUMBER = C.Key_Number ";
            str += " where O.KEY_NUMBER = '" + Keynumber + "' ";
            DataTable dt_Sup = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            objStrShip.Append("<Tr>");
            objStrShip.Append("<TD rowspan=2 >");

            objStrShip.Append("<table border=1 cellpadding=3 style='width:100%; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
            objStrShip.Append("<Tr Style='background-color:silver;text-align:right;font-weight:bold;'>");
            objStrShip.Append("<TD>Surplus<br/>Qty </TD>");
            objStrShip.Append("<TD>Fresh<br/>(First) </TD>");
            objStrShip.Append("<TD>Fresh<br/>(Second) </TD>");
            objStrShip.Append("<TD>Top/Sample </TD>");
            objStrShip.Append("<TD>Reject </TD>");
            objStrShip.Append("<TD>Other </TD>");
            objStrShip.Append("</Tr>");
            foreach (DataRow row in dt_Sup.Rows)
            {
                objStrShip.Append("<Tr style='text-align:right;'>");
                objStrShip.Append("<TD>" + row["SurQty"].ToString() + "</TD>");
                objStrShip.Append("<TD>" + row["F"].ToString() + "</TD>");
                objStrShip.Append("<TD>" + row["S"].ToString() + "</TD>");
                objStrShip.Append("<TD>" + row["Top_Sample"].ToString() + "</TD>");
                objStrShip.Append("<TD>" + row["Reject"].ToString() + "</TD>");
                objStrShip.Append("<TD>" + row["Others"].ToString() + "</TD>");
                objStrShip.Append("</Tr>");
            }
            objStrShip.Append("</table>");
            objStrShip.Append("</TD>");


            objStrShip.Append("<td  colspan='2'  > ");
            if (CommonModule.ConvertStringToInt(ds.Tables[2].Rows[0]["ShortExcess"].ToString()) < 0)
            {
                objStrShip.Append("Excess Ship :  " + Math.Abs(CommonModule.ConvertStringToInt(ds.Tables[2].Rows[0]["ShortExcess"].ToString())) + " >  ");
            }
            else if (CommonModule.ConvertStringToInt(ds.Tables[2].Rows[0]["ShortExcess"].ToString()) > 0)
            {
                objStrShip.Append("Short Ship :<span style='color:red'> " + Math.Abs(CommonModule.ConvertStringToInt(ds.Tables[2].Rows[0]["ShortExcess"].ToString())) + "</span>  ");
            }
            objStrShip.Append("</TD>");
            objStrShip.Append("</Tr>");
            objStrShip.Append("<Tr  >");
            objStrShip.Append("<td  colspan='2'  > </td>");
            objStrShip.Append("</Tr>");

            objStrShip.Append("<Tr  >");
            objStrShip.Append("<TD >" + ds.Tables[2].Rows[0]["Remarks"].ToString().Replace("<br>", " ").Replace("</div>", "<Br/> ").Replace("<div>", " ") + "</TD>");
            objStrShip.Append("<td  colspan='2'  > </td>");

            //if (Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString() == "" ? "0" : ds.Tables[2].Rows[0]["Discount"].ToString()) > 0)
            //{
            //    objStrShip.Append("<TD><b>Discount Per PCS </b></TD>");
            //    if (objG.GetAdmin() == 1)
            //    {
            //        url = "/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + Keynumber + "&Department=DISCOUNT";
            //        var URL_Detail = "javascript:window.open('" + url + "";
            //        objStrShip.Append("<TD  Style='text-align:right;' ><b> <u><a herf=\"#\" onClick=\"" + URL_Detail + "','mywi2ndow','width=700,height=600,scrollbars=1')\"> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + " </a> </u></b></TD> ");
            //    }
            //    else
            //    {
            //        objStrShip.Append("<TD  Style='text-align:right;' ><b> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["Discount"].ToString())) + "</b></TD>");
            //    }
            //}
            //else
            //{
            //    objStrShip.Append("<TD  Style='text-align:right;' > </TD>");
            //    objStrShip.Append("<TD  Style='text-align:right;' > </TD>");
            //}
            objStrShip.Append("</Tr>");

            //objStrShip.Append("<Tr style='height:28px'>");
            //if (ds.Tables[2].Rows[0]["specSheetID"].ToString() == "0")
            //    objStrShip.Append("<td class='ts_Class' Rowspan='6' Colspan='2' > <img src='http://192.168.41.4:89/images/No_Image_Available.png' style='width:120px;' /> </td>");
            //else
            //    objStrShip.Append("<td class='ts_Class' Rowspan='6' Colspan='2' ><div class='zoom'> <img src='http://192.168.41.4:89/ImageGenerator/getBOMimgBoth.aspx?id=" + ds.Tables[2].Rows[0]["specSheetID"].ToString() + "' style='width:130px;height:130px' /> </div> </td>");



            //objStrShip.Append("<TD><b>" + (Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString()) < 0 ? "Loss" : "Profit") + " Per PCS </b></TD>");
            //objStrShip.Append("<TD Style='text-align:right;' ><b> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString())) + "</b></TD>");
            //objStrShip.Append("</Tr>");



            //objStrShip.Append("<Tr style='height:28px'>");
            //objStrShip.Append("<TD><b>% of " + (Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString()) < 0 ? "Loss" : "Profit") + " </b></TD>");
            //objStrShip.Append("<TD Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["SaleC"] + "</b></TD>");
            //objStrShip.Append("</Tr>");

            //objStrShip.Append("<TR style='height:28px'>");
            //objStrShip.Append("<TD><b>Sale </b></TD>");
            //objStrShip.Append("<TD Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["Sale"] + "</b></TD>");
            //objStrShip.Append("</TR>");

            //objStrShip.Append("<TR style='height:28px' >");
            //objStrShip.Append("<TD><b>Cost </b></TD>");
            //objStrShip.Append("<TD Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["MainCost"] + "</b></TD>");
            //objStrShip.Append("</TR>");

            //objStrShip.Append("<TR style='height:28px' >");
            //objStrShip.Append("<TD><b>Net " + (Convert.ToSingle(ds.Tables[2].Rows[0]["NetProfit"].ToString()) < 0 ? "(Loss in lacs)" : "") + " </b></TD>");
            //objStrShip.Append("<TD Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["NetProfit"] + "</b></TD>");
            //objStrShip.Append("</TR>");

            objStrShip.Append("</Table>");

            strHTML.Append("<TR>");
            strHTML.Append("<TD colspan=6  >" + objStrShip.ToString() + "</TD>");
            strHTML.Append("</Tr>");


            //  }

            //  if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0")
            //   {
            //strHTML.Append("<TR style='height:28px;font-size:13px;'>");

            //strHTML.Append("</TR>");
            // }


            //if (ds.Tables[5].Rows.Count > 0)
            //{
            //    strHTML.Append("<TR  style='height:28px;font-size:13px;'>");

            //    //if (ds.Tables[5].Rows[0]["ShotShip_Remark"].ToString() != "")
            //    //    strHTML.Append("<TD nowrap align=Left  colspan='3' >'<b>Short Ship Remark :</b> '  <label>" + HttpUtility.HtmlDecode(ds.Tables[5].Rows[0]["ShotShip_Remark"].ToString()) + "  </label></TD>";
            //    //else

            //    strHTML.Append("<TD align=Left colspan='3' > <b>Production</b> => ");
            //    strHTML.Append(" <b>SMV : </b>" + ds.Tables[5].Rows[0]["SMV"].ToString() + ",");
            //    strHTML.Append(" <b>Peak Target : </b>" + (ds.Tables[5].Rows[0]["TargetQty"].ToString() == "" ? "0" : ds.Tables[5].Rows[0]["TargetQty"].ToString()) + ",");
            //    strHTML.Append(" <b>Achieved  : </b>" + ds.Tables[5].Rows[0]["Achieved"].ToString() + " , ");
            //    if (ds.Tables[5].Rows[0]["TotalActEff"].ToString() != "")
            //        strHTML.Append(" <b>Eff  : </b>" + ds.Tables[5].Rows[0]["TotalActEff"].ToString() + "% ");

            //    strHTML.Append("</TD>");


            //    strHTML.Append("</TR>");


            //}


            //strHTML.Append("<TD Colspan=4 RowSpan=6><b>" + StripTagsRegex(ds.Tables[2].Rows[0]["Remarks"].ToString().Replace("<div>", "<div> ")) + "</b></TD>";

            //strHTML.Append("<TD Colspan=3 RowSpan=6>" + ds.Tables[2].Rows[0]["Remarks"].ToString().Replace("<br>", " ").Replace("</div>", "<Br/> ").Replace("<div>", " ") + "</TD>";

            //str = " Select [dbo].[GetProductionGM]('" + Keynumber + "')  ";
            //DataTable dt_Prod = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            //string ProdGM = "";
            //if (dt_Prod.Rows.Count > 0)
            //{
            //    ProdGM = dt_Prod.Rows[0][0].ToString();
            //}

            //strHTML.Append("<TR  style='height:28px;font-size:13px;'>");
            //strHTML.Append("<TD Colspan=3 >" + ProdGM + "</TD>");
            //strHTML.Append("</TR>");

            //strHTML.Append("<TR>");
            //str = " Select cutQty-isnull(ShippedQty,0) SurQty, C.* from OrderCalcQty O ";
            //str += " Left Join ( ";
            //str += " 			Select Key_Number,sum(Fresh_First) F, + sum(Fresh_Second) S ";
            //str += " ,isnull(sum(Reject),0) + isnull(sum(PCS_Reject),0)  Reject ";
            //str += " ,isnull(Sum(Top_Sample),0)  Top_Sample , isnull(sum(Short),0) + isnull(sum(Others),0)  Others";
            //str += " from Costing_Surplus Group by Key_Number ";
            //str += " ) C ";
            //str += " on O.KEY_NUMBER = C.Key_Number ";
            //str += " where O.KEY_NUMBER = '" + Keynumber + "' ";
            //DataTable dt_Sup = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            //strHTML.Append("<TD Colspan=3>");

            //strHTML.Append("<table border=1 cellpadding=3 style='width:100%; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
            //strHTML.Append("<Tr Style='background-color:silver;text-align:right;font-weight:bold;'>");
            //strHTML.Append("<TD>Surplus<br/>Qty </TD>");
            //strHTML.Append("<TD>Fresh<br/>(First) </TD>");
            //strHTML.Append("<TD>Fresh<br/>(Second) </TD>");
            //strHTML.Append("<TD>Top/Sample </TD>");
            //strHTML.Append("<TD>Reject </TD>");
            //strHTML.Append("<TD>Other </TD>");
            //strHTML.Append("</Tr>");
            //foreach (DataRow row in dt_Sup.Rows)
            //{
            //    strHTML.Append("<Tr style='text-align:right;'>");
            //    strHTML.Append("<TD>" + row["SurQty"].ToString() + "</TD>");
            //    strHTML.Append("<TD>" + row["F"].ToString() + "</TD>");
            //    strHTML.Append("<TD>" + row["S"].ToString() + "</TD>");
            //    strHTML.Append("<TD>" + row["Top_Sample"].ToString() + "</TD>");
            //    strHTML.Append("<TD>" + row["Reject"].ToString() + "</TD>");
            //    strHTML.Append("<TD>" + row["Others"].ToString() + "</TD>");
            //    strHTML.Append("</Tr>");
            //}
            //strHTML.Append("</table>");
            //strHTML.Append("</TD>");
            //strHTML.Append("</TR>");



            //strHTML.Append("<TR>");
            //strHTML.Append("<TD Colspan=3 >" + ds.Tables[2].Rows[0]["Remarks"].ToString().Replace("<br>", " ").Replace("</div>", "<Br/> ").Replace("<div>", " ") + "</TD>");
            //strHTML.Append("</TR>");



            //strHTML.Append("<TR>";
            //strHTML.Append("<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["Cost"] + " " + ds.Tables[2].Rows[0]["CostDiff"] + "</b></TD>";
            //strHTML.Append("</TR>";

            //strHTML.Append("<TR>";
            //strHTML.Append("<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["ActCost"] + "</b></TD>";
            //strHTML.Append("</TR>";

            //if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0")
            //{
            //    strHTML.Append("<TR>";
            //    strHTML.Append("<TD Colspan=9><b>Fabric</b> => ";
            //    if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0")
            //        strHTML.Append(" In Store : " + ds.Tables[2].Rows[0]["leftOver"];

            //    if (ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "")
            //        strHTML.Append(" Reusable : " + ds.Tables[2].Rows[0]["ReusableFab"];

            //    if (ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "")
            //        strHTML.Append(" Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockFabAmt"];
            //    strHTML.Append("</TR>";
            //    strHTML.Append("</TR>";
            //}

            //if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0")
            //{
            //    strHTML.Append("<TR>";
            //    strHTML.Append("<TD Colspan=9><b>Accessory</b> => ";
            //    if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0")
            //        strHTML.Append(" In Store : " + ds.Tables[2].Rows[0]["leftOverAcc"];
            //    if (ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "")
            //        strHTML.Append(" Reusable : " + ds.Tables[2].Rows[0]["ReusableAcc"];
            //    if (ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "")
            //        strHTML.Append("  Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockAccAmt"];
            //    strHTML.Append("</TD>";
            //    strHTML.Append("</TR>";
            //}
            //if (ds.Tables[2].Rows[0]["Remarks"].ToString() != "")
            //{
            //    strHTML.Append("<TR>";
            //    strHTML.Append("<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["Remarks"] + "</b></TD>";
            //    strHTML.Append("</TR>";
            //}
        }

        strHTML.Append("</table>");

        str = " sp_ShippedRemark '" + Keynumber + "'";
        DataTable dt_Remark_ = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[1];

        StringBuilder strRemark = new StringBuilder();

        if (dt_Remark_.Rows.Count > 0)
        {
            strRemark.Append("<div class='pagebreak'>.</div> <table border=1 cellpadding=3 style='width:780px; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
            strRemark.Append("<TR>");
            strRemark.Append("<TH Width = 80px nowrap align=left >Style</TH>");
            strRemark.Append("<TH Width = 50px nowrap align=left > Colour</TH>");
            strRemark.Append("<TH Width = 50px nowrap align=right > PO Qty <br/><br/>  Ship Qty</TH>");
            strRemark.Append("<TH Width = 50px nowrap align=left > Shipment Remark</TH>");
            strRemark.Append("<TH style='max-width: 200px !important;'  align=left > " + (dt_Remark_.Rows[0]["CheckGm"] == "" ? "" : "Short Ship Remark") + "</TH>");
            strRemark.Append("</TR>");
            foreach (DataRow row in dt_Remark_.Rows)
            {
                strRemark.Append("<TR>");
                strRemark.Append("<Td Width = 80px nowrap align=left >" + row["StyleNo"] + "</Td>");
                strRemark.Append("<Td Width = 50px nowrap align=left >" + row["Colour"] + "</Td>");
                strRemark.Append("<Td Width = 50px nowrap align=right > " + row["Po_Qty"] + " <br/><br/><br/><br/> " + row["ShpOrd"] + " </Td>");
                strRemark.Append("<Td Width = 50px nowrap align=left > " + row["Shipment_Remark"] + "</Td>");
                strRemark.Append("<Td  align=left > " + row["GM_Remarks"] + "</Td>");
                strRemark.Append("</TR>");
            }
            strRemark.Append("</table>");
        }

        ltrReport.Text = strHTML + strRemark.ToString() + "<div style='font-size: 10px;  text-align: left;'>*     J- Job Work</div>";
    }


    public static string StripTagsRegex(string source)
    {
        return Regex.Replace(source, "<.*?>", string.Empty);
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        ltrReport.Text = "";
        if (rdStyleWise.Checked == true)
            budReport_FR(Request.QueryString["KeyNumber"].ToString(), 0);
        else
            budReport_FR(Request.QueryString["KeyNumber"].ToString(), 1);
    }
}