var URL = "MisIssue.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {

    $("#btnPrint").hide();
    $("#BtnNew").click(function () {

        $("#btnPrint").hide();
        $("#btn_Save").show();
        $(this).removeClass('Button');
        $(this).addClass('ButtonActive');

        $("#btn_Edit").removeClass('ButtonActive');
        $("#btn_Edit").addClass('Button');

        $("#DDLVendor").val(0).find('option:selected');

        $('#TxtChallanDate').datepicker({
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "0");
        $("#GrdIssueChallan").jqGrid("clearGridData");

        $("#txtTCS_Per").val(0);
        $("#txtTCS_Value").val(0);

        $("#TxtShowTotalAmount").val(0);
        $("#TxtShowGSTAmount").val(0);
        $("#TxtShowTCSAmount").val(0);
        $("#TxtShowGrandAmount").val(0);

        GenerateChallan();
    });
    $("#BtnAdd").click(function () {

        var party = $("#DDLVendor").find("option:selected").val();
        if (party == "0") {
            alert("Please Select Party")
            return;
        }

        $("#DialogAddItem").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            height: 180,
            width: 350,
            title: "Add Items"

        });


    });
    $("#btn_Edit").click(function () {
        $(this).removeClass('Button');
        $(this).addClass('ButtonActive');

        $("#BtnNew").removeClass('ButtonActive');
        $("#BtnNew").addClass('Button');

        BindChallanNo();
        $("#DVAddGRNItemPopUpEdit").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            height: 450,
            width: 750,
            id: 'DialogAddItemPopup',
            title: "Edit Items"

        });


    });
    $('#DDLMetarial').change(function () {
        $("#txtMetarial").val($(this).find('option:selected').text());
    });
    $('#DDLUOM').change(function () {
        $("#txtUOM").val($(this).find('option:selected').text());
    });
    $("#BtnAddMore").click(function () {
        AddItemGrid(0);
        ReplicateTCS(0);
        //CalcTCS();
    });
    $("#DDLGSTPer").change(function () {
        var Rate = 0;
        var CurrentQty = 0;

        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        Rate = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Rate');
        CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Qty');

        var TaxPer = $(this).find('option:selected').val();
        var totalVal = 0;
        if (TaxPer != 0) {
            totalVal = (parseFloat(CurrentQty) + parseFloat((CurrentQty * Rate) / TaxPer)).toFixed(3);
        }

        $("#TxtTotalValue").val(totalVal);


    });
    BindGSTDetails();
    $("#BtnAddGSTDetail").click(function () {

        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        var GSTPer = $("#DDLGSTPer").find('option:selected').val();
        var TotalValue = parseFloat($("#TxtTotalValue").val());
        var HSNCode = $("#TxtHSNCode").val();
        var SACCode = $("#TxtSACCode").val();

        if (GSTPer == '') {
            alert('Please Selct GST%');
            return false;
        }

        if (HSNCode == '' && SACCode == '') {
            alert('Please Enter HSN Code or SAC Code !');
            return false;
        }

        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'GSTPer', GSTPer);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'TotalValue', TotalValue);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'HSNCode', HSNCode);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'SACCode', SACCode);
        $("#AGSTdet" + RowNo).text(GSTPer);
        $("#DvDialogGST").dialog('close');

        ReplicateTCS(RowNo)
        //  CalcTCS();

    });
    $("#btn_Save").click(function () {
        var TaxInvoice = $("#DDLTaxInvoice").find('option:selected').val();

        if (TaxInvoice == 'Y' && ValidateSave() == false)
            return;

        SaveRecord();
    });
    $("#DDLEditChallan").change(function () {
        $("#txtEditChallan").val($(this).find('option:selected').text());
        BindSearchEdiGrid();
    });
    $("#txtEditChallan").bind('keypress', function (e) {
        if (e.which == 13) {
            BindSearchEdiGrid();
        }
    });
    $("#btnPrint").click(function () {
        printChallan();
    });
    $("#btnEditt").click(function () {
        var idDetails = jQuery("#GrdBGrdSearchEdit").getDataIDs();
        var chkChecked = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];
            if ($('#ckbSelect' + CurrRow).prop('checked') == true) {
                chkChecked = 1;
                var ChallanNo = $('#GrdBGrdSearchEdit').jqGrid('getCell', CurrRow, 'ChallanNo');
                var ChallanDt = $('#GrdBGrdSearchEdit').jqGrid('getCell', CurrRow, 'ChallanDt');
                var Tax_Invoice_No = $('#GrdBGrdSearchEdit').jqGrid('getCell', CurrRow, 'Tax_Invoice_No');
                var Vendor = $('#GrdBGrdSearchEdit').jqGrid('getCell', CurrRow, 'Vendor');

                $("#DDLVendor").val(Vendor).find('option:selected');
                $("#DDLTaxInvoice").val(Tax_Invoice_No).find('option:selected');
                $("#TxtChallanDate").val(ChallanDt);
                $("#LblChallanNo").text(ChallanNo);

                BindEdiGrid(ChallanNo);
                $("#DVAddGRNItemPopUpEdit").dialog('close');
                $("#btn_Save").val('Update');
                $("#btnPrint").show();
                break;
            }

        }
        if (chkChecked == 0) {
            alert('Select at least one record from grid !');
            return;
        }

    });
    $("#txtMetarial").bind('click', function () {
        ExpandDropdown("#DDLMetarial", "#txtMetarial", 'Metarial');
    });
    $("#txtMetarial").bind('keyup', function () {
        ExpandDropdown("#DDLMetarial", "#txtMetarial", 'Metarial');
        BindMetarial();
    });
    $("#txtUOM").bind('click', function () {
        ExpandDropdown("#DDLUOM", "#txtUOM", 'UOM');
    });
    $("#txtUOM").bind('keyup', function () {
        BindUOM();
        ExpandDropdown("#DDLUOM", "#txtUOM", 'UOM');
    });
    $("#DDLVendor").change(function () {
        GenerateChallan();

        var CompCode = $("#HCompcode").val();
        var party = $("#DDLVendor").find("option:selected").val();
        var Date = $("#TxtChallanDate").val();
        var FormType = "ACC_MIS_ISSUE";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "btn_Save");

    });
    $("#TxtTCSPer").blur(function () {
        //CalcTCS();
        ReplicateTCS(0)
    })

});
function printChallan() {
    var page = "";
    var CompCode = $("#HCompcode").val();
    var ChallanNo = $("#LblChallanNo").text();
    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=A&Compcode=" + CompCode + "&ReportName=Accessory&Option=1&Landscape=L";

    window.open(page, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}
function OnLoadCallEditMethod(CompCode, MatType, LoginName, CompName, IPAddress, CompID, Date1, Date2) {
    $("#HCompcode").val(CompCode);
    $("#HMatType").val(MatType);
    $("#HLoginName").val(LoginName);
    $("#HCompname").val(CompName);
    $("#HIPAddress").val(IPAddress);
    $("#HComPID").val(CompID);

    $('#TxtChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $('#TxtChallanDate').val(Date1);

    $('#txtFDate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,

    }).datepicker("setDate", "-10D");

    $('#txtTDate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
    }).datepicker("setDate", "0");

    $('#txtTDate').val(Date1);
    $('#txtFDate').val(Date2);

    GenerateChallan();
    BindLocalGrid();
    BindVendor('O');
    BindMetarial();
    BindUOM();
    $("#BtnNew").removeClass('Button');
    $("#BtnNew").addClass('ButtonActive');

    $("#btn_Edit").removeClass('ButtonActive');
    $("#btn_Edit").addClass('Button');

}
function GenerateChallan() {

    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Process = "Process";
    var Party = $("#DDLVendor").find('option:selected').val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateChallan",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Process:" + JSON.stringify(Process) + ",MatType:" + JSON.stringify(MatType) + ",Party:" + JSON.stringify(Party)
            + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblChallanNo").text(response.d);
        }
    });
}
function BindVendor(Type) {

    var Status = $("#DDLStatus").find("Option:selected").val();
    var CompCode = $("#HCompcode").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",

        contentType: "application/json; charset=utf-8",
        data: {
            Status: JSON.stringify(Status), Compcode: JSON.stringify(CompCode), Type: JSON.stringify(Type)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLVendor').find('option').remove();
            $('#DDLVendor').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLVendor').append($("<option></option>").attr("value", this.PID).text(this.Vendor));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindMetarial() {
    var Material = $("#txtMetarial").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMetarial",

        contentType: "application/json; charset=utf-8",
        data: { Material: JSON.stringify(Material) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLMetarial').find('option').remove();
            $('#DDLMetarial').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLMetarial').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindUOM() {

    var FilterUOM = $("#txtUOM").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindUOM",
        contentType: "application/json; charset=utf-8",
        data: { FilterUOM: JSON.stringify(FilterUOM) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLUOM').find('option').remove();
            $('#DDLUOM').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLUOM').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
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
function BindLocalGrid() {

    $('#GrdIssueChallan').jqGrid('GridUnload');

    jQuery("#GrdIssueChallan").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Metarial', 'UOM', 'Rate', 'Qty'
                  , 'GST<br/><input type="checkbox" onclick="CopyGST(event,this)" />', 'Remark', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Metarial', index: 'Metarial', align: 'Left', width: 150 },
                    { name: 'UOM', index: 'UOM', align: 'Left', width: 50 },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 40 },
                    { name: 'Qty', index: 'Qty', align: 'right', width: 50 },
                    { name: 'GSTDet', index: 'GSTDet', align: 'center', width: 25, formatter: AGSTDet },
                    { name: 'Remark', index: 'Remark', align: 'right', width: 200 },
                    { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },
                    { name: 'MetarialId', index: 'MetarialId', align: 'Left', width: 1, hidden: true },
                    { name: 'UOMId', index: 'UOMId', align: 'Left', width: 1, hidden: true },
                    { name: 'Delete', index: 'Delete', align: 'right', width: 25, formatter: LnkDelete },
                      { name: 'TCS_Value', index: 'TCS_Value', align: 'Left', width: 1, hidden: true },

        ],
        height: 350,
        width: 1050,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

        },
    });
}
function AGSTDet(cellvalue, options, rowObject) {

    if (rowObject.GSTPer == '0')
        return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">GST</a>';
    else
        return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">' + rowObject.GSTPer + '</a>';

}
function AddItemGrid(EventType) {
    if ($('#DDLMetarial').find('option:selected').val() == "0") {
        alert("Select Material");
        return;
    }
    if ($('#DDLUOM').find('option:selected').val() == "0") {
        alert("Select UOM");
        return;
    }
    var GridJdata = new Array();

    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        GridJdata[Arrindex] = {
            Metarial: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Metarial')
                , UOM: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM')
                , Rate: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Rate')
                , Qty: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Qty')
                , GSTPer: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer')
                , TotalValue: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalValue')
                , HSNCode: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode')
                , SACCode: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode')
                , MetarialId: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'MetarialId')
                , UOMId: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOMId')
                , Remark: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Remark')
                , TCS_Value: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TCS_Value')

        }

        Arrindex += 1;

    }
    if (EventType == 0) {

        GridJdata[Arrindex] = {
            Metarial: $('#DDLMetarial').find('option:selected').text()
                , UOM: $('#DDLUOM').find('option:selected').text()
                , Rate: $('#TxtRate').val()
                , Qty: $('#TxtQty').val()
                , GSTPer: 0
                , TotalValue: ""
                , HSNCode: ""
                , SACCode: ""
                , MetarialId: $('#DDLMetarial').find('option:selected').val()
                , UOMId: $('#DDLUOM').find('option:selected').val()
                , Remark: $('#txtRemark').val()
                , TCS_Value: 0
        }
    }

    $("#GrdIssueChallan").jqGrid("clearGridData");
    var RecCount = 0;
    for (var i = 0; i <= GridJdata.length; i++) {
        RecCount += 1;
        jQuery("#GrdIssueChallan").jqGrid('addRowData', RecCount, GridJdata[i]);
    }


    //  return GridJdata;


}
function BindGSTDetails() {
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindGSTPer",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: true,
            success: function (response) {
                $('#DDLGSTPer').find('option').remove();

                $.each(response.d, function () {
                    $('#DDLGSTPer').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function OpenGSTDet(RowNo) {
    // ROwHighLighted(RowNo);

    var Rate = 0;
    var CurrentQty = 0;

    Rate = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Rate');
    CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Qty');


    if (Rate == 0) {
        alert('Please Enter Rate !');
        return false;
    }
    if (CurrentQty == '' || CurrentQty == '0') {
        alert('Please Enter Qty to Rec.  !');
        return false;
    }

    var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer');
    var TotalValue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalValue');
    var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'HSNCode');
    var SACCode = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SACCode');
    var Remark = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Remark');


    var totalVal = 0;

    if (GSTPer != 0) {
        totalVal = parseFloat(CurrentQty) + parseFloat(((CurrentQty * Rate) / GSTPer).toFixed(3));
    }

    $("#DDLGSTPer").val(GSTPer).find('option:selected');
    $("#TxtTotalValue").val(totalVal);
    $("#TxtHSNCode").val(HSNCode);
    $("#TxtSACCode").val(SACCode);
    $("#txtRemark").val(Remark);


    $("#DvDialogGST").data('CurrGSTRowNo', RowNo);

    $("#DvDialogGST").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 200,
        width: 250,
        title: "GST Details"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function ValidateGST() {
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var CheckGSTPer = 1;
    var CheckHSNCode = 1;
    var CheckSACCode = 1;


    var CurrRow = 0;
    for (var j = 0; j < idDetails.length; j++) {
        CurrRow = idDetails[j];

        var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer');
        var TotalValue = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalValue');
        var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');
        var SACCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode');

        if (GSTPer == '') {
            CheckGSTPer = 0;
            break;
        }

        if (HSNCode == '' || HSNCode == '0') {
            CheckHSNCode = 0;
            break;
        }

        if (SACCode == '' || SACCode == '0') {
            CheckSACCode = 0;
            break;
        }

    }

    if (CheckGSTPer == 0) {
        alert('Enter GST % !');
        $("#DvDialogGST").data('CurrGSTRowNo', CurrRow);
        OpenGSTDet(CurrRow);

        return false;

    }


    if (CheckHSNCode == 0 && CheckSACCode == 0) {
        alert('Enter HSN or SAC Code!');
        $("#DvDialogGST").data('CurrGSTRowNo', CurrRow);
        OpenGSTDet(CurrRow);
        return false;
    }


}
function CopyGST(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var FGSTPer = $('#GrdIssueChallan').jqGrid('getCell', 1, 'GSTPer');
    var FTotalValue = $('#GrdIssueChallan').jqGrid('getCell', 1, 'TotalValue');
    var FHSNCode = $('#GrdIssueChallan').jqGrid('getCell', 1, 'HSNCode');
    var FSACCode = $('#GrdIssueChallan').jqGrid('getCell', 1, 'SACCode');

    var FCurrGSTPer = $("#AGSTdet1").text();


    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'GSTPer', FGSTPer);
        $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'TotalValue', FTotalValue);
        $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'HSNCode', FHSNCode);
        $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'SACCode', FSACCode);
        $("#AGSTdet" + CurrRow).text(FCurrGSTPer);

    }

}
function SaveRecord() {
    var GridJdata = GetGridValue();
    var JCompCode = $("#HCompcode").val();
    var TaxtInvoice = $("#DDLTaxInvoice").find('option:selected').val();
    var Vendor = $("#DDLVendor").find('option:selected').val();
    var ChallanNO = $("#LblChallanNo").text();
    var challanDate = $("#TxtChallanDate").val();
    var EwayBillNo = $("#txtEwayBillNo").val();
    var Status = $("#DDLStatus").find('option:selected').text();

    var MatType = $("#HMatType").val();
    var LoginName = $("#HLoginName").val();
    var CompName = $("#HCompname").val();
    var CompID = $("#HComPID").val();
    var SaveEdit = $("#btn_Save").val();

    var TCS_Per = $("#TxtTCSPer").val();
    //  var TCS_Value = $("#txtTCS_Value").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",CompCode:" + JSON.stringify(JCompCode) +
                ",Vendor:" + JSON.stringify(Vendor) + ",TaxtInvoice:" + JSON.stringify(TaxtInvoice) +
                ",ChallanNO:" + JSON.stringify(ChallanNO) + ",challanDate:" + JSON.stringify(challanDate) + ",Status:" + JSON.stringify(Status) +
                ",MatType:" + JSON.stringify(MatType) + ",LoginName:" + JSON.stringify(LoginName) + ",CompName:" + JSON.stringify(CompName) +
                ",CompID:" + JSON.stringify(CompID) + ",SaveEdit:" + JSON.stringify(SaveEdit) + ",EwayBillNo:" + JSON.stringify(EwayBillNo) +
                ",TCS_Per:" + JSON.stringify(TCS_Per) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                printChallan();
                alert("Record saved successfully !");
            }
            else {
                alert("Some Error occur !");
            }
        }

    });
}
function GetGridValue() {
    var GridJdata = new Array();

    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        GridJdata[Arrindex] = {
            Metarial: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Metarial')
                , UOM: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM')
                , Rate: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Rate')
                , Qty: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Qty')
                , GSTPer: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer')
                , TotalValue: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalValue')
                , HSNCode: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode')
                , SACCode: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode')
                , MetarialId: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'MetarialId')
                , UOMId: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOMId')
                , Remark: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Remark')
                , TCS_Value: $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TCS_Value')
        }

        Arrindex += 1;
    }
    return GridJdata;
}
function BindSearchEdiGrid() {
    var Challanno = $("#txtEditChallan").val();
    var JCompCode = $("#HCompcode").val();

    $('#GrdBGrdSearchEdit').jqGrid('GridUnload');

    $("#GrdBGrdSearchEdit").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challanno: Challanno, Type: 0, CompCode: JCompCode },
        colNames: ['', 'ChallanNo', 'Metarial', 'UOM', 'Rate', 'Qty'
                   , '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Check_Box', index: 'Check_Box', editable: false, width: 25, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'ChallanNo', index: 'ChallanNo', align: 'Left', width: 80 },
                    { name: 'Metarial', index: 'Metarial', align: 'Left', width: 100 },
                    { name: 'UOM', index: 'UOM', align: 'Left', width: 60 },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 100 },
                    { name: 'Qty', index: 'Qty', align: 'right', width: 60 },
                    { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },
                    { name: 'MetarialId', index: 'MetarialId', align: 'Left', width: 1, hidden: true },
                    { name: 'UOMId', index: 'UOMId', align: 'Left', width: 1, hidden: true },
                    { name: 'ChallanDt', index: 'ChallanDt', align: 'Left', width: 1, hidden: true },
                    { name: 'Tax_Invoice_No', index: 'Tax_Invoice_No', align: 'Left', width: 1, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'Left', width: 1, hidden: true }
        ],
        height: 320,
        width: 700,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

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
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="radio" id="ckbSelect' + options.rowId + '"  class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
}
function BindEdiGrid(Challanno) {

    var JCompCode = $("#HCompcode").val();

    $('#GrdIssueChallan').jqGrid('GridUnload');
    $("#GrdIssueChallan").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challanno: Challanno, Type: 1, CompCode: JCompCode },
        colNames: ['Metarial', 'UOM', 'Rate', 'Qty', 'GST<br/><input type="checkbox" onclick="CopyGST(event,this)" />', 'Remark'
                   , '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Metarial', index: 'Metarial', align: 'Left', width: 150 },
                    { name: 'UOM', index: 'UOM', align: 'Left', width: 40 },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 30 },
                    { name: 'Qty', index: 'Qty', align: 'right', width: 50 },
                    { name: 'GSTDet', index: 'GSTDet', align: 'center', width: 25, formatter: AGSTDet },
                    { name: 'Remark', index: 'Remark', align: 'Left', width: 200 },
                    { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },
                    { name: 'MetarialId', index: 'MetarialId', align: 'Left', width: 1, hidden: true },
                    { name: 'UOMId', index: 'UOMId', align: 'Left', width: 1, hidden: true },
                    { name: 'Delete', index: 'Delete', align: 'right', width: 25, formatter: LnkDelete },
                    { name: 'Tax_Invoice_No', index: 'Tax_Invoice_No', align: 'Left', width: 1, hidden: true },
                    { name: 'TCS_Per', index: 'TCS_Per', align: 'Left', width: 1, hidden: true },
                    { name: 'TCS_Value', index: 'TCS_Value', align: 'Left', width: 1, hidden: true },
        ],

        height: 350,
        width: 1050,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var Tax_Invoice_No = $('#GrdIssueChallan').jqGrid("getCell", 1, 'Tax_Invoice_No');
            if (Tax_Invoice_No != "") {
                $("#btn_Save").hide();
            }
            else
                $("#btn_Save").show();

            var TCS_Per = $('#GrdIssueChallan').jqGrid("getCell", 1, 'TCS_Per');
            // var TCS_Value = $('#GrdIssueChallan').jqGrid("getCell", 1, 'TCS_Value');

            $("#TxtTCSPer").val(TCS_Per);
            //  $("#txtTCS_Value").val(TCS_Value);
            ReplicateTCS(0);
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
function LnkDelete(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0);" id="Adelete-' + options.rowId + '" onclick="DeleteCurrentRow(' + options.rowId + ');">Delete</a>';
}
function BindChallanNo() {
    var FDate = $('#txtFDate').val();
    var TDate = $('#txtTDate').val();
    var JCompCode = $("#HCompcode").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindEditChallanNO",
        contentType: "application/json; charset=utf-8",
        data: { FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate), compcode: JSON.stringify(JCompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLEditChallan').find('option').remove();
            $('#DDLEditChallan').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLEditChallan').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function DeleteCurrentRow(Currentoptions) {
    $('#GrdIssueChallan').jqGrid('delRowData', Currentoptions);
    AddItemGrid(1);

}
function ValidateSave() {

    var ChallanNO = $("#LblChallanNo").text();

    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var Arrindex = 0;
    var CheckGSTper = 1;
    var CheckHSN = 1;
    var CheckSAC = 1;

    var HSNMsg = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer');
        var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');
        var SACCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode');

        if (GSTPer == '') {
            CheckGSTper = 0;
            break;
        }

        if (HSNCode == '' || HSNCode == '0') {
            CheckHSN = 0;
            //  break;
        }
        if (SACCode == '' || SACCode == '0') {
            CheckSAC = 0;
            //break;
        }

        if (CheckSAC == 0 && CheckHSN == 0) {
            alert('Please enter HSN Code or SAC Code!');
            return false;
        }


        if (HSNCode != '' && HSNCode.length < 6) {
            HSNMsg = 1;
        }

    }

    if (CheckGSTper == 0) {
        alert('Please enter GST% !');
        return false;
    }

    if (HSNMsg == 1) {
        alert("HSN Code should be minimum 6-Digits  ")
        return false;
    }

}

$(document).click(function (e) {
    $("#Clone1").remove();
});
function ExpandDropdown(DDlCtrl, TxtCtrl, CurrEventName) {
    setTimeout(function () {

        $("#Clone1").remove();
        var $target = $(DDlCtrl);
        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });
        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        var Autowidth = '300px';
        var OptionLen = $(DDlCtrl).find('option').length;
        if (OptionLen == 1)
            Autowidth = '30px';

        $clone.val($target.val()).css({
            overflow: "auto",
            position: 'absolute',
            'z-index': 9999,
            left: $target.offset().left,
            top: $target.offset().top + $target.outerHeight(),
            width: $target.outerWidth() + 50,
            height: Autowidth,

            //height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());

            if (CurrEventName != '') {
                BindOnExpandChange(CurrEventName);
            }
            return false;

        }).on('click blur', function () {
            $target.val($clone.val());
            if (CurrEventName != '') {
                BindOnExpandChange(CurrEventName);
            }

            $(this).remove();

        }).on('click keypress', function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            $(this).remove();
            return false;
        });
        $('body').append($clone);

        $(TxtCtrl).keypress(function (e) {
            if (e.which == 0) {
                $clone.focus();
            }
        });

        $clone.keypress(function (e) {
            if (e.which == 8) {
                $(TxtCtrl).focus();
            }
        });

    }, 100);


}
function BindOnExpandChange(CurrEventName) {


}
function CalcTCS() {

    var TotalAmount = 0, Amount = 0, GST = 0;
    var TCSPer = $('#txtTCS_Per').val();
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = idDetails[j];
        var Rate = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Rate');
        var Qty = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Qty');
        var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer');
        Amount = parseFloat(Rate) * parseFloat(Qty);
        GST = Amount + (Amount * parseFloat(GSTPer) / 100);
        TotalAmount += GST;
        //Amount 
    }
    TotalAmount = (TotalAmount * TCSPer / 100);
    $("#txtTCS_Value").val(TotalAmount);

}
function ConvertFloat(Value, Dec) {
    if (Value == "" || Value == "NaN")
        return 0;
    else
        return parseFloat(Value);
}
function ReplicateTCS(SRowNo) {
    var TCSPer = parseFloat($('#TxtTCSPer').val().trim() == '' ? '0' : $('#TxtTCSPer').val());
    var Value = 0;
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();

    var mvRate = 0;
    var mvQty = 0;
    var mvGSTPer = 0;

    var mvGSTAmount = 0;
    var mvTotalAmount = 0;
    var mvGrandTotal = 0;

    if (SRowNo != 0) {
        Value = ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'TotalValue'), 0);
        var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);

        $('#GrdIssueChallan').jqGrid('setCell', SRowNo, 'TCS_Value', RowTCSPEr);
    }
    else {
        for (var j = 0; j < idSummary.length; j++) {
            SRow = idSummary[j];

            var Qty = ConvertFloat($('#TxtCurrentIssue' + SRow).val(), 0);
            Value = 0;

            if (Qty != 0) {

                Value = ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRow, 'TotalValue'), 0);
                var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);

                $('#GrdIssueChallan').jqGrid('setCell', SRow, 'TCS_Value', RowTCSPEr);


            }

        }
    }

    var ChallanTCSPEr = 0;

    for (var j = 0; j < idSummary.length; j++) {
        var RowNo = idSummary[j];
        var TCS_Value = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TCS_Value'));

        mvRate = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Rate');
        mvQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Qty');
        mvGSTPer = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer');

        mvTotalAmount += (mvRate * mvQty);
        mvGSTAmount += ((mvRate * mvQty) * mvGSTPer) / 100;

        mvGrandTotal += mvTotalAmount + mvGSTAmount;

        ChallanTCSPEr += TCS_Value;

    }

    ChallanTCSPEr = (mvGrandTotal * TCSPer) / 100;

    $('#TxtTotalTCS').val(ChallanTCSPEr.toFixed(3));

    $('#TxtShowTotalAmount').val(mvTotalAmount.toFixed(2));
    $('#TxtShowGSTAmount').val(mvGSTAmount.toFixed(2));
    $('#TxtShowTCSAmount').val(ChallanTCSPEr.toFixed(2));

    mvTotalAmount = mvTotalAmount + mvGSTAmount + ChallanTCSPEr;
    $('#TxtShowGrandAmount').val(mvTotalAmount.toFixed(2));
}
