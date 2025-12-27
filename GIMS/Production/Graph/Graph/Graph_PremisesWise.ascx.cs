using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using ServiceReference1;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Reflection;
using System.Data;
using System.Configuration;
using System.Web.UI.HtmlControls;

public partial class Production_Controls_PlannedVsProduction_Graph : System.Web.UI.UserControl
{
    #region Globle
    int Permission = 1, graph = 0;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            txtShortFallDate.Text = DateTime.Now.AddDays(-2).ToString("dd-MMM-yyyy");
        }
    }

    #region Methods : Bind Graph in Datalist
    public void ShowGraph(string compcode)
    {
        lblHead.Text = "";
        string str_Permission = "";
        string[] ret_str = null;
        RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
        TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
        RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");
        lbl_DateDeptHead.Text = "Date : " + txtDate.Text + "    |     Department : " + ddlDepart.SelectedItem.Text;

        if (ddlDepart.SelectedValue == "5")  //"Planed Vs Production
            lbl_HeadName.Text = "Planed Vs Production";
        else
            lbl_HeadName.Text = "Production";


        if (Session["Graph"] != null)
        {
            graph = 1;
            Session["Graph"] = null;
        }
        try
        {
            #region Get Permissions & Check For Direct Graph
            string ret = "";
            try
            {

                Label lbl_IsDirectGarph = (Label)this.Parent.FindControl("lbl_IsDirectGarph");
                if (lbl_IsDirectGarph.Text == "Yes")
                {
                    ret = "View,LinePlan,OBDownload";
                }
                else
                {
                    str_Permission = "Select PARENT_NODE from TBL_USER_Permissions_New where LOGIN_NAME = '" + Session["LoginName"].ToString() + "' and MenuID=33";
                    ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).ToString();

                }
                ret_str = ret.Split(',');

            }
            catch
            {

            }
            #endregion

            #region Set Left Padding Of Graph
            if (chkbox_Shortfall.Checked == false && ddlDepart.SelectedValue == "5")
                td_PaddingDatalist.Attributes.Add("Class", "Padding_40");
            else if (chkbox_Shortfall.Checked == true && ddlDepart.SelectedValue == "5")
                td_PaddingDatalist.Attributes.Add("Class", "Padding_40");
            else
                td_PaddingDatalist.Attributes.Add("Class", "Padding_130");
            #endregion
        }
        catch { }

        try
        {
            DataTable dt = new DataTable();

            if (graph == 0 )
            {
                lblHead.Text = "All Premises";
                LnkBack.Visible = false;

                dt = GetGraphData(ddlPremises, txtDate, ddlDepart);// Get Plan, Prod Qty, Tailor Eff    

                DataTable dt_ShortFall = new DataTable();

                #region Get ShortFall Data and Merge dt_ShortFall with dt
                if (graph == 0 && ddlDepart.SelectedValue == "5" && chkbox_Shortfall.Checked == true)
                {
                    dt_ShortFall = GetShortFall_Data(txtDate); // Get Shortfall Qty
                }
                else
                {
                    dt_ShortFall.Columns.Add("CompCode", typeof(int));
                    dt_ShortFall.Columns.Add("ShortFall", typeof(int));
                }

                try
                {
                    dt.Columns.Add("ShortFall", typeof(int));
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataView dv_ShortFall = new DataView(dt_ShortFall);
                        dv_ShortFall.RowFilter = "CompCode='" + dt.Rows[i]["CompCodeID"].ToString() + "'";
                        if (dv_ShortFall.Count > 0)
                        {
                            if (ddlPremises.SelectedItem.Text == "All")
                                dt.Rows[i]["ShortFall"] = dv_ShortFall.ToTable().Rows[0]["ShortFall"].ToString();
                            else
                            {
                                if (dv_ShortFall.ToTable().Rows[0]["CompCode"].ToString().Trim() == ddlPremises.SelectedValue.Trim())
                                    dt.Rows[i]["ShortFall"] = dv_ShortFall.ToTable().Rows[0]["ShortFall"].ToString();
                                else
                                    dt.Rows[i]["ShortFall"] = "0";
                            }
                        }
                        else
                        {
                            dt.Rows[i]["ShortFall"] = "0";
                        }
                    }
                }
                catch
                {
                }
                #endregion

                #region Get Small ToolTip Data
                if (graph == 0 && ddlDepart.SelectedValue == "5" && chkbox_Cost.Checked == true)//&& ret_str.Contains("TailerEff") == true)
                {
                    DataTable dt2 = GetSmallTooltipData(txtDate, ddlDepart); //Get Small Tooltip Data 
                }
                #endregion

                tr_ShortFall.Visible = true;
                DataList1.Enabled = true;
            }
           
            if (graph == 1)
            {
                #region Line Wise Graph Data
                ddlDepart.SelectedValue = "5";
                dt = GetLineWiseGraph(compcode, txtDate, ddlDepart);//LineWise Graph
                tr_ShortFall.Visible = false;


                lblHead.Text = compcode + " Line Wise Graph";
                LnkBack.Visible = true;
                ViewState["CompCodeVal"] = compcode;

                chkbox_Shortfall.Visible = false;
                lbl_EffFrom.Visible = false;
                txtShortFallDate.Visible = false;
                #endregion
                // DataList1.Enabled = false; 
            }
            #region Bind With DataList
            DataList1.Width = dt.Rows.Count * 70;
            DataList1.DataSource = dt;
            DataList1.DataBind();
            DataList1.Width = dt.Rows.Count * 70;
            #endregion

            int max = GetMaxAmongPlan_Prod_ShortFall(dt, ddlDepart); // Get Max among PlanQty, ProdQty & Short Fall

            int Plan_Qty = 0, Prod_Qty = 0, ShortFall_Qty = 0, TotalSewingCost = 0, TotalTailorEff = 0, TotalPerPCSCost = 0;

            for (int j = 0; j < DataList1.Items.Count; j++)
            {
                #region Set Graph Data
                try
                {
                    if (j == DataList1.Items.Count - 1)
                    {
                        TableCell td_3_4 = (TableCell)DataList1.Items[j].FindControl("td_3_4");
                        td_3_4.Attributes.Add("Class", "LastRow_None");
                    }

                    LinkButton lnkbtn_PlanQty = (LinkButton)DataList1.Items[j].FindControl("lnkbtn_PlanQty");
                    LinkButton lnkbtn_ProdQty = (LinkButton)DataList1.Items[j].FindControl("lnkbtn_ProdQty");
                    LinkButton lnkbtn_ShortFall = (LinkButton)DataList1.Items[j].FindControl("lnkbtn_ShortFall");
                    Label lbl_PlanQty = (Label)DataList1.Items[j].FindControl("lbl_PlanQty");
                    Label lbl_ProdQty = (Label)DataList1.Items[j].FindControl("lbl_ProdQty");
                    Label lbl_ShortFall = (Label)DataList1.Items[j].FindControl("lbl_ShortFall");
                    Label lbl_Premises = (Label)DataList1.Items[j].FindControl("lbl_Premises");
                    Label lbl_TailorEff = (Label)DataList1.Items[j].FindControl("lbl_TailorEff");
                    Label lbl_SewingCost = (Label)DataList1.Items[j].FindControl("lbl_SewingCost");
                    Label lbl_PERPCSCOST = (Label)DataList1.Items[j].FindControl("lbl_PERPCSCOST");

                    if (Convert.ToInt32(lbl_ShortFall.Text) < 0 && chkbox_Shortfall.Checked == true)
                    {
                        lbl_ShortFall.Text = "(+)" + System.Math.Abs(Convert.ToInt32(lbl_ShortFall.Text)).ToString();
                    }

                    if (ddlDepart.SelectedValue == "5")
                    {
                        if (max != 0)
                        {
                            lnkbtn_PlanQty.Height = ((Convert.ToInt32(dt.Rows[j]["PlanQty"]) * 100 * 3) / max);
                            lnkbtn_ShortFall.Height = System.Math.Abs((Convert.ToInt32(dt.Rows[j]["ShortFall"]) * 100 * 3) / max);
                        }
                        lnkbtn_PlanQty.Visible = true;
                        lbl_PlanQty.Visible = true;
                        lnkbtn_ShortFall.Visible = true;
                        lbl_ShortFall.Visible = true;
                        if ((Convert.ToInt32(dt.Rows[j]["ShortFall"]) > 0))
                            lnkbtn_ShortFall.BackColor = System.Drawing.Color.Red;
                        else
                            lnkbtn_ShortFall.BackColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lnkbtn_PlanQty.Visible = false;
                        lbl_PlanQty.Visible = false;
                        lnkbtn_ShortFall.Visible = false;
                        lbl_ShortFall.Visible = false;
                    }

                    if (max != 0)
                        lnkbtn_ProdQty.Height = ((Convert.ToInt32(dt.Rows[j]["Total"]) * 100 * 3) / max);

                    if (dt.Rows[j]["PlanQty"].ToString() != "0" && ddlDepart.SelectedValue == "5")
                        lbl_Premises.Text = "<span style='font-size:small;text-align:center'>(" + (Convert.ToInt32(dt.Rows[j]["Total"]) * 100) / Convert.ToInt32(dt.Rows[j]["PlanQty"]) + " %)</span>";
                    else if (dt.Rows[j]["PlanQty"].ToString() == "0" && ddlDepart.SelectedValue == "5")
                        lbl_Premises.Text = "<span style='font-size:small;text-align:center'>(0 %)</span>";
                    else
                        lbl_Premises.Text = "";

                    if (dt.Rows[j]["CompCodeID"].ToString().Trim() != "GG198")
                    {
                        Plan_Qty = Plan_Qty + Convert.ToInt32(dt.Rows[j]["PlanQty"]);
                        Prod_Qty = Prod_Qty + Convert.ToInt32(dt.Rows[j]["Total"]);
                        ShortFall_Qty = ShortFall_Qty + Convert.ToInt32(dt.Rows[j]["ShortFall"]);
                    }
                    if (graph == 0 && ddlDepart.SelectedValue == "5")
                    {
                        if (ddlPremises.SelectedItem.Text == "All")
                        {
                            lbl_TailorEff.Text = dt.Rows[j]["TailorEff"].ToString();
                            lbl_PERPCSCOST.Text = dt.Rows[j]["PerPCSCost"].ToString();
                            lbl_SewingCost.Text = dt.Rows[j]["Salary"].ToString();

                            if (dt.Rows[j]["CompCodeID"].ToString().Trim() != "GG198")
                            {
                                TotalTailorEff = TotalTailorEff + Convert.ToInt32(lbl_TailorEff.Text);
                                TotalSewingCost = TotalSewingCost + Convert.ToInt32(lbl_SewingCost.Text);
                                TotalPerPCSCost = TotalPerPCSCost + Convert.ToInt32(lbl_PERPCSCOST.Text);
                            }
                        }
                        else
                        {
                            if (dt.Rows[j]["CompCodeID"].ToString().Trim() == ddlPremises.SelectedValue.Trim())
                            {
                                lbl_TailorEff.Text = dt.Rows[j]["TailorEff"].ToString();
                                lbl_PERPCSCOST.Text = dt.Rows[j]["PerPCSCost"].ToString();
                                lbl_SewingCost.Text = dt.Rows[j]["Salary"].ToString();
                                if (dt.Rows[j]["CompCodeID"].ToString().Trim() != "GG198")
                                {
                                    TotalTailorEff = TotalTailorEff + Convert.ToInt32(lbl_TailorEff.Text);
                                    TotalSewingCost = TotalSewingCost + Convert.ToInt32(lbl_SewingCost.Text);
                                    TotalPerPCSCost = TotalPerPCSCost + Convert.ToInt32(lbl_PERPCSCOST.Text);
                                }
                            }
                        }
                        Label lbl_TailerEffHead = (Label)DataList1.Items[j].FindControl("lbl_TailerEffHead");
                        Label lbl_PerPCSCostHEad = (Label)DataList1.Items[j].FindControl("lbl_PerPCSCostHEad");
                        if (j == 0 && chkbox_Cost.Checked == true)//&& ret_str.Contains("TailerEff") == true)
                        {
                            lbl_TailerEffHead.Visible = true;
                            lbl_PerPCSCostHEad.Visible = true;
                            lbl_Head.Visible = true;
                        }
                        else
                        {
                            lbl_TailerEffHead.Visible = false;
                            lbl_PerPCSCostHEad.Visible = false;
                           // lbl_Head.Visible = false;
                        }
                    }

                    if (graph == 1 || ddlDepart.SelectedValue != "5" || chkbox_Cost.Checked == false)//|| ret_str.Contains("TailerEff") == false)
                    {
                        lbl_ShortFall.Visible = false;
                        lnkbtn_ShortFall.Visible = false;
                        lbl_TailorEff.Visible = false;
                        lbl_PERPCSCOST.Visible = false;
                        tbl_BottamBlock.Visible = false;
                        lbl_Head.Visible = false;
                        TableRow tr_1 = DataList1.Items[j].FindControl("tr_1") as TableRow;
                        TableRow tr_2 = DataList1.Items[j].FindControl("tr_2") as TableRow;
                        tr_1.Attributes.Add("Class", "TrStyle_None");
                        tr_2.Attributes.Add("Class", "TrStyle_None");

                    }
                    else
                    {
                        lbl_Head.Visible = true;
                        lbl_ShortFall.Visible = true;
                        lnkbtn_ShortFall.Visible = true;
                        lbl_TailorEff.Visible = true;
                        lbl_PERPCSCOST.Visible = true;
                        tbl_BottamBlock.Visible = true;
                        TableRow tr_1 = DataList1.Items[j].FindControl("tr_1") as TableRow;
                        TableRow tr_2 = DataList1.Items[j].FindControl("tr_2") as TableRow;
                        tr_1.Attributes.Add("Class", "TrStyle");
                        tr_2.Attributes.Add("Class", "TrStyle");


                    }

                    if (chkbox_Shortfall.Checked == true && graph == 0)
                    {
                        lbl_ShortFall.Visible = true;
                        lnkbtn_ShortFall.Visible = true;
                    }
                    else
                    {
                        lbl_ShortFall.Visible = false;
                        lnkbtn_ShortFall.Visible = false;
                    }
                }
                catch
                {
                }
                #endregion
            }
            #region Set Bottom Graph and Bottam Block Data
            if (ddlDepart.SelectedValue == "5")
            {
                int Max_Qty = 0;
                if (Plan_Qty >= Prod_Qty && Plan_Qty >= ShortFall_Qty)
                    Max_Qty = Plan_Qty;
                else if (Prod_Qty >= Plan_Qty && Prod_Qty >= ShortFall_Qty)
                    Max_Qty = Prod_Qty;
                else
                    Max_Qty = ShortFall_Qty;

                int per1 = 0;
                int per2 = 0;
                int per3 = 0;
                if (Max_Qty != 0)
                {
                    per1 = ((Plan_Qty * 100) / Max_Qty);
                    per2 = ((Prod_Qty * 100) / Max_Qty);
                    per3 = ((ShortFall_Qty * 100) / Max_Qty);
                }

                lbl_PlanGraph.Width = (per1 * 500) / 100;
                lbl_ProdGraph.Width = (per2 * 500) / 100;
                lbl_ShortFallGraph.Width = (System.Math.Abs(per3) * 500) / 100;

                if (ShortFall_Qty < 0)
                    lbl_ShortFallGraph.BackColor = System.Drawing.Color.Green;
                else
                    lbl_ShortFallGraph.BackColor = System.Drawing.Color.Red;
                if (Plan_Qty != 0)
                {
                    per2 = ((Prod_Qty * 100) / Plan_Qty);
                    per3 = ((ShortFall_Qty * 100) / Plan_Qty);
                }
                lbl_PlanTotalQty.Text = Plan_Qty.ToString();
                lbl_ProdTotalQty.Text = Prod_Qty.ToString() + " <span style='font-size:smaller'>(" + per2 + " %)</span>";
                if (ShortFall_Qty >= 0)
                    lbl_ShortFallGraphQty.Text = ShortFall_Qty.ToString() + " <span style='font-size:smaller'>(" + System.Math.Abs(per3) + " %)</span>";
                else
                    lbl_ShortFallGraphQty.Text = "(+)" + System.Math.Abs(ShortFall_Qty).ToString() + " <span style='font-size:smaller'>(" + System.Math.Abs(per3) + " %)</span>";
                tr_BottamGraph.Visible = true;

                if (chkbox_Shortfall.Checked == true && graph == 0 && txtShortFallDate.Text == txtDate.Text)
                {
                    tr_ShortFall.Visible = true;
                    lbl_EffFrom.Visible = true;
                    txtShortFallDate.Visible = true;
                }
                else
                {
                    tr_ShortFall.Visible = false;
                    lbl_EffFrom.Visible = false;
                    txtShortFallDate.Visible = false;
                }
                chkbox_Shortfall.Visible = true;
                //DataList1.Enabled = true;
                lbl_TotalCost.Text = TotalSewingCost.ToString();
                try
                {
                    lbl_PerPCSCost.Text = Convert.ToInt32((TotalSewingCost / Prod_Qty)).ToString();
                }
                catch
                {

                    lbl_PerPCSCost.Text = "0";
                }
                try
                {
                    lbl_AvgHourEff.Text = Convert.ToInt32((TotalTailorEff / (ddlPremises.Items.Count - 2))).ToString();
                }
                catch { }
            }
            else
            {
                DataList1.ItemStyle.Width = 70;
                tr_BottamGraph.Visible = false;
                lbl_EffFrom.Visible = false;
                txtShortFallDate.Visible = false;
                chkbox_Shortfall.Visible = false;
                chkbox_Cost.Visible = false;
                //DataList1.Enabled = false;
            }
            if (chkbox_Shortfall.Checked == true)
            {
                txtShortFallDate.Visible = true;
                lbl_EffFrom.Visible = true;
            }
            else
            {
                txtShortFallDate.Visible = false;
                lbl_EffFrom.Visible = false;
            }
            #endregion
        }
        catch
        {
        }
    }
    #endregion

    #region RadToolTipManger AjaxUpdate Event & Methods
    protected void RadToolTip_AjaxUpdate(object sender, ToolTipUpdateEventArgs e)
    {
        this.UpdateToolTipActualDetails(e.Value, e.UpdatePanel);
    }

    private void UpdateToolTipActualDetails(string Premises, UpdatePanel panel)
    {
        try
        {
            Control ctrl = Page.LoadControl("GraphDetailUC.ascx");
            ctrl.ID = "GraphDetailUC";
            panel.ContentTemplateContainer.Controls.Add(ctrl);

            DataView dv_Salary = new DataView((DataTable)ViewState["dt_Graph"]);
            dv_Salary.RowFilter = "CompCodeID='" + Premises.Trim() + "'";
            int TailorEff = 0, SewCost = 0, PerPCSCost = 0;
            if (dv_Salary.Count > 0)
            {
                TailorEff = Convert.ToInt32(dv_Salary.ToTable().Rows[0]["TailorEff"]);
                SewCost = Convert.ToInt32(dv_Salary.ToTable().Rows[0]["Salary"]);
                PerPCSCost = Convert.ToInt32(dv_Salary.ToTable().Rows[0]["PerPCSCost"]);
            }

            DataView dv = new DataView((DataTable)ViewState["dt2"]);
            dv.RowFilter = "CompCode='" + Premises.Trim() + "'";
            DataTable dt_filtered = dv.ToTable();

            Type T = ctrl.GetType();
            MethodInfo mymethod = T.GetMethod("BindGrid");
            mymethod.Invoke(ctrl, new object[] { dt_filtered, TailorEff, SewCost, PerPCSCost });
        }
        catch
        {
        }




    }

    protected void RadToolTip2_AjaxUpdate(object sender, ToolTipUpdateEventArgs e)
    {
        this.UpdateToolTipActualDetails2(e.Value, e.UpdatePanel);
    }

    private void UpdateToolTipActualDetails2(string Premises, UpdatePanel panel)
    {
        try
        {
            RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
            TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
            RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");

            Control ctrl = Page.LoadControl("../../Report/Production_ActualVsPlan/Production_ActualVsPlanUC.ascx");
            ctrl.ID = "ProductionReport_LineHourWiseViewUC";
            panel.ContentTemplateContainer.Controls.Add(ctrl);

            Type T = ctrl.GetType();
            MethodInfo mymethod = T.GetMethod("BindProd");
            mymethod.Invoke(ctrl, new object[] { txtDate.Text, ddlDepart.SelectedItem.Text, Premises });

            //DataView dv = new DataView((DataTable)ViewState["dt2"]);
            //dv.RowFilter = "CompCode='" + Premises.Trim() + "'";
            //DataTable dt_filtered = dv.ToTable();

            //Type T = ctrl.GetType();
            //MethodInfo mymethod = T.GetMethod("BindGrid");
            //mymethod.Invoke(ctrl, new object[] { dt_filtered });
        }
        catch
        {
        }




    }
    #endregion

    #region Datalist Event
    protected void DataList1_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        //{
        //    try
        //    {
        //        Control target = e.Item.FindControl("lbl_TailorEff");
        //        if (!Object.Equals(target, null))
        //        {
        //            if (!Object.Equals(this.RadToolTip, null))
        //            {
        //                string Premises = (e.Item.FindControl("lbl_CompCODEID") as Label).Text.Trim();
        //                this.RadToolTip.TargetControls.Add(target.ClientID, Premises, true);
        //            }
        //        }

        //        Control target1 = e.Item.FindControl("lbl_PERPCSCOST");
        //        if (!Object.Equals(target1, null))
        //        {
        //            if (!Object.Equals(this.RadToolTip2, null))
        //            {
        //                string Premises = (e.Item.FindControl("lbl_CompCODEID") as Label).Text.Trim();
        //                this.RadToolTip2.TargetControls.Add(target1.ClientID, Premises, true);
        //            }
        //        }


        //    }
        //    catch
        //    {
        //    }
        //}
    }

    protected void lnkbtn_PlanQty_Click(object sender, EventArgs e)
    {
        try
        {
            RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
            RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");


            LinkButton lnkbtn_PlanQty = (LinkButton)sender;
            DataListItem dlItem = (DataListItem)lnkbtn_PlanQty.NamingContainer;
            Label lbl_CompCode = (Label)dlItem.FindControl("lbl_CompCODEID");
            LinkButton lnkbtn_ProdQty = (LinkButton)dlItem.FindControl("lnkbtn_ProdQty");


            ddlPremises.SelectedValue = lbl_CompCode.Text.Trim();

            if (lblHead.Text.Contains("Line Wise Graph") == true)
            {
                string CompCode = lblHead.Text;
                Label lbl_LineNumber = (Label)dlItem.FindControl("lbl_CompCODEID");
                TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");

                string url = "../../Entry/ProductionEntry_StyleWise/DefaultPopup.aspx?Type=ViewFromLineGraph&Premises=" + (CompCode.Replace("Line Wise Graph", "")).Trim() + "&Department=Sewing&Date=" + txtDate.Text + "&LineNO=" + lbl_LineNumber.Text + "&Hour=0";
                string s = "window.open('" + url + "', 'popup_window3242ippedDetails', 'width=800,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            }
            else
            {
                if (ddlDepart.SelectedValue == "5")
                {
                    graph = 1;
                    ShowGraph(lbl_CompCode.Text);
                    lblHead.Text = lbl_CompCode.Text + " Line Wise Graph";
                    LnkBack.Visible = true;
                    ViewState["CompCodeVal"] = lbl_CompCode.Text;
                    // DataList1.Enabled = false;
                    chkbox_Shortfall.Visible = false;
                    lbl_EffFrom.Visible = false;
                    txtShortFallDate.Visible = false;
                }
                else
                {
                    this.Page.GetType().InvokeMember("HourwiseProduction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { ddlDepart.SelectedValue, ddlPremises.SelectedValue });
                }
            }
        }
        catch
        {
        }
    }

    protected void lnkbtn_ProdQty_Click(object sender, EventArgs e)
    {
        RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
        RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");

        LinkButton lnkbtn_ProdQty = (LinkButton)sender;
        DataListItem dlItem = (DataListItem)lnkbtn_ProdQty.NamingContainer;
        Label lbl_CompCode = (Label)dlItem.FindControl("lbl_CompCODEID");
        LinkButton lnkbtn_PlanQty = (LinkButton)dlItem.FindControl("lnkbtn_PlanQty");

        ddlPremises.SelectedValue = lbl_CompCode.Text.Trim();


        if (lblHead.Text.Contains("Line Wise Graph") == true)
        {
            string CompCode = lblHead.Text;
            Label lbl_LineNumber = (Label)dlItem.FindControl("lbl_CompCODEID");
            TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");

            string url = "../../Entry/ProductionEntry_StyleWise/DefaultPopup.aspx?Type=ViewFromLineGraph&Premises=" + (CompCode.Replace("Line Wise Graph", "")).Trim() + "&Department=Sewing&Date=" + txtDate.Text + "&LineNO=" + lbl_LineNumber.Text + "&Hour=0";
            string s = "window.open('" + url + "', 'popup_window3242ippedDetails', 'width=800,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

        }
        else
        {
            if (ddlDepart.SelectedValue == "5")
            {
                graph = 1;
                ShowGraph(lbl_CompCode.Text);
                lblHead.Text = lbl_CompCode.Text + " Line Wise Graph";
                LnkBack.Visible = true;

                //DataList1.Enabled = false;
                chkbox_Shortfall.Visible = false;
                lbl_EffFrom.Visible = false;
                txtShortFallDate.Visible = false;
            }
            else
            {
                this.Page.GetType().InvokeMember("HourwiseProduction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { ddlDepart.SelectedValue, ddlPremises.SelectedValue });
            }
        }
    }

    protected void lnkbtn_Premises_Click(object sender, EventArgs e)
    {
        try
        {
            RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
            RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");

            LinkButton lnkbtn_Premises = (LinkButton)sender;
            DataListItem dlItem = (DataListItem)lnkbtn_Premises.NamingContainer;
            Label lbl_CompCode = (Label)dlItem.FindControl("lbl_CompCODEID");

            ddlPremises.SelectedValue = lbl_CompCode.Text.Trim();
            if (lblHead.Text.Contains("Line Wise Graph") == true)
            {
                string CompCode = lblHead.Text;
                Label lbl_LineNumber = (Label)dlItem.FindControl("lbl_CompCODEID");
                TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");

                string url = "../../Entry/ProductionEntry_StyleWise/DefaultPopup.aspx?Type=ViewFromLineGraph&Premises=" + (CompCode.Replace("Line Wise Graph", "")).Trim() + "&Department=Sewing&Date=" + txtDate.Text + "&LineNO=" + lbl_LineNumber.Text + "&Hour=0";
                string s = "window.open('" + url + "', 'popup_window3242ippedDetails', 'width=800,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

            }
            else
            {
                if (ddlDepart.SelectedValue == "5")
                {
                    this.Page.GetType().InvokeMember("BindDepartment_Graph", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { lbl_CompCode.Text.Trim() });
                }
                else
                {
                    this.Page.GetType().InvokeMember("HourwiseProduction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { ddlDepart.SelectedValue, ddlPremises.SelectedValue });

                }
            }
        }
        catch
        {
        }
    }
    #endregion

    #region Linkbutton Event : Previous Graph, All
    protected void LnkBack_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["PreviousValues"] != null)
            {
                this.Page.GetType().InvokeMember("BindDepartment_Graph", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { ViewState["CompCodeVal"].ToString().Trim() });
                Session["PreviousValues"] = null;
            }
            else
            {
                RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
                TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
                RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");

                ddlPremises.SelectedIndex = 0;

                lblHead.Text = "All Premises";
                LnkBack.Visible = false;
                graph = 0;
                ShowGraph("");

                DataList1.Enabled = true;
                chkbox_Shortfall.Visible = true;
                if (chkbox_Shortfall.Checked == true)
                {
                    lbl_EffFrom.Visible = true;
                    txtShortFallDate.Visible = true;
                }
                else
                {
                    lbl_EffFrom.Visible = false;
                    txtShortFallDate.Visible = false;
                }
            }
        }
        catch
        {
        }
    }

    protected void lbl_TotalCost_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
        //    TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
        //    RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");

        //    string url = "../../Report/Production_ActualVsPlan/DefaultPopup.aspx?Date=" + txtDate.Text + "&Dept=" + ddlDepart.SelectedItem.Text + "&Premises=0";
        //    string s = "window.open('" + url + "', 'popup_windowFabL2aser', 'width=850,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        //}
        //catch
        //{
        //}
    }
    protected void lbl_PerPCSCost_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
        //    TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
        //    RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");

        //    string url = "../../Report/Production_ActualVsPlan/DefaultPopup.aspx?Date=" + txtDate.Text + "&Dept=" + ddlDepart.SelectedItem.Text + "&Premises=0";
        //    string s = "window.open('" + url + "', 'popup_windowFabL2aser', 'width=850,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        //}
        //catch
        //{
        //}
    }
    protected void lbl_AvgHourEff_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
        //    TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
        //    RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");

        //    string url = "../../Report/Production_ActualVsPlan/DefaultPopup.aspx?Date=" + txtDate.Text + "&Dept=" + ddlDepart.SelectedItem.Text + "&Premises=0";
        //    string s = "window.open('" + url + "', 'popup_windowFabL2aser', 'width=850,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        //}
        //catch
        //{
        //}
    }

    #endregion

    #region Checkbox Event
    protected void chkbox_Shortfall_CheckedChanged(object sender, EventArgs e)
    {
        if (chkbox_Shortfall.Checked == true)
        {
            lbl_EffFrom.Visible = true;
            txtShortFallDate.Visible = true;
        }
        else
        {
            lbl_EffFrom.Visible = false;
            txtShortFallDate.Visible = false;
        }
        ShowGraph("");
    }
    #endregion

    #region Textbox Text Change Event
    protected void txtShortFallDate_TextChanged(object sender, EventArgs e)
    {

        ShowGraph("");
    }
    #endregion

    #region Methods
    public DataTable GetGraphData(RadComboBox ddlPremises, TextBox txtDate, RadComboBox ddlDepart)
    {
        DataTable dt = new DataTable();
        try
        {
            

            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@DDate", SqlDbType.VarChar);
            paramsToStore[0].Size = 15;
            paramsToStore[0].Value = txtDate.Text;
            paramsToStore[1] = new SqlParameter("@Dept", SqlDbType.VarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = ddlDepart.SelectedItem.Text;
            paramsToStore[2] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[2].Size = 500;
            if (ddlPremises.SelectedItem.Text != "All")
            {
                paramsToStore[2].Value = ddlPremises.Text;
            }
            else
            {
                string s = "";
                for (int k = 0; k < ddlPremises.Items.Count; k++)
                {
                    s = s + ddlPremises.Items[k].Value.ToString() + ",";
                }
                s = s.TrimEnd(',');
                paramsToStore[2].Value = s;
            }

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectGraphData", paramsToStore).Tables[0];

            ViewState["dt_Graph"] = dt;
        }
        catch
        {
        }
        return dt;
    }

    public DataTable GetShortFall_Data(TextBox txtDate)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[3];
            paramsToStore[0] = new SqlParameter("@DDate", SqlDbType.Date);
            paramsToStore[0].Value = txtDate.Text;
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[1].Value = "0";
            paramsToStore[2] = new SqlParameter("@StartDate", SqlDbType.Date);
            if (txtShortFallDate.Text == "")
                txtShortFallDate.Text = DateTime.Now.AddDays(-2).ToString("dd-MMM-yyyy");
            paramsToStore[2].Value = txtShortFallDate.Text;


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_ActualVsPlannedShortFall", paramsToStore).Tables[0];

        }
        catch
        {
        }
        return dt;
    }

    public DataTable GetLineWiseGraph(string compcode, TextBox txtDate, RadComboBox ddlDepart)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[3];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[0].Size = 50;
            paramsToStore[0].Value = compcode;

            paramsToStore[1] = new SqlParameter("@DAte", SqlDbType.VarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = txtDate.Text;

            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.VarChar);
            paramsToStore[2].Value = ddlDepart.SelectedValue;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectLineWiseProdForGraph", paramsToStore).Tables[0];

        }
        catch
        {
        }
        return dt;
    }

    public int GetMaxAmongPlan_Prod_ShortFall(DataTable dt, RadComboBox ddlDepart)
    {
        int max = 0;
        try
        {
            int max_Plan = Convert.ToInt32(dt.Compute("MAX(PlanQty)", ""));
            int max_Prod = Convert.ToInt32(dt.Compute("MAX(Total)", ""));
            int max_ShortFall = 0;
            if (ddlDepart.SelectedValue == "5")
            {
                if (Convert.ToInt32(dt.Compute("MAX(ShortFall)", "")) > System.Math.Abs(Convert.ToInt32(dt.Compute("MIN(ShortFall)", ""))))
                    max_ShortFall = Convert.ToInt32(dt.Compute("MAX(ShortFall)", ""));
                else
                    max_ShortFall = System.Math.Abs(Convert.ToInt32(dt.Compute("MIN(ShortFall)", "")));
            }
            if (chkbox_Shortfall.Checked == true)
            {
                if (max_Prod >= max_Plan && max_Prod >= max_ShortFall)
                    max = max_Prod;
                else if (max_Plan >= max_Prod && max_Plan >= max_ShortFall)
                    max = max_Plan;
                else
                    max = max_ShortFall;
            }
            else
            {
                if (max_Prod > max_Plan)
                    max = max_Prod;
                else
                    max = max_Plan;

            }
        }
        catch
        {
        }
        return max;
    }

    public DataTable GetSmallTooltipData(TextBox txtDate, RadComboBox ddlDepart)
    {
        DataTable dt2 = new DataTable();
        try
        {
            SqlParameter[] paramsToStore2 = new SqlParameter[3];

            paramsToStore2[0] = new SqlParameter("@DDate", SqlDbType.VarChar);
            paramsToStore2[0].Size = 15;
            paramsToStore2[0].Value = txtDate.Text;
            paramsToStore2[1] = new SqlParameter("@Depart", SqlDbType.VarChar);
            paramsToStore2[1].Size = 15;
            paramsToStore2[1].Value = ddlDepart.SelectedItem.Text;
            paramsToStore2[2] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore2[2].Size = 15;
            paramsToStore2[2].Value = "";

            dt2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelectTailorSummary", paramsToStore2).Tables[0];
            ViewState["dt2"] = dt2;
        }
        catch
        {
        }
        return dt2;
    }
    #endregion

    protected void chkbox_Cost_CheckedChanged(object sender, EventArgs e)
    {
        ShowGraph("");
    }
}