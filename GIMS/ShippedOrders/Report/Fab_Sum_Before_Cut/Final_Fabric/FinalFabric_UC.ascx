<%@ Control Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Final_Fabric_FinalFabric_UC" Codebehind="FinalFabric_UC.ascx.cs" %>

<%--<style type="text/css">
    Table {
        page-break-before:always;        
    }
</style>--%>


<asp:DataList ID="DTList" runat="server" OnItemDataBound="DTList_ItemDataBound" Width="100%">
    <ItemTemplate>
         <asp:Label ID="LblNarration" runat="server"></asp:Label>   
        <asp:HiddenField ID="HKeyNumber" runat="server" Value='<%#Eval("Key_Number")%>' />
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
    </ItemTemplate>
</asp:DataList>

