<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_IEStyleSMVUpdation_StyleFilter" Codebehind="StyleFilter.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<table>
    <tr>
        <td><b>Style Master</b></td>
    </tr>
    <tr>
        <td>
            <telerik:RadGrid ID="RdStyleDetail" runat="server" AutoGenerateColumns="false" ShowFooter="false" Skin="Office2007"
                Style="margin-bottom: 0px; margin-left: 5px" Width="700px" AllowPaging="True" OnNeedDataSource="RdStyleDetail_NeedDataSource"
                AllowFilteringByColumn="True" PageSize="20" OnItemCommand="RdStyleDetail_ItemCommand">
                <HeaderContextMenu Skin="Telerik">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
                <GroupingSettings CaseSensitive="false" />
                <MasterTableView AutoGenerateColumns="False" GridLines="Vertical">
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px" />
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px" />
                    </ExpandCollapseColumn>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Buyer" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" AllowFiltering="true" UniqueName="Buyer" AutoPostBackOnFilter="true"
                            CurrentFilterFunction="Contains" DataField="Buyer">
                            <ItemTemplate>
                                <asp:HiddenField ID="HBuyerId" runat="server" Value='<%#Eval("BuyerID") %>' />
                                <asp:Label ID="lbl_BuyerName" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Style" AllowFiltering="true" UniqueName="Style" AutoPostBackOnFilter="true"
                            CurrentFilterFunction="Contains" DataField="STYLENO">
                            <ItemTemplate>
                                <asp:HiddenField ID="HStyleId" runat="server" Value='<%#Eval("StyleID") %>' />
                                <asp:Label ID="lbl_StyleNo" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Desc" AllowFiltering="true" UniqueName="Style_Desc" AutoPostBackOnFilter="true"
                            CurrentFilterFunction="Contains" DataField="Style_Desc">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Desc" runat="server" Text='<%#Eval("Style_Desc") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Edit" AllowFiltering="False">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EDITStyle"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        </telerik:GridTemplateColumn>

                          <telerik:GridTemplateColumn HeaderText="Process Flow" AllowFiltering="False" UniqueName="ProcessFlow" Display="false">
                            <ItemTemplate>
                                <asp:LinkButton ID="LnkProcFlow" runat="server" Text="Process Flow" CommandName="Process"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        </telerik:GridTemplateColumn>

                    </Columns>
                    <HeaderStyle Font-Bold="true" />
                    <FooterStyle Font-Bold="true" />
                </MasterTableView>
                <FilterMenu Skin="Telerik" EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </FilterMenu>
            </telerik:RadGrid>
        </td>
    </tr>
</table>
