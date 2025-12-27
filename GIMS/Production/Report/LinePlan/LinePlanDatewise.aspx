<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_LinePlanDateWise" Codebehind="LinePlanDatewise.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<script src="Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>


    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <%--    <link href="tablescroller.css" rel="stylesheet" />--%>




    <style type="text/css">
        .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default {
            font-weight: normal !important;
            color: #2e6e9e;
        }

        ul {
            list-style-type: none;
            margin: 0;
            padding: 0;
            width: 100%;
            background-color: #f1f1f1;
        }

        li a {
            display: block;
            color: #000;
            padding: 8px 16px;
            text-decoration: none;
        }

            /* Change the link color on hover */
            li a:hover {
                background-color: #555;
                color: white;
            }

        .ContextMenuStyle {
            display: none;
            font-family: Calibri;
            font-size: 11px;
            width: 400px;
            position: fixed;
            background-color: whitesmoke;
            height: 350px;
            padding-left: 10px;
            border-radius: 5px;
        }

        .borderT {
            border-top: solid;
        }

        .change {
            font-family: Calibri;
            font-size: 12px;
            width: 70px;
            border: 1px solid #14B8BD;
        }

        html, body {
            height: 100%;
            font-family: Calibri;
        }

        #wrapper:before {
            content: '';
            float: left;
            height: 100%;
        }

        #wrapper {
            height: 100%;
            overflow-y: hidden;
            overflow-x: hidden;
        }

        #content {
            position: relative;
            height: 600px;
            width: 150%;
        }

            #content:after {
                content: '';
                display: block;
                clear: both;
            }

        .scroll {
            position: absolute;
            height: 80%;
            width: 150%;
            overflow-y: auto;
        }

        .temp {
            height: 1000px;
        }

        /*#items {
            list-style: none;
        }*/

        /*#contextMenu {
            display: none;
            position: fixed;
            border: 1px solid grey;
            width: 150px;
            background-color: white;
            box-shadow: 2px 2px 1px grey;
        }*/

        /*#items li {
                list-style-type: none;
                border-bottom: 1px solid grey;
                border-bottom-style: dotted;
                padding: 10px;
                font-size: 14px;
            }

            #items :hover {
                background: #0070FF;
                color: white;
            }*/


        .boy {
            font-size: 10px;
            font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;
            margin: 0px;
            padding: 0px;
        }


        .trans {
            font-weight: bold;
            -ms-transform: rotate(270deg);
            -webkit-transform: rotate(270deg);
            transform: rotate(270deg);
            max-width: 60px;
        }

        .HasTD {
            background-image: url('../../../images/hash.JPG');
            background-position-x: right;
        }

        /*body {
            font-family: Helvetica,Arial,sans-serif;
        }*/

        .tooltips {
            position: relative;
            display: inline;
        }

            .tooltips span {
                position: absolute;
                width: 150px;
                color: #080808;
                background: #ffc;
                border: 2px solid #6D6D6D;
                height: 230px;
                line-height: 10px;
                /*text-align: center;*/
                visibility: hidden;
                border-radius: 6px;
            }

                .tooltips span:before {
                    content: '';
                    position: absolute;
                    top: 100%;
                    left: 30%;
                    margin-left: -12px;
                    width: 0;
                    height: 0;
                    border-top: 12px solid #6D6D6D;
                    border-right: 12px solid transparent;
                    border-left: 12px solid transparent;
                }

                .tooltips span:after {
                    content: '';
                    position: absolute;
                    top: 100%;
                    left: 30%;
                    margin-left: -8px;
                    width: 0;
                    height: 0;
                    border-top: 8px solid #ffc;
                    border-right: 8px solid transparent;
                    border-left: 8px solid transparent;
                }

        :hover.tooltips span {
            visibility: visible;
            opacity: 2.8;
            bottom: 20px;
            left: 30%;
            margin-left: -40px;
            z-index: 999;
        }


        .tooltipsTop {
            position: relative;
            display: inline;
        }

            .tooltipsTop span {
                position: absolute;
                width: 150px;
                color: #080808;
                background: #ffc;
                border: 2px solid #6D6D6D;
                height: 230px;
                line-height: 10px;
                /*text-align: center;*/
                visibility: hidden;
                border-radius: 6px;
            }

                .tooltipsTop span:before {
                    content: '';
                    position: absolute;
                    top: 30%;
                    left: 0;
                    margin-left: -12px;
                    width: 0;
                    height: 0;
                    border-top: 12px solid transparent;
                    border-bottom: 12px solid transparent;
                    border-right: 12px solid #6D6D6D;
                }

                .tooltipsTop span:after {
                    content: '';
                    position: absolute;
                    top: 30%;
                    left: 0%;
                    margin-left: -8px;
                    width: 0;
                    height: 0;
                    border-top: 8px solid transparent;
                    border-bottom: 8px solid transparent;
                    border-right: 8px solid #ffc;
                }

        :hover.tooltipsTop span {
            visibility: visible;
            opacity: 2.8;
            bottom: -150px;
            /*left: 50%;*/
            margin-left: 5px;
            z-index: 9999;
        }


        #toolTip {
            display: none;
            position: absolute;
            right: -250px;
            width: 200px;
            margin-top: -4px;
            border: 1px solid #c93;
            padding: 10px 12px;
            background-color: #ffc;
            font-size: 12px;
            font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;
        }

            #toolTip p {
                padding: 10px;
            }


        #tailShadow {
            background-color: transparent;
            width: 4px;
            height: 4px;
            position: absolute;
            top: 16px;
            left: -8px;
            z-index: -10;
            box-shadow: 0px 0px 8px 1px black;
            -moz-box-shadow: 0px 0px 8px 1px black;
            -webkit-box-shadow: 0px 0px 8px 1px black;
        }

        #tail1 {
            width: 0px;
            height: 0px;
            border: 10px solid;
            border-color: transparent #73a7f0 transparent transparent;
            position: absolute;
            top: 8px;
            left: -20px;
        }

        #tail2 {
            width: 0px;
            height: 0px;
            border: 10px solid;
            border-color: transparent #ffc transparent transparent;
            position: absolute;
            left: -18px;
            top: 8px;
        }

        .cDate {
            font-family: Calibri;
            width: 70px;
            border: 1px solid #86bce8;
            height: 22px;
            border-radius: 3px;
        }
    </style>

    <script type="text/javascript">



        var URL = "LinePlanDatewise.aspx";
        var StateData = [];

        $(function () {
            //  $(document).tooltip();
        });

        function _BindPremises() {
            var DDLCtrl = "DDLPremises";

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPremises",
                contentType: "application/json; charset=utf-8",
                data: {
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;


                    $("#" + DDLCtrl).igCombo({

                        dataSource: sou,
                        //width: "270px",
                        width: 180,
                        height: 28,
                        dropDownWidth: 150,
                        dropDownHeight: 150,
                        textKey: "DataValue",
                        valueKey: "DataId",
                        virtualization: true,
                        //headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
                        //footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Focus me...",
                        dropDownOrientation: "bottom",
                        multiSelection: {
                            enabled: true,
                            showCheckboxes: true,
                        },
                    });



                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        $(document).ready(function () {
            debugger;

            $('#txtFrom').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "-15");

            $('#txtTo').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "15");

            $('input[type=radio][name=Rdstyle]').change(function () {
                var Compcode = $("#TxtPlanCompcode").val();
                var Date = $("#TxtPlanDate").val();
                var Line = $("#TxtPlanLine").val();
                GetStyleBalPlan('', Compcode, Date, Line);
            });

            $(document).bind("contextmenu", function (e) {
                return false;
            });

            GenrateData();

            $('body').disableSelection();
            //$('#txtFrom').change(function () {
            //    GenrateData();
            //});

            //$('#txtTo').change(function () {
            //    GenrateData();
            //});

            $('#BtnShow').click(function () {
                GenrateData();
            });

            $('.special').hover(function () {
                $(this).next('.tooltip').show();
                $(this).next('.tooltip').
                  position({ at: 'bottom center', of: $(this), my: 'top' })
            });


            //$('.special').mouseout(function () {
            //  
            //});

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


            $("#dialogMerge").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                width: 550,
                buttons: {
                    "Confirm": function () {



                        var OverTime = $("input[name='OverTime']:checked").val();

                        if (OverTime == 0) {
                            var crid = $("#dialogMerge").data('crid');
                            var PreId = $("#dialogMerge").data('PreId');
                            var Reqhour = $("#dialogMerge").data('Reqhour');
                            MergeCellValue(PreId, crid, Reqhour);
                        }
                        else if (OverTime == 1) {
                            var NewStrip = $("#dialogMerge").data('NewStrip');
                            var PreStrip = $("#dialogMerge").data('PreStrip');
                            var MaxQty = $("#dialogMerge").data('MaxQty');
                            ExchangePlanData(NewStrip, PreStrip, MaxQty);
                        }



                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");

                    }
                }
            });
            $("#dialogConfirmBreakPickQty").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                buttons: {
                    "Ok": function () {
                        var NewStrip = $("#dialogConfirmBreakPickQty").data('NewDatastrip');
                        var PreStrip = $("#dialogConfirmBreakPickQty").data('PreDatastrip');
                        var ProdContiNue = $("input[name='ProdContiNue']:checked").val();
                        var PeakQty = $("#dialogConfirmBreakPickQty").data('PeakQty');
                        if (ProdContiNue == 0)
                            ExchangePlanData(NewStrip, PreStrip, PeakQty);
                        else if (ProdContiNue == 1)
                            ExchangePlanData(NewStrip, PreStrip, 0);



                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");

                    }
                }
            });


            $("#ImgUndo").click(function () {
                UndoPlanData();
            });
            $("#ImgRedu").click(function () {
                ReduPlanData();
            });

            function KeyPress(e) {
                var evtobj = window.event ? event : e

                if (evtobj.keyCode == 90 && evtobj.ctrlKey) {
                    UndoPlanData();
                }
                if (evtobj.keyCode == 89 && evtobj.ctrlKey) {
                    ReduPlanData();
                }

            }

            document.onkeydown = KeyPress;

            $("#BtnAddHourOp").click(function () {
                var CellData = $("#DialogAddHourOperator").data('CellData');

                var SplitData = CellData.split("~");

                var RowID = $("#DialogAddHourOperator").data('CellRow');
                var ColID = $("#DialogAddHourOperator").data('CellCol');

                var Qty = SplitData[0];
                var Color = SplitData[1];

                var Style = SplitData[2];

                var KeyNo = SplitData[3];

                var Hour = SplitData[4];

                var NewHour = $("#TxtChangeHour").val();
                var NewOP = $("#TxtChangeOperator").val();

                var Op = SplitData[5];
                var SMV = SplitData[6];

                var TooltipStrip = Qty + "~" + Color + "~" + Style + "~" + KeyNo + "~" + NewHour + "~" + NewOP + "~" + SMV + "~" + SplitData[7] + "~" + SplitData[8] + "~" + SplitData[9] + "~" + SplitData[10];

                $("#tbl-" + RowID + '-' + ColID).attr("data-tooltip", TooltipStrip);

                var tocol = $("#HeaderBind").find('tr')[1].cells.length;
                var Dtooptip = [];
                var PreStrip = [];
                for (var i = ColID; ((i <= tocol)) ; i++) {
                    if (typeof $("#tbl-" + RowID + '-' + i).attr("data-tooltip") !== 'undefined') {
                        Dtooptip = $("#tbl-" + RowID + '-' + i).attr("data-tooltip").split('~');
                    }
                    else {
                        Dtooptip = "A";
                    }
                    if (Dtooptip.length > 2) {
                        if (SplitData[3] != Dtooptip[3])
                            break;
                    }
                    if (Dtooptip == "")
                        break;
                    if (jQuery.inArray("#tbl-" + RowID + '-' + i, PreStrip) == -1 && Dtooptip[3] == SplitData[3] && $("#tbl-" + RowID + '-' + i).attr("data-tooltip") != 'Holiday' && typeof $("#tbl-" + RowID + '-' + i).attr("data-tooltip") !== 'undefined')
                        PreStrip.push("#tbl-" + RowID + '-' + i);
                }

                ExchangePlanData(PreStrip, PreStrip, parseInt($("#LblCurrQtyvalue").text()));
                $("#DialogAddHourOperator").dialog('close');



            });
        });
        var preid = "";
        function dragStart(event) {
            //preid = $("#" + event.target.id).parent().id;
            preid = $(event.target).parent();
            //alert(preid);
            event.dataTransfer.setData("Text", event.target.id);
        }
        function dragging(event) {
            //event.dataTransfer.setData("preid", event.target.id);

        }
        function allowDrop(event) {
            event.preventDefault();
        }
        function drop(event, id, Rowid, colid) {
            event.preventDefault();

            debugger;
            var prvid = preid.attr("id");
            var crid = id;

            if (prvid != crid) {

                var RowCol = prvid.split('-');
                var row = RowCol[1];
                var col = RowCol[2];
                var MaxQty = 0;
                var tocol = $("#HeaderBind").find('tr')[1].cells.length;

                var PreStrip = [];

                var Dtooptip = [];
                var Ptooptip = [];
                var Ctooptip = [];


                Dtooptip = $("#tbl-" + row + '-' + col).attr("data-tooltip").split('~');
                Ptooptip = $("#" + prvid).attr("data-tooltip").split('~');
                Ctooptip = $("#" + crid).attr("data-tooltip").split('~');


                var NewRowCol = crid.split('-');
                var Newrow = NewRowCol[1];
                var Newcol = NewRowCol[2];
                var Newtocol = document.getElementById('personDataTable').rows[1].cells.length;
                var NewStrip = [];
                var NewKey = "";

                for (var i = Newcol; (((Ptooptip[3] == NewKey || Ptooptip[3] == Ctooptip[3] || $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") == '' || $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") == 'Holiday' || (typeof $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") === 'undefined'))) && i > 1) ; i--) {
                    if (typeof $("#tbl-" + Newrow + '-' + (i - 1)).attr("data-tooltip") !== 'undefined' && $("#tbl-" + Newrow + '-' + (i - 1)).attr("data-tooltip") != 'Holiday')
                        if ($("#tbl-" + Newrow + '-' + (i - 1)).attr("data-tooltip").split('~').length > 1)
                            NewKey = ($("#tbl-" + Newrow + '-' + (i - 1)).attr("data-tooltip").split('~'))[3];
                    if (typeof $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") !== 'undefined' && $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") != 'Holiday') {
                        if (parseInt(($("#tbl-" + Newrow + '-' + i).attr("data-tooltip").split('~'))[0]) > MaxQty) {
                            MaxQty = ($("#tbl-" + Newrow + '-' + i).attr("data-tooltip").split('~'))[0];
                        }
                    }
                    if (i + 2 == Newcol && MaxQty == 0) {
                        break;
                    }
                }

                //alert(MaxQty);
                debugger;

                for (var i = col; ((i <= tocol)) ; i++) {
                    if (typeof $("#tbl-" + row + '-' + i).attr("data-tooltip") !== 'undefined') {
                        Dtooptip = $("#tbl-" + row + '-' + i).attr("data-tooltip").split('~');
                    }
                    else {
                        Dtooptip = "A";
                    }
                    if (Dtooptip.length > 2) {
                        if (Ptooptip[3] != Dtooptip[3])
                            break;
                    }
                    if (Dtooptip == "")
                        break;
                    if (jQuery.inArray("#tbl-" + row + '-' + i, PreStrip) == -1 && Dtooptip[3] == Ptooptip[3] && $("#tbl-" + row + '-' + i).attr("data-tooltip") != 'Holiday' && typeof $("#tbl-" + row + '-' + i).attr("data-tooltip") !== 'undefined')
                        PreStrip.push("#tbl-" + row + '-' + i);
                }

                var tempStyle = Ctooptip;
                for (var i = Newcol; (jQuery.inArray("#tbl-" + Newrow + '-' + i, PreStrip) != -1 || tempStyle[3] == Ptooptip[3] || $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") == '' || ($("#tbl-" + Newrow + '-' + i).attr("data-tooltip") == 'Holiday' || typeof $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") === 'undefined' && i <= Newtocol)) ; i++) {
                    if (jQuery.inArray("#tbl-" + Newrow + '-' + i, PreStrip) != -1 || jQuery.inArray("#tbl-" + Newrow + '-' + i, NewStrip) == -1 && $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") != 'Holiday' && typeof $("#tbl-" + Newrow + '-' + i).attr("data-tooltip") !== 'undefined') {
                        NewStrip.push("#tbl-" + Newrow + '-' + i);
                        tempStyle = $("#tbl-" + Newrow + '-' + i).attr("data-tooltip").split('~');
                    }
                }

                //   alert(PreStrip);
                //   alert(NewStrip);

                if (Ctooptip[3] == Ptooptip[3]) {

                    $("#lblOperatorHour").text(Ctooptip[5]);
                    $("#lblSMV").text(Ctooptip[6]);
                    $("#lblCurHour").text(Ctooptip[4]);

                    debugger;
                    var CurrQty = (parseFloat(Ctooptip[5]) * parseFloat(Ctooptip[4]) * 60) / parseFloat(Ctooptip[6]);
                    var Eff = (MaxQty / CurrQty) * 100;
                    var NewQty = parseInt(Ctooptip[0]) + parseInt(Ptooptip[0]);
                    var NewMin = NewQty * parseFloat(Ctooptip[6]);
                    var ReqMin = (NewMin / Eff) * 100;
                    var Reqhour = (ReqMin / 60) / parseFloat(Ctooptip[5]);

                    GetOperatorCost(Ctooptip[7], (parseInt(Ctooptip[4]) + parseInt(Ptooptip[4])), Reqhour, Ctooptip[5]);

                    $("#lblReqHour").text(Reqhour.toFixed(0));
                    $("#dialogMerge").data("crid", crid);
                    $("#dialogMerge").data("PreId", prvid);
                    $("#dialogMerge").data("NewStrip", NewStrip);
                    $("#dialogMerge").data("PreStrip", PreStrip);
                    $("#dialogMerge").data("MaxQty", MaxQty);
                    $("#dialogMerge").data("Reqhour", Reqhour);
                    $("#dialogMerge").dialog("open");


                }
                else {
                    if (MaxQty != "" && MaxQty != "0") {
                        $("#dialogConfirmBreakPickQty").data('NewDatastrip', NewStrip);
                        $("#dialogConfirmBreakPickQty").data('PreDatastrip', PreStrip);
                        $("#dialogConfirmBreakPickQty").data('PeakQty', MaxQty);
                        $("#dialogConfirmBreakPickQty").dialog("open");
                    }
                    else {
                        ExchangePlanData(NewStrip, PreStrip, 0);

                    }
                }


            }



            StateData.push($("#personDataTable").html());

            var i = $("#Hid").val();
            i = (parseInt(i) + 1);
            $("#Hid").val(i);

            // BindData();
            //InsertMovableData();
        }
        function ExchangePlanData(NewStrip, PreStrip, PeakQty) {

            if (PeakQty == 0) {
                for (var i = 0; i < NewStrip.length; i++) {

                    var crid = NewStrip[i];
                    var prvid = PreStrip[i];

                    var CurrData = $(crid).html();
                    var prData = $(prvid).html();

                    DataExchange(crid, prvid, CurrData, prData);
                }
            }
            else {
                var TransferQty = 0;
                for (var i = 0; i < PreStrip.length; i++) {
                    var CurrSpanId = $(PreStrip[i]).find('span').attr('id');
                    TransferQty += parseInt($("#" + CurrSpanId).text()) || 0;
                }

                for (var i = 0; i < NewStrip.length; i++) {
                    if (jQuery.inArray(NewStrip[i], PreStrip) == -1) {
                        var CurrSpanId = $(NewStrip[i]).find('span').attr('id');
                        TransferQty += parseInt($("#" + CurrSpanId).text()) || 0;
                    }
                }

                //  alert(TransferQty);

                var Qty = 0;

                var Cid;
                var lastId;
                var CStyle;
                var Cdatatooltip;
                var Cid = $(NewStrip[0]).attr('id').split('-');
                for (var i = Cid[2]; (i > 1) ; i--) {

                    if (typeof $("#tbl-" + Cid[1] + '-' + i).attr("data-tooltip") !== 'undefined' && $("#tbl-" + Cid[1] + '-' + i).attr("data-tooltip") != 'Holiday' && $("#tbl-" + Cid[1] + '-' + i).attr("data-tooltip") != '') {
                        var lastId = "#tbl-" + Cid[1] + '-' + i;
                        var CStyle = $(lastId).attr('style');
                        var Cdatatooltip = $(lastId).attr('data-tooltip').split('~');
                        break;
                    }

                }

                for (var i = 0; i < PreStrip.length; i++) {
                    var prvid = PreStrip[i];
                    var PreSpanId = $(prvid).find('span').attr('id');
                    $("#" + PreSpanId).text("");
                    $(prvid).removeAttr('data-tooltip');
                    $(prvid).attr('data-tooltip', "");
                    $(prvid).removeAttr('style');
                }

                debugger;
                for (var i = 0; i < NewStrip.length; i++) {
                    var crid = NewStrip[i];
                    var CurrData = $(crid).html();
                    if (TransferQty > PeakQty) {
                        Qty = PeakQty;
                        TransferQty = TransferQty - PeakQty;
                    }
                    else {
                        Qty = TransferQty;
                        TransferQty = 0;
                    }

                    if (Qty != 0) {
                        var PreSpanId = $(crid).find('span').attr('id');
                        $("#" + PreSpanId).text(Qty);
                        $(crid).removeAttr('data-tooltip');
                        $(crid).attr('data-tooltip', Qty + '~' + Cdatatooltip[1] + '~' + Cdatatooltip[2] + '~' + Cdatatooltip[3] + '~' + Cdatatooltip[4] + '~' + Cdatatooltip[5] + '~' + Cdatatooltip[6] + '~' + Cdatatooltip[7] + '~' + Cdatatooltip[8] + '~' + Cdatatooltip[9] + '~' + Cdatatooltip[10]);
                        $(crid).removeAttr('style');
                        $(crid).attr('style', CStyle);
                    }

                    //prData = $(prvid).html();


                    // DataExchange(crid, prvid, CurrData, prData);
                }
            }
        }
        function MergeCellValue(prvid, crid, Reqhour) {
            var Ctooptip = $("#" + crid).attr("data-tooltip").split('~');
            var PValue = $("#" + prvid).find('span').text();
            var CValue = $("#" + crid).find('span').text();
            var CurrSpanId = $("#" + crid).find('span').attr('id');
            var Hour = Ctooptip[4];
            var Opr = Ctooptip[5];
            var SMV = Ctooptip[6];
            var DayMinut = (Hour * Opr * 60);
            var DayQty = DayMinut / SMV;
            var totQty = parseInt(PValue) + parseInt(CValue);

            $("#" + CurrSpanId).text(totQty);
            var Newtooltip = Ctooptip[0] + '~' + Ctooptip[1] + '~' + Ctooptip[2] + '~' + Ctooptip[3] + '~' + Reqhour.toFixed(0) + '~' + Ctooptip[5] + '~' + Ctooptip[6] + '~' + Ctooptip[7] + '~' + Ctooptip[8] + '~' + Ctooptip[9] + '~' + Ctooptip[10];
            $("#" + crid).removeAttr('data-tooltip');
            $("#" + crid).attr('data-tooltip', Newtooltip);

            var CurrData = $("#" + crid).html();
            DataExchange(("#" + crid), ("#" + prvid), CurrData, "")
        }
        (function ($) {
            $.fn.disableSelection = function () {
                return this
                .attr('unselectable', 'on')
                .css('user-select', 'none')
                .css('-moz-user-select', 'none')
                .css('-khtml-user-select', 'none')
                .css('-webkit-user-select', 'none')

            };

            $.fn.enableSelection = function () {
                return this
                .attr('unselectable', '')
                .css('user-select', '')
                .css('-moz-user-select', '')
                .css('-khtml-user-select', '')
                .css('-webkit-user-select', '')
                .off('selectstart', false)
                .off('contextmenu', false)
                .off('keydown', false)
                .off('mousedown', false);
            };

        })(jQuery);
        function DataExchange(crid, prvid, CurrData, prData) {

            if (prData == "") {
                $(prvid).empty();
                $(prvid).removeAttr('data-tooltip');
                $(prvid).attr('data-tooltip', "");
                $(prvid).removeAttr('style');
            }
            else {
                $(crid).empty();
                $(prvid).empty();

                $(crid).append(prData);
                $(prvid).append(CurrData);


                var targetStyle = $(crid).attr("style");
                var CurrStyle = $(prvid).attr("style");

                var Currtooltip = $(prvid).attr("data-tooltip");
                var targettooltip = $(crid).attr("data-tooltip");



                $(crid).removeAttr('style');
                $(crid).attr('style', CurrStyle);

                $(crid).removeAttr('data-tooltip');
                $(crid).attr('data-tooltip', Currtooltip);

                $(prvid).removeAttr('style');
                $(prvid).removeAttr('data-tooltip');

                $(prvid).attr('style', targetStyle);
                $(prvid).attr('data-tooltip', targettooltip);

            }
        }
        function OnLoadCallEditMethod(FDate, TDate, FRKey) {
            debugger;
            //$("#HKeyNo").val(Key);
            $("#txtFrom").val(FDate);
            $("#txtTo").val(TDate);

            $("#FRKey").val(FRKey);
            _BindPremises();
        }
        function DivMouseOut(event) {
            var e = event.toElement || event.relatedTarget;
            if (e.parentNode.id == "div_CellClick") {
                return;
            }
            $("#div_CellClick").slideUp();
        }
        function MouseOut(id) {

            $("#TblStocKDet").empty();
        }
        function CloseBalePOpup() {
            $('.tooltip').hide();
        }
        function UndoPlanData() {
            var i = $("#Hid").val();
            i = parseInt(i) == 0 ? 0 : (parseInt(i) - 1);
            $("#Hid").val(i);

            $("#personDataTable").empty();
            $("#personDataTable").append(StateData[i]);
            showColumnCount();
        }
        function ReduPlanData() {
            var i = $("#Hid").val();
            i = (StateData.length - 1) == i ? i : (parseInt(i) + 1);
            $("#Hid").val(i);
            $("#personDataTable").empty();
            $("#personDataTable").append(StateData[i]);
            showColumnCount();
        }
        function GenrateData() {
            $("#Hid").val(0);
            StateData = [];
            //  var keyNumber = $("#HKeyNo").val();
            // var keyNumber = "15-8791";
            var FDate = $("#txtFrom").val();
            var TDate = $("#txtTo").val();
            var FRKey = $("#FRKey").val();
            if (FRKey != "") {
                $("#DivHeader").hide();
            }

            var Premises = GetSelectedItemfromDropDown('DDLPremises');

            $("#personDataTable").empty();
            $.ajax(
            {
                type: "GET",
                url: URL + "/GenrateData",
                contentType: "application/json; charset=utf-8",
                data: { FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate), FRKey: JSON.stringify(FRKey), Premises: JSON.stringify(Premises) },
                dataType: "json",
                async: false,
                success: function (response) {

                },
                failure: function (errMsg) {
                    $('#personDataTable').text(errMsg);
                }

            });
            BindData();
        }
        function BindData() {

            //  var keyNumber = $("#HKeyNo").val();
            // var keyNumber = "15-8791";
            var id = 1;//$("#Hid").val();
            var FDate = $("#txtFrom").val();
            var TDate = $("#txtTo").val();
            var Premises = GetSelectedItemfromDropDown('DDLPremises');

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindData",
                contentType: "application/json; charset=utf-8",
                data: { id: id, FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate), Premises: JSON.stringify(Premises) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $("#personDataTable").empty();
                    $("#HeaderBind").empty();
                    $("#personDataTable").append(response.d);
                    showColumnCount();
                    StateData.push(response.d);
                    BindDataHeader(1);

                },
                failure: function (errMsg) {
                    $('#personDataTable').text(errMsg);
                }
            });
        }
        function GetOperatorCost(CompCode, Chour, ReqHour, OP) {


            $.ajax(
            {
                type: "GET",
                url: URL + "/GetOperatorCost",
                contentType: "application/json; charset=utf-8",
                data: { Compcode: JSON.stringify(CompCode) },

                dataType: "json",
                async: false,
                success: function (response) {
                    var CurrCost = 8 * parseInt(response.d) * OP;
                    var OverTime1 = 0
                    $("#OPCost").val(response.d);
                    $("#lblCCost").text((Chour * parseInt(response.d) * OP).toFixed(0));
                    $("#lblECost").text((ReqHour * parseInt(response.d) * OP).toFixed(0));
                },
                failure: function (errMsg) {
                    $('#HeaderBind').text(errMsg);
                }
            });
        }
        function BindDataHeader(id) {
            //  var keyNumber = $("#HKeyNo").val();
            // var keyNumber = "15-8791";
            var FDate = $("#txtFrom").val();
            var TDate = $("#txtTo").val();
            var FRKey = $("#FRKey").val();
            var Premises = GetSelectedItemfromDropDown('DDLPremises');
            $("#HeaderBind").empty();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindDataHeader",
                contentType: "application/json; charset=utf-8",
                data: { ID: id, FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate), FRKey: JSON.stringify(FRKey), Premises: JSON.stringify(Premises) },

                dataType: "json",
                async: false,
                success: function (response) {
                    $("#HeaderBind").append(response.d);

                    var HeadWidth = $("#HeaderBind").width();
                    var ScreenWidth = screen.width;
                    if (parseInt(ScreenWidth) < parseInt(HeadWidth)) {
                        $("#wrapper").css("overflow-x", "Auto");
                    }


                },
                failure: function (errMsg) {
                    $('#HeaderBind').text(errMsg);
                }
            });
        }
        function showColumnCount() {
            var numCols = $("#personDataTable").find('tr')[2].cells.length;
            //alert('Total columns : ' + numCols);
            //for (var c = ((numCols - 1) * 2) ; c > 1; c = c - 2) {
            //for (var c = numCols - 1 ; c > 1; c = c - 2) {
            //    MatchData(c);
            //    Merge(c);
            //}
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

            $.ajax({
                type: 'POST',
                url: URL + "/TransferToGIMS",
                data: "{LineNO:" + JSON.stringify(line) + ",Compcode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNumber) + "}",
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
        function OpenlinePlanEdit(KeyNo, Compcode, Date, Line) {


            url = "../../../Production/Report/LinePlan/LinePlanEdit.aspx?KeyNumber=" + KeyNo + "&Compcode=" + Compcode + "&Date=" + Date + "&Line=" + Line + "";
            window.open(url, 'popup_window', 'width=800,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');

        }
        function AddTooltip(e, Row, Col) {
            GetStylePlan(Row, Col);
        }
        function CellClick(RowID, ColID, e) {

            // if (e.button == 2 || clik == 0) {
            //$("#contextMenu").css("left", e.pageX);
            //$("#contextMenu").css("top", e.pageY);
            //$("#contextMenu").fadeIn(500, startFocusOut());
            // alert("dds");

            if ($("#tbl-" + RowID + '-' + ColID).attr("data-tooltip") == '') {
                $("input[name=Rdstyle][value=" + 0 + "]").prop('checked', true);
                GetStyleBalPlan('', Compcode, Date, Line);
            }
            else {
                $("#div_CellClick").css({
                    position: "absolute",
                    top: e.pageY + "px",
                    left: (e.pageX) + "px"

                }).slideDown();
            }
        }
        function ContextMenu(RowID, ColID, e) {

            // if (e.button == 2 || clik == 0) {
            //$("#contextMenu").css("left", e.pageX);
            //$("#contextMenu").css("top", e.pageY);
            //$("#contextMenu").fadeIn(500, startFocusOut());
            // alert("dds");

            if ($("#tbl-" + RowID + '-' + ColID).attr("data-tooltip") == '') {
                $("input[name=Rdstyle][value=" + 0 + "]").prop('checked', true);
                GetStyleBalPlan('', Compcode, Date, Line);
            }
            else {
                $("#div_CellClick").css({
                    position: "absolute",
                    top: e.pageY + "px",
                    left: (e.pageX) + "px"

                }).slideDown();
            }
        }
        function MouseCouse(compcode, Lineno, Plandate, KeyNo, e) {
            // .outerWidth() takes into account border and padding.
            var width = e.pageY;
            //show the menu directly over the placeholder
            //url = "../../../Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNo + "";
            // window.open(url, 'popup_window', 'width=800,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        }
        function GetStylePlan(Row, Col) {
            var Strtable = "";
            var StrMenu = "";
            var Ctooptip = $("#tbl-" + Row + '-' + Col).attr("data-tooltip").split('~');

            $.ajax({
                type: 'GET',
                url: URL + "/GetStylePlanQty",
                data: { KeyNumber: JSON.stringify(Ctooptip[3]), Compcode: JSON.stringify(Ctooptip[7]), PDate: JSON.stringify($("#head-" + Col).attr("data-tooltip")), Line: JSON.stringify($("#tbl-" + Row + '-1').html()) },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $.each(response.d, function () {
                        $("#TblStyleTooltip").empty();
                        //Strtable = "<table style='width:1200px;font-weight:bold;background-color:" + Ctooptip[1] + "'><tr>";
                        Strtable = "<table style='width:1090px;font-weight:bold;'>   ";
                        Strtable += "<tr><td style='text-align:left;width:400px;'>";
                        Strtable += Ctooptip[7] + " / " + $("#head-" + Col).attr("data-tooltip") + " / " + $("#tbl-" + Row + '-1').html();
                        Strtable += "</td>";

                        var calQty = ((((Ctooptip[4] * Ctooptip[5] * 60) / Ctooptip[6]) * Ctooptip[8]) / 100).toFixed(0);
                        if ((calQty - Ctooptip[0]) >= 0) {
                            Strtable += "<td style='font-family: Calibri; font-size: 14px;background-color:lightgray;`text-align:left;width:430px' >  @ " + Ctooptip[8] + "% Eff capcity :" + calQty;
                            Strtable += ", Planned : " + Ctooptip[0] + ((calQty - Ctooptip[0]) == 0 ? " " : (" <span style='color:Red' > (-" + (calQty - Ctooptip[0]) + ") </span>  ")) + ", Actual : " + this.ActualProduction;
                            Strtable += " </td>";
                        }
                        else {
                            Strtable += "<td style='font-family: Calibri; font-size: 14px;background-color:lightgray;text-align:left;width:430px' > @ " + Ctooptip[8] + "% Eff capcity :" + calQty;
                            Strtable += ", Planned : " + Ctooptip[0] + " <span style='color:Green' > (+" + Math.abs(calQty - Ctooptip[0]) + ")</span>, Actual : " + this.ActualProduction + "   ";
                            Strtable += " </td> ";
                        }


                        Strtable += "</tr>";
                        Strtable += "<tr><td style='text-align:left;width:400px;'>";
                        Strtable += this.Buyer + " / #" + this.Style + " / " + this.Desc + " / " + this.ExfactoryDate + " / " + this.SMV + " / " + this.OrderQty + " / " + this.Key_Number;
                        Strtable += "</td>";


                        Strtable += " <td style='font-family: Calibri; font-size: 14px;background-color:rgb(179, 221, 253);text-align:right;width:120px' > #" + Ctooptip[9] + " </td> ";
                        Strtable += "</tr></table>";

                        StrMenu = " <ul>";
                        StrMenu += "<li><a href='javascript:void(0)' onclick='SelFRKey(\"" + Ctooptip[10] + "\",\"" + this.Key_Number + "\",0," + Row + "," + Col + ")'>Complete Style Plan</a></li> ";
                        StrMenu += "<li><a href='javascript:void(0)' onclick='SelFRKey(\"" + Ctooptip[10] + "\",\"" + this.Key_Number + "\",1," + Row + "," + Col + ")'>Style Detail</a></li>";
                        StrMenu += "<li><a href='javascript:void(0)' onclick='SelFRKey(\"" + Ctooptip[10] + "\",\"" + this.Key_Number + "\",2," + Row + "," + Col + ")'>Working Hours/Cost</a></li>";
                        StrMenu += "</ul>"
                    });
                    $("#TblStyleTooltip1").empty();
                    $("#TblStyleTooltip").append('<span>' + Strtable + '</span>');

                    $("#div_CellClick").empty();
                    $("#div_CellClick").append(StrMenu);


                },
                failure: function (errMsg) {
                    $("#TblStyleTooltip").empty();
                    Strtable = "<table style='width:100%;font-weight:bold;'><tr>";
                    Strtable += "<td style='text-align:left;'>";
                    Strtable += "</td></tr></table>";
                    $("#TblStyleTooltip").append('<span>' + Strtable + '</span>');
                }

            });
        }
        function OpenBalancePopup(Compcode, Date, Line) {

            $("input[name=Rdstyle][value=" + 0 + "]").prop('checked', true);
            GetStyleBalPlan('', Compcode, Date, Line);

            //if (e.button == 2) {
            //  $("#contextMenu").css("left", e.pageX);
            //$("#contextMenu").css("top", e.pageY);
            //$("#contextMenu").fadeIn(500, startFocusOut());
            //}



        }
        // function startFocusOut() {
        //   $("#contextMenu").live('mouseleave', function (e) {
        //    if (e.target != this) return;
        //   $(this).hide();
        //   });
        // }

        //  function Multisearch(e, ctrl, Compcode, Date, Line) {

        //   if (e.which == 13)
        //   GetStyleBalPlan($(ctrl).val(), Compcode, Date, Line);

        //  return false;
        //}

        function GetStyleBalPlan(SearchText, Compcode, Date, Line) {
            var Strtable = "";
            $("#TxtPlanCompcode").val(Compcode);
            $("#TxtPlanDate").val(Date);
            $("#TxtPlanLine").val(Line);

            var StyleFrStyle = 1;// $("input[name='Rdstyle']:checked").val();

            $("#DvPlanQtyDet").empty();

            Strtable += " <table style='width: 450px; height: 250px; border: 1px solid black;font-family: Calibri;font-size:11px'>";


            $.ajax({
                type: 'GET',
                url: URL + "/GetStyleBalQty",
                data: { FilterText: JSON.stringify(SearchText), StyleFrStyle: JSON.stringify(StyleFrStyle) },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $.each(response.d, function () {

                        Strtable += '<tr><td style="text-align:left;width:80px;"><a href="javascript:void(0)" onclick="OpenlinePlanEdit(\'' + this.FR_KEYNUMBER + '\',\'' + Compcode + '\',\'' + Date + '\',\'' + Line + '\');">' + this.FR_KEYNUMBER + '</a> </td>';
                        Strtable += '<td style="text-align:left;width:80px;"><a href="javascript:void(0)" onclick="OpenlinePlanEdit(\'' + this.KEY_NUMBER + '\',\'' + Compcode + '\',\'' + Date + '\',\'' + Line + '\');">' + this.Buyer + '</a> </td>';
                        Strtable += "<td style='text-align:left;width:80px; white-space:none;'>" + this.STYLENO + "</td>";
                        Strtable += '<td style="text-align:left;width:80px;"><a href="javascript:void(0)" onclick="OpenlinePlanEdit(\'' + this.KEY_NUMBER + '\',\'' + Compcode + '\',\'' + Date + '\',\'' + Line + '\');">' + this.KEY_NUMBER + '</a> </td>';
                        Strtable += "<td style='text-align:right;width:40px'>" + this.OrderQty + "</td>";
                        Strtable += "<td style='text-align:right;width:40px'>" + this.PlanQty + "</td>";
                        Strtable += '<td style="text-align:right;width:40px;"><a href="javascript:void(0)" onclick="OpenlinePlanEdit(\'' + this.KEY_NUMBER + '\',\'' + Compcode + '\',\'' + Date + '\',\'' + Line + '\');">' + this.BalQty + '</a> </td></tr>';



                    });
                    Strtable += "</Table>";
                    $("#DvPlanQtyDet").append(Strtable);

                    $("#DivBalance").dialog({
                        autoOpen: true,
                        modal: true,
                        draggable: false,
                        resizable: false,
                        position: ['center', 'center'],
                        closeOnEscape: true,
                        width: 425,
                        height: 320,
                        title: 'Pending Planning'

                    }).prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");
                }
            });
        }
        function GetValues() {

            var GridJdata = new Array();
            var RowLength = $('#personDataTable tr').length;
            var ColLength = $("#personDataTable").find('tr')[2].cells.length;
            var Rowdatastring = "";
            var Compcode = "";
            for (var i = 1; i < RowLength - 1; i++) {

                var CellData = $("#tbl-" + i + '-' + 0).attr("data-tooltip");
                if (CellData != Compcode && typeof CellData !== 'undefined')
                    Compcode = CellData;

                CellData = $("#tbl-" + i + '-' + 1).attr("data-tooltip");
                Rowdatastring += "'" + Compcode + "'" + '$' + "'" + CellData + "'";

                for (var j = 2; j < ColLength; j++) {

                    //Rowdatastring+=$("#personDataTable").find('tr')[2].attr("data-tooltip");
                    var CellData = $("#tbl-" + i + '-' + j).attr("data-tooltip");

                    Rowdatastring += '$' + "'" + CellData + "'";


                }
                Rowdatastring += '@';
            }
            return Rowdatastring;

        }
        var $dialog = "";
        function InsertMovableData() {
            var AllString = GetValues();

            $.ajax({
                type: 'POST',
                url: URL + "/MovableDataInsert",
                data: "{TableString:" + JSON.stringify(AllString) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d != 0) {
                        alert("Record saved successfully !");
                    }
                }
            });
        }
        function SelFRKey(FRKeyNO, KeyNo, OpenType, RowID, ColID) {
            //Complete Style Plan
            if (OpenType == 0) {
                var pathname = "http://" + window.location.host;
                var page = pathname + "//Production/Report/LinePlan/LinePlanDatewiseView.aspx?FRKey=" + FRKeyNO;
                $dialog = $('<div></div>')
                    .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                    .dialog({
                        autoOpen: true,
                        modal: true,
                        show: 'blind',
                        hide: 'scale',
                        minHeight: 500,
                        height: 500,
                        width: "90%",
                        title: "Line Plan",
                    });

                $dialog.dialog("open").prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");

                //window.open(page, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
            }
            else if (OpenType == 1) {//Style Detail
                var pathname = "http://" + window.location.host;
                var page = pathname + "//Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNo;
                $dialog = $('<div></div>')
                    .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                    .dialog({
                        autoOpen: true,
                        modal: true,
                        show: 'blind',
                        hide: 'scale',
                        minHeight: 500,
                        height: 500,
                        width: "60%",
                        title: "Style Detail",
                    });

                $dialog.dialog("open").prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");
            }
            else if (OpenType == 2) {//Working Hour
                $('.special').css('border', '');
                $("#tbl-" + RowID + '-' + ColID).css('border', '2px solid red');
                var CellData = $("#tbl-" + RowID + '-' + ColID).attr("data-tooltip");
                var SplitData = CellData.split("~");

                $("#TxtChangeHour").val(SplitData[4]);
                $("#TxtChangeOperator").val(SplitData[5]);
                $("#LblPreQtyvalue").text(SplitData[0]);
                $("#SMV").val(SplitData[6]);
                $("#EFF").val(SplitData[8]);
                GetOperatorCost(SplitData[7], SplitData[4], SplitData[4], 40);
                var OP = $("#OPCost").val();


                var Hour = parseInt($("#TxtChangeHour").val());
                var balH = 0;
                var cost = 0;
                if (Hour > 8) {
                    cost = (8 * parseInt($("#TxtChangeOperator").val()) * parseInt($("#OPCost").val()));
                    balH = Hour - 8;
                    if (balH > 0) {
                        cost += ((balH > 1 ? 2 : 1) * 2 * parseInt($("#TxtChangeOperator").val()) * parseInt($("#OPCost").val()));
                        balH = balH - 2;
                    }
                    if (balH > 0) {
                        cost += (balH * parseInt($("#TxtChangeOperator").val()) * parseInt($("#OPCost").val()));
                    }
                }
                else {
                    cost = Hour * parseInt($("#TxtChangeOperator").val()) * parseInt($("#OPCost").val());
                }
                $("#LblPreCostValue").text(cost);
                $("#LblPrePCSValue").text((cost / parseInt(SplitData[0])).toFixed(0));
                // $("#LblPreCostValue").text(parseInt(SplitData[4]) * parseInt(SplitData[5]) * parseInt(OP))

                $("#DialogAddHourOperator").data('CellData', CellData);
                $("#DialogAddHourOperator").data('CellRow', RowID);
                $("#DialogAddHourOperator").data('CellCol', ColID);



                $("#DialogAddHourOperator").dialog({
                    autoOpen: false,
                    modal: true,
                    draggable: false,
                    resizable: false,
                    position: ['center', 'center'],
                    show: 'blind',
                    hide: 'blind',
                    width: 510,
                }).prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");

                $("#LblPreQty").text('Qty');
                $("#LblPreCost").text('Cost');
                $("#TrCurrengtDet").css('display', 'none');

                $("#DialogAddHourOperator").dialog('open');
            }
            //var LastFR = $("#LastFR").val();
            //if (LastFR != "")
            //    $("." + LastFR).css("border", "1px solid");
            //$("#LastFR").val(KeyNO);
            //$("." + KeyNO).css("border", "2px solid red");
        }
        function AddHourChange() {
            $("#LblPreQty").text('Pre Qty');
            $("#LblPreCost").text('Pre Cost(@hour)');
            $("#TrCurrengtDet").css('display', '');
            OPCost();
        }
        function AddoperatorChange() {
            $("#LblPreQty").text('Pre Qty');
            $("#LblPreCost").text('Pre Cost(@hour)');
            $("#TrCurrengtDet").css('display', '');
            OPCost();
        }
        function OPCost() {
            var Hour = parseInt($("#TxtChangeHour").val());
            var balH = 0;
            var cost = 0;
            if (Hour > 8) {
                cost = (8 * parseInt($("#TxtChangeOperator").val()) * parseInt($("#OPCost").val()));
                balH = Hour - 8;
                if (balH > 0) {
                    cost += ((balH > 1 ? 2 : 1) * 2 * parseInt($("#TxtChangeOperator").val()) * parseInt($("#OPCost").val()));
                    balH = balH - 2;
                }
                if (balH > 0) {
                    cost += (balH * parseInt($("#TxtChangeOperator").val()) * parseInt($("#OPCost").val()));
                }
            }
            else {
                cost = Hour * parseInt($("#TxtChangeOperator").val()) * parseInt($("#OPCost").val());
            }
            $("#LblPCurrCostValue").text(cost);


            Hour = parseInt($("#TxtChangeHour").val()) * parseInt($("#TxtChangeOperator").val());
            var WithSMV = ((Hour * 60) / parseFloat($("#SMV").val()));
            var Qty = ((WithSMV * parseFloat($("#EFF").val())) / 100);
            $("#LblCurrQtyvalue").text(Qty.toFixed(0));

            $("#LblPCurrPCSValue").text((cost / Qty).toFixed(0));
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

    </script>

</head>
<body>
    <form id="form1" runat="server">

        <table style="font-weight: normal">
            <tr>
                <td style="width: 50px;">Premises:-
                </td>

                <td style="vertical-align: top">

                    <div id="DDLPremises"></div>
                </td>


                <td>From:-
                    <input type="text" id="txtFrom" class="cDate" />
                </td>
                <td>To:-
                    <input type="text" id="txtTo" class="cDate" />
                </td>


                <td style="width: 500px;">
                    <input type="button" id="BtnShow" class="btnNew" value="Show" />
                   
                </td>
                <td>
                     <img src="../../../images/Save-icon.png" width="35px" alt="Save" id="ImgSave" style="display:none;" title="Save Plan" />

                    <img src="../../../images/Redu.png" width="35px" alt="Undo moved data" id="ImgUndo" title="Undo moved plan" />
                    <img src="../../../images/Undo.png" width="35px" alt="Redu moved data" id="ImgRedu" title="Redu moved plan" />
                </td>
            </tr>
        </table>


        <%--      <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />--%>

        <%--        <div class="boy" id="DivHeader">
            From
            <asp:TextBox ID="txtFrom" runat="server" CssClass="change"></asp:TextBox>
            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtFrom" Format="dd-MMM-yyyy"></asp:CalendarExtender>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; To
            <asp:TextBox ID="txtTo" runat="server" CssClass="change"></asp:TextBox>
            <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
            <span style="padding-left: 700px">
              
            </span>

        </div>--%>



        <br />
        <input type="hidden" id="HComcode" />
        <input type="hidden" id="Hid" />
        <input type="hidden" id="HLineNo" />
        <input type="hidden" id="HKEyNo" />
        <%--    <input type="hidden" id="HFDate" />
        <input type="hidden" id="TFDate" />--%>
        <input type="hidden" id="FRKey" />

        <input type="hidden" id="OPCost" />
        <input type="hidden" id="SMV" />
        <input type="hidden" id="EFF" />

        <input type="hidden" id="TxtPlanCompcode" />
        <input type="hidden" id="TxtPlanDate" />
        <input type="hidden" id="TxtPlanLine" />

        <div id="dialog" title="" style="display: none">
            Are you sure transfer to GIMS ?
        </div>

        <div id="wrapper" style="height: 600px">
            <div id="Header" style="width: 150%;">
                <table id="TblStyleTooltipHead" style="font-family: Calibri; font-size: 11px; width: 100%">
                    <tr>
                        <td>
                            <table id="TblStyleTooltip" style="font-family: Calibri; font-size: 14px; width: 100%">
                            </table>
                        </td>


                    </tr>
                </table>
                <table id="HeaderBind" border="1" cellpadding="2" cellspacing="2" class="boy" style="border-collapse: collapse;">
                </table>
            </div>
            <div style="width: 10px"></div>
            <div id="content">
                <div class="scroll">
                    <div class="temp">
                        <table id="personDataTable" border="1" cellpadding="2" cellspacing="2" class="boy" style="border-collapse: collapse;">
                        </table>

                    </div>
                </div>
            </div>
        </div>
        <div id='contextMenu' class="ContextMenuStyle">
            <table style='width: 370px; border: 1px solid black; border-top: none; border-left: none; border-right: none'>

                <tr>
                    <td style='text-align: left; font-weight: bold' colspan="5">Pending Planning</td>
                    <td style='text-align: left; width: 40px; font-weight: bold'>
                        <input type='text' id='TxtMultiSearch' onkeypress='Multisearch(event,this);' /></td>
                </tr>
            </table>


            <table style='width: 370px; border: 1px solid black; border-top: none; border-left: none; border-right: none'>
                <tr>
                    <td style='text-align: left; width: 80px; font-weight: bold'>Buyer</td>
                    <td style='text-align: left; width: 90px; font-weight: bold'>STYLE#</td>
                    <td style='text-align: Center; width: 80px; font-weight: bold'>Key#</td>
                    <td style='text-align: right; width: 40px; font-weight: bold'>Order Qty </td>
                    <td style='text-align: right; width: 40px; font-weight: bold'>Plan Qty</td>
                    <td style='text-align: right; width: 40px; font-weight: bold'>Bal. Qty </td>
                </tr>
            </table>
            <div id="DivBalance">

                <%--      <table>
                    <tr>
                        <td style='font-family: Calibri; font-size: 11px'>
                            <input type='radio' id='RdstylePlan' name='Rdstyle' value='0' checked="checked" />
                            Style
                                  <input type='radio' id='RdFRstylePlan' name='Rdstyle' value='1' />
                            FR Style
                        </td>
                    </tr>
                </table>--%>

                <div id='DvPlanQtyDet' style='overflow-y: scroll; height: 250px'>
                </div>


            </div>

        </div>
        <div id="toolTip" class='tooltip' style="display: none">
            <div id="DvMain"></div>
            <div id="tailShadow"></div>
            <div id="tail1"></div>
            <div id="tail2"></div>
        </div>

        <div id="div_CellClick" style="display: none; background-color: white; border: 1px solid; width: 150px; height: 150px; font-size: 10px" onmouseleave="DivMouseOut(event)" contenteditable>
        </div>


        <div id="dialogMerge" title="" style="display: none; width: 500px">
            Are you sure to merge ?            
             <table style="font-family: Calibri; font-size: 12px; font-weight: bold; width: 500px">
                 <tr>
                     <td>&nbsp;</td>
                     <td>&nbsp;</td>
                     <td>&nbsp;</td>
                     <td>&nbsp;</td>
                 </tr>
                 <tr>
                     <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Operator :</td>
                     <td>
                         <label style="width: 40px; text-align: right" id="lblOperatorHour" />
                     </td>
                     <td>&nbsp; </td>
                     <td style="font-family: Calibri; font-size: 12px; font-weight: bold">SMV :</td>
                     <td>
                         <label style="width: 40px; text-align: right" id="lblSMV" />
                     </td>

                 </tr>
                 <tr>
                     <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Curr. Hour :</td>
                     <td>
                         <label style="width: 40px; text-align: right" id="lblCurHour" />
                     </td>
                     <td>&nbsp;</td>
                     <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Req. Hour :</td>
                     <td>
                         <label style="width: 40px; color: red; text-align: right" id="lblReqHour" />
                     </td>
                 </tr>
                 <tr>
                     <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Curr. Cost :</td>
                     <td>
                         <label style="width: 40px; text-align: right" id="lblCCost" />
                     </td>
                     <td>&nbsp;</td>
                     <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Ess. Cost :</td>
                     <td>
                         <label style="width: 40px; color: red; text-align: right" id="lblECost" />
                     </td>
                 </tr>
                 <tr>
                     <td style="font-family: Calibri; font-size: 12px; font-weight: bold" colspan="5">Complete Line
                          <input type="checkbox" name="CompleteLine" checked="checked" />
                         <input type="radio" name="OverTime" value="0" checked="checked" />With OverTime
                         <input type="radio" name="OverTime" value="1" />Continue
                     </td>
                 </tr>

             </table>

        </div>

        <div id="dialogConfirmMerge" title="" style="display: none">
            Are you sure to merge ?
        </div>



        <div id="dialogConfirmBreakPickQty" title="" style="display: none">
            <table>
                <tr>
                    <td>
                        <input type="radio" id="RdContinueprod" name="ProdContiNue" value="0" checked="checked" />Continue production in Line
                    </td>
                </tr>

                <tr>
                    <td>
                        <input type="radio" id="RdDisContinueprod" name="ProdContiNue" value="1" />Break production in Line
                    </td>
                </tr>
            </table>


        </div>
        <div id="DialogAddHourOperator" title="Change Hour/Operator" style="display: none">
            <center>
                <table width="480px">
                    <tr>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold;width:100px">Hour :</td>
                        <td style="font-family: Calibri; font-size: 12px;width:60px">                                                      
                            <input type="text" style="width: 20px; border: 1px solid black; text-align: right" id="TxtChangeHour" onkeyup="AddHourChange();" /></td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold;width:100px">Operator :</td>
                        <td style="width:60px">
                            <input type="text" style="width: 40px; border: 1px solid black; text-align: right" id="TxtChangeOperator" onkeyup="AddoperatorChange();"/></td>
                        <td></td>
                        <td></td>
                    </tr>

                    <tr>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                            <label id="LblPreQty">Qty :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:5px">
                            <label id="LblPreQtyvalue">0</label>
                        </td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                            <label id="LblPreCost"> Cost(@hour) :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:20px">
                            <label id="LblPreCostValue">0</label>
                        </td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                            <label id="LblPrePCS"> Cost(@PCS) :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:20px">
                            <label id="LblPrePCSValue">0</label>
                        </td>
                    </tr>
                    <tr id="TrCurrengtDet" style="display:none">
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                            <label id="LblCurrQty">Current Qty :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:5px">
                            <label id="LblCurrQtyvalue">0</label>
                        </td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold;">
                            <label id="LblPCurrCost">Cur. Cost(@hour) :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:20px">
                            <label id="LblPCurrCostValue">0</label>
                        </td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold;">
                            <label id="LblPCurrPCS">Cur. Cost(@PCS) :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:20px">
                            <label id="LblPCurrPCSValue">0</label>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="right" style="padding-right: 10px">
                            <input type="button" value="Ok" id="BtnAddHourOp" style="background-color: #1DADE6; border: 0px solid #1DADE6; width: 60px; height: 25px; border-radius: 5px" /></td>
                    </tr>
                </table>
            </center>
        </div>



    </form>
</body>
</html>
