<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_SalePremises_Wise" CodeBehind="SalePremises_Wise.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--   <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Apexchart - Voler Admin Dashboard</title>

    <link rel="stylesheet" href="assets/css/bootstrap.css" />
    <link rel="stylesheet" href="assets/vendors/apexcharts/apexcharts.css" />
    <script src="assets/js/jquery-2.2.4.min.js"></script>--%>

    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="assets/css/bootstrap.css" />

    <link rel="stylesheet" href="assets/vendors/chartjs/Chart.min.css" />

    <link rel="stylesheet" href="assets/vendors/perfect-scrollbar/perfect-scrollbar.css" />
    <link rel="stylesheet" href="assets/css/app.css" />
    <link rel="shortcut icon" href="assets/images/favicon.svg" type="image/x-icon" />

    <style>
        .header {
            position: sticky;
            top: 0;
            background: white;
        }
    </style>


</head>
<body>
    <form id="form1" runat="server">
        <input id="HDReportType" type="hidden" />
        <div>
            <section class="section">


                <div class="row mb-2">
                    <div class="col-12 col-md-6">
                        <div class="card-header">

                            <div class="col-md-12">
                                <div class="col-md-12 col-12">
                                    <h4 id="ReportHeader">Premises wise Sale</h4>
                                </div>
                            </div>

                        </div>
                    </div>
                    <div class="col-12 col-md-6">
                        <div class="col-md-12">

                            <div class="col-md-12 col-12">

                                <select id="ddlGraphType" class="form-select" style="width: 150px; float: right; margin-top: 20px;">
                                    <option value="0">BOTH </option>
                                    <option value="1">POSITIVE </option>
                                    <option value="2">LOSS </option>
                                </select>
                            </div>
                        </div>
                    </div>

                    <div class="col-12 col-md-12">
                        <div class="col-md-12">
                            <div class="col-md-12 col-6">
                                <div class="table-responsive" style="max-height: 550px;">
                                    <div id="DV_Report"></div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-12 col-md-12">
                        <div class="col-md-12">

                            <div class="col-md-12 col-12">
                                <select id="ddlGraphPattern" class="form-select" style="width: 180px; float: right; margin-top: 20px;">
                                    <option value="0">BASED ON VALUE </option>
                                    <option value="1">BASED ON %</option>
                                </select>

                            </div>
                        </div>
                    </div>

                    <div class="col-12 col-md-12">
                        <div class="col-md-12">
                            <div class="col-md-12 col-6">
                                <canvas id="bar" height="175"></canvas>
                            </div>
                        </div>
                    </div>
                </div>


            </section>

        </div>
        <%--   <script src="assets/vendors/apexcharts/apexcharts.min.js"></script>--%>

        <script src="assets/vendors/chartjs/Chart.min.js"></script>
        <%--  <script src="assets/js/gauge.js"></script>--%>
        <script src="assets/vendors/apexcharts/apexcharts.min.js"></script>
        <script src="assets/js/jquery-2.2.4.min.js"></script>
        <script src="Multiselect/bootstrap-multiselect.js"></script>

        <%--            <script src="assets/js/pages/ui-apexchart.js"></script>--%>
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
                height: 240,
                data: {
                    labels: [],
                    datasets: [
                    {
                        label: 'Profit In Crore',
                        backgroundColor: chartColors.green,
                        data: []
                    }, {
                        label: 'Loss In Crore',
                        backgroundColor: chartColors.red,
                        data: []
                    }]
                },
                chart: {
                    type: "bar",
                    height: 300,
                },
                options: {
                    indexAxis: 'y',
                    responsive: true,
                    barRoundness: 1,
                    title: {
                        display: false,
                        text: "Chart.js - Bar Chart with Rounded Tops (drawRoundedTopRectangle Method)"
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
                    scales: {
                        yAxes: [{
                            ticks: {
                                beginAtZero: true,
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
                    }, hover: {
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
                                    ctx.fillText(data, bar._model.x, bar._model.y + 5);
                                });
                            });
                        }
                    }
                }
            });



            function OnLoadCallMethod(GraphType, ReportType, CompCode) {

                $("#ddlGraphType").val(GraphType).find("option:selected");

                window.parent.DeselectOption("ddlMasterPremises");
                window.parent.DeselectOption("ddlMasterBuyer");

                var SelCompCode = [];
                SelCompCode.push(CompCode);
                window.parent.SelectOption("ddlMasterPremises", SelCompCode);

                $("#HDReportType").val(ReportType);
                BindSaleGraph(myBar, URL, "");
            }


            var URL = "SalePremises_Wise.aspx";

            $("#btnExecute", window.parent.document).click(function () {
                BindSaleGraph(myBar, URL, "");
            });

            $("#ddlGraphType").change(function () {
                BindSaleGraph(myBar, URL, "");
            });

            $("#ddlGraphPattern").change(function () {
                BindSaleGraph(myBar, URL, "");
            });
            // BindSaleGraph(myBar, URL);

            function sortTable(tableName, columnindex) {

                var table, rows, switching, i, x, y, shouldSwitch;
                table = document.getElementById(tableName).getElementsByTagName('tbody')[0];
                switching = true;
                /*Make a loop that will continue until
                no switching has been done:*/
                while (switching) {
                    //start by saying: no switching is done:
                    switching = false;
                    rows = table.rows;
                    /*Loop through all table rows (except the
                    first, which contains table headers):*/
                    for (i = 0; i < (rows.length - 1) ; i++) {
                        //start by saying there should be no switching:
                        shouldSwitch = false;
                        /*Get the two elements you want to compare,
                        one from current row and one from the next:*/
                        x = rows[i].getElementsByTagName("TD")[columnindex];
                        y = rows[i + 1].getElementsByTagName("TD")[columnindex];

                        if ($("#Sort-" + columnindex).val() == "0") {
                            //check if the two rows should switch place:
                            if (parseFloat(x.textContent.toLowerCase()) > parseFloat(y.textContent.toLowerCase())) {
                                //if so, mark as a switch and break the loop:
                                shouldSwitch = true;
                                break;
                            }
                        }
                        else {
                            if (parseFloat(x.textContent.toLowerCase()) < parseFloat(y.textContent.toLowerCase())) {
                                //if so, mark as a switch and break the loop:
                                shouldSwitch = true;
                                break;
                            }
                        }
                    }
                    if (shouldSwitch) {
                        /*If a switch has been marked, make the switch
                        and mark that a switch has been done:*/
                        rows[i].parentNode.insertBefore(rows[i + 1], rows[i]);
                        switching = true;
                    }
                }

                if ($("#Sort-" + columnindex).val() == "0")
                    $("#Sort-" + columnindex).val("1");
                else
                    $("#Sort-" + columnindex).val("0");

            }

            function BindSaleGraph(myBar, URL, SCompCode) {

                var GraphType = $("#ddlGraphType").find("option:selected").val();
                var GraphPattern = $("#ddlGraphPattern").find("option:selected").val();

                var From = $("#txtFrom", window.parent.document).val();
                var To = $("#txtTo", window.parent.document).val();

                var CompCode = $("#ddlMasterPremises", window.parent.document).val() == null ? "" : $("#ddlMasterPremises", window.parent.document).val().toString();
                if (SCompCode != "")
                    CompCode = SCompCode;

                var ReportType = $("#HDReportType").val();

                var Buyer = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).val().toString();
                var Merchandiser = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).val().toString();
                var ProdMerchant = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).val().toString();
                var Brand = $("#ddlMasterBrand", window.parent.document).val() == null ? "" : $("#ddlMasterBrand", window.parent.document).val().toString();
                var Division = $("#ddlMasterDivision", window.parent.document).val() == null ? "" : $("#ddlMasterDivision", window.parent.document).val().toString();
                var Season = $("#ddlMasterSeason", window.parent.document).val() == null ? "" : $("#ddlMasterSeason", window.parent.document).val().toString();
                var DESCRIPTION = $("#ddlMasterDesc", window.parent.document).val() == null ? "" : $("#ddlMasterDesc", window.parent.document).val().toString();

                $("#ReportHeader").text(ReportType + " wise Sale")

                $.ajax(
              {
                  type: "GET",
                  url: URL + "/BindSaleGraphPremises",
                  contentType: "application/json; charset=utf-8",
                  async: false,
                  data: {
                      fromDate: JSON.stringify(From), toDate: JSON.stringify(To), GraphType: JSON.stringify(GraphType)
                      , ReportType: JSON.stringify(ReportType), CompCode: JSON.stringify(CompCode)
                      , Buyer: JSON.stringify(Buyer), Merchandiser: JSON.stringify(Merchandiser), ProdMerchant: JSON.stringify(ProdMerchant), Brand: JSON.stringify(Brand)
                      , Division: JSON.stringify(Division), Season: JSON.stringify(Season), DESCRIPTION: JSON.stringify(DESCRIPTION)
                  },
                  dataType: "json",
                  success: function (response) {

                      var sou = response.d;
                      var Units = [];
                      var DataValue1 = [];
                      var DataValue2 = [];
                      var DataValue3 = [];
                      var colcnt = 0;
                      $("#DV_Report").empty();
                      var rpt_str = " <table id='tblReport' class='table table-fixed' style='max-width: 100%;' > ";
                      rpt_str += " <thead style='position: sticky;top: 0'  > ";
                      rpt_str += " <tr> ";

                      rpt_str += "     <th class='header' scope='col' style='background: white;'>" + ReportType + "</th> ";
                      colcnt++;
                      rpt_str += "    <th style='text-align:right;    background: white;' class='header' scope='col'  >Sale</th> ";

                      if (GraphType == "0" || GraphType == "1") {
                          colcnt++;
                          rpt_str += "    <th style='text-align:right;    background: white;'  class='header' scope='col' onclick='sortTable(\"tblReport\"," + colcnt + ")' > <input id='Sort-" + colcnt + "' type='hidden' value='0' /> Profit</th> ";
                      }
                      if (GraphType == "0" || GraphType == "2") {
                          colcnt++;
                          rpt_str += "    <th style='text-align:right;    background: white;' class='header' scope='col' onclick='sortTable(\"tblReport\"," + colcnt + ")'  >  <input id='Sort-" + colcnt + "' type='hidden' value='0' />Loss</th> ";
                      }
                      if (GraphType == "0") {
                          colcnt++;
                          rpt_str += "    <th style='text-align:right;    background: white;' class='header' scope='col' onclick='sortTable(\"tblReport\"," + colcnt + ")'  >  <input id='Sort-" + colcnt + "' type='hidden' value='0' />Net</th> ";
                      }


                      if (GraphType == "0" || GraphType == "1") {
                          colcnt++;
                          rpt_str += "    <th style='text-align:right;    background: white;'  class='header' scope='col' onclick='sortTable(\"tblReport\"," + colcnt + ")' >  <input id='Sort-" + colcnt + "' type='hidden' value='0' /> Profit %</th> ";
                      }
                      if (GraphType == "0" || GraphType == "2") {
                          colcnt++;
                          rpt_str += "    <th style='text-align:right;    background: white;' class='header' scope='col' onclick='sortTable(\"tblReport\"," + colcnt + ")'  >  <input id='Sort-" + colcnt + "' type='hidden' value='0' />Loss %</th> ";
                      }
                      if (GraphType == "0") {
                          colcnt++;
                          rpt_str += "    <th style='text-align:right;    background: white;' class='header' scope='col' onclick='sortTable(\"tblReport\"," + colcnt + ")'  >  <input id='Sort-" + colcnt + "' type='hidden' value='0' />Net %</th> ";
                      }

                      rpt_str += "   </tr> ";
                      rpt_str += " </thead> ";
                      rpt_str += " <tbody> ";

                      var TotalSale = 0;
                      var TotalProfit = 0;
                      var TotalLoss = 0;

                      for (var i in sou) {
                          Units.push(sou[i].DataText);
                          DataValue1.push(sou[i].DataValue1);
                          if (GraphPattern == "0") {
                              DataValue2.push(sou[i].DataValue2);
                              DataValue3.push(Math.abs(sou[i].DataValue3));
                          } else {
                              DataValue2.push(sou[i].DataValue4);
                              DataValue3.push(Math.abs(sou[i].DataValue5));
                          }

                          rpt_str += " <tr> ";

                          var URL = "";

                          if (ReportType == "PDMerchant")
                              rpt_str += "   <td class='text-bold-500'><a href='StylewiseData.aspx?GraphType=" + GraphType + "&ReportType=Style&PDMerchant=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataText + "</a></td> ";
                          else if (ReportType == "Buyer")
                              rpt_str += "   <td class='text-bold-500'><a href='StylewiseData.aspx?GraphType=" + GraphType + "&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataText + "</a></td> ";
                          else
                              rpt_str += "   <td class='text-bold-500'><a href='SalePremises_Wise.aspx?GraphType=" + GraphType + "&ReportType=Buyer&CompCode=" + (CompCode != "" ? CompCode : sou[i].DataID) + "' target='_self'>" + sou[i].DataText + "</a></td> ";

                          rpt_str += "   <td class='text-bold-500' style='text-align:right;' >" + sou[i].DataValue1.toFixed(2) + "</td> ";
                          if (GraphType == "0" || GraphType == "1") {

                              if (ReportType == "PDMerchant")
                                  rpt_str += "   <td  style='text-align:right;' ><a href='StylewiseData.aspx?GraphType=1&ReportType=Style&PDMerchant=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataValue2.toFixed(2) + "</a></td> ";
                              else if (ReportType == "Buyer")
                                  rpt_str += "   <td  style='text-align:right;' ><a href='StylewiseData.aspx?GraphType=1&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataValue2.toFixed(2) + "</a></td> ";
                              else
                                  rpt_str += "   <td  style='text-align:right;' ><a href='StylewiseData.aspx?GraphType=1&ReportType=Buyer&CompCode=" + (CompCode != "" ? CompCode : sou[i].DataID) + "' target='_self'>" + sou[i].DataValue2.toFixed(2) + "</a></td> ";

                          }
                          if (GraphType == "0" || GraphType == "2") {
                              if (ReportType == "PDMerchant")
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='StylewiseData.aspx?GraphType=2&ReportType=Style&PDMerchant=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataValue3.toFixed(2) + "</a></td> ";
                              else if (ReportType == "Buyer")
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='StylewiseData.aspx?GraphType=2&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataValue3.toFixed(2) + "</a></td> ";
                              else
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='StylewiseData.aspx?GraphType=2&ReportType=Buyer&CompCode=" + (CompCode != "" ? CompCode : sou[i].DataID) + "' target='_self'>" + sou[i].DataValue3.toFixed(2) + "</a></td> ";
                          }

                          if (GraphType == "0") {
                      
                              URL = "";
                              if (ReportType == "PDMerchant")
                                  URL = "StylewiseData.aspx?GraphType=2&ReportType=Style&PDMerchant=" + sou[i].DataID + "&CompCode=" + CompCode;
                              else if (ReportType == "Buyer")
                                  URL = "StylewiseData.aspx?GraphType=2&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode;
                              else
                                  URL = "StylewiseData.aspx?GraphType=2&ReportType=Buyer&CompCode=" + (CompCode != "" ? CompCode : sou[i].DataID);

                              if (parseFloat(sou[i].DataValue7) < 0)
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='" + URL + "' style='color:red;' target='_self'>" + sou[i].DataValue6.toFixed(2) + "</a></td> ";
                              else
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='" + URL + "' target='_self'>" + sou[i].DataValue6.toFixed(2) + "</a></td> ";


                          }


                          if (GraphType == "0" || GraphType == "1") {
                              if (ReportType == "PDMerchant")
                                  rpt_str += "   <td  style='text-align:right;' ><a href='StylewiseData.aspx?GraphType=1&ReportType=Style&PDMerchant=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataValue4.toFixed(2) + "</a></td> ";
                              else if (ReportType == "Buyer")
                                  rpt_str += "   <td  style='text-align:right;' ><a href='StylewiseData.aspx?GraphType=1&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataValue4.toFixed(2) + "</a></td> ";
                              else
                                  rpt_str += "   <td  style='text-align:right;' ><a href='StylewiseData.aspx?GraphType=1&ReportType=Buyer&CompCode=" + (CompCode != "" ? CompCode : sou[i].DataID) + "' target='_self'>" + sou[i].DataValue4.toFixed(2) + "</a></td> ";
                          }

                          if (GraphType == "0" || GraphType == "2") {
                              if (ReportType == "PDMerchant")
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='StylewiseData.aspx?GraphType=2&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataValue5.toFixed(2) + "</a></td> ";
                              else if (ReportType == "Buyer")
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='StylewiseData.aspx?GraphType=2&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode + "' target='_self'>" + sou[i].DataValue5.toFixed(2) + "</a></td> ";
                              else
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='StylewiseData.aspx?GraphType=2&ReportType=Buyer&CompCode=" + (CompCode != "" ? CompCode : sou[i].DataID) + "' target='_self'>" + sou[i].DataValue5.toFixed(2) + "</a></td> ";
                          }

                          if (GraphType == "0") {
                              URL = "";
                              if (ReportType == "PDMerchant")
                                  URL = "StylewiseData.aspx?GraphType=2&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode;
                              else if (ReportType == "Buyer")
                                  URL = "StylewiseData.aspx?GraphType=2&ReportType=Style&Buyer=" + sou[i].DataID + "&CompCode=" + CompCode;
                              else
                                  URL = "StylewiseData.aspx?GraphType=2&ReportType=Buyer&CompCode=" + (CompCode != "" ? CompCode : sou[i].DataID);                                  

                              if (parseFloat(sou[i].DataValue7) < 0)
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='" + URL + "' style='color:red;' target='_self'>" + sou[i].DataValue7.toFixed(2) + "</a></td> ";
                              else
                                  rpt_str += "   <td  style='text-align:right;color:red;' ><a href='" + URL + "' target='_self'>" + sou[i].DataValue7.toFixed(2) + "</a></td> ";

                          }

                          rpt_str += " </tr> ";

                          TotalSale += parseFloat(sou[i].DataValue1);
                          TotalProfit += parseFloat(sou[i].DataValue2);
                          TotalLoss += parseFloat(Math.abs(sou[i].DataValue3));
                      }
                      rpt_str += " </tbody> ";
                      rpt_str += " <tfoot> ";

                      rpt_str += " <tr> ";
                      rpt_str += "   <td class='text-bold-500'>Total</td> ";
                      rpt_str += "   <td class='text-bold-500' style='text-align:right;' >" + TotalSale.toFixed(2) + "</td> ";
                      if (GraphType == "0" || GraphType == "1")
                          rpt_str += "   <td  style='text-align:right;' >" + TotalProfit.toFixed(2) + "</td> ";
                      if (GraphType == "0" || GraphType == "2")
                          rpt_str += "   <td  style='text-align:right;color:red;' >" + TotalLoss.toFixed(2) + "</td> ";

                      if (GraphType == "0" )
                          rpt_str += "   <td  style='text-align:right;color:red;' ></td> ";

                      if (GraphType == "0" || GraphType == "1")
                          rpt_str += "   <td  style='text-align:right;' >" + (TotalProfit * 100 / TotalSale).toFixed(2) + "</td> ";
                      if (GraphType == "0" || GraphType == "2")
                          rpt_str += "   <td  style='text-align:right;color:red;' >" + (TotalLoss * 100 / TotalSale).toFixed(2) + "</td> ";

                      if (GraphType == "0")
                          rpt_str += "   <td  style='text-align:right;color:red;' ></td> ";

                      rpt_str += " </tr> ";

                      rpt_str += " </tfoot> ";
                      rpt_str += " </table";
                      $("#DV_Report").append(rpt_str);

                      myBar.data.labels = Units;
                      //myBar.data.datasets[0].name = "Sale";
                      //myBar.data.datasets[0].data = DataValue1;

                      if (GraphType == "0" || GraphType == "1") {
                          myBar.data.datasets[0].name = "Profit In Crore";
                          myBar.data.datasets[0].backgroundColor = chartColors.green;
                          myBar.data.datasets[0].data = DataValue2;
                      }
                      if (GraphType == "0" || GraphType == "2") {
                          myBar.data.datasets[1].name = "Loss In Crore";
                          myBar.data.datasets[1].backgroundColor = chartColors.red;
                          myBar.data.datasets[1].data = DataValue3;
                      }
                      //data: {
                      //        labels: [],
                      //        datasets: [
                      //        {
                      //            label: 'Profit In Crore',
                      //            backgroundColor: chartColors.green,
                      //            data: []
                      //        }, {
                      //            label: 'Loss In Crore',
                      //            backgroundColor: chartColors.red,
                      //            data: []
                      //        }]
                      //},

                      myBar.update();

                  },
                  failure: function (errMsg) {
                      $('#errorMessage').text(errMsg);
                  }
              });

            }


        </script>





    </form>
</body>
</html>
