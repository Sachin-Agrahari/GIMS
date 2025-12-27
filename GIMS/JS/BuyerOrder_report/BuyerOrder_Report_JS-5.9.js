var URL = "Default.aspx";
var URLCTRL = "http://localhost:50229/api/";
//var URLCTRL = "http://192.168.41.148/Vgems_WebApi/api/";
var ExCountryEnableShow = 0
$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $("#BtnAdvanceFilter").click(function () {
        if ($("#DvAdvanceFilter").is(":hidden")) {
            $("#DvAdvanceFilter").show(1000);
            $('#SpnAdvan').attr('tooltip', 'Hide advance Filter...');
        }
        else {
            $("#DvAdvanceFilter").hide(1000);
            $('#SpnAdvan').attr('tooltip', 'Show advance Filter...');
        }
    });

    $('#ImgClose').click(function () {
        $("#DvAdvanceFilter").hide(1000);
        $('#SpnAdvan').attr('tooltip', 'Show advance Filter...');
    });

    $("input[name='WithData']").change(function () {
        if ($("#ChkValue").is(':checked'))
            $("#fld_value").show();
        else
            $("#fld_value").hide()
    });

    $('#DvGroupDate').on('select', function (event) {
        if (event.args) {
            if ($('#ChkHideonAdvFilter').prop('checked') == false) {

                if ($("#DvAdvanceFilter").is(":hidden"))
                    $("#DvAdvanceFilter").show(1000);
            }

            $('#BtnExecute').removeClass('btnNew');
            $('#BtnExecute').addClass('btnNewHighlighted');
        }
    });
    $('#DvReportType').on('select', function (event) {
        if (event.args) {

            if ($('#ChkHideonAdvFilter').prop('checked') == false) {
                if ($("#DvAdvanceFilter").is(":hidden"))
                    $("#DvAdvanceFilter").show(1000);
            }
            $('#BtnExecute').removeClass('btnNew');
            $('#BtnExecute').addClass('btnNewHighlighted');
            var ReportType = GetValue('DvReportType');
            ///  $("#DvBuyer").jqxComboBox('val', "");
            //$("#DvPremises").jqxComboBox('val', "");

            $("#DvBuyer").jqxComboBox('uncheckAll');
            $("#DvPremises").jqxComboBox('clearSelection');

            if (ReportType == 0) {
                $('#TrDetailGrouping').hide();
                $('#TDShow1').show();
                $('#TDShow2').show();
                $('#TDHide1').hide();
                $('#TDHide2').hide();
                $('#TrWithData').show();


                var DataDelDate = [
                    { DataId: "1", DataValue: "Ex-Factory" },
                    //{ DataId: "2", DataValue: "Ex-Country" },
                    { DataId: "0", DataValue: "Ship Date" },
                    { DataId: "4", DataValue: "Order Entry Date" },
                    //   { DataId: "5", DataValue: "Order Update Date" },
                ];

                if (ExCountryEnableShow) {
                    DataDelDate = [
                        { DataId: "1", DataValue: "Ex-Factory" },
                        { DataId: "2", DataValue: "Ex-Country" },
                        { DataId: "0", DataValue: "Ship Date" },
                        { DataId: "4", DataValue: "Order Entry Date" }
                    ];
                }
                $("#DvDelDateType").jqxComboBox({ source: DataDelDate, selectedIndex: 0, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Del.Date..' });


            }
            else {
                $('#TrDetailGrouping').show();
                $('#TDHide1').show();
                $('#TDHide2').show();
                $('#TDShow1').hide();
                $('#TDShow2').hide();
                $('#TrWithData').hide();

                var DataDelDate = [
                    { DataId: "1", DataValue: "Ex-Factory" },
                    //{ DataId: "2", DataValue: "Ex-Country" },
                    { DataId: "0", DataValue: "Ship Date" },
                    { DataId: "4", DataValue: "Order Entry Date" },
                    { DataId: "5", DataValue: "Order Edit Date" },
                ];

                if (ExCountryEnableShow) {
                    DataDelDate = [
                        { DataId: "1", DataValue: "Ex-Factory" },
                        { DataId: "2", DataValue: "Ex-Country" },
                        { DataId: "0", DataValue: "Ship Date" },
                        { DataId: "4", DataValue: "Order Entry Date" },
                        { DataId: "5", DataValue: "Order Edit Date" },
                    ];

                }


                $("#DvDelDateType").jqxComboBox({ source: DataDelDate, selectedIndex: 0, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Del.Date..' });

            }



        }
    });
    $('#DvReportGroup').on('select', function (event) {
        if (event.args) {
            if ($('#ChkHideonAdvFilter').prop('checked') == false) {
                if ($("#DvAdvanceFilter").is(":hidden"))
                    $("#DvAdvanceFilter").show(1000);
            }
            $('#BtnExecute').removeClass('btnNew');
            $('#BtnExecute').addClass('btnNewHighlighted');
        }
    });
    $('#TxtFromDate').change(function () {
        if ($('#ChkHideonAdvFilter').prop('checked') == false) {
            if ($("#DvAdvanceFilter").is(":hidden"))
                $("#DvAdvanceFilter").show(1000);
        }
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });
    $('#TxtToDate').change(function () {
        if ($('#ChkHideonAdvFilter').prop('checked') == false) {
            if ($("#DvAdvanceFilter").is(":hidden"))
                $("#DvAdvanceFilter").show(1000);
        }
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });
    $('#DvStatus').on('select', function (event) {
        if (event.args) {
            if ($('#ChkHideonAdvFilter').prop('checked') == false) {
                if ($("#DvAdvanceFilter").is(":hidden"))
                    $("#DvAdvanceFilter").show(1000);
            }
            $('#BtnExecute').removeClass('btnNew');
            $('#BtnExecute').addClass('btnNewHighlighted');
        }
    });
    $('#DvSegment').on('select', function (event) {
        if (event.args) {
            if ($('#ChkHideonAdvFilter').prop('checked') == false) {
                if ($("#DvAdvanceFilter").is(":hidden"))
                    $("#DvAdvanceFilter").show(1000);
            }

            $('#BtnExecute').removeClass('btnNew');
            $('#BtnExecute').addClass('btnNewHighlighted');
        }
    });
    $("#wait").css("display", "block");

    $('#BtnExecute').click(function () {
        $(document).ajaxStart(function () {
            $("#wait").css("display", "block");
        });

        $(document).ajaxComplete(function () {
            $("#wait").css("display", "none");
        });

        BindReport();
        $("#DvAdvanceFilter").hide(1000);

        $('#BtnExecute').removeClass('btnNewHighlighted');
        $('#BtnExecute').addClass('btnNew');
    });

    $('#BtnPrint').click(function () {

        var ReportType = GetText('DvReportGroup');
        printpage('DvReportPrint', ReportType)

    });

    $('#BtnExport').click(function () {
        var ReportType = GetText('DvReportGroup');
        ExportExcel('DvReportPrint', ReportType)
    });

    $('#BtnPrintCrystal').click(function () {
        var ReportType = GetText('DvReportGroup');
        if (ReportType == "BuyerCurrency") {
            printpage('DvReportPrint', ReportType)
        }
        else {

            FunCheckSession();
            var Status = GetValue('DvStatus');
            var ReportType = GetValue('DvReportType');
            //Status != 1 && 
            if (ReportType == 1) {
                $("#DvReportTypeSelecor").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: false,
                    resizable: false,
                    width: 350,
                    position: ['center', 'center'],
                    show: 'blind',
                    hide: 'blind',
                    buttons: {
                        "Ok": function () {
                            PrinCrystalReport();
                            $(this).dialog("close");
                        },
                        "Cancel": function () {
                            $(this).dialog("close");
                        }
                    }
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


            } else {

                PrinCrystalReport();
            }
        }



    });
});

function OnLoadCallMethod(Compcode, ApiPort, ReportGroup, UserName, ExCountryEnable) {
    ExCountryEnableShow = ExCountryEnable
    $("#HUserName").val(UserName);
    $("#HReportGroup").val(ReportGroup);

    URLCTRL = ApiPort;

    BindBuyer();
    BindPremises();

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "0");
    $('#TxtFromDate').val('01-Apr-2024');

    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "30");
    $('#TxtToDate').val('31-Mar-2025');

    var DataRepType = [
        { DataId: "0", DataValue: "Summary" },
        { DataId: "1", DataValue: "Detail" },
    ];

    $("#DvReportType").jqxComboBox({ selectedIndex: 0, source: DataRepType, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 100, width: 100, placeHolder: 'Report Type..' });

    var DataRepGrp = [
        { DataId: "Premises", DataValue: "Premises" },
        { DataId: "Status", DataValue: "Status" },
        { DataId: "Premises C", DataValue: "Premises C&P" },
        { DataId: "BuyingHouse", DataValue: "Buying House" },
        { DataId: "BuyingHouse Buyer", DataValue: "Buying House + Buyer" },
        { DataId: "Buyer", DataValue: "Buyer" },
        { DataId: "BuyerSegment", DataValue: "Buyer Segment" },
        { DataId: "BuyerActualSegment", DataValue: "Buyer Segment(Actual)" },
        { DataId: "Buyer C", DataValue: "Buyer C&P" },
        { DataId: "BuyerStyle", DataValue: "Buyer Style" },
        { DataId: "Buyer (Style Count)", DataValue: "Buyer (Style Count)" },
        { DataId: "Buyer (Style Count)  C", DataValue: "Buyer (Style Count)  C&P" },
        { DataId: "PD Merchant", DataValue: "Sample Merchant" },
        { DataId: "Prod Merchant", DataValue: "Prod Merchant" },
        { DataId: "BuyerBrand", DataValue: "Buyer + Brand" },
        { DataId: "BuyerWashProcess", DataValue: "Buyer + Wash Process" },
        { DataId: "Division", DataValue: "Division" },
        { DataId: "BuyerCurrency", DataValue: "BuyerCurrency" },
        //{ DataId: "WashProcess", DataValue: "Wash Process" },
        //{ DataId: "Monthly", DataValue: "Monthly" },
    ];

    $("#DvReportGroup").jqxComboBox({ selectedIndex: 0, source: DataRepGrp, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Report Group..' });

    if (ReportGroup == "0")
        $("#DvReportGroup").jqxComboBox('val', 'BuyerBrand');
    else {
        $("#DvReportGroup").jqxComboBox('val', 'BuyerWashProcess');
        $("#DvReportGroup").jqxComboBox({ disabled: true });
    }

    var DataRepStatus = [
        { DataId: "8", DataValue: "All" },
        { DataId: "1", DataValue: "Shipped" },
        { DataId: "0", DataValue: "Un Shipped" },
        { DataId: "2", DataValue: "Un Shipped with Projected" },
        { DataId: "7", DataValue: "Projected " },
        { DataId: "9", DataValue: "Cancelled1" },
        { DataId: "10", DataValue: "Hold" },
        { DataId: "11", DataValue: "UnStich" }
    ];

    $("#DvStatus").jqxComboBox({ source: DataRepStatus, selectedIndex: 1, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Status..' });
    $("#DvStatus").jqxComboBox('val', 2);


    var DataSegment = [
        { DataId: "0", DataValue: "Accessories" },
        { DataId: "1", DataValue: "Home Furnishing" },
        { DataId: "2", DataValue: "Knitted" },
        { DataId: "3", DataValue: "Woven " },
        { DataId: "4", DataValue: "Sweater" },
    ];

    $("#DvSegment").jqxComboBox({ selectedIndex: 0, source: DataSegment, checkboxes: true, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Segment..' });
    $("#DvSegment").jqxComboBox('checkAll');


    var DataSegment = [
        { DataId: "3", DataValue: "Weekly" },
        { DataId: "1", DataValue: "Monthly" },
        { DataId: "5", DataValue: "Quarterly" },
        { DataId: "6", DataValue: "Half-yearly" },
        { DataId: "8", DataValue: "Custom" },
    ];

    $("#DvGroupDate").jqxComboBox({ selectedIndex: 0, source: DataSegment, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Date Group..' });
    $("#DvGroupDate").jqxComboBox('val', 1);

    var DataDelDate = [
        { DataId: "1", DataValue: "Ex-Factory" },
        //{ DataId: "2", DataValue: "Ex-Country" },
        { DataId: "0", DataValue: "Ship Date" },
        { DataId: "4", DataValue: "Order Entry Date" }
    ];

    if (ExCountryEnableShow) {
        DataDelDate = [
            { DataId: "1", DataValue: "Ex-Factory" },
            { DataId: "2", DataValue: "Ex-Country" },
            { DataId: "0", DataValue: "Ship Date" },
            { DataId: "4", DataValue: "Order Entry Date" }
        ];
    }

    $("#DvDelDateType").jqxComboBox({ selectedIndex: 0, source: DataDelDate, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Del.Date..' });



    $("#HCompcode").val(Compcode);
    BindMultiBrandApi("DvBrand", 0, { dropDownWidth: 200, width: 150, height: 25, placeHolder: 'Brand ...', searchMode: 'contains', autoComplete: true, checkboxes: true });
    //$("#DvBrand").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Brand..' });
    //$("#DvDivision").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Division..' });
    BindDivision(0);

    // $("#DvSMerchandiser").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Sample Merchant..' });
    // $("#DvProdMerchandiser").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Prod.Merchant..' });


    $(document).delegate("#DvBuyer", "igcomboselectionchanged", function (evt, ui) {
        // var BuyerId = GetMultipleValue('DvBuyer');

        var BuyerId = GetSelectedItemfromDropDown('DvBuyer');

        BindBrand(BuyerId);

        BindDivision(BuyerId);
        if ($('#ChkHideonAdvFilter').prop('checked') == false) {
            if ($("#DvAdvanceFilter").is(":hidden"))
                $("#DvAdvanceFilter").show(1000);
        }

        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });

    BindSampleMerchant();
    BindProdMerchant();
    BindSeason();

    setTimeout(function () {
        BindReport();
        $("#wait").css("display", "none");
    }, 1000);

}

function GetSelectedItemfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataID + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    checkedItems = checkedItems.slice(0, -1);
    return checkedItems;
}

function GetSelectedItemfromDropDownText(Dropdown) {
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    checkedText = checkedText.slice(0, -1);
    return checkedText;
}

function BindBuyer() {
    BindMultiPartyApi("DvBuyer", 1, { dropDownWidth: 300, checkboxes: true, dropDownHeight: 250, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'contains', autoComplete: true });
}
function BindBrand(BuyerId) {
    BindMultiBrandApi("DvBrand", BuyerId, { dropDownWidth: 200, width: 150, height: 25, placeHolder: 'Brand ...', searchMode: 'contains', autoComplete: true, checkboxes: true });
}

function BindPremises() {
    var Compcode = $("#HCompcode").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPremises",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            success: function (response) {
                // var DataSource = response.d;
                // $("#DvPremises").jqxComboBox({ selectedIndex: -1, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Premises..' });

                var sou = response.d;

                BindCtrl("DvPremises", sou, 1, 'Premises', false);

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindCtrl(Ctrl, sou, MultiPremises, placeHolder, checkbox) {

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
        checkboxes: checkbox,
        //highlightMatchesMode: "contains",
        locale: {
            placeHolder: placeHolder
        },
        dropDownOrientation: "bottom",
        headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlProdCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
        multiSelection: {
            enabled: (MultiPremises == 1 ? true : false),
            showCheckboxes: (MultiPremises == 1 ? true : false),
        },

    });

}

function BindDivision(Buyers) {
    //var Buyers = GetMultipleValue('DvBuyer');

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDivision",
            contentType: "application/json; charset=utf-8",
            data: { Buyers: JSON.stringify(Buyers) },
            dataType: "json",
            success: function (response) {
                //var DataSource = response.d;
                //$("#DvDivision").jqxComboBox({ source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Division..' });


                var sou = response.d;

                BindCtrl("DvDivision", sou, 1, 'Division', true);

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindSeason() {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSeason",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            success: function (response) {
                //  var DataSource = response.d;
                //   $("#DvSeason").jqxComboBox({ source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Season..' });

                var sou = response.d;

                BindCtrl("DvSeason", sou, 1, 'Season', false);


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindSampleMerchant() {
    BindUserMultiApi("DvSMerchandiser", 1, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Sample Mer ...', searchMode: 'containsignorecase', checkboxes: true, autoComplete: true });
}
function BindProdMerchant() {
    BindUserMultiApi("DvProdMerchandiser", 2, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Prod. Mer ...', searchMode: 'containsignorecase', checkboxes: true, autoComplete: true });
}

function BindReport() {

    var ReportType = GetValue('DvReportType');
    var ReportGroup = GetValue('DvReportGroup');

    //var Premises = GetValue('DvPremises');
    //var BuyerIds = GetMultipleValue('DvBuyer');
    //var Buyers = GetMultipleText('DvBuyer');
    //var Brand = GetValue('DvBrand');
    //var Division = GetValue('DvDivision');
    //var Season = GetValue('DvSeason');

    var Premises = GetSelectedItemfromDropDown('DvPremises');
    var BuyerIds = GetSelectedItemfromDropDown('DvBuyer');
    var Buyers = GetSelectedItemfromDropDownText('DvBuyer');
    var Brand = GetSelectedItemfromDropDown('DvBrand');
    var Division = GetSelectedItemfromDropDown('DvDivision');
    var Season = GetSelectedItemfromDropDown('DvSeason');

    var Fromdate = $("#TxtFromDate").val();
    var ToDate = $("#TxtToDate").val();
    var Status = GetValue('DvStatus');
    var Segment = GetMultipleValue('DvSegment');
    var SegmentText = GetMultipleText('DvSegment');

    var SMerchandiser = GetSelectedItemfromDropDown('DvSMerchandiser');// GetValue('DvSMerchandiser');
    var ProdMerchandiser = GetSelectedItemfromDropDown('DvProdMerchandiser');// GetValue('DvProdMerchandiser');
    var GroupDate = GetValue('DvGroupDate');
    var DelDateType = GetValue('DvDelDateType');
    var SampleMerchantName = GetSelectedItemfromDropDownText('DvSMerchandiser');// GetText('DvSMerchandiser');

    var ProdMerchandiserName = GetSelectedItemfromDropDownText('DvProdMerchandiser');//GetText('DvProdMerchandiser');
    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);
    var ChkTBD = ($("#ChkTBD").is(':checked') == true ? 1 : 0);

    var UserName = $("#HUserName").val();
    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");

    var WithData = "0";
    if ($("#ChkValue").is(':checked')) {
        var GroupWithData = [];
        $.each($("input[name='WithDataVaue']:checked"), function () {
            GroupWithData.push($(this).val());
        });
        WithData = GroupWithData.join(",");
    }

    //var WithData = "0";
    //if ($("input[name='WithData']:checked").val() == "1") {
    //    WithData = $("input[name='WithDataVaue']:checked").val();
    //}

    var project = ((GetValue('DvStatus') == '2' || GetValue('DvStatus') == '7') ? 1 : 0);

    if (ReportGroup == "Buyer C" || ReportGroup == "Buyer (Style Count)" || ReportGroup == "Buyer (Style Count)  C")
        ReportGroup = "Buyer";

    var GridJdata = new Array();
    GridJdata[0] = {
        "GroupDate": GroupDate
        , "ReportType": ReportType
        , "ReportGroup": ReportGroup
        , "Premises": Premises
        , "BuyerIds": BuyerIds
        , "Buyers": Buyers
        , "Fromdate": Fromdate
        , "ToDate": ToDate
        , "Status": Status
        , "Segment": Segment
        , "SegmentText": SegmentText
        , "Brand": Brand
        , "Division": Division
        , "SMerchandiser": SMerchandiser
        , "ProdMerchandiser": ProdMerchandiser
        , "DataGroupBy": DataGroupBy
        , "WithData": WithData
        , "ChkQC_Qty": ChkQC_Qty
        , "DelDateType": DelDateType
        , "Season": Season
        , "SampleMerchantName": SampleMerchantName
        , "project": project
        , "ProdMerchandiserName": ProdMerchandiserName
        , "UserName": UserName
        , "TBD": ChkTBD
    }
    $("#DvReport").empty();
    $("#DvReportPrint").empty();

    var URLnew = URLCTRL + "BuyerOrder_report/" + "BindBuyerOrderReport";

    $.ajax({
        type: "GET",
        url: URLnew,
        data: { modal: JSON.stringify(GridJdata) },
        success: function (data) {
            $.each(data, function (key, item) {
                $("#DvReport").empty();
                $("#DvReportPrint").empty();
                $("#DvReport").append(item.table2);

                $("#DvReportPrint").append(item.table2.replace('personDataTable', 'personDataTable3'));

                var table = $('#personDataTable').DataTable({
                    "scrollY": "450px",
                    "scrollX": true,
                    "scrollCollapse": true,
                    "paging": false,
                    "bFilter": false,
                    "bInfo": false,
                    "ordering": false,
                    "footerCallback": function (row, data, start, end, display) {
                        var api = this.api(), data;
                        if (ReportType == 0) {
                            var i = 3, j = 0, TCol = 0;
                            if (ReportGroup == "BuyerBrand" || ReportGroup == "BuyingHouse Buyer" || ReportGroup == "BuyerWashProcess")
                                i = 4;

                            if (WithData == "1" && GroupDate == "8" && ReportGroup == "BuyerBrand")
                                i = 6;

                            if (WithData == "1" && GroupDate == "8" && ReportGroup != "BuyerBrand")
                                i = 5;

                            for (i; i <= data[0].length; i++) {
                                TCol = 0;
                                for (j = 1; j <= data.length; j++) {
                                    TCol += parseInt($("#ah-" + j + "-" + i).text().replace(/\,/g, ''));
                                }
                                $(api.column((i - 1)).footer()).html(TCol);
                            }
                        }
                    }
                });

                if (ReportType == 0) {
                    if (ReportGroup == "BuyerBrand" || ReportGroup == "BuyingHouse Buyer" || ReportGroup == "BuyerWashProcess") {
                        Merge(2, 'personDataTable');
                    }
                    Merge(1, 'personDataTable');

                    if (ReportGroup == "BuyerBrand" || ReportGroup == "BuyingHouse Buyer" || ReportGroup == "BuyerWashProcess") {
                        Merge(2, 'personDataTable2');
                    }
                    Merge(1, 'personDataTable2');
                }

                if (ReportType == 1 && DelDateType == 5) {
                    Merge(3, 'personDataTable');
                    Merge(2, 'personDataTable');
                }



            })

        }
    });
}


function OpenHistory(Style, key_number) {
    $("#dvHistoryReport").html('');

    $.ajax({
        type: "POST",
        url: URL + "/HistoryBudgeting",
        dataType: 'json',
        async: false,
        data: "{ Key_number:" + JSON.stringify(key_number) + ",Style:" + JSON.stringify(Style) + " }",
        contentType: "application/json; charset=utf-8",
        success: function (response) {

            $("#dvHistoryReport").html(response.d);

            $("#dvHistoryPopup").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                width: 1000,
                height: 400,
                position: ['center', 'center'],
                title: 'History'
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue")
                .css("padding-left", "15px").css("font-family", "Calibri");


        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }
    });

}

function printpage(Ctrl, title) {

    var panel = $("#" + Ctrl).html();//.toString().replace('cellpadding="0"', 'cellpadding="2"');


    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style>  @page    {   size:  auto;      margin: 0mm;  }  @media print {a:after {display: none !important;}}');
    printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
    printWindow.document.write('</style>');

    printWindow.document.write('<title>' + title + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel);
    printWindow.document.write('</body></html>');

    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);

    return false;
}

function ExportExcel(Ctrl, title) {

    $("#" + Ctrl).find("a").removeAttr("href");
    //   $("td:hidden,th:hidden", "#" + Ctrl).remove();

    $(".TDHide").remove();

    var panel = $("#" + Ctrl).html().toString().replace('cellpadding="0"', 'cellpadding="2"');

    window.open('data:application/vnd.ms-excel,' + encodeURIComponent(panel));
}
function PrinCrystalReport() {

    var ReportType = GetValue('DvReportType');
    var ReportGroup = GetValue('DvReportGroup');

    //var Premises = GetValue('DvPremises');
    //var BuyerIds = GetMultipleValue('DvBuyer');
    //var Buyers = GetMultipleText('DvBuyer');
    //var Brand = GetValue('DvBrand');
    //var Division = GetValue('DvDivision');
    //var Season = GetValue('DvSeason');

    var Premises = GetSelectedItemfromDropDown('DvPremises');
    var BuyerIds = GetSelectedItemfromDropDown('DvBuyer');
    var Buyers = GetSelectedItemfromDropDownText('DvBuyer');
    var Brand = GetSelectedItemfromDropDown('DvBrand');
    var Division = GetSelectedItemfromDropDown('DvDivision');
    var Season = (GetSelectedItemfromDropDown('DvSeason') == "" ? "0" : GetSelectedItemfromDropDown('DvSeason'));

    var Fromdate = $("#TxtFromDate").val();
    var ToDate = $("#TxtToDate").val();
    var Status = GetValue('DvStatus');
    var Segment = GetMultipleValue('DvSegment');
    var SegmentText = GetMultipleText('DvSegment');



    var SMerchandiser = GetSelectedItemfromDropDown('DvSMerchandiser');// GetValue('DvSMerchandiser');
    var ProdMerchandiser = GetSelectedItemfromDropDown('DvProdMerchandiser');// GetValue('DvProdMerchandiser');

    var GroupDate = GetValue('DvGroupDate');
    var DelDateType = GetValue('DvDelDateType');

    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");
    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);
    var ChkTBD = ($("#ChkTBD").is(':checked') == true ? 1 : 0);


    //var GroupWithData = [];
    //$.each($("input[name='WithData']:checked"), function () {
    //    GroupWithData.push($(this).val());
    //});

    var WithData = 0;
    WithData = $("input[name='WithData']:checked").val();
    if (typeof WithData === 'undefined')
        WithData = 0;

    var ReportTypeSelecor = 0;
    ReportTypeSelecor = $("input[name='ReportTypeSelector']:checked").val();
    if (typeof ReportTypeSelecor === 'undefined')
        ReportTypeSelecor = 0;

    var ChkPremisesWiseReport = ($("#ChkPremisesWiseReport").is(':checked') == true ? 1 : 0);
    var ChkPremisesConsolidate = ($("#ChkPremisesConsolidate").is(':checked') == true ? 1 : 0);

    var KeyNo = "";
    var URl = "";

    //if (Status == "1")
    //    WithData = "1";

    URl = "/Reports/ReportGetData.aspx?ReportType=" + ReportType + "&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
    URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + SegmentText + "";
    URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "&GroupDate=" + GroupDate + "";
    URl += "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "&DelDateType=" + DelDateType
        + "&Season=" + Season + "&QC_Qty=" + ChkQC_Qty + "&Consolidate=" + ChkPremisesConsolidate + "&TBD=" + ChkTBD + "";
    // var URl = "/Reports/PrintReport.aspx?KeyNo=" + KeyNo + "&ReportName=BOReport";
    window.open(URl, "popUpWindow" + ReportType, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    if (Status != "1" && ReportType != "1" && ChkPremisesWiseReport == 1) {
        URl = "/Reports/ReportGetData.aspx?ReportType=2&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
        URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + SegmentText + "";
        URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "&GroupDate=" + GroupDate + "";
        URl += "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "&DelDateType=" + DelDateType
            + "&Season=" + Season + "&QC_Qty=" + ChkQC_Qty + "&Consolidate=" + ChkPremisesConsolidate + "&TBD=" + ChkTBD + "";
        window.open(URl, "popUpWindowSec" + ReportType, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    }

    return false;

}