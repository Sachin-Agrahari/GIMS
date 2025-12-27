var ApiPort = "http://localhost:50229/api/";
var URL = "GRN_Fab.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var NumberWithMinus = /[0-9\._-]/g;
var filterDate = /^([012]?\d|3[01])-([Jj][Aa][Nn]|[Ff][Ee][bB]|[Mm][Aa][Rr]|[Aa][Pp][Rr]|[Mm][Aa][Yy]|[Jj][Uu][Nn]|[Jj][u]l|[aA][Uu][gG]|[Ss][eE][pP]|[oO][Cc]|[Nn][oO][Vv]|[Dd][Ee][Cc])-(19|20)\d\d$/
var checkAllZEroaddMode = 0;
var checkAllMinusEntry = 0;
var DlgHeight = 200;
var Mandate = 0;
var startTime = '11:59 AM';
var endTime = '18:00 PM';
var PendingRecCheckFab = 'N';

//var BaleDetail = [{
//        "Employee": "1",
//        "BaleNo": "2",
//        "RollNo": "1" 
//    },
//    {
//        "Employee": "2",
//        "FirstName": "Andrew",
//        "LastName": "Fuller",
//        "City": "Tacoma",
//    },
//    {
//        "Employee": "3",
//        "FirstName": "Janet",
//        "LastName": "Leverling",
//        "City": "Kirkland",
//    }];

$(document).ready(function () {
    $("#CollapseExpad1").click(function () {
        if ($("#cb1").prop('checked') == true) {
            $("#GridFilter").slideUp();
        }
        else
            $("#GridFilter").slideDown();
    });
    $("#CollapseExpad2").click(function () {
        if ($("#cb2").prop('checked') == true) {
            $("#GridArea").slideUp();
        }
        else {
            $("#GridArea").slideDown();

        }

    });
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $('#PartyAddress').click(function () {
        var PartyId = $("#DDLParty").igCombo("value");
        if (PartyId != '' && PartyId != '0') {
            BindAddress(PartyId);
        }
        else {
            $('#DvVendorAddress').html('');
        }
    });
    $(document).delegate("#DDLParty", "igcomboselectionchanged", function (evt, ui) {
        var GRNType = $("#HGRNType").val();
        var Mode = 0;
        if ($("#BtnSave").val() === 'Update')
            Mode = 1;

        var PartyId = $("#DDLParty").igCombo("value");
        $("#DDLBillIn").igCombo("value", PartyId);

        var CompCode = $("#HCompcode").val();
        var Date = $("#TxtGrnDate").val();
        var FormType = "GRNFAB";

        Frm_MasterPartyCheck(CompCode, PartyId, Date, FormType, "BtnSave");

        GetVendorGSTType(PartyId);

        if (Mode == 0 || GRNType == "BO") {

            var GRNType = $("#HGRNType").val();
            GenerateGRNNo();
            if (GRNType != "Ge")
                BindPO_No('');

            jQuery("#GrdGRNGrouped").jqGrid("clearGridData");
            $("#DVPONO").igCombo('value', 0);
        }


    });
    $('#container').mouseout(function () {
        $("#container").dialog('close');

    });
    $('#BtnExecute').click(function () {
        if (ValidateExecute() == false)
            return;
        var PurchaseStatus = $('#DDLRecvdAgainst').find('option:selected').val();

        if (PurchaseStatus == 'Purchase Order' || PurchaseStatus == 'Processor') {

            var AllItems = GetSelectedItemfromDropDown('DVPONO');
            if (CheckPOLock(AllItems, 0) == false) {
                return;
            }
        }

        $('#LblTotalQty').text(0);
        $('#LblTotalAmt').text(0);
        BindGRNDetailGrid('', '');
        BindGRNGroupedGrid('', '', 0);
        $("#GridArea").slideDown();
        $("#cb2").prop('checked', true);
        $("#cb1").prop('checked', false);
        $("#GridFilter").slideUp();
        $('#BtnExecute').removeClass('btnNewHighlighted');
        $('#BtnExecute').addClass('Button');

    });
    $('#BtnNew').click(function () {
        ResetPage();
        //location.reload();
    });
    BindExtraReason();
    $('#TxtDebitQty').keyup(function () {
        if ($(this).val() != '' && parseFloat($(this).val()) > 0) {
            $('#DDLDebitQtyReturn').prop('disabled', false);
            $('#DDLDebitQtyDebitChallanNo').prop('disabled', false);
            $('#TxtDebitDebitchallanDate').prop('disabled', false);
            $('#TxtDebitDebitDebitNoteno').prop('disabled', false);
            $('#TxtDebitDebitDebitNoteDate').prop('disabled', false);
        }
        else {
            $('#DDLDebitQtyReturn').prop('disabled', true);
            $('#DDLDebitQtyDebitChallanNo').prop('disabled', true);
            $('#TxtDebitDebitchallanDate').prop('disabled', true);
            $('#TxtDebitDebitDebitNoteno').prop('disabled', true);
            $('#TxtDebitDebitDebitNoteDate').prop('disabled', true);
        }
    });
    $('#TxtCutWaste').keyup(function () {
        if ($(this).val() != '' && parseFloat($(this).val()) > 0) {
            $('#DDLCutWasteReturn').prop('disabled', false);
            $('#DDLCutWasteChallanNo').prop('disabled', false);
            $('#TxtCutWasteDebitchallanDate').prop('disabled', false);
            $('#TxtCutwasteDebitNoteno').prop('disabled', false);
            $('#TxtCutwasteDebitNoteDate').prop('disabled', false);
        }
        else {
            $('#DDLCutWasteReturn').prop('disabled', true);
            $('#DDLCutWasteChallanNo').prop('disabled', true);
            $('#TxtCutWasteDebitchallanDate').prop('disabled', true);
            $('#TxtCutwasteDebitNoteno').prop('disabled', true);
            $('#TxtCutwasteDebitNoteDate').prop('disabled', true);
        }
    });
    $('#TxtFreeOfCost').keyup(function () {
        if ($(this).val() != '' && parseFloat($(this).val()) > 0) {

            $('#TxtFreeOfCostDebitNoteno').prop('disabled', false);
            $('#TxtFreeOfCostDebitNoteDate').prop('disabled', false);
        }
        else {

            $('#TxtFreeOfCostDebitNoteno').prop('disabled', true);
            $('#TxtFreeOfCostDebitNoteDate').prop('disabled', true);
        }
    });
    $(document).delegate("#DVPONO", "igcomboselectionchanged", function (evt, ui) {
        var AllItems = GetSelectedItemfromDropDown(evt.currentTarget.id);

        if (AllItems != '') {
            $('#BtnExecute').removeClass('Button');
            $('#BtnExecute').addClass('btnNewHighlighted');

        }
        else {
            $('#ChkDDlCheckAll').prop('checked', false);

            $('#BtnExecute').removeClass('btnNewHighlighted');
            $('#BtnExecute').addClass('Button');
            $('#GrdGRNGrouped').jqGrid('GridUnload');
            $("#cb2").prop('checked', false)
            $("#GridArea").slideUp();
        }

    });
    $('#BtnOpen').click(function () {


        BindOpenGrid();
        $("#DVOpenDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            width: 1000,
            height: 450,
            position: ['center', 'center'],
            title: 'Edit Goods Receiving...',

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        $('#TxtSearchGRNEdit').focus();
    });
    $('#BtnAddrow').click(function () {

        var PartyId = $("#DDLParty").igCombo("value");

        if (PartyId == "" || PartyId == "0") {
            alert('Please select Party !');
            return false;
        }

        $("#txtRate").prop('disabled', false);
        $("#ChkApproxRate").prop('disabled', false);

        ClearCtrlPop();

        $('#BtnDeleterow').hide();
        $('#BtnAdd').val('Add');

        //var PurchasetYpe = $("#DDLPurchaseType").find('option:selected').val();

        //if (PurchasetYpe == 2)
        //    $("#TrImportCurrency").css('display', 'none');
        //else {
        //    $("#TrImportCurrency").css('display', '');
        //    Bind_Currency();
        //}

        $("#DVGeneralAddNewRecord").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 350,
            width: 1000,
            title: "Add Record"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");
    });
    $("#DDLFabric").change(function () {
        BindCommonDDL("DDLQuality", 2);
    });
    $("#DDLQuality").change(function () {
        BindCommonDDL("DDLWidth", 8);
    });
    $("#DDLBuyer").change(function () {
        BindCommonDDL("DDLStyle", 6);
    });
    $("#DDLStyle").change(function () {
        BindCommonDDL("DDLKeyNumber", 7);
    });
    $("#BtnAdd").click(function () {
        if (validateAddNewRecord() == false)
            return;

        var PurchaseTypeRowWise = $('#DDLPurchaseTypeRowWise').find('option:selected').val();

        if (PurchaseTypeRowWise == 1 && $('#BtnImportGSTDetail').is(":hidden")) {
            $('#BtnImportGSTDetail').show();
        }


        if ($("#BtnAdd").val() == 'Update') {
            var RowId = $("#DVGeneralAddNewRecord").data('RowId');
            UpdateCurrentRow(RowId);
            alert('Record updated successfully !');
            $("#DVGeneralAddNewRecord").dialog('close');
            return;
        }


        var Reccount = 0;
        var mydata = GetDataForGrid(0);
        jQuery("#GrdGRNGrouped").jqGrid("clearGridData");

        for (var i = 0; i < mydata.length; i++) {
            Reccount += 1;
            jQuery("#GrdGRNGrouped").jqGrid('addRowData', Reccount, mydata[i]);
            if ((mydata[i]['DelFlag'] == 1)) {
                $("#" + Reccount).css('text-decoration', 'line-through');
                $("#" + Reccount).css('color', 'red');
            }

        }
        alert('Record added successfully !');

        $("#GridArea").slideDown();
        $("#GridFilter").slideUp();
        $("#cb1").prop('checked', false);
        $("#cb2").prop('checked', true);

        ClearCtrlPop();
    });
    $("#BtnDeleterow").click(function () {
        var DelFlag = $("#DVGeneralAddNewRecord").data('DelFlag');
        var RowId = $("#DVGeneralAddNewRecord").data('RowId');
        if (DelFlag == 0) {
            $('#GrdGRNGrouped').jqGrid('setCell', RowId, 'DelFlag', "1");
            $('#GrdGRNGrouped').find('#' + RowId).css('text-decoration', 'line-through');
            $('#GrdGRNGrouped').find('#' + RowId).css('color', 'red');
            $("#BtnDeleterow").val('Undo');
            $("#DVGeneralAddNewRecord").data('DelFlag', 1);
        }
        else {
            $('#GrdGRNGrouped').jqGrid('setCell', RowId, 'DelFlag', "0");
            $('#GrdGRNGrouped').find('#' + RowId).css('text-decoration', "");
            $('#GrdGRNGrouped').find('#' + RowId).css('color', '');
            $("#DVGeneralAddNewRecord").data('DelFlag', "0");
            $("#BtnDeleterow").val('Delete');

        }

    });
    $('#BtnInvoiceDetail').click(function () {
        var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
        var PurchaseTypeRowWise = $('#DDLPurchaseTypeRowWise').find('option:selected').val();

        //var DlgHeight = 200;
        //if (PurchaseType == 1 || PurchaseTypeRowWise == 1) {
        //    DlgHeight = 250;
        //    $('#TrShipMentDetail1').show();
        //    $('#TrShipMentDetail2').show();
        //}
        //else {
        //    $('#TrShipMentDetail1').hide();
        //    $('#TrShipMentDetail2').hide();
        //}

        $("#DlgInvoiceDetail").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            stack: true,
            width: 520,
            height: DlgHeight,
            position: ['center', 'center'],
            title: 'Invoice Detail',
            beforeClose: function (event, ui) {
                var AllIDs = GetAllGRNIds();
                var CheckDuplicate = '';

                if ($("#BtnSave").val() !== 'Update') {
                    CheckDuplicate = CheckDuplicateInvoiceNo('');
                }
                else {
                    CheckDuplicate = CheckDuplicateInvoiceNo(AllIDs);
                }

                //  var Getnumber = CheckDuplicate.replace(/[^0-9]/g, '')

                return CheckDuplicate;
            },
            buttons: {
                "Save": function () {
                    $('#DlgInvoiceDetail').dialog("close");
                },
                "Cancel": function () {
                    $('#DlgInvoiceDetail').dialog("close");
                    return false;
                }
            }, position: ['top', 'right']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });
    $('#TxtInvNO').blur(function () {
        if ($('#TxtInvDate').val() == '' && $(this).val().trim() != '') {
            $('#TxtInvDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");
        }
        else if ($(this).val().trim() == '') {
            $('#TxtInvDate').val('');
        }

    });
    $('#TxtGateEntryNo').blur(function () {
        if ($('#TxtGateEntryDate').val() == '' && $(this).val().trim() != '') {
            //$('#TxtGateEntryDate').datepicker({
            //    dateFormat: 'dd-M-yy',
            //}).datepicker("setDate", "0");
        }
        else if ($(this).val().trim() == '') {
            $('#TxtGateEntryDate').val('');
        }
    });
    $('#TxtPartyChallanNo').blur(function () {
        if ($('#TxtPartyChallanDate').val() == '' && $(this).val().trim() != '') {
            $('#TxtPartyChallanDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");
        }
        else if ($(this).val().trim() == '') {
            $('#TxtPartyChallanDate').val('');
        }
    });
    $('#TxtShipBillNo').blur(function () {
        if ($('#TxtShipBillDate').val() == '' && $(this).val().trim() != '') {
            $('#TxtShipBillDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");
        }
        else if ($(this).val().trim() == '') {
            $('#TxtShipBillDate').val('');
        }
    });
    $("#TxtGrossQty").blur(function () {
        CalTotalAmt();
    });
    $("#TxtRoundOff").blur(function () {
        CalTotalAmt();
    });
    $("#TxtDiscount").blur(function () {
        CalTotalAmt();
    });
    $('#TxtOthNonTaxableAmt').blur(function () {
        CalTotalAmt();
    });
    $("#DDLGSTPer").change(function () {
        CalTotalAmt();
    });
    $('#DDLTaxablePer').change(function () {
        BindTaxableTotal();
    });
    $('#TxtOthtaxAmt').blur(function () {
        BindTaxableTotal();
    });
    $('#DDLPurchaseType').change(function () {
        jQuery("#GrdGRNGrouped").jqGrid("clearGridData");
        BindParty('');
        BindBill_In('');
        $("#DVPONO").igCombo('value', 0);
        var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
        if (PurchaseType == 1) {
            BindPort_Type();
            $('#BtnImportGSTDetail').show();
        }
        else {
            $('#BtnImportGSTDetail').hide();
        }

    });
    $('#DDLCurrencyConv').change(function () {
        if ($(this).find('option:selected').val() != '- Select -')
            $('#LblCurrencyType').text($(this).find('option:selected').text());
        else
            $('#LblCurrencyType').text('$');
        BindTaxableTotal();
    });
    $('#DDLFabricType').change(function () {
        GenerateGRNNo();
        BindParty('');
        BindBill_In('');
        //if ($('#DDLFabricType').find('option:selected').val() == 'Grey')
        //    $('#BtnBaleDetail').show();
        //else
        //    $('#BtnBaleDetail').hide();
        //$('#BtnBaleDetail').show();
    });
    $('#BtnSave').click(function () {
        //Stock Validation at edit mode is stop for some time

        if ($("#BtnSave").val() !== 'Save') {
            if (ValidateStock(0) == false)
                return;
        }

        if ($("#BtnSave").val() === 'Save') {
            if (ValidateActualGRNDate() == false)
                return;
        }

        var GRNType = $("#HGRNType").val();

        if (GRNType != 'Ge') {
            var Grndate = $('#TxtGrnDate').val();
            var InvDate = $('#TxtInvDate').val();
            var GateEntryDate = $('#TxtGateEntryDate').val();
            var ShipBillDate = $('#TxtShipBillDate').val();

            if (ValidateGrndate(Grndate, 0) == false) { //Validate GRN Date can not be greater than po date 
                return;
            }

            if (InvDate != "") {
                if (ValidateGrndate(InvDate, 1) == false) { //Validate Invoice  Date can not be greater than po date 
                    return;
                }
            }
            if (GateEntryDate != "") {
                if (ValidateGrndate(GateEntryDate, 2) == false) { //Validate Gate Entry  Date can not be greater than po date 
                    return;
                }
            }
            if (ShipBillDate != "") {
                if (ValidateGrndate(ShipBillDate, 3) == false) {
                    return;
                }
            }
        }

        if (ValidateOtherONSave() == false)
            return;


        if (ValidateGRNGridSaving() == false) {
            return;
        }

        var FabricType = $('#DDLFabricType').find('option:selected').val();

        var BaleDetail = GetBaleDetail();
        if (BaleDetail.length == 0) {

            $('#LblmsgSaveMain').text('Do you want to add Bale Entry !');

            $("#DVMainConfirmSave").dialog({
                title: "Information !",
                width: 330,
                height: 130,
                resizable: false,
                modal: true,
                autoOpen: true,
                buttons: {
                    "Yes": function () {

                        $("#DVBaleDetail").dialog({
                            autoOpen: true,
                            modal: true,
                            draggable: true,
                            resizable: false,
                            width: 800,
                            height: 450,
                            position: ['center', 'center'],
                            title: 'Bale Entry Details...',
                        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
                        $("#DVConfirm").dialog("close");
                        $("#DVMainConfirmSave").dialog('close');
                      //  $(this).dialog("close");
                    },
                    "No": function () {
                        $(this).dialog("close");
                        SaveGRN();

                    }
                }, position: ['center', 'center']

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
        }
        else {
            SaveGRN();
        }

        //if (FabricType == 'Grey') {

        //    if (BaleDetail.length == 0) {

        //        $('#LblmsgSaveMain').text('Do you want to add Bale Entry !');

        //        $("#DVMainConfirmSave").dialog({
        //            title: "Information !",
        //            width: 330,
        //            height: 130,
        //            resizable: false,
        //            modal: true,
        //            autoOpen: true,
        //            buttons: {
        //                "Yes": function () {

        //                    $("#DVBaleDetail").dialog({
        //                        autoOpen: true,
        //                        modal: true,
        //                        draggable: true,
        //                        resizable: false,
        //                        width: 800,
        //                        height: 450,
        //                        position: ['center', 'center'],
        //                        title: 'Bale Entry Details...',
        //                    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        //                    $("#DVConfirm").dialog("close");

        //                    $(this).dialog("close");
        //                },
        //                "No": function () {
        //                    $(this).dialog("close");
        //                    SaveGRN();

        //                }
        //            }, position: ['center', 'center']

        //        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
        //    }
        //    else {
        //        SaveGRN();
        //    }
        //}
        //else {
        //    SaveGRN();
        //}
    });
    $("#BtnSearch").click(function () {
        BindOpenGrid();
    });
    $("#TxtSearchGRNEdit").keypress(function (e) {
        if (e.which == 13) {
            BindOpenGrid();
        }
    });
    $("#TxtSearchGRNStyle").keypress(function (e) {
        if (e.which == 13) {
            BindOpenGrid();
        }
    });
    $('#Dvfirstgrid').mousedown(function (e) {
        if (e.pageX > 600) {
            $('.DvPOdetail').animate({ scrollLeft: 460 }, 1000);
        }
        else {
            $('.DvPOdetail').animate({ scrollLeft: 0 }, 1000);
        }
    });
    $('select').change(function (e) {
        $(this).css('box-shadow', '');
    });
    $('input').change(function (e) {
        $(this).css('box-shadow', '');
    });
    $('#BtnAuditRemarks').click(function () {

        $("#DvAuditRemarks").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            width: 600,
            height: 350,
            position: ['center', 'center'],
            title: 'Audit Remarks...',
            buttons: {
                "Ok": function () {
                    $('#DvAuditRemarks').dialog("close");
                },
                "Clear": function () {
                    $('#TxtAuditRemarks').val('');
                    //$('#DvAuditRemarks').dialog("close");
                    return false;
                },
                "Cancel": function () {
                    $('#DvAuditRemarks').dialog("close");
                    return false;
                }
            },
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });
    $('#DDLRecvdAgainst').change(function () {
        BindParty('');
        BindBill_In('');
    });
    $('#TxtExeRate').keyup(function () {
        var ExchRate = parseFloat($(this).val().trim() == '' ? '0' : $(this).val());
        var PORate = parseFloat($('#TxtCurrRate').val().trim() == '' ? '0' : $('#TxtCurrRate').val());
        if (ExchRate == 0)
            ExchRate = 1;

        var CalcINRVal = ExchRate * PORate;
        $('#TxtRateINR').val(CalcINRVal.toFixed(2));

    });
    $('#TxtExeRate').blur(function () {
        BindTaxableTotal();
    });
    $('#BtnShow').click(function () {

        var idDetails = jQuery("#TblGRNOpen").getDataIDs();
        var GRNType = $("#HGRNType").val();
        $('#BtnSave').show();
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            if ($('#ChkSelect-' + CurrRow).is(":checked")) {
                var Grn_no = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Grn_no');
                var Grn_Date = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Grn_Date');
                var Grn_Ag = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Grn_Ag');

                var DaysValid = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'DaysValid');
                var TC = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'TC');
                var ExtraQtyLock = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'ExtraQtyLock');
                var Aut_upd = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Aut_upd');
                var accountcopy = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'accountcopy');
                var PassDt = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'PassDt');
                var Grn_Qty = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Grn_Qty');
                if (DaysValid == 0) {
                    alert('This is too much old GRN ,You have no right to edit !');
                    $('#BtnSave').hide();
                    //return;  // Because In case of Breaking Required To open GRN

                }
                else if (ExtraQtyLock == 'A' && Aut_upd != 'Y') {
                    alert('GRN is approved ,so you can not Edit.  !');
                    $('#BtnSave').hide();
                    //return;

                }

                else if (TC != '') {
                    alert('GRN Already passed so you can not Edit  !');
                    $('#BtnSave').hide();
                    //return;
                }

                else if (accountcopy == 'Y') {
                    alert('Account copy Printed  so you can not Edit   !');
                    $('#BtnSave').hide();
                    //return;
                }

                else if (PassDt != '') {
                    alert('GRN Already passed  at ( ' + PassDt + ' ) so you can not Edit  !');
                    $('#BtnSave').hide();
                    //return;
                }
                else if (Grn_Qty > 0) {
                    alert('Reusable Stock GRN so you can not Edit  !');
                    $('#BtnSave').hide();
                    //return;
                }

                $('#TxtGRNNO').val(Grn_no);
                $('#TxtGrnDate').val(Grn_Date);
                $('#BtnExecute').hide();
                Bind_EditGrnFields(Grn_no, '');


                var Purchasetype = $('#DDLPurchaseTypeEdit').find('option:selected').val();
                if (Purchasetype == 1) {
                    BindIGSTBreakUp(Grn_no);

                }

                BindBaleEntry(Grn_no);

                $("#DVOpenDialog").dialog('close');
                $("#GridFilter").slideUp();
                $("#GridArea").slideDown();
                $("#cb2").prop('checked', true);
                $("#cb1").prop('checked', false);
                $("#BtnSave").val('Update');
                EnableDisable(0, GRNType);
                break;
            }
        }
    });
    $('#BtnImportGSTDetail').click(function () {
        CalValueInUSDoller();

        var ImportGSTstr = GetImportGSTData();
        if (ImportGSTstr == '') {
            BindIGSTBreakUp('');
            $('#DDLPort').val('INDEL4').find('option:selected');
        }

        $("#DlgImportGSTDetail").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            stack: true,
            width: 300,
            height: 600,
            position: ['center', 'center'],
            title: 'Import GST Detail',
            buttons: {
                "Save": function () {
                    $('#DlgImportGSTDetail').dialog("close");
                },
                "Cancel": function () {
                    $('#DlgImportGSTDetail').dialog("close");
                    $('#GrdIGSTBreakup').jqGrid('GridUnload');
                    $('#TxtValueINUSB').val(0);
                    $('#TxtExchRateB').val(0);
                    $('#TxtValueININRB').val(0);
                    $('#DDLPort').val(0).find('option:selected').val();
                    $('#txtBillOfEntry').val('');
                    $('#txtBillOfEntryDate').val('');


                    return false;
                }
            },
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });
    $('#TxtValueINUSB').keyup(function () {
        ImportCal();

    });
    $('#TxtExchRateB').keyup(function () {
        ImportCal();
    });
    $('#ChkStyleWisePrint').change(function () {
        if ($(this).prop('checked')) {
            $('#TblStyleWise').css('display', 'block');
            $("#DvReportDialog").dialog("option", "width", 650, "height", 250);

        }
        else {
            $('#TblStyleWise').css('display', 'none');
            $("#DvReportDialog").dialog("option", "width", 520, "height", 240);
        }
    });
    $("#TxtPrintGRNNo").keyup(function () {
        var GRN_No = $(this).val();
        $("#TxtTOPrintGRNNo").val(GRN_No);
    });
    $('#BtnPrint').click(function () {

        var GRN_No = $('#TxtGRNNO').val();

        $("#TxtPrintGRNNo").val(GRN_No);
        $("#TxtTOPrintGRNNo").val(GRN_No);

        $('#ChkStyleWisePrint').prop('checked', false);
        $('#TblStyleWise').css('display', 'none');
        BindPrintBuyer();
        $('#DvPrintStyle').igCombo({ dataSource: null, width: 142, height: 28, dropDownWidth: 250, dropDownHeight: 600 });
        $('#DvPrintKey_Number').igCombo({ dataSource: null, width: 142, height: 28, dropDownWidth: 250, dropDownHeight: 600 });

        $("#DvReportDialog").dialog('open');
    });
    $(document).delegate("#DvPrintBuyer", "igcomboselectionchanged", function (evt, ui) {
        var AllItems = GetSelectedItemfromDropDown(evt.currentTarget.id);
        BindPrintStyle();
    });
    $(document).delegate("#DvPrintStyle", "igcomboselectionchanged", function (evt, ui) {
        var AllItems = GetSelectedItemfromDropDown(evt.currentTarget.id);
        BindPrintKeynumber();
    });
    BindPrintArea();
    $("#TxtGrnDate").change(function () {
        ValidateGRN();
        GenerateGRNNo();
    });
    PrintDialog();
    $('#DDLPurchaseStatus').change(function () {
        $("#DDLRecvdAgainst").html('');
        $('#ChkWithoutBalOpen').prop('checked', false);
        var Knits_Flag = $("#HKnits_Flag").val();

        var GRNType = $("#HGRNType").val();

        if (GRNType != "Ge") {
            if ($(this).find('option:selected').val() == '0') {
                $("#DDLRecvdAgainst").append('<option selected="selected" value="Purchase Order">Purchase Order</option>');
                $('#ChkWidthWise').prop('checked', true);
                $('#DvWidthWise').show();
                if (Knits_Flag == "Y")
                    $('#LblmainHeading').text('Fabric GRN Against Purchase Order(KNITS)');
                else
                    $('#LblmainHeading').text('Fabric GRN Against Purchase Order(WOVEN)');

            }
            else if ($(this).find('option:selected').val() == '1') {
                $("#DDLRecvdAgainst").append('<option selected="selected" value="Processor">Processor</option>');
                $('#ChkWidthWise').prop('checked', true);
                $('#DvWidthWise').show();
                if (Knits_Flag == "Y")
                    $('#LblmainHeading').text('Fabric GRN Against Purchase Order(KNITS)');
                else
                    $('#LblmainHeading').text('Fabric GRN Against Purchase Order(WOVEN)');
            }
            else if ($(this).find('option:selected').val() == '2' || $(this).find('option:selected').val() == '3') {
                $("#DDLRecvdAgainst").append('<option selected="selected" value="Issue Challan">Issue Challan</option>');
                $('#ChkWidthWise').prop('checked', false);
                $('#DvWidthWise').hide();
                if (Knits_Flag == "Y")
                    $('#LblmainHeading').text('Fabric GRN Against Issue Challan(KNITS)');
                else
                    $('#LblmainHeading').text('Fabric GRN Against Issue Challan(WOVEN)');
            }

            if ($(this).find('option:selected').val() == '3') {
                $('#ChkBillable').prop('checked', false);
            }
            else {
                $('#ChkBillable').prop('checked', true);
            }

            BindParty('');
            BindBill_In('');

            var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();

            if (RecvdAgainst == 'Issue Challan')
                $('#LblPONoHead').text('Challan No.');
            else
                $('#LblPONoHead').text('PO. No.');

            jQuery("#GrdGRNGrouped").jqGrid("clearGridData");
            $("#DVPONO").igCombo('value', 0);

            if ($(this).find('option:selected').val() == '0') {
                $('#ChkWithoutBalOpen').show();
            }
            else {
                $('#ChkWithoutBalOpen').hide();
            }
        }

    });
    BindTransporter();

    var Shipmodes = [
        { "Name": "By Air" },
        { "Name": "By Sea" },
        { "Name": "By Road" },
        { "Name": "By Rail" },
        { "Name": "By Hand" },
    ];

    $("#DDLShipMode").igCombo({ dataSource: Shipmodes, textKey: "Name", valueKey: "Name", width: 137, height: 28, dropDownWidth: 350, autoComplete: true });
    $('#BtnSaveBaleEntry').click(function () {
        $("#DVBaleDetail").dialog('close');
    });
    BindBaleEntry('');
    $('#BtnBaleDetail').click(function () {

        $("#DVBaleDetail").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            width: 800,
            height: 450,
            position: ['center', 'center'],
            title: 'Bale Entry Details...',
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });
    $("#SpnPoNoHelp").on("click", POHelp);
    $('#ChkWidthWise').change(function () {
        jQuery("#GrdGRNDetail").jqGrid("clearGridData");
        jQuery("#GrdGRNGrouped").jqGrid("clearGridData");
        $('#BtnExecute').removeClass('Button');
        $('#BtnExecute').addClass('btnNewHighlighted');

    });
    $("#Dv_Buyer").igCombo({ width: 250, height: 28, locale: { placeHolder: "Select Buyer" } });
    $("#Dv_Style").igCombo({ width: 250, height: 28, locale: { placeHolder: "Select Style" } });
    $("#Dv_KeyNumber").igCombo({ width: 250, height: 28, locale: { placeHolder: "Select Key Number" } });
    $(document).delegate("#Dv_Buyer", "igcomboselectionchanged", function (evt, ui) {
        _BindStyle();
    });
    $(document).delegate("#Dv_Style", "igcomboselectionchanged", function (evt, ui) {
        _BindKey_Number();
    });
    $('#BtnBreakGRN').click(function () {

        var TransferGRNType = $("input[name='TransferGRN']:checked").val();

        var ToBeBreakQty = $("#TxtToBeBreakQty").val();
        if (ToBeBreakQty <= 0) {
            alert('Qty can`t less than equal to 0 !');
            return;
        }

        var NewBuyer = '0';
        if ($("#Dv_Buyer").igCombo("value").length != 0)
            NewBuyer = $("#Dv_Buyer").igCombo("value");

        var NewStyle = '0';
        if ($("#Dv_Style").igCombo("value").length != 0)
            NewStyle = $("#Dv_Style").igCombo("value");

        var NewKeyNumber = '';
        if ($("#Dv_KeyNumber").igCombo("value").length != 0)
            NewKeyNumber = $("#Dv_KeyNumber").igCombo("value");

        var KeyArr = $("#Dv_KeyNumber").igCombo("items");



        if (TransferGRNType == 0) {

            if (NewBuyer == 0) {
                alert('Please select Buyer !');
                return;
            }

            if (NewStyle == 0) {
                alert('Please select Style !');
                return;
            }
            if (KeyArr != null) {
                if (NewKeyNumber == '') {
                    alert('Please select Key Number !');
                    return;
                }
            }
        }

        if (ValidateStock(1) == false)
            return;

        $('#LblmsgSave').text('Are you sure to Transfered Qty. ? ');

        $("#DVConfirmSave").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            width: 'auto',
            height: 'auto',
            position: ['center', 'center'],
            title: 'Confirmation Required...',
            buttons: {
                "Save": function () {
                    $('#BtnBreakGRN').hide();
                    BreakGoodsReceiving();
                    $('#DVConfirmSave').dialog("close");
                },
                "Cancel": function () {
                    $('#DVConfirmSave').dialog("close");
                    return false;
                }
            },
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");



    });
    $("input[name='TransferGRN']").change(function () {
        var TransferGRNType = $("input[name='TransferGRN']:checked").val();
        if (TransferGRNType == 0) {
            $('#RowBuyerStyle').show();
        }
        else {
            $('#RowBuyerStyle').hide();
        }

        $("#Dv_Buyer").igCombo("value", 0);
        $("#Dv_Style").igCombo("value", 0);
        $("#Dv_KeyNumber").igCombo("value", 0);
    });
    $('#BtnClose').click(function () {
        $("#DlgGRNBreakup").dialog('close');
    });
    $('#TxtToBeBreakQty').keyup(function () {
        var RowNo = $("#DlgGRNBreakup").data('RowNo');
        var CurrTitle = $('#TxtCurrQty' + RowNo).prop('title');

        var CurrGRNQty = parseFloat(CurrTitle.trim() == '' ? '0' : CurrTitle);
        var BreakQty = parseFloat($(this).val().trim() == '' ? '0' : $(this).val());

        if (CurrGRNQty < BreakQty) {
            alert('Can`t enter more than GRN Qty. !');
            $(this).val(0);

            return;
        }


    });
    $('#TxtDiscount').blur(function () {
        var TotalValue = parseFloat($('#TxtCurrValue').val().trim() == '' ? '0' : $('#TxtCurrValue').val());
        var DiscPer = parseFloat($('#TxtDiscount').val().trim() == '' ? '0' : $('#TxtDiscount').val());
        var CalDisc = (TotalValue * (DiscPer / 100));
        $('#TxtDiscountTotal').val(CalDisc.toFixed(4));
        CalTotalAmt();

    });
    $('#TxtDiscountTotal').blur(function () {
        var TotalValue = parseFloat($('#TxtCurrValue').val().trim() == '' ? '0' : $('#TxtCurrValue').val());
        var TotalDiscount = parseFloat($('#TxtDiscountTotal').val().trim() == '' ? '0' : $('#TxtDiscountTotal').val());
        var CalDiscPer = (TotalDiscount / TotalValue * 100);
        $('#TxtDiscount').val(CalDiscPer.toFixed(4));
        CalTotalAmt();
    });
    $('#TxtTCSPer').keyup(function () {
        CalTotalAmt();
    });

    
});


function BindCompany() {

    var Compcode = $("#HCompcode").val();


    $.get(ApiPort + "/Company?CompCode=" + Compcode, function (data) {
        var sou = data;

        $("#DDLCompany").igCombo({
            dataSource: sou,
            width: 150,
            height: 28,
            dropDownWidth: 350,
            dropDownHeight: 600,
            textKey: "DataValue",
            valueKey: "DataId",
            footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
            filteringType: "local",
            filteringCondition: "contains",
            highlightMatchesMode: "contains",
            placeHolder: "Focus me...",
            autoSelectFirstMatch: false,
            dropDownOrientation: "bottom",
            autoSelectFirstMatch: false,
        });

        if (sou.length == 1) {
            $(".Company").hide();
            $("#DDLCompany").igCombo("index", 0);
        }
        else
            $(".Company").show();
    });


}


function GetEntryMinMaxDate(Grn_date) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetEntryMinMaxDate",
            contentType: "application/json; charset=utf-8",
            data: {
                Grn_Date: JSON.stringify(Grn_date)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {
                    $('#TxtGateEntryDate').datepicker({
                        dateFormat: 'dd-M-yy',
                        minDate: new Date(this.DataId),
                        maxDate: new Date(this.DataValue)
                    });
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function SaveGRN() {
    $('#LblmsgSave').text('Are you sure to Save  Current GRN ? ');

    $("#DVConfirmSave").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 'auto',
        height: 'auto',
        position: ['center', 'center'],
        title: 'Confirmation Required...',
        buttons: {
            "Save": function () {
                $("#BtnSave").hide();
                SaveGoodsReceiving();
                $('#DVConfirmSave').dialog("close");
            },

            "Cancel": function () {
                $('#DVConfirmSave').dialog("close");
                return false;
            }
        },
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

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

                GetAllLockedGRN();

                if ($('#ChkStyleWisePrint').prop('checked')) {
                    var Key_Number = $("#DvPrintKey_Number").igCombo("value");
                    if (Key_Number == '' || Key_Number == '0') {
                        alert('Please select a Key Number To Print Report !');
                        return;
                    }

                    PrintStyleWisePrinting(1);
                }
                else {

                    var PrintGRNNo = $("#TxtPrintGRNNo").val();
                    var TOPrintGRNNo = $("#TxtTOPrintGRNNo").val();

                    if (PrintGRNNo == '' || TOPrintGRNNo == '') {
                        alert('Please Enter GRN# to Print !');
                        return;
                    }
                    PrintStyleWisePrinting(1);
                }

            },
            "Print": function () {

                GetAllLockedGRN();

                if ($('#ChkStyleWisePrint').prop('checked')) {
                    var Key_Number = $("#DvPrintKey_Number").igCombo("value");
                    if (Key_Number == '' || Key_Number == '0') {
                        alert('Please select a Key Number To Print Report !');
                        return;
                    }

                    PrintStyleWisePrinting(0);
                }
                else {

                    var PrintGRNNo = $("#TxtPrintGRNNo").val();
                    var TOPrintGRNNo = $("#TxtTOPrintGRNNo").val();

                    if (PrintGRNNo == '' || TOPrintGRNNo == '') {
                        alert('Please Enter GRN# to Print !');
                        return;
                    }
                    PrintStyleWisePrinting(0);
                }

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
function OnLoadCallEditMethod(Compcode, Mattype, Company, Factory, Username, Compname, GRNType, UserId, Knits_Flag, DelPer
    , ActualDate, PrintPer, SavePer, RatePer, BreakGRNPer, Api_Port, PendingIssueCheckFab) {

    PendingRecCheckFab = PendingIssueCheckFab;

    ApiPort = Api_Port;
    if (PrintPer == 1)
        $('#BtnPrint').show();

    if (SavePer == 1) {
        $('#BtnNew').show();
        $('#BtnOpen').show();
        $('#BtnSave').show();
    }

    $('#HActualPODate').val(ActualDate);

    BindLocalGrid();

    if (GRNType == 'Ge') {
        $('#DvWidthWise').hide();
        $('#ChkWidthWise').prop('checked', false);

        $("#TdPurchaseName").hide();
        $("#TdPurchaseCOl").hide();
        $("#TdPurchaseDDL").hide();
        //$("#POHeadCol").hide();
        $("#SpnPoNoHelp").hide();
        $("#DVPONO").hide();
        $("#ChkWithoutBalOpen").hide();

        $("#TdPurchaseNameBlank").show();
        //$("#TdPurchaseCOlBlank").show();
        //$("#TdPurchaseDDLBlank").show();  
        if (Knits_Flag == 'Y')
            $("#LblmainHeading").text('General Fabric GRN (KNITS)');
        else
            $("#LblmainHeading").text('General Fabric GRN (WOVEN)');

        $("#BtnAddrow").show();
        $("#LblPONoHead").hide();
        $("#LblpoColon").hide();
        $("#BtnExecute").hide();
        BindCommonDDL("DDLFabric", 1);
        BindCommonDDL("DDLBuyer", 5);
        BindCommonDDL("DDLUOM", 4);
        BindCommonDDL("DDLProcess", 3);
        BindPrint('DDLPrint', 0, 0);
        BindColour("DDLColour", 0, 0);

        $("#DDLPurchaseStatus option[value='1']").remove();
        // $("#DDLPurchaseStatus option[value='2']").remove();
        $("#DDLPurchaseStatus option[value='3']").remove();


        $("#DDLRecvdAgainst option[value='Purchase Order']").remove();
        $("#DDLRecvdAgainst option[value='Processor']").remove();
        $("#DDLRecvdAgainst option[value='Issue Challan']").remove();
        $("#DDLRecvdAgainst").append('<option selected="selected" value=""></option>');


    }
    else if (GRNType != 'Ge') {

        if (Knits_Flag == 'Y')
            $("#LblmainHeading").text('Fabric GRN Against Purchase Order (KNITS)');
        else
            $("#LblmainHeading").text('Fabric GRN Against Purchase Order(WOVEN)');

        $("#BtnAddrow").hide();
        $("#BtnExecute").show();
        $("#DVPONO").show();
        $("#ChkWithoutBalOpen").show();
        $("#DDLRecvdAgainst option[value='Processor']").remove();
        $("#DDLRecvdAgainst option[value='Issue Challan']").remove();

        var Ctrl = 'DVPONO';

        $("#" + Ctrl).igCombo({
            text: '',
            width: 200,
            height: 28,
            textKey: "DataValue",
            valueKey: "DataId",
            virtualization: true,
            autoComplete: true,
            headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
            footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
            itemTemplate: "<div>${DataValue}</div>",
            placeHolder: "Please select a Item",
            filterExprUrlKey: 'startsWith',
            highlightMatchesMode: "startsWith",
            filteringCondition: "startsWith",
            multiSelection: {
                enabled: true,
                showCheckboxes: true,
            },
        });

        //BindPO_No();
    }

    if (Compcode == '' || Mattype == '' || Company == '' || Username == '' || Compname == '') {
        alert('Session Expired !');
        return;
    }

    //var Check = CheckSession();
    //var number = Check.replace(/[^0-9]/g, '')
    //if (number == 0)
    //    return;

    BinddateTimePicker();

    $("#HUserId").val(UserId);
    $("#HCompcode").val(Compcode);
    $("#HMatType").val(Mattype);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);
    $("#HGRNType").val(GRNType);
    $("#HKnits_Flag").val(Knits_Flag);
    $("#HDelPer").val(DelPer);
    $("#HRatePer").val(RatePer);
    $("#HBreakGRNPer").val(BreakGRNPer);

    BindParty('');
    BindBill_In('');
    GenerateGRNNo();
    BindGSTDetails();
    Bind_Currency();
    BindPort_Type();
    BindCompany();
    GrnToBeReceivePopup();
}
function BinddateTimePicker() {

    var ActualDate = $('#HActualPODate').val();
    $('#TxtGrnDate').datepicker({
        dateFormat: 'dd-M-yy',
        //  minDate: new Date('2018/08/02'),
        //  maxDate: new Date('2018/08/14'),
        maxDate: '0',
        //beforeShowDay: function (date) {
        //    var day = date.getDay();
        //    return [day != 0, ''];
        //}
    }).datepicker("setDate", "0");

    $('#TxtGrnDate').val(ActualDate);

    $('#TxtDebitDebitchallanDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtCutWasteDebitchallanDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtFreeOfCostDebitNoteDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtDebitDebitDebitNoteDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtCutwasteDebitNoteDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtInvDate').datepicker({
        dateFormat: 'dd-M-yy',
    });//.datepicker("setDate", "0");

    //$('#TxtGateEntryDate').datepicker({
    //    dateFormat: 'dd-M-yy',
    //});//.datepicker("setDate", "0");

    $('#TxtPartyChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
    });//.datepicker("setDate", "0");
    $('#TxtChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
    });//.datepicker("setDate", "0");
    $('#txtBillOfEntryDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtShipBillDate').datepicker({
        dateFormat: 'dd-M-yy',
    });//.datepicker("setDate", "0");


}
function GenerateGRNNo() {
    var Compcode = $("#HCompcode").val();

    var Process = $("#DDLFabricType").find('option:selected').text();

    var PurchaseStatus = $("#DDLPurchaseStatus").find('option:selected').val();
    if (typeof PurchaseStatus === 'undefined') {
        PurchaseStatus = 2;
    }
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    if (typeof PurchaseType === 'undefined') {
        PurchaseType = 1;
    }
    var MatType = $("#HMatType").val();
    var StockType = $("#HStockType").val();
    var GRNDate = $("#TxtGrnDate").val();
    var PartyId = 0;

    if ($("#DDLParty").igCombo("value").length > 0)
        PartyId = $("#DDLParty").igCombo("value");


    var Knits_Flag = $("#HKnits_Flag").val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateGrnNo",
        data: "{Process:" + JSON.stringify(Process) + ",PurchaseType:" + JSON.stringify(PurchaseType) + ",Compcode:" + JSON.stringify(Compcode) +
            " ,PartyId:" + JSON.stringify(PartyId) + ",PurchaseStatus:" + JSON.stringify(PurchaseStatus) + " ,MatType:" + JSON.stringify(MatType) +
            ",Date:" + JSON.stringify(GRNDate) + ",Knits_Flag:" + JSON.stringify(Knits_Flag) +
            " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#TxtGRNNO").val(response.d);
            $("#TxtGRNNO").prop('title', response.d);
        }
    });

    GetEntryMinMaxDate($('#TxtGrnDate').val())

}
function BindParty(PO_No) {
    var Status = $('#DDLPurchaseStatus').find('option:selected').val();
    var Mattype = $("#HMatType").val();
    var GRNType = $("#HGRNType").val();
    var Compcode = $("#HCompcode").val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var Sample = $("#DDLSample").find('option:selected').val();
    var Billable = ($('#ChkBillable').prop('checked') == true ? 1 : 0);
    var WidthWise = ($('#ChkWidthWise').prop('checked') == true ? 1 : 0);
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();
    var Knits_Flag = $("#HKnits_Flag").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindParty",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(Compcode), Status: JSON.stringify(Status), Mattype: JSON.stringify(Mattype)
                , GRNType: JSON.stringify(GRNType), FabricType: JSON.stringify(FabricType), Sample: JSON.stringify(Sample)
                , Billable: JSON.stringify(Billable), WidthWise: JSON.stringify(WidthWise), PurchaseType: JSON.stringify(PurchaseType)
                , Knits_Flag: JSON.stringify(Knits_Flag), RecvdAgainst: JSON.stringify(RecvdAgainst), PO_No: JSON.stringify(PO_No)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                 
                var Ctrl = 'DDLParty';


                $("#" + Ctrl).igCombo({

                    dataSource: sou,
                    width: 200,
                    height: 28,
                    dropDownWidth: 350,
                    dropDownHeight: 600,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    filteringType: "local",
                    filteringCondition: "startsWith",
                    highlightMatchesMode: "startsWith",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    autoSelectFirstMatch: false,
                    virtualization: true
                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function BindBill_In(PO_No) {
    var Status = $('#DDLPurchaseStatus').find('option:selected').val();
    var Mattype = $("#HMatType").val();
    var GRNType = $("#HGRNType").val();
    var Compcode = $("#HCompcode").val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var Sample = $("#DDLSample").find('option:selected').val();
    var Billable = ($('#ChkBillable').prop('checked') == true ? 1 : 0);
    var WidthWise = ($('#ChkWidthWise').prop('checked') == true ? 1 : 0);
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();
    var Knits_Flag = $("#HKnits_Flag").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBill_In",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(Compcode), Status: JSON.stringify(Status), Mattype: JSON.stringify(Mattype)
                , GRNType: JSON.stringify(GRNType), FabricType: JSON.stringify(FabricType), Sample: JSON.stringify(Sample)
                , Billable: JSON.stringify(Billable), WidthWise: JSON.stringify(WidthWise), PurchaseType: JSON.stringify(PurchaseType)
                , Knits_Flag: JSON.stringify(Knits_Flag), RecvdAgainst: JSON.stringify(RecvdAgainst), PO_No: JSON.stringify(PO_No)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;

                Ctrl = 'DDLBillIn';

                $("#" + Ctrl).igCombo({

                    dataSource: sou,
                    width: 200,
                    height: 28,
                    dropDownWidth: 350,
                    dropDownHeight: 600,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    filteringType: "local",
                    filteringCondition: "startsWith",
                    highlightMatchesMode: "startsWith",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    autoSelectFirstMatch: false,
                    virtualization: true
                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function BindPO_No(PO_No) {
    var CompCode = $("#HCompcode").val();
    var Status = $('#DDLPurchaseStatus').find('option:selected').val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var GRNType = $("#HGRNType").val();
    var Mattype = $("#HMatType").val();
    var Knits_Flag = $("#HKnits_Flag").val();

    var PartyId = 0;

    PartyId = $("#DDLParty").igCombo("value");

    var Mode = 0;
    if ($("#BtnSave").val() === 'Update')
        Mode = 1;
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();

    if (RecvdAgainst == 'Issue Challan')
        $('#LblPONoHead').text('Challan No.');
    else
        $('#LblPONoHead').text('PO. No.');

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPO_Nos",
            contentType: "application/json; charset=utf-8",
            data: {
                CompCode: JSON.stringify(CompCode), Status: JSON.stringify(Status), FabricType: JSON.stringify(FabricType)
                , GRNType: JSON.stringify(GRNType), Mattype: JSON.stringify(Mattype), Mode: JSON.stringify(Mode)
                , PartyId: JSON.stringify(PartyId), PurchaseType: JSON.stringify(PurchaseType), Knits_Flag: JSON.stringify(Knits_Flag)
                , RecvdAgainst: JSON.stringify(RecvdAgainst), PO_No: JSON.stringify(PO_No)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                // $("#DVPONO").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", width: 118, checkboxes: true, height: 25, placeHolder: 'Po.No ...', searchMode: 'containsignorecase', autoComplete: true });

                var Ctrl = 'DVPONO';

                // $("#" + Ctrl).igCombo('destroy');
                $("#" + Ctrl).igCombo({
                    dataSource: sou,
                    width: 200,
                    height: 28,
                    dropDownWidth: 350,
                    dropDownHeight: 600,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    virtualization: true,
                    autoComplete: false,
                    headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    itemTemplate: "<div>${DataValue}</div>",
                    placeHolder: "Please select a Item",
                    filterExprUrlKey: 'contains',
                    highlightMatchesMode: "contains",
                    filteringCondition: "contains",
                    autoSelectFirstMatch: false,
                    multiSelection: {
                        enabled: true,
                        showCheckboxes: true,
                    },


                });

                if (sou.length > 0) {
                    $('#DvVendorAddress').html('');
                    $('#DvVendorAddress').append(sou[0].VendorAddress);
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindCoordinator() {

    $('.Person').find('option').remove();

    var POCoordinator = $("#HPOCoordinator").val();
    var MatType = $("#HMatType").val();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var Compcode = $("#HCompcode").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPOCordinator",

            contentType: "application/json; charset=utf-8",
            data: { MatType: JSON.stringify(MatType), PoCoordiantor: JSON.stringify(POCoordinator), Compcode: JSON.stringify(Compcode), PurchaseType: JSON.stringify(PurchaseType) },
            dataType: "json",
            async: true,
            success: function (response) {
                if (POCoordinator == "0")
                    $('.Person').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                else
                    $('.Person').append($("<option></option>").attr("value", "0").text("-Select-"));

                $.each(response.d, function () {
                    if (POCoordinator == this.id)
                        $('.Person').append($("<option selected='true'></option>").attr("value", this.id).text(this.UserName));
                    else
                        $('.Person').append($("<option></option>").attr("value", this.id).text(this.UserName));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindCommonDDL(ctrl, Bind, selval) {

    var Fabric = $("#DDLFabric").find('option:selected').val();
    if (typeof Fabric === 'undefined' || Fabric === null) {
        Fabric = 0;
    }

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    if (typeof FabricType === 'undefined' || FabricType === null) {
        FabricType = 0;
    }
    var Quality = $("#DDLQuality").find('option:selected').val();

    if (typeof Quality === 'undefined' || Quality === null) {
        Quality = 0;
    }
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    if (typeof Buyer === 'undefined' || Buyer === null) {
        Buyer = 0;
    }
    var Style = $("#DDLStyle").find('option:selected').val();
    if (typeof Style === 'undefined' || Style === null) {
        Style = 0;
    }

    $('#' + ctrl).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCommonDropDown",

            contentType: "application/json; charset=utf-8",
            data: { Bind: JSON.stringify(Bind), Fabric: JSON.stringify(Fabric), FabricType: JSON.stringify(FabricType), Buyer: JSON.stringify(Buyer), style: JSON.stringify(Style), Quality: JSON.stringify(Quality) },
            dataType: "json",
            async: true,
            success: function (response) {
                $('#' + ctrl).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {

                    if (selval != '0' && selval == this.Dataid)
                        $('#' + ctrl).append($("<option title=" + this.Title + " selected=true></option>").attr("value", this.Dataid).text(this.DataValue));
                    else
                        $('#' + ctrl).append($("<option title=" + this.Title + " ></option>").attr("value", this.Dataid).text(this.DataValue));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPrint(ObjectName, ids, IDVal) {
    BindPrintApi(ObjectName, { dropDownWidth: 250, dropDownHeight: 200, width: 235, height: 25, placeHolder: 'Print ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindColour(ObjectName, ids, IDVal) {
    BindColourApi(ObjectName, { dropDownWidth: 250, dropDownHeight: 200, width: 235, height: 25, placeHolder: 'Colour ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindLocalGrid() {
    //<img src="/Assets/aspnet_client/system_web/4_0_30319/crystalreportviewers13/js/crviewer/images/leftTriangle.gif"/>
    $('#GrdGRNGrouped').jqGrid('GridUnload');
    $("#GrdGRNGrouped").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['<span onclick="MoveRight();">PO Number</span>'
            , 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Rate', 'PO. Qty.', 'Extra Qty', 'Total Required'
            , 'Already Recvd Qty', 'To Be Recvd Qty', 'Current Receiving', 'UOM', 'Remarks', 'Width'
            , 'Buyer', 'Style'
            , '<span onclick="MoveLeft();"> Key Number</span> '
            , '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '','','','',''
        ],
        colModel: [

            { name: 'PO_No', index: 'PO_No', align: 'Left', width: 100, hidden: true },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 60 },
            { name: 'POQty', index: 'POQty', align: 'right', width: 60, hidden: true },
            { name: 'ExtraQty', index: 'ExtraQty', align: 'right', width: 60, hidden: true },
            { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 60, hidden: true },
            { name: 'AlreadyRecvd', index: 'AlreadyRecvd', align: 'right', width: 60, hidden: true },
            { name: 'ToBeRecvdQty', index: 'ToBeRecvdQty', align: 'right', width: 40, hidden: true },
            { name: 'CurrRecv', index: 'CurrRecv', align: 'right', width: 60, formatter: TextCurrQty },
            { name: 'UOM', index: 'UOM', align: 'left', width: 30, },
            { name: 'Remark', index: 'Remark', align: 'left', width: 80, formatter: TextRemark },
            { name: 'Width', index: 'Width', align: 'right', width: 40, formatter: TextWidth },
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 30, formatter: ImgLotDetail },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },


            { name: 'Style', index: 'Style', align: 'left', width: 70, },
            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },

            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'QualityId', index: 'FabricId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'StyleId', index: 'StyleId', hidden: true },
            { name: 'UniqueId', index: 'UniqueId', hidden: true },
            { name: 'ExtraReason', index: 'ExtraReason', hidden: true },
            { name: 'FreshQty', index: 'FreshQty', hidden: true },
            { name: 'FreeOfCost', index: 'FreeOfCost', hidden: true },
            { name: 'FreeOfCostDebitNoteno', index: 'FreeOfCostDebitNoteno', hidden: true },
            { name: 'FreeOfCostDebitNoteDate', index: 'FreeOfCostDebitNoteDate', hidden: true },
            { name: 'DebitQty', index: 'DebitQty', hidden: true },
            { name: 'DebitReturn', index: 'DebitReturn', hidden: true },
            { name: 'DebitChallanNo', index: 'DebitChallanNo', hidden: true },
            { name: 'DebitChallanDate', index: 'DebitChallanDate', hidden: true },
            { name: 'DebitNoteNo', index: 'DebitNoteNo', hidden: true },
            { name: 'DebitNoteDate', index: 'DebitNoteDate', hidden: true },
            { name: 'CutandWaste', index: 'CutandWaste', hidden: true },
            { name: 'CutandWasteReturn', index: 'CutandWasteReturn', hidden: true },
            { name: 'CutandWasteChallanNo', index: 'CutandWasteChallanNo', hidden: true },
            { name: 'CutandWasteChallanDate', index: 'CutandWasteChallanDate', hidden: true },
            { name: 'CutandWasteDebitNoteNo', index: 'CutandWasteDebitNoteNo', hidden: true },
            { name: 'CutandWasteDebitNoteDate', index: 'CutandWasteDebitNoteDate', hidden: true },
            { name: 'CheckGSTType', index: 'CheckGSTType', hidden: true },
            { name: 'GrossQty', index: 'GrossQty', hidden: true },
            { name: 'NetQty', index: 'NetQty', hidden: true },
            { name: 'HSNCode', index: 'HSNCode', hidden: true },
            { name: 'SACCode', index: 'SACCode', hidden: true },

            { name: 'CurrConv', index: 'CurrConv', hidden: true },
            { name: 'ExeRate', index: 'ExeRate', hidden: true },
            { name: 'CurrRate', index: 'CurrRate', hidden: true },
            { name: 'CurrValue', index: 'CurrValue', hidden: true },
            { name: 'RateINR', index: 'RateINR', hidden: true },

            { name: 'GSTPer', index: 'GSTPer', hidden: true },
            { name: 'CGST', index: 'CGST', hidden: true },
            { name: 'SGST', index: 'SGST', hidden: true },
            { name: 'IGST', index: 'IGST', hidden: true },
            { name: 'TaxablePer', index: 'TaxablePer', hidden: true },
            { name: 'OthtaxAmt', index: 'OthtaxAmt', hidden: true },
            { name: 'totalTaxableAmt', index: 'totalTaxableAmt', hidden: true },
            { name: 'OthNonTaxableAmt', index: 'OthNonTaxableAmt', hidden: true },
            { name: 'RoundOff', index: 'RoundOff', hidden: true },
            { name: 'Discount', index: 'Discount', hidden: true },
            { name: 'InvAmt', index: 'InvAmt', hidden: true },
            { name: 'ProcessWF', index: 'ProcessWF', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },

            { name: 'Edp_no', index: 'Edp_no', hidden: true },
            { name: 'L_size', index: 'L_size', hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true },
            { name: 'Req_no', index: 'Req_no', hidden: true },
            { name: 'pounit', index: 'pounit', hidden: true },
            { name: 'PO_Id', index: 'PO_Id', hidden: true },
            { name: 'Remark', index: 'Remark', hidden: true },
            { name: 'lnkEdit', index: 'lnkEdit', align: 'right', width: 40, formatter: LnkEdit },
            { name: 'Grn_Id', index: 'Grn_Id', hidden: true },
            { name: 'WithFab', index: 'WithFab', hidden: true },
            { name: 'PurchaseTypeRowWise', index: 'PurchaseTypeRowWise', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true },

            { name: 'FQty_issue', index: 'FQty_issue', hidden: true },
            { name: 'AQty_issue', index: 'AQty_issue', hidden: true },
            { name: 'Emb_type', index: 'Emb_type', hidden: true },
            { name: 'Shrink_Per', index: 'Shrink_Per', hidden: true },
            { name: 'Category', index: 'Category', hidden: true },
            { name: 'WidthReq', index: 'WidthReq', hidden: true },
            { name: 'WithFabCheck', index: 'WithFabCheck', hidden: true },
            { name: 'WithAccCheck', index: 'WithAccCheck', hidden: true },
            { name: 'TCS_Per', index: 'TCS_Per', hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', hidden: true },
            { name: 'A_TaxableValue', index: 'A_TaxableValue', align: 'right', width: 40, hidden: true },
            { name: 'A_IGST_Per', index: 'A_IGST_Per', align: 'right', width: 40, hidden: true },
            { name: 'A_IGST_Amount', index: 'A_IGST_Amount', align: 'right', width: 40, hidden: true },


        ],
        height: 350,
        width: 1200,
        rowNum: 40000,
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
function TextCurrQty(cellvalue, options, rowObject) {
    var GRNType = $("#HGRNType").val();

    var strRet = '';

    strRet = '<input type="text" id="TxtCurrQty' + options.rowId + '" value="' + rowObject.CurrRecv + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeyup = "ChangeCurrQty(' + options.rowId + ',event);" title="' + rowObject.CurrRecv + '" ';

    if (GRNType != 'Ge')
        strRet += '  onblur="BlurCurrQty(' + options.rowId + ',event);"  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();">';
    else
        strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();">';
    return strRet;
}
function TextRemark(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtRemark' + options.rowId + '" value="' + rowObject.Remark + '" style="text-align:left;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += ' onfocus="OpenRemarkPopup(' + options.rowId + ');">';
    return strRet;
}
function TextWidth(cellvalue, options, rowObject) {
    var strRet = '';
    var WidthWise = ($('#ChkWidthWise').prop('checked') == true ? 1 : 0);
    var RecvAgainst = $('#DDLRecvdAgainst').find('option:selected').val();

    //No Disabled  Discussed By Pawan sir /Dillip

    //var CSSDisabled = "";

    //if (WidthWise == 1 || RecvAgainst == 'Issue Challan') {
    //    CSSDisabled = "disabled='disabled'";
    //}

    strRet = '<input type="text" id="txtwidth' + options.rowId + '" value="' + rowObject.Width + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeyup="ChangeKeyUp(' + options.rowId + ',event);" onkeypress="return restrictInput(this, event,  digitsOnly,3);" onclick="select();" >';
    return strRet;
}
function LnkEdit(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0)" id="AlnkEdit' + options.rowId + '" onclick="OpenEdit(this,' + options.rowId + ')">Edit</a>';
}
function lnkBreakGRN(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0)" id="AlnkBreakGRN' + options.rowId + '" onclick="OpenGRN_Breakup(this,' + options.rowId + ')">Break</a>';
}

//function lnkBale(cellvalue, options, rowObject) {
//    return '<a href="javascript:void(0)" id="lnkBale' + options.rowId + '" onclick="OpenBale_Breakup(this,' + options.rowId + ')">Bale</a>';
//}

function BindGRNGroupedGrid(FabricType, GRN_No, GroupType) {
    var BreakGRNPer = $("#HBreakGRNPer").val();

    var GenerealHideCol = false;
    var BOHideCol = true;
    var EditMode = true;
    var GRNType = $("#HGRNType").val();
    var Compcode = $("#HCompcode").val();
    var Knits_Flag = $("#HKnits_Flag").val();
    var Mattype = $("#HMatType").val();
    var PONos = '';
    if (GRNType != 'Ge') {
        PONos = GetSelectedItemfromDropDown('DVPONO');
    }
    else {
        BOHideCol = false;
        GenerealHideCol = true;
    }

    var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();
    var ChkWithoutBalOpen = ($('#ChkWithoutBalOpen').prop('checked') == true ? 1 : 0);
    var PurchaseStatus = $('#DDLPurchaseStatus').find('option:selected').val();
    var WidthWise = ($('#ChkWidthWise').prop('checked') == true ? 1 : 0);
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    if (GRN_No != '' && BreakGRNPer != 0) {
        EditMode = false;
    }



    //<img src="/Assets/aspnet_client/system_web/4_0_30319/crystalreportviewers13/js/crviewer/images/rightTriangle.gif"/>
    $('#GrdGRNGrouped').jqGrid('GridUnload');
    $("#GrdGRNGrouped").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: Compcode, PO_Nos: PONos, Knits_Flag: Knits_Flag, MatType: Mattype, GRN_No: GRN_No, GroupType: GroupType,
            RecvdAgainst: RecvdAgainst, GRNType: GRNType, ChkWithoutBalOpen: ChkWithoutBalOpen,
            PurchaseStatus: PurchaseStatus, WidthWise: WidthWise, PurchaseType: PurchaseType
        },//'Bale No.',
        colNames: [ '<span onclick="MoveRight();">PO Number</span>'
            , 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Rate', 'PO. Qty.', 'Extra Qty', 'Total Required'
            , 'Already Recvd Qty', 'To Be Recvd Qty', 'Current Receiving</br><input type="checkbox" id="ChkCurrQty" onclick="CheckCurrQty(event,this)" />', 'UOM', 'Remarks', 'Width'
            , 'Buyer', 'Style'
            , '<span onclick="MoveLeft();">Key Number </span> ','Lot Details'
            , '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', 'Break', '',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
          //  { name: 'BaleNo', index: 'BaleNo', align: 'right', width: 40, formatter: lnkBale },
            { name: 'PO_No', index: 'PO_No', align: 'Left', width: 100, hidden: GenerealHideCol },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 60 },
            { name: 'POQty', index: 'POQty', align: 'right', width: 60, hidden: GenerealHideCol },
            { name: 'ExtraQty', index: 'ExtraQty', align: 'right', width: 60, hidden: GenerealHideCol },
            { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 60, hidden: GenerealHideCol },
            { name: 'AlreadyRecvd', index: 'AlreadyRecvd', align: 'right', width: 60, hidden: GenerealHideCol },
            { name: 'ToBeRecvdQty', index: 'ToBeRecvdQty', align: 'right', width: 40, hidden: GenerealHideCol },
            { name: 'CurrRecv', index: 'CurrRecv', align: 'right', width: 60, formatter: TextCurrQty },
            { name: 'UOM', index: 'UOM', align: 'left', width: 30, },
            { name: 'Remark', index: 'Remark', align: 'left', width: 80, formatter: TextRemark },
            { name: 'Width', index: 'Width', align: 'right', width: 40, formatter: TextWidth },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
            { name: 'Style', index: 'Style', align: 'left', width: 70, },
            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 30, formatter: ImgLotDetail },

            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'QualityId', index: 'FabricId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'StyleId', index: 'StyleId', hidden: true },
            { name: 'UniqueId', index: 'UniqueId', hidden: true },


            { name: 'ExtraReason', index: 'ExtraReason', hidden: true },
            { name: 'FreshQty', index: 'FreshQty', hidden: true },
            { name: 'FreeOfCost', index: 'FreeOfCost', hidden: true },
            { name: 'FreeOfCostDebitNoteno', index: 'FreeOfCostDebitNoteno', hidden: true },
            { name: 'FreeOfCostDebitNoteDate', index: 'FreeOfCostDebitNoteDate', hidden: true },
            { name: 'DebitQty', index: 'DebitQty', hidden: true },
            { name: 'DebitReturn', index: 'DebitReturn', hidden: true },
            { name: 'DebitChallanNo', index: 'DebitChallanNo', hidden: true },
            { name: 'DebitChallanDate', index: 'DebitChallanDate', hidden: true },
            { name: 'DebitNoteNo', index: 'DebitNoteNo', hidden: true },
            { name: 'DebitNoteDate', index: 'DebitNoteDate', hidden: true },
            { name: 'CutandWaste', index: 'CutandWaste', hidden: true },
            { name: 'CutandWasteReturn', index: 'CutandWasteReturn', hidden: true },
            { name: 'CutandWasteChallanNo', index: 'CutandWasteChallanNo', hidden: true },
            { name: 'CutandWasteChallanDate', index: 'CutandWasteChallanDate', hidden: true },
            { name: 'CutandWasteDebitNoteNo', index: 'CutandWasteDebitNoteNo', hidden: true },
            { name: 'CutandWasteDebitNoteDate', index: 'CutandWasteDebitNoteDate', hidden: true },

            { name: 'CheckGSTType', index: 'CheckGSTType', hidden: true },
            { name: 'GrossQty', index: 'GrossQty', hidden: true },
            { name: 'NetQty', index: 'NetQty', hidden: true },
            { name: 'HSNCode', index: 'HSNCode', hidden: true },
            { name: 'SACCode', index: 'SACCode', hidden: true },
            { name: 'CurrConv', index: 'CurrConv', hidden: true },
            { name: 'ExeRate', index: 'ExeRate', hidden: true },
            { name: 'CurrRate', index: 'CurrRate', hidden: true },
            { name: 'CurrValue', index: 'CurrValue', hidden: true },
            { name: 'RateINR', index: 'RateINR', hidden: true },
            { name: 'GSTPer', index: 'GSTPer', hidden: true },
            { name: 'CGST', index: 'CGST', hidden: true },
            { name: 'SGST', index: 'SGST', hidden: true },
            { name: 'IGST', index: 'IGST', hidden: true },
            { name: 'TaxablePer', index: 'TaxablePer', hidden: true },
            { name: 'OthtaxAmt', index: 'OthtaxAmt', hidden: true },
            { name: 'totalTaxableAmt', index: 'totalTaxableAmt', hidden: true },
            { name: 'OthNonTaxableAmt', index: 'OthNonTaxableAmt', hidden: true },
            { name: 'RoundOff', index: 'RoundOff', hidden: true },
            { name: 'Discount', index: 'Discount', hidden: true },
            { name: 'InvAmt', index: 'InvAmt', hidden: true },
            { name: 'ProcessWF', index: 'ProcessWF', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },

            { name: 'Edp_no', index: 'Edp_no', hidden: true },
            { name: 'L_size', index: 'L_size', hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true },
            { name: 'Req_no', index: 'Req_no', hidden: true },
            { name: 'pounit', index: 'pounit', hidden: true },
            { name: 'PO_Id', index: 'PO_Id', hidden: true },
            { name: 'Remark', index: 'Remark', hidden: true },
            { name: 'lnkEdit', index: 'lnkEdit', align: 'right', width: 40, formatter: LnkEdit, hidden: BOHideCol },
            { name: 'Grn_Id', index: 'Grn_Id', hidden: true },
            { name: 'WithFab', index: 'WithFab', hidden: true },
            { name: 'PurchaseTypeRowWise', index: 'PurchaseTypeRowWise', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true },

            { name: 'FQty_issue', index: 'FQty_issue', hidden: true },
            { name: 'AQty_issue', index: 'AQty_issue', hidden: true },
            { name: 'Emb_type', index: 'Emb_type', hidden: true },
            { name: 'Shrink_Per', index: 'Shrink_Per', hidden: true },
            { name: 'Category', index: 'Category', hidden: true },
            { name: 'lnkBreakGRN', index: 'lnkBreakGRN', align: 'right', width: 40, formatter: lnkBreakGRN, hidden: EditMode },
            { name: 'WidthReq', index: 'WidthReq', hidden: true },

            { name: 'OldFabricId', index: 'OldFabricId', jsonmap: 'FabricId', hidden: true },
            { name: 'OldPrintId', index: 'OldPrintId', jsonmap: 'PrintId', hidden: true },
            { name: 'OldColourId', index: 'OldColourId', jsonmap: 'ColourId', hidden: true },
            { name: 'OldQualityId', index: 'OldQualityId', jsonmap: 'QualityId', hidden: true },
            { name: 'OldBuyerId', index: 'OldBuyerId', jsonmap: 'BuyerId', hidden: true },
            { name: 'OldStyleId', index: 'OldStyleId', jsonmap: 'StyleId', hidden: true },
            { name: 'OldProcess', index: 'OldProcess', jsonmap: 'Process', hidden: true },
            { name: 'OldUOMId', index: 'OldUOMId', jsonmap: 'UOMId', hidden: true },
            { name: 'OldPurchaseTypeRowWise', index: 'OldPurchaseTypeRowWise', jsonmap: 'PurchaseTypeRowWise', hidden: true },
            { name: 'OldWidth', index: 'OldWidth', jsonmap: 'Width', hidden: true },
            { name: 'OldProcessWF', index: 'OldProcessWF', jsonmap: 'ProcessWF', hidden: true },
            { name: 'OldKey_number', index: 'OldKey_number', jsonmap: 'Key_number', hidden: true },
            { name: 'WithFabCheck', index: 'WithFabCheck', hidden: true },
            { name: 'WithAccCheck', index: 'WithAccCheck', hidden: true },
            { name: 'TCS_Per', index: 'TCS_Per', align: 'right', width: 40, hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', align: 'right', width: 40, hidden: true },

            { name: 'A_TaxableValue', index: 'A_TaxableValue', align: 'right', width: 40, hidden: true },
            { name: 'A_IGST_Per', index: 'A_IGST_Per', align: 'right', width: 40, hidden: true },
            { name: 'A_IGST_Amount', index: 'A_IGST_Amount', align: 'right', width: 40, hidden: true },

        ],

        height: 350,
        width: 1200,
        rowNum: 20000,
        rowList: [1000, 2000, 3000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        resizeStop: function () {
            //var $grid = $(this.bDiv).find('>div:first>table.ui-jqgrid-btable:first'),
            //    shrinkToFit = $grid.jqGrid('getGridParam', 'shrinkToFit');

            //$grid.jqGrid('setGridWidth', this.newWidth, shrinkToFit);
        },
        loadComplete: function () {
            GetTotalQty();
            GetTotalInvoiceAmt();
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
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var TotatQty = 0;
    var ChallanNo = $('#LblChallanNo').text();
    var CurrFabID = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'FabricId');
    var CurrPrintID = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'PrintId');
    var CurrQualityID = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'QualityId');
    var CurrColorID = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'ColourId');
    var CurrStyleId = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'StyleId');
    var CurrKey_Number = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'Key_number');

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var FabID = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'FabricId');
        var PrintID = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'PrintId');
        var QualityID = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'QualityId');
        var ColorID = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'ColourId');
        var StyleId = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'StyleId');
        var Key_Number = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'Key_number');
        var RowwiseQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CurrRecv');

        if (CurrFabID == FabID && CurrPrintID == PrintID && CurrColorID == ColorID && CurrQualityID == QualityID && CurrStyleId == StyleId && CurrKey_Number == Key_Number) {
            TotatQty += parseFloat(RowwiseQty);
        }
    }

    if (TotatQty == 0) {
        alert('Please enter Qty to Decide Lot !');
        return;
    }

    var FabID = CurrFabID;
    var PrintID = CurrPrintID;
    var ColorID = CurrColorID;
    var QualityID = CurrQualityID;
    var KeyNo = CurrKey_Number;
    var StyleId = CurrStyleId;

    var url = '/Issue/LotIssue?PopupEnable=1&FabricId=' + FabID +
        '&PrintId=' + PrintID +
        '&ColorId=' + ColorID +
        '&QualityId=' + QualityID +
        '&Qty=' + TotatQty +
        '&StyleId=' + StyleId +
        '&KeyNo=' + KeyNo +
        '&ChallanNo=' + ChallanNo +
        '&MatType=' + 'F' +
        '&FormType=' + 'GRN';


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



function BindGRNDetailGrid(FabricType, GRN_No) {
    var GRNType = $("#HGRNType").val();
    var Compcode = $("#HCompcode").val();
    var Knits_Flag = $("#HKnits_Flag").val();
    var Mattype = $("#HMatType").val();
    var PONos = '';
    if (GRNType != 'Ge')
        PONos = GetSelectedItemfromDropDown('DVPONO');

    var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();
    var ChkWithoutBalOpen = ($('#ChkWithoutBalOpen').prop('checked') == true ? 1 : 0);
    var PurchaseStatus = $('#DDLPurchaseStatus').find('option:selected').val();
    var WidthWise = ($('#ChkWidthWise').prop('checked') == true ? 1 : 0);
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

    $('#GrdGRNDetail').jqGrid('GridUnload');
    $("#GrdGRNDetail").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: Compcode, PO_Nos: PONos, Knits_Flag: Knits_Flag, MatType: Mattype, GRN_No: GRN_No, GroupType: "1",
            RecvdAgainst: RecvdAgainst, GRNType: GRNType, ChkWithoutBalOpen: ChkWithoutBalOpen,
            PurchaseStatus: PurchaseStatus, WidthWise: WidthWise, PurchaseType: PurchaseType
        },
        colNames: ['PO Number', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Rate', 'PO. Qty.', 'Extra Qty', 'Total Required'
            , 'Already Recvd Qty', 'To Be Recvd Qty', 'Current Receiving', 'UOM', 'Remarks', 'Buyer', 'Style', 'Key Number', 'Width', '', ''
            , '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'PO_No', index: 'PO_No', align: 'Left', width: 100 },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 60 },
            { name: 'POQty', index: 'POQty', align: 'right', width: 60 },
            { name: 'ExtraQty', index: 'ExtraQty', align: 'right', width: 60 },
            { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 60 },
            { name: 'AlreadyRecvd', index: 'AlreadyRecvd', align: 'right', width: 60 },
            { name: 'ToBeRecvdQty', index: 'ToBeRecvdQty', align: 'right', width: 40 },
            { name: 'CurrRecv', index: 'CurrRecv', align: 'right', width: 40 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 30, },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 80 },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
            { name: 'Style', index: 'Style', align: 'left', width: 70, },
            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },
            { name: 'Width', index: 'Width', align: 'right', width: 40, },
            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'QualityId', index: 'FabricId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'StyleId', index: 'StyleId', hidden: true },
            { name: 'UniqueId', index: 'UniqueId', hidden: true },
            { name: 'ExtraReason', index: 'ExtraReason', hidden: true },
            { name: 'FreshQty', index: 'FreshQty', hidden: true },
            { name: 'FreeOfCost', index: 'FreeOfCost', hidden: true },
            { name: 'FreeOfCostDebitNoteno', index: 'FreeOfCostDebitNoteno', hidden: true },
            { name: 'FreeOfCostDebitNoteDate', index: 'FreeOfCostDebitNoteDate', hidden: true },
            { name: 'DebitQty', index: 'DebitQty', hidden: true },
            { name: 'DebitReturn', index: 'DebitReturn', hidden: true },
            { name: 'DebitChallanNo', index: 'DebitChallanNo', hidden: true },
            { name: 'DebitChallanDate', index: 'DebitChallanDate', hidden: true },
            { name: 'DebitNoteNo', index: 'DebitNoteNo', hidden: true },
            { name: 'DebitNoteDate', index: 'DebitNoteDate', hidden: true },
            { name: 'CutandWaste', index: 'CutandWaste', hidden: true },
            { name: 'CutandWasteReturn', index: 'CutandWasteReturn', hidden: true },
            { name: 'CutandWasteChallanNo', index: 'CutandWasteChallanNo', hidden: true },
            { name: 'CutandWasteChallanDate', index: 'CutandWasteChallanDate', hidden: true },
            { name: 'CutandWasteDebitNoteNo', index: 'CutandWasteDebitNoteNo', hidden: true },
            { name: 'CutandWasteDebitNoteDate', index: 'CutandWasteDebitNoteDate', hidden: true },
            { name: 'CheckGSTType', index: 'CheckGSTType', hidden: true },
            { name: 'GrossQty', index: 'GrossQty', hidden: true },
            { name: 'NetQty', index: 'NetQty', hidden: true },
            { name: 'HSNCode', index: 'HSNCode', hidden: true },
            { name: 'SACCode', index: 'SACCode', hidden: true },
            { name: 'CurrConv', index: 'CurrConv', hidden: true },
            { name: 'ExeRate', index: 'ExeRate', hidden: true },
            { name: 'CurrRate', index: 'CurrRate', hidden: true },
            { name: 'CurrValue', index: 'CurrValue', hidden: true },
            { name: 'RateINR', index: 'RateINR', hidden: true },
            { name: 'GSTPer', index: 'GSTPer', hidden: true },
            { name: 'CGST', index: 'CGST', hidden: true },
            { name: 'SGST', index: 'SGST', hidden: true },
            { name: 'IGST', index: 'IGST', hidden: true },
            { name: 'TaxablePer', index: 'TaxablePer', hidden: true },
            { name: 'OthtaxAmt', index: 'OthtaxAmt', hidden: true },
            { name: 'totalTaxableAmt', index: 'totalTaxableAmt', hidden: true },
            { name: 'OthNonTaxableAmt', index: 'OthNonTaxableAmt', hidden: true },
            { name: 'RoundOff', index: 'RoundOff', hidden: true },
            { name: 'Discount', index: 'Discount', hidden: true },
            { name: 'InvAmt', index: 'InvAmt', hidden: true },
            { name: 'ProcessWF', index: 'ProcessWF', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'Edp_no', index: 'Edp_no', hidden: true },
            { name: 'L_size', index: 'L_size', hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true },
            { name: 'Req_no', index: 'Req_no', hidden: true },
            { name: 'pounit', index: 'pounit', hidden: true },
            { name: 'PO_Id', index: 'PO_Id', hidden: true },
            { name: 'Grn_Id', index: 'Grn_Id', hidden: true },
            { name: 'WithFab', index: 'WithFab', hidden: true },
            { name: 'PurchaseTypeRowWise', index: 'PurchaseTypeRowWise', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true },
            { name: 'FQty_issue', index: 'FQty_issue', hidden: true },
            { name: 'AQty_issue', index: 'AQty_issue', hidden: true },
            { name: 'Emb_type', index: 'Emb_type', hidden: true },
            { name: 'Shrink_Per', index: 'Shrink_Per', hidden: true },
            { name: 'Category', index: 'Category', hidden: true },
            { name: 'WidthReq', index: 'WidthReq', hidden: true },
            { name: 'WithFabCheck', index: 'WithFabCheck', hidden: true },
            { name: 'WithAccCheck', index: 'WithAccCheck', hidden: true },
            { name: 'TCS_Per', index: 'TCS_Per', align: 'right', width: 40, hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', align: 'right', width: 40, hidden: true },
        ],

        height: 350,
        width: 1200,
        rowNum: 20000,
        rowList: [1000, 2000, 3000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        resizeStop: function () {
            //var $grid = $(this.bDiv).find('>div:first>table.ui-jqgrid-btable:first'),
            //    shrinkToFit = $grid.jqGrid('getGridParam', 'shrinkToFit');

            //$grid.jqGrid('setGridWidth', this.newWidth, shrinkToFit);
        },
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
function ReplicateCurrQty(CurrGRow) {

    var idGroupDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();

    var CurrQty = parseFloat(($('#TxtCurrQty' + CurrGRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrGRow).val()));

    var CurrDRow = 0;


    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'UniqueId');
    var BeRecvdQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'ToBeRecvdQty'));


    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var ToBeRecvdQty = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'ToBeRecvdQty'));
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');

        if (UniqueId == DUniqueId) {
            if (CurrQty > 0) {
                if (ToBeRecvdQty >= CurrQty) {
                    $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', CurrQty);
                    CurrQty = 0;
                }
                else {
                    if (ToBeRecvdQty <= 0)
                        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', 0);
                    else {
                        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', ToBeRecvdQty);
                        CurrQty -= ToBeRecvdQty;
                    }
                }
            }
            else {
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', 0);
            }
        }
    }
}
function ReplicateGrossNetQty(CurrGRow) {

    var idGroupDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();

    var CurrQty = parseFloat(($('#TxtCurrQty' + CurrGRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrGRow).val()));
    var CurrDRow = 0;

    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'UniqueId');
    var BeRecvdQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'ToBeRecvdQty'));
    var GrossQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'GrossQty'));

    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];

        var ToBeRecvdQty = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'ToBeRecvdQty'));
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');
        var CurrRecv = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'CurrRecv'));

        if (UniqueId == DUniqueId) {

            if (CurrQty > 0) {
                var ProDataQty = CurrRecv / CurrQty;
                var CalQty = (ProDataQty * GrossQty).toFixed(4);

                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'GrossQty', CalQty);

            }
            else {
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'GrossQty', 0);
            }
        }
    }
}
function MoveRight() {
    var leftx = $(".DvPOdetail").offset();
    $('.DvPOdetail').animate({ scrollLeft: (leftx.left) + 200 }, 800);
}
function MoveLeft() {
    var leftx = $(".DvPOdetail").offset();
    $('.DvPOdetail').animate({ scrollLeft: (leftx.left) - 200 }, 800);
}
function OpenExtraPOpup(CurrRowNo) {
    var Grn_Qty = parseFloat($('#TxtCurrQty' + CurrRowNo).val());
    // var ExtraReason = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'ExtraReason');

    // var POQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'ToBeRecvdQty');
    var POQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'POQty');
    var AlreadyRecvd = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'AlreadyRecvd'));

    if (POQty < 0)
        POQty = 0;

    AlreadyRecvd += Grn_Qty;

    $('#TxtGRNQty').val(AlreadyRecvd);

    //if (ExtraReason == '') {
    //    $('#TxtFreshQty').val(Grn_Qty);
    //}
    //else {
    //    $('#TxtFreshQty').val(0);
    //}

    $('#TxtPOQty').val(POQty);
    $('#TxtTotalQty').val(Grn_Qty);
    $('#TxtPGrnNo').val($('#TxtGRNNO').val());
    $('#TxtPGrnDate').val($('#TxtGrnDate').val());

    var PoQty = parseFloat($('#TxtPOQty').val().trim() == '' ? '0' : $('#TxtPOQty').val());
    var GRNQty = parseFloat($('#TxtGRNQty').val().trim() == '' ? '0' : $('#TxtGRNQty').val());

    var ExtraQty = AlreadyRecvd - PoQty;

    $('#TxtExtraQty').val(ExtraQty.toFixed(2));
    $("#DlgExtrareceivingDetail").data('CurrRow', CurrRowNo);
    BindExtraControl(CurrRowNo);

    var CloseRequired = false;
    var AcceptCheck = 0;
    $("#DlgExtrareceivingDetail").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 780,
        height: 500,
        position: ['center', 'center'],
        title: 'Extra Qty Alert',
        beforeClose: function (event, ui) {
            if (AcceptCheck == 1)
                return true;
            else if (AcceptCheck == 0)
                $('#Lblmsg').text('Are you sure to close without save ?');
            else
                $('#Lblmsg').text('Are you sure to Reject ?');

            $("#DVConfirm").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                stack: true,
                width: 250,
                height: 120,
                position: ['center', 'center'],
                title: 'Warning',
                beforeClose: function (event, ui) {
                    ReplicateCurrQty(CurrRowNo);
                },
                buttons: {
                    "Yes": function () {

                        CloseRequired = true;
                        $('#DlgExtrareceivingDetail').dialog("close");
                        $('#DVConfirm').dialog("close");
                        RejectExtraQty(CurrRowNo);
                        // UpdateExtraDetail(CurrRowNo);                        
                        ReplicateCurrQty(CurrRowNo);
                        ReplicateExtraDetail(CurrRowNo);
                        ReplicateGrossNetQty(CurrRowNo);
                        return true;

                    },
                    "No": function () {
                        CloseRequired = false;
                        $('#DVConfirm').dialog("close");
                    }
                }, position: ['center', 'center']

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

            AcceptCheck = 0;

            return CloseRequired;
        },
        buttons: {
            "Accept": function () {
                if (ValidateExtraAccept() == false) {
                    return;
                }
                AcceptCheck = 1;
                $('#DlgExtrareceivingDetail').dialog("close");
                UpdateExtraDetail(CurrRowNo);
                ReplicateCurrQty(CurrRowNo);
                ReplicateExtraDetail(CurrRowNo);
                ReplicateGrossNetQty(CurrRowNo);
                return true;
            },
            "Reject": function () {
                AcceptCheck = 2;
                $('#DlgExtrareceivingDetail').dialog("close");

                return true;
            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function ReplicateExtraDetail(CurrRow) {

    var idGroupDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();
    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'UniqueId');

    var Reason = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'ExtraReason');
    var FreshQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'FreshQty');
    var FreeOfCost = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'FreeOfCost');
    var FreeOfCostDebitNoteno = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'FreeOfCostDebitNoteno');
    var FreeOfCostDebitNoteDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'FreeOfCostDebitNoteDate');

    var DebitQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'DebitQty');
    var DebitQtyReturn = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'DebitReturn');
    var DebitQtyDebitChallanNo = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'DebitChallanNo');
    var DebitDebitchallanDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'DebitChallanDate');
    var DebitDebitDebitNoteno = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'DebitNoteNo');
    var DebitDebitDebitNoteDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'DebitNoteDate');

    var CutWaste = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CutandWaste');
    var CutWasteReturn = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CutandWasteReturn');
    var CutWasteChallanNo = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CutandWasteChallanNo');
    var CutWasteDebitchallanDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CutandWasteChallanDate');
    var CutwasteDebitNoteno = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CutandWasteDebitNoteNo');
    var CutwasteDebitNoteDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CutandWasteDebitNoteDate');

    var CurrQty = parseFloat($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());

    var CurrDRow = 0;
    var TotUse = 0, CountUniqueItem = 0, TotalTobeQty = 0, HolDQty = CurrQty;


    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');

        if (UniqueId == DUniqueId && CurrQty > 0) {
            CountUniqueItem += 1;
            var ToBeRecvdQty = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'ToBeRecvdQty'));

            //if (ToBeRecvdQty <= 0)
            //    ToBeRecvdQty = CurrQty;



            if (ToBeRecvdQty >= CurrQty) {
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', CurrQty);
                CurrQty = 0;
                TotalTobeQty += CurrQty
            }
            else {
                if (ToBeRecvdQty <= 0) {
                    ToBeRecvdQty = CurrQty;
                    CurrQty = 0;
                }
                else {
                    CurrQty = CurrQty - ToBeRecvdQty;
                }
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', ToBeRecvdQty);
                TotalTobeQty += ToBeRecvdQty

            }

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ExtraReason', Reason);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'FreshQty', FreshQty);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'FreeOfCost', FreeOfCost);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'FreeOfCostDebitNoteno', FreeOfCostDebitNoteno);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'FreeOfCostDebitNoteDate', FreeOfCostDebitNoteDate);

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitQty', DebitQty);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitReturn', DebitQtyReturn);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitChallanNo', DebitQtyDebitChallanNo);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitChallanDate', DebitDebitchallanDate);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitNoteNo', DebitDebitDebitNoteno);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitNoteDate', DebitDebitDebitNoteDate);

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWaste', CutWaste);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteReturn', CutWasteReturn);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteChallanNo', CutWasteChallanNo);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteChallanDate', CutWasteDebitchallanDate);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteDebitNoteNo', CutwasteDebitNoteno);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteDebitNoteDate', CutwasteDebitNoteDate);

        }
    }

    //ProData Balancing

    var HolDQtyBal = HolDQty;

    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');
        if (UniqueId == DUniqueId && HolDQty > 0) {

            var ToBeRecvdQty = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'ToBeRecvdQty'));

            //if (ToBeRecvdQty <= 0) {
            //    ToBeRecvdQty = HolDQty;
            //    HolDQty = 0;
            //}

            var CurrRecv = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'CurrRecv'));

            //  var PropQty = HolDQty / TotalTobeQty;
            var PropQty = 0;

            var ExtraPropQty = (HolDQty - TotalTobeQty).toFixed(4);

            if (TotalTobeQty > 0) {
                PropQty = ToBeRecvdQty / TotalTobeQty;
            }

            var CurrPropQty = (CurrRecv + (ExtraPropQty * PropQty)).toFixed(4);
            TotUse += parseFloat(CurrPropQty);

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', CurrPropQty);
        }
    }



    //  After Balancing if found Some Bal

    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');
        if (UniqueId == DUniqueId && HolDQtyBal > 0) {
            var CurrRecv = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'CurrRecv'));
            var ToCurrQty = 0;

            if (TotUse > HolDQtyBal)
                ToCurrQty = CurrRecv - parseFloat(TotUse - HolDQtyBal);
            else
                ToCurrQty = CurrRecv + parseFloat(HolDQtyBal - TotUse);

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', ToCurrQty.toFixed(4));
            break;
        }
    }


}
function BindExtraControl(CurrRowNo) {
    var ExtraQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'ExtraQty');
    var ExtraReason = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'ExtraReason');
    var FreshQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'FreshQty');
    var FreeOfCost = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'FreeOfCost');
    var FreeOfCostDebitNoteno = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'FreeOfCostDebitNoteno');
    var FreeOfCostDebitNoteDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'FreeOfCostDebitNoteDate');
    var DebitQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'DebitQty');
    var DebitReturn = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'DebitReturn');
    var DebitChallanNo = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'DebitChallanNo');
    var DebitChallanDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'DebitChallanDate');
    var DebitNoteNo = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'DebitNoteNo');
    var DebitNoteDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'DebitNoteDate');
    var CutandWaste = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'CutandWaste');
    var CutandWasteReturn = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'CutandWasteReturn');
    var CutandWasteChallanNo = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'CutandWasteChallanNo');
    var CutandWasteChallanDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'CutandWasteChallanDate');
    var CutandWasteDebitNoteNo = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'CutandWasteDebitNoteNo');
    var CutandWasteDebitNoteDate = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'CutandWasteDebitNoteDate');
    var Grn_Qty = parseFloat($('#TxtCurrQty' + CurrRowNo).val());
    if ((CutandWaste == 0 || CutandWaste == '') && (FreeOfCost == 0 || FreeOfCost == '') && (DebitQty == 0 || DebitQty == '')) {
        $('#TxtFreshQty').val(Grn_Qty);
    }

    // $('#TxtExtraQty').val(ExtraQty);
    $('#DDLReason').val(ExtraReason).find('option:selected');
    $('#TxtFreshQty').val(FreshQty);
    $('#TxtFreeOfCost').val(FreeOfCost);
    $('#TxtFreeOfCostDebitNoteno').val(FreeOfCostDebitNoteno);
    $('#TxtFreeOfCostDebitNoteDate').val(FreeOfCostDebitNoteDate);
    $('#TxtDebitQty').val(DebitQty);
    $('#DDLDebitQtyReturn').val(DebitReturn).find('option:selected');
    $('#DDLDebitQtyDebitChallanNo').val(DebitChallanNo).find('option:selected');
    $('#TxtDebitDebitchallanDate').val(DebitChallanDate);
    $('#TxtDebitDebitDebitNoteno').val(DebitNoteNo);
    $('#TxtDebitDebitDebitNoteDate').val(DebitNoteDate);
    $('#TxtCutWaste').val(CutandWaste);
    $('#DDLCutWasteReturn').val(CutandWasteReturn).find('option:selected');
    $('#DDLCutWasteChallanNo').val(CutandWasteChallanNo).find('option:selected');
    $('#TxtCutWasteDebitchallanDate').val(CutandWasteChallanDate);
    $('#TxtCutwasteDebitNoteno').val(CutandWasteDebitNoteNo);
    $('#TxtCutwasteDebitNoteDate').val(CutandWasteDebitNoteDate);

}
function RejectExtraQty(CurrRowNo) {
    var ToBeRecvdQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'ToBeRecvdQty');
    $('#TxtCurrQty' + CurrRowNo).val(ToBeRecvdQty);

    $('#GrdGRNGrouped').jqGrid('setCell', CurrRowNo, 'GrossQty', ToBeRecvdQty);

    $('#TxtExtraQty').val(0);
    $('#DDLReason').val(0).find('option:selected');
    $('#TxtFreshQty').val(ToBeRecvdQty);
    $('#TxtFreeOfCost').val(0);
    $('#TxtFreeOfCostDebitNoteno').val(' ');
    $('#TxtFreeOfCostDebitNoteDate').val(' ');
    $('#TxtDebitQty').val(0);
    $('#DDLDebitQtyReturn').val('No').find('option:selected');
    $('#DDLDebitQtyDebitChallanNo').val(0).find('option:selected');
    $('#TxtDebitDebitchallanDate').val(' ');
    $('#TxtDebitDebitDebitNoteno').val(' ');
    $('#TxtDebitDebitDebitNoteDate').val(' ');
    $('#TxtCutWaste').val(0);
    $('#DDLCutWasteReturn').val('No').find('option:selected');
    $('#DDLCutWasteChallanNo').val(0).find('option:selected');
    $('#TxtCutWasteDebitchallanDate').val(' ');
    $('#TxtCutwasteDebitNoteno').val(' ');
    $('#TxtCutwasteDebitNoteDate').val(' ');

    UpdateExtraDetail(CurrRowNo);

    GetTotalQty();
    GetTotalInvoiceAmt();
}
function BindExtraReason() {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindExtraReason",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLReason').html('');

                $('#DDLReason').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLReason').append($("<option></option>").attr("value", this.DataValue).text(this.DataValue));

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

    // if (character == '.')
    //  return false;

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //var count = (myfield.value.toString().match(/./g) || []).length;
    //if (count > 1 && character == '.')
    //    return false;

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
function restrictInputDig(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //var count = (myfield.value.toString().match(/./g) || []).length;
    //if (count > 1 && character == '.')
    //    return false;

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
var EnterEv = 0;
function BlurCurrQty(CurrGRow, event) {
    var CurrQty = parseFloat(($('#TxtCurrQty' + CurrGRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrGRow).val()));
    var BeRecvdQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'ToBeRecvdQty'));
    var PurchaseStatus = $('#DDLPurchaseStatus').find('option:selected').val();

    if (CurrQty > BeRecvdQty) {
        if (PurchaseStatus == 1 || PurchaseStatus == 2 || PurchaseStatus == 3) {
            alert('Can`t enter more than To Be Rec. Qty. in this type of GRN..');
            $('#TxtCurrQty' + CurrGRow).val(BeRecvdQty);

        }
        else if (event.type === 'blur' && EnterEv == 0) {
            OpenExtraPOpup(CurrGRow);
        }
    }
    else {
        ResetExtraField(CurrGRow);
    }
    if ($("#BtnSave").val() !== 'Update') {
        $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'GrossQty', CurrQty);
    }
    GetTotalInvoiceAmt();

    ReplicateGrossNetQty(CurrGRow);

}
function ChangeCurrQty(CurrGRow, event) {
    var CurrQty = parseFloat(($('#TxtCurrQty' + CurrGRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrGRow).val()));
    var BeRecvdQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'ToBeRecvdQty'));

    var GRNType = $("#HGRNType").val();

    if (event.keyCode == 40) {
        $('#TxtCurrQty' + (CurrGRow + 1)).focus();
    }
    if (event.keyCode == 38) {
        $('#TxtCurrQty' + (CurrGRow - 1)).focus();
    }

    if (event.keyCode === 13) {
        EnterEv = 1;
        var ProcessCheck = "EMB.Y/D";

        var Process = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'Process');
        if (Process.indexOf(ProcessCheck) > -1) {
            $('#TrEmbQty').show();
        }
        else {
            $('#TrEmbQty').hide();
        }
        if (CurrQty > 0) {
            GSTDetail(CurrGRow);

            if (GRNType != 'Ge') {
                if (CurrQty > BeRecvdQty) {
                    OpenExtraPOpup(CurrGRow);
                }
            }

        }
    }
    else {
        EnterEv = 0;
    }
    // alert(event.keyCode)

    //  if (GRNType != 'Ge') {
    if (event.keyCode == 113) {
        EnterEv = 1;
        OpenExtraPOpup(CurrGRow);
    }
    //  }

    var idGroupDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();

    var CurrDRow = 0;


    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'UniqueId');
    var BeRecvdQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'ToBeRecvdQty'));


    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var ToBeRecvdQty = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'ToBeRecvdQty'));
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');


        if (UniqueId == DUniqueId) {

            if (ToBeRecvdQty > CurrQty)
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', CurrQty);
            else {
                if (ToBeRecvdQty < 0) {
                    $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', CurrQty);
                }
                else {
                    $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', ToBeRecvdQty);
                }

                CurrQty -= ToBeRecvdQty;
            }
        }
    }

    ReplicateCurrQty(CurrGRow);

    GetTotalQty();
    GetTotalInvoiceAmt();
    //$('#TxtDiscount').trigger('blur');

    var TotalValue = parseFloat($('#TxtCurrValue').val().trim() == '' ? '0' : $('#TxtCurrValue').val());
    var DiscPer = parseFloat($('#TxtDiscount').val().trim() == '' ? '0' : $('#TxtDiscount').val());
    var CalDisc = (TotalValue * (DiscPer / 100));
    $('#TxtDiscountTotal').val(CalDisc.toFixed(4));

}
function OpenRemarkPopup(CurrGRow) {
    $('#TxtItemWiseRemarks').val($('#TxtRemark' + CurrGRow).val());

    $("#DvItemWiseRemarks").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 445,
        height: 265,
        position: ['center', 'center'],
        title: 'Item wise Remark',
        close: function (ev, ui) {
            ReplicateRemark(CurrGRow);
        },
        buttons: {
            "Ok": function () {
                $('#TxtRemark' + CurrGRow).val($('#TxtItemWiseRemarks').val());
                ReplicateRemark(CurrGRow);
                $('#DvItemWiseRemarks').dialog("close");
            },
            "Cancel": function () {
                $('#DvItemWiseRemarks').dialog("close");
                return false;
            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    setTimeout(function () {
        $('#TxtItemWiseRemarks').focus();
    }, 500)

}
function ReplicateRemark(CurrGRow) {
    var idGroupDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();
    var CurrDRow = 0;

    var GRemark = $('#TxtRemark' + CurrGRow).val();
    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'UniqueId');

    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');

        if (UniqueId == DUniqueId) {
            if (GRemark != '')
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'Remarks', GRemark);
            else
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'Remarks', ' ');
        }
    }
}
function BindTaxableTotal() {
    var GSTPer = 0, TaxableAmt = 0;

    GSTPer = $('#DDLTaxablePer').find('option:selected').val();
    TaxableAmt = ($('#TxtOthtaxAmt').val() == '' ? '0' : $('#TxtOthtaxAmt').val());

    var TotalAmt = parseFloat(TaxableAmt) + parseFloat((TaxableAmt * GSTPer) / 100);

    $('#TxttotalTaxableAmt').val(TotalAmt);

    CalTotalAmt();
}
var ImportCheck = 0;
function GSTDetail(CurrGRow) {
    ResetGSTCtrl();

    var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
    //if (PurchaseType == 1)
    //    $('#TxtCurrRate').prop('disabled', false);
    //else
    //    $('#TxtCurrRate').prop('disabled', true);

    if (PurchaseType == 1) {
        $('#TxtCurrRate').prop('disabled', false);
        $(".AssIGST").show();
    }
    else {
        $('#TxtCurrRate').prop('disabled', true);
        $(".AssIGST").hide();
    }

    BindGSTPopup(CurrGRow);

    $("#DlgGSTDetail").data('CurrRow', CurrGRow);
    BindTaxableTotal();

    var Ret = true;

    $("#DlgGSTDetail").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 'auto',
        height: 630,
        position: ['center', 'center'],
        title: 'GST Detail',
        //beforeClose: function (event, ui) {

        //},
        buttons: {
            //Import IGSt Remove  from this Place By pawan sir mere pass jagah nahi tha isliye yaha lagaya tha..
            //"Import": function () {
            //    if (ImportCheck == 0) {
            //        BindIGSTBreakUp('');
            //        ImportCheck = 1;
            //    }
            //    else {
            //        $("#TblIGSBreakup").hide();
            //        $('#DlgGSTDetail').dialog('option', 'width', 'auto');
            //        ImportCheck = 0;
            //    }
            //},          
            "Save": function () {
                if (AssignGSTDetailIntoGrid(CurrGRow) == false)
                    return;

                $('#DlgGSTDetail').dialog("close");
                return true;
            },
            "Cancel": function () {
                $('#DlgGSTDetail').dialog("close");
                return true;
            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("display", "none");

}
function BindGSTPopup(CurrGRow) {

    var CurrQty = parseFloat(($('#TxtCurrQty' + CurrGRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrGRow).val()));

    var GrossQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'GrossQty'));

    if ($("#BtnSave").val() != 'Update') {
        if (GrossQty == 0 || GrossQty < CurrQty) {
            $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'GrossQty', CurrQty);
        }
    }


    var CheckGSTType = $("#GrdGRNGrouped").jqGrid('getCell', CurrGRow, 'CheckGSTType');
    GrossQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'GrossQty');
    var NetQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'NetQty');
    var HSNCode = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'HSNCode');
    var SACCode = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'SACCode');
    var Rate = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'Rate');

    var GSTPer = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'GSTPer');
    var CGST = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'CGST');
    var SGST = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'SGST');
    var IGST = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'IGST');
    var TaxablePer = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'TaxablePer');
    var OthtaxAmt = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'OthtaxAmt');
    var totalTaxableAmt = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'totalTaxableAmt');
    var OthNonTaxableAmt = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'OthNonTaxableAmt');
    var RoundOff = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'RoundOff');
    var Discount = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'Discount');
    var InvAmt = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'InvAmt');


    var CurrConv = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'CurrConv');
    var ExeRate = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'ExeRate');
    var CurrRate = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'CurrRate');
    var CurrValue = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'CurrValue');
    var RateINR = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'RateINR');
    var Emb_type = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'Emb_type');
    var TCS_Per = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'TCS_Per');
    var TCS_Value = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'TCS_Value');

    var A_TaxableValue = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'A_TaxableValue');
    var A_IGST_Per = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'A_IGST_Per');
    var A_IGST_Amount = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'A_IGST_Amount');
    

    //  var PORate = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'Rate');
    // var ImportGSTstr = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'ImportGSTstr');
    // var GrossQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'GrossQty');

    //   $('#TxtCurrRate').val(PORate);
    // $('#TxtRateINR').val(PORate);
    // $("#TxtGrossQty").val(GrossQty);
    if (Emb_type == 1) {
        $('#LblGrossQty').text('Emb. Qty');
    }
    else {
        $('#LblGrossQty').text('Gross Qty');
    }

    $('#TxtGrossQty').val(GrossQty);
    $('#TxtNetQty').val(NetQty);
    $('#TxtHSNCode').val(HSNCode);
    $('#TxtSACCode').val(SACCode);
    $('#DDLGSTPer').val(GSTPer).find('option:selected');
    $('#TxtCGST').val(CGST);
    $('#TxtSGST').val(SGST);
    $('#TxtIGST').val(IGST);
    $('#DDLTaxablePer').val(TaxablePer).find('option:selected');
    $('#TxtOthtaxAmt').val(OthtaxAmt);
    $('#TxttotalTaxableAmt').val(totalTaxableAmt);
    $('#TxtOthNonTaxableAmt').val(OthNonTaxableAmt);
    $('#TxtRoundOff').val(RoundOff);
    $('#TxtDiscount').val(Discount);
    $('#TxtInvAmt').val(InvAmt);

    $('#DDLCurrencyConv').val(CurrConv).find('option:selected');
    $('#TxtExeRate').val(ExeRate);
    $('#TxtCurrRate').val(CurrRate);
    $('#TxtCurrValue').val(CurrValue);

    if (ExeRate == 0) {
        $('#TxtRateINR').val(CurrRate);
    }
    else
        $('#TxtRateINR').val(RateINR);

    $('#TxtTCSPer').val(TCS_Per);
    $('#TxtTotalTCS').val(TCS_Value);


    $('#txtAssTaxableValue').val(A_TaxableValue);
    $('#DDLAssIGSTPer').val(A_IGST_Per).find('option:selected');
    $('#TxtAssIGSTValue').val(A_IGST_Amount);

    $('#TxtExeRate').trigger('keyup');
}

function calAssGSTValue() {

    var A_TaxableValue = parseFloat($('#txtAssTaxableValue').val());
    var A_IGST_Per = parseFloat($('#DDLAssIGSTPer').find('option:selected').val());

    if (A_TaxableValue > 0) {
        var A_IGST_Amount = A_TaxableValue + (A_TaxableValue * A_IGST_Per / 100);
        $('#TxtAssIGSTValue').val(A_IGST_Amount.toFixed(2));
    }

}

function ResetGSTCtrl() {
    $('#LblGrossQty').text('Gross Qty');
    $('#TxtGrossQty').val(0);
    $('#TxtNetQty').val(0);
    $('#TxtHSNCode').val('');
    $('#TxtSACCode').val('');
    $('#DDLGSTPer').val(0).find('option:selected');
    $('#TxtCGST').val(0);
    $('#TxtSGST').val(0);
    $('#TxtIGST').val(0);
    $('#DDLTaxablePer').val(0).find('option:selected');
    $('#TxtOthtaxAmt').val(0);
    $('#TxttotalTaxableAmt').val(0);
    $('#TxtOthNonTaxableAmt').val(0);
    $('#TxtRoundOff').val(0);
    $('#TxtDiscount').val(0);
    $('#TxtInvAmt').val(0);
    $('#DDLCurrencyConv').val('- Select -').find('option:selected');
    $('#TxtExeRate').val(0);
    $('#TxtCurrRate').val(0);
    $('#TxtCurrValue').val(0);
    $('#TxtRateINR').val(0);
}
function CalTotalAmt() {
    var CurrGRow = $("#DlgGSTDetail").data('CurrRow');
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var Arrindex = 0;

    var NoOfcheck = 0;
    var TotalRate = 0;
    var TotalGSTPer = 0;
    var TotalRecQty = 0;
    var TotalIGST_VAlue = 0;
    var TotalCGST_VAlue = 0;
    var TotalSGST_VAlue = 0;
    var GSTType = "C";

    var TotalAmt = 0;

    var RoudOff = (($("#TxtRoundOff").val().trim() == "" || $("#TxtRoundOff").val().trim() == "-") ? "0" : $("#TxtRoundOff").val());
    var Discount = parseFloat($('#TxtDiscount').val().trim() == '' ? '0' : $('#TxtDiscount').val());

    var totalTaxableAmt = parseFloat($('#TxttotalTaxableAmt').val().trim() == '' ? '0' : $('#TxttotalTaxableAmt').val());
    if (isNaN(totalTaxableAmt))
        totalTaxableAmt = 0;
    var OthNonTaxableAmt = parseFloat($('#TxtOthNonTaxableAmt').val().trim() == '' ? '0' : $('#TxtOthNonTaxableAmt').val());
    if (isNaN(OthNonTaxableAmt))
        OthNonTaxableAmt = 0;

    var Amt = 0;

    var Rate = ($("#GrdGRNGrouped").jqGrid('getCell', CurrGRow, 'Rate') == '' ? '0' : $("#GrdGRNGrouped").jqGrid('getCell', CurrGRow, 'Rate'));
    var RecQty = ($("#TxtCurrQty" + CurrGRow).val() == '' ? '0' : $("#TxtCurrQty" + CurrGRow).val());


    var GrossQty = ($("#TxtGrossQty").val() == '' ? '0' : $("#TxtGrossQty").val());
    var GSTPer = $("#DDLGSTPer").find('option:selected').val();

    var TotalValue = ($("#TxtCurrQty" + CurrGRow).val() == '' ? '0' : $("#TxtCurrQty" + CurrGRow).val());
    var HSNCode = $("#TxtHSNCode").val();
    var SACCode = $("#TxtSACCode").val();
    var CheckGSTType = $("#GrdGRNGrouped").jqGrid('getCell', CurrGRow, 'CheckGSTType');
    var ConvValue = GrossQty * Rate;

    $('#TxtCurrValue').val(ConvValue.toFixed(2));

    TotalRate = parseFloat(Rate);
    TotalGSTPer = parseFloat(GSTPer);
    TotalRecQty = parseFloat(RecQty);
    Amt = TotalRecQty * TotalRate;
    TotalAmt += Amt;

    Amt = ConvValue;
    $("#TxtNetQty").val(RoundNumber(TotalRecQty, 2));

    TotalAmt = TotalAmt - (TotalAmt * (Discount / 100));

    if (CheckGSTType == 'I') {
        TotalIGST_VAlue = parseFloat((TotalAmt * TotalGSTPer) / 100);
        $('#TxtIGST').val(TotalIGST_VAlue.toFixed(2));

    }
    else if (CheckGSTType == 'C') {
        var CGST = parseFloat(GSTPer) / 2;
        var SGST = parseFloat(GSTPer) / 2;

        TotalCGST_VAlue = parseFloat((TotalAmt * CGST) / 100);
        TotalSGST_VAlue = parseFloat((TotalAmt * SGST) / 100);

        $('#TxtSGST').val(TotalSGST_VAlue.toFixed(2));
        $('#TxtCGST').val(TotalCGST_VAlue.toFixed(2));
    }



    var TotalInvAmt = RoundNumber(TotalCGST_VAlue, 2) + RoundNumber(TotalSGST_VAlue, 2) + RoundNumber(TotalIGST_VAlue, 2);
    TotalInvAmt += parseFloat(TotalAmt) + parseFloat(totalTaxableAmt) + parseFloat(OthNonTaxableAmt);

    var TCSPer = parseFloat($('#TxtTCSPer').val().trim() == '' ? '0' : $('#TxtTCSPer').val());

    var RowTCSPEr = parseFloat((TotalInvAmt * TCSPer) / 100).toFixed(3);
    $('#TxtTotalTCS').val(RowTCSPEr);

    TotalInvAmt += parseFloat(RowTCSPEr);
    TotalInvAmt += parseFloat(RoudOff);

    $("#TxtTotal").val(RoundNumber(TotalAmt, 2));
    $("#TxtInvAmt").val(RoundNumber(TotalInvAmt, 2));

}
function CalculateFreshQty(Ctrl, Type) {

    if (Type == 0) {
        $('#TxtDebitQty').val(0);
        $('#TxtCutWaste').val(0);
    }
    else if (Type == 1) {
        $('#TxtFreeOfCost').val(0);
        $('#TxtCutWaste').val(0);
    }
    else if (Type == 2) {
        $('#TxtFreeOfCost').val(0);
        $('#TxtDebitQty').val(0);
    }

    var FreeOfCost = parseFloat($('#TxtFreeOfCost').val().trim() == '' ? 0 : $('#TxtFreeOfCost').val());
    var DebitQty = parseFloat($('#TxtDebitQty').val().trim() == '' ? 0 : $('#TxtDebitQty').val());
    var CutWaste = parseFloat($('#TxtCutWaste').val().trim() == '' ? 0 : $('#TxtCutWaste').val());


    //  var GRNQty = parseFloat($('#TxtGRNQty').val().trim() == '' ? 0 : $('#TxtGRNQty').val());
    var CurrRowNo = $("#DlgExtrareceivingDetail").data('CurrRow');
    var GRNQty = $('#TxtCurrQty' + CurrRowNo).val();
    var totalExtraQty = FreeOfCost + DebitQty + CutWaste;

    if (totalExtraQty > GRNQty) {
        alert('Can`t enter more than Fresh Qty');
        FreeOfCost = 0;
        DebitQty = 0;
        CutWaste = 0;
        return;
    }

    var TotalexpandQty = FreeOfCost + DebitQty + CutWaste;
    var BalQty = GRNQty - TotalexpandQty;

    $('#TxtFreshQty').val(BalQty);

}
function RoundNumber(number, precision) {

    var RetVal = 0;
    $.ajax(
        {
            type: "GET",
            url: URL + "/RoundNumber",
            contentType: "application/json; charset=utf-8",
            data: { number: JSON.stringify(number), precision: JSON.stringify(precision) },
            dataType: "json",
            async: false,
            success: function (response) {
                RetVal = response.d;
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }

        });

    return parseFloat(RetVal);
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
                $('#DDLTaxablePer').find('option').remove();
                $.each(response.d, function () {
                    $('#DDLGSTPer').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    $('#DDLTaxablePer').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function UpdateExtraDetail(CurrRow) {

    var ExtraQty = $('#TxtExtraQty').val();
    var Reason = ($('#DDLReason').find('option:selected').text() == '-Select-' ? ' ' : $('#DDLReason').find('option:selected').text());
    var FreshQty = $('#TxtFreshQty').val();
    var FreeOfCost = $('#TxtFreeOfCost').val();
    var FreeOfCostDebitNoteno = $('#TxtFreeOfCostDebitNoteno').val();
    var FreeOfCostDebitNoteDate = $('#TxtFreeOfCostDebitNoteDate').val();
    var DebitQty = $('#TxtDebitQty').val();
    var DebitQtyReturn = ($('#DDLDebitQtyReturn').find('option:selected').val() == 0 ? '' : $('#DDLDebitQtyReturn').find('option:selected').text());
    var DebitQtyDebitChallanNo = ($('#DDLDebitQtyDebitChallanNo').find('option:selected').text() == '-Select-' ? '' : $('#DDLDebitQtyDebitChallanNo').find('option:selected').text());
    var DebitDebitchallanDate = $('#TxtDebitDebitchallanDate').val();
    var DebitDebitDebitNoteno = $('#TxtDebitDebitDebitNoteno').val();
    var DebitDebitDebitNoteDate = $('#TxtDebitDebitDebitNoteDate').val();
    var CutWaste = $('#TxtCutWaste').val();
    var CutWasteReturn = ($('#DDLCutWasteReturn').find('option:selected').val() == 0 ? '' : $('#DDLCutWasteReturn').find('option:selected').text());
    var CutWasteChallanNo = ($('#DDLCutWasteChallanNo').find('option:selected').text() == '-Select-' ? '' : $('#DDLCutWasteChallanNo').find('option:selected').text());
    var CutWasteDebitchallanDate = $('#TxtCutWasteDebitchallanDate').val();
    var CutwasteDebitNoteno = $('#TxtCutwasteDebitNoteno').val();
    var CutwasteDebitNoteDate = $('#TxtCutwasteDebitNoteDate').val();


    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'ExtraReason', Reason);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'FreshQty', FreshQty);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'FreeOfCost', FreeOfCost);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'FreeOfCostDebitNoteno', FreeOfCostDebitNoteno);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'FreeOfCostDebitNoteDate', FreeOfCostDebitNoteDate);

    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitQty', DebitQty);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitReturn', DebitQtyReturn);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitChallanNo', DebitQtyDebitChallanNo);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitChallanDate', DebitDebitchallanDate);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitNoteNo', DebitDebitDebitNoteno);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitNoteDate', DebitDebitDebitNoteDate);

    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWaste', CutWaste);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteReturn', CutWasteReturn);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteChallanNo', CutWasteChallanNo);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteChallanDate', CutWasteDebitchallanDate);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteDebitNoteNo', CutwasteDebitNoteno);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteDebitNoteDate', CutwasteDebitNoteDate);
}
function ResetExtraField(CurrRow) {

    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'ExtraReason', ' ');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'FreshQty', '0');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'FreeOfCost', '0');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'FreeOfCostDebitNoteno', '0');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'FreeOfCostDebitNoteDate', '0');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitQty', '0');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitReturn', '0');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitChallanNo', ' ');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitChallanDate', ' ');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitNoteNo', ' ');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'DebitNoteDate', ' ');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWaste', '0');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteReturn', '0');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteChallanNo', ' ');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteChallanDate', ' ');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteDebitNoteNo', ' ');
    $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'CutandWasteDebitNoteDate', ' ');

    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'UniqueId');

    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();

    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');

        if (UniqueId == DUniqueId) {

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ExtraReason', ' ');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'FreshQty', '0');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'FreeOfCost', '0');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'FreeOfCostDebitNoteno', '0');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'FreeOfCostDebitNoteDate', '0');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitQty', '0');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitReturn', '0');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitChallanNo', ' ');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitChallanDate', ' ');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitNoteNo', ' ');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'DebitNoteDate', ' ');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWaste', '0');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteReturn', '0');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteChallanNo', ' ');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteChallanDate', ' ');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteDebitNoteNo', ' ');
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CutandWasteDebitNoteDate', ' ');
        }
    }
}
function ValidateExecute() {
    var PartyId = $("#DDLParty").igCombo("value");

    if (PartyId == "" || PartyId == "0") {
        alert('Please select Party !');
        return false;
    }

    var PO_no = "";
    PO_no = GetSelectedItemfromDropDown('DVPONO');



    if (PO_no == "" || PO_no == "0") {
        alert('Please select PO Number !');
        return false;
    }
}
function ValidateExtraAccept() {
    var TotalQty = parseFloat($('#TxtFreshQty').val());
    if (TotalQty < 0) {
        alert('Please check Qty !');
        return false;
    }

    var Reason = $('#DDLReason').find('option:selected').val();
    if (Reason == 0) {
        alert('Please select Extra Reason from List !');
        return false;
    }
}
function validateAddNewRecord() {
    var FabricType = $("#DDLFabricType").find('option:selected').val();
    var Fabric = $("#DDLFabric").find('option:selected').val();
    var Fabricname = $("#DDLFabric").find('option:selected').text();

    var Printname = '', Print = 0;
    if ($("#DDLPrint").jqxComboBox('getSelectedItem') != null) {
        Printname = ($("#DDLPrint").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLPrint").jqxComboBox('getSelectedItem').label);
        Print = $("#DDLPrint").jqxComboBox('val');
    }

    var Colourname = '', Colour = 0;
    if ($("#DDLColour").jqxComboBox('getSelectedItem') != null) {
        Colourname = ($("#DDLColour").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLColour").jqxComboBox('getSelectedItem').label);
        Colour = $("#DDLColour").jqxComboBox('val');
    }

    var Quality = $("#DDLQuality").find('option:selected').val();
    var Qualityname = ($("#DDLQuality").find('option:selected').text() == '-Select-' ? '' : $("#DDLQuality").find('option:selected').text());

    var Process = $("#DDLProcess").find('option:selected').val();
    var Processname = $("#DDLProcess").find('option:selected').text();
    var WithFab = $("#DDLWithFab").find('option:selected').val();
    var Rate = $("#txtRate").val();
    var OrderQty = $("#txtOrderQty").val();
    var UOM = $("#DDLUOM").find('option:selected').val();
    var UOMname = $("#DDLUOM").find('option:selected').text();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = $("#DDLStyle").find('option:selected').val();
    var Stylename = $("#DDLStyle").find('option:selected').text();

    var KeyOptionLen = $("#DDLKeyNumber").find('option').length;

    var KeyNumber = $("#DDLKeyNumber").find('option:selected').val();

    var Width = $("#DDLWidth").find('option:selected').val();
    var L_Size = $("#TxtL_size").val();
    var Remarks = $("#TxtRemraks").val();
    if (Fabric == '0') {
        $("#DDLFabric").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please select Fabric !');
        return false;
    }
    else {
        $("#DDLFabric").css('box-shadow', '');
    }

    var CurrRowId = $("#DVGeneralAddNewRecord").data('RowId');

    if (Process == '0') {
        $("#DDLProcess").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please select Process !');
        return false;
    }
    else {
        $("#DDLProcess").css('box-shadow', '');
    }
    if (Buyer == '0') {
        $("#DDLBuyer").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please select Buyer !');
        return false;
    }
    else {
        $("#DDLBuyer").css('box-shadow', '');
    }

    if (Style == '0') {
        $("#DDLStyle").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please select Style !');
        return false;
    }
    else {
        $("#DDLStyle").css('box-shadow', '');
    }
    if (KeyOptionLen > 1) {

        if (KeyNumber == '0') {
            $("#DDLKeyNumber").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alert('Please select Key Number !');
            return false;
        }
    }
    else {
        $("#DDLKeyNumber").css('box-shadow', '');
    }

    if (Rate == '0' || Rate == '') {
        $("#txtRate").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please enter Rate !');
        return false;
    }
    else {
        $("#txtRate").css('box-shadow', '');
    }

    if (OrderQty == '0' || OrderQty == '') {
        $("#txtOrderQty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please enter Order Qty !');
        return false;
    }
    else {
        $("#txtOrderQty").css('box-shadow', '');
    }
    if (UOM == '0') {
        $("#DDLUOM").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please select UOM !');
        return false;
    }
    else {
        $("#DDLUOM").css('box-shadow', '');
    }



    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var check = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var RowId = j + 1;
        if (CurrRowId == RowId)
            continue;

        var Fabric1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Fabric');
        var Print1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Print');
        var Colour1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Colour');
        var Quality1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Quality');
        var Process1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Process');
        var Style1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Style');
        var Key_number1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Key_number');
        var UOM1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'UOM');

        if (Fabricname.trim() == Fabric1.trim() && Printname.trim() == Print1.trim() && Colourname.trim() == Colour1.trim()
            && Qualityname.trim() == Quality1.trim()
            && Processname.trim() == Process1.trim() && Stylename.trim() == Style1.trim() && KeyNumber.trim() == Key_number1.trim()
            && UOMname.trim() == UOM1.trim()) {
            check = 1;
            break;
        }
    }

    if (check == 1) {
        alert('Duplicate Record found !');
        return false;
    }
}
function UpdateCurrentRow(Row) {
    var j = Row - 1;
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var Fabric = ($("#DDLFabric").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLFabric").find('option:selected').text());
    var FabricId = $("#DDLFabric").find('option:selected').val();
    var FabricTitle = $("#DDLFabric").find('option:selected').attr("title");
    var Category = FabricTitle.split('$')[0];
    var WidthReq = FabricTitle.split('$')[1];

    var Quality = ($("#DDLQuality").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLQuality").find('option:selected').text());
    var QualityId = $("#DDLQuality").find('option:selected').val();
    var Process = ($("#DDLProcess").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLProcess").find('option:selected').text());
    var Rate = ($("#txtRate").val() == '' ? '0' : $("#txtRate").val());
    var OrderQty = ($("#txtOrderQty").val() == '' ? '0' : $("#txtOrderQty").val());
    var UOM = ($("#DDLUOM").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLUOM").find('option:selected').text());
    var UOMId = $("#DDLUOM").find('option:selected').val();
    var Remarks = $("#TxtRemraks").val();
    var Buyer = ($("#DDLBuyer").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLBuyer").find('option:selected').text());
    var BuyerId = $("#DDLBuyer").find('option:selected').val();
    var Style = ($("#DDLStyle").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLStyle").find('option:selected').text());
    var StyleId = $("#DDLStyle").find('option:selected').val();
    var Key_number = ($("#DDLKeyNumber").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLKeyNumber").find('option:selected').text());
    var Width = ($("#DDLWidth").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLWidth").find('option:selected').text());
    var L_Size = $("#TxtL_size").val();
    var Print = "", PrintId = 0;

    if ($("#DDLPrint").jqxComboBox('getSelectedItem') != null) {
        Print = $("#DDLPrint").jqxComboBox('getSelectedItem').label;
        PrintId = $("#DDLPrint").jqxComboBox('val');
    }

    var Colour = "", ColourId = 0;
    if ($("#DDLColour").jqxComboBox('getSelectedItem') != null) {
        Colour = $("#DDLColour").jqxComboBox('getSelectedItem').label;
        ColourId = $("#DDLColour").jqxComboBox('val');
    }

    var WithFab = ($("#DDLWithFab").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLWithFab").find('option:selected').text());
    var Approx = ($("#ChkApproxRate").is(':checked') == true ? '1' : '0');
    var Currency = ($("#DDLCurrency").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLCurrency").find('option:selected').text());
    var CurrencyType = ($("#DDLCurrencyType").find('option:selected').text() == '-Select-' ? '' : $("#DDLCurrencyType").find('option:selected').text());
    var FOC = ($("#chkFOC").is(':checked') == true ? 'Y' : 'N');
    var PurchaseTypeRowWise = $("#DDLPurchaseTypeRowWise").find('option:selected').val();

    $("#TxtCurrQty" + Row).val(OrderQty);

    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Fabric', Fabric);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'FabricId', FabricId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Quality', Quality);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'QualityId', QualityId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Process', Process);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'UOM', UOM);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'UOMId', UOMId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Remarks', Remarks);
    $('#TxtRemark' + Row).val(Remarks);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Buyer', Buyer);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'BuyerId', BuyerId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Style', Style);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'StyleId', StyleId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Key_number', Key_number);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Width', Width);
    $('#txtwidth' + Row).val(Width);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'L_Size', L_Size);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Print', Print);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Colour', Colour);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'PrintId', PrintId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'ColourId', ColourId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'WithFab', WithFab);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Approx', Approx);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Currency', Currency);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'CurrencyType', CurrencyType);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'FOC', FOC);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'DelFlag', "0");
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'DECIMALS', "0");
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Rate', Rate);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'RateINR', Rate);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'GrossQty', OrderQty);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'PurchaseTypeRowWise', PurchaseTypeRowWise);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'CurrRate', Rate);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Category', Category);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'WidthReq', WidthReq);
}
function GetDataForGrid(DelFlag) {

    var GridJdata = new Array();
    var LastIndex = 0;
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var FabricTitle = $("#DDLFabric").find('option:selected').attr("title");
    var Category = FabricTitle.split('$')[0];
    var WidthReq = FabricTitle.split('$')[1];

    var Print = "", PrintId = 0;
    if ($("#DDLPrint").jqxComboBox('getSelectedItem') != null) {
        Print = $("#DDLPrint").jqxComboBox('getSelectedItem').label;
        PrintId = $("#DDLPrint").jqxComboBox('val');
    }

    var Colour = "", ColourId = 0;
    if ($("#DDLColour").jqxComboBox('getSelectedItem') != null) {
        Colour = $("#DDLColour").jqxComboBox('getSelectedItem').label;
        ColourId = $("#DDLColour").jqxComboBox('val');
    }

    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {
            var RowNo = j + 1;

            GridJdata[j] = {

                "Fabric": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Fabric')
                , "FabricId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FabricId')
                , "Quality": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Quality')
                , "QualityId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'QualityId')
                , "Process": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Process')
                , "Rate": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Rate')
                , "CurrRecv": $("#TxtCurrQty" + RowNo).val()
                , "UOM": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UOMId')
                , "Remark": $('#TxtRemark' + RowNo).val()
                , "Buyer": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Buyer')
                , "BuyerId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'BuyerId')
                , "Style": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Style')
                , "StyleId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'StyleId')
                , "Key_number": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Key_number')
                , "Width": $("#txtwidth" + RowNo).val()
                , "L_size": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'L_size')
                , "Print": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Print')
                , "Colour": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Colour')
                , "PrintId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ColourId')
                , "WithFab": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'WithFab')
                , "POId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'POId')
                , "ValidRow": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ValidRow')
                , "RecQty": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'RecQty')
                , "Approx": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Approx')
                , "Currency": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Currency')
                , "CurrencyType": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrencyType')
                , "FOC": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FOC')
                , "DelFlag": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "DECIMALS": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DECIMALS')
                , "PO_No": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PO_No')
                , "UniqueId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UniqueId')
                , "POQty": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'POQty')
                , "ExtraQty": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ExtraQty')
                , "TotalRequired": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TotalRequired')
                , "AlreadyRecvd": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'AlreadyRecvd')
                , "ToBeRecvdQty": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ToBeRecvdQty')
                , "ExtraReason": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ExtraReason')
                , "FreshQty": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FreshQty')
                , "FreeOfCost": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FreeOfCost')
                , "FreeOfCostDebitNoteno": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FreeOfCostDebitNoteno')
                , "FreeOfCostDebitNoteDate": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FreeOfCostDebitNoteDate')
                , "DebitQty": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DebitQty')
                , "DebitReturn": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DebitReturn')
                , "DebitChallanNo": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DebitChallanNo')
                , "DebitChallanDate": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DebitChallanDate')
                , "DebitNoteNo": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DebitNoteNo')
                , "DebitNoteDate": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DebitNoteDate')
                , "CutandWaste": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CutandWaste')
                , "CutandWasteReturn": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CutandWasteReturn')
                , "CutandWasteChallanNo": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CutandWasteChallanNo')
                , "CutandWasteChallanDate": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CutandWasteChallanDate')
                , "CutandWasteDebitNoteNo": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CutandWasteDebitNoteNo')
                , "CutandWasteDebitNoteDate": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CutandWasteDebitNoteDate')
                , "CheckGSTType": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CheckGSTType')
                , "GrossQty": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'GrossQty')
                , "NetQty": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'NetQty')
                , "HSNCode": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'HSNCode')
                , "SACCode": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'SACCode')
                , "CurrConv": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrConv')
                , "ExeRate": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ExeRate')
                , "CurrRate": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrRate')
                , "CurrValue": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrValue')
                , "RateINR": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'RateINR')
                , "GSTPer": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'GSTPer')
                , "CGST": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CGST')
                , "SGST": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'SGST')
                , "IGST": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'IGST')
                , "TaxablePer": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TaxablePer')
                , "OthtaxAmt": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'OthtaxAmt')
                , "totalTaxableAmt": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'totalTaxableAmt')
                , "OthNonTaxableAmt": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'OthNonTaxableAmt')
                , "RoundOff": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'RoundOff')
                , "Discount": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Discount')
                , "InvAmt": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'InvAmt')
                , "Edp_no": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Edp_no')
                , "ProcessWF": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ProcessWF')
                , "Style_fab_id": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Style_fab_id')
                , "Req_no": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Req_no')
                , "pounit": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'pounit')
                , "PO_Id": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PO_Id')
                , "Grn_Id": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Grn_Id')
                , "PurchaseTypeRowWise": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PurchaseTypeRowWise')
                , "Category": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Category')
                , "WidthReq": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'WidthReq')
                , "TCS_Per": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TCS_Per')
                , "TCS_Value": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TCS_Value')

            }
        }

        jQuery("#GrdGRNGrouped").jqGrid("clearGridData");
        LastIndex = idDetails.length;
    }

    if (DelFlag != 1) {

        GridJdata[LastIndex] = {
            "Fabric": ($("#DDLFabric").find('option:selected').text() == '-Select-' ? '' : $("#DDLFabric").find('option:selected').text())
            , "FabricId": $("#DDLFabric").find('option:selected').val()
            , "Quality": ($("#DDLQuality").find('option:selected').text() == '-Select-' ? '' : $("#DDLQuality").find('option:selected').text())
            , "QualityId": $("#DDLQuality").find('option:selected').val()
            , "Process": ($("#DDLProcess").find('option:selected').text() == '-Select-' ? '' : $("#DDLProcess").find('option:selected').text())
            , "Rate": ($("#txtRate").val() == '' ? '0' : $("#txtRate").val())
            , "CurrRecv": ($("#txtOrderQty").val() == '' ? '0' : $("#txtOrderQty").val())
            , "UOM": ($("#DDLUOM").find('option:selected').text() == '-Select-' ? '' : $("#DDLUOM").find('option:selected').text())
            , "UOMId": $("#DDLUOM").find('option:selected').val()
            , "Remark": $("#TxtRemraks").val()
            , "Buyer": ($("#DDLBuyer").find('option:selected').text() == '-Select-' ? '' : $("#DDLBuyer").find('option:selected').text())
            , "BuyerId": $("#DDLBuyer").find('option:selected').val()
            , "Style": ($("#DDLStyle").find('option:selected').text() == '-Select-' ? '' : $("#DDLStyle").find('option:selected').text())
            , "StyleId": $("#DDLStyle").find('option:selected').val()
            , "Key_number": ($("#DDLKeyNumber").find('option:selected').text() == '-Select-' ? '' : $("#DDLKeyNumber").find('option:selected').text())
            , "Width": ($("#DDLWidth").find('option:selected').text() == '-Select-' ? '0' : $("#DDLWidth").find('option:selected').text())
            , "L_size": $("#TxtL_size").val()
            , "Print": Print
            , "Colour": Colour
            , "PrintId": PrintId
            , "ColourId": ColourId
            , "WithFab": ($("#DDLWithFab").find('option:selected').text() == '-Select-' ? '' : $("#DDLWithFab").find('option:selected').text())
            , "POId": "0"
            , "ValidRow": "1"
            , "RecQty": "0"
            , "Approx": ($("#ChkApproxRate").is(':checked') == true ? '1' : '0')
            , "Currency": ($("#DDLCurrency").find('option:selected').text() == '-Select-' ? '' : $("#DDLCurrency").find('option:selected').text())
            , "CurrencyType": ($("#DDLCurrencyType").find('option:selected').text() == '-Select-' ? '' : $("#DDLCurrencyType").find('option:selected').text())
            , "FOC": ($("#chkFOC").is(':checked') == true ? 'Y' : 'N')
            , "DelFlag": "0"
            , "DECIMALS": "0"
            , "PO_No": ""
            , "UniqueId": ""
            , "POQty": "0"
            , "ExtraQty": "0"
            , "TotalRequired": "0"
            , "AlreadyRecvd": "0"
            , "ToBeRecvdQty": "0"
            , "ExtraReason": ""
            , "FreshQty": "0"
            , "FreeOfCost": "0"
            , "FreeOfCostDebitNoteno": ""
            , "FreeOfCostDebitNoteDate": ""
            , "DebitQty": "0"
            , "DebitReturn": "0"
            , "DebitChallanNo": ""
            , "DebitChallanDate": ""
            , "DebitNoteNo": ""
            , "DebitNoteDate": ""
            , "CutandWaste": "0"
            , "CutandWasteReturn": ""
            , "CutandWasteChallanNo": ""
            , "CutandWasteChallanDate": ""
            , "CutandWasteDebitNoteNo": ""
            , "CutandWasteDebitNoteDate": ""
            , "CheckGSTType": $('#HGSTType').val()
            , "GrossQty": ($("#txtOrderQty").val() == '' ? '0' : $("#txtOrderQty").val())
            , "NetQty": "0"
            , "HSNCode": ""
            , "SACCode": ""
            , "CurrConv": "0"
            , "ExeRate": "0"
            , "CurrRate": ($("#txtRate").val() == '' ? '0' : $("#txtRate").val())
            , "CurrValue": "0"
            , "RateINR": ($("#txtRate").val() == '' ? '0' : $("#txtRate").val())
            , "GSTPer": "0"
            , "CGST": "0"
            , "SGST": "0"
            , "IGST": "0"
            , "TaxablePer": "0"
            , "OthtaxAmt": "0"
            , "totalTaxableAmt": "0"
            , "OthNonTaxableAmt": "0"
            , "RoundOff": "0"
            , "Discount": "0"
            , "InvAmt": "0"
            , "Edp_no": ""
            , "ProcessWF": ""
            , "Style_fab_id": "0"
            , "Req_no": ""
            , "pounit": "0"
            , "PO_Id": "0"
            , "Grn_Id": "0"
            , "PurchaseTypeRowWise": $("#DDLPurchaseTypeRowWise").find('option:selected').val()
            , "Category": Category
            , "WidthReq": WidthReq
            , "TCS_Per": "0"
            , "TCS_Value": "0"

        }
    }


    return GridJdata;

}
function Bind_Currency() {
    $('#DDLCurrency').find('option').remove();
    $('#DDLCurrencyConv').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCurrency",
            contentType: "application/json; charset=utf-8",

            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#DDLCurrency').append($("<option></option>").attr("value", this.CurrencyName).text(this.CurrencyName));
                    $('#DDLCurrencyConv').append($("<option></option>").attr("value", this.CurrencyName).text(this.CurrencyName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function OpenEdit(Ctrl, RowId) {
    var DelFlag = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'DelFlag');
    ClearCtrlPop();
    $("#BtnAdd").css('display', 'none');

    ROwHighLighted(RowId);

    if (DelFlag == 1) {
        $("#BtnDeleterow").val('Undo');
    }
    else {
        $("#BtnDeleterow").val('Delete');
    }

    $("#BtnDeleterow").css('display', '');

    $("#BtnAdd").val('Update');


    $("#DVGeneralAddNewRecord").data('DelFlag', DelFlag);
    $("#DVGeneralAddNewRecord").data('RowId', RowId);
    //$("#DVGeneralAddNewRecord").data('OrderQty', OrderQty);
    //$("#DVGeneralAddNewRecord").data('RecQty', RecQty);
    //$("#DVGeneralAddNewRecord").data('ValidRow', ValidRow);

    $("#DVGeneralAddNewRecord").find("input,button,textarea,select").attr("disabled", "disabled");

    RebindAtEditMode(RowId, 1);

    $("#DVGeneralAddNewRecord").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 350,
        width: 1000,
        title: "Edit Record"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");


}
function RebindAtEditMode(rowId, ValidRow) {
    var j = rowId - 1;

    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var Fabric = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Fabric');
    var FabricId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FabricId');
    var Quality = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Quality');
    var QualityId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'QualityId');
    var Process = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Process');
    var Rate = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Rate');

    var OrderQty = $('#TxtCurrQty' + rowId).val();

    var UOM = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UOM');
    var UOMId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UOMId');
    var Remarks = $('#TxtRemark' + rowId).val();
    var Buyer = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Buyer');
    var BuyerId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'BuyerId');
    var Style = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Style');
    var StyleId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'StyleId');
    var Key_number = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Key_number');
    var Width = $('#txtwidth' + rowId).val();// $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Width');
    var L_Size = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'L_size');
    var Print = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Print');
    var Colour = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Colour');
    var PrintId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PrintId');
    var ColourId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ColourId');
    var WithFab = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'WithFab');
    var Approx = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Approx');
    var Currency = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Currency');
    var CurrencyType = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrencyType');
    var FOC = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FOC');
    var PurchaseTypeRowWise = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PurchaseTypeRowWise');

    $('#DDLPurchaseTypeRowWise').val(PurchaseTypeRowWise).find('option:selected');

    //  var PurchaseTypeRowWise = $('#DDLPurchaseTypeRowWise').find('option:selected').val();

    BindCommonDDL("DDLProcess", 3, 0);

    $("#DDLColour").jqxComboBox('selectItem', ColourId);
    $("#DDLPrint").jqxComboBox('selectItem', PrintId);

    var UniQueItem = Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM;

    $("#DVGeneralAddNewRecord").data('OldUniQueItem', UniQueItem);

    $("#DDLFabric").val(FabricId).attr('selected', 'selected');

    if (Approx == 1)
        $("#ChkApproxRate").prop('checked', true);
    else
        $("#ChkApproxRate").prop('checked', false);

    if (FOC == 'Y')
        $("#chkFOC").prop('checked', true);
    else
        $("#chkFOC").prop('checked', false);

    setTimeout(function () {
        $("#DDLCurrency option").each(function () {
            if ($(this).text() == Currency) {
                $(this).attr('selected', 'selected');
            }
        });
    }, 1000);

    $("#DDLCurrencyType option").each(function () {
        if ($(this).text() == CurrencyType) {
            $(this).attr('selected', 'selected');
        }
    });

    BindCommonDDL("DDLQuality", 2, QualityId);

    if ($("#HKnits_Flag").val() == 'N') {
        $("#DDLFabric").attr('disabled', 'disabled');
        $("#DDLQuality").attr('disabled', 'disabled');
    }

    $("#DDLBuyer").val(BuyerId).attr("selected", "selected");
    setTimeout(function () {
        if (WithFab == 'Y') {
            $("#DDLProcess option[value='2']").remove();
        }
        else {
            if (Process == 'Process')
                $("#DDLProcess").append('<option val="2" selected="selected">Process</option>');
            else {
                $("#DDLProcess").append('<option val="2">Process</option>');
            }
        }
        $("#DDLProcess option").each(function () {
            if ($(this).text() == Process) {
                $(this).attr('selected', 'selected');
            }
        });

    }, 1300);
    $("#DDLWithFab option").each(function () {
        if ($(this).text() == WithFab) {
            $(this).attr('selected', 'selected');
        }
    });
    $("#txtRate").val(Rate);
    $("#txtOrderQty").val(OrderQty);
    $("#DDLUOM").val(UOMId).attr("selected", "selected");
    BindCommonDDL("DDLStyle", 6, StyleId);

    setTimeout(function () {
        BindCommonDDL("DDLKeyNumber", 7, Key_number);
        BindCommonDDL("DDLWidth", 8, Width);
    }, 2200);
    // setTimeout(function () {
    //  $("#DDLKeyNumber").val(Key_number).attr("selected", "selected");
    if (ValidRow == 1) {
        $("#BtnAdd").css('display', '');
        $("#BtnDeleterow").css('display', '');
    }
    else if (ValidRow == 2) {
        $("#BtnAdd").css('display', '');
        $("#BtnDeleterow").css('display', 'none');

    }
    else if (ValidRow == 3) {
        $("#BtnAdd").css('display', 'none');
        $("#BtnDeleterow").css('display', '');
    }
    else {
        $("#BtnAdd").css('display', 'none');
        $("#BtnDeleterow").css('display', 'none');
    }

    $("#DVGeneralAddNewRecord").find("input,button,textarea,select").attr("disabled", false);
    var RatePer = $("#HRatePer").val();

    if ($("#BtnSave").val() === 'Update') {

        if (PurchaseTypeRowWise == 2 && RatePer == 0) {
            $("#txtRate").attr('disabled', 'disabled');
            $("#ChkApproxRate").attr('disabled', 'disabled');
        }
    }
    // }, 2500);
    $("#TxtL_size").val(L_Size);
    $("#TxtRemraks").val(Remarks);

}
function ROwHighLighted(RowId) {
    $('.ui-state-highlight').css('background', 'none');
    $('.ui-widget-content').css('background', 'white');
    $('.jqgrow ui-row-ltr').css('background', 'none');
    $('.ui-state-highlight').css('background', 'none');
    $('#GrdGRNGrouped').find('#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');


}
function ClearCtrlPop() {
    $("#DDLFabric").val(0).attr('selected', 'selected');
    $("#DDLQuality").val(0).attr("selected", "selected");
    $("#DDLProcess").val(0).attr("selected", "selected");
    $("#DDLWidth").val(0).attr("selected", "selected");
    $("#DDLPrint").jqxComboBox('clearSelection');
    $("#DDLColour").jqxComboBox('clearSelection');
    $("#txtRate").val(0);
    $("#txtOrderQty").val(0);
    $("#DDLUOM").val(0).attr("selected", "selected");
    $("#DDLBuyer").val(0).attr("selected", "selected");
    $("#DDLStyle").val(0).attr("selected", "selected");
    $("#DDLKeyNumber").val(0).attr("selected", "selected");
    $("#TxtRemraks").val('');
    $("#DDLCurrency").val(0).attr("selected", "selected");
    $("#DDLCurrencyType").val(0).attr("selected", "selected");
    $("#DDLWithFab").val('N').attr("selected", "selected");
}
function AssignGSTDetailIntoGrid(CurrGRow) {

    var GrossQty = $('#TxtGrossQty').val();
    var NetQty = $('#TxtNetQty').val();
    var HSNCode = ($('#TxtHSNCode').val().trim() == "" ? " " : $('#TxtHSNCode').val());
    var SACCode = ($('#TxtSACCode').val().trim() == "" ? " " : $('#TxtSACCode').val());
    var GSTPer = $('#DDLGSTPer').find('option:selected').text();
    var CGST = $('#TxtCGST').val();
    var SGST = $('#TxtSGST').val();
    var IGST = $('#TxtIGST').val();
    var TaxablePer = $('#DDLTaxablePer').find('option:selected').text();
    var OthtaxAmt = $('#TxtOthtaxAmt').val();
    var totalTaxableAmt = $('#TxttotalTaxableAmt').val();
    var OthNonTaxableAmt = $('#TxtOthNonTaxableAmt').val();
    var RoundOff = $('#TxtRoundOff').val();
    var Discount = $('#TxtDiscount').val();
    var InvAmt = $('#TxtInvAmt').val();
    if (HSNCode.trim() == '' && SACCode.trim() == '') {
        alert('HSN / SAC Code is must !');
        return false;
    }

    var mvRet;
    if (HSNCode.trim() != '') {
        //if (HSNCode.trim().length != 4 && HSNCode.trim().length != 6 && HSNCode.trim().length != 8) {
        //    alert('Invalid HSN Code!');
        //    return false;
        //}

        mvRet = GetHSN_CODE(HSNCode);
        if (mvRet == "0") {
            alert('HSN Code not macthing with Master, please contact with Accounts.');
            return false;
        }
    }

    if (SACCode.trim() != '') {
        //if (SACCode.trim().length != 4 && SACCode.trim().length != 6 && SACCode.trim().length != 8) {
        //    alert('Invalid SAC Code!');
        //    return false;
        //}

        mvRet = GetHSN_CODE(SACCode);
        if (mvRet == "0") {
            alert('SAC Code not macthing with Master, please contact with Accounts.');
            return false;
        }
    }
    var CurrencyConv = $('#DDLCurrencyConv').find('option:selected').val();
    var ExeRate = $('#TxtExeRate').val();
    var CurrRate = $('#TxtCurrRate').val();
    var CurrValue = $('#TxtCurrValue').val();
    var RateINR = parseFloat($('#TxtRateINR').val());

    if (RateINR == 0) {
        RateINR = CurrRate;
    }
    var TCSPer = parseFloat($('#TxtTCSPer').val().trim() == '' ? '0' : $('#TxtTCSPer').val());
    var TotalTCS = parseFloat($('#TxtTotalTCS').val().trim() == '' ? '0' : $('#TxtTotalTCS').val());


    var A_TaxableValue = $('#txtAssTaxableValue').val();
    var A_IGST_Per = $('#DDLAssIGSTPer').find('option:selected').val();
    var A_IGST_Amount = $('#TxtAssIGSTValue').val();


    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'A_TaxableValue', A_TaxableValue);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'A_IGST_Per', A_IGST_Per);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'A_IGST_Amount', A_IGST_Amount);

    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'GrossQty', GrossQty);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'NetQty', NetQty);

    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'HSNCode', HSNCode);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'SACCode', SACCode);

    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'CurrConv', CurrencyConv);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'ExeRate', ExeRate);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'CurrRate', CurrRate);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'CurrValue', CurrValue);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'RateINR', RateINR);

    //$('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'ImportGSTstr', ImportGSTstr);
    //$('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'ImportValueINUSB', ImportValueINUSB);
    //$('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'ImportExchRateB', ImportExchRateB);
    //$('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'ImportValueININRB', ImportValueININRB);
    //$('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'ImportPort', ImportPort);
    //$('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'ImportBillOfEntry', ImportBillOfEntry);
    //$('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'ImportBillOfEntryDate', ImportBillOfEntryDate);

    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'GSTPer', GSTPer);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'CGST', CGST);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'SGST', SGST);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'IGST', IGST);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'TaxablePer', TaxablePer);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'OthtaxAmt', OthtaxAmt);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'totalTaxableAmt', totalTaxableAmt);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'OthNonTaxableAmt', OthNonTaxableAmt);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'RoundOff', RoundOff);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'Discount', Discount);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'InvAmt', InvAmt);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'TCS_Per', TCSPer);
    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'TCS_Value', TotalTCS);

    var idDetailsGroup = jQuery("#GrdGRNGrouped").getDataIDs();

    for (var I = 0; I < idDetailsGroup.length; I++) {
        CurrR = idDetailsGroup[I];

        $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'TaxablePer', TaxablePer);
        $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'OthtaxAmt', OthtaxAmt);
        $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'totalTaxableAmt', totalTaxableAmt);
        $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'OthNonTaxableAmt', OthNonTaxableAmt);
        $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'RoundOff', RoundOff);
        $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'Discount', Discount);
        $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'CurrConv', CurrencyConv);
        $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'ExeRate', ExeRate);
        //  $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'RateINR', RateINR);

    }

    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'UniqueId');

    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();

    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');

        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'TaxablePer', TaxablePer);
        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'OthtaxAmt', OthtaxAmt);
        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'totalTaxableAmt', totalTaxableAmt);
        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'OthNonTaxableAmt', OthNonTaxableAmt);
        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'RoundOff', RoundOff);
        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'Discount', Discount);
        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrConv', CurrencyConv);
        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ExeRate', ExeRate);
        //  $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'RateINR', RateINR);
        $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'TCS_Per', TCSPer);


        if (UniqueId == DUniqueId) {


            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'GrossQty', GrossQty);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'NetQty', NetQty);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'HSNCode', HSNCode);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'SACCode', SACCode);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRate', CurrRate);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrValue', CurrValue);

            var NewRateINR = parseFloat(CurrRate) * parseFloat(ExeRate);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'RateINR', NewRateINR);

            //$('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ImportGSTstr', ImportGSTstr);
            //$('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ImportValueINUSB', ImportValueINUSB);
            //$('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ImportExchRateB', ImportExchRateB);
            //$('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ImportValueININRB', ImportValueININRB);
            //$('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ImportPort', ImportPort);
            //$('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ImportBillOfEntry', ImportBillOfEntry);
            //$('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'ImportBillOfEntryDate', ImportBillOfEntryDate);

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'GSTPer', GSTPer);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CGST', CGST);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'SGST', SGST);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'IGST', IGST);
            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'InvAmt', InvAmt);

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'TCS_Value', TotalTCS);



        }
    }



    GetTotalInvoiceAmt();
    ReplicateGrossNetQty(CurrGRow);

}
function BindIGSTBreakUp(Grn_No) {

    $('#GrdIGSTBreakup').jqGrid('GridUnload');
    $("#GrdIGSTBreakup").jqGrid({
        url: URL + "/BindIGSTBreakup",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Grn_No: Grn_No },
        colNames: ['Assessable/<br/>Taxable Value', 'IGST %', 'Amt'],
        colModel: [
            { name: 'TaxableValue', index: 'TaxableValue', align: 'Left', width: 100, formatter: TextTaxableValue },
            { name: 'IGST_per', index: 'IGST_per', align: 'right', width: 50, formatter: TextIGST_per },
            { name: 'IGST_Amount', index: 'IGST_Amount', align: 'right', width: 50, formatter: TextIGST_Amount },
        ],

        height: 230,
        width: 250,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: true,
        cmTemplate: { sortable: false },
        resizeStop: function () {
        },
        loadComplete: function () {
            CalculateFooter();
            //$("#TblIGSBreakup").show();
            //$('#DlgGSTDetail').dialog('option', 'width', 630);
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
function TextTaxableValue(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TextTaxableValue-' + options.rowId + '" value="' + rowObject.TaxableValue + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += ' onkeyup="CalIGSTAmt(' + options.rowId + ',event);" onkeypress="return restrictInput(this, event,  integerOnly,3);" onclick="select();">';
    return strRet;
}
function TextIGST_per(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TextIGST_per-' + options.rowId + '" value="' + rowObject.IGST_per + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;display:none;"  ';
    strRet += ' onkeyup="CalIGSTAmt(' + options.rowId + ',event);" onkeypress="return restrictInput(this, event,  integerOnly,3);">';

    strRet += '<select id="ddlImportGST-' + options.rowId + '" style="width: 55px;" onchange="ddlImportGSTchange(' + options.rowId + ')"> ';
    strRet += '<option value="0" ' + (rowObject.IGST_per == "0" ? "selected='selected'" : "") + ' >0</option> ';
    strRet += '<option value="5"  ' + (rowObject.IGST_per == "5" ? "selected='selected'" : "") + ' >5</option> ';
    strRet += '<option value="12"  ' + (rowObject.IGST_per == "12" ? "selected='selected'" : "") + ' >12</option> ';
    strRet += '<option value="18"  ' + (rowObject.IGST_per == "18" ? "selected='selected'" : "") + ' >18</option> ';
    strRet += '<option value="28"  ' + (rowObject.IGST_per == "28" ? "selected='selected'" : "") + ' >28</option> ';
    strRet += '</select> ';
    return strRet;
}
function ddlImportGSTchange(row) {
    var IGST_per = $("#ddlImportGST-" + row).find("option:selected").val();
    $("#TextIGST_per-" + row).val(IGST_per);
    CalIGSTAmt(row)
}


function TextIGST_Amount(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TextIGST_Amount-' + options.rowId + '" value="' + rowObject.IGST_Amount + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);">';
    return strRet;
}
function CalIGSTAmt(RowNo) {
    var TaxableValue = parseFloat($('#TextTaxableValue-' + RowNo).val().trim() == '' ? '0' : $('#TextTaxableValue-' + RowNo).val());
    var IGST_per = parseFloat($('#TextIGST_per-' + RowNo).val() == '' ? '0' : $('#TextIGST_per-' + RowNo).val());
    var IGST_Amount = parseFloat((TaxableValue * IGST_per) / 100);
    $('#TextIGST_Amount-' + RowNo).val(IGST_Amount);
    //  $('#TextIGST_Amount-' + RowNo).val(IGST_Amount1);

    CalculateFooter();
}
function CalculateFooter() {
    var idDetails = jQuery("#GrdIGSTBreakup").getDataIDs();

    var TaxableValue1 = 0, IGST_per1 = 0, IGST_Amount1 = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];

        TaxableValue1 += parseFloat($('#TextTaxableValue-' + CurrRow).val().trim() == '' ? '0' : $('#TextTaxableValue-' + CurrRow).val());
        IGST_per1 += parseFloat($('#TextIGST_per-' + CurrRow).val() == '' ? '0' : $('#TextIGST_per-' + CurrRow).val());
        IGST_Amount1 += parseFloat($('#TextIGST_Amount-' + CurrRow).val() == '' ? '0' : $('#TextIGST_Amount-' + CurrRow).val());
    }


    $('#GrdIGSTBreakup').jqGrid('footerData', 'set', { TaxableValue: TaxableValue1 });
    $('#GrdIGSTBreakup').jqGrid('footerData', 'set', { IGST_per: IGST_per1 });
    $('#GrdIGSTBreakup').jqGrid('footerData', 'set', { IGST_Amount: IGST_Amount1 });


}
function BindPort_Type() {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPortType",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLPort').html('');
                $('#DDLPort').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLPort').append($("<option></option>").attr("value", this.Port_Type).text(this.Port_Type));

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function ValidateGrndate(Grndate, Type) {
    var PONos = GetSelectedItemfromDropDown('DVPONO');
    var Compcode = $("#HCompcode").val();

    var MatType = "F";

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/ValidateGrndate",
        dataType: 'json',
        async: false,
        data: "{PONos:" + JSON.stringify(PONos) + ",Grndate:" + JSON.stringify(Grndate) + ",MatType:" + JSON.stringify(MatType) + ",Compcode:" + JSON.stringify(Compcode) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d == "" || response.d == "0") {
                Success = true;//doesnt goes here
            }
            else {
                if (Type == 0) {
                    alert('Grn Date can`t be less than PO Date   ' + response.d + ' ');
                    Success = false;
                }
                if (Type == 1) {
                    alert('Invoice Date can`t be less than PO Date   ' + response.d + ' ');
                    Success = false;
                }
                if (Type == 2) {
                    alert('Gate entry Date can`t be less than PO Date   ' + response.d + ' ');
                    Success = false;
                }

                if (Type == 3) {
                    alert('Shipping Bill Date can`t be less than PO Date   ' + response.d + '');
                    Success = false;
                }
            }
        },
        error: function (textStatus, errorThrown) {
            alert('Something wrong ! Please Check ...');
            Success = false;//doesnt goes here

        }

    });
    //done after here
    return Success;
}
function BindOpenGrid() {
    var Compcode = $("#HCompcode").val();
    var UserId = $("#HUserId").val();
    var GRNNo = $("#TxtSearchGRNEdit").val().trim();
    var MatType = $("#HMatType").val();
    var StyleNo = $("#TxtSearchGRNStyle").val().trim();

    var FabricTypeEdit = $('#DDLFabricTypeEdit').find('option:selected').text();
    var PurchaseTypeEdit = $('#DDLPurchaseTypeEdit').find('option:selected').val();
    var PurchaseStatusEdit = $('#DDLPurchaseStatusEdit').find('option:selected').text();
    var RecvdAgainstEdit = $('#DDLRecvdAgainstEdit').find('option:selected').text();
    var GRNType = $("#HGRNType").val();

    $('#TblGRNOpen').jqGrid('GridUnload');
    $("#TblGRNOpen").jqGrid({
        url: URL + "/BindSearchGRN",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, UserId: UserId, GRNNo: GRNNo, Bind: 0, MatType: MatType, StyleNo: StyleNo, FabricTypeEdit: FabricTypeEdit
            , PurchaseTypeEdit: PurchaseTypeEdit, PurchaseStatusEdit: PurchaseStatusEdit, RecvdAgainstEdit: RecvdAgainstEdit, GRNType: GRNType
        },
        colNames: ['', 'GRN#', 'GRN Date', 'Vendor', 'Buyer', 'Style', 'Key #', 'Item', 'Status', '',
            '', '', '', '', '', '', ''
        ],

        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelect },
            { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 75 },
            { name: 'Grn_Date', index: 'Grn_Date', align: 'Left', width: 50 },
            { name: 'Vendor', index: 'Vendor', align: 'Left', width: 100 },
            { name: 'Buyer', index: 'Buyer', align: 'Left', width: 70 },
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 70 },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 40 },
            { name: 'Item', index: 'Item', align: 'Left', width: 100 },
            { name: 'Status', index: 'Status', align: 'Left', width: 30 },
            { name: 'Grn_Ag', index: 'Grn_Ag', align: 'Left', width: 30 },

            { name: 'DaysValid', index: 'DaysValid', align: 'Left', width: 30, hidden: true },
            { name: 'TC', index: 'TC', align: 'Left', width: 30, hidden: true },
            { name: 'ExtraQtyLock', index: 'ExtraQtyLock', align: 'Left', width: 30, hidden: true },
            { name: 'Aut_upd', index: 'Aut_upd', align: 'Left', width: 30, hidden: true },
            { name: 'accountcopy', index: 'accountcopy', align: 'Left', width: 30, hidden: true },
            { name: 'PassDt', index: 'PassDt', align: 'Left', width: 30, hidden: true },
            { name: 'Grn_Qty', index: 'Grn_Qty', align: 'Left', width: 30, hidden: true },

        ],

        rowNum: 50,
        height: 250,
        width: 950,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids, e) {
            $('#ChkSelect-' + ids).prop('checked', true);
        },
        ondblClickRow: function (ids, e) {
            $('#BtnShow').trigger('click');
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

}
function ChkSelect(cellvalue, options, rowObject) {
    return '<input type="radio" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
}
function SaveGoodsReceiving() {

    var UserId = $("#HUserId").val();
    var Compcode = $("#HCompcode").val();
    var Mattype = $("#HMatType").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var GRNType = $("#HGRNType").val();
    var GridMaindata = GetMainGridJsonData();

    var Mode = 0;
    if ($("#BtnSave").val() === 'Update') {
        Mode = 1;
    }
    else {
        if (checkAllZEroaddMode == 0) {
            alert('Zero Qty can`t  be save in add Mode !');
            return;
        }
    }
    if (checkAllMinusEntry > 0) {
        alert('Qty can`t less than zero,Please contact to administrator !');
        return false;
    }

    var Grn_No = $("#TxtGRNNO").val();
    var GrnDate = $("#TxtGrnDate").val();
    var Fabrictype = $("#DDLFabricType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var PurStatus = $("#DDLPurchaseStatus").find('option:selected').text();
    var Billable = ($('#ChkBillable').prop('checked') == true ? 1 : 0);
    var WidthWise = ($('#ChkWidthWise').prop('checked') == true ? 1 : 0);
    var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();
    var Party = $("#DDLParty").igCombo("value");

    var BillIn = '0';
    if ($("#DDLBillIn").igCombo("value").length > 0)
        BillIn = $("#DDLBillIn").igCombo("value");

    var AliasCompany = '0';
    //if ($("#DDLCompany").igCombo("value").length > 0)
    AliasCompany = $("#DDLCompany").igCombo("value");

    if (AliasCompany == '0' || AliasCompany == '') {
        alert("Select Company")
        return;
    }

    var Sample = $("#DDLSample").find('option:selected').text();
    var ChallanNO = $("#txtChallanNO").val();
    var ChallanDate = $("#TxtChallanDate").val();
    var AllPO_No = '';
    if (GRNType != 'Ge') {
        AllPO_No = GetSelectedItemfromDropDown('DVPONO');
    }

    var InvNO = $("#TxtInvNO").val();
    var InvDate = $("#TxtInvDate").val();
    var GateEntryNo = $("#TxtGateEntryNo").val();
    var GateEntryDate = $("#TxtGateEntryDate").val();
    var PartyChallanNo = $("#TxtPartyChallanNo").val();
    var PartyChallanDate = $("#TxtPartyChallanDate").val();
    var AuditRemarks = $("#TxtAuditRemarks").val();



    var ImportGSTstr = GetImportGSTData();
    var BaleDetail = GetBaleDetail();
    var ImportValueINUSB = $('#TxtValueINUSB').val();
    var ImportExchRateB = $('#TxtExchRateB').val();
    var ImportValueININRB = $('#TxtValueININRB').val();
    //    var ImportPort = $('#DDLPort').find('option:selected').val();
    var ImportPort = ($('#DDLPort').find('option:selected').text() == '-Select-' ? '' : $('#DDLPort').find('option:selected').text());
    var ImportBillOfEntry = $('#txtBillOfEntry').val();
    var ImportBillOfEntryDate = $('#txtBillOfEntryDate').val();
    var ShipMode = '0';
    if ($("#DDLShipMode").igCombo("value").length > 0)
        ShipMode = $("#DDLShipMode").igCombo("value");
    var TransporterName = '0';
    if ($("#DDLTransporterName").igCombo("value").length > 0)
        TransporterName = $("#DDLTransporterName").igCombo("value");

    var ShipBillNo = $('#TxtShipBillNo').val();
    var ShipBillDate = $('#TxtShipBillDate').val();

    var Knits_Flag = $("#HKnits_Flag").val();
    var TotalAmt = $("#LblTotalAmt").text();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
            ",Grn_No:" + JSON.stringify(Grn_No) +
            ",GrnDate:" + JSON.stringify(GrnDate) +
            ",Fabrictype:" + JSON.stringify(Fabrictype) +
            ",PurchaseType:" + JSON.stringify(PurchaseType) +
            ",PurStatus:" + JSON.stringify(PurStatus) +
            ",Billable:" + JSON.stringify(Billable) +
            ",WidthWise:" + JSON.stringify(WidthWise) +
            ",RecvdAgainst:" + JSON.stringify(RecvdAgainst) +
            ",Party:" + JSON.stringify(Party) +
            ",BillIn:" + JSON.stringify(BillIn) +
            ",Sample:" + JSON.stringify(Sample) +
            ",ChallanNO:" + JSON.stringify(ChallanNO) +
            ",ChallanDate:" + JSON.stringify(ChallanDate) +
            ",AllPO_No:" + JSON.stringify(AllPO_No) +
            ",InvNO:" + JSON.stringify(InvNO) +
            ",InvDate:" + JSON.stringify(InvDate) +
            ",GateEntryNo:" + JSON.stringify(GateEntryNo) +
            ",GateEntryDate:" + JSON.stringify(GateEntryDate) +
            ",PartyChallanNo:" + JSON.stringify(PartyChallanNo) +
            ",PartyChallanDate:" + JSON.stringify(PartyChallanDate) +
            ",AuditRemarks:" + JSON.stringify(AuditRemarks) +
            ",UserId:" + JSON.stringify(UserId) +
            ",Compcode:" + JSON.stringify(Compcode) +
            ",Mattype:" + JSON.stringify(Mattype) +
            ",Company:" + JSON.stringify(Company) +
            ",Factory:" + JSON.stringify(Factory) +
            ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) +
            ",GRNType:" + JSON.stringify(GRNType) +
            ",Mode:" + JSON.stringify(Mode) +
            ",ImportGSTstr:" + JSON.stringify(ImportGSTstr) +
            ",ImportValueINUSB:" + JSON.stringify(ImportValueINUSB) +
            ",ImportExchRateB:" + JSON.stringify(ImportExchRateB) +
            ",ImportValueININRB:" + JSON.stringify(ImportValueININRB) +
            ",ImportPort:" + JSON.stringify(ImportPort) +
            ",ImportBillOfEntry:" + JSON.stringify(ImportBillOfEntry) +
            ",ImportBillOfEntryDate:" + JSON.stringify(ImportBillOfEntryDate) +
            ",ShipMode:" + JSON.stringify(ShipMode) +
            ",TransporterName:" + JSON.stringify(TransporterName) +
            ",ShipBillNo:" + JSON.stringify(ShipBillNo) +
            ",ShipBillDate:" + JSON.stringify(ShipBillDate) +
            ",BaleDetail:" + JSON.stringify(BaleDetail) +
            ",Knits_Flag:" + JSON.stringify(Knits_Flag) +
            ",TotalAmt:" + JSON.stringify(TotalAmt) +
            ",AliasCompany:" + JSON.stringify(AliasCompany) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var MainRet = response.d.split('$');

            if (MainRet[0] == "DELETED") {
                alert('Record Deleted !');
                $('#BtnPrint').trigger('click');
                $("#TxtPrintGRNNo").val(MainRet[1]);
                $("#TxtTOPrintGRNNo").val(MainRet[1]);
                return;
            }
            if (parseInt(MainRet[0]) > 0) {
                alert('Record saved successfully  ! GRN # is ( ' + MainRet[1] + ' )');
                $('#BtnPrint').trigger('click');
                $("#TxtPrintGRNNo").val(MainRet[1]);
                $("#TxtTOPrintGRNNo").val(MainRet[1]);

                ResetPage();

                // PO Locked message Required again
                if (Mode == 0) {
                    if (PurchaseStatus == 'Purchase Order' || PurchaseStatus == 'Processor') {

                        var AllItems = GetSelectedItemfromDropDown('DVPONO');
                        if (CheckPOLock(AllItems, 0) == false) {
                            return;
                        }
                    }
                }
            }
            else {
                alert('Something going wrong  !');
                $('#BtnSave').show();
            }

        },
        error: function (textStatus, errorThrown) {
            alert('Something going wrong  !');
        }

    });
}
function GetMainGridJsonData() {

    var GRNType = $("#HGRNType").val();

    var GrdName = 'GrdGRNGrouped';
    if (GRNType == 'Ge')
        GrdName = 'GrdGRNGrouped';
    else
        GrdName = 'GrdGRNDetail';


    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();

    var CurrQty = 0;
    var Remark = "";
    var Width = "0";

    if (idDetails.length > 0) {
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];



            if (GRNType == 'Ge') {

                Remark = $('#TxtRemark' + CurrRow).val();
                Width = $('#txtwidth' + CurrRow).val();
                CurrQty = $('#TxtCurrQty' + CurrRow).val();
            }
            else {
                CurrQty = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CurrRecv');

                Remark = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Remarks');
                Width = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Width');
            }

            if (CurrQty > 0)
                checkAllZEroaddMode = 1;

            if (CurrQty < 0)
                checkAllMinusEntry += 1;

            GridJdata[Countarr] = {

                "PO_No": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PO_No')
                , "FabricId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'FabricId')
                , "PrintId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ColourId')
                , "QualityId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'QualityId')
                , "BuyerId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'BuyerId')
                , "StyleId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'StyleId')
                , "Key_number": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Key_number')
                , "UniqueId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'UniqueId')
                , "Rate": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Rate')
                , "POQty": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'POQty')
                , "ExtraQty": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ExtraQty')
                , "TotalRequired": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'TotalRequired')
                , "AlreadyRecvd": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'AlreadyRecvd')
                , "ToBeRecvdQty": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ToBeRecvdQty')
                , "CurrQty": CurrQty
                , "Remark": Remark
                , "Width": Width
                , "ExtraReason": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ExtraReason')
                , "FreshQty": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'FreshQty')
                , "FreeOfCost": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'FreeOfCost')
                , "FreeOfCostDebitNoteno": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'FreeOfCostDebitNoteno')
                , "FreeOfCostDebitNoteDate": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'FreeOfCostDebitNoteDate')
                , "DebitQty": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DebitQty')
                , "DebitReturn": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DebitReturn')
                , "DebitChallanNo": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DebitChallanNo')
                , "DebitChallanDate": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DebitChallanDate')
                , "DebitNoteNo": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DebitNoteNo')
                , "DebitNoteDate": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DebitNoteDate')
                , "CutandWaste": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CutandWaste')
                , "CutandWasteReturn": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CutandWasteReturn')
                , "CutandWasteChallanNo": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CutandWasteChallanNo')
                , "CutandWasteChallanDate": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CutandWasteChallanDate')
                , "CutandWasteDebitNoteNo": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CutandWasteDebitNoteNo')
                , "CutandWasteDebitNoteDate": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CutandWasteDebitNoteDate')
                , "CheckGSTType": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CheckGSTType')
                , "GrossQty": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'GrossQty')
                , "NetQty": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'NetQty')
                , "HSNCode": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'HSNCode')
                , "SACCode": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'SACCode')
                , "CurrConv": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CurrConv')
                , "ExeRate": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ExeRate')
                , "CurrRate": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CurrRate')
                , "CurrValue": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CurrValue')
                , "RateINR": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'RateINR')
                , "GSTPer": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'GSTPer')
                , "CGST": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CGST')
                , "SGST": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'SGST')
                , "IGST": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'IGST')
                , "TaxablePer": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'TaxablePer')
                , "OthtaxAmt": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OthtaxAmt')
                , "totalTaxableAmt": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'totalTaxableAmt')
                , "OthNonTaxableAmt": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OthNonTaxableAmt')
                , "RoundOff": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'RoundOff')
                , "Discount": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Discount')
                , "InvAmt": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'InvAmt')
                , "Edp_no": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Edp_no')
                , "Process": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Process')
                , "ProcessWF": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ProcessWF')
                , "UOMId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'UOMId')
                , "L_size": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'L_size')
                , "Style_fab_id": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Style_fab_id')
                , "Req_no": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Req_no')
                , "pounit": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'pounit')
                , "PO_Id": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PO_Id')
                , "Grn_Id": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Grn_Id')
                , "WithFab": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'WithFab')
                , "PurchaseTypeRowWise": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PurchaseTypeRowWise')
                , "DelFlag": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DelFlag')
                , "Emb_type": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Emb_type')
                , "Shrink_Per": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Shrink_Per')
                , "TCS_Per": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'TCS_Per')
                , "TCS_Value": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'TCS_Value')

                , "A_TaxableValue": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'A_TaxableValue')
                , "A_IGST_Per": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'A_IGST_Per')
                , "A_IGST_Amount": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'A_IGST_Amount')

                 

            }
            Countarr += 1;
        }
    }


    return GridJdata;
}
function CheckedAllItems(Ctrl, CtrlDDL) {

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
        $('#BtnExecute').removeClass('Button');
        $('#BtnExecute').addClass('btnNewHighlighted');
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
        $('#BtnExecute').removeClass('btnNewHighlighted');
        $('#BtnExecute').addClass('Button');
        $('#GrdGRNGrouped').jqGrid('GridUnload');
        $("#cb2").prop('checked', false)
        $("#GridArea").slideUp();
    }
}
function focusCampo(id) {
    var inputField = document.getElementById(id);
    if (inputField != null && inputField.value.length != 0) {
        if (inputField.createTextRange) {
            var FieldRange = inputField.createTextRange();
            FieldRange.moveStart('character', inputField.value.length);
            FieldRange.collapse();
            FieldRange.select();
        } else if (inputField.selectionStart || inputField.selectionStart == '0') {
            var elemLen = inputField.value.length;
            inputField.selectionStart = elemLen;
            inputField.selectionEnd = elemLen;
            inputField.focus();
        }
    } else {
        inputField.focus();
    }
}
function GetSelectedItemfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataId + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;

}
function CheckPOLock(PONo, Type) {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var GRNNO = $("#TxtGRNNO").val();
    var Grn_date = $("#TxtGrnDate").val();
    var Process = $('#DDLFabricType').find('option:selected').text();
    var result = true;

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckReqLock",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(Compcode), PONo: JSON.stringify(PONo), MatType: JSON.stringify(MatType)
                , GRNNO: JSON.stringify(GRNNO), Grn_date: JSON.stringify(Grn_date), Process: JSON.stringify(Process)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var msg = response.d;
                if (response.d != '') {
                    result = false;
                    if (Type == 0)
                        alert(msg.toString());
                    return;

                }
                else
                    result = true;

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


    return result;

}
function GetImportGSTData() {
    var RowWiseImportGST = '';
    var idDetails = jQuery("#GrdIGSTBreakup").getDataIDs();

    if (idDetails.length > 0) {
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            var TaxableValue1 = parseFloat($('#TextTaxableValue-' + CurrRow).val().trim() == '' ? '0' : $('#TextTaxableValue-' + CurrRow).val());
            var IGST_per1 = parseFloat($('#TextIGST_per-' + CurrRow).val() == '' ? '0' : $('#TextIGST_per-' + CurrRow).val());
            var IGST_Amount1 = parseFloat($('#TextIGST_Amount-' + CurrRow).val() == '' ? '0' : $('#TextIGST_Amount-' + CurrRow).val());

            if (TaxableValue1 != 0) {
                RowWiseImportGST += TaxableValue1 + "#" + IGST_per1 + "#" + IGST_Amount1 + "$";
            }
        }
    }
    return RowWiseImportGST;
}
function ImportCal() {
    var CurrINUS$ = parseFloat($('#TxtValueINUSB').val().trim() == '' ? '0' : $('#TxtValueINUSB').val());
    var CurrExchRate = parseFloat($('#TxtExchRateB').val().trim() == '' ? '0' : $('#TxtExchRateB').val());
    var CalcVal = (CurrINUS$ * CurrExchRate).toFixed(2);
    $('#TxtValueININRB').val(CalcVal);
}
function Bind_EditGrnFields(Grn_No, Compcode) {
    var GRNType = $("#HGRNType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindEditGrnFields",
            contentType: "application/json; charset=utf-8",
            data: { Grn_No: JSON.stringify(Grn_No), Compcode: JSON.stringify(Compcode) },
            dataType: "json",
            async: true,
            success: function (response) {
                $.each(response.d, function () {
                    $('#DDLRecvdAgainst').html('');

                    var Grn_ag = this.Grn_ag.trim();

                    // var optionExists = ($('#DDLRecvdAgainst option[value=' + Grn_ag + ']').length > 0);
                    //   if (!optionExists) {
                    $('#DDLRecvdAgainst').append("<option selected='selected' value='" + Grn_ag + "'>" + Grn_ag + "</option>");
                    //  }

                    //$('#DDLRecvdAgainst').val(this.Grn_ag).find('option:selected');


                    var VendorId = this.Vendor;
                    var Bill_inId = this.Bill_in;

                    GetVendorGSTType(VendorId);

                    var PO_No = this.PO_No;

                    if (this.Import == 1) {
                        $('#BtnImportGSTDetail').show();
                        $('#BtnImportGSTDetail').show();
                    }
                    else {
                        $('#BtnImportGSTDetail').hide();
                        $('#BtnImportGSTDetail').hide();
                    }


                    //if (this.Fabric_Type == 'Grey')
                    //    $('#BtnBaleDetail').show();
                    //else
                    //    $('#BtnBaleDetail').hide();
                   // $('#BtnBaleDetail').show();

                    $('#DDLFabricType').val(this.Fabric_Type).find('option:selected');
                    $('#DDLPurchaseType').val(this.Import).find('option:selected');
                    //  $('#DDLPurchaseStatus').val(this.status).find('option:selected');
                    var Status = this.status;

                    $("#DDLPurchaseStatus option").each(function () {
                        if ($(this).html() == Status) {
                            $(this).attr("selected", "selected");
                            return;
                        }
                    });

                    //$('#DDLPurchaseStatus option[text=' + Status + ']').attr("selected", "selected");

                    var Sample = this.Sample;
                    $('#DDLSample').val(Sample).attr("selected", "selected");

                    //$('#DDLSample option[text=' + Sample + ']').attr("selected", "selected");

                    $('#TxtAuditRemarks').val(this.Audit_remarks);
                    $('#TxtInvNO').val(this.Invoice_No);
                    $('#TxtInvDate').val(this.Invoice_dt);
                    $('#TxtGateEntryNo').val(this.GateEntryNo);

                    //if (this.GateEntryNo != "" ) {
                    //    $('#TxtGateEntryNo').attr("disabled", true);
                    //    $('#TxtGateEntryDate').attr("disabled", true);
                    //    $("#TxtGateEntryDate").datepicker("destroy");
                    //}
                    //else {
                    $("#TxtGateEntryDate").datepicker("destroy");
                    $('#TxtGateEntryNo').attr("disabled", false);
                    $('#TxtGateEntryDate').attr("disabled", false);
                    GetEntryMinMaxDate($('#TxtGrnDate').val());
                    //}
                    $('#TxtGateEntryDate').val(this.GateEntryDt);
                    $('#TxtGateEntryDate').attr("readonly", "readonly");


                    if (this.Billable == 1)
                        $('#ChkBillable').prop('checked', true);
                    else
                        $('#ChkBillable').prop('checked', false);

                    if (this.Width_Wise == 1)
                        $('#ChkWidthWise').prop('checked', true);
                    else
                        $('#ChkWidthWise').prop('checked', false);

                    $("#DDLCompany").igCombo("value", this.AliasCompany);

                    BindParty(PO_No);
                    BindBill_In(PO_No)
                    //setTimeout(function () {
                    //    $("#DDLParty").igCombo("value", VendorId);
                    //    $("#DDLBillIn").igCombo("value", Bill_inId);
                    //    BindPO_No(PO_No);
                    //}, 500);

                    $('#txtChallanNO').val(this.Challanno);
                    $('#TxtChallanDate').val(this.Challandt);

                    var GRNType = $("#HGRNType").val();

                    var ArrReqNo = PO_No.split(',');

                    //var Arr = '[';

                    //for (var i = 0; i < ArrReqNo.length; i++) {
                    //    Arr += "'" + ArrReqNo[i] + "',";
                    //}
                    //Arr += ']';
                    setTimeout(function () {

                        $("#DDLParty").igCombo("value", VendorId);
                        $("#DDLBillIn").igCombo("value", Bill_inId);

                        if (GRNType != 'Ge') {
                            BindPO_No(PO_No);
                            $("#DVPONO").igCombo('value', ArrReqNo);
                        }


                        //if (GRNType != 'Ge') {
                        //    $("#DVPONO").igCombo('value', ArrReqNo);

                        //    //for (var i = 0; i < ArrReqNo.length; i++) {
                        //    //    $("#DVPONO").igCombo('value', ArrReqNo[i]);
                        //    //}
                        //}

                    }, 800);

                    $('#TxtValueINUSB').val(this.IMP_FOB_Value);
                    $('#TxtExchRateB').val(this.IMP_Conv_Rate);
                    $('#DDLPort').val(this.IMP_PORT).find('option:selected');

                    $('#txtBillOfEntry').val(this.IMP_BOE);
                    $('#txtBillOfEntryDate').val(this.IMP_BOE_DATE);

                    var ValueINR = parseFloat(this.IMP_FOB_Value) * parseFloat(this.IMP_Conv_Rate);
                    $('#TxtValueININRB').val(ValueINR);

                    //  Ship_Mode, Transporter, SB_No, SB_Dt

                    $("#DDLShipMode").igCombo("value", this.Ship_Mode);
                    $("#DDLTransporterName").igCombo("value", this.Transporter);

                    $('#TxtShipBillNo').val(this.SB_No);
                    $('#TxtShipBillDate').val(this.SB_Dt);


                    if (GRNType == 'Ge')
                        BindGRNGroupedGrid('', Grn_No, 1);
                    else {
                        BindGRNGroupedGrid('', Grn_No, 0);
                        BindGRNDetailGrid('', Grn_No);
                    }


                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPrintBuyer() {
    var Compcode = $("#HCompcode").val();
    var Filtertext = "";
    var MatType = $("#HMatType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPrintBuyer_Cs",
            contentType: "application/json; charset=utf-8",
            data: { Filtertext: JSON.stringify(Filtertext), Compcode: JSON.stringify(Compcode), MatType: JSON.stringify(MatType) },
            dataType: "json",
            success: function (response) {
                var sou = response.d;

                var Ctrl = 'DvPrintBuyer';

                $("#" + Ctrl).igCombo({

                    dataSource: sou,
                    width: 142,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 600,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPrintStyle() {


    var Compcode = $("#HCompcode").val();
    var Filtertext = "";
    var BuyerId = 0;
    BuyerId = $("#DvPrintBuyer").igCombo("value");
    var MatType = $("#HMatType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle_Cs",
            contentType: "application/json; charset=utf-8",
            data: { Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode) },
            dataType: "json",
            success: function (response) {
                var sou = response.d;

                var Ctrl = 'DvPrintStyle';
                $("#" + Ctrl).igCombo({

                    dataSource: sou,
                    width: 142,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 600,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPrintKeynumber() {

    var Compcode = $("#HCompcode").val();
    var Filtertext = "";
    var BuyerId = 0, StyleIds = 0;
    BuyerId = $("#DvPrintBuyer").igCombo("value");
    StyleIds = $("#DvPrintStyle").igCombo("value");
    var MatType = $("#HMatType").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindKeyNumber_Cs",
            contentType: "application/json; charset=utf-8",
            data: {
                Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
            },
            dataType: "json",
            success: function (response) {
                var sou = response.d;

                var Ctrl = 'DvPrintKey_Number';
                $("#" + Ctrl).igCombo({

                    dataSource: sou,
                    width: 142,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 600,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function PrintStyleWisePrinting(Preview) {

    var Compcode = $("#HCompcode").val();
    var BuyerId = 0, StyleIds = 0, Key_Number = '';
    if ($("#DvPrintBuyer").igCombo("value").length > 1)
        BuyerId = $("#DvPrintBuyer").igCombo("value");

    if ($("#DvPrintStyle").igCombo("value").length > 1)
        StyleIds = $("#DvPrintStyle").igCombo("value");

    if ($("#DvPrintKey_Number").igCombo("value").length > 1)
        Key_Number = $("#DvPrintKey_Number").igCombo("value");

    var MatType = $("#HMatType").val();

    var FromPrintGRNNo = $("#TxtPrintGRNNo").val();
    var TOPrintGRNNo = $("#TxtTOPrintGRNNo").val();
    var StyleWise = ($('#ChkStyleWisePrint').prop('checked') == true ? '1' : '0');

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetAllTypeGRN",
            contentType: "application/json; charset=utf-8",
            data: {
                Buyer: JSON.stringify(BuyerId), Style: JSON.stringify(StyleIds), Key_Number: JSON.stringify(Key_Number)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
                , FromPrintGRNNo: JSON.stringify(FromPrintGRNNo), TOPrintGRNNo: JSON.stringify(TOPrintGRNNo), StyleWise: JSON.stringify(StyleWise)
            },
            dataType: "json",
            success: function (response) {
                var RecordLen = (response.d).length;
                if (RecordLen == 0) {
                    alert('No Record to print !');
                    return;
                }
                $.each(response.d, function () {
                    if (this.DataId != '') {
                        PrintReport(this.DataId, Preview, "CGST");
                    }
                    if (this.DataValue != '') {
                        PrintReport(this.DataValue, Preview, "SCGST");
                    }

                    if (this.DataId == '' && this.DataValue == '') {
                        alert('No Record to print !');
                    }
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function GetAllLockedGRN() {

    var Compcode = $("#HCompcode").val();
    var BuyerId = 0, StyleIds = 0, Key_Number = '';
    if ($("#DvPrintBuyer").igCombo("value").length > 1)
        BuyerId = $("#DvPrintBuyer").igCombo("value");

    if ($("#DvPrintStyle").igCombo("value").length > 1)
        StyleIds = $("#DvPrintStyle").igCombo("value");

    if ($("#DvPrintKey_Number").igCombo("value").length > 1)
        Key_Number = $("#DvPrintKey_Number").igCombo("value");

    var MatType = $("#HMatType").val();

    var FromPrintGRNNo = $("#TxtPrintGRNNo").val();
    var TOPrintGRNNo = $("#TxtTOPrintGRNNo").val();
    var StyleWise = ($('#ChkStyleWisePrint').prop('checked') == true ? '1' : '0');

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetAllLockedGRN",
            contentType: "application/json; charset=utf-8",
            data: {
                Buyer: JSON.stringify(BuyerId), Style: JSON.stringify(StyleIds), Key_Number: JSON.stringify(Key_Number)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
                , FromPrintGRNNo: JSON.stringify(FromPrintGRNNo), TOPrintGRNNo: JSON.stringify(TOPrintGRNNo), StyleWise: JSON.stringify(StyleWise)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (this.DataId != '') {
                        alert('GRN # Locked Due to Extra Qty : ( ' + this.DataId + ')');

                    }
                    //else {
                    //    alert('No Record to print !');
                    //}
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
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
function PrintReport(GRN_No, Preview, GSTTYpe) {

    //var GRN_No = $('#TxtGRNNO').val();
    var AllPrintType = "";

    var Compcode = $("#HCompcode").val();
    var RepMode = ($('#ChkReportType').prop('checked') == true ? '1' : '0');

    $("input:checkbox[class=Chkprint]:checked").each(function () {
        AllPrintType += $(this).val() + ',';
    });

    AllPrintType = AllPrintType.slice(0, -1);

    var page = "/Reports/PrintReport.aspx?ChallanNo=" + GRN_No + "&CompCode=" + Compcode + "&MatType=F&ReportName=GRNREPORT&Option=1";
    page += "&Portrait=0&Locaton=GRN FAB PRINTING&ReportType=" + AllPrintType + "&RepMode=" + RepMode + "&Preview=" + Preview + "";

    window.open(page, 'popup_window' + GSTTYpe, 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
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
        position: ['center', 'center'],
    }).prev(".ui-dialog-titlebar").css("display", "none").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function ResetPage() {
    $('#BtnSave').val('Save');
    $('#BtnExecute').show();
    //  $('#DDLFabricType').val('Process').find('option:selected');
    //  $('#DDLPurchaseType').val(2).find('option:selected');
    //   $('#DDLPurchaseStatus').val(0).find('option:selected');
    $('#ChkBillable').prop('checked', true);
    $('#ChkWidthWise').prop('checked', false);
    $('#DDLRecvdAgainst').val(0).find('option:selected');
    //$('#DDLParty').val(0).find('option:selected');
    //$('#DDLBillIn').val(0).find('option:selected');

    BindParty('');
    BindBill_In('');
    $('#DDLSample').val('').find('option:selected');
    $('#txtChallanNO').val('');
    $('#TxtChallanDate').val('');
    $('#BtnSave').show();

    BindPO_No('');
    $('#GrdGRNGrouped').jqGrid('clearGridData');
    $('#GrdGRNDetail').jqGrid('clearGridData');

    $("#cb1").prop('checked', true)
    $("#GridFilter").slideDown();

    $("#cb2").prop('checked', false)
    $("#GridArea").slideUp();

    GenerateGRNNo();

    $('#TxtValueINUSB').val(0);
    $('#TxtExchRateB').val(1);
    $('#TxtValueININRB').val(0);
    $('#GrdGRNDetail').jqGrid('clearGridData');
    BindIGSTBreakUp('');
    $('#DDLPort').val('INDEL4').find('option:selected');
    $('#txtBillOfEntry').val('');
    $('#txtBillOfEntryDate').val('');
    $('#TxtInvNO').val('');
    $('#TxtInvDate').val('');
    $('#TxtGateEntryNo').val('');
    $('#TxtGateEntryDate').val('');
    $("#DDLShipMode").igCombo("deselectAll");
    $("#DDLTransporterName").igCombo("deselectAll");
    $('#TxtShipBillNo').val('');
    $('#TxtShipBillDate').val('');
    var GRNType = $("#HGRNType").val();
    if (GRNType != 'Ge') {
        $("#DVPONO").igCombo("deselectAll");
    }
    EnableDisable(1);

    checkAllZEroaddMode = 0;
    checkAllMinusEntry = 0;
}
function EnableDisable(Type) {
    
    var GRNType = $("#HGRNType").val();

    GRNType = $("#HGRNType").val();
    if (GRNType != 'Ge') {
        if (Type == 0   ) {
            $("#DDLParty").igCombo({ disabled: true });
            $("#DDLBillIn").igCombo({ disabled: true });
        }
        else {
            $("#DDLParty").igCombo({ disabled: false });
            $("#DDLBillIn").igCombo({ disabled: false });
        }
    }
    else {
        $("#DDLParty").igCombo({ disabled: false });
        $("#DDLBillIn").igCombo({ disabled: false });
    }

    if (Mandate == 1) {
        $("#DDLParty").igCombo({ disabled: true });
        $("#DDLBillIn").igCombo({ disabled: true });
    }

    if (Type == 0) {

        if (GRNType != 'Ge') {
            $("#DVPONO").igCombo({ disabled: true });
        }

        $("#DDLFabricType").prop('disabled', true);
        $('#DDLPurchaseType').prop('disabled', true);
        $('#DDLPurchaseStatus').prop('disabled', true);
        $('#DDLRecvdAgainst').prop('disabled', true);
        $('#DDLSample').prop('disabled', true);
        // $('#txtChallanNO').prop('disabled', true);
        // $('#TxtChallanDate').prop('disabled', true);
        $('#TxtGrnDate').prop('disabled', true);
        $('#ChkWidthWise').prop('disabled', true);
    }
    else {
        //$("#DDLParty").igCombo({ disabled: false });
        //$("#DDLBillIn").igCombo({ disabled: false });
        if (GRNType != 'Ge') {
            $("#DVPONO").igCombo({ disabled: false });
        }
        $("#DDLFabricType").prop('disabled', false);
        $('#DDLPurchaseType').prop('disabled', false);
        $('#DDLPurchaseStatus').prop('disabled', false);
        $('#DDLRecvdAgainst').prop('disabled', false);
        $('#DDLSample').prop('disabled', false);
        //   $('#txtChallanNO').prop('disabled', false);
        //  $('#TxtChallanDate').prop('disabled', false);
        $('#TxtGrnDate').prop('disabled', false);
        $('#ChkWidthWise').prop('disabled', false);
    }

}
function ValidateGRNGridSaving() {
    var PurchaseStatus = $('#DDLPurchaseStatus').find('option:selected').val();
    var Knits_Flag = $("#HKnits_Flag").val();
    var Mattype = $("#HMatType").val();

    var Party = $("#DDLParty").igCombo("value");
    var BillIn = $("#DDLBillIn").igCombo("value");
    if (Party == '' || Party == '0') {
        alert('Please select party !');
        return false;
    }


    var GRNType = $("#HGRNType").val();
    var GrdName = 'GrdGRNGrouped';
    //  if (GRNType == 'Ge')
    GrdName = 'GrdGRNGrouped';
    // else
    //  GrdName = 'GrdGRNDetail';

    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();
    var CheckDel = 0;

    if (idDetails.length > 0) {
        var TotalCurrQty = 0;

        var TotalFQty_issue = 0, TotalAQty_issue = 0, TotalAlreadyRecvd = 0;

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            var HSNCode = $('#' + GrdName).jqGrid('getCell', CurrRow, 'HSNCode');
            var SACCode = $('#' + GrdName).jqGrid('getCell', CurrRow, 'SACCode');
            var UOM = $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOM');
            var Category = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Category');
            var DelFlag = $('#' + GrdName).jqGrid('getCell', CurrRow, 'DelFlag');
            var WidthReq = $('#' + GrdName).jqGrid('getCell', CurrRow, 'WidthReq');
            var WithFabCheck = $('#' + GrdName).jqGrid('getCell', CurrRow, 'WithFabCheck');
            var WithAccCheck = $('#' + GrdName).jqGrid('getCell', CurrRow, 'WithAccCheck');

            var Width = $('#txtwidth' + CurrRow).val().trim() == '' ? '0' : $('#txtwidth' + CurrRow).val();

            var FQty_issue = 0, AQty_issue = 0, RowQty = 0;

            FQty_issue = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'FQty_issue'));
            AQty_issue = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'AQty_issue'));
            AlreadyRecvd = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'AlreadyRecvd'));



            var Fabric = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Fabric');

            //  if (GRNType == 'Ge') {
            RowQty = parseFloat($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());

            if (RowQty < 0) {
                ROwHighLighted(CurrRow);
                alert('Qty can`t less than zero,Please contact to administrator !');
                return false;
            }

            if (WithFabCheck == "Y") {
                TotalFQty_issue += FQty_issue;
                TotalAQty_issue += AQty_issue;
                TotalAlreadyRecvd += AlreadyRecvd;
                TotalCurrQty += RowQty;
            }

            //}
            //else {
            //    RowQty = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'CurrRecv'));
            //    TotalCurrQty += RowQty;
            //}
            if (RowQty > 0) {
                if (GRNType == 'BO' || GRNType == 'Ge') {

                    if (UOM == 'KGS' && (Fabric.toString().toUpperCase().indexOf('YARN') > -1)) {
                    }
                    else {
                        if (Width == 0 && WidthReq == "Y") {
                            ROwHighLighted(CurrRow);
                            alert('Width Can`t be zero or blank !');
                            return false;
                        }
                    }
                }
            }

            if (RowQty == 0 || DelFlag == 1) {
                CheckDel = 1;
            }

            if (PurchaseStatus != 3) {
                if (RowQty != 0) {
                    if (HSNCode.trim() == '' && SACCode.trim() == '') {
                        ROwHighLighted(CurrRow);
                        GSTDetail(CurrRow);
                        return false;
                    }
                }
            }


            // Remove For Some Time after That Check and implement check as new Type discussed By Pawan sir
            if (WithFabCheck == "Y" && Knits_Flag == 'Y') {
                if (RowQty > 0) {

                    if ((RowQty + AlreadyRecvd) > FQty_issue) {
                        alert('Can`t enter more than Fabric Issued Qty ( ' + FQty_issue + ' ) !');
                        ROwHighLighted(CurrRow);
                        return false;
                    }
                }
            }

            if (WithAccCheck == "Y") {

                if (RowQty > 0) {
                    if ((RowQty + AlreadyRecvd) > AQty_issue) {
                        alert('Can`t enter more than Accessory Issued Qty ( ' + AQty_issue + ' ) !');
                        ROwHighLighted(CurrRow);
                        return false;
                    }
                }
            }
        }
    }
    else {
        alert('No Record (s) to save !');
        return false;
    }


    if (Knits_Flag != 'Y' && Mattype == 'F') {
        if ((TotalCurrQty + TotalAlreadyRecvd) > TotalFQty_issue) {
            alert('Can`t enter more than Fabric Total Issued Qty ( ' + TotalFQty_issue + ' ) !');
            return false;
        }
    }

    var GRNAmount = parseFloat($('#LblTotalAmt').text());
    var GSTType = $('#HGSTType').val();
    if (GSTType != 'I') {
        if (GRNType == 'Ge') {
            if (GRNAmount > 20000) {

                alert('General Grn invoice Amount can`t be more than 20000 .');
                return false;
            }
        }
    }


    //if (GRNType == 'Ge') {
    //    if (TotalCurrQty > 20000) {
    //        alert('General Grn Qty can`t be more than 20000 .');
    //        return false;
    //    }
    //}
    //$('#TxtGrnDate').val('02 jan 2019');

    var GrnDate = $('#TxtGrnDate').val().replace(/ /g, "/").replace(/-/g, "/");
    GrnDate = new Date(GrnDate);
    var today = new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate());
    // if (today.toString() !== GrnDate.toString()) { //Current Date  Delete change By Pawan Sir..

    var DelPer = $("#HDelPer").val();
    if ($("#BtnSave").val() === 'Update') {
        if (DelPer == 0) {
            if (CheckDel == 1) {
                alert('You are not authorised to delete item(s) !');
                return false;
            }
        }

    }
    // }

}
function ChangeKeyUp(RowNo, event) {
    var Width = parseInt($('#txtwidth' + RowNo).val().trim() == '' ? '0' : $('#txtwidth' + RowNo).val());
    if (Width > 100) {
        alert('Width can`t be more than 100..');
        $('#txtwidth' + RowNo).val(100);
    }

    var idGroupDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();
    var CurrDRow = 0;

    var Gwidth = $('#txtwidth' + RowNo).val();
    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'UniqueId');

    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');

        if (UniqueId == DUniqueId) {
            if (Gwidth != '')
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'Width', Gwidth);
            else
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'Width', ' ');
        }
    }
}
function BindTransporter() {
    var CompCode = $("#HCompcode").val();
    var Status = $('#DDLPurchaseStatus').find('option:selected').val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var GRNType = $("#HGRNType").val();
    var Mattype = $("#HMatType").val();
    var Knits_Flag = $("#HKnits_Flag").val();

    var Mode = 0;
    if ($("#BtnSave").val() === 'Update')
        Mode = 1;

    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindTransPorter",
            contentType: "application/json; charset=utf-8",
            data: {
                CompCode: JSON.stringify(CompCode), Status: JSON.stringify(Status), FabricType: JSON.stringify(FabricType)
                , GRNType: JSON.stringify(GRNType), Mode: JSON.stringify(Mode)
                , PurchaseType: JSON.stringify(PurchaseType), Knits_Flag: JSON.stringify(Knits_Flag), RecvdAgainst: JSON.stringify(RecvdAgainst)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;

                var Ctrl = 'DDLTransporterName';

                $("#" + Ctrl).igCombo({
                    dataSource: sou,
                    width: 137,
                    height: 28,
                    dropDownWidth: 350,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    virtualization: true,
                    autoComplete: true,
                    //   headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    itemTemplate: "<div>${DataValue}</div>",
                    placeHolder: "Please select a Item",
                    filterExprUrlKey: 'startsWith',
                    highlightMatchesMode: "startsWith",
                    filteringCondition: "startsWith",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },


                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function CheckCurrQty(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var CurrQty = "0";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var ToBeRecvdQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'ToBeRecvdQty'));
        ToBeRecvdQty = ToBeRecvdQty.toFixed(3);

        $('#TxtCurrQty' + CurrRow).val(ToBeRecvdQty);
        $('#GrdGRNGrouped').jqGrid('setCell', CurrRow, 'GrossQty', ToBeRecvdQty);
        ReplicateCurrQty(CurrRow);

    }

    GetTotalQty();
    GetTotalInvoiceAmt();

}
function GetTotalQty() {

    var POType = $("#HPOType").val();
    var idDetails = "";
    var CurrQty = 0;
    var TotInvAmt = 0;

    idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        CurrQty += parseFloat($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());
    }

    $('#LblTotalQty').text(CurrQty.toFixed(2));

}
function GetTotalInvoiceAmt() {
    var POType = $("#HPOType").val();
    var idDetails = "";
    var CurrQty = 0;
    var TotInvAmt = 0;

    idDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var TotalInvAmt = 0, OthtaxAmt = 0, RoundOff = 0, totalTaxableAmt = 0, GStPerQty = 0, GSQt = 0, OthNonTaxableAmt = 0, TCS_Value = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var GrossQty = 0;
        GrossQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'GrossQty') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'GrossQty'));
        if (GrossQty == 0) {
            GrossQty = parseFloat($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());
        }

        var RateINR = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'RateINR') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'RateINR'));
        var CurrRate = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CurrRate') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CurrRate'));
        if (RateINR == 0)
            RateINR = CurrRate;


        var Discount = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'Discount') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'Discount'));
        OthtaxAmt = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'OthtaxAmt') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'OthtaxAmt'));
        totalTaxableAmt = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'totalTaxableAmt') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'totalTaxableAmt'));
        var GSTPer = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'GSTPer') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'GSTPer'));
        RoundOff = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'RoundOff') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'RoundOff'));
        OthNonTaxableAmt = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'OthNonTaxableAmt') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'OthNonTaxableAmt'));
        TCS_Value += parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'TCS_Value') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'TCS_Value'));

        GSQt = (GrossQty * RateINR);
        GSQtWithoutDisc = GSQt - ((GSQt * Discount) / 100);

        GStPerQty += (GSQtWithoutDisc + ((GSQtWithoutDisc * GSTPer) / 100));
    }

    TotalInvAmt = GStPerQty + OthNonTaxableAmt + totalTaxableAmt;
    TotalInvAmt += parseFloat(TCS_Value.toFixed(2));
    TotalInvAmt += RoundOff;

    $('#LblTotalAmt').text(TotalInvAmt.toFixed(2));
}
function CalValueInUSDoller() {
    var POType = $("#HPOType").val();
    var idDetails = "";

    var TotValueInUSDoller = 0;

    idDetails = jQuery("#GrdGRNGrouped").getDataIDs();
    var TotalInvAmt = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var GrossQty = 0;
        GrossQty = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'GrossQty') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'GrossQty'));
        if (GrossQty == 0) {
            GrossQty = parseFloat($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());
        }

        var PORate = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'RoundOff') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'Rate'));

        var ValueInUSDoller = (GrossQty * PORate);
        TotValueInUSDoller += ValueInUSDoller;
    }



    $('#TxtValueINUSB').val(TotValueInUSDoller.toFixed(2));
    var ExeRate = parseFloat($('#GrdGRNGrouped').jqGrid('getCell', 1, 'ExeRate') == '' ? '0' : $('#GrdGRNGrouped').jqGrid('getCell', 1, 'ExeRate'));

    $('#TxtExchRateB').val(ExeRate);
    $('#TxtExchRateB').trigger('keyup');
}
function BindBaleEntry(Grn_No) {


    $('#GrdBaleEntry').jqGrid('GridUnload');
    $("#GrdBaleEntry").jqGrid({
        url: URL + "/BindBaleEntry",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Grn_No: Grn_No },
        colNames: ['Role No','Bale No', 'Quantity', 'Passed Qty', 'Rejected<br> Qty', 'Un Inspected<br>Qty', 'Shortage <br> Qty'],
        colModel: [
            { name: 'Role_No', index: 'Role_No', align: 'right', width: 100, formatter: TxtRole_No },
            { name: 'Bale_No', index: 'Bale_No', align: 'right', width: 100, formatter: TxtBale_No },
            { name: 'Quantity', index: 'Quantity', align: 'right', width: 100, formatter: TxtQuantity },
            { name: 'Passed_Qty', index: 'Passed_Qty', align: 'right', width: 100, formatter: TxtPassed_Qty },
            { name: 'Rejected_Qty', index: 'Rejected_Qty', align: 'right', width: 100, formatter: TxtRejected_Qty },
            { name: 'Un_InspectedQty', index: 'Un_InspectedQty', align: 'right', width: 100, formatter: TxtUn_InspectedQty },
            { name: 'Shortage_Qty', index: 'Shortage_Qty', align: 'right', width: 100, formatter: TxtShortage_Qty },
        ],

        height: 280,
        width: 770,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: true,
        cmTemplate: { sortable: false },
        resizeStop: function () {
        },
        loadComplete: function () {
            CalculateBaleEntryFooter('');

            $('#TxtBale_No').prop('disabled', true);
            $('#TxtQuantity').prop('disabled', true);
            $('#TxtPassed_Qty').prop('disabled', true);
            $('#TxtRejected_Qty').prop('disabled', true);
            $('#TxtUn_InspectedQty').prop('disabled', true);
            $('#TxtShortage_Qty').prop('disabled', true);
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
function TxtRole_No(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtRole_No' + options.rowId + '" value="' + rowObject.Role_No + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();">';
    return strRet;
}
function TxtBale_No(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtBale_No' + options.rowId + '" value="' + rowObject.Bale_No + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();">';
    return strRet;
}
function TxtQuantity(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtQuantity' + options.rowId + '" value="' + rowObject.Quantity + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();" onkeyup="CalculateBaleEntryFooter(this);">';
    return strRet;
}
function TxtPassed_Qty(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtPassed_Qty' + options.rowId + '" value="' + rowObject.Passed_Qty + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();" onkeyup="CalculateBaleEntryFooter(this);">';
    return strRet;
}
function TxtRejected_Qty(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtRejected_Qty' + options.rowId + '" value="' + rowObject.Rejected_Qty + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();" onkeyup="CalculateBaleEntryFooter(this);">';
    return strRet;
}
function TxtUn_InspectedQty(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtUn_InspectedQty' + options.rowId + '" value="' + rowObject.Un_InspectedQty + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();" onkeyup="AddNewRows(event,this);">';
    return strRet;
}
function TxtShortage_Qty(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtShortage_Qty' + options.rowId + '" value="' + rowObject.Shortage_Qty + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();"  disabled="disabled">';
    return strRet;
}
function AddNewRows(e, ctrl) {
    if (e.keyCode == 13) {
        GetBaleEntry(1);
    }

    CalculateBaleEntryFooter(ctrl);
}
function GetBaleEntry(Type) {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdBaleEntry").getDataIDs();

    var Countarr = 0;
    if (Type == 0) {
        for (var j = 0; j < 1; j++) {
            var CurrRow = idDetails[j];

            GridJdata[Countarr] = {

                "Role_No": 0
                ,"Bale_No": 0
                , "Quantity": 0
                , "Passed_Qty": 0
                , "Rejected_Qty": 0
                , "Un_InspectedQty": 0
                , "Shortage_Qty": 0
            }
            Countarr += 1;
        }
    }
    else {

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            GridJdata[Countarr] = {
                "Role_No": $('#TxtRole_No' + CurrRow).val()
                ,"Bale_No": $('#TxtBale_No' + CurrRow).val()
                , "Quantity": $('#TxtQuantity' + CurrRow).val()
                , "Passed_Qty": $('#TxtPassed_Qty' + CurrRow).val()
                , "Rejected_Qty": $('#TxtRejected_Qty' + CurrRow).val()
                , "Un_InspectedQty": $('#TxtUn_InspectedQty' + CurrRow).val()
                , "Shortage_Qty": $('#TxtShortage_Qty' + CurrRow).val()
            }
            Countarr += 1;
        }

        Countarr = idDetails.length;
        GridJdata[Countarr] = {
            "Role_No":0
            , "Bale_No": 0
            , "Quantity": 0
            , "Passed_Qty": 0
            , "Rejected_Qty": 0
            , "Un_InspectedQty": 0
            , "Shortage_Qty": 0
        }

    }

    var mydata = GridJdata;
    var Reccount = 0;
    jQuery("#GrdBaleEntry").jqGrid("clearGridData");
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdBaleEntry").jqGrid('addRowData', Reccount, mydata[i]);
    }

    $('#TxtBale_No' + (Countarr + 1)).focus();
    $('#TxtBale_No' + (Countarr + 1)).select();

    CalculateBaleEntryFooter('');
}
function CalculateBaleEntryFooter(Ctrl) {
    var idDetails = jQuery("#GrdBaleEntry").getDataIDs();

    var Quantity = 0, Passed_Qty = 0, Rejected_Qty = 0, Un_InspectedQty = 0, Shortage_Qty = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];

        Quantity += parseFloat($('#TxtQuantity' + CurrRow).val().trim() == '' ? '0' : $('#TxtQuantity' + CurrRow).val());
        Passed_Qty += parseFloat($('#TxtPassed_Qty' + CurrRow).val() == '' ? '0' : $('#TxtPassed_Qty' + CurrRow).val());
        Rejected_Qty += parseFloat($('#TxtRejected_Qty' + CurrRow).val() == '' ? '0' : $('#TxtRejected_Qty' + CurrRow).val());
        Un_InspectedQty += parseFloat($('#TxtUn_InspectedQty' + CurrRow).val() == '' ? '0' : $('#TxtUn_InspectedQty' + CurrRow).val());
        Shortage_Qty += parseFloat($('#TxtShortage_Qty' + CurrRow).val() == '' ? '0' : $('#TxtShortage_Qty' + CurrRow).val());
        var CtrId = $(Ctrl).attr('id');
        CalculateandvalidateBale(CurrRow, CtrId);
    }

    $('#GrdBaleEntry').jqGrid('footerData', 'set', { Bale_No: "" });
    $('#GrdBaleEntry').jqGrid('footerData', 'set', { Quantity: Quantity });
    $('#GrdBaleEntry').jqGrid('footerData', 'set', { Passed_Qty: Passed_Qty });
    $('#GrdBaleEntry').jqGrid('footerData', 'set', { Rejected_Qty: Rejected_Qty });
    $('#GrdBaleEntry').jqGrid('footerData', 'set', { Un_InspectedQty: Un_InspectedQty });
    $('#GrdBaleEntry').jqGrid('footerData', 'set', { Shortage_Qty: Shortage_Qty });


}
function CalculateandvalidateBale(CurrRow, Ctrl) {
    var Quantity = 0, Passed_Qty = 0, Rejected_Qty = 0, Un_InspectedQty = 0, Shortage_Qty = 0;



    Quantity = parseFloat($('#TxtQuantity' + CurrRow).val().trim() == '' ? '0' : $('#TxtQuantity' + CurrRow).val());
    Passed_Qty = parseFloat($('#TxtPassed_Qty' + CurrRow).val() == '' ? '0' : $('#TxtPassed_Qty' + CurrRow).val());
    Rejected_Qty = parseFloat($('#TxtRejected_Qty' + CurrRow).val() == '' ? '0' : $('#TxtRejected_Qty' + CurrRow).val());
    Un_InspectedQty = parseFloat($('#TxtUn_InspectedQty' + CurrRow).val() == '' ? '0' : $('#TxtUn_InspectedQty' + CurrRow).val());
    //Shortage_Qty = parseFloat($('#TxtShortage_Qty' + CurrRow).val() == '' ? '0' : $('#TxtShortage_Qty' + CurrRow).val());
    var TotOther = Passed_Qty + Rejected_Qty + Un_InspectedQty;
    $('#TxtShortage_Qty' + CurrRow).val(0);
    if (Quantity == 0) {
        $('#TxtPassed_Qty' + CurrRow).val(0);
        $('#TxtRejected_Qty' + CurrRow).val(0);
        $('#TxtUn_InspectedQty' + CurrRow).val(0);
    }
    if (Quantity < TotOther) {
        alert('Can`t enter more than Qty !');
        $('#' + Ctrl).val(0);
    }
    else {
        var BalQty = Quantity - TotOther;

        $('#TxtShortage_Qty' + CurrRow).val(BalQty);
    }
}
function GetBaleDetail() {
    var idDetails = jQuery("#GrdBaleEntry").getDataIDs();
    var Countarr = 0;
    var GridJdata = new Array();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var BaleNo = ($('#TxtBale_No' + CurrRow).val().trim() == '0' ? '' : $('#TxtBale_No' + CurrRow).val());

        if (BaleNo != '') {

            GridJdata[Countarr] = {
                "Role_No": $('#TxtRole_No' + CurrRow).val()
                ,"Bale_No": $('#TxtBale_No' + CurrRow).val()
                , "Quantity": $('#TxtQuantity' + CurrRow).val()
                , "Passed_Qty": $('#TxtPassed_Qty' + CurrRow).val()
                , "Rejected_Qty": $('#TxtRejected_Qty' + CurrRow).val()
                , "Un_InspectedQty": $('#TxtUn_InspectedQty' + CurrRow).val()
                , "Shortage_Qty": $('#TxtShortage_Qty' + CurrRow).val()
            }
            Countarr += 1;
        }
    }
    return GridJdata;
}

function ValidateOtherONSave() {
    //var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
    var RecvdAgainst = $('#DDLRecvdAgainst').find('option:selected').val();
    var ShipMode = $('#DDLShipMode').igCombo('value');

    var PurchaseType = $('#HImport').val();

    if (PurchaseType == 1 && RecvdAgainst != 'Issue Challan' && ShipMode != 'By Hand') {


        var TransporterName = $('#DDLTransporterName').igCombo('value');
        var ShipBillNo = $('#TxtShipBillNo').val();
        var ShipBillDate = $('#TxtShipBillDate').val();

        if (ShipMode == 0 || ShipMode.trim() == '') {
            alert('Ship Mode is Must In Imported GRN.');
            return false;
        }

        if (TransporterName == 0 || TransporterName.trim() == '') {
            alert('Transporter Name is Must In Imported GRN.');
            return false;
        }

        if (ShipBillNo == 0 || ShipBillNo.trim() == '') {
            alert('Shipping Bill No. is Must In Imported GRN.');
            return false;
        }

        if (ShipBillDate == 0 || ShipBillDate.trim() == '') {
            alert('Shipping Bill Date is Must In Imported GRN.');
            return false;
        }

        //var GrnDate = $('#TxtGrnDate').val().replace(/ /g, "/").replace(/-/g, "/");
        //GrnDate = new Date(GrnDate);
        //var ShipBillDate = ShipBillDate.replace(/ /g, "/").replace(/-/g, "/");
        //ShipBillDate = new Date(ShipBillDate);

        //if (ShipBillDate.toString() > GrnDate.toString()) {
        //    alert('Shipping Bill Date Should be less than GRN Date');
        //    return false;
        //}

    }

}
function ValidateActualGRNDate(Grndate, Type) {
    var GRNNO = $('#TxtGRNNO').val();
    var GRNType = GRNNO.substring(0, 13);

    var GrnDate = $('#TxtGrnDate').val();
    var Compcode = $("#HCompcode").val();


    var MatType = "F";

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/ValidatePerfectDate",
        dataType: 'json',
        async: false,
        data: "{GRNNO:" + JSON.stringify(GRNNO) + ",GRNType:" + JSON.stringify(GRNType) +
            ",GrnDate:" + JSON.stringify(GrnDate) + ",Compcode:" + JSON.stringify(Compcode) +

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
            alert('Something wrong ! Please Check ...');
            Success = false;//doesnt goes here

        }

    });
    //done after here
    return Success;
}
function CheckDuplicateInvoiceNo(lblhideId) {
    var txttxtInvoiceNo = $("#TxtInvNO").val();
    var txtInvoicedate = $("#TxtInvDate").val();
    var ddlvendor = 0;
    if ($("#DDLParty").igCombo('value').length > 0)
        ddlvendor = $("#DDLParty").igCombo('value');
    var Success = false;

    $.ajax(
        {
            type: 'POST',
            url: URL + "/CheckDuplicateInvoiceNo",
            contentType: "application/json; charset=utf-8",
            data: "{NewchallanNo:" + JSON.stringify(txttxtInvoiceNo) + ",InvoiceDate:" + JSON.stringify(txtInvoicedate) + ",Vendor:" + JSON.stringify(ddlvendor) + ",AllIds:" + JSON.stringify(lblhideId) + "}",
            dataType: "json",
            async: false,
            success: function (response) {
                var Retmsg = response.d;
                if (Retmsg.trim() != '0' && Retmsg.trim() != '') {
                    Success = false;
                    $('#Dvmsg').html('');

                    $('#Dvmsg').append(Retmsg.toString());

                    $("#DVAlert").dialog({
                        autoOpen: true,
                        modal: true,
                        draggable: false,
                        resizable: false,
                        width: 600,
                        height: 250,
                        title: 'Warning !',
                        position: ['center', 'center'],
                    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
                }
                else {
                    Success = true;
                }
            },
            failure: function (errMsg) {
                Success = false;
                $('#errorMessage').text(errMsg);

            }
        });

    return Success;
}
function GetAllGRNIds() {

    var GRNType = $("#HGRNType").val();

    var GrdName = 'GrdGRNGrouped';
    if (GRNType == 'Ge')
        GrdName = 'GrdGRNGrouped';
    else
        GrdName = 'GrdGRNDetail';

    var AllGrnIDs = '';

    var idDetails = jQuery("#" + GrdName).getDataIDs();

    if (idDetails.length > 0) {
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];
            var Grn_Id = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Grn_Id');
            AllGrnIDs += Grn_Id + ',';
        }
    }


    return AllGrnIDs;
}
function POHelp(event) {
    BindPOHelp();
}
function BindPOHelp() {
    var Compcode = $("#HCompcode").val();
    var PONos = GetSelectedItemfromDropDown('DVPONO');
    var PartyId = 0;
    PartyId = $("#DDLParty").igCombo("value");

    $('#GrdPOHelp').jqGrid('GridUnload');
    $("#GrdPOHelp").jqGrid({
        url: URL + "/BindPOHelp",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, PONos: PONos, PartyId: PartyId
        },
        colNames: ['PO#', 'PO Date', 'Fabric', 'Print', 'Colour', 'Quality', 'Ord. Qty', 'Recv.Qty', 'Bal. Qty.', 'Remark', 'Style No'],

        colModel: [
            { name: 'po_no', index: 'po_no', align: 'Left', width: 100, search: true },
            { name: 'po_date', index: 'po_date', align: 'Left', width: 100, search: true },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 150, search: true },
            { name: 'Print', index: 'Print', align: 'Left', width: 100, search: true },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 100, search: true },
            { name: 'Quality', index: 'Quality', align: 'Left', width: 100, search: true },
            { name: 'ordered_qty', index: 'ordered_qty', align: 'right', width: 60, search: false },
            { name: 'recvd_Qty', index: 'recvd_Qty', align: 'right', width: 60, search: false },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 60, search: false },
            { name: 'Remark', index: 'Remark', align: 'Left', width: 150, search: false },
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60, search: false },

        ],

        loadonce: true,
        viewrecords: true,
        height: 250,
        width: 800,
        rowNum: 50,
        ignoreCase: true,
        loadComplete: function () {

            $("#DvPOHelp").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                width: 830,
                height: 380,
                position: ['center', 'center'],
                title: 'PO # Help ...'

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        },
        onSelectRow: function (ids, e) {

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

    jQuery("#GrdPOHelp").jqGrid('filterToolbar', { autosearch: true, stringResult: false, searchOnEnter: true, defaultSearch: "cn", });


}
function ValidateGRN() {
    var GRNNO = $("#TxtGRNNO").val();
    var Compcode = $("#HCompcode").val();
    var Username = $("#HUsername").val();
    var Mattype = $("#HMatType").val();
    var Form_Type = "GRN";
    var GrnDate = $("#TxtGrnDate").val();

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/CheckPONoDaysValid",
        dataType: 'json',
        async: false,
        data: "{GRNNO:" + JSON.stringify(GRNNO) + ",GrnDate:" + JSON.stringify(GrnDate) + ",Compcode:" + JSON.stringify(Compcode)
            + ",Username:" + JSON.stringify(Username) + ",Mattype:" + JSON.stringify(Mattype) + ",Form_Type:" + JSON.stringify(Form_Type) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var Retstr = response.d;
            var strArr = Retstr.split('$');

            if (parseInt(strArr[0]) == 0) {
                alert('GRN Date range not match to your right days,so you can`t edit.. !');
                $("#TxtGrnDate").val(strArr[1]);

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
function GetVendorGSTType(Vendor) {

    var Compcode = $("#HCompcode").val();

    $.ajax(
        {

            type: "GET",
            url: URL + "/GetPartyGSTType",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { Vendor: JSON.stringify(Vendor), Compcode: JSON.stringify(Compcode) },
            dataType: "json",
            success: function (response) {
                var retData = response.d;
                var ArrData = retData.split('$');
                var Import = 2;
                var SecondArr = ArrData[1].trim();

                if (SecondArr == 1)
                    Import = 1;
                else
                    Import = 2;
                $('#HGSTType').val(ArrData[0]);
                $('#HImport').val(Import);

                DlgHeight = 200;
                if (Import == 1) {
                    DlgHeight = 250;
                    $('#TrShipMentDetail1').show();
                    $('#TrShipMentDetail2').show();
                    $('#BtnImportGSTDetail').show();

                }
                else {
                    $('#TrShipMentDetail1').hide();
                    $('#TrShipMentDetail2').hide();
                    $('#BtnImportGSTDetail').hide();
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function ValidateStock(Type) {
    var RowNo = 0;

    if (Type == 1)
        RowNo = $("#DlgGRNBreakup").data('RowNo');

    var Compcode = $("#HCompcode").val();
    var GridMaindata = GetSummaryData(Type, RowNo);

    var GRNType = $("#HGRNType").val();
    if (GRNType == 'Ge') {

        if ($("#BtnSave").val() === 'Update') {
            var OldData = OldItemData();
            GridMaindata = GridMaindata.concat(OldData);
        }
    }

    var Mode = 0;
    if ($("#BtnSave").val() === 'Update')
        Mode = 1;

    var Grn_No = $("#TxtGRNNO").val();
    var ToBeBreakQty = $("#TxtToBeBreakQty").val();

    var Success = false;

    $.ajax({
        type: "POST",
        url: URL + "/StockDetail",
        dataType: 'json',
        async: false,
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
            ",Compcode:" + JSON.stringify(Compcode) +
            ",Knits_Flag:" + JSON.stringify("N") +
            ",IssueType:" + JSON.stringify("") +
            ",GRN_No:" + JSON.stringify(Grn_No) +
            ",ToBeBreakQty:" + JSON.stringify(ToBeBreakQty) +
            ",Type:" + JSON.stringify(Type) +
            ",Mode:" + JSON.stringify(Mode) +

            "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d == '') {
                Success = true;
            }
            else {
                alert(response.d);
                Success = false;
                return
            }

        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }

    });
    //done after here
    return Success;

}
function GetSummaryData(Type, RowNo) {
    var GrdName = 'GrdGRNGrouped';
    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();

    if (RowNo == 0) {

        if (idDetails.length > 0) {
            var Countarr = 0;
            for (var j = 0; j < idDetails.length; j++) {


                var CurrRow = idDetails[j];
                CurrQty = ($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());

                var Process = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Process');
                var ProcessWF = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ProcessWF');
                if (ProcessWF != "") {
                    Process = ProcessWF;
                }

                var PO_No = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PO_No');
                var Fabric = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Fabric');
                var Print = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Print');
                var Colour = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Colour');
                var Quality = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Quality');
                var UOM = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'UOM');
                var ShowItem = "";
                ShowItem += PO_No + ' ' + Fabric + ' ' + Print + ' ' + Colour + ' ' + Quality + ' ' + Process + ' ' + UOM;

                GridJdata[Countarr] = {

                    "PO_No": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PO_No')
                    , "FabID": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'FabricId')
                    , "PrintID": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PrintId')
                    , "ColorID": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ColourId')
                    , "QualityID": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'QualityId')
                    , "Width": ($('#txtwidth' + CurrRow).val().trim() == '' ? '0' : $('#txtwidth' + CurrRow).val())
                    , "BuyerId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'BuyerId')
                    , "StyleId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'StyleId')
                    , "Key_Number": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Key_number')
                    , "UOM": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'UOMId')
                    , "Process": Process
                    , "CurrQty": CurrQty
                    , "PurchaseType": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PurchaseTypeRowWise')
                    , "ShowItem": ShowItem
                }
                Countarr += 1;
            }
        }
    }
    else {
        if (idDetails.length > 0) {
            var Countarr = 0;

            var CurrRow = RowNo;
            CurrQty = ($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());

            var Process = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Process');
            var ProcessWF = $('#' + GrdName).jqGrid('getCell', CurrRow, 'ProcessWF');
            if (ProcessWF != "") {
                Process = ProcessWF;
            }

            var PO_No = $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No');
            var Fabric = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Fabric');
            var Print = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Print');
            var Colour = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Colour');
            var Quality = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Quality');
            var UOM = $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOM');
            var ShowItem = "";
            ShowItem += PO_No + ' ' + Fabric + ' ' + Print + ' ' + Colour + ' ' + Quality + ' ' + Process + ' ' + UOM;

            GridJdata[Countarr] = {

                "PO_No": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No')
                , "FabID": $('#' + GrdName).jqGrid('getCell', CurrRow, 'FabricId')
                , "PrintID": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PrintId')
                , "ColorID": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ColourId')
                , "QualityID": $('#' + GrdName).jqGrid('getCell', CurrRow, 'QualityId')
                , "Width": ($('#txtwidth' + CurrRow).val().trim() == '' ? '0' : $('#txtwidth' + CurrRow).val())
                , "BuyerId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'BuyerId')
                , "StyleId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'StyleId')
                , "Key_Number": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Key_number')
                , "UOM": $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOMId')
                , "Process": Process
                , "CurrQty": CurrQty
                , "PurchaseType": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PurchaseTypeRowWise')
                , "ShowItem": ShowItem
            }
            Countarr += 1;

        }

    }

    return GridJdata;
}
function OldItemData() {

    var GrdName = 'GrdGRNGrouped';
    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();

    var Countarr = 0;
    for (var j = 0; j < idDetails.length; j++) {


        var CurrRow = idDetails[j];
        CurrQty = ($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());

        var Process = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Process');
        var ProcessWF = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ProcessWF');
        if (ProcessWF != "") {
            Process = ProcessWF;
        }

        var PO_No = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PO_No');
        var Fabric = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Fabric');
        var Print = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Print');
        var Colour = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Colour');
        var Quality = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Quality');
        var UOM = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'UOM');
        var ShowItem = "";
        ShowItem += PO_No + ' ' + Fabric + ' ' + Print + ' ' + Colour + ' ' + Quality + ' ' + Process + ' ' + UOM;

        Process = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldProcess');
        ProcessWF = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldProcessWF');

        if (ProcessWF != "") {
            Process = ProcessWF;
        }

        GridJdata[Countarr] = {

            "PO_No": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PO_No')
            , "FabID": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldFabricId')
            , "PrintID": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldPrintId')
            , "ColorID": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldColourId')
            , "QualityID": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldQualityId')
            , "Width": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldWidth')
            , "BuyerId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldBuyerId')
            , "StyleId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldStyleId')
            , "Key_Number": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldKey_number')
            , "UOM": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldUOMId')
            , "Process": Process
            , "CurrQty": 0
            , "PurchaseType": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'OldPurchaseTypeRowWise')
            , "ShowItem": ShowItem
        }
        Countarr += 1;
    }

    return GridJdata;
}
function _BindStyle() {
    var Buyer = GetSelectedValue("Dv_Buyer");
    BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { StyleType: 1, width: 250, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: false });

}
function _BindKey_Number() {
    var Style = GetSelectedValue("Dv_Style");
    BindMultiKeyNoApi('Dv_KeyNumber', Style, 0, 0, { OrderType: 1, width: 250, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: false });

}
function OpenGRN_Breakup(Ctrl, RowNo) {
    $("#RdStyle").val(0).prop('checked', true);
    $('#RowBuyerStyle').show();
    $('#TxtToBeBreakQty').val(0);

    $("#DlgGRNBreakup").data('RowNo', RowNo);
    $('#BtnBreakGRN').show();
    ROwHighLighted(RowNo);
    var GRNType = $("#HGRNType").val();
    var GrdName = 'GrdGRNGrouped';

    var UniqueId = $('#' + GrdName).jqGrid('getCell', RowNo, 'UniqueId');
    var CurrQty = $('#TxtCurrQty' + RowNo).prop('title');
    if (CurrQty <= 0)
        return;

    $('#LblMaterial').text(UniqueId);


    BindMultiPartyApi("Dv_Buyer", 1, { width: 250, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });

    $("#DlgGRNBreakup").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 1000,
        height: 250,
        position: ['center', 'center'],
        title: 'GRN Qty. is ( ' + CurrQty + ' )',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("color", "blue").css("padding-left", "15px").css("font-family", "Calibri");

}

//function OpenBale_Breakup(Ctrl, RowNo) {
//    //$("#RdStyle").val(0).prop('checked', true);
//    //$('#RowBuyerStyle').show();
//    //$('#TxtToBeBreakQty').val(0);

//    //$("#DlgGRNBreakup").data('RowNo', RowNo);
//    //$('#BtnBreakGRN').show();
//    //ROwHighLighted(RowNo);
//    //var GRNType = $("#HGRNType").val();
//    //var GrdName = 'GrdGRNGrouped';

//    //var UniqueId = $('#' + GrdName).jqGrid('getCell', RowNo, 'UniqueId');
//    //var CurrQty = $('#TxtCurrQty' + RowNo).prop('title');
//    //if (CurrQty <= 0)
//    //    return;

//    //$('#LblMaterial').text(UniqueId);


//    //BindMultiPartyApi("Dv_Buyer", 1, { width: 250, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });
//    console.log(BaleDetail);

//    $("#jqGrid").jqGrid({
//        //url: BaleDetail,
//        data: BaleDetail,
//        editurl: 'clientArray',
//        datatype: "local",
//        add: true,
//        colModel: [
//            {
//                label: "",
//                name: 'RowID',
//                width: 75,
//                align: 'right',

//            },
//            {
//                label: "RollNo",
//                name: 'RollNo',
//                align: 'right',
//                width: 80,
//                editable: true // must set editable to true if you want to make the field editable
//            },
//            {
//                label: "BaleNo",
//                name: 'BaleNo',
//                width: 80,
//                align: 'right',
//                editable: true
//            } 
//        ],
//        sortname: 'EmployeeID',
//        loadonce: true,
//        viewrecords: true,
//        onSelectRow: editRow, // the javascript function to call on row click. will ues to to put the row in edit mode
//        width: 60,
//        height: 400,
//        rowNum: 10,
//        pager: "#jqGridPager"
//    });



//    $("#DvBaleEntry").dialog({
//        autoOpen: true,
//        modal: true,
//        draggable: true,
//        resizable: false,
//        width: 1000,
//        height: 250,
//        position: ['center', 'center'],
//        title: 'GRN Qty. is ',
//    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("color", "blue").css("padding-left", "15px").css("font-family", "Calibri");

//    $("#btnAddNewBale").click(function () {
//        //jQuery("#jqGrid").addRowData(0, "");
//        jQuery("#jqGrid").jqGrid('addRowData', 4, "");
//    })

//    $("#jqGrid").navButtonAdd('#pager', {
//        caption: "Add",
//        buttonicon: "ui-icon-plus",
//        onClickButton: addRow,
//        position: "last",
//        title: "",
//        cursor: "pointer"
//    });


//}

var lastSelection;
function addRow() {
    $("#jqGrid").jqGrid('addRow', "new");
}

function editRow(id) {
    if (id && id !== lastSelection) {
        var grid = $("#jqGrid");
        grid.jqGrid('restoreRow', lastSelection);
        grid.jqGrid('editRow', id, { keys: true });
        lastSelection = id;
    }
}

function GetSelectedValue(Dropdown) {

    var SelectedValue = '0';

    var items = $("#" + Dropdown).igCombo('selectedItems');

    if (items != null) {
        $.each(items, function (index) {
            if (Dropdown == "Dv_Buyer")
                SelectedValue = items[index].data.Id;
            else if (Dropdown == "Dv_Style")
                SelectedValue = items[index].data.DataID;
            else
                SelectedValue = items[index].data.DataId;
        });
    }

    return SelectedValue;
}
function BreakGoodsReceiving() {
    var TransferGRNType = $("input[name='TransferGRN']:checked").val();

    var NewBuyer = '0';
    if ($("#Dv_Buyer").igCombo("value").length != 0)
        NewBuyer = $("#Dv_Buyer").igCombo("value");

    var NewStyle = '0';
    if ($("#Dv_Style").igCombo("value").length != 0)
        NewStyle = $("#Dv_Style").igCombo("value");

    var NewKeyNumber = '';
    if ($("#Dv_KeyNumber").igCombo("value").length != 0)
        NewKeyNumber = $("#Dv_KeyNumber").igCombo("value");

    var RowNo = $("#DlgGRNBreakup").data('RowNo');
    var GridMaindata = GetGridJsonData_For_Break(RowNo);
    var UserId = $("#HUserId").val();
    var Username = $("#HUsername").val();
    var Compcode = $("#HCompcode").val();

    var Grn_No = $("#TxtGRNNO").val();
    var ToBeBreakQty = $("#TxtToBeBreakQty").val();



    $.ajax({
        type: 'POST',
        url: URL + "/BreakGRN",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
            ",Grn_No:" + JSON.stringify(Grn_No) +
            ",Compcode:" + JSON.stringify(Compcode) +
            ",UserId:" + JSON.stringify(UserId) +
            ",Username:" + JSON.stringify(Username) +
            ",NewBuyer:" + JSON.stringify(NewBuyer) +
            ",NewStyle:" + JSON.stringify(NewStyle) +
            ",NewKeyNumber:" + JSON.stringify(NewKeyNumber) +
            ",TransferGRNType:" + JSON.stringify(TransferGRNType) +
            ",ToBeBreakQty:" + JSON.stringify(ToBeBreakQty) +

            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var GRNType = $("#HGRNType").val();
            var MainRet = response.d;
            if (parseInt(MainRet) > 0) {
                alert('Qty. Transfered successfully !');

                if (GRNType == 'Ge')
                    BindGRNGroupedGrid('', Grn_No, 1);
                else {
                    BindGRNGroupedGrid('', Grn_No, 0);
                    BindGRNDetailGrid('', Grn_No);
                }
            }
            else {
                alert('Something going wrong  !');
            }

        },
        error: function (textStatus, errorThrown) {
            alert('Something going wrong  !');
        }

    });
}
function GetGridJsonData_For_Break(CurrRow) {

    var GRNType = $("#HGRNType").val();
    var GrdName = 'GrdGRNGrouped';
    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();

    var CurrQty = 0;
    var Remark = "";
    var Width = "0";
    var Countarr = 0;

    //  if (GRNType == 'Ge') {
    Remark = $('#TxtRemark' + CurrRow).val();
    Width = $('#txtwidth' + CurrRow).val();
    CurrQty = $('#TxtCurrQty' + CurrRow).prop('title');

    //}
    //else {
    //    CurrQty = $('#' + GrdName).jqGrid('getCell', CurrRow, 'CurrRecv');
    //    Remark = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Remarks');
    //    Width = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Width');
    //}

    GridJdata[Countarr] = {

        "PO_No": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No')
        , "FabricId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'FabricId')
        , "PrintId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PrintId')
        , "ColourId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ColourId')
        , "QualityId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'QualityId')
        , "BuyerId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'BuyerId')
        , "StyleId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'StyleId')
        , "Key_number": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Key_number')
        , "UniqueId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'UniqueId')
        , "Rate": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Rate')
        , "POQty": $('#' + GrdName).jqGrid('getCell', CurrRow, 'POQty')
        , "ExtraQty": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ExtraQty')
        , "TotalRequired": $('#' + GrdName).jqGrid('getCell', CurrRow, 'TotalRequired')
        , "AlreadyRecvd": $('#' + GrdName).jqGrid('getCell', CurrRow, 'AlreadyRecvd')
        , "ToBeRecvdQty": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ToBeRecvdQty')
        , "CurrQty": CurrQty
        , "Remark": Remark
        , "Width": Width
        , "ExtraReason": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ExtraReason')
        , "FreshQty": $('#' + GrdName).jqGrid('getCell', CurrRow, 'FreshQty')
        , "FreeOfCost": $('#' + GrdName).jqGrid('getCell', CurrRow, 'FreeOfCost')
        , "FreeOfCostDebitNoteno": $('#' + GrdName).jqGrid('getCell', CurrRow, 'FreeOfCostDebitNoteno')
        , "FreeOfCostDebitNoteDate": $('#' + GrdName).jqGrid('getCell', CurrRow, 'FreeOfCostDebitNoteDate')
        , "DebitQty": $('#' + GrdName).jqGrid('getCell', CurrRow, 'DebitQty')
        , "DebitReturn": $('#' + GrdName).jqGrid('getCell', CurrRow, 'DebitReturn')
        , "DebitChallanNo": $('#' + GrdName).jqGrid('getCell', CurrRow, 'DebitChallanNo')
        , "DebitChallanDate": $('#' + GrdName).jqGrid('getCell', CurrRow, 'DebitChallanDate')
        , "DebitNoteNo": $('#' + GrdName).jqGrid('getCell', CurrRow, 'DebitNoteNo')
        , "DebitNoteDate": $('#' + GrdName).jqGrid('getCell', CurrRow, 'DebitNoteDate')
        , "CutandWaste": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CutandWaste')
        , "CutandWasteReturn": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CutandWasteReturn')
        , "CutandWasteChallanNo": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CutandWasteChallanNo')
        , "CutandWasteChallanDate": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CutandWasteChallanDate')
        , "CutandWasteDebitNoteNo": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CutandWasteDebitNoteNo')
        , "CutandWasteDebitNoteDate": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CutandWasteDebitNoteDate')
        , "CheckGSTType": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CheckGSTType')
        , "GrossQty": $('#' + GrdName).jqGrid('getCell', CurrRow, 'GrossQty')
        , "NetQty": $('#' + GrdName).jqGrid('getCell', CurrRow, 'NetQty')
        , "HSNCode": $('#' + GrdName).jqGrid('getCell', CurrRow, 'HSNCode')
        , "SACCode": $('#' + GrdName).jqGrid('getCell', CurrRow, 'SACCode')
        , "CurrConv": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CurrConv')
        , "ExeRate": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ExeRate')
        , "CurrRate": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CurrRate')
        , "CurrValue": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CurrValue')
        , "RateINR": $('#' + GrdName).jqGrid('getCell', CurrRow, 'RateINR')
        , "GSTPer": $('#' + GrdName).jqGrid('getCell', CurrRow, 'GSTPer')
        , "CGST": $('#' + GrdName).jqGrid('getCell', CurrRow, 'CGST')
        , "SGST": $('#' + GrdName).jqGrid('getCell', CurrRow, 'SGST')
        , "IGST": $('#' + GrdName).jqGrid('getCell', CurrRow, 'IGST')
        , "TaxablePer": $('#' + GrdName).jqGrid('getCell', CurrRow, 'TaxablePer')
        , "OthtaxAmt": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OthtaxAmt')
        , "totalTaxableAmt": $('#' + GrdName).jqGrid('getCell', CurrRow, 'totalTaxableAmt')
        , "OthNonTaxableAmt": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OthNonTaxableAmt')
        , "RoundOff": $('#' + GrdName).jqGrid('getCell', CurrRow, 'RoundOff')
        , "Discount": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Discount')
        , "InvAmt": $('#' + GrdName).jqGrid('getCell', CurrRow, 'InvAmt')
        , "Edp_no": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Edp_no')
        , "Process": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Process')
        , "ProcessWF": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ProcessWF')
        , "UOMId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOMId')
        , "L_size": $('#' + GrdName).jqGrid('getCell', CurrRow, 'L_size')
        , "Style_fab_id": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Style_fab_id')
        , "Req_no": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Req_no')
        , "pounit": $('#' + GrdName).jqGrid('getCell', CurrRow, 'pounit')
        , "PO_Id": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_Id')
        , "Grn_Id": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Grn_Id')
        , "WithFab": $('#' + GrdName).jqGrid('getCell', CurrRow, 'WithFab')
        , "PurchaseTypeRowWise": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PurchaseTypeRowWise')
        , "DelFlag": $('#' + GrdName).jqGrid('getCell', CurrRow, 'DelFlag')
        , "Emb_type": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Emb_type')
        , "Shrink_Per": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Shrink_Per')
    }


    return GridJdata;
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


function getselectedchallan(vendorId, ChallanNo, Import,Process) {
    
    console.log(vendorId, ChallanNo, Import)

    if (Process.toUpperCase() == 'GREY') {
        $('#DDLFabricType').val(Process).find('option:selected');
    }   

    $('#DDLPurchaseType').val(Import).find('option:selected');
    $('#DDLPurchaseStatus').val(3).find('option:selected');
    $('#DDLPurchaseStatus').trigger('change');
    setTimeout(function () {
        $("#DDLParty").igCombo("value", vendorId);
        BindPO_No('');
        setTimeout(function () {
            var ChallanNos = ChallanNo.split(',');
            $("#DVPONO").igCombo('value', ChallanNos);
            $('#BtnExecute').trigger('click');
        }, 500)
    }, 500)

    var startTime = '12:00 PM';
    var endTime = '18:00 PM';
    var curr_time = getval();
    if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime) && PendingRecCheckFab=='Y' ) {
          Mandate = 1;
        $("#DDLParty").igCombo({ disabled: true });
    }

    $("#dialog-ToBeReceiveModal1").dialog("close");
}

function GrnToBeReceivePopup() {
    
    var Knits_Flag = $("#HKnits_Flag").val();
    var page = "/issue/PendingToReceive?M_Type=F&PopupEnable=1&Knits_Flag=" + Knits_Flag;
    //var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    // var $dialog = $('<div id="dialog-leftOverModal1"></div>')
    $("#dialog-ToBeReceiveModal1").html('<iframe style="border: 0px; " src="' + page + '" id="ifrmLeftOver" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            //show: 'blind',
            //hide: 'blind',
            height: 650,
            width: 1600,
            title: "Grn To be Receive",
            close: function () {
                var startTime = '12:00 PM';
                var endTime = '18:00 PM';
                var curr_time = getval();
                if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime) && PendingRecCheckFab == 'Y') {
                      Mandate = 1;
                    //$("#DDLParty").igCombo({ disabled: true });
                }
            },
        });

    $("#dialog-ToBeReceiveModal1").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    $("#dialog-ToBeReceiveModal1").dialog('open');

}

function GrnToBeReceivePopupClose() {
    PendingRecCheckFab = 'N';
    $("#dialog-ToBeReceiveModal1").dialog("close");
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



