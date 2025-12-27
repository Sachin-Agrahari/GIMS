<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Report_ManPower_Detail_ManPowerDetailUC" Codebehind="ManPowerDetailUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
<style type="text/css">
    @media screen {
        .myButtons {
            visibility: visible;
        }
    }

    @media print {
        .myButtons {
            visibility: hidden;
        }
    }
</style>
<table>
    <tr>
        <td style="padding-left: 2px; font-family: Calibri; font-size: medium; font-weight: bold; width: 450px">Man Power Detail</td>
        <td style="padding-right: 2px; font-family: Calibri; font-size: medium; font-weight: bold;">
            <asp:Label ID="lbl_Date" runat="server"></asp:Label></td>
        <td>
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                Height="25px" Width="25px" ToolTip="Print" OnClientClick="javascript:window.print();" CssClass="myButtons" /></td>
    </tr>
    <tr>
        <td colspan="3">

            <telerik:RadGrid ID="RadGrid_ManPower" runat="server" Skin="Office2007" Width="650px" AutoGenerateColumns="false" ShowFooter="true" >
                
                <MasterTableView CommandItemDisplay="None">

                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px" />
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px" />
                    </ExpandCollapseColumn>
                    <Columns>
                        <telerik:GridTemplateColumn UniqueName="row" HeaderStyle-Width="30px">
                            <HeaderTemplate>                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbl_row" runat="server" Text='<%#Eval("row") %>'></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Right"  />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="CompCode">
                            <HeaderTemplate>
                                PREMISES
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbl_CompCode" runat="server" Text='<%#Eval("PREMISES") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="PayCode">
                            <HeaderTemplate>
                                Pay Code
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbl_PayCode" runat="server" Text='<%#Eval("PayCode") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="EMPL_NAME">
                            <HeaderTemplate>
                                Employee Name   
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbl_EMPL_NAME" runat="server" Text='<%#Eval("EMPL_NAME") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="Department">
                            <HeaderTemplate>
                                Department
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbl_Department" runat="server" Text='<%#Eval("Department") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="Designation">
                            <HeaderTemplate>
                                Designation
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbl_Designation" runat="server" Text='<%#Eval("Designation") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                 <asp:Label ID="lbl_EmpNo" runat="server" Text=" No. of Employee :- "></asp:Label>
                             </FooterTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="Status">
                            <HeaderTemplate>
                                Status
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbl_Status" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Left"  />
                        </telerik:GridTemplateColumn>
                         <telerik:GridTemplateColumn UniqueName="Salary">
                            <HeaderTemplate>
                                Salary
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbl_Salary" runat="server" Text='<%#Eval("Salary") %>'></asp:Label>
                            </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbl_TSalary" runat="server" Text='<%#Eval("Salary") %>'></asp:Label>
                             </FooterTemplate>
                             <ItemStyle HorizontalAlign="Right"  />
                                <FooterStyle HorizontalAlign="Right"  />
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
                <ClientSettings>
                    <Selecting AllowRowSelect="true" />
                </ClientSettings>
                <FilterMenu EnableTheming="True" Skin="Office2007">
                    <CollapseAnimation Duration="200" Type="OutQuint" />
                </FilterMenu>
                <HeaderContextMenu EnableTheming="True" Skin="Office2007">
                    <CollapseAnimation Duration="200" Type="OutQuint" />
                </HeaderContextMenu>
            </telerik:RadGrid>
        </td>
    </tr>
</table>
