<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_FabricProdAvgDetail_FabricProdAvgDet" Codebehind="FabricProdAvgDet.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<style type="text/css">
    .auto-style1 {
        font-size: small;
        font-weight: 700;
    }

    .label {
        text-space-collapse: collapse;
        word-spacing: normal;
        margin: 0em;
    }
</style>
<%--<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
<table>
    <tr>
        <td style="text-align:center">
            <h3>Production Avg (After PP)</h3>
        </td>
    </tr>
    <tr>
        <td>--%>
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GvFabFinalDet" runat="server" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray"
    Skin="Office2007" Width="700px" GridLines="None" AutoGenerateColumns="False" AllowSorting="false" AllowPaging="false" PageSize="10"
    ShowFooter="False" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 0px" AllowFilteringByColumn="False">

    <MasterTableView CommandItemDisplay="None" AutoGenerateColumns="False" GroupLoadMode="Server" PagerStyle-Mode="NextPrevAndNumeric"
        PagerStyle-Position="Bottom" AllowMultiColumnSorting="true">
        <RowIndicatorColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </RowIndicatorColumn>
        <ExpandCollapseColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </ExpandCollapseColumn>

        <FooterStyle BackColor="#666666" ForeColor="White" />

        <Columns>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Premises">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                <ItemTemplate>
                    <asp:Label ID="LblPremises" runat="server" Text='<%#Eval("CompCode") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Challan No">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                <ItemTemplate>
                    <asp:Label ID="LblChallanNo" runat="server" Text='<%#Eval("Ch_ord_no") %>'></asp:Label>
                </ItemTemplate>

            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Challan Date">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                <ItemTemplate>
                    <asp:Label ID="LblChallanDt" runat="server" Text='<%#Eval("Ch_Ord_Dt") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Color">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                <ItemTemplate>
                    <asp:Label ID="LblColor" runat="server" Text='<%#Eval("Color") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Print">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                <ItemTemplate>
                    <asp:Label ID="lblFabIssue" runat="server" Text='<%#Eval("Print") %>'></asp:Label>
                </ItemTemplate>

            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Qty">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                <ItemTemplate>
                    <asp:Label ID="lblQty" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                </ItemTemplate>

            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Prod. Avg">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                <ItemTemplate>
                    <asp:Label ID="lblProdAvg" runat="server" Text='<%#Eval("Prod_Avg") %>'></asp:Label>
                </ItemTemplate>

            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Fit. Avg" Display="false">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                <ItemTemplate>
                    <asp:Label ID="lblQtyAvg" runat="server" Text='<%# Eval("QtyAvg")   %>'></asp:Label>
                </ItemTemplate>

            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="CPL %">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                <ItemTemplate>
                    <asp:Label ID="lblWastage" runat="server" Text='<%# Eval("CPl_Wastage ")   %>' Width="20px"></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Wastage %">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                <ItemTemplate>
                    <asp:Label ID="lblWastage" runat="server" Text='<%# Eval("Cut_Wastage ")   %>' Width="20px"></asp:Label>
                </ItemTemplate>

            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="User Name">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                <ItemTemplate>
                    <asp:Label ID="lblusername" runat="server"  Text='<%# Eval("uname").ToString().Replace("X","") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Entry Date">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="80px"></ItemStyle>
                <ItemTemplate>
                    <asp:Label ID="lblentry_dt" runat="server" Text='<%#Eval("entry_dt") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

        </Columns>
        <PagerStyle Mode="NextPrevAndNumeric"></PagerStyle>
        <HeaderStyle Font-Bold="true" VerticalAlign="Middle" HorizontalAlign="Left" />
        <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
    </MasterTableView>
    <GroupingSettings CaseSensitive="False" />
    <ClientSettings>
        <Selecting AllowRowSelect="false" />
    </ClientSettings>
    <FilterMenu EnableTheming="True" Skin="Telerik">
        <CollapseAnimation Duration="200" Type="OutQuint" />
    </FilterMenu>

    <HeaderContextMenu Skin="Office2007" EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
</telerik:RadGrid>
<table style="width: 700px">
    <tr>
        <td style="width: 300px">&nbsp;</td>
        <td style="text-align: right" class="auto-style3">
            <asp:Label ID="Label1" runat="server" Text="Total Qty :-" CssClass="auto-style1"></asp:Label>
        </td>
        <td style="text-align: right" class="auto-style3">
            <asp:Label ID="lblTotalQty" runat="server" Text="" CssClass="auto-style1"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 300px">&nbsp;</td>
        <td style="text-align: right" class="auto-style3"><span class="auto-style1">&nbsp;</span><asp:Label ID="Label2" runat="server" Text="Mean Avg. :-" CssClass="auto-style1"></asp:Label>
            <span class="auto-style1">&nbsp;</span></td>

        <td style="text-align: right" class="auto-style3"><span class="auto-style1">&nbsp;</span><asp:Label ID="lblMeanAvg" runat="server" Text="" CssClass="auto-style1"></asp:Label>
        </td>
    </tr>
</table>

<%--        </td>
    </tr>
</table>--%>
