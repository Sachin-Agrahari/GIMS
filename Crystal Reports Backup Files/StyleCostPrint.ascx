<%@ Control Language="C#" AutoEventWireup="true" EnableViewState="true" Inherits="TandAapproval_StyleCostPrintCTRL" CodeFile="StyleCostPrint.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<%@ Register Src="~/TandAapproval/Controls/DebitDetail.ascx" TagPrefix="uc1" TagName="DebitDetail" %>
<link rel="stylesheet" type="text/css" href="http://192.168.41.19:99/TandAapproval/css/NewStyle.css" />

<link rel="stylesheet" type="text/css" href="http://192.168.41.19:99/TandAapproval/css/WebResource_006.css" />
<link href="tooltipster-master/css/tooltipster.css" rel="stylesheet" />
<link href="tooltipster-master/css/themes/tooltipster-light.css" rel="stylesheet" />
<link href="tooltipster-master/css/themes/tooltipster-noir.css" rel="stylesheet" />
<link href="tooltipster-master/css/themes/tooltipster-punk.css" rel="stylesheet" />
<link href="tooltipster-master/css/themes/tooltipster-shadow.css" rel="stylesheet" />
<script src="tooltipster-master/js/jquery.tooltipster.js"></script>
<script src="tooltipster-master/js/jquery.tooltipster.min.js"></script>

<script type="text/javascript">
    function CheckAll(obj) {
        var list = document.getElementById("<%=dl_Costing.ClientID%>");
        var chklist = list.getElementsByTagName("input");
        for (var i = 0; i < chklist.length; i++) {
            if (chklist[i].type == "checkbox" && chklist[i] != obj) {
                chklist[i].checked = obj.checked;
            }
        }
    }

</script>

<style type="text/css">
    .styleCL {
        text-align: Left;
        font-family: Raavi;
        font-size: small;
        padding-left: 10px;
    }

    .none {
        display: none;
    }

    .GridRow {
        font: 12px "segoe ui",arial,sans-serif;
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

    .style15 {
        text-align: Right;
        /*width: 83px;*/
    }

    .div {
        word-spacing: -3px;
        letter-spacing: -3px;
    }

    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }
</style>
<style type="text/css">
    /*@media print {
        a {
            display: none;
        }
    }*/
</style>



<div id="DivPop" runat="server">


    <asp:HiddenField ID="Key_Number" runat="server" />
    <asp:HiddenField ID="HeadData" runat="server" />
    <table>
        <tr>
            <td style="width: 200px; font-family: 'Calibri'; color: gray">
                <%--<asp:CheckBox ID="ChkSelectAll" runat="server" Text="Select All" OnCheckedChanged="ChkSelectAll_CheckedChanged" AutoPostBack="true" />--%>
                <asp:CheckBox ID="ChkSelectAll" runat="server" onclick="CheckAll(this);" />
            </td>
            <%-- <td style="width:500px;text-align:right" >
             Select Premises  <asp:DropDownList ID="DDL_Premisis" runat="server" Width="100px" OnSelectedIndexChanged="DDL_Premisis_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList></td>--%>
            <td style="width: 900px">
                <asp:ImageButton ID="BtnCompare" runat="server" ImageUrl="../images/Compare.png" Height="50px" Width="150px" CommandName="Compare"
                    OnClick="BtnCompare_Click" ImageAlign="Right" />
                <asp:ImageButton ID="BtnPrint" runat="server" ImageUrl="../images/printerImage.jpg"
                    Height="25px" Width="25px" OnClientClick="javascript:window.print();" ImageAlign="Right" />
            </td>


        </tr>
    </table>

    <telerik:RadGrid ID="RadGrid1" runat="server" Skin="Vista" Visible="false">
        <HeaderContextMenu EnableTheming="True">
            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
        </HeaderContextMenu>
        <MasterTableView>
            <RowIndicatorColumn>
                <HeaderStyle Width="20px"></HeaderStyle>
            </RowIndicatorColumn>
            <ExpandCollapseColumn>
                <HeaderStyle Width="20px"></HeaderStyle>
            </ExpandCollapseColumn>
        </MasterTableView>
        <FilterMenu EnableTheming="True">
            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
        </FilterMenu>
    </telerik:RadGrid>

    <asp:DataList ID="dl_Costing" runat="server" CellPadding="0" ForeColor="#333333"
        RepeatColumns="1" RepeatDirection="Vertical" OnItemCommand="dl_Costing_ItemCommand" ShowFooter="true"
        OnItemDataBound="dl_Costing_ItemDataBound"
        OnSelectedIndexChanged="dl_Costing_SelectedIndexChanged">

        <ItemTemplate>
            <table>
                <tr>
                    <td>
                        <table class="MasterTable_Vista" runat="server" rules="cols" id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00"
                            style="border: 1px solid #0489B1; border-collapse: collapse; table-layout: auto; empty-cells: show;"
                            cellspacing="0" border="1">
                            <colgroup>
                                <col>
                                <col>
                                <col>
                                <col>
                                <col>
                                <col>
                                <col>
                                <col>
                                <col>
                            </colgroup>
                            <thead>
                                <tr>
                                    <th id="HDR" runat="server" scope="col" style="border-style: none" colspan="2">
                                        <%--<asp:CheckBox ID="ChkSelect" runat="server" />--%>
                                        <asp:HiddenField ID="HFKeyNumber" runat="server" Value='<%# Eval("Key_number") %>' />
                                    </th>
                                    <th scope="col" class="GridHeader_Vista">&nbsp;
                                    </th>
                                    <th scope="col" class="GridHeader_Vista" style="font-weight: bold;">
                                        <table style="text-align: center; width: 90px;">
                                            <colgroup>
                                                <col>
                                                <col>
                                            </colgroup>
                                            <tbody>
                                                <tr>
                                                    <td colspan="2">As Per Costing
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50px; padding-right: 5px;" align="right">Value
                                                    </td>
                                                    <td style="width: 40px; padding-right: 5px;" align="right">%
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </th>
                                    <th scope="col" class="GridHeader_Vista" style="font-weight: bold;">
                                        <table style="text-align: center; width: 90px;">
                                            <colgroup>
                                                <col>
                                                <col>
                                            </colgroup>
                                            <tbody>
                                                <tr>
                                                    <td colspan="2">Allocated
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50px; padding-right: 5px;" align="right">Value
                                                    </td>
                                                    <td style="width: 40px; padding-right: 5px;" align="right">%
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </th>
                                    <th scope="col" class="GridHeader_Vista" style="font-weight: bold;">
                                        <table style="text-align: center; width: 90px;">
                                            <tbody>
                                                <tr>
                                                    <td colspan="2">Actual
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50px; padding-right: 5px;" align="right">Value
                                                    </td>
                                                    <td style="width: 40px; padding-right: 5px;" align="right">%
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </th>
                                    <th scope="col" class="GridHeader_Vista" style="font-weight: bold; text-align: center;"
                                        colspan="3">
                                        <table style="text-align: center; width: 160px;">
                                            <tbody>
                                                <tr>
                                                    <td colspan="2"></td>
                                                </tr>
                                                <tr>
                                                    <%-- <td style="width: 60px">As Per</td>
                                        <td style="width: 60px;padding-left: 25px" align="left""> DPR</td>--%>
                                                    <td>
                                                        <table style="width: 100%">
                                                            <tr>
                                                                <td>As Per DPR
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 60px; text-align: right">Expected End Date
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </th>
                                    <th scope="col" class="GridHeader_Vista" style="font-weight: bold; text-align: center;"
                                        colspan="3">Export Sale & Cost Comparison
                        <table style="width: 100%">
                            <tr>
                                <td style="width: 20%; text-align: right">&nbsp;</td>
                                <td style="width: 50%; text-align: right">Per (PCS)</td>
                                <td style="width: 30%; text-align: right">Value<br />
                                    (in lac)</td>
                            </tr>
                        </table>
                                    </th>

                                </tr>
                            </thead>
                            <tbody>
                                <tr class="GridRow_Vista">

                                    <td id="TDR1" runat="server" style="font-weight: bold; width: 115px" rowspan="5">
                                        <asp:CheckBox ID="ChkSelect" runat="server" />
                                        <asp:ImageButton ID="ImageButton2" runat="server" CommandName="KeyDetail" AlternateText="Image Not Found"
                                            CommandArgument='<%# Eval("KeyValue") %>' Height="116px" Width="110px"
                                            ImageUrl='<%# DataBinder.Eval(Container.DataItem, "SpecSheetID","getBOMimg.aspx?id={0}") %>'
                                            OnClick="ImageButton2_Click" />
                                    </td>
                                    <td id="TDR2" runat="server" class="GridRow_Vista" style="font-weight: bold; width: 200px;" rowspan="5">
                                        <div style="width: 180px; align-content: center" id="div_Graph" runat="server" class="div">
                                            <span style="text-align: center" class="span">
                                                <asp:LinkButton ID="LblGreen" runat="server" BackColor="#61c419" Height="20px" Font-Underline="false" CommandName="Green" CommandArgument='<%# Eval("Key_number") %>' ToolTip='<%# Eval("Green") %>'></asp:LinkButton></span>
                                            <span style="text-align: center" class="span">
                                                <asp:LinkButton ID="LblOrange" runat="server" BackColor="#FFA500" Height="20px" Font-Underline="false" CommandName="Orange" CommandArgument='<%# Eval("Key_number") %>' ToolTip='<%# Eval("Orange") %>'></asp:LinkButton></span>
                                            <span style="text-align: center" class="span">
                                                <asp:LinkButton ID="LblRed" runat="server" BackColor="#ED2C12" Height="20px" Font-Underline="false" CommandName="Red" CommandArgument='<%# Eval("Key_number") %>' ToolTip='<%# Eval("Red") %>'></asp:LinkButton></span>
                                        </div>

                                        <div style="height: 12px">

                                            <asp:Label ID="Label5" runat="server" ToolTip='<%# Bind("MerchuserMail") %>' Text='<%# Bind("PMerchant") %>' ForeColor="#0099cc"></asp:Label>
                                            /
                                            <asp:Label ID="Label2" runat="server" ToolTip='<%# Bind("ProduserMail") %>' Text='<%# Bind("SMerchant") %>' ForeColor="Blue"></asp:Label>
                                        </div>
                                        <div style="height: 12px">
                                            Buyer Name :
                                                        <asp:Label ID="lbl_Name" runat="server" Text='<%# Bind("BuyerAlias") %>'></asp:Label>
                                            <asp:Label ID="lbl_ShippedStatusValue" runat="server" Text='<%# Bind("shippedstatus") %>' Visible="false"></asp:Label>
                                        </div>
                                        <div style="height: 12px; width: 179px;">
                                            Brand :
                                                        <asp:Label ID="sd" runat="server" Text='<%# Eval("Brand").ToString().Trim()%>' />
                                        </div>
                                        <div style="height: 12px; width: 186px;">
                                            StyleNo :
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("StyleNo").ToString().Trim()%>' />
                                        </div>

                                        <div style="height: 12px; width: 150px;">
                                            Key Number :
                                                        <asp:Label ID="Label3" runat="server" Text='<%# Eval("Key_Number").ToString().Trim()%>' />
                                        </div>

                                        <div style="height: 12px; width: 150px;">
                                            Des. :
                                                        <asp:Label ID="Label4" runat="server" Text='<%# Eval("long_description").ToString().Trim()%>' />
                                        </div>
                                        <div style="height: 12px; width: 150px;">
                                            Ord / Cut :
                                             <asp:Label ID="Lblorder" runat="server" Text=' <%# Eval("Quantity").ToString().Trim()%>'></asp:Label>
                                            /
                                             <asp:Label ID="LblCut" runat="server" Text=''></asp:Label>

                                        </div>
                                        <div style="height: 12px">
                                            Ship / Shipped Dt : 
                                                      
                                        <asp:Label ID="lblShipped_Quantity" runat="server" Text='<%# Eval("Shipped_Quantity").ToString().Trim()%>' ForeColor='<%# Eval("ShippedStatus").ToString().Trim() == "1" ? System.Drawing.Color.Green : System.Drawing.Color.Black %>' />
                                            / <%# Eval("Final_Ship_Date") %>
                                        </div>
                                        <div style="height: 12px;" runat="server" visible='<%# Eval("Cancelled_Qty").ToString().Trim() == "0" || Eval("Cancelled_Qty").ToString().Trim() == "" ? false : true %>' >
                                            Cancelled Qty :                                                       
                                            <asp:Label ID="lblCancelledQty" runat="server" Text='<%# Eval("Cancelled_Qty").ToString().Trim()%>' />
                                        </div>
                                        <div style="height: 12px"> 
                                            Del. :
                                                        <%# Eval("DDate")%>
                                        </div>
                                        <div style="height: 12px; margin-right: auto">
                                            <span style="color: #0099cc"><%# Eval("CompCode")%> </span>/ <span style="color: blue"><%# Eval("pREMISES")%></span>
                                        </div>

                                        <div style="height: 12px; width: 150px;">
                                            Extra Ship Qty :
                                             <asp:Label ID="lblExtraShipQty" runat="server"></asp:Label>


                                        </div>
                                    </td>
                                    <td class="GridHeader_Vista" style="font-weight: bold;">Fabric
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl03_ctl00_LbBudgeted">
                                                <asp:Label ID="LblFabricBudgeted" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("FabricBudgeted").ToString().Trim(),1)%>'></asp:Label>
                                                <%--<%# Eval("FabricBudgeted").ToString().Trim()%>--%></span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl03_ctl00_LbBudPer">
                                                <%# GBmethod.ConvertToFloat(Eval("FabricBPer").ToString().Trim(),1)%></span>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl03_ctl00_LbAllocated">
                                                <%# GBmethod.ConvertToFloat(Eval("FabricAllocate").ToString().Trim(),1)%></span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl03_ctl00_LbAllocateper">
                                                <%# GBmethod.ConvertToFloat(Eval("FabricAlPer").ToString().Trim(),1)%></span>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl03_ctl00_LbActual">
                                                <asp:LinkButton ID="lnkFabric" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("FabricActual").ToString().Trim(),1)%>'
                                                    CommandName="FabricActual" CommandArgument='<%# Eval("Key_number") %>' />
                                            </span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">

                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl03_ctl00_LbActualPr">

                                                <asp:LinkButton ID="LinkButton1" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("FabricPerRate").ToString().Trim(),1)%>'
                                                    CommandName="FabricActual" CommandArgument='<%# Eval("Key_number") %>' />
                                            </span>

                                        </div>
                                    </td>

                                    <td>Cut
                                    </td>
                                    <td style="width: 50px; padding-right: 2px" align="right">
                                        <%--<asp:Label ID="lblProdCut" runat="server" Text="0" Style="text-align: right"></asp:Label> --%>
                                        <asp:LinkButton ID="lblProdCut" runat="server" Text="0" Style="text-align: right" OnClick="lblProdCut_Click" CommandArgument='<%# Eval("Key_number") %>'></asp:LinkButton>
                                    </td>
                                    <td style="width: 60px; padding-right: 2px" align="right">
                                        <asp:LinkButton ID="lnkbtnFab_ExDate" runat="server" Style="text-align: center"></asp:LinkButton>
                                        <asp:Label ID="lblBookingRate" runat="server"></asp:Label>
                                    </td>

                                    <td align="right">
                                        <asp:Label ID="lblAvg_rate" runat="server" Visible="false" Text='<%# Eval("Avg_Rate") %>'></asp:Label>
                                        <asp:Label ID="lblCurrency_Type" runat="server" Visible="false" Text='<%# Eval("Currency_Type") %>'></asp:Label>
                                        <asp:Label ID="lblECurr_Conv" runat="server" Visible="false" Text='<%# Eval("ECurr_Conv") %>'></asp:Label>

                                        <asp:Label ID="lblFOB" runat="server" Text=""></asp:Label>
                                        <%--         <%# GBmethod.ConvertToFloat(Eval("Avg_Rate").ToString().Trim(),1)%>
                                        <%# Eval("Currency_Type").ToString().Trim()%>
                                        @<%# GBmethod.ConvertToFloat(Eval("ECurr_Conv").ToString().Trim(),1)%>--%>                                                  

                                    </td>
                                    <td style="text-align: right; padding-right: 2px">
                                        <asp:Label ID="lblTCost" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("TCost").ToString().Trim(),1)%>'>
                                        </asp:Label>

                                    </td>
                                    <%--<td style="padding-right: 2px" align="right" >--%>
                                    <td style="width: 50px; text-align: right; padding-right: 10px">
                                        <asp:Label ID="LblValueFabric" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="GridRow_Vista" id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00__0">
                                    <td class="GridHeader_Vista" style="font-weight: bold;">Accessory
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">

                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl04_lnBudgeted" style="text-align: right">
                                                <asp:Label ID="LblAccessoryBudgeted" runat="server" Text=' <%# GBmethod.ConvertToFloat(Eval("AccessoryBudgeted").ToString().Trim(),1)%>'></asp:Label>
                                                <%--  <%# Eval("AccessoryBudgeted").ToString().Trim()%>--%></span>

                                        </div>

                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">

                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl04_lnBud Per" style="text-align: right">
                                                <%# GBmethod.ConvertToFloat(Eval("AccBPer").ToString().Trim(),1)%></span>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl04_lnAllocated">
                                                <%# Eval("AccessoryAllocate").ToString().Trim()%></span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl04_lnAllocateper">
                                                <%# GBmethod.ConvertToFloat(Eval("AccAlPer").ToString().Trim(),1)%></span>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">

                                            <asp:LinkButton ID="LnkAccessoryActual" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("AccessoryActual").ToString().Trim(),1)%>'
                                                CommandName="Accessory" CommandArgument='<%# Eval("Key_number")%>' />

                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <asp:LinkButton ID="LnkFabricActual" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("AccessoryRATE").ToString().Trim(),1)%>'
                                                CommandName="Accessory" CommandArgument='<%# Eval("Key_number") %>' />
                                        </div>
                                    </td>
                                    <td>Sew
                                    </td>
                                    <td style="width: 50px; padding-right: 2px" align="right">
                                        <%-- <asp:Label ID="lblProdSew" runat="server" Text="0" Style="text-align: right"></asp:Label>--%>
                                        <asp:LinkButton ID="lblProdSew" runat="server" Text="0" Style="text-align: right" CommandArgument='<%# Eval("Key_number") %>' OnClick="lblProdSew_Click"></asp:LinkButton>
                                    </td>
                                    <td style="width: 60px; padding-right: 2px" align="right">
                                        <asp:LinkButton ID="lnkbtnAcc_ExDate" runat="server" Text='<%# Eval("PlanDate").ToString().Trim()%>' Style="text-align: center"></asp:LinkButton>
                                    </td>


                                    <td style="padding-right: 2px" align="right">Cost</td>
                                    <td style="text-align: right; padding-right: 2px">
                                        <asp:Label ID="lblShippd" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("TActual").ToString().Trim(),2)%>'
                                            Style="text-align: right"></asp:Label>

                                    </td>
                                    <td style="padding-right: 10px" align="right">
                                        <asp:Label ID="LblvalueCost" runat="server"></asp:Label>

                                    </td>
                                </tr>
                                <tr class="GridAltRow_Vista" id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00__1">
                                    <td class="GridHeader_Vista" style="font-weight: bold;">Production
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl06_lnBudgeted" style="text-align: right">
                                                <asp:Label ID="LblProductionBudgeted" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("ProductionBudgeted ").ToString().Trim(),1)%>'></asp:Label>
                                            </span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl06_lnBudPer" style="text-align: right">
                                                <%#GBmethod.ConvertToFloat(Eval("ProdBPer").ToString().Trim(),1)%></span>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl06_lnAllocated">
                                                <%# GBmethod.ConvertToFloat(Eval("ProductionAllocate").ToString().Trim(),1)%></span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl06_lnAllocateper">
                                                <%# GBmethod.ConvertToFloat(Eval("ProdAlPer").ToString().Trim(),1)%></span>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <asp:LinkButton ID="LnkProductionActual" runat="server" Text=' <%# GBmethod.ConvertToFloat(Eval("ProductionActual").ToString().Trim(),1)%>'
                                                CommandName="Production" CommandArgument='<%# Eval("Key_number") %>' />
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">

                                            <asp:LinkButton ID="LnkProduction" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("productionRate").ToString().Trim(),1)%>'
                                                CommandName="Production" CommandArgument='<%# Eval("Key_number") %>' />
                                        </div>
                                    </td>
                                    <td>Finish
                                    </td>
                                    <td style="width: 50px; padding-right: 2px" align="right">
                                        <%-- <asp:Label ID="lblProdFin" runat="server" Text="0" Style="text-align: right"></asp:Label>--%>
                                        <asp:LinkButton ID="lblProdFin" runat="server" Text="0" Style="text-align: right" CommandArgument='<%# Eval("Key_number") %>' OnClick="lblProdFin_Click"></asp:LinkButton>
                                    </td>
                                    <td style="width: 60px; padding-right: 2px" align="right">
                                        <asp:LinkButton ID="lnkbtnProd_ExDate" runat="server" Style="text-align: center"></asp:LinkButton>
                                    </td>


                                    <td style="padding-right: 2px" align="right">
                                        <%# GBmethod.ConvertToFloat(Eval("Discount").ToString().Trim(),0) == "0" ? "" : "Discount" %>
                                    </td>
                                    <td style="text-align: right; padding-right: 2px"></td>
                                    <td style="padding-right: 10px" align="right">

                                        <asp:LinkButton ID="lblDiscount" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Discount").ToString().Trim(),0) %>'
                                            Style="text-align: right" CommandArgument='<%# Eval("Key_number") %>' OnClick="lnkbnt_Discount_Click"
                                            Visible='<%# GBmethod.ConvertToFloat(Eval("Discount").ToString().Trim(),0) == "0" ? false : true %>'></asp:LinkButton>

                                        <%--  <asp:Label ID="lblDiscount" runat="server"  Text='<%# GBmethod.ConvertToFloat(Eval("Discount").ToString().Trim(),0) %>' 
                                             Visible='<%# GBmethod.ConvertToFloat(Eval("Discount").ToString().Trim(),0) == "0" ? false : true %>'   ></asp:Label>--%>
                                    </td>
                                </tr>
                                <tr class="GridRow_Vista" id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00__2">
                                    <td class="GridHeader_Vista" style="font-weight: bold;">Other
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl08_lnBudgeted" style="text-align: right">
                                                <asp:Label ID="LblOtherBudgeted" runat="server" Text=' <%# GBmethod.ConvertToFloat(Eval("OtherBudgeted ").ToString().Trim(),1)%>'></asp:Label>
                                            </span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl08_lnBudPer" style="text-align: right">
                                                <%# GBmethod.ConvertToFloat(Eval("OtherBPer").ToString().Trim(),1)%>
                                            </span>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl08_lnAllocated">
                                                <%#GBmethod.ConvertToFloat(Eval("OtherAllocate").ToString().Trim(),1)%></span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl08_lnAllocateper">
                                                <%# GBmethod.ConvertToFloat(Eval("OtherAlPer").ToString().Trim(),1)%></span>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">


                                            <asp:LinkButton ID="LnkOtherActual" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("OtherActual").ToString().Trim(),1)%>'
                                                CommandName="OtherActual" CommandArgument='<%# Eval("Key_number") %>' />
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <asp:LinkButton ID="LnkOtherActual1" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("OtherRate").ToString().Trim(),1)%>'
                                                CommandName="OtherActual" CommandArgument='<%# Eval("Key_number") %>' />
                                        </div>
                                    </td>
                                    <td>Pack
                                    </td>
                                    <td style="width: 50px; padding-right: 2px" align="right">
                                        <%--  <asp:Label ID="lblProdPack" runat="server" Text="0" Style="text-align: right"></asp:Label>--%>
                                        <asp:LinkButton ID="lblProdPack" runat="server" Text="0" Style="text-align: right" CommandArgument='<%# Eval("Key_number") %>' OnClick="lblProdPack_Click"></asp:LinkButton>
                                    </td>
                                    <td style="width: 60px; padding-right: 2px" align="right">
                                        <asp:LinkButton ID="lnkbtnOther_ExDate" runat="server" Style="text-align: center"></asp:LinkButton>
                                    </td>


                                    <td style="padding-right: 2px" align="right">Net
                                    </td>
                                    <td style="text-align: right; padding-right: 2px">
                                        <asp:Label ID="lblNProfit" runat="server" Style="text-align: right"></asp:Label>
                                    </td>
                                    <td style="padding-right: 10px" align="right">
                                        <asp:Label ID="LblCostnetvalue" runat="server"></asp:Label>
                                    </td>
                                </tr>

                                <tr class="GridAltRow_Vista" id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00__3">
                                    <td class="GridHeader_Vista" style="font-weight: bold;">Total
                                    </td>
                                    <td style="font-weight: bold;">
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl10_lnBudgeted" style="text-align: right">
                                                <asp:Label ID="lblTBud" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("TBudgeted").ToString().Trim(),1)%>'
                                                    Style="text-align: right"></asp:Label></span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl10_lnBudPer" style="text-align: right">
                                                <asp:Label ID="lblTBudP" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("TBudgetPer").ToString().Trim(),1)%>'
                                                    Style="text-align: right"></asp:Label>
                                            </span>
                                        </div>
                                    </td>
                                    <td style="font-weight: bold;">
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <asp:Label ID="lblTAcc" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("TAllocate").ToString().Trim(),1)%>'
                                                Style="text-align: right"></asp:Label>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl10_lnAllocateper">
                                                <asp:Label ID="lblTAccP" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("TAllocatePer").ToString().Trim(),1)%>'
                                                    Style="text-align: right"></asp:Label></span>
                                        </div>
                                    </td>
                                    <td style="font-weight: bold;">
                                        <div style="padding-left: 0px; text-align: right; width: 46px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl10_lnActual">
                                                <asp:Label ID="lblTAct" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("TActual").ToString().Trim(),1)%>'
                                                    Style="text-align: right"></asp:Label>
                                            </span>
                                        </div>
                                        <div style="padding-left: 5px; text-align: right; width: 40px; float: left;">
                                            <span id="ctl00_ContentPlaceHolder1_GVBudSummary_ctl00_ctl10_lnActualPr">
                                                <asp:Label ID="lblTActP" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("TActualPer").ToString().Trim(),1)%>'
                                                    Style="text-align: right"> </asp:Label></span>
                                        </div>
                                    </td>
                                    <td>Ship 
                                    </td>
                                    <td style="width: 50px; padding-right: 2px" align="right">
                                        <asp:Label ID="lblShipQty" runat="server" Text='<%# Eval("Shipped_Quantity").ToString().Trim()%>' Style="text-align: right" Visible="false"></asp:Label>
                                        <asp:LinkButton ID="lnkbnt_ShipQty" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Shipped_Quantity").ToString().Trim(),0)%>'
                                            Style="text-align: right" CommandArgument='<%# Eval("Key_number") %>' OnClick="lnkbnt_ShipQty_Click"></asp:LinkButton>

                                    </td>
                                    <td style="width: 60px; padding-right: 2px" align="right">
                                        <asp:LinkButton ID="lnkbtnTotal_ExDate" runat="server" Style="text-align: center"></asp:LinkButton>
                                    </td>


                                    <td style="padding-right: 2px" align="right">Net % / LeftOver </td>
                                    <td align="right">

                                        <asp:Label ID="lblProfitPer" runat="server" Style="text-align: right"></asp:Label>
                                    </td>
                                    <td style="width: 30px; padding-right: 10px" align="right">
                                        <asp:LinkButton ID="LblLeftOver" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("LeftOverAmt").ToString().Trim(),2)%>' OnClick="LblLeftOver_Click"></asp:LinkButton>

                                    </td>
                                </tr>

                                <tr class="GridAltRow_Vista">
                                    <td></td>
                                    <td colspan="11">
                                        <div id="Divremark" runat="server">
                                            <asp:Label ID="lbl_Remark" runat="server" Text='<%# Eval("Remark")%>  ' />
                                        </div>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>

                    <td style="vertical-align: top" id="td_OtherDebit" runat="server" visible="false">Other Debit
                                <br />
                        <uc1:DebitDetail ID="DebitDetail1" runat="server" />
                    </td>
                </tr>


            </table>
        </ItemTemplate>
        <FooterStyle HorizontalAlign="Right" />
        <FooterTemplate>

            <table id="tblFooter" runat="server" style="text-align: left; width: 150px; height: 80px" class="GridRow">
                <tbody>
                    <tr>
                        <td style="width: 40%">
                            <asp:Label ID="LblSale" runat="server" Text="Sale"></asp:Label>
                        </td>
                        <td style="width: 10%">:-</td>
                        <td style="width: 50%; text-align: right; padding-right: 10px">
                            <asp:Label ID="LblTotalSale" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 40%;">
                            <asp:Label ID="LblCost" runat="server" Text="Cost"></asp:Label>
                        </td>
                        <td style="width: 10%;">:-</td>
                        <td style="width: 50%; text-align: right; padding-right: 10px">
                            <asp:Label ID="LblTotalCost" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 40%;">
                            <asp:Label ID="LblNet" runat="server" Text="Net"></asp:Label>
                        </td>
                        <td style="width: 10%;">:-</td>
                        <td style="width: 50%; text-align: right; padding-right: 10px">
                            <asp:Label ID="LblTotalnet" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 40%;">
                            <asp:Label ID="LblNetPer" runat="server" Text="Net %"></asp:Label>
                        </td>
                        <td style="width: 10%;">:-</td>
                        <td style="width: 50%; text-align: right; padding-right: 10px">
                            <asp:Label ID="LblTotalnetnetPer" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 40%;">
                            <asp:Label ID="LblLeft" runat="server" Text="LeftOver"></asp:Label>
                        </td>
                        <td style="width: 10%;">:-</td>
                        <td style="width: 50%; text-align: right; padding-right: 10px">
                            <asp:Label ID="LblTotalLeftOver" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                </tbody>
            </table>

        </FooterTemplate>

    </asp:DataList>

    <asp:Button ID="Button2" runat="server" Text="X" BackColor="White" BorderColor="White" CssClass="none"
        BorderStyle="None" Style="text-align: right" />
    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel2"
        TargetControlID="Button2" BackgroundCssClass="modalBackground" CancelControlID="Button1">
    </asp:ModalPopupExtender>
    <asp:Panel ID="Panel2" runat="server" Style="display: none; text-align: right">
        <asp:Button ID="Button1" runat="server" Text="X" BackColor="White" BorderColor="White"
            BorderStyle="None" Style="text-align: right" />
        <telerik:RadGrid ID="GVShippingDetails" runat="server" AutoGenerateColumns="False"
            ShowFooter="true" Skin="Vista" Style="margin-bottom: 0px; margin-left: 5px" Width="856px" ClientSettings-Scrolling-AllowScroll="true">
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
                    <telerik:GridBoundColumn DataField="invNo" HeaderText="Invoice No." ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <%--       <telerik:GridBoundColumn DataField="inv_Dt" HeaderText="Invoice Date">
                    </telerik:GridBoundColumn>--%>
                    <telerik:GridBoundColumn DataField="Ch_ord_no" HeaderText="Challan Order No" ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CH_ord_DT" HeaderText="Challan Order Date" ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="InvNo" HeaderText="Invoice No." ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Jobber" HeaderText="Jobber" ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Rate" HeaderText="Rate" ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Curr" HeaderText="Jobber" ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Qty" HeaderText="Qty" HeaderStyle-HorizontalAlign="Right" FooterText="Total : " Aggregate="Sum">
                    </telerik:GridBoundColumn>
                </Columns>
                <HeaderStyle Font-Bold="true" />
                <FooterStyle Font-Bold="true" />
            </MasterTableView>
            <FilterMenu Skin="Telerik" EnableTheming="True">
                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
            </FilterMenu>
        </telerik:RadGrid>
    </asp:Panel>

    <br />

    <asp:Button ID="Button3" runat="server" Text="X" BackColor="White" BorderColor="White" CssClass="none"
        BorderStyle="None" Style="text-align: right" />
    <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" PopupControlID="Panel1"
        TargetControlID="Button3" BackgroundCssClass="modalBackground" CancelControlID="Button4">
    </asp:ModalPopupExtender>
    <asp:Panel ID="Panel1" runat="server" Style="display: none; text-align: right">
        <asp:Button ID="Button4" runat="server" Text="X" BackColor="White" BorderColor="White"
            BorderStyle="None" Style="text-align: right" />
        <telerik:RadGrid ID="GvDiscountDetails" runat="server" AutoGenerateColumns="False"
            ShowFooter="true" Skin="Vista" Style="margin-bottom: 0px; margin-left: 5px" Width="856px" ClientSettings-Scrolling-AllowScroll="true">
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
                    <telerik:GridBoundColumn DataField="invNo" HeaderText="Invoice No." ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="invdt" HeaderText="Invoice Dt." ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Qty" HeaderText="Qty" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:F0}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Rate" HeaderText="Rate" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:F2}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Curr" HeaderText="Curr" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:F2}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Conv_Rate" HeaderText="Conv rate" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:F2}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Value" HeaderText="Invoice Value (INR)" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:F2}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Type" HeaderText="Type" ItemStyle-HorizontalAlign="Left">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Discount_remarks" HeaderText="Discount Type" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:F2}">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Discount" HeaderText="Discount" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:F2}">
                    </telerik:GridBoundColumn>
                </Columns>
                <HeaderStyle Font-Bold="true" />
                <FooterStyle Font-Bold="true" />
            </MasterTableView>
            <FilterMenu Skin="Telerik" EnableTheming="True">
                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
            </FilterMenu>
        </telerik:RadGrid>
    </asp:Panel>

</div>
