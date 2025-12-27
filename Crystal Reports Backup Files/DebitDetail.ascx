<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_DebitDetail" Codebehind="DebitDetail.ascx.cs" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<telerik:RadGrid ID="RDDebit" runat="server" Skin="Vista">
<MasterTableView autogeneratecolumns="False">
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
    <Columns>
        <telerik:GridBoundColumn DataField="INVOICE_NO" HeaderText="Debit No." UniqueName="INVOICE_NO">
        </telerik:GridBoundColumn>
        <telerik:GridBoundColumn DataField="INVOICE_DT" HeaderText="Date" UniqueName="INVOICE_DT">
        </telerik:GridBoundColumn>
        <telerik:GridBoundColumn DataField="V_Name" HeaderText="Party Name" UniqueName="V_Name">
        </telerik:GridBoundColumn>
        <telerik:GridBoundColumn DataField="Amount" HeaderText="Amount" UniqueName="Amount" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="60px">
        </telerik:GridBoundColumn>
    </Columns>
</MasterTableView>

<FilterMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</FilterMenu>

<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>
</telerik:RadGrid>

<asp:HiddenField ID="HDKeyNumber" runat="server" />


