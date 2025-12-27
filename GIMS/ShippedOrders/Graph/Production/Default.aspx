<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Graph_Production_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
            width: 70px;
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

    <style>
        .ItemCss {
            border-bottom-color: black;
            border-bottom-width: 2px;
        }

        .ItemCssBlank {
            border-bottom-color: white;
            border-bottom-width: 1px;
        }
    </style>
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     
        <div>

            <table>
                <tr>
                    <td style="font-family: Calibri; text-align: left; font-weight: bold">
                        <asp:Label ID="lbl_PageTitle" runat="server"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                    <td>Date From : </td>
                    <td>&nbsp;&nbsp;<asp:TextBox ID="txt_DateFrom" runat="server" CssClass="input" AutoPostBack="true" OnTextChanged="txt_DateFrom_TextChanged" Width="100px"> </asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_DateFrom" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    </td>
                    <td>Date To :</td>
                    <td>&nbsp;&nbsp;<asp:TextBox ID="txt_DateTo" runat="server" CssClass="input" AutoPostBack="true" OnTextChanged="txt_DateTo_TextChanged" Width="100px"> </asp:TextBox>
                        <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txt_DateTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    </td>
                    <td>&nbsp;</td>
                    <td>
                        <asp:ImageButton ID="img_ViewType" runat="server" Width="30px" Height="30px" AlternateText="" ImageAlign="Middle" ImageUrl="~/images/GraphView.png" ToolTip="Graph View" OnClick="img_ViewType_Click" /></td>
                    <td>
                        <asp:ImageButton ID="imgbtn_Home" runat="server" Width="38px" Height="34px" AlternateText="Home" ImageAlign="Middle" ImageUrl="~/images/Home Button.jpg" ToolTip="Home" OnClick="imgbtn_Home_Click" /></td>
                    <td>
                        <asp:ImageButton ID="imgbtn_Refress" runat="server" Width="41px" Height="39px" AlternateText="Refress" ImageAlign="Middle" ImageUrl="~/images/Refresh-2-icon.jpg" ToolTip="Refresh" OnClick="imgbtn_Refress_Click" /></td>
                    <td>
                        <asp:ImageButton ID="imbbtn_Back" runat="server" Width="41px" Height="39px" AlternateText="Back" ImageAlign="Middle" OnClick="imbbtn_Back_Click" ImageUrl="~/images/BackbtnImg.png" ToolTip="Back" /></td>
                    <td style="font-size: 15px; font-family: Calibri; font-weight: bold">
                        <asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px" AlternateText="Print" ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" /></td>
                    <script type="text/javascript">

                        function PrintPanel() {
                            var FDate = document.getElementById("<%=txt_DateFrom.ClientID %>");
                            var TDate = document.getElementById("<%=txt_DateTo.ClientID %>");
                            var panel = document.getElementById("<%=Panel_Grid.ClientID %>");
                            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
                            printWindow.document.write('<html><head><title></title>');
                            printWindow.document.write('<span style="font-size:25px;font-family:Calibri;font-weight:bold">RICHA & CO./ GAURAV INTERNATIONAL </span> <BR> <span style="font-size:23px;font-family:Calibri;font-weight:bold">CONSOLIDATE ORDER SUMMARY</span><BR><span style="font-size:21px;font-family:Calibri;font-weight:bold">Unshipped orders as on ' + FDate.value + ' - ' + TDate.value + '<span></head><body >');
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
                </tr>
            </table>
            <br />
              <center>
            <table id="tbl_Graph" runat="server" style="border: 1px; border-color: black; border-style: solid; border-width: thin; " width="1100px" height="450px">
                <tr>
                    <td style="font-family: Calibri; font-size: large; text-align: center">
                        <span style="text-align: left; float: left; padding-left: 25px">
                            <asp:Label ID="lbl_Head" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lbl_BarAreaName" runat="server" Visible="false"></asp:Label></span>
                        <span style="text-align: right; float: right; padding-right: 15px">
                            <asp:Label ID="lbl_DateHead" runat="server"></asp:Label>


                            <asp:CheckBox ID="chk_IsProjected" runat="server" AutoPostBack="True" OnCheckedChanged="chk_IsProjected_CheckedChanged" Visible="False" />
                        </span>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" id="td_PaddingDatalist" runat="server" style="padding-left: 26px; float: left; text-align: left">
                        <asp:Panel ID="Panel_Scroll" runat="server" ScrollBars="Auto" Width="1100" HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1px" BorderColor="#D08AD9">
                            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" HorizontalAlign="Left" Height="300" BorderColor="White" BorderWidth="1px" BorderStyle="Solid">
                                <ItemStyle VerticalAlign="Bottom" CssClass="Grid-Image" HorizontalAlign="Left" />
                                <ItemTemplate>
                                    <asp:Table ID="tbl_DL" runat="server" Width="100%" Style="border-collapse: collapse; border-spacing: 0px; column-span: none">
                                        <asp:TableRow ID="tr_1" runat="server">
                                            <asp:TableCell ID="td_1" runat="server" valign="bottom" CssClass="TrStyle">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lbl_Bar1" runat="server" Text='<%#Eval("QUANTITY") %>' Font-Size="Small"></asp:Label>
                                                        </td>
                                                        <%--  <td>
                                                <asp:Label ID="lbl_Bar2_2nd" runat="server" Text='<%#Eval("Net") %>' CssClass="rotate"></asp:Label>
                                            </td>--%>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <div id="main" class="main">
                                                                <%--  <asp:LinkButton ID="lnkbtn_Bar2_2nd" runat="server" BackColor="#6C1E83" Width="40px" BorderWidth="1" Font-Size="0"
                                                        BorderColor="Green" OnClick="lnkbtn_Bar2_2nd_Click"></asp:LinkButton>--%>
                                                                <asp:LinkButton ID="lnkbtn_Bar1" runat="server" BackColor="#ff9933" Width="40px" BorderWidth="1"
                                                                    BorderColor="Brown" Font-Size="0" OnClick="lnkbtn_Bar1_Click"></asp:LinkButton>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:TableCell>


                                            <asp:TableCell ID="td_1_3" runat="server" class="LastRow">
                                &nbsp;&nbsp;</asp:TableCell>
                                        </asp:TableRow>
                                        <asp:TableRow ID="tr_4" runat="server" Height="30px" VerticalAlign="Top">
                                            <asp:TableCell ID="td_4" runat="server" colspan="3" Style="text-align: center; background-color: white; font-family: Calibri; font-size: small">
                                                <asp:LinkButton ID="lnkbtn_BarAreaName" runat="server" BackColor="White" Width="100%" Font-Size="Small" Font-Names="Calibri"
                                                    Text='<%#Eval("BarAreaName") %>' OnClick="lnkbtn_BarAreaName_Click"></asp:LinkButton>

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
                        <table style="width: 1100px">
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

                        </table>
                    </td>
                </tr>
            </table>
          
            <table id="tbl_Grid" runat="server" style="border: 1px; border-color: black; border-style: solid; border-width: thin; " width="1100px" height="450px" visible="false">
                <tr>
                    <td style="font-family: Calibri; font-size: large; text-align: center">
                        <span style="text-align: left; float: left; padding-left: 25px">
                            <asp:Label ID="lbl_Head2" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lbl_BarAreaName2" runat="server" Visible="false"></asp:Label></span>
                        <span style="text-align: right; float: right; padding-right: 15px">
                            <asp:Label ID="lbl_DateHead2" runat="server"></asp:Label>


                            <asp:CheckBox ID="chk_IsProjected2" runat="server" AutoPostBack="True" Visible="false" OnCheckedChanged="chk_IsProjected_CheckedChanged" />
                        </span>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" id="td1" runat="server" style="padding-left: 26px; float: left; text-align: left">
                        <asp:Panel ID="Panel_Grid" runat="server" ScrollBars="Auto" Height="450" Width="780">
                            <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            </center>
        </div>

</asp:Content>

