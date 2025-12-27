<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Style_Shipped_StyleShipped" Codebehind="StyleShipped.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../../JS/CommnUserControl/Angular/Angular.js"></script>
    <script src="../../../JS/CommnUserControl/Angular/dirPagination.js"></script>
    <script src="../../../JS/CommnUserControl/Angular/angular-filter.js"></script>
    <script src="../../../JS/CommnUserControl/Angular/JQuery.js"></script>
    <script src="../../../JS/Report/ShippedReport/ShippedReport_js.js"></script>
    <script src="../../../JS/CommnUserControl/Angular/Bootstrap.js"></script>
    <link type="text/css" href="../DrillDownReport/_assets/css/thickbox.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/bootstrap.min.css" rel="stylesheet" />
    <link href="../css/main.css" rel="stylesheet" />
    <link href="../css/NewStyle.css" rel="stylesheet" />
    <style>
        .StyleRight {
            text-align: right;
            padding-right: 5px;
        }

        .StyleLeft {
            padding-left: 5px;
        }

        /*.row {
            display: table-row;
        }*/
    </style>

</head>

<body ng-app="ang_ShippedSummary">
    <form id="form1" runat="server">
        <div ng-controller="Shippeddata" style="max-width: 1200px; padding-left: 20px; padding-right: 20px;">
            <div class="row">

                <div ng-repeat="product in listOfData">

                    <div class="clearfix" ng-if="$index % 6 == 0"></div>

                    <div class="col-sm-1" style="padding-left: 0px !important; padding-right: 0px !important; width: 150px;" ng-if="$index % 6 == 0">
                        <table border="1" cellpadding="3" style='width: 100%; font-size: 12px;'>
                            <tr style="font-weight: bold;">
                                <td class="StyleLeft"><b>Buyer </b></td>
                            </tr>
                            <tr style="font-weight: bold;">
                                <td class="StyleLeft"><b>Style</b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Booked </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Realized </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Realized INR </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Cost Per PCS </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b><span style="color: green;">Profit</span>/<span style="color: Red;">Loss</span> Per PCS</b>  </td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Ordered Qty </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Cancelled Qty </b></td>

                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Ship. Qty </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>CM Taken</b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>IE Target </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Actual Cost </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>% Of <span style="color: green;">Profit</span>/<span style="color: Red;">Loss</span> </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Sale </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Cost </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft   "><b>Net </b></td>
                            </tr>
                            <tr>
                                <td class="StyleLeft"><b>Ship. Date </b></td>
                            </tr>
                            <tr>
                                <td>&nbsp</td>
                            </tr>
                        </table>
                    </div>

                    <div class="col-sm-1" style="padding-left: 0px !important; padding-right: 0px !important; width: 150px;">

                        <table border="1" cellpadding="3" style='width: 100%; font-size: 12px;'>
                            <tr style="font-size: 12px; text-align: right;">
                                <td><span style="font-size: 10px; text-align: right">{{product.BuyerAlias}}</span></td>
                            </tr>
                            <tr style="font-weight: bold;">
                                <td style="text-align: right">{{product.StyleNo}}</td>
                            </tr>
                            <tr>

                                <td class="StyleRight">{{product.Avg_Rate}}/{{product.ECurr_Conv}}</td>
                            </tr>

                            <tr>
                                <td class="StyleRight">{{product.rate}}/{{product.Cur_rate}} </td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.PreCost}}</td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.SaleA}}</td>
                            </tr>
                            <tr>
                                <%-- <td class="StyleLeft"   ><b>{{product.SaleB < 0 ? "Loss" : "Profit"}} Per PCS</b>  </td>--%>
                                <td class="StyleRight" ng-style="{ color: product.SaleB < 0 ? 'Red' : 'Green' }">{{product.SaleB | abs}}</td>
                            </tr>
                            <tr>
                                <%--<span style="font-weight: bold; float: right;" ng-style="{ display: product.Cancelled_Qty > 0 ? 'block' : 'none' }">&nbsp(Cancelled : {{product.Cancelled_Qty}})</span>--%>
                                <td class="StyleRight">{{product.Quantity}} </td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.Cancelled_Qty}}</td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.Shipped_Quantity}}</td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.CMTaken}}</td>
                            </tr>
                              <tr>
                                <td class="StyleRight">{{product.IE_Target}}</td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.SEWING}}</td>
                            </tr>

                          
                            <tr>
                                <%--<td class="StyleLeft"   ><b>% Of {{product.SaleB < 0 ? "Loss" : "Profit"}}</b> </td>--%>
                                <td class="StyleRight" ng-style="{ color: product.SaleB < 0 ? 'Red' : 'Green' }">{{product.SaleC}}</td>
                            </tr>
                            <tr>

                                <td class="StyleRight">{{product.Sale}}</td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.MainCost}}</td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.NetProfit}}</td>
                            </tr>
                            <tr>
                                <td class="StyleRight">{{product.FinalShipDate}} </td>
                            </tr>
                            <tr>
                                <td>&nbsp</td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
