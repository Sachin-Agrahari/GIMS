<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="User_FabricSummary" Codebehind="User_FabricSummary.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:HiddenField ID="hd_Style" runat="server" />
<%--<telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>--%>
<div id="DivPop" runat="server">
   <%-- <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvUserFabricSummary" runat="server"
    Skin="Vista" Width="680" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
    ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 0px"
    AllowAutomaticInserts="True"  OnItemDataBound="gvUserFabricSummary_ItemDataBound"  OnNeedDataSource="gvUserFabricSummary_NeedDataSource"  EnableViewState="true">--%>

    <asp:Literal ID="ltrFabric" runat="server"  />

        <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvUserFabricSummary" runat="server"
    Skin="Vista" Width="590" GridLines="Both" AutoGenerateColumns="False" AllowSorting="True" Visible="false" 
    ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 0px"  OnNeedDataSource="gvUserFabricSummary_NeedDataSource"
    AllowAutomaticInserts="True" OnItemDataBound="gvUserFabricSummary_ItemDataBound" EnableViewState="true">

      <%--  <HeaderContextMenu EnableTheming="True">
            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
        </HeaderContextMenu>--%>
        <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server">
            <RowIndicatorColumn>
                <HeaderStyle Width="20px"></HeaderStyle>
            </RowIndicatorColumn>
            <ExpandCollapseColumn>
                <HeaderStyle Width="20px"></HeaderStyle>
            </ExpandCollapseColumn>
            <FooterStyle BackColor="#666666" ForeColor="White" />
            <Columns>

                <telerik:GridTemplateColumn HeaderStyle-Width="200px" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">

                    <HeaderTemplate>
                        <asp:LinkButton ID="lnkbtnHeaderFabric" runat="server" Text="Fabric" OnClick="lnkbtnHeaderFabric_Click"></asp:LinkButton>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="lntbtnFabric" runat="server" Text='<%#Eval("Fabric") %>' OnClick="lntbtnFabric_Click"> </asp:LinkButton>
                    </ItemTemplate>
                    <FooterTemplate>
                        Total
                    </FooterTemplate>

                    <HeaderStyle Width="200px"></HeaderStyle>

                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn AllowFiltering="false"  ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                    <HeaderTemplate>
                        Process
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%#Eval("Process") %>
                        <%#Eval("With_Fab") %>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridBoundColumn HeaderText="Process" UniqueName="Process" DataField="Process" HeaderStyle-Width="70px" Visible="false" ></telerik:GridBoundColumn>


                <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false"  ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                    <HeaderTemplate>
                        <table width="250px" style="text-align: center">
                            <tr>
                                <td colspan="3">Received
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 75px; padding-right: 20px;">Qty
                                </td>
                                <td align="right" style="width: 75px; padding-right: 20px;">Rate
                                </td>
                                <td align="right" style="width: 75px; padding-right: 20px;">Amt
                                </td>
                            </tr>
                        </table>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <div style="padding-right: 15px; text-align: right; width: 60px; float: left;">
                            <asp:Label ID="lblQty" runat="server" Text='<%#Eval("RecQty") %>'></asp:Label>
                        </div>
                        <div style="padding-right: 15px; text-align: right; width: 70px; float: left;">
                            <asp:Label ID="lblRate" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Rate").ToString(),1) %>'></asp:Label>
                        </div>
                        <div style="padding-right: 15px; text-align: right; width: 70px; float: right;">
                            <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label>
                            <asp:HiddenField ID="hdPrintID" runat="server" Value='<%#Eval("PrintID") %>' />
                            <asp:HiddenField ID="hdColorID" runat="server" Value='<%#Eval("ColorID") %>' />
                            <asp:HiddenField ID="hdMaterialID" runat="server" Value='<%#Eval("MaterialID") %>' />
                            <asp:HiddenField ID="HID" runat="server" Value='<%#Eval("ID") %>' />
                            <asp:HiddenField ID="hdstyle" runat="server" Value='<%#Eval("Style") %>' />
                            <asp:HiddenField ID="hdQuaityID" runat="server" Value='<%#Eval("QualityID") %>' />
                            <asp:HiddenField ID="hdProcess" runat="server" Value='<%#Eval("Process") %>' />
                            <asp:HiddenField ID="hdPurType" runat="server" Value='<%#Eval("Import") %>' />
                            <asp:HiddenField ID="HdPur_UOM" runat="server" Value='<%#Eval("Pur_UOM") %>' />
                        </div>
                    </ItemTemplate>

                    <FooterTemplate>
                        <div style="padding-right: 15px; text-align: right; width: 60px; float: right;">
                        </div>
                        <div style="padding-right: 15px; text-align: right; width: 70px; float: right;">
                        </div>
                        <div style="padding-right: 15px; text-align: right; width: 70px; float: right;">
                            <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                        </div>
                    </FooterTemplate>
                    <ItemStyle Width="250px" />
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn AllowFiltering="false" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                    <HeaderTemplate>


                        <table width="120px" style="text-align: center">
                            <tr>
                                <td colspan="2" style="text-align: center;padding-left:5px">LeftOver
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 40px; text-align: right; padding-left: 3px">Qty
                                </td>
                                <td style="width: 60px; float: right; text-align: right; padding-left: 5px">Amt
                                </td>

                            </tr>
                        </table>

                    </HeaderTemplate>
                    <ItemTemplate>
                        <div style="width: 40px; float: Left; text-align: right; padding-right: 0px">
                            <asp:LinkButton ID="lnkbntLeftOver" runat="server" Text='<%#Eval("LeftOver")%>' OnClick="lnkbntLeftOver_Click"></asp:LinkButton>
                            <asp:Label ID="lblLeftOver" runat="server" Text='<%#Eval("LeftOver")%>' Visible="false"></asp:Label>
                        </div>
                        <div style="width: 60px; float: right; text-align: right; padding-right: 1px">

                            <asp:Label ID="LeftOverAmt" runat="server" Text='<%#Eval("LeftOverAmt")%>'></asp:Label>
                        </div>

                    </ItemTemplate>
                    <FooterTemplate>
                        <div style="width: 40px; float: Left; text-align: right; padding-right: 0px">
                            <asp:Label ID="LblLeftOverQtyTot" runat="server"></asp:Label>
                        </div>
                        <div style="width: 60px; float: right; text-align: right; padding-right: 1px">
                            <asp:Label ID="lblLeftOverAmtTot" runat="server"></asp:Label>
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
</div>
