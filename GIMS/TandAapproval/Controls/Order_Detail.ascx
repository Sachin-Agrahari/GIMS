<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_Order_Detail" Codebehind="Order_Detail.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<link type="text/css" href="../DrillDownReport/_assets/css/thickbox.css" rel="stylesheet" />

<link href="../css/main.css" rel="stylesheet" />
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

<asp:HiddenField ID="HKey_Number" runat="server" />

<%--<table style="width:100% ;font-size: small;" id="tblBom" runat="server" cssclass="blk-text" >--%>
<table style="width: 100%; font-size: small;" id="Table1" runat="server" cssclass="RadMenu_Office2007_item">

    <tr>
        <td style="width: 160px;" class="style3">Style
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblStyle" runat="server"></asp:Label>
        </td>
        <td style="width: 70px;" class="style3">Order-Qty
                      
        </td>
        <td class="style1" style="width: 70px; padding-left: 10px" colspan="2">

            <span style="float: right; padding-right: 20px">
                <asp:LinkButton ID="lblQty" runat="server" OnClick="lnkViewBOMGV_Click" ForeColor="Blue" />
                <asp:LinkButton ID="lblTQty" runat="server" OnClick="lnkViewBOMGV_Click" ForeColor="Blue"
                    Visible="False" /></span>

        </td>
        <td class="style1" style="width: 75px;">Cut Qty
        </td>
        <td class="style1" style="width: 75px; padding-left: 10px" colspan="2">
            <span style="float: right; padding-right: 83px">
                <asp:Label ID="LblCutQty" runat="server"></asp:Label></span>
        </td>
        <td rowspan="7" align="right" style="width: 280px">
            <asp:Image ID="imgStyle" runat="server" Height="140px" Width="140px" />
            &nbsp;<asp:Image ID="imgStyle2" runat="server" Height="140px" Width="140px" />
        </td>
    </tr>
    <tr>

        <td style="width: 160px;" class="style3">Description
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblDesc" runat="server"></asp:Label>
        </td>
        <td style="width: 70px;" class="style2">Shipped-Qty  
        </td>
        <td style="width: 45px;" class="style2">
            <span style="float: right; padding-right: 5px">
                <asp:LinkButton ID="lblShippedQty" runat="server" ForeColor="Blue"  OnClick="lblShippedQty_Click"/>
                <%# Eval("Shipped_Quantity").ToString().Trim()%>     </span>
        </td>
        <td style="width: 25px;" class="style2">
            <span style="float: right; padding-right: 5px">
                <asp:LinkButton ID="lnkbtn_ShippedPer" runat="server" Font-Underline="False" OnClick="lblShippedQty_Click"></asp:LinkButton></span></td>
        <td style="width: 70px;" class="style2">Shipped Qty</td>
        <td style="width: 40px; padding-left: 10px" class="style2">
            <span style="float: right; padding-right: 5px">
                <asp:LinkButton ID="lnkbtnShippedQty" runat="server" ForeColor="Blue" OnClick="lblShippedQty_Click" />
            </span>
        </td>
        <td style="width: 30px; padding-left: 10px" class="style2">
            <span style="float: right; padding-right: 5px">
                <asp:Label ID="CutPer" runat="server"></asp:Label></span>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Key Number
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblKeyNo" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="3">Age Group
        </td>
        <td class="style1" colspan="3">
            <asp:Label ID="lblAgeGro" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Buyer
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblBuyer" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="3">Brand
        </td>
        <td class="style1" colspan="3">
            <asp:Label ID="lblBrand" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Fabric
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblFabric" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="3">Quality
        </td>
        <td class="style1" colspan="3">
            <asp:Label ID="lblQuality" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Order Confirmed
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblOrderConf" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="3">Sampling
        </td>
        <td class="style1" colspan="3">
            <asp:Label ID="lblSampling" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Order Confirm T&amp;A Date
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblFabricOrder" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="3">Production
        </td>
        <td class="style1" colspan="3">
            <asp:Label ID="lblProd" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Delivery Date
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblDelDate" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="3">Avg. Rate
        </td>
        <td class="style1" colspan="3">
            <asp:Label ID="lblAvgRate" runat="server"></asp:Label>
        </td>

        <td class="style1" rowspan="3" style="padding-left: 5px">

            <asp:GridView ID="GVFabricColor" runat="server" AutoGenerateColumns="False" Width="100%">
                <Columns>
                    <asp:BoundField DataField="Fabric" HeaderText="Fabric">
                        <ItemStyle Width="125px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Color" HeaderText="Print/Color" />
                </Columns>
                <HeaderStyle BackColor="Silver" BorderColor="White" />
            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Lead Time/Available Days
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblTotalLead" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="3">SMV
                        <br />
        </td>
        <td class="style1" colspan="3">
            <asp:Label ID="lblsmv" runat="server"></asp:Label>
            <asp:Label ID="lblTarget" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Season
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblsea" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="3">Production Premises
        </td>
        <td class="style1" colspan="3">
            <asp:Label ID="lblProdPremises" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<div>

    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel2"
        TargetControlID="lblShippedQty" BackgroundCssClass="modalBackground" CancelControlID="Button1">
    </asp:ModalPopupExtender>
    <asp:Panel ID="Panel2" runat="server" Style="display: none; text-align: right">
        <asp:Button ID="Button1" runat="server" Text="X" BackColor="White" BorderColor="White"
            BorderStyle="None" OnClick="Button4_Click" Style="text-align: right" />
        <telerik:RadGrid ID="GVShippingDetails" runat="server" AutoGenerateColumns="False"
            ShowFooter="true" Skin="Vista" Style="margin-bottom: 0px; margin-left: 5px" Width="856px">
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
                    <telerik:GridBoundColumn DataField="invNo" HeaderText="Invoice No.">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="inv_Dt" HeaderText="Invoice Date">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Carriage" HeaderText="Shipped Mode">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Qty" HeaderText="Shipped Qty">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="gswt" HeaderText="Gross Wt.">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ntwt" HeaderText="Net Wt.">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="port_loading" HeaderText="Port of Loading">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="OwnVehicle" HeaderText="Own Vehicle">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="freight" HeaderText="Freight">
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


