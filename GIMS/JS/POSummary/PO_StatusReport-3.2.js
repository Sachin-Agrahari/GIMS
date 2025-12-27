var URL = "PO_Status.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var BindProcessFlowCount = 0;
var FilterPopup = 0;
var Collapse1 = 0;
var ContentBind = 0;
var Globalsearch = 0;

$(document).ready(function () {

    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $("#dvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindBrand(item.value);
                BindStyle(0);
                //  var KeyNO = $("#HKeyNumbers").val();
                //  BindVendor(KeyNO);
                //  $("#dvStyle").jqxComboBox({ disabled: false });
            }
        }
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
    $("#dvBrand").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindStyle(item.value);
                $("#dvStyle").jqxComboBox({ disabled: false });
            }
        }
    });

    $("#dvStyle").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                var BuyerId = $("#dvBuyer").jqxComboBox('val');
                var StyleId = $("#dvStyle").jqxComboBox('val');

                BindKeyNo(BuyerId, item.label, StyleId);
                $("#dvKeyNumber").jqxComboBox({ disabled: false });
            }
        }
    });
    $("#dvKeyNumber").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                $("#HKeyNumbers").val(item.label);
                //   BindVendor();
            }
        }
    });
    $('#txtFromDate').change(function () {
        BindBuyer();
        GetKeyNOs(0, 0);
    });
    $('#txtToDate').change(function () {
        BindBuyer();
        GetKeyNOs(0, 0);
    });
    $("input[name='BuyerMerchant']").change(function () {
        BindBuyer();
    });
    $("#dvFabric").on('select', function (event) {
        var ReportType = $("#HReportType").val();
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindQuality('#dvQuality', 0, 0, item.value);
                //if (ReportType == 0) {
                //    BindPrint('#dvPrint', 0, 0);
                //    BindColour('#dvColour', 0, 0);
                //}

            }
        }
    });
    $('#dvPremises').on('select', function (event) {
        GetSelectedItemfromDropDown('dvPremises');
        //  BindBuyer();
        // GetKeyNOs();
    });
    $('#BtnExportExcel').click(function () {
        $('#TrAdvanceFilter').hide();
        $('#HKeyNumbers').val('');
        GetKeyNOs(1, 1);

    });


    $('#BtnExecute').click(function () {
        $('#TrAdvanceFilter').hide();
        $('#HKeyNumbers').val('');
        GetKeyNOs(1, 0);

        //var ReportType = $("#HReportType").val();
        //if (ReportType == 0) {
        //    BindReport('');
        //}
        //else if (ReportType == 1) {
        //    BindCrystalReport("");
        //}

    });
    $("#ChkEnableDelDate").change(function () {
        if ($(this).prop('checked')) {
            $('#TxtBuyerFromDelDate').removeAttr('disabled');
            $('#TxtBuyerToDelDate').removeAttr('disabled');
        }
        else {

            $('#TxtBuyerFromDelDate').val('');
            $('#TxtBuyerToDelDate').val('');

            $('#TxtBuyerFromDelDate').attr('disabled', 'disabled');
            $('#TxtBuyerToDelDate').attr('disabled', 'disabled');
        }
    });
    $("#ChkEnablePODate").change(function () {
        if ($(this).prop('checked')) {
            $('#txtPOFromDate').removeAttr('disabled');
            $('#txtPOToDate').removeAttr('disabled');
        }
        else {

            $('#txtPOFromDate').val('');
            $('#txtPOToDate').val('');

            $('#txtPOFromDate').attr('disabled', 'disabled');
            $('#txtPOToDate').attr('disabled', 'disabled');
        }
    });
    $("#ChkEnablePONO").change(function () {
        if ($(this).prop('checked')) {
            $('#txtPONOFrom').removeAttr('disabled');
            $('#txtPONOTo').removeAttr('disabled');
        }
        else {

            $('#txtPONOFrom').val('');
            $('#txtPONOTo').val('');

            $('#txtPONOFrom').attr('disabled', 'disabled');
            $('#txtPONOTo').attr('disabled', 'disabled');
        }
    });
    $("#ChkEnableExpectedDate").change(function () {
        if ($(this).prop('checked')) {
            $('#txtExpectedFromDate').removeAttr('disabled');
            $('#txtExpectedToDate').removeAttr('disabled');
        }
        else {

            $('#txtExpectedFromDate').val('');
            $('#txtExpectedToDate').val('');

            $('#txtExpectedFromDate').attr('disabled', 'disabled');
            $('#txtExpectedToDate').attr('disabled', 'disabled');
        }
    });
    $('#BtnAdvancefilter').click(function () {

        if ($('#TrAdvanceFilter').is(':visible'))
            $('#TrAdvanceFilter').hide();
        else
            $('#TrAdvanceFilter').show();
    });
    $('#ChkDelDate').click(function () {
        // $('#txtToDate').show();
        // $('#TDdated').css('width', '150px');
        // $('#LblExfactoryDate').show();
        //  $("#dvBrand").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Brand ...' });
        // $("#dvPremises").jqxComboBox({ width: 100, dropDownWidth: 200, placeHolder: 'Premises ...' });
    });
    $('#ChkExfactoryDate').click(function () {
        // $('#txtToDate').hide();
        //  $('#TDdated').css('width', '100px');
        //   $('#LblExfactoryDate').hide();
        //  $("#dvBrand").jqxComboBox({ width: 200, dropDownWidth: 200, placeHolder: 'Brand ...' });
        //  $("#dvPremises").jqxComboBox({ width: 200, dropDownWidth: 200, placeHolder: 'Premises ...' });
    });
    DropdownKeyPress();
    $('#txtGRNFromDate').change(function () {
        if ($('#txtGRNToDate').val() == '') {
            $('#txtGRNToDate').val($('#txtGRNFromDate').val());
        }

    });
    $('#txtPOFromDate').change(function () {
        if ($('#txtPOToDate').val() == '') {
            $('#txtPOToDate').val($('#txtPOFromDate').val());
        }
    });
    $('#txtExpectedFromDate').change(function () {
        if ($('#txtExpectedToDate').val() == '') {
            $('#txtExpectedToDate').val($('#txtExpectedFromDate').val());
        }
    });
    $('#TxtBuyerFromDelDate').change(function () {
        if ($('#TxtBuyerToDelDate').val() == '') {
            $('#TxtBuyerToDelDate').val($('#TxtBuyerFromDelDate').val());
        }
    });
    $('#txtInvoiceFrom').keyup(function () {
        $('#txtInvoiceTo').val($(this).val());
    });
    $('#txtGRNFromNo').keyup(function () {
        $('#txtGRNToNo').val($(this).val());
    });
    $('#txtPONOFrom').keyup(function () {
        $('#txtPONOTo').val($(this).val());
    });

    $("#TxtglobalSearch").show();
});
function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, PurchaseType
    , UserId, MatType, compname, CompanyUnit, Style, KeyNo, Buyer, UserGroupPremises, UserProfile, ReportType) {

    $("#HMatType").val(MatType);
    $("#HMode").val(0);
    $("#HCompanyName").val(compname);
    $("#HCompanyUnit").val(CompanyUnit);
    $("#HCompcode").val(LoginCompCode);
    $("#HCompName").val(LoginCompname);
    $("#HUserName").val(LoginUserName);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HSoftUser").val(SoftUserName);
    $("#HUserId").val(UserId);
    $("#HUserGroupPremises").val(UserGroupPremises);
    $("#HUserProfile").val(UserProfile);
    $("#HReportType").val(ReportType);

    DateFildBind();
    BindPremises();

    var source = [{ "DataValue": "Shipped", "DataId": "1" }, { "DataValue": "Un Shipped", "DataId": "0" }, { "DataValue": "Both", "DataId": "2" }];
    $("#dvStatus").jqxComboBox({ selectedIndex: -1, source: source, displayMember: "DataValue", valueMember: "DataId", width: 80, dropDownWidth: 100, height: 25, searchMode: 'containsignorecase', autoComplete: true });

    BindPUOM();
    BindSeason();

    $("#dropdownlistWrapperdvStatus input").attr('readonly', true);
    if (ReportType == 0) {
        $("#dvStatus").jqxComboBox('val', "0");
    }
    else {
        $("#dvStatus").jqxComboBox('val', "2");
    }

    var source1 = [
        { "DataValue": "A/C Credit Note", "DataId": "A/C Credit Note" },
        { "DataValue": "A/C Debit Note", "DataId": "A/C Debit Note" },
        { "DataValue": "A/C Write(Cr.) Off", "DataId": "A/C Write(Cr.) Off" },
        { "DataValue": "A/C Write(Dr.) Off", "DataId": "A/C Write(Dr.) Off" },
        { "DataValue": "Fresh", "DataId": "Fresh" },
        { "DataValue": "Inter Transfer", "DataId": "Inter Transfer" },
        { "DataValue": "Local Sale", "DataId": "Local Sale" },
        { "DataValue": "OverDyeing", "DataId": "OverDyeing" },
        { "DataValue": "Reject", "DataId": "Reject" },
        { "DataValue": "Reprocess", "DataId": "Reprocess" },
        { "DataValue": "Returnable", "DataId": "Returnable" },
        { "DataValue": "Re Issue", "DataId": "Re Issue" },
        { "DataValue": "Sample", "DataId": "Sample" },

    ];
    // $("#dvItemStatus").jqxComboBox({ selectedIndex: -1, source: source1, displayMember: "DataValue", valueMember: "DataId", width: 170, dropDownWidth: 200, height: 25, searchMode: 'containsignorecase', autoComplete: true,checkboxes:true });
    $("#dvItemStatus").jqxComboBox({ selectedIndex: -1, source: source1, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", checkboxes: true, width: 170, height: 25, placeHolder: 'Status ...', searchMode: 'containsignorecase', autoComplete: true });

    BindBuyer();

    var PrintPlaceHolder = 'Print';
    var QualityPlaceHolder = 'Quality';
    if (ReportType == 3 || ReportType == 4) {
        PrintPlaceHolder = 'Type';
        QualityPlaceHolder = 'Size';
    }
    $("#dvBrand").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Brand ...' });
    $("#dvStyle").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Style ...' });
    $("#dvKeyNumber").jqxComboBox({ width: 100, dropDownWidth: 200, placeHolder: 'KeyNo ...' });
    //  $("#dvVendor").jqxComboBox({ width: 100, dropDownWidth: 200, placeHolder: 'Vendor ...' });
    $("#dvQuality").jqxComboBox({ width: 170, dropDownWidth: 200, placeHolder: QualityPlaceHolder + ' ...' });
    $("#dvPrint").jqxComboBox({ width: 170, dropDownWidth: 200, placeHolder: PrintPlaceHolder + '...' });
    $("#dvColour").jqxComboBox({ width: 170, dropDownWidth: 200, placeHolder: 'Colour ...' });

    source1 = [
        { "DataValue": "", "DataId": "" },
        { "DataValue": "Main", "DataId": "Main" },
        { "DataValue": "Linning", "DataId": "Linning" },
        { "DataValue": "Other Fabric", "DataId": "Other Fabric" }
    ];
    // $("#dvItemStatus").jqxComboBox({ selectedIndex: -1, source: source1, displayMember: "DataValue", valueMember: "DataId", width: 170, dropDownWidth: 200, height: 25, searchMode: 'containsignorecase', autoComplete: true,checkboxes:true });
    $("#dvFabricType").jqxComboBox({ selectedIndex: -1, source: source1, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", checkboxes: false, width: 170, height: 25, placeHolder: 'Fabric Type...', searchMode: 'containsignorecase', autoComplete: true });

    var Segmentsource = [
        { "DataValue": "", "DataId": "" },
        { "DataValue": "Woven", "DataId": "Woven" },
        { "DataValue": "Knitted", "DataId": "Knitted" }
    ];
    // $("#dvItemStatus").jqxComboBox({ selectedIndex: -1, source: source1, displayMember: "DataValue", valueMember: "DataId", width: 170, dropDownWidth: 200, height: 25, searchMode: 'containsignorecase', autoComplete: true,checkboxes:true });
    $("#dvSegment").jqxComboBox({ selectedIndex: -1, source: Segmentsource, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", checkboxes: false, width: 170, height: 25, placeHolder: 'Segment...', searchMode: 'containsignorecase', autoComplete: true });



    if (ReportType == 0) {
        $('#lblmainhead').text('FABRIC PO STATUS REPORT');
        GetKeyNOs(3, 0);
        $('#LblEntryDelDate').text('Del. Date From');
        $('#TrMattype').hide();
        $('#TrShrinkage').hide();
        $('#TrGRN').hide();
        $('#TrProdGRNAll').hide();
        $('#BtnExport').show();
        $('#BtnPrint').show();
        $('#TrSupplier').hide();
        $('#TblCompPending').show();
        $('#TRUOM').show();
        $('#DvAdvanceFilter').removeClass('CAdvanceFilter1').addClass('CAdvanceFilter');

        $("#TxtglobalSearch").show();

    }
    else if (ReportType == 1 || ReportType == 3) {
        $('#lblmainhead').text('FABRIC GRN CHECKLIST');

        $('#DvAdvanceFilter').removeClass('CAdvanceFilter').addClass('CAdvanceFilter1');

        $('#LblEntryDelDate').text('Entry Date');
        $('#TrMattype').show();
        $('#TrShrinkage').show();
        $('#TrGRN').show();
        $('#TrProdGRNAll').show();
        $('#Colmn1').css('height', '470px');
        $('#Colmn2').css('height', '470px');
        $('#BtnExport').hide();
        $('#BtnPrint').hide();
        $('#TrSampleMerchant').hide();
        $('#TrProdMerchant').hide();
        $('#TrSorting').hide();
        $('#TrSupplier').show();
        $('#TblCompPending').hide();
        BindSupplier();
        if (ReportType == 3) {
            $('#lblmainhead').text('ACCESSORY GRN CHECKLIST');
            $('#LblFabric').text('Accessory');
            $('#Legend1').text('Accessory');
            $('#LblPrint').text('Type');
            $('#LblQuality').text('Size');
            $('#TrMattype').hide();
            $('#LblShrinkage').hide();
        }
        GetKeyNOs(0, 0);
        BindCrystalReport("", 0);
        $('#BtnExportExcel').show();

    }
    else if (ReportType == 2 || ReportType == 4) {
        $('#lblmainhead').text('FABRIC ISSUE CHECKLIST');
        $('#DvAdvanceFilter').removeClass('CAdvanceFilter').addClass('CAdvanceFilter1');

        $('#LblGrnNoFrom').text('Challan# From');
        $('#LblGRNDateFrom').text('Challan Date From');
        $('#LblInvoiceNoFrom').text('Inv.# From');
        $('#LblEntryDelDate').text('Entry Date');
        $('#TrMattype').show();
        $('#TrShrinkage').show();
        $('#TrGRN').show();
        $('#TrProdGRNAll').show();
        $('#Colmn1').css('height', '470px');
        $('#Colmn2').css('height', '470px');
        $('#BtnExport').hide();
        $('#BtnPrint').hide();
        $('#TrSampleMerchant').hide();
        $('#TrProdMerchant').hide();
        $('#TrSorting').hide();
        $('#TrSupplier').show();
        $('#TblCompPending').hide();
        $('#TrItemStatus').show();

        BindSupplier();
        if (ReportType == 4) {
            $('#lblmainhead').text('ACCESSORY ISSUE CHECKLIST');
            $('#LblFabric').text('Accessory');
            $('#Legend1').text('Accessory');
            $('#LblPrint').text('Type');
            $('#LblQuality').text('Size');
            $('#TrMattype').hide();
            $('#LblShrinkage').hide();
        }

        GetKeyNOs(0, 0);
        BindCrystalReport("", 0);
        $('#BtnExportExcel').show();
    }
}

function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {
    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();
    var StyleID = "", Key_NUmber = "";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        if ($('#checkboxFormatterStyleMaster-' + CurrRow).is(":checked")) {
            StyleID += $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID') + ",";
            Key_NUmber += $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber') + ",";
        }

    }
    if (Key_NUmber != "") {

        $("#dropdownlistWrapperdvKeyNumber input").val(Key_NUmber);
        BindReport(Key_NUmber, 0);
    }
}

function BindSeason() {
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSeason",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dvSeason").jqxComboBox({
                    selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId"
                    , width: 100, height: 25, placeHolder: 'Season ...', searchMode: 'containsignorecase', autoComplete: true
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}


function BindPUOM() {
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPUOM",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dvUOM").jqxComboBox({
                    selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId"
                    , width: 100, height: 25, placeHolder: 'UOM ...', searchMode: 'containsignorecase', autoComplete: true
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function ExportReport() {
    BindReport("", 1);
    //var html = $("#Printarea").html();
    //window.open('data:application/vnd.ms-excel,' + escape(html));
}
function DropdownKeyPress() {
    $("#dropdownlistContentdvBuyer input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvBuyer").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvBrand input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvBrand").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistWrapperdvStyle input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvStyle").jqxComboBox('val', '');
        }

        var TextValue = $(this).val();
        if (e.which == 13) {
            $("#HStyles").val(TextValue)
            GetKeyNOsByStyle();
        }

    });
    $("#dropdownlistWrapperdvKeyNumber input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvKeyNumber").jqxComboBox('val', '');
        }
        if (e.which == 13) {
            var keyNo = $(this).val();
            BindReport(keyNo, 0);
        }
    });
    $("#dropdownlistWrapperdvVendor input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvVendor").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvSamplingMerchant input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvSamplingMerchant").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvProdMerchant input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvProdMerchant").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvFabric input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvFabric").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistWrapperdvPrint input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvPrint").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvColour input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvColour").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvQuality input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvQuality").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvProcess input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvProcess").jqxComboBox('val', '');
        }
    });
}
function DateFildBind() {
    $('#txtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-1");

    $('#txtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtBuyerFromDelDate').datepicker({
        dateFormat: 'dd-M-yy',
    });

    $('#TxtBuyerToDelDate').datepicker({
        dateFormat: 'dd-M-yy',
    });
    $('#TxtBuyerFromDelDate').attr('disabled', 'disabled');
    $('#TxtBuyerToDelDate').attr('disabled', 'disabled');

    $('#txtPOFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    });

    $('#txtPOToDate').datepicker({
        dateFormat: 'dd-M-yy',
    });

    $('#txtPOFromDate').attr('disabled', 'disabled');
    $('#txtPOToDate').attr('disabled', 'disabled');

    $('#txtExpectedFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    });

    $('#txtExpectedToDate').datepicker({
        dateFormat: 'dd-M-yy',
    });

    var ReportType = $("#HReportType").val();
    if (ReportType == 1 || ReportType == 2 || ReportType == 3 || ReportType == 4) {

        $('#txtGRNFromDate').datepicker({
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "0");

        $('#txtGRNToDate').datepicker({
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "0");
    }
}
function BindPremises() {

    var LoginCompCode = $("#HCompcode").val();
    var UserGroupPremises = $("#HUserGroupPremises").val();
    var Factory = $("#HFactory").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPremises",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(LoginCompCode), UserGroupPremises: JSON.stringify(UserGroupPremises) },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;

                $("#dvPremises").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", checkboxes: true, width: 100, height: 25, placeHolder: 'Premises ...', searchMode: 'containsignorecase', autoComplete: true });
                $("#dvPremises").jqxComboBox('checkItem', Factory);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBuyer() {
    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var LoginCompCode = $("#HCompcode").val();
    var Status = $("#dvStatus").jqxComboBox('val');
    var DelExfact = $("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var BuyerMerchant = $("input[name='BuyerMerchant']:checked").val();
    var UserProfile = $("#HUserProfile").val();
    var LoginUser = $("#HSoftUser").val();
    var ReportType = $("#HReportType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBuyer",
            contentType: "application/json; charset=utf-8",
            data: {
                Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
                , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
                , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), ReportType: JSON.stringify(ReportType)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dvBuyer").jqxComboBox({
                    selectedIndex: -1, source: sou, dropDownWidth: 300, displayMember: "DataValue", valueMember: "DataId",
                    width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBrand(BuyerId) {
    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var LoginCompCode = $("#HCompcode").val();
    var Status = $("#dvStatus").jqxComboBox('val');
    var DelExfact = $("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var BuyerMerchant = $("input[name='BuyerMerchant']:checked").val();
    var UserProfile = $("#HUserProfile").val();
    var LoginUser = $("#HSoftUser").val();
    var ReportType = $("#HReportType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBrand",
            contentType: "application/json; charset=utf-8",
            data: {
                Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
                , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
                , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId), ReportType: JSON.stringify(ReportType)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dvBrand").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", width: 120, height: 25, placeHolder: 'Brand ...', autoComplete: true });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindStyle() {
    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var LoginCompCode = $("#HCompcode").val();
    var Status = $("#dvStatus").jqxComboBox('val');
    var DelExfact = $("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var BuyerMerchant = $("input[name='BuyerMerchant']:checked").val();
    var UserProfile = $("#HUserProfile").val();
    var LoginUser = $("#HSoftUser").val();
    var BuyerId = $("#dvBuyer").jqxComboBox('val');
    var Brand = $("#dvBrand").jqxComboBox('val');
    var ReportType = $("#HReportType").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: {

                Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
                , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
                , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId)
                , Brand: JSON.stringify(Brand), ReportType: JSON.stringify(ReportType)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dvStyle").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", width: 120, height: 25, placeHolder: 'Style ...', autoComplete: true });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindKeyNo(BuyerId, Style, StyleId) {
    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var LoginCompCode = $("#HCompcode").val();
    var Status = $("#dvStatus").jqxComboBox('val');
    var DelExfact = $("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var BuyerMerchant = $("input[name='BuyerMerchant']:checked").val();
    var UserProfile = $("#HUserProfile").val();
    var LoginUser = $("#HSoftUser").val();
    var Brand = $("#dvBrand").jqxComboBox('val');
    var ReportType = $("#HReportType").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindKeyNumber",
            contentType: "application/json; charset=utf-8",
            data: {
                Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
                , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
                , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId)
                , Brand: JSON.stringify(Brand), Style: JSON.stringify(Style), ReportType: JSON.stringify(ReportType), StyleId: JSON.stringify(StyleId)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dvKeyNumber").jqxComboBox({
                    selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId",
                    width: 100, dropDownWidth: 200, height: 25, placeHolder: 'KeyNo ...', autoComplete: true
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindVendor(ObjectName, ids, IDVal) {
    var KeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();
    var remoteSearch = false;
    //if (ReportType == 0)
    //remoteSearch = true;

    var Search = "";

    var source = {
        datatype: 'json',
        cache: true,
        datafields: [
            { name: 'DataValue' },
            { name: 'DataId' }
        ],
        data: "{Search:" + JSON.stringify(Search) + ",KeyNumbers:" + JSON.stringify(KeyNumbers) + ", ReportType:" + JSON.stringify(ReportType) + ", Supplier:" + JSON.stringify(0) + "}",
        url: URL + '/BindVendor'
    };

    // data adapter
    var dataAdapter = new jQuery.jqx.dataAdapter(source, {
        loadServerData: function (serverdata, source, callback) {
            if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
                Search = jQuery(ObjectName).jqxComboBox('searchString');
            }

            $.ajax(
                {
                    type: "POST",
                    url: URL + "/BindVendor",
                    contentType: "application/json; charset=utf-8",
                    data: "{Search:" + JSON.stringify(Search) + ",KeyNumbers:" + JSON.stringify(KeyNumbers) + ", ReportType:" + JSON.stringify(ReportType) + ", Supplier:" + JSON.stringify(0) + "}",
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        callback({
                            records: response.d
                        });
                    }
                });
        },
        formatData: function (data) {
            if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
                str = jQuery(ObjectName).jqxComboBox('searchString');
                return jQuery(ObjectName).jqxComboBox('searchString');
            }
        }
    });

    $(ObjectName).jqxComboBox({
        dropDownWidth: 400, selectedIndex: 0, displayMember: "DataValue", autoComplete: true
        , valueMember: "DataId", source: dataAdapter, width: 120, height: 22
        , placeHolder: 'Vendor ...', searchMode: "startswithignorecase"
    });

    // comboBox
    //jQuery(ObjectName).jqxComboBox({   , selectionMode: "dropDownList", autoComplete: true
    //    width: 120,
    //    height: 22,
    //    dropDownWidth: 300,
    //    source: dataAdapter,
    //    remoteAutoComplete: remoteSearch,
    //    selectedIndex: 0,
    //    placeHolder: 'Vendor ...',
    //    displayMember: 'DataValue',
    //    valueMember: 'DataId',
    //    renderer: function (index, label, value) {
    //        var item = dataAdapter.records[index];
    //        if (item != null) {
    //            var label = item.DataValue;
    //            return label;
    //        }
    //        return '';
    //    },
    //    renderSelectedItem: function (index, item) {
    //        var item = dataAdapter.records[index];
    //        if (item != null) {
    //            var label = item.DataValue;
    //            return label;
    //        }
    //        return '';
    //    },
    //    search: function (searchString) {
    //        dataAdapter.dataBind();
    //    }
    //});
    // dataAdapter.dataBind();

    $(ObjectName).jqxComboBox('selectItem', IDVal);
}
function BindSupplier() {
    var KeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();
    var Search = '';

    $.ajax(
        {
            type: "POST",
            url: URL + "/BindVendor",
            contentType: "application/json; charset=utf-8",
            data: "{Search:" + JSON.stringify(Search) + ",KeyNumbers:" + JSON.stringify(KeyNumbers) + ", ReportType:" + JSON.stringify(ReportType) + ", Supplier:" + JSON.stringify(1) + "}",
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dvSupplier").jqxComboBox({
                    selectedIndex: -1, source: sou, width: 170, height: 22, dropDownWidth: 400, displayMember: "DataValue", valueMember: "DataId",
                    placeHolder: 'Supplier ...', searchMode: 'containsignorecase', autoComplete: true
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


}
function GetSelectedItemfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    var checkedText = "";
    $.each(items, function (index) {
        checkedItems += this.value + ", ";
        checkedText += this.label + ", ";
    });

    $("#" + Dropdown).attr('title', checkedText);
    return checkedItems;
}
function GetKeyNOs(RepType, excel) {
    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var LoginCompCode = $("#HCompcode").val();
    // var Status = $("#dvStatus").jqxComboBox('val');

    var Status = "0";
    if ($("#dvStatus").jqxComboBox('getSelectedItem') != null)
        Status = $("#dvStatus").jqxComboBox('val');


    var DelExfact = $("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var BuyerMerchant = $("input[name='BuyerMerchant']:checked").val();
    var UserProfile = $("#HUserProfile").val();
    var LoginUser = $("#HSoftUser").val();
    //var BuyerId = $("#dvBuyer").jqxComboBox('val');
    var BuyerId = "0";
    if ($("#dvBuyer").jqxComboBox('getSelectedItem') != null)
        BuyerId = $("#dvBuyer").jqxComboBox('val');

    var Brand = "";
    if ($("#dvBrand").jqxComboBox('getSelectedItem') != null)
        Brand = $("#dvBrand").jqxComboBox('getSelectedItem').label;

    var Style = "";
    if ($("#dvStyle").jqxComboBox('getSelectedItem') != null)
        Style = $("#dvStyle").jqxComboBox('getSelectedItem').label;
    var KeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();

    if (ReportType != 0) {

        BindCrystalReport('', excel);
        if (RepType == 0 || RepType == 3) {
            BindVendor("#dvVendor", 0, 0);
            BindFabric('#dvFabric', 0, 0);
            BindProcess();
            BindPrint('#dvPrint', 0, 0);
            BindColour('#dvColour', 0, 0);

            if (ReportType == 0) {
                BindSampleMerchant();
                BindProdMerchant();
            }
        }
        return;
    }


    $.ajax(
        {
            type: "GET",
            url: URL + "/GetKeyNumber",
            contentType: "application/json; charset=utf-8",
            data: {
                Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
                , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
                , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId)
                , Brand: JSON.stringify(Brand), Style: JSON.stringify(Style), Key_Number: JSON.stringify(KeyNumbers), ReportType: JSON.stringify(ReportType)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#HKeyNumbers").val(sou);

                if (RepType == 1 || RepType == 3) {

                    if (ReportType == 0) {
                        BindReport(sou, 0);
                    }
                    else {
                        BindCrystalReport('', excel);
                    }
                }

                if (RepType == 0 || RepType == 3) {
                    BindVendor("#dvVendor", 0, 0);
                    BindFabric('#dvFabric', 0, 0);
                    BindProcess();
                    BindPrint('#dvPrint', 0, 0);
                    BindColour('#dvColour', 0, 0);

                    if (ReportType == 0) {
                        BindSampleMerchant();
                        BindProdMerchant();
                    }
                }


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function GetKeyNOsByStyle() {

    var Style = $("#HStyles").val();
    var ReportType = $("#HReportType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetKeyNumberByStyle",
            contentType: "application/json; charset=utf-8",
            data: {
                Style: JSON.stringify(Style)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                if (ReportType == 0) {
                    BindReport(sou, 0);
                }
                else {
                    BindCrystalReport('', 0);
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindReport(KeyNos, Export) {

    var Vendor = "0";
    if ($("#dvVendor").jqxComboBox('getSelectedItem') != null)
        Vendor = $("#dvVendor").jqxComboBox('val');

    var DelFromDate = $('#TxtBuyerFromDelDate').val();
    var DelToDate = $('#TxtBuyerToDelDate').val();
    //  var SampleMerchant = $("#dvSamplingMerchant").jqxComboBox('val');
    //  var ProdMerchant = $("#dvProdMerchant").jqxComboBox('val');

    var SampleMerchant = "";
    //if ($("#dvSamplingMerchant").jqxComboBox('getSelectedItem') != null)
        SampleMerchant = GetAllSelectedValue("dvSamplingMerchant");
        //SampleMerchant = $("#dvSamplingMerchant").jqxComboBox('val');

    var ProdMerchant = "";
  //  if ($("#dvProdMerchant").jqxComboBox('getSelectedItem') != null)
        ProdMerchant = GetAllSelectedValue("dvProdMerchant");
        //ProdMerchant = $("#dvProdMerchant").jqxComboBox('val');

    

    var Process = "";
    if ($("#dvProcess").jqxComboBox('getSelectedItem') != null)
        Process = $("#dvProcess").jqxComboBox('val');

    // var Process = $("#dvProcess").jqxComboBox('val');
    var PurchaseType = $("input[name='PurchaseType']:checked").val();
    var POFromDate = $('#txtPOFromDate').val();
    var POToDate = $('#txtPOToDate').val();
    var PONOFrom = $('#txtPONOFrom').val();
    var PONOTo = $('#txtPONOTo').val();
    var ExpectedFromDate = $('#txtExpectedFromDate').val();
    var ExpectedToDate = $('#txtExpectedToDate').val();
    var Status = $("input[name='Status']:checked").val();
    var Units = $("#HCompcode").val();
    var OrderType = $("input[name='OrderType']:checked").val();
    var Sorting = $("input[name='rdSorting']:checked").val();

    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var ShippedStatus = 2;
    if ($("#dvStatus").jqxComboBox('getSelectedItem') != null)
        ShippedStatus = $("#dvStatus").jqxComboBox('val');

    var DelExfact = $("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#chkDateFillter").is(':checked') ? $("#txtFromDate").val() : "";
    var TDate = $("#txtToDate").val() ? $("#txtToDate").val() : "";

    var BuyerMerchant = $("input[name='BuyerMerchant']:checked").val();

    var BuyerId = 0;
    if ($("#dvBuyer").jqxComboBox('getSelectedItem') != null)
        BuyerId = $("#dvBuyer").jqxComboBox('val');

    var Brand = "0";
    if ($("#dvBrand").jqxComboBox('getSelectedItem') != null)
        Brand = $("#dvBrand").jqxComboBox('val');

    var Style = "0";
    if ($("#dvStyle").jqxComboBox('getSelectedItem') != null)
        Style = $("#dvStyle").jqxComboBox('val');

    var KeyNumbers = "";
    if ($("#dvKeyNumber").jqxComboBox('getSelectedItem') != null)
        KeyNumbers = $("#dvKeyNumber").jqxComboBox('val');

    if (KeyNumbers == "")
        KeyNumbers = $("#dropdownlistWrapperdvKeyNumber input").val();

    //if (KeyNumbers == "")
    //    KeyNumbers = KeyNos;

    var MatID = "0";
    if ($("#dvFabric").jqxComboBox('getSelectedItem') != null)
        MatID = $("#dvFabric").jqxComboBox('val');

    var PrintID = "0";
    if ($("#dvPrint").jqxComboBox('getSelectedItem') != null)
        PrintID = $("#dvPrint").jqxComboBox('val');

    var ColorId = "0";
    if ($("#dvColour").jqxComboBox('getSelectedItem') != null)
        ColorId = $("#dvColour").jqxComboBox('val');

    var QualityId = "0";
    if ($("#dvQuality").jqxComboBox('getSelectedItem') != null)
        QualityId = $("#dvQuality").jqxComboBox('val');

    var UnitID = "0";
    if ($("#dvUOM").jqxComboBox('getSelectedItem') != null)
        UnitID = $("#dvUOM").jqxComboBox('val');


    var Season = "0";
    if ($("#dvSeason").jqxComboBox('getSelectedItem') != null)
        Season = $("#dvSeason").jqxComboBox('val');

    var FabricType = "";
    if ($("#dvFabricType").jqxComboBox('getSelectedItem') != null)
        FabricType = $("#dvFabricType").jqxComboBox('val');

    var dvSegment = "";
    if ($("#dvSegment").jqxComboBox('getSelectedItem') != null)
        dvSegment = $("#dvSegment").jqxComboBox('val');

    $.ajax(
        {
            type: "POST",
            url: URL + "/BindReport",
            contentType: "application/json; charset=utf-8",
            data: "{KeyNos:" + JSON.stringify(KeyNumbers) + ",MatID:" + JSON.stringify(MatID) + ",ColorId:" + JSON.stringify(ColorId) +
                ",PrintID:" + JSON.stringify(PrintID) + ",QualityId:" + JSON.stringify(QualityId) + ",DelFromDate:" + JSON.stringify(DelFromDate)
                + ",DelToDate:" + JSON.stringify(DelToDate) + ",SampleMerchant:" + JSON.stringify(SampleMerchant) + ",ProdMerchant:" + JSON.stringify(ProdMerchant)
                + ",Units:" + JSON.stringify(Units) + ",Process:" + JSON.stringify(Process) + ",PurchaseType:" + JSON.stringify(PurchaseType)
                + ",POFromDate:" + JSON.stringify(POFromDate) + ",POToDate:" + JSON.stringify(POToDate) + ",PONOFrom:" + JSON.stringify(PONOFrom)
                + ",PONOTo:" + JSON.stringify(PONOTo) + ",ExpectedFromDate:" + JSON.stringify(ExpectedFromDate) + ",ExpectedToDate:" + JSON.stringify(ExpectedToDate)
                + ",Vendor:" + JSON.stringify(Vendor) + ",Status:" + JSON.stringify(Status) + ",OrderType:" + JSON.stringify(OrderType) + ",Sorting:" + JSON.stringify(Sorting)
                + ",Premises:" + JSON.stringify(Premises) + ",ShippedStatus:" + JSON.stringify(ShippedStatus) + ",DelExfact:" + JSON.stringify(DelExfact)
                + ",FDate:" + JSON.stringify(FDate) + ",TDate:" + JSON.stringify(TDate) + ", BuyerMerchant:" + JSON.stringify(BuyerMerchant) + ",BuyerId:" + JSON.stringify(BuyerId)
                + ",Brand:" + JSON.stringify(Brand) + ",Style:" + JSON.stringify(Style) + ",UnitID:" + JSON.stringify(UnitID) + ",Season:" + JSON.stringify(Season)
                + ",Export:" + JSON.stringify(Export) + ",FabricType:" + JSON.stringify(FabricType) + ",Segment:" + JSON.stringify(dvSegment) + "}",
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                if (Export == 0) {
                    $('#Printarea').html('');
                    $('#Printarea').append(response.d);
                }
                else
                    window.open('data:application/vnd.ms-excel,' + escape(sou));
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function PrintReport() {

    var panel = document.getElementById("Printarea");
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
    printWindow.document.write('<br/><br/>' + panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();



    // setTimeout(function () {
    printWindow.print();
    //   }, 1000);
    // setTimeout(function () {
    printWindow.close();
    //}, 500);
    return false;
}
function BindFabric(ObjectName, ids, IDVal) {

    var KeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();
    var TxtPlaceHolder = 'Fabric';
    var remoteSearch = false;
    if (ReportType == 3 || ReportType == 4) {
        TxtPlaceHolder = 'Accessory';

    }
    if (ReportType == 0) {
        remoteSearch = true;
    }

    $.ajax(
        {
            type: "POST",
            url: URL + "/BindFabric",
            contentType: "application/json; charset=utf-8",
            data: "{KeyNumbers:" + JSON.stringify(KeyNumbers) + ", ReportType:" + JSON.stringify(ReportType) + "}",
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $(ObjectName).jqxComboBox({
                    selectedIndex: -1, source: sou, displayMember: "DataValue"
                    , valueMember: "DataId", width: 170, height: 25, placeHolder: TxtPlaceHolder + '...'
                    , searchMode: 'startswithignorecase', autoComplete: true, dropDownWidth: 250,
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPrint(ObjectName, ids, IDVal) {

    var KeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();
    var TxtPlaceHolder = 'Print';
    if (ReportType == 3 || ReportType == 4) {
        TxtPlaceHolder = 'Type';
    }

    $.ajax(
        {
            type: "POST",
            url: URL + "/BindPrint",
            contentType: "application/json; charset=utf-8",
            data: "{KeyNumbers:" + JSON.stringify(KeyNumbers) + ", ReportType:" + JSON.stringify(ReportType) + "}",
            dataType: "json",
            async: false,
            success: function (response) {

                var sou = response.d;
                $(ObjectName).jqxComboBox({
                    selectedIndex: -1, source: sou, displayMember: "DataValue"
                    , valueMember: "DataId", width: 170, height: 25, placeHolder: TxtPlaceHolder + ' ...'
                    , searchMode: 'startswithignorecase', autoComplete: true, dropDownWidth: 250,
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindColour(ObjectName, ids, IDVal) {
    BindColourApi('dvColour', { dropDownWidth: 727, dropDownHeight: 200, width: 170, height: 22, placeHolder: 'Colour ...', autoComplete: true, searchMode: 'containsignorecase' });
    return;

    var KeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();
    var remoteSearch = true;

    var Search = "";

    var source = {
        datatype: 'json',
        cache: true,
        datafields: [
            { name: 'DataValue' },
            { name: 'DataId' }
        ],
        data: "{Search:" + JSON.stringify(Search) + ",KeyNumbers:" + JSON.stringify(KeyNumbers) + ", ReportType:" + JSON.stringify(ReportType) + ", Supplier:" + JSON.stringify(0) + "}",
        url: URL + '/BindColour'
    };

    // data adapter
    var dataAdapter = new jQuery.jqx.dataAdapter(source, {
        loadServerData: function (serverdata, source, callback) {
            if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
                Search = jQuery(ObjectName).jqxComboBox('searchString');
            }

            $.ajax(
                {
                    type: "POST",
                    url: URL + "/BindColour",
                    contentType: "application/json; charset=utf-8",
                    data: "{Search:" + JSON.stringify(Search) + ",KeyNumbers:" + JSON.stringify(KeyNumbers) + ", ReportType:" + JSON.stringify(ReportType) + ", Supplier:" + JSON.stringify(0) + "}",
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        callback({
                            records: response.d
                        });
                    }
                });
        },
        formatData: function (data) {
            if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
                str = jQuery(ObjectName).jqxComboBox('searchString');
                return jQuery(ObjectName).jqxComboBox('searchString');
            }
        }
    });

    // comboBox
    jQuery(ObjectName).jqxComboBox({
        width: 170,
        height: 22,
        dropDownWidth: 300,
        source: dataAdapter,
        remoteAutoComplete: remoteSearch,
        selectedIndex: 0,
        placeHolder: 'Colour ...',
        displayMember: 'DataValue',
        valueMember: 'DataId',
        renderer: function (index, label, value) {
            var item = dataAdapter.records[index];
            if (item != null) {
                var label = item.DataValue;
                return label;
            }
            return '';
        },
        renderSelectedItem: function (index, item) {
            var item = dataAdapter.records[index];
            if (item != null) {
                var label = item.DataValue;
                return label;
            }
            return '';
        },
        search: function (searchString) {
            dataAdapter.dataBind();
        }
    });
    dataAdapter.dataBind();

}
function BindQuality(ObjectName, ids, IDVal, Fabric) {

    var KeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();
    var TxtPlaceHolder = 'Quality';
    if (ReportType == 3 || ReportType == 4) {
        TxtPlaceHolder = 'Size';
    }


    $.ajax(
        {
            type: "POST",
            url: URL + "/BindQuality",
            contentType: "application/json; charset=utf-8",
            data: "{KeyNumbers:" + JSON.stringify(KeyNumbers) + ",Fabric:" + JSON.stringify(Fabric) + ", ReportType:" + JSON.stringify(ReportType) + "}",
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $(ObjectName).jqxComboBox({
                    selectedIndex: -1, source: sou, displayMember: "DataValue"
                    , valueMember: "DataId", width: 170, height: 25, placeHolder: TxtPlaceHolder + ' ...'
                    , searchMode: 'startswithignorecase', autoComplete: true, dropDownWidth: 250,
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindProcess() {
    var AllKeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();

    $.ajax(
        {
            type: "POST",
            url: URL + "/BindProcess",
            contentType: "application/json; charset=utf-8",
            data: "{AllKeyNumbers:" + JSON.stringify(AllKeyNumbers) + ",ReportType:" + JSON.stringify(ReportType) + "}",
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dvProcess").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Process ...', searchMode: 'containsignorecase', autoComplete: true });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindSampleMerchant() {
    var AllKeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();

    $.ajax(
        {
            type: "POST",
            url: URL + "/BindSamplingMerchant",
            contentType: "application/json; charset=utf-8",
            data: "{AllKeyNumbers:" + JSON.stringify(AllKeyNumbers) + ",ReportType:" + JSON.stringify(ReportType) + "}",
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                //$("#dvSamplingMerchant").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Sample Mer....', searchMode: 'containsignorecase', autoComplete: true });
                ControlIgCombo("dvSamplingMerchant", sou, true,true)
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function ControlIgCombo(ctrl, data, _checkbox, chkmulti) {
    $("#" + ctrl).igCombo({
        dataSource: data,
        width: 170,
        height: 28,
        dropDownWidth: 270,
        dropDownHeight: 800,
        textKey: "DataValue",
        valueKey: "DataId",
        virtualization: false,
        allowCustomValue: true,
        autoComplete: true,
        headerTemplate: "<div class='dropDownHeaderFooter' " + chkmulti + "><label style='font-weight: bold;'><input type='checkbox'  onchange='CheckedAllItems(this,\"" + ctrl + "\");' /> Select All</label></div>",
        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
        itemTemplate: "<div>${DataValue}</div>",
        placeHolder: "Please select a Item",
        filterExprUrlKey: 'contains',
        highlightMatchesMode: "contains",
        filteringCondition: "contains",
        //autoSelectFirstMatch: false,
        multiSelection: {
            enabled: _checkbox,
            showCheckboxes: _checkbox,
        }, locale: {
            noMatchFoundText: "No match found",
            // placeHolder: "Please select a Item"
        }

    });

}


function GetAllSelectedValue(Dropdown) {
    var SelectedValue = '';
    var items = null;
    try {
        items = $("#" + Dropdown).igCombo('selectedItems');
    }
    catch (err) {
    }

    if (items != null) {
        $.each(items, function (index) {
            SelectedValue += items[index].data.DataId + ',';
        });
    }
    SelectedValue = SelectedValue.replace(/,\s*$/, "");

    if (SelectedValue == "") {
        SelectedValue = "0";
    }

    return SelectedValue;
}

function BindProdMerchant() {
    var AllKeyNumbers = $("#HKeyNumbers").val();
    var ReportType = $("#HReportType").val();
    $.ajax(
        {
            type: "POST",
            url: URL + "/BindProdMerchant",
            contentType: "application/json; charset=utf-8",
            data: "{AllKeyNumbers:" + JSON.stringify(AllKeyNumbers) + ",ReportType:" + JSON.stringify(ReportType) + "}",
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
              //  $("#dvProdMerchant").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Prod. Mer....', searchMode: 'containsignorecase', autoComplete: true });
                ControlIgCombo("dvProdMerchant", sou, true, true)
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindCrystalReport(KeyNos, excel) {

    //  var KeyNos = $("#HKeyNumbers").val();

    var Vendor = "0";
    if ($("#dvVendor").jqxComboBox('getSelectedItem') != null)
        Vendor = $("#dvVendor").jqxComboBox('val');

    var DelFromDate = $('#TxtBuyerFromDelDate').val();
    var DelToDate = $('#TxtBuyerToDelDate').val();

    var SampleMerchant = "";
    if ($("#dvSamplingMerchant").jqxComboBox('getSelectedItem') != null)
        SampleMerchant = GetAllSelectedValue("dvSamplingMerchant");
      //  SampleMerchant = $("#dvSamplingMerchant").jqxComboBox('val');

    var ProdMerchant = "";
    if ($("#dvProdMerchant").jqxComboBox('getSelectedItem') != null)
        ProdMerchant = GetAllSelectedValue("dvProdMerchant");
       // ProdMerchant = $("#dvProdMerchant").jqxComboBox('val');

    var Process = "";
    if ($("#dvProcess").jqxComboBox('getSelectedItem') != null)
        Process = $("#dvProcess").jqxComboBox('val');

    var PurchaseType = $("input[name='PurchaseType']:checked").val();
    var POFromDate = $('#txtPOFromDate').val();
    var POToDate = $('#txtPOToDate').val();
    var PONOFrom = $('#txtPONOFrom').val();
    var PONOTo = $('#txtPONOTo').val();
    var ExpectedFromDate = $('#txtExpectedFromDate').val();
    var ExpectedToDate = $('#txtExpectedToDate').val();
    var Status = $("input[name='Status']:checked").val();
    var Units = $("#HCompcode").val();
    var OrderType = $("input[name='OrderType']:checked").val();
    var Sorting = $("input[name='rdSorting']:checked").val();
    ///

    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var ShippedStatus = 2;
    if ($("#dvStatus").jqxComboBox('getSelectedItem') != null)
        ShippedStatus = $("#dvStatus").jqxComboBox('val');

    var DelExfact = $("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var BuyerMerchant = $("input[name='BuyerMerchant']:checked").val();

    var BuyerId = 0;
    if ($("#dvBuyer").jqxComboBox('getSelectedItem') != null)
        BuyerId = $("#dvBuyer").jqxComboBox('val');

    var Brand = "0";
    if ($("#dvBrand").jqxComboBox('getSelectedItem') != null)
        Brand = $("#dvBrand").jqxComboBox('val');

    var Style = "0", StyleNo = "";
    if ($("#dvStyle").jqxComboBox('getSelectedItem') != null)
        Style = $("#dvStyle").jqxComboBox('val');
    else
        StyleNo = $("#dvStyle").jqxComboBox('val');

    var KeyNumbers = "";
    //if ($("#dvKeyNumber").jqxComboBox('getSelectedItem') != null)
    KeyNumbers = $("#dvKeyNumber").jqxComboBox('val');



    var MatID = "0";
    if ($("#dvFabric").jqxComboBox('getSelectedItem') != null)
        MatID = $("#dvFabric").jqxComboBox('val');

    var PrintID = "0";
    if ($("#dvPrint").jqxComboBox('getSelectedItem') != null)
        PrintID = $("#dvPrint").jqxComboBox('val');

    var ColorId = "0";
    if ($("#dvColour").jqxComboBox('getSelectedItem') != null)
        ColorId = $("#dvColour").jqxComboBox('val');

    var QualityId = "0";
    if ($("#dvQuality").jqxComboBox('getSelectedItem') != null)
        QualityId = $("#dvQuality").jqxComboBox('val');

    var YarnFabric = $("input[name='rdYarnFabric']:checked").val();
    var Shrinkage = ($("#ChkShrinkage").prop('checked') == true ? 1 : 0);
    var POWiseSummary = ($("#ChkPOWiseSummary").prop('checked') == true ? 1 : 0);
    var Approved = $("input[name='Rd_Approved']:checked").val();

    var Fabricator = ($("#ChkFabricator").prop('checked') == true ? 1 : 0);

    var GRNFromNo = $('#txtGRNFromNo').val();
    var GRNToNo = $('#txtGRNToNo').val();
    var GRNFromDate = $('#txtGRNFromDate').val();
    var GRNToDate = $('#txtGRNToDate').val();
    var InvoiceFrom = $('#txtInvoiceFrom').val();
    var InvoiceTo = $('#txtInvoiceTo').val();
    var GrnGroup = '';// $("input[name='ChkGrnGroup']:checked").val();

    $("input:checkbox[name=ChkGrnGroup]:checked").each(function () {
        GrnGroup += $(this).val() + ',';
    });

    var ReportType = $("#HReportType").val();
    var ReturnTostore = ($('#ChkReturnTostore').prop('checked') == true ? 1 : 0);
    var Debit = ($('#ChkDebit').prop('checked') == true ? 1 : 0);

    var Supplier = "0";
    if ($("#dvSupplier").jqxComboBox('getSelectedItem') != null)
        Supplier = $("#dvSupplier").jqxComboBox('val');

    var ItemStatus = "";
    if ($("#dvItemStatus").jqxComboBox('getSelectedItem') != null)
        ItemStatus = GetSelectedItemfromDropDown('dvItemStatus');

    var Billable = $("input[name='Rd_Billable']:checked").val();

    var URL = "";
    URL = "/Reports/Inventory_Report.aspx?KeyNos=" + KeyNumbers + "&MatID=" + MatID + "&ColorId=" + ColorId + "";
    URL += "&PrintID=" + PrintID + "&QualityId=" + QualityId + "&DelFromDate=" + DelFromDate + "";
    URL += "&DelToDate=" + DelToDate + "&SampleMerchant=" + SampleMerchant + "&ProdMerchant=" + ProdMerchant + "";
    URL += "&Units=" + Units + "&Process=" + Process + "&PurchaseType=" + PurchaseType + "&POFromDate=" + POFromDate + "";
    URL += "&POToDate=" + POToDate + "&PONOFrom=" + PONOFrom + "&PONOTo=" + PONOTo + "&ExpectedFromDate=" + ExpectedFromDate + "";
    URL += "&ExpectedToDate=" + ExpectedToDate + "&Vendor=" + Vendor + "&Status=" + Status + "&OrderType=" + OrderType + "";
    URL += "&Sorting=" + Sorting + "&Premises=" + Premises + "&ShippedStatus=" + ShippedStatus + "&DelExfact=" + DelExfact + "";
    URL += "&FDate=" + FDate + "&TDate=" + TDate + "&BuyerMerchant=" + BuyerMerchant + "&BuyerId=" + BuyerId + "";
    URL += "&Brand=" + Brand + "&Style=" + Style + "";
    URL += "&YarnFabric=" + YarnFabric + "&Shrinkage=" + Shrinkage + "&POWiseSummary=" + POWiseSummary + "&GRNFromNo=" + GRNFromNo + "&GRNToNo=" + GRNToNo + "";
    URL += "&GRNFromDate=" + GRNFromDate + "&GRNToDate=" + GRNToDate + "&InvoiceFrom=" + InvoiceFrom + "&InvoiceTo=" + InvoiceTo + "";
    URL += "&GrnGroup=" + GrnGroup + "&ReportType=" + ReportType + "&ReturnTostore=" + ReturnTostore + "&Supplier=" + Supplier + "";
    URL += "&Approved=" + Approved + "&Fabricator=" + Fabricator + "&ItemStatus=" + ItemStatus + "&StyleNo=" + StyleNo + "&Debit=" + Debit + "&Billable=" + Billable + "&Export=" + excel + "";

    $('#FrmCrystalReport').show();
    $('#Printarea').hide();
    $('#FrmCrystalReport').attr('src', URL);


}
function DisabledEnable(Ctrl, TxtCtrl1, TxtCtrl2) {
    if ($(Ctrl).prop('checked')) {
        $('#' + TxtCtrl1).removeAttr('disabled');
        $('#' + TxtCtrl2).removeAttr('disabled');
    }
    else {

        $('#' + TxtCtrl1).val('');
        $('#' + TxtCtrl2).val('');
        $('#' + TxtCtrl1).attr('disabled', 'disabled');
        $('#' + TxtCtrl2).attr('disabled', 'disabled');
    }
}

