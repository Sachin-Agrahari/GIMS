<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_Budgeting_SummaryReport" Codebehind="1SummaryReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js">  </script>

    <style>
        .main {
            font: 10px/15px "HelveticaNeue","Helvetica Neue",Helvetica,Arial,sans-serif;
        }
    </style>
    <script>
        var URL2 = "";
        $(document).ready(function () {
           
        });

        function OnLoadMethod(ApiPort) {
            URL2 = ApiPort;
            BindBugeting();
        }

        function BindBugeting() {

            var KeyNumber = "17-0331,17-0295,17-0296,17-0247";
            $("#dvBugeting").empty();
            $.ajax(
                {
                    type: "GET",
                    url: URL2 + "/Budgeting/Get_BudgetingSummary",
                    data: { Key_Numbers: KeyNumber },
                    success: function (data) {

                        var tbl = '<table id="tblBugetingData" style="width: 1100px; font-size: 11px;text-align:left" cellspacing="0" cellpadding="2" >';
                        $.each(data, function (key, item) {

                            tbl += '<tr> ';
                            tbl += '<td style="width:80px;border-left:1px solid;border-top:1px solid;border-bottom:1px dashed;font-weight: bold; " >Our Ref. No.</td>';

                            tbl += ' <td style="width:190px;border-top:1px solid;border-bottom:1px dashed;">' + item.KEY_NUMBER + ' ' + item.ORDER_DATE + '</td> ';
                            tbl += ' <td class="InHead" style="width:65px;border-top:1px solid;border-left:1px solid;border-bottom:1px dashed;font-weight: bold;" >Fabric</td> ';
                            tbl += ' <td class="InHead" style="width:220px;border-top:1px solid;border-bottom:1px dashed;" >' + item.FABRIC + ' </td> '; 
                            tbl += ' <td class="InHead" style="width:150px;border-top:1px solid;border-left:1px solid;border-bottom:1px solid;text-align:center;font-weight: bold;" rowspan="4"> ';
                            tbl += ' <img alt="Sketch" style="height: 102px;" src="../../../ImageGenerator/getBOMimg.aspx?id=' + item.SpecSheetID + '" /> ';
                            tbl += ' </td> ';
                            tbl += ' <td class="InHead" style="width:150px;border-top:1px solid;border-left:1px solid;border-bottom:1px solid;text-align:center;font-weight: bold;" rowspan="4"> ';
                            tbl += ' <img alt="Garment Image" style="height: 102px;" scr="../../../ImageGenerator/getBOMimg2.aspx?id=' + item.SpecSheetID + '"  /> ';
                            tbl += ' </td> ';

                            tbl += ' <td class="InHead"  style="border-bottom:1px solid;" rowspan="4"> ';
                            tbl += ' <table style="width: 100%; font-size: 9px;text-align:left; " class="main" border="1" cellspacing="0" cellpadding="1" > ';
                            tbl += ' <tr style="font-weight:bold;"> ';
                            tbl += ' <td >Cost</td> ';
                            tbl += ' <td style="text-align:right;">Allocated</td> ';
                            tbl += ' <td style="text-align:right;">%</td> ';
                            tbl += ' </tr> ';
                            tbl += ' <tr>';
                            tbl += ' <td onclick=AutoOpen(\"' + item.KEY_NUMBER + '\",\"F\") ><u>Fabric</u></td>';
                            //tbl += ' <td onClick=AutoOpen(' + item.KEY_NUMBER + ',F) >Fabric</td>';
                            tbl += ' <td style="text-align:right;">' + item.FabAllocate.toFixed(2) + '</td> ';
                            tbl += ' <td style="text-align:right;">' + item.FabAllocatePer.toFixed(2) + '</td> ';
                            tbl += ' </tr> ';
                            tbl += ' <tr>';
                            tbl += ' <td  onclick=AutoOpen(\"' + item.KEY_NUMBER + '\",\"A\") ><u>Accessory</u></td> ';
                            tbl += ' <td style="text-align:right;">' + item.AccAllocate.toFixed(2) + '</td> ';
                            tbl += ' <td style="text-align:right;">' + item.AccAllocatePer.toFixed(2) + '</td> ';
                            tbl += ' </tr> ';
                            tbl += ' <tr> ';
                            tbl += ' <td  onclick=AutoOpen(\"' + item.KEY_NUMBER + '\",\"P\") ><u>Production</u></td> ';
                            tbl += ' <td style="text-align:right;">' + item.ProdAllocate.toFixed(2) + '</td> ';
                            tbl += ' <td style="text-align:right;">' + item.ProdAllocatePer.toFixed(2) + '</td> ';
                            tbl += ' </tr> ';
                            tbl += ' <tr> ';
                            tbl += ' <td  onclick=AutoOpen(\"' + item.KEY_NUMBER + '\",\"O\") ><u>Other</u></td>';
                            tbl += ' <td style="text-align:right;">' + item.OtherAllocate.toFixed(2) + '</td> ';
                            tbl += ' <td style="text-align:right;">' + item.OtherAllocatePer.toFixed(2) + '</td> ';
                            tbl += ' </tr> ';
                            tbl += ' <tr style="background-color: #c0c0c0;font-weight:bold;"> ';
                            tbl += ' <td>Total</td> ';
                            tbl += ' <td style="text-align:right;">' + item.TotalAllocate.toFixed(2) + '</td> ';
                            tbl += ' <td style="text-align:right;">' + item.TotalAllocatePer.toFixed(2) + '</td> ';
                            tbl += '  </tr> ';
                            tbl += ' </table> ';
                            tbl += ' </td>';
                            tbl += ' </tr>';

                            tbl += ' <tr >';
                            tbl += ' <td style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Buyer</td>';
                            tbl += '  <td style="border-bottom:1px dashed;">' + item.BuyerAlias + ' </td>';
                            tbl += ' <td class="InHead" style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Desc.</td>';
                            tbl += ' <td class="InHead" style="border-bottom:1px dashed;" >' + item.long_description + '  <span style="padding-left:30px;">' + item.TOTAL_QUANTITY + ' ' + item.Qty_Unit + '</span> </td>';
                            tbl += ' </tr>';

                            tbl += ' <tr >';
                            tbl += ' <td style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;"  >Style</td>';
                            tbl += ' <td style="border-bottom:1px dashed;">' + item.STYLENO + '</td>';
                            tbl += ' <td class="InHead" style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Avg. Rate </td>';
                            tbl += ' <td class="InHead" style="border-bottom:1px dashed;" >' + item.Avg_Rate_Nu + ' ' + item.Currency_Type + ' ' + item.DELVERY_TERM + ' ' + item.Approx + ' <span style="float: right;width: 80px;"><b> Conv.</b> ' + item.Ccurr_conv + '</span> </td>';
                            tbl += ' </tr>';

                            tbl += ' <tr >';
                            tbl += ' <td style="border-left:1px solid;border-bottom:1px solid;font-weight: bold;"  >Samp / Prod.</td>';
                            tbl += ' <td Style="border-bottom:1px solid;" >' + item.Merchant + '/' + item.ProdMerchant + ' </td>';
                            tbl += ' <td Style="border-bottom:1px solid;border-left:1px solid;font-weight: bold;" class="InHead" >Ex-Factory</td>';
                            tbl += ' <td Style="border-bottom:1px solid;" class="InHead" >' + item.Ex_Factory_Date + ' <span style="float: right;width: 80px;"><b> SMV</b> ' + item.SMV + ' </span> </td>';
                            tbl += ' </tr>';

                        });

                      
                        tbl += "</table>";
                        $("#dvBugeting").append(tbl.toString());
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
        }

        //function AutoOpen() {
        function AutoOpen(keynumber, mattype) {
            var $dialog
     
            page = "/ExportOrder/Report/Budgeting/DetailReport.aspx?KeyNo=" + keynumber + "&MatType="+ mattype;
       
                $dialog = $('<div></div>')
                          .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                          .dialog({
                              autoOpen: false,
                              modal: true,
                              resizable: false,
                              position: ['center', 'center'],
                              //show: 'blind',
                              //hide: 'blind',
                              height: 330,
                              width: 400,
                              title:""

                          });         

            $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "white").css("padding-left", "15px").css("font-family", "Calibri");

        }

    </script>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <div id="dvBugeting">
          <table id="tblBugetingData" style="width: 1100px; font-size: 11px;text-align:left" cellspacing="0" cellpadding="2" >
                    <tbody>
                   
                        <tr>
                            <td style="width:80px;border-left:1px solid;border-top:1px solid;border-bottom:1px dashed;font-weight: bold; " >Our Ref. No.</td>

                            <td  style="width:190px;border-top:1px solid;border-bottom:1px dashed;">17-0337</td>
                            <td class="InHead" style="width:65px;border-top:1px solid;border-left:1px solid;border-bottom:1px dashed;font-weight: bold;" >Fabric</td>
                            <td class="InHead" style="width:220px;border-top:1px solid;border-bottom:1px dashed;" >COTTOL VOILE </td>
                            <td class="InHead" style="width:150px;border-top:1px solid;border-left:1px solid;border-bottom:1px solid;text-align:center;font-weight: bold;" rowspan="4">
                                <img src="" alt="Sketch" />
                            </td>
                            <td class="InHead" style="width:150px;border-top:1px solid;border-left:1px solid;border-bottom:1px solid;text-align:center;font-weight: bold;" rowspan="4">
                                <img src="" alt="Garment Image" />
                            </td>

                            <td class="InHead"  rowspan="4">
                                <table style="width: 100%; font-size: 9px;text-align:left; " class="main" border="1" cellspacing="0" cellpadding="0" >
                                    <tr style="font-weight:bold;">
                                        <td >Cost</td>
                                        <td style="text-align:right;">Allocated</td>
                                        <td style="text-align:right;">%</td>
                                    </tr>
                                    <tr>
                                        <td>Fabric</td>
                                        <td style="text-align:right;">290.00</td>
                                        <td style="text-align:right;">29.71</td>
                                    </tr>
                                    <tr>
                                        <td>Accessory</td>
                                        <td style="text-align:right;">290.00</td>
                                        <td style="text-align:right;">9.71</td>
                                    </tr>
                                     <tr>
                                        <td>Production</td>
                                        <td style="text-align:right;">265.00</td>
                                        <td style="text-align:right;">27.71</td>                                         
                                    </tr>
                                     <tr>
                                        <td>Other</td>
                                        <td style="text-align:right;">265.00</td>
                                        <td style="text-align:right;">16.71</td>                                         
                                    </tr>
                                    <tr style="background-color: #c0c0c0;font-weight:bold;">
                                        <td>Total</td>
                                        <td style="text-align:right;">796.00</td>
                                        <td style="text-align:right;">81.71</td>                                         
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr >
                            <td style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Buyer</td>
                            <td style="border-bottom:1px dashed;">A & F</td>
                            <td class="InHead" style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Desc.</td>
                            <td class="InHead" style="border-bottom:1px dashed;" >Dress <span style="padding-left:30px;">3032 PCS</span> </td>
                        </tr>

                        <tr >
                            <td style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;"  >Style</td>
                            <td style="border-bottom:1px dashed;">1P5165</td>
                            <td class="InHead" style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Avg. Rate </td>
                            <td class="InHead" style="border-bottom:1px dashed;" >16.00 US$ FOb Approx <span style="float: right;width: 80px;"><b> Conv.</b> 61.00</span> </td>
                        </tr>

                         <tr >
                            <td style="border-left:1px solid;border-bottom:1px solid;font-weight: bold;"  >Samp / Prod.</td>
                            <td Style="border-bottom:1px solid;" >PRAMOD / KAPILNAGAL</td>
                            <td Style="border-bottom:1px solid;border-left:1px solid;font-weight: bold;" class="InHead" >Ex-Factory</td>
                            <td Style="border-bottom:1px solid;" class="InHead" >04-07-2017 <span style="float: right;width: 80px;"><b> SMV</b> </span> </td>
                        </tr>
                    
              
                    </tbody>
                </table>
    </div>

</asp:Content>

