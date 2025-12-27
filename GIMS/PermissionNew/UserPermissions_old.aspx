<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserPermissions_old.aspx.cs" Inherits="Permission_UserPermissions" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .checklist {
        }

            .checklist item {
                width: 50px;
            }

            .checklist label {
                display: none;
            }
    </style>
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
                                style="font-family: Calibri; text-align: left; font-weight: bold">Add/Manage User Permissions 
       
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
                               <asp:Label ID="lbl_UserName" runat="server"   />   </td>
                            <td style="text-align: right;padding-right:16px">
                               Group Name&nbsp;&nbsp;&nbsp; : <asp:DropDownList ID="dd_GroupName" runat="server"   AutoPostBack="True" OnSelectedIndexChanged="dd_GroupName_SelectedIndexChanged" ></asp:DropDownList>
                             </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Panel  ID="Pnl_Scroll" runat="server" ScrollBars="Auto" Height="380px" Width="1320px">
                                        <telerik:RadGrid ID="RadGrid_Permissions" runat="server" AutoGenerateColumns="false" ShowFooter="false" Skin="Vista"  
                                    Style="margin-bottom: 0px; margin-left: 5px" Width="1280px" OnItemDataBound="RadGrid_Permissions_ItemDataBound"  >
                                    <HeaderContextMenu Skin="Telerik">
                                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                    </HeaderContextMenu>
                                    <MasterTableView AutoGenerateColumns="False" GridLines="Vertical"  >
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
                                              <telerik:GridTemplateColumn HeaderText="UNIT-225" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_225" runat="server"  Text='<%#Eval("UNIT-225")%>' CssClass="checklist" ></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="UNIT-236" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_236" runat="server" Text='<%#Eval("UNIT-236")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="506" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_506" runat="server" Text='<%#Eval("506")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="208" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_208" runat="server" Text='<%#Eval("208")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="UNIT-239" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_239" runat="server" Text='<%#Eval("UNIT-239")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="UNIT-193" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_193" runat="server" Text='<%#Eval("UNIT-193")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="UNIT-192" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_192" runat="server" Text='<%#Eval("UNIT-192")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="B-34" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_B34" runat="server" Text='<%#Eval("B-34")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="2/2" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_22" runat="server" Text='<%#Eval("2/2")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="H.F. DIV-198" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_198" runat="server" Text='<%#Eval("HFDIV-198")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="MAYAPURI" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_MAYAPURI" runat="server" Text='<%#Eval("MAYAPURI")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="UNIT-MANESAR" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_MANESAR" runat="server" Text='<%#Eval("UNIT-MANESAR")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="UNIT-165" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_165" runat="server" Text='<%#Eval("UNIT-165")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="UNIT-411" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_411" runat="server" Text='<%#Eval("UNIT-411")%>' CssClass="checklist"></asp:CheckBox>        </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridTemplateColumn HeaderText="UNIT-389" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">                                                <ItemTemplate>
                                                     <asp:CheckBox ID="chkbox_389" runat="server" Text='<%#Eval("UNIT-389")%>' CssClass="checklist"></asp:CheckBox>        
                                                  <asp:label ID="lbl_Premises" runat="server"  Text='<%#Eval("PremisesIDs") %>' Visible="false"></asp:label>        </ItemTemplate>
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
