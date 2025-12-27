using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Telerik.Web.UI;
using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System.IO;

public partial class TandAapproval_ProductionDetail_IEUC : System.Web.UI.UserControl
{
    string Dept = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["UserControlID"] == "2")
        {
            ImageButton2.Visible = false;
            lblActvalue.Text = Request.QueryString["Key_Number"];
            return;
        }
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        //ProductionDetail_IEUC1.ExportToExcel(Convert.ToInt32(Request.QueryString["poProcessType"]), Request.QueryString["Key_Number"].ToString());
    }

    public void FillData(string Key_Number, string Department)
    {
        var LineNoSearch = "";
        if (Request.QueryString["LineNo"] != null)
        {
            LineNoSearch = Request.QueryString["LineNo"].ToString();

        }


        string StrChk = "";
        try
        {
            HKey_Number.Value = Key_Number;
            HDept.Value = Department;
            if (LineNoSearch == "")
                lblprocess.Text = Department + " COST";
            Dept = Department;
            string style = "";
            try
            {
                //style = ((Label)this.Page.FindControl("lbl_Style")).Text;
            }
            catch
            {
            }

            //try
            //{
            string str2 = " sp_SelectSketchData '','','','','" + Key_Number + "'";
            StrChk = str2;
            DataTable DtB = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];

            LblBuyer.Text = DtB.Rows[0]["BuyerAlias"].ToString();
            LblBuyerOther.Text = DtB.Rows[0]["BuyerAlias"].ToString();
            lblDesc.Text = DtB.Rows[0]["long_description"].ToString();
            lbl_Style.Text = DtB.Rows[0]["StyleNo"].ToString(); //Request.QueryString["styleNo"].ToString();
            lbl_StyleOther.Text = DtB.Rows[0]["StyleNo"].ToString();
            lblActvalue.Text = Key_Number;
            decimal FOB = Convert.ToDecimal(DtB.Rows[0]["FOBVal"].ToString() == "" ? "0" : DtB.Rows[0]["FOBVal"].ToString());
            //lblFOB.Text = "FOB : " + DtB.Rows[0]["FOB"].ToString();

            string str = "  Select ' @ '+ cast(Per_MIN_Cost as varchar(5))+' eff  '+ cast(FR_EFF as varchar(5)) +' %' ,Per_MIN_Cost,FR_EFF       from Premises   where CompCode = '" + DtB.Rows[0]["CompCode"].ToString() + "' ";
            DataTable dtSMV = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            decimal per_min_cost = Convert.ToDecimal(DtB.Rows[0]["Per_MIN_Cost"].ToString() == "0" ? dtSMV.Rows[0][1].ToString() : DtB.Rows[0]["Per_MIN_Cost"].ToString());
            decimal eff = Convert.ToDecimal(DtB.Rows[0]["eff"].ToString() == "0" ? dtSMV.Rows[0][2].ToString() : DtB.Rows[0]["eff"].ToString());

            lblSMV.Text = "SMV : " + DtB.Rows[0]["SMV"].ToString();
            // lblEFF.Text = "";// "@" + per_min_cost.ToString() + " eff " + eff.ToString() + " %";// DtB.Rows[0]["eff"].ToString();

            decimal a = 0;
            try
            {
                a = ((Convert.ToDecimal(DtB.Rows[0]["SMV"].ToString()) * per_min_cost) / eff) * 100;
            }
            catch
            {
            }

            lblTarget.Text = "IE Target : " + DtB.Rows[0]["BUD_IE_Target"].ToString() + " /-";
            //lblTarget.Text = "IE Target : " + Math.Round(a).ToString() + " /-";

            str = " Select Rate CM from Export_Bom_Accessory where Key_Number =  '" + Key_Number + "' and Accessory = 857 ";
            DataTable dtCM = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            lblCM.Text = "CM taken : 0";
            if (dtCM.Rows.Count > 0)
                lblCM.Text = "CM taken : " + dtCM.Rows[0][0].ToString();

            var MainKey = "0";
            if (Request.QueryString["MainKey"] != null)//|| Department.ToUpper() == "SEWING" )
            {
                MainKey = Request.QueryString["MainKey"].ToString();
            }
            string FRKeyNo = Key_Number;
            //string FRstr = "Select isnull(STUFF((SELECT ',' + ltrim(rtrim(kEY_nuMBER)) FROM   VW_FR_SubStyle    WHERE  ShippedStatus_EOD = 1 and Main_Key_Number in(Select Main_Key_Number from VW_FR_SubStyle where key_number='" + Key_Number + "'  and Main_Key_Number <> '' ) group by kEY_nuMBER FOR XML PATH('')),1,1,''),'" + Key_Number + "') KeyNos";
            if (MainKey =="1")
            {
                string FRstr = " Select STRING_AGG(Key_number,',') from VW_FR_SubStyle_New where KeySearch  = '" + Key_Number + "' and ShippedStatus = 1 Group by Key_number ";
                FRKeyNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, FRstr).ToString();

               
            }

            str = " DeliveryMnth '" + FRKeyNo + "'";
            DataTable dtDM = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dtDM.Rows.Count > 0)
                lblShipped.Text = dtDM.Rows[0][0].ToString();


            int DelQty = 0;
            str = "<table style='width:100%;float: left; font-weight: 700; padding-left: 8px; font-size:14px; color: gray' >";
            foreach (DataRow row in dtDM.Rows)
            {
                str += "<tr><td>" + row[0].ToString() + "</td><td>-</td><td style='text-align: right;'>" + row[1].ToString() + "</td></tr>";
                DelQty += Convert.ToInt32(row[1].ToString());
            }
            str += "<tr><td></td><td></td><td Style='border-top:solid; text-align: right;'>" + DelQty.ToString() + "</td></tr>";
            str += "</table>";
            lblShipped.Text = str;

            lblPeekTarget.Text = "0";



            string strSelect = "Select FabAcc,ActRate from OL_ProdutionData where Key_Number = '" + Key_Number + "' and  ISNULL(ActRate,0) <> 0 ORder BY case when FabAcc like 'Cutting%' then 0 when FabAcc like 'Emb%' then 1 when  FabAcc like 'SEWING%' then 2 when  FabAcc like 'WASHING%' then 3 when  FabAcc like 'PACKING%' then 4 when  FabAcc like 'FINISHING%' then 5 else 6 end ";
            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];

            string strCost = "<br/><br/><br/><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";
            strCost += "<tr>";
            strCost += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=4> Cost </td>";
            strCost += "</tr>";
            decimal total = 0;

            var CostShow = "1";
            if (Request.QueryString["CostShow"] != null)//|| Department.ToUpper() == "SEWING" )
            {
                CostShow = Request.QueryString["CostShow"].ToString();
            }

            if (CostShow == "1")
            {
                foreach (DataRow row in dtt.Rows)
                {
                    strCost += " <tr> ";
                    strCost += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["FabAcc"].ToString() + " </td>";
                    strCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["ActRate"].ToString()).ToString("#") + " </td>";
                    strCost += " </tr> ";
                    total += Convert.ToDecimal(row["ActRate"].ToString());
                }
                strCost += "<tr> ";
                strCost += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > Total : </td>";
                strCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > ( " + Math.Round((total * 100) / FOB).ToString("#") + "% of FOB) " + total.ToString("#") + "  </td>";
                strCost += "</tr> ";
                strCost += "</table> ";
            }
            else
            {
                strCost = "";
                foreach (DataRow row in dtt.Rows)
                {
                    total += Convert.ToDecimal(row["ActRate"].ToString());
                }
            }

            lbltotProdCost.Text = "";// "Total Prod. Cost : " + total.ToString("#") + "(" + Math.Round((total * 100) / FOB).ToString("#") + "%)";


            dtt = new DataTable();
            //strSelect = " Select * into #OrderCal from OrderCalcQty where KEY_NUMBER = '" + Key_Number + "'  ";
            //strSelect += " Select Row_Number() over (Order By S.Premises,convert(dATE,S.Plandate,106) )Srno,convert(varchar(20),S.Plandate,106) PlanDate,Department, ";
            //strSelect += "  (Select top(1) STYLENO from Style where id=(select top(1) style from export_order where KEY_NUMBER= S.Key_Number)) as 'StyleNo' , ";
            //strSelect += " S.Premises,Work_Hrs,Line_no,ProdQty Qty,DayCost Cost, cast(round(DayCost/case when ProdQty = 0 then 1 else  ProdQty end,2) as varchar(10))  Avg,(Select count(*) from ";
            //strSelect += " Export_Order where ShippedStatus  =1 and Key_Number = S.Key_Number) Status,OrderQty, ShippedQty,Other ,P.N_CompCode,isnull(PlanQty,0) PlanQty  from  LINKER.dbo.IE_Cst_Summary S inner Join #OrderCal OrderCalcQty on OrderCalcQty.Key_number = S.Key_Number inner Join PREMISES P on P.CompCode = S.Premises ";
            //strSelect += " left join (select CompCode,Key_Number,Plandate,Line,Sum(PlanQty) PlanQty from ViewProductionPlan Group By  CompCode,Key_Number,Plandate,Line) VP ";
            //strSelect += "  on VP.Key_Number = S.Key_Number and VP.[Line] = Line_no and VP.Plandate = S.PlanDate and VP.CompCode = S.Premises where ";
            //strSelect += "  S.Key_Number = '" + Key_Number + "' and case when isnull(Type,'') ='' then Department else Department +' ('+Type+')'end = '" + Department + "'   Order by S.Premises,convert(dATE,S.Plandate,106)  ";



            strSelect = " Select * into #OrderCal from OrderCalcQtySmall where KEY_NUMBER in   (Select item from Dbo.split('" + FRKeyNo + "',',')) ";

            strSelect += " Select Row_Number() over (Order By S.Premises,convert(dATE,S.Plandate,106) )Srno,convert(varchar(20),S.Plandate,106) PlanDate ";
            strSelect += " , Department";

            if (MainKey == "1")
                strSelect += " , S.StyleNo ";
            else
                strSelect += " , (Select top(1) STYLENO from Style where id=(select top(1) style from export_order where KEY_NUMBER= S.Key_Number)) as 'StyleNo'  ";
            strSelect += " , S.Premises,Work_Hrs,Line_no,sum(ProdQty) Qty,sum(DayCost) Cost,sum(S.OtherCost) OtherCost";
            strSelect += "      , cast(round((sum(DayCost)+sum(S.OtherCost))/case when sum(ProdQty) = 0 then 1 else  sum(ProdQty) end,2) as varchar(10))  Avg ";
            strSelect += "      ,(Select count(*) from  Export_Order where ShippedStatus  =1 and Key_Number = S.Key_Number) Status ";
            strSelect += "     ,(Select Sum(OrderQty) OrderQty  from  #OrderCal where KEY_NUMBER   in(Select item from Dbo.split('" + FRKeyNo + "',','))  ) OrderQty ";
            strSelect += "     ,(Select sum(ShippedQty) ShippedQty from  #OrderCal where KEY_NUMBER   in(Select item from Dbo.split('" + FRKeyNo + "',','))  ) ShippedQty ";

            // strSelect += "      , OrderQty, ShippedQty";
            strSelect += " ,Other ,P.N_CompCode,(isnull(PlanQty,0)) PlanQty1   ";

            //strSelect += " ,round(Per_OP * (sum(S.Emp_Count_OP_Per*WH_Hrs) + sum(S.Emp_Count_OP_OT_Per* OT_HRS) ),0)  PlanQty ";
            strSelect += " ,S.PlanPcs PlanQty ";
            strSelect += "  ,sum(S.Emp_Count_OP_Per) opt, sum(S.Emp_Count_HL_Per) Helper  ";
            strSelect += " 	 , sum(S.Emp_Count_CH_Per + S.Emp_Count_PM_Per + S.Emp_Count_RC_Per + S.Emp_Count_QC_Per + S.Emp_Count_OH_Per) Others   ";
            //strSelect += " 	 , case when isnull(sum(ProdQty),0) > 0 and isnull(SMV,0) > 0 and Department = 'SEWING' then round(sum(ProdQty)*100/((Work_Hrs* case when isnull(sum(S.Emp_Count_OP_Per),0) > 0 then isnull(sum(S.Emp_Count_OP_Per),0) else  1 end *60)/SMV),0) else 0 end ActEff";
            strSelect += " 	 , case when isnull(sum(ProdQty),0) > 0 and isnull(SMV,0) > 0 and Department = 'SEWING' then round(sum(ProdQty)*100/(((WH_Hrs* case when isnull(sum(S.Emp_Count_OP_Per),0) > 0 then isnull(sum(S.Emp_Count_OP_Per),0) else  1 end *60)	+ (OT_HRS* case when isnull(sum(S.Emp_Count_OP_OT_Per),0) > 0 then isnull(sum(S.Emp_Count_OP_OT_Per),0) else  1 end *60))/SMV),0) else 0 end ActEff ";
            strSelect += " 	 ,S.Shift       ";
            strSelect += "  , case when isnull(SMV,0) > 0 and Department = 'SEWING' then round(sum(ProdQty) Over (Partition By S.Key_Number) *100/ sum(( (WH_Hrs* case when isnull((S.Emp_Count_OP_Per),0) > 0 then isnull((S.Emp_Count_OP_Per),0) else  1 end *60) + (OT_HRS* case when isnull((S.Emp_Count_OP_OT_Per),0) > 0 then isnull((S.Emp_Count_OP_OT_Per),0) else  1 end *60))/SMV) Over (Partition By S.Key_Number),0)  else 0 end TotalActEff ";
            strSelect += "  from  Vw_IE_Cst_Summary_Cost S  ";
            strSelect += "      inner Join #OrderCal OrderCalcQty on OrderCalcQty.Key_number = S.Key_Number  ";
            strSelect += "      inner Join PREMISES P on P.CompCode = S.Premises   ";
            strSelect += "      Left Join VW_FR_Style FR on FR.Key_Number = S.Key_Number   ";
            strSelect += "      left join (select CompCode,Key_Number,Plandate,Line,Sum(PlanQty) PlanQty	,(sum(PlanQty )/ sum(Hrs * No_Of_Operator)) Per_OP  ";
            strSelect += " 		            from ViewProductionPlan  ";
            strSelect += " 	            Group By  CompCode,Key_Number,Plandate,Line) VP   on VP.Key_Number = S.Key_Number and VP.[Line] = Line_no  ";
            strSelect += " 		            and VP.Plandate = S.PlanDate and VP.CompCode = S.Premises  ";
            strSelect += " where 1=1 ";
            if (MainKey == "1")
                strSelect += " and S.Key_Number in(Select item from Dbo.split('" + FRKeyNo + "',','))";
            else
                strSelect += " and S.Key_Number = '" + Key_Number + "' ";
            strSelect += " and case when isnull(Type,'') ='' then Department else Department +' ('+Type+')'end ='" + Department + "'   ";
            if (LineNoSearch != "")
                strSelect += " and Line_no	= '" + LineNoSearch + "'";

            strSelect += " Group by S.Key_Number,S.Plandate,Department, S.Premises,Work_Hrs,Line_no, OrderQty, ShippedQty,Other ,P.N_CompCode,PlanQty,SMV,S.Shift  ,Per_OP ";
            strSelect += "  	,ProdQty,Emp_Count_OP_Per ,Emp_Count_OP_Per,Work_Hrs,Emp_Count_OP_OT_Per,OT_HRS,WH_Hrs,S.PlanPcs ";
            if (MainKey == "1")
                strSelect += " , S.StyleNo ";
            strSelect += "  Order by S.Premises,convert(dATE,S.Plandate,106)  ";

            StrChk = strSelect;
            //strSelect += "  S.Key_Number = '" + Key_Number + "' and Department =  case when '" + Department + "' like 'EMBROIDERY%' then 'EMBROIDERY' else '" + Department + "' end  Order by Premises,convert(dATE,Plandate,106)  ";
            dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, strSelect).Tables[0];

            if (dtt.Rows.Count > 0)
            {
                lblPeekTarget.Text = dtt.Compute("MAX(PlanQty)", null).ToString();
                lblAchieved.Text = "Achieved : " + dtt.Compute("MAX(Qty)", null).ToString();
                HdataChk.Value = "1";
            }

            DataTable Dt = AddTotalRow(dtt);
            //DataTable Dt = dtt;
            //Label lbl_StyleNo = new Label();
            try
            {
                //   lbl_StyleNo = (Label)this.Parent.FindControl("lbl_Style");
                lbl_Style.Text = Dt.Rows[0]["StyleNo"].ToString();
                style = lbl_Style.Text;
            }
            catch
            {
            }

            str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;'> ";
            str += "<tr><td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  > Premises  </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > S.No  </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width:80px' > Date </td> ";
            if (MainKey == "1")
                str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width:80px' > Style </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Tailor </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Helper </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Others </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;' > WH </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Eff. </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Line No </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Target </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width:80px' > Other </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Cost </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Other Cost </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Qty </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Avg Cost</td> ";
            str += "</tr><tr> ";

            string Premises = "";
            string PDate = "";
            string LineNO = "";
            string LineArray = "";
            HTotCost.Value = "0";
            HTotOtherCost.Value = "0";
            hTotQty.Value = "0";
            int DateCount = 1;
            string TotalEff = "";
            if (Dt.Rows.Count > 0)
            {
                string ppt = "http://" + Request.Url.Authority;
                string Path = ppt + "/Production/Report/ManPowerStatus/ProductionManPowerStatus.aspx";
                string URL_EmpDetail = "javascript:window.open('" + Path + "?Dept=" + Dept + "";

                //         string URL_EmpDetail = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=" + Dept + "";

                for (int i = 0; i < Dt.Rows.Count; i++)
                {

                    if (i != 0)//Grouping of Permises(Rowspan exculde first row)
                    {
                        if (Dt.Rows[i]["Premises"].ToString() == Premises)//Grouping of Permises                        
                        {
                            str += "<tr>  ";
                        }
                        else
                        {
                            Premises = Dt.Rows[i]["Premises"].ToString();
                            LineNO = Dt.Rows[i]["Line_no"].ToString();
                            DataView dv = new DataView(Dt);//For getting Grouping row count
                            dv.RowFilter = "Premises='" + Premises + "'";
                            string rowspan_count = "";
                            if (LineNO.Trim() != "<b>Total</b>" && LineNO.Trim() != "<b>Grand Total</b>" && LineNO.Trim() != "<b>(Extra 20%)</b>" && LineNO.Trim() != "<b>Total Cost</b>")
                            {
                                rowspan_count = dv.Count.ToString();
                                str += "<tr >";
                                if (rowspan_count == "0")
                                    str += " <td style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["N_CompCode"].ToString() + " </td> ";
                                else
                                    str += " <td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["N_CompCode"].ToString() + " </td> ";

                            }
                            else if (LineNO.Trim() == "<b>Total</b>")
                            {
                                rowspan_count = "1";
                                str += "<tr style='background:#bfacba' >";
                                str += " <td  rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px;' >  " + Dt.Rows[i]["N_CompCode"].ToString() + " </td> ";

                                HTotCost.Value = (Convert.ToInt64(HTotCost.Value) + Convert.ToInt64(Dt.Rows[i]["Cost"])).ToString();
                                HTotOtherCost.Value = (Convert.ToInt64(HTotOtherCost.Value) + Convert.ToInt64(Dt.Rows[i]["OtherCost"])).ToString();
                                hTotQty.Value = (Convert.ToInt64(hTotQty.Value) + Convert.ToInt64(Dt.Rows[i]["Qty"])).ToString();

                            }

                            else
                            {
                                rowspan_count = "1";
                                str += "<tr style='background:#bfbbbb' >";
                                str += " <td  rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px;' >  " + Dt.Rows[i]["N_CompCode"].ToString() + " </td> ";

                            }


                        }
                    }

                    else
                    {
                        Premises = Dt.Rows[i]["Premises"].ToString();
                        LineNO = Dt.Rows[i]["Line_no"].ToString();
                        DataView dv = new DataView(Dt);//For getting Grouping row count
                        dv.RowFilter = "Premises='" + Premises + "'";
                        string rowspan_count = "";
                        rowspan_count = dv.Count.ToString();
                        str += " <td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["N_CompCode"].ToString() + " </td> ";

                        TotalEff = Dt.Rows[i]["TotalActEff"].ToString();

                    }

                    str += "  <td  style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["Srno"].ToString() + " </td>";

                    if (PDate != Dt.Rows[i]["PlanDate"].ToString())
                    {
                        PDate = Dt.Rows[i]["PlanDate"].ToString();

                        DataView dv = new DataView(Dt);//For getting Grouping row count
                        dv.RowFilter = "Premises='" + Premises + "' and PlanDate = '" + PDate + "'";
                        if (dv.Count == 1 || dv.Count == 0)
                        {
                            str += "  <td style='border:1px solid black;  padding-right:5px; width:70px' align='left' > <a herf=\"#\" onClick=\"" + URL_EmpDetail + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises=" + Dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=" + lbl_Style.Text + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + Dt.Rows[i]["PlanDate"].ToString() + "</a>";//" + Dt.Rows[i]["PlanDate"].ToString();
                            if (DateCount != 1 && Dt.Rows[i]["Line_no"].ToString().Trim() != "<b>Total</b>")
                                str += " <br/> <span style='Color:red;text-align:center'  > 1 </span>";
                            str += "</td>";

                            //str += "  <td style='border:1px solid black;  padding-right:5px; width:70px' align='left' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises=" + Dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=" + lbl_Style.Text + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + Dt.Rows[i]["PlanDate"].ToString() + "</a>"; ;
                            //if (DateCount != 1 && Dt.Rows[i]["Line_no"].ToString().Trim() != "<b>Total</b>")
                            //    str += "<br/> <span style='Color:red;text-align:center'  > 1 </span>";
                            //str += "</td>";
                            DateCount = 1;
                        }
                        else
                        {
                            str += "  <td rowspan=" + dv.Count.ToString() + " style='border:1px solid black;  padding-right: 5px; width:70px' align='left' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises=" + Dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=" + lbl_Style.Text + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + Dt.Rows[i]["PlanDate"].ToString() + "</a>";//" + Dt.Rows[i]["Line_no"].ToString() + "
                            if (DateCount != dv.Count && Dt.Rows[i]["Line_no"].ToString().Trim() != "<b>Total</b>")
                                str += "<br/> <span style='Color:red;text-align:center'  >" + dv.Count.ToString() + "</span>";
                            str += "</td>";
                            DateCount = dv.Count;
                        }
                    }
                    string styleColor = String.Empty;
                    if ((!LineArray.Contains(Dt.Rows[i]["Line_no"].ToString())) && Dt.Rows[i]["Line_no"].ToString().Trim() != "<b>Total</b>")
                    {
                        styleColor = " background:#bfbbbb;Color:red; ";// Color:red;  font-weight:bold ";
                    }
                    if (MainKey == "1")
                        str += "  <td  style='border:1px solid black;  padding-left: 5px;' align='left' > " + Dt.Rows[i]["StyleNo"].ToString() + "</td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + Dt.Rows[i]["opt"].ToString() + "</td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + Dt.Rows[i]["Helper"].ToString() + "</td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + Dt.Rows[i]["Others"].ToString() + "</td>";

                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + Dt.Rows[i]["Work_Hrs"].ToString() + "</td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + Dt.Rows[i]["ActEff"].ToString() + "</td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px; " + styleColor + " ' align='right'  > " + Dt.Rows[i]["Line_no"].ToString() + "</td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + Dt.Rows[i]["PlanQty"].ToString() + "</td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='Left' > " + Dt.Rows[i]["Other"].ToString() + "</td>";


                    string COSTPath = ppt + "/Production/Report/ManpowerCostDetail/Default.aspx";

                    string COST_CompletePath = "javascript:window.open('" + COSTPath + "?Dept=" + Dept + "";

                    COST_CompletePath = "<a herf=\"#\" onClick=\"" + COST_CompletePath + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises="
                        + Dt.Rows[i]["Premises"].ToString() + "&Lineno=" + Dt.Rows[i]["Line_no"].ToString() + "&Shift=" + Dt.Rows[i]["Shift"].ToString() + "&KeyNo=" + Key_Number + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  "
                        + Dt.Rows[i]["Cost"].ToString() + "</a>";

                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > <u> " + COST_CompletePath + " </u> </td>";

                    styleColor = "";
                    if (int.Parse(lblPeekTarget.Text == "" ? "0" : lblPeekTarget.Text) <= int.Parse(Dt.Rows[i]["Qty"].ToString()))
                    {
                        styleColor = " background:#bfbbbb; ";// Color:red;  font-weight:bold "; Other
                    }

                    COST_CompletePath = "javascript:window.open('" + COSTPath + "?Dept=" + Dept + "";
                    COST_CompletePath = "<a herf=\"#\" onClick=\"" + COST_CompletePath + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises="
                        + Dt.Rows[i]["Premises"].ToString() + "&Lineno=" + Dt.Rows[i]["Line_no"].ToString() + "&Shift=" + Dt.Rows[i]["Shift"].ToString() + "&Other=1&KeyNo=" + Key_Number + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  "
                        + Dt.Rows[i]["OtherCost"].ToString() + "</a>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px; text-align:right; ' > <u>" + COST_CompletePath + "</u> </td>";

                    str += "  <td  style='border:1px solid black;  padding-right: 5px; " + styleColor + "' align='right' > " + Dt.Rows[i]["Qty"].ToString() + " </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px;text-align:right' > " + Dt.Rows[i]["AVg"].ToString() + " </td></tr>";

                    LineArray += "," + Dt.Rows[i]["Line_no"].ToString();



                }

                lblEFF.Text = "Eff : " + TotalEff + "%";

                AddTotalCostRow(Dt);
                decimal Gtot = 0;
                if (LineNoSearch == "")
                {
                    str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    if (MainKey == "1")
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > <b>Total produced </b></td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HTotCost.Value + "  </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HTotOtherCost.Value + "  </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + hTotQty.Value + " </td>";

                    var ProdCost = Math.Round((Convert.ToDecimal(HTotCost.Value) + Convert.ToDecimal(HTotOtherCost.Value)) / (Convert.ToDecimal(hTotQty.Value) == 0 ? 1 : Convert.ToDecimal(hTotQty.Value)), 0);
                    //if (HShipqty.Value == "0")
                    // {
                    str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + ProdCost + "</td>";
                    // }
                    //     else
                    // str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > </td>";

                    lblSewingCostInHouse.Text = "Prod. Cost : " + ProdCost;

                    str += "</tr>";
                    str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    if (MainKey == "1")
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                    str += "  <td  style='border:1px solid black; padding-right: 5px;' align='right' > </td>";
                    str += "  <td  style='border:1px solid black; padding-right: 5px;' align='right' ></td>";
                    str += "  <td  style='border:1px solid black; padding-right: 5px;' align='right' > </td>";
                    str += "  <td  style='border:1px solid black; padding-right: 5px;' align='right' > </td>";
                    str += "  <td  style='border:1px solid black; padding-right: 5px;' align='right' > </td></tr>";

                    float OtherCost = 0, OtherQty = 0;


                    if (Department == "SEWING")
                    {

                        strSelect = "  SP_JoBWORK '" + Key_Number + "','SEWING (J)','B' ";
                        DataTable dtt_Jobwork = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];
                        if (dtt_Jobwork.Rows.Count > 0)
                        {
                            OtherCost = float.Parse(dtt_Jobwork.Compute("Sum(Inv_Amt)", null).ToString() == "" ? "0" : dtt_Jobwork.Compute("Sum(Inv_Amt)", null).ToString());
                            OtherQty = float.Parse(dtt_Jobwork.Compute("Sum(Qty)", null).ToString() == "" ? "0" : dtt_Jobwork.Compute("Sum(Qty)", null).ToString());
                        }

                        strSelect = "  SP_JoBWORK '" + Key_Number + "','SEWING (J)','N' ";
                        dtt_Jobwork = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];
                        if (dtt_Jobwork.Rows.Count > 0)
                        {
                            OtherCost += float.Parse(dtt_Jobwork.Compute("Sum(Amount)", null).ToString() == "" ? "0" : dtt_Jobwork.Compute("Sum(Amount)", null).ToString());
                            OtherQty += float.Parse(dtt_Jobwork.Compute("Sum(Qty)", null).ToString() == "" ? "0" : dtt_Jobwork.Compute("Sum(Qty)", null).ToString());
                        }

                    }

                    if (OtherCost > 0)
                    {
                        str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px;'> </td>";
                        if (MainKey == "1")
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='left' > </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' ><b>Job Work Cost  </b> </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' >" + OtherCost + " </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > </td>";
                        //str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + OtherQty + "  </td>";
                        //str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + Math.Round((OtherCost / OtherQty), 0) + " </td></tr>";
                    }

                    if (HShipqty.Value != "0")
                    {
                        str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px;'> </td>";
                        if (MainKey == "1")
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='left' > </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' ><b>Shipped Qty  </b> </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' >" + (Convert.ToDecimal(HTotCost.Value) + Convert.ToDecimal(OtherCost)) + " </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' >" + HTotOtherCost.Value + " </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' >" + HShipqty.Value + " </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px;' align='right' > " + Math.Round((Convert.ToDecimal(HTotCost.Value) + Convert.ToDecimal(HTotOtherCost.Value) + Convert.ToDecimal(OtherCost)) / Convert.ToDecimal(HShipqty.Value), 0) + " </td></tr>";
                    }


                    //str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    //str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                    ////str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b> Extra(20%) on above</b> </td>";
                    //str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b> Extra(16%) on above</b> </td>";

                    //decimal ExtraTot = 0;
                    //ExtraTot = Math.Round((Convert.ToDecimal(HTotCost.Value) * 16) / 100, 0);
                    //str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + ExtraTot + " </td>";
                    //str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    //if (HShipqty.Value != "0")
                    //{
                    //    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HShipqty.Value + "   </td>";
                    //    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(ExtraTot / Convert.ToDecimal(HShipqty.Value), 0) + " </td>";
                    //}
                    //else
                    //{
                    //    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + Hprod.Value + "   </td>";
                    //    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(ExtraTot / (Convert.ToDecimal(Hprod.Value) == 0 ? 1 : Convert.ToDecimal(Hprod.Value)), 0) + " </td>";
                    //}
                    //str += " </tr>";

                    if (HFCPcs.Value != "0")
                    {
                        str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                        if (MainKey == "1")
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                        str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Fix cost per pcs</b> </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                        str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + HFCPcs.Value + "</td></tr>";
                    }

                    str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                    if (MainKey == "1")
                        str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                    str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Avg.</b> </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";

                    if (HShipqty.Value != "0")// && Convert.ToDecimal(HShipqty.Value) <= Convert.ToDecimal(hTotQty.Value))                    
                        Gtot = Math.Round((Convert.ToDecimal(HTotOtherCost.Value) + Convert.ToDecimal(HTotCost.Value) + Convert.ToDecimal(OtherCost)) / Convert.ToDecimal(HShipqty.Value), 0);
                    else
                    {
                        if (hTotQty.Value != "0")
                            Gtot = Math.Round((Convert.ToDecimal(HTotOtherCost.Value) + Convert.ToDecimal(HTotCost.Value) + Convert.ToDecimal(OtherCost)) / Convert.ToDecimal(hTotQty.Value), 0);
                    }
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + (Gtot + Convert.ToDecimal(HFCPcs.Value)) + " </td></tr>";


                    if (HFCPcs.Value == "0" && Department.Contains("FINISHING"))
                    {
                        strSelect = " Select * from Ol_ProdutionData where Key_Number ='" + Key_Number + "' and FabAcc ='Finishing (J)'  ";
                        DataTable dtt_F_Jobwork = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];
                        if (dtt_F_Jobwork.Rows.Count > 0)
                        {
                            str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                            if (MainKey == "1")
                                str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Job work Cost</b> </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToSingle(dtt_F_Jobwork.Rows[0]["ActRate"].ToString()).ToString("######") + "</td>";
                            str += " </tr>";

                            str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                            if (MainKey == "1")
                                str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; padding-left: 10px;' >   </td>";
                            str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Total</b> </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
                            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + (Convert.ToSingle(Gtot) + Convert.ToSingle(dtt_F_Jobwork.Rows[0]["ActRate"].ToString())).ToString("######") + "</td>";
                            str += " </tr>";

                        }
                    }

                    str += " </table>";//<span style='width:100%;text-align:right;font: normal 12px Arial, Helvetica, sans-serif;float: right;' > <b> 16% includes pf @ 6% + esi @ 4% + bonus @ 4% + (Leave + Gratuity) @ 2%</b> </span>               ";



                    string qry = "   Select Premises, Key_Number, Line_no, ProdQty  into #TempCost from Vw_IE_Cst_Summary_Cost  where Key_Number  in(Select item from Dbo.split('" + FRKeyNo + "', ','))  and Department = '" + Department + "' ";
                    qry += "   Select PR.N_CompCode,  (select Count(distinct Line_no) from #TempCost T where T.Premises = I.Premises and T.Line_no		<> 'FIXED-OPT') LineCount ";
                    qry += " ,Count(*) Over(partition by PR.N_CompCode) GroupCnt ,ROW_NUMBER() Over(partition by PR.N_CompCode Order by PR.N_CompCode) RowNo ,S.STYLENO,sum(ProdQty) Qty ";
                    qry += " from #TempCost I  ";
                    qry += " 	Left Join EXPORT_ORDER EO on EO.KEY_number = I.Key_number ";
                    qry += "     Left Join STYLE S on EO.Style = S.id";
                    qry += "     left join PREMISES PR on I.Premises = PR.CompCode";
                    qry += " Group by N_CompCode,S.STYLENO,I.Premises";
                    qry += " Order by 2";

                    DataTable dtt_Su = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, qry).Tables[0];
                    str += "<br/><br/><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;'> ";
                    str += "<tr><td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'   align='left'  > Premises  </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;' align='right'  > Line Count  </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-left: 2px;font-weight: bold;'  align='left'   > Style </td> ";
                    str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  align='right'   > Qty </td> </tr> ";
                    foreach (DataRow row in dtt_Su.Rows)
                    {
                        str += "<tr> ";
                        if (row["RowNo"].ToString() == "1")
                        {
                            str += " <td style='border:1px solid black; padding-left: 2px;' align='left' rowspan=" + row["GroupCnt"].ToString() + " >  " + row["N_CompCode"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 2px;' align='right'  rowspan=" + row["GroupCnt"].ToString() + "  >  " + row["LineCount"].ToString() + " </td> ";
                        }
                        str += " <td style='border:1px solid black; padding-left: 2px;' align='left'   >  " + row["STYLENO"].ToString() + " </td> ";
                        str += " <td style='border:1px solid black; padding-right: 2px;'  align='right'  >  " + row["Qty"].ToString() + " </td> ";
                        str += "</tr>";
                    }
                    str += "</table>";

                    if (Department.ToUpper() == "SEWING")
                        DvdPop.Visible = true;
                    else
                        DvdPopOther.Visible = true;

                    if (Request.QueryString["detail"] == null)//|| Department.ToUpper() == "SEWING" )
                    {

                        str += strCost;

                        if (CostShow == "1")
                        {
                            strSelect = "  sp_SelectOrderSummaryDetail '" + FRKeyNo + "'";
                            dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];


                            str += "<br/><br/><br/><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";
                            str += "<tr>";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=9> Shipping Details </td>";
                            str += "</tr>";
                            str += "<tr> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 100px;' > Invoice No.  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 150px;' > Challan  No  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Rate  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Conv. Rate  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Qty  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Invoice Value(INR)  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Type  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Discount Remark  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Discount </td> ";
                            str += "</tr> ";
                            total = 0;
                            decimal Invvalue = 0;
                            decimal Discount = 0;
                            foreach (DataRow row in dtt.Rows)
                            {
                                str += "<tr> ";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["InvNo"].ToString() + " </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Ch_Ord_NO"].ToString() + " <br/> " + row["Ch_ord_dt"].ToString() + " </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["rate"].ToString() + " " + row["Curr"].ToString() + " </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["cur_rt"].ToString() + " </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Qty"].ToString() + " </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["InvoiceAmt"].ToString() + " </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Type"].ToString() + " </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Discount_remarks"].ToString() + " </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Discount"].ToString() + " </td>";
                                str += "</tr> ";
                                total += Convert.ToDecimal(row["Qty"].ToString());
                                Invvalue += Convert.ToDecimal(row["InvoiceAmt"].ToString());
                                Discount += Convert.ToDecimal(row["Discount"].ToString() == "" ? "0" : row["Discount"].ToString());
                            }

                            str += "<tr> ";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
                            str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='left'> Total : </td>";
                            str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right'>  " + Math.Round(total).ToString() + " </td>";
                            str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right'>  " + Math.Round(Invvalue).ToString() + "  </td>";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(Discount).ToString() + " </td>";
                            str += "</tr> ";

                            str += "</table> ";
                        }


                        //str += "<br/><br/><br/><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";
                        //str += "<tr>";
                        //str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=4> Shipping Details </td>";
                        //str += "</tr>";
                        //str += "<tr> ";
                        //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Challan Order Date  </td> ";
                        //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Challan Order No  </td> ";
                        //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Invoice No.  </td> ";
                        ////str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Invoice Date  </td> ";


                        //str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Qty  </td> ";
                        //str += "</tr> ";
                        //total = 0;
                        //foreach (DataRow row in dtt.Rows)
                        //{
                        //    str += "<tr> ";
                        //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["CH_ord_DT"].ToString() + " </td>";
                        //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Ch_ord_no"].ToString() + " </td>";

                        //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Invno"].ToString() + " </td>";
                        //    //str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["InvDt"].ToString() + " </td>";


                        //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Qty"].ToString() + " </td>";
                        //    str += "</tr> ";
                        //    total += Convert.ToDecimal(row["Qty"].ToString());
                        //}

                        //str += "<tr> ";
                        //str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' colspan=2>  </td>";
                        //str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > Total : </td>";
                        //str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(total).ToString() + " </td>";
                        //str += "</tr> ";

                        //str += "</table> ";

                        int op = 0;

                        if (Request.QueryString["Fabric"] != null)
                        {
                            if (Request.QueryString["Fabric"].ToString() == "0")
                            {
                                op = 1;
                            }
                        }

                        if (op == 0)
                        {
                            strSelect = " SP_OL_BindMainFabricData '" + Key_Number + "'";

                            DataSet DS = new DataSet();

                            DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect);

                            str += "<br/><br/><br/><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";
                            str += "<tr>";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=5> Fabric Details </td>";
                            str += "</tr>";
                            str += "<tr> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left; width:10px' > SrNo.  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width:150px' > GRN Date  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left; width:290px' > Item  </td> ";
                            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left; width:90px' > Party Name  </td> ";


                            str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:left; width:50px' > Rec Qty  </td> ";
                            str += "</tr> ";
                            total = 0;
                            string CheckGRNDate = String.Empty;
                            int Loop = 0;
                            DataView dvGrn = DS.Tables[0].DefaultView;
                            string CheckVendor = "";

                            string OldFabric = "";
                            string OldPrint = "";
                            string OldColour = "";
                            string OldQuality = "";

                            foreach (DataRow row in DS.Tables[0].Rows)
                            {

                                str += "<tr> ";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["SRNO"].ToString() + " </td>";
                                //if (Loop==0)
                                //str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' rowspan=" + countRowspan + "> " + row["GrnDate"].ToString() + " </td>";

                                if (CheckGRNDate != row["GrnDate"].ToString())
                                {
                                    CheckGRNDate = row["GrnDate"].ToString();
                                    dvGrn.RowFilter = "GrnDate='" + CheckGRNDate + "'";
                                    int countRowspan = dvGrn.ToTable().Rows.Count;

                                    if (countRowspan == 1)
                                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["GrnDate"].ToString() + " </td>";
                                    else
                                        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' rowspan=" + countRowspan + "> " + row["GrnDate"].ToString() + " </td>";

                                }

                                string Item = "";

                                if (row["FABRIC"].ToString() != "" && OldFabric != row["FABRIC"].ToString())
                                {
                                    Item += row["FABRIC"].ToString();
                                    OldFabric = row["FABRIC"].ToString();
                                    OldPrint = "";
                                    OldColour = "";
                                    OldQuality = "";
                                }

                                Item += " " + row["Print"].ToString();
                                Item += " " + row["Colour"].ToString();
                                Item += " " + row["Quality"].ToString();
                                //if (row["Print"].ToString() != "" && OldPrint != row["Print"].ToString())
                                //{
                                //    Item += row["Print"].ToString();
                                //    OldPrint = row["Print"].ToString();
                                //    OldColour = "";
                                //    OldQuality = "";
                                //}

                                //if (row["Colour"].ToString() != "" && OldColour != row["Colour"].ToString())
                                //{
                                //    Item += row["Colour"].ToString();
                                //    OldColour = row["Colour"].ToString();
                                //    OldQuality = "";
                                //}

                                //if (row["Quality"].ToString() != "" && OldQuality != row["Quality"].ToString())
                                //{
                                //    Item += row["Quality"].ToString();
                                //    OldQuality = row["Quality"].ToString();
                                //}

                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + Item + " </td>";


                                if (CheckVendor != row["Vendor"].ToString())
                                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Vendor"].ToString() + " </td>";
                                else
                                    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > </td>";
                                CheckVendor = row["Vendor"].ToString();

                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["RecvdQty"].ToString() + " </td>";
                                str += "</tr> ";
                                total += Convert.ToDecimal(row["RecvdQty"].ToString());
                                Loop += 1;
                            }

                            str += "<tr> ";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' colspan=3>  </td>";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > Total : </td>";
                            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(total).ToString() + " </td>";
                            str += "</tr> ";
                            if (DS.Tables[1].Rows[0]["Debit_Qty"].ToString() != "")
                            {
                                str += "<tr> ";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' colspan=3>  </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'><b> Debit :</b> </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > <b>" + DS.Tables[1].Rows[0]["Debit_Qty"].ToString() + " </b></td>";
                                str += "</tr> ";

                                str += "<tr> ";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' colspan=3>  </td>";
                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='left;' > <b>Grand Total : </b></td>";
                                float BalQty = float.Parse(Math.Round(total).ToString()) - float.Parse(DS.Tables[1].Rows[0]["Debit_Qty"].ToString());

                                str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > <b>" + BalQty + "</b> </td>";
                                str += "</tr> ";

                            }
                            str += "</table> ";
                        }
                    }
                }
                //////
                lblPeekTarget.Text = "Peak Target : " + lblPeekTarget.Text;
                Literal1.Text = str;
                lblActvalue.Text = "As Per Shipped Qty : " + (Gtot + Convert.ToDecimal(HFCPcs.Value)).ToString();


                // string strS = "Select  FR_StyleNO   FR_StyleNO from VW_FR_Style   where Key_Number = '" + Key_Number + "'   ";
                string strS = " Select ROW_NUMBER() Over(Order by Key_number) RowID, Key_number Keyno, FR_StyleNO    from VW_FR_SubStyle V where V.Main_Key_Number in (Select F.Main_Key_Number from VW_FR_SubStyle F where F.Key_Number =  '" + Key_Number + "' ) " +
                    "Group by Key_number ,FR_StyleNO  ";
                DataTable dtS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strS).Tables[0];
                if (dtS.Rows.Count > 1)
                    lblFRStyle.Text = "FR Style : " + dtS.Rows[0]["FR_StyleNO"].ToString();

            }


        }
        catch
        {
            string ty = StrChk;
        }
    }

    public void AddLastRow(DataTable dt)
    {
        float totAvg = 0;
        DataRow dr_Total = dt.NewRow();

        #region Set Initial Value To Cells
        try
        {
            dr_Total["Line_no"] = "<B>Total<B>";
        }
        catch
        {
        }
        try
        {
            dr_Total["Line_No"] = "";
        }
        catch
        { }

        try
        { dr_Total["Cost"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["OtherCost"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["Qty"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["AVg"] = "0"; }
        catch
        {
        }
        try
        {
            dr_Total["PlanQty"] = "0";
        }
        catch
        { }


        #endregion
        dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

        int Count = dt.Rows.Count;
        for (int i = 0; i < Count - 1; i++)
        {
            #region set Total Qty row values
            try
            {
                dt.Rows[Count - 1]["Line_No"] = "<b>Total</b>";
            }
            catch
            {
            }

            try
            {
                dt.Rows[Count - 1]["Cost"] = (Convert.ToInt32(dt.Rows[Count - 1]["Cost"]) + Convert.ToInt32(dt.Rows[i]["Cost"])).ToString();
            }
            catch
            {
            }

            try
            {
                dt.Rows[Count - 1]["OtherCost"] = (Convert.ToInt32(dt.Rows[Count - 1]["OtherCost"]) + Convert.ToInt32(dt.Rows[i]["OtherCost"])).ToString();
            }
            catch
            {
            }

            try
            {
                dt.Rows[Count - 1]["Qty"] = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();
            }
            catch
            {
            }

            try
            {
                dt.Rows[Count - 1]["PlanQty"] = (Convert.ToInt32(dt.Rows[Count - 1]["PlanQty"]) + Convert.ToInt32(dt.Rows[i]["PlanQty"])).ToString();
            }
            catch
            {
            }
            try
            {
                totAvg += float.Parse(dt.Rows[i]["AVg"].ToString());
                // dt.Rows[Count - 1]["AVg"] = ((Convert.ToInt32(dt.Rows[Count - 1]["AVg"]) + Convert.ToInt32(dt.Rows[i]["AVg"]) )).ToString();
            }
            catch
            {
            }

            #endregion
        }

        float Qty = float.Parse(dt.Rows[Count - 1]["Qty"].ToString()) == 0 ? 1 : float.Parse(dt.Rows[Count - 1]["Qty"].ToString());
        dt.Rows[Count - 1]["AVg"] = Math.Round(((float.Parse(dt.Rows[Count - 1]["Cost"].ToString()) + float.Parse(dt.Rows[Count - 1]["OtherCost"].ToString())) / Qty), 2);

    }
    public DataTable AddTotalRow(DataTable dt)
    {
        DataTable dt_merged = new DataTable();
        try
        {
            DataTable dt_uniqe = new DataTable();
            dt_uniqe = dt.DefaultView.ToTable(true, "Premises");

            for (int j = 0; j < dt_uniqe.Rows.Count; j++)
            {

                DataView dv = new DataView(dt);
                dv.RowFilter = "Premises='" + dt_uniqe.Rows[j]["Premises"].ToString() + "'";
                DataTable dt_filtered = dv.ToTable();
                AddLastRow(dt_filtered);
                dt_merged.Merge(dt_filtered);

            }
        }
        catch
        {
        }
        return dt_merged;
    }
    public void AddGranTotalRow(DataTable dt)
    {
        DataRow dr_Total = dt.NewRow();

        #region Set Initial Value To Cells

        try
        {
            //dr_Total["Premises"] = "Grand Total";
            dr_Total["Premises"] = "";
        }
        catch
        {
        }
        try
        {
            dr_Total["Line_No"] = "<B>Grand Total<B>";
        }
        catch
        {

        }
        try
        { dr_Total["Cost"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["OtherCost"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["Qty"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["AVg"] = "0"; }
        catch
        {
        }



        #endregion
        dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

        int Count = dt.Rows.Count;
        for (int i = 0; i < Count - 1; i++)
        {
            if (dt.Rows[i]["Line_no"].ToString().Trim() == "<B>Total<B>")
            {


                #region set Total Qty row values
                try
                {
                    dt.Rows[Count - 1]["Line_No"] = "<b>Grand Total</b>";
                }
                catch
                {
                }

                try
                {
                    dt.Rows[Count - 1]["Cost"] = (Convert.ToInt32(dt.Rows[Count - 1]["Cost"]) + Convert.ToInt32(dt.Rows[i]["Cost"])).ToString();
                    HTotCost.Value = dt.Rows[Count - 1]["Cost"].ToString();

                    dt.Rows[Count - 1]["OtherCost"] = (Convert.ToInt32(dt.Rows[Count - 1]["OtherCost"]) + Convert.ToInt32(dt.Rows[i]["OtherCost"])).ToString();
                    HTotOtherCost.Value = dt.Rows[Count - 1]["OtherCost"].ToString();
                }
                catch
                {
                }
                try
                {
                    hTotQty.Value = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();

                }
                catch
                {
                }
                try
                {
                    dt.Rows[Count - 1]["AVg"] = (Convert.ToInt32(dt.Rows[Count - 1]["AVg"]) + Convert.ToInt32(dt.Rows[i]["AVg"])).ToString();
                }
                catch
                {
                }

                #endregion


            }
        }
    }

    public void AddNewAVGExtraRow(DataTable dt)
    {
        DataRow dr_Total = dt.NewRow();
        #region Set Initial Value To Cells

        try
        {
            dr_Total["Line_no"] = "<B>(Extra 20%)<B>";
        }
        catch
        {
        }

        try
        {

        }
        catch
        {
            dr_Total["Line_No"] = "";
        }
        try
        { dr_Total["Cost"] = "0"; }
        catch
        {
        }

        try
        { dr_Total["Qty"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["AVg"] = "0"; }
        catch
        {
        }



        #endregion
        dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

        int Count = dt.Rows.Count;
        for (int i = 0; i < Count - 1; i++)
        {
            if (dt.Rows[i]["Line_no"].ToString().Trim() == "<B>Grand Total<B>".Trim())
            {
                #region set Total Qty row values
                try
                {

                    dt.Rows[Count - 1]["Line_No"] = "<b>(Extra 20%)</b>";
                }
                catch
                {
                }


                try
                {
                    decimal ExtrQty = 0;

                    ExtrQty = (Convert.ToInt32(dt.Rows[Count - 1]["Cost"]) + Convert.ToInt32(dt.Rows[i]["Cost"]));
                    dt.Rows[Count - 1]["Cost"] = (ExtrQty * 20) / 100;
                }
                catch
                {
                }
                try
                {
                    // dt.Rows[Count - 1]["Qty"] = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();
                }
                catch
                {
                }
                try
                {
                    //  dt.Rows[Count - 1]["AVg"] = (Convert.ToInt32(dt.Rows[Count - 1]["AVg"]) + Convert.ToInt32(dt.Rows[i]["AVg"])).ToString();
                }
                catch
                {
                }

                #endregion
            }
        }
    }

    public string AddTotalCostRow(DataTable dt)
    {
        int Count = dt.Rows.Count;
        float Gtot = 0;

        float OrderQty = Convert.ToSingle(dt.Rows[0]["OrderQty"].ToString());
        float Cost = Convert.ToSingle(HTotCost.Value) + Convert.ToSingle(HTotOtherCost.Value);
        float ProdQty = Convert.ToSingle(hTotQty.Value);
        float Rate = 0, SumOFCost = 0, lblAvg = 0;
        DataTable dtnew = new DataTable();

        for (int i = 0; i < Count - 1; i++)
        {
            //try
            //{


            string strSelect;

            float ShippedQty = Convert.ToSingle(dt.Rows[0]["ShippedQty"].ToString());
            HShipqty.Value = dt.Rows[0]["ShippedQty"].ToString();
            HFCPcs.Value = "0";
            HPer.Value = "0";

            int FixCheck = 0;
            if (Dept == "FINISHING")
            {
                strSelect = "Select * from Vw_ProductionFin where KeyNo = '" + Request.QueryString["Key_Number"] + "'";
                DataTable Chk = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.Text, strSelect).Tables[0];
                if (Chk.Rows.Count > 0)
                    FixCheck = 1;
            }

            strSelect = "Select  Per,case when " + FixCheck + " = 1 then 0 else  Fixed end  Fixed,Particular,same  from BuyerCostCls where Department ='" + Dept + "'";
            dtnew = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, strSelect).Tables[0];
            if (dtnew.Rows.Count > 0)
            {
                float LblExtra = ((Convert.ToSingle(dtnew.Rows[0]["Per"].ToString()) * Cost) / 100);

                HFCPcs.Value = dtnew.Rows[0]["Fixed"].ToString();
                HPer.Value = dtnew.Rows[0]["Per"].ToString();
                if (dt.Rows[0]["Status"].ToString() == "0")
                {
                    HShipqty.Value = "0";
                    Hprod.Value = ProdQty.ToString();
                    if (OrderQty > ProdQty)
                    {
                        if (ProdQty != 0)
                        {
                            Rate = (Cost + Convert.ToSingle(LblExtra)) / ProdQty;
                        }
                        HOrdQty.Value = OrderQty.ToString();
                    }
                    else
                    {
                        Rate = (Cost + Convert.ToSingle(LblExtra)) / OrderQty;
                    }
                    SumOFCost = Rate * OrderQty;
                }
                else
                {
                    if (ShippedQty > ProdQty)
                    {
                        if (ProdQty == 0)
                            Rate = 0;
                        else
                            Rate = (Cost + Convert.ToSingle(LblExtra)) / ProdQty;
                    }
                    else
                    {
                        Rate = (Cost + Convert.ToSingle(LblExtra)) / ShippedQty;
                    }
                    SumOFCost = Rate * ShippedQty;
                }

            }

        }

        if (dtnew.Rows.Count > 0)
        {
            HFixed.Value = dtnew.Rows[0]["Fixed"].ToString();
            return (Convert.ToSingle(Math.Round(Rate + Convert.ToSingle(dtnew.Rows[0]["Fixed"].ToString()), 0))).ToString();
        }
        else
            return (Convert.ToSingle(Math.Round(Rate, 0))).ToString();



    }

}
