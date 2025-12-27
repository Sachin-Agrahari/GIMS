<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="TandAapproval_ProductionActualDetail" Codebehind="ProductionActualDetail.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:HiddenField ID= "Key_Number" runat="server" />
<asp:HiddenField ID= "Department" runat="server" />
<telerik:RadGrid ID="GVProductionDetail" runat="server" AutoGenerateColumns="False"
    Skin="Vista" Style="margin-bottom: 0px; margin-left: 5px" Width="444px">
    <HeaderContextMenu Skin="Telerik">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
    <MasterTableView AutoGenerateColumns="False" GridLines="Vertical">
        <FooterStyle Font-Bold="true" />
        <RowIndicatorColumn>
            <HeaderStyle Width="20px" />
        </RowIndicatorColumn>
        <ExpandCollapseColumn>
            <HeaderStyle Width="20px" />
        </ExpandCollapseColumn>
        <HeaderStyle Font-Bold="true" />
        <Columns>
            <telerik:GridBoundColumn HeaderText="Srno" UniqueName="Srno" DataField="Srno" ItemStyle-Width="50px">
<ItemStyle Width="50px"></ItemStyle>
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="PlanDate" UniqueName="PlanDate" DataField="PlanDate"  ItemStyle-Width="80px" >
<ItemStyle Width="80px"></ItemStyle>
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Premises" UniqueName="Premises" DataField="Premises" ItemStyle-Width="60px" >
<ItemStyle Width="60px"></ItemStyle>
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Cost" UniqueName="Cost" DataField="Cost" ItemStyle-Width="60px">
<ItemStyle Width="60px"></ItemStyle>
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Cost Per PCS" UniqueName="CostPerPCS" DataField="AVg" ItemStyle-Width="60px" >
<ItemStyle Width="60px"></ItemStyle>
            </telerik:GridBoundColumn>
        </Columns>
    </MasterTableView>
    <FilterMenu Skin="Telerik" EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </FilterMenu>
</telerik:RadGrid>
