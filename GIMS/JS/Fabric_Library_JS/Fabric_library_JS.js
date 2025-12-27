var URL = "Fabric_Library.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    $("#BtnaddMore").click(function () {
        $("#AddItemDialog").data('CurrRow', 0);
        $("#BtnAppend").val('Add');
        ResetControl();
        OpenItemDialog();
    });
    $("#BtnAppend").click(function () {
        if (ValidateAddRecord() == false)
            return;

        if ($(this).val() == 'Add')
            AddMoreItem();
        else
            UpdateEditRow();

        ResetControl();
    });
    $("#btnView").click(function () {
        $("#LblRefNo").text('');
        $("#txtRefDate").val('');

        $("#btnView").removeClass('ButtonNormal');
        $("#btnView").addClass('btnNewHighlighted');

        $("#btnEDIT").removeClass('btnNewHighlighted');
        $("#btnEDIT").addClass('ButtonNormal');

        $("#btnADD").removeClass('btnNewHighlighted');
        $("#btnADD").addClass('ButtonNormal');
        $("#HMode").val(2);
        $("#btnSave").hide();
        $("#BtnaddMore").hide();
        BindViewGrid();

    });
    $("#btnADD").click(function () {
        $("#DDLBuyer").val('0').find('option:selected');
        $("#DDLStyle").val('0').find('option:selected');

        GenerateRefNo();
        BindLocalGrid();
        jQuery("#GrdFabricDet").jqGrid("clearGridData");

        $("#btnView").removeClass('btnNewHighlighted');
        $("#btnView").addClass('ButtonNormal');

        $("#btnEDIT").removeClass('btnNewHighlighted');
        $("#btnEDIT").addClass('ButtonNormal');

        $("#btnADD").removeClass('ButtonNormal');
        $("#btnADD").addClass('btnNewHighlighted');
        $("#HMode").val(0);
        $("#btnSave").show();
        $("#btnSave").val('Save');
        $("#BtnaddMore").show();
        $('#txtRefDate').datepicker({
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "0");


    });
    $("#btnEDIT").click(function () {
        jQuery("#GrdFabricDet").jqGrid("clearGridData");

        $("#btnView").removeClass('btnNewHighlighted');
        $("#btnView").addClass('ButtonNormal');

        $("#btnADD").removeClass('btnNewHighlighted');
        $("#btnADD").addClass('ButtonNormal');

        $("#btnEDIT").removeClass('ButtonNormal');
        $("#btnEDIT").addClass('btnNewHighlighted');
        $("#btnSave").show();
        $("#HMode").val(1);
        $("#BtnaddMore").show();
        OpenEditPopup();
    });
    $("#btnSave").click(function () {
        if (ValidateSave() == false)
            return;

        $("#LblConfirm").text('Are you sure to Save ?');

        $("#ConfirmDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            title: 'Confirmation',
            buttons: {
                "Confirm": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                    SaveRecord();
                },
                "Cancel": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });
    $("#txtSearchRefNo").bind("keypress", function (e) {
        if (e.which == 13) {
            BindOpenGrid();
        }
    });
    $("#BtnShowChallan").click(function () {
        var Check = 0;
        var idDetails = jQuery("#GrdOpenGrid").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var CurrId = j + 1;
            if ($('#ChkChallan' + CurrId).is(':checked')) {
                Check = 1;
                var RefNo = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Ref_No');
                var Ref_dt = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Ref_dt').replace(' ', '-').replace(' ', '-');

                $("#LblRefNo").text(RefNo);
                $("#txtRefDate").val(Ref_dt);
                $("#btnSave").val('Update');
                BindMainGridEdit(RefNo);
                $("#DialogOpen").dialog('close');
                break;
            }
        }
        if (Check == 0) {
            alert('Please select at least one record !');
            return;
        }

    });
    $('#DDLBuyer').change(function () {
        BindStyle();
    });
    $('#DDLStyle').change(function () {
        ResetControl();
        BindConstruction(0);
        BindSupplier();

    });

    BindBuyer();
    BindUnit();
    ReadyEvent();


});
function OnLoadCallEditMethod(Compcode, LoginName, CompanyName, softUserName, CompID) {
    //  $("#btnView").removeClass('btnNewHighlighted');
    //  $("#btnView").addClass('ButtonNormal');

    // $("#btnEDIT").removeClass('btnNewHighlighted');
    // $("#btnEDIT").addClass('ButtonNormal');

    //   $("#btnADD").removeClass('ButtonNormal');
    //  $("#btnADD").addClass('btnNewHighlighted');

    $("#HCompcode").val(Compcode);
    $("#HLoginName").val(LoginName);
    $("#HCompanyName").val(CompanyName);
    $("#HsoftUserName").val(softUserName);
    $("#HCompID").val(CompID);

    $("#LblRefNo").text('');
    $("#txtRefDate").val('');

    $("#btnView").removeClass('ButtonNormal');
    $("#btnView").addClass('btnNewHighlighted');

    $("#btnEDIT").removeClass('btnNewHighlighted');
    $("#btnEDIT").addClass('ButtonNormal');

    $("#btnADD").removeClass('btnNewHighlighted');
    $("#btnADD").addClass('ButtonNormal');
    $("#HMode").val(2);
    $("#btnSave").hide();
    $("#BtnaddMore").hide();
    BindViewGrid();

    // GenerateRefNo();
    //$('#txtRefDate').datepicker({
    //    dateFormat: 'dd-M-yy',
    //}).datepicker("setDate", "0");
    //BindLocalGrid();
}
function GenerateRefNo() {
    var Compcode = $("#HCompcode").val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateRefNo",
        data: "{Compcode:" + JSON.stringify(Compcode) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblRefNo").text(response.d);
        }
    });

}
function restrictInput(myfield, e, restrictionType, checkdot) {

    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    if (e.keyCode == 37 || e.keyCode == 38 || e.keyCode == 39 || e.keyCode == 40 || e.keyCode == 46)
        return true;

    // if user pressed esc... remove focus from field...
    if (code == 27 || code == 36 || character == '%' || character == '&' || character == '(' || character == ')') { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {

        if ($(myfield).val().indexOf('.') !== -1 && character == '.')
            return false;

        //New check No of floating Values allowed
        if (typeof checkdot != 'undefined') {
            if (checkdot == 0 && character == '.') {
                return false;
            }

            if (checkdot > 0) {
                if ($(myfield).val().substring($(myfield).val().indexOf('.')).length > checkdot) {
                    return false;
                }
            }
        }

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
function OpenItemDialog() {

    $("#AddItemDialog").dialog({
        title: "Add more Item !",
        width: 700,
        height: 350,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
}
function BindLocalGrid() {

    $('#GrdFabricDet').jqGrid('GridUnload');
    $("#GrdFabricDet").jqGrid({
        datatype: "local",
        colNames: ['Sr#', 'Count', 'Construction', 'Content', 'Count/Construction/Content', 'Full<br/> width', 'Cuttable<br/> Width'
                , 'Supplier<br/> Name', 'Contact<br/> @group', 'Bulk<br/> Lead Time', 'Bulk Min.', 'Sampling<br/> Lead Time', 'Sampling <br/>Min'
                , 'Unit', 'Approx<br/> Price', 'CallOut', '', ''
        ],
        colModel: [
                    { name: 'SrNo', index: 'SrNo', align: 'right', width: 25 },
                    { name: 'Count', index: 'Count', align: 'right', width: 1, hidden: true },
                    { name: 'Construction', index: 'Construction', align: 'left', width: 1, hidden: true },
                    { name: 'Content', index: 'Content', align: 'left', width: 1, hidden: true },
                    { name: 'Item', index: 'Item', align: 'left', width: 250, formatter: LblItem },

                    { name: 'Full_Width', index: 'Full_Width', align: 'right', width: 40 },
                    { name: 'Cuttable_Width', index: 'Cuttable_Width', align: 'right', width: 50 },
                    { name: 'Supplier_Name', index: 'Supplier_Name', align: 'left', width: 80 },
                    { name: 'Contact_Group', index: 'Contact_Group', align: 'left', width: 80 },
                    { name: 'Bulk_LeadTime', index: 'Bulk_LeadTime', align: 'right', width: 80 },
                    { name: 'Bulk_Min', index: 'Bulk_Min', align: 'right', width: 50 },
                    { name: 'Sampling_LeadTime', index: 'Sampling_LeadTime', align: 'right', width: 80 },
                    { name: 'Sampling_Min', index: 'Sampling_Min', align: 'right', width: 50 },
                    { name: 'Unit', index: 'Unit', align: 'left', width: 30 },
                    { name: 'Approx_Price', index: 'Approx_Price', align: 'right', width: 30 },
                    { name: 'CallOut', index: 'CallOut', align: 'left', width: 80 },
                    { name: 'ConstructionId', index: 'ConstructionId', align: 'left', width: 1, hidden: true },
                    { name: 'EditRow', index: 'EditRow', align: 'left', width: 25, formatter: ImgEdit },

        ],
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
    });

}
function LblItem(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<label id="lblConstruction-' + options.rowId + '">' + rowObject.Construction + '</label>';
    strRet += ' <label id="lblContent-' + options.rowId + '">' + rowObject.Content + '</label>';

    return strRet;
}
function AddMoreItem() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdFabricDet").getDataIDs();
    var SrNo = 0;
    var Arrindex = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];
        SrNo += 1;
        GridJdata[Arrindex] = {
            "SrNo": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'SrNo')
            , "Count": ""//$('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Count')
            , "Construction": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Construction')
            , "Content": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Content')
            , "Full_Width": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Full_Width')
            , "Cuttable_Width": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Cuttable_Width')
            , "Supplier_Name": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Supplier_Name')
            , "Contact_Group": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Contact_Group')
            , "Bulk_LeadTime": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Bulk_LeadTime')
            , "Bulk_Min": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Bulk_Min')
            , "Sampling_LeadTime": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Sampling_LeadTime')
            , "Sampling_Min": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Sampling_Min')
            , "Unit": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Unit')
            , "Approx_Price": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Approx_Price')
            , "CallOut": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'CallOut')
          , "ConstructionId": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'ConstructionId')
        }

        Arrindex += 1;

    }
    SrNo += 1;

    GridJdata[Arrindex] = {
        "SrNo": SrNo
        , "Count": ""//$('#TxtCount').val()
        , "Construction": ($('#TxtConstruction').val() == '-Select-' ? ' ' : $('#TxtConstruction').val())
        , "Content": ($('#TxtContent').val() == '-Select-' ? ' ' : $('#TxtContent').val())
        , "Full_Width": ($('#TxtFullWidth').val() == '-Select-' ? ' ' : $('#TxtFullWidth').val())
        , "Cuttable_Width": ($('#TxtCuttableWidth').val() == '-Select-' ? ' ' : $('#TxtCuttableWidth').val())
        , "Supplier_Name": ($('#TxtSupplierName').val() == '-Select-' ? ' ' : $('#TxtSupplierName').val())
        , "Contact_Group": ($('#TxtContactGroup').val() == '-Select-' ? ' ' : $('#TxtContactGroup').val())
        , "Bulk_LeadTime": ($('#TxtBulkLeadTime').val() == '-Select-' ? ' ' : $('#TxtBulkLeadTime').val())
        , "Bulk_Min": ($('#TxtBulkMin').val() == '-Select-' ? ' ' : $('#TxtBulkMin').val())
        , "Sampling_LeadTime": ($('#TxtSamplingLeadTime').val() == '-Select-' ? ' ' : $('#TxtSamplingLeadTime').val())
        , "Sampling_Min": ($('#TxtSamplingMin').val() == '-Select-' ? ' ' : $('#TxtSamplingMin').val())
        , "Unit": ($('#TxtUnit').val() == '-Select-' ? ' ' : $('#TxtUnit').val())
        , "Approx_Price": ($('#TxtApproxPrice').val() == '-Select-' ? ' ' : $('#TxtApproxPrice').val())
        , "CallOut": ($('#TxtCallOut').val().toString().toUpperCase() == '-Select-' ? ' ' : $('#TxtCallOut').val().toString().toUpperCase())
        , "ConstructionId": $('#DDLConstruction').find('option:selected').val()

    }



    jQuery("#GrdFabricDet").jqGrid("clearGridData");
    var Reccount = 0;
    //var mydata = GridJdata;
    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#GrdFabricDet").jqGrid('addRowData', Reccount, GridJdata[i]);
    }

}
function SaveRecord() {
    var Gridmaindata = GetMainValue();
    var RefNo = $("#LblRefNo").text();
    var RefDate = $("#txtRefDate").val();
    var Compcode = $("#HCompcode").val();
    var LoginName = $("#HLoginName").val();
    var CompanyName = $("#HCompanyName").val();
    var softUserName = $("#HsoftUserName").val();
    var CompID = $("#HCompID").val();
    var Mode = $("#HMode").val();


    $.ajax({
        type: 'POST',
        url: URL + "/SaveData",
        data: "{Gridmaindata:" + JSON.stringify(Gridmaindata) + ",RefNo:" + JSON.stringify(RefNo) + ",RefDate:" + JSON.stringify(RefDate) +
            ",Compcode:" + JSON.stringify(Compcode) + ",LoginName:" + JSON.stringify(LoginName) + ",CompanyName:" + JSON.stringify(CompanyName) +
            ",softUserName:" + JSON.stringify(softUserName) + ",CompID:" + JSON.stringify(CompID) + ",Mode:" + JSON.stringify(Mode) +

            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                $("#HMode").val(1);
                $("#btnADD").removeClass('btnNewHighlighted');
                $("#btnADD").addClass('ButtonNormal');

                $("#btnEDIT").removeClass('ButtonNormal');
                $("#btnEDIT").addClass('btnNewHighlighted');
                $("#btnSave").val('Update');
                alert('Record Save Successfully !');
                BindMainGridEdit(RefNo);
                return;
            }
            else {
                alert('Some Error occured !');
                $("#btnSave").show();
            }
        }
    });
}
function GetMainValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdFabricDet").getDataIDs();
    var Arrindex = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];
        GridJdata[Arrindex] = {
            "SrNo": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'SrNo')
            , "Count": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Count')
            , "Construction": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Construction')
            , "Content": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Content')
            , "Full_Width": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Full_Width')
            , "Cuttable_Width": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Cuttable_Width')
            , "Supplier_Name": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Supplier_Name')
            , "Contact_Group": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Contact_Group')
            , "Bulk_LeadTime": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Bulk_LeadTime')
            , "Bulk_Min": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Bulk_Min')
            , "Sampling_LeadTime": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Sampling_LeadTime')
            , "Sampling_Min": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Sampling_Min')
            , "Unit": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Unit')
            , "Approx_Price": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Approx_Price')
            , "CallOut": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'CallOut')
            , "ConstructionId": $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'ConstructionId')


        }

        Arrindex += 1;

    }

    return GridJdata;
}
function OpenEditPopup() {
    $("#DialogOpen").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 500,
        width: 735,
        title: "Open Fabric Library"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    $("#BtnShowChallan").focus();

    BindOpenGrid();
}
function BindOpenGrid() {
    var Compcode = $("#HCompcode").val();
    var RefNo = $("#txtSearchRefNo").val();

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
            Compcode: Compcode, RefNo: RefNo, BindType: 0
        },
        colNames: ['', 'Ref # ', 'Ref. Date', 'Count', 'Construction', 'Content', 'Full Width', 'Cuttable Width', 'Supplier Name', 'Contact Group'],
        colModel: [
                   { name: 'ChkRef', index: 'ChkRef', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, sortable: false, formatter: RefCheckBox },
                    { name: 'Ref_No', index: 'Ref_No', align: 'left', width: 150 },
                    { name: 'Ref_dt', index: 'Ref_dt', align: 'left', width: 120 },
                    { name: 'Count', index: 'Count', align: 'left', width: 80 },
                    { name: 'Construction', index: 'Construction', align: 'left', width: 150 },
                    { name: 'Content', index: 'Content', align: 'left', width: 150 },
                    { name: 'Full_Width', index: 'Full_Width', align: 'left', width: 80 },
                    { name: 'Cuttable_Width', index: 'Cuttable_Width', align: 'left', width: 80 },
                    { name: 'Supplier_Name', index: 'Supplier_Name', align: 'left', width: 80 },
                    { name: 'Contact_Group', index: 'Contact_Group', align: 'left', width: 80 },



        ],

        height: 350,
        width: 700,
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
function RefCheckBox(cellvalue, options, rowObject) {
    return '<input type="radio" id="ChkChallan' + options.rowId + '" name="ChkChallan">';
}
function BindMainGridEdit(RefNo) {

    var Compcode = $("#HCompcode").val();
    //  var RefNo = $("#txtSearchRefNo").val();

    $('#GrdFabricDet').jqGrid('GridUnload');
    $("#GrdFabricDet").jqGrid({
        url: URL + "/BindopenGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, RefNo: RefNo, BindType: 1
        },
        colNames: ['Sr#', 'Count', 'Construction', 'Content', 'Count/Construction/Content', 'Full<br/> width', 'Cuttable<br/> Width'
               , 'Supplier<br/> Name', 'Contact<br/> @group', 'Bulk<br/> Lead Time', 'Bulk Min.', 'Sampling<br/> Lead Time', 'Sampling <br/>Min'
               , 'Unit', 'Approx<br/> Price', 'CallOut', '', ''
        ],
        colModel: [
                    { name: 'SrNo', index: 'SrNo', align: 'right', width: 25 },
                    { name: 'Count', index: 'Count', align: 'right', width: 40, hidden: true },
                    { name: 'Construction', index: 'Construction', align: 'left', width: 100, hidden: true },
                    { name: 'Content', index: 'Content', align: 'left', width: 100, hidden: true },

                    { name: 'Item', index: 'Item', align: 'left', width: 250, formatter: LblItem },
                    { name: 'Full_Width', index: 'Full_Width', align: 'right', width: 40 },
                    { name: 'Cuttable_Width', index: 'Cuttable_Width', align: 'right', width: 50 },
                    { name: 'Supplier_Name', index: 'Supplier_Name', align: 'left', width: 80 },
                    { name: 'Contact_Group', index: 'Contact_Group', align: 'left', width: 80 },
                    { name: 'Bulk_LeadTime', index: 'Bulk_LeadTime', align: 'right', width: 80 },
                    { name: 'Bulk_Min', index: 'Bulk_Min', align: 'right', width: 50 },
                    { name: 'Sampling_LeadTime', index: 'Sampling_LeadTime', align: 'right', width: 80 },
                    { name: 'Sampling_Min', index: 'Sampling_Min', align: 'right', width: 50 },
                    { name: 'Unit', index: 'Unit', align: 'left', width: 30 },
                    { name: 'Approx_Price', index: 'Approx_Price', align: 'right', width: 30 },
                    { name: 'CallOut', index: 'CallOut', align: 'left', width: 80 },
                    { name: 'EditRow', index: 'EditRow', align: 'left', width: 25, formatter: ImgEdit },
                    { name: 'ConstructionId', index: 'ConstructionId', align: 'left', width: 1, hidden: true },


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
function ImgEdit(cellvalue, options, rowObject) {
    var StrCtrl = "";
    StrCtrl = '<img src="../../../../images/Edit1.png"  id="ImgEditRecord' + options.rowId + '" onclick="EditRecord(' + options.rowId + ')" style="width:22px;height:20px;"  title="Edit Record"/>';

    return StrCtrl;

}
function EditRecord(CurrRow) {
    ResetControl();



    $("#AddItemDialog").data('CurrRow', CurrRow);

    var idDetails = jQuery("#GrdFabricDet").getDataIDs();
    var SrNo = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'SrNo');
    var Count = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Count');
    var Construction = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Construction');
    var Content = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Content');
    var Full_Width = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Full_Width');
    var Cuttable_Width = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Cuttable_Width');
    var Supplier_Name = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Supplier_Name');
    var Contact_Group = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Contact_Group');
    var Bulk_LeadTime = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Bulk_LeadTime');
    var Bulk_Min = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Bulk_Min');
    var Sampling_LeadTime = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Sampling_LeadTime');
    var Sampling_Min = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Sampling_Min');
    var Unit = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Unit');
    var Approx_Price = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Approx_Price');
    var CallOut = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'CallOut');
    var ConstructionId = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'ConstructionId');

    // $("#TxtCount").val(Count);

    $("#TxtConstruction").val(Construction);

    BindConstruction(ConstructionId);

    $("#DDLBuyer").val('0').find('option:selected');
    $("#DDLStyle").val('0').find('option:selected');

    $("#TxtContent").val(Content);
    $("#TxtFullWidth").val(Full_Width);
    $("#TxtCuttableWidth").val(Cuttable_Width);
    $("#TxtSupplierName").val(Supplier_Name);
    $("#TxtContactGroup").val(Contact_Group);
    $("#TxtBulkLeadTime").val(Bulk_LeadTime);
    $("#TxtBulkMin").val(Bulk_Min);
    $("#TxtSamplingLeadTime").val(Sampling_LeadTime);
    $("#TxtSamplingMin").val(Sampling_Min);
    $("#TxtUnit").val(Unit);
    $("#TxtApproxPrice").val(Approx_Price);
    $("#TxtCallOut").val(CallOut);

    $("#BtnAppend").val('Update');

    OpenItemDialog();
    $("#AddItemDialog").dialog({ title: "Edit Current Record ..." });
}
function UpdateEditRow() {

    var CurrRow = $("#AddItemDialog").data('CurrRow');

    //$('#GrdFabricDet').jqGrid('setCell', CurrRow, 'SrNo',);
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Count', "");
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Construction', ($("#TxtConstruction").val() == '-Select-' ? ' ' : $("#TxtConstruction").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Content', ($("#TxtContent").val() == '-Select-' ? ' ' : $("#TxtContent").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Full_Width', ($("#TxtFullWidth").val() == '-Select-' ? ' ' : $("#TxtFullWidth").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Cuttable_Width', ($("#TxtCuttableWidth").val() == '-Select-' ? ' ' : $("#TxtCuttableWidth").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Supplier_Name', ($("#TxtSupplierName").val() == '-Select-' ? ' ' : $("#TxtSupplierName").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Contact_Group', ($("#TxtContactGroup").val() == '-Select-' ? ' ' : $("#TxtContactGroup").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Bulk_LeadTime', ($("#TxtBulkLeadTime").val() == '-Select-' ? ' ' : $("#TxtBulkLeadTime").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Bulk_Min', ($("#TxtBulkMin").val() == '-Select-' ? '' : $("#TxtBulkMin").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Sampling_LeadTime', ($("#TxtSamplingLeadTime").val() == '-Select-' ? ' ' : $("#TxtSamplingLeadTime").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Sampling_Min', ($("#TxtSamplingMin").val() == '-Select-' ? ' ' : $("#TxtSamplingMin").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Unit', ($("#TxtUnit").val() == '-Select-' ? ' ' : $("#TxtUnit").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'Approx_Price', ($("#TxtApproxPrice").val() == '-Select-' ? '' : $("#TxtApproxPrice").val()));
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'CallOut', $("#TxtCallOut").val().toString().toUpperCase());
    $('#GrdFabricDet').jqGrid('setCell', CurrRow, 'ConstructionId', $('#DDLConstruction').find('option:selected').val());
    // var Item = $("#TxtConstruction").val() + $("#TxtContent").val();

    $("#lblConstruction-" + CurrRow).text(($("#TxtConstruction").val() == '-Select-' ? ' ' : $("#TxtConstruction").val()));
    $("#lblContent-" + CurrRow).text(($("#TxtContent").val() == '-Select-' ? ' ' : $("#TxtContent").val()));
    $("#AddItemDialog").dialog('close');

}
var CuttableWidthCount = 0;
var FullWidthCount = 0;
function ReadyEvent() {
    $("#TxtSupplierName").click(function () {
        ExpandDropdown("#DDLSupplierName", "#TxtSupplierName", 'Supplier');
    });
    $("#DDLSupplierName").change(function () {
        $("#TxtSupplierName").val($(this).find('option:selected').text());
        $("#TxtSupplierName").attr('title', $(this).find('option:selected').text());
        $(this).attr('title', $(this).find('option:selected').text());
        BindConstruction(0);
        BindContactGroup();
    });
    $("#TxtConstruction").click(function () {
        ExpandDropdown("#DDLConstruction", "#TxtConstruction", 'Construction');
    });
    $("#TxtConstruction").bind("keyup", function (e) {
        BindConstruction(0);
        ExpandDropdown("#DDLConstruction", "#TxtConstruction", 'Construction');
    });
    $("#DDLConstruction").change(function () {
        $("#TxtConstruction").val($(this).find('option:selected').text());
        $("#TxtConstruction").attr('title', $(this).find('option:selected').text());
        $(this).attr('title', $(this).find('option:selected').text());

        CuttableWidthCount = 0;
        FullWidthCount = 0;

        BindContent();
        // 
        //
    });
    $("#TxtContent").click(function () {
        ExpandDropdown("#DDLContent", "#TxtContent", 'Content');
    });
    $("#DDLContent").change(function () {
        $("#TxtContent").val($(this).find('option:selected').text());
        $("#TxtContent").attr('title', $(this).find('option:selected').text());
        $(this).attr('title', $(this).find('option:selected').text());
    });
    $("#TxtFullWidth").click(function () {
        if (FullWidthCount == 0) {
            BindFullWidth();
            FullWidthCount += 1;

        }
        ExpandDropdown("#DDLFullWidth", "#TxtFullWidth", 'FULLWidth');
    });
    $("#DDLFullWidth").change(function () {
        $("#TxtFullWidth").val($(this).find('option:selected').text());
        $("#TxtFullWidth").attr('title', $(this).find('option:selected').text());
        $(this).attr('title', $(this).find('option:selected').text());
    });
    $("#TxtCuttableWidth").click(function () {
        if (CuttableWidthCount == 0) {
            BindCuttableWidth();
            CuttableWidthCount += 1;
        }
        ExpandDropdown("#DDLCuttableWidth", "#TxtCuttableWidth", 'CuttableWidth');

    });
    $("#DDLCuttableWidth").change(function () {
        $("#TxtCuttableWidth").val($(this).find('option:selected').text());
        $("#TxtCuttableWidth").attr('title', $(this).find('option:selected').text());
        $(this).attr('title', $(this).find('option:selected').text());
    });
    $("#TxtContactGroup").click(function () {
        ExpandDropdown("#DDLContactGroup", "#TxtContactGroup", 'ContactGroup');
    });
    $("#DDLContactGroup").change(function () {
        $("#TxtContactGroup").val($(this).find('option:selected').text());
        $("#TxtContactGroup").attr('title', $(this).find('option:selected').text());
        $(this).attr('title', $(this).find('option:selected').text());
    });
    $("#TxtUnit").click(function () {
        ExpandDropdown("#DDLUnit", "#TxtUnit", 'UNIT');
    });
    $("#DDLUnit").change(function () {
        $("#TxtUnit").val($(this).find('option:selected').text());
        $("#TxtUnit").attr('title', $(this).find('option:selected').text());
        $(this).attr('title', $(this).find('option:selected').text());
    });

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
        //var OptionLen = $(DDlCtrl).find('option').length;
        //if (OptionLen == 1)
        //    Autowidth = '30px';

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
    if (CurrEventName == 'Supplier') {
        BindConstruction(0);
        BindContactGroup();
    }
    if (CurrEventName == 'Construction') {
        BindContent();
        CuttableWidthCount = 0;
        FullWidthCount = 0;

        // BindFullWidth();
        // BindCuttableWidth();
    }


}
function ResetControl() {
    //  $("#TxtCount").val('');


    $("#DDLConstruction").val('0').find('option:selected');
    $("#DDLSupplierName").val('0').find('option:selected');
    $("#DDLContent").val('0').find('option:selected');
    $("#DDLFullWidth").val('0').find('option:selected');
    $("#DDLCuttableWidth").val('0').find('option:selected');
    $("#DDLContactGroup").val('0').find('option:selected');
    $("#DDLBulkLeadTime").val('0').find('option:selected');
    $("#DDLBulkMin").val('0').find('option:selected');
    $("#DDLSamplingLeadTime").val('0').find('option:selected');
    $("#DDLSamplingMin").val('0').find('option:selected');
    $("#DDLUnit").val('0').find('option:selected');

    $("#TxtConstruction").val('');
    $("#TxtContent").val('');
    $("#TxtFullWidth").val('');
    $("#TxtCuttableWidth").val('');
    $("#TxtSupplierName").val('');
    $("#TxtContactGroup").val('');
    $("#TxtBulkLeadTime").val('');
    $("#TxtBulkMin").val('');
    $("#TxtSamplingLeadTime").val('');
    $("#TxtSamplingMin").val('');
    $("#TxtUnit").val('');
    $("#TxtApproxPrice").val('');
    $("#TxtCallOut").val('');
}
function ValidateSave() {
    var idDetails = jQuery("#GrdFabricDet").getDataIDs();
    if (idDetails.length == 0) {
        alert('Nothing to Save ! Please add item !');
        return false;

    }
}
function BindBuyer() {

    $.ajax({
        type: 'GET',
        url: URL + '/BindBuyer',
        data: {},
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLBuyer').find('option').remove();

            $('#DDLBuyer').append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#DDLBuyer').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function BindStyle() {
    var Buyer = $('#DDLBuyer').find('option:selected').val();

    $.ajax({
        type: 'GET',
        url: URL + '/BindStyle',
        data: { Buyer: JSON.stringify(Buyer) },
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLStyle').find('option').remove();

            $('#DDLStyle').append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#DDLStyle').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function BindSupplier() {
    var Buyer = $('#DDLBuyer').find('option:selected').val();
    var Style = $('#DDLStyle').find('option:selected').val();

    $.ajax({
        type: 'GET',
        url: URL + '/BindSupplier',
        data: { Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style) },
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLSupplierName').find('option').remove();

            $('#DDLSupplierName').append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#DDLSupplierName').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function BindConstruction(ConstructionId) {

    var Supplier = $('#TxtSupplierName').val();
    var FilterText = $('#TxtConstruction').val();
    var Style = $("#DDLStyle").find('option:selected').val();

    $.ajax({
        type: 'GET',
        url: URL + '/BindConstruction',
        data: { Supplier: JSON.stringify(Supplier), Style: JSON.stringify(Style), FilterText: JSON.stringify(FilterText) },
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLConstruction').find('option').remove();
            if (ConstructionId == 0)
                $('#DDLConstruction').append($("<option selected='selected'></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                if (ConstructionId == this.DataId)
                    $('#DDLConstruction').append($("<option selected='selected'></option>").attr("value", this.DataId).text(this.DataValue));
                else
                    $('#DDLConstruction').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function BindContent() {

    var Construction = $('#TxtConstruction').val();
    var ConstructionId = $("#DDLConstruction").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();

    $.ajax({
        type: 'GET',
        url: URL + '/BindContent',
        data: { Construction: JSON.stringify(Construction), ConstructionId: JSON.stringify(ConstructionId), Style: JSON.stringify(Style) },
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLContent').find('option').remove();

            $('#DDLContent').append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#DDLContent').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function BindFullWidth() {

    var Construction = $('#TxtConstruction').val();
    var Style = $("#DDLStyle").find('option:selected').val();

    $.ajax({
        type: 'GET',
        url: URL + '/BindFullWidth',
        data: { Construction: JSON.stringify(Construction), Style: JSON.stringify(Style) },
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLFullWidth').find('option').remove();

            $('#DDLFullWidth').append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#DDLFullWidth').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function BindCuttableWidth() {

    var Construction = $('#TxtConstruction').val();
    var Style = $("#DDLStyle").find('option:selected').val();

    $.ajax({
        type: 'GET',
        url: URL + '/BindCuttableWidth',
        data: { Construction: JSON.stringify(Construction), Style: JSON.stringify(Style) },
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLCuttableWidth').find('option').remove();

            $('#DDLCuttableWidth').append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#DDLCuttableWidth').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function BindContactGroup() {

    var Supplier = $('#TxtSupplierName').val();
    var Style = $("#DDLStyle").find('option:selected').val();

    $.ajax({
        type: 'GET',
        url: URL + '/BindContactGroup',
        data: { Supplier: JSON.stringify(Supplier), Style: JSON.stringify(Style) },
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLContactGroup').find('option').remove();

            $('#DDLContactGroup').append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#DDLContactGroup').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function BindUnit() {

    var Style = $("#DDLStyle").find('option:selected').val();

    $.ajax({
        type: 'GET',
        url: URL + '/BindUnit',
        data: { Style: JSON.stringify(Style) },
        contentType: 'application/json;charset=utf-8',
        dataType: 'json',
        async: false,
        success: function (response) {
            $('#DDLUnit').find('option').remove();
            $('#DDLUnit').append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#DDLUnit').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


    });
}
function ValidateAddRecord() {
    var Construction = $("#DDLConstruction").find('option:selected').val();
    if (Construction == 0) {
        alert('Please Select Construction');
        return false;

    }

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdFabricDet").getDataIDs();
    var Arrindex = 0;
    var CheckDuplicateItem = 1;

    var CSupplier = $("#TxtSupplierName").val();
    var CConstruction = $("#TxtConstruction").val();
    var CContent = $("#TxtContent").val();
    var CWidth = $("#TxtFullWidth").val();
    var CCuttableWidth = $("#TxtCuttableWidth").val();
    var CUnit = $("#TxtUnit").val();

    var Mode = $("#HMode").val();
    var CurrEditRow = $("#AddItemDialog").data('CurrRow');

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];

        var Supplier_Name = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Supplier_Name');
        var Construction = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Construction');
        var Content = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Content');
        var Full_Width = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Full_Width');
        var Cuttable_Width = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Cuttable_Width');
        var Unit = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Unit');

        if (Mode == 1 && CurrEditRow == CurrRow) {
            continue;
        }

        if (Supplier_Name == CSupplier && Construction == CConstruction && Content == CContent && Full_Width == CWidth && Cuttable_Width == CCuttableWidth && Unit == CUnit) {
            CheckDuplicateItem = 0;
            break;
        }
    }
    if (CheckDuplicateItem == 0) {
        alert('Duplicate Item found Please check !');
        return false;
    }

}
function BindViewGrid() {
    var Compcode = $("#HCompcode").val();
    var RefNo = $("#txtSearchRefNo").val();

    $('#GrdFabricDet').jqGrid('GridUnload');
    $("#GrdFabricDet").jqGrid({
        url: URL + "/BindViewGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, RefNo: RefNo, BindType: 2
        },
        colNames: ['Ref # ', 'Ref. Date', 'Count', 'Construction', 'Content', 'Count/Construction/Content', 'Full Width', 'Cuttable Width', 'Supplier Name', 'Contact Group',
                'Bulk<br/> Lead Time', 'Bulk Min.', 'Sampling<br/> Lead Time', 'Sampling <br/>Min', 'Unit', 'Approx<br/> Price', 'CallOut', '', ''
        ],
        colModel: [
                    { name: 'Ref_No', index: 'Ref_No', align: 'left', width: 120 },
                    { name: 'Ref_dt', index: 'Ref_dt', align: 'left', width: 120 },
                    { name: 'Count', index: 'Count', align: 'right', width: 80, hidden: true },
                    { name: 'Construction', index: 'Construction', align: 'left', width: 150, hidden: true },
                    { name: 'Content', index: 'Content', align: 'left', width: 150, hidden: true },
                    { name: 'Item', index: 'Item', align: 'left', width: 250, formatter: LblItem },
                    { name: 'Full_Width', index: 'Full_Width', align: 'right', width: 80 },
                    { name: 'Cuttable_Width', index: 'Cuttable_Width', align: 'right', width: 80 },
                    { name: 'Supplier_Name', index: 'Supplier_Name', align: 'left', width: 80 },
                    { name: 'Contact_Group', index: 'Contact_Group', align: 'left', width: 80 },
                    { name: 'Bulk_LeadTime', index: 'Bulk_LeadTime', align: 'right', width: 80 },
                    { name: 'Bulk_Min', index: 'Bulk_Min', align: 'right', width: 50 },
                    { name: 'Sampling_LeadTime', index: 'Sampling_LeadTime', align: 'right', width: 80 },
                    { name: 'Sampling_Min', index: 'Sampling_Min', align: 'right', width: 50 },
                    { name: 'Unit', index: 'Unit', align: 'left', width: 30 },
                    { name: 'Approx_Price', index: 'Approx_Price', align: 'right', width: 30 },
                    { name: 'CallOut', index: 'CallOut', align: 'left', width: 80 },
                    { name: 'ConstructionId', index: 'ConstructionId', align: 'left', width: 1, hidden: true },
                    { name: 'EditRow', index: 'EditRow', align: 'left', width: 25, formatter: ImgViewEdit },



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
function ImgViewEdit(cellvalue, options, rowObject) {
    var StrCtrl = "";
    StrCtrl = '<img src="../../../../images/Edit1.png"  id="ImgEditRecord' + options.rowId + '" onclick="EditViewRecord(' + options.rowId + ')" style="width:22px;height:20px;"  title="Edit Record"/>';

    return StrCtrl;

}
function EditViewRecord(CurrRow) {
    $("#DDLBuyer").val('0').find('option:selected');
    $("#DDLStyle").val('0').find('option:selected');

    ResetControl();
    //  $("#AddItemDialog").data('CurrRow', CurrRow);

    var idDetails = jQuery("#GrdFabricDet").getDataIDs();
    //var SrNo = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'SrNo');
    //var Count = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Count');
    //var Construction = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Construction');
    //var Content = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Content');
    //var Full_Width = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Full_Width');
    //var Cuttable_Width = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Cuttable_Width');
    //var Supplier_Name = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Supplier_Name');
    //var Contact_Group = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Contact_Group');
    //var Bulk_LeadTime = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Bulk_LeadTime');
    //var Bulk_Min = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Bulk_Min');
    //var Sampling_LeadTime = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Sampling_LeadTime');
    //var Sampling_Min = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Sampling_Min');
    //var Unit = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Unit');
    //var Approx_Price = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Approx_Price');
    //var CallOut = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'CallOut');
    //var ConstructionId = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'ConstructionId');

    var Ref_No = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Ref_No');
    var Ref_dt = $('#GrdFabricDet').jqGrid('getCell', CurrRow, 'Ref_dt');

    BindMainGridEdit(Ref_No);

    $("#LblRefNo").text(Ref_No);
    $("#txtRefDate").val(Ref_dt);

    //$("#TxtConstruction").val(Construction);
    //BindConstruction(ConstructionId);
    //$("#TxtContent").val(Content);
    //$("#TxtFullWidth").val(Full_Width);
    //$("#TxtCuttableWidth").val(Cuttable_Width);
    //$("#TxtSupplierName").val(Supplier_Name);
    //$("#TxtContactGroup").val(Contact_Group);
    //$("#TxtBulkLeadTime").val(Bulk_LeadTime);
    //$("#TxtBulkMin").val(Bulk_Min);
    //$("#TxtSamplingLeadTime").val(Sampling_LeadTime);
    //$("#TxtSamplingMin").val(Sampling_Min);
    //$("#TxtUnit").val(Unit);
    //$("#TxtApproxPrice").val(Approx_Price);
    //$("#TxtCallOut").val(CallOut);

    $("#BtnaddMore").show();
    $("#btnView").removeClass('btnNewHighlighted');
    $("#btnView").addClass('ButtonNormal');
    $("#btnADD").removeClass('btnNewHighlighted');
    $("#btnADD").addClass('ButtonNormal');
    $("#btnEDIT").removeClass('ButtonNormal');
    $("#btnEDIT").addClass('btnNewHighlighted');
    $("#btnSave").show();
    $("#HMode").val(1);
    $("#BtnAppend").val('Update');
    $("#btnSave").val('Update');

    // OpenItemDialog();
    // $("#AddItemDialog").dialog({ title: "Edit Current Record ..." });
}