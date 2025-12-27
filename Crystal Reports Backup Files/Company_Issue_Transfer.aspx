<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_Company_Issue_Transfer" CodeFile="Company_Issue_Transfer.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <style>
        .lblAvgupdation {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 8px;
            text-align: left;
        }

        .txtOp {
            border: 1px solid Grey;
            text-align: right;
            width: 104px;
        }

        .ButtonNormal {
            background: #3498db;
            border-radius: 3px;
            font-family: Arial;
            color: #ffffff;
            font-size: 12px;
            padding: 2px 5px 2px 9px;
            text-decoration: none;
            width: 61px;
            height: 31px;
        }
    </style>
    <script>

        var URL = "Company_Issue_Transfer.aspx"
        var URL_API = "";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;


        $(document).ready(function () {
            $("#btnSave").click(function () {
                SaveData()
            })
        });

        function OnloadJs(FromDate, ToDate, GroupBy, Party, Fabric, Quality, Process, CompCode, WithZero, PO_No, SortPONo, Key_Number, PartyName, Knits_Flag) {
            $("#lblPartyName").text(PartyName);
            $("#hdpartyID").val(Party);
            $("#hdKnits_Flag").val(Knits_Flag);

            BindData(FromDate, ToDate, GroupBy, Party, Fabric, Quality, Process, CompCode, WithZero, PO_No, SortPONo, "", Knits_Flag);
        }

        function SaveData() {
            var QtyClass = GetGridData()
            var PartyID = $("#hdpartyID").val();
            var Knits_Flag = $("#hdKnits_Flag").val();

            $.ajax({
                type: 'POST',
                url: URL + "/SaveData",
                data: "{QtyClass:" + JSON.stringify(QtyClass) + ",PartyID:" + JSON.stringify(PartyID) + ",Knits_Flag:" + JSON.stringify(Knits_Flag) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (r) {
                    var ret = r.d
                    if (ret != "0") {
                        if (ret == "88") {
                            alert("Session Expired.... !")
                            return;
                        } else {
                            alert("Save Success Fullly! " + ret)
                            window.location.reload();
                        }

                    } else {
                        alert("Error...")
                    }
                }
            });
        }

        function GetGridData() {

            var GridJdata = new Array();
            var idDetails = jQuery("#DVGrid").getDataIDs();
            var Arrindex = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var Qty = $("#txtQty-" + CurrRow).val() == "" ? "0" : $("#txtQty-" + CurrRow).val()

                if (Qty > 0) {
                    GridJdata[Arrindex] = {
                        "Vendor": $('#DVGrid').jqGrid('getCell', CurrRow, 'Vendor')
                        , "FabricId": $('#DVGrid').jqGrid('getCell', CurrRow, 'FabricId')
                        , "QualityId": $('#DVGrid').jqGrid('getCell', CurrRow, 'QualityId')
                        , "UnitId": $('#DVGrid').jqGrid('getCell', CurrRow, 'UnitId')
                        , "Process": $('#DVGrid').jqGrid('getCell', CurrRow, 'Process')
                        , "Rate": $('#DVGrid').jqGrid('getCell', CurrRow, 'Rate')
                        , "Width": $("#txtWidth-" + CurrRow).val()
                        , "Qty": Qty
                    }
                    Arrindex += 1;
                }
            }

            return GridJdata;
        }

        function GetParameter(FromDate, ToDate, GroupBy, Party, Fabric, Quality, Process, CompCode, WithZero, PO_No, SortPONo, Key_Number) {
            var GridJdata = new Array();

            GridJdata[0] = {
                "FromDate": FromDate
                    , "ToDate": ToDate
                    , "GroupBy": GroupBy
                    , "Party": Party
                    , "Fabric": Fabric
                    , "Quality": Quality
                    , "Process": Process
                    , "CompCode": CompCode
                    , "Type": 0
                    , "WithZero": WithZero
                    , "PO_No": PO_No
                    , "SortPONo": SortPONo
                    , "Key_Number": Key_Number
            }

            return GridJdata;
        }

        function BindData(FromDate, ToDate, GroupBy, Party, Fabric, Quality, Process, CompCode, WithZero, PO_No, SortPONo, Key_Number, Knits_Flag) {

            var Fabric_Yarn_Ledger = GetParameter(FromDate, ToDate, GroupBy, Party, Fabric, Quality, Process, CompCode, WithZero, PO_No, SortPONo, Key_Number);

            $('#DVGrid').jqGrid('GridUnload')
            $("#DVGrid").jqGrid({
                url: URL + "/BindReportGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { modal: JSON.stringify(Fabric_Yarn_Ledger), Knits_Flag: Knits_Flag },
                colNames: ['Item', ' Opening Bal ', 'Issued', 'Received', 'Shrink Qty.', 'Closing Bal', 'UOM', 'Rate', 'Width', 'Qty', '', '', '', '', ''],
                colModel: [
                            { name: 'ItemDesc', index: 'ItemDesc', align: 'left', width: 250, },
                            {
                                name: 'OPQty', index: 'OPQty', align: 'right', width: 60, formatter: 'number', formatter: {
                                    number: { decimalSeparator: ".", thousandsSeparator: " ", decimalPlaces: 3, defaultValue: '0.000' }
                                }
                            },
                            {
                                name: 'IssuedQty', index: 'IssuedQty', align: 'right', width: 60, formatter: 'number', formatoptions: {
                                    number: { decimalSeparator: ".", decimalPlaces: 3, defaultValue: '0.000' }
                                }
                            },
                            {
                                name: 'RecQty', index: 'RecQty', align: 'right', width: 50, formatter: 'number', formatoptions: {
                                    number: { decimalSeparator: ".", decimalPlaces: 3, defaultValue: '0.000' }
                                }
                            },
                            {
                                name: 'Shrink_Qty', index: 'Shrink_Qty', align: 'right', width: 60, formatter: 'number', formatoptions: {
                                    number: { decimalSeparator: ".", decimalPlaces: 3, defaultValue: '0.000' }
                                }
                            },
                            {
                                name: 'BalQty', index: 'BalQty', align: 'right', width: 50, formatter: 'number', formatoptions: {
                                    number: { decimalSeparator: ".", decimalPlaces: 3, defaultValue: '0.000' }
                                }
                            },
                            { name: 'UNITS', index: 'UNITS', align: 'Left', width: 50 },
                            {
                                name: 'Rate', index: 'Rate', align: 'right', width: 50, formatter: 'number', formatoptions: {
                                    number: { decimalSeparator: ".", decimalPlaces: 3, defaultValue: '0.000' }
                                }
                            },
                            { name: 'Width', index: 'Width', align: 'right', width: 50, formatter: txtWidth },
                            { name: 'TransferQty', index: 'TransferQty', align: 'right', width: 50, formatter: TransferQty },

                            { name: 'Vendor', index: 'Amount', align: 'right', width: 50, hidden: true },
                            { name: 'FabricId', index: 'FabricId', align: 'right', width: 50, hidden: true },
                            { name: 'QualityId', index: 'QualityId', align: 'right', width: 50, hidden: true },
                            { name: 'UnitId', index: 'UnitId', align: 'right', width: 50, hidden: true },
                              { name: 'Process', index: 'Process', align: 'right', width: 50, hidden: true }
                ],
                height: 400,
                width: 800,
                rowNum: 400,
                pager: '#Pagging',
                viewrecords: true,
                gridview: true,
                emptyrecords: 'Record Not Found',
                shrinkToFit: false,
                cmTemplate: { sortable: false },
                loadComplete: function () {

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
            })

        }
        function txtWidth(cellvalue, options, rowObject) {
            return '<input type="text" onkeypress="return restrictInput(this, event);" style="width:40px"  class="txtOp"  value="" id="txtWidth-' + options.rowId + '" />';
        }
        function TransferQty(cellvalue, options, rowObject) {
            return '<input type="text" onkeypress="return restrictInput(this, event);" style="width:40px" onkeyup="CheckQty(' + options.rowId + ')" class="txtOp"  value="0" id="txtQty-' + options.rowId + '" />';
        }
        function CheckQty(rowId) {
            var BalQty = $('#DVGrid').jqGrid('getCell', rowId, 'BalQty')
            var Qty = $("#txtQty-" + rowId).val();

            if (parseFloat(BalQty) < parseFloat(Qty)) {
                alert("Transfer qty can't greater than balnace qty");
                $("#txtQty-" + rowId).val("0");
            }

        }

        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            // if user pressed esc... remove focus from field...
            if (code == 27) { this.blur(); return false; }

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
        <div>
            <div align="center">
                <table>
                    <tr>
                        <td>
                            <label style="font-size: 16px" id="lblPartyName"></label>
                            <input id="hdpartyID" type="hidden" />

                            <input id="hdKnits_Flag" type="hidden" />
                        </td>
                    </tr>
                    <tr>

                        <td colspan="3" style="float: right">
                            <input type="button" id="btnSave" class="ButtonNormal" value="Save" /></td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <table id="DVGrid">
                            </table>
                            <div id="Pagging"></div>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </form>
</body>
</html>
