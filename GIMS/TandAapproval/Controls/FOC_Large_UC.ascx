<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_FOC_Large_UC" Codebehind="FOC_Large_UC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>



<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvFOC" runat="server"
    Skin="Vista" GridLines="None" AutoGenerateColumns="False"
    ShowFooter="true" AllowAutomaticUpdates="True"
    Width="700px">
    <MasterTableView AutoGenerateColumns="False">
        <FooterStyle BackColor="#666666" ForeColor="White" />
        <Columns>
            <telerik:GridBoundColumn HeaderText="GRN No." UniqueName="GRN_NO" DataField="Grn_NO">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="GRN Dt" UniqueName="GRN_Dt" DataField="GRN_Dt">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Debit Challan No." UniqueName="Dbt_Chln_No" DataField="Dbt_Chln_No">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Debit Challan Dt" UniqueName="Dbt_Chln_Dt" DataField="Dbt_Chln_Dt">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Debit Note No." UniqueName="Dbt_Note_No" DataField="Dbt_Note_No">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Debit Note Dt" UniqueName="Dbt_Note_Dt" DataField="Dbt_Note_Dt">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Rate" UniqueName="Rate" DataField="Rate" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Qty" UniqueName="Qty" DataField="Qty" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn HeaderText="Amt" UniqueName="Amt" DataField="Dbt_Note_Dt" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
            </telerik:GridBoundColumn>
        </Columns>
    </MasterTableView>
    <GroupingSettings CaseSensitive="False" />
    <ClientSettings>
        <Selecting AllowRowSelect="True" />
    </ClientSettings>
</telerik:RadGrid>
