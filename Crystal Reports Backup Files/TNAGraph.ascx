<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_TNAGraph_UC" Codebehind="TNAGraph.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<div>
    <asp:ImageButton ID="lnkExportLABDIP" ToolTip="LABDIP Report Download" runat="server"
         ImageUrl="~/TandAapproval/images/LDIPete.jpg" OnClick="lnkExportLABDIP_Click" Visible="false"
        Height="128px" Width="134px" />
    &nbsp;
     <asp:ImageButton ID="lnkWIPExport" runat="server" ImageUrl="~/TandAapproval/images/WIP.jpg" Visible="false"
         OnClick="lnkWIPExport_Click" ToolTip="Report Download" Height="128px" 
         Width="134px"  />
    <asp:ImageButton ID="ImageButton1" runat="server" Height="128px" ImageUrl="~/TandAapproval/images/update-icon.png"
        Visible="false" ToolTip="TNA UPDATE" Width="134px" OnClick="ImageButton1_Click" />
    <asp:ImageButton ID="lnkExport" runat="server" ImageUrl="~/TandAapproval/images/ss.jpg"
        ToolTip="Report Download" Visible="false" Height="128px"  OnClick="lnkExport_Click"
        Width="134px"/>
</div>

<%--<div id="DivGrd" runat="server">--%>
    <asp:GridView ID="DataGrid1" runat="server" AutoGenerateColumns="true" Visible="false">
    </asp:GridView>
    <asp:GridView ID="DataGrid2" runat="server" AutoGenerateColumns="true" Visible="false">
    </asp:GridView>
    <asp:GridView ID="DataGrid3" runat="server" AutoGenerateColumns="true" Visible="false">
    </asp:GridView>

<%--</div>--%>
<div id="divLnk" runat="server">
    <img id="imgBOM" runat="server" />
    <asp:LinkButton ID="lnkViewBom" runat="server" Text="Order Details" CssClass="blk-text"
        ForeColor="#ff7c00"></asp:LinkButton>
</div>
<div>
    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvBuyer" runat="server"
        Skin="Office2007" GridLines="None" Width="900px" AutoGenerateColumns="False"
        AllowSorting="True" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
        AllowFilteringByColumn="True" Style="margin-bottom: 0px" EnableViewState="False"
        OnItemDataBound="gvBuyer_ItemDataBound" OnItemCommand="gvBuyer_ItemCommand">
        
        <PagerStyle Mode="NextPrevAndNumeric" />
        <HeaderContextMenu EnableTheming="True">
            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
        </HeaderContextMenu>
        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
            <CommandItemTemplate>
                <div style="text-align:left">
                    <asp:Label ID="LblWise" runat="server" Text="BUYERWISE FORM"></asp:Label>

                    <div style="text-align:center">
                       <%-- <img src="../images/green-dot.png" style="margin: 0px 3px 0px 9px;" />Complete--%>
                        <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/TandAapproval/images/green-dot.png" style="margin: 0px 3px 0px 9px;" /> Complete            
                         <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/TandAapproval/images/OrangeDot.png"  style="margin: 0px 3px 0px 9px;"/> Due            
                         <asp:ImageButton ID="ImageButton4" runat="server" ImageUrl="~/TandAapproval/images/red-dot.png" style="margin: 0px 3px 0px 9px;"/> Delayed            

                        <%-- <img src="~/TandAapproval/images/green-dot.png" style="margin: 0px 3px 0px 9px;"/>Complete
                                                <img src="~/TandAapproval/images/OrangeDot.png" style="margin: 0px 3px 0px 9px;" />Due
                                                <img src="~/TandAapproval/images/RedDot.png" style="margin: 0px 3px 0px 9px;" />Delayed--%>
                    </div>
                </div>
            </CommandItemTemplate>
            <RowIndicatorColumn>
                <HeaderStyle Width="20px"></HeaderStyle>
            </RowIndicatorColumn>
            <ExpandCollapseColumn>
                <HeaderStyle Width="20px"></HeaderStyle>
            </ExpandCollapseColumn>
            <Columns>
                <telerik:GridTemplateColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer"
                    FilterControlWidth="45px" AllowFiltering="false">
                    <ItemStyle Width="5%" Height="30px" />
                    <ItemTemplate>
                        <asp:Label ID="lblbuyer" runat="server" Text='<%# Eval("buyer") %>'></asp:Label>
                        <asp:Label ID="LblMerchant" runat="server"></asp:Label>
                        &nbsp;
                                                <asp:Label ID="lblStyleCount" Visible="false" runat="server"></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Performance" FilterControlWidth="45px" AllowFiltering="false">
                    <ItemStyle Width="5%" />
                    <ItemTemplate>
                        <asp:Label ID="lblInner" runat="server"></asp:Label>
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

</div>
