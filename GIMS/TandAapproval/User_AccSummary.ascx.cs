using System;
using System.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.IO;
using Microsoft.ApplicationBlocks.Data;

public partial class User_AccSummary : System.Web.UI.UserControl
{

    decimal SumAlocValue = 0;
    decimal SumAlocPercentage = 0;
    decimal SumActualValue = 0;
    decimal SumActualPercentage = 0;
    decimal SumPO = 0, SumPOAmt = 0;
    decimal SumLeftOver = 0, SumLeftOverAmt = 0;
    public Globle GBmethod = new Globle();
    public void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                //if (Request.QueryString["Key"] != null)
                //{
                //    ViewState["KeyNumber"] = Request.QueryString["Key"].ToString();
                //    ViewState["Type"] = Request.QueryString["Key1"].ToString();
                //    BindGrid();
                //}
            }
            catch
            {
            }
        }
    }

    public void BindGrid(string KeyNumber, string Type)
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("usp_getbomaccfab", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataSet dt = new DataSet();
            cmd.Parameters.AddWithValue("@Type", Type);
            cmd.Parameters.AddWithValue("@KeyNo", KeyNumber);

            string MatSelected = "";
            if (Request.QueryString["MatID"] != null)
            {
                MatSelected = Request.QueryString["MatID"].ToString();

            }

            if (Request.QueryString["FitterMatID"] != null)
            {
                cmd.Parameters.AddWithValue("@MatID", Request.QueryString["FitterMatID"].ToString());
                MatSelected = Request.QueryString["FitterMatID"].ToString();
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();

            string GRNFlag = "1";
            if (Request.QueryString["GRNFlag"] != null)
                GRNFlag = "0";

            if (dt.Tables[1].Rows.Count > 0)
            {
                //lblBud.Text = dt.Tables[2].Rows[0]["Accessory_Cost"].ToString();
                //gvUserAccSummary.DataSource = dt.Tables[1];
                //gvUserAccSummary.DataBind();
                hd_Style.Value = dt.Tables[1].Rows[0]["StyleNo"].ToString();
                //hd_KeyNumber.Value = KeyNumber;// dt.Rows[0]["Key_Number"].ToString();" + ds.Tables[2].Rows[0]["Fabcost"].ToString() + "

                string str = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; '> ";
                str += "<tr> ";
                string url = @"/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + KeyNumber + "&AccID=&Type=2  ";
                string URL_EmpDetail = "javascript:window.open('" + url + "";
                str += "<td class='GridHeader_Vista' style=' font-weight: bold;border-color:black;text-align:left;width: 150px;' rowspan=2 ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> Accessory </a></td> ";
                str += "<td class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:center' colspan=2 > Allocated (" + dt.Tables[2].Rows[0]["Accessory_Cost"].ToString() + ")  </td> ";
                str += "<td class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:center' colspan=2 > PO  </td> ";
                if (GRNFlag == "1")
                {
                    str += "<td class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:center' colspan=2 > GRN  </td> ";
                    str += "<td class='GridHeader_Vista' style='  padding-right: 2px;border-color:black;font-weight: bold;text-align:center' colspan=2 > LeftOver  </td> ";
                    str += "<td class='GridHeader_Vista' style=' font-weight: bold;border-color:black;text-align:left;width: 40px;SubStyle' rowspan=2 ></td> ";
                }
                str += "</tr> ";

                str += "<tr> ";
                str += "<td class='GridHeader_Vista' style=' padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Value  </td> ";
                str += "<td class='GridHeader_Vista' style=' padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > %  </td> ";
                str += "<td class='GridHeader_Vista' style=' padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Value  </td> ";
                str += "<td class='GridHeader_Vista' style=' padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > %  </td> ";
                if (GRNFlag == "1")
                {
                    str += "<td class='GridHeader_Vista' style=' padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Value  </td> ";
                    str += "<td class='GridHeader_Vista' style=' padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > %  </td> ";

                    str += "<td class='GridHeader_Vista' style=' padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Qty  </td> ";
                    str += "<td class='GridHeader_Vista' style=' padding-right: 2px;border-color:black;font-weight: bold;text-align:right' > Amt  </td> ";
                }
                str += "</tr> ";

                decimal AllocatedVal = 0;
                decimal POVal = 0;
                decimal GRNVal = 0;
                decimal LeftOverVal = 0;
                decimal AllocatedPer = 0;
                decimal POPer = 0;
                decimal GRNPer = 0;
                decimal LeftOverPer = 0;

                decimal TotalAllocatedVal = 0;
                decimal TotalPOVal = 0;
                decimal TotalGRNVal = 0;
                decimal TotalLeftOverVal = 0;
                decimal TotalAllocatedPer = 0;
                decimal TotalPOPer = 0;
                decimal TotalGRNPer = 0;
                decimal TotalLeftOverPer = 0;

             
                string[] MatArray = MatSelected.Split(',');
              //  decimal PRate = 0;
                string Padding = "", Bold = "";
                int cnt = 0;
                int Subcnt = 0;
                foreach (DataRow row in dt.Tables[1].Rows)
                {
                    cnt++;
                    var target = row["MaterialID"].ToString();
                    var results = Array.FindAll(MatArray, s => s.Equals(target));

                    if (results.Length > 0)
                        str += "<tr style='background-color:#e6e5db'> ";
                    else
                        str += "<tr> ";

                    Bold = "";
                    Padding = "";
                    if (row["groupAcc"].ToString() != "0")
                    {
                        if (row["BudGroup"].ToString() == "G")
                            Bold = "font-weight: bold; ";
                        else
                            Padding = "padding-left: 25px";
                    }
                    url = @"/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + KeyNumber + "&AccID=" + row["AccessoryID"].ToString() + "&Type=2  ";
                    URL_EmpDetail = "javascript:window.open('" + url + "";
                    str += " <td  style='padding-right: 5px;" + Padding + "" + Bold + "'  align='left' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  <u>" + row["FabAcc"].ToString() + " </u></a> " + " </td>";



                    AllocatedVal = Convert.ToDecimal(row["Rate"].ToString() == "" ? "0" : row["Rate"].ToString());
                    AllocatedPer = Convert.ToDecimal(row["Cost"].ToString() == "" ? "0" : row["Cost"].ToString());
                    if (row["GroupSrn"].ToString() == "1")
                    {

                        str += " <td  style='padding-right: 5px;" + Bold + "' align='right' rowspan='" + row["GroupCnt"].ToString() + "'  > " + AllocatedVal.ToString("#0.0") + " </td>";

                        str += " <td  style='padding-right: 5px;" + Bold + "' align='right'  rowspan='" + row["GroupCnt"].ToString() + "'   > " + AllocatedPer.ToString("#0.0") + " </td>";
                    }

                    if (row["dependentid"].ToString() == "0")
                    {
                        TotalAllocatedPer += AllocatedPer;
                        TotalAllocatedVal += AllocatedVal;
                    }


                    POVal = Convert.ToDecimal(row["POValue"].ToString() == "" ? "0" : row["POValue"].ToString());


                    url = @"/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNumber + "&Type=A&MatId=" + row["AccessoryID"].ToString() + "";
                    URL_EmpDetail = "javascript:window.open('" + url + "";
                    str += " <td  style='padding-right: 5px;" + Bold + "' align='right' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','POwi2ndow','width=1350,height=700,scrollbars=1')\"> <u>" + POVal.ToString("#0.0") + "</u></a> </td>";
                    POPer = Convert.ToDecimal(row["POPer"].ToString() == "" ? "0" : row["POPer"].ToString());

                    str += " <td  style='padding-right: 5px;" + Bold + "' align='right' > " + POPer.ToString("#0.0") + " </td>";

                    if (GRNFlag == "1")
                    {
                        GRNVal = Convert.ToDecimal(row["ActualValue"].ToString() == "" ? "0" : row["ActualValue"].ToString());
                        // str += " <td  style='padding-right: 5px;" + Bold + "' align='right' > " + GRNVal.ToString("#0.0") + " </td>";

                        //url = @"/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNumber + "&Type=A&MatId=" + row["AccessoryID"].ToString() + "";
                        url = @"/TandAapproval/ProcessFabricLaser.aspx?Style=117713&Key_Number=" + KeyNumber + "&Fab_ID=" + row["AccessoryID"].ToString() + "&PrintID=9999999&ColorID=9999999&QualityID=&MType=A&Size=9999999&AccType=0&Filter=GRN&Process=Process&Import=99999&Units=&Cost=1";
                        URL_EmpDetail = "javascript:window.open('" + url + "";
                        str += " <td  style='padding-right: 5px;" + Bold + "' align='right' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','POwi2ndow','width=1350,height=700,scrollbars=1')\"> <u>" + GRNVal.ToString("#0.0") + "</u></a> </td>";


                        GRNPer = Convert.ToDecimal(row["ActualPer"].ToString() == "" ? "0" : row["ActualPer"].ToString());
                        str += " <td  style='padding-right: 5px;" + Bold + "' align='right' > " + GRNPer.ToString("#0.0") + " </td>";

                        LeftOverVal = Convert.ToDecimal(row["LeftOver"].ToString() == "" ? "0" : row["LeftOver"].ToString());
                        str += " <td  style='padding-right: 5px;" + Bold + "' align='right' > " + LeftOverVal.ToString() + " </td>";

                        LeftOverPer = Convert.ToDecimal(row["LeftOverAmt"].ToString() == "" ? "0" : row["LeftOverAmt"].ToString());
                        str += " <td  style='padding-right: 5px;" + Bold + "' align='right' > " + LeftOverPer.ToString() + " </td>";

                        string budApproval = "select item,convert(varchar,convert(DateTime,DTTM,126),106) dt,id  from VGEMS_LOG..Budgeting_Approval where Key_number = '" + KeyNumber + "' and '" + row["FabAcc"].ToString().Replace("'", "''") + "' like '%'+ Item+ '%' ";
                        DataTable DtApp = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, budApproval).Tables[0];
                        if (DtApp.Rows.Count > 0)
                        {
                            Subcnt++;
                            str += " <td  style='padding-right: 5px' align='left;SubStyle'> <div  class='ApprovalHead' title=" + cnt + " > Approval </div> ";
                            str += " <div id='dv_Approval-" + cnt + "' class='Approvalcontainer'  title=" + cnt + " > ";
                            str += " <table style='width:100%;'> ";
                            foreach (DataRow Arow in DtApp.Rows)
                            {
                                str += " <tr> ";
                                str += " <td>" + Arow["item"].ToString() + " </td>";
                                url = @"/ImageGenerator/getBOMimg2.aspx?ApprovalId=" + Arow["id"].ToString();
                                URL_EmpDetail = "javascript:window.open('" + url + "";
                                str += " <td><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','POwi2ndow','width=1350,height=700,scrollbars=1')\"> <u>" + Arow["dt"].ToString() + "</u></a>  </td>";
                                str += " </tr> ";
                            }
                            str += " </table> ";
                            str += " </div> </td> ";
                        }
                        else
                            str += " <td  style='padding-right: 5px;SubStyle' align='left'> </td>";
                    }

                    if (row["BudGroup"].ToString() != "G")
                    {
                        TotalPOVal += Convert.ToDecimal(POVal.ToString("#0.0"));
                        TotalPOPer += Convert.ToDecimal(POPer.ToString("#0.0"));
                        TotalGRNVal += Convert.ToDecimal(GRNVal.ToString("#0.0"));
                        TotalGRNPer += Convert.ToDecimal(GRNPer.ToString("#0.0"));
                        TotalLeftOverVal += Convert.ToDecimal(LeftOverVal.ToString("#0.0"));
                        TotalLeftOverPer += Convert.ToDecimal(LeftOverPer.ToString("#0.0"));
                    }

                    str += "</tr> ";
                }


                if (Request.QueryString["FitterMatID"] == null)
                {
                    str += "<tr> ";
                    str += " <td  style='font-weight: bold;  padding-right: 5px' align='left'> Total : </td>";
                    str += " <td  style='font-weight: bold;  padding-right: 5px' align='right'>  " + (TotalAllocatedVal).ToString("#0.0") + "  </td>";
                    str += " <td  style='font-weight: bold;  padding-right: 5px' align='right'>  " + Math.Round(TotalAllocatedPer).ToString("#0.0") + "  </td>";
                    str += " <td  style='font-weight: bold;  padding-right: 5px' align='right'>  " + (TotalPOVal).ToString("#0.0") + "  </td>";
                    str += " <td  style='font-weight: bold;  padding-right: 5px' align='right'>  " + (TotalPOPer).ToString("#0.0") + "  </td>";
                    if (GRNFlag == "1")
                    {
                        str += " <td  style='font-weight: bold;  padding-right: 5px' align='right'>  " + (TotalGRNVal).ToString("#0.0") + "  </td>";
                        str += " <td  style='font-weight: bold;  padding-right: 5px' align='right'>  " + (TotalGRNPer).ToString("#0.0") + "  </td>";
                        str += " <td  style='font-weight: bold;  padding-right: 5px' align='right'>  " + Math.Round(TotalLeftOverVal).ToString() + "  </td>";
                        str += " <td  style='font-weight: bold;  padding-right: 5px' align='right'>  " + Math.Round(TotalLeftOverPer).ToString() + "  </td>";
                        str += " <td  style='font-weight: bold;  padding-right: 5px;SubStyle' align='left'> </td>";
                    }
                    str += "</tr> ";
                }


                str += "</table> ";
                if (Subcnt == 0)
                    str = str.Replace("SubStyle", "display:none");
                ltrAccessory.Text = str;




            }
        }
        catch(Exception e)
        {
        }
    }

    public void GetSum()
    {
        try
        {
            for (int i = 0; i < gvUserAccSummary.Items.Count; i++)
            {
                Label lblAlocValue = ((Label)gvUserAccSummary.Items[i].FindControl("lblAlocValue"));
                Label lblAllocPercentage = ((Label)gvUserAccSummary.Items[i].FindControl("lblAllocPercentage"));
                Label lblActualValue = ((Label)gvUserAccSummary.Items[i].FindControl("lblActualValue"));
                Label lblAlctualPercentage = ((Label)gvUserAccSummary.Items[i].FindControl("lblAlctualPercentage"));
                Label lblLeftOver = ((Label)gvUserAccSummary.Items[i].FindControl("lblLeftOver"));
                Label LblLeftOverAmt = ((Label)gvUserAccSummary.Items[i].FindControl("LblLeftOverAmt"));

                LinkButton lblPOValue = ((LinkButton)gvUserAccSummary.Items[i].FindControl("lblPOValue"));
                Label lblPOPercentage = ((Label)gvUserAccSummary.Items[i].FindControl("lblPOPercentage"));

                if (lblAlocValue.Text != null)
                {
                    try
                    {
                        SumAlocValue = SumAlocValue + Convert.ToDecimal(lblAlocValue.Text);
                    }
                    catch
                    {
                    }
                }
                if (lblAllocPercentage.Text != null)
                {
                    try
                    { SumAlocPercentage = SumAlocPercentage + Convert.ToDecimal(lblAllocPercentage.Text); }
                    catch
                    {
                    }
                }
                if (lblActualValue.Text != null)
                {
                    try
                    { SumActualValue = SumActualValue + Convert.ToDecimal(lblActualValue.Text); }
                    catch
                    {
                    }
                }
                if (lblAlctualPercentage.Text != null)
                {
                    try
                    { SumActualPercentage = SumActualPercentage + Convert.ToDecimal(lblAlctualPercentage.Text); }
                    catch
                    {
                    }
                }

                if (lblLeftOver.Text != null)
                {
                    try
                    { SumLeftOver = SumLeftOver + Convert.ToDecimal(lblLeftOver.Text); }
                    catch
                    {
                    }
                }
                if (LblLeftOverAmt.Text != null)
                {
                    try
                    {
                        SumLeftOverAmt = SumLeftOverAmt + Convert.ToDecimal(LblLeftOverAmt.Text);
                    }
                    catch
                    {
                    }
                }

                if (lblPOValue.Text != null)
                {
                    try
                    { SumPO = SumPO + Convert.ToDecimal(lblPOValue.Text); }
                    catch
                    {
                    }
                }
                if (lblPOPercentage.Text != null)
                {
                    try
                    {
                        SumPOAmt = SumPOAmt + Convert.ToDecimal(lblPOPercentage.Text);
                    }
                    catch
                    {
                    }
                }

            }
        }
        catch
        {
        }
    }

    public void gvUserAccSummary_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {

            if (e.Item is GridHeaderItem)
            {
                ((Label)e.Item.FindControl("lblAllocated")).Text = "Allocated (" + lblBud.Text + ")";
            }
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                string MatSelected = "";
                if (Request.QueryString["MatID"] != null)
                {
                    MatSelected = Request.QueryString["MatID"].ToString();

                }
                string[] MatArray = MatSelected.Split(',');
                var target = ((HiddenField)e.Item.FindControl("hdAccID")).Value;
                var results = Array.FindAll(MatArray, s => s.Equals(target));

                if (results.Length > 0)
                {
                    item.BackColor = System.Drawing.Color.LightGray;
                }
            }
            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;
                GetSum();
                ((Label)e.Item.FindControl("lblTotalAlocValue")).Text = SumAlocValue.ToString();
                ((Label)e.Item.FindControl("lblTotalAllocPercentage")).Text = SumAlocPercentage.ToString();
                ((Label)e.Item.FindControl("lblTotalActualValue")).Text = SumActualValue.ToString();
                ((Label)e.Item.FindControl("lblTotalAlctualPercentage")).Text = SumActualPercentage.ToString();
                ((Label)e.Item.FindControl("lblLeftOverTot")).Text = SumLeftOver.ToString();
                ((Label)e.Item.FindControl("LblLeftOverAmtTot")).Text = SumLeftOverAmt.ToString();

                ((Label)e.Item.FindControl("lblTotalPOValue")).Text = SumPO.ToString();
                ((Label)e.Item.FindControl("lblTotalPOPercentage")).Text = SumPOAmt.ToString();

                SumAlocValue = 0;
                SumAlocPercentage = 0;
                SumActualValue = 0;
                SumActualPercentage = 0;
                SumLeftOver = 0;
                SumLeftOverAmt = 0;
                SumPO = 0;
                SumPOAmt = 0;
            }
        }
        catch
        {
        }
    }

    public void lntbtnAcc_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtnAcc = (LinkButton)sender;
        GridDataItem gvItem = (GridDataItem)lnkbtnAcc.NamingContainer;
        HiddenField hdAccID = (HiddenField)gvItem.FindControl("hdAccID");
        Session["EditableCol"] = "Hide";
        Session["UID"] = ((HiddenField)gvItem.FindControl("HID")).Value;
        string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + hd_KeyNumber.Value.ToString() + "&AccID=" + hdAccID.Value + "&Type=2";
        string s = "window.open('" + url + "', 'popup_windowAccDetails', 'width=1350,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

    protected void lnkbtnAcc_Click(object sender, EventArgs e)
    {
        Session["EditableCol"] = "Hide";
        string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + hd_KeyNumber.Value + "&AccID=" + "" + "&Type=2";
        string s = "window.open('" + url + "', 'popup_windowAccComDetails', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

    protected void lblPOValue_Click(object sender, EventArgs e)
    {
        LinkButton lblPOValue = (LinkButton)sender;
        GridDataItem gvItem = (GridDataItem)lblPOValue.NamingContainer;
        HiddenField hdAccID = (HiddenField)gvItem.FindControl("hdAccID");

        Session["EditableCol"] = "Hide";
        string url = "/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + hd_KeyNumber.Value + "&Type=A&MatId=" + hdAccID.Value + "";
        //string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + hd_KeyNumber.Value + "&AccID=" + "" + "&Type=2";
        string s = "window.open('" + url + "', 'popup_windowAccComDetails', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

    public void ExportToExcel(string KeyNumber, string Type)
    {
        try
        {
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=AccessorySummary.xls");
            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

            HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
            HttpContext.Current.Response.Write(ltrAccessory.Text);
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();

            //Get the data from database into datatable
            //#region Get Datattable
            //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            //SqlCommand cmd = new SqlCommand("usp_getbomaccfab", con);
            //cmd.CommandType = CommandType.StoredProcedure;
            //con.Open();
            //DataTable dt = new DataTable();
            //cmd.Parameters.AddWithValue("@Type", Type);
            //cmd.Parameters.AddWithValue("@KeyNo", KeyNumber);
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //da.Fill(dt);
            //con.Close();

            //dt.Columns["FabAcc"].ColumnName = "Accessory";

            //dt.Columns["Rate"].ColumnName = "Allocated Value";
            //dt.Columns["Cost"].ColumnName = "Allocated %";
            //dt.Columns["ActualValue"].ColumnName = "Actual Value";
            //dt.Columns["ActualPer"].ColumnName = "Actual %";

            //dt.Columns.Remove("AccessoryID");
            //dt.Columns.Remove("Key_Number");

            //dt.Columns.Remove("materialID");



            //decimal AlocValue = 0;
            //decimal AlocPer = 0;
            //decimal ActValue = 0;
            //decimal ActPer = 0;
            //DataRow dr = null;
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    try
            //    {
            //        AlocValue = AlocValue + Convert.ToDecimal(dt.Rows[i]["Allocated Value"].ToString());
            //    }
            //    catch
            //    { }
            //    try
            //    { AlocPer = AlocPer + Convert.ToDecimal(dt.Rows[i]["Allocated %"].ToString()); }
            //    catch
            //    { }
            //    try
            //    { ActValue = ActValue + Convert.ToDecimal(dt.Rows[i]["Actual Value"].ToString()); }
            //    catch
            //    { }
            //    try
            //    { ActPer = ActPer + Convert.ToDecimal(dt.Rows[i]["Actual %"].ToString()); }
            //    catch
            //    { }
            //}
            //dr = dt.NewRow();
            //dr["Accessory"] = "Total";
            //dr["Allocated Value"] = AlocValue.ToString();
            //dr["Allocated %"] = AlocPer.ToString();
            //dr["Actual Value"] = ActValue.ToString();
            //dr["Actual %"] = ActPer.ToString();

            //dt.Rows.Add(dr);


            //#endregion
            //dt.Columns["StyleNo"].SetOrdinal(0);

            ////Create a dummy GridView

            //GridView GridView1 = new GridView();
            //GridView1.AllowPaging = false;
            //GridView1.DataSource = dt;
            //GridView1.DataBind();

            //Response.Clear();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition",
            // "attachment;filename=Accessory_Summary(Key_Number=" + KeyNumber + ").xls");

            //Response.Charset = "";
            //Response.ContentType = "application/vnd.ms-excel";
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
            ////for (int i = 0; i < GridView1.Rows.Count; i++)
            ////{
            ////    //Apply text style to each Row
            ////    GridView1.Rows[i].Attributes.Add("class", "textmode");
            ////}

            //GridView1.RenderControl(hw);
            ////style to format numbers to string
            //string style = @"<style> .textmode { mso-number-format:\@; } </style>";
            //Response.Write(style);
            //Response.Output.Write(sw.ToString());
            //Response.Flush();
            //Response.End();

        }
        catch
        {

        }
    }
}