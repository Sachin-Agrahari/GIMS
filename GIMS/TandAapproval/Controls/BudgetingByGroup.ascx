<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_BudgetingByGroup" Codebehind="BudgetingByGroup.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<link href="../../css/main.css" rel="stylesheet" />

<div id="DvdPop" style="text-align: right; width: 98%">

    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
        Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
    &nbsp;
        <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
            Height="22px" Width="22px" CssClass="myButtons" OnClick="ImageButton2_Click" />
</div>


<telerik:RadScriptManager ID="RadScriptManager1" runat="server">
</telerik:RadScriptManager>
<telerik:RadGrid ID="GrdBudgetingGroup" runat="server" Skin="Office2007" HeaderStyle-HorizontalAlign="Left" AllowSorting="true"
    ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Bold="true" OnColumnCreated="GrdBudgetingGroup_ColumnCreated" ShowFooter="true"
     OnItemDataBound="GrdBudgetingGroup_ItemDataBound" OnDataBound="GrdBudgetingGroup_DataBound">
</telerik:RadGrid>


<asp:GridView ID="GridView1" runat="server" Visible="false">
</asp:GridView>


<asp:HiddenField ID="HkeyNumber" runat="server" />



