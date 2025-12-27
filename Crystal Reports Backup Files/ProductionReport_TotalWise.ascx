<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Report_ProductionReport_LineHourWiseView_ProductionReport_TotalWise" Codebehind="ProductionReport_TotalWise.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<table>
    <tr>
        <td>
            <telerik:RadGrid ID="gv_ProdHourEntry" runat="server" ShowFooter="true" Skin="Office2007" AutoGenerateColumns="false" Width="730px"
                 OnNeedDataSource="gv_ProdHourEntry_NeedDataSource">
                    <GroupingSettings CaseSensitive="false" />
                    <MasterTableView AllowFilteringByColumn="true">
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <FooterStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Right" />
                        <Columns>
                          
                            <telerik:GridTemplateColumn HeaderText="Style" AllowFiltering="true" DataField="STYLENO" UniqueName="STYLENO"
                                 AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                <HeaderStyle HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Left" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                    <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>                 
                            <telerik:GridTemplateColumn HeaderText="Order Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderQTy" runat="server" Text='<%#Eval("OrderQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalOrderQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Rec Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_RecQTy" runat="server" Text='<%#Eval("RecQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalRecfQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Bal Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_BalQty" runat="server" Text='<%#Eval("BalQty") %>' ></asp:Label> 
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalBalQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                        </Columns>
                    </MasterTableView>

                    <FilterMenu Skin="Office2007" EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </FilterMenu>

                    <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>
                </telerik:RadGrid>
        </td>
    </tr>
</table>