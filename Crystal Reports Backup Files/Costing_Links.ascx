<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Linking_Controls_Costing_Links" Codebehind="Costing_Links.ascx.cs" %>

<table>
    <tr>
        <td>
            <asp:Button ID="btn_Cost_Eff_Per" runat="server" Text="Costing & Eff. %" CssClass="btnCss"  
                PostBackUrl="~/Production/Report/Costing_And_Eff_Percentage/Default.aspx" />


        </td>
        <td>
            <asp:Button ID="btn_IE_ManPower_Costing" runat="server" Text="IE Manpower Costing" CssClass="btnCss"
                PostBackUrl="~/Production/Report/IE_Manpower_Costing/Default.aspx" />

        </td>
        <td>
            <asp:Button ID="btn_StyleWise_Costing" runat="server" Text="Style Wise Costing" CssClass="btnCss"  
                PostBackUrl="~/Production/Report/StyleWise_Costing/Default.aspx" />
        </td>
    </tr>
</table>
