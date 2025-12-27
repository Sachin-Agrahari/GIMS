var URL = "JobberIssue.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var CheckBoxType = "Checkbox";
$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $("#DDLParty").change(function () {
        $("#txtBuyer").val('-Buyer-');

        $("#txtStyleNO").val('-Style-');
        $(".cStyleNo").prop('checked', false);
        $("#txtKeyNumber").val('-Key Number-');
        $(".cKeyNumber").prop('checked', false);
        $("#txtReference").val('-Reference No-');
        $(".cReference").prop('checked', false);
        $("#HBuyerId").val('');
        $("#HStyleId").val('')

        var CompCode = $("#HCompcode").val();
        var party = $("#DDLParty").find("option:selected").val();
        var Date = $("#txtChallanDt").val();
        var FormType = "FAB_MIS_ISSUE";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "btnSave");

        BindBuyer('DDLBuyer', 1, 'Buyer', '', '');
        GenerateChallan();
    });

    $("#BtnRemarks").click(function () {
        $("#DivBigRemarks").slideToggle();
    });

    $("#btnSave").click(function () {
        var IssueTo = $("#DDLIssueTo").find('option:selected').text();

        if (IssueTo !== 'Processor' && IssueTo !== 'General') {
            if (validateSave() == false)
                return;
        }
        else {
            if (ValidateProcessorSave() == false)
                return;
        }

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
                    if (IssueTo == 'Processor') {

                        SaveProcessor();
                    }
                    else {
                        SaveAnother();
                    }
                    $(this).dialog("close");
                },
                "No": function () {
                    $(this).dialog("close");

                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    });

    $("#btnEDIT").click(function () {
        var IssueType = $("#DDLIssueTo").find('option:selected').val();
        window.history.pushState('page2', 'Title', '/ExportOrder/Entry/IssueChallan/Jobber/JobberIssue.aspx?Mode=1&IssueType=' + IssueType);
        $("#HMode").val(1);
        OpenEditPopup();
        $("#btnADD").css('background', '');
        $("#btnEDIT").css('background', 'red');
        $("#btnPrint").show();
        DisableEditMode(true);

        BindOpenGrid();
        ResetControl(0);

        $('#txtChallanDt').prop('disabled', true);

    });
    $("#btnADD").click(function () {
        var DaysRight = $("#HdaysRight").val();
        $("#HMode").val(0);
        var IssueType = $("#DDLIssueTo").find('option:selected').val();

        window.history.pushState('page2', 'Title', '/ExportOrder/Entry/IssueChallan/Jobber/JobberIssue.aspx?Mode=0&IssueType=' + IssueType);
        $('#txtChallanDt').datepicker({
            dateFormat: 'dd-M-yy',
            //  minDate: "-" + DaysRight + "d"
        }).datepicker("setDate", "0");
        GenerateChallan();

        $("#btnADD").css('background', 'red');
        $("#btnEDIT").css('background', '');

        $("#btnPrint").hide();
        DisableEditMode(false);
        BindCommondDropDown('DDLParty', 0, 'Issue ToParty', 0, '');
        ResetControl(0);
        $('#txtChallanDt').prop('disabled', true);


    });
    $("#txtChallanNo").bind("keypress", function (e) {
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
                BindEditableControl(CurrId);
            }
        }
        if (Check == 0) {
            alert('Please select at least one record !');
            return;
        }
        $("#DialogOpen").dialog('close');
    });
    $("#btnPrint").click(function () {
        PrintChallan();
    });
    BindCommondDropDown('DDLParty', 0, 'Issue ToParty', 0, '');
    MultipleSelect();
    BindOtherIssueGrid();
    $("#DDLType").change(function () {
        GenerateChallan();
    });
    $("#DDLStatus").change(function () {
        GenerateChallan();
    });
    $("#DDLIssueTo").change(function () {

        GenerateChallan();

        if ($(this).find('option:selected').text() == 'Other' || $(this).find('option:selected').text() == 'General') {
            $("#_mainRef").hide();
            if ($(this).find('option:selected').text() != 'General') {

                $("#BtnAddItem").show();
                CheckBoxType = "radio";
            }
        }
        else {
            if ($(this).find('option:selected').text() == 'Processor') {
                $("#_mainRef").hide();

            }
            else {
                $("#_mainRef").show();
            }

            CheckBoxType = "checkbox";
            $("#BtnAddItem").hide();

        }
        BindCommondDropDown('DDLParty', 0, 'Issue ToParty', 0);
    });
    $("#BtnAddItem").click(function () {
        if (AddItemValidation() == false)
            return;
        AddMoreOtherIssuechallan();
    });
    $("#DDLGSTPer").change(function () {

        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        var Rate = parseFloat($("#TxtCurrRate" + RowNo).val());
        var CurrentQty = parseFloat($("#TxtCurrentIssue" + RowNo).val());
        var TaxPer = $(this).find('option:selected').val();
        var totalVal = 0;
        if (TaxPer != 0) {
            totalVal = (parseFloat(CurrentQty) + parseFloat((CurrentQty * Rate) / TaxPer)).toFixed(3);
        }

        $("#TxtTotalValue").val(totalVal);
    });
    $("#BtnAddGSTDetail").click(function () {


        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        var GSTPer = $("#DDLGSTPer").find('option:selected').val();
        var TotalValue = parseFloat($("#TxtTotalValue").val());
        var HSNCode = $("#TxtHSNCode").val();
        var SACCode = $("#TxtSACCode").val();
        var CuurrIssueQty = parseFloat($("#TxtCurrentIssue" + RowNo).val());

        if (GSTPer == 0) {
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
        UpdateGSTDet(RowNo);
    });
    BindGSTDetails();
    $("#TxtParty").click(function () {
        ExpandDropdown("#DDLParty", "#TxtParty", 'Party');

        var CompCode = $("#HCompcode").val();
        var party = $("#DDLParty").find("option:selected").val();
        var Date = $("#txtChallanDt").val();
        var FormType = "FAB_MIS_ISSUE";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "btnSave");

    });
    $("#TxtParty").bind("keyup", function (e) {

        BindCommondDropDown('DDLParty', 0, 'Issue ToParty', 0, $(this).val());
        ExpandDropdown("#DDLParty", "#TxtParty", 'Party');

        var CompCode = $("#HCompcode").val();
        var party = $("#DDLParty").find("option:selected").val();
        var Date = $("#txtChallanDt").val();
        var FormType = "FAB_MIS_ISSUE";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "btnSave");

    });

    $("#txtChallanDt").change(function () {
        GenerateChallan();
       

        setTimeout(function () {
            VerifiedChallan();
        }, 100)

    });


});
$(document).click(function (e) {
    $("#Clone1").remove();
    if (e.target.nodeName == 'TD' || e.target.className == 'MainDiv' || e.target.className == 'ui-jqgrid-bdiv')
        $(".MainDdl").slideUp();
});
$(document).keypress(function (e) {
    if (e.keyCode == 27) {
        $("#DivBigRemarks").slideUp();
    }
});
function OnLoadCallEditMethod(Compcode, Mattype, Company, Factory, Username, Compname, Mode, DaysRight, SPLITGRN, TRANSFERSTOCK, DDate, IssueType, BACKDATE) {

    if (IssueType == 0)
        $(".lblTnaGen").text('Issue Challan (EMBROIDERY)');
    else
        $(".lblTnaGen").text('Issue Challan (ASSORTED)');

    $("#DDLIssueTo").val(IssueType).find('option:selected');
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

        $("#btnPrint").hide();

        $('#txtChallanDt').datepicker({
            dateFormat: 'dd-M-yy',
            //  minDate: "-" + DaysRight + "d"
        }).datepicker("setDate", "0");

        //  $("#HBackDt").val(BACKDATE);
        //   if (BACKDATE == 1)
        //     $("#txtChallanDt").attr("disabled", false);
        //   else
        //    $("#txtChallanDt").attr("disabled", true);

    }
    else {

        $("#btnEDIT").css('background', 'red');
        $("#btnPrint").show();
        DisableEditMode(true);

    }
    $('#txtChallanDt').val(DDate);


    if ($("#DDLIssueTo").find('option:selected').text() == 'Other' || $("#DDLIssueTo").find('option:selected').text() == 'General') {
        $("#_mainRef").hide();
        if ($("#DDLIssueTo").find('option:selected').text() != 'General') {
            $("#BtnAddItem").show();
            CheckBoxType = "radio";
        }
    }
    else {
        if ($("#DDLIssueTo").find('option:selected').text() == 'Processor') {
            $("#_mainRef").hide();

        }
        else {
            $("#_mainRef").show();
        }

        CheckBoxType = "checkbox";
        $("#BtnAddItem").hide();

    }

    $("#txtChallanDt").attr("disabled", true);

}
function GenerateChallan() {
    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').text();
    var Mattype = $("#HMatType").val();
    var Status = $("#DDLStatus").find('option:selected').text();
    var ChallanDate = $("#txtChallanDt").val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateChallanNo",
        data: "{CompCode:" + JSON.stringify(Compcode) + ",Process:" + JSON.stringify(Type) + ",MatType:" + JSON.stringify(Mattype) +
            " ,IssueType:" + JSON.stringify(1) + ",Status:" + JSON.stringify(Status) + ",ChallanDate:" + JSON.stringify(ChallanDate) +
            ",IssueTo:" + JSON.stringify(IssueTo) + ",Party:" + JSON.stringify(Party) +

            "}",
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
function BindCommondDropDown(Ctrl, BindType, FieldName, SelValue, FilterText) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    if (typeof (Party) === "undefined")
        Party = 0;
    if (typeof (PurchaseType) === "undefined")
        PurchaseType = 2;

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').val();
    if (typeof (Process) === "undefined")
        Process = '0';

    var Mattype = $("#HMatType").val();

    $('#' + Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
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
    //var Buyer = $("#DDLBuyer").find('option:selected').val();

    var Buyer = ($("#HBuyerId").val() == '' ? '0' : $("#HBuyerId").val());

    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var ReferenceNo = $("#txtReference").val();

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').text();
    if (typeof (Process) === "undefined" || Process == "--" || Process == "-Process-")
        Process = '0';

    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();
    var DaysRight = $("#HdaysRight").val();

    var FieldProcess1 = false;
    var FieldProcess2 = true;
    if (IssueTo == "Processor") {
        FieldProcess1 = true;
        FieldProcess2 = false;
    }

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
            Compcode: Compcode, Type: Type, PurStatus: PurStatus, PurchaseType: PurchaseType
             , IssueTo: IssueTo, Party: Party, Buyer: Buyer, Style: Style, Key_Number: Key_Number, Bind: BindType
            , FabIds: FabIds, Printids: Printids, colourids: colourids, Qualityids: Qualityids
            , Process: Process, ChallanNo: ChallanNo, Mode: Mode, ReferenceNo: ReferenceNo, DaysRight: DaysRight

        },
        colNames: ['Key Number', 'StyleNo', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Process', 'Rate', 'Total Required', 'Already Issue'
                 , 'Qty to be Issue', 'UOM', 'Current Issue', 'Remarks', 'GST', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 80 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60, hidden: FieldProcess1 },
                    { name: 'ProcessDDL', index: 'ProcessDDL', align: 'left', width: 100, hidden: FieldProcess2, formatter: DDLGProcess },
                    { name: 'Rate', index: 'Rate', align: 'center', width: 40, formatter: TxtCurrentRate },
                    { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 40, hidden: true },
                    { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 40 },
                    { name: 'BalQty', index: 'BalQty', align: 'right', width: 60 },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 40, },
                    { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 60, formatter: TxtCurrentIssue },
                    { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarks },
                    { name: 'GSTDet', index: 'GSTDet', align: 'center', width: 25, formatter: AGSTDet },
                    { name: 'FabID', index: 'AccID', align: 'right', width: 40, hidden: true },
                    { name: 'PrintID', index: 'TypeID', align: 'right', width: 40, hidden: true },
                    { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
                    { name: 'QualityID', index: 'QualityID', align: 'right', width: 40, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'right', width: 40, hidden: true },

                    { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
                    { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },

                    { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },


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

            if (IssueTo == "Processor") {
                BindProcess('CProcess', 10, '', 0, '');
                var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
                var Arrindex = 0;
                setTimeout(function () {
                    for (var j = 0; j < idDetails.length; j++) {
                        var CurrRow = idDetails[j];
                        var Process = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process');

                        //$("#DDLPurchaseType option").filter(function (index) { return $(this).val() === Import }).attr('selected', 'selected');

                        $("#DDLGProcess-" + CurrRow + " option").filter(function (index) { return $(this).text() === Process }).attr('selected', 'selected');
                    }

                }, 200);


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
function BindDetailGrid(BindType) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    //var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Buyer = ($("#HBuyerId").val() == '' ? '0' : $("#HBuyerId").val());

    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var ReferenceNo = $("#txtReference").val();

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').text();
    if (typeof (Process) === "undefined" || Process == "--" || Process == "-Process-")
        Process = '0';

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
            Compcode: Compcode, Type: Type, PurStatus: PurStatus, PurchaseType: PurchaseType
             , IssueTo: IssueTo, Party: Party, Buyer: Buyer, Style: Style, Key_Number: Key_Number, Bind: BindType
            , FabIds: FabIds, Printids: Printids, colourids: colourids, Qualityids: Qualityids
            , Process: Process, ChallanNo: ChallanNo, Mode: Mode, ReferenceNo: ReferenceNo, DaysRight: DaysRight
        },
        colNames: ['Key Number', 'Edp_Number', 'StyleNo', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'UOM', 'Total Required', 'Already Issue'
                   , 'Qty to be Issue', 'Current Issue', 'Remarks', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                    { name: 'Edp_Number', index: 'Edp_Number', align: 'left', width: 100 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 80 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 80 },
                    { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 40, hidden: true },
                    { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 40 },
                    { name: 'BalQty', index: 'BalQty', align: 'right', width: 40 },
                    { name: 'CurrentIssue', index: 'CurrentIssue', align: 'center', width: 50, formatter: TxtCurrentIssueDet },
                    { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarksDet },
                    { name: 'FabID', index: 'FabID', align: 'right', width: 40, hidden: true },
                    { name: 'PrintID', index: 'PrintID', align: 'right', width: 40, hidden: true },
                    { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
                    { name: 'QualityID', index: 'QualityID', align: 'right', width: 40, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
                    { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
                    { name: 'Po_no', index: 'Po_no', align: 'right', width: 40, hidden: true },
                    { name: 'PO_ID', index: 'PO_ID', align: 'right', width: 40, hidden: true },
                    { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 40, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'right', width: 40, hidden: true },
                    { name: 'Grn_Id', index: 'Grn_Id', align: 'right', width: 40, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 40, hidden: true },
                    { name: 'NewProcess', index: 'NewProcess', jsonmap: "Process", align: 'right', width: 40, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 40, hidden: true },

                     { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },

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
function BindGridJobber(BindType) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();


    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    if (typeof (Party) === "undefined")
        Party = 0;

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').val();
    if (typeof (Process) === "undefined")
        Process = '0';



    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();

    var ReferenceNo = $("#txtReference").val();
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
            , Style: Style, Key_Number: Key_Number, Bind: BindType, ReferenceNo: ReferenceNo, FabIds: FabIds, Printids: Printids
            , colourids: colourids, Qualityids: Qualityids, Process: Process, Mode: Mode, ChallanNo: ChallanNo, DaysRight: DaysRight

        },
        colNames: ['Key Number', 'StyleNo', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Total Required', 'Already Issue'
                 , 'Qty to be Issue', 'Current Issue', 'Remarks', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 80 },
                    { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 40, formatter: 'number' },
                    { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 40, formatter: 'number' },
                    { name: 'BalQty', index: 'BalQty', align: 'right', width: 40, formatter: 'number' },
                    { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 60, formatter: TxtCurrentIssue },
                    { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarks },
                    { name: 'FabID', index: 'AccID', align: 'right', width: 40, hidden: true },
                    { name: 'PrintID', index: 'TypeID', align: 'right', width: 40, hidden: true },
                    { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
                    { name: 'QualityID', index: 'QualityID', align: 'right', width: 40, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'right', width: 40, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 40, hidden: true },
                    { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
                    { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },

        ],
        //pager: '#GrdIssueChallanpaging',
        height: 250,
        width: 1050,
        rowNum: 1000,
        //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        //   sortorder: 'desc',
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
function BindDetailGridJobber(BindType) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    //var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Buyer = ($("#HBuyerId").val() == '' ? '0' : $("#HBuyerId").val());

    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var ReferenceNo = $("#txtReference").val();

    if (typeof (Party) === "undefined")
        Party = 0;

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').text();
    if (typeof (Process) === "undefined" || Process == "--" || Process == "-Process-")
        Process = '0';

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
            , Style: Style, Key_Number: Key_Number, Bind: BindType, ReferenceNo: ReferenceNo, FabIds: FabIds, Printids: Printids
            , colourids: colourids, Qualityids: Qualityids, Process: Process, Mode: Mode, ChallanNo: ChallanNo, DaysRight: DaysRight
        },
        colNames: ['Key Number', 'Edp_Number', 'StyleNo', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'UOM', 'Total Required', 'Already Issue'
                   , 'Qty to be Issue', 'Current Issue', 'Remarks', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                    { name: 'Edp_Number', index: 'Edp_Number', align: 'left', width: 100 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 80 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 80 },
                    { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 40, hidden: true },
                    { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 40 },
                    { name: 'BalQty', index: 'BalQty', align: 'right', width: 40 },
                    { name: 'CurrentIssue', index: 'CurrentIssue', align: 'center', width: 50, formatter: TxtCurrentIssueDet },
                    { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarksDet },
                    { name: 'FabID', index: 'FabID', align: 'right', width: 40, hidden: true },
                    { name: 'PrintID', index: 'PrintID', align: 'right', width: 40, hidden: true },
                    { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
                    { name: 'QualityID', index: 'QualityID', align: 'right', width: 40, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'right', width: 40, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
                    { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
                    { name: 'Po_no', index: 'Po_no', align: 'right', width: 40, hidden: true },
                    { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 40, hidden: true },
                    { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },
                    { name: 'Grn_Id', index: 'Grn_Id', align: 'right', width: 40, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 40, hidden: true },



        ],
        //pager: '#GrdIssueChallanDetailpaging',
        height: 250,
        width: 1050,
        rowNum: 10000,
        //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        // sortorder: 'desc',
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
function DDLGProcess(cellvalue, options, rowObject) {
    var StrCtrl = "";
    StrCtrl = '<select id="DDLGProcess-' + options.rowId + '" class="CProcess" onchange="ChangeProcess(' + options.rowId + ')" ><option value="0">-Select-<option></select>';
    return StrCtrl;
}
function TxtCurrentRate(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    var StrCtrl = "";
    var IssueType = $("#DDLIssueTo").find('option:selected').text();

    if (IssueType == 'Processor' || IssueType == 'General') {
        StrCtrl = '<input type="text" id="TxtCurrRate' + options.rowId + '" value="' + rowObject.Rate + '" class="TextBoxGrid" style="width:40px;" onkeyup="ChangeRate(this.value,' + options.rowId + ')"    onkeypress="return restrictInput(this, event,  integerOnly,5);">';
    }
    //else if (IssueType == 'General') {
    //    StrCtrl = '<input type="text" id="TxtCurrRate' + options.rowId + '" value="' + rowObject.Rate + '" class="TextBoxGrid" onkeyup="ChangeRate(this.value,' + options.rowId + ')"  disabled="disabled">';
    //}
    return StrCtrl;
}
function TxtCurrentIssue(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    var StrCtrl = "";
    var IssueType = $("#DDLIssueTo").find('option:selected').text();

    if (IssueType != 'Other') {
        if (Mode == 0)
            StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="0" class="TextBoxGrid"  onkeyup="SplitSummarytoDetail(this.value,' + options.rowId + ')" onBlur="SplitSummarytoDetail(this.value,' + options.rowId + ')"  onkeypress="return restrictInput(this, event,  integerOnly,5);">';
        else
            StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="' + rowObject.CurrQty + '" class="TextBoxGrid"  onkeyup="SplitSummarytoDetail(this.value,' + options.rowId + ')"  onBlur="SplitSummarytoDetail(this.value,' + options.rowId + ')" onkeypress="return restrictInput(this, event,  integerOnly,5);">';

        if (IssueType != 'Processor' && IssueType != 'General') {
            StrCtrl += '&nbsp;&nbsp;<img src="../../../../images/Row_Add.png"  id="ImgStock' + options.rowId + '" onclick="OpenStock(' + options.rowId + ',1)" style="width:10px;height:10px;"  hidden="hidden" title="Stock Detail"/>';
        }
    }
    else {
        StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="' + rowObject.CurrQty + '" class="TextBoxGrid" onkeyup="SplitSummarytoOther(this.value,' + options.rowId + ')"    onkeypress="return restrictInput(this, event,  integerOnly,5);">';
    }



    return StrCtrl;

}
function AGSTDet(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();

    if (IssueTo == 'Processor' || IssueTo == 'General') {
        if (rowObject.GSTPer == '0')
            return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">GST</a>';
        else
            return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">' + rowObject.GSTPer + '</a>';
    }
}
function TxtRemarks(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    if (IssueTo == 'Other') {
        return '<input type="text" id="TxtRemarks' + options.rowId + '" value="' + rowObject.Remark + '"   style="width:114px;border:1px solid #a6c9e2; height:16px;" >';
    }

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
function CheckStockOther(Rowno, Type) {
    ROwHighLighted(Rowno);

    alert('Check Stock');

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
    BindStock(Rowno);

}
function BindStock(RowNo) {


    var Compcode = $("#HCompcode").val();

    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var FabID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID');
    var PrintID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID');
    var ColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
    var QualityID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID');
    var Style = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
    var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');

    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();

    var UOMID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOMID');
    var Process = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SPLITGRN = $("#HSplitPer").val();
    var TRANSFERSTOCK = $("#HTransferPer").val();
    var Import = $("#DDLPurchaseType").find('option:selected').val();
    var Bind = "1";

    var CurrQty = $("#TxtCurrentIssue" + RowNo).val();

    $.ajax(
   {
       type: "GET",
       url: URL + "/BindStockDetail",
       contentType: "application/json; charset=utf-8",
       data: {
           Compcode: JSON.stringify(Compcode), FabID: JSON.stringify(FabID), PrintID: JSON.stringify(PrintID), ColorID: JSON.stringify(ColorID), QualityID: JSON.stringify(QualityID)
           , Key_Number: JSON.stringify(Key_Number), Style: JSON.stringify(Style), CurrQty: JSON.stringify(CurrQty), Mode: JSON.stringify(Mode)
           , ChallanNo: JSON.stringify(ChallanNo), Process: JSON.stringify(Process), UOMID: JSON.stringify(UOMID)
           , SPLITGRN: JSON.stringify(SPLITGRN), TRANSFERSTOCK: JSON.stringify(TRANSFERSTOCK), Import: JSON.stringify(Import), Bind: JSON.stringify(Bind)
       },
       dataType: "json",
       async: true,
       success: function (response) {
           $("#DvStock").empty();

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
function BindBuyer(Ctrl, BindType, Selvalue, SearchText, FilterText) {

    if (CheckBoxType != "radio") {
        $("#BuyerSelAll").prop('checked', false);
        $("#BuyerSelAll").show();
        $(".SpnAll").show();
    }
    else {
        $("#BuyerSelAll").hide();
        $(".SpnAll").hide();
    }

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#HBuyerId").val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var FabIds = $('#DDLFabric').find('option:selected').val();
    var Printids = $('#DDLPrint').find('option:selected').val();
    var colourids = $('#DDLColour').find('option:selected').val();
    var Qualityids = $('#DDLQuality').find('option:selected').val();

    var Process = $("#DDLProcess").find('option:selected').val();
    var Mattype = $("#HMatType").val();

    $('#DVBuyer').find('label').remove();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVBuyer').find('label').remove();
            $('#DVBuyer').find('br').remove();
            $.each(response.d, function () {

                $('#DVBuyer').append("<br/>");
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    if (Selvalue == this.DataId)
                        $('#DVBuyer').append($("<label><input type='" + CheckBoxType + "' checked='checked'  id='ChkBuyer' class='cBuyer' name='Buyer' value=" + this.DataId + " onchange='CheckBuyer();' />&nbsp;&nbsp;" + this.DataValue + "</label>"));
                    else
                        $('#DVBuyer').append($("<label><input type='" + CheckBoxType + "' id='ChkBuyer' class='cBuyer' name='Buyer' value=" + this.DataId + " onchange='CheckBuyer();' />&nbsp;&nbsp;" + this.DataValue + "</label>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle(Ctrl, BindType, Selvalue, SearchText, FilterText) {


    if (CheckBoxType != "radio") {
        $("#StyleNoSelAll").prop('checked', false);
        $("#StyleNoSelAll").show();
        $(".SpnAll").show();
    }
    else {
        $("#StyleNoSelAll").hide();
        $(".SpnAll").hide();
    }

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#HBuyerId").val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var FabIds = $('#DDLFabric').find('option:selected').val();
    var Printids = $('#DDLPrint').find('option:selected').val();
    var colourids = $('#DDLColour').find('option:selected').val();
    var Qualityids = $('#DDLQuality').find('option:selected').val();

    var Process = $("#DDLProcess").find('option:selected').val();
    var Mattype = $("#HMatType").val();

    $('#DVStyle').find('label').remove();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVStyle').find('label').remove();
            $('#DVStyle').find('br').remove();
            $.each(response.d, function () {

                $('#DVStyle').append("<br/>");
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    if (Selvalue == this.DataId)
                        $('#DVStyle').append($("<label><input type='" + CheckBoxType + "' checked='checked'  id='ChkStyleNo' class='cStyleNo' name='StyleNo' value=" + this.DataId + " onchange='CheckStyle();' />&nbsp;&nbsp;" + this.DataValue + "</label>"));
                    else
                        $('#DVStyle').append($("<label><input type='" + CheckBoxType + "' id='ChkStyleNo' class='cStyleNo' name='StyleNo' value=" + this.DataId + " onchange='CheckStyle();' />&nbsp;&nbsp;" + this.DataValue + "</label>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKeyNO(Ctrl, BindType, Selvalue, SearchText, FilterText) {
    if (CheckBoxType != "radio") {
        $("#KeyNumberSelAll").prop('checked', false);
        $("#KeyNumberSelAll").show();
        $(".SpnAll").show();
    }
    else {
        $("#KeyNumberSelAll").hide();
        $(".SpnAll").hide();
    }

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#HBuyerId").val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var FabIds = $('#DDLFabric').find('option:selected').val();
    var Printids = $('#DDLPrint').find('option:selected').val();
    var colourids = $('#DDLColour').find('option:selected').val();
    var Qualityids = $('#DDLQuality').find('option:selected').val();

    var Process = $("#DDLProcess").find('option:selected').val();
    var Mattype = $("#HMatType").val();

    $('#DVKeyNumber').find('label').remove();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVKeyNumber').find('label').remove();
            $('#DVKeyNumber').find('br').remove();
            $.each(response.d, function () {

                $('#DVKeyNumber').append("<br/>");
                if (SearchText == '' || this.DataValue.trim().toUpperCase().indexOf(SearchText.trim().toUpperCase()) > -1) {
                    if (Selvalue == this.DataId)
                        $('#DVKeyNumber').append($("<label><input type='" + CheckBoxType + "' checked='checked'  id='ChkKeyNumber' class='cKeyNumber' name='KeyNumber' value=" + this.DataId + " onchange='ChecKeyNumber();' />&nbsp;&nbsp;" + this.DataValue + "</label>"));
                    else
                        $('#DVKeyNumber').append($("<label><input type='" + CheckBoxType + "' id='ChkKeyNumber' class='cKeyNumber' name='KeyNumber' value=" + this.DataId + " onchange='ChecKeyNumber();' />&nbsp;&nbsp;" + this.DataValue + "</label>"));
                }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindFabric(Ctrl, BindType, SelValue, SearchText, FilterText) {
    //  $("#FabricSelAll").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#HBuyerId").val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').val();
    if (typeof (Process) === "undefined")
        Process = '0';

    var Mattype = $("#HMatType").val();

    $('#DDLFabric').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;

            $('#DDLFabric').find('option').remove();
            if (SelValue == 0)
                $('#DDLFabric').append($("<option selected='true'></option>").attr("value", "0").text("-Fabric-"));

            $.each(response.d, function () {
                var Count = 1;
                if (SelValue == this.DataId || SelValue == this.DataValue)
                    $('#DDLFabric').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                else
                    $('#DDLFabric').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPrint(Ctrl, BindType, SelValue, SearchText, FilterText) {
    //  $("#FabricSelAll").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#HBuyerId").val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').val();
    if (typeof (Process) === "undefined")
        Process = '0';

    var Mattype = $("#HMatType").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DDLPrint').find('option').remove();

            if (SelValue == 0)
                $('#DDLPrint').append($("<option selected='true'></option>").attr("value", "0").text("-Print-"));

            $.each(response.d, function () {
                var Count = 1;

                if (SelValue == this.DataId || SelValue == this.DataValue)
                    $('#DDLPrint').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                else
                    $('#DDLPrint').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindColour(Ctrl, BindType, SelValue, SearchText, FilterText) {
    //  $("#FabricSelAll").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#HBuyerId").val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').val();
    if (typeof (Process) === "undefined")
        Process = '0';

    var Mattype = $("#HMatType").val();



    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DDLColour').find('option').remove();
            if (SelValue == 0)
                $('#DDLColour').append($("<option selected='true'></option>").attr("value", "0").text("-Colour-"));

            $.each(response.d, function () {
                var Count = 1;
                if (SelValue == this.DataId || SelValue == this.DataValue)
                    $('#DDLColour').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                else
                    $('#DDLColour').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindQuality(Ctrl, BindType, SelValue, SearchText, FilterText) {
    //  $("#FabricSelAll").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#HBuyerId").val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').val();
    if (typeof (Process) === "undefined")
        Process = '0';

    var Mattype = $("#HMatType").val();



    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DDLQuality').find('option').remove();
            if (SelValue == 0)
                $('#DDLQuality').append($("<option selected='true'></option>").attr("value", "0").text("-Quality-"));

            $.each(response.d, function () {
                var Count = 1;
                if (SelValue == this.DataId || SelValue == this.DataValue)
                    $('#DDLQuality').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                else
                    $('#DDLQuality').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReference(Ctrl, BindType, SelValue, FilterText) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Key_Number = $("#txtKeyNumber").val();

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').val();
    if (typeof (Process) === "undefined")
        Process = '0';
    var Mattype = "F";


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;

            $('#DVReference').find('label').remove();
            $('#DVReference').find('br').remove();

            $('#DVReference').append("<br/>");
            $.each(response.d, function () {
                if (SelValue == this.DataId)
                    $('#DVReference').append($("<label><input type='checkbox' checked='checked'  id='ChkReference' class='cReference' name='Reference' value=" + this.DataId + " onchange='ChecReference();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                else
                    $('#DVReference').append($("<label><input type='checkbox' id='ChkReference' class='cReference' name='Reference' value=" + this.DataId + " onchange='ChecReference();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//
function MultipleSelect() {

    $("#DDLBuyer").click(function () {
        $("#DDL_Buyer").slideToggle();

    });
    $("#DVBuyer").mouseout(function (event) {
        var list = traverseChildren(DVBuyer);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }
        //  if ($("#txtBuyer").val() != $('#DDLBuyer').attr('title')) {

        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        if (IssueTo != 'Other') {
            ResetControl(1);
        }

        BindStyle('DDLStyle', 2, 0, '', '');
        $('#DDLBuyer').attr('title', $("#txtBuyer").val());
        //}

        $("#DDL_Buyer").slideToggle();

    });
    $("#txtBuyer").click(function () {
        $("#DDL_Buyer").slideToggle();
    });
    $("#txtBuyer").bind("keyup", function (e) {
        FIlterFromDiv('#DVBuyer', '#txtBuyer');
        var CurrStyle = ($(this).val() == '-Select-' ? '' : $(this).val());
        if (CurrStyle == '') {
            $(".cBuyer").prop('checked', false);
            $("#BuyerSelAll").prop('checked', false);
        }
    });

    $("#DDLStyle").click(function () {
        $("#DDL_Style").slideToggle();

    });
    $("#DVStyle").mouseout(function (event) {
        var list = traverseChildren(DVStyle);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }

        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        if (IssueTo != 'Other') {
            ResetControl(2);
        }

        // if ($("#txtStyleNO").val() != $('#DDLStyle').attr('title')) {

        BindKeyNO('DDLKeyNumber', 3, 0, '', '');
        //     BindAccessory('Accessory', 6, '');
        $('#DDLStyle').attr('title', $("#txtStyleNO").val());
        // }

        $("#DDL_Style").slideToggle();

    });
    $("#txtStyleNO").click(function () {
        $("#DDL_Style").slideToggle();
    });
    $("#txtStyleNO").bind("keyup", function (e) {
        FIlterFromDiv('#DVStyle', '#txtStyleNO');
        var CurrStyle = ($(this).val() == '-Select-' ? '' : $(this).val());
        if (CurrStyle == '') {
            $(".cStyleNo").prop('checked', false);
            $("#StyleNoSelAll").prop('checked', false);
        }
    });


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
        //  if ($("#txtKeyNumber").val() != $('#DDLKeyNumber').attr('title')) {
        $('#DDLKeyNumber').attr('title', $("#txtKeyNumber").val());

        var IssueTo = $("#DDLIssueTo").find('option:selected').text();

        if (IssueTo == 'Jobber') {
            ResetControl(3);
            BindReference('DDLReference', 4, 0, '');
        }
        else if (IssueTo == 'Processor') {
            ResetControl(3);
            BindFabric('DDLFabric', 6, '0', '', '');
            BindDetailGrid(11);
            BindGrid(5);
        }
        else if (IssueTo == 'General') {
            ResetControl(3);
            BindFabric('DDLFabric', 6, '0', '', '');
            BindDetailGrid(11);
            BindGrid(5);
        }
        else {
            BindFabric('DDLFabric', 6, '0', '', '');
        }

        BindCommondDropDown('DDLProcess', 10, '', 0, '');

        // }

    });
    $("#txtKeyNumber").click(function () {
        $("#DDL_KeyNumber").slideToggle();
    });
    $("#txtKeyNumber").bind("keyup", function (e) {
        FIlterFromDiv('#DVKeyNumber', '#txtKeyNumber');
        var CurrStyle = ($(this).val() == '-Select-' ? '' : $(this).val());
        if (CurrStyle == '') {
            $(".cKeyNumber").prop('checked', false);
            $("#KeyNumberSelAll").prop('checked', false);
        }
    });

    $("#DDLReference").click(function () {
        $("#DDL_Reference").slideToggle();
        // BindGridJobber(5);
        //  BindDetailGrid(11);
    });
    $("#DVReference").mouseout(function (event) {
        var list = traverseChildren(DVReference);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }

        $("#DDL_Reference").slideToggle();
        //  if ($("#txtReference").val() != $('#DDLReference').attr('title')) {
        BindDetailGridJobber(11);
        BindGridJobber(5);
        $('#DDLReference').attr('title', $("#txtReference").val());
        // }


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
    $("#DDLFabric").change(function () {

        BindPrint('DDLPrint', 7, 0, '', '');
        BindColour('DDLColour', 8, 0, '', '');
        BindQuality('DDLQuality', 9, 0, '', '');

        BindCommondDropDown('DDLProcess', 10, '', 0, '');

        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        if (IssueTo !== 'Other') {

            BindDetailGrid(11);
            BindGrid(5);
        }


    });
    $("#DDLPrint").change(function () {
        BindCommondDropDown('DDLProcess', 10, '', 0, '');

        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        if (IssueTo !== 'Other') {
            BindDetailGrid(11);
            BindGrid(5);
        }
    });
    $("#DDLColour").change(function () {
        BindCommondDropDown('DDLProcess', 10, '', 0, '');

        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        if (IssueTo !== 'Other') {
            BindDetailGrid(11);
            BindGrid(5);
        }
    });
    $("#DDLQuality").change(function () {
        BindCommondDropDown('DDLProcess', 10, '', 0, '');

        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        if (IssueTo !== 'Other') {
            BindDetailGrid(11);
            BindGrid(5);
        }
    });
    $("#DDLProcess").change(function () {
        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        if (IssueTo !== 'Other') {
            BindDetailGrid(11);
            BindGrid(5);
        }
    });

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
function CheckBuyer() {

    var CheckedData = $(".cBuyer:checked").length;
    var AllData = $(".cBuyer").length;

    if (CheckedData == AllData) {
        $("#BuyerSelAll").prop("checked", true);
    }
    else {
        $("#BuyerSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cBuyer:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HBuyerId").val(Values);
    $('#txtBuyer').attr('title', text);

    if (text != '') {
        $("#txtBuyer").val(text);
    }
    else {
        $("#txtBuyer").val('-Buyer-');

    }


}
function CheckedBuyerAll() {

    $(".cBuyer").prop('checked', $("#BuyerSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cBuyer:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });
    $("#HBuyerId").val(Values);
    $('#txtBuyer').attr('title', text);
    if (text != '') {
        $("#txtBuyer").val(text);
        $('#txtBuyer').attr('title', text);
    }
    else {
        $("#txtBuyer").val('-Buyer-');
    }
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
function ChecFabric() {

    var CheckedData = $(".cFabric:checked").length;
    var AllData = $(".cFabric").length;

    if (CheckedData == AllData) {
        $("#FabricSelAll").prop("checked", true);
    }
    else {
        $("#FabricSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cFabric:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HFabId").val(Values);
    $('#txtFabric').attr('title', text);
    if (text != '')
        $("#txtFabric").val(text);
    else
        $("#txtFabric").val('-Fabric-');



}
function CheckedFabricAll() {

    $(".cFabric").prop('checked', $("#FabricSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cFabric:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HFabId").val(Values);
    $('#txtFabric').attr('title', text);
    if (text != '')
        $("#txtFabric").val(text);
    else
        $("#txtFabric").val('-Fabric-');

}
//
function ChecPrint() {

    var CheckedData = $(".cPrint:checked").length;
    var AllData = $(".cPrint").length;

    if (CheckedData == AllData) {
        $("#PrintSelAll").prop("checked", true);
    }
    else {
        $("#PrintSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cPrint:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HPrintId").val(Values);
    $('#txtPrint').attr('title', text);
    if (text != '')
        $("#txtPrint").val(text);
    else
        $("#txtPrint").val('-Type-');
    //$('#DDLMatType').attr('title', text);

}
function CheckedPrintAll() {

    $(".cPrint").prop('checked', $("#PrintSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cPrint:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HPrintId").val(Values);

    $('#txtPrint').attr('title', text);
    if (text != '')
        $("#txtPrint").val(text);
    else
        $("#txtPrint").val('-Type-');

    //$('#DDLMatType').attr('title', text);
}
//
function ChecColour() {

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
function ChecQuality() {

    var CheckedData = $(".cQuality:checked").length;
    var AllData = $(".cQuality").length;

    if (CheckedData == AllData) {
        $("#QualitySelAll").prop("checked", true);
    }
    else {
        $("#QualitySelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cQuality:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HQualityId").val(Values);
    $('#txtQuality').attr('title', text);
    if (text != '')
        $("#txtQuality").val(text);
    else
        $("#txtQuality").val('-Size-');

    // $('#DDLSize').attr('title', text);

}
function CheckedQualityAll() {

    $(".cQuality").prop('checked', $("#QualitySelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cQuality:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HQualityId").val(Values);
    $('#txtQuality').attr('title', text);

    if (text != '')
        $("#txtQuality").val(text);
    else
        $("#txtQuality").val('-Size-');

    // $('#DDLSize').attr('title', text);
}
//
function SaveAnother() {
    var Gridmaindata = GetMainValue();
    var GridSummarydata = GetSummaryValue();

    var Party = $("#DDLParty").find("Option:selected").val();
    var Status = $("#DDLStatus").find("Option:selected").text();
    var PurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
    var Buyer = $("#DDLBuyer").find("Option:selected").val();
    var DIssueTo = $("#DDLIssueTo").find("Option:selected").text();
    var Type = $("#DDLType").find("Option:selected").text();
    var Req_TaxInvoice = $("#DDLTaxInvoice").find("Option:selected").val();
    var TCS_Per = $("#txtTCS_Per").val();

    var Ch_WiseRemarks = $("#TxtRemarks").val();
    var ChallanNo = $("#LblChallanNo").text();
    var Challandate = $("#txtChallanDt").val();

    var EwayBill = $("#TxtEwayBill").val();

    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var Mode = $("#HMode").val()

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecordAnotherProcess",
        data: "{Gridmaindata:" + JSON.stringify(Gridmaindata) + ",GridSummarydata:" + JSON.stringify(GridSummarydata) + ",Party:" + JSON.stringify(Party) + ",Ch_WiseRemarks:" + JSON.stringify(Ch_WiseRemarks) +
            ",ChallanNo:" + JSON.stringify(ChallanNo) + ",Challandate:" + JSON.stringify(Challandate) +
             ",Status:" + JSON.stringify(Status) + ",PurchaseType:" + JSON.stringify(PurchaseType) + ",DIssueTo:" + JSON.stringify(DIssueTo) + ",Buyer:" + JSON.stringify(Buyer) +
             ",Compcode:" + JSON.stringify(Compcode) + ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",Username:" + JSON.stringify(Username) +
             ",Compname:" + JSON.stringify(Compname) + ",Mode:" + JSON.stringify(Mode) + ",Type:" + JSON.stringify(Type) + ",Req_TaxInvoice:" + JSON.stringify(Req_TaxInvoice) +
             ",EwayBill:" + JSON.stringify(EwayBill) + ",TCS_Per:" + JSON.stringify(TCS_Per) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var ArrChallanwithRet = response.d.split('$');
            if (ArrChallanwithRet[0] == "F") {
                alert(ArrChallanwithRet[1]);
                $("#btnSave").show();
                return;
            }
            else if (parseInt(ArrChallanwithRet[0]) > 0) {
                if ($("#LblChallanNo").text() != ArrChallanwithRet[1])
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
        var FabricName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Fabric');
        var PrintName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Print');
        var QualityName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'QUALITY');
        var ColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
        var UOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
        var Process = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
        var UOMID = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOMID');


        var UniqueName = Key_Number + '' + StyleName + '' + FabricName + '' + PrintName + '' + QualityName + '' + ColourName + '' + UOM + '' + Process;

        var ShowItem = "Stock Available in item - " + FabricName + "  " + PrintName + " " + QualityName + " " + ColourName + " in Style " + StyleName + "(" + Key_Number + ") is :=";

        if ($('#TxtCurrentIssueDet' + CurrRow).val() != 0 || $("#HMode").val() == '1') {

            GridJdata[Arrindex] = {
                "Key_Number": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number')
                , "Buyer": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'BuyerId')
                , "StyleId": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleId')
                , "FabID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'FabID')
                , "PrintID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'PrintID')
                , "QualityID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'QualityID')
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
                , "Width": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Width')
                , "GSTPer": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'GSTPer')
                , "TotalValue": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TotalValue')
                , "HSNCode": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'HSNCode')
                , "SACCode": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'SACCode')
                , "Rate": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Rate')
                , "Grn_Id": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Grn_Id')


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
        var FabricName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Fabric');
        var PrintName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Print');
        var QualityName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Quality');
        var ColourName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour');
        var UOM = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM');
        var Process = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process');
        var UOMID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOMID');


        var UniqueName = Key_Number + '' + StyleName + '' + FabricName + '' + PrintName + '' + ColourName + '' + QualityName + '' + UOM + '' + Process;

        var ShowItem = "Stock Available in item - " + FabricName + "  " + PrintName + " " + ColourName + " " + QualityName + " in Style " + StyleName + "(" + Key_Number + ") is :=";

        if ($('#TxtCurrentIssue' + CurrRow).val() != 0 || $("#HMode").val() == '1') {

            GridJdata[Arrindex] = {
                "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number')
                , "StyleId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId')
                , "FabID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID')
                , "PrintID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID')
                , "ColorID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID')
                , "QualityID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID')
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
function SplitSummarytoOther(CurrQty, RowNo) {
    ROwHighLighted(RowNo);
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    //  if (CurrQty > 0) {
    // $("#ImgStock" + RowNo).removeAttr('hidden');
    //    $("#TxtCurrentIssue" + RowNo).css('width', '65%');
    //   }
    //   else {
    //   $("#ImgStock" + RowNo).attr("hidden", "true");
    //  $("#TxtCurrentIssue" + RowNo).css('width', '100%');
    // }

    var QtyTobeissue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty');
    var CurrQty = $("#TxtCurrentIssue" + RowNo).val();
    if (CurrQty == 0)
        return;

}

function SplitSummarytoDetail(CurrQty, RowNo) {
    if (CurrQty == "")
        CurrQty = 0;
    ROwHighLighted(RowNo);
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    var IssueType = $("#DDLIssueTo").find('option:selected').text();

    if (CurrQty > 0 && IssueType != 'Processor' && IssueType != 'General') {
        $("#ImgStock" + RowNo).removeAttr('hidden');
        $("#TxtCurrentIssue" + RowNo).css('width', '65%');
    }
    else {
        $("#ImgStock" + RowNo).attr("hidden", "true");
        $("#TxtCurrentIssue" + RowNo).css('width', '100%');
    }

    var QtyTobeissue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty');
    //  var CurrQty = $("#TxtCurrentIssue" + RowNo).val();
    //if (CurrQty == 0)
    //    return;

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
    var SFabricName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Fabric');
    var SPrintName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Print');
    var SQualityName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Quality');
    var SColourName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var SUOM = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM');
    var SProcess = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SUniqueName = SKey_Number + '' + SStyleName + '' + SFabricName + '' + SPrintName + '' + SColourName + '' + SQualityName + '' + SUOM + '' + SProcess;

    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];


        var DKey_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
        var DStyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
        var DFabricName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Fabric');
        var DPrintName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Print');
        var DQUALITYName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'QUALITY');
        var DColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
        var DUOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
        var DProcess = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
        var DUniqueName = DKey_Number + '' + DStyleName + '' + DFabricName + '' + DPrintName + '' + DColourName + '' + DQUALITYName + '' + DUOM + '' + DProcess;

        if (SUniqueName === DUniqueName) {

            // if (parseFloat(CurrQty) > 0) {
            var Qtytobeissue = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'BalQty');

            if (parseFloat(Qtytobeissue) > 0) {
                if (parseFloat(Qtytobeissue) >= parseFloat(CurrQty)) {
                    $('#TxtCurrentIssueDet' + CurrRow).val(CurrQty);
                    CurrQty = 0;
                }
                else {
                    $('#TxtCurrentIssueDet' + CurrRow).val(Qtytobeissue);
                    CurrQty = parseFloat(CurrQty) - parseFloat(Qtytobeissue);
                }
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
    var SAccName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Fabric');
    var STYPEName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Print');
    var SSizeName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Quality');
    var SColourName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var SUOM = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM');
    var SProcess = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SUniqueName = SKey_Number + '' + SStyleName + '' + SAccName + '' + STYPEName + '' + SSizeName + '' + SColourName + '' + SUOM + '' + SProcess;
    var SRemark = $("#TxtRemarks" + RowNo).val();
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = j + 1;


        var DKey_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
        var DStyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
        var DAccName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Fabric');
        var DTYPEName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Print');
        var DSizeName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'QUALITY');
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

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindChallan",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), ChallanNo: JSON.stringify(ChallanNo), DaysRight: JSON.stringify(DaysRight)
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


    var Compcode = $("#HCompcode").val();
    var ChallanNo = $("#txtChallanNo").val();
    var DaysRight = $("#HdaysRight").val();

    var IssueType = $("#DDLIssueTo").find('option:selected').text();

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
            Compcode: Compcode, ChallanNo: ChallanNo, DaysRight: DaysRight, IssueType: IssueType
        },
        colNames: ['', 'Challan No', 'Challan dt', 'Buyer', 'Style No', 'Key Number', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                   { name: 'ChkChallan', index: 'ChkChallan', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, sortable: false, formatter: ChallanCheckBox },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 120 },
                    { name: 'Challandt', index: 'Challandt', align: 'left', width: 80 },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 150 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 150 },
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 80, hidden: true },
                    { name: 'Status', index: 'Status', align: 'left', width: 80, hidden: true },
                    { name: 'import', index: 'import', align: 'left', width: 80, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'left', width: 80, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'left', width: 80, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'left', width: 80, hidden: true },
                    { name: 'Remark', index: 'Remark', align: 'left', width: 80, hidden: true },
                    { name: 'AllBuyer', index: 'AllBuyer', align: 'left', width: 80, hidden: true },
                    { name: 'AllStyle', index: 'AllStyle', align: 'left', width: 80, hidden: true },
                    { name: 'AllKeyNo', index: 'AllKeyNo', align: 'left', width: 80, hidden: true },
                    { name: 'AllPo_No', index: 'AllPo_No', align: 'left', width: 80, hidden: true },
                    { name: 'Req_TaxInvoice', index: 'Req_TaxInvoice', align: 'left', width: 80, hidden: true },
                    { name: 'VendorName', index: 'VendorName', align: 'left', width: 80, hidden: true },
                    { name: 'GST_BillNo', index: 'GST_BillNo', align: 'left', width: 80, hidden: true },
                    { name: 'editable', index: 'editable', align: 'left', width: 80, hidden: true },
                    { name: 'TCS_Per', index: 'TCS_Per', align: 'left', width: 80, hidden: true },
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
    var ChallanNo = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Challanno');
    var Challandt = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Challandt');
    $("#LblChallanNo").text(ChallanNo);
    Challandt = Challandt.replace(' ', '-').replace(' ', '-');
    $("#txtChallanDt").val(Challandt);


    var Process = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Process');
    var status = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Status');
    var Jobber = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Jobber');
    var Import = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'import');
    var Vendor = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Vendor');
    var BuyerId = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'BuyerId');
    var StyleId = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'StyleId');
    var STYLENO = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'StyleNo');
    var key_number = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Key_Number');

    var Remarks = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Remark');

    var AllBuyer = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'AllBuyer');
    var AllStyle = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'AllStyle');
    var AllKeyNo = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'AllKeyNo');

    var AllPo_No = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'AllPo_No');
    var Req_TaxInvoice = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Req_TaxInvoice');
    var VendorName = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'VendorName');
    var GST_BillNo = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'GST_BillNo');
    var editable = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'editable');

    var TCS_Per = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'TCS_Per');
    $("#txtTCS_Per").val(TCS_Per);

    if (editable == 1)
        $("#btnSave").show();
    else
        $("#btnSave").hide();

    $('#TxtEwayBill').val(GST_BillNo);
    $("#DDLType option").filter(function (index) { return $(this).text() === Process }).attr('selected', 'selected');
    $("#DDLStatus option").filter(function (index) { return $(this).text() === status }).attr('selected', 'selected');
    $("#DDLPurchaseType option").filter(function (index) { return $(this).val() === Import }).attr('selected', 'selected');
    // $("#DDLParty option").filter(function (index) { return $(this).val() === Vendor }).attr('selected', 'selected');
    $("#DDLTaxInvoice option").filter(function (index) { return $(this).val() === Req_TaxInvoice }).attr('selected', 'selected');


    BindCommondDropDown('DDLParty', 0, 'Issue ToParty', Vendor, VendorName);
    $("#TxtRemarks").val(Remarks);
    $("#txtBuyer").val(AllBuyer);
    $("#txtStyleNO").val(AllStyle);
    $("#txtKeyNumber").val(AllKeyNo);

    setTimeout(function () {
        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        if (IssueTo == "Processor" || IssueTo == "General") {
            BindDetailGrid(11);
            BindGrid(5);
        }
        else {
            BindDetailGridJobber(11);
            BindGridJobber(5);
        }

    }, 300);


    $("#TxtParty").val(VendorName);
}

function DisableEditMode(Type) {

    // $("#txtChallanDt").prop('disabled', Type);
    $("#DDLType").prop('disabled', Type);
    $("#DDLStatus").prop('disabled', Type);
    $("#DDLPurchaseType").prop('disabled', Type);
    // $("#DDLIssueTo").prop('disabled', Type);
    $("#DDLParty").prop('disabled', Type);
    $("#TxtParty").prop('disabled', Type);

    $("#txtBuyer").prop('disabled', Type);
    $("#DDLBuyer").prop('disabled', Type);
    $("#DDLStyle").prop('disabled', Type);
    $("#txtStyleNO").prop('disabled', Type);

    $("#DDLKeyNumber").prop('disabled', Type);
    $("#txtKeyNumber").prop('disabled', Type);
    $("#txtReference").prop('disabled', Type);
    $("#DDLReference").prop('disabled', Type);


    $("#DDLFabric").prop('disabled', Type);
    $("#DDLPrint").prop('disabled', Type);
    $("#DDLColour").prop('disabled', Type);
    $("#DDLQuality").prop('disabled', Type);
    $("#DDLProcess").prop('disabled', Type);


    ResetControl(0);


}
function validateSave() {
    var Buyer = $("#HBuyerId").val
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
    var HSNMsg = 0;
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = j + 1;
        var CurrQty = $('#TxtCurrentIssueDet' + CurrRow).val();

        if (parseFloat(CurrQty) > 0) {
            CheckGrid = '1';

            var HSNCode = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'HSNCode');
            if ((Challano.indexOf("JF") > 0 || Challano.indexOf("SF") > 0) && HSNCode.length < 6) {
                HSNMsg = 1;
            }

        }

    }
    if (CheckGrid == '0') {
        alert('Please enter value against any item  to save !');
        return false;
    }

    if (HSNMsg == 1) {
        alert("HSN Code should be minimum 6-Digits  ")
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

    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var ReportType = "P";
    if (IssueTo == "Processor")
        ReportType = "P";
    else if (IssueTo == "Jobber")
        ReportType = "J";
    else if (IssueTo == "Other" || IssueTo == "General")
        ReportType = "O";

    var url = "";
    if (IssueTo == "Processor")
        url = "/Reports/IssueChallan.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&Compcode=" + $("#HCompcode").val() + "&ReportType=" + ReportType + "";
    else
        url = "/Reports/IssueChallan.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&Compcode=" + $("#HCompcode").val() + "&ReportType=" + ReportType + "";

    url = "/Reports/PrintReport.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&EmbReportType=" + ReportType + "&Compcode=" + $("#HCompcode").val() + "&Portrait=0&ReportName=FabricIssue&Option=1";
    // var url = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=A&Compcode=" + $("#HCompcode").val() + "";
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

    var rowCount = $('#GrdReusableStock tr').length;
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
function ResetControl(Type) {

    if (Type == 0) {

        $("#DDLParty").val(0).find('option:selected');
        $("#TxtParty").val('-Party-');

        $("#BuyerSelAll").prop('checked', false);
        $("#txtBuyer").val('-Buyer-');
        $('#DVBuyer').find('label').remove();
        $('#DVBuyer').find('br').remove();

        $("#txtStyleNO").val('-Style-');
        $("#StyleNoSelAll").prop('checked', false);
        $('#DVStyle').find('label').remove();
        $('#DVStyle').find('br').remove();


        $("#txtKeyNumber").val('-Key Number-');
        $("#KeyNumberSelAll").prop('checked', false);
        $('#DVKeyNumber').find('label').remove();
        $('#DVKeyNumber').find('br').remove();


        $("#KeyReferenceSelAll").prop('checked', false);
        $("#txtReference").val('-Reference No-');
        $('#DVReference').find('label').remove();
        $('#DVReference').find('br').remove();

        $("#DDLFabric").val(0).find('option:selected');
        $("#DDLPrint").val(0).find('option:selected');
        $("#DDLColour").val(0).find('option:selected');
        $("#DDLQuality").val(0).find('option:selected');
        $("#DDLProcess").val(0).find('option:selected');

        $("#GrdIssueChallan").jqGrid("clearGridData", true);
        $("#GrdIssueChallanDetail").jqGrid("clearGridData", true);
        $("#btnSave").show();
        $("#TxtRemarks").val('');
    }
    if (Type == 1) {
        $("#txtStyleNO").val('-Style-');
        $("#StyleNoSelAll").prop('checked', false);
        $('#DVStyle').find('label').remove();
        $('#DVStyle').find('br').remove();


        $("#txtKeyNumber").val('-Key Number-');
        $("#KeyNumberSelAll").prop('checked', false);
        $('#DVKeyNumber').find('label').remove();
        $('#DVKeyNumber').find('br').remove();


        $("#KeyReferenceSelAll").prop('checked', false);
        $("#txtReference").val('-Reference No-');
        $('#DVReference').find('label').remove();
        $('#DVReference').find('br').remove();

        $("#DDLFabric").val(0).find('option:selected');
        $("#DDLPrint").val(0).find('option:selected');
        $("#DDLColour").val(0).find('option:selected');
        $("#DDLQuality").val(0).find('option:selected');
        $("#DDLProcess").val(0).find('option:selected');

        $("#GrdIssueChallan").jqGrid("clearGridData", true);
        $("#GrdIssueChallanDetail").jqGrid("clearGridData", true);
        $("#btnSave").show();
        $("#TxtRemarks").val('');
    }

    if (Type == 2) {

        $("#txtKeyNumber").val('-Key Number-');
        $("#KeyNumberSelAll").prop('checked', false);
        $('#DVKeyNumber').find('label').remove();
        $('#DVKeyNumber').find('br').remove();


        $("#KeyReferenceSelAll").prop('checked', false);
        $("#txtReference").val('-Reference No-');
        $('#DVReference').find('label').remove();
        $('#DVReference').find('br').remove();

        $("#DDLFabric").val(0).find('option:selected');
        $("#DDLPrint").val(0).find('option:selected');
        $("#DDLColour").val(0).find('option:selected');
        $("#DDLQuality").val(0).find('option:selected');
        $("#DDLProcess").val(0).find('option:selected');

        $("#GrdIssueChallan").jqGrid("clearGridData", true);
        $("#GrdIssueChallanDetail").jqGrid("clearGridData", true);
        $("#btnSave").show();
        $("#TxtRemarks").val('');
    }

    if (Type == 3) {

        $("#KeyReferenceSelAll").prop('checked', false);
        $("#txtReference").val('-Reference No-');
        $('#DVReference').find('label').remove();
        $('#DVReference').find('br').remove();

        $("#DDLFabric").val(0).find('option:selected');
        $("#DDLPrint").val(0).find('option:selected');
        $("#DDLColour").val(0).find('option:selected');
        $("#DDLQuality").val(0).find('option:selected');
        $("#DDLProcess").val(0).find('option:selected');

        $("#GrdIssueChallan").jqGrid("clearGridData", true);
        $("#GrdIssueChallanDetail").jqGrid("clearGridData", true);
        $("#btnSave").show();
        $("#TxtRemarks").val('');
    }
}
function FIlterFromDiv(DivCtrl, CurrTxt) {
    $(DivCtrl + ' label').each(function () {
        var CurrText = $(this).text().toUpperCase();
        if (CurrText.indexOf($(CurrTxt).val().toUpperCase()) > -1) {
            $(this).prev('br').remove();
            $(this).before('<br/>');
            $(this).show();
        }
        else {
            $(this).hide();
            $(this).prev('br').remove();

        }
    });
}
function BindOtherIssueGrid() {

    $('#GrdIssueChallan').jqGrid('GridUnload');
    $("#GrdIssueChallan").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Key Number', 'StyleNo', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Total Required', 'Already Issue'
                   , 'Qty to be Issue', 'Current Issue', 'Remarks', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 80 },
                    { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 40, formatter: 'number' },
                    { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 40, formatter: 'number' },
                    { name: 'BalQty', index: 'BalQty', align: 'right', width: 40, formatter: 'number' },
                    { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 60, formatter: TxtCurrentIssue },
                    { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarks },
                    { name: 'FabID', index: 'AccID', align: 'right', width: 40, hidden: true },
                    { name: 'PrintID', index: 'TypeID', align: 'right', width: 40, hidden: true },
                    { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
                    { name: 'QualityID', index: 'QualityID', align: 'right', width: 40, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'right', width: 40, hidden: true },
        ],

        height: 250,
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
function AddMoreOtherIssuechallan() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var CurrRow = 0;
    var Arrindex = 0;
    for (var i = 0; i < idDetails.length; i++) {
        CurrRow = idDetails[i];

        GridJdata[Arrindex] = {
            "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number')
            , "StyleNo": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleNo')
            , "Fabric": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Fabric')
            , "Print": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Print')
            , "Colour": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour')
            , "Quality": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Quality')
            , "Process": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process')
            , "TotalRequired": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalRequired')
            , "AlreadyIssue": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AlreadyIssue')
            , "BalQty": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BalQty')
            , "CurrQty": $('#TxtCurrentIssue' + CurrRow).val()
            , "Remark": $('#TxtRemarks' + CurrRow).val()
            , "FabID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID')
            , "PrintID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID')
            , "ColorID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID')
            , "QualityID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID')
            , "StyleId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId')
            , "BuyerId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BuyerId')
        }

        Arrindex += 1;
    }


    GridJdata[Arrindex] = {
        "Key_Number": $('#txtKeyNumber').attr('title').slice(0, -1)
              , "StyleNo": $('#txtStyleNO').attr('title').slice(0, -1)
              , "Fabric": ($('#DDLFabric').find('option:selected').text() == '-Fabric-' ? '' : $('#DDLFabric').find('option:selected').text())
              , "Print": ($('#DDLPrint').find('option:selected').text() == '-Print-' ? '' : $('#DDLPrint').find('option:selected').text())
              , "Colour": ($('#DDLColour').find('option:selected').text() == '-Colour-' ? '' : $('#DDLColour').find('option:selected').text())
              , "Quality": ($('#DDLQuality').find('option:selected').text() == '-Quality-' ? '' : $('#DDLQuality').find('option:selected').text())
              , "Process": $('#DDLProcess').find('option:selected').text()
              , "TotalRequired": 0
              , "AlreadyIssue": 0
              , "BalQty": 0
              , "CurrQty": 0
              , "Remark": $('#TxtRemarks').val()
              , "FabID": $('#DDLFabric').find('option:selected').val()
              , "PrintID": $('#DDLPrint').find('option:selected').val()
              , "ColorID": $('#DDLColour').find('option:selected').val()
              , "QualityID": $('#DDLQuality').find('option:selected').val()
              , "BuyerId": $('#HBuyerId').val().slice(0, -1)
              , "StyleId": $('#HStyleId').val().slice(0, -1)

    }

    jQuery("#GrdIssueChallan").jqGrid("clearGridData");
    var Reccount = 0;
    var mydata = GridJdata;
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdIssueChallan").jqGrid('addRowData', Reccount, mydata[i]);
    }

}
function AddItemValidation() {

    var Key_Number = $('#txtKeyNumber').attr('title');
    if (typeof (Key_Number) !== "undefined")
        Key_Number = ($('#txtKeyNumber').attr('title').slice(0, -1) == '-Key Number-' ? '' : $('#txtKeyNumber').attr('title').slice(0, -1));
    else
        Key_Number = "";

    //var StyleNo = ($('#txtStyleNO').attr('title').slice(0, -1) == '-Style-' ? '' : $('#txtStyleNO').attr('title').slice(0, -1));
    //var Fabric = ($('#DDLFabric').find('option:selected').text() == '-Fabric-' ? '' : $('#DDLFabric').find('option:selected').text());
    //var Print = ($('#DDLPrint').find('option:selected').text() == '-Print-' ? '' : $('#DDLPrint').find('option:selected').text());
    //var Colour = ($('#DDLColour').find('option:selected').text() == '-Colour-' ? '' : $('#DDLColour').find('option:selected').text());
    //var Quality = ($('#DDLQuality').find('option:selected').text() == '-Quality-' ? '' : $('#DDLQuality').find('option:selected').text());
    //var Process = $('#DDLProcess').find('option:selected').text();

    var Remark = $('#TxtRemarks').val();
    var FabID = $('#DDLFabric').find('option:selected').val();
    var PrintID = $('#DDLPrint').find('option:selected').val();
    var ColorID = $('#DDLColour').find('option:selected').val();
    var QualityID = $('#DDLQuality').find('option:selected').val();
    var BuyerId = $('#HBuyerId').val().slice(0, -1);
    var StyleId = $('#HStyleId').val().slice(0, -1);

    if (BuyerId == 0) {
        alert('Please select Buyer !');
        return false;
    }
    if (StyleId == 0) {
        alert('Please select Style !');
        return false;
    }

    if (Key_Number == '') {
        alert('Please select Key Number !');
        return false;
    }

    if (FabID == '0') {
        alert('Please select Fabric !');
        return false;
    }

    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var CurrRow = 0;
    var DuplicateCheck = 0;
    for (var i = 0; i < idDetails.length; i++) {
        CurrRow = idDetails[i];

        var GKey_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
        var GStyleNo = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleNo');
        var GFabric = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Fabric');
        var GPrint = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Print');
        var GColour = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour');
        var GQuality = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Quality');
        var GProcess = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process');
        var GTotalRequired = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalRequired');
        var GAlreadyIssue = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AlreadyIssue');
        var GBalQty = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BalQty');
        var GCurrQty = $('#TxtCurrentIssue' + CurrRow).val();
        var GRemark = $('#TxtRemarks' + CurrRow).val();
        var GFabID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID');
        var GPrintID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID');
        var GColorID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID');
        var GQualityID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID');
        var GStyleId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId');
        var GBuyerId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BuyerId');

        if (BuyerId == GBuyerId && StyleId == GStyleId && Key_Number == GKey_Number && FabID == GFabID) {
            DuplicateCheck = 1;
            break;
        }

    }
    if (DuplicateCheck == 1) {
        alert('Duplicate record Found ! please  check !');
        return false;
    }

}
function SaveProcessor() {
    var Gridmaindata = GetProcessorData();

    var Party = $("#DDLParty").find("Option:selected").val();
    var Status = $("#DDLStatus").find("Option:selected").text();
    var PurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
    var DIssueTo = $("#DDLIssueTo").find("Option:selected").text();
    var Type = $("#DDLType").find("Option:selected").text();
    var TaxInvoice = $("#DDLTaxInvoice").find("Option:selected").val();

    var TCS_Per = $("#txtTCS_Per").val();

    var Ch_WiseRemarks = $("#TxtRemarks").val();
    var ChallanNo = $("#LblChallanNo").text();
    var Challandate = $("#txtChallanDt").val();
    var EwayBill = $("#TxtEwayBill").val();


    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var Mode = $("#HMode").val()

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridmaindataProcessor:" + JSON.stringify(Gridmaindata) + ",Party:" + JSON.stringify(Party) + ",Ch_WiseRemarks:" + JSON.stringify(Ch_WiseRemarks) +
            ",ChallanNo:" + JSON.stringify(ChallanNo) + ",Challandate:" + JSON.stringify(Challandate) +
             ",Status:" + JSON.stringify(Status) + ",PurchaseType:" + JSON.stringify(PurchaseType) + ",DIssueTo:" + JSON.stringify(DIssueTo) +
             ",Compcode:" + JSON.stringify(Compcode) + ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",Username:" + JSON.stringify(Username) +
             ",Compname:" + JSON.stringify(Compname) + ",Mode:" + JSON.stringify(Mode) + ",Type:" + JSON.stringify(Type) +
             ",TaxInvoice:" + JSON.stringify(TaxInvoice) + ",EwayBill:" + JSON.stringify(EwayBill) + ",TCS_Per:" + JSON.stringify(TCS_Per) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d > 0) {
                alert('Record Save Successfully !');
                PrintChallan();
                return;
            }
            else {
                alert('Some Error occured !');
                $("#btnSave").show();
            }
        }
    });
}
function GetProcessorData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdIssueChallanDetail").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var CurrQty = $('#TxtCurrentIssueDet' + CurrRow).val();

        if (CurrQty != '' && CurrQty != '0') {

            GridJdata[Arrindex] = {
                "Key_Number": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number')
                , "Process": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'NewProcess')
                 , "Remarks": $('#TxtRemarksDet' + CurrRow).val()
                 , "FabID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'FabID')
                 , "PrintID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'PrintID')
                 , "ColorID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'ColorID')
                 , "QualityID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'QualityID')
                 , "StyleId": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleId')
                 , "BuyerId": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'BuyerId')
                 , "CurrQty": CurrQty
                 , "UOM": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM')
                 , "Grn_Id": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Grn_Id')
                 , "Style_fab_id": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Style_fab_id')
                 , "Edp_Number": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Edp_Number')
                 , "Po_no": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Po_no')
                 , "PO_ID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'PO_ID')
                 , "Width": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Width')
                 , "Rate": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Rate')
                 , "GSTPer": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'GSTPer')
                 , "TotalValue": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TotalValue')
                 , "HSNCode": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'HSNCode')
                 , "SACCode": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'SACCode')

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
        height: 465,
        width: 640,
        title: "Open Challan"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    $("#BtnShowChallan").focus();
}
function BindProcess(Ctrl, BindType, FieldName, SelValue, FilterText) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurStatus = $("#DDLStatus").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = ($("#HStyleId").val() == '' ? '0' : $("#HStyleId").val());
    var Key_Number = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());

    if (typeof (Party) === "undefined")
        Party = 0;
    if (typeof (PurchaseType) === "undefined")
        PurchaseType = 2;

    var FabIds = $('#DDLFabric').find('option:selected').val();
    if (typeof (FabIds) === "undefined")
        FabIds = 0;

    var Printids = $('#DDLPrint').find('option:selected').val();
    if (typeof (Printids) === "undefined")
        Printids = 0;
    var colourids = $('#DDLColour').find('option:selected').val();
    if (typeof (colourids) === "undefined")
        colourids = 0;

    var Qualityids = $('#DDLQuality').find('option:selected').val();
    if (typeof (Qualityids) === "undefined")
        Qualityids = 0;

    var Process = $("#DDLProcess").find('option:selected').val();
    if (typeof (Process) === "undefined")
        Process = '0';

    var Mattype = $("#HMatType").val();

    $('.' + Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Compcode), Type: JSON.stringify(Type), PurStatus: JSON.stringify(PurStatus), PurchaseType: JSON.stringify(PurchaseType)
             , IssueTo: JSON.stringify(IssueTo), Party: JSON.stringify(Party), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number), Bind: JSON.stringify(BindType)
            , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), colourids: JSON.stringify(colourids), Qualityids: JSON.stringify(Qualityids)
            , Process: JSON.stringify(Process), Mattype: JSON.stringify(Mattype), FilterText: JSON.stringify(FilterText)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var Count = 1;
            $.each(response.d, function () {
                $('.' + Ctrl).append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function ChangeProcess(RowNo) {
    ROwHighLighted(RowNo);
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();


    var SKey_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var SStyleName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleNo');
    var SAccName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Fabric');
    var STYPEName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Print');
    var SColourName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var SSizeName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Quality');

    var SUOM = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM');
    var SProcess = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SUniqueName = SKey_Number + '' + SStyleName + '' + SAccName + '' + STYPEName + '' + SSizeName + '' + SColourName + '' + SUOM + '' + SProcess;
    var SGProcess = $("#DDLGProcess-" + RowNo).find('option:selected').text();

    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = j + 1;


        var DKey_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
        var DStyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
        var DAccName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Fabric');
        var DTYPEName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Print');
        var DColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
        var DSizeName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'QUALITY');

        var DUOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
        var DProcess = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
        var DUniqueName = DKey_Number + '' + DStyleName + '' + DAccName + '' + DTYPEName + '' + DSizeName + '' + DColourName + '' + DUOM + '' + DProcess;

        if (SUniqueName == DUniqueName) {

            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'NewProcess', SGProcess);

        }

    }
}
function ChangeRate(CurrRate, RowNo) {
    ROwHighLighted(RowNo);
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();


    var SKey_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var SStyleName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleNo');
    var SAccName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Fabric');
    var STYPEName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Print');
    var SColourName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var SSizeName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Quality');
    var SUOM = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM');
    var SProcess = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SUniqueName = SKey_Number + '' + SStyleName + '' + SAccName + '' + STYPEName + '' + SSizeName + '' + SColourName + '' + SUOM + '' + SProcess;
    var SRate = $("#TxtCurrRate" + RowNo).val();
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = j + 1;


        var DKey_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
        var DStyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
        var DAccName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Fabric');
        var DTYPEName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Print');
        var DColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
        var DSizeName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'QUALITY');
        var DUOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
        var DProcess = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
        var DUniqueName = DKey_Number + '' + DStyleName + '' + DAccName + '' + DTYPEName + '' + DSizeName + '' + DColourName + '' + DUOM + '' + DProcess;

        if (SUniqueName == DUniqueName) {
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'Rate', SRate);
        }

    }
}
function OpenGSTDet(RowNo) {


    var Rate = parseFloat(($("#TxtCurrRate" + RowNo).val() == '' ? '0' : $("#TxtCurrRate" + RowNo).val()));

    var CurrentQty = $("#TxtCurrentIssue" + RowNo).val();
    if (Rate == 0) {
        alert('Please Enter Rate !');
        return false;
    }
    if (CurrentQty == '' || CurrentQty == '0') {
        alert('Please Enter Qty to issue  !');
        return false;
    }


    var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer');
    var TotalValue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalValue');
    var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'HSNCode');
    var SACCode = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SACCode');


    var CurrentQty = parseFloat($("#TxtCurrentIssue" + RowNo).val());
    var totalVal = 0;

    if (GSTPer != 0) {
        totalVal = parseFloat(CurrentQty) + parseFloat(((CurrentQty * Rate) / GSTPer).toFixed(3));
    }

    $("#DDLGSTPer").val(GSTPer).find('option:selected');
    $("#TxtTotalValue").val(totalVal);
    $("#TxtHSNCode").val(HSNCode);
    $("#TxtSACCode").val(SACCode);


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
function UpdateGSTDet(RowNo) {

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
    var SRate = $("#TxtCurrRate" + RowNo).val();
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
            var GSTPer = $("#DDLGSTPer").find('option:selected').val();

            var TotalValue = $("#TxtTotalValue").val();
            var HSNCode = $("#TxtHSNCode").val();
            var SACCode = $("#TxtSACCode").val();

            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'GSTPer', GSTPer);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'TotalValue', TotalValue);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'HSNCode', HSNCode);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'SACCode', SACCode);


        }

    }
}
function ValidateProcessorSave() {
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var Arrindex = 0;
    var CheckGSTPer = 1;
    var CheckHSN = 1;
    var CheckSAC = 1;
    var SelErrorRow = 0;
    var Challano = $("#LblChallanNo").text();
    if (idDetails.length == 0) {
        alert('No Record to Save !');
        return false;
    }
    var HSNMsg = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var GSTper = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer');
        var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');
        var SACCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode');
        var IssueQty = $("#TxtCurrentIssue" + CurrRow).val();
        if (IssueQty != '' && IssueQty != '0') {

            if (GSTper == '0') {
                CheckGSTPer = 0;
                SelErrorRow = CurrRow;
                break;
            }
            if (HSNCode == '' && SACCode == '') {
                CheckHSN = 0;
                SelErrorRow = CurrRow;
                break;
            }

            if (HSNCode != '' && HSNCode.length < 6) {
                HSNMsg = 1;
            }

        }

    }
    if (CheckGSTPer == 0) {
        alert('Please select GST %!');
        OpenGSTDet(SelErrorRow);
        ROwHighLighted(SelErrorRow);

        return false;
    }

    if (CheckHSN == 0) {
        alert('Please Enter HSN or SAC Code !');
        OpenGSTDet(SelErrorRow);
        ROwHighLighted(SelErrorRow);
        return false;
    }

    if (HSNMsg == 1) {
        alert("HSN Code should be minimum 6-Digits  ")
        return false;
    }

}

function ExpandDropdown(DDlCtrl, TxtCtrl, CurrEventName) {
    setTimeout(function () {

        $("#Clone1").remove();
        var $target = $(DDlCtrl);
        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });
        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        //var Autowidth = '300px';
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
            height: '300px',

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
    if (CurrEventName == 'Party') {

        $("#txtBuyer").val('-Buyer-');
        $("#txtStyleNO").val('-Style-');
        $(".cStyleNo").prop('checked', false);
        $("#txtKeyNumber").val('-Key Number-');
        $(".cKeyNumber").prop('checked', false);
        $("#txtReference").val('-Reference No-');
        $(".cReference").prop('checked', false);
        $("#HBuyerId").val('');
        $("#HStyleId").val('')
        BindBuyer('DDLBuyer', 1, 'Buyer', '', '');
        GenerateChallan();

        var CompCode = $("#HCompcode").val();
        var party = $("#DDLParty").find("option:selected").val();
        var Date = $("#txtChallanDt").val();
        var FormType = "FAB_MIS_ISSUE";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "btnSave");
    }


}
function VerifiedChallan() {
    var ChallanNo = $("#LblChallanNo").text();
    var ChallanDate = $('#txtChallanDt').val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/VerifiedChallan",
        contentType: "application/json; charset=utf-8",
        data: {
            ChallanNo: JSON.stringify(ChallanNo), ChallanDate: JSON.stringify(ChallanDate)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var ArrStatus = response.d.split('$');

            if (parseInt(ArrStatus[1]) == 0) {

                alert('Challan date can`t be less than last challan Date ( ' + ArrStatus[0] + ' )');
                $("#btnSave").hide();
            }
            else {
                $("#btnSave").show();
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}