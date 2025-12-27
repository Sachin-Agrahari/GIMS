<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_GV_BomDtlsFab" Codebehind="GV_BomDtlsFab.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

 <asp:HiddenField ID="HKey_Number" runat="server" />

 <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_BomDtlsFab" runat="server"
                            Skin="Vista" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                            ShowFooter="True" PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                            AllowPaging="True" Style="margin-bottom: 0px; margin-left: 20px"
                            Width="1313px" OnNeedDataSource="GV_BomDtlsFab_NeedDataSource"
                            OnItemCommand="GV_BomDtlsFab_ItemCommand" OnUpdateCommand="GV_BomDtlsFab_UpdateCommand"
                            AllowAutomaticInserts="True" OnItemCreated="GV_BomDtlsFab_ItemCreated" OnPreRender="GV_BomDtlsFab_PreRender"
                            OnDetailTableDataBind="GV_BomDtlsFab_DetailTableDataBind" OnItemDataBound="GV_BomDtlsFab_ItemDataBound">
                            <PagerStyle Mode="NextPrevAndNumeric" />
                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server" DataKeyNames="Style_Ref_ID"
                                CommandItemDisplay="Top">
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>
                                <DetailTables>
                                    <telerik:GridTableView Name="FabricDetails" Width="100%">
                                        <EditFormSettings EditFormType="WebUserControl" UserControlName="../FabricBudControl.ascx">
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
                                            <telerik:GridBoundColumn UniqueName="Print" HeaderText="Print" DataField="Print"
                                                FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="150px">
                                                <ItemStyle Width="150px" />
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn UniqueName="Color" HeaderText="Color" DataField="Color"
                                                FilterControlWidth="45px" AllowFiltering="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn HeaderText="Type" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImpExp" runat="server" Text='<%#Eval("purchase_Type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Qty" AllowFiltering="false">
                                                <ItemTemplate>
                                                    &gt;
                                                                    <asp:Label ID="lblConsumption" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Right" />
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="UOM" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUOM" runat="server" Text='<%#Eval("Units") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Center" />
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false">
                                                <HeaderTemplate>
                                                    <table width="150px" style="text-align: center">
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
                                                        <asp:Label ID="lblRate" runat="server" Text='<%#Eval("value") %>'></asp:Label>
                                                    </div>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="RIH" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRIH1" runat="server" Text='<%#Eval("RIH") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="MOD" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMOD1" runat="server" Text='<%#Eval("MOD") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="TBC" AllowFiltering="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTBC" runat="server" Text='<%#Eval("Authorised_By") %>'></asp:Label>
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
                                <Columns>
                                    <telerik:GridBoundColumn UniqueName="FabAcc" HeaderText="Fabric" DataField="FabAcc"
                                        FilterControlWidth="45px" AllowFiltering="false" ItemStyle-Width="250px">
                                        <ItemStyle Width="250px" />
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn HeaderText="Type" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%#Eval("ImpExp") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="70px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Qty" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="HFabricID" runat="server" Value='<%#Eval("FabricID") %>' />
                                            <asp:HiddenField ID="HKey_number" runat="server" Value='<%#Eval("Key_number") %>' />
                                            <asp:HiddenField ID="HFabAcc" runat="server" Value='<%#Eval("FabAcc") %>' />
                                            <asp:HiddenField ID="hdn_Cons" runat="server" Value='<%#Eval("Consumption") %>' />
                                            <asp:Label ID="Label2" runat="server" Text='<%#Eval("Consumption") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="UOM" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label3" runat="server" Text='<%#Eval("UOM") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lbTotal" runat="server" Text="Total :"></asp:Label>
                                        </FooterTemplate>
                                        <FooterStyle Font-Bold="true" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="40px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false">
                                        <HeaderTemplate>
                                            <table width="150px" style="text-align: center">
                                                <colgroup>
                                                    <col />
                                                    <col />
                                                </colgroup>
                                                <tr>
                                                    <td colspan="2">Allocated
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
                                                <asp:HiddenField ID="hdn_Rate" runat="server" Value='<%#Eval("Rate") %>' />
                                                <asp:Label ID="Label4" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>
                                            </div>
                                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                                <asp:Label ID="lblCost" runat="server" Text='<%#Eval("Cost") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                                <asp:Label ID="lbTRate" runat="server"></asp:Label>
                                            </div>
                                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                                <asp:Label ID="lbTCost" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                        <ItemStyle Width="150px" />
                                    </telerik:GridTemplateColumn>


                                    <telerik:GridTemplateColumn HeaderText="Actual" AllowFiltering="false">
                                        <HeaderTemplate>
                                            <table style="width: 150px; text-align: center">
                                                <colgroup>
                                                    <col />
                                                    <col />
                                                </colgroup>
                                                <tr>
                                                    <td colspan="2">Actual 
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
                                                <asp:Label ID="lblActual" runat="server" Text='<%# Eval("ActualValue") %>'></asp:Label>
                                            </div>
                                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                                <asp:Label ID="lblActualPer" runat="server" Text='<%# Eval("ActualPer") %>'></asp:Label>
                                            </div>

                                        </ItemTemplate>

                                        <FooterTemplate>
                                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                                <asp:Label ID="LblActualTot" runat="server"></asp:Label>
                                            </div>
                                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                                <asp:Label ID="LblActualTotPer" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="PCD" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="Label5" runat="server" Text='<%#Eval("PCD1") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Bal. Requsition" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBalReq" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Bal. PO" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBalPO" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Bal. GRN" AllowFiltering="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBalGRN" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <EditFormSettings EditFormType="WebUserControl" UserControlName="FabricBudControlInsert.ascx">
                                    <EditColumn UniqueName="EditCommandColumn1">
                                    </EditColumn>
                                    <PopUpSettings Modal="True" />
                                </EditFormSettings>
                                <HeaderStyle Font-Bold="true" />
                            </MasterTableView>
                            <GroupingSettings CaseSensitive="False" />
                            <ClientSettings AllowDragToGroup="true">
                                <Selecting AllowRowSelect="True" />
                            </ClientSettings>
                            <FilterMenu EnableTheming="True" Skin="Telerik">
                                <CollapseAnimation Duration="200" Type="OutQuint" />
                            </FilterMenu>
                        </telerik:RadGrid>
                    </div>