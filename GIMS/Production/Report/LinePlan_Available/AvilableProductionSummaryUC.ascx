<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Report_LinePLanAvailable_ActualProductionSummaryUC" Codebehind="AvilableProductionSummaryUC.ascx.cs" %>

<table>
    <tr>
        <td>
            <asp:DataList ID="DListActualProductionSummary" runat="server" OnItemDataBound="DListActualProductionSummary_ItemDataBound">
                <ItemTemplate>
                    <asp:HiddenField ID="Hcompcode" runat="server" Value='<%#Eval("COMPCODE") %>' />
                    <asp:Literal ID="LtrlActualProductionSummary" runat="server"></asp:Literal>
                </ItemTemplate>

            </asp:DataList>
        </td>
    </tr>
</table>
<table style="width:100%" >

    <tr>
       
        <td style="text-align:left;padding-left:50px;font-family:Calibri; font-size:medium">
            <asp:Label ID="LblTotal" runat="server"></asp:Label>
        </td>
    </tr>
</table>


