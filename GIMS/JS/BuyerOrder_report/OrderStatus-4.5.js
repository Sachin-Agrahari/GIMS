var URL = "OrderStatus.aspx";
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

        //if (DataType == 770) {
        //    var idDetails = jQuery("#GridOrderStatus").getDataIDs();

        //    var CntWashPremises = 0;
        //    var CntStartDate = 0;
        //    var CntEndDate = 0;

        //    for (var j = 0; j < idDetails.length; j++) {
        //        var CurrRow = idDetails[j];

        //        if ($('#ckb-' + CurrRow).is(":checked") == true) {

        //            var TASrno = $('#GridOrderStatus').jqGrid('getCell', row, 'TASrno');                   
        //        }
        //    }
        //}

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

function OnLoadCallMethod(Compcode, ApiPort, DataType, admin, Buyer) {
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

    BindBuyer();
    BindPremises(0);
    $("#HCompcode").val(Compcode);
    $("#DvBrand").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Brand..' });
    $("#DvDivision").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Division..' });
    $("#DvSMerchandiser").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Sample Merchant..' });
    $("#DvProdMerchandiser").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Prod.Merchant..' });
    BindSampleMerchant();
    BindProdMerchant();
    BindSeason();
    //  BindApiMultiStyle("DvStyle", '', 0, 1, 4, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style" });
    $("#DvStyle").igCombo({ width: 150, height: 28, dataSource: null });
    $("#DvKey_Number").igCombo({ width: 150, height: 28, dataSource: null });

    if (DataType == 710 && admin == 1)
        $("#TrApprovalHistory").show();

    setTimeout(function () {
        BindGrid(Buyer);
    }, 2000);
}

function BindWashProcess() {

    var DataType = $("#HDataType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindWashProcess",
            contentType: "application/json; charset=utf-8",
            data: { DataType: JSON.stringify(DataType) },
            dataType: "json",
            success: function (response) {
                var DataSource = response.d;
                var idDetails = jQuery("#GridOrderStatus").getDataIDs();


                $(".WashProcess").igCombo({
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

                $(document).delegate(".WashProcess", "igcomboselectionchanged", function (evt, ui) {
                    var ctl = evt.currentTarget.id.toString().split("-");

                    ValiDateCellQty(ctl[1]);

                });

                $("#GridOrderStatus").jqGrid('showCol', ["WashProcess"]);


                var idDetails = jQuery("#GridOrderStatus").getDataIDs();

                for (var j = 0; j < idDetails.length; j++) {
                    var RowNO = idDetails[j];
                    var Wash_ProcessID = $('#GridOrderStatus').jqGrid('getCell', RowNO, 'Wash_ProcessID');
                    $("#DDLWashProcess-" + RowNO).igCombo("value", Wash_ProcessID);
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

function BindBuyer() {
    BindPartyApi("DvBuyer", 1, { dropDownWidth: 300, checkboxes: true, dropDownHeight: 250, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
}

function BindBrand(BuyerId) {
    BindBrandApi("DvBrand", BuyerId, { dropDownWidth: 200, width: 150, height: 25, placeHolder: 'Brand ...', searchMode: 'containsignorecase', autoComplete: true });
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

function BindSampleMerchant() {
    BindUserApi("DvSMerchandiser", 1, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Sample Mer ...', searchMode: 'containsignorecase', autoComplete: true });
}

function BindProdMerchant() {
    BindUserApi("DvProdMerchandiser", 2, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Prod. Mer ...', searchMode: 'containsignorecase', autoComplete: true });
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

    //var URLnew = URL + "/BindReport";
    //$.ajax({
    //    type: "GET",
    //    url: URLnew,
    //    data: { modal: JSON.stringify(GridJdata), DataType: JSON.stringify(DataType) },
    //    success: function (data) {

    //        $("#DvReportPrint").empty();
    //        // $("#DvReport").append(item.table1);

    //        $("#DvReportPrint").append(data.d);

    //        var ReportType = "";//GetText('DvReportGroup');
    //        ExportExcel('DvReportPrint', ReportType)

    //       // $.each(data, function (key, item) {
    //            //   $("#DvReport").empty();
    //            $("#DvReportPrint").empty();
    //            // $("#DvReport").append(item.table1);

    //            $("#DvReportPrint").append(item.table1.replace('personDataTable', 'personDataTable2'));

    //            var ReportType = "";//GetText('DvReportGroup');
    //            ExportExcel('DvReportPrint', ReportType)

    //            //var table = $('#personDataTable').DataTable({
    //            //    "scrollY": "450px",
    //            //    "scrollX": "1000px",
    //            //    "scrollCollapse": true,
    //            //    "paging": false,
    //            //    "bFilter": false,
    //            //    "bInfo": false,
    //            //    "ordering": false,
    //            //    //"footerCallback": function (row, data, start, end, display) {
    //            //    //    var api = this.api(), data;

    //            //    //    var i = 3, j = 0, TCol = 0;
    //            //    //    if (ReportGroup == "BuyerBrand")
    //            //    //        i = 4;

    //            //    //    for (i ; i <= data[0].length; i++) {
    //            //    //        TCol = 0;
    //            //    //        for (j = 1; j < data.length; j++) {
    //            //    //            TCol += parseInt($("#ah-" + j + "-" + i).text());
    //            //    //        }
    //            //    //        $(api.column((i - 1)).footer()).html(TCol);
    //            //    //    }
    //            //    //}
    //            //});

    //            //if (ReportType == 0) {
    //            //    if (ReportGroup == "BuyerBrand") {
    //            //        Merge(2, 'personDataTable');
    //            //    }
    //            //    Merge(1, 'personDataTable');

    //            //    if (ReportGroup == "BuyerBrand") {
    //            //        Merge(2, 'personDataTable2');
    //            //    }
    //            //    Merge(1, 'personDataTable2');
    //            //}



    //        //})

    //    }
    //});
}

function BindGrid(Buyer) {

    var DataType = $("#HDataType").val();
    var ReportType = "0";// GetValue('DvReportType');
    var ReportGroup = "";// GetValue('DvReportGroup');
    var Premises = GetValue('DvPremises');
    var BuyerIds = GetMultipleValue('DvBuyer');
    if (Buyer != "0")
        BuyerIds = Buyer;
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
    if (DataType == 722)
        GDwidth = 600;

    if (DataType == 756)
        GDwidth = 1100;
    GDwidth = '100%'

     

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
        colNames: ['', 'Buyer', 'Style#', 'Key#', 'PD Merchant', 'PO Number', 'Qty', 'Ship Qty', 'Description', 'FOB', 'Currency', 'Mode', 'Country',
            'Store', 'Season', 'Seagment', 'Status', 'PCD', 'Ex-Factory', 'Ex-Country', 'Wash Process', 'Prod. Premises', 'Status New', 'New Ex-Factory', 'New Ex-Country',
            'TBD Rate', '', 'Rate Confirm<br/>Expected Date ',
            'Approx stitches', 'Wash Process', 'Wash Premises', 'Wash Start', 'Wash End', 'Qty New', 'Mode New',
            'Prod. Premises New', 'Remarks', 'Fabric', 'Print', 'Colour', 'Quality', '', '', '', 'Diff Amount', 'Accessory', 'Rate','Reviese_Rate', '', '', '', '', '', '', '', ''],
        colModel: [
            {
                name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false
                , edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }
                , formatter: checkboxFormatter, sortable: false, search: false
            },
            { name: 'ptymt', index: 'ptymt', align: 'left', width: 80, search: false },
            { name: 'Styleno', index: 'Styleno', align: 'left', width: 100, search: true },
            { name: 'Key_number', index: 'Key_number', align: 'left', width: 50, search: false },
            { name: 'MERCHANDISER', index: 'MERCHANDISER', align: 'left', width: 100 },
            { name: 'PoNumber', index: 'PoNumber', align: 'left', width: 60, search: true },
            { name: 'Qty', index: 'Qty', align: 'right', width: 40, search: false },
            { name: 'Ship_Qty', index: 'Ship_Qty', align: 'right', width: 40, search: false },
            { name: 'Description', index: 'Description', align: 'left', width: 70, search: false },
            { name: 'EDP_WISE_RATE', index: 'EDP_WISE_RATE', align: 'left', width: 30, search: false, hidden: true },
            { name: 'Currency_Type', index: 'Currency_Type', align: 'left', width: 50, search: false, hidden: true },

            { name: 'First_mode', index: 'First_mode', align: 'left', width: 40, search: false },
            { name: 'Country', index: 'Country', align: 'left', width: 50, search: false },
            { name: 'Store', index: 'Store', align: 'left', width: 50, hidden: true },

            { name: 'Season', index: 'Season', align: 'left', width: 70, search: false },
            { name: 'Segments', index: 'Segments', align: 'left', width: 70, search: false },
            { name: 'Status', index: 'Status', align: 'left', width: 60, search: false },
            { name: 'PCD', index: 'PCD', align: 'left', width: 70, search: false, hidden: true },
            { name: 'FIRST_DELIVERY_DATE', index: 'FIRST_DELIVERY_DATE', align: 'left', width: 70, search: false },
            { name: 'SECOND_DELIVERY_DATE', index: 'SECOND_DELIVERY_DATE', align: 'left', width: 70, search: false },
            { name: 'WashName', index: 'WashName', align: 'left', width: 70, search: false, hidden: true },
            { name: 'PREMISES', index: 'PREMISES', align: 'left', width: 70, search: false },

            { name: 'StatusNew', index: 'StatusNew', align: 'left', width: 70, search: false, formatter: DDLNewStatus, hidden: true },
            { name: 'ExFactory', index: 'ExFactory', align: 'left', width: 70, search: false, formatter: txtExFactory, hidden: true },
            { name: 'ExCountry', index: 'ExCountry', align: 'left', width: 70, search: false, formatter: txtExCountry, hidden: true },

            { name: 'Approx_Rate', index: 'Approx_Rate', align: 'left', width: 70, search: false, formatter: ApproxRate, hidden: true },

            { name: 'RateType', index: 'RateType', align: 'left', width: 70, search: false, formatter: DDLRateType, hidden: true },
            { name: 'ApproxDate', index: 'ApproxDate', align: 'left', width: 80, search: false, formatter: txtApproxDate, hidden: true },

            { name: 'Approxstitches', index: 'Approxstitches', align: 'left', width: 100, search: false, formatter: Approxstitches, hidden: true },
            { name: 'WashProcess', index: 'WashProcess', align: 'left', width: 150, search: false, formatter: DDLWashProcess, hidden: true, search: false },
            { name: 'WashPremises1', index: 'WashPremises', align: 'left', width: 150, search: false, formatter: DDLWashPremises, hidden: true, search: false },

            { name: 'WashStartDate', index: 'WashStartDate', align: 'left', width: 70, search: false, formatter: txtWashStartDate, search: false, hidden: true },
            { name: 'WashEndDate', index: 'WashEndDate', align: 'left', width: 70, search: false, formatter: txtWashEndDate, search: false, hidden: true },

            { name: 'NewQty', index: 'NewQty', align: 'left', width: 50, formatter: txtQty, hidden: true },
            { name: 'NewMode', index: 'NewMode', align: 'left', width: 70, formatter: DDLNewMode, hidden: true },
            { name: 'NewProdPremises', index: 'NewProdPremises', align: 'left', width: 70, formatter: DDLNewProdPremises, hidden: true },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 100, formatter: txtRemarks, hidden: true },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 70, hidden: true },
            { name: 'Print', index: 'Print', align: 'left', width: 70, hidden: true },
            { name: 'Colour', index: 'Colour', align: 'left', width: 70, hidden: true },
            { name: 'Quality', index: 'Quality', align: 'left', width: 70, hidden: true },

            { name: 'Status1', index: 'Status1', align: 'left', width: 70, hidden: true },
            { name: 'EDP_NO', index: 'EDP_NO', align: 'left', width: 70, hidden: true },
            { name: 'StyleID', index: 'StyleID', align: 'left', width: 70, hidden: true },
            { name: 'DiffValue', index: 'DiffValue', align: 'right', width: 70, search: false, hidden: true },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: 70, hidden: true },
            { name: 'Rate', index: 'Rate', align: 'right', width: 70, search: false, hidden: true },
            { name: 'Reviese_Rate', index: 'Reviese_Rate', align: 'right', width: 70, search: false, hidden: true },
            { name: 'ApprovalLink', index: 'ApprovalLink', align: 'left', width: 70, formatter: ApprovalLink, hidden: true, search: false },
            { name: 'Wash_ProcessID', index: 'Wash_ProcessID', align: 'left', width: 70, hidden: true },
            { name: 'WashPremises', index: 'WashPremises', align: 'left', width: 70, hidden: true },
            { name: 'Buyer_ID', index: 'Buyer_ID', align: 'left', width: 70, hidden: true },
            { name: 'RateConfirm_date', index: 'RateConfirm_date', align: 'left', width: 70, hidden: true },
            { name: 'Avg_Rate', index: 'Avg_Rate', align: 'left', width: 70, hidden: true },
            { name: 'Compcode', index: 'Compcode', align: 'left', width: 70, hidden: true },
            { name: 'TASrno', index: 'TASrno', align: 'left', width: 70, hidden: true },
           
        ],
        pager: '#GridOrderStatusPagging',
        viewrecords: true,
        height: 400,
        width: '1200px',
        rowNum: 1000,
        sortorder: 'desc',
        multiSearch: true,
        //shrinkToFit: false,
        autowidth: false,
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

            var $grid = $("#GridOrderStatus");
            var colSum = $grid.jqGrid('getCol', 'Qty', false, 'sum');
            $grid.jqGrid('footerData', 'set', { 'Qty': colSum });

            $("#GridOrderStatus").jqGrid('hideCol', ["Ship_Qty"]);

            if (DataType == 735)
                $("#GridOrderStatus").jqGrid('showCol', ["ExFactory", "ExCountry", "Ship_Qty"]);

            if (DataType == 701) {
                BindWashProcess();
                //    BindPremises(1);
                $("#GridOrderStatus").jqGrid('hideCol', ["PoNumber", "First_mode", "Country", "Status"]);
            }

            if (DataType == 722) {
                $("#GridOrderStatus").jqGrid('hideCol', ["PoNumber", "First_mode", "Country", "Description", "Status", "FIRST_DELIVERY_DATE", "SECOND_DELIVERY_DATE", "PREMISES"]);
            }
            if (DataType == 727) {
                // BindWashProcess();
                BindPremises(1);
                $("#GridOrderStatus").jqGrid('hideCol', ["PoNumber", "First_mode", "Country", "Status", "Season"]);
                $("#GridOrderStatus").jqGrid('showCol', ["WashName", "WashStartDate", "WashEndDate", "PCD"]);

            }

            if (DataType == 709 || DataType == 710 || DataType == 714 || DataType == 756 || DataType == 759) {
                $("#GridOrderStatus").jqGrid('hideCol', ["PoNumber", "Country"]);
            }

            if (DataType == 709 || DataType == 710) {
                $("#GridOrderStatus").jqGrid('showCol', ["DiffValue"]);
            }

            if (DataType == 702)
                $("#GridOrderStatus").jqGrid('showCol', ["Approxstitches"]);

            if (DataType == 703) {
                $("#GridOrderStatus").jqGrid('showCol', ["EDP_WISE_RATE", "Currency_Type", "RateType", "Approx_Rate", "ApproxDate"]);
                $("#GridOrderStatus").jqGrid('hideCol', ["PoNumber", "Status"]);
            }

            if (DataType == 700 || DataType == 709 || DataType == 710 || DataType == 714 || DataType == 717 || DataType == 722 || DataType == 734
                || DataType == 736 || DataType == 759 || DataType == 774 || DataType == 775) {
                $("#GridOrderStatus").jqGrid('showCol', ["ApprovalLink"]);
                $("#GridOrderStatus").jqGrid('hideCol', ["Check_Box"]);
                $("#BtnUpdate").hide();
            }
            if (DataType == 770 ) {
                $("#GridOrderStatus").jqGrid('showCol', ["ACCESSORY", "Rate", "Reviese_Rate"]);
                $("#GridOrderStatus").jqGrid('hideCol', ["PoNumber", "First_mode", "Country","Season"]);
                $("#BtnUpdate").val("Approve");
            }

            if (DataType == 756) {
                $("#GridOrderStatus").jqGrid('showCol', ["ApprovalLink"]);
                $("#BtnUpdate").val("Mark Download");
            }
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

function ApprovalLink(cellvalue, options, rowObject) {

    var Matype = "A";
    var Key_number = rowObject.Key_number;
    var RetText = '';
    var DataType = $("#HDataType").val();
    if (DataType == 714 || DataType == 717 || DataType == 722 || DataType == 734 || DataType == 736 || DataType == 759 || DataType == 774 || DataType == 775)
        RetText = '<a id="lnkBreakup-' + options.rowId + '" onClick="OpenPopup(' + options.rowId + ')" ><u>Click Here</u></a> ';
    else if (DataType == 756)
        RetText = '<a id="lnkBreakup-' + options.rowId + '" onClick="OpenPopup(' + options.rowId + ')" ><u>Download</u></a> ';
    else
        RetText = '<a id="lnkBreakup-' + options.rowId + '" onClick="OpenPopup(' + options.rowId + ')" ><u>Approve</u></a> ';

    return RetText;
}

function OpenPopup(row) {

    var Key_number = $('#GridOrderStatus').jqGrid('getCell', row, 'Key_number');
    var StyleID = $('#GridOrderStatus').jqGrid('getCell', row, 'StyleID');
    var Buyer_ID = $('#GridOrderStatus').jqGrid('getCell', row, 'Buyer_ID');

    var Compcode = $('#GridOrderStatus').jqGrid('getCell', row, 'Compcode');
    var TASrno = $('#GridOrderStatus').jqGrid('getCell', row, 'TASrno');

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
        URL = "/ExportOrder/Entry/Main/Default.aspx?key_Number=" + Key_number + "&FinId=1&ChangeMasterPage=true";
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

    if (DataType == 756) {
        URL = "/Reports/ReportGetData.aspx?ReportName=OBSewing&CompCode=" + Compcode + "&TASrno=" + TASrno;
        var height = 650;
        var width = "1050px";
    }
    if (DataType == 759) {
        URL = "/ExportOrder/Entry/Order_Breakup/Order_ClosingEntry.aspx?KeyNo=" + Key_number + "&BuyerId=" + Buyer_ID + "&StyleId=" + StyleID +"&StyleType=&Del_term=FOB&ShortShip=1";
        var height = 600;
        var width = "1200px";
    }

    if (DataType == 774) {
     //   URL = "/BOM/MaterialConsumptionApprovals?KEY_NUMBER=" + Key_number + "";
        URL = "/BOM/MaterialConsumptionApproval?KEY_NUMBER=" + Key_number + "&type=F";
        var height = 650;
        var width = "1320px";
    }

    if (DataType == 775) {
        //   URL = "/BOM/MaterialConsumptionApprovals?KEY_NUMBER=" + Key_number + "";
        URL = "/BOM/MaterialConsumptionApproval?KEY_NUMBER=" + Key_number + "&type=M";
        var height = 650;
        var width = "1320px";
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
                , "Key_number": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'Key_number')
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
                , "WashProcess": (DataType == "701" ? GetSelectedItemfromDropDownSingle('DDLWashProcess-' + CurrRow) : "")
                , "Approxstitches": $('#txtApproxstitches-' + CurrRow).val()
                , "StyleID": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'StyleID')
                , "RateType": $('#DDLRateType-' + CurrRow).find("option:selected").val()
                , "ApproxRate": $('#txtApproxRate-' + CurrRow).val()
                , "ApproxRateDate": $('#txtApproxDate-' + CurrRow).val()
                , "WashPremises": (DataType == "727" ? GetSelectedItemfromDropDownSingle('DDLWashPremises-' + CurrRow) : "")
                , "WashStartDate": $('#txtWashStartDate-' + CurrRow).val()
                , "WashEndDate": $('#txtWashEndDate-' + CurrRow).val()
                , "TASrno": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'TASrno')
            }
            Arrindex += 1;
        }
    }

    return GridJdata;
}

function checkboxFormatter(cellvalue, options, rowObject) {


    return '<input type="checkbox" id="ckb-' + options.rowId + '"  class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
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
    var WashProcess = DataType == "701" ? GetSelectedItemfromDropDownSingle('DDLWashProcess-' + index) : "";

    var Approxstitches = $("#txtApproxstitches-" + index).val();
    var WashPremises = DataType == "727" ? GetSelectedItemfromDropDownSingle('DDLWashPremises-' + index) : "";
    var WashStartDate = $("#txtWashStartDate-" + index).val();
    var WashEndDate = $("#txtWashEndDate-" + index).val();

    if (txtExFactory != "" || txtExCountry != "" || txtQty != "" || txtRemarks != "" || DDLNewMode != ""
        || DDLProdPremises != "" || DDLStatus != "" || WashProcess != "" || Approxstitches != ""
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
    str += '<option value="1"  >TBD</option>';
    str += '<option value="0" >Confirm</option>';
    str += '</select>';
    return str;
}


function ApproxRate(cellvalue, options, rowObject) {
    return '<input id="txtApproxRate-' + options.rowId + '" onkeypress="return restrictInput(this, event, integerOnly);" value="' + rowObject.Avg_Rate + '" onkeyup="ValiDateCellQty(' + options.rowId + ')" onchange="ValiDateCellQty(' + options.rowId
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

function DDLWashProcess(cellvalue, options, rowObject) {

    var str = '<select  id="DDLWashProcess-' + options.rowId + '" class="WashProcess" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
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