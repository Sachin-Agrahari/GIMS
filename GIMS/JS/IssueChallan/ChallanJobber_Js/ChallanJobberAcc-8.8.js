var URL = "JobberChallanAcc.aspx";
var PadsURL = "http://192.168.41.4:84";
PadsURL = "http://localhost:63202";


var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var dfd = jQuery.Deferred();
var checkAllMinusEntry = 0;
var CloseWindow = 0;
var PopupWindow = 0;
var Mandate = 0;
var PendingIssueCheck  = 'N';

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
        if ($("#cb1").prop('checked') == true) {
            $("#FilterArea").slideUp();
        }
        else {
            $("#FilterArea").slideDown();
        }
    });

    $("#CollapseExpad2").click(function () {
        if ($("#cb2").prop('checked') == true) {
            $("#EntryArea").slideUp();
        }
        else {
            $("#EntryArea").slideDown();
        }
    });

    $("#BtnRemarks").click(function () {
        $("#DivBigRemarks").slideToggle();
    }); 

    $("#btnSave").click(function () {

        if ($("#btnSave").val() != 'Save') {
            var OldPType = $("#HOldPartyType").val();
            var PType = $("#HPartyType").val();
            if (OldPType != PType) {
                alert('Party type different so party can`t change !');;
                return;
            }
        }

        var Party = GetSelectedValue("Dv_Party");
        if (Party == "0" || Party == "") {
            alert("Please select party .");
            return;
        }

        if ($("#btnSave").val() === 'Save') {
            if (ValidateActualChallanDate() == false)
                return;
        }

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
        Execute();
    });

    $("#btnEDIT").click(function () {
        // window.history.pushState('page2', 'Title', '/ExportOrder/Entry/IssueChallan/Accessory/JobberChallan.aspx?Mode=1');
        var ChallanNo = $('#LblChallanNo').text().substring(0, 10);;
        $('#txtChallanNo').val(ChallanNo);

        $("#HMode").val(1);
        $('#btnSave').val('Update');

        OpenEditPopup();
        $("#btnADD").css('background', '');
        $("#btnEDIT").css('background', 'red');
        DisableEditMode(true);
        $('#btnSave').show();
        $('#txtChallanNo').focus();
    });
    $("#btnADD").click(function () {
        var DaysRight = $("#HdaysRight").val();
        $("#HMode").val(0);
        // window.history.pushState('page2', 'Title', '/ExportOrder/Entry/IssueChallan/Accessory/JobberChallanAcc.aspx?Mode=0');

        $('#btnSave').val('Save');


        $('#txtChallanDt').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: "-" + DaysRight + "d"
        }).datepicker("setDate", "0");
        GenerateChallan();

        $("#btnADD").css('background', 'red');
        $("#btnEDIT").css('background', '');
        // $("#btnOpen").hide();



        DisableEditMode(false);
        $("#Dv_Party").igCombo({ disabled: false });
        $("#DDLStatus").igCombo({ disabled: false });

        // location.href = "/ExportOrder/Entry/IssueChallan/Accessory/JobberChallan.aspx?Mode=0";
    });
    $("#BtnShow").click(function () {
        var idDetails = jQuery("#GrdOpenGrid").getDataIDs();
        var check = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrId = j + 1;
            if ($('#ChkChallan' + CurrId).is(':checked')) {
                check = 1;
                var Recvd_Qty = parseFloat($('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Recvd_Qty'));
                var key_number = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'key_number');
                var StyleId = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'StyleId');
                var STYLENO = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'STYLENO');
                var Po_no = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Po_no');
                var RefNo = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'RefNo');
                var Challandt = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Challandt');
                var Req_TaxInvoice = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Req_TaxInvoice');
                var Process = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Process');
                var Import = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'import');
                var status = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'status');

                $("#DDLType").igCombo('value', Process);
                $("#DDLPurchaseType").igCombo('value', Import);
                $("#ddltaxJob").igCombo('value', Req_TaxInvoice);

                if (status == 'Fresh')
                    $("#DDLStatus").igCombo('value', 0);
                else if (status.indexOf('Return') > -1)
                    $("#DDLStatus").igCombo('value', 1);
                else if (status.indexOf('Reproce') > -1)
                    $("#DDLStatus").igCombo('value', 2);
                else if (status.indexOf('Reject') > -1)
                    $("#DDLStatus").igCombo('value', 3);
                else if (status.indexOf('Inter') > -1)
                    $("#DDLStatus").igCombo('value', 4);
                else if (status.indexOf('Debit') > -1)
                    $("#DDLStatus").igCombo('value', 5);

                GetMaterial(1);
                ValidateEditMode(Challandt, "");

                if (Recvd_Qty > 0) {
                    alert('Already GRN Made against this challan,so you can`t edit !');
                    return;
                }

                $.when(BindEditableControl(CurrId), AfterResolve(key_number, StyleId, STYLENO, Po_no, RefNo, CurrId)).done(function (res1, res2) {
                    $("#DVOpenDialog").dialog('close');
                });


                break;
            }
        }
        if (check == 0) {
            alert('Plase select a record from list ...');
        }

        $("#cb1").prop('checked', false);
        $("#cb2").prop('checked', true);
        $("#FilterArea").slideUp();
        $("#EntryArea").slideDown();
        $('#BtnExecute').hide();
        CheckSaleChallan();

    });
    $("#btnPrint").click(function () {
        var ChallanNo = $('#LblChallanNo').text();
        $('#TxtPrintCHNo').val(ChallanNo);
        $('#TxtTOPrintCHNo').val(ChallanNo);
        $("#DvReportDialog").dialog('open');
    });
    $('#TxtPrintCHNo').keyup(function () {
        var ChallanNo = $('#TxtPrintCHNo').val();
        $('#TxtTOPrintCHNo').val(ChallanNo);

    });
    $("#DDLType").change(function () {
        GenerateChallan();
    });
    //$("#DDLStatus").change(function () {
    $(document).delegate("#DDLPurchaseType", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        $('#GrdIssueChallan').jqGrid('clearGridData');
        $('#GrdIssueChallanDetail ').jqGrid('clearGridData');
        GenerateChallan();
        GetMaterial(1);
    });
    $(document).delegate("#DDLStatus", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        var Status = $("#DDLStatus").igCombo('value');
        if (Status == 5)
            $("#ddltaxJob").igCombo('value', 'Y');
        else if (Status == 3)
            $("#ddltaxJob").igCombo('value', 'D');
        else
            $("#ddltaxJob").igCombo('value', 'J');

        var PType = $("#HPartyType").val();

        if (PType == "INTERNAL" || $("#btnSave").val() === 'Save') {
            GenerateChallan();
            GetMaterial(1);
        }

    });
    $(document).delegate("#ddltaxJob", "igcomboselectionchanged", function (evt, ui) {
        GenerateChallan();
    });
    $(document).click(function (e) {
        if (e.target.nodeName == 'TD' || e.target.className == 'MainDiv' || e.target.className == 'ui-jqgrid-bdiv')
            $(".MainDdl").slideUp();
    });
    $("#txtChallanNo").keypress(function (e) {
        if (e.keyCode == 13) {
            BindEditGrid();
        }

    });
    $("#TxtSearchChallanStyle").keypress(function (e) {
        if (e.keyCode == 13) {
            BindEditGrid();
        }

    });
    $('#BtnSearch').click(function () {
        BindEditGrid();
    });
    $(document).delegate("#Dv_Party", "igcomboselectionchanged", function (evt, ui) {

        var Vendor = $("#Dv_Party").igCombo('value');

        var CompCode = $("#HCompcode").val();
        var Date = $("#txtChallanDt").val();
        var FormType = "ISSUEA";

        Frm_MasterPartyCheck(CompCode, Vendor, Date, FormType, "btnSave");

        GetPartyType(0, Vendor);
        changEvent(1);


    });
    $(document).delegate("#Dv_Reference", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_Buyer", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_Style", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_KeyNumber", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_Accessory", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_AccType", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_AccSize", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_Colour", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_Process", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $('#txtChallanDt').change(function () {
        ValidateChallan();
        GenerateChallan();
    });
    $('#txtHSNCode').keydown(function (e) {
        if (e.keyCode == 113) {

            var CurrRow = $("#DvRate").data('CurrRowId');

            var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
            var StyleId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId');
            var AccID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AccID');
            var TypeID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TypeID');
            var SizeID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SizeID');
            var ColorID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID');
            BindHSNHelp(StyleId, AccID, TypeID, SizeID, ColorID);
        }
    });
    $('#Dv_KeyNumber').on("click", ".ui-igcombo-clearicon", function () {
        $('#ChkDDlCheckAllKeyNumber').prop('checked', false);
    });
    $('#Dv_Style').on("click", ".ui-igcombo-clearicon", function () {
        $('#ChkDDlCheckAllStyle').prop('checked', false);
    });
    $('#Dv_Reference').on("click", ".ui-igcombo-clearicon", function () {
        $('#ChkDDlCheckAllDv_Reference').prop('checked', false);
    });
    $('#PartyAddress').click(function () {
        var PartyId = $("#Dv_Party").igCombo("value");
        if (PartyId != '' && PartyId != '0') {
            BindAddress(PartyId);
        }
        else {
            $('#DvVendorAddress').html('');
        }
    });
    $('#container').mouseout(function () {
        $("#container").dialog('close');

    });
    $('#ChkExtra').change(function () {
        $('#BtnExecute').css('background', 'red');
    });
    $('#btnEwayBill').click(function () {
        var EwayBillPrint = $('#HEwayPrint').val();
        var EwayBillCancel = $('#HEwaycancel').val();

        if (EwayBillPrint == 0) {
            $('#lblPrintEwayBill').hide();
            $('#DvPrintType').hide();
            $('#RdCancelEwayBill').prop('checked', true);
        }
        else {
            $('#RdPrintEwayBill').prop('checked', true);
            $('#lblPrintEwayBill').show();
            $('#DvPrintType').show();
        }
        if (EwayBillCancel == 0) {
            $('#lblCancelEwayBill').hide();
        }

        var ChallanNo = $('#LblChallanNo').text();
        var EwayBillNo = $('#txtEwayBillNo').val();
        if (EwayBillNo != "") {
            if ((EwayBillPrint == 1 || EwayBillCancel == 1)) {
                OpenEwayOption();
            }
        }
        else {
            OpenEwayBill(ChallanNo, EwayBillNo, 0);
        }
    });
    $("input[name='EwayTask']").change(function () {
        var EwayTask = $(this).val();
        if (EwayTask == 2) {
            $('#DvPrintType').hide();
        }
        else {
            $('#DvPrintType').show();
        }
    });
    $('#TxtTCSPer').keyup(function () {
        ReplicateTCS(0);
    });

    $('#BtnToBeIssue').click(function () {
        var GridJdata = new Array();
        var idDetails = jQuery("#GrdPendingToBeIssue").getDataIDs();
        var Arrindex = 0;

        var BuyerID = 0;
        var PartyId = 0;
        var purchase_type = 0;
        var StyleId = new Array();
        var key_number = new Array();

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            if ($("#Chk" + CurrRow).is(':checked') == true) {
                BuyerID = $('#GrdPendingToBeIssue').jqGrid('getCell', CurrRow, 'BuyerID');
                PartyId = $('#GrdPendingToBeIssue').jqGrid('getCell', CurrRow, 'PartyId');
                purchase_type = $('#GrdPendingToBeIssue').jqGrid('getCell', CurrRow, 'purchase_type');

                if (jQuery.inArray($('#GrdPendingToBeIssue').jqGrid('getCell', CurrRow, 'StyleId'), StyleId) == -1) {
                    StyleId.push($('#GrdPendingToBeIssue').jqGrid('getCell', CurrRow, 'StyleId'))
                }

                if (jQuery.inArray($('#GrdPendingToBeIssue').jqGrid('getCell', CurrRow, 'key_number'), StyleId) == -1) {
                    key_number.push($('#GrdPendingToBeIssue').jqGrid('getCell', CurrRow, 'key_number'))
                }
            }

        }

        $("#Dv_Party").igCombo('value', PartyId);
        $("#Dv_Buyer").igCombo('value', BuyerID);
        $("#DDLPurchaseType").igCombo('value', purchase_type);

        BindApiMultiStyle("Dv_Style", '', BuyerID, 0, 0, { width: 150, height: 28, dropDownHeight: 500, SelectedValue: StyleId, placeHolder: "Select Style", checkboxes: true });
        BindMultiKeyNoApi('Dv_KeyNumber', StyleId, 0, 0, { width: 150, height: 28, dropDownHeight: 500, SelectedValue: key_number, placeHolder: "Select KeyNumber", checkboxes: true });

        if (StyleId.length > 0)
            CloseWindow = 1;

        $("#DVToBeIssueDialog").dialog("close");
        var ChallanType = $("#DDLIssueTo").find("option:selected").val();
        if (Mandate == 1 && ChallanType != 2 && PendingIssueCheck == 'Y' ) {
            $("#Dv_Style").igCombo({ disabled: true });
            $("#Dv_KeyNumber").igCombo({ disabled: true });
        }

        //var ChallanType = $("#DDLIssueTo").find("option:selected").val();
        //setTimeout(function () {


        //    //if (ChallanType == 2 || ChallanType == 3)
        //    //    changEvent(5);
        //    //else
        //    //    changEvent(4);
        //}, 2000);
        SetStyle()

        setTimeout(function () {
            //  $("#Dv_Reference").prop('checked', true);
            // CheckedAllItems("#Dv_Reference", "Dv_Reference");
            //Execute();
        }, 5000);

        var startTime = '11:59 AM';
        var endTime = '18:00 PM';

        var curr_time = getval();
        if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime)) {
            if (CloseWindow == 0) {
                PopupWindow = 1;
              //  $("#BtnExecute").hide();

            }
            CloseWindow = 0;
        }

        $("#DVToBeIssueDialog").dialog("close");
    });

});

function SetStyle() {

    var Dv_Style = GetSelectedItemfromDropDown("Dv_Style");
    var Dv_KeyNumber = GetSelectedItemfromDropDown("Dv_KeyNumber");
    if (Dv_KeyNumber == 0 || Dv_Style == 0) {
        setTimeout(SetStyle, 100);
    }
    else {
        BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
        setTimeout(function () {
            $("#Dv_Reference").prop('checked', true);
            CheckedAllItems("#Dv_Reference", "Dv_Reference");
            Execute();


        }, 2000);
    }
}

function Execute() {

    var ChallanType = $("#DDLIssueTo").find("option:selected").val();

    var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");
    var Party = GetSelectedValue("Dv_Party");

    if (Party == "0" || Party == "") {
        alert("Please select party .");
        return;
    }
    if (ChallanType == 0 || ChallanType == 1) {
        if (ReferenceNo == "0" || ReferenceNo == "") {
            alert("Please select Challan No.");
            return;
        }
    }

    if ($("#cb2").prop('checked') == true) {
        $("#cb1").prop('checked', false);
    }
    else {
        $("#cb2").prop('checked', true);
        $("#cb1").prop('checked', false);
    }

    $("#FilterArea").slideUp();
    $("#EntryArea").slideDown();

    var Type = $("#DDLType").find('option:selected').text();
    // var PurStatus = $("#DDLStatus").find('option:selected').text();

    var PurStatus = $("#DDLStatus").igCombo("text");

    var PurchaseType = $("#DDLPurchaseType").igCombo("value");// $("#DDLPurchaseType").find('option:selected').val();
    var IssueTo = $("#DDLIssueTo").igCombo("text"); //$("#DDLIssueTo").find('option:selected').text();

    var Party = GetSelectedValue("Dv_Party");
    var Buyer = GetSelectedValue("Dv_Buyer");
    var Style = GetSelectedItemfromDropDown("Dv_Style");
    var Key_Number = GetSelectedItemfromDropDown("Dv_KeyNumber");
    var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");

    var AccIds = GetSelectedItemfromDropDown("Dv_Accessory");
    var Typeids = GetSelectedItemfromDropDown("Dv_AccType");
    var Sizeids = GetSelectedItemfromDropDown("Dv_AccSize");
    var colourids = GetSelectedItemfromDropDown("Dv_Colour");
    var Process = GetSelectedValue("Dv_Process");

    $('#lblChallanQty').text(0);
    $('#lblChallanValue').text(0);

    BindDetailGrid(11, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, AccIds, Typeids, Sizeids, colourids, Process);
    BindGrid(5, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, AccIds, Typeids, Sizeids, colourids, Process);

    $('#BtnExecute').css('background', '#3498db');
}

function PrintDialog() {
    var $ctrl = '<input type="checkbox" id= "ChkReportType" name= "ReportType" onclick="CheckRepType(event,this);"> Full Size</input>';

    $("#DvReportDialog").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        width: 520,
        height: 240,
        position: ['center', 'center'],
        title: 'Print Report...',
        buttons: {
            "": function () {
                if ($('#ChkReportType').prop('checked') == false)
                    $('#ChkReportType').prop('checked', true);
                else
                    $('#ChkReportType').prop('checked', false);
            },
            "Preview": function () {

                //  GetAllLockedGRN();

                var PrintCHNo = $("#TxtPrintCHNo").val();
                var TOPrintCHNo = $("#TxtTOPrintCHNo").val();

                if (PrintCHNo == '' || TOPrintCHNo == '') {
                    alert('Please Enter Challan# to Print !');
                    return;
                }
                PrintAllChallan(1);


            },
            "Print": function () {
                //GetAllLockedGRN();

                var PrintCHNo = $("#TxtPrintCHNo").val();
                var TOPrintCHNo = $("#TxtTOPrintCHNo").val();

                if (PrintCHNo == '' || TOPrintCHNo == '') {
                    alert('Please Enter Challan# to Print !');
                    return;
                }
                PrintAllChallan(0);


            },
            "Close": function () {
                $('#DvReportDialog').dialog("close");
                return false;
            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    $('.ui-dialog-buttonset button:eq(0)').append($ctrl);
    $('.ui-dialog-buttonset button:eq(0)').find('ChkReportType').remove();
    $('.ui-dialog-buttonset button:eq(0)').find("span").remove();

}
function CheckRepType(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

}
function UpdateURL() {
    var Baseurl = window.location.href;
    if (Baseurl.indexOf('http://localhost' > -1)) {
        PadsURL = "http://localhost:63202";
    }
    else {
        PadsURL = "http://192.168.41.4:84";
    }
}
function OnLoadCallEditMethod(Compcode, Mattype, Company, Factory, Username, Compname, Mode, DaysRight
    , SPLITGRN, TRANSFERSTOCK, ChallanType, DELPER, ProdSTOCK, IssueType, EwayBillGen, EwayBillPrint, EwayBillCancel, PendingIssueCheckAcc) {

    PendingIssueCheck = PendingIssueCheckAcc;

    $('#HEwayPrint').val(EwayBillPrint);
    $('#HEwaycancel').val(EwayBillCancel);
    $('#HEwayBillGen').val(EwayBillGen);
    $('#btnEwayBill').hide();
    $('#HIssueType').val(IssueType);
    UpdateURL();
    $('#DDLStatus').html('');

    if (ChallanType == 0) {
        $('#LblMainHeading').text('Accessory Issue Challan Against PO');
        $('#DDLStatus').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLStatus').append($("<option></option>").attr("value", "2").text("Reprocessing"));
        $('#DDLStatus').append($("<option></option>").attr("value", "3").text("Reject"));
        $('#DDLStatus').append($("<option></option>").attr("value", "5").text("Debit Note"));
        $('#lblExtra').show();
    }
    else if (ChallanType == 1) {
        $('#LblMainHeading').text(IssueType + ' Accessory Issue Challan Against Jobber');
        $('#DDLStatus').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLStatus').append($("<option></option>").attr("value", "4").text("Inter Transfer"));
        $('#lblExtra').show();
    }
    else if (ChallanType == 2) {
        $('#LblMainHeading').text('Accessory Issue Challan Against General');
        $('#DDLStatus').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLStatus').append($("<option></option>").attr("value", "4").text("Inter Transfer"));
        $('#DDLStatus').append($("<option></option>").attr("value", "5").text("Debit Note"));
    }
    else if (ChallanType == 3) {
        $('#LblMainHeading').text('Accessory Issue Challan Against Other');
        $('#DDLStatus').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLStatus').append($("<option></option>").attr("value", "4").text("Inter Transfer"));
        $('#DDLStatus').append($("<option></option>").attr("value", "5").text("Debit Note"));
    }


    $("#HSplitPer").val(SPLITGRN);
    $("#HTransferPer").val(TRANSFERSTOCK);
    $("#HProdSTOCK").val(ProdSTOCK);

    $("#HdaysRight").val(DaysRight);

    $("#HCompcode").val(Compcode);
    $("#HMatType").val(Mattype);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);
    $("#HMode").val(Mode);
    $("#HDELPER").val(DELPER);

    $("#DDLIssueTo").val(ChallanType).find("option:selected");

    $("#DDLType").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
    $("#DDLStatus").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
    $("#DDLIssueTo").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });

    $("#ddlChallanType").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
    $("#ddltaxJob").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });


    //if (Mode == 0) {
    $("#DDLType").igCombo({ disabled: true });
    //$("#DDLStatus").igCombo({ disabled: true });
    $("#DDLIssueTo").igCombo({ disabled: true });
    // }

    var jsonPurchaseData = [
        {
            DataValue: "Local", DataId: 2
        },
        {
            DataValue: "Import", DataId: 1,
        },
    ]

    $("#DDLPurchaseType").igCombo({
        width: 150, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonPurchaseData,
        textKey: "DataValue",
        valueKey: "DataId",
    });

    setTimeout(function () {
        $("#DDLPurchaseType").igCombo('value', '2');
    }, 200);

    BindMultiPartyApi("Dv_Buyer", 0, { width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });

    $(document).delegate("#Dv_Buyer", "igcomboselectionchanged", function (evt, ui) {
        changEvent(2);
    });
    var jsonData = [
        { DataValue: "", DataId: 0 }
    ]

    $("#Dv_Party").igCombo({ width: 373, height: 28, locale: { placeHolder: "Select Party" } });
    $("#Dv_Buyer").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Buyer" } });
    $("#Dv_Style").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Style" } });
    $(document).delegate("#Dv_Style", "igcombodropdownclosing", function (evt, ui) {
        //var Totitems = $("#Dv_Style").igCombo("items");
        //var Selitems = $("#Dv_Style").igCombo("selectedItems");

        //if (isNullAndUndef(Selitems) == false) {
        //    $('#ChkDDlCheckAllStyle').prop('checked', false);
        //    $("#Dv_Style").igCombo("closeDropDown");
        //}
        //else if (Totitems.length == Selitems.length) {
        //    $('#ChkDDlCheckAllStyle').prop('checked', true);
        //}
        //else {
        //    $('#ChkDDlCheckAllStyle').prop('checked', false);
        //}

        changEvent(3);

    });

    $("#Dv_KeyNumber").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select KeyNumber" } });
    $(document).delegate("#Dv_KeyNumber", "igcombodropdownclosing", function (evt, ui) {
        //changEvent(4);

        var Totitems = $("#Dv_KeyNumber").igCombo("items");
        var Selitems = $("#Dv_KeyNumber").igCombo("selectedItems");

        if (isNullAndUndef(Selitems) == false) {
            $('#ChkDDlCheckAllKeyNumber').prop('checked', false);
            $("#Dv_KeyNumber").igCombo("closeDropDown");
        }
        else if (Totitems.length == Selitems.length) {
            $('#ChkDDlCheckAllKeyNumber').prop('checked', true);
        }
        else {
            $('#ChkDDlCheckAllKeyNumber').prop('checked', false);
        }

        var ChallanType = $("#DDLIssueTo").find("option:selected").val();
        setTimeout(function () {
            if (ChallanType == 2 || ChallanType == 3)
                changEvent(5);
            else
                changEvent(4);
        }, 500);

    });

    $("#Dv_Accessory").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Accessory" } });
    $("#Dv_AccType").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Type" } });
    $("#Dv_AccSize").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Size" } });
    $("#Dv_Colour").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Colour" } });
    $("#Dv_Process").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Process" } });
    $("#Dv_Reference").igCombo({ width: 315, height: 28, locale: { placeHolder: "Select Reference" } });
    $("#DDLFabricTypeEdit").igCombo({ width: 140, height: 28, enableClearButton: false, mode: "dropdown", locale: { placeHolder: "Select Type" } });
    $("#DDLPurchaseTypeEdit").igCombo({ width: 140, height: 28, enableClearButton: false, mode: "dropdown", locale: { placeHolder: "Purchase Type" } });
    $("#DDLPurchaseStatusEdit").igCombo({ width: 140, height: 28, enableClearButton: false, mode: "dropdown", locale: { placeHolder: "Purchase Status" } });

    $(document).delegate("#Dv_Reference", "igcombodropdownclosing", function (evt, ui) {
        var Totitems = $("#Dv_Reference").igCombo("items");
        var Selitems = $("#Dv_Reference").igCombo("selectedItems");

        if (isNullAndUndef(Selitems) == false) {
            $('#ChkDDlCheckAllDv_Reference').prop('checked', false);
            $("#Dv_Reference").igCombo("closeDropDown");
        }
        else if (Totitems.length == Selitems.length) {
            $('#ChkDDlCheckAllDv_Reference').prop('checked', true);
        }
        else {
            $('#ChkDDlCheckAllDv_Reference').prop('checked', false);
        }

        setTimeout(function () {
            changEvent(5);
        }, 1000);
    });

    setTimeout(function () {
        GetMaterial(1);
    }, 200);

    if (Mode == 0) {
        $("#btnADD").css('background', 'red');
        $('#txtChallanDt').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: "-" + DaysRight + "d",
            maxDate: '0',
            beforeShowDay: function (date) {
                var day = date.getDay();
                return [day != 0, ''];
            }
        }).datepicker("setDate", "0");
        GenerateChallan();
    }
    else if (Mode == 1) {
        $("#btnADD").css('background', 'red');
        $('#txtChallanDt').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: "-" + DaysRight + "d"
        }).datepicker("setDate", "0");
        GenerateChallan();
    }
    else {
        $("#btnEDIT").css('background', 'red');
        DisableEditMode(true);
    }

    BindPrintArea();
    PrintDialog();
    if (ChallanType == 2 || ChallanType == 3)
        $('#Dv_Reference').hide();

    BindLocalGrid();

    BindGdPendingToBeIssue();
  //  BuyerOrderToBeReceivePopup();
    BuyerOrderLeftOverClosingPopup(0);
}
function isNullAndUndef(variable) {

    return (variable !== null && variable !== undefined);
}
function SelectAllStyle() {
    changEvent(3);
}
function SelectAllKeyNo() {
    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    if (ChallanType == 2 || ChallanType == 3)
        changEvent(5);
    else
        changEvent(4);
}
function BindLocalGrid() {
    var Compcode = $("#HCompcode").val();

    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();
    if (Mode == 0)
        ChallanNo = "";

    var DaysRight = $("#HdaysRight").val();
    var AgainstItemHide = true;

    $('#GrdIssueChallan').jqGrid('GridUnload');
    $("#GrdIssueChallan").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Against Item', 'Key Number', 'StyleNo', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'UOM', 'Total Required', 'Already Issue'
            , 'Qty to be Issue', 'In Stock', 'Current Issue', 'Remarks', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',''],
        colModel: [

            { name: 'AgainstItem', index: 'AgainstItem', align: 'left', width: 120, hidden: AgainstItemHide },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 67 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: 100 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 80 },
            { name: 'Size', index: 'Size', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 41 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 35 },
            { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 77, formatter: 'number' },
            { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 69, formatter: 'number' },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 70, formatter: 'number' },
            { name: 'GrnBalQty', index: 'GrnBalQty', align: 'right', width: 60, formatter: 'number' },
            { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 60, formatter: TxtCurrentIssue },
            { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarks },
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 30, formatter: ImgLotDetail },
            { name: 'AccID', index: 'AccID', align: 'right', width: 40, hidden: true },
            { name: 'TypeID', index: 'TypeID', align: 'right', width: 40, hidden: true },
            { name: 'SizeID', index: 'SizeID', align: 'right', width: 40, hidden: true },
            { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
            { name: 'Po_no', index: 'Po_no', align: 'right', width: 40, hidden: true },

            { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
            { name: 'Rate', index: 'Rate', align: 'right', width: 40, hidden: true },
            { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
            { name: 'Value', index: 'Value', align: 'right', width: 40, hidden: true },

            { name: 'CGSTRate', index: 'CGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'CGSTValue', index: 'CGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'SGSTRate', index: 'SGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'SGSTValue', index: 'SGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'IGSTRate', index: 'IGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'IGSTValue', index: 'IGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'DependGrn', index: 'DependGrn', align: 'right', width: 40, hidden: true },
            { name: 'CurrQty', index: 'CurrQty', align: 'right', width: 40, hidden: true },
            { name: 'Buyer', index: 'Buyer', align: 'right', width: 40, hidden: true },
            { name: 'PO_id', index: 'PO_id', align: 'right', width: 40, hidden: true },
            { name: 'PO_Acc_Issue_Id', index: 'PO_Acc_Issue_Id', align: 'right', width: 40, hidden: true },
            { name: 'UniqueName', index: 'UniqueName', align: 'right', width: 40, hidden: true },
        ],
        //pager: '#GrdIssueChallanpaging',
        height: 280,
        width: 1040,
        rowNum: 1000,
        //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            getTotalValue();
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


function ImgLotDetail(cellvalue, options, rowObject) {
    var challan_status = rowObject.challan_status;
    var StrCtrl = '';
    if (challan_status != 1) {
        StrCtrl = '<img src="/images/Allocate.png"  id="ImgLotDetail' + options.rowId + '"  onclick="OpenLotDetail(' + options.rowId + ',1)"  title="Lot Detail entry" />';
    }
    return StrCtrl;

}


function OpenLotDetail(RowNo, Type) {
    
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var TotatQty = 0;
    var ChallanNo = $('#LblChallanNo').text();
    var CurrAccID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'AccID');
    var CurrTypeID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TypeID');
    var CurrSizeID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SizeID');
    var CurrColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColourId');
    var CurrStyleId = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
    var CurrKey_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_number');

    for (var j = 1; j <= idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var AccessoryId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AccID');
        var TypeId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TypeID');
        var SizeId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SizeID');
        var ColorID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColourId');
        var StyleId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId');
        var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_number');
        var RowwiseQty = $('#TxtCurrentIssue' + j).val();

        if (CurrAccID == AccessoryId && CurrTypeID == TypeId && CurrColorID == ColorID && CurrSizeID == SizeId && CurrStyleId == StyleId && CurrKey_Number == Key_Number) {
            TotatQty += parseFloat(RowwiseQty);
        }
    }

    if (TotatQty == 0) {
        alert('Please enter Qty to Decide Lot !');
        return;
    }

    var AccessoryId = CurrAccID;
    var TypeId = CurrTypeID;
    var ColorID = CurrColorID;
    var SizeId = CurrSizeID;
    var KeyNo = CurrKey_Number;
    var StyleId = CurrStyleId;

    var url = '/Issue/LotIssue?PopupEnable=1&AccessoryId=' + AccessoryId +
        '&TypeId=' + TypeId +
        '&ColorId=' + ColorID +
        '&SizeId=' + SizeId +
        '&Qty=' + TotatQty +
        '&StyleId=' + StyleId +
        '&KeyNo=' + KeyNo +
        '&ChallanNo=' + ChallanNo +
        '&MatType=' + 'A' +
        '&FormType=' + 'Issue';


    var iframeHtml = '<iframe src="' + url + '" style="width:100%; height:643px; border:none;"></iframe>';

    $("#DVLotDetail").html(iframeHtml);

    //BindLotGrid(FabID, PrintID, ColorID, QualityID, '');

    $("#DVLotDetail").dialog({
        title: "Lot Details... !",
        width: 1200,
        height: 500,
        resizable: false,
        modal: true,
        dialogClass: "CustomizeDialog",
        position: { my: "center", at: "center", of: window }
    }).prev(".ui-dialog-titlebar")
        .css("background", "SkyBlue")
        .css("font-size", "16px")
        .css("font-family", "Calibri")
        .css("padding-left", "7px")
        .css("font-weight", "bold");
}

function GetGstType() {
    var Compcode = $("#HCompcode").val();
    var Party = GetSelectedValue("Dv_Party");

    $.ajax({
        type: 'POST',
        url: URL + "/GetGstType",
        data: "{CompCode:" + JSON.stringify(Compcode) + ",Party:" + JSON.stringify(Party) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#HGstType").val(response.d);
        }
    });

}
function GenerateChallan() {
    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var Mattype = $("#HMatType").val();
    var taxJob = $("#ddltaxJob").igCombo('value');
    var ChallanDate = $("#txtChallanDt").val();
    var Status = $("#DDLStatus").igCombo('value');
    var Party = GetSelectedValue("Dv_Party");// $("#Dv_Party").jqxComboBox('val');// $("#DDLParty").find('option:selected').val();
    var ChallanType = $("#DDLIssueTo").find('option:selected').text();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateChallanNo",
        data: "{CompCode:" + JSON.stringify(Compcode) + ",Process:" + JSON.stringify(Type) + ",MatType:" + JSON.stringify(Mattype)
            + " ,Status:" + JSON.stringify(Status) + ",taxJob:" + JSON.stringify(taxJob)
            + ",ChallanDate:" + JSON.stringify(ChallanDate) + ",Party:" + JSON.stringify(Party) + ",ChallanType:" + JSON.stringify(ChallanType)

            + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblChallanNo").text(response.d);

            CheckSaleChallan();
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
function GetMaterial(CtrlID) {
    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    var Status = $("#DDLStatus").igCombo('value');
    var ProcessType = $("#DDLType").find('option:selected').text();
    var AccIds = GetSelectedItemfromDropDown("Dv_Accessory");
    var Typeids = GetSelectedItemfromDropDown("Dv_AccType");
    var Sizeids = GetSelectedItemfromDropDown("Dv_AccSize");
    var colourids = GetSelectedItemfromDropDown("Dv_Colour");
    var Process = GetSelectedItemfromDropDown("Dv_Process");
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Key_Number = GetSelectedItemfromDropDown("Dv_KeyNumber");
    var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");
    var StyleIds = GetSelectedItemfromDropDown("Dv_Style");

    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();


    var MultiItem = false;

    if (ChallanType == 2 || ChallanType == 3) {
        ReferenceNo = Key_Number;
        if (CtrlID > 5)
            MultiItem = true;
    }


    var StyleURL = "";
    $.get('/URL.txt', function (data) {
        StyleURL = data;
        StyleURL += "/api/Issue/";
        StyleURL += "?RefNo=" + ReferenceNo + "&ProcessType=" + ProcessType + "&IssueTo=" + IssueTo + "&Bind=" + CtrlID + "&AccIds=" + AccIds + "&Typeids=" + Typeids;
        StyleURL += "&Sizeids=" + Sizeids + "&colourids=" + colourids + "&Process=" + Process + "&Status=" + Status + "&Compcode=" + Compcode;
        StyleURL += "&Companyid=" + Company + "&StyleIds=" + StyleIds;

        $.get(StyleURL, function (data) {
            var sou = data;
            //var sou = new $.jqx.dataAdapter(data);

            Control(CtrlID, sou, 150, MultiItem, false);

        })
    })

}
function BindCommondDropDown(Ctrl, BindType, FieldName, SelValue, CtrlID) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").find('option:selected').text();
    // var PurStatus = $("#DDLStatus").find('option:selected').text();
    // var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    // var IssueTo = $("#DDLIssueTo").find('option:selected').text();

    var PurStatus = $("#DDLStatus").igCombo('text');
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var IssueTo = $("#DDLIssueTo").igCombo('text');

    var Party = GetSelectedValue("Dv_Party");
    var Buyer = GetSelectedValue("Dv_Buyer");
    var Style = GetSelectedItemfromDropDown("Dv_Style");
    var Key_Number = GetSelectedItemfromDropDown("Dv_KeyNumber");

    var AccIds = GetSelectedValue("Dv_Accessory");
    var Typeids = GetSelectedValue("Dv_AccType");
    var Sizeids = GetSelectedValue("Dv_AccSize");
    var colourids = GetSelectedValue("Dv_Colour");
    var Process = GetSelectedValue("Dv_Process");
    var Company = $("#HCompany").val();
    var IssueType = $("#HIssueType").val();


    if (BindType == 4) {
        if (SelValue != "" && SelValue != "0")
            Key_Number = SelValue;

        var StyleURL = "";
        $.get('/URL.txt', function (data) {
            StyleURL = data;
            StyleURL += "/api/Issue/";
            StyleURL += "?Compcode=" + Compcode + "&Type=" + Type + "&PurStatus=" + PurStatus + "&PurchaseType=" + PurchaseType;
            StyleURL += "&IssueTo=" + IssueTo + "&Party=" + Party + "&Buyer=" + Buyer + "&Style=" + Style;
            StyleURL += "&Key_Number=" + Key_Number + "&Bind=" + BindType + "&AccIds=" + AccIds + "&Typeids=" + Typeids;
            StyleURL += "&Sizeids=" + Sizeids + "&colourids=" + colourids + "&Process=" + Process + "&Challan=" + SelValue + "&Companyid=" + Company + "&IssueType=" + IssueType;


            $.get(StyleURL, function (data) {
                var sou = data;
                if (SelValue == "")
                    Control(CtrlID, sou, 150, true, false);
                else {
                    Control(CtrlID, sou, 150, true, true);

                }

            })
        })
    }
    else {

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

                    var sou = response.d;
                    if (CtrlID == 5)
                        Control(CtrlID, sou, 150, true, false);
                    else
                        Control(CtrlID, sou, 150, false, false);//Party
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
    }
}
function Control(CtrlID, sou, Width, ChkBox, SelectAll) {
    var DDLCtrl = "", TitleName = "", dropDownWidth = 250, dropDownHeight = 150;


    if (CtrlID == 1) {
        DDLCtrl = "Dv_Party";
        TitleName = "Party";
        Width = 373;
        dropDownWidth = 373;
        dropDownHeight = 150;
    }

    if (CtrlID == 2) {
        DDLCtrl = "Dv_Buyer";
        TitleName = "Buyer";
    }

    if (CtrlID == 3) {
        DDLCtrl = "Dv_Style";
        TitleName = "Style";
    }

    if (CtrlID == 4) {
        DDLCtrl = "Dv_KeyNumber";
        TitleName = "KeyNumber";
    }

    if (CtrlID == 5) {
        DDLCtrl = "Dv_Reference";
        Width = 315;
        TitleName = "Reference";
    }

    if (CtrlID == 6) {
        DDLCtrl = "Dv_Accessory";
        TitleName = "Accessory";
    }

    if (CtrlID == 7) {
        DDLCtrl = "Dv_AccType";
        TitleName = "Type";
        dropDownWidth = 350;
        dropDownHeight = 150;
    }

    if (CtrlID == 8) {
        DDLCtrl = "Dv_AccSize";
        TitleName = "Size";
    }

    if (CtrlID == 9) {
        DDLCtrl = "Dv_Colour";
        TitleName = "Colour";
    }

    if (CtrlID == 10) {
        DDLCtrl = "Dv_Process";
        TitleName = "Process";
    }

    var headTemplate = "";

    if (ChkBox)
        headTemplate = " <div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll" + DDLCtrl
            + "' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div> ";

    $(document).delegate("#" + DDLCtrl, "igcomboselectionchanged", function (evt, ui) {
        changEvent(CtrlID);
    });

    $("#" + DDLCtrl).igCombo({
        dataSource: sou,
        width: Width,
        height: 28,
        dropDownWidth: dropDownWidth,
        dropDownHeight: dropDownHeight,
        textKey: "DataValue",
        valueKey: "DataId",
        virtualization: false,
        headerTemplate: headTemplate,
        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
        filteringType: "local",
        locale: { placeHolder: ("Select " + TitleName), noMatchFoundText: "Data selection Incorrect" },
        filteringCondition: "contains",
        highlightMatchesMode: "contains",
        placeHolder: "Focus me...",
        dropDownOrientation: "bottom",
        autoSelectFirstMatch: false,
        multiSelection: {
            enabled: ChkBox,
            showCheckboxes: ChkBox,
        }
    });

    //  var Totitems = $("#" + DDLCtrl).igCombo("items");
    //  var Selitems = $("#" + DDLCtrl).igCombo("selectedItems");
    //  if (Totitems.length == Selitems.length) {        
    //      $('#ChkDDlCheckAll' + DDLCtrl).prop('checked', true);
    //  }
    //  else {       
    //      $('#ChkDDlCheckAll' + DDLCtrl).prop('checked', false);
    //  }

    ////  alert('#ChkDDlCheckAll' + DDLCtrl)

    if (SelectAll) {
        $("#" + DDLCtrl).igCombo("selectAll");
    }



}
function changEvent(CtrlID) {

    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    var IssueType = $('#HIssueType').val();
    var Status = $("#DDLStatus").igCombo('value');

    if (CtrlID == 1) { //Party Change Event    

        if ($('#btnSave').val() != 'Update') {
            GetGstType();
            GenerateChallan();
        }

        var IssueTo = $("#DDLIssueTo").find('option:selected').val();
        if (IssueTo == 0 || Status == 2 || Status == 3 || (IssueTo == 1 && IssueType == 'Return'))
            BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
    }
    if (CtrlID == 2) { //Buyer Change Event

        var Buyer = "0";
        Buyer = GetSelectedValue("Dv_Buyer");
        BindApiMultiStyle("Dv_Style", '', Buyer, 0, 0, { StyleType: 1, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: true });

    }
    if (CtrlID == 3) { //Style Change Event

        var Style = GetSelectedItemfromDropDown("Dv_Style");
        BindMultiKeyNoApi('Dv_KeyNumber', Style, 0, 0, { OrderType: 1, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: true });
        if (ChallanType == 1  )  {//&& PopupWindow == 0
            BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
        }
        if (ChallanType == 2 || ChallanType == 3) {
            GetMaterial(6);
        }

    }
    if (CtrlID == 4) { //Key Number Change Event

        BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
    }
    if (CtrlID == 5) {  //Reference No Change Event
        GetMaterial(6);

    }
    if (CtrlID == 6) { //Accessory  Change Event
        GetMaterial(7);
        GetMaterial(8);
        GetMaterial(9);
        GetMaterial(10);
    }
    if (CtrlID == 7) { //Type  Change Event
        GetMaterial(8);
    }
    if (CtrlID == 8) { //Size  Change Event
        GetMaterial(9);
        GetMaterial(10);

    }
    if (CtrlID == 9) { //Colour  Change Event
        GetMaterial(10);

    }
}
function CheckedAllItems(Ctrl, CtrlDDL) {

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }

    $("#" + CtrlDDL).igCombo("closeDropDown");

    if (CtrlDDL == "Dv_Style") {
        var Style = GetSelectedItemfromDropDown("Dv_Style");
        BindMultiKeyNoApi('Dv_KeyNumber', Style, 1, 0, { width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: true });
        if (ChallanType == 1) {
            BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
        }
    }
    else if (CtrlDDL == "Dv_KeyNumber") {
        BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
    }
    if (CtrlDDL == "Dv_Reference") {
        GetMaterial(6);
    }
}
function GetSelectedValue(Dropdown) {

    var SelectedValue = '0';

    var items = $("#" + Dropdown).igCombo('selectedItems');

    if (items != null) {
        $.each(items, function (index) {
            if (Dropdown == "Dv_Buyer")
                SelectedValue = items[index].data.Id;
            else if (Dropdown == "Dv_Party")
                SelectedValue = items[index].data.DataId;
            else
                SelectedValue = items[index].data.DataId;
        });
    }

    // if ($("#" + Dropdown).hasClass('ui-igcombo-wrapper')) {
    // if ($("#" + Dropdown).igCombo('value').length > 0)
    //    SelectedValue = $("#" + Dropdown).igCombo('value');
    //  }
    return SelectedValue;
}
function GetSelectedItemfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "0";
    if (items != null) {
        $.each(items, function (index) {
            if (Dropdown == "Dv_Reference" || Dropdown == "Dv_Accessory" || Dropdown == "Dv_AccType" || Dropdown == "Dv_AccSize" || Dropdown == "Dv_Colour")
                checkedItems += items[index].data.DataId + ",";
            else
                checkedItems += items[index].data.DataID + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    if (checkedItems == "")
        checkedItems = "0";

    return checkedItems;
}

function BindGrid(BindType, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, AccIds, Typeids, Sizeids, colourids, Process) {

    var Compcode = $("#HCompcode").val();

    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();
    if (Mode == 0)
        ChallanNo = "";

    var IssueType = $('#HIssueType').val();
    var DaysRight = $("#HdaysRight").val();
    var AgainstItemHide = true;
    //if (IssueTo.toString().toUpperCase() == 'PROCESSOR') {
    //   AgainstItemHide = false;
    //}

    var ExtraCheck = ($('#ChkExtra').prop('checked') == true ? 1 : 0);
    var Username = $("#HUsername").val();
    var ChallanDt = $("#txtChallanDt").val();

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
            , Sizeids: Sizeids, colourids: colourids, Process: Process, Mode: Mode, ChallanNo: ChallanNo, DaysRight: DaysRight, IssueType: IssueType
            , ExtraCheck: ExtraCheck, Username: Username, ChallanDt: ChallanDt
        },
        colNames: ['Against Item', 'Key Number', 'StyleNo', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'UOM', 'Total Required', 'Already Issue'
            , 'Qty to be Issue', 'In Stock', 'Current Issue', 'Remarks', '', '','', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

            { name: 'AgainstItem', index: 'AgainstItem', align: 'left', width: 120, hidden: AgainstItemHide },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 67 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: 100 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 80 },
            { name: 'Size', index: 'Size', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 41 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 35 },
            { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 77 },//, formatter: 'number'
            { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 69 },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 70 },
            { name: 'GrnBalQty', index: 'GrnBalQty', align: 'right', width: 60 },
            { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 60, formatter: TxtCurrentIssue },
            { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarks },
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 30, formatter: ImgLotDetail },
            { name: 'AccID', index: 'AccID', align: 'right', width: 40, hidden: true },
            { name: 'TypeID', index: 'TypeID', align: 'right', width: 40, hidden: true },
            { name: 'SizeID', index: 'SizeID', align: 'right', width: 40, hidden: true },
            { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
            { name: 'Po_no', index: 'Po_no', align: 'right', width: 40, hidden: true },

            { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
            { name: 'Rate', index: 'Rate', align: 'right', width: 40, hidden: true },
            { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
            { name: 'Value', index: 'Value', align: 'right', width: 40, hidden: true },

            { name: 'CGSTRate', index: 'CGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'CGSTValue', index: 'CGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'SGSTRate', index: 'SGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'SGSTValue', index: 'SGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'IGSTRate', index: 'IGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'IGSTValue', index: 'IGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'DependGrn', index: 'DependGrn', align: 'right', width: 40, hidden: true },
            { name: 'CurrQty', index: 'CurrQty', align: 'right', width: 40, hidden: true },
            { name: 'Buyer', index: 'Buyer', align: 'right', width: 40, hidden: true },
            { name: 'PO_id', index: 'PO_id', align: 'right', width: 40, hidden: true },
            { name: 'PO_Acc_Issue_Id', index: 'PO_Acc_Issue_Id', align: 'right', width: 40, hidden: true },
            { name: 'UniqueName', index: 'UniqueName', align: 'right', width: 40, hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', align: 'right', width: 40, hidden: true },
        ],
        //pager: '#GrdIssueChallanpaging',
        height: 280,
        width: 1050,
        rowNum: 1000,
        //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            getTotalValue();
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
function BindDetailGrid(BindType, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, AccIds, Typeids, Sizeids, colourids, Process) {

    var Compcode = $("#HCompcode").val();
    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();
    if (Mode == 0)
        ChallanNo = "";

    var DaysRight = $("#HdaysRight").val();

    var AgainstItemHide = true;
    if (IssueTo.toString().toUpperCase() == 'PROCESSOR') {
        AgainstItemHide = false;
    }

    var IssueType = $('#HIssueType').val();
    var ExtraCheck = ($('#ChkExtra').prop('checked') == true ? 1 : 0);
    var Username = $("#HUsername").val();
    var ChallanDt = $("#txtChallanDt").val();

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
            , Sizeids: Sizeids, colourids: colourids, Process: Process, Mode: Mode, ChallanNo: ChallanNo, DaysRight: DaysRight, IssueType: IssueType
            , ExtraCheck: ExtraCheck, Username: Username, ChallanDt: ChallanDt
        },
        colNames: ['Against Item', 'Key Number', 'Edp_Number', 'StyleNo', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'UOM', 'Total Required', 'Already Issue'
            , 'Qty to be Issue', 'In stock', 'Current Issue', 'Remarks', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'AgainstItem', index: 'AgainstItem', align: 'left', width: 67, hidden: AgainstItemHide },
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
            { name: 'GrnBalQty', index: 'GrnBalQty', align: 'right', width: 60, formatter: 'number' },
            { name: 'CurrentIssue', index: 'CurrentIssue', align: 'center', width: 50, formatter: TxtCurrentIssueDet },
            { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarksDet },
            { name: 'AccID', index: 'AccID', align: 'right', width: 40, hidden: true },
            { name: 'TypeID', index: 'TypeID', align: 'right', width: 40, hidden: true },
            { name: 'SizeID', index: 'SizeID', align: 'right', width: 40, hidden: true },
            { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },
            { name: 'Po_no', index: 'Po_no', align: 'right', width: 40, hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },

            { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
            { name: 'Rate', index: 'Rate', align: 'right', width: 40, hidden: true },
            { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
            { name: 'Value', index: 'Value', align: 'right', width: 40, hidden: true },

            { name: 'CGSTRate', index: 'CGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'CGSTValue', index: 'CGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'SGSTRate', index: 'SGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'SGSTValue', index: 'SGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'IGSTRate', index: 'IGSTRate', align: 'right', width: 40, hidden: true },
            { name: 'IGSTValue', index: 'IGSTValue', align: 'right', width: 40, hidden: true },
            { name: 'IssueID', index: 'IssueID', align: 'right', width: 40, hidden: true },
            { name: 'CurrQty', index: 'CurrQty', align: 'right', width: 40, hidden: true },
            { name: 'Buyer', index: 'Buyer', align: 'right', width: 40, hidden: true },
            { name: 'PO_id', index: 'PO_id', align: 'right', width: 40, hidden: true },
            { name: 'PO_Acc_Issue_Id', index: 'PO_Acc_Issue_Id', align: 'right', width: 40, hidden: true },
            { name: 'UniqueName', index: 'UniqueName', align: 'right', width: 40, hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', align: 'right', width: 40, hidden: true },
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
        StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="0" class="TextBoxGrid" ' + title + ' onkeyup="KeyupSummarytoDetail(this.value,' + options.rowId + ',event)"  onBlur="SplitSummarytoDetail(this.value,' + options.rowId + ',event)"  onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();" style="width:65%">';
    else
        StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="' + rowObject.CurrQty + '" class="TextBoxGrid"  ' + title + ' onkeyup="KeyupSummarytoDetail(this.value,' + options.rowId + ',event)"  onBlur="SplitSummarytoDetail(this.value,' + options.rowId + ',event)"  onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();" style="width:65%">';
    //hidden="hidden"
    StrCtrl += '&nbsp;&nbsp;<img src="../../../../images/Row_Add.png"  id="ImgStock' + options.rowId + '" onclick="OpenStock(' + options.rowId + ',1)" style="width:10px;height:10px;"   title="Stock Detail" />';
    return StrCtrl;
}
function btnGSTDetail(cellvalue, options, rowObject) {
    return '<a href=javascript:void(0); onclick="OpenGSTPopUp(' + options.rowId + ');"  >Detail</a>';
}
function OpenGSTPopUp(RowID) {

    $("#DvRate").data('CurrRowId', RowID);

    $("#txtHSNCode").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'HSNCode'));
    $("#txtItemRate").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'Rate'));
    $("#ddlGSTPer").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'GSTPer')).find("option:selected");
    $("#txtValue").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'Value'));
    $("#txtCGSTRate").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'CGSTRate'));
    $("#txtCGSTValue").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'CGSTValue'));
    $("#txtSGSTRate").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'SGSTRate'));
    $("#txtSGSTValue").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'SGSTValue'));
    $("#txtIGSTRate").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'IGSTRate'));
    $("#txtIGSTValue").val($('#GrdIssueChallan').jqGrid('getCell', RowID, 'IGSTValue'));
    $("#HCurrentValue").val($("#TxtCurrentIssue" + RowID).val());
    //var page = "";
    //page = "/ExportOrder/Entry/GRN/GRN_AgainstPO/ItemDetail.html";

    $("#DvRate").dialog({
        autoOpen: false,
        modal: true,
        show: 'blind',
        hide: 'blind',
        height: 420,
        width: 250,
        title: "GST Detail...",
        beforeClose: function () {

            CalculateValue(0, 0);

            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'HSNCode', $("#txtHSNCode").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'Rate', $("#txtItemRate").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'GSTPer', $("#ddlGSTPer").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'Value', $("#txtValue").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'CGSTRate', $("#txtCGSTRate").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'CGSTValue', $("#txtCGSTValue").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'SGSTRate', $("#txtSGSTRate").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'SGSTValue', $("#txtSGSTValue").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'IGSTRate', $("#txtIGSTRate").val());
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'IGSTValue', $("#txtIGSTValue").val());

            ChangeRemark(1, RowID);
            getTotalValue();
            ReplicateTCS(RowID);
        },
        buttons: {
            "Ok": function () {
                $('#DvRate').dialog("close");

            }
        }, position: ['center', 'center']
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "14px").css("font-family", "Calibri");

    $("#DvRate").dialog('open');
    CalculateValue(0, 0);

    // $("#BreakupIframe").contents().find("#txtCGSTRate").val("0");
}
function CalculateValue(RowID, mode) {


    if (mode == 0) {
        var TxtCurrentIssue = $("#HCurrentValue").val();

        var GSTPer = $("#ddlGSTPer").find("option:selected").val();
        var ItemRate = ($("#txtItemRate").val().trim() == '' ? '0' : $("#txtItemRate").val());
        var Value = parseFloat(TxtCurrentIssue) * parseFloat(ItemRate);
        var HGstType = $("#HGstType").val();

        $("#txtValue").val(Value.toFixed(3));

        if (HGstType == 'C') {
            $("#txtCGSTRate").val(GSTPer / 2);
            $("#txtSGSTRate").val(GSTPer / 2);

            var CGSTVAL = Value * (GSTPer / 2) / 100;
            $("#txtCGSTValue").val(CGSTVAL);
            $("#txtSGSTValue").val(CGSTVAL);
            $("#txtIGSTValue").val(0);
        }
        else {
            $("#txtCGSTValue").val(0);
            $("#txtSGSTValue").val(0);
            $("#txtIGSTRate").val(GSTPer / 2);
            var IGSTVAL = Value * GSTPer / 100;
            $("#txtIGSTValue").val(IGSTVAL.toFixed(3));
        }
    }
    else {
        var TxtCurrentIssue = ($("#TxtCurrentIssue" + RowID).val().trim() == '' ? '0' : $("#TxtCurrentIssue" + RowID).val());
        var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', RowID, 'GSTPer');
        var ItemRate = $('#GrdIssueChallan').jqGrid('getCell', RowID, 'Rate');
        var Value = parseFloat(TxtCurrentIssue) * parseFloat(ItemRate);
        var HGstType = $("#HGstType").val();

        $('#GrdIssueChallan').jqGrid('setCell', RowID, 'Value', Value.toFixed(3));

        if (HGstType == 'C') {
            GSTPer = GSTPer / 2;
            var CGSTVAL = Value * (GSTPer) / 100;

            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'CGSTValue', CGSTVAL.toFixed(3));
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'SGSTValue', CGSTVAL.toFixed(3));
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'IGSTValue', 0);
        }
        else {
            var IGSTVAL = Value * GSTPer / 100;
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'IGSTValue', IGSTVAL.toFixed(3));
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'CGSTValue', 0);
            $('#GrdIssueChallan').jqGrid('setCell', RowID, 'SGSTValue', 0);
        }

    }
}
function TxtRemarks(cellvalue, options, rowObject) {

    var Mode = $("#HMode").val();
    if (Mode == 0)
        return '<textarea cols="10" rows="1"  class="TextBox" id="TxtRemarks' + options.rowId + '"  style="width:100%"  onkeyup="ChangeRemark(1,' + options.rowId + ')"> </textarea>';
    else
        return '<textarea cols="10" rows="1" class="TextBox" id="TxtRemarks' + options.rowId + '" value="' + rowObject.Remark + '"   style="width:100%"  onkeyup="ChangeRemark(1,' + options.rowId + ')"> ' + rowObject.Remark + ' </textarea>';

    //if (Mode == 0)
    //    return '<input type="text" class="TextBox" id="TxtRemarks' + options.rowId + '"  style="width:90%"  onkeyup="ChangeRemark(1,' + options.rowId + ')">';
    //else
    //    return '<input type="text" class="TextBox" id="TxtRemarks' + options.rowId + '" value="' + rowObject.Remark + '"   style="width:90%"  onkeyup="ChangeRemark(1,' + options.rowId + ')">';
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
        return '<textarea cols="10" rows="1"  class="TextBox" id="TxtRemarksDet' + options.rowId + '"  style="width:90%"  onkeyup="ChangeRemark(1,' + options.rowId + ')"> </textarea>';
    else
        return '<textarea cols="10" rows="1" class="TextBox" id="TxtRemarksDet' + options.rowId + '" value="' + rowObject.Remark + '"   style="width:90%"  onkeyup="ChangeRemark(1,' + options.rowId + ')"> ' + rowObject.Remark + ' </textarea>';


    //var Mode = $("#HMode").val();
    //if (Mode == 0)
    //    return '<input type="text" id="TxtRemarksDet' + options.rowId + '"  style="width:120px;">';
    //else
    //    return '<input type="text" id="TxtRemarksDet' + options.rowId + '" value="' + rowObject.Remark + '"   style="width:120px;" >';


}
function OpenStock(Rowno, Type) {
    ROwHighLighted(Rowno);

    var QtyTobeissue = $('#GrdIssueChallan').jqGrid('getCell', Rowno, 'BalQty');
    var CurrQty = $("#TxtCurrentIssue" + Rowno).val();

    var GrnBalQty = $('#GrdIssueChallan').jqGrid('getCell', Rowno, 'GrnBalQty');
    var DependGrn = $('#GrdIssueChallan').jqGrid('getCell', Rowno, 'DependGrn');


    //if (CurrQty == 0)
    //    return;
    if (DependGrn == 'Y') {
        if (parseFloat(CurrQty) > parseFloat(GrnBalQty)) {
            alert('Current Qty can`t be greater than Stock Qty !');
            $("#TxtCurrentIssue" + Rowno).val(0);
            $("#TxtCurrentIssue" + Rowno).focus();
            return;
        }

    }
    else if (parseFloat(CurrQty) > parseFloat(QtyTobeissue)) {
        alert('Current Qty can`t be greater than Qty to Be Issue !');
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
    var ProdSTOCK = $("#HProdSTOCK").val();
    var Import = $("#DDLPurchaseType").igCombo('value');
    var CurrQty = $("#TxtCurrentIssue" + RowNo).val();
    var ChallanDt = $("#txtChallanDt").val();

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
                , TRANSFERSTOCK: JSON.stringify(TRANSFERSTOCK), ProdSTOCK: JSON.stringify(ProdSTOCK)
                , Import: JSON.stringify(Import), ChallanDt: JSON.stringify(ChallanDt)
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
    var UniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');

    // var UniqueName = Key_Number + '' + StyleName + '' + AccName + '' + TYPEName + '' + SizeName + '' + ColourName + '' + UOM + '' + Process;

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

    if ($(myfield).val().indexOf('.') > -1 && character == '.')
        return false;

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
function Save() {

    var Gridmaindata = GetMainValue();
    var GridSummarydata = GetSummaryValue();
    var CheckPartyStatus = "";
    var Party = GetSelectedValue("Dv_Party");

    if (Party.includes("cutting")) {
        CheckPartyStatus = "Yes";
    }


    var Status = $("#DDLStatus").igCombo('text');
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var DIssueTo = $("#DDLIssueTo").igCombo('text');

    if (checkAllMinusEntry > 0) {
        alert('Qty can`t less than zero,Please contact to administrator !');
        return false;
    }


    //var Status = $("#DDLStatus").find("Option:selected").text();
    // var PurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
    //  var DIssueTo = $("#DDLIssueTo").find("Option:selected").text();

    var Buyer = GetSelectedValue("Dv_Buyer");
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

    // var taxJob = $("#ddltaxJob").find("Option:selected").val();

    var taxJob = $("#ddltaxJob").igCombo('value');
    var ChallanType = $("#ddlChallanType").find("Option:selected").val();
    var EwayBillNo = $("#txtEwayBillNo").val();
    var IssueType = $('#HIssueType').val();
    var TCSPer = $("#TxtTCSPer").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Gridmaindata:" + JSON.stringify(Gridmaindata) + ",GridSummarydata:" + JSON.stringify(GridSummarydata) + ",Party:" + JSON.stringify(Party) + ",Ch_WiseRemarks:" + JSON.stringify(Ch_WiseRemarks) +
            ",ChallanNo:" + JSON.stringify(ChallanNo) + ",Challandate:" + JSON.stringify(Challandate) +
            ",Status:" + JSON.stringify(Status) + ",PurchaseType:" + JSON.stringify(PurchaseType) + ",DIssueTo:" + JSON.stringify(DIssueTo) + ",Buyer:" + JSON.stringify(Buyer) +
            ",Compcode:" + JSON.stringify(Compcode) + ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) + ",Mode:" + JSON.stringify(Mode) + ",Type:" + JSON.stringify(Type) +
            ",taxJob:" + JSON.stringify(taxJob) + ",ChallanType:" + JSON.stringify(ChallanType) + ",EwayBillNo:" + JSON.stringify(EwayBillNo) + ",IssueType:" + JSON.stringify(IssueType) + ",TCSPer:" + JSON.stringify(TCSPer) + ", CheckPartyStatus:" + JSON.stringify(CheckPartyStatus) +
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
                if (parseInt(ArrChallanwithRet[0]) == 55555) {
                    if (Mode == 1) {
                        alert("Record Deleted Sucessfully !");
                        $('#btnADD').trigger('click');
                    }
                    else {
                        alert("Something Wrong ,Please try later. !");
                    }
                    return;
                }
                else {
                    alert("Record saved Sucessfully ! ( " + ArrChallanwithRet[1] + " )");

                    if ($("#LblChallanNo").text() != 'ArrChallanwithRet[1]')
                        $("#LblChallanNo").text(ArrChallanwithRet[1]);


                    $('#TxtPrintCHNo').val(ArrChallanwithRet[1]);
                    $('#TxtTOPrintCHNo').val(ArrChallanwithRet[1]);
                    $("#DvReportDialog").dialog('open');
                }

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
        var UniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
        var TCS_Value = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TCS_Value');


        var ShowItem = "Stock Available in item - " + AccName + "  " + TYPEName + " " + SizeName + " " + ColourName + " in Style " + StyleName + "(" + Key_Number + ") is :=";
        var CurrQty = parseFloat($('#TxtCurrentIssueDet' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrentIssueDet' + CurrRow).val());

        if (CurrQty < 0)
            checkAllMinusEntry += 1;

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

                , "HSNCode": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'HSNCode')
                , "Rate": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Rate')
                , "GSTPer": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'GSTPer')
                , "Value": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Value')
                , "CGSTRate": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'CGSTRate')
                , "CGSTValue": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'CGSTValue')
                , "SGSTRate": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'SGSTRate')
                , "SGSTValue": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'SGSTValue')
                , "IGSTRate": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'IGSTRate')
                , "IGSTValue": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'IGSTValue')
                , "IssueID": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'IssueID')
                , "Buyer": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Buyer')
                , "PO_id": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'PO_id')
                , "PO_Acc_Issue_Id": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'PO_Acc_Issue_Id')
                , "TCS_Value": TCS_Value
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
        var UniqueName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueName');
        var TCS_Value = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TCS_Value');

        //  var UniqueName = Key_Number + '' + StyleName + '' + AccName + '' + TYPEName + '' + SizeName + '' + ColourName + '' + UOM + '' + Process;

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
                , "TCS_Value": TCS_Value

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
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Party = $("#DDLParty").find('option:selected').val();
    //  var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Buyer = GetSelectedValue("Dv_Buyer");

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
function getTotalValue() {
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var Qty = 0, Value = 0;
    for (var j = 0; j < idSummary.length; j++) {
        var RowNo = idSummary[j];
        CalculateValue(RowNo, 1);

        Qty += ConvertFloat($('#TxtCurrentIssue' + RowNo).val(), 0);
        Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Value'), 0);
        Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'CGSTValue'), 0);
        Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SGSTValue'), 0);
        Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'IGSTValue'), 0);
    }
    $("#lblChallanQty").text(Qty.toFixed(3));
    $("#lblChallanValue").text(Value.toFixed(3));
}
function ReplicateTCS(SRowNo) {
    var TCSPer = parseFloat($('#TxtTCSPer').val().trim() == '' ? '0' : $('#TxtTCSPer').val());
    var Value = 0;
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();

    if (SRowNo != 0) {
        Value = ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'Value'), 0);
        Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'CGSTValue'), 0);
        Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'SGSTValue'), 0);
        Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'IGSTValue'), 0);
        var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);

        $('#GrdIssueChallan').jqGrid('setCell', SRowNo, 'TCS_Value', RowTCSPEr);
        ReplicateTCSDetailGrid(SRowNo);

    }
    else {
        for (var j = 0; j < idSummary.length; j++) {
            SRow = idSummary[j];

            var Qty = ConvertFloat($('#TxtCurrentIssue' + SRow).val(), 0);
            Value = 0;

            if (Qty != 0) {

                Value = ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRow, 'Value'), 0);
                Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRow, 'CGSTValue'), 0);
                Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRow, 'SGSTValue'), 0);
                Value += ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRow, 'IGSTValue'), 0);
                var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);

                $('#GrdIssueChallan').jqGrid('setCell', SRow, 'TCS_Value', RowTCSPEr);

                ReplicateTCSDetailGrid(SRow);
            }

        }
    }

    var ChallanTCSPEr = 0;

    for (var j = 0; j < idSummary.length; j++) {
        var RowNo = idSummary[j];
        var TCS_Value = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TCS_Value'));
        ChallanTCSPEr += TCS_Value;

    }

    $('#TxtTotalTCS').val(ChallanTCSPEr.toFixed(3));


}
function ReplicateTCSDetailGrid(SRowNo) {

    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();

    var RowTCSPEr = $('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'TCS_Value');;
    var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'UniqueName');


    for (var i = 0; i < idDetail.length; i++) {
        var CurrRow = idDetail[i];
        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
        if (SUniqueName == DUniqueName) {
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'TCS_Value', RowTCSPEr);
        }
    }
}

function ConvertFloat(Value, Dec) {
    if (Value == "" || Value == "NaN")
        return 0;
    else
        return parseFloat(Value);
}

function KeyupSummarytoDetail(CurrQty, RowNo, e) {

    ROwHighLighted(RowNo);
    if (e.keyCode == 13) {
        OpenGSTPopUp(RowNo);
    }

    if (parseFloat(CurrQty) > 0) {
        $("#ImgStock" + RowNo).removeAttr('hidden');
        $("#TxtCurrentIssue" + RowNo).css('width', '65%');
    }
    //  else {
    // $("#ImgStock" + RowNo).attr("hidden", "true");
    //  $("#TxtCurrentIssue" + RowNo).css('width', '100%');
    // }
}

function SplitSummarytoDetail(CurrQty, RowNo, e) {

    var HoldCurrQty = CurrQty;
    var DELPER = $("#HDELPER").val();
    var Mode = $("#HMode").val();
    //if (Mode == 1) {
    //    if (DELPER == 0) {
    //        if (parseFloat(CurrQty) == 0) {
    //            var BalQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty');

    //            alert('You are not authorised to Delete Challan Items...');
    //            $("#TxtCurrentIssue" + RowNo).val(BalQty);
    //            $("#TxtCurrentIssue" + RowNo).focus();

    //            $("#ImgStock" + RowNo).attr("hidden", "true");
    //            $("#TxtCurrentIssue" + RowNo).css('width', '100%');


    //        }
    //    }
    //}

    ROwHighLighted(RowNo);
    if (e.keyCode == 13) {
        OpenGSTPopUp(RowNo);
    }

    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();

    if (parseFloat(CurrQty) > 0) {
        $("#ImgStock" + RowNo).removeAttr('hidden');
        $("#TxtCurrentIssue" + RowNo).css('width', '65%');
    }
    //else {
    //    $("#ImgStock" + RowNo).attr("hidden", "true");
    //    $("#TxtCurrentIssue" + RowNo).css('width', '100%');
    //}

    var QtyTobeissue = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty'));
    var GrnBalQty = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GrnBalQty'));
    var DependGrn = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'DependGrn');

    var CurrQty = parseFloat($("#TxtCurrentIssue" + RowNo).val() == "" ? "0" : $("#TxtCurrentIssue" + RowNo).val());
    var ExtraQty = 0;
    if (QtyTobeissue > 0) {
        if (CurrQty < QtyTobeissue)
            ExtraQty = CurrQty - QtyTobeissue;
        else
            ExtraQty = 0;
    }

    // Fabric Can not Be Extra On Qty Be Issue discussed By Pawan Sir

    if (DependGrn == 'Y') {
        if (parseFloat(CurrQty) > parseFloat(GrnBalQty)) {
            alert('Current Qty can`t be greater than Stock Qty !');
            $("#TxtCurrentIssue" + RowNo).val(0);
            $("#TxtCurrentIssue" + RowNo).focus();

            // $("#ImgStock" + RowNo).attr("hidden", "true");
            // $("#TxtCurrentIssue" + RowNo).css('width', '100%');

            CurrQty = 0;
            ExtraQty = 0;
        }

    }
    else {
        if (parseFloat(CurrQty) > parseFloat(GrnBalQty)) {
            alert('Current Qty can`t be greater than Stock Qty !');
            $("#TxtCurrentIssue" + RowNo).val(0);
            $("#TxtCurrentIssue" + RowNo).focus();

            //  $("#ImgStock" + RowNo).attr("hidden", "true");
            //  $("#TxtCurrentIssue" + RowNo).css('width', '100%');
            CurrQty = 0;
            ExtraQty = 0;
        }

        if (parseFloat(CurrQty) > parseFloat(QtyTobeissue)) {
            alert('Current Qty can`t be greater than Qty to Be Issue !');
            $("#TxtCurrentIssue" + RowNo).val(0);
            $("#TxtCurrentIssue" + RowNo).focus();

            //  $("#ImgStock" + RowNo).attr("hidden", "true");
            //  $("#TxtCurrentIssue" + RowNo).css('width', '100%');
            CurrQty = 0;
            ExtraQty = 0;
        }
    }


    getTotalValue();
    ReplicateTCS(RowNo);

    var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');

    var TotalIssuedQty = 0;
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];

        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');


        if (SUniqueName == DUniqueName) {

            var QtytobeissueDet = parseFloat($('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'BalQty'));
            if (QtytobeissueDet <= 0)
                QtytobeissueDet = 0;

            if (ExtraQty > 0) {
                var PropData = (QtytobeissueDet / CurrQty) * ExtraQty;
                var TotalBalQty = 0;
                if (CurrQty <= QtytobeissueDet) {
                    TotalBalQty = CurrQty;
                    CurrQty = 0;
                }
                else {
                    TotalBalQty = parseFloat(PropData + QtytobeissueDet).toFixed(3);

                }

                TotalIssuedQty += parseFloat(TotalBalQty);
                $('#TxtCurrentIssueDet' + CurrRow).val(TotalBalQty);
            }
            else {
                var GrnBalQty = parseFloat($('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'GrnBalQty'));
                var QtytobeissueDet = parseFloat($('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'BalQty'));
                if (QtytobeissueDet <= 0)
                    QtytobeissueDet = GrnBalQty;

                if (QtytobeissueDet >= CurrQty) {
                    TotalIssuedQty += parseFloat(CurrQty);
                    $('#TxtCurrentIssueDet' + CurrRow).val(CurrQty.toFixed(3));
                    CurrQty = 0;
                }
                else {
                    TotalIssuedQty += parseFloat(QtytobeissueDet);
                    $('#TxtCurrentIssueDet' + CurrRow).val(QtytobeissueDet.toFixed(3));

                    CurrQty = CurrQty - QtytobeissueDet;
                }
            }

        }
    }

    var RemainingBal = HoldCurrQty - parseFloat(TotalIssuedQty);

    for (var j = (idDetail.length - 1); j >= 0; j--) {

        var CurrRow = idDetail[j];
        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
        if (SUniqueName == DUniqueName) {

            if (RemainingBal > 0 && TotalIssuedQty > 0) {
                var LastQty = parseFloat($('#TxtCurrentIssueDet' + (CurrRow)).val());
                LastQty = (LastQty + RemainingBal).toFixed(3);
                $('#TxtCurrentIssueDet' + (CurrRow)).val(LastQty);
                RemainingBal = 0;
                break;
            }

        }
    }
}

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
    var SAgainstItem = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'AgainstItem');

    var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'HSNCode');
    var Rate = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Rate');
    var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer');
    var Value = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Value');
    var CGSTRate = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'CGSTRate');
    var CGSTValue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'CGSTValue');
    var SGSTRate = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SGSTRate');
    var SGSTValue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SGSTValue');
    var IGSTRate = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'IGSTRate');
    var IGSTValue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'IGSTValue');
    var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');

    // var SUniqueName = SKey_Number + '' + SStyleName + '' + SAccName + '' + STYPEName + '' + SSizeName + '' + SColourName + '' + SUOM + '' + SProcess;

    var SRemark = $("#TxtRemarks" + RowNo).val();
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
        var DAgainstItem = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'AgainstItem');
        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');

        //  var DUniqueName = DKey_Number + '' + DStyleName + '' + DAccName + '' + DTYPEName + '' + DSizeName + '' + DColourName + '' + DUOM + '' + DProcess;

        if (SUniqueName == DUniqueName) {

            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'HSNCode', HSNCode);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'Rate', Rate);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'GSTPer', GSTPer);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'Value', Value);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'CGSTRate', CGSTRate);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'CGSTValue', CGSTValue);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'SGSTRate', SGSTRate);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'SGSTValue', SGSTValue);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'IGSTRate', IGSTRate);
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'IGSTValue', IGSTValue);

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
function BindEditGrid() {

    var Party = "";
    var Buyer = "";

    var Compcode = $("#HCompcode").val();
    var DaysRight = $("#HdaysRight").val();

    var FabricTypeEdit = $("#DDLFabricTypeEdit").igCombo("text");
    var PurchaseTypeEdit = $("#DDLPurchaseTypeEdit").igCombo("value");
    var PurchaseStatusEdit = $("#DDLPurchaseStatusEdit").igCombo("text");

    //var FabricTypeEdit = $('#DDLFabricTypeEdit').find('option:selected').text();
    // var PurchaseTypeEdit = $('#DDLPurchaseTypeEdit').find('option:selected').val();
    // var PurchaseStatusEdit = $('#DDLPurchaseStatusEdit').find('option:selected').text();


    var ChallanNo = $("#txtChallanNo").val();
    var SearchChallanStyle = $("#TxtSearchChallanStyle").val();

    // var ChallanType = $("#DDLIssueTo").find("option:selected").text();
    var ChallanType = $("#DDLIssueTo").igCombo("text");

    $('#GrdOpenGrid').jqGrid('GridUnload');
    $("#GrdOpenGrid").jqGrid({
        url: URL + "/BindOpenGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, ChallanNo: ChallanNo, DaysRight: DaysRight, Party: Party, Buyer: Buyer,
            Style: SearchChallanStyle, FabricTypeEdit: FabricTypeEdit, PurchaseTypeEdit: PurchaseTypeEdit,
            PurchaseStatusEdit: PurchaseStatusEdit, ChallanType: ChallanType
        },
        colNames: ['', 'Challan No', 'Challan dt', 'Party', 'Buyer', 'Style No', 'Key Number', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'ChkChallan', index: 'ChkChallan', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, sortable: false, formatter: ChallanCheckBox },
            { name: 'ChallanNo', index: 'ChallanNo', align: 'left', width: 100 },
            { name: 'Challandt', index: 'Challandt', align: 'left', width: 60 },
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
            { name: 'GST_BillNo', index: 'GST_BillNo', align: 'left', width: 80, hidden: true },
            { name: 'Recvd_Qty', index: 'Recvd_Qty', align: 'left', width: 80, hidden: true },
            { name: 'RefNo', index: 'RefNo', align: 'left', width: 80, hidden: true },
            { name: 'Req_TaxInvoice', index: 'Req_TaxInvoice', align: 'left', hidden: true },
            { name: 'IRN', index: 'IRN', align: 'left', hidden: true },
            { name: 'TCS_PER', index: 'TCS_PER', align: 'left', hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', align: 'left', hidden: true },
            { name: 'Tax_Invoice_No', index: 'Tax_Invoice_No', align: 'left', width: 80, hidden: true },


        ],

        height: 300,
        width: 965,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

        },
        onSelectRow: function (ids, e) {
            $('#ChkChallan' + ids).prop('checked', true);
        },
        ondblClickRow: function (ids, e) {
            $("#BtnShow").trigger('click');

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
    var d = $.Deferred(function (d) {

        var Process = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Process');
        var status = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'status');
        var Jobber = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Jobber');
        var Import = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'import');
        var Vendor = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Vendor');
        var BuyerId = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'BuyerId');
        var StyleId = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'StyleId');
        var STYLENO = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'STYLENO');
        var key_number = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'key_number');
        var Po_no = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Po_no');
        var ChallanNo = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'ChallanNo');
        var Challandt = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Challandt');
        var Remarks = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Remarks');
        var GST_BillNo = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'GST_BillNo');
        var IRN = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'IRN');
        var TCS_PER = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'TCS_PER');
        var Tax_Invoice_No = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Tax_Invoice_No');


        if (IRN != '') {
            alert('IRN No. Entered so you can not edit !');
            $('#btnSave').hide();
        }

        if (GST_BillNo != '') {
            alert('eWay Bill Entered so you can not edit !');
            $('#btnSave').hide();
        }

        if (Tax_Invoice_No != '') {
            alert('Tax invoice already Generated,so you can not edit !');
            $('#btnSave').hide();
        }


        $("#TxtTCSPer").val(TCS_PER);

        $("#txtEwayBillNo").val(GST_BillNo);
        var EwayBillGen = $('#HEwayBillGen').val();
        if (EwayBillGen == 1) {

            if (GST_BillNo == "") {
                $('#btnEwayBill').show();
            }
        }
        GetPartyType(1, Vendor);


        $("#Dv_Buyer").igCombo('value', BuyerId);

        BindApiMultiStyle("Dv_Style", '', BuyerId, 1, 0, { width: 150, height: 28, SelectedValue: StyleId, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: true });

        BindMultiKeyNoApi('Dv_KeyNumber', StyleId, 1, 0, { width: 150, height: 28, dropDownHeight: 500, SelectedValue: key_number, placeHolder: "Select KeyNumber", checkboxes: true });

        BindCommondDropDown('Dv_Reference', 4, 0, ChallanNo, 5);

        $("#LblChallanNo").text(ChallanNo);
        $("#TxtRemarks").val(Remarks);
        Challandt = Challandt.replace(' ', '-').replace(' ', '-');
        $("#txtChallanDt").val(Challandt);


        if ($("#cb1").prop('checked') == true) {
            $("#cb1").prop('checked', false);
            $("#cb2").prop('checked', true);
            $("#cb2").attr('disabled', false);
        }
        else {
            $("#cb1").prop('checked', true);
            $("#cb2").prop('disabled', false);
        }
        //setTimeout(function () {
        //    $("#Dv_Party").igCombo('value', Vendor);
        //}, 2000);

        $("#EntryArea").slideDown();
        return d.promise();
    });
}
function AfterResolve(Key_Number, Style, STYLENO, ReferenceNo, RefNo, RowNo) {
    setTimeout(function () {
        var Vendor = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Vendor');

        var Type = $("#DDLType").find('option:selected').text();
        //  var PurStatus = $("#DDLStatus").find('option:selected').text();    
        var PurStatus = $("#DDLStatus").igCombo("text");
        //var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

        var PurchaseType = $("#DDLPurchaseType").igCombo('value');
        var IssueTo = $("#DDLIssueTo").find('option:selected').text();
        var Party = GetSelectedValue("Dv_Party");
        var Buyer = GetSelectedValue("Dv_Buyer");


        //var Style = GetSelectedItemfromDropDown("Dv_Style");
        //var Key_Number = GetSelectedItemfromDropDown("Dv_KeyNumber");
        //var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");

        var AccIds = GetSelectedValue("Dv_Accessory");
        var Typeids = GetSelectedValue("Dv_AccType");
        var Sizeids = GetSelectedValue("Dv_AccSize");
        var colourids = GetSelectedValue("Dv_Colour");
        var Process = GetSelectedValue("Dv_Process");



        BindDetailGrid(11, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, AccIds, Typeids, Sizeids, colourids, Process);
        BindGrid(5, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, AccIds, Typeids, Sizeids, colourids, Process);
        setTimeout(function () {
            $("#Dv_Party").igCombo('value', Vendor);
        }, 3000);

        $("#Dv_Reference").igCombo("text", RefNo);

        $("#Dv_KeyNumber").igCombo("text", Key_Number);
        $("#Dv_Style").igCombo("text", STYLENO);

    }, 1000);
}

function DisableEditMode(Type) {

    $("#txtChallanDt").prop('disabled', Type);
    //  $("#Dv_Party").igCombo({ disabled: Type });
    $("#Dv_Buyer").igCombo({ disabled: Type });
    //$("#Dv_Style").igCombo({ disabled: Type });
    //    $("#Dv_KeyNumber").igCombo({ disabled: Type });
    $("#Dv_Reference").igCombo({ disabled: Type });
    $("#Dv_Accessory").igCombo({ disabled: Type });
    $("#Dv_AccType").igCombo({ disabled: Type });
    $("#Dv_AccSize").igCombo({ disabled: Type });
    $("#Dv_Colour").igCombo({ disabled: Type });
    $("#Dv_Process").igCombo({ disabled: Type });
    $("#ddlChallanType").igCombo({ disabled: Type });
    $("#ddltaxJob").igCombo({ disabled: Type });
    $("#DDLPurchaseType").igCombo({ disabled: Type });
    // $("#txtEwayBillNo").prop('disabled', Type);  
    $('#TxtTCSPer').prop('disabled', Type);
    $('#TxtTotalTCS').prop('disabled', Type);


    ResetControl();
}
function validateSave() {
    var DELPER = $("#HDELPER").val();
    var Mode = $("#HMode").val();

    var Buyer = GetSelectedValue("Dv_Buyer");
    var StyleId = GetSelectedValue("Dv_Style");
    var KeyNo = GetSelectedValue("Dv_KeyNumber");
    //var KeyNo = $("#txtKeyNumber").val();
    //var StyleNO = $("#txtStyleNO").val();
    var PType = $("#HPartyType").val();
    var PTypeCompnywise = $('#HPartycompwise').val();

    var RefNo = GetSelectedValue("Dv_Reference");

    var Challano = $("#LblChallanNo").text();
    var Ch_date = $("#txtChallanDt").val();
    var ChallanValue = $("#lblChallanValue").text();
    // var TaxJob = $('#ddltaxJob').igCombo('value');

    //if (PType != "INTERNAL") {
    //    if (TaxJob == "") {
    //        alert('Please select Challan type !');
    //        return false;
    //    }
    //}

    if (Challano == '' || Challano == 'XXXXXXXXX') {
        alert('Challan No Not found !');
        return false;
    }

    if (Ch_date == '') {
        alert('Please Select Challan Date  !');
        return false;
    }
    //if (Buyer == 0) {
    //    alert('Please Select Buyer !');
    //    return false;
    //}

    //if (StyleId == '' || StyleNO == '') {
    //    alert('Please Select Style !');
    //    return false;
    //}

    //if (KeyNo == '') {
    //    alert('Please Select Key Number !');
    //    return false;
    //}

    if (RefNo == '') {
        alert('Please Select Reference No !');
        return false;
    }

    var HSNMsg = 0;

    var idDetail = jQuery("#GrdIssueChallan").getDataIDs();
    var CheckGrid = 0;
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];

        var CurrQty = $('#TxtCurrentIssue' + CurrRow).val();

        if (parseFloat(CurrQty).toFixed(3) > 0) {
            CheckGrid += 1;
            var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
            var StyleNo = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleNo');
            var ACCESSORY = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ACCESSORY');
            var TYPE = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TYPE');
            var Size = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Size');
            var Colour = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour');

            var Material = Key_Number + ' ' + StyleNo + ' ' + ACCESSORY + ' ' + TYPE + ' ' + Size + ' ' + Colour;

            var Rate = ($('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Rate').trim() == '' ? 0 : $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Rate'));
            var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');


            if (HSNCode == '') {
                alert('Please enter HSN CODE against item  ( ' + Material + ' )  to save !');
                ROwHighLighted(CurrRow);
                OpenGSTPopUp(CurrRow);
                $('#txtHSNCode').focus().select();
                return false;
            }

            var mvRet;
            if (HSNCode.trim() != '') {
                mvRet = GetHSN_CODE(HSNCode);
                if (mvRet == "0") {
                    alert('HSN Code not macthing with Master, please contact with Accounts.');
                    OpenGSTPopUp(CurrRow);
                    $('#txtHSNCode').focus().select();
                    return false;
                }
            }

            if (PType != "INTERNAL" || (PType == "INTERNAL" && PTypeCompnywise == 1)) {
                if (parseFloat(Rate) == 0) {
                    alert('Please enter rate against item ( ' + Material + ' )  to save !');
                    ROwHighLighted(CurrRow);
                    OpenGSTPopUp(CurrRow);
                    $('#txtItemRate').focus().select();
                    return false;
                }
            }

            if (HSNCode != '' && HSNCode.length < 6) {
                HSNMsg = 1;
            }


        }

        //else {

        //    if (Mode == 1) {
        //        if (DELPER == 0) {
        //            alert('You are not authorised to Delete Challan Items...');

        //        }
        //    }
        //}

    }

    if (HSNMsg == 1) {
        alert("HSN Code should be minimum 6-Digits  ")
        return false;
    }

    if (Mode == 0) {
        if (CheckGrid == 0) {
            alert('Please enter Qty against any item  to save !');
            return false;
        }
    }
    else if (Mode == 1) {
        if (CheckGrid == 0) {
            if (DELPER == 0) {
                alert('You are not authorised to Delete Challan ...');
                return false;
            }
        }
    }

    var ChallanType = $('#ddlChallanType').find('option:selected').val();
    var EwayBillNo = $('#txtEwayBillNo').val();

    if (ChallanType == "") {
        alert('Please select Eway Bill !');
        return false;
    }

    //if (parseFloat(ChallanValue) > 50000) {
    //    if (EwayBillNo.trim() == "") {
    //        alert('Please enter Eway Bill Detail!');
    //        return false;
    //    }
    //}


}
function PrintReport(ChallanNo, Preview, GSTTYpe, LockType) {
    var AllPrintType = "";
    var Compcode = $("#HCompcode").val();
    var RepMode = ($('#ChkReportType').prop('checked') == true ? 'F' : 'N');

    $("input:checkbox[class=Chkprint]:checked").each(function () {
        if (LockType == 1) {
            if ($(this).val() == 'Store Copy') {
                AllPrintType += $(this).val() + ',';
            }
        }
        else {
            AllPrintType += $(this).val() + ',';
        }
    });

    AllPrintType = AllPrintType.slice(0, -1);

    var page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo.trim() + "&Compcode=" + Compcode + "&MatType=A&ReportName=Accessory&Option=1";
    page += "&Portrait=0&Locaton=Issue Jobber PRINTING&ReportType=" + AllPrintType + "&RepMode=" + RepMode + "&Preview=" + Preview + "";

    window.open(page, 'popup_window' + GSTTYpe, 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}
function PrintChallan() {
    if ($("#LblChallanNo").text() == 'XXXXXXXXX' || $("#LblChallanNo").text() == '') {
        alert('Please check Challan No.');
        return;
    }
    var url = "/Reports/PrintReport.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=A&Compcode=" + $("#HCompcode").val() + "&ReportName=Accessory&Option=1";

    window.open(url, 'popup_IssueAccippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}
function ROwHighLighted(RowId) {

    $('.ui-state-highlight').css('background', 'none');
    $('.ui-widget-content').css('background', 'white');
    $('.jqgrow ui-row-ltr').css('background', 'none');
    $('.ui-state-highlight').css('background', 'none');
    $('#GrdIssueChallan').find('#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');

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
    //NewBuyer = $("#DDLBuyer").find('option:selected').val();
    NewBuyer = GetSelectedValue("Dv_Buyer");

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
    var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');

    // var SUniqueName = SKey_Number + '' + SStyleName + '' + SAccName + '' + STYPEName + '' + SSizeName + '' + SColourName + '' + SUOM + '' + SProcess;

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
        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');

        //   var DUniqueName = DKey_Number + '' + DStyleName + '' + DAccName + '' + DTYPEName + '' + DSizeName + '' + DColourName + '' + DUOM + '' + DProcess;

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
    //   NewBuyer = $("#DDLBuyer").find('option:selected').val();
    NewBuyer = GetSelectedValue("Dv_Buyer");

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
    //NewBuyer = $("#DDLBuyer").find('option:selected').val();
    NewBuyer = GetSelectedValue("Dv_Buyer");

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
    $("#DVOpenDialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 460,
        width: 1000,
        title: "Open Challan"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    BindEditGrid();
    $("#BtnShowChallan").focus();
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
function ResetControl() {

    $("#Dv_Party").igCombo("deselectAll");
    $("#Dv_Buyer").igCombo("deselectAll");
    $("#Dv_Style").igCombo("deselectAll");
    $("#Dv_KeyNumber").igCombo("deselectAll");
    $("#Dv_Reference").igCombo("deselectAll");
    $("#Dv_Accessory").igCombo("deselectAll");
    $("#Dv_AccType").igCombo("deselectAll");
    $("#Dv_AccSize").igCombo("deselectAll");
    $("#Dv_Colour").igCombo("deselectAll");
    $("#Dv_Process").igCombo("deselectAll");
    $('#txtEwayBillNo').val('');
    // $("#ddltaxJob").igCombo('value', 'J');

    //  $("#Dv_Style").igCombo('text', ' ');
    // $("#Dv_KeyNumber").igCombo('text', ' ');
    $('#btnSave').show();

    $('#lblChallanQty').text(0);
    $('#lblChallanValue').text(0);

    jQuery("#GrdIssueChallan").jqGrid("clearGridData");
    jQuery("#GrdIssueChallanDetail").jqGrid("clearGridData");
    $('#TxtTCSPer').val(0);
    $('#TxtTotalTCS').val(0);
    //$('#BtnExecute').show();
    //$("#Dv_Reference").igCombo({ });
  //  $("#Dv_Reference").igCombo("closeDropDown");

}
function BindPrintArea() {

    $('#ChkPrintArea').empty();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindPrintCriteria",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                var chkString = "";
                var i = 1;
                $.each(response.d, function () {
                    if (this.Sel == 1)
                        chkString += "<label><input type='checkbox' id='ChkPrint-" + i + "' class='Chkprint' name='Style' value='" + this.Print_Type + "' checked='checked' />&nbsp;&nbsp;" + this.Print_Type + "</label>";
                    else
                        chkString += "<label><input type='checkbox' id='ChkPrint-" + i + "' class='Chkprint' name='Style' value='" + this.Print_Type + "' />&nbsp;&nbsp;" + this.Print_Type + "</label>";

                });
                $("#ChkPrintArea").append(chkString);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


}
function PrintAllChallan(Preview) {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();

    var FromPrintChalanNo = $("#TxtPrintCHNo").val();
    var TOPrintChalanNo = $("#TxtTOPrintCHNo").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetAllTypeGRN",
            contentType: "application/json; charset=utf-8",
            data: {
                MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode), FromPrintChalanNo: JSON.stringify(FromPrintChalanNo),
                TOPrintChalanNo: JSON.stringify(TOPrintChalanNo)
            },
            dataType: "json",
            success: function (response) {
                var CountRecord = (response.d).length;
                if (CountRecord == 0) {
                    alert('No Record to print !');
                }
                $.each(response.d, function () {

                    if (this.DataId != '') {
                        PrintReport(this.DataId, Preview, "IGST", 0);
                    }
                    if (this.DataValue != '') {
                        PrintReport(this.DataValue, Preview, "SGST", 0);
                    }

                    if (this.LockedData != '') {
                        alert('Challan no.(s)  ( ' + this.LockedData + ')  Value Is Greater Than 50000, Pls Enter Eway Bill No., You Can Print only Store Copy.')



                        PrintReport(this.LockedData, Preview, "SGST1", 1);
                    }

                    if (this.DataId == '' && this.DataValue == '' && this.LockedData == '') {
                        alert('No Record to print !');
                    }




                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function ValidateChallan() {
    var ChallanNo = $("#LblChallanNo").text(); // Not Editable in case Discussed by pawan sir as like GRN
    var Compcode = $("#HCompcode").val();
    var Username = $("#HUsername").val();
    var Mattype = $("#HMatType").val();
    var Form_Type = "ISSUE";
    var ChallanDt = $("#txtChallanDt").val();

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/CheckChallanDaysValid",
        dataType: 'json',
        async: false,
        data: "{ChallanNO:" + JSON.stringify(ChallanNo) + ",ChallanDate:" + JSON.stringify(ChallanDt) + ",Compcode:" + JSON.stringify(Compcode)
            + ",Username:" + JSON.stringify(Username) + ",Mattype:" + JSON.stringify(Mattype) + ",Form_Type:" + JSON.stringify(Form_Type) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var Retstr = response.d;
            var strArr = Retstr.split('$');

            if (parseInt(strArr[0]) == 0) {
                alert('challan Date range not match to your right days,so you can`t edit.. !');
                $("#txtChallanDt").val(strArr[1]);

                Success = false;//doesnt goes here
            }
            else
                Success = true;
        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }

    });
    //done after here
    return Success;

}
function BindHSNHelp(StyleId, AccId, TypeId, SizeId, ColourId) {
    var Compcode = $("#HCompcode").val();

    $('#GrdHSNHelp').jqGrid('GridUnload');
    $("#GrdHSNHelp").jqGrid({
        url: URL + "/BindHSNCodeHelp",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, AccId: AccId, TypeId: TypeId, SizeId: SizeId, ColourId: ColourId
        },
        colNames: ['Accessory', 'Type', 'Size', 'Colour', 'Process', 'UOM', 'HSN Code', 'Rate'],
        colModel: [
            { name: 'Accessory', index: 'Accessory', align: 'left', width: 150 },
            { name: 'Type', index: 'Type', align: 'left', width: 120 },
            { name: 'Sizes', index: 'Sizes', align: 'left', width: 100 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 100 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 60 },
            { name: 'HSN_Code', index: 'HSN_Code', align: 'left', width: 80 },
            { name: 'rate', index: 'rate', align: 'right', width: 60 },
        ],

        height: 275,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            $("#DlgHSNHelp").dialog({
                title: "HSN Help... (Please double click to select item. )!",
                width: 800,
                height: 400,
                resizable: false,
                modal: true,
                autoOpen: true,
                buttons: {
                    "Close": function () {
                        $(this).dialog("close");

                    }
                }, position: ['center', 'center']

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

        },
        ondblClickRow: function (ids, e) {
            var HSN_Code = $('#GrdHSNHelp').jqGrid('getCell', ids, 'HSN_Code');
            var rate = $('#GrdHSNHelp').jqGrid('getCell', ids, 'rate');
            $('#txtHSNCode').val(HSN_Code);
            $('#txtItemRate').val(rate);
            $("#DlgHSNHelp").dialog('close');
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
function ValidateActualChallanDate(Grndate, Type) {
    var ChallanNo = $('#LblChallanNo').text();
    var ChallanType = ChallanNo.substring(0, 10);
    var ChallanDt = $('#txtChallanDt').val();
    var Compcode = $("#HCompcode").val();
    var MatType = "A";
    var Success = false;

    $.ajax({
        type: "POST",
        url: URL + "/ValidatePerfectDate",
        dataType: 'json',
        async: false,
        data: "{ChallanNo:" + JSON.stringify(ChallanNo) + ",ChallanType:" + JSON.stringify(ChallanType) +
            ",ChallanDt:" + JSON.stringify(ChallanDt) + ",Compcode:" + JSON.stringify(Compcode) + ",MatType:" + JSON.stringify(MatType) +

            "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d == "" || response.d == "0") {
                Success = true;//doesnt goes here
            }
            else {
                Success = false;
                alert(response.d);
            }
        },
        error: function (textStatus, errorThrown) {
            alert('Something went wrong ! Please Check ...');
            Success = false;//doesnt goes here

        }

    });
    //done after here
    return Success;
}
function GetPartyType(Type, Party) {
    var Compcode = $("#HCompcode").val();
    //var Party = GetSelectedValue("Dv_Party");



    $.ajax({
        type: 'POST',
        url: URL + "/GetPartyType",
        data: "{CompCode:" + JSON.stringify(Compcode) + ",Party:" + JSON.stringify(Party) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var Dataset = response.d;
            var arrData = Dataset.split('$');

            var PType = arrData[0].toUpperCase();
            var PTypeCompnywise = arrData[1].toUpperCase();

            $('#HPartycompwise').val(PTypeCompnywise);
            if (Type == 1) {
                $("#HOldPartyType").val(PType);
            }

            $("#HPartyType").val(PType);
            if (PType == "INTERNAL") {
                $('#DvTaxJob').hide();
                $("#ddltaxJob").igCombo('value', '');
                $("#DDLStatus").igCombo({ disabled: false });
            }
            else {
                $('#DvTaxJob').show();
                $("#DDLStatus").igCombo({ disabled: true });
            }

        }
    });

}
function ValidateEditMode(ChallanDate, ChallanNo) {
    var IssueTo = $("#DDLIssueTo").igCombo('value');
    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/ValidateEditMode",
        dataType: 'json',
        async: false,
        data: "{ChallanDate:" + JSON.stringify(ChallanDate) + ",ChallanNo:" + JSON.stringify(ChallanNo) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var Retstr = response.d;
            if (parseInt(Retstr) == 1) {
                Success = true;//doesnt goes here
                $('#txtEwayBillNo').prop('disabled', false);
                if (IssueTo == 2 || IssueTo == 3) {
                    $("#Dv_Party").igCombo({ disabled: false });
                }
                else {
                    $("#Dv_Party").igCombo({ disabled: true });
                }
            }
            else {
                Success = false;
                $('#txtEwayBillNo').prop('disabled', true);
                if (IssueTo == 2 || IssueTo == 3) {
                    $("#Dv_Party").igCombo({ disabled: false });
                }
                else {
                    $("#Dv_Party").igCombo({ disabled: true });
                }
            }
        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }

    });
    //done after here
    return Success;

}
function BindAddress(Vendor) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPartyAddress",
            contentType: "application/json; charset=utf-8",
            data: { Vendor: JSON.stringify(Vendor) },

            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {
                var Count = 1;
                var sou = response.d;
                $('#DvVendorAddress').html('');
                $('#DvVendorAddress').append(sou[0].DataValue);
                if (sou[0].DataValue.trim() != '')
                    OpenAddressPopup();
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function OpenAddressPopup() {

    $("#container").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 400,
        height: 250,
        position: ['right', 'center'],
    }).prev(".ui-dialog-titlebar").css("display", "none").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function OpenEwayBill(ChallanNo, EwayBillNo, TaskType) {


    var Compcode = $("#HCompcode").val();

    var page = "";

    page = PadsURL + "/Forms/GIMSEWAYBILL/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "";
    page += "&MatType=A&ChallanType=0&EwayBillNo=" + EwayBillNo + "&TaskType=" + TaskType + " ";

    $('<div Style="padding:0px !important "></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: true,
            modal: false,
            resizable: true,
            position: ['center', 'center'],
            //show: 'blind',
            //hide: 'blind', 
            height: 350,
            width: "100%",
            minWidth: "800",
            maxWidth: "800",
            //beforeClose: function () {
            //    BindGrid('');
            //},
            title: "<span Style='padding-left:10px  !important;'>EwayBill</span>",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "7px !important").css("font-family", "Calibri");


    //window.open(page, 'popup_window' + ChallanNo, 'width=800,height=400,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,titlebar=0,location=no,scrollbars=1')

}
function OpenEwayOption() {


    $("#dlg_EwayBil").dialog({
        title: "Option !",
        width: 300,
        height: 150,
        resizable: false,
        modal: true,
        autoOpen: true,
        buttons: {
            "Ok": function () {

                var Compcode = $("#HCompcode").val();
                var ChallanNo = $('#LblChallanNo').text();
                var EwayBillNo = $('#txtEwayBillNo').val();

                var EwayTask = $("input[name='EwayTask']:checked").val();
                var PrintType = $("input[name='PrintType']:checked").val();
                if (EwayTask == 2) {

                    $("#DvConfirmEwaybill").dialog({
                        title: "Warning !",
                        width: 200,
                        height: 130,
                        resizable: false,
                        modal: true,
                        autoOpen: true,
                        buttons: {
                            "Yes": function () {
                                OpenEwayBill(ChallanNo, EwayBillNo, EwayTask);
                                $('#DvConfirmEwaybill').dialog("close");
                                $("#dlg_EwayBil").dialog("close");
                            },
                            "No": function () {
                                $('#DvConfirmEwaybill').dialog("close");

                            }
                        }, position: ['center', 'center']

                    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


                }
                else if (EwayTask == 1) {
                    var page = "";
                    page = PadsURL + "/Forms/GIMSEWAYBILL/DownloadEwayBill.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "";
                    page += "&MatType=A&PrintType=" + PrintType + "";
                    window.open(page, '_blank')
                }

            },
            "Cancel": function () {
                $(this).dialog("close");

            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

}
function CheckSaleChallan() {
    var challanNo = $('#LblChallanNo').text();

    if (challanNo.indexOf('SA') > -1) {
        $('#TxtTCSPer').prop('disabled', false);
        // $('#TxtTCS').prop('disabled', false);
    }
    else {
        $('#TxtTCSPer').prop('disabled', true);
        //  $('#TxtTCS').prop('disabled', true);
    }

}


function BuyerOrderToBeReceivePopup() {
    var page = "/issue/PendingToReceive?M_Type=A&PopupEnable=1";
    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    // var $dialog = $('<div id="dialog-leftOverModal1"></div>')
    $("#dialog-ToBeReceiveModal1").html('<iframe style="border: 0px; " src="' + page + '" id="ifrmLeftOver" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            //show: 'blind',
            //hide: 'blind',
            height: 650,
            width: 1600,
            title: "Pending To be Receive",
            close: function () {

                var startTime = '12:00 PM';
                var endTime = '18:00 PM';

                var curr_time = getval();
               
                if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime) && ChallanType != 2 && PendingIssueCheck == 'Y' ) {

                    Mandate = 1;
                    $("#Dv_Style").igCombo({ disabled: true });
                    $("#Dv_KeyNumber").igCombo({ disabled: true });
                }
            },
        });

    $("#dialog-ToBeReceiveModal1").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    $("#dialog-ToBeReceiveModal1").dialog('open');

}

function BindGdPendingToBeIssue() {
    Rcount = 0;
    var Compcode = $("#HCompcode").val();

    $('#GrdPendingToBeIssue').jqGrid('GridUnload')
    $("#GrdPendingToBeIssue").jqGrid({
        url: URL + "/BindGdToBeIssue",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, Lock: 0
        },
        colNames: ['', 'Party', 'Buyer', 'Key Number', 'StyleNo', 'Item', 'UOM', 'Bal To Be Issue', '', '', '',''],
        colModel: [
            { name: 'Chk', index: 'Chk', align: 'left', width: 15, search: false, formatter: CheckBoxRow },
            { name: 'Ptynm', index: 'Ptynm', align: 'left', width: 67 },
            { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 55 },
            { name: 'key_number', index: 'key_number', align: 'left', width: 55 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 80 },
            { name: 'Item', index: 'Item', align: 'left', width: 160 },
            { name: 'UOM_Name', index: 'UOM_Name', align: 'left', width: 40 },
            { name: 'Bal_to_Issue', index: 'Bal_to_Issue', align: 'right', width: 50 },

            { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
            { name: 'PartyId', index: 'PartyId', align: 'right', width: 40, hidden: true },
            { name: 'BuyerID', index: 'BuyerID', align: 'right', width: 40, hidden: true },
            { name: 'purchase_type', index: 'purchase_type', align: 'right', width: 40, hidden: true }
        ],
        //pager: '#GrdIssueChallanpaging',
        height: 280,
        width: 800,
        rowNum: 1000,
        //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var idDetails = jQuery("#GrdPendingToBeIssue").getDataIDs();
            if (idDetails.length > 0) {
                $("#DVToBeIssueDialog").dialog({
                    title: "To be Issue",
                    width: 880,
                    height: 400,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    position: ['center', 'center'],
                    close: function () {
                        $(this).dialog('destroy');

                        var startTime = '11:59 AM';
                        var endTime = '18:00 PM';

                        var curr_time = getval();
                        if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime) && PendingIssueCheck == 'Y') {    

                            Mandate = 1;

                            if (CloseWindow == 0   ) {
                                PopupWindow = 1;
                                BindGdPendingToBeIssueFix();
                            }
                            CloseWindow = 0;
                        }

                    },
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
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

function BuyerOrderLeftOverClosingPopup(shipedonly) {
    var page = "/BuyerOrder/BuyerOrderLeftOverClosingDashboard?MatType=A&ShippedOnly=" + shipedonly;

    $("#dialog-leftOverModal1").html('<iframe style="border: 0px; " src="' + page + '" id="ifrmLeftOver" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            //show: 'blind',
            //hide: 'blind',
            height: 650,
            width: 1600,
            title: "Pending Left Over Closing",
            close: function () {


                var startTime = '10:00 AM';
                var endTime = '18:00 PM';
                var curr_time = getval();
                //if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime)) {
                //    if (shipedonly == 0) {
                //        BuyerOrderLeftOverClosingPopup(1);
                //        $(".ui-dialog-titlebar-close").hide();
                //    }
                //}

            },
        });
    $("#dialog-leftOverModal1").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    $("#dialog-leftOverModal1").dialog('open');

}
function closeLeftOverDashboard() {
    $("#dialog-leftOverModal1").dialog("close")
}

function get24Hr(time) {
    var hours = Number(time.match(/^(\d+)/)[1]);
    var AMPM = time.match(/\s(.*)$/)[1];
    if (AMPM == "PM" && hours < 12) hours = hours + 12;
    if (AMPM == "AM" && hours == 12) hours = hours - 12;

    var minutes = Number(time.match(/:(\d+)/)[1]);
    hours = hours * 100 + minutes;
    console.log(time + " - " + hours);
    return hours;
}

function getval() {
    var currentTime = new Date()
    var hours = currentTime.getHours()
    var minutes = currentTime.getMinutes()

    if (minutes < 10) minutes = "0" + minutes;

    var suffix = "AM";
    if (hours >= 12) {
        suffix = "PM";
        hours = hours - 12;
    }
    if (hours == 0) {
        hours = 12;
    }
    var current_time = hours + ":" + minutes + " " + suffix;

    return current_time;

}


function BindGdPendingToBeIssueFix() {
    Rcount = 0;
    var Compcode = $("#HCompcode").val();

    $('#GrdPendingToBeIssue').jqGrid('GridUnload')
    $("#GrdPendingToBeIssue").jqGrid({
        url: URL + "/BindGdToBeIssue",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, Lock: 1
        },
        colNames: ['', 'Party', 'Buyer', 'Key Number', 'StyleNo', 'Item', 'UOM', 'Bal To Be Issue', '', '', '',''],
        colModel: [
            { name: 'Chk', index: 'Chk', align: 'left', width: 15, search: false, formatter: CheckBoxRow },
            { name: 'Ptynm', index: 'Ptynm', align: 'left', width: 67 },
            { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 55 },
            { name: 'key_number', index: 'key_number', align: 'left', width: 55 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 80 },
            { name: 'Item', index: 'Item', align: 'left', width: 160 },
            { name: 'UOM_Name', index: 'UOM_Name', align: 'left', width: 40 },
            { name: 'Bal_to_Issue', index: 'Bal_to_Issue', align: 'right', width: 50 },

            { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
            { name: 'PartyId', index: 'PartyId', align: 'right', width: 40, hidden: true },
            { name: 'BuyerID', index: 'BuyerID', align: 'right', width: 40, hidden: true },
            { name: 'purchase_type', index: 'purchase_type', align: 'right', width: 40, hidden: true }
        ],
        //pager: '#GrdIssueChallanpaging',
        height: 280,
        width: 800,
        rowNum: 1000,
        //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var idDetails = jQuery("#GrdPendingToBeIssue").getDataIDs();
            if (idDetails.length > 0) {
                Mandate = 1;
                $("#DVToBeIssueDialog").dialog({
                    title: "To be Issue",
                    width: 880,
                    height: 400,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    closeOnEscape: false,
                    open: function (event, ui) {
                        //hide close button.
                        $(this).parent().children().children('.ui-dialog-titlebar-close').hide();
                    },
                    position: ['center', 'center'],
                    beforeClose: function () {

                        var CntRec = 0;

                        for (var j = 0; j < idDetails.length; j++) {
                            var CurrRow = idDetails[j];

                            if ($("#Chk" + CurrRow).is(':checked') == true) {
                                CntRec++;
                            }
                        }

                        if (CntRec == 0) {
                            alert("Select Style item.");
                            return false;
                        }


                    }
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                $("#DVToBeIssueDialog").dialog({ dialogClass: 'no-close' });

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

var StyleId = "";
var PartyId = "";
var BuyerID = "";
var Rcount = 0;

function CheckBoxRow(cellvalue, options, rowObject) {
    var ClassName = "ChkClass";
    if (BuyerID != rowObject.BuyerID || PartyId != rowObject.PartyId) {
        BuyerID = rowObject.BuyerID;
        PartyId = rowObject.PartyId;
        Rcount++;
    }
    ClassName = "ChkClass" + Rcount;
    var str = '<input id="Chk' + options.rowId + '"  type="checkbox" value="' + rowObject.ChallanNo + '" onChange="ChangeCheckBOX(\'' + ClassName + '\',\'' + options.rowId + '\')"  name="ChkB" class="' + ClassName + '" />';
    return str;
}

function ChangeCheckBOX(Name, rowid) {

    var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;
    if ($("#Chk" + rowid).is(':checked') == true) {
        var count = $("input[name='ChkB']").length;
        for (var i = 1; i <= count; i++) {
            if (Name == ("ChkClass" + i))
                $("." + "ChkClass" + i).prop('disabled', false);
            else
                $("." + "ChkClass" + i).prop('disabled', true);
        }
    }
    else {
        var count = $("input[name='ChkB']").length;
        for (var i = 1; (i <= count && countCheckedCheckboxes == 0); i++) {
            $("." + "ChkClass" + i).prop('disabled', false);
        }
    }

}
function GetHSN_CODE(HSN_Code) {
    var mvRet;
    mvRet = "0";
    $.ajax(
        {

            type: "GET",
            url: URL + "/GetHSN_CODE",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { HSN_Code: JSON.stringify(HSN_Code) },
            dataType: "json",
            success: function (response) {
                mvRet = response.d;
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    return mvRet;
}
