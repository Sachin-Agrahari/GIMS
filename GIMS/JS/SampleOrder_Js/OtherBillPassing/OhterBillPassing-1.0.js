var URL = "OtherBillPassing.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var NumberWithMinus = /[0-9\._-]/g;
var filterDate = /^([012]?\d|3[01])-([Jj][Aa][Nn]|[Ff][Ee][bB]|[Mm][Aa][Rr]|[Aa][Pp][Rr]|[Mm][Aa][Yy]|[Jj][Uu][Nn]|[Jj][u]l|[aA][Uu][gG]|[Ss][eE][pP]|[oO][Cc]|[Nn][oO][Vv]|[Dd][Ee][Cc])-(19|20)\d\d$/
var checkAllZEroaddMode = 0;
var DlgHeight = 200;
var test = new FormData();
var CountFileAppend = 0;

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

        BindGRNGroupedGrid('', '', 0);
        BindGRNDetailGrid('', '');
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
            title: 'Edit...',

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        $('#TxtSearchGRNEdit').focus();
    });

    $('#BtnAddrow').click(function () {

        var PartyId = $("#DDLParty").igCombo("value");
        if (PartyId == "" || PartyId == "0") {
            alert('Please select Party !');
            return false;
        }
        ClearCtrlPop();
        $('#BtnDeleterow').hide();
        $('#BtnAdd').val('Add');

        $("#DVGeneralAddNewRecord").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 400,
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
        Bind_RequestNo("0", "");
    });
    $("#DDLStyle").change(function () {
        BindCommonDDL("DDLKeyNumber", 7);
    });

    $("#BtnAdd").click(function () {

        if (validateAddNewRecord() == false)
            return;

        var PurchaseTypeRowWise = $('#DDLPurchaseTypeRowWise').find('option:selected').val();

        var Buyer = $("#DDLBuyer").find('option:selected').val()
        var Fabric = $("#DDLFabric").find('option:selected').val()
        var item = Buyer + '~' + Fabric;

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
    $("#txtOrderQty").blur(function () {
        CalTotalAmt();
    });
    $("#txtRate").blur(function () {
        CalTotalAmt();
    });

    $('#DDLTaxablePer').change(function () {
        BindTaxableTotal();
    });
    $('#TxtOthtaxAmt').blur(function () {
        BindTaxableTotal();
    });

    $('#BtnSave').click(function () {

        var GRNType = $("#HGRNType").val();

        var FabricType = $('#DDLFabricType').find('option:selected').val();

        CalInvoiceAmt();
        $("#DlgGSTDetail").dialog({
            title: "Invoice Amount",
            width: 330,
            height: 300,
            resizable: false,
            modal: true,
            autoOpen: true,
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

        // SaveGRN();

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

                var VendorId = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'VendorId');
                var Invoice_no = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Invoice_no');
                var invoice_dt = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'invoice_dt');

                var RoundOff = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'RoundOff');
                var Others = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Others');
                var Other_GST_Per = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Other_GST_Per');
                var Others_NT = $('#TblGRNOpen').jqGrid('getCell', CurrRow, 'Others_NT');



                $("#DDLParty").igCombo("value", VendorId);
                $('#TxtInvNO').val(Invoice_no);
                $('#TxtInvDate').val(invoice_dt);
                $('#DDLTaxablePer').val(Other_GST_Per).find('option:selected');
                $('#TxtOthtaxAmt').val(Others);
                $('#TxtOthNonTaxableAmt').val(Others_NT);
                $('#TxtRoundOff').val(RoundOff);

                //if (DaysValid == 0) {
                //    alert('This is too much old GRN ,You have no right to edit !');
                //    return;

                //}
                //if (ExtraQtyLock == 'A' && Aut_upd != 'Y') {
                //    alert('GRN is approved ,so you can not Edit.  !');
                //    return;

                //}

                //if (TC != '') {
                //    alert('GRN Already passed so you can not Edit  !');
                //    return;
                //}

                //if (accountcopy == 'Y') {
                //    alert('Account copy Printed  so you can not Edit   !');
                //    return;
                //}

                //if (PassDt != '') {
                //    alert('GRN Already passed  at ( ' + PassDt + ' ) so you can not Edit  !');
                //    return;
                //}

                $('#TxtGRNNO').val(Grn_no);
                $('#TxtGrnDate').val(Grn_Date);

                //   Bind_EditGrnFields(Grn_no, '');             
                BindGRNGroupedGrid(Grn_no);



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
    });

});

function Bind_RequestNo(Buyer, RefNo) {

    $('#ddlTRFRef').find('option').remove();

    var compcode = $("#HCompcode").val();
    if (Buyer == "" || Buyer == "0") {
        Buyer = $("#DDLBuyer").find("option:selected").val();
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindRequestNo",
        contentType: "application/json; charset=utf-8",
        data: {
            compcode: JSON.stringify(compcode), BuyerID: JSON.stringify(Buyer)
            , Ref_no: JSON.stringify(RefNo)
        },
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
function OnLoadCallEditMethod(Compcode, Mattype, Company, Factory, Username, Compname, GRNType, UserId
    , Knits_Flag, DelPer, ActualDate, PrintPer, SavePer, GRN_No, Grn_dt, Vendor, Invoice_no, invoice_dt
    , gst_type, OtherTaxAmt, OtherTaxPer, OthNonTaxableAmt, RoundOff, Bill_Amount) {

    //if (PrintPer == 1)
    //    $('#BtnPrint').show();

    if (SavePer == 1) {
        $('#BtnNew').show();
        //$('#BtnOpen').show();
        $('#BtnSave').show();
    }

    BindParty(Vendor);

    $('#HActualPODate').val(ActualDate);

    if (Compcode == '' || Company == '' || Username == '' || Compname == '') {
        alert('Session Expired !');
        return;
    }

    //var Check = CheckSession();
    //var number = Check.replace(/[^0-9]/g, '')
    //if (number == 0)
    //    return;

    BinddateTimePicker();

    BindCommonDDL("DDLFabric", 1);
    BindCommonDDL("DDLBuyer", 5);
    BindCommonDDL("DDLUOM", 4);
    BindCommonDDL("DDLProcess", 3);
    BindPrint('DDLPrint', 0, 0);
    BindColour("DDLColour", 0, 0);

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

    if (GRN_No != "") {
        $("#TxtGRNNO").val(GRN_No);
        $("#TxtGrnDate").val(Grn_dt);
        $("#TxtInvNO").val(Invoice_no);
        $("#TxtInvDate").val(invoice_dt);
        $("#HGSTType").val(gst_type);
        $("#BtnSave").val('Update');
        $("#TxtGrnDate").attr("disabled", "disabled");
        BindGRNGroupedGrid(GRN_No);
        $("#BtnAddrow").css('display', 'none');

        $("#DDLTaxablePer").val(OtherTaxPer).find("option:selected");
        $("#TxtOthtaxAmt").val(OtherTaxAmt);
        $("#TxtOthNonTaxableAmt").val(OthNonTaxableAmt);
        $("#TxtRoundOff").val(RoundOff);
        $("#TxtInvAmt").val(Bill_Amount);

    }
    else {
        $("#BtnAddrow").css('display', '');
        BindLocalGrid();
        GenerateGRNNo();
    }

    BindGSTDetails();

}

function BinddateTimePicker() {

    var ActualDate = $('#HActualPODate').val();
    $('#TxtGrnDate').datepicker({
        dateFormat: 'dd-M-yy',
        //  minDate: new Date('2018/08/02'),
        //  maxDate: new Date('2018/08/14'),
        maxDate: '0',
        beforeShowDay: function (date) {
            var day = date.getDay();
            return [day != 0, ''];
        }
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

    $('#TxtGateEntryDate').datepicker({
        dateFormat: 'dd-M-yy',
    });//.datepicker("setDate", "0");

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
function UploadImag() {
    $('#txtfileupload1').trigger('click');
}
function readURL(input) {

    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#imgFabric').attr('src', e.target.result);
        }

        reader.readAsDataURL(input.files[0]);
    }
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

}
function BindParty(Vendor) {

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindParty",
      contentType: "application/json; charset=utf-8",
      data: {},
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
              disabled: (Vendor != "0" ? true : false)
          });


          $("#" + Ctrl).igCombo("value", Vendor);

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
              width: 142,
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
                width: 142,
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
    BindPrintApi(ObjectName, { dropDownWidth: 250, dropDownHeight: 200, width: 139, height: 25, placeHolder: 'Print ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindColour(ObjectName, ids, IDVal) {
    BindColourApi(ObjectName, { dropDownWidth: 250, dropDownHeight: 200, width: 139, height: 25, placeHolder: 'Colour ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindLocalGrid() {
    //<img src="/Assets/aspnet_client/system_web/4_0_30319/crystalreportviewers13/js/crviewer/images/leftTriangle.gif"/>
    $('#GrdGRNGrouped').jqGrid('GridUnload');
    $("#GrdGRNGrouped").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Buyer', 'Style'
            , '<span onclick="MoveLeft();"> Key Number</span> ', 'TRF #'
            , 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Rate'
            , 'Qty', 'UOM', 'Remarks'
            , '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
                    { name: 'Style', index: 'Style', align: 'left', width: 70, },
                    { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },
                    { name: 'TRFNO', index: 'TRFNO', hidden: true },
                    { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100, hidden: true },
                    { name: 'Print', index: 'Print', align: 'left', width: 60, hidden: true },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60, hidden: true },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80, hidden: true },
                    { name: 'Process', index: 'Process', align: 'left', width: 60, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 60 },
                    { name: 'CurrRecv', index: 'CurrRecv', align: 'right', width: 60 },//, formatter: TextCurrQty
                    { name: 'UOM', index: 'UOM', align: 'left', width: 30, },
                    { name: 'Remark', index: 'Remark', align: 'left', width: 80 },//, formatter: TextRemark  

                    { name: 'UOMId', index: 'UOMId', hidden: true },
                    { name: 'FabricId', index: 'FabricId', hidden: true },
                    { name: 'PrintId', index: 'PrintId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'QualityId', index: 'FabricId', hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'UniqueId', index: 'UniqueId', hidden: true },

                    { name: 'HSNCode', index: 'HSNCode', hidden: true },
                    { name: 'SACCode', index: 'SACCode', hidden: true },

                    { name: 'GSTPer', index: 'GSTPer', hidden: true },
                    { name: 'CGST', index: 'CGST', hidden: true },
                    { name: 'SGST', index: 'SGST', hidden: true },
                    { name: 'IGST', index: 'IGST', hidden: true },
                    { name: 'TaxablePer', index: 'TaxablePer', hidden: true },

                    { name: 'lnkEdit', index: 'lnkEdit', align: 'right', width: 40, formatter: LnkEdit },
                    { name: 'DelFlag', index: 'DelFlag', hidden: true },
                   
        ],
        height: 280,
        width: 1080,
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
    strRet += '  onkeyup = "ChangeCurrQty(' + options.rowId + ',event);" ';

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
function BindGRNGroupedGrid(GRN_No) {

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
            GRN_No: GRN_No
        },
        colNames: ['Buyer', 'Style'
             , '<span onclick="MoveLeft();"> Key Number</span> ', 'TRF #'
             , 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Rate'
             , 'Qty', 'UOM', 'Remarks'
             , '', '', '', '', '', '', ''
             , '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
                    { name: 'Style', index: 'Style', align: 'left', width: 70, },
                    { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },
                    { name: 'TRFNO', index: 'TRFNO' },
                    { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100, hidden: true },
                    { name: 'Print', index: 'Print', align: 'left', width: 60, hidden: true },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60, hidden: true },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80, hidden: true },
                    { name: 'Process', index: 'Process', align: 'left', width: 60, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 60 },
                    { name: 'CurrRecv', index: 'CurrRecv', align: 'right', width: 60 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 30, },
                    { name: 'Remark', index: 'Remark', align: 'left', width: 80 },//, formatter: TextRemark
                    { name: 'UOMId', index: 'UOMId', hidden: true },
                    { name: 'FabricId', index: 'FabricId', hidden: true },
                    { name: 'PrintId', index: 'PrintId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'QualityId', index: 'FabricId', hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'UniqueId', index: 'UniqueId', hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', hidden: true },
                    { name: 'SACCode', index: 'SACCode', hidden: true },
                    { name: 'GSTPer', index: 'GSTPer', hidden: true },
                    { name: 'CGST', index: 'CGST', hidden: true },
                    { name: 'SGST', index: 'SGST', hidden: true },
                    { name: 'IGST', index: 'IGST', hidden: true },
                    { name: 'TaxablePer', index: 'TaxablePer', hidden: true },
                    { name: 'lnkEdit', index: 'lnkEdit', align: 'right', width: 40, formatter: LnkEdit },
                    { name: 'DelFlag', index: 'DelFlag', hidden: true },
                   
        ],
        height: 300,
        width: 1080,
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

            $("#cb2").prop('checked', true)
            $("#GridArea").slideDown();

            //GetTotalQty();
            //GetTotalInvoiceAmt();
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
    if (POQty < 0)
        POQty = 0;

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

    $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'GrossQty', CurrQty);
    GetTotalInvoiceAmt();

    ReplicateGrossNetQty(CurrGRow);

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
    if (PurchaseType == 1)
        $('#TxtCurrRate').prop('disabled', false);
    else
        $('#TxtCurrRate').prop('disabled', true);

    BindGSTPopup(CurrGRow);

    $("#DlgGSTDetail").data('CurrRow', CurrGRow);
    BindTaxableTotal();

    //CalTotalAmt();
    //$("#TblIGSBreakup").hide();
    //var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

    var Ret = true;

    $("#DlgGSTDetail").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 'auto',
        height: 600,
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
    if (GrossQty == 0 || GrossQty < CurrQty) {
        $('#GrdGRNGrouped').jqGrid('setCell', CurrGRow, 'GrossQty', CurrQty);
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

    $('#TxtExeRate').trigger('keyup');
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

    var TotalIGST_VAlue = 0;
    var TotalCGST_VAlue = 0;
    var TotalSGST_VAlue = 0;
    var GSTType = "C";

    var TotalAmt = 0;

    var Rate = ($("#txtRate").val() == '' ? '0' : $("#txtRate").val());
    var GrossQty = ($("#txtOrderQty").val() == '' ? '0' : $("#txtOrderQty").val());
    var GSTPer = $("#DDLGSTPer").find('option:selected').val();

    var CheckGSTType = $('#HGSTType').val();

    var Amt = parseFloat(GrossQty) * parseFloat(Rate);
    $('#TxtIGST').val('0');
    $('#TxtSGST').val('0');
    $('#TxtCGST').val('0');

    if (CheckGSTType == 'I') {
        TotalIGST_VAlue = parseFloat((Amt * GSTPer) / 100);
        $('#TxtIGST').val(TotalIGST_VAlue.toFixed(2));
    }
    else if (CheckGSTType == 'C') {

        var CGST = parseFloat(GSTPer) / 2;
        var SGST = parseFloat(GSTPer) / 2;

        TotalCGST_VAlue = parseFloat((Amt * CGST) / 100);
        TotalSGST_VAlue = parseFloat((Amt * SGST) / 100);

        $('#TxtSGST').val(TotalSGST_VAlue.toFixed(2));
        $('#TxtCGST').val(TotalCGST_VAlue.toFixed(2));
    }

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

    var TRFNO = $("#ddlTRFRef").find('option:selected').val();

    var Width = $("#DDLWidth").find('option:selected').val();
    var L_Size = $("#TxtL_size").val();
    var Remarks = $("#TxtRemraks").val();

    //if (Fabric == '0') {
    //    $("#DDLFabric").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
    //    alert('Please select Fabric !');
    //    return false;
    //}
    //else {
    //    $("#DDLFabric").css('box-shadow', '');
    //}

    var CurrRowId = $("#DVGeneralAddNewRecord").data('RowId');

    //if (Process == '0') {
    //    $("#DDLProcess").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
    //    alert('Please select Process !');
    //    return false;
    //}
    //else {
    //    $("#DDLProcess").css('box-shadow', '');
    //}
    if (TRFNO == '-Select-') {
        $("#ddlTRFRef").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Select TRF No. !');
        return false;
    }
    else {
        $("#ddlTRFRef").css('box-shadow', '');
    }

   if (Buyer == '0') {
        $("#DDLBuyer").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Please select Buyer !');
        return false;
    }
    else {
        $("#DDLBuyer").css('box-shadow', '');
    }
    //if (Style == '0') {
    //    $("#DDLStyle").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
    //    alert('Please select Style !');
    //    return false;
    //}
    //else {
    //    $("#DDLStyle").css('box-shadow', '');
    //}
    //if (KeyOptionLen > 1) {

    //    if (KeyNumber == '0') {
    //        $("#DDLKeyNumber").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
    //        alert('Please select Key Number !');
    //        return false;
    //    }
    //}
    //else {
    //    $("#DDLKeyNumber").css('box-shadow', '');
    //}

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

    if ($("#TxtHSNCode").val() == '' && $("#TxtSACCode").val() == '') {
        $("#TxtSACCode").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alert('Enter HSN Code OR SAC Code !');
        return false;
    }
    else {
        $("#TxtSACCode").css('box-shadow', '');
    }


    //if (!$('#txtfileupload1').val() && $("#BtnAdd").val() != 'Update') {
    //    alert('Select Image !');
    //    return false;
    //}


    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var check = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var RowId = j + 1;
        if (CurrRowId == RowId)
            continue;

        var Buyer1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'BuyerId');

        var Fabric1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Fabric');
        var Print1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Print');
        var Colour1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Colour');
        var Quality1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Quality');
        var Process1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Process');
        var Style1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Style');
        var Key_number1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'Key_number');
        var UOM1 = $('#GrdGRNGrouped').jqGrid('getCell', RowId, 'UOM');

        if (Fabricname.trim() == Fabric1.trim() && Buyer.trim() == Buyer1.trim()) {
            check = 1;
            break;
        }
        //if (Fabricname.trim() == Fabric1.trim() && Printname.trim() == Print1.trim() && Colourname.trim() == Colour1.trim()
        //    && Qualityname.trim() == Quality1.trim()
        //    && Processname.trim() == Process1.trim() && Stylename.trim() == Style1.trim() && KeyNumber.trim() == Key_number1.trim()
        //    && UOMname.trim() == UOM1.trim()) {
        //    check = 1;
        //    break;
        //}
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

    // $("#TxtCurrQty" + Row).val(OrderQty);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'CurrRecv', OrderQty);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Fabric', Fabric);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'FabricId', FabricId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Quality', Quality);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'QualityId', QualityId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Process', Process);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'UOM', UOM);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'UOMId', UOMId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Remark', Remarks);
    // $('#TxtRemark' + Row).val(Remarks);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Buyer', Buyer);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'BuyerId', BuyerId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Style', Style);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'StyleId', StyleId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Key_number', Key_number);

    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Print', Print);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Colour', Colour);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'PrintId', PrintId);
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'ColourId', ColourId);

    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'DelFlag', "0");
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'Rate', Rate);

    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'HSNCode', $('#TxtHSNCode').val());
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'SACCode', $('#TxtSACCode').val());
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'GSTPer', $("#DDLGSTPer").find('option:selected').val());
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'CGST', $('#TxtCGST').val());
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'SGST', $('#TxtSGST').val());
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'IGST', $('#TxtIGST').val());
    $('#GrdGRNGrouped').jqGrid('setCell', idDetails[j], 'TRFNO', ($("#ddlTRFRef").find('option:selected').val() == '-Select-' ? '' : $("#ddlTRFRef").find('option:selected').val()));

}
function GetDataForGrid(DelFlag) {

    var GridJdata = new Array();
    var LastIndex = 0;
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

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
                , "CurrRecv": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrRecv')// $("#TxtCurrQty" + RowNo).val()
                , "UOM": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UOMId')
                , "Remark": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Remark') // $('#TxtRemark' + RowNo).val()
                , "Buyer": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Buyer')
                , "BuyerId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'BuyerId')
                , "Style": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Style')
                , "StyleId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'StyleId')
                , "Key_number": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Key_number')
                , "Print": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Print')
                , "Colour": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Colour')
                , "PrintId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ColourId')
                , "ValidRow": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ValidRow')
                , "DelFlag": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "UniqueId": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UniqueId')
                , "HSNCode": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'HSNCode')
                , "SACCode": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'SACCode')
                , "GSTPer": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'GSTPer')
                , "CGST": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CGST')
                , "SGST": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'SGST')
                , "IGST": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'IGST')
                , "TaxablePer": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TaxablePer')
                , "TRFNO": $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TRFNO')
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
            , "Print": Print
            , "Colour": Colour
            , "PrintId": PrintId
            , "ColourId": ColourId
            , "DelFlag": "0"
            , "UniqueId": ""
            , "HSNCode": $('#TxtHSNCode').val()
            , "SACCode": $('#TxtSACCode').val()
            , "GSTPer": $("#DDLGSTPer").find('option:selected').val()
            , "CGST": $('#TxtCGST').val()
            , "SGST": $('#TxtSGST').val()
            , "IGST": $('#TxtIGST').val()
            , "TaxablePer": "0"
            , "TRFNO": ($("#ddlTRFRef").find('option:selected').val() == '-Select-' ? '' : $("#ddlTRFRef").find('option:selected').val())
        }

    }
    return GridJdata;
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
    ////$("#DVGeneralAddNewRecord").data('OrderQty', OrderQty);
    ////$("#DVGeneralAddNewRecord").data('RecQty', RecQty);
    ////$("#DVGeneralAddNewRecord").data('ValidRow', ValidRow);

    //$("#DVGeneralAddNewRecord").find("input,button,textarea,select").attr("disabled", "disabled");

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
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px")
        .css("font-family", "Calibri").css("font-weight", "bold");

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
    var OrderQty = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrRecv');
    // var OrderQty = $('#TxtCurrQty' + rowId).val();

    var UOM = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UOM');
    var UOMId = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'UOMId');
    var Remarks = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Remark');
    // var Remarks = $('#TxtRemark' + rowId).val();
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

    var HSNCode = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'HSNCode');
    var SACCode = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'SACCode');
    var GSTPer = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'GSTPer');
    var CGST = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CGST');
    var SGST = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'SGST');
    var IGST = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'IGST');

    var TRFNO = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'TRFNO');

    var ImageID = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'ImageID');

    Bind_RequestNo(BuyerId, TRFNO);

    $("#MainDiv1").find('img').remove();
    var src1 = "";
    if ($("#BtnSave").val() == "Update") {
        src1 = ' <img id="imgFabric" src="UploadDocument/Handler.ashx?Tbid=' + ImageID + '"  style="width:160px;height:160px"  onclick="return UploadImag();"  />';
    }
    else
        src1 = '<img id="imgFabric" src="../../images/No_Image_Available.png" style="width: 160px;height:160px" onclick="return UploadImag();" /> '

    $("#MainDiv1").append(src1);

    $("#TxtHSNCode").val(HSNCode);
    $("#TxtSACCode").val(SACCode);
    $("#DDLGSTPer").val(GSTPer).find('option:selected');
    $("#TxtCGST").val(CGST);
    $("#TxtSGST").val(SGST);
    $("#TxtIGST").val(IGST);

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

    $("#DDLFabric").attr('disabled', true);
    //if ($("#HKnits_Flag").val() == 'N') {
    //  //  $("#DDLFabric").attr('disabled', 'disabled');
    //    $("#DDLQuality").attr('disabled', 'disabled');
    //}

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

    // $("#DVGeneralAddNewRecord").find("input,button,textarea,select").attr("disabled", false);

    if ($("#BtnSave").val() === 'Update') {

        if (PurchaseTypeRowWise == 2) {
            $("#txtRate").attr('disabled', 'disabled');
            $("#ChkApproxRate").attr('disabled', 'disabled');
        }
    }
    // }, 2500);
    $("#TxtL_size").val(L_Size);
    $("#TxtRemraks").val(Remarks);
    CalTotalAmt();
}
function ROwHighLighted(RowId) {
    $('.ui-state-highlight').css('background', 'none');
    $('.ui-widget-content').css('background', 'white');
    $('.jqgrow ui-row-ltr').css('background', 'none');
    $('.ui-state-highlight').css('background', 'none');
    $('#GrdGRNGrouped').find('#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');
}
function ClearCtrlPop() {
    $("#DDLFabric").attr('disabled', false);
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
    $("#TxtHSNCode").val('');
    $("#TxtSACCode").val('');
    $("#DDLGSTPer").val(0).attr("selected", "selected");
    $("#TxtCGST").val('');
    $("#TxtSGST").val('');
    $("#TxtIGST").val('');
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
    strRet = '<input type="text" id="TextIGST_per-' + options.rowId + '" value="' + rowObject.IGST_per + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;"  ';
    strRet += ' onkeyup="CalIGSTAmt(' + options.rowId + ',event);" onkeypress="return restrictInput(this, event,  integerOnly,3);"  onclick="select();">';
    return strRet;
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

function ValidateGrndate(Grndate, Type) {
    var PONos = GetSelectedItemfromDropDown('DVPONO');


    var MatType = "F";

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/ValidateGrndate",
        dataType: 'json',
        async: false,
        data: "{PONos:" + JSON.stringify(PONos) + ",Grndate:" + JSON.stringify(Grndate) + ",MatType:" + JSON.stringify(MatType) + "}",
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
            Compcode: Compcode, UserId: UserId, GRNNo: GRNNo, Bind: 0, MatType: MatType, StyleNo: StyleNo
        },
        colNames: ['', 'GRN#', 'GRN Date', 'Vendor', 'Buyer', 'Style', 'Key #', 'Item', 'Status', ''
                    , '', '', '', '', '', '','','','',''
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
                    { name: 'TC', index: 'TC', align: 'Left', width: 30, hidden: true },
                    { name: 'ExtraQtyLock', index: 'ExtraQtyLock', align: 'Left', width: 30, hidden: true },
                    { name: 'PassDt', index: 'PassDt', align: 'Left', width: 30, hidden: true },

                    { name: 'VendorId', index: 'VendorId', align: 'Left', width: 30, hidden: true },
                    { name: 'Invoice_no', index: 'Invoice_no', align: 'Left', width: 30, hidden: true },
                    { name: 'invoice_dt', index: 'invoice_dt', align: 'Left', width: 30, hidden: true },

                    { name: 'Others', index: 'Others', align: 'Left', width: 30, hidden: true },
                    { name: 'Other_GST_Per', index: 'Other_GST_Per', align: 'Left', width: 30, hidden: true },
                    { name: 'Others_NT', index: 'Others_NT', align: 'Left', width: 30, hidden: true },
                    { name: 'RoundOff', index: 'RoundOff', align: 'Left', width: 30, hidden: true },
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

    var Grn_No = $("#TxtGRNNO").val();
    var GrnDate = $("#TxtGrnDate").val();
    var Party = $("#DDLParty").igCombo("value");
    var InvNO = $("#TxtInvNO").val();
    var InvDate = $("#TxtInvDate").val();
    var AuditRemarks = $("#TxtAuditRemarks").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
              ",Grn_No:" + JSON.stringify(Grn_No) +
              ",GrnDate:" + JSON.stringify(GrnDate) +
              ",Party:" + JSON.stringify(Party) +
              ",InvNO:" + JSON.stringify(InvNO) +
              ",InvDate:" + JSON.stringify(InvDate) +
              ",AuditRemarks:" + JSON.stringify(AuditRemarks) +
              ",UserId:" + JSON.stringify(UserId) +
              ",Compcode:" + JSON.stringify(Compcode) +
              ",Company:" + JSON.stringify(Company) +
              ",Factory:" + JSON.stringify(Factory) +
              ",Username:" + JSON.stringify(Username) +
              ",Compname:" + JSON.stringify(Compname) +
              ",Mode:" + JSON.stringify(Mode) +
             "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            var Grn_No = response.d;

            if (Grn_No == "0") {
                alert('Duplicate Invoice No. ! ');
                return;
            }
            else if (Grn_No != "") {
                alert('Record Saved successfully ! ');

            }
            else {
                alert("Something going wrong !");
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}

function CalInvoiceAmt() {

    var GrdName = 'GrdGRNGrouped';

    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var CurrQty = 0, Rate = 0, GSTPer = 0;


    if (idDetails.length > 0) {
        var TotalVal = 0;

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            CurrQty = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'CurrRecv');
            Rate = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'Rate');
            GSTPer = $('#GrdGRNGrouped').jqGrid('getCell', idDetails[j], 'GSTPer');

            TotalVal += ((parseFloat(CurrQty) * parseFloat(Rate)) + (((parseFloat(CurrQty) * parseFloat(Rate)) * parseFloat(GSTPer)) / 100));
        }

        $("#TxtTotalValue").val(TotalVal);
        InvoiceAmt();

    }

}

function InvoiceAmt() {
    var TotalVal = $("#TxtTotalValue").val();

    var TxtOthtaxAmt = ($("#TxtOthtaxAmt").val() == "" ? "0" : $("#TxtOthtaxAmt").val());

    var TxtOtherGST = $("#DDLTaxablePer").find("option:selected").val();

    var TxtOthNonTaxableAmt = ($("#TxtOthNonTaxableAmt").val() == "" ? "0" : $("#TxtOthNonTaxableAmt").val());
    var TxtRoundOff = ($("#TxtRoundOff").val() == "" ? "0" : $("#TxtRoundOff").val());
    TotalVal = parseFloat(TotalVal) + parseFloat(TxtOthtaxAmt) + ((parseFloat(TxtOthtaxAmt) * parseFloat(TxtOtherGST)) / 100)
        + parseFloat(TxtOthNonTaxableAmt) + parseFloat(TxtRoundOff);

    $("#TxtInvAmt").val(TotalVal);
}

function GetMainGridJsonData() {

    var GRNType = $("#HGRNType").val();

    var GrdName = 'GrdGRNGrouped';

    var GridJdata = new Array();
    var idDetails = jQuery("#" + GrdName).getDataIDs();

    var CurrQty = 0;
    var Remark = "";
    var Width = "0";

    if (idDetails.length > 0) {
        var Countarr = 0;

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            CurrQty = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CurrRecv');

            Remark = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Remark');
            Width = $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Width');


            if (CurrQty > 0)
                checkAllZEroaddMode = 1;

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
                , "CurrQty": CurrQty
                , "Remark": Remark
                , "HSNCode": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'HSNCode')
                , "SACCode": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'SACCode')
                , "GSTPer": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'GSTPer')
                , "CGST": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'CGST')
                , "SGST": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'SGST')
                , "IGST": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'IGST')
                , "TaxablePer": $("#TxtTotalValue").val()
                , "Discount": "0"
                , "totalTaxableAmt": $("#DDLTaxablePer").find("option:selected").val()
                , "OthtaxAmt": $("#TxtOthtaxAmt").val()
                , "OthNonTaxableAmt": $("#TxtOthNonTaxableAmt").val()
                , "RoundOff": $("#TxtRoundOff").val()
                , "InvAmt": $("#TxtInvAmt").val()
                , "UOMId": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'UOMId')
                , "DelFlag": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'DelFlag')
                , "Emb_type": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Emb_type')
                , "TRFNO": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'TRFNO')
                , "Process": $('#' + GrdName).jqGrid('getCell', idDetails[j], 'Process')
                , "ProcessWF": ""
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

                    $('#TxtAuditRemarks').val(this.Audit_remarks);
                    $('#TxtInvNO').val(this.Invoice_No);
                    $('#TxtInvDate').val(this.Invoice_dt);
                    $('#TxtGateEntryNo').val(this.GateEntryNo);
                    $('#TxtGateEntryDate').val(this.GateEntryDt);

                    if (this.Billable == 1)
                        $('#ChkBillable').prop('checked', true);
                    else
                        $('#ChkBillable').prop('checked', false);

                    if (this.Width_Wise == 1)
                        $('#ChkWidthWise').prop('checked', true);
                    else
                        $('#ChkWidthWise').prop('checked', false);

                    var Grn_ag = this.Grn_ag.trim();

                    // var optionExists = ($('#DDLRecvdAgainst option[value=' + Grn_ag + ']').length > 0);
                    //   if (!optionExists) {
                    $('#DDLRecvdAgainst').append("<option selected='selected' value='" + Grn_ag + "'>" + Grn_ag + "</option>");
                    //  }

                    //$('#DDLRecvdAgainst').val(this.Grn_ag).find('option:selected');



                    var VendorId = this.Vendor;
                    var Bill_inId = this.Bill_in;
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
    $('#DDLSample').val(0).find('option:selected');
    $('#txtChallanNO').val('');
    $('#TxtChallanDate').val('');
    $('#BtnSave').show();

    BindPO_No('');
    $('#GrdGRNGrouped').jqGrid('clearGridData');
    // $('#GrdGRNDetail').jqGrid('clearGridData');

    $("#cb1").prop('checked', true)
    $("#GridFilter").slideDown();



    $("#cb2").prop('checked', false)
    $("#GridArea").slideUp();

    GenerateGRNNo();

    $('#TxtValueINUSB').val(0);
    $('#TxtExchRateB').val(1);
    $('#TxtValueININRB').val(0);
    //  $('#GrdGRNDetail').jqGrid('clearGridData');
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


}

function EnableDisable(Type) {
    var GRNType = $("#HGRNType").val();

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

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            var HSNCode = $('#' + GrdName).jqGrid('getCell', CurrRow, 'HSNCode');
            var SACCode = $('#' + GrdName).jqGrid('getCell', CurrRow, 'SACCode');
            var UOM = $('#' + GrdName).jqGrid('getCell', CurrRow, 'UOM');
            var Category = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Category');
            var Width = $('#txtwidth' + CurrRow).val().trim() == '' ? '0' : $('#txtwidth' + CurrRow).val();

            var FQty_issue = 0, AQty_issue = 0, RowQty = 0;

            FQty_issue = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'FQty_issue'));
            AQty_issue = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'AQty_issue'));
            AlreadyRecvd = parseFloat($('#' + GrdName).jqGrid('getCell', CurrRow, 'AlreadyRecvd'));
            var Fabric = $('#' + GrdName).jqGrid('getCell', CurrRow, 'Fabric');

            //  if (GRNType == 'Ge') {
            RowQty = parseFloat($('#TxtCurrQty' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty' + CurrRow).val());
            TotalCurrQty += RowQty;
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
                        if (Width == 0) {
                            alert('Width Can`t be zero or blank !');
                            return false;
                        }
                    }
                }
            }

            if (RowQty == 0) {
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

    if (GRNType == 'Ge') {
        if (TotalCurrQty > 20000) {
            alert('General Grn Qty can`t be more than 20000 .');
            return false;
        }
    }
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

//function ChangeKeyUp(RowNo, event) {
//    var Width = parseInt($('#txtwidth' + RowNo).val().trim() == '' ? '0' : $('#txtwidth' + RowNo).val());
//    if (Width > 100) {
//        alert('Width can`t be more than 100..');
//        $('#txtwidth' + RowNo).val(100);
//    }

//    var idGroupDetails = jQuery("#GrdGRNGrouped").getDataIDs();
//    var idDetails = jQuery("#GrdGRNDetail").getDataIDs();
//    var CurrDRow = 0;

//    var Gwidth = $('#txtwidth' + RowNo).val();
//    var UniqueId = $('#GrdGRNGrouped').jqGrid('getCell', RowNo, 'UniqueId');

//    for (var k = 0; k < idDetails.length; k++) {
//        CurrDRow = idDetails[k];
//        var DUniqueId = $('#GrdGRNDetail').jqGrid('getCell', CurrDRow, 'UniqueId');

//        if (UniqueId == DUniqueId) {
//            if (Gwidth != '')
//                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'Width', Gwidth);
//            else
//                $('#GrdGRNDetail').jqGrid('setCell', CurrDRow, 'Width', ' ');
//        }
//    }
//}

function CheckCurrQty(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdGRNGrouped").getDataIDs();

    var CurrQty = "0";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var ToBeRecvdQty = $('#GrdGRNGrouped').jqGrid('getCell', CurrRow, 'ToBeRecvdQty');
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
    var TotalInvAmt = 0, OthtaxAmt = 0, RoundOff = 0, totalTaxableAmt = 0, GStPerQty = 0, GSQt = 0, OthNonTaxableAmt = 0;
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

        GSQt = (GrossQty * RateINR);
        GSQtWithoutDisc = GSQt - ((GSQt * Discount) / 100);

        GStPerQty += (GSQtWithoutDisc + ((GSQtWithoutDisc * GSTPer) / 100));
    }

    TotalInvAmt = GStPerQty + OthNonTaxableAmt + totalTaxableAmt + RoundOff;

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

                "Bale_No": 0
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

                "Bale_No": $('#TxtBale_No' + CurrRow).val()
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

            "Bale_No": 0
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

    return $.ajax(
    {
        type: 'POST',
        url: URL + "/CheckDuplicateInvoiceNo",
        contentType: "application/json; charset=utf-8",
        data: "{NewchallanNo:" + JSON.stringify(txttxtInvoiceNo) + ",InvoiceDate:" + JSON.stringify(txtInvoicedate) + ",Vendor:" + JSON.stringify(ddlvendor) + ",AllIds:" + JSON.stringify(lblhideId) + "}",
        dataType: "json",
        async: false,
        success: function (response) {
            if (response.d == 1) {
                alert('Please check Invoice No. ! Duplicate Invoice No. Found.');
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    }).responseText;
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

          $('#HGSTType').val(retData);

          //var ArrData = retData.split('$');
          //var Import = 2;
          // var SecondArr = ArrData[1].trim();

          //if (SecondArr == 1)
          //    Import = 1;
          //else
          //    Import = 2;
          //$('#HGSTType').val(ArrData[0]);
          //$('#HImport').val(Import);

          //DlgHeight = 200;
          //if (Import == 1) {
          //    DlgHeight = 250;
          //    $('#TrShipMentDetail1').show();
          //    $('#TrShipMentDetail2').show();
          //    $('#BtnImportGSTDetail').show();
          //}
          //else {
          //    $('#TrShipMentDetail1').hide();
          //    $('#TrShipMentDetail2').hide();
          //    $('#BtnImportGSTDetail').hide();
          //}

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}