<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PagePermissions_old.aspx.cs" Inherits="Permission_PagePermissions" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <table style="width: 700%">
                        <tr>
                            <td style="font-family: Calibri; text-align: left; font-weight: bold">
                                Add/Manage Page Permissions        
                            </td>
                        </tr>
                    </table>
                    <center>
                    <table>
                        <tr>
                             <td style="font-family: Calibri; text-align: left;padding-left:10px">
                                <asp:Label ID="lbl_PageName" runat="server"   /></td>
                            <td style="text-align: right">
                                <asp:Button ID="btn_Save" runat="server" Text="Save" OnClick="btn_Save_Click" /></td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <telerik:RadGrid ID="RadGrid_Permissions" runat="server" AutoGenerateColumns="false" ShowFooter="true" Skin="Vista"
                                    Style="margin-bottom: 0px; margin-left: 5px" Width="550px">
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
                                            <telerik:GridTemplateColumn HeaderText="Permission Name" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_PermissionID" runat="server" Visible="false"></asp:Label>
                                                    <asp:TextBox ID="txt_PermissionName" runat="server" width="300px"></asp:TextBox>
                                                </ItemTemplate>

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
                            <td style="text-align: right" colspan="2">
                                <asp:Button ID="btn_AddRow" runat="server" Text="Add Row" OnClick="btn_AddRow_Click" /></td>
                        </tr>
                    </table>
                            </center>
                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </form>
</body>
</html>
