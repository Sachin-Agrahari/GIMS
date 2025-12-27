using System;
using System.Data;
using System.Configuration;

using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;
using Microsoft.ApplicationBlocks.Data;
using System.Web.Script.Services;
using System.Web.Services;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
//ing System.Windows.Forms;
using System.IO;
using System.Collections;
using CrystalDecisions.Shared;
using GIMS.Models;

public partial class Reports_Default : System.Web.UI.Page
{
    [DllImport("Winspool.drv")]
    private static extern bool SetDefaultPrinter(string printerName);
   // PrintDialog dialog1 = new PrintDialog();
    private ReportDocument ReportGen;

 //   protected static Queue reportQueue = new Queue();

    #region Page Pre-Init: force uplevel browser setting
    protected void Page_PreInit(object sender, EventArgs e)
    {
        //if (BrowserCompatibility.IsUplevel)
        //{
        //    Page.ClientTarget = "uplevel";
        //}
    }
    #endregion


    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Login"] != null)
        {
            Session["LoginName"] = Request.QueryString["Login"].ToString();
            Session["CompanyName"] = Request.QueryString["CompName"].ToString();
        }
        else
        {
            string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
            string Login = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();
            string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName;
            Response.Redirect(url);
        }
                
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Request.QueryString["ChNo"].ToString() + "');", true);
        if (!IsPostBack)
        {
            BindCheckBoxList();
            // if (Request.QueryString["ChNo"].ToString().Contains("-E-"))
            RBLandscape.Visible = false;
        }
        else
        {
          //  PrintReport(Request.QueryString["ChNo"].ToString(), Request.QueryString["ChallanType"].ToString());

        }
    }
    // ReportDocument crystalReport = new ReportDocument();
    void BindCheckBoxList()
    {

        // pnlPrint.CssClass = "Pnl_Show";
        if (Request.QueryString["ChallanType"].ToString().Contains("CUTTING ORDER"))
        {
            chprint.Items.Add(new ListItem("Cutting Copy", "0"));
            chprint.Items.Add(new ListItem("EDP Copy", "3"));
            chprint.Items.Add(new ListItem("Merchant Copy", "5"));
            chprint.Items.Add(new ListItem("Fab Store Copy", "4"));

            chprint.Items.Add(new ListItem("Accounts Copy", "7"));
            chprint.Items.Add(new ListItem("Prod. Store Copy", "11"));
        }

        if (!Request.QueryString["ChallanType"].ToString().Contains("Kaj"))
        {
            chprint.Items.Add(new ListItem("AccStore", "6"));
            if (SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select Party_Copy from Production  where Ch_Ord_No='" + Request.QueryString["ChNo"].ToString() + "'").ToString() == "N")
                chprint.Items.Add(new ListItem("Party Copy", "1"));
        }
        chprint.Items.Add(new ListItem("Record Copy", "2"));
        chprint.Items.Add(new ListItem("Gate Copy", "8"));
        chprint.Items.Add(new ListItem("Gate Copy(In)", "9"));
        chprint.Items.Add(new ListItem("Gate Copy(Out)", "10"));
        //  chprint.Items.Add(new ListItem("Test Copy", "12"));
    }

    void PrintReport(string ch_no, string challanHead)
    {
        try
        {
            String Str = "sp_PrintChallan '" + ch_no + "','" + Session["LoginName"].ToString() + "'";
            //String Str = "sp_PrintChallan 'RC-25-COR-15-05-0066'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

            if (dt.Rows.Count == 0 )
            {
                  lblValidation.Text = "Challan is pending for account approval. Please contact Praveen Sharma(GST)";
                  return;
            }

            string lockChallan = "";
            //if (challanHead.ToUpper().Contains("DISPATCH"))
            //    challanHead = "Dispatch Challan".ToUpper();
            DataTable copyDataTable;
            copyDataTable = dt.Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string s2 = "";

            string RecordCopy = "";
            string AccDetail = "";
            int AccStore = 0;

            for (int j = 0; j < chprint.Items.Count; j++)
            {
                if (chprint.Items[j].Selected == true)
                {
                    AccStore++;
                    if (chprint.Items[j].Text == "AccStore")
                        AccDetail = "AccStore";

                    if (chprint.Items[j].Text == "Record Copy")
                        RecordCopy = "RecordCopy";
                }


                if (RBLandscape.Checked == true)
                {
                    if (chprint.Items[j].Selected == true)
                    {
                        if (s1 == "")
                            s1 = chprint.Items[j].Text;
                        else if (s2 == "")
                            s2 = chprint.Items[j].Text;
                    }

                    if (s1 != "" && s2 != "")
                    {
                        ++count;
                        foreach (DataRow MyDataRow in dt.Select())
                        {
                            MyDataRow["PPage"] = count;
                            MyDataRow["LText"] = s1;
                            MyDataRow["RText"] = s2;
                            // MyDataRow["ChallanHead"] = challanHead;
                            copyDataTable.ImportRow(MyDataRow);
                        }
                        s1 = "";
                        s2 = "";
                    }
                }

                if (chprint.Items[j].Selected == true && RBPortrait.Checked == true)
                {
                    ++count;
                    foreach (DataRow MyDataRow in dt.Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = chprint.Items[j].Text;
                        //  MyDataRow["ChallanHead"] = challanHead;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                    s2 = "";
                }
            }

            if (s1 != "" && s2 == "")
            {
                ++count;
                foreach (DataRow MyDataRow in dt.Select())
                {
                    MyDataRow["PPage"] = count;
                    MyDataRow["LText"] = s1;
                    MyDataRow["RText"] = s2;
                    // MyDataRow["ChallanHead"] = challanHead;
                    copyDataTable.ImportRow(MyDataRow);
                }
                s1 = "";
                s2 = "";
            }

            lblValidation.Text = "";
            string EwayLock = "0";
            if (dt.Rows.Count > 0)
            {
                lockChallan = dt.Rows[0]["Lock"].ToString();
                EwayLock = dt.Rows[0]["EwayLock"].ToString();
            }

            if (EwayLock == "1" && RecordCopy == "RecordCopy" && AccStore == 1)
                EwayLock = "0";

            if (EwayLock == "1")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Challan Value Is Greater Than 50000, Pls Enter Eway Bill No., You Can Print only Record Copy.');", true);
                lblValidation.Text = "Challan is pending for account approval. Please contact Praveen Sharma(GST) ";
            }
            else if (lockChallan == "1")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Challan Can't be Print. Pending for Approval');", true);
                lblValidation.Text = "Challan Can't be Print. Pending for Approval.";
            }
            else if (count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Promt", "alert('Please Select Any Copy To View.');", true);
                return;
            }
            else
            {
                //crystalReport.Close();
                //crystalReport.Dispose();
                //crystalReport = new ReportDocument();

                //if (reportQueue.Count > 5)
                //    ((ReportDocument)reportQueue.Dequeue()).Close();

                ReportGen = new ReportDocument();

                if (RBPortrait.Checked == true)
                {
                    if (dt.Rows[0]["Process_type"].ToString().ToUpper() == "DISPATCH")
                    {
                        ReportGen.Load(Server.MapPath("ProductionPortraitShipTo.rpt"));
                    }
                    else
                        ReportGen.Load(Server.MapPath("ProductionPortrait.rpt"));

                   // ReportGen.Load(Server.MapPath("ProductionPortrait.rpt"));
                }
                if (RBLandscape.Checked == true)
                {
                    ReportGen.Load(Server.MapPath("CrystalReport.rpt"));
                }

                string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
                string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
                string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
                string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

                ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
                ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
                ReportGen.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);

                //crystalReport.Subreports[1].SetDatabaseLogon("sa", "Cry$t@L", "192.168.41.19", "VGEMS2005");             

                ReportGen.SetDataSource(copyDataTable);

   

                Str = "Select * from FABISSVIEW where Po_No = '" + ch_no + "' Order by fabdet";
                DataTable dtF = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
                ReportGen.Subreports["PFabric"].SetDataSource(dtF);

                if (AccDetail == "AccStore" && AccStore == 1)
                {
                    Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "'  Order by accdat";
                }
                else
                {
                    Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "' and  required_for in  ";
                    Str += "(Select item from dbo.split(  (Select J.required_for+','+isnull(J.required_for2,'')  from JOBCODE J where Code in (Select poProcessType  from Production where Ch_Ord_No = '" + ch_no + "')),',')) Order by accdat";
                }

                DataTable dtA = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
                ReportGen.Subreports["PAcc"].SetDataSource(dtA);

                if (RBLandscape.Checked == true)
                {
                    ReportGen.Subreports[2].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
                    Str = "Select * from FABISSVIEW where Po_No = '" + ch_no + "' Order by fabdet";
                    DataTable dtR = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
                    ReportGen.Subreports["RFabric"].SetDataSource(dtR);

                    ReportGen.Subreports[3].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
                    //Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "'  and  required_for in  ";
                    //Str += " (Select J.required_for from JOBCODE J where Code in (Select poProcessType  from Production where Ch_Ord_No = '" + ch_no + "'))";

                    //Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "' and  required_for in  ";
                    //Str += "(Select item from dbo.split(  (Select J.required_for+','+isnull(J.required_for2,'')  from JOBCODE J where Code in (Select poProcessType  from Production where Ch_Ord_No = '" + ch_no + "')),','))";

                    if (AccDetail == "AccStore" && AccStore == 1)
                    {
                        Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "' Order by accdat";
                    }
                    else
                    {
                        Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "' and  required_for in  ";
                        Str += "(Select item from dbo.split(  (Select J.required_for+','+isnull(J.required_for2,'')  from JOBCODE J where Code in (Select poProcessType  from Production where Ch_Ord_No = '" + ch_no + "')),','))  Order by accdat";
                    }

                    DataTable dtAR = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
                    ReportGen.Subreports["RAcc"].SetDataSource(dtAR);
                }

                //CrystalReportViewer1.ReportSource = crystalReport;     
                //CrystalReportViewer1.SeparatePages = false;

                //reportQueue.Enqueue(ReportGen);

                General.CreateReportLog(ReportGen.FileName);

                System.IO.Stream oStream = null;
                byte[] byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                Response.ClearContent();
                Response.ClearHeaders();
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(byteArray);
                Response.Flush();
               // Response.Close();
                ReportGen.Close();
                ReportGen.Dispose();

               // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

                //ReportGen.Close();
                //ReportGen.Dispose();
                //GC.Collect();
                //GC.WaitForPendingFinalizers();

            }
        }  
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','Production')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
    }

    public void Redirect(string msg)
    {
        if (Request.QueryString["Login"] == null && msg == "Load report failed.")
        {
            //string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
            //string Login = Session["LoginName"].ToString();
            //string CompName = Session["CompanyName"].ToString();
            //string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName;
            //Response.Redirect(url);
        }
    }

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        //PrinterSettings getprinterName = new PrinterSettings();
        //crystalReport.PrintOptions.PrinterName = getprinterName.PrinterName;
        //crystalReport.PrintToPrinter(1, true, 1, 1);

        //crystalReport.PrintToPrinter(1, false, 0, 0);

        //        CrystalReportViewer1.PrintReport();
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        PrintReport(Request.QueryString["ChNo"].ToString(), Request.QueryString["ChallanType"].ToString());
    }
    protected void CrystalReportViewer1_Unload(object sender, EventArgs e)
    {

        // crystalReport.Close();
        // crystalReport.Dispose();
    }
    protected void Page_Unload(object sender, EventArgs e)
    {
        //if (crystalReport != null)
        //{
        //    crystalReport.Close();
        //    crystalReport.Dispose();
        //}
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int UpdateOnPrint(string ChallanNo)
    {
        int ret = 0;
        try
        {
            string str = "update Production set Party_Copy='Y' where Ch_Ord_No='" + ChallanNo + "'";
            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());
        }
        catch { }
        return ret;
    }
}

