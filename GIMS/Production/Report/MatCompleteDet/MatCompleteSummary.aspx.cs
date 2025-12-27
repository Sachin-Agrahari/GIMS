using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_MatCompleteDet_MatCompleteSummary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Fab_ID = "", PrintID = "", ColorID = "", QualityID = "", Import = "";
        string style = Request.QueryString["Style"].ToString();
        string Key_Number = Request.QueryString["Key_Number"].ToString();
        if (Request.QueryString["Fab_ID"] != null)
            Fab_ID = Request.QueryString["Fab_ID"].ToString();
        if (Request.QueryString["PrintID"] != null)
            PrintID = Request.QueryString["PrintID"].ToString();
        if (Request.QueryString["ColorID"] != null)
            ColorID = Request.QueryString["ColorID"].ToString();
        if (Request.QueryString["QualityID"] != null)
            QualityID = Request.QueryString["QualityID"].ToString();

        string MType = Request.QueryString["MType"].ToString();
        if (Request.QueryString["Import"] != null)
            Import = Request.QueryString["Import"].ToString();
        string Size = "0";
        if (Request.QueryString["Size"] != null)
            Size = Request.QueryString["Size"].ToString();
        string Process = "";
        if (Request.QueryString["Process"] != null)
            Process = Request.QueryString["Process"].ToString();
        string AccType = "";
        if (Request.QueryString["AccType"] != null)
            AccType = Request.QueryString["AccType"].ToString();
        string Filter = Request.QueryString["Filter"].ToString();
        string Units = Request.QueryString["Units"].ToString();

        BindGrid(style, Key_Number, Fab_ID, PrintID, ColorID, QualityID, MType, Size, AccType, Filter, Process, Import, Units);
    }
    DataSet ds = new DataSet();
    GGWebService WService = new GGWebService();
    Globle gb = new Globle();
    protected static string LoginName = "";

    public void BindGrid(string style, string Key_Number, string Fab_ID, string PrintID, string ColorID, string QualityID, string MType, string Size, string AccType, string Filter, string Process, string Import, string Unit)
    {


        string Opbal = string.Empty;
        float BalRunn = 0;
        string Strtablehead = string.Empty;
        string StrtableStyleWise = string.Empty;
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





        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlCommand cmd;

        cmd = new SqlCommand("SP_MatCompleteDet", con);
       
        if (MType == "F")
        {
            cmd = new SqlCommand("SP_MatCompleteDet", con);
            cmd.Parameters.AddWithValue("@PrintID", PrintID);
            cmd.Parameters.AddWithValue("@QualityID", QualityID);
        }
        else
        {
            cmd = new SqlCommand("SP_MatComplete_AccDet", con);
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
        //cmd.Parameters.AddWithValue("@FDate", txtFDate.Text);
        //cmd.Parameters.AddWithValue("@TDate", TxtToDate.Text);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(ds);
        string Strtable = string.Empty;
        string Strtabletop = "<table border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
        Strtabletop += " <tr  style='border-bottom: solid 1px #000000;'>";
        Strtabletop += " <td align='left' valign='top' style='font-weight: bold;width:100px;font-size:16px'> <b>Summary</b> </td>";


        Strtabletop += " <td align='right' valign='top' style='font-weight: bold;width:400px;font-size:16px'> </td>";

        Strtabletop += " </tr>";
        Strtabletop += " </table><br/>";

        if (ds.Tables[1].Rows.Count > 0)
        {
            Strtabletop += "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            Strtabletop += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
            Strtabletop += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>  </td>";
            foreach (DataRow row in ds.Tables[1].Rows)
            {
                Strtabletop += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>" + row[0] + " </td>";
            }
            Strtabletop += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>  Total </td>";
            Strtabletop += " </tr>";

            Strtabletop += " <tr  style=' border-bottom: solid 2px #000000'>";
            Strtabletop += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Receive </td>";
            foreach (DataRow row in ds.Tables[1].Rows)
            {
                Strtabletop += " <td align='Right' valign='top' style='font-weight: bold'>" + row[1] + " </td>";
            }

            object TotRec;

            TotRec = (object)ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString();

            if (TotRec.ToString() == "")
            {
                Strtabletop += " <td align='Right' valign='top' style='font-weight: bold'></td>";
            }
            else
            {
                Strtabletop += " <td align='Right' valign='top' style='font-weight: bold'>" + TotRec + " </td>";
            }


            //Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + ds.Tables[1].Compute("Sum(recvd_qty)", "") + " </td>";
            Strtabletop += " </tr>";

            Strtabletop += " <tr  style='border-bottom: solid 2px #000000'>";
            Strtabletop += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Issue </td>";
            foreach (DataRow row in ds.Tables[1].Rows)
            {
                Strtabletop += " <td align='Right' valign='top' style='font-weight: bold'>" + row[2] + " </td>";
            }
            object TotIssue;

            TotIssue = (object)ds.Tables[1].Compute("Sum(Issue)", "").ToString();
            if (TotIssue.ToString() == "")
            {
                Strtabletop += " <td align='Right' valign='top' style='font-weight: bold'> </td>";
            }
            else
            {
                Decimal Tot1 = Convert.ToDecimal(ds.Tables[1].Compute("Sum(Issue)", "").ToString());

                Strtabletop += " <td align='Right' valign='top' style='font-weight: bold'>" + Tot1.ToString("#0.00") + " </td>";
            }
            Strtabletop += " </tr>";

            Strtabletop += " <tr  style='border-bottom: solid 2px #000000'>";
            Strtabletop += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Balance  </td>";
            foreach (DataRow row in ds.Tables[1].Rows)
            {
                decimal Bal = Convert.ToDecimal(row[1].ToString() == "" ? "0" : row[1].ToString()) - Convert.ToDecimal(row[2].ToString() == "" ? "0" : row[2].ToString());

                string round2 = Bal.ToString("#0.00");

                Strtabletop += " <td align='Right' valign='top' style='font-weight: bold'>" + round2 + " </td>";
            }

            decimal tot = Convert.ToDecimal(ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString() == "" ? "0" : ds.Tables[1].Compute("Sum(recvd_qty)", "").ToString()) - Convert.ToDecimal(ds.Tables[1].Compute("Sum(Issue)", "").ToString() == "" ? "0" : ds.Tables[1].Compute("Sum(Issue)", "").ToString());

            string round = tot.ToString("#0.00");

            Strtabletop += " <td align='Right' valign='top' style='font-weight: bold'>" + round + " </td>";
            Strtabletop += " </tr>";

            Strtabletop += " </table><br/>";
        }
        else
        {

            Strtabletop += "<tr>";
            Strtabletop += "<td align='left' valign='top' colspan='4'> No Records Found.</td>";
            Strtabletop += " </tr>";
        }
        //*********************************************************************
        DataView dv = new DataView();
        dv = ds.Tables[2].DefaultView;

        DataTable dtStylewise = dv.ToTable(true, "StyleNo");

        string Strtable1 = string.Empty;
        if (dtStylewise.Rows.Count > 0)
        {
            for (int j = 0; j < dtStylewise.Rows.Count; j++)
            {

                DataTable dtstyleGroup = new DataTable();


                DataView DtV = ((DataTable)ds.Tables[2]).DefaultView;
                DtV.RowFilter = "StyleNo = '" + dtStylewise.Rows[j]["StyleNo"] + "' ";
                dtstyleGroup = DtV.ToTable();




                Strtable1 += "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

                Strtable1 += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                Strtable1 += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>Style No  </td>";
                Strtable1 += " <td align='center' valign='top' style='font-weight: bold;width:100px;' colspan=" + DtV.ToTable().Columns.Count + " -1> " + dtStylewise.Rows[j]["StyleNo"] + " </td>";
                Strtable1 += " </tr>";

                Strtable1 += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                Strtable1 += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>  </td>";


                foreach (DataRow row in dtstyleGroup.Rows)
                {
                    Strtable1 += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>" + row[1] + " </td>";
                }
                Strtable1 += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>  Total </td>";
                Strtable1 += " </tr>";

                Strtable1 += " <tr  style=' border-bottom: solid 2px #000000'>";
                Strtable1 += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Receive </td>";



                foreach (DataRow row in dtstyleGroup.Rows)
                {
                    Strtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + row[2] + " </td>";
                }
                object TotRec1;

                TotRec1 = (object)dtstyleGroup.Compute("Sum(recvd_qty)", "").ToString();
                if (TotRec1.ToString() == "")
                {
                    Strtable1 += " <td align='Right' valign='top' style='font-weight: bold'></td>";
                }
                else
                {
                    Strtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + TotRec1 + " </td>";
                }


                //Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + ds.Tables[1].Compute("Sum(recvd_qty)", "") + " </td>";
                Strtable1 += " </tr>";

                Strtable1 += " <tr  style='border-bottom: solid 2px #000000'>";
                Strtable1 += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Issue </td>";


                foreach (DataRow row in dtstyleGroup.Rows)
                {
                    Strtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + row[3] + " </td>";
                }
                object TotIssue1;

                TotIssue1 = (object)dtstyleGroup.Compute("Sum(Issue)", "").ToString();
                if (TotIssue1.ToString() == "")
                {
                    Strtable1 += " <td align='Right' valign='top' style='font-weight: bold'> </td>";
                }
                else
                {
                    Decimal Tot1 = Convert.ToDecimal(dtstyleGroup.Compute("Sum(Issue)", "").ToString());

                    Strtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + Tot1.ToString("#0.00") + " </td>";
                }
                Strtable1 += " </tr>";

                Strtable1 += " <tr  style='border-bottom: solid 2px #000000'>";

                Strtable1 += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Balance  </td>";

                foreach (DataRow row in dtstyleGroup.Rows)
                {
                    decimal Bal = Convert.ToDecimal(row[2].ToString() == "" ? "0" : row[2].ToString()) - Convert.ToDecimal(row[3].ToString() == "" ? "0" : row[3].ToString());

                    string round2 = Bal.ToString("#0.00");

                    Strtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + round2 + " </td>";
                }

                decimal tot1 = Convert.ToDecimal(dtstyleGroup.Compute("Sum(recvd_qty)", "").ToString() == "" ? "0" : dtstyleGroup.Compute("Sum(recvd_qty)", "").ToString()) - Convert.ToDecimal(dtstyleGroup.Compute("Sum(Issue)", "").ToString() == "" ? "0" : dtstyleGroup.Compute("Sum(Issue)", "").ToString());

                string round1 = tot1.ToString("#0.00");

                Strtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + round1 + " </td>";
                Strtable1 += " </tr>";

                Strtable1 += " </table><br/>";
                //  Strtable = Strtable + Strtable1;
            }

            // string Fab_ID, string PrintID, string ColorID, string QualityID
            //Process, string Import, string Unit
            DataTable dtt = new DataTable();
            dtt = ds.Tables[3];

            DataTable dtUniqRecords = new DataTable();
            dtUniqRecords = dtt.DefaultView.ToTable(true, "Key_Number");




            //  string URLShippedorder = "javascript:window.open('../../../ShippedOrders/Report/Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Style=" + ds.Tables[0].Rows[0]["styleno"].ToString() + "&Key_Number=" + HKey_number.Value + "&Fab_ID=" + Fab_ID + "&PrintID=" + PrintID + "&ColorID=" + ColorID + "&QualityID=" + QualityID + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Unit + "";

            Strtablehead = "<table border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            Strtablehead += " <tr  style='border-bottom: solid 1px #000000;'>";
            Strtablehead += " <td align='left' valign='top' style='font-weight: bold;width:200px;font-size:16px'> <b>StyleWise Summary</b> </td>";
            // Strtablehead += "<td align='right' style='font-weight: bold;width:200px;font-size:16px'> <u> <a herf=\"#\" onClick=\"" + URLShippedorder + "','mywi2endow','width=1250,height=600,Left=100 ,Top=20, scrollbars=yes,resizable=yes')\"> Fabric Report </a></u> </td>";
            Strtablehead += " </tr>";
            Strtablehead += " </table><br/>";
        }
        else
        {
            Strtable1 += "<tr>";
            Strtable1 += "<td align='left' valign='top' colspan='4'> No Records Found.</td>";
            Strtable1 += " </tr>";
            Strtablehead += "<tr>";
            Strtablehead += "<td align='left' valign='top' colspan='4'> No Records Found.</td>";
            Strtablehead += " </tr>";
        }







        //*********************************************************


        Literal2.Text = Strtablehead + Strtable1;


    }
}