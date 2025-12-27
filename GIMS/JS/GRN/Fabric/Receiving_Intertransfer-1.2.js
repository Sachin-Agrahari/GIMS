var URL = "Receiving_Intertransfer.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
//$("#HCheckAdaEdi").val(0); Zero Add Mode 1 Edit Mode
$(document).ready(function () {

    $("#DDL_RefNO").hide();
    $('#TxtGRNDate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            var Gdate = $('#TxtGRNDate').val()
            $('#TxtGRNDate').val(Checkdate(Gdate));
        }
    }).datepicker("setDate", "0");

    $('#TxtChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            var Gdate = $('#TxtChallanDate').val()
            $('#TxtChallanDate').val(Checkdate(Gdate));
        }
    }).datepicker("setDate", "0");

    $('#txtGateDate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            var Gdate = $('#txtGateDate').val()
            $('#txtGateDate').val(Checkdate(Gdate));
        }
    }).datepicker("setDate", "0");
    $("#DDLMRefNo").click(function () {
        $('#DDL_RefNo').slideDown('fast');
    });
    $("#txtRefNO").click(function () {
        $('#DDL_RefNo').slideDown('fast');
    });
    $("#DDLRefNO").mouseleave(function () {
        $('#DDL_RefNo').slideUp('fast');
    });
    $('#DDLVendor').change(function () {
        BindRefenceNO();
        GenerateGRNNo();
    });
    $("#BtnAdd").click(function () {
        $("#DDLVendor").prop('disabled', false);
        $("#txtRefNO").prop('disabled', false);
        $("#DDLMRefNo").prop('disabled', false);

        $("#btn_Save").show();
        $("#btnPrint").hide();
        $("#HCheckAdaEdi").val(0);
        $(this).removeClass('Button');
        $(this).addClass('btnNewHighlighted');

        $("#btn_Modify").removeClass('btnNewHighlighted');
        $("#btn_Modify").addClass('Button');

        GenerateGRNNo();
        BindVendor();
        BindRefenceNO();
        $('#GrdReceving').jqGrid('clearGridData');
        $('#GrdRecevingDetail').jqGrid('clearGridData');

        // location.reload();
    });
    $("#btn_Modify").click(function () {
        $("#DDLVendor").prop('disabled', true);
        $("#txtRefNO").prop('disabled', true);
        $("#DDLMRefNo").prop('disabled', true);


        $('#GrdOpenGrid').jqGrid('clearGridData');
        $("#HCheckAdaEdi").val(1);
        OpenEditPopup();

        $("#BtnAdd").removeClass('btnNewHighlighted');
        $("#BtnAdd").addClass('Button');

        $(this).removeClass('Button');
        $(this).addClass('btnNewHighlighted');

        BindVendor();
        BindRefenceNO();

        $('#GrdReceving').jqGrid('clearGridData');
        $('#GrdRecevingDetail').jqGrid('clearGridData');
        // ("#txtGrnNo").val('');


    });
    $("#btn_Save").click(function () {

        var GRNTYpe = $("#GRNTYpe").val()
        if (GRNTYpe == 0) {
            if (ValidateSave() == false)
                return;

            SaveGRN();
            $(this).hide();

        }


    });
    $("#DDLGRNno").hover(function () {
        $(this).css('cursor', 'pointer');
    });
    $("#DDLStyle").hover(function () {
        $(this).css('cursor', 'pointer');
    });
    $("#btnPrint").click(function () {
        OpenBarCodePrint();
    });
    $("#txtGrnNo").bind("keypress", function (e) {
        if (e.which == 13) {
            BindOpenGrid();
        }
    });

    $("#BtnShowGrn").click(function () {
        var Check = 0;
        var idDetails = jQuery("#GrdOpenGrid").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];
            if ($('#ChkChallan' + CurrRow).is(':checked')) {

                Check = 1;
                var Grn_no = $('#GrdOpenGrid').jqGrid('getCell', CurrRow, 'Grn_no');
                var Grn_dt = $('#GrdOpenGrid').jqGrid('getCell', CurrRow, 'Grn_dt').replace(' ', '-').replace(' ', '-');
                var VenderVal = $('#GrdOpenGrid').jqGrid('getCell', CurrRow, 'VenderVal');
                var AllPo_No = $('#GrdOpenGrid').jqGrid('getCell', CurrRow, 'AllPo_No');

                $("#LblGRNNo").text(Grn_no);
                $("#TxtGRNDate").val(Grn_dt);
                $("#DDLVendor").val(VenderVal).find('option:selected');
                $("#HChallanCompcode").val(VenderVal);

                $("#txtRefNO").val(AllPo_No);
                var Editable = $('#GrdOpenGrid').jqGrid('getCell', CurrRow, 'Editable');
                if (Editable == "1")
                    $("#btn_Save").show();
                else
                    $("#btn_Save").hide();

                break;
            }
        }

        if (Check == 0) {
            alert('Select at least one record from Grid !');
            return;
        }

        //$("#btn_Save").show();
        $("#DialogOpen").dialog('close');

       // $("#btnPrint").show();
        BindGridDetail(0);
        BindGrid(1);
    });

});
function Checkdate(ddate) {
    $.ajax(
   {
       type: "POST",
       url: URL + "/ValidDate",
       contentType: "application/json; charset=utf-8",
       data: "{ Dttime: " + JSON.stringify(ddate) + "}",
       dataType: "json",
       async: false,
       success: function (response) {
           ddate = response.d;

       },
       failure: function (errMsg) {
           $('#errorMessage').text(errMsg);
       }
   });

    return ddate;
}
function OnLoadCallEditMethod(CompCode, MatType, LoginName, CompName, IPAddress, CompID, GRNTYpe, DDate) {

    $("#HCheckAdaEdi").val(0);

    $("#HCompcode").val(CompCode);
    $("#HMatType").val(MatType);
    $("#HLoginName").val(LoginName);
    $("#HCompname").val(CompName);
    $("#HIPAddress").val(IPAddress);
    $("#HComPID").val(CompID);
    $("#GRNTYpe").val(GRNTYpe);
    $('#TxtGRNDate').val(DDate);
    $("#DDLSample").find("option:selected").val('');
    $("#DDLSample").attr("Disabled", "Disabled");
    $("#DDLRecAgainst").val(2).attr("selected", "selected");
    $("#DDLRecAgainst").attr("Disabled", "Disabled");
    $("#TxtChallanNo").attr('disabled', true);
    $("#ChkBillable").hide();
    $("#btnGeneral").hide();
    $("#SpnBillable").hide();
    GenerateGRNNo();
    BindVendor();

    BindGrid(1);
    BindOpenGrid();


    //$(document).keydown(function (event) {
    //    if (event.ctrlKey == true && (event.which == '118' || event.which == '86')) {
    //        alert('Not allowed!');
    //        event.preventDefault();
    //    }
    //});
    //$("body").on("contextmenu", function (e) {
    //    return false;
    //});


}
function GenerateGRNNo() {

    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Process = $("#DDLType").find("Option:selected").text();
    var Party = $("#DDLVendor").find("Option:selected").attr("title");
    $.ajax({
        type: 'POST',
        url: URL + "/GenerateGRNNo",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Process:" + JSON.stringify(Process) + ",MatType:"
            + JSON.stringify(MatType) + ",Party:" + JSON.stringify(Party) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblGRNNo").text(response.d);

        }
    });

}
function BindVendor() {

    $('#DDLVendor').find('option').remove();
    var Status = $("#DDLStatus").find("Option:selected").val();
    var CompCode = $("#HCompcode").val();
    var JGRNTYpe = $("#GRNTYpe").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",

        contentType: "application/json; charset=utf-8",
        data: { Status: JSON.stringify(Status), Compcode: JSON.stringify(CompCode), GrnType: JSON.stringify(JGRNTYpe) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLVendor').append($("<option selected='true'></option>").attr("value", "0").attr("title", 0).text("-Select-"));
            $.each(response.d, function () {
                $('#DDLVendor').append($("<option></option>").attr("value", this.Id).attr("title", this.PTYID).text(this.Vendor));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindRefenceNO() {

    $("#txtRefNO").val('');

    $('#DDLRefNO').find('label').remove();
    $('#DDLRefNO').find('br').remove();
    var CompCode = $("#HCompcode").val();
    var Vendor = $("#DDLVendor").find("Option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReferenceNo",

        contentType: "application/json; charset=utf-8",
        data: { Vendor: JSON.stringify(Vendor), Compcode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLRefNO').append("<br/>");
            $.each(response.d, function () {
                $('#DDLRefNO').append($("<label><input type='checkbox' id='ChkrefNo' class='cRefNo' name='REfNo' value=" + this.CompCode + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.ChallanNo + "</label><br id='RBS'</br>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function CheckSelect() {


    var Checkedref = $(".cRefNo:checked").length;
    var AllRefNo = $(".cRefNo").length;

    if (Checkedref == AllRefNo) {
        $("#RefNOSelAll").prop("checked", true);
    }
    else {
        $("#RefNOSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cRefNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HChallanCompcode").val(Values);
    $("#HAllSelChallNo").val(text);
    $("#txtRefNO").val(text);
    $('#txtRefNO').prop('title', text);
    $('#DDLRefNo').prop('title', text);
    BindGridDetail(0);
    BindGrid(1);

}
function CheckedAll() {
    $(".cRefNo").prop('checked', $("#RefNOSelAll").prop('checked'));

    var text = "";
    var Values = "";
    $('.cRefNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HChallanCompcode").val(Values);
    $("#HAllSelChallNo").val(text);
    $("#txtRefNO").val(text);
    $('#txtRefNO').prop('title', text);
    $('#DDLRefNo').prop('title', text);
    BindGridDetail(0);
    BindGrid(1);

}
function BindGrid(BindType) {

    var Type = $("#DDLType").find("Option:selected").text().trim();
    var Status = $("#DDLStatus").find("Option:selected").text();
    var Sample = $("#DDLSample").find("Option:selected").text();
    var RecAgainst = $("#DDLRecAgainst").find("Option:selected").text();
    var Vendor = $("#DDLVendor").find("Option:selected").val();
    var SelChallanNo = $("#txtRefNO").val();
    var LoginCompcode = $("#HCompcode").val();
    var SelChallanCompcode = $("#HChallanCompcode").val();
    var AddEdit = $("#HCheckAdaEdi").val();
    var CurrGrnNo = $("#LblGRNNo").text();

    $('#GrdReceving').jqGrid('GridUnload');
    $("#GrdReceving").jqGrid({
        url: URL + "/GetGRNData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challanno: SelChallanNo, ChallanCompcode: SelChallanCompcode, BindType: BindType, AddEdit: AddEdit, CurrGrnNo: CurrGrnNo },
        colNames: ['Challan No', 'Style', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Challan Date', 'Rate', 'Unit', 'Total Qty', 'Qty to be Rec', 'Rec. Qty', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 80 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 25 },
                    { name: 'UNITS', index: 'UNITS', align: 'left', width: 30 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40 },
                    { name: 'Qty_to_be_Recvd', index: 'Qty_to_be_Recvd', align: 'right', width: 40 },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: 60, formatter: TxtQtyRec },
                    { name: 'FabricId', index: 'FabricId', align: 'right', width: 60, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'right', width: 60, hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 60, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 60, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 60, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'right', width: 60, hidden: true },
                    { name: 'import', index: 'import', align: 'right', width: 60, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 60, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, hidden: true },
                    { name: 'FromKeyNumber', index: 'FromKeyNumber', align: 'right', width: 60, hidden: true },
                    { name: 'FromStyle', index: 'FromStyle', align: 'right', width: 60, hidden: true },
                    { name: 'FromBuyer', index: 'FromBuyer', align: 'right', width: 60, hidden: true },

        ],
        pager: '#GrdRecevingpaging',
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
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
function BindGridDetail(BindType) {

    var Type = $("#DDLType").find("Option:selected").text().trim();
    var Status = $("#DDLStatus").find("Option:selected").text();
    var Sample = $("#DDLSample").find("Option:selected").text();
    var RecAgainst = $("#DDLRecAgainst").find("Option:selected").text();
    var Vendor = $("#DDLVendor").find("Option:selected").val();
    var SelChallanNo = $("#txtRefNO").val();
    var LoginCompcode = $("#HCompcode").val();
    var SelChallanCompcode = $("#HChallanCompcode").val();
    var AddEdit = $("#HCheckAdaEdi").val();
    var CurrGrnNo = $("#LblGRNNo").text();

    $('#GrdRecevingDetail').jqGrid('GridUnload');
    $("#GrdRecevingDetail").jqGrid({
        url: URL + "/GetGRNData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challanno: SelChallanNo, ChallanCompcode: SelChallanCompcode, BindType: BindType, AddEdit: AddEdit, CurrGrnNo: CurrGrnNo },
        colNames: ['Challan No', 'Style', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Rate', 'Unit', 'Total Qty', 'Qty to be Rec.', 'Rec. Qty', '', '', '', '', '', '', '', '', '',
            '', '', '', '', '', '', '', '','',''],
        colModel: [

                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 80 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 25 },
                    { name: 'UNITS', index: 'UNITS', align: 'left', width: 30 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40 },
                    { name: 'Qty_to_be_Recvd', index: 'Qty_to_be_Recvd', align: 'right', width: 40 },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: 60, formatter: DTxtQtyRec },
                    { name: 'IssueId', index: 'IssueId', align: 'right', width: 60, hidden: true },
                    { name: 'FabricId', index: 'FabricId', align: 'right', width: 60, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'right', width: 60, hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 60, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 60, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 60, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'right', width: 60, hidden: true },
                    { name: 'import', index: 'import', align: 'right', width: 60, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 60, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, hidden: true },
                    { name: 'FromKeyNumber', index: 'FromKeyNumber', align: 'right', width: 60, hidden: true },
                    { name: 'FromStyle', index: 'FromStyle', align: 'right', width: 60, hidden: true },
                    { name: 'FromBuyer', index: 'FromBuyer', align: 'right', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'right', width: 60, hidden: true },
                    { name: 'GrnID', index: 'GrnID', align: 'right', width: 60, hidden: true },

                    { name: 'Po_No', index: 'Po_No', align: 'right', width: 60, hidden: true },
                    { name: 'PO_ID', index: 'PO_ID', align: 'right', width: 60, hidden: true },

        ],
        pager: '#GrdRecevingpagingDetail',
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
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
function TxtQtyRec(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtQtyrec-' + options.rowId + '" value=' + rowObject.Qty_recvd + ' class="textGrid" style="width:50px" onBlur="ValidateRecQty(this,' + rowObject.Qty_to_be_Recvd + ',' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" >';
}
function DTxtQtyRec(cellvalue, options, rowObject) {
    return '<input type="text" id="DTxtQtyrec-' + options.rowId + '" value=' + rowObject.Qty_recvd + ' class="textGrid" style="width:50px"  onkeypress="return restrictInput(this, event, integerOnly);" >';
}
function SaveGRN() {
    var GridJdata = GetGridValue();

    var SelVendor = $("#DDLVendor").find("Option:selected").val();
    var SelParty = $("#DDLVendor").find("Option:selected").text();

    var MatType = $("#HMatType").val();
    var Process = $("#DDLType").find("Option:selected").text();
    var PartyID = $("#DDLVendor").find("Option:selected").attr("title");

    $.ajax({
        type: 'POST',
        url: URL + "/SavedGRn",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",EditAdd:" + JSON.stringify($("#HCheckAdaEdi").val()) + ",GRNNo:" + JSON.stringify($("#LblGRNNo").text()) +
            ",CompCode:" + JSON.stringify($("#HCompcode").val()) + ",VendorCompCode:" + JSON.stringify(SelVendor) + ",Party:" + JSON.stringify(SelParty) +
            ",MatType:" + JSON.stringify(MatType) + ",Process:" + JSON.stringify(Process) + ",PartyID:" + JSON.stringify(PartyID) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) == 3) {
                alert("Can not edit selected Grn, Issue challan already made.")
                return;
            } else {
                if (parseInt(response.d) > 0) {
                    alert("Record saved Sucessfully !");

                }
                else {

                    alert("Some Error occur !");
                    $("#btn_Save").show();
                }
            }

        }
    });
}
function GetGridValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdRecevingDetail").getDataIDs();
    var Arrindex = 0;

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];
        if ($("#DTxtQtyrec-" + CurrRow).val() != '' && $("#DTxtQtyrec-" + CurrRow).val() != '0') {

            GridJdata[Arrindex] = {
                "Fabric": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'FabricId')
                , "Print": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'PrintId')
                , "Colour": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'ColourID')
                , "Quality": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'QualityId')
                , "Process": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Process')
                , "Rate": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Rate')
                , "Qty": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Total_qty')
                , "RecQty": $("#DTxtQtyrec-" + CurrRow).val()
                , "Type": $("#DDLType").find("option:selected").text()
                , "Status": $("#DDLStatus").find('option:selected').text()
                , "Sample": $("#DDLSample").find("option:selected").text()
                , "RecAgainst": $("#DDLRecAgainst").find("option:selected").text()
                , "GRNNO": $("#LblGRNNo").text()
                , "GRNDate": $("#TxtGRNDate").val()
                , "Vendor": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Vendor')
                , "ChallanNo": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Challanno')
                , "ChallanDate": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'ChallanDate')
                , "GateEntryNo": $('#txtGateNo').val()
                , "GateEntryDate": $('#txtGateDate').val()
                , "IssueId": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'IssueId')
                , "Key_Number": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Key_Number')
                , "Style": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Style')
                , "Buyer": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Buyer')
                , "LoginName": $("#HLoginName").val()
                , "CompName": $("#HCompname").val()
                , "IPAddress": $("#HIPAddress").val()
                , "Import": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'import')
                , "UOM": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'UOM')
                , "CompCode": $("#HCompcode").val()
                , "CompID": $("#HComPID").val()
                , "Width": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Width')
                , "GrnID": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'GrnID')
                , "FromKeyNumber": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'FromKeyNumber')
                , "FromStyle": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'FromStyle')
                , "FromBuyer": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'FromBuyer')
                , "Po_No": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'Po_No')
                , "PO_ID": $('#GrdRecevingDetail').jqGrid('getCell', CurrRow, 'PO_ID')

            }
            Arrindex += 1;
        }
    }

    return GridJdata;
}
function ValidateRecQty(Ctrl, Qty_to_be_Recvd, CuurRowId) {

    if (parseFloat($(Ctrl).val()) > parseFloat(Qty_to_be_Recvd)) {
        alert("Receive Qty can`t be greater than Total Qty.");
        $(Ctrl).val(0);
        SplitIntoDetail(CuurRowId, 0);
    }
    else {
        SplitIntoDetail(CuurRowId, 1);
    }
}
function SplitIntoDetail(CuurRowId, type) {
    var idDetails = jQuery("#GrdRecevingDetail").getDataIDs();

    var SSTYLENO = $("#GrdReceving").jqGrid('getCell', CuurRowId, 'STYLENO');
    var SFabric = $("#GrdReceving").jqGrid('getCell', CuurRowId, 'Fabric');
    var SPrint = $("#GrdReceving").jqGrid('getCell', CuurRowId, 'Print');
    var SColour = $("#GrdReceving").jqGrid('getCell', CuurRowId, 'Colour');
    var SQUALITY = $("#GrdReceving").jqGrid('getCell', CuurRowId, 'QUALITY');
    var SProcess = $("#GrdReceving").jqGrid('getCell', CuurRowId, 'Process');
    var SChallanno = $("#GrdReceving").jqGrid('getCell', CuurRowId, 'Challanno');

    var SRecQty = parseFloat(($("#TxtQtyrec-" + CuurRowId).val() == '' ? '0' : $("#TxtQtyrec-" + CuurRowId).val()));


    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];

        var DSTYLENO = $("#GrdRecevingDetail").jqGrid('getCell', CurrRow, 'STYLENO');
        var DFabric = $("#GrdRecevingDetail").jqGrid('getCell', CurrRow, 'Fabric');
        var DPrint = $("#GrdRecevingDetail").jqGrid('getCell', CurrRow, 'Print');
        var DColour = $("#GrdRecevingDetail").jqGrid('getCell', CurrRow, 'Colour');
        var DQUALITY = $("#GrdRecevingDetail").jqGrid('getCell', CurrRow, 'QUALITY');
        var DProcess = $("#GrdRecevingDetail").jqGrid('getCell', CurrRow, 'Process');
        var DChallanno = $("#GrdRecevingDetail").jqGrid('getCell', CurrRow, 'Challanno');
        var DQty_to_be_Recvd = $("#GrdRecevingDetail").jqGrid('getCell', CurrRow, 'Qty_to_be_Recvd');

        if (SSTYLENO == DSTYLENO && SFabric == DFabric && SPrint == DPrint && SColour == DColour && SQUALITY == DQUALITY && SProcess == DProcess && SChallanno == DChallanno) {
            if (type == 1) {
                if (DQty_to_be_Recvd <= SRecQty) {
                    $("#DTxtQtyrec-" + CurrRow).val(DQty_to_be_Recvd);
                    SRecQty = SRecQty - DQty_to_be_Recvd;
                }
                else {
                    $("#DTxtQtyrec-" + CurrRow).val(SRecQty);

                }
            }
            else {
                $("#DTxtQtyrec-" + CurrRow).val(0);
            }
        }

    }


}
function ValidateSave() {

    var idDetails = jQuery("#GrdReceving").getDataIDs();
    var CheckRecQty = 0;

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;
        var CurrenTRecQty = parseFloat(($("#TxtQtyrec-" + CurrRow).val() == '' ? '0' : $("#TxtQtyrec-" + CurrRow).val()));

        if (CurrenTRecQty != 0) {
            CheckRecQty = 1;
        }
    }


    if (CheckRecQty == 0) {
        alert("Please check Rec. Qty !");
        return false;
    }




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
function CheckSession() {
    return $.ajax(
  {
      type: "GET",
      url: URL + "/CountSession",
      contentType: "application/json; charset=utf-8",
      data: {},
      dataType: "json",
      async: false,
      success: function (response) {

          if (response.d == 0) {
              alert("Session Expired.Please Re-Login ...");
          }
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}
var i = 2;
//var rowCount = 2;
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ckb' + options.rowId + '" class="checkEdit" name="checkboxIsCC" >';
}
function checkBox(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GoodsReceiving").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;


        if (ctrl.checked == true) {

            $('#ckb' + CurrRow).prop('checked', true);

        }
        else {
            $('#ckb' + CurrRow).prop('checked', false);

        }
    }
}
function OpenEditPopup() {
    $("#DialogOpen").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 460,
        width: 635,
        title: "Open Challan"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    $("#BtnShowChallan").focus();
}
function BindOpenGrid() {

    var Compcode = $("#HCompcode").val();
    var GrnNo = $("#txtGrnNo").val();
    var DaysRight = 1;// $("#HdaysRight").val();

    var Status = $("#DDLStatus").find('option:selected').text();

    $('#GrdOpenGrid').jqGrid('GridUnload');
    $("#GrdOpenGrid").jqGrid({
        url: URL + "/BindopenGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, GrnNo: GrnNo, DaysRight: DaysRight, Status: Status
        },
        colNames: ['', 'Challan No', 'Challan dt', 'Buyer', 'Style No', 'Key Number', '', '', '', '', ''],
        colModel: [
                   { name: 'ChkGrnNo', index: 'ChkGrnNo', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, sortable: false, formatter: ChallanCheckBox },
                    { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 100 },
                    { name: 'Grn_dt', index: 'Grn_dt', align: 'left', width: 80 },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 150 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 150 },
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', hidden: true },
                    { name: 'AllPo_No', index: 'AllPo_No', align: 'left', hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'left', hidden: true },
                    { name: 'VenderVal', index: 'VenderVal', align: 'left', hidden: true },
                    { name: 'Editable', index: 'Editable', align: 'left', hidden: true },
        ],

        height: 320,
        width: 600,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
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
function ChallanCheckBox(cellvalue, options, rowObject) {
    return '<input type="radio" id="ChkChallan' + options.rowId + '" name="ChkChallan">';
}





