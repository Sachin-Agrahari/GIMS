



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
            // $('#ddlMasterBrand').multiselect('rebuild');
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
            $('#ddlMasterDivision').multiselect('rebuild');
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
            $('#ddlMasterSeason').multiselect('rebuild');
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


function BindUser(URL, LoginName) {

    $('#ddlChangeLogin').find("option").remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindUser",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            for (var i in sou) {
                if (LoginName.toString().trim().toUpperCase() == sou[i].DataValue.toString().trim().toUpperCase())
                    $("#ddlChangeLogin").append("<option value='" + sou[i].DataID + "' selected='selected' >" + sou[i].DataValue + "</option>");
                else
                    $("#ddlChangeLogin").append("<option value='" + sou[i].DataID + "'   >" + sou[i].DataValue + "</option>");
            }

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

    $('#' + ctrl).multiselect('destroy');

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

function OnLoadCallMethod(MasterUID, MasterLoginName, MasterUserProfile, MastermFlag, MasterPremisesR, MasterCookieConnection, MasterCompanyName
    , MasterCompanyID, MasterCompanyUnit, MasterPrmisesID, MasterUserGroupPremises, Festival, LoginName, FromDate, ToDate, ShowMenu) {


    $("#MasterUID").val(MasterUID);
    $("#MasterUserProfile").val(MasterUserProfile)
    $("#MastermFlag").val(MastermFlag);
    $("#MasterPremisesR").val(MasterPremisesR);
    $("#MasterCookieConnection").val(MasterCookieConnection);
    $("#MasterCompanyName").val(MasterCompanyName);
    $("#MasterCompanyID").val(MasterCompanyID);
    $("#MasterCompanyUnit").val(MasterCompanyUnit);
    $("#MasterPrmisesID").val(MasterPrmisesID);
    $("#MasterLoginName").val(MasterLoginName);
    $("#MasterGroupPremises").val(MasterUserGroupPremises);
    $("#MasterFestival").val(Festival);

    $("#MasterLoginName").val(LoginName);

    BindUser(URL, LoginName);

    $(".slideRight").click(function () {
        $(".slideleft").show();
        $(".slideRight").hide();
    })

    $(".slideleft").click(function () {
        $(".slideleft").hide();
        $(".slideRight").show();
    })


    var isMobile = false; //initiate as false
    // device detection
    if (/(android|bb\d+|meego).+mobile|avantgo|bada\/|blackberry|blazer|compal|elaine|fennec|hiptop|iemobile|ip(hone|od)|ipad|iris|kindle|Android|Silk|lge |maemo|midp|mmp|netfront|opera m(ob|in)i|palm( os)?|phone|p(ixi|re)\/|plucker|pocket|psp|series(4|6)0|symbian|treo|up\.(browser|link)|vodafone|wap|windows (ce|phone)|xda|xiino/i.test(navigator.userAgent)
        || /1207|6310|6590|3gso|4thp|50[1-6]i|770s|802s|a wa|abac|ac(er|oo|s\-)|ai(ko|rn)|al(av|ca|co)|amoi|an(ex|ny|yw)|aptu|ar(ch|go)|as(te|us)|attw|au(di|\-m|r |s )|avan|be(ck|ll|nq)|bi(lb|rd)|bl(ac|az)|br(e|v)w|bumb|bw\-(n|u)|c55\/|capi|ccwa|cdm\-|cell|chtm|cldc|cmd\-|co(mp|nd)|craw|da(it|ll|ng)|dbte|dc\-s|devi|dica|dmob|do(c|p)o|ds(12|\-d)|el(49|ai)|em(l2|ul)|er(ic|k0)|esl8|ez([4-7]0|os|wa|ze)|fetc|fly(\-|_)|g1 u|g560|gene|gf\-5|g\-mo|go(\.w|od)|gr(ad|un)|haie|hcit|hd\-(m|p|t)|hei\-|hi(pt|ta)|hp( i|ip)|hs\-c|ht(c(\-| |_|a|g|p|s|t)|tp)|hu(aw|tc)|i\-(20|go|ma)|i230|iac( |\-|\/)|ibro|idea|ig01|ikom|im1k|inno|ipaq|iris|ja(t|v)a|jbro|jemu|jigs|kddi|keji|kgt( |\/)|klon|kpt |kwc\-|kyo(c|k)|le(no|xi)|lg( g|\/(k|l|u)|50|54|\-[a-w])|libw|lynx|m1\-w|m3ga|m50\/|ma(te|ui|xo)|mc(01|21|ca)|m\-cr|me(rc|ri)|mi(o8|oa|ts)|mmef|mo(01|02|bi|de|do|t(\-| |o|v)|zz)|mt(50|p1|v )|mwbp|mywa|n10[0-2]|n20[2-3]|n30(0|2)|n50(0|2|5)|n7(0(0|1)|10)|ne((c|m)\-|on|tf|wf|wg|wt)|nok(6|i)|nzph|o2im|op(ti|wv)|oran|owg1|p800|pan(a|d|t)|pdxg|pg(13|\-([1-8]|c))|phil|pire|pl(ay|uc)|pn\-2|po(ck|rt|se)|prox|psio|pt\-g|qa\-a|qc(07|12|21|32|60|\-[2-7]|i\-)|qtek|r380|r600|raks|rim9|ro(ve|zo)|s55\/|sa(ge|ma|mm|ms|ny|va)|sc(01|h\-|oo|p\-)|sdk\/|se(c(\-|0|1)|47|mc|nd|ri)|sgh\-|shar|sie(\-|m)|sk\-0|sl(45|id)|sm(al|ar|b3|it|t5)|so(ft|ny)|sp(01|h\-|v\-|v )|sy(01|mb)|t2(18|50)|t6(00|10|18)|ta(gt|lk)|tcl\-|tdg\-|tel(i|m)|tim\-|t\-mo|to(pl|sh)|ts(70|m\-|m3|m5)|tx\-9|up(\.b|g1|si)|utst|v400|v750|veri|vi(rg|te)|vk(40|5[0-3]|\-v)|vm40|voda|vulc|vx(52|53|60|61|70|80|81|83|85|98)|w3c(\-| )|webc|whit|wi(g |nc|nw)|wmlb|wonu|x700|yas\-|your|zeto|zte\-/i.test(navigator.userAgent.substr(0, 4))) {
        isMobile = true;
        $("#Mastermainmenu").hide();
        $(".slideRight").show();
    }
        //else if (window.innerWidth < 768) {
        //    $("#Mastermainmenu").hide();
        //    $(".slideRight").show();
        //}
    else {
        $(".slideleft").show();

    }

    if (ShowMenu == 0)
        $("#Mastermainmenu").hide();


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

    //  $("#ddlChangeLogin").val(LoginName).find("option:selected");
    $("#ddlChangeLogin").change(function () {

        var LoginID = $("#ddlChangeLogin").find("option:selected").val();
        var ChangeLogin = $("#ddlChangeLogin").find("option:selected").text();
        var REurl = window.location.href;

        if (ChangeLogin.toString().toUpperCase() == "LOGOUT")
            window.open("/Logout.aspx", "_self");
        else {
            $.ajax(
            {
                type: "GET",
                url: URL + "/Relogin",
                contentType: "application/json; charset=utf-8",
                data: { User: JSON.stringify(ChangeLogin), LoginID: JSON.stringify(LoginID), REurl: JSON.stringify(REurl) },
                dataType: "json",
                success: function (response) {
                    // location.reload();
                    var url = window.location.href;
                    window.open(url, "_self");
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

    });
    FunHeaderMainParent();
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




function FunHeaderMainParent() {

    var JQLoginName = $("#MasterLoginName").val()
    $.ajax(
{
    type: "GET",
    url: "/MainMasterPageJS.aspx/Master_FillMainParent",
    contentType: "application/json; charset=utf-8",
    async: false,
    // headers: { 'Access-Control-Allow-Origin': '*' },
    data: { MS_LoginName: JSON.stringify(JQLoginName) },
    dataType: "json",
    success: function (response) {
        var str = "";
        var id = 0;
        var ClassChange = "";
        var changeWidth = "";
        var Datalength = response.d.length;
        $("#MasterCountMainMenu").val(Datalength);
        var Style = "";
        var Style1 = "";
        var top = "";
        if (($(window).width() < 1024)) {
            if (Datalength > 8) {
                Style = 'padding: 4px 29px 7px !important'
                Style1 = 'margin-top: 26px;'
                top = "top:22px"
            }
        }

        $.each(response.d, function () {
            id++

            if (this.URL == "") {
                str += '<li onmouseout="ParentOut(this,' + this.Parent_Id + ')" id="ParentAdd-' + this.Parent_Id + '" onmouseover="ParentOvr(this,' + this.Parent_Id + ')" >';
                str += '<a style="' + Style + '" href="javascript:void(0)" style="' + changeWidth + '"  class="arrow" onmouseover="FunfillSubParent(' + this.Parent_Id + ')"><i></i>' + this.Menu_Name + '</a>'

                str += '<ul onmouseout="ParentOut(this,' + this.Parent_Id + ')"  style="z-index: 99999 !important;width: auto !important;border-bottom:3px solid #12A1D1 !important;" id="Ms-HeadParent-' + this.Parent_Id + '" ></ul></li>';
            }
            else {
                str += '<li onmouseout="ParentOut(this,' + this.Parent_Id + ')" id="ParentAdd-' + this.Parent_Id + '" onmouseover="ParentOvr(this,' + this.Parent_Id + ')" >';
                str += '<a style="' + Style + '" style="' + changeWidth + '"   class="" style="font-size: 10px !important;"   target="_blank" href="/' + CreateURL(this.URL) + '" ><i></i>' + this.Menu_Name + '</a>'
                //str += '<a style="' + Style + '" style="' + changeWidth + '"   class="" style="font-size: 10px !important;"   target="iframe" href="/' + CreateURL(this.URL) + '" ><i></i>' + this.Menu_Name + '</a>'
                str += '<ul onmouseout="ParentOut(this,' + this.Parent_Id + ')"  style="z-index: 99999 !important;width: auto !important;border-bottom:3px solid #12A1D1 !important;" id="Ms-HeadParent-' + this.Parent_Id + '" ></ul></li>';
            }

        });

        $('#MasterMainParent').append(str);
    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }

});

}
function FunfillSubParent(JQParentID) {
    // $("#MasterMainParent").addClass("Addmenu-mn");
    FunCheckSession();
    var JQLoginName = $("#MasterLoginName").val()
    $('#Ms-HeadParent-' + JQParentID + '').html('');
    $.ajax(
{
    type: "GET",
    url: "/MainMasterPageJS.aspx/Master_FillSubParent",
    contentType: "application/json; charset=utf-8",
    async: false,
    data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
    dataType: "json",
    success: function (response) {
        var str = "";
        var id = 0;
        var strdiv = "";
        $.each(response.d, function () {
            id++

            if (this.URL == 0) {
                str += '<li class="Subparent1" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + JQParentID + '" />';
                str += '<a title="' + this.Tooltip + '" onmouseover="FunfillSubChild(this,' + this.Parent_Id
                    + ',event)" class="arrow" style="font-size: 10px !important;" href="javascript:void(0)"   >' + this.Menu_Name + '</a>';



                if (this.Parent_Id == 32)
                    str += '<div class="Hcol-4" id="SubParentChilddd-' + this.Parent_Id + '" style="width:160px;" ></div></li>';
                else
                    str += '<ul id="SubParentChilddd-' + this.Parent_Id + '" style="min-width: 100;max-width: 270px;border-bottom: 4px solid #12A1D1 !important"></ul></li>';


                // str += '<ul id="SubParentChilddd-' + this.Parent_Id + '" style="min-width: 100;max-width: 270px;border-bottom: 4px solid #12A1D1 !important"></ul></li>';

            } else {
                str += '<li class="Subparent1"><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + JQParentID + '" />';
                //str += '<a title="' + this.Tooltip + '" class="" style="font-size: 10px !important;" href="/' + CreateURL(this.URL) + '"  target="iframe" >' + this.Menu_Name + '</a></li>';
                str += '<a title="' + this.Tooltip + '" class="" style="font-size: 10px !important;" href="/' + CreateURL(this.URL) + '"  target="_blank" >' + this.Menu_Name + '</a></li>';
            }

        });

        $('#Ms-HeadParent-' + JQParentID + '').append(str);

    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});
}
function MenuChangeOT() {
    //  $("#MasterMainParent").addClass("Addmenu-mn");
}
function MenuChangeOV() {

}

function ParentOut(thisvalue, ID) {
    $("#ParentAdd-" + ID + "").removeClass("MainParentAddcss")
}
function ParentOvr(thisvalue, ID) {
    $("#ParentAdd-" + ID + "").addClass("MainParentAddcss")
}

function PlaceHoldTbl(thiss, e) {
    var parentOffset = $(thiss).parent().offset();
    var relX = e.pageX - parentOffset.left;
    var relY = e.pageY - parentOffset.top;
    if ($(window).width() < 1024) {
        if (relY > 1) {
            //$("#MasterMainParent").removeClass("Addmenu-mn");
        }
    }
}
function FunfillSubChild(thisID, JQParentID, e) {
    var NextDiv = ($(thisID).next('div').attr('id'));
    $('#' + NextDiv).css('display', 'block')

    var mainparentid = $('#mainparentid-' + JQParentID).val();
    $('#SubParentChilddd-' + JQParentID).html('');
    var JQLoginName = $("#MasterLoginName").val()

    $.ajax(
{
    type: "GET",
    url: "/MainMasterPageJS.aspx/Master_fillSubChild",
    contentType: "application/json; charset=utf-8",
    async: false,
    data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
    dataType: "json",
    success: function (response) {
        var str = "";
        var strdiv = "";
        var id = 0;
        var MenuLength = $("#MasterCountMainMenu").val();
        var ClassChange = "Hcol-4";
        var ChangeStyle = "";
        if (MenuLength < 5) {
            ClassChange = "ChangeLeftHcol-4";
            ChangeStyle = "margin-top: -15px; margin-right: -15px";

        } else if (MenuLength > 9) {
            if ($(window).width() < 1024) {
                ClassChange = "ChangeLeftHcol-4";
            }
        }

        $.each(response.d, function () {
            id++
            if (mainparentid == 41 || (mainparentid == 28 && this.ProdEntry == 1)) {
                if (this.Parent_Id == 100) {//|| this.Parent_Id == 278

                    strdiv += '<div class="Hcol-4" id="DivbParentChildpPaent-' + this.Parent_Id + '" style="width:160px;' + ChangeStyle + '" ></div>';
                    if (this.URL == 0) {
                        str += '<li class="Subparent2" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                        str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important; " class="arrow" href="javascript:void(0)"   onmouseover="EmbfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a>';
                        str += '' + strdiv + '</ul></li>'
                    } else {
                        str += '<li  class="Subparent2"><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                        str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + CreateURL(this.URL) + '"  target="_blank" onmouseover="EmbfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                        //str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + CreateURL(this.URL) + '"  target="iframe" onmouseover="EmbfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                    }

                } else {

                    strdiv += '<div class="' + ClassChange + '" id="DivbParentChildpPaent-' + this.Parent_Id + '" style="" ></div>';
                    if (this.URL == 0) {
                        str += '<li class="Subparent2" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                        str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important; " class="arrow" href="javascript:void(0)" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a>';
                        str += '' + strdiv + '</ul></li>'
                    } else {
                        str += '<li  class="Subparent2"><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                        str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + CreateURL(this.URL) + '"  target="_blank" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                        //str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + CreateURL(this.URL) + '"  target="iframe" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                    }
                }

            } else {

                if (this.URL == 0) {
                    str += '<li class="Subparent2" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                    str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;" class="arrow" href="javascript:void(0)"   onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a>';
                    str += '<ul id="SubParentChildpPaent-' + this.Parent_Id + '" style="border-bottom: 4px solid #12A1D1 !important;min-width: 100;max-width: 270px;"></ul></li>'
                } else {
                    str += '<li  class="Subparent2"><input type="hidden" id="mainparentid-' + this.Parent_Id + '"  value="' + mainparentid + '" />';
                    str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + CreateURL(this.URL) + '"  target="_blank" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                    //str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + CreateURL(this.URL) + '"  target="iframe" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                }
            }
        });

        $('#SubParentChilddd-' + JQParentID).append(str);


    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});
}

function FunfillSubParentChild(thistext, JQParentID) {

    var mainparentid = $('#mainparentid-' + JQParentID).val();
    var JQLoginName = $("#MasterLoginName").val()
    var thistext = $(thistext).attr("href")


    $.ajax(
    {
        type: "GET",
        url: "/MainMasterPageJS.aspx/Master_fillSubParentChild",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
        dataType: "json",
        success: function (response) {
            var str = "";
            var str1 = "";
            var str2 = "";
            var str3 = "";
            var str4 = "";
            var str5 = "";
            var id = 0;
            var groupingDiv = "";
            var Header = "";
            var ORDER = "";
            var RECEIVING = "";
            var REJECT = "";
            var RETURN = "";
            var KAJBUTTON = "";
            var Comparison = "";
            var DISPATCH = "";
            var Datalength = response.d.length;

            var InnerOl = "";
            var ProdEntry = 0;
            var StyleA = "font-size:12px !important;font-weight: normal !important;padding: 2px 3px 0px !important;border-bottom: 0px solid #e4e4e4 !important";
            $.each(response.d, function () {

                ProdEntry = this.ProdEntry;
                if (mainparentid == 41) {
                    Comparison += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a  id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader"  target="_blank" title="' + this.Tooltip + '"  href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                        //+ '<a  id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader"  target="iframe" title="' + this.Tooltip + '"  href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                }

                if (mainparentid == 28 && ProdEntry == 1) {

                    if (this.Groupingvalue == 'ORDER') {

                        id = 1
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"    class="ParentsubHeader" title="' + this.Tooltip + '"  href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></ul></li>'
                            ORDER = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol >' + str + '</ol></div>'
                        }
                        else {
                            str += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  target="_blank" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  target="iframe" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            ORDER = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str + '</ol></div>'
                        }

                    }

                    if (this.Groupingvalue == 'RECEIVING' || this.Groupingvalue == 'DISPATCH') {
                        id = 2
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str1 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            RECEIVING = '<div class="col-1"id="Div' + id + '" style="">' + Header + '<ol  >' + str1 + '</ol></div>'
                        } else {
                            str1 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  target="_blank" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  target="iframe" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            RECEIVING = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str1 + '</ol></div>'
                        }

                    }

                    if (this.Groupingvalue == 'REJECT') {
                        id = 3
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str2 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"    class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            REJECT = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str2 + '</ol></div>'
                        } else {
                            str2 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  target="_blank" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  target="iframe" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            REJECT = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str2 + '</ol></div>'
                        }
                    }

                    if (this.Groupingvalue == 'RETURN') {
                        id = 4
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str3 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"   class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            RETURN = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str3 + '</ol></div>'
                        } else {
                            str3 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  target="_blank" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  target="iframe" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + CreateURL(this.URL) + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            RETURN = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str3 + '</ol></div>'
                        }
                    }

                    //if (this.Groupingvalue == 'DISPATCH') {
                    //    id = 5
                    //    Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                    //    if (this.URL == 0) {
                    //        str4 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                    //            + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    //        DISPATCH = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str4 + '</ol></div>'
                    //    } else {
                    //        str4 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                    //            + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    //        DISPATCH = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str4 + '</ol></div>'
                    //    }
                    //}

                } else {

                    if (this.URL == 0) {
                        str += '<li class="Subparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                            + '<a style="font-size: 10px !important;" class="arrow" title="' + this.Tooltip + '"   href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a><ul id="SubParentChildSubChild-' + this.Parent_Id + '" style="min-width: 100;max-width: 270px;"></ul></li>'
                    } else {
                        str += '<li class="Subparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                            + '<a style="font-size: 10px !important;"  href="/' + this.URL + '" title="' + this.Tooltip + '"  target="iframe" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                    }
                }
            });

            if (mainparentid == 28 && ProdEntry == 1) {

                $('#DivbParentChildpPaent-' + JQParentID).html('')
                $('.Hcol-4').css("display", "none");
                $('.ChangeLeftHcol-4').css("display", "none");
                $("#DivbParentChildpPaent-" + JQParentID).css("display", "block");
                $('#DivbParentChildpPaent-' + JQParentID).append(ORDER + RECEIVING + REJECT + RETURN + DISPATCH);

            } else if (mainparentid == 41) {

                $('#DivbParentChildpPaent-' + JQParentID).css("width", "250px")
                $('.Hcol-4').css("display", "none");
                $('.ChangeLeftHcol-4').css("display", "none");
                $('#DivbParentChildpPaent-' + JQParentID).html('')

                if (thistext == "javascript:void(0)") {
                    $("#DivbParentChildpPaent-" + JQParentID).css("display", "block");
                    $('#DivbParentChildpPaent-' + JQParentID).append('<div class="col-1"><ol>' + Comparison + '</ol><div>');
                }
            } else {
                $('#SubParentChildpPaent-' + JQParentID).html('')
                $('#SubParentChildpPaent-' + JQParentID).append(str)
            }


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function EmbfillSubParentChild(thistext, JQParentID) {

    var mainparentid = $('#mainparentid-' + JQParentID).val();
    $('#SubParentChildpPaent-' + JQParentID).html('')
    $('#DivbParentChildpPaent-' + JQParentID).html('')
    $('#SubParentChildSubChild-' + mainparentid).html('');
    var ThisHeartext = $("#ThisHeartext-" + JQParentID + "").text()
    var JQLoginName = $("#MasterLoginName").val()
    $.ajax(
{
    type: "GET",
    url: "/MainMasterPageJS.aspx/EMBfillSubParentChildParent",
    contentType: "application/json; charset=utf-8",
    async: false,
    data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
    dataType: "json",
    success: function (response) {

        var Datalength = response.d.length;
        var CountMainMenu = $("#MasterCountMainMenu").val();
        var InnerOl = "";
        var Style = "";
        var Style1 = "";
        var ClassChange = "SubParentChildParent";
        if (CountMainMenu <= 5) {
            ClassChange = "SubParentChildParentLeft";
        }
        if (($(window).width() < 1024)) {
            if (CountMainMenu > 8) {
                Style1 = 'left:0;margin-left: 113px;'
            }
        }



        $.each(response.d, function () {
            InnerOl += '<input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + JQParentID + '" /><li >';
            InnerOl += '<a style="' + Style + '" id="Embdery-' + this.Parent_Id + '" class="arrowdiv" onmouseover="FunBindSubParentChildParent(this,' + this.Parent_Id + ')" href="javascript:void(0)"    >' + this.Menu_Name + '</a></li>'

        });

        var SubInnerDivv = "<div class='" + ClassChange + "' id='SubParentChildParent-" + JQParentID + "' Style='" + Style1 + "'></div>";
        $('.Hcol-4').css("display", "none");
        $('.ChangeLeftHcol-4').css("display", "none");
        $("#DivbParentChildpPaent-" + JQParentID).css("display", "block");
        $("#DivbParentChildpPaent-" + JQParentID).css("width", "140px");
        $("#DivbParentChildpPaent-" + JQParentID).css("min-height", "122px");
        $("#DivbParentChildpPaent-" + JQParentID).css("max-height", "500px");
        $("#DivbParentChildpPaent-" + JQParentID).addClass("OLEmbroidery");
        $('#DivbParentChildpPaent-' + JQParentID).append("" + SubInnerDivv + "<ol style='padding-top: 12px;' >" + InnerOl + "</ol>");


    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});
}
function FunBindSubParentChildParent(thistext, JQParentID) {

    FunCommonBindParent(thistext, JQParentID)
}
function FunCommonBindParent(thistext, JQParentID) {

    var mainparentid = $('#mainparentid-' + JQParentID).val();
    var JQLoginName = $("#MasterLoginName").val()
    $.ajax(
{
    type: "GET",
    url: "/MainMasterPageJS.aspx/Master_fillSubParentChildParent",
    contentType: "application/json; charset=utf-8",
    async: false,
    data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
    dataType: "json",
    success: function (response) {
        var str = "";
        var str1 = "";
        var str2 = "";
        var str3 = "";
        var str4 = "";
        var str5 = "";
        var id = 0;
        var groupingDiv = "";
        var Header = "";
        var ORDER = "";
        var RECEIVING = "";
        var REJECT = "";
        var RETURN = "";
        var KAJBUTTON = "";
        var Comparison = "";
        var DISPATCH = "";
        var Datalength = response.d.length;

        var StyleA = "font-size:12px !important;font-weight: normal !important;padding: 2px 3px 0px !important;border-bottom: 0px solid #e4e4e4 !important";
        $.each(response.d, function () {

            if (this.Groupingvalue == 'ORDER') {
                id = 1
                Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                if (this.URL == 0) {
                    str += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '"  href="javascript:void(0)"  onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></ul></li>'
                    ORDER = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str + '</ol></div>'
                } else {
                    str += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" target="_blank" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                        //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" target="iframe" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    ORDER = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str + '</ol></div>'
                }
            }
            if (this.Groupingvalue == 'RECEIVING') {
                id = 2
                Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                if (this.URL == 0) {
                    str1 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)"   onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    RECEIVING = '<div class="col-1"id="Div' + id + '" style="">' + Header + '<ol  >' + str1 + '</ol></div>'
                } else {
                    str1 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" target="_blank" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                        //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" target="iframe" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    RECEIVING = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str1 + '</ol></div>'
                }

            }
            if (this.Groupingvalue == 'REJECT') {
                id = 3
                Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                if (this.URL == 0) {
                    str2 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)"  onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    REJECT = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str2 + '</ol></div>'
                } else {
                    str2 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" target="_blank" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                        //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + CreateURL(this.URL) + '" target="iframe" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    REJECT = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str2 + '</ol></div>'
                }
            }

            if (this.Groupingvalue == 'RETURN') {
                id = 4
                Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                if (this.URL == 0) {
                    str3 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)"   onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    RETURN = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str3 + '</ol></div>'
                } else {
                    str3 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + CreateURL(this.URL) + '" target="_blank" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                        //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + CreateURL(this.URL) + '" target="iframe" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    RETURN = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str3 + '</ol></div>'
                }
            }

            if (this.Groupingvalue == 'DISPATCH') {
                id = 5
                Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                if (this.URL == 0) {
                    str4 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)"   onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    DISPATCH = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str4 + '</ol></div>'
                } else {
                    str4 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        //+ '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + CreateURL(this.URL) + '"  target="iframe" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                        + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + CreateURL(this.URL) + '"  target="_blank" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    DISPATCH = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str4 + '</ol></div>'
                }
            }


        });
        $('.ChangeLeftHcol-4').css("display", "none");
        $('#SubParentChildParent-' + mainparentid).html('')
        $("#SubParentChildParent-" + mainparentid).css("display", "block");
        $("#SubParentChildParent-" + mainparentid).css("width", (200 * Datalength).toString() + "px");
        $("#SubParentChildParent-" + mainparentid).css("min-height", "260px");
        // $("#SubParentChildParent-" + mainparentid).css("max-height", "124px");
        $('#SubParentChildParent-' + mainparentid).append(ORDER + RECEIVING + REJECT + RETURN + DISPATCH);

    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});
}


function FunCheckSession() {

    var JQLoginName = $("#MasterLoginName").val()
    var JUID = $("#MasterUID").val();
    var JUserProfile = $("#MasterUserProfile").val()
    var JmFlag = $("#MastermFlag").val()
    var JPremisesR = $("#MasterPremisesR").val()
    var JCookieConnection = $("#MasterCookieConnection").val()
    var JCompanyName = $("#MasterCompanyName").val()
    var JCompanyID = $("#MasterCompanyID").val()
    var JCompanyUnit = $("#MasterCompanyUnit").val()
    var JPrmisesID = $("#MasterPrmisesID").val()
    var UserGroupPremises = $("#MasterGroupPremises").val();

    return $.ajax(
  {
      type: "GET",
      url: "/MainMasterPageJS.aspx/CountSession",
      contentType: "application/json; charset=utf-8",
      data: {
          UID: JSON.stringify(JUID), MS_LoginName: JSON.stringify(JQLoginName), UserProfile: JSON.stringify(JUserProfile), mFlag: JSON.stringify(JmFlag)
          , PremisesR: JSON.stringify(JPremisesR), CookieConnection: JSON.stringify(JCookieConnection), CompanyName: JSON.stringify(JCompanyName)
          , CompanyID: JSON.stringify(JCompanyID), CompanyUnit: JSON.stringify(JCompanyUnit), PrmisesID: JSON.stringify(JPrmisesID), UserGroupPremises: JSON.stringify(UserGroupPremises)
      },
      dataType: "json",
      async: false,
      success: function (response) {
          var RetData = response.d;
          var ArrVal = RetData.split('$');
          if (ArrVal[0] == 0) {
              alert("Session Expired.Please Re-Login ...");
              //   logOut();
          }
          else {
              //var PremisesId = $('#MasterDDL_Premisis').find('option:selected').val();
              ////$('#MasterDDL_Premisis').val(ArrVal[1]).find('option:selected');
              //if (PremisesId != ArrVal[1] || JQLoginName != ArrVal[2]) {
              //    location.reload();
              //}


          }

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}


function CreateURL(URL) {
    if (URL != "") {
        if (URL.toString().indexOf("ChangeMasterPage") == -1) {
            if (URL.toString().indexOf("?") != -1) {
                URL = URL ;
            }
            else {
                URL = URL ;
            }
            //if (URL.toString().indexOf("?") != -1) {
            //    URL = URL + "&ChangeMasterPage=true";
            //}
            //else {
            //    URL = URL + "?ChangeMasterPage=true";
            //}
        }
    }
    return URL;
}

