<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_Style_Details" Codebehind="Style_Details.ascx.cs" %>
<%@ Register Assembly="System.Web.DynamicData, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.DynamicData" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%--<%@ Register Src="../StyleCostPrint.ascx" TagName="StyleCostPrint" TagPrefix="uc1" %>--%>
<%@ Register Src="../User_OtherDetails.ascx" TagName="User_OtherDetails" TagPrefix="uc2" %>
<%@ Register Src="../Production.ascx" TagName="Production" TagPrefix="uc3" %>
<%@ Register Src="../MarchentUC.ascx" TagName="MarchentUC" TagPrefix="uc4" %>
<%@ Register Src="../StyleFabric_AccSummaryStatus.ascx" TagName="StyleFabric_AccSummaryStatus" TagPrefix="uc5" %>
<%@ Register Src="../TnAStatus.ascx" TagName="TnAStatus" TagPrefix="uc6" %>
<%--<%@ Register Src="~/TandAapproval/StyleCostPrint.ascx" TagPrefix="uc2" TagName="StyleCostPrint" %>--%>

<link type="text/css" href="../DrillDownReport/_assets/css/thickbox.css" rel="stylesheet" />


<link href="../css/NewStyle.css" rel="stylesheet" />
<style type="text/css">
    .styleCL {
        text-align: Left;
        font-family: Raavi;
        font-size: small;
        padding-left: 10px;
    }

    .styleCLR {
        font: normal 11px Arial, Helvetica, sans-serif;
        border-collapse: collapse;
        border: 1px solid #000000;
        padding: 1px;
        color: Black;
        text-align: left;
    }

    .loading {
        background-color: #eeeefd;
        height: 100%;
        width: 100%;
        text-align: Left;
    }

        .loading img {
            margin-top: 120px;
            height: 33px;
        }

    .Display {
        display: none;
    }

    .modalBackground {
        background-color: Gray;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }
</style>
<style type="text/css">
    .style1 {
        border: 1px solid #000000;
        padding: 1px;
    }

    .style2 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
    }

    .style3 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
    }

    .style14 {
        color: #363636;
        line-height: 18px;
        font-style: normal;
        font-variant: normal;
        font-weight: normal;
        font-size: 12px;
        font-family: Arial, Helvetica, sans-serif;
        height: 26px;
    }

    .style5 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
        width: 160px;
        height: 24px;
    }

    .style15 {
        text-align: left;
        width: 83px;
    }
</style>
<table>
    <tr>
        <td style="text-align: right">
          
           
        </td>
    </tr>
    <tr>
        <td class="auto-style1">
            <div id="divLnk" runat="server">
                <img id="imgBOM" runat="server" />
                <asp:LinkButton ID="LnkOrderDet" runat="server" Text="Order Details" CssClass="blk-text"
                    ForeColor="#ff7c00" OnClick="LnkOrderDet_Click"></asp:LinkButton>
                <asp:HiddenField ID="HKey_Number" runat="server" />
            </div>
            <asp:PlaceHolder ID="Order_DetPHolder" runat="server"></asp:PlaceHolder>

            <div id="divViewHideBOMGV" runat="server">
                <img id="imgBOM2" runat="server" src="~/TandAapproval/images/Plus1.png" />
                <asp:LinkButton ID="LnkDelStatus" runat="server" Text="View Delivery Status" CssClass="blk-text"
                    ForeColor="#ff7c00" OnClick="LnkDelStatus_Click"></asp:LinkButton>
            </div>
            <asp:HiddenField ID="HkeyNumber" runat="server" />
            <asp:PlaceHolder ID="GV_BOMPHolder" runat="server"></asp:PlaceHolder>

            <%-- <%# Eval("FOBC")%>--%>            <%-- <div> </div>--%>            <%-- <%# Eval("DDate")%>--%>
            <img id="imgBudSummary" runat="server" src="~/TandAapproval/images/Plus1.png"
                visible="false" />
            <asp:LinkButton ID="LnBudSummary" runat="server" Text="View Budgeting Summary" CssClass="blk-text" Visible="false"
                ForeColor="#ff7c00" OnClick="LnBudSummary_Click"></asp:LinkButton>

            <div id="GVBudSummary" runat="server">
                <asp:PlaceHolder ID="StylecostprintPHolder" runat="server"></asp:PlaceHolder>
                <%-- <uc2:StyleCostPrint runat="server" ID="StyleCostPrint" Visible="False" />--%>
            </div>
            <%# Eval("pREMISES")%><%# Eval("Quantity").ToString().Trim() %>
            <img id="imgBudgeting" runat="server" src="~/TandAapproval/images/Plus1.png" visible="false" />
            <asp:LinkButton ID="LnkBudDetMain" runat="server" Text="Budgeting Details" CssClass="blk-text" Visible="false"
                ForeColor="#ff7c00" OnClick="LnkBudDetMain_Click"></asp:LinkButton>
            <div style="padding-left: 10px">
                <asp:Panel ID="PnlBudgetDtl" runat="server" Visible="false">
                    <div>
                        <img id="img1" runat="server" src="~/TandAapproval/images/Plus1.png" visible="True" />
                        <asp:LinkButton ID="lbFabric" runat="server" Text="View Fabric" CssClass="blk-text"
                            ForeColor="#ff7c00" OnClick="lbFabric_Click"></asp:LinkButton>
                    </div>
                    <div>
                        <asp:PlaceHolder ID="GV_BomdtlsFabPHolder" runat="server"></asp:PlaceHolder>

                    </div>
                    <div>
                        <img id="img2" runat="server" src="~/TandAapproval/images/Plus1.png" visible="True" />
                        <asp:LinkButton ID="lbAccessory" runat="server" Text="Accessory" CssClass="blk-text"
                            ForeColor="#ff7c00" OnClick="lnAccessory_Click"></asp:LinkButton>
                    </div>
                    <div>
                        <asp:PlaceHolder ID="GvBOmDtlsAccPHolder" runat="server"></asp:PlaceHolder>

                    </div>
                    <div>
                        <img id="img3" runat="server" src="~/TandAapproval/images/Plus1.png" visible="True" />
                        <asp:LinkButton ID="lbProduction" runat="server" Text="Production" CssClass="blk-text"
                            ForeColor="#ff7c00" OnClick="lbProduction_Click"></asp:LinkButton>
                    </div>
                    <div id="DIVProd" style="width: 900px; float: left;" runat="server">
                        <asp:PlaceHolder ID="ProductionPHolder" runat="server"></asp:PlaceHolder>
                        <%--  <uc3:Production ID="Production1" runat="server" />--%>
                    </div>

                    <div style="width: 592px;">
                        <img id="img4" runat="server" src="~/TandAapproval/images/Plus1.png" visible="True" />
                        <asp:LinkButton ID="lbOther" runat="server" Text="Other" CssClass="blk-text" ForeColor="#ff7c00"
                            OnClick="lbOther_Click"></asp:LinkButton>
                        <asp:PlaceHolder ID="OtherDetailsPHolder" runat="server"></asp:PlaceHolder>
                        <%--  <uc2:User_OtherDetails ID="User_OtherDetails" runat="server" />--%>
                    </div>
                </asp:Panel>

            </div>

            <%--<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_MS" runat="server"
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
            </telerik:RadGrid>--%>            <%--<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_TandA" runat="server"
                Skin="Office2007" GridLines="None" Width="990px" AutoGenerateColumns="False"
                AllowSorting="True" PageSize="15" ItemStyle-Font-Size="Small" HeaderStyle-Font-Size="Small"
                AlternatingItemStyle-Font-Size="Small" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                AllowPaging="True" AllowFilteringByColumn="false" Style="margin-bottom: 0px"
                OnNeedDataSource="GV_TandA_NeedDataSource" OnItemDataBound="GV_TandA_ItemDataBound">
                <PagerStyle Mode="NextPrevAndNumeric" />
                <HeaderContextMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
                <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                    <CommandItemTemplate>
                        <div style="padding: 5px 5px;">
                            <div align="left">
                                TNA
                            </div>
                            <div align="right">
                                <img src="images/RedDot.png" style="margin: 0px 3px 0px 9px;" />Delayed (Greater
                                                than 5 Days)
                                                <img src="images/OrangeDot.png" style="margin: 0px 3px 0px 9px;" />Delayed (0-5
                                                Days)
                                                <img src="images/BlueDot.png" style="margin: 0px 3px 0px 9px;" />Completed Delayed
                            </div>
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
                            <ItemStyle Width="10%" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="act_name" HeaderText="Activity" DataField="act_name"
                            FilterControlWidth="45px" AllowFiltering="false">
                            <ItemStyle Width="15%" />
                        </telerik:GridBoundColumn>
                        <telerik:GridTemplateColumn UniqueName="StatusComplete" SortExpression="StatusComplete"
                            HeaderText="Status" DataField="StatusComplete" AllowFiltering="false">
                            <ItemStyle Width="10%" />
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("StatusComplete") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridBoundColumn UniqueName="statusDateRevised" HeaderText="Status Dt" DataField="statusDateRevised"
                            AllowFiltering="false">
                            <ItemStyle Width="10%" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Remark" HeaderText="Remarks" DataField="Remark"
                            AllowFiltering="false">
                            <ItemStyle Width="17%" />
                        </telerik:GridBoundColumn>
                        <telerik:GridTemplateColumn UniqueName="DaysDelayed" SortExpression="DaysDelayed"
                            DataType="System.Int32" HeaderText="Days Delayed" DataField="DaysDelayed" AllowFiltering="false">
                            <ItemStyle Width="6%" />
                            <ItemTemplate>
                                <asp:Label ID="lblDaysDelayed" runat="server" Text='<%# Eval("DaysDelayed") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridBoundColumn UniqueName="login" HeaderText="UserName" DataField="login"
                            FilterControlWidth="45px" AllowFiltering="false">
                            <ItemStyle Width="17%" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="TargetDate" HeaderText="Target Dt." DataField="TargetDate1"
                            SortExpression="TargetDate" AllowFiltering="false" FilterControlWidth="45px">
                            <ItemStyle Width="11%" />
                        </telerik:GridBoundColumn>
                        <telerik:GridTemplateColumn HeaderText="Log" AllowFiltering="false">
                            <ItemStyle Wrap="false" />
                            <ItemTemplate>
                                <a href="javascript:popitupLog('logDetails.aspx?logID=<%# Eval("ID") %>')">
                                    <asp:Image ImageUrl="images/log.png" border="0" runat="server" ID="imgLOG" /></a>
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
            </telerik:RadGrid>--%>            <%# Eval("FOBC")%>
        </td>
    </tr>
    <tr>
        <td class="blk-text">
            <img id="imgBOM4" runat="server" src="~/TandAapproval/images/Plus1.png" visible="false" />

            <asp:LinkButton ID="LnkBillMat" runat="server" Text="Bill of Material" CssClass="blk-text"
                ForeColor="#ff7c00" OnClick="LnkBillMat_Click" Visible="false"></asp:LinkButton>
        </td>
    </tr>

    <tr>
        <td class="blk-text">

            <img id="imgMerchantreport" runat="server" src="~/TandAapproval/images/Plus1.png" visible="false" />
            <asp:LinkButton ID="LnkMerRep" runat="server" CssClass="blk-text" ForeColor="#ff7c00"
                Text="Merchant report" OnClick="LnkMerRep_Click" Visible="false"></asp:LinkButton>
            <asp:PlaceHolder ID="MarchentUCPHolder" runat="server"></asp:PlaceHolder>
        </td>
        <%--   <div id="Merchexel" runat="server">
            <asp:Button ID="btnPrint" runat="server" Style="background-color: #ffc080; background-image: none; border-style: solid; border-width: 1; border-color: Gray; border-radius: 5px;"
                OnClientClick="printTable();" Text="Print Merchant Report" Visible="false" />
            &nbsp;
                    <asp:Button ID="btnExpertToExcelAll" runat="server" Style="background-color: #ffc080; background-image: none; border-style: solid; border-width: 1; border-color: Gray; border-radius: 5px;"
                        OnClick="btnExpertToExcelAll_Click" Text="Export To Excel" Visible="false" />
        </div>--%>

        <%--<uc4:MarchentUC runat="server" ID="MarchentUC" />--%>
    </tr>
    <tr>
        <td>
            <table width="100%" border="0" cellspacing="0" cellpadding="0" id="tblGlobalTAStatus" runat="server">
                <tr>
                    <td style="">
                        <img id="imgBOM3" runat="server" src="~/TandAapproval/images/Plus1.png" visible="false" />
                        <asp:LinkButton ID="lnkViewTandA" runat="server" CssClass="blk-text" ForeColor="#ff7c00" Visible="false"
                            OnClick="lnkViewTNA_Click" Text="T & A Status"></asp:LinkButton>
                        <%--   <uc6:TnAStatus ID="TnAStatus" runat="server" />--%>
                        <asp:PlaceHolder ID="TnAStatusPHolder" runat="server"></asp:PlaceHolder>
                    </td>
                </tr>
                <tr>
                    <td class="blk-text" style="width: 14%;">
                        <%# Eval("OrderQty").ToString().Trim()%><img id="imgTrimStatus" runat="server" visible="false"
                            src="~/TandAapproval/images/Plus1.png" />
                        <asp:LinkButton ID="lnkTrimStatus" runat="server" Text="TriT & A Statusms Status" ForeColor="#ff7c00" Visible="false"
                            CssClass="blk-text" OnClick="lnkTrimStatus_Click"></asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td class="blk-text" style="width: 14%;">
                        <img id="imgFabricStatus" runat="server" src="~/TandAapproval/images/Plus1.png" visible="False" />
                        <asp:LinkButton ID="lnkFabricStatus" runat="server" CssClass="blk-text" ForeColor="#ff7c00"
                            Text="Fabric Status" OnClick="lnkFabricStatus_Click" Visible="False"></asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td class="blk-text" style="width: 14%;">
                        <img id="imgProdStatus" runat="server" src="~/TandAapproval/images/Plus1.png" visible="False" />
                        <asp:LinkButton ID="lnProdStatus" runat="server" CssClass="blk-text" ForeColor="#ff7c00"
                            Text="Production Status" OnClick="lnProdStatus_Click1" Visible="False"></asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td class="blk-text" style="width: 14%; padding-left: 3px">
                        <asp:Panel ID="PnlBOM" runat="server" Visible="false">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td class="style5" valign="top">
                                                    <asp:Panel ID="Panel1" runat="server">
                                                        <telerik:RadToolTipManager runat="server" AutoTooltipify="false" ID="RadToolTipProcess"
                                                            Animation="FlyIn" RelativeTo="Element" Width="400px" Height="450px" HideEvent=""
                                                            AutoCloseDelay="5000" Skin="Default" OnAjaxUpdate="OnAjaxUpdateProcess" RenderInPageRoot="true"
                                                            ManualClose="True">
                                                        </telerik:RadToolTipManager>
                                                        <telerik:RadToolTipManager runat="server" AutoTooltipify="false" ID="RadToolTipManager1"
                                                            Animation="FlyIn" RelativeTo="Element" Width="880px" Height="300px" HideEvent="LeaveTargetAndToolTip"
                                                            AutoCloseDelay="5000" Skin="Default" OnAjaxUpdate="OnAjaxUpdate" RenderInPageRoot="true">
                                                        </telerik:RadToolTipManager>

                                                        <telerik:RadGrid ID="GV_BOMFab" runat="server" AutoGenerateColumns="False" OnEditCommand="GV_BOMFab_EditCommand" OnInsertCommand="GV_BOMFab_InsertCommand" OnItemCommand="GV_BOMFab_ItemCommand" OnItemCreated="GV_BOMFab_ItemCreated" OnItemDataBound="GV_BOMFab_ItemDataBound" OnNeedDataSource="GV_BOMFab_NeedDataSource" OnUpdateCommand="GV_BOMFab_UpdateCommand" ShowFooter="true" ShowStatusBar="true" Skin="Office2007" Width="948px">
                                                            <HeaderContextMenu EnableTheming="True" Skin="Office2007">
                                                                <CollapseAnimation Duration="200" Type="OutQuint" />
                                                            </HeaderContextMenu>
                                                            <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                                                                <RowIndicatorColumn>
                                                                    <HeaderStyle Width="20px" />
                                                                </RowIndicatorColumn>
                                                                <ExpandCollapseColumn>
                                                                    <HeaderStyle Width="20px" />
                                                                </ExpandCollapseColumn>
                                                                <Columns>
                                                                    <telerik:GridEditCommandColumn UniqueName="EditCommandColumn"></telerik:GridEditCommandColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="FABRICNAME" FilterControlWidth="45px" HeaderText="FABRIC" UniqueName="FABRIC"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="PrintNAME" FilterControlWidth="45px" HeaderText="Print" UniqueName="Print"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="namedos" FilterControlWidth="45px" HeaderText="Colour" UniqueName="namedos"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="QUALITYNAME" FilterControlWidth="45px" HeaderText="QUALITY" UniqueName="QUALITY"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="width" FilterControlWidth="45px" HeaderText="width" UniqueName="width"></telerik:GridBoundColumn>
                                                                    <telerik:GridTemplateColumn HeaderText="Process Type">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="HProcessType" runat="server" CommandArgument='<%# Eval("ID")  %>' CommandName="ProcessType" CssClass="" Text='<%# Eval("ProcessType")  %>' /></ItemTemplate>
                                                                    </telerik:GridTemplateColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="fabric_type" FilterControlWidth="45px" HeaderText="Fabric Type" UniqueName="fabric_type"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="cutting_avg" FilterControlWidth="45px" HeaderText="Cutting Avg." UniqueName="cutting_avg"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="cutting_wastage" FilterControlWidth="45px" HeaderText="Cutting Wst." UniqueName="cutting_wastage"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="fabric_processed" FilterControlWidth="45px" HeaderText="To be process" UniqueName="fabric_processed"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="required_for" FilterControlWidth="45px" HeaderText="Required at" UniqueName="required_for"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="DaysType" FilterControlWidth="45px" HeaderText="Days Type" UniqueName="DaysType"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="FabricDays" FilterControlWidth="45px" HeaderText="RIH Days" UniqueName="FabricDays"></telerik:GridBoundColumn>
                                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="purchase_typeStr1" FilterControlWidth="45px" HeaderText="Purchase Type" UniqueName="purchase_typeStr1"></telerik:GridBoundColumn>
                                                                    <telerik:GridTemplateColumn HeaderText="SizeBreakUp">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="HSizeBreakUp" runat="server" CommandArgument='<%# Eval("ID")  %>' CommandName="SizeBreakUp" CssClass="" Text='<%# Eval("Size_Break")  %>' /></ItemTemplate>
                                                                    </telerik:GridTemplateColumn>
                                                                    <telerik:GridTemplateColumn HeaderText="BreakUp">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="HBreakUp" runat="server" CommandArgument='<%# Eval("key_number")  %>' CommandName="BreakUp" CssClass="" Text='<%# Eval("BreakUp")  %>' /><asp:HiddenField ID="keyNumber" runat="server" Value='<%# Eval("key_number")  %>' />
                                                                            <asp:HiddenField ID="Style_fab_acc_ID" runat="server" Value='<%# Eval("ID")  %>' />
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
                                                                <EditFormSettings>
                                                                    <EditColumn UniqueName="EditCommandColumn1"></EditColumn>
                                                                    <PopUpSettings Modal="true" />
                                                                </EditFormSettings>
                                                            </MasterTableView><ClientSettings>
                                                                <ClientEvents OnPopUpShowing="onPopUpShowing" OnRowDblClick="RowDblClick" />
                                                            </ClientSettings>
                                                            <FilterMenu EnableTheming="True">
                                                                <CollapseAnimation Duration="200" Type="OutQuint" />
                                                            </FilterMenu>
                                                        </telerik:RadGrid>
                                                    </asp:Panel>
                                                </td>
                                                <td valign="top">&nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <telerik:RadGrid ID="GV_BOMAcc" runat="server" AllowAutomaticUpdates="True" AllowFilteringByColumn="false" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" EnableViewState="False" GridLines="None" GroupingSettings-CaseSensitive="false" OnNeedDataSource="GV_BOMAcc_NeedDataSource" PagerStyle-Position="Top" PageSize="15" Skin="Office2007" Style="margin-bottom: 0px" Width="950px">
                                            <PagerStyle Mode="NextPrevAndNumeric" />
                                            <HeaderContextMenu EnableTheming="True">
                                                <CollapseAnimation Duration="200" Type="OutQuint" />
                                            </HeaderContextMenu>
                                            <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                                <CommandItemTemplate>
                                                    <div style="padding: 5px 5px;">Accessory Consumption </div>
                                                </CommandItemTemplate>
                                                <RowIndicatorColumn>
                                                    <HeaderStyle Width="20px" />
                                                </RowIndicatorColumn>
                                                <ExpandCollapseColumn>
                                                    <HeaderStyle Width="20px" />
                                                </ExpandCollapseColumn>
                                                <Columns>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="ACCESSORY" FilterControlWidth="45px" HeaderText="ACCESSORY" UniqueName="ACCESSORY"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="TYPE" FilterControlWidth="45px" HeaderText="TYPE" UniqueName="TYPE"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="SIZEs" FilterControlWidth="45px" HeaderText="SIZEs" UniqueName="SIZEs"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="NAME" FilterControlWidth="45px" HeaderText="Colour" UniqueName="NAME"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="consumption" FilterControlWidth="45px" HeaderText="Cons" UniqueName="consumption"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="consumption_on" FilterControlWidth="45px" HeaderText="Cons On" UniqueName="consumption_on"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="UNITS" FilterControlWidth="45px" HeaderText="Unit" UniqueName="UNITS"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="required_for" FilterControlWidth="45px" HeaderText="Required at" UniqueName="required_for"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="DaysType" FilterControlWidth="45px" HeaderText="Days Type" UniqueName="DaysType"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="AccessoryDays" FilterControlWidth="45px" HeaderText="RIH Days" UniqueName="AccessoryDays"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="purchase_typeStr1" FilterControlWidth="45px" HeaderText="Purchase Type" UniqueName="purchase_typeStr1"></telerik:GridBoundColumn>
                                                </Columns>
                                                <EditFormSettings>
                                                    <EditColumn UniqueName="EditCommandColumn1"></EditColumn>
                                                </EditFormSettings>
                                            </MasterTableView><GroupingSettings CaseSensitive="False" />
                                            <ClientSettings>
                                                <Selecting AllowRowSelect="True" />
                                            </ClientSettings>
                                            <FilterMenu EnableTheming="True">
                                                <CollapseAnimation Duration="200" Type="OutQuint" />
                                            </FilterMenu>
                                        </telerik:RadGrid>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button ID="Button2" runat="server" Text="Button" CssClass="Display" />
                                        <%-- <asp:Panel ID="PnlProcessType" runat="server" Width="360px" Visible="False">
                                            <div id="divProcessType" runat="server">
                                            </div>
                                        </asp:Panel>--%>
                                        <asp:Button ID="Button3" runat="server" Text="Button" CssClass="Display" />
                                        <%--   <asp:Panel ID="PnlBreakup" runat="server" Width="360px" Visible="False">
                                            <div id="div1" runat="server">
                                                 <uc2:FabricBreakup ID="FabricBreakup1" runat="server" />
                                            </div>
                                        </asp:Panel>--%>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td class="blk-text" style="width: 14%;">
                        <img id="imgFabAcc" runat="server" src="~/TandAapproval/images/Plus1.png" visible="false" />
                        <asp:LinkButton ID="LnkLeftOver" runat="server" CssClass="blk-text" ForeColor="#ff7c00" Visible="false"
                            Text="Left Over Inventory" OnClick="LnkLeftOver_Click"></asp:LinkButton>
                                <asp:PlaceHolder ID="StyleFabric_AccSummaryStatusPHolder" runat="server"></asp:PlaceHolder>
                        <%--<uc5:StyleFabric_AccSummaryStatus ID="StyleFabric_AccSummaryStatus1" runat="server" Visible="false" />--%>
                    </td>

                </tr>

            </table>
        </td>
    </tr>
</table>
<%--      </ContentTemplate>
</asp:UpdatePanel>
--%>
