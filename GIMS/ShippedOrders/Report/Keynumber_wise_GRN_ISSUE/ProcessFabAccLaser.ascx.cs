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

public partial class TandAapproval_Controls_ProcessFabricLaser_new : System.Web.UI.UserControl
{
    object sumObject;
    decimal SumReceipt = 0;
    decimal SumIssue = 0;
    decimal SumRunningBal = 0;
    DataSet ds = new DataSet();
    GGWebService WService = new GGWebService();
    string checkStatus = string.Empty;
    protected static string LoginName = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        //string KeyNumber = "14-8465";
        //string MatType = "A";
        //string Type = "GRN";


        //string KeyNumber = "14-8465";
        //string MatType = "A";
        //string Type = "";

        string KeyNumber = string.Empty;
        string MatType = string.Empty;
        string Type = string.Empty;

        if(Request.QueryString["KeyNumber"] != null)
        {
            KeyNumber = Request.QueryString["KeyNumber"] ;
            MatType =Request.QueryString["MatType"] ;
            Type = Request.QueryString["Type"] ;
        }
      

        // BindGrid("42018", KeyNumber, "631", "4832", "21616", "1750", MatType, "0", "0", Type, "");
        BindGrid("0", KeyNumber, "0", "0", "0", "0", MatType, "0", "0", Type, "");
    }

    public void BindGrid(string style, string Key_Number, string Fab_ID, string PrintID, string ColorID, string QualityID, string MType, string Size, string AccType, string Filter, string Process)
    {

        try
        {


            if (Session["LoginName"] != null)
                LoginName = Session["LoginName"].ToString();
            else
                LoginName = "ADMIN";

            DataTable dt = new DataTable();
            if (MType == "F")
            {
                dt = WService.GetPermissions("PROCESS FABRIC LASER", LoginName);
            }
            else
            {
                dt = WService.GetPermissions("PROCESS ACCESSORY LASER", LoginName);
            }

            ViewState["dt_Permission"] = dt;
            ViewState["MType"] = MType;
            ViewState["Filter"] = Filter;


            try
            {
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                SqlCommand cmd;
                if (MType == "F")
                {
                    cmd = new SqlCommand("sp_Key_Numberwise_Grn_issue", con);
                    cmd.Parameters.AddWithValue("@PrintID", PrintID);
                    cmd.Parameters.AddWithValue("@QualityID", QualityID);
                }
                else
                {
                    cmd = new SqlCommand("sp_Key_Numberwise_Acc_Grn_issue", con);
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
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);

               

                string Strtable = "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;width:300px;'>  </td>";

                DataView view = new DataView(ds.Tables[1]);
                DataTable distinctValues = view.ToTable(true, "Seq1");

                foreach (DataRow row in distinctValues.Rows)
                {
                    if (Filter == "GRN" || Filter == "")
                    Strtable += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>" + row[0] + " Rec </td>";
                    if (Filter == "ISSUE" || Filter == "")
                    Strtable += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>" + row[0] + " Issue </td>";
                }
                Strtable += " </tr>";

                string matrialname = string.Empty;

                DataTable distinctMaterial = view.ToTable(true, "Materialname");
                foreach (DataRow row in distinctMaterial.Rows)
                {
                    matrialname = row[0].ToString();
                    Strtable += " <tr  style=' border-bottom: solid 2px #000000'>";
                    Strtable += " <td align='left' valign='top'> " + matrialname + " </td>";
                   // view.RowFilter = "Materialname = '" + matrialname + "'";

                    foreach (DataRow rowHead in distinctValues.Rows)
                    {
                        int cnt = 0;                        
                        foreach (DataRow row1 in ds.Tables[1].Rows)
                        {
                            if (row1[0].ToString() == matrialname && row1[1].ToString() == rowHead[0].ToString())
                            {
                                if (Filter == "GRN" || Filter == "")
                                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + row1[2] + " </td>";
                                if (Filter == "ISSUE" || Filter == "")
                                    Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + row1[3] + " </td>";
                                cnt++;
                            }
                        }

                        if(cnt == 0)
                        {
                            if (Filter == "GRN" || Filter == "")
                                Strtable += " <td align='Right' valign='top' style='font-weight: bold'>  </td>";
                            if (Filter == "ISSUE" || Filter == "")
                                Strtable += " <td align='Right' valign='top' style='font-weight: bold'>  </td>";
                        }
                    }


                    
                    Strtable += " </tr>";

                }

                Strtable += " </table><br/>";


                DataTable dtt = new DataTable();

                dtt = ds.Tables[0];
                Strtable += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold'>Premises </td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Po no</td>";
                if (MType == "F")
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Fabric</td>";
                else
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Accessory</td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>GRN/Challan No. </td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>GRN/Challan Dt.</td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Name Of Party </td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'> Receipt  </td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'> Issue  </td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Invoice No</td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Invoice Date</td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Bill Amount</td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>TC</td>";
                Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Voucher No</td>";
                Strtable += " </tr>";
                if (dtt.Rows.Count > 0)
                {
                    ((Label)this.Parent.FindControl("lblStyle")).Text = ds.Tables[0].Rows[0]["styleno"].ToString();
                    ((Label)this.Parent.FindControl("lbl_KeyNumber")).Text = Key_Number;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        if (checkStatus != ds.Tables[0].Rows[i]["HeadType"].ToString())
                        {
                            if (i != 0)
                            {
                                Strtable += SetTotal("HeadType = '" + checkStatus + "'");
                            }

                            Strtable += "<tr>";
                            Strtable += "<td align='left' valign='top' colspan='13' style='font-weight: bold;'> " + ds.Tables[0].Rows[i]["HeadType"].ToString() + " </td>";
                            Strtable += " </tr>";
                        }

                        Strtable += "<tr>";
                        Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["PREMISES"].ToString() + " </td>";
                        Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["Po_no"].ToString() + " </td>";
                        Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["MaterialName"].ToString() + " </td>";
                        Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["grn_no"].ToString() + " </td>";
                        Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["grn_dt"].ToString() + " </td>";
                        Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["pname"].ToString() + " </td>";
                        Strtable += "<td align='right' valign='top'>" + ds.Tables[0].Rows[i]["recvd_qty"].ToString() + " </td>";
                        Strtable += "<td align='right' valign='top'>" + ds.Tables[0].Rows[i]["Issue"].ToString() + " </td>";
                        Strtable += "<td align='left' valign='top'>" + (ds.Tables[0].Rows[i]["Invoice_no"].ToString() == "Invoice_No" ? "" : ds.Tables[0].Rows[i]["Invoice_no"].ToString()) + " </td>";
                        Strtable += "<td align='left' valign='top'>" + (ds.Tables[0].Rows[i]["Invoice_no"].ToString() == "Invoice_No" ? "" : ds.Tables[0].Rows[i]["invoice_dt"].ToString()) + " </td>";
                        Strtable += "<td align='right' valign='top'>" + ds.Tables[0].Rows[i]["BillAmount"].ToString() + " </td>";
                        Strtable += "<td align='right' valign='top'>" + ds.Tables[0].Rows[i]["TC"].ToString() + " </td>";
                        Strtable += "<td align='left' valign='top'>" + ds.Tables[0].Rows[i]["Voucher_no"].ToString() + " </td>";
                        Strtable += " </tr>";
                        checkStatus = ds.Tables[0].Rows[i]["HeadType"].ToString();
                    }


                    Strtable += SetTotal(" HeadType = '" + checkStatus + "'");
                    Strtable += SetTotal(" ");
                }
                else
                {
                    Strtable += "<tr>";
                    Strtable += "<td align='left' valign='top' colspan='11'> No Records Found.</td>";
                    Strtable += " </tr>";
                }




                Strtable += " </table>";
                Literal1.Text = Strtable;

            }



            catch
            {

            }
        }
        catch { }
    }

    string SetTotal(string Headvalue)
    {
        string backColor = string.Empty;
        string HeadName = string.Empty;
        if (Headvalue.Trim() == "")
        {
            backColor = " background-color: #c0c0c0; ";
            HeadName = "Grand Total";
        }
        else
            HeadName = " Total";

        string str = "<tr style=' " + backColor + " border-bottom: solid 2px #000001'>";
        str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='6'> " + HeadName + "</td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + ds.Tables[0].Compute("Sum(recvd_qty)", Headvalue) + " </td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + ds.Tables[0].Compute("Sum(Issue)", Headvalue) + " </td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'  >" + HeadName + "</td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + ds.Tables[0].Compute("Sum(BillAmount)", Headvalue) + "</td>";
        str += "<td align='left' valign='top'  colspan='2'></td>";
        str += " </tr>";
        return str;
    }


}




