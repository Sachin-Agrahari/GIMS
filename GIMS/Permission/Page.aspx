<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMaster.master" AutoEventWireup="true" Inherits="Permission_Page" Codebehind="Page.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
        <style type="text/css">
        .Newtext{
         width: 220px;
        font-size: 12px;
        font-family: Calibri;
        text-align: left;
        padding-left: 2px;
        height: 15px;
        border-radius: 2px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;

        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="width:90%">
                <tr>
                    <td
                        style="font-family: Calibri; text-align: left; font-weight: bold">Add/Manage Pages 
       
                    </td>
                </tr>
            </table>

            <table>
                <tr>
                    <td style="text-align: right">
                        <asp:Button ID="btn_Save" runat="server" Text="Save" OnClick="btn_Save_Click" /></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="RadGrid_Page" runat="server" AutoGenerateColumns="false" ShowFooter="false" Skin="Office2007"
                            Style="margin-bottom: 0px; margin-left: 5px" Width="700px"  GridLines="Both" ClientSettings-Scrolling-AllowScroll="true">
                            <HeaderContextMenu Skin="Telerik">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <MasterTableView AutoGenerateColumns="False" GridLines="Vertical">
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px" />
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px" />
                                </ExpandCollapseColumn>
                                <Columns>
                                    <telerik:GridTemplateColumn HeaderText="S.No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Sno" runat="server" Text='<%#Container.ItemIndex +1%>'></asp:Label>
                                        </ItemTemplate>

                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Page Name" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_PageID" runat="server" Visible="false"></asp:Label>
                                            <asp:TextBox ID="txt_PageName" runat="server" width="230px" CssClass="Newtext"></asp:TextBox>
                                        </ItemTemplate>

                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Add Permissions" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtn_AddPermissions" runat="server" Text="Add Permissions" OnClick="lnkbtn_AddPermissions_Click"></asp:LinkButton>
                                        </ItemTemplate>

                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgbtn_Delete" runat="server" ImageAlign="Middle" ImageUrl="~/images/Delete.gif" Height="18" Width="15"
                                                OnClick="imgbtn_Delete_Click" OnClientClick="return confirm('Are you sure you want to delete this record?');"></asp:ImageButton>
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
                <tr>
                    <td style="text-align: right">
                        <asp:Button ID="btn_AddRow" runat="server" Text="Add Row" OnClick="btn_AddRow_Click" /></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

