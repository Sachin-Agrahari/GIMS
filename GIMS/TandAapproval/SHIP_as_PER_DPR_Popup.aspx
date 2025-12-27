<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_SHIP_as_PER_DPR_Popup" Codebehind="SHIP_as_PER_DPR_Popup.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <table>
                <tr>
                    <td style="font-size:20px; font-weight:bold; text-align:center">Shipment Detail 
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="GVShippingDetails" runat="server" AutoGenerateColumns="False"
                            ShowFooter="true" Skin="Vista" Style="margin-bottom: 0px; margin-left: 5px" Width="856px" >
                            <HeaderContextMenu Skin="Telerik">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <MasterTableView AutoGenerateColumns="False" GridLines="Vertical">
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px" />
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px" />
                                </ExpandCollapseColumn>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="invNo" HeaderText="Invoice No." ItemStyle-HorizontalAlign="Left">
                                    </telerik:GridBoundColumn>
                                    <%-- <telerik:GridBoundColumn DataField="inv_Dt" HeaderText="Invoice Date">
                                         </telerik:GridBoundColumn>--%>
                                    <telerik:GridBoundColumn DataField="Ch_ord_no" HeaderText="Challan Order No" ItemStyle-HorizontalAlign="Left">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="CH_ord_DT" HeaderText="Challan Order Date" ItemStyle-HorizontalAlign="Left">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="InvNo" HeaderText="Invoice No." ItemStyle-HorizontalAlign="Left"  Display="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Jobber" HeaderText="Jobber" ItemStyle-HorizontalAlign="Left" Display="false" >
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Rate" HeaderText="Rate" ItemStyle-HorizontalAlign="Left">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Curr" HeaderText="Currency" ItemStyle-HorizontalAlign="Left"  >
                                    </telerik:GridBoundColumn>
                                    
                                    <telerik:GridBoundColumn DataField="cur_rt" HeaderText="Currency" ItemStyle-HorizontalAlign="Left"  Display="false"   >
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="Qty" HeaderText="Qty" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterText="Total : " Aggregate="Sum">
                                    </telerik:GridBoundColumn>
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
        </div>
    </form>
</body>
</html>
