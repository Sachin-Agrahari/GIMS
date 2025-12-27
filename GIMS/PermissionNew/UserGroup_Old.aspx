<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMaster.master" AutoEventWireup="true" CodeFile="UserGroup_Old.aspx.cs" Inherits="Permission_UserGroup"  %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="width: 90%">
                <tr>
                    <td
                        style="font-family: Calibri; text-align: left; font-weight: bold">Add/Manage User Permissions 
       
                    </td>
                </tr>
            </table>

            <table>
                <tr>
                    <td style="text-align: right">
                       
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="RadGrid_User" runat="server" SkinID="Office2007" AutoGenerateColumns="false" ShowFooter="false" Skin="Outlook"   
                            Style="margin-bottom: 0px; margin-left: 5px" Width="700px" AllowPaging="True" OnNeedDataSource="RadGrid_User_NeedDataSource" 
                            AllowFilteringByColumn="True" PageSize="20"  >
                      <PagerStyle Mode="NextPrevAndNumeric" />
                            <HeaderContextMenu Skin="Outlook">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <GroupingSettings CaseSensitive="false" />
                            
                            <MasterTableView AutoGenerateColumns="False" GridLines="Vertical"  >
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px" />
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px" />
                                </ExpandCollapseColumn>
                                <Columns>
                                    <telerik:GridTemplateColumn HeaderText="S.No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" AllowFiltering="false"  >
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Sno" runat="server" Text='<%#Container.ItemIndex +1%>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="User" AllowFiltering="true" UniqueName="LOGIN" AutoPostBackOnFilter="true" 
                                        CurrentFilterFunction="Contains" DataField="LOGIN" >
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_UserName" runat="server" Text='<%#Eval("LOGIN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                      <telerik:GridTemplateColumn HeaderText="Group " AllowFiltering="true" UniqueName="GroupName" AutoPostBackOnFilter="true" 
                                          CurrentFilterFunction="Contains"  DataField="GroupName">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_GroupID" runat="server" Text='<%#Eval("GroupID") %>' Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_GroupName" runat="server" Text='<%#Eval("GroupName") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Add Permissions" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" >
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtn_AddPermissions" runat="server" Text="Add Permissions" OnClick="lnkbtn_AddPermissions_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <HeaderStyle Font-Bold="true" />
                                <FooterStyle Font-Bold="true" />
                            </MasterTableView>
                            
                            <FilterMenu Skin="Telerik" EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </FilterMenu>
                        </telerik:RadGrid>
                    </td>
                </tr>

            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

