using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class TandAapproval_Controls_ProcessFabricLaser_UC : System.Web.UI.UserControl
{
  //  object sumObject;
  //  decimal SumReceipt = 0;
//    decimal SumIssue = 0;
//    decimal SumRunningBal = 0;
    DataSet ds = new DataSet();
    GGWebService WService = new GGWebService();
    public Globle GBmethod = new Globle();
    protected static string LoginName = "";

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void BindGrid(string style, string Key_Number, string Fab_ID, string PrintID, string ColorID, string QualityID, string MType, string Size
        , string AccType, string Filter, string Process, string Import, string Unit)
    {

        try
        {
            if (Request.QueryString["IE"] == null)
            {
                if (Session["LoginName"] != null)
                    LoginName = Session["LoginName"].ToString();
                else
                    LoginName = "ADMIN";

                var TransferStock = "0";
                if (Request.QueryString["TransferStock"] != null)
                {
                    TransferStock = Request.QueryString["TransferStock"].ToString();
                }

                DataTable dt = new DataTable();
                if (MType == "F")
                {
                    dt = WService.GetPermissions("PROCESS FABRIC LASER", LoginName);
                }
                else
                {
                    dt = WService.GetPermissions("PROCESS ACCESSORY LASER", LoginName);
                }

                DataView Dv = dt.DefaultView;
                Dv.RowFilter = " PermissionName = 'UPLOADDOC' ";
                HPermission.Value = Dv.Count == 0 ? "false" : "true";

                ViewState["MType"] = MType;
                ViewState["Filter"] = Filter;

                var Cost = "0";
                if (Request.QueryString["Cost"] != null)
                    Cost = Request.QueryString["Cost"].ToString();

                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                SqlCommand cmd;
                if (MType == "F")
                {
                    cmd = new SqlCommand("sp_SelectProcessFabricLaser", con);
                    cmd.Parameters.AddWithValue("@PrintID", PrintID);
                    cmd.Parameters.AddWithValue("@QualityID", QualityID);
                }
                else
                {
                    cmd = new SqlCommand("sp_SelectProcessaccLaser", con);
                    cmd.Parameters.AddWithValue("@Size", Size);
                    cmd.Parameters.AddWithValue("@AccType", AccType);
               
                }


                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                cmd.Parameters.AddWithValue("@Style", style);
                cmd.Parameters.AddWithValue("@Key_Number", Key_Number);
                cmd.Parameters.AddWithValue("@Fab_ID", Fab_ID);
                cmd.Parameters.AddWithValue("@ColorID", ColorID);
                cmd.Parameters.AddWithValue("@Filter", Filter);
                cmd.Parameters.AddWithValue("@Process", Process);
                cmd.Parameters.AddWithValue("@Import", Import);
                cmd.Parameters.AddWithValue("@Unit", Unit);
                cmd.Parameters.AddWithValue("@TransferStock", TransferStock);
                cmd.Parameters.AddWithValue("@Cost", Cost);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);

            }
            else
            {
                string str = "Sp_IE_Stock_DetailData '" + Fab_ID + "','" + Size + "','" + ColorID + "','" + AccType + "','" + Request.QueryString["Compcode"].ToString() + "','" + Request.QueryString["Date"].ToString() + "','" + Request.QueryString["StockType"].ToString() + "'  ";
                ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            }


            string Strtable = "<Table><tr><td>";
            Strtable += "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

            Strtable += " <tr>";
            Strtable += "<td colspan=4 style='font-weight: bold;width:100px;text-align:center'>" + ds.Tables[0].Rows[0]["UNITS"].ToString() + "</td>";
            Strtable += " </tr>";


            Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
            Strtable += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>  </td>";
            foreach (DataRow row in ds.Tables[1].Rows)
            {
                Strtable += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>" + row[0] + " </td>";
            }
            Strtable += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>  Total </td>";
            Strtable += " </tr>";

            Strtable += " <tr  style=' border-bottom: solid 2px #000000'>";
            Strtable += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Receive </td>";
            foreach (DataRow row in ds.Tables[1].Rows)
            {
                Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + row[1] + " </td>";
            }
            object TotRec;

            TotRec = (object)ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString();
            if (TotRec.ToString() == "")
            {
                Strtable += " <td align='Right' valign='top' style='font-weight: bold'></td>";
            }
            else
            {
                Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + TotRec + " </td>";
            }


            //Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + ds.Tables[1].Compute("Sum(recvd_qty)", "") + " </td>";
            Strtable += " </tr>";

            Strtable += " <tr  style='border-bottom: solid 2px #000000'>";
            Strtable += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Issue </td>";
            foreach (DataRow row in ds.Tables[1].Rows)
            {
                Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + row[2] + " </td>";
            }
            object TotIssue;

            TotIssue = (object)ds.Tables[1].Compute("Sum(Issue)", "").ToString();
            if (TotIssue.ToString() == "")
            {
                Strtable += " <td align='Right' valign='top' style='font-weight: bold'> </td>";
            }
            else
            {
                Decimal Tot1 = Convert.ToDecimal(ds.Tables[1].Compute("Sum(Issue)", "").ToString());

                Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + Tot1.ToString("#0.00") + " </td>";
            }
            Strtable += " </tr>";

            Strtable += " <tr  style='border-bottom: solid 2px #000000'>";
            Strtable += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Balance  </td>";
            foreach (DataRow row in ds.Tables[1].Rows)
            {
                decimal Bal = Convert.ToDecimal(row[1].ToString() == "" ? "0" : row[1].ToString()) - Convert.ToDecimal(row[2].ToString() == "" ? "0" : row[2].ToString());

                string round2 = Bal.ToString("#0.00");

                Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + round2 + " </td>";
            }

            decimal tot = Convert.ToDecimal(ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString() == "" ? "0" : ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString()) - Convert.ToDecimal(ds.Tables[1].Compute("Sum(Issue)", "").ToString() == "" ? "0" : ds.Tables[1].Compute("Sum(Issue)", "").ToString());

            string round = tot.ToString("#0.00");

            Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + round + " </td>";
            Strtable += " </tr>";

            Strtable += " </table><br/>";

            Strtable += "</td>";
            if (ds.Tables[0].Rows[0]["UNITS"].ToString() == "YRD") // && ds.Tables[0].Rows[0]["UNITS"].ToString() != "BOX" && ds.Tables[0].Rows[0]["UNITS"].ToString() != "PCS")
            {
                Strtable += "<td>";
                Strtable += "</td>";
                Strtable += "<td>";

                Strtable += "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                Strtable += " <tr>";
                Strtable += "<td colspan=4 style='font-weight: bold;width:100px;text-align:center'>MTR</td>";
                Strtable += " </tr>";


                Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>  </td>";
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    Strtable += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>" + row[0] + " </td>";
                }
                Strtable += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>  Total </td>";
                Strtable += " </tr>";

                Strtable += " <tr  style=' border-bottom: solid 2px #000000'>";
                Strtable += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Receive </td>";
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + GBmethod.ConvertToFloat((Convert.ToDouble(row[1]) * 0.9144).ToString(), 2) + " </td>";
                }

                TotRec = (object)ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString();
                if (TotRec.ToString() == "")
                {
                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'></td>";
                }
                else
                {
                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + GBmethod.ConvertToFloat((Convert.ToDouble(TotRec) * 0.9144).ToString(), 2) + " </td>";
                }


                //Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + ds.Tables[1].Compute("Sum(recvd_qty)", "") + " </td>";
                Strtable += " </tr>";

                Strtable += " <tr  style='border-bottom: solid 2px #000000'>";
                Strtable += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Issue </td>";
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + GBmethod.ConvertToFloat((Convert.ToDouble(row[2].ToString()) * 0.9144).ToString(), 2) + " </td>";
                }


                TotIssue = (object)ds.Tables[1].Compute("Sum(Issue)", "").ToString();
                if (TotIssue.ToString() == "")
                {
                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'> </td>";
                }
                else
                {
                    double Tot1 = Convert.ToDouble(ds.Tables[1].Compute("Sum(Issue)", "").ToString()) * 0.9144;

                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + GBmethod.ConvertToFloat(Tot1.ToString(), 2) + " </td>";
                }
                Strtable += " </tr>";

                Strtable += " <tr  style='border-bottom: solid 2px #000000'>";
                Strtable += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Balance  </td>";
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    decimal Bal = Convert.ToDecimal(row[1].ToString() == "" ? "0" : row[1].ToString()) - Convert.ToDecimal(row[2].ToString() == "" ? "0" : row[2].ToString());

                    string round2 = (Convert.ToDouble(Bal) * 0.9144).ToString();

                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + GBmethod.ConvertToFloat(round2, 2) + " </td>";
                }

                tot = Convert.ToDecimal(ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString() == "" ? "0" : ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString()) - Convert.ToDecimal(ds.Tables[1].Compute("Sum(Issue)", "").ToString() == "" ? "0" : ds.Tables[1].Compute("Sum(Issue)", "").ToString());

                round = (Convert.ToDouble(tot) * 0.9144).ToString();

                Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + GBmethod.ConvertToFloat(round, 2) + " </td>";
                Strtable += " </tr>";

                Strtable += " </table><br/>";
                Strtable += " </td>";
            }
            Strtable += " </tr></Table>";


            string checkStatus = string.Empty;
            if (ds.Tables[0].Rows.Count > 0)
            {


                ((Label)this.Parent.FindControl("lblStyle")).Text = ds.Tables[0].Rows[0]["styleno"].ToString();
                ((Label)this.Parent.FindControl("lbl_Item")).Text = ds.Tables[0].Rows[0]["MaterialName_New"].ToString();

                DataTable dtt = new DataTable();

                dtt = ds.Tables[0];
                if (dtt.Rows.Count > 0)
                {
                    Strtable += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                    Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";

                    Strtable += " <td align='left' valign='top' style='font-weight: bold' RowSpan='2' >PREMISES </td>";
                    if (Key_Number == "")
                        Strtable += " <td align='left' valign='top' style='font-weight: bold'  RowSpan='2'  >Key Number </td>";

                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Po_no</td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >GRN/Challan No. </td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >GRN/Challan Dt.</td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Name Of Party </td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Width </td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Receipt  </td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Issue  </td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Invoice No</td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Invoice Date</td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;text-align:right;' RowSpan='2' >Rate</td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >TotalAmount</td>";

                    Strtable += " <td align='left' valign='top' style='font-weight: bold;text-align:center;' colspan='2'>GST</td>";

                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Bill Amount</td>";

                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >TC</td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Voucher No</td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Remarks</td>";
                    if (HPermission.Value == "true")
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;' RowSpan='2' >Upload</td>";
                    Strtable += " </tr>";

                    Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000' >";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;' >%</td>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;text-align:right;' >Amt</td>";
                    Strtable += " </tr>";

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (checkStatus != ds.Tables[0].Rows[i]["HeadType"].ToString())
                            {
                                if (i != 0)
                                {
                                    Strtable += SetTotal(" HeadType = '" + checkStatus + "'", Key_Number);
                                }

                                Strtable += "<tr>";
                                Strtable += "<td align='left' valign='top' colspan='13' style='font-weight: bold;'> " + ds.Tables[0].Rows[i]["HeadType"].ToString() + " </td>";
                                Strtable += " </tr>";
                            }

                            Strtable += "<tr>";
                            Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["PREMISES"].ToString() + " </td>";
                            if (Key_Number == "")
                                Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["Key_Number"].ToString() + " </td>";
                            Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["Po_no"].ToString() + (ds.Tables[0].Rows[i]["ReOrderStatus"].ToString() == "ReOrder" ? " Re-Order" : "") + " </td>";
                            string WithFab = "";
                            try
                            {
                                if (ds.Tables[0].Rows[i]["ProcessWf"].ToString() != "")
                                    WithFab = "(<i>" + ds.Tables[0].Rows[i]["ProcessWf"].ToString() + "</i>)";
                            }
                            catch { }

                            Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["grn_no"].ToString() + " <b>" + WithFab + "</b> </td>";
                            Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["grn_dt"].ToString() + " </td>";
                            Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["pname"].ToString() + " </td>";
                            Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["Width"].ToString() + " </td>";
                            Strtable += "<td align='right' valign='top'>" + ds.Tables[0].Rows[i]["recvd_qty"].ToString() + "<br/>" + (ds.Tables[0].Rows[i]["recvd_qty"].ToString() != "" ? ds.Tables[0].Rows[i]["GRN_Status"].ToString() : "") + " </td>";
                            Strtable += "<td align='right' valign='top'>" + ds.Tables[0].Rows[i]["Issue"].ToString() + "<br/>" + (ds.Tables[0].Rows[i]["Issue"].ToString() != "" ? ds.Tables[0].Rows[i]["GRN_Status"].ToString() : "") + " </td>";
                            Strtable += "<td align='left' valign='top'>" + (ds.Tables[0].Rows[i]["Invoice_no"].ToString().Trim().ToUpper() == "INVOICE_NO" ? "" : ds.Tables[0].Rows[i]["Invoice_no"].ToString()) + " </td>";
                            Strtable += "<td align='left' valign='top'>" + (ds.Tables[0].Rows[i]["Invoice_no"].ToString().Trim().ToUpper() == "INVOICE_NO" ? "" : ds.Tables[0].Rows[i]["invoice_dt"].ToString()) + " </td>";
                            Strtable += "<td align='right' valign='top'>" + ds.Tables[0].Rows[i]["GRnRate"].ToString() + " </td>";



                            string PageCondition = "grn_no=@" + ds.Tables[0].Rows[i]["grn_no"].ToString() + "@";
                            string UploadURL = "javascript:window.open('../UploadDocument/Default.aspx?KeyNumber=" + ds.Tables[0].Rows[i]["Key_Number"].ToString() + "&Type=F&PageCondition=" + PageCondition + "&TableName=GRN_Fab&Show=" + ds.Tables[0].Rows[i]["DOCRefID"].ToString() + "";

                            decimal BillAmount = Convert.ToDecimal(ds.Tables[0].Rows[i]["BillAmount"].ToString() == "" ? "0" : ds.Tables[0].Rows[i]["BillAmount"].ToString());
                            Strtable += "<td align='right' valign='top'>" + BillAmount.ToString("#####") + " </td>";

                            decimal GST_Per = Convert.ToDecimal(ds.Tables[0].Rows[i]["GST_Per"].ToString() == "" ? "0" : ds.Tables[0].Rows[i]["GST_Per"].ToString());
                            Strtable += "<td align='right' valign='top'>" + GST_Per.ToString("#####") + " </td>";
                            decimal GSTAmt = Convert.ToDecimal(ds.Tables[0].Rows[i]["GSTAmt"].ToString() == "" ? "0" : ds.Tables[0].Rows[i]["GSTAmt"].ToString());
                            Strtable += "<td align='right' valign='top'>" + GSTAmt.ToString("#####") + " </td>";
                            decimal AmtWithTax = Convert.ToDecimal(ds.Tables[0].Rows[i]["AmtWithTax"].ToString() == "" ? "0" : ds.Tables[0].Rows[i]["AmtWithTax"].ToString());
                            Strtable += "<td align='right' valign='top'>" + AmtWithTax.ToString("#####") + " </td>";

                            Strtable += "<td align='right' valign='top'>" + ds.Tables[0].Rows[i]["TC"].ToString() + " </td>";
                            Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["Voucher_no"].ToString() + " </td>";
                            Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["ExtraQtyRemarks"].ToString() + " </td>";
                            if (HPermission.Value == "true")
                                Strtable += " <td align='left' valign='top'><u><a  herf=\"#\"    onClick=\"" + UploadURL + "','MyUploadDoc +" + i + "','width=430,height=200,Left=500 ,Top=200, scrollbars=yes,resizable=yes')\">Upload </a></u> </td> ";


                            Strtable += " </tr>";
                            checkStatus = ds.Tables[0].Rows[i]["HeadType"].ToString();
                        }

                    }
                    else
                    {
                        Strtable += "<tr>";
                        Strtable += "<td align='left' valign='top' colspan='12'> No Records Found.</td>";
                        Strtable += " </tr>";
                    }



                    Strtable += SetTotal(" HeadType = '" + checkStatus + "'", Key_Number);
                    Strtable += SetTotal(" ", Key_Number);

                    Strtable += " </table>";
                    Literal1.Text = Strtable;

                }
            }





            if ((ds.Tables.Count == 3 && MType == "A") || (ds.Tables.Count == 5 && MType == "F"))
            {
                DataTable dtM = new DataTable();
                if (MType == "A")
                    dtM = ds.Tables[2];
                else
                    dtM = ds.Tables[4];

                Strtable = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 400px; '> ";
                Strtable += "<tr> ";
                Strtable += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Item </td> ";
                Strtable += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Units </td> ";
                Strtable += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 80px;' > Qty </td> ";
                Strtable += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Value </td> ";
                Strtable += "</tr> ";
                decimal Amount = 0, Avg = 0, Qty = 0;
                foreach (DataRow row in dtM.Rows)
                {
                    Strtable += "<tr> ";
                    Strtable += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  " + row["Accessory"].ToString() + "  </td>";
                    Strtable += " <td  style='border:1px solid black;  padding-right: 5px' align='left'> " + row["UNITS"].ToString() + "  </td>";
                    Strtable += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Convert.ToDecimal(row["Grn_Fresh_Qty"].ToString() == "" ? "0" : row["Grn_Fresh_Qty"].ToString()).ToString("#####") + " </td>";
                    Amount += Convert.ToDecimal(row["ActualValue"].ToString() == "" ? "0" : row["ActualValue"].ToString());
                    Strtable += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Convert.ToDecimal(row["ActualValue"].ToString() == "" ? "0" : row["ActualValue"].ToString()).ToString("#####") + " </td>";
                    Qty = Convert.ToDecimal(row["OrderQty"].ToString() == "" ? "0" : row["OrderQty"].ToString());
                            
                    Strtable += "</tr> ";
                }

                Strtable += "<tr> ";
                Strtable += " <td  style='border:1px solid black;  padding-Left: 5px' align='right' colspan=3> Bo Qty : " + Qty + "  </td>";
                Strtable += " <td  style='border:1px solid black;  padding-right: 5px' align='right'  >  " + Amount.ToString("####") + "  </td>";
                Strtable += "</tr> ";

                Strtable += "<tr> ";
                Strtable += " <td  style='border:1px solid black;  padding-Left: 5px' align='right' colspan=3> Avg   </td>";
                Avg = Amount / Qty;
                Strtable += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Avg.ToString("####.00") + " </td>";
                Strtable += "</tr> ";

                Strtable += "</table>";

                ltrAccessorySummary.Text = Strtable;
            }

        }
        catch { }
    }

    string SetTotal(string Headvalue, string Key_Number)
    {
        string backColor = string.Empty;
        string HeadName = string.Empty;
        if (Headvalue == " ")
        {
            backColor = " background-color: #c0c0c0; ";
            HeadName = "Grand Total";
        }
        else
            HeadName = " Total";

        string str = "<tr style=' " + backColor + " border-bottom: solid 2px #000001'>";

        if (Key_Number == "")
            str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='6'> " + HeadName + "</td>";
        else
        {
            if (HPermission.Value == "true")
                str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='6'> " + HeadName + "</td>";
            else
                str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='6'> " + HeadName + "</td>";
        }

        str += "<td align='right' valign='top' style='font-weight: bold;'>" + ds.Tables[0].Compute("Sum(recvd_qty)", Headvalue) + " </td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + ds.Tables[0].Compute("Sum(Issue)", Headvalue) + " </td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'  >" + HeadName + "</td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + float.Parse(ds.Tables[0].Compute("Sum(BillAmount)", Headvalue).ToString()).ToString("#####") + "</td>";
        str += "<td align='left'  valign='top' ></td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + float.Parse(ds.Tables[0].Compute("Sum(GSTAmt)", Headvalue).ToString()).ToString("#####") + " </td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + float.Parse(ds.Tables[0].Compute("Sum(AmtWithTax)", Headvalue).ToString()).ToString("#####") + " </td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'  colspan='3'></td>";
        str += " </tr>";
        return str;
    }
}




