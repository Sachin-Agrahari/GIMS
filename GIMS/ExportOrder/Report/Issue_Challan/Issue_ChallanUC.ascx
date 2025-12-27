<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_Issue_Challan_Issue_ChallanUC" Codebehind="Issue_ChallanUC.ascx.cs" %>

<style type="text/css">
    .TBL {
        border: 3px #becbcb solid;
        -webkit-border-radius: 10px;
        -moz-border-radius: 10px;
        border-radius: 10px;
        -moz-box-shadow: 0px -6px 11px 2px #888888;
        -webkit-box-shadow: 0px -6px 11px 2px #888888;
        box-shadow: 0px -6px 11px 2px #888888;
        display: normal;
        width: 100%;
        padding-left: 20px;
    }


    @media print {
        .myButtons {
            visibility: hidden;
        }
    }

    .Break {
        page-break-before: always;
    }
</style>
<style type="text/css">
    @media print {
        .page-break {
            height: 0;
            page-break-before: always;
            margin: 0;
            border-top: none;
        }

        .myButtons {
            visibility: hidden;
        }
    }

    body, p, span, td, a {
        font-size: 9pt;
        font-family: Arial, Helvetica, sans-serif;
    }

    body {
        margin-left: 2em;
        margin-right: 2em;
    }

    .page {
        height: 842px;
        /*width: 595px;*/
        padding-top: 5px;
        page-break-after: always;
        font-family: Arial, Helvetica, sans-serif;
        position: relative;
        border-bottom: 1px solid #000;
    }
</style>

<script type="text/javascript">
    function PrintPanel() {
        var panel = document.getElementById("<%=PnlIssueChallan.ClientID %>");
        var printWindow = window.open('', '', 'height=800,width=1200,scrollbars=1');
        printWindow.document.write('<html><head><title></title>');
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


<div style="padding-left:15PX;">
    <table  class="TBL" >
        <tr>
            <td style="width: 80%">
                <asp:CheckBoxList ID="ChkPrintList" runat="server" RepeatDirection="Horizontal"></asp:CheckBoxList>

            </td>
            <td style="width: 20%"></td>

            <td style="text-align: right;">
                <asp:Button ID="BtnPrint" runat="server" Text="Print" OnClick="BtnPrint_Click" />
            </td>
            <td>

                <asp:ImageButton ID="ImageButton2" runat="server" CssClass="myButtons" Height="25px" ImageUrl="~/images/printerImage.jpg"
                    OnClientClick="return PrintPanel();" Width="25px" />

            </td>
        </tr>

    </table>

    </div>
    <asp:Panel ID="PnlIssueChallan" runat="server" Width="100%" >
        <asp:DataList ID="dataList1" runat="server" CellSpacing="10" RepeatColumns="1" RepeatDirection="Horizontal" OnItemDataBound="dataList1_ItemDataBound" Width="100%">

            <ItemTemplate>
                <asp:HiddenField ID="HcopyType" runat="server" Value='<%# Eval("Copyname") %>' />
                <table border="1" cellspacing="0" width="100%">
                    <tr>
                        <td>
                            <asp:Literal ID="LtrChallan" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
            <ItemStyle Width="100%" />
        </asp:DataList>
    </asp:Panel>

<div class="Break"></div>

