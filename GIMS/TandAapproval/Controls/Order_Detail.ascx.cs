using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Controls_Order_Detail : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        { }

        OrderDetBind(HKey_Number.Value);
    }

    public void OrderDetBind(string Key_Number)
    {

        DataTable dt = TimeNAction.GetBOMDtls(Key_Number);
        if (dt.Rows.Count > 0)
        {
            lblStyle.Text = dt.Rows[0]["STYLENO"].ToString();
            lblQty.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString() + " PCS";
            lblTQty.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString();
            lblDesc.Text = dt.Rows[0]["long_description"].ToString();
            lblsea.Text = dt.Rows[0]["season"].ToString();
            lblKeyNo.Text = Key_Number;
            lblAgeGro.Text = dt.Rows[0]["AGDesc"].ToString();
            lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
            lblBrand.Text = dt.Rows[0]["brand"].ToString();
            lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
            //            lblFabric2.Text = dt.Rows[0]["FABRIC"].ToString();
            lblQuality.Text = dt.Rows[0]["QUALITY"].ToString();
            lblSampling.Text = dt.Rows[0]["Merchant"].ToString();
            lblProd.Text = dt.Rows[0]["ProdMerchant"].ToString();
            //LblCutQty.Text = dt.Rows[0]["Cut_Qty"].ToString();


            string str1 = string.Empty;
            //   CutPer.Text = Math.Round(CutPer.Text, 0, MidpointRounding.ToEven);
            str1 = "Select  KeyNo,InvNo,Qty,convert(varchar(15),inv_DT,106) inv_DT,Carriage,Inv_Qty,Port_Loading,Freight,gsWt,ntWt,OwnVehicle  from Vw_NDOC_Ship where KeyNo = '" + Key_Number + "'";
            DataTable DTShip = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str1).Tables[0];

            GVShippingDetails.DataSource = DTShip;
            GVShippingDetails.DataBind();

            //lnBOM2.Text = "<a target ='_blank' href='bill-of-material.aspx?KeyNo=" + Key_Number + "' style ='z-index:9999;color: #ff7c00; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Bill of Material</a>";
            //lnkTrimStatus.Text = "<a target ='_blank' href='../DrillDownReport/material-status_A.aspx?keyno=" + Key_Number + "&Buyer=" + LblBuyer.Replace("&", "amp;") + "~" + LblStyle + "' style ='z-index:9999;color: #ff7c00; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Trims Status</a>";
            //lnkFabricStatus.Text = "<a target ='_blank' href='../DrillDownReport/material-status_F.aspx?keyno=" + Key_Number + "&Buyer=" + LblBuyer.Replace("&", "amp;") + "~" + LblStyle + "' style ='z-index:9999;color: #ff7c00; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Fabric Status</a>";
            //lnProdStatus.Text = "<a target ='_blank' href='../DrillDownReport/Productionstatus.aspx?keyno=" + Key_Number + "&Buyer=" + LblBuyer.ToString().Replace("&", "amp;") + "~" + LblStyle + "' style ='z-index:9999;color: #ff7c00; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Production Status</a>";
            //lnkViewBOMGV.Visible = true;
            //imgBOM2.Visible = true;



            string str2 = " SELECT Fabric,STUFF((SELECT ', ' + isnull([Print],'') +''+isnull(Colour,'')  FROM Vw_EOD_FPCQ S where S.key_number = Vw_EOD_FPCQ.key_number and  S.Fabric = Vw_EOD_FPCQ.Fabric  FOR XML PATH ('')),1,2,'') AS Color FROM Vw_EOD_FPCQ WHERE key_number = '" + Key_Number + "'  GROUP BY Fabric,key_number,LIn Order By Lin ";
            DataTable dtColor = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str2).Tables[0];
            GVFabricColor.DataSource = dtColor;
            GVFabricColor.DataBind();

            //    lblPrintColor.Text = dt.Rows[0]["FabPrint"].ToString() == "" ? dt.Rows[0]["FabColor"].ToString() : dt.Rows[0]["FabPrint"].ToString() + " <br/> " + dt.Rows[0]["FabColor"].ToString();
            lblOrderConf.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            lblFabricOrder.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            lblDelDate.Text = dt.Rows[0]["ex_factory_date1"].ToString();//.ToString("dd/MM/yyyy").Replace("-", "/");
            lblProdPremises.Text = TimeNAction.GetProdPremises(Key_Number).Rows[0][0].ToString();

            if (Convert.ToString(dt.Rows[0]["ORDER_DATE1"]) != "" && Convert.ToString(dt.Rows[0]["ex_factory_date1"]) != "")
            {

                lblTotalLead.Text = (Convert.ToDateTime(dt.Rows[0]["ex_factory_date"]).Subtract(Convert.ToDateTime(dt.Rows[0]["ORDER_DATE"]))).TotalDays.ToString();

                // lblTotalLead.Text =lblTotalLead.Text &"/"& lblTotalLead.Text 

                TimeSpan ts = new TimeSpan();
                ts = Convert.ToDateTime(lblDelDate.Text) - DateTime.Now;

                if (ts.Days < 0)
                {
                    lblTotalLead.Text = lblTotalLead.Text + "/" + " <span style='color: #FF0000;'>" + ts.Days.ToString() + "</span>";
                }
                else
                {
                    lblTotalLead.Text = lblTotalLead.Text + "/" + " <span style='color:green;'>" + ts.Days.ToString() + "</span>";

                }
            }

            string approx = "";
            if (dt.Rows[0]["Approx"].ToString().Trim() == "0")
            {
                approx = "Cnfmd.";
            }
            else
                if (dt.Rows[0]["Approx"].ToString().Trim() == "1")
                {
                    approx = "Approx";
                }

            lblAvgRate.Text = dt.Rows[0]["Avg_Rate"].ToString() + "    " + dt.Rows[0]["Currency_Type"].ToString() + "  " + approx + " ";

            //str = " Select " + dt.Rows[0]["SMV"].ToString() + "'@'+ Per_MIN_Cost + 'Eff' + FR_EFF +'% ,Targate = '(((Per_MIN_Cost / FR_EFF) * 100) * cast(" + dt.Rows[0]["SMV"].ToString() + " as float)) from Premises where Premises = '" + dt.Rows[0]["Premises"].ToString() + "' ";

            // str = "  Select cast(" + dt.Rows[0]["SMVN"].ToString() + " as varchar(5))+'@'+cast(Per_MIN_Cost as varchar(5))+' EFF '+ cast(FR_EFF as varchar(5)) +' %',' Target = '+ cast((((Per_MIN_Cost / FR_EFF) * 100) * " + dt.Rows[0]["SMV"].ToString() + ") as varchar(10))    from Premises  where Premises = '" + dt.Rows[0]["Premises"].ToString() + "' ";
            string str = "  Select cast(" + dt.Rows[0]["SMVN"].ToString() + " as varchar(5))+'@'+cast(Per_MIN_Cost as varchar(5))+' EFF '+ cast(FR_EFF as varchar(5)) +' %',' Target = '+ cast(Round(Cast((((Per_MIN_Cost / FR_EFF) * 100) * " + dt.Rows[0]["SMVN"].ToString() + ")as decimal),1) as varchar(10))    from Premises  where Premises = '" + dt.Rows[0]["Premises"].ToString() + "' ";
            DataTable dtSMV = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];

            lblsmv.Text = dtSMV.Rows[0][0].ToString();
            lblTarget.Text = dtSMV.Rows[0][1].ToString();



            string flag1 = "", flag2 = "";
            if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)))))
            {
                if (Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)) > DateTime.Now)
                {
                    flag1 = "<span style='color:#00CC00'>" + (Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                    //green
                }
                else
                {
                    flag1 = "<span style='color:Red'>" + (Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                }
            }

            if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)))))
            {
                if (Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)) > DateTime.Now)
                {
                    flag2 = "<span style='color:#00CC00'>" + (Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                    //green
                }
                else
                {
                    flag2 = "<span style='color:Red'>" + (Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                }
            }


            if (dt.Rows[0]["SpecSheetID"].ToString() != "")
            {
                imgStyle.ImageUrl = "../getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
                imgStyle2.ImageUrl = "../getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";

            }
            else
            {
                imgStyle.ImageUrl = "";
                imgStyle2.ImageUrl = "";
            }

            float SumShipped = 0;
            foreach (DataRow DT in dt.Rows)
            {
                SumShipped += Convert.ToSingle(DT["Shipped_Quantity"].ToString() == "" ? "0" : DT["Shipped_Quantity"].ToString());
            }
            //var sum = dt.AsEnumerable().Sum(x => x.Field<float>("Shipped_Quantity"));
            lblShippedQty.Text = SumShipped.ToString();
            lnkbtnShippedQty.Text = SumShipped.ToString();
            float SumCut = 0;
            foreach (DataRow DT in dt.Rows)
            {
                SumCut += Convert.ToSingle(DT["Cut_Qty"].ToString());
            }
            //var sum = dt.AsEnumerable().Sum(x => x.Field<float>("Shipped_Quantity"));
            LblCutQty.Text = SumCut.ToString();

            CutPer.Text = Convert.ToString(Math.Round((SumShipped * 100) / SumCut, 2, MidpointRounding.AwayFromZero));

            if (lblAvgRate.Text.Contains("approx"))
            {
                lblAvgRate.ForeColor = Color.Red;

            }

            lnkbtn_ShippedPer.Text = ((Convert.ToInt32(lblShippedQty.Text) * 100) / Convert.ToInt32(lblTQty.Text)).ToString() + " %";


        }
    }
    protected void lnkViewBOMGV_Click(object sender, EventArgs e)
    {


        // if (Request.QueryString["Check"].ToString() != "StyleDetail")
        //{
        string url = "../Popup/CompleteDetailPopup.aspx?Key=" + lblKeyNo.Text + "&Mode=1";
        //string url = "Popup/CompleteDetailPopup.aspx?Key=" + lblKeyNo.Text + "&Mode=1";
        string s = "window.open('" + url + "', 'popup_window', 'width=1350,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
        //}
        //else
        //{
        //    var Style_Details = LoadControl("Style_Details.ascx");
        //    string s = "10";
        //    Type T = Style_Details.GetType();
        //    MethodInfo mymethod = T.GetMethod("CallFromOtherControl");
        //    mymethod.Invoke(Style_Details, new object[] { "" });
        //}

    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        ModalPopupExtender1.Hide();
    }

    protected void lnkbtnShippedQty_Click(object sender, EventArgs e)
    {
        ModalPopupExtender1.Show();
    }
    protected void lblShippedQty_Click(object sender, EventArgs e)
    {


        string url = "../SHIP_as_PER_DPR_Popup.aspx?Key_Number=" + lblKeyNo.Text + "";
        string s = "window.open('" + url + "', 'popup_windowShipp', 'width=880,height=390,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

}