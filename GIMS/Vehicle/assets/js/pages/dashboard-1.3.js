



function BindPremises(URL) {

    $('#ddlMasterPremises').find("option").remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {
                var o = new Option(sou[i].DataValue, sou[i].DataID);
                ///  $(o).html(sou[i].DataValue);
                $("#ddlMasterPremises").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
            }

            SetupDropdown("ddlMasterPremises");

            //SetupDropdown();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindBuyer(URL) {

    $('#ddlMasterBuyer').find("option").remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {

                $("#ddlMasterBuyer").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
            }

            SetupDropdown("ddlMasterBuyer");

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Bindbrand(URL) {

    $('#ddlMasterBrand').find("option").remove();
    var Buyers = $("#ddlMasterBuyer").val() != null ? $("#ddlMasterBuyer").val().toString() : "";

    $.ajax(
    {
        type: "GET",
        url: URL + "/Bindbrand",
        contentType: "application/json; charset=utf-8",
        data: { Buyers: JSON.stringify(Buyers) },
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {
                $("#ddlMasterBrand").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
            }

            SetupDropdown("ddlMasterBrand");

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindDivision(URL) {

    $('#ddlMasterDivision').find("option").remove();

    var Buyers = $("#ddlMasterBuyer").val() != null ? $("#ddlMasterBuyer").val().toString() : "";

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDivision",
        contentType: "application/json; charset=utf-8",
        data: { Buyers: JSON.stringify(Buyers) },
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {
                $("#ddlMasterDivision").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
            }

            SetupDropdown("ddlMasterDivision");
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindSeason(URL) {

    $('#ddlMasterSeason').find("option").remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindSeason",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {
                $("#ddlMasterSeason").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
            }

            SetupDropdown("ddlMasterSeason");
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindDesc(URL) {

    $('#ddlMasterDesc').find("option").remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDESC",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {
                $("#ddlMasterDesc").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
            }

            SetupDropdown("ddlMasterDesc");
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindPDMerchant(URL) {

    $('#ddlMasterPDMerchant').find("option").remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPdMerchant",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {
                $("#ddlMasterPDMerchant").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
            }

            SetupDropdown("ddlMasterPDMerchant");
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindProdMerchant(URL) {

    $('#ddlMasterProdMerchant').find("option").remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindProdMerchant",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {
                $("#ddlMasterProdMerchant").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
            }

            SetupDropdown("ddlMasterProdMerchant");
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}


$("#btnFillter").click(function () {
    if ($("#basic-vertical-layouts").is(':hidden'))
        $("#basic-vertical-layouts").show();
    else
        $("#basic-vertical-layouts").hide();
});

function SetupDropdown(ctrl) {
    $('#' + ctrl).multiselect({
        buttonWidth: '100%',
        maxHeight: 300,
        includeSelectAllOption: true,
        enableFiltering: true,
        enableCaseInsensitiveFiltering: true
    });

    //   $('#' + ctrl).multiselect('rebuild');
}


function SelectOption(ctrl, value) {

    //$("#" + ctrl + " option[value='" + value + "']").attr("selected", "selected");
    //$('#' + ctrl).multiselect('refresh');

    if (value != "") {
        $('#' + ctrl).multiselect('destroy');

        var selectedOptions = value.toString().split(",");
        for (var i in selectedOptions) {
            var optionVal = selectedOptions[i];
            $("#" + ctrl).find("option[value=" + optionVal + "]").prop("selected", "selected");
        }
        //$('#' + ctrl).multiselect('refresh');
        SetupDropdown(ctrl);
    }

}

function DeselectOption(ctrl) {
    // $("#" + ctrl + " option[value='" + value + "']", window.parent.document).attr("selected", "selected");
    $("#" + ctrl).multiselect("clearSelection");
    // $('#' + ctrl).multiselect('rebuild');
}


var URL = "index.aspx";


$("#ddlMasterBuyer").change(function () {
    Bindbrand(URL);
    BindDivision(URL);
});

$('#txtFrom').datepicker({
    changeMonth: true,
    changeYear: true,
    dateFormat: 'dd-M-yy',
});

$('#txtTo').datepicker({
    changeMonth: true,
    changeYear: true,
    dateFormat: 'dd-M-yy',
});

$("#TxtglobalSearch").bind("paste", function (e) {
    $(this).css("width", 200);
});
$("#TxtglobalSearch").click(function (e) {
    $(this).css("width", 200);
});
$("#TxtglobalSearch").mouseleave(function (e) {
    if ($(this).val().trim() == '') {
        $(this).css("width", 200);

    }
});
$("#TxtglobalSearch").keypress(function (e) {
    if (e.which == 13) {
        e.preventDefault();
        $('#TxtglobalSearch').addClass('loadinggif');
        BindGridStyleWise_Master($(this).val(), '', '');
    }
});
$("#TxtglobalSearch").keyup(function (e) {
    if ($('#TxtglobalSearch').val() == '') {
        $("#MasterStyleID").val('');
    }
    else {
        $(this).css("width", 200);
    }
});
$("#btnMasterSearchStyle").click(function () {

    var GridJdata = new Array();
    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

    var Arrindex = 0;
    var AllStyle = "";
    var AllKeyNO = "";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var ch = $('#checkboxFormatterStyleMaster-' + CurrRow).prop('checked');
        if (ch == true) {

            var style = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
            var Key_NUmber = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');

            AllStyle += style + ',';
            AllKeyNO += Key_NUmber + ',';
        }
    }

    $("#MasterStyleID").val(AllStyle);
    GlobalMasterSearchByStyle(AllStyle, AllKeyNO);
    FunSaveDefaultStyle(AllStyle, AllKeyNO);
    $("#DivStyle_Master").dialog('close');



});

function FunSaveDefaultStyle(Styles, Key_Numbers) {
    var MasterLoginName = $("#MasterLoginName").val();

    $.ajax({
        type: 'POST',
        url: "/MainMasterPageJS.aspx/SaveDefaultStyle",
        data: "{Styles:" + JSON.stringify(Styles) + ",Key_Numbers:" + JSON.stringify(Key_Numbers) + ",MasterLoginName:" + JSON.stringify(MasterLoginName) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {

        }
    });
}

$("#txtsearchstyle_Master").keypress(function (e) {
    if (e.which == 13) {
        e.preventDefault();
        BindGridStyleWise_Master($("#TxtglobalSearch").val().toString().toUpperCase().trim(), $(this).val().trim(), '');
    }
});

function SearchPopupStyle() {
    $("#DivStyle_Master").dialog({
        title: "Search  Style..",
        width: 930,
        height: 470,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        //   show: 'blind',
        //  hide: 'blind',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    return false;
};

function BindGridStyleWise_Master(StyleID, CStyle, Fabric) {

    var JUID = "0";//$("#MasterUID").val();

    $('#JqGridStyleWise_Master').jqGrid('GridUnload');
    $("#JqGridStyleWise_Master").jqGrid({
        url: "/MainMasterPageJS.aspx/GridStyle",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { StyleID: StyleID.trim(), CustomStyle: CStyle.trim(), Fabric: Fabric.trim(), UserId: JUID },
        colNames: ['', 'Premises', 'Key Number', 'Style',
            'Buyer/Marchent', 'Brand', 'Order Date', 'Order<br/> Qty', 'Shipped<br/> Qty', 'Shipped<br/> Date', 'Shipped<br/> Status', '', '', '', '', 'Fabric'],
        colModel: [
                        { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatterStyle, sortable: false, search: false },
                        { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: false },
                        { name: 'Key_NUmber', index: 'Key_NUmber', align: 'left', width: 70, search: false },
                        { name: 'StyleIMG', index: 'StyleIMG', align: 'left', width: 80, search: false, formatter: DlinkStyle },
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 120, search: false },
                        { name: 'BrandName', index: 'BrandName', align: 'left', width: 60, search: false },
                        { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 80, search: false },
                        { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60, search: false },
                        { name: 'ShippedQty', index: 'ShippedQty', align: 'right', width: 60, search: false },
                        { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'left', width: 60, search: false },
                        { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', width: 60, search: false },

                        //HiddenField
                        { name: 'is_Checked', index: 'is_Checked', align: 'left', hidden: true },
                        { name: 'StyleID', index: 'StyleID', align: 'left', hidden: true },
                         { name: 'BuyerID', index: 'BuyerID', align: 'left', hidden: true },
                          { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 80, search: false, hidden: true },
                         { name: 'Item', index: 'Item', align: 'left', width: 40, search: false, formatter: ChallFrr },
        ],
        //pager: '#JqGridStyleWisePagging_Master',
        height: 330,
        width: 900,
        rowNum: 50,
        rowList: [30, 60, 90, 100, 130, 160, 190, 200],
        sortorder: 'desc',
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        multiselect: false,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function (data) {
            if (CStyle == '') {
                if (data != null) {
                    $('#TxtglobalSearch').removeClass('loadinggif');
                    if ($("#JqGridStyleWise_Master").getDataIDs().length >= 1) {
                        SearchPopupStyle();

                    }

                }
            }
        },



    });
    //$("#JqGridStyleWise_Master").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}

function checkboxFormatterStyle(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="checkboxFormatterStyleMaster-' + options.rowId + '" > ';
}

function DlinkStyle(cellvalue, options, rowObject) {
    return "<a style='display:none' id='ImageID-" + rowObject.StyleID + "' href='/ExportOrder/Search/ImageHander.ashx?StyleID=" + rowObject.StyleID + "'></a><a onmouseover='MouseOver(" + rowObject.StyleID + ",event)' onmouseout='MouseOut(" + rowObject.StyleID + ",event)' href='javascript:void(0)'><u>" + rowObject.StyleNO + "</u><a>";
}


function ChallFrr(cellvalue, options, rowObject) {
    if (rowObject.Item === undefined || rowObject.Item === 'NULL' || rowObject.Item === null || rowObject.Item == "&nbsp;" || rowObject.Item == " ") {
        return '';
    }
    else
        return '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="OpenFabric(\'' + rowObject.Key_NUmber + '\')"> <u> ' + rowObject.Item + ' </u> </a>';
}
function OpenFabric(KeyNo) {
    var page = "";
    page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=F";
    $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="750px" height="550px"></iframe>')
            .dialog({
                title: "Fabric Details..",
                autoOpen: true,
                modal: true,
                resizable: true,
                //show: 'blind',
                //hide: 'blind',
                height: 600,
                width: 780,
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

$("#sidebar").bind("contextmenu", function (e) {
    return false;
});

function OnLoadCallMethod(LoginName, FromDate, ToDate) {

    $('#txtFrom').val(FromDate);
    $('#txtTo').val(ToDate);

    $("#dvProfileName").empty();
    $("#dvProfileName").append("Hi, " + LoginName);


    $("input[name='WithData']").change(function () {
        if ($("#ChkValue").is(':checked'))
            $("#fld_value").show();
        else
            $("#fld_value").hide()
    });
}



//BindMenu();
//BindMenu(URL);
BindPremises(URL);
BindBuyer(URL);
Bindbrand(URL);
BindDivision(URL);
BindSeason(URL);
BindDesc(URL);
BindProdMerchant(URL);
BindPDMerchant(URL);