<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Popup_FabricAcc_Req_StatusReportNew" Codebehind="FabricAcc_Req_StatusReport.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Requistion Status Report</title>
    <script src="../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = "FabricAcc_Req_StatusReport.aspx";
        var MainJsonData;
        $(document).ready(function () {



            //  $('#myFrame').on('load', function () {
            //setTimeout(function () {
            //    var objFra = document.getElementById('myFrame');
            //    objFra.contentWindow.focus();
            //    objFra.contentWindow.print();
            //}, 500);

            // });

            $(document).ajaxStart(function () {
                $("#wait").css("display", "block");
            });
            $(document).ajaxComplete(function () {
                $("#wait").css("display", "none");
            });
            $(window).resize(function () {                
                BindGridBYJSON(MainJsonData);
            });
            _BindGrid();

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

            var MatType = getUrlParameter('Type');
            var Key_Number = getUrlParameter('Key_Number');
            var MatId = getUrlParameter('MatId');
            Colorid = getUrlParameter('Colorid');
            PrintType = getUrlParameter('Print');
            QualitySize = getUrlParameter('Quality');


            if (MatType == "A") {
                PrintType = getUrlParameter('AccType');
                QualitySize = getUrlParameter('Size');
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


            var JsonData = {
                Key_Number: Key_Number, MatType: MatType, MatID: MatId, PrintType: PrintType, QualitySize: QualitySize, Colour: Colorid,
                Process: Process, Import: Import, Style_Fab_ID: Style_Fab_ID, StyleID: StyleID, Compcode: Compcode
            };

            $.ajax({
                type: "POST",
                url: URL + "/BindGrid",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    MainJsonData = GRdData;
                    CreateTable(GRdData);
                    BindGridBYJSON(GRdData);
                }
            });

        }
        function BindGridBYJSON(GRdData) {
            var WinWidth = $(window).width()-50;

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
                colNames: ['Req. No.', 'Req Date', 'Buyer', 'Style', 'Item', 'Process', 'Req. Qty', 'Unit', 'PO Qty', 'PO No.'
                    , 'PO Date', 'Status', 'Authorized By', '', '', ''],
                colModel: [
                            { name: 'Req_NOData', index: 'Req_NOData', align: 'Left', width: 100, formatter: AnchorReqNo },
                            { name: 'Req_date', index: 'Req_date', align: 'Left', width: 85, },
                            { name: 'Buyer', index: 'Buyer', align: 'Left', width: 80, },
                            { name: 'Style', index: 'Style', align: 'Left', width: 80, },
                            { name: 'MaterialName', index: 'MaterialName', align: 'Left', width: 200, },
                            { name: 'Process', index: 'Process', align: 'Left', width: 80, },
                            { name: 'Req_Qty', index: 'Req_Qty', align: 'right', width: 80, },
                            { name: 'Units', index: 'Units', align: 'Left', width: 50, },
                            { name: 'Po_Qty', index: 'Po_Qty', align: 'right', width: 80, },
                            { name: 'PO_NO', index: 'PO_NO', align: 'Left', width: 80, },
                            { name: 'PO_Date', index: 'PO_Date', align: 'Left', width: 85, },
                            { name: 'Status', index: 'Status', align: 'Left', width: 80, },
                            { name: 'AuthorizedBy', index: 'AuthorizedBy', align: 'Left', width: 100, },
                            { name: 'MatType', index: 'MatType', align: 'Left', hidden: true, },
                            { name: 'Req_NO', index: 'Req_NO', align: 'Left', hidden: true, },
                            { name: 'Compcode', index: 'Compcode', align: 'Left', hidden: true, },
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
                footerrow: false,
                cmTemplate: { sortable: false },
                loadComplete: function () {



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
        }
        function getUrlParameter(name) {
            name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
            var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
            var results = regex.exec(location.search);
            return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
        };
        function CreateTable(GRdData) {
            $('#TblHTML').html('');
            var trHTML = '';
            var MatType = getUrlParameter('Type');
            trHTML += '<tr>';
            if (MatType=="F")
                trHTML += '<th colspan="13" style="border-left:none;border-right:none;border-top:none;border-bottom:none"><h2> Fabric Requisition Status Report</h2></th>';
            else
                trHTML += '<th colspan="13" style="border-left:none;border-right:none;border-top:none;border-bottom:none"><h2> Accessory Requisition Status Report</h2></th>';
            trHTML += '</tr>';

            trHTML += '<tr>';

            trHTML += '<th>Req. No.</th>';
            trHTML += '<th>Req. Date</th>';
            trHTML += '<th>Buyer</th>';
            trHTML += '<th>Style</th>';
            trHTML += '<th>Item</th>';
            trHTML += '<th>Process</th>';
            trHTML += '<th>Req. Qty</th>';
            trHTML += '<th>Unit</th>';
            trHTML += '<th>Po Qty</th>';
            trHTML += '<th>Po No</th>';
            trHTML += '<th>Po Date</th>';
            trHTML += '<th>Status</th>';
            trHTML += '<th>Authorized By</th>';
            trHTML += '</tr>';

            var AllStyles = "";
            var AllKeyNos = "";
            $.each(GRdData, function (i, item) {
                if (AllStyles == "") {
                    AllStyles = item.Style;
                    AllKeyNos = getUrlParameter('Key_Number');;
                }

                trHTML += '<tr>';
                trHTML += '<td style="text-align:Left">' + item.Req_NO + '</td>';
                trHTML += '<td style="text-align:Left;min-width:70px;">' + item.Req_date + ' </td>';
                trHTML += '<td style="text-align:Left;min-width:70px;">' + item.Buyer + ' </td>';
                trHTML += '<td style="text-align:Left">' + item.Style + '</td>';
                trHTML += '<td style="text-align:Left">' + item.MaterialName + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Process + '</td>';
                trHTML += '<td style="text-align:right">' + item.Req_Qty + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Units + '</td>';
                trHTML += '<td style="text-align:right">' + item.Po_Qty + '</td>';
                trHTML += '<td style="text-align:Left">' + item.PO_NO + '</td>';
                trHTML += '<td style="text-align:Left;min-width:70px;">' + item.PO_Date + '</td>';
                trHTML += '<td style="text-align:Left">' + item.Status + '</td>';
                trHTML += '<td style="text-align:Left">' + item.AuthorizedBy + '</td>';
                trHTML += '</tr>';
            });

      
            $('#LblStyleNo').text(AllStyles);
            $('#LblKey_Number').text(AllKeyNos);

            $('#TblHTML').append(trHTML);
        }
        function printpage(dvData) {

            var contents = document.getElementById(dvData).innerHTML;            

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
            frameDoc.document.write('</body></html>');
            frameDoc.document.close();
            setTimeout(function () {
                window.frames["frame1"].focus();
                window.frames["frame1"].print();
                document.body.removeChild(frame1);
            }, 500);
            return false;
        }
        function AnchorReqNo(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<a href='javascript:void(0);' onclick='OpenCrystalReport(" + options.rowId + ");'>" + rowObject.Req_NO + "</a>"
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
                url = "/Reports/PrintReport.aspx?ChallanNo=" + Req_NO + "&MatType=" + MatType + "&Compcode=" + Compcode + "&ReportName=ReqAcc&Option=0&RepType=6";
            }

            window.open(url, MatType, 'width=1000,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
        <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
        <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />
        <table>
            <tr>
                <td colspan="2" style="font-family: Calibri; font-weight: 700; font-size: smaller; color: Gray; ">Style No:-
                    <label id="LblStyleNo"></label> |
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
        </table>

        <div id="DvPrint" style="display: none">
            <table id="TblHTML" border="1" cellpadding="3" style='width: 100%; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'></table>
        </div>
    </form>
</body>
</html>
