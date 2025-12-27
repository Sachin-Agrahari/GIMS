<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="User_DetailedSummary" Codebehind="User_DetailedSummary.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>

<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvUserDetailedSummary"
    runat="server" Skin="Vista" Width="1350px" GridLines="None" AutoGenerateColumns="False"
    AllowSorting="True" ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px" EnableViewState="true"
    AllowAutomaticInserts="True" OnItemDataBound="gvUserDetailedSummary_ItemDataBound">
    <HeaderContextMenu EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
    <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server">
        <%-- <ItemStyle Width="70px" />
        <HeaderStyle Width="70px" />--%>
         <FooterStyle BackColor="#666666" ForeColor="White" />
        <Columns>
            <telerik:GridBoundColumn UniqueName="FabAcc" HeaderText="Item" DataField="Item" ItemStyle-Width="150px">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn UniqueName="OrderQty" HeaderText="Order Qty" DataField="Order_Qty">
            </telerik:GridBoundColumn>
            <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false">
                <HeaderTemplate>
                    <table width="250px" style="text-align: center;">
                        <tr>
                            <td colspan="5">Budgeted
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 60px;">Consuption
                            </td>
                            <td align="left" style="width: 50px; padding-left: 15px">Total Req. Qty
                            </td>
                            <td align="left" style="width: 50px; padding-left: 8px">Req. Raised
                            </td>
                            <td align="left" style="width: 50px; padding-left: 5px">Ordered Qty
                            </td>
                            <td align="left" style="width: 40px; padding-left: 5px">MOQ
                            </td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left">
                        <asp:Label ID="lblBugConsumption" runat="server" Text='<%#Eval("Consumption") %>'></asp:Label>
                    </div>
                    <div style="padding-left: 0px; text-align: right; width: 50px; float: left">
                        <asp:Label ID="lblBugTtlReqQty" runat="server" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                    </div>
                    <div style="padding-left: 0px; text-align: right; width: 50px; float: left">
                        <asp:Label ID="lblBugReqRaised" runat="server" Text='<%#Eval("Requsition") %>'></asp:Label>
                    </div>
                    <div style="padding-left: 0px; text-align: right; width: 50px; float: left">
                        <asp:Label ID="lblBugOrderedQty" runat="server" Text='<%#Eval("Po_Qty") %>'></asp:Label>
                    </div>
                    <div style="padding-left: 0px; text-align: right; width: 40px; float: left">
                        <asp:Label ID="lblmoq" runat="server" Text='<%#Eval("moq") %>'></asp:Label>
                    </div>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false">
                <HeaderTemplate>
                    <table style="text-align: center; width: 240px">

                        <tr>
                            <td style="align-content: center" colspan="4">Received
                            </td>
                        </tr>
                        <tr>
                            <td>
                            <td align="left" style="width: 50px; padding-left: 0px">Received Qty
                            </td>
                            <td align="left" style="width: 50px; padding-left: 0px">Rate
                            </td>
                            <td align="left" style="width: 50px; padding-left: 0px">Tax Amount Handling Charges
                            </td>
                            <td align="right" style="width: 50px; padding-left: 0px">Amount
                                </div>
                            </td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>

                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left">
                        <asp:Label ID="lblRecQty" runat="server" Text='<%#Eval("Grn_Qty") %>'></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                        <asp:Label ID="lblRecRate" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>
                    </div>
                    <div style="padding-right: 0px; text-align: right; width: 60px; float: left;">
                        <asp:Label ID="lblRecTaxAmnt" runat="server" Text='<%#Eval("HandlingCharges") %>'></asp:Label>
                    </div>
                    <div style="padding-right: 10px; text-align: right; width: 60px; float: right;">
                        <asp:Label ID="blRecAmount" runat="server" Text='<%#Eval("RecAmount") %>'></asp:Label>
                    </div>


                </ItemTemplate>
                <FooterTemplate>

                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left">
                    </div>
                    <div style="padding-left: 0px; text-align: right; width: 40px; float: left;">
                    </div>
                    <div style="padding-right: 0px; text-align: right; width: 60px; float: left;">
                        Total :
                    </div>
                    <div style="padding-right: 10px; text-align: right; width: 60px; float: right;">
                        <asp:Label ID="lblRecTotalAmount" runat="server"></asp:Label>
                    </div>


                </FooterTemplate>

            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false">
                <HeaderTemplate>
                    <table width="100px" style="text-align: center">
                        <colgroup>
                            <col />
                            <col />
                        </colgroup>
                        <tr>
                            <td colspan="2">Extra Qty
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 50px; padding-right: 20px; padding-left: 10px">Rec. Against Required Qty
                            </td>
                            <td align="left" style="width: 50px; padding-right: 20px; padding-left: 15px">%
                            </td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 50px; float: left;">
                        <asp:Label ID="lblExRecAgReqQty" runat="server" Text='<%#Eval("ExtraQtyvalue") %>'></asp:Label>
                    </div>
                    <div style="padding-right: 15px; text-align: right; width: 50px; float: right;">
                        <asp:Label ID="lblExPercentage" runat="server" Text='<%#Eval("ExtraQtyPer") %>'></asp:Label>
                    </div>
                </ItemTemplate>

            </telerik:GridTemplateColumn>
            <telerik:GridBoundColumn UniqueName="StockTransfer" HeaderText="Stock Transfer" DataField="GRN_Stock_QTY"
                ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Right">
            </telerik:GridBoundColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>

                    <table width="180px" style="text-align: center">
                        <colgroup>
                            <col />
                            <col />
                        </colgroup>
                        <tr>
                            <td colspan="3">Consumed
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 50px; padding-left: 25px">Issued Qty
                            </td>
                            <td align="left" style="width: 50px; padding-left: 20px;">Amount
                            </td>
                            <td align="left" style="width: 50px; padding-left: 30px;">Stock Transfer
                            </td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>

                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left">
                        <asp:Label ID="lblConsIssuedQty" runat="server" Text='<%#Eval("Issue_Qty") %>'></asp:Label>
                    </div>
                    <div style="padding-left: 10px; text-align: right; width: 40px; float: left;">
                        <asp:Label ID="lblConAmount" runat="server" Text='<%#Eval("ConsumedAmount") %>'></asp:Label>
                    </div>

                    <div style="padding-right: 30px; text-align: right; width: 60px; float: right;">
                        <asp:Label ID="lblConStockTransfer" runat="server" Text='<%#Eval("Transfer_Qty") %>'></asp:Label>
                    </div>
                    <asp:HiddenField ID="HMatID" runat="server" Value='<%#Eval("ID") %>' />
                </ItemTemplate>
                <FooterTemplate>

                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left">
                    </div>
                    <div style="padding-left: 70px; text-align: right; width: 40px; float: left;">
                        <asp:Label ID="lblConTotalAmount" runat="server"></asp:Label>
                    </div>
                    <div style="padding-right: 0px; text-align: right; width: 60px; float: left;">
                    </div>



                </FooterTemplate>

            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>
                    <table width="100px" style="text-align: center">
                        <colgroup>
                            <col />
                            <col />
                        </colgroup>
                        <tr>
                            <td colspan="2">LeftOver
                            </td>
                        </tr>
                        <tr>
                            <td align="Left" style="width: 50px; padding-left: 5px">&nbsp;&nbsp;Qty
                            </td>
                            <td align="right" style="width: 50px; padding-left: 40px">Amount
                            </td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="padding-left: 1px; text-align: right; width: 30px; float: left;">
                        <asp:Label ID="lblInStockQty" runat="server" Text='<%#Eval("InStockQty") %>'></asp:Label>
                    </div>
                    <div style="padding-right: 28px; text-align: right; width: 70px; float: right">
                        <asp:Label ID="lblInStockAmount" runat="server" Text='<%#Eval("InStockAmt") %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="padding-left: 1px; text-align: right; width: 30px; float: left;">
                        <asp:Label ID="LblLeftOverQty" runat="server"></asp:Label>
                    </div>
                    <div style="padding-right: 28px; text-align: right; width: 50px; float: right;">
                        <asp:Label ID="lblInStockTotalAmount" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>

            </telerik:GridTemplateColumn>
        </Columns>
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

