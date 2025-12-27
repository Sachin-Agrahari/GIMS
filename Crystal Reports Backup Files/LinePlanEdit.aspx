<%@ Page Language="C#" AutoEventWireup="true" Inherits="LinePlanEdit" Codebehind="LinePlanEdit.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<script src="Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>
    <%--  <script type="text/javascript" src="Scripts/jquery-1.7.2.js"></script>
    <link href="Scripts/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="Scripts/jquery-ui-1.9.2.custom.js"></script>--%>

    <script type="text/javascript" src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>

    <style type="text/css">
        .CoutDated::after {
            content: "*";
            color: red;
            font-size: 15px;
        }

        .CAbouttoReach::after {
            content: "#";
            color: red;
            font-size: 12px;
        }

        body {
            font-size: .80em;
            font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;
            margin: 0px;
            padding: 0px;
        }

        .HasTD {
            /*background-image: url('images/hash.JPG');*/
            background-image: url('../../../images/hash.JPG');
            background-position-x: right;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 13px;
            width: 120px;
        }

        .TextBox {
            font-family: Calibri;
            font-size: 13px;
            width: 115px;
            /*text-align: right;
            border-width: 1px;
            border-radius: 10px;
            border-style: dashed;
            box-shadow: inset 0px 0px 5px 0px rgba(163,136,163,.22);
            padding: 3px;
            font-size: 16px;
            border-color: #6b0a6b;
            color: #330733;
            text-shadow: 0px -1px 3px rgba(42,42,42,.59);
            font-weight: normal;
            font-family: serif;
            outline: none;*/
        }

        .TblTextBox {
            font-family: Calibri;
            font-size: 12px;
            width: 80px;
            text-align: right;
            border-width: 1px;
            border-radius: 10px;
            border-style: dashed;
            box-shadow: inset 0px 0px 5px 0px rgba(163,136,163,.22);
            padding: 3px;
            font-size: 16px;
            border-color: #6b0a6b;
            color: #330733;
            text-shadow: 0px -1px 3px rgba(42,42,42,.59);
            font-weight: normal;
            font-family: serif;
            outline: none;
        }

        .Button {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 63px;
            height: 27px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
            border: 1px solid grey;
        }

        .close {
            position: absolute;
            margin-top: -8px;
            margin-left: 32px;
            color: red;
        }

        .hide {
            display: none;
        }

        .MainTableCss {
            margin: 0px;
            padding: 0px;
            width: 100%;
            box-shadow: 10px 10px 5px #888888;
            border: 1px solid #938282;
            -moz-border-radius-bottomleft: 7px;
            -webkit-border-bottom-left-radius: 7px;
            border-bottom-left-radius: 7px;
            -moz-border-radius-bottomright: 7px;
            -webkit-border-bottom-right-radius: 7px;
            border-bottom-right-radius: 7px;
            -moz-border-radius-topright: 7px;
            -webkit-border-top-right-radius: 7px;
            border-top-right-radius: 7px;
            -moz-border-radius-topleft: 7px;
            -webkit-border-top-left-radius: 7px;
            border-top-left-radius: 7px;
        }

            .MainTableCss table {
                border-collapse: collapse;
                border-spacing: 0;
                width: 100%;
                height: 100%;
                margin: 0px;
                padding: 0px;
            }

            .MainTableCss tr:last-child td:last-child {
                -moz-border-radius-bottomright: 7px;
                -webkit-border-bottom-right-radius: 7px;
                border-bottom-right-radius: 7px;
            }

            .MainTableCss table tr:first-child td:first-child {
                -moz-border-radius-topleft: 7px;
                -webkit-border-top-left-radius: 7px;
                border-top-left-radius: 7px;
            }

            .MainTableCss table tr:first-child td:last-child {
                -moz-border-radius-topright: 7px;
                -webkit-border-top-right-radius: 7px;
                border-top-right-radius: 7px;
            }

            .MainTableCss tr:last-child td:first-child {
                -moz-border-radius-bottomleft: 7px;
                -webkit-border-bottom-left-radius: 7px;
                border-bottom-left-radius: 7px;
            }

            .MainTableCss tr:hover td {
                background-color: #faebd7;
            }

            .MainTableCss td {
                vertical-align: middle;
                background: -o-linear-gradient(bottom, #d6e5cc 5%, #faebd7 100%);
                background: -webkit-gradient( linear, left top, left bottom, color-stop(0.05, #d6e5cc), color-stop(1, #faebd7) );
                background: -moz-linear-gradient( center top, #d6e5cc 5%, #faebd7 100% );
                filter: progid:DXImageTransform.Microsoft.gradient(startColorstr="#d6e5cc", endColorstr="#faebd7");
                background: -o-linear-gradient(top,#d6e5cc,faebd7);
                background-color: #d6e5cc;
                border: 1px solid #938282;
                border-width: 0px 1px 1px 0px;
                /*text-align: left;*/
                padding: 11px;
                font-size: 11px;
                font-family: Arial;
                font-weight: normal;
                color: #000000;
            }

            .MainTableCss tr:last-child td {
                border-width: 0px 1px 0px 0px;
            }

            .MainTableCss tr td:last-child {
                border-width: 0px 0px 1px 0px;
            }

            .MainTableCss tr:last-child td:last-child {
                border-width: 0px 0px 0px 0px;
            }

            .MainTableCss tr:first-child td {
                background: -o-linear-gradient(bottom, #cccccc 5%, #b2b2b2 100%);
                background: -webkit-gradient( linear, left top, left bottom, color-stop(0.05, #cccccc), color-stop(1, #b2b2b2) );
                background: -moz-linear-gradient( center top, #cccccc 5%, #b2b2b2 100% );
                filter: progid:DXImageTransform.Microsoft.gradient(startColorstr="#cccccc", endColorstr="#b2b2b2");
                background: -o-linear-gradient(top,#cccccc,b2b2b2);
                background-color: #cccccc;
                border: 0px solid #938282;
                text-align: center;
                border-width: 0px 0px 1px 1px;
                font-size: 14px;
                font-family: Arial;
                font-weight: bold;
                color: #000000;
            }

            .MainTableCss tr:first-child:hover td {
                background: -o-linear-gradient(bottom, #cccccc 5%, #b2b2b2 100%);
                background: -webkit-gradient( linear, left top, left bottom, color-stop(0.05, #cccccc), color-stop(1, #b2b2b2) );
                background: -moz-linear-gradient( center top, #cccccc 5%, #b2b2b2 100% );
                filter: progid:DXImageTransform.Microsoft.gradient(startColorstr="#cccccc", endColorstr="#b2b2b2");
                background: -o-linear-gradient(top,#cccccc,b2b2b2);
                background-color: #cccccc;
            }

            .MainTableCss tr:first-child td:first-child {
                border-width: 0px 0px 1px 0px;
            }

            .MainTableCss tr:first-child td:last-child {
                border-width: 0px 0px 1px 1px;
            }


        .LearningCurvTextbox {
            font-family: Calibri;
            font-size: 12px;
            width: 80px;
            text-align: right;
            border-width: 1px;
            border-radius: 4px;
            border-style: solid;
            /*box-shadow: inset 0px 0px 5px 0px rgba(163,136,163,.22);*/
            padding: 3px;
            font-size: 16px;
            /*border-color: #b2b2b2;*/
            /*color: #330733;*/
            text-shadow: 0px -1px 3px rgba(100, 115, 115, 0.6);
            font-weight: normal;
            font-family: serif;
            outline: none;
        }

        .LearningCurvNormalTextbox {
            font-family: Calibri;
            font-size: 12px;
            width: 90px;
            text-align: left;
            border-width: 1px;
            border-radius: 4px;
            border-style: solid;
            /*box-shadow: inset 0px 0px 5px 0px rgba(163,136,163,.22);*/
            padding: 3px;
            font-size: 16px;
            /*border-color: #b2b2b2;*/
            /*color: #330733;*/
            text-shadow: 0px -1px 3px rgba(100, 115, 115, 0.6);
            font-weight: normal;
            font-family: serif;
            outline: none;
        }

        .LearningCurvSelect {
            font-family: Calibri;
            font-size: 12px;
            width: 150px;
            text-align: left;
            border-width: 1px;
            border-radius: 4px;
            border-style: solid;
            /*box-shadow: inset 0px 0px 5px 0px rgba(163,136,163,.22);*/
            padding: 3px;
            font-size: 16px;
            /*border-color: #b2b2b2;*/
            /*color: #330733;*/
            text-shadow: 0px -1px 3px rgba(100, 115, 115, 0.6);
            font-weight: normal;
            font-family: serif;
            outline: none;
        }
    </style>

    <script type="text/javascript">
        var URL = "LinePlanEdit.aspx";


        $(function () {
            $(document).tooltip();
        });
        function OnLoadCallEditMethod(Key, compcode, date, line, Style) {
            $("#HKeyNo").val(Key);
            $("#HCompcode").val(compcode);
            $("#HLine").val(line);
            $("#HStyle").val(Style);

            $('#TxtStartDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", 0);

            $('#TxtStartDate').val(date);
        }
        $(document).ready(function () {

            $("#BtnSave").click(function () {

                var Retval = ValidateOperatorHour();
                if (Retval == false) {
                    alert('Operator / Hour Can`t be 0');
                    return;
                }
                SaveAllLines();

            });

            $("#dialog").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                //  width: 400,

                buttons: {
                    "Confirm": function () {
                        TrnsferIntoGims();
                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");
                        var CTRL = $("#dialog").data("CTRL");
                        $("#" + CTRL).show();
                        //  var CTrl = $("#ImgCTrl").val();
                    }
                }
            });

            $("#dialogDeleteExistingPlan").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',

                buttons: {
                    "Confirm": function () {

                        var Compcode = $("#dialogDeleteExistingPlan").data('Compcode');
                        var KeyNumber = $("#dialogDeleteExistingPlan").data('KeyNumber');
                        var PlanDate = $("#dialogDeleteExistingPlan").data('PlanDate');
                        var Lineno = $("#dialogDeleteExistingPlan").data('Lineno');

                        DeletePlan(Compcode, KeyNumber, PlanDate, Lineno);
                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");

                    }
                }
            });

            $("#dialogCopyRows").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                //  width: 400,

                buttons: {
                    "Confirm": function () {


                        var ColNo = $("#dialogCopyRows").data("ColNo");
                        var ClsNo = $("#dialogCopyRows").data("ClsNo");



                        var row = 1;
                        var FirstOpVal;
                        $('#personDataTable tr').each(function () {

                            FirstOpVal = $('#TxtOP' + row + "-" + ClsNo).val();
                            if (typeof FirstOpVal !== "undefined")
                                return;

                            row += 1;

                        });


                        $('.Operator' + ClsNo).val(FirstOpVal);

                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");


                    }
                }
            });

            $("#dialogCopyRowsHour").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                //  width: 400,

                buttons: {
                    "Confirm": function () {
                        var ClsNo = $("#dialogCopyRowsHour").data("ColNo");
                        var ColNo = $("#dialogCopyRowsHour").data("ClsNo");


                        //if (ColNo >= 2)
                        //    ColNo += 3;

                        //if (ColNo == 1)
                        //    ColNo += 2;

                        var row = 1;
                        var FirsthourVal;
                        $('#personDataTable tr').each(function () {

                            FirsthourVal = $('#TxtHR' + row + "-" + ColNo).val();
                            if (typeof FirsthourVal !== "undefined")
                                return;

                            row += 1;
                        });

                        $('.HourNo' + ClsNo).val(FirsthourVal);



                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");


                    }
                }
            });

            $("#BtnOpenEditPopUp").click(function () {
                BindPopCompCode();
                BindPopStyleKeyNo();

                $("#DialogEdit").dialog({
                    autoOpen: false,
                    modal: true,
                    draggable: false,
                    resizable: false,
                    position: ['center', 'center'],
                    show: 'blind',
                    hide: 'blind',
                    width: 300,

                });

                $("#DialogEdit").dialog("open");

            });
            $("#DDLCompcode").change(function () {
                BindPopLine();
            });
            $("#DDLStyleLinewiseentry").change(function () {
                var KeyStyle = $('#DDLStyleLinewiseentry').find("option:selected").val().split('*');
                BindPopDescript(KeyStyle[0], KeyStyle[1]);
            });
            $("#DDLStyle").change(function () {
                BindPopDescript("", "");
            });
            $('#TxtFDate').datepicker({
                dateFormat: 'dd-M-yy',
                //  maxDate: 0,
            }).datepicker("setDate", "0");
            $('#TxtTDate').datepicker({
                dateFormat: 'dd-M-yy',
                // maxDate: 0,
            }).datepicker("setDate", "0");

            $("#BtnAddLine").click(function () {

                var DDLCompcode = $('#DDLCompcode').find("option:selected").val();
                var DDLStyle = $('#DDLStyle').find("option:selected").val();
                var DDLdescription = $('#DDLdescription').find("option:selected").val();
                var DDLLine = $('#DDLLine').find("option:selected").val();
                var TxtFDate = $("#TxtFDate").val();
                var TxtTDate = $("#TxtTDate").val();


                if (DDLCompcode == '') {
                    alert('Please select Premises');
                    return;
                }

                if (DDLStyle == '') {
                    alert('Please select Style');
                    return;
                }

                if (DDLdescription == '') {
                    alert('Please select description');
                    return;
                }

                if (DDLLine == '' || typeof DDLLine === "undefined") {
                    alert('Please select Line No');
                    return;
                }

                if (TxtFDate == '') {
                    alert('Please Enter From date');
                    return;
                }

                if (TxtTDate == '') {
                    alert('Please Enter To date');
                    return;
                }

                AddLine();

            });
            BindData();


            ////Helper function to keep table row from collapsing when being sorted
            //var fixHelperModified = function (e, tr) {
            //    var $originals = tr.children();
            //    var $helper = tr.clone();
            //    $helper.children().each(function (index) {
            //        $(this).width($originals.eq(index).width());
            //    });
            //    return $helper;
            //};

            ////Make diagnosis table sortable
            //$("#personDataTable tbody").sortable({
            //    helper: fixHelperModified,
            //    stop: function (event, ui) {
            //        renumber_table('#personDataTable')
            //    }
            //});//.disableSelection();


            ////Delete button in table rows
            //$('table').on('click', '.btn-delete', function () {
            //    tableID = '#' + $(this).closest('table').attr('id');
            //    r = confirm('Delete this item?');
            //    if (r) {
            //        $(this).closest('tr').remove();
            //        renumber_table(tableID);
            //    }
            //});

            $("#BtnSaveLine").click(function () {

                var Compcode = $("#HCurrentCompcode").val();
                var KeyStyle = $('#DDLStyleLinewiseentry').find("option:selected").val().split('*');
                var KeyNUmber = KeyStyle[0];
                var Style = KeyStyle[1];
                var LineNo = $("#HCurrentLineno").val();;
                var FromDate = $('#TxtPlanDateEntry').val();
                var PLnQty = $('#TxtPlanQtyLineWiseentry').val();
                var descriptionLinewiseentry = $('#DDLdescriptionLinewiseentry').find("option:selected").val();

                var NoOPerator = $('#TxtOpQtyLineWiseEntry').val();
                var NoHour = $('#TxtHourLineWiseEntry').val();
                if (NoOPerator > 90) {
                    alert('Can`t enter more than 90 Operator !!');
                    $('#TxtOpQtyLineWiseEntry').val(90)
                    return;
                }

                if (NoHour > 16) {
                    alert('Can`t enter more than 16 Hour !!');
                    $('#TxtHourLineWiseEntry').val(16)
                    return;
                }


                if (ValidateDuplicatePlanDate(FromDate, LineNo) == false)
                    return;


                $.ajax({
                    type: 'POST',
                    url: URL + "/InsertLIneDateWiseEntry",
                    data: "{CompCode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNUmber) + ",Lineno:" + JSON.stringify(LineNo) + ",FDate:" + JSON.stringify(FromDate) +
                     ",PlanQty:" + JSON.stringify(PLnQty) + ",NoOP:" + JSON.stringify(NoOPerator) + ",NoHour:" + JSON.stringify(NoHour)
                     + ",Style:" + JSON.stringify(Style) + ",description:" + JSON.stringify(descriptionLinewiseentry) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        if (response.d != 0) {
                            alert("Record saved successfully !");
                            BindData();
                        }
                    }
                });
            });
            $("#BtnReset").click(function () {
                BindData();
            });

            $("#BtnGenCurvPlan").click(function () {
                GenerateLearningCurvLinePlan();
            });
        });
        function renumber_table(tableID) {
            $(tableID + " tr").each(function () {
                count = $(this).parent().children().index($(this)) + 1;

                ////This is the line I updated.
                $(this).find('.priority :input').val(count);

            });
        }
        function BindData() {
            var Style = $("#HStyle").val();

            $("#BtnOpenEditPopUp").show();
            $("#personDataTable").empty();
            var keyNumber = $("#HKeyNo").val();
            // var keyNumber = "15-8791";
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindData",
                contentType: "application/json; charset=utf-8",
                data: { KeyNO: JSON.stringify(keyNumber), Style: JSON.stringify(Style) },
                dataType: "json",
                async: false,
                success: function (response) {

                    if (response.d == "0") {

                        BindLearningPremises();
                        $("#TblBindLearningCurv").removeAttr('Style', 'Display');

                        if ($("#HCompcode").val() != "") {
                            GenerateLearningCurvLinePlan();
                        }

                        return;

                    }
                    $("#personDataTable").append(response.d);
                    showColumnCount();

                    // var x = $("#personDataTable").width();
                    //$("#TblHead").attr('width', x)

                    // $('.mainQty').attr('title').css('color', 'blue');
                },
                failure: function (errMsg) {
                    $('#personDataTable').text(errMsg);
                }
            });
        }
        function showColumnCount() {
            var numCols = $("#personDataTable").find('tr')[2].cells.length;

            for (var c = numCols - 3 ; c > 1; c = c - 4) {
                // MatchData(c);
                Merge(c);
            }
            Merge(1);
        }
        function Merge(Column_number_to_Merge) {

            $('#personDataTable').each(function () {

                // var Column_number_to_Merge = 1;

                // Previous_TD holds the first instance of same td. Initially first TD=null.
                var Previous_TD = null;
                var i = 1;
                $("tbody", this).find('tr').each(function () {
                    // find the correct td of the correct column
                    // we are considering the table column 1, You can apply on any table column
                    var Current_td = $(this).find('td:nth-child(' + Column_number_to_Merge + ')');



                    if (Previous_TD == null) {
                        // for first row
                        Previous_TD = Current_td;
                        i = 1;
                    }
                    else if (Current_td.text() == Previous_TD.text()) {
                        // the current td is identical to the previous row td
                        // remove the current td
                        Current_td.remove();
                        // increment the rowspan attribute of the first row td instance
                        Previous_TD.attr('rowspan', i + 1);
                        i = i + 1;
                    }
                    else {
                        // means new value found in current td. So initialize counter variable i
                        Previous_TD = Current_td;
                        i = 1;
                    }
                });


            });
        }
        function MatchData(Column_number_to_Merge) {

            $('#personDataTable').each(function () {

                // var Column_number_to_Merge = 1;
                debugger;
                // Previous_TD holds the first instance of same td. Initially first TD=null.
                var PreviousDate_TD = null;
                var PreviousQty_TD = null;
                var Previous_TD = null;
                var i = 1;
                $("tbody", this).find('tr').each(function () {
                    // find the correct td of the correct column
                    // we are considering the table column 1, You can apply on any table column
                    var CurrentDate_td = $(this).find('td:nth-child(1)');

                    var Current_td = $(this).find('td:nth-child(' + Column_number_to_Merge + ')');

                    var CurrentQty_td = $(this).find('td:nth-child(' + (Column_number_to_Merge + 1) + ')');

                    //alert(CurrentDate_td.text());

                    if (PreviousDate_TD == null) {
                        // for first row
                        Previous_TD = Current_td;
                        PreviousDate_TD = CurrentDate_td;
                        PreviousQty_TD = CurrentQty_td;
                        i = 1;
                    }
                    else if (CurrentDate_td.text() == PreviousDate_TD.text()) {

                        if (Current_td.text() == "") {

                            Current_td.text(Previous_TD.text());
                            CurrentQty_td.remove();
                            PreviousQty_TD.attr('rowspan', i + 1);
                            i = i + 1;
                        }

                        if (Current_td.text() != "" && Previous_TD.text() == "") {

                            var x = Current_td.clone().attr('style');
                            Previous_TD.attr('style', x)

                            x = CurrentQty_td.clone().attr('style');
                            PreviousQty_TD.attr('style', x)

                            Previous_TD.text(Current_td.text());
                            Previous_TD.removeAttr('class');

                            PreviousQty_TD.text(CurrentQty_td.text());
                            PreviousQty_TD.removeAttr('class');

                            CurrentQty_td.remove();
                            PreviousQty_TD.attr('rowspan', i + 1);
                            i = i + 1;
                        }

                    }
                    else {
                        // means new value found in current td. So initialize counter variable i
                        PreviousDate_TD = CurrentDate_td;
                        Previous_TD = Current_td;
                        PreviousQty_TD = CurrentQty_td;
                        i = 1;
                    }
                });


            });
        }
        // line, Compcode,KeyNumber
        function ImportGIMS(line, Compcode, KeyNumber, CTrl) {
            $("#HComcode").val(Compcode);
            $("#HLineNo").val(line);
            $("#HKEyNo").val(KeyNumber);

            $(CTrl).hide();

            Validate(CTrl);
        }
        function TrnsferIntoGims() {
            var Compcode = $("#HComcode").val();
            var line = $("#HLineNo").val();
            var KeyNumber = $("#HKEyNo").val();
            var Style = $("#HStyle").val();

            $.ajax({
                type: 'POST',
                url: URL + "/TransferToGIMS",
                data: "{LineNO:" + JSON.stringify(line) + ",Compcode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNumber) +
                    ",Style:" + JSON.stringify(Style) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d != 0) {
                        alert("Record saved successfully !");
                    }
                }
            });
        }
        function Validate(CTrl) {
            var Compcode = $("#HComcode").val();
            var line = $("#HLineNo").val();
            var KeyNumber = $("#HKEyNo").val();

            $.ajax({
                type: 'POST',
                url: URL + "/Validate",
                data: "{LineNO:" + JSON.stringify(line) + ",Compcode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNumber) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d == 0) {
                        alert("Data already exists !");
                    }
                    else {

                        $("#dialog").data("CTRL", CTrl.id);
                        $("#dialog").dialog("open");


                    }
                }
            });
        }
        function BindPopCompCode() {

            $('#DDLCompcode').find('option').remove();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindCompCode",

                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLCompcode').append($("<option selected='true'></option>").attr("value", "0").text("--Select-"));
                    $.each(response.d, function () {
                        $('#DDLCompcode').append($("<option></option>").attr("value", this.Compcode).text(this.Compcode));

                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function BindPopStyleKeyNo() {
            var KeyNo = $("#HKeyNo").val();
            $('#DDLStyle').find('option').remove();
            $('#DDLStyleLinewiseentry').find('option').remove();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindStyleKeyNo",

                contentType: "application/json; charset=utf-8",
                data: { KeyNo: JSON.stringify(KeyNo) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLStyle').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                    $('#DDLStyleLinewiseentry').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        $('#DDLStyle').append($("<option></option>").attr("value", this.KeyStyleID).text(this.StyleKey));
                        $('#DDLStyleLinewiseentry').append($("<option></option>").attr("value", this.KeyStyleID).text(this.StyleKey));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function BindPopDescript(KeyNUmber, Style) {

            var KeyStyle = $('#DDLStyle').find("option:selected").val().split('*');
            if (KeyNUmber == "")
                KeyNUmber = KeyStyle[0];
            if (Style == "")
                Style = KeyStyle[1];

            $('#DDLdescription').find('option').remove();
            $('#DDLdescriptionLinewiseentry').find('option').remove();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindDescript",
                contentType: "application/json; charset=utf-8",
                data: { KeyNo: JSON.stringify(KeyNUmber), Style: JSON.stringify(Style) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLdescription').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                    $('#DDLdescriptionLinewiseentry').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        $('#DDLdescription').append($("<option></option>").attr("value", this.KeyStyleID).text(this.StyleKey));
                        $('#DDLdescriptionLinewiseentry').append($("<option></option>").attr("value", this.KeyStyleID).text(this.StyleKey));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function BindPopLine() {

            var DDLCompcode = $('#DDLCompcode').find("option:selected");
            var SelCompcode = DDLCompcode.text();

            $('#DDLLine').find('option').remove();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindLineNo",

                contentType: "application/json; charset=utf-8",
                data: { CompCode: JSON.stringify(SelCompcode) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLLine').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        $('#DDLLine').append($("<option></option>").attr("value", this.Lineno).text(this.Lineno));

                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function AddLine() {

            var Compcode = $('#DDLCompcode').find("option:selected").text();
            var KeyStyle = $('#DDLStyle').find("option:selected").val().split('*');
            var DDLdescription = $('#DDLdescription').find("option:selected").val();
            //var KeyStyle = $('#DDLStyleLinewiseentry').find("option:selected").val().split('*');
            var KeyNUmber = KeyStyle[0];
            var Style = KeyStyle[1];

            var LineNo = $('#DDLLine').find("option:selected").val();
            var FromDate = $('#TxtFDate').val();
            var TODate = $('#TxtTDate').val();

            $.ajax({
                type: 'POST',
                url: URL + "/InsertLIne",
                data: "{CompCode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNUmber) + ",Lineno:" + JSON.stringify(LineNo)
                    + ",FDate:" + JSON.stringify(FromDate) + ",TDate:" + JSON.stringify(TODate) + ",Style:" + JSON.stringify(Style) + ",description:" + JSON.stringify(DDLdescription) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d != 0) {
                        alert("Record saved successfully !");
                        BindData();
                    }
                }
            });
        }

        function SaveAllLines() {

            var GridJdata = GetGridValue();

            $.ajax({
                type: 'POST',
                url: URL + "/InsertAlllineData",
                data: "{GridJdata:" + JSON.stringify(GridJdata) + ",MainKeyNo:" + JSON.stringify($("#HKeyNo").val()) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d != "") {
                        $('#TblAlert').find("tr").remove();

                        var strtable = "";
                        strtable += "<tr>";
                        strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold;width:80px;padding-left:5px'>Premises</td>";
                        strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold;width:80px;padding-left:5px'>Style</td>";
                        strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold;width:80px;padding-left:5px'>Key Number</td>";
                        strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold;width:80px;padding-left:5px'>Plan Date</td>";
                        strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold;width:80px;padding-left:5px'>Line</td>";
                        strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold;width:80px;padding-left:5px'></td>";
                        strtable += "</tr>";
                        var SpltRowVal = response.d.split('@');
                        if (SpltRowVal.length > 1) {
                            for (var i = 0; i < SpltRowVal.length; i++) {
                                var Colsplit = SpltRowVal[i].split('~');
                                strtable += "<tr>";
                                for (var j = 0; j < Colsplit.length; j++) {

                                    if (j == 3)
                                        strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: normal;width:156px;padding-left:5px'>";
                                    else
                                        strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: normal;width:80px;padding-left:5px'>";
                                    if (j == 2)
                                        strtable += '<a href="javascript:void(0);" onclick="OpenToEdit(\'' + Colsplit[j] + '\')">' + Colsplit[j] + '</a>';
                                    else
                                        strtable += Colsplit[j];
                                    strtable += "</td>";

                                }
                                var Compcode = Colsplit[0];
                                var KeyNo = Colsplit[2];
                                var PlanDate = Colsplit[3];
                                var Line = Colsplit[4];
                                if (Colsplit.length > 1) {
                                    strtable += "<td  style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: normal;width:80px;padding-left:5px'>";
                                    strtable += '<a href="javascript:void(0);" onclick="DeletePlanConfirm(\'' + Compcode + '\',\'' + KeyNo + '\',\'' + PlanDate + '\',\'' + Line + '\')">Delete</a>';
                                    strtable += "</td>";
                                }

                                strtable += "</tr>";
                            }
                            $("#TblAlert").append(strtable);

                            $("#DivAlertDialog").dialog({
                                autoOpen: true,
                                modal: true,
                                draggable: false,
                                resizable: false,
                                position: ['center', 'center'],
                                show: 'blind',
                                hide: 'blind',
                                width: 420,
                                title: 'Planning already exists',

                            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


                        }
                        else {
                            alert(response.d);
                        }

                    }
                    else {
                        alert("Record saved Sucessfully !");
                        BindData();
                    }
                }
            });
        }

        function DeletePlanConfirm(Compcode, KeyNo, PlanDate, Lineno) {
            $("#dialogDeleteExistingPlan").data('Compcode', Compcode);
            $("#dialogDeleteExistingPlan").data('KeyNumber', KeyNo);
            $("#dialogDeleteExistingPlan").data('PlanDate', PlanDate);
            $("#dialogDeleteExistingPlan").data('Lineno', Lineno);
            $("#dialogDeleteExistingPlan").dialog('open');
        }
        function OpenToEdit(KeyNo) {
            window.open("/Production/Report/LinePlan/LinePlanEdit.aspx?KeyNumber=" + KeyNo + "", "_blank", "directories=no,titlebar=no,toolbar=no,location=no,status=no,menubar=no,scrollbars=no,resizable=no,top=500,left=500,width=800,height=600");
        }

        function DeletePlan(Compcode, KeyNo, PlanDate, Lineno) {
            var Compcode = Compcode;
            var KeyNumber = KeyNo;
            var PlanDate = PlanDate;
            var Lineno = Lineno;
            var Style = $("#HStyle").val();

            $.ajax({
                type: 'POST',
                url: URL + "/DeleteOldPlan",
                data: "{CompCode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNumber) + ",PlanDate:" + JSON.stringify(PlanDate) +
                    ",Lineno:" + JSON.stringify(Lineno) + ",Style:" + JSON.stringify(Style) +

                    "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d != 0) {
                        alert("Existing plan Deleted  successfully !");
                        $("#DivAlertDialog").dialog('close');
                    }
                }
            });

        }

        function GetGridValue() {

            var GridJdata = new Array();

            var row = 1, col = 0, ncol = 0;
            var Arrindex = 0;

            var numCols = $("#personDataTable").find('tr')[2].cells.length;
            var PlanDate = "";
            $("tr").each(function (rowindex) {

                for (col = 1; col <= numCols;) {

                    var KeyGGStyle = $('#TextQty' + row + '-' + col).attr("data-tooltip");
                    var Key_Number = "", Style = "", description = "";
                    if (typeof KeyGGStyle !== "undefined") {
                        var KeyStyle = KeyGGStyle.split('*');
                        Key_Number = KeyStyle[0];
                        Style = KeyStyle[1];
                        description = KeyStyle[2];
                    }

                    var QtyVal = $('#TextQty' + row + '-' + col).val();
                    col += 1;
                    var CompCode = $('#TxtOP' + row + '-' + col).attr("title");
                    var OpVal = $('#TxtOP' + row + '-' + col).val();
                    col += 1;
                    var LineNo = $('#TxtHR' + row + '-' + col).attr("title");

                    var HOurVal = $('#TxtHR' + row + '-' + col).val();
                    var HEff = $('#TxtEff' + row + '-' + col).val();

                    if ($('#LblPlanDate' + row).text() != "")
                        PlanDate = $('#LblPlanDate' + row).text();

                    //alert(PlanDate);
                    if (typeof QtyVal === "undefined") {
                        QtyVal = 0;
                    }

                    if (typeof OpVal === "undefined") {
                        OpVal = 0;
                    }
                    if (typeof HOurVal === "undefined") {
                        HOurVal = 0;
                    }

                    if (QtyVal != '0') {
                        GridJdata[Arrindex] = {
                            "KeyNumber": Key_Number
                            , "Quantity": QtyVal
                            , "NoOperator": OpVal
                            , "NoHour": HOurVal
                            , "CompCode": CompCode
                            , "Lineno": LineNo
                            , "PlanDate": PlanDate
                            , "Eff": HEff
                            , "Style": Style
                            , "description": description
                        }
                        Arrindex += 1;
                    }
                    col += 1;
                }
                row++;
            });

            return GridJdata;
        }

        function ValidateOperatorHour() {

            var GridJdata = new Array();

            var row = 1, col = 0, ncol = 0;
            var Arrindex = 0;

            var numCols = $("#personDataTable").find('tr')[2].cells.length;

            var CheckOp = 1;
            var CheckHour = 1;
            var Checkeff = 1;

            $("tr").each(function (rowindex) {

                for (col = 1; col <= numCols;) {


                    var QtyVal = $('#TextQty' + row + '-' + col).val();

                    if (typeof QtyVal !== "undefined" && $("#TextQty" + row + '-' + col).prop('disabled') != true) {

                        var Key_Number = $('#TextQty' + row + '-' + col).attr("data-tooltip");

                        col += 1;
                        var CompCode = $('#TxtOP' + row + '-' + col).attr("title");
                        var OpVal = $('#TxtOP' + row + '-' + col).val();
                        col += 1;
                        var LineNo = $('#TxtHR' + row + '-' + col).attr("title");

                        var HOurVal = $('#TxtHR' + row + '-' + col).val();

                        //var effVal = $('#TxtEff' + row + '-' + col).val();

                        var PlanDate = $('#LblPlanDate' + row).text();


                        if (typeof QtyVal === "undefined") {
                            QtyVal = 0;
                        }

                        if (typeof OpVal === "undefined") {
                            OpVal = 0;
                        }
                        if (typeof HOurVal === "undefined") {
                            HOurVal = 0;
                        }
                        //if (typeof effVal === "undefined") {
                        //    effVal = 0;
                        //}


                        if (QtyVal != "" && QtyVal != "0") {

                            if (OpVal == "" || OpVal == "0") {
                                CheckOp = 0;
                                $('#TxtOP' + row + '-' + (col - 1)).css('border', '2px solid red');
                            }
                            else
                                $('#TxtOP' + row + '-' + (col - 1)).css('border', '');

                            if (HOurVal == "" || HOurVal == "0") {
                                CheckHour = 0;
                                $('#TxtHR' + row + '-' + col).css('border', '2px solid red');
                            }
                            else
                                $('#TxtHR' + row + '-' + col).css('border', '');

                            //if (effVal == "" || effVal == "0") {
                            //    Checkeff = 0;
                            //    $('#TxtEff' + row + '-' + col).css('border', '2px solid red');
                            //}
                            //else
                            //    $('#TxtEff' + row + '-' + col).css('border', '');
                        }
                    }
                    col += 1;
                }
                row++;
            });

            if (CheckOp == 1 && CheckHour == 1)
                return true;
            else
                return false;

        }
        function ChangePlan(Ctrl, ColNo, ClsNo) {

            $("#dialogCopyRows").data("ColNo", ClsNo);
            $("#dialogCopyRows").data("ClsNo", ClsNo);

            var row = 1;
            var FirstOpVal = 0;
            var AllOpVal = 1;
            var CheckOp = 0;
            var ExistVal = 0;
            $('#personDataTable tr').each(function () {

                AllOpVal = $('#TxtOP' + row + "-" + ClsNo).val();
                FirstOpVal = $('#TxtOP' + 1 + "-" + ClsNo).val();


                row += 1;
                if (typeof AllOpVal !== "undefined") {

                    if (AllOpVal != 0 && AllOpVal != "") {
                        CheckOp += 1;
                        if (ExistVal == "0")
                            ExistVal = AllOpVal;
                    }

                    return;
                }

            });

            if (CheckOp > 1)
                $("#dialogCopyRows").dialog("open");
            else
                $('.Operator' + ClsNo).val(ExistVal);



        }
        function ChangeHour(Ctrl, ColNo, ClsNo) {


            $("#dialogCopyRowsHour").data("ColNo", ClsNo);
            $("#dialogCopyRowsHour").data("ClsNo", ClsNo);

            var row = 1, HOurVal = 0;


            var row = 1;
            var FirsthourVal = 0;
            var AllHRVal = 0;
            var CheckHR = 0;
            var ExistVal = 0;
            $('#personDataTable tr').each(function () {


                AllHRVal = $('#TxtHR' + row + "-" + ClsNo).val();
                FirsthourVal = $('#TxtHR' + 1 + "-" + ClsNo).val();

                row += 1;
                if (typeof AllHRVal !== "undefined")
                    if (AllHRVal != 0 && AllHRVal != "") {
                        CheckHR += 1;
                        if (ExistVal == "0")
                            ExistVal = AllHRVal;
                    }

                return;


            });

            if (CheckHR > 1)
                $("#dialogCopyRowsHour").dialog("open");
            else
                $('.HourNo' + ClsNo).val(ExistVal);




        }
        function validateQtyKeyWise(Ctrl, Key_Number, row, col) {


            var currQty = 0;
            var CurrVal = $(Ctrl).val().toUpperCase();
            if (CurrVal.indexOf("L") > -1) {
                $(Ctrl).val('LS');
            }
            else
                currQty = $(Ctrl).val();
            col = col + 2;
            $.ajax({
                type: 'POST',
                url: URL + "/ValidateOrderQty",
                data: "{KeyNo:" + JSON.stringify(Key_Number) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {

                    var TotQty = TotalQtyKeyWise(Key_Number);
                    // if (TotQty > parseFloat(response.d)) {

                    //     //  alert('Qty can`t more than order Qty!' + ' Order Qty:' + response.d + ' Total Qty:' + TotQty + '=' + (response.d - (TotQty - currQty)));

                    //     alert('Total Plan Qty:' + TotQty + '\n' + 'Can`t be greater than Order Qty:' + response.d + '\n----------------------\n' + 'Bal Qty:' + (response.d - (TotQty - currQty)));
                    //     $(Ctrl).val(0);

                    //     $('#TxtEff' + row + '-' + col).val(0);
                    // }
                    //else
                    // {
                    //      SetEffWiseData(row, col , 1);
                    // }


                }
            });




        }
        function TotalQtyKeyWise(KeyNO) {
            var row = 1, col = 1;

            var sumQty = 0;
            var numCols = $("#personDataTable").find('tr')[2].cells.length;

            $('#personDataTable tr').each(function () {

                for (col = 1; col < numCols;) {

                    var Key_Number = $('#TextQty' + row + '-' + col).attr("data-tooltip");
                    if (KeyNO == Key_Number) {
                        var QtyVal = $('#TextQty' + row + '-' + col).val();

                        if (QtyVal != "LS")
                            sumQty += parseFloat(QtyVal);
                    }
                    col += 3;
                }
                row++;
            });

            return sumQty;

        }
        function CallCurrTD(row, col) {
            $('#TextQty' + row + '-' + col).val(0);
            $('#TextQty' + row + '-' + col).hide();
            $('#SPN' + row + '-' + col).hide();
            $('#SpnOrdQty' + row + '-' + col).hide();
            col++;
            $('#TxtOP' + row + '-' + col).hide();
            col++;
            $('#TxtHR' + row + '-' + col).hide();
            $('#TxtEff' + row + '-' + col).hide();


            //$('#TextQty' + row + '-' + col).closest("tr").hide();
        }
        function AddLinewiseLine(Compcode, LineNo, Style, col) {

            $("#HColNO").val(col);

            $("#HCurrentCompcode").val(Compcode);
            $("#HCurrentLineno").val(LineNo);
            $("#LblPlanline").text(LineNo);
            $("#LblPlanCompcode").text(Compcode);


            $("#TxtPlanQtyLineWiseentry").val("0");
            $("#TxtOpQtyLineWiseEntry").val("0");
            $("#TxtHourLineWiseEntry").val("0");
            BindPopStyleKeyNo();


            $('#TxtPlanDateEntry').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            if (Style != "")
                $("#DDLStyleLinewiseentry option:contains(" + Style + ")").attr('selected', true);
            //  $("#DDLStyleLinewiseentry").text(Style).attr("selected", "selected");
            $("#TxtPlanDateEntry").datepicker("disable");

            var KeyStyle = $('#DDLStyleLinewiseentry').find("option:selected").val().split('*');
            BindPopDescript(KeyStyle[0], KeyStyle[1]);

            $("#DialogDateLineWiseEntry").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                width: 300,

            });

            $("#DialogDateLineWiseEntry").dialog("open");
            $("#TxtPlanDateEntry").datepicker("enable");


        }
        var Del = 0;
        function DeleteLinewiseLine(Col) {
            if (Del == 0) {

                var row = 1;
                $("#BtnOpenEditPopUp").hide();
                $('#personDataTable tr').each(function () {

                    $('#SPN' + row + '-' + Col).removeClass('hide');
                    $('#SPN' + row + '-' + Col).addClass('close');
                    row++;
                });
                Del = 1;
            }
            else {
                var row = 1;
                $("#BtnOpenEditPopUp").show();
                $('#personDataTable tr').each(function () {

                    $('#SPN' + row + '-' + Col).removeClass('close');
                    $('#SPN' + row + '-' + Col).addClass('hide');
                    row++;

                });
                Del = 0;
            }

        }
        function ValidateDuplicatePlanDate(CheckDate, LineNo) {

            var row = 1;
            var checkTable = true;
            $('#personDataTable tr').each(function () {
                var PlanDate = $('#LblPlanDate' + row).text();
                var Col = $("#HColNO").val();
                var TxtQty = $("#TextQty" + row + "-" + Col).val();

                var PlanDate = $('#LblPlanDate' + row).text();


                CheckDate = CheckDate.replace("-", " ").replace("-", " ");


                if (PlanDate == CheckDate && typeof TxtQty !== "undefined") {
                    alert("Record already exists again this plan date");
                    checkTable = false;

                }


                row++;
            });
            return checkTable;
        }
        function RefreshCurrCol() {
            BindData();
        }
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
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
        function BindLearningPremises() {
            GetLearningCurvBalQty();

            $('#DDLLearningPremises').find('option').remove();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindLearningPremises",

                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLLearningPremises').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        $('#DDLLearningPremises').append($("<option></option>").attr("value", this.CompCode).text(this.Premises));

                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function BindLearningDesc(Compcode) {

            $('#DDLLearningLCDesc').find('option').remove();

            var KeyNo = $("#HKeyNo").val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindLearningDesc",

                contentType: "application/json; charset=utf-8",
                data: { Compcode: JSON.stringify(Compcode), KeyNo: JSON.stringify(KeyNo) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLLearningLCDesc').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        $('#DDLLearningLCDesc').append($("<option></option>").attr("value", this.LC_ID).text(this.LCDescription));

                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

            BindLineNo(Compcode);
        }

        function BindLineNo(Compcode) {

            $('#DDLLineNo').find('option').remove();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindLearningLinenO",

                contentType: "application/json; charset=utf-8",
                data: { Compcode: JSON.stringify(Compcode) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLLineNo').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                    $.each(response.d, function () {
                        $('#DDLLineNo').append($("<option></option>").attr("value", this.Id).text(this.Line));

                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function OpenActPlanedReport(Key_No, LineNO, Compcode) {

            window.open("ActVsPlanedSL.aspx?Key_number=" + Key_No + "&Lineno=" + LineNO + "&Compcode=" + Compcode + "", "_blank", "toolbar=yes,scrollbars=yes,resizable=yes,top=500,left=500,width=500,height=600");
        }
        function UpdateRecordFR(Compcode, Line, Style, Col) {
            $("#DialogImportAppend").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                //  width: 400,

                buttons: {
                    "Ok": function () {
                        ImportAppend(Compcode, Line, Style, Col);

                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");



                    }
                }
            });



            $("#DialogImportAppend").dialog("open");
        }
        function ImportAppend(Compcode, Line, Style, Col) {
            var Compcode = Compcode;
            var line = Line;
            var KeyNumber = $("#HKeyNo").val();
            var RdImport = $("input[name='RdImport']:checked").val();
            var Style = $("#HStyle").val();

            $.ajax({
                type: 'POST',
                url: URL + "/ImportAppend",
                data: "{LineNO:" + JSON.stringify(line) + ",Compcode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNumber) +
                    ",TransferType:" + JSON.stringify(RdImport) + ",Style:" + JSON.stringify(Style) +

                    "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d != 0) {
                        BindData();
                        alert("Record updated successfully !");

                    }
                }
            });
        }

        function ReplicateOperator(RowNo, ColsNo, currVal) {


            var CurrOp = $("#TxtOP" + RowNo + '-' + ColsNo).val();
            if (CurrOp > 90) {
                alert('Can`t enter more than 90 operator !!');
                $("#TxtOP" + RowNo + '-' + ColsNo).val(90);
                SetEffWiseData(RowNo, ColsNo + 1, 0);
                return;
            }

            $('#personDataTable tr').each(function () {
                var nextRow = RowNo + 1;
                var NextVal = $("#TxtOP" + nextRow + '-' + ColsNo).val();

                var isDisabled = $("#TxtOP" + nextRow + '-' + ColsNo).prop('disabled');

                if ((NextVal == "" || NextVal == "0" || typeof NextVal === "undefined") && isDisabled != true) {
                    $("#TxtOP" + nextRow + '-' + ColsNo).val(currVal);
                }
                else {
                    return false;
                }

                RowNo += 1;

            });
            SetEffWiseData(RowNo, ColsNo + 1, 0);


        }
        function ReplicateHour(RowNo, ColsNo, currVal) {
            var CurrHour = $("#TxtHR" + RowNo + '-' + ColsNo).val();

            if (CurrHour > 16) {
                alert('Can`t enter more than 16 Hour !!');
                $("#TxtHR" + RowNo + '-' + ColsNo).val(16);
                SetEffWiseData(RowNo, ColsNo, 0);
                return;
            }


            $('#personDataTable tr').each(function () {
                var nextRow = RowNo + 1;
                var NextVal = $("#TxtHR" + nextRow + '-' + ColsNo).val();
                var isDisabled = $("#TxtHR" + nextRow + '-' + ColsNo).prop('disabled');
                if ((NextVal == "" || NextVal == "0" || typeof NextVal === "undefined") && isDisabled != true) {
                    $("#TxtHR" + nextRow + '-' + ColsNo).val(currVal);
                }
                else {
                    return false;
                }

                RowNo += 1;

            });

            SetEffWiseData(RowNo, ColsNo, 0);
        }

        function GenerateLearningCurvLinePlan() {

            var Compcode = $('#DDLLearningPremises').find("option:selected").val();
            var LineNo = $('#DDLLineNo').find("option:selected").text();
            if ($("#HCompcode").val() != "") {
                Compcode = $("#HCompcode").val();
                LineNo = $("#HLine").val();
            }

            var Desc = $('#DDLLearningLCDesc').find("option:selected").val();
            var SMV = $("#TxtSMV").val();
            var Hour = $("#TxtHour").val();
            var Operator = $("#TxtOp").val();

            var StartDate = $("#TxtStartDate").val();
            var BalQty = $("#TxtBalQty").val();
            var CurrPlan = $("#TxtCurrPlan").val();
            var Key = $("#HKeyNo").val();
            var Style = $("#HStyle").val();

            $.ajax({
                type: 'GET',
                url: URL + "/GenerateLearningCurvPlan",
                data: {
                    Key: JSON.stringify(Key), Compcode: JSON.stringify(Compcode), Desc: JSON.stringify(Desc), SMV: JSON.stringify(SMV), Hour: JSON.stringify(Hour), Operator: JSON.stringify(Operator), LineNo: JSON.stringify(LineNo), StartDate: JSON.stringify(StartDate), BalQty: JSON.stringify(BalQty)
                    , CurrPlan: JSON.stringify(CurrPlan), Style: JSON.stringify(Style)
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d != 0) {
                        alert("Record Saved successfully !");
                        $("#TblBindLearningCurv").css('display', 'none');
                        BindData();


                    }
                }
            });
        }

        function GetLearningCurvBalQty() {

            var KeyNo = $("#HKeyNo").val();
            var Style = $("#HStyle").val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/GetLarningCurvBAlQty",

                contentType: "application/json; charset=utf-8",
                data: { KeyNo: JSON.stringify(KeyNo), Style: JSON.stringify(Style) },
                dataType: "json",
                async: false,
                success: function (response) {
                    var BalQtySMV = response.d.toString().split('@');

                    $("#TxtBalQty").val(BalQtySMV[0]);
                    $("#TxtCurrPlan").val(BalQtySMV[0]);
                    $("#TxtSMV").val(BalQtySMV[1]);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function EffChange(Row, Col, CurrCtrl) {
            SetEffWiseData(Row, Col, 3);
        }

        function SetEffWiseData(Row, Col, CtrlIndex) {
            var QtyCol = Col - 2;
            var OpCol = Col - 1;

            var PlanQty = $("#TextQty" + Row + "-" + QtyCol).val();
            var Hour = $("#TxtHR" + Row + "-" + Col).val();
            var OP = $("#TxtOP" + Row + "-" + OpCol).val();

            var SMV = $("#TxtEff" + Row + "-" + Col).attr('title');
            var Eff = $("#TxtEff" + Row + "-" + Col).val();

            if (CtrlIndex == 1) {
                CalEff(Row, Col, OP, Hour, SMV, PlanQty);
            }
            else if (CtrlIndex == 3) {
                CalPlanQty(Row, Col, OP, Hour, SMV, Eff);
            }
            else {
                if (Eff == 0 && Eff == "")
                    CalEff(Row, Col, OP, Hour, SMV, PlanQty);
                else
                    CalPlanQty(Row, Col, OP, Hour, SMV, Eff);

            }
        }

        function CalEff(Row, Col, OP, Hour, SMV, PlanQty) {
            var opDayWork = (parseFloat(OP) * parseInt(Hour) * 60);
            var DayCapacity = opDayWork / SMV;
            var Curreff = ((PlanQty * 100) / DayCapacity).toFixed(0);
            // $("#TxtEff" + Row + "-" + Col).val(Curreff);
        }

        function CalPlanQty(Row, Col, OP, Hour, SMV, Eff) {
            var opDayWork = (parseFloat(OP) * parseInt(Hour) * 60);
            var DayCapacity = opDayWork / SMV;
            var DayProductivity = ((DayCapacity * Eff) / 100).toFixed(0);
            // $("#TextQty" + Row + "-" + QtyCol).val(DayProductivity);
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HComcode" />
        <input type="hidden" id="HLineNo" />
        <input type="hidden" id="HStyle" />
        <%--        <input type="hidden" id="HKEyNo" />--%>
        <input type="hidden" id="HKeyNo" />
        <div id="DivAlertDialog" style="display: none">
            <table id="TblAlert" border="1" cellpadding="0" cellspacing="0">
            </table>
        </div>
        <div id="dialog" title="" style="display: none">
            Are you sure transfer to GIMS ?
        </div>
        <div>
            <table id="TblHead">
                <tr>
                    <td align="right">
                        <input type="button" id="BtnReset" value="Refresh" class="Button" />
                        <input type="button" id="BtnOpenEditPopUp" value="Add Line" class="Button" />
                        <input type="button" id="BtnSave" value="Save" class="Button" />
                    </td>
                </tr>
            </table>

            <table id="personDataTable" border="1" cellpadding="2" cellspacing="2" style="border-collapse: collapse;">
            </table>
        </div>
        <div id="DialogEdit" title="" style="display: none;">
            <table width="100%" class="MainTableCss">
                <tr>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td>Premises</td>
                    <td>
                        <select id="DDLCompcode" class="DropDown"></select>
                    </td>
                </tr>
                <tr>
                    <td>Style</td>
                    <td>
                        <select id="DDLStyle" class="DropDown"></select>
                    </td>

                </tr>
                <tr>
                    <td>Description</td>
                    <td>
                        <select id="DDLdescription" class="DropDown"></select>
                    </td>

                </tr>
                <tr>
                    <td>Line</td>
                    <td>
                        <select id="DDLLine" class="DropDown"></select>
                    </td>


                </tr>
                <tr>
                    <td>From Date</td>
                    <td>
                        <input type="text" id="TxtFDate" class="TextBox" />
                    </td>
                </tr>
                <tr>
                    <td>To Date</td>
                    <td>
                        <input type="text" id="TxtTDate" class="TextBox" />
                    </td>

                </tr>

                <tr>
                    <td colspan="4" align="center">
                        <input type="button" id="BtnAddLine" value="Set" class="Button" />
                    </td>


                </tr>
            </table>
        </div>
        <div id="DialogDateLineWiseEntry" title="" style="display: none">
            <table class="MainTableCss">

                <tr>
                    <td colspan="2">Line No:
                        (
                        <label id="LblPlanline" style="font-weight: bold"></label>
                        )
                       &nbsp;Premises:&nbsp;
                      (<label id="LblPlanCompcode" style="font-weight: bold"></label>)
                    </td>
                </tr>

                <tr>
                    <td>Plan Date
                    </td>
                    <td>
                        <input type="text" id="TxtPlanDateEntry" />
                        <input type="hidden" id="HCurrentCompcode" />
                        <input type="hidden" id="HCurrentLineno" />
                        <input type="hidden" id="HColNO" />
                        <input type="hidden" id="HCompcode" />
                        <input type="hidden" id="HLine" />
                    </td>
                </tr>
                <tr>
                    <td>Style</td>
                    <td>
                        <select id="DDLStyleLinewiseentry" style="width: 144px; height: 24px"></select>
                    </td>
                </tr>
                <tr>
                    <td>Description</td>
                    <td>
                        <select id="DDLdescriptionLinewiseentry" class="DropDown"></select>
                    </td>
                </tr>
                <tr>
                    <td>Plan Qty</td>
                    <td>
                        <input type="text" id="TxtPlanQtyLineWiseentry" style="text-align: right; width: 40px" onkeypress="return restrictInput(this, event, integerOnly);" />
                    </td>
                </tr>
                <tr>
                    <td>No. Operator</td>
                    <td>
                        <input type="text" id="TxtOpQtyLineWiseEntry" style="text-align: right; width: 40px" onkeypress="return restrictInput(this, event, integerOnly);" />
                    </td>
                </tr>
                <tr>
                    <td>No. Hour</td>
                    <td>
                        <input type="text" id="TxtHourLineWiseEntry" style="text-align: right; width: 40px" onkeypress="return restrictInput(this, event, integerOnly);" />
                    </td>
                </tr>
                <tr>

                    <td colspan="2" align="center">
                        <input type="button" id="BtnSaveLine" value="Add" class="Button" />
                    </td>
                </tr>
            </table>
        </div>
        <table id="TblBindLearningCurv" style="display: none">
            <tr>
                <td style="font-family: Cambria; font-size: 15px">Premises</td>
                <td>
                    <select id="DDLLearningPremises" onchange="BindLearningDesc(this.value);" class="LearningCurvSelect">
                        <option value="0">-Select-</option>
                    </select>
                </td>
                <td style="font-family: Cambria; font-size: 15px"><a target="_blank" href="../../../Master/Learning_Curve/Learning_Curve.aspx">Learning Curve </a></td>
                <td>
                    <select id="DDLLearningLCDesc" class="LearningCurvSelect">
                        <option value="0">-Select-</option>
                    </select>
                </td>

                <td style="font-family: Cambria; font-size: 15px">SMV</td>
                <td>
                    <input type="text" id="TxtSMV" class="LearningCurvTextbox" value="0" onkeypress="return restrictInput(this, event, integerOnly);" onfocus="this.select();" /></td>

                <td style="font-family: Cambria; font-size: 15px">Hour</td>
                <td>
                    <input type="text" id="TxtHour" class="LearningCurvTextbox" value="12" onkeypress="return restrictInput(this, event, integerOnly);" onfocus="this.select();" /></td>
                <td style="font-family: Cambria; font-size: 15px">Operator</td>
                <td>
                    <input type="text" id="TxtOp" class="LearningCurvTextbox" value="40" onkeypress="return restrictInput(this, event, integerOnly);" onfocus="this.select();" /></td>

            </tr>

            <tr>
                <td style="font-family: Cambria; font-size: 15px">Line No.</td>
                <td>
                    <select id="DDLLineNo" class="LearningCurvSelect">
                        <option value="0">-Select-</option>
                    </select>
                </td>
                <td style="font-family: Cambria; font-size: 15px">Starting Date</td>
                <td>
                    <input type="text" id="TxtStartDate" class="LearningCurvNormalTextbox" style="cursor: pointer" onfocus="this.select();" />
                </td>

                <td style="font-family: Cambria; font-size: 15px">Bal Qty</td>
                <td>
                    <input type="text" id="TxtBalQty" class="LearningCurvTextbox" value="0" onkeypress="return restrictInput(this, event, integerOnly);" onfocus="this.select();" /></td>

                <td style="font-family: Cambria; font-size: 15px">Current Plan</td>
                <td>
                    <input type="text" id="TxtCurrPlan" class="LearningCurvTextbox" value="0" onkeypress="return restrictInput(this, event, integerOnly);" onfocus="this.select();" /></td>
                <td colspan="2" align="right">
                    <input type="button" id="BtnGenCurvPlan" class="Button" style="width: 120px" value="Generate Plan" />
                </td>
            </tr>
        </table>
        <div id="dialogCopyRows" title="" style="display: none">
            Do you want to overwrite ?
        </div>
        <div id="dialogCopyRowsHour" title="" style="display: none">
            Do you want to overwrite ?
        </div>
        <div id="DialogImportAppend" title="" style="display: none">
            <table>
                <tr>
                    <td>
                        <input type="radio" name="RdImport" id="RDImport" value="1" />
                        Complete Import from FR
               <br />
                        <input type="radio" name="RdImport" id="RDAppend" value="2" />
                        Append data from FR
                    </td>
                </tr>
            </table>
        </div>
        <div id="dialogDeleteExistingPlan" title="" style="display: none">
            Are you sure to delete Existing Plan ?
        </div>


    </form>
</body>
</html>
