<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_Dashboard" CodeFile="Dashboard.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <link rel="stylesheet" href="assets/css/bootstrap.css" />
    <link rel="stylesheet" href="assets/vendors/chartjs/Chart.min.css" />
    <link rel="stylesheet" href="assets/vendors/perfect-scrollbar/perfect-scrollbar.css" />
    <%--    <link rel="stylesheet" href="assets/css/app.css" />--%>
    <link rel="shortcut icon" href="assets/images/favicon.svg" type="image/x-icon" />
    <link href="assets/js/jquery.contextMenu.min.css" rel="stylesheet" />

    <style>
        .contextMenu {
            position: absolute;
            border: 1px solid #a99e9e;
            background: white;
            list-style: none;
            padding: 3px;
            z-index: 999;
        }

            .contextMenu li {
                padding: 5px;
            }

        .menu-item:hover {
            background: #dddddd;
            text-decoration: underline;
            cursor: pointer;
        }

        #dv_LossGraph canvas {
            z-index: 9999;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">

        <div style="width: 95%; height: 100%;">
            <section class="section">



                <div class="row mb-2">



                    <div class="col-12 col-md-4">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 0.9rem; float: left;">Order In Hand- </h3>
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 0.9rem; text-decoration: underline; float: left;" id="HOrderInHand"></h3>
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 0.9rem; text-decoration: underline; float: left;" id="HProjectedOrder"></h3>

                                    <ul id="bar_contextOrderInHand" class="contextMenu" style="width: 150px; margin-left: 135px; margin-top: -10px; display: none;">
                                        <li><a href="OrderSummary.aspx?ReportType=0">Order Summary</a> </li>
                                        <li><a href="OrderSummary.aspx?ReportType=1">Order Detail</a> </li>
                                    </ul>

                                    <input id="hdProjected" type="hidden" value="0" />

                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12">
                                            <canvas id="bar" height="320"></canvas>
                                            <%--height="250"--%>
                                            <ul id="bar_contextMenu" class="contextMenu" style="display: none;">
                                                <%-- <li class="menu-item" onclick="menuItem(1)">Only include 2018</li>
                                                <li class="menu-item" onclick="menuItem(2)">Exclude 2018</li>--%>
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div id="DvGarmentToShip" class="col-12 col-md-8">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem;">Next 2 Months Shipment</h3>

                                </div>
                                <div class="card-body" style="margin-top: -30px;">
                                    <div class="row">
                                        <div class="col-md-12 col-12">
                                            <canvas id="barToBeShipThisMonth" height="150"></canvas>
                                            <%-- height="125"--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

<%--                    <div id="DvPremisesUnshippedQtyDetail" class="col-12 col-md-8" style="display:none;">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem; float: left" id="HTitleOrderInHandPremises">In Hand Qty - </h3>
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem; text-decoration: underline" id="HOrderInHandPremises"></h3>
                                </div>
                                <div class="card-body">
                                    <div class="row" style="max-height: 300px; height: 300px">
                                        <div class="col-md-12 col-12">
                                            <canvas id="bar_PremisesUnshipped"></canvas>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>--%>

                    <div id="DvUnshippedQtyDetail" class="col-12 col-md-12">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">

                                    <div class="row">
                                        <div class="col-md-6 col-12">
                                            <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem; float: left" id="HTitleOrderInHandBuyer">In Hand Qty - </h3>
                                            <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem; text-decoration: underline" id="HOrderInHandBuyer"></h3>

                                            <ul id="bar_contextOrderInHandBuyer" class="contextMenu" style="width: 150px; margin-left: 135px; margin-top: -10px; display: none;">
                                                <li><a href="OrderSummary.aspx?ReportType=0">Order Summary</a> </li>
                                                <li><a href="OrderSummary.aspx?ReportType=1">Order Detail</a> </li>
                                            </ul>
                                        </div>
                                        <div class="col-md-6 col-12">
                                            <select id="ddlReportTypeUnshipped" class="form-select" style="width: 180px; float: right;">
                                                <option value="Buyer">Buyer wise</option>
                                                <option value="Premises">Book Premises wise</option>
                                                <option value="ProdPremises">Prod Premises wise</option>
                                                <option value="PDMerchant">PD Merchant wise</option>
                                                <option value="ProdMerchant">Prod Merchant wise</option>
                                            </select>
                                        </div>
                                    </div>

                                </div>
                                <div class="card-body">
                                    <div class="row" style="max-height: 300px; height: 300px">
                                        <div class="col-md-12 col-12">
                                            <canvas id="bar_BuyerUnshipped"></canvas>
                                            <ul id="bar_BuyerUnshippedMenu" class="contextMenu" style="display: none;">
                                                <%-- <li class="menu-item" onclick="menuItem(1)">Only include 2018</li>
                                                <li class="menu-item" onclick="menuItem(2)">Exclude 2018</li>--%>
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>



                </div>
                <%--    <div class="row mb-2">
                    <div class="col-md-12">
                        <div class="card">
                            <div class="card-header">
                                <h3 class='card-heading p-1 pl-3'>Sales in Crore</h3>
                            </div>
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-12 col-12">
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>

                </div>--%>
            </section>
        </div>


        <script src="assets/vendors/chartjs/Chart.min.js"></script>
        <script src="assets/js/gauge.js"></script>
        <script src="assets/vendors/apexcharts/apexcharts.min.js"></script>
        <%--  <script src="assets/js/jquery-2.2.4.min.js"></script>--%>

        <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
        <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
        <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>

        <script src="assets/js/jquery.contextMenu.min.js"></script>

        <script>



            var chartColors = {
                red: 'rgb(255, 99, 132)',
                orange: 'rgb(255, 159, 64)',
                yellow: 'rgb(255, 205, 86)',
                green: 'rgb(75, 192, 192)',
                info: '#41B1F9',
                blue: '#3245D1',
                purple: 'rgb(153, 102, 255)',
                grey: '#EBEFF6'
            };




            var ctxBar = document.getElementById("bar").getContext("2d");

            var myBar = new Chart(ctxBar, {
                type: 'bar',
                //height: 300,
                data: {
                    labels: [],
                    datasets: [{
                        label: 'Lac',
                        backgroundColor: [chartColors.orange, chartColors.blue, chartColors.green, chartColors.yellow, chartColors.purple, chartColors.grey, chartColors.red],
                        data: []
                    }]
                },
                chart: {
                    type: "bar",
                    //height: 300,
                },
                options: {
                    responsive: true,
                    barRoundness: 1,
                    //title: {
                    //    display: false,
                    //    text: "Chart.js - Bar Chart with Rounded Tops (drawRoundedTopRectangle Method)"
                    //},
                    //plugins: {
                    //    labels: {
                    //        render: 'value'
                    //    }
                    //},
                    legend: {
                        display: false,
                        position: 'right'
                    },
                    scales: {
                        yAxes: [{
                            ticks: {
                                beginAtZero: true,
                                suggestedMax: 20,
                                padding: 10,
                            },
                            gridLines: {
                                drawBorder: false,
                            }
                        }],
                        xAxes: [{
                            gridLines: {
                                display: false,
                                drawBorder: false

                            }

                        }]
                    },
                    onClick: function (e) {
                        debugger;
                        var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;

                        //  const activePoints = chart.getElementAtEvent(e.event);
                        //  const clickedElementIndex = activePoints[0]._index;


                        // DurationArray

                        handleContextMenu(e, activePointLabel, "Order In Hand", this.getElementsAtEvent(e)[0]._index);
                    },
                    tooltips: {
                        enabled: true
                    },
                    hover: {
                        animationDuration: 1
                    },
                    animation: {
                        duration: 1,
                        onComplete: function () {
                            var chartInstance = this.chart,
                                ctx = chartInstance.ctx;
                            ctx.textAlign = 'center';
                            ctx.fillStyle = "rgba(0, 0, 0, 1)";
                            ctx.textBaseline = 'bottom';
                            // Loop through each data in the datasets
                            this.data.datasets.forEach(function (dataset, i) {
                                var meta = chartInstance.controller.getDatasetMeta(i);
                                meta.data.forEach(function (bar, index) {
                                    var data = dataset.data[index];
                                    ctx.fillText(data, bar._model.x, bar._model.y - 5);
                                });
                            });
                        }
                    }
                }
            });


            var barToBeShipThisMonth = document.getElementById("barToBeShipThisMonth").getContext("2d");
            //horizontalBar
            var ChartbarToBeShipThisMonth = new Chart(barToBeShipThisMonth, {
                type: 'bar',
                data: {
                    labels: [],
                    datasets: [
                            {
                                label: 'Bowser',
                                data: [],
                                backgroundColor: "rgba(55, 160, 225, 0.7)",
                                hoverBackgroundColor: "rgba(55, 160, 225, 0.7)",
                                hoverBorderWidth: 2,
                                hoverBorderColor: 'lightgrey'
                            },
                            {
                                label: 'Mario',
                                data: [],
                                backgroundColor: "rgba(225, 58, 55, 0.7)",
                                hoverBackgroundColor: "rgba(225, 58, 55, 0.7)",
                                hoverBorderWidth: 2,
                                hoverBorderColor: 'lightgrey'
                            },
                    ]
                },
                chart: {
                    type: 'bar',
                },
                options: {
                    responsive: true,
                    barRoundness: 1,
                    title: {
                        display: false,
                        text: "Chart.js - Bar Chart with Rounded Tops (drawRoundedTopRectangle Method)"
                    },
                    legend: {
                        display: true,
                    },
                    tooltips: {
                        enabled: true,
                        callbacks: {
                            label: function (tooltipItem, data) {
                                var label = data.datasets[tooltipItem.datasetIndex].label.substring(0, 3);
                                var val = data.datasets[tooltipItem.datasetIndex].data[tooltipItem.index];
                                var row = tooltipItem.index;
                                //Compcode,PlanDate,PlaningPer,PlanPCS,ProdQty,EFF,TotalDayCost,Revenue

                                var multistringText = [];
                                // do some stuff
                                multistringText.push(label + ' : ' + val);

                                return multistringText;
                            }
                        }
                    },
                    onClick: function (e) {
                        debugger;
                        var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;

                        const points = this.getElementsAtEventForMode(e, 'nearest', { intersect: true }, true);

                        if (points.length) {
                            const firstPoint = points[0];
                            var label = ChartbarToBeShipThisMonth.data.labels[firstPoint.index];
                            var value = ChartbarToBeShipThisMonth.data.datasets[firstPoint._datasetIndex].data[firstPoint._index];

                        }

                    }
                }
            });



            var ctxBuyerBar = document.getElementById("bar_BuyerUnshipped").getContext("2d");
            var bar_BuyerUnshipped = new Chart(ctxBuyerBar, {
                type: 'bar',
                height: 240,
                data: {
                    labels: [],
                    datasets: [{
                        label: 'Lac',
                        backgroundColor: [chartColors.orange, chartColors.blue, chartColors.green, chartColors.yellow, chartColors.purple, chartColors.grey, chartColors.red],
                        data: []
                    }]
                },
                chart: {
                    type: "bar",
                    height: 300,
                },
                options: {
                    responsive: true,
                    barRoundness: 1,
                    //title: {
                    //    display: false,
                    //    text: "Chart.js - Bar Chart with Rounded Tops (drawRoundedTopRectangle Method)"
                    //},
                    //plugins: {
                    //    labels: {
                    //        render: 'value'
                    //    }
                    //},
                    legend: {
                        display: false,
                        position: 'right'
                    },
                    scales: {
                        yAxes: [{
                            ticks: {
                                beginAtZero: true,
                                suggestedMax: 12,
                                padding: 5,
                            },
                            gridLines: {
                                drawBorder: false,
                            }
                        }],
                        xAxes: [{
                            gridLines: {
                                display: false,
                                drawBorder: false

                            }

                        }]
                    },
                    onClick: function (e) {
                        debugger;

                        //  var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;
                        handleContextMenu(e, "", "OrderBuyer", this.getElementsAtEvent(e)[0]._index);
                    },
                    tooltips: {
                        enabled: true
                    },
                    hover: {
                        animationDuration: 1
                    },
                    animation: {
                        duration: 1,
                        onComplete: function () {
                            var chartInstance = this.chart,
                                ctx = chartInstance.ctx;
                            ctx.textAlign = 'center';
                            ctx.fillStyle = "rgba(0, 0, 0, 1)";
                            ctx.textBaseline = 'bottom';
                            // Loop through each data in the datasets
                            this.data.datasets.forEach(function (dataset, i) {
                                var meta = chartInstance.controller.getDatasetMeta(i);
                                meta.data.forEach(function (bar, index) {
                                    var data = dataset.data[index];
                                    ctx.fillText(data, bar._model.x, bar._model.y - 5);
                                });
                            });
                        }
                    }
                }
            });

            //var ctxPremisesBar = document.getElementById("bar_BuyerUnshipped").getContext("2d");
            //var bar_PremisesUnshipped = new Chart(ctxPremisesBar, {
            //    type: 'bar',
            //    height: 240,
            //    data: {
            //        labels: [],
            //        datasets: [{
            //            label: 'Lac',
            //            backgroundColor: [chartColors.orange, chartColors.blue, chartColors.green, chartColors.yellow, chartColors.purple, chartColors.grey, chartColors.red],
            //            data: []
            //        }]
            //    },
            //    chart: {
            //        type: "bar",
            //        height: 300,
            //    },
            //    options: {
            //        responsive: true,
            //        barRoundness: 1,                 
            //        legend: {
            //            display: false,
            //            position: 'right'
            //        },
            //        scales: {
            //            yAxes: [{
            //                ticks: {
            //                    beginAtZero: true,
            //                    suggestedMax: 12,
            //                    padding: 5,
            //                },
            //                gridLines: {
            //                    drawBorder: false,
            //                }
            //            }],
            //            xAxes: [{
            //                gridLines: {
            //                    display: false,
            //                    drawBorder: false

            //                }

            //            }]
            //        },
            //        onClick: function (e) {
            //            debugger;
            //          //  handleContextMenu(e, "", "OrderBuyer", this.getElementsAtEvent(e)[0]._index);
            //        },
            //        tooltips: {
            //            enabled: true
            //        },
            //        hover: {
            //            animationDuration: 1
            //        },
            //        animation: {
            //            duration: 1,
            //            onComplete: function () {
            //                var chartInstance = this.chart,
            //                    ctx = chartInstance.ctx;
            //                ctx.textAlign = 'center';
            //                ctx.fillStyle = "rgba(0, 0, 0, 1)";
            //                ctx.textBaseline = 'bottom';
            //                // Loop through each data in the datasets
            //                this.data.datasets.forEach(function (dataset, i) {
            //                    var meta = chartInstance.controller.getDatasetMeta(i);
            //                    meta.data.forEach(function (bar, index) {
            //                        var data = dataset.data[index];
            //                        ctx.fillText(data, bar._model.x, bar._model.y - 5);
            //                    });
            //                });
            //            }
            //        }
            //    }
            //});




            function handleContextMenu(e, label, LinkType, index) {
                var offsetX = 0;
                var offsetY = 0;
                //   e.preventDefault();
                //  e.stopPropagation();
                var ReportType = 0;

                //  var $menu = $('#contextMenu');

                if (label == "Loss")
                    ReportType = 2;
                else
                    ReportType = 1;

                var Ctrl = "";
                var URL1 = "", URL2 = "", URL3 = "", URL4 = "", URL5 = "", URL6 = "";
                if (LinkType == "Order Analysis") {
                    URL1 = "SalePremises_Wise.aspx?ReportType=Premises&GraphType=" + ReportType + "";
                    URL2 = "SalePremises_Wise.aspx?ReportType=Buyer&GraphType=" + ReportType + "";
                    URL3 = "SalePremises_Wise.aspx?ReportType=PDMerchant&GraphType=" + ReportType + "";
                    Ctrl = "contextMenu";

                    var x = (label == "Loss" ? 200 : 0);// parseInt(e.clientX - offsetX);
                    var y = e.pageY - 800;
                    $('#' + Ctrl).css({ left: x, top: y });

                    $('#' + Ctrl).empty();
                    $('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Premises Wise</a></li>")
                    $('#' + Ctrl).append("<li><a href='" + URL2 + "' target='_self' >Buyer Wise</a></li>")
                    $('#' + Ctrl).append("<li><a href='" + URL3 + "' target='_self' >PD Merchant Wise</a></li>")

                }

                if (LinkType == "Order In Hand") {
                    var Date = DurationArray[index].split(' To ');
                    var hdProjected = $("#hdProjected").val();

                    if (hdProjected == 0) {
                        URL1 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=2&ReportGroup=Premises&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                        URL2 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=2&ReportGroup=Buyer&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                        URL3 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=2&ReportGroup=PD Merchant&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                    }
                    else {
                        URL1 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=7&ReportGroup=Premises&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                        URL2 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=7&ReportGroup=Buyer&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                        URL3 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=7&ReportGroup=PD Merchant&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                    }
                    URL4 = "/ShippedOrders/Graph/UnShippedOrders/Default.aspx?&Mode=&ChangeMasterPage=true&Fillter=hide&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                    URL5 = "/ShippedOrders/Graph/UnShippedOrders/Default.aspx?&Mode=BUYERWISE&ChangeMasterPage=true&Fillter=hide&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                    URL6 = "/ShippedOrders/Graph/UnShippedOrders_MerchantWise/Default.aspx?&Mode=MERCHANTWISE&ChangeMasterPage=true&Fillter=hide&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";

                    Ctrl = "bar_contextMenu";

                    var x = parseInt(e.clientX - offsetX);
                    var y = parseInt(e.clientY - offsetY);
                    $('#' + Ctrl).css({ left: x, top: y });

                    $('#' + Ctrl).empty();

                    var strGraph = '';

                    if (hdProjected == 0) {
                        strGraph = '  <div class="classGraph"><li>Graph</li> </div>';
                        strGraph += ' <div  class="hiderclassGraph" style="display:none" > ';
                        strGraph += "<li><a href='" + URL4 + "' target='_self' >Premises Wise</a></li>";
                        strGraph += "<li><a href='" + URL5 + "' target='_self' >Buyer Wise</a></li>";
                        strGraph += "<li><a href='" + URL6 + "' target='_self' >PD Merchant Wise</a></li>";
                        strGraph += ' </div> ';
                    }

                    strGraph += '  <div class="classReport"><li>Report</li> </div>';
                    strGraph += ' <div  class="hiderclassReport" style="display:none" >  ';
                    strGraph += "<li><a href='" + URL1 + "' target='_self' >Premises Wise</a></li>";
                    strGraph += "<li><a href='" + URL2 + "' target='_self' >Buyer Wise</a></li>";
                    strGraph += "<li><a href='" + URL3 + "' target='_self' >PD Merchant Wise</a></li>";
                    strGraph += '</div> ';

                    //$('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Premises Wise</a></li>");
                    //$('#' + Ctrl).append("<li><a href='" + URL2 + "' target='_self' >Buyer Wise</a></li>");
                    //$('#' + Ctrl).append("<li><a href='" + URL3 + "' target='_self' >PD Merchant Wise</a></li>");

                    $('#' + Ctrl).append(strGraph);

                    $('.classGraph').click(function () {
                        $('.hiderclassGraph').toggle();
                    });
                    $('.classReport').click(function () {
                        $('.hiderclassReport').toggle();
                    });


                }
                if (LinkType == "OrderBuyer") {
                    var Date = DurationBuyerArray[index][0].split(' To ');

                    var ReportTypeUnshipped = $("#ddlReportTypeUnshipped").find("option:selected").val();

                    var Status = 2;
                    if (hdProjected == 1) {
                        Status = 7;
                    }

                    Ctrl = "bar_BuyerUnshippedMenu";
                    $('#' + Ctrl).empty();

                    if (ReportTypeUnshipped == "Buyer") {
                        URL1 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=" + Status + "&ReportGroup=Premises&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&Buyer=" + DurationBuyerArray[index][1] + "";
                        URL2 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=" + Status + "&ReportGroup=Buyer&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&Buyer=" + DurationBuyerArray[index][1] + "";
                        URL3 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=" + Status + "&ReportGroup=PD Merchant&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&Buyer=" + DurationBuyerArray[index][1] + "";

                        $('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Premises Wise</a></li>")
                        $('#' + Ctrl).append("<li><a href='" + URL3 + "' target='_self' >PD Merchant Wise</a></li>")
                    }

                    if (ReportTypeUnshipped == "Premises") {

                        URL1 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=" + Status + "&ReportGroup=Buyer&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&CompCode=" + DurationBuyerArray[index][1] + "";
                        URL2 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=" + Status + "&ReportGroup=PD Merchant&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&CompCode=" + DurationBuyerArray[index][1] + "";

                        $('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Buyer Wise</a></li>")
                        $('#' + Ctrl).append("<li><a href='" + URL2 + "' target='_self' >PD Merchant Wise</a></li>")
                    }

                    if (ReportTypeUnshipped == "PDMerchant") {
                        URL1 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=" + Status + "&ReportGroup=Premises&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&PDMerchant=" + DurationBuyerArray[index][1] + "";
                        URL2 = "OrderSummary.aspx?ReportType=0&DelDateType=1&Status=" + Status + "&ReportGroup=Buyer&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&PDMerchant=" + DurationBuyerArray[index][1] + "";

                        $('#' + Ctrl).append("<li><a href='" + URL2 + "' target='_self' >Buyer Wise</a></li>")
                        $('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Premises Wise</a></li>")
                    }


                    var x = e.pageX;
                    var y = e.pageY - 400;

                    $('#' + Ctrl).css({ left: x, top: y });
                }


                if (LinkType == "LinePlanning") {

                    Ctrl = "Tooltip_AvailableMinute";

                    URL1 = "/Production/Report/LinePlan/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[index][1]
                        + "&ToDate=" + AvailableMinute[index][2] + "&Compcode=" + AvailableMinute[index][0] + "";

                    URL2 = "/Production/Report/LinePlan_Available/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[index][1]
                        + "&ToDate=" + AvailableMinute[index][2] + "&Compcode=" + AvailableMinute[index][0] + "";

                    $('#' + Ctrl).empty();
                    $('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Planned</a></li>")
                    $('#' + Ctrl).append("<li><a href='" + URL2 + "' target='_self' >Available</a></li>")

                    var x = e.pageX;
                    var y = e.pageY - 350;

                    //var x = 150;//parseInt(e.clientY + 40);
                    //var y = parseInt(e.clientY - 70);
                    //     alert(x + "," + y);
                    $('#' + Ctrl).css({ left: x, top: y });
                }



                $('#' + Ctrl).show();
                return (false);
            }

            $('#bar_contextMenu').mouseleave(function () {
                $(this).hide();
            });

            $('#contextMenu').mouseleave(function () {
                $(this).hide();
            });

            $('#Tooltip_AvailableMinute').mouseleave(function () {
                $(this).hide();
            });
            $('#bar_BuyerUnshippedMenu').mouseleave(function () {
                $(this).hide();
            });

            menu = function (n) {
                console.log("select menu " + n);
                $(this).hide();
            }


            var DurationBuyerArray = [];
            function BindBuyerUnshippedOrder(myBar, URL, projected) {

                var ReportType = $("#ddlReportTypeUnshipped").find("option:selected").val();
                if (projected == 0)
                    $("#HTitleOrderInHandBuyer").text("Order In Hand Qty -");
                else
                    $("#HTitleOrderInHandBuyer").text("Projected Qty -");

                $.ajax(
              {
                  type: "GET",
                  url: URL + "/BindBuyerUnshippedOrder",
                  contentType: "application/json; charset=utf-8",
                  async: false,
                  data: { ReportType: JSON.stringify(ReportType), projected: JSON.stringify(projected) },
                  dataType: "json",
                  success: function (response) {
                      var sou = response.d;
                      var region = [];
                      DurationBuyerArray = [];
                      var valueAmount = [];
                      var Qty = 0;
                      var TotalQty = 0;
                      for (var i in sou) {
                          region.push(sou[i].Name);
                          var arr1 = [sou[i].Name1, sou[i].Name2];
                          DurationBuyerArray.push(arr1);

                          valueAmount.push(sou[i].Amount);
                          Qty += sou[i].Amount;
                          TotalQty += sou[i].Amount2;
                      }

                      //  $("#HOrderInHand").html("" + (parseFloat(TotalQty) / 100000).toFixed(0) + " (In Lac)");
                  
                          $("#HOrderInHandBuyer").html("" + (parseFloat(TotalQty) / 100000).toFixed(0) + " (In Lac)");
                     

                      myBar.data.labels = region;
                      //myBar.data.datasets[0].label = Name1;
                      myBar.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                      myBar.update();

                  },
                  failure: function (errMsg) {
                      $('#errorMessage').text(errMsg);
                  }
              });

            }


            var DurationArray = [];
            function BindUnshippedOrder(myBar, URL, Projected) {
                $("#hdProjected").val(Projected);

                $.ajax(
              {
                  type: "GET",
                  url: URL + "/BindUnshippedOrder",
                  contentType: "application/json; charset=utf-8",
                  async: false,
                  data: { Projected: JSON.stringify(Projected) },
                  dataType: "json",
                  success: function (response) {
                      var sou = response.d;
                      var region = [];
                      DurationArray = [];
                      var valueAmount = [];
                      var Qty = 0;
                      var TotalQty = 0;
                      var TotalProjectedQty = 0;
                      var ShowQty = 0;
                      for (var i in sou) {

                          if (Projected == 0)
                              ShowQty = sou[i].Amount;
                          else
                              ShowQty = (sou[i].Amount3 / 100000).toFixed(1);

                          if (ShowQty != 0) {
                              valueAmount.push(ShowQty);
                              region.push(sou[i].Name);
                              DurationArray.push(sou[i].Name1);
                          }

                          Qty += sou[i].Amount;
                          TotalQty += sou[i].Amount2;
                          TotalProjectedQty += sou[i].Amount3;
                      }

                      if (Projected == 0) {
                          $("#HProjectedOrder").html("/Projected-" + (parseFloat(TotalProjectedQty) / 100000).toFixed(0) + " (In Lac)");

                          $("#HOrderInHand").html("" + (parseFloat(TotalQty) / 100000).toFixed(0) + " (In Lac)");

                          $("#txtUnshipped").text(Number(TotalQty / 100000).toLocaleString('en-IN'));
                      }

                      myBar.data.labels = region;
                      //myBar.data.datasets[0].label = Name1;
                      myBar.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                      myBar.update();

                  },
                  failure: function (errMsg) {
                      $('#errorMessage').text(errMsg);
                  }
              });

            }


            function BindUnshippedOrderPremiseswise(myBar, URL) {

                $.ajax(
              {
                  type: "GET",
                  url: URL + "/BindUnshippedOrderPremiseswise",
                  contentType: "application/json; charset=utf-8",
                  async: false,
                  data: {},
                  dataType: "json",
                  success: function (response) {
                      var sou = response.d;

                      var region = [];
                      var valueAmount = [];
                      var valueAmount2 = [];
                      var Qty = 0;
                      var Qty2 = 0;
                      var Name1 = "";
                      var Name2 = "";

                      var j = 0;
                      for (var i in sou) {
                          region.push(sou[i].Name);
                          valueAmount.push(sou[i].Amount.toFixed(2));
                          valueAmount2.push(sou[i].Amount2.toFixed(2));
                          Qty += sou[i].Amount;
                          Qty2 += sou[i].Amount2;

                          Name1 = sou[i].Name1;
                          Name2 = sou[i].Name2;

                      }


                      myBar.data.labels = region;
                      myBar.data.datasets[0].label = Name1 + " (" + Qty.toFixed(2) + ")";
                      myBar.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                      myBar.data.datasets[1].label = Name2 + " (" + Qty2.toFixed(2) + ")";
                      myBar.data.datasets[1].data = valueAmount2;
                      myBar.update();

                  },
                  failure: function (errMsg) {
                      $('#errorMessage').text(errMsg);
                  }
              });

            }



            var CtrlURL = "Dashboard.aspx";

            window.parent.Reset();
            // BindSaleYear(CtrlURL);

            BindUnshippedOrder(myBar, CtrlURL, 0);
            BindBuyerUnshippedOrder(bar_BuyerUnshipped, CtrlURL, 0);
            BindUnshippedOrderPremiseswise(ChartbarToBeShipThisMonth, CtrlURL);
            //  BindAvailableMinute(ChartbarAvailableMinute, CtrlURL);
            //  BindEff(ChartbarProductionEff, CtrlURL);
            //  BindRevenue(ChartBarLossRevenue, CtrlURL)
            //  BindYearRevenue(barYearRevenue, CtrlURL);
            //  BindProfitLoss(ProfitLossChart, CtrlURL);


            $("#HOrderInHand").click(function myfunction() {
                  $("#bar_BuyerUnshipped").css('height', '');

                $("#DvUnshippedQtyDetail").addClass("col-md-12");
                $("#DvGarmentToShip").show();
                //$("#DvPremisesUnshippedQtyDetail").hide();
               $("#DvUnshippedQtyDetail").removeClass('col-md-8');

                $("#bar_contextOrderInHand").slideDown();

                BindUnshippedOrder(myBar, CtrlURL, 0);
                BindBuyerUnshippedOrder(bar_BuyerUnshipped, CtrlURL, 0);
            })

            $("#HProjectedOrder").click(function myfunction() {
                // $("#bar_BuyerUnshipped").css("height", 300);
                $("#DvGarmentToShip").hide();
              //  $("#DvPremisesUnshippedQtyDetail").show();
                $("#DvUnshippedQtyDetail").removeClass("col-md-12");
                $("#DvUnshippedQtyDetail").addClass('col-md-8');

                BindUnshippedOrder(myBar, CtrlURL, 1);
                BindBuyerUnshippedOrder(bar_BuyerUnshipped, CtrlURL, 1);

            })

            $("#bar_contextOrderInHand").mouseleave(function myfunction() {
                $("#bar_contextOrderInHand").slideUp()
            })

            $("#HOrderInHandBuyer").click(function myfunction() {
                $("#bar_contextOrderInHandBuyer").slideDown()
            })

            $("#bar_contextOrderInHandBuyer").mouseleave(function myfunction() {
                $("#bar_contextOrderInHandBuyer").slideUp()
            })

            $("#btnExecute", window.parent.document).click(function () {
                BindProfitLoss(ProfitLossChart, CtrlURL);
            });

            $("#ddlReportTypeUnshipped").change(function () {
                var Projected = $("#hdProjected").val();
                BindBuyerUnshippedOrder(bar_BuyerUnshipped, CtrlURL, Projected);
            });

            //$(".header").click(function () {

            //    $header = $(this);
            //    //getting the next element
            //    $content = $header.next();
            //    //open up the content needed - toggle the slide- if visible, slide up, if not slidedown.
            //    $content.slideToggle(500, function () {
            //        //execute this after slideToggle is done
            //        //change text of header based on visibility of content div
            //        $header.text(function () {
            //            //change text based on condition
            //            return $content.is(":visible") ? "Collapse" : "Expand";
            //        });
            //    });

            //});

            //  BindDelaydOrder(lineChart2, CtrlURL);
            //   BindEff(lineChart3, CtrlURL)
            //   BindSale(lineChart4, CtrlURL);


        </script>


    </form>
</body>
</html>
