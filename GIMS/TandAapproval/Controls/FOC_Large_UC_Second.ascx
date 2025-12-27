<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_FOC_Large_UC_Second" Codebehind="FOC_Large_UC_Second.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<table>
    <tr>
        <td   style="font-family: Calibri;text-align:center;padding-left:200px">
            <asp:Label ID="lbl_CompanyName" runat="server" Font-Bold="True" Font-Size="Large"></asp:Label><br />
            <asp:Label ID="lbl_Address" runat="server" Font-Size="Medium"></asp:Label><br />
            <asp:Label ID="lbl_ReportName" runat="server" Font-Bold="True" Font-Size="Medium"> </asp:Label>
        </td>
    </tr>

    <tr>
        <td>

        </td>
    </tr>
    <tr>

        <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvFOC" runat="server"
            Skin="Vista" GridLines="None" AutoGenerateColumns="true"
            ShowFooter="true" AllowAutomaticUpdates="True"
            Width="700px">
            <MasterTableView >
                <FooterStyle BackColor="#666666" ForeColor="White" />
                <Columns>
                  
                </Columns>
            </MasterTableView>
            <GroupingSettings CaseSensitive="False" />
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
        </telerik:RadGrid>


        <%--<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvFOC" runat="server"
            Skin="Vista" GridLines="None" AutoGenerateColumns="False"
            ShowFooter="true" AllowAutomaticUpdates="True"
            Width="700px">
            <MasterTableView AutoGenerateColumns="False">
                <FooterStyle BackColor="#666666" ForeColor="White" />
                <Columns>
                    <telerik:GridBoundColumn HeaderText="Challan No." UniqueName="Challanno" DataField="Challanno">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Challan Dt" UniqueName="ChallanDt" DataField="ChallanDt">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Qty" UniqueName="Qty" DataField="Qty">
                    </telerik:GridBoundColumn>

                    <telerik:GridBoundColumn HeaderText="Debit Note No." UniqueName="Dbt_Note_No" DataField="Dbt_Note_No">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Debit Note Dt" UniqueName="Dbt_Note_Dt" DataField="Dbt_Note_Dt">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Amt" UniqueName="Dbt_Note_Amt" DataField="Dbt_Note_Amt">
                    </telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
            <GroupingSettings CaseSensitive="False" />
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
        </telerik:RadGrid>--%>

    </tr>
</table>
