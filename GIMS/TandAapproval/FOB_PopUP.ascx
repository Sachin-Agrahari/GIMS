<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_FOB_PopUP" Codebehind="FOB_PopUP.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GrdFOBPOP"
    runat="server" Skin="Vista" GridLines="None" AutoGenerateColumns="False"
    Visible="true" Style="margin-bottom: 0px; margin-left: 20px" Width="200px" ShowFooter="true"  EnableViewState="true">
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
            <telerik:GridTemplateColumn HeaderText="Shipped Qty" AllowFiltering="false" ItemStyle-HorizontalAlign="right">
               <ItemStyle HorizontalAlign ="Right" /> 
                 <ItemTemplate>
                    <asp:LinkButton ID="lblShipQty" runat="server" Text='<%#Eval("ShipQty") %>' OnClick="lblShipQty_Click"></asp:LinkButton>
                     <asp:HiddenField ID="HKey_Number" runat="server"  Value='<%# Eval("key_NUmber")%>'/>
                      </ItemTemplate>
              
            </telerik:GridTemplateColumn>
             <telerik:GridTemplateColumn HeaderText="Ord. Rate" AllowFiltering="false" ItemStyle-HorizontalAlign="right">
                 <ItemStyle HorizontalAlign ="Right" />
                <ItemTemplate>
                    <asp:LinkButton ID="lblOrd_Rate" runat="server" Text='<%#Eval("Ord_Rate") %>'></asp:LinkButton>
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

