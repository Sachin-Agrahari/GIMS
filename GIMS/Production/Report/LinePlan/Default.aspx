<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_LinePlan_Default" CodeFile="Default.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Charting" TagPrefix="cc1" %>




<%@ Register Src="LinePlan.ascx" TagName="LinePlan" TagPrefix="uc3" %>



<%@ Register Src="PlanProductionSummaryUC.ascx" TagName="PlanProductionSummaryUC" TagPrefix="uc1" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%-- <link href="../css/Css_New.css" rel="stylesheet" />--%>
    <link href="/TandAapproval/css/main.css" rel="stylesheet" />
    <link href="/TandAapproval/css/WebResource_006.css" rel="stylesheet" />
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
            var panel = document.getElementById("<%=Panel1.ClientID %>");
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html><head><title>DIV Contents</title>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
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

        .auto-style4 {
            width: 86px;
        }
    </style>
    <script type="text/javascript">
        function OnClientShow(sender, args) {
            var contentElem = sender.get_contentElement();
            contentElem.scrollTop = contentElem.scrollHeight;
        }
    </script>
    <script type="text/javascript">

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

        function Execute() {
            var ButtonOk = document.getElementById("ctl00_ContentPlaceHolder1_btnLinePlan");
            ButtonOk.style.backgroundColor = "#ff0000";
        }

    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <center>
        <%-- <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
            runat="server" AssociatedUpdatePanelID="UpdatePanel1">
            <ProgressTemplate>
                <div class="divWaiting">

                    <asp:Image ID="imgWait" runat="server"
                        ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" >
            <ContentTemplate>
            </ContentTemplate>
        </asp:UpdatePanel>--%>
        <table style="width: 100%; font-family: Calibri; text-align: left; float: left;">
            <tr>
                <td class="auto-style1"></td>
                <td class="auto-style2">
                    <table style="width: 817px">
                        <tr>
                            <td colspan="15" style="font-family: Calibri; text-align: left; font-weight: bold" class="auto-style3">
                                <asp:Label ID="lblRptHeader" runat="server" Text="LINE PLAN IN GIMS"></asp:Label>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                                <asp:HiddenField ID="HProdData" runat="server" Value="0" />

                            </td>
                        </tr>
                        <tr>


                            <td style="width: 85px">Premises </td>
                            <td style="width: 85px; vertical-align: middle">Dept  </td>
                            <td class="auto-style4">Date&nbsp; </td>
                            <td>To</td>
                            <td></td>
                            <td colspan="2"></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td colspan="2"></td>
                            <td colspan="2"></td>

                        </tr>
                        <tr>


                            <td style="width: 85px; vertical-align: middle">
                                <telerik:RadComboBox ID="ddlPremises" runat="server"
                                    OnSelectedIndexChanged="ddlPremises_SelectedIndexChanged"
                                    AutoPostBack="false" Width="75px" Skin="Default2006" onchange="Execute();">
                                </telerik:RadComboBox>
                            </td>

                            <td style="margin-left: 80px; width: 85px; vertical-align: middle">
                                <telerik:RadComboBox ID="ddlDepart" runat="server" onchange="Execute();"
                                    OnSelectedIndexChanged="ddlDepart_SelectedIndexChanged"
                                    AutoPostBack="false" Width="75px" Skin="Default2006">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="Cutting" Value="3"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Sewing" Value="5"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Embroidery" Value="94,166,196,200"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Finishing" Value="13"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Washing" Value="33"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Packing" Value="80"></telerik:RadComboBoxItem>
                                    </Items>
                                </telerik:RadComboBox>
                            </td>

                            <%--    <asp:DropDownList ID="ddlDepart" runat="server" Width="85px" AutoPostBack="True" CssClass="ProductionDrop"
                                    OnSelectedIndexChanged="ddlDepart_SelectedIndexChanged">
                                    <asp:ListItem Text="Cutting" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Sewing" Value="5"></asp:ListItem>
                                    <asp:ListItem Text="Embroidery" Value="94,166,196,200"></asp:ListItem>
                                    <asp:ListItem Text="Finishing" Value="13"></asp:ListItem>
                                    <asp:ListItem Text="Washing" Value="33"></asp:ListItem>
                                    <asp:ListItem Text="Packing" Value="80"></asp:ListItem>
                                </asp:DropDownList>
                                </td>--%>

                            <td class="auto-style4">
                                <asp:TextBox ID="txtDate" runat="server" CssClass="input" OnTextChanged="txtDate_TextChanged" AutoPostBack="false" Width="80px" onchange="Execute();"></asp:TextBox>
                                <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDateTo" runat="server" CssClass="input" AutoPostBack="false" OnTextChanged="txtDateTo_TextChanged" Width="80px" onchange="Execute();"></asp:TextBox>
                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDateTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                            </td>

                            <td>&nbsp;<asp:Button ID="btnLinePlan" runat="server" Text="View" OnClick="btnLinePlan_Click" Width="66px" Height="25px" /></td>
                            <td>&nbsp;</td>
                            <td>  
                                <telerik:RadComboBox ID="DdlReportType" runat="server" onchange="Execute();"
                                    OnSelectedIndexChanged="DdlReportType_SelectedIndexChanged"
                                    AutoPostBack="true" Width="75px" Skin="Default2006">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="Planned" Value="Planned" Selected="true"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Available" Value="Available"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Both" Value="Both"></telerik:RadComboBoxItem>                                        
                                    </Items>
                                </telerik:RadComboBox>

                            </td>
                            <td>&nbsp;</td>
                            <td>&nbsp;<asp:Button ID="btnOBDownload" runat="server" Text="Download OB" Width="105px" Visible="false" Height="25px" OnClick="btnOBDownload_Click" /></td>
                            <td>&nbsp;</td>
                            <td colspan="2">&nbsp;</td>

                            <td>&nbsp;&nbsp;
                                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                                        Height="25px" Width="25px" OnClientClick="return PrintPanel();" CssClass="myButtons" />
                                <asp:Label ID="lbl_IsDirectGarph" runat="server" Text="No" Visible="false"></asp:Label>
                            </td>
                            <td>&nbsp;
                                     <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/ZoomIn.png" Visible="false"
                                         Height="20px" Width="20px" OnClientClick="zoomIn()" />
                                &nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/images/ZoomOut.jpg" Visible="false"
                                    Height="20px" Width="20px" OnClientClick="zoomOut()" />
                            </td>
                        </tr>
                    </table>
                </td>
                <td>&nbsp;</td>
            </tr>

            <tr>
                <td class="auto-style1">&nbsp;</td>
                <td class="auto-style2">
                    <asp:Panel ID="Panel1" runat="server">
                        <uc3:LinePlan ID="LinePlan1" runat="server" />
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">&nbsp;</td>
                <td class="auto-style2">
                    <asp:Panel ID="Panel2" runat="server">
                        <uc1:PlanProductionSummaryUC ID="PlanProductionSummaryUC1" runat="server" />
                    </asp:Panel>
                </td>
            </tr>
        </table>





































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































    </center>
</asp:Content>


