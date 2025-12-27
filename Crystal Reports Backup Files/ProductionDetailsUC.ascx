<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Production_UC"
    Debug="true" Codebehind="ProductionDetailsUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
 

<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_BomDtlsProduction"
    runat="server" Skin="Vista" GridLines="None" AutoGenerateColumns="False"
    Visible="true" Style="margin-bottom: 0px; margin-left: 0px" Width="550px" ShowFooter="true"
    OnItemDataBound="GV_BomDtlsProd_ItemDataBound"
    OnItemCommand="GV_BomDtlsProduction_ItemCommand" EnableViewState="true">
    <HeaderContextMenu EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
    <MasterTableView AutoGenerateColumns="False">
        <RowIndicatorColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </RowIndicatorColumn>
        <ExpandCollapseColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </ExpandCollapseColumn>
        <HeaderStyle Font-Bold="true" />
        <FooterStyle BackColor="#666666" ForeColor="White" />
        <Columns>
            <telerik:GridTemplateColumn HeaderText="Production" AllowFiltering="false" ItemStyle-HorizontalAlign="Left"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <ItemTemplate>
                    <asp:Label ID="lblProduction" runat="server" Text='<%#Eval("FabAcc") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="lbTProduction" runat="server" Text="Total :"></asp:Label>
                </FooterTemplate>
                <FooterStyle Font-Bold="true" />
                <ItemStyle Width="250px" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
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
                        <asp:Label ID="lblRate" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>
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
                <HeaderStyle HorizontalAlign="Right" />
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right" Font-Bold="true" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Actual"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <HeaderTemplate>
                    <table width="150px" style="text-align: center">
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
                        <asp:LinkButton ID="lnkActual" runat="server" CommandName="ProdDetail" CommandArgument='<%#Eval("FabAcc") %>'
                            Text='<%#Eval("ActRate") %>'></asp:LinkButton>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lbActualPr" runat="server" Text='<%# Eval("ActPer")  %>' />
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                        <asp:Label ID="LbActual" runat="server" />
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="LbActualPr0" runat="server" />
                    </div>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="WIP"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <HeaderTemplate>
                    <table width="60px" style="text-align: center">
                        <tr>
                            <td colspan="2">WIP
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">As Per IE
                            </td>

                        </tr>
                    </table>
                </HeaderTemplate>
                <%-- <ItemStyle HorizontalAlign="Right" />--%>
                <ItemTemplate>
                    <div style="text-align: right; padding-right: 7px">
                        <asp:LinkButton ID="lnkWIP" runat="server" CommandName="ProdDetail" CommandArgument='<%#Eval("FabAcc") %>'
                            Text='<%#Eval("WIP") %>'></asp:LinkButton>
                    </div>
                    <asp:HiddenField ID="HKey_Number" runat="server" Value='<%#Eval("Key_Number") %>' />
                </ItemTemplate>
            </telerik:GridTemplateColumn>
        </Columns>
    </MasterTableView>
    <GroupingSettings CaseSensitive="False" />
    <ClientSettings>
        <Selecting AllowRowSelect="True" />
    </ClientSettings>
    <FilterMenu EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </FilterMenu>
</telerik:RadGrid>
<asp:HiddenField ID="HProd_Key" runat="server" />
<asp:HiddenField ID="hd_Style" runat="server" />
<asp:HiddenField ID="hd_Buyer" runat="server" />
<asp:HiddenField ID="hd_ItemDesc" runat="server" />
<asp:HiddenField ID="hd_ProductionCheck" runat="server" />
