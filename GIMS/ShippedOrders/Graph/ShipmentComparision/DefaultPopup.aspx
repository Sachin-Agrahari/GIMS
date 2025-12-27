<%@ Page Language="C#" AutoEventWireup="True" Inherits="Production_Order_Qty_Graph_Order_Qty_CompareGraph_Default" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .span {
            word-spacing: normal;
            letter-spacing: normal;
            display: inline-block;
        }

        .TrStyle {
            border-bottom-style: solid;
            border-width: thin;
            border-bottom-color: #D08AD9;
            width: 100%;
        }

        .TrStyle_None {
            border-bottom-style: none;
            border-width: thin;
            border-bottom-color: #D08AD9;
            border-right-style: solid;
            border-right-color: #D08AD9;
            width: 90px;
        }

        .LastRow {
            border-right-style: solid;
            border-right-color: #D08AD9;
            height: 380px;
            border-width: thin;
        }

        .LastRow_None {
            border-right-style: solid;
            border-right-color: white;
            height: 380px;
            border-width: thin;
        }

        .Padding {
            float: left;
            text-align: left;
            padding-left: 30px;
        }

        .Padding_40 {
            float: left;
            text-align: left;
            padding-left: 45px;
        }

        .Padding_130 {
            float: left;
            text-align: left;
            padding-left: 130px;
        }

        .rotate {
            color: black;
            border: 0px solid red;
            -webkit-transform: rotate(-90deg);
            -moz-transform: rotate(-90deg);
            -o-transform: rotate(-90deg);
            white-space: nowrap;
            display: block;
            bottom: 0;
            width: 20px;
            height: 20px;
            font-family: Calibri;
            font-size: small;
            font-weight: normal;
        }

        .rotate2 {
            color: black;
            border: 0px solid red;
            -webkit-transform: rotate(-90deg);
            -moz-transform: rotate(-90deg);
            -o-transform: rotate(-90deg);
            white-space: nowrap;
            display: block;
            bottom: 0;
            width: 20px;
            height: 20px;
            font-family: Calibri;
            font-size: small;
            font-weight: normal;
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

        .auto-style1 {
            width: 654px;
        }

        .auto-style2 {
            float: left;
            text-align: left;
            padding-left: 30px;
            width: 654px;
        }

        .div {
            word-spacing: -3px;
            letter-spacing: -3px;
        }

        .span {
            word-spacing: normal;
            letter-spacing: normal;
            display: inline-block;
        }

        .main {
            border: 0px solid #000000;
            display: flex;
            flex-flow: row wrap;
            align-content: flex-end;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ScriptManager" runat="server"></asp:ToolkitScriptManager>
        <div>
            <table>
                <tr>
                    <td style="font-family: Calibri; text-align: left; font-weight: bold">
                        <asp:Label ID="lbl_PageTitle" runat="server"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                    <td>
                        <asp:Label ID="lbl_BarHint1" runat="server" Text="" Width="20px" Height="20px" BackColor="#ff9933"></asp:Label></td>

                    <td>Date From : </td>
                    <td>&nbsp;&nbsp;<asp:TextBox ID="txt_DateFrom" runat="server" CssClass="input" AutoPostBack="true" OnTextChanged="txt_DateFrom_TextChanged" Width="90px"> </asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_DateFrom" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    </td>
                    <td>Date To :</td>
                    <td>&nbsp;&nbsp;<asp:TextBox ID="txt_DateTo" runat="server" CssClass="input" AutoPostBack="true" OnTextChanged="txt_DateTo_TextChanged" Width="90px"> </asp:TextBox>
                        <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txt_DateTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    </td>
                    <td>&nbsp;</td>
                    <td rowspan="2">
                        <asp:ImageButton ID="imgbtn_Home" runat="server" Width="38px" Height="34px" AlternateText="Home" ImageAlign="Middle" ImageUrl="~/images/Home Button.jpg" ToolTip="Home" OnClick="imgbtn_Home_Click" /></td>
                    <td rowspan="2">
                        <asp:ImageButton ID="imgbtn_Refress" runat="server" Width="41px" Height="39px" AlternateText="Refress" ImageAlign="Middle" ImageUrl="~/images/Refresh-2-icon.jpg" ToolTip="Refresh" OnClick="imgbtn_Refress_Click" /></td>
                    <td rowspan="2">
                        <asp:ImageButton ID="imbbtn_Back" runat="server" Width="41px" Height="39px" AlternateText="Back" ImageAlign="Middle" OnClick="imbbtn_Back_Click" ImageUrl="~/images/BackbtnImg.png" ToolTip="Back" /></td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Label ID="lbl_BarHint2" runat="server" Text="" Width="20px" Height="20px" BackColor="Green"></asp:Label></td>

                    <td>Date From : </td>
                    <td>&nbsp;&nbsp;<asp:TextBox ID="txt_DateFrom2" runat="server" CssClass="input" AutoPostBack="true" OnTextChanged="txt_DateFrom2_TextChanged" Width="90px"> </asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_DateFrom2" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    </td>
                    <td>Date To :</td>
                    <td>&nbsp;&nbsp;<asp:TextBox ID="txt_DateTo2" runat="server" CssClass="input" AutoPostBack="true" OnTextChanged="txt_DateTo2_TextChanged" Width="90px"> </asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txt_DateTo2" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    </td>
                </tr>
            </table>
            <br />
            <table style="border: 1px; border-color: black; border-style: solid; border-width: thin; float: left" width="830px" height="450px">
                <tr>
                    <td style="font-family: Calibri; font-size: large; text-align: center">
                        <span style="text-align: left; float: left; padding-left: 25px">
                            <asp:Label ID="lbl_Head" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lbl_BarAreaName" runat="server"></asp:Label></span>
                        <span style="text-align: right; float: right; padding-right: 5px">
                            <asp:Label ID="lbl_DateHead" runat="server" Visible="false"></asp:Label>



                        </span>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" id="td_PaddingDatalist" runat="server" style="padding-left: 26px; float: left; text-align: left">
                        <asp:Panel ID="Panel_Scroll" runat="server" ScrollBars="Auto" Width="780" HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1px" BorderColor="#D08AD9">
                            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" HorizontalAlign="Left" Height="300" BorderColor="White" BorderWidth="1px" BorderStyle="Solid">
                                <ItemStyle VerticalAlign="Bottom" CssClass="Grid-Image" HorizontalAlign="Left" />
                                <ItemTemplate>
                                    <asp:Table ID="tbl_DL" runat="server" Width="100%" Style="border-collapse: collapse; border-spacing: 0px; column-span: none">
                                        <asp:TableRow ID="tr_1" runat="server">
                                            <asp:TableCell ID="td_1" runat="server" valign="bottom" CssClass="TrStyle">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lbl_Bar1" runat="server" Text='<%#Eval("QUANTITY1") %>' Font-Size="Small"></asp:Label>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:LinkButton ID="lnkbtn_Bar1" runat="server" BackColor="#ff9933" Width="40px" BorderWidth="1"
                                                                BorderColor="#ff9933" Font-Size="0" OnClick="lnkbtn_Bar1_Click"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:TableCell>
                                            <asp:TableCell ID="td_2" runat="server" valign="bottom" CssClass="TrStyle">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lbl_Bar2" runat="server" Text='<%#Eval("QUANTITY2") %>' Font-Size="Small"></asp:Label>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:LinkButton ID="lnkbtn_Bar2" runat="server" BackColor="Green" Width="40px" BorderWidth="1"
                                                                BorderColor="Green" Font-Size="0" OnClick="lnkbtn_Bar2_Click"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:TableCell>

                                            <asp:TableCell ID="td_1_3" runat="server" class="LastRow">
                                &nbsp;&nbsp;</asp:TableCell>
                                        </asp:TableRow>
                                        <asp:TableRow ID="tr_4" runat="server" Height="20px" VerticalAlign="Top">
                                            <asp:TableCell ID="td_4" runat="server" colspan="3" Style="text-align: center; background-color: white; font-family: Calibri; font-size: small">
                                                <asp:LinkButton ID="lnkbtn_BarAreaName" runat="server" BackColor="White" Width="100%" Font-Size="Small" Font-Names="Calibri"
                                                    Text='<%#Eval("BarAreaName") %>' OnClick="lnkbtn_BarAreaName_Click"></asp:LinkButton>

                                            </asp:TableCell>
                                        </asp:TableRow>
                                        <asp:TableRow ID="TableRow1" runat="server" VerticalAlign="Top">
                                            <asp:TableCell ID="TableCell1" runat="server" colspan="3" Style="text-align: center; background-color: white; font-family: Calibri; font-size: small">
                                                <asp:Label ID="lbl_Per" runat="server" BackColor="White" Width="100%" Font-Size="Small" Font-Names="Calibri"></asp:Label>
                                            </asp:TableCell>
                                        </asp:TableRow>
                                    </asp:Table>
                                </ItemTemplate>
                            </asp:DataList>
                        </asp:Panel>
                    </td>
                </tr>
                <tr id="tr_BottamGraph" runat="server">
                    <td colspan="2" style="font-family: Calibri; font-size: medium; vertical-align: middle; text-align: left; padding-left: 24px" valign="middle">
                        <table style="width: 800px">
                            <tr>
                                <td style="vertical-align: middle; font-family: Calibri">
                                    <asp:Label ID="lbl_Bar1_Total" runat="server"> </asp:Label>
                                </td>


                                <td style="vertical-align: middle; font-family: Calibri">:</td>
                                <td align="left" style="vertical-align: middle">
                                    <asp:Label ID="lbl_bottamBar1" runat="server" Text="" Width="450" Height="20px" Font-Size="Smaller" BackColor="#ff9933" BorderWidth="1" BorderColor="Brown"></asp:Label>
                                    <asp:Label ID="lbl_bottamBar1Value" runat="server" Font-Size="Smaller"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="vertical-align: middle; font-family: Calibri;">
                                    <asp:Label ID="lbl_Bar2_Total" runat="server"> </asp:Label>
                                </td>
                                <td style="vertical-align: middle; font-family: Calibri">:</td>
                                <td align="left" style="vertical-align: middle">
                                    <asp:Label ID="lbl_bottamBar2" runat="server" Text="" Height="20px" Font-Size="Smaller" BackColor="Green" BorderWidth="1" BorderColor="Green"></asp:Label>
                                    <asp:Label ID="lbl_bottamBar2Value" runat="server" Font-Size="Smaller"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
