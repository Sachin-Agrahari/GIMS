<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_User_OtherDetails" Codebehind="User_OtherDetails.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:HiddenField ID="hd_Style" runat="server" />
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_BomDtlsOther" runat="server"
    Skin="Vista" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
    ShowFooter="true" PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
    AllowPaging="True" Visible="true" Style="margin-bottom: 0px; margin-left: 20px"
    EnableViewState="true" Width="550px" OnNeedDataSource="GV_BomDtlsOther_NeedDataSource"
    OnItemDataBound="GV_BomDtlsOther_ItemDataBound">
    <PagerStyle Mode="NextPrevAndNumeric" />

<FilterMenu Skin="Vista" EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</FilterMenu>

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
        <EditFormSettings EditFormType="WebUserControl" UserControlName="OtherBudControl.ascx">
            <EditColumn UniqueName="EditCommandColumn1">
            </EditColumn>
            <PopUpSettings Modal="True" />
        </EditFormSettings>
        <FooterStyle BackColor="#666666" ForeColor="White" />
        <Columns>
            <telerik:GridTemplateColumn HeaderText="Other" AllowFiltering="false">
                <ItemTemplate>
                    <asp:LinkButton ID="lblProduction" runat="server" Text='<%#Eval("Bill_Type") %>' OnClick="lnkProduction_Click"></asp:LinkButton>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="lbTProduction" runat="server" Text="Total :"></asp:Label>
                </FooterTemplate>
                <ItemStyle Width="250px" />
                <FooterStyle Font-Bold="true" />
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
                        <asp:HiddenField ID="hdn_Rate" runat="server" Value='<%#Eval("Budvalue") %>' />
                        <asp:Label ID="lblRate" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Budvalue").ToString(),1) %>'></asp:Label>
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lblCost" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("BudPer").ToString(),1) %>'></asp:Label>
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
            <telerik:GridTemplateColumn HeaderText="Actual">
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
                        <asp:Label ID="lnActual" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Actvalue").ToString(),1)  %>' Visible="false"/>
                        <asp:LinkButton ID="linkbtn_Actual" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Actvalue").ToString(),1)  %>' OnClick="linkbtn_Actual_Click" />
                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="lnActualPr" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("ActPer").ToString(),1)  %>' />
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                        <asp:Label ID="LbActual" runat="server" />

                    </div>
                    <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                        <asp:Label ID="LbActualPr" runat="server" />
                    </div>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
        </Columns>
    </MasterTableView>
    <GroupingSettings CaseSensitive="False" />
    <ClientSettings>
        <Selecting AllowRowSelect="True" />
    </ClientSettings>
</telerik:RadGrid>
<asp:HiddenField ID="HUSerOtherDet" runat="server" />

