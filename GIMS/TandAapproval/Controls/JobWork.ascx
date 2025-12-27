<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_JobWork" Debug="true" Codebehind="JobWork.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:HiddenField ID="HKey_Number" runat="server" />
<table>
    <tr>
        <td colspan="8">

            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_JobWork"
                runat="server" Skin="Office2007" GridLines="None" AutoGenerateColumns="False"
                Visible="true" Style="margin-bottom: 0px; margin-left: 20px" Width="800px" ShowFooter="true"
                OnItemDataBound="GV_JobWork_ItemDataBound" EnableViewState="true">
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
                        <telerik:GridTemplateColumn HeaderText="Key Number" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="LblKeyNo" runat="server" Text='<%#Eval("KeyNo") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Invoice No" AllowFiltering="false" ItemStyle-Width="160px">
                              <ItemStyle HorizontalAlign="left" />
                            <ItemTemplate>
                                <asp:Label ID="LblInvNo" runat="server" Text='<%#Eval("Invoice_no") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Invoice Date" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="LblInvDate" runat="server" Text='<%#Eval("invoice_dt","{0:dd-MMM-yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Job" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="LblJob" runat="server" Text='<%#Eval("Job") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Party" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="LblParty" runat="server" Text='<%#Eval("Party") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Rate" AllowFiltering="false" ItemStyle-Width="60px">
                              <ItemStyle HorizontalAlign="Right" />
                            <ItemTemplate>

                                <asp:Label ID="LblRate" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Qty" AllowFiltering="false" ItemStyle-Width="100px">
                              <ItemStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="LblQty" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Amount" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="LblInv_Amt" runat="server" Text='<%#Eval("Inv_Amt") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterStyle HorizontalAlign="Right" /> 
                            <FooterTemplate >
                                <asp:Label ID="LblTotalBilled" runat="server"></asp:Label>
                            </FooterTemplate>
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



            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_JobWORKNONBilled"
                runat="server" Skin="Office2007" GridLines="None" AutoGenerateColumns="False"
                Visible="true" Style="margin-bottom: 0px; margin-left: 20px" Width="800px" ShowFooter="true"
                EnableViewState="true" OnItemDataBound="GV_JobWORKNONBilled_ItemDataBound1">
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
                        <telerik:GridTemplateColumn HeaderText="Key Number" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="LblKeyNo" runat="server" Text='<%#Eval("KeyNo") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Challan No" AllowFiltering="false" ItemStyle-Width="150px"> 
                            <ItemStyle HorizontalAlign="Left" />
                            <ItemTemplate>
                                <asp:Label ID="LblChallanNo" runat="server" Text='<%#Eval("Ch_ord_no") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Challan Date" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="LblChallanDate" runat="server" Text='<%#Eval("Ch_ord_Dt","{0:dd-MMM-yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Job" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="LblJob" runat="server" Text='<%#Eval("Job") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Party" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="LblParty" runat="server" Text='<%#Eval("Party") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Cost" AllowFiltering="false" ItemStyle-Width="60px">
                            <ItemStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="LblCost" runat="server" Text='<%#Eval("Cost") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Qty" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="LblQty" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Amount" AllowFiltering="false" ItemStyle-Width="100px">
                            <ItemStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="LblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterStyle HorizontalAlign="Right" />
                            <FooterTemplate>
                                <asp:Label ID="LblTotalNonBilled" runat="server"></asp:Label>
                            </FooterTemplate>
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
        </td>
    </tr>
    <tr>
        <td style="width: 30px"></td>

        <td style="width: 30px"></td>

        <td style="width: 30px"></td>

        <td style="width: 30px"></td>

        <td style="width: 30px"></td>

        <td style="width: 30px"></td>

        <td style="width: 30px"></td>

        <td style="width: 195px; padding-left: 8px; text-align:right;float:right;font-family:Calibri;font-size:15px">
          Total Qty:  <asp:Label ID="LblGrandTot" runat="server"></asp:Label>
        </td>
    </tr>
</table>
