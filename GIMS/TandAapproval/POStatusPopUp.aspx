<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_POStatusPopUp_New" Codebehind="POStatusPopUp.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Fabric PO Status Report</title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/MultiheaderGrid2.css" rel="stylesheet" />
    <style type="text/css">
        .ui-jqgrid tr.jqgrow {
            outline-style: none;
            height: 50px !important;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 52px !important;
            text-align: left;
        }

        .ui-widget-content {
            border: 1px solid black !important;
        }

            .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default {
                border: 1px solid black;
                color: black;
            }

        #TblGrid_ordered_qty, #TblGrid_PO_UOM, #TblGrid_CalGreyIssue {
            text-align: right;
        }

        .ui-jqgrid tr.jqgrow td {
            white-space: pre-wrap;
        }
    </style>
    <script type="text/javascript">
        var URL = "POStatusPopUp.aspx";
        var JsonMainData;
        $(document).ready(function () {
            $(document).ajaxStart(function () {
                $("#wait").css("display", "block");
            });
            $(document).ajaxComplete(function () {
                $("#wait").css("display", "none");
            });

            var Key_Number = '', MatId = 0, Colorid = 0, PrintType = 0, QualitySize = 0, MatType;

            MatType = getUrlParameter('Type');
            Key_Number = getUrlParameter('KeyNumber');
            MatId = getUrlParameter('MatId');
            Colorid = getUrlParameter('Colorid');
            PrintType = getUrlParameter('Print');
            QualitySize = getUrlParameter('Quality');

            if (MatType == "A") {
                PrintType = getUrlParameter('AccType');
                QualitySize = getUrlParameter('Size');
                $('#LblMainHeading').text('ACCESSORY PO-STATUS REPORT');
                $(document).prop('title', 'ACCESSORY PO-STATUS REPORT');
                BindGridBYJSON("");
            }
            else {
                BindFabGridBYJSON("");
                $(document).prop('title', 'FABRIC PO-STATUS REPORT');
            }

            PrintType = (PrintType == "" ? "0" : PrintType);
            QualitySize = (QualitySize == "" ? "0" : QualitySize);
            Colorid = (Colorid == "" ? "0" : Colorid);

            var Process = getUrlParameter('Process');
            var Import = getUrlParameter('Import');
            var Units = getUrlParameter('Units');
            var Reorder = getUrlParameter('Reorder');

            var StyleID = getUrlParameter('StyleID');
            StyleID = (StyleID == "" ? "0" : StyleID);

            var Style_Fab_ID = getUrlParameter('Style_Fab_ID');
            Style_Fab_ID = (Style_Fab_ID == "" ? "0" : Style_Fab_ID);

            var Units = getUrlParameter('Units');
            var Process = getUrlParameter('Process');
            var PoNo = getUrlParameter('PoNo');
            var Grey = getUrlParameter('Grey');


            $('#HMattype').val(MatType);
            $('#HKey_Number').val(Key_Number);
            $('#HMatID').val(MatId);
            $('#HColorId').val(Colorid);
            $('#HSizeID').val(QualitySize);
            $('#HAccType').val(PrintType);
            $('#HStyle_Fab_ID').val(Style_Fab_ID);
            $('#HStyleID').val(StyleID);

            $('#HUnits').val(Units);
            $('#HProcess').val(Process);
            $('#HPoNo').val(PoNo);
            $('#HGrey').val(Grey);

            _BindGrid();
            //$(window).resize(function () {
            //    var MatType = $('#HMattype').val();
               
            //    if (MatType == "F") {
            //        BindFabGridBYJSON(JsonMainData);
            //    }
            //    else {
            //        BindGridBYJSON(JsonMainData);
            //    }
            //});

        });
        function _BindGrid() {

            var UserProfile = $('#HUserProfile').val();
            var Compcode = $('#HCompcode').val();
            var LoginName = $('#HLoginName').val();
            var PrintType = 0, QualitySize = 0, Colorid = 0;
            if (Compcode == "") {
                alert('Session Expired !');
                return;
            }
            var MatType = $('#HMattype').val();
            var Key_Number = $('#HKey_Number').val();
            var MatId = $('#HMatID').val();
            var Colorid = $('#HColorId').val();
            var QualitySize = $('#HSizeID').val();
            var PrintType = $('#HAccType').val();
            var Style_Fab_ID = $('#HStyle_Fab_ID').val();
            var StyleID = $('#HStyleID').val();
            var Units = $('#HUnits').val();
            var Process = $('#HProcess').val();
            var PoNo = $('#HPoNo').val();
            var Grey = $('#HGrey').val();


            var JsonData = {
                Key_Number: Key_Number, MatID: MatId, ColorId: Colorid, SizeID: QualitySize, AccType: PrintType,
                Style_Fab_ID: Style_Fab_ID, StyleID: StyleID, MatType: MatType, Units: Units, Process: Process, PoNo: PoNo, Grey: Grey
            };

            $.ajax({
                type: "POST",
                url: URL + "/BindGrid",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    JsonMainData = GRdData;
                   
                    if (MatType == "A") {
                        CreateTable(GRdData);
                        BindGridBYJSON(GRdData);
                    }
                    else if (MatType == "F") {
                        CreateFabricTable(GRdData);
                        BindFabGridBYJSON(GRdData);
                    }
                }
            });

        }
        function BindGridBYJSON(GRdData) {
            var WinWidth = $(window).width() - 50;



            $('#TblGrid').jqGrid('GridUnload');
            $("#TblGrid").jqGrid({
                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                colNames: ['Buyer/Style No', 'Order No/Order Dt', 'Buyer', 'Accessory/Type/Size/Colour', 'Order', 'Received', 'Balance', 'Unit'
                    , 'PO Coordinator', 'Delivery Date <br/> Start/End ', 'Revised Supplier Date', 'Delay Remarks', '', '', '', '', ''],
                colModel: [
                            { name: 'BuyerStyle', index: 'BuyerStyle', align: 'Left', width: 150, formatter: lblBuyerStyle },
                            { name: 'OrderNODate', index: 'Req_date', align: 'Left', width: 100, formatter: AnchorOrderNoDate },
                            { name: 'Vendor', index: 'Vendor', align: 'Left', width: 150, },
                            { name: 'MaterialName', index: 'MaterialName', align: 'Left', width: 200, },
                            { name: 'ordered_qty', index: 'ordered_qty', align: 'right', width: 80, formatter: lblOrderQtyRate },
                            { name: 'Rec_Qty', index: 'Rec_Qty', align: 'right', width: 80, formatter: 'number', formatoptions: { decimalPlaces: 1 } },
                            { name: 'Bal_Qty', index: 'Bal_Qty', align: 'right', width: 50, formatter: 'number', formatoptions: { decimalPlaces: 1 } },
                            { name: 'UOM', index: 'UOM', align: 'Left', width: 80, },
                            { name: 'Po_Coordinator', index: 'Po_Coordinator', align: 'Left', width: 80, },
                            { name: 'Delivery_Date', index: 'Delivery_Date', align: 'Left', width: 85, },
                            { name: 'Rev_Del_Date', index: 'Rev_Del_Date', align: 'Left', width: 80, },
                            { name: 'remark', index: 'remark', align: 'Left', width: 100, },
                            { name: 'ordered_qty', index: 'ordered_qty', align: 'Left', hidden: true, },
                            { name: 'Rate', index: 'Rate', align: 'Left', hidden: true, },
                            { name: 'Currency', index: 'Currency', align: 'Left', hidden: true, },
                            { name: 'Compcode', index: 'Compcode', align: 'Left', hidden: true, },
                            { name: 'Po_no', index: 'Po_no', align: 'Left', hidden: true, },


                ],
                height: 'auto',
                width: WinWidth,
                rowNum: 1000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                shrinkToFit: true,
                viewrecords: true,
                rownumbers: true,
                gridview: true,
                footerrow: true,
                cmTemplate: { sortable: false },
                loadComplete: function () {

                    var $grid = $('#TblGrid');

                    var ordered_qtySum = $grid.jqGrid('getCol', 'ordered_qty', false, 'sum');
                    var Rec_QtySum = $grid.jqGrid('getCol', 'Rec_Qty', false, 'sum');
                    var Bal_QtySum = $grid.jqGrid('getCol', 'Bal_Qty', false, 'sum');

                    $grid.jqGrid('footerData', 'set', {
                        MaterialName: '<span style="padding-left: 130px;">Total:</span>', ordered_qty: ordered_qtySum,
                        Rec_Qty: Rec_QtySum, Bal_Qty: Bal_QtySum,
                    });

                },
                onSelectRow: function (ids, e) {

                },
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                afterEditCell: function (id, name, val, IRow, ICol) {
                    saverow = IRow;
                    savecol = ICol;
                }
            });


            $("#TblGrid").jqGrid("setGroupHeaders", {
                useColSpanStyle: true,
                groupHeaders: [
                    {
                        startColumnName: "ordered_qty", numberOfColumns: 3, align: 'center', titleText: 'Quantity'
                    },

                ]
            });
        }
        function BindFabGridBYJSON(GRdData) {

            var WinWidth = $(window).width() - 50;

            $('#TblGrid').jqGrid('GridUnload');
            $("#TblGrid").jqGrid({
                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                colNames: ['Style No/<br/>Del. Date', 'Order No/<br/>Order Dt/<br/>With Fab', 'Supplier`s<br/> Name', 'Fabric/Quality', 'Print/Color',
                            'Process <br/>Width/<br/>Rate', 'Order/<br/>Reprocessing<br/> Issue', 'Received/<br/>Reprocessing', 'Balance/<br/>Reject', 'UOM', 'Grey Issue<br/>/Date<br/>/Shrinkage<br/>/Net', 'Initial/<br/>S/Off/<br/>L/Dips', 'Contact <br/>Person', 'Supplier Date <br/>as Per PI', 'Revised <br/>Supplier<br/>Date', 'Remark', 'Fabric Flow', '', '', '', '', '', '', ''
                            , '', '', ''
                ],
                colModel: [
                            { name: 'StyleNoData', index: 'StyleNoData', align: 'Left', width: 80, formatter: lblStyleDelDate },
                            { name: 'PO_NoData', index: 'PO_NoData', align: 'Left', width: 65, formatter: lblPONoDateWithFab },
                            { name: 'VENDOR', index: 'VENDOR', align: 'Left', width: 80 },
                            { name: 'Fquality', index: 'Fquality', align: 'Left', width: 80 },
                            { name: 'PrintColor', index: 'Print', align: 'Left', width: 60, formatter: lblPrintColour },
                            { name: 'ProcessWidthRate', index: 'Process', align: 'Left', width: 60, formatter: lblProcessWidthRate },
                            { name: 'ordered_qtyData', index: 'ordered_qtyData', align: 'right', width: 60, formatter: lblOrderReprocess },
                            { name: 'ReceiveRe', index: 'PO_UOM', align: 'right', width: 60, formatter: lblRecievedRe },
                            { name: 'Bal_RejectPer', index: 'Bal_RejectPer', align: 'right', width: 60, formatter: lblBal_BalPer },
                            { name: 'PO_UOM', index: 'PO_UOM', align: 'center', width: 30 },
                            { name: 'GreyIntDate', index: 'GreyIntDate', align: 'right', width: 60, formatter: lblGreyIntDate },
                            { name: 'Inital_S_OFF_LDips', index: 'Inital_S_OFF_LDips', align: 'Left', width: 60 },
                            { name: 'Contact_Person', index: 'Contact_Person', align: 'Left', width: 72 },
                            { name: 'SDatePI', index: 'SDatePI', align: 'Left', width: 60, formatter: lblSDatePI },
                            { name: 'RevisedSDate', index: 'RevisedSDate', align: 'Left', width: 60, formatter: lblRevisedSDate },
                            { name: 'Remark', index: 'Remark', align: 'Left', width: 60, formatter: lblRemark },
                            { name: 'FabFlowTbl', index: 'FabFlowTbl', align: 'center', width: 100 },
                            { name: 'ordered_qty', index: 'ordered_qty', align: 'right', hidden: true },
                            { name: 'PO_No', index: 'PO_No', align: 'right', hidden: true },
                            { name: 'CompCode', index: 'CompCode', align: 'right', hidden: true },

                            { name: 'FabID', index: 'FabID', align: 'right', hidden: true },
                            { name: 'cid', index: 'cid', align: 'right', hidden: true },
                            { name: 'pid', index: 'pid', align: 'right', hidden: true },
                            { name: 'Qid', index: 'Qid', align: 'right', hidden: true },
                            { name: 'Key_Number', index: 'Key_Number', align: 'right', hidden: true },
                            { name: 'Process', index: 'Process', align: 'right', hidden: true },
                            { name: 'StyleNo', index: 'StyleNo', align: 'right', hidden: true },


                ],
                height: 'auto',
                width: WinWidth,
                rowNum: 1000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                shrinkToFit: true,
                viewrecords: true,
                gridview: true,
                rownumbers: true,
                footerrow: true,
                cmTemplate: { sortable: false },
                loadComplete: function () {
                    var $grid = $('#TblGrid');
                    var ordered_qtySum = $grid.jqGrid('getCol', 'ordered_qty1', false, 'sum');
                    var Rec_QtySum = $grid.jqGrid('getCol', 'Rec_Qty', false, 'sum');
                    var Bal_QtySum = $grid.jqGrid('getCol', 'Bal_Qty', false, 'sum');

                    $grid.jqGrid('footerData', 'set', {
                        ProcessWidthRate: '<span style="padding-left: 130px;">Total:</span>', ordered_qtyData: ordered_qtySum,
                        ReceiveRe: Rec_QtySum, Bal_RejectPer: Bal_QtySum, GreyIntDate: ""
                    });

                },
                onSelectRow: function (ids, e) {

                },
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                afterEditCell: function (id, name, val, IRow, ICol) {
                    saverow = IRow;
                    savecol = ICol;
                }
            });


            $("#TblGrid").jqGrid("setGroupHeaders", {
                useColSpanStyle: true,
                groupHeaders: [
                    {
                        startColumnName: "ordered_qtyData", numberOfColumns: 3, align: 'center', titleText: 'Quantity'
                    },

                ]
            });
        }
        function getUrlParameter(name) {
            name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
            var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
            var results = regex.exec(location.search);
            return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
        };
        function CreateTable(GRdData) {
            var Key_Number = $('#HKey_Number').val();

            $('#TblHTML').html('');
            var trHTML = '';
            var MatType = getUrlParameter('Type');
            trHTML += '<tr>';
            trHTML += '<th colspan="13" style="border-left:none;border-right:none;border-top:none;border-bottom:none"><h2> Fabric PO-Status Report</h2></th>';
            trHTML += '</tr>';
            trHTML += '<tr>';
            trHTML += '<th rowspan="2">S.No.</th>';
            trHTML += '<th rowspan="2">Buyer/ Style No.</th>';
            trHTML += '<th rowspan="2">	Order No./ Order Dt</th>';
            trHTML += '<th rowspan="2">Supplier Name</th>';
            trHTML += '<th rowspan="2">	Accessory/Type/Size/Color</th>';
            trHTML += '<th colspan="3">Quantity</th>';
            trHTML += '<th rowspan="2">Unit</th>';
            trHTML += '<th rowspan="2">Po Coordinator</th>';
            trHTML += '<th rowspan="2">Delivery Date Start/End</th>';
            trHTML += '<th rowspan="2">Revised Supplier Date</th>';
            trHTML += '<th rowspan="2">Delay Remarks</th>';
            trHTML += '</tr>';
            trHTML += '<tr>';
            trHTML += '<th>Order</th>';
            trHTML += '<th>Recieved</th>';
            trHTML += '<th>Balance</th>';
            trHTML += '<tr>';

            var AllStyles = "";
            var AllKeyNos = "";
            var SrNo = 0;
            $.each(GRdData, function (i, item) {
                if (AllStyles == "") {
                    AllStyles = item.STYLENO;
                    AllKeyNos = Key_Number;
                    $('#DvDetail').append(item.secondtbl)
                }

                SrNo += 1;
                trHTML += '<tr>';
                trHTML += '<td style="text-align:center">' + SrNo + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Buyer + '<br/>' + item.STYLENO + '</td>';
                trHTML += '<td style="text-align:Left;">' + item.PODetail + ' </td>';
                trHTML += '<td style="text-align:Left;">' + item.Vendor + ' </td>';
                trHTML += '<td style="text-align:Left">' + item.MaterialName + '</td>';
                trHTML += '<td style="text-align:right">' + item.ordered_qty + '<br/>@' + item.Rate + '' + item.Currency + '</td>';
                trHTML += '<td style="text-align:right">' + item.Rec_Qty + '</td>';
                trHTML += '<td style="text-align:right">' + item.Bal_Qty + '</td>';
                trHTML += '<td style="text-align:center">' + item.UOM + '</td>';
                trHTML += '<td style="text-align:Left;">' + item.Po_Coordinator + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Delivery_Date + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Rev_Del_Date + '</td>';
                trHTML += '<td style="text-align:Left">' + item.remark + '</td>';
                trHTML += '</tr>';
            });


            $('#LblStyleNo').text(AllStyles);
            $('#LblKey_Number').text(AllKeyNos);
            $('#TblHTML').append(trHTML);
        }

        function CreateFabricTable(GRdData) {
            var Key_Number = $('#HKey_Number').val();

            $('#TblHTML').html('');
            var trHTML = '';
            var MatType = getUrlParameter('Type');
            trHTML += '<tr>';
            trHTML += '<th colspan="18" style="border-left:none;border-right:none;border-top:none;border-bottom:none"><h2> FABRIC PO-STATUS REPORT</h2></th>';
            trHTML += '</tr>';
            trHTML += '<tr>';
            trHTML += '<th rowspan="2" style="text-align:center">Sr. No.</th>';
            trHTML += '<th rowspan="2" style="text-align:left">Style No /Del Dt.</th>';
            trHTML += '<th rowspan="2" style="text-align:left">Order No /Order Dt /With Fab</th>';
            trHTML += '<th rowspan="2" style="text-align:left">Supplier`s Name</th>';
            trHTML += '<th rowspan="2" style="text-align:left">Fabric/Quality</th>';
            trHTML += '<th rowspan="2" style="text-align:left">Print/Color</th>';
            trHTML += '<th rowspan="2" style="text-align:left">Process Width /Rate</th>';
            trHTML += '<th colspan="3" style="text-align:center">Quantity</th>';
            trHTML += '<th rowspan="2" style="text-align:center">UOM</th>';
            trHTML += '<th rowspan="2" style="text-align:right">Grey Issue /Date /Shrinkage /Net</th>';
            trHTML += '<th rowspan="2" style="text-align:left">Initial/S/OFF/L/Dips</th>';
            trHTML += '<th rowspan="2" style="text-align:Left">Contact Person</th>';
            trHTML += '<th rowspan="2" style="text-align:Left">Supplier Date As Per PI</th>';
            trHTML += '<th rowspan="2" style="text-align:Left">Revised Supplier Date</th>';
            trHTML += '<th rowspan="2" style="text-align:Left">Remark</th>';
            trHTML += '<th rowspan="2" style="text-align:Left">Fabric Flow</th>';
            trHTML += '</tr>';

            trHTML += '<tr>';
            trHTML += '<th style="text-align:right">Order/Reprocessing issue</th>';
            trHTML += '<th style="text-align:right">Recieved /Reprocessing</th>';
            trHTML += '<th style="text-align:right">Balance / Reject</th>';
            trHTML += '</tr>';

            var AllStyles = "";
            var AllKeyNos = "";
            var SrNo = 0;
            $.each(GRdData, function (i, item) {
                if (AllStyles == "") {
                    AllStyles = item.StyleNo;
                    AllKeyNos = Key_Number;
                    $('#DvDetail').append(item.secondtbl)
                }
                SrNo += 1;
                trHTML += '<tr>';
                trHTML += '<td style="text-align:Left">' + SrNo + '</td>';
                trHTML += '<td style="text-align:Left">' + item.StyleNo + '<br/><br/>' + item.Deliverydate + '</td>';
                trHTML += '<td style="text-align:Left;">' + item.PO_No + '<br/>' + item.Po_date + '<br/>' + item.ProcessWF + '</td>';
                trHTML += '<td style="text-align:Left;">' + item.VENDOR + ' </td>';
                trHTML += '<td style="text-align:Left">' + item.Fquality + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Print + '<br/><br/>' + item.COLOR + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Process + '<br/>' + item.Width + '<br/>' + item.Rate + '</td>';
                trHTML += '<td style="text-align:right">' + item.ordered_qty.toFixed(1) + '<br/><br/>' + item.ReOrderQty.toFixed(1) + '</td>';
                trHTML += '<td style="text-align:right">' + item.Recieved.toFixed(1) + '<br/><br/>' + item.ReRecieveQty.toFixed(1) + '</td>';
                trHTML += '<td style="text-align:right">' + item.Balance.toFixed(1) + '(' + item.BalancePer.toFixed(1) + '%)<br/>' + item.Reject.toFixed(1) + '</td>';
                trHTML += '<td style="text-align:center">' + item.PO_UOM + '</td>';
                trHTML += '<td style="text-align:right;">' + item.CalGreyIssue.toFixed(1) + '<br/>' + item.GrayIssueDt + '<br/>' + item.shrink_per + '<br/>' +  + '</td>';//item.Net.toFixed(1)
                trHTML += '<td style="text-align:Left">' + item.Inital_S_OFF_LDips + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Contact_Person + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Deliverydate + '<br/><br/>' + item.NuDel_Date + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Rev_Del_Date + '<br/><br/>' + item.Rev_NuDel_Date + '</td>';
                trHTML += '<td style="text-align:Left">' + item.POdateRevisionRemarks + '<br/><br/>' + item.SpclRemark + '</td>';
                trHTML += '<td style="text-align:Left">' + item.FabFlowTbl + '</td>';

                trHTML += '</tr>';
            });


            $('#LblStyleNo').text(AllStyles);
            $('#LblKey_Number').text(AllKeyNos);

            $('#TblHTML').append(trHTML);
        }

        function printpage(dvData) {
            var MatType = $('#HMattype').val();
            var contents = document.getElementById(dvData).innerHTML;

            var detailHtml = document.getElementById('DvDetail').innerHTML;
      
            var frame1 = document.createElement('iframe');
            frame1.name = "frame1";
            frame1.style.position = "absolute";
            frame1.style.top = "-1000000px";
            document.body.appendChild(frame1);

            var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
            frameDoc.document.open();
            frameDoc.document.write('<html><head>');
            frameDoc.document.write('<style type="text/css"> @page    {   size : landscape;      margin: 2mm;  };  ');
            frameDoc.document.write('</style>');
            frameDoc.document.write('</head><body>');
            frameDoc.document.write(contents);
            frameDoc.document.write('<br/><br/>');
            frameDoc.document.write('<div style="width:100%;text-align:center">' + detailHtml + '</div>');
            frameDoc.document.write('</body></html>');
            if (MatType == "F")
                frameDoc.document.title = "Fabric_PO_Status";
            else
                frameDoc.document.title = "Accessory_PO_Status";

            
            frameDoc.document.close();
            setTimeout(function () {
                window.frames["frame1"].focus();
                window.frames["frame1"].print();
                document.body.removeChild(frame1);
            }, 500);
            return false;
        }

        function lblBuyerStyle(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<label id='LblBuyer-" + options.rowId + "' >" + rowObject.Buyer + "</label>"
            CtrlString += "/ <label id='LblStyle-" + options.rowId + "' >" + rowObject.STYLENO + "</label>"
            return CtrlString;
        }
        function AnchorOrderNoDate(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<a href='javascript:void(0);' onclick='OpenAccessoryPODetail(" + options.rowId + ");' ";
            CtrlString += " id='AOrderNoDate-" + options.rowId + "' >" + rowObject.PODetail + "</label>"
            return CtrlString;
        }
        var Sumordered_qty = 0;
        function lblOrderQtyRate(cellvalue, options, rowObject) {
            var CtrlString = "";
            if (options.rowId != "") {
                Sumordered_qty += rowObject.ordered_qty;
                CtrlString = "<label id='Lblordered_qty-" + options.rowId + "' >" + rowObject.ordered_qty + "</label>"
                CtrlString += "<br/> @<label id='LblRate-" + options.rowId + "' >" + parseFloat(rowObject.Rate).toFixed(2) + "" + rowObject.Currency + "</label>"
            }
            else {
                CtrlString = "<label id='Lblordered_qty-" + options.rowId + "' >" + Sumordered_qty + "</label>"
            }
            return CtrlString;
        }
        function OpenCrystalReport(CurrRow) {
            var Req_NO = $('#TblGrid').jqGrid('getCell', CurrRow, 'Req_NO');
            var MatType = $('#TblGrid').jqGrid('getCell', CurrRow, 'MatType');
            var Compcode = $('#TblGrid').jqGrid('getCell', CurrRow, 'Compcode');

            var url = "";
            if (MatType == "F") {
                url = "/Reports/PrintReport.aspx?ChallanNo=" + Req_NO + "&MatType=" + MatType + "&Compcode=" + Compcode + "&ReportName=ReqFab&Option=0&RepType=6";
            }
            else {
                url = "/Reports/PrintReport.aspx?ChallanNo=" + Req_NO + "&MatType=" + MatType + "&Compcode=" + Compcode + "&ReportName=ReqACC&Option=0&RepType=6";
            }

            window.open(url, MatType, 'width=1000,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

        }
        function lblStyleDelDate(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<label id='LblStyle-" + options.rowId + "' >" + rowObject.StyleNo + "</label>"
            CtrlString += "<br/><br/> <label id='Lbldeliverydate-" + options.rowId + "' >" + rowObject.Deliverydate + "</label>"
            return CtrlString;
        }
        function lblPONoDateWithFab(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<a href='javascript:void(0);' onclick='OpenOrderRep(" + options.rowId + ");'  id='AnchorPO_No-" + options.rowId + "' >";
            CtrlString += "" + rowObject.PO_No + "</a></u><br/><br/>"
            CtrlString += "<label id='LblPo_date-" + options.rowId + "' >" + rowObject.Po_date + "</label><br/><br/>"
            CtrlString += "<label id='LblWithFab-" + options.rowId + "' >" + rowObject.ProcessWF + "</label>"
            return CtrlString;
        }
        function lblPrintColour(cellvalue, options, rowObject) {
            var CtrlString = "";
            if (rowObject.Print != "")
                CtrlString = "<label id='LblPrint-" + options.rowId + "' >" + rowObject.Print + "</label> <br/><br/> "
            CtrlString += "<label id='LblCOLOR-" + options.rowId + "' >" + rowObject.COLOR + "</label>"
            return CtrlString;
        }
        function lblProcessWidthRate(cellvalue, options, rowObject) {
            var CtrlString = "";
            if (options.rowId != "") {
                CtrlString = "<label id='LblProcess-" + options.rowId + "' >" + rowObject.Process + "</label><br/>"
                CtrlString += "<label id='LblWidth-" + options.rowId + "' >" + rowObject.Width + "</label><br/>"
                CtrlString += "<label id='LblRate-" + options.rowId + "' >" + rowObject.Rate + "</label>"
            }
            else {
                CtrlString = "<br/><label id='LblProcess-" + options.rowId + "' >Total:</label><br/><br/>"
            }
            return CtrlString;
        }
        var SumOrderQty = 0, SumReOrderQty = 0;
        function lblOrderReprocess(cellvalue, options, rowObject) {


            var CtrlString = "";
            if (options.rowId != "") {
                SumOrderQty += rowObject.ordered_qty;
                SumReOrderQty += rowObject.ReOrderQty;

                CtrlString = "<a href='javascript:void(0);' onclick='OpenReorder(" + options.rowId + ");' id='Lblordered_qty-" + options.rowId + "' >";
                CtrlString += "" + (rowObject.ordered_qty).toFixed(1) + "</a><br/><br/>"
                CtrlString += "<a href='javascript:void(0);' onclick='OpenReorder(" + options.rowId + ");'  id='LblReOrderQty-" + options.rowId + "' >";
                CtrlString += "" + (rowObject.ReOrderQty).toFixed(1) + "</a>"
            }
            else {

                CtrlString = "<br/><label id='Lblordered_qty-" + options.rowId + "' >" + SumOrderQty.toFixed(1) + "</label><br/><br/>"
                // CtrlString += "<label id='LblReOrderQty-" + options.rowId + "' >" + SumReOrderQty + "</label>"
            }
            return CtrlString;
        }
        var SumRecieved = 0, SumReRecieveQty = 0;
        function lblRecievedRe(cellvalue, options, rowObject) {
            var CtrlString = "";
            if (options.rowId != "") {
                SumRecieved += rowObject.Recieved;
                SumReRecieveQty += rowObject.ReRecieveQty;

                CtrlString = "<label id='LblRecieved-" + options.rowId + "' >" + (rowObject.Recieved).toFixed(1) + "</label><br/><br/>"
                CtrlString += "<label id='LblReRecieveQty-" + options.rowId + "' >" + (rowObject.ReRecieveQty).toFixed(1) + "</label>"
            }
            else {
                CtrlString = "<br/><label id='LblRecieved-" + options.rowId + "' >" + SumRecieved.toFixed(1) + "</label><br/><br/>"
                //   CtrlString += "<label id='LblReRecieveQty-" + options.rowId + "' >" + SumReRecieveQty + "</label>"
            }

            return CtrlString;
        }
        var SumBalance = 0, SumReject = 0;
        function lblBal_BalPer(cellvalue, options, rowObject) {
            var CtrlString = "";
            if (options.rowId != "") {
                SumBalance += rowObject.Balance;
                SumReject += rowObject.Reject;

                CtrlString = "<label id='LblBalance-" + options.rowId + "' >" + rowObject.Balance.toFixed(1) + "(" + rowObject.BalancePer + "%)</label><br/><br/>"
                CtrlString += "<label id='LblReject-" + options.rowId + "' >" + rowObject.Reject.toFixed(1) + "</label>"
            }
            else {
                CtrlString = "<br/><label id='LblBalance-" + options.rowId + "' >" + SumBalance.toFixed(1) + "</label><br/><br/>"
                // CtrlString += "<label id='LblReject-" + options.rowId + "' >" + SumReject + "</label>"
            }
            return CtrlString;
        }
        var SumCalGreyIssue = 0;
        function lblGreyIntDate(cellvalue, options, rowObject) {
            var CtrlString = "";

            if (options.rowId != "") {
                SumCalGreyIssue += rowObject.CalGreyIssue;
                CtrlString = "<a href='javascript:void(0);' onclick='OpenReorder(" + options.rowId + ");' id='LblCalGreyIssue-" + options.rowId + "' >";
                CtrlString += "" + (rowObject.CalGreyIssue).toFixed(1) + "</a><br/>"

                CtrlString += "<label id='LblGrayIssueDt-" + options.rowId + "' style='text-align:right'>" + rowObject.GrayIssueDt + "</label><br/>"
                CtrlString += "<label id='Lblshrink_per-" + options.rowId + "' style='text-align:right'>" + rowObject.shrink_per + "</label>%<br/>"
                CtrlString += "<label id='LblNet-" + options.rowId + "' style='text-align:right'></label>"//" + rowObject.Net.toFixed(1) + "
            }
            else {

                CtrlString = "<br/><label id='LblCalGreyIssue-" + options.rowId + "' style='text-align:right' >" + SumCalGreyIssue.toFixed(1) + "</label><br/><br/>"
            }
            return CtrlString;
        }
        function lblSDatePI(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<label id='LblSDatePI-" + options.rowId + "'>" + rowObject.Deliverydate + "</label><br/><br/>"
            CtrlString += "<label id='LblSDatePI2-" + options.rowId + "'>" + rowObject.NuDel_Date + "</label>"
            return CtrlString;
        }
        function lblRevisedSDate(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<label id='LblRevisedSDate1-" + options.rowId + "'>" + rowObject.Rev_Del_Date + "</label><br/><br/>"
            CtrlString += "<label id='LblRevisedSDate2-" + options.rowId + "'>" + rowObject.Rev_NuDel_Date + "</label>"
            return CtrlString;
        }
        function lblRemark(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<label id='LblRemarkPO-" + options.rowId + "'>" + rowObject.POdateRevisionRemarks + "</label><br/><br/>"
            CtrlString += "<label id='LblRemarkSpcl-" + options.rowId + "'>" + rowObject.SpclRemark + "</label>"
            return CtrlString;
        }
        function lblFabFlowTbl(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<div id='LblRemarkPO-" + options.rowId + "'>" + rowObject.FabFlowTbl + "</div><br/><br/>"
            return CtrlString;
        }
        function OpenOrderRep(CurrRow) {

            var Req_NO = $('#TblGrid').jqGrid('getCell', CurrRow, 'Req_NO');
            var MatType = $('#TblGrid').jqGrid('getCell', CurrRow, 'MatType');
            var CompCode = $('#TblGrid').jqGrid('getCell', CurrRow, 'CompCode');
            var PO_No = $('#TblGrid').jqGrid('getCell', CurrRow, 'PO_No');

            var url = "";
            url = "/Reports/PrintReport.aspx?ChallanNo=" + PO_No + "&MatType=F&Compcode=" + CompCode + "&ReportName=PO_Fab&Option=1&RepType=6&ReportType=Record%20Copy&PreviewType=1&POType=BO";
            window.open(url, "Order" + MatType, 'width=1000,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenReorder(CurrRow) {

            var Req_NO = $('#TblGrid').jqGrid('getCell', CurrRow, 'Req_NO');
            var MatType = $('#TblGrid').jqGrid('getCell', CurrRow, 'MatType');
            var CompCode = $('#TblGrid').jqGrid('getCell', CurrRow, 'CompCode');
            var PO_No = $('#TblGrid').jqGrid('getCell', CurrRow, 'PO_No');
            var FabID = $('#TblGrid').jqGrid('getCell', CurrRow, 'FabID');
            var cid = $('#TblGrid').jqGrid('getCell', CurrRow, 'cid');
            var pid = $('#TblGrid').jqGrid('getCell', CurrRow, 'pid');
            var Qid = $('#TblGrid').jqGrid('getCell', CurrRow, 'Qid');
            var Key_Number = $('#TblGrid').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#TblGrid').jqGrid('getCell', CurrRow, 'Process');
            var StyleNo = $('#TblGrid').jqGrid('getCell', CurrRow, 'StyleNo');
            var ordered_qty = $('#TblGrid').jqGrid('getCell', CurrRow, 'ordered_qty');

            var url = "";
            url = "../TandAapproval/PO_Details.aspx?PoNo=" + PO_No + "&MatId=" + FabID + " &Colorid=" + cid + "&Print=" + pid + "&QualityId=" + Qid +
                "&Key_Number=" + Key_Number + "&CompCode=" + CompCode + "&Type=4&StyleNo=" + StyleNo + " &MatType=F&Process=" + Process + "&OrdQty=" + ordered_qty + "";

            window.open(url, "Reorder" + MatType, 'width=1000,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenAccessoryPODetail(CurrRow) {


            var Req_NO = $('#TblGrid').jqGrid('getCell', CurrRow, 'Req_NO');
            var MatType = $('#TblGrid').jqGrid('getCell', CurrRow, 'MatType');
            var CompCode = $('#TblGrid').jqGrid('getCell', CurrRow, 'Compcode');
            var PO_No = $('#TblGrid').jqGrid('getCell', CurrRow, 'Po_no');
            var FabID = $('#TblGrid').jqGrid('getCell', CurrRow, 'FabID');
            var cid = $('#TblGrid').jqGrid('getCell', CurrRow, 'cid');
            var pid = $('#TblGrid').jqGrid('getCell', CurrRow, 'pid');
            var Qid = $('#TblGrid').jqGrid('getCell', CurrRow, 'Qid');
            var Key_Number = $('#TblGrid').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#TblGrid').jqGrid('getCell', CurrRow, 'Process');
            var StyleNo = $('#TblGrid').jqGrid('getCell', CurrRow, 'StyleNo');
            var ordered_qty = $('#TblGrid').jqGrid('getCell', CurrRow, 'ordered_qty');

            var url = "";
            url = "/Reports/ReportGetData.aspx?ChallanNo=" + PO_No + "&Compcode=" + CompCode + "&PrintCopy=Record Copy &PrintMode=L&ReportName=PO_Acc&RepType=F&PreviewType=1&POType=BO";

            window.open(url, "AccPO" + MatType, 'width=1000,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }

    </script>

</head>
<body>
    <form name="form1" id="form1">
        <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
        <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
        <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />

        <input type="hidden" id="HKey_Number" value="" />
        <input type="hidden" id="HMatID" value="" />
        <input type="hidden" id="HColorId" value="" />
        <input type="hidden" id="HSizeID" value="" />
        <input type="hidden" id="HAccType" value="" />
        <input type="hidden" id="HStyle_Fab_ID" value="" />
        <input type="hidden" id="HStyleID" value="" />
        <input type="hidden" id="HMattype" value="F" />

        <input type="hidden" id="HUnits" value="" />
        <input type="hidden" id="HProcess" value="" />
        <input type="hidden" id="HPoNo" value="" />
        <input type="hidden" id="HGrey" value="" />
        <input type="hidden" id="HHoldJson" value="" />


        <table>
            <tr>
                <td colspan="3" style="font-family: Calibri; font-weight: 700; font-size: large; color: black; font-weight: bold; text-align: center">
                    <label id="LblMainHeading">FABRIC PO-STATUS REPORT</label>
                </td>

            </tr>

            <tr>
                <td colspan="2" style="font-family: Calibri; font-weight: 700; font-size: smaller; color: Gray;">Style No:-
                   
                    <label id="LblStyleNo"></label>
                    |
                    Key Number:-
                   
                    <label id="LblKey_Number"></label>
                </td>
                <td align="right">
                    <img src="/images/printerImage.jpg" id="ImgPrint" style="width: 25px; height: 25px" title="Print Report" onclick="printpage('DvPrint')" />
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <table id="TblGrid"></table>
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <div id="DvDetail" style="width: 400px"></div>
                </td>
            </tr>
        </table>
        <div id="DvPrint" style="display: none">
            <table id="TblHTML" border="1" cellpadding="3" style='width: 100%; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'></table>
        </div>

    </form>
</body>
</html>
