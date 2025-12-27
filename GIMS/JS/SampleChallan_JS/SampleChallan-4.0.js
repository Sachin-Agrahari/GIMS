var URL = "SampleChallan.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    Bind_Currency();
    Bind_RequestNo("0", "");

    $("#BtnUpdate").hide();
    $("#BtnAdd").click(function () {

        var Party = $("#_DDLParty").find('option:selected').val();
        if (Party == 0 || $("#_txtParty").val() == "") {
            alert('Please Select party !');
            return;
        }

        ResetControl();
        $("#DDLStatus").attr("disabled", "disabled");
        $("#_DDLParty").attr("disabled", "disabled");
        $("#_txtParty").attr("disabled", "disabled");

        BindCommonDropDown('_DDLBuyer', '_txtBuyer', 1, '', '');

        $("#BtnDelete").hide();
        $("#BtnAddNew").val('Add');
        $("#DvDilogueAddnew").data('EditRowID', 0);
        $("#DvDilogueAddnew").dialog({
            title: "Add New Item",
            width: 650,
            height: 300,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    });

    $("#DDLStatus").change(function () {
        $('#_txtParty').val("");
        $("#_DDLParty").find('option').remove();
    })

    $("#DDLStatus").blur(function () {

        $('#_txtParty').val("");

        BindCommonDropDown('_DDLParty', '_txtParty', 0, '', '');

        $('#_txtUOM').val("PCS");
        BindCommonDropDown('_DDLUOM', '_txtUOM', 7, '', '6');

        if ($("#DDLStatus").find('option:selected').val() == "1") {
            $("#_DDLType").attr("disabled", true);
            $("#_txtUOM").attr("disabled", true);
        }
        else {
            $("#_DDLType").attr("disabled", false);
            $("#_txtUOM").attr("disabled", false);
        }

    });

    $("#_txtParty").bind("click", function (e) {
        ExpandDropdown("#_DDLParty", "#_txtParty", 'Party');
        var CompCode = $("#HCompcode").val();
        var party = $("#_DDLParty").find("option:selected").val();
        var Date = $("#LblChallanDate").text();
        var FormType = "SampleChallan";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "BtnSave");
    });

    $("#_txtParty").bind("keyup", function (e) {
        BindCommonDropDown('_DDLParty', '_txtParty', 0, '', '');
        ExpandDropdown("#_DDLParty", "#_txtParty", 'Party');

        var CompCode = $("#HCompcode").val();
        var party = $("#_DDLParty").find("option:selected").val();
        var Date = $("#LblChallanDate").text();
        var FormType = "SampleChallan";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "BtnSave");

    });


    $('#_DDLParty').change(function () {
        $("#_txtParty").val($(this).find('option:selected').text());
        $('#_DDLParty').attr('title', $(this).find('option:selected').text());

        GenerateChallan();

        $("#LblPartyAddress").text($(this).find('option:selected').attr('title'));

        var CompCode = $("#HCompcode").val();
        var party = $("#_DDLParty").find("option:selected").val();
        var Date = $("#LblChallanDate").text();
        var FormType = "SampleChallan";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "BtnSave");

    });
    $("#_DDLItem").hide();

    $("#_DDLType").change(function () {
        if ($(this).find('option:selected').val() != 'O') {
            $("#TxtRate").val(0);
            BindCommonDropDown('_DDLItem', '_txtItem', 4, $(this).find('option:selected').val());
            $("#_DDLItem").show();
        }
        else {
            $("#_DDLItem").hide();
            $("#TxtRate").val(200);
        }

        $("#_txtItem").val('');
        $("#_DDLItem").val(0).find('option:selected');
    });

    $("#_txtItem").bind("keyup", function (e) {

        if ($("#_DDLType").find('option:selected').val() != 'O') {
            $("#_DDLItem").show();
            BindCommonDropDown('_DDLItem', '_txtItem', 4, $('#_DDLType').find('option:selected').val());
            ExpandDropdown("#_DDLItem", "#_txtItem", '');
        }
        else {
            $("#_DDLItem").hide();
        }
    });
    $("#_txtItem").bind("click", function (e) {

        if ($("#_DDLType").find('option:selected').val() != 'O') {
            $("#_DDLItem").show();
            //     BindCommonDropDown('_DDLItem', '_txtItem', 4, $(this).find('option:selected').val());
            ExpandDropdown("#_DDLItem", "#_txtItem", '');
        }
        else {
            $("#_DDLItem").hide();
        }
    });
    $('#_DDLItem').change(function () {
        $("#_txtItem").val($(this).find('option:selected').text());
    });

    BindCommonDropDown('_DDLBuyer', '_txtBuyer', 1, '', '');

    $("#_DDLBuyer").change(function () {
        $("#_txtStyle").val('-Select-');
        $("#_txtBuyer").val($(this).find('option:selected').text());
        BindCommonDropDown('_DDLStyle', '_txtStyle', 2, $(this).find('option:selected').val(), '');
        Bind_RequestNo("0", "");
    });

    $("#_txtBuyer").bind("keyup", function (e) {
        BindCommonDropDown('_DDLBuyer', '_txtBuyer', 1, '');
    });

    $("#_txtBuyer").bind("click", function (e) {
        // ExpandDropdown("#_DDLBuyer", "#_txtBuyer", 'Buyer');
    });

    $("#_txtStyle").bind("keyup", function (e) {
        BindCommonDropDown('_DDLStyle', '_txtStyle', 2, $('#_DDLBuyer').find('option:selected').val());
        ExpandDropdown("#_DDLStyle", "#_txtStyle", 'Style');
    });
    $("#_txtStyle").bind("click", function (e) {
        ExpandDropdown("#_DDLStyle", "#_txtStyle", 'Style');
    });

    $("#_DDLStyle").change(function () {
        $("#_txtKey_Number").val('-Select-');
        $("#_txtStyle").val($(this).find('option:selected').text());
        BindCommonDropDown('_DDLKey_Number', '_txtKey_Number', 3, $(this).find('option:selected').val(), '');
    });

    $("#_txtKey_Number").bind("keyup", function (e) {
        BindCommonDropDown('_DDLKey_Number', '_txtKey_Number', 3, $('#_DDLStyle').find('option:selected').val());
        ExpandDropdown("#_DDLKey_Number", "#_txtKey_Number", 'Key_Number');
        CheckActivity();
        GetFOB();
    });
    $("#_txtKey_Number").bind("click", function (e) {
        ExpandDropdown("#_DDLKey_Number", "#_txtKey_Number", 'Key_Number');
        CheckActivity();
        GetFOB();
    });

    $("#_txtKey_Number").bind("blur", function (e) {
        CheckActivity();
        GetFOB();
    })
    $("#_DDLKey_Number").change(function () {
        $("#_txtKey_Number").val($(this).find('option:selected').val());
        CheckActivity();
        GetFOB();
    });

    BindCommonDropDown('_DDLColour', '_txtColor', 5, '', '');
    $("#_txtColor").bind("keyup", function (e) {

        BindCommonDropDown('_DDLColour', '_txtColor', 5, '', '');
        ExpandDropdown("#_DDLColour", "#_txtColor", '');

    });
    $("#_txtColor").bind("click", function (e) {
        ExpandDropdown("#_DDLColour", "#_txtColor", '');
    });
    $("#_DDLColour").change(function () {
        $("#_txtColor").val($(this).find('option:selected').text());
    });
    BindCommonDropDown('_DDLMerchant', '_txtMerchant', 6, '');

    $("#_txtMerchant").bind("keyup", function (e) {
        BindCommonDropDown('_DDLMerchant', '_txtMerchant', 6, '');
        ExpandDropdown("#_DDLMerchant", "#_txtMerchant", '');

    });
    $("#_txtMerchant").bind("click", function (e) {
        ExpandDropdown("#_DDLMerchant", "#_txtMerchant", '');
    });
    $("#_DDLMerchant").change(function () {
        $("#_txtMerchant").val($(this).find('option:selected').text());
    });

    BindCommonDropDown('_DDLUOM', '_txtUOM', 7, '', '');

    $("#_txtUOM").bind("keyup", function (e) {
        BindCommonDropDown('_DDLUOM', '_txtUOM', 7, '', '');
        ExpandDropdown("#_DDLUOM", "#_txtUOM", '');

    });
    $("#_txtUOM").bind("click", function (e) {
        ExpandDropdown("#_DDLUOM", "#_txtUOM", '');
    });
    $("#_DDLUOM").change(function () {
        $("#_txtUOM").val($(this).find('option:selected').text());
    });
    BindCommonDropDown('_DDLSamplingType', '_txtSamplingType', 8, '', '');
    $("#_txtSamplingType").bind("keyup", function (e) {
        BindCommonDropDown('_DDLSamplingType', '_txtSamplingType', 8, '', '');
        ExpandDropdown("#_DDLSamplingType", "#_txtSamplingType", '');

    });
    $("#_txtSamplingType").bind("click", function (e) {
        ExpandDropdown("#_DDLSamplingType", "#_txtSamplingType", '');
    });
    $("#_DDLSamplingType").change(function () {
        $("#_txtSamplingType").val($(this).find('option:selected').text());
    });
    $("#BtnAddNew").click(function () {

        if (ValidateAdd() == false)
            return;

        AddMoreRow();
        ResetControl();

    });

    $('#BtnClose').click(function () {
        $("#DvDilogueAddnew").dialog('close');
    });

    $("#BtnOpen").click(function () {

        $("#DvDialogEdit").dialog({
            title: "Edit Challan",
            width: 640,
            height: 350,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

        BindGridEditableChallan();

        //  BindEditCommonDropDown('_DDLEditChallanNo', '_txtEditChallanNo', 0, '');
        // BindGridEditableChallan();
    });

    //$("#_DDLEditChallanNo").change(function () {
    //    $("#_txtEditChallanNo").val($(this).find('option:selected').text());
    //    BindGridEditableChallan();
    //});

    //$("#_txtEditChallanNo").bind("click", function (e) {
    //    ExpandDropdown("#_DDLEditChallanNo", "#_txtEditChallanNo", 'Challan');
    //});

    //$("#_txtEditChallanNo").bind("blur", function (e) {
    //    BindEditCommonDropDown('_DDLEditChallanNo', '_txtEditChallanNo', 0, '');
    //    ExpandDropdown("#_DDLEditChallanNo", "#_txtEditChallanNo", 'Challan');

    //});

    $("#_txtEditChallanNo").keyup(function (e) {
        if (e.keyCode == 13) {
            BindGridEditableChallan();
        }
    });

    $("#BtnShow").click(function () {
        BindEditMainGrid();
    });

    $("#BtnUpdate").click(function () {
        if (SaveValidate() == false)
            return;
        SaveRecord(1);
    });
    $("#BtnSave").click(function () {
        if (SaveValidate() == false)
            return;
        $("#BtnSave").hide();
        SaveRecord(0);
    });
    $("#BtnPrint").click(function () {
        OpenPrint();
    });
    $("#BtnDelete").click(function () {
        DeleteRows();
    });
    $("#BtnRefresh").click(function () {
        location.reload();
    });



});

function OnLoadCallEditMethod(Compcode, LoginName, CompanyName, softUserName, CompID, Factory, ChallanDate) {
    $('#LblChallanDate').text(ChallanDate);
    $("#HDispatch_Compcode").val(Compcode);
    $("#HCompany").val(CompID);
    $("#HFactory").val(Factory);
    $("#HUsername").val(LoginName);
    $("#HCompname").val(CompanyName);
    $("#HsoftUserName").val(softUserName);
    BindCommonDropDown('_DDLParty', '_txtParty', 0, '', '');
    BindLocalGrid();
}

function GenerateChallan() {

    var CompCode = $("#HCompcode").val();
    var Party = $("#_DDLParty").find('option:selected').val();

    var Status = $("#DDLStatus").find('option:selected').text();
    if (CompCode != "") {
        $.ajax({
            type: 'POST',
            url: URL + "/GenerateSampleChallan",
            data: "{CompCode:" + JSON.stringify(CompCode) + ",Party:" + JSON.stringify(Party)
                + ",Qty:0,Status:" + JSON.stringify(Status) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {

                $("#LblChallanNo").text(response.d);
            }
        });
    }
}

function BindEditMainGrid() {
    if (BindEditableFiled() == false)
        return;

    $("#DDLStatus").attr("disabled", "disabled");
    $("#_DDLParty").attr("disabled", "disabled");
    $("#_txtParty").attr("disabled", "disabled");

    var Compcode = $("#HCompcode").val();
    var Challan_no = $("#LblChallanNo").text();

    $("#BtnSave").hide();
    //  $("#BtnUpdate").show();

    $('#GrdSampleOrderChallan').jqGrid('GridUnload');
    $("#GrdSampleOrderChallan").jqGrid({
        url: URL + "/BindEditableMainGrid",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challan_no: Challan_no, Compcode: Compcode },
        colNames: ['Buyer', 'Style', 'Key Number', 'Sampling Type', 'Merchant'
            , 'Type', 'Item', 'Colour', 'Qty',
            'UOM', 'Rate', 'Remarks'
            , '', '', ''
            , '', ''
            , '', '', ''
            , '', '', '', ''
        ],
        colModel: [
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 100 },
            { name: 'Style', index: 'Style', align: 'left', width: 100 },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 80 },
            { name: 'SamplingType', index: 'SamplingType', align: 'left', width: 80 },
            { name: 'Merchant', index: 'Merchant', align: 'left', width: 50 },

            { name: 'Type', index: 'Type', align: 'left', width: 50 },
            { name: 'Item', index: 'Item', align: 'left', width: 50 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Qty', index: 'Qty', align: 'right', width: 50 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 50 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 50 },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 80 },
            { name: 'BuyerId', index: 'BuyerId', align: 'left', hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'left', hidden: true },
            { name: 'MerchantId', index: 'MerchantId', align: 'left', hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'left', hidden: true },
            { name: 'SamplingTypeID', index: 'SamplingTypeID', align: 'left', hidden: true },
            { name: 'ColourId', index: 'ColourId', align: 'left', hidden: true },
            { name: 'FabAccId', index: 'FabAccId', align: 'left', hidden: true },
            { name: 'Edit', index: 'Edit', align: 'left', hidden: true },
            { name: 'Select', index: 'Select', align: 'center', width: 25, formatter: EditRow },
            { name: 'FOB', index: 'FOB', align: 'left', hidden: true },
            { name: 'Currency', index: 'Currency', align: 'left', hidden: true },
            { name: 'TRFRef', index: 'TRFRef', align: 'left', hidden: true }
        ],
        height: 350,
        width: 950,
        rowNum: 2000,
        rowList: [2000, 4000, 6000,],
        //  sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
        // cmTemplate: { sortable: false },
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
        },


    });
    //jQuery("#GrdOrderDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
}

function BindEditableFiled() {

    var Challan_no = "";
    var ChallanDate = "";
    var VendorID = "";
    var Status = "";
    var Vendor = "";
    var CompCode = "";
    var idDetails = jQuery("#GrdOpenChallan").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRowNo = idDetails[j];

        if ($("#rdSelect-" + CurrRowNo).prop("checked")) {

            Challan_no = $('#GrdOpenChallan').jqGrid('getCell', idDetails[j], 'ChallanNo');
            ChallanDate = $('#GrdOpenChallan').jqGrid('getCell', idDetails[j], 'ChallanDt');
            VendorID = $('#GrdOpenChallan').jqGrid('getCell', idDetails[j], 'VendorID');
            Status = $('#GrdOpenChallan').jqGrid('getCell', idDetails[j], 'Status');
            Vendor = $('#GrdOpenChallan').jqGrid('getCell', idDetails[j], 'Vendor');
            CompCode = $('#GrdOpenChallan').jqGrid('getCell', idDetails[j], 'CompCode');
            break;
        }
    }
    if (Challan_no == '') {
        alert('Select at least one record to show !');
        return false;
    }

    var Currdate = new Date();
    var ChallanDt = new Date(ChallanDate);

    var Currdate = new Date(Currdate);

    if (ChallanDt.sameDay(Currdate)) {
        $("#BtnUpdate").show();
    }
    else {
        $("#BtnUpdate").hide();
    }
    $("#BtnUpdate").show();

    $("#DvDialogEdit").dialog('close');
    $("#LblChallanNo").text(Challan_no);
    $("#LblChallanDate").text(ChallanDate);
    $("#_txtParty").val(Vendor.substr(0, 3));
    $("#HCompcode").val(CompCode);

    BindCommonDropDown('_DDLParty', '_txtParty', 0, '', VendorID);
    $("#_txtParty").val(Vendor);

    $('#DDLStatus option').map(function () {
        if ($(this).text() == Status) return this;
    }).attr('selected', 'selected');

}

Date.prototype.sameDay = function (d) {
    return this.getFullYear() === d.getFullYear()
        && this.getDate() === d.getDate()
        && this.getMonth() === d.getMonth();
}

function EditRow(cellvalue, options, rowObject) {

    return '<img src="/images/Edit1.png" style="height:25px;width:25px;" id="ImgEdit-' + options.rowId + '" onclick="OpenEdit(' + options.rowId + ');" />';
}

function AddMoreRow() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSampleOrderChallan").getDataIDs();
    var EDitRowId = $("#DvDilogueAddnew").data('EditRowID');

    var CountRow = 0;

    for (var j = 0; j < idDetails.length; j++) {
        if (EDitRowId != 0 && idDetails[j] == EDitRowId)
            continue;

        GridJdata[CountRow] = {

            "Buyer": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Buyer')
            , "Style": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Style')
            , "Key_Number": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Key_Number')
            , "SamplingType": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'SamplingType')
            , "Merchant": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Merchant')
            , "Type": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Type')
            , "Item": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Item')
            , "Colour": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Colour')
            , "Qty": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Qty')
            , "UOM": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'UOM')
            , "Rate": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Rate')
            , "Remarks": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Remarks')
            , "BuyerId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'BuyerId')
            , "StyleId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'StyleId')
            , "MerchantId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'MerchantId')
            , "UOMID": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'UOMID')
            , "SamplingTypeID": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'SamplingTypeID')
            , "ColourId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'ColourId')
            , "FabAccId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'FabAccId')
            , "Edit": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Edit')
            , "FOB": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'FOB')
            , "Currency": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Currency')
            , "TRFRef": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'TRFRef')
        }
        CountRow += 1;
    }

    var Buyer = $('#_DDLBuyer').find('option:selected').val();
    var Style = $('#_DDLStyle').find('option:selected').val();
    var Key_Number = $('#_DDLKey_Number').find('option:selected').val();



    if (CountRow == 0 && $("#HCompcode").val() == "") {
        Bind_ChallanCompany(Buyer, Key_Number, Style);

        GenerateChallan();
    }

    var HCompcode = $("#HCompcode").val();

    if (HCompcode != '') {

        var FabAacc = 0;
        var itemName = $("#_txtItem").val();
        if ($('#_DDLType').find('option:selected').val() != 'O') {
            FabAacc = $('#_DDLItem').find('option:selected').val();
            itemName = $('#_DDLItem').find('option:selected').text();
        }
        var Arrmaxlen = j;
        GridJdata[Arrmaxlen] = {
            "Buyer": $('#_DDLBuyer').find('option:selected').text()
            , "Style": $('#_DDLStyle').find('option:selected').text()
            , "Key_Number": $('#_DDLKey_Number').find('option:selected').val()
            , "SamplingType": $('#_DDLSamplingType').find('option:selected').text()
            , "Merchant": $('#_DDLMerchant').find('option:selected').text()
            , "Type": $('#_DDLType').find('option:selected').text()
            , "Item": itemName
            , "Colour": $('#_DDLColour').find('option:selected').text()
            , "Qty": $('#TxtQty').val()
            , "UOM": $('#_DDLUOM').find('option:selected').text()
            , "Rate": $('#TxtRate').val()
            , "Remarks": $('#txtRemarks').val()
            , "BuyerId": $('#_DDLBuyer').find('option:selected').val()
            , "StyleId": $('#_DDLStyle').find('option:selected').val()
            , "MerchantId": $('#_DDLMerchant').find('option:selected').val()
            , "UOMID": $('#_DDLUOM').find('option:selected').val()
            , "SamplingTypeID": $('#_DDLSamplingType').find('option:selected').val()
            , "ColourId": $('#_DDLColour').find('option:selected').val()
            , "FabAccId": FabAacc
            , "Edit": 1
            , "FOB": $('#txtFOB').val()
            , "Currency": $('#ddlCurrency').find('option:selected').val()
            , "TRFRef": $('#ddlTRFRef').find('option:selected').val()
        }


        var Reccount = 0;
        jQuery("#GrdSampleOrderChallan").jqGrid("clearGridData");

        for (var i = 0; i < GridJdata.length; i++) {
            Reccount += 1;
            jQuery("#GrdSampleOrderChallan").jqGrid('addRowData', Reccount, GridJdata[i]);
        }

    }

}

function BindCommonDropDown(DDLCtr, TxtCtrl, Bindtype, Dependval, SelValue) {

    var Status = $("#DDLStatus").find('option:selected').val();

    var FilterValue = ($("#" + TxtCtrl).val() == '-Select-' ? "" : $("#" + TxtCtrl).val());
    var CompID = $("#HCompany").val();
    var HUnitInHouse = $("#HUnitInHouse").val();
    var Order_Compcode = (HUnitInHouse == "1" ? "" : $("#HCompcode").val());
    var Party = $("#_DDLParty").find('option:selected').val() === undefined ? '0' : $("#_DDLParty").find('option:selected').val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCommonDownControl",
            contentType: "application/json; charset=utf-8",
            data: {
                BindType: JSON.stringify(Bindtype), FilterValue: JSON.stringify(FilterValue)
                , Dependval: JSON.stringify(Dependval), ChallanType: JSON.stringify(Status)
                , Companyid: JSON.stringify(CompID), Order_Compcode: JSON.stringify(Order_Compcode)
                , Party: JSON.stringify(Party)
            },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {

                $('#' + DDLCtr).find('option').remove();
                // if (SelValue == '')
                $('#' + DDLCtr).append($("<option ></option>").attr("value", "0").text("-Select-"));

                $.each(response.d, function () {

                    var datatitle = "";
                    if (Bindtype == '3')
                        datatitle = " data-title='" + this.Title + "' ";

                    if (SelValue == this.DataId) {
                        $('#' + DDLCtr).append($("<option selected='selected' title='" + this.Title + "'></option>").attr("value", this.DataId).text(this.DataValue));
                        //  $("#" + TxtCtrl).val(this.DataValue);
                    }
                    else
                        $('#' + DDLCtr).append($("<option title='" + this.Title + "'></option>").attr("value", this.DataId).text(this.DataValue));
                });

                if (Bindtype == "1")
                    ExpandDropdown('#' + DDLCtr, '#' + TxtCtrl, 'Buyer');

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

$(document).click(function (e) {
    $("#Clone1").remove();
});

function ExpandDropdown(DDlCtrl, TxtCtrl, FunType) {
    setTimeout(function () {

        $("#Clone1").remove();

        var $target = $(DDlCtrl);// $("#DDLParty");
        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });
        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        $clone.val($target.val()).css({
            overflow: "auto",
            position: 'absolute',
            'z-index': 9999,
            left: $target.offset().left,
            top: $target.offset().top + $target.outerHeight(),
            width: ($target.outerWidth() + 50) < 270 ? 270 : ($target.outerWidth() + 50),
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            BindAtChange(FunType);
            return false;

        }).on('click blur', function () {
            //var thisIndex = $(TxtCtrl).index('input:text');
            //var next = thisIndex + 1;
            //var nextElemId = $('input:text').eq(next).attr('id');
            //$('#' + nextElemId).focus();
            $(this).remove();
        }).on('click keypress', function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            BindAtChange(FunType);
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

        if (TxtCtrl == "#_txtKey_Number") {

            $clone.bind("click", function (e) {
                GetFOB();
            });
        }

    }, 100);
}

function BindAtChange(Type) {

    if (Type == 'Challan') {
        BindGridEditableChallan();
    }

    else if (Type == 'Buyer') {
        $("#_txtStyle").val('-Select-');
        BindCommonDropDown('_DDLStyle', '_txtStyle', 2, $('#_DDLBuyer').find('option:selected').val(), '');
        Bind_RequestNo("0", "");
    }
    else if (Type == 'Style') {

        $("#_txtKey_Number").val('-Select-');
        BindCommonDropDown('_DDLKey_Number', '_txtKey_Number', 3, $('#_DDLStyle').find('option:selected').val(), '');
    }

    else if (Type == 'Party') {
        GenerateChallan();
        $("#LblPartyAddress").text($('#_DDLParty').find('option:selected').attr('title'));
        var CompCode = $("#HCompcode").val();
        var party = $("#_DDLParty").find("option:selected").val();
        var Date = $("#LblChallanDate").text();
        var FormType = "SampleChallan";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "BtnSave");
    }


}

function BindLocalGrid() {


    $('#GrdSampleOrderChallan').jqGrid('GridUnload')
    $("#GrdSampleOrderChallan").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Buyer', 'Style', 'Key Number', 'Sampling Type', 'Merchant', 'Type', 'Item', 'Colour',
            'Qty', 'UOM', 'Rate', 'Remarks', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

            { name: 'Buyer', index: 'Buyer', align: 'left', width: 100 },
            { name: 'Style', index: 'Style', align: 'left', width: 100 },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 80 },
            { name: 'SamplingType', index: 'SamplingType', align: 'left', width: 80 },
            { name: 'Merchant', index: 'Merchant', align: 'left', width: 50 },
            { name: 'Type', index: 'Type', align: 'left', width: 50 },
            { name: 'Item', index: 'Item', align: 'left', width: 50 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Qty', index: 'Qty', align: 'right', width: 50 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 50 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 50 },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 80 },

            { name: 'BuyerId', index: 'BuyerId', align: 'left', hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'left', hidden: true },
            { name: 'MerchantId', index: 'MerchantId', align: 'left', hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'left', hidden: true },
            { name: 'SamplingTypeID', index: 'SamplingTypeID', align: 'left', hidden: true },
            { name: 'ColourId', index: 'ColourId', align: 'left', hidden: true },
            { name: 'FabAccId', index: 'FabAccId', align: 'left', hidden: true },
            { name: 'Select', index: 'Select', align: 'center', width: 25, formatter: EditRow },
            { name: 'FOB', index: 'FOB', align: 'left', hidden: true },
            { name: 'Currency', index: 'Currency', align: 'left', hidden: true },
            { name: 'TRFRef', index: 'TRFRef', align: 'left', hidden: true }
        ],
        height: 350,
        width: 950,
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

function SaveRecord(mode) {

    var GridMaindata = GetGriddata();

    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var ChallanNo = $("#LblChallanNo").text();
    var ChallanDate = $("#LblChallanDate").text();
    var Vendor = $("#_DDLParty").find('option:selected').val();
    var Status = $("#DDLStatus").find('option:selected').text();
    var softUserName = $("#HsoftUserName").val();
    var Dispatch_Compcode = $("#HDispatch_Compcode").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
            ",ChallanNo:" + JSON.stringify(ChallanNo) +
            ",ChallanDate:" + JSON.stringify(ChallanDate) +
            ",Vendor:" + JSON.stringify(Vendor) +
            ",Compcode:" + JSON.stringify(Compcode) +
            ",Company:" + JSON.stringify(Company) +
            ",Factory:" + JSON.stringify(Factory) +
            ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) +
            ",Status:" + JSON.stringify(Status) +
            ",softUserName:" + JSON.stringify(softUserName) +
            ",mode:" + JSON.stringify(mode) +
            ",Dispatch_Compcode:" + JSON.stringify(Dispatch_Compcode) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            if (response.d == "2") {
                alert('Sample Challan Not Allowed !');
            }
            else if (response.d == "0") {
                alert('Something Going Wrong  !');
            }
            else {
                $("#LblChallanNo").text(response.d);
                //  if (parseInt(response.d) > 0) {
                alert('Record Saved Successfully !');
                //}
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something Going Wrong  !');
        }

    });
}

function GetGriddata() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSampleOrderChallan").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        if ($('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Item') != '') {
            GridJdata[j] = {
                "Buyer": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Buyer')
                , "Style": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Style')
                , "Key_Number": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Key_Number')
                , "SamplingType": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'SamplingType')
                , "Merchant": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Merchant')
                , "Type": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Type')
                , "Item": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Item')
                , "Colour": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Colour')
                , "Qty": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Qty')
                , "UOM": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'UOM')
                , "Rate": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Rate')
                , "Remarks": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Remarks')
                , "BuyerId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'BuyerId')
                , "StyleId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'StyleId')
                , "MerchantId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'MerchantId')
                , "UOMID": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'UOMID')
                , "SamplingTypeID": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'SamplingTypeID')
                , "ColourId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'ColourId')
                , "FabAccId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'FabAccId')
                , "FOB": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'FOB')
                , "Currency": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Currency')
                , "TRFRef": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'TRFRef')
            }
        }
    }
    return GridJdata;

}

function BindEditCommonDropDown(DDLCtr, TxtCtrl, Bindtype, Dependval) {

    var Challan_no = ($("#" + TxtCtrl).val() == '-Select-' ? "" : $("#" + TxtCtrl).val());
    var Compcode = $("#HCompcode").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindEditableCommonDownControl",
            contentType: "application/json; charset=utf-8",
            data: { BindType: JSON.stringify(Bindtype), Compcode: JSON.stringify(Compcode), Challan_no: JSON.stringify(Challan_no), Dependval: JSON.stringify(Dependval) },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {

                $('#' + DDLCtr).find('option').remove();
                $('#' + DDLCtr).append($("<option selected='selected'></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#' + DDLCtr).append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindGridEditableChallan() {

    var Challan_no = ($("#_txtEditChallanNo").val() == '-Select-' ? "" : $("#_txtEditChallanNo").val()).toString().trim();
    var Compcode = $("#HDispatch_Compcode").val();

    $('#GrdOpenChallan').jqGrid('GridUnload')
    $("#GrdOpenChallan").jqGrid({
        url: URL + "/BindEditableGrid",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challan_no: Challan_no, Compcode: Compcode },

        colNames: ['', 'Challan No', 'Challan Date', 'Vendor', 'Buyer', '', '', ''],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 10, formatter: ChkSelect },
            { name: 'ChallanNo', index: 'ChallanNo', align: 'left', width: 60 },
            { name: 'ChallanDt', index: 'ChallanDt', align: 'left', width: 40 },
            { name: 'Vendor', index: 'Vendor', align: 'left', width: 100 },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 100 },
            { name: 'VendorID', index: 'VendorID', align: 'left', hidden: true },
            { name: 'Status', index: 'Status', align: 'left', hidden: true },
            { name: 'CompCode', index: 'CompCode', align: 'left', hidden: true },
        ],

        height: 230,
        width: 600,
        rowNum: 2000,
        rowList: [2000, 4000, 6000,],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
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
        },


    });
    jQuery("#GrdOrderDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}

function ChkSelect(cellvalue, options, rowObject) {
    return '<input type="radio" id="rdSelect-' + options.rowId + '" name="RdCheck" >';
}

function ValidateAdd() {

    var Buyer = $("#_DDLBuyer").find('option:selected').val();
    var Style = $("#_DDLStyle").find('option:selected').val();
    var KeyNo = $('#_DDLKey_Number').find('option:selected').val();
    var Type = $("#_DDLType").find('option:selected').val();
    var Item = $("#_txtItem").val();
    var Colour = $("#_DDLColour").find('option:selected').val();
    var SamplingType = $("#_DDLSamplingType").find('option:selected').val();
    var Merchant = $("#_DDLMerchant").find('option:selected').val();
    var UOM = $("#_DDLUOM").find('option:selected').val();
    var Rate = $("#TxtRate").val();
    var Qty = $("#TxtQty").val();

    var BuyerText = $('#_DDLBuyer').find('option:selected').text();
    var StyleText = $('#_DDLStyle').find('option:selected').text();
    var Key_NumberText = $('#_DDLKey_Number').find('option:selected').val();
    var SamplingTypeText = $('#_DDLSamplingType').find('option:selected').text();
    var MerchantTExt = $('#_DDLMerchant').find('option:selected').text();
    var ColourText = $('#_DDLColour').find('option:selected').text();

    var FOB = $("#txtFOB").val();
    var ChallanNo = $("#LblChallanNo").text();

    if ((parseFloat(FOB) <= 0 || FOB == '') && ChallanNo.indexOf("SOC") == -1) {
        alert('Enter FOB !');
        return false;
    }

    if (Buyer == 0 || Buyer == '' || BuyerText == '') {
        alert('Please Select Buyer !');
        return false;
    }

    if (Style == 0 || Style == '' || StyleText == '') {
        alert('Please Select Style !');
        return false;
    }

    if (KeyNo == 0 || KeyNo == '' || Key_NumberText == '' || Key_NumberText == '-Select-') {
        alert('Please Select Key Number !');
        return false;
    }

    if (Type == 0 || Type == '') {
        alert('Please Select Type !');
        return false;
    }

    if (Item == '-Select-' || Item == '') {
        alert('Please Select Item !');
        return false;
    }

    if (Colour == '0' || Colour == '' || ColourText == '') {
        alert('Please Select Colour !');
        return false;
    }

    if (SamplingType == '' || SamplingType == '0' || SamplingTypeText == '0') {
        alert('Please Select Sampling Type !');
        return false;
    }

    if (Merchant == '' || Merchant == '0') {
        alert('Please Select Merchant !');
        return false;
    }

    if (UOM == '' || UOM == '0') {
        alert('Please Select UOM !');
        return false;
    }

    if (Rate == '' || Rate == '0') {
        alert('Please Select Rate !');
        return false;
    }

    if (Qty == '' || Qty == '0') {
        alert('Please Select Qty !');
        return false;
    }
}

function ResetControl() {
    $("#_DDLBuyer").val(0).find('option:selected').val();
    $("#_txtBuyer").val('-Select-');
    $("#_DDLStyle").val(0).find('option:selected').val();
    $("#_txtStyle").val('-Select-');
    $("#_DDLKey_Number").val(0).find('option:selected').val();
    $("#_txtKey_Number").val('-Select-');

    $("#_DDLType").val('O').find('option:selected').val();

    $("#_txtItem").val('-Select-');
    $("#_DDLColour").val('0').find('option:selected').val();
    $("#_txtColor").val('-Select-');

    $("#_DDLSamplingType").val('0').find('option:selected').val();
    $("#_txtSamplingType").val('-Select-');

    $("#_DDLMerchant").val('0').find('option:selected').val();
    $("#_txtMerchant").val('-Select-');

    $("#_DDLUOM").val('0').find('option:selected').val();
    $("#_txtUOM").val('-Select-');

    $("#TxtRate").val(200);
    $("#TxtQty").val(0);
    $("#txtRemarks").val('');

    $("#txtFOB").val('');
}

function SaveValidate() {
    var Party = $("#_DDLParty").find('option:selected').val();

    var idDetails = jQuery("#GrdSampleOrderChallan").getDataIDs();

    if (Party == 0) {
        alert('Please Select Party !');
        return false;
    }

    if (idDetails.length <= 0) {
        alert('No record to save please add row !');
        return false;
    }
}

function CheckChallan() {

    $.ajax({
        type: 'POST',
        url: URL + "/CheckChallan",
        data: "{ChallanNo:" + JSON.stringify($("#LblChallanNo").text()) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            // $("#LblChallanNo").text(response.d);

            if (response.d == "0") {
                var Compcode = $("#HCompcode").val();
                var Challano = $("#LblChallanNo").text();

                var pageURL = "/Reports/PrintReport.aspx?ChallanNo=" + Challano + "&Compcode=" + Compcode + "&ReportName=SAMPLE";
                window.open(pageURL, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

            }
            else {
                alert("Challan Can't be Print. Pending for Approval.");
            }
        }
    });
}

function GetFOB() {

    var KeyNo = $("#_DDLKey_Number").find('option:selected').val();// $("#_txtKey_Number").val();

    if (KeyNo != "") {

        $.ajax({
            type: 'POST',
            url: URL + "/GetFOB",
            data: "{KeyNo:" + JSON.stringify(KeyNo) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {

                var Getd = response.d;

                $("#txtFOB").val(Getd.toString().split("*")[0]);
                if (Getd.toString().split("*")[1] != "")
                    $("#ddlCurrency").val(Getd.toString().split("*")[1]).find("option:selected").val();

            }
        });

    }

}

function CheckActivity() {

    var KeyNo = $("#_DDLKey_Number").find('option:selected').val();// $("#_txtKey_Number").val();

    if (KeyNo != "") {

        $.ajax({
            type: 'POST',
            url: URL + "/CheckActivity",
            data: "{KeyNo:" + JSON.stringify(KeyNo) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {

                if (response.d != "") {
                    alert(response.d);
                    $("#_DDLKey_Number").val(0).find('option:selected');
                    $("#_txtKey_Number").val('');

                }

            }
        });

    }

}

function OpenPrint() {
    CheckChallan()

    // window.open(pageURL, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');


    //var $dialog = $('<div></div>')
    //               .html('<iframe style="border: 0px; " src="' + pageURL + '" width="100%" height="550px"></iframe>')
    //               .dialog({
    //                   autoOpen: true,
    //                   modal: true,
    //                   //show: 'blind',
    //                   //hide: 'blind',
    //                   height: 600,
    //                   width: "95%",
    //                   title: "Print Sample Challan"
    //               }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


}

function OpenEdit(CurRowno) {

    $("#BtnAddNew").val('Update');
    $("#DvDilogueAddnew").data('EditRowID', CurRowno);

    var idDetails = jQuery("#GrdSampleOrderChallan").getDataIDs();
    var Edit = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Edit');
    if (Edit == 1) {
        $("#BtnDelete").show();
    }
    else {
        $("#BtnDelete").hide();
    }

    var Buyer = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Buyer');
    var Style = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Style');
    var Key_Number = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Key_Number');
    var SamplingType = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'SamplingType');
    var Merchant = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Merchant');
    var Type = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Type');
    var Item = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Item');
    var Colour = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Colour');
    var Qty = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Qty');
    var UOM = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'UOM');
    var Rate = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Rate');
    var Remarks = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Remarks');
    var BuyerId = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'BuyerId');
    var StyleId = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'StyleId');
    var MerchantId = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'MerchantId');
    var UOMID = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'UOMID');
    var SamplingTypeID = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'SamplingTypeID');
    var ColourId = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'ColourId');
    var FabAccId = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'FabAccId');

    var FOB = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'FOB');
    var Currency = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'Currency');
    var TRFRef = $('#GrdSampleOrderChallan').jqGrid('getCell', CurRowno, 'TRFRef');

    Bind_RequestNo(BuyerId, TRFRef);

    $("#_txtBuyer").val(Buyer.substr(0, 3));
    BindCommonDropDown('_DDLBuyer', '_txtBuyer', 1, '', BuyerId);
    $("#_txtBuyer").val(Buyer);

    $("#_txtStyle").val(Style.substr(0, 3));
    BindCommonDropDown('_DDLStyle', '_txtStyle', 2, BuyerId, StyleId);
    $("#_txtStyle").val(Style);

    //$("#_txtKey_Number").val(Key_Number.substr(0, 3));

    $("#_txtKey_Number").val('');
    BindCommonDropDown('_DDLKey_Number', '_txtKey_Number', 3, StyleId, Key_Number);
    $("#_txtKey_Number").val(Key_Number);

    $("#_txtSamplingType").val(SamplingType.substr(0, 3));
    BindCommonDropDown('_DDLSamplingType', '_txtSamplingType', 8, '', SamplingTypeID);
    $("#_txtSamplingType").val(SamplingType);

    $("#_txtMerchant").val(Merchant.substr(0, 3));
    BindCommonDropDown('_DDLMerchant', '_txtMerchant', 6, '', MerchantId);
    $("#_txtMerchant").val(Merchant);

    if (Type != 'Sample') {
        $("#_txtItem").val(Item.substr(0, 3));
        setTimeout(function () {
            BindCommonDropDown('_DDLItem', '_txtItem', 4, $('#_DDLType').find('option:selected').val(), FabAccId);
            $("#_txtItem").val(Item);
        }, 1000);

        $("#_DDLItem").show();
    }
    else {
        $("#_txtItem").val(Item);
        $("#_DDLItem").hide();
    }

    $('#_DDLType option').map(function () {
        if ($(this).text() == Type) return this;
    }).attr('selected', 'selected');

    $("#_txtColor").val(Colour.substr(0, 3));
    BindCommonDropDown('_DDLColour', '_txtColor', 5, '', ColourId);
    $("#_txtColor").val(Colour);


    $("#_txtUOM").val(UOM.substr(0, 2));
    BindCommonDropDown('_DDLUOM', '_txtUOM', 7, '', UOMID);
    $("#_txtUOM").val(UOM);

    $("#TxtRate").val(Rate);
    $("#TxtQty").val(Qty);
    $("#txtRemarks").val(Remarks);

    $("#txtFOB").val(FOB);

    $('#ddlCurrency option').map(function () {
        if ($(this).text() == Currency) return this;
    }).attr('selected', 'selected');

    $("#DvDilogueAddnew").dialog({
        title: "Edit Item",
        width: 650,
        height: 300,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

}

function DeleteRows() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSampleOrderChallan").getDataIDs();
    var EDitRowId = $("#DvDilogueAddnew").data('EditRowID');

    var CountRow = 0;

    for (var j = 0; j < idDetails.length; j++) {
        if (EDitRowId != 0 && idDetails[j] == EDitRowId)
            continue;

        GridJdata[CountRow] = {


            "Buyer": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Buyer')
            , "Style": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Style')
            , "Key_Number": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Key_Number')
            , "SamplingType": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'SamplingType')
            , "Merchant": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Merchant')
            , "Type": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Type')
            , "Item": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Item')
            , "Colour": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Colour')
            , "Qty": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Qty')
            , "UOM": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'UOM')
            , "Rate": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Rate')
            , "Remarks": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'Remarks')
            , "BuyerId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'BuyerId')
            , "StyleId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'StyleId')
            , "MerchantId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'MerchantId')
            , "UOMID": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'UOMID')
            , "SamplingTypeID": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'SamplingTypeID')
            , "ColourId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'ColourId')
            , "FabAccId": $('#GrdSampleOrderChallan').jqGrid('getCell', idDetails[j], 'FabAccId')

        }
        CountRow += 1;
    }


    var Reccount = 0;
    jQuery("#GrdSampleOrderChallan").jqGrid("clearGridData");

    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#GrdSampleOrderChallan").jqGrid('addRowData', Reccount, GridJdata[i]);
    }

    ResetControl();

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

function Bind_Currency() {
    $('#ddlCurrency').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindCurrency",
            contentType: "application/json; charset=utf-8",

            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if ('US$' == this.CurrencyName) {
                        $('#ddlCurrency').append($("<option Selected='Selected'></option>").attr("value", this.CurrencyName).text(this.CurrencyName));

                    }
                    else
                        $('#ddlCurrency').append($("<option></option>").attr("value", this.CurrencyName).text(this.CurrencyName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function Bind_RequestNo(Buyer, RefNo) {

    $('#ddlTRFRef').find('option').remove();

    var compcode = $("#HCompcode").val();
    if (Buyer == "" || Buyer == "0") {
        Buyer = ($("#_DDLBuyer").find("option:selected").val() == "" ? "0" : $("#_DDLBuyer").find("option:selected").val());
    }

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindRequestNo",
            contentType: "application/json; charset=utf-8",
            data: { compcode: JSON.stringify(compcode), BuyerID: JSON.stringify(Buyer), Ref_no: JSON.stringify(RefNo) },
            dataType: "json",
            success: function (response) {
                $('#ddlTRFRef').find('option').remove();
                $.each(response.d, function () {
                    if (RefNo == this.DataValue)
                        $('#ddlTRFRef').append($("<option selected='selected' ></option>").attr("value", this.DataValue).text(this.DataValue));
                    else
                        $('#ddlTRFRef').append($("<option></option>").attr("value", this.DataValue).text(this.DataValue));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function Bind_ChallanCompany(Buyer, KeyNo, style) {

    var Party = $("#_DDLParty").find('option:selected').val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetChallanCompany",
            contentType: "application/json; charset=utf-8",
            data: { Buyer: JSON.stringify(Buyer), KeyNumber: JSON.stringify(KeyNo), Style: JSON.stringify(style), Party: JSON.stringify(Party) },
            dataType: "json",
            async: false,
            success: function (response) {

                $.each(response.d, function () {
                    $("#lblFromParty").text("Challan From : " + this.DataId);
                    $("#HCompcode").val(this.DataValue);
                    $("#HUnitInHouse").val(this.Title);
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}