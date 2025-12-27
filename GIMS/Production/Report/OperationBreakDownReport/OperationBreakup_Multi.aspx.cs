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

public partial class Production_Report_OperationBreakDownReport_OperationBreakup_Multi : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                tbl_Data.Visible = false;
                BindPremises();
                BindBuyer();
            }
        }
        catch
        {
        }
    }

    public void BindData()
    {
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[5];
            paramsToStore[0] = new SqlParameter("@Permises", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = "";// dd_Premises.SelectedValue;
            paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[1].Size = 50;
            paramsToStore[1].Value = dd_Style.SelectedValue;
            paramsToStore[2] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
            paramsToStore[2].Size = 50;
            paramsToStore[2].Value = dd_Buyer.SelectedValue;
            paramsToStore[3] = new SqlParameter("@Garment", SqlDbType.NVarChar);
            paramsToStore[3].Size = 50;
            paramsToStore[3].Value = dd_Garment.SelectedValue;
            paramsToStore[4] = new SqlParameter("@OBStage", SqlDbType.NVarChar);
            paramsToStore[4].Size = 50;
            paramsToStore[4].Value = dd_OBStage.SelectedValue;

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOpBreakDownReport_Multi", paramsToStore);

            #region Upper Data
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_Style.Text = ds.Tables[0].Rows[0]["Style"].ToString();
                lbl_Garment.Text = ds.Tables[0].Rows[0]["GARMENT"].ToString();
                lbl_Buyer.Text = ds.Tables[0].Rows[0]["BUYER"].ToString();
                lbl_Date.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                lbl_SMV.Text = ds.Tables[0].Rows[0]["Main_SMV"].ToString();
                lbl_EffPer.Text = ds.Tables[0].Rows[0]["Eff"].ToString();
                lbl_Factory.Text = ds.Tables[0].Rows[0]["UNIT"].ToString();
                lbl_IEUser.Text = ds.Tables[0].Rows[0]["UserName"].ToString();
                lbl_NoOfHours.Text = ds.Tables[0].Rows[0]["Hours"].ToString();

                lbl_DayTarget.Text = ds.Tables[0].Rows[0]["DailyTarget"].ToString();
                lbl_TargetPerHour.Text = ds.Tables[0].Rows[0]["TargetHR"].ToString();
                lbl_NoOfMc.Text = ds.Tables[0].Rows[0]["MachineCount"].ToString();
               // lbl_NoOfHelper.Text = ds.Tables[0].Rows[0]["Helper"].ToString();
                lbl_PlannedMinutes.Text = ds.Tables[0].Rows[0]["PlannedMinute"].ToString();
            }
            #endregion

            #region 1st Table
            string str = "";
            try
            {

                str = " <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str += " <td align='center' valign='top' style='font-weight: bold'>S.No.</td>";
                str += " <td align='center' valign='top' style='font-weight: bold;text-align:left'>Operation</td>";
                str += " <td align='center' valign='top' style='font-weight: bold;text-align:left'>Designation</td>";                
                str += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>M/c<br />SMV</td>";
                str += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Manual<br />SMV</td>";

             //   str += " <td align='left' valign='top' style='font-weight: bold;text-align:center'>Req.<br /> Mc</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;text-align:center'>Act.<br />Mc</td>";
                
                str += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Req.<br />Manual</td>";
                str += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Act<br />Manual</td>";
                //str += " <td align='left' valign='top' style='font-weight: bold;text-align:center'>Pot.<br />Cap.</td>";
                //str += " <td align='left' valign='top' style='font-weight: bold;text-align:center'>Machine</td>";
                //str += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Attachment<br />Code</td>";
                //str += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Attachment</td>";
                str += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Notes</td>";
                str += " </tr>";


                if (ds.Tables[0].Rows.Count > 0)
                {
                    tr_Footer.Visible = true;
                    ltr_PrintedDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm");
                    try
                    {
                        ltr_PrintedBy.Text = Session["LoginName"].ToString();
                    }
                    catch
                    {
                    }
                    tbl_Data.Visible = true;

                    DataTable dt_uniqe = new DataTable();
                    dt_uniqe = ds.Tables[0].DefaultView.ToTable(true, "GroupSno");

                    for (int i = 0; i < dt_uniqe.Rows.Count; i++)
                    {
                        DataView dv = new DataView(ds.Tables[0]);
                        dv.RowFilter = "GroupSno='" + dt_uniqe.Rows[i]["GroupSno"].ToString() + "'";
                        DataTable dt_filtered = dv.ToTable();

                        for (int j = 0; j < dt_filtered.Rows.Count; j++)
                        {

                            if (j == 0)
                            {
                                str += "<tr style='  border-bottom: solid 2px #000000'>";
                                str += "<td align='left' valign='top'></td>";
                                str += "<td align='left' valign='top' colspan='13'  style='font-weight: bold'>" + dt_filtered.Rows[j]["Section"].ToString() + " </td>";
                                str += " </tr>";
                            }

                            str += "<tr>";
                            str += "<td align='left' valign='top'>" + dt_filtered.Rows[j]["Sno"].ToString() + " </td>";
                            //str += "<td align='left' valign='top'> </td>"; 
                            str += "<td align='left' valign='top'>" + dt_filtered.Rows[j]["Operation"].ToString() + " </td>";
                            str += "<td align='left' valign='top'>" + dt_filtered.Rows[j]["DESIGNATION_NAME"].ToString() + " </td>";                         
                            str += "<td align='right' valign='top'>" + dt_filtered.Rows[j]["SMV"].ToString() + " </td>";
                            str += "<td align='right' valign='top'>" + dt_filtered.Rows[j]["Manual_SMV"].ToString() + " </td>";

                            str += "<td align='right' valign='top'>" + dt_filtered.Rows[j]["Req_Machine"].ToString() + " </td>";
                            str += "<td align='right' valign='top'>" + dt_filtered.Rows[j]["Act_Machine"].ToString() + " </td>";
                            
                          //  str += "<td align='right' valign='top'>" + dt_filtered.Rows[j]["Req_Man"].ToString() + " </td>";
                            str += "<td align='right' valign='top'>" + dt_filtered.Rows[j]["Act_Man"].ToString() + " </td>";
                            //str += "<td align='right' valign='top'>" + dt_filtered.Rows[j]["Pot_Cap"].ToString() + " </td>";
                            //str += "<td align='left' valign='top'>" + dt_filtered.Rows[j]["MacType"].ToString() + " </td>";
                            //str += "<td align='left' valign='top'>" + dt_filtered.Rows[j]["SPLAttach_Code"].ToString() + " </td>";
                            //str += "<td align='left' valign='top'>" + dt_filtered.Rows[j]["SPLAttach"].ToString() + " </td>";
                            str += "<td align='left' valign='top'>" + dt_filtered.Rows[j]["REMARKS"].ToString() + " </td>";
                            str += " </tr>";
                        }

                    }
                }
                else
                {
                    tr_Footer.Visible = true;
                    ltr_PrintedDateTime.Text = DateTime.Now.ToString();
                    try
                    {
                        ltr_PrintedBy.Text = Session["LoginName"].ToString();
                    }
                    catch { }
                    tbl_Data.Visible = false;

                    str += "<tr >";
                    str += "<td align='left' valign='top' colspan='14'  style='font-weight: bold'>No Records Found. </td>";
                    str += " </tr>";
                }
            }
            catch
            {
            }
            str += "</table>";
            Literal1.Text = str;
            #endregion

            #region 2nd Table
            string str2 = "";
            int TotalMachines = 0;
            int TotalManpower = 0;
            try
            {
                str2 = " <table width='97%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str2 += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str2 += "<td align='center' valign='top' style='font-weight: bold' colspan='4'>Summary of M/c Manpower</td>";
                str2 += " </tr>";
                str2 += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str2 += "<td align='left' valign='top' style='font-weight: bold'>Type of Machines/Work</td>";
                str2 += "<td align='left' valign='top' style='font-weight: bold'>Name</td>";
                str2 += "<td align='right' valign='top' style='font-weight: bold'>M/c</td>";
                str2 += "<td align='right' valign='top' style='font-weight: bold'>Manual</td>";
                str2 += " </tr>";

                if (ds.Tables[1].Rows.Count > 0)
                {
                    for (int k = 0; k < ds.Tables[1].Rows.Count; k++)
                    {
                        TotalMachines = TotalMachines + Convert.ToInt32(ds.Tables[1].Rows[k]["Mc"]);
                        TotalManpower = TotalManpower + Convert.ToInt32(ds.Tables[1].Rows[k]["Manual"]);

                        str2 += "<tr>";
                        str2 += " <td align='left' valign='top'></td>";
                        str2 += " <td align='left' valign='top'>" + ds.Tables[1].Rows[k]["Name"].ToString() + "</td>";
                        str2 += "<td align='right' valign='top'>" + ds.Tables[1].Rows[k]["Mc"].ToString() + "</td>";
                        str2 += "<td align='right' valign='top'>" + ds.Tables[1].Rows[k]["Manual"].ToString() + "</td>";
                        str2 += " </tr>";
                    }
                    str2 += "<tr>";
                    str2 += " <td align='left' valign='top' rowspan='2'>  </td>";
                    str2 += " <td align='right' valign='top' style='font-weight:bold'>Total Machine :</td>";
                    str2 += "<td align='right' valign='top' style='font-weight:bold'>" + TotalMachines.ToString() + "</td>";
                    str2 += "<td align='right' valign='top' style='font-weight:bold'>" + TotalManpower.ToString() + "</td>";
                    str2 += " </tr>";
                    str2 += "<tr>";
                    str2 += " <td align='right' valign='top' style='font-weight:bold'>Total Manpower :</td>";
                    str2 += "<td align='right' valign='top' style='font-weight:bold'>" + (TotalManpower + TotalMachines).ToString() + "</td>";
                    str2 += "<td align='right' valign='top'></td>";
                    str2 += " </tr>";
                }
                else
                {
                    str2 += "<tr >";
                    str2 += "<td align='left' valign='top' colspan='4'  style='font-weight: bold'>No Records Found. </td>";
                    str2 += " </tr>";
                }
                str2 += "</table>";
                Literal2.Text = str2;
            }
            catch
            {
            }
            #endregion

            #region 3rd Table
            string str3 = "";
            //try
            //{
            //    str3 = " <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            //    str3 += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            //    str3 += "<td align='center' valign='top' style='font-weight: bold' colspan='5'>Attachment Summary</td>";
            //    str3 += " </tr>";
            //    str3 += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            //    str3 += "<td align='center' valign='top' style='font-weight: bold' rowspan='2'>Qty</td>";
            //    str3 += "<td align='center' valign='top' style='font-weight: bold' colspan='2'>Machine</td>";
            //    str3 += "<td align='center' valign='top' style='font-weight: bold' colspan='2'>Folder</td>";
            //    str3 += " </tr>";
            //    str3 += " </tr>";
            //    str3 += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            //    str3 += "<td align='center' valign='top' style='font-weight: bold'>Code</td>";
            //    str3 += "<td align='center' valign='top' style='font-weight: bold'>Doscription</td>";
            //    str3 += "<td align='center' valign='top' style='font-weight: bold'>Code</td>";
            //    str3 += "<td align='center' valign='top' style='font-weight: bold'>Doscription</td>";
            //    str3 += " </tr>";

            //    if (ds.Tables[2].Rows.Count > 0)
            //    {
            //        for (int l = 0; l < ds.Tables[2].Rows.Count; l++)
            //        {
            //            str3 += "<tr>";
            //            str3 += " <td align='right' valign='top'> " + ds.Tables[2].Rows[l]["Qty"].ToString() + " </td>";
            //            str3 += " <td align='left' valign='top'> </td>";
            //            str3 += " <td align='left' valign='top'> </td>";
            //            str3 += " <td align='left' valign='top'>  </td>";
            //            str3 += " <td align='left' valign='top'> " + ds.Tables[2].Rows[l]["FolderDesc"].ToString() + " </td>";
            //            str3 += " </tr>";
            //        }
            //    }
            //    else
            //    {
            //        str3 += "<tr >";
            //        str3 += "<td align='left' valign='top' colspan='5'  style='font-weight: bold'>No Records Found. </td>";
            //        str3 += " </tr>";
            //    }
            //    str3 += "</table>";
                Literal3.Text = str3;

            //}
            //catch
            //{
            //}
            #endregion


        }
        catch
        {
        }
    }

    public void BindPremises()
    {
        try
        {
            string str = "SELECT distinct ado.UNIT FROM VIEW_OPERATION_BREAKDOWN1_Multi ado ORDER BY ado.UNIT";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr["UNIT"] = "Select";
                dt.Rows.InsertAt(dr, 0);

                //dd_Premises.DataSource = dt;
                //dd_Premises.DataTextField = "UNIT";
                //dd_Premises.DataValueField = "UNIT";
                //dd_Premises.DataBind();

                //dd_Premises.SelectedValue = Session["CookieConnection"].ToString();
            }
        }
        catch
        {
        }
    }

    public void BindBuyer()
    {
        try
        {
            string str = "SELECT distinct buyer FROM VIEW_OPERATION_BREAKDOWN1_Multi";  
            //Where UNIT='" + dd_Premises.SelectedValue + "' 
            str = str + " ORDER BY buyer";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr["buyer"] = "Select";
                dt.Rows.InsertAt(dr, 0);

                dd_Buyer.DataSource = dt;
                dd_Buyer.DataTextField = "buyer";
                dd_Buyer.DataValueField = "buyer";
                dd_Buyer.DataBind();
            }
        }
        catch
        {
        }
    }

    public void BindStyle()
    {
        try
        {

            string str = "SELECT distinct Style FROM VIEW_OPERATION_BREAKDOWN1_Multi where   Buyer='" + dd_Buyer.SelectedValue + "' ORDER BY Style";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr["Style"] = "Select";
                dt.Rows.InsertAt(dr, 0);

                dd_Style.DataSource = dt;
                dd_Style.DataTextField = "Style";
                dd_Style.DataValueField = "Style";
                dd_Style.DataBind();
            }
        }
        catch
        {
        }
    }

    public void BindGarment()
    {
        try
        {
            string str = "SELECT distinct Garment FROM VIEW_OPERATION_BREAKDOWN1_Multi where   Buyer='" + dd_Buyer.SelectedValue + "' AND Style='" + dd_Style.SelectedValue + "' ORDER BY Garment";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr["Garment"] = "Select";
                dt.Rows.InsertAt(dr, 0);

                dd_Garment.DataSource = dt;
                dd_Garment.DataTextField = "Garment";
                dd_Garment.DataValueField = "Garment";
                dd_Garment.DataBind();
            }
        }
        catch
        {
        }
    }

    public void BindOBStage()
    {
        try
        {
            string str = "SELECT distinct OB_Stage FROM VIEW_OPERATION_BREAKDOWN1_Multi where   Buyer='" + dd_Buyer.SelectedValue
                + "' AND Style='" + dd_Style.SelectedValue + "'  AND Garment ='" + dd_Garment.SelectedValue + "' ORDER BY 1";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr["OB_Stage"] = "Select";
                dt.Rows.InsertAt(dr, 0);

                dd_OBStage.DataSource = dt;
                dd_OBStage.DataTextField = "OB_Stage";
                dd_OBStage.DataValueField = "OB_Stage";
                dd_OBStage.DataBind();
            }
        }
        catch
        {
        }
    }

    protected void btn_View_Click(object sender, EventArgs e)
    {
        BindData();
    }

    //protected void dd_Premises_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    BindBuyer();
    //}

    protected void dd_Buyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindStyle();
    }

    protected void dd_Style_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGarment();
    }

    protected void dd_Garment_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindOBStage();
    }
}