<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_IE_ManPowerCosting" Codebehind="IE_ManPowerCosting.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../Purchase/css/main.css" rel="stylesheet" />
<script type="text/javascript">
    function printDiv(divID) {
        //Get the HTML of div
        var divElements = document.getElementById(divID).innerHTML;
        //Get the HTML of whole page
        var oldPage = document.body.innerHTML;
        //Reset the page's HTML with div's HTML only
        document.body.innerHTML =
          "<html><head><title></title></head><body>" +
          divElements + "</body>";
        //Print Page

        window.print();
        //Restore orignal HTML
        document.body.innerHTML = oldPage;

    }

    function printDiv2(divID) {
        //Get the HTML of div
        var divElements = document.getElementById(divID).innerHTML;
        //Get the HTML of whole page
        var oldPage = document.body.innerHTML;
        //Reset the page's HTML with div's HTML only
        document.body.innerHTML =
          "<html><head><title></title></head><body>" +
          divElements + "</body>";
        //Print Page

        window.print();
        //Restore orignal HTML
        document.body.innerHTML = oldPage;

    }
</script>
<div id="Prod_Manpoer">
    <table>
        <tr>
            <td>


                <span style="float: right">
                    <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/printerImage.jpg" Visible="false"
                        Height="25px" Width="25px" OnClientClick="javascript:printDiv('Prod_Manpoer');" CssClass="myButtons" /></span>
            </td>
        </tr>
        <tr>
            <td>


                <telerik:RadGrid ID="gv_ManpowerCosting"
                    runat="server" Skin="Office2007" AutoGenerateColumns="False"
                    AllowSorting="True" ShowFooter="True" AllowAutomaticUpdates="True" AllowFilteringByColumn="false"
                    Width="1200px"
                    GroupingEnabled="False" OnItemDataBound="gv_ManpowerCosting_ItemDataBound">
                    <HeaderContextMenu EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>
                    <GroupPanel Text="">
                    </GroupPanel>
                    <MasterTableView AutoGenerateColumns="False" GroupsDefaultExpanded="False">
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn Display="False">
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <FooterStyle BackColor="Gray" ForeColor="White" />
                        <Columns>

                            <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Date" HeaderText="Date">
                                <HeaderStyle HorizontalAlign="Left" Width="80px" />
                                <ItemStyle HorizontalAlign="Left" Width="80px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Date" runat="server" Text='<%#Eval("PlanDate") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Premises" HeaderText="Premises">
                                <HeaderStyle HorizontalAlign="Left" Width="66px" />
                                <ItemStyle HorizontalAlign="Left" Width="66px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Premises" runat="server" Text='<%#Eval("Premises") %>'></asp:Label>
                                    <%-- <asp:Label ID="lbl_Key_Number" runat="server" Text='<%# Eval("Key_Number") %>' Visible="false" />

                    <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("StyleNo") %>' Visible="false"></asp:Label>--%>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Cutting</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_CutQty" runat="server" Text='<%#Eval("CUTTING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_CutCost" runat="server" Text='<%#Eval("CUTTING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_CutAvg" runat="server" Text='<%#Eval("CUTTING_AvgCost") %>'></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalCutQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_TotalCutCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalCutAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Sewing</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_SewQty" runat="server" Text='<%#Eval("SEWING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_SewCost" runat="server" Text='<%#Eval("SEWING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_SewAvg" runat="server" Text='<%#Eval("SEWING_AvgCost") %>'></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalSewQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_TotalSewCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalSewAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Embroidery</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_EmbroideryQty" runat="server" Text='<%#Eval("EMBROIDERY_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_EmbroiderytCost" runat="server" Text='<%#Eval("EMBROIDERY_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_EmbroideryAvg" runat="server" Text='<%#Eval("EMBROIDERY_AvgCost") %>'></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalEmbroideryQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_TotalEmbroideryCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalEmbroideryAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Finishing</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_FinishQty" runat="server" Text='<%#Eval("FINISHING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_FinishCost" runat="server" Text='<%#Eval("FINISHING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_FinishAvg" runat="server" Text='<%#Eval("FINISHING_AvgCost") %>'></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalFinishQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_TotalFinishCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalFinishAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Washing</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_WashQty" runat="server" Text='<%#Eval("WASHING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_WashCost" runat="server" Text='<%#Eval("WASHING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_WashAvg" runat="server" Text='<%#Eval("WASHING_AvgCost") %>'></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalWashQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_TotalWashCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalWashAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Packing</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_PackQty" runat="server" Text='<%#Eval("PACKING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_PackCost" runat="server" Text='<%#Eval("PACKING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_PackAvg" runat="server" Text='<%#Eval("PACKING_AvgCost") %>'></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalPackQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                        <asp:Label ID="lbl_TotalPackCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalPackAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>


                            <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Total_Qty" HeaderText="Total Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="80px" />
                                <ItemStyle HorizontalAlign="Right" Width="80px" />
                                <FooterStyle HorizontalAlign="Right" Width="80px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Total_Qty" runat="server" Text='<%#Eval("Total_Qty") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_SumTotal_Qty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                        </Columns>
                        <HeaderStyle Font-Bold="true" />
                    </MasterTableView>
                    <FilterMenu EnableTheming="True" Skin="Telerik">
                        <CollapseAnimation Duration="200" Type="OutQuint" />
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
    </table>
</div>
<br />
<br />
<br />
