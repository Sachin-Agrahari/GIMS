<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Report_ActualProductionSummary_ActualProductionSummaryUC" Codebehind="ActualProductionSummaryUC.ascx.cs" %>

<table>
    <tr>
        <td align="center">
            <asp:Panel ID="pnl" runat="server" DefaultButton="ImgStyle">
                <strong>&nbsp;Style&nbsp; </strong>&nbsp;<asp:TextBox ID="txtStyle" runat="server" class="autosuggest"></asp:TextBox>

                <asp:ImageButton ID="ImgStyle" runat="server" Height="21px" ImageUrl="~/images/filter.png" OnClick="ImgStyle_Click" Width="26px" style="display:none" />
            </asp:Panel>

            
        </td>
    </tr>
</table>


<table>
    <tr>
        <td>

            <asp:DataList ID="DListActualProductionSummary" runat="server" OnItemDataBound="DListActualProductionSummary_ItemDataBound">
                <ItemTemplate>
                    <asp:HiddenField ID="Hcompcode" runat="server" Value='<%#Eval("COMPCODE") %>' />
                    <asp:Literal ID="LtrlActualProductionSummary" runat="server"></asp:Literal>
                    <asp:Label ID="LblTotal" runat="server"></asp:Label>
                </ItemTemplate>

            </asp:DataList>
        </td>
    </tr>
</table>

<table style="width: 100%">

    <tr>

        <td style="text-align: left; padding-left: 60px; font-family: Calibri; font-size: medium;">
            <asp:Label ID="LblTotal" runat="server"></asp:Label>
        </td>
    </tr>
</table>


