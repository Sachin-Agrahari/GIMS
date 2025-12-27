var URL = "FabricIssueChallan.aspx";

var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;


$(document).ready(function () {

    $("#TxtScanedChallan").focus();
    $("#DDL_RefNO").hide();
    $('#TxtGRNDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $('#TxtChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $('#txtGateDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#HideShow').hover(function () {
        $('#DDL_RefNo').slideDown();
    },
          function () {
              $('#DDL_RefNo').slideUp();
          });

   


    GenerateGRNNo();
    BindVendor();
    $('#DDLVendor').change(function () {
        BindRefenceNO();
    });


    $("#dialogMore").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        buttons: {
            "Confirm": function () {
                $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");


                $('.cRefNo').each(function () {
                    if ($(this)[0].nextSibling.nodeValue.trim() == $("#HScannedChallanNo").val().trim()) {
                        $(this).prop("checked", true);
                    }
                });

                CheckSelect();


                BindGrid();
            },
            "Cancel": function () {
                $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");


            }
        }
    });

    $("#BtnNew").click(function () {
        location.reload();
    });

    $("#btn_Save").click(function () {

        SaveIssueChallan();


    });
    $("#btn_Search").click(function () {
        OpenSerachPopup();
        // OpenBarCodePrint();
    });
    $("#DDLIssueChallan").change(function () {
        $("#txtIssueChallan").val($(this).find("Option:selected").text());
        BindGrid();
    });
    $("#txtIssueChallan").keypress(function (e) {

        if (e.which == 13) {
            BindGrid();
            return false;
            //$(function () {
            //    var customerSelect = $("#DDLIssueChallan"),
            //        searchField = $("#txtIssueChallan"),
            //        options = customerSelect.find("option").clone(); // clone into memory

            //    // generic function to clean text
            //    function sanitize(string) {
            //        return $.trim(string).replace(/\s+/g, ' ').toLowerCase();
            //    }

            //    // prepare the options by storing the
            //    // "searchable" name as data on the element
            //    options.each(function () {
            //        var option = $(this);
            //        option.data("sanitized", sanitize(option.text()));
            //    });

            //    // handle keyup
            //    searchField.on("keyup", function (event) {
            //        var term = sanitize($(this).val()),
            //            matches;

            //        // just show all options, if there's no search term
            //        if (!term) {
            //            customerSelect.empty().append(options.clone());
            //            return;
            //        }

            //        // otherwise, show the options that match
            //        matches = options.filter(function () {
            //            return $(this).data("sanitized").indexOf(term) != -1;
            //        }).clone();
            //        customerSelect.empty().append(matches);
            //    });
            //});

        }

    });
    BindGrid();
});
function GetChallanDetail() {

    var PremisesId = $("#HScannedPremisesID").val();

    $.ajax(
     {
         type: "GET",
         url: URL + "/ChallanDetail",

         contentType: "application/json; charset=utf-8",
         data: { PremisesId: JSON.stringify(PremisesId) },
         dataType: "json",
         async: false,
         success: function (response) {
             $.each(response.d, function () {
                 $("#HCheckVendor").val(this.Vendor);

                 if ($("#DDLVendor").length > 0) {
                     var Vendor = $("#DDLVendor").find("Option:selected").val();

                     if (Vendor == 0) {
                         $("#DDLVendor").val(this.Vendor).attr("selected", "selected");
                         return true;
                     }


                 }
             });

         },
         failure: function (errMsg) {
             $('#errorMessage').text(errMsg);
         }
     });
}
function AutoSelectPremises() {

    var PremisesId = $("#HScannedPremisesID").val();
    var ChallanNo = $("#HScannedChallanNo").val();

    $.ajax(
     {
         type: "GET",
         url: URL + "/AutoSelectPremises",

         contentType: "application/json; charset=utf-8",
         data: { PremisesId: JSON.stringify(PremisesId), ChallanNo: JSON.stringify(ChallanNo) },
         dataType: "json",
         async: false,
         success: function (response) {
             $.each(response.d, function () {
                 $("#ctl00_DDL_Premisis").val(this.Premises).attr("selected", "selected");


                 $("#HCompcode").val(this.CompCode);
                 $("#HComPID").val(this.Premises);
             });
         },
         failure: function (errMsg) {
             $('#errorMessage').text(errMsg);
         }
     });
}
function OnLoadCallEditMethod(CompCode, MatType, LoginName, CompName, IPAddress, CompID, GRNTYpe) {

    $("#HCompcode").val(CompCode);
    $("#HMatType").val(MatType);
    $("#HLoginName").val(LoginName);
    $("#HCompname").val(CompName);
    $("#HIPAddress").val(IPAddress);
    $("#HComPID").val(CompID)
    $("#GRNTYpe").val(GRNTYpe)

    BindIssueChallan();

    if (GRNTYpe == 0) {
        $("#DDLSample").find("option:selected").val('');
        $("#DDLSample").attr("Disabled", "Disabled");

        $("#DDLRecAgainst").val(2).attr("selected", "selected");
        $("#DDLRecAgainst").attr("Disabled", "Disabled");
        $("#ChkBillable").hide();
        $("#SpnBillable").hide();

    }


}
function GenerateGRNNo() {

    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Process = $("#DDLType").find("Option:selected").text();
    $.ajax({
        type: 'POST',
        url: URL + "/GenerateGRNNo",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Process:" + JSON.stringify(Process) + ",MatType:" + JSON.stringify(MatType) + "}",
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
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",

        contentType: "application/json; charset=utf-8",
        data: { Status: JSON.stringify(Status), Compcode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLVendor').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLVendor').append($("<option></option>").attr("value", this.Id).text(this.Vendor));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindRefenceNO() {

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
    BindGrid();
}
function CheckedAll() {
    $(".cRefNo").prop('checked', $("#RefNOSelAll").prop('checked'));

    var text = "";
    $('.cRefNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });

    $("#HAllSelChallNo").val(text);
}
function BindGrid() {

    var SelChallanNo = $("#txtIssueChallan").val();
    var SelChallanCompcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    $('#GrdReceving').jqGrid('GridUnload')
    $("#GrdReceving").jqGrid({
        url: URL + "/GetIssueChallanData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challanno: SelChallanNo, ChallanCompcode: SelChallanCompcode, MatType: MatType },
        colNames: ['Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Challan No', 'Challan Date', 'Rate', 'Qty', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60 },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60 },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 25 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40 },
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
                    { name: 'VendorID', index: 'VendorID', align: 'right', width: 60, hidden: true },
                    { name: 'Status', index: 'Status', align: 'right', width: 60, hidden: true },


        ],
        pager: '#GrdRecevingpaging',
        height: 250,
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
            var CountRow = jQuery("#GrdReceving").jqGrid('getGridParam', 'records');
            if (CountRow > 0) {
                var VendorID = $('#GrdReceving').jqGrid('getCell', 1, 'VendorID');
                var ChallanDate = $('#GrdReceving').jqGrid('getCell', 1, 'ChallanDate');
                var Status = $('#GrdReceving').jqGrid('getCell', 1, 'Status');

                $("#DDLVendor").val(VendorID).attr("selected", "selected");
                $("#TxtChallanDate").val(ChallanDate);

                $("#DDLStatus").val($("#DDLStatus" + " option").filter(function () { return this.text.toUpperCase() == Status.toUpperCase() }).val());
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

}
function DDLRack(cellvalue, options, rowObject) {


    return '<Select id="DDLRack-' + options.rowId + '" class="CRackNo"  onclick="BindAlreadyExistsrecord(' + options.rowId + ');" onchange="BindBinNo(' + options.rowId + ',this);"></Select>';

}
function DDLBinNo(cellvalue, options, rowObject) {
    return '<Select id="DDLBinNo-' + options.rowId + '"  class="CBinNo"><option value="0">-Select-</option></Select>';
}
function TxtQtyRec(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtQtyrec-' + options.rowId + '" value=' + cellvalue + ' class="textGrid" style="width:40px" onBlur="ValidateRecQty(this,' + rowObject.Total_qty + ')"  onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
}
function Attachimge(cellvalue, options, rowObject) {
    if (cellvalue != 0) {
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OpenImage(' + cellvalue + ')">Image</a>';
    } else {
        return '<label class="myLabel"><input type="file" id="Img' + options.rowId + '" class="ImgeC" onchange="Upload(' + options.rowId + ')"/><span>Upload</span></label>';
    }
}
function BindRackNo() {

    var CompCode = $("#HCompcode").val();

    $('.CRackNo').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindRackNo",

        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('.CRackNo').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('.CRackNo').append($("<option></option>").attr("value", this.Id).text(this.RackNo));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBinNo(RowId, Ctrl) {

    $("#DDLBinNo-" + RowId).find('option').remove();
    var RackId = $(Ctrl).find("Option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBinNo",

        contentType: "application/json; charset=utf-8",
        data: { RackId: JSON.stringify(RackId) },
        dataType: "json",
        async: false,
        success: function (response) {
            $("#DDLBinNo-" + RowId).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {

                $("#DDLBinNo-" + RowId).append($("<option></option>").attr("value", this.Id).text(this.BinNo));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function SaveIssueChallan() {
    var SelChallanNo = $("#txtIssueChallan").val();
    var SelChallanCompcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Vendor = $("#DDLVendor").find("option:selected").val();

    LoginName = $("#HLoginName").val();
    IPAddress = $("#HIPAddress").val();

    $.ajax({
        type: 'POST',
        url: URL + "/Updatevendor",
        data: "{ChallanNo:" + JSON.stringify(SelChallanNo) + ",Compcode:" + JSON.stringify(SelChallanCompcode) + ",MatType:" + JSON.stringify(MatType) + ",Vendor:" + JSON.stringify(Vendor) + ",UserName:" + JSON.stringify(LoginName) + ",IPAddress:" + JSON.stringify(IPAddress) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert("Record saved Sucessfully !");
                location.reload();
            }
            else {
                alert("Some Error occur !");
            }
        }
    });
}
function GetGridValue() {
    var Billable = "";

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdReceving").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var Billable = $("#ChkBillable").prop("checked");

        GridJdata[Arrindex] = {

            "Fabric": $('#GrdReceving').jqGrid('getCell', CurrRow, 'FabricId')
            , "Print": $('#GrdReceving').jqGrid('getCell', CurrRow, 'PrintId')
            , "Colour": $('#GrdReceving').jqGrid('getCell', CurrRow, 'ColourID')
            , "Quality": $('#GrdReceving').jqGrid('getCell', CurrRow, 'QualityId')
            , "Process": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Process')
            , "Rate": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Rate')
            , "Qty": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Total_qty')
            , "RecQty": $("#TxtQtyrec-" + CurrRow).val()
            , "RackNo": $("#DDLRack-" + CurrRow).find("option:selected").val()
            , "BinNo": $("#DDLBinNo-" + CurrRow).find("option:selected").val()
            , "Type": $("#DDLType").find("option:selected").text()
            , "Status": $("#DDLStatus").find("option:selected").text()
            , "Sample": $("#DDLSample").find("option:selected").text()
            , "RecAgainst": $("#DDLRecAgainst").find("option:selected").text()
            , "GRNNO": $("#LblGRNNo").text()
            , "Billable": Billable
            , "GRNDate": $("#TxtGRNDate").val()
            , "Vendor": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Vendor')
            , "ChallanNo": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Challanno')
            , "ChallanDate": $('#GrdReceving').jqGrid('getCell', CurrRow, 'ChallanDate')
            , "GateEntryNo": $('#txtGateNo').val()
            , "GateEntryDate": $('#txtGateDate').val()
            , "IssueId": $('#GrdReceving').jqGrid('getCell', CurrRow, 'IssueId')
            , "Key_Number": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Key_Number')
            , "Style": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Style')
            , "Buyer": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Buyer')
            , "LoginName": $("#HLoginName").val()
            , "CompName": $("#HCompname").val()
            , "IPAddress": $("#HIPAddress").val()
             , "Import": $('#GrdReceving').jqGrid('getCell', CurrRow, 'import')
            , "UOM": $('#GrdReceving').jqGrid('getCell', CurrRow, 'UOM')
            , "CompCode": $("#HCompcode").val()
           , "CompID": $("#HComPID").val()
        }
        Arrindex += 1;
    }
    return GridJdata;
}
function OpenSerachPopup() {
    $("#GRNSearchDialog").dialog({
        //title: "Search GRN No",
        width: 800,
        height: 430,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center']
        //  show: 'blind',
        //  hide: 'blind',
    });
    $('#GRNSearchDialog').dialog('open');


}
function BindAlreadyExistsrecord(CurrRow) {

    var FabricId = $('#GrdReceving').jqGrid('getCell', CurrRow, 'FabricId')
    var PrintId = $('#GrdReceving').jqGrid('getCell', CurrRow, 'PrintId')
    var ColourID = $('#GrdReceving').jqGrid('getCell', CurrRow, 'ColourID')
    var QualityId = $('#GrdReceving').jqGrid('getCell', CurrRow, 'QualityId')

    var LoginCompcode = $("#HCompcode").val();

    $('#GrdAlreadyReceving').jqGrid('GridUnload')
    $("#GrdAlreadyReceving").jqGrid({
        url: URL + "/GetAlreadyGRNData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Fabric: FabricId, Print: PrintId, Colour: ColourID, Quality: QualityId, CompCode: LoginCompcode },
        colNames: ['RackNO', 'BinNO', 'Qty'],
        colModel: [
                    { name: 'Rack', index: 'Rack', align: 'left', width: 100 },
                    { name: 'BinNO', index: 'BinNO', align: 'left', width: 100 },
                    { name: 'Recvd_qty', index: 'Recvd_qty', align: 'right', width: 60 },


        ],
        pager: '#GrdAlreadyRecevingpaging',
        height: 300,
        width: 260,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        loadComplete: function () {
            var Count = $("#GrdAlreadyReceving").getGridParam("reccount");
            if (Count > 0)
                OpenAlreadyexistPopup();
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
function OpenAlreadyexistPopup() {
    $("#GRNAlreadyDialog").dialog({
        //title: "Search GRN No",
        width: 300,
        height: 430,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
    });
    $('#GRNAlreadyDialog').dialog('open');


}
function OpenBarCodePrint() {

    var GRnNo = $("#LblGRNNo").text();
    var Compcode = $("#HCompcode").val();
    window.open("../../../Reports/StoreBarcode.aspx?GRNNo=" + GRnNo + "&Compcode=" + Compcode + "", "_blank", "toolbar=yes,scrollbars=yes,resizable=yes,top=100,left=100,width=500,height=400");
}
function OpenImage(Image) {

    window.open("../../../TandAapproval/MaterialImage.aspx?ImgID=" + Image + "");
}
function ValidateRecQty(Ctrl, TotalQty) {
    if (parseFloat($(Ctrl).val()) > parseFloat(TotalQty)) {
        alert("Receive Qty can`t be greater than Total Qty.")
        $(Ctrl).val(0);
        return false;
    }



}
function ValidateSave() {

    var idDetails = jQuery("#GrdReceving").getDataIDs();
    var CheckRecQty = 0;
    var CheckRackNo = 0;
    var CheckBinkNo = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;

        var RecQty = $("#TxtQtyrec-" + CurrRow).val();
        var RackNO = $("#DDLRack-" + CurrRow).find("option:selected").val();
        var BinNo = $("#DDLBinNo-" + CurrRow).find("option:selected").val();

        // if (Check == 0 && (RecQty == 0 || RecQty == "") || (RackNO == "0" || typeof RackNO == "undefined") || (BinNo == "0" || typeof BinNo == "undefined")) {
        if (CheckRecQty == 0 && (RecQty == 0 || RecQty == "")) {

            CheckRecQty = 1;
        }

        else if (CheckBinkNo == 0 && (RackNO == "0" || typeof RackNO == "undefined")) {

            CheckRackNo = 1;
        }

        else if (CheckBinkNo == 0 && (BinNo == "0" || typeof BinNo == "undefined")) {

            CheckBinkNo = 1;
        }
    }
    if (CheckRecQty == 1)
        alert("Please enter Rec. Qty !");

    if (CheckRackNo == 1)
        alert("Please Select Rack No!");

    if (CheckBinkNo == 1)
        alert("Please Select Bin No!");

    if (CheckRecQty == 0 && CheckRackNo == 0 && CheckBinkNo == 0)
        return true;
    else
        return false;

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
function Upload(id) {
    var fileUpload = $("#Img" + id).get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);

    var FabricId = $('#GrdReceving').jqGrid('getCell', id, 'FabricId')
    var PrintId = $('#GrdReceving').jqGrid('getCell', id, 'PrintId')
    var ColourID = $('#GrdReceving').jqGrid('getCell', id, 'ColourID')
    var QualityId = $('#GrdReceving').jqGrid('getCell', id, 'QualityId')
    var Key_Number = $('#GrdReceving').jqGrid('getCell', id, 'Key_Number')
    var UOM = $('#GrdReceving').jqGrid('getCell', id, 'UOM')
    var Process = $('#GrdReceving').jqGrid('getCell', id, 'Process')
    var Style = $('#GrdReceving').jqGrid('getCell', id, 'Style')
    var LoginName = $("#HLoginName").val()
    $.ajax({
        url: "ImageHanler.ashx?FabricId=" + FabricId + "&PrintId=" + PrintId + "&ColourID=" + ColourID + "&QualityId=" + QualityId + "&Key_Number=" + Key_Number + "&LoginName=" + LoginName
            + "&UOM=" + UOM + "&Process=" + Process + "&Style=" + Style + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            // alert(result);
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
function BindIssueChallan() {

    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var ChallanNo = $("#txtIssueChallan").val();

    $('#DDLIssueChallan').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindIssueChallan",

        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(CompCode), ChallanNo: JSON.stringify(ChallanNo), Mattype: JSON.stringify(MatType) },
        dataType: "json",
        async: false,
        success: function (response) {

            $('#DDLIssueChallan').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLIssueChallan').append($("<option></option>").attr("value", this.ChallanNo).text(this.ChallanNo));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}