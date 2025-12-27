using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_Budgeting_BudgetApproval : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LoginName"] == null)
        {
            Session["RedirectURL"] = Request.Url.ToString();
            Response.Redirect("/LoginNew.aspx");
        }

        if (Request.QueryString["KeyNumber"] != null)
        {
            var KeyNumber = Request.QueryString["KeyNumber"].ToString();
            budReport(KeyNumber);

            var Compname = HttpContext.Current.Request.UserHostAddress;
            var Username = Session["LoginName"].ToString();

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Username + "','" + Compname + "','" + KeyNumber + "');", true);
        }
    }

    void budReport(string Keynumber)
    {
        string str = "Sp_BudComp '" + Keynumber + "',1";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        int shipped = 0;
       // shipped = Convert.ToInt32(ds.Tables[1].Rows[0]["ShippedStatus"].ToString());

        string strHTML = "";

        strHTML = strHTML + "<span style='color:MyMyRed'><B>Buyer : </B>" + ds.Tables[1].Rows[0]["Alias"] + ", <B>Style# : </B>" + ds.Tables[1].Rows[0]["StyleNo"]
                + ", <B>Key# : </B> " + Keynumber + ", <B>FOB : </B>" + ds.Tables[1].Rows[0]["Avg_rate_Nu"] + "" + ds.Tables[1].Rows[0]["Currency_Type"]
                + "";

        if (ds.Tables[1].Rows[0]["Approx"].ToString() == "1")
            strHTML = strHTML + "<B> (Approx)</B>";

        strHTML = strHTML + ", <B>Qty : " + ds.Tables[1].Rows[0]["Qty"] + "</B>";
        strHTML = strHTML + ", <B>" + ds.Tables[1].Rows[0]["Segments"] + "</B></span>";
        strHTML = strHTML + ", <br/><B>Del. Date : </B> " + ds.Tables[1].Rows[0]["First_delivery_Date"] + ", " + ds.Tables[1].Rows[0]["PDMerchant"] + " / " + ds.Tables[1].Rows[0]["ProdMerchant"] + "";
        if (ds.Tables.Count > 2)
            strHTML = strHTML + ", <br/><B>Ship Date : </B> " + ds.Tables[2].Rows[0]["Final_Ship_Date"] + "";
        strHTML = strHTML + "<br><br>";

        strHTML = strHTML + "<input id='btnUpdate' type='Button' value='Update' style='margin-right: 171px;float:right;' class='Button'  />";
        strHTML = strHTML + "<input id='btnApproved' type='Button' value='Approved' style='float:right;' class='Button'  />";

        strHTML = strHTML + "<table border=1 cellpadding=3 style='width:360px; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

        strHTML = strHTML + "<TR>";
        strHTML = strHTML + "<TH Width = 80px nowrap align=left Rowspan=2>Head</TH>";
        strHTML = strHTML + "<TH Width = 50px nowrap align=right Rowspan=2>Total Budgeted</TH>";
        strHTML = strHTML + "<TH Width = 230px nowrap align=Center colspan = 4>Budgeted</TH>";
        if (shipped == 1)
            strHTML = strHTML + "<TH Width = 90px nowrap align=Center colspan = 2>Actual</TH>";
        strHTML = strHTML + "</TR>";

        strHTML = strHTML + "<TR>";
        strHTML = strHTML + "<TD Width = 80px nowrap align=left><B>Item</B></TD>";
        //strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>Prev. Amount</B></TD>";
        //strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>%</B></TD>";
        strHTML = strHTML + "<TD Width = 50px nowrap align=right colspan = 2><B>Curr. Amount</B></TD>";
        strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>%</B></TD>";
        if (shipped == 1)
        {
            strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>Amount</B></TD>";
            strHTML = strHTML + "<TD Width = 50px nowrap align=right><B>%</B></TD>";
        }
        strHTML = strHTML + "</TR><tbody>";

        float TotalAllocated = 0, FOB = 0, TotalActual = 0;
        int rowCnt = 1;


        foreach (DataRow row in ds.Tables[0].Rows)
        {

            strHTML = strHTML + "<TR>";
            if (row["RowNo"].ToString() == "1")
            {
                strHTML = strHTML + "<TD nowrap align=Left rowSpan=" + row["RowCnt"].ToString() + ">" + row["Head"].ToString() + "</TD>";
                strHTML = strHTML + "<TD nowrap align=Right rowSpan=" + row["RowCnt"].ToString() + ">" + Convert.ToSingle(row["Allocated"].ToString()).ToString("#####0.00") + "</TD>";
                TotalAllocated = TotalAllocated + Convert.ToSingle(row["Allocated"].ToString());
            }

            string NoBreakCss = "";

            if (row["ItemName"].ToString() == "No Breakup")
                NoBreakCss = " background-color:silver; ";

            //if (row["Colour"].ToString() == "1")
                //DiffCss = " background-color:silver; ";

            strHTML = strHTML + "<TD nowrap align=Left Style='" + NoBreakCss + "' >" + row["ItemName"].ToString().ToUpper() + "";
            if (row["ItemName"].ToString().ToUpper() == "SEWING" && row["IE_Target"].ToString() == "1")// && row["IE_Target"].ToString() != ""
            {
                if (Convert.ToSingle(row["IE_Target"].ToString()) > Convert.ToSingle(row["Rate"].ToString()) || Convert.ToSingle(row["IE_Target"].ToString()) == 0)
                    strHTML = strHTML + " <font size=1><B><span style='color:red'>IE Target = " + Convert.ToSingle(row["IE_Target"].ToString()).ToString("#####0.00") + " </B></font> ";
                else
                    strHTML = strHTML + " <font size=1><B><span style='color:red'>*</B></font> ";

            }
            strHTML = strHTML + "</TD>";

            //strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + DiffCss + "' >" + Convert.ToSingle(row["PreRate"].ToString()).ToString("#####0.00") + "</TD>";
            //strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + "' >" + Convert.ToSingle(row["PreRate_Per"].ToString()).ToString("#####0.00") + "</TD>";
            string txtClass = "style='width: 50px;font-size: 11px;text-align: right;'", txtdisabled = "";
            if (row["Srno"].ToString() != "1" && row["Srno"].ToString() != "2")
                txtdisabled = "disabled=disabled";

            strHTML = strHTML + "<TD nowrap align=Right > ";
            strHTML = strHTML + " <input id='txtRate-" + rowCnt + "' onchange='CalculateRate(" + rowCnt + ")'  type='text' " + txtClass + " " + txtdisabled + " value='" + Convert.ToSingle(row["MainRate"].ToString()).ToString("#####0.00") + "' />";
            strHTML = strHTML + " <input id='hdQUANTITY-" + rowCnt + "' type='hidden' value='" + row["QUANTITY"].ToString() + "' />";
            strHTML = strHTML + " <input id='hdTOTALQUANTITY-" + rowCnt + "' type='hidden' value='" + row["TotalQUANTITY"].ToString() + "' />";
            strHTML = strHTML + " <input id='hdMatID-" + rowCnt + "' type='hidden' value='" + row["ItemID"].ToString() + "' />";
            strHTML = strHTML + " <input id='hdSrNo-" + rowCnt + "' type='hidden' value='" + row["Srno"].ToString() + "' />";
            strHTML = strHTML + " <input id='hdProcess-" + rowCnt + "' type='hidden' value='" + row["Process"].ToString() + "' />";
            strHTML = strHTML + " </TD>";


            // QUANTITY
            // TotalQUANTITY + DiffCss

            strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss  + "' ><label id='lblrate-" + rowCnt + "'>" + Convert.ToSingle(row["Rate"].ToString()).ToString("#####0.00") + "</label></TD>";
            strHTML = strHTML + "<TD nowrap align=Right Style='" + NoBreakCss + "' >" + Convert.ToSingle(row["Rate_Per"].ToString()).ToString("#####0.00") + "</TD>";

            if (shipped == 1)
            {
                if (row["Srno"].ToString() == "1")
                {
                    if (row["RowNo"].ToString() == "1")
                    {
                        strHTML = strHTML + "<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " >" + row["ActualRate"].ToString() + "</TD>";
                        strHTML = strHTML + "<TD nowrap align=Right rowspan=" + row["RowCnt"].ToString() + " >" + row["ActualRate_Per"].ToString() + "</TD>";
                        TotalActual += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());
                    }
                }
                else
                {
                    strHTML = strHTML + "<TD nowrap align=Right>" + row["ActualRate"].ToString() + "</TD>";
                    strHTML = strHTML + "<TD nowrap align=Right>" + row["ActualRate_Per"].ToString() + "</TD>";
                    TotalActual += Convert.ToSingle(row["ActualRate"].ToString() == "" ? "0" : row["ActualRate"].ToString());
                }
            }

            strHTML = strHTML + "</TR>";

            FOB = Convert.ToSingle(row["FOB"].ToString());
            rowCnt++;

        }


        strHTML = strHTML + "</tbody><TR>";
        strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;'><B>Total</B></TD>";
        strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;'><B>" + TotalAllocated.ToString("#######.00") + "</B></TD>";
        strHTML = strHTML + "<TD nowrap align=Left Style='background-color:silver;'></TD>";
        strHTML = strHTML + "<TD nowrap align=Left Style='background-color:silver;'></TD>";
        //strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + ds.Tables[0].Compute("sum(PreRate)", "") + "</B></TD>";
        //strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (Convert.ToSingle(ds.Tables[0].Compute("sum(PreRate)", "")) * 100 / FOB).ToString("######.00") + "</B></TD>";
        strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + ds.Tables[0].Compute("sum(Rate)", "") + "</B></TD>";
        strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (Convert.ToSingle(ds.Tables[0].Compute("sum(Rate)", "")) * 100 / FOB).ToString("######.00") + "</B></TD>";
        if (shipped == 1)
        {
            strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + TotalActual.ToString("######.00") + "</B></TD>";
            strHTML = strHTML + "<TD nowrap align=Right Style='background-color:silver;color:MyMyRed;'><B>" + (TotalActual * 100 / FOB).ToString("######.00") + "</B></TD>";
        }
        strHTML = strHTML + "</TR>";

        if (shipped == 1 && ds.Tables.Count > 2)
        {

            //strHTML = strHTML + "<TR>";
            //strHTML = strHTML + "<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["Cost"] + " " + ds.Tables[2].Rows[0]["CostDiff"] + "</b></TD>";
            //strHTML = strHTML + "</TR>";

            //strHTML = strHTML + "<TR>";
            //strHTML = strHTML + "<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["ActCost"] + "</b></TD>";
            //strHTML = strHTML + "</TR>";

            if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0")
            {
                strHTML = strHTML + "<TR>";
                strHTML = strHTML + "<TD Colspan=4><b>Fabric</b> => ";
                if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0")
                    strHTML = strHTML + " In Store : " + ds.Tables[2].Rows[0]["leftOver"];

                if (ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "")
                    strHTML = strHTML + " Reusable : " + ds.Tables[2].Rows[0]["ReusableFab"];

                if (ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "")
                    strHTML = strHTML + " Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockFabAmt"];
                strHTML = strHTML + "</TD>";
                strHTML = strHTML + "<TD Colspan=5><b>Booked @" + ds.Tables[2].Rows[0]["Avg_Rate"] + "/" + ds.Tables[2].Rows[0]["Ecurr_Conv"] + "</b></td>";

                strHTML = strHTML + "</TR>";
            }

            if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0")
            {
                strHTML = strHTML + "<TR>";
                strHTML = strHTML + "<TD Colspan=4><b>Accessory</b> => ";
                if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0")
                    strHTML = strHTML + " In Store : " + ds.Tables[2].Rows[0]["leftOverAcc"];
                if (ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "")
                    strHTML = strHTML + " Reusable : " + ds.Tables[2].Rows[0]["ReusableAcc"];
                if (ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "")
                    strHTML = strHTML + "  Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockAccAmt"];
                strHTML = strHTML + "</TD>";
                strHTML = strHTML + "<TD Colspan=3><b>Cost Per PCS</b></td>";
                strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;'><b> " + ds.Tables[2].Rows[0]["SaleA"] + "</b></td>";
                strHTML = strHTML + "</TR>";
            }

            strHTML = strHTML + "<TR>";
            strHTML = strHTML + "<TD Colspan=4 RowSpan=6><b>" + StripTagsRegex(ds.Tables[2].Rows[0]["Remarks"].ToString().Replace("<div>", "<div> ")) + "</b></TD>";
            strHTML = strHTML + "<TD Colspan=3><b>Realized @" + ds.Tables[2].Rows[0]["rate"] + "/" + ds.Tables[2].Rows[0]["cur_rate"] + "</b></td>";
            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;'><b> " + ds.Tables[2].Rows[0]["PreCost"] + "</b></td>";
            strHTML = strHTML + "</TR>";

            strHTML = strHTML + "<TR>";
            strHTML = strHTML + "<TD Colspan=3><b>" + (Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString()) < 0 ? "Loss" : "Profit") + " Per PCS </b></TD>";
            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + Math.Abs(Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString())) + "</b></TD>";
            strHTML = strHTML + "</TD>";
            strHTML = strHTML + "</TR>";

            strHTML = strHTML + "<TR>";
            strHTML = strHTML + "<TD Colspan=3><b>% of " + (Convert.ToSingle(ds.Tables[2].Rows[0]["SaleB"].ToString()) < 0 ? "Loss" : "Profit") + " </b></TD>";
            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["SaleC"] + "</b></TD>";
            strHTML = strHTML + "</TD>";
            strHTML = strHTML + "</TR>";

            strHTML = strHTML + "<TR>";
            strHTML = strHTML + "<TD Colspan=3><b>Sale </b></TD>";
            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["Sale"] + "</b></TD>";
            strHTML = strHTML + "</TR>";

            strHTML = strHTML + "<TR>";
            strHTML = strHTML + "<TD Colspan=3><b>Cost </b></TD>";
            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["MainCost"] + "</b></TD>";
            strHTML = strHTML + "</TR>";

            strHTML = strHTML + "<TR>";
            strHTML = strHTML + "<TD Colspan=3><b>Net </b></TD>";
            strHTML = strHTML + "<TD Colspan=2 Style='text-align:right;' ><b> " + ds.Tables[2].Rows[0]["NetProfit"] + "</b></TD>";
            strHTML = strHTML + "</TR>";

            //strHTML = strHTML + "<TR>";
            //strHTML = strHTML + "<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["Cost"] + " " + ds.Tables[2].Rows[0]["CostDiff"] + "</b></TD>";
            //strHTML = strHTML + "</TR>";

            //strHTML = strHTML + "<TR>";
            //strHTML = strHTML + "<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["ActCost"] + "</b></TD>";
            //strHTML = strHTML + "</TR>";

            //if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0")
            //{
            //    strHTML = strHTML + "<TR>";
            //    strHTML = strHTML + "<TD Colspan=9><b>Fabric</b> => ";
            //    if (ds.Tables[2].Rows[0]["leftOver"].ToString() != "0")
            //        strHTML = strHTML + " In Store : " + ds.Tables[2].Rows[0]["leftOver"];

            //    if (ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableFab"].ToString() != "")
            //        strHTML = strHTML + " Reusable : " + ds.Tables[2].Rows[0]["ReusableFab"];

            //    if (ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockFabAmt"].ToString() != "")
            //        strHTML = strHTML + " Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockFabAmt"];
            //    strHTML = strHTML + "</TR>";
            //    strHTML = strHTML + "</TR>";
            //}

            //if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" || ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0")
            //{
            //    strHTML = strHTML + "<TR>";
            //    strHTML = strHTML + "<TD Colspan=9><b>Accessory</b> => ";
            //    if (ds.Tables[2].Rows[0]["leftOverAcc"].ToString() != "0")
            //        strHTML = strHTML + " In Store : " + ds.Tables[2].Rows[0]["leftOverAcc"];
            //    if (ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "0" && ds.Tables[2].Rows[0]["ReusableAcc"].ToString() != "")
            //        strHTML = strHTML + " Reusable : " + ds.Tables[2].Rows[0]["ReusableAcc"];
            //    if (ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "0" && ds.Tables[2].Rows[0]["DeadStockAccAmt"].ToString() != "")
            //        strHTML = strHTML + "  Dead Stock : " + ds.Tables[2].Rows[0]["DeadStockAccAmt"];
            //    strHTML = strHTML + "</TD>";
            //    strHTML = strHTML + "</TR>";
            //}
            //if (ds.Tables[2].Rows[0]["Remarks"].ToString() != "")
            //{
            //    strHTML = strHTML + "<TR>";
            //    strHTML = strHTML + "<TD Colspan=9><b>" + ds.Tables[2].Rows[0]["Remarks"] + "</b></TD>";
            //    strHTML = strHTML + "</TR>";
            //}
        }

        strHTML = strHTML + "</table>";

        ltrReport.Text = strHTML;
    }

    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata, string Key_number, string Username, string Compname)
    {

   
        int Done = 0;
        try
        {
            
            string str = " Sp_CreateBudgetingLog 'Before','','" + Username + "','" + Compname + "','" + Key_number + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            foreach (Grddata row in Grddata.ToList())
            {
                //string MainID = "0";
                if (row.MatType == "1")
                    str = " update Export_Bom_Fabric Set Rate = " + row.Rate + " where  Key_Number  ='" + Key_number + "'  and Fabric = " + row.MatID + " and Process = " + row.Process + " ";
                else
                    str = " update Export_Bom_Accessory Set Rate = " + row.Rate + " where  Key_Number  ='" + Key_number + "'  and Accessory = " + row.MatID + "  ";

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }

            str = "Sp_UpdateBudgeting '" + Key_number + "','0','0'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        catch
        {
        }
        finally
        {
            string str = " Sp_CreateBudgetingLog 'After','','" + Username + "','" + Compname + "','" + Key_number + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        return Done.ToString();
    }

    [WebMethod]
    public static string SaveApproved(string Key_number, string Username, string Compname)
    {

      
        int Done = 0;
        try
        {
            
            string str = " Sp_CreateBudgetingLog 'Before','','" + Username + "','" + Compname + "','" + Key_number + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            str = "update Export_Bom_Accessory Set RateLock='N',RateApprovalBy='" + Username + "',RateApprovalDate=getdate() where Key_Number = '" + Key_number + "' and RateLock='Y' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            str = "update Export_Bom_Fabric Set RateLock='N',RateApprovalBy='" + Username + "',RateApprovalDate=getdate() where Key_Number = '" + Key_number + "' and RateLock='Y' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        }
        catch
        {
        }
        finally
        {
            string str = " Sp_CreateBudgetingLog 'After','','" + Username + "','" + Compname + "','" + Key_number + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        return Done.ToString();
    }


    public class Grddata
    {
        public string MatType { get; set; }
        public string MatID { get; set; }
        public string Process { get; set; }
        public string Rate { get; set; }
    }

    public static string StripTagsRegex(string source)
    {
        return Regex.Replace(source, "<.*?>", string.Empty);
    }
}