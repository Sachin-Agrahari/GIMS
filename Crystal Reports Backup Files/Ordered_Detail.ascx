<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_Ordered_Detail" Codebehind="Ordered_Detail.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV__BOM" runat="server"
                                Skin="Vista" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                                PageSize="15" Width="1340px" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                AllowPaging="True" AllowFilteringByColumn="false" Style="margin-bottom: 0px; margin-left: 5px"
                                EnableViewState="False">
                                
                                <PagerStyle Mode="NextPrevAndNumeric" />
                                <HeaderContextMenu EnableTheming="True">
                                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                </HeaderContextMenu>
                                <MasterTableView AutoGenerateColumns="False" EnableViewState="False" DataKeyNames="PONUMBER">
                                    <RowIndicatorColumn>
                                        <HeaderStyle Width="20px"></HeaderStyle>
                                    </RowIndicatorColumn>
                                    <ExpandCollapseColumn>
                                        <HeaderStyle Width="20px"></HeaderStyle>
                                    </ExpandCollapseColumn>
                                    <Columns>
                                        <telerik:GridBoundColumn UniqueName="Edp_Number" HeaderText="EDP NO." DataField="Edp_Number"
                                            FilterControlWidth="45px" AllowFiltering="false">
                                            <ItemStyle Width="50px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridTemplateColumn UniqueName="PO" HeaderText="Po. No.">
                                            <ItemTemplate>
                                                <asp:Label ID="as" runat="server" Text='<%# Eval("PONUMBER") %>' Width="50px"></asp:Label>
                                                <asp:HiddenField ID="HFFabric" runat="server" Value='<%# Eval("Fabric") %>' />
                                                <asp:HiddenField ID="HFEdp" runat="server" Value='<%# Eval("Edp_Number") %>' />
                                                <asp:HiddenField ID="HFPrint" runat="server" Value='<%# Eval("FabPrint") %>' />
                                                <asp:HiddenField ID="HFColor" runat="server" Value='<%# Eval("FabColor") %>' />
                                                <asp:HiddenField ID="HFQuality" runat="server" Value='<%# Eval("Quality") %>' />
                                                <asp:HiddenField ID="HApprox" runat="server" Value='<%# Eval("Approx") %>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn UniqueName="Store" HeaderText="Store" DataField="StoreName"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="30px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="Fabric" HeaderText="Fabric" DataField="Fabric"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="120px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="Print" HeaderText="Print" DataField="FabPrint"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="110px">
                                            <ItemStyle Width="110px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="Color" HeaderText="Color" DataField="FabColor"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="60px">
                                            <ItemStyle Width="120px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="Quality" HeaderText="Quality" DataField="Quality"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="75px">
                                            <ItemStyle Width="75px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridTemplateColumn UniqueName="FIRST_QUANTITY" HeaderText="Qty">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LkbQty" runat="server" Text='<%# Eval("FIRST_QUANTITY") %>' ForeColor="Blue"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" Width="30px" />
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn UniqueName="Shipped_Status" HeaderText="Shipped Status" DataField="Status1"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="70px">
                                            <ItemStyle Width="70px" HorizontalAlign="Right"></ItemStyle>
                                        </telerik:GridBoundColumn>

                                        <telerik:GridTemplateColumn UniqueName="Shipped_Quantity" HeaderText="ShipQty">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LkbShipped_Quantity" runat="server" Text='<%# Eval("Shipped_Quantity") %>' ForeColor="Blue"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" Width="30px" />
                                        </telerik:GridTemplateColumn>

                                        <%--  <telerik:GridBoundColumn UniqueName="Shipped_Quantity" HeaderText="ShipQty" DataField="Shipped_Quantity"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="30px">
                                            <ItemStyle Width="30px" HorizontalAlign="Right"></ItemStyle>
                                        </telerik:GridBoundColumn>--%>
                                        <telerik:GridBoundColumn UniqueName="Qty_Unit" HeaderText="Unit" DataField="Qty_Unit"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="30px">
                                            <ItemStyle Width="30px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridTemplateColumn UniqueName="FOB" HeaderText="FOB">
                                            <ItemTemplate>
                                                <asp:Label ID="LblFOB" runat="server">                                                    
                                                    <%# Eval("FOBC")%>        
                                                <%--    <%# Eval("FOB")%> . --%>                                        
                                                </asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Right" Width="70px" />
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn UniqueName="COUNTRY" HeaderText="Country" DataField="COUNTRY"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="40px">
                                            <ItemStyle Width="40px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="shipped_mode" HeaderText="Ship" DataField="shipped_mode"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="25px">
                                            <ItemStyle Width="25px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="PCD1" HeaderText="PCD" DataField="PCD1" FilterControlWidth="45px"
                                            AllowFiltering="false">
                                            <ItemStyle Width="80px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="First_delivery_date" HeaderText="Exfactory Date"
                                            DataField="First_delivery_date1" FilterControlWidth="45px" AllowFiltering="false"
                                            ItemStyle-Width="70px">
                                            <ItemStyle Width="70px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="SECOND_DELIVERY_DATE" HeaderText="Excountry Date"
                                            DataField="SECOND_DELIVERY_DATE1" FilterControlWidth="45px" AllowFiltering="false"
                                            ItemStyle-Width="70px">
                                            <ItemStyle Width="70px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="SEGMENTS" HeaderText="Segments" DataField="SEGMENTS"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="50px">
                                            <ItemStyle Width="50px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="PREMISES" HeaderText="Premises" DataField="PREMISES"
                                            FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="50px">
                                            <ItemStyle Width="50px"></ItemStyle>
                                        </telerik:GridBoundColumn>
                                    </Columns>
                                </MasterTableView>
                                <GroupingSettings CaseSensitive="False" />
                                <ClientSettings>
                                    <Selecting AllowRowSelect="True" />
                                </ClientSettings>
                            </telerik:RadGrid>