var URL = "JobberChallan.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $("#FilterArea").slideDown();
    $("#EntryArea").slideUp();

    $("#CollapseExpad1").click(function () {
        //var Mode = $("#HMode").val();
        //if (Mode == 0) {
        if ($("#cb1").prop('checked') == true) {
            $("#FilterArea").slideUp();
        }
        else
            $("#FilterArea").slideDown();
        //}
    });
    $("#CollapseExpad2").click(function () {

        if ($("#cb2").prop('checked') == true) {
            $("#EntryArea").slideUp();
        }
        else {
            $("#EntryArea").slideDown();
        }
    });

    $("#DDLParty").change(function () {
        BindCommondDropDown('DDLBuyer', 1, 'Buyer', 0);
        $("#txtStyleNO").val('-Style-');
        $(".cStyleNo").prop('checked', false);
        $("#txtKeyNumber").val('-Key Number-');
        $(".cKeyNumber").prop('checked', false);
        $("#txtReference").val('-Reference No-');
        $(".cReference").prop('checked', false);
        //  BindDetailGrid(11);
        // BindGrid(5);
        GenerateChallan();

    });
    $("#DDLBuyer").change(function () {
        $("#StyleNoSelAll").prop("checked", false);
        $("#txtStyleNO").val('-Style-');
        BindStyle('DDLStyle', 2, 0, '');
        $("#txtKeyNumber").val('-Key Number-');
        $(".cKeyNumber").prop('checked', false);
        $("#txtReference").val('-Reference No-');
        $(".cReference").prop('checked', false);
        // BindGrid(5);
        //BindDetailGrid(11);

    });
    $("#BtnRemarks").click(function () {
        $("#DivBigRemarks").slideToggle();
    });
    //$("#DivBigRemarks").mouseout(function () {
    //    $("#DivBigRemarks").slideUp();
    //});
    $("#btnSave").click(function () {
        if (validateSave() == false)
            return;


        $("#DvConfirm").dialog({
            title: "Warning !",
            width: 200,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Yes": function () {
                    $("#btnSave").hide();
                    Save();
                    $(this).dialog("close");
                },
                "No": function () {
                    $(this).dialog("close");

                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
        
    });

    $(".BtnExecute").click(function () {

        if ($("#cb1").prop('checked') == true) {
            $("#cb1").prop('checked', false);
            $("#cb2").prop('checked', true);
            $("#cb2").attr('disabled', false);

        }
        else {
            $("#cb1").prop('checked', true);
            $("#cb2").prop('disabled', false);
        }
        $("#FilterArea").slideUp();
        $("#EntryArea").slideDown();

        BindGrid(5);

    });

    $("#btnEDIT").click(function () {
        window.history.pushState('page2', 'Title', '/ExportOrder/Entry/IssueChallan/Accessory/JobberChallan.aspx?Mode=1');
        $("#HMode").val(1);

        OpenEditPopup();
        $("#btnADD").css('background', '');
        $("#btnEDIT").css('background', 'red');
        // $("#btnOpen").show();
        $("#btnPrint").show();
        DisableEditMode(true);

        // location.href = "/ExportOrder/Entry/IssueChallan/Accessory/JobberChallan.aspx?Mode=1";
    });
    $("#btnADD").click(function () {
        var DaysRight = $("#HdaysRight").val();
        $("#HMode").val(0);
        window.history.pushState('page2', 'Title', '/ExportOrder/Entry/IssueChallan/Accessory/JobberChallan.aspx?Mode=0');
        $('#txtChallanDt').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: "-" + DaysRight + "d"
        }).datepicker("setDate", "0");
        GenerateChallan();

        $("#btnADD").css('background', 'red');
        $("#btnEDIT").css('background', '');
        // $("#btnOpen").hide();
        $("#btnPrint").hide();
        DisableEditMode(false);

        // location.href = "/ExportOrder/Entry/IssueChallan/Accessory/JobberChallan.aspx?Mode=0";
    });
    $("#btnOpen").click(function () {
        OpenEditPopup();
    });
    $("#txtChallanNo").bind("keyup", function (e) {
        if ($(this).val().length > 3) {

            BindOpenGrid();
            BindChallan();
        }
    });
    $("#DDLChallnNo").change(function () {
        $("#txtChallanNo").val($(this).find('option:selected').text());

        if ($("#txtChallanNo").val().length > 3) {
            BindOpenGrid();
            BindChallan();
        }
    });
    $("#BtnShowChallan").click(function () {
        var idDetails = jQuery("#GrdOpenGrid").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var CurrId = j + 1;
            if ($('#ChkChallan' + CurrId).is(':checked')) {
                BindEditableControl(CurrId);
            }
        }

        $("#DialogOpen").dialog('close');
    });
    $("#btnPrint").click(function () {
        PrintChallan();
    });
    BindCommondDropDown('DDLParty', 0, 'Issue ToParty', 0);
    MultipleSelect();
    $("#DDLType").change(function () {
        GenerateChallan();
    });
    $("#DDLStatus").change(function () {
        GenerateChallan();
    });
    $("#DDLProcess").change(function () {
        // BindGrid(5);
        BindDetailGrid(11);
    });
    $(document).click(function (e) {
        //  alert(e.target.className);
        if (e.target.nodeName == 'TD' || e.target.className == 'MainDiv' || e.target.className == 'ui-jqgrid-bdiv')
            $(".MainDdl").slideUp();
    });
    $("#TxtParty").bind("keyup", function (e) {
        BindOpenGrid();
    });
    $("#TxtBuyer").bind("keyup", function (e) {
        BindOpenGrid();
    });
    $("#TxtStyle").bind("keyup", function (e) {
        BindOpenGrid();
    });
    $("#txtStyleNO").bind("keyup", function (e) {
        BindStyle('DDLStyle', 2, 0, $(this).val());
    });

    $("#txtReference").bind("keyup", function (e) {
        BindReference('DDLReference', 4, 0, $(this).val());
    });
    $("#txtKeyNumber").bind("keyup", function (e) {
        BindKeyNO('DDLKeyNumber', 3, 0, $(this).val());
    });

    $("#txtAccessory").bind("keyup", function (e) {
        BindAccessory('Accessory', 6, $(this).val());
    });
    $("#txtMatType").bind("keyup", function (e) {
        BindMatType('', 7, $(this).val());
    });
    $("#txtSize").bind("keyup", function (e) {        
        BindSize('', 8, $(this).val());
    });
    $("#txtColour").bind("keyup", function (e) {        
        BindColour('', 9, $(this).val());
    });

});
function OnLoadCallEditMethod(Compcode, Mattype, Company, Factory, Username, Compname, Mode, DaysRight, SPLITGRN, TRANSFERSTOCK, ChallanType) {
    $("#HSplitPer").val(SPLITGRN);
    $("#HTransferPer").val(TRANSFERSTOCK);
    $("#HdaysRight").val(DaysRight);

    $("#HCompcode").val(Compcode);
    $("#HMatType").val(Mattype);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);
    $("#HMode").val(Mode)
    BindPurchaseType();
    if (Mode == 0) {
        $("#btnADD").css('background', 'red');
        //  $("#btnOpen").hide();
        $("#btnPrint").hide();

        $('#txtChallanDt').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: "-" + DaysRight + "d"
        }).datepicker("setDate", "0");
        GenerateChallan();
    }
    else if (Mode == 1) {
        $("#btnADD").css('background', 'red');
        //  $("#btnOpen").hide();
        $("#btnPrint").hide();

        $('#txtChallanDt').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: "-" + DaysRight + "d"
        }).datepicker("setDate", "0");
        GenerateChallan();
    }
    else {
        //  OpenEditPopup();
        $("#btnEDIT").css('background', 'red');
        //  $("#btnOpen").show();
        $("#btnPrint").show();
        DisableEditMode(true);
    }
    if (ChallanType == 0) {
        $("#DDLIssueTo").prop('disabled', true);
    }
    //   BindDetailGrid(11);
  //  BindGrid(5);

}
function GenerateChallan() {
    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').text();
    var Mattype = $("#HMatType").val();
    var Status = $("#DDLStatus").find('option:selected').text();
    var ChallanDate = $("#txtChallanDt").val();
    var Party = $("#DDLParty").find('option:selected').val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateChallanNo",
        data: "{CompCode:" + JSON.stringify(Compcode) + ",Process:" + JSON.stringify(Type) + ",MatType:" + JSON.stringify(Mattype)
            + " ,IssueType:" + JSON.stringify(1) + ",Status:" + JSON.stringify(Status)
            + ",ChallanDate:" + JSON.stringify(ChallanDate) + ",Party:" + JSON.stringify(Party) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblChallanNo").text(response.d);
        }
    });

}
function BindPurchaseType() {

    $('#DDLPurchaseType').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPurchaseType",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: true,
        success: function (response) {
            $.each(response.d, function () {
                3
                if (this.Purchase_type.trim() == 'LOCAL') {
                    $('#DDLPurchaseType').append($("<option selected='selected'></option>").attr("value", this.id).text(this.Purchase_type));
                }
                else {
                    $('#DDLPurchaseType').append($("<option></option>").attr("value", this.id).text(this.Purchase_type));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPurchaseStatus() {

    $('#DDLStatus').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPurchaseStatus",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: true,
        success: function (response) {

            $.each(response.d, function () {
                if (this.PurchaseStatus.trim() == 'PROCESS')
                    $('#DDLStatus').append($("<option selected='selected'></option>").attr("value", this.id).text(this.PurchaseStatus));
                else
                    $('#DDLStatus').append($("<option></option>").attr("value", this.id).text(this.PurchaseStatus));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindCommondDropDown(Ctrl, BindType, FieldName, SelValue) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();

    $('#' + Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , AccIds: JSON.stringify(AccIds), Typeids: JSON.stringify(Typeids), Sizeids: JSON.stringify(Sizeids), colourids: JSON.stringify(colourids), Process: JSON.stringify(Process)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var Count = 1;
            if (SelValue == 0)
                $('#' + Ctrl).append($("<option selected='true'></option>").attr("value", "0").text("-" + FieldName + "-"));

            $.each(response.d, function () {
                if (SelValue == this.DataId || SelValue == this.DataValue)
                    $('#' + Ctrl).append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                else
                    $('#' + Ctrl).append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGrid(BindType) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();


    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var ReferenceNo = $("#txtReference").val();

    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();

    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();
    var DaysRight = $("#HdaysRight").val();

    $('#GrdIssueChallan').jqGrid('GridUnload')
    $("#GrdIssueChallan").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, Type: Type, PurStatus: PurStatus, PurchaseType: PurchaseType, IssueTo: IssueTo, Party: Party, Buyer: Buyer
            , Style: Style, Key_Number: Key_Number, Bind: BindType, ReferenceNo: ReferenceNo, AccIds: AccIds, Typeids: Typeids
            , Sizeids: Sizeids, colourids: colourids, Process: Process, Mode: Mode, ChallanNo: ChallanNo, DaysRight: DaysRight
        },
        colNames: ['Key Number', 'StyleNo', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'UOM', 'Total Required', 'Already Issue'
            , 'Qty to be Issue', 'Current Issue', 'Remarks', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
                    { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: 100 },
                    { name: 'TYPE', index: 'TYPE', align: 'left', width: 80 },
                    { name: 'Size', index: 'Size', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 80 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 80 },
                    { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 40, formatter: 'number' },
                    { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 40, formatter: 'number' },
                    { name: 'BalQty', index: 'BalQty', align: 'right', width: 40, formatter: 'number' },
                    { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 60, formatter: TxtCurrentIssue },
                    { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarks },
                    { name: 'AccID', index: 'AccID', align: 'right', width: 40, hidden: true },
                    { name: 'TypeID', index: 'TypeID', align: 'right', width: 40, hidden: true },
                    { name: 'SizeID', index: 'SizeID', align: 'right', width: 40, hidden: true },
                    { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
                    { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
                    { name: 'Po_no', index: 'Po_no', align: 'right', width: 40, hidden: true },

        ],
        //pager: '#GrdIssueChallanpaging',
        height: 250,
        width: 1050,
        rowNum: 1000,
        //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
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
function BindDetailGrid(BindType) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();


    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var ReferenceNo = $("#txtReference").val();

    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();
    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();
    var DaysRight = $("#HdaysRight").val();

    $('#GrdIssueChallanDetail').jqGrid('GridUnload')
    $("#GrdIssueChallanDetail").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, Type: Type, PurStatus: PurStatus, PurchaseType: PurchaseType, IssueTo: IssueTo, Party: Party, Buyer: Buyer
            , Style: Style, Key_Number: Key_Number, Bind: BindType, ReferenceNo: ReferenceNo, AccIds: AccIds, Typeids: Typeids
            , Sizeids: Sizeids, colourids: colourids, Process: Process, Mode: Mode, ChallanNo: ChallanNo, DaysRight: DaysRight
        },
        colNames: ['Key Number', 'Edp_Number', 'StyleNo', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'UOM', 'Total Required', 'Already Issue'
            , 'Qty to be Issue', 'Current Issue', 'Remarks', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                   { name: 'Edp_Number', index: 'Edp_Number', align: 'left', width: 100 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
                    { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: 100 },
                    { name: 'TYPE', index: 'TYPE', align: 'left', width: 80 },
                    { name: 'Size', index: 'Size', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 80 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 80 },
                    { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 40 },
                    { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 40 },
                    { name: 'BalQty', index: 'BalQty', align: 'right', width: 40 },
                    { name: 'CurrentIssue', index: 'CurrentIssue', align: 'center', width: 50, formatter: TxtCurrentIssueDet },
                    { name: 'Remarks', index: 'Remarks', align: 'center', width: 120, formatter: TxtRemarksDet },
                    { name: 'AccID', index: 'AccID', align: 'right', width: 40, hidden: true },
                    { name: 'TypeID', index: 'TypeID', align: 'right', width: 40, hidden: true },
                    { name: 'SizeID', index: 'SizeID', align: 'right', width: 40, hidden: true },
                    { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
                    { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
                    { name: 'Po_no', index: 'Po_no', align: 'right', width: 40, hidden: true },
                    { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },

        ],
        //pager: '#GrdIssueChallanDetailpaging',
        height: 250,
        width: 1050,
        rowNum: 10000,
        //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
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
function TxtCurrentIssue(cellvalue, options, rowObject) {
    var title = "title='Please check and confirm Stock detail'";

    var Mode = $("#HMode").val();
    var StrCtrl = "";
    if (Mode == 0)
        StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="0" class="TextBoxGrid" ' + title + '  onkeyup="SplitSummarytoDetail(this.value,' + options.rowId + ')"  onkeypress="return restrictInput(this, event,  integerOnly,5);">';
    else
        StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="' + rowObject.CurrQty + '" class="TextBoxGrid"  ' + title + ' onkeyup="SplitSummarytoDetail(this.value,' + options.rowId + ')"  onkeypress="return restrictInput(this, event,  integerOnly,5);">';

    StrCtrl += '&nbsp;&nbsp;<img src="../../../../images/Row_Add.png"  id="ImgStock' + options.rowId + '" onclick="OpenStock(' + options.rowId + ',1)" style="width:10px;height:10px;"  hidden="hidden" title="Stock Detail"/>';

    return StrCtrl;

}
function TxtRemarks(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    if (Mode == 0)
        return '<input type="text" id="TxtRemarks' + options.rowId + '"  style="width:114px;border:1px solid #a6c9e2; height:16px;"  onkeyup="ChangeRemark(1,' + options.rowId + ')">';
    else
        return '<input type="text" id="TxtRemarks' + options.rowId + '" value="' + rowObject.Remark + '"   style="width:114px;border:1px solid #a6c9e2; height:16px;"  onkeyup="ChangeRemark(1,' + options.rowId + ')">';
}
function TxtCurrentIssueDet(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    if (Mode == 0)
        return '<input type="text" id="TxtCurrentIssueDet' + options.rowId + '" value="0" class="TextBoxGrid"   onkeypress="return restrictInput(this, event,  integerOnly,5);">';
    else
        return '<input type="text" id="TxtCurrentIssueDet' + options.rowId + '" value="' + rowObject.CurrQty + '" class="TextBoxGrid"   onkeypress="return restrictInput(this, event,  integerOnly,5);">';

    // return '<input type="text" id="TxtCurrentIssueDet' + options.rowId + '" value="0" class="TextBoxGrid"   onkeypress="return restrictInput(this, event,  integerOnly,3);">';
}
function TxtRemarksDet(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    if (Mode == 0)
        return '<input type="text" id="TxtRemarksDet' + options.rowId + '"  style="width:120px;">';
    else
        return '<input type="text" id="TxtRemarksDet' + options.rowId + '" value="' + rowObject.Remark + '"   style="width:120px;" >';

    // return '<input type="text" id="TxtRemarksDet' + options.rowId + '"  style="width:120px;">';
}
function OpenStock(Rowno, Type) {
    ROwHighLighted(Rowno);

    var QtyTobeissue = $('#GrdIssueChallan').jqGrid('getCell', Rowno, 'BalQty');
    var CurrQty = $("#TxtCurrentIssue" + Rowno).val();
    if (CurrQty == 0)
        return;

    if (parseFloat(CurrQty) > parseFloat(QtyTobeissue)) {
        alert('Current Qty cant be greater than Qty to Be Issue !');
        $("#TxtCurrentIssue" + Rowno).val(0);
        $("#TxtCurrentIssue" + Rowno).focus();
        return;
    }
    // SplitSummarytoDetail(CurrQty, Rowno);

    //  OpenStockPopUp(Rowno);
    BindStock(Rowno);

    // Two times Bind Because Problem is first time grid Not Bind
    // BindGrnWise(Rowno);


    //var Ret = TransferBigtoSmall();
    //if (Ret == '0') {
    // BindGrnWise(Rowno);
    //}



}
function BindStock(RowNo) {


    var Compcode = $("#HCompcode").val();

    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var AccID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'AccID');
    var TypeID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TypeID');
    var SizeID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SizeID');
    var ColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
    var Style = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
    var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();

    var UOMID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOMID');
    var Process = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SPLITGRN = $("#HSplitPer").val();
    var TRANSFERSTOCK = $("#HTransferPer").val();
    var Import = $("#DDLPurchaseType").find('option:selected').val();

    var CurrQty = $("#TxtCurrentIssue" + RowNo).val();
    $("#DvStock").empty();
    $.ajax(
   {
       type: "GET",
       url: URL + "/BindStockDetail",
       contentType: "application/json; charset=utf-8",
       data: {
           Compcode: JSON.stringify(Compcode), AccID: JSON.stringify(AccID), TypeID: JSON.stringify(TypeID), SizeID: JSON.stringify(SizeID), ColorID: JSON.stringify(ColorID)
           , Key_Number: JSON.stringify(Key_Number), Style: JSON.stringify(Style), CurrQty: JSON.stringify(CurrQty), Mode: JSON.stringify(Mode)
           , ChallanNo: JSON.stringify(ChallanNo), Process: JSON.stringify(Process), UOMID: JSON.stringify(UOMID), SPLITGRN: JSON.stringify(SPLITGRN)
           , TRANSFERSTOCK: JSON.stringify(TRANSFERSTOCK), Import: JSON.stringify(Import)
       },
       dataType: "json",
       //async: true,
       success: function (response) {
           if (response.d != '1') {
               $("#DvStock").append(response.d);
               openTabStock("", 1);
               OpenStockPopUp(RowNo);

           }
           else {
               alert('Stock not found !');
               $("#TxtCurrentIssue" + RowNo).val(0);
               SetZeroonDetail(RowNo);

               $("#ImgStock" + RowNo).attr("hidden", "true");
               $("#TxtCurrentIssue" + RowNo).css('width', '100%');
           }
       },
       failure: function (errMsg) {
           $('#errorMessage').text(errMsg);
       }
   });


}
function OpenStockPopUp(RowNo) {

    var CurrQty = $("#TxtCurrentIssue" + RowNo).val();

    var QtyTobeissue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty');
    var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var StyleName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleNo');
    var AccName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ACCESSORY');
    var TYPEName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TYPE');
    var SizeName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Size');
    var ColourName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var UOM = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM');
    var Process = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');

    var UniqueName = Key_Number + '' + StyleName + '' + AccName + '' + TYPEName + '' + SizeName + '' + ColourName + '' + UOM + '' + Process;

    $("#DialogStock").data('UniqueName', UniqueName);

    $("#DialogStock").data('QtyTobeIssue', QtyTobeissue);

    $("#DialogStock").data('CurrQty', CurrQty);


    $("#DialogStock").data('MainGridRowNo', RowNo);

    $("#DialogStock").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 450,
        width: 600,
        close: function (ev, ui) {
            CloseDialogEffect(RowNo);
            // TransferDatatoBigGrid();
        },

        title: "Stock Detail  " + '   Qty To Be Issue :(' + QtyTobeissue + ') ' + '  Current Qty :(' + CurrQty + ')'

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function CheckStockQty(Ctrl, StyleWiseQty) {
    var CurrStockQty = $(Ctrl).val();
    if (CurrStockQty == 0)
        return;

    var QtyTobeissue = $("#DialogStock").data('QtyTobeIssue');
    var MainCurrQty = $("#DialogStock").data('CurrQty');

    var rowCount = $('#GrdStock tr').length;
    var SomQty = 0;
    for (var k = 1; k < rowCount; k++) {
        SomQty += parseFloat($("#TxtStockQty" + k).val());
    }
  //  alert(CurrStockQty);
    if (parseFloat(StyleWiseQty).toFixed(2) < parseFloat(CurrStockQty).toFixed(2)) {
        alert('Can not enter more than Stock Qty !');
        $(Ctrl).val(0);
        return;
    }
    if (parseFloat(SomQty).toFixed(2) > parseFloat(MainCurrQty).toFixed(2)) {
        alert('Can not enter more than Current Qty !');
        $(Ctrl).val(0);
        return;
    }

    SplitGRNQty(CurrStockQty);
}
function CheckStockQtyR(Ctrl, StyleWiseQty, rowNO, e) {
    var CurrStockQty = $(Ctrl).val();
    if (CurrStockQty == 0)
        return;

    var ItemWiseBal = $("#HStylewiseQty" + rowNO).val();
    if (parseFloat(StyleWiseQty).toFixed(2) > parseFloat(ItemWiseBal).toFixed(2)) {
        alert('Can not enter more than Stock Qty !');
        $(Ctrl).val(0);
        return;
    }
}
function CheckStockQtyprod(Ctrl, StyleWiseQty, rowNO, e) {
    var CurrStockQty = $(Ctrl).val();
    if (CurrStockQty == 0)
        return;

    var ItemWiseBal = $("#HStylewiseQtyprod" + rowNO).val();
    var a = parseFloat(StyleWiseQty.toString()).toFixed(2);
    var b = parseFloat(ItemWiseBal.toString()).toFixed(2);


    if (a - b > 0) {
        alert('Can not enter more than Stock Qty !');
        $(Ctrl).val(0);
        return;
    }
}
function OpenStockBreak(RowNO) {

    var StyleId = $("#HStyleIdR" + RowNO).val();
    var Key_Number = $("#HKeyNumberR" + RowNO).val();
    var AccId = $("#HAccIdR" + RowNO).val();
    var TypeId = $("#HTypeIdR" + RowNO).val();
    var SizeId = $("#HSizeIdR" + RowNO).val();
    var ColourId = $("#HColourIdR" + RowNO).val();

    var CurrStockQty = $("#TxtCurrStockQtyR" + RowNO).val();
    $("#DvBreakQty").data('StyleId', StyleId);
    $("#DvBreakQty").data('Key_Number', Key_Number);
    $("#DvBreakQty").data('AccId', AccId);
    $("#DvBreakQty").data('TypeId', TypeId);
    $("#DvBreakQty").data('SizeId', SizeId);
    $("#DvBreakQty").data('ColourId', ColourId);
    $("#DvBreakQty").data('CurrStockQty', CurrStockQty);

    $("#DvBreakQty").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 70,
        width: 175,
        title: "Break Qty"
    }).prev(".ui-dialog-titlebar").css("display", "none").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function CloseDialogEffect(RowNo) {

    var CheckStcok = 0;

    var rowCount = $('#GrdStock tr').length;
    var SomQty = 0;
    for (var k = 1; k < rowCount; k++) {
        SomQty = parseFloat($("#TxtStockQty" + k).val());
        if (SomQty != '' && SomQty != 0)
            CheckStcok = 1;
    }
    if (CheckStcok == 0) {
        $("#TxtCurrentIssue" + RowNo).val(0);
        SetZeroonDetail(RowNo)

        $("#ImgStock" + RowNo).attr("hidden", "true");
        $("#TxtCurrentIssue" + RowNo).css('width', '100%');
    }

}
function openTabStock(Ctrl, FilterType) {

    $('.tablinks').removeClass('DvTabactive');
    $("#Tab" + FilterType).addClass('DvTabactive')

    if (FilterType == 4) {
        $('#GrdStock').hide();
        $('#GrdOtherStock').hide();
        $('#GrdReusableStock').hide();
        $('#GrdProdStock').show();
    }

    if (FilterType == 3) {
        $('#GrdStock').hide();
        $('#GrdOtherStock').hide();
        $('#GrdProdStock').hide();
        $('#GrdReusableStock').show();
    }
    else if (FilterType == 2) {
        $('#GrdStock').hide();
        $('#GrdOtherStock').show();
        $('#GrdProdStock').hide();
        $('#GrdReusableStock').hide();

    }
    else if (FilterType == 1) {
        $('#GrdStock').show();
        $('#GrdOtherStock').hide();
        $('#GrdProdStock').hide();
        $('#GrdReusableStock').hide();
    }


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
function BindStyle(Ctrl, BindType, Selvalue, SearchText) {
    $("#StyleNoSelAll").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Key_Number = ($("#DDLKeyNumber").find('option:selected').text() == '-Select-' ? '' : $("#DDLKeyNumber").find('option:selected').text());
    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();


    $('#DVStyle').find('label').remove();
    $('#DVStyle').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , AccIds: JSON.stringify(AccIds), Typeids: JSON.stringify(Typeids), Sizeids: JSON.stringify(Sizeids), colourids: JSON.stringify(colourids), Process: JSON.stringify(Process)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVStyle').find('label').remove();
            $('#DVStyle').find('br').remove();

            $('#DVStyle').append("<br/>");
            $.each(response.d, function () {
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {

                    if (Selvalue == this.DataId)
                        $('#DVStyle').append($("<label><input type='checkbox' checked='checked'  id='ChkStyleNo' class='cStyleNo' name='StyleNo' value=" + this.DataId + " onchange='CheckStyle();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                    else
                        $('#DVStyle').append($("<label><input type='checkbox' id='ChkStyleNo' class='cStyleNo' name='StyleNo' value=" + this.DataId + " onchange='CheckStyle();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKeyNO(Ctrl, BindType, Selval, SearchText) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#HStyleId").val();
    var Key_Number = ($("#DDLKeyNumber").find('option:selected').text() == '-Key Number-' ? '' : $("#DDLKeyNumber").find('option:selected').text());
    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();

    $('#DVKeyNumber').find('label').remove();
    $('#DVKeyNumber').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , AccIds: JSON.stringify(AccIds), Typeids: JSON.stringify(Typeids), Sizeids: JSON.stringify(Sizeids), colourids: JSON.stringify(colourids), Process: JSON.stringify(Process)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVKeyNumber').find('label').remove();
            $('#DVKeyNumber').find('br').remove();

            $('#DVKeyNumber').append("<br/>");
            $.each(response.d, function () {
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    if (Selval == this.DataId)
                        $('#DVKeyNumber').append($("<label><input type='checkbox' checked='checked' id='ChkKeyNumber' class='cKeyNumber' name='KeyNumber' value=" + this.DataId + " onchange='ChecKeyNumber();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                    else
                        $('#DVKeyNumber').append($("<label><input type='checkbox' id='ChkKeyNumber' class='cKeyNumber' name='KeyNumber' value=" + this.DataId + " onchange='ChecKeyNumber();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReference(Ctrl, BindType, SelValue, SearchText) {
    $("#KeyReferenceSelAll").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Key_Number = $("#txtKeyNumber").val();

    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();

    $('#DVReference').find('label').remove();
    $('#DVReference').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , AccIds: JSON.stringify(AccIds), Typeids: JSON.stringify(Typeids), Sizeids: JSON.stringify(Sizeids), colourids: JSON.stringify(colourids), Process: JSON.stringify(Process)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVReference').find('label').remove();
            $('#DVReference').find('br').remove();
            $('#DVReference').append("<br/>");
            $.each(response.d, function () {
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    if (SelValue == this.DataId)
                        $('#DVReference').append($("<label><input type='checkbox' checked='checked'  id='ChkReference' class='cReference' name='Reference' value=" + this.DataId + " onchange='ChecReference();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                    else
                        $('#DVReference').append($("<label><input type='checkbox' id='ChkReference' class='cReference' name='Reference' value=" + this.DataId + " onchange='ChecReference();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//
function BindAccessory(Ctrl, BindType, SearchText) {
    $("#AccessorySelAll").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Key_Number = $("#txtKeyNumber").val();

    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();

    $('#DVAccessory').find('label').remove();
    $('#DVAccessory').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , AccIds: JSON.stringify(AccIds), Typeids: JSON.stringify(Typeids), Sizeids: JSON.stringify(Sizeids), colourids: JSON.stringify(colourids), Process: JSON.stringify(Process)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVAccessory').find('label').remove();
            $('#DVAccessory').find('br').remove();
            $('#DVAccessory').append("<br/>");
            $.each(response.d, function () {
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    $('#DVAccessory').append($("<label><input type='checkbox' id='ChkAccessory' class='cAccessory' name='Accessory' value=" + this.DataId + " onchange='CheckAccessory();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindMatType(Ctrl, BindType, SearchText) {
    $("#MatTypeSelAll").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Key_Number = $("#txtKeyNumber").val();

    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();

    $('#DVMatType').find('label').remove();
    $('#DVMatType').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , AccIds: JSON.stringify(AccIds), Typeids: JSON.stringify(Typeids), Sizeids: JSON.stringify(Sizeids), colourids: JSON.stringify(colourids), Process: JSON.stringify(Process)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVMatType').find('label').remove();
            $('#DVMatType').find('br').remove();
            $('#DVMatType').append("<br/>");
            $.each(response.d, function () {
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    $('#DVMatType').append($("<label><input type='checkbox' id='ChkMatType' class='cMatType' name='MatType' value=" + this.DataId + " onchange='CheckMatType();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindSize(Ctrl, BindType, SearchText) {
    $("#SizeSelAll").prop('checked', false);
    
    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Key_Number = $("#txtKeyNumber").val();

    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();

    $('#DVSize').find('label').remove();
    $('#DVSize').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , AccIds: JSON.stringify(AccIds), Typeids: JSON.stringify(Typeids), Sizeids: JSON.stringify(Sizeids), colourids: JSON.stringify(colourids), Process: JSON.stringify(Process)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVSize').find('label').remove();
            $('#DVSize').find('br').remove();
            $('#DVSize').append("<br/>");
            $.each(response.d, function () {
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    $('#DVSize').append($("<label><input type='checkbox' id='ChkSize' class='cSize' name='Size' value=" + this.DataId + " onchange='CheckSize();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindColour(Ctrl, BindType, SearchText) {
    $("#ColourSelAll").prop('checked', false);
    

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Key_Number = $("#txtKeyNumber").val();
    var AccIds = $("#HAccId").val();
    var Typeids = $("#HTypeId").val();
    var Sizeids = $("#HSizeId").val();
    var colourids = $("#HColourId").val();
    var Process = $("#DDLProcess").find('option:selected').val();

    $('#DVColour').find('label').remove();
    $('#DVColour').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , AccIds: JSON.stringify(AccIds), Typeids: JSON.stringify(Typeids), Sizeids: JSON.stringify(Sizeids), colourids: JSON.stringify(colourids), Process: JSON.stringify(Process)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVColour').find('label').remove();
            $('#DVColour').find('br').remove();
            $('#DVColour').append("<br/>");
            $.each(response.d, function () {
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    $('#DVColour').append($("<label><input type='checkbox' id='ChkColour' class='cColour' name='Colour' value=" + this.DataId + " onchange='CheckColour();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//
function MultipleSelect() {
    $("#DDLStyle").click(function () {
        $("#DDL_Style").slideToggle();

    });
    $("#DVStyle").mouseout(function (event) {
        var list = traverseChildren(DVStyle);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }

        $("#DDL_Style").slideToggle();

        if ($("#txtStyleNO").val() != $('#DDLStyle').attr('title')) {

            $("#KeyNumberSelAll").prop("checked", false);
            $("#txtKeyNumber").val('-Key Number-');

            BindKeyNO('DDLKeyNumber', 3, 0, '');
            BindAccessory('Accessory', 6, '');
            $('#DDLStyle').attr('title', $("#txtStyleNO").val());
        }


    });
    $("#txtStyleNO").click(function () {
        $("#DDL_Style").slideToggle();
    });
    //$("#txtStyleNO").bind("keyup", function (e) {
    //    $("#DDL_Style").slideToggle();
    //});
    ////
    $("#DDLKeyNumber").click(function () {
        $("#DDL_KeyNumber").slideToggle();
    });
    $("#DVKeyNumber").mouseout(function (event) {

        var list = traverseChildren(DVKeyNumber);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }

        $("#DDL_KeyNumber").slideToggle();
        if ($("#txtKeyNumber").val() != $('#DDLKeyNumber').attr('title')) {
            $('#DDLKeyNumber').attr('title', $("#txtKeyNumber").val());

            $("#KeyReferenceSelAll").prop("checked", false);
            $("#txtReference").val('-Reference No-');
            BindReference('DDLReference', 4, 0, '');
            BindCommondDropDown('DDLProcess', 10, 'Process', 0);

            //  BindGrid(5);
            // BindDetailGrid(11);
        }

    });
    $("#txtKeyNumber").click(function () {
        $("#DDL_KeyNumber").slideToggle();
    });
    //$("#txtKeyNumber").bind("keyup", function (e) {
    //    $("#DDL_KeyNumber").slideToggle();
    //});
    //
    $("#DDLReference").click(function () {
        $("#DDL_Reference").slideToggle();
        //BindGrid(5);
        BindDetailGrid(11);
    });
    $("#DVReference").mouseout(function (event) {
        var list = traverseChildren(DVReference);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }

        $("#DDL_Reference").slideToggle();

        if ($("#txtReference").val() != $('#DDLReference').attr('title')) {
            BindDetailGrid(11);
           // BindGrid(5);
            $('#DDLReference').attr('title', $("#txtReference").val());
        }


    });
    $("#txtReference").click(function () {
        $("#DDL_Reference").slideToggle();
        // BindDetailGrid(11);
        /// BindGrid(5);

    });
    //$("#txtReference").bind("keyup", function (e) {
    //    $("#DDL_Reference").slideToggle();
    //});
    //
    $("#DDLAccessory").click(function () {
        $("#DDL_Accessory").slideToggle();
    });
    $("#DVAccessory").mouseout(function (event) {
        var list = traverseChildren(DVAccessory);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }
        $("#DDL_Accessory").slideToggle();
        if ($("#txtAccessory").val() != $('#DDLAccessory').attr('title')) {
            $('#DDLAccessory').attr('title', $("#txtAccessory").val());
            BindMatType('', 7, '');
            BindDetailGrid(11);
          //  BindGrid(5);

        }

    });
    $("#txtAccessory").click(function () {
        $("#DDL_Accessory").slideToggle();
    });
    //$("#txtAccessory").bind("keyup", function (e) {
    //    $("#DDL_Accessory").slideToggle();
    //});

    //
    $("#DDLMatType").click(function () {
        $("#DDL_MatType").slideToggle();
    });
    $("#DVMatType").mouseout(function (event) {
        var list = traverseChildren(DVMatType);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }
        $("#DDL_MatType").slideToggle();
        if ($("#txtMatType").val() != $('#DDLMatType').attr('title')) {
            $('#DDLMatType').attr('title', $("#txtMatType").val());
            BindSize('', 8,'');
            BindDetailGrid(11);
           // BindGrid(5);

        }

    });
    $("#txtMatType").click(function () {
        $("#DDL_MatType").slideToggle();
    });
    //$("#txtMatType").bind("keyup", function (e) {
    //    $("#DDL_MatType").slideToggle();
    //});
    //
    $("#DDLSize").click(function () {
        $("#DDL_Size").slideToggle();
    });
    $("#DVSize").mouseout(function (event) {
        var list = traverseChildren(DVSize);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }
        $("#DDL_Size").slideToggle();
        if ($("#txtSize").val() != $('#DDLSize').attr('title')) {
            $('#DDLSize').attr('title', $("#txtSize").val());
            BindColour('', 9,'');
            BindDetailGrid(11);
          //  BindGrid(5);

        }

    });
    $("#txtSize").click(function () {
        $("#DDL_Size").slideToggle();
    });
    //$("#txtSize").bind("keyup", function (e) {
    //    $("#DDL_Size").slideToggle();
    //});
    //
    $("#DDLColour").click(function () {
        $("#DDL_Colour").slideToggle();
    });
    $("#DVColour").mouseout(function (event) {
        var list = traverseChildren(DVColour);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }
        $("#DDL_Colour").slideToggle();
        if ($("#txtColour").val() != $('#DDLColour').attr('title')) {
            $('#DDLColour').attr('title', $("#txtColour").val());
            BindDetailGrid(11);
            // BindGrid(5);

        }

    });
    $("#txtColour").click(function () {
        $("#DDL_Colour").slideToggle();
    });
    //$("#txtColour").bind("keyup", function (e) {
    //    $("#DDL_Colour").slideToggle();
    //});
}
function traverseChildren(elem) {
    var children = [];
    var q = [];
    q.push(elem);
    while (q.length > 0) {
        var elem = q.pop();
        children.push(elem);
        pushAll(elem.children);
    }
    function pushAll(elemArray) {
        for (var i = 0; i < elemArray.length; i++) {
            q.push(elemArray[i]);
        }
    }
    return children;
}
function CheckStyle() {

    var CheckedData = $(".cStyleNo:checked").length;
    var AllData = $(".cStyleNo").length;

    if (CheckedData == AllData) {
        $("#StyleNoSelAll").prop("checked", true);
    }
    else {
        $("#StyleNoSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cStyleNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HStyleId").val(Values);
    //  $('#DDLStyle').attr('title', text);
    $('#txtStyleNO').attr('title', text);

    if (text != '') {
        $("#txtStyleNO").val(text);
    }
    else {
        $("#txtStyleNO").val('-Style-');

    }


}
function CheckedStyleAll() {

    $(".cStyleNo").prop('checked', $("#StyleNoSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cStyleNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });
    $("#HStyleId").val(Values);
    ///$('#DDLStyle').attr('title', text);
    $('#txtStyleNO').attr('title', text);
    if (text != '') {
        $("#txtStyleNO").val(text);
        $('#txtStyleNO').attr('title', text);
    }
    else {
        $("#txtStyleNO").val('-Style-');
    }
}
function ChecKeyNumber() {

    var CheckedData = $(".cKeyNumber:checked").length;
    var AllData = $(".cKeyNumber").length;

    if (CheckedData == AllData) {
        $("#KeyNumberSelAll").prop("checked", true);
    }
    else {
        $("#KeyNumberSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cKeyNumber:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $('#txtKeyNumber').attr('title', text);

    if (text != '') {
        $("#txtKeyNumber").val(text);

    }
    else {
        $("#txtKeyNumber").val('-Key Number-');
    }
    //$('#DDLKeyNumber').attr('title', text);

}
function CheckedKeyNumberAll() {

    $(".cKeyNumber").prop('checked', $("#KeyNumberSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cKeyNumber:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });



    $('#txtKeyNumber').attr('title', text);

    if (text != '') {
        $("#txtKeyNumber").val(text);
    }
    else {
        $("#txtKeyNumber").val('-Key Number-');
    }
    // $('#DDLKeyNumber').attr('title', text);
}
function ChecReference() {

    var CheckedData = $(".cReference:checked").length;
    var AllData = $(".cReference").length;

    if (CheckedData == AllData) {
        $("#KeyReferenceSelAll").prop("checked", true);
    }
    else {
        $("#KeyReferenceSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cReference:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $('#txtReference').attr('title', text);
    if (text != '') {
        $("#txtReference").val(text);
    }
    else {
        $("#txtReference").val('-Reference No-');
    }


    // $('#DDLReference').attr('title', text);

}
function CheckedReferenceAll() {

    $(".cReference").prop('checked', $("#KeyReferenceSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cReference:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $('#txtReference').attr('title', text);
    if (text != '')
        $("#txtReference").val(text);
    else
        $("#txtReference").val('-Reference No-');

    //  $('#DDLReference').attr('title', text);
}
//
function CheckAccessory() {

    var CheckedData = $(".cAccessory:checked").length;
    var AllData = $(".cAccessory").length;

    if (CheckedData == AllData) {
        $("#AccessorySelAll").prop("checked", true);
    }
    else {
        $("#AccessorySelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cAccessory:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HAccId").val(Values);
    $('#txtAccessory').attr('title', text);
    if (text != '')
        $("#txtAccessory").val(text);
    else
        $("#txtAccessory").val('-Accessory-');

    // $('#DDLAccessory').attr('title', text);

}
function CheckedAccessoryAll() {

    $(".cAccessory").prop('checked', $("#AccessorySelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cAccessory:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HAccId").val(Values);
    $('#txtAccessory').attr('title', text);
    if (text != '')
        $("#txtAccessory").val(text);
    else
        $("#txtAccessory").val('-Accessory-');

    //$('#DDLAccessory').attr('title', text);
}
//
function CheckMatType() {

    var CheckedData = $(".cMatType:checked").length;
    var AllData = $(".cMatType").length;

    if (CheckedData == AllData) {
        $("#MatTypeSelAll").prop("checked", true);
    }
    else {
        $("#MatTypeSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cMatType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HTypeId").val(Values);
    $('#txtMatType').attr('title', text);
    if (text != '')
        $("#txtMatType").val(text);
    else
        $("#txtMatType").val('-Type-');
    //$('#DDLMatType').attr('title', text);

}
function CheckedMatTypeAll() {

    $(".cMatType").prop('checked', $("#MatTypeSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cMatType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HTypeId").val(Values);

    $('#txtMatType').attr('title', text);
    if (text != '')
        $("#txtMatType").val(text);
    else
        $("#txtMatType").val('-Type-');

    //$('#DDLMatType').attr('title', text);
}
//
function CheckSize() {

    var CheckedData = $(".cSize:checked").length;
    var AllData = $(".cSize").length;

    if (CheckedData == AllData) {
        $("#SizeSelAll").prop("checked", true);
    }
    else {
        $("#SizeSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cSize:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HSizeId").val(Values);
    $('#txtSize').attr('title', text);
    if (text != '')
        $("#txtSize").val(text);
    else
        $("#txtSize").val('-Size-');

    // $('#DDLSize').attr('title', text);

}
function CheckedSizeAll() {

    $(".cSize").prop('checked', $("#SizeSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cSize:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HSizeId").val(Values);
    $('#txtSize').attr('title', text);

    if (text != '')
        $("#txtSize").val(text);
    else
        $("#txtSize").val('-Size-');

    // $('#DDLSize').attr('title', text);
}
//
function CheckColour() {

    var CheckedData = $(".cColour:checked").length;
    var AllData = $(".cColour").length;

    if (CheckedData == AllData) {
        $("#ColourSelAll").prop("checked", true);
    }
    else {
        $("#ColourSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cColour:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HColourId").val(Values);
    $('#txtColour').attr('title', text);

    if (text != '')
        $("#txtColour").val(text);
    else
        $("#txtColour").val('-Colour-');

    //$('#DDLColour').attr('title', text);

}
function CheckedColourAll() {

    $(".cColour").prop('checked', $("#ColourSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cColour:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HColourId").val(Values);

    $('#txtColour').attr('title', text);
    if (text != '')
        $("#txtColour").val(text);
    else
        $("#txtColour").val('-Colour-');

    // $('#DDLColour').attr('title', text);
}
//
function Save() {
    var Gridmaindata = GetMainValue();
    var GridSummarydata = GetSummaryValue();

    var Party = $("#DDLParty").find("Option:selected").val();
    var Status = $("#DDLStatus").find("Option:selected").text();
    var PurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
    var Buyer = $("#DDLBuyer").find("Option:selected").val();
    var DIssueTo = $("#DDLIssueTo").find("Option:selected").text();
    var Type = $("#DDLType").find("Option:selected").text();

    var Ch_WiseRemarks = $("#TxtRemarks").val();
    var ChallanNo = $("#LblChallanNo").text();
    var Challandate = $("#txtChallanDt").val();


    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var Mode = $("#HMode").val()

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Gridmaindata:" + JSON.stringify(Gridmaindata) + ",GridSummarydata:" + JSON.stringify(GridSummarydata) + ",Party:" + JSON.stringify(Party) + ",Ch_WiseRemarks:" + JSON.stringify(Ch_WiseRemarks) +
            ",ChallanNo:" + JSON.stringify(ChallanNo) + ",Challandate:" + JSON.stringify(Challandate) +
             ",Status:" + JSON.stringify(Status) + ",PurchaseType:" + JSON.stringify(PurchaseType) + ",DIssueTo:" + JSON.stringify(DIssueTo) + ",Buyer:" + JSON.stringify(Buyer) +
             ",Compcode:" + JSON.stringify(Compcode) + ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",Username:" + JSON.stringify(Username) +
             ",Compname:" + JSON.stringify(Compname) + ",Mode:" + JSON.stringify(Mode) + ",Type:" + JSON.stringify(Type) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var ArrChallanwithRet = response.d.split('$');
            if (ArrChallanwithRet[0] == "A") {
                alert(ArrChallanwithRet[1]);
                $("#btnSave").show();
                return;
            }
            else if (parseInt(ArrChallanwithRet[0]) > 0) {
                if ($("#LblChallanNo").text() != 'ArrChallanwithRet[1]')
                    $("#LblChallanNo").text(ArrChallanwithRet[1]);
                alert("Record saved Sucessfully ! ( " + ArrChallanwithRet[1] + " )");
                PrintChallan();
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
    var idDetails = jQuery("#GrdIssueChallanDetail").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var Key_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
        var StyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
        var AccName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'ACCESSORY');
        var TYPEName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TYPE');
        var SizeName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Size');
        var ColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
        var UOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
        var Process = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
        var UOMID = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOMID');


        var UniqueName = Key_Number + '' + StyleName + '' + AccName + '' + TYPEName + '' + SizeName + '' + ColourName + '' + UOM + '' + Process;
        //var ShowItem = "Key Number: " + Key_Number + " Style: " + StyleName + " Accessory: " + AccName + " Type: " + TYPEName + " Size :" + SizeName + " Colour :" + ColourName;

        var ShowItem = "Stock Available in item - " + AccName + "  " + TYPEName + " " + SizeName + " " + ColourName + " in Style " + StyleName + "(" + Key_Number + ") is :=";

        if ($('#TxtCurrentIssueDet' + CurrRow).val() != 0 || $("#HMode").val() == '1') {

            GridJdata[Arrindex] = {
                "Key_Number": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number')
                , "StyleId": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleId')
                , "AccID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'AccID')
                , "TypeID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TypeID')
                , "SizeID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'SizeID')
                , "ColorID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'ColorID')
                , "CurrQty": $('#TxtCurrentIssueDet' + CurrRow).val()
                , "Remarks": $('#TxtRemarksDet' + CurrRow).val()
                , "UniqueName": UniqueName
                , "Process": Process
                , "UOM": UOMID
                , "Po_no": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Po_no')
                , "Edp_Number": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Edp_Number')
                , "Style_fab_id": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Style_fab_id')
                , "ShowItem": ShowItem

            }
            Arrindex += 1;
        }

    }
    return GridJdata;
}

function GetSummaryValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
        var StyleName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleNo');
        var AccName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ACCESSORY');
        var TYPEName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TYPE');
        var SizeName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Size');
        var ColourName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour');
        var UOM = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM');
        var Process = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process');
        var UOMID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOMID');


        var UniqueName = Key_Number + '' + StyleName + '' + AccName + '' + TYPEName + '' + SizeName + '' + ColourName + '' + UOM + '' + Process;
        //var ShowItem = "Key Number: " + Key_Number + " Style: " + StyleName + " Accessory: " + AccName + " Type: " + TYPEName + " Size :" + SizeName + " Colour :" + ColourName;

        var ShowItem = "Stock Available in item - " + AccName + "  " + TYPEName + " " + SizeName + " " + ColourName + " in Style " + StyleName + "(" + Key_Number + ") is :=";

        if ($('#TxtCurrentIssue' + CurrRow).val() != 0 || $("#HMode").val() == '1') {

            GridJdata[Arrindex] = {
                "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number')
                , "StyleId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId')
                , "AccID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AccID')
                , "TypeID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TypeID')
                , "SizeID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SizeID')
                , "ColorID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID')
                , "CurrQty": $('#TxtCurrentIssue' + CurrRow).val()
                , "Remarks": $('#TxtRemarks' + CurrRow).val()
                , "UniqueName": UniqueName
                , "Process": Process
                , "UOM": UOMID
                , "Po_no": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Po_no')
                , "Edp_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Edp_Number')
                , "Style_fab_id": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Style_fab_id')
                , "ShowItem": ShowItem

            }
            Arrindex += 1;
        }

    }
    return GridJdata;
}

function GetBigGrnValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdGrnwiseAll").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        if ($('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Recvd_qty') != 0) {

            GridJdata[Arrindex] = {
                "GRNID": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'GRNID')
                , "Grn_no": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Grn_no')
                , "OldQty": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Recvdqty')
                , "NewQty": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Recvd_qty')
                , "UniQueName": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'UniQueName')
            }
            Arrindex += 1;
        }

    }
    return GridJdata;
}
//
function BindGrnWise(RowNo) {


    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();

    var Style = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
    var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');

    var ReferenceNo = $("#txtReference").val();

    var AccIds = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'AccID');
    var Typeids = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TypeID');
    var Sizeids = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SizeID');
    var colourids = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
    var UOMID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOMID');
    var Process = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var BindType = 5;

    $('#GrdGrnwise').jqGrid('GridUnload');

    $("#GrdGrnwise").jqGrid({
        url: URL + "/BindGrnWise",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, Type: Type, PurStatus: PurStatus, PurchaseType: PurchaseType, IssueTo: IssueTo, Party: Party, Buyer: Buyer
            , Style: Style, Key_Number: Key_Number, Bind: BindType, ReferenceNo: ReferenceNo, AccIds: AccIds, Typeids: Typeids
            , Sizeids: Sizeids, colourids: colourids, UOMID: UOMID, Process: Process
        },
        colNames: ['Id', 'Grn No', 'RecQty', '', ''],
        colModel: [
                    { name: 'GRNID', index: 'GRNID', align: 'left', width: 100 },
                    { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 100 },
                    { name: 'Recvdqty', index: 'Recvdqty', align: 'right', width: 100 },
                    { name: 'Recvd_qty', index: 'Recvd_qty', align: 'right', width: 100 },
                    { name: 'UniQueName', index: 'UniQueName', align: 'right', width: 100, hidden: true },
        ],

        height: 350,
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

function SplitGRNQty(CurrQty) {

    var idDetails = jQuery("#GrdGrnwise").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        if (parseFloat(CurrQty) > 0) {
            var RecQty = $('#GrdGrnwise').jqGrid('getCell', CurrRow, 'Recvdqty');

            if (parseFloat(RecQty) >= parseFloat(CurrQty)) {
                $('#GrdGrnwise').jqGrid('setCell', CurrRow, 'Recvd_qty', CurrQty);
                CurrQty = 0;
            }
            else {
                $('#GrdGrnwise').jqGrid('setCell', CurrRow, 'Recvd_qty', RecQty);
                CurrQty = parseFloat(CurrQty) - parseFloat(RecQty);
            }
        }
        else {
            $('#GrdGrnwise').jqGrid('setCell', CurrRow, 'Recvd_qty', 0);
        }


    }
}
//
function SplitSummarytoDetail(CurrQty, RowNo) {
    ROwHighLighted(RowNo);
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    if (CurrQty > 0) {
        $("#ImgStock" + RowNo).removeAttr('hidden');
        $("#TxtCurrentIssue" + RowNo).css('width', '65%');
    }
    else {
        $("#ImgStock" + RowNo).attr("hidden", "true");
        $("#TxtCurrentIssue" + RowNo).css('width', '100%');
    }

    var QtyTobeissue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty');
    var CurrQty = $("#TxtCurrentIssue" + RowNo).val();
    if (CurrQty == 0)
        return;

    if (parseFloat(CurrQty) > parseFloat(QtyTobeissue)) {
        alert('Current Qty cant be greater than Qty to Be Issue !');
        $("#TxtCurrentIssue" + RowNo).val(0);
        $("#TxtCurrentIssue" + RowNo).focus();

        $("#ImgStock" + RowNo).attr("hidden", "true");
        $("#TxtCurrentIssue" + RowNo).css('width', '100%');

        return;
    }


    var SKey_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var SStyleName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleNo');
    var SAccName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ACCESSORY');
    var STYPEName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TYPE');
    var SSizeName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Size');
    var SColourName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var SUOM = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM');
    var SProcess = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SUniqueName = SKey_Number + '' + SStyleName + '' + SAccName + '' + STYPEName + '' + SSizeName + '' + SColourName + '' + SUOM + '' + SProcess;

    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];


        var DKey_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
        var DStyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
        var DAccName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'ACCESSORY');
        var DTYPEName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TYPE');
        var DSizeName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Size');
        var DColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
        var DUOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
        var DProcess = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
        var DUniqueName = DKey_Number + '' + DStyleName + '' + DAccName + '' + DTYPEName + '' + DSizeName + '' + DColourName + '' + DUOM + '' + DProcess;

        if (SUniqueName == DUniqueName) {

            // if (parseFloat(CurrQty) > 0) {
            var Qtytobeissue = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'BalQty');

            if (parseFloat(Qtytobeissue) >= parseFloat(CurrQty)) {
                $('#TxtCurrentIssueDet' + CurrRow).val(CurrQty);
                CurrQty = 0;
            }
            else {
                $('#TxtCurrentIssueDet' + CurrRow).val(Qtytobeissue);
                CurrQty = parseFloat(CurrQty) - parseFloat(Qtytobeissue);
            }
            //}


        }

    }
}
//
function ChangeRemark(CurrQty, RowNo) {
    ROwHighLighted(RowNo);
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();


    var SKey_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var SStyleName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleNo');
    var SAccName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ACCESSORY');
    var STYPEName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TYPE');
    var SSizeName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Size');
    var SColourName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var SUOM = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM');
    var SProcess = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SUniqueName = SKey_Number + '' + SStyleName + '' + SAccName + '' + STYPEName + '' + SSizeName + '' + SColourName + '' + SUOM + '' + SProcess;
    var SRemark = $("#TxtRemarks" + RowNo).val();
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = j + 1;


        var DKey_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
        var DStyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
        var DAccName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'ACCESSORY');
        var DTYPEName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TYPE');
        var DSizeName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Size');
        var DColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
        var DUOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
        var DProcess = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
        var DUniqueName = DKey_Number + '' + DStyleName + '' + DAccName + '' + DTYPEName + '' + DSizeName + '' + DColourName + '' + DUOM + '' + DProcess;

        if (SUniqueName == DUniqueName) {
            $("#TxtRemarksDet" + CurrRow).val(SRemark);
        }

    }
}
//
function BindAllGRn() {

    $('#GrdGrnwiseAll').jqGrid('GridUnload')
    $("#GrdGrnwiseAll").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Id', 'Grn No', 'RecQty', '', ''],
        colModel: [
                    { name: 'GRNID', index: 'GRNID', align: 'left', width: 100 },
                    { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 100 },
                    { name: 'Recvdqty', index: 'Recvdqty', align: 'right', width: 100 },
                    { name: 'Recvd_qty', index: 'Recvd_qty', align: 'right', width: 100 },
                    { name: 'UniQueName', index: 'UniQueName', align: 'right', width: 100, hidden: true },
        ],
        height: 350,
        width: 300,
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
//
function TransferDatatoBigGrid() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdGrnwise").getDataIDs();
    var idDetailsAll = jQuery("#GrdGrnwiseAll").getDataIDs();
    var UniqueName = $("#DialogStock").data('UniqueName');

    var Arrindex = 0;
    for (var i = 0; i < idDetailsAll.length; i++) {
        var CurrRow = i + 1;
        if (UniqueName != $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'UniQueName')) {
            GridJdata[Arrindex] = {
                "GRNID": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'GRNID')
                , "Grn_no": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Grn_no')
                , "Recvd_qty": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Recvd_qty')
                , "Recvdqty": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Recvdqty')
                , "UniQueName": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'UniQueName')
            }

            Arrindex += 1;
        }
    }



    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        GridJdata[Arrindex] = {
            "GRNID": $('#GrdGrnwise').jqGrid('getCell', CurrRow, 'GRNID')
            , "Grn_no": $('#GrdGrnwise').jqGrid('getCell', CurrRow, 'Grn_no')
            , "Recvd_qty": $('#GrdGrnwise').jqGrid('getCell', CurrRow, 'Recvd_qty')
            , "Recvdqty": $('#GrdGrnwise').jqGrid('getCell', CurrRow, 'Recvdqty')
            , "UniQueName": $('#GrdGrnwise').jqGrid('getCell', CurrRow, 'UniQueName')
        }

        Arrindex += 1;
    }
    jQuery("#GrdGrnwiseAll").jqGrid("clearGridData");
    var Reccount = 0;
    var mydata = GridJdata;
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdGrnwiseAll").jqGrid('addRowData', Reccount, mydata[i]);
    }

}
function TransferBigtoSmall() {

    var GridJdata = new Array();

    var idDetailsAll = jQuery("#GrdGrnwiseAll").getDataIDs();
    var Arrindex = 0;
    var UniqueName = $("#DialogStock").data('UniqueName');

    for (var i = 0; i < idDetailsAll.length; i++) {
        var CurrRow = i + 1;
        if (UniqueName == $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'UniQueName')) {

            GridJdata[Arrindex] = {
                "GRNID": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'GRNID')
                , "Grn_no": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Grn_no')
                , "Recvd_qty": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Recvd_qty')
                , "Recvdqty": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'Recvdqty')
                , "UniQueName": $('#GrdGrnwiseAll').jqGrid('getCell', CurrRow, 'UniQueName')
            }
            Arrindex += 1;
        }

    }
    var Reccount = 0;
    jQuery("#GrdGrnwise").jqGrid("clearGridData");

    var mydata = GridJdata;
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdGrnwise").jqGrid('addRowData', Reccount, mydata[i]);
    }
    return mydata.length;
}
function BindChallan() {

    var Compcode = $("#HCompcode").val();
    var ChallanNo = ($("#txtChallanNo").val() == 'Challan No' ? $("#LblChallanNo").text().substring(0, 4) : $("#txtChallanNo").val());
    $('#DDLChallnNo').find('option').remove();
    var DaysRight = $("#HdaysRight").val();
    var Party = ($("#TxtParty").val() == 'Party' ? "" : $("#TxtParty").val());
    var Buyer = ($("#TxtBuyer").val() == 'Buyer' ? "" : $("#TxtBuyer").val());
    var Style = ($("#TxtStyle").val() == 'Style' ? "" : $("#TxtStyle").val());

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindChallan",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), ChallanNo: JSON.stringify(ChallanNo), DaysRight: JSON.stringify(DaysRight)
            , Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var Count = 1;
            $.each(response.d, function () {
                $('#DDLChallnNo').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindOpenGrid() {


    var Party = ($("#TxtParty").val() == 'Party' ? "" : $("#TxtParty").val());
    var Buyer = ($("#TxtBuyer").val() == 'Buyer' ? "" : $("#TxtBuyer").val());
    var Style = ($("#TxtStyle").val() == 'Style' ? "" : $("#TxtStyle").val());

    var Compcode = $("#HCompcode").val();
    var ChallanNo = ($("#txtChallanNo").val() == 'Challan No' ? $("#LblChallanNo").text().substring(0, 4) : $("#txtChallanNo").val());
    var DaysRight = $("#HdaysRight").val();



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
            Compcode: Compcode, ChallanNo: ChallanNo, DaysRight: DaysRight, Party: Party, Buyer: Buyer, Style: Style
        },
        colNames: ['', 'Challan No', 'Challan dt', 'Party', 'Buyer', 'Style No', 'Key Number', '', '', '', '', '', '', '', '', ''],
        colModel: [
                   { name: 'ChkChallan', index: 'ChkChallan', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, sortable: false, formatter: ChallanCheckBox },
                    { name: 'ChallanNo', index: 'ChallanNo', align: 'left', width: 80 },
                    { name: 'Challandt', index: 'Challandt', align: 'left', width: 80 },
                    { name: 'Party', index: 'Party', align: 'left', width: 150 },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 150 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 150 },
                    { name: 'key_number', index: 'key_number', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 80, hidden: true },
                    { name: 'status', index: 'status', align: 'left', width: 80, hidden: true },
                    { name: 'Jobber', index: 'Jobber', align: 'left', width: 80, hidden: true },
                    { name: 'import', index: 'import', align: 'left', width: 80, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'left', width: 80, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'left', width: 80, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'left', width: 80, hidden: true },
                    { name: 'Po_no', index: 'Po_no', align: 'left', width: 80, hidden: true },
                    { name: 'Remarks', index: 'Remarks', align: 'left', width: 80, hidden: true },

        ],

        height: 350,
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
function BindEditableControl(RowNo) {

    var Process = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Process');
    var status = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'status');
    var Jobber = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Jobber');
    var Import = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'import');
    var Vendor = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Vendor');
    var BuyerId = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'BuyerId');
    var StyleId = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'StyleId');
    var StyleId = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'StyleId');
    var STYLENO = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'STYLENO');
    var key_number = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'key_number');
    var Po_no = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Po_no');
    var ChallanNo = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'ChallanNo');
    var Challandt = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Challandt');
    var Remarks = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Remarks');

    $("#DDLType option").filter(function (index) { return $(this).text() === Process }).attr('selected', 'selected');
    $("#DDLStatus option").filter(function (index) { return $(this).text() === status }).attr('selected', 'selected');
    $("#DDLPurchaseType option").filter(function (index) { return $(this).val() === Import }).attr('selected', 'selected');
    $("#DDLParty option").filter(function (index) { return $(this).val() === Vendor }).attr('selected', 'selected');

    BindCommondDropDown('DDLBuyer', 1, 'Buyer', BuyerId);

    $("#LblChallanNo").text(ChallanNo);
    $("#TxtRemarks").val(Remarks);
    Challandt = Challandt.replace(' ', '-').replace(' ', '-');
    $("#txtChallanDt").val(Challandt);



    setTimeout(function () {
        BindStyle('DDLStyle', 2, StyleId, '');
        $("#txtStyleNO").val(STYLENO);
        $("#HStyleId").val(StyleId);
    }, 800);

    setTimeout(function () {
        BindKeyNO('DDLKeyNumber', 3, key_number, '');
        $("#txtKeyNumber").val(key_number);
    }, 1000);

    setTimeout(function () {
        BindReference('DDLReference', 4, Po_no, '');
        $("#txtReference").val(Po_no);
    }, 1300);
    setTimeout(function () {
        BindDetailGrid(2);
        BindGrid(3);

    }, 4000);
}
function DisableEditMode(Type) {

    $("#txtChallanDt").prop('disabled', Type);
    $("#DDLType").prop('disabled', Type);
    $("#DDLStatus").prop('disabled', Type);
    $("#DDLPurchaseType").prop('disabled', Type);
    //$("#DDLIssueTo").prop('disabled', Type);
    $("#DDLParty").prop('disabled', Type);
    $("#DDLBuyer").prop('disabled', Type);
    $("#DDLStyle").prop('disabled', Type);
    $("#txtStyleNO").prop('disabled', Type);

    $("#DDLKeyNumber").prop('disabled', Type);
    $("#txtKeyNumber").prop('disabled', Type);
    $("#txtReference").prop('disabled', Type);
    $("#DDLReference").prop('disabled', Type);
    $("#txtAccessory").prop('disabled', Type);
    $("#DDLAccessory").prop('disabled', Type);
    $("#txtMatType").prop('disabled', Type);
    $("#DDLMatType").prop('disabled', Type);
    $("#txtSize").prop('disabled', Type);
    $("#DDLSize").prop('disabled', Type);
    $("#txtColour").prop('disabled', Type);
    $("#DDLColour").prop('disabled', Type);
    $("#DDLProcess").prop('disabled', Type);
    ResetControl();


}
function validateSave() {
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var StyleId = $("#HStyleId").val();
    var KeyNo = $("#txtKeyNumber").val();
    var StyleNO = $("#txtStyleNO").val();
    var RefNo = $("#txtReference").val();
    var Challano = $("#LblChallanNo").text();
    var Ch_date = $("#txtChallanDt").val();
    if (Challano == '' || Challano == 'XXXXXXXXX') {
        alert('Challan No Not found !');
        return false;
    }

    if (Ch_date == '') {
        alert('Please Select Challan Date  !');
        return false;
    }
    if (Buyer == 0) {
        alert('Please Select Buyer !');
        return false;
    }

    if (StyleId == '' || StyleNO == '') {
        alert('Please Select Style !');
        return false;
    }

    if (KeyNo == '') {
        alert('Please Select Key Number !');
        return false;
    }
    if (RefNo == '') {
        alert('Please Select Reference No !');
        return false;
    }


    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    var CheckGrid = '0';
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = j + 1;
        var CurrQty = $('#TxtCurrentIssueDet' + CurrRow).val();
        if (parseFloat(CurrQty) > 0) {
            CheckGrid = '1';
        }

    }
    if (CheckGrid == '0') {
        alert('Please enter value against any item  to save !');
        return false;
    }


    //var rowCount = $('#GrdStock tr').length;
    //var CheckStcok = 0;

    //var rowCount = $('#GrdStock tr').length;
    //var SomQty = 0;
    //for (var k = 1; k < rowCount; k++) {
    //    SomQty = parseFloat($("#TxtStockQty" + k).val());
    //    if (SomQty != '' && SomQty != 0)
    //        CheckStcok = 1;
    //}

    //if (CheckStcok == 0) {
    //    alert('Stock Not found  !');
    //    return false;
    //}

}
function PrintChallan() {
    if ($("#LblChallanNo").text() == 'XXXXXXXXX' || $("#LblChallanNo").text() == '') {
        alert('Please check Challan No.');
        return;
    }

    var url = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=A&Compcode=" + $("#HCompcode").val() + "";
    window.open(url, 'popup_IssueAccippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}
function ROwHighLighted(RowId) {

    $('.ui-state-highlight').css('background', 'none');
    $('.ui-widget-content').css('background', 'white');
    $('.jqgrow ui-row-ltr').css('background', 'none');
    $('.ui-state-highlight').css('background', 'none');
    $('#GrdIssueChallan').find('#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');
    //$('#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');
}
function TransferStock() {
    GRNQty = $("#TxtBreakQty").val();
    if (GRNQty == '' || GRNQty == '0') {
        alert('Please Enter Qty !');
        return;
    }

    var TblCount = $('#GrdReusableStock tr').length;

    var check = $("#TxtCurrStockQtyR1").val();

    if (typeof check === 'undefined') {

        alert('No Record To save !');
        return;
    }

    $("#BtnTransfer").prop("disabled", true);

    TarnsferReusable();
}
function TarnsferReusable() {

    var Gridmaindata = GetStocKGridData()

    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();


    $.ajax({
        type: 'POST',
        url: URL + "/TransferStockData",
        data: "{StockClass:" + JSON.stringify(Gridmaindata) + ",Compcode:" + JSON.stringify(Compcode) +
                ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",USERNM:" + JSON.stringify(Username) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert("Record Transfered Sucessfully !");
                var RowNo = $("#DialogStock").data('MainGridRowNo');
                BindStock(RowNo);

            }
            else {
                alert("Some Error occur !");
                $("#BtnTransfer").prop("disabled", false);
            }
        }
    });

}
function BreakStock() {
    var MainBreakableQty = $("#TxtBreakQty").val();
    var TotIssQty = 0;
    var TblCount = $('#GrdReusableStock tr').length;
    for (var i = 1; i < TblCount; i++) {
        TotIssQty += parseFloat($("#HStylewiseQty" + i).val());
    }
    if (parseFloat(TotIssQty) < parseFloat(MainBreakableQty)) {
        alert('Can`t be enter more than Stock Qty !');
        $("#TxtBreakQty").val(0);
        return;
    }


    var rowCount = $('#GrdReusableStock tr').length;
    var SomQty = 0;
    for (var k = 1; k < rowCount; k++) {
        var RowNO = k;

        var StyleId = $("#HStyleIdR" + RowNO).val();
        var Key_Number = $("#HKeyNumberR" + RowNO).val();
        var AccId = $("#HAccIdR" + RowNO).val();
        var TypeId = $("#HTypeIdR" + RowNO).val();
        var SizeId = $("#HSizeIdR" + RowNO).val();
        var ColourId = $("#HColourIdR" + RowNO).val();
        var ActQty = $("#HStylewiseQty" + RowNO).val();

        if (parseFloat(MainBreakableQty) > 0) {

            if (parseFloat(MainBreakableQty) > parseFloat(ActQty)) {
                $("#TxtCurrStockQtyR" + RowNO).val(ActQty);
                MainBreakableQty = parseFloat(MainBreakableQty) - parseFloat(ActQty);
            }
            else {
                $("#TxtCurrStockQtyR" + RowNO).val(parseFloat(MainBreakableQty).toFixed(2));
                MainBreakableQty = 0;
            }
        }
        else {
            $("#TxtCurrStockQtyR" + RowNO).val(0);
        }

    }


}
function GetStocKGridData() {
    var GridJdata = new Array();
    var Arrindex = 0;

    var NewKey_Number = "";
    var NewStyleId = "0";
    var NewAccId = "0";
    var NewTypeId = "0";
    var NewSizeId = "0";
    var NewColourId = "0";
    var NewUOMID = "0";
    var NewProcess = "";
    var NewBuyer = "0";
    var GRNQty = "0";
    var Compcode = $("#HCompcode").val();
    var MainGridRowNo = $("#DialogStock").data('MainGridRowNo');

    NewKey_Number = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Key_Number');
    NewStyleId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'StyleId');
    NewAccId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'AccID');
    NewTypeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'TypeID');
    NewSizeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'SizeID');
    NewColourId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'ColorID');
    NewUOMID = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'UOMID');
    NewProcess = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Process');
    NewBuyer = $("#DDLBuyer").find('option:selected').val();

    var rowCount = $('#GrdReusableStock tr').length;
    for (var k = 1; k < rowCount; k++) {
        var RowNO = k;

        var Qty = $("#TxtCurrStockQtyR" + k).val();
        var OldStyleId = $("#HStyleIdR" + RowNO).val();
        var OldAccId = $("#HAccIdR" + RowNO).val();
        var OldTypeId = $("#HTypeIdR" + RowNO).val();
        var OldSizeId = $("#HSizeIdR" + RowNO).val();
        var OldColourId = $("#HColourIdR" + RowNO).val();
        var OldKey_Number = $("#HKeyNumberR" + RowNO).val();
        var OldBuyerId = $("#HBuyerID" + RowNO).val();
        var OldChallanNo = $("#HChallanno" + RowNO).val();
        //   GRNQty = $("#TxtBreakQty").val();
        var CurrStockQty = $("#TxtCurrStockQtyR" + RowNO).val();

        if (parseFloat(Qty) > 0) {

            GridJdata[Arrindex] = {

                "NewKey_Number": NewKey_Number
                    , "NewBuyer": NewBuyer
                    , "NewStyleId": NewStyleId
                    , "NewAccId": NewAccId
                    , "NewTypeId": NewTypeId
                    , "NewSizeId": NewSizeId
                    , "NewColourId": NewColourId
                    , "NewUOMID": NewUOMID
                    , "NewProcess": NewProcess
                    , "OldKey_Number": OldKey_Number
                    , "OldStyleId": OldStyleId
                    , "OldAccId": OldAccId
                    , "OldTypeId": OldTypeId
                    , "OldSizeId": OldSizeId
                    , "OldColourId": OldColourId
                    , "OldBuyerId": OldBuyerId
                    , "CurrQty": CurrStockQty
                    , "IssChallanNo": OldChallanNo
                    , "IssCompcode": Compcode

            }
            Arrindex += 1;
        }

    }

    return GridJdata;


}
function SetZeroonDetail(RowNo) {
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();

    var SKey_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var SStyleName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleNo');
    var SAccName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ACCESSORY');
    var STYPEName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TYPE');
    var SSizeName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Size');
    var SColourName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var SUOM = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM');
    var SProcess = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SUniqueName = SKey_Number + '' + SStyleName + '' + SAccName + '' + STYPEName + '' + SSizeName + '' + SColourName + '' + SUOM + '' + SProcess;

    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];


        var DKey_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
        var DStyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
        var DAccName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'ACCESSORY');
        var DTYPEName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TYPE');
        var DSizeName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Size');
        var DColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
        var DUOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
        var DProcess = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
        var DUniqueName = DKey_Number + '' + DStyleName + '' + DAccName + '' + DTYPEName + '' + DSizeName + '' + DColourName + '' + DUOM + '' + DProcess;

        if (SUniqueName == DUniqueName) {
            $('#TxtCurrentIssueDet' + CurrRow).val(0);
        }
    }
}
function SplitGRNStock() {
    var Gridmaindata = GetOtherGridData()

    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();


    $.ajax({
        type: 'POST',
        url: URL + "/SplitGrnStock",
        data: "{StockClass:" + JSON.stringify(Gridmaindata) + ",Compcode:" + JSON.stringify(Compcode) +
                ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",USERNM:" + JSON.stringify(Username) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert("Record Transfered Sucessfully !");
                var RowNo = $("#DialogStock").data('MainGridRowNo');
                BindStock(RowNo);

            }
            else {
                alert("Some Error occur !");
                $("#BtnTransfer").prop("disabled", false);
            }
        }
    });
}
function GetOtherGridData() {
    var GridJdata = new Array();
    var Arrindex = 0;

    var NewKey_Number = "";
    var NewStyleId = "0";
    var NewAccId = "0";
    var NewTypeId = "0";
    var NewSizeId = "0";
    var NewColourId = "0";
    var NewUOMID = "0";
    var NewProcess = "";
    var NewBuyer = "0";
    var GRNQty = "0";
    var Compcode = $("#HCompcode").val();
    var MainGridRowNo = $("#DialogStock").data('MainGridRowNo');

    NewKey_Number = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Key_Number');
    NewStyleId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'StyleId');
    NewAccId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'AccID');
    NewTypeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'TypeID');
    NewSizeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'SizeID');
    NewColourId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'ColorID');
    NewUOMID = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'UOMID');
    NewProcess = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Process');
    NewBuyer = $("#DDLBuyer").find('option:selected').val();

    var rowCount = $('#GrdOtherStock tr').length;
    for (var k = 1; k < rowCount; k++) {
        var RowNO = k;

        // var Qty = $("#TxtStockQtyO" + k).val();
        var OldStyleId = $("#HStyleIdO" + RowNO).val();
        var OldAccId = $("#HAccIdO" + RowNO).val();
        var OldTypeId = $("#HTypeIdO" + RowNO).val();
        var OldSizeId = $("#HSizeIdO" + RowNO).val();
        var OldColourId = $("#HColourIdO" + RowNO).val();
        var OldKey_Number = $("#HKeyNumberO" + RowNO).val();
        var OldBuyerId = $("#HBuyerIDO" + RowNO).val();
        var OldChallanNo = "";


        var CurrStockQty = $("#TxtStockQtyO" + RowNO).val();

        if (parseFloat(CurrStockQty) > 0) {

            GridJdata[Arrindex] = {

                "NewKey_Number": NewKey_Number
                    , "NewBuyer": NewBuyer
                    , "NewStyleId": NewStyleId
                    , "NewAccId": NewAccId
                    , "NewTypeId": NewTypeId
                    , "NewSizeId": NewSizeId
                    , "NewColourId": NewColourId
                    , "NewUOMID": NewUOMID
                    , "NewProcess": NewProcess
                    , "OldKey_Number": OldKey_Number
                    , "OldStyleId": OldStyleId
                    , "OldAccId": OldAccId
                    , "OldTypeId": OldTypeId
                    , "OldSizeId": OldSizeId
                    , "OldColourId": OldColourId
                    , "OldBuyerId": OldBuyerId
                    , "CurrQty": CurrStockQty
                    , "IssChallanNo": OldChallanNo
                    , "IssCompcode": Compcode

            }
            Arrindex += 1;
        }

    }

    return GridJdata;


}
function ProdTransferStock() {
    var Gridmaindata = GetProdGridData()

    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var Vendor = $("#DDLParty").find('option:selected').val();

    $.ajax({
        type: 'POST',
        url: URL + "/TransferProdStock",
        data: "{StockClass:" + JSON.stringify(Gridmaindata) + ",Compcode:" + JSON.stringify(Compcode) +
                ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",USERNM:" + JSON.stringify(Username) + ",Vendor:" + JSON.stringify(Vendor) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert("Record Transfered Sucessfully !");
                var RowNo = $("#DialogStock").data('MainGridRowNo');
                BindStock(RowNo);

            }
            else {
                alert("Some Error occur !");
                $("#BtnTransfer").prop("disabled", false);
            }
        }
    });
}
function GetProdGridData() {
    var GridJdata = new Array();
    var Arrindex = 0;

    var NewKey_Number = "";
    var NewStyleId = "0";
    var NewAccId = "0";
    var NewTypeId = "0";
    var NewSizeId = "0";
    var NewColourId = "0";
    var NewUOMID = "0";
    var NewProcess = "";
    var NewBuyer = "0";
    var GRNQty = "0";
    var Compcode = $("#HCompcode").val();
    var MainGridRowNo = $("#DialogStock").data('MainGridRowNo');

    NewKey_Number = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Key_Number');
    NewStyleId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'StyleId');
    NewAccId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'AccID');
    NewTypeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'TypeID');
    NewSizeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'SizeID');
    NewColourId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'ColorID');
    NewUOMID = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'UOMID');
    NewProcess = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Process');
    NewBuyer = $("#DDLBuyer").find('option:selected').val();

    var rowCount = $('#GrdProdStock tr').length;
    for (var k = 1; k < rowCount; k++) {
        var RowNO = k;

        // var Qty = $("#TxtStockQtyO" + k).val();
        var OldStyleId = $("#HStyleIdprod" + RowNO).val();
        var OldAccId = $("#HAccIdprod" + RowNO).val();
        var OldTypeId = $("#HTypeIdprod" + RowNO).val();
        var OldSizeId = $("#HSizeIdprod" + RowNO).val();
        var OldColourId = $("#HColourIdprod" + RowNO).val();
        var OldKey_Number = $("#HKeyNumberprod" + RowNO).val();
        var OldBuyerId = $("#HBuyerIDprod" + RowNO).val();

        var OldProcess = $("#HProcessprod" + RowNO).val();
        var OldUOMId = $("#HUOMIDprod" + RowNO).val();
        var OldImport = $("#HImportprod" + RowNO).val();
        var OldVendorId = $("#HVendorIdprod" + RowNO).val();

        var OldChallanNo = "";


        var CurrStockQty = $("#TxtCurrStockQtyprod" + RowNO).val();

        if (parseFloat(CurrStockQty) > 0) {

            GridJdata[Arrindex] = {

                "NewKey_Number": NewKey_Number
                    , "NewBuyer": NewBuyer
                    , "NewStyleId": NewStyleId
                    , "NewAccId": NewAccId
                    , "NewTypeId": NewTypeId
                    , "NewSizeId": NewSizeId
                    , "NewColourId": NewColourId
                    , "NewUOMID": NewUOMID
                    , "NewProcess": NewProcess
                    , "OldKey_Number": OldKey_Number
                    , "OldStyleId": OldStyleId
                    , "OldAccId": OldAccId
                    , "OldTypeId": OldTypeId
                    , "OldSizeId": OldSizeId
                    , "OldColourId": OldColourId
                    , "OldBuyerId": OldBuyerId
                    , "CurrQty": CurrStockQty
                    , "IssChallanNo": OldChallanNo
                    , "IssCompcode": Compcode
                    , "OldProcess": OldProcess
                    , "OldUOMId": OldUOMId
                    , "OldImport": OldImport
                    , "OldVendorId": OldVendorId

            }
            Arrindex += 1;
        }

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
        height: 460,
        width: 635,
        title: "Open Challan"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    BindOpenGrid();
    BindChallan();
    $("#BtnShowChallan").focus();
}
function ResetControl() {
    $("#DDLParty").val(0).find('option:selected');
    $("#DDLBuyer").append($("<option selected='true'></option>").attr("value", "0").text("-Buyer-"));

    $("#txtStyleNO").val('-Style-');
    $("#txtKeyNumber").val('-Key Number-');
    $("#txtReference").val('-Reference No-');
    $("#GrdIssueChallan").jqGrid("clearGridData", true);
    $("#GrdIssueChallanDetail").jqGrid("clearGridData", true);
}
