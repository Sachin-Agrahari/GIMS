<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_ShippedRemarksUpdation_VarianceRemark" CodeBehind="VarianceRemark.aspx.cs" %>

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

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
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

    <script type="text/javascript">
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;

        var URL = "VarianceRemark.aspx";

        $(document).ready(function () {

            $("#btnSave").click(function () {
                var RemarkType = $("#hRemarkType").val();
                if (RemarkType == 1) {
                    for (var i = 1; i < $('#tblMain tr').length; i++) {

                        var DebitAmt = ($("#txtDebitAmt-" + i).val().trim() == '' ? '0' : $("#txtDebitAmt-" + i).val());
                        var DebitParty = GetSelectedItemfromDropDown('DDLDebitParty-' + i);
                        var Debit = ($('#ChkDebit-' + i).prop('checked') == true ? 'Y' : 'N');
                        if (Debit == "Y") {
                            if (DebitAmt == 0) {
                                alert('Please Enter Debit Qty !');
                                return;
                            }
                            if (DebitParty == 0) {
                                alert('Please select Debit Party !');
                                return;
                            }
                        }
                    }
                }

                var Griddata = GetGridValue();

                $.ajax({
                    type: 'POST',
                    url: URL + "/Save",
                    data: "{GridJdata:" + JSON.stringify(Griddata) + "}",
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
        function OnLoadCallMethod(KeyNo, RemarkType, StyleID, Fab_Acc_ID, Avg_type) {
            $("#hRemarkType").val(RemarkType);
            $("#hKeyNo").val(KeyNo);
            $("#hAvg_type").val(Avg_type);

            if (Avg_type == "PP")
                $("#lbltitle").text("Variance in Production Avg.");

            BindDetails(KeyNo, '4', StyleID, Fab_Acc_ID);
        }

        function GetGridValue() {
            var GridJdata = new Array();
            var Arrindex = 0;

            for (var i = 1; i <= ($('#tblMain tr').length - 1) / 5; i++) {

                var hdKeyNo = $("#hdKeyNo-" + i).val();
                var hdMatType = $("#hdMatType-" + i).val();
                var hdFab_ID = $("#hdFab_ID-" + i).val();
                var hdPrn_ID = $("#hdPrn_ID-" + i).val();
                var hdClr_ID = $("#hdClr_ID-" + i).val();
                var hdQul_ID = $("#hdQul_ID-" + i).val();
                var hdAcc_ID = $("#hdAcc_ID-" + i).val();
                var hdTyp_ID = $("#hdTyp_ID-" + i).val();
                var hdSiz_ID = $("#hdSiz_ID-" + i).val();
                var hdVC_id = $("#hdVC_id-" + i).val();
                var hdProcess = $("#hdProcess-" + i).val();
                var hdFabric_type = $("#hdFabric_type-" + i).val();
                var hdStyleID = $("#hdStyleID-" + i).val();
                var hdFab_Acc_Id = $("#hdFab_Acc_Id-" + i).val();
                var txtFabricRemark = $("#txtFabricRemark-" + i).val();
                var Extra_Cut_Per = $("#txtExtra_Cut_Per-" + i).val();
                var Mail_Priority = $("#ddlMail_Priority-" + i).find("option:selected").val();
                var Avg_type = $("#hAvg_type").val();

                GridJdata[Arrindex] = {
                    "hdKeyNo": hdKeyNo
                    , "hdMatType": hdMatType
                    , "hdFab_ID": hdFab_ID
                    , "hdPrn_ID": hdPrn_ID
                    , "hdClr_ID": hdClr_ID
                    , "hdQul_ID": hdQul_ID
                    , "hdAcc_ID": hdAcc_ID
                    , "hdTyp_ID": hdTyp_ID
                    , "hdSiz_ID": hdSiz_ID
                    , "hdVC_id": hdVC_id
                    , "hdProcess": hdProcess
                    , "hdFabric_type": hdFabric_type
                    , "hdStyleID": hdStyleID
                    , "hdFab_Acc_Id": hdFab_Acc_Id
                    , "txtFabricRemark": txtFabricRemark
                    , "Mail_Priority": Mail_Priority
                    , "Avg_type": Avg_type
                    , "Extra_Cut_Per": Extra_Cut_Per
                }
                Arrindex += 1;
            }
            return GridJdata;
        }

        function BindDetails(KeyNo, Date, StyleID, Fab_Acc_ID) {

            var RemarkType = $("#hRemarkType").val();
            var Avg_type = $("#hAvg_type").val();

            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindShipDetails",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        KeyNo: JSON.stringify(KeyNo), DDate: JSON.stringify(Date), RemarkType: JSON.stringify(RemarkType)
                        , StyleID: JSON.stringify(StyleID), Fab_Acc_ID: JSON.stringify(Fab_Acc_ID), Avg_type: JSON.stringify(Avg_type)
                    },
                    dataType: "json",
                    async: true,
                    success: function (response) {

                        $("#dv_Grid").empty();
                        $("#dv_Grid").append(response.d);
                        $('.csremark').jqxEditor({
                            height: "300px",
                            width: '300px'
                        });

                        //_BindDebitParty();

                        //for (var i = 1; i < $('#tblMain tr').length; i++) {

                        //    if ($('#ChkDebit-' + i).prop('checked')) {
                        //        $('#DDLDebitParty-' + i).show();
                        //        $('#txtDebitAmt-' + i).show();

                        //        $('#CAmt-' + i).show();
                        //        $('#Cparty-' + i).show();
                        //        $('#CAmtHead').show();
                        //        $('#CpartyHead').show();

                        //        var DebitParty = $('#hdDebitParty-' + i).val();
                        //        var Arrdata = DebitParty.split(',');

                        //        $('#DDLDebitParty-' + i).igCombo('value', Arrdata);
                        //    }
                        //}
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
            if ($(Ctrl).prop('checked')) {
                $('#DDLDebitParty-' + RowCount).show();
                $('#txtDebitAmt-' + RowCount).show();
                $('#CAmt-' + RowCount).show();
                $('#Cparty-' + RowCount).show();
                $('#CAmtHead').show();
                $('#CpartyHead').show();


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
                    checkedItems += items[index].data.DataId + ",";
                    checkedText += items[index].data.DataValue.trim() + ",";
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
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <input id="hRemarkType" type="hidden" value="0" />
        <input id="hKeyNo" type="hidden" value="" />
        <input id="hAvg_type" type="hidden" value="" />
        <div>
            <table style="min-width: 980px;">
                <tr>
                    <td>
                        <h3 id="lbltitle">Variance in Cutting Avg.</h3>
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
        </div>
    </form>
</body>
</html>
