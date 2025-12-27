<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_Approval_BudPO_Approval" CodeBehind="BudPO_Approval.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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

    <%-- <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript">  </script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>--%>

    <script type="text/javascript">

        var URL = "BudPO_Approval.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        function LoadCompleteEvent() {
            var CountChecked = 0;
            for (var i = 1; i < $('#tblReport tr').length; i++) {

                var DebitType = $("#hdDebitType-" + i).val();
                $('#ddlDebitType-' + i).val(DebitType).find("option:selected");
                //if ($('#ChkDebit-' + i).prop('checked')) {
                if (DebitType == "Y") {
                    CountChecked += 1;

                    var AllPONO = $('#hdAllPONo-' + i).val();

                    _BindDebitParty('DDLDebitParty-' + i, AllPONO);

                    $('#DDLDebitParty-' + i).show();
                    $('#txtDebitAmt-' + i).show();

                    $('#CAmt-' + i).show();
                    $('#Cparty-' + i).show();

                    $('#CQtyHead').show();
                    $('#CAmtHead').show();
                    $('#CpartyHead').show();

                    var DebitParty = $('#hdDebitParty-' + i).val();

                    var Arrdata = DebitParty.split(',');

                    $('#DDLDebitParty-' + i).igCombo('value', Arrdata);
                }
            }
            if (CountChecked == 0) {
                $('#CQtyHead').hide();
                $('#CAmtHead').hide();
                $('#CpartyHead').hide();
                $('.CDebitAmt').hide();
                $('.CDebitParty').hide();
            }

        }
        function ChangeRemarks(Ctrl, Rowno) {

            $("#chk-" + Rowno).prop('checked', true);
        }
        function GetPOGValue() {

            var GridJdata = new Array();
            var Arrindex = 0;
            var RowNo = 1;
            var DebitCount = 0;
            $('#tblReport > tbody  > tr').each(function (index, tr) {

                if ($("#chk-" + RowNo).prop('checked')) {

                    var DebitAmt = ($("#txtDebitAmt-" + RowNo).val().trim() == '' ? '0' : $("#txtDebitAmt-" + RowNo).val());
                    //var Debit =  ($('#ChkDebit-' + RowNo).prop('checked') == true ? 'Y' : 'N');
                    var LibQty = ($("#txtLibQty-" + RowNo).val().trim() == '' ? '0' : $("#txtLibQty-" + RowNo).val());

                    var Debit = $('#ddlDebitType-' + RowNo).find("option:selected").val()
                    var DebitParty = "0";
                    if (Debit == "Y") {
                        DebitParty = GetSelectedItemfromDropDown('DDLDebitParty-' + RowNo);
                        if (DebitParty == "0" || DebitParty == "") {
                            DebitCount++;
                        }
                    }

                    GridJdata[Arrindex] = {
                        "keyNo": $('#lblkey-' + RowNo).text()
                        , "AccessoryID": $('#hdAccessoryID-' + RowNo).val()
                        , "Remarks": $('#txtRemarks-' + RowNo).val()
                        , "MatType": $('#hdMatType').val()
                        , "ApproveStatus": $('#ddlStatus-' + RowNo).find("option:selected").val()
                        , "Debit": Debit
                        , "DebitParty": DebitParty
                        , "DebitAmt": DebitAmt
                        , "LibQty": LibQty
                    }
                    Arrindex += 1;
                }

                RowNo += 1;
            });

            if (DebitCount > 0) {
                alert('Please select party !');
                return "";
            }

            return GridJdata;
        }
        function ApprovePORecord() {

            var RowNo = 1, Cnt = 0, LibQtyCnt = 0;
            $('#tblReport > tbody  > tr').each(function (index, tr) {
                if ($("#chk-" + RowNo).prop('checked')) {
                    var Remark = $('#txtRemarks-' + RowNo).val();
                    if (Remark == "") {
                        Cnt++;
                    }

                    var LibQty = $('#txtLibQty-' + RowNo).val();

                    if (
                        (
                            $('#ddlDebitType-' + RowNo).find("option:selected").text() == "Buyer Liability"
                            || $('#ddlDebitType-' + RowNo).find("option:selected").text() == "Merchant Liability"
                        )
                        && (LibQty == '' || LibQty == '0')
                    ) {

                        LibQtyCnt++;

                    }
                }
                RowNo += 1;
            });

            if (Cnt > 0) {
                alert("Enter Reason");
                return false;
            }
            if (LibQtyCnt > 0) {
                alert("Enter liability Qty");
                return false;
            }
            var Grdmaindata = GetPOGValue();
            if (Grdmaindata.length > 0) {

                $.ajax({
                    type: 'POST',
                    url: URL + "/ApprovePORecord",
                    data: "{Grddata:" + JSON.stringify(Grdmaindata) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert('Record Saved successfully ! ');
                        location.reload(true);
                    }
                });

            }
        }

        function _BindDebitParty(DDLCtrl, PO_No) {
            var Mattype = $('#hdMatType').val();
            var Multicheck = false;

            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindDebitParty",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        PO_No: JSON.stringify(PO_No.replace("*", "")), Mattype: JSON.stringify(Mattype)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var sou = response.d;

                        $("#" + DDLCtrl).igCombo({
                            dataSource: sou,

                            width: 180,
                            height: 28,
                            dropDownWidth: 300,
                            dropDownHeight: 150,
                            textKey: "DataValue",
                            valueKey: "DataId",
                            virtualization: true,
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


                        //  $("#" + DDLCtrl).igCombo('value', DebitParty);

                        for (var i = 1; i < $('#tblMain tr').length; i++) {

                            // if ($('#ChkDebit-' + i).prop('checked')) {
                            if ($('#ddlDebitType-' + i).find("option:selected").val() == "Y") {
                                $('#DDLDebitParty-' + i).show();
                                $('#txtDebitAmt-' + i).show();

                                $('#CAmt-' + i).show();
                                $('#Cparty-' + i).show();
                                $('#CAmtHead').show();
                                $('#CpartyHead').show();

                                var DebitParty = $('#hdDebitParty-' + i).val();

                                var Arrdata = DebitParty.split(',');

                                $('#DDLDebitParty-' + i).igCombo('value', Arrdata);
                            }
                        }


                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
        }

        function ShowDebitParty(Ctrl, RowCount, PO_No) {
            _BindDebitParty('DDLDebitParty-' + RowCount, PO_No);

            var DebitParty = $('#hdDebitParty-' + RowCount).val();
            var Arrdata = DebitParty.split(',');
            $('#DDLDebitParty-' + RowCount).igCombo('value', Arrdata);

            //if ($(Ctrl).prop('checked')) {
            if ($('#ddlDebitType-' + RowCount).find("option:selected").text() == "Debit To Party") {
                $('#CQty-' + RowCount).hide();
                $('#DDLDebitParty-' + RowCount).show();
                $('#txtDebitAmt-' + RowCount).show();
                $('#CAmt-' + RowCount).show();
                $('#Cparty-' + RowCount).show();

                $('#CQtyHead').hide();
                $('#CAmtHead').show();
                $('#CpartyHead').show();
            }
            else if ($('#ddlDebitType-' + RowCount).find("option:selected").text() == "Buyer Liability" || $('#ddlDebitType-' + RowCount).find("option:selected").text() == "Merchant Liability") {
                $('#CQty-' + RowCount).show();
                $('#CAmt-' + RowCount).hide();
                $('#Cparty-' + RowCount).hide();

                $('#CQtyHead').show();
                $('#CAmtHead').hide();
                $('#CpartyHead').hide();
            }
            else {
                $('#CQty-' + RowCount).hide();
                $('#CAmt-' + RowCount).hide();
                $('#Cparty-' + RowCount).hide();
                var AnyRecord = 0;
                for (var i = 1; i < $('#tblReport tr').length; i++) {
                    if ($('#ddlDebitType-' + i).find("option:selected").val() == "Y") {
                        AnyRecord = 1;
                    }
                    //if ($('#ChkDebit-' + i).prop('checked')) {
                    //    AnyRecord = 1;
                    //}
                }
                if (AnyRecord == 0) {
                    $('#CQtyHead').hide();
                    $('#CAmtHead').hide();
                    $('#CpartyHead').hide();
                }

                $('#txtDebitAmt-' + RowCount).hide();
                $('#DDLDebitParty-' + RowCount).hide();
                $('#txtDebitAmt-' + RowCount).val('0');
                $('#DDLDebitParty-' + RowCount).igCombo("deselectAll");
            }
        }

        function GetSelectedItemfromDropDown(Dropdown) {

            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems = items[index].data.DataId;
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;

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
        <input id="hdMatType" type="hidden" />


        <table style="width: 1200px;">
            <tr>
                <td>
                    <input id="btnApproved" type="button" class="btnNew" value="Approve/Reject" style="width: 100px; float: right;" onclick="ApprovePORecord()" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Literal ID="ltrReport" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>

    </form>
</body>
</html>
