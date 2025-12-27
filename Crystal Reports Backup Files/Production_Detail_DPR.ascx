<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Production_Detail_DPR" Codebehind="Production_Detail_DPR.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GrdProdDet"
    runat="server" Skin="Office2007" GridLines="None" AutoGenerateColumns="False"
    Visible="true" Style="margin-bottom: 0px; margin-left: 20px" Width="550px" ShowFooter="true"
    EnableViewState="true">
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
            <telerik:GridTemplateColumn HeaderText="Challan No" AllowFiltering="false" ItemStyle-HorizontalAlign="Left">
                <ItemTemplate>
                    <asp:Label ID="LblChallan" runat="server" Text='<%# Eval("challanNo") %>'></asp:Label>
                </ItemTemplate>
              <%--  <FooterTemplate>
                    <asp:Label ID="LblTotChallan" runat="server" Text="Total :"></asp:Label>
                </FooterTemplate>--%>
                <FooterStyle Font-Bold="true" />
                <ItemStyle Width="250px" />
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Challan Date" AllowFiltering="false">
                <ItemTemplate>
                    <asp:Label ID="LblChallanDate" runat="server" Text='<%#Eval("ChallanDate") %>'></asp:Label>
                </ItemTemplate>

            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Comp Code">
                <ItemTemplate>
                    <asp:Label ID="LblCompCode" runat="server" Text='<%#Eval("compcode") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
           
             <telerik:GridTemplateColumn HeaderText="Line No">
                <ItemStyle HorizontalAlign="Right" /> 
                 <ItemTemplate>
                     <asp:Label ID="LblLineNo" runat="server" Text='<%# Eval("[lineNo]") %>'>' ></asp:Label>
                </ItemTemplate>
                     <FooterTemplate>
                      <asp:Label ID="LblTQtyTotal" runat="server" Text="Total" ></asp:Label>
                  </FooterTemplate>
                  <FooterStyle HorizontalAlign="Right" />
            </telerik:GridTemplateColumn>
              <telerik:GridTemplateColumn HeaderText="Qty">
                 <ItemStyle HorizontalAlign="Right" /> 
                  <ItemTemplate>
                     <asp:Label ID="LblQty" runat="server" Text='<%# Eval("Qty") %>'>'></asp:Label>
                </ItemTemplate>
                  <FooterTemplate>
                      <asp:Label ID="LblTQty" runat="server" ></asp:Label>
                  </FooterTemplate>
                  <FooterStyle HorizontalAlign="Right" />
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
