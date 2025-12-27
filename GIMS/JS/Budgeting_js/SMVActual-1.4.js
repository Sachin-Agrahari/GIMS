var URL = "SMVUpdationActual.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var NumberWithMinus = /[0-9\._-]/g;

$(document).ready(function () {

    $('#Btnupdate').click(function () {

        var GrdRecord = GetMainGridJsonData();
        if (GrdRecord.length == 0) {
            alert('No record to update, please change any Record !')
            return;
        }
        $('#Lblmsg').text('Are you sure to update ?');

        $("#DvConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            width: 250,
            height: 150,
            position: ['center', 'center'],
            title: 'Confirmation',
            show: 'blind',
            hide: 'blind',
            buttons: {
                "Save": function () {
                    $("#Btnupdate").hide();
                    SaveRecord();
                    $('#DvConfirm').dialog("close");
                },

                "Cancel": function () {
                    $('#DvConfirm').dialog("close");
                    return false;
                }
            },

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });

    $("#TxtglobalSearch").show();
    $('#BtnUpdateEmb').click(function () {

        var RowNo = $("#dvEmbPopup").data('EmbRowNo');
        var EMBROIDERY_MACHINE = parseFloat($('#TxtEMBROIDERYMachine').val().trim() == '' ? 0 : $('#TxtEMBROIDERYMachine').val());
        var EMBROIDERY_HAND = parseFloat($('#TxtEMBROIDERYHAND').val().trim() == '' ? 0 : $('#TxtEMBROIDERYHAND').val());
        var EMBROIDERY_COMPUTER = parseFloat($('#TxtEMBROIDERYCOMPUTER').val().trim() == '' ? 0 : $('#TxtEMBROIDERYCOMPUTER').val());

        var TotalQty = EMBROIDERY_MACHINE + EMBROIDERY_HAND + EMBROIDERY_COMPUTER;

        $('#TextEMBROIDERY_MACHINE-' + RowNo).text(TotalQty);


        $('#GrdBudTable').jqGrid('setCell', RowNo, 'EMBROIDERY_MACHINE', EMBROIDERY_MACHINE);
        $('#GrdBudTable').jqGrid('setCell', RowNo, 'EMBROIDERY_HAND', EMBROIDERY_HAND);
        $('#GrdBudTable').jqGrid('setCell', RowNo, 'EMBROIDERY_COMPUTER', EMBROIDERY_COMPUTER);
        $("#dvEmbPopup").dialog('close');

        $('#Chkselect-' + RowNo).prop('checked', true);
    });
    $('#BtnLock').click(function () {

        var GrdRecord = GetMainGridJsonData();
        if (GrdRecord.length == 0) {
            alert('No record to Lock, please select at least one record. !')
            return;
        }
        $('#Lblmsg').text('Are you sure to Lock ?');

        $("#DvConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            width: 250,
            height: 150,
            position: ['center', 'center'],
            title: 'Confirmation',
            show: 'blind',
            hide: 'blind',
            buttons: {
                "Save": function () {
                    $("#Btnupdate").hide();
                    LockedBudget();
                    $('#DvConfirm').dialog("close");
                },

                "Cancel": function () {
                    $('#DvConfirm').dialog("close");
                    return false;
                }
            },

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });




});

function OnLoadCallEditMethod(CompCode, Company, Factory, Username, Compname) {
    $('#HCompCode').val(CompCode);
    $('#HUsername').val(Username);
    $('#HCompname').val(Compname);


    $('#txtFrom').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", -30);

    $('#txtTo').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#BtnView").click(function () {
        BindGrid('');
    });

    BindGrid('');

    $("#ddlStatus").change(function () {
        var PendingType = $("#ddlStatus").find("option:selected").val();
        if (PendingType == "1") {
            $('#TDButton').css('width', '150px');
            $("#dvShipped").show();
            $("#Btnupdate").hide();
            $("#BtnLock").hide();
        }
        else {
            $("#dvShipped").hide();
            $("#Btnupdate").show();
            $("#BtnLock").show();
            $('#TDButton').css('width', '235px');
        }
        jQuery("#GrdBudTable").jqGrid("clearGridData");

    });

    $("#export").on("click", function () {
        $("#GrdBudTable").jqGrid("exportToExcel", {
            includeLabels: true,
            includeGroupHeader: true,
            includeFooter: true,
            fileName: "jqGridExport.xlsx",
            maxlength: 40 // maxlength for visible string data 
        })
    })

}
function BindGrid(Key_NUmbers) {
    var CompCode = $('#HCompCode').val();
    var PendingType = $("#ddlStatus").find("option:selected").val();

    var FromDate = $('#txtFrom').val()
    var ToDate = $('#txtTo').val()

    $('#GrdBudTable').jqGrid('GridUnload');

    $("#GrdBudTable").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, PendingType: PendingType, Key_NUmbers: Key_NUmbers, FromDate: FromDate, ToDate: ToDate
        },
        colNames: ['', 'Buyer', 'FR Style#', 'Desc.', 'Qty', 'Unit', 'ExFactory Dt', 'Delivery Dt', 'Order Rec.Dt', 'PCD', 'SMV', 'Eff.%', 'IE Target', 'Cutting',
                    'Sewing', 'Embroidery', 'Finishing', 'Washing', 'Packing', 'Other', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                { name: 'ChkBox', index: 'ChkBox', align: 'Left', width: 20, hidden: true },
                { name: 'buyer', index: 'buyer', align: 'Left', width: 140, sortable: true },
                { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 80, sortable: true, formatter: Lbl_STYLENO },
                { name: 'description', index: 'description', align: 'left', width: 60, search: false },
                { name: 'quantity', index: 'quantity', align: 'right', width: 30, search: false },
                { name: 'Unit', index: 'Unit', align: 'left', width: 30, search: false },
                { name: 'ExFactoryDate', index: 'ExFactoryDate', align: 'left', width: 75, search: false },
                { name: 'DeliveryDate', index: 'DeliveryDate', align: 'left', width: 75, search: false },
                { name: 'Order_Rec_Date', index: 'Order_Rec_Date', align: 'left', width: 75, search: false },
                { name: 'PCD', index: 'PCD', align: 'left', width: 75, search: false },
                { name: 'SMV', index: 'SMV', align: 'right', width: 40, hidden: true },
                { name: 'EFF', index: 'EFF', align: 'left', width: 40, formatter: TextEFFQty, hidden: true },
                { name: 'IE_Cost', index: 'IE_Cost', align: 'right', width: 40, search: false, sortable: true, sorttype: 'number' },
                { name: 'CUTTING', index: 'CUTTING', align: 'right', width: 40, search: false, sortable: true, sorttype: 'number' },
                {
                    name: 'SEWING', index: 'SEWING', align: 'right', width: 40, search: false, sortable: true, sorttype: 'number', formatter: TextSEWING
                },
                { name: 'EMBROIDERY', index: 'EMBROIDERY', align: 'right', width: 40, hidden: true },
                { name: 'FINISHING', index: 'FINISHING', align: 'right', width: 40, search: false, sortable: true, sorttype: 'number' },
                { name: 'WASHING', index: 'WASHING', align: 'right', width: 40, search: false, sortable: true, sorttype: 'number' },
                { name: 'PACKING', index: 'PACKING', align: 'right', width: 40, search: false, sortable: true, sorttype: 'number' },
                { name: 'Other', index: 'Other', align: 'left', width: 40, hidden: true },
                { name: 'key_number', index: 'key_number', align: 'left', width: 40, hidden: true },

                { name: 'EMBROIDERY_MACHINE', index: 'EMBROIDERY_MACHINE', align: 'right', width: 40, hidden: true },
                { name: 'EMBROIDERY_HAND', index: 'EMBROIDERY_HAND', align: 'right', width: 40, hidden: true },
                { name: 'EMBROIDERY_COMPUTER', index: 'EMBROIDERY_COMPUTER', align: 'right', width: 40, hidden: true },
                { name: 'Link', index: 'Link', align: 'left', width: 40, formatter: HistoryLink, hidden: true },
                { name: 'Budget_Lock', index: 'Budget_Lock', align: 'left', width: 1, hidden: true },
                { name: 'BuyerID', index: 'BuyerID', align: 'left', width: 1, hidden: true },
                { name: 'Avg_Rate_Nu', index: 'Avg_Rate_Nu', align: 'left', width: 1, hidden: true },
        ],

        height: 450,
        width: 1200,
        rowNum: 20000,
        shrinkToFit: true,
        rowList: [1000, 2000, 3000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        resizeStop: function () {
        },
        loadComplete: function () {
            //jq162('[data-toggle="popover"]').popover({
            //    html: true, delay: { hide: 500 }
            //});


            //jq162(document).on("click", ".Hist_Cutting", function () {
            //    var id = $(this).attr('id');
            //    var CurrRow = id.replace('Link-', '');
            //    OpenWiseHistory(CurrRow, "Cutting");
            //    jq162(this).parents(".popover").popover('hide');
            //});

            //jq162(document).on("click", ".Hist_Sewing", function () {
            //    var id = $(this).attr('id');
            //    var CurrRow = id.replace('Link-', '');
            //    OpenWiseHistory(CurrRow, "Sewing");
            //    jq162(this).parents(".popover").popover('hide');
            //});

            //jq162(document).on("click", ".Hist_Finishing", function () {
            //    var id = $(this).attr('id');
            //    var CurrRow = id.replace('Link-', '');
            //    OpenWiseHistory(CurrRow, "Finishing");
            //    jq162(this).parents(".popover").popover('hide');
            //});
            //jq162(document).on("click", ".Hist_Washing", function () {
            //    var id = $(this).attr('id');
            //    var CurrRow = id.replace('Link-', '');
            //    OpenWiseHistory(CurrRow, "Washing");
            //    jq162(this).parents(".popover").popover('hide');
            //});
            //jq162(document).on("click", ".Hist_Packing", function () {
            //    var id = $(this).attr('id');
            //    var CurrRow = id.replace('Link-', '');
            //    OpenWiseHistory(CurrRow, "Packing");
            //    jq162(this).parents(".popover").popover('hide');
            //});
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

    $("#GrdBudTable").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });


}

function TextEFFQty(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TextEFFQty-' + options.rowId + '" value="' + rowObject.EFF + '" class="GrdTextN" ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);"onclick="select();" onchange="callchangeEvent(this,' + options.rowId + ');">';

    return strRet;
}

function Lbl_STYLENO(cellvalue, options, rowObject) {


    var strRet = '<a   onclick="OpenStyleDet(this,\'' + rowObject.key_number + '\',2,\'' + rowObject.STYLENO + '\');" ><u>' + rowObject.STYLENO + '</u></a>  ';

    return strRet;
}

function TextEFFQty(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TextEFFQty-' + options.rowId + '" value="' + rowObject.EFF + '" class="GrdTextN" ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);"onclick="select();" onchange="callchangeEvent(this,' + options.rowId + ');">';

    return strRet;
}
function TextIE_Cost(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TextIE_Cost-' + options.rowId + '" value="' + rowObject.IE_Cost + '" class="GrdTextN" ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);"onclick="select();" onchange="callchangeEvent(this,' + options.rowId + ');">';

    return strRet;
}
function TextCUTTING(cellvalue, options, rowObject) {
    var Budget_Lock = rowObject.Budget_Lock;
    var _Disabled = "";
    if (Budget_Lock == 1)
        _Disabled = "disabled=disabled";

    var strRet = '';

    strRet = '<input type="text" id="TextCUTTING-' + options.rowId + '" value="' + rowObject.CUTTING + '" class="GrdTextN" ' + _Disabled + '';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);"onclick="select();" onchange="callchangeEvent(this,' + options.rowId + ');" ';
    strRet += '  title="Cost (History)" data-placement="left" data-toggle="popover" data-trigger="focus" data-content="<a href=\'javascript:void(0);\' id=\'Link-' + options.rowId + '\' class=Hist_Cutting ><u>' + rowObject.Hist_Cutting + '</u></a>" />';
    strRet += ' <img src="../images/Log.png" class="CHistory" title="History of Record..." onclick="OpenHistory(\'TextCUTTING-\',' + options.rowId + ',\'CUTTING\');" /> ';

    return strRet;
}
function TextSEWING(cellvalue, options, rowObject) {
    var Budget_Lock = rowObject.Budget_Lock;
    var _Disabled = "";
    if (Budget_Lock == 1)
        _Disabled = "disabled=disabled";


    var strRet = '';
    strRet = ' <input type="text" id="TextSEWING-' + options.rowId + '" value="' + rowObject.SEWING + '" class="GrdTextN" ' + _Disabled + '';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);"onclick="select();" onchange="callchangeEvent(this,' + options.rowId + ');" ';
    strRet += '  title="Cost (History)" data-placement="left" data-toggle="popover" data-trigger="focus" data-content="<a href=\'javascript:void(0);\' id=\'Link-' + options.rowId + '\' class=Hist_Sewing ><u>' + rowObject.Hist_Sewing + '</u></a>" />';
    strRet += ' <img src="../images/Log.png" class="CHistory" title="History of Record..." onclick="OpenHistory(\'TextSEWING-\',' + options.rowId + ',\'SEWING\');" /> ';

    strRet = ' <a  onclick="OpenStyleDet(this,\'' + rowObject.key_number + '\',1,"");" ><u>' + rowObject.SEWING + '</u></a>';

    // strRet += ' <span class="tooltiptext"><table><tr><td>1</td><td>2</td></tr><tr><td>3</td><td>4</td></tr></table></span></div> ';
    return strRet;
}


function OpenStyleDet(Ctrl, KeyNo, type, style) {

    //var KeyNo = $("#LbKey-" + Rowno).text();// $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'Key_Number');

    var page = "";
    if (type == 1)
        page = "/Production/Report/ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + KeyNo + "&Department=Sewing&IE=1&Buyer=&ItemDesc=TEST&Fabric=0&CostShow=0";
    if (type == 2)
        page = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNo + "&StyleId=" + style;

    var width = 900;

    var $dialog = $('<div></div>')
                   .html('<iframe style="border: 0px; " src="' + page + '" width="' + width + 'px" height="100%"></iframe>')
                   .dialog({
                       autoOpen: false,
                       modal: true,
                       height: 670,
                       width: width,
                       title: ""
                   });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}


function TextEMBROIDERY_MACHINE(cellvalue, options, rowObject) {
    var strRet = '';
    var Budget_Lock = rowObject.Budget_Lock;
    var _Disabled = "";
    if (Budget_Lock == 1)
        strRet = '<label  id="TextEMBROIDERY_MACHINE-' + options.rowId + '">' + rowObject.EMBROIDERY_MACHINE + '</label>';
    else
        strRet = '<a href="javascript:void(0);"  id="TextEMBROIDERY_MACHINE-' + options.rowId + '" onclick="OpenEmbPop(' + options.rowId + ');">' + rowObject.EMBROIDERY_MACHINE + '</a>';

    return strRet;
}
function TextFINISHING(cellvalue, options, rowObject) {
    var Budget_Lock = rowObject.Budget_Lock;
    var _Disabled = "";
    if (Budget_Lock == 1)
        _Disabled = "disabled=disabled";

    var strRet = '';
    strRet = '<input type="text" id="TextFINISHING-' + options.rowId + '" value="' + rowObject.FINISHING + '" class="GrdTextN" ' + _Disabled + '';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);"onclick="select();" onchange="callchangeEvent(this,' + options.rowId + ');" ';
    strRet += '  title="Cost (History)" data-placement="left" data-toggle="popover" data-trigger="focus" data-content="<a  href=\'javascript:void(0);\' id=\'Link-' + options.rowId + '\' class=Hist_Finishing ><u>' + rowObject.Hist_Finishing + '</u></a>" />';
    strRet += ' <img src="../images/Log.png" class="CHistory" title="History of Record..." onclick="OpenHistory(\'TextFINISHING-\',' + options.rowId + ',\'FINISHING\');" /> ';

    return strRet;
}
function TextWASHING(cellvalue, options, rowObject) {
    var Budget_Lock = rowObject.Budget_Lock;
    var _Disabled = "";
    if (Budget_Lock == 1)
        _Disabled = "disabled=disabled";

    var strRet = '';
    strRet = '<input type="text" id="TextWASHING-' + options.rowId + '" value="' + rowObject.WASHING + '" class="GrdTextN" ' + _Disabled + '';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);"onclick="select();" onchange="callchangeEvent(this,' + options.rowId + ');" ';
    strRet += '  title="Cost (History)" data-placement="left" data-toggle="popover" data-trigger="focus" data-content="<a href=\'javascript:void(0);\' id=\'Link-' + options.rowId + '\' class=Hist_Finishing ><u>' + rowObject.Hist_Washing + '</u></a>" />';
    strRet += ' <img src="../images/Log.png" class="CHistory" title="History of Record..." onclick="OpenHistory(\'TextWASHING-\',' + options.rowId + ',\'WASHING\');" /> ';
    return strRet;
}
function TextPACKING(cellvalue, options, rowObject) {
    var Budget_Lock = rowObject.Budget_Lock;
    var _Disabled = "";
    if (Budget_Lock == 1)
        _Disabled = "disabled=disabled";

    var strRet = '';
    strRet = '<input type="text" id="TextPACKING-' + options.rowId + '" value="' + rowObject.PACKING + '" class="GrdTextN" ' + _Disabled + ' ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);"onclick="select();" onchange="callchangeEvent(this,' + options.rowId + ');" ';
    strRet += '  title="Cost (History)" data-placement="left" data-toggle="popover" data-trigger="focus" data-content="<a href=\'javascript:void(0);\' ><u>' + rowObject.Hist_Packing + '</u></a>" />';
    strRet += ' <img src="../images/Log.png" class="CHistory" title="History of Record..." onclick="OpenHistory(\'TextPACKING-\',' + options.rowId + ',\'PACKING\');" /> ';
    return strRet;
}
function HistoryLink(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<a href="javascript:void(0);" id="AHistoryLink-' + options.rowId + '" onclick="OpenHistory(this,' + options.rowId + ',"");">History</a>';
    return strRet;
}
function SaveRecord() {
    var CompCode = $('#HCompCode').val();
    var Username = $('#HUsername').val();
    var Compname = $('#HCompname').val();

    var GridMaindata = GetMainGridJsonData();
    var Mode = 0;

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
              ",CompCode:" + JSON.stringify(CompCode) +
              ",Username:" + JSON.stringify(Username) +
              ",Compname:" + JSON.stringify(Compname) +

             "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var MainRet = response.d;
            alert('Record saved successfully !');
            $("#Btnupdate").show();
        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}
function GetMainGridJsonData() {

    var GrdName = 'GrdBudTable';
    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();

    var Countarr = 0;
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = idDetails[j];
        if ($('#Chkselect-' + CurrRow).prop('checked')) {

            GridJdata[Countarr] = {

                "key_number": $('#' + GrdName).jqGrid('getCell', CurrRow, 'key_number')
                , "EFFQty": $('#TextEFFQty-' + CurrRow).val()
                , "IE_Cost": $('#TextIE_Cost-' + CurrRow).val()
                , "CUTTING": $('#TextCUTTING-' + CurrRow).val()
                , "SEWING": $('#TextSEWING-' + CurrRow).val()
                , "EMBROIDERY": $('#TextEMBROIDERY_MACHINE-' + CurrRow).val()
                , "FINISHING": $('#TextFINISHING-' + CurrRow).val()
                , "WASHING": $('#TextWASHING-' + CurrRow).val()
                , "PACKING": $('#TextPACKING-' + CurrRow).val()
                , "EMBROIDERY_MACHINE": $('#' + GrdName).jqGrid('getCell', CurrRow, 'EMBROIDERY_MACHINE')
                , "EMBROIDERY_HAND": $('#' + GrdName).jqGrid('getCell', CurrRow, 'EMBROIDERY_HAND')
                , "EMBROIDERY_COMPUTER": $('#' + GrdName).jqGrid('getCell', CurrRow, 'EMBROIDERY_COMPUTER')

            }
            Countarr += 1;
        }
    }
    return GridJdata;
}
function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {
    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        if ($('#checkboxFormatterStyleMaster-' + CurrRow).is(":checked")) {
            var StyleID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
            var BuyerID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'BuyerID');
            var ShippedStatus = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'ShippedStatus');



            if (ShippedStatus == "Shipped") {
                $("#Btnupdate").hide();
                $("#ddlStatus").val(1).find("option:selected");
            }
            else {
                $("#Btnupdate").show();
                $("#ddlStatus").val(0).find("option:selected");
            }
            BindGrid(Key_NUmbers);
            break;
        }
    }
}

function OpenWiseHistory(RowNo, Type) {

    $("#dvHistoryReport").html('');

    var key_number = $('#GrdBudTable').jqGrid('getCell', RowNo, 'key_number');
    var BuyerID = $('#GrdBudTable').jqGrid('getCell', RowNo, 'BuyerID');
    var description = $('#GrdBudTable').jqGrid('getCell', RowNo, 'description');
    var Avg_Rate_Nu = $('#GrdBudTable').jqGrid('getCell', RowNo, 'Avg_Rate_Nu');
    var quantity = $('#GrdBudTable').jqGrid('getCell', RowNo, 'quantity');
    $.ajax({
        type: "POST",
        url: URL + "/WiseHistory",
        dataType: 'json',
        async: false,
        data: "{ Key_number:" + JSON.stringify(key_number) + ",Type:" + JSON.stringify(Type) + ",description:" + JSON.stringify(description)
            + ",BuyerID:" + JSON.stringify(BuyerID) + ",Avg_Rate_Nu:" + JSON.stringify(Avg_Rate_Nu) + ",quantity:" + JSON.stringify(quantity) + " }",
        contentType: "application/json; charset=utf-8",
        success: function (response) {

            $("#dvHistoryReport").html(response.d);
            if (Type == "") {
                $("#dvHistoryPopup").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: true,
                    resizable: false,
                    width: 600,
                    height: 400,
                    position: ['center', 'center'],
                    title: 'History'
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue")
                    .css("padding-left", "15px").css("font-family", "Calibri");
            }
            else {
                $("#dvHistoryPopup").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: true,
                    resizable: false,
                    width: 600,
                    height: 400,
                    position: ['center', 'center'],
                    title: key_number + ' ' + description + ' (' + quantity + ')'
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue")
                  .css("padding-left", "15px").css("font-family", "Calibri");
            }

        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }
    });

}

function OpenHistory(Ctrl, RowNo, Type) {
    var CurrQty = $('#' + Ctrl + RowNo).val();
    $("#dvHistoryReport").html('');

    var key_number = $('#GrdBudTable').jqGrid('getCell', RowNo, 'key_number');
    var description = $('#GrdBudTable').jqGrid('getCell', RowNo, 'description');

    $.ajax({
        type: "POST",
        url: URL + "/HistoryBudgeting",
        dataType: 'json',
        async: false,
        data: "{ Key_number:" + JSON.stringify(key_number) + ",Type:" + JSON.stringify(Type) + ",CurrQty:" + JSON.stringify(CurrQty) + ",description:" + JSON.stringify(description) + " }",
        contentType: "application/json; charset=utf-8",
        success: function (response) {

            $("#dvHistoryReport").html(response.d);
            if (Type == "") {
                $("#dvHistoryPopup").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: true,
                    resizable: false,
                    width: 600,
                    height: 400,
                    position: ['center', 'center'],
                    title: 'History'
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue")
                    .css("padding-left", "15px").css("font-family", "Calibri");
            }
            else {
                $("#dvHistoryPopup").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: true,
                    resizable: false,
                    width: 950,
                    height: 400,
                    position: ['center', 'center'],
                    title: key_number + ' ' + description
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue")
                  .css("padding-left", "15px").css("font-family", "Calibri");
            }

        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }
    });

}
function OpenEmbPop(RowNo) {

    var EMBROIDERY_MACHINE = $('#GrdBudTable').jqGrid('getCell', RowNo, 'EMBROIDERY_MACHINE');
    var EMBROIDERY_HAND = $('#GrdBudTable').jqGrid('getCell', RowNo, 'EMBROIDERY_HAND');
    var EMBROIDERY_COMPUTER = $('#GrdBudTable').jqGrid('getCell', RowNo, 'EMBROIDERY_COMPUTER');

    $('#TxtEMBROIDERYMachine').val(EMBROIDERY_MACHINE);
    $('#TxtEMBROIDERYHAND').val(EMBROIDERY_HAND);
    $('#TxtEMBROIDERYCOMPUTER').val(EMBROIDERY_COMPUTER);
    $("#dvEmbPopup").data('EmbRowNo', RowNo);

    $("#dvEmbPopup").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 350,
        height: 200,
        position: ['center', 'center'],
        title: 'Embroidery',
        show: 'blind',
        hide: 'blind',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if (character == '.')
    //  return false;

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //var count = (myfield.value.toString().match(/./g) || []).length;
    //if (count > 1 && character == '.')
    //    return false;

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
function callchangeEvent(Ctrl, ROwno) {
    $('#Chkselect-' + ROwno).prop('checked', true);
}
function LockedBudget() {
    var CompCode = $('#HCompCode').val();
    var Username = $('#HUsername').val();
    var Compname = $('#HCompname').val();

    var GridMaindata = GetMainGridJsonData();
    var Mode = 0;

    $.ajax({
        type: 'POST',
        url: URL + "/_LockedBudget",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
              ",CompCode:" + JSON.stringify(CompCode) +
              ",Username:" + JSON.stringify(Username) +
              ",Compname:" + JSON.stringify(Compname) +

             "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var MainRet = response.d;
            alert('Record saved successfully !');
            $("#Btnupdate").show();
        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}