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
using Telerik.Web.UI;
//using ServiceReference1;

public partial class TandAapproval_Controls_PO_Status : System.Web.UI.UserControl
{
    string Key = string.Empty, MatID = string.Empty, ColorId = string.Empty, PrintID = string.Empty, QualityId = string.Empty, Process = string.Empty;
    protected static string retCompcode = "";
    GGWebService CompDet = new GGWebService();
    public Globle GBmethod = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // string PONo = "PL11-60674";
            try
            {
                //if (Session["CookieConnection"] != null)
                //{
                //    DataTable Dt = new DataTable();
                //    Dt = CompDet.GetCompName(Session["CookieConnection"].ToString());
                //    LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
                //    LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();
                //}


            }
            catch { }

        }
    }

    public void BindGrid(string Key, string MatID, string ColorId, string PrintID, string QualityId, string Units, string Process, string PoNo, string Style_Fab_ID)
    {
        string str_CompCode = string.Empty;
        //if (PoNo == "0" || PoNo == "")
        //{
        //    str_CompCode = "select CompCode from EXPORT_ORDER where KEY_NUMBER='" + Key.Trim() + "'";

        //}
        //else
        //{
        //    str_CompCode = "Select top 1 CompCode from po_fab where po_no='" + PoNo.Trim() + "'";
        //}
        //retCompcode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_CompCode).ToString();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[11];


            paramsToStore[0] = new SqlParameter("@Key", SqlDbType.NVarChar);
            paramsToStore[0].Size = 1000;
            if (Key != "")
                paramsToStore[0].Value = Key;
            paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
            paramsToStore[1].Value = MatID;

            paramsToStore[2] = new SqlParameter("@ColorId", SqlDbType.Int);
            paramsToStore[2].Value = ColorId;

            paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
            paramsToStore[3].Value = PrintID;

            paramsToStore[4] = new SqlParameter("@QualityId", SqlDbType.Int);
            paramsToStore[4].Value = QualityId;

            paramsToStore[5] = new SqlParameter("@Units", SqlDbType.NVarChar);
            paramsToStore[5].Size = 10;
            paramsToStore[5].Value = Units;

            paramsToStore[6] = new SqlParameter("@Process", SqlDbType.NVarChar);
            paramsToStore[6].Size = 50;
            paramsToStore[6].Value = Process;

            paramsToStore[7] = new SqlParameter("@PO_No", SqlDbType.NVarChar);
            paramsToStore[7].Value = (PoNo == "0" ? "" : PoNo);

            paramsToStore[8] = new SqlParameter("@Vendor", SqlDbType.NVarChar);
            paramsToStore[8].Value = 0;

            paramsToStore[9] = new SqlParameter("@Grey", SqlDbType.NVarChar);
            if (Request.QueryString["Grey"] == null)
                paramsToStore[9].Value = 0;
            else
                paramsToStore[9].Value = 1;

            paramsToStore[10] = new SqlParameter("@Style_Fab_ID", SqlDbType.NVarChar);
            paramsToStore[10].Value = Style_Fab_ID;

            DataSet dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                , "sp_Fab_Po_StatusRep", paramsToStore);

            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            RdGridPO_Status.DataSource = dt.Tables[0];
            RdGridPO_Status.DataBind();


            if (dt.Tables.Count > 0)
            {
                int CntKey = Key.Split(',').Length;
                if (CntKey == 1)
                {

                    string StrBoQty = "";
                    StrBoQty = " <table style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; ' > <tr> <td><b> Bo Qty : " + SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
                       , " Select OrderQty from OrderCalcQty where KEY_NUMBER = '" + Key + "'").ToString();


                    string str = StrBoQty + " </b> </td><td></td><td> <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 800px; '> ";
                    str += "<tr> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Fabric </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;' > Units </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 80px;' > Ordered Qty </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > Value </td> ";
                    str += "</tr> ";
                    decimal Amount = 0;
                    foreach (DataRow row in dt.Tables[1].Rows)
                    {
                        str += "<tr> ";
                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  " + row["Fabric"].ToString() + "  </td>";
                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'> " + row["UNITS"].ToString() + "  </td>";
                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + row["ordered_qty"].ToString() + " </td>";
                        Amount = Convert.ToDecimal(row["Amount"].ToString() == "" ? "0" : row["Amount"].ToString());
                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right'> " + Amount.ToString("####") + " </td>";
                        str += "</tr> ";
                    }
                    str += "</table> </td> </tr> </table> ";
                    ltrSummary.Text = str;
                }
            }

            if (PoNo == "0" || PoNo == "")
            {
                LblStyleHead.Visible = true;
                LblKeyHead.Visible = true;
                LblKey.Visible = true;
                LblStyle.Visible = true;

                LblKey.Text = dt.Tables[0].Rows[0]["Key_Number"].ToString();
                LblStyle.Text = dt.Tables[0].Rows[0]["StyleNo"].ToString();
            }
            else
            {
                LblStyleHead.Visible = false;
                LblKeyHead.Visible = false;
                LblKey.Visible = false;
                LblStyle.Visible = false;
            }
            //ViewState["CompCode"] = retCompcode;
            //DataTable Dt = CompDet.GetCompName(retCompcode);
            //LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
            //LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();

            if (dt.Tables[0].Rows.Count == 0)
                RdGridPO_Status.ShowFooter = false;
            else
                RdGridPO_Status.ShowFooter = true;

        }
        catch
        {
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Insert();
    }

    public void Insert()
    {
        int RetVal = 0;
        try
        {


            for (int i = 0; i < RdGridPO_Status.Items.Count; i++)
            {
                try
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("Sp_UpdatePo_Status", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    if (((TextBox)RdGridPO_Status.Items[i].FindControl("TxtRemark")).Text != "")
                    {
                        cmd.Parameters.AddWithValue("@PoNo", ((Label)RdGridPO_Status.Items[i].FindControl("LblONo")).Text);
                        cmd.Parameters.AddWithValue("@Remark", ((TextBox)RdGridPO_Status.Items[i].FindControl("TxtRemark")).Text);
                        RetVal = cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                catch
                {
                }

            }
            if (RetVal != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record Submitted successfully...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);
            }
        }
        catch { }

    }

    decimal SumOrderQty = 0, SumOrderRec = 0, CheckBal = 0, SumDebit = 0, SumGreyIssue = 0;

    protected void RdGridPO_Status_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {
            Label LblOrderQty = (Label)e.Item.FindControl("LblOrderQty");
            LinkButton LblOrdeRec = (LinkButton)e.Item.FindControl("LblOrdeRec");
            Label LblOrderBal = (Label)e.Item.FindControl("LblOrderBal");
            HiddenField HDebit = (HiddenField)e.Item.FindControl("HDebit");
            Label lbl_Srinkage = (Label)e.Item.FindControl("lbl_Srinkage");
            Label lbl_Rate = (Label)e.Item.FindControl("lbl_Rate");
            LinkButton LblGreyIssueQty = (LinkButton)e.Item.FindControl("LblGreyIssueQty");
            LinkButton LblPONo = (LinkButton)e.Item.FindControl("LblPONo");
            Label LblProcess = (Label)e.Item.FindControl("LblProcess");


            HiddenField HcolorID = (HiddenField)e.Item.FindControl("HcolorID");
            HiddenField HPrinTID = (HiddenField)e.Item.FindControl("HPrinTID");
            HiddenField HQualityId = (HiddenField)e.Item.FindControl("HQualityId");
            HiddenField HFabID = (HiddenField)e.Item.FindControl("HFabID");
            HiddenField HKey_Number = (HiddenField)e.Item.FindControl("HKey_Number");


            MatID = HFabID.Value;
            ColorId = HcolorID.Value;
            PrintID = HPrinTID.Value;
            QualityId = HQualityId.Value;

            //if (Request.QueryString["MatId"] != null)
            //    MatID = Request.QueryString["MatId"];
            //else
            //    MatID = "0";
            //if (Request.QueryString["Colorid"] != null)
            //    ColorId = Request.QueryString["Colorid"];
            //else
            //    ColorId = "0";
            //if (Request.QueryString["Print"] != null)
            //    PrintID = Request.QueryString["Print"];
            //else
            //    PrintID = "0";
            //if (Request.QueryString["Quality"] != null)
            //    QualityId = Request.QueryString["Quality"];
            //else
            //    QualityId = "0";

            string str = "Select '<tr><td style=''width:180px''>' + Convert(varchar(15),Del_Date,106) + '</td><td style=''width:20px''>' + cast(QTY as varchar(8)) + '</td></tr>' as FabFlowTbl    from Grn_Fab_Flow ";
            str += "where Po_No='" + LblPONo.Text + "' and Key_number='" + HKey_Number.Value + "' and isnull(Fabric,0)=" + MatID + " and isnull([Print],0)=" + PrintID + " and isnull(Colour,0)=" + ColorId + " and isnull(Quality,0)=" + QualityId + " ";
            str += "and Ltrim(Rtrim(CASE WHEN isnull(Process,'')='' THEN PROCESSWF ELSE PROCESS END)) ='" + LblProcess.Text + "' ORder By Del_Date";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            string StrTable = string.Empty;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                StrTable += dt.Rows[i]["FabFlowTbl"].ToString();

            }
            Label lbl_FabFlow = (Label)e.Item.FindControl("lbl_FabFlow");

            lbl_FabFlow.Text = "<Table width=110px>" + StrTable + "</Table>";

            try
            {
                SumGreyIssue += Convert.ToDecimal(LblGreyIssueQty.Text);
            }
            catch { }
            if (lbl_Rate.Text.Trim().ToUpper() == "@1".Trim().ToUpper())
            {
                lbl_Rate.Font.Bold = true;
                lbl_Rate.ForeColor = System.Drawing.Color.DarkViolet;
            }

            if (LblOrderQty.Text != "")
                SumOrderQty += Convert.ToDecimal(LblOrderQty.Text);
            if (LblOrdeRec.Text != "")
                SumOrderRec += Convert.ToDecimal(LblOrdeRec.Text);
            if (LblOrderBal.Text != "")
            {
                if (Convert.ToDecimal(LblOrderBal.Text) < 0)
                {
                    // LblOrderBal.Text = ("+") + LblOrderBal.Text.TrimStart('-');
                }
                else
                {
                    CheckBal += Convert.ToDecimal(LblOrderBal.Text);
                }
            }
            if (HDebit.Value != "")
                SumDebit += Convert.ToDecimal(HDebit.Value);

            if (lbl_Srinkage.Text != "")
            {
                lbl_Srinkage.Text = lbl_Srinkage.Text + "%";
            }


        }
        if (e.Item.ItemType == GridItemType.Footer)
        {
            Label LblOrderTot = (Label)e.Item.FindControl("LblOrderTot");
            Label LblRecievedTot = (Label)e.Item.FindControl("LblRecievedTot");
            Label LblTotBal = (Label)e.Item.FindControl("LblTotBal");
            Label LblExcessRecTot = (Label)e.Item.FindControl("LblExcessRecTot");
            Label LblDebit = (Label)e.Item.FindControl("LblDebit");
            Label LblTotGreyIssye = (Label)e.Item.FindControl("LblTotGreyIssye");

            LblTotGreyIssye.Text = SumGreyIssue.ToString();

            //   LblDebit.Text = SumDebit.ToString();

            LblOrderTot.Text = SumOrderQty.ToString();
            LblRecievedTot.Text = SumOrderRec.ToString();
            if (CheckBal > 0)
            {
                LblTotBal.Text = CheckBal.ToString();
            }
            else
            {
                LblTotBal.Text = "0";
            }


            // LblExcessRecTot.Text = Convert.ToString((SumOrderRec - SumOrderQty) + Convert.ToDecimal(LblTotBal.Text));
        }
    }

    protected void RdGridPO_Status_ItemCommand(object source, GridCommandEventArgs e)
    {

        string Key = string.Empty, MatID = string.Empty, ColorId = string.Empty, PrintID = string.Empty, QualityId = string.Empty;




        LinkButton LblPONo = (LinkButton)e.Item.FindControl("LblPONo");
        HiddenField HcolorID = (HiddenField)e.Item.FindControl("HcolorID");
        HiddenField HPrinTID = (HiddenField)e.Item.FindControl("HPrinTID");
        HiddenField HQualityId = (HiddenField)e.Item.FindControl("HQualityId");
        HiddenField HFabID = (HiddenField)e.Item.FindControl("HFabID");
        HiddenField HKey_Number = (HiddenField)e.Item.FindControl("HKey_Number");
        Label LblProcess = (Label)e.Item.FindControl("LblProcess");

        LinkButton LblReorderQty = (LinkButton)e.Item.FindControl("LblReorderQty");
        LinkButton LblOrdeRec = (LinkButton)e.Item.FindControl("LblOrdeRec");
        LinkButton LblReRecQty = (LinkButton)e.Item.FindControl("LblReRecQty");
        LinkButton LblGreyIssueQty = (LinkButton)e.Item.FindControl("LblGreyIssueQty");

        Label LblOrderQty = (Label)e.Item.FindControl("LblOrderQty");

        HiddenField Hcompcode = (HiddenField)e.Item.FindControl("Hcompcode");

        MatID = HFabID.Value;
        ColorId = HcolorID.Value;
        PrintID = HPrinTID.Value;
        QualityId = HQualityId.Value;


        //if (e.CommandName == "LblOrdeRec")
        //{
        //    string url = "../RecievedPopup.aspx?PoNo=" + LblPONo.Text + "&MatId=" + MatID + " &Colorid=" + ColorId + "&Print=" + PrintID + "&Qty=" + QualityId + "&Key_Number=" + Request.QueryString["KeyNumber"] + "&Type=1&StyleNo=" + LblStyle.Text + "&MatType=F";
        //    string s = "window.open('" + url + "', 'RecievedPopup1', 'width=700,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        //}

        if (e.CommandName == "LblGreyIssuDate")
        {
            string url = "../TandAapproval/PO_Details.aspx?PoNo=" + LblPONo.Text + "&MatId=" + MatID + " &Colorid=" + ColorId + "&Print=" + PrintID + "&QualityId=" + QualityId + "&Key_Number=" + HKey_Number.Value + "&CompCode=" + Hcompcode.Value + "&Type=2&StyleNo=" + LblStyle.Text + " &MatType=F&Process=" + LblProcess.Text + "&OrdQty=" + LblOrderQty.Text + "";
            //string url = "../TandAapproval/RecievedPopup.aspx?PoNo=" + LblPONo.Text + "&MatId=" + MatID + " &Colorid=" + ColorId + "&Print=" + PrintID + "&QualityId=" + QualityId + "&Key_Number=" + Request.QueryString["KeyNumber"] + "&CompCode=" + ViewState["CompCode"].ToString() + "&Type=1&StyleNo=" + LblStyle.Text + "&MatType=F&Process=" + LblProcess.Text + " ";
            string s = "window.open('" + url + "', 'IssuePOpupGrey', 'width=12000,height=700,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

        if (e.CommandName == "LblOrdeRec")
        {
            string url = "../TandAapproval/PO_Details.aspx?PoNo=" + LblPONo.Text + "&MatId=" + MatID + " &Colorid=" + ColorId + "&Print=" + PrintID + "&QualityId=" + QualityId + "&Key_Number=" + HKey_Number.Value + "&CompCode=" + Hcompcode.Value + "&Type=1&StyleNo=" + LblStyle.Text + " &MatType=F&Process=" + LblProcess.Text + "&OrdQty=" + LblOrderQty.Text + "";
            string s = "window.open('" + url + "', 'IssuePOpupordrec', 'width=12000,height=750,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

        if (e.CommandName == "Reprocess")
        {
            string url = "../TandAapproval/PO_Details.aspx?PoNo=" + LblPONo.Text + "&MatId=" + MatID + " &Colorid=" + ColorId + "&Print=" + PrintID + "&QualityId=" + QualityId + "&Key_Number=" + HKey_Number.Value + "&CompCode=" + Hcompcode.Value + "&Type=3&StyleNo=" + LblStyle.Text + " &MatType=F&Process=" + LblProcess.Text + "&OrdQty=" + LblOrderQty.Text + "";
            string s = "window.open('" + url + "', 'IssuePOpupreprocess', 'width=12000,height=750,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

        if (e.CommandName == "ReprocIssue")
        {
            string url = "../TandAapproval/PO_Details.aspx?PoNo=" + LblPONo.Text + "&MatId=" + MatID + " &Colorid=" + ColorId + "&Print=" + PrintID + "&QualityId=" + QualityId + "&Key_Number=" + HKey_Number.Value + "&CompCode=" + Hcompcode.Value + "&Type=4&StyleNo=" + LblStyle.Text + " &MatType=F&Process=" + LblProcess.Text + "&OrdQty=" + LblOrderQty.Text + "";
            string s = "window.open('" + url + "', 'IssuePOpupproceissue', 'width=12000,height=750,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }


        if (e.CommandName.Trim().ToUpper() == "Issue_RecBoth".Trim().ToUpper())
        {
            // string url = "/Reports/PrintReport.aspx?ChallanNo=" + LblPONo.Text + "&MatType=P&Compcode=" + Hcompcode.Value + "&ReportName=PO_Fab&Option=0&RepType=F";

            //  string url = "../TandAapproval/PO_Details.aspx?PoNo=" + LblPONo.Text + "&MatId=" + MatID + " &Colorid=" + ColorId + "&Print=" + PrintID + "&QualityId=" + QualityId + "&Key_Number=" + HKey_Number.Value + "&CompCode=" + Hcompcode.Value + "&Type=5&StyleNo=" + LblStyle.Text + " &MatType=F&Process=" + LblProcess.Text + "&OrdQty=" + LblOrderQty.Text + "";

            string url = "/Reports/PrintReport.aspx?ChallanNo=" + LblPONo.Text + "&MatType=F&Compcode=" + Hcompcode.Value + "&ReportName=PO_Fab&Option=1&RepType=6&ReportType=Record%20Copy&PreviewType=1&POType=BO";

            string s = "window.open('" + url + "', 'IssuePOpupboth', 'width=12000,height=750,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }



    }
}

