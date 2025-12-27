<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="true"
    Inherits="TandAapproval_bill_of_material" Codebehind="bill-of-material.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="FabricProcessControl.ascx" TagName="FabricProcessControl" TagPrefix="uc1" %>
<%@ Register src="FabricBreakup.ascx" tagname="FabricBreakup" tagprefix="uc2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="css/main.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            border-style: dotted;
            border-width: 1px;
            padding: 1px 1px;
            border-color: #EDEDED;
        }
        .style2
        {
            border: 1px dotted #EDEDED;
            padding: 1px;
            color: #000000;
            background-color: #F9F9F9;
        }
        .style3
        {
            border: 1px dotted #EDEDED;
            padding: 1px;
            color: #000000;
            background-color: #F9F9F9;
        }
        .style4
        {
            height: 23px;
        }
        .style5
        {
            width: 869px;
        }
        .style6
        {
            background-color: #99CCFF;
            font-weight: bold;
            font-size: small;
        }
        .style7
        {
            width: 111px;
            font-size: small;
        }
        .style8
        {
            background-color: #99CCFF;
            width: 111px;
            font-weight: bold;
            font-size: small;
        }
        .style9
        {
            width: 111px;
            font-weight: bold;
            font-size: small;
        }
        .style10
        {
            font-size: small;
        }
        .style11
        {
            width: 111px;
            height: 23px;
            font-size: small;
        }
        .style12
        {
            height: 23px;
            font-size: small;
        }
        .Display
        {
            display: none;
        }
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    <%--<telerik:RadScriptManager runat="server" ID="RadScriptManager1" />--%>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="PnlProcessType"
                TargetControlID="Button1" BackgroundCssClass="modalBackground">
            </asp:ModalPopupExtender>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" PopupControlID="PnlBreakup"
                TargetControlID="Button2" BackgroundCssClass="modalBackground">
            </asp:ModalPopupExtender> 
            <table width="100%">
                <tr>
                    <td>
                        <h3>
                            Consumption</h3>
                    </td>
                </tr>
                <tr>
                    <td style="width: 100%;">
                        <table style="width: 90%;" id="tblDtls" runat="server">
                            <tr>
                                <td>
                                    <span class="blk-text">Order Details: &nbsp;
                                        <asp:Label ID="lblShipment" runat="server"></asp:Label></span>
                                    <table style="width: 100%;" class="blk-txt" id="tblBom" runat="server">
                                        <tr>
                                            <td style="width: 160px;" class="style3">
                                                Buyer
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblBuyer" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Fabric
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblFabric" runat="server"></asp:Label>
                                            </td>
                                            <td rowspan="10" align="right" class="style1">
                                                <asp:Image ID="imgStyle" runat="server" Height="140px" Width="140px" />
                                                &nbsp;<asp:Image ID="imgStyle2" runat="server" Height="140px" Width="140px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Style
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblStyle" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Print/Color
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblPrint" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Garment Desc.
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblDesc" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Quality
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblQuality" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Brand
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblBrand" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Total Qty / Unit
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblTotalQtyUnit" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Season
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblSeason" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Avg.Rate Currency Approx/Confmd.
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblAvgRateAppCurr" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Age Grp.
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblAgeGrp" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                SMV
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblSMV" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Samp/Prod
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblSampProd" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                PCD(Min)
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblPCD" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Order Dt.
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblOrderDt" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Ex-Factory Dt.(Min)
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblExFactory" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Country
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblCountry" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Ex-Country Dt.(Min)
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblExCountry" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Prod. Premises
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblProdPremises" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Ship Mode
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblShipMode" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV__BOM" runat="server"
                                        Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                                        PageSize="15" Width="1000px" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                        AllowPaging="True" Style="margin-bottom: 0px" EnableViewState="False" OnNeedDataSource="GV__BOM_NeedDataSource">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    DELIVERY STATUS
                                                </div>
                                            </CommandItemTemplate>
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridBoundColumn UniqueName="Edp_Number" HeaderText="EDP NO." DataField="Edp_Number"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>                                           
                                                <telerik:GridBoundColumn UniqueName="FIRST_QUANTITY" HeaderText="Qty" DataField="FIRST_QUANTITY"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Qty_Unit" HeaderText="Unit" DataField="Qty_Unit"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="FOB" HeaderText="FOB Value+Currency" DataField="FOB"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="80px" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="DELVERY_TERM" HeaderText="Delivery Term" DataField="DELVERY_TERM"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="40px" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="COUNTRY" HeaderText="Country" DataField="COUNTRY"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="shipped_mode" HeaderText="ShipMode" DataField="shipped_mode"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PCD1" HeaderText="PCD" DataField="PCD1" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="First_delivery_date" HeaderText="Exfactory Dt"
                                                    DataField="First_delivery_date1" FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="SECOND_DELIVERY_DATE" HeaderText="Excountry Dt"
                                                    DataField="SECOND_DELIVERY_DATE1" FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="SEGMENTS" HeaderText="Segments" DataField="SEGMENTS"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PREMISES" HeaderText="Premises" DataField="PREMISES"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PONUMBER" HeaderText="PONUMBER" DataField="PONUMBER"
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
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="style4">
                    </td>
                </tr>     
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td class="style5" valign="top">
                                    <asp:Panel ID="Panel1" runat="server">
                                    
                                        <telerik:RadGrid ID="GV_BOMFab" runat="server" AllowPaging="True" AllowSorting="True"
                                            AutoGenerateColumns="False" OnEditCommand="GV_BOMFab_EditCommand" OnItemCommand="GV_BOMFab_ItemCommand"
                                            OnItemCreated="GV_BOMFab_ItemCreated" OnItemDataBound="GV_BOMFab_ItemDataBound"
                                            OnNeedDataSource="GV_BOMFab_NeedDataSource" OnUpdateCommand="GV_BOMFab_UpdateCommand"
                                            ShowFooter="true" ShowStatusBar="true" Skin="Office2007" Width="865px" OnInsertCommand="GV_BOMFab_InsertCommand">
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
                                                    <telerik:GridEditCommandColumn UniqueName="EditCommandColumn">
                                                    </telerik:GridEditCommandColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="FABRICNAME" FilterControlWidth="45px"
                                                        HeaderText="FABRIC" UniqueName="FABRIC">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="PrintNAME" FilterControlWidth="45px"
                                                        HeaderText="Print" UniqueName="Print">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="namedos" FilterControlWidth="45px"
                                                        HeaderText="Colour" UniqueName="namedos">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="QUALITYNAME" FilterControlWidth="45px"
                                                        HeaderText="QUALITY" UniqueName="QUALITY">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="width" FilterControlWidth="45px"
                                                        HeaderText="width" UniqueName="width">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridTemplateColumn HeaderText="Process Type">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="HProcessType" runat="server" CommandArgument='<%# Eval("ID")  %>'
                                                                CommandName="ProcessType" CssClass="" Text='<%# Eval("ProcessType")  %>' />
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="fabric_type" FilterControlWidth="45px"
                                                        HeaderText="Fabric Type" UniqueName="fabric_type">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="cutting_avg" FilterControlWidth="45px"
                                                        HeaderText="Cutting Avg." UniqueName="cutting_avg">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="cutting_wastage" FilterControlWidth="45px"
                                                        HeaderText="Cutting Wst." UniqueName="cutting_wastage">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="fabric_processed" FilterControlWidth="45px"
                                                        HeaderText="To be process" UniqueName="fabric_processed">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="required_for" FilterControlWidth="45px"
                                                        HeaderText="Required at" UniqueName="required_for">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="DaysType" FilterControlWidth="45px"
                                                        HeaderText="Days Type" UniqueName="DaysType">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="FabricDays" FilterControlWidth="45px"
                                                        HeaderText="RIH Days" UniqueName="FabricDays">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="purchase_typeStr1" FilterControlWidth="45px"
                                                        HeaderText="Purchase Type" UniqueName="purchase_typeStr1">
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridTemplateColumn HeaderText="SizeBreakUp">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="HSizeBreakUp" runat="server" CommandArgument='<%# Eval("ID")  %>'
                                                                CommandName="SizeBreakUp" CssClass="" Text='<%# Eval("Size_Break")  %>' />
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="SizeBreakUp">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="HBreakUp" runat="server" CommandArgument='<%# Eval("key_number")  %>'
                                                                CommandName="BreakUp" CssClass="" Text='<%# Eval("BreakUp")  %>' />
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="Remark" runat="server" Value="Remark" />
                                                            <asp:HiddenField ID="ConsUnit" runat="server" Value="ConsUnit" />
                                                            <asp:HiddenField ID="PurchaseUnit" runat="server" Value="PurchaseUnit" />
                                                            <asp:HiddenField ID="Greywidth" runat="server" Value="Greywidth" />
                                                            <asp:HiddenField ID="ColorReq" runat="server" Value="ColorReq" />
                                                            <asp:HiddenField ID="ProcessType" runat="server" Value="ProcessType" />
                                                            <asp:HiddenField ID="BreakUp" runat="server" Value="BreakUp" />
                                                            <asp:HiddenField ID="RevisedAverage" runat="server" Value="RevisedAverage" />
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                </Columns>
                                                <EditFormSettings EditFormType="WebUserControl" UserControlName="FabricControl.ascx">
                                                    <EditColumn UniqueName="EditCommandColumn1">
                                                    </EditColumn>
                                                    <PopUpSettings Modal="True" />
                                                </EditFormSettings>
                                                <CommandItemTemplate>
                                                    <div style="padding: 5px 5px;">
                                                        Fabric Consumption
                                                    </div>
                                                </CommandItemTemplate>
                                            </MasterTableView>
                                            <ClientSettings>
                                                <ClientEvents OnPopUpShowing="onPopUpShowing" OnRowDblClick="RowDblClick" />
                                            </ClientSettings>
                                            <FilterMenu EnableTheming="True">
                                                <CollapseAnimation Duration="200" Type="OutQuint" />
                                            </FilterMenu>
                                        </telerik:RadGrid>
                                    </asp:Panel>
                                    
                                </td>
                                <td valign="top">
                                    <asp:Panel ID="Panel2" runat="server" Width="723px" Visible="False">
                                        <div id="lSize">
                                        </div>
                                        <table style="width: 30%;" border="1">
                                            <tr>
                                                <td style="background-color: #99CCFF" class="style9">
                                                    Size Type
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblSize_type" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style8">
                                                    Size
                                                </td>
                                                <td class="style6">
                                                    Avg
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style11">
                                                    <asp:Label ID="lblS1" runat="server"></asp:Label>
                                                </td>
                                                <td class="style12">
                                                    <asp:Label ID="lblP1" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style7">
                                                    <asp:Label ID="lblS2" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP2" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style7">
                                                    <asp:Label ID="lblS3" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP3" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style7">
                                                    <asp:Label ID="lblS4" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP4" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S5" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS5" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP5" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S6" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS6" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP6" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S7" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS7" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP7" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S8" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS8" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP8" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S9" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS9" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP9" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S10" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS10" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP10" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S11" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS11" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP11" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S12" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS12" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP12" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S13" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS13" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP13" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S14" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS14" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP14" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="S15" runat="server">
                                                <td class="style7">
                                                    <asp:Label ID="lblS15" runat="server"></asp:Label>
                                                </td>
                                                <td class="style10">
                                                    <asp:Label ID="lblP15" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        <br />
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_BOMAcc" runat="server"
                            Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                            PageSize="15" Width="950px" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                            AllowPaging="True" AllowFilteringByColumn="false" Style="margin-bottom: 0px"
                            EnableViewState="False" OnNeedDataSource="GV_BOMAcc_NeedDataSource">
                            <PagerStyle Mode="NextPrevAndNumeric" />
                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                <CommandItemTemplate>
                                    <div style="padding: 5px 5px;">
                                        Accessory Consumption
                                    </div>
                                </CommandItemTemplate>
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>
                                <Columns>
                                    <telerik:GridBoundColumn UniqueName="ACCESSORY" HeaderText="ACCESSORY" DataField="ACCESSORY"
                                        FilterControlWidth="45px" AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="TYPE" HeaderText="TYPE" DataField="TYPE" FilterControlWidth="45px"
                                        AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="SIZEs" HeaderText="SIZEs" DataField="SIZEs"
                                        FilterControlWidth="45px" AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="NAME" HeaderText="Colour" DataField="NAME" FilterControlWidth="45px"
                                        AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="consumption" HeaderText="Cons" DataField="consumption"
                                        FilterControlWidth="45px" AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="consumption_on" HeaderText="Cons On" DataField="consumption_on"
                                        FilterControlWidth="45px" AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="UNITS" HeaderText="Unit" DataField="UNITS" FilterControlWidth="45px"
                                        AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="required_for" HeaderText="Required at" DataField="required_for"
                                        FilterControlWidth="45px" AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="DaysType" HeaderText="Days Type" DataField="DaysType"
                                        FilterControlWidth="45px" AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="AccessoryDays" HeaderText="RIH Days" DataField="AccessoryDays"
                                        FilterControlWidth="45px" AllowFiltering="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="purchase_typeStr1" HeaderText="Purchase Type"
                                        DataField="purchase_typeStr1" FilterControlWidth="45px" AllowFiltering="false">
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
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="Button1" runat="server" Text="Button" CssClass="Display" /><asp:Panel
                            ID="PnlProcessType" runat="server" Width="360px">
                            <div id="divProcessType" runat="server">
                            </div>
                            <uc1:FabricProcessControl ID="FabricProcessControl1" runat="server" />
                        </asp:Panel>
                        <asp:Button ID="Button2" runat="server" Text="Button" CssClass="Display" />
                        <asp:Panel
                            ID="PnlBreakup" runat="server" Width="360px">
                            <div id="div1" runat="server">
                                <uc2:FabricBreakup ID="FabricBreakup1" runat="server" />
                            </div>
                            
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
       <asp:UpdateProgress id="updateProgress" runat="server">
     <ProgressTemplate>
            <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0; right: 0; left: 0; 
                z-index: 9999999; background-color: #000000; opacity: 0.7;">
                    <asp:Image ID="imgUpdateProgress" runat="server" 
                    ImageUrl="images/ajax-loader.gif" AlternateText="Loading ..." 
                    ToolTip="Loading ..." style="padding: 10px;position:fixed;top:45%;left:50%;" />
            </div>
     </ProgressTemplate>
</asp:UpdateProgress>
    </form>
</body>
</html>
