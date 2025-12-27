<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_StyleCostGraphPer" Codebehind="StyleCostGraphPer.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>


<style>
    .LabelHight {
        height: 20px;
    }

</style>

<table width="100%" id="TblGraph" runat="server">
    <tr>

        <td colspan="2" align="center">

            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GraphiD" runat="server"
                Skin="Office2007" GridLines="None" Width="900px" AutoGenerateColumns="False"
                AllowSorting="True" AllowAutomaticUpdates="True" AllowFilteringByColumn="True" Style="margin-bottom: 0px" EnableViewState="true"  OnItemDataBound="GraphiD_ItemDataBound" OnNeedDataSource="GraphiD_NeedDataSource" OnItemCommand="GraphiD_ItemCommand">
                <PagerStyle Mode="NextPrevAndNumeric" />
                <HeaderContextMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
                <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" >
                    <CommandItemTemplate>
                        <div align="left">
                            <asp:LinkButton ID="lnkPerform" runat="server" Text="PERFORMANCE GRAPH" Font-Bold="true" OnClick="lnkPerform_Click"></asp:LinkButton>/&nbsp;
                             <asp:LinkButton ID="lnkMerchandise" runat="server" Text="MERCHANDISE GRAPH" OnClick="lnkMerchandise_Click"></asp:LinkButton>

                            <div align="center">
                                <img src="images/GreenDot.png" />
                                Profit > 15%
                                                <img src="images/OrangeDot.png" />
                                Profit (0 to 15 %)
                                                <img src="images/RedDot.png" />
                                Profit < 0%
                            </div>
                        </div>
                    </CommandItemTemplate>
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </ExpandCollapseColumn>
                    <Columns>
                        <telerik:GridTemplateColumn UniqueName="buyer" HeaderText="Buyer" DataField="Buyer_name"
                            AllowFiltering="false">
                            <ItemStyle Width="20%" />
                            <ItemTemplate>
                                <asp:Label ID="lblbuyer" runat="server" Text='<%# Eval("Buyer_name") %>'></asp:Label>
                                &nbsp;
                                         <asp:Label ID="lblStyleCount" runat="server"></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Performance" AllowFiltering="false">
                            <ItemStyle Width="80%" />
                            <ItemTemplate>

                                <span style="text-align: center">
                                    <asp:LinkButton ID="lblInner1" runat="server" CssClass="LabelHight" Font-Overline="false" CommandName="LblGreen" CommandArgument='<%# Eval("Buyer_name") %>'></asp:LinkButton></span>
                                <span style="text-align: center">
                                    <asp:LinkButton ID="lblInner2" runat="server" CssClass="LabelHight" Font-Overline="false" CommandName="LblOrange" CommandArgument='<%# Eval("Buyer_name") %>'></asp:LinkButton></span>
                                <span style="text-align: center">
                                    <asp:LinkButton ID="lblInner" runat="server" CssClass="LabelHight" Font-Overline="false" CommandName="LblRed" CommandArgument='<%# Eval("Buyer_name") %>'></asp:LinkButton></span>
                                <asp:HiddenField ID="HRed" runat="server" Value='<%#Eval("Red") %>' />
                                <asp:HiddenField ID="HGreen" runat="server" Value='<%#Eval("Green") %>' />
                                <asp:HiddenField ID="HYellow" runat="server" Value='<%#Eval("Orange") %>' />

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
                <GroupingSettings CaseSensitive="False" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                </ClientSettings>
                <FilterMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </FilterMenu>
            </telerik:RadGrid>

        </td>
    </tr>

</table>
<asp:HiddenField ID="hd_KeyNo_StyleCostGraph" runat="server" />

