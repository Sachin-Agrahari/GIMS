var URL = "MerchantStatus.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    //$(document).ajaxStart(function () {
    //    $("#wait").css("display", "block");
    //});
    //$(document).ajaxComplete(function () {
    //    $("#wait").css("display", "none");
    //});

    var jsonType = [{ DataID: "0", DataValue: "Un Shipped" }
             , { DataID: "1", DataValue: "Shipped" }
             , { DataID: "2", DataValue: "Cancelled" }
             , { DataID: "4", DataValue: "All" }]

    $("#ddl_Status").igCombo({
        width: 100, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonType,
        textKey: "DataValue",
        valueKey: "DataID",
    });

    jsonType = [{ DataID: "All", DataValue: "All" }
             , { DataID: "Woven", DataValue: "Woven" }
             , { DataID: "Knitted", DataValue: "Knitted" }
             , { DataID: "Home Furnishing", DataValue: "Home Furnishing" }
            , { DataID: "Accessories", DataValue: "Accessories" }]

    $("#ddl_Type").igCombo({
        width: 170, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonType,
        textKey: "DataValue",
        valueKey: "DataID",
    });

    $("#ddl_Brand").igCombo({ width: 170, height: 28, dataSource: null, });
    $("#ddl_Style").igCombo({ width: 170, height: 28, dataSource: null, });
    $("#ddl_ProdPremises").igCombo({ width: 170, height: 28, dataSource: null, });
    $(document).delegate("#ddl_Buyer", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

        BindCommonFunction(1, 'ddl_Brand', false);
        BindCommonFunction(2, 'ddl_Style', true);
        BindCommonFunction(3, 'ddl_ProdPremises', false);
    });
    $(document).delegate("#ddl_Brand", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
        BindCommonFunction(3, 'ddl_ProdPremises', false);
        BindCommonFunction(2, 'ddl_Style', true);

    });
    $(document).delegate("#ddl_ProdPremises", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
        BindCommonFunction(2, 'ddl_Style', true);
    });
    $(document).delegate("#ddl_Style", "igcomboselectionchanged", function (evt, ui) {
        var Item = $(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    });
    $('#ChkData').change(function () {
        BindCommonFunction(0, 'ddl_Buyer', false);
        $("#ddl_Style").igCombo({ width: 170, height: 28, dataSource: null, });
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

        if ($(this).prop('checked')) {
            $("#txtFromDate").datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
                onSelect: function (selected) {
                    $("#txtToDate").datepicker("option", "minDate", selected)
                    BindCommonFunction(0, 'ddl_Buyer', false);
                    $("#ddl_Style").igCombo({ width: 170, height: 28, dataSource: null, });
                    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
                }
            }).datepicker("setDate", "0");

            $("#txtToDate").datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
                onSelect: function (selected) {
                    $("#txtFromDate").datepicker("option", "maxDate", selected)
                    BindCommonFunction(0, 'ddl_Buyer', false);
                    $("#ddl_Style").igCombo({ width: 170, height: 28, dataSource: null, });
                    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
                }
            }).datepicker("setDate", "0");
        }
        else {
            $("#txtFromDate").val('');
            $("#txtToDate").val('');
        }
    });
    BindCommonFunction(0, 'ddl_Buyer', false);

    $('#BtnShow').click(function () {
        var Style = $('#ddl_Style').igCombo('value');
        //if (Style == "" || Style == "0") {
        //    alert('Please select style from list !');
        //    return;
        //}
        $("#wait").css("display", "block");

        var Buyer = $('#ddl_Buyer').igCombo('value');
        var Brand = $('#ddl_Brand').igCombo('value');
        var Style = $('#ddl_Style').igCombo('value');
        var ProdPremises = $('#ddl_ProdPremises').igCombo('value');

        BindCrystalReport(Buyer, Brand, Style, ProdPremises, 0);
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

    });

    $('#BtnFabricStatus').click(function () {
        var Style = $('#ddl_Style').igCombo('value');
        //if (Style == "" || Style == "0") {
        //    alert('Please select style from list !');
        //    return;
        //}
        $("#wait").css("display", "block");

        var Buyer = $('#ddl_Buyer').igCombo('value');
        var Brand = $('#ddl_Brand').igCombo('value');
        var Style = $('#ddl_Style').igCombo('value');
        var ProdPremises = $('#ddl_ProdPremises').igCombo('value');

        BindCrystalReport(Buyer, Brand, Style, ProdPremises, 1);
        $('#BtnFabricStatus').removeClass('btnNewHighlighted').addClass('btnNew');

    });

    $('#BtnAccessoryStatus').click(function () {
        var Style = $('#ddl_Style').igCombo('value');
        //if (Style == "" || Style == "0") {
        //    alert('Please select style from list !');
        //    return;
        //}
        $("#wait").css("display", "block");

        var Buyer = $('#ddl_Buyer').igCombo('value');
        var Brand = $('#ddl_Brand').igCombo('value');
        var Style = $('#ddl_Style').igCombo('value');
        var ProdPremises = $('#ddl_ProdPremises').igCombo('value');

        BindCrystalReport(Buyer, Brand, Style, ProdPremises, 2);
        $('#BtnAccessoryStatus').removeClass('btnNewHighlighted').addClass('btnNew');

    });

    $(document).delegate("#ddl_Status", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
        BindCommonFunction(0, 'ddl_Buyer', false);
    });
    $(document).delegate("#ddl_Type", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
        BindCommonFunction(0, 'ddl_Buyer', false);
    });
    $("input[name='RdGroup']").change(function () {
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
        BindCommonFunction(0, 'ddl_Buyer', false);
    });
    $("#ChkData").change(function () {
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
        BindCommonFunction(0, 'ddl_Buyer', false);
    });
    $("#CheckPageEJect").change(function () {
        var Style = $('#ddl_Style').igCombo('value');
        if (Style != "")
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
    });
    $("#CheckPrintColour").change(function () {
        var Style = $('#ddl_Style').igCombo('value');
        if (Style != "")
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
    });
    $("input[name='CheckStyleStatus']").change(function () {
        var Style = $('#ddl_Style').igCombo('value');
        if (Style != "")
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
    });
    $('#FrmCrystalReport').attr('src', '');
    $("#TxtglobalSearch").show();
});
function OnLoadCallMethod(Compcode) {

    $("#HCompcode").val(Compcode);
}
function BindCommonFunction(BindType, Ctrl, checkbox) {
    var Group = $("input[name='RdGroup']:checked").val();
    var Status = $('#ddl_Status').igCombo('value'); //GetSelectedItemfromDropDown("ddl_Status");
    var Compcode = $("#HCompcode").val()

    var DateFrom = $('#txtFromDate').val();
    var DateTo = $('#txtToDate').val();
    var Segment = $('#ddl_Type').igCombo('value');
    var Buyer = 0, Brand = 0, ProdPremises = "";
    if (BindType != 0) {
        Buyer = $('#ddl_Buyer').igCombo('value');
        var BrandLen = $('#ddl_Brand').igCombo('value');
        if (BrandLen.length != 0) {
            Brand = $('#ddl_Brand').igCombo('value');
        }
        var ProdLen = $('#ddl_ProdPremises').igCombo('value');
        if (ProdLen.length != 0) {
            ProdPremises = $('#ddl_ProdPremises').igCombo('value');
        }
    }


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownCommon",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Status: JSON.stringify(Status)
            , DateFrom: JSON.stringify(DateFrom), DateTo: JSON.stringify(DateTo)
            , Segment: JSON.stringify(Segment), Buyer: JSON.stringify(Buyer)
            , Brand: JSON.stringify(Brand), ProdPremises: JSON.stringify(ProdPremises)
            , BindType: JSON.stringify(BindType), Group: JSON.stringify(Group)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;

            $('#' + Ctrl).igCombo({
                dataSource: sou,
                width: 170,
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
                headerTemplate: "<label style='font-weight: bold;display:" + (checkbox == true ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onclick ='CheckedAllItems(this,\"" + Ctrl + "\",event);' /> Select All</label>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                multiSelection: {
                    enabled: checkbox,
                    showCheckboxes: checkbox,
                },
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
            checkedItems += items[index].data.DataID + ",";
        });
    }
    return checkedItems;
}
function CheckedAllItems(Ctrl, CtrlDDL) {
    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}

function BindCrystalReport(Buyer, Brand, Style, ProdPremises, fabricStatus) {
    var Compcode = $("#HCompcode").val()

    var Group = $("input[name='RdGroup']:checked").val();
    var Status = $('#ddl_Status').igCombo('value');
    var Segment = $('#ddl_Type').igCombo('value');
    var DateFrom = $('#txtFromDate').val();
    var DateTo = $('#txtToDate').val();

    var ProductionSummary = 0;
    ProductionSummary = $("input[name='RdProductionSummary']:checked").val();

    var PageEJect = ($('#CheckPageEJect').prop('checked') == true ? "Y" : "N");
    var PrintColour = ($('#CheckPrintColour').prop('checked') == true ? "P" : "C");
    var StyleStatus = 0;
    StyleStatus = $("input[name='CheckStyleStatus']:checked").val();

    var Param = "Compcode=" + Compcode + "&Group=" + Group + "&Status=" + Status + "&Segment=" + Segment + "&";
    Param += "DateFrom=" + DateFrom + "&DateTo=" + DateTo + "&Buyer=" + Buyer + "&Brand=" + Brand + "&";
    Param += "Style=" + Style + "&ProdPremises=" + ProdPremises + "&ProductionSummary=" + ProductionSummary + "&";
    Param += "PageEJect=" + PageEJect + "&PrintColour=" + PrintColour + "&StyleStatus=" + StyleStatus + "&";
    Param += "ReportNo=1&FabricStatus=" + fabricStatus;

    var URL = "";
    URL = "/Reports/Inventory_Report.aspx?" + Param + "&Merchant=1";
    $('#FrmCrystalReport').show();
    $('#FrmCrystalReport').attr('src', URL);
}
function onMyFrameLoad(ctrl) {
    $("#wait").css("display", "none");
}
function CheckedAllItems(ChkCtrl, Ctrl, e) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    if ($(ChkCtrl).prop('checked')) {
        $('#ChkDDlCheckAll').prop('checked', true);
        $("#" + Ctrl).igCombo("selectAll");
    }
    else {
        $('#ChkDDlCheckAll').prop('checked', false);
        $("#" + Ctrl).igCombo("deselectAll");
    }
}
function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {
    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        if ($('#checkboxFormatterStyleMaster-' + CurrRow).is(":checked")) {
            var StyleID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
            var BuyerID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'BuyerID');

            BindCrystalReport(BuyerID, 0, StyleID, '');
            break;
        }
    }





}