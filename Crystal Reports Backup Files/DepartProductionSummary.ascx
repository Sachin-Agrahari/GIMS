<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Report_ProductionSummary_ProductionSummary" Codebehind="DepartProductionSummary.ascx.cs" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<link rel="stylesheet" type="text/css" href="http://192.168.41.19:99/TandAapproval/css/NewStyle.css" />

<link rel="stylesheet" type="text/css" href="http://192.168.41.19:99/TandAapproval/css/WebResource_006.css" />

<telerik:RadGrid ID="GV_ProdSummary" runat="server" AutoGenerateColumns="False" Skin="Office2007" Width="1200px">
    <MasterTableView>
        <Columns>
            <telerik:GridBoundColumn UniqueName="STYLENO" DataField="STYLENO" HeaderText="STYLENO" ItemStyle-Width="100px" ></telerik:GridBoundColumn>
            <telerik:GridBoundColumn UniqueName="Color" DataField="Color" HeaderText="Color"  ItemStyle-Width="100px"></telerik:GridBoundColumn>
            <telerik:GridBoundColumn UniqueName="[Print]" DataField="[Print]"   HeaderText="Print" ItemStyle-Width="100px"></telerik:GridBoundColumn>
            <telerik:GridBoundColumn UniqueName="OrderQty" DataField="OrderQty" HeaderText="Cut Doc. Qty" ItemStyle-Width="100px"></telerik:GridBoundColumn>

              <telerik:GridTemplateColumn AllowFiltering="false" >
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table style="font-size:12px">
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Cutting</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:Label ID="lblCutting" runat="server" CommandName="Sort" Text="Today"  />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>

                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                                <asp:Label ID="Lbl_CutToday" runat="server" Text='<%#Eval("CurCuttingQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_CutTotal" runat="server" Text='<%#Eval("CuttingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_CutBal" runat="server" Text='<%#Eval("BalCutQty") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle Width="130" HorizontalAlign="Center" />
                  </telerik:GridTemplateColumn>            

             <telerik:GridTemplateColumn AllowFiltering="false">
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table  style="font-size:12px">
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Sewing</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:Label ID="lblSewing" runat="server" Text="Today"  />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>

                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                                <asp:Label ID="Lbl_CutToday" runat="server" Text='<%#Eval("CurSwingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_CutTotal" runat="server" Text='<%#Eval("SwingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_CutBal" runat="server" Text='<%#Eval("BalSewQty") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle Width="130" HorizontalAlign="Center" />
                  </telerik:GridTemplateColumn> 
              <telerik:GridTemplateColumn AllowFiltering="false" >
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table  style="font-size:12px">
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Washing</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:Label ID="lblWashing" runat="server" CommandName="Sort" Text="Today"  />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>

                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                                <asp:Label ID="Lbl_CutToday" runat="server" Text='<%#Eval("CurWashingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_CutTotal" runat="server" Text='<%#Eval("WashingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_CutBal" runat="server" Text='<%#Eval("BalWashingQty") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle Width="130" HorizontalAlign="Center" />
                  </telerik:GridTemplateColumn> 

             <telerik:GridTemplateColumn AllowFiltering="false" >
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table  style="font-size:12px">
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Finishing</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:Label ID="lblFinishing" runat="server" CommandName="Sort" Text="Today"  />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>

                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                                <asp:Label ID="Lbl_CutToday" runat="server" Text='<%#Eval("CurFinishingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_CutTotal" runat="server" Text='<%#Eval("FinishingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_CutBal" runat="server" Text='<%#Eval("BalFinQty") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle Width="130" HorizontalAlign="Center" />
                  </telerik:GridTemplateColumn> 

               <telerik:GridTemplateColumn AllowFiltering="false" >
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table  style="font-size:12px">
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Packing</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:Label ID="lblPacking" runat="server" CommandName="Sort" Text="Today"  />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>

                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                                <asp:Label ID="Lbl_CutToday" runat="server" Text='<%#Eval("CurPackingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_CutTotal" runat="server" Text='<%#Eval("PackingRecQty") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_CutBal" runat="server" Text='<%#Eval("BalPackQty") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle Width="130" HorizontalAlign="Center" />
                  </telerik:GridTemplateColumn> 
        </Columns>
    </MasterTableView>
</telerik:RadGrid>

