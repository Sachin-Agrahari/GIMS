<%@ Page Language="C#" AutoEventWireup="true" Inherits="Finance_Debit_Approval" Codebehind="Debit_Approval.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Richa Group</title>

    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <%--  <link href="/Dashboard/assets/css/JqGrid.css" rel="stylesheet" />--%>

    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style>
        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 35px;
        }
    </style>

    <script>
        var URL = "Debit_Approval.aspx";


        $(document).ready(function () {
            $("#btnAccept").click(function () {

                var GridJdata = new Array();
                //var selRowIds = jQuery('#JqGridDebitSummery').jqGrid('getGridParam', 'selarrrow');

                var selRowIds = jQuery("#JqGridDebitSummery").getDataIDs();

                var chk_CrNo = 0;
                var chk_Crdt = 0;
                var chk_CrAmt = 0;
                var chk_remarks = 0;
                var CntGrid = 0;

                for (var j = 0; j < selRowIds.length; j++) {

                    if ($('#jqg_JqGridDebitSummery_' + selRowIds[j]).prop('checked') == true) {

                        if ($("#ddlStatus-" + selRowIds[j]).find("option:selected").val() == "Accept") {
                            if ($("#txtCrNo-" + selRowIds[j]).val() == "")
                                chk_CrNo = 1;

                            if ($("#txtCrDate-" + selRowIds[j]).val() == "")
                                chk_Crdt = 1;

                            if (parseFloat($("#txtCrAmount-" + selRowIds[j]).val() == "" ? "0" : $("#txtCrAmount-" + selRowIds[j]).val()) <= 0)
                                chk_CrAmt = 1;
                        }
                        else {
                            if ($("#txtRemark-" + selRowIds[j]).val() == "")
                                chk_remarks = 1;
                        }

                        GridJdata[CntGrid] = {
                            "VOUCHER_NO": $('#JqGridDebitSummery').jqGrid('getCell', selRowIds[j], 'VOUCHER_NO'),
                            "COMPNO": $('#JqGridDebitSummery').jqGrid('getCell', selRowIds[j], 'COMPNO'),
                            "TC": $('#JqGridDebitSummery').jqGrid('getCell', selRowIds[j], 'TC'),
                            "DatabaseName": $('#JqGridDebitSummery').jqGrid('getCell', selRowIds[j], 'DatabaseName'),
                            "Reamrks": $("#txtRemark-" + selRowIds[j]).val(),
                            "Status": $("#ddlStatus-" + selRowIds[j]).find("option:selected").val(),
                            "CrNo": $("#txtCrNo-" + selRowIds[j]).val(),
                            "CrDate": $("#txtCrDate-" + selRowIds[j]).val(),
                            "CrAmount": $("#txtCrAmount-" + selRowIds[j]).val()
                        }
                        CntGrid = CntGrid + 1
                    }
                }

                if (chk_CrNo == 1) {
                    alert("Enter Credit Note No.");
                    return;
                }
                if (chk_Crdt == 1) {
                    alert("Enter Credit Note Date");
                    return;
                }
                if (chk_CrAmt == 1) {
                    alert("Enter Credit Note Amount");
                    return;
                }
                if (chk_remarks == 1) {
                    alert("Enter Remark");
                    return;
                }


                if (GridJdata.length == 0) {
                    alert("Select Debit note NO.");
                    return;
                }

                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRecord",
                    data: "{Grddata:" + JSON.stringify(GridJdata) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert('Record Saved successfully ! ');
                        BindData();
                        return;
                    }
                });

            });
        });

        function OnLoadCallMethod(DatabaseName, CompNo, TC, PartyID) {

            $("#hdDatabaseName").val(DatabaseName);
            $("#hdCompNo").val(CompNo);
            $("#hdTC").val(TC);
            $("#hdPartyID").val(PartyID);

            BindData();
        }
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;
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

        function BindData() {
            var DatabaseName = $("#hdDatabaseName").val();
            var CompNo = $("#hdCompNo").val();
            var TC = $("#hdTC").val();
            var PartyID = $("#hdPartyID").val();

            $('#JqGridDebitSummery').jqGrid('GridUnload')
            $("#JqGridDebitSummery").jqGrid({
                url: URL + "/GrdDebitSummary",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { DatabaseName: DatabaseName, CompNo: CompNo, TC: TC, PartyID: PartyID },
                colNames: ['Company', 'Party', 'PARTY GSTIN', 'BILL NO./<br/> CHALLAN NO.', 'BILL DATE/<br/> CHALLAN DATE', 'Debit Note No', 'Debit Note Dt', 'Debit Amount'
                    , 'Status', 'Credit Note No', 'Credit Note Dt', 'Credit Amount', 'Remark', '', '', '', '', '', ''],
                colModel: [
                            { name: 'W1_Name', index: 'W1_Name', align: 'left', width: 100, search: true },
                            { name: 'V_NAME', index: 'V_NAME', align: 'left', width: 150, search: true, hidden: true },
                            { name: 'v_gst_no', index: 'v_gst_no', align: 'left', width: 100, search: true, hidden: true },
                            { name: 'CH_BILL_NO', index: 'CH_BILL_NO', align: 'left', width: 120, search: true, formatter: CH_BILL_NOLink },
                            { name: 'CH_BILL_DT', index: 'CH_BILL_DT', align: 'left', width: 100, search: true, hidden: true },

                            { name: 'INVOICE_NO', index: 'INVOICE_NO', align: 'left', width: 150, search: true, formatter: INVOICE_NOLink },
                            { name: 'INVOICE_DT', index: 'INVOICE_DT', align: 'left', width: 80, search: false, hidden: true },
                            { name: 'AMOUNT', index: 'AMOUNT', align: 'right', width: 70, search: false },

                            { name: 'Status', index: 'Status', align: 'left', width: 70, search: true, formatter: ddlStatusLink },
                            { name: 'CreditNoteNo', index: 'CreditNoteNo', align: 'left', width: 100, search: true, formatter: CreditNoteNoLink },
                            { name: 'CreditNoteDt', index: 'CreditNoteDt', align: 'left', width: 80, search: true, formatter: CreditNoteDtLink },
                            { name: 'CreditNoteAmount', index: 'CreditNoteAmount', align: 'left', width: 90, search: true, formatter: CreditNoteAmountLink },

                            { name: 'Remark', index: 'Remark', align: 'left', width: 200, search: true, formatter: RemarkLink },
                            { name: 'DatabaseName', index: 'DatabaseName', align: 'left', search: true, hidden: true },
                            { name: 'VOUCHER_NO', index: 'VOUCHER_NO', align: 'left', search: true, hidden: true },
                            { name: 'COMPNO', index: 'COMPNO', align: 'left', search: true, hidden: true },
                            { name: 'TC', index: 'TC', align: 'left', search: true, hidden: true },
                            { name: 'DN_Accept_Flag', index: 'DN_Accept_Flag', align: 'left', search: true, hidden: true },
                            { name: 'DN_Accept_Remarks', index: 'DN_Accept_Remarks', align: 'left', search: true, hidden: true }
                ],
                pager: '#JqGriPagging',
                height: 400,
                rowNum: 3000,
                width: null,
                shrinkToFit: false,
                multiselect: true,
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                footerrow: true,
                ignoreCase: true,
                multiSearch: false,
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                loadComplete: function () {
                    $('.CrDate').datepicker({
                        changeMonth: true,
                        changeYear: true,
                        dateFormat: 'dd-M-yy',
                    });

                    var idDetails = jQuery("#JqGridDebitSummery").getDataIDs();
                    for (var i = 0; i < idDetails.length; i++) {
                        var Reccount = i + 1;
                        var PartyName = $('#JqGridDebitSummery').jqGrid('getCell', Reccount, 'V_NAME');
                        var v_gst_no = $('#JqGridDebitSummery').jqGrid('getCell', Reccount, 'v_gst_no');

                        $("#lblName").text(PartyName);
                        $("#lblGSTIN").text(v_gst_no);
                    }

                },
                gridComplete: function () {
                    //  $("#JqGridBudSummery_cb").css("width", "40px");
                    //  $("#JqGridBudSummery tbody tr").children().first("td").css("width", "40px");
                }
            });

            $("#JqGriPagging").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });

        }

        function CH_BILL_NOLink(cellvalue, options, rowObject) {
            var Style = "";

            var str = rowObject.CH_BILL_NO + "<br/><br/>" + rowObject.CH_BILL_DT;
            return str
        }

        function INVOICE_NOLink(cellvalue, options, rowObject) {
            var Style = "";

            var str = rowObject.INVOICE_NO + "<br/><br/>" + rowObject.INVOICE_DT;
            return str
        }

        function CreditNoteNoLink(cellvalue, options, rowObject) {
            var Style = "";
            if (rowObject.DN_Accept_Flag == "Y")
                Style = "disabled='disabled'";
            var str = '<input id="txtCrNo-' + options.rowId + '" class="CrNo-' + options.rowId + '" onchange="callchangeEvent(' + options.rowId + ');" type="text" style="width:90px" value="" />';
            return str
        }

        function CreditNoteDtLink(cellvalue, options, rowObject) {
            var Style = "";
            if (rowObject.DN_Accept_Flag == "Y")
                Style = "disabled='disabled'";
            var str = '<input id="txtCrDate-' + options.rowId + '" type="text" readonly class="CrDate CrNo-' + options.rowId + '" onchange="callchangeEvent(' + options.rowId + ');" style="width:70px" value="" />';
            return str
        }

        function CreditNoteAmountLink(cellvalue, options, rowObject) {
            var Style = "";
            if (rowObject.DN_Accept_Flag == "Y")
                Style = "disabled='disabled'";
            var str = '<input id="txtCrAmount-' + options.rowId + '"  type="text" class="CrNo-' + options.rowId + '"  style="width:80px;text-align:right;"  onchange="AmountChange(' + options.rowId + ');" onkeypress="return restrictInput(this, event,  integerOnly,3);" value="" />';
            return str
        }

        function AmountChange(row) {

            var AMOUNT = parseFloat($('#JqGridDebitSummery').jqGrid('getCell', row, 'AMOUNT'));
            var crAmount = parseFloat($("#txtCrAmount-" + row).val());

            if (AMOUNT < crAmount) {
                alert("Credit Note Amount Can not greater than Debit Amount");
                $("#txtCrAmount-" + row).val("0");
            }

            callchangeEvent(row);
        }

        function ddlStatusLink(cellvalue, options, rowObject) {
            var Style = "";
            if (rowObject.DN_Accept_Flag == "Y")
                Style = "disabled='disabled'";

            str = '<select id="ddlStatus-' + options.rowId + '" onchange="statuschange(' + options.rowId + ')" >'
            //str += '<option value="">  </option>'
            str += '<option value="Accept"> Accept </option>'
            str += '<option value="Reject"> Reject </option>'
            str += '</select>'

            return str;
        }

        function RemarkLink(cellvalue, options, rowObject) {
            var Style = "";
            if (rowObject.DN_Accept_Flag == "Y")
                Style = "disabled='disabled'";
            return '<textarea id="txtRemark-' + options.rowId + '" ' + Style + ' onchange="callchangeEvent(' + options.rowId + ');" style="width:200px" >' + rowObject.DN_Accept_Remarks + '</textarea>'
        }

        function statuschange(row) {

            callchangeEvent(row);

            var Status = $("#ddlStatus-" + row).find("option:selected").val();

            if (Status == "Accept")
                $(".CrNo-" + row).removeAttr("disabled");
            else {
                $("#txtCrNo-" + row).val("");
                $("#txtCrDate-" + row).val("");
                $("#txtCrAmount-" + row).val("");
                $(".CrNo-" + row).attr("disabled", "disabled");
            }

        }

        function callchangeEvent(Rowno) {
            $('#jqg_JqGridDebitSummery_' + Rowno).prop('checked', true);
            // jQuery("#JqGridDebitSummery").setSelection(Rowno, true);
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <input id="hdDatabaseName" type="hidden" />
        <input id="hdCompNo" type="hidden" />
        <input id="hdTC" type="hidden" />
        <input id="hdPartyID" type="hidden" />

        <div>
            <table style="width: 700px;">
                <tr>
                    <td colspan="3">
                        <h2>Debit Note Acceptance</h2>
                    </td>

                    <td style="text-align: right;">
                        <input id="btnAccept" type="button" value="Save" class="btnNew" />
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td style="font-weight: bold; width: 100px;">Party Name : </td>
                    <td>
                        <label id="lblName"></label>
                    </td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td style="font-weight: bold;">GSTIN : </td>
                    <td>
                        <label id="lblGSTIN"></label>
                    </td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td colspan="4">
                        <table id="JqGridDebitSummery" style="font-size: 14px;">
                        </table>
                        <div id="JqGriPagging"></div>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
