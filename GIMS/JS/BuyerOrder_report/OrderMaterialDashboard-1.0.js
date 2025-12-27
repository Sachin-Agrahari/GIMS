var URL = "OrderMaterialDashboard.aspx";
var URLCTRL = "http://localhost:50229/api/";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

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

    $("#DvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                var BuyerId = GetValue('DvBuyer');
                BindBrand(BuyerId);
                BindDivision();
                BindStyle();
                //BindApiMultiStyle("DvStyle", '', 0, BuyerId, 4, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style" });
                if ($('#ChkHideonAdvFilter').prop('checked') == false) {
                    if ($("#DvAdvanceFilter").is(":hidden"))
                        $("#DvAdvanceFilter").show(1000);
                }

                $('#BtnExecute').removeClass('btnNew');
                $('#BtnExecute').addClass('btnNewHighlighted');
            }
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
    //setTimeout(function () {
    //    BindGrid();
    //    $("#wait").css("display", "none");
    //}, 1000);

    $('#BtnApprovalHistory').click(function () {
        BindGrid();
    });

    $('#BtnExecute').click(function () {
        $(document).ajaxStart(function () {
            $("#wait").css("display", "block");
        });

        $(document).ajaxComplete(function () {
            $("#wait").css("display", "none");
        });

        BindGrid();
        $("#DvAdvanceFilter").hide(1000);

        $('#BtnExecute').removeClass('btnNewHighlighted');
        $('#BtnExecute').addClass('btnNew');
    });

    //$('#BtnPrint').click(function () {

    //    var ReportType = GetText('DvReportGroup');
    //    printpage('DvReportPrint', ReportType)

    //});

    $("#chkHistory").change(function () {
        if ($("#chkHistory").is(':checked'))
            $("#TxtApprovalDate").show();
        else
            $("#TxtApprovalDate").hide();

    });

    $("#ddlStatus").change(function () {
        BindGrid();
    });

    $('#BtnExport').click(function () {
        // var ReportType = "";//GetText('DvReportGroup');
        // ExportExcel('DvReportPrint', ReportType)
        BindReport();
    });

    $("#BtnBuyerWashProcess").click(function () {

        var URl = "/ExportOrder/Report/BuyerOrder_Report/Default.aspx?ChangeMasterPage=true&ReportGroup=BuyerWashProcess";

        window.open(URl, "popUpWindowSecBuyerWashProcess", "height=650,width=1300,left=10,top=10,,scrollbars=yes,menubar=no");

    });

    $('#BtnUpdate').click(function () {

        var DataType = $('#HDataType').val();


        if (DataType == 727) {

            var idDetails = jQuery("#GridOrderStatus").getDataIDs();

            var CntWashPremises = 0;
            var CntStartDate = 0;
            var CntEndDate = 0;

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];

                if ($('#ckb-' + CurrRow).is(":checked") == true) {

                    var WashPremises = GetSelectedItemfromDropDownSingle('DDLWashPremises-' + CurrRow)
                    var WashStartDate = $('#txtWashStartDate-' + CurrRow).val()
                    var WashEndDate = $('#txtWashEndDate-' + CurrRow).val()
                    if (WashPremises == "") {
                        CntWashPremises = 1;
                    }
                    if (WashStartDate == "") {
                        CntStartDate = 1;
                    }
                    if (WashEndDate == "") {
                        CntEndDate = 1;
                    }
                }
            }

            if (CntWashPremises == 1) {
                alert("Select Wash Premises");
                return;
            }

            if (CntStartDate == 1) {
                alert("Enter Washing StartDate");
                return;
            }
            if (WashEndDate == 1) {
                alert("Enter Washing EndDate");
                return;
            }


        }


        $.ajax({
            type: 'POST',
            url: URL + "/SaveRecord",
            data: "{GridJdata:" + JSON.stringify(GetGridDetailDataForSave()) + ",DataType:" + DataType + "}",

            enctype: 'multipart/form-data',
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                var Success = response.d;

                // if (parseInt(Success) > 0) {
                alert('Record Saved successfully ! ');
                BindGrid();
                // }

            }
        });
    })



});

async function OnLoadCallMethod(Compcode, ApiPort, DataType, admin) {
    URLCTRL = ApiPort;

    $('#HDataType').val(DataType);

    if (DataType == "701" || DataType == "727") {
        $('#BtnExport').show();
        $('#BtnBuyerWashProcess').hide();
        $("#ddlStatus").show();
    }
    else {
        $('#BtnExport').hide();
        $('#BtnBuyerWashProcess').hide();
        $("#ddlStatus").hide();
    }
    $('#TxtApprovalDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "0");

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "0");
    $('#TxtFromDate').val('01-Apr-2020');

    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "30");
    $('#TxtToDate').val('31-Mar-2021');


    var DataRepStatus = [
        { DataId: "3", DataValue: "All" },
        { DataId: "0", DataValue: "Un Shipped" },
        { DataId: "1", DataValue: "Cancelled" },
        { DataId: "2", DataValue: "Hold" },
    ];

    $("#DvStatus").jqxComboBox({ source: DataRepStatus, selectedIndex: 1, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Status..' });
    $("#DvStatus").jqxComboBox('val', 0);


    var DataSegment = [
        { DataId: "0", DataValue: "Accessories" },
        { DataId: "1", DataValue: "Home Furnishing" },
        { DataId: "2", DataValue: "Knitted" },
        { DataId: "3", DataValue: "Woven" },
    ];

    $("#DvSegment").jqxComboBox({ selectedIndex: 0, source: DataSegment, checkboxes: true, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Segment..' });
    $("#DvSegment").jqxComboBox('checkAll');



    var DataDelDate = [
        { DataId: "1", DataValue: "Ex-Factory" },
        { DataId: "2", DataValue: "Ex-Country" },
    ];
    $("#DvDelDateType").jqxComboBox({ selectedIndex: 1, source: DataDelDate, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Del.Date..' });

    await BindBuyer();
    await BindPremises(0);
    $("#HCompcode").val(Compcode);
    $("#DvBrand").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Brand..' });
    $("#DvDivision").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Division..' });
    $("#DvSMerchandiser").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Sample Merchant..' });
    $("#DvProdMerchandiser").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Prod.Merchant..' });
    await BindSampleMerchant();
    await BindProdMerchant();
    await BindSeason();
    //  BindApiMultiStyle("DvStyle", '', 0, 1, 4, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style" });
    $("#DvStyle").igCombo({ width: 150, height: 28, dataSource: null });
    $("#DvKey_Number").igCombo({ width: 150, height: 28, dataSource: null });

    if (DataType == 710 && admin == 1)
        $("#TrApprovalHistory").show();

    setTimeout(function () {
          BindGrid();
    }, 3000);
}


function ChangeCheckBOX(Name, id) {

    //var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;
    if (!$("#" + id).prop('checked'))
        $("." + Name).prop('checked', false);
    else
        $("." + Name).prop('checked', true);

    //if ($("#ckb-" + rowid).is(':checked') == true) {
    //    var count = $("input[name='SelectCheckbox']").length;
    //    for (var i = 1; i <= count; i++) {
    //        if (Name == ("ChkClass" + i))
    //            $("." + "ChkClass" + i).prop('disabled', false);
    //        else
    //            $("." + "ChkClass" + i).prop('disabled', true);
    //    }
    //}
    //else {
    //    var count = $("input[name='SelectCheckbox']").length;
    //    for (var i = 1; i <= count; i++) {
    //        $("." + Name).prop('checked', false);
    //    }
    //}


}



function BindVendor() {

    var DataType = $("#HDataType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindVendor",
            contentType: "application/json; charset=utf-8",
            data: { DataType: JSON.stringify(DataType) },
            dataType: "json",
            success: function (response) {
                var DataSource = response.d;
                var idDetails = jQuery("#GridOrderStatus").getDataIDs();


                $(".Vendor").igCombo({
                    dataSource: DataSource,
                    width: 150,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 300,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Please select Wash Type",
                    dropDownOrientation: "bottom",
                    // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },

                });

                $(document).delegate(".Vendor", "igcomboselectionchanged", function (evt, ui) {
                    var ctl = evt.currentTarget.id.toString().split("-");

                    ValiDateCellQty(ctl[1]);

                });

                $("#GridOrderStatus").jqGrid('showCol', ["Vendor"]);


                var idDetails = jQuery("#GridOrderStatus").getDataIDs();

                for (var j = 0; j < idDetails.length; j++) {
                    var RowNO = idDetails[j];
                    var Wash_ProcessID = $('#GridOrderStatus').jqGrid('getCell', RowNO, 'vendor');
                    $("#DDLvendor-" + RowNO).igCombo("value", Wash_ProcessID);
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindStyle() {

    var BuyerIds = GetMultipleValue('DvBuyer');

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: { BuyerIds: JSON.stringify(BuyerIds) },
            dataType: "json",
            success: function (response) {
                var sou = response.d;

                var Ctrl = 'DvStyle';
                $("#" + Ctrl).igCombo({
                    dataSource: sou,
                    width: 150,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 300,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Please select a Style",
                    dropDownOrientation: "bottom",
                    // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                    multiSelection: {
                        enabled: true,
                        showCheckboxes: true,
                    },

                });

                $(document).delegate("#DvStyle", "igcomboselectionchanged", function (evt, ui) {
                    BindKeyNumber()
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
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

function GetSelectedItemfromDropDownSingle(Dropdown) {
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataId;
            checkedText += items[index].data.DataValue.trim();
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;
}




function BindKeyNumber() {

    var StyleIds = GetSelectedItemfromDropDown('DvStyle');

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindKey",
            contentType: "application/json; charset=utf-8",
            data: { StyleIds: JSON.stringify(StyleIds) },
            dataType: "json",
            success: function (response) {
                var sou = response.d;

                var Ctrl = 'DvKey_Number';
                $("#" + Ctrl).igCombo({
                    dataSource: sou,
                    width: 150,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 300,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Please select a Key",
                    dropDownOrientation: "bottom",
                    // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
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

const BindBuyer = async () => {
    await BindPartyApi("DvBuyer", 1, { dropDownWidth: 300, checkboxes: true, dropDownHeight: 250, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
}

const BindBrand = async (BuyerId) => {
    //function BindBrand(BuyerId) {
    await BindBrandApi("DvBrand", BuyerId, { dropDownWidth: 200, width: 150, height: 25, placeHolder: 'Brand ...', searchMode: 'containsignorecase', autoComplete: true });
}

function BindPremises(Type) {
    var Compcode = $("#HCompcode").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPremises",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            success: function (response) {
                var DataSource = response.d;
                if (Type == 0)
                    $("#DvPremises").jqxComboBox({ selectedIndex: -1, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Premises..' });
                else {
                    var idDetails = jQuery("#GridOrderStatus").getDataIDs();
                    $(".WashPremises").igCombo({
                        dataSource: DataSource,
                        width: 150,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataId",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Please select Wash Premises",
                        dropDownOrientation: "bottom",
                        // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                        multiSelection: {
                            enabled: false,
                            showCheckboxes: false,
                        },

                    });

                    $(document).delegate(".WashPremises", "igcomboselectionchanged", function (evt, ui) {
                        var ctl = evt.currentTarget.id.toString().split("-");
                        ValiDateCellQty(ctl[1]);
                    });

                    $("#GridOrderStatus").jqGrid('showCol', ["WashPremises1"]);


                    var idDetails = jQuery("#GridOrderStatus").getDataIDs();

                    for (var j = 0; j < idDetails.length; j++) {
                        var RowNO = idDetails[j];
                        var WashPremises = $('#GridOrderStatus').jqGrid('getCell', RowNO, 'WashPremises');
                        $("#DDLWashPremises-" + RowNO).igCombo("value", WashPremises);
                    }
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindDivision() {
    var Buyers = GetMultipleValue('DvBuyer');

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDivision",
            contentType: "application/json; charset=utf-8",
            data: { Buyers: JSON.stringify(Buyers) },
            dataType: "json",
            success: function (response) {
                var DataSource = response.d;
                $("#DvDivision").jqxComboBox({ source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Division..' });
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
                var DataSource = response.d;
                $("#DvSeason").jqxComboBox({ source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Season..' });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

const BindSampleMerchant = async () => {
    //function BindSampleMerchant() {
    await BindUserApi("DvSMerchandiser", 1, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Sample Mer ...', searchMode: 'containsignorecase', autoComplete: true });
}

const BindProdMerchant = async () => {
    //function BindProdMerchant() {
    await BindUserApi("DvProdMerchandiser", 2, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Prod. Mer ...', searchMode: 'containsignorecase', autoComplete: true });
}

function BindReport() {


    var DataType = $("#HDataType").val();
    var ReportType = "0";// GetValue('DvReportType');
    var ReportGroup = "";// GetValue('DvReportGroup');
    var Premises = GetValue('DvPremises');
    var BuyerIds = GetMultipleValue('DvBuyer');
    var Buyers = GetMultipleText('DvBuyer');
    var Fromdate = $("#TxtFromDate").val();
    var ToDate = $("#TxtToDate").val();
    var Status = GetValue('DvStatus');
    var Segment = GetMultipleValue('DvSegment');
    var SegmentText = GetMultipleText('DvSegment');
    var Brand = GetValue('DvBrand');
    var Division = GetValue('DvDivision');
    var SMerchandiser = GetValue('DvSMerchandiser');
    var ProdMerchandiser = GetValue('DvProdMerchandiser');
    var GroupDate = "0";//GetValue('DvGroupDate');
    var DelDateType = GetValue('DvDelDateType');
    var Season = GetValue('DvSeason');
    var SampleMerchantName = GetText('DvSMerchandiser');
    var ProdMerchandiserName = GetText('DvProdMerchandiser');
    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);

    var StyleIds = GetSelectedItemfromDropDown('DvStyle');
    var Key_Numbers = GetSelectedItemfromDropDown('DvKey_Number');

    var txtKeyNo = $("#txtKeyNo").val();

    //if (SampleMerchantName == "" && Buyers == "" && txtKeyNo == "") {
    //    alert('Please Select Sample Merchant')
    //    return;
    //}

    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");

    var GroupWithData = [];
    $.each($("input[name='WithData']:checked"), function () {
        GroupWithData.push($(this).val());
    });

    var project = ((GetValue('DvStatus') == '2' || GetValue('DvStatus') == '7') ? 1 : 0);

    var WithData = GroupWithData.join(",");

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
        , "Status": (DataType == 701 ? $("#ddlStatus").find("option:selected").val() : Status)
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
        , "StyleIds": StyleIds
        , "Key_Numbers": Key_Numbers
        , "txtKeyNo": txtKeyNo
    }
    $("#DvReport").empty();
    $("#DvReportPrint").empty();
    var Status = (DataType == 701 ? $("#ddlStatus").find("option:selected").val() : Status)
    //  var URLnew = URLCTRL + "BuyerOrder_report/" + "BindOrderStatusReport";
    var URLnew = URL + "/BindReport";

    $.ajax(
        {
            type: "GET",
            url: URLnew,
            contentType: "application/json; charset=utf-8",
            data: { Status: JSON.stringify(Status), DataType: JSON.stringify(DataType) },
            dataType: "json",
            async: false,
            success: function (response) {
                $("#DvReportPrint").empty();
                // $("#DvReport").append(item.table1);

                $("#DvReportPrint").append(response.d);

                var ReportType = "";//GetText('DvReportGroup');
                ExportExcel('DvReportPrint', ReportType)
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindGrid() {

    var DataType = $("#HDataType").val();
    var ReportType = "0";// GetValue('DvReportType');
    var ReportGroup = "";// GetValue('DvReportGroup');
    var Premises = GetValue('DvPremises');
    var BuyerIds = GetMultipleValue('DvBuyer');
    var Buyers = GetMultipleText('DvBuyer');
    var Fromdate = $("#TxtFromDate").val();
    var ToDate = $("#TxtToDate").val();
    var Status = GetValue('DvStatus');
    var Segment = GetMultipleValue('DvSegment');
    var SegmentText = GetMultipleText('DvSegment');
    var Brand = GetValue('DvBrand');
    var Division = GetValue('DvDivision');
    var SMerchandiser = GetValue('DvSMerchandiser');
    var ProdMerchandiser = GetValue('DvProdMerchandiser');
    var GroupDate = "0";//GetValue('DvGroupDate');
    var DelDateType = GetValue('DvDelDateType');
    var Season = GetValue('DvSeason');
    var SampleMerchantName = GetText('DvSMerchandiser');
    var ProdMerchandiserName = GetText('DvProdMerchandiser');
    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);



    var StyleIds = GetSelectedItemfromDropDown('DvStyle');
    var Key_Numbers = GetSelectedItemfromDropDown('DvKey_Number');

    var txtKeyNo = $("#txtKeyNo").val();

    //if (SampleMerchantName == "" && Buyers == "" && txtKeyNo == "") {
    //    alert('Please Select Sample Merchant')
    //    return;
    //}

    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");

    var GroupWithData = [];
    $.each($("input[name='WithData']:checked"), function () {
        GroupWithData.push($(this).val());
    });

    var project = ((GetValue('DvStatus') == '2' || GetValue('DvStatus') == '7') ? 1 : 0);

    var WithData = GroupWithData.join(",");

    if (ReportGroup == "Buyer C" || ReportGroup == "Buyer (Style Count)" || ReportGroup == "Buyer (Style Count)  C")
        ReportGroup = "Buyer";

    if (DataType == 710)
        Fromdate = $("#TxtApprovalDate").val();
    var chkHistory = ($("#chkHistory").is(':checked') == true ? 1 : 0);

    var GDwidth = 1200;
    if (DataType == 758)
        GDwidth = 1050;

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
        , "Status": (DataType == 701 ? $("#ddlStatus").find("option:selected").val() : Status)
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
        , "StyleIds": StyleIds
        , "Key_Numbers": Key_Numbers
        , "txtKeyNo": txtKeyNo
        , "History": chkHistory
    }
    $("#DvReport").empty();
    $("#DvReportPrint").empty();

    var URLnew = URL + "/BindmainGrid";

    $('#GridOrderStatus').jqGrid('GridUnload')
    $("#GridOrderStatus").jqGrid({
        url: URLnew,
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { modal: JSON.stringify(GridJdata), DataType: JSON.stringify(DataType) },
        colNames: [' <input id = "CheckAll" type="checkbox" onclick="ReplicateCheck(event,this)" />', 'Premises', 'Buyer', 'Style#', 'Key#', 'PD Merchant', 'Prod Merchant', 'BO Qty', 'Accessory', 'Fabric', 'Print'
            , 'Size', 'Type', 'Colour', 'Quality', 'Process', 'Avg', 'Revised<br/>Avg.', 'Required<br/>Qty', 'Rate', 'P.Unit', 'Vendor', '', '', '', '', ''],
        colModel: [
            {
                name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false
                , edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }
                , formatter: checkboxFormatter, sortable: false, search: false
            },
            { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 60 },
            { name: 'ptymt', index: 'ptymt', align: 'left', width: 80, search: true },
            { name: 'Styleno', index: 'Styleno', align: 'left', width: 100, search: true },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 50, search: true },
            { name: 'MERCHANDISER', index: 'MERCHANDISER', align: 'left', width: 80, search: true },
            { name: 'prodMerchandiser', index: 'prodMerchandiser', align: 'left', width: 80, search: true },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 50, search: false, hidden: true },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: 100, hidden: true },
            { name: 'FABRIC', index: 'FABRIC', align: 'left', width: 150, hidden: true, search: false },
            { name: 'PrintName', index: 'PrintName', align: 'left', width: 100, hidden: true, search: false },
            { name: 'SIZEs', index: 'SIZEs', align: 'left', width: 60, search: false, hidden: true },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 60, search: false, hidden: true },
            { name: 'COLOUR', index: 'COLOUR', align: 'left', width: 100, search: false, hidden: true },
            { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 100, search: false, hidden: true },
            { name: 'Process', index: 'Process', align: 'left', width: 100, search: false, hidden: true },
            { name: 'R_Avg', index: 'R_Avg', align: 'right', width: 60, search: false },
            { name: 'rate_New', index: 'rate_New', align: 'right', width: 60, search: false, hidden: true },
            { name: 'ReqQty', index: 'ReqQty', align: 'right', width: 60, search: false },
            { name: 'Approx_Rate', index: 'Approx_Rate', align: 'left', width: 70, search: false, formatter: ApproxRate },
            { name: 'UNITS', index: 'UNITS', align: 'left', width: 60, search: false },
            { name: 'DDLVendor', index: 'DDLVendor', align: 'left', width: 150, search: false, formatter: DDLVendor, search: false, hidden: true },

            { name: 'Vendor', index: 'Vendor', align: 'left', width: 70, search: false, hidden: true },

            { name: 'RequestID', index: 'RequestID', align: 'left', width: 70, hidden: true },
            { name: 'MatType', index: 'MatType', align: 'left', width: 70, hidden: true },
            { name: 'Fab_Acc_ID', index: 'Fab_Acc_ID', align: 'left', width: 70, hidden: true },
            { name: 'FunRowId', index: 'FunRowId', align: 'left', width: 70, search: false, hidden: true, formatter: FunRowId },
        ],
        pager: '#GridOrderStatusPagging',
        viewrecords: true,
        height: 400,
        width: GDwidth,
        rowNum: 1000,
        sortorder: 'desc',
        multiSearch: true,
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        gridview: true,
        ignoreCase: true,
        footerrow: true,
        loadComplete: function () {

            $('.DDate').datepicker({
                dateFormat: 'dd-M-yy',
                minDate: 0,
            });//.datepicker("setDate", "0");
            // $('.DDate').val('');
            $('.WashDDate').datepicker({
                dateFormat: 'dd-M-yy'
            });

            if (DataType == 749 || DataType == 758 || DataType == 784) {
                // BindVendor();
                $("#GridOrderStatus").jqGrid('showCol', ["ACCESSORY", "SIZEs", "TYPE", "COLOUR"]);
            }
            if (DataType == 750 || DataType == 757 || DataType == 783) {
                // BindVendor();
                $("#GridOrderStatus").jqGrid('showCol', ["FABRIC", "PrintName", "COLOUR", "QUALITY"]);
            }

            if (DataType == 758 || DataType == 757) {
                // BindVendor();
                $("#GridOrderStatus").jqGrid('hideCol', ["Approx_Rate", "UNITS"]);
                $("#GridOrderStatus").jqGrid('showCol', ["OrderQty"]);
            }
            if (DataType == 784 || DataType == 783) {
                $("#GridOrderStatus").jqGrid('hideCol', ["MERCHANDISER", "prodMerchandiser", "Approx_Rate", "ReqQty", "UNITS", "N_CompCode"]);
                $("#GridOrderStatus").jqGrid('showCol', ["rate_New"]);
            }

            //if (DataType == 749) {
            //    BindVendor();
            //    //    BindPremises(1); 
            //}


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
        }
    });

    jQuery("#GridOrderStatus").jqGrid('filterToolbar', {
        autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn"
    });
    //   jQuery("#GridOrderStatus").jqGrid('setFrozenColumns');
    //$("#GridOrderStatus").jqGrid().freezeColumn(2);
}


function ReplicateCheck(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var idDetails = jQuery("#GridOrderStatus").jqGrid('getRowData');

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j].FunRowId;
        if (!$("#CheckAll").prop("checked"))
            $("#ckb-" + CurrRowId).prop("checked", false);
        else
            $("#ckb-" + CurrRowId).prop("checked", true);
    }
}

function ApprovalLink(cellvalue, options, rowObject) {

    var Matype = "A";
    var Key_number = rowObject.Key_number;
    var RetText = '';
    var DataType = $("#HDataType").val();
    if (DataType == 714 || DataType == 717 || DataType == 722 || DataType == 734 || DataType == 736)
        RetText = '<a id="lnkBreakup-' + options.rowId + '" onClick="OpenPopup(' + options.rowId + ')" ><u>Click Here</u></a> ';
    else
        RetText = '<a id="lnkBreakup-' + options.rowId + '" onClick="OpenPopup(' + options.rowId + ')" ><u>Approve</u></a> ';

    return RetText;
}

function OpenPopup(row) {

    var Key_number = $('#GridOrderStatus').jqGrid('getCell', row, 'Key_Number');
    var StyleID = $('#GridOrderStatus').jqGrid('getCell', row, 'StyleID');
    var Buyer_ID = $('#GridOrderStatus').jqGrid('getCell', row, 'Buyer_ID');

    var DataType = $("#HDataType").val();

    if (DataType == 709)
        Matype = "F";
    if (DataType == 710)
        Matype = "A";

    var PopUp = 0;
    if (DataType == 709 || DataType == 710)
        PopUp = 1;

    var URL = "";

    var height = 500;
    var width = "1300px";

    if (DataType == 735) {
        URL = "/ExportOrder/Entry/Main/Default.aspx?Key_Number=" + Key_number + "&FinId=1&ChangeMasterPage=true";
        height = 700;
    }

    if (DataType == 736) {
        URL = "/ExportOrder/UpDation/IEStyleSMVUpdation/StyleSMVPopup.aspx?Buyer=" + Buyer_ID + "&Style=" + StyleID + "&FinId=1";
        height = 500;
    }

    if (DataType == 709 || DataType == 710)
        URL = "/ExportOrder/Entry/Approval/BudPO_Approval.aspx?KeyNo=" + Key_number + "&MatType=" + Matype;

    if (DataType == 714) {
        URL = "/ExportOrder/Entry/Thread_Calculation/Default.aspx?ChangeMasterPage=true&KeyNo=" + Key_number + "&StyleID=" + StyleID;
        var height = 650;
        var width = "1300px";
    }

    if (DataType == 717) {
        URL = "/TNA/TnaGeneration/Tna_generation.aspx?ChangeMasterPage=true&KeyNo=" + Key_number + "&StyleID=" + StyleID;
        var height = 650;
        var width = "1100px";
    }

    if (DataType == 722) {
        URL = "/ShippedOrders/Report/Fab_Sum_Before_Cut/FabricComplete.aspx?Key_Number=" + Key_number;
        var height = 650;
        var width = "1100px";
    }

    if (DataType == 734) {
        URL = "/ExportOrder/Entry/OperationBreak/OperationBreak.aspx?ChangeMasterPage=true&KeyNo=" + Key_number + "&StyleID=" + StyleID;
        var height = 650;
        var width = "1250px";
    }

    if (PopUp == 0) {
        var $dialog = parent.$('<div></div>')
            .html('<iframe style="border: 0px; " src="' + URL + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                //show: 'blind',
                //hide: 'blind',
                height: height,
                width: width,
                title: ""
            });
        $dialog.dialog('open');
    }
    else {
        window.open(URL, "popUpWindow709", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    }

}

function GetGridDetailDataForSave() {

    var idDetails = jQuery("#GridOrderStatus").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    var DataType = $("#HDataType").val();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        //var Chk = $('#ckb-' + CurrRow + ':checked').val();
        if ($('#ckb-' + CurrRow).is(":checked") == true) {
            GridJdata[Arrindex] = {

                "Styleno": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'Styleno')
                , "Key_number": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'Key_Number')
                , "PoNumber": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'PoNumber')
                , "Qty": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'Qty')
                , "StatusNew": $('#DDLStatus-' + CurrRow).find("option:selected").val()
                , "ExFactory": $('#txtExFactory-' + CurrRow).val()
                , "ExCountry": $('#txtExCountry-' + CurrRow).val()
                , "NewQty": $('#txtQty-' + CurrRow).val()
                , "NewMode": $('#DDLNewMode-' + CurrRow).find("option:selected").val()
                , "NewProdPremises": $('#DDLProdPremises-' + CurrRow).find("option:selected").val()
                , "Remarks": $('#txtRemarks-' + CurrRow).val()
                , "EDP_NO": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'EDP_NO')
                , "Vendor": (DataType == "749" ? GetSelectedItemfromDropDownSingle('DDLVendor-' + CurrRow) : "")
                , "Approxstitches": $('#txtApproxstitches-' + CurrRow).val()
                , "StyleID": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'StyleID')
                , "RateType": $('#DDLRateType-' + CurrRow).find("option:selected").val()
                , "ApproxRate": $('#txtRate-' + CurrRow).val()
                , "ApproxRateDate": $('#txtApproxDate-' + CurrRow).val()
                , "WashPremises": (DataType == "727" ? GetSelectedItemfromDropDownSingle('DDLWashPremises-' + CurrRow) : "")
                , "WashStartDate": $('#txtWashStartDate-' + CurrRow).val()
                , "WashEndDate": $('#txtWashEndDate-' + CurrRow).val()
                , "RequestID": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'RequestID')
                , "Fab_Acc_ID": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'Fab_Acc_ID')

            }
            Arrindex += 1;
        }
    }

    return GridJdata;
}

function FunRowId(cellvalue, options, rowObject) {
    return options.rowId;
}

function checkboxFormatter(cellvalue, options, rowObject) {
    var DataType = $("#HDataType").val();
    if (DataType == 757 || DataType == 758) {
        var Fab_Acc_ID = rowObject.Fab_Acc_ID;
        var ClassName = "ChkClass" + Fab_Acc_ID;

        return '<input type="checkbox" id="ckb-' + options.rowId + '" class="' + ClassName
            + '" onChange="ChangeCheckBOX(\'' + ClassName + '\',\'ckb-' + options.rowId + '\')" style="margin-left: 2px;" name="SelectCheckbox" >';
    }
    else
        return '<input type="checkbox" id="ckb-' + options.rowId + '"  class="check" style="margin-left: 2px;" name="SelectCheckbox" >';
}

function ValiDateCellQty(index) {

    var DataType = $("#HDataType").val();

    var txtExFactory = $("#txtExFactory-" + index).val();
    var txtExCountry = $("#txtExCountry-" + index).val();
    var txtQty = $("#txtQty-" + index).val();
    var txtRemarks = $("#txtRemarks-" + index).val();
    var DDLNewMode = $("#DDLNewMode-" + index).find("option:selected").val();
    var DDLProdPremises = $("#DDLProdPremises-" + index).find("option:selected").val();
    var DDLStatus = $("#DDLStatus-" + index).find("option:selected").val();
    var Vendor = DataType == "701" ? GetSelectedItemfromDropDownSingle('DDLVendor-' + index) : "";

    var Approxstitches = $("#txtApproxstitches-" + index).val();
    var WashPremises = DataType == "727" ? GetSelectedItemfromDropDownSingle('DDLWashPremises-' + index) : "";
    var WashStartDate = $("#txtWashStartDate-" + index).val();
    var WashEndDate = $("#txtWashEndDate-" + index).val();

    if (txtExFactory != "" || txtExCountry != "" || txtQty != "" || txtRemarks != "" || DDLNewMode != ""
        || DDLProdPremises != "" || DDLStatus != "" || Vendor != "" || Approxstitches != ""
        || WashStartDate != "" || WashEndDate != "" || WashPremises != "")
        $('#ckb-' + index + '').attr('checked', true);
    else
        $('#ckb-' + index + '').attr('checked', false);

}

function txtExFactory(cellvalue, options, rowObject) {
    return '<input id="txtExFactory-' + options.rowId + '" class="DDate" onkeyup="ValiDateCellQty(' + options.rowId + ')" onchange="ExFactoryChange(' + options.rowId + ')" Style="width:70px;font-size:11px;"  type="text" /> '
}

function txtExCountry(cellvalue, options, rowObject) {
    return '<input id="txtExCountry-' + options.rowId + '" class="DDate" onkeyup="ValiDateCellQty(' + options.rowId + ')" onchange="ValiDateCellQty(' + options.rowId
        + ')" Style="width:70px;font-size:11px;"  type="text" /> '
}

function Approxstitches(cellvalue, options, rowObject) {
    return '<input id="txtApproxstitches-' + options.rowId + '" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="ValiDateCellQty(' + options.rowId + ')" onchange="ValiDateCellQty(' + options.rowId
        + ')" Style="width:70px;font-size:11px;"  type="text" /> '
}

function txtApproxDate(cellvalue, options, rowObject) {
    return '<input id="txtApproxDate-' + options.rowId + '" class="DDate" onkeyup="ValiDateCellQty(' + options.rowId + ')" value="' + rowObject.RateConfirm_date + '"  Style="width:62px;font-size:11px;"  type="text" /> '
}

function txtWashStartDate(cellvalue, options, rowObject) {
    return '<input id="txtWashStartDate-' + options.rowId + '" class="WashDDate" onChange="ValiDateCellQty(' + options.rowId
        + ')" Style="width:70px;font-size:11px;" value="' + rowObject.WashStartDate + '" type="text" /> '
}

function txtWashEndDate(cellvalue, options, rowObject) {
    return '<input id="txtWashEndDate-' + options.rowId + '" class="WashDDate" onChange="ValiDateCellQty(' + options.rowId
        + ')" Style="width:70px;font-size:11px;" value="' + rowObject.WashEndDate + '"  type="text" /> '
}



function ExFactoryChange(RowId) {
    ValiDateCellQty(RowId);

    var txtExFactory = $("#txtExFactory-" + RowId).val();
    var end_date = new Date(txtExFactory);

    end_date.setDate(end_date.getDate() + 7);
    //alert(end_date);

    $("#txtExCountry-" + RowId).val(("0" + end_date.getDate()).slice(-2) + '-' + GetDate(end_date.getMonth()) + end_date.getFullYear());

    //$("#txtExCountry-" + RowId).datepicker({
    //    dateFormat: 'dd-M-yy'
    //});

    //$("#txtExCountry-" + RowId).datepicker("setDate", new Date(end_date));

    //var txtExCountry = $("#txtExCountry-" + RowId).val();

}

function GetDate(str) {

    var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']

    return months[str];
}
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

function txtQty(cellvalue, options, rowObject) {
    return '<input id="txtQty-' + options.rowId + '" onkeyup="ValiDateCellQty(' + options.rowId + ')" Style="text-align:right;width:40px;font-size:11px;" "type="text" /> '
}

function txtRemarks(cellvalue, options, rowObject) {
    return '<input id="txtRemarks-' + options.rowId + '" onkeyup="ValiDateCellQty(' + options.rowId + ')" Style="text-align:left;width:100px;font-size:11px;" type="text" /> '
}

function DDLNewMode(cellvalue, options, rowObject) {
    var str = '<select  id="DDLNewMode-' + options.rowId + '" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
    str += '<option value="" ></option>';
    str += '<option value="Air" >Air</option>';
    str += '<option value="Sea" >Sea</option>';
    str += '</select>';
    return str;
}

function DDLNewProdPremises(cellvalue, options, rowObject) {
    var str = '<select  id="DDLProdPremises-' + options.rowId + '" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
    str += '<option value="" ></option>';
    str += '<option value="208">208 </option>';
    str += '<option value="479">479 </option>';
    str += '<option value="506">506 </option>';
    str += '<option value="B-34">B-34 </option>';
    str += '<option value="H.F. DIV-198">H.F. DIV-198 </option>';
    str += '<option value="H.F. DIV-GARMENTS">H.F. DIV-GARMENTS </option>';
    str += '<option value="MANESAR 2/5">MANESAR 2/5 </option>';
    str += '<option value="MANESAR 25/4">MANESAR 25/4 </option>';
    str += '<option value="MANESAR 29/6">MANESAR 29/6 </option>';
    str += '<option value="MANESAR 30/6">MANESAR 30/6 </option>';
    str += '<option value="MANESAR 76-77A">MANESAR 76-77A </option>';
    str += '<option value="RC-17/22">RC-17/22 </option>';
    str += '<option value="RC-411">RC-411 </option>';
    str += '<option value="RC-479">RC-479 </option>';
    str += '<option value="UNIT-192">UNIT-192 </option>';
    str += '<option value="UNIT-193">UNIT-193 </option>';
    str += '<option value="UNIT-215">UNIT-215 </option>';
    str += '<option value="UNIT-225">UNIT-225 </option>';
    str += '<option value="UNIT-236">UNIT-236 </option>';
    str += '<option value="UNIT-239">UNIT-239 </option>';
    str += '<option value="UNIT-389">UNIT-389 </option>';
    str += '<option value="UNIT-72">UNIT-72 </option>';
    str += '</select>';
    return str;
}

function DDLRateType(cellvalue, options, rowObject) {

    var str = '<select  id="DDLRateType-' + options.rowId + '" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
    str += '<option value="1"  >Approx</option>';
    str += '<option value="0" >Confirm</option>';
    str += '</select>';
    return str;
}


function ApproxRate(cellvalue, options, rowObject) {
    return '<input id="txtRate-' + options.rowId + '" onclick="OpenRateURL(' + options.rowId + ')" onkeypress="return restrictInput(this, event, integerOnly);" value="' + rowObject.rate + '" onkeyup="ValiDateCellQty(' + options.rowId + ')" onchange="ValiDateCellQty(' + options.rowId
        + ')" Style="width:60px;font-size:11px;text-align:right;"  type="text" /> '
}


function DDLNewStatus(cellvalue, options, rowObject) {

    var str = '<select  id="DDLStatus-' + options.rowId + '" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
    str += '<option value="" ></option>';
    //if (rowObject.Status1 == "Un Shipped")
    //    str += '<option value="Un Shipped" selected=selected >Un Shipped</option>';
    //else
    str += '<option value="Un Shipped" >Un Shipped</option>';
    //if (rowObject.Status1 == "Hold")
    //    str += '<option value="Hold" selected=selected  >Hold</option>';
    //else
    str += '<option value="Hold" >Hold</option>';
    //if (rowObject.Status1 == "Cancelled")
    //    str += '<option value="Cancelled" selected=selected  >Cancelled</option>';
    //else
    str += '<option value="Cancelled" >Cancelled</option>';
    str += '</select>';
    return str;
}

function DDLVendor(cellvalue, options, rowObject) {

    var str = '<select  id="DDLVendor-' + options.rowId + '" class="Vendor" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
    str += '<option value="" ></option>';
    str += '</select>';
    return str;
}

function DDLWashPremises(cellvalue, options, rowObject) {

    var str = '<select  id="DDLWashPremises-' + options.rowId + '" class="WashPremises" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
    str += '<option value="" ></option>';
    str += '</select>';
    return str;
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

function OpenRateURL(CurrRow) {

    var RequestID = $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'RequestID');
    var MatType = $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'MatType');

    URL = " /UploadDocument/UploadRateDoc.aspx?RequestId=" + RequestID + "&MatType=" + MatType;

    var $dialog = parent.$('<div></div>')
        .html('<iframe style="border: 0px; " src="' + URL + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            //show: 'blind',
            //hide: 'blind',
            height: 500,
            width: 1000,
            title: ""
        });
    $dialog.dialog('open');
}

function PrinCrystalReport() {

    var ReportType = "0";// GetValue('DvReportType');
    var ReportGroup = "";// GetValue('DvReportGroup');
    var Premises = GetValue('DvPremises');
    var BuyerIds = GetMultipleValue('DvBuyer');
    var Buyers = GetMultipleText('DvBuyer');
    var Fromdate = $("#TxtFromDate").val();
    var ToDate = $("#TxtToDate").val();
    var Status = GetValue('DvStatus');
    var Segment = GetMultipleValue('DvSegment');
    var SegmentText = GetMultipleText('DvSegment');
    var Brand = GetValue('DvBrand');
    var Division = GetValue('DvDivision');
    var SMerchandiser = GetValue('DvSMerchandiser');
    var ProdMerchandiser = GetValue('DvProdMerchandiser');
    var GroupDate = "0";// GetValue('DvGroupDate');
    var DelDateType = GetValue('DvDelDateType');
    var Season = GetValue('DvSeason');
    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");
    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);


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


    var KeyNo = "";
    var URl = "";

    if (Status == "1")
        WithData = "1";

    URl = "/Reports/PrintReport.aspx?ReportType=" + ReportType + "&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
    URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + SegmentText + "";
    URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "&GroupDate=" + GroupDate + "";
    URl += "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "&DelDateType=" + DelDateType + "&Season=" + Season + "&QC_Qty=" + ChkQC_Qty + "";
    // var URl = "/Reports/PrintReport.aspx?KeyNo=" + KeyNo + "&ReportName=BOReport";
    window.open(URl, "popUpWindow" + ReportType, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    if (Status != "1" & ReportType != "1") {
        URl = "/Reports/PrintReport.aspx?ReportType=2&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
        URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + SegmentText + "";
        URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "&GroupDate=" + GroupDate + "";
        URl += "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "&DelDateType=" + DelDateType + "&Season=" + Season + "&QC_Qty=" + ChkQC_Qty + "";
        window.open(URl, "popUpWindowSec" + ReportType, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    }

    return false;

}