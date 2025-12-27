<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_ShippedRemarksUpdation_RemarkUpdation" CodeBehind="RemarkUpdation.aspx.cs" %>

<!DOCTYPE html>

<%@ Import Namespace="System.Web.Optimization" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />


    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/css/Budgeting_Css/Budgeting_css.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>


    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxdropdownlist.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdropdownbutton.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcolorpicker.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxwindow.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxeditor.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxtooltip.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcheckbox.js"></script>


    <%: Scripts.Render("~/bundles/JSDataTable") %>
    <%: Styles.Render("~/bundles/DataTable") %>

    <script type="text/javascript">
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;

        var URL = "RemarkUpdation.aspx";

        $(document).ready(function () {
           

            $("#btnSave").click(function () {
                var RemarkType = $("#hRemarkType").val();
                if (RemarkType == 1) {
                    for (var i = 1; i < $('#tblMain tr').length; i++) {

                        var DebitAmt = ($("#txtDebitAmt-" + i).val().trim() == '' ? '0' : $("#txtDebitAmt-" + i).val());
                        var DebitParty = GetSelectedItemfromDropDown('DDLDebitParty-' + i);

                        var DN_NO = ($("#txt_DN_NO-" + i).val().trim() == '' ? '' : $("#txt_DN_NO-" + i).val());

                        var Debit = $('#ddlDebitType-' + i).find("option:selected").val()
                        //var Debit = ($('#ChkDebit-' + i).prop('checked') == true ? 'Y' : 'N');
                        if (Debit == "Y") {
                            if (DebitAmt == 0) {
                                alert('Please Enter Debit Qty !');
                                return;
                            }
                            if (DebitParty == 0) {
                                alert('Please select Debit Party !');
                                return;
                            }

                            if (DN_NO == '') {
                                alert('Entry Debit No. !');
                                return;
                            }
                        }
                    }
                }

                var Griddata = GetGridValue();

                $.ajax({
                    type: 'POST',
                    url: URL + "/Save",
                    data: "{GridJdata:" + JSON.stringify(Griddata) + ",RemarkType:" + JSON.stringify(RemarkType) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        var KeyNo = $("#hKeyNo").val();
                        if (response.d == "1") {
                            alert("Data Saved Successfully !");
                            BindDetails(KeyNo, '4');
                        }
                        else
                            alert("Try After SomeTime");
                    },
                    error: function (err) {
                        alert(err.statusText);
                    }
                });

            });

        })

        function getdebitlist(CurrRow) {

            var DebitParty = GetSelectedItemfromDropDownValue('DDLDebitParty-' + CurrRow);

            var oTableEmployeeSearch = "";

            $('#tblDebitNote').jqGrid('GridUnload')
            $("#tblDebitNote").jqGrid({
                url: "/VFM_Data/DebitNoteListData?PartyName=" + DebitParty,
                mtype: 'POST',
                datatype: 'json',
                loadonce: true,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                //postData: { modal: JSON.stringify(GridJdata), DataType: JSON.stringify(DataType) },
                colNames: ['', 'Party', 'INVOICE_NO', 'INVOICE_DT', 'CH_BILL_NO', 'CH_BILL_DT', 'AMOUNT', '', '', '', ''],
                colModel: [
                                { name: 'Select', index: 'Select', align: 'left', width: 70, search: false, formatter: frmSelect },
                                { name: 'V_NAME', index: 'V_NAME', align: 'left', width: 150, search: false },
                                { name: 'INVOICE_NO', index: 'INVOICE_NO', align: 'left', width: 100, search: true },
                                { name: 'INVOICE_DT', index: 'INVOICE_DT', align: 'left', width: 80, search: false },
                                { name: 'CH_BILL_NO', index: 'CH_BILL_NO', align: 'left', width: 100, search: false },
                                { name: 'CH_BILL_DT', index: 'CH_BILL_DT', align: 'left', width: 80, search: false },
                                {
                                    name: 'AMOUNT', index: 'AMOUNT', align: 'right', width: 100, search: false, formatter: 'number',
                                    formatoptions: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
                                },
                                { name: 'VOUCHER_NO', index: 'VOUCHER_NO', align: 'left', width: 100, search: true, hidden: true },
                                { name: 'COMPNO', index: 'COMPNO', align: 'left', width: 100, search: true, hidden: true },
                                { name: 'TC', index: 'TC', align: 'left', width: 100, search: true, hidden: true },
                                { name: 'VOUCHER_DT', index: 'VOUCHER_DT', align: 'left', width: 100, search: true, hidden: true }
                ],
                viewrecords: true,
                height: 400,
                width: 750,
                rowNum: 1000,
                sortorder: 'desc',
                multiSearch: true,
                shrinkToFit: false,
                cmTemplate: { sortable: false },
                gridview: true,
                ignoreCase: true,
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
            });
             

        }
        
        function frmSelect(cellvalue, options, rowObject) {

            var str = '<label  id="lblselect-' + options.rowId + '" onclick="BindDetail(' + options.rowId + ')"><u>Select</u></label> ';
            return str;
        }

        function BindDetail(rowId) {
     
            $("#partialView").dialog('close');
            var INVOICE_NO = $('#tblDebitNote').jqGrid('getCell', rowId, 'INVOICE_NO');
            var INVOICE_DT = $('#tblDebitNote').jqGrid('getCell', rowId, 'INVOICE_DT');
            var VOUCHER_NO = $('#tblDebitNote').jqGrid('getCell', rowId, 'VOUCHER_NO');
            var VOUCHER_DT = $('#tblDebitNote').jqGrid('getCell', rowId, 'VOUCHER_DT');
            var TC = $('#tblDebitNote').jqGrid('getCell', rowId, 'TC');
            var COMPNO = $('#tblDebitNote').jqGrid('getCell', rowId, 'COMPNO');

            var CurrRow = $("#hdCurrRow").val();
            $("#txt_DN_NO-" + CurrRow).val(INVOICE_NO);
            $("#hdDN_Dt-" + CurrRow).val(INVOICE_DT);
            $("#hdVoucher_No-" + CurrRow).val(VOUCHER_NO);
            $("#hdVoucher_Dt-" + CurrRow).val(VOUCHER_DT);
            $("#hdTC-" + CurrRow).val(TC);
            $("#hdCompNo-" + CurrRow).val(COMPNO);
        }

        function OnLoadCallMethod(KeyNo, RemarkType) {
            $("#hRemarkType").val(RemarkType);
            $("#hKeyNo").val(KeyNo);
            BindDetails(KeyNo, '4');
        }

        function GetGridValue() {
            var GridJdata = new Array();
            var Arrindex = 0;

            for (var i = 1; i < $('#tblMain tr').length; i++) {
                var desc = $("#lblDesc-" + i).text();
                var KeyNo = $("#hdKeyNo-" + i).val();
                var Style = $("#hdStyle-" + i).val();
                var Colour = $("#hdColour-" + i).val();
                var Print = $("#hdPrint-" + i).val();
                var Remark = $("#txtRemark-" + i).val();
                var FabricRemark = $("#txtFabricRemark-" + i).val();
                var ShipmentRemark = $("#txtShipmentRemark-" + i).val();
                var DebitAmt = $("#txtDebitAmt-" + i).val();
                var DebitParty = GetSelectedItemfromDropDown('DDLDebitParty-' + i);
                //var Debit = ($('#ChkDebit-' + i).prop('checked') == true ? 'Y' : 'N');
                var Debit = $('#ddlDebitType-' + i).find("option:selected").val()

                var DN_NO = $("#txt_DN_NO-" + i).val();

                var DN_Dt = $("#hdDN_Dt-" + i).val();
                var Voucher_No = $("#hdVoucher_No-" + i).val();
                var Voucher_Dt = $("#hdVoucher_Dt-" + i).val();
                var CompNo = $("#hdCompNo-" + i).val();
                var TC = $("#hdTC-" + i).val();
                var Debit_Raise = ($('#ChkDebit_Raise-' + i).prop('checked') == true ? '1' : '0');

                GridJdata[Arrindex] = {
                    "KeyNo": KeyNo
                    , "Style": Style
                    , "Colour": Colour
                    , "Print": Print
                    , "desc": desc
                    , "Remark": Remark
                    , "FabricRemark": FabricRemark
                    , "ShipmentRemark": ShipmentRemark
                    , "DebitAmt": DebitAmt
                    , "Debit_Flag": Debit
                    , "DebitParty": DebitParty
                    , "DN_NO": DN_NO
                    , "DN_Dt": DN_Dt
                    , "Voucher_No": Voucher_No
                    , "Voucher_Dt": Voucher_Dt
                    , "CompNo": CompNo
                    , "TC": TC
                    , "Debit_Raise": Debit_Raise
                }
                Arrindex += 1;
            }
            return GridJdata;
        }

        function BindDetails(KeyNo, Date) {

            var RemarkType = $("#hRemarkType").val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindShipDetails",
                contentType: "application/json; charset=utf-8",
                data: { KeyNo: JSON.stringify(KeyNo), DDate: JSON.stringify(Date), RemarkType: JSON.stringify(RemarkType) },
                dataType: "json",
                async: true,
                success: function (response) {

                    $("#dv_Grid").empty();
                    $("#dv_Grid").append(response.d);

                    _BindDebitParty();

                    for (var i = 1; i < $('#tblMain tr').length; i++) {

                        var DebitType = $("#hdDebitType-" + i).val();

                        $('#ddlDebitType-' + i).val(DebitType).find("option:selected");
                        if (DebitType == "Y") {
                            //  if ($('#ChkDebit-' + i).prop('checked')) {
                            $('#DDLDebitParty-' + i).show();
                            $('#txtDebitAmt-' + i).show();

                            $('#CAmt-' + i).show();
                            $('#Cparty-' + i).show();
                            $('#CAmtHead').show();
                            $('#CpartyHead').show();
                            $('#CDN_NOHead').show();

                            $('#CDN_No-' + i).show();

                            var DebitParty = $('#hdDebitParty-' + i).val();
                            var Arrdata = DebitParty.split(',');

                            $('#DDLDebitParty-' + i).igCombo('value', Arrdata);
                        }
                    }

                   // if (RemarkType == 2) {
                        $('.ShipRemark').jqxEditor({
                            height: "300px",
                            width: '300px'
                        });
                  //  }

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function _BindDebitParty() {
            var DDLCtrl = "CDebitParty";
            var KeyNo = $("#hKeyNo").val();

            var Multicheck = true;
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindDebitParty",
                contentType: "application/json; charset=utf-8",
                data: {
                    KeyNo: JSON.stringify(KeyNo)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;

                    $("." + DDLCtrl).igCombo({
                        dataSource: sou,
                        width: 180,
                        height: 28,
                        dropDownWidth: 300,
                        dropDownHeight: 150,
                        textKey: "DataValue",
                        valueKey: "DataId",
                        virtualization: true,
                        //headerTemplate: "<div (" + Multicheck + "==true?'':'style:display:none' ><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
                        //footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Focus me...",
                        dropDownOrientation: "bottom",
                        locale: { placeHolder: "Debit Party.." },
                        multiSelection: {
                            enabled: Multicheck,
                            showCheckboxes: Multicheck,
                            itemSeparator: ", "
                        },
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function CheckedAllItems(Ctrl, CtrlDDL) {
            if ($(Ctrl).prop('checked')) {
                $("#" + CtrlDDL).igCombo("selectAll");
            }
            else {
                $("#" + CtrlDDL).igCombo("deselectAll");
            }
        }

        function ShowDebitParty(Ctrl, RowCount) {

            // if ($(Ctrl).prop('checked')) {
            if ($('#ddlDebitType-' + RowCount).find("option:selected").text() == "Debit To Party") {
                $('#DDLDebitParty-' + RowCount).show();
                $('#txtDebitAmt-' + RowCount).show();
                $('#CAmt-' + RowCount).show();
                $('#Cparty-' + RowCount).show();

                $('#CDN_No-' + RowCount).show();

                $('#CAmtHead').show();
                $('#CpartyHead').show();
                $('#CDN_NOHead').show();
            }
            else {
                $('#CAmt-' + RowCount).hide();
                $('#Cparty-' + RowCount).hide();
                var AnyRecord = 0;
                for (var i = 1; i < $('#tblMain tr').length; i++) {
                    if ($('#ChkDebit-' + i).prop('checked')) {
                        AnyRecord = 1;
                    }
                }
                if (AnyRecord == 0) {
                    $('#CAmtHead').hide();
                    $('#CpartyHead').hide();
                    $('#CDN_NOHead').hide();
                }

                $('#CDN_No-' + RowCount).hide();

                $('#txtDebitAmt-' + RowCount).hide();
                $('#DDLDebitParty-' + RowCount).hide();
                $('#txtDebitAmt-' + RowCount).val('0');
                $('#DDLDebitParty-' + RowCount).igCombo("deselectAll");
            }

        }

        function OpenDebitURL(CurrRow) {

            $("#hdCurrRow").val(CurrRow);
          //  var DebitParty = GetSelectedItemfromDropDownValue('DDLDebitParty-' + CurrRow);
            // $("#tblDebitNote").DataTable().rows().remove().draw();
            // $('#tblDebitNote').DataTable().ajax.url("/VFM_Data/DebitNoteListData?PartyName=Neeta").load();
            // $('#tblDebitNote').DataTable().ajax.url("/VFM_Data/DebitNoteListData?PartyName=" + DebitParty).load();
            getdebitlist(CurrRow);
            $("#partialView").dialog({
                autoOpen: false,
                modal: true,
                //show: 'blind',
                //hide: 'blind',
                height: 520,
                width: 800,
                title: ""
            });
            $("#partialView").dialog('open');
            //  $("#tblDebitNote").DataTable().columns.adjust().draw();
        }

        function GetSelectedItemfromDropDown(Dropdown) {

            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataId + ",";
                    checkedText += items[index].data.DataValue.trim() + ",";
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        function GetSelectedItemfromDropDownValue(Dropdown) {

            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataId;
                    checkedText += items[index].data.DataValue.trim();
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedText;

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

    <style type="text/css">
        p.MsoNormal {
            margin-bottom: .0001pt;
            font-size: 12.0pt;
            font-family: "Times New Roman","serif";
            margin-left: 0cm;
            margin-right: 0cm;
            margin-top: 0cm;
        }

        .auto-style2 {
            width: 60.0%;
            border-collapse: collapse;
            font-size: 10.0pt;
            font-family: "Times New Roman", serif;
        }

        table.dataTable {
            font-size: 0.8em;
        }

            table.dataTable thead th {
                vertical-align: top;
            }

            table.dataTable.compact thead th, table.dataTable.compact thead td {
                padding: 4px 4px 4px 4px;
                padding-top: 4px;
                padding-right: 4px;
                padding-bottom: 4px;
                padding-left: 4px;
            }
    </style>


</head>
<body>
    <form id="form1" runat="server">
        <input id="hRemarkType" type="hidden" value="0" />
        <input id="hKeyNo" type="hidden" value="" />
        <input id="hdCurrRow" type="hidden" value="0" />
        <div>

            <table style="min-width: 980px;">
                <tr>
                    <td>
                        <h3>STYLE STATUS</h3>
                    </td>
                    <td>
                        <input id="btnSave" style="float: right;" type="button" class="btnNew" value="Save" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <div id="dv_Grid">
                        </div>
                    </td>
                </tr>
            </table>
            <div id="partialView" style="display:none;">
                <table id="tblDebitNote" class="table table-striped table-bordered compact stripe" style="width: 100%">
                    <thead>
                        <tr>
                            <th>Party</th>
                            <th>Invoice No.</th>
                            <th>Invoice Date</th>
                            <th>Challan/ Bill#</th>
                            <th>Challan/ Bill Dt</th>
                            <th>Amount</th>
                            <th>VOUCHER NO</th>
                            <th>COMPNO</th>
                            <th>TC</th>
                            <th>VOUCHER_DT</th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            </div>

        </div>
    </form>
</body>
</html>
