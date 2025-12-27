var URL = "Default.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var BindGridCount = 0;
var FilterPopup = 0;
var Collapse1 = 0;
var ContentBind = 0;
var ReorderReset = 0;
var CheckReq = true;
var CheckFabric_ContentGlobal = 0;
var FabricPurchaseType = 0;
$(document).ready(function () {
    $(document).keyup(function (e) {

        if (e.keyCode == 116 && e.altKey) {
            $(".BtnExecute").trigger('click');
        }
        if ((e.keyCode == 97 || e.keyCode == 65) && e.altKey) {
            location.reload();
        }
    });
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $(".BtnExecute").click(function () {
        CheckBudgettingLock();
    });

    $("#txt_Buyer").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVBuyer label').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });

    $("#txt_Style").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVStyle label').each(function () {

            var CheckVal = $(this).find('input[type="checkbox"]').prop('checked');

            //alert(input.prop('checked'));

            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1 || CheckVal == true) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });
    $("#txt_KeyNumber").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVKeyNumber label').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });
    $("#txt_EDPNumber").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVEDPNumber label').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });
    $("#txt_Process").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVProcess label').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });
    $("#txt_Item").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVItem label').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });
    $("#txt_QualitySize").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVQualitySize label').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });
    $("#txt_PrintType").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVPrintType label').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });
    $("#txt_Colour").bind('keyup', function () {
        var filter = $(this).val();
        $('#DVColour label').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
                $(this).next('br').remove();
                $(this).after('<br/>');
            } else {
                $(this).hide();
                $(this).next('br').remove();
            }
        });
    });

    $("#TxtRemark").keyup(function () {
        $(this).attr('title', $(this).val());
    });

    $("input[type='text']").change(function () {
        $(this).attr('title', $(this).val());
    });

    $("#BTnFinalSave").click(function () {
        var Mode = $("#HMode").val();
        var CheckEdit = $('#ChkEditReq').prop('checked');

        if (Mode == 0 && CheckEdit == true) {
            CheckManualRequisition();
        }
        else {
            CheckReq = true;
        }

        if (SaveValidation() == false)
            return;

        if (CheckReq == false)
            return;

        var POFrom = $("#DDLPOFrom").find('option:selected').val();
        if (POFrom == "0" || POFrom == "") {
            $("#LblConfirmMsg").text('PO FROM Unit is blank – Do you want to update or continue ?');
        }
        else {
            $("#LblConfirmMsg").text('Are you sure to save ?');
        }

        $("#DvConfirm").dialog({
            title: "Warning !",
            width: 260,
            height: 140,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Continue": function () {
                    $('#DvConfirm').dialog("close");
                    $("#BTnFinalSave").hide();
                    SaveRecord();
                },
                "Cancel": function () {
                    $('#DvConfirm').dialog("close");
                    return false;
                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });

    $("#BtnModify").click(function () {
        $("#BTnFinalSave").hide();
        $('#BtnLibility').hide();
        $('#HReqMerge').val(0);
        $("#lblMode").text("Add Mode");
        OpenEditDialog();
    });

    $("#TxtSearchReqEdit").keypress(function (e) {
        if (e.which == 13) {
            BindOpenGrid();
        }
    });

    $("#BtnSearch").click(function () {
        BindOpenGrid();
    });

    $("#BtnAddMode").click(function () {
        var url = window.location.href;
        window.open(url, "_self");
        // location.reload();
        $("#lblMode").text("Add Mode");
    });

    $("#BtnShow").click(function () {
        //$("#BtnExecute2").hide();
        //$("#BtnChangeFilter2").hide();

        // $("#SpnFIlter").show();

        //  $("#BtnPrint").show();    
        $('#DDLPOFrom').prop('disabled', false);
        $('#DDLDelAt').prop('disabled', false);

        $("#ChkEditReq").prop('disabled', true);
        $("#TxtReq_No").prop('disabled', true);
        $("#TxtReqDate").prop('disabled', true);

        $("#BtnAddMode").show();

        $("#cb1").attr('disabled', 'disabled');
        $("#cb2").attr('disabled', false);
        $("#cb1").prop('checked', false);
        $("#cb2").prop('checked', true);
        $("#FilterArea").hide();

        $("#HMode").val(1);
        $("#TblEditPanel").hide();
        $("#TblGridArea").show();

        //   $(".TRFilter").hide();
        //   $("#SpnFIlter2").hide();    
        //  $("#TblGridHeaderArea").show();
        $("#lblMode").text("Edit Mode");
        $("#DVOpenDialog").dialog('close');
        var MatType = $("#HMatType").val();

        var idDetails = jQuery("#TblReqOpen").getDataIDs();

        for (var j = 0; j < idDetails.length; j++) {
            var ids = idDetails[j];
            var Checked = $("#ChkSelect-" + ids).is(':checked');

            if (Checked) {
                var Req_no = $('#TblReqOpen').jqGrid('getCell', ids, 'Req_no');
                var Req_date = $('#TblReqOpen').jqGrid('getCell', ids, 'Req_date').replace(' ', '-').replace(' ', '-');
                var Key_Number = $('#TblReqOpen').jqGrid('getCell', ids, 'Key_Number');
                var Status = $('#TblReqOpen').jqGrid('getCell', ids, 'Status');
                var ReOrder_Remarks = $('#TblReqOpen').jqGrid('getCell', ids, 'ReOrder_Remarks');
                var preparedby = $('#TblReqOpen').jqGrid('getCell', ids, 'preparedby');
                var Specific_Vendor = $('#TblReqOpen').jqGrid('getCell', ids, 'Specific_Vendor');
                var Import = $('#TblReqOpen').jqGrid('getCell', ids, 'Import');
                var Process = $('#TblReqOpen').jqGrid('getCell', ids, 'Process');
                var BlockEdit = $('#TblReqOpen').jqGrid('getCell', ids, 'BlockEdit');

                //if (BlockEdit == 1) {
                //    alert("Store Copy Already printed requisition Can't edit ");
                //    $("#BTnFinalSave").hide();
                //    return;
                //}

                $('#DDLFabricType').val(Process).find('option:selected');

                $('#DDLSupplierName').val(Specific_Vendor).find('option:selected');
                $('#DDLauthorizeBy').val(preparedby).find('option:selected');
                $('#DDLPurchaseType').val(Import).find('option:selected');

                $('#BtnPOTag').hide();
                if (Import == 1) {
                    $("#TxtReq_No").val(Req_no);
                    BindTagPO();
                    $('#TDSupplier').show();
                    if (MatType == "A")
                        $('#BtnPOTag').show();
                }
                else {
                    $('#TDSupplier').hide();
                }

                $("#HSelAllKey_Number").val(Key_Number);
                if (Status == 'Reorder')
                    $('#DDLStatus').val(1).find('option:selected');
                else
                    $('#DDLStatus').val(0).find('option:selected');

                // BindPOCoordinator(
                BindMasterPO();


                $("#TxtReq_No").val(Req_no);
                $("#TxtReqDate").val(Req_date);
                $("#txtReorderRemarks").val(ReOrder_Remarks);
                BindGridCount = 0;

                BinEditDetailGrid();
                BinEditMainGrid();

                $("#BTnFinalSave").show();
                $("#BtnLibility").show();



                break;
            }
        }


    });
    $("#DDLStatus").change(function () {
        if ($(this).find('option:selected').val() == '1')
            OpenReorderRemarks();

        if (ReorderReset == 1 && $(this).find('option:selected').val() == '0') {

            $("#LblConfirmMsg").text('Are you want to Reset ?');

            $("#DvConfirm").dialog({
                title: "Warning !",
                width: 260,
                height: 140,
                resizable: false,
                modal: true,
                autoOpen: true,
                buttons: {
                    "Confirm": function () {
                        $('#DvConfirm').dialog("close");

                        BindGridDetail();
                        BindGrid();
                        BindMasterPO();
                        BindRepeatStyle();
                        ReorderReset = 0;
                    },
                    "Cancel": function () {
                        $("#DDLStatus").val('1').find('option:selected');

                        $('#DvConfirm').dialog("close");
                        return false;
                    }
                }, position: ['center', 'center']

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


        }
    });
    $("#ddl_ApprovRemark").change(function () {
        if ($(this).find('option:selected').text() == 'DEBIT') {
            $("#TrDebitPart").show();
            //  BindDebitParty();
        }
        else {
            $("#TrDebitPart").hide();
            $("#DDLDebitPary").val(0).find('option:selected');
        }
    });
    $('#TxtTowardsCPL').bind('keyup change', function () {
        var MatType = $("#HMatType").val();

        var selectedRowId = $("#DVExtraPer").data('CurrRowId');
        var totalRequired = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Require_Qty');
        var CalCplPer = 0;
        CalCplPer = ((totalRequired * parseFloat($(this).val())) / 100).toFixed(2);

        if (isNaN(CalCplPer))
            CalCplPer = 0;
        if (MatType == "F") {
            $('#LblTowardsCPLCal').text(parseFloat(CalCplPer).toFixed(3));
        }
        else {
            $('#LblTowardsCPLCal').text(parseFloat(CalCplPer).toFixed(0));
        }

        CalTotalExtra();

    });
    $('#TxtExtraCutting').bind('keyup change', function () {
        var MatType = $("#HMatType").val();
        var selectedRowId = $("#DVExtraPer").data('CurrRowId');
        var totalRequired = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Require_Qty');

        var CalExtraCut = ((totalRequired * parseFloat($(this).val())) / 100).toFixed(2);

        if (isNaN(CalExtraCut))
            CalExtraCut = 0;

        if (MatType == "F") {
            $('#LblExtraCut').text(parseFloat(CalExtraCut).toFixed(3));
        }
        else {
            $('#LblExtraCut').text(parseFloat(CalExtraCut).toFixed(0));
        }

        CalTotalExtra();

        // var Totextra1 = parseFloat($('#LblTowardsFabLayer').text()) + parseFloat($('#LblTowardsCPLCal').text()) + parseFloat($('#LblExtraCut').text());

        // $('#LblTotCalExtra').text(parseFloat(Totextra1.toFixed(2)));
    });
    $('#TxtTowardsFabLayer').bind('keyup change', function () {
        var MatType = $("#HMatType").val();

        if (parseFloat($(this).val()) > 2) {
            alert("Layer wastage can not be more than 2%");
            $('#LblTowardsFabLayer').text(0);
            $(this).val(0);
            return;
        }
        var selectedRowId = $("#DVExtraPer").data('CurrRowId');
        var totalRequired = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Require_Qty');

        var CalfabLayerlPer = ((totalRequired * parseFloat($(this).val())) / 100).toFixed(2);

        if (isNaN(CalfabLayerlPer))
            CalfabLayerlPer = 0;
        if (MatType == "F") {
            $('#LblTowardsFabLayer').text(parseFloat(CalfabLayerlPer).toFixed(3));
        }
        else {
            $('#LblTowardsFabLayer').text(parseFloat(CalfabLayerlPer).toFixed(0));
        }
        CalTotalExtra();

        //  var Totextra1 = parseFloat($('#LblTowardsFabLayer').text()) + parseFloat($('#LblTowardsCPLCal').text()) + parseFloat($('#LblExtraCut').text());

        //  $('#LblTotCalExtra').text(parseFloat(Totextra1.toFixed(2)));

    });
    $("#BtnExtraSave").click(function () {
        //var Mode = $("#HMode").val();
        //if (Mode == 0)
        //    AddExtraPerDetails();
        //else if (Mode == 1)

        var CurrRow = $("#DVExtraPer").data('CurrRowId');

        if (AddActualExtraPerDetails() == false)
            return;

        var idDetails = jQuery("#TblRequisition").getDataIDs();

        if (idDetails.length > 2) {
            if (CurrRow == 1) {

                $("#LblConfirmMsg").text('You want to  Replicate extra detail in to all Item ?');
                $("#DvConfirm").dialog({
                    title: "Suggestion !",
                    width: 360,
                    height: 140,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    buttons: {
                        "Confirm": function () {
                            $('#DvConfirm').dialog("close");
                            ReplicateExtraDetail();

                        },
                        "Cancel": function () {
                            $('#DvConfirm').dialog("close");
                            return false;
                        }
                    }, position: ['center', 'center']

                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

            }
        }

        ReorderReset = 1;
    });
    $("#DDLFabricType").change(function () {
        GenerateReqNo();
        $('#cbAll_Style').prop('checked', false);
        CheckStyle(1);

        BindGridDetail();
        BindGrid();

    });
    $("#DDLPurchaseType").change(function () {

        var MatType = $("#HMatType").val();
        $("#BtnPOTag").hide();
        if ($(this).find('option:selected').val() == 1) {
            $('#TDSupplier').show();
            if (MatType == "A") {
                $("#BtnPOTag").show();
            }
        }
        else {
            $('#TDSupplier').hide();
        }
        BindPOCoordinator(0);
        GenerateReqNo();

    });
    BindDebitParty();
    $("#CollapseExpad1").click(function () {
        var Mode = $("#HMode").val();
        if (Mode == 0) {
            if ($("#cb1").prop('checked') == true) {
                $("#FilterArea").slideUp();
            }
            else
                $("#FilterArea").slideDown();
        }
    });
    $("#CollapseExpad2").click(function () {

        if ($("#cb2").prop('checked') == true) {
            $("#TblGridArea").slideUp();
            $("#TblEditPanel").slideUp();
        }
        else {
            $("#TblGridArea").slideDown();
            $("#TblEditPanel").slideUp();

        }
    });
    $('#TxtMasterPODate').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");
    $("#BtnMasterPO").click(function () {
        $("#DVBuyerMasterPO").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            width: 325,
            height: 150,
            position: ['center', 'center'],
            title: 'Buyer Master PO',
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });
    $("#BtnReqRemarks").click(function () {
        var Mode = $("#HMode").val();
        var MatType = $("#HMatType").val();
        var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();

        var elem = document.getElementById("DvImportRemark");

        if (Mode == 0 && MatType == 'A' && PurchaseType == 1 && $('#TxtRemark').val() == '') {
            $('#TxtRemark').val(elem.textContent);
        }

        $("#DvRequisitionRemark").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            width: 590,
            height: 370,
            position: ['center', 'center'],
            title: 'Requisition Remark',
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });

    $("#BtnPOTag").click(function () {

        // BindTagPO();

        $("#DvTagPO").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            width: 420,
            height: 370,
            position: ['center', 'center'],
            title: 'PO List',
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });

    $("#BtnMasterBuyerOk").click(function () {
        $("#DVBuyerMasterPO").dialog('close');
    });
    $("#BtnPrint").click(function () {
        BindPrintBuyer();
        OpenPrintCriteria();

    });
    $("#BtnPrintReport").click(function () {
        // var Key_Number = $("#DvPrintKey_Number").jqxComboBox('val');
        var Key_Number = '';
        try {
            Key_Number = GetMultipleValue('DvPrintKey_Number');
        }
        catch (err) {
        }

        if (Key_Number != "") {
            PrintStyleWisePrinting();
            return;
        }

        var FReqNo = $("#TxtPrintReqNo").val();
        var SReqNo = $("#TxtTOPrintReqNo").val();

        var FromLeftReqNo = FReqNo.substring(0, 5);
        var FromRightReqNo = FReqNo.substring(5, FReqNo.length);

        var ToLeftReqNo = SReqNo.substring(0, 5);
        var ToReqNo = SReqNo.substring(5, SReqNo.length);

        var AllReqNo = "", AllLockedReq = "";
        var check = 1;
        for (var i = FromRightReqNo; i <= ToReqNo; i++) {

            var FinishedreqNo = FromLeftReqNo + "0".repeat(5 - i.toString().length) + i;

            if (ToReqNo == FromRightReqNo)
                check = 0;

            if (CheckRequisitionLock(FinishedreqNo, check) == true) {
                AllReqNo += FinishedreqNo + ',';
            }
            else {
                AllLockedReq += FinishedreqNo + ',';

            }
        }

        AllReqNo = AllReqNo.slice(0, -1);
        AllLockedReq = AllLockedReq.slice(0, -1);

        if (AllReqNo != "") {
            var words = AllReqNo.split(",");

            if (AllLockedReq != '') {
                alert('Req Nos ( ' + AllLockedReq + ' )  Locked ! Please check !');
                PrintReport(AllReqNo);
            }
            else {
                PrintReport(AllReqNo);
            }
        }
        else if (AllLockedReq != '' && check == 1) {
            alert('Req Nos ( ' + AllLockedReq + ' )  Locked. Please check !');
        }

    });
    $("#BtnAddRowContent").click(function () {
        var mydata = GetContentData(1);

        jQuery("#TblFabricContent").jqGrid("clearGridData");
        var Reccount = 0;

        for (var i = 0; i < mydata.length; i++) {
            Reccount += 1;
            jQuery("#TblFabricContent").jqGrid('addRowData', Reccount, mydata[i]);
        }

        BindContentFabric();

        setTimeout(function () {
            var idDetails = jQuery("#TblFabricContent").getDataIDs();

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var FabricId = $('#TblFabricContent').jqGrid('getCell', CurrRow, 'FabricId');
                $('#DDLFabricContent-' + CurrRow).val(FabricId).find('option:selected');
            }

        }, 200);

    });
    $("#BtnFabricContent").click(function () {
        ContentBind = 0;
        var Mode = $("#HMode").val();

        if (FabricPurchaseType == 1)
            $("#BtnAddRowContent").hide();
        else
            $("#BtnAddRowContent").show();

        var idDetails = jQuery("#TblFabricContent").getDataIDs();
        if (idDetails.length <= 0) {
            BindFabricContent();
            idDetails = jQuery("#TblFabricContent").getDataIDs();
        }
        if (Mode == "0") {
            var CurrRow = idDetails[0];
            var Repeat_Style = $('#TblFabricContent').jqGrid('getCell', CurrRow, 'Repeat_Style');

            if (idDetails.length <= 0 || Repeat_Style != "") {
                $("#lblRepeatStyle").show();
                $("#DvRepatStyle").show();
            }
            else {
                $("#lblRepeatStyle").hide();
                $("#DvRepatStyle").hide();
            }
        }
        $("#DvContentFabric").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            width: 725,
            height: 370,
            position: ['center', 'center'],
            title: 'Fabric Content In Import License',
            beforeClose: function () {
                var idDetails = jQuery("#TblFabricContent").getDataIDs();

                var j = 0;
                var TotalContentPer = 0;
                for (j = 0; j < idDetails.length; j++) {
                    var CurrRow = idDetails[j];
                    TotalContentPer += parseFloat($('#TxtContentPer-' + CurrRow).val());

                    var Fab_Desc = $('#TxtFab_Desc-' + CurrRow).val();
                    if (Fab_Desc == "") {
                        alert('Please Enter Fabric Description');
                        return false;
                    }
                    var GSM = $('#TxtGSM-' + CurrRow).val();
                    if (GSM == "") {
                        alert('Please Enter GSM');
                        return false;
                    }
                }
                if (TotalContentPer == 0)
                    return true;

                if (TotalContentPer < 100) {
                    alert('Can`t enter less than 100 ! ( ' + TotalContentPer + ' )');
                    return false;
                }
                else if (TotalContentPer < 100) {
                    alert('Can`t enter more than 100 ! ( ' + TotalContentPer + ' )');
                    return false;
                }

            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });
    $("#Btnclose").click(function () {
        $("#DvContentFabric").dialog('close');
    });
    $("#BtnPI").click(function () {
        var idDetails = jQuery("#TblRequisition").getDataIDs();
        var FABRIC = '';
        var Key_Number = '';
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            if (Key_Number.indexOf($('#TblRequisition').jqGrid('getCell', CurrRow, 'Key_Number')) <= -1)
                Key_Number += $('#TblRequisition').jqGrid('getCell', CurrRow, 'Key_Number') + ',';

            if (FABRIC == '')
                FABRIC = $('#TblRequisition').jqGrid('getCell', CurrRow, 'FABRIC');

        }

        if (FABRIC != '')
            window.open("/ExportOrder/Entry/BOM/Fabric/Default/ShowPI.ashx?Key_Number=" + Key_Number);

    });
    $('#TxtPrintReqNo').keyup(function () {
        $('#TxtTOPrintReqNo').val($(this).val());
        if ($(this).val().trim() == '') {
            $('#BtnPrintReport').attr('disabled', 'true');
            $('#BtnPrintReport').removeClass('btnNew');
            $('#BtnPrintReport').addClass('DisableBtn');
        }
        else {
            $('#BtnPrintReport').removeClass('DisableBtn');
            $('#BtnPrintReport').removeAttr('disabled');
            $('#BtnPrintReport').addClass('btnNew');
        }
    });
    $(".ui-jqgrid").find('input[type="text"]').live("contextmenu paste", function (e) {
        e.preventDefault();
    });
    $('#DDlMasterPO').change(function () {
        $('#TxtMasterPO').val($(this).find('option:selected').text());
    });
    $('#TxtReq_No').keyup(function () {
        var NewReqNo = $(this).val();
        var LeftReq = NewReqNo.split('-');
        var OldLeft = $('#LblReqno').text();
        if (LeftReq[0] != OldLeft)
            $(this).val(OldLeft + '-' + LeftReq[1]);

        if ($.isNumeric(LeftReq[1]) == false || LeftReq[1].length > 5) {
            alert('Please Check Requisition No . it is not in correct format !');
            GenerateReqNo();
            return;
        }
    });
    $('#TxtReq_No').blur(function () {
        var NewReqNo = $(this).val();
        var LeftReq = NewReqNo.split('-');
        var OldLeft = $('#LblReqno').text();
        if (LeftReq[1].length < 5) {
            alert('Please Check Requisition No . it is not in correct format !');
            GenerateReqNo();
            return;
        }

        CheckManualRequisition();
    });
    $('#TxtReqDate').change(function () {
        CheckManualRequisition();
        GenerateReqNo();
    });
    $('#ChkEditReq').change(function () {

        if ($(this).prop('checked')) {
            $('#TxtReq_No').prop('disabled', false);
            $('#TxtReqDate').prop('disabled', false);
        }
        else {
            $('#TxtReq_No').prop('disabled', true);
            $('#TxtReqDate').prop('disabled', true);
            $('#TxtReqDate').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");
            GenerateReqNo();
            $("#HReqMerge").val(0);
            $("#lblMode").text("Add Mode");
        }
    });
    $('#BTnFull').click(function () {
        ClickExpand();

        var curSrc = $(this).attr('src');
        if (curSrc === '/images/Maximize.png') {
            $('#TblRequisition').jqGrid('setGridHeight', 300);
            $(this).attr('src', '/images/Minimize.png');
            $(window).scrollTop(200);
        }
        else {
            $('#TblRequisition').jqGrid('setGridHeight', 210);
            $(this).attr('src', '/images/Maximize.png');
            $(window).scrollTop(0);
        }
    });
    $('#DDLPOFrom').change(function () {
        BindPOCoordinator(0);
    });

    $('#DvPrintBuyer').on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindPrintStyle();
            }
        }
    });
    $('#DvPrintStyle').on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindPrintKeynumber();
            }
        }
    });
    $('#DvPrintBuyer').jqxComboBox({ source: null, placeHolder: 'Buyer', width: 130 });
    $('#DvPrintStyle').jqxComboBox({ source: null, placeHolder: 'Style', width: 130 });
    $('#DvPrintKey_Number').jqxComboBox({ source: null, placeHolder: 'Key Number', width: 130 });
    $(function () {
        var sPositions = localStorage.positions || "{}",
            positions = JSON.parse(sPositions);
        $.each(positions, function (id, pos) {
            $("#" + id).css(pos)
        })
        $("[id=TblEditPanel]").draggable({
            containment: "#containment-wrapper",
            scroll: false,
            stop: function (event, ui) {
                positions[this.id] = ui.position
                localStorage.positions = JSON.stringify(positions)
            }
        });
    });
    $('#ChkStyleWisePrint').change(function () {
        if ($(this).prop('checked')) {
            $('#TblStyleWise').css('display', 'block');
            $("#DvReportDialog").animate({ height: '200px' }, 500);

        }
        else {
            $('#TblStyleWise').css('display', 'none');
            $("#DvReportDialog").animate({ height: '180px' }, 500);
        }
    });
    $("#TxtSearchReqStyle").keypress(function (e) {
        if (e.keyCode == 13)
            BindOpenGrid();
    });
    $('#BtnLibility').click(function () {
        BinLiabilityGrid();
        $("#DvLibility").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            width: 1100,
            height: 450,
            position: ['center', 'center'],
            title: 'Requisition Liability updation...',
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });
    $('#BtnSaveLiability').click(function () {
        var idDetails = jQuery("#TblReqLiability").getDataIDs();
        var j = 0;
        var _CheckRecord = 0;
        for (j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];

            var LibType = $('#DDLLibType-' + CurrRow).find('option:selected').val();
            var Lib_Qty = $('#TxtLib_Qty-' + CurrRow).val();
            var Lib_date = $('#TxtLib_date-' + CurrRow).val();
            var LibMerchant = $('#DDLLibMerchant-' + CurrRow).find('option:selected').val();
            var Lib_Reason = $('#txtLib_Reason-' + CurrRow).val();

            if ($('#TblReqLiability').jqGrid('getCell', CurrRow, 'FABRIC') != '') {
                if (Lib_Qty > 0) {
                    _CheckRecord += 1;

                    if (Lib_date == "") {
                        alert('Please select Liability Date !');
                        return;
                    }
                    if (LibType == "") {
                        alert('Please select Liability Type !');
                        return;
                    }
                    if (LibType == "MERCHANT") {

                        if (LibMerchant == "0") {
                            alert('Please select Liability Merchant !');
                            return;
                        }
                    }
                    if (Lib_Reason == "") {
                        alert('Enter Liability Reason !');
                        return;
                    }
                }
            }
        }
        //if (_CheckRecord == 0) {
        //    alert('No record To save ! Please enter Liability Qty');
        //    return;
        //}

        $(this).hide();
        SaveLiability();
    });

    var check = 0;
    $("#TblEditPanel").dblclick(function () {
        if (check == 0) {
            // $(this).offset({ top: 200, left: -500 });
            $(this).css({ top: 250, left: -700, position: 'absolute' });
            check = 1;
        }
        else {
            $(this).css({ top: 507, left: 143, position: 'absolute' });
            check = 0;
        }
    });

    $('input[type=radio][name=Stock]').change(function () {
        var CurrRowNo = $("#DvRowWiseLibility").data('LibCurrRow');
        BindLiabilityDetail(this.value, CurrRowNo);
    });

    $('#DvLiabilityFlash').click(function () {
        $('#DvLiabilityFlash').hide('slide', { direction: 'right' }, 1000);

    });

    $('#ALibQty').click(function () {
        var CurrRow = $('#DvLiabilityFlash').data('FlashCurrRow');
        OpenLiability(CurrRow, 0);
    });

    $('#AStoreQty').click(function () {
        var CurrRow = $('#DvLiabilityFlash').data('FlashCurrRow');
        OpenLiability(CurrRow, 1);
    });

    $('#ASReusableQty').click(function () {
        var CurrRow = $('#DvLiabilityFlash').data('FlashCurrRow');
        OpenLiability(CurrRow, 2);
    });

    $('#DvRepatStyle').on('select', function (event) {
        var Mode = $("#HMode").val();
        if (Mode == "0") {
            if (event.args) {
                var item = event.args.item;
                if (item) {
                    BindFabricContent();
                }
            }
        }
    });
});

function CalTotalExtra() {
    var SampleQty = parseFloat(($('#TxtSampleQty').val() == '' ? '0' : $('#TxtSampleQty').val()));
    var FabricLayer = parseFloat($('#LblTowardsFabLayer').text());
    var CPLLayer = parseFloat($('#LblTowardsCPLCal').text());
    var ExtraCut = parseFloat($('#LblExtraCut').text());

    var Total = FabricLayer + CPLLayer + ExtraCut + SampleQty;

    $('#LblTotCalExtra').text(parseFloat(Total.toFixed(2)));

    ///////////////*******

    var CPLPer = ($('#TxtTowardsCPL').val() == '' ? '0' : $('#TxtTowardsCPL').val());
    var FabLayer = ($('#TxtTowardsFabLayer').val() == '' ? '0' : $('#TxtTowardsFabLayer').val());
    var ExtraCutting = ($('#TxtExtraCutting').val() == '' ? '0' : $('#TxtExtraCutting').val());

    var TotalExtra = parseFloat(CPLPer) + parseFloat(FabLayer) + parseFloat(ExtraCutting);

    //    $("#TxtExtraper-" + selectedRowId).val(TotalExtra);

    var CurrRow = $("#DVExtraPer").data('CurrRowId');

    var Require_Qty = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_Qty');

    var Alreadymade = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade');

    var CurrRowRound_Factor = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Round_Factor'));
    var CPL_PER = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'CPL_PER'));

    var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQty'));
    var ExtraPerchk = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraPerchk'));

    //New change Sample Qty also add here  in both
    var WithExtraBalQty = (parseFloat(Require_Qty) + ((parseFloat(Require_Qty) * TotalExtra) / 100) + parseFloat(SampleQty)) - parseFloat(Alreadymade);
    var TotalRequiredQty = (parseFloat(Require_Qty) + ((parseFloat(Require_Qty) * TotalExtra) / 100) + parseFloat(SampleQty)) - parseFloat(Alreadymade);


    var CurrRowRound_FactorMod = (CurrRowRound_Factor != 0 ? (CurrRowRound_Factor - (TotalRequiredQty % CurrRowRound_Factor)) : 0);
    TotalRequiredQty = TotalRequiredQty + CurrRowRound_FactorMod;

    var CurrRowRound_FactorExtraMod = (CurrRowRound_Factor != 0 ? (CurrRowRound_Factor - (WithExtraBalQty % CurrRowRound_Factor)) : 0);
    WithExtraBalQty = WithExtraBalQty + CurrRowRound_FactorExtraMod;

    $("#lbltotReq").text(TotalRequiredQty.toFixed(3));
    $("#lblReqBal").text(WithExtraBalQty.toFixed(3));


    $('#TblRequisition').jqGrid('setCell', CurrRow, 'Require_QtyWithExtra', TotalRequiredQty.toFixed(3));
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'BalQtyWithExtra', WithExtraBalQty.toFixed(3));

    if (parseFloat(CPLPer) > parseFloat(CPL_PER) || parseFloat(ExtraCutting) > parseFloat(ExtraPerchk)) {
        $("#TblRemarks").show();
    }
    else {
        $("#TblRemarks").hide();
        $('#ddl_ApprovRemark').val(' ').find('option:selected');
        $('#TxtRemarks').val('');
        $('#txtappoxrate').val('0');
    }
}

function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, PurchaseType
    , UserId, MatType, compname, CompanyUnit, PrintRight, SaveRight, ActualDate) {

    $('#HActualPODate').val(ActualDate);
    $("#HMatType").val(MatType);
    $("#HMode").val(0);
    $("#HCompanyName").val(compname);
    $("#HCompanyUnit").val(CompanyUnit);

    if (PrintRight == 1) {
        $('#BTnFinalSave').hide();
        $('#BtnModify').hide();
        $('#BtnAddMode').hide();
        $('#BtnPrint').show();
    }
    else {
        $('#BtnPrint').hide();
    }

    if (SaveRight == 1) {
        $('#BTnFinalSave').show();
        $('#BtnModify').show();
        $('#BtnAddMode').show();
    }
    else {
        $('#BTnFinalSave').hide();
        $('#BtnModify').hide();
        $('#BtnAddMode').hide();
    }

    if (MatType == 'F') {
        $("#LblMainheader").text('Fabric Requisition');
        $("#txt_Item").attr('placeholder', 'SEARCH BY FABRIC');
        $("#txt_QualitySize").attr('placeholder', 'SEARCH BY QUALITY');
        $("#txt_PrintType").attr('placeholder', 'SEARCH BY PRINT');
        $("#LblItemDetail").text('Fabric Detail ');
        $("#LblItemHead").text('Fabric/UOM ');
        $("#LblPrintTypeHead").text('Print');
        $("#LblQualitySizeHead").text('Quality/ Cuttable Width/GreyW. ');
        $("#LblFabricTypeHead").text('Fabric Type');
        $("#LblFabricTypeName").text('Fabric Type');
        $("#tblExpand").show();
        LblFabricType

    }
    else if (MatType == 'A') {
        $("#LblMainheader").text('Accessory Requisition');
        $("#txt_Item").attr('placeholder', 'SEARCH BY ACCESSORY');
        $("#txt_QualitySize").attr('placeholder', 'SEARCH BY SIZE');
        $("#txt_PrintType").attr('placeholder', 'SEARCH BY TYPE');
        $("#LblItemDetail").text('Accessory Detail ');
        $("#LblItemHead").text('Accessory/UOM ');
        $("#LblPrintTypeHead").text('Type');
        $("#LblQualitySizeHead").text('Size');
        $("#LblFabricTypeHead").text('Accessory Type');
        $("#LblFabricTypeName").text('Accessory Type');
        $("#tblExpand").hide();

    }

    // $("#HPurchaseType").val(PurchaseType);
    $("#HCompcode").val(LoginCompCode);
    $("#HCompName").val(LoginCompname);
    $("#HUserName").val(LoginUserName);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HSoftUser").val(SoftUserName);
    $("#HUserId").val(UserId);

    if (LoginCompCode == '' || LoginUserName == '') {
        alert("Session Expired.Please Re-Login ...");
        return;
    }

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $('#TxtReqDate').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShowDay: function (date) {
            var day = date.getDay();
            return [day != 0, ''];
        }

    }).datepicker("setDate", "0");

    $('#TxtReqDate').val(ActualDate);
    BindBuyer();

    //BindEditFabric();
    //BindEditPrint();
    //BindEditColour();

    GenerateReqNo();
    BindPOCoordinator(0);

    BindSupplier();
    BindPOFrom();
    BindAuthorizedBy(0);

    BindApprovRemark();
}

function ConfirmDialog(message, ReqDate) {

    $('<div></div>').appendTo('body')
        .html('<div> ' + message + '?</div>')
        .dialog({
            modal: true,
            title: 'Confirmation',
            zIndex: 10000,
            autoOpen: true,
            width: '300',
            resizable: false,
            buttons: {
                Yes: function () {
                    // $(obj).removeAttr('onclick');                                
                    // $(obj).parents('.Parent').remove();

                    // $('body').append('<h1>Confirm Dialog Result: <i>Yes</i></h1>');
                    $("#HReqMerge").val(1);
                    $('#TxtReqDate').val(ReqDate);
                    $('#TxtReqDate').attr("disabled", "disabled");
                    $("#lblMode").text("Merge Mode");
                    $(this).dialog("close");
                },
                No: function () {
                    // $('body').append('<h1>Confirm Dialog Result: <i>No</i></h1>');
                    $("#HReqMerge").val(0);
                    $("#lblMode").text("Add Mode");
                    $('#TxtReqDate').removeAttr("disabled");
                    $(this).dialog("close");
                }
            },
            close: function (event, ui) {
                $(this).remove();
            }
        });
};

function GenerateReqNo() {
    var CompCode = $("#HCompcode").val();
    var SelProcess = $("#DDLFabricType").find('option:selected').text();
    var SelPurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var MatType = $("#HMatType").val();
    var Req_date = $('#TxtReqDate').val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/GenerateReqNo",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(CompCode), PurchaseType: JSON.stringify(SelPurchaseType), process: JSON.stringify(SelProcess), MatType: JSON.stringify(MatType), Req_date: JSON.stringify(Req_date) },
            dataType: "json",
            success: function (response) {
                var ReqNO = response.d;
                $('#TxtReq_No').val(ReqNO);
                var LeftReqNO = ReqNO.split('-');
                $('#LblReqno').text(LeftReqNO[0]);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBuyer() {
    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Buyer").val();
    var MatType = $("#HMatType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBuyer",
            contentType: "application/json; charset=utf-8",
            data: { Filtertext: JSON.stringify(Filtertext), Compcode: JSON.stringify(Compcode), MatType: JSON.stringify(MatType) },
            dataType: "json",
            success: function (response) {
                var Count = 1;
                $('#DVBuyer').empty();
                $.each(response.d, function () {
                    $('#DVBuyer').append(("<label><input type='radio'  id='ChkBuyer-" + Count + "' class='CBuyer' name='Buyer' value=" + this.DataId + " onchange='CheckBuyer(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                    $('#DVBuyer').append('<br/>');
                    Count += 1;
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindStyle() {
    $("#txt_Style").val('');
    $("#cbAll_Style").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Style").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var MatType = $("#HMatType").val();

    var data = {
        Filtertext: Filtertext, BuyerId: BuyerId, MatType: MatType, Compcode: Compcode
    };

    var json_data = JSON.stringify(data);

    $.ajax({
        type: "POST",
        url: URL + "/BindStyle",
        data: json_data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var Count = 1;
            $('#DVStyle').empty();
            $.each(response.d, function () {
                $('#DVStyle').append(("<label><input type='checkbox'  id='ChkStyle-" + Count + "' class='CStyle' name='Style' value=" + this.DataId + " onchange='CheckStyle(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                $('#DVStyle').append('<br/>');
                Count += 1;
            });

        },
        error: function () {
            alert("Failed to load Item");
        }
    });

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindStyle",
    //    contentType: "application/json; charset=utf-8",
    //    data: { Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode) },
    //    dataType: "json",
    //    success: function (response) {
    //        var Count = 1;
    //        $('#DVStyle').empty();
    //        $.each(response.d, function () {
    //            $('#DVStyle').append(("<label><input type='checkbox'  id='ChkStyle-" + Count + "' class='CStyle' name='Style' value=" + this.DataId + " onchange='CheckStyle(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
    //            $('#DVStyle').append('<br/>');
    //            Count += 1;
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindKeynumber() {
    $("#txt_KeyNumber").val('');
    $("#cbAll_KeyNumber").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Style").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var MatType = $("#HMatType").val();

    var data = {
        Filtertext: Filtertext, BuyerId: BuyerId, StyleIds: StyleIds
        , MatType: MatType, Compcode: Compcode
    };

    var json_data = JSON.stringify(data);

    $.ajax({
        type: "POST",
        url: URL + "/BindKeyNumber",
        data: json_data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var Count = 1;
            $('#DVKeyNumber').empty();
            $.each(response.d, function () {
                $('#DVKeyNumber').append(("<label><input type='checkbox'  id='ChkKeyNumber-" + Count + "' class='CKeyNumber' name='KeyNumber' value=" + this.DataId + " onchange='CheckKeyNumber(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                $('#DVKeyNumber').append('<br/>');
                Count += 1;
            });

        },
        error: function () {
            alert("Failed to load Item");
        }
    });


    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindKeyNumber",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
    //        , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
    //    },
    //    dataType: "json",
    //    success: function (response) {
    //        var Count = 1;
    //        $('#DVKeyNumber').empty();
    //        $.each(response.d, function () {
    //            $('#DVKeyNumber').append(("<label><input type='checkbox'  id='ChkKeyNumber-" + Count + "' class='CKeyNumber' name='KeyNumber' value=" + this.DataId + " onchange='CheckKeyNumber(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
    //            $('#DVKeyNumber').append('<br/>');
    //            Count += 1;
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindProcess() {
    $("#txt_Process").val('');
    $("#cbAll_Process").prop('checked', false);
    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Style").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var MatType = $("#HMatType").val();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindProcess",
            contentType: "application/json; charset=utf-8",
            data: {
                Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds), Key_Numbers: JSON.stringify(Key_Numbers)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode), PurchaseType: JSON.stringify(PurchaseType), FabricType: JSON.stringify(FabricType)
            },
            dataType: "json",
            success: function (response) {
                var Count = 1;
                $('#DVProcess').empty();
                $.each(response.d, function () {
                    $('#DVProcess').append(("<label><input type='checkbox'  id='ChkProcess-" + Count + "' class='CProcess' name='Process' value=" + this.DataId + " onchange='CheckProcess(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                    $('#DVProcess').append('<br/>');
                    Count += 1;
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindEdpNumber() {
    $("#txt_EDPNumber").val('');
    $("#cbAll_EDPNumber").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Style").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var MatType = $("#HMatType").val();

    var data = {
        Filtertext: Filtertext, BuyerId: BuyerId, StyleIds: StyleIds, Key_Numbers: Key_Numbers
        , MatType: MatType, Compcode: Compcode
    };

    var json_data = JSON.stringify(data);

    $.ajax({
        type: "POST",
        url: URL + "/BindEDPNumber",
        data: json_data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var Count = 1;
            $('#DVEDPNumber').empty();
            $.each(response.d, function () {
                $('#DVEDPNumber').append(("<label><input type='checkbox'  id='ChkEDPNumber-" + Count + "' class='CEDPNumber' name='EDPNumber' checked='checked'  value=" + this.DataId + " onchange='CheckEDPNumber(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                $('#DVEDPNumber').append('<br/>');
                Count += 1;
            });
            if (Count > 1) {
                $("#cbAll_EDPNumber").prop('checked', true);
                CheckEDPNumber(1);
            }

        },
        error: function () {
            alert("Failed to load Item");
        }
    });


    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindEDPNumber",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds), Key_Numbers: JSON.stringify(Key_Numbers)
    //        , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
    //    },
    //    dataType: "json",
    //    success: function (response) {
    //        var Count = 1;
    //        $('#DVEDPNumber').empty();
    //        $.each(response.d, function () {
    //            $('#DVEDPNumber').append(("<label><input type='checkbox'  id='ChkEDPNumber-" + Count + "' class='CEDPNumber' name='EDPNumber' checked='checked'  value=" + this.DataId + " onchange='CheckEDPNumber(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
    //            $('#DVEDPNumber').append('<br/>');
    //            Count += 1;
    //        });
    //        if (Count > 1) {
    //            $("#cbAll_EDPNumber").prop('checked', true);
    //            CheckEDPNumber(1);
    //        }


    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindItem() {

    $("#txt_Item").val('');
    $("#cbAll_Item").prop('checked', false);
    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Style").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_Numbers = $("#HSelAllEdp_number").val();
    var MatType = $("#HMatType").val();

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

    var data = {
        Filtertext: Filtertext, BuyerId: BuyerId, StyleIds: StyleIds
        , Key_Numbers: Key_Numbers, Edp_Numbers: Edp_Numbers, MatType: MatType
        , Compcode: Compcode, Type: 1, FabricType: FabricType, PurchaseType: PurchaseType
    };

    var json_data = JSON.stringify(data);

    $.ajax({
        type: "POST",
        url: URL + "/BindItem",
        data: json_data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var Count = 1;
            $('#DVItem').empty();
            $.each(response.d, function () {
                $('#DVItem').append(("<label><input type='checkbox'  id='ChkFabric-" + Count + "' class='CFabric' name='Fabric' value=" + this.DataId + " onchange='CheckItem(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                $('#DVItem').append('<br/>');
                Count += 1;
            });

        },
        error: function () {
            alert("Failed to load Item");
        }
    });

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindItem",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
    //        , Key_Numbers: JSON.stringify(Key_Numbers), Edp_Numbers: JSON.stringify(Edp_Numbers), MatType: JSON.stringify(MatType)
    //        , Compcode: JSON.stringify(Compcode), Type: JSON.stringify(1), FabricType: JSON.stringify(FabricType), PurchaseType: JSON.stringify(PurchaseType)
    //    },
    //    dataType: "json",
    //    success: function (response) {
    //        var Count = 1;
    //        $('#DVItem').empty();
    //        $.each(response.d, function () {
    //            $('#DVItem').append(("<label><input type='checkbox'  id='ChkFabric-" + Count + "' class='CFabric' name='Fabric' value=" + this.DataId + " onchange='CheckItem(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
    //            $('#DVItem').append('<br/>');
    //            Count += 1;
    //        });
    //    },
    //    failure: function (errMsg) {
    //        alert(errMsg);
    //    }
    //});
}
function BindPrint() {
    $("#txt_PrintType").val('');

    $("#cbAll_PrintType").prop('checked', false);
    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_PrintType").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_Numbers = $("#HSelAllEdp_number").val();
    var FabricS = $("#HSelAllFabric").val();
    var MatType = $("#HMatType").val();

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

    var data = {
        Filtertext: Filtertext, BuyerId: BuyerId, StyleIds: StyleIds
        , Key_Numbers: Key_Numbers, Edp_Numbers: Edp_Numbers, FabricS: FabricS, MatType: MatType
        , Compcode: Compcode, Type: 1, FabricType: FabricType, PurchaseType: PurchaseType
    };

    var json_data = JSON.stringify(data);

    $.ajax({
        type: "POST",
        url: URL + "/BindPrint",
        data: json_data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var Count = 1;
            $('#DVPrintType').empty();
            $.each(response.d, function () {
                $('#DVPrintType').append(("<label><input type='checkbox'  id='ChkPrint-" + Count + "' class='CPrint' name='Print' value=" + this.DataId + " onchange='CheckPrint(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                $('#DVPrintType').append('<br/>');
                Count += 1;
            });

        },
        error: function () {
            alert("Failed to load Item");
        }
    });

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindPrint",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
    //        , Key_Numbers: JSON.stringify(Key_Numbers), Edp_Numbers: JSON.stringify(Edp_Numbers), FabricS: JSON.stringify(FabricS), MatType: JSON.stringify(MatType)
    //        , Compcode: JSON.stringify(Compcode), Type: JSON.stringify(1), FabricType: JSON.stringify(FabricType), PurchaseType: JSON.stringify(PurchaseType)
    //    },
    //    dataType: "json",
    //    success: function (response) {
    //        var Count = 1;
    //        $('#DVPrintType').empty();
    //        $.each(response.d, function () {
    //            $('#DVPrintType').append(("<label><input type='checkbox'  id='ChkPrint-" + Count + "' class='CPrint' name='Print' value=" + this.DataId + " onchange='CheckPrint(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
    //            $('#DVPrintType').append('<br/>');
    //            Count += 1;
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindColour() {
    $("#txt_Colour").val('');
    $("#cbAll_Colour").prop('checked', false);

    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Colour").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_Numbers = $("#HSelAllEdp_number").val();
    var FabricS = $("#HSelAllFabric").val();
    var MatType = $("#HMatType").val();

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();


    var data = {
        Filtertext: Filtertext, BuyerId: BuyerId, StyleIds: StyleIds
        , Key_Numbers: Key_Numbers, Edp_Numbers: Edp_Numbers, FabricS: FabricS, MatType: MatType
        , Compcode: Compcode, Type: 1, FabricType: FabricType, PurchaseType: PurchaseType
    };

    var json_data = JSON.stringify(data);

    $.ajax({
        type: "POST",
        url: URL + "/BindColour",
        data: json_data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var Count = 1;
            $('#DVColour').empty();
            $.each(response.d, function () {
                $('#DVColour').append(("<label><input type='checkbox'  id='ChkColour-" + Count + "' class='CColour' name='Colour' value=" + this.DataId + " onchange='CheckColour(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                $('#DVColour').append('<br/>');
                Count += 1;
            });

        },
        error: function () {
            alert("Failed to load Item");
        }
    });


    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindColour",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
    //        , Key_Numbers: JSON.stringify(Key_Numbers), Edp_Numbers: JSON.stringify(Edp_Numbers), FabricS: JSON.stringify(FabricS), MatType: JSON.stringify(MatType)
    //        , Compcode: JSON.stringify(Compcode), Type: JSON.stringify(1), FabricType: JSON.stringify(FabricType), PurchaseType: JSON.stringify(PurchaseType)
    //    },
    //    dataType: "json",
    //    success: function (response) {
    //        var Count = 1;
    //        $('#DVColour').empty();
    //        $.each(response.d, function () {
    //            $('#DVColour').append(("<label><input type='checkbox'  id='ChkColour-" + Count + "' class='CColour' name='Colour' value=" + this.DataId + " onchange='CheckColour(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
    //            $('#DVColour').append('<br/>');
    //            Count += 1;
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindQuality() {
    $("#txt_QualitySize").val('');
    $("#cbAll_QualitySize").prop('checked', false);
    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_QualitySize").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_Numbers = $("#HSelAllEdp_number").val();
    var Fabrics = $("#HSelAllFabric").val();
    var MatType = $("#HMatType").val();

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

    var data = {
        Filtertext: Filtertext, BuyerId: BuyerId, StyleIds: StyleIds
        , Key_Numbers: Key_Numbers, Edp_Numbers: Edp_Numbers, Fabrics: Fabrics, MatType: MatType
        , Compcode: Compcode, FabricType: FabricType, PurchaseType: PurchaseType
    };

    var json_data = JSON.stringify(data);

    $.ajax({
        type: "POST",
        url: URL + "/BindQuality",
        data: json_data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var Count = 1;
            $('#DVQualitySize').empty();
            $.each(response.d, function () {
                $('#DVQualitySize').append(("<label><input type='checkbox'  id='ChkQuality-" + Count + "' class='CQuality' name='Quality' value=" + this.DataId + " onchange='CheckQuality(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
                $('#DVQualitySize').append('<br/>');
                Count += 1;
            });

        },
        error: function () {
            alert("Failed to load Item");
        }
    });


    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindQuality",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
    //        , Key_Numbers: JSON.stringify(Key_Numbers), Edp_Numbers: JSON.stringify(Edp_Numbers), Fabrics: JSON.stringify(Fabrics), MatType: JSON.stringify(MatType)
    //        , Compcode: JSON.stringify(Compcode), FabricType: JSON.stringify(FabricType), PurchaseType: JSON.stringify(PurchaseType)
    //    },
    //    dataType: "json",
    //    success: function (response) {
    //        var Count = 1;
    //        $('#DVQualitySize').empty();
    //        $.each(response.d, function () {
    //            $('#DVQualitySize').append(("<label><input type='checkbox'  id='ChkQuality-" + Count + "' class='CQuality' name='Quality' value=" + this.DataId + " onchange='CheckQuality(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"));
    //            $('#DVQualitySize').append('<br/>');
    //            Count += 1;
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindMasterPO() {
    var purchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var Buyer = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_numbers = $("#HSelAllEdp_number").val();
    var FabricIds = $("#HSelAllFabric").val();
    var PrintIds = $("#HSelAllPrint").val();
    var ColourIds = $("#HSelAllColours").val();
    var QualityIds = $("#HSelAllQuality").val();
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Mode = $("#HMode").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindMasterPO",
            contentType: "application/json; charset=utf-8",
            data: {
                StyleIds: JSON.stringify(StyleIds), Key_Numbers: JSON.stringify(Key_Numbers), Edp_numbers: JSON.stringify(Edp_numbers), FabricIds: JSON.stringify(FabricIds)
                , PrintIds: JSON.stringify(PrintIds), ColourIds: JSON.stringify(ColourIds), QualityIds: JSON.stringify(QualityIds)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode), Mode: JSON.stringify(Mode)

            },
            dataType: "json",
            success: function (response) {
                var Count = 1;
                $("#DDlMasterPO").html('');
                $('#DDlMasterPO').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (Count == 1) {
                        $("#TxtMasterPODate").val(this.DataValue);
                    }

                    $('#DDlMasterPO').append($("<option></option>").attr("value", this.DataId).text(this.DataId));
                    Count += 1;
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindAllGRn() {

    $('#TblRequisition').jqGrid('GridUnload');
    $("#TblRequisition").jqGrid({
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
        width: 1000,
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
function CheckBuyer(CheckedAll) {
    $("#cbAll_Style").prop('checked', false);
    $("#DVStyle").html('');
    $("#cbAll_KeyNumber").prop('checked', false);
    $("#DVKeyNumber").html('');
    $("#cbAll_EDPNumber").prop('checked', false);
    $("#DVEDPNumber").html('');
    $("#cbAll_Item").prop('checked', false);
    $("#DVItem").html('');
    $("#cbAll_QualitySize").prop('checked', false);
    $("#DVQualitySize").html('');
    $("#cbAll_PrintType").prop('checked', false);
    $("#DVPrintType").html('');
    $("#cbAll_Colour").prop('checked', false);
    $("#DVColour").html('');

    if (CheckedAll == 1)
        $(".CBuyer").prop('checked', $("#cbAll_Buyer").prop('checked'));

    else {
        var CheckedLen = $(".CBuyer:checked").length;

        var AllLen = $(".CBuyer").length;
        if (CheckedLen == AllLen)
            $("#cbAll_Buyer").prop('checked', true);
        else
            $("#cbAll_Buyer").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CBuyer:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllBuyer").val(NewValue);

    BindStyle();
}
function CheckStyle(CheckedAll) {

    $("#cbAll_KeyNumber").prop('checked', false);
    $("#DVKeyNumber").html('');
    $("#cbAll_EDPNumber").prop('checked', false);
    $("#DVEDPNumber").html('');
    $("#cbAll_Item").prop('checked', false);
    $("#DVItem").html('');
    $("#cbAll_QualitySize").prop('checked', false);
    $("#DVQualitySize").html('');
    $("#cbAll_PrintType").prop('checked', false);
    $("#DVPrintType").html('');
    $("#cbAll_Colour").prop('checked', false);
    $("#DVColour").html('');

    if (CheckedAll == 1)
        $(".CStyle").prop('checked', $("#cbAll_Style").prop('checked'));

    else {
        var CheckedLen = $(".CStyle:checked").length;

        var AllLen = $(".CStyle").length;
        if (CheckedLen == AllLen)
            $("#cbAll_Style").prop('checked', true);
        else
            $("#cbAll_Style").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllStyle").val(NewValue);

    BindKeynumber();
}
function CheckKeyNumber(CheckedAll) {

    $("#cbAll_EDPNumber").prop('checked', false);
    $("#DVEDPNumber").html('');
    $("#cbAll_Item").prop('checked', false);
    $("#DVItem").html('');
    $("#cbAll_QualitySize").prop('checked', false);
    $("#DVQualitySize").html('');
    $("#cbAll_PrintType").prop('checked', false);
    $("#DVPrintType").html('');
    $("#cbAll_Colour").prop('checked', false);
    $("#DVColour").html('');

    if (CheckedAll == 1)
        $(".CKeyNumber").prop('checked', $("#cbAll_KeyNumber").prop('checked'));

    else {
        var CheckedLen = $(".CKeyNumber:checked").length;

        var AllLen = $(".CKeyNumber").length;
        if (CheckedLen == AllLen)
            $("#cbAll_KeyNumber").prop('checked', true);
        else
            $("#cbAll_KeyNumber").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CKeyNumber:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllKey_Number").val(NewValue);

    BindProcess();
    BindEdpNumber();
}
function CheckEDPNumber(CheckedAll) {
    $("#cbAll_Item").prop('checked', false);
    $("#DVItem").html('');
    $("#cbAll_QualitySize").prop('checked', false);
    $("#DVQualitySize").html('');
    $("#cbAll_PrintType").prop('checked', false);
    $("#DVPrintType").html('');
    $("#cbAll_Colour").prop('checked', false);
    $("#DVColour").html('');

    if (CheckedAll == 1)
        $(".CEDPNumber").prop('checked', $("#cbAll_EDPNumber").prop('checked'));

    else {
        var CheckedLen = $(".CEDPNumber:checked").length;

        var AllLen = $(".CEDPNumber").length;
        if (CheckedLen == AllLen)
            $("#cbAll_EDPNumber").prop('checked', true);
        else
            $("#cbAll_EDPNumber").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CEDPNumber:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllEdp_number").val(NewValue);
    BindItem();

    BindColour();
    BindPrint();
}
function CheckProcess(CheckedAll) {


    $("#cbAll_Item").prop('checked', false);
    $("#DVItem").html('');
    $("#cbAll_QualitySize").prop('checked', false);
    $("#DVQualitySize").html('');
    $("#cbAll_PrintType").prop('checked', false);
    $("#DVPrintType").html('');
    $("#cbAll_Colour").prop('checked', false);
    $("#DVColour").html('');

    if (CheckedAll == 1)
        $(".CProcess").prop('checked', $("#cbAll_Process").prop('checked'));

    else {
        var CheckedLen = $(".CProcess:checked").length;

        var AllLen = $(".CProcess").length;
        if (CheckedLen == AllLen)
            $("#cbAll_Process").prop('checked', true);
        else
            $("#cbAll_Process").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CProcess:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllProcess").val(NewValue);
    BindItem();

    BindColour();
    BindPrint();
}
function CheckItem(CheckedAll) {

    $("#cbAll_QualitySize").prop('checked', false);
    $("#DVQualitySize").html('');
    $("#cbAll_PrintType").prop('checked', false);
    $("#DVPrintType").html('');
    $("#cbAll_Colour").prop('checked', false);
    $("#DVColour").html('');

    if (CheckedAll == 1)
        $(".CFabric").prop('checked', $("#cbAll_Item").prop('checked'));

    else {
        var CheckedLen = $(".CFabric:checked").length;

        var AllLen = $(".CFabric").length;
        if (CheckedLen == AllLen)
            $("#cbAll_Item").prop('checked', true);
        else
            $("#cbAll_Item").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CFabric:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllFabric").val(NewValue);

    BindQuality();
    BindColour();
    BindPrint();
}
function CheckPrint(CheckedAll) {
    if (CheckedAll == 1)
        $(".CPrint").prop('checked', $("#cbAll_PrintType").prop('checked'));

    else {
        var CheckedLen = $(".CPrint:checked").length;

        var AllLen = $(".CPrint").length;
        if (CheckedLen == AllLen)
            $("#cbAll_PrintType").prop('checked', true);
        else
            $("#cbAll_PrintType").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CPrint:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllPrint").val(NewValue);


}
function CheckColour(CheckedAll) {
    if (CheckedAll == 1)
        $(".CColour").prop('checked', $("#cbAll_Colour").prop('checked'));

    else {
        var CheckedLen = $(".CColour:checked").length;

        var AllLen = $(".CColour").length;
        if (CheckedLen == AllLen)
            $("#cbAll_Colour").prop('checked', true);
        else
            $("#cbAll_Colour").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CColour:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllColours").val(NewValue);

    BindPrint();
}
function CheckQuality(CheckedAll) {
    if (CheckedAll == 1)
        $(".CQuality").prop('checked', $("#cbAll_QualitySize").prop('checked'));

    else {
        var CheckedLen = $(".CQuality:checked").length;

        var AllLen = $(".CQuality").length;
        if (CheckedLen == AllLen)
            $("#cbAll_QualitySize").prop('checked', true);
        else
            $("#cbAll_QualitySize").prop('checked', false);
    }

    var text = "";
    var Values = "";
    $('.CQuality:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllQuality").val(NewValue);


}
function BindGrid() {

    var purchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();

    var Buyer = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_numbers = $("#HSelAllEdp_number").val();
    var FabricIds = $("#HSelAllFabric").val();
    var PrintIds = $("#HSelAllPrint").val();
    var ColourIds = $("#HSelAllColours").val();
    var QualityIds = $("#HSelAllQuality").val();
    var AllProcess = $("#HSelAllProcess").val();

    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var FabHideItem = true;
    var AccHideItem = true;
    var FabShowItem = false;
    var AccShowItem = false;

    if (MatType == 'F') {
        FabHideItem = false;
    }
    else {
        AccHideItem = true;
    }
    var ReqStatus = $("#DDLStatus").find('option:selected').text();

    $('#TblRequisition').jqGrid('GridUnload');
    $("#TblRequisition").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            purchaseType: purchaseType, Buyer: Buyer, StyleIds: StyleIds, Key_Numbers: Key_Numbers, Edp_numbers: Edp_numbers
            , FabricIds: FabricIds, PrintIds: PrintIds, ColourIds: ColourIds, QualityIds: QualityIds, MatType: MatType
            , Compcode: Compcode, Bind: 1, AllProcess: AllProcess, FabricType: FabricType, ReqStatus: ReqStatus
        },
        colNames: ['Style', 'Item', '', 'BO<br/>Size', 'BO <br/> Qty', 'Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Fin<br/>Width', 'Fabric</br>Type', 'Sample</br>Avg', 'Required<br/> Qty', 'Already Made'
            , 'Bal. Qty', 'Extra% </br><input type="checkbox" id="ChkExtraper" onclick="CheckExtraPer(event,this)" />', 'Total<br/> Bal.Qty', 'Curr.Qty</br><input type="checkbox" id="ChkCurrQty" onclick="CheckCurrQty(event,this)" />', 'RIH<br/><input type="checkbox" id="ChkRIH" onclick="CheckRIH(event,this)" />'
            , 'UV Required', 'Process'
            , 'UOM', '	Purchase</br>Type', 'Required<br/> For', 'RIHDaysType /Days', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],

        colModel: [

            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 80 },
            { name: 'ShowItem', index: 'ShowItem', align: 'Left', width: 180 },
            { name: 'Item', index: 'Item', align: 'Left', hidden: true },
            { name: 'OrderSize', index: 'OrderSize', align: 'Left', width: 40 },
            { name: 'BOQty', index: 'BOQty', align: 'right', width: 60 },
            { name: 'FABRIC', index: 'FABRIC', align: 'Left', width: 70, hidden: true },
            { name: 'Print', index: 'Print', align: 'Left', width: 70, hidden: true },
            { name: 'COLOUR', index: 'COLOUR', align: 'Left', width: 70, hidden: true },
            { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 60, hidden: true },
            { name: 'widthData', index: 'widthData', align: 'right', width: 20, hidden: FabHideItem, formatter: Txtwidth },
            { name: 'FinwidthData', index: 'Finwidth', align: 'right', width: 20, hidden: FabHideItem, formatter: TxtFinwidth },
            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 30, hidden: AccHideItem },
            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 30 },
            { name: 'Require_Qty', index: 'Require_Qty', align: 'right', width: 30, hidden: false },
            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 30, hidden: true },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 30, hidden: true },
            { name: 'ExtraPer', index: 'ExtraPer', align: 'Left', width: 35, formatter: TxtExtraper },
            { name: 'BalQtyWithExtra', index: 'BalQtyWithExtra', align: 'right', width: 40, jsonmap: "BalQty" },
            { name: 'CurrQty', index: 'CurrQty', align: 'Left', width: 40, formatter: TxtCurrQty },
            { name: 'RIH', index: 'RIH', align: 'Left', width: 50, formatter: TxtRIH },
            { name: 'UV', index: 'UV', align: 'Left', width: 50, formatter: UV },
            { name: 'Process', index: 'Process', align: 'Left', width: 40 },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 25 },
            { name: 'purchase_type', index: 'purchase_type', align: 'Left', width: 40, hidden: true },
            { name: 'required_for', index: 'required_for', align: 'Left', width: 60 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, formatter: RIHDaysType, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'QualityId', index: 'QualityId', hidden: true },
            { name: 'GroupUniqueId', index: 'GroupUniqueId', hidden: true },
            { name: 'Round_Factor', index: 'Round_Factor', hidden: true },
            { name: 'PORaised', index: 'PORaised', hidden: true },
            { name: 'MatRecQty', index: 'MatRecQty', hidden: true },
            { name: 'POBalance', index: 'POBalance', hidden: true },
            { name: 'MatBalance', index: 'MatBalance', hidden: true },
            { name: 'PUOM', index: 'PUOM', hidden: true },
            { name: 'Greywidth', index: 'Greywidth', hidden: true },
            { name: 'Key_Number', index: 'Key_Number', hidden: true },
            { name: 'STYLE', index: 'STYLE', hidden: true },
            { name: 'UnitId', index: 'UnitId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'ExtraPerchk', index: 'ExtraPerchk', hidden: true },
            { name: 'SampFIT', index: 'SampFIT', hidden: true },
            { name: 'CPLShrinkage', index: 'CPLShrinkage', hidden: true },
            { name: 'LayerWastage', index: 'LayerWastage', hidden: true },
            { name: 'ExtraCutting', index: 'ExtraCutting', hidden: true },
            { name: 'CPLrequired', index: 'CPLrequired', hidden: true },
            { name: 'ApprovalRemarks', index: 'ApprovalRemarks', hidden: true },
            { name: 'ExtraRemarks', index: 'ExtraRemarks', hidden: true },
            { name: 'ApproxRate', index: 'ApproxRate', hidden: true },
            { name: 'DebitParty', index: 'DebitParty', hidden: true },
            { name: 'Require_QtyWithExtra', index: 'Require_QtyWithExtra', jsonmap: "Require_Qty", align: 'right', width: 30, hidden: true },
            { name: 'CPL_PER', index: 'CPL_PER', hidden: true },
            { name: 'Shrinkage', index: 'Shrinkage', hidden: true },
            { name: 'Style_Fab_id', index: 'Style_Fab_id', hidden: true },
            { name: 'EDP_number', index: 'EDP_number', hidden: true },
            { name: 'Processtype', index: 'Processtype', hidden: true },
            { name: 'ReqID', index: 'ReqID', hidden: true },
            { name: 'DECIMALS', index: 'DECIMALS', hidden: true },
            { name: 'DelDate', index: 'DelDate', hidden: true },
            { name: 'CurrRowRound_FactorMod', index: 'CurrRowRound_FactorMod', hidden: true },
            { name: 'pcd', index: 'pcd', hidden: true },
            { name: 'Fabric_Content', index: 'Fabric_Content', hidden: true },
            { name: 'RePOQty', index: 'RePOQty', hidden: true },
            { name: 'RIHDate', index: 'RIHDate', hidden: true },
            { name: 'LibDetail', index: 'LibDetail', align: 'center', width: 15, formatter: ImgLibDetail },
            { name: 'ThreadType', index: 'ThreadType', hidden: true },
            { name: 'width', index: 'width', hidden: true },
            { name: 'Fin_Width', index: 'Fin_Width', hidden: true },
            { name: 'FinActive', index: 'FinActive', hidden: true },
            { name: 'Cut_WidthReq', index: 'Cut_WidthReq', hidden: true },
            { name: 'Extra_PCS_Check', index: 'Extra_PCS_Check', hidden: true },
            { name: 'Extra_PCSAllow', index: 'Extra_PCSAllow', hidden: true },
            { name: 'ExtraPCSType', index: 'ExtraPCSType', hidden: true },
            { name: 'FabricPurchaseType', index: 'FabricPurchaseType', hidden: true },
        ],

        rowNum: 5000,
        height: 210,
        width: 1060,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {
            // $('.CTxtRIH').datepicker({ dateFormat: 'dd-M-yy' });

            var date = new Date();
            var currentMonth = date.getMonth();
            var currentDate = date.getDate() + 1;
            var currentYear = date.getFullYear();

            $('.CTxtRIH').datepicker({
                dateFormat: 'dd-M-yy',
                // minDate: new Date(currentYear, currentMonth, currentDate),
            }).datepicker("setDate", "1");


            setTimeout(function () {
                if (BindGridCount == 0) {
                    //GetGridData();
                    BindGridCount += 1;
                }


                var CheckFabric_Content = 0;
                var purchase_type = 2;

                var idDetails = jQuery("#TblRequisition").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = idDetails[j];
                    var RIHDate = $('#TblRequisition').jqGrid('getCell', CurrRow, 'RIHDate').replace(' ', '-').replace(' ', '-');


                    var Fabric_Content = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Fabric_Content');
                    purchase_type = $('#TblRequisition').jqGrid('getCell', CurrRow, 'purchase_type');


                    if (Fabric_Content == 'Y') {
                        CheckFabric_Content = 1;
                        FabricPurchaseType = $('#TblRequisition').jqGrid('getCell', CurrRow, 'FabricPurchaseType');

                    }
                    else if (CheckFabric_Content != 1) {
                        CheckFabric_Content = 0;
                    }


                    if (RIHDate != "") {
                        $('#TxtRIH-' + CurrRow).val(RIHDate);
                    }
                    else {
                        $('#TxtRIH-' + CurrRow).datepicker({
                            dateFormat: 'dd-M-yy',
                        }).datepicker("setDate", "1");
                    }

                    var CurrRIHDate = '';
                    var attrType = $('#TxtRIH-' + CurrRow).attr('name');
                    if (typeof attrType !== "undefined") {
                        $("#DVExtraPer").data('CurrRowId', CurrRow);
                        AllCalculation(1);
                    }
                }

                CheckFabric_ContentGlobal = CheckFabric_Content;
                if (CheckFabric_Content == 1) {
                    BindFabricContent();
                    $("#BtnFabricContent").show();
                    if (purchase_type == 1 || purchase_type == 'Import')
                        $("#BtnPI").show();
                }
                else {
                    $("#BtnFabricContent").hide();
                    $("#BtnPI").hide();
                }

                var LastROwId = $('#HLastExtraRowId').val();

                $("#DVExtraPer").data('CurrRowId', LastROwId);
                CalGroupWiseTotal();

                jQuery('#TblRequisition').jqGrid('gridResize');

            }, 300);

        },
        onSelectRow: function (ids, e) {
            if ($('#TblRequisition').jqGrid('getCell', ids, 'FABRIC') != '') {
                GridRowClick(ids, 0);
                $("#TblEditPanel").show("slide", { direction: "left", align: "center" }, 500);
                $('#DvLiabilityFlash').show().stop().animate({ right: '0' }, 500);
            }
            else {
                $("#TblEditPanel").hide("slide", { direction: "left", align: "center" }, 500);
                $('#DvLiabilityFlash').hide().stop().animate({ right: '0' }, 500);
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
        },
    });

}
function BindGridDetail() {
    var purchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var Buyer = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_numbers = $("#HSelAllEdp_number").val();
    var FabricIds = $("#HSelAllFabric").val();
    var PrintIds = $("#HSelAllPrint").val();
    var ColourIds = $("#HSelAllColours").val();
    var QualityIds = $("#HSelAllQuality").val();
    var AllProcess = $("#HSelAllProcess").val();

    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var FabHideItem = true;
    var AccHideItem = true;
    var FabShowItem = false;
    var AccShowItem = false;

    if (MatType == 'F') {
        FabHideItem = true;
    }
    else {
        AccHideItem = true;
    }

    var ReqStatus = $("#DDLStatus").find('option:selected').text();

    $('#TblRequisitionDetail').jqGrid('GridUnload');
    $("#TblRequisitionDetail").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            purchaseType: purchaseType, Buyer: Buyer, StyleIds: StyleIds, Key_Numbers: Key_Numbers, Edp_numbers: Edp_numbers
            , FabricIds: FabricIds, PrintIds: PrintIds, ColourIds: ColourIds, QualityIds: QualityIds, MatType: MatType, Compcode: Compcode, Bind: 2, AllProcess: AllProcess
            , FabricType: FabricType, ReqStatus: ReqStatus
        },
        colNames: ['Style', 'Item', 'BO <br/> Qty', 'Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Fabric</br>Type', 'Sample</br>Avg', 'Required<br/> Qty', 'Already Made'
            , 'Bal. Qty', 'Extra<br/>%', 'Curr.</br> Qty', 'Process'
            , 'UOM', '	Purchase</br>Type', 'Required<br/> For', 'RIHDaysType /Days', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],

        colModel: [

            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 80 },
            { name: 'Item', index: 'Item', align: 'Left', width: 250 },
            { name: 'BOQty', index: 'BOQty', align: 'right', width: 60 },
            { name: 'FABRIC', index: 'FABRIC', align: 'Left', width: 70, hidden: true },
            { name: 'Print', index: 'Print', align: 'Left', width: 70, hidden: true },
            { name: 'COLOUR', index: 'COLOUR', align: 'Left', width: 70, hidden: true },
            { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 60, hidden: true },
            { name: 'width', index: 'width', align: 'right', width: 20, hidden: AccHideItem },
            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 30, hidden: AccHideItem },
            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 30 },
            { name: 'Require_Qty', index: 'Require_Qty', align: 'right', width: 30, hidden: true },
            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 30, hidden: true },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 30 },
            { name: 'ExtraPer', index: 'ExtraPer', align: 'Left', width: 30, formatter: TxtExtraperDetail },
            { name: 'CurrQty', index: 'CurrQty', align: 'Left', width: 40, formatter: TxtCurrQtyDetail },
            { name: 'Process', index: 'Process', align: 'Left', width: 40 },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 25 },
            { name: 'purchase_type', index: 'purchase_type', align: 'Left', width: 40, hidden: true },
            { name: 'required_for', index: 'required_for', align: 'Left', width: 60 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, formatter: RIHDaysTypeDetail, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'QualityId', index: 'QualityId', hidden: true },
            { name: 'BalQtyWithExtra', index: 'BalQtyWithExtra', jsonmap: "BalQty", hidden: false },
            { name: 'GroupUniqueId', index: 'GroupUniqueId', hidden: true },
            { name: 'Round_Factor', index: 'Round_Factor', hidden: true },
            { name: 'PORaised', index: 'PORaised', hidden: true },
            { name: 'MatRecQty', index: 'MatRecQty', hidden: true },
            { name: 'POBalance', index: 'POBalance', hidden: true },
            { name: 'MatBalance', index: 'MatBalance', hidden: true },
            { name: 'PUOM', index: 'PUOM', hidden: true },
            { name: 'Greywidth', index: 'Greywidth', hidden: true },
            { name: 'Key_Number', index: 'Key_Number', hidden: true },
            { name: 'STYLE', index: 'STYLE', hidden: true },
            { name: 'UnitId', index: 'UnitId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'ExtraPerchk', index: 'ExtraPerchk', hidden: true },
            { name: 'SampFIT', index: 'SampFIT', hidden: true },
            { name: 'CPLShrinkage', index: 'CPLShrinkage', hidden: true },
            { name: 'LayerWastage', index: 'LayerWastage', hidden: true },
            { name: 'ExtraCutting', index: 'ExtraCutting', hidden: true },
            { name: 'CPLrequired', index: 'CPLrequired', hidden: true },
            { name: 'ApprovalRemarks', index: 'ApprovalRemarks', hidden: true },
            { name: 'ExtraRemarks', index: 'ExtraRemarks', hidden: true },
            { name: 'ApproxRate', index: 'ApproxRate', hidden: true },
            { name: 'DebitParty', index: 'DebitParty', hidden: true },
            { name: 'Require_QtyWithExtra', index: 'Require_QtyWithExtra', jsonmap: "Require_Qty", align: 'right', width: 30, hidden: true },
            { name: 'CPL_PER', index: 'CPL_PER', hidden: true },
            { name: 'Shrinkage', index: 'Shrinkage', hidden: true },
            { name: 'Style_Fab_id', index: 'Style_Fab_id', hidden: true },
            { name: 'EDP_number', index: 'EDP_number', hidden: true },
            { name: 'Processtype', index: 'Processtype', hidden: true },
            { name: 'ReqID', index: 'ReqID', hidden: true },
            { name: 'OrderSize', index: 'OrderSize', hidden: true },

        ],

        rowNum: 5000,
        height: 210,
        width: 1000,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },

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
function TxtExtraperDetail(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    var CurExtraPer = 0;
    if (Mode == 1) {
        CurExtraPer = rowObject.ExtraPer;
    }

    var StrText = '';
    StrText = '<input type="text" id="TxtExtraperDetail-' + options.rowId + '" class="GrdText" value="' + CurExtraPer + '" style=" width:40px;"  />';
    return StrText;
}
function TxtCurrQtyDetail(cellvalue, options, rowObject) {
    var StrText = '';
    StrText = '<input type="text" id="TxtCurrQtyDetail-' + options.rowId + '" class="GrdText" value="' + rowObject.CurrQty + '" style=" width:50px;" name="NormalText"  />';
    return StrText;
}
function RIHDaysTypeDetail(cellvalue, options, rowObject) {
    return '<label id="lblDaysTypeDetail-' + options.rowId + '">' + rowObject.DaysType + '</label> <label id="lblFabricDaysDetail-' + options.rowId + '">' + rowObject.FabricDays + '</label>';
}
function Txtwidth(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var Mode = $("#HMode").val();

    var Width = 0;
    Width = rowObject.width;
    var StrText = '';
    var strDisable = '';
    strDisable = 'disabled=disabled';

    if (GroupUniqueId.length == 1) {
        var MatType = $("#HMatType").val();
        if (MatType == 'F') {
            StrText = '<input type="text" id="Txtwidth-' + options.rowId + '" class="GrdText" value="' + Width + '" style="width:90%;"  onkeypress="return restrictInput(this, event, integerOnly);" ' + strDisable + ' />';

        }
        else
            StrText = '';
    }

    return StrText;
}
function TxtFinwidth(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var FabricType = $('#DDLFabricType').find('option:selected').val();

    var Mode = $("#HMode").val();
    var strDisable = '';
    if (rowObject.FinActive == '0' || rowObject.Cut_WidthReq == 'N' || FabricType == "2") {
        strDisable = 'disabled=disabled';
    }
    var FinWidth = 0;
    FinWidth = rowObject.Fin_Width;
    var StrText = '';
    if (GroupUniqueId.length == 1) {
        var MatType = $("#HMatType").val();
        if (MatType == 'F') {
            StrText = '<input type="text" id="TxtFinwidth-' + options.rowId + '" class="GrdText" value="' + FinWidth + '" style=" width:90%"  onkeypress="return restrictInput(this, event, integerOnly);" ' + strDisable + ' />';

        }
        else
            StrText = '';
    }

    return StrText;
}

function TxtExtraper(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var FabricType = $('#DDLFabricType').find('option:selected').val();
    var Mode = $("#HMode").val();
    var CurExtraPer = 0;
    if (Mode == 1) {
        CurExtraPer = rowObject.ExtraPer;
    }
    var StrText = '';
    var disabled = '';
    //if (rowObject.Extra_PCS_Check == "Y")
    //    disabled = 'disabled="disabled"';

    if (GroupUniqueId.length == 1) {
        var MatType = $("#HMatType").val();
        if (MatType == 'F') {
            if (FabricType == 1)
                StrText = '<input type="text" id="TxtExtraper-' + options.rowId + '" class="GrdText" ' + disabled + ' value="' + CurExtraPer + '" style=" width:40px;" onclick="ExtraQtyChange(' + options.rowId + ');" onkeypress="return restrictInput(this, event, integerOnly);" />';
            else {
                StrText = '<input type="text" id="TxtExtraper-' + options.rowId + '" class="GrdText" ' + disabled + ' value="' + CurExtraPer + '" style=" width:40px;" onblur="ExtraQtyChange(' + options.rowId + ');" onkeypress="return restrictInput(this, event, integerOnly);" />';
            }

        }

        else
            StrText = '<input type="text" id="TxtExtraper-' + options.rowId + '" class="GrdText" ' + disabled + ' value="' + CurExtraPer + '" style=" width:40px;" onblur="ExtraQtyChange(' + options.rowId + ');" onkeypress="return restrictInput(this, event, integerOnly);" />';
    }
    return StrText;
}

function TxtCurrQty(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');

    var StrText = '';
    var OldQty = rowObject.CurrQty;
    var PORaised = rowObject.PORaised;

    var Mode = $("#HMode").val();

    if (GroupUniqueId.length == 1) {
        StrText = '<input type="text" id="TxtCurrQty-' + options.rowId + '" class="GrdText" value="' + rowObject.CurrQty + '" title="' + rowObject.CurrQty + '" style=" width:90%" name="NormalText" onKeyup="ItemChange(' + options.rowId + ');  " onclick="CurrQtyblur(' + options.rowId + ',' + OldQty + ');" onkeypress="return restrictInput(this, event, integerOnly);" onblur="QtyBlurEvent(' + OldQty + ',' + options.rowId + ');"   />';
    }
    else if (Mode == 1 && PORaised > 0) {
        StrText = '<input type="text" id="TxtCurrQty-' + options.rowId + '" class="GrdText" value="0" title="' + rowObject.CurrQty + '" style=" width:90%;" name="' + GroupUniqueId + '" onKeyup="GroupItemChange(' + options.rowId + '); " onclick="CurrQtyblur(' + options.rowId + ',' + OldQty + ');" onkeypress="return restrictInput(this, event, integerOnly);" onblur="QtyBlurEvent(' + OldQty + ',' + options.rowId + ');" disabled="disabled"  />';
    }
    else {
        StrText = '<input type="text" id="TxtCurrQty-' + options.rowId + '" class="GrdText" value="0" title="' + rowObject.CurrQty + '" style=" width:90%;" name="' + GroupUniqueId + '" onKeyup="GroupItemChange(' + options.rowId + '); " onclick="CurrQtyblur(' + options.rowId + ',' + OldQty + ');" onkeypress="return restrictInput(this, event, integerOnly);" onblur="QtyBlurEvent(' + OldQty + ',' + options.rowId + ');"  disabled="disabled" />';
    }
    //if (GroupUniqueId.length == 1) {
    //    StrText = '<input type="text" id="TxtCurrQty-' + options.rowId + '" class="GrdText" value="' + rowObject.CurrQty + '" style=" width:50px;" name="NormalText" onKeyup="ItemChange(' + options.rowId + ');" onclick="CurrQtyblur(' + options.rowId + ',' + OldQty + ');" onkeypress="return restrictInput(this, event, integerOnly);"  onblur="QtyBlurEvent(this.value,' + options.rowId + ');"/>';
    //}
    //else {
    //    StrText = '<input type="text" id="TxtCurrQty-' + options.rowId + '" class="GrdText" value="0" style=" width:50px;" name="' + GroupUniqueId + '" onKeyup="GroupItemChange(' + options.rowId + ');" onclick="CurrQtyblur(' + options.rowId + ',' + OldQty + ');" onkeypress="return restrictInput(this, event, integerOnly);" onblur="QtyBlurEvent(this.value,' + options.rowId + ');" />';
    //}
    return StrText;
}


function UV(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var StrText = '';
    var UV_Req = rowObject.UV_Req;
    var UV = rowObject.UV;

    if (GroupUniqueId.length == 1) {
        if (UV_Req.toString().toUpperCase() == "Y".toUpperCase()) {

            StrText = '<select id="ddlUV-' + options.rowId + '" >';

            if (UV.toString().toUpperCase() == "YES".toUpperCase())
                StrText += '<option value="Yes" selected="selected">Yes</option>';
            else
                StrText += '<option value="Yes">Yes</option>';

            if (UV.toString().toUpperCase() != "YES".toUpperCase())
                StrText += '<option value="No" selected="selected">No</option>';
            else
                StrText += '<option value="No">No</option>';

            StrText += '</select>';

        }
        else {
            StrText = '<select id="ddlUV-' + options.rowId + '" disabled="disabled" >';
            StrText += '<option value=""></option>';
            StrText += '</select>';
        }
    }

    return StrText;
}

function TxtRIH(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var StrText = '';
    var PCDDate = rowObject.RIHDate;

    if (GroupUniqueId.length == 1) {
        StrText = '<input type="text" id="TxtRIH-' + options.rowId + '" class="CTxtRIH" value="' + PCDDate + '" style=" width:100%;font-size:11px;" name="NormalText" readonly="readonly" />';
    }

    return StrText;
}
function RIHDaysType(cellvalue, options, rowObject) {
    return '<label id="lblDaysType-' + options.rowId + '">' + rowObject.DaysType + '</label> <label id="lblFabricDays-' + options.rowId + '">' + rowObject.FabricDays + '</label>';
}
function ImgLibDetail(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var ImgSrc = '';
    if (GroupUniqueId.length == 1) {
        ImgSrc = "<img alt='Liablity' src='/images/handOver.png' title='Open liability Details of items ...' style='width:20px;height:20px;' onclick='OpenLiability(" + options.rowId + ",0);' />";
    }

    return ImgSrc;
}
function GridRowClick(CurrRow, QtyFlag) {
    var FabricID = $('#TblRequisition').jqGrid('getCell', CurrRow, 'FabricID');
    var FABRIC = $('#TblRequisition').jqGrid('getCell', CurrRow, 'FABRIC');
    var Print = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Print');
    var PrintID = $('#TblRequisition').jqGrid('getCell', CurrRow, 'PrintID');
    var COLOUR = $('#TblRequisition').jqGrid('getCell', CurrRow, 'COLOUR');
    var ColourId = $('#TblRequisition').jqGrid('getCell', CurrRow, 'ColourId');
    var QUALITY = $('#TblRequisition').jqGrid('getCell', CurrRow, 'QUALITY');
    var QualityId = $('#TblRequisition').jqGrid('getCell', CurrRow, 'QualityId');
    var width = $('#TblRequisition').jqGrid('getCell', CurrRow, 'width');
    var fabric_type = $('#TblRequisition').jqGrid('getCell', CurrRow, 'fabric_type');
    var cutting_avg = $('#TblRequisition').jqGrid('getCell', CurrRow, 'cutting_avg');
    var Require_Qty = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_QtyWithExtra');
    //Require_Qty
    var Alreadymade = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade');
    var BalQty = $('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQtyWithExtra');
    var Process = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Process');
    var UOM = $('#TblRequisition').jqGrid('getCell', CurrRow, 'UOM');
    var purchase_type = $('#TblRequisition').jqGrid('getCell', CurrRow, 'purchase_type');
    var required_for = $('#TblRequisition').jqGrid('getCell', CurrRow, 'required_for');
    var PORaised = $('#TblRequisition').jqGrid('getCell', CurrRow, 'PORaised');
    var MatRecQty = $('#TblRequisition').jqGrid('getCell', CurrRow, 'MatRecQty');
    var POBalance = $('#TblRequisition').jqGrid('getCell', CurrRow, 'POBalance');
    var MatBalance = $('#TblRequisition').jqGrid('getCell', CurrRow, 'MatBalance');
    var PUOM = $('#TblRequisition').jqGrid('getCell', CurrRow, 'PUOM');
    var Lib_Qty = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Lib_Qty');
    var UnitId = $('#TblRequisition').jqGrid('getCell', CurrRow, 'UnitId');
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();

    $('#DvLiabilityFlash').data('FlashCurrRow', CurrRow);
    BindFlashLiability(3, 2, Compcode, 1019, MatType, FabricID, PrintID, ColourId, QualityId, Process, UnitId, QtyFlag);

    $('#LblFabric').text(FABRIC);
    $('#LblUOM').text(UOM);
    $('#LblSampleCuttingAvg').text(cutting_avg);
    $('#LblPrint').text(Print);
    // $('#LblProdAvgAfterPP').text();
    $('#LblColour').text(COLOUR);
    //  $('#LblFinalAvg').text();
    $('#LblQuality').text(QUALITY);
    $('#LblWidth').text(width);
    //  $('#LblGreyWidth').text();
    //  $('#LblProcessType').text();
    $('#LblFabricType').text(fabric_type);
    $('#LblProcess').text(Process);
    $('#LblPurchaseType').text(purchase_type);
    $('#LblPUOM').text(PUOM);
    $('#LblReqFor').text(required_for);
    //  $('#LblRemark').text();
    //$('#LblRIHType').text();

    $("#lbltotReq").text(Require_Qty);
    $("#lblReqRaised").text(Alreadymade);
    $("#lblReqBal").text(BalQty);
    $("#aMaterialRecieved").text(MatRecQty);
    $("#lblPOraised").text(PORaised);


    $("#lblMatBal").text(MatBalance);
    $('#HLastExtraRowId').val(CurrRow);
    if (parseFloat(Lib_Qty) > 0)
        $('#SpnLiablity').show();
    else
        $('#SpnLiablity').hide();

    $("#LblLiabilityQty").text(Lib_Qty);

    $("#DVExtraPer").data('CurrRowId', CurrRow);


    AllCalculation(1);

}
function BindEditFabric() {

    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Style").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_Numbers = $("#HSelAllEdp_number").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindFabric",
            contentType: "application/json; charset=utf-8",
            data: {
                Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
                , Key_Numbers: JSON.stringify(Key_Numbers), Edp_Numbers: JSON.stringify(Edp_Numbers), Compcode: JSON.stringify(Compcode), Type: JSON.stringify(2)
            },
            dataType: "json",
            success: function (response) {
                $("#DDLFabric").html('');
                $('#DDLFabric').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLFabric').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindEditPrint() {

    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Style").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_Numbers = $("#HSelAllEdp_number").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindFabric",
            contentType: "application/json; charset=utf-8",
            data: {
                Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
                , Key_Numbers: JSON.stringify(Key_Numbers), Edp_Numbers: JSON.stringify(Edp_Numbers), Compcode: JSON.stringify(Compcode), Type: JSON.stringify(2)
            },
            dataType: "json",
            success: function (response) {
                $("#DDLPrint").html('');
                $('#DDLPrint').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLPrint').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindEditColour() {
    var Compcode = $("#HCompcode").val();
    var Filtertext = $("#txt_Colour").val();
    var BuyerId = $("#HSelAllBuyer").val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Edp_Numbers = $("#HSelAllEdp_number").val();
    var FabricS = $("#HSelAllFabric").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindColour",
            contentType: "application/json; charset=utf-8",
            data: {
                Filtertext: JSON.stringify(Filtertext), BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(StyleIds)
                , Key_Numbers: JSON.stringify(Key_Numbers), Edp_Numbers: JSON.stringify(Edp_Numbers), FabricS: JSON.stringify(FabricS)
                , Compcode: JSON.stringify(Compcode), Type: JSON.stringify(2)
            },
            dataType: "json",
            success: function (response) {
                $("#DDLColour").html('');
                $('#DDLColour').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLColour').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function GetGridData() {

    var idDetails = jQuery("#TblRequisition").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    var CheckItem = "";
    var CurrItem = "";
    var TotalRequired = 0;
    var TotalAlready = 0;
    var TotalBalQty = 0;

    var CheckFabric_Content = 0;

    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = idDetails[j];

        var MainRoundFactor = $('#TblRequisition').jqGrid('getCell', 1, 'Round_Factor');
        var GroupUniqueId = $('#TblRequisition').jqGrid('getCell', CurrRow, 'GroupUniqueId');

        var STYLENO = $('#TblRequisition').jqGrid('getCell', CurrRow, 'STYLENO');
        var Item = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Item');

        var DECIMALS = $('#TblRequisition').jqGrid('getCell', CurrRow, 'DECIMALS');
        var Fabric_Content = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Fabric_Content');
        var purchase_type = $('#TblRequisition').jqGrid('getCell', CurrRow, 'purchase_type');


        var NewUniqueName = STYLENO + Item;

        if (Fabric_Content == 'Y') {
            CheckFabric_Content = 1;
        }
        else if (CheckFabric_Content != 1) {
            CheckFabric_Content = 0;
        }

        CurrItem = NewUniqueName;

        if (j != 0 && CheckItem != CurrItem) {

            Arrindex += 1;

            GridJdata[Arrindex] = {

                "STYLENO": ''
                , "Item": ''
                , "ShowItem": ''
                , "BOQty": ''
                , "FABRIC": ''
                , "Print": ''
                , "COLOUR": ''
                , "QUALITY": ''
                , "width": ''
                , "fabric_type": ''
                , "cutting_avg": '<b>Total</b>'
                , "Require_Qty": TotalRequired.toFixed(DECIMALS)
                , "Alreadymade": TotalAlready.toFixed(DECIMALS)
                , "BalQty": TotalBalQty.toFixed(DECIMALS)
                , "BalQtyWithExtra": TotalBalQty.toFixed(DECIMALS)
                , "Process": ''
                , "UOM": ''
                , "purchase_type": ''
                , "required_for": ''
                , "DaysType": ''
                , "FabricDays": ''
                , "FabricID": ''
                , "PrintID": ''
                , "ColourId": ''
                , "QualityId": ''
                , "GroupUniqueId": 'Group$' + CheckItem
                , "Round_Factor": MainRoundFactor
                , "PORaised": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PORaised')
                , "MatRecQty": 0
                , "POBalance": 0
                , "MatBalance": 0
                , "PUOM": ''
                , "Greywidth": ''
                , "UnitId": 0
                , "STYLE": 0
                , "Key_Number": ''
                , "BuyerId": 0
                , "ExtraPerchk": 0
                , "Po_Coordinator": 0
                , "Del_At": 0
                , "PO_From": 0
                , "Remark": ''
                , "ExtraPer": '0'
                , "CurrQty": '0'
                , "SampFIT": '0'
                , "CPLShrinkage": '0'
                , "LayerWastage": '0'
                , "ExtraCutting": '0'
                , "CPLrequired": '0'
                , "ApprovalRemarks": '0'
                , "ExtraRemarks": '0'
                , "ApproxRate": '0'
                , "DebitParty": '0'
                , "Require_QtyWithExtra": TotalRequired.toFixed(MainRoundFactor)
                , "CPL_PER": '0'
                , "Shrinkage": '0'
                , "Style_Fab_id": '0'
                , "EDP_number": ''
                , "Processtype": '0'
                , "ReqID": '0'
                , "DECIMALS": DECIMALS
                , "DelDate": ''
                , "CurrRowRound_FactorMod": '0'
                , "Mst_PO_No": ''
                , "Mst_PO_Dt": ''
                , "pcd": ''
                , "OrderSize": ''
                , "RePOQty": ''
                , "RIHDate": ''

            }

            TotalAlready = 0;
            TotalBalQty = 0;
            TotalRequired = 0;
            Arrindex += 1;

        }


        CheckItem = CurrItem;

        TotalRequired += parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_Qty'));
        TotalAlready += parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade'));
        TotalBalQty += parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQty'));

        GridJdata[Arrindex] = {

            "STYLENO": $('#TblRequisition').jqGrid('getCell', CurrRow, 'STYLENO')
            , "Item": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Item')
            , "ShowItem": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ShowItem')
            , "BOQty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'BOQty')
            , "FABRIC": $('#TblRequisition').jqGrid('getCell', CurrRow, 'FABRIC')
            , "Print": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Print')
            , "COLOUR": $('#TblRequisition').jqGrid('getCell', CurrRow, 'COLOUR')
            , "QUALITY": $('#TblRequisition').jqGrid('getCell', CurrRow, 'QUALITY')
            , "width": $('#TblRequisition').jqGrid('getCell', CurrRow, 'width')
            , "fabric_type": $('#TblRequisition').jqGrid('getCell', CurrRow, 'fabric_type')
            , "cutting_avg": $('#TblRequisition').jqGrid('getCell', CurrRow, 'cutting_avg')
            , "Require_Qty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_Qty')
            , "Alreadymade": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade')
            , "BalQty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQty')
            , "BalQtyWithExtra": $('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQtyWithExtra')
            , "Process": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Process')
            , "UOM": $('#TblRequisition').jqGrid('getCell', CurrRow, 'UOM')
            , "purchase_type": $('#TblRequisition').jqGrid('getCell', CurrRow, 'purchase_type')
            , "required_for": $('#TblRequisition').jqGrid('getCell', CurrRow, 'required_for')
            , "DaysType": $('#lblDaysType-' + CurrRow).text()
            , "FabricDays": $('#FabricDays-' + CurrRow).text()
            , "FabricID": $('#TblRequisition').jqGrid('getCell', CurrRow, 'FabricID')
            , "PrintID": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PrintID')
            , "ColourId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ColourId')
            , "QualityId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'QualityId')
            , "GroupUniqueId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'GroupUniqueId')
            , "Round_Factor": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Round_Factor')
            , "PORaised": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PORaised')
            , "MatRecQty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'MatRecQty')
            , "POBalance": $('#TblRequisition').jqGrid('getCell', CurrRow, 'POBalance')
            , "MatBalance": $('#TblRequisition').jqGrid('getCell', CurrRow, 'POBalance')
            , "PUOM": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PUOM')
            , "Greywidth": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Greywidth')

            , "UnitId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'UnitId')
            , "STYLE": $('#TblRequisition').jqGrid('getCell', CurrRow, 'STYLE')
            , "Key_Number": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Key_Number')
            , "BuyerId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'BuyerId')
            , "ExtraPerchk": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraPerchk')
            , "Po_Coordinator": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Po_Coordinator')
            , "Del_At": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Del_At')
            , "PO_From": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PO_From')
            , "Remark": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Remark')
            , "ExtraPer": $('#TxtExtraper-' + CurrRow).val()
            , "CurrQty": $('#TxtCurrQty-' + CurrRow).val()
            , "SampFIT": $('#TblRequisition').jqGrid('getCell', CurrRow, 'SampFIT')
            , "CPLShrinkage": $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLShrinkage')
            , "LayerWastage": $('#TblRequisition').jqGrid('getCell', CurrRow, 'LayerWastage')
            , "ExtraCutting": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraCutting')
            , "CPLrequired": $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLrequired')
            , "ApprovalRemarks": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ApprovalRemarks')
            , "ExtraRemarks": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraRemarks')
            , "ApproxRate": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ApproxRate')
            , "DebitParty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'DebitParty')
            , "Require_QtyWithExtra": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_QtyWithExtra')
            , "CPL_PER": $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPL_PER')
            , "Shrinkage": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Shrinkage')
            , "Style_Fab_id": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Style_Fab_id')
            , "EDP_number": $('#TblRequisition').jqGrid('getCell', CurrRow, 'EDP_number')
            , "Processtype": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Processtype')
            , "ReqID": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ReqID')
            , "DECIMALS": $('#TblRequisition').jqGrid('getCell', CurrRow, 'DECIMALS')
            , "DelDate": $('#TblRequisition').jqGrid('getCell', CurrRow, 'DelDate')
            , "CurrRowRound_FactorMod": $('#TblRequisition').jqGrid('getCell', CurrRow, 'CurrRowRound_FactorMod')
            , "Mst_PO_No": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Mst_PO_No')
            , "Mst_PO_Dt": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Mst_PO_Dt')
            , "pcd": $('#TblRequisition').jqGrid('getCell', CurrRow, 'pcd')
            , "OrderSize": $('#TblRequisition').jqGrid('getCell', CurrRow, 'OrderSize')
            , "RePOQty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'RePOQty')
            , "RIHDate": $('#TblRequisition').jqGrid('getCell', CurrRow, 'RIHDate')

        }
        Arrindex += 1;

    }

    //  Arrindex += 1;
    if (Arrindex > 0) {

        GridJdata[Arrindex] = {

            "STYLENO": ''
            , "Item": ''
            , "ShowItem": ''
            , "BOQty": ''
            , "FABRIC": ''
            , "Print": ''
            , "COLOUR": ''
            , "QUALITY": ''
            , "width": ''
            , "fabric_type": ''
            , "cutting_avg": '<b>Total</b>'
            , "Require_Qty": TotalRequired.toFixed(DECIMALS)
            , "Alreadymade": TotalAlready.toFixed(DECIMALS)
            , "BalQty": TotalBalQty.toFixed(DECIMALS)
            , "BalQtyWithExtra": TotalBalQty.toFixed(DECIMALS)
            , "Process": ''
            , "UOM": ''
            , "purchase_type": ''
            , "required_for": ''
            , "DaysType": ''
            , "FabricDays": ''
            , "FabricID": ''
            , "PrintID": ''
            , "ColourId": ''
            , "QualityId": ''
            , "GroupUniqueId": 'Group$' + CheckItem
            , "Round_Factor": MainRoundFactor
            , "PORaised": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PORaised')
            , "MatRecQty": 0
            , "POBalance": 0
            , "MatBalance": 0
            , "PUOM": ''
            , "Greywidth": ''
            , "UnitId": 0
            , "STYLE": 0
            , "Key_Number": ''
            , "BuyerId": 0
            , "ExtraPerchk": 0
            , "Po_Coordinator": 0
            , "Del_At": 0
            , "PO_From": 0
            , "Remark": ''
            , "ExtraPer": '0'
            , "CurrQty": '0'
            , "SampFIT": '0'
            , "CPLShrinkage": '0'
            , "LayerWastage": '0'
            , "ExtraCutting": '0'
            , "CPLrequired": '0'
            , "ApprovalRemarks": '0'
            , "ExtraRemarks": '0'
            , "ApproxRate": '0'
            , "DebitParty": '0'
            , "Require_QtyWithExtra": TotalRequired.toFixed(DECIMALS)
            , "CPL_PER": '0'
            , "Shrinkage": '0'
            , "Style_Fab_id": '0'
            , "EDP_number": ''
            , "Processtype": '0'
            , "ReqID": '0'
            , "DECIMALS": DECIMALS
            , "DelDate": ''
            , "CurrRowRound_FactorMod": '0'
            , "Mst_PO_No": ''
            , "Mst_PO_Dt": ''
            , "pcd": ''
            , "OrderSize": ''
            , "RePOQty": ''
            , "RIHDate": ''
        }

    }
    CheckFabric_ContentGlobal = CheckFabric_Content;
    if (CheckFabric_Content == 1) {
        $("#BtnFabricContent").show();
        if (purchase_type == 1 || purchase_type == 'Import')
            $("#BtnPI").show();
    }
    else {
        $("#BtnFabricContent").hide();
        $("#BtnPI").hide();
    }

    jQuery("#TblRequisition").jqGrid("clearGridData");
    var Reccount = 0;
    var mydata = GridJdata;
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#TblRequisition").jqGrid('addRowData', Reccount, mydata[i]);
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
function ItemChange(CurrRow) {
    CheckCount = 0;

    var MatType = $("#HMatType").val();
    var MainCurrGroupUniqueId = $('#TblRequisition').jqGrid('getCell', CurrRow, 'GroupUniqueId');

    var CurrGroupUniqueId = "";

    var STYLENO = $('#TblRequisition').jqGrid('getCell', CurrRow, 'STYLENO');
    var Item = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Item');
    CurrGroupUniqueId = STYLENO + Item;


    var CurrRowRound_Factor = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Round_Factor'));


    // var Extra_PCS_Check = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Extra_PCS_Check');
    var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQtyWithExtra'));

    //if (Extra_PCS_Check == "Y") {
    //    CurrBalQty = CurrBalQty + parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Extra_PCSAllow'));
    //}

    var InputCurrQty = ($("#TxtCurrQty-" + CurrRow).val().trim() == '' ? '0' : $("#TxtCurrQty-" + CurrRow).val());

    if (InputCurrQty > CurrBalQty) {

        alert('Current Qty Can`t be more than Bal Qty. (' + CurrBalQty.toFixed(CurrRowRound_Factor) + ')');
        $("#TxtCurrQty-" + CurrRow).val(CurrBalQty);
        InputCurrQty = CurrBalQty;
        CheckPOExists(CurrBalQty, CurrRow);
        CurrBalQty = 0;
        // return;
    }



    var ReqStatus = $('#DDLStatus').find('option:selected').val();

    /////******************************

    // var SampleQty = ($('#TxtSampleQty').val() == '' ? '0' : $('#TxtSampleQty').val());


    var SampleQty = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'SampFIT') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'SampFIT'));
    var CPLShrinkage = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLShrinkage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLShrinkage'));
    var FabLayer = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'LayerWastage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'LayerWastage'));
    var ExtraCutting = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraCutting') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraCutting'));

    var TotalExtra = 0;
    if (MatType == 'F') {
        var TotalExtra = parseFloat(CPLShrinkage) + parseFloat(FabLayer) + parseFloat(ExtraCutting);
        var FabricType = $('#DDLFabricType').find('option:selected').val();
        if (FabricType == 1)
            $("#TxtExtraper-" + CurrRow).val(TotalExtra);
        else {
            var TotalExtra = $("#TxtExtraper-" + CurrRow).val();
        }
    }
    else {
        var TotalExtra = $("#TxtExtraper-" + CurrRow).val();
    }


    //var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_Qty'));
    //var Alreadymade = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade'));

    //var WithExtraBalQty = (CurrBalQty + ((CurrBalQty * TotalExtra) / 100) + parseFloat(SampleQty)) - Alreadymade;

    //var CurrRowRound_FactorMod = (CurrRowRound_Factor != 0 ? (CurrRowRound_Factor - (WithExtraBalQty % CurrRowRound_Factor)) : 0);
    //WithExtraBalQty = WithExtraBalQty + CurrRowRound_FactorMod;

    //$('#TblRequisition').jqGrid('setCell', CurrRow, 'CurrRowRound_FactorMod', CurrRowRound_FactorMod);

    //if (ReqStatus == 0) {
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'BalQtyWithExtra', WithExtraBalQty);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'Require_QtyWithExtra', WithExtraBalQty);
    //}

    ///************************************

    var idSummary = jQuery("#TblRequisition").getDataIDs();
    var idDetails = jQuery("#TblRequisitionDetail").getDataIDs();

    var TOtalCurrQty = 0;

    for (var j = 0; j < idSummary.length; j++) {
        var ItemRow = idSummary[j];
        var ItemWiseGroupUniqueId = "";// $('#TblRequisition').jqGrid('getCell', ItemRow, 'GroupUniqueId');
        var Round_Factor = $('#TblRequisition').jqGrid('getCell', ItemRow, 'Round_Factor');

        var STYLENO = $('#TblRequisition').jqGrid('getCell', ItemRow, 'STYLENO');
        var Item = $('#TblRequisition').jqGrid('getCell', ItemRow, 'Item');
        ItemWiseGroupUniqueId = STYLENO + Item;

        var SplitText = ItemWiseGroupUniqueId.split('$');

        if (SplitText.length == 1 && CurrGroupUniqueId == ItemWiseGroupUniqueId) {
            var ItemWiseQty = ($("#TxtCurrQty-" + ItemRow).val().trim() == '' ? '0' : $("#TxtCurrQty-" + ItemRow).val());
            TOtalCurrQty += parseFloat(ItemWiseQty);
            $('input[name="Group,' + CurrGroupUniqueId + '"]').val(TOtalCurrQty);
        }
        //else if (SplitText.length == 2 && CurrGroupUniqueId == SplitText[1]) {
        //    $("#TxtCurrQty-" + ItemRow).val(TOtalCurrQty.toFixed(Round_Factor));
        //}

    }

    for (var k = 0; k < idDetails.length; k++) {
        var DetaiItemRow = idDetails[k];
        var DetailGroupUniqueId = $('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'GroupUniqueId');
        if (MainCurrGroupUniqueId == DetailGroupUniqueId) {
            //****************

            // var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_Qty'));
            //   var Alreadymade = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade'));

            var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', DetaiItemRow, 'Require_Qty'));
            //var Alreadymade = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade'));

            //var CurrBalQty = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'BalQty'));
            var Alreadymade = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Alreadymade'));

            var WithExtraBalQty = (CurrBalQty + ((CurrBalQty * TotalExtra) / 100) + parseFloat(SampleQty)) - Alreadymade;
            var CurrRowRound_Factor = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Round_Factor'));

            var CurrRowRound_FactorMod = (CurrRowRound_Factor != 0 ? (CurrRowRound_Factor - (WithExtraBalQty % CurrRowRound_Factor)) : 0);
            WithExtraBalQty = WithExtraBalQty + CurrRowRound_FactorMod;

            //    $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'CurrRowRound_FactorMod', CurrRowRound_FactorMod);
            //    $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'BalQtyWithExtra', WithExtraBalQty);
            //   $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'Require_QtyWithExtra', WithExtraBalQty);

            //*********************

            var CurrDetBalQty = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'BalQtyWithExtra'));
            if (CurrDetBalQty <= 0)
                continue;

            if (InputCurrQty > CurrDetBalQty) {
                $("#TxtCurrQtyDetail-" + DetaiItemRow).val(CurrDetBalQty)
                InputCurrQty = InputCurrQty - CurrDetBalQty
            }
            else {
                $("#TxtCurrQtyDetail-" + DetaiItemRow).val(InputCurrQty);
                InputCurrQty = 0;
                //  break;
            }

        }

    }
}
function ItemWiseCalc(CurrRow) {
    var CurrGroupUniqueId = $('#TblRequisition').jqGrid('getCell', CurrRow, 'GroupUniqueId');
    var CurrRowRound_Factor = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Round_Factor');

    var InputCurrQty = ($("#TxtCurrQty-" + CurrRow).val().trim() == '' ? '0' : $("#TxtCurrQty-" + CurrRow).val());
    var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQtyWithExtra'));
    if (InputCurrQty > CurrBalQty) {
        alert('Current Qty Can`t be more than Bal Qty. (' + CurrBalQty.toFixed(CurrRowRound_Factor) + ')');
        $("#TxtCurrQty-" + CurrRow).val(0);
        CurrBalQty = 0;
        // return;
    }


    var idDetails = jQuery("#TblRequisition").getDataIDs();
    var TOtalCurrQty = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var ItemRow = idDetails[j];
        var ItemWiseGroupUniqueId = $('#TblRequisition').jqGrid('getCell', ItemRow, 'GroupUniqueId');
        var Round_Factor = $('#TblRequisition').jqGrid('getCell', ItemRow, 'Round_Factor');

        var SplitText = ItemWiseGroupUniqueId.split('$');

        if (SplitText.length == 1 && CurrGroupUniqueId == ItemWiseGroupUniqueId) {
            var ItemWiseQty = ($("#TxtCurrQty-" + ItemRow).val().trim() == '' ? '0' : $("#TxtCurrQty-" + ItemRow).val());
            TOtalCurrQty += parseFloat(ItemWiseQty);
        }
        else if (SplitText.length == 2 && CurrGroupUniqueId == SplitText[1]) {
            $("#TxtCurrQty-" + ItemRow).val(TOtalCurrQty.toFixed(Round_Factor));
        }
    }
}
function GroupItemChange(CurrRow) {
    var MainQty = 0;
    var CurrRowRound_Factor = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Round_Factor');

    var CurrGroupUniqueId = $('#TblRequisition').jqGrid('getCell', CurrRow, 'GroupUniqueId');


    var GropCurrQty = parseFloat(($("#TxtCurrQty-" + CurrRow).val().trim() == '' ? '0' : $("#TxtCurrQty-" + CurrRow).val()));
    var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQtyWithExtra'));

    MainQty = GropCurrQty;

    if (GropCurrQty > CurrBalQty) {
        alert('Current Qty Can`t be more than Bal Qty. (' + CurrBalQty.toFixed(CurrRowRound_Factor) + ' )');
        $("#TxtCurrQty-" + CurrRow).val(0);
        CurrBalQty = 0;
        GropCurrQty = 0;
        //  return;
    }

    var idDetails = jQuery("#TblRequisition").getDataIDs();
    var TOtalCurrQty = 0;
    var SplitText = CurrGroupUniqueId.split('$');

    for (var j = 0; j < idDetails.length; j++) {
        var ItemRow = idDetails[j];
        var ItemWiseGroupUniqueId = "";
        var MainCurrGroupUniqueId = $('#TblRequisition').jqGrid('getCell', ItemRow, 'GroupUniqueId');
        var Process = $('#TblRequisition').jqGrid('getCell', ItemRow, 'Process');

        var STYLENO = $('#TblRequisition').jqGrid('getCell', ItemRow, 'STYLENO');
        var Item = $('#TblRequisition').jqGrid('getCell', ItemRow, 'Item');
        ItemWiseGroupUniqueId = STYLENO + Item;

        var SampleQty = ($('#TblRequisition').jqGrid('getCell', ItemRow, 'SampFIT') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', ItemRow, 'SampFIT'));
        var CPLShrinkage = ($('#TblRequisition').jqGrid('getCell', ItemRow, 'CPLShrinkage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', ItemRow, 'CPLShrinkage'));
        var FabLayer = ($('#TblRequisition').jqGrid('getCell', ItemRow, 'LayerWastage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', ItemRow, 'LayerWastage'));
        var ExtraCutting = ($('#TblRequisition').jqGrid('getCell', ItemRow, 'ExtraCutting') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', ItemRow, 'ExtraCutting'));

        var TotalExtra = $("#TxtExtraper-" + ItemRow).val();

        var BalQty = parseFloat($('#TblRequisition').jqGrid('getCell', ItemRow, 'BalQtyWithExtra'));
        var Round_Factor = $('#TblRequisition').jqGrid('getCell', ItemRow, 'Round_Factor');

        var PORaised = parseFloat($('#TblRequisition').jqGrid('getCell', ItemRow, 'PORaised'));


        if (GropCurrQty > 0) {

            if (SplitText.length == 2 && SplitText[1] == ItemWiseGroupUniqueId) {
                if (GropCurrQty > BalQty) {

                    $("#TxtCurrQty-" + ItemRow).val(BalQty.toFixed(Round_Factor));
                    GropCurrQty = GropCurrQty - BalQty;

                }
                else {
                    $("#TxtCurrQty-" + ItemRow).val(GropCurrQty.toFixed(Round_Factor));
                    GropCurrQty = 0;
                }
            }
        }
        else if (CurrRow != ItemRow) {
            if (SplitText.length == 2 && SplitText[1] == ItemWiseGroupUniqueId) {
                $("#TxtCurrQty-" + ItemRow).val(0);
            }
        }
    }

    var MainDetails = jQuery("#TblRequisitionDetail").getDataIDs();

    var SummaryGridUniqid = SplitText[1];

    for (var k = 0; k < MainDetails.length; k++) {
        var DetaiItemRow = MainDetails[k];

        //var DetailGroupUniqueId = $('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'GroupUniqueId');

        var DetSTYLENO = $('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'STYLENO');
        var DetItem = $('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Item');
        var DetailGroupUniqueId = DetSTYLENO + DetItem;

        if (SummaryGridUniqid == DetailGroupUniqueId) {
            //****************

            var CurrBalQty = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Require_Qty'));

            var Alreadymade = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Alreadymade'));

            var WithExtraBalQty = (CurrBalQty + ((CurrBalQty * TotalExtra) / 100) + parseFloat(SampleQty)) - Alreadymade;
            var CurrRowRound_Factor = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Round_Factor'));

            var CurrRowRound_FactorMod = (CurrRowRound_Factor != 0 ? (CurrRowRound_Factor - (WithExtraBalQty % CurrRowRound_Factor)) : 0);
            WithExtraBalQty = WithExtraBalQty + CurrRowRound_FactorMod;

            //$('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'CurrRowRound_FactorMod', CurrRowRound_FactorMod);
            //$('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'BalQtyWithExtra', WithExtraBalQty);
            //$('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'Require_QtyWithExtra', WithExtraBalQty);

            //*********************

            var CurrDetBalQty = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'BalQtyWithExtra'));

            if (MainQty > CurrDetBalQty) {
                $("#TxtCurrQtyDetail-" + DetaiItemRow).val(CurrDetBalQty)
                MainQty = MainQty - CurrDetBalQty
            }
            else {
                $("#TxtCurrQtyDetail-" + DetaiItemRow).val(MainQty);
                MainQty = 0;
                //  break;
            }

        }

    }

}
function BindPOFrom() {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPOFrom",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode) },
            dataType: "json",
            success: function (response) {
                $("#DDLPOFrom").html('');
                $("#DDLDelAt").html('');
                $('#DDLPOFrom').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $('#DDLDelAt').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    //if (Compcode == this.DataId) {
                    //    $('#DDLPOFrom').append($("<option selected=true title=" + this.Title + "></option>").attr("value", this.DataId).text(this.DataValue));
                    //}
                    //else {

                    $('#DDLPOFrom').append($("<option title=" + this.Title + "></option>").attr("value", this.DataId).text(this.DataValue));
                    //}

                    $('#DDLDelAt').append($("<option title=" + this.Title + "></option>").attr("value", this.DataId).text(this.DataValue));

                });

                //setTimeout(function () {

                //    var CoordinatorId = 0;
                //    var Coordinator = $('#DDLPOFrom').find('option:selected').attr('title');

                //    var CordinatorBoth = Coordinator.split('$');
                //    if (MatType == "F")
                //        CoordinatorId = CordinatorBoth[0];
                //    else
                //        CoordinatorId = CordinatorBoth[1];
                //    $('#DDLPOCoordinator').val(CoordinatorId).find('option:selected');
                //}, 500)
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPOCoordinator(PoCoordiantor) { //1
    var MatType = $("#HMatType").val();
    var Compcode = $("#HCompcode").val();
    var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
    var POFrom = $('#DDLPOFrom').find('option:selected').val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPOCoordinator",
            contentType: "application/json; charset=utf-8",
            data: {
                MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode), PurchaseType: JSON.stringify(PurchaseType)
                , PoCoordiantor: JSON.stringify(PoCoordiantor), POFrom: JSON.stringify(POFrom)
            },
            dataType: "json",
            success: function (response) {

                $("#DDLPOCoordinator").html('');
                $('#DDLPOCoordinator').append($("<option ></option>").attr("value", "0").text("-Select-"));

                $.each(response.d, function () {
                    if (PoCoordiantor == this.DataId)
                        $('#DDLPOCoordinator').append($("<option selected=true></option>").attr("value", this.DataId).text(this.DataValue));
                    else
                        $('#DDLPOCoordinator').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindAuthorizedBy(PoCoordiantor) {

    var MatType = $("#HMatType").val();
    var Compcode = $("#HCompcode").val();
    var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
    var POFrom = $('#DDLPOFrom').find('option:selected').val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPOCoordinator",
            contentType: "application/json; charset=utf-8",
            //data: { MatType: JSON.stringify('X') },
            data: {
                MatType: JSON.stringify('X'), Compcode: JSON.stringify(Compcode), PurchaseType: JSON.stringify(PurchaseType), PoCoordiantor: JSON.stringify(PoCoordiantor)
                , POFrom: JSON.stringify(POFrom)
            },

            dataType: "json",
            success: function (response) {

                $("#DDLauthorizeBy").html('');
                $('#DDLauthorizeBy').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLauthorizeBy').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function ExtraQtyChange(CurrRow) {

    $('#HLastExtraRowId').val(CurrRow);

    $("#DVExtraPer").data('CurrRowId', CurrRow);

    if ($('#TblRequisition').jqGrid('getCell', CurrRow, 'FABRIC') != '') {
        GridRowClick(CurrRow, 0);
        $("#TblEditPanel").show("slide", { direction: "left", align: "center" }, 500);
        $('#DvLiabilityFlash').show().stop().animate({ right: '0' }, 500);
    }
    else {
        $("#TblEditPanel").hide("slide", { direction: "left", align: "center" }, 500);
        $('#DvLiabilityFlash').hide().stop().animate({ right: '0' }, 500);

    }

    $("#LblTowardsCPLCal").text('0');
    $("#LblTowardsFabLayer").text('0');
    $("#LblExtraCut").text('0');


    var selectedRowId = CurrRow;

    var SampleQty = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'SampFIT');
    var CPLShrinkage = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'CPLShrinkage');
    var FabLayer = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'LayerWastage');
    var ExtraCutting = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraCutting');
    var CPLRequired = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'CPLrequired');
    var ApprovalRemarks = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ApprovalRemarks');
    var DebitParty = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'DebitParty');
    var ExtraRemarks = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraRemarks');
    var ApproxRate = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ApproxRate');
    var CPL_PER = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'CPL_PER');
    var ExtraPerchk = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraPerchk');


    $('#TxtSampleQty').val(SampleQty);
    $('#TxtTowardsCPL').val(CPLShrinkage);
    $('#TxtTowardsFabLayer').val(FabLayer);
    $('#TxtExtraCutting').val(ExtraCutting);
    $('#DDLcplrequired').val(CPLRequired).find('option:selected').text();
    $('#ddl_ApprovRemark').filter("[text='" + ApprovalRemarks + "']").attr("selected", "selected");

    $('#ddl_ApprovRemark').val(ApprovalRemarks).find('option:selected').text();
    $('#DDLDebitPary').val(DebitParty).find('option:selected').val();
    $('#TxtRemarks').val(ExtraRemarks);
    $('#txtappoxrate').val(ApproxRate);

    var Extra_PCS_Check = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Extra_PCS_Check');
    var Extra_PCSAllow = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Extra_PCSAllow');

    if (DebitParty == '' || DebitParty == '0') {
        $("#TrDebitPart").hide();
    }
    else {
        $("#TrDebitPart").show();
    }

    var MatType = $("#HMatType").val();

    if (MatType == "A") {

        var CurrExtra = $('#TxtExtraper-' + selectedRowId).val();
        var Require_Qty = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Require_Qty');
        var Extra_PCSAllow = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Extra_PCSAllow');
        var ExtraPCSType = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraPCSType');

        var Alreadymade = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Alreadymade');
        var BalQtyWithExtra = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'BalQtyWithExtra');

        if (Extra_PCS_Check == 'Y') {

            if (parseFloat(Extra_PCSAllow) <= 0 && parseFloat(CurrExtra) > 0) {
                alert("Extra Qty not allowed.");
                return;
            }

            if (ExtraPCSType == 'PER') {
                if (parseFloat(Extra_PCSAllow) < parseFloat(CurrExtra)) {
                    alert("Extra % can't be more than " + Extra_PCSAllow + "%");
                    $('#TxtExtraper-' + selectedRowId).val('0');
                    AllCalculation(0);
                    CalGroupWiseTotal();
                    return;
                }
            }

            if (ExtraPCSType == 'PCS') {
                if ((parseFloat(Require_Qty) + (parseFloat(Require_Qty) * parseFloat(Extra_PCSAllow) / 100)) < (parseFloat(BalQtyWithExtra) + parseFloat(Alreadymade))) {
                    alert("Extra Qty can't be more than " + Extra_PCSAllow + " (" + ((parseFloat(Extra_PCSAllow) / parseFloat(Require_Qty)) * 100).toFixed(2) + "%) ");
                    $('#TxtExtraper-' + selectedRowId).val('0');
                    AllCalculation(0);
                    //  CalGroupWiseTotal();
                }
            }

        }

        if (parseFloat(CurrExtra) <= parseFloat(ExtraPerchk)) {
            AllCalculation(0);
            CalGroupWiseTotal();
        }
        else {
            OpenExtraperPOpup(CurrRow);
        }

        return;
    }

    var FabricType = $('#DDLFabricType').find('option:selected').val();
    if (FabricType == 2) {

        var CurrExtra = $('#TxtExtraper-' + selectedRowId).val();

        if (parseFloat(CurrExtra) <= parseFloat(CPL_PER)) {
            return;
        }
        else {
            OpenExtraperPOpup(CurrRow);
            return;
        }
    }


    $('#TxtTowardsCPL').trigger("change");
    $('#TxtExtraCutting').trigger("change");
    $('#TxtTowardsFabLayer').trigger("change");

    AllCalculation(0);
    OpenExtraperPOpup(CurrRow);
    CalGroupWiseTotal();
}
function SaveRecord() {

    var GridSummaryJdata = GetGridSummaryDataForSave();
    var GridDetailJdata = GetGridDetailDataForSave();
    var GetFabricContent = GetContentData(0);

    var GetPOTag = GetPoTagData(0);

    var ReqNo = $("#TxtReq_No").val();
    var ReqDate = $("#TxtReqDate").val();
    var CompCode = $("#HCompcode").val();
    var CUserName = $("#HUserName").val();
    var SoftUserName = $("#HSoftUser").val();
    var Factory = $("#HFactory").val();
    var CompName = $("#HCompName").val();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var POFrom = $("#DDLPOFrom").find('option:selected').val();

    //if (POFrom == 0) {
    //    POFrom = $("#HCompcode").val();
    //}

    var DelAt = $("#DDLDelAt").find('option:selected').val();
    var POCoordinator = $("#DDLPOCoordinator").find('option:selected').val();

    var Remark = $("#TxtRemark").val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var Status = $("#DDLStatus").find('option:selected').text();
    var Mode = $("#HMode").val();
    var MatType = $("#HMatType").val();
    var Company = $("#HCompany").val();
    var ReOrderRemark = $("#txtReorderRemarks").val();
    var CompanyName = $("#HCompanyName").val();
    var CompanyUnit = $("#HCompanyUnit").val();

    var MstPONO = $("#TxtMasterPO").val();
    var MstPODate = $("#TxtMasterPODate").val();

    var SupplierName = $("#DDLSupplierName").find('option:selected').val();
    var authorizeBy = $("#DDLauthorizeBy").find('option:selected').text();

    if ($("#DDLauthorizeBy").find('option:selected').val() == '0') {
        authorizeBy = "";
    }

    var CheckEdit = $('#ChkEditReq').prop('checked');
    var ReqMerge = $("#HReqMerge").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridJdata:" + JSON.stringify(GridSummaryJdata) + ",GridDetailJdata:" + JSON.stringify(GridDetailJdata) + ",GetFabricContent:" + JSON.stringify(GetFabricContent) +
            ",ReqNo:" + JSON.stringify(ReqNo) + ",ReqDate:" + JSON.stringify(ReqDate) +
            ",CompCode:" + JSON.stringify(CompCode) + ",CUserName:" + JSON.stringify(CUserName) + ",SoftUserName:" + JSON.stringify(SoftUserName) +
            ",Factory:" + JSON.stringify(Factory) + ",Company:" + JSON.stringify(Company) + ",CompName:" + JSON.stringify(CompName) + ",PurchaseType:" + JSON.stringify(PurchaseType) +
            ",POFrom:" + JSON.stringify(POFrom) + ",DelAt:" + JSON.stringify(DelAt) + ",POCoordinator:" + JSON.stringify(POCoordinator) +
            ",Remark:" + JSON.stringify(Remark) + ",FabricType:" + JSON.stringify(FabricType) + ",Status:" + JSON.stringify(Status) +
            ",Mode:" + JSON.stringify(Mode) + ",MatType:" + JSON.stringify(MatType) + ",ReOrderRemark:" + JSON.stringify(ReOrderRemark) + ",CompanyName:" + JSON.stringify(CompanyName) +
            ",CompanyUnit:" + JSON.stringify(CompanyUnit) +
            ",MstPONO:" + JSON.stringify(MstPONO) + ",MstPODate:" + JSON.stringify(MstPODate) + ",SupplierName:" + JSON.stringify(SupplierName) +
            ",authorizeBy:" + JSON.stringify(authorizeBy) + ",CheckEdit:" + JSON.stringify(CheckEdit) + ",GetPOTag:" + JSON.stringify(GetPOTag)
            + ",ReqMerge:" + JSON.stringify(ReqMerge) + "}",

        enctype: 'multipart/form-data',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var RetVal = response.d;
            var RetSplit = RetVal.split('$');
            var Req_No = RetSplit[0];
            var Success = RetSplit[1];
            var BudMsg = RetSplit[2];
            if (BudMsg != '') {
                alert(BudMsg);
            }

            if (parseInt(Success) > 0) {
                alert('Record Saved successfully ! ');
                $('#TxtReq_No').val(Req_No);
                OpenPrintCriteria();
                //ResetPage();
                return;
            }
            //else if (parseInt(Success) == 0) {
            //    ResetPage();
            //    return;
            //}
            else {
                $("#BTnFinalSave").show();
                $("#BtnPrint").hide();
            }
        }
    });
}
function GetGridSummaryDataForSave() {

    var idDetails = jQuery("#TblRequisition").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var CurrQty = ($('#TxtCurrQty-' + CurrRow).val() == '' ? '0' : $('#TxtCurrQty-' + CurrRow).val());
        var MatType = $("#HMatType").val();
        if ($('#TblRequisition').jqGrid('getCell', CurrRow, 'FABRIC') != '') {

            GridJdata[Arrindex] = {

                "FABRIC": $('#TblRequisition').jqGrid('getCell', CurrRow, 'FABRIC')
                , "Print": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Print')
                , "COLOUR": $('#TblRequisition').jqGrid('getCell', CurrRow, 'COLOUR')
                , "QUALITY": $('#TblRequisition').jqGrid('getCell', CurrRow, 'QUALITY')
                , "width": (MatType == "F" ? $('#Txtwidth-' + CurrRow).val() : 0)
                , "Fin_Width": (MatType == "F" ? $('#TxtFinwidth-' + CurrRow).val() : 0)
                , "fabric_type": $('#TblRequisition').jqGrid('getCell', CurrRow, 'fabric_type')
                , "cutting_avg": $('#TblRequisition').jqGrid('getCell', CurrRow, 'cutting_avg')
                , "Require_Qty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_Qty')
                , "Alreadymade": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade')
                , "BalQty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQty')
                , "BalQtyWithExtra": $('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQtyWithExtra')
                , "Process": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Process')
                , "UOM": $('#TblRequisition').jqGrid('getCell', CurrRow, 'UOM')
                , "purchase_type": $('#TblRequisition').jqGrid('getCell', CurrRow, 'purchase_type')
                , "required_for": $('#TblRequisition').jqGrid('getCell', CurrRow, 'required_for')
                , "DaysType": $('#lblDaysType-' + CurrRow).text()
                , "FabricDays": $('#FabricDays-' + CurrRow).text()
                , "FabricID": $('#TblRequisition').jqGrid('getCell', CurrRow, 'FabricID')
                , "PrintID": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PrintID')
                , "ColourId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ColourId')
                , "QualityId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'QualityId')
                , "GroupUniqueId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'GroupUniqueId')
                , "Round_Factor": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Round_Factor')
                , "PORaised": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PORaised')
                , "MatRecQty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'MatRecQty')
                , "POBalance": $('#TblRequisition').jqGrid('getCell', CurrRow, 'POBalance')
                , "MatBalance": $('#TblRequisition').jqGrid('getCell', CurrRow, 'POBalance')
                , "PUOM": $('#TblRequisition').jqGrid('getCell', CurrRow, 'PUOM')
                , "Greywidth": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Greywidth')
                , "Extraper": $('#TxtExtraper-' + CurrRow).val()
                , "CurrQty": $('#TxtCurrQty-' + CurrRow).val()
                , "UnitId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'UnitId')
                , "STYLE": $('#TblRequisition').jqGrid('getCell', CurrRow, 'STYLE')
                , "Key_Number": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Key_Number')
                , "BuyerId": $('#TblRequisition').jqGrid('getCell', CurrRow, 'BuyerId')

                , "SampFIT": $('#TblRequisition').jqGrid('getCell', CurrRow, 'SampFIT')
                , "CPLShrinkage": $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLShrinkage')
                , "LayerWastage": $('#TblRequisition').jqGrid('getCell', CurrRow, 'LayerWastage')
                , "ExtraCutting": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraCutting')
                , "CPLrequired": $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLrequired')
                , "ApprovalRemarks": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ApprovalRemarks')
                , "ExtraRemarks": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraRemarks')
                , "ApproxRate": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ApproxRate')
                , "DebitParty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'DebitParty')
                , "Require_QtyWithExtra": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_QtyWithExtra')
                , "CPL_PER": $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPL_PER')
                , "Shrinkage": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Shrinkage')
                , "Style_Fab_id": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Style_Fab_id')
                , "EDP_number": $('#TblRequisition').jqGrid('getCell', CurrRow, 'EDP_number')
                , "ExtraPerchk": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraPerchk')
                , "Processtype": $('#TblRequisition').jqGrid('getCell', CurrRow, 'Processtype')
                , "ReqID": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ReqID')
                , "DECIMALS": $('#TblRequisition').jqGrid('getCell', CurrRow, 'DECIMALS')
                , "DelDate": $('#TblRequisition').jqGrid('getCell', CurrRow, 'DelDate')
                , "BOQty": $('#TblRequisition').jqGrid('getCell', CurrRow, 'BOQty')
                , "CurrRowRound_FactorMod": $('#TblRequisition').jqGrid('getCell', CurrRow, 'CurrRowRound_FactorMod')
                , "pcd": $('#TxtRIH-' + CurrRow).val()
                , "OrderSize": $('#TblRequisition').jqGrid('getCell', CurrRow, 'OrderSize')
                , "STYLENO": $('#TblRequisition').jqGrid('getCell', CurrRow, 'STYLENO')
                , "ThreadType": $('#TblRequisition').jqGrid('getCell', CurrRow, 'ThreadType')
                , "UV": $('#ddlUV-' + CurrRow).find('option:selected').val()
            }
            Arrindex += 1;
        }



    }

    return GridJdata;
}
function GetGridDetailDataForSave() {

    var idDetails = jQuery("#TblRequisitionDetail").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var CurrQty = ($('#TxtCurrQtyDetail-' + CurrRow).val() == '' ? '0' : $('#TxtCurrQtyDetail-' + CurrRow).val());

        //   if (CurrQty != '0') {

        GridJdata[Arrindex] = {

            "FABRIC": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'FABRIC')
            , "Print": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Print')
            , "COLOUR": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'COLOUR')
            , "QUALITY": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'QUALITY')
            , "width": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'width')
            , "fabric_type": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'fabric_type')
            , "cutting_avg": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'cutting_avg')
            , "Require_Qty": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Require_Qty')
            , "Alreadymade": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Alreadymade')
            , "BalQty": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'BalQty')
            , "BalQtyWithExtra": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'BalQtyWithExtra')
            , "Process": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Process')
            , "UOM": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'UOM')
            , "purchase_type": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'purchase_type')
            , "required_for": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'required_for')
            , "DaysType": $('#lblDaysTypeDetail-' + CurrRow).text()
            , "FabricDays": $('#FabricDaysDetail-' + CurrRow).text()
            , "FabricID": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'FabricID')
            , "PrintID": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'PrintID')
            , "ColourId": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'ColourId')
            , "QualityId": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'QualityId')
            , "GroupUniqueId": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'GroupUniqueId')
            , "Round_Factor": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Round_Factor')
            , "PORaised": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'PORaised')
            , "MatRecQty": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'MatRecQty')
            , "POBalance": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'POBalance')
            , "MatBalance": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'POBalance')
            , "PUOM": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'PUOM')
            , "Greywidth": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Greywidth')
            , "Extraper": $('#TxtExtraperDetail-' + CurrRow).val()
            , "CurrQty": $('#TxtCurrQtyDetail-' + CurrRow).val()
            , "UnitId": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'UnitId')
            , "STYLE": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'STYLE')
            , "Key_Number": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Key_Number')
            , "BuyerId": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'BuyerId')
            , "SampFIT": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'SampFIT')
            , "CPLShrinkage": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'CPLShrinkage')
            , "LayerWastage": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'LayerWastage')
            , "ExtraCutting": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'ExtraCutting')
            , "CPLrequired": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'CPLrequired')
            , "ApprovalRemarks": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'ApprovalRemarks')
            , "ExtraRemarks": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'ExtraRemarks')
            , "ApproxRate": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'ApproxRate')
            , "DebitParty": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'DebitParty')
            , "Require_QtyWithExtra": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Require_QtyWithExtra')
            , "CPL_PER": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'CPL_PER')
            , "Shrinkage": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Shrinkage')
            , "Style_Fab_id": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Style_Fab_id')
            , "EDP_number": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'EDP_number')
            , "ExtraPerchk": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'ExtraPerchk')
            , "Processtype": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'Processtype')
            , "ReqID": $('#TblRequisitionDetail').jqGrid('getCell', CurrRow, 'ReqID')
        }
        Arrindex += 1;
        // }
    }

    return GridJdata;
}
function OpenEditDialog() {
    BindLocalEditReq();

    $("#DVOpenDialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        width: 780,
        height: 370,
        position: ['center', 'center'],
        title: 'Open Requisition',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");



}
function BindLocalEditReq() {

    $('#TblReqOpen').jqGrid('GridUnload');
    $("#TblReqOpen").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['', 'Req#', 'Req Date', 'Buyer', 'Style', 'Key Number', 'Fabric'],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelect },
            { name: 'GRNID', index: 'GRNID', align: 'left', width: 100 },
            { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 100 },
            { name: 'Recvdqty', index: 'Recvdqty', align: 'right', width: 100 },
            { name: 'Recvd_qty', index: 'Recvd_qty', align: 'right', width: 100 },
            { name: 'UniQueName', index: 'UniQueName', align: 'right', width: 100, hidden: true },
            { name: 'Fabric', index: 'Fabric', align: 'right', width: 100 },
        ],
        height: 250,
        width: 750,
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

        },
        ondblClickRow: function (rowid) {
            $("#BtnShow").trigger('click');
        },
    });

}

function ChkSelect(cellvalue, options, rowObject) {
    return '<input type="radio" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
}

function BindOpenGrid() {
    var Compcode = $("#HCompcode").val();
    var UserId = $("#HUserId").val();
    var ReqNo = $("#TxtSearchReqEdit").val().trim();
    var MatType = $("#HMatType").val();
    var StyleNo = $("#TxtSearchReqStyle").val().trim();

    $('#TblReqOpen').jqGrid('GridUnload');
    $("#TblReqOpen").jqGrid({
        url: URL + "/BindSearchRequisition",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, UserId: UserId, ReqNo: ReqNo, Bind: 0, MatType: MatType, StyleNo: StyleNo
        },
        colNames: ['', 'Req#', 'Req_date', 'Buyer', 'Style', 'Key Number', 'Fabric', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelect },
            { name: 'Req_no', index: 'Req_no', align: 'Left', width: 70 },
            { name: 'Req_date', index: 'Req_date', align: 'Left', width: 70 },
            { name: 'Buyer', index: 'Buyer', align: 'Left', width: 70 },
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 70 },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 60 },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 60 },
            { name: 'Status', index: 'Status', hidden: true },
            { name: 'ReOrder_Remarks', index: 'ReOrder_Remarks', hidden: true },
            { name: 'preparedby', index: 'preparedby', hidden: true },
            { name: 'Specific_Vendor', index: 'Specific_Vendor', hidden: true },
            { name: 'Import', index: 'Import', hidden: true },
            { name: 'Process', index: 'Process', hidden: true },
            { name: 'BlockEdit', index: 'BlockEdit', hidden: true }
        ],
        rowNum: 5000,
        height: 250,
        width: 750,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids, e) {
            $('#ChkSelect-' + ids).prop('checked', true);
        },
        ondblClickRow: function (rowid) {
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
        },
    });

}
function BinEditMainGrid() {
    var Compcode = $("#HCompcode").val();
    var UserId = $("#HUserId").val();
    var ReqNo = $("#TxtReq_No").val(); //$("#TxtSearchReqEdit").val();
    var MatType = $("#HMatType").val();

    var FabHideItem = true;
    var AccHideItem = true;
    var FabShowItem = false;
    var AccShowItem = false;

    if (MatType == 'F') {
        FabHideItem = false;
    }
    else {
        AccHideItem = true;
    }

    $('#TblRequisition').jqGrid('GridUnload');
    $("#TblRequisition").jqGrid({
        url: URL + "/BindSearchRequisition",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Compcode: Compcode, UserId: UserId, ReqNo: ReqNo, Bind: 1, MatType: MatType, StyleNo: "" },

        colNames: ['Style', 'Item', '', 'BO <br/>Size', 'BO <br/> Qty', 'Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Fin<br/> Width', 'Fabric</br>Type', 'Sample</br>Avg', 'Required<br/> Qty', 'Already Made'
            , 'Bal. Qty', 'Extra<br/>%', 'Total<br/> Bal.Qty', 'Curr.Qty', 'RIH', 'UV Required', 'Process'
            , 'UOM', '	Purchase</br>Type', 'Required<br/> For', 'RIHDaysType /Days', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 80 },
            { name: 'ShowItem', index: 'ShowItem', align: 'Left', width: 180 },
            { name: 'Item', index: 'Item', align: 'Left', hidden: true },
            { name: 'OrderSize', index: 'OrderSize', width: 40 },
            { name: 'BOQty', index: 'BOQty', align: 'right', width: 60, hidden: false },
            { name: 'FABRIC', index: 'FABRIC', align: 'Left', width: 70, hidden: true },
            { name: 'Print', index: 'Print', align: 'Left', width: 70, hidden: true },
            { name: 'COLOUR', index: 'COLOUR', align: 'Left', width: 70, hidden: true },
            { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 60, hidden: true },
            { name: 'widthData', index: 'widthData', align: 'right', width: 20, hidden: FabHideItem, formatter: Txtwidth },
            { name: 'FinwidthData', index: 'Finwidth', align: 'right', width: 20, hidden: FabHideItem, formatter: TxtFinwidth },

            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 30, hidden: AccHideItem },
            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 30 },
            { name: 'Require_Qty', index: 'Require_Qty', align: 'right', width: 30, hidden: false },
            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 30, hidden: true },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 30, hidden: true },
            { name: 'ExtraPer', index: 'ExtraPer', align: 'Left', width: 35, formatter: TxtExtraper },
            { name: 'BalQtyWithExtra', index: 'BalQtyWithExtra', align: 'right', width: 40, },
            { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 40, formatter: TxtCurrQty },
            { name: 'RIH', index: 'RIH', align: 'center', width: 50, formatter: TxtRIH },
            { name: 'UV', index: 'UV', align: 'Left', width: 50, formatter: UV },
            { name: 'Process', index: 'Process', align: 'Left', width: 40 },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 25 },
            { name: 'purchase_type', index: 'purchase_type', align: 'Left', width: 40, hidden: true },
            { name: 'required_for', index: 'required_for', align: 'Left', width: 60 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, formatter: RIHDaysType, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'QualityId', index: 'QualityId', hidden: true },

            { name: 'GroupUniqueId', index: 'GroupUniqueId', hidden: true },
            { name: 'Round_Factor', index: 'Round_Factor', hidden: true },
            { name: 'PORaised', index: 'PORaised', hidden: true },
            { name: 'MatRecQty', index: 'MatRecQty', hidden: true },
            { name: 'POBalance', index: 'POBalance', hidden: true },
            { name: 'MatBalance', index: 'MatBalance', hidden: true },
            { name: 'PUOM', index: 'PUOM', hidden: true },
            { name: 'Greywidth', index: 'Greywidth', hidden: true },
            { name: 'Key_Number', index: 'Key_Number', hidden: true },
            { name: 'STYLE', index: 'STYLE', hidden: true },
            { name: 'UnitId', index: 'UnitId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'ExtraPerchk', index: 'ExtraPerchk', hidden: true },
            { name: 'SampFIT', index: 'SampFIT', hidden: true },
            { name: 'CPLShrinkage', index: 'CPLShrinkage', hidden: true },
            { name: 'LayerWastage', index: 'LayerWastage', hidden: true },
            { name: 'ExtraCutting', index: 'ExtraCutting', hidden: true },
            { name: 'CPLrequired', index: 'CPLrequired', hidden: true },
            { name: 'ApprovalRemarks', index: 'ApprovalRemarks', hidden: true },
            { name: 'ExtraRemarks', index: 'ExtraRemarks', hidden: true },
            { name: 'ApproxRate', index: 'ApproxRate', hidden: true },
            { name: 'DebitParty', index: 'DebitParty', hidden: true },
            { name: 'Require_QtyWithExtra', index: 'Require_QtyWithExtra', align: 'right', width: 30, hidden: true },

            { name: 'CPL_PER', index: 'CPL_PER', hidden: true },
            { name: 'Shrinkage', index: 'Shrinkage', hidden: true },
            { name: 'Style_Fab_id', index: 'Style_Fab_id', hidden: true },
            { name: 'EDP_number', index: 'EDP_number', hidden: true },
            { name: 'Processtype', index: 'Processtype', hidden: true },
            { name: 'ReqID', index: 'ReqID', hidden: true },
            { name: 'DECIMALS', index: 'DECIMALS', hidden: true },
            { name: 'DelDate', index: 'DECIMALS', hidden: true },
            { name: 'CurrRowRound_FactorMod', index: 'CurrRowRound_FactorMod', hidden: true },

            { name: 'Po_Coordinator', index: 'Po_Coordinator', hidden: true },
            { name: 'Del_At', index: 'Del_At', hidden: true },
            { name: 'PO_From', index: 'PO_From', hidden: true },
            { name: 'Remark', index: 'Remark', hidden: true },

            { name: 'Mst_PO_No', index: 'Mst_PO_No', hidden: true },
            { name: 'Mst_PO_Dt', index: 'Mst_PO_Dt', hidden: true },
            { name: 'pcd', index: 'pcd', hidden: true },
            { name: 'Fabric_Content', index: 'Fabric_Content', hidden: true },
            { name: 'RePOQty', index: 'OrderSize', hidden: true },
            { name: 'RIHDate', index: 'RIHDate', hidden: true },
            { name: 'Lib_Qty', index: 'Lib_Qty', hidden: true },
            { name: 'MainReqCount', index: 'MainReqCount', hidden: true },
            { name: 'ThreadType', index: 'ThreadType', hidden: true },
            { name: 'width', index: 'width', hidden: true },
            { name: 'Fin_Width', index: 'Fin_Width', hidden: true },
            { name: 'FinActive', index: 'FinActive', hidden: true },
            { name: 'Cut_WidthReq', index: 'Cut_WidthReq', hidden: true },
            { name: 'Extra_PCS_Check', index: 'Extra_PCS_Check', hidden: true },
            { name: 'Extra_PCSAllow', index: 'Extra_PCSAllow', hidden: true },
            { name: 'ExtraPCSType', index: 'ExtraPCSType', hidden: true },
            { name: 'FabricPurchaseType', index: 'FabricPurchaseType', hidden: true },
        ],

        rowNum: 5000,
        height: 210,
        width: 1060,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {



            var date = new Date();
            var currentMonth = date.getMonth();
            var currentDate = date.getDate();
            var currentYear = date.getFullYear();


            $('.CTxtRIH').datepicker({
                dateFormat: 'dd-M-yy',
                //minDate: new Date(currentYear, currentMonth, currentDate),
            }).datepicker("setDate", "0");

            setTimeout(function () {
                if (BindGridCount == 0) {
                    BindGridCount += 1;
                    BindEditableField();
                }

                var CheckFabric_Content = 0;
                var purchase_type = 2;
                var idDetails = jQuery("#TblRequisition").getDataIDs();
                var checkPO = 0;
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = idDetails[j];
                    var RIHDate = $('#TblRequisition').jqGrid('getCell', CurrRow, 'RIHDate').replace(' ', '-').replace(' ', '-');
                    var Fabric_Content = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Fabric_Content');
                    purchase_type = $('#TblRequisition').jqGrid('getCell', CurrRow, 'purchase_type');

                    var PORaised = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'PORaised'));




                    if (Fabric_Content == 'Y') {
                        CheckFabric_Content = 1;
                        FabricPurchaseType = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'FabricPurchaseType'));
                    }
                    else if (CheckFabric_Content != 1) {
                        CheckFabric_Content = 0;
                    }

                    if (PORaised != 0 && checkPO == 0) {
                        $('#DDLPOFrom').prop('disabled', true);
                        $('#DDLDelAt').prop('disabled', true);
                        checkPO += 1;
                    }


                    if (RIHDate != '')
                        $('#TxtRIH-' + CurrRow).val(RIHDate);
                    else {
                        $('#TxtRIH-' + CurrRow).datepicker({
                            dateFormat: 'dd-M-yy',
                        }).datepicker("setDate", "1");
                    }

                    var CurrRIHDate = '';
                    var attrType = $('#TxtRIH-' + CurrRow).attr('name');
                    if (typeof attrType !== "undefined") {
                        $("#DVExtraPer").data('CurrRowId', CurrRow);
                        AllCalculation(1);
                    }

                    var OldCurrQty = $('#TxtCurrQty-' + CurrRow).attr('title');

                    $('#TxtCurrQty-' + CurrRow).val(OldCurrQty);

                }

                CheckFabric_ContentGlobal = CheckFabric_Content;
                if (CheckFabric_Content == 1) {
                    $("#BtnFabricContent").show();
                    if (purchase_type == 1 || purchase_type == 'Import')
                        $("#BtnPI").show();
                }
                else {
                    $("#BtnFabricContent").hide();
                    $("#BtnPI").hide();
                }

                BindRepeatStyle();
                BindFabricContent();

                var LastRowId = $('#HLastExtraRowId').val();

                $("#DVExtraPer").data('CurrRowId', LastRowId);

                CalGroupWiseTotal();

                jQuery('#TblRequisition').jqGrid('gridResize');

            }, 300);

        },
        onSelectRow: function (ids, e) {
            if ($('#TblRequisition').jqGrid('getCell', ids, 'FABRIC') != '') {
                GridRowClick(ids, 0);
                $("#TblEditPanel").show("slide", { direction: "left", align: "center" }, 500);
                $('#DvLiabilityFlash').show().stop().animate({ right: '0' }, 500);
            }
            else {
                $("#TblEditPanel").hide("slide", { direction: "left", align: "center" }, 500);
                $('#DvLiabilityFlash').hide().stop().animate({ right: '0' }, 500);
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
        },
    });

}
function BinEditDetailGrid() {
    var Compcode = $("#HCompcode").val();
    var UserId = $("#HUserId").val();
    var ReqNo = $("#TxtReq_No").val();  //$("#TxtSearchReqEdit").val();
    var MatType = $("#HMatType").val();

    var FabHideItem = true;
    var AccHideItem = true;
    var FabShowItem = false;
    var AccShowItem = false;

    if (MatType == 'F') {
        FabHideItem = true;
    }
    else {
        AccHideItem = true;
    }

    $('#TblRequisitionDetail').jqGrid('GridUnload');
    $("#TblRequisitionDetail").jqGrid({
        url: URL + "/BindSearchRequisition",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Compcode: Compcode, UserId: UserId, ReqNo: ReqNo, Bind: 2, MatType: MatType, StyleNo: "" },

        colNames: ['Style', 'Item', 'BO <br/> Qty', 'Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Fabric</br>Type', 'Sample</br>Avg', 'Required<br/> Qty', 'Already Made'
            , 'Bal. Qty', 'Extra<br/>%', 'Curr.</br> Qty', 'Process'
            , 'UOM', '	Purchase</br>Type', 'Required<br/> For', 'RIHDaysType /Days', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],

        colModel: [

            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 80 },
            { name: 'Item', index: 'Item', align: 'Left', width: 250 },
            { name: 'BOQty', index: 'BOQty', align: 'right', width: 60 },
            { name: 'FABRIC', index: 'FABRIC', align: 'Left', width: 70, hidden: true },
            { name: 'Print', index: 'Print', align: 'Left', width: 70, hidden: true },
            { name: 'COLOUR', index: 'COLOUR', align: 'Left', width: 70, hidden: true },
            { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 60, hidden: true },
            { name: 'width', index: 'width', align: 'right', width: 20, hidden: AccHideItem },
            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 30, hidden: AccHideItem },
            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 30 },
            { name: 'Require_Qty', index: 'Require_Qty', align: 'right', width: 30, hidden: true },
            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 30, hidden: true },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 30 },
            { name: 'ExtraPer', index: 'ExtraPer', align: 'Left', width: 30, formatter: TxtExtraperDetail },
            { name: 'CurrQty', index: 'CurrQty', align: 'Left', width: 40, formatter: TxtCurrQtyDetail },
            { name: 'Process', index: 'Process', align: 'Left', width: 40 },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 25 },
            { name: 'purchase_type', index: 'purchase_type', align: 'Left', width: 40, hidden: true },
            { name: 'required_for', index: 'required_for', align: 'Left', width: 60 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, formatter: RIHDaysTypeDetail, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'QualityId', index: 'QualityId', hidden: true },
            { name: 'BalQtyWithExtra', index: 'BalQtyWithExtra', jsonmap: "BalQty", hidden: false },
            { name: 'GroupUniqueId', index: 'GroupUniqueId', hidden: true },
            { name: 'Round_Factor', index: 'Round_Factor', hidden: true },
            { name: 'PORaised', index: 'PORaised', hidden: true },
            { name: 'MatRecQty', index: 'MatRecQty', hidden: true },
            { name: 'POBalance', index: 'POBalance', hidden: true },
            { name: 'MatBalance', index: 'MatBalance', hidden: true },
            { name: 'PUOM', index: 'PUOM', hidden: true },
            { name: 'Greywidth', index: 'Greywidth', hidden: true },
            { name: 'Key_Number', index: 'Key_Number', hidden: true },
            { name: 'STYLE', index: 'STYLE', hidden: true },
            { name: 'UnitId', index: 'UnitId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'ExtraPerchk', index: 'ExtraPerchk', hidden: true },
            { name: 'SampFIT', index: 'SampFIT', hidden: false },
            { name: 'CPLShrinkage', index: 'CPLShrinkage', hidden: true },
            { name: 'LayerWastage', index: 'LayerWastage', hidden: true },
            { name: 'ExtraCutting', index: 'ExtraCutting', hidden: true },
            { name: 'CPLrequired', index: 'CPLrequired', hidden: true },
            { name: 'ApprovalRemarks', index: 'ApprovalRemarks', hidden: true },
            { name: 'ExtraRemarks', index: 'ExtraRemarks', hidden: true },
            { name: 'ApproxRate', index: 'ApproxRate', hidden: true },
            { name: 'DebitParty', index: 'DebitParty', hidden: true },
            { name: 'Require_QtyWithExtra', index: 'Require_QtyWithExtra', jsonmap: "Require_Qty", align: 'right', width: 30, hidden: true },

            { name: 'CPL_PER', index: 'CPL_PER', hidden: true },
            { name: 'Shrinkage', index: 'Shrinkage', hidden: true },
            { name: 'Style_Fab_id', index: 'Style_Fab_id', hidden: true },
            { name: 'EDP_number', index: 'EDP_number', hidden: true },
            { name: 'Processtype', index: 'Processtype', hidden: true },
            { name: 'ReqID', index: 'ReqID', hidden: true },
            { name: 'OrderSize', index: 'OrderSize', hidden: true },
        ],

        rowNum: 5000,
        height: 210,
        width: 1000,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {
            $("#BtnModify").show();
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
function BindEditableField() {

    var Po_Coordinator = $('#TblRequisition').jqGrid('getCell', 1, 'Po_Coordinator');
    var Del_At = $('#TblRequisition').jqGrid('getCell', 1, 'Del_At');
    var PO_From = $('#TblRequisition').jqGrid('getCell', 1, 'PO_From');
    var Remark = $('#TblRequisition').jqGrid('getCell', 1, 'Remark');
    var Mst_PO_No = $('#TblRequisition').jqGrid('getCell', 1, 'Mst_PO_No');
    var Mst_PO_Dt = $('#TblRequisition').jqGrid('getCell', 1, 'Mst_PO_Dt');

    $("#DDlMasterPO").val(Mst_PO_No).find('option:selected');
    $("#TxtMasterPO").val(Mst_PO_No);
    $("#TxtMasterPODate").val(Mst_PO_Dt);

    BindPOCoordinator(Po_Coordinator);
    // $("#DDLPOCoordinator").val(Po_Coordinator).find('option:selected');
    $("#DDLDelAt").val(Del_At).find('option:selected');
    $("#DDLPOFrom").val(PO_From).find('option:selected');

    $("#TxtRemark").val(Remark);

}
function OpenReorderRemarks() {

    $("#DvReorderRemarks").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        width: 455,
        height: 260,
        position: ['center', 'center'],
        title: 'Reorder Remarks',
        //buttons: {
        //    "Close": function () {
        //        $("#DDLStatus").val(0).find('option:selected');
        //    }
        //},

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");



}
function OpenExtraperPOpup(CurrRow) {
    var DialogHeight = 430;

    var MatType = $("#HMatType").val();
    var required_for = $('#TblRequisition').jqGrid('getCell', CurrRow, 'required_for');
    var GreyCPL = $('#DDLFabricType').find('option:selected').val();

    if ((MatType == 'A' && required_for != 'Cutting Order') || GreyCPL == 2) {
        $("#TblExtraExpand").hide();
        $("#TblRemarks").show();
        DialogHeight = 300;
    }
    else {
        $("#TblExtraExpand").show();
        //  $("#TblRemarks").show();
    }



    $("#DVExtraPer").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 480,
        height: DialogHeight,
        position: ['center', 'center'],
        title: 'Extra ( % )',

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}
function BindApprovRemark() {
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindApprovRemark",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            success: function (response) {
                $("#ddl_ApprovRemark").html('');
                $("#ddl_ApprovRemark").append($("<option selected='selected'></option>").attr("value", ' ').text(' '));
                $.each(response.d, function () {
                    $("#ddl_ApprovRemark").append($("<option></option>").attr("value", this.Extra_Remarks).text(this.Extra_Remarks));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindDebitParty() {

    var MatType = $("#HMatType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDebitParty",
            contentType: "application/json; charset=utf-8",
            data: { MatType: JSON.stringify(MatType) },
            dataType: "json",
            success: function (response) {
                var Count = 1;
                $("#DDLDebitPary").html('');
                $('#DDLDebitPary').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLDebitPary').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function AddExtraPerDetails() {

    var MatType = $("#HMatType").val();

    var selectedRowId = $("#DVExtraPer").data('CurrRowId');

    var CPL_PER = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'CPL_PER');
    var Shrinkage = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Shrinkage');
    var UOM = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'UOM');
    var ExtraPerchk = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraPerchk');
    var required_for = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'required_for');

    var SampleQty = ($('#TxtSampleQty').val() == '' ? '0' : $('#TxtSampleQty').val());
    var CPLShrinkage = ($('#TxtTowardsCPL').val() == '' ? '0' : $('#TxtTowardsCPL').val());
    var FabLayer = ($('#TxtTowardsFabLayer').val() == '' ? '0' : $('#TxtTowardsFabLayer').val());
    var ExtraCutting = ($('#TxtExtraCutting').val() == '' ? '0' : $('#TxtExtraCutting').val());
    var GreyProcess = $('#DDLFabricType').find('option:selected').val();
    var CPLRequired = $('#DDLcplrequired').find('option:selected').text();
    var ApprovalRemarks = $('#ddl_ApprovRemark').find('option:selected').text();
    var DebitParty = $('#DDLDebitPary').find('option:selected').val();
    var ExtraRemarks = $('#TxtRemarks').val();
    var ApproxRate = ($('#txtappoxrate').val() == '' ? '0' : $('#txtappoxrate').val());

    if (GreyProcess == 1) {
        if (required_for == "Cutting Order" || MatType == 'F') {

            if (SampleQty == 0 || SampleQty == '') {
                alert("Sampling Qty FIT/ PP Can't be Less Than Zero.");
                $("#TxtSampleQty").focus();
                return;
            }

            if (UOM == 'KGS') {
                if (parseFloat(SampleQty) > 20) {
                    alert('Sampling Qty Can`t be Greater Than 20.');
                    $("#TxtSampleQty").focus();
                    return;
                }
            }
            else if (parseFloat(SampleQty) > 100) {
                alert('Sampling Qty Can`t be Greater Than 100.');
                $("#TxtSampleQty").focus();
                return;
            }

            var CPLShrinkageExtra = 0;


            var BreakupTotal = $("#LblTotCalExtra").text();

            if (BreakupTotal == '0') {
                alert('Please Enter Break up Qty!');
                return;
            }

            if (parseFloat(CPLShrinkage) < 0) {
                alert('Towards CPL / Shrinkage (%) Can`t be Less Than Zero.');
                $("#TxtTowardsCPL").focus();
                return;
            }


            if (parseFloat(CPLShrinkage) > 100) {
                alert('Towards CPL / Shrinkage (%) Can`t be Greater Than 100%');
                $("#TxtTowardsCPL").focus();
                return;
            }
            if (parseFloat(FabLayer) < 0) {
                alert('Towards Layer Wastage (%) Can`t be Less Than Zero.');
                $("#TxtTowardsFabLayer").focus();
                return;
            }
            if (parseFloat(FabLayer) > 2) {
                alert('Towards Layer Wastage (%) Can`t be Greter Than 2%.');
                $("#TxtTowardsFabLayer").focus();
                return;
            }
            if (parseFloat(ExtraCutting) < 0) {
                alert('Towards Extra Cutting (%) Can`t be Less Than Zero.');
                $("#TxtExtraCutting").focus();
                return;
            }
        }
    }

    if (ApprovalRemarks == 'DEBIT') {
        if (DebitParty == '0') {
            alert('Please Select Debit Party !');
            $("#DDLDebitPary").focus();
            return;
        }
    }

    if (parseFloat(ExtraCutting) > parseFloat(ExtraPerchk) || (parseFloat(CPLShrinkage) > parseFloat(CPL_PER) && CPLRequired.toUpperCase() == "YES")) {
        if (ApprovalRemarks.trim() == '' && $("#TblRemarks").is(":visible")) {
            alert('Please Select Approval Remarks !');
            return;
        }


    }
    if ((parseFloat(ExtraCutting) > parseFloat(ExtraPerchk) || (parseFloat(CPLShrinkage) > parseFloat(CPL_PER) && CPLRequired.toUpperCase() == "YES"))) {

        if (ExtraRemarks == '' && $("#TblRemarks").is(":visible")) {
            alert('Please Enter Remarks !');
            $("#TxtRemarks").focus();
            return;
        }

        if (parseFloat(ApproxRate) == 0 && $("#TblRemarks").is(":visible")) {
            alert('Approx Rate is Must !');
            $("#txtappoxrate").focus();
            return;
        }
    }

    if (CPLRequired.toUpperCase() == "YES") {

        if (parseFloat(CPLShrinkage) > parseFloat(CPL_PER)) {
            CPLShrinkageExtra = 1;
            alert('Approved CPL is ' + CPL_PER + ', pls get it unlocked from store..');
        }
    }
    else {
        if (parseFloat(CPLShrinkage) > parseFloat(Shrinkage)) {
            CPLShrinkageExtra = 1;
            alert('Approved shrinkage is ' + Shrinkage + ', pls get it unlocked from store..');
        }
    }

    AllCalculation(0);
    $("#DVExtraPer").dialog('close');


}
function AddActualExtraPerDetails() {

    var MatType = $("#HMatType").val();

    var selectedRowId = $("#DVExtraPer").data('CurrRowId');

    // $('#TxtCurrQty-' + selectedRowId).val(0);

    var CPL_PER = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'CPL_PER');
    var Shrinkage = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Shrinkage');
    var UOM = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'UOM');
    var ExtraPerchk = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraPerchk');
    var required_for = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'required_for');

    var SampleQty = ($('#TxtSampleQty').val() == '' ? '0' : $('#TxtSampleQty').val());
    var CPLShrinkage = ($('#TxtTowardsCPL').val() == '' ? '0' : $('#TxtTowardsCPL').val());
    var FabLayer = ($('#TxtTowardsFabLayer').val() == '' ? '0' : $('#TxtTowardsFabLayer').val());
    var ExtraCutting = ($('#TxtExtraCutting').val() == '' ? '0' : $('#TxtExtraCutting').val());


    var GreyProcess = $('#DDLFabricType').find('option:selected').val();

    var CPLRequired = $('#DDLcplrequired').find('option:selected').text();
    var ApprovalRemarks = $('#ddl_ApprovRemark').find('option:selected').text();
    var DebitParty = $('#DDLDebitPary').find('option:selected').val();
    var ExtraRemarks = $('#TxtRemarks').val();
    var ApproxRate = ($('#txtappoxrate').val() == '' ? '0' : $('#txtappoxrate').val());

    if (GreyProcess == 1) {
        if (required_for == "Cutting Order" || MatType == 'F') {

            if (SampleQty == 0 || SampleQty == '') {
                alert("Sampling Qty FIT/ PP Can't be Less Than Zero.");
                $("#TxtSampleQty").focus();
                return false;
            }

            if (UOM == 'KGS') {
                if (parseFloat(SampleQty) > 20) {
                    alert('Sampling Qty Can`t be Greater Than 20.');
                    $("#TxtSampleQty").focus();
                    return false;
                }
            }
            else if (parseFloat(SampleQty) > 100) {
                alert('Sampling Qty Can`t be Greater Than 100.');
                $("#TxtSampleQty").focus();
                return false;
            }

            var CPLShrinkageExtra = 0;

            var BreakupTotal = $("#LblTotCalExtra").text();

            if (BreakupTotal == '0') {
                alert('Please Enter Break up Qty!');
                return false;
            }

            if (parseFloat(CPLShrinkage) < 0) {
                alert('Towards CPL / Shrinkage (%) Can`t be Less Than Zero.');
                $("#TxtTowardsCPL").focus();
                return false;
            }


            if (parseFloat(CPLShrinkage) > 100) {
                alert('Towards CPL / Shrinkage (%) Can`t be Greater Than 100%.');
                $("#TxtTowardsCPL").focus();
                return false;
            }
            if (parseFloat(FabLayer) < 0) {
                alert('Towards Layer Wastage (%) Can`t be Less Than Zero.');
                $("#TxtTowardsFabLayer").focus();
                return false;
            }
            if (parseFloat(FabLayer) > 2) {
                alert('Towards Layer Wastage (%) Can`t be Greter Than 2%.');
                $("#TxtTowardsFabLayer").focus();
                return false;
            }
            if (parseFloat(ExtraCutting) < 0) {
                alert('Towards Extra Cutting (%) Can`t be Less Than Zero.');
                $("#TxtExtraCutting").focus();
                return false;
            }
        }
    }


    if (ApprovalRemarks == 'DEBIT') {
        if (DebitParty == '0') {
            alert('Please Select Debit Party !');
            $("#DDLDebitPary").focus();
            return false;
        }
    }
    //   if (parseFloat(ExtraCutting) > parseFloat(ExtraPerchk) || (parseFloat(CPLShrinkage) > parseFloat(CPL_PER) && CPLRequired.toUpperCase() == "YES")) {

    if (ApprovalRemarks.trim() == '' && $("#TblRemarks").is(":visible")) {
        alert('Please Select Approval Remarks !');
        return false;
    }


    //  }
    //  if ((parseFloat(ExtraCutting) > parseFloat(ExtraPerchk) || (parseFloat(CPLShrinkage) > parseFloat(CPL_PER) && CPLRequired.toUpperCase() == "YES"))) {

    if (ExtraRemarks == '' && $("#TblRemarks").is(":visible")) {
        alert('Please Enter Remarks !');
        $("#TxtRemarks").focus();
        return false;
    }

    if (parseFloat(ApproxRate) == 0 && $("#TblRemarks").is(":visible")) {
        alert('Approx Rate is Must !');
        $("#txtappoxrate").focus();
        return false;
    }
    //  }

    if (CPLRequired.toUpperCase() == "YES") {
        if (parseFloat(CPLShrinkage) > parseFloat(CPL_PER)) {
            CPLShrinkageExtra = 1;
            alert('Approved CPL is ' + CPL_PER + ', pls get it unlocked from store..');
        }
    }
    else {
        if (parseFloat(CPLShrinkage) > parseFloat(Shrinkage)) {
            CPLShrinkageExtra = 1;
            alert('Approved shrinkage is ' + Shrinkage + ', pls get it unlocked from store..');
        }
    }

    AllCalculation(0);
    CalGroupWiseTotal();
    $("#DVExtraPer").dialog('close');

}
function CurrQtyblur(RowNo, OldQty) {

    if ($('#TblRequisition').jqGrid('getCell', RowNo, 'FABRIC') != '') {
        GridRowClick(RowNo, 0);
        $("#TblEditPanel").show("slide", { direction: "left", align: "center" }, 500);
        $('#DvLiabilityFlash').show().stop().animate({ right: '0' }, 500);
    }
    else {
        $("#TblEditPanel").hide("slide", { direction: "left", align: "center" }, 500);
        $('#DvLiabilityFlash').hide().stop().animate({ right: '0' }, 500);
    }

}
function SaveValidation() {
    var ReqNo = $("#TxtReq_No").val();
    var ReqDate = $("#TxtReqDate").val();
    var POFrom = $("#DDLPOFrom").find('option:selected').val();
    var DelAt = $("#DDLDelAt").find('option:selected').val();
    var POCoordinator = $("#DDLPOCoordinator").find('option:selected').val();
    var authorizeBy = $("#DDLauthorizeBy").find('option:selected').val();
    var SupplierName = $("#DDLSupplierName").find('option:selected').val();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var MasterPO = $("#DDlMasterPO").find('option:selected').val();
    var MasterPOLength = $("#DDlMasterPO").find('option').length;
    var TextMasterPO = $("#TxtMasterPO").val();
    var idDetails = jQuery("#TblRequisition").getDataIDs();
    var ReqidDetails = jQuery("#TblRequisitionDetail").getDataIDs();

    if (ReqidDetails.length == 0) {
        alert('Detail Data loading  please wait a moment !');
        return false;
    }

    if (PurchaseType == 1) {
        if (SupplierName == '0') {
            alert('Please select supplier !');
            return false;
        }
    }

    var FabricContent = jQuery("#TblFabricContent").getDataIDs();
    if (FabricContent.length <= 0 && (FabricPurchaseType == 1 || FabricPurchaseType == 3)) {
        if ($('#BtnFabricContent').is(":visible")) {
            alert('Fabric Content Selection is Mandatory in Wash Care Label  Requisition. !');
            return false;
        }
        //    for (var j = 0; j < idDetails.length; j++) {
        //        var CurrRow = idDetails[j];
        //        var FabricID = $('#TblRequisition').jqGrid('getCell', CurrRow, 'FabricID');
        //        if (FabricID == 25) {
        //            alert('Fabric Content Selection is Mandatory in Wash Care Label  Requisition. !');
        //            return false;
        //        }                
        //    }
    }


    var MatType = $("#HMatType").val();

    for (var j = 0; j < idDetails.length; j++) {

        var CurrRowN = idDetails[j];


        var ReqDate = $('#TxtReqDate').val().replace('-', ' ').replace('-', ' ');

        var CurrRIHDate = '';
        var attrType = $('#TxtRIH-' + CurrRowN).attr('name');

        if (typeof attrType !== "undefined") {

            var CPL_PER = $('#TblRequisition').jqGrid('getCell', CurrRowN, 'CPL_PER');
            var ExtraPerchk = $('#TblRequisition').jqGrid('getCell', CurrRowN, 'ExtraPerchk');
            var ApproxRate = $('#TblRequisition').jqGrid('getCell', CurrRowN, 'ApproxRate');
            var PORaised = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRowN, 'PORaised'));

            var ThreadType = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRowN, 'ThreadType'));
            var Cut_WidthReq = $('#TblRequisition').jqGrid('getCell', CurrRowN, 'Cut_WidthReq');
            var FinActive = $('#TblRequisition').jqGrid('getCell', CurrRowN, 'FinActive');

            var totalQtyWithExtra = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRowN, 'BalQtyWithExtra'));
            var CurrQty = parseFloat($('#TxtCurrQty-' + CurrRowN).val() == '' ? '0' : $('#TxtCurrQty-' + CurrRowN).val());
            if (CurrQty > totalQtyWithExtra) {
                alert('Please check current Qty can`t be more than Total Bal. Qty. !');
                return false;
            }
            var Finwidth = ($('#TxtFinwidth-' + CurrRowN).val() == '' ? '0' : $('#TxtFinwidth-' + CurrRowN).val());

            var Mode = $("#HMode").val();
            // Remove  check by pawan sir and Dillip Ji
            //if (Mode == 1) {

            //    if (CurrQty < PORaised) {
            //        alert('PO  exists so you can`t Decrease  (' + PORaised + ' )');
            //        return false;
            //    }
            //}

            if (CurrQty > 200) {

                if (ThreadType == 0 || ThreadType == "") {
                    OpenThreadTypePOpup(CurrQty, CurrRowN);
                }
            }

            var FabricType = $('#DDLFabricType').find('option:selected').val();
            if (FabricType == 2) {

                var CurrExtra = $('#TxtExtraper-' + CurrRowN).val();

                if (parseFloat(CurrExtra) <= parseFloat(CPL_PER) || parseFloat(ApproxRate) > 0) {
                    // return;
                }
                else {
                    alert('Please check Extra detail !');
                    OpenExtraperPOpup(CurrRowN);
                    return false;
                }
            }


            var strDisable = '';
            if (FinActive == '1' && Cut_WidthReq != 'N' && FabricType == "1") {

                if (Finwidth == "" || Finwidth == "0") {
                    alert('Please enter Finish Width !');
                    return false;
                }
            }

            if (MatType == "A") {
                var CurrExtra = $('#TxtExtraper-' + CurrRowN).val();
                if (parseFloat(CurrExtra) <= parseFloat(ExtraPerchk) || parseFloat(ApproxRate) > 0) {

                }
                else {
                    alert('Please check Extra detail !');
                    OpenExtraperPOpup(CurrRowN);
                    return false;
                }

            }


            CurrRIHDate = $('#TxtRIH-' + CurrRowN).val().replace('-', ' ').replace('-', ' ');

            var BalQtyWithExtra = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRowN, 'BalQtyWithExtra'));
            var CurrQty = parseFloat($('#TxtCurrQty-' + CurrRowN).val().trim() == '' ? '0' : $('#TxtCurrQty-' + CurrRowN).val());

            if (CurrQty > BalQtyWithExtra) {
                alert('Current Qty. Can`t be greater than Total Bal. Qty !');
                return false;
            }

            if ($('#TxtCurrQty-' + CurrRowN).val().trim() == '') {
                alert('Current Qty. is not in well format !');
                return false;
            }


            ReqDate = new Date(ReqDate);
            //alert(CurrRIHDate)

            if (CurrRIHDate == "") {
                alert('RIH Date Can`t be blank !');
                return false;
            }

            CurrRIHDate = new Date(CurrRIHDate);

            if ((ReqDate - CurrRIHDate) >= 0) {
                alert('RIH Date Can`t be less than equal to Req Date !');
                return false;
            }
        }
    }


    if (ReqNo == '') {
        alert('Please check Req No can`t be blank !');
        return false;
    }

    if (ReqDate == '') {
        alert('Please check Req Date can`t be blank !');
        return false;
    }

    //if (POFrom == '0') {
    //    alert('Please Select PO From !');
    //    return false;
    //}

    //if (DelAt == '0') {
    //    alert('Please Select Delivery At !');
    //    return false;
    //}

    if (POCoordinator == '0') {
        alert('Please Select PO Coordinator !');
        return false;
    }

    var Status = $('#DDLStatus').find('option:selected').val();

    if (Status == 1) {

        if (authorizeBy == '0') {
            alert('Please Select Authorize By !');
            OpenReorderRemarks();
            return false;
        }
    }
    var Mode = $("#HMode").val();
    if (Mode == 0) {

        if (MasterPOLength > 1) {
            if (TextMasterPO == '' || TextMasterPO == '-Select-') {
                alert('Please Select Master Buyer PO !');
                return false;
            }
        }
    }

}
function CalExtraQty() {
    AllCalculation(1);


    //var MatType = $("#HMatType").val();

    //var CurrRow = 0;
    //var idDetails = jQuery("#TblRequisition").getDataIDs();

    //for (var i = 0; i < idDetails.length; i++) {

    //    CurrRow = idDetails[i];

    //    var SampleQty = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'SampFIT') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'SampFIT'));
    //    var CPLShrinkage = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLShrinkage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLShrinkage'));
    //    var FabLayer = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'LayerWastage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'LayerWastage'));
    //    var ExtraCutting = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraCutting') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraCutting'));



    //    var TotalExtra = 0;
    //    if (MatType == 'F') {
    //        var TotalExtra = parseInt(CPLShrinkage) + parseInt(FabLayer) + parseInt(ExtraCutting);
    //        $("#TxtExtraper-" + CurrRow).val(TotalExtra);
    //    }
    //    else {
    //        var TotalExtra = $("#TxtExtraper-" + CurrRow).val();
    //    }

    //    var CurrRowRound_Factor = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Round_Factor'));
    //    var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQty'));

    //    var WithExtraBalQty = CurrBalQty + ((CurrBalQty * TotalExtra) / 100) + parseFloat(SampleQty);


    //    var CurrRowRound_FactorMod = (CurrRowRound_Factor != 0 ? (CurrRowRound_Factor - (WithExtraBalQty % CurrRowRound_Factor)) : 0);
    //    WithExtraBalQty = WithExtraBalQty + CurrRowRound_FactorMod;

    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'CurrRowRound_FactorMod', CurrRowRound_FactorMod);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'BalQtyWithExtra', WithExtraBalQty.toFixed(3));

    //    //  $('#TblRequisition').jqGrid('setCell', CurrRow, 'Require_QtyWithExtra', WithExtraBalQty);

    //}

}
function CalActualExtraQty() {

    var MatType = $("#HMatType").val();

    var CurrRow = 0;
    var idDetails = jQuery("#TblRequisition").getDataIDs();

    for (var i = 0; i < idDetails.length; i++) {

        CurrRow = idDetails[i];

        var SampleQty = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'SampFIT') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'SampFIT'));
        var CPLShrinkage = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLShrinkage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'CPLShrinkage'));
        var FabLayer = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'LayerWastage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'LayerWastage'));
        var ExtraCutting = ($('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraCutting') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', CurrRow, 'ExtraCutting'));



        var TotalExtra = 0;
        if (MatType == 'F') {
            var TotalExtra = parseFloat(CPLShrinkage) + parseFloat(FabLayer) + parseFloat(ExtraCutting);
            $("#TxtExtraper-" + CurrRow).val(TotalExtra);
        }
        else {
            var TotalExtra = $("#TxtExtraper-" + CurrRow).val();
        }

        var CurrRowRound_Factor = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Round_Factor'));

        var CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Require_Qty'));
        var Alreadymade = parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'Alreadymade'));

        var WithExtraBalQty = (CurrBalQty + ((CurrBalQty * TotalExtra) / 100) + parseFloat(SampleQty)) - parseFloat(Alreadymade);


        var CurrRowRound_FactorMod = (CurrRowRound_Factor != 0 ? (CurrRowRound_Factor - (WithExtraBalQty % CurrRowRound_Factor)) : 0);
        WithExtraBalQty = WithExtraBalQty + CurrRowRound_FactorMod;

        $('#TblRequisition').jqGrid('setCell', CurrRow, 'CurrRowRound_FactorMod', CurrRowRound_FactorMod);
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'BalQtyWithExtra', WithExtraBalQty.toFixed(3));

        //  $('#TblRequisition').jqGrid('setCell', CurrRow, 'Require_QtyWithExtra', WithExtraBalQty);

    }

}
var CheckCount = 0;
var OldVal = 0
function QtyBlurEvent(OldValue, RowNo) {

    OpenThreadTypePOpup(OldValue, RowNo);

    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var FabricID = $('#TblRequisition').jqGrid('getCell', RowNo, 'FabricID');
    var PrintID = $('#TblRequisition').jqGrid('getCell', RowNo, 'PrintID');
    var ColourId = $('#TblRequisition').jqGrid('getCell', RowNo, 'ColourId');
    var QualityId = $('#TblRequisition').jqGrid('getCell', RowNo, 'QualityId');
    var Process = $('#TblRequisition').jqGrid('getCell', RowNo, 'Process');
    var UnitId = $('#TblRequisition').jqGrid('getCell', RowNo, 'UnitId');

    var CurrQty = parseFloat(($("#TxtCurrQty-" + RowNo).val().trim() == '' ? '0' : $("#TxtCurrQty-" + RowNo).val()));

    if (CurrQty > 0) {
        $('#DvLiabilityFlash').data('FlashCurrRow', RowNo);
        BindFlashLiability(3, 2, Compcode, 1019, MatType, FabricID, PrintID, ColourId, QualityId, Process, UnitId, 1);
    }

    if (CheckCount > 0)
        return;

    if (CheckCount == 0)
        OldVal = OldValue;

    CheckCount += 1;

    var Mode = $("#HMode").val();
    var MatType = $("#HMatType").val();

    if (Mode == 1) {

        var PORaised = parseFloat($('#TblRequisition').jqGrid('getCell', RowNo, 'PORaised'));
        var MainReqCount = parseFloat($('#TblRequisition').jqGrid('getCell', RowNo, 'MainReqCount'));
        var purchase_type = $('#TblRequisition').jqGrid('getCell', RowNo, 'purchase_type');
        if (MatType == 'F') {

            if (MainReqCount > 0 && CurrQty == 0) {
                alert('Sub Process Requisition Generated Against This Requisition. ! Can Not Delete Requisition.');
                $("#TxtCurrQty-" + RowNo).val(OldVal);
                return false;
            }
        }



        if (PORaised != 0) {
            // if (MatType == 'F') {
            if ((OldValue > CurrQty)) {

                if (CurrQty < PORaised) {
                    alert('PO  exists so you can`t Decrease  (' + PORaised + ' )');

                    $("#TxtCurrQty-" + RowNo).val(PORaised);
                    $("#TxtRIH-" + RowNo).focus();
                    //ItemChange(RowNo);
                    return false;
                }
            }
            //}
            else if (purchase_type != 'Local' && MatType == 'A') {
                alert('PO  exists so you can`t Modify it !');
                $("#TxtCurrQty-" + RowNo).val(OldVal);
                $("#TxtRIH-" + RowNo).focus();
                CheckCount = 0;
                // ItemChange(RowNo);
                return false;

            }
        }
        //  ItemChange(RowNo);
    }

}
function CheckPOExists(OldValue, RowNo) {

    var Mode = $("#HMode").val();
    var MatType = $("#HMatType").val();

    if (Mode == 1) {

        var CurrQty = parseFloat($("#TxtCurrQty-" + RowNo).val());
        var PORaised = parseFloat($('#TblRequisition').jqGrid('getCell', RowNo, 'PORaised'));

        if (PORaised != 0) {
            if (MatType == 'F') {

                if (CurrQty < PORaised) {
                    alert('PO  exists so you can`t Decrease  (' + PORaised + ' )');

                    $("#TxtCurrQty-" + RowNo).val(PORaised);
                    $("#TxtRIH-" + RowNo).focus();
                    return false;
                }
            }
            else {
                alert('PO  exists so you can`t Modify it !');
                $("#TxtCurrQty-" + RowNo).val(OldVal);
                $("#TxtRIH-" + RowNo).focus();
                return false;

            }
        }

    }

}
function PrintReport(ReqNo) {

    var radioValue = $("input[name='Prinradio']:checked").val();

    // var ReqNo = $('#TxtPrintReqNo').val();
    var MatType = $("#HMatType").val();
    var LoginCompCode = $("#HCompcode").val();
    var URl = "";
    if (MatType == "F")
        URl = "/Reports/PrintReport.aspx?ChallanNo=" + ReqNo + "&MatType=" + MatType + "&Compcode=" + LoginCompCode + "&ReportName=ReqFab&Option=1&RepType=" + radioValue + "";
    else
        URl = "/Reports/PrintReport.aspx?ChallanNo=" + ReqNo + "&MatType=" + MatType + "&Compcode=" + LoginCompCode + "&ReportName=ReqAcc&Option=1&RepType=" + radioValue + "";

    window.open(URl, "popUpWindow" + ReqNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    return false;

}
function CheckRequisitionLock(ReqNo, Type) {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();

    //var result = false;
    //$.ajax({
    //    type: "GET",
    //    url: URL + "/CheckReqLock",
    //    data: { Compcode: JSON.stringify(Compcode), ReqNo: JSON.stringify(ReqNo), MatType: JSON.stringify(MatType) },
    //    dataType: "json",
    //    //line added to get ajax response in sync
    //    async: false,
    //    success: function (data) {
    //        //line added to save ajax response in var result
    //        result = data;
    //    },
    //    error: function () {
    //        alert('Error occured');
    //    }
    //});
    ////line added to return ajax response
    //return result;

    var result = true;

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckReqLock",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode), ReqNo: JSON.stringify(ReqNo), MatType: JSON.stringify(MatType) },
            dataType: "json",
            async: false,
            success: function (response) {

                if (response.d != '') {
                    result = false;
                    if (Type == 0)
                        alert(response.d);
                    return;

                }
                else
                    result = true;
                // else {
                //PrintReport(ReqNo);
                //   location.reload();
                // }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    // alert(result)

    return result;

}
function BindFabricContent() {
    var Compcode = $("#HCompcode").val();
    var ReqNo = $("#TxtReq_No").val();
    var Mode = $("#HMode").val();
    var StyleIds = $("#HSelAllStyle").val();
    var mvRepeat_Style = GetValue("DvRepatStyle");

    $('#TblFabricContent').jqGrid('GridUnload');
    $("#TblFabricContent").jqGrid({
        url: URL + "/BindFabricContent",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, ReqNo: ReqNo, Mode: Mode, StyleIds: StyleIds, mvRepeat_Style: mvRepeat_Style
        },
        colNames: ['Fabric', 'Content %', '', 'Fab_Desc', 'GSM', 'Style', 'RefNo', 'LNo', 'Repeat_Style'],

        colModel: [
            { name: 'FABRIC', index: 'FABRIC', align: 'center', width: 150, formatter: DDLFabricContent },
            { name: 'Content_Per', index: 'Content_Per', align: 'center', width: 60, formatter: TxtContentPer },
            { name: 'FabricId', index: 'FabricId', align: 'Left', width: 1, hidden: true },
            { name: 'Fab_Desc', index: 'Fab_Desc', align: 'Left', width: 400, formatter: TxtFab_Desc },
            { name: 'GSM', index: 'GSM', align: 'Left', width: 120, formatter: TxtGSM },
            { name: 'Style', index: 'Style', align: 'Left', width: 1, hidden: true },
            { name: 'RefNo', index: 'RefNo', align: 'Left', width: 1, hidden: true },
            { name: 'LNo', index: 'LNo', align: 'Left', width: 1, hidden: true },
            { name: 'Repeat_Style', index: 'Repeat_Style', align: 'Left', width: 1, hidden: true },
        ],

        rowNum: 50,
        height: 250,
        width: 700,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {

            if (ContentBind == 0) {
                BindContentFabric();

                setTimeout(function () {
                    var idDetails = jQuery("#TblFabricContent").getDataIDs();

                    for (var j = 0; j < idDetails.length; j++) {
                        var CurrRow = idDetails[j];
                        var FabricId = $('#TblFabricContent').jqGrid('getCell', CurrRow, 'FabricId');
                        $('#DDLFabricContent-' + CurrRow).val(FabricId).find('option:selected');

                        var Repeat_Style = $('#TblFabricContent').jqGrid('getCell', CurrRow, 'Repeat_Style');

                        if (Repeat_Style != "") {
                            $("#lblRepeatStyle").show();
                            $("#DvRepatStyle").show();

                            if (Mode != "0") {
                                $('#DvRepatStyle').jqxComboBox('val', Repeat_Style);
                            }
                        }
                        else {
                            $("#lblRepeatStyle").hide();
                            $("#DvRepatStyle").hide();
                        }
                    }
                }, 200);

                ContentBind += 1;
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
        },
    });

}
function DDLFabricContent(cellvalue, options, rowObject) {
    var disabled = FabricPurchaseType == 1 ? 'disabled = "disabled"' : "";
    return '<select id="DDLFabricContent-' + options.rowId + '" class="DDlContent" ' + disabled + '  style="width:100%;"><option value="0">-Select-</option> </select>';
}
function TxtContentPer(cellvalue, options, rowObject) {
    var disabled = FabricPurchaseType == 1 ? 'disabled = "disabled"' : "";
    return '<input type="text" id="TxtContentPer-' + options.rowId + '" style="text-align:right" ' + disabled + '    class="txtCss" value="' + rowObject.Content_Per + '" onkeypress="return restrictInput(this, event, integerOnly);"   onkeyup="CheckContentQty(' + options.rowId + ');"  >';
}
function TxtFab_Desc(cellvalue, options, rowObject) {
    var disabled = FabricPurchaseType == 1 ? 'disabled = "disabled"' : "";
    return '<input type="text" id="TxtFab_Desc-' + options.rowId + '" style="text-align:left;width:100%;"  ' + disabled + '   class="txtCss" value="' + rowObject.Fab_Desc + '"  >';
}
function TxtGSM(cellvalue, options, rowObject) {
    var disabled = FabricPurchaseType == 1 ? 'disabled = "disabled"' : "";
    return '<input type="text" id="TxtGSM-' + options.rowId + '" style="text-align:left;width:100%;" ' + disabled + '    class="txtCss" value="' + rowObject.GSM + '"  >';
}

function BindContentFabric() {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindContentFabric",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            success: function (response) {
                $(".DDlContent").html('');
                $('.DDlContent').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('.DDlContent').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function GetPoTagData(AddRow) {

    var idDetails = jQuery("#TblTagPOList").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    var j = 0;

    for (j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        if ($('#ckb-' + CurrRow).prop('checked')) {
            GridJdata[Arrindex] = {
                "EDP_NUMBER": $('#TblTagPOList').jqGrid('getCell', CurrRow, 'EDP_NUMBER')
                , "PONUMBER": $('#TblTagPOList').jqGrid('getCell', CurrRow, 'PONUMBER')
                , "StyleId": $('#TblTagPOList').jqGrid('getCell', CurrRow, 'StyleID')
            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}


function GetContentData(AddRow) {

    var idDetails = jQuery("#TblFabricContent").getDataIDs();

    var GridJdata = new Array();
    var Arrindex = 0;
    var j = 0;

    for (j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        GridJdata[Arrindex] = {

            "FABRIC": $('#DDLFabricContent-' + CurrRow).find('option:selected').text()
            , "Content_Per": $('#TxtContentPer-' + CurrRow).val()
            , "FabricId": $('#DDLFabricContent-' + CurrRow).find('option:selected').val()
            , "Fab_Desc": $('#TxtFab_Desc-' + CurrRow).val()
            , "GSM": $('#TxtGSM-' + CurrRow).val()
            , "Style": $('#TblFabricContent').jqGrid('getCell', CurrRow, 'Style')
            , "RefNo": $('#TblFabricContent').jqGrid('getCell', CurrRow, 'RefNo')
            , "LNo": $('#TblFabricContent').jqGrid('getCell', CurrRow, 'LNo')
            , "Repeat_Style": $('#TblFabricContent').jqGrid('getCell', CurrRow, 'Repeat_Style')
        }
        Arrindex += 1;
    }

    if (AddRow == 1) {
        Arrindex += 1;
        GridJdata[j] = {
            "FABRIC": ''
            , "Content_Per": 100
            , "FabricId": 0
            , "Fab_Desc": ""
            , "GSM": ""
            , "Style": ""
            , "RefNo": "0"
            , "LNo": "0"
            , "Repeat_Style": ""
        }
    }
    return GridJdata;
}


function CheckContentQty(CurrRowno) {

    var idDetails = jQuery("#TblFabricContent").getDataIDs();

    var j = 0;
    var TotalContentPer = 0;
    for (j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        if (CurrRowno != CurrRow)
            TotalContentPer += parseFloat($('#TxtContentPer-' + CurrRow).val());
    }


    TotalContentPer += parseFloat(($("#TxtContentPer-" + CurrRowno).val() == '' ? '0' : $("#TxtContentPer-" + CurrRowno).val()));
    if (TotalContentPer > 100) {
        alert('Can`t enter more than 100 ! ( ' + TotalContentPer + ' )');
        $("#TxtContentPer-" + CurrRowno).val(0);
        return false;
    }

}
function changeProcessEdp() {
    if ($('#FldSetEDPNO').is(":visible")) {
        // $('#LblEDPProcess').text('EDP');
        $('#FldSetEDPNO').hide();
        $('#FldSetProcess').show();
    }
    else {
        //   $('#LblEDPProcess').text('PROCESS');
        $('#FldSetEDPNO').show();
        $('#FldSetProcess').hide();
    }
}
function BindSupplier() {
    var MatType = $("#HMatType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSupplier",
            contentType: "application/json; charset=utf-8",
            data: { MatType: JSON.stringify(MatType) },
            dataType: "json",
            success: function (response) {

                $("#DDLSupplierName").html('');
                $('#DDLSupplierName').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLSupplierName').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function OpenPrintCriteria() {
    var CurrReqNO = $('#TxtReq_No').val();
    $('#TxtPrintReqNo').val(CurrReqNO);
    $('#TxtTOPrintReqNo').val(CurrReqNO);

    var MatType = $("#HMatType").val();

    var Setwidth = 650;

    if (MatType == "F") {
        $("#TrFabric").show();
        $("#TrAccessory").hide();
        $("#RdFabNormal").prop("checked", true);
    }
    else {
        $("#TrFabric").hide();
        $("#TrAccessory").show();
        $("#RdAccNormal").prop("checked", true);
    }

    $('#ChkStyleWisePrint').prop('checked', false);
    $('#TblStyleWise').css('display', 'none');

    $("#DvReportDialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        width: Setwidth,
        height: 200,
        position: ['center', 'center'],
        title: 'Print Requisition',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function ResetPage() {

    var MatType = $("#HMatType").val();
    $("#HMode").val(0);

    if (MatType == 'F') {
        $("#LblMainheader").text('Fabric Requisition');
        $("#txt_Item").attr('placeholder', 'SEARCH BY FABRIC');
        $("#txt_QualitySize").attr('placeholder', 'SEARCH BY QUALITY');
        $("#txt_PrintType").attr('placeholder', 'SEARCH BY PRINT');
        $("#LblItemDetail").text('Fabric Detail ');
        $("#LblItemHead").text('Fabric/UOM ');
        $("#LblPrintTypeHead").text('Print');
        $("#LblQualitySizeHead").text('Quality/ Cuttable Width/GreyW. ');
        $("#LblFabricTypeHead").text('Fabric Type');
        $("#tblExpand").show();

    }
    else if (MatType == 'A') {
        $("#LblMainheader").text('Accessory Requisition');
        $("#txt_Item").attr('placeholder', 'SEARCH BY ACCESSORY');
        $("#txt_QualitySize").attr('placeholder', 'SEARCH BY SIZE');
        $("#txt_PrintType").attr('placeholder', 'SEARCH BY TYPE');
        $("#LblItemDetail").text('Accessory Detail ');
        $("#LblItemHead").text('Accessory/UOM ');
        $("#LblPrintTypeHead").text('Type');
        $("#LblQualitySizeHead").text('Size');
        $("#LblFabricTypeHead").text('Accessory Type');
        $("#tblExpand").hide();

    }

    $('#TxtReqDate').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");

    //  BindPOCoordinator(0);



    BindBuyer();
    GenerateReqNo();
    BindSupplier();
    $('#DDLPOFrom').val(0).find('option:selected');
    //   BindPOFrom();
    BindAuthorizedBy(0);
    BindApprovRemark();
    BindDebitParty();

    $('#DDLPOCoordinator').val(0).find('option:selected');

    //  BindPOCoordinator(0);

    $('#txt_Buyer').val('');
    $('#txt_Style').val('');
    $('#txt_KeyNumber').val('');
    $('#txt_EDPNumber').val('');
    $('#txt_Process').val('');
    $('#txt_Item').val('');
    $('#txt_QualitySize').val('');
    $('#txt_PrintType').val('');
    $('#txt_Colour').val('');


    $('#cbAll_Style').prop('checked', false);
    CheckStyle(1);

    $("#cbAll_KeyNumber").prop('checked', false);
    CheckKeyNumber(1);

    $("#cbAll_EDPNumber").prop('checked', false);
    CheckEDPNumber(1);

    $("#cbAll_Process").prop('checked', false);
    CheckProcess(1);

    $("#cbAll_Item").prop('checked', false);
    CheckItem(1);

    $("#cbAll_PrintType").prop('checked', false);
    CheckPrint(1);

    $("#cbAll_Colour").prop('checked', false);
    CheckColour(1);

    $("#cbAll_QualitySize").prop('checked', false);
    CheckQuality(1);



    $('#TxtMasterPODate').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");

    if ($("#cb1").prop('checked') == true) {
        $("#cb1").prop('checked', false);
        $("#cb2").prop('checked', true);
        $("#cb2").attr('disabled', false);

    }
    else {
        $("#cb1").prop('checked', true);
        $("#cb2").prop('disabled', false);
    }




    BindGridCount = 0;
    $("#FilterArea").slideDown();
    $("#TblGridArea").slideUp();
    $("#TblEditPanel").hide();

    BindGridDetail();
    BindGrid();
    BindMasterPO();
    BindRepeatStyle();
}
function AllCalculation(Type) {
    var SampleQty = 0;
    var CPLShrinkage = 0;
    var FabLayer = 0;
    var ExtraCutting = 0;
    var CPLRequired = '';
    var ApprovalRemarks = '';
    var ExtraRemarks = '';
    var ApproxRate = 0;
    var DebitParty = '';
    var ExtraPer = 0;
    var Mode = $("#HMode").val();

    var selectedRowId = $("#DVExtraPer").data('CurrRowId');
    var MatType = $("#HMatType").val();

    GreyProcess = $('#DDLFabricType').find('option:selected').val();

    if (Type == 0) {

        SampleQty = ($('#TxtSampleQty').val() == '' ? '0' : $('#TxtSampleQty').val());
        CPLShrinkage = ($('#TxtTowardsCPL').val() == '' ? '0' : $('#TxtTowardsCPL').val());
        FabLayer = ($('#TxtTowardsFabLayer').val() == '' ? '0' : $('#TxtTowardsFabLayer').val());
        ExtraCutting = ($('#TxtExtraCutting').val() == '' ? '0' : $('#TxtExtraCutting').val());

        CPLRequired = $('#DDLcplrequired').find('option:selected').text();
        ApprovalRemarks = $('#ddl_ApprovRemark').find('option:selected').text();
        DebitParty = $('#DDLDebitPary').find('option:selected').val();
        ExtraRemarks = $('#TxtRemarks').val();
        ApproxRate = ($('#txtappoxrate').val() == '' ? '0' : $('#txtappoxrate').val());

        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'SampFIT', SampleQty);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'CPLShrinkage', CPLShrinkage);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'LayerWastage', FabLayer);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'ExtraCutting', ExtraCutting);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'CPLrequired', CPLRequired);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'ApprovalRemarks', ApprovalRemarks);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'ExtraRemarks', ExtraRemarks);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'ApproxRate', ApproxRate);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'DebitParty', DebitParty);
    }
    else {
        SampleQty = ($('#TblRequisition').jqGrid('getCell', selectedRowId, 'SampFIT') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', selectedRowId, 'SampFIT'));
        CPLShrinkage = ($('#TblRequisition').jqGrid('getCell', selectedRowId, 'CPLShrinkage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', selectedRowId, 'CPLShrinkage'));
        FabLayer = ($('#TblRequisition').jqGrid('getCell', selectedRowId, 'LayerWastage') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', selectedRowId, 'LayerWastage'));
        ExtraCutting = ($('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraCutting') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraCutting'));
        CPLRequired = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'CPLrequired');
        ApprovalRemarks = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ApprovalRemarks');
        ExtraRemarks = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ExtraRemarks');
        ApproxRate = ($('#TblRequisition').jqGrid('getCell', selectedRowId, 'ApproxRate') == '' ? '0' : $('#TblRequisition').jqGrid('getCell', selectedRowId, 'ApproxRate'));
        DebitParty = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'DebitParty');

        $('#TxtSampleQty').val(SampleQty);
        $('#TxtTowardsCPL').val(CPLShrinkage);
        $('#TxtTowardsFabLayer').val(FabLayer);
        $('#TxtExtraCutting').val(ExtraCutting);
        $('#DDLcplrequired').val(CPLRequired).find('option:selected').text();
        $('#ddl_ApprovRemark').filter("[text='" + ApprovalRemarks + "']").attr("selected", "selected");

        $('#ddl_ApprovRemark').val(ApprovalRemarks).find('option:selected').text();
        $('#DDLDebitPary').val(DebitParty).find('option:selected').val();
        $('#TxtRemarks').val(ExtraRemarks);
        $('#txtappoxrate').val(ApproxRate);

    }

    var TotalExtra = 0;

    if (MatType == 'F') {
        var TotalExtra = parseFloat(CPLShrinkage) + parseFloat(FabLayer) + parseFloat(ExtraCutting);
        if (GreyProcess == 1) {
            $("#TxtExtraper-" + selectedRowId).val(TotalExtra);
        }
        else {
            TotalExtra = $("#TxtExtraper-" + selectedRowId).val();
        }
    }
    else {
        TotalExtra = $("#TxtExtraper-" + selectedRowId).val();
    }
    var ReqStatus = $('#DDLStatus').find('option:selected').val();

    var CurrRowRound_Factor = parseFloat($('#TblRequisition').jqGrid('getCell', selectedRowId, 'Round_Factor'));


    var CurrBalQty = 0;

    CurrBalQty = parseFloat($('#TblRequisition').jqGrid('getCell', selectedRowId, 'Require_Qty'));

    var Alreadymade = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Alreadymade');

    var TotalRequierment = (CurrBalQty + ((CurrBalQty * TotalExtra) / 100) + parseFloat(SampleQty));

    var WithExtraBalQty = (CurrBalQty + ((CurrBalQty * TotalExtra) / 100) + parseFloat(SampleQty)) - parseFloat(Alreadymade);

    if (WithExtraBalQty < 0)
        WithExtraBalQty = 0;

    var CurrRowRound_FactorMod = 0;
    var ModOFVal = (WithExtraBalQty % CurrRowRound_Factor);

    if (ModOFVal > 0)
        CurrRowRound_FactorMod = (CurrRowRound_Factor != 0 ? (CurrRowRound_Factor - ModOFVal) : 0);

    if (WithExtraBalQty > 0) {
        WithExtraBalQty = WithExtraBalQty + CurrRowRound_FactorMod;
        TotalRequierment = TotalRequierment + CurrRowRound_FactorMod;
    }

    $('#TblRequisition').jqGrid('setCell', selectedRowId, 'CurrRowRound_FactorMod', CurrRowRound_FactorMod);
    $('#TblRequisition').jqGrid('setCell', selectedRowId, 'BalQtyWithExtra', WithExtraBalQty.toFixed(3));

    var PORaised = parseFloat($('#TblRequisition').jqGrid('getCell', selectedRowId, 'PORaised'));

    var CurrQty = ($('#TxtCurrQty-' + selectedRowId).val() == '' ? '0' : $('#TxtCurrQty-' + selectedRowId).val());
    if (PORaised <= 0) {

        if (CurrQty > parseFloat(WithExtraBalQty)) {
            $('#TxtCurrQty-' + selectedRowId).val(WithExtraBalQty);
        }
    }

    var idSummary = jQuery("#TblRequisition").getDataIDs();
    var idDetails = jQuery("#TblRequisitionDetail").getDataIDs();

    var ItemWiseGroupUniqueId = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'GroupUniqueId');
    var SummaryBOQty = parseFloat($('#TblRequisition').jqGrid('getCell', selectedRowId, 'BOQty'));

    $("#lbltotReq").text(TotalRequierment.toFixed(3));
    $('#lblReqBal').text(WithExtraBalQty.toFixed(3));

    var FinalCurrQtyG = parseFloat($('#TxtCurrQty-' + selectedRowId).val() == '' ? '0' : $('#TxtCurrQty-' + selectedRowId).val());

    var TotalSampleQty = 0;
    for (var k = 0; k < idDetails.length; k++) {
        var DetaiItemRow = idDetails[k];
        var DetailGroupUniqueId = $('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'GroupUniqueId');

        if (ItemWiseGroupUniqueId == DetailGroupUniqueId) {

            var DetBOQty = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'BOQty'));
            var ProDataPer = (DetBOQty * 100) / SummaryBOQty;

            var DetSampleQty = (parseFloat(SampleQty) * ProDataPer) / 100;

            TotalSampleQty += DetSampleQty.toFixed(3);

            if (Type == 0) {

                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'SampFIT', DetSampleQty.toFixed(3));
                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'CPLShrinkage', CPLShrinkage);
                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'LayerWastage', FabLayer);
                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'ExtraCutting', ExtraCutting);
                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'CPLrequired', CPLRequired);
                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'ApprovalRemarks', ApprovalRemarks);
                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'ExtraRemarks', ExtraRemarks);
                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'ApproxRate', ApproxRate);
                $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'DebitParty', DebitParty);
            }
            var CurrDetRoundFactor = $('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Round_Factor');

            $("#TxtExtraperDetail-" + DetaiItemRow).val(TotalExtra);

            var CurrBalDetQty = 0;

            CurrBalDetQty = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Require_Qty'));

            var Alreadymade = parseFloat($('#TblRequisitionDetail').jqGrid('getCell', DetaiItemRow, 'Alreadymade'));


            var WithExtraBalQtyDet = (CurrBalDetQty + ((CurrBalDetQty * TotalExtra) / 100) + parseFloat(SampleQty)) - Alreadymade;
            var CurrDetRoundFactorModdet = 0;

            var ModOFValDet = (WithExtraBalQtyDet % CurrRowRound_Factor);

            if (ModOFVal > 0)
                CurrDetRoundFactorModdet = (CurrDetRoundFactor != 0 ? (CurrDetRoundFactor - (WithExtraBalQtyDet % CurrDetRoundFactor)) : 0);

            WithExtraBalQtyDet = WithExtraBalQtyDet + CurrDetRoundFactorModdet;

            $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow, 'BalQtyWithExtra', WithExtraBalQtyDet);

            if (WithExtraBalQtyDet > 0 && FinalCurrQtyG > 0) {
                if (FinalCurrQtyG <= parseFloat(WithExtraBalQtyDet)) {
                    $('#TxtCurrQtyDetail-' + DetaiItemRow).val(FinalCurrQtyG);
                    FinalCurrQtyG = 0;
                }
                else {
                    $('#TxtCurrQtyDetail-' + DetaiItemRow).val(WithExtraBalQtyDet);
                    FinalCurrQtyG -= parseFloat(WithExtraBalQtyDet);
                }
            } else {
                $('#TxtCurrQtyDetail-' + DetaiItemRow).val(0);
            }
        }

        //  else {
        //  var RemBal = parseFloat(SampleQty) - parseFloat(TotalSampleQty);

        ////   $('#TblRequisitionDetail').jqGrid('setCell', DetaiItemRow - 1, 'SampFIT', (DetSampleQty + RemBal).toFixed(3));
        //   TotalSampleQty = 0;
        // }

    }


}
function CheckRIH(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#TblRequisition").getDataIDs();

    var RIHDate = "";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var CurrRIHDate = '';
        var attrType = $('#TxtRIH-' + CurrRow).attr('name');

        if (typeof attrType !== "undefined") {

            if (CurrRow == 1)
                RIHDate = $('#TxtRIH-' + CurrRow).val();

            $('#TxtRIH-' + CurrRow).val(RIHDate);

        }


    }
}
function CheckCurrQty(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#TblRequisition").getDataIDs();

    var CurrQty = "0";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var cutting_avg = $('#TblRequisition').jqGrid('getCell', CurrRow, 'cutting_avg');

        CurrQty = $('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQtyWithExtra');
        $('#TxtCurrQty-' + CurrRow).val(CurrQty);

        if (cutting_avg.indexOf('Total') > -1) {

        }
        else {
            ItemChange(CurrRow);

        }

        //else {
        //    GroupItemChange(CurrRow);
        //}
    }
}
function CheckExtraPer(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#TblRequisition").getDataIDs();

    var CurrQty = "0";
    var FirstExtraQty = $('#TxtExtraper-1').val();

    var SampleQty = $('#TblRequisition').jqGrid('getCell', 1, 'SampFIT');
    var CPLShrinkage = $('#TblRequisition').jqGrid('getCell', 1, 'CPLShrinkage');
    var FabLayer = $('#TblRequisition').jqGrid('getCell', 1, 'LayerWastage');
    var ExtraCutting = $('#TblRequisition').jqGrid('getCell', 1, 'ExtraCutting');
    var CPLRequired = $('#TblRequisition').jqGrid('getCell', 1, 'CPLrequired');
    var ApprovalRemarks = $('#TblRequisition').jqGrid('getCell', 1, 'ApprovalRemarks');
    var ExtraRemarks = $('#TblRequisition').jqGrid('getCell', 1, 'ExtraRemarks');
    var ApproxRate = $('#TblRequisition').jqGrid('getCell', 1, 'ApproxRate');
    var DebitParty = $('#TblRequisition').jqGrid('getCell', 1, 'DebitParty');

    var CurrRow = 1;

    var cutting_avg = $('#TblRequisition').jqGrid('getCell', CurrRow, 'cutting_avg');
    //$('#TxtExtraper-' + CurrRow).val(FirstExtraQty);

    $('#TblRequisition').jqGrid('setCell', CurrRow, 'SampFIT', SampleQty);
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'CPLShrinkage', CPLShrinkage);
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'LayerWastage', FabLayer);
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'ExtraCutting', ExtraCutting);
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'CPLrequired', CPLRequired);
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'ApprovalRemarks', ApprovalRemarks);
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'ExtraRemarks', ExtraRemarks);
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'ApproxRate', ApproxRate);
    $('#TblRequisition').jqGrid('setCell', CurrRow, 'DebitParty', DebitParty);

    $("#DVExtraPer").data('CurrRowId', CurrRow);
    ReplicateExtraDetail();


    //for (var j = 1; j < idDetails.length; j++) {
    //    var CurrRow = idDetails[j];
    //    var cutting_avg = $('#TblRequisition').jqGrid('getCell', CurrRow, 'cutting_avg');
    //    $('#TxtExtraper-' + CurrRow).val(FirstExtraQty);

    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'SampFIT', SampleQty);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'CPLShrinkage', CPLShrinkage);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'LayerWastage', FabLayer);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'ExtraCutting', ExtraCutting);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'CPLrequired', CPLRequired);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'ApprovalRemarks', ApprovalRemarks);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'ExtraRemarks', ExtraRemarks);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'ApproxRate', ApproxRate);
    //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'DebitParty', DebitParty);
    //    if (cutting_avg.indexOf('Total') > -1) {

    //    }
    //    else {
    //        //     ExtraQtyChange(CurrRow);
    //        $("#DVExtraPer").data('CurrRowId', CurrRow);
    //        ReplicateExtraDetail();

    //    }

    //}

    $("#DVExtraPer").data('CurrRowId', 0);

}
function CheckManualRequisition() {

    var Req_No = $("#TxtReq_No").val();
    var Req_Date = $("#TxtReqDate").val();
    var ReqType = $("#LblReqno").text();
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Mode = $("#HMode").val();
    var BuyerId = $("#HSelAllBuyer").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckRequisition",
            contentType: "application/json; charset=utf-8",
            data: {
                Req_No: JSON.stringify(Req_No), ReqType: JSON.stringify(ReqType), Compcode: JSON.stringify(Compcode), Req_Date: JSON.stringify(Req_Date)
                , MatType: JSON.stringify(MatType), BuyerId: JSON.stringify(BuyerId)
            },
            dataType: "json",
            success: function (response) {
                var RetData = response.d;

                var RetArr = RetData.split('$');
                Retval = RetArr[0];

                if (Retval != '') {

                    // alert(Retval);
                    if (RetArr[2] == 1) {
                        ConfirmDialog("Req#(" + Req_No + ") already exists. do you want merge with same", RetArr[1]);
                        CheckReq = true;
                    }
                    else {
                        alert(Retval);
                        CheckReq = false;
                    }

                }
                else {
                    if (RetArr[1] != "" && RetArr[1] != Req_Date) {
                        alert('Selected Date is Holiday !');

                        $('#TxtReqDate').val(RetArr[1]);
                    }

                    CheckReq = true;
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }


        });


}
function CalGroupWiseTotal() {
    var CurrItem = "";
    var CheckItem = "";
    var TotalGroupItem = 0;
    var TotalGroupCurrQty = 0;
    var idDetails = jQuery("#TblRequisition").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var cutting_avg = $('#TblRequisition').jqGrid('getCell', CurrRow, 'cutting_avg');
        var STYLENO = $('#TblRequisition').jqGrid('getCell', CurrRow, 'STYLENO');
        var Item = $('#TblRequisition').jqGrid('getCell', CurrRow, 'Item');

        var NewUniqueName = STYLENO + Item;
        CurrItem = NewUniqueName;

        if (j != 0 && CheckItem != CurrItem && cutting_avg.indexOf('Total') > -1) {
            $('#TblRequisition').jqGrid('setCell', CurrRow, 'BalQtyWithExtra', TotalGroupItem.toFixed(3));
            $('#TxtCurrQty-' + CurrRow).val(TotalGroupCurrQty);

            TotalGroupItem = 0;
            TotalGroupCurrQty = 0;

        }
        else {
            CheckItem = CurrItem;
            TotalGroupItem += parseFloat($('#TblRequisition').jqGrid('getCell', CurrRow, 'BalQtyWithExtra'));
            TotalGroupCurrQty += parseFloat($('#TxtCurrQty-' + CurrRow).val().trim() == '' ? '0' : $('#TxtCurrQty-' + CurrRow).val())


        }

    }
}
function ReplicateExtraDetail() {

    var PoppROwid = $("#DVExtraPer").data('CurrRowId');

    var SampleQty = 0;
    var CPLShrinkage = 0;
    var FabLayer = 0;
    var ExtraCutting = 0;
    var CPLRequired = '';
    var ApprovalRemarks = '';
    var ExtraRemarks = '';
    var ApproxRate = 0;
    var DebitParty = '';
    var ExtraPer = 0;

    var CurrItem = "";
    var CheckItem = "";
    var TotalGroupItem = 0;

    SampleQty = ($('#TxtSampleQty').val() == '' ? '0' : $('#TxtSampleQty').val());
    CPLShrinkage = ($('#TxtTowardsCPL').val() == '' ? '0' : $('#TxtTowardsCPL').val());
    FabLayer = ($('#TxtTowardsFabLayer').val() == '' ? '0' : $('#TxtTowardsFabLayer').val());
    ExtraCutting = ($('#TxtExtraCutting').val() == '' ? '0' : $('#TxtExtraCutting').val());

    CPLRequired = $('#DDLcplrequired').find('option:selected').text();
    ApprovalRemarks = $('#ddl_ApprovRemark').find('option:selected').text();
    DebitParty = $('#DDLDebitPary').find('option:selected').val();
    ExtraRemarks = $('#TxtRemarks').val();
    ApproxRate = ($('#txtappoxrate').val() == '' ? '0' : $('#txtappoxrate').val());

    var idSummary = jQuery("#TblRequisition").getDataIDs();


    var ReplicateCurrExtra = $('#TxtExtraper-' + PoppROwid).val();

    for (var k = 0; k < idSummary.length; k++) {
        var selectedRowId = idSummary[k];
        var cutting_avg = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'cutting_avg');
        var Extra_PCS_Check = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Extra_PCS_Check');

        if (Extra_PCS_Check != 'Y')
            $('#TxtExtraper-' + selectedRowId).val(ReplicateCurrExtra);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'SampFIT', SampleQty);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'CPLShrinkage', CPLShrinkage);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'LayerWastage', FabLayer);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'ExtraCutting', ExtraCutting);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'CPLrequired', CPLRequired);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'ApprovalRemarks', ApprovalRemarks);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'ExtraRemarks', ExtraRemarks);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'ApproxRate', ApproxRate);
        $('#TblRequisition').jqGrid('setCell', selectedRowId, 'DebitParty', DebitParty);


        if (cutting_avg.indexOf('Total') <= -1 && Extra_PCS_Check != 'Y') {
            $("#DVExtraPer").data('CurrRowId', selectedRowId);
            AllCalculation(1);
            //CalGroupWiseTotal();


            var cutting_avg = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'cutting_avg');
            var STYLENO = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'STYLENO');
            var Item = $('#TblRequisition').jqGrid('getCell', selectedRowId, 'Item');

            var NewUniqueName = STYLENO + Item;
            CurrItem = NewUniqueName;

            //if (k != 0 && CheckItem != CurrItem && cutting_avg.indexOf('Total') > -1) {
            //    $('#TblRequisition').jqGrid('setCell', CurrRow, 'BalQtyWithExtra', TotalGroupItem.toFixed(3));
            //    TotalGroupItem = 0;

            //}
            //else {


            CheckItem = CurrItem;

            if (CheckItem == CurrItem) {
                TotalGroupItem += parseFloat($('#TblRequisition').jqGrid('getCell', selectedRowId, 'BalQtyWithExtra'));
            }

            //}
        }
        else if (k != 0 && cutting_avg.indexOf('Total') > -1) {
            $('#TblRequisition').jqGrid('setCell', selectedRowId, 'BalQtyWithExtra', TotalGroupItem.toFixed(3));
            TotalGroupItem = 0;
        }
    }

    var LastRowId = $('#HLastExtraRowId').val();
    $("#DVExtraPer").data('CurrRowId', LastRowId);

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
                $('#DvPrintBuyer').jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 130, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPrintStyle() {


    var Compcode = $("#HCompcode").val();
    var Filtertext = "";
    var BuyerId = $("#DvPrintBuyer").jqxComboBox('val');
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
                $('#DvPrintStyle').jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 130, height: 25, placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true, checkboxes: true });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPrintKeynumber() {


    var Compcode = $("#HCompcode").val();
    var Filtertext = "";
    var BuyerId = $("#DvPrintBuyer").jqxComboBox('val');
    var StyleIds = GetMultipleValue('DvPrintStyle');  //$("#DvPrintStyle").jqxComboBox('val');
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
                $('#DvPrintKey_Number').jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 130, height: 25, placeHolder: 'Key Number ...', searchMode: 'containsignorecase', autoComplete: true, checkboxes: true });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function PrintStyleWisePrinting() {


    var Compcode = $("#HCompcode").val();
    var BuyerId = $("#DvPrintBuyer").jqxComboBox('val');
    var StyleIds = GetMultipleValue('DvPrintStyle'); //$("#DvPrintStyle").jqxComboBox('val');

    var Key_Number = '';
    try {
        Key_Number = GetMultipleValue('DvPrintKey_Number');
    }
    catch (err) {
    }
    //  var Key_Number = $("#DvPrintKey_Number").jqxComboBox('val');
    var MatType = $("#HMatType").val();



    $.ajax(
        {
            type: "GET",
            url: URL + "/GetAllTypeReqistion",
            contentType: "application/json; charset=utf-8",
            data: {
                Buyer: JSON.stringify(BuyerId), Style: JSON.stringify(StyleIds), Key_Number: JSON.stringify(Key_Number)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (this.DataId != '') {
                        alert('Req Nos ( ' + this.DataId + ' )  Locked ! Please check !');
                    }

                    PrintReport(this.DataValue);

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindChallanReport(Key_Number) {

    alert(Key_Number)
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPrintBuyer_Cs",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            success: function (response) {
                $('#DvChallanDetail').html('');

                var sou = response.d;
                $('#DvChallanDetail').append(sou);

                $("#DvChallanDetail").dialog({
                    title: "Challan Detail",
                    width: 500,
                    height: 300,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BinLiabilityGrid() {
    var Compcode = $("#HCompcode").val();
    var UserId = $("#HUserId").val();
    var ReqNo = $("#TxtReq_No").val(); //$("#TxtSearchReqEdit").val();
    var MatType = $("#HMatType").val();

    var FabHideItem = true;
    var AccHideItem = true;
    var FabShowItem = false;
    var AccShowItem = false;

    if (MatType == 'F') {
        FabHideItem = true;
    }
    else {
        AccHideItem = true;
    }

    $('#TblReqLiability').jqGrid('GridUnload');
    $("#TblReqLiability").jqGrid({
        url: URL + "/BindSearchRequisition",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Compcode: Compcode, UserId: UserId, ReqNo: ReqNo, Bind: 1, MatType: MatType, StyleNo: "" },

        colNames: ['Style', 'Item', '', 'BO <br/>Size', 'BO <br/> Qty', 'Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Fabric</br>Type', 'Sample</br>Avg', 'Required<br/> Qty', 'Already Made'
            , 'Bal. Qty', 'Extra<br/>%', 'Total<br/> Bal.Qty', 'Curr.Qty', 'Lib. Qty'
            , 'Lib. </br>Entry Dt </br><input type="checkbox" id="ChkExtraper" onclick="CheckLibDate(event,this)" />'
            , 'Lib. Type </br><input type="checkbox" id="ChkExtraper" onclick="CheckLibType(event,this)" />'
            , 'Lib. Merchant </br><input type="checkbox" id="ChkExtraper" onclick="CheckLibMerchant(event,this)" />', 'Lib. Reason', 'RIH', 'Process'
            , 'UOM', '	Purchase</br>Type', 'Required<br/> For', 'RIHDaysType /Days', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],

        colModel: [

            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
            { name: 'ShowItem', index: 'ShowItem', align: 'Left', width: 120 },
            { name: 'Item', index: 'Item', align: 'Left', hidden: true },
            { name: 'OrderSize', index: 'OrderSize', width: 40 },
            { name: 'BOQty', index: 'BOQty', align: 'right', width: 60, hidden: false },
            { name: 'FABRIC', index: 'FABRIC', align: 'Left', width: 70, hidden: true },
            { name: 'Print', index: 'Print', align: 'Left', width: 70, hidden: true },
            { name: 'COLOUR', index: 'COLOUR', align: 'Left', width: 70, hidden: true },
            { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 60, hidden: true },
            { name: 'width', index: 'width', align: 'right', width: 20, hidden: AccHideItem },
            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 30, hidden: AccHideItem },
            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 30 },
            { name: 'Require_Qty', index: 'Require_Qty', align: 'right', width: 30, hidden: false },
            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 30, hidden: true },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 30, hidden: true },
            { name: 'CurExtraPer', index: 'CurExtraPer', align: 'Left', width: 35 },
            { name: 'BalQtyWithExtra', index: 'BalQtyWithExtra', align: 'right', width: 40, },
            { name: 'CurrQty', index: 'CurrQty', align: 'right', width: 40 },
            { name: 'Lib_Qty', index: 'Lib_Qty', align: 'center', width: 50, formatter: TxtLib_Qty },
            { name: 'Lib_date', index: 'Lib_date', align: 'Left', width: 50, formatter: TxtLib_date },
            { name: 'Lib_Type', index: 'Lib_Type', align: 'Left', width: 50, formatter: DDLLib_Type },
            { name: 'Lib_Merchant', index: 'Lib_Merchant', align: 'Left', width: 100, formatter: DDLLib_Merchant },
            { name: 'Lib_Reason', index: 'Lib_Reason', align: 'Left', width: 100, formatter: txtLib_Reason },

            { name: 'RIHDate', index: 'RIHDate', align: 'center', width: 50, hidden: true },
            { name: 'Process', index: 'Process', align: 'Left', width: 40 },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 25 },
            { name: 'purchase_type', index: 'purchase_type', align: 'Left', width: 40, hidden: true },
            { name: 'required_for', index: 'required_for', align: 'Left', width: 60 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, formatter: RIHDaysType, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'QualityId', index: 'QualityId', hidden: true },
            { name: 'GroupUniqueId', index: 'GroupUniqueId', hidden: true },
            { name: 'Round_Factor', index: 'Round_Factor', hidden: true },
            { name: 'PORaised', index: 'PORaised', hidden: true },
            { name: 'MatRecQty', index: 'MatRecQty', hidden: true },
            { name: 'POBalance', index: 'POBalance', hidden: true },
            { name: 'MatBalance', index: 'MatBalance', hidden: true },
            { name: 'PUOM', index: 'PUOM', hidden: true },
            { name: 'Greywidth', index: 'Greywidth', hidden: true },
            { name: 'Key_Number', index: 'Key_Number', hidden: true },
            { name: 'STYLE', index: 'STYLE', hidden: true },
            { name: 'UnitId', index: 'UnitId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'ExtraPerchk', index: 'ExtraPerchk', hidden: true },
            { name: 'SampFIT', index: 'SampFIT', hidden: true },
            { name: 'CPLShrinkage', index: 'CPLShrinkage', hidden: true },
            { name: 'LayerWastage', index: 'LayerWastage', hidden: true },
            { name: 'ExtraCutting', index: 'ExtraCutting', hidden: true },
            { name: 'CPLrequired', index: 'CPLrequired', hidden: true },
            { name: 'ApprovalRemarks', index: 'ApprovalRemarks', hidden: true },
            { name: 'ExtraRemarks', index: 'ExtraRemarks', hidden: true },
            { name: 'ApproxRate', index: 'ApproxRate', hidden: true },
            { name: 'DebitParty', index: 'DebitParty', hidden: true },
            { name: 'Require_QtyWithExtra', index: 'Require_QtyWithExtra', align: 'right', width: 30, hidden: true },

            { name: 'CPL_PER', index: 'CPL_PER', hidden: true },
            { name: 'Shrinkage', index: 'Shrinkage', hidden: true },
            { name: 'Style_Fab_id', index: 'Style_Fab_id', hidden: true },
            { name: 'EDP_number', index: 'EDP_number', hidden: true },
            { name: 'Processtype', index: 'Processtype', hidden: true },
            { name: 'ReqID', index: 'ReqID', hidden: true },
            { name: 'DECIMALS', index: 'DECIMALS', hidden: true },
            { name: 'DelDate', index: 'DECIMALS', hidden: true },
            { name: 'CurrRowRound_FactorMod', index: 'CurrRowRound_FactorMod', hidden: true },

            { name: 'Po_Coordinator', index: 'Po_Coordinator', hidden: true },
            { name: 'Del_At', index: 'Del_At', hidden: true },
            { name: 'PO_From', index: 'PO_From', hidden: true },
            { name: 'Remark', index: 'Remark', hidden: true },

            { name: 'Mst_PO_No', index: 'Mst_PO_No', hidden: true },
            { name: 'Mst_PO_Dt', index: 'Mst_PO_Dt', hidden: true },
            { name: 'pcd', index: 'pcd', hidden: true },
            { name: 'Fabric_Content', index: 'Fabric_Content', hidden: true },
            { name: 'RePOQty', index: 'OrderSize', hidden: true },
            { name: 'Lib_Qty', index: 'Lib_Qty', hidden: true },
            { name: 'LibType', index: 'LibType', jsonmap: 'Lib_Type', hidden: true },
            { name: 'LibMerchant', index: 'LibMerchant', jsonmap: 'Lib_Merchant', hidden: true },
        ],

        rowNum: 5000,
        height: 210,
        width: 1060,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {
            $('.CLib_date').datepicker({
                dateFormat: 'dd-M-yy',
            });//.datepicker("setDate", "0");
            BindMerchant();
            setTimeout(function () {
                var idDetails = jQuery("#TblReqLiability").getDataIDs();
                for (var i = 0; i < idDetails.length; i++) {
                    var Row_No = idDetails[i];
                    var Lib_Merchant = $('#TblReqLiability').jqGrid('getCell', Row_No, 'LibMerchant');
                    $('#DDLLibMerchant-' + Row_No).val(Lib_Merchant).find('option:selected');
                }

            }, 1000);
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
function TxtLib_Qty(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var StrText = '';

    if (GroupUniqueId.length == 1) {
        StrText = '<input type="text" id="TxtLib_Qty-' + options.rowId + '" class="GrdText" value="' + rowObject.Lib_Qty + '" title="' + rowObject.Lib_Qty + '"  style=" width:95%;"  onKeyup="ChangeLib_Qty(' + options.rowId + '); "  onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }

    return StrText;
}
function TxtLib_date(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var StrText = '';

    if (GroupUniqueId.length == 1) {
        StrText = '<input type="text" id="TxtLib_date-' + options.rowId + '" class="GrdText CLib_date" value="' + rowObject.Lib_date + '" title="' + rowObject.Lib_date + '"  style=" width:95%;"  />';
    }
    return StrText;
}
function DDLLib_Type(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var StrText = '';

    if (GroupUniqueId.length == 1) {
        StrText = '<select id="DDLLibType-' + options.rowId + '"  style=" width:95%;" onchange="ChangeLibType(' + options.rowId + ')">';

        if (rowObject.Lib_Type.trim() == "") {
            StrText += '<option value="" selected="selected"></option>';
            StrText += '<option value="BUYER">BUYER</option>';
            StrText += '<option value="MERCHANT">MERCHANT</option>';
            StrText += '<option value"OTHER">OTHER</option>';
        }
        else if (rowObject.Lib_Type == "BUYER") {
            StrText += '<option value=""></option>';
            StrText += '<option value="BUYER" selected="selected">BUYER</option>';
            StrText += '<option value="MERCHANT">MERCHANT</option>';
            StrText += '<option value"OTHER">OTHER</option>';
        }
        else if (rowObject.Lib_Type == "MERCHANT") {
            StrText += '<option value=""></option>';
            StrText += '<option value="BUYER" >BUYER</option>';
            StrText += '<option value="MERCHANT" selected="selected" >MERCHANT</option>';
            StrText += '<option value"OTHER">OTHER</option>';
        }
        else {
            StrText += '<option value=""></option>';
            StrText += '<option value="BUYER">BUYER</option>';
            StrText += '<option value="MERCHANT" >MERCHANT</option>';
            StrText += '<option value"OTHER" selected="selected">OTHER</option>';
        }

        StrText += '</select>';
    }
    return StrText;

}

function DDLLib_Merchant(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var StrText = '';
    var Lib_Merchant = rowObject.Lib_Merchant;
    var _Disabled = "";
    if (Lib_Merchant == "0")
        _Disabled = "disabled=disabled";
    if (GroupUniqueId.length == 1) {
        StrText = '<select id="DDLLibMerchant-' + options.rowId + '"  style=" width:95%;" class="CMerchantName" ' + _Disabled + ' >';
        StrText += '</select>';
    }
    return StrText;
}

function txtLib_Reason(cellvalue, options, rowObject) {
    var GroupUniqueId = rowObject.GroupUniqueId.split('$');
    var StrText = '';
    var Lib_Merchant = rowObject.Lib_Merchant;
    var _Disabled = "";
    if (Lib_Merchant == "0")
        _Disabled = "disabled=disabled";
    if (GroupUniqueId.length == 1) {
        StrText = '<input  id="txtLib_Reason-' + options.rowId + '"  value="' + rowObject.Lib_Reason + '" />'
    }
    return StrText;
}

function ChangeLib_Qty(CurrRow) {

    var CurrQty = parseFloat($('#TblReqLiability').jqGrid('getCell', CurrRow, 'CurrQty'));
    var CurrLibQty = parseFloat($('#TxtLib_Qty-' + CurrRow).val().trim() == '' ? '0' : $('#TxtLib_Qty-' + CurrRow).val());
    if (CurrLibQty > CurrQty) {
        alert('Liability Qty. ( ' + CurrLibQty + ' )' + ' Can`t be more than Current Req. Qty. ( ' + CurrQty + ' )');
        $('#TxtLib_Qty-' + CurrRow).val(CurrQty);
    }
    $('#TxtLib_Qty-' + CurrRow).attr('title', $('#TxtLib_Qty-' + CurrRow).val());


}
function SaveLiability() {

    var Compcode = $("#HCompcode").val();
    var UserId = $("#HUserId").val();
    var ReqNo = $("#TxtReq_No").val();
    var MatType = $("#HMatType").val();


    var CUserName = $("#HUserName").val();
    var SoftUserName = $("#HSoftUser").val();
    var CompName = $("#HCompName").val();

    var GridLibJdata = GetLiabilityData()

    $.ajax({
        type: 'POST',
        url: URL + "/SaveLiabilityRecord",
        data: "{GridLibJdata:" + JSON.stringify(GridLibJdata) + ",Compcode:" + JSON.stringify(Compcode) + ",UserId:" + JSON.stringify(UserId) +
            ",ReqNo:" + JSON.stringify(ReqNo) + ",MatType:" + JSON.stringify(MatType) + ",CUserName:" + JSON.stringify(CUserName) +
            ",SoftUserName:" + JSON.stringify(SoftUserName) + ",CompName:" + JSON.stringify(CompName) +
            "}",

        enctype: 'multipart/form-data',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var RetVal = response.d;
            if (parseInt(RetVal) > 0) {
                alert('Liabilty updated Successfully ! ');
                BinEditMainGrid();
                $("#BtnSaveLiability").show();
                return;
            }
            else {
                $("#BtnSaveLiability").show();
            }
        }
    });
}
function GetLiabilityData() {

    var idDetails = jQuery("#TblReqLiability").getDataIDs();

    var GridJdata = new Array();
    var Arrindex = 0;
    var j = 0;

    for (j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var LibType = $('#DDLLibType-' + CurrRow).find('option:selected').val();
        var LibMerchant = $('#DDLLibMerchant-' + CurrRow).find('option:selected').val();
        var Lib_Reason = $('#txtLib_Reason-' + CurrRow).val();

        if ($('#TblReqLiability').jqGrid('getCell', CurrRow, 'FABRIC') != '') {

            GridJdata[Arrindex] = {
                "ReqID": $('#TblReqLiability').jqGrid('getCell', CurrRow, 'ReqID')
                , "Lib_Qty": $('#TxtLib_Qty-' + CurrRow).val()
                , "Lib_date": $('#TxtLib_date-' + CurrRow).val()
                , "CurrQty": $('#TblReqLiability').jqGrid('getCell', CurrRow, 'CurrQty')
                , "LibType": LibType
                , "LibMerchant": LibMerchant
                , "Lib_Reason": Lib_Reason
                , "ApproxRate": $('#TblReqLiability').jqGrid('getCell', CurrRow, 'ApproxRate')
            }
            Arrindex += 1;
        }
    }


    return GridJdata;
}
function OpenLiability(CurrRowNo, StockType) {

    $("input[name=Stock][value='" + StockType + "']").attr('checked', 'checked');

    $("#DvRowWiseLibility").data('LibCurrRow', CurrRowNo);
    BindLiabilityDetail(StockType, CurrRowNo);


}

function BindLiabilityDetail(StockType, CurrRowNo) {
    var FabAccId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'FabricID');
    var PrintTypeId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'PrintID');
    var ColourId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'ColourId');
    var QualitySizeId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'QualityId');
    var Process = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Process');
    var UOMID = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'UnitId');

    var purchaseType = $("#DDLPurchaseType").find('option:selected').val();

    var Compcode = $("#HCompcode").val();
    var UserId = $("#HUserId").val();
    var MatType = $("#HMatType").val();

    $('#TblRowWiseLiability').jqGrid('GridUnload');
    $("#TblRowWiseLiability").jqGrid({
        url: URL + "/BindLiabilityDetail",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            StockType: StockType, purchaseType: purchaseType, Compcode: Compcode, UserId: UserId, MatType: MatType, FabAccId: FabAccId
            , PrintTypeId: PrintTypeId, ColourId: ColourId, QualitySizeId: QualitySizeId, Process: Process, UOMID: UOMID
        },
        colNames: ['Premises', 'Buyer', 'Style#', 'Key Number', 'Item', 'Process', 'Qty', 'UOM', '', '', '', '', '', '', '', '', ''],

        colModel: [
            { name: 'Premises', index: 'Premises', align: 'Left', width: 100, search: false },
            { name: 'Buyer', index: 'Buyer', align: 'Left', width: 80, search: false },
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60, search: false },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 50, search: false },
            { name: 'Item', index: 'Item', align: 'Left', width: 150, search: true },
            { name: 'Process', index: 'Process', align: 'Left', width: 40, search: false },
            { name: 'Qty', index: 'Qty', align: 'right', width: 40, search: false },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 30, search: false },

            { name: 'BuyerId', index: 'BuyerId', align: 'right', hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'right', hidden: true },
            { name: 'FabricId', index: 'FabricId', align: 'right', hidden: true },
            { name: 'PrintId', index: 'PrintId', align: 'right', hidden: true },
            { name: 'ColourId', index: 'ColourId', align: 'right', hidden: true },
            { name: 'QUALITYId', index: 'QUALITYId', align: 'right', hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'right', hidden: true },
            { name: 'Grn_Status', index: 'Grn_Status', align: 'right', hidden: true },
            { name: 'SameItem', index: 'SameItem', align: 'right', hidden: true },
            //, formatter: RowHighlight
        ],
        rowNum: 50000,
        height: 250,
        width: 750,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids, e) {

        },
        loadComplete: function () {
            var idDetails = jQuery("#TblRowWiseLiability").getDataIDs();
            var j = 0;
            for (j = 0; j < idDetails.length; j++) {
                var CurRow = idDetails[j];

                var SameItem = $('#TblRowWiseLiability').jqGrid('getCell', CurRow, 'SameItem');
                if (SameItem == 1) {
                    RowHighlight(CurRow);
                }
            }

            if ((StockType == 4 && idDetails.length > 0) || StockType != 4) {

                $("#DvRowWiseLibility").dialog({
                    title: "Stock Detail !",
                    width: 780,
                    height: 370,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
            }

        },

        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        }
    });

    $("#TblRowWiseLiability").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}
function BindFlashLiability(StockType, purchaseType, Compcode, UserId, MatType, FabAccId, PrintTypeId, ColourId, QualitySizeId, Process, UOMID, QtyFlag) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindLiabilityFlashDetail",
            contentType: "application/json; charset=utf-8",
            data: {
                StockType: JSON.stringify(StockType), purchaseType: JSON.stringify(purchaseType), Compcode: JSON.stringify(Compcode), UserId: JSON.stringify(UserId)
                , MatType: JSON.stringify(MatType), FabAccId: JSON.stringify(FabAccId)
                , PrintTypeId: JSON.stringify(PrintTypeId), ColourId: JSON.stringify(ColourId), QualitySizeId: JSON.stringify(QualitySizeId)
                , Process: JSON.stringify(Process), UOMID: JSON.stringify(UOMID)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#LblActualLiability').text(this.DataId);
                    $('#LblActualStore').text(this.DataValue);
                    $('#LblActualReusable').text(this.Title);

                    if (QtyFlag == 1) {
                        if (parseFloat(this.Title) > 0) {
                            var CurrRow = $('#DvLiabilityFlash').data('FlashCurrRow');
                            OpenLiability(CurrRow, 4);
                        }
                    }

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function OpenThreadTypePOpup(curQty, Rowno) {

    var MatType = $("#HMatType").val();
    if (MatType == "F")
        return;

    var curQty = parseFloat($('#TxtCurrQty-' + Rowno).val().trim() == '' ? '0' : $('#TxtCurrQty-' + Rowno).val());
    var AccId = parseInt($('#TblRequisition').jqGrid('getCell', Rowno, 'FabricID'));

    if (parseFloat(curQty) > 200 && (AccId == 19 || AccId == 20 || AccId == 21)) {

        var ThreadType = $('#TblRequisition').jqGrid('getCell', Rowno, 'ThreadType');
        $("input[name=ThreadType][value=" + ThreadType + "]").prop('checked', true);



        $("#DialogThreadType").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            width: 'auto',
            title: "Thread Type !",
            beforeClose: function (event, ui) {
                var ThreadType = $('input[type=radio][name=ThreadType]:checked').val();
                $('#TblRequisition').jqGrid('setCell', Rowno, 'ThreadType', ThreadType);

            },
            buttons: {
                "Ok": function () {
                    $(this).dialog('close');
                },
            }
        }).css("min-height", "50px").css("height", "auto").css("max-width", "500px").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

    }

}
function BindMerchant() {


    var Compcode = $("#HCompcode").val();
    var ReqNo = $("#TxtReq_No").val();
    var MatType = $("#HMatType").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/Bind_LibMerchant",
            contentType: "application/json; charset=utf-8",
            data: {
                ReqNo: JSON.stringify(ReqNo), MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
            },
            dataType: "json",
            success: function (response) {

                $(".CMerchantName").html('');
                $('.CMerchantName').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('.CMerchantName').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function ChangeLibType(RowNO) {
    var LibType = $('#DDLLibType-' + RowNO).find('Option:selected').val();
    if (LibType != "MERCHANT") {
        $('#DDLLibMerchant-' + RowNO).prop('disabled', true);
        $('#DDLLibMerchant-' + RowNO).val(0).find('option:selected');
    }
    else
        $('#DDLLibMerchant-' + RowNO).prop('disabled', false);
}
function alertdialog(msg) {
    msg = msg.replace("#", "@");
    $("#LblalertMsg").html(msg);


    $("#alertBox").dialog({
        title: "Alert !",
        width: 330,

        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center']
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}

function OpenCadMarker(KeyNo) {
    var page = "";
    page = "/CadMarker/Create?key_number=" + KeyNo + "&id=0";
    $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            title: "Cad Marker",
            autoOpen: true,
            modal: true,
            resizable: true,
            //show: 'blind',
            //hide: 'blind',
            height: 650,
            width: 1250,
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function OpenExFactoryUpdation(Buyer) {
    var page = "";
    page = "/ExportOrder/Report/BuyerOrder_Report/OrderStatus.aspx?ChangeMasterPage=true&DataType=735&Buyer=" + Buyer;
    $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            title: "Order Date Updation..",
            autoOpen: true,
            modal: true,
            resizable: true,
            //show: 'blind',
            //hide: 'blind',
            height: 650,
            width: 1250,
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function CheckBudgettingLock() {

    BindTagPO();
    var BuyerId = $("#HSelAllBuyer").val();
    var CUserName = $("#HUserName").val();
    var purchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var SoftUserName = $("#HSoftUser").val();
    var Fabrics = $("#HSelAllFabric").val();

    var PrintIds = $("#HSelAllPrint").val();
    var ColourIds = $("#HSelAllColours").val();
    var QualityIds = $("#HSelAllQuality").val();
    var Edp_numbers = $("#HSelAllEdp_number").val();
    var process =  $("#HSelAllProcess").val();
    if (Fabrics == "") {
        alert("Select material");
        return;
    }
    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckBudgettingLock",
            contentType: "application/json; charset=utf-8",
            data: {
                MatType: JSON.stringify(MatType), PurchaseType: JSON.stringify(purchaseType)
                , CompCode: JSON.stringify(Compcode), Key_Numbers: JSON.stringify(Key_Numbers), StyleIds: JSON.stringify(StyleIds)
                , CUserName: JSON.stringify(SoftUserName), Fabrics: JSON.stringify(Fabrics)
                , PrintIds: JSON.stringify(PrintIds), ColourIds: JSON.stringify(ColourIds), QualityIds: JSON.stringify(QualityIds)
                , Edp_numbers: JSON.stringify(Edp_numbers), process: JSON.stringify(process)
            },
            dataType: "json",
            async: false,
            success: function (response) {

                OpenExFactoryUpdation(BuyerId);

                if (response.d != '') {
                    var result = response.d.split('@');


                    alertdialog(result[0]);

                    if (result.length > 1)
                        alertdialog(result[1]);

                    if (result.length > 2)
                        alertdialog(result[2]);


                }
                else {
                    $('#DvLiabilityFlash').hide('slide', { direction: 'right' }, 1000);
                    if ($("#cb1").prop('checked') == true) {
                        $("#cb1").prop('checked', false);
                        $("#cb2").prop('checked', true);
                        $("#cb2").attr('disabled', false);

                    }
                    else {
                        $("#cb1").prop('checked', true);
                        $("#cb2").prop('disabled', false);
                    }

                    //  $("#cb2").prop('disabled', false);
                    var Key_Numbers = $("#HSelAllKey_Number").val();
                    var Edp_numbers = $("#HSelAllEdp_number").val();
                    if (Key_Numbers == '') {
                        alert('Please Select Filter to Show item !');
                        return;
                    }

                    ReorderReset = 1;

                    BindGridCount = 0;
                    $("#FilterArea").slideUp();
                    $("#TblGridArea").slideDown();

                    BindGridDetail();
                    BindGrid();
                    BindMasterPO();
                    BindRepeatStyle();
                }


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });




}
function CheckLibDate(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    //   var Desc = $('#TblReqLiability').jqGrid('getCell', 1, 'Desc');
    var Lib_date = $('#TxtLib_date-1').val();

    var idDetails = jQuery("#TblReqLiability").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        $('#TxtLib_date-' + CurrRowId).val(Lib_date);
    }
}
function CheckLibType(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    //   var Desc = $('#TblReqLiability').jqGrid('getCell', 1, 'Desc');
    var LibType = $('#DDLLibType-1').find("option:selected").val();

    var idDetails = jQuery("#TblReqLiability").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        $('#DDLLibType-' + CurrRowId).val(LibType);
    }
}
function CheckLibMerchant(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    //   var Desc = $('#TblReqLiability').jqGrid('getCell', 1, 'Desc');
    var LibMerchant = $('#DDLLibMerchant-1').find("option:selected").val();

    var idDetails = jQuery("#TblReqLiability").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        $('#DDLLibMerchant-' + CurrRowId).val(LibMerchant);
    }
}
function RowHighlight(rownumber) {

    //$('.ui-state-highlight').css('background', 'none');
    //$('.ui-widget-content ').css('background', 'white');
    //$('.jqgrow ui-row-ltr').css('background', 'none');
    //$('.ui-state-highlight').css('background', 'none');
    $('#TblRowWiseLiability').find('#' + rownumber).css('background', '#fad42e');

}

function checkboxFormatter(cellvalue, options, rowObject) {

    var Chk = "";
    if (rowObject.Active == 1)
        Chk = "Checked";

    return '<input type="checkbox" id="ckb-' + options.rowId + '" ' + Chk + '  class="check" name="checkboxIsCC" >';
}

function BindTagPO() {

    var StyleIds = $("#HSelAllStyle").val();
    var Key_Numbers = $("#HSelAllKey_Number").val();

    var Compcode = $("#HCompcode").val();
    var ReqNo = $("#TxtReq_No").val();
    var MatType = $("#HMatType").val();

    $('#TblTagPOList').jqGrid('GridUnload');
    $("#TblTagPOList").jqGrid({
        url: URL + "/BindTagPO",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            ReqNo: ReqNo, Compcode: Compcode, MatType: MatType, Key_Numbers: Key_Numbers, StyleIds: StyleIds
        },
        colNames: ['', 'Style#', 'Edp Number', 'PO#', ''],
        colModel: [
            {
                name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false
                , edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }
                , formatter: checkboxFormatter, sortable: false, search: false
            },
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60, search: false },
            { name: 'EDP_NUMBER', index: 'EDP_NUMBER', align: 'Left', width: 50, search: false },
            { name: 'PONUMBER', index: 'PONUMBER', align: 'Left', width: 150, search: true },
            { name: 'StyleID', index: 'StyleID', align: 'right', hidden: true },
        ],
        rowNum: 50000,
        height: 250,
        width: 400,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids, e) {

        },
        loadComplete: function () {

        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        }
    });

    $("#TblTagPOList").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}
function BindRepeatStyle() {
    var BuyerId = $("#HSelAllBuyer").val();
    var CompCode = $("#HCompcode").val();
    var Req_No = $("#TxtReq_No").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindRepeatStyle_Cs",
            contentType: "application/json; charset=utf-8",
            data: { BuyerId: JSON.stringify(BuyerId), Req_No: JSON.stringify(Req_No), CompCode: JSON.stringify(CompCode) },
            dataType: "json",
            success: function (response) {
                var sou = response.d;
                $('#DvRepatStyle').jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 130, height: 25, placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true, checkboxes: false });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function GetValue(Ctrl) {
    var Ret = 0;
    if ($("#" + Ctrl).jqxComboBox('getSelectedItem') != null) {
        Ret = $("#" + Ctrl).jqxComboBox('getSelectedItem').value;
    }
    return Ret;
}