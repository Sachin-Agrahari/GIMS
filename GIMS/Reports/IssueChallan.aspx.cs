using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_IssueChallan : System.Web.UI.Page
{
    protected static Queue reportQueue = new Queue();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Login"] != null)
            {
                Session["LoginName"] = Request.QueryString["Login"].ToString();
                Session["CompanyName"] = Request.QueryString["CompName"].ToString();
                Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
            }
            else
            {
                string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
                string Login = Session["LoginName"].ToString();
                string CompName = Session["CompanyName"].ToString();
                string CookieConnection = Session["CookieConnection"].ToString();
                string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName + "&CookieConnection=" + CookieConnection;
                Response.Redirect(url);
            }  

            BindCheckList();
            BindReport();
        }
    }
    public DataSet GetData()
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
        string str = "Delete from Temp_Issue_Image ";
        SqlCommand cmd = new SqlCommand(str, con);
        con.Open();
        cmd.ExecuteNonQuery();
        con.Close();

        str = "Select * from Vw_Issue_Image where ISU_ID in (Select id from IssueF where  Challanno = '" + Request.QueryString["ChallanNo"].ToString()
            + "' and Compcode = '" + Request.QueryString["Compcode"].ToString() + "' ) ";
        DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow row in dtImg.Rows)
        {
            if (row[2].ToString().Trim() != "")
            {
                byte[] img = (byte[])row["Img"];

                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream(img);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(200, 200, null, IntPtr.Zero);
                System.IO.MemoryStream myResult = new System.IO.MemoryStream();
                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Jpeg);  //Or whatever format you want.
                img = myResult.ToArray();

                str = "insert into Temp_Issue_Image(ISU_ID,IMG_ID,Img) values('" + row[0].ToString() + "',0,@img) ";
                cmd = new SqlCommand(str, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@img", img));
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        DataSet dt = new DataSet();
        if (Request.QueryString["ReportType"] == null && Request.QueryString["EmbReportType"] != "P")
        {
            string Challan = Request.QueryString["ChallanNo"].ToString();// "RC86SF1819000176,RC86SF1819000177";  //Request.QueryString["ChallanNo"].ToString()
            str = " Sp_Ol_ChallanReport  '" + Challan + "','" + Request.QueryString["MatType"].ToString() + "','" + Request.QueryString["Compcode"].ToString() + "'";
        }
        else if (Request.QueryString["EmbReportType"] == "P")
        {
            str = " Sp_Ol_ChallanProcessorReport  '" + Request.QueryString["ChallanNo"].ToString() + "','" + Request.QueryString["MatType"].ToString() + "','" + Request.QueryString["Compcode"].ToString() + "'";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }

    protected void chprint_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport();
    }
    public void BindCheckList()
    {
        string str = "Select * From Print_Type Where Print_For = 'Issue_Acc' And Isnull(CompCode,'') = '' Order by Top_Down";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        chprint.DataTextField = "Print_Type";
        chprint.DataValueField = "Top_Down";
        chprint.DataSource = dt;
        chprint.DataBind();
        if (Request.QueryString["Direct"] == null)
            chprint.Items.FindByValue("1").Selected = true;
        chprint.Items.FindByValue("2").Selected = true;
    }
    public void BindReport()
    {
        DataSet dt = GetData();

        DataTable DataTableLeft;
        DataTableLeft = dt.Tables[0].Copy();
        DataTableLeft.Rows.Clear();

        DataTable DataTableRight;
        DataTableRight = dt.Tables[0].Copy();
        DataTableRight.Rows.Clear();

        int count = 0;
        string s1 = "";
        string s2 = "";

        //  string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
        //for (int j = 0; j < chprint.Items.Count; j++)
        //{

        //    s1 = chprint.Items[j].Text;
        //    if (chprint.Items[j].Selected)
        //    {
        //        if (s1 != "")
        //        {
        //            ++count;
        //            foreach (DataRow MyDataRow in dt.Tables[0].Select())
        //            {
        //                MyDataRow["PPage"] = count;
        //                MyDataRow["LText"] = s1;
        //                DataTableLeft.ImportRow(MyDataRow);
        //            }
        //            s1 = "";
        //        }
        //    }

        //}


        string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');

        for (int j = 0; j < ReportType.Length; j++)
        {

            s1 = ReportType[j];
            if (s1 != "")
            {
                ++count;
                foreach (DataRow MyDataRow in dt.Tables[0].Select())
                {
                    MyDataRow["PPage"] = count;
                    MyDataRow["LText"] = s1;
                    DataTableLeft.ImportRow(MyDataRow);
                }
                s1 = "";
            }
        }


        //for (int j = 0; j < chprint.Items.Count; j++)
        //{
        //    if (chprint.Items[j].Selected == true)
        //    {
        //        if (s1 == "")
        //            s1 = chprint.Items[j].Text;
        //        else if (s2 == "")
        //            s2 = chprint.Items[j].Text;
        //    }

        //    if (s1 != "" && s2 != "")
        //    {
        //        ++count;
        //        foreach (DataRow MyDataRow in dt.Tables[0].Select())
        //        {
        //            MyDataRow["PPage"] = count;
        //            MyDataRow["ReportType"] = s1;
        //            MyDataRow["LText"] = s1;
        //            MyDataRow["RText"] = s2;
        //            DataTableLeft.ImportRow(MyDataRow);
        //            MyDataRow["ReportType"] = s2;
        //            DataTableRight.ImportRow(MyDataRow);
        //        }
        //        s1 = "";
        //        s2 = "";
        //    }
        //}

        //if (s1 != "" && s2 == "")
        //{
        //    ++count;
        //    foreach (DataRow MyDataRow in dt.Tables[0].Select())
        //    {
        //        MyDataRow["PPage"] = count;
        //        MyDataRow["ReportType"] = s1;
        //        MyDataRow["LText"] = s1;
        //        MyDataRow["RText"] = s2;
        //        DataTableLeft.ImportRow(MyDataRow);
        //        MyDataRow["ReportType"] = s2;
        //        DataTableRight.ImportRow(MyDataRow);
        //    }
        //    s1 = "";
        //    s2 = "";
        //}

        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();



        if (reportQueue.Count > 5)
            ((ReportDocument)reportQueue.Dequeue()).Close();

        try
        {
            if (Request.QueryString["ReportType"] == null && Request.QueryString["EmbReportType"] != "P")
            {
                if ((Request.QueryString["Compcode"].ToString() == "RCMAN403" || Request.QueryString["Compcode"].ToString() == "GIMAN403") && dt.Tables[3].Rows[0]["Unitinhouse"].ToString() == "True" && (dt.Tables[0].Rows[0]["Web_flag"].ToString() == "1" || dt.Tables[0].Rows[0]["Web_flag"].ToString() == "True"))
                {

                    // CrystalReportSource1.ReportDocument.Load(Server.MapPath("SampleRequest.rpt"));

                    //  

                    string CheckGSTType = "";
                    CheckGSTType = DataTableLeft.Rows[0]["CheckGSTType"].ToString();

                    if (CheckGSTType == "I")
                        CrystalReportSource1.ReportDocument.Load(Server.MapPath("Sample_Request_F_IGST.rpt"));
                    else
                        CrystalReportSource1.ReportDocument.Load(Server.MapPath("Sample_Request_F.rpt"));



                    CrystalReportSource1.ReportDocument.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                    //  CrystalReportSource1.ReportDocument.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                    //    CrystalReportSource1.ReportDocument.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


                    //CrystalReportSource1.ReportDocument.Database.Tables[0].SetDataSource(DataTableLeft);
                    //CrystalReportSource1.ReportDocument.Database.Tables[1].SetDataSource(dt.Tables[1]);
                    //CrystalReportSource1.ReportDocument.Database.Tables[2].SetDataSource(dt.Tables[2]);
                    //CrystalReportSource1.ReportDocument.Database.Tables[3].SetDataSource(dt.Tables[3]);
                    //CrystalReportSource1.ReportDocument.Database.Tables[4].SetDataSource(dt.Tables[4]);

                    //CrystalReportSource1.ReportDocument.Database.Tables["IssueChallan"].SetDataSource(DataTableLeft);

                    CrystalReportSource1.ReportDocument.Database.Tables["IssueChallan"].SetDataSource(DataTableLeft);
                    CrystalReportSource1.ReportDocument.Database.Tables["bale_detail"].SetDataSource(dt.Tables[1]);
                    CrystalReportSource1.ReportDocument.Database.Tables["company"].SetDataSource(dt.Tables[7]);
                    CrystalReportSource1.ReportDocument.Database.Tables["PTY_MT"].SetDataSource(dt.Tables[3]);
                    CrystalReportSource1.ReportDocument.Database.Tables["PREMISES"].SetDataSource(dt.Tables[4]);
                    CrystalReportSource1.ReportDocument.Database.Tables["PTY_MT_1"].SetDataSource(dt.Tables[5]);

                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[0].SetDataSource(DataTableLeft);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[7]);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[4].SetDataSource(dt.Tables[4]);
                    //    CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME_1", "Gate Copy", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());


                    CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger", "No");
                    CrystalReportSource1.ReportDocument.SetParameterValue("Comp", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("Add1", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("Add2", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("Add3", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("FacType", "W");
                    CrystalReportSource1.ReportDocument.SetParameterValue("PrintBy", "Developer");
                    CrystalReportSource1.ReportDocument.SetParameterValue("ReportPath", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("aliasprint", "N");
                    CrystalReportSource1.ReportDocument.SetParameterValue("S_ALIAS", "N");
                    CrystalReportSource1.ReportDocument.SetParameterValue("General", "G");
                    CrystalReportSource1.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
                }
                else
                {


                    //  CrystalReportSource1.ReportDocument.Load(Server.MapPath("IssueChallanFab_L.rpt"));

                    string CheckGSTType = "";
                    CheckGSTType = DataTableLeft.Rows[0]["CheckGSTType"].ToString();

                    if (CheckGSTType == "I")
                        CrystalReportSource1.ReportDocument.Load(Server.MapPath("IssueChallanFabF_IGST.rpt"));
                    else
                        CrystalReportSource1.ReportDocument.Load(Server.MapPath("IssueChallanFabF.rpt"));

                    CrystalReportSource1.ReportDocument.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                    //CrystalReportSource1.ReportDocument.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                    //  CrystalReportSource1.ReportDocument.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                    CrystalReportSource1.ReportDocument.Database.Tables[0].SetDataSource(DataTableLeft);
                    CrystalReportSource1.ReportDocument.Database.Tables[1].SetDataSource(dt.Tables[1]);
                    CrystalReportSource1.ReportDocument.Database.Tables[2].SetDataSource(dt.Tables[2]);
                    CrystalReportSource1.ReportDocument.Database.Tables[3].SetDataSource(dt.Tables[3]);
                    CrystalReportSource1.ReportDocument.Database.Tables[4].SetDataSource(dt.Tables[4]);

                    //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[0].SetDataSource(DataTableLeft);
                    //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[1].SetDataSource(dt.Tables[1]);
                    //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[2].SetDataSource(dt.Tables[2]);
                    //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[3].SetDataSource(dt.Tables[3]);
                    //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[4].SetDataSource(dt.Tables[4]);
                    //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[5].SetDataSource(dt.Tables[5]);

                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[0].SetDataSource(DataTableLeft);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[2]);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[4].SetDataSource(dt.Tables[4]);
                    //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[5].SetDataSource(dt.Tables[5]);

                    // CrystalReportSource1.ReportDocument.SetParameterValue("ChallanType", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                    // CrystalReportSource1.ReportDocument.SetParameterValue("ChallanType", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());


                    CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger", "No");
                    CrystalReportSource1.ReportDocument.SetParameterValue("Comp", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("Add1", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("Add2", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("Add3", "");
                    CrystalReportSource1.ReportDocument.SetParameterValue("FacType", "W");
                    CrystalReportSource1.ReportDocument.SetParameterValue("PrintBy", "Developer");
                    CrystalReportSource1.ReportDocument.SetParameterValue("ReportPath", "");

                    CrystalReportSource1.ReportDocument.SetParameterValue("aliasprint", "N");
                    CrystalReportSource1.ReportDocument.SetParameterValue("S_ALIAS", "N");
                    CrystalReportSource1.ReportDocument.SetParameterValue("General", "G");
                    CrystalReportSource1.ReportDocument.SetParameterValue("ChallanType", "");

                    //  if (Request.QueryString["Direct"] != null)
                    CrystalReportSource1.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

                }

            }
            else
            {

                //  CrystalReportSource1.ReportDocument.Load(Server.MapPath("IssueChallanFab_L.rpt"));

                string CheckGSTType = "";
                CheckGSTType = DataTableLeft.Rows[0]["CheckGSTType"].ToString();


                if (CheckGSTType == "I")
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("IssueChallanFabF_IGST.rpt"));
                else
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("IssueChallanFabF.rpt"));

                CrystalReportSource1.ReportDocument.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                //CrystalReportSource1.ReportDocument.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                //  CrystalReportSource1.ReportDocument.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                CrystalReportSource1.ReportDocument.Database.Tables[0].SetDataSource(DataTableLeft);
                CrystalReportSource1.ReportDocument.Database.Tables[1].SetDataSource(dt.Tables[1]);
                CrystalReportSource1.ReportDocument.Database.Tables[2].SetDataSource(dt.Tables[2]);
                CrystalReportSource1.ReportDocument.Database.Tables[3].SetDataSource(dt.Tables[3]);
                CrystalReportSource1.ReportDocument.Database.Tables[4].SetDataSource(dt.Tables[4]);

                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[0].SetDataSource(DataTableLeft);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[1].SetDataSource(dt.Tables[1]);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[2].SetDataSource(dt.Tables[2]);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[3].SetDataSource(dt.Tables[3]);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[4].SetDataSource(dt.Tables[4]);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[5].SetDataSource(dt.Tables[5]);

                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[0].SetDataSource(DataTableLeft);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[2]);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[4].SetDataSource(dt.Tables[4]);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[5].SetDataSource(dt.Tables[5]);

                // CrystalReportSource1.ReportDocument.SetParameterValue("ChallanType", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                // CrystalReportSource1.ReportDocument.SetParameterValue("ChallanType", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());


                CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME", "");
                CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger", "No");
                CrystalReportSource1.ReportDocument.SetParameterValue("Comp", "");
                CrystalReportSource1.ReportDocument.SetParameterValue("Add1", "");
                CrystalReportSource1.ReportDocument.SetParameterValue("Add2", "");
                CrystalReportSource1.ReportDocument.SetParameterValue("Add3", "");
                CrystalReportSource1.ReportDocument.SetParameterValue("FacType", "W");
                CrystalReportSource1.ReportDocument.SetParameterValue("PrintBy", "Developer");
                CrystalReportSource1.ReportDocument.SetParameterValue("ReportPath", "");

                CrystalReportSource1.ReportDocument.SetParameterValue("aliasprint", "N");
                CrystalReportSource1.ReportDocument.SetParameterValue("S_ALIAS", "N");
                CrystalReportSource1.ReportDocument.SetParameterValue("General", "G");
                CrystalReportSource1.ReportDocument.SetParameterValue("ChallanType", "Emb");

                CrystalReportSource1.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

                //CrystalReportSource1.ReportDocument.Load(Server.MapPath("IssueChallanFab_L.rpt"));

                //CrystalReportSource1.ReportDocument.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                //CrystalReportSource1.ReportDocument.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                //CrystalReportSource1.ReportDocument.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                //CrystalReportSource1.ReportDocument.Database.Tables[0].SetDataSource(DataTableLeft);
                //CrystalReportSource1.ReportDocument.Database.Tables[1].SetDataSource(dt.Tables[1]);
                //CrystalReportSource1.ReportDocument.Database.Tables[2].SetDataSource(dt.Tables[2]);
                //CrystalReportSource1.ReportDocument.Database.Tables[3].SetDataSource(dt.Tables[3]);
                //CrystalReportSource1.ReportDocument.Database.Tables[4].SetDataSource(dt.Tables[4]);

                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[0].SetDataSource(DataTableLeft);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[1].SetDataSource(dt.Tables[1]);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[2].SetDataSource(dt.Tables[2]);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[3].SetDataSource(dt.Tables[3]);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[4].SetDataSource(dt.Tables[4]);
                //CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[5].SetDataSource(dt.Tables[5]);

                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[0].SetDataSource(DataTableLeft);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[2]);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[4].SetDataSource(dt.Tables[4]);
                //CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[5].SetDataSource(dt.Tables[5]);

                //CrystalReportSource1.ReportDocument.SetParameterValue("ChallanType", "EMB", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("ChallanType", "EMB", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());

                //CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME", "Gate Copy");
                //CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME1", "Store Copy");


                //CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME_1", "Gate Copy", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger_1", "No", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("Comp_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("Add1_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("Add2_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("Add3_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("FacType_1", "W", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("aliasprint_1", "N", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("S_ALIAS_1", "N", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("General", "G", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());

                //CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME_2", "Store Copy", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger_2", "No", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("Comp_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("Add1_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("Add2_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("Add3_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("FacType_2", "W", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("aliasprint_2", "N", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("S_ALIAS_2", "N", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
                //CrystalReportSource1.ReportDocument.SetParameterValue("General_1", "G", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            }

            General.CreateReportLog(CrystalReportSource1.ReportDocument.FileName);
        }
        catch { }
        finally
        {
            reportQueue.Enqueue(CrystalReportSource1.ReportDocument);
            CrystalReportSource1.ReportDocument.Close();
            CrystalReportSource1.ReportDocument.Dispose();
        }
       

    }
}