<%@ Page Language="C#" AutoEventWireup="true" Inherits="Purchase_Entry_RequsitionDetail_Fab_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>


    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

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
        var URL = "DefaultPopup.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;

        $(document).ready(function () {


            var Buyer = getUrlParameter('Buyer');
            var FabID = getUrlParameter('FabID');
            var PrintID = getUrlParameter('PrintID');
            var ColorID = getUrlParameter('ColorID');
            var QualityID = getUrlParameter('QualityID');
            var Style = getUrlParameter('Style');
            var Process = getUrlParameter('Process');
            var Key_Number = getUrlParameter('Key_Number');
            var Item = getUrlParameter('Item');
            GetDataForGrid(Buyer, FabID, PrintID, ColorID, QualityID, Style, Process, Key_Number, Item);

            $('#BtnUpdate_Popup').click(function () {
                SaveMainGridData();
            });

        });
        function getUrlParameter(name) {
            name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
            var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
            var results = regex.exec(location.search);
            return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
        };
        function SaveMainGridData() {

            // var GridMaindata = GetMainGridJsonData();
            var idDetails = jQuery("#TblFabricRatePopup").getDataIDs();


            var Key_Numbers = '', ItemNames = '', Colors = '', Prints = '', QualityS = '', Consumptions = '', PrintReq = '', ColorReq = '', ReqNos = '';

            var CountData = 0;
            if (idDetails.length > 0) {

                for (var j = 0; j < idDetails.length; j++) {
                    var CurRow = idDetails[j];

                    if ($('#ChkSelect-' + CurRow).prop('checked')) {
                        CountData += 1;
                        var Quality = $('#DDLQuality-' + CurRow).find('option:selected').val();
                        var Fabric = $('#DDLFabric-' + CurRow).find('option:selected').val();
                        var Print = $('#DDLPrint-' + CurRow).find('option:selected').val();


                        Key_Numbers += $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Key_Number'); +',';
                        ItemNames += Fabric + ',';
                        Colors += $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'colorID'); +',';
                        Prints += Print + ',';
                        QualityS += Quality + ',';
                        Consumptions += $('#TxtConsumption-' + CurRow).val() + ',';
                        PrintReq += $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'PrintReq'); +',';
                        ColorReq += $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'ColorReq'); +',';

                        ReqNos += $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Req_no'); +',';
                    }
                }
            }
            if (CountData == 0) {
                alert('No Record To save !');
                return;
            }

            var UserProfile = $('#HUserProfile').val();
            var Compcode = $('#HCompcode').val();
            var LoginName = $('#HLoginName').val();
            var UID = $('#HUID').val();

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{Key_Numbers:" + JSON.stringify(Key_Numbers) +
                        ",ItemNames:" + JSON.stringify(ItemNames) +
                        ",Colors:" + JSON.stringify(Colors) +
                        ",Prints:" + JSON.stringify(Prints) +
                        ",Quality:" + JSON.stringify(Quality) +
                        ",Consumptions:" + JSON.stringify(Consumptions) +
                        ",PrintReq:" + JSON.stringify(PrintReq) +
                        ",ColorReq:" + JSON.stringify(ColorReq) +
                        ",ReqNos:" + JSON.stringify(ReqNos) +

                     "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    alert('Record Updated Successfully !');
                    return;
                },
                error: function (textStatus, errorThrown) {
                    alert('Something going wrong  !');
                }

            });
        }
        function GetMainGridJsonData() {
            var GridJdata = new Array();
            var idDetails = jQuery("#TblFabricRatePopup").getDataIDs();

            if (idDetails.length > 0) {
                var Countarr = 0;
                for (var j = 0; j < idDetails.length; j++) {

                    var CurRow = idDetails[j];

                    if ($('#ChkSelect-' + CurRow).prop('checked')) {

                        GridJdata[Countarr] = {

                            "CompCode": $('#TblFabricRate').jqGrid('getCell', CurRow, 'CompCode')
                            , "Key_Number": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Key_Number')
                            , "PO_nO": $('#TblFabricRate').jqGrid('getCell', CurRow, 'PO_nO')
                            , "Po_Date": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Po_Date')
                            , "processwf": $('#TblFabricRate').jqGrid('getCell', CurRow, 'processwf')
                            , "process": $('#TblFabricRate').jqGrid('getCell', CurRow, 'process')
                            , "Punitid": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Punitid')
                            , "StyleID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'StyleID')
                            , "BuyerID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'BuyerID')
                            , "QualityID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'QualityID')
                            , "ColorID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'ColorID')
                            , "PrintID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'PrintID')
                            , "ItemID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'ItemID')
                            , "Remark2": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Remark2')
                            , "remarks": $('#TxtShrink_remarks-' + CurRow).val()
                            , "ItemRemark": $('#AItemRemark-' + CurRow).val()
                            , "PORemarks": $('#APORemark-' + CurRow).val()
                            , "ItemWiseComment": $('#TxtItemWiseComment-' + CurRow).val()
                            , "RevSup_EndDate": $('#TxtRevSup_EndDate-' + CurRow).val()
                            , "RevStartDt": $('#TxtRevStartDt-' + CurRow).val()
                            , "ClosePO": $('#dd_ClosePO-' + CurRow).find('option:selected').val()
                            , "RateCheck": $('#dd_RateCheck-' + CurRow).find('option:selected').val()
                            , "Rate": $('#TxtRate-' + CurRow).val()
                            , "LockFOCRate": ($('#ChkLockFOCRate-' + CurRow).prop('checked') == true ? 1 : 0)
                            , "Balance_Qty": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Balance_Qty')
                            , "Shrinkage": $('#TxtShrinkage-' + CurRow).val()
                            , "Shrink_remarks": $('#TxtShrink_remarks-' + CurRow).val()


                        }
                        Countarr += 1;
                    }
                }
            }
            return GridJdata;
        }
        function GetDataForGrid(Buyer, FabID, PrintID, ColorID, QualityID, Style, Process, Key_Number, Item) {

            var UserProfile = $('#HUserProfile').val();
            var Compcode = $('#HCompcode').val();
            var LoginName = $('#HLoginName').val();
            var UID = $('#HUID').val();
            //var Import = getUrlParameter("import");


            //var All = ($('#ChkAll').prop('checked') == true ? "Y" : "N");
            //var PoNo = $('#TxtPONo').val();
            //var Merchant = $('#TxtMerchant').val();
            //var Buyer = $('#TxtBuyer').val();
            //var PINo = $('#TxtPINo').val();
            //var Vendor = $('#TxtVendor').val();
            //var Style = $('#TxtStyle').val();


            var JsonData = {
                compcode: Compcode, UID: UID, Buyer: Buyer, Style: Style, Process: Process, Key_Number: Key_Number, FabID: FabID, PrintID: PrintID, ColorID: ColorID, QualityID: QualityID

            };

            $.ajax({
                type: "POST",
                url: URL + "/BindGrid",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    BindFabGridBYJSON(GRdData);
                }
            });

        }
        function BindFabGridBYJSON(GRdData) {

            var WinWidth = $(window).width() - 50;
            WinWidth = 1200;

            $('#TblFabricRatePopup').jqGrid('GridUnload');
            $("#TblFabricRatePopup").jqGrid({
                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                colNames: ['', 'Buyer', 'Req No.', 'Req Date', 'Fabric', 'Print', 'Color', 'Quality', 'Process', 'Consumption', 'Req. Qty', 'UOM', 'RIH Date', '', '', '', '', '', '', '', '',''],

                colModel: [
                            { name: 'Select', index: 'Select', align: 'Left', width: 30, formatter: ChkSelect },
                            { name: 'buyer', index: 'buyer', align: 'Left', width: 80 },

                            { name: 'Req_no', index: 'Req_no', align: 'Left', width: 80 },
                            { name: 'Req_date', index: 'Req_date', align: 'Left', width: 80 },
                            { name: 'fabric', index: 'fabric', align: 'Left', width: 100, formatter: DDLFabric },
                            { name: 'Print', index: 'Print', align: 'Left', width: 100, formatter: DDLPrint },
                            { name: 'color', index: 'color', align: 'Left', width: 100 },
                            { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 100, formatter: DDLQuality },
                            { name: 'Process', index: 'Process', align: 'Left', width: 80 },
                            { name: 'Consumption', index: 'Consumption', align: 'right', width: 80, formatter: TxtConsumption },
                            { name: 'ReqQty', index: 'ReqQty', align: 'right', width: 80 },
                            { name: 'UOM', index: 'UOM', align: 'Left', width: 80 },
                            { name: 'RIH', index: 'RIH', align: 'Left', width: 80 },

                            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 0, hidden: true },
                            { name: 'PrintReq', index: 'PrintReq', align: 'Left', width: 0, hidden: true },
                            { name: 'ColorReq', index: 'ColorReq', align: 'Left', width: 0, hidden: true },

                            { name: 'FabricID', index: 'FabricID', align: 'Left', width: 0, hidden: true },
                            { name: 'PrintID', index: 'PrintID', align: 'Left', width: 0, hidden: true },
                            { name: 'colorID', index: 'colorID', align: 'Left', width: 0, hidden: true },
                            { name: 'qualityID', index: 'qualityID', align: 'Left', width: 0, hidden: true },
                            { name: 'StyleID', index: 'StyleID', align: 'Left', width: 0, hidden: true },
                            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 0, hidden: true }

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
                rownumbers: false,
                footerrow: false,
                cmTemplate: { sortable: false },
                loadComplete: function () {
                    BindFabric();
                    BindPrint();

                    var GridJdata = new Array();
                    var idDetails = jQuery("#TblFabricRatePopup").getDataIDs();

                    for (var j = 0; j < idDetails.length; j++) {
                        var CurRow = idDetails[j];
                        var FabricID = $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'FabricID');
                        var PrintID = $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'PrintID');
                        var qualityID = $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'qualityID');
                        var STYLENO = $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'STYLENO');

                        $('#DDLFabric-' + CurRow).val(FabricID).find('option:selected');
                        $('#DDLPrint-' + CurRow).val(PrintID).find('option:selected');
                        BindQuality(FabricID, qualityID);

                        $('#LblStyle').text(STYLENO);
                    }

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
        function ChkSelect(cellvalue, options, rowObject) {
            return '<input type="checkbox" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
        }
        function DDLFabric(cellvalue, options, rowObject) {

            var Str = '<select  id="DDLFabric-' + options.rowId + '" class="Cfabric" onchange="FabricChange(' + options.rowId + ');" style="width:98%">';
            Str += '</select>';
            return Str;
        }
        function DDLPrint(cellvalue, options, rowObject) {

            var Str = '<select  id="DDLPrint-' + options.rowId + '" class="CPrint" style="width:98%">';
            Str += '</select>';
            return Str;
        }
        function DDLQuality(cellvalue, options, rowObject) {

            var Str = '<select  id="DDLQuality-' + options.rowId + '" class="CQuality" style="width:98%">';
            Str += '</select>';
            return Str;
        }
        function TxtConsumption(cellvalue, options, rowObject) {

            var Str = '<input type="text"  id="TxtConsumption-' + options.rowId + '"  style="width:98%;text-align:right" value="' + rowObject.Consumption + '" onkeypress="return restrictInput(this, event,  integerOnly,3);" />';
            return Str;
        }
        function FabricChange(CurrRow) {
            var Fabric = $('#DDLFabric-' + CurrRow).find('option:selected').val();
            BindQuality(Fabric);
        }
        function Sup_StartDateRev(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<label id='lblSup_StartDate-" + options.rowId + "'>" + rowObject.Sup_StartDate + "</label>";
            CtrlString += "<br/><input type='text' id='TxtRevStartDt-" + options.rowId + "' class='RevStartDt'";
            CtrlString += " style=width:95% value='" + rowObject.Rev_StartDate + "'></input>";
            return CtrlString;
        }
        function BindFabric() {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindFabric",

                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                async: false,
                success: function (response) {
                    $('.Cfabric').html('');

                    $('.Cfabric').append($("<option></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        $('.Cfabric').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function BindPrint() {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPrint",

                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                async: false,
                success: function (response) {
                    $('.CPrint').html('');

                    $('.CPrint').append($("<option></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        $('.CPrint').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function BindQuality(Fabric, qualityID) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindQuality",

                contentType: "application/json; charset=utf-8",
                data: { Fabric: JSON.stringify(Fabric) },
                dataType: "json",
                async: false,
                success: function (response) {

                    $('.CQuality').html('');
                    $('.CQuality').append($("<option></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        if (qualityID == this.DataId) {
                            $('.CQuality').append($("<option selected='selected'></option>").attr("value", this.DataId).text(this.DataValue));
                        }
                        else {
                            $('.CQuality').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                        }
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            // if (character == '.')
            //  return false;

            // if user pressed esc... remove focus from field...
            if (code == 27) { this.blur(); return false; }

            //var count = (myfield.value.toString().match(/./g) || []).length;
            //if (count > 1 && character == '.')
            //    return false;

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
                if (character.match(restrictionType)) {
                    if (checkdot == "checkdot") {
                        return !isNaN(myfield.value.toString() + character);
                    } else {
                        return true;
                    }
                } else {
                    return false;
                }
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
        <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
        <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />
        <input type="hidden" id="HUID" value="<%=Session["UID"] %>" />
        <input type="hidden" id="HRetId" value="0" />

        <div class="container" style="width: 1230px">
            <br />
            <table class="table-responsive">
                <tr>
                    <td colspan="12">
                        <label id="LblMainHeading" style="font-size: 18px; font-weight: bold">Update Requisition</label>
                    </td>
                </tr>

                <tr>
                    <td colspan="12">

                        <div id="dvDetailPopup">
                            <table>
                                <tr>
                                    <td colspan="6" style="font-weight:bold">
                                         Style: <label id="LblStyle"></label>
                                    </td>
                                    <td colspan="6" align="right">
                                        <input type="button" id="BtnUpdate_Popup" value="Update" class="btnNew" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="12">
                                        <table id="TblFabricRatePopup"></table>

                                    </td>
                                </tr>
                            </table>

                        </div>
                    </td>

                </tr>

            </table>

        </div>
    </form>
</body>
</html>
