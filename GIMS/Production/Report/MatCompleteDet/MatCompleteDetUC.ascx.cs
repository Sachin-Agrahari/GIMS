using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using Telerik.Web.UI;
using DataAccess;

public partial class Production_Report_MatCompleteDet_MatCompleteDetUCA : System.Web.UI.UserControl
{
    DataSet ds = new DataSet();
    GGWebService WService = new GGWebService();
    Globle gb = new Globle();
    protected static string LoginName = "";
    public static int ExecuteCommand = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int STYLEWISESUMMARY = 0, HEADWISE = 0;

            DataTable dt = new DataTable();
            dt = WService.GetPermissions("MATCOMPLETEDET", Session["LoginName"].ToString());
            DataView Dv = dt.DefaultView;

            Dv.RowFilter = " PermissionName = 'STYLEWISESUMMARY' ";
            if (Dv.Count > 0)
            {
                STYLEWISESUMMARY = 1;
            }


            Dv.RowFilter = " PermissionName = 'HEADWISE' ";
            if (Dv.Count == 0)
            {
                HEADWISE = 1;
            }


            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + STYLEWISESUMMARY + "','" + HEADWISE + "');", true);

            ExecuteCommand = 0;
            //BindFabricDropdown(Request.QueryString["Fab_ID"].ToString());

        }
    }
    public void BindGrid(string style, string Key_Number, string Fab_ID, string PrintID, string ColorID, string QualityID, string MType, string Size
        , string AccType, string Filter, string Process, string Import, string Unit, string CompCode, string FDate, string TDate, string width, string GroupText
        , string WidthChek, string Vendor, int Buyer)
    {
        if (Session["LoginName"] == null)
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired !');", true);

        string GStatus = "", IStatus = "";

        if (CompCode != "")
        {
            // RadTabStrip1.Visible = false;
            //   RadMultiPage1.SelectedIndex = 2;
            TblCrl.Visible = false;

        }

        //SetPermisssion();

 

        if (ExecuteCommand == 0)
        {
            HMattYpe.Value = MType;
            if (MType == "F")
            {
                TrAccessory.Attributes.Add("Style", "Display:none");
                TrFabric.Attributes.Add("Style", "Display:normal");
                TrAccessoryHead.Attributes.Add("Style", "Display:none");
                TrFabricHead.Attributes.Add("Style", "Display:normal");

                BindFabricDropdown(Request.QueryString["Fab_ID"].ToString());
                try
                {
                    BindColorDropdown();
                    BindPrintDropdown();
                    BindQualityDropdown();
                    BindProcessDropdown();

                    DDLPrint.SelectedValue = PrintID;
                    DDLColor.SelectedValue = ColorID;
                    DDLQuality.SelectedValue = QualityID;
                    DDLProcess.SelectedValue = Process;
                }
                catch
                {

                }
                txtFDate.Text = FDate.ToString();
                TxtToDate.Text = TDate.ToString();

            }
            else
            {
                TrAccessory.Attributes.Add("Style", "Display:normal");
                TrFabric.Attributes.Add("Style", "Display:none");
                TrAccessoryHead.Attributes.Add("Style", "Display:normal");
                TrFabricHead.Attributes.Add("Style", "Display:none");


                BindAccessoryDropdown(Fab_ID, AccType, ColorID, Size);
                try
                {
                    BindTypeDropdown(PrintID, QualityID, ColorID);
                    BindAccColor(ColorID);
                    BindSize(QualityID, ColorID);

                    DDLType.SelectedValue = AccType;
                    DDLSize.SelectedValue = Size;
                    DDLAccColour.SelectedValue = ColorID;
                }
                catch
                {

                }

                //txtFDate.Text = "01-Apr-2015";

                txtFDate.Text = FDate;
                TxtFdateAccessory.Text = txtFDate.Text;
                TxtToDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                TxtTdateAccessory.Text = TxtToDate.Text;
            }
        }
        try
        {
            if (MType != "F")
            {
                TxtToDate.Text = TxtTdateAccessory.Text;
                txtFDate.Text = TxtFdateAccessory.Text;
            }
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

            ViewState["dt_Permission"] = dt;
            ViewState["MType"] = MType;
            ViewState["Filter"] = Filter;


            try
            {
                //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                //  SqlCommand cmd;                 
                SqlParameter[] objPara = new SqlParameter[17];
                // SqlParameter para = new SqlParameter();
                string qry = "";
                if (MType == "F")
                {
                    qry = "SP_MatCompleteDet";
                    //cmd = new SqlCommand("SP_MatCompleteDet", con);
                    objPara[0] = new SqlParameter();
                    objPara[0].ParameterName = "@PrintID";
                    objPara[0].Value = PrintID;

                    objPara[1] = new SqlParameter();
                    objPara[1].ParameterName = "@QualityID";
                    objPara[1].Value = QualityID;

                    objPara[2] = new SqlParameter();
                    objPara[2].ParameterName = "@width";
                    objPara[2].Value = width;

                    //cmd.Parameters.AddWithValue("@PrintID", PrintID);
                    //cmd.Parameters.AddWithValue("@QualityID", QualityID);
                    //cmd.Parameters.AddWithValue("@width", width);
                }
                else
                {
                    objPara = new SqlParameter[18];

                    qry = "SP_MatComplete_AccDet";
                    // cmd = new SqlCommand("SP_MatComplete_AccDet", con);
                    objPara[0] = new SqlParameter();
                    objPara[0].ParameterName = "@Size";
                    objPara[0].Value = Size;

                    objPara[1] = new SqlParameter();
                    objPara[1].ParameterName = "@AccType";
                    objPara[1].Value = AccType;

                    objPara[2] = new SqlParameter();
                    objPara[2].ParameterName = "@Vendor";
                    objPara[2].Value = Vendor;

                    objPara[17] = new SqlParameter();
                    objPara[17].ParameterName = "@BuyerID";
                    objPara[17].Value = Buyer;
                    //cmd.Parameters.AddWithValue("@Size", Size);
                    //cmd.Parameters.AddWithValue("@AccType", AccType);
                    //cmd.Parameters.AddWithValue("@Vendor", Vendor);
                }
                //  cmd.CommandType = CommandType.StoredProcedure;
                // con.Open();
                objPara[3] = new SqlParameter();
                objPara[3].ParameterName = "@Style";
                objPara[3].Value = ( rdReportTypeStyle.Checked || rdReportTypeAccStyle.Checked)  ? style : "0";

                objPara[4] = new SqlParameter();
                objPara[4].ParameterName = "@Key_Number";
                objPara[4].Value = (rdReportTypeStyle.Checked || rdReportTypeAccStyle.Checked) ? Key_Number : "";

                objPara[5] = new SqlParameter();
                objPara[5].ParameterName = "@Fab_ID";
                objPara[5].Value = Fab_ID;

                objPara[6] = new SqlParameter();
                objPara[6].ParameterName = "@Compcode";
                objPara[6].Value = CompCode;

                objPara[7] = new SqlParameter();
                objPara[7].ParameterName = "@ColorID";
                objPara[7].Value = ColorID;

                objPara[8] = new SqlParameter();
                objPara[8].ParameterName = "@Filter";
                objPara[8].Value = Filter;

                objPara[9] = new SqlParameter();
                objPara[9].ParameterName = "@Process";
                objPara[9].Value = DDLProcess.SelectedValue ; //Process;

                objPara[10] = new SqlParameter();
                objPara[10].ParameterName = "@Import";
                objPara[10].Value = Import;

                objPara[11] = new SqlParameter();
                objPara[11].ParameterName = "@Unit";
                objPara[11].Value = Unit;

                objPara[12] = new SqlParameter();
                objPara[12].ParameterName = "@FDate";
                objPara[12].Value = txtFDate.Text;

                objPara[13] = new SqlParameter();
                objPara[13].ParameterName = "@TDate";
                objPara[13].Value = TxtToDate.Text;

                objPara[14] = new SqlParameter();
                objPara[14].ParameterName = "@Group";
                objPara[14].Value = GroupText;

                objPara[15] = new SqlParameter();
                objPara[15].ParameterName = "@WidthChek";
                objPara[15].Value = WidthChek;

                objPara[16] = new SqlParameter();
                objPara[16].ParameterName = "@LoginName";
                objPara[16].Value = LoginName;

                //cmd.Parameters.AddWithValue("@Style", style);
                //cmd.Parameters.AddWithValue("@Key_Number", Key_Number);
                //cmd.Parameters.AddWithValue("@Fab_ID", Fab_ID);
                //cmd.Parameters.AddWithValue("@Compcode", CompCode);
                //cmd.Parameters.AddWithValue("@ColorID", ColorID);
                //cmd.Parameters.AddWithValue("@Filter", Filter);
                //cmd.Parameters.AddWithValue("@Process", Process);
                //cmd.Parameters.AddWithValue("@Import", Import);
                //cmd.Parameters.AddWithValue("@Unit", Unit);
                //cmd.Parameters.AddWithValue("@FDate", txtFDate.Text);
                //cmd.Parameters.AddWithValue("@TDate", TxtToDate.Text);
                //cmd.Parameters.AddWithValue("@Group", GroupText);
                //cmd.Parameters.AddWithValue("@WidthChek", WidthChek);
                //cmd.Parameters.AddWithValue("@LoginName", LoginName);

                string StrArr = "";
                for (int i = 0; i < objPara.Length; i++)
                {
                    if (objPara[i].SqlDbType == SqlDbType.Float || objPara[i].SqlDbType == SqlDbType.Int)
                        StrArr += objPara[i].SqlValue + ",";
                    else
                        StrArr += "'" + objPara[i].SqlValue + "',";
                }
                StrArr = "SP_MatCompleteDet " + StrArr;

                ds = SqlConnect.ExecuteDataPara(qry, objPara);

                //  SqlDataAdapter da = new SqlDataAdapter(cmd);
                // da.Fill(ds);
                string Strtable = string.Empty;
                string Strtabletop = "<table border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                Strtabletop += " <tr  style='border-bottom: solid 1px #000000;'>";
                Strtabletop += " <td align='left' valign='top' style='font-weight: bold;width:100px;font-size:16px'> <b>Summary</b> </td>";
                // Opbal = GetOpeningBal();
                //Strtabletop += " <td align='right' valign='top' style='font-weight: bold;width:400px;font-size:16px'> <b>Openning Balance :</b> " + Opbal + " </td>";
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

                DataTable dtStylewise = dv.ToTable(true, "StyleColorGroup", "styleno", "ColourGroup");

                string Strtable1 = string.Empty;
                if (dtStylewise.Rows.Count > 0)
                {
                    for (int j = 0; j < dtStylewise.Rows.Count; j++)
                    {

                        DataTable dtstyleGroup = new DataTable();


                        DataView DtV = ((DataTable)ds.Tables[2]).DefaultView;
                        DtV.RowFilter = "StyleColorGroup = '" + dtStylewise.Rows[j]["StyleColorGroup"] + "' ";
                        dtstyleGroup = DtV.ToTable();




                        Strtable1 += "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

                        Strtable1 += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                        Strtable1 += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>Style No  </td>";
                        Strtable1 += " <td align='center' valign='top' style='font-weight: bold;width:100px;' colspan=" + DtV.ToTable().Columns.Count + " -1> " + dtStylewise.Rows[j]["StyleNo"] + " </td>";
                        Strtable1 += " </tr>";

                        Strtable1 += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                        Strtable1 += " <td align='left' valign='top' style='font-weight: bold;width:100px;'> " + dtStylewise.Rows[j]["ColourGroup"] + " </td>";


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
                            decimal Bal =   Convert.ToDecimal(row[2].ToString() == "" ? "0" : row[2].ToString()) - Convert.ToDecimal(row[3].ToString() == "" ? "0" : row[3].ToString());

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


                    for (int i = 0; i < dtUniqRecords.Rows.Count; i++)
                    {
                        HKey_number.Value += "," + dtUniqRecords.Rows[i]["Key_Number"].ToString();
                    }


                    HFabric.Value = Fab_ID;
                    HPrint.Value = PrintID;
                    Hcolor.Value = ColorID;
                    HQuality.Value = QualityID;
                    HProcess.Value = Process;
                    Himport.Value = Import;
                    HUnit.Value = Unit;
                    HStyleID.Value = ds.Tables[0].Rows[0]["styleno"].ToString();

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
                //*****************************************************************
                //**********************************************************************
                dv = ds.Tables[5].DefaultView;
                DataTable dtColourwise = dv.ToTable(true, "ColourGroup");
                string StrColourtable1 = string.Empty;
                if (dtColourwise.Rows.Count > 0)
                {
                    StrColourtable1 = "<table border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                    StrColourtable1 += " <tr  style='border-bottom: solid 1px #000000;'>";
                    StrColourtable1 += " <td align='left' valign='top' style='font-weight: bold;width:200px;font-size:16px'> <b>ColourWise Summary</b> </td>";
                    // Strtablehead += "<td align='right' style='font-weight: bold;width:200px;font-size:16px'> <u> <a herf=\"#\" onClick=\"" + URLShippedorder + "','mywi2endow','width=1250,height=600,Left=100 ,Top=20, scrollbars=yes,resizable=yes')\"> Fabric Report </a></u> </td>";
                    StrColourtable1 += " </tr>";
                    StrColourtable1 += " </table><br/>";

                    for (int j = 0; j < dtColourwise.Rows.Count; j++)
                    {

                        DataTable dtstyleGroup = new DataTable();
                        DataView DtV = ((DataTable)ds.Tables[5]).DefaultView;
                        DtV.RowFilter = "ColourGroup = '" + dtColourwise.Rows[j]["ColourGroup"] + "' ";
                        dtstyleGroup = DtV.ToTable();

                        StrColourtable1 += "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        StrColourtable1 += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                        StrColourtable1 += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>Colour  </td>";
                        StrColourtable1 += " <td align='center' valign='top' style='font-weight: bold;width:100px;' colspan=" + DtV.ToTable().Columns.Count + " -1> " + dtColourwise.Rows[j]["ColourGroup"] + " </td>";
                        StrColourtable1 += " </tr>";

                        StrColourtable1 += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                        StrColourtable1 += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>  </td>";


                        foreach (DataRow row in dtstyleGroup.Rows)
                        {
                            StrColourtable1 += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>" + row[1] + " </td>";
                        }
                        StrColourtable1 += " <td align='Center' valign='top' style='font-weight: bold;width:100px;'>  Total </td>";
                        StrColourtable1 += " </tr>";

                        StrColourtable1 += " <tr  style=' border-bottom: solid 2px #000000'>";
                        StrColourtable1 += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Receive </td>";



                        foreach (DataRow row in dtstyleGroup.Rows)
                        {
                            StrColourtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + row[2] + " </td>";
                        }
                        object TotRec1;

                        TotRec1 = (object)dtstyleGroup.Compute("Sum(recvd_qty)", "").ToString();
                        if (TotRec1.ToString() == "")
                        {
                            StrColourtable1 += " <td align='Right' valign='top' style='font-weight: bold'></td>";
                        }
                        else
                        {
                            StrColourtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + TotRec1 + " </td>";
                        }


                        //Strtable += " <td align='Right' valign='top' style='font-weight: bold'>" + ds.Tables[1].Compute("Sum(recvd_qty)", "") + " </td>";
                        StrColourtable1 += " </tr>";

                        StrColourtable1 += " <tr  style='border-bottom: solid 2px #000000'>";
                        StrColourtable1 += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Issue </td>";


                        foreach (DataRow row in dtstyleGroup.Rows)
                        {
                            StrColourtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + row[3] + " </td>";
                        }
                        object TotIssue1;

                        TotIssue1 = (object)dtstyleGroup.Compute("Sum(Issue)", "").ToString();
                        if (TotIssue1.ToString() == "")
                        {
                            StrColourtable1 += " <td align='Right' valign='top' style='font-weight: bold'> </td>";
                        }
                        else
                        {
                            Decimal Tot1 = Convert.ToDecimal(dtstyleGroup.Compute("Sum(Issue)", "").ToString());

                            StrColourtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + Tot1.ToString("#0.00") + " </td>";
                        }
                        StrColourtable1 += " </tr>";

                        StrColourtable1 += " <tr  style='border-bottom: solid 2px #000000'>";

                        StrColourtable1 += " <td align='left' valign='top' style='background-color: #c0c0c0; font-weight: bold'> Balance  </td>";

                        foreach (DataRow row in dtstyleGroup.Rows)
                        {
                            decimal Bal = Convert.ToDecimal(row[2].ToString() == "" ? "0" : row[2].ToString()) - Convert.ToDecimal(row[3].ToString() == "" ? "0" : row[3].ToString());

                            string round2 = Bal.ToString("#0.00");

                            StrColourtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + round2 + " </td>";
                        }

                        decimal tot1 = Convert.ToDecimal(dtstyleGroup.Compute("Sum(recvd_qty)", "").ToString() == "" ? "0" : dtstyleGroup.Compute("Sum(recvd_qty)", "").ToString()) - Convert.ToDecimal(dtstyleGroup.Compute("Sum(Issue)", "").ToString() == "" ? "0" : dtstyleGroup.Compute("Sum(Issue)", "").ToString());

                        string round1 = tot1.ToString("#0.00");

                        StrColourtable1 += " <td align='Right' valign='top' style='font-weight: bold'>" + round1 + " </td>";
                        StrColourtable1 += " </tr>";

                        StrColourtable1 += " </table><br/>";
                        //  Strtable = Strtable + Strtable1;
                    }
                    Literal5.Text = StrColourtable1;
                }


                //******************************************************************************************
                dv = ds.Tables[6].DefaultView;
                DataTable dtColourwiseRunning = dv.ToTable(true, "MaterialName", "ColourGroup");
                DataTable dttColour = new DataTable();
                dttColour = ds.Tables[6];



                if (dtColourwiseRunning.Rows.Count > 0)
                {
                    Strtable = "<table border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                    Strtable += " <tr  style='border-bottom: solid 1px #000000;'>";
                    Strtable += " <td align='left' valign='top' style='font-weight: bold;width:200px;font-size:16px'> <b>Running Balance</b> </td>";
                    //Strtable += " <td align='right' valign='top' style='font-weight: bold;width:400px;font-size:16px'> <b>Openning Balance :</b> " + Opbal + " </td>";
                    Strtable += " <td align='right' valign='top' style='font-weight: bold;width:400px;font-size:16px'> </td>";
                    Strtable += " </tr>";
                    Strtable += " </table><br/>";

                    for (int l = 0; l < dtColourwiseRunning.Rows.Count; l++)
                    {
                        dttColour = new DataTable();
                        DataView DtV = ((DataTable)ds.Tables[6]).DefaultView;
                        DtV.RowFilter = "ColourGroup = '" + dtColourwiseRunning.Rows[l]["ColourGroup"] + "'  and MaterialName = '" + dtColourwiseRunning.Rows[l]["MaterialName"] + "'  ";
                        dttColour = DtV.ToTable();

                        DataTable dttColourWiseOP = new DataTable();
                        DataView DtVOP = ((DataTable)ds.Tables[7]).DefaultView;
                        DtVOP.RowFilter = "ColourGroup = '" + dtColourwiseRunning.Rows[l]["ColourGroup"] + "' and MaterialName = '" + dtColourwiseRunning.Rows[l]["MaterialName"] + "'  ";
                        dttColourWiseOP = DtVOP.ToTable();


                        Strtable += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;width:100px;'>Material  </td>";
                        Strtable += " <td align='center' valign='top' style='font-weight: bold;width:100px;' colspan=" + DtV.ToTable().Columns.Count + " -1> " + dtColourwiseRunning.Rows[l]["MaterialName"] + "  " + dtColourwiseRunning.Rows[l]["ColourGroup"] + " </td>";
                        Strtable += " </tr>";

                        Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold'>PREMISES </td>";

                        if (Key_Number == "")
                        {
                            Strtable += " <td align='left' valign='top' style='font-weight: bold'>Key Number </td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold'>Style No </td>";
                        }
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Po_no</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>GRN/Challan No. </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>GRN/Challan Dt.</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Name Of Party </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Width </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>  Receipt  </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'> Issue  </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Running Balance</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Invoice No</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Invoice Date</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Rate</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Bill Amount</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>TC</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Voucher No</td>";

                        Strtable += " </tr>";




                        decimal TotRecQty = 0;
                        foreach (DataRow row in dttColourWiseOP.Rows)
                        {
                            Strtable += " <tr>";
                            Strtable += " <td align='left' colspan='8' style='font-weight:bold;border-right:0;'>Opening Balance </td>";


                            if (ds.Tables[4] != null)
                            {
                                Strtable += " <td align='right' valign='top'  style='font-weight:bold;border-left:0;'>" + row["OPQty"].ToString() + "</td>";
                                BalRunn = float.Parse(row["OPQty"].ToString());
                                TotRecQty = decimal.Parse(row["OPQty"].ToString());

                                //Strtable += " <td align='right' valign='top'  style='font-weight:bold;border-left:0;'>" + ds.Tables[4].Rows[0]["OPQty"].ToString() + "</td>";
                                //BalRunn = float.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString());
                                //TotRecQty = decimal.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString());
                            }

                            Strtable += " <td align='left' colspan='9' style='font-weight:bold;border-right:0;'></td>";
                            Strtable += " </tr>";
                        }


                        decimal TotIssueQty = 0;

                        if (dttColour.Rows.Count > 0)
                        {
                            for (int i = 0; i < dttColour.Rows.Count; i++)
                            {

                                if (MType == "F")
                                {
                                    if (dttColour.Rows[i]["grn_Status"].ToString().Trim() != "")
                                    {
                                        IStatus = "";
                                        GStatus = "";
                                        if (dttColour.Rows[i]["recvd_qty"].ToString() != "" && dttColour.Rows[i]["recvd_qty"].ToString() != "0")
                                        {
                                            GStatus = "<b>" + dttColour.Rows[i]["recvd_qty"].ToString() + " </b><br>" + dttColour.Rows[i]["grn_Status"].ToString().Trim() + "</br>";
                                        }
                                        if (dttColour.Rows[i]["Issue"].ToString() != "" && dttColour.Rows[i]["Issue"].ToString() != "0")
                                        {
                                            IStatus = "<b>" + dttColour.Rows[i]["Issue"].ToString() + " </b><br>" + dttColour.Rows[i]["grn_Status"].ToString().Trim() + "</br>";
                                        }
                                    }
                                    else
                                    {
                                        GStatus = "<b>" + dttColour.Rows[i]["recvd_qty"].ToString() + " </b>";
                                        IStatus = "<b>" + dttColour.Rows[i]["Issue"].ToString() + " </b>";
                                    }

                                }
                                else
                                {
                                    GStatus = "<b>" + dttColour.Rows[i]["recvd_qty"].ToString() + " </b>";
                                    IStatus = "<b>" + dttColour.Rows[i]["Issue"].ToString() + " </b>";
                                }


                                Strtable += "<tr>";
                                Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["PREMISES"].ToString() + " </td>";
                                if (Key_Number == "")
                                {
                                    Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["Key_Number"].ToString() + " </td>";
                                    Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["StyleNo"].ToString() + " </td>";
                                }
                                Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["Po_no"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["grn_no"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["grn_dt"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["pname"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["Width"].ToString() + " </td>";

                                Strtable += "<td align='right' valign='top'>" + GStatus + " </td>";
                                Strtable += "<td align='right' valign='top'>" + IStatus + " </td>";



                                if (float.Parse((dttColour.Rows[i]["recvd_qty"].ToString() == "" ? "0" : dttColour.Rows[i]["recvd_qty"].ToString())) != 0)
                                {
                                    //  BalRunn = BalRunn + float.Parse(Opbal);
                                    BalRunn = BalRunn + float.Parse(dttColour.Rows[i]["recvd_qty"].ToString());
                                    // Opbal = "0";
                                }

                                if (float.Parse((dttColour.Rows[i]["Issue"].ToString() == "" ? "0" : dttColour.Rows[i]["Issue"].ToString())) != 0)
                                {
                                    BalRunn = BalRunn - float.Parse((dttColour.Rows[i]["Issue"].ToString()));
                                }

                                Strtable += "<td align='right' valign='top' style='font-weight: bold;' >" + gb.ConvertToFloat(BalRunn.ToString(), 2) + " </td>";

                                Strtable += "<td align='left' valign='top'>" + (dttColour.Rows[i]["Invoice_no"].ToString().Trim().ToUpper() == "INVOICE_NO" ? "" : dttColour.Rows[i]["Invoice_no"].ToString()) + " </td>";
                                Strtable += "<td align='left' valign='top'>" + (dttColour.Rows[i]["Invoice_no"].ToString().Trim().ToUpper() == "INVOICE_NO" ? "" : dttColour.Rows[i]["invoice_dt"].ToString()) + " </td>";
                                Strtable += "<td align='right' valign='top'>" + dttColour.Rows[i]["GRnRate"].ToString() + " </td>";

                                decimal BillAmount = Convert.ToDecimal(dttColour.Rows[i]["BillAmount"].ToString() == "" ? "0" : dttColour.Rows[i]["BillAmount"].ToString());

                                Strtable += "<td align='right' valign='top'>" + BillAmount + " </td>";
                                Strtable += "<td align='right' valign='top'>" + dttColour.Rows[i]["TC"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dttColour.Rows[i]["Voucher_no"].ToString() + " </td>";
                                Strtable += " </tr>";

                                TotRecQty += decimal.Parse((dttColour.Rows[i]["recvd_qty"].ToString() == "" ? "0" : dttColour.Rows[i]["recvd_qty"].ToString()));
                                TotIssueQty += decimal.Parse((dttColour.Rows[i]["Issue"].ToString() == "" ? "0" : dttColour.Rows[i]["Issue"].ToString()));
                            }


                            Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold'> </td>";

                            if (Key_Number == "")
                            {
                                Strtable += " <td align='left' valign='top' style='font-weight: bold'> </td>";
                                Strtable += " <td align='left' valign='top' style='font-weight: bold'></td>";
                            }
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Total</td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'> </td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'> </td>";
                            Strtable += " <td align='right' valign='top' style='font-weight: bold;'> " + TotRecQty + "  </td>";
                            Strtable += " <td align='right' valign='top' style='font-weight: bold;'> " + TotIssueQty + "  </td>";
                            Strtable += " <td align='right' valign='top' style='font-weight: bold;'>" + (TotRecQty - TotIssueQty) + "</td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " </tr>";
                        }
                        else
                        {
                            Strtable += "<tr>";
                            Strtable += "<td align='left' valign='top' colspan='4'> No Records Found.</td>";
                            Strtable += " </tr>";
                        }

                        Strtable += " </table><br/>";

                    }
                    Literal6.Text = Strtable;
                }


                //******************************End StyleWise Group*****************************************
                string checkStatus = string.Empty;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ((Label)this.Parent.FindControl("lblStyle")).Text = ds.Tables[0].Rows[0]["styleno"].ToString();
                    ((Label)this.Parent.FindControl("lbl_Item")).Text = ds.Tables[0].Rows[0]["MaterialName"].ToString();

                    DataTable dtt = new DataTable();

                    dtt = ds.Tables[3];
                    if (dtt.Rows.Count > 0)
                    {
                        Strtable = "<table border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        Strtable += " <tr  style='border-bottom: solid 1px #000000;'>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;width:200px;font-size:16px'> <b>Running Balance</b> </td>";
                        //Strtable += " <td align='right' valign='top' style='font-weight: bold;width:400px;font-size:16px'> <b>Openning Balance :</b> " + Opbal + " </td>";
                        Strtable += " <td align='right' valign='top' style='font-weight: bold;width:400px;font-size:16px'> </td>";
                        Strtable += " </tr>";
                        Strtable += " </table><br/>";

                        Strtable += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold'>PREMISES </td>";

                        if (Key_Number == "")
                        {
                            Strtable += " <td align='left' valign='top' style='font-weight: bold'>Key Number </td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold'>Style No </td>";
                        }
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Po_no</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>GRN/Challan No. </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>GRN/Challan Dt.</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Name Of Party </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Width </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>  Receipt  </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'> Issue  </td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Running Balance</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Invoice No</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Invoice Date</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Rate</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Bill Amount</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>TC</td>";
                        Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Voucher No</td>";

                        Strtable += " </tr>";



                        Strtable += " <tr>";

                        Strtable += " <td align='left' colspan='8' style='font-weight:bold;border-right:0;'>Opening Balance </td>";
                        decimal TotRecQty = 0;

                        if (ds.Tables[4] != null)
                        {
                            Strtable += " <td align='right' valign='top'  style='font-weight:bold;border-left:0;'>" + ds.Tables[4].Rows[0]["OPQty"].ToString() + "</td>";
                            BalRunn = float.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString());
                            TotRecQty = decimal.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString());
                        }

                        Strtable += " <td align='left' colspan='9' style='font-weight:bold;border-right:0;'></td>";
                        Strtable += " </tr>";


                        decimal TotIssueQty = 0;

                        if (dtt.Rows.Count > 0)
                        {
                            for (int i = 0; i < dtt.Rows.Count; i++)
                            {

                                if (MType == "F")
                                {
                                    if (dtt.Rows[i]["grn_Status"].ToString().Trim() != "")
                                    {
                                        IStatus = "";
                                        GStatus = "";
                                        if (dtt.Rows[i]["recvd_qty"].ToString() != "" && dtt.Rows[i]["recvd_qty"].ToString() != "0")
                                        {
                                            GStatus = "<b>" + dtt.Rows[i]["recvd_qty"].ToString() + " </b><br>" + dtt.Rows[i]["grn_Status"].ToString().Trim() + "</br>";
                                        }
                                        if (dtt.Rows[i]["Issue"].ToString() != "" && dtt.Rows[i]["Issue"].ToString() != "0")
                                        {
                                            IStatus = "<b>" + dtt.Rows[i]["Issue"].ToString() + " </b><br>" + dtt.Rows[i]["grn_Status"].ToString().Trim() + "</br>";
                                        }
                                    }
                                    else
                                    {
                                        GStatus = "<b>" + dtt.Rows[i]["recvd_qty"].ToString() + " </b>";
                                        IStatus = "<b>" + dtt.Rows[i]["Issue"].ToString() + " </b>";
                                    }

                                }
                                else
                                {
                                    GStatus = "<b>" + dtt.Rows[i]["recvd_qty"].ToString() + " </b>";
                                    IStatus = "<b>" + dtt.Rows[i]["Issue"].ToString() + " </b>";
                                }


                                Strtable += "<tr>";
                                Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["PREMISES"].ToString() + " </td>";
                                if (Key_Number == "")
                                {
                                    Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["Key_Number"].ToString() + " </td>";
                                    Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["StyleNo"].ToString() + " </td>";
                                }
                                Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["Po_no"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["grn_no"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["grn_dt"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["pname"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["Width"].ToString() + " </td>";

                                Strtable += "<td align='right' valign='top'>" + GStatus + " </td>";
                                Strtable += "<td align='right' valign='top'>" + IStatus + " </td>";



                                if (float.Parse((dtt.Rows[i]["recvd_qty"].ToString() == "" ? "0" : dtt.Rows[i]["recvd_qty"].ToString())) != 0)
                                {
                                    //  BalRunn = BalRunn + float.Parse(Opbal);
                                    BalRunn = BalRunn + float.Parse(dtt.Rows[i]["recvd_qty"].ToString());
                                    // Opbal = "0";
                                }

                                if (float.Parse((dtt.Rows[i]["Issue"].ToString() == "" ? "0" : dtt.Rows[i]["Issue"].ToString())) != 0)
                                {
                                    BalRunn = BalRunn - float.Parse((dtt.Rows[i]["Issue"].ToString()));
                                }

                                Strtable += "<td align='right' valign='top' style='font-weight: bold;' >" + gb.ConvertToFloat(BalRunn.ToString(), 2) + " </td>";

                                Strtable += "<td align='left' valign='top'>" + (dtt.Rows[i]["Invoice_no"].ToString().Trim().ToUpper() == "INVOICE_NO" ? "" : dtt.Rows[i]["Invoice_no"].ToString()) + " </td>";
                                Strtable += "<td align='left' valign='top'>" + (dtt.Rows[i]["Invoice_no"].ToString().Trim().ToUpper() == "INVOICE_NO" ? "" : dtt.Rows[i]["invoice_dt"].ToString()) + " </td>";
                                Strtable += "<td align='right' valign='top'>" + dtt.Rows[i]["GRnRate"].ToString() + " </td>";

                                decimal BillAmount = Convert.ToDecimal(dtt.Rows[i]["BillAmount"].ToString() == "" ? "0" : dtt.Rows[i]["BillAmount"].ToString());

                                Strtable += "<td align='right' valign='top'>" + BillAmount + " </td>";
                                Strtable += "<td align='right' valign='top'>" + dtt.Rows[i]["TC"].ToString() + " </td>";
                                Strtable += "<td align='left' valign='top'>" + dtt.Rows[i]["Voucher_no"].ToString() + " </td>";
                                Strtable += " </tr>";

                                TotRecQty += decimal.Parse((dtt.Rows[i]["recvd_qty"].ToString() == "" ? "0" : dtt.Rows[i]["recvd_qty"].ToString()));
                                TotIssueQty += decimal.Parse((dtt.Rows[i]["Issue"].ToString() == "" ? "0" : dtt.Rows[i]["Issue"].ToString()));
                            }


                            Strtable += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold'> </td>";

                            if (Key_Number == "")
                            {
                                Strtable += " <td align='left' valign='top' style='font-weight: bold'> </td>";
                                Strtable += " <td align='left' valign='top' style='font-weight: bold'></td>";
                            }
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'>Total</td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'> </td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'> </td>";
                            Strtable += " <td align='right' valign='top' style='font-weight: bold;'> " + TotRecQty + "  </td>";
                            Strtable += " <td align='right' valign='top' style='font-weight: bold;'> " + TotIssueQty + "  </td>";
                            Strtable += " <td align='right' valign='top' style='font-weight: bold;'>" + (TotRecQty - TotIssueQty) + "</td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";
                            Strtable += " <td align='left' valign='top' style='font-weight: bold;'></td>";

                            Strtable += " </tr>";




                        }
                        else
                        {
                            Strtable += "<tr>";
                            Strtable += "<td align='left' valign='top' colspan='4'> No Records Found.</td>";
                            Strtable += " </tr>";
                        }

                        Strtable += " </table>";
                    }


                    //**********************************************************

                    DataTable dttstylewise = new DataTable();

                    dttstylewise = ds.Tables[0];
                    if (dttstylewise.Rows.Count > 0)
                    {
                        StrtableStyleWise = "<table border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        StrtableStyleWise += " <tr  style='border-bottom: solid 1px #000000;'>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;width:200px;font-size:16px'> <b>HeadWise Details</b> </td>";
                        StrtableStyleWise += " </tr>";
                        StrtableStyleWise += " </table> <br>";

                        StrtableStyleWise += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

                        StrtableStyleWise += " <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold'>PREMISES </td>";

                        if (Key_Number == "")
                        {
                            StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold'>Key Number </td>";
                            StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold'>Style No </td>";
                        }
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>Po_no</td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>GRN/Challan No. </td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>GRN/Challan Dt.</td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>Name Of Party </td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>Width </td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>  Receipt  </td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'> Issue  </td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>Invoice No</td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>Invoice Date</td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>Rate</td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>Bill Amount</td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>TC</td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;'>Voucher No</td>";
                        StrtableStyleWise += " </tr>";

                        StrtableStyleWise += " <tr>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;border-right:0' colspan='8'>Openning Balance </td>";
                        StrtableStyleWise += " <td align='right' valign='top' style='font-weight: bold;border-left:0;border-right:0;padding-right:5px;'>  " + ds.Tables[4].Rows[0]["OPQty"].ToString() + "  </td>";
                        StrtableStyleWise += " <td align='left' valign='top' style='font-weight: bold;border-left:0;' colspan='7'></td>";

                        StrtableStyleWise += " </tr>";

                        if (dttstylewise.Rows.Count > 0)
                        {
                            for (int i = 0; i < dttstylewise.Rows.Count; i++)
                            {

                                if (MType == "F")
                                {
                                    if (dttstylewise.Rows[i]["grn_Status"].ToString().Trim() != "")
                                    {
                                        if (dttstylewise.Rows[i]["recvd_qty"].ToString() != "" && dttstylewise.Rows[i]["recvd_qty"].ToString() != "0")
                                        {
                                            GStatus = "<b>" + dttstylewise.Rows[i]["recvd_qty"].ToString() + " </b><br>" + dttstylewise.Rows[i]["grn_Status"].ToString().Trim() + "</br>";
                                        }
                                        if (dttstylewise.Rows[i]["Issue"].ToString() != "" && dttstylewise.Rows[i]["Issue"].ToString() != "0")
                                        {
                                            IStatus = "<b>" + dttstylewise.Rows[i]["Issue"].ToString() + " </b><br>" + dttstylewise.Rows[i]["grn_Status"].ToString().Trim() + "</br>";
                                        }
                                    }
                                    else
                                    {
                                        GStatus = "<b>" + dttstylewise.Rows[i]["recvd_qty"].ToString() + " </b>";
                                        IStatus = "<b>" + dttstylewise.Rows[i]["Issue"].ToString() + " </b>";
                                    }

                                }
                                else
                                {
                                    GStatus = "<b>" + dttstylewise.Rows[i]["recvd_qty"].ToString() + " </b>";
                                    IStatus = "<b>" + dttstylewise.Rows[i]["Issue"].ToString() + " </b>";
                                }

                                if (checkStatus != dttstylewise.Rows[i]["HeadType"].ToString())
                                {
                                    if (i != 0)
                                    {
                                        StrtableStyleWise += SetTotal(" HeadType = '" + checkStatus + "'", Key_Number, 0);
                                    }

                                    StrtableStyleWise += "<tr>";
                                    StrtableStyleWise += "<td align='left' valign='top' colspan='13' style='font-weight: bold;'> " + dttstylewise.Rows[i]["HeadType"].ToString() + " </td>";
                                    StrtableStyleWise += " </tr>";
                                }

                                StrtableStyleWise += "<tr>";
                                StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["PREMISES"].ToString() + " </td>";
                                if (Key_Number == "")
                                {
                                    StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["Key_Number"].ToString() + " </td>";
                                    StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["StyleNo"].ToString() + " </td>";
                                }
                                StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["Po_no"].ToString() + " </td>";
                                StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["grn_no"].ToString() + " </td>";
                                StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["grn_dt"].ToString() + " </td>";
                                StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["pname"].ToString() + " </td>";
                                StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["Width"].ToString() + " </td>";

                                StrtableStyleWise += "<td align='right' valign='top'>" + GStatus + " </td>";
                                StrtableStyleWise += "<td align='right' valign='top'>" + IStatus + " </td>";


                                StrtableStyleWise += "<td align='left' valign='top'>" + (dttstylewise.Rows[i]["Invoice_no"].ToString().Trim().ToUpper() == "INVOICE_NO" ? "" : dttstylewise.Rows[i]["Invoice_no"].ToString()) + " </td>";
                                StrtableStyleWise += "<td align='left' valign='top'>" + (dttstylewise.Rows[i]["Invoice_no"].ToString().Trim().ToUpper() == "INVOICE_NO" ? "" : dttstylewise.Rows[i]["invoice_dt"].ToString()) + " </td>";
                                StrtableStyleWise += "<td align='right' valign='top'>" + dttstylewise.Rows[i]["GRnRate"].ToString() + " </td>";

                                decimal BillAmount = Convert.ToDecimal(dttstylewise.Rows[i]["BillAmount"].ToString() == "" ? "0" : dttstylewise.Rows[i]["BillAmount"].ToString());

                                StrtableStyleWise += "<td align='right' valign='top'>" + BillAmount.ToString() + " </td>";
                                StrtableStyleWise += "<td align='right' valign='top'>" + dttstylewise.Rows[i]["TC"].ToString() + " </td>";
                                StrtableStyleWise += "<td align='left' valign='top'>" + dttstylewise.Rows[i]["Voucher_no"].ToString() + " </td>";
                                StrtableStyleWise += " </tr>";
                                checkStatus = dttstylewise.Rows[i]["HeadType"].ToString();
                            }

                        }
                        else
                        {
                            StrtableStyleWise += "<tr>";
                            StrtableStyleWise += "<td align='left' valign='top' colspan='11'> No Records Found.</td>";
                            StrtableStyleWise += " </tr>";
                        }



                        StrtableStyleWise += SetTotal(" HeadType = '" + checkStatus + "'", Key_Number, 0);
                        StrtableStyleWise += SetTotal(" ", Key_Number, decimal.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString()));

                        StrtableStyleWise += " </table>";
                        //*********************************************************
                        Literal1.Text = Strtabletop;// +Strtablehead + Strtable1 + Strtable + StrtableStyleWise;

                        Literal2.Text = Strtablehead + Strtable1;
                        Literal3.Text = Strtable;
                        Literal4.Text = StrtableStyleWise;
                    }
                }
                else
                {
                    Strtable += "<tr>";
                    Strtable += "<td align='left' valign='top' colspan='11'> No Records Found.</td>";
                    Strtable += " </tr>";
                }

                Literal1.Text = Strtabletop;
                if (Strtablehead.Contains("No Records Found") == true)
                {
                    Literal2.Text = Strtablehead;
                }
                Literal3.Text = Strtable;
                if (StrtableStyleWise == "")
                    Literal4.Text = "No Records Found.";

            }

            catch (Exception e)
            {
                Literal1.Text = "";

                Literal2.Text = "";
                Literal3.Text = "";
                Literal4.Text = "";
            }
        }
        catch { }
    }
    string SetTotal(string Headvalue, string Key_Number, Decimal OPQty)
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

        Decimal recvd_qty = decimal.Parse((ds.Tables[0].Compute("Sum(recvd_qty)", Headvalue).ToString() == "" ? "0" : ds.Tables[0].Compute("Sum(recvd_qty)", Headvalue).ToString())) + OPQty;

        decimal IssueQty = decimal.Parse((ds.Tables[0].Compute("Sum(Issue)", Headvalue).ToString() == "" ? "0" : ds.Tables[0].Compute("Sum(Issue)", Headvalue).ToString()));

        decimal BillAmount = decimal.Parse((ds.Tables[0].Compute("Sum(BillAmount)", Headvalue).ToString() == "" ? "0" : ds.Tables[0].Compute("Sum(BillAmount)", Headvalue).ToString()));

        string str = "<tr style=' " + backColor + " border-bottom: solid 2px #000001'>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'></td>";

        if (Key_Number == "")
            str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='6'> " + HeadName + "</td>";
        else
            str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='5'> " + HeadName + "</td>";

        str += "<td align='right' valign='top' style='font-weight: bold;'>" + (recvd_qty == 0 ? "" : recvd_qty.ToString()) + " </td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + (IssueQty == 0 ? "" : IssueQty.ToString()) + " </td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'  >" + HeadName + "</td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'>" + (BillAmount == 0 ? "" : BillAmount.ToString()) + "</td>";
        str += "<td align='left' valign='top'  colspan='3'></td>";
        str += " </tr>";
        if (Headvalue == " ")
        {
            str += SetClosingBal(recvd_qty, IssueQty, Key_Number);
        }
        return str;
    }
    string SetClosingBal(Decimal RecQt, decimal IssueQty, string Key_Number)
    {
        string backColor = string.Empty;
        string HeadName = string.Empty;

        backColor = " background-color: #c0c0c0; ";
        HeadName = "Closing Bal.";

        string str = "<tr style=' " + backColor + " border-bottom: solid 2px #000001'>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'></td>";
        decimal ClosinBal = RecQt - IssueQty;

        if (Key_Number == "")
            str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='6'> " + HeadName + "</td>";
        else
            str += "<td align='right' valign='top' style='font-weight: bold;'  colspan='5'> " + HeadName + "</td>";

        str += "<td align='right' valign='top' style='font-weight: bold;'>" + (ClosinBal == 0 ? "" : ClosinBal.ToString()) + " </td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'> </td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='left' valign='top'></td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'  ></td>";
        str += "<td align='right' valign='top' style='font-weight: bold;'></td>";
        str += "<td align='left' valign='top'  colspan='3'></td>";
        str += " </tr>";
        return str;
    }
    protected void DDLFabric_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindPrintDropdown();
    }
    protected void DDLPrint_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindColorDropdown();
    }
    protected void DDLColor_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindQualityDropdown();
    }
    protected void DDLQuality_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindProcessDropdown();
    }
    public void BindFabricDropdown(string Fab)
    {
        try
        {
            string StrFabric = string.Empty;
            StrFabric = "Select 0 id,'-Select-' Fabric Union Select id,Fabric from Fabric where id in(Select Distinct Fabric from Grn_fab) order by id";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrFabric).Tables[0];

            DDLFabric.DataSource = dt;
            DDLFabric.DataValueField = "id";
            DDLFabric.DataTextField = "Fabric";
            DDLFabric.DataBind();
            DDLFabric.SelectedValue = Fab;
            BindPrintDropdown();
        }
        catch { }

    }
    public void BindAccessoryDropdown(string Fab_ID, string PrintID, string ColorID, string QualityID)
    {
        try
        {
            string StrFabric = string.Empty;
            StrFabric = "Select * from (Select 0 id,'-Select-' Accessory Union Select id,Accessory from Accessory where id in(Select Distinct Accessory from Grn_Acc))P  order by id";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrFabric).Tables[0];

            DDLAccessory.DataSource = dt;
            DDLAccessory.DataValueField = "id";
            DDLAccessory.DataTextField = "Accessory";
            DDLAccessory.DataBind();
            DDLAccessory.SelectedValue = Fab_ID;

            BindTypeDropdown(PrintID, QualityID, ColorID);
        }
        catch { }

    }
    public void BindPrintDropdown()
    {
        try
        {
            //  string StrFabric = "Select id,Name from [Print] where id in(Select Distinct [Print] from Grn_fab where fabric=" + DDLFabric.SelectedValue + ")";
            string style = "0";
            if (Request.QueryString["Style"] != null)
                style = Request.QueryString["Style"].ToString();

            string StrFabric = "Select 0 id,'-Select-' Name  Union Select id,Name from [Print] where id in(Select Distinct [Print] from Grn_fab where 1=1 ";
            if (DDLFabric.SelectedValue != "0" && DDLFabric.SelectedValue != "")
                StrFabric += " and Fabric = " + DDLFabric.SelectedValue;
         
            if (style != "0" && style != "")
                StrFabric += " and style = " + style;
            StrFabric += " )  order by id";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrFabric).Tables[0];

            DDLPrint.DataSource = dt;
            DDLPrint.DataValueField = "id";
            DDLPrint.DataTextField = "Name";
            DDLPrint.DataBind();
            BindColorDropdown();
        }
        catch { }
    }
    public void BindAccColor(string ColorID)
    {
        try
        {
            string style = "0";
            if (Request.QueryString["Style"] != null)
                style = Request.QueryString["Style"].ToString();

            string Str = string.Empty;
            Str = "Select * from (Select 0 id,'-Select-' Name Union Select id,Name from COLOUR where id in(Select Distinct Colour from Grn_Acc where 1=1  ";               
            if (DDLAccessory.SelectedValue != "0" && DDLAccessory.SelectedValue != "")
                Str += " and Accessory = " + DDLAccessory.SelectedValue;
            if (DDLType.SelectedValue != "0" && DDLType.SelectedValue != "")
                Str += " and [Type] = " + DDLType.SelectedValue;

            if (style != "0" && style != "")
                Str += " and style = " + style;
            Str += "  ) ) p order by id";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str).Tables[0];

            DDLAccColour.DataSource = dt;
            DDLAccColour.DataValueField = "id";
            DDLAccColour.DataTextField = "Name";
            DDLAccColour.DataBind();
            DDLAccColour.SelectedValue = ColorID;
        }
        catch { }
    }
    public void BindQualityDropdown()
    {
        try
        {
            //string StrFabric = "Select id,QUALITY from Quality where id in(Select Distinct QUALITY from Grn_fab where Fabric=" + DDLFabric.SelectedValue + " and  [Print]=" + DDLPrint.SelectedValue + " and Colour=" + DDLColor.SelectedValue + ")";

            //string StrFabric = "Select 0 id,'-Select-' QUALITY Union Select id,QUALITY from Quality where id in(Select Distinct QUALITY from Grn_fab where (Fabric=" + DDLFabric.SelectedValue + " or " + DDLFabric.SelectedValue + "=0) and  ([Print]=" + DDLPrint.SelectedValue + " or " + DDLPrint.SelectedValue + "=0) and (Colour=" + DDLColor.SelectedValue + " or " + DDLColor.SelectedValue + "=0))";


            string style = "0";
            if (Request.QueryString["Style"] != null)
                style = Request.QueryString["Style"].ToString();

            string StrFabric = "Select 0 id,'-Select-' QUALITY Union Select id,QUALITY from Quality where id in(Select Distinct QUALITY from Grn_fab where 1=1 ";
            if (DDLFabric.SelectedValue != "0" && DDLFabric.SelectedValue != "")
                StrFabric += " and Fabric = " + DDLFabric.SelectedValue;
            if (DDLColor.SelectedValue != "0" && DDLColor.SelectedValue != "")
                StrFabric += " and [Colour] = " + DDLColor.SelectedValue;
            if (DDLPrint.SelectedValue != "0" && DDLPrint.SelectedValue != "")
                StrFabric += " and [Print] = " + DDLPrint.SelectedValue;
            if (style != "0" && style != "")
                StrFabric += " and style = " + style;
            StrFabric += " )  order by id";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrFabric).Tables[0];

            DDLQuality.DataSource = dt;
            DDLQuality.DataValueField = "id";
            DDLQuality.DataTextField = "QUALITY";
            DDLQuality.DataBind();

        }
        catch { }
    }

    public void BindProcessDropdown()
    {
        try
        {
            //string StrFabric = "Select id,QUALITY from Quality where id in(Select Distinct QUALITY from Grn_fab where Fabric=" + DDLFabric.SelectedValue + " and  [Print]=" + DDLPrint.SelectedValue + " and Colour=" + DDLColor.SelectedValue + ")";

            //string StrFabric = "Select 0 id,'-Select-' QUALITY Union Select id,QUALITY from Quality where id in(Select Distinct QUALITY from Grn_fab where (Fabric=" + DDLFabric.SelectedValue + " or " + DDLFabric.SelectedValue + "=0) and  ([Print]=" + DDLPrint.SelectedValue + " or " + DDLPrint.SelectedValue + "=0) and (Colour=" + DDLColor.SelectedValue + " or " + DDLColor.SelectedValue + "=0))";


            string style = "0";
            if (Request.QueryString["DDLProcess"] != null)
                style = Request.QueryString["DDLProcess"].ToString();


            string Key_Number = "0";
            if (Request.QueryString["Key_Number"] != null)
                Key_Number = Request.QueryString["Key_Number"].ToString();


            string StrFabric = "Select '' id,'-Select-' Process Union Select Distinct Case when isnull(ProcessWF,'') ='' then Process else isnull(ProcessWF,'') end id,Case when isnull(ProcessWF,'') ='' then Process else isnull(ProcessWF,'') end Process from Grn_fab where 1=1 ";
            if (DDLFabric.SelectedValue != "0" && DDLFabric.SelectedValue != "")
                StrFabric += " and Fabric = " + DDLFabric.SelectedValue;
            if (DDLColor.SelectedValue != "0" && DDLColor.SelectedValue != "")
                StrFabric += " and [Colour] = " + DDLColor.SelectedValue;
            if (DDLPrint.SelectedValue != "0" && DDLPrint.SelectedValue != "")
                StrFabric += " and [Print] = " + DDLPrint.SelectedValue;
            if (DDLQuality.SelectedValue != "0" && DDLQuality.SelectedValue != "")
                StrFabric += " and [QUALITY] = " + DDLQuality.SelectedValue;
            if (Key_Number != "0" && Key_Number != "")
                StrFabric += " and Key_Number = '" + Key_Number + "'";
            StrFabric += "   order by 1";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrFabric).Tables[0];

            DDLProcess.DataSource = dt;
            DDLProcess.DataValueField = "id";
            DDLProcess.DataTextField = "Process";
            DDLProcess.DataBind(); 
        }
        catch { }
    }

    public void BindSize(string QualityID, string ColorID)
    {
        try
        {
            string style = "0";
            if (Request.QueryString["Style"] != null)
                style = Request.QueryString["Style"].ToString();

            string Str = string.Empty;
            Str = "Select * from (Select 0 id,'-Select-' SIZEs Union Select id,SIZEs from SIZE1 where id in(Select Distinct Size from Grn_Acc  where 1=1 ";// (Accessory=" + DDLAccessory.SelectedValue + " or " + DDLAccessory.SelectedValue + "=0) and  ([Type]=" + DDLType.SelectedValue + " or " + DDLType.SelectedValue + " =0))) P order By id";
            if (DDLAccessory.SelectedValue != "0" && DDLAccessory.SelectedValue != "")
                Str += " and Accessory = " + DDLAccessory.SelectedValue;
            if (DDLType.SelectedValue != "0" && DDLType.SelectedValue != "")
                Str += " and [Type] = " + DDLType.SelectedValue;

            if (style != "0" && style != "")
                Str += " and style = " + style;
            Str += "  ) ) p order by id";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str).Tables[0];

            DDLSize.DataSource = dt;
            DDLSize.DataValueField = "id";
            DDLSize.DataTextField = "SIZEs";
            DDLSize.DataBind();
            DDLSize.SelectedValue = QualityID;

            BindAccColor(ColorID);
        }
        catch { }
    }
    public void BindTypeDropdown(string PrintID, string QualityID, string ColorID)
    {
        try
        {
            //  string StrFabric = "Select id,Name from [Print] where id in(Select Distinct [Print] from Grn_fab where fabric=" + DDLFabric.SelectedValue + ")";
            string style = "0";
            if (Request.QueryString["Style"] != null)
                style = Request.QueryString["Style"].ToString();

            string StrFabric = "Select 0 id,'-Select-' [TYPE]  Union Select id,[TYPE] from [TYPE] where id in(Select Distinct [TYPE] from Grn_Acc where 1=1 ";// (ACCESSORY=" + DDLAccessory.SelectedValue + " or " + DDLAccessory.SelectedValue + "=0))  order by [TYPE]";
            if (DDLAccessory.SelectedValue != "0" && DDLAccessory.SelectedValue != "")
                StrFabric += " and Accessory = " + DDLAccessory.SelectedValue;
        
            if (style != "0" && style != "")
                StrFabric += " and style = " + style;
            StrFabric += "  ) ) p order by [TYPE]";


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrFabric).Tables[0];

            DDLType.DataSource = dt;
            DDLType.DataValueField = "id";
            DDLType.DataTextField = "TYPE";
            DDLType.DataBind();

            DDLType.SelectedValue = PrintID;

            BindSize(QualityID, ColorID);

        }
        catch { }
    }
    public void BindColorDropdown()
    {
        try
        {
            string Str = string.Empty;

            string style = "0";
            if (Request.QueryString["Style"] != null)
                style = Request.QueryString["Style"].ToString();

            string Key_Number = "0";
            if (Request.QueryString["Key_Number"] != null)
                Key_Number = Request.QueryString["Key_Number"].ToString();
             

            Str = "Select 0 id,'-Select-' Name Union Select id,Name from COLOUR where id in(Select Distinct Colour from Grn_fab where 1=1 ";
            if (DDLFabric.SelectedValue != "0" && DDLFabric.SelectedValue != "")
                Str += " and Fabric = " + DDLFabric.SelectedValue;
            if (DDLPrint.SelectedValue != "0" && DDLPrint.SelectedValue != "")
                Str += " and [Print] = " + DDLPrint.SelectedValue;
            if (style != "0" && style != "")
                Str += " and style = " + style;
            if (Key_Number != "0" && Key_Number != "")
                Str += " and Key_Number = '" + Key_Number + "'" ;
            Str += " )  order by id";


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str).Tables[0];

            DDLColor.DataSource = dt;
            DDLColor.DataValueField = "id";
            DDLColor.DataTextField = "Name";
            DDLColor.DataBind();
            BindQualityDropdown();
        }
        catch { }
    }
    protected void BtnExecute_Click(object sender, EventArgs e)
    {

        ExecuteCommand = 1;
        string style = Request.QueryString["Style"].ToString();
        string Key_Number = Request.QueryString["Key_Number"].ToString();
        //string Fab_ID = Request.QueryString["Fab_ID"].ToString();
        // string PrintID = Request.QueryString["PrintID"].ToString();
        // string ColorID = Request.QueryString["ColorID"].ToString();
        // string QualityID = Request.QueryString["QualityID"].ToString();
        string MType = Request.QueryString["MType"].ToString();
        string Import = Request.QueryString["Import"].ToString();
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
        string CompCode = "";
        if (Request.QueryString["CompCode"] != null)
            CompCode = Request.QueryString["CompCode"].ToString();
        string GroupText = "";
        if (Request.QueryString["GroupText"] != null)
            GroupText = Request.QueryString["GroupText"].ToString();
        string WidthChek = "0";
        if (Request.QueryString["WidthChek"] != null)
            WidthChek = Request.QueryString["WidthChek"].ToString();

        string width = "0";

        if (Request.QueryString["width"] != null)
            width = Request.QueryString["width"].ToString();

        string Vendor = "0";

        if (Request.QueryString["Vendor"] != null)
            Vendor = Request.QueryString["Vendor"].ToString();

        string QualityID = "0";
        string PrintID = "0";

        string FDate = txtFDate.Text;
        string TDate = TxtToDate.Text;
        int Buyer = 0;

        if (Request.QueryString["Buyer"] != null)
            Buyer = CommonModule.ConvertStringToInt(Request.QueryString["Buyer"].ToString());

        if (HMattYpe.Value == "F")
        { 

            string Fab_ID = DDLFabric.SelectedValue;
            PrintID = DDLPrint.SelectedValue;
            string ColorID = DDLColor.SelectedValue;
            QualityID = DDLQuality.SelectedValue;

            BindGrid(style, Key_Number, Fab_ID, PrintID, ColorID, QualityID, MType, Size, AccType, Filter, Process, Import, Units, CompCode, FDate, TDate, width, GroupText, WidthChek, Vendor, Buyer);


            ((Label)this.Parent.FindControl("lbl_Item")).Text = (DDLFabric.SelectedValue != "0" ? DDLFabric.SelectedItem.Text : "") + " " + " <span style='color:#6600FF'>" + ((DDLPrint.SelectedValue != "0" && DDLPrint.SelectedValue != "") ? DDLPrint.SelectedItem.Text : "") + "</Span>" + " " + " <span style='color:Blue'>" + ((DDLColor.SelectedValue != "0" && DDLColor.SelectedValue != "") ? DDLColor.SelectedItem.Text : "") + "</Span>" + " " + " <span style='color:Red'>" + ((DDLQuality.SelectedValue != "0" && DDLQuality.SelectedValue != "") ? DDLQuality.SelectedItem.Text : "") + "</Span>" + " ";
        }
        else
        {
            string Fab_ID = DDLAccessory.SelectedValue;
            string Type = DDLType.SelectedValue;
            string Size1 = DDLSize.SelectedValue;
            string ColorID = DDLAccColour.SelectedValue;


            BindGrid(style, Key_Number, Fab_ID, PrintID, ColorID, QualityID, MType, Size1, Type, Filter, Process, Import, Units, CompCode, FDate, TDate, width, GroupText, WidthChek, Vendor, Buyer);
            ((Label)this.Parent.FindControl("lbl_Item")).Text = (DDLAccessory.SelectedValue != "0" ? DDLAccessory.SelectedItem.Text : "") + " " + (DDLType.SelectedValue != "0" ? DDLType.SelectedItem.Text : "") + " " + (DDLSize.SelectedValue != "0" ? DDLSize.SelectedItem.Text : "") + " " + (DDLAccColour.SelectedValue != "0" ? DDLAccColour.SelectedItem.Text : "") + " ";
        }

    }
    public string GetOpeningBal()
    {
        string strOpen = string.Empty;
        float openBal = 0;
        try
        {
            // strOpen = "Select isnull((sum(Case WHEN test='GRN' THEN Cast(isnull(recvd_qty,0) as Decimal(18,2))  END) - sum(Case WHEN test<>'GRN'  THEN Cast(isnull(recvd_qty,0) as Decimal(18,2))   END)) ,0) 'Opening Balance'	 from Ledg_F_Process  where Grn_dt<'" + txtFDate.Text + "' and fab_ID=" + DDLFabric.SelectedValue + " and Prn_ID=" + DDLPrint.SelectedValue + " and Clr_ID=" + DDLColor.SelectedValue + " and Qul_ID=" + DDLQuality.SelectedValue + "";
            //  openBal = float.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strOpen).ToString());
        }
        catch { }
        return openBal.ToString();
    }
    protected void BtnFabDetail_Click(object sender, EventArgs e)
    {
        //string URLShippedorder = "javascript:window.open('../../../ShippedOrders/Report/Fab_Sum_Before_Cut/Final_Fabric/Default.aspx?Style=" + ds.Tables[0].Rows[0]["styleno"].ToString() + "&Key_Number=" + HKey_number.Value + "&Fab_ID=" + Fab_ID + "&PrintID=" + PrintID + "&ColorID=" + ColorID + "&QualityID=" + QualityID + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Unit + "";
        string url = "../../../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricComplete.aspx?Style=&Key_Number=" + HKey_number.Value + "&fabric_ID=" + HFabric.Value + "&Print_ID=" + HPrint.Value + "&Colour_ID=" + Hcolor.Value + "&Quality_ID=" + HQuality.Value + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + HProcess.Value + "&Import=" + Himport.Value + "&Units=" + HUnit.Value + "";
        string s = "window.open('" + url + "', 'popup_windowFabFAvg', 'width=10000,height=600,left=100,top=100,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=yes' );";
        ScriptManager.RegisterStartupScript(this, GetType(), "script", s, true);
    }
    public void SetPermisssion()
    {
        int SummRun = 0;

        //RadTab tab = (RadTab)RadTabStrip1.FindTabByText("Summary");
        //RadPageView page = (RadPageView)RadMultiPage1.FindPageViewByID("RadPageView1");

        //RadTab tab1 = (RadTab)RadTabStrip1.FindTabByText("StyleWise Summary");
        //RadPageView page1 = (RadPageView)RadMultiPage1.FindPageViewByID("RadPageView2");

        //RadTab tab2 = (RadTab)RadTabStrip1.FindTabByText("Running Balance");
        //RadPageView page2 = (RadPageView)RadMultiPage1.FindPageViewByID("RadPageView3");

        //RadTab tab3 = (RadTab)RadTabStrip1.FindTabByText("HeadWise Details");
        //RadPageView page3 = (RadPageView)RadMultiPage1.FindPageViewByID("RadPageView4");


        //DataTable dt = new DataTable();
        //dt = WService.GetPermissions("MATCOMPLETEDET", Session["LoginName"].ToString());

        //DataView Dv = dt.DefaultView;

        ////Dv.RowFilter = " PermissionName = 'SUMMARY' ";
        ////if (Dv.Count == 0)
        ////{
        ////    RadTabStrip1.Tabs.Remove(tab);
        ////    RadMultiPage1.PageViews.Remove(page);

        ////    // RadTabStrip1.Tabs[0].Visible = true;
        ////    SummRun += 1;
        ////}
        //Dv.RowFilter = " PermissionName = 'STYLEWISESUMMARY' ";
        //if (Dv.Count == 0)
        //{
        //    RadTabStrip1.Tabs.Remove(tab1);
        //    RadMultiPage1.PageViews.Remove(page1);

        //    // RadTabStrip1.Tabs[1].Visible = true;
        //    SummRun += 1;
        //}
        ////Dv.RowFilter = " PermissionName = 'RUNNINGBALANCE' ";
        ////if (Dv.Count == 0)
        ////{
        ////    RadTabStrip1.Tabs.Remove(tab2);
        ////    RadMultiPage1.PageViews.Remove(page2);

        ////   // RadTabStrip1.Tabs[2].Visible = true;
        ////    SummRun += 1;
        ////}

        //Dv.RowFilter = " PermissionName = 'HEADWISE' ";
        //if (Dv.Count == 0)
        //{
        //    RadTabStrip1.Tabs.Remove(tab3);
        //    RadMultiPage1.PageViews.Remove(page3);
        //    //RadTabStrip1.Tabs[3].Visible = true;
        //    SummRun += 1;
        //}

        ////if (SummRun == 0)
        ////{
        ////    RadTabStrip1.Tabs.Remove(tab1);
        ////    RadMultiPage1.PageViews.Remove(page1);

        ////    RadTabStrip1.Tabs.Remove(tab3);
        ////    RadMultiPage1.PageViews.Remove(page3);
        ////}
        //RadTabStrip1.SelectedIndex = 0;
    }

    protected void rdReportTypeAll_CheckedChanged(object sender, EventArgs e)
    {
        if (!rdReportTypeStyle.Checked)
        {
            DDLColor.SelectedValue = "0";
        }
    }

    protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
    {
        if ((!rdReportTypeAccStyle.Checked))
        {
            DDLAccColour.SelectedValue = "0";
        }
    }

    protected void DDLProcess_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}