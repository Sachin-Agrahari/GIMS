<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_OperationBreakDownReport_OperationBreakup_Multi" Codebehind="OperationBreakup_Multi.aspx.cs" %>

<!DOCTYPE html>
<link href="../../css/main.css" rel="stylesheet" />
<script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
<link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
<script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
<style type="text/css">
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 150px;
    }

    .auto-style1 {
        width: 574px;
    }

    .auto-style2 {
        width: 14px;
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

    .auto-style3 {
        width: 150px;
    }
</style>
<script type="text/javascript">

    $(document).ready(function () {
        $(".export").on('click', function (event) {

            var panel = document.getElementById("<%=Panel2.ClientID %>");

            var csvData = 'data:application/csv;charset=utf-8,' + encodeURIComponent(panel.innerHTML);
            var filename = "OB.xls";
            $(this)
              .attr({
                  'download': filename,
                  'href': csvData,
                  'target': '_blank'
              });

        });
    })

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

        function Export() {
            // var panel = $("#div_Print").html()
            var panel = document.getElementById("<%=Panel2.ClientID %>");

            var csvData = 'data:application/csv;charset=utf-8,' + encodeURIComponent(panel.innerHTML);
            var filename = "data.xls";
            $(this)
              .attr({
                  'download': filename,
                  'href': csvData,
                  'target': '_blank'
              });

            // window.open('data:application/vnd.ms-excel,' + encodeURIComponent(panel.innerHTML));


        }

        function PrintPanel() {
            var panel = document.getElementById("<%=Panel2.ClientID %>");
            var PnlHead = document.getElementById("<%=PnlHead.ClientID %>");
            var printWindow = window.open('', '', 'height=600,width=1200,scrollbars=1');
            printWindow.document.write('<html><head><title>DIV Contents</title>');
            printWindow.document.write('</head><body >');
            printWindow.document.write('<center><b><font=medium>');
            printWindow.document.write(PnlHead.innerHTML);
            printWindow.document.write('</font></b></center>');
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


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <table style="width: 90%; font-family: Calibri; text-align: left">
            <tr>
                <td style="font-weight: bold; font-size: medium" colspan="8" align="center">
                    <asp:Panel ID="PnlHead" runat="server" Style="text-align: center;">
                        Operation Break-Down Report
                    </asp:Panel>

                </td>
            </tr>
            <tr>

                <%--<td>
                    Permises :
                </td>
                 <td>
                     <asp:DropDownList ID="dd_Premises" runat="server" CssClass="textbox" AutoPostBack="True" OnSelectedIndexChanged="dd_Premises_SelectedIndexChanged"   >
                         <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                </td>--%>

                <td style="width: 200px">Buyer :
                </td>
                <td>
                    <asp:DropDownList ID="dd_Buyer" runat="server" CssClass="textbox" AutoPostBack="True" OnSelectedIndexChanged="dd_Buyer_SelectedIndexChanged">
                        <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="width: 200px">Style :
                </td>
                <td class="auto-style3">
                    <asp:DropDownList ID="dd_Style" runat="server" CssClass="textbox" AutoPostBack="True" OnSelectedIndexChanged="dd_Style_SelectedIndexChanged">
                        <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="width: 200px">Garment :
                </td>
                <td>
                    <asp:DropDownList ID="dd_Garment" runat="server" CssClass="textbox" AutoPostBack="True" OnSelectedIndexChanged="dd_Garment_SelectedIndexChanged">
                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="width: 200px">OB Stage :
                </td>
                <td>
                    <asp:DropDownList ID="dd_OBStage" runat="server" CssClass="textbox" >
                        <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="width: 200px">
                    <asp:Button ID="btn_View" runat="server" Text="View" CssClass="button" OnClick="btn_View_Click" /></td>
                <td style="width: 75px;"><%--<asp:ImageButton ID="imgbtn_Print" runat="server" ImageUrl="~/images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:printDiv('div_Print');" CssClass="myButtons" onclick="Export()" />--%>

                    <a href="javascript:void(0);" class="export" onclick="Export()">
                        <img src="../../../images/ExcelNew.png" style="width: 25px;" />
                    </a>

                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                        Height="25px" Width="25px" OnClientClick="return PrintPanel();" CssClass="myButtons" />
                </td>
            </tr>
        </table>

        <div id="div_Print">
            <asp:Panel ID="Panel2" runat="server">

                <table style="width: 100%; font-family: Calibri" id="tbl_Data" runat="server">

                    <%--  <tr>
        <td colspan="3" style="font-size: x-large; font-weight: bold;text-align:left">GAURAV INTERNATIONAL </td>
        <td colspan="5" style="font-size: medium; font-weight: bold; text-align: right">Operation Break-Down Report</td>
    </tr>--%>
                    <tr style="font-weight: bold; font-size: small">
                        <td style="text-align: left">Style </td>
                        <td>
                            <asp:Label ID="lbl_Style" runat="server" Text="-"></asp:Label></td>
                        <td class="auto-style1"></td>
                        <td style="text-align: left">SMV </td>
                        <td style="text-align: right;" class="auto-style2">
                            <asp:Label ID="lbl_SMV" runat="server" Text="-"></asp:Label></td>
                        <td></td>
                        <td style="text-align: left">Day Target </td>
                        <td style="text-align: right;">
                            <asp:Label ID="lbl_DayTarget" runat="server" Text="-"></asp:Label></td>
                    </tr>
                    <tr style="font-weight: bold; font-size: small">
                        <td style="text-align: left">Garment </td>
                        <td>
                            <asp:Label ID="lbl_Garment" runat="server" Text="-"></asp:Label></td>
                        <td class="auto-style1"></td>
                        <td style="text-align: left">Eff. % </td>
                        <td style="text-align: right;" class="auto-style2">
                            <asp:Label ID="lbl_EffPer" runat="server" Text="-"></asp:Label></td>
                        <td></td>
                        <td style="text-align: left">Target / Hr</td>
                        <td style="text-align: right;">
                            <asp:Label ID="lbl_TargetPerHour" runat="server" Text="-"></asp:Label></td>
                    </tr>
                    <tr style="font-weight: bold; font-size: small">
                        <td style="text-align: left">Buyer </td>
                        <td>
                            <asp:Label ID="lbl_Buyer" runat="server" Text="-"></asp:Label></td>
                        <td class="auto-style1"></td>
                        <td style="text-align: left">Factory</td>
                        <td style="text-align: right;" class="auto-style2">
                            <asp:Label ID="lbl_Factory" runat="server" Text="-"></asp:Label></td>
                        <td></td>
                        <td style="text-align: left">No. of Manpower</td>
                        <td style="text-align: right;">
                            <asp:Label ID="lbl_NoOfMc" runat="server" Text="-"></asp:Label></td>
                    </tr>
                    <tr style="font-weight: bold; font-size: small">
                        <td style="text-align: left">Date </td>
                        <td>
                            <asp:Label ID="lbl_Date" runat="server" Text="-"></asp:Label></td>
                        <td class="auto-style1"></td>
                        <td style="text-align: left">IE User </td>
                        <td style="text-align: right;" class="auto-style2">
                            <asp:Label ID="lbl_IEUser" runat="server" Text="-"></asp:Label></td>
                        <td style="width: 70px"></td>
                        <td></td>
                        <td></td>
            <%--            <td style="text-align: left">No. of Helper</td>
                        <td style="text-align: right;">
                            <asp:Label ID="lbl_NoOfHelper" runat="server" Text="-"></asp:Label></td>--%>

                    </tr>
                    <tr style="font-weight: bold; font-size: small">
                        <td></td>
                        <td></td>
                        <td class="auto-style1"></td>
                        <td style="text-align: left">No. of Hours</td>
                        <td style="text-align: right;">
                            <asp:Label ID="lbl_NoOfHours" runat="server" Text="-"></asp:Label></td>
                        <td></td>
                        <td style="text-align: left">Planned Minutes</td>
                        <td style="text-align: right;">
                            <asp:Label ID="lbl_PlannedMinutes" runat="server" Text="-"></asp:Label></td>
                    </tr>

                </table>

                <table style="width: 100%; font-family: Calibri">
                    <tr>
                        <td colspan="2">
                            <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                        </td>
                    </tr>
                    <tr style="font-size: x-small; text-align: left">
                        <td>&nbsp;</td>
                        <td></td>
                    </tr>
                    <tr style="font-size: x-small; text-align: left">
                        <td>&nbsp;</td>
                        <td></td>
                    </tr>
                    <tr>
                        <td style="vertical-align: top; width: 40%">
                            <asp:Literal ID="Literal2" runat="server"></asp:Literal>
                        </td>
                        <td style="vertical-align: top; text-align: right; width: 50%">
                            <asp:Literal ID="Literal3" runat="server"></asp:Literal>
                        </td>
                    </tr>
                    <tr style="font-size: x-small; text-align: left">
                        <td></td>
                        <td></td>
                    </tr>

                    <tr style="font-size: x-small; text-align: left; font-style: italic;" id="tr_Footer" runat="server" visible="false">
                        <td>Printed On : 
                            <asp:Literal ID="ltr_PrintedDateTime" runat="server"></asp:Literal>
                        </td>
                        <td>Printed By : 
                            <asp:Literal ID="ltr_PrintedBy" runat="server"></asp:Literal>
                        </td>
                    </tr>

                </table>

            </asp:Panel>
        </div>
    </form>
</body>
</html>
