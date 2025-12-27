<%@ Control Language="C#" AutoEventWireup="True" Inherits="TandAapproval_Controls_ProcessFabricLaser_new" Codebehind="ProcessFabAccLaser.ascx.cs" %>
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
       <br />

    <asp:Literal ID="Literal1" runat="server"></asp:Literal>

</asp:Panel>
