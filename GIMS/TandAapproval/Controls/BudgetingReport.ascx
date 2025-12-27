<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_BudgetingReport" Codebehind="BudgetingReport.ascx.cs" %>
<style type="text/css">
 
</style>

<table style='width:1000px;' align="center" >
    <tr>
        <td class="auto-style1">
            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" OnItemCommand="DataList1_ItemCommand">
                <ItemTemplate>
                    <asp:LinkButton ID="LnkKey_Number" runat="server" Text='<%#Eval("Item") %>' CommandName="Item"></asp:LinkButton>|
                </ItemTemplate>
            </asp:DataList>
            <hr />
            </td>     
    </tr>
    <tr>
        <td><Center><strong>BUDGTING</strong></Center></td>     
    </tr>
    <tr>
        <td class="auto-style1">
            <asp:Label ID="lblCmpName" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td class="auto-style1">
            <asp:Label ID="lblCmpAddress" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td class="auto-style1">
            <asp:Label ID="lblCmpCity" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td>
    <table  border='1' bordercolor="#7e7e7e" style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width:1000px;'>
        <tr>
            <td>  <asp:Literal ID="Literal1" runat="server"></asp:Literal></td>
            <td> <center><asp:Image ID="Image1" runat="server" Height="140px" /></center></td>
        </tr>
         </table>   
            </td>  
    </tr>
    <tr>
        <td >
            <asp:Literal ID="Literal2" runat="server"></asp:Literal>
        </td>
    </tr>
    <tr>
        <td >&nbsp;</td>
       
    </tr>
</table>

