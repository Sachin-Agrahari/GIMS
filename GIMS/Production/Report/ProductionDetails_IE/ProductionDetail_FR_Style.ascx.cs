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

public partial class TandAapproval_ProductionDetail : System.Web.UI.UserControl
{
    string Dept = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["UserControlID"] == "2")
        {
            ImageButton2.Visible = false;
            lblActvalue.Text = Request.QueryString["Key_Number"].ToString();
            FillData(lblActvalue.Text, Request.QueryString["Dept"].ToString());
            return;
        }
    }
    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        //ProductionDetail_IEUC1.ExportToExcel(Convert.ToInt32(Request.QueryString["poProcessType"]), Request.QueryString["Key_Number"].ToString());
    }
    public void FillData(string Key_Number, string Department)
    {
        string FRstr = "Select isnull(STUFF((SELECT ',' + ltrim(rtrim(kEY_nuMBER)) FROM   VW_FR_Style    WHERE Main_Key_Number in(Select Main_Key_Number from VW_FR_Style where key_number='" + Key_Number + "'  and Main_Key_Number <> '' )FOR XML PATH('')),1,1,''),'" + Key_Number + "') KeyNos";
        string FRKeyNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, FRstr).ToString();


        lblprocess.Text = "FR STYLE " +Department + " COST";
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
        DataTable DtB = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];

        LblBuyer.Text = DtB.Rows[0]["BuyerAlias"].ToString();
        lblDesc.Text = DtB.Rows[0]["long_description"].ToString();
        lbl_Style.Text = DtB.Rows[0]["StyleNo"].ToString(); //Request.QueryString["styleNo"].ToString();
        lblActvalue.Text = Key_Number;
        decimal FOB = Convert.ToDecimal(DtB.Rows[0]["FOBVal"].ToString() == "" ? "0" : DtB.Rows[0]["FOBVal"].ToString());
        //lblFOB.Text = "FOB : " + DtB.Rows[0]["FOB"].ToString();

        string str = "  Select ' @ '+ cast(Per_MIN_Cost as varchar(5))+' eff  '+ cast(FR_EFF as varchar(5)) +' %' ,Per_MIN_Cost,FR_EFF       from Premises   where CompCode = '" + DtB.Rows[0]["CompCode"].ToString() + "' ";
        DataTable dtSMV = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        decimal per_min_cost = Convert.ToDecimal(DtB.Rows[0]["Per_MIN_Cost"].ToString() == "0" ? dtSMV.Rows[0][1].ToString() : DtB.Rows[0]["Per_MIN_Cost"].ToString());
        decimal eff = Convert.ToDecimal(DtB.Rows[0]["eff"].ToString() == "0" ? dtSMV.Rows[0][2].ToString() : DtB.Rows[0]["eff"].ToString());

        lblSMV.Text = "SMV : " + DtB.Rows[0]["SMV"].ToString();
        lblEFF.Text = "@" + per_min_cost.ToString() + " eff " + eff.ToString() + " %";// DtB.Rows[0]["eff"].ToString();



        decimal a = 0;

        try
        {
            a = ((Convert.ToDecimal(DtB.Rows[0]["SMV"].ToString()) * per_min_cost) / eff) * 100;
        }
        catch
        {

        }

        lblTarget.Text = "Target : " + Math.Round(a).ToString() + " /-";
        //lblTarget2.Text = "Target : " + Math.Round(a).ToString() + " /-";

        str = " Select Rate CM from Export_Bom_Accessory where Key_Number in(Select item from Dbo.split('" + Key_Number + "',',')) and Accessory = 857 ";
        DataTable dtCM = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        lblCM.Text = "CM taken : 0";
        if (dtCM.Rows.Count > 0)
            lblCM.Text = "CM taken : " + dtCM.Rows[0][0].ToString();

        str = " DeliveryMnth '" + FRKeyNo + "'";
        DataTable dtDM = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtDM.Rows.Count > 0)
            lblShipped.Text = dtDM.Rows[0][0].ToString();

        int DelQty = 0;
        str = "<table style='width:100%;float: left; font-weight: 700; padding-left: 8px; font-size:medium; color: gray' >";
        foreach (DataRow row in dtDM.Rows)
        {
            str += "<tr><td>" + row[0].ToString() + "</td><td>-</td><td style='text-align: right;'>" + row[1].ToString() + "</td></tr>";
            DelQty += Convert.ToInt32(row[1].ToString());
        }
        str += "<tr><td></td><td></td><td Style='border-top:solid; text-align: right;'>" + DelQty.ToString() + "</td></tr>";
        str += "</table>";
        lblShipped.Text = str;


        //string strSelect = " select FabAcc,ActRate from Ol_ProdutionData  where Key_Number = '" + Key_Number + "' ORder BY case when FabAcc like 'Cutting%' then 0 when FabAcc like 'Emb%' then 1 when  FabAcc like 'SEWING%' then 2 when  FabAcc like 'WASHING%' then 3 when  FabAcc like 'PACKING%' then 4 when  FabAcc like 'FINISHING%' then 5 end";

        //string strSelect = "Select FabAcc,Sum(ISNULL(ActRate,0)) ActRate from ViewProdutionDetail where Key_Number in(Select item from Dbo.split('" + FRKeyNo + "',',') ) and  ISNULL(ActRate,0) <> 0   Group by FabAcc ORder BY case when FabAcc like 'Cutting%' then 0 when FabAcc like 'Emb%' then 1 when  FabAcc like 'SEWING%' then 2 when  FabAcc like 'WASHING%' then 3 when  FabAcc like 'PACKING%' then 4 when  FabAcc like 'FINISHING%' then 5 else 6 end ";

        string strSelect = "Select FabAcc,ROUND(sum(OC.Qty*OP.ActRate)/SUM(OC.Qty),0) ActRate from Ol_ProdutionData  OP inner Join OrderCalcQty OC on OP.Key_Number = OC.KEY_NUMBER  ";
        strSelect += " where OP.Key_Number in(Select item from Dbo.split('" + FRKeyNo + "',',') ) ";
        strSelect += "  Group by FabAcc  having  ROUND(sum(OC.Qty*OP.ActRate)/SUM(OC.Qty),0) <> 0 ";
        strSelect += "  ORder BY case when FabAcc like 'Cutting%' then 0 when FabAcc like 'Emb%' then 1 when  FabAcc like 'SEWING%' then 2 when  FabAcc like 'WASHING%' then 3 when  FabAcc like 'PACKING%' then 4 when  FabAcc like 'FINISHING%' then 5 else 6 end ";

        DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];

        string strCost = "<br/><br/><br/><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
        strCost += "<tr>";
        strCost += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=4> Cost </td>";
        strCost += "</tr>";
        decimal total = 0;
        foreach (DataRow row in dtt.Rows)
        {
            strCost += "<tr> ";
            strCost += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["FabAcc"].ToString() + " </td>";
            strCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["ActRate"].ToString()).ToString("#") + " </td>";
            strCost += "</tr> ";
            total += Convert.ToDecimal(row["ActRate"].ToString());
        }
        strCost += "<tr> ";
        strCost += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > Total : </td>";
        strCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > ( " + Math.Round((total * 100) / FOB).ToString("#") + "% of FOB) " + total.ToString("#") + "  </td>";
        strCost += "</tr> ";
        strCost += "</table> ";

        lbltotProdCost.Text = "Total Prod. Cost : " + total.ToString("#") + "(" + Math.Round((total * 100) / FOB).ToString("#") + "%)";

        dtt = new DataTable();

        strSelect = "	  Select Row_Number() over (Order By S.Premises,convert(dATE,Plandate,106) )Srno,convert(varchar(20),Plandate,106) PlanDate,Department, ";
        strSelect += "    StyleNo as 'StyleNo' , ";
        //strSelect += "     (Select top(1) STYLENO from Style where id=(select top(1) style from export_order where KEY_NUMBER= S.Key_Number)) as 'StyleNo' , ";
        strSelect += "     S.Premises,Work_Hrs,Line_no,ProdQty Qty,DayCost Cost, cast(round(DayCost/case when ProdQty = 0 then 1 else  ProdQty end,2) as varchar(10))  Avg  ";
        strSelect += "     ,(Select count(*) from  Export_Order where ShippedStatus  =1 and Key_Number = S.Key_Number) Status ";
        strSelect += "     ,(Select Sum(OrderQty) OrderQty  from OrderCalcQty where KEY_NUMBER   in(Select item from Dbo.split('" + FRKeyNo + "',','))  ) OrderQty ";
        strSelect += "     ,(Select sum(ShippedQty) ShippedQty from OrderCalcQty where KEY_NUMBER   in(Select item from Dbo.split('" + FRKeyNo + "',','))  ) ShippedQty ";
        strSelect += "     ,Other,P.N_CompCode ";
        strSelect += "   from  LINKER.dbo.IE_Cst_Summary S   ";
        strSelect += "	    inner Join  PREMISES P on P.CompCode = S.Premises  ";
        strSelect += "   where S.Key_Number in(Select item from Dbo.split('" + FRKeyNo + "',',')) ";
        strSelect += "	    and case when isnull(Type,'') ='' then Department else Department +' ('+Type+')'end =  '" + Department + "' ";
        strSelect += "   Order by S.Premises,convert(dATE,Plandate,106) ";

        //strSelect += " Select Row_Number() over (Order By S.Premises,convert(dATE,S.Plandate,106) )Srno,convert(varchar(20),S.Plandate,106) PlanDate ";
        //strSelect += " , Department,   (Select top(1) STYLENO from Style where id=(select top(1) style from export_order where KEY_NUMBER= S.Key_Number)) as 'StyleNo'  ";
        //strSelect += " , S.Premises,Work_Hrs,Line_no,sum(ProdQty) Qty,sum(DayCost) Cost,sum(S.OtherCost) OtherCost";
        //strSelect += "      , cast(round((sum(DayCost)+sum(S.OtherCost))/case when sum(ProdQty) = 0 then 1 else  sum(ProdQty) end,2) as varchar(10))  Avg ";
        //strSelect += "      ,(Select count(*) from  Export_Order where ShippedStatus  =1 and Key_Number = S.Key_Number) Status ";
        //strSelect += "      , OrderQty, ShippedQty,Other ,P.N_CompCode,(isnull(PlanQty,0)) PlanQty1   ";

        ////strSelect += " ,round(Per_OP * (sum(S.Emp_Count_OP_Per*WH_Hrs) + sum(S.Emp_Count_OP_OT_Per* OT_HRS) ),0)  PlanQty ";
        //strSelect += " ,S.PlanPcs PlanQty ";
        //strSelect += "  ,sum(S.Emp_Count_OP_Per) opt, sum(S.Emp_Count_HL_Per) Helper  ";
        //strSelect += " 	 , sum(S.Emp_Count_CH_Per + S.Emp_Count_PM_Per + S.Emp_Count_RC_Per + S.Emp_Count_QC_Per + S.Emp_Count_OH_Per) Others   ";
        ////strSelect += " 	 , case when isnull(sum(ProdQty),0) > 0 and isnull(SMV,0) > 0 and Department = 'SEWING' then round(sum(ProdQty)*100/((Work_Hrs* case when isnull(sum(S.Emp_Count_OP_Per),0) > 0 then isnull(sum(S.Emp_Count_OP_Per),0) else  1 end *60)/SMV),0) else 0 end ActEff";
        //strSelect += " 	 , case when isnull(sum(ProdQty),0) > 0 and isnull(SMV,0) > 0 and Department = 'SEWING' then round(sum(ProdQty)*100/(((WH_Hrs* case when isnull(sum(S.Emp_Count_OP_Per),0) > 0 then isnull(sum(S.Emp_Count_OP_Per),0) else  1 end *60)	+ (OT_HRS* case when isnull(sum(S.Emp_Count_OP_OT_Per),0) > 0 then isnull(sum(S.Emp_Count_OP_OT_Per),0) else  1 end *60))/SMV),0) else 0 end ActEff ";
        //strSelect += " 	 ,S.Shift       ";
        //strSelect += "  , case when isnull(SMV,0) > 0 and Department = 'SEWING' then round(sum(ProdQty) Over (Partition By S.Key_Number) *100/ sum(( (WH_Hrs* case when isnull((S.Emp_Count_OP_Per),0) > 0 then isnull((S.Emp_Count_OP_Per),0) else  1 end *60) + (OT_HRS* case when isnull((S.Emp_Count_OP_OT_Per),0) > 0 then isnull((S.Emp_Count_OP_OT_Per),0) else  1 end *60))/SMV) Over (Partition By S.Key_Number),0)  else 0 end TotalActEff ";
        //strSelect += "  from  Vw_IE_Cst_Summary_Cost S  ";
        //strSelect += "      inner Join #OrderCal OrderCalcQty on OrderCalcQty.Key_number = S.Key_Number  ";
        //strSelect += "      inner Join PREMISES P on P.CompCode = S.Premises   ";
        //strSelect += "      Left Join VW_FR_Style FR on FR.Key_Number = S.Key_Number   ";
        //strSelect += "      left join (select CompCode,Key_Number,Plandate,Line,Sum(PlanQty) PlanQty	,(sum(PlanQty )/ sum(Hrs * No_Of_Operator)) Per_OP  ";
        //strSelect += " 		            from ViewProductionPlan  ";
        //strSelect += " 	            Group By  CompCode,Key_Number,Plandate,Line) VP   on VP.Key_Number = S.Key_Number and VP.[Line] = Line_no  ";
        //strSelect += " 		            and VP.Plandate = S.PlanDate and VP.CompCode = S.Premises  ";
        //strSelect += " where 1=1 ";


        //    strSelect += " and S.Key_Number in(Select item from Dbo.split('" + FRKeyNo + "',',')) ";
        //strSelect += " and case when isnull(Type,'') ='' then Department else Department +' ('+Type+')'end ='" + Department + "'   ";


        //strSelect += " Group by S.Key_Number,S.Plandate,Department, S.Premises,Work_Hrs,Line_no, OrderQty, ShippedQty,Other ,P.N_CompCode,PlanQty,SMV,S.Shift  ,Per_OP ";
        //strSelect += "  	,ProdQty,Emp_Count_OP_Per ,Emp_Count_OP_Per,Work_Hrs,Emp_Count_OP_OT_Per,OT_HRS,WH_Hrs,S.PlanPcs ";
        //strSelect += "  Order by S.Premises,convert(dATE,S.Plandate,106)  ";

        //strSelect += "  S.Key_Number = '" + Key_Number + "' and Department =  case when '" + Department + "' like 'EMBROIDERY%' then 'EMBROIDERY' else '" + Department + "' end  Order by Premises,convert(dATE,Plandate,106)  ";
        dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
        CommandType.Text, strSelect).Tables[0];

        if (dtt.Rows.Count > 0)
            HdataChk.Value = "1";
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

        str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
        str += "<tr><td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  > Premises  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > S.No  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width:80px' > Date </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width:80px' > Style </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Working Hours </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Line No </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width:100px' > Other </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Cost </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Qty </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Other Cost </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >Avg Cost</td> ";
        str += "</tr><tr> ";

        string Premises = "";
        string PDate = "";
        string LineNO = "";
        HTotCost.Value = "0";
        hTotQty.Value = "0";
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
                                str += " <td style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["Premises"].ToString() + " </td> ";
                            else
                                str += " <td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["N_CompCode"].ToString() + " </td> ";

                        }
                        else if (LineNO.Trim() == "<b>Total</b>")
                        {
                            rowspan_count = "1";
                            str += "<tr style='background:#bfacba' >";
                            str += " <td  rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px;' >  " + Dt.Rows[i]["N_CompCode"].ToString() + " </td> ";

                            HTotCost.Value = (Convert.ToInt64(HTotCost.Value) + Convert.ToInt64(Dt.Rows[i]["Cost"])).ToString();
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

                }

                str += "  <td  style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i]["Srno"].ToString() + " </td>";

                if (PDate != Dt.Rows[i]["PlanDate"].ToString())
                {
                    PDate = Dt.Rows[i]["PlanDate"].ToString();

                    DataView dv = new DataView(Dt);//For getting Grouping row count
                    dv.RowFilter = "Premises='" + Premises + "' and PlanDate = '" + PDate + "'";
                    if (dv.Count == 1 || dv.Count == 0)
                        //str += "  <td style='border:1px solid black; text-decoration: underline; padding-right: 5px;width:70px' align='left' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises=" + Dt.Rows[i]["Premises"].ToString() + "&Lineno=" + Dt.Rows[i]["Line_no"].ToString() + "&Style=" + lbl_Style.Text + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + Dt.Rows[i]["PlanDate"].ToString() + "</a></td>";
                        str += "  <td style='border:1px solid black; text-decoration: underline; padding-right: 5px;width:70px' align='left' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises=" + Dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=" + lbl_Style.Text + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + Dt.Rows[i]["PlanDate"].ToString() + "</a></td>";
                    else
                        str += "  <td rowspan=" + dv.Count.ToString() + " style='border:1px solid black; text-decoration: underline; padding-right: 5px;width:70px' align='left' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&Date=" + Dt.Rows[i]["PlanDate"].ToString() + "&Premises=" + Dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=" + lbl_Style.Text + "','mywi2ndow','width=650,height=600,scrollbars=1')\">  " + Dt.Rows[i]["PlanDate"].ToString() + "</a></td>";//" + Dt.Rows[i]["Line_no"].ToString() + "
                }
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + Dt.Rows[i]["StyleNo"].ToString() + "</td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Dt.Rows[i]["Work_Hrs"].ToString() + "</td>";
                if (LineNO.Trim() == "<b>Total</b>")
                    str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ></td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + Dt.Rows[i]["Line_no"].ToString() + "</td>";
                if (LineNO.Trim() != "<b>Total</b>")
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='Left' > " + Dt.Rows[i]["Other"].ToString() + "</td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + Dt.Rows[i]["Cost"].ToString() + "  </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Dt.Rows[i]["Qty"].ToString() + " </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Dt.Rows[i]["AVg"].ToString() + " </td></tr>";


            }

            AddTotalCostRow(Dt);

            str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px' >   </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px' >   </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px' >   </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px' >   </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px' >   </td>";
            str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > <b>Total produced </b></td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HTotCost.Value + "  </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + hTotQty.Value + " </td>";


            if (HShipqty.Value == "0")
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(Convert.ToDecimal(HTotCost.Value) / Convert.ToDecimal(hTotQty.Value), 0) + "</td>";
            else
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
            str += "</tr>";
            str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px ' >   </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px' >   </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px' >   </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px' >   </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px;height:10px' >   </td>";
            str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ></td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td></tr>";




            if (HShipqty.Value != "0")
            {
                str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
                str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Shipped Qty  </b> </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HTotCost.Value + " </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HShipqty.Value + " </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(Convert.ToDecimal(HTotCost.Value) / Convert.ToDecimal(HShipqty.Value), 0) + " </td></tr>";
            }


            str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b> Extra(16%) on above</b> </td>";
            //decimal ExtraTot = 0;
           // ExtraTot = Math.Round((Convert.ToDecimal(HTotCost.Value) * 0) / 100, 0);
            decimal ExtraTot = 0;
            ExtraTot = Math.Round((Convert.ToDecimal(HTotCost.Value) * 16) / 100, 0);
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + ExtraTot + " </td>";
            if (HShipqty.Value != "0")
            {
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + HShipqty.Value + "   </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(ExtraTot / Convert.ToDecimal(HShipqty.Value), 0) + " </td>";
            }
            else
            {
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >" + Hprod.Value + "   </td>";
                str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(ExtraTot / Convert.ToDecimal(Hprod.Value), 0) + " </td>";
            }
            str += " </tr>";


            str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Fix cost per pcs</b> </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + HFCPcs.Value + "</td></tr>";

            str += " <tr style='background:#bfbbbb'> <td  style='border:1px solid black; padding-left: 10px'> </td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; padding-left: 10px'></td>";
            str += "  <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' ><b>Avg.</b> </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' >  </td>";



            decimal Gtot = 0;
            try
            {
                if (HShipqty.Value != "0" && Convert.ToDecimal(HShipqty.Value) <= Convert.ToDecimal(hTotQty.Value))
                    Gtot = Math.Round(ExtraTot / Convert.ToDecimal(HShipqty.Value), 0) + Math.Round(Convert.ToDecimal(HTotCost.Value) / Convert.ToDecimal(HShipqty.Value), 0);
                else
                    Gtot = Math.Round(ExtraTot / Convert.ToDecimal(hTotQty.Value), 0) + Math.Round(Convert.ToDecimal(HTotCost.Value) / Convert.ToDecimal(hTotQty.Value), 0);
            }
            catch { }
            str += "  <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + (Gtot + Convert.ToDecimal(HFCPcs.Value)) + " </td></tr>";

            str += " </table>";

            //str += strCost;

            //strSelect = "  sp_SelectOrderSummaryDetail '" + FRKeyNo + "'";

            //dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];

            //str += "<br/><br/><br/><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
            //str += "<tr>";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=4> Shipping Details </td>";
            //str += "</tr>";
            //str += "<tr> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Invoice No.  </td> ";
            ////str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Invoice Date  </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Challan Order No  </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Challan Order Date  </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Qty  </td> ";
            //str += "</tr> ";
            //total = 0;
            //foreach (DataRow row in dtt.Rows)
            //{
            //    str += "<tr> ";
            //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Invno"].ToString() + " </td>";
            //    //str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["InvDt"].ToString() + " </td>";
            //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Ch_ord_no"].ToString() + " </td>";
            //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["CH_ord_DT"].ToString() + " </td>";
            //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Qty"].ToString() + " </td>";
            //    str += "</tr> ";
            //    total += Convert.ToDecimal(row["Qty"].ToString());
            //}

            //str += "<tr> ";
            //str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' colspan=2>  </td>";
            //str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > Total : </td>";
            //str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(total).ToString() + " </td>";
            //str += "</tr> ";



            //str += " </table><span style='width:100%;text-align:right;font: normal 12px Arial, Helvetica, sans-serif;float: right;' > <b> 16% includes pf @ 6% + esi @ 4% + bonus @ 4% + (Leave + Gratuity) @ 2%</b> </span>               ";


            //strSelect = "  SP_OL_BindMainFabricData '" + FRKeyNo + "'";

            //dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];

            //str += "<br/><br/><br/><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
            //str += "<tr>";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=5> Fabric Details </td>";
            //str += "</tr>";
            //str += "<tr> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left; width:10px' > SrNo.  </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width:150px' > GRN Date  </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left; width:290px' > Item  </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left; width:90px' > Party Name  </td> ";


            //str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:left; width:50px' > Rec Qty  </td> ";
            //str += "</tr> ";
            //total = 0;
            //string CheckGRNDate = String.Empty;
            //int Loop = 0;
            //DataView dvGrn = dtt.DefaultView;
            //foreach (DataRow row in dtt.Rows)
            //{

            //    str += "<tr> ";
            //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["SRNO"].ToString() + " </td>";
            //    //if (Loop==0)
            //    //str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' rowspan=" + countRowspan + "> " + row["GrnDate"].ToString() + " </td>";

            //    if (CheckGRNDate != row["GrnDate"].ToString())
            //    {
            //        CheckGRNDate = row["GrnDate"].ToString();
            //        dvGrn.RowFilter = "GrnDate='" + CheckGRNDate + "'";
            //        int countRowspan = dvGrn.ToTable().Rows.Count;

            //        if (countRowspan == 1)
            //            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["GrnDate"].ToString() + " </td>";
            //        else
            //            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' rowspan=" + countRowspan + "> " + row["GrnDate"].ToString() + " </td>";

            //    }


            //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Item"].ToString() + " </td>";
            //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Vendor"].ToString() + " </td>";

            //    str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["RecvdQty"].ToString() + " </td>";
            //    str += "</tr> ";
            //    total += Convert.ToDecimal(row["RecvdQty"].ToString());

            //}

            //str += "<tr> ";
            //str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' colspan=3>  </td>";
            //str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > Total : </td>";
            //str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(total).ToString() + " </td>";
            //str += "</tr> ";

            //str += "</table> ";

            Literal1.Text = str;
            lblActvalue.Text = "Actual Cost : " + (Gtot + Convert.ToDecimal(HFCPcs.Value)).ToString();
        }


        //}
        //catch
        //{
        //}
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
            #region set Total Qty row values
            try
            {

                dt.Rows[Count - 1]["Line_no"] = "<b>Total</b>";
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
            } try
            {
                dt.Rows[Count - 1]["Qty"] = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();
            }
            catch
            {
            } try
            {

                totAvg += float.Parse(dt.Rows[i]["AVg"].ToString());

                // dt.Rows[Count - 1]["AVg"] = ((Convert.ToInt32(dt.Rows[Count - 1]["AVg"]) + Convert.ToInt32(dt.Rows[i]["AVg"]) )).ToString();

            }
            catch
            {
            }

            #endregion
        }

        dt.Rows[Count - 1]["AVg"] = Math.Round((float.Parse(dt.Rows[Count - 1]["Cost"].ToString()) / float.Parse(dt.Rows[Count - 1]["Qty"].ToString())), 2);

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
                }
                catch
                {
                } try
                {
                    hTotQty.Value = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();

                }
                catch
                {
                } try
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
                } try
                {
                    // dt.Rows[Count - 1]["Qty"] = (Convert.ToInt32(dt.Rows[Count - 1]["Qty"]) + Convert.ToInt32(dt.Rows[i]["Qty"])).ToString();
                }
                catch
                {
                } try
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
        float Cost = Convert.ToSingle(HTotCost.Value);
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
            strSelect = "Select * from BuyerCostCls where Department ='" + Dept + "'";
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
