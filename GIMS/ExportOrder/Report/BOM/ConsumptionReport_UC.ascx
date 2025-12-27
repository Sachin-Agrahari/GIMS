<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_BOM_ConsumptionReport_UC" Codebehind="ConsumptionReport_UC.ascx.cs" %>
<%@ Register src="../../../ReportHeader/ReportHeader_UC.ascx" tagname="ReportHeader_UC" tagprefix="uc1" %>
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

<asp:Panel ID="Panel1" runat="server">
    <table style="width:100%">
        <tr>
            <td style="width: 100%; text-align: right">
          
                <asp:ImageButton ID="ImageButton2" runat="server" CssClass="myButtons" Height="25px" ImageUrl="~/images/printerImage.jpg"
                    OnClientClick="return PrintPanel();" Width="25px" />
            </td>
        </tr>
    </table>
          <uc1:ReportHeader_UC ID="ReportHeader_UC1" runat="server" />
    <br />
    <asp:Literal ID="Literal1" runat="server"></asp:Literal>
</asp:Panel>
