<%@ Page Language="C#" AutoEventWireup="true" Inherits="ReportView_TrimMaterial" Codebehind="TrimMaterial.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="grv_MS" runat="server"
                                        Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="false"
                                        PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                        AllowPaging="True" AllowFilteringByColumn="false" Style="margin-bottom: 0px"
                                        EnableViewState="False" >
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    MATERIAL STATUS
                                                </div>
                                            </CommandItemTemplate>
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridBoundColumn UniqueName="ACCESSORY" HeaderText="Accessories" DataField="ACCESSORY"
                                                     AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="ORDER_DATE" HeaderText="Required" DataField="ORDER_DATE1"
                                                     AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="FIRST_QUANTITY" HeaderText="Requisition Raised" DataField="FIRST_QUANTITY"
                                                     AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Qty_Unit" HeaderText="PO Raised" DataField="Qty_Unit"
                                                     AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Qty_Unit" HeaderText="Goods Received" DataField="Qty_Unit"
                                                     AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Qty_Unit" HeaderText="Goods Issued" DataField="Qty_Unit"
                                                     AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                        </MasterTableView>
                                        <GroupingSettings CaseSensitive="False" />
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
    </div>
    </form>
</body>
</html>
