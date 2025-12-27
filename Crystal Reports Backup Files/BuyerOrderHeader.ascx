<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Controls_BuyerOrderHeader" Codebehind="BuyerOrderHeader.ascx.cs" %>
<table>
    <tr>
        <td style="font-size: smaller; text-align: Left; width: 200px"><b>Buyer:- </b>
            <asp:Label ID="LblBuyer" runat="server"></asp:Label>
        </td>
        <td style="font-size: smaller; text-align: Left; width: 200px"><b>Style:- </b>
            <asp:Label ID="LblStyle" runat="server"></asp:Label>
        </td>
        <td style="font-size: smaller; text-align: Left; width: 200px"><b>Key Number:-</b><asp:Label ID="LblKey_Number" runat="server"></asp:Label>
        </td>
        <td style="font-size: smaller; text-align: Left; width: 200px"><b>Order Qty:-</b><asp:Label ID="LblQty" runat="server"></asp:Label>
        </td>
          <td style="font-size: smaller; text-align: Left; width: 200px"><b>Currency:-</b><asp:Label ID="lblCurrency" runat="server"></asp:Label>
        </td>
    </tr>
</table>

