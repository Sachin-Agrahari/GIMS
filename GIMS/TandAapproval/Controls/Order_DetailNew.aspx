<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_Order_DetailNew" Codebehind="Order_DetailNew.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../JS/CommnUserControl/Angular/Angular.js"></script>
    <script src="../../JS/CommnUserControl/Angular/dirPagination.js"></script>
    <script src="../../JS/CommnUserControl/Angular/angular-filter.js"></script>
    <script src="../../JS/CommnUserControl/Angular/JQuery.js"></script>
    <script src="../../JS/Report/OrderReport/OrderReport_js.js"></script>
    <script src="../../JS/CommnUserControl/Angular/Bootstrap.js"></script>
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

</head>
<body ng-app="ang_OrderSummary">
    <form id="form1" runat="server">
        <div ng-controller="Orderdata">
            <table style="width: 100%; font-size: small;" id="Table1" runat="server" cssclass="RadMenu_Office2007_item">

                <tr>
                    <td style="width: 160px;" class="style3">Style
                    </td>
                    <td class="style1" style="width: 140px;">{{STYLENO}}
                    </td>
                    <td style="width: 70px;" class="style3">Order-Qty</td>
                    <td class="style1" style="width: 70px; padding-left: 10px" colspan="2">
                        <span style="float: right; padding-right: 20px">{{TOTAL_QUANTITY}}
                        </span>
                    </td>
                    <td class="style1" style="width: 75px;">Cut Qty
                    </td>
                    <td class="style1" style="width: 75px; padding-left: 10px" colspan="2">
                        <span style="float: right; padding-right: 83px">{{Cut_Qty}}
                            <%--<asp:Label ID="LblCutQty" runat="server"></asp:Label>--%>
                        </span>
                    </td>
                    <td rowspan="7" align="right" style="width: 280px">

                        <img style="width: 140px; height: 140px;" src="../getBOMimg.aspx?id={{SpecSheetID}}" />
                        <img style="width: 140px; height: 140px;" src="../getBOMimg2.aspx?id={{SpecSheetID}}" />
                        <%--<asp:Image ID="imgStyle" runat="server" Height="140px" Width="140px" />
                        &nbsp;<asp:Image ID="imgStyle2" runat="server" Height="140px" Width="140px" />--%>
                    </td>
                </tr>
                <tr>

                    <td style="width: 160px;" class="style3">Description
                    </td>
                    <td class="style1" style="width: 140px;">{{long_description}}
                    </td>
                    <td style="width: 70px;" class="style2">Shipped-Qty  
                    </td>
                    <td style="width: 45px;" class="style2">
                        <span style="float: right; padding-right: 5px">{{Shipped_Quantity}}
                            <%--<asp:LinkButton ID="lblShippedQty" runat="server" ForeColor="Blue" OnClick="lblShippedQty_Click" />
                            <%# Eval("Shipped_Quantity").ToString().Trim()%>     --%>
                        </span>
                    </td>
                    <td style="width: 25px;" class="style2">
                        <span style="float: right; padding-right: 5px">{{ShipPer}} %</span>
                        <%--<asp:LinkButton ID="lnkbtn_ShippedPer" runat="server" Font-Underline="False" OnClick="lblShippedQty_Click"></asp:LinkButton>--%>
                    </td>
                    <td style="width: 70px;" class="style2">Shipped Qty</td>
                    <td style="width: 40px; padding-left: 10px" class="style2">
                        <span style="float: right; padding-right: 5px">{{Shipped_Quantity}} </span>
                        <%--<asp:LinkButton ID="lnkbtnShippedQty" runat="server" ForeColor="Blue" OnClick="lblShippedQty_Click" />--%>
                        
                    </td>
                    <td style="width: 30px; padding-left: 10px" class="style2">
                        <span style="float: right; padding-right: 5px">{{CutPer}}% </span>
                        <%--<asp:Label ID="CutPer" runat="server"></asp:Label>--%>                       
                    </td>
                </tr>
                <tr>
                    <td style="width: 160px;" class="style3">Key Number
                    </td>
                    <td class="style1" style="width: 140px;">{{KEY_NUMBER}}
                        <%-- <asp:Label ID="lblKeyNo" runat="server"></asp:Label>--%>
                    </td>
                    <td class="style2" colspan="3">Age Group
                    </td>
                    <td class="style1" colspan="3">{{AGDesc}}
                        <%--<asp:Label ID="lblAgeGro" runat="server"></asp:Label>--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 160px;" class="style3">Buyer
                    </td>
                    <td class="style1" style="width: 140px;">{{Buyer_Name}}
                        <%--<asp:Label ID="lblBuyer" runat="server"></asp:Label>--%>
                    </td>
                    <td class="style2" colspan="3">Brand
                    </td>
                    <td class="style1" colspan="3">{{brand}}
                        <%--<asp:Label ID="lblBrand" runat="server"></asp:Label>--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 160px;" class="style3">Fabric
                    </td>
                    <td class="style1" style="width: 140px;">{{FABRIC}}
                        <%--<asp:Label ID="lblFabric" runat="server"></asp:Label>--%>
                    </td>
                    <td class="style2" colspan="3">Quality
                    </td>
                    <td class="style1" colspan="3">{{QUALITY}}
                        <%--<asp:Label ID="lblQuality" runat="server"></asp:Label>--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 160px;" class="style3">Order Confirmed
                    </td>
                    <td class="style1" style="width: 140px;">{{ORDER_DATE1}}
                        <%--<asp:Label ID="lblOrderConf" runat="server"></asp:Label>--%>
                    </td>
                    <td class="style2" colspan="3">Sampling
                    </td>
                    <td class="style1" colspan="3">{{Merchant}}
                        <%--<asp:Label ID="lblSampling" runat="server"></asp:Label>--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 160px;" class="style3">Order Confirm T&amp;A Date
                    </td>
                    <td class="style1" style="width: 140px;">{{OrderConfirmTNA}}
                        <%--<asp:Label ID="lblFabricOrder" runat="server"></asp:Label>--%>
                    </td>
                    <td class="style2" colspan="3">Production
                    </td>
                    <td class="style1" colspan="3">{{ProdMerchant}}
                        <%--<asp:Label ID="lblProd" runat="server"></asp:Label>--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 160px;" class="style3">Delivery Date
                    </td>
                    <td class="style1" style="width: 140px;">{{DelDate}}
                        <%--<asp:Label ID="lblDelDate" runat="server"></asp:Label>--%>
                    </td>
                    <td class="style2" colspan="3">Avg. Rate
                    </td>
                    <td class="style1" colspan="3">{{Avg_Rate}}
                        <%--<asp:Label ID="lblAvgRate" runat="server"></asp:Label>--%>
                    </td>

                    <td class="style1" rowspan="3" style="padding-left: 5px">
                        <div>
				            <table rules="all" id="ShippedDetails1_Order_Detail_GVFabricColor" style="width:100%;border-collapse:collapse;" cellspacing="0" border="1">
					            <tbody><tr style="background-color:Silver;border-color:White;">
						            <th scope="col">Fabric</th><th scope="col">Print/Colour</th>
					            </tr>
                                <tr ng-repeat="fb in Fabricdata">                                  
                                  <td style="width:125px;">{{fb.Fabric}}</td><td>{{fb.Colour}}</td>
                                </tr>
					            
				            </tbody></table>
			            </div>

                        <%--  <asp:GridView ID="GVFabricColor" runat="server" AutoGenerateColumns="False" Width="100%">
                            <Columns>
                                <asp:BoundField DataField="Fabric" HeaderText="Fabric">
                                    <ItemStyle Width="125px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Color" HeaderText="Print/Color" />
                            </Columns>
                            <HeaderStyle BackColor="Silver" BorderColor="White" />
                        </asp:GridView>--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 160px;" class="style3">Lead Time/Available Days
                    </td>
                    <td class="style1" style="width: 140px;">
                        <div ng-if="ShippedStatus != 1">
                            {{LeadTime}}/{{AvailableDays}}
                        </div>
                        <%--<asp:Label ID="lblTotalLead" runat="server"></asp:Label>--%>
                    </td>
                    <td class="style2" colspan="3">SMV
                        <br />
                    </td>
                    <td class="style1" colspan="3">{{Eff}} Target = {{IETarget}}
                        <%--<asp:Label ID="lblsmv" runat="server"></asp:Label>
                        <asp:Label ID="lblTarget" runat="server"></asp:Label>--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 160px;" class="style3">Season
                    </td>
                    <td class="style1" style="width: 140px;">{{season}}
                        <%--<asp:Label ID="lblsea" runat="server"></asp:Label>--%>
                    </td>
                    <td class="style2" colspan="3">Production Premises
                    </td>
                    <td class="style1" colspan="3">{{ProdPremises}}
                        <%--<asp:Label ID="lblProdPremises" runat="server"></asp:Label>--%>
                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
