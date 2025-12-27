<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Popup_LinePlan_SketchPopupStyle" CodeBehind="LinePlan_SketchPopup.aspx.cs" %>

<%--<%@ Register Src="~/TandAapproval/StyleCostPrint.ascx" TagPrefix="uc1" TagName="StyleCostPrint" %>--%>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/CommonControl.js"></script>

    <style type="text/css">
        .auto-style1 {
            height: 21px;
        }

        .auto-style2 {
            font-size: small;
            height: 40px;
        }

        .auto-style3 {
            height: 19px;
        }
        /*.auto-style4 {
            height: 40px;
        }*/
    </style>

    <script type="text/javascript">

        $(document).ready(function () {

            $("#ddl_Unshipped_Order").change(function () {
                var Unshipped_Order = $("#ddl_Unshipped_Order").find("option:selected").val();
                if (Unshipped_Order == "PREMISES WISE") {
                    var url = "/ShippedOrders/Graph/UnShippedOrders/Default.aspx?Mode=&PopupEnable=1";
                    window.open(url, 'Unshipped_Order'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "BUYER WISE") {
                    var url = "/ShippedOrders/Graph/UnShippedOrders/Default.aspx?Mode=BUYERWISE&PopupEnable=1";
                    window.open(url, 'Unshipped_Order'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "PD MERCHANT WISE") {
                    var url = "/ShippedOrders/Graph/UnShippedOrders_MerchantWise/Default.aspx?Mode=MERCHANTWISE&PopupEnable=1";
                    window.open(url, 'Unshipped_Order'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                $("#ddl_Unshipped_Order").val("0").find("option:selected");
            });

            $("#ddl_Sales_Graph").change(function () {
                var Unshipped_Order = $("#ddl_Sales_Graph").find("option:selected").val();

                if (Unshipped_Order == "PREMISES WISE") {
                    var url = "/ShippedOrders/Graph/SalesGraph/Default.aspx?Mode=Premises&PopupEnable=1";
                    window.open(url, 'Sales_Graph'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "BUYER WISE") {
                    var url = "/ShippedOrders/Graph/SalesGraph/Default.aspx?Mode=Buyer&PopupEnable=1";
                    window.open(url, 'Sales_Graph'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "PD MERCHANT WISE") {
                    var url = "/ShippedOrders/Graph/SalesGraph/Default.aspx?Mode=PD&PopupEnable=1";
                    window.open(url, 'Sales_Graph'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                $("#ddl_Sales_Graph").val("0").find("option:selected");
            });

            $("#ddl_ANALYSIS_GRAPH").change(function () {
                var Unshipped_Order = $("#ddl_ANALYSIS_GRAPH").find("option:selected").val();

                if (Unshipped_Order == "OTS ANALYSIS") {
                    var url = "/ShippedOrders/Graph/SalesGraph/Default.aspx?Mode=Shipment&PopupEnable=1";
                    window.open(url, 'ANALYSIS_GRAPH'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "SHIPMENT COMPARISON") {
                    var url = "/ShippedOrders/Graph/ShipmentComparision/Default.aspx?PopupEnable=1";
                    window.open(url, 'ANALYSIS_GRAPH'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "SHIPMENT COMPARISONBUYER") {
                    var url = "/ShippedOrders/Graph/ShipmentComparision/Default.aspx?PopupEnable=1&Stage=2";
                    window.open(url, 'ANALYSIS_GRAPH'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "SHIPMENT COMPARISONMERCHANT") {
                    var url = "/ShippedOrders/Graph/ShipmentComparision/Default.aspx?PopupEnable=1&Stage=3";
                    window.open(url, 'ANALYSIS_GRAPH'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "ANALYSIS GRAPH PRODUCE GRAPH") {
                    var url = "/ShippedOrders/Graph/Production/Default.aspx?Mode=PREMISESWISE&PopupEnable=1";
                    window.open(url, 'ANALYSIS_GRAPH'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                $("#ddl_ANALYSIS_GRAPH").val("0").find("option:selected");
            });

            $("#ddl_SHORT_SHIPPED").change(function () {
                var Unshipped_Order = $("#ddl_SHORT_SHIPPED").find("option:selected").val();

                if (Unshipped_Order == "PREMISES WISE") {
                    var url = "/ShippedOrders/Graph/ShortShipped/Default.aspx?Mode=Premises&PopupEnable=1";
                    window.open(url, 'SHORT_SHIPPED'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "BUYER WISE") {
                    var url = "/ShippedOrders/Graph/ShortShipped/Default.aspx?Mode=Buyer&PopupEnable=1";
                    window.open(url, 'SHORT_SHIPPED'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "PD MERCHANT WISE") {
                    var url = "/ShippedOrders/Graph/ShortShipped/Default.aspx?Mode=PD&PopupEnable=1";
                    window.open(url, 'SHORT_SHIPPED'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                $("#ddl_SHORT_SHIPPED").val("0").find("option:selected");
            });

            $("#ddl_BETWEEN_ANALYSIS").change(function () {
                var Unshipped_Order = $("#ddl_BETWEEN_ANALYSIS").find("option:selected").val();

                if (Unshipped_Order == "FABRIC ANALYSIS") {
                    var url = "/ShippedOrders/Report/Analysis_Material/Default.aspx?PopupEnable=1";
                    window.open(url, 'BETWEEN_ANALYSIS'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "COST ANALYSIS") {
                    var url = "/ShippedOrders/Report/Analysis_Cost/CostAnalysis.aspx?PopupEnable=1";
                    window.open(url, 'BETWEEN_ANALYSIS'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "PER PCS ANALYSIS") {
                    var url = "/ShippedOrders/Report/Analysis_Material_Cost/Default.aspx?PopupEnable=1";
                    window.open(url, 'BETWEEN_ANALYSIS'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "ACCESSORY GRN ANALYSIS") {
                    var url = "/Reports/ProductionViewer.aspx?ReportType=12&PopupEnable=1";
                    window.open(url, 'BETWEEN_ANALYSIS'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                $("#ddl_BETWEEN_ANALYSIS").val("0").find("option:selected");
            });

            $("#ddl_CUT_TO_SHIP_ANALYSIS").change(function () {
                var Unshipped_Order = $("#ddl_CUT_TO_SHIP_ANALYSIS").find("option:selected").val();

                if (Unshipped_Order == "QUANTITY") {
                    var url = "/ShippedOrders/Report/Analysis_ShippWise/ShippAnalysis.aspx?PopupEnable=1";
                    window.open(url, 'CUT_TO_SHIP_ANALYSIS'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "CUT TO SHIP") {
                    var url = "/ShippedOrders/Report/Analysis_OrderWise/OrderWiseAnalysis.aspx?PopupEnable=1";
                    window.open(url, 'CUT_TO_SHIP_ANALYSIS'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                if (Unshipped_Order == "CUT TO SHIP %") {
                    var url = "/ShippedOrders/Report/Analysis_CutToShipPerWise/Analysis_PerWise.aspx?PopupEnable=1";
                    window.open(url, 'CUT_TO_SHIP_ANALYSIS'
                        , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                }
                $("#ddl_CUT_TO_SHIP_ANALYSIS").val("0").find("option:selected");
            });


        });

        function OpenPop(Type) {

            $("#DvStyle").dialog({
                title: " ..",
                width: 100,
                height: 200,
                resizable: false,
                modal: true,
                autoOpen: true,
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        }

        function OpenLinkPop(Row, Type, StyleID) {
            var lblStyle_ = $("#lblStyle_" + Row).text();
            var lbl_Key = $("#lbl_Key").text();
            var URL = "";

            if (Type == 1) {
                URL = "/Reports/ReportGetData.aspx?ReportName=Style_FabAcc_Report&KeyNo=" + lbl_Key + "&StyleNo=" + lblStyle_ + "&compcode=GGMAN&RecordType=N"
                MasterOpenPop_WithoutDialog(URL);
            }
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div>

            <asp:HiddenField ID="hdStyleID" runat="server" />
            <asp:HiddenField ID="hdBuyerID" runat="server" />
            <asp:HiddenField ID="HP_Compcode" runat="server" />

            <table style="border: 0px solid #0489B1; border-collapse: collapse; width: 1100px;">
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Buyer Name</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_Buyer" runat="server"></asp:Label></td>
                    <td class="auto-style4"></td>
                    <td rowspan="10" style="text-align: center" colspan="2">
                        <asp:ImageButton ID="img_Sketch" runat="server" AlternateText="Image Not Available."
                            Height="140px" Width="140px"  OnClick="img_Sketch_Click" />
                        </td>
                    <td rowspan="10" style="text-align: center" colspan="2">
                        <asp:ImageButton ID="img_Sketch2" runat="server" AlternateText="Production Image Not Available."
                            Height="140px" Width="140px"   OnClick="img_Sketch2_Click"/>
                    </td>
                    <td>
                        <b>Production</b></td>
                    <td><b>
                        <label id="LbCostcomparison" runat="server" visible="false">Comparison </label>
                    </b></td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Merchant </td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal" colspan="2">
                        <asp:Label ID="lbl_Merchant" runat="server"></asp:Label>
                        /
                        <asp:Label ID="lbl_ProdMerchant" runat="server"></asp:Label></td>

                    <td style="font-size: 11px;">Daily Status</td>
                    <td style="font-size: 11px;">
                        <label id="LbCostcomparison1" runat="server" visible="false">SEWING COST COMPARISON</label></td>

                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Brand </td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_Brand" runat="server"></asp:Label></td>
                    <td class="auto-style4"></td>
                    <td style="padding-left: 15px;">
                        <asp:LinkButton ID="lbl_DailyStatus_Cutting" runat="server" Text="Cutting" ToolTip="Line Plan" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_DailyStatus_Cutting_Click"></asp:LinkButton>
                    </td>
                    <td style="padding-left: 15px;">
                        <asp:LinkButton ID="LnkSEWINGCOSTCOMPARISONPre" runat="server" Text="Sewing Cost Pre" ToolTip="Sewing Cost Comparison Pre" Font-Names="Calibri" Font-Size="Small" OnClick="LnkSEWINGCOSTCOMPARISONPre_Click" Visible="false"></asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Style No </td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_StyleNo" runat="server"></asp:Label></td>
                    <td class="auto-style4">&nbsp;</td>
                    <td style="padding-left: 15px;">
                        <asp:LinkButton ID="lbl_DailyStatus_Sewing" runat="server" Text="Sewing" ToolTip="Line Plan" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_DailyStatus_Sewing_Click"></asp:LinkButton>
                    </td>
                    <td style="padding-left: 15px;">
                        <asp:LinkButton ID="LnkSEWINGCOSTCOMPARISONPost" runat="server" Text="Sewing Cost Post" ToolTip="Sewing Cost Comparison Post" Font-Names="Calibri" Font-Size="Small" OnClick="LnkSEWINGCOSTCOMPARISONPost_Click" Visible="false"></asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Key Number
                    </td>
                    <td class="auto-style4">&nbsp;</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_Key" runat="server"></asp:Label>
                    </td>
                    <td class="auto-style4"></td>
                    <td style="padding-left: 15px;">
                        <asp:LinkButton ID="lbl_DailyStatus_Washing" runat="server" Text="Washing" ToolTip="Washing" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_DailyStatus_Washing_Click"></asp:LinkButton>
                    </td>
                    <td style="font-size: 11px;">

                        <%--       <label id="LbCostcomparison4" runat="server" visible="false">UNSHIPPED ORDERS</label>--%>

                        <select id="ddl_Unshipped_Order" runat="server" visible="false" style="width: 90%">
                            <option value="0">UNSHIPPED ORDERS</option>
                            <option value="PREMISES WISE">PREMISES WISE</option>
                            <option value="BUYER WISE">BUYER WISE</option>
                            <option value="PD MERCHANT WISE">PD MERCHANT WISE</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Description</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_Description" runat="server"></asp:Label></td>
                    <td class="auto-style4"></td>
                    <td style="padding-left: 15px;">
                        <asp:LinkButton ID="lbl_DailyStatus_Finishing" runat="server" Text="Finishing" ToolTip="Finishing" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_DailyStatus_Finishing_Click"></asp:LinkButton>

                    </td>
                    <td>

                        <select id="ddl_Sales_Graph" runat="server" visible="false" style="width: 90%">
                            <option value="0">SALES GRAPH</option>
                            <option value="PREMISES WISE">PREMISES WISE</option>
                            <option value="BUYER WISE">BUYER WISE</option>
                            <option value="PD MERCHANT WISE">PD MERCHANT WISE</option>
                        </select>

                        <%--<asp:LinkButton ID="LnkUnshippedOrderPremises" runat="server" Font-Names="Calibri" Font-Size="Small" OnClick="LnkUnshippedOrderPremises_Click" Text="PREMISES WISE" ToolTip="Un shipped Order PREMISES WISE" Visible="false"></asp:LinkButton>--%>
                    </td>
                </tr>
                <%--<tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold;" class="auto-style7">FOB</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_FOB" runat="server"></asp:Label></td>
                </tr>--%>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Order Date</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_OrderDate" runat="server"></asp:Label>
                    </td>
                    <td class="auto-style4"></td>
                    <td style="padding-left: 15px;">
                        <asp:LinkButton ID="lbl_DailyStatus_Packing" runat="server" Text="Packing" ToolTip="Packing" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_DailyStatus_Packing_Click"></asp:LinkButton>

                    </td>
                    <td>
                        <%--  <asp:LinkButton ID="LnkUnshippedOrderBuyerWise" runat="server" Text="BUYER WISE" ToolTip="Un shipped Order BUYER WISE" Font-Names="Calibri" Font-Size="Small" OnClick="LnkUnshippedOrderBuyerWise_Click" Visible="false"></asp:LinkButton>--%>

                        <select id="ddl_ANALYSIS_GRAPH" runat="server" visible="false" style="width: 90%">
                            <option value="0">ANALYSIS GRAPH</option>
                            <option value="OTS ANALYSIS">OTS ANALYSIS</option>
                            <option value="SHIPMENT COMPARISON">Shipment Comparison</option>
                            <option value="SHIPMENT COMPARISONBUYER">Shipment Comparison (Buyer)</option>
                            <option value="SHIPMENT COMPARISONMERCHANT">Shipment Comparison (Merchant)</option>

                            <option value="ANALYSIS GRAPH PRODUCE GRAPH">Produce Graph</option>

                        </select>

                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Order Qty</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_OrderQty" runat="server"></asp:Label>
                    </td>
                    <td class="auto-style4"></td>
                    <td>&nbsp;</td>
                    <td>
                        <%--  <asp:LinkButton ID="LnkUnshippedOrderPDMerchant" runat="server" Text="PD MERCHANT WISE" ToolTip="Un shipped Order PD MERCHANT WISE" Font-Names="Calibri" Font-Size="Small" OnClick="LnkUnshippedOrderPDMerchant_Click" Visible="false"></asp:LinkButton>--%>

                        <select id="ddl_SHORT_SHIPPED" runat="server" visible="false" style="width: 90%">
                            <option value="0">SHORT SHIPPED</option>
                            <option value="PREMISES WISE">PREMISES GRAPH</option>
                            <option value="BUYER WISE">BUYER WISE</option>
                            <option value="PD MERCHANT WISE">PD MERCHANT WISE</option>
                        </select>

                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="DropDownNoBorder">Un-ship Qty</td>
                    <td class="DropDownNoBorder">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal" class="DropDownNoBorder">

                        <asp:Label ID="lbl_UnshippedQty" runat="server"></asp:Label>
                    </td>
                    <td class="DropDownNoBorder"></td>
                    <td class="DropDownNoBorder">
                        <asp:LinkButton ID="lbl_LinePlanDashBoard" runat="server" Text="Line Plan DashBoard" ToolTip="Line Plan DashBoard" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_LinePlanDashBoard_Click"></asp:LinkButton>
                    </td>
                    <td style="font-size: 11px;">
                        <%--<label id="LbCostcomparison3" runat="server" visible="false">SALES GRAPH</label>--%>

                        <select id="ddl_BETWEEN_ANALYSIS" runat="server" visible="false" style="width: 90%">
                            <option value="0">BETWEEN ANALYSIS</option>
                            <option value="FABRIC ANALYSIS">FABRIC ANALYSIS</option>
                            <option value="COST ANALYSIS">COST ANALYSIS</option>
                            <option value="PER PCS ANALYSIS">PER PCS ANALYSIS</option>
                            <option value="ACCESSORY GRN ANALYSIS">ACCESSORY GRN ANALYSIS</option>
                        </select>


                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Shipped Qty</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">

                        <asp:LinkButton ID="lbl_ShipQty" runat="server" Text="0" OnClick="lbl_ShipQtyClick" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td class="auto-style4"></td>
                    <td>
                        <asp:LinkButton ID="lbl_ProductionBalance" runat="server" Text="Production Balance" ToolTip="Production Balance" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_ProductionBalance_Click"></asp:LinkButton>
                    </td>
                    <td>
                        <%-- <asp:LinkButton ID="LnkPremisesGraph" runat="server" Text="Premises Graph" ToolTip="ANALYSIS GRAPH Premises Graph" Font-Names="Calibri" Font-Size="Small" OnClick="LnkPremisesGraph_Click" Visible="false"></asp:LinkButton>--%>

                        <select id="ddl_CUT_TO_SHIP_ANALYSIS" runat="server" visible="false" style="width: 90%">
                            <option value="0">CUT TO SHIP ANALYSIS</option>
                            <option value="QUANTITY">QUANTITY</option>
                            <option value="CUT TO SHIP">CUT TO SHIP</option>
                            <option value="CUT TO SHIP %">CUT TO SHIP %</option>
                        </select>


                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Cancelled Qty</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_CancelledQty" runat="server" Font-Size="Small" ForeColor="Red"></asp:Label></td>
                     <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Current Plan Qty</td>
                    <td class="auto-style3" colspan="2">:</td>
                    <td>
                        <asp:Label ID="lbl_CurrentPlanQty" runat="server"></asp:Label></td>
                    <td>&nbsp;</td>
                    <td>
                        <asp:LinkButton ID="lbl_ProductionWIP" runat="server" Text="Production WIP" ToolTip="Production WIP" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_ProductionWIP_Click"></asp:LinkButton>

                    </td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkBuyerWise" runat="server" Text="Buyer Wise" ToolTip="ANALYSIS GRAPH Buyer Wise" Font-Names="Calibri" Font-Size="Small" OnClick="LnkBuyerWise_Click" Visible="false"></asp:LinkButton>--%>

                        <asp:LinkButton ID="lbl_ComparisonGraph" runat="server" Text="Comparison Graph" ToolTip="Comparison Graph" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_ComparisonGraph_Click"></asp:LinkButton>

                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Profit/Loss</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_ProfitLoss" runat="server"></asp:Label></td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Total Plan Qty</td>
                    <td class="auto-style3" colspan="2">:</td>
                    <td>
                        <asp:Label ID="lbl_TotalPlanQty" runat="server"></asp:Label></td>
                    <td></td>
                    <td style="width: 165px;">
                        <asp:LinkButton ID="lbl_ProductionCostingEfficiency" runat="server" Text="Production Costing & Efficiency" ToolTip="Production Costing & Efficiency" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_ProductionCostingEfficiency_Click"></asp:LinkButton>
                    </td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkPDMerchantWise" runat="server" Text="PD Merchant Wise" ToolTip="ANALYSIS GRAPH PD Merchant Wise" Font-Names="Calibri" Font-Size="Small" OnClick="LnkPDMerchantWise_Click" Visible="false"></asp:LinkButton>--%>

                    </td>
                </tr>

                <tr>

                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Del. Date</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal;">
                        <asp:Label ID="lbl_DelDate" runat="server"></asp:Label>
                    </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold;" class="auto-style7">SMV</td>
                    <td class="auto-style3" colspan="2">:</td>
                    <td>
                        <asp:Label ID="lbl_SMV" runat="server"></asp:Label></td>
                    <td></td>
                    <td>
                        <asp:LinkButton ID="lbl_DailyManpowerCostingIE" runat="server" Text="Daily Manpower Costing(IE)" ToolTip="Daily Manpower Costing(IE)" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_DailyManpowerCostingIE_Click"></asp:LinkButton>

                    </td>

                    <td style="font-size: 11px;">
                        <%--    <label id="LbCostcomparison2" runat="server" visible="false">
                            ANALYSIS GRAPH</label>--%>

                    </td>

                </tr>

                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Prod. Plan Date</td>
                    <td class="auto-style4">: </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_PlanDate" runat="server"></asp:Label></td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Line Cost</td>
                    <td class="auto-style3" colspan="2">:</td>
                    <td>
                        <asp:Label ID="lbl_LineCost" runat="server"></asp:Label></td>
                    <td></td>
                    <td>
                        <asp:LinkButton ID="lbl_DailyDeptStyleSummary" runat="server" Text="Daily Dept. + Style Summary" ToolTip="Daily Dept. + Style Summary" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_DailyDeptStyleSummary_Click"></asp:LinkButton>

                    </td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkOTSANALYSIS" runat="server" Font-Names="Calibri" Font-Size="Small" OnClick="LnkOTSANALYSIS_Click" Text="OTS ANALYSIS" ToolTip="ANALYSIS GRAPH OTS ANALYSIS" Visible="false"></asp:LinkButton>--%>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">Prod. Premises</td>
                    <td class="auto-style4">:</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lbl_Permises" runat="server"></asp:Label></td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style6">Days Plan for Prod.</td>
                    <td class="auto-style3" colspan="2">:</td>
                    <td style="text-align: right; font-size: small; font-family: calibari; font-weight: normal; padding-right: 20px" class="auto-style1">
                        <asp:LinkButton ID="lnkbtn_ProductionDays" runat="server" OnClick="lnkbtn_ProductionDays_Click"></asp:LinkButton></td>

                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkShipmentComparison" runat="server" Text="Shipment Comparison" ToolTip="ANALYSIS GRAPH Shipment Comparison" Font-Names="Calibri" Font-Size="Small" OnClick="LnkShipmentComparison_Click" Visible="false"></asp:LinkButton>--%>

                    </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style6">Fabric closure Date </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lblFabricClouserDate" runat="server"></asp:Label>
                    </td>


                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold;" class="auto-style7">&nbsp;</td>
                    <td class="auto-style4">&nbsp;</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">&nbsp;</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold;" class="auto-style6">Estimated Cost per SMV</td>
                    <td class="auto-style3" colspan="2">: </td>
                    <td style="text-align: right; font-size: small; font-family: calibari; font-weight: normal; padding-right: 20px;" class="auto-style1">
                        <asp:Label ID="lbl_PerPCSCostIE" runat="server" ForeColor="Red"></asp:Label></td>
                    <td style="padding-left: 15px;">
                        <%-- <asp:LinkButton ID="LnkProduceGraph" runat="server" Text="Produce Graph" ToolTip="ANALYSIS GRAPH Produce Graph" Font-Names="Calibri" Font-Size="Small" OnClick="LnkProduceGraph_Click" Visible="false"></asp:LinkButton>--%>

                    </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style6">Accessory closure Date </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lblAccessoryClouserDate" runat="server"></asp:Label></td>

                </tr>
                <tr>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style7">&nbsp;</td>
                    <td class="auto-style4">&nbsp;</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">&nbsp;</td>

                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold; width: 165px" class="auto-style6">Estimated Cost per Line Plan</td>
                    <td class="auto-style3" colspan="2">: </td>
                    <td style="text-align: right; font-size: small; font-family: calibari; font-weight: normal; padding-right: 20px;" class="auto-style1">
                        <asp:Label ID="lbl_EstimatedProdCost" runat="server" ForeColor="Red"></asp:Label></td>
                    <td style="font-size: 11px;">
                        <%--<label id="LbCostcomparison5" runat="server" visible="false">SHORT SHIPPED </label>--%>
                    </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style6">Production closure Date </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lblProductionClouserDate" runat="server"></asp:Label>
                    </td>

                </tr>

                <tr>
                    <td colspan="2">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold;" colspan="2">Estimated Cost as per IE</td>
                    <td colspan="2" style="text-align: right; font-size: small; font-family: calibari; font-weight: normal; padding-right: 20px;" class="auto-style1">
                        <asp:Label ID="lbl_EstimatedCostIE" runat="server" ForeColor="Red"></asp:Label></td>
                    <td style="padding-left: 15px;">&nbsp;</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style6">IE closure Date </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lblIEClouserDate" runat="server"></asp:Label></td>

                </tr>

                <tr>
                    <td colspan="2">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold;" colspan="2">&nbsp;</td>
                    <td colspan="2" style="text-align: right; font-size: small; font-family: calibari; font-weight: normal" class="auto-style1">&nbsp;</td>
                    <td style="padding-left: 15px;">&nbsp;</td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: bold" class="auto-style6">Final closure Date </td>
                    <td style="text-align: left; font-size: small; font-family: calibari; font-weight: normal">
                        <asp:Label ID="lblFinalClouserDate" runat="server"></asp:Label></td>

                </tr>
                <tr>
                    <td colspan="2"><b>
                        <label id="LblLinePlan" runat="server" visible="false">Line Plan </label>
                    </b></td>
                    <td><b>
                        <label id="LblOrder" runat="server" visible="false">Order </label>
                    </b></td>
                    <td colspan="2"><b>
                        <label id="LblAccessory" runat="server" visible="false">Accessory </label>
                    </b></td>
                    <td colspan="2"><b>
                        <label id="LblFabric" runat="server" visible="false">Fabric </label>
                    </b></td>
                    <td><b>
                        <label id="lblApproval" runat="server" visible="false">Approval </label>
                    </b></td>
                    <td><b>
                        <label id="LblBuyer" runat="server" visible="true">Buyer Performance </label>
                    </b></td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkShortShippedPREMISESGRAPH" runat="server" Text="PREMISES GRAPH" OnClick="LnkShortShippedPREMISESGRAPH_Click" Font-Names="Calibri" Font-Size="Small" Visible="false"></asp:LinkButton>--%>
                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_LinePlan" runat="server" Text="Line Plan FR" Visible="false" OnClick="lbl_LinePlan_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton></td>
                    <td>
                        <asp:LinkButton ID="lnkbtn_StyleLink" runat="server" OnClick="lnkbtn_StyleLink_Click" Text="Style Link"></asp:LinkButton>
                    </td>
                    <td colspan="2">

                        <asp:LinkButton ID="lbl_AccReqStatus" runat="server" Text="Accessory Req. Status" OnClick="lbl_AccReqStatus_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2">

                        <asp:LinkButton ID="lbl_FabReqStatus" runat="server" Text="Fabric Req. Status" OnClick="lbl_FabReqStatus_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td>
                        <asp:LinkButton ID="lbl_AccessoryReq_Approval" runat="server" Text=" Accessory Requisition Approval " OnClick="lbl_AccessoryReq_Approval_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>
                        <asp:LinkButton ID="LnkBuyerPerformance" runat="server" Text="Buyer Performance" OnClick="LnkBuyerPerformance_Click" Visible="true" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkshortShippedBuyerWise" runat="server" Text="BUYER WISE" OnClick="LnkshortShippedBuyerWise_Click" Font-Names="Calibri" Font-Size="Small" Visible="false"></asp:LinkButton>--%>
                    </td>
                </tr>

                <tr>
                    <td colspan="2" class="auto-style1">
                        <asp:LinkButton ID="lbl_LinePlanGIMS" runat="server" Text="Line Plan GIMS" OnClick="lbl_LinePlanGIMS_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton></td>
                    <td class="auto-style1">
                        <asp:LinkButton ID="lbl_OrderDetail" runat="server" Text="Order Detail" OnClick="lbl_OrderDetail_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td colspan="2" class="auto-style1">

                        <asp:LinkButton ID="lbl_AccessoryLiability_B" runat="server" Text="Accessory Liability(Buyer)" OnClick="lbl_AccessoryLiability_B_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2" class="auto-style1">

                        <asp:LinkButton ID="lbl_FabricLiability_B" runat="server" Text="Fabric Liability(Buyer)" OnClick="lbl_FabricLiability_B_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td>
                        <asp:LinkButton ID="lbl_AccessoryPO_Approval" runat="server" Text=" Accessory PO Approval " OnClick="lbl_AccessoryPO_Approval_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>
                        <asp:LinkButton ID="LnkProdBudvsActual" runat="server" Text="Production Bud. vs Actual" ToolTip="Production Bud. vs Actual" Font-Names="Calibri" Font-Size="Small" OnClick="LnkProdBudvsActual_Click" Visible="false"></asp:LinkButton></td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkShortshippedPDmerchant" runat="server" Text="PD MERCHANT WISE" OnClick="LnkShortshippedPDmerchant_Click" Font-Names="Calibri" Font-Size="Small" Visible="false"></asp:LinkButton>--%>

                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="auto-style1">&nbsp;</td>
                    <td>
                        <asp:LinkButton ID="lbl_OrderSummary" runat="server" Text="Order Summary" OnClick="lbl_OrderSummary_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td colspan="2" class="auto-style1">

                        <asp:LinkButton ID="lbl_AccessoryLiability_M" runat="server" Text="Accessory Liability(Merchant)" OnClick="lbl_AccessoryLiability_M_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2">

                        <asp:LinkButton ID="lbl_FabricLiability_M" runat="server" Text="Fabric Liability(Merchant)" OnClick="lbl_FabricLiability_M_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>

                    <td>
                        <asp:LinkButton ID="lbl_AccessoryGRN_Approval" runat="server" Text=" Accessory GRN Approval " OnClick="lbl_AccessoryGRN_Approval_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>

                    <td>
                        <asp:LinkButton ID="LnkBudvsActual" runat="server" Text="Bud. vs Actual" ToolTip="Bud. vs Actual" Font-Names="Calibri" Font-Size="Small" OnClick="LnkBudvsActual_Click" Visible="false"></asp:LinkButton></td>

                    <td style="font-size: 11px;">
                        <%--<label id="LbCostcomparison6" runat="server" visible="false">BETWEEN ANALYSIS</label>--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="auto-style1">
                        <asp:LinkButton ID="lbl_LinePlanReport" runat="server" Text="Line Plan" ToolTip="Line Plan" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_LinePlanReport_Click"></asp:LinkButton>
                    </td>
                    <td>
                        <asp:LinkButton ID="lbl_Budgeting" runat="server" Text="Budgeting" OnClick="lbl_Budgeting_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td colspan="2" class="auto-style1">

                        <asp:LinkButton ID="lbl_AccDetail" runat="server" Text="Accessory PO Status" OnClick="lbl_AccDetail_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2" class="auto-style1">
                        <asp:LinkButton ID="lbl_FabProcessFlow" runat="server" Text="Process Flow" OnClick="lbl_FabProcessFlow_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>
                        <asp:LinkButton ID="lbl_AccessoryLiability_Approval" runat="server" Text=" Accessory Liability Approval " OnClick="lbl_AccessoryLiability_Approval_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>&nbsp;</td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkFabricAnalysis" runat="server" Text="FABRIC ANALYSIS" ToolTip="FABRIC ANALYSIS" Font-Names="Calibri" Font-Size="Small" OnClick="LnkFabricAnalysis_Click" Visible="false"></asp:LinkButton>--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_ProductionDetail" runat="server" Text="Line Wise Production" ToolTip="Production Detail Line Wise" Font-Names="Calibri" Font-Size="Small" OnClick="lbl_ProductionDetail_Click"></asp:LinkButton>
                    </td>
                    <td class="auto-style1">
                        <asp:LinkButton ID="lbl_BudgetingComparison" runat="server" Text="Budgeting comparison" OnClick="lbl_BudgetingComparison_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td colspan="2" class="auto-style1">

                        <asp:LinkButton ID="LnkAccLeftOver" runat="server" Text="Accessory Status" OnClick="LnkAccLeftOver_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_FabDetail" runat="server" Text="Fabric PO Status " OnClick="lbl_FabDetail_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>
                        <asp:LinkButton ID="lbl_FabricReq_Approval" runat="server" Text=" Fabric Requisition Approval " OnClick="lbl_FabricReq_Approval_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>&nbsp;</td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkCOSTANALYSIS" runat="server" Text="COST ANALYSIS" ToolTip="COST ANALYSIS" Font-Names="Calibri" Font-Size="Small" OnClick="LnkCOSTANALYSIS_Click" Visible="false"></asp:LinkButton>--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="auto-style1">
                        <asp:LinkButton ID="lbl_PlanActual" runat="server" Text="Plan/Actual" ToolTip="Plan/Actual" Font-Names="Calibri" Visible="false" Font-Size="Small" OnClick="lbl_PlanActual_Click"></asp:LinkButton>
                    </td>
                    <td class="auto-style1">

                        <asp:LinkButton ID="lbl_BudgetingComparisonBooked" runat="server" Text="Budgeting comparison(Booked)" OnClick="lbl_BudgetingComparisonBooked_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2" class="auto-style1">

                        <asp:LinkButton ID="lbl_AccSummary" runat="server" Text="Accessory Cost" OnClick="lbl_AccSummary_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2" class="auto-style1">
                        <asp:LinkButton ID="lbl_FabYarnPOStatus" runat="server" Text="Yarn PO Status" OnClick="lbl_FabYarnPOStatus_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td class="auto-style1">
                        <asp:LinkButton ID="lbl_FabricPO_Approval" runat="server" Text=" Fabric PO Approval " OnClick="lbl_FabricPO_Approval_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td class="auto-style1">&nbsp;</td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkACCESSORYGRNANALYSIS" runat="server" Text="ACCESSORY GRN ANALYSIS" ToolTip="ACCESSORY GRN ANALYSIS" Font-Names="Calibri" Font-Size="Small" OnClick="LnkACCESSORYGRNANALYSIS_Click" Visible="false"></asp:LinkButton>--%>

                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_ProductionSummary" runat="server" Text="Production Cost" Visible="false" OnClick="lbl_ProductionSummary_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton></td>
                    <td>


                        <%--<asp:LinkButton ID="lbl_BOM0" runat="server" Text="Style FAB ACC" OnClientClick="OpenPop(1)" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>--%>
                        <asp:LinkButton ID="lbl_BudgetingCostUpdation" runat="server" Font-Names="Calibri" Font-Size="Small" OnClick="lbl_BudgetingCostUpdation_Click" Text="Budgeting Cost Updation(Production)" Visible="false"></asp:LinkButton>
                    </td>
                    <td colspan="2">&nbsp;</td>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_FabProcessOrderSheet" runat="server" Text="Process Order Sheet" OnClick="lbl_FabProcessOrderSheet_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>

                    <td>
                        <asp:LinkButton ID="lbl_FabricGRN_Approval" runat="server" Text=" Fabric GRN Approval " OnClick="lbl_FabricGRN_Approval_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>&nbsp;</td>
                    <td style="font-size: 11px;">
                        <%--<label id="LbCostcomparison7" runat="server" visible="false">CUT TO SHIP ANALYSIS</label>--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_SewingDetail" runat="server" Text="Sewing Detail" Visible="false" OnClick="lbl_SewingDetail_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton></td>
                    <td>&nbsp;</td>
                    <td colspan="2">&nbsp;</td>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_FabProcessStock" runat="server" Text="Process Stock" OnClick="lbl_FabProcessStock_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkCutToshipAnalysisQUANTITY" runat="server" Text="QUANTITY" ToolTip="QUANTITY" Font-Names="Calibri" Font-Size="Small" OnClick="LnkCutToshipAnalysisQUANTITY_Click" Visible="false"></asp:LinkButton>--%>

                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <label id="lblIE" runat="server" visible="false" style="font-weight: bold">IE</label>
                    </td>
                    <td>&nbsp;</td>
                    <td colspan="2">
                        <label id="lblHistory" runat="server" visible="false" style="font-weight: bold">History </label>
                    </td>
                    <td colspan="2">

                        <asp:LinkButton ID="lbl_Fabledger" runat="server" Text="Fabric ledger" OnClick="lbl_Fabledger_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td><b>
                        <label id="LblCosting" runat="server" visible="false">Costing </label>
                    </b></td>
                    <td>&nbsp;</td>
                    <td style="padding-left: 15px;">
                        <%--<asp:LinkButton ID="LnkCuttoship" runat="server" Text="CUT TO SHIP" ToolTip="CUT TO SHIP" Font-Names="Calibri" Font-Size="Small" OnClick="LnkCuttoship_Click" Visible="false"></asp:LinkButton>--%>

                    </td>
                </tr>

                <tr>
                    <td colspan="2" class="auto-style1">
                        <asp:LinkButton ID="lbl_CostasPerIE" runat="server" Font-Names="Calibri" Font-Size="Small" OnClick="lbl_CostasPerIE_Click" Text="Cost as per IE" Visible="false"></asp:LinkButton>
                    </td>
                    <td class="auto-style1">
                        <asp:LinkButton ID="lbl_TNAActivity" runat="server" Text="TNA Status" OnClick="lbl_TNAActivity_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td colspan="2" class="auto-style1">
                        <asp:LinkButton ID="LnkOrderHistory" runat="server" Text="Order History" OnClick="LnkOrderHistory_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td colspan="2" class="auto-style1">

                        <asp:LinkButton ID="lbl_YarnLedger" runat="server" Text="Yarn Ledger" OnClick="lbl_YarnLedger_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td class="auto-style1">
                        <asp:LinkButton ID="lbl_CostingSummary" runat="server" Text="Costing Summary" OnClick="lbl_CostingSummary_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton></td>
                    <td class="auto-style1"></td>
                    <td style="padding-left: 15px;" class="auto-style1">
                        <%--<asp:LinkButton ID="LnkCuttoshipePer" runat="server" Text="CUT TO SHIP %" OnClick="LnkCuttoshipePer_Click" Font-Names="Calibri" Font-Size="Small" Visible="false"></asp:LinkButton>--%>

                    </td>
                </tr>

                <tr>
                    <td colspan="2" class="auto-style2">
                        <asp:LinkButton ID="lbl_OBDwld" runat="server" Text="OB Download" OnClick="lbl_OBDwld_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td class="auto-style4">
                        <asp:LinkButton ID="lbl_MerchantReport" runat="server" Text="Merchant Status" OnClick="lbl_MerchantReport_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td colspan="2" class="auto-style4">
                        <asp:LinkButton ID="LnkAccBudHistory" runat="server" Text="Budget History" OnClick="LnkAccBudHistory_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td colspan="2" class="auto-style4">
                        <asp:LinkButton ID="lbl_FabSummary" runat="server" Text="Fabric Order Summary" OnClick="lbl_FabSummary_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td class="auto-style4">
                        <asp:LinkButton ID="lbl_CompleteDetailHTML" runat="server" Text="Complete Detail (View)" Visible="false" OnClick="lbl_CompleteDetailHTML_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td class="auto-style4"></td>
                    <td class="auto-style4"></td>
                </tr>

                <tr>
                    <td colspan="2" class="auto-style3">
                        <asp:LinkButton ID="lbl_OBEntry" runat="server" Text="OB Entry" OnClick="lbl_OBEntry_Click" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td class="auto-style3">
                        <asp:LinkButton ID="lbl_BOM" runat="server" Text="BOM" OnClick="lbl_BOM_Click" Font-Names="Calibri" Visible="false" Font-Size="Small"></asp:LinkButton>


                    </td>
                    <td colspan="2" class="auto-style3">

                        <asp:LinkButton ID="LnkSewingCostHistory" runat="server" Text="Sewing History Cost" OnClick="LnkSewingCostHistory_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2" class="auto-style3">

                        <asp:LinkButton ID="lbl_FabricLeftOver" runat="server" Text="Fabric Status" OnClick="lbl_FabricLeftOver_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td class="auto-style3">
                        <asp:LinkButton ID="lbl_CompleteDetail" runat="server" Text="Complete Detail" OnClick="lbl_CompleteDetail_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td class="auto-style3"></td>
                    <td class="auto-style3">&nbsp;</td>
                </tr>

                <tr>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_ThreadCalculation" runat="server" Text="Thread Calculation" OnClick="lbl_ThreadCalculationClick" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>
                        <asp:LinkButton ID="lbl_StyleDocument" runat="server" Text="Style Documents" OnClick="lbl_StyleDocument_Click" Font-Names="Calibri" Visible="false" Font-Size="Small"></asp:LinkButton>


                    </td>
                    <td colspan="2">

                        <asp:LinkButton ID="LnkAccBOMHistory" runat="server" Text="BOM History" OnClick="LnkAccBOMHistory_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2">

                        <asp:LinkButton ID="lbl_FabVarianceCut" runat="server" Text="Variance in Cutting Avg" OnClick="lbl_FabVarianceCut_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td>
                        <asp:LinkButton ID="lbl_ShortShipDebit" runat="server" Text="Short Ship Debit Remark" OnClick="lbl_ShortShipDebit_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>

                <tr>
                    <td colspan="2">&nbsp;</td>
                    <td>
                        <asp:Literal ID="ltr_FabAcc" runat="server"></asp:Literal>


                    </td>
                    <td colspan="2">

                        <asp:LinkButton ID="LnkPOApprovalHistory" runat="server" Text="PO Approval/Reject" OnClick="LnkPOApprovalHistory_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_Fab_Consumption_Sheet" runat="server" Text="Consumption Sheet" OnClick="lbl_Fab_Consumption_Sheet_Click"  Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                        

                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>

                <tr>
                    <td colspan="2">&nbsp;</td>
                    <td>
                        <asp:LinkButton ID="lbl_LeftOverReport" runat="server" Text="Left Over Report" OnClick="lbl_LeftOverReport_Click" Font-Names="Calibri" Visible="false" Font-Size="Small"></asp:LinkButton>


                    </td>
                    <td colspan="2">&nbsp;</td>
                    <td colspan="2">
                        <asp:LinkButton ID="lbl_FabStatus" runat="server" Text="Final Fabric Status" OnClick="lbl_FabStatus_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>

                <tr>
                    <td colspan="2">&nbsp;</td>
                    <td>
                        <asp:LinkButton ID="lbl_LinePlanEntry" runat="server" Text="Line Plan Entry" ToolTip="Line Plan Entry" Font-Names="Calibri" Font-Size="Small" Visible="false" OnClick="lbl_LinePlanEntry_Click"></asp:LinkButton>
                    </td>
                    <td colspan="2">&nbsp;</td>
                    <td colspan="2">

                        <asp:LinkButton ID="lbl_FabCost" runat="server" Text="Fabric Cost" OnClick="lbl_FabCost_Click" Visible="false" Font-Names="Calibri" Font-Size="Small"></asp:LinkButton>

                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>

                <tr>
                    <td colspan="2">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td colspan="2">&nbsp;</td>
                    <td colspan="2">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>

            </table>
            <input id="hd_File_ID" type="hidden" />
            <div id="DvStyle" style="display: none;">
                <asp:Literal ID="ltrStyle" runat="server"></asp:Literal>
            </div>
        </div>
    </form>
</body>
</html>
