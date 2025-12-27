<%@ Control Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_MaterialAnalysis_MaterialAnalysisUC" Codebehind="MaterialAnalysisUC.ascx.cs" %>


<style type="text/css">
    .auto-style2 {
        font-size: large;
    }
    .auto-style3 {
        width: 428px;
    }
</style>


<table width="100%">
    <tr>
        <td align="center" style="font-size: x-large" colspan="2"><strong>Fabric Data</strong></td>

    </tr>

    <tr>
        <td style="font-size: x-large;width:100px; text-align: left;" class="auto-style3" ><asp:Label ID="LblType" runat="server" style="font-size: large; font-weight: 700"></asp:Label>
            </td>
        <td style="font-size: x-large; text-align: right;" ><asp:Label ID="LblFDate" runat="server" style="font-size: large"></asp:Label>
            <span class="auto-style2">&nbsp;To </span> <asp:Label ID="LblTodate" runat="server" style="font-size: large"></asp:Label>&nbsp;</td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Literal ID="LtrMaterialAnalysis" runat="server"></asp:Literal>
        </td>
    </tr>
</table>

