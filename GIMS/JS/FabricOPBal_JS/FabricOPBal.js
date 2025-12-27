var URL = "Default.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    $(function () {
        $(document).on("cut copy paste", "input[type=text]", function (e) {
            e.preventDefault();
        });
    });

    BindBuyer();
    BindProcess();
    BindFabric();
    BindPrint();
    BindColour();
    BindVendor();
    Bindunit();

    $('#DDLFabric').change(function () {
        BindQuality($(this).find('option:selected').val(), 0);
        BindGrid();
    });
    $('#DDLQuality').change(function () {
        var FabId = $('#DDLFabric').find('option:selected').val();
        var Qualityid = $(this).find('option:selected').val();
        BindWidth(FabId, Qualityid, 0);
        BindGrid();
    });
    $("#BtnSave").click(function () {
        if (ValidateSave() == false)
            return;

        $("#BtnSave").hide();
        SaveRecord();
    });
    $("#DDLBuyer").change(function () {
        BindStyle($(this).val(), 0);
        Bind_KeyNumber($(this).find('option:selected').val(), 0);
        BindGrid();
    });
    $("#DDLStyle").change(function () {
        BindGrid();
    });
    $("#DDLProcess").change(function () {
        var PartyType = $("#HPartyType").val();

        if ($(this).find('option:selected').val() == 1) {
            $("#DDLPrint").prop('disabled', true);
            $("#DDLColour").prop('disabled', true);
            $("#DDLPrint").val(0).find('option:selected');
            $("#DDLColour").val(0).find('option:selected');

            if (PartyType == 1)
                $("#HStockType").val('S');
            else
                $("#HStockType").val('J');

        }
        else {
            $("#DDLPrint").prop('disabled', false);
            $("#DDLColour").prop('disabled', false);
            $("#HStockType").val('J');
        }
    });
    $('#DDLKeyNumber').change(function () {
        BindGrid();
    });
    $("#btn_Reset").click(function () {
        ResetControl();
    });
    $("#txtCloseDate").keyup(function () {
        var d = new Date();
        var newYear = d.getUTCFullYear();
        var NewDate = "31-Mar-" + newYear;
        $("#txtCloseDate").val(NewDate);

        BindGrid();
    });
    $("#txtOpDate").keyup(function () {
        var d = new Date();
        var newYear = d.getUTCFullYear();
        var NewDate = "01-Apr-" + newYear;

        $("#txtOpDate").val(NewDate);
        var CloseDate = "31-Mar-" + newYear;
        $("#txtCloseDate").val(CloseDate);

        BindGrid();
    });
    $("#DDLVendor").change(function () {
        BindGrid();
    });

});
function OnLoadMethod(CompCode, Company, Factory, Username, Compname, PartyType, FabType, Ytd_Out_Qty, Ytd_In_Qty) {
    var CurrDate = new Date();
    CurrDate.setDate(1);
    CurrDate.setMonth(3);
    CurrDate.setFullYear(CurrDate.getFullYear());

    var CloseDate = new Date();
    CloseDate.setDate(31);
    CloseDate.setMonth(2);
    CloseDate.setFullYear(CloseDate.getFullYear());
    var d = new Date();
    var newYear = d.getUTCFullYear();
    $('#txtOpDate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function () {
            var DDDF = $(this).val();
            var ArrDDDF = DDDF.split('-');
             newYear = ArrDDDF[2];
            if (newYear.length < 4) {
                var d = new Date();
                newYear = d.getUTCFullYear();
            }
            var NewDate = "01-Apr-" + newYear;

            $(this).val(NewDate);
            var CloseDate = "31-Mar-" + newYear;
            $("#txtCloseDate").val(CloseDate);
            SetYTDQty(newYear)

        }
    }).datepicker("setDate", CurrDate);

    $('#txtCloseDate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function () {
            var DDDF = $(this).val();
            var ArrDDDF = DDDF.split('-');
             newYear = ArrDDDF[2];
            if (newYear.length < 4) {
                var d = new Date();
                newYear = d.getUTCFullYear();
            }

             newYear = "31-Mar-" + newYear;
            $(this).val(newYear);
        }

    }).datepicker("setDate", CloseDate);

    $("#HCompCode").val(CompCode);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);
    $("#HPartyType").val(PartyType);
    $("#HFabType").val(FabType);
    if (FabType == 'F') {
        $("#SpnWidth").show();
        if (PartyType == 1) {
            $("#SpnVendor").show();
            $("#LblMainHeader").text("FABRIC OPENING BALANCE (PARTY) ");
            $("#SpnFabricHead").text('Fabric');
        }
        else {
            $("#SpnVendor").hide();
            $("#LblMainHeader").text("FABRIC OPENING BALANCE ");
        }
    }
    else if (FabType == 'Y') {
        $("#SpnWidth").hide();
        $("#SpnFabricHead").text('Yarn');

        if (PartyType == 1) {
            $("#SpnVendor").show();
            $("#DDLVendor").prop('disabled', false);
            $("#LblMainHeader").text("YARN OPENING BALANCE (PARTY)");
        }
        else {
            $("#SpnVendor").hide();
            $("#DDLVendor").prop('disabled', true);
            $("#LblMainHeader").text("YARN OPENING BALANCE");
        }
    }
    if (PartyType == 1)
        $("#HStockType").val('S');
    else
        $("#HStockType").val('J');
    SetYTDQty(newYear);
    BindGrid();
}
function BindProcess() {
    $('#DDLProcess').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindProcess_Type",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLProcess').append($("<option></option>").attr("value", this.Id).text(this.Process_TypeName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBuyer() {
    $('#DDLBuyer').find('option').remove();
    var CompCode = $("#HCompCode").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: { LoginCompCode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLBuyer').append($("<option></option>").attr("value", this.Id).text(this.Buyer));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindFabric() {
    var FabType = $("#HFabType").val();
    $('#DDLFabric').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindFabricDet",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { FabType: JSON.stringify(FabType) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLFabric').append($("<option></option>").attr("value", this.Id).text(this.FabricName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPrint() {

    $('#DDLPrint').find('option').remove();
    var FilterText = "";//($("#TxtPrint").val() == '-Select-' ? "" : $("#TxtPrint").val());

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPrint",
        contentType: "application/json; charset=utf-8",
        data: { FilterText: JSON.stringify(FilterText) },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var Count = 1;
            $('#DDLPrint').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLPrint').append($("<option></option>").attr("value", this.Id).text(this.PrintName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindColour() {

    $('#DDLColour').find('option').remove();
    var FilterText = ""// ($("#TxtColour").val() == '-Select-' ? "" : $("#TxtColour").val());

    $.ajax(
    {
        type: "GET",
        url: URL + "/BinColour",
        contentType: "application/json; charset=utf-8",
        data: { FilterText: JSON.stringify(FilterText) },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var Count = 1;
            $('#DDLColour').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLColour').append($("<option></option>").attr("value", this.Id).text(this.ColourName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindQuality(FabricId, selVal) {

    $('#DDLQuality').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindQuality",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { Fabric: FabricId },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                if (selVal == this.Id)
                    $('#DDLQuality').append($("<option selected='true'></option>").attr("value", this.Id).text(this.QUALITYName));
                else
                    $('#DDLQuality').append($("<option></option>").attr("value", this.Id).text(this.QUALITYName));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindWidth(FabricId, QualityId, selVal) {

    $('#DDLWidth').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BinWidth",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { Fabric: FabricId, Quality: QualityId },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                if (selVal == this.Widthname)
                    $('#DDLWidth').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Widthname));
                else
                    $('#DDLWidth').append($("<option></option>").attr("value", this.Id).text(this.Widthname));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindVendor() {

    $('#DDLVendor').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindPrefferedSupplier",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLVendor').append($("<option></option>").attr("value", this.Id).text(this.Alias));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle(BuyerId, selVal) {
    $('#DDLStyle').find('option').remove();
    $.ajax(
    {
        async: false,
        type: "GET",
        url: URL + "/BindStyle",
        contentType: "application/json; charset=utf-8",

        data: { BuyerID: BuyerId },
        dataType: "json",
        success: function (response) {

            $('#DDLStyle').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                if (selVal == this.Id)
                    $('#DDLStyle').append($("<option selected='true'></option>").attr("value", this.Id).text(this.StyleNo));
                else
                    $('#DDLStyle').append($("<option></option>").attr("value", this.Id).text(this.StyleNo));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Bind_KeyNumber(BuyerId, Selval) {
    $('#DDLKeyNumber').find('option').remove();
    $.ajax(
    {
        async: false,
        type: "GET",
        url: URL + "/BindKey_Number",
        contentType: "application/json; charset=utf-8",

        data: { BuyerID: BuyerId },
        dataType: "json",
        success: function (response) {
            $('#DDLKeyNumber').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                if (Selval == this.DataId)
                    $('#DDLKeyNumber').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.Datavalue));
                else
                    $('#DDLKeyNumber').append($("<option></option>").attr("value", this.DataId).text(this.Datavalue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Bindunit() {

    $('#DDLUOM').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindUnit",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            var FabType = $("#HFabType").val();
            $.each(response.d, function () {

                if (FabType == 'Y' && this.UNITS == 'KGS') {
                    $('#DDLUOM').append($("<option selected='true'></option>").attr("value", this.id).text(this.UNITS));
                }
                if (FabType == 'F' && this.UNITS == 'MTR') {
                    $('#DDLUOM').append($("<option selected='true'></option>").attr("value", this.id).text(this.UNITS));
                }
                else
                    $('#DDLUOM').append($("<option></option>").attr("value", this.id).text(this.UNITS));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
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
function SaveRecord() {

    var Vendor = $("#DDLVendor").find('option:selected').val();
    var Process = $("#DDLProcess").find('option:selected').text();
    var Fabric = $("#DDLFabric").find('option:selected').val();
    var Print = $("#DDLPrint").find('option:selected').val();
    var Color = $("#DDLColour").find('option:selected').val();
    var Quality = $("#DDLQuality").find('option:selected').val();
    var Width = $("#DDLWidth").find('option:selected').text();
    var UOM = $("#DDLUOM").find('option:selected').val();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Key_Number = $("#DDLKeyNumber").find('option:selected').val();

    var YTDOutQty = $("#TxtYtdOutQty").val();
    var YTDInQty = $("#TxtYtdinQty").val();
    var CloseDate = $("#txtCloseDate").val();
    var CloseBal = $("#txtCloseBal").val();
    var OPDate = $("#txtOpDate").val();
    var OPBal = $("#txtOpBal").val();
    var Rate = $("#txtRate").val();
    var StockType = $("#HStockType").val();

    var CompCode = $("#HCompCode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var FabType = $("#HFabType").val();



    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Vendor:" + JSON.stringify(Vendor) +
                ",Process:" + JSON.stringify(Process) +
                ",Fabric:" + JSON.stringify(Fabric) +
                ",Print:" + JSON.stringify(Print) +
                ",Color:" + JSON.stringify(Color) +
                ",Quality:" + JSON.stringify(Quality) +
                ",Width:" + JSON.stringify(Width) +
                ",UOM:" + JSON.stringify(UOM) +
                ",PurchaseType:" + JSON.stringify(PurchaseType) +
                ",Buyer:" + JSON.stringify(Buyer) +
                ",Style:" + JSON.stringify(Style) +
                ",Key_Number:" + JSON.stringify(Key_Number) +
                ",YTDOutQty:" + JSON.stringify(YTDOutQty) +
                ",YTDInQty:" + JSON.stringify(YTDInQty) +
                ",CloseDate:" + JSON.stringify(CloseDate) +
                ",CloseBal:" + JSON.stringify(CloseBal) +
                ",OPDate:" + JSON.stringify(OPDate) +
                ",OPBal:" + JSON.stringify(OPBal) +
                ",Rate:" + JSON.stringify(Rate) +
                ",StockType:" + JSON.stringify(StockType) +
                ",CompCode:" + JSON.stringify(CompCode) +
                ",Company:" + JSON.stringify(Company) +
                ",Factory:" + JSON.stringify(Factory) +
                ",Username:" + JSON.stringify(Username) +
                ",Compname:" + JSON.stringify(Compname) +
                ",FabType:" + JSON.stringify(FabType) +

            "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record Saved Successfully !');
                BindGrid();
                return;
            }
            else {
                alert("Some Error occur !");
                $("#BtnSave").show();
            }
        }

    });
}
function BindGrid() {
    var Vendor = $("#DDLVendor").find('option:selected').val();
    if (typeof Vendor === "undefined") {
        Vendor = 0;
    }

    var Fabric = $('#DDLFabric').find('option:selected').val();
    if (typeof Fabric === "undefined") {
        Fabric = 0;
    }
    var Print = $('#DDLPrint').find('option:selected').val();
    if (typeof Print === "undefined") {
        Print = 0;
    }

    var Colour = $('#DDLColour').find('option:selected').val();
    if (typeof Colour === "undefined") {
        Colour = 0;
    }
    var Quality = $('#DDLQuality').find('option:selected').val();
    if (typeof Quality === "undefined") {
        Quality = 0;
    }
    var Buyer = $('#DDLBuyer').find('option:selected').val();
    if (typeof Buyer === "undefined") {
        Buyer = 0;
    }
    var Style = $('#DDLStyle').find('option:selected').val();
    if (typeof Style === "undefined") {
        Style = 0;
    }
    var KeyNo = $('#DDLKeyNumber').find('option:selected').val();
    var CompCode = $("#HCompCode").val();
    var OpDate = $("#txtOpDate").val();
    var CloseDate = $("#txtCloseDate").val();
    var FabType = $("#HFabType").val();
    var PartyType = $("#HPartyType").val();

    $('#GrdDetail').jqGrid('GridUnload');

    $("#GrdDetail").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Vendor: Vendor, Fabric: Fabric, Print: Print, Colour: Colour, Quality: Quality, Buyer: Buyer, Style: Style, KeyNo: KeyNo, CompCode: CompCode
            , OpDate: OpDate, CloseDate: CloseDate, FabType: FabType, PartyType: PartyType
        },

        colNames: ['Fabric', 'Print', 'Colour', 'QUALITY', 'Vendor', 'Buyer', 'Style no', 'Key number', 'OP.Bal', 'Ytd In Qty', 'Ytd Out Qty', 'Cl.Bal', 'Purchase Type', 'Process'
          , '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Fabric', index: 'Fabric', align: 'Left', width: 50 },
                    { name: 'Print', index: 'Print', align: 'Left', width: 50 },
                    { name: 'Colour', index: 'Colour', align: 'Left', width: 70 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 60 },
                     { name: 'VendorName', index: 'VendorName', align: 'left', width: 50 },
                    { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 50 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 50 },
                    { name: 'Key_number', index: 'Key_number', align: 'left', width: 50 },

                    { name: 'Op_Bal', index: 'Op_Bal', align: 'right', width: 25 },
                    { name: 'Ytd_In_Qty', index: 'Ytd_In_Qty', align: 'right', width: 25 },
                    { name: 'Ytd_Out_Qty', index: 'Ytd_Out_Qty', align: 'right', width: 25 },
                    { name: 'Cl_Bal', index: 'Cl_Bal', align: 'right', width: 25 },
                    { name: 'PurchaseName', index: 'PurchaseName', align: 'left', width: 25 },
                    { name: 'Process', index: 'Process', align: 'left', width: 25 },

                    { name: 'FabricId', index: 'FabricId', align: 'left', width: 1, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'left', width: 1, hidden: true },
                    { name: 'ColourId', index: 'ColourId', align: 'left', width: 1, hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'left', width: 1, hidden: true },
                    { name: 'Import', index: 'Import', align: 'left', width: 1, hidden: true },
                    { name: 'VendorId', index: 'VendorId', align: 'left', width: 1, hidden: true },
                    { name: 'BuyerID', index: 'BuyerID', align: 'left', width: 1, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'left', width: 1, hidden: true },
                    { name: 'width', index: 'width', align: 'left', width: 1, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 1, hidden: true },
                    { name: 'Cl_date', index: 'Cl_date', align: 'left', width: 1, hidden: true },
                    { name: 'OP_date', index: 'OP_date', align: 'left', width: 1, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'left', width: 1, hidden: true },

        ],

        height: 180,
        width: 970,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids) {
            RowClick(ids);

        },
        gridComplete: function () {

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
function RowClick(RowNO) {
    var FabricId = $('#GrdDetail').jqGrid('getCell', RowNO, 'FabricId');
    var PrintId = $('#GrdDetail').jqGrid('getCell', RowNO, 'PrintId');
    var VendorId = $('#GrdDetail').jqGrid('getCell', RowNO, 'VendorId');
    var Process = $('#GrdDetail').jqGrid('getCell', RowNO, 'Process');
    var ColourId = $('#GrdDetail').jqGrid('getCell', RowNO, 'ColourId');
    var QualityId = $('#GrdDetail').jqGrid('getCell', RowNO, 'QualityId');
    var width = $('#GrdDetail').jqGrid('getCell', RowNO, 'width');
    var UOM = $('#GrdDetail').jqGrid('getCell', RowNO, 'UOM');
    var Import = $('#GrdDetail').jqGrid('getCell', RowNO, 'Import');
    var BuyerID = $('#GrdDetail').jqGrid('getCell', RowNO, 'BuyerID');
    var StyleId = $('#GrdDetail').jqGrid('getCell', RowNO, 'StyleId');
    var Key_number = $('#GrdDetail').jqGrid('getCell', RowNO, 'Key_number');
    var Ytd_In_Qty = $('#GrdDetail').jqGrid('getCell', RowNO, 'Ytd_In_Qty');
    var Ytd_Out_Qty = $('#GrdDetail').jqGrid('getCell', RowNO, 'Ytd_Out_Qty');
    var Cl_Bal = $('#GrdDetail').jqGrid('getCell', RowNO, 'Cl_Bal');
    var Cl_date = $('#GrdDetail').jqGrid('getCell', RowNO, 'Cl_date');
    var OP_date = $('#GrdDetail').jqGrid('getCell', RowNO, 'OP_date');
    var Op_Bal = $('#GrdDetail').jqGrid('getCell', RowNO, 'Op_Bal');
    var Rate = $('#GrdDetail').jqGrid('getCell', RowNO, 'Rate');

    $("#DDLFabric").val(FabricId).find('option:selected');

    $('#DDLProcess option').map(function () {
        if ($(this).text() == Process) return this;
    }).attr('selected', 'selected');


    $("#DDLVendor").val(VendorId).find('option:selected');
    $("#DDLPrint").val(PrintId).find('option:selected');
    $("#DDLColour").val(ColourId).find('option:selected');


    BindQuality(FabricId, QualityId);
    BindWidth(FabricId, QualityId, width);

    $('#DDLUOM option').map(function () {
        if ($(this).text() == UOM) return this;
    }).attr('selected', 'selected');
    $("#DDLPurchaseType").val(Import).find('option:selected');

    $("#DDLBuyer").val(BuyerID).find('option:selected');
    BindStyle(BuyerID, StyleId);

    Bind_KeyNumber(BuyerID, Key_number);

    $("#TxtYtdOutQty").val(Ytd_Out_Qty);
    $("#TxtYtdinQty").val(Ytd_In_Qty);

    Cl_date = Cl_date.replace(' ', '-').replace(' ', '-');
    $("#txtCloseDate").val(Cl_date);
    $("#txtCloseBal").val(Cl_Bal);
    OP_date = OP_date.replace(' ', '-').replace(' ', '-');

    $("#txtOpDate").val(OP_date);
    $("#txtOpBal").val(Op_Bal);
    $("#txtRate").val(Rate);
}
function ResetControl() {
    $("#BtnSave").show();
    $("#DDLFabric").val(0).find('option:selected');
    $("#DDLProcess").val(0).find('option:selected');
    $("#DDLVendor").val(0).find('option:selected');
    $("#DDLPrint").val(0).find('option:selected');
    $("#DDLColour").val(0).find('option:selected');
    $("#DDLWidth").val(0).find('option:selected');
    $("#DDLQuality").val(0).find('option:selected');
    Bindunit();
    // $("#DDLUOM").val(0).find('option:selected');
    $("#DDLPurchaseType").val(0).find('option:selected');
    $("#DDLBuyer").val(0).find('option:selected');
    $("#DDLStyle").val(0).find('option:selected');
    $("#DDLKeyNumber").val(0).find('option:selected');

    $("#TxtYtdOutQty").val(0);
    $("#TxtYtdinQty").val(0);

    $("#txtCloseBal").val(0);

    var CurrDate = new Date();
    CurrDate.setDate(1);
    CurrDate.setMonth(3);
    CurrDate.setFullYear(CurrDate.getFullYear());

    var CloseDate = new Date();
    CloseDate.setDate(31);
    CloseDate.setMonth(2);
    CloseDate.setFullYear(CloseDate.getFullYear());

    $('#txtOpDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", CurrDate);

    $('#txtCloseDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", CloseDate);

    $("#txtOpBal").val(0);
    $("#txtRate").val(0);
}
function ValidateSave() {
    var Vendor = $("#DDLVendor").find('option:selected').val();
    var Process = $("#DDLProcess").find('option:selected').val();
    var Fabric = $("#DDLFabric").find('option:selected').val();
    var Width = $("#DDLWidth").find('option:selected').val();
    var UOM = $("#DDLUOM").find('option:selected').val();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var FabType = $("#HFabType").val();
    var PartyType = $("#HPartyType").val();
    var YtdOutQty = $("#TxtYtdOutQty").val();
    var YtdinQty = $("#TxtYtdinQty").val();
    var CloseDate = $("#txtCloseDate").val();
    var CloseBal = $("#txtCloseBal").val();
    var OpDate = $("#txtOpDate").val();
    var OpBal = $("#txtOpBal").val();
    var Rate = $("#txtRate").val();
    var Widthlen = $("#DDLWidth").find('option').length;

    if (PartyType == 1) {
        if (Vendor == 0) {
            alert('Please select Vendor !');
            return false;
        }
    }
    if (Process == 0) {
        alert('Please select Process !');
        return false;
    }

    if (FabType == 'F') {

        if (Fabric == 0) {
            alert('Please select  Fabric !');
            return false;
        }

        if (Widthlen > 1 && Width == 0) {
            alert('Please select  width !');
            return false;
        }
    }
    else {
        if (Fabric == 0) {
            alert('Please select  Yarn !');
            return false;
        }
    }
    if (UOM == 0) {
        alert('Please select  UOM !');
        return false;
    }
    //if (YtdOutQty == 0 || YtdOutQty == '') {
    //    alert('Please enter  Ytd Out Qty !');
    //    return false;
    //}
    //if (YtdinQty == 0 || YtdinQty == '') {
    //    alert('Please enter  Ytd in Qty !');
    //    return false;
    //}

    if (CloseDate == '') {
        alert('Please select Cl. Date !');
        return false;
    }
    //if (CloseBal == 0 || CloseBal == '') {
    //    alert('Please enter  Cl. Bal !');
    //    return false;
    //}
    if (OpDate == '') {
        alert('Please select  OP. Date!');
        return false;
    }
    if (OpBal == 0 || OpBal == '') {
        alert('Please enter  OP. Bal !');
        return false;
    }

    if (Rate == 0 || Rate == '') {
        alert('Please enter  OP. Rate !');
        return false;
    }

    var Closedate = $('#txtCloseDate').val();
    var ArrDDDF = Closedate.split('-');
    var CYear = ArrDDDF[2];

    var OPdate = $('#txtOpDate').val();
    var ArrDDDF = OPdate.split('-');
    var OYear = ArrDDDF[2];

    if (CYear != OYear) {
        alert('Opening and closing Date must be in same Financial year !');
        return false;
    }

}

function SetYTDQty(FinYear) {

    $.ajax(
    {

        type: "GET",
        url: URL + "/GetYTDQty",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { FinYear: JSON.stringify(FinYear) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {

                $("#TxtYtdOutQty").val(this.YTDOUTQty);
                $("#TxtYtdinQty").val(this.YTDINQty);
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
