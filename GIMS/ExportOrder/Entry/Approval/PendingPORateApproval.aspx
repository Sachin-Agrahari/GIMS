<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeFile="PendingPORateApproval.aspx.cs"
    Inherits="GIMS.ExportOrder.Entry.Approval.PendingPORateApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<%--    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />--%>

    
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
        <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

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

        var URL = "PendingPORateApproval.aspx"
        var URL_API = "";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;


        $(document).ready(function () {
            $("#btnSave").click(function () {
                SaveData()
            });

            BindData();
        });

        function OnloadJs(FromDate, ToDate, GroupBy, Party, Fabric, Quality, Process, CompCode, WithZero, PO_No, SortPONo, Key_Number, PartyName, Knits_Flag) {
            $("#lblPartyName").text(PartyName);
            $("#hdpartyID").val(Party);
            $("#hdKnits_Flag").val(Knits_Flag);

            BindData();
        }

        function SaveData() {
            var PO_Pending = GetGridData()

            $.ajax({
                type: 'POST',
                url: URL + "/SaveData",
                data: "{_PO_Pending:" + JSON.stringify(PO_Pending) + "}",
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

                if ($('#ckb-' + CurrRow).is(":checked") == true) {
                    GridJdata[Arrindex] = {
                        "PO_No": $('#DVGrid').jqGrid('getCell', CurrRow, 'PO_No')
                        , "CompCode": $('#DVGrid').jqGrid('getCell', CurrRow, 'CompCode')
                        , "Acc_ID": $('#DVGrid').jqGrid('getCell', CurrRow, 'Acc_ID')
                        , "Typ_ID": $('#DVGrid').jqGrid('getCell', CurrRow, 'Typ_ID')
                        , "v_RATE_TYPE": $('#DVGrid').jqGrid('getCell', CurrRow, 'Process')
                    }
                    Arrindex += 1;
                }
            }

            return GridJdata;
        }


        function checkboxFormatter(cellvalue, options, rowObject) {
            return '<input type="checkbox" id="ckb-' + options.rowId + '"  class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
        }


        function BindData() {

            $('#DVGrid').jqGrid('GridUnload')
            $("#DVGrid").jqGrid({     
                url: URL + "/BindReportGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                colNames: ['', 'Premises', 'PO No', 'PO Date', 'Vendor', 'Accessory', 'Type', 'Sizes', 'Colour', 'UOM', 'Qty', 'Rate', 'Rate type'
                            , 'Fixed Rate', 'With Effect From', '', '', '', '', ''],
                colModel: [
                            {
                                name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false
                                 , edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }
                                 , formatter: checkboxFormatter, sortable: false, search: false
                            },
                            { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 80, search: false },
                            { name: 'PO_No', index: 'PO_No', align: 'left', width: 60, search: true },
                            { name: 'PODate', index: 'PODate', align: 'left', width: 60, search: false },
                            { name: 'Vendor', index: 'Vendor', align: 'left', width: 200, search: false },
                            { name: 'Accessory', index: 'Accessory', align: 'left', width: 100, search: false },
                            { name: 'Type', index: 'Type', align: 'left', width: 150, search: false },
                            { name: 'Sizes', index: 'Sizes', align: 'left', width: 100, hidden: true, search: false },
                            { name: 'Colour', index: 'Colour', align: 'left', width: 100, hidden: true, search: false },
                            { name: 'UOM', index: 'UOM', align: 'left', width: 50, search: false },
                            {
                                name: 'Qty', index: 'Qty', align: 'right', width: 50, formatter: 'number', formatoptions: {
                                    number: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
                                }, search: false
                            },
                            {
                                name: 'Rate', index: 'Rate', align: 'right', width: 50, formatter: 'number', formatoptions: {
                                    number: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
                                }, search: false
                            },
                            { name: 'rate_type', index: 'rate_type', align: 'left', width: 60, search: false },
                             {
                                 name: 'FixedRate', index: 'FixedRate', align: 'right', width: 60, search: false
                             },
                            { name: 'FROMDATE', index: 'FROMDATE', align: 'left', width: 60, search: false },


                            //{
                            //    name: 'OPQty', index: 'OPQty', align: 'right', width: 60, formatter: 'number', formatter: {
                            //        number: { decimalSeparator: ".", thousandsSeparator: " ", decimalPlaces: 3, defaultValue: '0.000' }
                            //    }
                            //},                          
                            { name: 'Acc_ID', index: 'Acc_ID', align: 'right', width: 50, hidden: true },
                            { name: 'Typ_ID', index: 'Typ_ID', align: 'right', width: 50, hidden: true },
                            { name: 'UOM_ID', index: 'UOM_ID', align: 'right', width: 50, hidden: true },
                            { name: 'v_RATE_TYPE', index: 'v_RATE_TYPE', align: 'right', width: 50, hidden: true },
                            { name: 'CompCode', index: 'CompCode', align: 'right', width: 50, hidden: true }
                ],
                height: 400,
                width: 1200,
                rowNum: 400,
                //pager: '#Pagging',
                viewrecords: true,
                gridview: true,
                ignoreCase: true,
                multiSearch: true,
                emptyrecords: 'Record Not Found',
                shrinkToFit: false,
                cmTemplate: { sortable: false },
                footerrow: true,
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
            $("#DVGrid").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });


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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <div align="center">
            <table>
                <tr>
                    <td colspan="2">
                        <h2>Pending PO For Rate Approval</h2>
                    </td>
                    <td colspan="2" style="float: right">
                        <input type="button" id="btnSave" class="ButtonNormal" value="Approve" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <table id="DVGrid">
                        </table>
                       <%-- <div id="Pagging"></div>--%>
                    </td>
                </tr>
            </table>
        </div>
    </div>

</asp:Content>
