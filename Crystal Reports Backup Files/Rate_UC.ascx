<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_Rate_UC" Codebehind="Rate_UC.ascx.cs" %>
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
 
<strong>Rate Breakup</strong>
            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Vertical" >
                <ItemTemplate>
                    <asp:Label ID="LnkKey_Number" runat="server" Text='<%#Eval("Rate") %>' CommandName="Item"></asp:Label>
                </ItemTemplate>
            </asp:DataList>




