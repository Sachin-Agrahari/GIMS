<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_FabricProcess" Codebehind="FabricProcess.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
   <table style="background-color: White">
    <tr>
        <td>
            <asp:HiddenField ID= "Style_fab_acc_ID" runat="server" />
            <telerik:RadGrid ID="GV_Process" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                ShowStatusBar="True" Skin="Office2007" Width="360px" AllowAutomaticInserts="True"
                AllowAutomaticUpdates="True" GridLines="None" OnItemDataBound="GV_Process_ItemDataBound">
                <PagerStyle Mode="NextPrevAndNumeric" />
                <HeaderContextMenu EnableTheming="True">
                    <CollapseAnimation Duration="200" Type="OutQuint" />
                </HeaderContextMenu>
                <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                    <EditFormSettings>
                        <EditColumn UniqueName="EditCommandColumn1">
                        </EditColumn>
                        <PopUpSettings Modal="true" />
                    </EditFormSettings>
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px" />
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px" />
                    </ExpandCollapseColumn>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Process Type">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlProcessType" runat="server" Width="100%">
                                </asp:DropDownList>
                                <asp:HiddenField ID="HidID" runat="server" Value='<%# Eval("ID ") %>' />
                                <asp:HiddenField ID="HidProcessType" runat="server" Value='<%# Eval("PRocess_type ") %>' />
                            </ItemTemplate>
                            <ItemStyle Width="150px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Wastage">
                            <ItemTemplate>
                                <asp:TextBox ID="Wastage" runat="server" Width="85%" Text='<%# Eval("Wastage") %>'></asp:TextBox>
                            </ItemTemplate>
                            <ItemStyle Width="100px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Rate">
                            <ItemTemplate>
                                <asp:TextBox ID="Rate" runat="server" Width="85%" Text='<%# Eval("Rate") %>'></asp:TextBox>
                            </ItemTemplate>
                            <ItemStyle Width="50px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Colour Req.">
                            <ItemTemplate>
                                <asp:CheckBox ID="CHKColourReq" runat="server" />
                                <asp:HiddenField ID="HidColor" runat="server" Value='<%# Eval("Colour_Req") %>' />
                            </ItemTemplate>
                            <ItemStyle Width="30px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Print Req.">
                            <ItemTemplate>
                                <asp:CheckBox ID="CHKPrintReq" runat="server" />
                                <asp:HiddenField ID="HidPrint" runat="server" Value='<%# Eval("Print_Req") %>' />
                            </ItemTemplate>
                            <ItemStyle Width="30px" />
                        </telerik:GridTemplateColumn>
                    </Columns>
                    <EditFormSettings EditFormType="WebUserControl" UserControlName="FabricControl.ascx">
                        <EditColumn UniqueName="EditCommandColumn1">
                        </EditColumn>
                        <PopUpSettings Modal="True" />
                    </EditFormSettings>
                    <CommandItemTemplate>
                        <table width="100%">
                            <tr>
                                <td>
                                </td>
                                <td style="font-family: 'Times New Roman', Times, serif; font-size: 13px; font-weight: bold;">
                                    Process Type
                                </td>
                                <td align="right">
                                </td>
                            </tr>                          
                        </table>
                    </CommandItemTemplate>
                </MasterTableView>
                <ClientSettings>
                    <ClientEvents OnPopUpShowing="onPopUpShowing" OnRowDblClick="RowDblClick" />
                </ClientSettings>
                <FilterMenu EnableTheming="True">
                    <CollapseAnimation Duration="200" Type="OutQuint" />
                </FilterMenu>
            </telerik:RadGrid>
        </td>
    </tr>
    <tr>
        <td align="right">
            <asp:Button ID="BTN_Save" runat="server" Text="Save" Width="78px" padding="6px 10px"
                Font-Size="10px" OnClick="BTN_Save_click" />
            <asp:Button ID="Btn_Close" runat="server" Text="Close" Width="78px" padding="6px 10px"
                Font-Size="10px" />
        </td>
    </tr>
</table>
    </form>
</body>
</html>
