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
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.IO;
using Microsoft.ApplicationBlocks.Data;

public partial class User_FabricSummary : System.Web.UI.UserControl
{

    decimal Sum = 0;
    decimal SumLeftOver = 0, SumLeftOverAmt = 0;
    public Globle GBmethod = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                //if (Request.QueryString["Key"] != null)
                //{
                //    ViewState["KeyNumber"] = Request.QueryString["Key"].ToString();

                //    if (Request.QueryString["Key1"].ToString() == "F")
                //    {
                //        BindGrid();
                //    }
                //}
            }
            catch
            {
            }
        }
    }

    public void BindGrid(string KeyNumber)
    {
        try
        {
            string MatSelected = "";
            if (Request.QueryString["MatID"] != null)
            {
                MatSelected = Request.QueryString["MatID"].ToString();
                
            }
            string[] MatArray = MatSelected.Split(',');

            ViewState["KeyNumber"] = KeyNumber;
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_SelectUserFebricSummary", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            cmd.Parameters.AddWithValue("@Stage", 1);
            cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
            cmd.Parameters.AddWithValue("@MaterialType", "F");
            cmd.Parameters.AddWithValue("@MaterialID", "");
            cmd.Parameters.AddWithValue("@ColorID", "");
            cmd.Parameters.AddWithValue("@PrintID", "");
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            dt = ds.Tables[1];
            con.Close();
            if (dt.Rows.Count > 0)
            {
                gvUserFabricSummary.DataSource = dt;
                gvUserFabricSummary.DataBind();
                hd_Style.Value = ds.Tables[0].Rows[0]["StyleNo"].ToString();


                string str = "  <b>" + ds.Tables[2].Rows[0]["Fabcost"].ToString() + " </b>  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; '> ";  
                str += "<tr> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 150px;' rowspan=2 > Fabric </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 100px;' rowspan=2 > Process </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:center'  rowspan=2 > Requisition  </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:center' colspan=4 > PO  </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:center' colspan=4 > GRN  </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:center' colspan=2 > LeftOver  </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 40px;SubStyle' rowspan=2 >  </td> ";
                str += "</tr> ";

                str += "<tr> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Qty </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Rate </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Amt  </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width:35px;' > Cost Per PCS </td> ";

                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Qty </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Rate </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Amt  </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width:35px;' > Cost Per PCS </td> ";

                str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Qty  </td> ";
                str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Amt  </td> ";
                str += "</tr> ";

                decimal Req_Raised = 0;
                decimal Amount = 0;
                decimal LeftOverAmt = 0;
                decimal RecQty = 0;
                decimal POQty = 0;
                decimal POAmt = 0;
                decimal LeftOver = 0;
                decimal POCost = 0;
                decimal GRNCost = 0;

                decimal PCost = 0;
                decimal GCost = 0;

                decimal PRate = 0;
                int cnt = 0;
                int Subcnt = 0;
                foreach (DataRow row in dt.Rows)
                {
                    cnt++;
                    PCost = Convert.ToDecimal(row["POCost"].ToString() == "" ? "0" : row["POCost"].ToString());
                    GCost = Convert.ToDecimal(row["GRNCost"].ToString() == "" ? "0" : row["GRNCost"].ToString());

                    var target = row["MaterialID"].ToString();
                    var results = Array.FindAll(MatArray, s => s.Equals(target));

                    if(results.Length > 0)
                        str += "<tr style='background-color:#e6e5db'> ";
                    else
                        str += "<tr> ";

                    string url = @"/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + KeyNumber + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + "" + "&Type=1  ";
                    string URL_EmpDetail = "javascript:window.open('" + url + "";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + row["Fabric"].ToString() + "</a> " + " </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Process"].ToString() + row["With_Fab"].ToString() + " </td>";


                    url = @"/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNumber + "&MatId=" + row["MaterialID"].ToString() + "&Colorid=" + row["ColorID"].ToString() + "&Print=" + row["PrintID"].ToString() + "&Size=0&AccType=&Type=F&Quality=" + row["QualityID"].ToString() + "&Process=" + row["Process"].ToString() + "&Import=&Units=&Reorder=0";
                    URL_EmpDetail = "javascript:window.open('" + url + "";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' ><u><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + row["Req_Raised"].ToString() + "</a> " + "</u> </td>";

                    //str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Req_Raised"].ToString() + " </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["PoQty"].ToString() + " </td>";
                    PRate = Convert.ToDecimal(row["PoRate"].ToString() == "" ? "0" : row["PoRate"].ToString());
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + PRate.ToString("#0.0") + " </td>";
                                        
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["PoAmount"].ToString() + "</td>";
                    // @"/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNumber + "&Type=A&MatId=" + row["MaterialID"].ToString() + "";

                    url = @"/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNumber + "&MatId=" + row["MaterialID"].ToString() + "&Type=F";
                    URL_EmpDetail = "javascript:window.open('" + url + "";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > <u> <a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + PCost.ToString("####") + "  </a> </u> </td>";

                    url = @"/TandAapproval/ProcessFabricLaser.aspx?Style=117713&Key_Number=" + KeyNumber + "&Fab_ID=" + row["MaterialID"].ToString() + "&PrintID=" + row["PrintID"].ToString() + "&ColorID=" + row["ColorID"].ToString() + "&QualityID=" + row["QualityID"].ToString() + "&MType=F&Size=9999999&AccType=0&Filter=GRN&Process=" + row["Process"].ToString() + "&Import=&Units=&Cost=1";
                    URL_EmpDetail = "javascript:window.open('" + url + "";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','POwi2ndow','width=1350,height=700,scrollbars=1')\"> <u>" + row["RecQty"].ToString() + "</u></a> </td>";


                   // str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["RecQty"].ToString() + " </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Rate"].ToString() + " </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Amount"].ToString() + " </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + GCost.ToString("####") + " </td>";

                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["LeftOver"].ToString() + " </td>";
                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["LeftOverAmt"].ToString() + " </td>";

                   
                    string budApproval = "select item,convert(varchar,convert(DateTime,DTTM,126),106) dt,id  from VGEMS_LOG..Budgeting_Approval where Key_number = '" + KeyNumber + "' and '" + row["Fabric"].ToString().Replace("'", "''") + "' like '%'+ Item+ '%' ";
                    DataTable DtApp = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, budApproval).Tables[0];
                    if (DtApp.Rows.Count > 0)
                    {
                        Subcnt++;

                        str += " <td  style='padding-right: 5px;SubStyle' align='left'> <div  class='ApprovalHead' title=" + cnt + " > Approval </div> ";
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
                        str += " <td  style='border:1px solid black;  padding-right: 5px;SubStyle' align='left'> </td>";


                    str += "</tr> ";

                    Req_Raised += Convert.ToDecimal(row["Req_Raised"].ToString() == "" ? "0" : row["Req_Raised"].ToString());
                    POQty += Convert.ToDecimal(row["PoQty"].ToString() == "" ? "0" : row["PoQty"].ToString());
                    POAmt += Convert.ToDecimal(row["PoAmount"].ToString());

                    RecQty += Convert.ToDecimal(row["RecQty"].ToString() == "" ? "0" : row["RecQty"].ToString());
                    Amount += Convert.ToDecimal(row["Amount"].ToString());

                    POCost += Convert.ToDecimal(row["POCost"].ToString() == "" ? "0" : row["POCost"].ToString());
                    GRNCost += Convert.ToDecimal(row["GRNCost"].ToString() == "" ? "0" : row["GRNCost"].ToString());
         
                    LeftOver += Convert.ToDecimal(row["LeftOverAmt"].ToString() == "" ? "0" : row["LeftOver"].ToString());
                    LeftOverAmt += Convert.ToDecimal(row["LeftOverAmt"].ToString() == "" ? "0" : row["LeftOverAmt"].ToString());
                }

                str += "<tr> ";
                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'> Total : </td>";
                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Math.Round(Req_Raised).ToString() + " </td>";
                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Math.Round(POQty).ToString() + " </td>";
                str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='left'> </td>";
                str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right'> " + Math.Round(POAmt).ToString() + " </td>";
                str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right'> " + (POCost).ToString("####") + " </td>";

                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Math.Round(RecQty).ToString() + " </td>";
                str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='left'> </td>";
                str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right'> " + Math.Round(Amount).ToString() + " </td>";
                str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right'> " + (GRNCost).ToString("####") + " </td>";

                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'>  " + Math.Round(LeftOver).ToString() + "  </td>";
                str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right'>  " + Math.Round(LeftOverAmt).ToString() + "  </td>";

                str += " <td  style='border:1px solid black;  padding-right: 5px;SubStyle' align='left'>  </td>";
                str += "</tr> ";
                str += "</table> ";

                if (Subcnt == 0)
                    str = str.Replace("SubStyle", "display:none");

                ltrFabric.Text = str;
            }
        }
        catch
        {
        }
    }

    public void GetSum()
    {
        try
        {
            for (int i = 0; i < gvUserFabricSummary.Items.Count; i++)
            {
                Label lblAmount = ((Label)gvUserFabricSummary.Items[i].FindControl("lblAmount"));
                Label lblLeftOver = ((Label)gvUserFabricSummary.Items[i].FindControl("lblLeftOver"));
                Label LeftOverAmt = ((Label)gvUserFabricSummary.Items[i].FindControl("LeftOverAmt"));

                if (lblAmount.Text != null)
                {
                    Sum = Sum + Convert.ToDecimal(lblAmount.Text);
                }
                if (lblLeftOver.Text != null)
                {
                    SumLeftOver = SumLeftOver + Convert.ToDecimal(lblLeftOver.Text == "" ? "0": lblLeftOver.Text );

                }

                if (LeftOverAmt.Text != null)
                {
                    SumLeftOverAmt = SumLeftOverAmt + Convert.ToDecimal(LeftOverAmt.Text == "" ? "0" : LeftOverAmt.Text);
                }
            }
        }
        catch
        {
        }
    }

    public void gvUserFabricSummary_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {

        try
        {
           
      

            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;
                GetSum();
                ((Label)e.Item.FindControl("lblTotalAmount")).Text = Sum.ToString();
                ((Label)e.Item.FindControl("LblLeftOverQtyTot")).Text = SumLeftOver.ToString();
                ((Label)e.Item.FindControl("lblLeftOverAmtTot")).Text = SumLeftOverAmt.ToString();
            }
        }
        catch
        {
        }




    }

    public void lntbtnFabric_Click(object sender, EventArgs e)
    {
        try
        {
            // HiddenField HID=(HiddenField)gvUserFabricSummary.FindControl("HID");
            //Cache["UID"] =HID.Value;

            LinkButton lnk = (LinkButton)sender;
            //GridViewRow gvUserFabricSummary = (GridViewRow)lnk.NamingContainer;
            GridDataItem gvUserFabricSummary = (GridDataItem)lnk.NamingContainer;
            HiddenField HID = (HiddenField)gvUserFabricSummary.FindControl("HID");
            Session["UID"] = HID.Value;
            Session["EditableCol"] = "Hide";
            string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + Request.QueryString["Key"].ToString() + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + "" + "&Type=1  ";
            string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

            //LinkButton lnkbtnFabric = (LinkButton)sender;
            //GridDataItem gvItem = (GridDataItem)lnkbtnFabric.NamingContainer;
            //HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
            //HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
            //HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
            //string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + Request.QueryString["Key"].ToString() + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&MaterialID=" + hdMaterialID.Value + "&Type=1";
            //string s = "window.open('" + url + "', 'popup_windowFabricDetails', 'width=1400,height=700,left=10,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        catch
        {
        }
    }

    protected void gvUserFabricSummary_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {

    }

    protected void lnkbtnHeaderFabric_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow gvrow = (GridViewRow)lnk.NamingContainer;
            HiddenField hd = (HiddenField)gvrow.FindControl("HID");
            Session["EditableCol"] = "Hide";
            string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + Request.QueryString["Key"].ToString() + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + hd.Value + "" + "&Type=1";
            string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1300,height=700,left=5 ,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

        }
        catch
        {
        }
    }

    public void ExportToExcel(string KeyNumber)
    {
        try
        {

            //Response.Clear();
            //Response.AddHeader("content-disposition", "attachment;filename=Fabrid_Summary.xls");
            //Response.Charset = "";
            //Response.ContentType = "application/vnd.xls";
            //System.IO.StringWriter stringWrite = new System.IO.StringWriter();
            //System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);

            ////Page.Form.Controls.Add((LinkButton)gvUserFabricSummary.he
            ////.h.Items[i].FindControl("lnkbtnHeaderFabric"));
            //for (int i = 0; i < gvUserFabricSummary.Items.Count; i++)
            //{
            //    Page.Form.Controls.Add((LinkButton)gvUserFabricSummary.Items[i].FindControl("lntbtnFabric"));
            //    Page.Form.Controls.Add((HiddenField)gvUserFabricSummary.Items[i].FindControl("hdPrintID"));
            //    Page.Form.Controls.Add((HiddenField)gvUserFabricSummary.Items[i].FindControl("hdColorID"));
            //    Page.Form.Controls.Add((HiddenField)gvUserFabricSummary.Items[i].FindControl("hdMaterialID"));
            //    Page.Form.Controls.Add((HiddenField)gvUserFabricSummary.Items[i].FindControl("HID"));

            //}


            //foreach (GridHeaderItem headerItem in gvUserFabricSummary.MasterTableView.GetItems(GridItemType.Header))
            //{
            //    LinkButton chk = (LinkButton)headerItem.FindControl("lnkbtnHeaderFabric"); // Get the header checkbox 
            //    Page.Form.Controls.Add(chk);
            //}


            //DivPop.RenderControl(htmlWrite);
            //Response.Write(stringWrite.ToString());
            //Response.End();

            //Get the data from database into datatable

            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=AccessorySummary.xls");
            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

            HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
            HttpContext.Current.Response.Write(ltrFabric.Text);
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();

            //#region Get Datattable
            //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            //SqlCommand cmd = new SqlCommand("sp_SelectUserFebricSummary", con);
            //cmd.CommandType = CommandType.StoredProcedure;
            //con.Open();
            //DataTable dt = new DataTable();
            //cmd.Parameters.AddWithValue("@Stage", 1);
            //cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
            //cmd.Parameters.AddWithValue("@MaterialType", "F");
            //cmd.Parameters.AddWithValue("@MaterialID", "");
            //cmd.Parameters.AddWithValue("@ColorID", "");
            //cmd.Parameters.AddWithValue("@PrintID", "");
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //da.Fill(dt);
            //con.Close();

            //dt.Columns["InStockAmt"].ColumnName = "Left Over Qty";
            //dt.Columns["RecQty"].ColumnName = "Received Qty";

            //dt.Columns.Remove("PrintID");
            //dt.Columns.Remove("ColorID");
            //dt.Columns.Remove("MaterialID");
            //dt.Columns.Remove("ID");
            //dt.Columns.Remove("LeftOver");

            //decimal Amount = 0;

            //DataRow dr = null;
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    try
            //    {
            //        Amount = Amount + Convert.ToDecimal(dt.Rows[i]["Amount"].ToString());
            //    }
            //    catch
            //    {

            //    }

            //}
            //dr = dt.NewRow();
            //dr["Fabric"] = "Total";
            //dr["Amount"] = Amount.ToString();


            //dt.Rows.Add(dr);

            //#endregion

            ////Create a dummy GridView

            //GridView GridView1 = new GridView();
            //GridView1.AllowPaging = false;
            //GridView1.DataSource = dt;
            //GridView1.DataBind();

            //Response.Clear();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition",
            // "attachment;filename=Fabric_Summary(Key_Number=" + KeyNumber + ").xls");

            //Response.Charset = "";
            //Response.ContentType = "application/vnd.ms-excel";
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
            //for (int i = 0; i < GridView1.Rows.Count; i++)
            //{
            //    //Apply text style to each Row
            //    GridView1.Rows[i].Attributes.Add("class", "textmode");
            //}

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


    protected void lnkbntLeftOver_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtnInStockQty = (LinkButton)sender;
        GridDataItem gvItem = (GridDataItem)lnkbtnInStockQty.NamingContainer;
        HiddenField hdstyle = (HiddenField)gvItem.FindControl("hdstyle");

        HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
        HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
        HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
        HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
        HiddenField hdPurType = (HiddenField)gvItem.FindControl("hdPurType");
        HiddenField HdPur_UOM = (HiddenField)gvItem.FindControl("HdPur_UOM");

        string url = "ProcessFabricLaser.aspx?Style=" + hdstyle.Value + "&Key_Number=" + ViewState["KeyNumber"].ToString() + "&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=F&Filter=&Process=" + hdProcess.Value + "&Import=" + hdPurType.Value + "&Units=" + HdPur_UOM.Value + "";
        string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=1000,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

    }
}
