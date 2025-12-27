var URL = "ProductionViewer.aspx";
var ReportURL = "ProductionViewer.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

var DirectKeyCount = 0;

$(document).ready(function () {

    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $("#DDLBuyer").igCombo({
        dataSource: null,
        width: 150,
        height: 28,
    });

    $("#DDLStyle").igCombo({
        dataSource: null,
        width: 150,
        height: 28,
    });

    $("#DDLKeyNumber").igCombo({
        dataSource: null,
        width: 142,
        height: 28,
    });

    $('#BtnAdvancefilter').click(function () {
        if ($('#TrAdvanceFilter').is(':visible'))
            $('#TrAdvanceFilter').hide();
        else
            $('#TrAdvanceFilter').show();
    });

    $('#closeAdvanceFilter').click(function () {
        $('#TrAdvanceFilter').hide();
    });

    $('#chkDateFillter').change(function () {

        if (!$(this).is(':checked')) {
            $("#ChkDelDate").prop("disabled", true);
            $("#ChkExfactoryDate").prop("disabled", true);
            $("#txtFromDate").prop("disabled", true);
            $("#txtToDate").prop("disabled", true);
        }
        else {
            $("#ChkDelDate").prop("disabled", false);
            $("#ChkExfactoryDate").prop("disabled", false);
            $("#txtFromDate").prop("disabled", false);
            $("#txtToDate").prop("disabled", false);
        }

    });

    BindUserMultiApi("dvSamplingMerchant", 1, {
        dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Sample Mer ...'
        , searchMode: 'containsignorecase', autoComplete: true, checkboxes: true
    });

    BindUserMultiApi("dvProdMerchant", 2, {
        dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Prod Mer ...'
        , searchMode: 'containsignorecase', autoComplete: true, checkboxes: true
    });

    $("#BtnEdit").click(function () {
        BindOrderReportSummery();

        $("#DivEditOrderReport").dialog({
            width: 840,
            height: 380,
            resizable: false,
            modal: true,
            autoOpen: false,
            position: ['center', 'center'],
            title: 'Order Report Summary'

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

        $('#DivEditOrderReport').dialog('open');
        $('#DivEditOrderReport').parent().appendTo($("form:first"))
        return false;

    });

    BindDesc();
    $("#BtnSave").click(function () {
        InsertDataOrderReport();
    })

    $(document).delegate("#DDLBuyer", "igcombodropdownclosed", function (evt, ui) {//igcomboselectionchanged

        var Buyer = $("#DDLBuyer").igCombo("value");
        if (Buyer == "") {
            Buyer = 0;
        }
        if (Buyer != 0)
            BindStyle(0, Buyer);
        // var Item = $(this).igCombo("value");
        if (Buyer != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

    });

    $(document).delegate("#DDLStyle", "igcombodropdownclosed", function (evt, ui) {

        var Style = $("#DDLStyle").igCombo("value");
        var Buyer = $("#DDLBuyer").igCombo("value");
        if (Style == "") {
            Style = 0;
        }
        if (Buyer == "") {
            Buyer = 0;
        }

        BindKeyNumber(Buyer, Style, "");
        var Item = Style;//$(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

    });

    $(document).delegate("#DDLKeyNumber", "igcomboselectionchanged", function (evt, ui) {
        var Item = $(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    });
    $(document).delegate("#DDLProdPremises", "igcomboselectionchanged", function (evt, ui) {
        var Item = $(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    });
    $(document).delegate("#DDLAccessory", "igcomboselectionchanging", function (evt, ui) {

        var Item = $(this).igCombo("value");
        if (Item != '') {
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
            BindType(Item);
        }
        else {
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
        }

    });

    $('#BtnShow').click(function () {
        var ReportType = $('#HReportType').val();
        var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
        var Style = GetSelectedItemfromDropDown("DDLStyle");
        var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber");
        var StyleNO = GetSelectedItemTextfromDropDown("DDLStyle");

        GetReport(0, ReportType, Buyer, Style, StyleNO, KeyNumber, 0, '');

    });
    $('#iframe').load(function () {
        $("#wait").css("display", "none");
    });
    $('#BtnExport').click(function () {
        var ADMIN = $('#HADMINRight').val();

        if (ADMIN == "1") {
            var Premises = $("#DDLPremises").igCombo("value");
            var FromDate = $('#txtdate').val();
            var Todate = $('#txtTodate').val();
            var Buyer = ($("#DDLBuyer").igCombo("value") == "" ? "0" : $("#DDLBuyer").igCombo("value"));
            var Style = ($("#DDLStyle").igCombo("value") == "" ? "0" : $("#DDLStyle").igCombo("value"));
            var KeyNumber = $("#DDLKeyNumber").igCombo("value");

            var ProdPremises = '';
            var MultiPremises = $('#HMultiPremies').val();
            if (MultiPremises == 1)
                ProdPremises = GetSelectedItemfromDropDown("DDLProdPremises");
            else
                ProdPremises = $("#DDLProdPremises").igCombo("value");

            var Desc = GetSelectedItemfromDropDown("ddl_Desc");

            var Segment = $('#ddl_Segment').find('option:selected').val();
            var DetailReport = $("input[name='DetailReport']:checked").val();
            var Qty = $('#txtShortShipped').val();
            var QtyType = $('#ddlBalQty').find('option:selected').val();

            var Download = "", Row = "", DirectKeyNo = "";


            var page = "/ExportOrder/Report/BuyerOrder_Report/ExportMasterData.aspx?";
            page += "&Compcode=" + Premises + "&FDate=" + FromDate + "&TDate=" + Todate + "&Buyer=" + Buyer + "&Style=" + Style + "&Key_Number=" + KeyNumber + "";
            page += "&Qty=" + Qty + "&QtyType=" + QtyType + "&Download=" + Download + "&Desc=" + Desc + "&Row=" + Row + "&DirectKeyNo=" + DirectKeyNo + "";
            page += "&Segment=" + Segment + "&DetailReport=" + DetailReport + "";

            var $dialog = $('<div></div>')
                           .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                           .dialog({
                               autoOpen: true,
                               modal: true,
                               //show: 'blind',
                               //hide: 'blind',
                               height: 300,
                               width: 400,
                               title: "Export Master..."
                           }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
        else {
            callFromChild();
        }
    });

    $('#txtdate').change(function () {
        $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
    });
    $('#txtTodate').change(function () {
        $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
    });
    BindAccessory();
    BindFabric();
    $('#DDLType').igCombo({ dataSource: null, height: 25, });
    $("#ddlDownload").change(function () {
        var download = $("#ddlDownload").find("option:selected").val();

        var ReportType = $('#HReportType').val();
        var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
        var Style = GetSelectedItemfromDropDown("DDLStyle");
        var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber");
        var StyleNO = GetSelectedItemTextfromDropDown("DDLStyle");

        GetReport(0, ReportType, Buyer, Style, StyleNO, KeyNumber, download, '');
    });

});

function BindOrderReportSummery() {

    var Premises = ($("#DDLPremises").igCombo("value") == "" ? "0" : $("#DDLPremises").igCombo("value"));
    var FromDate = $('#txtdate').val();
    var Todate = $('#txtTodate').val();

    var ShortShippedQty = $("#txtShortShipped").val();

    var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
    var Style = GetSelectedItemfromDropDown("DDLStyle");
    var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber");
    var StyleNO = GetSelectedItemTextfromDropDown("DDLStyle");
    var ddlQty = $("#ddlBalQty").find("option:selected").val();

    $('#OrderReportSummery').jqGrid('GridUnload')
    $("#OrderReportSummery").jqGrid({
        url: URL + "/OrderReportSummaryEdit",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Premises, FDate: FromDate, TDate: Todate
                , Buyer: Buyer, Style: Style, KeyNo: KeyNumber, ShortShippedQty: ShortShippedQty, QtyType: ddlQty
        },
        colNames: ['<label class="headerGrid">Premises</label>', '<label class="headerGrid">Style No</label>', '<label class="headerGrid">Key Number</label>'
            , '<label class="headerGridtxt">Fresh (First)</label>', '<label class="headerGridtxt">Fresh (Second)</label>', 'Reject'
            , '<label class="headerGridtxt">P/C Reject</label>', '<label class="headerGrid">Top /Sample</label>', 'Other', 'Short', 'Remarks', '', ''],
        colModel: [

                    { name: 'Premises', index: 'Premises', align: 'left', width: 100 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 100 },
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                    { name: 'Fresh_First', index: 'Fresh_First', align: 'center', width: 100, formatter: txtFresh_First },
                    { name: 'Fresh_Second', index: 'Fresh_Second', align: 'center', width: 100, formatter: txtFresh_Second },
                    { name: 'Reject', index: 'Reject', align: 'center', width: 100, formatter: txtReject },
                    { name: 'PCS_Reject', index: 'PCS_Reject', align: 'center', width: 100, formatter: txtPCS_Reject },
                    { name: 'Top_Sample', index: 'Top_Sample', align: 'center', width: 100, formatter: txtTop_Sample },
                    { name: 'Others', index: 'Others', align: 'center', width: 100, formatter: txtOthers },
                    { name: 'Short', index: 'Short', align: 'center', width: 100, formatter: txtShort },
                    { name: 'Remarks', index: 'Remarks', align: 'center', width: 100, formatter: Remarks },
                    { name: 'StyleId', index: 'StyleId', align: 'left', width: 100, hidden: true },
                    { name: 'CompCode', index: 'CompCode', align: 'left', width: 100, hidden: true },
        ],

        height: 250,
        pager: '#Pagging',
        height: 240,
        width: 800,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 200, 500, 1000, 10000],
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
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

        },
        loadComplete: function (data) {


        },
    });

}
function GetGridData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#OrderReportSummery").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;


        GridJdata[Arrindex] = {

            "Key_Number": $('#OrderReportSummery').jqGrid('getCell', CurrRow, 'Key_Number')
            , "Premises": $('#OrderReportSummery').jqGrid('getCell', CurrRow, 'Premises')
            , "Fresh_First": ($('#txtFresh_First-' + CurrRow).val() == "" ? "0" : $('#txtFresh_First-' + CurrRow).val())
            , "Fresh_Second": ($('#txtFresh_Second-' + CurrRow).val() == "" ? "0" : $('#txtFresh_Second-' + CurrRow).val())
            , "Reject": ($('#txtReject-' + CurrRow).val() == "" ? "0" : $('#txtReject-' + CurrRow).val())
            , "PCS_Reject": ($('#txtPCS_Reject-' + CurrRow).val() == "" ? "0" : $('#txtPCS_Reject-' + CurrRow).val())
            , "Top_Sample": ($('#txtTop_Sample-' + CurrRow).val() == "" ? "0" : $('#txtTop_Sample-' + CurrRow).val())
            , "Others": ($('#txtOthers-' + CurrRow).val() == "" ? "0" : $('#txtOthers-' + CurrRow).val())
            , "Short": ($('#txtShort-' + CurrRow).val() == "" ? "0" : $('#txtShort-' + CurrRow).val())
            , "Remarks": $('#Remarks-' + CurrRow).val()
            , "StyleId": $('#OrderReportSummery').jqGrid('getCell', CurrRow, 'StyleId')
        }
        Arrindex += 1;

    }
    return GridJdata;

}
function InsertDataOrderReport() {

    var GridJdata = GetGridData();

    $.ajax({
        type: 'POST',
        url: URL + "/InsertData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert("Record saved Sucessfully !");

            } else {
                alert('Some Error Occured, Please Try Again.');

            }
        }
    });
}
function txtFresh_First(cellvalue, options, rowObject) {
    return ' <input type="text" value="' + cellvalue + '" style="" id="txtFresh_First-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtFresh_Second(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtFresh_Second-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtReject(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtReject-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtPCS_Reject(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtPCS_Reject-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtTop_Sample(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtTop_Sample-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtOthers(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtOthers-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtShort(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtShort-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function Remarks(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="width:60px;font-size:10px" id="Remarks-' + options.rowId + '" class="txtgrid"   />';
}

function CommonLoad(CompCode, ReportType, UserProfile, MultiPremises, MailFlag, FDate, TDate, ShortQty, DirectkeyNo, ADMIN) {

    $('#HMailFlag').val(MailFlag);
    $('#HADMINRight').val(ADMIN);
    $('#HDirectkeyNo').val(DirectkeyNo);
    $("#lblPageHead").text("");
    $("#dv_Desc").hide();

    if (ReportType == "19") {
        $('#txtdate').datepicker({
            changeMonth: true,
            changeYear: true,
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "-1");

        $('#txtTodate').datepicker({
            changeMonth: true,
            changeYear: true,
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "-1");
    }
    else {
        $('#txtdate').datepicker({
            changeMonth: true,
            changeYear: true,
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "-30");

        $('#txtTodate').datepicker({
            changeMonth: true,
            changeYear: true,
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "0");
    }

    if (FDate != "")
        $('#txtdate').val(FDate);
    if (TDate != "")
        $('#txtTodate').val(TDate);
    $('#txtShortShipped').val(ShortQty);

    $('#HReportType').val(ReportType);
    $('#HMultiPremies').val(MultiPremises);

    $('#TRCutToShip').hide();
    $("#BtnAdvancefilter").hide();
    $("#dv_Report").hide();

    $(".TRSegment").hide();
    $("#spnReportType").hide();
    $("#ddl_ReportPattern").igCombo({ width: 140 });

    $('.TRReportType').hide();

    if ((ReportType == "3" || ReportType == "4" || ReportType == "6" || ReportType == "9")) {
        if (ReportType == "3")
            $("#lblPageHead").text("SHIPMENT CHECKLIST");
        else if (ReportType == "4")
            $("#lblPageHead").text("MONTHLY SHIPMENT CHECKLIST");
        else if (ReportType == "6" || ReportType == "9")
            $("#lblPageHead").text("STYLE WISE SHIPMENT");

        $('#Td1').show();
        $('#Td2').show();
        $('#Td3').hide();
        //  $('#Td4').hide();
        $('#TRStyleDetail').show();
    }

    $("#ddlDownload").hide();
    $("#BtnPrint").hide();
    $("#trMerchant").hide();
    $("#trQty").hide();
    $("#trGroupProd").hide();

    $("#trAccessory").hide();
    $("#trFabric").hide();
    $("#trGroupSupplier").hide();
    $("#TDShortShipped").hide();
    $("#DDLStatus").hide();
    $("#trMOQ").hide();
    $("#trBudVsAct").hide();


    if (ReportType == "11" || ReportType == "24") {
        $('#Td1').show();
        $('#Td2').show();
        $('#Td3').show();
        $('#Td4').show();
        $('#TRStyleDetail').show();
        $("#BtnAdvancefilter").show();
        $("#iframe").hide();
        $("#dv_Report").show();

        $("#trMerchant").show();

        if (ReportType == "11") {
            $("#lblPageHead").text("PRODUCTION BUD VS ACTUAL");
            $("#trQty").show();
            $("#trGroupProd").show();
        }
        if (ReportType == "24") {
            $("#lblPageHead").text("BUD VS ACTUAL");
            $("#trBudVsAct").show();
        }
    }

    if (ReportType == "12") {
        $("#lblPageHead").text("ACCESSORY GRN ANALYSIS");
        $('#Td1').show();
        $('#Td2').show();
        $('#Td3').show();
        $('#Td4').show();
        $('#TRStyleDetail').show();
        $("#BtnAdvancefilter").show();
        $("#iframe").hide();
        $("#dv_Report").show();

        $('#TRStyleDetail').hide();
        $('.TRReportType').show();

        $("#trAccessory").show();
        $("#trGroupSupplier").show();
    }

    if ((ReportType == "13" && DirectkeyNo == "") || (ReportType == "25" && DirectkeyNo == "") || ReportType == "23") {
        if (ReportType == "23") {
            $("#lblPageHead").text("YARN PO STATUS");
            $("#BtnPrint").show();
        }
        else {
            $("#lblPageHead").text("LEFT OVER REPORT");
            $("#BtnAdvancefilter").show();
        }

        $('#Td1').show();
        $('#Td2').show();
        $('#Td3').show();
        $('#Td4').show();
        $('#trvendor').hide();
        $('#TRStyleDetail').show();

        $("#iframe").hide();
        $(".ProdPremises").hide();

        $("#dv_Report").show();

        $("#trMerchant").show();

        $("#lblQty").text("Value");

        $(".TrStatus").hide();
        $("#trQty").show();

        $("#trGroupProd").hide();

        if (ReportType != "25") {
            $("#trAccessory").show();
            $("#trFabric").hide();
        }
        else if (ReportType == "25") {
            $("#trFabric").show();
            $("#trAccessory").hide();
        }
        else {
            $("#lblQty").text("");
            $("#ddlQty").find("option").remove();
            $("#ddlQty").append("<option value='Value >='>Value >= </option>");
            $("#ddlQty").append("<option value='Value <='>Value <= </option>");
            $("#ddlQty").append("<option value='Qty >='>Qty >= </option>");
            $("#ddlQty").append("<option value='Qty <='>Qty <= </option>");
        }
        $("#trGroup").hide();



    }
    if ((ReportType == "13" && DirectkeyNo != "") || (ReportType == "25" && DirectkeyNo != "")) {
        $('.tr1').hide();
        $("#iframe").hide();
        $("#dv_Report").show();
        if (ReportType == "25") {
            $("#trFabric").show();
            $("#trAccessory").hide();
        }
      
    }
    if (ReportType == "13") {
        $('#trvendor').show();
    }
    if (ReportType == "19" || ReportType == "22") {
        MultiPremises = 1;

        $("#TDShortShipped").show();
        $('#Td1').show();
        $('#Td2').show();
        $('#Td3').show();
        $('#Td4').show();
        $('#TRStyleDetail').show();
        $("#BtnAdvancefilter").hide();
        $("#iframe").hide();
        $(".ProdPremises").hide();
        $("#dv_Report").show();
        $("#trMerchant").show();
        $("#lblQty").text("Value");
        $(".TrStatus").hide();
        $("#trQty").show();
        $("#trGroupProd").hide();
        $("#trAccessory").show();
        $("#trGroup").hide();

        $("#BtnPrint").show();
        $('#TRCutToShip').show();
        if (ReportType == "19") {
            $("#lblPageHead").text("Daily Shipment Report");
            $("#lblShortShipped").text("Short Shipped");
            $("#spnRemark").show();
            $("#ChkShortShipped").show();
            $("#ddlBalQty").hide();
            $("#BtnExport").show();
        }
        else {
            $("#TDShortShipped").attr("style","width: 300px;");
            $("#ddl_Segment").show();
            $("#ddlBalFillter").show();
            $("#ddlBalQty").show();
            $("#lblShortShipped").text("");
            // $("#lblShortShipped").text("Fresh (First) ");
            $("#spnRemark").hide();
            $("#ChkShortShipped").hide();
            $("#lblPageHead").text("Production Balance");
            $("#txtShortShipped").val("20");
            //$("#txtdate").val("01-Feb-2020");
            //$("#txtTodate").val("31-May-2020");
            $("#BtnExport").show();
            $("#BtnEdit").show();
            $("#dv_Desc").show();

            $(".TRSegment").show();
            $("#spnReportType").show();

            // $("#BtnShow").val("Execute");
            // $("#BtnPrint").val("Show/Print");
        }
    }


    if (ReportType == "14" || ReportType == "15") {
        if (ReportType == "14")
            $("#lblPageHead").text("COST COMPARISON PRODUCTION");

        $("#iframe").hide();
        $("#dv_Report").show();
        // $("#DDLStatus").show();
        $("#DDLStatus").igCombo({ width: 150 });
    }


    if (ReportType == "16" || ReportType == "20" || ReportType == "21") {
        if (ReportType == "16")
            $("#lblPageHead").text("STYLE FAB ACC STATUS");
        if (ReportType == "20")
            $("#lblPageHead").text("ACCESSORY STATUS");
        if (ReportType == "21")
            $("#lblPageHead").text("STYLE DETAIL");

        $("#TRDateFillter").hide();
        $("#BtnExport").show();
        $(".ProdPremises").hide();
        $("#TRStyleDetail").show();


        if (ReportType == "20")
            $("#DvRecordType").show();
    }

    if (ReportType == "17") {
        $("#lblPageHead").text("ORDER DETAIL(WITH SMV) REPORT");

        $('#Td1').show();
        $('#Td2').show();
        $('#Td3').show();
        $('#Td4').show();
        $('#TRStyleDetail').show();
        //  $("#BtnAdvancefilter").show();
        $("#iframe").hide();
        $("#dv_Report").show();

        $('#TRStyleDetail').hide();
        $('.TRReportType').hide();

    }

    if (ReportType == "4") {
        MultiPremises = 1;
        $(".TRSegment").show();
        $('#ddl_Segment').show();
    }

    BindPremises(MultiPremises);
    BindVendor(ReportType);
    BindBuyer();


    setTimeout(function () {
        if (ReportType == "16" || ReportType == "21" || ReportType == "11" || ReportType == "22") {
            $("#TxtglobalSearch").show();
        }
    }, 500);

    if ((ReportType != "19" && ReportType != "22" && ReportType != "13" && ReportType != "25") || MailFlag == "1")
        $("#DDLPremises").igCombo("value", CompCode);

    //if (UserProfile !== 'ADMIN') {
    //    $("#DDLPremises").igCombo("option", "disabled", true);
    //}
    if (MailFlag == "1") {
        setTimeout(function () {
            //GetReport(0, ReportType, Buyer, Style, KeyNumber);
            GetReport(MailFlag, 13, 0, 0, '', '', 0, '');
        }, 1000);
    }
    if (DirectkeyNo != "") {
        $("#txtShortShipped").val("0");

        setTimeout(function () {
            GetReport(0, ReportType, '', '', '', '', 1, DirectkeyNo);
        }, 2000);
    }
  

}
function OpenStyleDetail(KeyNo, STYLENO) {

    var page = "";
    page = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNo + "&StyleId=" + STYLENO;

    var $dialog = $('<div></div>')
                   .html('<iframe style="border: 0px; " src="' + page + '" width="780px" height="100%"></iframe>')
                   .dialog({
                       autoOpen: false,
                       modal: true,
                       height: 570,
                       width: 800,
                       title: ""
                   });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}


function OpenCostSummary(KeyNo, MatType) {

    var page = "";
    if (MatType == "F")
        page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=F";
    if (MatType == "A")
        page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=A";
    if (MatType == "P")
        page = "/Production/Report/ProductionDetails/DefaultPopup.aspx?Key=" + KeyNo + "&Key1=P";
    if (MatType == "O")
        page = "/TandAapproval/OtherDetailsPopup.aspx?Key=" + KeyNo + "";
    if (MatType == "All")
        page = "/ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + KeyNo + "&NReport=1&shipped=1";

    var $dialog = $('<div></div>')
                   .html('<iframe style="border: 0px; " src="' + page + '" width="780px" height="100%"></iframe>')
                   .dialog({
                       autoOpen: false,
                       modal: true,
                       height: 570,
                       width: 800,
                       title: ""
                   });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}


function GetReport(MailFlag, ReportType, Buyer, Style, StyleNO, KeyNumber, download, DirectKeyNo) {

    KeyNumber = KeyNumber.replace(/,\s*$/, "");

    if (ReportType == "13" || ReportType == "25")
        DirectkeyNo = $('#HDirectkeyNo').val();

    if (DirectKeyNo != "")
        DirectKeyCount = 1;
    else
        DirectKeyCount = 0;

    $("#wait").css("display", "block");
    var Premises = ($("#DDLPremises").igCombo("value") == "" ? "0" : $("#DDLPremises").igCombo("value"));
   
       

    var FromDate = $('#txtdate').val();
    var Todate = $('#txtTodate').val();
    //var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
    //var Style = GetSelectedItemfromDropDown("DDLStyle");
    //var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber"); 

    var MultiPremises = $('#HMultiPremies').val();
    var ProdPremises = '';
    var ddl_Segment = $("#ddl_Segment").find("option:selected").val();

    //var ReportType = $('#HReportType').val();
    ProdPremises = GetSelectedItemfromDropDown("DDLProdPremises");

    if (ReportType == "11" || ReportType == "12" || ReportType == "13" || ReportType == "14" || ReportType == "15" || ReportType == "17" || ReportType == "19" || ReportType == "22" || ReportType == "23" || ReportType == "24" || ReportType == "25") {

        var DDLStatus = '';
        if (ReportType == "14" || ReportType == "15")
            DDLStatus = ($("#DDLStatus").igCombo("value") == "" ? "0" : $("#DDLStatus").igCombo("value"));

        var dvSamplingMerchant = GetSelectedItemfromDropDown("dvSamplingMerchant");
        var dvProdMerchant = GetSelectedItemfromDropDown("dvProdMerchant");
        var Accessory = '';
        if (ReportType == "25" )
            Accessory = GetSelectedItemfromDropDown("DDLFabric");
        else
            Accessory = GetSelectedItemfromDropDown("DDLAccessory");
        var ddl_Desc = GetSelectedItemfromDropDown("ddl_Desc");

        if ((Accessory == "0" || Accessory == "") && ReportType == "12") {

            alert("Select Accessory");
            if ($('#TrAdvanceFilter').is(':visible'))
                $('#TrAdvanceFilter').hide();
            else
                $('#TrAdvanceFilter').show();

        }
        var Vendor = '';
        Vendor = GetSelectedSingleItemfromDropDown("DDLVendor");

        var AccType = GetSelectedItemfromDropDown("DDLType");
        var ddlQty = $("#ddlQty").val();

        if (ReportType == "22")
            ddlQty = $("#ddlBalQty").find("option:selected").val();

        var txtQty = $("#txtQty").val();
        var Status = $("#ddlStatus").find("option:selected").val();

        var ReportPattern = $("#ddl_ReportPattern").igCombo("value");// $("#ddl_ReportPattern").find("option:selected").val();

        var R_MOQ = $("input[name='R_MOQ']:checked").val();


        var cbCutting = 0;
        if ($('#cbCutting').is(":checked")) {
            cbCutting = 1;
        }

        var cbSewing = 0;
        if ($('#cbSewing').is(":checked")) {
            cbSewing = 1;
        }

        var cbWashing = 0;
        if ($('#cbWashing').is(":checked")) {
            cbWashing = 1;
        }

        var cbPacking = 0;
        if ($('#cbPacking').is(":checked")) {
            cbPacking = 1;
        }

        var cbFinishing = 0;
        if ($('#cbFinishing').is(":checked")) {
            cbFinishing = 1;
        }

        var GroupSupplier = 0;
        if ($('#cbSupplier').is(":checked")) {
            GroupSupplier = 1;
        }
        var ChkShortShippedRemark = $("#ChkShortShippedRemark").is(":checked") ? "1" : "0";
        var ChkShowRemark = $("#ChkShowRemark").is(":checked") ? "1" : "0";
        var ShortShipped = $("#ChkShortShipped").is(":checked") ? "1" : "0";

        var DDLCutToShip = $("#DDLCutToShip").find("option:selected").val();
        var ShortShippedQty = $("#txtShortShipped").val();

        var DetailReport = $("input[name='DetailReport']:checked").val();


        var row = "";//&& download == "2"
        if (ReportType == "22") {

            var chkkeyno = []
            $("input:checkbox[name=chkkeyno]:checked").each(function () {
                chkkeyno.push($(this).val());
            });

            row = chkkeyno.join(',');
            DDLStatus = $("#ddlBalFillter").find("option:selected").val();
            Premises = GetSelectedItemfromDropDown("DDLPremises"); 
        }
        if (ReportType == "24") {
            ReportPattern = $("#ddlBudFillterType").find("option:selected").val();
            ddlQty = $("#ddlBudVsActPer").find("option:selected").val();
            txtQty = $("#txtBudVsActPer").val();
            
        }

        var ADMINRight = $('#HADMINRight').val();


        $.ajax({
            type: "GET",
            url: ReportURL + "/BindReport",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(Premises), FDate: JSON.stringify(FromDate), TDate: JSON.stringify(Todate)
                , Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), KeyNo: JSON.stringify(KeyNumber)
                , ProdCompcode: JSON.stringify(ProdPremises), SampleMerchant: JSON.stringify(dvSamplingMerchant)
                , ProdMerchant: JSON.stringify(dvProdMerchant)
                , Qty: JSON.stringify(txtQty), QtyType: JSON.stringify(ddlQty), Status: JSON.stringify(Status)
                , Cutting: JSON.stringify(cbCutting), Sewing: JSON.stringify(cbSewing), Washing: JSON.stringify(cbWashing)
                , Packing: JSON.stringify(cbPacking), Finishing: JSON.stringify(cbFinishing)
                , Accessory: JSON.stringify(Accessory), AccType: JSON.stringify(AccType)
                , ReportType: JSON.stringify(ReportType), ReportPattern: JSON.stringify(ReportPattern)
                , GroupSupplier: JSON.stringify(GroupSupplier), DDLStatus: JSON.stringify(DDLStatus)
                , R_MOQ: JSON.stringify(R_MOQ), ShortShipped: JSON.stringify(ShortShipped)
                , DDLCutToShip: JSON.stringify(DDLCutToShip), ShortShippedQty: JSON.stringify(ShortShippedQty)
                , ChkShortShippedRemark: JSON.stringify(ChkShortShippedRemark)
                , ChkShowRemark: JSON.stringify(ChkShowRemark), download: JSON.stringify(download), ddl_Desc: JSON.stringify(ddl_Desc)
                , row: JSON.stringify(row), DirectkeyNo: JSON.stringify(DirectKeyNo), ADMINRight: JSON.stringify(ADMINRight)
                , ddl_Segment: JSON.stringify(ddl_Segment), DetailReport: JSON.stringify(DetailReport), Vendor: JSON.stringify(Vendor)
            },

            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;

                if (download != "2") {
                    $('#dv_Report').html('');
                    //   $('#Printarea').html('');
                    $('#dv_Report').append(response.d);
                }

                $('#dv_ReportPrint').html('');
                $('#dv_ReportPrint').append(response.d);

                //var MailFlag = $('#HMailFlag').val();
                if (MailFlag == "1")
                    document.write(response.d);

                // $('#Printarea').append(response.d);

                //var doc = new jsPDF();
                //doc.mymethod();

                //var specialElementHandlers = {
                //    '#loadVar': function (element, renderer) {
                //        return true;
                //    }
                //};
                //doc.fromHTML(response.d, 15, 15, {
                //    'width': 170,
                //    'elementHandlers': specialElementHandlers
                //});
                //doc.output('save', 'Download.pdf');

                var modal = document.getElementById("myModal");

                // Get the image and insert it inside the modal - use its "alt" text as a caption
                var modalImg = document.getElementById("img01");
                var captionText = document.getElementById("caption");


                var imgs = document.getElementsByClassName("PopImg");
                for (let i = 0, img; img = imgs[i]; i++) {
                    img.onclick = function () {
                        modal.style.display = "block";
                        modalImg.src = this.src;
                        captionText.innerHTML = this.alt;
                    }
                }

                // Get the <span> element that closes the modal
                var span = document.getElementsByClassName("close")[0];

                // When the user clicks on <span> (x), close the modal
                span.onclick = function () {
                    modal.style.display = "none";
                }

                if (ReportType == "22" && download != "2" && DetailReport != 2) {
                    $('#Tblmain').DataTable({
                        "scrollY": "450px",
                        "scrollCollapse": true,
                        "paging": false,
                        "scrollX": true,
                        "ordering": true,
                        "info": false,
                        "autoWidth": false,
                        //dom: 'Bfrtip',
                        //buttons: [
                        //    'copy', 'csv', 'excel', 'pdf', 'print'
                        //]
                    });
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    }
    else if (ReportType == 16 || ReportType == 20 || ReportType == 21) {


        Style = StyleNO.replace('&', '*');

        // var KeyNumber = GetSelectedItemTextfromDropDown("DDLKeyNumber");

        //if (KeyNumber == "") {
        //    alert("Select Key Number");
        //    return;
        //}

        //if (Style == "") {
        //    alert("Select Style");
        //    return;
        //}

        var Rep_Name = "Style_FabAcc_Report";
        var RecordType = 'N';
        if (ReportType == 20) {
            Rep_Name = "ACCESSORY_STATUS";
            Style = GetSelectedItemfromDropDown("DDLStyle");
            RecordType = $("input[name='RdRecordType']:checked").val();
        }

        var URL = "";
        if (ReportType == 16)
            URL = "/Reports/ReportGetData.aspx?ReportName=" + Rep_Name + "&KeyNo=" + KeyNumber + "&StyleNo=" + Style + "&compcode=" + Premises + "&RecordType=" + RecordType + "";
        if (ReportType == 21) {
            if (KeyNumber == "") {
                KeyNumber = DirectKeyNo;
            }
            URL = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNumber + "&StyleId=" + Style + "";
        }
        $('#iframe').attr('src', URL);

    }
    else {
        if (DirectKeyNo != "")
            KeyNumber = DirectKeyNo;
        var URL = "";
        URL = "/Reports/DailyFinishing_Report.aspx?ProdPremises=" + ProdPremises + "&Premises=" + Premises + "&FDate=" + FromDate + "";
        URL += "&TDate=" + Todate + "&ReportType=" + ReportType + "&Buyer=" + Buyer + "";
        URL += "&Style=" + Style + "&Key_Number=" + KeyNumber + "&Segment=" + ddl_Segment + "";

        $('#iframe').attr('src', URL);
    }

    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
}

function PrintReport() {

    var Premises = ($("#DDLPremises").igCombo("value") == "" ? "0" : $("#DDLPremises").igCombo("value"));
    var FromDate = $('#txtdate').val();
    var Todate = $('#txtTodate').val();
    var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
    var Style = GetSelectedItemfromDropDown("DDLStyle");
    var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber");
    var ShortShipped = $("#ChkShortShipped").is(":checked") ? "1" : "0";
    var ShortShippedQty = $("#txtShortShipped").val();
    var ChkShortShippedRemark = $("#ChkShortShippedRemark").is(":checked") ? "1" : "0";

    var ReportType = $('#HReportType').val();

    var chkkeyno = []
    $("input:checkbox[name=chkkeyno]:checked").each(function () {
        chkkeyno.push($(this).val());
    });


    if (ReportType == 22 && DirectKeyCount == 0 && chkkeyno.length != 0) {
        var ReportType = $('#HReportType').val();
        var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
        var Style = GetSelectedItemfromDropDown("DDLStyle");
        var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber");
        var StyleNO = GetSelectedItemTextfromDropDown("DDLStyle");
        GetReport(0, ReportType, Buyer, Style, StyleNO, KeyNumber, 2, '');
    }


    if (ReportType == 19) {
        var URL = "";
        if (ShortShipped == "1") {
            URL = "/Reports/ReportGetData.aspx?ReportName=ShortShipSummaryReport&FDate=" + FromDate + "&TDate=" + Todate + "&Compcode=" + Premises
                + "&Buyer=" + Buyer + "&Style=" + Style + "&KeyNo=" + KeyNumber + "&ShortShipped=" + ShortShipped + "&ShortShippedQty="
                + ShortShippedQty + "&Summary=1&ChkShortShippedRemark=" + ChkShortShippedRemark + "";
            window.open(URL, "popUpWindowShortShipSummary", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

            URL = "/Reports/ReportGetData.aspx?ReportName=ShortShipSummaryReport&FDate=" + FromDate + "&TDate=" + Todate + "&Compcode=" + Premises
                + "&Buyer=" + Buyer + "&Style=" + Style + "&KeyNo=" + KeyNumber + "&ShortShipped=" + ShortShipped + "&ShortShippedQty="
                + ShortShippedQty + "&Summary=0&ChkShortShippedRemark=" + ChkShortShippedRemark + "";
            window.open(URL, "popUpWindowShortShipDetail", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

        }
    }
    else {
        var panel = document.getElementById("dv_ReportPrint");
        var body = panel.innerHTML;
        if (ReportType == 22 && DirectKeyCount == 0) {
            var FromDate = $('#txtdate').val();
            var Todate = $('#txtTodate').val();
            var Premises = ($("#DDLPremises").igCombo("text") == "" ? "" : $("#DDLPremises").igCombo("text"));
            body = "<div style='width:1180px' > <div style='font-weight: bold;font-size: 12px;width:200px;float:left;' >" + Premises + "</div><div style='text-align: right;font-weight: bold;font-size: 12px;width:500px;float:right;' >" + FromDate + " - " + Todate + "</div> </div> " + body;
        }
        var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
        printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
        printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
        printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
        printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
        printWindow.document.write('.btnNew {');
        printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
        printWindow.document.write('color: #FFFFFF;');
        printWindow.document.write('text-align: center;');
        printWindow.document.write('width: 75px;');
        printWindow.document.write('height: 25px; cursor: pointer;');
        printWindow.document.write(' background: url(/images/btn1.png);');
        printWindow.document.write('}');
        printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
        printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }');
        printWindow.document.write('</style><title>Fabric Status Report</title>');
        printWindow.document.write('</head><body>');
        printWindow.document.write('<br/><br/>' + body);
        printWindow.document.write('</body></html>');
        printWindow.document.close();

        // setTimeout(function () {
        printWindow.print();
        //   }, 1000);
        // setTimeout(function () {
        // printWindow.close();
        //}, 500);
    }
    return false;
}
function restrictInput(myfield, e, restrictionType, checkdot) {

    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    if (e.keyCode == 37 || e.keyCode == 38 || e.keyCode == 39 || e.keyCode == 40 || e.keyCode == 46)
        return true;

    // if user pressed esc... remove focus from field...
    if (code == 27 || code == 36 || character == '%' || character == '&' || character == '(' || character == ')') { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {

        if ($(myfield).val().indexOf('.') !== -1 && character == '.')
            return false;

        //New check No of floating Values allowed
        if (typeof checkdot != 'undefined') {
            if (checkdot == 0 && character == '.') {
                return false;
            }

            if (checkdot > 0) {
                if ($(myfield).val().substring($(myfield).val().indexOf('.')).length > checkdot) {
                    return false;
                }
            }
        }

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
function BindDesc() {

    var MultiPremises = 1
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDesc",
        contentType: "application/json; charset=utf-8",
        data: {
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            var Ctrl = 'ddl_Desc';


            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                //  placeHolder: "Please select a Item",
                locale: {
                    placeHolder: "Description"
                },
                dropDownOrientation: "bottom",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: (MultiPremises == 1 ? true : false),
                    showCheckboxes: (MultiPremises == 1 ? true : false),
                },

            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindVendor(ReportType) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindVendor",
            contentType: "application/json; charset=utf-8",
            data: {
                ReportType: ReportType
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                var Ctrl = 'DDLVendor';

                $("#" + Ctrl).igCombo({
                    dataSource: sou,
                    width: 160,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 300,
                    textKey: "DataValue",
                    valueKey: "DataID",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Please select a Item",
                    dropDownOrientation: "bottom",
                    headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:none' ><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                   

                });
                 

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}


function BindPremises(MultiPremises) {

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
            var Ctrl = 'DDLPremises';

            //$("#DDLProdPremises").igCombo({
            //    dataSource: sou,
            //    width: 142,
            //    height: 28,
            //    dropDownWidth: 250,
            //    dropDownHeight: 300,
            //    textKey: "DataValue",
            //    valueKey: "DataId",
            //    filteringType: "local",
            //    filteringCondition: "contains",
            //    highlightMatchesMode: "contains",
            //    dropDownOrientation: "bottom"
            //    //   headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
            //    // footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
            //});

            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: (MultiPremises == 1 ? true : false),
                    showCheckboxes: (MultiPremises == 1 ? true : false),
                },

            });

            Ctrl = "DDLProdPremises";
            MultiPremises = 1;

            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlProdCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: (MultiPremises == 1 ? true : false),
                    showCheckboxes: (MultiPremises == 1 ? true : false),
                },
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindBuyer() {
    // BindPartyApi("DvBuyer", 1, { dropDownWidth: 200, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });

    var ReportType = $('#HReportType').val();
    var chk = true;
    if (ReportType == 16 || ReportType == 20 || ReportType == 21) {
        chk = false;
    }

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data.trim();
        URL += "/api/Buyer/7";
        $.get(URL, function (data) {
            var sou = data;

            var Ctrl = 'DDLBuyer';
            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 150,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: chk,
                    showCheckboxes: chk,
                },

            });

        });


    }, 'text');


}
function BindStyle(StyleID, BuyerId) {

    var ReportType = $('#HReportType').val();
    var chk = true;
    if (ReportType == 16 || ReportType == 20 || ReportType == 21) {
        chk = false;
    }

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data.trim();
        URL += "/api/style/";
        URL += "?BuyerID=" + BuyerId + "&StatusCheck=0&Status=3&activeChk=N&StyleID=" + StyleID;

        $.get(URL, function (data) {
            var sou = data;

            var Ctrl = 'DDLStyle';
            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 150,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: chk,
                    showCheckboxes: chk,
                },

            });
        });

    }, 'text');
}
function BindKeyNumber(Buyer, Style, KeyNo) {

    var ReportType = $('#HReportType').val();
    var chk = true;
    if (ReportType == 16 || ReportType == 20 || ReportType == 21) {
        chk = false;
    }

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data.trim();
        URL += "/api/ExportOrderDetail/";
        URL += "?Style=" + Style + "&StatusCheck=0&Status=0&OrderType=1";

        $.get(URL, function (data) {
            var sou = data;
            var Ctrl = 'DDLKeyNumber';

            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: chk,
                    showCheckboxes: chk,
                },

            });
        });

    }, 'text');

}
function GetSelectedItemfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += Dropdown == "DDLFabric" ? items[index].data.DataId : items[index].data.DataID + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;
}

function GetSelectedSingleItemfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += Dropdown == "DDLFabric" ? items[index].data.DataId : items[index].data.DataID;
            checkedText += items[index].data.DataValue.trim() ;
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;
}

function GetSelectedItemTextfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems = items[index].data.DataID;
            checkedText = items[index].data.DataValue.trim();
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedText;
}
function CheckedAllItems(Ctrl, CtrlDDL) {
    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}
function BindAccessory() {
    BindAccessoryMultiApi('DDLAccessory', { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Accessory ...', searchMode: 'containsignorecase', autoComplete: true, checkboxes: true });
}

function BindFabric() {
    BindFabricMultiApi('DDLFabric', { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Fabric...', searchMode: 'containsignorecase', autoComplete: true, checkboxes: true });
}

function BindType(AccessoryId) {
    BindAccTypeMultiApi('DDLType', AccessoryId, {
        dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Type ...'
        , searchMode: 'containsignorecase', autoComplete: true, checkboxes: true
    });

}

function OpenFabLeftOverPopup(Key_Number, FabricID, PrintID, ColourID, QualityID, Purchase_Type, Process, DataID, UOM,Rate) {

    var URL = "/ExportOrder/Report/LeftOverMarking/DefaultPopup.aspx?Style=0&Key_Number=" + Key_Number + "&MatId=" + FabricID + "&Print=" + PrintID
        + "&ColorID=" + ColourID + "&Quality=" + QualityID + "&Type=F&Size=0&AccType=0&Filter=&Process=" + Process + "&Import=" + Purchase_Type
        + "&Units=" + UOM + "&DataID=" + DataID + "&rate=" + Rate;

    window.open(URL, "popUpFabLeftOverPop", "height=550,width=700,left=10,top=10,,scrollbars=yes,menubar=no");
}

function OpenAccLeftOverPopup(Key_Number, AccID, AccType, SizeID, ColourID, Purchase_Type, Process, DataID, UOM, Rate) {

    var URL = "/ExportOrder/Report/LeftOverMarking/DefaultPopup.aspx?Style=0&Key_Number=" + Key_Number + "&MatId=" + AccID + "&Print=0&ColorID=" + ColourID
        + "&Quality=0&Type=A&Size=" + SizeID + "&AccType=" + AccType + "&Filter=&Process=" + Process + "&Import=" + Purchase_Type + "&Units=" + UOM
        + "&DataID=" + DataID + "&rate=" + Rate;

    //var URL = "/ExportOrder/Report/LeftOverMarking/DefaultPopup.aspx?Style=0&Key_Number=" + Key_Number + "&MatId=" + AccID + "&Print=" + PrintID + "&ColorID=" + ColourID + "&Quality=" + QualityID + "&Type=F&Size=0&AccType=0&Filter=&Process=" + Process + "&Import=" + Purchase_Type + "&Units=" + UOM + "&DataID=" + DataID + "&rate=";

    window.open(URL, "popUpAccLeftOverPop", "height=550,width=700,left=10,top=10,,scrollbars=yes,menubar=no");
}

function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {
    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        if ($('#checkboxFormatterStyleMaster-' + CurrRow).is(":checked")) {
            var StyleID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
            var BuyerID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'BuyerID');
            var KeyNumber = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');
            var StyleNO = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleNO');

            var ReportType = $('#HReportType').val();
            $("#txtShortShipped").val('0');
            GetReport(0, ReportType, BuyerID, StyleID, StyleNO, KeyNumber, 0, '');
            break;
        }
    }
}

function callFromChild() {
    var ReportType = $('#HReportType').val();

    if (ReportType == 22 || ReportType == 13 || ReportType == 25) {
        var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
        var Style = GetSelectedItemfromDropDown("DDLStyle");
        var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber");
        var StyleNO = GetSelectedItemTextfromDropDown("DDLStyle");

        GetReport(0, ReportType, Buyer, Style, StyleNO, KeyNumber, 2, '');
    }

    if (ReportType == 11 || ReportType == 12 || ReportType == 13 || ReportType == 14 || ReportType == 15 || ReportType == 19 || ReportType == 22 || ReportType == 24 || ReportType == 25) {
        var html = " <style> .ChkChallan{ display:none;} tr{ height:100px;}  </style>" + $("#dv_ReportPrint").html();
        window.open('data:application/vnd.ms-excel,' + escape(html));

    } else if (ReportType == 16) {

        var Style = GetSelectedItemTextfromDropDown("DDLStyle");
        var KeyNumber = GetSelectedItemTextfromDropDown("DDLKeyNumber");

        if (KeyNumber == "") {
            alert("Select Key Number");
            return;
        }

        if (Style == "") {
            alert("Select Style");
            return;
        }

        var URL = "";

        URL = "/Reports/ReportGetData.aspx?ReportName=Style_FabAcc_Report&KeyNo=" + KeyNumber + "&StyleNo=" + Style + "&Export=1";

        $('#iframe').attr('src', URL);
    }
    else {

        var Premises = $("#DDLPremises").igCombo("value");
        var FromDate = $('#txtdate').val();
        var Todate = $('#txtTodate').val();
        var Buyer = ($("#DDLBuyer").igCombo("value") == "" ? "0" : $("#DDLBuyer").igCombo("value"));
        var Style = ($("#DDLStyle").igCombo("value") == "" ? "0" : $("#DDLStyle").igCombo("value"));
        var KeyNumber = $("#DDLKeyNumber").igCombo("value");

        var ProdPremises = '';
        var MultiPremises = $('#HMultiPremies').val();
        if (MultiPremises == 1)
            ProdPremises = GetSelectedItemfromDropDown();
        else
            ProdPremises = $("#DDLProdPremises").igCombo("value");

        var URL = "";
        URL = "/Reports/DailyFinishing_Report.aspx?ProdPremises=" + ProdPremises + "&Premises=" + Premises + "&FDate=" + FromDate + "";
        URL += "&TDate=" + Todate + "&ReportType=" + ReportType + "&Buyer=" + Buyer + "";
        URL += "&Style=" + Style + "&Key_Number=" + KeyNumber + "&Export=1";
        $('#iframe').attr('src', URL);
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    }
}