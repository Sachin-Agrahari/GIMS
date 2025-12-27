<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_Budgetting_BudgetingReport" CodeBehind="BudgetingReport.ascx.cs" %>
<style type="text/css">
 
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

<style type="text/css" media="print">
.landScape
{ 
 width: 100%; 
 height: 100%; 
 margin: 0% 0% 0% 0%; 
 filter: progid:DXImageTransform.Microsoft.BasicImage(Rotation=3);
} 
</style>
<script type="text/javascript">
    function PrintPanel() {
        var panel = document.getElementById("<%=Panel1.ClientID %>");
        var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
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
<table style='width: 950px;' align="center">
    <tr>
        <td class="auto-style1">
            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" OnItemCommand="DataList1_ItemCommand">
                <ItemTemplate>
                    <asp:LinkButton ID="LnkKey_Number" runat="server" Text='<%#Eval("Item") %>' CommandName="Item"></asp:LinkButton>|
                </ItemTemplate>
            </asp:DataList>
            <hr />
        </td>
    </tr>
</table>
<asp:Panel ID="Panel1" runat="server"  class="landScape">
    <table style='width: 950px;' align="center">
        <%--<tr>
            <td class="auto-style1">
                <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" OnItemCommand="DataList1_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="LnkKey_Number" runat="server" Text='<%#Eval("Item") %>' CommandName="Item"></asp:LinkButton>|
                    </ItemTemplate>
                </asp:DataList>
                <hr />
            </td>
        </tr>--%>
        <tr>
            <td>
                <center><strong>BUDGETING</strong></center>
            </td>
        </tr>
        <tr>
            <td class="auto-style1">
                <asp:Label ID="lblCmpName" runat="server"></asp:Label>
            </td>

        </tr>
        <tr>
            <td class="auto-style1">
                <asp:Label ID="lblCmpAddress" runat="server"></asp:Label>
            </td>
            <td style="text-align: right;">
                <asp:ImageButton ID="ImageButton2" runat="server" CssClass="myButtons" Height="25px" ImageUrl="~/images/printerImage.jpg"
                    OnClientClick="return PrintPanel();" Width="25px" />&nbsp;&nbsp;&nbsp;&nbsp;

            </td>
        </tr>
        <tr>
            <td class="auto-style1">
                <asp:Label ID="lblCmpCity" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border='1' bordercolor="#7e7e7e" style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; width: 950px;'>
                    <tr>
                        <td>
                            <asp:Literal ID="Literal1" runat="server"></asp:Literal></td>
                        <td>
                            <center><asp:Image ID="Image1" runat="server" Height="140px" width="140px" />
                                <asp:Image ID="Image2" runat="server" Height="140px"  width="140px"  />
                            </center>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Literal ID="Literal2" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>

        </tr>
    </table>
</asp:Panel>

