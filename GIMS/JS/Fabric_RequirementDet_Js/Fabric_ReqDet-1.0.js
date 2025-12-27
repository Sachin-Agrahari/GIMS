var URL = "Fabric_ReqDetail.aspx";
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
    //$("#dvBuyer").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {
    //            BindBrand(item.value);
    //            BindStyle();
    //            //  var KeyNO = $("#HKeyNumbers").val();
    //            //BindVendor(KeyNO);


    //            //       $("#dvStyle").jqxComboBox({ disabled: false });

    //        }
    //    }
    //});
    //$("#dvStyle").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {
    //            var BuyerId = $("#dvBuyer").jqxComboBox('val');
    //            var StyleId = $("#dvStyle").jqxComboBox('val');


    //            BindKeyNo(BuyerId, StyleId);
    //            $("#dvKeyNumber").jqxComboBox({ disabled: false });
    //        }
    //    }
    //});
    //$("#dvKeyNumber").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {
    //            $("#HKeyNumbers").val(item.label);
    //            //   BindVendor();
    //        }
    //    }
    //});
    //$('#txtFromDate').change(function () {
    //    BindBuyer();
    //    // GetKeyNOs(0);
    //});
    //$('#txtToDate').change(function () {
    //    BindBuyer();
    //    // GetKeyNOs(0);
    //});
    //$("input[name='BuyerMerchant']").change(function () {
    //    BindBuyer();
    //});
    //$("#dvFabric").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {
    //            BindQuality('#dvQuality', 0, 0, item.value);
    //        }
    //    }
    //});
    //$("#dvAccessory").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {
    //            BindSize();
    //            BindType();
    //        }
    //    }
    //});
    //$('#dvPremises').on('select', function (event) {
    //    // GetSelectedItemfromDropDown('dvPremises');
    //    BindBuyer();
    //    // GetKeyNOs();
    //});
    //$('#BtnExecute').click(function () {
    //    $('#TrAdvanceFilter').hide();
    //    //GetKeyNOs(1);
    //    BindReport('');
    //});
    //$("#ChkEnableDelDate").change(function () {
    //    if ($(this).prop('checked')) {
    //        $('#TxtBuyerFromDelDate').removeAttr('disabled');
    //        $('#TxtBuyerToDelDate').removeAttr('disabled');
    //    }
    //    else {

    //        $('#TxtBuyerFromDelDate').val('');
    //        $('#TxtBuyerToDelDate').val('');

    //        $('#TxtBuyerFromDelDate').attr('disabled', 'disabled');
    //        $('#TxtBuyerToDelDate').attr('disabled', 'disabled');
    //    }
    //});
    //$("#ChkEnablePODate").change(function () {
    //    if ($(this).prop('checked')) {
    //        $('#txtPOFromDate').removeAttr('disabled');
    //        $('#txtPOToDate').removeAttr('disabled');
    //    }
    //    else {

    //        $('#txtPOFromDate').val('');
    //        $('#txtPOToDate').val('');

    //        $('#txtPOFromDate').attr('disabled', 'disabled');
    //        $('#txtPOToDate').attr('disabled', 'disabled');
    //    }
    //});
    //$("#ChkEnablePONO").change(function () {
    //    if ($(this).prop('checked')) {
    //        $('#txtPONOFrom').removeAttr('disabled');
    //        $('#txtPONOTo').removeAttr('disabled');
    //    }
    //    else {

    //        $('#txtPONOFrom').val('');
    //        $('#txtPONOTo').val('');

    //        $('#txtPONOFrom').attr('disabled', 'disabled');
    //        $('#txtPONOTo').attr('disabled', 'disabled');
    //    }
    //});
    //$("#ChkEnableExpectedDate").change(function () {
    //    if ($(this).prop('checked')) {
    //        $('#txtExpectedFromDate').removeAttr('disabled');
    //        $('#txtExpectedToDate').removeAttr('disabled');
    //    }
    //    else {

    //        $('#txtExpectedFromDate').val('');
    //        $('#txtExpectedToDate').val('');

    //        $('#txtExpectedFromDate').attr('disabled', 'disabled');
    //        $('#txtExpectedToDate').attr('disabled', 'disabled');
    //    }
    //});
    //$('#BtnAdvancefilter').click(function () {
    //    if ($('#TrAdvanceFilter').is(':visible'))
    //        $('#TrAdvanceFilter').hide();
    //    else
    //        $('#TrAdvanceFilter').show();
    //});
    //$('#ChkDelDate').click(function () {
    //    $('#txtToDate').show();
    //    $('#TDdated').css('width', '150px');
    //    $('#LblExfactoryDate').show();
    //    //  $("#dvBrand").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Brand ...' });
    //    // $("#dvPremises").jqxComboBox({ width: 100, dropDownWidth: 200, placeHolder: 'Premises ...' });
    //});
    //$('#ChkExfactoryDate').click(function () {
    //    $('#txtToDate').hide();
    //    $('#TDdated').css('width', '100px');
    //    $('#LblExfactoryDate').hide();
    //    //  $("#dvBrand").jqxComboBox({ width: 200, dropDownWidth: 200, placeHolder: 'Brand ...' });
    //    //  $("#dvPremises").jqxComboBox({ width: 200, dropDownWidth: 200, placeHolder: 'Premises ...' });
    //});
    //DropdownKeyPress();
    //BindSampleMerchant();
    //BindProdMerchant();
    //BindPOCoordinator();
    //BindReqUserName();
    //$(document).keyup(function (e) {
    //    if (e.keyCode == 27) { // escape key maps to keycode `27`
    //        $('#TrAdvanceFilter').hide();
    //    }
    //});


    //  $('#closeAdvanceFilter').click(function () {
    //    $('#TrAdvanceFilter').hide();
    //});

    $('#BtnExecute').click(function () {
        BindReport();
    });
});
function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, PurchaseType
        , UserId, MatType, compname, CompanyUnit, Style, KeyNo, Buyer, UserGroupPremises, UserProfile) {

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
    DateFildBind();
    BindReport();

    //BindPremises();

    //var source = [{ "DataValue": "Shipped", "DataId": "1" }, { "DataValue": "Un Shipped", "DataId": "0" }, { "DataValue": "Both", "DataId": "2" }];
    //$("#dvStatus").jqxComboBox({ selectedIndex: -1, source: source, displayMember: "DataValue", valueMember: "DataId", width: 80, dropDownWidth: 100, height: 25, searchMode: 'containsignorecase', autoComplete: true });

    //$("#dropdownlistWrapperdvStatus input").attr('readonly', true);
    //$("#dvStatus").jqxComboBox('val', "0");

    //BindBuyer();

    //$("#dvBrand").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Brand ...' });
    //$("#dvStyle").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Style ...' });
    //$("#dvKeyNumber").jqxComboBox({ width: 100, dropDownWidth: 200, placeHolder: 'KeyNo ...' });
    ////  $("#dvVendor").jqxComboBox({ width: 100, dropDownWidth: 200, placeHolder: 'Vendor ...' });
    //$("#dvQuality").jqxComboBox({ width: 170, dropDownWidth: 200, placeHolder: 'Quality ...' });
    //$("#dvPrint").jqxComboBox({ width: 170, dropDownWidth: 200, placeHolder: 'Print ...' });
    //$("#dvColour").jqxComboBox({ width: 170, dropDownWidth: 200, placeHolder: 'Colour ...' });

    //$("#dvSize").jqxComboBox({ width: 170, dropDownWidth: 200, placeHolder: 'Size ...' });
    //$("#dvType").jqxComboBox({ width: 170, dropDownWidth: 200, placeHolder: 'Type ...' });

    ////   GetKeyNOs(3);

    //

    //BindColour('#dvColour', 0, 0);

    //if (MatType == "F") {
    //    $(".Fab").show();
    //    $(".Acc").hide();
    //    $("#Legend9").text("Fabric");
    //    BindFabric('#dvFabric', 0, 0);
    //    BindPrint('#dvPrint', 0, 0);
    //    BindProcess();
    //}
    //else {
    //    BindAccessory();

    //    $(".Fab").hide();
    //    $(".Acc").show();
    //    $("#Legend9").text("Accessory");
    //}

}
function ExportReport() {

    $('.TdHide').remove();


    var html = $("#Printarea").html();
    window.open('data:application/vnd.ms-excel,' + escape(html));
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
            BindReport(keyNo);
        }
    });
    //$("#dropdownlistWrapperdvVendor input").keyup(function (e) {
    //    if ($(this).val().trim() == '') {
    //        $("#dvVendor").jqxComboBox('val', '');
    //    }
    //});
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


    BindPartyApi("dvBuyer", 1, { dropDownWidth: 200, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });

    //var Premises = GetSelectedItemfromDropDown('dvPremises');
    //var LoginCompCode = $("#HCompcode").val();
    //var Status = $("#dvStatus").jqxComboBox('val');
    //var DelExfact = 0;// $("input[name='ExfacDelDate']:checked").val();
    //var FDate = $("#txtFromDate").val();
    //var TDate = $("#txtToDate").val();
    //var BuyerMerchant =0//$("input[name='BuyerMerchant']:checked").val();
    //var UserProfile = $("#HUserProfile").val();

    //var LoginUser = $("#HSoftUser").val();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindBuyer",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
    //        , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
    //        , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile)
    //    },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;
    //        $("#dvBuyer").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindBrand(BuyerId) {

    BindBrandApi("dvBrand", BuyerId, { dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Brand ...', searchMode: 'containsignorecase', autoComplete: true });

    //var Premises = GetSelectedItemfromDropDown('dvPremises');
    //var LoginCompCode = $("#HCompcode").val();
    //var Status = $("#dvStatus").jqxComboBox('val');
    //var DelExfact = 0;// $("input[name='ExfacDelDate']:checked").val();
    //var FDate = $("#txtFromDate").val();
    //var TDate = $("#txtToDate").val();
    //var BuyerMerchant = 0;// $("input[name='BuyerMerchant']:checked").val();
    //var UserProfile = $("#HUserProfile").val();
    //var LoginUser = $("#HSoftUser").val();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindBrand",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
    //        , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
    //        , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId)
    //    },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;
    //        $("#dvBrand").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", width: 120, height: 25, placeHolder: 'Brand ...', autoComplete: true });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindStyle() {
    var BuyerId = $("#dvBuyer").jqxComboBox('val');
    var Status = $("#dvStatus").jqxComboBox('val');
    BindApiStyle("dvStyle", BuyerId, 1, Status, { dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true });

    //var Premises = GetSelectedItemfromDropDown('dvPremises');
    //var LoginCompCode = $("#HCompcode").val();
    //var Status = $("#dvStatus").jqxComboBox('val');
    //var DelExfact = 0;// $("input[name='ExfacDelDate']:checked").val();
    //var FDate = $("#txtFromDate").val();
    //var TDate = $("#txtToDate").val();
    //var BuyerMerchant = 0;//$("input[name='BuyerMerchant']:checked").val();
    //var UserProfile = $("#HUserProfile").val();
    //var LoginUser = $("#HSoftUser").val();

    //var BuyerId = $("#dvBuyer").jqxComboBox('val');
    //var Brand = $("#dvBrand").jqxComboBox('val');


    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindStyle",
    //    contentType: "application/json; charset=utf-8",
    //    data: {

    //        Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
    //        , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
    //        , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId), Brand: JSON.stringify(Brand)
    //    },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;
    //        $("#dvStyle").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", width: 120, height: 25, placeHolder: 'Style ...', autoComplete: true });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindKeyNo(BuyerId, Style) {

    var Status = $("#dvStatus").jqxComboBox('val');
    BindKeyNoApi("dvKeyNumber", Style, 1, Status, { dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Key Number ...', searchMode: 'containsignorecase', autoComplete: true });


    //var Premises = GetSelectedItemfromDropDown('dvPremises');
    //var LoginCompCode = $("#HCompcode").val();
    //var Status = $("#dvStatus").jqxComboBox('val');
    //var DelExfact = 0;// $("input[name='ExfacDelDate']:checked").val();
    //var FDate = $("#txtFromDate").val();
    //var TDate = $("#txtToDate").val();
    //var BuyerMerchant = 0;// $("input[name='BuyerMerchant']:checked").val();
    //var UserProfile = $("#HUserProfile").val();
    //var LoginUser = $("#HSoftUser").val();
    //var Brand = $("#dvBrand").jqxComboBox('val');



    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindKeyNumber",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
    //        , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
    //        , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId)
    //        , Brand: JSON.stringify(Brand), Style: JSON.stringify(Style)
    //    },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;
    //        $("#dvKeyNumber").jqxComboBox({
    //            selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId",
    //            width: 100, dropDownWidth: 200, height: 25, placeHolder: 'KeyNo ...', autoComplete: true
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindVendor(ObjectName, ids, IDVal) {
    var KeyNumbers = $("#HKeyNumbers").val();

    var Search = "";

    var source = {
        datatype: 'json',
        cache: true,
        datafields: [
            { name: 'DataValue' },
            { name: 'DataId' }
        ],
        data: {
            Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers)
        },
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
                type: "GET",
                url: URL + "/BindVendor",
                contentType: "application/json; charset=utf-8",
                data: {
                    Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers)

                },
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
        width: 120,
        height: 22,
        dropDownWidth: 250,
        source: dataAdapter,
        remoteAutoComplete: true,
        selectedIndex: 0,
        placeHolder: 'Vendor ...',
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

    $(ObjectName).jqxComboBox('selectItem', IDVal);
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
function GetKeyNOs(RepType) {
    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var LoginCompCode = $("#HCompcode").val();
    var Status = $("#dvStatus").jqxComboBox('val');
    var DelExfact = 0;//$("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var BuyerMerchant = 0//$("input[name='BuyerMerchant']:checked").val();
    var UserProfile = $("#HUserProfile").val();
    var LoginUser = $("#HSoftUser").val();
    var BuyerId = $("#dvBuyer").jqxComboBox('val');
    var Brand = "";
    if ($("#dvBrand").jqxComboBox('getSelectedItem') != null)
        Brand = $("#dvBrand").jqxComboBox('getSelectedItem').label;

    var Style = "";
    if ($("#dvStyle").jqxComboBox('getSelectedItem') != null)
        Style = $("#dvStyle").jqxComboBox('getSelectedItem').label;

    var KeyNumbers = $("#HKeyNumbers").val();
    // var Style = $("#HStyles").val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/GetKeyNumber",
        contentType: "application/json; charset=utf-8",
        data: {
            Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
            , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
            , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId)
            , Brand: JSON.stringify(Brand), Style: JSON.stringify(Style), Key_Number: JSON.stringify(KeyNumbers)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#HKeyNumbers").val(sou);

            if (RepType == 0 || RepType == 3) {
                BindVendor("#dvVendor", 0, 0);

                //   BindVendor(sou)

                BindProcess();
                BindSampleMerchant();
                BindProdMerchant();
            }

            if (RepType == 1 || RepType == 3) {
                BindReport(sou);
            }

            // BindVendor(sou);
            //  BindReport(sou);

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetKeyNOsByStyle() {

    var Style = $("#HStyles").val();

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
            //BindVendor(sou);
            BindReport(sou);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReport() {


    var FromDate = $('#txtFromDate').val();
    var ToDate = $('#txtToDate').val();
    var LoginCompCode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            LoginCompCode: JSON.stringify(LoginCompCode), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $('#MainDiv').html('');
            $('#Printarea').html('');
            $('#MainDiv').append(response.d);
            $('#Printarea').append(response.d);


            $('#Tblmain').DataTable({
                "scrollY": "400px",
                "scrollCollapse": true,
                "paging": false,
                "scrollX": false,
                "ordering": false
                //fixedColumns: {
                //    leftColumns: 3,
                //    rightColumns: 1
                //}
            });

            // $("#Printarea").append(response.d.replace('tblGD', ''));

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
function BindAccessory() {
    BindAccessoryApi("dvAccessory", { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Accessory ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindSize() {
    var AccessoryId = GetValue("dvAccessory");
    //var AccessoryId = $("#dvAccessory").jqxComboBox('val');
    BindAccSizeApi("dvSize", AccessoryId, { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Size ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindType() {
    var AccessoryId = GetValue("dvAccessory");
    //var AccessoryId = $("#dvAccessory").jqxComboBox('val');
    BindAccTypeApi("dvType", AccessoryId, { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Type ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindFabric(ObjectName, ids, IDVal) {
    BindFabricApi("dvFabric", { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Fabric ...', searchMode: 'containsignorecase', autoComplete: true });



    //var KeyNumbers = $("#HKeyNumbers").val();

    //var Search = "";

    //var source = {
    //    datatype: 'json',
    //    cache: true,
    //    datafields: [
    //        { name: 'DataValue' },
    //        { name: 'DataId' }
    //    ],
    //    data: {
    //        Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers)
    //    },
    //    url: URL + '/BindFabric'
    //};

    //// data adapter
    //var dataAdapter = new jQuery.jqx.dataAdapter(source, {
    //    loadServerData: function (serverdata, source, callback) {
    //        if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
    //            Search = jQuery(ObjectName).jqxComboBox('searchString');
    //        }

    //        $.ajax(
    //        {
    //            type: "GET",
    //            url: URL + "/BindFabric",
    //            contentType: "application/json; charset=utf-8",
    //            data: {
    //                Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers)

    //            },
    //            dataType: "json",
    //            async: false,
    //            success: function (response) {
    //                callback({
    //                    records: response.d
    //                });
    //            }
    //        });
    //    },
    //    formatData: function (data) {
    //        if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
    //            str = jQuery(ObjectName).jqxComboBox('searchString');
    //            return jQuery(ObjectName).jqxComboBox('searchString');
    //        }
    //    }
    //});

    //// comboBox
    //jQuery(ObjectName).jqxComboBox({
    //    width: 170,
    //    height: 22,
    //    dropDownWidth: 250,
    //    source: dataAdapter,
    //    remoteAutoComplete: true,
    //    selectedIndex: 0,
    //    placeHolder: 'Fabric ...',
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
    //dataAdapter.dataBind();

    //$(ObjectName).jqxComboBox('selectItem', IDVal);


}
function BindPrint(ObjectName, ids, IDVal) {
    BindPrintApi("dvPrint", { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Print ...', searchMode: 'containsignorecase', autoComplete: true });


    //var KeyNumbers = $("#HKeyNumbers").val();

    //var Search = "";

    //var source = {
    //    datatype: 'json',
    //    cache: true,
    //    datafields: [
    //        { name: 'DataValue' },
    //        { name: 'DataId' }
    //    ],
    //    data: {
    //        Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers)
    //    },
    //    url: URL + '/BindPrint'
    //};

    //// data adapter
    //var dataAdapter = new jQuery.jqx.dataAdapter(source, {
    //    loadServerData: function (serverdata, source, callback) {
    //        if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
    //            Search = jQuery(ObjectName).jqxComboBox('searchString');
    //        }

    //        $.ajax(
    //        {
    //            type: "GET",
    //            url: URL + "/BindPrint",
    //            contentType: "application/json; charset=utf-8",
    //            data: {
    //                Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers)

    //            },
    //            dataType: "json",
    //            async: false,
    //            success: function (response) {
    //                callback({
    //                    records: response.d
    //                });
    //            }
    //        });
    //    },
    //    formatData: function (data) {
    //        if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
    //            str = jQuery(ObjectName).jqxComboBox('searchString');
    //            return jQuery(ObjectName).jqxComboBox('searchString');
    //        }
    //    }
    //});

    //// comboBox
    //jQuery(ObjectName).jqxComboBox({
    //    width: 170,
    //    height: 22,
    //    dropDownWidth: 250,
    //    source: dataAdapter,
    //    remoteAutoComplete: true,
    //    selectedIndex: 0,
    //    placeHolder: 'Print ...',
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
    //dataAdapter.dataBind();

    //$(ObjectName).jqxComboBox('selectItem', IDVal);


}
function BindColour(ObjectName, ids, IDVal) {

    BindColourApi("dvColour", { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Colour ...', searchMode: 'containsignorecase', autoComplete: true });


    //var KeyNumbers = $("#HKeyNumbers").val();

    //var Search = "";

    //var source = {
    //    datatype: 'json',
    //    cache: true,
    //    datafields: [
    //        { name: 'DataValue' },
    //        { name: 'DataId' }
    //    ],
    //    data: {
    //        Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers)
    //    },
    //    url: URL + '/BindColour'
    //};

    //// data adapter
    //var dataAdapter = new jQuery.jqx.dataAdapter(source, {
    //    loadServerData: function (serverdata, source, callback) {
    //        if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
    //            Search = jQuery(ObjectName).jqxComboBox('searchString');
    //        }

    //        $.ajax(
    //        {
    //            type: "GET",
    //            url: URL + "/BindColour",
    //            contentType: "application/json; charset=utf-8",
    //            data: {
    //                Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers)

    //            },
    //            dataType: "json",
    //            async: false,
    //            success: function (response) {
    //                callback({
    //                    records: response.d
    //                });
    //            }
    //        });
    //    },
    //    formatData: function (data) {
    //        if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
    //            str = jQuery(ObjectName).jqxComboBox('searchString');
    //            return jQuery(ObjectName).jqxComboBox('searchString');
    //        }
    //    }
    //});

    //// comboBox
    //jQuery(ObjectName).jqxComboBox({
    //    width: 170,
    //    height: 22,
    //    dropDownWidth: 250,
    //    source: dataAdapter,
    //    remoteAutoComplete: true,
    //    selectedIndex: 0,
    //    placeHolder: 'Colour ...',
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
    //dataAdapter.dataBind();

    //$(ObjectName).jqxComboBox('selectItem', IDVal);


}
function BindQuality(ObjectName, ids, IDVal, Fabric) {
    var FabricId = $("#dvFabric").jqxComboBox('val');

    BindQualityApi("dvQuality", FabricId, { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Quality ...', searchMode: 'containsignorecase', autoComplete: true });


    //var KeyNumbers = $("#HKeyNumbers").val();

    //var Search = "";

    //var source = {
    //    datatype: 'json',
    //    cache: true,
    //    datafields: [
    //        { name: 'DataValue' },
    //        { name: 'DataId' }
    //    ],
    //    data: {
    //        Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers), Fabric: JSON.stringify(Fabric)
    //    },
    //    url: URL + '/BindQuality'
    //};

    //// data adapter
    //var dataAdapter = new jQuery.jqx.dataAdapter(source, {
    //    loadServerData: function (serverdata, source, callback) {
    //        if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
    //            Search = jQuery(ObjectName).jqxComboBox('searchString');
    //        }

    //        $.ajax(
    //        {
    //            type: "GET",
    //            url: URL + "/BindQuality",
    //            contentType: "application/json; charset=utf-8",
    //            data: {
    //                Search: JSON.stringify(Search), KeyNumbers: JSON.stringify(KeyNumbers), Fabric: JSON.stringify(Fabric)

    //            },
    //            dataType: "json",
    //            async: false,
    //            success: function (response) {
    //                callback({
    //                    records: response.d
    //                });
    //            }
    //        });
    //    },
    //    formatData: function (data) {
    //        if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
    //            str = jQuery(ObjectName).jqxComboBox('searchString');
    //            return jQuery(ObjectName).jqxComboBox('searchString');
    //        }
    //    }
    //});

    //// comboBox
    //jQuery(ObjectName).jqxComboBox({
    //    width: 170,
    //    height: 22,
    //    dropDownWidth: 250,
    //    source: dataAdapter,
    //    remoteAutoComplete: true,
    //    selectedIndex: 0,
    //    placeHolder: 'Quality ...',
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
    //dataAdapter.dataBind();

    //$(ObjectName).jqxComboBox('selectItem', IDVal);
}
function BindProcess() {

    BindProcessApi("dvProcess", { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Process ...', searchMode: 'containsignorecase', autoComplete: true });


    //var AllKeyNumbers = $("#HKeyNumbers").val();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindProcess",
    //    contentType: "application/json; charset=utf-8",
    //    data: { AllKeyNumbers: JSON.stringify(AllKeyNumbers) },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;
    //        $("#dvProcess").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Process ...', searchMode: 'containsignorecase', autoComplete: true });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindSampleMerchant() {
    BindUserApi("dvSamplingMerchant", 1, { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Sample Mer ...', searchMode: 'containsignorecase', autoComplete: true });



    //var AllKeyNumbers = $("#HKeyNumbers").val();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindSamplingMerchant",
    //    contentType: "application/json; charset=utf-8",
    //    data: { AllKeyNumbers: JSON.stringify(AllKeyNumbers) },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;
    //        $("#dvSamplingMerchant").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Sample Mer....', searchMode: 'containsignorecase', autoComplete: true });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindProdMerchant() {
    BindUserApi("dvProdMerchant", 2, { dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Prod Mer ...', searchMode: 'containsignorecase', autoComplete: true });


    //var AllKeyNumbers = $("#HKeyNumbers").val();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindProdMerchant",
    //    contentType: "application/json; charset=utf-8",
    //    data: { AllKeyNumbers: JSON.stringify(AllKeyNumbers) },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;
    //        $("#dvProdMerchant").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Prod. Mer....', searchMode: 'containsignorecase', autoComplete: true });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindPOCoordinator() {
    var MatType = $("#HMatType").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPoCoordiantor",
        contentType: "application/json; charset=utf-8",
        data: { MatType: JSON.stringify(MatType) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvPOCoordinator").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Po Coordinator....', searchMode: 'containsignorecase', autoComplete: true });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReqUserName() {
    var MatType = $("#HMatType").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReqUserName",
        contentType: "application/json; charset=utf-8",
        data: {
            MatType: JSON.stringify(MatType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvReqUserName").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'User Name....', searchMode: 'containsignorecase', autoComplete: true });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindChallanReport(Key_Number,FabricID,PrintID,COLOURID,QUALITYID) {

    
    $.ajax(
    {
        type: "GET",
        url: URL + "/ChallanDetail",
        contentType: "application/json; charset=utf-8",
        data: {
            Key_Number: JSON.stringify(Key_Number),
            FabricID: JSON.stringify(FabricID),
            PrintID: JSON.stringify(PrintID),
            COLOURID: JSON.stringify(COLOURID),
            QUALITYID: JSON.stringify(QUALITYID)
        },
        dataType: "json",
        success: function (response) {
            $('#DvChallanDetail').html('');

            var sou = response.d;
            $('#DvChallanDetail').append(sou);

            $("#DvChallanDetail").dialog({
                title: "Challan Detail",
                width: 1000,
                height: 500,
                resizable: false,
                modal: true,
                autoOpen: true,
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}