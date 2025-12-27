<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_FabricSampleAvgDetail_FabricSampleAvgDetUC" Codebehind="FabricSampleAvgDet.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
<table>
    <tr><td></td></tr>
    <tr>
        <td>

            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GvFabFinalDet" runat="server" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray"
                Skin="Office2007" Width="500px" GridLines="None" AutoGenerateColumns="False" AllowSorting="false" AllowPaging="false" PageSize="10"
                ShowFooter="False" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 0px" AllowFilteringByColumn="False">

                <MasterTableView CommandItemDisplay="None" AutoGenerateColumns="False" GroupLoadMode="Server" PagerStyle-Mode="NextPrevAndNumeric"
                    PagerStyle-Position="Bottom" AllowMultiColumnSorting="true">
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </ExpandCollapseColumn>

                    <FooterStyle BackColor="#666666" ForeColor="White" />

                    <Columns>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Challan No">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="LblChallanNo" runat="server" Text='<%#Eval("Ch_ord_no") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Fabric Issue">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblFabIssue" runat="server" Text='<%#Eval("Fabric_Iss") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Qty">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblQty" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Prod. Avg">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblProdAvg" runat="server" Text='<%#Eval("Prod_Avg") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>


                    </Columns>
                    <PagerStyle Mode="NextPrevAndNumeric"></PagerStyle>
                    <HeaderStyle Font-Bold="true" VerticalAlign="Middle" HorizontalAlign="Left" />
                    <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
                </MasterTableView>
                <GroupingSettings CaseSensitive="False" />
                <ClientSettings>
                    <Selecting AllowRowSelect="false" />
                </ClientSettings>
                <FilterMenu EnableTheming="True" Skin="Telerik">
                    <CollapseAnimation Duration="200" Type="OutQuint" />
                </FilterMenu>

                <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
            </telerik:RadGrid>
        </td>
    </tr>
</table>
