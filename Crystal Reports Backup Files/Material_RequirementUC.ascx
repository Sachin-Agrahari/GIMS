<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_BOM_Material_RequirementUC" Codebehind="Material_RequirementUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GVMaterialReq" runat="server" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray"
                Skin="Office2007" Width="800px" GridLines="None" AutoGenerateColumns="False" AllowSorting="false" AllowPaging="false" PageSize="10"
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

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Buyer">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="LblBuyer" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Style">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Item">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="LblMatName" runat="server" Text='<%#Eval("MatName") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Process">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblProcess" runat="server" Text='<%#Eval("Fab_Acc_Process") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Required Qty">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="LblConsumption" runat="server" Text='<%#Eval("Consumption") %>'></asp:Label>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Unit">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblUnit" runat="server" Text='<%#Eval("UNITS") %>'></asp:Label>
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
