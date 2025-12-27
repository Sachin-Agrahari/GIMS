<%@ Control Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Fab_Sum_After_Shipped_Final_Fabric_FinalFabric_UC" Codebehind="FinalFabric_UC.ascx.cs" %>




<asp:DataList ID="DTList" runat="server" OnItemDataBound="DTList_ItemDataBound" Width="100%">
    <ItemTemplate>        
        <asp:HiddenField ID="HKeyNumber" runat="server" Value='<%#Eval("Key_Number")%>' />
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
         <H2> .</H2>
    </ItemTemplate>
</asp:DataList>

