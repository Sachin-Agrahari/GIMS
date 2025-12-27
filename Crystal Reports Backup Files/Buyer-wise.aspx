<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_Buyer_wise" Codebehind="Buyer-wise.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../lw/lightwindow.css" rel="stylesheet" type="text/css" />

    <script src="../lw/prototype.js" type="text/javascript"></script>

    <script src="../lw/effects.js" type="text/javascript"></script>

    <script src="../lw/lightwindow.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        function Popup(sender, args) {
            sender.Owner.showPopup();
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table width="85%">
        <tr>
            <td width="100%" style="height: 500px;" valign="top" align="left">
                <table width="100%">
                    <tr>
                        <td colspan="4">
                            <h2>
                                BuyerWise</h2>
                        </td>
                    </tr>
                    <tr>
                        <td class="blk-text" colspan="4">
                            Select Shipped/Unshipped Status:&nbsp;
                            <asp:DropDownList ID="DDL_shipped" runat="server" AutoPostBack="true" CssClass="input-box-new"
                                OnSelectedIndexChanged="DDL_shipped_SelectedIndexChanged">
                                <asp:ListItem Text="Un Shipped" Value="Unshipped"></asp:ListItem>
                                <asp:ListItem Text="Shipped" Value="Shipped"></asp:ListItem>
                                <asp:ListItem Text="Both" Value="Both"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="blk-text" style="width: 25%;" align="center">
                            Buyer:
                        </td>
                        <td class="blk-text" style="width: 25%;" align="center">
                            Brand:
                        </td>
                        <td class="blk-text" style="width: 25%;" align="center">
                            Style:
                        </td>
                        <td class="blk-text" style="width: 25%;" align="center">
                            Key No:
                        </td>
                    </tr>
                    <tr>
                        <td class="blk-text" align="center">
                            <asp:DropDownList ID="ddlBuyer" runat="server" AutoPostBack="true" DataTextField="buyer"
                                Style="width: 180px;" DataValueField="ID" CssClass="input-box-new" OnSelectedIndexChanged="ddlBuyer_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                        <td class="blk-text" align="center">
                            <asp:UpdatePanel ID="up1" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                </Triggers>
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBrand" DataTextField="brand" DataValueField="brand" Style="width: 180px;"
                                        runat="server" AutoPostBack="true" CssClass="input-box-new" OnSelectedIndexChanged="ddlBrand_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="blk-text" align="center">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="DDL_shipped" />
                                </Triggers>
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlStyle" runat="server" DataTextField="STYLENO" Style="width: 180px;"
                                        DataValueField="STYLENO" AutoPostBack="true" CssClass="input-box-new" OnSelectedIndexChanged="ddlStyle_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="blk-text" align="center">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                </Triggers>
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlKeyNo" DataTextField="Key_No" DataValueField="Key_No" runat="server"
                                        AutoPostBack="true" Style="width: 180px;" CssClass="input-box-new" OnSelectedIndexChanged="ddlKeyNo_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center" style="width: 100%;">
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                </Triggers>
                                <ContentTemplate>
                                    <table style="width: 100%;" id="tblLink" runat="server">
                                        <tr>
                                            <td class="blk-text">
                                                <asp:LinkButton ID="lnBOM" runat="server" Text="Bill Of Material" OnClick="lnBOM_Click"></asp:LinkButton>
                                            </td>
                                            <td class="blk-text">
                                                <asp:LinkButton ID="lnMS" runat="server" Text="Material Status" OnClick="lnMS_Click"></asp:LinkButton>
                                            </td>
                                            <td class="blk-text">
                                                <asp:LinkButton ID="lnTNA" runat="server" Text="TNA" OnClick="lnTNA_Click"></asp:LinkButton>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                <table width="100%">
                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                    <asp:AsyncPostBackTrigger ControlID="lnBOM" />
                                    <asp:AsyncPostBackTrigger ControlID="lnMS" />
                                    <asp:AsyncPostBackTrigger ControlID="lnTNA" />
                                </Triggers>
                                <ContentTemplate>
                                    <table style="width: 1050px;" class="blk-txt" id="tblBom" runat="server">
                                        <tr>
                                            <td>
                                                Buyer
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBuyer" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                Fabric
                                            </td>
                                            <td>
                                                <asp:Label ID="lblFabric" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Style/Quality
                                            </td>
                                            <td>
                                                <asp:Label ID="lblStyle" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                Print/Color
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPrint" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Brand
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBrand" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                Garment Desc.
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDesc" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Season
                                            </td>
                                            <td>
                                                <asp:Label ID="lblSeason" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                Total Qty
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTotalQty" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Age Grp.
                                            </td>
                                            <td>
                                                <asp:Label ID="lblAgeGrp" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                Avg.Rate
                                            </td>
                                            <td>
                                                <asp:Label ID="lblAvgRate" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Samp/Prod
                                            </td>
                                            <td>
                                                <asp:Label ID="lblSampProd" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                SMV
                                            </td>
                                            <td>
                                                <asp:Label ID="lblSMV" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV__BOM" runat="server"
                                        Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                                        PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top" AllowPaging="True"
                                        AllowFilteringByColumn="True" Style="margin-bottom: 0px" EnableViewState="False"
                                        OnNeedDataSource="GV__BOM_NeedDataSource">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    BILL OF MATERIAL
                                                </div>
                                            </CommandItemTemplate>
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridBoundColumn UniqueName="First_delivery_date" HeaderText="Exfactory Dt"
                                                    DataField="First_delivery_date1" FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="SECOND_DELIVERY_DATE" HeaderText="Excountry Dt"
                                                    DataField="SECOND_DELIVERY_DATE1" FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PCD1" HeaderText="PCD" DataField="PCD1" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Qty_Unit" HeaderText="Unit" DataField="Qty_Unit"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Approx" HeaderText="Approx" DataField="Approx"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Currency_Type" HeaderText="Currency" DataField="Currency_Type"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="DELVERY_TERM" HeaderText="Delivery Term" DataField="DELVERY_TERM"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="ORDER_DATE" HeaderText="OrderDt." DataField="ORDER_DATE1"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="SEGMENTS" HeaderText="Segments" DataField="SEGMENTS"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Edp_Number" HeaderText="EDP NO." DataField="Edp_Number"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="shipped_mode" HeaderText="ShipMode" DataField="shipped_mode"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="COUNTRY" HeaderText="Country" DataField="COUNTRY"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="FIRST_QUANTITY" HeaderText="Qty" DataField="FIRST_QUANTITY"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PREMISES" HeaderText="Premises" DataField="PREMISES"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                        </MasterTableView>
                                        <GroupingSettings CaseSensitive="False" />
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
                                    <br />
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_BomDtlsAccFab" runat="server"
                                        Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                                        PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top" AllowPaging="True"
                                        AllowFilteringByColumn="True" Style="margin-bottom: 0px" EnableViewState="False">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    Budgeted Cost Details
                                                </div>
                                            </CommandItemTemplate>
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridBoundColumn UniqueName="FabAcc" HeaderText="Fabric/Accessory" DataField="FabAcc"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Consumption" HeaderText="Qty" DataField="Consumption"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Cost" HeaderText="Budgeted Value" DataField="Cost"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Extra_Per" HeaderText="%" DataField="Extra_Per"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="ImpExp" HeaderText="Purchase Type" DataField="ImpExp"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PCD1" HeaderText="PCD" DataField="PCD1" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Inhouse" HeaderText="Required-InHouse Days"
                                                    DataField="Inhouse" FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="RIH1" HeaderText="Required-InHouse Date" DataField="RIH1"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="LeadTime" HeaderText="LeadTime" DataField="LeadTime"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="MOD1" HeaderText="Must Order Date" DataField="MOD1"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Authorised_By" HeaderText="To Be Confirmed By"
                                                    DataField="Authorised_By" FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                        </MasterTableView>
                                        <GroupingSettings CaseSensitive="False" />
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                <table width="100%">
                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                    <asp:AsyncPostBackTrigger ControlID="lnBOM" />
                                    <asp:AsyncPostBackTrigger ControlID="lnMS" />
                                    <asp:AsyncPostBackTrigger ControlID="lnTNA" />
                                </Triggers>
                                <ContentTemplate>
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_MS" runat="server"
                                        Skin="Office2007" GridLines="None" Width="1050px" AutoGenerateColumns="False"
                                        AllowSorting="True" PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                        AllowPaging="True" AllowFilteringByColumn="True" Style="margin-bottom: 0px" OnNeedDataSource="GV_MS_NeedDataSource"
                                        EnableViewState="False">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridBoundColumn UniqueName="Accessory" HeaderText="Accessory" DataField="Accessory"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="7%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Type" HeaderText="Type" DataField="Type" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="5%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Po_Date1" HeaderText="Po Date" DataField="Po_Date1"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="12%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Po_Qty" HeaderText="Po Qty" DataField="Po_Qty"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="16%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Rec_Qty" HeaderText="Rec Qty" DataField="Rec_Qty"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="16%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="NuDel_Date1" HeaderText="Del Date" DataField="NuDel_Date1"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="4%" HorizontalAlign="Right" />
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    MATERIAL STATUS
                                                </div>
                                            </CommandItemTemplate>
                                        </MasterTableView>
                                        <GroupingSettings CaseSensitive="False" />
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                <table width="100%">
                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                    <asp:AsyncPostBackTrigger ControlID="lnBOM" />
                                    <asp:AsyncPostBackTrigger ControlID="lnMS" />
                                    <asp:AsyncPostBackTrigger ControlID="lnTNA" />
                                    <asp:AsyncPostBackTrigger ControlID="DDL_shipped" />
                                </Triggers>
                                <ContentTemplate>
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_TandA" runat="server"
                                        Skin="Office2007" GridLines="None" Width="1150px" AutoGenerateColumns="False"
                                        AllowSorting="True" PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                        AllowPaging="True" AllowFilteringByColumn="True" Style="margin-bottom: 0px" OnNeedDataSource="GV_TandA_NeedDataSource"
                                        OnItemDataBound="GV_TandA_ItemDataBound">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    <div align="left">
                                                        TNA</div>
                                                    <!-- <div align ="center">
             Target Date:
             <telerik:RadDatePicker ID="DP_HDate" runat ="server" AutoPostBack="true" Skin="Office2007" Width="150px" Height="13px" Font-Size="10px" DatePopupButton-Visible="true" OnSelectedDateChanged="DP_HDate_SelectedDateChanged">
            <DateInput ReadOnly ="true"    DateFormat="dd-MM-yyyy" ID ="DI_HDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker>
               </div> -->
                                                </div>
                                            </CommandItemTemplate>
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridTemplateColumn HeaderText="ID" SortExpression="ID" UniqueName="ID" Visible="false"
                                                    EditFormColumnIndex="1">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lbl_ID" Text='<%# Eval("ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="EDP_NUMBER" SortExpression="EDPNO" UniqueName="EDPNO"
                                                    Visible="false" EditFormColumnIndex="1">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lbl_EDPNo" Text='<%# Eval("EDPNO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn UniqueName="PONo" HeaderText="PO No" DataField="PONo" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="7%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="login" HeaderText="UserName" DataField="login"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="7%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Name" HeaderText="Buyer" DataField="Name" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="12%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="STYLENO" HeaderText="Style No" DataField="STYLENO"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="5%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="quantity" HeaderText="Qty" DataField="quantity"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="4%" HorizontalAlign="Right" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="act_name" HeaderText="Activity" DataField="act_name"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="10%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="TargetDate" HeaderText="Closure Dt" DataField="TargetDate"
                                                    AllowFiltering="false" FilterControlWidth="45px">
                                                    <ItemStyle Width="7%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="ClosureRemark" HeaderText="Closure Remark" DataField="ClosureRemark"
                                                    AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" DataField="Status"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="6%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Remark" HeaderText="Remarks" DataField="Remark"
                                                    AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="statusDateRevised" HeaderText="Status Dt" DataField="statusDateRevised"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="6%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PCDString" HeaderText="PCD" DataField="PCDString"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="6%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn UniqueName="DaysDelayed" HeaderText="Days Delayed" DataField="DaysDelayed"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="6%" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDaysDelayed" runat="server" Text='<%# Eval("DaysDelayed") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                        </MasterTableView>
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
