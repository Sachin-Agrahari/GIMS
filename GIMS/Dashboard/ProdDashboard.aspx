<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_ProdDashboard" CodeBehind ="ProdDashboard.aspx.cs" %>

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
        canvas {
            width: 100% !important;
            max-width: 800px;
            height: auto !important;
        }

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

                    <div class="col-12 col-md-12">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <div class="row">
                                        <div class="col-md-6 col-12">
                                            <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem;">Line planning Upto –
                                                <input id='lblLinePlanDate' type='text' style='width: 120px; border: none; text-decoration: underline;' />
                                            </h3>
                                        </div>
                                        <div class="col-md-6 col-12">
                                            <div id="legend" style="text-align: center; margin-top: 10px;">
                                                <div style="background-color: green; width: 70px; height: 20px; float: left; margin-left: 80px; color: yellow;" onclick='AvailableMinuteClick(1)'>Planned </div>
                                                <%--           <div style="width: 65px; float: left; padding-left: 10px; font-size: 11px; font-weight: bold;" onclick='AvailableMinuteClick(1)'>Planned</div>--%>
                                                <div style="background-color: rgb(255, 99, 132); width: 70px; height: 20px; float: left; color: yellow; margin-left: 10px;" onclick='AvailableMinuteClick(2)'>Available </div>
                                                <%--  <div style="width: 65px; float: left; padding-left: 10px; font-size: 11px; font-weight: bold;" onclick='AvailableMinuteClick(2)'>Available</div>--%>
                                            </div>
                                        </div>
                                    </div>

                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12">

                                            <canvas id="barAvailableMinute"></canvas>
                                            <ul id="Tooltip_AvailableMinute" class="contextMenu" style="display: none;">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-12 col-md-12" id="DvProductionEff">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem;" id="txtHeadEff">Production Efficiency 
                                        <input id='lblEffDate' type='text' style='width: 120px; border: none; text-decoration: underline;' />
                                    </h3>

                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12">
                                            <canvas id="barProductionEff"></canvas>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-12 col-md-12" id="DvEffSummaryReport">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem;">Lost Efficiency Summary dated 
                                        <input id='lblSummaryEffDate' type='text' style='width: 120px; border: none; text-decoration: underline;' />
                                    </h3>

                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12">
                                            <div id="dvEffSummaryReport">
                                            </div>
                                            <%--<canvas id="barProductionEff" height="385"></canvas>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-12 col-md-12"  >
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem;">Daily Unitwise Efficiency Report
                                        <input id='lblSummaryDailyEffDate' type='text' style='width: 120px; border: none; text-decoration: underline;' />
                                    </h3>

                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12">
                                            <div id="dvEffDailySummaryReport">
                                            </div>
                                          
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>



                    <div class="col-12 col-md-12" id="DvLossRevenue">
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class='card-heading p-1 pl-3' style="font-size: 1.2rem;">Lost Revenue
                                       <input id='lblLostRevenueDate' type='text' style='width: 120px; border: none; text-decoration: underline;' />
                                        <br />
                                        .
                                    </h3>
                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12" id="dv_LossGraph">
                                            <canvas id="BarLossRevenue" style="z-index: 9999;"></canvas>
                                            <ul id="bar_LossRevenue" class="contextMenu" style="display: none;">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    
                    <div class="col-12 col-md-12" >
                        <div class="col-md-12">
                            <div class="card">
                                <div class="card-header">
                                     
                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-12 col-12" >
                                            <button class="btn btn-success" onclick="OpenProd();">Production Monitoring</button>
                                            
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                </div>
            </section>
        </div>


        <script src="assets/vendors/chartjs/Chart.min.js"></script>
        <script src="assets/js/gauge.js"></script>
        <script src="assets/vendors/apexcharts/apexcharts.min.js"></script>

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

            var barAvailableMinute = document.getElementById("barAvailableMinute").getContext("2d");
            var barProductionEff = document.getElementById("barProductionEff").getContext("2d");
            var BarLossRevenue = document.getElementById("BarLossRevenue").getContext("2d");

            if ($(window).width() < 700) {
                barAvailableMinute.canvas.height = 300;
                barProductionEff.canvas.height = 300;
                BarLossRevenue.canvas.height = 300;

                //barAvailableMinute.canvas.width = 800;
                //barProductionEff.canvas.width = 800;
                //BarLossRevenue.canvas.width = 800;
            }
            else {
                barAvailableMinute.canvas.height = 300;
                barProductionEff.canvas.height = 300;
                BarLossRevenue.canvas.height = 300;

                //barAvailableMinute.canvas.width = 800;
                //barProductionEff.canvas.width = 800;
                //BarLossRevenue.canvas.width = 800;
            }

            var ChartbarAvailableMinute = new Chart(barAvailableMinute, {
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
                    type: 'horizontalBar',
                },
                options: {
                    responsive: true,
                    barRoundness: 1,
                    title: {
                        display: false,
                        text: "Chart.js - Bar Chart with Rounded Tops (drawRoundedTopRectangle Method)"
                    },
                    legend: {
                        display: false,
                    },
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
                    onClick: function (e) {
                        debugger;
                        var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;
                        //alert(activePointLabel);
                        handleContextMenu(e, activePointLabel, "LinePlanning", this.getElementsAtEvent(e)[0]._index);
                        // window.open("/Production/Report/LinePlan_Available/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[this.getElementsAtEvent(e)[0]._index][1] + "&ToDate=" + AvailableMinute[this.getElementsAtEvent(e)[0]._index][2] + "&Compcode=" + AvailableMinute[this.getElementsAtEvent(e)[0]._index][0] + "", "_self");
                    }
                }
            });

            function AvailableMinuteClick(Report) {
                if (Report == 1)
                    window.open("/Production/Report/LinePlan/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[0][1] + "&ToDate=" + AvailableMinute[0][2] + "", "_self");
                //window.open("/Production/Report/LinePlan_Available/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[0][1] + "&ToDate=" + AvailableMinute[0][2] + "", "_self");
                else
                    window.open("/Production/Report/LinePlan_Available/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[0][1] + "&ToDate=" + AvailableMinute[0][2] + "", "_self");
            }


            var ChartbarProductionEff = new Chart(barProductionEff, {
                type: 'bar',
                data: {
                    labels: [],
                    datasets: [
                        {
                            label: 'Production',
                            data: [],
                            backgroundColor: "Green",
                            hoverBackgroundColor: "rgba(55, 160, 225, 0.7)",
                            hoverBorderWidth: 2,
                            hoverBorderColor: 'lightgrey'
                        }, {
                            label: 'Plan',
                            data: [],
                            backgroundColor: "rgba(225, 58, 55, 0.7)",
                            hoverBackgroundColor: "rgba(225, 58, 55, 0.7)",
                            hoverBorderWidth: 2,
                            hoverBorderColor: 'lightgrey'
                        }
                    ]
                },
                chart: {
                    type: 'horizontalBar',
                },
                options: {
                    responsive: true,
                    barRoundness: 1,
                    title: {
                        display: false,
                        text: "Chart.js - Bar Chart with Rounded Tops (drawRoundedTopRectangle Method)"
                    },
                    legend: {
                        display: false,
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
                            //ticks: {
                            //    beginAtZero: true,
                            //    suggestedMax: 70
                            //},
                            stacked: true,
                            gridLines: {
                                display: false,
                                drawBorder: false
                            }
                        }]
                    },
                    onClick: function (e) {
                        debugger;
                        var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;
                        window.open("/Reports/IE_Men_Rpt.aspx?Date=" + EffunitDate[this.getElementsAtEvent(e)[0]._index][1] + "&Shift=" + EffunitDate[this.getElementsAtEvent(e)[0]._index][2] + "&Unit=" + EffunitDate[this.getElementsAtEvent(e)[0]._index][0] + "&Dept=SEWING", "_Popop", 'height=650,width=1200,scrollbars=1');
                        //                        window.open("/Production/Report/DOPReport/Default.aspx?Proddt=" + EffunitDate[this.getElementsAtEvent(e)[0]._index][1] + "&Compcode=" + EffunitDate[this.getElementsAtEvent(e)[0]._index][0] + "&ChangeMasterPage=true", "_self");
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
                                    ctx.fillText(data, bar._model.x + 10, bar._model.y + 8);
                                });
                            });
                        }
                    }
                }
            });




            var ChartBarLossRevenue = new Chart(BarLossRevenue, {
                type: 'bar',
                data: {
                    labels: [],
                    datasets: [
                        {
                            label: 'Bowser',
                            data: [],
                            backgroundColor: [],
                            hoverBackgroundColor: "rgba(55, 160, 225, 0.7)",
                            hoverBorderWidth: 2,
                            hoverBorderColor: 'lightgrey'
                        }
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
                        display: false,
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
                            ticks: {
                                beginAtZero: true
                            },
                            gridLines: {
                                display: false,
                                drawBorder: false
                            }
                        }]
                    },
                    onClick: function (e) {
                        debugger;
                        var activePointLabel = this.getElementsAtEvent(e)[0]._model.label;
                        window.open("/Production/Report/DOPReport/Default.aspx?Proddt=" + LostRevenueDate[this.getElementsAtEvent(e)[0]._index][1] + "&Compcode=" + LostRevenueDate[this.getElementsAtEvent(e)[0]._index][0] + "&ChangeMasterPage=true", "_self");
                    },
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
                                multistringText.push('Target Qty                     : ' + LostRevenueDate[row][3] + ' \n');
                                multistringText.push('Qty Produced               : ' + LostRevenueDate[row][4] + ' \n');
                                multistringText.push('Taregt Eff % by IE        : ' + LostRevenueDate[row][2] + ' \n');
                                multistringText.push('Act. Eff% on above      : ' + LostRevenueDate[row][5] + ' \n');
                                multistringText.push('Total Line Cost            : ' + LostRevenueDate[row][6] + ' \n');
                                multistringText.push('No of lines                    : ' + LostRevenueDate[row][8] + ' \n');
                                multistringText.push('Per line cost                 : ' + LostRevenueDate[row][9] + ' \n');
                                multistringText.push('Target per pcs cost     : ' + LostRevenueDate[row][10] + ' \n');
                                multistringText.push('Actual per pcs cost      : ' + LostRevenueDate[row][11] + ' \n');
                                multistringText.push('Lost Revenue               : ' + LostRevenueDate[row][7] + 'k \n');

                                return multistringText;
                            }
                        }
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
                    //                var data = "";

                    //                if (dataset.data[index] < 0)
                    //                    data = "-" + dataset.data[index] + " k ";/// " + LostRevenueDate[index][2] + "% Plan";
                    //                else
                    //                    data = dataset.data[index] + " k ";/// " + LostRevenueDate[index][2] + "% Plan";

                    //                if (dataset.data[index] < 100)
                    //                    ctx.fillText(data, bar._model.x + 20, bar._model.y + 8);
                    //                else
                    //                    ctx.fillText(data, bar._model.x - 10, bar._model.y + 8);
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

                    URL2 = "/Production/Report/LinePlan/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[index][1]
                        + "&ToDate=" + AvailableMinute[index][2] + "&Compcode=" + AvailableMinute[index][0] + "";

                    URL3 = "/Production/Report/LinePlan/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[index][1]
                        + "&ToDate=" + AvailableMinute[index][2] + "&Compcode=" + AvailableMinute[index][0] + "";

                    URL2 = "/Production/Report/LinePlan_Available/Default.aspx?ChangeMasterPage=true&FromDate=" + AvailableMinute[index][1]
                        + "&ToDate=" + AvailableMinute[index][2] + "&Compcode=" + AvailableMinute[index][0] + "";

                    $('#' + Ctrl).empty();
                    $('#' + Ctrl).append("<li><a href='" + URL1 + "' target='_self' >Planned</a></li>")
                    $('#' + Ctrl).append("<li><a href='" + URL2 + "' target='_self' >Available</a></li>")
                    $('#' + Ctrl).append("<li><a href='" + URL3 + "' target='_self' >Both</a></li>");

                    var x = e.pageX;
                    var y = e.pageY;

                    //var x = 150;//parseInt(e.clientY + 40);
                    //var y = parseInt(e.clientY - 70);
                    //     alert(x + "," + y);
                    $('#' + Ctrl).css({ left: x, top: y });
                }



                $('#' + Ctrl).show();
                return (false);
            }


            $('#Tooltip_AvailableMinute').mouseleave(function () {
                $(this).hide();
            });


            menu = function (n) {
                console.log("select menu " + n);
                $(this).hide();
            }


            $('#lblLinePlanDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "7");




            var AvailableMinute = [];
            function BindAvailableMinute(myBar, URL) {

                var LinePlanDate = $('#lblLinePlanDate').val();

                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindAvailableMinute",
                        contentType: "application/json; charset=utf-8",
                        async: false,
                        data: { LinePlanDate: JSON.stringify(LinePlanDate) },
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d;

                            var region = [];
                            var valueAmount = [];
                            var valueAmount2 = [];
                            var Qty = 0;
                            var Name1 = "";
                            var Name2 = "";

                            var j = 0;
                            AvailableMinute = [];

                            var FromDate = "";
                            var ToDate = "";
                            for (var i in sou) {
                                region.push(sou[i].Name);
                                valueAmount.push(sou[i].Amount.toFixed(2));
                                valueAmount2.push(sou[i].Amount2.toFixed(2));
                                Qty += sou[i].Amount;
                                Name1 = sou[i].Name1;
                                Name2 = sou[i].Name2;

                                var arr1 = [sou[i].Name1, sou[i].Name2, sou[i].Name3];
                                AvailableMinute.push(arr1);

                                FromDate = sou[i].Name2;
                                ToDate = sou[i].Name3;
                            }

                            //var Link = '<a herf="window.open("/Production/Report/LinePlan_Available/Default.aspx?ChangeMasterPage=true&FromDate=' + FromDate + "&ToDate=" + ToDate+ ", "_self");
                            // Link +=  



                            myBar.data.labels = region;
                            myBar.data.datasets[0].label = "Planned %";
                            myBar.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                            myBar.data.datasets[1].label = 'Avaliable % ';
                            myBar.data.datasets[1].data = valueAmount2;
                            myBar.update();



                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });


            }

            var LostRevenueDate = [];
            function BindRevenue(BarLossRevenue, URL) {

                var EffDate = $('#lblLostRevenueDate').val();
                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindLossRevenue",
                        contentType: "application/json; charset=utf-8",
                        async: false,
                        data: { PlanDate: JSON.stringify(EffDate) },
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d;

                            var region = [];
                            var valueAmount = [];
                            var valueAmount2 = [];
                            var Qty = 0;
                            var Name1 = "";
                            var Name2 = "";

                            var BackColour = [];

                            var j = 0;

                            LostRevenueDate = [];

                            for (var i in sou) {

                                region.push(sou[i].Name);
                                valueAmount.push(Math.abs(sou[i].Amount).toFixed(0));
                                // valueAmount2.push(sou[i].Amount2);
                                Qty += sou[i].Amount;

                                //Compcode,PlanDate,PlaningPer,PlanPCS,ProdQty,EFF,TotalDayCost,Revenue
                                var arr1 = [sou[i].Name2, sou[i].Name3, sou[i].Amount2.toFixed(0), sou[i].Name4, sou[i].Name5, sou[i].Name6, sou[i].Name7
                                    , sou[i].Amount.toFixed(0), sou[i].Name8, sou[i].Name9, sou[i].Name10, sou[i].Name11];
                                LostRevenueDate.push(arr1);
                                Name1 = sou[i].Name1;
                                Name2 = sou[i].Name2;
                                var Colour = "";
                                if (sou[i].Amount < 0)
                                    Colour = "Red";
                                else
                                    Colour = "Green";

                                BackColour.push(Colour);
                                if (Name1 != "")
                                    $('#lblLostRevenueDate').val(Name1);
                            }
                            $('#lblLostRevenueDate').datepicker({
                                changeMonth: true,
                                changeYear: true,
                                dateFormat: 'dd-M-yy',
                            });

                            $('#lblLostRevenueDate').change(function () {
                                BindRevenue(BarLossRevenue, URL);
                            });

                            BarLossRevenue.data.labels = region;
                            BarLossRevenue.data.datasets[0].label = "";
                            BarLossRevenue.data.datasets[0].backgroundColor = BackColour;
                            BarLossRevenue.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                            ////myBar.data.datasets[1].label = Name2;
                            ////myBar.data.datasets[1].data = valueAmount2;
                            BarLossRevenue.update();

                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

            }

            var EffunitDate = [];
            function BindSummaryEff(URL) {
                var EffDate = $('#lblSummaryEffDate').val();
                $("#dvEffSummaryReport").empty();
                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindSummaryEff",
                        contentType: "application/json; charset=utf-8",
                        async: false,
                        data: { EffDate: JSON.stringify(EffDate) },
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d.split('*');

                            $("#dvEffSummaryReport").append(sou[0]);
                            $("#lblSummaryEffDate").val(sou[1]);

                            //var region = [];
                            //var valueAmount = [];
                            //var valueAmount2 = [];
                            //var Qty = 0;
                            //var Name1 = "";
                            //var Name2 = "";

                            //var j = 0;

                            //EffunitDate = [];
                            //// $("#txtHeadEff").text("");
                            //for (var i in sou) {

                            //    region.push(sou[i].Name);
                            //    valueAmount.push(sou[i].Amount);
                            //    // valueAmount2.push(sou[i].Amount2);
                            //    Qty += sou[i].Amount;
                            //    var arr1 = [sou[i].Name2, sou[i].Name3, sou[i].Name4];
                            //    EffunitDate.push(arr1);
                            //    Name1 = sou[i].Name1;
                            //    Name2 = sou[i].Name2;
                            //    if (Name1 != "")
                            //        $("#txtHeadEff").html("Production Efficiency as on <input id='lblEffDate' type='text' style='width: 120px;border: none;text-decoration: underline;'  value='" + Name1 + "' />");
                            //}


                            //myBar.data.labels = region;
                            //myBar.data.datasets[0].label = "";
                            //myBar.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                            //////myBar.data.datasets[1].label = Name2;
                            //////myBar.data.datasets[1].data = valueAmount2;
                            //myBar.update();

                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

            }


            function BindDailySummaryEff(URL) {
                var EffDate = $('#lblSummaryDailyEffDate').val();
                $("#dvEffDailySummaryReport").empty();
                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindDailySummaryEff",
                        contentType: "application/json; charset=utf-8",
                        async: false,
                        data: { EffDate: JSON.stringify(EffDate) },
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d.split('*');

                            $("#dvEffDailySummaryReport").append(sou[0]);
                            $("#lblSummaryDailyEffDate").val(sou[1]);

                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

            }


            var EffunitDate = [];
            function BindEff(myBar, URL) {


                var EffDate = $('#lblEffDate').val();


                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindEff",
                        contentType: "application/json; charset=utf-8",
                        async: false,
                        data: { EffDate: JSON.stringify(EffDate) },
                        dataType: "json",
                        success: function (response) {
                            var sou = response.d;

                            var region = [];
                            var valueAmount = [];
                            var valueAmount2 = [];
                            var Qty = 0;
                            var Name1 = "";
                            var Name2 = "";

                            var j = 0;

                            EffunitDate = [];
                            // $("#txtHeadEff").text("");
                            for (var i in sou) {

                                region.push(sou[i].Name);
                                valueAmount.push(sou[i].Amount);
                                valueAmount2.push(sou[i].Amount2);
                                Qty += sou[i].Amount;
                                var arr1 = [sou[i].Name2, sou[i].Name3, sou[i].Name4];
                                EffunitDate.push(arr1);
                                Name1 = sou[i].Name1;
                                Name2 = sou[i].Name2;
                                if (Name1 != "")
                                    $("#txtHeadEff").html("Production Efficiency as on <input id='lblEffDate' type='text' style='width: 120px;border: none;text-decoration: underline;'  value='" + Name1 + "' />");
                            }
                            $('#lblEffDate').datepicker({
                                changeMonth: true,
                                changeYear: true,
                                dateFormat: 'dd-M-yy',
                            });

                            $('#lblEffDate').change(function () {
                                BindEff(myBar, URL);
                            });

                            myBar.data.labels = region;
                            myBar.data.datasets[0].label = "Production";
                            myBar.data.datasets[0].data = valueAmount;// or you can iterate for multiple datasets
                            myBar.data.datasets[1].label = "Plan";
                            myBar.data.datasets[1].data = valueAmount2;
                            myBar.update();

                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

            }

           
            window.parent.Reset();
            var CtrlURL = "ProdDashboard.aspx";
            $('#lblSummaryEffDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            });

            $('#lblSummaryEffDate').change(function () {
                BindSummaryEff(CtrlURL);
            });

            $('#lblSummaryDailyEffDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            });

            $('#lblSummaryDailyEffDate').change(function () {
                BindDailySummaryEff(CtrlURL);
            });

            BindAvailableMinute(ChartbarAvailableMinute, CtrlURL);
            BindEff(ChartbarProductionEff, CtrlURL);
            BindSummaryEff(CtrlURL);
            BindDailySummaryEff(CtrlURL);
            BindRevenue(ChartBarLossRevenue, CtrlURL)


            // CheckOnlineFlag(CtrlURL);
            //function CheckOnlineFlag(URL) {
            //    $.ajax(
            //      {
            //          type: "GET",
            //          url: URL + "/CheckOnline",
            //          contentType: "application/json; charset=utf-8",
            //          async: false,
            //          data: {},
            //          dataType: "json",
            //          success: function (response) {
            //              var sou = response.d;
            //              if (sou == "0") {
            //                  BindSummaryEff(CtrlURL);
            //                  BindRevenue(ChartBarLossRevenue, CtrlURL)
            //                  BindEff(ChartbarProductionEff, CtrlURL);
            //              }
            //              else {
            //                  $("#DvProductionEff").hide();
            //                  $("#DvEffSummaryReport").hide();
            //                  $("#DvLossRevenue").hide();
            //              }

            //          },
            //          failure: function (errMsg) {
            //              $('#errorMessage').text(errMsg);
            //          }
            //      });
            //}


            $("#btnExecute", window.parent.document).click(function () {
                BindProfitLoss(ProfitLossChart, CtrlURL);
            });

            $('#lblLinePlanDate').change(function () {
                BindAvailableMinute(ChartbarAvailableMinute, CtrlURL);
            });

            //  BindDelaydOrder(lineChart2, CtrlURL);
            //   BindEff(lineChart3, CtrlURL)
            //   BindSale(lineChart4, CtrlURL);

            function OpenProd() {
                window.open("/Production/GetProductionTrackerSummary", "_Popop", 'height=650,width=1200,scrollbars=1');
            }
             



        </script>


    </form>
</body>
</html>
