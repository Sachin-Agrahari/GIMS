<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_GV_BomdtlsAcc" Codebehind="GV_BomdtlsAcc.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:HiddenField ID="HKey_Number" runat="server" />
 <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_BomDtlsAcc" runat="server"
                            Skin="Vista" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                            ShowFooter="true" PageSize="15" PagerStyle-Position="Top" AllowPaging="True"
                             Style="margin-bottom: 0px; margin-left: 20px" EnableViewState="False"
                            Width="1313px" OnNeedDataSource="GV_BomDtlsAcc_NeedDataSource" OnItemDataBound="GV_BomDtlsAcc_ItemDataBound"
                            OnDetailTableDataBind="GV_BomDtlsAcc_DetailTableDataBind" AllowAutomaticInserts="True"
                            OnPreRender="GV_BomDtlsAcc_PreRender" AllowAutomaticUpdates="True">
                            <PagerStyle Mode="NextPrevAndNumeric" />
                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <MasterTableView AutoGenerateColumns="False" EnableViewState="False" CommandItemDisplay="Top" DataKeyNames="Style_Ref_ID">

                                <EditFormSettings EditFormType="WebUserControl" UserControlName="AccessoryBudControl.ascx">
                                    <EditColumn UniqueName="EditCommandColumn1">
                                    </EditColumn>
                                    <PopUpSettings Modal="True" />
                                </EditFormSettings>
                                <DetailTables>
                                    <telerik:GridTableView Name="AccDetails" Width="100%">
                                        <EditFormSettings EditFormType="WebUserControl" UserControlName="FabricBudControl.ascx">
                                            <EditColumn UniqueName="EditCommandColumn1">
                                            </EditColumn>
                                            <PopUpSettings Modal="True" />
                                        </EditFormSettings>
                                        <RowIndicatorColumn>
                                            <HeaderStyle Width="20px" />
                                        </RowIndicatorColumn>
                                        <ExpandCollapseColumn>
                                            <HeaderStyle Width="20px" />
                                        </ExpandCollapseColumn>
                                        <Columns>
                                            <telerik:GridEditCommandColumn UniqueName="EditCommandColumn1" EditText="Edit" EditImageUrl="../images/BarButton.jpeg">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridBoundColumn UniqueName="FabAcc" HeaderText="Fabric" DataField="Fabric"
                                                FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="150px">
                                                <ItemStyle Width="150px" />
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn UniqueName="Color" HeaderText="Color" DataField="Color"
                                                FilterControlWidth="45px" AllowFiltering="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn HeaderText="Type" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" runat="server" Text='<%#Eval("purchase_Type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Qty" AllowFiltering="false">
                                                <ItemTemplate>
                                                    &gt;
                                                                    <asp:Label ID="Label7" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Right" />
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="UOM" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label8" runat="server" Text='<%#Eval("Units") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="Label9" runat="server" Text="Total :"></asp:Label>
                                                </FooterTemplate>
                                                <FooterStyle Font-Bold="true" />
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Center" />
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false">
                                                <HeaderTemplate>
                                                    <table style="text-align: center; width: 150px">
                                                        <colgroup>
                                                            <col />
                                                        </colgroup>
                                                        <tr>
                                                            <td>Allocated Value
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                                        <asp:Label ID="Label10" runat="server" Text='<%#Eval("value") %>'></asp:Label>
                                                    </div>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="RIH" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label11" runat="server" Text='<%#Eval("RIH") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="MOD" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label12" runat="server" Text='<%#Eval("MOD") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="TBC" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label13" runat="server" Text='<%#Eval("Authorised_By") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="150px" />
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                        <EditFormSettings>
                                            <EditColumn UniqueName="EditCommandColumn1" ButtonType="ImageButton" EditImageUrl="../images/BarButton.jpeg">
                                            </EditColumn>
                                            <PopUpSettings Modal="true" />
                                        </EditFormSettings>
                                    </telerik:GridTableView>
                                </DetailTables>
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>
                                <Columns>
                                    <telerik:GridBoundColumn UniqueName="FabAcc" HeaderText="Accessory" DataField="FabAcc"
                                        FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="250px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn HeaderText="Type" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label14" runat="server" Text='<%#Eval("ImpExp") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="70px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Qty" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="HAccessoryID" runat="server" Value='<%#Eval("AccessoryID ") %>' />
                                            <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("Consumption") %>' />
                                            <asp:Label ID="Label15" runat="server" Text='<%#Eval("Consumption") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="40px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="UOM" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label16" runat="server" Text='<%#Eval("UOM") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="Label17" runat="server" Text="Total :"></asp:Label>
                                        </FooterTemplate>
                                        <FooterStyle Font-Bold="true" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="40px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false">
                                        <HeaderTemplate>
                                            <table style="text-align: center; width: 150px">
                                                <colgroup>
                                                    <col />
                                                    <col />
                                                </colgroup>
                                                <tr>
                                                    <td colspan="2">Allocated
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 75px; padding-right: 20px; text-align: right">Value
                                                    </td>
                                                    <td style="width: 75px; padding-right: 20px; text-align: right">%
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                                <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("Rate") %>' />
                                                <asp:Label ID="Label18" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>
                                            </div>
                                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                                <asp:Label ID="Label19" runat="server" Text='<%#Eval("Cost") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                                <asp:Label ID="Label20" runat="server"></asp:Label>
                                            </div>
                                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                                <asp:Label ID="Label21" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                        <ItemStyle Width="150px" />
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Actual" AllowFiltering="false">
                                        <HeaderTemplate>
                                            <table width="150px" style="text-align: center">
                                                <colgroup>
                                                    <col />
                                                    <col />
                                                </colgroup>
                                                <tr>
                                                    <td colspan="2">Actual
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 75px; padding-right: 20px;">Value
                                                    </td>
                                                    <td align="right" style="width: 75px; padding-right: 20px;">%
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                                <asp:Label ID="Label22" runat="server" Text='<%# Eval("ActualValue") %>'></asp:Label>
                                            </div>
                                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                                <asp:Label ID="Label23" runat="server" Text='<%# Eval("ActualPer") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                                <asp:Label ID="lbTActual" runat="server"></asp:Label>
                                            </div>
                                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                                <asp:Label ID="lbTActualPer" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                        <ItemStyle Width="150px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="PCD" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label24" runat="server" Text='<%#Eval("PCD1") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Bal. Requsition" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label25" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Bal. PO" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label26" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Bal. GRN" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label27" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <EditFormSettings>
                                    <EditColumn UniqueName="EditCommandColumn1" ButtonType="ImageButton" EditImageUrl="../images/BarButton.jpeg">
                                    </EditColumn>
                                    <PopUpSettings Modal="true" />
                                </EditFormSettings>
                                <HeaderStyle Font-Bold="true" />
                            </MasterTableView>
                            <GroupingSettings CaseSensitive="False" />
                            <ClientSettings>
                                <Selecting AllowRowSelect="True" />
                            </ClientSettings>
                            <FilterMenu EnableTheming="True" Skin="Vista">
                                <CollapseAnimation Duration="200" Type="OutQuint" />
                            </FilterMenu>
                        </telerik:RadGrid>