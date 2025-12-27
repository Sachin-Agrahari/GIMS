<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_FOC_Small_UC" Codebehind="FOC_Small_UC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<style type="text/css">
    .ToolTip {
        background-color: #FFFFFF;
        width: 650px;
        height: 190px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }
</style>
 
<table>
    <tr>
        <td style="font-family: Calibri">Debit Qty </td>
        <td>:
        </td>
        <td style="float: right; text-align: right">
            <asp:LinkButton ID="lnkbtn_DebitQty" runat="server" OnClick="lnkbtn_DebitQty_Click"></asp:LinkButton></td>
    </tr>

    <tr>
        <td style="font-family: Calibri">FOC</td>
        <td>:
        </td>
        <td style="float: right; text-align: right">
            <asp:LinkButton ID="lnkbtn_FOCQty" runat="server" OnClick="lnkbtn_FOC_Click"></asp:LinkButton></td>
    </tr>

    <tr>
        <td style="font-family: Calibri">Cut & Waste </td>
        <td>:
        </td>
        <td style="float: right; text-align: right">
            <asp:LinkButton ID="lnkbtn_Cut_Waste" runat="server" OnClick="lnkbtn_Cut_Waste_Click"></asp:LinkButton></td>
    </tr>

</table>






