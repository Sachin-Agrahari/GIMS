var URL = "Order_ClosingEntry.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var OldSetCount = 1;
var ShortShip = 0;
//RowColor Explain
//0 For  Save 
//2 For  Delete


var myColors = [
    '#8A2BE2', '#5F9EA0', '#008B8B', '#9370DB', '#33CC99', '#1589FF', '#9E7BFF', '#808000', '#1F88A7'
];

$(document).ready(function () {
    ReadyEvent();
});

function OnLoadCallEditMethod(CompCode, Company, Factory, Username, Compname, Key_number, StyleId, Style_Category
    , BuyerId, StyleType, Del_term, SamePremises, StatusUpdation, SShip) {
    if (Key_number == '') {
        alert('Key Number Not Found !');
        return;
    }
    if (StyleId == '' || StyleId == 0) {
        alert('Style not Found !');
        return;
    }
    if (CompCode == '') {
        alert('Session Expired !');
        return;
    }
    if (SamePremises == 0) {
        $("#BtnFinalSave").hide();
    }
    ShortShip = SShip;
    $("#HCompcode").val(CompCode);
    $("#HKey_Number").val(Key_number);
    $("#HStyleId").val(StyleId);
    $("#HStyle_Category").val(Style_Category);
    $("#HStyleType").val(StyleType);

    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);
    $("#HBuyerId").val(BuyerId);
    $("#HDel_term").val(Del_term);
    // $("#HShortShip").val(ShortShip);
    $("#HStatusUpdation").val(StatusUpdation);
    BindHeader();
}

function ReadyEvent() {
    BindOrderClosingGrid();

    $("#BtnFinalSave").click(function () {
        if (validate() == false)
            return;

        $("#Lblmsg").text('Are you sure to save Record ? ');

        $("#DVConfirm").dialog({
            title: "Warning !",
            width: 215,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Confirm": function () {
                    $(this).dialog("close");
                    $("#BtnFinalSave").hide();
                    SaveRecord();
                    $("#HLoseFlag").val(0);
                },
                "Cancel": function () {
                    $(this).dialog("close");

                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


    });
}

function BindHeader() {
    var Key_Number = $("#HKey_Number").val();
    var Style = $("#HStyleId").val();
    var StyleType = $("#HStyleType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetHeaderDetail",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(Key_Number), Style: JSON.stringify(Style), StyleType: JSON.stringify(StyleType) },
            dataType: "json",
            async: true,
            success: function (response) {
                $.each(response.d, function () {
                    $("#LblKey_number").text(Key_Number);
                    $("#LblBuyerName").text(this.Buyer);
                    $("#LblStyle").text(this.Style);
                    $("#LblCurrencyType").text(this.CurrencyType);
                    $("#LblCurrency").text(this.CurrencyType);
                    $("#LblOrderQty").text(this.OrderQty);
                    $("#LblOrderType").text(this.TypeName);


                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindOrderClosingGrid() {
    var KeyNo = $("#HKey_Number").val();
    var StyleId = $("#HStyleId").val();
    ///var ShortShip = $("#HShortShip").val();

    $('#GrdMainOrderClosing').jqGrid('GridUnload')
    $("#GrdMainOrderClosing").jqGrid({
        url: URL + "/BindmainGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNo: KeyNo, StyleId: StyleId, shortShip: ShortShip },
        colNames: ['', 'EDP No', 'PO No.', 'Fabric', 'Print', 'Colour',
            'Quality', 'Desc', 'Qty', 'TYPE', 'Status', 'Shipped Qty', 'Shipped Date', 'Shipped mode', 'Bal.Qty',
            'QC Qty', 'Curr. Rate', 'Shipped Rate', 'Ex-Factory Date', '', ''
        ],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 20, formatter: ChkSelect },
            { name: 'EDPNo', index: 'EDPNo', align: 'left', width: 50 },
            { name: 'PONo', index: 'PONo', align: 'left', width: 50 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 40, hidden: true },
            { name: 'Color', index: 'Color', align: 'left', width: 50, hidden: true },
            { name: 'Quality', index: 'Quality', align: 'left', width: 60 },
            { name: 'Desc', index: 'Desc', align: 'left', width: 40 },
            { name: 'Qty', index: 'Qty', align: 'right', width: 25 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 25 },
            { name: 'Shipp_Status', index: 'Shipp_Status', align: 'left', width: 55, formatter: DDLStatus },
            { name: 'Shipped_Quantity', index: 'Shipped_Quantity', align: 'right', width: 42, formatter: TxtShippedQty },
            { name: 'Shipped_Date', index: 'Shipped_Date', align: 'right', width: 60, formatter: TxtShippedDate },
            { name: 'shipped_mode', index: 'shipped_mode', align: 'left', width: 55, formatter: DDLMode },
            { name: 'BalanceQty', index: 'BalanceQty', align: 'right', width: 35 },
            { name: 'QC_Quantity', index: 'QC_Quantity', align: 'right', width: 35, formatter: TxtQCQuantity },
            { name: 'Curr_Rate', index: 'Curr_Rate', align: 'right', width: 42, formatter: TxtCurr_Rate },
            { name: 'Ship_Rate', index: 'Ship_Rate', align: 'right', width: 38, formatter: TxtShip_Rate },
            { name: 'FIRST_DELIVERY_DATE', index: 'FIRST_DELIVERY_DATE', align: 'left', width: 55 },
            { name: 'Shipp_Status1', index: 'Shipp_Status1', jsonmap: 'Shipp_Status', align: 'left', hidden: true },
            { name: 'ProdQty', index: 'ProdQty', align: 'left', hidden: true }
        ],

        height: 350,
        width: 1100,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        footerrow: true,
        loadComplete: function () {

            var $grid = $("#GrdMainOrderClosing");

            var idDetails = $grid.getDataIDs();

            var colSum = $grid.jqGrid('getCol', 'Qty', false, 'sum');
            $grid.jqGrid('footerData', 'set', { 'Qty': colSum });

            for (var i = 0; i < idDetails.length; i++) {
                var Reccount = i + 1;
                var FIRST_DELIVERY_DATE = $('#GrdMainOrderClosing').jqGrid('getCell', Reccount, 'FIRST_DELIVERY_DATE');

                $('#txtShippedDate-' + Reccount).datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: new Date(FIRST_DELIVERY_DATE),
                });


                //
                //alert(Shipp_Status)
                //$("#DDLStatus-" + Reccount + "  option").filter(function () {

                //    return this.text.toString().trim() == Shipp_Status.toString().trim();
                //}).attr('selected', true);
            }


        },
        onSelectRow: function (ids) {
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
}

function ChkSelect(cellvalue, options, rowObject) {
    var Css = "";
    if (ShortShip == 1) {
        if (rowObject.Shipp_Status.trim() != 'Short Shipped' && rowObject.Shipp_Status.trim() != 'Shipped')
            Css += " disabled=disabled";
        else
            Css += " checked";
    }

    return '<input type="checkbox" id="ChkSelect-' + options.rowId + '" ' + Css + '>';
}

function DDLStatus(cellvalue, options, rowObject) {

    var DDLStatus = "";
    //    var StrOption = "<option value='0'></option> ";
    var StrOption = "";

    if (rowObject.Shipp_Status.trim() == 'Cancelled') {
        StrOption += "<option value='5'>Cancelled</option>";
    }
    else {
        if (rowObject.Shipp_Status.trim() != "Un Shipped" && rowObject.Shipp_Status.trim() != '' && rowObject.Shipp_Status.trim() != 'Partial') {

            StrOption = "<option value='0'>Partial</option> ";
            // StrOption += "<option value='3' selected='selected'>" + rowObject.Shipp_Status + "</option>";
            DDLStatus = "disabled=disabled";

            if (rowObject.Shipp_Status.trim() == 'Shipped')
                StrOption += "<option value='1' selected='selected'>Shipped</option>";
            else
                StrOption += "<option value='1'>Shipped</option>";

            if (rowObject.Shipp_Status.trim() == 'Short Shipped')
                StrOption += "<option value='2' selected='selected'>Short Shipped</option>";
            else
                StrOption += "<option value='2'>Short Shipped</option>";

        }
        else {

            if (rowObject.Shipp_Status.trim() == 'Partial')
                StrOption += "<option value='4' selected='selected'>Partial</option>";

            if (rowObject.Shipp_Status.trim() == 'Un Shipped')
                StrOption += "<option value='3' selected='selected'>Un Shipped</option>";

            if (rowObject.Shipp_Status.trim() == 'Hold')
                StrOption += "<option value='6' selected='selected'>Hold</option>";

            StrOption += "<option value='1'>Shipped</option>";
            StrOption += "<option value='2'>Short Shipped</option>";
        }
    }

    var HStatusUpdation = $("#HStatusUpdation").val();
    if (HStatusUpdation == "1")
        DDLStatus = "";

    if (ShortShip == 1)
        if (rowObject.Shipp_Status.trim() != 'Short Shipped' && rowObject.Shipp_Status.trim() != 'Shipped')
            DDLStatus += " disabled=disabled";

    return '<select id="DDLStatus-' + options.rowId + '"  style="width:70px;" ' + DDLStatus + '>' + StrOption + '</select>';

}

function DDLMode(cellvalue, options, rowObject) {
    var DClass = "";
    if ((rowObject.Shipp_Status.trim() != "Un Shipped" && rowObject.Shipp_Status.trim() != ''
        && rowObject.Shipp_Status.trim() != 'Partial') || (ShortShip == 1 && rowObject.Shipp_Status.trim() != 'Short Shipped' && rowObject.Shipp_Status.trim() != 'Shipped')) {
        DClass = "disabled=disabled";
    }

    var strOption = "";
    strOption = '<option  value="1"></option>';
    if (cellvalue == 'C&F Air')
        strOption += '<option value="2" selected="selected">C&F Air</option>';
    else
        strOption += '<option value="2">C&F Air</option>';
    if (cellvalue == 'Sea')
        strOption += '<option value="3" selected="selected">Sea</option>';
    else
        strOption += '<option value="3">Sea</option>';
    if (cellvalue == 'Air-Sea')
        strOption += '<option value="4" selected="selected">Air-Sea</option>';
    else
        strOption += '<option value="4">Air-Sea</option>';
    if (cellvalue == 'Sea-Air')
        strOption += '<option value="5" selected="selected">Sea-Air</option>';
    else
        strOption += '<option value="5">Sea-Air</option>';
    if (cellvalue == 'By Road')
        strOption += '<option value="6" selected="selected">By Road</option>';
    else
        strOption += '<option value="6">By Road</option>';
    if (cellvalue == 'DMM')
        strOption += '<option value="7" selected="selected">DMM</option>';
    else
        strOption += '<option value="7">DMM</option>';



    return '<select id="DDLMode-' + options.rowId + '"  style="width:70px;"  ' + DClass + '>' + strOption + '</select>';
}

function TxtShippedDate(cellvalue, options, rowObject) {

    var DClass = "";
    if ((rowObject.Shipp_Status.trim() != "Un Shipped" && rowObject.Shipp_Status.trim() != ''
        && rowObject.Shipp_Status.trim() != 'Partial') || (ShortShip == 1 && rowObject.Shipp_Status.trim() != 'Short Shipped' && rowObject.Shipp_Status.trim() != 'Shipped')) {
        DClass = "disabled=disabled";
    }

    if (cellvalue == null)
        cellvalue = "";

    return '<input type="text" class="TxtDate" ' + DClass + ' id="txtShippedDate-' + options.rowId + '" value="' + cellvalue + '"  style="width:60px;font-size:11px;" readonly>';
}

function TxtQCQuantity(cellvalue, options, rowObject) {
    var DClass = "";
    if ((rowObject.Shipp_Status.trim() != "Un Shipped" && rowObject.Shipp_Status.trim() != ''
        && rowObject.Shipp_Status.trim() != 'Partial') || (ShortShip == 1 && rowObject.Shipp_Status.trim() != 'Short Shipped' && rowObject.Shipp_Status.trim() != 'Shipped')) {
        DClass = "disabled=disabled";
    }

    return '<input type="text" id="txtQCQuantity-' + options.rowId + '" ' + DClass + ' value=' + cellvalue + ' class="textNumeric" style="width:40px;" onkeypress="return restrictInput(this, event, integerOnly);">';
}
function TxtCurr_Rate(cellvalue, options, rowObject) {
    var DClass = "";
    if ((rowObject.Shipp_Status.trim() != "Un Shipped" && rowObject.Shipp_Status.trim() != ''
        && rowObject.Shipp_Status.trim() != 'Partial') || (ShortShip == 1 && rowObject.Shipp_Status.trim() != 'Short Shipped' && rowObject.Shipp_Status.trim() != 'Shipped')) {
        DClass = "disabled=disabled";
    }

    return '<input type="text" id="txtCurrRate-' + options.rowId + '" ' + DClass + ' value=' + cellvalue + ' class="textNumeric" style="width:40px;" onkeypress="return restrictInput(this, event, integerOnly);">';
}
function TxtShip_Rate(cellvalue, options, rowObject) {
    var DClass = "";
    if ((rowObject.Shipp_Status.trim() != "Un Shipped" && rowObject.Shipp_Status.trim() != ''
        && rowObject.Shipp_Status.trim() != 'Partial') || (ShortShip == 1 && rowObject.Shipp_Status.trim() != 'Short Shipped')) {
        DClass = "disabled=disabled";
    }

    return '<input type="text" id="txtShipeRate-' + options.rowId + '" ' + DClass + ' value=' + cellvalue + ' class="textNumeric" style="width:40px;" onkeypress="return restrictInput(this, event, integerOnly);" >';
}
function TxtShippedQty(cellvalue, options, rowObject) {
    var DClass = "";
    if ((rowObject.Shipp_Status.trim() != "Un Shipped" && rowObject.Shipp_Status.trim() != ''
        && rowObject.Shipp_Status.trim() != 'Partial') || (ShortShip == 1 && rowObject.Shipp_Status.trim() != 'Short Shipped' && rowObject.Shipp_Status.trim() != 'Shipped')) {
        DClass = "disabled=disabled";
    }

    return '<input type="text" id="txtshippedQty-' + options.rowId + '" ' + DClass + ' value=' + cellvalue + '  class="textNumeric" style="width:40px;" onkeypress="return restrictInput(this, event, integerOnly);">';
}
function SaveRecord() {
    var Grddata = GetGridDataForSave();

    var CompCode = $("#HCompcode").val();
    var Key_number = $("#HKey_Number").val();
    var StyleId = $("#HStyleId").val();
    var Style_Category = $("#HStyle_Category").val();
    var StyleType = $("#HStyleType").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var BuyerId = $("#HBuyerId").val();
    var OrderQty = $("#LblOrderQty").text();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Grddata:" + JSON.stringify(Grddata) + ",CompCode:" + JSON.stringify(CompCode) + ",Key_number:" + JSON.stringify(Key_number) +
            ",StyleId:" + JSON.stringify(StyleId) + ",Style_Category:" + JSON.stringify(Style_Category) + ",StyleType:" + JSON.stringify(StyleType) +
            ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) + ",BuyerId:" + JSON.stringify(BuyerId) + ",ShortShip:" + JSON.stringify(ShortShip)
            + ",OrderQty:" + JSON.stringify(OrderQty) +

            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record Saved successfully ! ');
                BindOrderClosingGrid();
                $("#BtnFinalSave").show();
            }
            else {
                alert('Some error occur please check  ! ');
                $("#BtnFinalSave").show();
            }
            return;
        }
    });
}
function GetGridDataForSave() {
    var GridJdata = new Array();
    var LastIndex = 0;
    var ArrIndex = 0;
    var idDetails = jQuery("#GrdMainOrderClosing").getDataIDs();
    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {
            var CurRowno = j + 1;
            var ch = $('#ChkSelect-' + CurRowno).prop('checked');
            if (ch == true) {

                GridJdata[ArrIndex] = {
                    "EDPNo": $('#GrdMainOrderClosing').jqGrid('getCell', idDetails[j], 'EDPNo')
                    , "PONo": $('#GrdMainOrderClosing').jqGrid('getCell', idDetails[j], 'PONo')
                    , "STYLE": $('#GrdMainOrderClosing').jqGrid('getCell', idDetails[j], 'STYLE')
                    , "FabricID": $('#GrdMainOrderClosing').jqGrid('getCell', idDetails[j], 'FabricID')
                    , "PrintID": $('#GrdMainOrderClosing').jqGrid('getCell', idDetails[j], 'PrintID')
                    , "ColorID": $('#GrdMainOrderClosing').jqGrid('getCell', idDetails[j], 'ColorID')
                    , "QualityID": $('#GrdMainOrderClosing').jqGrid('getCell', idDetails[j], 'QualityID')
                    , "STATUS": $('#DDLStatus-' + CurRowno).find('option:selected').text()
                    , "QCQuantity": $('#txtQCQuantity-' + CurRowno).val()
                    , "ShippedQty": $('#txtshippedQty-' + CurRowno).val()
                    , "ShippedDate": $('#txtShippedDate-' + CurRowno).val()
                    , "ShippedMode": $('#DDLMode-' + CurRowno).find('option:selected').text()
                    , "CurrRate": $('#txtCurrRate-' + CurRowno).val()
                    , "ShippedRate": $('#txtShipeRate-' + CurRowno).val()
                }

                ArrIndex += 1;
            }
        }

    }
    else {
        alert('No record to save !');
        return false;
    }
    return GridJdata;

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

function validate() {
    var idDetails = jQuery("#GrdMainOrderClosing").getDataIDs();
    var CountCheck = 0, prodCount = 0;
    for (var i = 0; i < idDetails.length; i++) {


        var Reccount = i + 1;
        var Status = $("#DDLStatus-" + Reccount).find('option:selected').text();
        var Mode = $("#DDLMode-" + Reccount).find('option:selected').text();
        var ShippedQty = $("#txtshippedQty-" + Reccount).val();
        var QCQuantity = $("#txtQCQuantity-" + Reccount).val();
        var CurrRate = $("#txtCurrRate-" + Reccount).val();
        var ShippedRate = $("#txtShipeRate-" + Reccount).val();
        var ShippedDate = $("#txtShippedDate-" + Reccount).val();

        var StatusUpdation = $("#HStatusUpdation").val();

        var ch = $('#ChkSelect-' + Reccount).prop('checked');

        if (ch == true) {
            CountCheck += 1;
            var OrderQty = $('#GrdMainOrderClosing').jqGrid('getCell', Reccount, 'Qty');
            var BalanceQty = $('#GrdMainOrderClosing').jqGrid('getCell', Reccount, 'BalanceQty');
            var ProdQty = $('#GrdMainOrderClosing').jqGrid('getCell', Reccount, 'ProdQty');
            var EDPNo = $('#GrdMainOrderClosing').jqGrid('getCell', Reccount, 'EDPNo');

            if (ShippedQty != '0' && StatusUpdation == "0") {

                if (Status == 'Un Shipped') {
                    alert('Status can`t be Un Shipped !');
                    return false;
                }
                if (ShippedQty == '' || ShippedQty == '0') {
                    alert('Shipped Qty Can`t be Blank or Zero !');
                    return false;
                }

                if (ShippedQty == '' || ShippedQty == '0') {
                    alert('Shipped Qty Can`t be Blank or Zero !');
                    return false;
                }

                if (parseFloat(ShippedQty) > parseFloat(OrderQty)) {
                    alert('Shipped Qty Can`t be greater than Order Qty !');
                    return false;
                }
                if (ShippedDate == '') {
                    alert('Shipped Date Can`t be Blank!');
                    return false;
                }

                if (Mode == '') {
                    alert('Mode can`t be blank !');
                    return false;
                }

                if (CurrRate.trim() == '' || parseFloat(CurrRate) == 0) {
                    alert('Current rate Can`t be Blank or Zero !');
                    return false;
                }

                if (ShippedRate == '' || parseFloat(ShippedRate) == 0) {
                    alert('Shipped rate Can`t be Blank or Zero !');
                    return false;
                }

            }

            if (parseFloat(QCQuantity) > parseFloat(BalanceQty)) {
                alert('QC  Qty Can`t be greater than Balance Qty !');
                return false;
            }

            if (parseFloat(ProdQty) > 0) {
                prodCount++;
                EDPNo = EDPNo + ",";
            }

        }
    }

    if (prodCount > 0) {
        //    alert('Cutting docket generated against edp' + EDPNo);
    }

    if (CountCheck == 0) {
        alert('No Record To Save ! Please Select at least one record !');
        return false;
    }
}


