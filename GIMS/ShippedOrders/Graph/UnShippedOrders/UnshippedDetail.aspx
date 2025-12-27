<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Graph_UnShippedOrders_UnshippedDetail" Codebehind="UnshippedDetail.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script>
        var URL = "UnshippedDetail.aspx";
     $(document).ready(function () {      
         
         $(document).ajaxStart(function () {
             $("#wait").css("display", "block");
         });
         $(document).ajaxComplete(function () {
             $("#wait").css("display", "none");
         });

         $('#txt_DateFrom').change(function () {
             BindData(1, '', '');
         })

         $('#txt_DateTo').change(function () {
             BindData(1, '', '');
         })

         $("#imbbtn_Back").click(function () {
             window.open("Default.aspx?Mode=","_Self");
         });

     });
     
     function BindData(StageVal, Filter, Mode) {

         if (StageVal == 1) {
             $("#dv_PremisesWise").empty();
             $("#dv_BuyerWise").empty();
         }

         var FDate = $('#txt_DateFrom').val();
         var TDate = $('#txt_DateTo').val();

         $.ajax(
         {
             type: "GET",
             url: URL + "/BindData",
             contentType: "application/json; charset=utf-8",
             data: {
                 FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate),
                 Mode: JSON.stringify(Mode), Is_Projected: JSON.stringify("0"), Filter: JSON.stringify(Filter), Stage: StageVal
             },
             dataType: "json",
             async: false,
             success: function (response) {
                 if (StageVal == 1)
                     $("#dv_PremisesWise").append(response.d);
                 if (StageVal == 2)
                     $("#dv_BuyerWise").append(response.d);
             },
             failure: function (errMsg) {
                 $('#dv_PremisesWise').text(errMsg);
             }
         });
     }

     function OnLoadCallEditMethod(FDate, TDate) {
         $('#txt_DateFrom').datepicker({
             dateFormat: 'dd-M-yy',
         }).datepicker();
         $('#txt_DateFrom').val(FDate);

         $('#txt_DateTo').datepicker({
             dateFormat: 'dd-M-yy',
         }).datepicker();
         $('#txt_DateTo').val(TDate);

         BindData(1,'','');
     }
        
     function PremisesClick(Class, Factory)
     {         
         if ($('#dv_BuyerWise').html().indexOf(Class) == -1) {
             BindData(2, Factory, 'BUYERWISE');
         }
         
     }

     function StyleDisplay(Class)
     {
         $('#' + Class).remove();
     }

    </script>

    <style>        
        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table style="min-width:800px">
         <tr>
             <td>
                 <b>Unshipped Orders </b>
             </td>
             <td>
                 Date From : <input id="txt_DateFrom" type="text" Class="input" style="width:100px" />
             </td>
             <td>
                 Date To : <input id="txt_DateTo" type="text" Class="input" style="width:100px" />
             </td>
             <td>
                  <img  ID="imbbtn_Back" src="/images/BackbtnImg.png" title="Back"  style="width:30px;height:30px"  />
                 
                 <%--<img  ID="imgbtn_Home" src="/images/Home Button.jpg" title="Home" style="width:30px;height:30px"  />
                 <img  ID="imgbtn_Refresh" src="/images/Refresh-2-icon.jpg" title="Refresh" style="width:30px;height:30px"  />
                <img  ID="img_ViewType" src="/images/GraphView.png" title="Graph View" style="width:30px;height:30px" />
                 <img  ID="img_Print" src="/images/Print.jpg" title="Print" style="width:30px;height:30px"  />--%>
             </td>                    
          </tr>
        <tr>
            <td colspan="4"></td>
        </tr>
        <tr>
            <td colspan="4">  
                <div id="dv_PremisesWise">
                </div>
                <div id="dv_BuyerWise">
                </div>
            </td>
        </tr>        
    </table>

    <div id="wait">
                    <div style="height: 100px">
                        <br />
                        <br />
                          <img src="/images/updateProgress.gif" />
                        <br />
                        Please Wait While Loading Data ...
                    </div>
    </div> 
</asp:Content>

