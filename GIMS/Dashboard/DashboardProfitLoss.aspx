<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_DashboardProfitLoss" CodeFile="DashboardProfitLoss.aspx.cs" %>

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

        .apexcharts-legend.position-bottom.apexcharts-align-center, .apexcharts-legend.position-top.apexcharts-align-center {
            justify-content: center;
        }

        .apexcharts-legend.position-bottom, .apexcharts-legend.position-top {
            flex-wrap: wrap;
        }

        .apexcharts-legend {
            display: flex;
            overflow: auto;
            padding: 0 10px;
        }

            .apexcharts-legend.position-bottom .apexcharts-legend-series, .apexcharts-legend.position-top .apexcharts-legend-series {
                display: flex;
                align-items: center;
            }

        .apexcharts-legend-marker {
            position: relative;
            display: inline-block;
            cursor: pointer;
            margin-right: 3px;
            border-style: solid;
        }

        .apexcharts-legend-series {
            cursor: pointer;
            line-height: normal;
        }
    </style>


</head>
<body>
    <form id="form1" runat="server">

        <div style="width: 95%; height: 100%;">
            <section class="section">

                <div class="row mb-2">

                    <div class="col-12 col-md-8">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <%-- <h4>Year on Year Revenue</h4>--%>
                                    <h4>Month Wise Sale </h4>
                                </div>
                                <div class="card-body">
                                    <div id="RevenueChart"></div>
                                    <div class="apexcharts-legend apexcharts-align-center position-bottom" xmlns="http://www.w3.org/1999/xhtml" style="inset: auto 0px 1px; position: absolute; max-height: 150px;">

                                        <div class="apexcharts-legend-series" style="margin: 2px 5px;" rel="2" seriesname="2021xx1102x25xxwithxprojectedx413x11" data:collapsed="false">
                                            <span class="apexcharts-legend-marker" style="background: rgb(0, 227, 150) none repeat scroll 0% 0% !important; color: rgb(0, 227, 150); height: 12px; width: 12px; left: 0px; top: 0px; border-width: 0px; border-color: rgb(255, 255, 255); border-radius: 12px;" rel="2" data:collapsed="false"></span>
                                            <span class="apexcharts-legend-text" style="color: rgb(55, 61, 63); font-size: 12px; font-weight: 400; font-family: Helvetica, Arial, sans-serif;" rel="2" i="1" data:default-text="2021%20(1102.25)%20with%20projected-413.11" data:collapsed="false">Sale</span>
                                            <span class="apexcharts-legend-text" style="color: rgb(55, 61, 63); font-size: 12px; font-weight: 400; font-family: Helvetica, Arial, sans-serif; display: none;" rel="2" i="1" data:default-text="2021%20(1102.25)%20with%20projected-413.11" data:collapsed="false" id="spn_2">2021 (1102.25) with projected-413.11</span>
                                        </div>

                                        <div class="apexcharts-legend-series" style="margin: 2px 5px;" rel="1" seriesname="2020xx743x26x" data:collapsed="false">
                                            <span class="apexcharts-legend-marker" style="background: rgb(0, 143, 251) none repeat scroll 0% 0% !important; color: rgb(0, 143, 251); height: 12px; width: 12px; left: 0px; top: 0px; border-width: 0px; border-color: rgb(255, 255, 255); border-radius: 12px;" rel="1" data:collapsed="false"></span>
                                            <span class="apexcharts-legend-text" style="color: rgb(55, 61, 63); font-size: 12px; font-weight: 400; font-family: Helvetica, Arial, sans-serif; display: none;" rel="1" i="0" data:default-text="2020%20(743.26)" data:collapsed="false" id="spn_1">2020 (743.26)</span>
                                            <span class="apexcharts-legend-text" style="color: rgb(55, 61, 63); font-size: 12px; font-weight: 400; font-family: Helvetica, Arial, sans-serif;" rel="1" i="0" data:default-text="2020%20(743.26)" data:collapsed="false">In Hand</span>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-12 col-md-4">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem;">Yearly Sales Comparison</h3>
                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12">
                                            <canvas id="DvSale" height="250"></canvas>
                                            <ul id="SalecontextMenu" class="contextMenu" style="display: none;">
                                                <%-- <li class="menu-item" onclick="menuItem(1)">Only include 2018</li>
                                                <li class="menu-item" onclick="menuItem(2)">Exclude 2018</li>--%>
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-12 col-md-4">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.0rem;">Profitable / loss making Order Summary</h3>
                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12">
                                            <canvas id="DvProfitLoss" height="250"></canvas>
                                            <ul id="contextMenu" class="contextMenu" style="display: none;">
                                                <%-- <li class="menu-item" onclick="menuItem(1)">Only include 2018</li>
                                                <li class="menu-item" onclick="menuItem(2)">Exclude 2018</li>--%>
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-12 col-md-8">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <div class="row">
                                        <div class="col-md-7 col-12">
                                            <h3 class='card-heading p-1 pl-3' style="font-size: 1.0rem;" id="HeaderProfitLoss">Year Profit / Loss </h3>
                                        </div>
                                        <div class="col-md-2 col-6">
                                            <select id="ddlReportTypeprofitlossYear" class="form-select" style="width: 110px; float: right;">
                                                <option value="2023">2023 Year</option>
                                                <option value="2022">2022 Year</option>
                                                <option value="2021">2021 Year</option>
                                                <option value="2020">2020 Year</option>
                                                <option value="2019">2019 Year</option>
                                                <option value="2018">2018 Year</option>
                                                <option value="2017">2017 Year</option>
                                                <%--                                <option value="month">Year wise</option>
                                                <option value="Premises">Premises</option>--%>
                                            </select>
                                        </div>
                                        <div class="col-md-3 col-6">
                                            <select id="ddlReportTypeprofitloss" class="form-select" style="float: right;">
                                                <option value="month">Month wise</option>
                                                <option value="Premises">Premises wise</option>
                                                <option value="BuyerTop10">Buyer Top 10</option>
                                                <option value="Buyer">Buyer wise</option>
                                                <option value="PDMerchant">PD Merchant wise</option>
                                            </select>
                                        </div>
                                    </div>
                                </div>
                                <div class="card-body" style="margin-top: -5px; max-height: 300px;">
                                    <div class="row">
                                        <div class="col-md-12 col-12">
                                            <%-- height="300"--%>
                                            <canvas id="barMonthProfitLoss"></canvas>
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

            var LegendName = [];
            var RevenueTitle = [];
            var YearRevenuebarOptions = {
                series: [
                    {
                        name: "series1",
                        data: [31, 40, 28, 51, 42, 109, 100],
                    },
                    {
                        name: "series2",
                        data: [11, 32, 45, 32, 34, 52, 41],
                    },
                ],
                chart: {
                    height: 300,
                    type: "area",
                },
                dataLabels: {
                    enabled: true,
                },
                stroke: {
                    curve: "smooth",
                }
            };

            var barMonthProfitLoss = document.getElementById("barMonthProfitLoss").getContext("2d");
            if ($(window).width() < 700) {
                barMonthProfitLoss.canvas.height = 300;
            }
            else {
                barMonthProfitLoss.canvas.height = 120;
            }

            var barYearRevenue = new ApexCharts(document.querySelector("#RevenueChart"), YearRevenuebarOptions);
            barYearRevenue.render();
            function BindYearRevenue(barYearRevenue, URL) {

                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindYearRevenue",
                        contentType: "application/json; charset=utf-8",
                        async: false,
                        data: {},
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d;

                            var Name = [];
                            var Amount = [];
                            var Amount1 = [];
                            

                            var S_Name1 = "";
                            var S_Name1_1 = "";
                            var S_Name2 = "";
                         //   var RevenueTitle = "";



                            for (var i in sou) {
                                Name.push(sou[i].Name);
                                RevenueTitle.push(sou[i].Name4);


                                if (sou[i].Amount != "0" && sou[i].Amount != "0.00")
                                    Amount.push(sou[i].Amount);

                                if (sou[i].Amount2 != "0" && sou[i].Amount2 != "0.00")
                                    Amount1.push(sou[i].Amount2);
                                 
                                S_Name1 = sou[i].Name1;
                                S_Name1_1 = sou[i].Name1 + sou[i].Name3;
                                S_Name2 = sou[i].Name2;
                                S_Name4 = sou[i].Name4;

                                $("#spn_1").text(S_Name2);
                                $("#spn_2").text(S_Name1 + sou[i].Name3);

                            }

                            LegendName.push(S_Name2);
                            LegendName.push(S_Name1_1);

                            barYearRevenue.updateOptions({
                                series: [{
                                    name: S_Name2,
                                    data: Amount1
                                }, {
                                    name: S_Name1,
                                    data: Amount
                                }],
                                xaxis: {
                                    categories: Name
                                },
                                legend: {
                                    show: false,
                                    customLegendItems: LegendName
                                },
                                //legend: {
                                //    tooltipHoverFormatter: function (seriesName, opts) {
                                //        //alert(seriesName);
                                //        //return seriesName + ' - <strong>' + opts.w.globals.series[opts.seriesIndex][opts.dataPointIndex] + '</strong>'

                                //        return '1';
                                //    }
                                //}
                                //tooltip: {
                                //    shared: true,
                                //    intersect: false,
                                //    y: [{
                                //        formatter: function (y) {
                                //            if (typeof y !== "undefined") {
                                //                return y.toFixed(2);
                                //            }
                                //            return y;

                                //        }
                                //    }, {
                                //         formatter: function (y) {
                                //            if (typeof y !== "undefined") {
                                //                //alert(y);
                                //                var s = y.toFixed(2).toString().split(')');

                                //                return y.toFixed(2) + " $";
                                //            }
                                //            return y;
                                //        }
                                //    }]
                                //}
                                tooltip: {
                                    custom: function ({ series, seriesIndex, dataPointIndex, w }) {

                                        var str = '';
                                        //'<div class="arrow_box">' +
                                        //  "<span>" + LegendName[seriesIndex] + ": " + series[0][dataPointIndex] +  "</span>" +                                   
                                        //  "</div>"

                                        str += ' <div class="apexcharts-tooltip-series-group apexcharts-active" style = "order: 1; display: flex;" >';
                                        str += '    <span class="apexcharts-tooltip-marker" style="background-color: rgb(0, 143, 251);"></span>';
                                        str += '    <div class="apexcharts-tooltip-text" style="font-family: Helvetica, Arial, sans-serif; font-size: 12px;">';
                                        str += '        <div class="apexcharts-tooltip-y-group">';
                                        str += '            <span class="apexcharts-tooltip-text-label">' + LegendName[seriesIndex] + ': </span>';
                                        if( RevenueTitle[dataPointIndex] != "")
                                            str += '            <span class="apexcharts-tooltip-text-value">' + series[0][dataPointIndex] +  RevenueTitle[dataPointIndex] + ' </span>';
                                        else
                                            str += '            <span class="apexcharts-tooltip-text-value">' + series[0][dataPointIndex] + ' </span>';
                                        str += '        </div>';
                                        str += '        <div class="apexcharts-tooltip-z-group">';
                                        str += '            <span class="apexcharts-tooltip-text-z-label"></span>';
                                        str += '            <span class="apexcharts-tooltip-text-z-value"></span>';
                                        str += '        </div>';
                                        str += '    </div>';
                                        str += ' </div>';
                                        return str;
                                    }
                                }
                            })


                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

            }



            //horizontalBar
            // barMonthProfitLoss.canvas.parentNode.style.height = '300';
            //barMonthProfitLoss.canvas.height = 120;
            var ChartMonthProfitLossChart = new Chart(barMonthProfitLoss, {
                type: 'bar',
                data: {
                    labels: [],
                    datasets: [
                        {
                            label: 'Bowser',
                            data: [],
                            backgroundColor: "Green",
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
                    scales: {
                        yAxes: [{
                            stacked: true,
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
                            stacked: true,
                            gridLines: {
                                display: false,
                                drawBorder: false
                            }
                        }]
                    },
                    responsive: true,
                    barRoundness: 1,
                    title: {
                        display: false,
                        text: "Chart.js - Bar Chart with Rounded Tops (drawRoundedTopRectangle Method)"
                    },
                    legend: {
                        display: true,
                    },
                    onClick: function (e) {
                        debugger;
                        var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;
                        alert(activePointLabel);
                    },
                    //animation: {
                    //    duration: 1,
                    //    onComplete: function () {
                    //        var chartInstance = this.chart,
                    //            ctx = chartInstance.ctx;
                    //        ctx.textAlign = 'center';
                    //        ctx.fillStyle = "rgba(0, 0, 0, 1)";
                    //        ctx.textBaseline = 'bottom';
                    //        // Loop through each data in the datasets
                    //        this.data.datasets.forEach(function (dataset, i) {
                    //            var meta = chartInstance.controller.getDatasetMeta(i);
                    //            meta.data.forEach(function (bar, index) {
                    //                var data = dataset.data[index];
                    //                ctx.fillText(data, bar._model.x, bar._model.y - 7);
                    //            });
                    //        });
                    //    }
                    //},
                    hover: {
                        mode: 'label',
                    },
                    tooltips: {
                        enabled: true,
                        callbacks: {
                            label: function (tooltipItem, data) {
                                var label = data.labels[tooltipItem.index];
                                var val = data.datasets[tooltipItem.datasetIndex].data[tooltipItem.index];
                                var row = tooltipItem.index;
                                //Compcode,PlanDate,PlaningPer,PlanPCS,ProdQty,EFF,TotalDayCost,Revenue

                                var multistringText = [];
                                // do some stuff
                                multistringText.push('Sale        : ' + Arr_MonthProfitLoss[row][0] + ' \n');
                                multistringText.push('Profit       : ' + Arr_MonthProfitLoss[row][1] + ' \n');
                                multistringText.push('Loss       : ' + Arr_MonthProfitLoss[row][2] + ' \n');

                                return multistringText;
                            }
                        }
                    },
                }
            });



            var ctxSaleChart = document.getElementById("DvSale").getContext('2d');
            var SaleChart = new Chart(ctxSaleChart, {
                type: 'bar',
                //data: {
                //    labels: ["Sale" ],
                //    datasets: [{
                //        data: [12, 19, 3],
                //        backgroundColor: chartColors.blue
                //    }]
                //},
                data: {
                    labels: [],
                    datasets: [
                        {
                            label: [],
                            data: [],
                            backgroundColor: "Blue",
                            hoverBackgroundColor: "rgba(55, 160, 225, 0.7)",
                            hoverBorderWidth: 2,
                            hoverBorderColor: 'lightgrey'
                        },
                        {
                            label: [],
                            data: [],
                            backgroundColor: "Orange",
                            hoverBackgroundColor: "rgba(225, 58, 55, 0.7)",
                            hoverBorderWidth: 2,
                            hoverBorderColor: 'lightgrey'
                        },
                    ]
                },
                dataLabels: {
                    enabled: true,
                },
                //onComplete: function () {
                //    var chartInstance = this.chart,
                //        ctx = chartInstance.ctx;
                //    ctx.textAlign = 'center';
                //    ctx.fillStyle = "rgba(0, 0, 0, 1)";
                //    ctx.textBaseline = 'bottom';
                //    // Loop through each data in the datasets
                //    this.data.datasets.forEach(function (dataset, i) {
                //        var meta = chartInstance.controller.getDatasetMeta(i);
                //        meta.data.forEach(function (bar, index) {
                //            var data = dataset.data[index];
                //            ctx.fillText(data, bar._model.x, bar._model.y - 5);
                //        });
                //    });
                //},
                options: {
                    scales: {
                        yAxes: [{
                            stacked: true,
                            display: true,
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
                            stacked: true,
                            display: true,
                            gridLines: {
                                display: true,
                                drawBorder: false
                            }
                        }]
                    },
                    plugins: {
                        labels: {
                            render: 'value'
                        }
                    },
                    legend: {
                        display: false,
                        position: 'right'
                    },
                    onClick: function (e) {
                        var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;
                        //  alert(activePointLabel);
                        // $("#linkSalePremises").trigger();
                        //if (activePointLabel == "Loss")
                        //    window.open("SalePremises_Wise.aspx?GraphType=2&ReportType=Premises", "_self");
                        //else
                        //    window.open("SalePremises_Wise.aspx?GraphType=1&ReportType=Premises", "_self");
                        handleContextMenu(e, activePointLabel, "Order Analysis", this.getElementsAtEvent(e)[0]._index);
                    },
                    hover: {
                        animationDuration: 1,
                        mode: 'label',
                    },
                    tooltips: {
                        enabled: true,
                        callbacks: {
                            label: function (tooltipItem, data) {
                                var label = data.labels[tooltipItem.index];
                                var val = data.datasets[tooltipItem.datasetIndex].data[tooltipItem.index];
                                var row = tooltipItem.index;
                                //Compcode,PlanDate,PlaningPer,PlanPCS,ProdQty,EFF,TotalDayCost,Revenue

                                var multistringText = [];
                                // do some stuff
                                if (parseFloat(Arr_Sale[row][0]) > 0)
                                    multistringText.push('Ship Qty     : ' + Arr_Sale[row][2] + ' In Lac \n');

                                if (parseFloat(Arr_Sale[row][0]) > 0)
                                    multistringText.push('Sale         : ' + Arr_Sale[row][0] + ' \n');

                                if (parseFloat(Arr_Sale[row][1]) > 0)
                                    multistringText.push('In Hand : ' + Arr_Sale[row][1] + ' \n');

                                if (parseFloat(Arr_Sale[row][0]) > 0 && parseFloat(Arr_Sale[row][1]) > 0)
                                    multistringText.push('Total        : ' + (parseFloat(Arr_Sale[row][0]) + parseFloat(Arr_Sale[row][1])).toFixed(2) + ' \n');

                                return multistringText;
                            }
                        }
                    },
                    animation: {
                        duration: 1,
                        onComplete: function () {
                            var chartInstanceMain = this;
                            var chartInstance = this.chart,
                                ctx = chartInstance.ctx;
                            ctx.textAlign = 'center';
                            ctx.fillStyle = "rgba(0, 0, 0, 1)";
                            ctx.textBaseline = 'bottom';


                            // Loop through each data in the datasets
                            var meta = chartInstance.controller.getDatasetMeta(1);
                            meta.data.forEach(function (bar, index) {
                                var data = chartInstanceMain.data.datasets[0].data[index];
                                var data1 = chartInstanceMain.data.datasets[1].data[index];
                                ctx.fillText((data + data1).toFixed(2), bar._model.x, bar._model.y - 5);
                            });


                            // Loop through each data in the datasets
                            //this.data.datasets.forEach(function (dataset, i) {
                            //    var meta = chartInstance.controller.getDatasetMeta(i);
                            //    meta.data.forEach(function (bar, index) {
                            //        var data = dataset.data[index];
                            //        ctx.fillText(data, bar._model.x, bar._model.y + 5);
                            //    });
                            //});
                        }
                    }
                }
            });

            var ctxProfitLoss = document.getElementById("DvProfitLoss").getContext('2d');
            var ProfitLossChart = new Chart(ctxProfitLoss, {
                type: 'bar',
                //data: {
                //    //labels: ["Profit", "Loss", ],
                //    //datasets: [{
                //    //    data: [12, 19, 3],
                //    //    backgroundColor: [chartColors.green, chartColors.red]
                //    //}]
                //},
                data: {
                    labels: [],
                    datasets: [
                        {
                            label: 'Profit',
                            data: [],
                            backgroundColor: "Green",
                            hoverBackgroundColor: "rgba(55, 160, 225, 0.7)",
                            hoverBorderWidth: 2,
                            hoverBorderColor: 'lightgrey'
                        },
                        {
                            label: 'Loss',
                            data: [],
                            backgroundColor: "rgba(225, 58, 55, 0.7)",
                            hoverBackgroundColor: "rgba(225, 58, 55, 0.7)",
                            hoverBorderWidth: 2,
                            hoverBorderColor: 'lightgrey'
                        }, {
                            label: 'Sale',
                            data: [],
                            backgroundColor: "Blue",
                            hoverBackgroundColor: "rgba(55, 160, 225, 0.7)",
                            hoverBorderWidth: 2,
                            hoverBorderColor: 'lightgrey'
                        }
                    ]
                },
                dataLabels: {
                    enabled: true,
                },
                options: {
                    scales: {
                        yAxes: [{
                            stacked: true,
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
                            stacked: true,
                            gridLines: {
                                display: false,
                                drawBorder: false
                            }
                        }]
                    },
                    plugins: {
                        labels: {
                            render: 'value'
                        }
                    },
                    legend: {
                        display: false,
                        position: 'right'
                    },
                    onClick: function (e) {
                        var xLabel = this.scales['x-axis-0'].getValueForPixel(e.x);

                        if (xLabel != "") {
                            $("#ddlReportTypeprofitlossYear").val(this.scales['x-axis-0'].ticks[xLabel]).find("option:selected");
                            BindMonthProfitLoss(ChartMonthProfitLossChart, CtrlURL);
                        }
                    },
                    //onClick: function (e) {
                    //    var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;
                    //    //  alert(activePointLabel);
                    //    // $("#linkSalePremises").trigger();
                    //    //if (activePointLabel == "Loss")
                    //    //    window.open("SalePremises_Wise.aspx?GraphType=2&ReportType=Premises", "_self");
                    //    //else
                    //    //    window.open("SalePremises_Wise.aspx?GraphType=1&ReportType=Premises", "_self");
                    //    handleContextMenu(e, activePointLabel, "Order Analysis", this.getElementsAtEvent(e)[0]._index);
                    //},
                    tooltips: {
                        enabled: true
                    },
                    hover: {
                        animationDuration: 1,
                        mode: 'label',
                    },
                    tooltips: {
                        enabled: true,
                        callbacks: {
                            label: function (tooltipItem, data) {
                                var label = data.labels[tooltipItem.index];
                                var val = data.datasets[tooltipItem.datasetIndex].data[tooltipItem.index];
                                var row = tooltipItem.index;
                                //Compcode,PlanDate,PlaningPer,PlanPCS,ProdQty,EFF,TotalDayCost,Revenue

                                var multistringText = [];
                                // do some stuff
                                multistringText.push('Sale        : ' + Arr_ProfitLoss[row][0] + ' \n');
                                multistringText.push('Profit       : ' + Arr_ProfitLoss[row][1] + ' \n');
                                multistringText.push('Loss       : ' + Arr_ProfitLoss[row][2] + ' \n');

                                return multistringText;
                            }
                        }
                    }
                    //,animation: {
                    //    duration: 1,
                    //    onComplete: function () {
                    //        var chartInstance = this.chart,
                    //            ctx = chartInstance.ctx;
                    //        ctx.textAlign = 'center';
                    //        ctx.fillStyle = "rgba(0, 0, 0, 1)";
                    //        ctx.textBaseline = 'bottom';
                    //        // Loop through each data in the datasets
                    //        this.data.datasets.forEach(function (dataset, i) {
                    //            var meta = chartInstance.controller.getDatasetMeta(i);
                    //            meta.data.forEach(function (bar, index) {
                    //                var data = dataset.data[index];
                    //                ctx.fillText(data, bar._model.x, bar._model.y + 5);
                    //            });
                    //        });
                    //    }
                    //}
                }
            });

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
                var URL1 = "", URL2 = "", URL3 = "";
                if (LinkType == "Order Analysis") {
                    URL1 = "SalePremises_Wise.aspx?ReportType=Premises&GraphType=" + ReportType + "";
                    URL2 = "SalePremises_Wise.aspx?ReportType=Buyer&GraphType=" + ReportType + "";
                    URL3 = "SalePremises_Wise.aspx?ReportType=PDMerchant&GraphType=" + ReportType + "";
                    Ctrl = "contextMenu";

                    var x = (label == "Loss" ? 200 : 0);// parseInt(e.clientX - offsetX);
                    var y = e.pageY - 800;
                    $('#' + Ctrl).css({ left: x, top: y });
                }

                if (LinkType == "Order In Hand") {
                    var Date = DurationArray[index].split(' To ');
                    URL1 = "OrderSummary.aspx?ReportType=0&DelDateType=2&Status=2&ReportGroup=Premises&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                    URL2 = "OrderSummary.aspx?ReportType=0&DelDateType=2&Status=2&ReportGroup=Buyer&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                    URL3 = "OrderSummary.aspx?ReportType=0&DelDateType=2&Status=2&ReportGroup=PD Merchant&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "";
                    Ctrl = "bar_contextMenu";

                    var x = parseInt(e.clientX - offsetX);
                    var y = parseInt(e.clientY - offsetY);
                    $('#' + Ctrl).css({ left: x, top: y });
                }
                if (LinkType == "OrderBuyer") {
                    var Date = DurationBuyerArray[index][0].split(' To ');
                    URL1 = "OrderSummary.aspx?ReportType=1&DelDateType=2&Status=2&ReportGroup=Premises&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&Buyer=" + DurationBuyerArray[index][1] + "";
                    URL2 = "OrderSummary.aspx?ReportType=1&DelDateType=2&Status=2&ReportGroup=Buyer&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&Buyer=" + DurationBuyerArray[index][1] + "";
                    URL3 = "OrderSummary.aspx?ReportType=1&DelDateType=2&Status=2&ReportGroup=PD Merchant&FromDate=" + Date[0] + "&ToDate=" + Date[1] + "&Buyer=" + DurationBuyerArray[index][1] + "";
                    Ctrl = "bar_BuyerUnshippedMenu";

                    //$('#' + Ctrl).empty();
                    //$('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Premises Wise</a></li>")
                    //$('#' + Ctrl).append("<li><a href='" + URL3 + "' target='_self' >PD Merchant Wise</a></li>")
                    window.open(URL1, "_self");

                    //var x = e.pageX;
                    //var y = e.pageY - 850;
                    //$('#' + Ctrl).css({ left: x, top: y });
                }
                if (LinkType == "Order Analysis" || LinkType == "Order In Hand") {
                    $('#' + Ctrl).empty();
                    $('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Premises Wise</a></li>")
                    $('#' + Ctrl).append("<li><a href='" + URL2 + "' target='_self' >Buyer Wise</a></li>")
                    $('#' + Ctrl).append("<li><a href='" + URL3 + "' target='_self' >PD Merchant Wise</a></li>")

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

            var Arr_Sale = [];
            function BindSale(SaleChart, URL) {

                var GraphType = "0";
                var From = $("#txtFrom", window.parent.document).val();
                var To = $("#txtTo", window.parent.document).val();
                var CompCode = $("#ddlMasterPremises", window.parent.document).val() == null ? "" : $("#ddlMasterPremises", window.parent.document).val().toString();
                var ReportType = "All";

                var Buyer = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).val().toString();
                var Merchandiser = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).val().toString();
                var ProdMerchant = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).val().toString();
                var Brand = $("#ddlMasterBrand", window.parent.document).val() == null ? "" : $("#ddlMasterBrand", window.parent.document).val().toString();
                var Division = $("#ddlMasterDivision", window.parent.document).val() == null ? "" : $("#ddlMasterDivision", window.parent.document).val().toString();
                var Season = $("#ddlMasterSeason", window.parent.document).val() == null ? "" : $("#ddlMasterSeason", window.parent.document).val().toString();
                var DESCRIPTION = $("#ddlMasterDesc", window.parent.document).val() == null ? "" : $("#ddlMasterDesc", window.parent.document).val().toString();

                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindProfitLoss",
                        contentType: "application/json; charset=utf-8",
                        async: true,
                        data: {
                            fromDate: JSON.stringify(From), toDate: JSON.stringify(To), GraphType: JSON.stringify(GraphType)
                            , ReportType: JSON.stringify(ReportType), CompCode: JSON.stringify(CompCode)
                            , Buyer: JSON.stringify(Buyer), Merchandiser: JSON.stringify(Merchandiser), ProdMerchant: JSON.stringify(ProdMerchant), Brand: JSON.stringify(Brand)
                            , Division: JSON.stringify(Division), Season: JSON.stringify(Season), DESCRIPTION: JSON.stringify(DESCRIPTION)
                        },
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d;

                            var region = [];
                            var valueAmount = [];
                            var valueAmount2 = [];

                            var Name1 = [];
                            var Name2 = [];

                            Arr_Sale = [];

                            for (var i in sou) {
                                region.push(sou[i].Name);
                                valueAmount.push(sou[i].Amount);
                                valueAmount2.push(sou[i].Amount4);

                                var arr1 = [sou[i].Amount, sou[i].Amount4, sou[i].Amount5];
                                Arr_Sale.push(arr1);

                                Name1.push(sou[i].Amount);
                                Name2.push(sou[i].Amount4);
                            }

                            SaleChart.data.labels = region;
                            SaleChart.data.datasets[0].Name = Name1;
                            SaleChart.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                            SaleChart.data.datasets[1].Name = Name2;
                            SaleChart.data.datasets[1].data = valueAmount2;
                            SaleChart.update();

                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

            }


            var Arr_ProfitLoss = [];
            function BindProfitLoss(ProfitLossChart, URL) {

                var GraphType = "0";
                var From = $("#txtFrom", window.parent.document).val();
                var To = $("#txtTo", window.parent.document).val();
                var CompCode = $("#ddlMasterPremises", window.parent.document).val() == null ? "" : $("#ddlMasterPremises", window.parent.document).val().toString();
                var ReportType = "All";

                var Buyer = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).val().toString();
                var Merchandiser = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).val().toString();
                var ProdMerchant = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).val().toString();
                var Brand = $("#ddlMasterBrand", window.parent.document).val() == null ? "" : $("#ddlMasterBrand", window.parent.document).val().toString();
                var Division = $("#ddlMasterDivision", window.parent.document).val() == null ? "" : $("#ddlMasterDivision", window.parent.document).val().toString();
                var Season = $("#ddlMasterSeason", window.parent.document).val() == null ? "" : $("#ddlMasterSeason", window.parent.document).val().toString();
                var DESCRIPTION = $("#ddlMasterDesc", window.parent.document).val() == null ? "" : $("#ddlMasterDesc", window.parent.document).val().toString();

                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindProfitLoss",
                        contentType: "application/json; charset=utf-8",
                        async: true,
                        data: {
                            fromDate: JSON.stringify(From), toDate: JSON.stringify(To), GraphType: JSON.stringify(GraphType)
                            , ReportType: JSON.stringify(ReportType), CompCode: JSON.stringify(CompCode)
                            , Buyer: JSON.stringify(Buyer), Merchandiser: JSON.stringify(Merchandiser), ProdMerchant: JSON.stringify(ProdMerchant), Brand: JSON.stringify(Brand)
                            , Division: JSON.stringify(Division), Season: JSON.stringify(Season), DESCRIPTION: JSON.stringify(DESCRIPTION)
                        },
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d;

                            var region = [];
                            var valueAmount = [];
                            var valueAmount2 = [];
                            var valueAmount3 = [];
                            Arr_ProfitLoss = [];

                            for (var i in sou) {
                                region.push(sou[i].Name);
                                valueAmount3.push(sou[i].Amount);
                                valueAmount.push(sou[i].Amount2);
                                valueAmount2.push(sou[i].Amount3);

                                var arr1 = [sou[i].Amount, sou[i].Amount2, sou[i].Amount3];
                                Arr_ProfitLoss.push(arr1);
                            }

                            ProfitLossChart.data.labels = region;
                            //  myBar.data.datasets[0].label = "Planned %";
                            ProfitLossChart.data.datasets[0].data = valueAmount;

                            ProfitLossChart.data.datasets[1].data = valueAmount2;// or you can iterate for multiple datasets
                            //myBar.data.datasets[1].label = 'Avaliable % ';
                            ProfitLossChart.data.datasets[2].data = valueAmount3;


                            //  ProfitLossChart.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                            ProfitLossChart.update();

                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

            }

            var Arr_MonthProfitLoss = [];
            function BindMonthProfitLoss(ChartMonthProfitLossChart, URL) {

                var GraphType = "0";
                var ddlReportTypeprofitlossYear = $("#ddlReportTypeprofitlossYear").find("option:selected").val();

                From = "01-Jan-" + ddlReportTypeprofitlossYear;
                To = "31-Dec-" + ddlReportTypeprofitlossYear;


                // var From = $("#txtFrom", window.parent.document).val();
                //  var To = $("#txtTo", window.parent.document).val();
                var CompCode = $("#ddlMasterPremises", window.parent.document).val() == null ? "" : $("#ddlMasterPremises", window.parent.document).val().toString();
                var ReportType = $("#ddlReportTypeprofitloss").find("option:selected").val();

                var Buyer = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).val().toString();
                var Merchandiser = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).val().toString();
                var ProdMerchant = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).val().toString();
                var Brand = $("#ddlMasterBrand", window.parent.document).val() == null ? "" : $("#ddlMasterBrand", window.parent.document).val().toString();
                var Division = $("#ddlMasterDivision", window.parent.document).val() == null ? "" : $("#ddlMasterDivision", window.parent.document).val().toString();
                var Season = $("#ddlMasterSeason", window.parent.document).val() == null ? "" : $("#ddlMasterSeason", window.parent.document).val().toString();
                var DESCRIPTION = $("#ddlMasterDesc", window.parent.document).val() == null ? "" : $("#ddlMasterDesc", window.parent.document).val().toString();

                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindProfitLoss",
                        contentType: "application/json; charset=utf-8",
                        async: true,
                        data: {
                            fromDate: JSON.stringify(From), toDate: JSON.stringify(To), GraphType: JSON.stringify(GraphType)
                            , ReportType: JSON.stringify(ReportType), CompCode: JSON.stringify(CompCode)
                            , Buyer: JSON.stringify(Buyer), Merchandiser: JSON.stringify(Merchandiser), ProdMerchant: JSON.stringify(ProdMerchant), Brand: JSON.stringify(Brand)
                            , Division: JSON.stringify(Division), Season: JSON.stringify(Season), DESCRIPTION: JSON.stringify(DESCRIPTION)
                        },
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d;

                            var region = [];
                            var valueAmount = [];
                            var valueAmount2 = [];
                            var Qty = 0;
                            var Name1 = "";
                            var Name2 = "";
                            var Profit = 0;
                            var Loss = 0;
                            Arr_MonthProfitLoss = [];
                            var j = 0;
                            var Total = 0;
                            for (var i in sou) {

                                region.push(sou[i].Name);
                                valueAmount.push(sou[i].Amount2);
                                valueAmount2.push(sou[i].Amount3);

                                Profit += parseFloat(sou[i].Amount2 == "" ? 0 : sou[i].Amount2);
                                Loss += parseFloat(sou[i].Amount3 == "" ? 0 : sou[i].Amount3);

                                var arr1 = [sou[i].Amount, sou[i].Amount2, sou[i].Amount3];
                                Arr_MonthProfitLoss.push(arr1);
                                Total += sou[i].Amount;
                            }

                            ChartMonthProfitLossChart.data.labels = region;
                            ChartMonthProfitLossChart.data.datasets[0].label = "Profit (" + Profit.toFixed(2) + ")";
                            ChartMonthProfitLossChart.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                            ChartMonthProfitLossChart.data.datasets[1].label = "Loss (" + Loss.toFixed(2) + ")";
                            ChartMonthProfitLossChart.data.datasets[1].data = valueAmount2;
                            ChartMonthProfitLossChart.update();

                            $("#HeaderProfitLoss").text(ddlReportTypeprofitlossYear + " Profitable / loss making Order Summary – " + $("#ddlReportTypeprofitloss").find("option:selected").text() + " Total Sale : " + Total.toFixed(2));

                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

            }


            var CtrlURL = "DashboardProfitLoss.aspx";

            window.parent.Reset();


            BindProfitLoss(ProfitLossChart, CtrlURL);
            BindSale(SaleChart, CtrlURL);
            BindMonthProfitLoss(ChartMonthProfitLossChart, CtrlURL);

            BindYearRevenue(barYearRevenue, CtrlURL);

            $("#btnExecute", window.parent.document).click(function () {
                BindProfitLoss(ProfitLossChart, CtrlURL);
            });

            $("#ddlReportTypeprofitloss").change(function () {
                BindMonthProfitLoss(ChartMonthProfitLossChart, CtrlURL);
            });

            $("#ddlReportTypeprofitlossYear").change(function () {
                BindMonthProfitLoss(ChartMonthProfitLossChart, CtrlURL);
            });
            //  BindDelaydOrder(lineChart2, CtrlURL);
            //   BindEff(lineChart3, CtrlURL)
            //   BindSale(lineChart4, CtrlURL);


        </script>


    </form>
</body>
</html>
