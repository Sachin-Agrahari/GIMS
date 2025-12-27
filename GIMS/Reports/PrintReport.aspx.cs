//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_PrintReport : System.Web.UI.Page
{
    // ReportDocument TPTDoc = new ReportDocument();
    CommanClass Common = new CommanClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LoginName"] == null)
        {
            HttpCookie LoginName = Request.Cookies["LoginName"];
            HttpCookie Password = Request.Cookies["Password"];
            HttpCookie CompCode = Request.Cookies["CompCode"];
            // Common.CreateSession("GG239", "Developer", "123");

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired');", true);
            return;
        }

        if (!IsPostBack)
        {
            if (Request.QueryString["ReportType"] == null || Request.QueryString["ReportType"].ToString() == "" || Request.QueryString["ReportType"].ToString() == "P")
                BindCheckList();
            else
            {
                RBPortrait.Checked = false;
                RBPortrait.Visible = false;
                RBLandscape.Visible = false;
            }
        }
        CheckMessage();
    }

    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {
        //    if (TPTDoc != null)
        //    {
        //        TPTDoc.Close();
        //        TPTDoc.Dispose();
        //    }
    }
    protected void Page_Unload(object sender, EventArgs e)
    {
        //if (TPTDoc != null)
        //{
        //    TPTDoc.Close();
        //    TPTDoc.Dispose();
        //}
    }

    protected void chprint_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckMessage();
    }

    public void BindCheckList()
    {
        int Option = 0;
        if (Request.QueryString["Option"] != null)
        {
            if (Request.QueryString["Option"] == "1")
                tblOption.Visible = true;

            if (Request.QueryString["Option"] == "0")
            {
                Option = 1;
                tblOption.Visible = false;
            }

        }

        if (Request.QueryString["ReportName"].ToString() == "Production")
        {
            string str = "Select top 1 Party_Copy,PoprocessType from Production  where Ch_Ord_No in (Select item from dbo.split('" + Request.QueryString["ChallanNo"].ToString() + "',',')) ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][1] == "2")
                {
                    chprint.Items.Add(new ListItem("Cutting Copy", "0"));
                    chprint.Items.Add(new ListItem("EDP Copy", "3"));
                    chprint.Items.Add(new ListItem("Merchant Copy", "5"));
                    chprint.Items.Add(new ListItem("Fab Store Copy", "4"));
                    chprint.Items.Add(new ListItem("Accounts Copy", "7"));
                    chprint.Items.Add(new ListItem("Prod. Store Copy", "11"));
                }

                if (dt.Rows[0][1] != "29" && dt.Rows[0][1] != "615")
                {
                    chprint.Items.Add(new ListItem("AccStore", "6"));
                    if (dt.Rows[0][0] == "N")
                        chprint.Items.Add(new ListItem("Party Copy", "1"));
                }
                chprint.Items.Add(new ListItem("Record Copy", "2"));
                chprint.Items.Add(new ListItem("Gate Copy", "8"));
                chprint.Items.Add(new ListItem("Gate Copy(In)", "9"));
                chprint.Items.Add(new ListItem("Gate Copy(Out)", "10"));

                chprint.Items.FindByValue("2").Selected = true;
            }
        }
        else
        {
            string ReportName = "SAMPLE", PrintFor = "";
            if (Request.QueryString["ReportName"] != null)
                ReportName = Request.QueryString["ReportName"].ToString();

            if (ReportName == "Fabric" || ReportName == "FabricIssue")
                PrintFor = "Issue_FAb";

            if (ReportName == "Accessory")
                PrintFor = "Issue_Acc";

            if (ReportName == "SAMPLE")
                PrintFor = "SAMPLE_CHALLAN";

            if (ReportName == "ReqFab")
                PrintFor = "Req_Fab";
            if (ReportName == "ReqAcc")
                PrintFor = "Req_Acc";
            if (ReportName == "PO_Fab")
                PrintFor = "PO_Fab";
            if (ReportName == "PO_Acc")
                PrintFor = "PO_Acc";

            if (ReportName == "ISSUECHALLANACC")
                PrintFor = "Issue_Acc";

            if (ReportName == "SAMPLE_RECEIVE")
                PrintFor = "SAMPLE_RECEIVE";

            string str = "Select * From Print_Type Where Print_For = '" + PrintFor + "' And Isnull(CompCode,'') = '' and isnull(Active,0) = 1 Order by Top_Down";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                chprint.Items.Add(new ListItem(row["Print_Type"].ToString(), row["Top_Down"].ToString()));
                if (row["Sel"].ToString() == "1" && Option == 0)
                    chprint.Items.FindByValue(row["Top_Down"].ToString()).Selected = true;

                if (Option == 1 && row["Sel"].ToString() == "1")
                    chprint.Items.FindByValue(row["Top_Down"].ToString()).Selected = true;
            }

        }

        if (Request.QueryString["Portrait"] != null)
        {
            if (Request.QueryString["Portrait"].ToString() == "1")
            {
                RBPortrait.Checked = true;
                RBPortrait.Visible = false;
                RBLandscape.Visible = false;
            }

            if (Request.QueryString["Portrait"].ToString() != "1")
            {
                RBLandscape.Checked = true;
                RBPortrait.Visible = false;
                RBLandscape.Visible = false;
            }
        }
        else
        {
            RBPortrait.Visible = false;
            RBLandscape.Visible = false;
        }

        if (Request.QueryString["Landscape"] != null)
        {
            RBPortrait.Visible = true;
            RBLandscape.Visible = true;
        }



    }

    public void CheckMessage()
    {
        string ChallanNo = "";
        if (Request.QueryString["ChallanNo"] != null)
            ChallanNo = Request.QueryString["ChallanNo"].ToString();

        string PrintType = "";
        if (Request.QueryString["ReportName"] != null)
        {
            for (int j = 0; j < chprint.Items.Count; j++)
            {
                if (chprint.Items[j].Selected == true)
                {
                    string str = " Select * from Print_Type where ReportName = '" + Request.QueryString["ReportName"].ToString() + "' and Print_Type = '" + chprint.Items[j].Text + "' and  isnull(EditLock,0) = 1  ";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        PrintType += row["Print_Type"] + ",";
                    }
                }
            }
            if (PrintType != "" && !ChallanNo.Contains("SP"))
            {
                DvReport.Visible = true;
                iframe.Visible = false;
                lb_Rt.Text = "BOM WILL BE LOCKED ONE " + PrintType + " PRINT ";
            }
            else
            {
                DvReport.Visible = false;
                iframe.Visible = true;
                BindReport(0);
            }

        }
    }

    public void BindReport(int block)
    {
        string ReportType = "", EmbReportType = "";

        if (Request.QueryString["EmbReportType"] != null)
            EmbReportType = Request.QueryString["EmbReportType"].ToString();

        if (Request.QueryString["ReportType"] == null || Request.QueryString["ReportType"].ToString() == "" || Request.QueryString["ReportType"].ToString() == "P")
        {
            for (int j = 0; j < chprint.Items.Count; j++)
            {
                if (chprint.Items[j].Selected == true)
                {
                    ReportType += chprint.Items[j].Text + ",";
                }
            }
        }
        else
        {
            ReportType = Request.QueryString["ReportType"].ToString();
        }



        //if (ReportType == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('record ');", true);
        //    return;
        //}


        string ReportName = "SampleChallan";
        if (Request.QueryString["ReportName"] != null)
            ReportName = Request.QueryString["ReportName"].ToString();

        Session["ReportType"] = ReportType;
        if (Request.QueryString["PrintCopy"] != null)
        {
            ReportType = Request.QueryString["PrintCopy"].ToString();
        }

        if (ReportType != "" || ReportName == "ReqProcessFlow" || ReportName == "GRN" || ReportName == "BOReport" || ReportName == "FabricIssue" || ReportName == "MRCA")
        {
            string KeyNo = "", WithoutRemarkPrint = "0" ;
            string ChallanNo = "";
            string Compcode = "";

            if (Request.QueryString["WithoutRemarkPrint"] != null)
                WithoutRemarkPrint = Request.QueryString["WithoutRemarkPrint"].ToString();

            if (Request.QueryString["KeyNo"] != null)
                KeyNo = Request.QueryString["KeyNo"].ToString();


            if (Request.QueryString["ChallanNo"] != null)
            {
                ChallanNo = Request.QueryString["ChallanNo"].ToString();
                Compcode = Request.QueryString["Compcode"].ToString();
             }

            string PrintMode = "L";
            if (RBPortrait.Checked == true)
                PrintMode = "F";

            if (ReportName == "FabricIssue")
            {
                iframe.Attributes.Add("src", "/Reports/IssueChallan.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&EmbReportType=" + EmbReportType + "&PrintCopy=" + ReportType + "&MatType=F&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "");
                //iframe.Attributes.Add("src", "/Reports/IssueChallan.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&ReportType=" + ActReportType + "&MatType=F&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "");
            }

            if (ReportName == "SAMPLE")
                iframe.Attributes.Add("src", "/Reports/SampleChallan.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&ReportType=" + ReportType + "");

            if (ReportName == "Accessory")
            {
                //iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "");

                if (Request.QueryString["RepMode"] != null)
                {
                    PrintMode = Request.QueryString["RepMode"].ToString();
                }

                string PreviewType = "0";

                if (Request.QueryString["Preview"] != null)
                {
                    PreviewType = Request.QueryString["Preview"].ToString();
                }
                string strURL = "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "";
                strURL += "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "";
                strURL += "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "";
                strURL += "&PreviewType=" + PreviewType + "";

                iframe.Attributes.Add("src", strURL);

            }
            if (ReportName == "Production")
            {
                iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "");
            }
            if (ReportName == "Fabric")
            {
                if (Request.QueryString["RepMode"] != null)
                {
                    PrintMode = Request.QueryString["RepMode"].ToString();
                }

                string PreviewType = "0";
                string strURL = "", IssueType = "";
                if (Request.QueryString["Preview"] != null)
                {
                    PreviewType = Request.QueryString["Preview"].ToString();

                    if (Request.QueryString["Preview"] != null)
                        IssueType = Request.QueryString["IssueType"].ToString();

                    strURL = "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "";
                    strURL += "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "";
                    strURL += "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "";
                    strURL += "&PreviewType=" + PreviewType + "&IssueType=" + IssueType + "";
                    iframe.Attributes.Add("src", strURL);

                }
                else
                {
                    strURL = "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "";
                    strURL += "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "";
                    iframe.Attributes.Add("src", strURL);
                }



            }
            if (ReportName == "ReqFab")
            {
                iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "&RepType=" + Request.QueryString["RepType"].ToString() + "&block=" + block + "");
            }

            if (ReportName == "ReqAcc")
            {
                iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "&RepType=" + Request.QueryString["RepType"].ToString() + "&block=" + block + "");
            }
            if (ReportName == "ReqProcessFlow")
            {
                iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "&RepType=" + Request.QueryString["RepType"].ToString() + "");
            }

            if (ReportName == "PO_Fab")
            {
                iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "&RepType=" + Request.QueryString["RepType"].ToString() + "&PreviewType=" + Request.QueryString["PreviewType"].ToString() + "&POType=" + Request.QueryString["POType"].ToString() + "&WithoutRemarkPrint=" + WithoutRemarkPrint + "");
            }

            if (ReportName == "PO_Acc")
            {
                iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "&RepType=" + Request.QueryString["RepType"].ToString() + "&PreviewType=" + Request.QueryString["PreviewType"].ToString() + "&POType=" + Request.QueryString["POType"].ToString() + "");
            }

            if (ReportName == "SAMPLE_RECEIVE")
            {
                iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&InvNo=" + Request.QueryString["InvNo"].ToString() + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=" + ReportName + "&RepType=" + Request.QueryString["RepType"].ToString() + "");
            }

            if (ReportName == "GRN")
            {
                var Locaton = Request.QueryString["Locaton"].ToString();
                if (Request.QueryString["MatType"].ToString() == "F")
                    iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?GRN_NO=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=GRN_FAB&RepType=0&Locaton=" + Locaton + "");
                else
                    iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?GRN_NO=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=GRN_ACC&RepType=0&Locaton=" + Locaton + "");
            }

            if (ReportName == "GRNREPORT")
            {
                var Locaton = Request.QueryString["Locaton"].ToString();
                var RepMode = Request.QueryString["RepMode"].ToString();
                var Preview = Request.QueryString["Preview"].ToString();

                if (Request.QueryString["MatType"].ToString() == "F")
                    iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?GRN_NO=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=GRN_FABNew&RepType=0&Locaton=" + Locaton + "&RepMode=" + RepMode + "&Preview=" + Preview + "");
                else
                    iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?GRN_NO=" + ChallanNo + "&Compcode=" + Compcode + "&PrintCopy=" + ReportType + "&PrintMode=" + PrintMode + "&ReportName=GRN_ACCNew&RepType=0&Locaton=" + Locaton + "&RepMode=" + RepMode + "&Preview=" + Preview + "");
            }

            if (ReportName == "BuyerOrder")
            {
                iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?KeyNo=" + KeyNo + "&ReportName=" + ReportName + "");
            }

            if (ReportName == "BOReport")
            {
                var pageReportType = Request.QueryString["ReportType"].ToString();
                var ReportGroup = Request.QueryString["ReportGroup"].ToString();
                var Premises = Request.QueryString["Premises"].ToString();
                var BuyerIds = Request.QueryString["BuyerIds"].ToString();
                var Fromdate = Request.QueryString["Fromdate"].ToString();
                var ToDate = Request.QueryString["ToDate"].ToString();
                var Status = Request.QueryString["Status"].ToString();
                var Segment = Request.QueryString["SegmentText"].ToString();
                var Brand = Request.QueryString["Brand"].ToString();
                var Division = Request.QueryString["Division"].ToString();
                var SMerchandiser = Request.QueryString["SMerchandiser"].ToString();
                var ProdMerchandiser = Request.QueryString["ProdMerchandiser"].ToString();
                var GroupDate = Request.QueryString["GroupDate"].ToString();
                var DataGroupBy = Request.QueryString["DataGroupBy"].ToString();
                var WithData = Request.QueryString["WithData"].ToString();
                var ReportTypeSelecor = Request.QueryString["ReportTypeSelecor"].ToString();
                var DelDateType = Request.QueryString["DelDateType"].ToString();
                var Season = Request.QueryString["Season"].ToString();
                var QC_Qty = Request.QueryString["QC_Qty"].ToString();


                var URl = "/Reports/ReportGetData.aspx?ReportType=" + pageReportType + "&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
                URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + Segment + "";
                URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "";
                URl += "&GroupDate=" + GroupDate + "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "";
                URl += "&DelDateType=" + DelDateType + "&Season=" + Season + "&QC_Qty=" + QC_Qty + "";

                iframe.Attributes.Add("src", URl);
                //  iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?KeyNo=" + KeyNo + "&ReportName=" + ReportName + "");
            }

            if (ReportName == "ISSUECHALLANACC")
            {
                var URL = "/Reports/ReportGetData.aspx?ChallanNo=" + ChallanNo + "&MatType=A&Compcode=" + Compcode
                    + "&ReportName=ISSUECHALLANACC&Option=1&RepType=F&PrintCopy=" + ReportType + "";
                iframe.Attributes.Add("src", URL);
            }

            if (ReportName == "MRCA")
            {
                var Key_Number = Request.QueryString["Key_Number"].ToString();
                var StyleNo = Request.QueryString["StyleNo"].ToString();
                Compcode = Request.QueryString["Compcode"].ToString();
                var Descr = Request.QueryString["Descr"].ToString();
                var Buyer = Request.QueryString["Buyer"].ToString();
                var ShippedQty = Request.QueryString["ShippedQty"].ToString();
                var BoQty = Request.QueryString["BoQty"].ToString();
                var Status = Request.QueryString["Status"].ToString();
                var MatType = Request.QueryString["MatType"].ToString();

                var URL = "/Reports/ReportGetData.aspx?Key_Number=" + Key_Number + "&StyleNo=" + StyleNo + "&Compcode=" + Compcode + "&ReportName=MRCA&Option=1&RepType=F&PrintCopy=" + ReportType + "&Descr=" + Descr + "&Buyer=" + Uri.EscapeDataString(Buyer) + "&ShippedQty=" + ShippedQty + "&BoQty=" + BoQty + "&Status=" + Status + "&MatType=" + MatType + "";

                iframe.Attributes.Add("src", URL);
            }
        }
    }

    protected void BtnConfirm_Click(object sender, EventArgs e)
    {
        DvReport.Visible = false;
        iframe.Visible = true;
        BindReport(1);
    }
    protected void BtnView_Click(object sender, EventArgs e)
    {
        CheckMessage();
    }
}