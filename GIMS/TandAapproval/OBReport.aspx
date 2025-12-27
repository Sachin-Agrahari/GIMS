<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_OBEntry" Codebehind="OBReport.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../TandAapproval/css/main.css" rel="stylesheet" />
    <link href="../TandAapproval/css/WebResource_006.css" rel="stylesheet" />
    <style type="text/css">
        .textbox {
            background-image: url(images/bg.png);
            border: 1px solid #6297BC;
            width: 150px;
        }

        .auto-style1 {
            width: 66px;
        }

        .auto-style2 {
            width: 1256px;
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
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <center>

        <table style="width: 100%; font-family: Calibri;">


            <tr>
                <td class="auto-style1"></td>
                <td class="auto-style2"><span style="font-family: Calibri; text-align: left; font-weight: bold">Prodution Detail</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Premises : 
            <asp:DropDownList ID="ddlPremises" runat="server" CssClass="textbox" OnSelectedIndexChanged="ddlPremises_SelectedIndexChanged" AutoPostBack="true">
                <asp:ListItem>GG236</asp:ListItem>
            </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;&nbsp; Department : 
            <asp:DropDownList ID="ddlDepart" runat="server" Width="122px" CssClass="textbox">
                <asp:ListItem>SWEING</asp:ListItem>
            </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp; Date : 
            <asp:TextBox ID="txtDate" runat="server" CssClass="textbox" OnTextChanged="txtDate_TextChanged" AutoPostBack="true"> </asp:TextBox>
                    <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    &nbsp;<asp:Button ID="BtnView" runat="server" OnClick="BtnView_Click" Text="View" CssClass="button" />
                    <span style="float: right; padding-right: 40px">
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                            Height="25px" Width="25px" OnClientClick="javascript:printDiv('div_table');" CssClass="myButtons" /></span>
                </td>

                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style1">&nbsp;</td>
                <td class="auto-style2">&nbsp;<br />
                </td>
                <td>&nbsp;</td>
            </tr>

            <tr>
                <td class="auto-style1">&nbsp;</td>
                <td class="auto-style2">
                    <asp:Panel ID="Panel1" runat="server" Height="550px" ScrollBars="Auto">
                        <div id="div_table">
                            <table width="100%">
                                <tr>
                                    <td style="text-align: left">
                                        <asp:Label ID="lbl_Date" runat="server"></asp:Label>
                                          &nbsp;&nbsp;|&nbsp;&nbsp; 
                                          <asp:Label ID="lbl_Dept" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Literal ID="Literal1" runat="server"></asp:Literal></td>
                                </tr>
                            </table>
                        </div>
                    </asp:Panel>
                </td>

                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style1">&nbsp;</td>
                <td class="auto-style2">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>

        <br />
        <br />
        <br />
    </center>
</asp:Content>

