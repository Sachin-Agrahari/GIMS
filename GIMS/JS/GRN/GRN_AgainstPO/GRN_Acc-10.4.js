var URL = "GRN_Acc.aspx";
var ApiPort = "http://localhost:50229/api/";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var NumberWithMinus = /[0-9\._-]/g;
var filterDate = /^([012]?\d|3[01])-([Jj][Aa][Nn]|[Ff][Ee][bB]|[Mm][Aa][Rr]|[Aa][Pp][Rr]|[Mm][Aa][Yy]|[Jj][Uu][Nn]|[Jj][u]l|[aA][Uu][gG]|[Ss][eE][pP]|[oO][Cc]|[Nn][oO][Vv]|[Dd][Ee][Cc])-(19|20)\d\d$/
var TotInvoiceAmt = 0;
var checkAllMinusEntry = 0;
var Mandate = 0;
var startTime = '11:59 AM';
var endTime = '18:00 PM';
var PendingRecCheckAcc = 'N';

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
    //  $('#DDLParty').on('select', function (event) {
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
        GetVendorGSTType(PartyId);


        var CompCode = $("#HCompcode").val();
        var Date = $("#TxtGrnDate").val();
        var FormType = "GRNACC";
        Frm_MasterPartyCheck(CompCode, PartyId, Date, FormType, "BtnSave");


        if (Mode == 0 || GRNType == "BO") {
            jQuery("#GrdGRNGrouped").jqGrid("clearGridData");
            $("#DVPONO").igCombo('value', 0);

            GenerateGRNNo();
            if (GRNType != "Ge")
                BindPO_No('');
        }
    });
    $('#container').mouseout(function () {
        $("#container").dialog('close');

    });
    $("#DDLParty").click(function (e) {
        if ($('#DvVendorAddress').html().trim() != '')
            $("#container").dialog('open');
    });

    $('#BtnExecute').click(function () {
        if (ValidateExecute() == false)
            return;
        var PurchaseStatus = $('#DDLRecvdAgainst').find('option:selected').text();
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
    BindLocalGrid();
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
            draggable: false,
            resizable: false,
            width: 1000,
            height: 450,
            position: ['center', 'center'],
            title: 'Edit Goods Receiving...',

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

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
    $("#DDLAccessory").change(function () {
        BindCommonDDL("DDLSize", 2);
        BindType('DDLType', $("#DDLAccessory").find('option:selected').val(), 0);
    });
    $("#DDLSize").change(function () {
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

        if ($("#BtnAdd").val() == 'Update') {
            var RowId = $("#DVGeneralAddNewRecord").data('RowId');
            UpdateCurrentRow(RowId);
            alert('Record updated successfully !');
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

        GetTotalQty();
        GetTotalInvoiceAmt();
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
        var DlgHeight = 200;
        if (PurchaseType == 1) {
            DlgHeight = 250;
            $('#TrShipMentDetail1').show();
            $('#TrShipMentDetail2').show();
        }
        else {
            $('#TrShipMentDetail1').hide();
            $('#TrShipMentDetail2').hide();
        }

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
                var vendorLen = $("#DDLParty").igCombo('value').length;

                // Discussed With Dillip and Deepak only duplicate check in Local case 
                var purchaseType = $('#DDLPurchaseType').find('option:selected').val();

                var InvNO = $('#TxtInvNO').val();
                var InvDate = $('#TxtInvDate').val();

                var CheckDuplicate = '';
                if (InvNO == '' || InvDate == '' || vendorLen == 0)
                    return true;
                if (purchaseType == 2) {

                    if ($("#BtnSave").val() !== 'Update') {
                        CheckDuplicate = CheckDuplicateInvoiceNo('');
                    }
                    else {
                        var AllIDs = GetAllGRNIds();
                        CheckDuplicate = CheckDuplicateInvoiceNo(AllIDs);
                    }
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
    });
    $('#TxtGateEntryNo').blur(function () {
        //if ($('#TxtGateEntryDate').val() == '' && $(this).val().trim() != '') {
        //    $('#TxtGateEntryDate').datepicker({
        //        dateFormat: 'dd-M-yy',
        //        maxDate: 0
        //    }).datepicker("setDate", "0");
        //}
    });
    $('#TxtPartyChallanNo').blur(function () {
        if ($('#TxtPartyChallanDate').val() == '' && $(this).val().trim() != '') {
            $('#TxtPartyChallanDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");
        }
    });
    $("#TxtGrossQty").blur(function () {
        CalTotalAmt();
    });
    $("#TxtRoundOff").blur(function () {
        CalTotalAmt();
    });
    //$("#TxtDiscount").blur(function () {
    //    CalTotalAmt();
    //});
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
    $('#BtnSave').click(function () {
        //  Closed For Some Time Discussed with Pawan sir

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


            if (ValidateGrndate(Grndate, 0) == false) {
                return;
            }

            if (InvDate != "") {
                if (ValidateGrndate(InvDate, 1) == false) {
                    return;
                }
            }
            if (GateEntryDate != "") {
                if (ValidateGrndate(GateEntryDate, 2) == false) {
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
        $('#Lblmsg').text('Are you sure to Save  Current GRN ?');

        $("#DVConfirm").dialog({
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
                    $('#DVConfirm').dialog("close");
                    SaveGoodsReceiving();
                },

                "Cancel": function () {
                    $('#DVConfirm').dialog("close");
                    return false;
                }
            },
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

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
                    $('#DvAuditRemarks').dialog("close");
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
        //  $('#TxtRateINR').val(CalcINRVal.toFixed(2));

        if (CalcINRVal < 0.10)
            $('#TxtRateINR').val(CalcINRVal.toFixed(4));
        else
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
                    //return;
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
                    //  return;
                }
                else if (Grn_Qty > 0) {
                    alert('Reusable Stock GRN, so you can not Edit  !');
                    $('#BtnSave').hide();
                    //return;
                }


                $('#TxtGRNNO').val(Grn_no);
                $('#TxtGrnDate').val(Grn_Date);

                Bind_EditGrnFields(Grn_no, '');

                if (GRNType == 'Ge')
                    BindGRNGroupedGrid('', Grn_no, 1);
                else {
                    BindGRNGroupedGrid('', Grn_no, 0);
                    BindGRNDetailGrid('', Grn_no);
                }

                var Purchasetype = $('#DDLPurchaseTypeEdit').find('option:selected').val();
                if (Purchasetype == 1) {
                    BindIGSTBreakUp(Grn_no);

                }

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
    BindPrintArea();
    $("#TxtGrnDate").change(function () {
        ValidateGRN();

        GenerateGRNNo();

    });
    PrintDialog();
    $('#DDLPurchaseStatus').change(function () {
        $("#DDLRecvdAgainst").html('');
        $('#ChkWithoutBalOpen').prop('checked', false);

        if ($(this).find('option:selected').val() == '0') {
            $("#DDLRecvdAgainst").append('<option selected="selected" value="Purchase Order">Purchase Order</option>');
        }
        else if ($(this).find('option:selected').val() == '1') {
            $("#DDLRecvdAgainst").append('<option selected="selected" value="Processor">Processor</option>');
        }
        else if ($(this).find('option:selected').val() == '2' || $(this).find('option:selected').val() == '3') {
            $("#DDLRecvdAgainst").append('<option selected="selected" value="Issue Challan">Issue Challan</option>');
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
    BindTransporter();

    var Shipmodes = [
        { "Name": "By Air" },
        { "Name": "By Sea" },
        { "Name": "By Road" },
        { "Name": "By Rail" },
        { "Name": "By Hand" },
    ];

    $("#DDLShipMode").igCombo({ dataSource: Shipmodes, textKey: "Name", valueKey: "Name", width: 137, height: 28, dropDownWidth: 350, autoComplete: true });
    $("#SpnPoNoHelp").on("click", POHelp);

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
        if (TransferGRNType == 0) {

            if (NewBuyer == 0) {
                alert('Please select Buyer !');
                return;
            }

            if (NewStyle == 0) {
                alert('Please select Style !');
                return;
            }

            if (NewKeyNumber == '') {
                alert('Please select Key Number !');
                return;
            }
        }

        if (ValidateStock(1) == false)
            return;


        $('#Lblmsg').text('Are you sure to Transfered Qty. ? ');

        $("#DVConfirm").dialog({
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
                    $('#DVConfirm').dialog("close");
                },

                "Cancel": function () {
                    $('#DVConfirm').dialog("close");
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

        //var CurrGRNQty = parseFloat($('#TxtCurrQty' + RowNo).val().trim() == '' ? '0' : $('#TxtCurrQty' + RowNo).val());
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

    GrnToBeReceivePopup();
});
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

function OnLoadCallEditMethod(Compcode, Mattype, Company, Factory, Username, Compname, GRNType, UserId, Knits_Flag
    , DelPer, ActualDate, PrintPer, SavePer, RatePer, BreakGRNPer, updateGateEntry, Api_Port, PendingIssueCheckAcc) {

    PendingRecCheckAcc = PendingIssueCheckAcc;

    ApiPort = Api_Port;
    $("#HupdateGateEntry").val(updateGateEntry);

    if (PrintPer == 1)
        $('#BtnPrint').show();

    if (SavePer == 1) {
        $('#BtnNew').show();
        $('#BtnOpen').show();
        $('#BtnSave').show();
    }

    $('#HActualPODate').val(ActualDate);

    if (GRNType == 'Ge') {
        $("#TdPurchaseName").hide();
        $("#TdPurchaseCOl").hide();
        $("#TdPurchaseDDL").hide();

        $("#TdPurchaseNameBlank").show();

        $("#LblmainHeading").text('General Accessory GRN');
        $("#BtnAddrow").show();
        $("#LblPONoHead").hide();
        $("#SpnPoNoHelp").hide();
        $("#LblpoColon").hide();
        $("#BtnExecute").hide();
        $("#ChkWithoutBalOpen").hide();
        BindCommonDDL("DDLAccessory", 1);
        BindCommonDDL("DDLBuyer", 5);
        BindCommonDDL("DDLUOM", 4);
        BindCommonDDL("DDLProcess", 3);
        BindType('DDLType', 0, 0);
        BindColour("DDLColour", 0, 0);
        BindLocalGrid();

        $("#DVPONO").hide();


        $("#DDLPurchaseStatus option[value='1']").remove();
        $("#DDLPurchaseStatus option[value='2']").remove();
        $("#DDLPurchaseStatus option[value='3']").remove();


        $("#DDLRecvdAgainst option[value='Purchase Order']").remove();
        $("#DDLRecvdAgainst option[value='Processor']").remove();
        $("#DDLRecvdAgainst option[value='Issue Challan']").remove();
        $("#DDLRecvdAgainst").append('<option selected="selected" value=""></option>');
    }
    else if (GRNType == 'BO') {
        $("#LblmainHeading").text('Accessory GRN Against Purchase Order');
        $("#BtnAddrow").hide();
        $("#BtnExecute").show();
        $("#DVPONO").show();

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


    $('#DDLParty').igCombo({ dataSource: null, width: 200, height: 28, dropDownWidth: 250, dropDownHeight: 600 });
    $('#DDLBillIn').igCombo({ dataSource: null, width: 200, height: 28, dropDownWidth: 250, dropDownHeight: 600 });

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
    BindCompany();

    GenerateGRNNo();
    BindGSTDetails();
    Bind_Currency();
    BindPort_Type();

}

function POHelp(event) {
    BindPOHelp();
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
    //    maxDate: 0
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
    }).datepicker("setDate", "0");
}
function GenerateGRNNo() {
    var Compcode = $("#HCompcode").val();

    var Process = $("#DDLAccessoryType").find('option:selected').text();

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
    var PODate = $("#TxtGrnDate").val();
    var PartyId = 0;

    if ($("#DDLParty").igCombo("value").length > 0)
        PartyId = $("#DDLParty").igCombo("value");


    $.ajax({
        type: 'POST',
        url: URL + "/GenerateGrnNo",
        data: "{Process:" + JSON.stringify(Process) + ",PurchaseType:" + JSON.stringify(PurchaseType) + ",Compcode:" + JSON.stringify(Compcode) + " ,PartyId:" + JSON.stringify(PartyId) + ",PurchaseStatus:" + JSON.stringify(PurchaseStatus) + " ,MatType:" + JSON.stringify(MatType) + ",Date:" + JSON.stringify(PODate) + " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#TxtGRNNO").val(response.d);
            $("#TxtGRNNO").prop('title', response.d);
        }
    });

    GetEntryMinMaxDate($('#TxtGrnDate').val())
}

function BindCompany() {

    var Compcode = $("#HCompcode").val();

    $.get('/URL.txt', function (data) {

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
    })
    //$.ajax({
    //    type: "POST",
    //    url: ApiPort + "/Company?CompCode=" + Compcode,
    //    contentType: "application/json; charset=utf-8",
    //    data: {},
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;

    //        $("#DDLCompany").igCombo({
    //            dataSource: sou,
    //            width: 200,
    //            height: 28,
    //            dropDownWidth: 350,
    //            dropDownHeight: 600,
    //            textKey: "DataValue",
    //            valueKey: "DataId",
    //            footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
    //            filteringType: "local",
    //            filteringCondition: "contains",
    //            highlightMatchesMode: "contains",
    //            placeHolder: "Focus me...",
    //            autoSelectFirstMatch: false,
    //            dropDownOrientation: "bottom",
    //            autoSelectFirstMatch: false,                
    //        });

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});

}


function BindParty(PO_No) {
    var Status = $('#DDLPurchaseStatus').find('option:selected').val();
    var Mattype = $("#HMatType").val();
    var GRNType = $("#HGRNType").val();
    var Compcode = $("#HCompcode").val();
    var FabricType = $("#DDLAccessoryType").find('option:selected').text();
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
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    autoSelectFirstMatch: false,
                    dropDownOrientation: "bottom",
                    autoSelectFirstMatch: false,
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
    var FabricType = $("#DDLAccessoryType").find('option:selected').text();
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
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    autoSelectFirstMatch: false,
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
    var FabricType = $("#DDLAccessoryType").find('option:selected').text();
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

                //var ArrReqNo = PO_No.split(',');
                //setTimeout(function () {
                //    for (var i = 0; i < ArrReqNo.length; i++) {
                //        sou.push({ "DataId": ArrReqNo[i], "DataValue": ArrReqNo[i], "VendorAddress": "" });

                //        // $("#DVPONO").igCombo('value', ArrReqNo[i]);
                //    }
                //    //   }, 1200);

                var Ctrl = 'DVPONO';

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
                    placeHolder: "Please select PO#",
                    filterExprUrlKey: 'contains',
                    highlightMatchesMode: "contains",
                    filteringCondition: "contains",
                    multiSelection: {
                        enabled: true,
                        showCheckboxes: true,
                    },


                });

                //if (sou.length > 0) {
                //    $('#DvVendorAddress').html('');
                //    $('#DvVendorAddress').append(sou[0].VendorAddress);

                //}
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

    var Fabric = $("#DDLAccessory").find('option:selected').val();
    if (typeof Fabric === 'undefined' || Fabric === null) {
        Fabric = 0;
    }

    var FabricType = $("#DDLAccessoryType").find('option:selected').text();
    if (typeof FabricType === 'undefined' || FabricType === null) {
        FabricType = 0;
    }
    var Quality = $("#DDLSize").find('option:selected').val();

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
                        $('#' + ctrl).append($("<option selected=true></option>").attr("value", this.Dataid).text(this.DataValue));
                    else
                        $('#' + ctrl).append($("<option></option>").attr("value", this.Dataid).text(this.DataValue));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindType(ObjectName, ids, IDVal) {

    BindAccTypeApi(ObjectName, ids, { SelectedValue: IDVal, dropDownWidth: 270, dropDownHeight: 200, width: 260, height: 25, placeHolder: 'Type ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindColour(ObjectName, ids, IDVal) {
    BindColourApi(ObjectName, { dropDownWidth: 270, dropDownHeight: 200, width: 260, height: 25, placeHolder: 'Colour ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindLocalGrid() {
    $('#GrdGRNGrouped').jqGrid('GridUnload');
    $("#GrdGRNGrouped").jqGrid({
        datatype: "local",
        height: 250,
        //<img src="/Assets/aspnet_client/system_web/4_0_30319/crystalreportviewers13/js/crviewer/images/rightTriangle.gif"/>
        //<img src="/Assets/aspnet_client/system_web/4_0_30319/crystalreportviewers13/js/crviewer/images/leftTriangle.gif"/>
        colNames: ['<span onclick="MoveRight();">PO Number</span>'
            , 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'Rate', 'PO. Qty.', 'Extra Qty', 'Total Required'
            , 'Already Recvd Qty', 'To Be Recvd Qty', 'Current Receiving', 'UOM', 'Remarks'
            , 'Buyer', 'Style'
            , '<span onclick="MoveLeft();"> Key Number</span> '
            , '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', ''
        ],
        colModel: [

            { name: 'PO_No', index: 'PO_No', align: 'Left', width: 100, hidden: true },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'Left', width: 100 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 60 },
            { name: 'Size', index: 'Size', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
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
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 30, formatter: ImgLotDetail },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
            { name: 'Style', index: 'Style', align: 'left', width: 70, },
            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },
            { name: 'AccessoryId', index: 'AccessoryId', hidden: true },
            { name: 'TypeId', index: 'TypeId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'SizeId', index: 'SizeId', hidden: true },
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
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'Edp_no', index: 'Edp_no', hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true },
            { name: 'Req_no', index: 'Req_no', hidden: true },
            { name: 'pounit', index: 'pounit', hidden: true },
            { name: 'PO_Id', index: 'PO_Id', hidden: true },
            { name: 'Remark', index: 'Remark', hidden: true },
            { name: 'lnkEdit', index: 'lnkEdit', align: 'right', width: 40, formatter: LnkEdit },
            { name: 'Grn_Id', index: 'Grn_Id', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true },

            { name: 'FQty_issue', index: 'FQty_issue', hidden: true },
            { name: 'AQty_issue', index: 'AQty_issue', hidden: true },
            { name: 'PurchaseTypeRowWise', index: 'PurchaseTypeRowWise', hidden: true },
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
    var CurrAccID = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'AccessoryId');
    var CurrTypeID = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'TypeId');
    var CurrSizeID = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'SizeId');
    var CurrColorID = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'ColourId');
    var CurrStyleId = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'StyleId');
    var CurrKey_Number = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'Key_number');

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var AccessoryId = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'AccessoryId');
        var TypeId = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'TypeId');
        var SizeId = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'SizeId');
        var ColorID = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'ColourId');
        var StyleId = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'StyleId');
        var Key_Number = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'Key_number');
        var RowwiseQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'CurrRecv');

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



function TextCurrQty(cellvalue, options, rowObject) {
    var GRNType = $("#HGRNType").val();

    var strRet = '';

    strRet = '<input type="text" id="TxtCurrQty' + options.rowId + '" value="' + rowObject.CurrRecv + '" ';
    strRet += '  style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  onkeyup="ChangeCurrQty(' + options.rowId + ',event);"';
    strRet += '  title = "' + rowObject.CurrRecv + '"';

    if (GRNType != 'Ge')
        strRet += '  onblur="BlurCurrQty(' + options.rowId + ',event);" onkeypress="return restrictInput(this, event,  integerOnly,3);" onclick="select();">';
    else
        strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" onclick="select();">';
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
    var strRet = '';
    strRet = '<input type="text" id="txtwidth' + options.rowId + '" value="' + rowObject.Width + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += '  onblur="BlurCurrQty(' + options.rowId + ',event);" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
    return strRet;
}
function LnkEdit(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0)" id="AlnkEdit' + options.rowId + '" onclick="OpenEdit(this,' + options.rowId + ')">Edit</a>';
}
function lnkBreakGRN(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0)" id="AlnkBreakGRN' + options.rowId + '" onclick="OpenGRN_Breakup(this,' + options.rowId + ')">Break</a>';
}
function BindGRNGroupedGrid(FabricType, GRN_No, GroupType) {
    var BreakGRNPer = $("#HBreakGRNPer").val();

    var EditMode = true;
    var GenerealHideCol = false;
    var BOHideCol = true;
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
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

    if (GRN_No != '' && BreakGRNPer != 0) {
        EditMode = false;
    }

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
            CompCode: Compcode, PO_Nos: PONos, Knits_Flag: Knits_Flag, MatType: Mattype, GRN_No: GRN_No,
            GroupType: GroupType, RecvdAgainst: RecvdAgainst, GRNType: GRNType, ChkWithoutBalOpen: ChkWithoutBalOpen
            , PurchaseStatus: PurchaseStatus, PurchaseType: PurchaseType
        },
        //<img src="/Assets/aspnet_client/system_web/4_0_30319/crystalreportviewers13/js/crviewer/images/rightTriangle.gif"/>
        //<img src="/Assets/aspnet_client/system_web/4_0_30319/crystalreportviewers13/js/crviewer/images/leftTriangle.gif"/>
        colNames: ['<span onclick="MoveRight();">PO Number</span>'
            , 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'Rate', 'PO. Qty.', 'Extra Qty', 'Total Required'
            , 'Already Recvd Qty', 'To Be Recvd Qty', 'Current Receiving</br><input type="checkbox" id="ChkCurrQty" onclick="CheckCurrQty(event,this)" />', 'UOM', 'Remarks'
            , 'Buyer', 'Style'
            , '<span onclick="MoveLeft();">Key Number </span> '
            , '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'PO_No', index: 'PO_No', align: 'Left', width: 100, hidden: GenerealHideCol },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'Left', width: 100 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 60 },
            { name: 'Size', index: 'Size', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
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
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 30, formatter: ImgLotDetail },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
            { name: 'Style', index: 'Style', align: 'left', width: 70, },
            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },

            { name: 'AccessoryId', index: 'AccessoryId', hidden: true },
            { name: 'TypeId', index: 'TypeId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'SizeId', index: 'SizeId', hidden: true },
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
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'Edp_no', index: 'Edp_no', hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true },
            { name: 'Req_no', index: 'Req_no', hidden: true },
            { name: 'pounit', index: 'pounit', hidden: true },
            { name: 'PO_Id', index: 'PO_Id', hidden: true },
            { name: 'Remark', index: 'Remark', hidden: true },
            { name: 'lnkEdit', index: 'lnkEdit', align: 'right', width: 40, formatter: LnkEdit, hidden: BOHideCol },
            { name: 'Grn_Id', index: 'Grn_Id', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true },

            { name: 'FQty_issue', index: 'FQty_issue', hidden: true },
            { name: 'AQty_issue', index: 'AQty_issue', hidden: true },
            { name: 'PurchaseTypeRowWise', index: 'PurchaseTypeRowWise', hidden: true },
            { name: 'lnkBreakGRN', index: 'lnkBreakGRN', align: 'right', width: 40, formatter: lnkBreakGRN, hidden: EditMode },

            { name: 'OldAccessoryId', index: 'OldAccessoryId', jsonmap: 'AccessoryId', hidden: true },
            { name: 'OldTypeId', index: 'OldTypeId', jsonmap: 'TypeId', hidden: true },
            { name: 'OldColourId', index: 'OldColourId', jsonmap: 'ColourId', hidden: true },
            { name: 'OldSizeId', index: 'OldSizeId', jsonmap: 'SizeId', hidden: true },
            { name: 'OldBuyerId', index: 'OldBuyerId', jsonmap: 'BuyerId', hidden: true },
            { name: 'OldStyleId', index: 'OldStyleId', jsonmap: 'StyleId', hidden: true },
            { name: 'OldProcess', index: 'OldProcess', jsonmap: 'Process', hidden: true },
            { name: 'OldUOMId', index: 'OldUOMId', jsonmap: 'UOMId', hidden: true },
            { name: 'OldPurchaseTypeRowWise', index: 'OldPurchaseTypeRowWise', jsonmap: 'PurchaseTypeRowWise', hidden: true },
            { name: 'OldKey_number', index: 'OldKey_number', jsonmap: 'Key_number', hidden: true },
            { name: 'TCS_Per', index: 'TCS_Per', hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', hidden: true },
            { name: 'A_TaxableValue', index: 'A_TaxableValue', align: 'right', width: 40, hidden: true },
            { name: 'A_IGST_Per', index: 'A_IGST_Per', align: 'right', width: 40, hidden: true },
            { name: 'A_IGST_Amount', index: 'A_IGST_Amount', align: 'right', width: 40, hidden: true },



        ],

        height: 350,
        width: 1200,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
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
            RecvdAgainst: RecvdAgainst, GRNType: GRNType, ChkWithoutBalOpen: ChkWithoutBalOpen, PurchaseStatus: PurchaseStatus, PurchaseType: PurchaseType
        },
        colNames: ['PO Number', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'Rate', 'PO. Qty.', 'Extra Qty', 'Total Required'
            , 'Already Recvd Qty', 'To Be Recvd Qty', 'Current Receiving', 'UOM', 'Remarks'
            , 'Buyer', 'Style', 'Key Number', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', ''
        ],
        colModel: [
            { name: 'PO_No', index: 'PO_No', align: 'Left', width: 100 },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'Left', width: 100 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 60 },
            { name: 'Size', index: 'Size', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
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
            { name: 'AccessoryId', index: 'AccessoryId', hidden: true },
            { name: 'TypeId', index: 'TypeId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'SizeId', index: 'SizeId', hidden: true },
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
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'Edp_no', index: 'Edp_no', hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true },
            { name: 'Req_no', index: 'Req_no', hidden: true },
            { name: 'pounit', index: 'pounit', hidden: true },
            { name: 'PO_Id', index: 'PO_Id', hidden: true },
            { name: 'Grn_Id', index: 'Grn_Id', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true },
            { name: 'FQty_issue', index: 'FQty_issue', hidden: true },
            { name: 'AQty_issue', index: 'AQty_issue', hidden: true },
            { name: 'PurchaseTypeRowWise', index: 'PurchaseTypeRowWise', hidden: true },
            { name: 'TCS_Per', index: 'TCS_Per', hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', hidden: true },

        ],

        height: 350,
        width: 1200,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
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
function MoveRight() {
    var leftx = $(".DvPOdetail").offset();
    $('.DvPOdetail').animate({ scrollLeft: (leftx.left) + 200 }, 800);
}
function MoveLeft() {
    var leftx = $(".DvPOdetail").offset();
    $('.DvPOdetail').animate({ scrollLeft: (leftx.left) - 200 }, 800);
}
function OpenExtraPOpup(CurrRowNo) {
    var POQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'ToBeRecvdQty');
    var Grn_Qty = $('#TxtCurrQty' + CurrRowNo).val();
    $('#TxtGRNQty').val(Grn_Qty);
    $('#TxtFreshQty').val(Grn_Qty);
    $('#TxtPOQty').val(POQty);
    $('#TxtTotalQty').val(Grn_Qty);
    $('#TxtPGrnNo').val($('#TxtGRNNO').val());
    $('#TxtPGrnDate').val($('#TxtGrnDate').val());

    var PoQty = parseFloat($('#TxtPOQty').val().trim() == '' ? '0' : $('#TxtPOQty').val());
    var GRNQty = parseFloat($('#TxtGRNQty').val().trim() == '' ? '0' : $('#TxtGRNQty').val());
    var ExtraQty = GRNQty - PoQty;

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
                        UpdateExtraDetail(CurrRowNo);
                        RejectExtraQty(CurrRowNo);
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
    $('#GrdGRNGrouped').jqGrid('getCell', CurrRowNo, 'GrossQty', ToBeRecvdQty);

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

    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'GrossQty', CurrQty);

    ////

    ReplicateCurrQty(CurrGRow);
    GetTotalQty();

    $('#TxtDiscount').trigger('blur');
    ///////////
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


    // if (GRNType != 'Ge') {
    if (event.keyCode == 113) {
        OpenExtraPOpup(CurrGRow);
    }
    // }

    //ReplicateCurrQty(CurrGRow);

    //GetTotalQty();
    //GetTotalInvoiceAmt();
    //$('#TxtDiscount').trigger('blur');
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
                if (ToBeRecvdQty > CurrQty) {
                    $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', CurrQty);
                    CurrQty = 0;
                }
                else {
                    $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', ToBeRecvdQty);
                    CurrQty -= ToBeRecvdQty;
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
                var CalQty = (ProDataQty * GrossQty).toFixed(3);

                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'GrossQty', CalQty);

            }
            else {
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'GrossQty', 0);
            }
        }
    }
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
    ResetGSTDetailCTRL();

    var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
    if (PurchaseType == 1) {
        $('#TxtCurrRate').prop('disabled', false);
        $(".AssIGST").show();
    }
    else {
        $('#TxtCurrRate').prop('disabled', true);
        $(".AssIGST").hide();
    }

    BindGSTPopup(CurrGRow);

    //var PORate = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'Rate');
    //var ImportGSTstr = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'ImportGSTstr');
    //var GrossQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'GrossQty');

    //$('#TxtCurrRate').val(PORate);
    //$('#TxtRateINR').val(PORate);
    //$("#TxtGrossQty").val(GrossQty);

    $("#DlgGSTDetail").data('CurrRow', CurrGRow);
    CalTotalAmt();

    //$("#TblIGSBreakup").hide();
    //var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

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

    var CheckGSTType = $("#GrdGRNGrouped").jqGrid('getCell', CurrGRow, 'CheckGSTType');
    var GrossQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'GrossQty');
    var NetQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'NetQty');
    var HSNCode = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'HSNCode');
    var SACCode = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'SACCode');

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
    var TCS_Per = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'TCS_Per');
    var TCS_Value = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'TCS_Value');

    var A_TaxableValue = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'A_TaxableValue');
    var A_IGST_Per = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'A_IGST_Per');
    var A_IGST_Amount = $('#GrdGRNGrouped').jqGrid('getCell', CurrGRow, 'A_IGST_Amount');

    var CurrQty = parseFloat($('#TxtCurrQty' + CurrGRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrGRow).val());

    if (GrossQty == 0)
        $('#TxtGrossQty').val(CurrQty);
    else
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
        $('#TxtAssIGSTValue').val(A_IGST_Amount);
    }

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

    //   var CurrGrossQty = parseFloat($('#TxtGrossQty').val().trim() == '' ? '0' : $('#TxtGrossQty').val());

    //var CurrGrossQty = ($("#GrdGRNGrouped").jqGrid('getCell', CurrGRow, 'GrossQty') == '' ? '0' : $("#GrdGRNGrouped").jqGrid('getCell', CurrGRow, 'GrossQty'));

    //if (CurrGrossQty == 0)
    //    $("#TxtGrossQty").val(RecQty);
    //else
    //    $("#TxtGrossQty").val(CurrGrossQty);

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
    var RowTCSPEr = ((TotalInvAmt * TCSPer) / 100).toFixed(3);
    $('#TxtTotalTCS').val(RowTCSPEr);

    TotalInvAmt += parseFloat(RowTCSPEr);
    TotalInvAmt += parseFloat(RoudOff);

    $("#TxtTotal").val(RoundNumber(TotalAmt, 2));
    $("#TxtInvAmt").val(RoundNumber(TotalInvAmt, 2));

}
function CalculateFreshQty() {
    var FreeOfCost = parseFloat($('#TxtFreeOfCost').val().trim() == '' ? 0 : $('#TxtFreeOfCost').val());
    var DebitQty = parseFloat($('#TxtDebitQty').val().trim() == '' ? 0 : $('#TxtDebitQty').val());
    var CutWaste = parseFloat($('#TxtCutWaste').val().trim() == '' ? 0 : $('#TxtCutWaste').val());
    var GRNQty = parseFloat($('#TxtGRNQty').val().trim() == '' ? 0 : $('#TxtGRNQty').val());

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
    var FabricType = $("#DDLAccessoryType").find('option:selected').val();
    var Accessory = $("#DDLAccessory").find('option:selected').val();
    var Accessoryname = $("#DDLAccessory").find('option:selected').text();

    var Typename = '', Type = 0;
    if ($("#DDLType").jqxComboBox('getSelectedItem') != null) {
        Typename = ($("#DDLType").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLType").jqxComboBox('getSelectedItem').label);
        Type = $("#DDLType").jqxComboBox('val');
    }

    var Colourname = '', Colour = 0;
    if ($("#DDLColour").jqxComboBox('getSelectedItem') != null) {
        Colourname = ($("#DDLColour").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLColour").jqxComboBox('getSelectedItem').label);
        Colour = $("#DDLColour").jqxComboBox('val');
    }
    var Size = $("#DDLSize").find('option:selected').val();
    var Sizename = ($("#DDLSize").find('option:selected').text() == '-Select-' ? '' : $("#DDLSize").find('option:selected').text());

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

    var Remarks = $("#TxtRemraks").val();
    if (Accessory == '0') {
        $("#DDLAccessory").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please select Accessory !');
        return false;
    }
    else {
        $("#DDLAccessory").css('box-shadow', '');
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

        var Accessory1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'ACCESSORY');
        var Type1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'TYPE');
        var Colour1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Colour');

        var Size1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Size');
        var Process1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Process');
        var Style1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Style');
        var Key_number1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Key_number');
        var UOM1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'UOM');

        if (Accessoryname.trim() == Accessory1.trim() && Typename.trim() == Type1.trim() && Sizename.trim() == Size1.trim() && Colourname.trim() == Colour1.trim()
            && Processname.trim() == Process1.trim() && Stylename.trim() == Style1.trim() && KeyNumber.trim() == Key_number1.trim() && UOMname.trim() == UOM1.trim()) {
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

    var Accessory = ($("#DDLAccessory").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLAccessory").find('option:selected').text());
    var AccessoryId = $("#DDLAccessory").find('option:selected').val();
    var Size = ($("#DDLSize").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLSize").find('option:selected').text());
    var SizeId = $("#DDLSize").find('option:selected').val();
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
    var Type = "", TypeId = 0;

    if ($("#DDLType").jqxComboBox('getSelectedItem') != null) {
        Type = $("#DDLType").jqxComboBox('getSelectedItem').label;
        TypeId = $("#DDLType").jqxComboBox('val');
    }
    if (Type == "") {
        Type = " ";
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

    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'ACCESSORY', Accessory);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'AccessoryId', AccessoryId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Size', Size);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'SizeId', SizeId);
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
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'TYPE', Type);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Colour', Colour);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'TypeId', TypeId);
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
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'CurrRate', Rate);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'PurchaseTypeRowWise', PurchaseTypeRowWise);

}
function GetDataForGrid(DelFlag) {
    var GridJdata = new Array();
    var LastIndex = 0;
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var Type = "", TypeId = 0;
    if ($("#DDLType").jqxComboBox('getSelectedItem') != null) {
        Type = $("#DDLType").jqxComboBox('getSelectedItem').label;
        TypeId = $("#DDLType").jqxComboBox('val');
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

                "ACCESSORY": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ACCESSORY')
                , "AccessoryId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'AccessoryId')
                , "Size": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Size')
                , "SizeId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'SizeId')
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
                , "TYPE": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TYPE')
                , "Colour": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Colour')
                , "TypeId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TypeId')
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
                , "Style_fab_id": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Style_fab_id')
                , "Req_no": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Req_no')
                , "pounit": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'pounit')
                , "PO_Id": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PO_Id')
                , "Grn_Id": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Grn_Id')
                , "PurchaseTypeRowWise": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PurchaseTypeRowWise')

            }
        }

        jQuery("#GrdGRNGrouped").jqGrid("clearGridData");
        LastIndex = idDetails.length;
    }

    if (DelFlag != 1) {

        GridJdata[LastIndex] = {
            "ACCESSORY": ($("#DDLAccessory").find('option:selected').text() == '-Select-' ? '' : $("#DDLAccessory").find('option:selected').text())
            , "AccessoryId": $("#DDLAccessory").find('option:selected').val()
            , "Size": ($("#DDLSize").find('option:selected').text() == '-Select-' ? '' : $("#DDLSize").find('option:selected').text())
            , "SizeId": $("#DDLSize").find('option:selected').val()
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
            , "TYPE": Type
            , "Colour": Colour
            , "TypeId": TypeId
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
            , "Style_fab_id": "0"
            , "Req_no": ""
            , "pounit": "0"
            , "PO_Id": "0"
            , "Grn_Id": "0"
            , "PurchaseTypeRowWise": $("#DDLPurchaseTypeRowWise").find('option:selected').val()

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

    var Accessory = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ACCESSORY');
    var AccessoryId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'AccessoryId');
    var Size = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Size');
    var SizeId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'SizeId');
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
    var Type = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TYPE');
    var TypeId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TypeId');
    var Colour = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Colour');
    var ColourId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ColourId');
    var WithFab = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'WithFab');
    var Approx = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Approx');
    var Currency = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Currency');
    var CurrencyType = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrencyType');
    var FOC = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'FOC');
    var PurchaseTypeRowWise = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PurchaseTypeRowWise');

    BindCommonDDL("DDLProcess", 3, 0);

    $("#DDLColour").jqxComboBox('selectItem', ColourId);

    BindType('DDLType', AccessoryId, TypeId);

    //  $("#DDLType").jqxComboBox('selectItem', TypeId);

    var UniQueItem = Accessory + Type + Colour + Size + Process + Style + Key_number + UOM;

    $("#DVGeneralAddNewRecord").data('OldUniQueItem', UniQueItem);

    $("#DDLAccessory").val(AccessoryId).attr('selected', 'selected');

    // var PurchaseStatus = $('#DDLPurchaseType').find('option:selected').val();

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
    BindCommonDDL("DDLSize", 2, SizeId);
    if ($("#HKnits_Flag").val() == 'N') {
        $("#DDLAccessory").attr('disabled', 'disabled');
        $("#DDLSize").attr('disabled', 'disabled');
    }
    $("#DDLBuyer").val(BuyerId).attr("selected", "selected");


    $("#txtRate").val(Rate);
    $("#txtOrderQty").val(OrderQty);
    $("#DDLUOM").val(UOMId).attr("selected", "selected");
    BindCommonDDL("DDLStyle", 6, StyleId);
    setTimeout(function () {
        BindCommonDDL("DDLKeyNumber", 7, Key_number);
        $("#DDLProcess").val(Process).find('option:selected');
    }, 800);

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
    $("#DDLAccessory").val(0).attr('selected', 'selected');
    $("#DDLSize").val(0).attr("selected", "selected");
    $("#DDLProcess").val(0).attr("selected", "selected");
    $("#DDLType").jqxComboBox('clearSelection');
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

}
function AssignGSTDetailIntoGrid(CurrGRow) {

    var GrossQty = $('#TxtGrossQty').val();
    var NetQty = $('#TxtNetQty').val();
    var HSNCode = $('#TxtHSNCode').val();
    var SACCode = $('#TxtSACCode').val();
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
        //   return false;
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

    var CurrencyConv = ($('#DDLCurrencyConv').find('option:selected').val() == '- Select -' ? '' : $('#DDLCurrencyConv').find('option:selected').val());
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
        // $('#GrdGRNGrouped').jqGrid('setCell', CurrR, 'RateINR', RateINR);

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
    strRet += ' onkeyup="CalIGSTAmt(' + options.rowId + ',event);" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
    return strRet;
}
function TextIGST_per(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TextIGST_per-' + options.rowId + '" value="' + rowObject.IGST_per + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;display:none;"  ';
    strRet += ' onkeyup="CalIGSTAmt(' + options.rowId + ',event);" onkeypress="return restrictInput(this, event,  integerOnly,3);">';

    strRet += '<select id="ddlImportGST-' + options.rowId + '" style="width: 55px;" onchange="ddlImportGSTchange(' + options.rowId + ')"> ';
    strRet += '<option value="0" ' + (rowObject.IGST_per == "0" ? "selected='selected'" : "") + ' >0</option> ';
    strRet += '<option value="3"  ' + (rowObject.IGST_per == "3" ? "selected='selected'" : "") + ' >3</option> ';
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
    strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" disabled="disabled">';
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
    //  var Grndate = $('#TxtGrnDate').val();
    var Compcode = $("#HCompcode").val();
    var MatType = "F";

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/ValidateGrndate",
        dataType: 'json',
        async: false,
        data: "{PONos:" + JSON.stringify(PONos) + ",Grndate:" + JSON.stringify(Grndate) +
            ",MatType:" + JSON.stringify(MatType) + ",Compcode:" + JSON.stringify(Compcode) +
            "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d == "" || response.d == "0") {
                Success = true;//doesnt goes here
            }
            else {
                if (Type == 0) {
                    alert('Grn Date can`t be less than PO Date  ( ' + response.d + ' )');
                    Success = false;
                }
                if (Type == 1) {
                    alert('Invoice Date can`t be less than PO Date  ( ' + response.d + ' )');
                    Success = false;
                }
                if (Type == 2) {
                    alert('Gate entry Date can`t be less than PO Date  ( ' + response.d + ' )');
                    Success = false;
                }

                if (Type == 3) {
                    alert('Shipping Bill Date Should be less than GRN Date');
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

    var FabricTypeEdit = $('#DDLAccessoryTypeEdit').find('option:selected').text();
    var PurchaseTypeEdit = $('#DDLPurchaseTypeEdit').find('option:selected').val();
    var PurchaseStatusEdit = $('#DDLPurchaseStatusEdit').find('option:selected').text();
    var RecvdAgainstEdit = $('#DDLRecvdAgainstEdit').find('option:selected').text();
    var GRNType = $("#HGRNType").val();

    var Username = $("#HUsername").val();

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
            , PurchaseTypeEdit: PurchaseTypeEdit, PurchaseStatusEdit: PurchaseStatusEdit, RecvdAgainstEdit: RecvdAgainstEdit, GRNType: GRNType, Username: Username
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
    var Grn_No = $("#TxtGRNNO").val();
    var GrnDate = $("#TxtGrnDate").val();
    var Fabrictype = $("#DDLAccessoryType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var PurStatus = $("#DDLPurchaseStatus").find('option:selected').text();
    var Billable = ($('#ChkBillable').prop('checked') == true ? 1 : 0);
    var WidthWise = ($('#ChkWidthWise').prop('checked') == true ? 1 : 0);
    var RecvdAgainst = $("#DDLRecvdAgainst").find('option:selected').val();
    var Party = $("#DDLParty").igCombo("value");
    //  var BillIn = $("#DDLBillIn").igCombo("value");

    if (checkAllMinusEntry > 0) {
        alert('Qty can`t less than zero,Please contact to administrator !');
        return false;
    }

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

    var Mode = 0;
    if ($("#BtnSave").val() === 'Update')
        Mode = 1;

    var ImportGSTstr = GetImportGSTData();
    var ImportValueINUSB = $('#TxtValueINUSB').val();
    var ImportExchRateB = $('#TxtExchRateB').val();
    var ImportValueININRB = $('#TxtValueININRB').val();
    var ImportPort = ($('#DDLPort').find('option:selected').text() == '-Select-' ? '' : $('#DDLPort').find('option:selected').text());
    var ImportBillOfEntry = $('#txtBillOfEntry').val();
    var ImportBillOfEntryDate = $('#txtBillOfEntryDate').val();

    var ShipMode = '';
    if ($("#DDLShipMode").igCombo("value").length > 0)
        ShipMode = ($("#DDLShipMode").igCombo("value") == '0' ? '' : $("#DDLShipMode").igCombo("value"));

    var TransporterName = '0';
    if ($("#DDLTransporterName").igCombo("value").length > 0)
        TransporterName = $("#DDLTransporterName").igCombo("value");

    var ShipBillNo = $('#TxtShipBillNo').val();
    var ShipBillDate = $('#TxtShipBillDate').val();
    var TotalAmt = $('#LblTotalAmt').text();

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
            ",TotInvoiceAmt:" + JSON.stringify(TotInvoiceAmt) +
            ",TotalAmt:" + JSON.stringify(TotalAmt) +
            ",AliasCompany:" + JSON.stringify(AliasCompany) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var MainRet = response.d.split('$');

            // PO Locked message Required again
            //if (Mode == 0) {
            //    var PurchaseStatus = $('#DDLRecvdAgainst').find('option:selected').val();
            //    if (PurchaseStatus == 'Purchase Order' || PurchaseStatus == 'Processor') {
            //        var AllItems = GetSelectedItemfromDropDown('DVPONO');
            //        CheckPOLock(AllItems, 0);
            //    }
            //}

            if (parseInt(MainRet[0]) > 0) {
                alert('Record saved successfully  ! GRN # is ( ' + MainRet[1] + ' )');
                $('#BtnPrint').trigger('click');

                $("#TxtPrintGRNNo").val(MainRet[1]);
                $("#TxtTOPrintGRNNo").val(MainRet[1]);

                ResetPage();
            }
            else {
                alert('Something going wrong  !');
                $('#BtnSave').show();
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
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

    var CurrQty = 0;
    var Remark = "";

    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();
    TotInvoiceAmt = 0;

    if (idDetails.length > 0) {
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            if (GRNType == 'Ge') {
                CurrQty = $('#TxtCurrQty' + CurrRow).val();
                Remark = $('#TxtRemark' + CurrRow).val();
            }
            else {
                CurrQty = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CurrRecv');
                Remark = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Remarks');
            }

            var invAmt = CurrQty;//$('#TxtCurrQty' + CurrRow).val();
            TotInvoiceAmt += parseFloat(invAmt.trim() == '' ? '0' : invAmt);

            if (CurrQty < 0)
                checkAllMinusEntry += 1;

            GridJdata[Countarr] = {

                "PO_No": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PO_No')
                , "AccessoryId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'AccessoryId')
                , "TypeId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'TypeId')
                , "ColourId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'ColourId')
                , "SizeId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'SizeId')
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
                , "CurrConv": ($('#' + GrdName).jqGrid('getCell', idDetails[j], 'CurrConv') == '- Select -' ? '' : $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CurrConv'))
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
                , "UOMId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'UOMId')
                , "Style_fab_id": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Style_fab_id')
                , "Req_no": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Req_no')
                , "pounit": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'pounit')
                , "PO_Id": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PO_Id')
                , "Grn_Id": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Grn_Id')
                , "DelFlag": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DelFlag')
                , "PurchaseTypeRowWise": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'PurchaseTypeRowWise')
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
    var Process = $('#DDLAccessoryType').find('option:selected').text();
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
                    if (Type == 0) {
                        $('#Dvmsg').html('');

                        $('#Dvmsg').append(msg.toString());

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


                        return;
                    }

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

                    var PO_No = this.PO_No;

                    if (this.Import == 1) {
                        $('#BtnImportGSTDetail').show();
                        $('#BtnImportGSTDetail').show();
                    }
                    else {
                        $('#BtnImportGSTDetail').hide();
                        $('#BtnImportGSTDetail').hide();
                    }

                    $('#DDLAccessoryType').val(this.Fabric_Type).find('option:selected');
                    $('#DDLPurchaseType').val(this.Import).find('option:selected');
                    //  $('#DDLPurchaseStatus').val(this.status).find('option:selected');

                    var Status = this.status;

                    $("#DDLPurchaseStatus option").each(function () {
                        if ($(this).html() == Status) {
                            $(this).attr("selected", "selected");
                            return;
                        }
                    });

                    $('#TxtAuditRemarks').val(this.Audit_remarks);
                    $('#TxtInvNO').val(this.Invoice_No);
                    $('#TxtInvDate').val(this.Invoice_dt);

                    $('#TxtGateEntryNo').val(this.GateEntryNo);




                    if (this.GateEntryNo != "" && $("#HupdateGateEntry").val() == "0" && $("#HCompcode").val() == "GG236") {
                        $('#TxtGateEntryNo').attr("disabled", true);
                        $('#TxtGateEntryDate').attr("disabled", true);
                        $("#TxtGateEntryDate").datepicker("destroy");
                    }
                    else {
                        $("#TxtGateEntryDate").datepicker("destroy");
                        $('#TxtGateEntryNo').attr("disabled", false);
                        $('#TxtGateEntryDate').attr("disabled", false);
                        GetEntryMinMaxDate($('#TxtGrnDate').val());
                    }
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

                    var Grn_ag = this.Grn_ag.trim();

                    $('#DDLRecvdAgainst').append("<option selected='selected' value='" + Grn_ag + "'>" + Grn_ag + "</option>");
                    //$('#DDLRecvdAgainst').val(this.Grn_ag).find('option:selected');

                    var VendorId = this.Vendor;
                    var Bill_inId = this.Bill_in;
                    BindParty(PO_No);
                    BindBill_In(PO_No);

                    $("#DDLCompany").igCombo("value", this.AliasCompany);

                    setTimeout(function () {
                        $("#DDLParty").igCombo("value", VendorId);
                        $("#DDLBillIn").igCombo("value", Bill_inId);
                        BindPO_No(PO_No);
                    }, 500);

                    $('#txtChallanNO').val(this.Challanno);
                    $('#TxtChallanDate').val(this.Challandt);

                    //var ArrReqNo = '[' + PO_No + ']';

                    var ArrReqNo = PO_No.split(',');
                    //var Arr = '[';

                    //for (var i = 0; i < ArrReqNo.length; i++) {
                    //    Arr += "'" + ArrReqNo[i] + "',";
                    //}
                    //Arr += ']';

                    setTimeout(function () {
                        $("#DVPONO").igCombo('value', ArrReqNo);

                    }, 800);

                    $('#TxtValueINUSB').val(this.IMP_FOB_Value);
                    $('#TxtExchRateB').val(this.IMP_Conv_Rate);
                    $('#DDLPort').val(this.IMP_PORT).find('option:selected');

                    $('#txtBillOfEntry').val(this.IMP_BOE);
                    $('#txtBillOfEntryDate').val(this.IMP_BOE_DATE);

                    var ValueINR = parseFloat(this.IMP_FOB_Value) * parseFloat(this.IMP_Conv_Rate);
                    $('#TxtValueININRB').val(ValueINR);

                    $("#DDLShipMode").igCombo("value", this.Ship_Mode);
                    $("#DDLTransporterName").igCombo("value", this.Transporter);

                    $('#TxtShipBillNo').val(this.SB_No);
                    $('#TxtShipBillDate').val(this.SB_Dt);

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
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
        if (UniqueId == DUniqueId) {
            CountUniqueItem += 1;
            var ToBeRecvdQty = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'ToBeRecvdQty'));

            if (ToBeRecvdQty <= 0)
                ToBeRecvdQty = CurrQty;

            TotalTobeQty += ToBeRecvdQty

            if (ToBeRecvdQty >= CurrQty) {
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', CurrQty);

            }

            else {
                CurrQty = CurrQty - ToBeRecvdQty;
                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', ToBeRecvdQty);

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

    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');
        if (UniqueId == DUniqueId) {

            var ToBeRecvdQty = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'ToBeRecvdQty'));
            var CurrRecv = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'CurrRecv'));

            if (ToBeRecvdQty <= 0)
                ToBeRecvdQty = CurrQty;

            var PropQty = CurrQty / TotalTobeQty
            var CurrPropQty = (CurrRecv + (ToBeRecvdQty * PropQty)).toFixed(0);

            TotUse += parseFloat(CurrPropQty);

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', CurrPropQty);
        }
    }



    //After Balancing if found Some Bal
    for (var k = 0; k < idDetails.length; k++) {
        CurrDRow = idDetails[k];
        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');
        if (UniqueId == DUniqueId) {
            var CurrRecv = parseFloat($('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'CurrRecv'));
            var ToCurrQty = 0;

            if (TotUse > HolDQty)
                ToCurrQty = CurrRecv - parseFloat(TotUse - HolDQty);
            else
                ToCurrQty = CurrRecv + parseFloat(HolDQty - TotUse);

            $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'CurrRecv', ToCurrQty.toFixed(2));
            break;
        }
    }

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
                alert('No Record to print !');
                // $('#errorMessage').text(errMsg);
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

    var page = "/Reports/PrintReport.aspx?ChallanNo=" + GRN_No + "&CompCode=" + Compcode + "&MatType=A&ReportName=GRNREPORT&Option=1";
    page += " &Portrait=0&Locaton=GRN ACC PRINTING&ReportType=" + AllPrintType + "&RepMode=" + RepMode + "&Preview=" + Preview + "";

    window.open(page, 'popup_windowAcc' + GSTTYpe, 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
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
        draggable: false,
        resizable: false,
        width: 400,
        height: 250,
        position: ['center', 'center'],
    }).prev(".ui-dialog-titlebar").css("display", "none").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function ResetPage() {
    $('#BtnSave').val('Save');

    $('#DDLAccessoryType').val('Process').find('option:selected');
    //  $('#DDLPurchaseType').val(2).find('option:selected');
    $('#DDLPurchaseStatus').val(0).find('option:selected');
    $('#ChkBillable').prop('checked', true);
    $('#ChkWidthWise').prop('checked', false);
    $('#DDLRecvdAgainst').val(0).find('option:selected');
    //$('#DDLParty').val(0).find('option:selected');
    //$('#DDLBillIn').val(0).find('option:selected');

    BindParty('');
    BindBill_In('');
    $('#DDLSample').val(4).find('option:selected');
    $('#txtChallanNO').val('');
    $('#TxtChallanDate').val('');

    BindPO_No();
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
    $("#DVPONO").igCombo("deselectAll");
    EnableDisable(1);
    $('#BtnSave').show();
    GetEntryMinMaxDate($('#TxtGrnDate').val())
}
function EnableDisable(Type, GRNType) {
    GRNType = $("#HGRNType").val();
    if (GRNType != 'Ge') {
        if (Type == 0) {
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

        $("#DDLAccessoryType").prop('disabled', true);
        $('#DDLPurchaseType').prop('disabled', true);
        $('#DDLPurchaseStatus').prop('disabled', true);
        $('#DDLRecvdAgainst').prop('disabled', true);
        $('#DDLSample').prop('disabled', true);
        //   $('#txtChallanNO').prop('disabled', true);
        //  $('#TxtChallanDate').prop('disabled', true);
        $('#TxtGrnDate').prop('disabled', true);
    }
    else {
        //$("#DDLParty").igCombo({ disabled: false });
        //$("#DDLBillIn").igCombo({ disabled: false });
        if (GRNType != 'Ge') {
            $("#DVPONO").igCombo({ disabled: false });
        }

        $("#DDLAccessoryType").prop('disabled', false);
        $('#DDLPurchaseType').prop('disabled', false);
        $('#DDLPurchaseStatus').prop('disabled', false);
        $('#DDLRecvdAgainst').prop('disabled', false);
        $('#DDLSample').prop('disabled', false);
        $('#txtChallanNO').prop('disabled', false);
        //  $('#TxtChallanDate').prop('disabled', false);
        //  $('#TxtGrnDate').prop('disabled', false);
    }
}
function ValidateGRNGridSaving() {
    var PurchaseStatus = $('#DDLPurchaseStatus').find('option:selected').val();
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
    //else
    //    GrdName = 'GrdGRNDetail';

    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();
    var CheckDel = 0;

    if (idDetails.length > 0) {
        var TotalCurrQty = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            var HSNCode = $('#' + GrdName).jqGrid('getCell', CurrRow, 'HSNCode');
            var SACCode = $('#' + GrdName).jqGrid('getCell', CurrRow, 'SACCode');
            var DelFlag = $('#' + GrdName).jqGrid('getCell', CurrRow, 'DelFlag');

            var FQty_issue = 0, AQty_issue = 0;

            FQty_issue = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'FQty_issue'));
            AQty_issue = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'AQty_issue'));
            AlreadyRecvd = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'AlreadyRecvd'));

            // if (GRNType == 'Ge') {
            // TotalCurrQty += parseFloat($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());

            RowQty = parseFloat($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());

            if (RowQty < 0) {
                alert('Qty can`t less than zero,Please contact to administrator !');
                return false;
            }

            TotalCurrQty += RowQty;
            //}
            //else {
            //    RowQty = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'CurrRecv'));
            //    TotalCurrQty += RowQty;
            //}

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

            if (FQty_issue > 0) {

                if ((RowQty + AlreadyRecvd) > FQty_issue) {
                    alert('Can`t enter more than Fabric Issued Qty ( ' + FQty_issue + ' ) !');
                    // $('#TxtCurrQty' + CurrRow).val(FQty_issue);
                    ROwHighLighted(CurrRow);
                    return false;
                }
            }

            if (AQty_issue > 0) {

                if ((RowQty + AlreadyRecvd) > AQty_issue) {
                    alert('Can`t enter more than Accessory Issued Qty ( ' + AQty_issue + ' ) !');
                    // $('#TxtCurrQty' + CurrRow).val(AQty_issue);
                    ROwHighLighted(CurrRow);
                    return false;
                }
            }
        }
    }
    else {
        alert('No Record (s) to save !');
        return false;
    }

    var GRNAmount = parseFloat($('#LblTotalAmt').text());
    if (GRNType == 'Ge') {
        if (GRNAmount > 10000) { // Accessory Invoice Amount cant`t more than 10000  as disucussed With Dillip ji pawan sir and GIMS also Showing 

            alert('General Grn invoice Amount can`t be more than 10000 .');
            return false;
        }
    }

    var GrnDate = $('#TxtGrnDate').val().replace(/ /g, "/").replace(/-/g, "/");
    GrnDate = new Date(GrnDate);
    var today = new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate());
    //  if (today.toString() !== GrnDate.toString()) {  // removed By Pawan sir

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
function BindTransporter() {
    var CompCode = $("#HCompcode").val();
    var Status = $('#DDLPurchaseStatus').find('option:selected').val();
    var FabricType = $("#DDLAccessoryType").find('option:selected').text();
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
function ResetGSTDetailCTRL() {
    $('#TxtHSNCode').val('');
    $('#TxtSACCode').val('');
    $('#DDLCurrencyConv').val('- Select -').find('option:selected');
    $('#TxtExeRate').val('0');
    $('#DDLGSTPer').val('0').find('option:selected');
    $('#TxtDiscount').val('0');
    $('#DDLTaxablePer').val('0').find('option:selected');
    $('#TxtOthtaxAmt').val('0');
    $('#TxtOthNonTaxableAmt').val('0');
    $('#TxtRoundOff').val('0');


}
function CheckCurrQty(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var CurrQty = "0";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var ToBeRecvdQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'ToBeRecvdQty');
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

    // GetTotalInvoiceAmt();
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
function ValidateOtherONSave() {
    var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
    var RecvdAgainst = $('#DDLRecvdAgainst').find('option:selected').val();
    var ShipMode = $('#DDLShipMode').igCombo('value');

    if (PurchaseType == 1 && RecvdAgainst != 'Issue Challan' && ShipMode != 'By Hand') {


        var TransporterName = $('#DDLTransporterName').igCombo('value');
        var ShipBillNo = $('#TxtShipBillNo').val();
        var ShipBillDate = $('#TxtShipBillDate').val();

        if (TransporterName == 0 || TransporterName.trim() == '') {
            alert('Transporter Name is Must In Imported GRN.');
            return false;
        }

        if (ShipMode == 0 || ShipMode.trim() == '') {
            alert('Ship Mode is Must In Imported GRN.');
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
                    //  alert('Duplicate Invoice No. Found. ' + Retmsg);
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
        colNames: ['PO#', 'PO Date', 'Accessory', 'Type', 'Size', 'Colour', 'Ord. Qty', 'Recv.Qty', 'Bal. Qty.', 'Remark', 'Style No'],

        colModel: [
            { name: 'po_no', index: 'po_no', align: 'Left', width: 100, search: true },
            { name: 'po_date', index: 'po_date', align: 'Left', width: 100, search: true },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'Left', width: 150, search: true },
            { name: 'TYPE', index: 'TYPE', align: 'Left', width: 100, search: true },
            { name: 'SIZEs', index: 'SIZEs', align: 'Left', width: 100, search: true },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 100, search: true },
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
                draggable: false,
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
                alert('PO Date range not match to your rights days or Holiday so you can`t change.. !');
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
                $('#HGSTType').val(response.d);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function ValidateStock(Type) {
    var Compcode = $("#HCompcode").val();
    var CurrRow = 0;
    if (Type == 1)
        CurrRow = $("#DlgGRNBreakup").data('RowNo');

    var GridMaindata = GetSummaryData(Type, CurrRow);

    var GRNType = $("#HGRNType").val();
    if (GRNType == 'Ge') {

        if ($("#BtnSave").val() === 'Update') {
            var OldData = OldItemData();
            GridMaindata = GridMaindata.concat(OldData);
        }
    }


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
function GetSummaryData(Type, CurrRow) {

    var GrdName = 'GrdGRNGrouped';
    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();

    // var CurrRow = $("#DlgGRNBreakup").data('RowNo');
    var Countarr = 0;

    if (Type == 1) {

        var Process = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Process');
        var PO_No = $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No');
        var ACCESSORY = $('#' + GrdName).jqGrid('getCell', CurrRow, 'ACCESSORY');
        var TYPE = $('#' + GrdName).jqGrid('getCell', CurrRow, 'TYPE');
        var Colour = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Colour');
        var Size = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Size');
        var UOM = $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOM');

        var ShowItem = "";
        ShowItem += PO_No + ' ' + ACCESSORY + ' ' + TYPE + ' ' + Size + ' ' + Colour + ' ' + Process + ' ' + UOM;

        GridJdata[Countarr] = {

            "PO_No": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No')
            , "AccessoryId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'AccessoryId')
            , "TypeId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'TypeId')
            , "ColourId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ColourId')
            , "SizeId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'SizeId')
            , "BuyerId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'BuyerId')
            , "StyleId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'StyleId')
            , "Key_Number": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Key_number')
            , "UOM": $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOMId')
            , "Process": Process
            , "CurrQty": ($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val())
            , "PurchaseType": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PurchaseTypeRowWise')
            , "ShowItem": ShowItem
        }
        Countarr += 1;
    }
    else {

        for (var j = 0; j < idDetails.length; j++) {
            CurrRow = idDetails[j];

            var Process = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Process');
            var PO_No = $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No');
            var ACCESSORY = $('#' + GrdName).jqGrid('getCell', CurrRow, 'ACCESSORY');
            var TYPE = $('#' + GrdName).jqGrid('getCell', CurrRow, 'TYPE');
            var Colour = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Colour');
            var Size = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Size');
            var UOM = $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOM');

            var ShowItem = "";
            ShowItem += PO_No + ' ' + ACCESSORY + ' ' + TYPE + ' ' + Size + ' ' + Colour + ' ' + Process + ' ' + UOM;


            GridJdata[Countarr] = {

                "PO_No": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No')
                , "AccessoryId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'AccessoryId')
                , "TypeId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'TypeId')
                , "ColourId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ColourId')
                , "SizeId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'SizeId')
                , "BuyerId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'BuyerId')
                , "StyleId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'StyleId')
                , "Key_Number": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Key_number')
                , "UOM": $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOMId')
                , "Process": Process
                , "CurrQty": ($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val())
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
        CurrRow = idDetails[j];

        var Process = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Process');
        var PO_No = $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No');
        var ACCESSORY = $('#' + GrdName).jqGrid('getCell', CurrRow, 'ACCESSORY');
        var TYPE = $('#' + GrdName).jqGrid('getCell', CurrRow, 'TYPE');
        var Colour = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Colour');
        var Size = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Size');
        var UOM = $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOM');

        var ShowItem = "";
        ShowItem += PO_No + ' ' + ACCESSORY + ' ' + TYPE + ' ' + Size + ' ' + Colour + ' ' + Process + ' ' + UOM;
        Process = $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldProcess');

        GridJdata[Countarr] = {

            "PO_No": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No')
            , "AccessoryId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldAccessoryId')
            , "TypeId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldTypeId')
            , "ColourId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldColourId')
            , "SizeId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldSizeId')
            , "BuyerId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldBuyerId')
            , "StyleId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldStyleId')
            , "Key_Number": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldKey_number')
            , "UOM": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldUOMId')
            , "Process": Process
            , "CurrQty": 0// ($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val())
            , "PurchaseType": $('#' + GrdName).jqGrid('getCell', CurrRow, 'OldPurchaseTypeRowWise')
            , "ShowItem": ShowItem
        }
        Countarr += 1;
    }

    return GridJdata;
}
function _BindStyle() {
    var Buyer = GetSelectedValue("Dv_Buyer");
    BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { width: 250, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: false });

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
    //var CurrQty = $('#TxtCurrQty' + RowNo).val();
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

    var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();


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
            ",PurchaseType:" + JSON.stringify(PurchaseType) +

            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var MainRet = response.d;
            if (parseInt(MainRet) > 0) {
                alert('Qty. Transfered successfully !');
            }
            else {
                alert('Something going wrong  !');
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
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
    //  CurrQty = $('#TxtCurrQty' + CurrRow).val();
    CurrQty = $('#TxtCurrQty' + CurrRow).prop('title');
    //}
    //else {
    //    CurrQty = $('#' + GrdName).jqGrid('getCell', CurrRow, 'CurrRecv');
    //    Remark = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Remarks');
    //    Width = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Width');
    //}

    GridJdata[Countarr] = {

        "PO_No": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_No')
        , "AccessoryId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'AccessoryId')
        , "TypeId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'TypeId')
        , "ColourId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'ColourId')
        , "SizeId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'SizeId')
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
        , "Process": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Process')
        , "UOMId": $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOMId')
        , "PO_Id": $('#' + GrdName).jqGrid('getCell', CurrRow, 'PO_Id')
        , "Grn_Id": $('#' + GrdName).jqGrid('getCell', CurrRow, 'Grn_Id')

    }


    return GridJdata;
}

function getselectedchallan(vendorId, ChallanNo, Import,Process) {
    $('#DDLPurchaseType').val(Import).find('option:selected');
    $('#DDLPurchaseStatus').val(3).find('option:selected');
    $('#DDLPurchaseStatus').trigger('change');
    setTimeout(function () {
        $("#DDLParty").igCombo("value", vendorId);

        BindPO_No('');

    }, 500)

    setTimeout(function () {
        var ChallanNos = ChallanNo.split(',');
        $("#DVPONO").igCombo('value', ChallanNos);
        $('#BtnExecute').trigger('click');
    }, 500) 
    var curr_time = getval();
    if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime) && PendingRecCheckAcc == 'Y') {
        Mandate = 1;
        $("#DDLParty").igCombo({ disabled: true });
    }
    $("#dialog-ToBeReceiveModal1").dialog("close");
}

function GrnToBeReceivePopupClose() {
    PendingRecCheckAcc = 'N';
    $("#dialog-ToBeReceiveModal1").dialog("close");
}

function GrnToBeReceivePopup() {
    var page = "/issue/PendingToReceive?M_Type=A&PopupEnable=1";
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
                if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime) && PendingRecCheckAcc == 'Y') {
                     Mandate = 1;
                    $("#DDLParty").igCombo({ disabled: true });
                }
            },
        });

    $("#dialog-ToBeReceiveModal1").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    $("#dialog-ToBeReceiveModal1").dialog('open');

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