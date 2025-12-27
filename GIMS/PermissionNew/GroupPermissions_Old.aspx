<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GroupPermissions_old.aspx.cs" Inherits="Permission_GroupPermissions" %>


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
                            <td
                                style="font-family: Calibri; text-align: left; font-weight: bold">Add/Manage Group Permissions 
       
                            </td>
                        </tr>
                    </table>
                    <center>
                    <table>
                        <tr>
                            <td colspan="2" style="font-family: Calibri; text-align: right;padding-right:16px">
                                 <asp:Button ID="btn_Save" runat="server" Text="Save" OnClick="btn_Save_Click" />
                               </td>
                        </tr>
                        <tr>
                             <td style="font-family: Calibri; text-align: left;padding-left:10px">
                                  <asp:Label ID="lbl_GroupName" runat="server"   />   </td>
                            <td style="text-align: right;padding-right:16px">
                               Page Name&nbsp;&nbsp;&nbsp; : <asp:DropDownList ID="dd_PageName" runat="server" OnSelectedIndexChanged="dd_PageName_SelectedIndexChanged" AutoPostBack="True" ></asp:DropDownList>
                          </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Panel  ID="Pnl_Scroll" runat="server" ScrollBars="Auto" Height="380px" Width="550px">
                                <telerik:RadGrid ID="RadGrid_Permissions" runat="server" AutoGenerateColumns="false" ShowFooter="false" Skin="Vista"
                                    Style="margin-bottom: 0px; margin-left: 5px" Width="525px">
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
                                             <telerik:GridTemplateColumn HeaderText="Page Name" >
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_PageID" runat="server" Visible="false" Text='<%#Eval("PageID") %>'></asp:Label>
                                                    <asp:Label ID="lbl_PageName" runat="server" Text='<%#Eval("PageName") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Permission Name" >
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_PermissionID" runat="server" Visible="false" Text='<%#Eval("PermissionID") %>'></asp:Label>
                                                    <asp:Label ID="lbl_PermissionName" runat="server" Text='<%#Eval("PermissionName") %>'></asp:Label>
                                                </ItemTemplate>

                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                           
                                            <telerik:GridTemplateColumn HeaderText="Status" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_Status" runat="server" Checked='<%#Eval("Status") %>'></asp:CheckBox>        </ItemTemplate>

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
                                    </asp:Panel>
                            </td>
                        </tr>
                      
                    </table>
                            </center>
                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </form>
</body>

</html>
