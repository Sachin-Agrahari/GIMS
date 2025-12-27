<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="User_AccSummary" Codebehind="User_AccSummary.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:HiddenField ID="hd_Style" runat="server" />
<%--As Per Budgeting :--%>
<asp:Label ID="lblBud" runat="server" Visible="false" />
<style>
    .HeaderStyle {
        font-size: 10px;
    }

</style>


<asp:Literal ID="ltrAccessory" runat="server"  />


<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvUserAccSummary" runat="server"
    Skin="Vista" Width="790" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
    ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 0px; font-size: medium;"
    AllowAutomaticInserts="True" OnItemDataBound="gvUserAccSummary_ItemDataBound" EnableViewState="true">
    <HeaderContextMenu EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
    <HeaderStyle Font-Size="10pt" />
    <AlternatingItemStyle Font-Size="10pt" />
    <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server">
        <RowIndicatorColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </RowIndicatorColumn>
        <ExpandCollapseColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </ExpandCollapseColumn>
        <FooterStyle BackColor="#666666" ForeColor="White" />
        <Columns>
            <telerik:GridTemplateColumn
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <HeaderTemplate>
                    <asp:LinkButton ID="lnkbtnAcc" runat="server" Text="Accessory" OnClick="lnkbtnAcc_Click"></asp:LinkButton>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:HiddenField ID="HID" runat="server" Value='<%#Eval("AccessoryID") %>' />
                    <asp:HiddenField ID="hdAccID" runat="server" Value='<%#Eval("AccessoryID") %>' />
                    <asp:LinkButton ID="lntbtnAcc" runat="server" Text='<%#Eval("FabAcc") %>' OnClick="lntbtnAcc_Click"> </asp:LinkButton>
                </ItemTemplate>
                <FooterTemplate>
                    Total :
                </FooterTemplate>

                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>

                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>

                <ItemStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></ItemStyle>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <HeaderTemplate>
                    <table width="150px" style="text-align: center">
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="lblAllocated" runat="server" Text="Allocated" />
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
                        <asp:Label ID="lblAlocValue" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Rate").ToString(),1) %>'></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lblAllocPercentage" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Cost").ToString(),1) %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                        <asp:Label ID="lblTotalAlocValue" runat="server"></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lblTotalAllocPercentage" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>

                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>

                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>

                <ItemStyle Width="150px" />
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <HeaderTemplate>
                    <table width="150px" style="text-align: center">
                        <tr>
                            <td colspan="2">PO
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
                        <asp:LinkButton ID="lblPOValue" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("POValue").ToString(),1) %>' OnClick="lblPOValue_Click"></asp:LinkButton>

                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lblPOPercentage" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("POPer").ToString(),1) %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                        <asp:Label ID="lblTotalPOValue" runat="server"></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lblTotalPOPercentage" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>

                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>

                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>

                <ItemStyle Width="150px" />
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <HeaderTemplate>
                    <table width="150px" style="text-align: center">
                        <tr>
                            <td colspan="2">GRN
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
                        <asp:Label ID="lblActualValue" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("ActualValue").ToString(),1) %>'></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lblAlctualPercentage" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("ActualPer").ToString(),1) %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                        <asp:Label ID="lblTotalActualValue" runat="server"></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lblTotalAlctualPercentage" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>

                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>

                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>

                <ItemStyle Width="150px" />
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <HeaderTemplate>
                    <table width="150px" style="text-align: center">
                        <tr>
                            <td colspan="2">Left Over
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="width: 75px; padding-right: 20px;">Qty
                            </td>
                            <td align="right" style="width: 75px; padding-right: 20px;">Amt
                            </td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                        <asp:Label ID="lblLeftOver" runat="server" Text='<%#Eval("LeftOver") %>'></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="LblLeftOverAmt" runat="server" Text='<%#Eval("LeftOverAmt") %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                        <asp:Label ID="lblLeftOverTot" runat="server"></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="LblLeftOverAmtTot" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>

                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>

                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>

                <ItemStyle Width="150px" />
            </telerik:GridTemplateColumn>
        </Columns>
        <HeaderStyle Font-Bold="true" />
    </MasterTableView>
    <GroupingSettings CaseSensitive="False" />
    <ClientSettings AllowDragToGroup="true">
        <Selecting AllowRowSelect="True" />
    </ClientSettings>
    <HeaderStyle Font-Size="10pt" />
    <ItemStyle Font-Size="10pt" />
    <FilterMenu EnableTheming="True" Skin="Telerik">
        <CollapseAnimation Duration="200" Type="OutQuint" />
    </FilterMenu>
</telerik:RadGrid>

<asp:HiddenField ID="hd_KeyNumber" runat="server" />

