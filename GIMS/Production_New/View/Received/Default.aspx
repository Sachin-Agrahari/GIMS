<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ProductionNew_View_Received_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<%@ Register Src="~/Production_New/View/Received/ProductionEntryView.ascx" TagPrefix="uc1" TagName="ProductionEntryView" %>
<%@ Register Src="~/Production_New/View/Received/Style_View/Style_ViewUc.ascx" TagPrefix="uc2" TagName="Style_ViewUc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href=".../TandAapproval/css/main.css" rel="stylesheet" />
    <link href=".../TandAapproval/css/WebResource_006.css" rel="stylesheet" />
    <style type="text/css">
        .textbox {
            background-image: url(images/bg.png);
            border: 1px solid #6297BC;
            width: 100px;
        }

        .auto-style1 {
            width: 66px;
        }

        .auto-style2 {
            width: 1256px;
        }

        .ProductionDrop {
            font-size: 11px;
            font-family: Verdana;
            height: 28px;
        }

            .ProductionDrop option {
                color: black;
                font-family: Verdana;
            }

                .ProductionDrop option:hover {
                    background-color: black;
                    color: white;
                }

            .ProductionDrop nav {
                background-color: black;
            }

        /*.Grid-Image {
            background-image: url('../images/Graph_BCN.png');
            background-repeat: repeat;
        }*/
    </style>
    <style type="text/css">
        .span {
            word-spacing: normal;
            letter-spacing: normal;
            display: inline-block;
        }
    </style>
    <style type="text/css">
        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }
    </style>
    <style type="text/css">
        .divWaiting {
            position: absolute;
            background-color: #bdb9b9;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
    <style type="text/css">
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .None {
            display: none;
        }

        .auto-style3 {
            height: 25px;
        }

        .tdcommon {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 8px;
        }

        .Button {
            font-family: Calibri;
            font-size: 11px;
        }

        .B_DropDown {
            height: 20px;
            font-size: 11px;
            font-family: Calibri;
            text-align: left;
            padding-left: 6px;
            border-radius: 3px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            padding-bottom: 4px;
        }
    </style>

    <script type="text/javascript">
        function printDiv(divID) {
            //Get the HTML of div
            var divElements = document.getElementById(divID).innerHTML;
            //Get the HTML of whole page
            var oldPage = document.body.innerHTML;

            //Reset the page's HTML with div's HTML only
            document.body.innerHTML =
              "<html><head><title></title></head><body>" +
              divElements + "</body>";
            //Print Page
            window.print();
            //Restore orignal HTML
            document.body.innerHTML = oldPage;
        }
        function PrintPanel() {
            var panel = document.getElementById("<%= Panel1.ClientID %>");
              var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
              printWindow.document.write('<html><head><title>DIV Contents</title>');
              printWindow.document.write('</head><body style="font-size:15px; font-weight:bold;text-align:center" >Production Received Detail(Hour Wise)');
         
              printWindow.document.write('</body></html>');
              printWindow.document.write(panel.innerHTML);
              printWindow.document.close();
              setTimeout(function () {
                  printWindow.print();
              }, 500);
              setTimeout(function () {
                  printWindow.close();
              }, 500);
              return false;
          }
    </script>
    <script type="text/javascript">
        function OnClientShow(sender, args) {
            var contentElem = sender.get_contentElement();
            contentElem.scrollTop = contentElem.scrollHeight;
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
          
            $.urlParam = function (name) {
                var results = new RegExp('[\?&]' + name + '=([^&#]*)')
                                  .exec(window.location.search);

                return (results !== null) ? results[1] || 0 : false;
            }

            if ($.urlParam('dep_id') == 3) {
                  CuttingAvg();

            }

        })

        function CuttingAvg() {

            var page = "/BuyerOrder/BuyerOrderCuttingAvgClosing";

            var $dialog = $('<div id="dialog-CuttingAvgModal1"></div>')
                .html('<iframe style="border: 0px; " src="' + page + '" id="ifrmLeftOver" width="100%" height="100%"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: true,
                    show: 'blind',
                    hide: 'blind',
                    height: 650,
                    width: 1350,
                    title: "Final Cutting Avg.",
                    close: function () {
                    },
                });
            $dialog.prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
            $dialog.dialog('open');

        }
        function closeCuttingAvgModal() {
            $("#dialog-CuttingAvgModal1").dialog("close")
        }
        window.closeCuttingAvgModal = closeCuttingAvgModal

        function zoomIn() {
            alert("in");
            var Page = document.getElementById('Body');
            var zoom = parseInt(Page.style.zoom) + 10 + '%'
            Page.style.zoom = zoom;
            return false;
        }

        function zoomOut() {
            alert("Out");
            var Page = document.getElementById('Body');
            var zoom = parseInt(Page.style.zoom) - 10 + '%'
            Page.style.zoom = zoom;
            return false;
        }
        function disablenonthursdays(sender, args) {
            for (var day = 0; day < sender._days.all.length; day++) {
                for (var weekday = 0; weekday < 6; weekday++) {
                    if (sender._days.all[day].id != 'calendarValidToDate_day_' + weekday + '_4') {
                        sender._days.all[day].disabled = true;
                        sender._days.all[day].innerHTML = '<div>' + sender._days.all[day].innerText + '</div>';
                    }
                }
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <center>
        <table>
            <tr>
                <td>
               <asp:Label ID="lbl_Dept" Font-Bold="true" Font-Size="Medium" runat="server"></asp:Label></td>
            </tr>
        </table>
    </center>
    <asp:Panel ID="Panel1" runat="server" Height="500px" ScrollBars="Auto">
       <%-- <table style="width: 1267px">
            <tr>
                <td align="left">
                    <uc1:ProductionEntryView runat="server" ID="ProdEntry_View" />
                    <asp:Label ID="lblholidays" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
        </table>--%>
        <table style="width: 100%">
            <tr>
                <td>
                    <uc2:Style_ViewUc runat="server" ID="Style_ViewUc2"  />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <table>
        <tr>
            <td>
                <asp:Label ID="lblprocesscode" runat="server" Visible="false"></asp:Label><asp:Label ID="lblOrdercode" runat="server" Visible="false"></asp:Label><asp:Label ID="lbl_RecCode" runat="server" Visible="false"></asp:Label></td>
        </tr>


    </table>
</asp:Content>

