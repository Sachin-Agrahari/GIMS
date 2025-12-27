<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_DOPReport_Default" CodeBehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.12.4.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxmenu.js"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.dataTables.rowGrouping.js" type="text/javascript"></script>

    <link href="../../../JS/CommnUserControl/Graph/jquery.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/Graph/shCoreDefault.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/Graph/shThemejqPlot.css" rel="stylesheet" />

    <script src="../../../JS/CommnUserControl/Graph/jquery.js" type="text/javascript"> </script>
    <script src="../../../JS/CommnUserControl/Graph/shCore.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/Graph/shBrushJScript.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/Graph/shBrushXml.js" type="text/javascript"></script>

    <script src="../../../JS/CommnUserControl/Graph/jqplot_002.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/Graph/jqplot.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/Graph/jqplot_003.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/Graph/jqplot_004.js" type="text/javascript"></script>

    <script type="text/javascript">
        var URL = "Default.aspx";

        $(document).ready(function () {



            $('#txtTdate').hide();
            //$("#DDLPremises").igCombo({ width: 150, dropDownWidth: '250px' });
            //$("#DDLPremises").igCombo("value", 0);

            $(".Option").jqxMenu({ rtl: true, width: '70', height: '25px', autoOpen: false });

            $("#DDLineNo").igCombo({ width: 100 });

            
            $("#DDType").igCombo({ width: 130 });

            $("#BtnShow").click(function () {
                BindReport();
            })

            $("#BtnPrint").click(function () {

                var ReportName = "Report"
                var panel = document.getElementById("dv_Report");
                var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
                printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
                printWindow.document.write(' <style> @page    {   size:  auto;      margin: 5mm;margin-left: 17mm;   }');
                printWindow.document.write(' .InHead {      padding-left: 3px;   }');
                printWindow.document.write(' .InHeadright {   text-align: right;        padding-right: 3px;    }');
                printWindow.document.write(' @media screen {  .myButtons {  visibility: visible;        }    }');
                printWindow.document.write('@media print {    .myButtons {  visibility: hidden; }    }   .TblClass td{    padding-left:5px;   padding-right:5px;}');
                printWindow.document.write('</style><title>' + ReportName + '</title>');
                printWindow.document.write('</head><body>');
                printWindow.document.write(panel.innerHTML);
                printWindow.document.write('</body></html>');
                // printWindow.document.close();
                setTimeout(function () {
                    printWindow.print();
                }, 500);
                setTimeout(function () {
                    printWindow.close();
                }, 500);
                $("#BtnPrint").show();
                // $("#BtnExcel").show();
                return false;

            });

            $(document).delegate("#DDLReportType", "igcomboselectionchanged", function (evt, ui) {
                var ReportType = $("#DDLReportType").igCombo("value");
                $('.HideClass').show();
                // $('#liRemark').show();
                // $('#liReport').show();
                $('#liRemark').hide();
                $('#liReport').hide();

                $('#txtTdate').show();
                if (ReportType == 1 || ReportType == 8)
                    $('#txtTdate').hide();
                else if (ReportType == 2 || ReportType == 3)
                    $('#txtTdate').show();
                else if (ReportType == 6) {
                    $('.HideClass').hide();
                    $('#txtTdate').hide();

                    $('#liRemark').hide();
                    $('#liReport').hide();
                }
                $(".Option").jqxMenu({ rtl: true, width: '70', height: '25px', autoOpen: false });

            })

            $(document).delegate("#DDLPremises", "igcomboselectionchanged", function (evt, ui) {

                $('#DDLineNo').find('option').remove();
                var Unit = GetSelectedValue("DDLPremises");;
                var Dept = $("#lblDept").text();

                $.ajax({
                    type: "GET",
                    url: URL + "/BindLine",
                    contentType: "application/json; charset=utf-8",
                    async: false,
                    data: { Compcode: JSON.stringify(Unit), Dept: JSON.stringify(Dept) },
                    dataType: "json",
                    success: function (response) {

                        // $('#DDLineNo').append($("<option></option>").attr("value", "0").text("-Select-"));
                        //$.each(response.d, function () {
                        //    $('#DDLineNo').append($("<option></option>").attr("value", this.DataID).text(this.DataName));
                        //});

                        var sou = response.d;
                        $("#DDLineNo").igCombo("destroy");

                        $("#DDLineNo").igCombo({
                            dataSource: sou,
                            width: 150,
                            textKey: "DataName",
                            valueKey: "DataID",
                            multiSelection: {
                                enabled: true,
                                showCheckboxes: true
                            },
                        });

                        $("#DDLineNo").igCombo("value", 0);
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

            });

        })

        function OnloadQueryString(Dept, Date, Compcode, ReportType) {
            $("#lblDept").text(Dept);
            $('#txtFdate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#txtTdate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#txtFdate').val(Date);
            $('#txtTdate').val(Date);
            BindPremises(Compcode);

            if (ReportType == 8) {
                 $("#DDLReportType").append("<option value='8'>Inspection Report</option>")
            }
            $("#DDLReportType").val(ReportType).find("option:selected");
            if (ReportType == "") {
                $("#DDLReportType").igCombo({ width: 150 });
                $("#tdMidLine").hide();
            }
            else {
                $("#DDLReportType").igCombo({ width: 170, disabled: true });       
                $("#lblformHeader").text("");
                $("#tdMidLine").show();
                //$("#lblDept").text("");
            }            

          
        }

        function BindPremises(Compcode) {

            // $('#DDLPremises').find('option').remove();
            Dept = $("#lblDept").text();

            $.ajax({
                type: "GET",
                url: URL + "/BindPremises",
                contentType: "application/json; charset=utf-8",
                async: true,
                data: { Dept: JSON.stringify(Dept) },
                dataType: "json",
                success: function (response) {

                    // $('#DDLineNo').append($("<option></option>").attr("value", "0").text("-Select-"));
                    //$.each(response.d, function () {
                    //    $('#DDLPremises').append($("<option></option>").attr("value", this.DataID).text(this.DataName));
                    //});

                    //  $("#DDLPremises").igCombo({ width: 100 });
                    // $("#DDLPremises").igCombo("value", 0);

                    var sou = response.d;
                    $("#DDLPremises").igCombo({
                        width: 150, dataSource: sou,
                        textKey: "DataName",
                        valueKey: "DataID"
                    });
                    $("#DDLPremises").igCombo("value", Compcode);

                    //   { initialSelectedItems: [{ index: 2 }, { index: 5 }, { value: 'items_value' }] }



                    if (Compcode != "") {
                        //setTimeout(function () { BindReport(); }, 1000);
                        BindReport();
                    }


                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function GetSelectedValue(Dropdown) {

            var SelectedValue = '0';

            var items = $("#" + Dropdown).igCombo('selectedItems');

            if (items != null) {
                $.each(items, function (index) {
                    SelectedValue = items[index].data.DataID;
                });
            }

            // if ($("#" + Dropdown).hasClass('ui-igcombo-wrapper')) {
            // if ($("#" + Dropdown).igCombo('value').length > 0)
            //    SelectedValue = $("#" + Dropdown).igCombo('value');
            //  }
            return SelectedValue;
        }
        function OpenLink(Key_number, LineNo) {
            var url = "../ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + Key_number + "&Department=SEWING&IE=1&Buyer=0&LineNo=" + LineNo + "&ItemDesc=&CostShow=0";


            window.open(url, 'popup_MaterialCompleteDetail1', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }
        function BindGraph() {
            var DDLReportType = $("#DDLReportType").igCombo("value");

            if (DDLReportType == 1 || DDLReportType == 2 || DDLReportType == 4 || DDLReportType == 5) {

                var Unit = GetSelectedValue("DDLPremises");//$("#DDLPremises").igCombo("value");
                if (Unit == "0" || Unit == "") {
                    alert("Select Premises");
                    return;
                }

                var txtFdate = $('#txtFdate').val();
                var txtTdate = $('#txtTdate').val();

                var LineNo = GetSelectedItemfromDropDown("DDLineNo");//$("#DDLineNo").igCombo("value");

                var Dept = $("#lblDept").text();

                $.ajax({
                    type: "GET",
                    url: URL + "/BindGraph",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        ReportType: JSON.stringify(DDLReportType), Premises: JSON.stringify(Unit), LineNo: JSON.stringify(LineNo)
                        , txtFdate: JSON.stringify(txtFdate), txtTdate: JSON.stringify(txtTdate), Dept: JSON.stringify(Dept)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {

                        if (DDLReportType == "1") {
                            var numeric1 = [];
                            var numeric2 = [];
                            $.each(response.d, function () {
                                numeric2.push([this.Target, this.LineNo]);
                                numeric1.push([this.Eff, this.LineNo]);
                            });

                            plot2b = $.jqplot('chart2b', [numeric1, numeric2], {
                                seriesDefaults: {
                                    renderer: $.jqplot.BarRenderer,
                                    pointLabels: { show: true, location: 'e', edgeTolerance: -15, formatString: '%.1f', fontSize: 12 },
                                    shadowAngle: 135,
                                    rendererOptions: {
                                        barDirection: 'horizontal'
                                    }

                                }, legend: {
                                    show: true,
                                    location: 'ne',
                                    placement: 'outside'
                                },
                                series: [{ label: 'Eff' }, { label: 'Target' }],
                                axes: {
                                    yaxis: {
                                        renderer: $.jqplot.CategoryAxisRenderer,
                                    }
                                }
                            });

                            $('#chart2b').bind('jqplotDataHighlight',
                                function (ev, seriesIndex, pointIndex, data) {
                                    $('#info2b').html('series: ' + seriesIndex + ', point: ' + pointIndex + ', data: ' + data + ', pageX: ' + ev.pageX + ', pageY: ' + ev.pageY);
                                }
                            );
                            $('#chart2b').bind('jqplotDataClick',
                                function (ev, seriesIndex, pointIndex, data) {
                                    $('#info2c').html('series: ' + seriesIndex + ', point: ' + pointIndex + ', data: ' + data + ', pageX: ' + ev.pageX + ', pageY: ' + ev.pageY);
                                }
                            );

                            $('#chart2b').bind('jqplotDataUnhighlight',
                                function (ev) {
                                    $('#info2b').html('Nothing');
                                }
                            );
                        }

                        if (DDLReportType == "4" || DDLReportType == "5") {
                            var numeric1 = [];
                            var numeric2 = [];
                            $.each(response.d, function () {
                                numeric1.push([this.StyleNo, this.Target,]);
                                numeric2.push([this.StyleNo, this.Eff,]);
                            });

                            plot2b = $.jqplot('chart2b', [numeric1, numeric2], {
                                seriesDefaults: {
                                    renderer: $.jqplot.BarRenderer,
                                    pointLabels: { show: true, location: 'ne', edgeTolerance: -15, formatString: '%.1f', fontSize: 12 },
                                    shadowAngle: 135,
                                    rendererOptions: {
                                        barDirection: 'vertical'
                                    }

                                }, legend: {
                                    show: true,
                                    location: 'ne',
                                    placement: 'outside'
                                },
                                series: [{ label: 'Target' }, { label: 'Eff' }],
                                axes: {
                                    xaxis: {
                                        renderer: $.jqplot.CategoryAxisRenderer,
                                    }
                                }
                            });

                            $('#chart2b').bind('jqplotDataHighlight',
                                function (ev, seriesIndex, pointIndex, data) {
                                    $('#info2b').html('series: ' + seriesIndex + ', point: ' + pointIndex + ', data: ' + data + ', pageX: ' + ev.pageX + ', pageY: ' + ev.pageY);
                                }
                            );
                            $('#chart2b').bind('jqplotDataClick',
                                function (ev, seriesIndex, pointIndex, data) {
                                    $('#info2c').html('series: ' + seriesIndex + ', point: ' + pointIndex + ', data: ' + data + ', pageX: ' + ev.pageX + ', pageY: ' + ev.pageY);
                                }
                            );

                            $('#chart2b').bind('jqplotDataUnhighlight',
                                function (ev) {
                                    $('#info2b').html('Nothing');
                                }
                            );
                        }
                        if (DDLReportType == "2") {

                            var l0 = [];
                            var l1 = [];
                            var l2 = [];
                            $.each(response.d, function () {
                                l0.push(this.Target);
                                l1.push(this.Eff)
                                l2.push(this.PlanDate);
                            });

                            var plot1 = $.jqplot("chart1", [l0, l1], {
                                title: "Actual vs Target efficiency",
                                axes: {
                                    xaxis: {
                                        renderer: $.jqplot.CategoryAxisRenderer,
                                        ticks: l2,
                                        tickRenderer: $.jqplot.CanvasAxisTickRenderer,
                                        tickOptions: {
                                            angle: -90,
                                            fontSize: '10pt',
                                            showMark: false,
                                            showGridline: false
                                        }
                                    }
                                },
                                legend: {
                                    show: true,
                                    location: 'ne',
                                    placement: 'inside'
                                },
                                series: [{ label: 'Eff' }, { label: 'Target' }],
                                axesDefaults: {
                                    pad: 1.05
                                },
                                //////
                                // Use the fillBetween option to control fill between two
                                // lines on a plot.
                                //////
                                fillBetween: {
                                    // series1: Required, if missing won't fill.
                                    series1: [1, 3],
                                    // series2: Required, if  missing won't fill.
                                    series2: [2, 4],
                                    // color: Optional, defaults to fillColor of series1.
                                    color: "rgba(227, 167, 111, 0.7)",
                                    // baseSeries:  Optional.  Put fill on a layer below this series
                                    // index.  Defaults to 0 (first series).  If an index higher than 0 is
                                    // used, fill will hide series below it.
                                    baseSeries: 0,
                                    // fill:  Optional, defaults to true.  False to turn off fill.
                                    fill: true
                                },
                                seriesDefaults: {
                                    rendererOptions: {
                                        //////
                                        // Turn on line smoothing.  By default, a constrained cubic spline
                                        // interpolation algorithm is used which will not overshoot or
                                        // undershoot any data points.
                                        //////
                                        smooth: true
                                    }
                                }
                            });
                        }


                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
            }

        };

        function BindReport() {

            var DDLReportType = $("#DDLReportType").igCombo("value");

            var Unit = GetSelectedValue("DDLPremises");;
            if ((Unit == "0" || Unit == "") && DDLReportType != 6 && DDLReportType != 1) {
                alert("Select Premises");
                return;
            }

            if (DDLReportType == 6)
                Unit = "0";


            if (DDLReportType == 1 && Unit == "0")
                Unit = "";


            var txtFdate = $('#txtFdate').val();
            var txtTdate = $('#txtTdate').val();

            var LineNo = GetSelectedItemfromDropDown("DDLineNo");//$("#DDLineNo").igCombo("value");

            var Dept = $("#lblDept").text();
            var Type = $("#DDType").igCombo("value");

            $.ajax({
                type: "GET",
                url: URL + "/BindReport",
                contentType: "application/json; charset=utf-8",
                data: {
                    ReportType: JSON.stringify(DDLReportType), Premises: JSON.stringify(Unit), LineNo: JSON.stringify(LineNo)
                    , txtFdate: JSON.stringify(txtFdate), txtTdate: JSON.stringify(txtTdate), Dept: JSON.stringify(Dept), shift: JSON.stringify(""), Type: JSON.stringify(Type)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;
                    $('#dv_Report').html('');
                    //   $('#Printarea').html('');
                    $('#dv_Report').append(response.d);

                    if (DDLReportType == 4 || DDLReportType == 5 || DDLReportType == 6) {
                        var table = $('#Tblmain').DataTable({
                            "paging": false,
                            "ordering": false,
                            "info": false,
                            "searching": false
                        });

                        if (DDLReportType == 6) {
                            $('#Tblmain tbody').on('click', 'td.details-control', function () {
                                var tr = $(this).closest('tr');
                                var row = table.row(tr);


                                if (tr.hasClass('shown')) {
                                    // This row is already open - close it
                                    // row.child.hide();
                                    format(row.data(), 0);
                                    tr.removeClass('shown');
                                    tr.removeAttr('style');
                                }
                                else {
                                    // Open this row

                                    format(row.data(), 1);
                                    //  row.child(row.data()[0]).show();
                                    tr.addClass('shown');
                                    tr.attr('style', 'font-weight: bold;');
                                }

                                //if (row.child.isShown()) {
                                //    // This row is already open - close it
                                //    row.child.hide();
                                //    tr.removeClass('shown');
                                //}
                                //else {
                                //    // Open this row

                                //    row.child(format(row.data())).show();
                                //    tr.addClass('shown');
                                //}
                            });
                        }

                    }
                    if (DDLReportType != 1)
                        BindGraph();

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        };

        function format(d, show) {
            // `d` is the original data object for the row

            if (show == 0) {
                $("." + d[16]).hide();
            }
            else {
                $("." + d[16]).show();
            }
            //var str = "";
            //$('#Tblmain > tbody > tr.' + d[16]).each(function () {
            //    str += "<tr>";
            //    str += $(this)[0].innerHTML;
            //    str += "</tr>";
            //});

            //return str;

            //alert(d[16]);

            //return '<table cellpadding="5" cellspacing="0" border="0" style="padding-left:50px;">' +
            //    '<tr>' +
            //        '<td>Full name:</td>' +
            //        '<td>' + d.name + '</td>' +
            //    '</tr>' +
            //    '<tr>' +
            //        '<td>Extension number:</td>' +
            //        '<td>' + d.extn + '</td>' +
            //    '</tr>' +
            //    '<tr>' +
            //        '<td>Extra info:</td>' +
            //        '<td>And any further details here (images etc)...</td>' +
            //    '</tr>' +
            //'</table>';
        }

        function GetSelectedItemfromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID + ",";
                    checkedText += items[index].data.DataName.trim() + ",";
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedText;
        }

        //function GetSelectedItemfromDropDown(Dropdown) {

        //    var items = $("#" + Dropdown).igCombo('selectedItems');

        //    var checkedItems = "";
        //    var checkedText = "";
        //    if (items != null) {
        //        $.each(items, function (index) {
        //            checkedItems += items[index].data.text+ ",";
        //            checkedText += items[index].data.text.trim() + ",";
        //        });
        //        $("#" + Dropdown).attr('title', checkedText);
        //    }
        //    return checkedItems;

        //}

        function Export(dv) {
            //alert(dv);
            var ReportType = '<table>' + $('#' + dv).html() + '</table>';
            var html = " <style> .ChkChallan{ display:none;}  </style>" + ReportType;
            window.open('data:application/vnd.ms-excel,' + escape(html));
        }


    </script>

    <style>
        .jqx-menu-item-top {
            border: 1px solid transparent;
            text-indent: 0;
            list-style: none;
            padding: 2px 8px 2px 8px;
            left: 100%;
            overflow: hidden;
            color: inherit;
            right: 0;
            margin: 0px 1px 0px 1px;
            cursor: pointer;
        }

        .jqx-widget-header {
            background: #00a2e8;
        }


        .jqx-widget {
            color: #fbfbfb;
            font: bold 11px Arial, Helvetica, sans-serif;
        }

        .txtDate {
            font-family: Calibri;
            font-size: 14px;
            border: 1px solid #dfeffc;
            width: 136px;
            height: 23px;
            text-align: center;
            border-radius: 2px;
        }

        th.vertical-text {
            /* Something you can count on */
            height: 140px;
            white-space: nowrap;
        }

            th.vertical-text > div {
                transform:
                /* Magic Numbers */
                translate(10px, 60px)
                /* 45 is really 360 - 45 */
                rotate(270deg);
                width: 15px;
            }

                th.vertical-text > div > span {
                    border-bottom: 1px solid #ccc;
                    padding: 5px 5px;
                }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table style="min-width: 900px;">
        <tr>
            <td colspan="10">
                <label id="lblDept" style="font-weight: bold;"></label>
                <label style="font-weight: bold;" id="lblformHeader">DOP REPORT</label>
            </td>
        </tr>
        <tr>
            <td></td>
            <td style="width: 150px;">
                <select id="DDLReportType">
                    <option value="1">Date Wise</option>
                    <option value="2">Summary</option>
                    <option value="7">Loss Time
                    </option>
                    <option value="3">Efficiency Board</option>
                    <option value="4">Style Running</option>
                    <option value="5">Style Close</option>
                    <option value="6">Daily Unitwise Efficiency Report</option>
                <%--    <option value="8">Inspection Report</option>--%>
                </select>
            </td>
            <td class="Heading HideClass" style="width: 60px;">Premises</td>
            <td class="HideClass" style="width: 150px;">
                <div id="DDLPremises">
                </div>
                <%--   <select id="DDLPremises">
                    <option value="GG208">GI208</option>
                    <option value="GG236">GI236</option>
                </select>--%>
            </td>
            <td class="Heading HideClass" style="width: 60px;">Line No</td>
            <td class="HideClass" style="width: 150px;">
                <select id="DDLineNo">
                </select>
            </td>
             <td class="HideClass" id="tdMidLine" style="width: 150px;">
                <select id="DDType">
                    <option value="MID LINE">MID LINE</option>
                    <option value="END LINE">END LINE</option>
                    <option value="ROVING">ROVING</option>
                    <option value="FINISHING QC">FINISHING QC</option>
                     <option value="FINISHING QA">FINISHING QA</option>
                </select>
            </td>
            <td class="Heading HideClass" style="width: 40px;">Date</td>
            <td>
                <input type="text" id="txtFdate" style="width: 80px;" class="txtDate" />
                <input type="text" id="txtTdate" style="width: 80px;" class="txtDate" />
            </td>

            <td>
                <input type="button" id="BtnPrint" class="btnNew" value="Print" style="float: right; height: 27px;" />

                <div class='Option' style='float: right;'>
                    <ul>
                        <li id='Option'>Export 
                             <ul style='width: 150px;'>
                                 <li>
                                     <a href='javascript:void(0);' onclick='Export("Tblmain")'>Detail
                                     </a>
                                 </li>
                                 <li id="liRemark" style="display: none;">
                                     <a href='javascript:void(0);' onclick='Export("TblRemark")'>Remark Summary
                                     </a>
                                 </li>
                                 <li id="liReport" style="display: none;">
                                     <a href='javascript:void(0);' onclick='Export("dv_Report")'>Complete
                                     </a>
                                 </li>
                             </ul>
                        </li>
                    </ul>
                </div>

                <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right; height: 27px;" />

            </td>
        </tr>
        <tr>
            <td colspan="10">
                <div id="dv_Report" style="height:700px;overflow-y:auto;" >
                </div>
            </td>
        </tr>
    </table>


</asp:Content>

