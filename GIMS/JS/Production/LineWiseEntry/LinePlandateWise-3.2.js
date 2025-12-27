var URL = "LinePlanDatewise_Master.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var StateData = [];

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
                    headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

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


                $("#" + DDLCtrl).igCombo("selectAll");


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
$(document).ready(function () {
    $("#TxtglobalSearch").show();

    $('#txtFrom').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtTo').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "30");

    var dateToday = new Date();

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: dateToday,
        onSelect: function (selected) {
            $("#TxtToDate").datepicker("option", "minDate", selected)
        }
    }).datepicker("setDate", "0");

    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: dateToday,
        onSelect: function (selected) {
            $("#TxtFromDate").datepicker("option", "maxDate", selected)
        }
    }).datepicker("setDate", "0");

    $('input[type=radio][name=Rdstyle]').change(function () {
        var Compcode = $("#TxtPlanCompcode").val();
        var Date = $("#TxtPlanDate").val();
        var Line = $("#TxtPlanLine").val();
        GetStyleBalPlan('', Compcode, Date, Line);
    });
    $(document).bind("contextmenu", function (e) {
        return false;
    });

    $('body').disableSelection();

    $('#BtnShow').click(function () {
        //GenrateData();
        StateData = [];

        BindData('', '');
    });

    $('.special').hover(function () {
        $(this).next('.tooltip').show();
        $(this).next('.tooltip').
            position({ at: 'bottom center', of: $(this), my: 'top' });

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

    $("#dialogMerge").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        width: 550,
        buttons: {
            "Confirm": function () {

                var OverTime = $("input[name='OverTime']:checked").val();

                var SelStyleId = $("#dialogMerge").data('SelStyleId');
                var TdId = $("#dialogMerge").data('TdId');
                var TableId = $("#dialogMerge").data('TableId');

                var NewStrip = $("#dialogMerge").data('NewStrip');
                var PreStrip = $("#dialogMerge").data('PreStrip');
                var MaxQty = $("#dialogMerge").data('MaxQty');

                var crid = $("#dialogMerge").data('crid');
                var PreId = $("#dialogMerge").data('PreId');
                var Reqhour = $("#dialogMerge").data('Reqhour');

                if (OverTime == 0) {
                    var NNewStrip = [];
                    var NPreStrip = [];
                    MergeCellValue(PreId, crid, Reqhour, TdId, TableId, SelStyleId);

                    NNewStrip.push('#' + crid);
                    NPreStrip.push('#' + PreId);
                    PushDataTable(NNewStrip, NPreStrip);

                }
                else if (OverTime == 1) {

                    ExchangePlanData(NewStrip, PreStrip, 1, 0, TdId, TableId, SelStyleId);
                    PushDataTable(NewStrip, PreStrip);
                }


                $(this).dialog("close");
            },
            "Cancel": function () {
                $(this).dialog("close");

            }
        },
        title: 'Merge Plan...'

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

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

                var SelStyleId = $("#dialogConfirmBreakPickQty").data('SelStyleId');
                var TdId = $("#dialogConfirmBreakPickQty").data('TdId');
                var TableId = $("#dialogConfirmBreakPickQty").data('TableId');

                if (ProdContiNue == 0) {
                    ExchangePlanData(NewStrip, PreStrip, 0, 0, TdId, TableId, SelStyleId);
                }
                else if (ProdContiNue == 1) {
                    ExchangePlanData(NewStrip, PreStrip, 1, 0, TdId, TableId, SelStyleId);
                }


                PushDataTable(NewStrip, PreStrip);
                $(this).dialog("close");

            },
            "Cancel": function () {
                $(this).dialog("close");

            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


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

        var tocol = $("#personDataTable").find('tr')[1].cells.length;
        var Dtooptip = [];
        var PreStrip = [];
        for (var i = ColID; ((i <= tocol)); i++) {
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

        ExchangePlanData(PreStrip, PreStrip, parseInt($("#LblCurrQtyvalue").text()), 0, '#tbl-');
        $("#DialogAddHourOperator").dialog('close');



    });
    $(document).delegate("#DDL_Style", "igcomboselectionchanged", function (evt, ui) {
        var Style = GetSelectedItemfromDropDown('DDL_Style').replace(/,\s*$/, "").trim();
        var CompCode = GetSelectedItemfromDropDown('DDL_Premises').replace(/,\s*$/, "").trim();
        BindPopDescript(Style);
        BindPopKey_Number(Style, CompCode);

    });
    $(document).delegate("#DDL_Premises", "igcomboselectionchanged", function (evt, ui) {
        BindPopLine();
    });
    $('#BtnAddPlan').click(function () {
        //  var pathname = "http://" + window.location.host;
        // var page = pathname + "//Production/Report/LinePlan/LinePlanAdd.aspx?KeyNumber=";

        //window.open(page, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

        OpenPopUpLinePlanEdit('', '', 1, 0, 0);
        DisabledEnabledEditPlan(false);
    });
    $('#BtnAddLearningPlan').click(function () {
        OpenPopUpLinePlanEdit('', '', 2, 0, 0);
        DisabledEnabledEditPlan(false);
    });
    $('#TxtHour').keyup(function () {

        var SMV = $("#dlgAddEditPlan").data('SMV');
        var Hour = ($('#TxtHour').val().trim() == '' ? 0 : $('#TxtHour').val());
        var Eff = ($('#TxtEff').val().trim() == '' ? 0 : $('#TxtEff').val());
        var Opr = ($('#TxtOperator').val().trim() == '' ? 0 : $('#TxtOperator').val());
        if (Hour > 14) {
            alert('Hour can`t more than 14 !');
            $('#TxtHour').val(14);
            Hour = 14;
        }
        var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);
        $('#TxtPlanQty').val(NewPlanQty);

        var Per_HourCost = $("#dlgAddEditPlan").data('PerHourCost');
        var PerPCsCost = CalcOp_Cost(Hour, Opr, NewPlanQty, Per_HourCost);
        $('#LblPerPCSCost').text(PerPCsCost);
    });
    $('#TxtOperator').keyup(function () {

        var SMV = $("#dlgAddEditPlan").data('SMV');
        var Hour = ($('#TxtHour').val().trim() == '' ? 0 : $('#TxtHour').val());
        var Eff = ($('#TxtEff').val().trim() == '' ? 0 : $('#TxtEff').val());
        var Opr = ($('#TxtOperator').val().trim() == '' ? 0 : $('#TxtOperator').val());
        if (Hour > 14) {
            alert('Hour can`t more than 14 !');
            $('#TxtHour').val(14);
            Hour = 14;
        }

        var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);
        $('#TxtPlanQty').val(NewPlanQty);

        var Per_HourCost = $("#dlgAddEditPlan").data('PerHourCost');
        var PerPCsCost = CalcOp_Cost(Hour, Opr, NewPlanQty, Per_HourCost);
        $('#LblPerPCSCost').text(PerPCsCost);

    });
    $('#TxtEff').keyup(function () {

        var SMV = $("#dlgAddEditPlan").data('SMV');
        var Hour = ($('#TxtHour').val().trim() == '' ? 0 : $('#TxtHour').val());
        var Eff = ($('#TxtEff').val().trim() == '' ? 0 : $('#TxtEff').val());
        var Opr = ($('#TxtOperator').val().trim() == '' ? 0 : $('#TxtOperator').val());
        if (Hour > 14) {
            alert('Hour can`t more than 14 !');
            $('#TxtHour').val(14);
            Hour = 14;
        }

        var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);
        $('#TxtPlanQty').val(NewPlanQty);

        var Per_HourCost = $("#dlgAddEditPlan").data('PerHourCost');
        var PerPCsCost = CalcOp_Cost(Hour, Opr, NewPlanQty, Per_HourCost);
        $('#LblPerPCSCost').text(PerPCsCost);

    });
    $('#ImgPrint').click(function () {

        //  window.print();

        var strCss = '';

        strCss += '#wrapper:before {';
        strCss += '   content: "";';
        strCss += '   float: left;';
        strCss += '   height: 100%;';
        strCss += '   }';

        strCss += '#wrapper {';
        strCss += ' height: 100%;';
        strCss += ' overflow-y: hidden;';
        strCss += ' overflow-x: hidden;';
        strCss += ' }';

        strCss += '#content {';
        strCss += ' position: relative;';
        strCss += ' height: 600px;';
        strCss += ' width: 150%;';
        strCss += ' }';

        strCss += '#content:after {';
        strCss += ' content: "";';
        strCss += ' display: block;';
        strCss += ' clear: both;';
        strCss += ' }';

        strCss += '.scroll {';
        strCss += ' max-height: 490px;';
        strCss += ' width: 1250px;';
        strCss += ' overflow-y: auto;';
        strCss += ' }';

        strCss += '.temp {';
        strCss += ' height: 1000px;';
        strCss += ' }';
        strCss += ' .boy {';
        strCss += ' font-size: 10px;';
        strCss += ' font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;';
        strCss += ' margin: 0px;';
        strCss += ' padding: 0px;';
        strCss += ' }';


        strCss += ' .trans {';
        strCss += ' font-weight: bold;';
        strCss += ' writing-mode: vertical-lr;';
        strCss += ' -webkit-transform: rotate(-180deg);';
        strCss += ' -moz-transform: rotate(-180deg);';
        strCss += ' }';

        strCss += ' .HasTD {';
        strCss += ' background-image: url("../../../images/hash.JPG");';
        strCss += ' background-position-x: right;';
        strCss += ' }';

        strCss += ' .special {';
        strCss += ' cursor: pointer;';
        strCss += ' }';

        strCss += ' .tooltips {';
        strCss += ' position: relative;    ';
        strCss += ' display: block;';
        strCss += ' top: 0;';
        strCss += ' left: 0;';
        strCss += ' right: 0;';
        strCss += ' bottom: 0;';
        strCss += ' }';

        strCss += ' .tooltips span {';
        strCss += ' position: absolute;';
        strCss += ' width: 150px;';
        strCss += ' color: #080808;';
        strCss += ' background: #ffc;';
        strCss += ' border: 2px solid #6D6D6D;';
        strCss += ' height: 230px;';
        strCss += ' line-height: 10px;    ';
        strCss += ' visibility: hidden;';
        strCss += ' border-radius: 6px;';
        strCss += ' ';

        strCss += ' .tooltips span:before {';
        strCss += ' content: "";';
        strCss += ' position: absolute;';
        strCss += ' top: 100%;';
        strCss += ' left: 30%;';
        strCss += ' margin-left: -12px;';
        strCss += ' width: 0;';
        strCss += ' height: 0;';
        strCss += ' border-top: 12px solid #6D6D6D;';
        strCss += ' border-right: 12px solid transparent;';
        strCss += ' border-left: 12px solid transparent;';
        strCss += ' }';

        strCss += ' .tooltips span:after {';
        strCss += ' content: "";';
        strCss += ' position: absolute;';
        strCss += ' top: 100%;';
        strCss += ' left: 30%;';
        strCss += ' margin-left: -8px;';
        strCss += ' width: 0;';
        strCss += ' height: 0;';
        strCss += ' border-top: 8px solid #ffc;';
        strCss += ' border-right: 8px solid transparent;';
        strCss += ' border-left: 8px solid transparent;';
        strCss += ' }';

        strCss += '  :hover.tooltips span {';
        strCss += ' visibility: visible;';
        strCss += ' opacity: 2.8;';
        strCss += ' bottom: 20px;';
        strCss += ' left: 30%;';
        strCss += ' margin-left: -40px;';
        strCss += ' z-index: 999';
        strCss += ' }';


        strCss += ' .tooltipsTop {';
        strCss += '  position: relative;   ';
        strCss += ' display: block;';
        strCss += ' top: 0;';
        strCss += ' left: 0;';
        strCss += ' right: 0;';
        strCss += ' bottom: 0;';
        strCss += ' }';

        strCss += ' .tooltipsTop span {';
        strCss += ' position: absolute;';
        strCss += ' width: 150px;';
        strCss += ' color: #080808;';
        strCss += ' background: #ffc;';
        strCss += ' border: 2px solid #6D6D6D;';
        strCss += ' height: 230px;';
        strCss += ' line-height: 10px;    ';
        strCss += ' visibility: hidden;';
        strCss += ' border-radius: 6px;';
        strCss += ' }';

        strCss += ' .tooltipsTop span:before {';
        strCss += ' content: "";';
        strCss += ' position: absolute;';
        strCss += ' top: 30%;';
        strCss += ' left: 0;';
        strCss += ' margin-left: -12px;';
        strCss += ' width: 0;';
        strCss += ' height: 0;';
        strCss += ' border-top: 12px solid transparent;';
        strCss += ' border-bottom: 12px solid transparent;';
        strCss += ' border-right: 12px solid #6D6D6D;';
        strCss += ' }';

        strCss += '.tooltipsTop span:after {';
        strCss += '        content: "";';
        strCss += '        position: absolute;';
        strCss += '        top: 30%;';
        strCss += '        left: 0%;';
        strCss += '    margin-left: -8px;';
        strCss += '    width: 0;';
        strCss += '    height: 0;';
        strCss += '    border-top: 8px solid transparent;';
        strCss += '    border-bottom: 8px solid transparent;';
        strCss += '    border-right: 8px solid #ffc;';
        strCss += ' }';

        strCss += ' :hover.tooltipsTop span {';
        strCss += '     visibility: visible;';
        strCss += '     opacity: 2.8;';
        strCss += '     bottom: -150px;';
        strCss += '     margin-left: 5px;';
        strCss += '     z-index: 9999;';
        strCss += ' }';


        strCss += '  #toolTip {';
        strCss += '  display: none;';
        strCss += '  position: absolute;';
        strCss += '  right: -250px;';
        strCss += '  width: 200px;';
        strCss += '      margin-top: -4px;';
        strCss += '      border: 1px solid #c93;';
        strCss += '      padding: 10px 12px;';
        strCss += '      background-color: #ffc;';
        strCss += '      font-size: 12px;';
        strCss += '      font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;';
        strCss += '  }';

        strCss += '     #toolTip p {';
        strCss += ' padding: 10px;';
        strCss += '     }';


        strCss += ' #tailShadow {';
        strCss += '     background-color: transparent;';
        strCss += '     width: 4px;';
        strCss += '     height: 4px;';
        strCss += '     position: absolute;';
        strCss += '     top: 16px;';
        strCss += '     left: -8px;';
        strCss += '     z-index: -10;';
        strCss += '     box-shadow: 0px 0px 8px 1px black;';
        strCss += '     -moz-box-shadow: 0px 0px 8px 1px black;';
        strCss += '     -webkit-box-shadow: 0px 0px 8px 1px black;';
        strCss += ' }';

        strCss += '  #tail1 {';
        strCss += '  width: 0px;';
        strCss += '  height: 0px;';
        strCss += '  border: 10px solid;';
        strCss += '      border-color: transparent #73a7f0 transparent transparent;';
        strCss += '      position: absolute;';
        strCss += '      top: 8px;';
        strCss += '      left: -20px;';
        strCss += '  }';

        strCss += '  #tail2 {';
        strCss += '  width: 0px;';
        strCss += '  height: 0px;';
        strCss += '  border: 10px solid;';
        strCss += '      border-color: transparent #ffc transparent transparent;';
        strCss += '      position: absolute;';
        strCss += '      left: -18px;';
        strCss += '      top: 8px;';
        strCss += '  }';

        strCss += '  .cDate {';
        strCss += '      font-family: Calibri;';
        strCss += '      width: 70px;';
        strCss += '      border: 1px solid #86bce8;';
        strCss += '      height: 22px;';
        strCss += '      border-radius: 3px;';
        strCss += '  }';

        strCss += '  #personDataTable {';
        strCss += '      text-align: left;';
        strCss += '      position: relative;';
        strCss += '      border-collapse: collapse;';
        strCss += '  }';

        strCss += '     #personDataTable th, td {';
        strCss += ' padding: 0.25rem;';
        strCss += '     }';
        strCss += '     #personDataTable tr.red th {';
        strCss += '     }';
        strCss += '     #personDataTable tr.green th {';
        strCss += '     }';

        strCss += '     #personDataTable tr.purple th {';
        strCss += ' background: purple;';
        strCss += ' color: white;';
        strCss += '     }';

        strCss += ' #personDataTable thead {';
        strCss += ' background: #c0c0c0;';
        strCss += ' position: sticky;';
        strCss += ' top: 0;';
        strCss += '         box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.4);';
        strCss += '         z-index: 1;';
        strCss += '     }';

        strCss += '     #personDataTable th {';
        strCss += ' background: #c0c0c0;';
        strCss += '         box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.4);';
        strCss += '     }';

        strCss += ' .CHead {';
        strCss += '     font-family: Calibri;';
        strCss += '     font-weight: bold;';
        strCss += ' }';

        strCss += '.TxtSmall {';
        strCss += '    text-align: right;';
        strCss += '    width: 20px;';
        strCss += '    font-family: Calibri !important;';
        strCss += '    font-size: 12px !important;';
        strCss += '    display: inline;       ';
        strCss += ' } ';
        strCss += '.CoutDated::after {';
        strCss += '      content: "*";';
        strCss += '      color: red;';
        strCss += '      font-size:15px;';
        strCss += '  } ';
        strCss += '  .CAbouttoReach::after {';
        strCss += '      content: "#";';
        strCss += '      color: red;';
        strCss += '      font-size:12px;';

        strCss += '  }"';

        try {
            var oIframe = document.getElementById('print_frame');
            var oContent = document.getElementById('DVPrint').innerHTML;
            var oDoc = (oIframe.contentWindow || oIframe.contentDocument);
            if (oDoc.document) oDoc = oDoc.document;
            oDoc.write('<head><title>Line_Plan</title>');
            oDoc.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
            oDoc.write(strCss);
            oDoc.write('.anchertag {        text-decoration: none;color: black;}');
            oDoc.write('@media print { a[href] {  text-decoration: none;color: black;}    }');
            oDoc.write('</style>');

            oDoc.write('</head><body onload="this.focus(); this.print();">');
            oDoc.write(oContent + '</body>');
            oDoc.close();

        } catch (e) {
            self.print();
        }

    });
    $('#ChkRecalculate').change(function () {
        if ($(this).prop('checked')) {
            $('#TxtPlanQty').prop('disabled', true);
        }
        else {
            $('#TxtPlanQty').prop('disabled', false);
        }
    });
    $('#TxtCustomPlanQty').keyup(function () {
        var CustomPlanQty = parseInt(($('#TxtCustomPlanQty').val().trim() == '' ? '0' : $('#TxtCustomPlanQty').val()));
        var MovableQty = parseInt(($('#TxtMovableQty').val().trim() == '' ? '0' : $('#TxtMovableQty').val()));

        if (CustomPlanQty > MovableQty) {
            alert('Can`t enter more than Movable Qty !');
            $('#TxtCustomPlanQty').val(MovableQty);
            CustomPlanQty = MovableQty;
        }
        var CurrQty = parseInt($("#dialogMerge").data('CurrQty'));

        var SMV = $('#lblSMV').text();
        var Opr = $('#lblOperatorHour').text();
        var DEff = $("#dialogMerge").data('Eff');
        var TotalMove = CurrQty + CustomPlanQty;

        var Hour = ((TotalMove * SMV * 100) / (Opr * 60 * DEff)).toFixed(0);
        $('#TxtCustomHour').val(Hour);
    });
    $('#BtnCalculate').click(function () {
        $('#ChkRecalculate').prop('checked', false);

        var SMV = $("#dlgAddEditPlan").data('SMV');
        var Hour = parseInt($('#TxtHour').val().trim() == '' ? 0 : $('#TxtHour').val());
        var Eff = ($('#TxtEff').val().trim() == '' ? 0 : $('#TxtEff').val());
        var Opr = parseInt($('#TxtOperator').val().trim() == '' ? 0 : $('#TxtOperator').val());
        var NewPlanQty = parseInt($('#TxtPlanQty').val().trim() == '' ? 0 : $('#TxtPlanQty').val());
        Hour = (NewPlanQty * SMV * 100) / (Opr * 60 * Eff);
        $('#TxtHour').val(Hour.toFixed(0));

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
function drop(event, id, Rowid, colid, HourChange, TdId, TableId) {
    event.preventDefault();
    var SelStyleId = $('#HCurrStyleId').val();

    //alert(TdId)
    //alert(TableId)
    //var TdId = "#tbl-";
    //var TableId = "#personDataTable";

    $('#TxtCustomPlanQty').val(0);
    $('#TxtCustomHour').val(0);

    var prvid = preid.attr("id");
    var crid = id;

    if (prvid != crid || HourChange == 1) {

        var RowCol = prvid.split('-');
        var row = RowCol[1];
        var col = RowCol[2];
        var MaxQty = 0;
        var tocol = $(TableId).find('tr')[1].cells.length;

        var PreStrip = [];
        var Dtooptip = [];
        var Ptooptip = [];
        var Ctooptip = [];

        var DataToltip = $(TdId + row + '-' + col).attr("data-tooltip");

        Dtooptip = GetStyleTooltip(TdId + row + '-' + col).split('~');
        Ptooptip = GetStyleTooltip("#" + prvid).split('~');
        Ctooptip = GetStyleTooltip("#" + crid).split('~');

        var TargetStyle = "0";
        if (Ctooptip.length > 0 && Ctooptip != 0)
            TargetStyle = Ctooptip[3];

        var SourceStyle = "0";
        if (Ptooptip.length > 0 && Ptooptip != 0)
            SourceStyle = Ptooptip[3];

        var NewRowCol = crid.split('-');
        var Newrow = NewRowCol[1];
        var Newcol = NewRowCol[2];
        //var Newtocol = document.getElementById('personDataTable').rows[1].cells.length;
        var Newtocol = $(TableId).find('tr')[1].cells.length;

        var NewStrip = [];
        var NewKey = "";
        var NewStyle = "";

        for (var i = Newcol; ((((Ptooptip[3] == NewKey && Ptooptip[3] == NewStyle) || (Ptooptip[3] == Ctooptip[3] && Ptooptip[11] == Ctooptip[11]) || $(TdId + Newrow + '-' + i).attr("data-tooltip") == '' || $(TdId + Newrow + '-' + i).attr("data-tooltip") == 'Holiday' || (typeof $(TdId + Newrow + '-' + i).attr("data-tooltip") === 'undefined'))) && i > 1); i--) {
            if (typeof $(TdId + Newrow + '-' + (i - 1)).attr("data-tooltip") !== 'undefined' && $(TdId + Newrow + '-' + (i - 1)).attr("data-tooltip") != 'Holiday')
                if ($(TdId + Newrow + '-' + (i - 1)).attr("data-tooltip").split('~').length > 1) {
                    NewKey = ($(TdId + Newrow + '-' + (i - 1)).attr("data-tooltip").split('~'))[3];
                    NewStyle = ($(TdId + Newrow + '-' + (i - 1)).attr("data-tooltip").split('~'))[3];

                }
            if (typeof $(TdId + Newrow + '-' + i).attr("data-tooltip") !== 'undefined' && $(TdId + Newrow + '-' + i).attr("data-tooltip") != 'Holiday') {
                if (parseInt(($(TdId + Newrow + '-' + i).attr("data-tooltip").split('~'))[0]) > MaxQty) {
                    MaxQty = ($(TdId + Newrow + '-' + i).attr("data-tooltip").split('~'))[0];
                }
            }
            if (i + 2 == Newcol && MaxQty == 0) {
                break;
            }
        }


        for (var i = col; ((i <= tocol)); i++) {
            if (typeof $(TdId + row + '-' + i).attr("data-tooltip") !== 'undefined') {

                Dtooptip = '';
                Dtooptip = GetStyleTooltip(TdId + row + '-' + i).split('~');
            }
            else {
                Dtooptip = "A";
            }
            if (Dtooptip.length > 2) {
                if ((Ptooptip[3] != Dtooptip[3] && Ptooptip[11] != Dtooptip[11]))
                    break;
            }
            if (Dtooptip == "")
                break;

            if (jQuery.inArray(TdId + row + '-' + i, PreStrip) == -1 && (Dtooptip[3] == Ptooptip[3] && Dtooptip[11] == Ptooptip[11])
                && $(TdId + row + '-' + i).attr("data-tooltip") != 'Holiday'
                && typeof $(TdId + row + '-' + i).attr("data-tooltip") !== 'undefined')
                PreStrip.push(TdId + row + '-' + i);
        }

        var tempStyle = Ctooptip;
        for (var i = Newcol; i <= Newtocol; i++) {

            if ($(TdId + Newrow + '-' + i).attr("data-tooltip") != 'Holiday' &&
                typeof $(TdId + Newrow + '-' + i).attr("data-tooltip") !== 'undefined'
                //&& jQuery.inArray(TdId + Newrow + '-' + i, PreStrip) != -1
            ) {

                var Currtooltip = GetStyleTooltip(TdId + Newrow + '-' + i);

                if (jQuery.inArray(TdId + Newrow + '-' + i, PreStrip) != -1 || jQuery.inArray(TdId + Newrow + '-' + i, NewStrip) == -1

                    && $(TdId + Newrow + '-' + i).attr("data-tooltip") != 'Holiday'
                    && typeof $(TdId + Newrow + '-' + i).attr("data-tooltip") !== 'undefined'
                    && (
                        (Currtooltip.split('~')[3] == tempStyle[3] && Currtooltip.split('~')[11] == tempStyle[11])
                        || (Currtooltip.split('~')[3] == Ptooptip[3] && Currtooltip.split('~')[11] == Ptooptip[11])
                        || $(TdId + Newrow + '-' + i).attr("data-tooltip") == ''
                    )
                ) {

                    NewStrip.push(TdId + Newrow + '-' + i);
                    tempStyle = $(TdId + Newrow + '-' + i).attr("data-tooltip").split('~');

                }
                else {
                    break;
                }

            }

        }

        if (Ctooptip[3] == Ptooptip[3] && Ctooptip[11] == Ptooptip[11]) {

            if (HourChange == 1) {
                ExchangePlanData(NewStrip, PreStrip, 1, 1, TdId, TableId, SelStyleId);
                PushDataTable(NewStrip, PreStrip);
            }
            else {

                $("#lblOperatorHour").text(Ctooptip[5]);
                $("#lblSMV").text(Ctooptip[6]);
                $("#lblCurHour").text(Ctooptip[4]);

                var NewQty = parseInt(Ctooptip[0]) + parseInt(Ptooptip[0]);
                var Operator = parseFloat(Ctooptip[5]);
                var SMV = parseFloat(Ctooptip[6]);
                var Eff = parseFloat(Ctooptip[8]);
                var Hour = parseFloat(Ctooptip[4]);

                var Reqhour = (100 * SMV * NewQty) / (Operator * 60 * Eff);

                if (Reqhour == Infinity) {
                    Reqhour = Hour;
                }

                GetOperatorCost(Ctooptip[7], (parseInt(Ctooptip[4]) + parseInt(Ptooptip[4])), Reqhour, Ctooptip[5]);

                if (Reqhour > 14)
                    Reqhour = 14

                var arrCurr = crid.split('-');
                var PlanDate = $("#head-" + arrCurr[2]).attr("data-tooltip");
                var LineNo = $(TdId + arrCurr[1] + '-' + 1).attr("data-tooltip").split('~');

                $('#LblPlanDate').text(PlanDate);
                $('#LblLineNo').text(LineNo);

                $("#TxtCustomHour").val(Reqhour.toFixed(0));

                $("#dialogMerge").data("crid", crid);
                $("#dialogMerge").data("PreId", prvid);
                $("#dialogMerge").data("NewStrip", NewStrip);
                $("#dialogMerge").data("PreStrip", PreStrip);
                $("#dialogMerge").data("MaxQty", MaxQty);
                $("#dialogMerge").data("Reqhour", Reqhour);
                $("#dialogMerge").data('SelStyleId', SelStyleId);
                $("#dialogMerge").data('TdId', TdId);
                $("#dialogMerge").data('TableId', TableId);
                $("#dialogMerge").data('Eff', Eff);
                $("#dialogMerge").data('CurrQty', Ctooptip[0]);

                var TotalMoveQty = 0;
                for (var Q = 0; Q < PreStrip.length; Q++) {
                    var Ctrl = PreStrip[Q];

                    var ArrData = GetStyleTooltip(Ctrl).split('~');
                    TotalMoveQty += parseInt(ArrData[0]);

                }
                $('#TxtCustomPlanQty').val(TotalMoveQty);
                //Add Current Also
                var ArrCurrData = GetStyleTooltip('#' + crid).split('~');
                TotalMoveQty += parseInt(ArrCurrData[0]);

                $('#TxtMovableQty').val(TotalMoveQty);

                $("#dialogMerge").dialog("open");
            }

        }
        else {
            if (MaxQty != "" && MaxQty != "0") {
                $("#dialogConfirmBreakPickQty").data('NewDatastrip', NewStrip);
                $("#dialogConfirmBreakPickQty").data('PreDatastrip', PreStrip);
                $("#dialogConfirmBreakPickQty").data('PeakQty', MaxQty);
                $("#dialogConfirmBreakPickQty").data('SelStyleId', SelStyleId);
                $("#dialogConfirmBreakPickQty").data('TdId', TdId);
                $("#dialogConfirmBreakPickQty").data('TableId', TableId);

                $("#dialogConfirmBreakPickQty").dialog("open");
            }
            else {

                if ($("#" + prvid).attr("data-tooltip").split('@').length > 1 || (TargetStyle != "0" && SourceStyle != "0"))
                    ExchangePlanData(NewStrip, PreStrip, 1, 0, TdId, TableId, SelStyleId);
                else
                    ExchangePlanData(NewStrip, PreStrip, 0, 0, TdId, TableId, SelStyleId);

                PushDataTable(NewStrip, PreStrip);
            }
        }
    }
}
function SameStyleMatch(TD_ID, StyleId) {

    var arr = $(TD_ID).attr('data-tooltip').split('@');
    if (arr[0].split('~')[11] == StyleId)
        return true

    if (arr.length > 1) {
        if (arr[1].split('~')[11] == StyleId)
            return true;
    }

    return false;

}
function PushDataTable(NewStrip, PreStrip) {
    StateData.push($("#personDataTable").html());

    var i = $("#Hid").val();
    i = (parseInt(i) + 1);
    $("#Hid").val(i);

    HoldNstrip[CountN] = NewStrip;
    HoldOstrip[CountN] = PreStrip;
    CountN++;

    InsertMovableData(NewStrip, PreStrip);
}
function ExchangePlanData(NewStrip, PreStrip, PeakQty, HrChange, TdId, TableId, SelStyleId) {

    if (PeakQty == 0) {
        var Minlength = (NewStrip.length > PreStrip.length ? PreStrip.length : NewStrip.length);

        for (var i = 0; i < Minlength; i++) {

            var crid = NewStrip[i];
            var prvid = PreStrip[i];

            var CurrData = $(crid).html();
            var prData = $(prvid).html();

            DataExchange(crid, prvid, CurrData, prData);

        }
    }
    else {
        var TransferQty = 0;
        var ActTransferQty = 0;
        var BalTransferQty = 0;

        for (var i = 0; i < PreStrip.length; i++) {
            var Arrctrl = PreStrip[i].split('-');
            var Row = Arrctrl[1];
            var Col = Arrctrl[2];
            var CurrSpanId = "dragtarget" + Row + "-" + Col + "-" + SelStyleId + "";

            // var CurrSpanId = $(PreStrip[i]).find('span').attr('id');
            TransferQty += parseInt($("#" + CurrSpanId).text()) || 0;

            var crid = NewStrip[i];
            var prvid = PreStrip[i];
        }
        ActTransferQty = TransferQty;

        var TotalMoveQty = parseInt(($('#TxtCustomPlanQty').val().trim() == '' ? '0' : $('#TxtCustomPlanQty').val()));

        //If Custom Plan Qty is change then change it
        if (TotalMoveQty > 0) {
            TransferQty = TotalMoveQty;
        }
        BalTransferQty = ActTransferQty - TransferQty;

        //Also add Current Cell Qty Where we put The Qty
        for (var i = 0; i < NewStrip.length; i++) {
            var Arrctrl = NewStrip[i].split('-');
            var Row = Arrctrl[1];
            var Col = Arrctrl[2];
            var CurrSpanId = "dragtarget" + Row + "-" + Col + "-" + SelStyleId + "";

            //  var CurrSpanId = $(NewStrip[i]).find('span').attr('id');
            if (jQuery.inArray(NewStrip[i], PreStrip) == -1) {
                TransferQty += parseInt($("#" + CurrSpanId).text()) || 0;
            }
        }

        var Qty = 0;

        var Cid;
        var lastId;
        var CStyle;
        var Cdatatooltip;
        var Cid = $(NewStrip[0]).attr('id').split('-');

        for (var i = Cid[2]; (i > 1); i--) {

            if (typeof $(TdId + Cid[1] + '-' + i).attr("data-tooltip") !== 'undefined'
                && $(TdId + Cid[1] + '-' + i).attr("data-tooltip") != 'Holiday'
                && $(TdId + Cid[1] + '-' + i).attr("data-tooltip") != '') {

                var lastId = TdId + Cid[1] + '-' + i;
                var CStyle = $(lastId).attr('style');
                Cdatatooltip = $(lastId).attr('data-tooltip').split('~');
                break;
            }

        }

        var SourceID = PreStrip[0];

        if (typeof Cdatatooltip === 'undefined' || typeof lastId === 'undefined') {
            var lastId = SourceID;
            Cdatatooltip = $(lastId).attr('data-tooltip').split('~');
        }


        // var Key_Number = Cdatatooltip[3];
        var WorkingStrip = [];
        var CurrDays = 0;
        for (var i = 0; i < NewStrip.length && TransferQty > 0; i++) {

            var CtrlNew = NewStrip[i];
            WorkingStrip.push(CtrlNew);

            var CtrlNArr = CtrlNew.split('-');

            var Row = CtrlNArr[1];
            var Col = CtrlNArr[2];

            var MaxPlanQty = Cdatatooltip[0];
            if (SelStyleId != Cdatatooltip[11]) {
                MaxPlanQty = 0;
                HrChange = 0;
            }

            var Opr = Cdatatooltip[5];
            var SMV = Cdatatooltip[6];

            var Hour = ($('#TxtCustomHour').val().trim() == '' ? 0 : $('#TxtCustomHour').val());
            if (Hour == 0) {
                Hour = Cdatatooltip[4];
            }
            var Prlength = i >= PreStrip.length ? (PreStrip.length - 1) : i;
            if (HrChange == 1) {
                if ($("#ChkHourAll").prop('checked') || i == 0) {
                    Hour = $("#TxtHour").val();
                }
                else {
                    lastId = PreStrip[Prlength];
                    // Cdatatooltip = GetStyleTooltip(lastId).split('~');
                }
            }
            else {
                if ($(CtrlNew).attr('data-tooltip').split('~')[3] != Cdatatooltip[3]) {
                    lastId = PreStrip[Prlength];
                    // Cdatatooltip = GetStyleTooltip(lastId).split('~');
                }
            }

            CurrDays += 1;
            TransferQty = CalCulatePlanQty(Hour, Opr, SMV, TransferQty, lastId, Row, Col, TdId, TableId, SelStyleId, SourceID, MaxPlanQty, CurrDays);

        }

        TransferQty = TransferQty + BalTransferQty;

        CurrDays = 0;

        for (var i = 0; i < PreStrip.length; i++) {
            var prvid = PreStrip[i];

            if (jQuery.inArray(PreStrip[i], WorkingStrip) == -1) {

                if (TransferQty > 0) {

                    var CtrlNArr = prvid.split('-');
                    var Row = CtrlNArr[1];
                    var Col = CtrlNArr[2];

                    var Cdatatooltip = $(prvid).attr('data-tooltip').split('~');

                    var Hour = Cdatatooltip[4];
                    var Opr = Cdatatooltip[5];
                    var SMV = Cdatatooltip[6];

                    CurrDays += 1;

                    TransferQty = CalCulatePlanQty(Hour, Opr, SMV, TransferQty, prvid, Row, Col, TdId, TableId, SelStyleId, SourceID, 0, CurrDays);
                }
                else {

                    var Cdatatooltip = $(prvid).attr('data-tooltip').split('@');
                    if (Cdatatooltip.length > 1) {

                        // var SelStyleId = $('#HCurrStyleId').val();
                        var SecondStyleId = '';
                        var SecondKey_Number = '';
                        var SameStyleId = '';
                        var SameKey_Number = '';

                        if (Cdatatooltip[0].split('~')[11] == SelStyleId) {
                            $(prvid).attr('data-tooltip', Cdatatooltip[1]);
                            SameStyleId = Cdatatooltip[0].split('~')[11];
                            SameKey_Number = Cdatatooltip[0].split('~')[3];

                            SecondStyleId = Cdatatooltip[1].split('~')[11];
                            SecondKey_Number = Cdatatooltip[1].split('~')[3];
                        }

                        if (Cdatatooltip[1].split('~')[11] == SelStyleId) {
                            $(prvid).attr('data-tooltip', Cdatatooltip[0]);

                            SameStyleId = Cdatatooltip[1].split('~')[11];
                            SameKey_Number = Cdatatooltip[1].split('~')[3];

                            SecondStyleId = Cdatatooltip[0].split('~')[11];
                            SecondKey_Number = Cdatatooltip[0].split('~')[3];
                        }

                        ///


                        var Arrctrl = prvid.split('-');
                        var Row = Arrctrl[1];
                        var Col = Arrctrl[2];

                        var SameSpanId = "dragtarget" + Row + "-" + Col + "-" + SameStyleId + "";
                        var SecondSpanId = "dragtarget" + Row + "-" + Col + "-" + SecondStyleId + "";

                        $(prvid).find("#" + SameSpanId).remove();
                        //  $(prvid).find("#" + SameSpanId).removeClass(SameKey_Number);

                        var SecondStyle = $(prvid).find("#" + SecondSpanId).attr('style');
                        $(prvid).find("#" + SecondSpanId).removeAttr('style');
                        $(prvid).attr('style', SecondStyle);

                        var SecondMouseOver = $(prvid).find("#" + SecondSpanId).attr('onmouseover');
                        $(prvid).find("#" + SecondSpanId).removeAttr('onmouseover')

                        $(prvid).attr('onmouseover', SecondMouseOver);

                        $(prvid).find("#" + SecondSpanId).removeClass(SecondKey_Number);
                        $(prvid).find("#" + SecondSpanId).removeClass(SameKey_Number);
                        //  $(prvid).addClass(SecondKey_Number);

                        //var Ptooptip = GetStyleTooltip(prvid).split('~');

                        //var PreSpanId = "dragtarget" + Row + "-" + Col + "-" + SelStyleId + "";
                        //$("#" + PreSpanId).text("");
                        //$(prvid).find("#" + PreSpanId).remove();

                        //var SecondSpanId = "dragtarget" + Row + "-" + Col + "-" + SecondStyleId + "";
                        //$(prvid).find("#" + SecondSpanId).removeClass(SameKey_Number);                     

                        //var SpnStyle = $(prvid).find("#" + SecondSpanId).attr('style');
                        //$(prvid).find("#" + SecondSpanId).removeAttr('style');
                        //$(prvid).attr('style', SpnStyle);

                        //var SpanMouseOver = $(prvid).find("#" + SecondSpanId).attr('onmouseover');
                        //$(prvid).find("#" + SecondSpanId).removeAttr('onmouseover')

                        //$(prvid).attr('onmouseover', SpanMouseOver);

                        OuteDateRemoveAddStrikethrough(prvid, "");

                        //

                    }
                    else {

                        var Ptooptip = GetStyleTooltip(prvid).split('~');

                        var PreKey_Number = Ptooptip[10];

                        var Arrctrl = prvid.split('-');
                        var Row = Arrctrl[1];
                        var Col = Arrctrl[2];
                        var PreSpanId = "dragtarget" + Row + "-" + Col + "-" + SelStyleId + "";

                        $("#" + PreSpanId).text("");

                        $("#" + PreSpanId).removeAttr('id');
                        $(prvid).find('span').attr('id', "dragtarget" + Row + "-" + Col + "-");

                        $(prvid).removeAttr('data-tooltip');
                        $(prvid).attr('data-tooltip', "");
                        $(prvid).removeAttr('style');
                        $(prvid).removeClass(PreKey_Number);

                        OuteDateRemoveAddStrikethrough("", prvid);
                    }
                }

            }

        }

    }
}
function GetStyleTooltip(TD_ID) {
    var SelStyleId = $('#HCurrStyleId').val();

    var arr = $(TD_ID).attr('data-tooltip').split('@');
    if (arr.length == 1) {
        return arr[0];
    }
    else {
        if (arr[0].split('~')[11] == SelStyleId)
            return arr[0];

        if (arr.length > 1) {
            if (arr[1].split('~')[11] == SelStyleId)
                return arr[1];
        }
    }

    return "";
}
function GetStyleColor(sourceContl) {
    var SourceColor = "";
    var SelStyleId = $('#HCurrStyleId').val();

    var ArrCtrl = sourceContl.split('-');

    var MainDataTooltip = $(sourceContl).attr('data-tooltip');
    var ArrTooltip = MainDataTooltip.split('@');

    //if (ArrTooltip.length == 1) {
    // //   sourceContl =
    //  //  sourceContl = "#dragtarget" + ArrCtrl[1] + "-" + ArrCtrl[2] + "-" + SelStyleId + "";
    //}
    //else

    if (ArrTooltip.length > 1) {

        if (ArrTooltip[0].split('~')[11] == SelStyleId) {
            sourceContl = "#dragtarget" + ArrCtrl[1] + "-" + ArrCtrl[2] + "-" + SelStyleId + "";
        }

        if (ArrTooltip[1].split('~')[11] == SelStyleId) {
            sourceContl = "#dragtarget" + ArrCtrl[1] + "-" + ArrCtrl[2] + "-" + SelStyleId + "";
        }

    }

    SourceColor = $(sourceContl).css('background-color');


    return SourceColor;
}
function CalCulatePlanQty(Hour, Opr, SMV, TransferQty, lastId, Row, Col, TdId, TableId, SelStyleId, SourceID, MaxPlanQty, CurrDays) {
    var Qty = 0;

    var Cdatatooltip = [];

    Col = parseInt(Col);
    Row = parseInt(Row);

    var crid = TdId + Row + '-' + Col;

    //if ($(TdId + Row + '-' + (Col - 1)).attr('data-tooltip') == "" || typeof $(TdId + Row + '-' + (Col - 1)).attr('data-tooltip') === "undefined" )
    //    Cdatatooltip = GetStyleTooltip(lastId).split('~');
    //else
    //    Cdatatooltip = GetStyleTooltip(crid).split('~');

    if ($(TdId + Row + '-' + Col).attr('data-tooltip') != "" && typeof $(TdId + Row + '-' + Col).attr('data-tooltip') !== "undefined")
        Cdatatooltip = GetStyleTooltip(crid).split('~');
    else
        Cdatatooltip = GetStyleTooltip(lastId).split('~');




    var CStyle = $(lastId).attr('style');
    var ArrPre = lastId.split('-');

    //  var Cdatatooltip = $(lastId).attr('data-tooltip').split('~');

    var PreSpanId = "#dragtarget" + ArrPre[1] + "-" + ArrPre[2] + "-" + SelStyleId + "";
    var sourceContl = lastId;
    var MainDataTooltip = $(lastId).attr('data-tooltip');
    var ArrTooltip = MainDataTooltip.split('@');
    if (ArrTooltip.length > 1) {
        CStyle = $(PreSpanId).attr('style');
        sourceContl = MainDataTooltip;
    }

    var Ldatatooltip = [];
    Ldatatooltip = GetStyleTooltip(lastId).split('~');

    // Ldatatooltip = Cdatatooltip;
    var Key_Number = Cdatatooltip[10];

    //var Key_Number = Ldatatooltip[10];

    var Compcode = $("#HCompcode-" + Row + '-1').val();
    var StyleId = Ldatatooltip[11];

    var arrStart = lastId.split('-');

    var PlanDate = $("#head-" + arrStart[2]).attr("data-tooltip");

    var LineNO = $(TdId + Row + '-' + 1).attr("data-tooltip");

    var DEff = GetEffLearningCurve(Compcode, StyleId, Key_Number, PlanDate, LineNO, SMV, CurrDays);

    //var ArrRet = Ret.split('#');
    //var DPeakQty = ArrRet[0];
    // var DEff = Ret;

    if (Cdatatooltip.length > 0 && SelStyleId != Cdatatooltip[11]) {
        var ChHr = 14 - parseInt(Cdatatooltip[4]);
        if (ChHr < Hour)
            Hour = ChHr;
    }

    var NewPlanQty = 0;
    if ($('#ChkRecalculate').prop('checked')) {
        NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, DEff);
        if (parseInt(MaxPlanQty) > NewPlanQty)
            NewPlanQty = parseInt(MaxPlanQty);
    }
    else {
        NewPlanQty = ($('#TxtPlanQty').val().trim() == '' ? 0 : $('#TxtPlanQty').val());
    }

    var CurrData = $(crid).html();
    if (TransferQty > NewPlanQty) {
        Qty = NewPlanQty;
        TransferQty = TransferQty - NewPlanQty;
    }
    else {
        if ($('#ChkRecalculate').prop('checked')) {
            Hour = ((TransferQty * SMV * 100) / (Opr * 60 * DEff)).toFixed(0);
        }
        Qty = TransferQty;
        TransferQty = 0;
    }

    debugger;
    if (Qty != 0 || (Qty == 0 && DEff == 0)) {

        if ($(crid).attr('data-tooltip') == "" || SelStyleId == Cdatatooltip[11]) {

            var CurrSpanId = $(crid).find('span').attr('id');
            $("#" + CurrSpanId).text(Qty);

            if ($(crid).attr('data-tooltip') == "") {
                $("#" + CurrSpanId).removeAttr('id');
                $(crid).find('span').attr('id', CurrSpanId + SelStyleId);
            }

            $(crid).removeAttr('data-tooltip');
            $(crid).attr('data-tooltip', Qty + '~' + Ldatatooltip[1] + '~' + Ldatatooltip[2] + '~' + Ldatatooltip[3] + '~' + Hour + '~' + Opr + '~' + Ldatatooltip[6] + '~' + Ldatatooltip[7] + '~' + DEff + '~' + Ldatatooltip[9] + '~' + Ldatatooltip[10] + '~' + Ldatatooltip[11] + '~' + Ldatatooltip[12] + '~' + Ldatatooltip[13] + '~' + Ldatatooltip[14] + '~' + Ldatatooltip[15]);
            $(crid).removeAttr('style');
            $(crid).attr('style', CStyle);
            $(crid).addClass(Key_Number);

            $(crid).removeAttr('onmouseover');
            $(crid).attr('onmouseover', "AddTooltip(event," + Row + "," + Col + "," + SelStyleId + ")");

        }
        else if ($(crid).attr('data-tooltip') != "" && SelStyleId != Cdatatooltip[11]) {

            var CurBackgroundcolor = $(crid).css('background-color');
            var CurMouseOver = $(crid).attr('onmouseover');
            var Curdatatooltip = $(crid).attr('data-tooltip');

            $(crid).removeClass(Ldatatooltip[3]);
            $(crid).css('background-color', '');
            $(crid).removeAttr('onmouseover');
            $(crid).find('span').css('background-color', CurBackgroundcolor);
            $(crid).find('span').attr('onmouseover', CurMouseOver);
            $(crid).find('span').addClass(Ldatatooltip[3]);
            $(crid).find('span').addClass('special');

            var sourcetooltip = GetStyleTooltip(SourceID).split('~')
            Curdatatooltip = Curdatatooltip + "@" + Qty + '~' + sourcetooltip[1] + '~' + sourcetooltip[2] + '~' + sourcetooltip[3] + '~' + Hour + '~' + Opr + '~' + sourcetooltip[6] + '~' + sourcetooltip[7] + '~' + DEff + '~' + sourcetooltip[9] + '~' + sourcetooltip[10] + '~' + sourcetooltip[11] + '~' + sourcetooltip[12] + '~' + sourcetooltip[13] + '~' + sourcetooltip[14] + '~' + sourcetooltip[15];

            var Preclass = $(sourceContl).attr('class');
            var spnId = "dragtarget" + Row + "-" + Col + "-" + SelStyleId + "";
            var SourceColor = GetStyleColor(SourceID);

            var NewSpan = "";
            NewSpan = "  <span id='" + spnId + "' style='background-color:" + SourceColor + ";text-align:right ' class='tooltipsTop special CoutDated " + sourcetooltip[3] + "' ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' ";
            NewSpan += " onmouseover='AddTooltip(event," + Row + "," + Col + "," + SelStyleId + ")'  ";
            NewSpan += " >" + Qty + "  </span> ";

            $(crid).append(NewSpan);

            $(crid).removeAttr('data-tooltip');
            $(crid).attr('data-tooltip', Curdatatooltip)

        }
        else {

            var CurBackgroundcolor = $(crid).attr('background-color');
            var CurMouseOver = $(crid).attr('onmouseover');

            $(crid).removeAttr('background-color');
            $(crid).removeAttr('onmouseover');

            $(crid).find('span').attr('background-color', CurBackgroundcolor);
            $(crid).find('span').attr('onmouseover', CurMouseOver);

            var PreStyle = $(PreSpanId).attr('style');
            var Preonmouseover = $(PreSpanId).attr('onmouseover');
            var Preclass = $(PreSpanId).attr('class');
            var PreValue = $(PreSpanId).text();

            var spnId = "dragtarget" + Row + "-" + Col + "-" + SelStyleId + "";

            $(crid).append("  <span id='" + spnId + "' style='" + PreStyle + ";text-align:right' class='" + Preclass + "' ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' ");
            $(crid).append(" onmouseover='AddTooltip(event," + Row + "," + Col + "," + SelStyleId + ")'  ");
            $(crid).append(" >" + PreValue + "  </span> ");


        }

        OuteDateRemoveAddStrikethrough(crid, "");

    }

    return TransferQty;
}
function DataExchange(crid, prvid, CurrData, prData) {

    var SelStyleId = $('#HCurrStyleId').val();
    var SourceDatatooltip = $(prvid).attr('data-tooltip').split('@');

    var SourceStyletooltip = GetStyleTooltip(prvid).split('~');

    var Arrprvid = prvid.split('-');
    var Arrcrid = crid.split('-');

    var spnId = "dragtarget" + Arrprvid[1] + "-" + Arrprvid[2] + "-" + SourceStyletooltip[11] + "";
    var SourceSpanId = "dragtarget" + Arrprvid[1] + "-" + Arrprvid[2] + "-" + SelStyleId + "";

    var Qty = $('#' + spnId).text();
    var SourceColor = GetStyleColor(prvid);

    var CStyle = $('#' + spnId).attr('style');

    if (SourceDatatooltip.length > 1) {

        var NewSpan = "";

        if ($(crid).attr('data-tooltip') == "") {

            var CurrSpanId = $(crid).find('span').attr('id');
            $("#" + CurrSpanId).text(Qty);

            if ($(crid).attr('data-tooltip') == "") {
                $("#" + CurrSpanId).removeAttr('id');
                var SourceSpan = "#dragtarget" + Arrcrid[1] + "-" + Arrcrid[2] + "-" + SelStyleId + "";
                $(crid).find('span').attr('id', SourceSpan);
            }

            $(crid).removeAttr('data-tooltip');
            $(crid).attr('data-tooltip', SourceStyletooltip);
            $(crid).removeAttr('style');
            $(crid).attr('style', CStyle);
            $(crid).addClass(SourceStyletooltip[3]);

            $(crid).removeAttr('onmouseover');
            $(crid).attr('onmouseover', "AddTooltip(event," + Arrcrid[1] + "," + Arrcrid[2] + "," + SelStyleId + ")");

            //  var SourceSpanId = $(prvid).find('span').attr('id');
            $(prvid).find("#" + SourceSpanId).remove();

            var SecondStyle = $(prvid).find('span').attr('Style');
            $(prvid).find('span').removeAttr('Style');
            $(prvid).attr('Style', SecondStyle);

        }
        else if ($(crid).attr('data-tooltip') != "") {
            NewSpan = "  <span id='" + spnId + "' style='background-color:" + SourceColor + ";text-align:right ' class='tooltipsTop special CoutDated'  ondragstart='dragStart(event)'  ondrag='dragging(event)' draggable='true' ";
            NewSpan += " onmouseover='AddTooltip(event," + Arrcrid[1] + "," + Arrcrid[2] + "," + SourceStyletooltip[11] + ")'  ";
            NewSpan += " >" + Qty + "  </span> ";
            $(crid).append(NewSpan);
        }

    }
    else {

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

            AddRemoveAttributes(crid, prvid, 0);
        }
    }
}
function AddRemoveAttributes(crid, prvid, Qty) {
    var ArrCurr = crid.split('-');
    var Arrprvid = prvid.split('-');

    var targetStyle = $(crid).attr("style");
    var CurrStyle = $(prvid).attr("style");

    var Currtooltip = $(prvid).attr("data-tooltip");
    var targettooltip = $(crid).attr("data-tooltip");

    var Cdatatooltip = Currtooltip.split('~');

    var Key_Number = Cdatatooltip[3];


    $(crid).removeAttr('style');
    $(crid).attr('style', CurrStyle);
    $(crid).removeAttr('data-tooltip');
    //$(crid).attr('data-tooltip', Currtooltip);

    var SelStyleId = $('#HCurrStyleId').val();

    $(crid).removeAttr('onmouseover');
    $(crid).attr('onmouseover', "AddTooltip(event," + ArrCurr[1] + "," + ArrCurr[2] + "," + SelStyleId + ")");
    $(crid).attr('data-tooltip', Cdatatooltip[0] + '~' + Cdatatooltip[1] + '~' + Cdatatooltip[2] + '~' + Cdatatooltip[3] + '~' + Cdatatooltip[4] + '~' + Cdatatooltip[5] + '~' + Cdatatooltip[6] + '~' + Cdatatooltip[7] + '~' + Cdatatooltip[8] + '~' + Cdatatooltip[9] + '~' + Cdatatooltip[10] + '~' + Cdatatooltip[11] + '~' + Cdatatooltip[12] + '~' + Cdatatooltip[13] + '~' + Cdatatooltip[14] + '~' + Cdatatooltip[15]);
    $(crid).addClass(Key_Number);

    var CurrSpanId = $(crid).find('span').attr('id');
    $("#" + CurrSpanId).removeAttr('id');
    $(crid).find('span').attr('id', "dragtarget" + ArrCurr[1] + "-" + ArrCurr[2] + "-" + SelStyleId + "");


    $(prvid).removeAttr('style');
    $(prvid).removeAttr('data-tooltip');
    $(prvid).attr('style', targetStyle);
    $(prvid).attr('data-tooltip', targettooltip);

    $(prvid).find('span').removeAttr('id');
    $(prvid).find('span').attr('id', "dragtarget" + Arrprvid[1] + "-" + Arrprvid[2] + "-");

    $(prvid).removeClass(Key_Number);

    OuteDateRemoveAddStrikethrough(crid, "");

}
function OuteDateRemoveAddStrikethrough(Curvid, prvid) {

    if (prvid != "") {
        var PreSpanId = $(prvid).find('span').attr('id');
        $("#" + PreSpanId).removeClass("CoutDated");
        $("#" + PreSpanId).removeClass("CAbouttoReach");
    }

    if (Curvid != "") {

        var ArrCtrl = Curvid.split('-');
        var row = ArrCtrl[1];
        var Col = ArrCtrl[2];

        var ArrPreCtrl = Curvid.split('-');
        var rowPre = ArrPreCtrl[1];
        var ColPre = ArrPreCtrl[2];

        var PlanDate = $("#head-" + Col).attr("data-tooltip");

        var MainDataTooltip = $(Curvid).attr('data-tooltip').split('@');

        for (var i = 0; i < MainDataTooltip.length; i++) {

            var CurrStrip = MainDataTooltip[i].split('~');
            //var CurrStrip = $(Curvid).attr('data-tooltip').split('~');

            var SelStyleId = CurrStrip[11];
            var CurSpanId = "dragtarget" + row + "-" + Col + "-" + SelStyleId + "";

            var ExfactDate = CurrStrip[14].replace(/ /g, '-');
            //var CurSpanId = $(Curvid).find('span').attr('id');
            var DateMin = CurrStrip[15];


            var Ret1 = DateCompare(ExfactDate, PlanDate, DateMin, 0);
            var Ret2 = DateCompare(ExfactDate, PlanDate, DateMin, 1);

            $("#" + CurSpanId).removeClass("CoutDated");
            $("#" + CurSpanId).removeClass("CAbouttoReach");


            if (Ret1 == false) {
                $("#" + CurSpanId).addClass("CoutDated");
            }

            if (Ret2 == false) {
                $("#" + CurSpanId).addClass("CAbouttoReach");
            }
        }
    }
}
function MergeCellValue(prvid, crid, Reqhour, TdId, TableId, SelStyleId) {

    var Ctooptip = $("#" + crid).attr("data-tooltip").split('~');

    var PrArray = prvid.split('-');
    var PrRow = PrArray[1];
    var PrCol = PrArray[2];

    var CuArray = crid.split('-');
    var CuRow = CuArray[1];
    var CuCol = CuArray[2];

    var PSpanId = "dragtarget" + PrRow + "-" + PrCol + "-" + SelStyleId + "";
    var CSpanId = "dragtarget" + CuRow + "-" + CuCol + "-" + SelStyleId + "";

    var PValue = $("#" + PSpanId).text();
    var CValue = $("#" + CSpanId).text();


    //var PValue = $("#" + prvid).find('span').text();
    //var CValue = $("#" + crid).find('span').text();

    //var CurrSpanId = $("#" + crid).find('span').attr('id');

    // var CurrSpanId = $("#" + crid).find('span').attr('id');


    var Hour = Ctooptip[4];
    var Opr = Ctooptip[5];
    var SMV = Ctooptip[6];


    var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, CValue);

    $("#" + CSpanId).text(totQty);
    var Newtooltip = totQty + '~' + Ctooptip[1] + '~' + Ctooptip[2] + '~' + Ctooptip[3] + '~' + Reqhour.toFixed(0) + '~' + Ctooptip[5] + '~' + Ctooptip[6] + '~' + Ctooptip[7] + '~' + Ctooptip[8] + '~' + Ctooptip[9] + '~' + Ctooptip[10] + '~' + Ctooptip[11] + '~' + Ctooptip[12] + '~' + Ctooptip[13] + '~' + Ctooptip[14] + '~' + Ctooptip[15];

    $("#" + crid).removeAttr('data-tooltip');
    $("#" + crid).attr('data-tooltip', Newtooltip);

    var NewStrip = [], PreStrip = [];

    NewStrip[0] = "#" + crid;
    PreStrip[0] = "#" + prvid;

    ExchangePlanData(NewStrip, PreStrip, 1, 0, TdId, TableId, SelStyleId);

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
function OnLoadCallEditMethod(FDate, TDate, FRKey, Username, BlinkKey_Number) {

    $("#HUserName").val(Username);
    $("#txtFrom").val(FDate);
    $("#txtTo").val(TDate);

    $("#FRKey").val(FRKey);
    if (FRKey != "") {
        $('#TRFilter1').hide();
        $('#TRFilter2').show();
    }
    _BindPremises();
    BindPopCompCode();
    BindPopStyle();
    BindPopLine();
    BindPopDescript(0);
    BindPopKey_Number(0);
    BindPopLearningCurve();


    BindData(BlinkKey_Number, '');


    //   $("#DDL_Desc").igCombo({  });

    // $("#DDL_Desc").igCombo({ width: 180, height: 28, dropDownWidth: 150, dropDownHeight: 150, textKey: "DataValue", valueKey: "DataId", filteringType: "local", });

}
function DivMouseOut(event) {
    //var e = event.toElement || event.relatedTarget;
    //if (e.parentNode.id == "div_CellClick") {
    //    return;
    //}

    $("#div_CellClick").dialog("close");
    //$("#div_CellClick").slideUp();
}
function MouseOut(id) {

    $("#TblStocKDet").empty();
}
function CloseBalePOpup() {
    $('.tooltip').hide();
}
var Minus = 1;
function UndoPlanData() {
    var i = $("#Hid").val();
    i = parseInt(i) == 0 ? 0 : (parseInt(i) - 1);
    $("#Hid").val(i);

    $("#personDataTable").empty();
    $("#personDataTable").append(StateData[i]);
    showColumnCount();

    var NewStrip = [];
    var PreStrip = [];

    //CountN = CountN - 1;

    if (CountN >= 0) {
        NewStrip = HoldNstrip[CountN];
        PreStrip = HoldOstrip[CountN];
        InsertMovableData(PreStrip, NewStrip);
    }
    else {
        CountN = CountN + 1;
        alert('Sorry this is last Position for Undo !');
        return;
    }
}
function ReduPlanData() {
    var i = $("#Hid").val();
    i = (StateData.length - 1) == i ? i : (parseInt(i) + 1);
    $("#Hid").val(i);
    $("#personDataTable").empty();
    $("#personDataTable").append(StateData[i]);
    showColumnCount();

    var NewStrip = [];
    var PreStrip = [];

    if (CountN < HoldNstrip.length) {
        NewStrip = HoldNstrip[CountN];
        PreStrip = HoldOstrip[CountN];
        InsertMovableData(NewStrip, PreStrip);
        CountN = CountN + 1;
    }
    else {
        CountN = CountN - 1;
        alert('Sorry this is last Position for Redo !');
        return;
    }
}
function BindData(BlinkkeyNumber, BlinkStyle) {
    $("#Hid").val(0);

    var keyNumber = $("#FRKey").val();
    var id = 1;//$("#Hid").val();
    var FDate = $("#txtFrom").val();
    var TDate = $("#txtTo").val();
    var Premises = GetSelectedItemfromDropDown('DDLPremises');

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindData",
            contentType: "application/json; charset=utf-8",
            data: {
                id: id, FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate), Premises: JSON.stringify(Premises)
                , keyNumber: JSON.stringify(keyNumber), BlinkkeyNumber: JSON.stringify(BlinkkeyNumber), BlinkStyle: JSON.stringify(BlinkStyle)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                $("#personDataTable").empty();
                //  $("#HeaderBind").empty();
                $("#personDataTable").append(response.d);
                showColumnCount();

                StateData.push(response.d);
                // BindDataHeader(1);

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
                //  $('#HeaderBind').text(errMsg);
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
function AddTooltip(e, Row, Col, StyleId) {
    // var ctrl = e.currentTarget.id;

    if (StyleId != "0") {
        $('#HCurrStyleId').val(0);
        $('#HCurrStyleId').val(StyleId);
    }

    if ($('#ChkLockUnlock').prop('checked')) {
        return;
    }

    if (CLrow != 0) {
        if (CLrow != Row || CLCol != Col) {
            $("#div_CellClick").dialog('close');
        }
    }
    GetStylePlan(Row, Col, StyleId);
}
function GetStylePlan(Row, Col, SelStyleId) {
    var TdId = '#tbl-';
    var Strtable = "";
    var StrMenu = "";

    var Ctooptip = GetStyleTooltip(TdId + Row + '-' + Col).split('~');

    var Valid = 0;
    Valid = Ctooptip[13];
    if (typeof Valid === "undefined") {
        Valid = 0;
    }
    var Key_Number = Ctooptip[10];

    $('.special ').css('border-color', '');

    $('.' + Key_Number).css('border', '2px solid #FF00FF').css('border-style', 'double');

    var Compcode = $("#HCompcode-" + Row + '-1').val();
    var Per_HourCost = $("#HPerHourCost-" + Row + '-1').val();

    var LineNo = $("#tbl-" + Row + '-' + 1).attr("data-tooltip");
    var Hour = Ctooptip[4];
    var Operator = Ctooptip[5];
    var StyleId = Ctooptip[11];


    $.ajax({
        type: 'GET',
        url: URL + "/GetStylePlanQty",
        data: {
            KeyNumber: JSON.stringify(Ctooptip[3]), Compcode: JSON.stringify(Compcode), PDate: JSON.stringify($("#head-" + Col).attr("data-tooltip"))
            , Line: JSON.stringify(LineNo), StyleId: JSON.stringify(StyleId), Per_HourCost: JSON.stringify(Per_HourCost)
        },
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $.each(response.d, function () {

                var IE_Target = this.IE_Target;
                var PerPCsCost = CalcOp_Cost(Hour, Operator, Ctooptip[0], Per_HourCost, 0);

                var VarCost = (IE_Target - this.TotalDayCost).toFixed(2);

                $("#TblStyleTooltip").empty();
                Strtable = "<table style='width:100%;font-weight:bold;'>   ";
                Strtable += "<tr><td style='text-align:left;width:53%;'>";

                Strtable += this.Buyer + " / " + this.Key_Number + "/<a href='javascript:void(0);' onclick='OpenEditPopup(\"" + Ctooptip[3] + "\")'> #" + Ctooptip[9] + "</a> / Total Qty : " + this.FROrderQty + " / ";
                Strtable += this.Desc + " / " + this.MinExfactoryDate + " / " + this.ExfactoryDate;

                Strtable += "</td>";

                Strtable += " <td style='font-family: Calibri; font-size: 14px;background-color:rgb(179, 221, 253);text-align:left;' >";
                Strtable += " Line: " + $("#tbl-" + Row + '-1').html() + ", IE Target : " + IE_Target + ", Line Cost : " + parseFloat(this.TotalLineCost).toFixed(2)
                Strtable += "</td>";


                Strtable += "</tr>";

                Strtable += "<tr><td style='text-align:left;'>";

                Strtable += " <a href='javascript:void(0);' onclick='OpenEditPopup(\"" + Ctooptip[3] + "\")'>#" + this.Style + " </a>/";
                Strtable += "Order Qty : " + this.OrderQty + " , SMV : " + this.SMV + " , IE Target : " + IE_Target + ", Tentative Cost : " + parseFloat(this.TotalDayCost).toFixed(2) + "";
                if (VarCost > 0)
                    Strtable += " , Var. : " + " <span style='color:Green' > (+" + VarCost + ")</span>"
                else
                    Strtable += " , Var. : " + " <span style='color:red' > (" + VarCost + ")</span>"

                Strtable += "</td>";

                var calQty = this.ActualProduction;
                if ((calQty - Ctooptip[0]) < 0) {

                    Strtable += "<td style='font-family: Calibri; font-size: 14px;background-color:lightgray;`text-align:left;width:47%' > ";
                    Strtable += Ctooptip[7] + " / " + $("#head-" + Col).attr("data-tooltip") + " / Hrs : " + Hour + " / Op : " + Operator + ", Cost : " + PerPCsCost;
                    Strtable += " Eff " + Ctooptip[8] + "%";

                    Strtable += ", Plan : " + Ctooptip[0] + "";
                    if (this.DateValid == 0) {
                        Strtable += ", Act. : " + this.ActualProduction + ",Var. :" + ((calQty - Ctooptip[0]) == 0 ? " " : (" <span style='color:Red' > (-" + Math.abs(calQty - Ctooptip[0]) + ") </span>  "));
                    }
                    Strtable += " </td>";
                }
                else {
                    Strtable += "<td style='font-family: Calibri; font-size: 14px;background-color:lightgray;text-align:left;width:47%' >";
                    Strtable += Ctooptip[7] + " / " + $("#head-" + Col).attr("data-tooltip") + " / Hrs : " + Hour + " / Op : " + Operator + ", Cost : " + PerPCsCost;
                    Strtable += " Eff " + Ctooptip[8] + "%";
                    Strtable += ", Plan : " + Ctooptip[0] + "";
                    if (this.DateValid == 0) {
                        Strtable += ", Act. : " + this.ActualProduction + " ,Var. :" + " <span style='color:Green' > (+" + Math.abs(calQty - Ctooptip[0]) + ")</span>";
                    }
                    Strtable += " </td> ";

                }


                Strtable += "</tr></table>";

                StrMenu = " <ul>";

                StrMenu += "<li><input type='checkbox' id='ChkLockUnlock' onchange='LockUnlock(\"" + Ctooptip[10] + "\",\"" + this.Key_Number + "\",1," + Row + "," + Col + "," + SelStyleId + ",\"" + TdId + "\")'/> <label id='lblLock'>Lock </label> </li>";
                StrMenu += "<li><a href='javascript:void(0)' onclick='SelFRKey(\"" + Ctooptip[10] + "\",\"" + this.Key_Number + "\",1," + Row + "," + Col + ")'>Style Detail</a></li>";
                StrMenu += "<li><a href='javascript:void(0)' onclick='SelFRKey(\"" + Ctooptip[10] + "\",\"" + this.Key_Number + "\",0," + Row + "," + Col + ")'>Complete Style Plan View</a></li> ";

                StrMenu += "<li><a href='javascript:void(0)' onclick='OpenEditPopup(\"" + this.Key_Number + "\")'>Complete Style Plan Edit</a></li> ";


                if (Valid == 1) {
                    StrMenu += "<li><a href='javascript:void(0)' onclick='OpenPopUpLinePlanEdit(\"" + Ctooptip[10] + "\",\"" + this.Key_Number + "\",0," + Row + "," + Col + ")'>Working Hours/Cost</a></li>";
                }

                StrMenu += "<li><a href='javascript:void(0)' onclick='OpenCostCompare(\"" + Ctooptip[10] + "\",\"" + this.Key_Number + "\",0," + Row + "," + Col + ")'>Cost Compare</a></li>";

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
var CLrow = 0; CLCol = 0;
function CellClick(RowID, ColID, e) {
    CLrow = RowID;
    CLCol = ColID;
    var Compcode = '';

    //if ($("#tbl-" + RowID + '-' + ColID).attr("data-tooltip") == '') {
    //    $("input[name=Rdstyle][value=" + 0 + "]").prop('checked', true);
    //    GetStyleBalPlan('', Compcode, Date, Line);
    //}
    //else {

    var y = $(window).scrollTop();

    $("#div_CellClick").dialog({
        autoOpen: true,
        modal: false,
        draggable: false,
        resizable: false,
        position: [e.pageX, (e.pageY - y)],
        closeOnEscape: true,
        width: 200,
        height: "auto",
        //  title: 'Pending Planning'

    }).prev(".ui-dialog-titlebar").css("display", "none").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");

    //$("#div_CellClick").css({
    //    position: "absolute",
    //    top: e.pageY + "px",
    //    left: (e.pageX) + "px"

    //}).slideDown();
    //  }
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
function OpenBalancePopup(Compcode, Date, Line) {

    $("input[name=Rdstyle][value=" + 0 + "]").prop('checked', true);
    GetStyleBalPlan('', Compcode, Date, Line);

    //if (e.button == 2) {
    //  $("#contextMenu").css("left", e.pageX);
    //$("#contextMenu").css("top", e.pageY);
    //$("#contextMenu").fadeIn(500, startFocusOut());
    //}



}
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
function Pre_Maindata(PreStrip) {
    var maxlen = 0;

    maxlen = PreStrip.length;

    var GridJdata = new Array();
    var Count = 0;

    for (var C = 0; C < maxlen; C++) {

        var Ctrl = PreStrip[C];

        var CtrlArr = PreStrip[C].split('-');

        var Row = CtrlArr[1];
        var Col = CtrlArr[2];

        var OldCompcode = "";

        OldCompcode = $("#HCompcode-" + Row + '-1').val();

        if (OldCompcode == "" || typeof OldCompcode === 'undefined')
            OldCompcode = "";

        var OldLineNo = $("#tbl-" + Row + '-' + 1).attr("data-tooltip");
        var OldPlanDate = $("#head-" + Col).attr("data-tooltip");
        var CellData = $(Ctrl).attr("data-tooltip");


        GridJdata[Count] = {
            "CompCode": OldCompcode
            , "Line": OldLineNo
            , "Plandate": OldPlanDate
            , "CellData": CellData
        }

        Count += 1;
    }

    return GridJdata;

}
function New_Maindata(NewStrip) {
    var maxlen = 0;
    maxlen = NewStrip.length;

    var GridJdata = new Array();
    var Count = 0;

    for (var C = 0; C < maxlen; C++) {


        var CtrlNew = NewStrip[C];

        var CtrlNArr = CtrlNew.split('-');
        var Row = CtrlNArr[1];
        var Col = CtrlNArr[2];
        var NewCompcode = "";
        NewCompcode = $("#HCompcode-" + Row + '-1').val();

        if (NewCompcode == "" || typeof NewCompcode === 'undefined')
            NewCompcode = "";

        var NewLineNo = $("#tbl-" + Row + '-' + 1).attr("data-tooltip");
        var NewPlanDate = $("#head-" + Col).attr("data-tooltip");

        var CellData = $(CtrlNew).attr("data-tooltip");

        GridJdata[Count] = {
            "CompCode": NewCompcode
            , "Line": NewLineNo
            , "Plandate": NewPlanDate
            , "CellData": CellData
        }

        Count += 1;
    }
    return GridJdata;

}
var $dialog = "";
var HoldNstrip = [];
var CountN = 0;
var HoldOstrip = [];
function InsertMovableData(NewStrip, PreStrip) {

    var Username = $("#HUserName").val();

    var NewStrip = New_Maindata(NewStrip);
    var PreStrip = Pre_Maindata(PreStrip);

    $.ajax({
        type: 'POST',
        url: URL + "/MovableDataInsert",
        data: "{Pre_Maindata:" + JSON.stringify(PreStrip) + ",New_Maindata:" + JSON.stringify(NewStrip) + ",Username:" + JSON.stringify(Username) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            CountN = 0;
            //if (response.d != 0) {
            //    alert("Record saved successfully !");
            //BindData();
            //}
        }
    });
}
function SelFRKey(FRKeyNO, KeyNo, OpenType, RowID, ColID) {
    //Complete Style Plan
    if (OpenType == 0) {
        var pathname = "http://" + window.location.host;
        //var page = pathname + "//Production/Report/LinePlan/LinePlanDatewiseView.aspx?FRKey=" + FRKeyNO;
        var page = pathname + "/Production/Report/LinePlan/LinePlanDateWise_Master.aspx?PopupEnable=1&FRKey=" + FRKeyNO;
        window.open(page, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

        //$dialog = $('<div></div>')
        //    .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="400px"></iframe>')
        //    .dialog({
        //        autoOpen: true,
        //        modal: true,
        //        show: 'blind',
        //        hide: 'scale',
        //        minHeight: 500,
        //        height: 500,
        //        width: "90%",
        //        title: "Line Plan",
        //    });

        //$dialog.dialog("open").prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");

        //window.open(page, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    }
    else if (OpenType == 1) {//Style Detail
        var pathname = "http://" + window.location.host;
        var page = pathname + "//Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNo;
        window.open(page, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

        //$dialog = $('<div></div>')
        //    .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        //    .dialog({
        //        autoOpen: true,
        //        modal: true,
        //        show: 'blind',
        //        hide: 'scale',
        //        minHeight: 500,
        //        height: 500,
        //        width: "60%",
        //        title: "Style Detail",
        //    });

        //$dialog.dialog("open").prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");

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
function CalcOp_Cost(Hour, OP, PlanQty, Cost) {

    var balH = 0;
    if (Hour > 8) {
        cost = (8 * parseFloat(OP) * parseFloat(Cost));

        balH = Hour - 8;
        if (balH > 0) {
            cost += (((balH > 1 ? 2 : 1) + balH) * parseFloat(OP) * parseFloat(Cost));
            balH = balH - 2;
        }

    }
    else {
        cost = Hour * parseFloat(OP) * parseFloat(Cost);
    }

    return (cost / PlanQty).toFixed(2);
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
function OpenEditPopup(Key_Number) {

    var pathname = "http://" + window.location.host;
    var page = pathname + "//Production/Report/LinePlan/LinePlanAdd.aspx?KeyNumber=" + Key_Number;

    window.open(page, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    // var URL = "http://192.168.41.4:89/Production/Report/LinePlan/old/LinePlanEdit.aspx?KeyNumber=" + Key_Number;

    //var $dialog = $('<div></div>').html('<iframe style="border: 0px; " src="' + URL + '" width="100%" height="100%"></iframe>').dialog({
    //    autoOpen: true,
    //    modal: true,
    //    show: 'blind',
    //    hide: 'blind',
    //    height: 600,
    //    width: "1150px",
    //    title: "Line Plan Edit..",
    //    beforeClose: function () {
    //        BindData();
    //    },
    //}).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function Alertmsg(event) {
    alert('Editing not allowed before 5 days Plan !');
}
function OpenPopUpLinePlanEdit(FRKeyNO, KeyNo, OpenType, RowID, ColI) {
    ClearDataEditPlan();
   

    if (OpenType == 0) {

        var CellData = $("#tbl-" + RowID + '-' + ColI).attr("data-tooltip");
        var SplitData = CellData.split("~");
        var PlanQty = SplitData[0];
        var Key_Number = SplitData[3];
        var Hour = parseInt(SplitData[4]);
        var OP = parseInt(SplitData[5]);
        var SMV = parseFloat(SplitData[6]);
        var Eff = parseFloat(SplitData[8]);
        var StyleId = SplitData[11];
        var Descr = SplitData[12];
        $("#dlgAddEditPlan").data('SaveType', 0);

        $('#ChkRecalculate').prop('checked', true);
        //$('#TxtPlanQty').prop('disabled', true);

        $("#dlgAddEditPlan").data('SaveType', OpenType);
        $("#dlgAddEditPlan").data('SMV', SMV);
        $("#dlgAddEditPlan").data('Eff', Eff);

        $("#dlgAddEditPlan").data('RowID', RowID);
        $("#dlgAddEditPlan").data('ColI', ColI);

        var Compcode = $("#HCompcode-" + RowID + '-1').val();

        BindPopKey_Number(StyleId, Compcode);


        $('#TRLearningCurv').hide();

        var LineNo = $("#tbl-" + RowID + '-' + 1).attr("data-tooltip");
        var PlanDate = $("#head-" + ColI).attr("data-tooltip");

        $('#DDL_Premises').igCombo('text', Compcode);
        $('#DDL_Style').igCombo('value', StyleId);
        BindPopDescript(StyleId);


        try {
            $('#DDL_KeyNumber').igCombo('value', Key_Number);
            $('#DDL_Desc').igCombo('value', Descr);
        }
        catch (err) {
        }
        $('#DDL_Line').igCombo('value', LineNo);

        $('#TxtFromDate').val(PlanDate);
        $('#TxtToDate').val(PlanDate);
        $('#TxtPlanQty').val(PlanQty);
        $('#TxtHour').val(Hour);
        $('#TxtOperator').val(OP);
        $('#TxtEff').val(Eff);

        DisabledEnabledEditPlan(true);
    }
    else if (OpenType == 1) {
        $("#dlgAddEditPlan").data('SaveType', 1);
        $('#TRLearningCurv').hide();
    }
    else if (OpenType == 2) {
        $('#TRLearningCurv').show();
    }

    var Per_HourCost = $("#dlgAddEditPlan").data('PerHourCost');
    var PerPCsCost = CalcOp_Cost(Hour, OP, PlanQty, Per_HourCost);
    $('#LblPerPCSCost').text(PerPCsCost);
  

    $('#ChkHourAll').prop('checked', false);

    $("#dlgAddEditPlan").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        width: 330,
        title: 'Edit Line Plan Details...',
        buttons: {
            "Submit": function (event) {
                 
                if (ValidateEdit() == true) {
                    $("#dialogConfirmAll").dialog({
                        autoOpen: true,
                        modal: true,
                        draggable: true,
                        resizable: false,
                        position: ['center', 'center'],
                        show: 'blind',
                        hide: 'blind',
                        width: 330,
                        title: 'Confirmation Required...',
                        buttons: {
                            "Yes": function (event) {
                                $('#ChkHourAll').prop('checked', true);


                                if (ValidateOrderQty() == true) {
                                    if (OpenType == 1)
                                        SaveEditPlanDetail();
                                    else
                                        UpdateDetailINLine(event);

                                    $("#dialogConfirmAll").dialog("close");
                                    $("#dlgAddEditPlan").dialog("close");
                                }

                            },
                            "No": function (event) {
                                $('#ChkHourAll').prop('checked', false);

                                if (ValidateEdit() == true) {
                                    if (ValidateOrderQty() == true) {
                                        UpdateDetailINLine(event);

                                        $("#dialogConfirmAll").dialog("close");
                                        $("#dlgAddEditPlan").dialog("close");
                                    }
                                }
                            }
                        }
                    }).prev(".ui-dialog-titlebar").css("background", "#2950B5").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");
                }

            },
            "Cancel": function () {

                $("#dlgAddEditPlan").dialog("close");
            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");
}
function BindPopCompCode() {

    var DDLCtrl = "DDL_Premises";

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCompCode",

            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;

                $("#" + DDLCtrl).igCombo({

                    dataSource: sou,
                    width: 180,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 150,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    virtualization: true,
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPopStyle() {

    var DDLCtrl = "DDL_Style";

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;

                $("#" + DDLCtrl).igCombo({

                    dataSource: sou,
                    width: 180,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 150,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    virtualization: true,
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPopKey_Number(Style, Compcode) {

    var DDLCtrl = "DDL_KeyNumber";

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindKey_Number",
            contentType: "application/json; charset=utf-8",
            data: { Style: JSON.stringify(Style), Compcode: JSON.stringify(Compcode) },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                var PerHourCost = sou[0].PerHourCOst;
                $("#dlgAddEditPlan").data('PerHourCost', PerHourCost);
                $("#dlgAddEditPlan").data('SMV', sou[0].SMV);


                $("#" + DDLCtrl).igCombo({

                    dataSource: sou,
                    width: 180,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 150,
                    textKey: "DataValue",
                    valueKey: "DataValue",
                    virtualization: true,
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPopDescript(Style) {

    var DDLCtrl = "DDL_Desc";

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDescript",
            contentType: "application/json; charset=utf-8",
            data: { Style: JSON.stringify(Style) },
            dataType: "json",
            async: false,
            success: function (response) {

                var sou = response.d;

                $("#" + DDLCtrl).igCombo({

                    dataSource: sou,
                    width: 180,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 150,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    virtualization: true,
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPopLine() {
    var Premises = GetSelectedItemfromDropDown('DDL_Premises').replace(/,\s*$/, "").trim();
    var DDLCtrl = "DDL_Line";

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindLineNo",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Premises)},
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;

                $("#" + DDLCtrl).igCombo({

                    dataSource: sou,
                    width: 180,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 150,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    virtualization: true,
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPopLearningCurve() {

    var DDLCtrl = "DDL_LearningCurve";

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindLearningCurve",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;

                $("#" + DDLCtrl).igCombo({

                    dataSource: sou,
                    width: 180,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 150,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    virtualization: true,
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function SaveEditPlanDetail() {

    var Premises = GetSelectedItemfromDropDown('DDL_Premises').replace(/,\s*$/, "").trim();
    var Style = GetSelectedItemfromDropDown('DDL_Style').replace(/,\s*$/, "").trim();
    var KeyNumber = GetSelectedItemfromDropDown('DDL_KeyNumber').replace(/,\s*$/, "").trim();
    var Desc = GetSelectedItemfromDropDown('DDL_Desc').replace(/,\s*$/, "").trim();
    var LineNo = GetSelectedItemfromDropDown('DDL_Line').replace(/,\s*$/, "").trim();
    var LearningCurve = GetSelectedItemfromDropDown('DDL_LearningCurve').replace(/,\s*$/, "").trim();

    var FDate = $('#TxtFromDate').val();
    var TDate = $('#TxtToDate').val();
    var PlanQty = $('#TxtPlanQty').val();
    var Hour = $('#TxtHour').val();
    var OP = $('#TxtOperator').val();
    var Eff = $('#TxtEff').val();
    var Username = $("#HUserName").val();
    var SaveType = $("#dlgAddEditPlan").data('SaveType');
    var WholeLine = ($('#ChkHourAll').prop('checked') == true ? 1 : 0);
     
    $.ajax({
        type: 'POST',
        url: URL + "/SaveEditDetail",
        data: "{Premises:" + JSON.stringify(Premises) + ",Style:" + JSON.stringify(Style) + ",KeyNumber:" + JSON.stringify(KeyNumber) + ",Desc:" + JSON.stringify(Desc) +
            ",LineNo:" + JSON.stringify(LineNo) + ",FDate:" + JSON.stringify(FDate) + ",TDate:" + JSON.stringify(TDate) + ",PlanQty:" + JSON.stringify(PlanQty) +
            ",Hour:" + JSON.stringify(Hour) + ",OP:" + JSON.stringify(OP) + ",Eff:" + JSON.stringify(Eff) + ",Username:" + JSON.stringify(Username) +
            ",SaveType:" + JSON.stringify(SaveType) + ",LearningCurve:" + JSON.stringify(LearningCurve) + ",WholeLine:" + JSON.stringify(WholeLine) +

            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != 0) {
                alert("Record saved successfully !");

                BindData('', '');
            }
        }
    });
}
function ClearDataEditPlan() {
    $("#DDL_Premises").igCombo("deselectAll");
    $("#DDL_Style").igCombo("deselectAll");
    $("#DDL_LearningCurve").igCombo("deselectAll");


    try {
        $("#DDL_KeyNumber").igCombo("deselectAll");
        $("#DDL_Desc").igCombo("deselectAll");
    }
    catch (err) {
    }
    $("#DDL_Line").igCombo("deselectAll");
    $('#TxtPlanQty').val(0);
    $('#TxtHour').val(0);
    $('#TxtOperator').val(0);
    $('#TxtEff').val(0);
}
function DisabledEnabledEditPlan(_Disabled) {

    $("#DDL_Premises").igCombo({ disabled: _Disabled });
    $("#DDL_Style").igCombo({ disabled: _Disabled });

    try {
        $("#DDL_KeyNumber").igCombo({ disabled: _Disabled });
        $("#DDL_Desc").igCombo({ disabled: _Disabled });
    }
    catch (err) {
    }

    $("#DDL_Line").igCombo({ disabled: _Disabled });
    $('#TxtFromDate').prop('disabled', _Disabled);
    $('#TxtToDate').prop('disabled', _Disabled);

    //$('#TxtPlanQty').prop('disabled', true);
    //$('#TxtHour').prop('disabled', true);
    //$('#TxtOperator').prop('disabled', true);
    //$('#TxtEff').prop('disabled', true);
}
function ValidateEdit() {
    var Premises = GetSelectedItemfromDropDown('DDL_Premises').replace(/,\s*$/, "").trim();
    var Style = GetSelectedItemfromDropDown('DDL_Style').replace(/,\s*$/, "").trim();
    var KeyNumber = GetSelectedItemfromDropDown('DDL_KeyNumber').replace(/,\s*$/, "").trim();
    var Desc = GetSelectedItemfromDropDown('DDL_Desc').replace(/,\s*$/, "").trim();
    var LineNo = GetSelectedItemfromDropDown('DDL_Line').replace(/,\s*$/, "").trim();
    var LearningCurve = GetSelectedItemfromDropDown('DDL_LearningCurve').replace(/,\s*$/, "").trim();


    var FDate = $('#TxtFromDate').val();
    var TDate = $('#TxtToDate').val();
    var PlanQty = $('#TxtPlanQty').val();
    var Hour = $('#TxtHour').val();
    var OP = $('#TxtOperator').val();
    var Eff = $('#TxtEff').val();

    var OpenType = $("#dlgAddEditPlan").data('SaveType');

    if (Premises == "" || Premises == "0") {
        alert('Please select Premises !');
        return false;
    }
    if (OpenType == 2) {

        if (LearningCurve == "" || LearningCurve == "0") {
            alert('Please select Learning Curve !');
            return false;
        }
    }

    if (Style == "" || Style == "0") {
        alert('Please select Style !');
        return false;
    }

    if (KeyNumber == "" || KeyNumber == "0") {
        alert('Please select Key Number !');
        return false;
    }

    if (Desc == "" || Desc == "0") {
        alert('Please select Description !');
        return false;
    }
    if (LineNo == "" || LineNo == "0") {
        alert('Please select Line !');
        return false;
    }
    if (FDate == "" || FDate == "0") {
        alert('Please select From Date !');
        return false;
    }

    if (TDate == "" || TDate == "0") {
        alert('Please select From Date !');
        return false;
    }
    if (PlanQty == "" || PlanQty == "0") {
        alert('Please enter Plan Qty !');
        return false;
    }
    if (Hour == "" || Hour == "0") {
        alert('Please enter Hour !');
        return false;
    }
    if (OP == "" || OP == "0") {
        alert('Please enter Operator !');
        return false;
    }

    if (Eff == "" || Eff == "0") {
        alert('Please enter Efficiency !');
        return false;
    }
    return true;
}
function restrictInput(myfield, event, restrictionType, checkdot) {
    if (restrictionType == 'integerOnly') {
        $(myfield).val($(myfield).val().replace(/[^\d].+/, ""));
        if ((event.which < 48 || event.which > 57)) {
            event.preventDefault();
        }
    }
    else if (restrictionType == 'digitsOnly') {
        $(myfield).val($(myfield).val().replace(/[^0-9\.]/g, ''));
        if ((event.which != 46 || $(this).val().indexOf('.') != -1) && (event.which < 48 || event.which > 57)) {
            event.preventDefault();
        }
    }


}
function ValidateOrderQty() {
    var Success = false;
    var PlanQty = $('#TxtPlanQty').val();

    var KeyNumber = GetSelectedItemfromDropDown('DDL_KeyNumber').replace(/,\s*$/, "").trim();
    var Compcode = GetSelectedItemfromDropDown('DDL_Premises').replace(/,\s*$/, "").trim();
    var LineNo = GetSelectedItemfromDropDown('DDL_Line').replace(/,\s*$/, "").trim();
    var Style = GetSelectedItemfromDropDown('DDL_Style').replace(/,\s*$/, "").trim();
    var FDate = $('#TxtFromDate').val();
    var TDate = $('#TxtToDate').val();
    var Mode = $("#dlgAddEditPlan").data('SaveType');
    var LearningCurve = GetSelectedItemfromDropDown('DDL_LearningCurve').replace(/,\s*$/, "").trim();


    $.ajax({
        type: "POST",
        url: URL + "/ValidateOrderQty",
        dataType: 'json',
        async: false,
        data: "{PlanQty:" + JSON.stringify(PlanQty) + ",KeyNumber:" + JSON.stringify(KeyNumber) + ",Compcode:" + JSON.stringify(Compcode) +
            ",LineNo:" + JSON.stringify(LineNo) + ",LineNo:" + JSON.stringify(LineNo) + ",Style:" + JSON.stringify(Style) + ",FDate:" + JSON.stringify(FDate) +
            ",TDate:" + JSON.stringify(TDate) + ",Mode:" + JSON.stringify(Mode) + ",LearningCurve:" + JSON.stringify(LearningCurve) +

            "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d != '') {
                alert(response.d);
                Success = false;
            }
            else {
                Success = true;
            }
        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here
        }
    });
    //done after here
    return Success;
};
function CheckedAllItems(Ctrl, CtrlDDL) {

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}
function GetEffLearningCurve(Compcode, StyleId, Key_Number, NewStatDate, LineNo, SMV, CurrDays) {

    var Success = '';

    $.ajax({
        type: "POST",
        url: URL + "/GetEff_LearningCurve",
        dataType: 'json',
        async: false,
        data: "{Key_Number:" + JSON.stringify(Key_Number) + ",Compcode:" + JSON.stringify(Compcode) +
            ",LineNo:" + JSON.stringify(LineNo) + ",StyleId:" + JSON.stringify(StyleId) +
            ",NewStatDate:" + JSON.stringify(NewStatDate) + ",SMV:" + JSON.stringify(SMV) + ",CurrDays:" + JSON.stringify(CurrDays) +

            "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d != '') {
                Success = response.d;
            }
            else {
                Success = '';
            }
        },
        error: function (textStatus, errorThrown) {
            Success = '';//doesnt goes here
        }
    });
    //done after here
    return Success;
}
function OpenCostCompare(FRKeyNO, KeyNo, OpenType, RowID, ColI) {

    var Ctooptip = $("#tbl-" + RowID + '-' + ColI).attr("data-tooltip").split('~');
    var Compcode = $("#HCompcode-" + RowID + '-1').val();
    var LineNo = $("#tbl-" + RowID + '-' + 1).attr("data-tooltip");
    var StyleId = Ctooptip[11];
    var ColourCode = Ctooptip[1];
    var SMV = Ctooptip[6];
    var Eff = Ctooptip[8];

    $("#dlgCostCompare").data('SMV', SMV);
    $("#dlgCostCompare").data('Eff', Eff);
    $("#dlgCostCompare").data('StyleId', StyleId);
    $("#dlgCostCompare").data('Compcode', Compcode);
    $("#dlgCostCompare").data('LineNo', LineNo);


    Bind_MinStrip(Compcode, StyleId, LineNo, ColourCode);

    $("#dlgCostCompare").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        width: 'auto',
        title: 'Cost Comparison...',
        buttons: {
            "Apply": function () {
                SaveApplied();
                $(this).dialog("close");
            },
            "Cancel": function () {
                $(this).dialog("close");
            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");
}
function Bind_MinStrip(Compcode, Style, Line, ColourCode) {

    var FDate = $("#txtFrom").val();
    var TDate = $("#txtTo").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindMinistrip",
            contentType: "application/json; charset=utf-8",
            data: { FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate), Compcode: JSON.stringify(Compcode), Style: JSON.stringify(Style), Line: JSON.stringify(Line), ColourCode: JSON.stringify(ColourCode) },
            dataType: "json",
            async: false,
            success: function (response) {
                var strtbl = response.d;

                $("#TblCompare1").empty();
                $("#TblCompare1").append(response.d);

                $("#TblCompare2").empty();
                var Table2 = strtbl.replace(/tblMini1-/g, 'tblMini2-').replace(/HourChange/g, 'HourChange2').replace(/OperatorChange/g, 'OperatorChange2').replace(/TblHour1-/g, 'TblHour2-').replace(/TblOP1-/g, 'TblOP2-').replace(/DisplayData/g, 'style="display:none"').replace(/headPlanDate1/g, 'headPlanDate2');

                $("#TblCompare2").append(Table2);
                var Table3 = strtbl.replace(/tblMini1-/g, 'tblMini3-').replace(/HourChange/g, 'HourChange3').replace(/OperatorChange/g, 'OperatorChange3').replace(/TblHour1-/g, 'TblHour3-').replace(/TblOP1-/g, 'TblOP3-').replace(/DisplayData/g, 'style="display:none"').replace(/headPlanDate1/g, 'headPlanDate3');

                $("#TblCompare3").empty();
                $("#TblCompare3").append(Table3);

                // showColumnCount();    



            },
            failure: function (errMsg) {
                $('#personDataTable').text(errMsg);
            }
        });
}
function HourChange(RowId, ColId) {

    var Ctrl = '#tblMini1-' + RowId + '-' + ColId;

    var Ctooptip = $(Ctrl).attr("data-tooltip").split('~');

    var SMV = $("#dlgCostCompare").data('SMV');
    var Eff = Ctooptip[8]; //$("#dlgCostCompare").data('Eff');
    var Hour = $('#TblHour1-' + RowId + '-' + ColId).val();
    var Opr = $('#TblOP1-' + RowId + '-' + ColId).val();

    if (Hour > 14) {
        alert('Can`t enter more than 14 hour !');
        $('#TblHour1-' + RowId + '-' + ColId).val(14);
        Hour = 14;

    }

    //var DayMinut = (Hour * Opr * 60);
    //var DayQty = DayMinut / SMV;
    //var NewPlanQty = parseInt(((DayQty * Eff) / 100).toFixed(0));

    var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);

    var spnId = 'dragtarget' + RowId + '-' + ColId;

    $(Ctrl).find('span[id=' + spnId + ']').text(NewPlanQty);
    ChangeTooltip(1, RowId, ColId, NewPlanQty, Hour, Opr);


}
function HourChange2(RowId, ColId) {

    var Ctrl = '#tblMini2-' + RowId + '-' + ColId;
    var Ctooptip = $(Ctrl).attr("data-tooltip").split('~');

    var SMV = $("#dlgCostCompare").data('SMV');
    var Eff = Ctooptip[8];// $("#dlgCostCompare").data('Eff');
    var Hour = $('#TblHour2-' + RowId + '-' + ColId).val();
    var Opr = $('#TblOP2-' + RowId + '-' + ColId).val();


    if (Hour > 14) {
        alert('Can`t enter more than 14 hour !');
        $('#TblHour1-' + RowId + '-' + ColId).val(14);
        Hour = 14;

    }

    //var DayMinut = (Hour * Opr * 60);
    //var DayQty = DayMinut / SMV;
    //var NewPlanQty = parseInt(((DayQty * Eff) / 100).toFixed(0));

    var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);
    var spnId = 'dragtarget' + RowId + '-' + ColId;

    $(Ctrl).find('span[id=' + spnId + ']').text(NewPlanQty);
    ChangeTooltip(2, RowId, ColId, NewPlanQty, Hour, Opr);

}
function HourChange3(RowId, ColId) {
    var Ctrl = '#tblMini3-' + RowId + '-' + ColId;
    var Ctooptip = $(Ctrl).attr("data-tooltip").split('~');

    var SMV = $("#dlgCostCompare").data('SMV');
    var Eff = Ctooptip[8];// $("#dlgCostCompare").data('Eff');
    var Hour = $('#TblHour3-' + RowId + '-' + ColId).val();
    var Opr = $('#TblOP3-' + RowId + '-' + ColId).val();


    if (Hour > 14) {
        alert('Can`t enter more than 14 hour !');
        $('#TblHour1-' + RowId + '-' + ColId).val(14);
        Hour = 14;

    }

    //var DayMinut = (Hour * Opr * 60);
    //var DayQty = DayMinut / SMV;
    //var NewPlanQty = parseInt(((DayQty * Eff) / 100).toFixed(0));

    var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);

    var spnId = 'dragtarget' + RowId + '-' + ColId;

    $(Ctrl).find('span[id=' + spnId + ']').text(NewPlanQty);
    ChangeTooltip(3, RowId, ColId, NewPlanQty, Hour, Opr);


}
function OperatorChange(RowId, ColId) {
    var Ctrl = '#tblMini1-' + RowId + '-' + ColId;
    var Ctooptip = $(Ctrl).attr("data-tooltip").split('~');

    var SMV = $("#dlgCostCompare").data('SMV');
    var Eff = Ctooptip[8];// $("#dlgCostCompare").data('Eff');
    var Hour = $('#TblHour1-' + RowId + '-' + ColId).val();
    var Opr = $('#TblOP1-' + RowId + '-' + ColId).val();

    //var DayMinut = (Hour * Opr * 60);
    //var DayQty = DayMinut / SMV;
    //var NewPlanQty = parseInt(((DayQty * Eff) / 100).toFixed(0));

    var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);

    var spnId = 'dragtarget' + RowId + '-' + ColId;

    $(Ctrl).find('span[id=' + spnId + ']').text(NewPlanQty);
    ChangeTooltip(1, RowId, ColId, NewPlanQty, Hour, Opr);
}
function OperatorChange2(RowId, ColId) {

    var Ctrl = '#tblMini2-' + RowId + '-' + ColId;
    var Ctooptip = $(Ctrl).attr("data-tooltip").split('~');

    var SMV = $("#dlgCostCompare").data('SMV');
    var Eff = Ctooptip[8];// $("#dlgCostCompare").data('Eff');
    var Hour = $('#TblHour2-' + RowId + '-' + ColId).val();
    var Opr = $('#TblOP2-' + RowId + '-' + ColId).val();

    //var DayMinut = (Hour * Opr * 60);
    //var DayQty = DayMinut / SMV;
    //var NewPlanQty = parseInt(((DayQty * Eff) / 100).toFixed(0));

    var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);

    var spnId = 'dragtarget' + RowId + '-' + ColId;
    $(Ctrl).find('span[id=' + spnId + ']').text(NewPlanQty);
    ChangeTooltip(2, RowId, ColId, NewPlanQty, Hour, Opr);
}
function OperatorChange3(RowId, ColId) {

    var Ctrl = '#tblMini3-' + RowId + '-' + ColId;
    var Ctooptip = $(Ctrl).attr("data-tooltip").split('~');

    var SMV = $("#dlgCostCompare").data('SMV');
    var Eff = Ctooptip[8];// $("#dlgCostCompare").data('Eff');
    var Hour = $('#TblHour3-' + RowId + '-' + ColId).val();
    var Opr = $('#TblOP3-' + RowId + '-' + ColId).val();

    //var DayMinut = (Hour * Opr * 60);
    //var DayQty = DayMinut / SMV;
    //var NewPlanQty = parseInt(((DayQty * Eff) / 100).toFixed(0));

    var NewPlanQty = PlanQtyCalculation(Hour, Opr, SMV, Eff);
    var spnId = 'dragtarget' + RowId + '-' + ColId;
    $(Ctrl).find('span[id=' + spnId + ']').text(NewPlanQty);

    ChangeTooltip(3, RowId, ColId, NewPlanQty, Hour, Opr);
}
function PlanQtyCalculation(Hour, Opr, SMV, Eff) {

    var DayMinut = (Hour * Opr * 60);
    var DayQty = DayMinut / SMV;
    var NewPlanQty = parseInt(((DayQty * Eff) / 100).toFixed(0));

    return NewPlanQty;
}
function ChangeTooltip(Tblid, RowId, ColId, NewQty, NewHour, NewOP) {

    var Ctrl = '#tblMini' + Tblid + '-' + RowId + '-' + ColId;
    var Ctooptip = $(Ctrl).attr("data-tooltip").split('~');

    $(Ctrl).removeAttr('data-tooltip');
    $(Ctrl).attr('data-tooltip', NewQty + '~' + Cdatatooltip[1] + '~' + Cdatatooltip[2] + '~' + Cdatatooltip[3] + '~' + NewHour + '~' + NewOP + '~' + Cdatatooltip[6] + '~' + Cdatatooltip[7] + '~' + Cdatatooltip[8] + '~' + Cdatatooltip[9] + '~' + Cdatatooltip[10] + '~' + Cdatatooltip[11] + '~' + Cdatatooltip[12] + '~' + Cdatatooltip[13] + '~' + Cdatatooltip[14] + '~' + Cdatatooltip[15]);
}
function GetAppliedValues() {

    var radioValue = $("input[name='RdChoosePlan']:checked").val();
    var CtrlId = radioValue;

    var tablename = 'TblCompare' + radioValue;


    var GridJdata = new Array();
    var RowLength = $('#' + tablename + ' tr').length;

    var ColLength = $("#" + tablename).find('tr')[2].cells.length;
    var Rowdatastring = "";


    var RowId = 1;
    for (var j = 2; j < ColLength; j++) {

        ColId = j;

        var Ctrl = '#tblMini' + CtrlId + '-' + RowId + '-' + ColId;
        var spnId = 'dragtarget' + RowId + '-' + ColId;

        var PlanQty = $(Ctrl).find('span[id=' + spnId + ']').text();


        var Hour = $('#TblHour' + CtrlId + '-' + RowId + '-' + ColId).val();
        var Opr = $('#TblOP' + CtrlId + '-' + RowId + '-' + ColId).val();


        if (typeof PlanQty === 'undefined' || typeof Hour === 'undefined' || typeof Opr === 'undefined') {
            continue;
        }
        var SMV = $("#dlgCostCompare").data('SMV');
        var Eff = $("#dlgCostCompare").data('Eff');
        var StyleId = $("#dlgCostCompare").data('StyleId');
        var Compcode = $("#dlgCostCompare").data('Compcode');
        var LineNo = $("#dlgCostCompare").data('LineNo');

        var NewPlanDate = $("#headPlanDate1-" + ColId).attr("data-tooltip");


        Rowdatastring += Compcode + '~' + NewPlanDate + '~' + LineNo + '~' + StyleId + '~' + PlanQty + '~' + Hour + '~' + Opr + '@';


    }


    return Rowdatastring;

}
function SaveApplied() {
    var AllString = GetAppliedValues();

    $.ajax({
        type: 'POST',
        url: URL + "/DataApplied",
        data: "{TableString:" + JSON.stringify(AllString) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            alert("Record saved successfully !");
            BindData('', '');

        }
    });
}
function UpdateDetailINLine(event) {
    var Newrow = $("#dlgAddEditPlan").data('RowID');
    var ColI = $("#dlgAddEditPlan").data('ColI');

    var id = "tbl-" + Newrow + '-' + ColI;

    preid = $("#tbl-" + Newrow + '-' + ColI);

    drop(event, id, Newrow, ColI, 1, '#tbl-', '#personDataTable');
}
function DateCompare(ExfactDate, PlanDate, Days, Type) {
    var Success = true;

    $.ajax({
        type: "POST",
        url: URL + "/CompareDates",
        dataType: 'json',
        async: false,
        data: "{ExfactDate:" + JSON.stringify(ExfactDate) + ",PlanDate:" + JSON.stringify(PlanDate) + ",Days:" + JSON.stringify(Days) +
            ",Type:" + JSON.stringify(Type) +
            "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d == 0) {
                Success = false;
            }
            else {
                Success = true;
            }
        },
        error: function (textStatus, errorThrown) {
            Success = false;
        }
    });

    return Success;


    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/CompareDates",
    //    contentType: "application/json; charset=utf-8",
    //    data: { ExfactDate: JSON.stringify(ExfactDate), PlanDate: JSON.stringify(PlanDate), Days: JSON.stringify(Days), Type: JSON.stringify(Type) },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function LockUnlock(FRKeyNO, KeyNo, OpenType, RowID, ColID, StyleId, TdId) {
    $('#div_CellClick').data('RowID', RowID);
    $('#div_CellClick').data('ColID', ColID);
    $('#div_CellClick').data('StyleId', StyleId);

    var tableid = TdId + RowID + '-' + ColID;

    if ($('#ChkLockUnlock').prop('checked')) {
        //  $(tableid).addClass("fa fa-lock");
        $('#lblLock').text('Unlocked');
    }
    else {
        $('#lblLock').text('Lock');
        //$(tableid).removeClass("fa fa-lock");
    }
}

//function ExchangeCompareData(NewStrip, PreStrip, PeakQty, HrChange, TdId, TableId) {

//    var radioValue = $("input[name='RdChoosePlan']:checked").val();
//    var CtrlId = radioValue;

//    var Ctrl = '#tblMini' + CtrlId + '-' + RowId + '-' + ColId;
//    var spnId = 'dragtarget' + RowId + '-' + ColId;

//    var PlanQty = $(Ctrl).find('span[id=' + spnId + ']').text();

//    if (PeakQty == 0) {
//        for (var i = 0; i < PreStrip.length; i++) {

//            var crid = NewStrip[i];
//            var prvid = PreStrip[i];

//            var CurrData = $(crid).html();
//            var prData = $(prvid).html();

//            DataExchange(crid, prvid, CurrData, prData);

//        }
//    }
//    else {
//        var TransferQty = 0;
//        var ActTransferQty = 0;
//        var BalTransferQty = 0;

//        for (var i = 0; i < PreStrip.length; i++) {
//            var CurrSpanId = $(PreStrip[i]).find('span').attr('id');
//            TransferQty += parseInt($("#" + CurrSpanId).text()) || 0;

//            var crid = NewStrip[i];
//            var prvid = PreStrip[i];
//        }
//        ActTransferQty = TransferQty;

//        BalTransferQty = ActTransferQty - TransferQty;

//        //Also add Current Cell Qty Where we put The Qty
//        for (var i = 0; i < NewStrip.length; i++) {
//            var CurrSpanId = $(NewStrip[i]).find('span').attr('id');

//            if (jQuery.inArray(NewStrip[i], PreStrip) == -1) {
//                TransferQty += parseInt($("#" + CurrSpanId).text()) || 0;
//            }
//        }

//        var Qty = 0;

//        var Cid;
//        var lastId;
//        var CStyle;
//        var Cdatatooltip;
//        var Cid = $(NewStrip[0]).attr('id').split('-');
//        for (var i = Cid[2]; (i > 1) ; i--) {

//            if (typeof $("#tbl-" + Cid[1] + '-' + i).attr("data-tooltip") !== 'undefined'
//                && $("#tbl-" + Cid[1] + '-' + i).attr("data-tooltip") != 'Holiday'
//                && $("#tbl-" + Cid[1] + '-' + i).attr("data-tooltip") != '') {

//                var lastId = "#tbl-" + Cid[1] + '-' + i;
//                var CStyle = $(lastId).attr('style');
//                Cdatatooltip = $(lastId).attr('data-tooltip').split('~');
//                break;
//            }

//        }

//        var Key_Number = Cdatatooltip[10];

//        var WorkingStrip = [];
//        debugger;
//        for (var i = 0; i < NewStrip.length && TransferQty > 0; i++) {

//            var CtrlNew = NewStrip[i];
//            WorkingStrip.push(CtrlNew);

//            var CtrlNArr = CtrlNew.split('-');
//            var Row = CtrlNArr[1];
//            var Col = CtrlNArr[2];

//            var Hour = ($('#TxtCustomHour').val().trim() == '' ? 0 : $('#TxtCustomHour').val());
//            if (Hour == 0) {
//                Hour = Cdatatooltip[4];
//            }

//            if (HrChange == 1) {
//                if ($("#ChkHourAll").prop('checked') || i == 0) {
//                    Hour = $("#TxtHour").val();
//                }
//                else {

//                    var Prlength = i > PreStrip.length ? PreStrip.length : i;
//                    lastId = PreStrip[Prlength];
//                    Cdatatooltip = $(lastId).attr('data-tooltip').split('~');
//                }
//            }


//            var Opr = Cdatatooltip[5];
//            var SMV = Cdatatooltip[6];

//            TransferQty = CalCulatePlanQty(Hour, Opr, SMV, TransferQty, lastId, Row, Col, TdId, TableId, 0);
//        }

//        TransferQty = BalTransferQty;
//        for (var i = 0; i < PreStrip.length; i++) {
//            var prvid = PreStrip[i];

//            if (jQuery.inArray(PreStrip[i], WorkingStrip) == -1) {

//                if (TransferQty > 0) {

//                    var CtrlNArr = prvid.split('-');
//                    var Row = CtrlNArr[1];
//                    var Col = CtrlNArr[2];

//                    var Cdatatooltip = $(prvid).attr('data-tooltip').split('~');

//                    var Hour = Cdatatooltip[4];
//                    var Opr = Cdatatooltip[5];
//                    var SMV = Cdatatooltip[6];

//                    TransferQty = CalCulatePlanQty(Hour, Opr, SMV, TransferQty, prvid, Row, Col, TdId, TableId, 0);

//                }
//                else {
//                    var PreSpanId = $(prvid).find('span').attr('id');
//                    $("#" + PreSpanId).text("");

//                    $(prvid).removeAttr('data-tooltip');
//                    $(prvid).attr('data-tooltip', "");
//                    $(prvid).removeAttr('style');
//                    $(prvid).removeClass(Key_Number);

//                    OuteDateRemoveAddStrikethrough("", prvid);
//                }

//            }

//        }

//    }
//}
function GlobalMasterSearchByStyle(AllStyle, AllKeyNO) {
    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

    AllKeyNO = AllKeyNO.replace(/,\s*$/, "").trim();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        if ($('#checkboxFormatterStyleMaster-' + CurrRow).is(":checked")) {
            var StyleID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
            var BuyerID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'BuyerID');
            var ShippedStatus = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'ShippedStatus');

            BindData(AllKeyNO, StyleID);
            break;
        }
    }
}