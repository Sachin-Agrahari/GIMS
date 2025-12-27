<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Graph_SewingRec" Codebehind="SewingRec.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Charting" TagPrefix="cc1" %>
<%@ Register Src="Graph_PremisesWise.ascx" TagName="Graph_PremisesWise1" TagPrefix="uc2" %>
<%@ Register Src="Graph_DeptWise.ascx" TagName="Graph_DeptWise1" TagPrefix="uc4" %>
<%@ Register Src="../../Report/LinePlan_Available/LinePlan_Available.ascx" TagName="LinePlan_Available" TagPrefix="uc6" %>
<%@ Register src="../../Report/ProductionReport_View/ProductionReportUC.ascx" tagname="ProductionReportUC" tagprefix="uc1" %>
<%@ Register src="../../Report/ProductionReport_LineHourWiseView/ProductionReport_LineHourWiseViewUC.ascx" tagname="ProductionReport_LineHourWiseViewUC" tagprefix="uc5" %>
<%@ Register src="../../Report/LinePlan/LinePlan.ascx" tagname="LinePlan" tagprefix="uc3" %>

<%@ Register src="Graph_DeptWise.ascx" tagname="Graph_DeptWise" tagprefix="uc7" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%-- <link href="../css/Css_New.css" rel="stylesheet" />--%>
    <link href="../TandAapproval/css/main.css" rel="stylesheet" />
    <link href="../TandAapproval/css/WebResource_006.css" rel="stylesheet" />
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
        .input {}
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

        function ChangeButtonColour() {
          
            var BtnView = document.getElementById("<%=BtnView.ClientID %>");
            BtnView.style.backgroundColor = "#f47121";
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
          <asp:Label ID="lblholidays" runat="server" Visible="false"></asp:Label>
        <table style="width: 100%; font-family: Calibri; text-align: left; float: left;">
            <tr>
                <td class="auto-style1"></td>
                <td class="auto-style2">
                    <table>
                        <tr>
                            <td colspan="16" style="font-family: Calibri; text-align: left; font-weight: bold" class="auto-style3">Production Detail  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                        </tr>
                        <tr>


                            <td style="width: 85px">Premises </td>
                            <td style="width: 85px; vertical-align: middle">Dept  </td>

                            <td>Date&nbsp; </td>


                            <td colspan="15"></td>

                        </tr>
                        <tr>


                            <td style="width: 85px; vertical-align: middle">
                                <telerik:RadComboBox ID="ddlPremises" runat="server"
                                    OnSelectedIndexChanged="ddlPremises_SelectedIndexChanged"
                                    AutoPostBack="true" Width="75px" Skin="Default2006">
                                </telerik:RadComboBox>
                            </td>

                            <td style="margin-left: 80px; width: 85px; vertical-align: middle">
                                <telerik:RadComboBox ID="ddlDepart" runat="server"
                                    OnSelectedIndexChanged="ddlDepart_SelectedIndexChanged"
                                    AutoPostBack="true" Width="75px" Skin="Default2006">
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

                            <td>
                                 <asp:TextBox ID="txtDate" runat="server" CssClass="input"  AutoPostBack="false"  onchange="ChangeButtonColour();"  Width="80px"></asp:TextBox>
<%--                                <asp:TextBox ID="txtDate" runat="server" CssClass="input" OnTextChanged="txtDate_TextChanged" AutoPostBack="true" Width="80px"></asp:TextBox>--%>
                                <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                            </td>
                            <td>
                               
                                <asp:TextBox ID="txtDateTo" runat="server" CssClass="input" Visible="false" AutoPostBack="True" OnTextChanged="txtDateTo_TextChanged" Width="80px"></asp:TextBox>
                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDateTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                            </td>
                           
                            <td>&nbsp;<asp:Button ID="BtnView" runat="server" OnClick="BtnView_Click" Text="Detail" Width="63px" Height="25px" /></td>
                            <td>&nbsp;<asp:Button ID="btnGraph" runat="server" Text="Graph" OnClick="btnGraph_Click" Width="63px" Height="25px" /></td>
                            <td>&nbsp;<asp:Button ID="btnLinePlan" runat="server" Text="Line Plan" Visible="false"  OnClick="btnLinePlan_Click" Width="66px" Height="25px" /></td>
                            <td>&nbsp;<asp:Button ID="btn_LinePlan_Avaliable" runat="server" Text="Line Availability" Visible="false"  Width="105px" Height="25px" OnClick="btn_LinePlan_Avaliable_Click" /></td>
                            <td>&nbsp;<asp:Button ID="btnOBDownload" runat="server" Text="Download OB" Width="105px" Height="25px" OnClick="btnOBDownload_Click" /></td>
                            <td>&nbsp;<asp:Button ID="btnSalesGraph" runat="server" Text="Sales Graph" Width="105px" Height="25px" OnClick="btnSalesGraph_Click" /></td>
                            <td>&nbsp;<asp:Button ID="btnShipmentAnalysis" runat="server" Text="Shipment Analysis" Width="145px" Height="25px" OnClick="btnShipmentAnalysis_Click" /></td>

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
            <%--   <tr>
                    <td class="auto-style1">&nbsp;</td>
                    <td class="auto-style2">&nbsp;<br />
                    </td>
                    <td>&nbsp;</td>
                </tr>--%>
            <tr>
                <td class="auto-style1">&nbsp;</td>
                <td class="auto-style2">
                    <asp:Panel ID="Panel1" runat="server">
                        <%--Height="560px" ScrollBars="Auto">--%>
                        <div id="div_table">
                            <table width="100%" id="tbl_All" runat="server">
                                <tr>
                                    <td style="text-align: left; font-family: Calibri;">
                                        <asp:Label ID="lbl_Date" runat="server"></asp:Label>

                                        <asp:Label ID="lbl_Dept" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Panel ID="Panal_AllUC" runat="server">
                                        
                                            <uc3:LinePlan ID="LinePlan1" runat="server" Visible="False" />

                                            <uc1:ProductionReportUC ID="ProductionReportUC1" runat="server" />
                                      
                                            <asp:Panel ID="Panal_Graph" runat="server">
                                                <uc2:Graph_PremisesWise1 ID="Graph_PremisesWise1" runat="server" />
                                            </asp:Panel>


                                            <uc4:Graph_DeptWise1 ID="Graph_DeptWise1" runat="server" />
                                        </asp:Panel>
                                        <span style="padding-left: 200px;">
                                            <uc5:ProductionReport_LineHourWiseViewUC ID="ProductionReport_LineHourWiseViewUC1" runat="server" Visible="false" />
                                            
                                        </span>
                                        <uc6:LinePlan_Available ID="LinePlan_Available1" runat="server" />
                                        <br />
                                        <br />
                                        <br />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </asp:Panel>
                </td>
            </tr>

        </table>































































































































        































































































































        































































































































        































































































































        































































































































        































































































































        































































































































        































































































































    </center>
</asp:Content>


