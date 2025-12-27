<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Controls_ProductionRep_ActVsPlanned" Codebehind="Costing_And_Eff_Percentage.ascx.cs" %>
<%@ Register Src="~/Production/Report/StyleWise_Costing/StyleWiseCosting_Rep.ascx" TagPrefix="uc1" TagName="StyleWiseCosting_Rep" %>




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

    <table width="1200px">
        <tr>
            <td style="padding-left: 0px; font-family: Calibri; text-align: center; font: bolder" colspan="2" rowspan="2">
                <h1><strong>RICHA GROUP</strong></h1>
                <h2>Production Costing &amp; Efficiency %</h2>
            </td>
        </tr>
        <tr>
            <td style="text-align: right;"></td>

        </tr>
        <tr>
            <td style="padding-left: 0px; font-family: Calibri;">Department :
                <asp:Label ID="LblDept" runat="server" Font-Names="Calibri" Font-Bold="true"></asp:Label>

            </td>
            <td style="padding-left: 350px; font-family: Calibri; text-align: right">Date :
                <asp:Label ID="LblDate" runat="server" Font-Names="Calibri" Font-Bold="true"></asp:Label>
                <asp:ImageButton ID="ImageButton2" runat="server" Visible="false" CssClass="myButtons" Height="25px" ImageUrl="~/images/printerImage.jpg" OnClientClick="return PrintPanel();" Width="25px" />
            </td>
        </tr>
        <tr>
            <td colspan="2" style="text-align: center">
                <asp:Literal ID="LtrlPRepActvsPlaned" runat="server"></asp:Literal></td>
        </tr>
    </table>


</asp:Panel>

