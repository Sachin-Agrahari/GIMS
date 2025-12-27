var URL = "PurchaseOrder.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var mX = 500, mY = 208, isOn = false;
var filterDate = /^([012]?\d|3[01])-([Jj][Aa][Nn]|[Ff][Ee][bB]|[Mm][Aa][Rr]|[Aa][Pp][Rr]|[Mm][Aa][Yy]|[Jj][Uu][Nn]|[Jj][u]l|[aA][Uu][gG]|[Ss][eE][pP]|[oO][Cc]|[Nn][oO][Vv]|[Dd][Ee][Cc])-(19|20)\d\d$/

$(document).ready(function () {
    //$(document).keydown(function (event) {
    //    // if (event.target.nodeName == "INPUT" && event.target.nodeName != "TEXTAREA") {
    //    if (event.target.nodeName != "TEXTAREA") {
    //        if (event.ctrlKey == true && (event.which == '118' || event.which == '86') || event.which == '123') {
    //            //  alert(Paste not Allowed!');
    //            event.preventDefault();
    //        }
    //    }
    //});
    //$(document).on("contextmenu", function (e) {
    //    //  if (e.target.nodeName == "INPUT" && e.target.nodeName != "TEXTAREA")
    //    if (event.target.nodeName != "TEXTAREA") {
    //        e.preventDefault();
    //    }
    //});

    $('#DvSecondgrid').mousedown(function (e) {
        if (e.pageX > 600) {
            $('.DvPOdetail').animate({ scrollLeft: 460 }, 1000);
        }
        else {
            $('.DvPOdetail').animate({ scrollLeft: 0 }, 1000);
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
    $(document).click(function () {
        //  $("#DlgVendorAddress").dialog('close');
    });
    $('#PartyAddress').click(function () {
        var Party = $("#DDLParty").jqxComboBox('val');
        if (Party.trim() != '') {
            BindAddress(Party);
            $("#DDLParty").css('box-shadow', '');

        }
        else {
            $("#DVReqNO").igCombo("option", "disabled", true);
            $("#DVReqNO").igCombo("deselectAll");
        }
    });
    $('#DDLParty').on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                var Party = $("#DDLParty").jqxComboBox('val');
                if (Party.trim() != '') {
                    //  BindAddress(Party);
                    $("#DDLParty").css('box-shadow', '');
                    var CompCode = $("#HCompcode").val();
                    var Date = $("#DTPODate").val();
                    var FormType = "POFAB";

                    Frm_MasterPartyCheck(CompCode, Party, Date, FormType, "BtnSave");
                    BindPartyDetail();
                    BindReqNoNO('');
                }
                else {
                    $("#DVReqNO").igCombo("option", "disabled", true);
                    $("#DVReqNO").igCombo("deselectAll");
                }
            }

            if ($("#BtnSave").val() != 'Update') {
                jQuery("#GrdPODetailGrouped").jqGrid("clearGridData");
            }
        }
    });

    $("#DDLParty input").click(function (e) {
        if ($(this).val().trim() == '') {
            $("#DDLParty").jqxComboBox('clearSelection');
            $(this).val('');
            $('#DvVendorAddress').html('');
        }

    });
    $('#DlgVendorAddress').mouseout(function () {
        $("#DlgVendorAddress").dialog('close');

    });
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $("#DDLPOCordinator").change(function () {
        $("#DDLPOConcernPerson").val($(this).find('option:selected').val()).attr('option', 'selected');
    });
    $("#BtnAddrow").click(function () {
        //if (ValidatemainData() == false)
        //    return;


        var PONO = $('#TxtPONo').val();
        var CountChar = PONO.match(alphaOnly).length;
        if (CountChar > 4) {
            alert('Please check PO number ! looking invalid');
            return;
        }

        PONO = PONO.split('-');

        if (parseInt(PONO[1].trim()) == 0 || PONO[1].trim() == '00000') {
            alert('Please Defined Series in this Premises !');
            return false;
        }

        var Party = $("#DDLParty").jqxComboBox('val');

        if (Party == '0' || Party == '') {
            $("#DDLParty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Please Select Vendor !');
            return false;
        }

        $("#BtnDeleterow").css('display', 'none');
        $("#DDLFabricType").attr('disabled', 'disabled');


        var FabricType = $("#DDLFabricType").find('option:selected').text();
        if (FabricType == 'Grey')
            $("#TrProcessWise").css('display', 'none');
        else {

            //BindPrint('DDLPrint', 0, 0);
            //BindColour("DDLColour", 0, 0);
            $("#TrProcessWise").css('display', '');
        }

        var PurchasetYpe = $("#DDLPurchaseType").find('option:selected').val();

        if (PurchasetYpe == 2)
            $("#TrImportCurrency").css('display', 'none');
        else {
            $("#TrImportCurrency").css('display', '');
            // Bind_Currency();
        }

        $("#BtnAdd").val('Add');




        if ($("#HKnits_Flag").val() == 'N') {
            $("#DDLFabric").removeAttr('disabled');
            $("#DDLQuality").removeAttr('disabled');
        }

        $("#DVAddNewRecord").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 350,
            width: 900,
            title: "Add New Record"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        BindCommonDDL("DDLProcess", 3, 0, 0, 0, 0, 0, 0);
        ClearCtrlPop();
    });
    $("#DDLFabric").change(function () {

        BindCommonDDL("DDLQuality", 2, 0, 0, 0, 0, 0, 0);
    });
    $("#DDLBuyer").change(function () {
        BindCommonDDL("DDLStyle", 6, 0, 0, 0, 0, 0, 0);
        CheckMaxBuyerOrderPrice();
    });
    $("#DDLStyle").change(function () {
        BindCommonDDL("DDLKeyNumber", 7, 0, 0, 0, 0, 0, 0);
    });
    $("#DDLQuality").change(function () {
        BindCommonDDL("DDLWidth", 8, 0, 0, 0, 0, 0, 0);
        BindCommonDDL("DDLFinWidth", 8, 0, 0, 0, 0, 0, 0);
    });
    $("#BtnAdd").click(function () {
        var OrderQty = $("#DVAddNewRecord").data('OrderQty');
        var RecQty = $("#DVAddNewRecord").data('RecQty');
        var IssueQtyF = $("#DVAddNewRecord").data('IssueQtyF');
        var IssueQtyA = $("#DVAddNewRecord").data('IssueQtyA');

        var ShowQty_issue = $("#DVAddNewRecord").data('ShowQty_issue');
        var ShowQty_issueA = $("#DVAddNewRecord").data('ShowQty_issueA');

        if (parseFloat(OrderQty) < parseFloat(RecQty)) {
            $("#txtOrderQty").val(OrderQty);
            $("#txtOrderQty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Can`t enter less than  ' + RecQty.toFixed(3));

            return;
        }

        if (parseFloat(OrderQty) < parseFloat(IssueQtyF)) {
            $("#txtOrderQty").val(OrderQty);
            $("#txtOrderQty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            //alertWithoutNotice('Can`t enter less than  ' + IssueQtyF.toFixed(3));
            alertWithoutNotice('Current Qty can`t be less than PO Qty :- ' + IssueQtyF + ' , Issued qty is :- ' + ShowQty_issue);
            return;
        }

        if (parseFloat(OrderQty) < parseFloat(IssueQtyA)) {
            $("#txtOrderQty").val(OrderQty);
            $("#txtOrderQty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Current Qty can`t be less than PO Qty :- ' + IssueQtyA + ' , Issued qty is :- ' + ShowQty_issueA);
            //alertWithoutNotice('Can`t enter less than  ' + IssueQtyA.toFixed(3));
            return;
        }

        if (validateAddNewRecord() == false)
            return;

        if ($("#BtnAdd").val() == 'Update') {
            var RowId = $("#DVAddNewRecord").data('RowId');
            UpdateCurrentRow(RowId);
            alertWithoutNotice('Record updated successfully !');
            return;
        }
        debugger;

        var Reccount = 0;
        var mydata = GetDataForGrid(0);
        for (var i = 0; i < mydata.length; i++) {
            Reccount += 1;

            jQuery("#GrdPODetail").jqGrid('addRowData', Reccount, mydata[i]);
            if ((mydata[i]['DelFlag'] == 1)) {
                $("#" + Reccount).css('text-decoration', 'line-through');
                $("#" + Reccount).css('color', 'red');
            }

        }
        alertWithoutNotice('Record added successfully !');

        $("#GridArea").slideDown();
        $("#GridFilter").slideUp();
        $("#cb1").prop('checked', false);
        $("#cb2").prop('checked', true);

        ClearCtrlPop();
    });
    $('#DDLColour').change(function () {
        $("#TxtColour").val($(this).find('option:selected').text());
    });
    $("#DDLFabricType").change(function () {
        var FabricType = $(this).find('option:selected').text();

        GeneratePONo();
        BindReqNoNO('');
        var POType = $("#HPOType").val();
        if (POType == 'Ge')
            BindPOGrid();
        else {
            BindPOMainGridEDIt(FabricType, "");
            BindPOGroupedGrid(FabricType, "");
        }
    });
    $("#DDLPurchaseType").change(function () {
        GeneratePONo();
        BindParty();
        ChangePurchaseType();

        BindReqNoNO('');

    });
    $("#DDLPurchaseStatus").change(function () {
        GeneratePONo();
    });
    $("#BtnNew").click(function () {
        ResetWindow();
        //location.reload();
    });
    $("#BtnCopyrow").click(function () {
        selRowId = $('#GrdPODetail').jqGrid('getGridParam', 'selrow');
        if (selRowId == null)
            alertWithoutNotice('Please select row to copy !');

        var idDetails = jQuery("#GrdPODetail").getDataIDs();
        var mydata = CopySelectedRow(selRowId);
        var RowNo = idDetails.length + 1;

        for (var i = 0; i <= mydata.length; i++)
            jQuery("#GrdPODetail").jqGrid('addRowData', RowNo, mydata[i]);
    });
    $("#BtnDeleterow").click(function () {
        var DelFlag = $("#DVAddNewRecord").data('DelFlag');
        var RowId = $("#DVAddNewRecord").data('RowId');
        if (DelFlag == 0) {
            $('#GrdPODetail').jqGrid('setCell', RowId, 'DelFlag', "1");
            $("#" + RowId).css('text-decoration', 'line-through');
            $("#" + RowId).css('color', 'red');

            $("#BtnDeleterow").val('Undo');
            $("#DVAddNewRecord").data('DelFlag', 1);
        }
        else {
            $('#GrdPODetail').jqGrid('setCell', RowId, 'DelFlag', "0");
            $("#" + RowId).css('text-decoration', "");
            $("#" + RowId).css('color', '');
            $("#DVAddNewRecord").data('DelFlag', "0");
            $("#BtnDeleterow").val('Delete');

        }



        //$('#GrdPODetail').jqGrid('delRowData', RowId);


        //var Reccount = 0;
        //var mydata = GetDataForGrid(1);
        //for (var i = 0; i < mydata.length; i++) {
        //    Reccount += 1;
        //    jQuery("#GrdPODetail").jqGrid('addRowData', Reccount, mydata[i]);

        //}
        //alertWithoutNotice('Record Deleted successfully !');

    });
    $('#DDLIssueFabric').change(function () {
        var DecimalPoint = $(this).find("option:selected").attr("title");

        $("#HDecimal").val(DecimalPoint);

        BindCommonDDLForIssue("DDLIssueQuality", 2, 1, 0);
    });
    $("#txtIssueQtyPer").keyup(function () {
        if (validateOrderQtyPer() == false)
            return;
    });
    $("#txtIssueQtyPerAcc").keyup(function () {
        if (validateOrderQtyPerAcc() == false)
            return;
    });
    $("#txtShrinkPer").keyup(function () {
        ShrinkCaluclation();
    });
    $("#txtShrinkPer").blur(function () {
        var OrderQty = parseFloat($("#LblIssueOrderQtywithconv").text());
        var DecimalPoint = 3;//parseInt($("#HDecimal").val());


        var shrinkageQty = (parseFloat(OrderQty) * 100) / (100 - parseFloat($("#txtShrinkPer").val()))
        shrinkageQty = shrinkageQty.toFixed(DecimalPoint);

        if ($("#BtnSave").val() === 'Update') {
            var IssueQtyWithShrink = parseFloat($("#HIssueQtyWithShrink").val());
            if (IssueQtyWithShrink > shrinkageQty) {
                alert('Issue Qty with shrinkage is :- ( ' + IssueQtyWithShrink + ' )');
                $('#txtShrinkPer').val(0);
                shrinkageQty = OrderQty.toFixed(DecimalPoint);

            }
        }
        if (isNaN(shrinkageQty)) {
            var shrinkageQty = 0;
        }


        $("#LblTotalQty").text(shrinkageQty);

    });
    $("#txtShrinkPerAcc").keyup(function () {
        ShrinkCaluclationAcc();
    });
    $("#BtnIssueAdd").click(function () {
        if (validateIssueRecord() == false)
            return;
        if (validateOrderQtyPer() == false)
            return;

        if ($("#BtnIssueAdd").val() == 'Update') {
            UpDateIssuedata();
            alertWithoutNotice('Record updated successfully !');
            return;
        }
        var Reccount = 0;
        var mydata = GetDataForIssueGrid(0);
        for (var i = 0; i < mydata.length; i++) {
            Reccount += 1;
            jQuery("#DvPOdetailOIssueDetDetail").jqGrid('addRowData', Reccount, mydata[i]);
            if ((mydata[i]['DelFlag'] == 1)) {
                $('#DvPOdetailOIssueDetDetail').find('#' + Reccount).css('text-decoration', 'line-through');
                $('#DvPOdetailOIssueDetDetail').find('#' + Reccount).css('color', 'red');
            }

        }
        alertWithoutNotice('Record added successfully !');
    });
    $("#BtnIssueNew").click(function () {
        $("#BtnIssueDeleterow").css('display', 'none');
        $("#BtnIssueAdd").val('Add');
        ResetIssuePopup();
    });
    $("#BtnIssueNewAcc").click(function () {
        $("#BtnIssueDeleterowAcc").css('display', 'none');
        $("#BtnIssueAddAcc").val('Add');
        ResetIssuePopupAcc();
    });

    $("#BtnIssueDeleterow").click(function () {
        var CurrRow = $("#HIssueSelRowId").val();
        // DeleteSelIssue(CurrRow);
        // alertWithoutNotice('Record Deleted successfully !');

        var DelFlag = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', CurrRow, 'DelFlag');
        var idDetails = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();

        if (DelFlag == 0) {

            $('#DvPOdetailOIssueDetDetail').find('#' + CurrRow).css('text-decoration', 'line-through');
            $('#DvPOdetailOIssueDetDetail').find('#' + CurrRow).css('color', "red");
            $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, "DelFlag", 1);
            $("#BtnIssueDeleterow").val('Undo');
        }
        else {
            $("#txtIssueQtyPer").val(0);
            if (validateOrderQtyPer() == false)
                return;
            else if (validateOrderQtyPer() == true) {
                $('#DvPOdetailOIssueDetDetail').find('#' + CurrRow).css('text-decoration', "");
                $('#DvPOdetailOIssueDetDetail').find('#' + CurrRow).css('color', "");

                $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, "DelFlag", 0);
                $("#BtnIssueDeleterow").val('Delete');
            }

        }

    });

    $("#BtnIssueDeleterowAcc").click(function () {

        var CurrRow = $("#HIssueSelRowIdAcc").val();
        var DelFlag = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', CurrRow, 'DelFlag');
        var idDetails = jQuery("#DvPOdetailOIssueDetDetailAllAcc").getDataIDs();

        if (DelFlag == 0) {

            $('#DvPOdetailOIssueDetDetailAcc').find('#' + CurrRow).css('text-decoration', 'line-through');
            $('#DvPOdetailOIssueDetDetailAcc').find('#' + CurrRow).css('color', 'red');
            $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, "DelFlag", 1);
            $("#BtnIssueDeleterowAcc").val('Undo');
        }
        else {
            $("#txtIssueQtyPerAcc").val(0);
            if (validateOrderQtyPerAcc() == false)
                return;
            else if (validateOrderQtyPerAcc() == true) {
                $('#DvPOdetailOIssueDetDetailAcc').find('#' + CurrRow).css('text-decoration', "");
                $('#DvPOdetailOIssueDetDetailAcc').find('#' + CurrRow).css('color', '');
                $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, "DelFlag", 0);
                $("#BtnIssueDeleterowAcc").val('Delete');
            }
        }

    });

    $("#BtnIssueAddAcc").click(function () {
        if (validateIssueRecordAcc() == false)
            return;
        if (validateOrderQtyPerAcc() == false)
            return;

        if ($("#BtnIssueAddAcc").val() == 'Update') {
            UpDateIssueAccdata();
            alertWithoutNotice('Record updated successfully !');
            return;
        }
        var Reccount = 0;
        var mydata = GetDataForIssueAccGrid(0);
        for (var i = 0; i < mydata.length; i++) {
            Reccount += 1;
            jQuery("#DvPOdetailOIssueDetDetailAcc").jqGrid('addRowData', Reccount, mydata[i]);
            if ((mydata[i]['DelFlag'] == 1)) {
                $('#DvPOdetailOIssueDetDetailAcc').find('#' + Reccount).css('text-decoration', 'line-through');
                $('#DvPOdetailOIssueDetDetailAcc').find('#' + Reccount).css('color', 'red');
            }

        }
        alertWithoutNotice('Record added successfully !');
    });
    $("#ChkPONO").change(function () {
        $('#DTPODate').datepicker({
            dateFormat: 'dd-M-yy',
            beforeShowDay: function (date) {
                var day = date.getDay();
                return [day != 0, ''];
            }
        }).datepicker("setDate", "0");

        if ($(this).is(':checked')) {
            $("#TxtPONo").prop('disabled', false);
            $("#DTPODate").prop('disabled', false);
        }
        else {
            $("#TxtPONo").prop('disabled', true);
            $("#DTPODate").prop('disabled', true);
        }
        GeneratePONo();
    });
    $("#TxtPONo").keyup(function () {
        var PoNoarr = $(this).val().split('-');
        var OldPoarr = $(this).prop('title').split('-');

        //   LblPONo
        if (PoNoarr.length == 1) {
            $("#TxtPONo").val(OldPoarr[0] + '-');
            return;
        }

        if (PoNoarr[1].length >= 7) {
            var LastPostring = PoNoarr[1].substring(0, 6);
            $("#TxtPONo").val(OldPoarr[0] + '-' + LastPostring);
        }
        else {
            $("#TxtPONo").val(OldPoarr[0] + '-' + PoNoarr[1]);
        }

        //if ((PoNoarr[1].length > 5)) {
        //    $('#DTPODate').datepicker({
        //        dateFormat: 'dd-M-yy',
        //    }).datepicker("setDate", "0");            
        //}

        //  $('#DTPODate').prop('disabled', true);
        //else {
        //    $('#DTPODate').prop('disabled', false);
        //}

    });
    $("#TxtPONo").blur(function () {
        ValidatePONo(0);
    });
    $("#BtnSave").click(function () {

        var Mode = 0;
        if ($("#BtnSave").val() === 'Update')
            Mode = 1;

        var PONO = $('#TxtPONo').val();
        var CountChar = PONO.match(alphaOnly).length;
        if (CountChar > 4) {
            alert('Please check PO number ! looking invalid');
            return;
        }

        PONO = PONO.split('-');

        if (parseInt(PONO[1].trim()) == 0 || PONO[1].trim() == '00000') {
            alert('Please Defined Series in this Premises !');
            return false;
        }
        var Party = $("#DDLParty").jqxComboBox('val');
        var PaymentTerms = $("#dllPaymentTerms").find("option:selected").val();
        if (PaymentTerms == "" && Party != 338) {
            alert('Select Payment Term !');
            return false;
        }

        //if($("#lblMSMENO").text() == "")
        //{
        //  //  alert('Enter MSME No.');
        //    let text;
        //    if (confirm("Enter MSME No.") == true) {
        //        PartyEdit();
        //        return false;
        //    } else {
        //      //  text = "You canceled!";
        //    }

        //}
        //if($("#lblCategory").text() == "")
        //{
        //   alert('Enter MSME No.');
        //    PartyEdit();
        //    return false;

        //    if (confirm("Enter Cate No.") == true) {
        //        PartyEdit();
        //        return false;
        //    } else {
        //        //  text = "You canceled!";
        //    }

        //}

        var StockType = $("#HStockType").val();
        var TottaxAmt = CalculateTaxtableTotal();

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;


        if (StockType == "Y") {
            if (ValidateStockQtySaving() == false)
                return;
        }

        if (ValidatemainData() == false)
            return;

        if (Mode == 0) {
            if (ValidatePONo(0) == false)
                return;
        }

        var POType = $("#HPOType").val();
        if (POType != 'Ge') {

            if (StockType != 'Y') {
                if (ValiadateSaveGroup() == false)
                    return;
            }

            if (ValidateReqWiseData() == false)
                return;
        }
        else {
            if (ValiadateSave() == false)
                return;
        }

        var TotalAmt = $("#TxtTotalAmt").val();
        var CheckTax = 0;
        if (TottaxAmt > 0 && (TotalAmt == 0 || TotalAmt == '')) {
            CheckTax = 1;

            $('#LblMsg').html('');
            $('#LblMsg').append('Do you want to add Tax Detail !');

            $("#DVConfirm").dialog({
                title: "Warning !",
                width: 330,
                height: 130,
                resizable: false,
                modal: true,
                autoOpen: true,
                buttons: {
                    "Yes": function () {
                        CheckTax = 0;
                        $("#TxtTotalAmt").val(TottaxAmt);
                        $("#DVConfirm").dialog("close");
                        $("#BtnaddTaxt").trigger('click');


                        // CalculateTax();

                        $(this).dialog("close");
                    },
                    "No": function () {
                        CheckTax = 0;
                        FinalSave();
                        //  $(this).dialog("close");

                    }
                }, position: ['center', 'center']

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
        }
        if (CheckTax == 0)
            FinalSave();
    });
    $("#BtnOpen").click(function () {
        var IssueRights = $('#HIssueRights').val();
        if (IssueRights != 1) {
            //  $('#DDLDelAt').prop('disabled', false);
            $('#DDLPOCordinator').prop('disabled', false);
            $('#DDLPOConcernPerson').prop('disabled', false);
        }


        OpenPoForEdit();
        //BindEDitablePO("#DDLEditBuyer", "0", 'Buyer');
        BindEDitablePO("#DDLEditPONo", "3", 'PO#');
        BindEDItablePOGrid();
    });
    $("#btnshowPOEDIT").click(function () {

        $('#LblMode').text('Edit Mode');
        var PrintRights = $('#HPrintRights').val();
        var SaveRights = $('#HSaveRights').val();

        if (PrintRights == 1)
            $("#BtnPrint").show();
        else
            $("#BtnPrint").hide();

        if (SaveRights == 1) {
            $("#BtnSave").show();
        }
        else {
            $("#BtnSave").hide();
        }

        $("#BtnExecute").hide();

        $("#BtnSave").val('Update');
        $("#ChkPONO").attr('disabled', 'disabled');
        $("#DDLFabricType").attr('disabled', 'disabled');
        $("#DDLPurchaseType").attr('disabled', 'disabled');
        $("#DDLPurchaseStatus").attr('disabled', 'disabled');
        $("#TxtPONo").prop('disabled', true);
        $("#DTPODate").prop('disabled', true);

        var POType = $("#HPOType").val();

        // Always Enble  Discussed BY Dillip{

        //$("#DDLPOCordinator").attr('disabled', 'disabled');
        //$("#DDLPOConcernPerson").attr('disabled', 'disabled');

        var idPODetails = jQuery("#DvPONoEdit").getDataIDs();
        if (idPODetails.length <= 0) {
            alertWithoutNotice('No record found to show !');
            return;
        }
        ShowDataONPOSelect();

        if (ValidatePONoEdit() == false) {
            $("#BtnSave").css('display', 'None');
        }
        else {
            $("#BtnSave").show();
        }

    });
    $("#DTPODate").change(function () {
        GeneratePONo();

        if (ValidatePONoEdit() == false) {
            $('#DTPODate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");
            alertWithoutNotice('Try another PO date !');
        }
        $('#DTDelDate').val('');
        $('#DTDelDate').datepicker("option", "minDate", $("#DTPODate").val());

        $('#DTDelEndDate').val('');
        $('#DTDelEndDate').datepicker("option", "minDate", $("#DTPODate").val());

        $('#DTBulkDate').val('');
        $('#DTBulkDate').datepicker("option", "minDate", $("#DTPODate").val());

        $(".CurrDelDate").val('');

        $(".CurrDelDate").datepicker("option", "minDate", $("#DTPODate").val());
        ValidatePONo(0);

    });
    $("#DTDelDate").change(function () {
        $('#DTDelEndDate').val('');
        $('#DTDelEndDate').datepicker("option", "minDate", $("#DTDelDate").val());
    });
    $("#txtOrderQty").blur(function (e) {
        var OrderQty = $("#DVAddNewRecord").data('OrderQty');
        var RecQty = $("#DVAddNewRecord").data('RecQty');

        var IssueQtyF = $("#DVAddNewRecord").data('IssueQtyF');
        var IssueQtyA = $("#DVAddNewRecord").data('IssueQtyA');

        var ShowQty_issue = $("#DVAddNewRecord").data('ShowQty_issue');
        var ShowQty_issueA = $("#DVAddNewRecord").data('ShowQty_issueA');


        if (parseFloat($(this).val()) < parseFloat(RecQty)) {
            $(this).val(OrderQty);
            alertWithoutNotice('Can`t enter less than  ' + RecQty.toFixed(2));
            return;
        }

        if (parseFloat($(this).val()) < parseFloat(IssueQtyF)) {
            $(this).val(OrderQty);
            alertWithoutNotice('Current Qty can`t be less than PO Qty :- ' + IssueQtyF + ', Issued qty is :- ' + ShowQty_issue);

            //alertWithoutNotice('Can`t enter less than  ' + IssueQtyF.toFixed(2));
            return;
        }

        if (parseFloat($(this).val()) < parseFloat(IssueQtyA)) {
            $(this).val(OrderQty);
            alertWithoutNotice('Current Qty can`t be less than PO Qty :- ' + IssueQtyA + ', Issued qty is :- ' + ShowQty_issueA);
            //alertWithoutNotice('Can`t enter less than  ' + IssueQtyA.toFixed(2));
            return;
        }

    });
    $("#txtRate").blur(function () {
        //if ($(this).val() > 500) {
        //    alertWithoutNotice("Can`t be enter more than 500");
        //    $(this).val(0);
        //    return;
        //}

        var PrintId = 0;
        if ($("#DDLPrint").jqxComboBox('getSelectedItem') != null) {
            PrintId = $("#DDLPrint").jqxComboBox('val');
        }

        var Colour = "", ColourId = 0;
        if ($("#DDLColour").jqxComboBox('getSelectedItem') != null) {
            ColourId = $("#DDLColour").jqxComboBox('val');
        }

        var BuyerId = $("#DDLBuyer").find('option:selected').val();
        var StyleId = $("#DDLStyle").find('option:selected').val();
        var KeyNumber = $("#DDLKeyNumber").find('option:selected').val();
        var FabId = $("#DDLFabric").find('option:selected').val();
        var QualityId = $("#DDLQuality").find('option:selected').val();
        var UOMId = $("#DDLUOM").find('option:selected').val();
        var Currency = ($("#DDLCurrency").find('option:selected').text() == '-Select-' ? '' : $("#DDLCurrency").find('option:selected').text());
        var RateType = "";// $('input[type=radio][name=RateType]:checked').val();

        CheckMaxItemWiseMaxPrice(BuyerId, StyleId, KeyNumber, FabId, PrintId, QualityId, ColourId, UOMId, Currency, RateType, $("#txtRate").val());



        if (parseFloat($(this).val()) > parseFloat($("#HMaxOrderPrice").val()) && parseFloat($("#HMaxOrderPrice").val()) > 0) {
            alertWithoutNotice("Maximum Order Price of Existing Orders is " + parseFloat($("#HMaxOrderPrice").val()));
        }

    });
    $("#DDLEditBuyer").change(function () {
        BindEDitablePO("#DDLEditStyle", "1", 'Style');
    });
    $("#DDLEditStyle").change(function () {
        BindEDitablePO("#DDLEditKeyNo", "2", 'Key#');
    });
    $("#DDLEditKeyNo").change(function () {
        BindEDitablePO("#DDLEditPONo", "3", 'PO#');
    });
    $("#btnSearchPOEDIT").click(function () {
        BindEDItablePOGrid();
        $("#BtnShowInstruction").show();
        $("#BtnPrint").show();
    });
    $("#DDLWithFab").change(function () {
        if ($(this).find('option:selected').val() == 2) {
            $("#DDLProcess option[value='2']").remove();
        }
    });
    $("#BtnAddRemarks").click(function () {
        $("#DvRemarks").slideToggle();
    });
    $("#TxtPORemarks").mouseout(function () {
        $("#DvRemarks").slideUp();
    });
    $("#BtnSaveInstrunction").click(function () {
        SavePoInstrunction();
    });
    $("#BtnShowInstruction").click(function () {
        $("#BtnSaveInstrunction").hide();
        if ($("#DDLParty").jqxComboBox('val') != '0')
            BindInstructionRemarks();
        else {
            $("#DDLParty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Please select Vendor !');
        }

    });
    $('#ChkStyleWisePrint').change(function () {
        var DVHeight = $("#DvReportDialog").height();

        if ($(this).prop('checked')) {
            $('#TblStyleWise').css('display', 'block');
            $("#DvReportDialog").animate({ height: (DVHeight + 40) + 'px' }, 500);

        }
        else {
            $('#TblStyleWise').css('display', 'none');
            $("#DvReportDialog").animate({ height: (DVHeight - 40) + 'px' }, 500);

            $("#DvPrintBuyer").jqxComboBox('clearSelection');
            $("#DvPrintStyle").jqxComboBox('clearSelection');
            $("#DvPrintKey_Number").jqxComboBox('clearSelection');
        }
    });
    $('#ChkVendorWisePrint').change(function () {
        var DVHeight = $("#DvReportDialog").height();

        if ($(this).prop('checked')) {
            $('#TblVendorWise').css('display', 'block');
            $("#DvReportDialog").animate({ height: (DVHeight + 40) + 'px' }, 500);

        }
        else {
            $('#TblVendorWise').css('display', 'none');
            $("#DvReportDialog").animate({ height: (DVHeight - 40) + 'px' }, 500);
        }
    });
    $("#BtnPrint").click(function () {

        $('#ChkStyleWisePrint').prop('checked', false);
        $('#ChkVendorWisePrint').prop('checked', false)
        $('#TblVendorWise').css('display', 'none');
        $('#TblStyleWise').css('display', 'none');

        var CurrPONo = $('#TxtPONo').val();
        $('#TxtPrintPONo').val(CurrPONo);
        $('#TxtTOPrintPONo').val(CurrPONo);

        PrintDialogOpen();

    });
    $("#BtnPrintReport").click(function () {
        // var Key_Number = $("#DvPrintKey_Number").jqxComboBox('val');
        var Key_Number = '';
        try {
            Key_Number = GetMultipleValue('DvPrintKey_Number');
        }
        catch (err) {
        }

        if ($('#ChkStyleWisePrint').prop('checked')) {

            if (Key_Number != "") {
                PrintStyleWisePrinting(0);
                return;
            }
            else {
                alert('Please select a Key Number');
                return;
            }
        }

        else if ($('#ChkVendorWisePrint').prop('checked')) {

            var Printvendor = $("#DvPrintvendor").jqxComboBox('val');

            if (Printvendor == '0' || Printvendor == '') {
                $("#DvPrintvendor").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
                alert('Please Select Vendor to Print !');
                return false;
            }
            else {
                PrintVendorWise(0);
                return;
            }


        }
        else {

            var FPONo = $("#TxtPrintPONo").val();
            var SPONo = $("#TxtTOPrintPONo").val();

            PrintPrinting(0);
        }

        //var FPONo = $("#TxtPrintPONo").val();
        //var SPONo = $("#TxtTOPrintPONo").val();

        //var FromLeftPONo = FPONo.substring(0, 5);
        //var FromRightPONo = FPONo.substring(5, FPONo.length);

        //var ToLeftPONO = SPONo.substring(0, 5);
        //var ToPONo = SPONo.substring(5, SPONo.length);

        //var AllPONo = "", AllLockedPO = "";
        //var check = 1;
        //for (var i = FromRightPONo; i <= ToPONo; i++) {
        //    var PrntNo = i.toString();

        //    if (PrntNo.length == 1)
        //        PrntNo = "0000" + i;
        //    else if (PrntNo.length == 2)
        //        PrntNo = "000" + i;
        //    else if (PrntNo.length == 3)
        //        PrntNo = "00" + i;
        //    else if (PrntNo.length == 4)
        //        PrntNo = "0" + i;

        //    var FinishedPONo = FromLeftPONo + PrntNo;
        //    if (ToPONo == FromRightPONo)
        //        check = 0;

        //    if (CheckPOLock(FinishedPONo, check) == true) {
        //        AllPONo += FinishedPONo + ',';
        //    }
        //    else {
        //        AllLockedPO += FinishedPONo + ',';

        //    }
        //}

        //AllPONo = AllPONo.slice(0, -1);
        //AllLockedPO = AllLockedPO.slice(0, -1);

        //if (AllPONo != "") {
        //    var words = AllPONo.split(",");

        //    if (AllLockedPO.trim() != '') {
        //        alert('PO Nos ( ' + AllLockedPO + ' )  Locked ! Please check !');
        //        PrintPOReport(AllPONo, 0);
        //    }
        //    else {
        //        PrintPOReport(AllPONo, 0);
        //    }
        //}
        //else if (AllLockedPO.trim() != '' && check == 1) {
        //    alert('PO Nos ( ' + AllLockedPO + ' )  Locked. Please check !');
        //}

    });
    $("#BtnPreviewReport").click(function () {
        var Key_Number = $("#DvPrintKey_Number").jqxComboBox('val');
        if ($('#ChkStyleWisePrint').prop('checked')) {

            if (Key_Number != "") {
                PrintStyleWisePrinting(1);
                return;
            }
            else {
                alert('Please select a Key Number');
                return;
            }
        }

        else if ($('#ChkVendorWisePrint').prop('checked')) {

            var Printvendor = $("#DvPrintvendor").jqxComboBox('val');
            var FromDate = $("#txtFromDate").val();
            var ToDate = $("#txtToDate").val();

            if (FromDate.trim() == '') {
                $("#txtFromDate").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
                alert('Please Select From date to Print !');
                return false;
            }
            else {
                $("#txtFromDate").css('box-shadow', '');
            }

            if (ToDate.trim() == '') {
                $("#txtToDate").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
                alert('Please Select To date to Print !');
                return false;
            }
            else {
                $("#txtToDate").css('box-shadow', '');
            }

            if (Printvendor == '0' || Printvendor == '') {
                $("#DvPrintvendor").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
                alert('Please Select Vendor to Print !');
                return false;
            }
            else {
                $("#DvPrintvendor").css('box-shadow', '');
            }


            PrintVendorWise(1);
            return;
        }
        else {
            PrintPrinting(1);
        }

        //var FPONo = $("#TxtPrintPONo").val();
        //var SPONo = $("#TxtTOPrintPONo").val();

        //var FromLeftPONo = FPONo.substring(0, 5);
        //var FromRightPONo = FPONo.substring(5, FPONo.length);

        //var ToLeftPONO = SPONo.substring(0, 5);
        //var ToPONo = SPONo.substring(5, SPONo.length);

        //var AllPONo = "", AllLockedPO = "";
        //var check = 1;
        //for (var i = FromRightPONo; i <= ToPONo; i++) {
        //    var PrntNo = i.toString();

        //    if (PrntNo.length == 1)
        //        PrntNo = "0000" + i;
        //    else if (PrntNo.length == 2)
        //        PrntNo = "000" + i;
        //    else if (PrntNo.length == 3)
        //        PrntNo = "00" + i;
        //    else if (PrntNo.length == 4)
        //        PrntNo = "0" + i;

        //    var FinishedPONo = FromLeftPONo + PrntNo;
        //    if (ToPONo == FromRightPONo)
        //        check = 0;

        //    CheckPOLock(FinishedPONo, check);
        //    AllPONo += FinishedPONo + ',';
        //           }

        //AllPONo = AllPONo.slice(0, -1);
        //AllLockedPO = AllLockedPO.slice(0, -1);

        //if (AllPONo != "") {
        //    var words = AllPONo.split(",");

        //    if (AllLockedPO.trim() != '') {
        //        alert('PO Nos ( ' + AllLockedPO + ' )  Locked ! Please check !');
        //        PrintPOReport(AllPONo, 1);
        //    }
        //    else {
        //        PrintPOReport(AllPONo, 1);
        //    }
        //}
        //else if (AllLockedPO.trim() != '' && check == 1) {
        //    alert('PO Nos ( ' + AllLockedPO + ' )  Locked. Please check !');
        //}

    });
    $("#DVReqNO").click(function () {
        var Party = $("#DDLParty").jqxComboBox('val');
        if (Party == '0' || Party == '') {
            $("#DDLParty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Please Select Vendor !');
            return false;
        }
        if ($('#BtnSave').val() != 'Update') {
            $("#DVReqNO").igCombo("option", "disabled", false);
            $("#DVReqNO").igCombo("openDropDown");
        }

    });
    $(document).delegate("#DVReqNO", "igcomboselectionchanging", function (evt, ui) {
        var Party = $("#DDLParty").jqxComboBox('val');
        if (Party == '0' || Party == '') {
            $("#DDLParty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Please Select Vendor !');
            return false;
        }


        if ($('#BtnSave').val() != 'Update') {
            $("#DVReqNO").igCombo("option", "disabled", false);
            $("#DVReqNO").igCombo("openDropDown");
        }

        // SelectUnselectAll('DVReqNO');
    });
    $("#DDLDelAt").change(function () {
        $("#DVDeliveryat").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 150,
            width: 350,
            title: "Delivery At Confirmation",
            buttons: {
                "Yes": function () {
                    $(this).dialog('close');

                },
                "No": function () {
                    $("#DDLDelAt").val(0).find('option:selected');
                    $(this).dialog('close');
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

    });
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
    $("#BtnExecute").on("click", ExecuteHandler);
    $("#BtnImportDetail").on("click", ImportDetailHandler);
    $('#BtnDonePoItemWiseRemarks').click(function () {
        var CurrRowId = $("#DvItemWiseRemarks").data('PoIetmWiseCurrRowID');
        var PoItemRemarks = $('#TxtItemWiseRemarks').val();

        $('#GrdPODetailGrouped').jqGrid('setCell', CurrRowId, 'Remarks', PoItemRemarks);
        //   $('#GrdPODetail').jqGrid('setCell', CurrRowId, 'Remarks', PoItemRemarks);

        $('#TxtPoItemRemarks-' + CurrRowId).val(PoItemRemarks);

        ChangeRemarks(CurrRowId);

        $("#DvItemWiseRemarks").dialog('close');

    });
    $('#LIFabricIssue').click(function () {
        $('#LIAccessoryIssue').removeClass('active');
        $(this).addClass('active');
        $('#TblFabric').show();
        $('#TblAccessory').hide();
        ResetIssuePopup();

    })
    $('#LIAccessoryIssue').click(function () {
        $('#LIFabricIssue').removeClass('active');
        $(this).addClass('active');
        $('#TblFabric').hide();
        $('#TblAccessory').show();
        ResetIssuePopupAcc();
    });
    $('#DDLIssueAccessory').change(function () {
        BindType('DDLIssueType', 0, 0);
        BindCommonDDLForIssueAcc("DDLIssueSize", 2, 0);
    });
    $('#DDLIssueType').jqxComboBox({ source: null, placeHolder: 'Type', width: 120 });
    $('#DDLEditBuyer').jqxComboBox({ source: null, placeHolder: 'Buyer..', width: 120 });
    $('#DDLEditStyle').jqxComboBox({ source: null, placeHolder: 'Style..', width: 120 });
    $('#DDLEditKeyNo').jqxComboBox({ source: null, placeHolder: 'Key#..', width: 120 });
    $('#DDLEditPONo').jqxComboBox({ source: null, placeHolder: 'PO#..', width: 120 });
    $('#DDLEditParty').change(function () {
        BindEDitablePO("#DDLEditBuyer", "0", 'Buyer');
        BindEDitablePO("#DDLEditPONo", "3", 'PO#');
    });
    $('#txtConvunit').keyup(function () {
        if (validateOrderQtyPer() == false)
            return;
    });
    $('#txtConvunitAcc').keyup(function () {
        if (validateOrderQtyPerAcc() == false)
            return;
    });
    $("#BtnaddTaxt").click(function () {
        var TottaxAmt = CalculateTaxtableTotal();
        if (TottaxAmt <= 0) {
            alert('Please enter current PO Qty first to add Tax !');
            return;
        }

        $("#TxtTotalAmt").val(TottaxAmt);
        CalculateTax();

        $("#DlgtaxDetail").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 490,
            width: 405,
            title: "Tax Information"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });
    $('#BtnClose').click(function () {
        $("#DlgtaxDetail").dialog('close');
    });
    $('#BTnFull').click(function () {
        ClickExpand();

        var POType = $("#HPOType").val();

        var curSrc = $(this).attr('src');
        if (curSrc === '/images/Maximize.png') {
            if (POType == "Ge")
                $('#GrdPODetail').jqGrid('setGridHeight', 400);
            else
                $('#GrdPODetailGrouped').jqGrid('setGridHeight', 400);

            $(this).attr('src', '/images/Minimize.png');
            $(window).scrollTop(200);

            $("#GridArea").slideDown();
            $("#GridFilter").slideUp();
            $("#cb1").prop('checked', false);
            $("#cb2").prop('checked', true);
        }
        else {
            if (POType == "Ge")
                $('#GrdPODetail').jqGrid('setGridHeight', 350);
            else
                $('#GrdPODetailGrouped').jqGrid('setGridHeight', 350);

            $(this).attr('src', '/images/Maximize.png');
            $(window).scrollTop(0);
        }
    });
    $('#BtnAllocateStock').click(function () {
        if (ValidateStockQty() == false)
            return;

        TransferStockIntoBuffer();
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
    $('#DDLIssueWidth').jqxComboBox({ source: null, placeHolder: 'Width ...', width: 118 });
    $('#TxtPrintPONo').keyup(function () {
        $('#TxtTOPrintPONo').val($(this).val());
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
    $('#DDLIssueQuality').change(function () {
        var Fabric = $('#DDLIssueFabric').find('option:selected').val();
        var Quality = $(this).find('option:selected').val();

        BindIssueWidth(Fabric, Quality);
    });
    $('#ChkCopyFromMainItems').change(function () {
        var POType = $("#HPOType").val();
        if (POType != 'Ge') {
            if ($(this).prop('checked')) {
                var RowId = $("#DVIssueRecord").data('RowId');

                var Fabric = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Fabric');
                var Quality = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Quality');
                var Process = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Process');
                var Style = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Style');
                var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Key_number');
                var UOM = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOM');
                var POId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'POId');
                var FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'FabricId');
                var QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'QualityId');
                var Print = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Print');
                var PrintId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'PrintId');
                var Colour = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Colour');
                var ColourId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'ColourId');
                var UOMId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOMId');
                var Width = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Width');


                $('#DDLIssueFabric').val(FabricId).find('option:selected');
                $('#DDLIssueUOM').val(UOMId).find('option:selected');
                $("#DDLIssueColour").jqxComboBox('selectItem', ColourId);
                $("#DDLIssuePrint").jqxComboBox('selectItem', PrintId);
                // No Required  Discussed By pawan sir And Dillip

                //$("#DDLIssueProcess option").each(function () {
                //    if ($(this).text() == Process) {
                //        $(this).attr('selected', 'selected');
                //    }
                //});

                var OrderQty = $('#txtGOrderQtyGroup' + RowId).val();

                $("#txtIssueQtyPer").val(100);
                $("#LblIssueOrderQty").text(OrderQty);
                $("#LblIssueOrderQtywithconv").text(OrderQty);
                $("#txtIssueQtyPerAcc").val(100);
                $("#LblIssueOrderQtyAcc").text(OrderQty);
                $("#LblIssueOrderQtyConvAcc").text(OrderQty);

                setTimeout(function () {
                    BindCommonDDLForIssue("DDLIssueQuality", 2, 0, QualityId);
                }, 500);

                $("#DDLIssueWidth input").val(Width);

                $("#txtIssueQtyPer").trigger('keyup');
            }
            else {
                ResetIssuePopup();
            }
        }
        else {

            if ($(this).prop('checked')) {
                var RowId = $("#DVIssueRecord").data('RowId');

                var Fabric = $('#GrdPODetail').jqGrid('getCell', RowId, 'Fabric');
                var Quality = $('#GrdPODetail').jqGrid('getCell', RowId, 'Quality');
                var Process = $('#GrdPODetail').jqGrid('getCell', RowId, 'Process');
                var Style = $('#GrdPODetail').jqGrid('getCell', RowId, 'Style');
                var Key_number = $('#GrdPODetail').jqGrid('getCell', RowId, 'Key_number');
                var UOM = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOM');
                var POId = $('#GrdPODetail').jqGrid('getCell', RowId, 'POId');
                var FabricId = $('#GrdPODetail').jqGrid('getCell', RowId, 'FabricId');
                var QualityId = $('#GrdPODetail').jqGrid('getCell', RowId, 'QualityId');
                var Print = $('#GrdPODetail').jqGrid('getCell', RowId, 'Print');
                var PrintId = $('#GrdPODetail').jqGrid('getCell', RowId, 'PrintId');
                var Colour = $('#GrdPODetail').jqGrid('getCell', RowId, 'Colour');
                var ColourId = $('#GrdPODetail').jqGrid('getCell', RowId, 'ColourId');
                var UOMId = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOMId');
                var Width = $('#GrdPODetail').jqGrid('getCell', RowId, 'Width');


                $('#DDLIssueFabric').val(FabricId).find('option:selected');
                $('#DDLIssueUOM').val(UOMId).find('option:selected');
                $("#DDLIssueColour").jqxComboBox('selectItem', ColourId);
                $("#DDLIssuePrint").jqxComboBox('selectItem', PrintId);

                $("#DDLIssueProcess option").each(function () {
                    if ($(this).text() == Process) {
                        $(this).attr('selected', 'selected');
                    }
                });

                var OrderQty = $('#txtGOrderQty' + RowId).val();

                $("#txtIssueQtyPer").val(100);
                $("#LblIssueOrderQty").text(OrderQty);
                $("#LblIssueOrderQtywithconv").text(OrderQty);
                $("#txtIssueQtyPerAcc").val(100);
                $("#LblIssueOrderQtyAcc").text(OrderQty);
                $("#LblIssueOrderQtyConvAcc").text(OrderQty);

                setTimeout(function () {
                    BindCommonDDLForIssue("DDLIssueQuality", 2, 0, QualityId);
                }, 500);

                $("#DDLIssueWidth input").val(Width);
            }
            else {
                ResetIssuePopup();
            }

        }

    });
    $('#DDLImportDlvTerm').val('0').find('option:selected');
    Bind_Currency();
    BindPrintArea();
    BindPrintBuyer();

    $('input[type=radio][name=RateType]').change(function () {


        var BuyerId = 0;
        var AccId = 0;
        var TypeId = 0;
        var SizeId = 0;
        var ColourId = 0;
        var UOMId = 0;
        var Currency = '';
        var RateType = '';

        var POType = $("#HPOType").val();
        if (POType != 'Ge') {
            RateRowNo = $("#DVApprox").data('RateRowNo');
            BuyerId = $('#GrdPODetailGrouped').jqGrid('getCell', RateRowNo, 'BuyerId');
            FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', RateRowNo, 'FabricId');
            PrintId = $('#GrdPODetailGrouped').jqGrid('getCell', RateRowNo, 'PrintId');
            QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', RateRowNo, 'QualityId');
            ColourId = $('#GrdPODetailGrouped').jqGrid('getCell', RateRowNo, 'ColourId');
            UOMId = $('#GrdPODetailGrouped').jqGrid('getCell', RateRowNo, 'UOMId');
            Currency = $('#GrdPODetailGrouped').jqGrid('getCell', RateRowNo, 'Currency');
            RateType = $('input[type=radio][name=RateType]:checked').val();
        }
        else {

            var PrintId = 0;
            if ($("#DDLPrint").jqxComboBox('getSelectedItem') != null) {
                PrintId = $("#DDLPrint").jqxComboBox('val');
            }

            var ColourId = 0;
            if ($("#DDLColour").jqxComboBox('getSelectedItem') != null) {
                ColourId = $("#DDLColour").jqxComboBox('val');
            }

            var BuyerId = $("#DDLBuyer").find('option:selected').val();
            var StyleId = $("#DDLStyle").find('option:selected').val();
            var KeyNumber = $("#DDLKeyNumber").find('option:selected').val();
            var FabricId = $("#DDLFabric").find('option:selected').val();
            var QualityId = $("#DDLQuality").find('option:selected').val();
            var UOMId = $("#DDLUOM").find('option:selected').val();
            var Currency = ($("#DDLCurrency").find('option:selected').text() == '-Select-' ? '' : $("#DDLCurrency").find('option:selected').text());
            var RateType = "";// $('input[type=radio][name=RateType]:checked').val();



        }

        CheckMaxItemWiseMaxPrice(BuyerId, StyleId, KeyNumber, FabricId, PrintId, QualityId, ColourId, UOMId, Currency, RateType, $("#txtRate").val());

    });
    $('select').on('change', function (e) {
        $(this).css('box-shadow', '');
    });
    $("#DDLIssueProcess").change(function () {
        $(this).css('box-shadow', "");
        var IssueProcess = $("#DDLIssueProcess").find('option:selected').text();

        if (IssueProcess == 'Grey') {
            var PrintId = $("#DDLIssuePrint").jqxComboBox('val');
            var ColourId = $("#DDLIssueColour").jqxComboBox('val');
            if (PrintId != 0 || ColourId != 0) {
                alert('Grey Process can`t select Print/Colour !');
                $("#DDLIssuePrint").jqxComboBox('clearSelection');
                $("#DDLIssueColour").jqxComboBox('clearSelection');
            }
        }

    });
    $('#DDLIssuePrint').on('select', function (event) {
        var args = event.args;
        if (args != undefined) {
            var item = event.args.item;
            if (item != null && item.initialTop != -0) {
                var IssueProcess = $("#DDLIssueProcess").find('option:selected').text();
                if (IssueProcess == 'Grey') {
                    alert('Grey Process can`t select Print/Colour !');
                    $("#DDLIssueProcess").val(0).find('option:selected');
                }

            }
        }
    });
    $('#DDLIssueColour').on('select', function (event) {
        var args = event.args;
        if (args != undefined) {
            var item = event.args.item;
            if (item != null && item.initialTop != -0) {
                var IssueProcess = $("#DDLIssueProcess").find('option:selected').text();
                if (IssueProcess == 'Grey') {
                    alert('Grey Process can`t select Print/Colour !');
                    $("#DDLIssueProcess").val(0).find('option:selected');
                }

            }
        }

    });
    $('#BtnSaveMOQBreakup').click(function () {
        SaveMOQSplitData();
    });
    BindMOQBigLocalData();
    $('#TxtTCSPer').keyup(function () {
        CalculateTax();
    });
});

function PrintDialogOpen() {
    $("#DvReportDialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        width: 650,
        height: 200,
        position: ['center', 'center'],
        title: 'Print PO',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function ExecuteHandler(event) {
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var Party = $("#DDLParty").jqxComboBox('val');
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();

    if (Party == '0' || Party == '') {
        $("#DDLParty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please Select Vendor !');
        return false;
    }
    var ReqNos = GetSelectedItemfromDropDown('DVReqNO');

    if (ReqNos == "") {
        $("#DVReqNO").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please Select Req no !');
        return false;
    }

    if (PurchaseType == 1) {
        if (CheckJobWork(ReqNos, 0) == false)
            return;
    }
    if (CheckWidthDiff(ReqNos, 0) == false)
        return;

    CountAlreadyMAdePO(ReqNos, 0);


    $('#Dvfirstgrid').hide();
    BindPOMainGridEDIt(FabricType, "");
    BindPOGroupedGrid(FabricType, "");

    $("#GridArea").slideDown();
    $("#GridFilter").slideUp();
    $("#cb1").prop('checked', false);
    $("#cb2").prop('checked', true);

    jQuery("#GrdBindMOQSplitAll").jqGrid("clearGridData");
    jQuery("#GrdBindMOQSplit").jqGrid("clearGridData");


    $('#BtnExecute').removeClass('btnNewHighlighted');
    $('#BtnExecute').addClass('Button');


}
function ImportDetailHandler(event) {

    $("#DlgImportCurrency").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 230,
        width: 520,
        title: "Currency...",
        buttons: {
            "Ok": function () {
                $(this).dialog('close');
            },
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}
function FinalSave() {
    $('#LblMsg').html('');
    $('#LblMsg').append('Are you sure to Save  Current Record ?');

    $("#DVConfirm").dialog({
        title: "Warning !",
        width: 330,
        height: 130,
        resizable: false,
        modal: true,
        autoOpen: true,
        buttons: {
            "Confirm": function () {
                $(this).dialog("close");
                $("#BtnSave").hide();
                SavePo();

            },
            "Cancel": function () {
                $(this).dialog("close");

            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

}

function OnLoadCallEditMethod(Knits_Flag, Compcode, Mattype, StockType, Company, Factory, Username, Compname, POType, UserId, PrintRights, SaveRights, ActualDate, IssueRights, MOQBreakup) {
    $('#HMOQBreakup').val(MOQBreakup);
    $('#HActualPODate').val(ActualDate);
    $('#HPrintRights').val(PrintRights);
    $('#HSaveRights').val(SaveRights);
    $('#HIssueRights').val(IssueRights);

    if (SaveRights == 1) {
        $('#BtnSave').show();
        $('#BtnOpen').show();
        $('#BtnNew').show();
    }
    else {
        $('#BtnSave').hide();
        $('#BtnOpen').hide();
        $('#BtnNew').hide();
    }

    if (PrintRights == 1) {
        $('#BtnPrint').show();
    }
    else {
        $('#BtnPrint').hide();
    }



    if (POType == 'Ge') {
        if (Knits_Flag == 'Y') {
            $("#LblmainHeading").text('General Fabric Purchase Order (Knitting)');
        }
        else {
            $("#LblmainHeading").text('General Fabric Purchase Order (Woven)');
        }

        $("#BtnAddrow").show();
        $("#LblReqNoHead").hide();
        $("#LblReqNoColon").hide();
        $("#DVReqNO").hide();
        $("#BtnExecute").hide();
    }
    else if (POType == 'BO') {
        if (StockType == "N") {
            if (Knits_Flag == 'Y')
                $("#LblmainHeading").text('Buyer Fabric Purchase Order (Knitting)');
            else {
                $("#LblmainHeading").text('Buyer Fabric Purchase Order (Woven)');
            }


        }
        else {
            if (Knits_Flag == 'Y')
                $("#LblmainHeading").text('Buyer Stock Allocation Purchase Order (Knitting)');
            else
                $("#LblmainHeading").text('Buyer Stock Allocation Purchase Order (Woven)');
        }

        $("#BtnAddrow").hide();
        $("#BtnExecute").show();
    }

    else if (POType == 'St') {
        if (StockType == "N") {
            if (Knits_Flag == 'Y')
                $("#LblmainHeading").text('SAMPLING PURCHASE ORDER(KNITS) ');
            else {
                $("#LblmainHeading").text('SAMPLING PURCHASE ORDER(WOVEN)');
            }
        }
        else {
            if (Knits_Flag == 'Y')
                $("#LblmainHeading").text('SAMPLING Stock Allocation Purchase Order (Knitting)');
            else
                $("#LblmainHeading").text('SAMPLING Stock Allocation Purchase Order (Woven)');
        }
        $("#BtnAddrow").hide();
        $("#BtnExecute").show();
    }

    if (IssueRights == 1) {
        $('#BtnNew').hide();
        $('#BtnSave').val('Update');
        $('#BtnSave').show();
        $("#DDLParty").jqxComboBox({ disabled: true });
        $('#DDLPOCordinator').prop('disabled', true);
        $('#DDLPOConcernPerson').prop('disabled', true);
        $('#DTDelEndDate').prop('disabled', true);
        $('#DTDelDate').prop('disabled', true);
        $('#DTBulkDate').prop('disabled', true);
        $("#DDLDelAt").prop('disabled', true);

        $('#BtnaddTaxt').prop('disabled', true);
        $('#BtnShowInstruction').prop('disabled', true);
        $('#BtnAddRemarks').prop('disabled', true);
        $('#BtnAddrow').hide();
    }


    if (Knits_Flag == '' || Compcode == '' || Mattype == '' || Company == '' || Username == '' || Compname == '') {
        alertWithoutNotice('Session Expired !');
        return;
    }

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $('#TxtPIDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#DTPODate').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShowDay: function (date) {
            var day = date.getDay();
            return [day != 0, ''];
        }
    }).datepicker("setDate", "0");

    $('#DTPODate').val(ActualDate);


    $('#DTDelDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: $('#DTPODate').val()
    }).datepicker("setDate", "15");

    $('#DTDelEndDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: $('#DTPODate').val()
    }).datepicker("setDate", "15");

    $('#DTBulkDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: $('#DTPODate').val()
    });

    $('#txtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
        changeMonth: true,
        changeYear: true
    }).datepicker("setDate", "0");

    $('#txtToDate').datepicker({
        dateFormat: 'dd-M-yy',
        changeMonth: true,
        changeYear: true
    }).datepicker("setDate", "0");

    $("#HUserId").val(UserId);
    $("#HKnits_Flag").val(Knits_Flag);
    $("#HCompcode").val(Compcode);
    $("#HMatType").val(Mattype);
    $("#HStockType").val(StockType);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);
    $("#HPOType").val(POType);

    try {
        //  BindPurchaseType();
        BindPurchaseStatus(POType);
        BindPOGrid();
        BindDelAt();

        BindCoordinator();

        if (POType == 'Ge') {
            BindCommonDDL("DDLFabric", 1, 0, 0, 0, 0, 0, 0);
            BindCommonDDL("DDLBuyer", 5, 0, 0, 0, 0, 0, 0);
            BindCommonDDL("DDLUOM", 4, 0, 0, 0, 0, 0, 0);
            BindPrint('DDLPrint', 0, 0);
            BindColour("DDLColour", 0, 0);
        }

        BindIssueGrid();
        BindIssueGridAll();
        BindIssueAccGrid();
        BindIssueAccGridAll();
        // BindPrintArea();
        // RemoveHighlighted();
    }
    catch (err) {
    }


    BindParty();
    BindReqNoNO('');

    BindCommonDDLForIssueAcc("DDLIssueAccessory", 1, 0);
    BindCommonDDLForIssueAcc("DDLIssueProcessAcc", 3, 0);
    BindCommonDDLForIssueAcc("DDLIssueUOMAcc", 4, 0);
    // BindColour('DDLIssueColourAcc', 0, 0);
    BindIssueColour('DDLIssueColourAcc', 0, 0);
    BindEDitablePO("#DDLEditParty", "5", 'Party');

    BindCommonDDLForIssue("DDLIssueFabric", 1, 0, 0);
    BindCommonDDLForIssue("DDLIssueUOM", 4, 0, 0);
    BindCommonDDLForIssue("DDLIssueProcess", 3, 0, '');
    BindIssuePrint("DDLIssuePrint", 0, 0);
    BindIssueColour("DDLIssueColour", 0, 0);


    GeneratePONo();

    BindTaxtcriteria("#DDLCustomDutyPer", "GST");
    BindTaxtcriteria("#DDLFType", "");
}
function GeneratePONo() {
    var Compcode = $("#HCompcode").val();

    var Process = $("#DDLFabricType").find('option:selected').text();
    var Knits_Flag = $("#HKnits_Flag").val();
    var POStatus = $("#DDLPurchaseStatus").find('option:selected').val();
    if (typeof POStatus === 'undefined') {
        POStatus = 2;
    }
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    if (typeof PurchaseType === 'undefined') {
        PurchaseType = 1;
    }
    var MatType = $("#HMatType").val();
    var StockType = $("#HStockType").val();
    var PODate = $("#DTPODate").val();



    $.ajax({
        type: 'POST',
        url: URL + "/GeneratePONo",
        data: "{Process:" + JSON.stringify(Process) + ",PurchaseType:" + JSON.stringify(PurchaseType) + ",Compcode:" + JSON.stringify(Compcode) + " ,Knits_Flag:" + JSON.stringify(Knits_Flag) + ",PurchaseStatus:" + JSON.stringify(POStatus) + " ,MatType:" + JSON.stringify(MatType) + ",StockType:" + JSON.stringify(StockType) + ",Date:" + JSON.stringify(PODate) + " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#TxtPONo").val(response.d);
            $("#TxtPONo").prop('title', response.d);
            var LeftStr = (response.d).split('-');
            $('#LblPONo').text(LeftStr[0]);
        }
    });

}
function BindParty() {
    var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
    var Mattype = $("#HMatType").val();
    var StockType = $("#HStockType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindParty",
            contentType: "application/json; charset=utf-8",
            data: { PurchaseType: JSON.stringify(PurchaseType), Mattype: JSON.stringify(Mattype), StockType: JSON.stringify(StockType) },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $('#DDLParty').jqxComboBox({ selectedIndex: -1, source: sou, dropDownHeight: 300, dropDownWidth: 350, displayMember: "DataValue", valueMember: "DataId", width: 200, height: 25, placeHolder: 'Vendor ...', searchMode: 'startswithignorecase', autoComplete: true, selectionMode: "dropDownList" });
                $("#DvPrintvendor").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 400, displayMember: "DataValue", valueMember: "DataId", width: 300, height: 25, placeHolder: 'Vendor ...', searchMode: 'startswithignorecase', autoComplete: true, selectionMode: "dropDownList" });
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
function BindCommonDDL(ctrl, Bind, selval, Fabric, FabricType, Quality, Buyer, Style) {

    if (Fabric == 0) {

        Fabric = $("#DDLFabric").find('option:selected').val();
        if (typeof Fabric === 'undefined' || Fabric === null) {
            Fabric = 0;
        }
    }
    if (FabricType == 0) {

        FabricType = $("#DDLFabricType").find('option:selected').text();
        if (typeof FabricType === 'undefined' || FabricType === null) {
            FabricType = 0;
        }
    }
    if (Quality == 0) {
        Quality = $("#DDLQuality").find('option:selected').val();

        if (typeof Quality === 'undefined' || Quality === null) {
            Quality = 0;
        }
    }
    if (Buyer == 0) {
        Buyer = $("#DDLBuyer").find('option:selected').val();
        if (typeof Buyer === 'undefined' || Buyer === null) {
            Buyer = 0;
        }
    }
    if (Style == 0) {
        Style = $("#DDLStyle").find('option:selected').val();
        if (typeof Style === 'undefined' || Style === null) {
            Style = 0;
        }
    }

    var POType = $("#HKnits_Flag").val();

    $('#' + ctrl).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCommonDropDown",

            contentType: "application/json; charset=utf-8",
            data: { Bind: JSON.stringify(Bind), Fabric: JSON.stringify(Fabric), FabricType: JSON.stringify(FabricType), Buyer: JSON.stringify(Buyer), style: JSON.stringify(Style), Quality: JSON.stringify(Quality), POType: JSON.stringify(POType) },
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
function BindPOGrid() {

    var PrintColour = false;
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    if (FabricType == 'Grey')
        PrintColour = true;
    var POType = $("#HPOType").val();
    var OrderHeadName = "Order Qty";
    var POTypeHide = true;
    var EditMode = false;
    if (POType == "BO" || POType == "St") {
        OrderHeadName = 'Tot. Required';
        POTypeHide = false;
        EditMode = true;
    }

    $('#GrdPODetail').jqGrid('GridUnload');
    $("#GrdPODetail").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Req#', 'Fabric', 'Print', 'Colour', 'Quality', 'Process'

            , '<span title="' + OrderHeadName + '">' + OrderHeadName + '</span>'
            , '<span title="Already Made">Already Made </span>'
            , '<span title="To be made">To be made</span>'

            , '<span title="' + OrderHeadName + '">' + OrderHeadName + '</span>'
            , '<span title="Already Made">Already Made </span>'
            , '<span title="To be made">To be made</span>'

            , 'MOQ', '<span title="Current Po">Current Po</span>'
            , 'Rate', 'Del.Date', 'UOM', '', 'Remarks', 'Buyer', 'Style', 'Key Number'
            , 'Width', 'L_Size', 'With Fab', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'Req_No', index: 'Req_No', align: 'Left', width: 65, hidden: POTypeHide },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60, hidden: PrintColour },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60, hidden: PrintColour },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60, formatter: TxtOrderQty, hidden: true },
            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 60, formatter: Alreadymade, hidden: true },
            { name: 'POToBeMade', index: 'POToBeMade', align: 'right', width: 60, formatter: POToBeMade, hidden: true },

            { name: 'OrderQtyDisp', index: 'OrderQtyDisp', align: 'right', width: 60, formatter: TxtOrderQtyDisp },
            { name: 'AlreadymadeDisp', index: 'AlreadymadeDisp', align: 'right', width: 60, formatter: AlreadymadeDisp, hidden: POTypeHide },
            { name: 'POToBeMadeDisp', index: 'POToBeMadeDisp', align: 'right', width: 60, formatter: POToBeMadeDisp, hidden: POTypeHide },

            { name: 'MOQ', index: 'MOQ', align: 'right', width: 40, formatter: CurrentMOQ, hidden: POTypeHide },
            { name: 'CurrentPO', index: 'CurrentPO', align: 'right', width: 60, formatter: CurrentPOQty, hidden: POTypeHide },
            { name: 'Rate', index: 'Rate', align: 'right', width: 40, formatter: TxtRate },
            { name: 'DelDate', index: 'DelDate', align: 'left', width: 90, formatter: RowWiseDelDate, hidden: true },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 1, hidden: true },
            { name: 'RemarksText', index: 'RemarksText', align: 'left', width: 80, formatter: TxtPoItemRemarks, },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
            { name: 'Style', index: 'Style', align: 'left', width: 70, },
            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },
            { name: 'Width', index: 'Width', align: 'right', width: 40, },
            { name: 'L_Size', index: 'L_Size', align: 'right', width: 40, formatter: TxtLSize, },
            { name: 'WithFab', index: 'WithFab', align: 'center', width: 40, hidden: PrintColour, },
            { name: 'lnkIssue', index: 'lnkIssue', align: 'right', width: 40, formatter: lnkIssue, hidden: PrintColour, hidden: EditMode },
            { name: 'lnkEdit', index: 'lnkEdit', align: 'right', width: 40, formatter: LnkEdit, hidden: EditMode },
            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'QualityId', index: 'FabricId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'StyleId', index: 'StyleId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'POId', index: 'POId', hidden: true },
            { name: 'ValidRow', index: 'ValidRow', hidden: true },
            { name: 'RecQty', index: 'RecQty', hidden: true },
            { name: 'Approx', index: 'Approx', hidden: true },
            { name: 'Currency', index: 'Currency', hidden: true },
            { name: 'CurrencyType', index: 'CurrencyType', hidden: true },
            { name: 'FOC', index: 'FOC', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true, },
            { name: 'PoRemarks', index: 'PoRemarks', hidden: true, },
            { name: 'ReqId', index: 'ReqId', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'DECIMALS', index: 'DECIMALS', hidden: true, editoptions: { defaultValue: '0' } },

            { name: 'IssueQtyF', index: 'IssueQtyF', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'IssueQtyA', index: 'IssueQtyA', hidden: true, editoptions: { defaultValue: '0' } },

            { name: 'ShowQty_issue', index: 'ShowQty_issue', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'ShowQty_issueA', index: 'ShowQty_issueA', hidden: true, editoptions: { defaultValue: '0' } },

            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true, },
            { name: 'Fin_Width', index: 'Fin_Width', hidden: true, },
            { name: 'Edp_No', index: 'Edp_No', hidden: true, },
            { name: 'Issue_Flag', index: 'Issue_Flag', hidden: true, },
            { name: 'FinWidth', index: 'FinWidth', hidden: true, },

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
function lnkIssue(cellvalue, options, rowObject) {
    var Classname = (rowObject.WithFab == 'Y' ? "Hide" : "Show");
    return '<a href="javascript:void(0)" id="AlnkIssuepop' + options.rowId + '" onclick="OpenIssuepop(this,' + options.rowId + ')" class=' + Classname + '>Issue</a>';
    //return '<a href="javascript:void(0)" id="AlnkIssuepop' + options.rowId + '" onclick="OpenIssuepop(this,' + options.rowId + ')">Issue</a>';
}
function lnkIssueGroup(cellvalue, options, rowObject) {
    var Classname = (rowObject.WithFab == 'Y' ? "Hide" : "Show");
    return '<a href="javascript:void(0)" id="AlnkIssueGrouppop' + options.rowId + '" onclick="OpenIssuepopGroup(this,' + options.rowId + ')"  class=' + Classname + '>Issue</a>';
    // return '<a href="javascript:void(0)" id="AlnkIssueGrouppop' + options.rowId + '" onclick="OpenIssuepopGroup(this,' + options.rowId + ')" >Issue</a>';

}
function LnkEdit(cellvalue, options, rowObject) {
    var IssueRights = $('#HIssueRights').val();
    if (IssueRights == 1)
        return "";
    else
        return '<a href="javascript:void(0)" id="AlnkEdit' + options.rowId + '" onclick="OpenEdit(this,' + options.rowId + ',' + rowObject.OrderQty + ',' + rowObject.ValidRow + ',' + rowObject.RecQty + ',' + rowObject.IssueQtyF + ',' + rowObject.IssueQtyA + ')">Edit</a>';
}
function LnkEditGroup(cellvalue, options, rowObject) {
    var IssueRights = $('#HIssueRights').val();
    if (IssueRights == 1)
        return "";
    else
        return '<a href="javascript:void(0)" id="AlnkGroupEdit' + options.rowId + '" onclick="OpenEdit(this,' + options.rowId + ',' + rowObject.OrderQty + ',' + rowObject.ValidRow + ',' + rowObject.RecQty + ',' + rowObject.IssueQtyF + ',' + rowObject.IssueQtyA + ')">Edit</a>';
}
function TxtOrderQtyDisp(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtGOrderQtyDisp' + options.rowId + '" value=' + rowObject.OrderQtyDisp + ' title=' + rowObject.OrderQtyDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtGOrderQtyDisp' + options.rowId + '" value=' + rowObject.OrderQtyDisp + ' title=' + rowObject.OrderQtyDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';

}
function POToBeMadeDisp(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtPOToBeMadeDisp' + options.rowId + '" value=' + rowObject.POToBeMadeDisp + ' title=' + rowObject.POToBeMadeDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtPOToBeMadeDisp' + options.rowId + '" value=' + rowObject.POToBeMadeDisp + ' title=' + rowObject.POToBeMadeDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function AlreadymadeDisp(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtAlreadymadeDisp' + options.rowId + '" value=' + rowObject.AlreadymadeDisp + ' title=' + rowObject.AlreadymadeDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtAlreadymadeDisp' + options.rowId + '" value=' + rowObject.AlreadymadeDisp + ' title=' + rowObject.AlreadymadeDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';


}
function TxtOrderQtyDispGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtGOrderQtyDispGroup' + options.rowId + '" value=' + rowObject.OrderQtyDisp + ' title=' + rowObject.OrderQtyDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtGOrderQtyDispGroup' + options.rowId + '" value=' + rowObject.OrderQtyDisp + ' title=' + rowObject.OrderQtyDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';

}
function POToBeMadeDispGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtPOToBeMadeDispGroup' + options.rowId + '" value=' + rowObject.POToBeMadeDisp + ' title=' + rowObject.POToBeMadeDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtPOToBeMadeDispGroup' + options.rowId + '" value=' + rowObject.POToBeMadeDisp + ' title=' + rowObject.POToBeMadeDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function AlreadymadeDispGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtAlreadymadeDispGroup' + options.rowId + '" value=' + rowObject.AlreadymadeDisp + ' title=' + rowObject.AlreadymadeDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtAlreadymadeDispGroup' + options.rowId + '" value=' + rowObject.AlreadymadeDisp + ' title=' + rowObject.AlreadymadeDisp + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function TxtOrderQty(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtGOrderQty' + options.rowId + '" value=' + rowObject.OrderQty + ' title=' + rowObject.OrderQty + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtGOrderQty' + options.rowId + '" value=' + rowObject.OrderQty + ' title=' + rowObject.OrderQty + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';

}
function TxtOrderQtyGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtGOrderQtyGroup' + options.rowId + '" value=' + rowObject.OrderQty + ' title=' + rowObject.OrderQty + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtGOrderQtyGroup' + options.rowId + '" value=' + rowObject.OrderQty + ' title=' + rowObject.OrderQty + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';

}
function Alreadymade(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtAlreadymade' + options.rowId + '" value=' + rowObject.Alreadymade + ' title=' + rowObject.Alreadymade + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtAlreadymade' + options.rowId + '" value=' + rowObject.Alreadymade + ' title=' + rowObject.Alreadymade + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';

}
function AlreadymadeGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtAlreadymadeGroup' + options.rowId + '" value=' + rowObject.Alreadymade + ' title=' + rowObject.Alreadymade + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtAlreadymadeGroup' + options.rowId + '" value=' + rowObject.Alreadymade + ' title=' + rowObject.Alreadymade + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';


}
function POToBeMade(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtPOToBeMade' + options.rowId + '" value=' + rowObject.POToBeMade + ' title=' + rowObject.POToBeMade1 + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtPOToBeMade' + options.rowId + '" value=' + rowObject.POToBeMade + ' title=' + rowObject.POToBeMade1 + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function POToBeMadeGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    if (POType == 'Ge')
        return '<input type="text" id="txtPOToBeMadeGroup' + options.rowId + '" value=' + rowObject.POToBeMade + ' title=' + rowObject.POToBeMade1 + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtPOToBeMadeGroup' + options.rowId + '" value=' + rowObject.POToBeMade + ' title=' + rowObject.POToBeMade1 + ' style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function TxtPoItemRemarks(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    var IssueRights = $('#HIssueRights').val();
    if (IssueRights == 1)
        return '<input type="text" id="TxtPoItemRemarks-' + options.rowId + '" value="' + rowObject.Remarks + '"  style="text-align:left;width:95%" disabled="disabled" onfocus="OpenPoRemarks(' + options.rowId + ')" >';
    else
        return '<input type="text" id="TxtPoItemRemarks-' + options.rowId + '" value="' + rowObject.Remarks + '"  style="text-align:left;width:95%"  onfocus="OpenPoRemarks(' + options.rowId + ')" >';

}
function TxtLSize(cellvalue, options, rowObject) {
    var Mode = 0;
    if ($("#BtnSave").val() === 'Update')
        Mode = 1;
    var IssueRights = $('#HIssueRights').val();
    if (Mode == 1) {
        //|| parseFloat(rowObject.IssueQtyF) > 0 || parseFloat(rowObject.IssueQtyA) > 0 Removed Mr Dillip Kumar Raj
        // Again Check implemented By Dillip and pawan sir 30-Nov-2020 against Mail FW: Pls. issue greige to mill against attached order's Santosh Singh
        if (parseFloat(rowObject.RecQty) > 0) {// || parseFloat(rowObject.IssueQtyF) > 0 || parseFloat(rowObject.IssueQtyA) > 0) {  as Per Dillip Check Remove 01-Oct-2021
            $('#DDLDelAt').prop('disabled', true);
            $("#DDLParty").jqxComboBox({ disabled: true });
        }
    }
    var POType = $("#HPOType").val();
    if (POType == 'Ge' || IssueRights == 1)
        return '<input type="text" id="txtL_Size' + options.rowId + '" value=' + rowObject.L_Size + '  style="text-align:right;width:31px"  onclick="this.select();" onblur="SizeChange(' + options.rowId + ',this.value);" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtL_Size' + options.rowId + '" value=' + rowObject.L_Size + '  style="text-align:right;width:31px"  onclick="this.select();" onblur="SizeChange(' + options.rowId + ',this.value);" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function TxtLSizeGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    var IssueRights = $('#HIssueRights').val();

    if (POType == 'Ge' || IssueRights == 1)
        return '<input type="text" id="txtL_SizeGroup' + options.rowId + '" value=' + rowObject.L_Size + '  style="text-align:right;width:31px" onblur="SizeChange(' + options.rowId + ',this.value);"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtL_SizeGroup' + options.rowId + '" value=' + rowObject.L_Size + '  style="text-align:right;width:31px" onblur="SizeChange(' + options.rowId + ',this.value);"  onclick="this.select();" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function CurrentPOQty(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    var IssueRights = $('#HIssueRights').val();

    if (POType == 'Ge' || IssueRights == 1)
        return '<input type="text" id="txtCurrentPOQty' + options.rowId + '" value="' + rowObject.CurrentPO + '" title="' + rowObject.CurrentPO + '" style="text-align:right;width:48px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtCurrentPOQty' + options.rowId + '" value="' + rowObject.CurrentPO + '" title="' + rowObject.CurrentPO + '"  style="text-align:right;width:48px"  onclick="this.select();" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}

function CurrentPOQtyGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    var StockType = $("#HStockType").val();
    var IssueRights = $('#HIssueRights').val();

    if (POType == 'Ge' || IssueRights == 1)
        return '<input type="text" id="txtCurrentPOQtyGroup' + options.rowId + '" value="' + rowObject.CurrentPO + '"  title="' + rowObject.CurrentPO + '" class="CurrentPOQtyGClass"  onclick="this.select();" disabled="disabled" onblur="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St') {
        if (StockType == "N")
            return '<input type="text" id="txtCurrentPOQtyGroup' + options.rowId + '" value="' + rowObject.CurrentPO + '"  title="' + rowObject.CurrentPO + '"  class="CurrentPOQtyGClass"  onclick="this.select();"  onblur="BlurCurrentPOQty(' + options.rowId + ',this.value)"  onkeyup="ChangeCurrentPOQty(' + options.rowId + ',this.value)"  onkeypress="return restrictInput(this, event,  integerOnly,3);">';
        else {
            var Retstring = "";
            Retstring = '<input type="text" class="CCurrQty" id="txtCurrentPOQtyGroup' + options.rowId + '" value="' + rowObject.CurrentPO + '"  title="' + rowObject.CurrentPO + '"  style="text-align:right;width:30px;vertical-align: top;"  onclick="this.select();"  onblur="BlurCurrentPOQty(' + options.rowId + ',this.value)"  onkeyup="ChangeCurrentPOQty(' + options.rowId + ',this.value)"  onkeypress="return restrictInput(this, event,  integerOnly,3);">';
            Retstring += '<img src="../../images/Allocate.png" class="Callocate" onclick="openstock(' + options.rowId + ');" title="Stock Allocate" />';
            Retstring += '<input  type="hidden" id="HAllocatedStock' + options.rowId + '" value="0" /> ';
            return Retstring;
        }
    }
}

function CurrentMOQ(cellvalue, options, rowObject) {
    var IssueRights = $('#HIssueRights').val();

    var POType = $("#HPOType").val();
    if (POType == 'Ge' || IssueRights == 1)
        return '<input type="text" id="txtCurrentMOQ' + options.rowId + '" value=' + rowObject.MOQ + '  style="text-align:right;width:30px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtCurrentMOQ' + options.rowId + '" value=' + rowObject.MOQ + '  style="text-align:right;width:30px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function CurrentMOQGroup(cellvalue, options, rowObject) {
    var POType = $("#HPOType").val();
    var IssueRights = $('#HIssueRights').val();

    var css = "";
    if (parseFloat(rowObject.Moq_Allowed) == 0)
        css = 'disabled = "disabled"';

    if (POType == 'Ge' || IssueRights == 1)
        return '<input type="text" id="txtCurrentMOQGroup' + options.rowId + '" value=' + rowObject.MOQ + '  class="MOQGClass"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="txtCurrentMOQGroup' + options.rowId + '" value=' + rowObject.MOQ + ' class="MOQGClass" ' + css + ' onclick="this.select();" onkeyup="MOQChange(' + options.rowId + ',this.value);" onblur="MOQBlurEvent(' + options.rowId + ',this.value);"  onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
}
function RowWiseDelDate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtRowDeldate' + options.rowId + '" class="CurrDelDate" style="width:90px;">';
}
function RowWiseDelDateGroup(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtRowDeldateGroup' + options.rowId + '" onchange="DelDateChange(' + options.rowId + ',this.value);" class="CurrDelDate" style="width:75px;" readonly="readonly">';
}
function TxtRate(cellvalue, options, rowObject) {
    var IssueRights = $('#HIssueRights').val();
    var POType = $("#HPOType").val();
    if (POType == 'Ge' || IssueRights == 1)
        return '<input type="text" id="TxtGRateQty' + options.rowId + '" value=' + rowObject.Rate + ' style="text-align:right;width:30px"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="TxtGRateQty' + options.rowId + '" value=' + rowObject.Rate + ' style="text-align:right;width:30px"  onclick="this.select();" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';


}
function TxtRateGroup(cellvalue, options, rowObject) {
    var Disabledstr = "";
    if ($("#BtnSave").val() === 'Update') {
        Disabledstr = "disabled=disabled"
    }

    var IssueRights = $('#HIssueRights').val();

    var POType = $("#HPOType").val();
    if (POType == 'Ge' || IssueRights == 1)
        return '<input type="text" id="TxtGRateQtyGroup' + options.rowId + '" value=' + rowObject.Rate + ' class="RateQtyGClass"  onclick="this.select();" disabled="disabled" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';
    else if (POType == 'BO' || POType == 'St')
        return '<input type="text" id="TxtGRateQtyGroup' + options.rowId + '" value=' + rowObject.Rate + ' class="RateQtyGClass"  onclick="this.select();" ' + Disabledstr + ' onblur="ChangeRatePOQty(' + options.rowId + ',this.value)" onkeypress="return restrictInput(this, event,  integerOnly,' + rowObject.DECIMALS + ');">';

}
function GetDataForGrid(DelFlag) {
    var GridJdata = new Array();
    var LastIndex = 0;
    var idDetails = jQuery("#GrdPODetail").getDataIDs();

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

                "Fabric": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Fabric')
                , "FabricId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FabricId')
                , "Quality": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Quality')
                , "QualityId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'QualityId')
                , "Process": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Process')
                , "Rate": $("#TxtGRateQty" + RowNo).val()

                , "OrderQty": $("#txtGOrderQty" + RowNo).val()
                , "Alreadymade": $("#txtAlreadymade" + RowNo).val()
                , "POToBeMade": $("#txtPOToBeMade" + RowNo).val()

                , "OrderQtyDisp": $("#txtGOrderQty" + RowNo).val()
                , "AlreadymadeDisp": $("#txtAlreadymade" + RowNo).val()
                , "POToBeMadeDisp": $("#txtPOToBeMade" + RowNo).val()

                , "POToBeMade1": $("#txtPOToBeMade" + RowNo).val()
                , "CurrentPO": $("#txtCurrentPOQty" + RowNo).val()
                , "MOQ": $("#txtCurrentMOQ" + RowNo).val()
                , "UOM": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'UOMId')
                , "Remarks": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Remarks')
                , "Buyer": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Buyer')
                , "BuyerId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'BuyerId')
                , "Style": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Style')
                , "StyleId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'StyleId')
                , "Key_number": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Key_number')
                , "Width": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Width')
                , "FinWidth": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FinWidth')
                , "L_Size": $("#txtL_Size" + RowNo).val()
                , "Print": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Print')
                , "Colour": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Colour')
                , "PrintId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ColourId')
                , "WithFab": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'WithFab')
                , "POId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'POId')
                , "ValidRow": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ValidRow')
                , "RecQty": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'RecQty')
                , "Approx": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Approx')
                , "Currency": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Currency')
                , "CurrencyType": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'CurrencyType')
                , "FOC": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FOC')
                , "DelFlag": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "PoRemarks": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'PoRemarks')
                , "ReqId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ReqId')
                , "DECIMALS": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'DECIMALS')
                , "ProcessWf": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ProcessWf')
                , "Edp_No": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Edp_No')
            }


        }
        jQuery("#GrdPODetail").jqGrid("clearGridData");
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
            , "OrderQty": ($("#txtOrderQty").val() == '' ? '0' : $("#txtOrderQty").val())
            , "Alreadymade": "0"
            , "POToBeMade": "0"

            , "OrderQtyDisp": ($("#txtOrderQty").val() == '' ? '0' : $("#txtOrderQty").val())
            , "AlreadymadeDisp": "0"
            , "POToBeMadeDisp": "0"

            , "POToBeMade1": "0"
            , "CurrentPO": "0"
            , "MOQ": "0"
            , "UOM": ($("#DDLUOM").find('option:selected').text() == '-Select-' ? '' : $("#DDLUOM").find('option:selected').text())
            , "UOMId": $("#DDLUOM").find('option:selected').val()
            , "Remarks": $("#TxtRemraks").val()
            , "Buyer": ($("#DDLBuyer").find('option:selected').text() == '-Select-' ? '' : $("#DDLBuyer").find('option:selected').text())
            , "BuyerId": $("#DDLBuyer").find('option:selected').val()
            , "Style": ($("#DDLStyle").find('option:selected').text() == '-Select-' ? '' : $("#DDLStyle").find('option:selected').text())
            , "StyleId": $("#DDLStyle").find('option:selected').val()
            , "Key_number": ($("#DDLKeyNumber").find('option:selected').text() == '-Select-' ? '' : $("#DDLKeyNumber").find('option:selected').text())
            , "Width": ($("#DDLWidth").find('option:selected').text() == '-Select-' ? '0' : $("#DDLWidth").find('option:selected').text())
            , "FinWidth": ($("#DDLFinWidth").find('option:selected').text() == '-Select-' ? '0' : $("#DDLFinWidth").find('option:selected').text())
            , "L_Size": $("#TxtL_size").val()
            , "Print": Print //$("#DDLPrint").jqxComboBox('val') //($("#DDLPrint").find('option:selected').text() == '-Select-' ? '' : $("#DDLPrint").find('option:selected').text())
            , "Colour": Colour //($("#DDLColour").find('option:selected').text() == '-Select-' ? '' : $("#DDLColour").find('option:selected').text())
            , "PrintId": PrintId  //$("#DDLPrint").find('option:selected').val()
            , "ColourId": ColourId  //$("#DDLColour").find('option:selected').val()
            , "WithFab": ($("#DDLWithFab").find('option:selected').text() == '-Select-' ? '' : $("#DDLWithFab").find('option:selected').text())
            , "POId": "0"
            , "ValidRow": "1"
            , "RecQty": "0"
            , "Approx": ($("#ChkApproxRate").is(':checked') == true ? '1' : '0')
            , "Currency": ($("#DDLCurrency").find('option:selected').text() == '-Select-' ? '' : $("#DDLCurrency").find('option:selected').text())
            , "CurrencyType": ($("#DDLCurrencyType").find('option:selected').text() == '-Select-' ? '' : $("#DDLCurrencyType").find('option:selected').text())
            , "FOC": ($("#chkFOC").is(':checked') == true ? 'Y' : 'N')
            , "DelFlag": "0"
            , "PoRemarks": ""
            , "ReqId": "0"
            , "DECIMALS": "0"
            , "ProcessWf": ""
            , "Edp_No": ""
        }
    }


    return GridJdata;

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

            //if (checkdot > 0) {
            //    if ($(myfield).val().substring($(myfield).val().indexOf('.')).length > checkdot) {
            //        return false;
            //    }
            //}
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
function BindPrint(ObjectName, ids, IDVal) {
    BindPrintApi(ObjectName, { dropDownWidth: 250, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Print ...', autoComplete: true, searchMode: 'startswithignorecase' });

}
function BindColour(ObjectName, ids, IDVal) {
    BindColourApi(ObjectName, { dropDownWidth: 250, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Colour ...', autoComplete: true, searchMode: 'startswithignorecase' });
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
function BindPurchaseStatus(POType) {

    $('#DDLPurchaseStatus').find('option').remove();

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
                    if (POType == 'BO') {
                        if (this.PurchaseStatus.trim() == 'MILL MADE')
                            $('#DDLPurchaseStatus').append($("<option selected='selected'></option>").attr("value", this.id).text(this.PurchaseStatus));
                        else
                            $('#DDLPurchaseStatus').append($("<option></option>").attr("value", this.id).text(this.PurchaseStatus));
                    }
                    else if (POType == 'St') {
                        if (this.PurchaseStatus.trim() == 'SAMPLE')
                            $('#DDLPurchaseStatus').append($("<option selected='selected'></option>").attr("value", this.id).text(this.PurchaseStatus));
                        else
                            $('#DDLPurchaseStatus').append($("<option></option>").attr("value", this.id).text(this.PurchaseStatus));
                    }
                    else {
                        if (this.PurchaseStatus.trim() == 'PROCESS')
                            $('#DDLPurchaseStatus').append($("<option selected='selected'></option>").attr("value", this.id).text(this.PurchaseStatus));
                        else
                            $('#DDLPurchaseStatus').append($("<option></option>").attr("value", this.id).text(this.PurchaseStatus));
                    }


                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function CopySelectedRow(SelId) {

    var GridJdata = new Array();

    var idDetails = jQuery("#GrdPODetail").getDataIDs();
    ArrIndex = 0;
    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {
            GridJdata[ArrIndex] = {

                "Fabric": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Fabric')
                , "FabricId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FabricId')
                , "Quality": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Quality')
                , "QualityId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'QualityId')
                , "Process": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Process')
                , "Rate": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Rate')
                , "OrderQty": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'OrderQty')
                , "UOM": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'UOMId')
                , "Remarks": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Remarks')
                , "Buyer": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Buyer')
                , "BuyerId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'BuyerId')
                , "Style": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Style')
                , "StyleId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'StyleId')
                , "Key_number": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Key_number')
                , "Width": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Width')
                , "L_Size": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'L_Size')
                , "Print": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Print')
                , "Colour": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Colour')
                , "PrintId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ColourId')
                , "WithFab": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'WithFab')
                , "FinWidth": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FinWidth')
            }
            if (SelId == (j + 1)) {
                j--;
                SelId = 0;
            }

            ArrIndex += 1;

        }
        jQuery("#GrdPODetail").jqGrid("clearGridData");

    }



    return GridJdata;
}
function OpenEdit(Ctrl, RowId, OrderQty, ValidRow, RecQty, IssueQtyF, IssueQtyA) {
    var DelFlag = $('#GrdPODetail').jqGrid('getCell', RowId, 'DelFlag');

    var ShowQty_issue = $('#GrdPODetail').jqGrid('getCell', RowId, 'ShowQty_issue');
    var ShowQty_issueA = $('#GrdPODetail').jqGrid('getCell', RowId, 'ShowQty_issueA');

    $("#DVAddNewRecord").find("input,button,textarea,select").attr("disabled", "disabled");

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

    var PurchasetYpe = $("#DDLPurchaseType").find('option:selected').val();

    if (PurchasetYpe == 2)
        $("#TrImportCurrency").css('display', 'none');
    else {
        $("#TrImportCurrency").css('display', '');
        //   Bind_Currency();
    }

    RebindAtEditMode(RowId, ValidRow);

    $("#DVAddNewRecord").data('DelFlag', DelFlag);
    $("#DVAddNewRecord").data('RowId', RowId);
    $("#DVAddNewRecord").data('OrderQty', OrderQty);
    $("#DVAddNewRecord").data('RecQty', RecQty);
    $("#DVAddNewRecord").data('IssueQtyF', IssueQtyF);
    $("#DVAddNewRecord").data('IssueQtyA', IssueQtyA);

    $("#DVAddNewRecord").data('ShowQty_issue', ShowQty_issue);
    $("#DVAddNewRecord").data('IssueQtyA', ShowQty_issueA);

    $("#DVAddNewRecord").data('ValidRow', ValidRow);
    $("#DVAddNewRecord").attr('disabled', 'disabled');


    $("#DVAddNewRecord").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 350,
        width: 900,
        title: "Edit Record"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

}
function RebindAtEditMode(rowId, ValidRow) {
    var j = rowId - 1;

    var idDetails = jQuery("#GrdPODetail").getDataIDs();

    var Fabric = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Fabric');
    var FabricId = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FabricId');
    var Quality = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Quality');
    var QualityId = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'QualityId');
    var Process = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Process');
    //var Rate = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Rate');
    //var OrderQty = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'OrderQty');
    var Rate = $('#TxtGRateQty' + rowId).val();
    var OrderQty = $('#txtGOrderQty' + rowId).val();

    var UOM = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'UOM');
    var UOMId = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'UOMId');
    var Remarks = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Remarks');
    var Buyer = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Buyer');
    var BuyerId = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'BuyerId');
    var Style = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Style');
    var StyleId = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'StyleId');
    var Key_number = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Key_number');
    var Width = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Width');
    var FinWidth = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Fin_Width');
    // var L_Size = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'L_Size');
    var L_Size = $('#txtL_Size' + rowId).val();
    var Print = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Print');
    var Colour = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Colour');
    var PrintId = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'PrintId');
    var ColourId = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ColourId');
    var WithFab = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'WithFab');

    var Approx = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Approx');
    var Currency = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Currency');
    var CurrencyType = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'CurrencyType');
    var FOC = $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FOC');

    BindCommonDDL("DDLProcess", 3, Process, FabricId, 0, QualityId, BuyerId, StyleId);

    $("#DDLColour").jqxComboBox('selectItem', ColourId);
    $("#DDLPrint").jqxComboBox('selectItem', PrintId);


    var UniQueItem = Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM;
    $("#DVAddNewRecord").data('OldUniQueItem', UniQueItem);
    $("#DDLFabric").val(FabricId).attr('selected', 'selected');
    if (Approx == 1)
        $("#ChkApproxRate").prop('checked', true);
    else
        $("#ChkApproxRate").prop('checked', false);


    if (FOC == 'Y')
        $("#chkFOC").prop('checked', true);
    else
        $("#chkFOC").prop('checked', false);

    $("#DDLCurrency option").each(function () {
        if ($(this).text() == Currency) {
            $(this).attr('selected', 'selected');
        }
    });

    $("#DDLCurrencyType option").each(function () {
        if ($(this).text() == CurrencyType) {
            $(this).attr('selected', 'selected');
        }
    });

    BindCommonDDL("DDLQuality", 2, QualityId, FabricId, 0, QualityId, BuyerId, StyleId);

    if ($("#HKnits_Flag").val() == 'N') {
        $("#DDLFabric").attr('disabled', 'disabled');
        $("#DDLQuality").attr('disabled', 'disabled');
    }
    $("#DDLBuyer").val(BuyerId).attr("selected", "selected");

    if (WithFab == 'Y') {
        $("#DDLProcess option[value='Process']").remove();
    }
    else {
        if (Process == 'Process')
            $("#DDLProcess").append('<option val="Process" selected="selected">Process</option>');
        else {
            $("#DDLProcess").append('<option val="Process">Process</option>');
        }
    }


    $("#DDLWithFab option").each(function () {
        if ($(this).text() == WithFab) {
            $(this).attr('selected', 'selected');
        }
    });


    $("#txtRate").val(Rate);
    $("#txtOrderQty").val(OrderQty);
    $("#DDLUOM").val(UOMId).attr("selected", "selected");


    BindCommonDDL("DDLStyle", 6, StyleId, FabricId, 0, QualityId, BuyerId, StyleId);
    BindCommonDDL("DDLWidth", 8, Width, FabricId, 0, QualityId, BuyerId, StyleId);
    BindCommonDDL("DDLFinWidth", 8, FinWidth, FabricId, 0, QualityId, BuyerId, StyleId);
    //   $("#DDLWidth").val(Width).attr("selected", "selected");

    $("#DDLStyle").val(StyleId).attr("selected", "selected");
    BindCommonDDL("DDLKeyNumber", 7, Key_number, FabricId, 0, QualityId, BuyerId, StyleId);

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

    $("#DVAddNewRecord").find("input,button,textarea,select").attr("disabled", false);

    $("#DDLColour").jqxComboBox({ disabled: false });
    $("#DDLPrint").jqxComboBox({ disabled: false });

    if ($("#BtnSave").val() === 'Update') {
        $("#txtRate").attr('disabled', 'disabled');
        $("#ChkApproxRate").attr('disabled', 'disabled');
    }

    $("#TxtL_size").val(L_Size);
    $("#TxtRemraks").val(Remarks);

}
function ClearCtrlPop() {

    $("#DDLFabric").val(0).attr('selected', 'selected');
    $("#DDLQuality").val(0).attr("selected", "selected");
    $("#DDLProcess").val(0).attr("selected", "selected");
    //  $("#TxtPrint").val('-Select-');
    //   $("#TxtColour").val('-Select-');
    $("#DDLPrint").jqxComboBox('clearSelection');
    $("#DDLColour").jqxComboBox('clearSelection');

    // $("#DDLPrint").val(0).attr("selected", "selected");
    // $("#DDLColour").val(0).attr("selected", "selected");

    $("#txtRate").val(0);
    $("#txtOrderQty").val(0);
    $("#DDLUOM").val(0).attr("selected", "selected");
    $("#DDLBuyer").val(0).attr("selected", "selected");
    $("#DDLStyle").val(0).attr("selected", "selected");
    $("#DDLKeyNumber").val(0).attr("selected", "selected");
    $("#DDLWidth").val(0).attr("selected", "selected");
    $("#TxtL_size").val(100);
    $("#TxtRemraks").val('');

    $("#ChkApproxRate").prop('checked', true);
    $("#chkFOC").prop('checked', false);
    $("#DDLCurrency").val(0).attr("selected", "selected");
    $("#DDLCurrencyType").val(0).attr("selected", "selected");


}
function UpdateCurrentRow(Row) {
    var j = Row - 1;
    var idDetails = jQuery("#GrdPODetail").getDataIDs();


    var Fabric = ($("#DDLFabric").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLFabric").find('option:selected').text());
    var FabricId = $("#DDLFabric").find('option:selected').val();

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
    var FinWidth = ($("#DDLFinWidth").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLFinWidth").find('option:selected').text());
    var L_Size = $("#TxtL_size").val();
    var Print = "", PrintId = 0;

    if ($("#DDLPrint").jqxComboBox('getSelectedItem') != null) {
        Print = $("#DDLPrint").jqxComboBox('getSelectedItem').label;
        PrintId = $("#DDLPrint").jqxComboBox('val');
    }

    var Colour = "", ColourId = 0;
    if ($("#DDLPrint").jqxComboBox('getSelectedItem') != null) {
        Colour = $("#DDLColour").jqxComboBox('getSelectedItem').label;
        ColourId = $("#DDLColour").jqxComboBox('val');
    }
    // var Print = ($("#DDLPrint").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLPrint").find('option:selected').text());
    // var Colour = ($("#DDLColour").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLColour").find('option:selected').text());
    // var PrintId = $("#DDLPrint").find('option:selected').val();
    //   var ColourId = $("#DDLColour").find('option:selected').val();
    var WithFab = ($("#DDLWithFab").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLWithFab").find('option:selected').text());

    var Approx = ($("#ChkApproxRate").is(':checked') == true ? '1' : '0');
    var Currency = ($("#DDLCurrency").find('option:selected').text() == '-Select-' ? ' ' : $("#DDLCurrency").find('option:selected').text());
    var CurrencyType = ($("#DDLCurrencyType").find('option:selected').text() == '-Select-' ? '' : $("#DDLCurrencyType").find('option:selected').text());
    var FOC = ($("#chkFOC").is(':checked') == true ? 'Y' : 'N');



    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Fabric', Fabric);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'FabricId', FabricId);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Quality', Quality);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'QualityId', QualityId);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Process', Process);
    $("#TxtGRateQty" + Row).val(Rate)

    $("#txtGOrderQty" + Row).val(OrderQty);
    $("#txtAlreadymade" + Row).val(0);
    $("#txtPOToBeMade" + Row).val(0);

    $("#txtGOrderQtyDisp" + Row).val(OrderQty);
    $("#txtAlreadymadeDisp" + Row).val(0);
    $("#txtPOToBeMadeDisp" + Row).val(0);


    $("#txtPOToBeMade" + Row).attr('title', 0);
    $("#txtCurrentPOQty" + Row).val(0)
    $("#txtCurrentMOQ" + Row).val(0)
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'UOM', UOM);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'UOMId', UOMId);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Remarks', Remarks);
    $('#TxtPoItemRemarks-' + idDetails[j]).val(Remarks);

    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Buyer', Buyer);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'BuyerId', BuyerId);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Style', Style);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'StyleId', StyleId);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Key_number', Key_number);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Width', Width);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'FinWidth', FinWidth);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Fin_Width', FinWidth);
    $("#txtL_Size" + Row).val(L_Size);
    // $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'L_Size', L_Size);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Print', Print);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Colour', Colour);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'PrintId', PrintId);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'ColourId', ColourId);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'WithFab', WithFab);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Approx', Approx);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'Currency', Currency);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'CurrencyType', CurrencyType);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'FOC', FOC);
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'DelFlag', "0");

    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'PoRemarks', "");
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'ReqId', "0");
    $('#GrdPODetail').jqGrid('setCell', idDetails[j], 'DECIMALS', "0");

    var Classname = (WithFab == 'Y' ? "Hide" : "Show");
    $("#AlnkIssuepop" + Row).removeClass();
    $("#AlnkIssuepop" + Row).addClass(Classname);

    var NewUniQueItem = Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM;
    var OldUniQueItem = $("#DVAddNewRecord").data('OldUniQueItem');

    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var GetUniqueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UniQueItem');
        if (GetUniqueItem == OldUniQueItem)
            $('#DvPOdetailOIssueDetDetailAll').jqGrid('setCell', CurrRow, 'UniQueItem', NewUniQueItem);
    }

}
function OpenIssuepop(Ctrl, RowId) {
    $("#HIssueQtyWithShrink").val(0);

    $("#DVIssueRecord").find("input,button,textarea,select").attr("disabled", "disabled");
    var DelFlag = $('#GrdPODetail').jqGrid('getCell', RowId, 'DelFlag');
    if (DelFlag == 1) {
        alertWithoutNotice('Record has been Deleted !');
        return;
    }
    ROwHighLighted(RowId);

    $("#BtnIssueDeleterow").css('display', 'none');
    $("#BtnIssueAdd").css('display', 'none');
    $("#BtnIssueAddAcc").css('display', 'none');
    $("#BtnIssueAdd").val('Add');
    $("#BtnIssueAddAcc").val('Add');

    $('#LIAccessoryIssue').removeClass('active');
    $('#LIFabricIssue').addClass('active');
    $('#TblFabric').show();
    $('#TblAccessory').hide();
    $("#DVIssueRecord").data('RowId', RowId);

    //  var OrderQty = $('#txtCurrentPOQty' + RowId).val();

    var OrderQty = $('#txtGOrderQty' + RowId).val();
    $("#LblOrderQty").text(OrderQty);
    $("#LblOrderQtyAcc").text(OrderQty);

    var Req_No = $('#GrdPODetail').jqGrid('getCell', RowId, 'Req_No');
    var Fabric = $('#GrdPODetail').jqGrid('getCell', RowId, 'Fabric');
    var Quality = $('#GrdPODetail').jqGrid('getCell', RowId, 'Quality');
    var Process = $('#GrdPODetail').jqGrid('getCell', RowId, 'Process');
    var Style = $('#GrdPODetail').jqGrid('getCell', RowId, 'Style');
    var Key_number = $('#GrdPODetail').jqGrid('getCell', RowId, 'Key_number');
    var UOM = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOM');
    var Width = $('#GrdPODetail').jqGrid('getCell', RowId, 'Width');
    var POId = $('#GrdPODetail').jqGrid('getCell', RowId, 'POId');
    var FabricId = $('#GrdPODetail').jqGrid('getCell', RowId, 'FabricId');
    var QualityId = $('#GrdPODetail').jqGrid('getCell', RowId, 'QualityId');
    var Print = $('#GrdPODetail').jqGrid('getCell', RowId, 'Print');
    var PrintId = $('#GrdPODetail').jqGrid('getCell', RowId, 'PrintId');
    var Colour = $('#GrdPODetail').jqGrid('getCell', RowId, 'Colour');
    var ColourId = $('#GrdPODetail').jqGrid('getCell', RowId, 'ColourId');
    var UOMId = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOMId');


    var UniQueItem = Req_No + Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM + Width;

    $("#DVIssueRecord").data('UniQueItem', UniQueItem);
    var ItemName = Req_No + ' ' + Fabric + ' ' + Print + ' ' + Colour + ' ' + Quality + ' ' + Process + ' ' + UOM + ' ' + Width;

    $("#DVIssueRecord").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 550,
        width: 840,
        beforeClose: function () {
            //var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();

            //var GrdQtyPer = 0;

            //for (var j = 0; j < idDetails.length; j++) {
            //    var RowId = j + 1;
            //    var DelFlag = parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'DelFlag'));
            //    if (DelFlag == 1)
            //        continue;

            //    GrdQtyPer += parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'QtyPer'));

            //}
            //if (GrdQtyPer != 100 && idDetails.length > 0) {
            //    alertWithoutNotice('Qty not matched please check !');
            //    return false;
            //}

        },
        close: function (ev, ui) {
            ExchangeallSmallDatatoBig(); //for Delete Big Grid data by that Item and add from small Grid
            ExchangeallSmallDatatoBigAcc(); // Accessory Issue
        },
        title: "Material to be issue against selected PO" + "<span style='Padding-left:50px;color:#955a5a;'>" + ItemName + "</span>"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

    //BindCommonDDLForIssue("DDLIssueFabric", 1, 0, FabricId);
    //BindCommonDDLForIssue("DDLIssueProcess", 3, 0, Process);
    //BindCommonDDLForIssue("DDLIssueUOM", 4, 0, UOMId);
    //BindIssuePrint("DDLIssuePrint", 0, PrintId);
    //BindIssueColour("DDLIssueColour", 0, ColourId);

    //$('#DDLIssueFabric').val(FabricId).find('option:selected');
    //$('#DDLIssueUOM').val(UOMId).find('option:selected');
    //$("#DDLIssueColour").jqxComboBox('selectItem', ColourId);
    //$("#DDLIssuePrint").jqxComboBox('selectItem', PrintId);
    //$("#DDLIssueProcess option").each(function () {
    //    if ($(this).text() == Process) {
    //        $(this).attr('selected', 'selected');
    //    }
    //});
    //Case of Not Kniting 

    $("#BtnIssueAdd").css('display', '');
    $("#BtnIssueAddAcc").css('display', '');

    $("#DVIssueRecord").find("input,button,textarea,select").attr("disabled", false);

    var Knits_Flag = $("#HKnits_Flag").val();
    // if (Knits_Flag == 'N') {
    //  $("#DDLIssueFabric").attr('disabled', 'disabled');
    $("#txtIssueQtyPer").val(100);
    // $("#txtIssueQtyPer").attr('disabled', 'disabled');
    $("#LblIssueOrderQty").text(OrderQty);
    $("#LblIssueOrderQtywithconv").text(OrderQty);

    //  $("#DDLIssueAccessory").attr('disabled', 'disabled');
    $("#txtIssueQtyPerAcc").val(100);
    // $("#txtIssueQtyPerAcc").attr('disabled', 'disabled');
    $("#LblIssueOrderQtyAcc").text(OrderQty);
    $("#LblIssueOrderQtyConvAcc").text(OrderQty);
    //}

    GetDataFromBigToSmall();//Refiltering data from Big grid to small grid
    GetDataFromBigToSmallAcc();// Accessory Issue

    // BindCommonDDLForIssue("DDLIssueQuality", 2, 0, QualityId);

    ResetIssuePopup();
    //  ResetIssuePopupAcc();
}
function OpenIssuepopGroup(Ctrl, RowId) {
    //  $("#DVIssueRecord").find("input,button,textarea,select").attr("disabled", "disabled");


    var DelFlag = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'DelFlag');
    if (DelFlag == 1) {
        alertWithoutNotice('Record has been Deleted !');
        return;
    }

    $('#ChkCopyFromMainItems').prop('checked', false);

    ROwHighLighted(RowId);

    $("#BtnIssueDeleterow").css('display', 'none');
    $("#BtnIssueAdd").css('display', 'none');
    $("#BtnIssueAddAcc").css('display', 'none');
    $("#BtnIssueAdd").val('Add');
    $("#BtnIssueAddAcc").val('Add');

    $('#LIAccessoryIssue').removeClass('active');
    $('#LIFabricIssue').addClass('active');
    $('#TblFabric').show();
    $('#TblAccessory').hide();


    $("#DVIssueRecord").data('RowId', RowId);

    var OrderQty = $('#txtCurrentPOQtyGroup' + RowId).val();

    // var OrderQty = $('#txtGOrderQtyGroup' + RowId).val();
    $("#LblOrderQty").text(OrderQty);
    $("#LblOrderQtyAcc").text(OrderQty);
    var Req_No = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Req_No');
    var Fabric = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Fabric');
    var Quality = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Quality');
    var Process = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Process');
    var Style = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Style');
    var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Key_number');
    var UOM = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOM');
    var Width = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Width');
    var POId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'POId');
    var FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'FabricId');
    var QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'QualityId');
    var Print = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Print');
    var PrintId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'PrintId');
    var Colour = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Colour');
    var ColourId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'ColourId');
    var UOMId = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOMId');

    var UniQueItem = Req_No + Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM + Width;
    $("#DVIssueRecord").data('UniQueItem', UniQueItem);
    var ItemName = Req_No + ' ' + Fabric + ' ' + Print + ' ' + Colour + ' ' + Quality + ' ' + Process + ' ' + UOM + ' ' + Width;

    $("#DVIssueRecord").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 530,
        width: 840,
        beforeClose: function () {
            //var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();

            //var GrdQtyPer = 0;

            //for (var j = 0; j < idDetails.length; j++) {
            //    var RowId = j + 1;
            //    var DelFlag = parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'DelFlag'));
            //    if (DelFlag == 1)
            //        continue;

            //    GrdQtyPer += parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'QtyPer'));

            //}
            //if (GrdQtyPer != 100 && idDetails.length > 0) {
            //    alertWithoutNotice('Qty not matched please check !');
            //    return false;
            //}

        },
        close: function (ev, ui) {

            ExchangeallSmallDatatoBig(); //for Delete Big Grid data by that Item and add from small Grid
            ExchangeallSmallDatatoBigAcc(); // Accessory Issue
        },
        //title: "Material to be issue against selected PO" + "<span style='Padding-left:50px;color:#955a5a;'>" + ItemName + "</span>"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");


    $("#BtnIssueAdd").css('display', '');
    $("#BtnIssueAddAcc").css('display', '');

    var Knits_Flag = $("#HKnits_Flag").val();
    $("#txtIssueQtyPer").val(100);
    $("#LblIssueOrderQty").text(OrderQty);
    $("#LblIssueOrderQtywithconv").text(OrderQty);
    $("#txtIssueQtyPerAcc").val(100);
    $("#LblIssueOrderQtyAcc").text(OrderQty);
    $("#LblIssueOrderQtyConvAcc").text(OrderQty);

    GetDataFromBigToSmall();//Refiltering data from Big grid to small grid
    GetDataFromBigToSmallAcc();// Accessory Issue

    ResetIssuePopup();

}
function BindIssueGrid() {

    $('#DvPOdetailOIssueDetDetail').jqGrid('GridUnload')
    $("#DvPOdetailOIssueDetDetail").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Process', 'UOM', 'Qty(%)', 'Order Qty',
            'Shrink', 'Total Qty', '', '', '', '', '', '', 'Issue', '', '', '', '', '', ''],
        colModel: [
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60, },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60, },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Width', index: 'Width', align: 'right', width: 40 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'QtyPer', index: 'QtyPer', align: 'right', width: 40 },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 40 },
            { name: 'Shrinkage', index: 'Shrinkage', align: 'right', width: 40 },
            { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 40 },
            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'QualityId', index: 'FabricId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'UniQueItem', index: 'UniQueItem', hidden: true },
            { name: 'IssueCheck', index: 'IssueCheck', align: 'center', width: 10 },
            { name: 'IssueId', index: 'IssueId', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true, },
            { name: 'IssueQty', index: 'IssueQty', hidden: true, },
            { name: 'UnitConv', index: 'UnitConv', hidden: true, },
            { name: 'OrderQtyWithConv', index: 'OrderQtyWithConv', hidden: true, },
            { name: 'IssueQtywithShrink', index: 'IssueQtywithShrink', hidden: true, },


        ],
        height: 250,
        width: 800,
        rowNum: 40000,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
        },
        ondblClickRow: function (ids) {
            ReSelectToUpdateIssue(ids);

        }
    });

}
function BindCommonDDLForIssue(ctrl, Bind, selectKey, SelVal) {

    var Fabric = $("#DDLIssueFabric").find('option:selected').val();
    if (typeof Fabric === 'undefined' || Fabric === null) {
        Fabric = 0;
    }

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    if (typeof FabricType === 'undefined' || FabricType === null) {
        FabricType = 0;
    }
    var Quality = $("#DDLIssueQuality").find('option:selected').val();

    if (typeof Quality === 'undefined' || Quality === null) {
        Quality = 0;
    }
    var Buyer = 0;
    var Style = 0;

    var POType = $("#HKnits_Flag").val();
    $('#' + ctrl).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCommonDropDown",

            contentType: "application/json; charset=utf-8",
            data: { Bind: JSON.stringify(Bind), Fabric: JSON.stringify(Fabric), FabricType: JSON.stringify(FabricType), Buyer: JSON.stringify(Buyer), style: JSON.stringify(Style), Quality: JSON.stringify(Quality), POType: JSON.stringify(POType) },
            dataType: "json",
            async: true,
            success: function (response) {
                //if (selectKey == 1)
                $('#' + ctrl).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));

                $.each(response.d, function () {
                    if (selectKey == 0) {
                        if (Bind == 1)
                            $("#HDecimal").val(this.Title);

                        if (SelVal == this.Dataid)
                            $('#' + ctrl).append($("<option selected='true' title='" + this.Title + "'></option>").attr("value", this.Dataid).text(this.DataValue));
                        else {
                            $('#' + ctrl).append($("<option title='" + this.Title + "'></option>").attr("value", this.Dataid).text(this.DataValue));
                        }
                        // selectKey = 1;
                    }
                    else
                        $('#' + ctrl).append($("<option title='" + this.Title + "'></option>").attr("value", this.Dataid).text(this.DataValue));

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindIssuePrint(ObjectName, ids, IDVal) {
    BindPrintApi(ObjectName, { SelectedValue: IDVal, dropDownWidth: 250, dropDownHeight: 200, width: 120, height: 25, placeHolder: 'Print ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindIssueColour(ObjectName, ids, IDVal) {
    BindColourApi(ObjectName, { SelectedValue: IDVal, dropDownWidth: 250, dropDownHeight: 200, width: 120, height: 25, placeHolder: 'Colour ...', searchMode: 'containsignorecase', autoComplete: true });
}
function GetDataForIssueGrid(DelFlag) {
    var GridJdata = new Array();
    var LastIndex = 0;
    var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();
    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {
            GridJdata[j] = {

                "Fabric": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Fabric')
                , "FabricId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'FabricId')
                , "Quality": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Quality')
                , "QualityId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'QualityId')
                , "Process": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Process')
                , "UOM": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UOMId')
                , "UnitConv": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UnitConv')
                , "QtyPer": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'QtyPer')
                , "OrderQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'OrderQty')
                , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv')
                , "Shrinkage": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Shrinkage')
                , "TotalQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'TotalQty')
                , "UniQueItem": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UniQueItem')
                , "Print": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Print')
                , "PrintId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'PrintId')
                , "Colour": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Colour')
                , "ColourId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'ColourId')
                , "IssueCheck": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'IssueCheck')
                , "IssueId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'IssueId')
                , "DelFlag": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "IssueQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'IssueQty')
                , "Width": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Width')

            }


        }
        jQuery("#DvPOdetailOIssueDetDetail").jqGrid("clearGridData");
        LastIndex = idDetails.length;
    }
    var Colour = "";
    var ColourId = 0;
    if ($("#DDLIssueColour").jqxComboBox('getSelectedItem') != null) {
        Colour = ($("#DDLIssueColour").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssueColour").jqxComboBox('getSelectedItem').label);
        ColourId = $("#DDLIssueColour").jqxComboBox('val');
    }

    var Print = "";
    var PrintId = 0;
    if ($("#DDLIssuePrint").jqxComboBox('getSelectedItem') != null) {
        Print = ($("#DDLIssuePrint").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssuePrint").jqxComboBox('getSelectedItem').label);
        PrintId = $("#DDLIssuePrint").jqxComboBox('val');
    }
    var Width = $("#DDLIssueWidth input").val();

    if (DelFlag != 1) {
        var UniQueItem = $("#DVIssueRecord").data('UniQueItem');

        GridJdata[LastIndex] = {

            "Fabric": ($("#DDLIssueFabric").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueFabric").find('option:selected').text())
            , "FabricId": $("#DDLIssueFabric").find('option:selected').val()
            , "Quality": ($("#DDLIssueQuality").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueQuality").find('option:selected').text())
            , "QualityId": $("#DDLIssueQuality").find('option:selected').val()
            , "Process": $("#DDLIssueProcess").find('option:selected').text()
            , "UOM": ($("#DDLIssueUOM").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueUOM").find('option:selected').text())
            , "UOMId": $("#DDLIssueUOM").find('option:selected').val()
            , "UnitConv": $("#txtConvunit").val()
            , "QtyPer": $("#txtIssueQtyPer").val()
            , "OrderQty": $("#LblIssueOrderQty").text()
            , "OrderQtyWithConv": $("#LblIssueOrderQtywithconv").text()
            , "OrderQtyConv": $("#LblIssueOrderQtywithconv").text()
            , "Shrinkage": $("#txtShrinkPer").val()
            , "TotalQty": $("#LblTotalQty").text()
            , "UniQueItem": UniQueItem
            , "Print": Print
            , "Colour": Colour
            , "PrintId": PrintId
            , "ColourId": ColourId
            , "IssueCheck": ($("#ChkIssue").is(':checked') == true ? 'Y' : 'N')
            , "IssueId": "0"
            , "DelFlag": "0"
            , "IssueQty": "0"
            , "Width": Width
        }
    }


    return GridJdata;

}
function GetDataForIssueAccGrid(DelFlag) {
    var GridJdata = new Array();
    var LastIndex = 0;
    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAcc").getDataIDs();
    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {
            GridJdata[j] = {

                "Accessory": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'Accessory')
                , "AccId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'AccId')
                , "Type": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'Type')
                , "TypeId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'TypeId')
                , "Size": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'Size')
                , "SizeId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'SizeId')
                , "Colour": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'Colour')
                , "ColourId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'ColourId')
                , "Process": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'Process')
                , "UOM": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'UOMId')
                , "QtyPer": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'QtyPer')
                , "OrderQty": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'OrderQty')
                , "Shrinkage": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'Shrinkage')
                , "TotalQty": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'TotalQty')
                , "UniQueItem": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'UniQueItem')
                , "IssueCheck": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'IssueCheck')
                , "IssueId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'IssueId')
                , "DelFlag": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "IssueQty": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'IssueQty')
                , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv')
                , "UnitConv": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'UnitConv')
            }


        }
        jQuery("#DvPOdetailOIssueDetDetailAcc").jqGrid("clearGridData");
        LastIndex = idDetails.length;
    }
    var Type = '', TypeId = 0;
    if ($("#DDLIssueType").jqxComboBox('getSelectedItem') != null) {
        Type = ($("#DDLIssueType").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssueType").jqxComboBox('getSelectedItem').label);
        TypeId = $("#DDLIssueType").jqxComboBox('val');
    }
    if (TypeId == 0)
        Type = ' ';

    var Colour = '', ColourId = 0;
    if ($("#DDLIssueColourAcc").jqxComboBox('getSelectedItem') != null) {
        Colour = ($("#DDLIssueColourAcc").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssueType").jqxComboBox('getSelectedItem').label);
        ColourId = $("#DDLIssueColourAcc").jqxComboBox('val');
    }
    if (ColourId == 0)
        Colour = ' ';

    if (DelFlag != 1) {
        var UniQueItem = $("#DVIssueRecord").data('UniQueItem');

        GridJdata[LastIndex] = {

            "Accessory": ($("#DDLIssueAccessory").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueAccessory").find('option:selected').text())
            , "AccId": $("#DDLIssueAccessory").find('option:selected').val()
            , "Size": ($("#DDLIssueSize").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueSize").find('option:selected').text())
            , "SizeId": $("#DDLIssueSize").find('option:selected').val()
            , "Process": $("#DDLIssueProcessAcc").find('option:selected').text()
            , "UOM": ($("#DDLIssueUOMAcc").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueUOMAcc").find('option:selected').text())
            , "UOMId": $("#DDLIssueUOMAcc").find('option:selected').val()
            , "UnitConv": $("#txtConvunitAcc").val()
            , "QtyPer": $("#txtIssueQtyPerAcc").val()
            , "OrderQty": $("#LblIssueOrderQtyAcc").text()
            , "OrderQtyWithConv": $("#LblIssueOrderQtyConvAcc").text()
            , "Shrinkage": $("#txtShrinkPerAcc").val()
            , "TotalQty": $("#LblTotalQtyAcc").text()
            , "UniQueItem": UniQueItem
            , "Type": Type
            , "Colour": Colour
            , "TypeId": TypeId
            , "ColourId": ColourId
            , "IssueCheck": ($("#ChkIssueAcc").is(':checked') == true ? 'Y' : 'N')
            , "IssueId": "0"
            , "DelFlag": "0"
            , "IssueQty": "0"


        }
    }


    return GridJdata;

}
function BindIssueGridAll() {


    $('#DvPOdetailOIssueDetDetailAll').jqGrid('GridUnload')
    $("#DvPOdetailOIssueDetDetailAll").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Process', 'UOM', 'Qty(%)', 'Order Qty',
            'Shrink', 'Total Qty', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60, },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60, },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Width', index: 'Width', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'QtyPer', index: 'QtyPer', align: 'right', width: 40 },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 40 },
            { name: 'Shrinkage', index: 'Shrinkage', align: 'right', width: 40 },
            { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 40 },
            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'QualityId', index: 'FabricId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'UniQueItem', index: 'UniQueItem', hidden: true },
            { name: 'IssueCheck', index: 'IssueCheck', hidden: true },
            { name: 'IssueId', index: 'IssueId', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true, },
            { name: 'IssueQty', index: 'IssueQty', hidden: true, },
            { name: 'UnitConv', index: 'UnitConv', hidden: true, },
            { name: 'OrderQtyWithConv', index: 'OrderQtyWithConv', hidden: true, },
            { name: 'IssueQtywithShrink', index: 'IssueQtywithShrink', hidden: true, },
        ],
        height: 250,
        width: 725,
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
//Unusable Function Whenevere required use or delete
function GetDataFromSmallToBig() {
    var GridJdata = new Array();
    var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();
    var AllDetails = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();
    var Arrmaxlen = AllDetails.length;
    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {
            GridJdata[Arrmaxlen] = {

                "Fabric": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Fabric')
                , "FabricId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'FabricId')
                , "Quality": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Quality')
                , "QualityId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'QualityId')
                , "Process": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Process')
                , "UOM": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UOMId')
                , "QtyPer": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'QtyPer')
                , "OrderQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'OrderQty')
                , "Shrinkage": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Shrinkage')
                , "TotalQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'TotalQty')
                , "UniQueItem": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UniQueItem')
                , "Print": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Print')
                , "PrintId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'PrintId')
                , "Colour": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Colour')
                , "ColourId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'ColourId')
                , "IssueCheck": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'IssueCheck')
                , "IssueId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'IssueId')
                , "DelFlag": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "IssueQtywithShrink": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'IssueQtywithShrink')
            }
        }

        var Reccount = 0;

        for (var i = 0; i < GridJdata.length; i++) {
            Reccount += 1;
            jQuery("#DvPOdetailOIssueDetDetailAll").jqGrid('addRowData', Reccount, GridJdata[i]);
        }


    }
}
function GetDataFromBigToSmall() {
    var GridJdata = new Array();
    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();
    if (idDetails.length > 0) {

        var UniQueItemMain = $("#DVIssueRecord").data('UniQueItem');
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {

            var UniQueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UniQueItem');
            if (UniQueItemMain == UniQueItem) {

                GridJdata[Countarr] = {

                    "Fabric": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Fabric')
                    , "FabricId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'FabricId')
                    , "Quality": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Quality')
                    , "QualityId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'QualityId')
                    , "Process": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Process')
                    , "UOM": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UOM')
                    , "UOMId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UOMId')
                    , "QtyPer": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'QtyPer')
                    , "OrderQty": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'OrderQty')
                    , "Shrinkage": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Shrinkage')
                    , "TotalQty": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'TotalQty')
                    , "UniQueItem": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UniQueItem')
                    , "Print": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Print')
                    , "PrintId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'PrintId')
                    , "Colour": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Colour')
                    , "ColourId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'ColourId')
                    , "IssueCheck": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueCheck')
                    , "IssueId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueId')
                    , "DelFlag": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'DelFlag')
                    , "IssueQty": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueQty')
                    , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv')
                    , "UnitConv": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UnitConv')
                    , "Width": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Width')
                    , "IssueQtywithShrink": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueQtywithShrink')

                }
                Countarr += 1;
            }
        }

        var Reccount = 0;
        jQuery("#DvPOdetailOIssueDetDetail").jqGrid("clearGridData");

        for (var i = 0; i < GridJdata.length; i++) {
            Reccount += 1;
            jQuery("#DvPOdetailOIssueDetDetail").jqGrid('addRowData', Reccount, GridJdata[i]);
            if ((GridJdata[i]['DelFlag'] == 1)) {
                $('#DvPOdetailOIssueDetDetail').find('#' + Reccount).css('text-decoration', 'line-through');
                $('#DvPOdetailOIssueDetDetail').find('#' + Reccount).css('color', 'red');
            }

        }


    }
}
function GetDataFromBigToSmallAcc() {
    var GridJdata = new Array();
    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAllAcc").getDataIDs();
    if (idDetails.length > 0) {

        var UniQueItemMain = $("#DVIssueRecord").data('UniQueItem');

        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {

            var UniQueItem = $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UniQueItem');

            if (UniQueItemMain == UniQueItem) {

                GridJdata[Countarr] = {

                    "Accessory": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Accessory')
                    , "AccId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'AccId')
                    , "Size": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Size')
                    , "SizeId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'SizeId')
                    , "Process": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Process')
                    , "UOM": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UOM')
                    , "UOMId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UOMId')
                    , "QtyPer": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'QtyPer')
                    , "OrderQty": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'OrderQty')
                    , "Shrinkage": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Shrinkage')
                    , "TotalQty": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'TotalQty')
                    , "UniQueItem": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UniQueItem')
                    , "Type": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Type')
                    , "TypeId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'TypeId')
                    , "Colour": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Colour')
                    , "ColourId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'ColourId')
                    , "IssueCheck": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueCheck')
                    , "IssueId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueId')
                    , "DelFlag": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'DelFlag')
                    , "IssueQty": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueQty')
                    , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv')
                    , "UnitConv": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UnitConv')
                    , "IssueQtywithShrink": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueQtywithShrink')

                }
                Countarr += 1;
            }
        }

        var Reccount = 0;
        jQuery("#DvPOdetailOIssueDetDetailAcc").jqGrid("clearGridData");

        for (var i = 0; i < GridJdata.length; i++) {
            Reccount += 1;
            jQuery("#DvPOdetailOIssueDetDetailAcc").jqGrid('addRowData', Reccount, GridJdata[i]);
            if ((GridJdata[i]['DelFlag'] == 1)) {
                $('#DvPOdetailOIssueDetDetailAcc').find('#' + Reccount).css('text-decoration', 'line-through');
                $('#DvPOdetailOIssueDetDetailAcc').find('#' + Reccount).css('color', 'red')


            }

        }


    }
}
function ExchangeallSmallDatatoBig() {
    var Countarr = 0;
    var GridJdata = new Array();
    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();
    if (idDetails.length > 0) {

        var UniQueItemMain = $("#DVIssueRecord").data('UniQueItem');

        for (var j = 0; j < idDetails.length; j++) {
            var UniQueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UniQueItem');

            if (UniQueItemMain != UniQueItem) {

                GridJdata[Countarr] = {

                    "Fabric": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Fabric')
                    , "FabricId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'FabricId')
                    , "Quality": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Quality')
                    , "QualityId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'QualityId')
                    , "Process": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Process')
                    , "UOM": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UOM')
                    , "UOMId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UOMId')
                    , "QtyPer": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'QtyPer')
                    , "OrderQty": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'OrderQty')
                    , "Shrinkage": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Shrinkage')
                    , "TotalQty": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'TotalQty')
                    , "UniQueItem": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UniQueItem')
                    , "Print": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Print')
                    , "PrintId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'PrintId')
                    , "Colour": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Colour')
                    , "ColourId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'ColourId')
                    , "IssueCheck": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueCheck')
                    , "IssueId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueId')
                    , "DelFlag": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'DelFlag')
                    , "IssueQty": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueQty')
                    , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv')
                    , "UnitConv": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UnitConv')
                    , "Width": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Width')
                    , "IssueQtywithShrink": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueQtywithShrink')

                }
                Countarr += 1;
            }
        }

    }


    var idDetailmall = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();

    if (idDetailmall.length > 0) {
        for (var j = 0; j < idDetailmall.length; j++) {

            GridJdata[Countarr] = {

                "Fabric": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'Fabric')
                , "FabricId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'FabricId')
                , "Quality": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'Quality')
                , "QualityId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'QualityId')
                , "Process": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'Process')
                , "UOM": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'UOM')
                , "UOMId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'UOMId')
                , "QtyPer": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'QtyPer')
                , "OrderQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'OrderQty')
                , "Shrinkage": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'Shrinkage')
                , "TotalQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'TotalQty')
                , "UniQueItem": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'UniQueItem')
                , "Print": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'Print')
                , "PrintId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'PrintId')
                , "Colour": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'Colour')
                , "ColourId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'ColourId')
                , "IssueCheck": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'IssueCheck')
                , "IssueId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'IssueId')
                , "DelFlag": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'DelFlag')
                , "IssueQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'IssueQty')
                , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'OrderQtyWithConv')
                , "UnitConv": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'UnitConv')
                , "Width": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'Width')
                , "IssueQtywithShrink": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetailmall[j], 'IssueQtywithShrink')

            }

            Countarr += 1;
        }

    }

    var Reccount = 0;
    jQuery("#DvPOdetailOIssueDetDetailAll").jqGrid("clearGridData");

    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#DvPOdetailOIssueDetDetailAll").jqGrid('addRowData', Reccount, GridJdata[i]);
    }
}
function ExchangeallSmallDatatoBigAcc() {
    var Countarr = 0;
    var GridJdata = new Array();
    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAllAcc").getDataIDs();
    if (idDetails.length > 0) {

        var UniQueItemMain = $("#DVIssueRecord").data('UniQueItem');

        for (var j = 0; j < idDetails.length; j++) {
            var UniQueItem = $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UniQueItem');

            if (UniQueItemMain != UniQueItem) {

                GridJdata[Countarr] = {

                    "Accessory": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Accessory')
                    , "AccId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'AccId')
                    , "Size": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Size')
                    , "SizeId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'SizeId')
                    , "Process": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Process')
                    , "UOM": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UOM')
                    , "UOMId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UOMId')
                    , "QtyPer": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'QtyPer')
                    , "OrderQty": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'OrderQty')
                    , "Shrinkage": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Shrinkage')
                    , "TotalQty": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'TotalQty')
                    , "UniQueItem": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UniQueItem')
                    , "Type": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Type')
                    , "TypeId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'TypeId')
                    , "Colour": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Colour')
                    , "ColourId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'ColourId')
                    , "IssueCheck": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueCheck')
                    , "IssueId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueId')
                    , "DelFlag": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'DelFlag')
                    , "IssueQty": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueQty')
                    , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv')
                    , "UnitConv": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UnitConv')
                    , "IssueQtywithShrink": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueQtywithShrink')

                }
                Countarr += 1;
            }
        }

    }


    var idDetailmall = jQuery("#DvPOdetailOIssueDetDetailAcc").getDataIDs();

    if (idDetailmall.length > 0) {
        for (var j = 0; j < idDetailmall.length; j++) {

            GridJdata[Countarr] = {

                "Accessory": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'Accessory')
                , "AccId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'AccId')
                , "Size": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'Size')
                , "SizeId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'SizeId')
                , "Process": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'Process')
                , "UOM": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'UOM')
                , "UOMId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'UOMId')
                , "QtyPer": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'QtyPer')
                , "OrderQty": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'OrderQty')
                , "Shrinkage": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'Shrinkage')
                , "TotalQty": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'TotalQty')
                , "UniQueItem": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'UniQueItem')
                , "Type": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'Type')
                , "TypeId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'TypeId')
                , "Colour": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'Colour')
                , "ColourId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'ColourId')
                , "IssueCheck": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'IssueCheck')
                , "IssueId": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'IssueId')
                , "DelFlag": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'DelFlag')
                , "IssueQty": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'IssueQty')
                , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'OrderQtyWithConv')
                , "UnitConv": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'UnitConv')
                , "IssueQtywithShrink": $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetailmall[j], 'IssueQtywithShrink')

            }

            Countarr += 1;
        }

    }

    var Reccount = 0;
    jQuery("#DvPOdetailOIssueDetDetailAllAcc").jqGrid("clearGridData");

    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#DvPOdetailOIssueDetDetailAllAcc").jqGrid('addRowData', Reccount, GridJdata[i]);
    }
}
function ReSelectToUpdateIssue(RowNo) {
    $("#HIssueQtyWithShrink").val(0);

    $("#DVIssueRecord").find("input,button,textarea,select").attr("disabled", "disabled");
    $("#HIssueSelRowId").val(RowNo);
    $("#BtnIssueAdd").val('Update');


    var GridJdata = new Array();
    // var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();

    var FabricId = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'FabricId');
    var PrintId = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'PrintId');
    var Print = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'Print');
    var ColourId = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'ColourId');
    var Colour = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'Colour');
    var QualityId = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'QualityId');
    var Quality = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'Quality');
    var Process = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'Process');
    var UOMId = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'UOMId');
    var QtyPer = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'QtyPer');
    var OrderQty = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'OrderQty');
    var Shrinkage = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'Shrinkage');
    var TotalQty = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'TotalQty');
    var UniQueItem = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'UniQueItem');
    var IssueCheck = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'IssueCheck');
    var DelFlag = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'DelFlag');
    var IssueQty = parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'IssueQty'));
    var Width = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'Width');

    var OrderQtyWithConv = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'OrderQtyWithConv');
    var UnitConv = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'UnitConv');
    var IssueQtywithShrink = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowNo, 'IssueQtywithShrink');

    var OrderQty = parseFloat($('#LblOrderQty').text());
    var CheckOrderQty = OrderQty + (OrderQty * Shrinkage) / 100;


    BindIssueWidth(FabricId, QualityId);

    //  if (IssueQty != 0) {
    if (CheckOrderQty < IssueQty) {

        $("#BtnIssueDeleterow").css('display', 'none');
        $("#BtnIssueAdd").css('display', 'none');
    }
    else {
        $("#BtnIssueDeleterow").css('display', '');
        $("#BtnIssueAdd").css('display', '');
    }



    if (DelFlag == 1)
        $("#BtnIssueDeleterow").val('Undo');
    else
        $("#BtnIssueDeleterow").val('Delete');


    $("#HIssueSelUniqueItem").val(UniQueItem);
    $("#DDLIssueFabric").val(FabricId).find('option:selected');
    BindIssuePrint("DDLIssuePrint", 0, PrintId);
    BindIssueColour("DDLIssueColour", 0, ColourId);
    BindCommonDDLForIssue("DDLIssueQuality", 2, 0, QualityId);
    $("#DDLIssueProcess option").each(function () {
        if ($(this).text() == Process) {
            $(this).attr('selected', 'selected');
        }

    });
    $("#DDLIssueUOM").val(UOMId).find('option:selected');
    $("#txtConvunit").val(UnitConv);
    $("#txtIssueQtyPer").val(QtyPer);
    $("#LblIssueOrderQty").text(OrderQty);
    $("#LblIssueOrderQtywithconv").text(OrderQty);
    $("#LblIssueOrderQtywithconv").text(OrderQtyWithConv);
    $("#txtShrinkPer").val(Shrinkage);

    $("#LblTotalQty").text(TotalQty);
    $("#HIssueQtyWithShrink").val(IssueQtywithShrink);
    if (IssueCheck == 'Y')
        $("#ChkIssue").prop('checked', true);
    else
        $("#ChkIssue").prop('checked', false);

    $("#DVIssueRecord").find("input,button,textarea,select").attr("disabled", false);

    setTimeout(function () {
        $("#DDLIssueWidth").jqxComboBox('val', Width);
        //if (IssueQty > 0) {
        //    $('#txtShrinkPer').attr('disabled', 'disabled');
        //}
        //else {
        //    $('#txtShrinkPer').removeAttr('disabled');
        //}
    }, 500);

}
function ReSelectToUpdateIssueAcc(RowNo) {
    $("#DVIssueRecord").find("input,button,textarea,select").attr("disabled", "disabled");

    $("#HIssueSelRowIdAcc").val(RowNo);

    $("#BtnIssueAddAcc").val('Update');


    var GridJdata = new Array();
    // var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();

    var AccId = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'AccId');
    var TypeId = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'TypeId');
    var Type = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'Type');
    var ColourId = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'ColourId');
    var Colour = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'Colour');
    var SizeId = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'SizeId');
    var Size = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'Size');
    var Process = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'Process');
    var UOMId = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'UOMId');
    var QtyPer = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'QtyPer');
    var OrderQty = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'OrderQty');
    var Shrinkage = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'Shrinkage');
    var TotalQty = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'TotalQty');
    var UniQueItem = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'UniQueItem');
    var IssueCheck = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'IssueCheck');

    var DelFlag = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'DelFlag');
    var IssueQty = parseFloat($('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowNo, 'IssueQty'));
    var OrderQty = parseFloat($('#LblOrderQty').text());

    var CheckOrderQty = OrderQty + (OrderQty * Shrinkage) / 100;

    // if (IssueQty != 0) {

    if (CheckOrderQty < IssueQty) {

        $("#BtnIssueDeleterowAcc").css('display', 'none');
        $("#BtnIssueAddAcc").css('display', 'none');

    }
    else {
        $("#BtnIssueDeleterowAcc").css('display', '');
        $("#BtnIssueAddAcc").css('display', '');

    }


    if (DelFlag == 1)
        $("#BtnIssueDeleterowAcc").val('Undo');
    else
        $("#BtnIssueDeleterowAcc").val('Delete');

    $("#HIssueAccSelUniqueItem").val(UniQueItem);
    $("#DDLIssueAccessory").val(AccId).find('option:selected');

    BindIssueColour("DDLIssueColourAcc", 0, ColourId);
    BindCommonDDLForIssueAcc("DDLIssueSize", 2, SizeId);

    $("#DDLIssueProcessAcc option").each(function () {
        if ($(this).text() == Process) {
            $(this).attr('selected', 'selected');
        }

    });
    $("#DDLIssueUOMAcc").val(UOMId).find('option:selected');
    $("#txtIssueQtyPerAcc").val(QtyPer);
    $("#LblIssueOrderQtyAcc").text(OrderQty);
    $("#LblIssueOrderQtyConvAcc").text(OrderQty);
    $("#txtShrinkPerAcc").val(Shrinkage);
    $("#LblTotalQtyAcc").text(TotalQty);
    if (IssueCheck == 'Y')
        $("#ChkIssueAcc").prop('checked', true);
    else
        $("#ChkIssueAcc").prop('checked', false);
    $("#DVIssueRecord").find("input,button,textarea,select").attr("disabled", false);

    BindType('DDLIssueType', 0, TypeId);

    if (IssueQty > 0) {
        $('#txtShrinkPer').attr('disabled', 'disabled');
    }
    else {
        $('#txtShrinkPer').removeAttr('disabled');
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



    //var Print = $("#DDLPrint").find('option:selected').val();
    //var Printname = $("#DDLPrint").find('option:selected').text();

    //var Colour = $("#DDLColour").find('option:selected').val();
    //var Colourname = $("#DDLColour").find('option:selected').text();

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
    var KeyNumber = $("#DDLKeyNumber").find('option:selected').val();
    var Width = $("#DDLWidth").find('option:selected').val();
    var L_Size = $("#TxtL_size").val();
    var Remarks = $("#TxtRemraks").val();
    if (Fabric == '0') {
        $("#DDLFabric").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Fabric !');
        return false;
    }

    var CurrRowId = $("#DVAddNewRecord").data('RowId');

    if (Process == '0') {
        $("#DDLProcess").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Process !');
        return false;
    }

    //***** Exluded By Pawan sir
    //if (FabricType == '1') {
    //    if (Print == '0') {
    //        alertWithoutNotice('Please select Print !');
    //        return false;
    //    }
    //    if (Colour == '0') {
    //        alertWithoutNotice('Please select Colour !');
    //        return false;
    //    }
    //}
    //if (Quality == '0') {
    //    alertWithoutNotice('Please select Quality !');
    //    return false;
    //}



    if (Buyer == '0') {
        $("#DDLBuyer").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Buyer !');
        return false;
    }

    if (Style == '0') {
        $("#DDLStyle").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Style !');
        return false;
    }
    if (KeyNumber == '0') {
        $("#DDLKeyNumber").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Key Number !');
        return false;
    }

    if (Rate == '0' || Rate == '') {
        $("#txtRate").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please enter Rate !');
        return false;
    }

    if (OrderQty == '0' || OrderQty == '') {
        $("#txtOrderQty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please enter Order Qty !');
        return false;
    }
    if (UOM == '0') {
        $("#DDLUOM").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select UOM !');
        return false;
    }



    var idDetails = jQuery("#GrdPODetail").getDataIDs();

    var check = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var RowId = j + 1;
        if (CurrRowId == RowId)
            continue;

        var Fabric1 = $('#GrdPODetail').jqGrid('getCell', RowId, 'Fabric');
        var Print1 = $('#GrdPODetail').jqGrid('getCell', RowId, 'Print');
        var Colour1 = $('#GrdPODetail').jqGrid('getCell', RowId, 'Colour');
        var Quality1 = $('#GrdPODetail').jqGrid('getCell', RowId, 'Quality');
        var Process1 = $('#GrdPODetail').jqGrid('getCell', RowId, 'Process');
        var Style1 = $('#GrdPODetail').jqGrid('getCell', RowId, 'Style');
        var Key_number1 = $('#GrdPODetail').jqGrid('getCell', RowId, 'Key_number');
        var UOM1 = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOM');

        //var UniQueItem = Fabric + Quality + Process + Style + Key_number1 + UOM;
        if (Fabricname.trim() == Fabric1.trim() && Printname.trim() == Print1.trim() && Colourname.trim() == Colour1.trim() && Qualityname.trim() == Quality1.trim()
            && Processname.trim() == Process1.trim() && Stylename.trim() == Style1.trim() && KeyNumber.trim() == Key_number1.trim() && UOMname.trim() == UOM1.trim()) {
            check = 1;
            break;
        }
    }

    if (check == 1) {
        alertWithoutNotice('Duplicate Record found !');
        return false;
    }
}
function validateIssueRecord() {
    var FabricType = $("#DDLFabricType").find('option:selected').val();
    var Fabric = $("#DDLIssueFabric").find('option:selected').val();
    var Fabricname = ($("#DDLIssueFabric").find('option:selected').text() == 'Select' ? '' : $("#DDLIssueFabric").find('option:selected').text());
    var Printname = "";
    var Print = "0";

    if ($("#DDLIssuePrint").jqxComboBox('getSelectedItem') != null) {
        Printname = ($("#DDLIssuePrint").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssuePrint").jqxComboBox('getSelectedItem').label);
        Print = $("#DDLIssuePrint").jqxComboBox('val');
    }

    var Colourname = "";
    var Colour = "0";
    if ($("#DDLIssueColour").jqxComboBox('getSelectedItem') != null) {
        Colourname = ($("#DDLIssueColour").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssueColour").jqxComboBox('getSelectedItem').label);
        Colour = $("#DDLIssueColour").jqxComboBox('val');
    }

    // var Print = $("#DDLIssuePrint").find('option:selected').val();
    //var Printname = ($("#DDLIssuePrint").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssuePrint").find('option:selected').text());

    // var Colour = $("#DDLIssueColour").find('option:selected').val();
    //  var Colourname = ($("#DDLIssueColour").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueColour").find('option:selected').text());
    var Quality = $("#DDLIssueQuality").find('option:selected').val();
    var Qualityname = ($("#DDLIssueQuality").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueQuality").find('option:selected').text());

    var Process = $("#DDLIssueProcess").find('option:selected').val();
    var Processname = $("#DDLIssueProcess").find('option:selected').text();
    var UOM = $("#DDLIssueUOM").find('option:selected').val();
    var UOMName = $("#DDLIssueUOM").find('option:selected').text();
    var IssueQtyPer = $("#txtIssueQtyPer").val();
    var IssueOrdQty = $("#LblIssueOrderQty").text();
    var ShrinkPer = $("#txtShrinkPer").val();
    var TotalQty = $("#LblTotalQty").text();

    if (Fabric == '0') {
        $("#DDLIssueFabric").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Fabric !');
        return false;
    }
    else {
        $("#DDLIssueFabric").css('box-shadow', '');
    }
    //********** Exluded By Pawan sir..

    //if (FabricType == '1') {
    //    if (Print == '0') {
    //        alertWithoutNotice('Please select Print !');
    //        return false;
    //    }
    //    if (Colour == '0') {
    //        alertWithoutNotice('Please select Colour !');
    //        return false;
    //    }
    //}
    //if (Quality == '0') {
    //    alertWithoutNotice('Please select Quality !');
    //    return false;
    //}

    if (Process == '0') {
        $("#DDLIssueProcess").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Process !');
        return false;
    }
    else {
        $("#DDLIssueProcess").css('box-shadow', '');
    }

    if (UOM == '0') {
        $("#DDLIssueUOM").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select UOM !');
        return false;
    }
    else {
        $("#DDLIssueUOM").css('box-shadow', '');
    }


    if (IssueQtyPer == '0' || IssueQtyPer == '') {
        $("#txtIssueQtyPer").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please enter Qty(%) 	 !');
        return false;
    }
    else {
        $("#txtIssueQtyPer").css('box-shadow', '');
    }
    if (IssueOrdQty == '0' || IssueOrdQty == '') {
        //  $("#LblIssueOrderQty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please enter Qty(%) 	 !');
        return false;
    }

    if ($("#HKnits_Flag").val() == 'Y') {

        if (ShrinkPer == '0' || ShrinkPer == '') {
            $("#txtShrinkPer").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Please enter Shrink(%) 	 !');
            return false;
        }
        else {
            $("#txtShrinkPer").css('box-shadow', '');
        }
        if (TotalQty == '0' || TotalQty == '') {
            //  $("#LblTotalQty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Please enter Shrink(%) 	 !');
            return false;
        }
    }
    else {
        var PO_RowId = $("#DVIssueRecord").data('RowId');
        var POType = $("#HPOType").val();
        var PO_FabricId = 0;
        var PO_QualityId = 0;

        if (POType == "Ge") {
            PO_FabricId = $('#GrdPODetail').jqGrid('getCell', PO_RowId, 'FabricId');
            PO_QualityId = $('#GrdPODetail').jqGrid('getCell', PO_RowId, 'QualityId');
        }
        else {
            PO_FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', PO_RowId, 'FabricId');
            PO_QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', PO_RowId, 'QualityId');
        }

        //var PO_FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', PO_RowId, 'FabricId');
        //var PO_QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', PO_RowId, 'QualityId');
        //var PO_PrintId = $('#GrdPODetailGrouped').jqGrid('getCell', PO_RowId, 'PrintId');
        //var PO_ColourId = $('#GrdPODetailGrouped').jqGrid('getCell', PO_RowId, 'ColourId');

        if (PO_FabricId != Fabric) {
            alertWithoutNotice('Fabric not match with PO !');
            return false;
        }
        if (PO_QualityId != Quality) {
            alertWithoutNotice('Quality not match with PO !');
            return false;
        }
        //Print
        //Colour


    }

    var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();
    var CurrRow = '';

    if ($("#BtnIssueAdd").val() == 'Update') {
        CurrRow = $("#HIssueSelRowId").val();
    }
    //else {
    //    if ($("#HKnits_Flag").val() == 'N') {
    //        var DelFlag = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', 1, 'DelFlag');

    //        if (idDetails.length == 1 && DelFlag == 0) {
    //            alertWithoutNotice('1Can`t enter more than one record !');
    //            return false;
    //        }
    //    }
    //}

    var check = 0;
    for (var j = 0; j < idDetails.length; j++) {

        var RowId = j + 1;
        if (CurrRow == RowId)
            continue;

        var Fabric1 = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowId, 'Fabric');
        var Print1 = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowId, 'Print');
        var Colour1 = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowId, 'Colour');
        var Quality1 = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowId, 'Quality');
        var Process1 = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowId, 'Process');
        var UOM1 = $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', RowId, 'UOM');

        if (Fabricname.trim() == Fabric1.trim() && Printname.trim() == Print1.trim() && Colourname.trim() == Colour1.trim() && Qualityname.trim() == Quality1.trim() && Processname.trim() == Process1.trim() && UOMName.trim() == UOM1.trim()) {
            check = 1;
            break;
        }
    }


    if (check == 1) {
        alertWithoutNotice('Duplicate Record found !');
        return false;
    }
}
function validateIssueRecordAcc() {
    var FabricType = $("#DDLFabricType").find('option:selected').val();
    var Accessory = $("#DDLIssueAccessory").find('option:selected').val();
    var Accessoryname = ($("#DDLIssueAccessory").find('option:selected').text() == 'Select' ? '' : $("#DDLIssueAccessory").find('option:selected').text());

    var Typename = "";
    var Type = "";
    if ($("#DDLIssueType").jqxComboBox('getSelectedItem') != null) {
        Typename = $("#DDLIssueType").jqxComboBox('getSelectedItem').label;
        Type = $("#DDLIssueType").jqxComboBox('getSelectedItem').val;
    }

    var Colourname = "";
    var Colour = "";
    if ($("#DDLIssueColourAcc").jqxComboBox('getSelectedItem') != null) {
        Colourname = $("#DDLIssueColourAcc").jqxComboBox('getSelectedItem').label;
        Colour = $("#DDLIssueColourAcc").jqxComboBox('getSelectedItem').val;
    }


    var Size = $("#DDLIssueSize").find('option:selected').val();
    var Sizename = ($("#DDLIssueSize").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueSize").find('option:selected').text());

    var Process = $("#DDLIssueProcessAcc").find('option:selected').val();
    var Processname = $("#DDLIssueProcessAcc").find('option:selected').text();
    var UOM = $("#DDLIssueUOMAcc").find('option:selected').val();
    var UOMName = $("#DDLIssueUOMAcc").find('option:selected').text();
    var IssueQtyPer = $("#txtIssueQtyPerAcc").val();
    var IssueOrdQty = $("#LblIssueOrderQtyAcc").text();
    var ShrinkPer = $("#txtShrinkPerAcc").val();
    var TotalQty = $("#LblTotalQtyAcc").text();

    if (Accessory == '0') {
        $("#DDLIssueAccessory").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Accessory !');
        return false;
    }
    else {
        $("#DDLIssueAccessory").css('box-shadow', '');
    }
    //********** Exluded By Pawan sir..

    //if (FabricType == '1') {
    //    if (Print == '0') {
    //        alertWithoutNotice('Please select Print !');
    //        return false;
    //    }
    //    if (Colour == '0') {
    //        alertWithoutNotice('Please select Colour !');
    //        return false;
    //    }
    //}
    //if (Quality == '0') {
    //    alertWithoutNotice('Please select Quality !');
    //    return false;
    //}

    if (Process == '0') {
        $("#DDLIssueProcessAcc").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select Process !');
        return false;
    }
    else {
        $("#DDLIssueProcessAcc").css('box-shadow', '');
    }

    if (UOM == '0') {
        $("#DDLIssueUOMAcc").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please select UOM !');
        return false;
    }
    else {
        $("#DDLIssueUOMAcc").css('box-shadow', '');
    }

    // Remove By  Pawan Sir/Dillip  No Check In PO Accessory Issue

    //if (IssueQtyPer == '0' || IssueQtyPer == '') {
    //    $("#txtIssueQtyPerAcc").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
    //    alertWithoutNotice('Please enter Qty(%) 	 !');
    //    return false;
    //}


    //if (IssueOrdQty == '0' || IssueOrdQty == '') {
    //    //  $("#LblIssueOrderQty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
    //    alertWithoutNotice('Please enter Qty(%) 	 !');
    //    return false;
    //}
    // Remove By  Pawan Sir/Dillip  No Check In PO Accessory Issue

    //if ($("#HKnits_Flag").val() == 'Y') {

    //    if (ShrinkPer == '0' || ShrinkPer == '') {
    //        $("#txtShrinkPerAcc").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
    //        alertWithoutNotice('Please enter Shrink(%) 	 !');
    //        return false;
    //    }
    //    else {
    //        $("#txtShrinkPerAcc").css('box-shadow', '');
    //    }
    //    if (TotalQty == '0' || TotalQty == '') { 
    //        alertWithoutNotice('Please enter Shrink(%) 	 !');
    //        return false;
    //    }
    //}

    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAcc").getDataIDs();
    var CurrRow = '';

    if ($("#BtnIssueAddAcc").val() == 'Update') {
        CurrRow = $("#HIssueSelRowIdAcc").val();
    }
    //else {
    //    if ($("#HKnits_Flag").val() == 'N') {
    //        var DelFlag = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', 1, 'DelFlag');

    //        if (idDetails.length == 1 && DelFlag == 0) {
    //            alertWithoutNotice('2Can`t enter more than one record !');
    //            return false;
    //        }
    //    }
    //}

    var check = 0;
    for (var j = 0; j < idDetails.length; j++) {

        var RowId = j + 1;
        if (CurrRow == RowId)
            continue;

        var Accessory1 = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowId, 'Accessory');
        var Type1 = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowId, 'Type');
        var Size1 = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowId, 'Size');
        var Colour1 = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowId, 'Colour');
        var Process1 = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowId, 'Process');
        var UOM1 = $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', RowId, 'UOM');

        if (Accessoryname.trim() == Accessory1.trim() && Typename.trim() == Type1.trim() && Sizename.trim() == Size1.trim() && Colourname.trim() == Colour1.trim() && Processname.trim() == Process1.trim() && UOMName.trim() == UOM1.trim()) {
            check = 1;
            break;
        }
    }


    if (check == 1) {
        alertWithoutNotice('Duplicate Record found !');
        return false;
    }
}
function validateOrderQtyPer() {

    var OrderQty = parseFloat($("#LblOrderQty").text());
    var ConvUnit = parseFloat($("#txtConvunit").val());

    var calOrderQty = (OrderQty * parseFloat($("#txtIssueQtyPer").val())) / 100;

    var calOrderQtyConv = 0;
    //calOrderQty + ((calOrderQty * ConvUnit) / 100);

    calOrderQtyConv = calOrderQty * ConvUnit;

    var DecimalPoint = 3;// parseInt($("#HDecimal").val());
    calOrderQty = calOrderQty.toFixed(DecimalPoint);

    var CurrOrderQty = parseFloat($("#LblIssueOrderQty").text());
    var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();

    var CurrRow = '';
    var GrdorderTot = 0;
    var GrdorderTotConv = 0;

    var UndoQty = 0;
    var UndoQtyConv = 0;
    if ($("#BtnIssueAdd").val() == 'Update') {
        CurrRow = $("#HIssueSelRowId").val();
        if ($("#BtnIssueDeleterow").val() == 'Undo') {
            UndoQty = parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', CurrRow, 'OrderQty'));
            UndoQtyConv = parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', CurrRow, 'OrderQtyWithConv'));
        }
    }


    for (var j = 0; j < idDetails.length; j++) {
        var RowId = j + 1;

        var DelFlag = parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'DelFlag'));

        if (CurrRow == RowId || DelFlag == 1)
            continue;

        GrdorderTot += parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'OrderQty'));

        GrdorderTotConv += parseFloat($('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv'));

    }

    GrdorderTot = parseFloat(calOrderQty) + GrdorderTot + parseFloat(UndoQty);
    GrdorderTotConv = parseFloat(calOrderQtyConv) + GrdorderTotConv + parseFloat(UndoQtyConv);

    GrdorderTot = GrdorderTot.toFixed(DecimalPoint);
    GrdorderTotConv = GrdorderTotConv.toFixed(DecimalPoint);


    if (parseFloat(OrderQty) - parseFloat(GrdorderTot) < 0) {
        alertWithoutNotice('Can`t be enter more than Order Qty !');
        $("#txtIssueQtyPer").val(0);
        $("#LblIssueOrderQty").text(0);
        $("#LblIssueOrderQtywithconv").text(0);
        return false;
    }



    if (isNaN(calOrderQty)) {
        var calOrderQty = 0;
    }
    $("#LblIssueOrderQty").text(calOrderQty);

    if (isNaN(calOrderQtyConv)) {
        calOrderQtyConv = 0;
    }
    $("#LblIssueOrderQtywithconv").text(calOrderQtyConv.toFixed(DecimalPoint));


    if ($("#txtShrinkPer").val() == '')
        $("#txtShrinkPer").val('0');

    ShrinkCaluclation();
    return true;
}
function validateOrderQtyPerAcc() {
    var OrderQty = parseFloat($("#LblOrderQtyAcc").text());
    var ConvUnit = parseFloat($("#txtConvunitAcc").val());
    var calOrderQty = (OrderQty * parseFloat($("#txtIssueQtyPerAcc").val())) / 100;
    var DecimalPoint = parseInt($("#HDecimal").val());

    var calOrderQtyConv = 0;
    calOrderQtyConv = calOrderQty * ConvUnit;
    // calOrderQtyConv = calOrderQty + ((parseFloat(calOrderQty) * ConvUnit) / 100);

    var CurrOrderQty = parseFloat($("#LblIssueOrderQtyAcc").text());
    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAcc").getDataIDs();

    var CurrRow = '';
    var GrdorderTot = 0;
    var GrdorderTotConv = 0;
    var UndoQty = 0;
    var UndoQtyConv = 0;

    if ($("#BtnIssueAddAcc").val() == 'Update') {
        CurrRow = $("#HIssueSelRowIdAcc").val();
        if ($("#BtnIssueDeleterowAcc").val() == 'Undo') {
            UndoQty = parseFloat($('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', CurrRow, 'OrderQty'));
            UndoQtyConv = parseFloat($('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', CurrRow, 'OrderQtyWithConv'));
        }
    }


    for (var j = 0; j < idDetails.length; j++) {
        var RowId = j + 1;

        var DelFlag = parseFloat($('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'DelFlag'));

        if (CurrRow == RowId || DelFlag == 1)
            continue;

        GrdorderTot += parseFloat($('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'OrderQty'));
        GrdorderTotConv += parseFloat($('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv'));
    }

    GrdorderTot = parseFloat(calOrderQty) + GrdorderTot + parseFloat(UndoQty);
    GrdorderTotConv = parseFloat(calOrderQtyConv) + GrdorderTotConv + parseFloat(UndoQtyConv);

    GrdorderTot = GrdorderTot.toFixed(DecimalPoint);
    GrdorderTotConv = GrdorderTotConv.toFixed(DecimalPoint);
    //Remove By Pawan sir/Dillip

    //if (parseFloat(OrderQty) - parseFloat(GrdorderTot) < 0) {
    //    alertWithoutNotice('Can`t be enter more than Order Qty !');
    //    $("#txtIssueQtyPerAcc").val(0);
    //    $("#LblIssueOrderQtyAcc").text(0);
    //    return false;
    //}

    if (isNaN(calOrderQty)) {
        var calOrderQty = 0;
    }
    $("#LblIssueOrderQtyAcc").text(calOrderQty);

    //if (isNaN(calOrderQtyConv)) {
    //     calOrderQtyConv = 0;
    //}

    calOrderQtyConv = calOrderQtyConv.toFixed(DecimalPoint);
    $("#LblIssueOrderQtyConvAcc").text(calOrderQtyConv);

    if ($("#txtShrinkPerAcc").val() == '')
        $("#txtShrinkPerAcc").val('0');

    ShrinkCaluclationAcc();
    return true;
}
function ResetIssuePopup() {

    $("#DDLIssueFabric").val(0).find('option:selected');
    $("#DDLIssuePrint").jqxComboBox('clearSelection');
    $("#DDLIssueColour").jqxComboBox('clearSelection');
    $("#DDLIssueQuality").val(0).find('option:selected');
    $("#DDLIssueProcess").val(0).find('option:selected');
    $("#DDLIssueUOM").val(2).find('option:selected');
    $("#LblIssueOrderQty").text('0');
    $("#txtIssueQtyPer").val(100);
    var TotalPOQty = $('#LblOrderQty').text();
    //    $('#txtIssueQtyPer').trigger('keyup');

    $("#txtShrinkPer").val('0');

    $("#LblIssueOrderQty").text(TotalPOQty);
    $("#LblIssueOrderQtywithconv").text(TotalPOQty);
    $("#LblTotalQty").text(TotalPOQty);
    $("#DDLIssueWidth").jqxComboBox('clearSelection');
    $("#DDLIssueWidth input").val('');
}
function ResetIssuePopupAcc() {

    $("#DDLIssueAccessory").val(0).find('option:selected');
    $("#DDLIssueType").jqxComboBox('clearSelection');
    $("#DDLIssueColourAcc").jqxComboBox('clearSelection');
    $("#DDLIssueSize").val(0).find('option:selected');
    $("#DDLIssueProcess").val(0).find('option:selected');
    $("#DDLIssueProcessAcc").val(0).find('option:selected');
    $("#DDLIssueUOMAcc").val(2).find('option:selected');
    $("#LblIssueOrderQtyAcc").text('0');
    $("#txtIssueQtyPerAcc").val('0');
    $("#txtShrinkPerAcc").val('0');
    $("#LblTotalQtyAcc").text('0');
    $("#LblIssueOrderQtyConvAcc").text('0');

}
function UpDateIssuedata() {
    var CurrRow = $("#HIssueSelRowId").val();
    var Print = " ", PrintId = 0, Colour = " ", ColourId = 0;
    if ($("#DDLIssuePrint").jqxComboBox('getSelectedItem') != null) {
        Print = ($("#DDLIssuePrint").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssuePrint").jqxComboBox('getSelectedItem').label);
        PrintId = $("#DDLIssuePrint").jqxComboBox('val');
    }
    if ($("#DDLIssueColour").jqxComboBox('getSelectedItem') != null) {
        Colour = ($("#DDLIssueColour").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssueColour").jqxComboBox('getSelectedItem').label);
        ColourId = $("#DDLIssueColour").jqxComboBox('val');
    }


    var Width = $("#DDLIssueWidth input").val();


    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'Fabric', ($("#DDLIssueFabric").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueFabric").find('option:selected').text()));
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'FabricId', $("#DDLIssueFabric").find('option:selected').val());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'Quality', (($("#DDLIssueQuality").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueQuality").find('option:selected').text())));
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'QualityId', $("#DDLIssueQuality").find('option:selected').val());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'Process', $("#DDLIssueProcess").find('option:selected').text());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'UOM', ($("#DDLIssueUOM").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueUOM").find('option:selected').text()));
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'UOMId', $("#DDLIssueUOM").find('option:selected').val());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'UnitConv', $("#txtConvunit").val());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'QtyPer', $("#txtIssueQtyPer").val());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'OrderQty', $("#LblIssueOrderQty").text());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'OrderQtyWithConv', $("#LblIssueOrderQtywithconv").text());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'Shrinkage', $("#txtShrinkPer").val());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'TotalQty', $("#LblTotalQty").text());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'UniQueItem', $("#HIssueSelUniqueItem").val());
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'Print', Print);

    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'Colour', Colour);
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'PrintId', PrintId);
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'ColourId', ColourId);
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'IssueCheck', $("#ChkIssue").is(':checked') == true ? 'Y' : 'N');
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'DelFlag', $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', CurrRow, 'DelFlag'));
    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'IssueQty', $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', CurrRow, 'IssueQty'));

    $('#DvPOdetailOIssueDetDetail').jqGrid('setCell', CurrRow, 'Width', Width);

}
function UpDateIssueAccdata() {
    var CurrRow = $("#HIssueSelRowIdAcc").val();
    var Type = "";
    var TypeId = "0";

    if ($("#DDLIssueType").jqxComboBox('getSelectedItem') != null) {
        Type = ($("#DDLIssueType").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssueType").jqxComboBox('getSelectedItem').label);
        TypeId = $("#DDLIssueType").jqxComboBox('val');
    }
    if (TypeId == 0) {
        Type = ' ';
    }
    var Colour = "";
    var ColourId = "0";
    if ($("#DDLIssueColourAcc").jqxComboBox('getSelectedItem') != null) {
        Colour = ($("#DDLIssueColourAcc").jqxComboBox('getSelectedItem').label == '-Select-' ? '' : $("#DDLIssueColourAcc").jqxComboBox('getSelectedItem').label);
        ColourId = $("#DDLIssueColourAcc").jqxComboBox('val');
    }

    if (ColourId == 0) {
        Colour = ' ';
    }
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'Accessory', ($("#DDLIssueAccessory").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueAccessory").find('option:selected').text()));
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'AccId', $("#DDLIssueAccessory").find('option:selected').val());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'Size', (($("#DDLIssueSize").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueSize").find('option:selected').text())));
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'SizeId', $("#DDLIssueSize").find('option:selected').val());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'Process', $("#DDLIssueProcessAcc").find('option:selected').text());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'UOM', ($("#DDLIssueUOMAcc").find('option:selected').text() == '-Select-' ? '' : $("#DDLIssueUOMAcc").find('option:selected').text()));
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'UOMId', $("#DDLIssueUOMAcc").find('option:selected').val());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'UnitConv', $("#txtConvunitAcc").val());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'QtyPer', $("#txtIssueQtyPerAcc").val());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'OrderQty', $("#LblIssueOrderQtyAcc").text());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'OrderQtyConv', $("#LblIssueOrderQtywithconvAcc").text());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'OrderQtyWithConv', $("#LblIssueOrderQtyConvAcc").text());

    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'Shrinkage', $("#txtShrinkPerAcc").val());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'TotalQty', $("#LblTotalQtyAcc").text());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'UniQueItem', $("#HIssueAccSelUniqueItem").val());
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'Type', Type);
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'Colour', Colour);
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'TypeId', TypeId);
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'ColourId', ColourId);
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'IssueCheck', $("#ChkIssueAcc").is(':checked') == true ? 'Y' : 'N');
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'DelFlag', $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', CurrRow, 'DelFlag'));
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('setCell', CurrRow, 'IssueQty', $('#DvPOdetailOIssueDetDetailAcc').jqGrid('getCell', CurrRow, 'IssueQty'));
}
function DeleteSelIssue(DelRow) {

    var GridJdata = new Array();
    var idDetails = jQuery("#DvPOdetailOIssueDetDetail").getDataIDs();
    var Arrmaxlen = 0;
    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {

            if (DelRow != j + 1) {

                GridJdata[Arrmaxlen] = {

                    "Fabric": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Fabric')
                    , "FabricId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'FabricId')
                    , "Quality": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Quality')
                    , "QualityId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'QualityId')
                    , "Process": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Process')
                    , "UOM": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UOM')
                    , "UOMId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UOMId')
                    , "QtyPer": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'QtyPer')
                    , "OrderQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'OrderQty')
                    , "Shrinkage": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Shrinkage')
                    , "TotalQty": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'TotalQty')
                    , "UniQueItem": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'UniQueItem')
                    , "Print": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Print')
                    , "PrintId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'PrintId')
                    , "Colour": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'Colour')
                    , "ColourId": $('#DvPOdetailOIssueDetDetail').jqGrid('getCell', idDetails[j], 'ColourId')
                }
                Arrmaxlen += 1;
            }

        }

        var Reccount = 0;
        $('#DvPOdetailOIssueDetDetail').jqGrid('clearGridData');
        for (var i = 0; i < GridJdata.length; i++) {
            Reccount += 1;
            jQuery("#DvPOdetailOIssueDetDetail").jqGrid('addRowData', Reccount, GridJdata[i]);
        }


    }
}
function ValidatePONo(Type) {
    var POno = $("#TxtPONo").val();
    var Compcode = $("#HCompcode").val();
    var PODate = $("#DTPODate").val();
    var POType = $("#LblPONo").text();
    var ManualPO = ($('#ChkPONO').prop('checked') == true ? 1 : 0);

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/CheckPONo",
        dataType: 'json',
        async: false,
        data: "{POno:" + JSON.stringify(POno) +
            ",Compcode:" + JSON.stringify(Compcode) +
            ",PO_Date:" + JSON.stringify(PODate) +
            ",POType:" + JSON.stringify(POType) +
            ",Type:" + JSON.stringify(Type) +
            ",ManualPO:" + JSON.stringify(ManualPO) +
            "}",

        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var Retval = response.d;
            if (Retval != '') {
                alert(Retval);
                Success = false;
            }
            else {
                Success = true;
            }

        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }

    });
    //done after here
    return Success;

}
function ValiadateSave() {
    var Success = true;
    var idDetails = jQuery("#GrdPODetail").getDataIDs();
    if (idDetails.length == 0) {
        alertWithoutNotice('No record to save !');
        Success = false;
    }

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var idIssue = jQuery("#DvPOdetailOIssueDetDetailAllAcc").getDataIDs();

    var CheckOrderQty = 0;
    if (FabricType != 'Grey') {

        for (var i = 0; i < idDetails.length; i++) {
            var ShowItem = "";
            var RowId = i + 1;
            var Req_No = $('#GrdPODetail').jqGrid('getCell', RowId, 'Req_No');
            var Fabric = $('#GrdPODetail').jqGrid('getCell', RowId, 'Fabric');
            var Print = $('#GrdPODetail').jqGrid('getCell', RowId, 'Print');
            var Quality = $('#GrdPODetail').jqGrid('getCell', RowId, 'Quality');
            var Colour = $('#GrdPODetail').jqGrid('getCell', RowId, 'Colour');
            var Process = $('#GrdPODetail').jqGrid('getCell', RowId, 'Process');
            var Style = $('#GrdPODetail').jqGrid('getCell', RowId, 'Style');
            var Key_number = $('#GrdPODetail').jqGrid('getCell', RowId, 'Key_number');
            var UOM = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOM');
            var WithFab = $('#GrdPODetail').jqGrid('getCell', RowId, 'WithFab');
            var Issue_Flag = $('#GrdPODetail').jqGrid('getCell', RowId, 'Issue_Flag');

            var MainOrderQty = $("#txtGOrderQty" + RowId).val();


            var UniQuitemMain = Req_No + Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM;

            if ($('#GrdPODetail').jqGrid('getCell', RowId, 'DelFlag') == 1 || Issue_Flag == 1)
                continue;

            ShowItem = '<b> Req#:-</b>' + Req_No + '<b> Fabric:-</b>' + Fabric + ' <b> Print:-</b>' + Print + ' <b> Colour:-</b> ' + Colour + ' <b> Quality:-</b> ' + Quality + '  <b> Process:-</b> ' + Process + ' <b> Style:-</b> ' + Style + ' <b> Key Number:-</b> ' + Key_number + ' <b> UOM:-</b> ' + UOM;
            var EnteredOrderedQty = 0;
            if (WithFab == 'N') {

                if (idIssue.length > 0) {


                    //*********** For at least one item found in issue grid in case of without fab
                    // Not Mendatory By Pawan sir

                    for (var j = 0; j < idIssue.length; j++) {
                        var UniQueIssueItem = $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'UniQueItem');
                        if (UniQueIssueItem == UniQuitemMain && $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'DelFlag') == 0) {
                            Success = true;
                            break;
                        }
                        else {
                            Success = false;
                        }
                    }

                    ////*********** For Checking Order Qty ANd issue Qty 100 %

                    //for (var j = 0; j < idIssue.length; j++) {
                    //    var UniQueIssueItem = $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'UniQueItem');
                    //    if (UniQueIssueItem == UniQuitemMain && $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'DelFlag') == 0) {
                    //        var OrderQty = $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'OrderQty');
                    //        EnteredOrderedQty += parseFloat(OrderQty);
                    //    }
                    //}
                    //if (parseFloat(MainOrderQty) - parseFloat(EnteredOrderedQty) != 0 && parseFloat(EnteredOrderedQty) != 0) {
                    //    CheckOrderQty = 1;
                    //    alertWithoutNotice('<b> Order Qty not match against item </b>  \n\n' + ShowItem);
                    //    Success = false;
                    //    break;
                    //}


                }
                else
                    Success = false;
            }
            else
                Success = true;


            if (Success == false) {
                if (ValiadateSaveFabric(RowId) == false) {
                    Success == false;
                    break;
                }
                else {
                    Success = true;
                }


                // alertWithoutNotice('<b> Issue record not found against item </b>  \n\n' + ShowItem);
                //break;
            }
            else {
                Success = true;
            }

        }

    }
    return Success;
}
function ValiadateSaveGroup() {
    var Success = true;
    var idDetails = jQuery("#GrdPODetailGrouped").getDataIDs();
    if (idDetails.length == 0) {
        alertWithoutNotice('No record to save !');
        Success = false;
    }

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var idIssue = jQuery("#DvPOdetailOIssueDetDetailAllAcc").getDataIDs();

    var CheckOrderQty = 0;
    if (FabricType != 'Grey') {

        for (var i = 0; i < idDetails.length; i++) {
            var ShowItem = "";
            var RowId = i + 1;
            var Req_No = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Req_No');
            var Fabric = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Fabric');
            var Print = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Print');
            var Colour = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Colour');
            var Quality = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Quality');
            var Process = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Process');
            var Style = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Style');
            var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Key_number');
            var UOM = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOM');
            var WithFab = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'WithFab');
            var Width = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Width');
            var Issue_Flag = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Issue_Flag');


            var MainOrderQty = $("#txtGOrderQtyGroup" + RowId).val();
            var CurrentPOQtyGroup = parseFloat($("#txtCurrentPOQtyGroup" + RowId).val().trim() == '' ? '0' : $("#txtCurrentPOQtyGroup" + RowId).val());

            var UniQuitemMain = Req_No + Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM + Width;

            if ($('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'DelFlag') == 1 || CurrentPOQtyGroup == 0 || CurrentPOQtyGroup == '' || Issue_Flag == 1)
                continue;

            var CurrentPOQtyGroup = parseFloat(($("#txtCurrentPOQtyGroup" + RowId).val().trim() == '' ? '0' : $("#txtCurrentPOQtyGroup" + RowId).val()));
            if (CurrentPOQtyGroup == 0 || CurrentPOQtyGroup == '' || Issue_Flag == 1)
                continue;


            ShowItem = '<b> Req#:-</b>' + Req_No + '<b> Fabric:-</b>' + Fabric + ' <b> Print:-</b>' + Print + '<b> Colour:-</b> ' + Colour + ' <b> Quality:-</b> ' + Quality + '  <b> Process:-</b> ' + Process + ' <b> Style:-</b> ' + Style + ' <b> Key Number:-</b> ' + Key_number + ' <b> UOM:-</b> ' + UOM;
            var EnteredOrderedQty = 0;
            if (WithFab == 'N') {

                if (idIssue.length > 0) {


                    //*********** For at least one item found in issue grid in case of without fab

                    for (var j = 0; j < idIssue.length; j++) {
                        var UniQueIssueItem = $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'UniQueItem');

                        if (UniQueIssueItem == UniQuitemMain && $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'DelFlag') == 0) {
                            Success = true;
                            break;
                        }
                        else {
                            Success = false;
                        }
                    }

                    //*********** For Checking Order Qty ANd issue Qty 100 %

                    //Issue Data Mendantory Not  Necessory To 100% Pawan Sir/Dillip

                    //for (var j = 0; j < idIssue.length; j++) {
                    //    var UniQueIssueItem = $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'UniQueItem');
                    //    if (UniQueIssueItem == UniQuitemMain && $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'DelFlag') == 0) {
                    //        var OrderQty = $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idIssue[j], 'OrderQty');
                    //        EnteredOrderedQty += parseFloat(OrderQty);
                    //    }
                    //}
                    //if ((parseFloat(MainOrderQty) - parseFloat(EnteredOrderedQty)) != 0 && parseFloat(EnteredOrderedQty) != 0) {
                    //    CheckOrderQty = 1;
                    //    alertWithoutNotice('<b> Order Qty not match against item </b>  \n\n' + ShowItem);
                    //    Success = false;
                    //    break;
                    //}
                    //else if (parseFloat(EnteredOrderedQty) == 0) {
                    //    Success = false;
                    //}

                    //Success = true;
                }
                else
                    Success = false;
            }
            else
                Success = true

            if (Success == false) {
                if (ValiadateSaveGroupFabric(RowId) == false) {
                    Success == false;
                    break;
                }
                else {
                    Success = true;
                }
            }


            //if (Success == false) {
            //    alertWithoutNotice('<b> Issue record not found against item </b>  \n\n' + ShowItem);
            //    break;
            //}
        }

    }
    return Success;
}
function ValiadateSaveFabric(RowId) {
    var Success = true;

    var idDetails = jQuery("#GrdPODetail").getDataIDs();
    if (idDetails.length == 0) {
        alertWithoutNotice('No record to save !');
        Success = false;
    }

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var idIssue = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();



    var CheckOrderQty = 0;
    if (FabricType != 'Grey') {

        // for (var i = 0; i < idDetails.length; i++) {
        var ShowItem = "";
        //var RowId = i + 1;

        var Req_No = $('#GrdPODetail').jqGrid('getCell', RowId, 'Req_No');
        var Fabric = $('#GrdPODetail').jqGrid('getCell', RowId, 'Fabric');
        var Print = $('#GrdPODetail').jqGrid('getCell', RowId, 'Print');
        var Colour = $('#GrdPODetail').jqGrid('getCell', RowId, 'Colour');
        var Quality = $('#GrdPODetail').jqGrid('getCell', RowId, 'Quality');
        var Process = $('#GrdPODetail').jqGrid('getCell', RowId, 'Process');
        var Style = $('#GrdPODetail').jqGrid('getCell', RowId, 'Style');
        var Key_number = $('#GrdPODetail').jqGrid('getCell', RowId, 'Key_number');
        var UOM = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOM');
        var WithFab = $('#GrdPODetail').jqGrid('getCell', RowId, 'WithFab');
        var Width = $('#GrdPODetail').jqGrid('getCell', RowId, 'Width');

        var MainOrderQty = $("#txtGOrderQty" + RowId).val();
        var UniQuitemMain = Req_No + Fabric.trim() + Print.trim() + Colour.trim() + Quality.trim() + Process.trim() + Style + Key_number + UOM + Width;



        // if ($('#GrdPODetail').jqGrid('getCell', RowId, 'DelFlag') == 1)
        //  continue;

        ShowItem = '<b> Req#:-</b>' + Req_No + '<b> Fabric:-</b>' + Fabric + '<b> Print:-</b>' + Print + '<b> Colour:-</b>' + Colour + ' <b> Quality:-</b> ' + Quality + '  <b> Process:-</b> ' + Process + ' <b> Style:-</b> ' + Style + ' <b> Key Number:-</b> ' + Key_number + ' <b> UOM:-</b> ' + UOM + ' <b> Width:-</b> ' + Width;

        var EnteredOrderedQty = 0;
        if (WithFab == 'N') {

            if (idIssue.length > 0) {


                //*********** For at least one item found in issue grid in case of without fab

                for (var j = 0; j < idIssue.length; j++) {
                    var UniQueIssueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'UniQueItem');
                    if (UniQueIssueItem == UniQuitemMain && $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'DelFlag') == 0) {
                        Success = true;
                        break;
                    }
                    else {
                        Success = false;
                    }
                }

                ////*********** For Checking Order Qty ANd issue Qty 100 %
                //for (var j = 0; j < idIssue.length; j++) {
                //    var UniQueIssueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'UniQueItem');
                //    if (UniQueIssueItem == UniQuitemMain && $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'DelFlag') == 0) {

                //        //   var OrderQty = $("#txtGOrderQty" + (j + 1)).val(); //$('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'OrderQty');
                //        var OrderQty = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'OrderQty');
                //        EnteredOrderedQty += parseFloat(OrderQty);
                //    }
                //}
                //if (parseFloat(MainOrderQty) - parseFloat(EnteredOrderedQty) != 0) {
                //    CheckOrderQty = 1;
                //    alertWithoutNotice('<b> Order Qty not match against item </b>  \n\n' + ShowItem);
                //    Success = false;
                //    break;
                //}



            }
            else
                Success = false;
        }
        else
            Success = true;

        if (Success == false) {
            alertWithoutNotice('<b> Issue record not found against item </b>  \n\n' + ShowItem);
            // break;
        }
        //   }

    }
    return Success;
}
function ValiadateSaveGroupFabric(RowId) {
    var Success = true;
    var idDetails = jQuery("#GrdPODetailGrouped").getDataIDs();
    if (idDetails.length == 0) {
        alertWithoutNotice('No record to save !');
        Success = false;
        return Success;
    }

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var idIssue = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();



    var CheckOrderQty = 0;
    if (FabricType != 'Grey') {

        // for (var i = 0; i < idDetails.length; i++) {
        var ShowItem = "";
        //     var RowId = i + 1;

        var Req_No = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Req_No');
        var Fabric = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Fabric');
        var Print = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Print');
        var Colour = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Colour');
        var Quality = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Quality');
        var Process = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Process');
        var Style = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Style');
        var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Key_number');
        var UOM = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOM');
        var WithFab = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'WithFab');
        var Width = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Width');
        var Issue_Flag = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Issue_Flag');


        // var MainOrderQty = $("#txtGOrderQtyGroup" + RowId).val();

        var MainOrderQty = $("#txtCurrentPOQtyGroup" + RowId).val();

        var UniQuitemMain = Req_No + Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM + Width;
        if ($('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'DelFlag') == 1 || Issue_Flag == 1) {
            Success = true;
            return Success;

        }
        var CurrentPOQtyGroup = parseFloat(($("#txtCurrentPOQtyGroup" + RowId).val().trim() == '' ? '0' : $("#txtCurrentPOQtyGroup" + RowId).val()));
        if (CurrentPOQtyGroup == 0 || CurrentPOQtyGroup == '' || Issue_Flag == 1) {
            Success = true;
            return Success;
        }

        // continue;

        ShowItem = '<b> Req# :-</b>' + Req_No + '<b> Fabric:-</b>' + Fabric + '<b> Print:-</b>' + Print + '<b> Colour:-</b>' + Colour + ' <b> Quality:-</b> ' + Quality + '  <b> Process:-</b> ' + Process + ' <b> Style:-</b> ' + Style + ' <b> Key Number:-</b> ' + Key_number + ' <b> UOM:-</b> ' + UOM;
        var EnteredOrderedQty = 0;
        if (WithFab == 'N') {

            if (idIssue.length > 0) {

                var Knits_Flag = $("#HKnits_Flag").val();

                //*********** For at least one item found in issue grid in case of without fab
                if (Knits_Flag == "N") {  //KNits Alert

                    for (var j = 0; j < idIssue.length; j++) {
                        var UniQueIssueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'UniQueItem');
                        if (UniQueIssueItem == UniQuitemMain && $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'DelFlag') == 0) {
                            Success = true;
                            break;
                        }
                        else {
                            Success = false;
                        }
                    }
                }
                else {
                    //*********** For Checking Order Qty ANd issue Qty 100 %

                    for (var j = 0; j < idIssue.length; j++) {
                        var UniQueIssueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'UniQueItem');
                        if (UniQueIssueItem == UniQuitemMain && $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'DelFlag') == 0) {

                            //   var OrderQty = $("#txtGOrderQty" + (j + 1)).val(); //$('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'OrderQty');
                            var OrderQty = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idIssue[j], 'OrderQty');
                            EnteredOrderedQty += parseFloat(OrderQty);
                        }
                    }
                    if (parseFloat(MainOrderQty).toFixed(0) - parseFloat(EnteredOrderedQty).toFixed(0) != 0) {
                        CheckOrderQty = 1;
                        // alertWithoutNotice('<b> Issue Qty not match against item </b>  \n\n' + ShowItem);
                        $('#LblMsg').html('');
                        $('#LblMsg').append('<b> Issue Qty not match against item </b> <br/>' + ShowItem);

                        $("#DVConfirm").dialog({
                            title: "Warning !",
                            width: 'auto',
                            maxWidth: 600,
                            height: 'auto',
                            resizable: false,
                            modal: true,
                            autoOpen: true,
                            create: function (event, ui) {
                                // Set maxWidth
                                $(this).css("maxWidth", "550px");
                                $(this).css("maxheight", "300px");
                            },
                            buttons: {
                                "Ok": function () {
                                    OpenIssuepopGroup('', RowId);
                                    $(this).dialog("close");
                                },
                            }, position: ['center', 'center']

                        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                        Success = false;
                        return Success;

                    }
                }

            }
            else
                Success = false;
        }
        else
            Success = true

        if (Success == false) {
            alertWithoutNotice('<b> Issue record not found against item </b>  \n\n' + ShowItem);
            // break;
        }
        // }

    }
    return Success;
}
function GetIssueJsonData() {
    var GridJdata = new Array();
    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();
    if (idDetails.length > 0) {
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {

            GridJdata[Countarr] = {

                "Fabric": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Fabric')
                , "FabricId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'FabricId')
                , "Quality": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Quality')
                , "QualityId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'QualityId')
                , "Process": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Process')
                , "UOM": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UOMId')
                , "QtyPer": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'QtyPer')
                , "OrderQty": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'OrderQty')
                , "Shrinkage": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Shrinkage')
                , "TotalQty": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'TotalQty')
                , "UniQueItem": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UniQueItem')
                , "Print": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Print')
                , "PrintId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'PrintId')
                , "Colour": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Colour')
                , "ColourId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'ColourId')
                , "IssueCheck": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueCheck')
                , "IssueId": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'IssueId')
                , "DelFlag": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv')
                , "UnitConv": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'UnitConv')
                , "Width": $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', idDetails[j], 'Width')

            }
            Countarr += 1;
        }
    }
    return GridJdata;
}


function BindPartyDetail() {
    var Party = $("#DDLParty").jqxComboBox('val');
    $("#lblMSMENO").text('');
    $("#lblCategory").text('');
    $.ajax({
        type: 'GET',
        url: URL + "/BindPartyDetail",
        data: { partyid: JSON.stringify(Party) },
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var data = response.d;
            if (data.MSME_No != null)
                $("#lblMSMENO").text(data.MSME_No);
            if (data.Category != null)
                $("#lblCategory").text(data.Category);

        }
    });
}


function GetIssueJsonDataAcc() {

    var GridJdata = new Array();
    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAllAcc").getDataIDs();

    if (idDetails.length > 0) {
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {

            GridJdata[Countarr] = {

                "Accessory": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Accessory')
                , "AccId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'AccId')
                , "Size": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Size')
                , "SizeId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'SizeId')
                , "Process": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Process')
                , "UOM": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UOM')
                , "UOMId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UOMId')
                , "QtyPer": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'QtyPer')
                , "OrderQty": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'OrderQty')
                , "Shrinkage": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Shrinkage')
                , "TotalQty": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'TotalQty')
                , "UniQueItem": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UniQueItem')
                , "Type": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Type')
                , "TypeId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'TypeId')
                , "Colour": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'Colour')
                , "ColourId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'ColourId')
                , "IssueCheck": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueCheck')
                , "IssueId": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'IssueId')
                , "DelFlag": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "OrderQtyWithConv": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'OrderQtyWithConv')
                , "UnitConv": $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('getCell', idDetails[j], 'UnitConv')

            }
            Countarr += 1;
        }
    }
    return GridJdata;
}
function GetMainGridJsonData() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdPODetail").getDataIDs();
    var POType = $("#HPOType").val();
    if (idDetails.length > 0) {
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {

            //if (($("#txtCurrentPOQty" + (j + 1)).val() == '0' || $("#txtCurrentPOQty" + (j + 1)).val() == '') && POType == 'BO') {
            //    continue;
            //}

            GridJdata[Countarr] = {

                "Fabric": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Fabric')
                , "Print": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Print')
                , "Colour": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Colour')
                , "Quality": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Quality')
                , "Process": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Process')
                , "Rate": $("#TxtGRateQty" + (j + 1)).val()
                , "OrderQty": $("#txtGOrderQty" + (j + 1)).val()
                , "Alreadymade": $("#txtAlreadymade" + (j + 1)).val()
                // , "POToBeMade": $("#txtPOToBeMade" + (j + 1)).val()
                , "POToBeMade": $("#txtPOToBeMade" + (j + 1)).attr('title')
                , "CurrentPO": $("#txtCurrentPOQty" + (j + 1)).val()
                , "MOQ": $("#txtCurrentMOQ" + (j + 1)).val()
                , "UOM": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'UOM')
                , "Remarks": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Remarks')
                , "Buyer": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Buyer')
                , "Style": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Style')
                , "Key_number": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Key_number')
                , "Width": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Width')
                , "L_Size": $("#txtL_Size" + (j + 1)).val()
                , "WithFab": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'WithFab')
                , "FabricId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FabricId')
                , "PrintId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ColourId')
                , "QualityId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'QualityId')
                , "UOMId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'UOMId')
                , "BuyerId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'BuyerId')
                , "StyleId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'StyleId')
                , "POId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'POId')
                , "Approx": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Approx')
                , "Currency": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Currency')
                , "CurrencyType": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'CurrencyType')
                , "FOC": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'FOC')
                , "DelFlag": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "ReqId": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ReqId')
                , "Req_No": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Req_No')
                , "Edp_No": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Edp_No')
                , "ProcessWf": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'ProcessWf')
                , "Style_fab_id": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Style_fab_id')
                , "Fin_Width": $('#GrdPODetail').jqGrid('getCell', idDetails[j], 'Fin_Width')

            }
            Countarr += 1;
        }
    }
    return GridJdata;
}
function SavePo() {
    var POType = $("#HPOType").val();

    var GridMaindata = GetMainGridJsonData();
    var GridIssuedata = GetIssueJsonData();
    var GridIssuedataAcc = GetIssueJsonDataAcc();

    var Fabrictype = $("#DDLFabricType").find('option:selected').text();
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var PurStatus = $("#DDLPurchaseStatus").find('option:selected').val();
    var PONo = $("#TxtPONo").val();
    var POdate = $("#DTPODate").val();
    var DelDate = $("#DTDelDate").val();
    var Party = $("#DDLParty").jqxComboBox('val');

    //var Party = $("#DDLParty").find('option:selected').val();
    var DelEndDate = $("#DTDelEndDate").val();
    var PoCoordinator = $("#DDLPOCordinator").find('option:selected').val();
    var Knits_Flag = $("#HKnits_Flag").val();
    var PoConcernPerson = $("#DDLPOConcernPerson").find('option:selected').val();
    var BulkDate = $("#DTBulkDate").val();
    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var PoRefRemarks = $("#TxtPORemarks").val();
    var AddEdit = ($("#BtnSave").val() == "Save" ? "0" : "1");
    var DelAtPremises = $("#DDLDelAt").find('option:selected').val();
    var Discount = $("#TxtDiscountPer").val();
    var TCSPer = $("#TxtTCSPer").val();
    var GSTPer = ($("#DDLCustomDutyPer").find('option:selected').text() == '-Select-' ? '0' : $("#DDLCustomDutyPer").find('option:selected').text());
    var FreightTaxable = $("#TxtCartagerFreightTaxable").val();
    var FreightNonTaxable = $("#TxtCartagerFreight").val();
    var FormType = ($("#DDLFType").find('option:selected').text() == '-Select-' ? '' : $("#DDLFType").find('option:selected').text());
    var PINO = $("#TxtPINo").val();
    var PIDate = $("#TxtPIDate").val();

    var StockType = $("#HStockType").val();
    var ChkPONO = ($('#ChkPONO').prop('checked') == true ? 1 : 0);

    var ImportDlvTerm = '', ImportCurrency = '', ImportShipmentMode = '';
    var PaymentTerms = $("#dllPaymentTerms").find("option:selected").val();


    if (PurchaseType == 2) {
        ImportCurrency = 'RS';
    }

    if ($('#DDLImportDlvTerm').find('option:selected').val() != '0')
        ImportDlvTerm = $('#DDLImportDlvTerm').find('option:selected').text();

    if ($('#DDLImportCurrency').find('option:selected').val() != '- Select -')
        ImportCurrency = $('#DDLImportCurrency').find('option:selected').text();

    var ImportAttention = $("#TxtAttention").val();
    var ImportFrom = $("#TxtFrom").val();

    if ($('#DDLShipmentMode').find('option:selected').val() != '0')
        ImportShipmentMode = $('#DDLShipmentMode').find('option:selected').text();


    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
            ",GridIssuedata:" + JSON.stringify(GridIssuedata) +
            ",GridIssuedataAcc:" + JSON.stringify(GridIssuedataAcc) +
            ",Fabrictype:" + JSON.stringify(Fabrictype) +
            ",PurchaseType:" + JSON.stringify(PurchaseType) +
            ",PurStatus:" + JSON.stringify(PurStatus) +
            ",PONo:" + JSON.stringify(PONo) +
            ",POdate:" + JSON.stringify(POdate) +
            ",DelDate:" + JSON.stringify(DelDate) +
            ",Party:" + JSON.stringify(Party) +
            ",DelEndDate:" + JSON.stringify(DelEndDate) +
            ",PoCoordinator:" + JSON.stringify(PoCoordinator) +
            ",Knits_Flag:" + JSON.stringify(Knits_Flag) +
            ",Compcode:" + JSON.stringify(Compcode) +
            ",Company:" + JSON.stringify(Company) +
            ",Factory:" + JSON.stringify(Factory) +
            ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) +
            ",PoConcernPerson:" + JSON.stringify(PoConcernPerson) +
            ",BulkDate:" + JSON.stringify(BulkDate) +
            ",PoRefRemarks:" + JSON.stringify(PoRefRemarks) +
            ",POType:" + JSON.stringify(POType) +
            ",AddEdit:" + JSON.stringify(AddEdit) +
            ",DelAtPremises:" + JSON.stringify(DelAtPremises) +
            ",Discount:" + JSON.stringify(Discount) +
            ",GSTPer:" + JSON.stringify(GSTPer) +
            ",FreightTaxable:" + JSON.stringify(FreightTaxable) +
            ",FreightNonTaxable:" + JSON.stringify(FreightNonTaxable) +
            ",FormType:" + JSON.stringify(FormType) +
            ",PINO:" + JSON.stringify(PINO) +
            ",PIDate:" + JSON.stringify(PIDate) +
            ",StockType:" + JSON.stringify(StockType) +
            ",ChkPONO:" + JSON.stringify(ChkPONO) +
            ",ImportDlvTerm:" + JSON.stringify(ImportDlvTerm) +
            ",ImportCurrency:" + JSON.stringify(ImportCurrency) +
            ",ImportAttention:" + JSON.stringify(ImportAttention) +
            ",ImportFrom:" + JSON.stringify(ImportFrom) +
            ",ImportShipmentMode:" + JSON.stringify(ImportShipmentMode) +
            ",TCSPer:" + JSON.stringify(TCSPer) +
            ",PaymentTerms:" + JSON.stringify(PaymentTerms) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var MainRet = response.d.split('$');

            if (MainRet.length == 2) {
                alertWithoutNotice(MainRet[1]);
            }
            else if (parseInt(MainRet[0]) > 0) {
                alert('Record saved successfully  ! PO # is ( ' + MainRet[1] + ' )');
                //MOQ Split Data Save

                SaveMOQSplitData();

                if (MainRet[2] != "") {

                    $('#LblMsg').html('');
                    $('#LblMsg').append(MainRet[2]);
                    $("#DVConfirm").dialog({
                        title: "Warning !",
                        width: 'auto',
                        maxWidth: 600,
                        height: 'auto',
                        resizable: false,
                        modal: true,
                        autoOpen: true,
                        create: function (event, ui) {
                            // Set maxWidth
                            $(this).css("maxWidth", "550px");
                            $(this).css("maxheight", "300px");
                        },
                        buttons: {
                            "Ok": function () {
                                $(this).dialog("close");
                            },
                        }, position: ['center', 'center']

                    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                    //  alert(MainRet[2]);
                }

                $('.Callocate').hide();
                $('.CCurrQty').css("width", 48);

                if (StockType == 'Y')
                    alert('Stock GRN # is ( ' + MainRet[3] + ' )');

                ResetWindow();

                if (CheckPOExists(0, MainRet[1]) == true) {
                    var idDetails = jQuery("#DvInstruction").getDataIDs();
                    if (idDetails.length > 0) {
                        $("#BtnSaveInstrunction").show();
                        BindInstructionRemarks();
                    }
                    else {
                        var PrintRights = $('#HPrintRights').val();
                        if (PrintRights == 1) {
                            var CurrPONo = MainRet[1];
                            $('#TxtPrintPONo').val(CurrPONo);
                            $('#TxtTOPrintPONo').val(CurrPONo);
                            PrintDialogOpen();
                        }
                    }
                }
                else {
                    alert('Record Deleted Successfully !');
                    location.reload();
                }
            }
            else {
                alertWithoutNotice('Something going wrong  !');
                $('#BtnSave').show();
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}


function PartyEdit() {
    var Party = $("#DDLParty").jqxComboBox('val');
    var page = "/Party/UpdateMSMENO?PartyId=" + Party;
    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 400,
            width: 500,
            position: ['center', 'center'],
            title: "Update Party",
            id: "DialogBudgeting",
            beforeClose: function () {
                BindPartyDetail();
            }

        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}


function OpenPoForEdit() {

    $("#DvpopOpenPO").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 495,
        width: 855,
        title: "All PO Detail for Edit"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");
}
function BindEDitablePO(Ctrl, Bind, placeHolder) {

    var Compcode = $("#HCompcode").val();

    var FilterText = "";

    var Knits_Flag = $("#HKnits_Flag").val();
    var MatType = $("#HMatType").val();
    // var Buyer = $("#DDLEditBuyer").find('option:selected').val();

    var Party = 0;
    if ($("#DDLEditParty").jqxComboBox('getSelectedItem') != null) {
        Party = $("#DDLEditParty").val();
        if (typeof Party === "undefined") {
            Party = 0;
        }
    }

    var Buyer = 0;
    if ($("#DDLEditBuyer").jqxComboBox('getSelectedItem') != null) {
        Buyer = $("#DDLEditBuyer").val();
        if (typeof Buyer === "undefined") {
            Buyer = 0;
        }
    }

    var Style = "";
    if ($("#DDLEditStyle").jqxComboBox('getSelectedItem') != null) {
        Style = $("#DDLEditStyle").jqxComboBox('getSelectedItem').label;
        if (typeof Style === "undefined") {
            Style = "";
        }
    }

    var Key_No = "";
    if ($("#DDLEditKeyNo").jqxComboBox('getSelectedItem') != null) {
        Key_No = $("#DDLEditKeyNo").jqxComboBox('getSelectedItem').label;
        if (typeof Key_No === "undefined") {
            Key_No = "";
        }
    }


    var POType = $("#HPOType").val();
    var UserId = $("#HUserId").val();
    var StockType = $("#HStockType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPO",
            contentType: "application/json; charset=utf-8",
            data: {
                CompCode: JSON.stringify(Compcode)
                , Party: JSON.stringify(Party)
                , Buyer: JSON.stringify(Buyer)
                , Style: JSON.stringify(Style)
                , Key_No: JSON.stringify(Key_No)
                , PO_No: JSON.stringify(FilterText)
                , Knits_Flag: JSON.stringify(Knits_Flag)
                , MatType: JSON.stringify(MatType), Bind: JSON.stringify(Bind)
                , POType: JSON.stringify(POType), UserId: JSON.stringify(UserId), StockType: JSON.stringify(StockType)
            },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {

                var sou = response.d;
                $(Ctrl).jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 400, displayMember: "DataValue", valueMember: "DataId", width: 118, height: 25, placeHolder: placeHolder + '...', searchMode: 'containsignorecase', autoComplete: true });


                //var Count = 1;
                //$(Ctrl).find('option').remove();

                //$(Ctrl).append($("<option selected='selected'></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    $(Ctrl).append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                //});
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindEDItablePOGrid() {
    var Compcode = $("#HCompcode").val();

    var Po_Number = "";
    if ($("#DDLEditPONo").jqxComboBox('getSelectedItem') != null) {
        Po_Number = $("#DDLEditPONo").jqxComboBox('getSelectedItem').label;
        if (typeof Po_Number === "undefined") {
            Po_Number = "";
        }
    }

    if (Po_Number == "")
        Po_Number = $("#DDLEditPONo input").val();

    var Knits_Flag = $("#HKnits_Flag").val();

    var MatType = $("#HMatType").val();

    var Party = 0;
    if ($("#DDLEditParty").jqxComboBox('getSelectedItem') != null) {
        Party = $("#DDLEditParty").val();
        if (typeof Buyer === "undefined") {
            Party = 0;
        }
    }


    var Buyer = "0";
    if ($("#DDLEditBuyer").jqxComboBox('getSelectedItem') != null) {
        Buyer = $("#DDLEditBuyer").jqxComboBox('val');
        if (typeof Buyer === "undefined") {
            Buyer = "0";
        }
    }

    var Style = "";
    if ($("#DDLEditStyle").jqxComboBox('getSelectedItem') != null) {
        Style = $("#DDLEditStyle").jqxComboBox('selectItem').label;
        if (typeof Style === "undefined") {
            Style = "";
        }
    }

    var Key_No = "";
    if ($("#DDLEditKeyNo").jqxComboBox('getSelectedItem') != null) {
        Key_No = $("#DDLEditKeyNo").jqxComboBox('selectItem').label;
        if (typeof Key_No === "undefined") {
            Key_No = "";
        }
    }

    var POType = $("#HPOType").val();
    var UserId = $("#HUserId").val();
    var StockType = $("#HStockType").val();

    $('#DvPONoEdit').jqGrid('GridUnload');

    $("#DvPONoEdit").jqGrid({
        url: URL + "/GetPOEditableData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: Compcode
            , Party: Party
            , Buyer: Buyer
            , Style: Style
            , Key_No: Key_No
            , PO_No: Po_Number
            , Knits_Flag: Knits_Flag
            , MatType: MatType
            , Bind: 4
            , POType: POType
            , UserId: UserId
            , StockType: StockType
        },

        colNames: ['', 'PO No.', 'Buyer', 'StyleNo', 'Key_Number', 'Fabric', 'Quality', 'Ordered Qty', '', '', '', '', '', '', '', '', '', '', '',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'Check_Box', index: 'Check_Box', width: 10, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, sortable: false, formatter: checkboxSelect },
            { name: 'Po_No', index: 'Po_No', align: 'Left', width: 60 },
            { name: 'Buyer', index: 'Buyer', align: 'Left', width: 60 },
            { name: 'StyleNo', index: 'StyleNo', align: 'Left', width: 60 },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 60 },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 60 },
            { name: 'Quality', index: 'Quality', align: 'Left', width: 60 },
            { name: 'Ordered_Qty', index: 'Ordered_Qty', align: 'right', width: 60 },
            { name: 'BuyerId', index: 'BuyerId', align: 'right', hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'right', hidden: true },
            { name: 'FabricId', index: 'FabricId', align: 'right', hidden: true },
            { name: 'MainPOId', index: 'MainPOId', align: 'right', hidden: true },
            { name: 'Process', index: 'Process', align: 'right', hidden: true },
            { name: 'Po_date', index: 'Po_date', align: 'right', hidden: true },
            { name: 'import', index: 'import', align: 'right', hidden: true },
            { name: 'purchasestatus', index: 'purchasestatus', align: 'right', hidden: true },
            { name: 'del_date', index: 'del_date', align: 'right', hidden: true },
            { name: 'vendor', index: 'vendor', align: 'right', hidden: true },
            { name: 'EndDelDate', index: 'EndDelDate', align: 'right', hidden: true },
            { name: 'Po_Coordinator', index: 'Po_Coordinator', align: 'right', hidden: true },
            { name: 'Contact_Person', index: 'Contact_Person', align: 'right', hidden: true },
            { name: 'bulk_date', index: 'bulk_date', align: 'right', hidden: true },
            { name: 'VendorName', index: 'VendorName', align: 'right', hidden: true },
            { name: 'Req_no', index: 'Req_no', align: 'right', hidden: true },
            { name: 'Delv_At', index: 'Delv_At', align: 'right', hidden: true },

            { name: 'GST_Per', index: 'GST_Per', align: 'right', hidden: true },
            { name: 'FORM_TYPE', index: 'FORM_TYPE', align: 'right', hidden: true },
            { name: 'FreightTaxable', index: 'FreightTaxable', align: 'right', hidden: true },
            { name: 'FreightNonTaxable', index: 'FreightNonTaxable', align: 'right', hidden: true },
            { name: 'Discount', index: 'Discount', align: 'right', hidden: true },
            { name: 'PIno', index: 'PIno', align: 'right', hidden: true },
            { name: 'PIDate', index: 'PIDate', align: 'right', hidden: true },

            { name: 'ACCOUNTCOPY', index: 'ACCOUNTCOPY', align: 'right', hidden: true, width: 1 },
            { name: 'CurrType', index: 'CurrType', align: 'right', hidden: true, width: 1 },
            { name: 'Currency', index: 'Currency', align: 'right', hidden: true, width: 1 },
            { name: 'Attn', index: 'Attn', align: 'right', hidden: true, width: 1 },
            { name: 'FromName', index: 'FromName', align: 'right', hidden: true, width: 1 },
            { name: 'ShipMode', index: 'ShipMode', align: 'right', hidden: true, width: 1 },
            { name: 'TCS_Per', index: 'TCS_Per', align: 'right', hidden: true, width: 1 },
            { name: 'PaymentTerms', index: 'PaymentTerms', align: 'right', hidden: true, width: 1 },

        ],
        pager: '#DvPONoEditpaging',
        height: 300,
        width: 820,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

        },
        onSelectRow: function (ids) {
            $('#ckselect' + ids).prop('checked', true);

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
function checkboxSelect(cellvalue, options, rowObject) {
    return '<input type="radio" id="ckselect' + options.rowId + '"  class="check" style="margin-left: 2px;" name="POCheck" onchange="SelPOedit(' + options.rowId + ');" >';
}
function BindPOMainGridEDIt(FabricType, Po_Number) {


    var PrintColour = false;
    if (FabricType == 'Grey')
        PrintColour = true;

    var Compcode = $("#HCompcode").val();
    //var Po_Number = ($("#TxtEditPONO").val() == '-Select-' ? '' : $("#TxtEditPONO").val());

    //var Po_Number = "";
    //if ($("#DDLEditPONo").jqxComboBox('getSelectedItem') != null) {
    //    Po_Number = $("#DDLEditPONo").jqxComboBox('getSelectedItem').label;
    //    if (typeof Po_Number === "undefined") {
    //        Po_Number = "";
    //    }
    //}


    var Knits_Flag = $("#HKnits_Flag").val();
    var Mattype = $("#HMatType").val();
    var POType = $("#HPOType").val();
    var ReqNos = GetSelectedItemfromDropDown('DVReqNO');
    // var ReqNos = ($("#txtReqNO").val() == "-Select-" ? "" : $("#txtReqNO").val());
    var OrderHeadName = "Order Qty";
    var POTypeHide = true;
    var EditMode = false;
    var WidthGrid = 1200;
    if (POType == "BO" || POType == 'St') {
        OrderHeadName = 'Tot. Required';
        POTypeHide = false;
        EditMode = true;
        WidthGrid = 1200;
    }
    $('#GrdPODetail').jqGrid('GridUnload');
    $("#GrdPODetail").jqGrid({
        url: URL + "/GetPOMainGriddataEdit",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { CompCode: Compcode, PO_No: Po_Number, Knits_Flag: Knits_Flag, MatType: Mattype, POType: POType, ReqNos: ReqNos, GroupType: "0", FabricType: FabricType },
        colNames: ['Req#', 'Fabric', 'Print', 'Colour', 'Quality', 'Process'
            , '<span title="' + OrderHeadName + '">' + OrderHeadName + '</span>'
            , '<span title="Already Made">Already Made </span>'
            , '<span title="To be made">To be made</span>'

            , '<span title="' + OrderHeadName + '">' + OrderHeadName + '</span>'
            , '<span title="Already Made">Already Made </span>'
            , '<span title="To be made">To be made</span>'

            , 'MOQ', '<span title="Current Po">Current Po</span>'
            , 'Rate', 'Del.Date', 'UOM', 'Remarks', 'Buyer', 'Style', 'Key Number'
            , 'Width', 'L_Size', 'With Fab', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'Req_No', index: 'Req_No', align: 'Left', width: 65, hidden: POTypeHide },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },

            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60, formatter: TxtOrderQty, hidden: true },
            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 60, formatter: Alreadymade, hidden: true },
            { name: 'POToBeMade', index: 'POToBeMade', align: 'right', width: 60, formatter: POToBeMade, hidden: true },


            { name: 'OrderQtyDisp', index: 'OrderQtyDisp', align: 'right', width: 60, formatter: TxtOrderQtyDisp },
            { name: 'AlreadymadeDisp', index: 'AlreadymadeDisp', align: 'right', width: 60, formatter: AlreadymadeDisp, hidden: POTypeHide },
            { name: 'POToBeMadeDisp', index: 'POToBeMadeDisp', align: 'right', width: 60, formatter: POToBeMadeDisp, hidden: POTypeHide },

            { name: 'MOQ', index: 'MOQ', align: 'right', width: 40, formatter: CurrentMOQ, hidden: POTypeHide },
            { name: 'CurrentPO', index: 'CurrentPO', align: 'right', width: 60, formatter: CurrentPOQty, hidden: POTypeHide },
            { name: 'Rate', index: 'Rate', align: 'right', width: 40, formatter: TxtRate },
            { name: 'DelDate', index: 'DelDate', align: 'left', width: 90, formatter: RowWiseDelDate, hidden: true },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 80 },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
            { name: 'Style', index: 'Style', align: 'left', width: 70, },
            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },
            { name: 'Width', index: 'Width', align: 'right', width: 40, },
            { name: 'L_Size', index: 'L_Size', align: 'right', width: 40, formatter: TxtLSize, },
            { name: 'WithFab', index: 'WithFab', align: 'right', width: 40, },
            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'QualityId', index: 'FabricId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'StyleId', index: 'StyleId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'lnkIssue', index: 'lnkIssue', align: 'right', width: 40, formatter: lnkIssue },
            { name: 'lnkEdit', index: 'lnkEdit', align: 'right', width: 40, formatter: LnkEdit },
            { name: 'POId', index: 'POId', hidden: true },
            { name: 'ValidRow', index: 'ValidRow', hidden: true },
            { name: 'RecQty', index: 'RecQty', hidden: true },
            { name: 'Approx', index: 'Approx', hidden: true },
            { name: 'Currency', index: 'Currency', hidden: true },
            { name: 'CurrencyType', index: 'CurrencyType', hidden: true },
            { name: 'FOC', index: 'FOC', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true, },
            { name: 'PoRemarks', index: 'PoRemarks', hidden: true, },
            { name: 'ReqId', index: 'ReqId', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'DECIMALS', index: 'DECIMALS', hidden: true, editoptions: { defaultValue: '0' } },

            { name: 'IssueQtyF', index: 'IssueQtyF', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'IssueQtyA', index: 'IssueQtyA', hidden: true, editoptions: { defaultValue: '0' } },

            { name: 'ShowQty_issue', index: 'ShowQty_issue', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'ShowQty_issueA', index: 'ShowQty_issueA', hidden: true, editoptions: { defaultValue: '0' } },


            //{ name: 'IssueQty', index: 'IssueQty', hidden: true, editoptions: { defaultValue: '0' } },

            { name: 'Edp_No', index: 'Edp_No', hidden: true, },
            { name: 'ProcessWf', index: 'ProcessWf', hidden: true, },
            { name: 'Po_Coordinator', index: 'Po_Coordinator', hidden: true, },
            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true, },
            { name: 'Fin_Width', index: 'Fin_Width', hidden: true, },
            { name: 'Issue_Flag', index: 'Issue_Flag', hidden: true, },


        ],
        //pager: '#DvPONoEditpaging',
        height: 350,
        width: WidthGrid,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            if (POType == "BO")
                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "lnkEdit");


            if (FabricType == 'Grey') {

                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "Print");
                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "Colour");
                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "WithFab");
                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "lnkIssue");
                jQuery("#GrdPODetailGrouped").jqGrid('setGridWidth', 1080);

            }

            var idPODetails = jQuery("#GrdPODetail").getDataIDs();
            if (idPODetails.length > 0) {
                var PoRemarks = $('#GrdPODetail').jqGrid('getCell', 1, 'PoRemarks');
                var Po_Coordinator = $('#GrdPODetail').jqGrid('getCell', 1, 'Po_Coordinator');


                $("#HPOCoordinator").val(Po_Coordinator);

                $("#TxtPORemarks").val(PoRemarks);
                $(".CurrDelDate").val($("#DTDelDate").val());
                $(".CurrDelDate").datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: $('#DTPODate').val()
                });
                var AddEdit = ($("#BtnSave").val() == "Save" ? "0" : "1");
                if (AddEdit == 1) {
                    BindCoordinator();

                    //$('#DDLPOCordinator').val(Po_Coordinator).find('option:selected');
                    //$('#DDLPOConcernPerson').val(Po_Coordinator).find('option:selected');
                }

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
function SelPOedit(CurrId) {
    if ($('#ckselect' + CurrId).is(':checked')) {
        $("#TxtEditPONO").val($('#DvPONoEdit').jqGrid('getCell', CurrId, 'Po_No'));
    }
}
function BindIssueGridEditAll(Po_Number) {

    var Compcode = $("#HCompcode").val();

    var Knits_Flag = $("#HKnits_Flag").val();
    var Mattype = "F";

    $('#DvPOdetailOIssueDetDetailAll').jqGrid('GridUnload');
    $("#DvPOdetailOIssueDetDetailAll").jqGrid({
        url: URL + "/GetPOIssueGriddataEdit",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { CompCode: Compcode, PO_No: Po_Number, Knits_Flag: Knits_Flag, MatType: Mattype, BindType: 0 },
        colNames: ['Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Width', 'UOM', 'Qty(%)', 'Order Qty',
            'Shrink', 'Total Qty', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60, },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60, },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'Width', index: 'Width', align: 'left', width: 60 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'QtyPer', index: 'QtyPer', align: 'right', width: 40 },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 40 },
            { name: 'Shrinkage', index: 'Shrinkage', align: 'right', width: 40 },
            { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 40 },
            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'QualityId', index: 'FabricId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'UniQueItem', index: 'UniQueItem', hidden: true },
            { name: 'IssueCheck', index: 'IssueCheck', hidden: true },
            { name: 'IssueId', index: 'IssueId', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true },
            { name: 'IssueQty', index: 'IssueQty', hidden: true },
            { name: 'UnitConv', index: 'UnitConv', hidden: true, },
            { name: 'OrderQtyWithConv', index: 'OrderQtyWithConv', hidden: true, },
            { name: 'IssueQtywithShrink', index: 'IssueQtywithShrink', hidden: true, },

        ],
        pager: '#DvPOdetailOIssueDetDetailAllpaging',
        height: 350,
        width: 950,
        rowNum: 20000,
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
function BindIssueGridEditAllAcc(Po_Number) {

    var Compcode = $("#HCompcode").val();
    //var Po_Number = "";
    //if ($("#DDLEditPONo").jqxComboBox('getSelectedItem') != null) {
    //    Po_Number = $("#DDLEditPONo").jqxComboBox('getSelectedItem').label;
    //    if (typeof Po_Number === "undefined") {
    //        Po_Number = "";
    //    }
    //}
    var Knits_Flag = $("#HKnits_Flag").val();
    var Mattype = "A";// $("#HMatType").val();

    $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('GridUnload');
    $("#DvPOdetailOIssueDetDetailAllAcc").jqGrid({
        url: URL + "/GetPOIssueGriddataEdit",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { CompCode: Compcode, PO_No: Po_Number, Knits_Flag: Knits_Flag, MatType: Mattype, BindType: 1 },
        colNames: ['Accessory', 'Type', 'Size', 'Size', 'Process', 'UOM', 'Qty(%)', 'Order Qty',
            'Shrink', 'Total Qty', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'Accessory', index: 'Accessory', align: 'Left', width: 100 },
            { name: 'Type', index: 'Type', align: 'left', width: 60, },
            { name: 'Size', index: 'Size', align: 'left', width: 60, },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'QtyPer', index: 'QtyPer', align: 'right', width: 40 },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 40 },
            { name: 'Shrinkage', index: 'Shrinkage', align: 'right', width: 40 },
            { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 40 },
            { name: 'AccId', index: 'FabricId', hidden: true },
            { name: 'SizeId', index: 'FabricId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'TypeId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'UniQueItem', index: 'UniQueItem', hidden: true },
            { name: 'IssueCheck', index: 'IssueCheck', hidden: true },
            { name: 'IssueId', index: 'IssueId', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true, },
            { name: 'IssueQty', index: 'IssueQty', hidden: true, },
            { name: 'UnitConv', index: 'UnitConv', hidden: true, },
            { name: 'OrderQtyWithConv', index: 'OrderQtyWithConv', hidden: true, },
        ],
        pager: '#DvPOdetailOIssueDetDetailAllpaging',
        height: 350,
        width: 950,
        rowNum: 20000,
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
function ShowDataONPOSelect() {
    var idPODetails = jQuery("#DvPONoEdit").getDataIDs();
    var PONo = "";
    var BuyerId = "";
    var StyleId = "";
    var Key_Number = "";
    var FabricId = "";
    var MainPOId = "";
    var Process = "";
    var Po_date = "";
    var Import = "";
    var purchasestatus = "";
    var del_date = "";
    var vendor = "";
    var EndDelDate = "";
    var Po_Coordinator = "";
    var Contact_Person = "";
    var bulk_date = "";
    var Buyer = "";
    var VendorName = "";
    var Req_No = "";
    var Delv_At = "";

    var GST_Per = 0;
    var FORM_TYPE = 0;
    var FreightTaxable = 0;
    var FreightNonTaxable = 0;
    var Discount = 0;
    var PIno = "";
    var PIDate = "";
    var TCS_Per = 0;
    var Currency = "";
    var CurrType = ""; var ShipMode = ""; var fromname = ""; var attn = "";
    var PaymentTerms = "";
    for (var j = 0; j < idPODetails.length; j++) {
        var rowno = j + 1;

        if ($('#ckselect' + idPODetails[j]).is(':checked')) {

            MainPOId = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'MainPOId');
            PONo = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Po_No');
            BuyerId = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'BuyerId');
            Buyer = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Buyer');
            StyleId = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'StyleId');
            Key_Number = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Key_Number');
            FabricId = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'FabricId');
            Process = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Process');
            Po_date = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Po_date');
            Import = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'import');
            purchasestatus = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'purchasestatus');
            del_date = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'del_date');
            vendor = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'vendor');
            EndDelDate = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'EndDelDate');
            Po_Coordinator = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Po_Coordinator');
            Contact_Person = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Contact_Person');
            bulk_date = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'bulk_date');
            VendorName = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'VendorName');
            Req_No = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Req_no');
            Delv_At = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Delv_At');

            GST_Per = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'GST_Per');
            FORM_TYPE = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'FORM_TYPE');
            FreightTaxable = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'FreightTaxable');
            FreightNonTaxable = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'FreightNonTaxable');
            Discount = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Discount');
            PIno = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'PIno');
            PIDate = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'PIDate');
            PaymentTerms = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'PaymentTerms');

            Currency = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Currency');
            CurrType = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'CurrType');
            ShipMode = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'ShipMode');
            fromname = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'FromName');
            attn = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'Attn');
            TCS_Per = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'TCS_Per');

            $("#DvpopOpenPO").dialog('close');
            $("#GridArea").slideDown();
            $("#GridFilter").slideUp();
            $("#cb1").prop('checked', false);
            $("#cb2").prop('checked', true);

            //Account Copy Not locked in Fabric PO

            //var ACCOUNTCOPY = $('#DvPONoEdit').jqGrid('getCell', idPODetails[j], 'ACCOUNTCOPY');
            //if (ACCOUNTCOPY == 'Y') {
            //    alert('Account Copy has been printed So you can`t edit !');
            //    $('#BtnSave').hide();
            //    $("#DDLParty").jqxComboBox({ disabled: true });
            //}


            break;

        }
    }

    if (PONo == "") {
        alert('Please select at least one record from list !');
        return;
    }

    $("#DDLPurchaseType").val(Import).find('option:selected');
    //$('#DDLPurchaseType option[value=' + Import + ']').attr('selected', 'selected');
    //$("#DDLPurchaseType").val(Import).attr('selected', 'selected');

    $('#DDLImportCurrency').val(Currency).find('option:selected');
    $('#DDLImportDlvTerm').val(CurrType).find('option:selected');

    $('#DDLShipmentMode').val(ShipMode).find('option:selected');
    $('#dllPaymentTerms').val(PaymentTerms).find('option:selected');
    $('#TxtFrom').val(fromname);
    $('#TxtAttention').val(attn);

    if ($("#DDLPurchaseType").find('option:selected').val() == 2) {
        $("#BtnImportDetail").hide();
    }
    else {
        $("#BtnImportDetail").show();
    }

    // ChangePurchaseType();

    if (Process != 'Grey') {
        $("#DDLFabricType").val(1).attr('selected', 'selected');
        $("#TrProcessWise").css('display', '');
    }
    else {
        $("#DDLFabricType").val(0).attr('selected', 'selected');
        $("#TrProcessWise").css('display', 'none');
    }

    BindParty();

    BindReqNoNO(PONo);
    $("#TxtTCSPer").val(TCS_Per);
    $("#DDLDelAt").val(Delv_At).attr('selected', 'selected');
    $("#TxtDiscountPer").val(Discount);
    $("#DDLCustomDutyPer").val(GST_Per).attr('selected', 'selected');
    $("#TxtCartagerFreightTaxable").val(FreightTaxable);
    $("#TxtCartagerFreight").val(FreightNonTaxable);
    $('#DDLFType option').map(function () {
        if ($(this).text() == FORM_TYPE) return this;
    }).attr('selected', 'selected');


    $("#TxtPINo").val(PIno);
    $("#TxtPIDate").val(PIDate);

    $("#DDLPurchaseStatus").val(purchasestatus).attr('selected', 'selected');
    $("#TxtPONo").val(PONo);
    $("#DTPODate").val(Po_date);
    $("#DTDelDate").val(del_date);

    $("#DTDelEndDate").val(EndDelDate);
    $("#DDLPOCordinator").val(Po_Coordinator).attr('selected', 'selected');
    $("#DDLPOConcernPerson").val(Contact_Person).attr('selected', 'selected');
    $("#DTBulkDate").val(bulk_date);

    var POType = $("#HPOType").val();
    if (POType == 'Ge') {
        BindPOMainGridEDIt(Process, PONo);
    }
    else {
        BindPOMainGridEDIt(Process, PONo);
        BindPOGroupedGrid(Process, PONo);
        $('#Dvfirstgrid').hide();
    }
    BindIssueGridEditAll(PONo);
    BindIssueGridEditAllAcc(PONo);
    $("#DDLParty").jqxComboBox('selectItem', vendor);
    BindPartyDetail();
    var ArrReqNo = Req_No.split(',');

    setTimeout(function () {

        for (var i = 0; i < ArrReqNo.length; i++) {
            $("#DVReqNO").igCombo('value', ArrReqNo[i]);

            var TotalTaxAmt = CalculateTaxtableTotal();
            $("#TxtTotalAmt").val(TotalTaxAmt);
        }


        var StockType = $("#HStockType").val();

        if (StockType == 'Y') {
            alert('Stock PO  can`t be edited !');
            $('#BtnSave').hide();
            $("#DDLParty").jqxComboBox({ disabled: true });
        }
    }, 1000);




}
function ValidatePONoEdit() {
    var POno = $("#TxtPONo").val();
    var Compcode = $("#HCompcode").val();
    var Username = $("#HUsername").val();
    var Mattype = $("#HMatType").val();
    var Form_Type = "PO";
    var PODate = $("#DTPODate").val();

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/CheckPONoDaysValid",
        dataType: 'json',
        async: false,
        data: "{POno:" + JSON.stringify(POno) + ",PODate:" + JSON.stringify(PODate) + ",Compcode:" + JSON.stringify(Compcode) + ",Username:" + JSON.stringify(Username) + ",Mattype:" + JSON.stringify(Mattype) + ",Form_Type:" + JSON.stringify(Form_Type) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var Retstr = response.d;
            var strArr = Retstr.split('$');

            if (parseInt(strArr[0]) == 0) {
                alert('PO Date range not match to your right days,so you can`t edit.. !');
                $("#DTPODate").val(strArr[1]);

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
function Bind_Currency() {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCurrency",
            contentType: "application/json; charset=utf-8",

            data: {},
            dataType: "json",
            success: function (response) {

                $('#DDLCurrency').find('option').remove();
                $('#DDLImportCurrency').find('option').remove();

                $.each(response.d, function () {
                    $('#DDLCurrency').append($("<option></option>").attr("value", this.CurrencyName).text(this.CurrencyName));

                    if (this.CurrencyName == 'RS')
                        $('#DDLImportCurrency').append($("<option selected='selected'></option>").attr("value", this.CurrencyName).text(this.CurrencyName));
                    else
                        $('#DDLImportCurrency').append($("<option></option>").attr("value", this.CurrencyName).text(this.CurrencyName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function CheckMaxBuyerOrderPrice() {
    var Compcode = $("#HCompcode").val();
    var BuyerID = $("#DDLBuyer").find('option:selected').val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckOldBuyerPrice",
            contentType: "application/json; charset=utf-8",
            data: { Buyer: JSON.stringify(BuyerID), LoginCompCode: JSON.stringify(Compcode) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $("#HMaxOrderPrice").val(this.Ord_rate);
                    // if (this.Ord_rate != 0)
                    //      alertWithoutNotice('Max  rate of this Buyer is : (' + this.Ord_rate + ')');

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


}
function CheckMaxItemWiseMaxPrice(BuyerID, StyleId, Key_number, Item, PrintType, SizeQuality, Colour, UOM, Currency, RateType, CurrRate) {

    if (typeof RateType == 'undefined') {
        RateType = '';
    }

    var Compcode = $("#HCompcode").val();
    var Vendor = $("#DDLParty").jqxComboBox('val');

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckOldItemWiseVendorPrice ",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(Compcode), Vendor: JSON.stringify(Vendor), BuyerID: JSON.stringify(BuyerID)
                , StyleId: JSON.stringify(StyleId), Key_number: JSON.stringify(Key_number), Item: JSON.stringify(Item)
                , PrintType: JSON.stringify(PrintType), SizeQuality: JSON.stringify(SizeQuality), Colour: JSON.stringify(Colour)
                , UOM: JSON.stringify(UOM), Currency: JSON.stringify(Currency), RateType: JSON.stringify(RateType), CurrRate: JSON.stringify(CurrRate)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {

                    if (this.Ord_rate != 0)
                        alert('Max  rate of this Material is : (' + this.Ord_rate + ')');

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


}
function ROwHighLighted(RowId) {
    $('.ui-state-highlight').css('background', 'none');
    $('.ui-widget-content').css('background', 'white');
    $('.jqgrow ui-row-ltr').css('background', 'none');
    $('.ui-state-highlight').css('background', 'none');
    //$('#' + RowId).css('background', 'red');
    $('#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');
}
function RemoveHighlighted() {
    $("#DDLParty").change(function () {
        $(this).css('box-shadow', "");
    });

    //$("#TxtParty").keypress(function () {
    //    $("#DDLParty").css('box-shadow', "");
    //});
    $("#DDLPOCordinator").change(function () {
        $(this).css('box-shadow', "");
    });

    $("#DDLPOConcernPerson").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#DDLFabric").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#DDLProcess").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#DDLBuyer").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#DDLStyle").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#DDLKeyNumber").change(function () {
        $(this).css('box-shadow', "");
    });

    $("#txtRate").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#txtOrderQty").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#DDLUOM").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#DDLIssueFabric").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#DDLIssueProcess").change(function () {
        $(this).css('box-shadow', "");
        var IssueProcess = $("#DDLIssueProcess").find('option:select').text();
        if (IssueProcess == 'Grey') {
            $("#DDLIssuePrint").jqxComboBox('clearSelection');
            $("#DDLIssueColour").jqxComboBox('clearSelection');
        }

    });
    $("#DDLIssueUOM").change(function () {
        $(this).css('box-shadow', "");
    });

    $("#txtIssueQtyPer").change(function () {
        $(this).css('box-shadow', "");
    });
    //$("#LblIssueOrderQty").change(function () {
    //    $(this).css('box-shadow', "");
    //});

    $("#txtShrinkPer").change(function () {
        $(this).css('box-shadow', "");
    });
    $("#LblTotalQty").change(function () {
        $(this).css('box-shadow', "");
    });

    $("#DTDelDate").change(function () {
        $(this).css('box-shadow', "");
    });

    $("#DTDelEndDate").change(function () {
        $(this).css('box-shadow', "");
    });


}
function ShrinkCaluclation() {
    // var OrderQty = parseFloat($("#LblIssueOrderQty").text());
    var OrderQty = parseFloat($("#LblIssueOrderQtywithconv").text());
    var DecimalPoint = 3;//parseInt($("#HDecimal").val());


    var shrinkageQty = (parseFloat(OrderQty) * 100) / (100 - parseFloat($("#txtShrinkPer").val()))
    shrinkageQty = shrinkageQty.toFixed(DecimalPoint);
    if (isNaN(shrinkageQty)) {
        var shrinkageQty = 0;
    }

    $("#LblTotalQty").text(shrinkageQty);
}
function ShrinkCaluclationAcc() {
    // var OrderQty = parseFloat($("#LblIssueOrderQtyAcc").text());
    var OrderQty = parseFloat($("#LblIssueOrderQtyConvAcc").text());
    var DecimalPoint = parseInt($("#HDecimal").val());


    var shrinkageQty = (parseFloat(OrderQty) * 100) / (100 - parseFloat($("#txtShrinkPerAcc").val()))
    shrinkageQty = shrinkageQty.toFixed(DecimalPoint);

    if (isNaN(shrinkageQty)) {
        var shrinkageQty = 0;
    }


    $("#LblTotalQtyAcc").text(shrinkageQty);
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
                    alertWithoutNotice("Session Expired.Please Re-Login ...");
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;
}
function ValidatemainData() {
    //  var Party = $("#DDLParty").find('option:selected').val();

    var POType = $("#HPOType").val();
    var Party = $("#DDLParty").jqxComboBox('val');

    if (Party == '0' || Party == '') {
        $("#DDLParty").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please Select Vendor !');
        return false;
    }
    else {
        $("#DDLParty").css('box-shadow', '');
    }

    if ($("#DTDelDate").val() == '') {
        $("#DTDelDate").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Delivery date can`t be blank !');
        return false;
    }
    else {
        $("#DTDelDate").css('box-shadow', '');
    }

    if ($("#DTDelEndDate").val() == '') {
        $("#DTDelEndDate").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Delivery end date can`t be blank !');
        return false;
    }
    else {
        $("#DTDelEndDate").css('box-shadow', '');
    }

    var PO_Coordinator = $("#DDLPOCordinator").find('option:selected').val();
    if (PO_Coordinator == 0) {
        $("#DDLPOCordinator").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
        alertWithoutNotice('Please Select PO Coordinator !');
        return false;
    }
    else {
        $("#DDLPOCordinator").css('box-shadow', '');
    }

    var PO_ConcernPerson = $("#DDLPOConcernPerson").find('option:selected').val();

    if (POType != 'St') {
        if (PO_ConcernPerson == 0) {
            $("#DDLPOConcernPerson").css('box-shadow', 'inset 0 0 1em gold, 0 0 1em red');
            alertWithoutNotice('Please Select PO Concern Person  !');
            return false;
        }
        else {
            $("#DDLPOConcernPerson").css('box-shadow', '');
        }
    }

}
function alertWithoutNotice(message) {
    message = message.replace('$', '</br>');
    $("#Dvalertmsg").empty();

    $("#Dvalertmsg").append(message);

    $("#DVAlert").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        width: 'auto',
        title: "Alert !",
        buttons: {
            "Ok": function () {
                $("#DVAlert").dialog("close");

            },
        }, position: ['center', 'center']

    }).css("min-height", "50px").css("height", "auto").css("max-width", "500px").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");


}
function BindInstructionRemarks() {
    var Compcode = $("#HCompcode").val();
    var InstType = "1";
    var Mattype = $("#HMatType").val();
    //var Vendor = $("#DDLParty").find('option:selected').val();
    var Vendor = $("#DDLParty").jqxComboBox('val');
    var PO_no = $("#TxtPONo").val();

    $('#DvInstruction').jqGrid('GridUnload');
    $("#DvInstruction").jqGrid({
        url: URL + "/GetInstructionRemarks",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { CompCode: Compcode, InstType: InstType, MatType: Mattype, Vendor: Vendor, PO_no: PO_no },
        colNames: ['<input type="checkbox" id="cboxAll" onclick="RowcheckInstrunction(event,this)" checked="checked" />', '', 'Remarks', ''],
        colModel: [
            { name: 'ChkSelect', index: 'ChkSelect', align: 'center', width: 20, editoptions: { value: "True:False" }, formatter: ChkSelect },
            { name: 'Sr_no', index: 'Fabric', align: 'Left', hidden: true },
            { name: 'Instructions', index: 'Instructions', align: 'left', width: 400, formatter: TxtInstruction },
            { name: 'TblId', index: 'TblId', align: 'Left', hidden: true },

        ],
        //pager: '#DvInstructionpaging',
        height: 350,
        width: 800,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            $("#DvinstructionPopup").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                position: ['center', 'center'],
                height: 480,
                width: 830,
                title: "Instruction Remarks",
                close: function (ev, ui) {
                    if ($("#BtnSaveInstrunction").css('display') !== 'none') {
                        PrintPOReport(PO_no, 0); //for Open Report on close Instruction
                    }
                },

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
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
function ChkSelect(cellvalue, options, rowObject) {
    if (parseInt(rowObject.TblId) > 0)
        return "<input type='checkbox'  id='Chkselinstruction" + options.rowId + "' class='ChkRowInstr' onchange='CheckUncheck(event,this);' checked='checked'>";
    else {
        $("#cboxAll").prop("checked", false);
        return "<input type='checkbox'  id='Chkselinstruction" + options.rowId + "' class='ChkRowInstr' onchange='CheckUncheck(event,this);'>";
    }
}
function TxtInstruction(cellvalue, options, rowObject) {
    return "<input type='text'  id='TxtPOinstruction" + options.rowId + "' value='" + rowObject.Instructions + "' title='" + rowObject.Instructions + "' style='width:730px;border:1px;'>";
}
function RowcheckInstrunction(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var check = $("#cboxAll").prop('checked') == true;

    if (check == true)
        $('.ChkRowInstr').attr('checked', true);
    else
        $('.ChkRowInstr').attr('checked', false);
}
function CheckUncheck(e, ctrl) {

    var CheckedInst = $(".ChkRowInstr:checked").length;
    var CheckedAllinst = $(".ChkRowInstr").length;

    if (CheckedInst == CheckedAllinst) {
        $("#cboxAll").prop("checked", true);
    }
    else {
        $("#cboxAll").prop("checked", false);
    }

}
function SavePoInstrunction() {

    var GridMaindata = GetInstructiondata();
    var Mattype = $("#HMatType").val();
    var PONo = $("#TxtPONo").val();
    var Compcode = $("#HCompcode").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveInstructionRemarks",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
            ",MatType:" + JSON.stringify(Mattype) +
            ",PONo:" + JSON.stringify(PONo) +
            ",Compcode:" + JSON.stringify(Compcode) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alertWithoutNotice('Record saved successfully !');
            }
            else {
                alertWithoutNotice('Something going wrong  !');
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}
function GetInstructiondata() {
    var GridJdata = new Array();
    var idDetails = jQuery("#DvInstruction").getDataIDs();
    var Countarr = 0;
    for (var j = 0; j < idDetails.length; j++) {

        var check = $("#Chkselinstruction" + (j + 1)).prop('checked') == true;
        if (check == true) {
            GridJdata[Countarr] = {

                "id": $('#DvInstruction').jqGrid('getCell', idDetails[j], 'TblId')
                , "Remarks": $('#TxtPOinstruction' + (j + 1)).val()
                , "SrNo": $('#DvInstruction').jqGrid('getCell', idDetails[j], 'Sr_no')
            }

            Countarr += 1;
        }


    }

    return GridJdata;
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
function ChangePurchaseType() {
    if ($("#DDLPurchaseType").find('option:selected').val() == 2) {
        $('#DDLImportDlvTerm').val('0').find('option:selected');
        $('#DDLImportCurrencyType').val('0').find('option:selected');
        $('#DDLImportCurrency').val('RS').find('option:selected');
        $('#TxtAttention').val('');
        $('#TxtFrom').val('');
        $('#DDLShipmentMode').val('0').find('option:selected');
        $("#BtnImportDetail").hide();
    }
    else {
        $("#BtnImportDetail").show();
        $('#DDLImportDlvTerm').val('FOB').find('option:selected');
        $('#DDLImportCurrency').val('US$').find('option:selected');
        ImportDetailHandler('');
    }

}
function PrintPOReport(PONos, PreviewType) {
    var POType = $("#HPOType").val();

    var checkAccountCopy = 0, AllPrintType = '', WithoutRemarkPrint = 0;
    $("input:checkbox[class=Chkprint]:checked").each(function () {
        AllPrintType += $(this).val() + ',';
    });

    if ($('#ChkWithoutRemarkPrint').prop('checked'))
        WithoutRemarkPrint = 1;

    AllPrintType = AllPrintType.slice(0, -1);

    var URL = "";
    var Compcode = $("#HCompcode").val();
    URL = "/Reports/PrintReport.aspx?ChallanNo=" + PONos + "&MatType=F&Compcode=" + Compcode + "&ReportName=PO_Fab&Option=1&RepType=F&ReportType=" + AllPrintType + "";
    URL += "&PreviewType=" + PreviewType + "&POType=" + POType + "&WithoutRemarkPrint=" + WithoutRemarkPrint + "";

    window.open(URL, 'ModalPopUp', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

    //URL = "/Reports/PrintReport.aspx?ChallanNo=" + $("#TxtPONo").val() + "&MatType=F&Compcode=" + Compcode + "&ReportName=PO_Fab&Option=1&RepType=F";
    //window.open(URL, 'ModalPopUp', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

}

function BindReqNoNO(PO_Number) {
    var DDLCtrl = "DVReqNO";


    var CompCode = $("#HCompcode").val();
    var FilterReqNo = "";// ($("#txtReqNO").val() == '-Select-' ? '' : $("#txtReqNO").val());
    var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var FabricType = $("#DDLFabricType").find('option:selected').text();
    var POType = $("#HPOType").val();
    var Mattype = $("#HMatType").val();
    var Mode = 0;
    var Party = $("#DDLParty").jqxComboBox('val') == "" ? "0" : $("#DDLParty").jqxComboBox('val');
    if ($("#BtnSave").val() === 'Update')
        Mode = 1;


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindRequisitionNo",
            contentType: "application/json; charset=utf-8",
            data: {
                FilterReqNo: JSON.stringify(FilterReqNo), CompCode: JSON.stringify(CompCode), PurchaseType: JSON.stringify(PurchaseType), FabricType: JSON.stringify(FabricType)
                , POType: JSON.stringify(POType), Mattype: JSON.stringify(Mattype), Mode: JSON.stringify(Mode), PO_Number: JSON.stringify(PO_Number), vendor: JSON.stringify(Party)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;


                $("#" + DDLCtrl).igCombo({

                    dataSource: sou,
                    //width: "270px",
                    width: 120,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 150,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    virtualization: true,
                    headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    multiSelection: {
                        enabled: true,
                        showCheckboxes: true,
                    },
                });

                $("#" + DDLCtrl).igCombo('option', 'disabled', true);

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPOGroupedGrid(FabricType, Po_Number) {
    var PrintColour = false;
    if (FabricType == 'Grey')
        PrintColour = true;
    var StyleChkWithFab = "";
    var WidthFabcheck = 1;
    var PurchaseType = $('#DDLPurchaseType').find('option:selected').val();
    if (PurchaseType == 1) {
        StyleChkWithFab = "Style='Display:none'";
        WidthFabcheck = 0;
    }
    var Compcode = $("#HCompcode").val();

    var Knits_Flag = $("#HKnits_Flag").val();
    var Mattype = $("#HMatType").val();
    var POType = $("#HPOType").val();
    var ReqNos = GetSelectedItemfromDropDown('DVReqNO');
    var OrderHeadName = "Order Qty";
    var POTypeHide = true;
    var EditMode = false;
    var WidthGrid = 1200;
    var Chekboxstyle = "";
    var ChekboxWithFab = "";

    var WithFabCheck = $('#HWithFab').val();

    if (POType == "BO" || POType == 'St') {
        OrderHeadName = 'Tot. Required';
        POTypeHide = false;
        EditMode = true;
        WidthGrid = 1200;
    }

    if ($("#BtnSave").val() == 'Update') {
        Chekboxstyle = "style='display:none'";
    }
    //New rulle apply Discussed BY Pawan sir and dillip

    //if ($("#BtnSave").val() == 'Update' || (POType != 'St' && POType != 'BO') || (POType == 'BO' && WithFabCheck == 1)) {
    //    ChekboxWithFab = "style='display:none'";
    //    WidthFabcheck = 0;
    //}

    if ($("#BtnSave").val() == 'Update' || (POType != 'St')) {
        ChekboxWithFab = "style='display:none'";
        WidthFabcheck = 0;
    }
    if (POType == 'BO' && WithFabCheck == 0) {
        ChekboxWithFab = "";
        WidthFabcheck = 1;
    }


    $('#GrdPODetailGrouped').jqGrid('GridUnload');
    $("#GrdPODetailGrouped").jqGrid({
        url: URL + "/GetPOMainGriddataEdit",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { CompCode: Compcode, PO_No: Po_Number, Knits_Flag: Knits_Flag, MatType: Mattype, POType: POType, ReqNos: ReqNos, GroupType: "1", FabricType: FabricType },
        colNames: ['Req#', 'Fabric', 'Print', 'Colour', 'Quality', 'Process'

            , '<span title="' + OrderHeadName + '">' + OrderHeadName + '</span>'
            , '<span title="Already Made">Already Made </span>'
            , '<span title="To be made">To be made</span>'

            , '<span title="' + OrderHeadName + '">' + OrderHeadName + '</span>'
            , '<span title="Already Made">Already Made </span>'
            , '<span title="To be made">To be made</span>'

            , 'MOQ', '<span title="Current Po">Current Po</span> <br/> <input type="checkbox" onclick="ChangeGroupCurrQty(event,this);" ' + Chekboxstyle + ' />'
            , 'Rate <br/> <input type="checkbox" onclick="ChangeGroupRate(event,this);" ' + Chekboxstyle + '/>'
            , 'Del.Date', 'UOM', '', 'Remarks', 'L_Size', '<span title="Change Fab Type">With Fab </span> <br/> <input ' + StyleChkWithFab + ' type="checkbox" onclick="ChangeGroupWithFab(event,this);" ' + ChekboxWithFab + ' />', '', '', 'Buyer', 'Style', 'Key Number'
            , 'Width', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', ''
        ],
        colModel: [
            { name: 'Req_No', index: 'Req_No', align: 'Left', width: 65, hidden: POTypeHide },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 60 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },

            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60, formatter: TxtOrderQtyGroup, hidden: true },
            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 60, formatter: AlreadymadeGroup, hidden: true },
            { name: 'POToBeMade', index: 'POToBeMade', align: 'right', width: 60, formatter: POToBeMadeGroup, hidden: true },


            { name: 'OrderQtyDisp', index: 'OrderQtyDisp', align: 'right', width: 60, formatter: TxtOrderQtyDispGroup },
            { name: 'AlreadymadeDisp', index: 'AlreadymadeDisp', align: 'right', width: 60, formatter: AlreadymadeDispGroup, hidden: POTypeHide },
            { name: 'POToBeMadeDisp', index: 'POToBeMadeDisp', align: 'right', width: 60, formatter: POToBeMadeDispGroup, hidden: POTypeHide },

            { name: 'MOQ', index: 'MOQ', align: 'right', width: 40, formatter: CurrentMOQGroup, hidden: POTypeHide },
            { name: 'CurrentPO', index: 'CurrentPO', align: 'right', width: 60, formatter: CurrentPOQtyGroup, hidden: POTypeHide },
            { name: 'Rate', index: 'Rate', align: 'right', width: 50, formatter: TxtRateGroup },
            { name: 'DelDate', index: 'DelDate', align: 'left', width: 90, formatter: RowWiseDelDateGroup, hidden: true },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 1, hidden: true },
            { name: 'RemarksText', index: 'RemarksText', align: 'center', width: 80, formatter: TxtPoItemRemarks, },
            { name: 'L_Size', index: 'L_Size', align: 'center', width: 40, formatter: TxtLSizeGroup, },
            { name: 'WithFab', index: 'WithFab', align: 'center', width: 40, },
            { name: 'lnkIssue', index: 'lnkIssue', align: 'center', width: 40, formatter: lnkIssueGroup },
            { name: 'lnkEdit', index: 'lnkEdit', align: 'center', width: 40, formatter: LnkEditGroup },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 60, },
            { name: 'Style', index: 'Style', align: 'left', width: 70, },
            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 70, },
            { name: 'Width', index: 'Width', align: 'right', width: 40, },
            { name: 'FabricId', index: 'FabricId', hidden: true },
            { name: 'QualityId', index: 'QualityId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'BuyerId', index: 'BuyerId', hidden: true },
            { name: 'StyleId', index: 'StyleId', hidden: true },
            { name: 'PrintId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'POId', index: 'POId', hidden: true },
            { name: 'ValidRow', index: 'ValidRow', hidden: true },
            { name: 'RecQty', index: 'RecQty', hidden: true },
            { name: 'Approx', index: 'Approx', hidden: true },
            { name: 'Currency', index: 'Currency', hidden: true },
            { name: 'CurrencyType', index: 'CurrencyType', hidden: true },
            { name: 'FOC', index: 'FOC', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true, },
            { name: 'PoRemarks', index: 'PoRemarks', hidden: true, },
            { name: 'ReqId', index: 'ReqId', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'DECIMALS', index: 'DECIMALS', hidden: true, editoptions: { defaultValue: '0' } },

            { name: 'IssueQtyF', index: 'IssueQtyF', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'IssueQtyA', index: 'IssueQtyA', hidden: true, editoptions: { defaultValue: '0' } },


            { name: 'ShowQty_issue', index: 'ShowQty_issue', hidden: true, editoptions: { defaultValue: '0' } },
            { name: 'ShowQty_issueA', index: 'ShowQty_issueA', hidden: true, editoptions: { defaultValue: '0' } },

            //{ name: 'IssueQty', index: 'IssueQty', hidden: true, editoptions: { defaultValue: '0' } },

            { name: 'Po_Coordinator', index: 'Po_Coordinator', hidden: true, },
            { name: 'Style_fab_id', index: 'Style_fab_id', hidden: true, },
            { name: 'Fin_Width', index: 'Fin_Width', hidden: true, },
            { name: 'Edp_No', index: 'Edp_No', hidden: true, },
            { name: 'Issue_Flag', index: 'Issue_Flag', hidden: true, },
            { name: 'Moq_Allowed', index: 'Moq_Allowed', hidden: true },
            { name: 'MoqChk', index: 'MoqChk', hidden: true }
        ],
        //pager: '#DvPONoEditpaging',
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
            var $grid = $(this.bDiv).find('>div:first>table.ui-jqgrid-btable:first'),
                shrinkToFit = $grid.jqGrid('getGridParam', 'shrinkToFit');

            $grid.jqGrid('setGridWidth', this.newWidth, shrinkToFit);
        },
        loadComplete: function () {

            var StockType = $("#HStockType").val();

            if (POType == "BO" || POType == 'St')
                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "lnkEdit");

            if (FabricType == 'Grey') {

                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "Print");
                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "Colour");
                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "WithFab");
                jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "lnkIssue");
                jQuery("#GrdPODetailGrouped").jqGrid('setGridWidth', 1080);
            }
            else {
                jQuery("#GrdPODetailGrouped").jqGrid('showCol', "Print");
                jQuery("#GrdPODetailGrouped").jqGrid('showCol', "Colour");

                if (StockType != "Y") {
                    jQuery("#GrdPODetailGrouped").jqGrid('showCol', "WithFab");
                    jQuery("#GrdPODetailGrouped").jqGrid('showCol', "lnkIssue");
                }
                else {
                    jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "WithFab");
                    jQuery("#GrdPODetailGrouped").jqGrid('hideCol', "lnkIssue");
                }

                jQuery("#GrdPODetailGrouped").jqGrid('setGridWidth', 1200);
            }


            var idPODetails = jQuery("#GrdPODetailGrouped").getDataIDs();
            if (idPODetails.length > 0) {
                var PoRemarks = $('#GrdPODetailGrouped').jqGrid('getCell', 1, 'PoRemarks');
                var Po_Coordinator = $('#GrdPODetailGrouped').jqGrid('getCell', 1, 'Po_Coordinator');

                $("#HPOCoordinator").val(Po_Coordinator);

                $("#TxtPORemarks").val(PoRemarks);
                $(".CurrDelDate").val($("#DTDelDate").val());
                $(".CurrDelDate").datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: $('#DTPODate').val()
                });
                var AddEdit = ($("#BtnSave").val() == "Save" ? "0" : "1");
                if (AddEdit == 0) {
                    BindCoordinator();
                    //$('#DDLPOCordinator').val(Po_Coordinator).find('option:selected');
                    // $('#DDLPOConcernPerson').val(Po_Coordinator).find('option:selected');
                }


            }
            if (Po_Number != '') {
                for (var i = 0; i < idPODetails.length; i++) {
                    var Rowno = idPODetails[i];
                    CalculateQty(Rowno);
                }
            }

            GetTotalQty();

        },
        onCellSelect: function (rowId, iCol, content, event) {
            if (iCol != 20)
                return;

            if (WidthFabcheck == 0)
                return;

            var GoupWithFab = $('#GrdPODetailGrouped').jqGrid('getCell', rowId, 'WithFab');
            if (GoupWithFab == 'Y') {
                $('#GrdPODetailGrouped').jqGrid('setCell', rowId, 'WithFab', 'N');
                $('#AlnkIssueGrouppop' + rowId).removeClass('Hide');
            }
            else {
                $('#GrdPODetailGrouped').jqGrid('setCell', rowId, 'WithFab', 'Y');
                $('#AlnkIssueGrouppop' + rowId).addClass('Hide');
            }

            ReplicateWithFab(rowId);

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
function ChangeGroupRate(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdPODetailGrouped").getDataIDs();

    var CurrRate = "0";
    CurrRate = $('#TxtGRateQtyGroup1').val();
    var MainApprox = $('#GrdPODetailGrouped').jqGrid('getCell', 1, 'Approx');


    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        $('#TxtGRateQtyGroup' + CurrRow).val(CurrRate);
        $('#GrdPODetailGrouped').jqGrid('setCell', CurrRow, 'Approx', MainApprox);

        RateChange(CurrRow, CurrRate, MainApprox);
    }

}
function ChangeGroupCurrQty(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdPODetailGrouped").getDataIDs();

    var CurrQty = "0";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        CurrQty = $('#txtPOToBeMadeGroup' + CurrRow).attr('title');

        $('#txtCurrentPOQtyGroup' + CurrRow).val(CurrQty);

        var CurrRate = ($('#TxtGRateQtyGroup' + CurrRow).val().trim() == '' ? '0' : $('#TxtGRateQtyGroup' + CurrRow).val());

        if (CurrQty > 0 && CurrRate == 0) {
            $('#TxtGRateQtyGroup' + CurrRow).val(1);
            RateChange(CurrRow, 1, 1);
        }
        else if (CurrQty == 0) {
            $('#TxtGRateQtyGroup' + CurrRow).val(0);
            RateChange(CurrRow, 0, 1);
        }

        RenderedIntoDetailGrid($("#txtCurrentPOQtyGroup" + CurrRow).val(), CurrRow);
        ChangeCurrentPOQty(CurrRow, CurrQty);
    }

    GetTotalQty();

}
function ChangeGroupWithFab(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdPODetailGrouped").getDataIDs();

    var CurrQty = "0";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var GoupWithFab = $('#GrdPODetailGrouped').jqGrid('getCell', CurrRow, 'WithFab');
        if (GoupWithFab == 'Y') {
            $('#GrdPODetailGrouped').jqGrid('setCell', CurrRow, 'WithFab', 'N');
            $('#AlnkIssueGrouppop' + CurrRow).removeClass('Hide');
        }
        else {
            $('#GrdPODetailGrouped').jqGrid('setCell', CurrRow, 'WithFab', 'Y');
            $('#AlnkIssueGrouppop' + CurrRow).addClass('Hide');
        }

        ReplicateWithFab(CurrRow);
    }

}
function ReplicateWithFab(Rowno) {
    var GroupReq_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');
    var GoupWithFab = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'WithFab');
    var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');
    var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');

    var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var CurrIssueQtyF = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'IssueQtyF'));
    var CurrIssueQtyA = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'IssueQtyA'));
    var RecQty = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'RecQty'));
    var GroupWidth = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Width');

    var idDetails = jQuery("#GrdPODetail").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var Currrow = j + 1;

        var Req_No = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Req_No');
        var Fabric = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Fabric');
        var Print = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Print');
        var Colour = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Colour');

        var Quality = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Quality');
        var Process = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Process');
        var UOM = $('#GrdPODetail').jqGrid('getCell', Currrow, 'UOM');
        var Buyer = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Buyer');
        var Style = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Style');
        var Key_number = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Key_number');
        var Width = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Width');

        if (Req_No == GroupReq_No && Fabric == GroupFabric && Print == GroupPrint && Colour == GroupColour && Quality == GroupQuality && Process == GroupProcess
            && UOM == GroupUOM && Buyer == GroupBuyer && Style == GroupStyle && Key_number == GroupKey_number && Width == GroupWidth) {
            $('#GrdPODetail').jqGrid('setCell', Currrow, 'WithFab', GoupWithFab);

        }
    }

}
function ChangeCurrentPOQty(Rowno, curQty) {
    if (curQty == '')
        curQty = 0;


    var Mode = 0;
    if ($("#BtnSave").val() === 'Update')
        Mode = 1;

    var DECIMALS = $('#GrdPODetail').jqGrid('getCell', Rowno, 'DECIMALS');

    var GroupReq_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');
    var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');
    var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var CurrIssueQtyF = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'IssueQtyF'));
    var CurrIssueQtyA = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'IssueQtyA'));
    var RecQty = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'RecQty'));

    var CurrIssueQty = 0;
    if (CurrIssueQtyF > CurrIssueQtyA) {
        CurrIssueQty = CurrIssueQtyF.toFixed(2);
    }
    else {
        CurrIssueQty = CurrIssueQtyA.toFixed(2);
    }
    var POToBeMadeGroup = $("#txtPOToBeMadeGroup" + Rowno).attr('title'); //CHeck By Main Filed Not Display Field Both are diffrent

    if (parseFloat(curQty).toFixed(2) - parseFloat(POToBeMadeGroup).toFixed(2) > 0) {

        alert('Current PO Qty Can`t be greater than Po To be made !');
        $("#txtCurrentPOQtyGroup" + Rowno).val(0);
        curQty = 0;
        $("#txtPOToBeMadeGroup" + Rowno).val($("#txtPOToBeMadeGroup" + Rowno).attr('title'));
        RenderedIntoDetailGrid(curQty, Rowno);
        if (Mode == 0) {
            $('#TxtGRateQtyGroup' + Rowno).val(0);
            RateChange(Rowno, 0, 1);
        }
    }
    else {

        var CurrPOToBemade = parseFloat(POToBeMadeGroup).toFixed(3) - parseFloat(curQty).toFixed(3);
        $("#txtPOToBeMadeGroup" + Rowno).val(CurrPOToBemade);
        RenderedIntoDetailGrid(curQty, Rowno);

        var CurrRate = ($('#TxtGRateQtyGroup' + Rowno).val().trim() == '' ? '0' : $('#TxtGRateQtyGroup' + Rowno).val());

        if (curQty > 0 && CurrRate == 0) {
            if (Mode == 0)
                $('#TxtGRateQtyGroup' + Rowno).val(1);
            RateChange(Rowno, 1, 1);
        }
        else if (curQty == 0) {
            if (Mode == 0) {
                $('#TxtGRateQtyGroup' + Rowno).val(0);
                RateChange(Rowno, 0, 1);
            }
        }
    }

    GetTotalQty();

}
function BlurCurrentPOQty(Rowno, curQty) {
    if (curQty == '')
        curQty = 0;

    var DECIMALS = $('#GrdPODetail').jqGrid('getCell', Rowno, 'DECIMALS');
    var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');
    var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var CurrIssueQtyF = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'IssueQtyF'));
    var CurrIssueQtyA = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'IssueQtyA'));

    var ShowQty_issue = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'ShowQty_issue'));
    var ShowQty_issueA = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'ShowQty_issueA'));

    var RecQty = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'RecQty'));


    var CurrIssueQty = 0, CurrIssueQtyShow = 0;
    if (CurrIssueQtyF > CurrIssueQtyA) {
        CurrIssueQty = CurrIssueQtyF.toFixed(2);
        CurrIssueQtyShow = ShowQty_issue.toFixed(2);
    }
    else {
        CurrIssueQty = CurrIssueQtyA.toFixed(2);
        CurrIssueQtyShow = ShowQty_issueA.toFixed(2);
    }


    var POToBeMadeGroup = $("#txtPOToBeMadeGroup" + Rowno).attr('title');

    if (parseFloat(curQty) - parseFloat(POToBeMadeGroup) > 0) {
        alert('Current PO Qty Can`t be greater than Po To be made !');
        $("#txtCurrentPOQtyGroup" + Rowno).val(0);
        curQty = 0;
        $("#txtPOToBeMadeGroup" + Rowno).val($("#txtPOToBeMadeGroup" + Rowno).attr('title'));
        RenderedIntoDetailGrid(0, Rowno);
    }
    else {

        var CurrPOToBemade = parseFloat(POToBeMadeGroup) - parseFloat(curQty);
        $("#txtPOToBeMadeGroup" + Rowno).val(CurrPOToBemade);
        RenderedIntoDetailGrid(curQty, Rowno);

    }

    if ($("#BtnSave").val() == 'Update') {

        if (parseFloat(curQty) < RecQty && RecQty != 0) {
            alert('Current Qty can`t be reduce than Rec. Qty : (' + RecQty.toFixed(2) + ')');
            $("#txtPOToBeMadeGroup" + Rowno).val(0);
            //  $("#txtPOToBeMadeGroup" + Rowno).val($("#txtPOToBeMadeGroup" + Rowno).attr('title') - RecQty);
            //$("#txtCurrentPOQtyGroup" + Rowno).val($("#txtPOToBeMadeGroup" + Rowno).attr('title'));
            $("#txtCurrentPOQtyGroup" + Rowno).val($("#txtCurrentPOQtyGroup" + Rowno).attr('title'));

            RenderedIntoDetailGrid($("#txtCurrentPOQtyGroup" + Rowno).val(), Rowno);
            return;
        }

        var CurrPO = $("#txtCurrentPOQtyGroup" + Rowno).attr('title');

        if (parseFloat(curQty) < CurrIssueQty && CurrIssueQty != 0 && parseFloat(CurrPO) > parseFloat(curQty)) {
            alert('Current Qty can`t be less than PO Qty :- ' + CurrIssueQty + ' , Issued qty is :- ' + CurrIssueQtyShow);

            //alert('Current Qty can`t be reduce than Issue Qty : (' + CurrIssueQty + ') I');
            //   $("#txtPOToBeMadeGroup" + Rowno).val($("#txtPOToBeMadeGroup" + Rowno).attr('title') - CurrIssueQty);
            $("#txtPOToBeMadeGroup" + Rowno).val(0);
            // $("#txtCurrentPOQtyGroup" + Rowno).val($("#txtPOToBeMadeGroup" + Rowno).attr('title'));
            $("#txtCurrentPOQtyGroup" + Rowno).val($("#txtCurrentPOQtyGroup" + Rowno).attr('title'));
            RenderedIntoDetailGrid($("#txtCurrentPOQtyGroup" + Rowno).val(), Rowno);
            return;
        }
    }

    //var Knits_Flag = $("#HKnits_Flag").val();
    // if (Knits_Flag == "N") {
    AutoUpDateIssue(Rowno);
    // }


}
function RenderedIntoDetailGrid(curQty, Rowno) {

    var DECIMALS = $('#GrdPODetail').jqGrid('getCell', Rowno, 'DECIMALS');
    var GroupReq_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');
    var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');
    var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var CurrIssueQtyF = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'IssueQtyF'));
    var CurrIssueQtyA = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'IssueQtyA'));
    var RecQty = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'RecQty'));
    var GroupWidth = parseFloat($('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Width'));
    var idDetails = jQuery("#GrdPODetail").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var Currrow = j + 1;
        var Req_No = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Req_No');
        var Fabric = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Fabric');
        var Print = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Print');
        var Colour = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Colour');

        var Quality = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Quality');
        var Process = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Process');
        var UOM = $('#GrdPODetail').jqGrid('getCell', Currrow, 'UOM');
        var Buyer = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Buyer');
        var Style = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Style');
        var Key_number = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Key_number');
        var Width = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Width');


        if (Req_No == GroupReq_No && Fabric == GroupFabric && Print == GroupPrint && Colour == GroupColour && Quality == GroupQuality && Process == GroupProcess
            && UOM == GroupUOM && Buyer == GroupBuyer && Style == GroupStyle && Key_number == GroupKey_number && Width == GroupWidth) {

            var POToBeMade = $("#txtPOToBeMade" + Currrow).val();
            $("#txtCurrentPOQty" + Currrow).val(0);
            var POToBeMadeNew = $("#txtPOToBeMade" + Currrow).attr('title');


            if (parseFloat(curQty) - parseFloat(POToBeMadeNew) > 0) {
                curQty -= POToBeMadeNew;
                $("#txtCurrentPOQty" + Currrow).val(POToBeMadeNew);
                $("#txtPOToBeMade" + Currrow).val(0);

            }
            else {
                $("#txtCurrentPOQty" + Currrow).val(parseFloat(curQty).toFixed(3));
                $("#txtPOToBeMade" + Currrow).val(parseFloat(POToBeMadeNew) - parseFloat(curQty));

                // $("#txtPOToBeMade" + Currrow).val(curQty);
                curQty = 0;
            }
        }
    }

}
function ChangeRatePOQty(Rowno, RateGroup) {

    var BuyerId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'BuyerId');
    var StyleId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'StyleId');
    var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'FabricId');
    var PrintId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'PrintId');
    var QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'QualityId');
    var ColourId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'ColourId');
    var UOMId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOMId');
    var Currency = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Currency');
    var RateType = "" //$('input[type=radio][name=RateType]:checked').val();

    var CurrRate = $('#TxtGRateQtyGroup' + Rowno).val();

    CheckMaxItemWiseMaxPrice(BuyerId, StyleId, Key_number, FabricId, PrintId, QualityId, ColourId, UOMId, Currency, RateType, CurrRate);

    var ApproxConfirm = 0;

    if ($("#BtnSave").val() === 'Update') {
        $("input[name=ApproxFixed]").attr('disabled', 'disabled');
    }
    var GApprox = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Approx');
    $("input[name=ApproxFixed][value=" + GApprox + "]").prop('checked', true);

    $("#DVApprox").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 120,
        width: 200,
        title: "Approx rate Confirmation",
        beforeClose: function (event, ui) {
            ApproxConfirm = $('input[type=radio][name=ApproxFixed]:checked').val();
            RateChange(Rowno, RateGroup, ApproxConfirm);

        },
        buttons: {
            "Ok": function () {
                //ApproxConfirm = $('input[type=radio][name=ApproxFixed]:checked').val();
                //RateChange(Rowno, RateGroup, ApproxConfirm);
                $(this).dialog('close');

            },
            "Close": function () {
                //ApproxConfirm = $('input[type=radio][name=ApproxFixed]:checked').val();
                // RateChange(Rowno, RateGroup, ApproxConfirm);
                $(this).dialog('close');
            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");


}
function MOQChange(Rowno, MOQ) {

    var CurrQty = $('#txtCurrentPOQtyGroup' + Rowno).val();
    var OrderQtyDispGroup = $('#txtGOrderQtyDispGroup' + Rowno).val();

    var CurrentMOQGroup = $('#txtCurrentMOQGroup' + Rowno).val();
    var Moq_Allowed = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Moq_Allowed');
    var Moq_Allowed_Qty = parseFloat(OrderQtyDispGroup) * parseFloat(Moq_Allowed) / 100;
    var MoqChk = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'MoqChk');

    if (MoqChk == 1) {
        if (parseFloat(Moq_Allowed_Qty) < parseFloat(CurrentMOQGroup)) {
            alert("MOQ Can't Greater than " + Moq_Allowed + "% of Total Require Qty");
            $('#txtCurrentMOQGroup' + Rowno).val(0);
        }
    }

    CalculateQty(Rowno);

    ChangeCurrentPOQty(Rowno, CurrQty);

    var POToBeMadeGroup = $('#txtPOToBeMadeGroup' + Rowno).val();
    $('#txtPOToBeMadeDispGroup' + Rowno).val(POToBeMadeGroup);

}

function MOQBlurEvent(Rowno, MOQ) {
    var MOQBreakup = $('#HMOQBreakup').val();
    if (MOQBreakup == 1) {
        MOQOpenPopup(Rowno);
    }
}
function MOQOpenPopup(RowId) {


    var Req_No = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Req_No');
    var Fabric = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Fabric');
    var Quality = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Quality');
    var Process = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Process');
    var Style = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Style');
    var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Key_number');
    var UOM = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOM');
    var Width = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Width');
    var POId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'POId');
    var FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'FabricId');
    var QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'QualityId');
    var Print = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Print');
    var PrintId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'PrintId');
    var Colour = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Colour');
    var ColourId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'ColourId');
    var UOMId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOMId');

    var UniQueItem = Req_No + Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM + Width;

    $("#DlgMOQpopup").data('UniQueItem', UniQueItem);
    $("#DlgMOQpopup").data('Req_No', Req_No);
    $("#DlgMOQpopup").data('CurrRowId', RowId);


    BindMOQSplitGrid(RowId);
    setTimeout(function () {
        ExchangeMOQBigToSmall();
    }, 500);


    $("#DlgMOQpopup").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 500,
        width: 700,
        title: "MOQ item wise Breakup..",
        show: {
            effect: "slide",
            duration: 500
        },
        hide: {
            effect: "fade",
            duration: 500
        },
        beforeClose: function () {
            if (ValidateMOQ() == 1)
                return false;
        },
        close: function (ev, ui) {
            ExchangeMOQSmallToBig();

        },
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}
function SizeChange(Rowno, Size) {
    if (Size < 96) {
        alertWithoutNotice('Size can`t be less than 96 !');
        $("#txtL_SizeGroup" + Rowno).val(96);
    }
    else if (Size > 100) {
        alertWithoutNotice('Size can`t be greater than 100 !');
        $("#txtL_SizeGroup" + Rowno).val(100);
    }

    CalculateQty(Rowno);
}
function CalculateQty(Rowno) {

    var MOQ = $("#txtCurrentMOQGroup" + Rowno).val();
    if (MOQ == '') {
        $("#txtCurrentMOQGroup" + Rowno).val(0);
        MOQ = 0;
    }
    var OrderQtyGroup = $("#txtGOrderQtyGroup" + Rowno).attr('title');
    var AlreadymadeGroup = $("#txtAlreadymadeGroup" + Rowno).attr('title');
    //var POToBeMadeGroup = $("#txtPOToBeMadeGroup" + Rowno).attr('title');
    var POToBeMadeGroup = $("#txtPOToBeMadeGroup" + Rowno).val();
    var CurrentPOQtyGroup = $("#txtCurrentPOQtyGroup" + Rowno).val();
    var L_SizeGroup = $("#txtL_SizeGroup" + Rowno).val();
    var LsizePer = "0";
    if (L_SizeGroup == 0 || L_SizeGroup == "") {
        $("#txtL_SizeGroup" + Rowno).val(0);
    }
    else {
        LsizePer = (parseFloat(OrderQtyGroup) * (100 - parseFloat(L_SizeGroup))) / 100;
    }

    var PerTotReq = (parseFloat(MOQ) / parseFloat(OrderQtyGroup)) * 100;

    //PerTotReq = (parseFloat($("#txtL_SizeGroup" + Rowno).val()) / parseFloat(PerTotReq)) * 100;

    //    PerTotReq = PerTotReq + (parseFloat(PerTotReq) * parseFloat($("#txtL_SizeGroup" + Rowno).val())) / 100;

    OrderQtyGroup = parseFloat(OrderQtyGroup) + parseFloat(LsizePer);

    var RateGroup = $("#TxtGRateQtyGroup" + Rowno).val();
    var OrderQtyGroup = parseFloat(OrderQtyGroup) + parseFloat(MOQ);

    var GroupDECIMALS = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'DECIMALS');

    $("#txtGOrderQtyGroup" + Rowno).val(OrderQtyGroup.toFixed(GroupDECIMALS));

    var toBemade = parseFloat(OrderQtyGroup) - parseFloat(AlreadymadeGroup);
    $("#txtPOToBeMadeGroup" + Rowno).val(toBemade);
    $("#txtPOToBeMadeGroup" + Rowno).attr('title', toBemade);


    var GroupReq_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');
    var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');

    var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var GroupWidth = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Width');

    var ExtraPer = (parseFloat(MOQ) * 100) / parseFloat(OrderQtyGroup);

    var idDetails = jQuery("#GrdPODetail").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var Currrow = j + 1;
        var Req_No = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Req_No');
        var Fabric = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Fabric');
        var Print = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Print');
        var Colour = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Colour');
        var Quality = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Quality');
        var Process = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Process');
        var UOM = $('#GrdPODetail').jqGrid('getCell', Currrow, 'UOM');
        var Buyer = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Buyer');
        var Style = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Style');
        var Key_number = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Key_number');
        var DECIMALS = $('#GrdPODetail').jqGrid('getCell', Currrow, 'DECIMALS');
        var Width = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Width');

        if (Req_No == GroupReq_No && Fabric == GroupFabric && Print == GroupPrint && Colour == GroupColour && Quality == GroupQuality && Process == GroupProcess
            && UOM == GroupUOM && Buyer == GroupBuyer && Style == GroupStyle && Key_number == GroupKey_number && Width == GroupWidth) {

            $("#txtCurrentMOQ" + Currrow).val(MOQ);

            $("#txtL_Size" + Currrow).val(L_SizeGroup);
            var OrderQty = $("#txtGOrderQty" + Currrow).attr('title');
            var PerVal = (parseFloat(OrderQty) * parseFloat(PerTotReq)) / 100;
            var CurrTotReq = parseFloat(OrderQty) + PerVal;
            CurrTotReq = parseFloat(CurrTotReq) + (parseFloat(CurrTotReq) * (100 - parseFloat(L_SizeGroup))) / 100;

            var LsizePer = (parseFloat(OrderQty) * (100 - parseFloat(L_SizeGroup))) / 100;
            var Alreadymade = $("#txtAlreadymade" + Currrow).attr('title');
            var POToBeMade = $("#txtPOToBeMade" + Currrow).attr('title');
            var CurrentPOQty = $("#txtCurrentPOQty" + Currrow).val();
            var ExtraPer = (parseFloat(MOQ) * 100) / parseFloat(OrderQty);

            var WithLsizeOrderQty = parseFloat(OrderQty) + parseFloat(LsizePer);
            WithExtraOrderQty = parseFloat(WithLsizeOrderQty) + ((parseFloat(WithLsizeOrderQty) * ExtraPer) / 100);

            $("#txtGOrderQty" + Currrow).val(CurrTotReq.toFixed(3));
            var toBemade = parseFloat(WithExtraOrderQty) - parseFloat(Alreadymade);
            $("#txtPOToBeMade" + Currrow).val(toBemade.toFixed(3));
            $("#txtPOToBeMade" + Currrow).attr('title', toBemade.toFixed(3));
            $("#TxtGRateQty" + Currrow).val(RateGroup);
        }
    }
}
function DelDateChange(Rowno, DelDateGroup) {


    var GroupReq_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');
    var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');

    var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var GroupWidth = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Width');

    var idDetails = jQuery("#GrdPODetail").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var Currrow = j + 1;


        var Req_No = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Req_No');
        var Fabric = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Fabric');
        var Print = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Print');
        var Colour = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Colour');
        var Quality = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Quality');
        var Process = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Process');
        var UOM = $('#GrdPODetail').jqGrid('getCell', Currrow, 'UOM');
        var Buyer = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Buyer');
        var Style = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Style');
        var Key_number = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Key_number');
        var Width = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Width');

        if (Req_No == GroupReq_No && Fabric == GroupFabric && Print == GroupPrint && Colour == GroupColour && Quality == GroupQuality && Process == GroupProcess
            && UOM == GroupUOM && Buyer == GroupBuyer && Style == GroupStyle && Key_number == GroupKey_number && Width == GroupWidth) {

            $("#TxtRowDeldate" + Currrow).val(DelDateGroup);
        }
    }
}
function ValidateReqWiseData() {
    var Success = true;
    var idDetails = jQuery("#GrdPODetail").getDataIDs();
    if (idDetails.length == 0) {
        alertWithoutNotice('No record to save !');
        Success = false;
        return Success;
    }

    var idDetailsgroup = jQuery("#GrdPODetailGrouped").getDataIDs();
    if (idDetails.length == 0) {
        alertWithoutNotice('No record to save !');
        Success = false;
        return Success;
    }

    var checkCurrQy = 0;
    var CountBlankQty = 0;
    for (var i = 0; i < idDetailsgroup.length; i++) {
        var CurRow = i + 1;
        var GCurrQty = ($("#txtCurrentPOQtyGroup" + CurRow).val().trim() == "" ? "0" : $("#txtCurrentPOQtyGroup" + CurRow).val());
        var GRate = parseFloat($("#TxtGRateQtyGroup" + CurRow).val().trim() == "" ? "0" : $("#TxtGRateQtyGroup" + CurRow).val());
        //  var GDelDate = $("#TxtRowDeldateGroup" + CurRow).val();
        var GL_Size = $("#txtL_SizeGroup" + CurRow).val();


        if (GCurrQty != "" && GCurrQty != '0') {
            CountBlankQty = 1;
            checkCurrQy = 1;
            if (GRate == '' || GRate == '0') {
                alertWithoutNotice('Rate can`t be zero/Blank !');
                Success = false;
                break;
            }

            //if (GDelDate == '') {
            //    alertWithoutNotice('Delivery Date can`t be Blank !');
            //    Success = false;
            //    break;
            //}

            if (GL_Size == '' || GL_Size == '0') {
                alertWithoutNotice('L_size  can`t be zero/Blank !');
                Success = false;
                break;
            }
        }
        else {
            CountBlankQty = 0;
            continue;
            //  alertWithoutNotice('Current Po Qty can`t be Blank !');
            //Success = false;
            //break;
        }

        var GroupReq_No = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Req_No');
        var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Fabric');
        var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Print');
        var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Colour');

        var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Quality');
        var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Process');
        var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'UOM');
        var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Buyer');
        var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Style');
        var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Key_number');
        var GroupWidth = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Width');

        //var GroupIssue_Flag = $('#GrdPODetailGrouped').jqGrid('getCell', CurRow, 'Issue_Flag');
        //if (GroupIssue_Flag == 1) {
        //    Success = false;
        //    return false;
        //}

        var CurrPOQty = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var Currrow = j + 1;
            var Req_No = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Req_No');
            var Fabric = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Fabric');
            var Print = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Print');
            var Colour = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Colour');
            var Quality = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Quality');
            var Process = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Process');
            var UOM = $('#GrdPODetail').jqGrid('getCell', Currrow, 'UOM');
            var Buyer = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Buyer');
            var Style = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Style');
            var Key_number = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Key_number');
            var Width = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Width');

            if (Req_No == GroupReq_No && Fabric == GroupFabric && Print == GroupPrint && Colour == GroupColour && Quality == GroupQuality && Process == GroupProcess
                && UOM == GroupUOM && Buyer == GroupBuyer && Style == GroupStyle && Key_number == GroupKey_number && Width == GroupWidth) {

                CurrPOQty += parseFloat($("#txtCurrentPOQty" + Currrow).val());
            }
        }
        if (CurrPOQty.toFixed(3) - parseFloat(GCurrQty).toFixed(3) != 0) {
            alertWithoutNotice('Qty Not match  please check !');
            Success = false;
            return false;
        }

    }
    //if ($("#BtnSave").val() !== 'Update') {
    //    if (CountBlankQty == 0) {
    //        alertWithoutNotice('Blank Qty Can`t be save !');
    //        Success = false;
    //        return false;
    //    }

    //    if (checkCurrQy == 0) {
    //        alertWithoutNotice('Current PO Qty  not found in any row !');
    //        Success = false;
    //    }
    //}


    return Success;
}
function BindDelAt() {
    $('#DDLDelAt').find('option').remove();
    var Company = $("#HCompany").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDelPremises",
            contentType: "application/json; charset=utf-8",
            data: { Company: JSON.stringify(Company) },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {
                var Count = 1;
                $('#DDLDelAt').append($("<option selected='selected'></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLDelAt').append($("<option></option>").attr("value", this.CompCode).text(this.PREMISES));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function CheckL_Size(Ctrl) {
    if ($(Ctrl).val() < 96) {
        alertWithoutNotice('Size can`t be less than 96 !');
        $(Ctrl).val(96);
    }
    else if ($(Ctrl).val() > 100) {
        alertWithoutNotice('Size can`t be greater than 100 !');
        $(Ctrl).val(100);
    }
}
function RateChange(Rowno, RateGroup, ApproxConfirm) {

    var GroupReq_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');
    var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');

    var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var GroupWidth = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Width');

    $('#GrdPODetailGrouped').jqGrid('setCell', Rowno, 'Approx', ApproxConfirm);


    var idDetails = jQuery("#GrdPODetail").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var Currrow = j + 1;

        var Req_No = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Req_No');
        var Fabric = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Fabric');
        var Print = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Print');
        var Colour = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Colour');
        var Quality = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Quality');
        var Process = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Process');
        var UOM = $('#GrdPODetail').jqGrid('getCell', Currrow, 'UOM');
        var Buyer = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Buyer');
        var Style = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Style');
        var Key_number = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Key_number');
        var Width = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Width');

        if (Req_No == GroupReq_No && Fabric == GroupFabric && Print == GroupPrint && Colour == GroupColour && Quality == GroupQuality && Process == GroupProcess
            && UOM == GroupUOM && Buyer == GroupBuyer && Style == GroupStyle && Key_number == GroupKey_number && Width == GroupWidth) {

            $('#GrdPODetail').jqGrid('setCell', Currrow, 'Approx', ApproxConfirm);
            $("#TxtGRateQty" + Currrow).val(RateGroup);
        }
    }
}
function GetSelectedItemfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    var checkedText = "";
    $.each(items, function (index) {
        checkedItems += this.value.trim() + ",";
        checkedText += this.label.trim() + ",";
    });

    $("#" + Dropdown).attr('title', checkedText);
    return checkedItems;

}
function SelectUnselectAll(Dropdown) {
    var CheckeditemsLen = $("#" + Dropdown).igCombo('selectedItems');
    var itemsLen = $("#" + Dropdown).igCombo('items').length;

    if (CheckeditemsLen == itemsLen) {
        $('#ChkDDlCheckAll').prop('checked', true);
    }
    else {
        $('#ChkDDlCheckAll').prop('checked', false);
    }
}
function OpenPoRemarks(CurrRowId) {

    $("#DvItemWiseRemarks").data('PoIetmWiseCurrRowID', CurrRowId);
    //var PoItemRemarks = $('#GrdPODetail').jqGrid('getCell', CurrRowId, 'Remarks');
    var PoItemRemarks = $('#TxtPoItemRemarks-' + CurrRowId).val();
    $('#TxtItemWiseRemarks').val(PoItemRemarks);


    $("#DvItemWiseRemarks").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 250,
        width: 450,
        title: "Po Item Wise Remarks",
        show: {
            effect: "slide",
            duration: 500
        },
        hide: {
            effect: "fade",
            duration: 500
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    $('#TxtItemWiseRemarks').focus();

}
function BindCommonDDLForIssueAcc(ctrl, Bind, selval) {

    var Accessory = $("#DDLIssueAccessory").find('option:selected').val();
    if (typeof Accessory === 'undefined' || Accessory === null) {
        Accessory = 0;
    }

    var FabricType = $("#DDLFabricType").find('option:selected').text();
    if (typeof FabricType === 'undefined' || FabricType === null) {
        FabricType = 0;
    }
    var Size = $("#DDLIssueSize").find('option:selected').val();

    if (typeof Size === 'undefined' || Size === null) {
        Size = 0;
    }
    var Buyer = 0;
    var Style = 0;

    var POType = $("#HKnits_Flag").val();
    $('#' + ctrl).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCommonDropDownAcc",

            contentType: "application/json; charset=utf-8",
            data: { Bind: JSON.stringify(Bind), Accessory: JSON.stringify(Accessory), FabricType: JSON.stringify(FabricType), Buyer: JSON.stringify(Buyer), style: JSON.stringify(Style), Size: JSON.stringify(Size), POType: JSON.stringify(POType) },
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
function BindIssueAccGrid() {

    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('GridUnload')
    $("#DvPOdetailOIssueDetDetailAcc").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Accessory', 'Type', 'Size', 'Colour', 'Process', 'UOM', 'Qty(%)', 'Order Qty',
            'Shrink', 'Total Qty', '', '', '', '', '', '', 'Issue', '', '', '', '', ''],
        colModel: [
            { name: 'Accessory', index: 'Accessory', align: 'Left', width: 100 },
            { name: 'Type', index: 'Type', align: 'left', width: 60, },
            { name: 'Size', index: 'Size', align: 'left', width: 60, },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'QtyPer', index: 'QtyPer', align: 'right', width: 40 },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 40 },
            { name: 'Shrinkage', index: 'Shrinkage', align: 'right', width: 40 },
            { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 40 },
            { name: 'AccId', index: 'AccId', hidden: true },
            { name: 'SizeId', index: 'SizeId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'TypeId', index: 'TypeId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'UniQueItem', index: 'UniQueItem', hidden: true },
            { name: 'IssueCheck', index: 'IssueCheck', align: 'center', width: 10 },
            { name: 'IssueId', index: 'IssueId', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true, },
            { name: 'IssueQty', index: 'IssueQty', hidden: true, },
            { name: 'UnitConv', index: 'UnitConv', hidden: true, },
            { name: 'OrderQtyWithConv', index: 'OrderQtyWithConv', hidden: true, },

        ],
        height: 250,
        width: 800,
        rowNum: 40000,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
        },
        ondblClickRow: function (ids) {
            ReSelectToUpdateIssueAcc(ids);

        }
    });

}
function BindIssueAccGridAll() {


    $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('GridUnload')
    $("#DvPOdetailOIssueDetDetailAllAcc").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Accessory', 'Type', 'Size', 'Size', 'Process', 'UOM', 'Qty(%)', 'Order Qty',
            'Shrink', 'Total Qty', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'Accessory', index: 'Accessory', align: 'Left', width: 100 },
            { name: 'Type', index: 'Type', align: 'left', width: 60, },
            { name: 'Size', index: 'Size', align: 'left', width: 60, },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 60 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 40, },
            { name: 'QtyPer', index: 'QtyPer', align: 'right', width: 40 },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 40 },
            { name: 'Shrinkage', index: 'Shrinkage', align: 'right', width: 40 },
            { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 40 },
            { name: 'AccId', index: 'FabricId', hidden: true },
            { name: 'SizeId', index: 'FabricId', hidden: true },
            { name: 'UOMId', index: 'UOMId', hidden: true },
            { name: 'TypeId', index: 'PrintId', hidden: true },
            { name: 'ColourId', index: 'ColourId', hidden: true },
            { name: 'UniQueItem', index: 'UniQueItem', hidden: true },
            { name: 'IssueCheck', index: 'IssueCheck', hidden: true },
            { name: 'IssueId', index: 'IssueId', hidden: true },
            { name: 'DelFlag', index: 'DelFlag', hidden: true, },
            { name: 'IssueQty', index: 'IssueQty', hidden: true, },
            { name: 'UnitConv', index: 'UnitConv', hidden: true, },
            { name: 'OrderQtyWithConv', index: 'OrderQtyWithConv', hidden: true, },

        ],
        height: 250,
        width: 725,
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
function BindType(ObjectName, ids, IDVal) {
    var AccessoryId = $("#DDLIssueAccessory").find('option:selected').val();
    BindAccTypeApi(ObjectName, AccessoryId, { dropDownWidth: 250, SelectedValue: IDVal, dropDownHeight: 200, width: 120, height: 25, placeHolder: 'Type ...', searchMode: 'containsignorecase', autoComplete: true });

}
function ChangeRemarks(Rowno) {
    var GroupReq_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');
    var GroupFabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var GroupPrint = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var GroupColour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');

    var GroupQuality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var GroupProcess = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var GroupUOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var GroupStyle = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var GroupKey_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var GroupRemarks = $('#TxtPoItemRemarks-' + Rowno).val();
    var GroupWidth = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Width');

    var idDetails = jQuery("#GrdPODetail").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var Currrow = idDetails[j];

        var Req_No = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Req_No');
        var Fabric = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Fabric');
        var Print = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Print');
        var Colour = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Colour');
        var Quality = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Quality');
        var Process = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Process');
        var UOM = $('#GrdPODetail').jqGrid('getCell', Currrow, 'UOM');
        var Buyer = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Buyer');
        var Style = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Style');
        var Key_number = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Key_number');
        var Width = $('#GrdPODetail').jqGrid('getCell', Currrow, 'Width');

        if (Req_No == GroupReq_No && Fabric == GroupFabric && Print == GroupPrint && Colour == GroupColour && Quality == GroupQuality && Process == GroupProcess
            && UOM == GroupUOM && Buyer == GroupBuyer && Style == GroupStyle && Key_number == GroupKey_number && Width == GroupWidth) {

            if (GroupRemarks != '')
                $('#GrdPODetail').jqGrid('setCell', Currrow, 'Remarks', GroupRemarks);
            else
                $('#GrdPODetail').jqGrid('setCell', Currrow, 'Remarks', ' ');
        }
    }
}
function CalculateTaxtableTotal() {
    var TotTaxtAmt = 0;

    if ($("#HPOType").val() == 'BO' || $("#HPOType").val() == 'St') {
        var idDetails = jQuery("#GrdPODetailGrouped").getDataIDs();

        for (var j = 0; j < idDetails.length; j++) {
            var Currrow = j + 1;
            TotTaxtAmt += parseFloat($("#txtCurrentPOQtyGroup" + Currrow).val());
        }
    }
    else {
        var idDetails = jQuery("#GrdPODetail").getDataIDs();

        for (var j = 0; j < idDetails.length; j++) {
            var Currrow = j + 1;
            TotTaxtAmt += parseFloat($("#txtGOrderQty" + Currrow).val());
        }

    }

    return TotTaxtAmt;
}
function CalculateTax() {
    var TotAmt = $("#TxtTotalAmt").val();

    var DiscoutPer = ($("#TxtDiscountPer").val().trim() == '' ? '0' : $("#TxtDiscountPer").val());
    var GSTPer = $("#DDLCustomDutyPer").find('option:selected').val();
    var CartagefreightTaxable = ($("#TxtCartagerFreightTaxable").val().trim() == '' ? '0' : $("#TxtCartagerFreightTaxable").val());
    var CartagefreightNonTaxable = ($("#TxtCartagerFreight").val().trim() == '' ? '0' : $("#TxtCartagerFreight").val());
    var TCSPer = parseFloat($("#TxtTCSPer").val().trim() == '' ? '0' : $("#TxtTCSPer").val());

    var Discount = 0;
    var CustomDuty = 0;
    var Excise = 0;
    var STax = 0;

    var Discount = (parseFloat(TotAmt) * parseFloat(DiscoutPer) / 100);
    var AfterDisc = parseFloat(TotAmt) - Discount;
    var GSTOnDiscount = parseFloat(AfterDisc) + ((parseFloat(AfterDisc) * parseFloat(GSTPer)) / 100);
    var taxableVal = parseFloat(CartagefreightTaxable) + (parseFloat(CartagefreightTaxable) * parseFloat(GSTPer) / 100);

    var AfterTaxable = parseFloat(GSTOnDiscount) + parseFloat(taxableVal) + parseFloat(CartagefreightNonTaxable);
    $("#TxtTotal").val(AfterTaxable.toFixed(2));
    var TCSValue = ((AfterTaxable * TCSPer) / 100).toFixed(2);

    $("#TxtTCSValue").val(TCSValue);
    var GrandTotal = AfterTaxable + parseFloat(TCSValue);
    $("#TxtGrandTotal").val(GrandTotal.toFixed(2));

}
function BindTaxtcriteria(Ctrl, Fields) {
    var PO_date = $("#DTPODate").val();

    $(Ctrl).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindTaxtField",
            contentType: "application/json; charset=utf-8",
            data: { PODate: JSON.stringify(PO_date), Fields: JSON.stringify(Fields) },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {
                var Count = 1;
                $(Ctrl).append($("<option selected='selected'></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $(Ctrl).append($("<option></option>").attr("value", this.DataId).text(this.Datavalue));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function openstock(RowId) {
    $('#LblTotalAllocated').text(0);
    $('#LblBaltoBeAllocateQty').text(0);

    var Fabric = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Fabric');
    var Quality = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Quality');
    var Process = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Process');
    var Style = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Style');
    var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Key_number');
    var UOM = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOM');
    var POId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'POId');
    var FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'FabricId');
    var QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'QualityId');
    var Print = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Print');
    var PrintId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'PrintId');
    var Colour = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'Colour');
    var ColourId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'ColourId');
    var UOMId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'UOMId');
    var BuyerId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'BuyerId');
    var StyleId = $('#GrdPODetailGrouped').jqGrid('getCell', RowId, 'StyleId');

    //var Fabric = $('#GrdPODetail').jqGrid('getCell', RowId, 'Fabric');
    //var Quality = $('#GrdPODetail').jqGrid('getCell', RowId, 'Quality');
    //var Process = $('#GrdPODetail').jqGrid('getCell', RowId, 'Process');
    //var Style = $('#GrdPODetail').jqGrid('getCell', RowId, 'Style');
    //var Key_number = $('#GrdPODetail').jqGrid('getCell', RowId, 'Key_number');
    //var UOM = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOM');
    //var POId = $('#GrdPODetail').jqGrid('getCell', RowId, 'POId');
    //var FabricId = $('#GrdPODetail').jqGrid('getCell', RowId, 'FabricId');
    //var QualityId = $('#GrdPODetail').jqGrid('getCell', RowId, 'QualityId');
    //var Print = $('#GrdPODetail').jqGrid('getCell', RowId, 'Print');
    //var PrintId = $('#GrdPODetail').jqGrid('getCell', RowId, 'PrintId');
    //var Colour = $('#GrdPODetail').jqGrid('getCell', RowId, 'Colour');
    //var ColourId = $('#GrdPODetail').jqGrid('getCell', RowId, 'ColourId');
    //var UOMId = $('#GrdPODetail').jqGrid('getCell', RowId, 'UOMId');
    //var BuyerId = $('#GrdPODetail').jqGrid('getCell', RowId, 'BuyerId');
    //var StyleId = $('#GrdPODetail').jqGrid('getCell', RowId, 'StyleId');


    var UniQueItem = Fabric + Print + Quality + Process + Style + Key_number + UOM;

    $("#DvStockAllocation").data('CurrStockRow', RowId);
    $("#DvStockAllocation").data('UniQueItem', UniQueItem);

    $("#DvStockAllocation").data('FabricId', FabricId);
    $("#DvStockAllocation").data('PrintId', PrintId);
    $("#DvStockAllocation").data('ColourId', ColourId);
    $("#DvStockAllocation").data('QualityId', QualityId);
    $("#DvStockAllocation").data('UOMId', UOMId);
    $("#DvStockAllocation").data('BuyerId', BuyerId);
    $("#DvStockAllocation").data('StyleId', StyleId);
    $("#DvStockAllocation").data('Process', Process);


    var ItemName = Fabric + ' ' + Print + ' ' + Quality + ' ' + Process + ' ' + UOM;
    var CurrQty = $('#txtCurrentPOQtyGroup' + RowId).val();

    $('#LblStockItem').text(ItemName);
    $('#LblAllocatedQty').text(CurrQty);

    // BindStockGridAll(FabricId, PrintId, ColourId, QualityId, UOMId, Process, BuyerId, StyleId);
    BindStockGrid(FabricId, PrintId, ColourId, QualityId, UOMId, Process, BuyerId, StyleId);

    $("#DvStockAllocation").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 400,
        width: 1100,
        title: "Allocate Qty",
        beforeClose: function () {
            var AllocableQty = parseFloat($('#LblAllocatedQty').text());

            var idDetails = jQuery("#GrdStock").getDataIDs();
            var Countarr = 0;
            var TotalBreakQty = 0;
            var RecFound = 0;

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var BreakupQty = ($('#TxtAllocateQty-' + CurrRow).val() == "" ? "0" : $('#TxtAllocateQty-' + CurrRow).val());

                if (BreakupQty != "0")
                    TotalBreakQty += parseFloat(BreakupQty);
            }
            if (TotalBreakQty > 0) {
                if (AllocableQty.toFixed(3) != TotalBreakQty.toFixed(3)) {
                    alert('Qty Not match ! Please check Breakup Qty..');
                    return false;
                }

            }
        },

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function BindStockGrid(Fabric, Print, Colour, Quality, UOM, Process, Buyer, Style) {

    var Compcode = $("#HCompcode").val();
    var Party = $("#DDLParty").jqxComboBox('val');

    $('#GrdStock').jqGrid('GridUnload');
    $("#GrdStock").jqGrid({
        url: URL + "/GetStockData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: Compcode, Fabric: Fabric, Print: Print, Colour: Colour, Quality: Quality, UOM: UOM, Process: Process, Buyer: Buyer, Style: Style, Party: Party
        },
        colNames: ['', 'Challan#', 'Challan Dt', 'Buyer', 'Style#', 'Key#', 'Fabric'
            , 'Print', 'Colour', 'Quality', 'Process', 'UOM', 'Bal. Qty', 'Cal.Qty.', 'Allocate', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'ChkSelectStock', index: 'ChkSelectStock', align: 'center', width: 20, formatter: ChkSelectStock },
            { name: 'Challanno', index: 'Challanno', align: 'Left', width: 100 },
            { name: 'ChallanDt', index: 'ChallanDt', align: 'left', width: 70 },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 80 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 80 },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 50 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 120 },
            { name: 'Print', index: 'Print', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 60 },
            { name: 'Process', index: 'Process', align: 'left', width: 50 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 25 },
            { name: 'Qty', index: 'Qty', align: 'right', width: 50 },
            { name: 'QtyBal', index: 'QtyBal', jsonmap: 'Qty', align: 'right', width: 50, search: false },
            { name: 'QQty', index: 'QQty', align: 'center', width: 50, formatter: TxtAllocateQty },
            { name: 'UniQueItem', index: 'UniQueItem', align: 'left', hidden: true },
            { name: 'IssueCompcode', index: 'IssueCompcode', align: 'left', hidden: true },
            { name: 'Buyer_ID', index: 'Buyer_ID', align: 'left', hidden: true },
            { name: 'Style_ID', index: 'Style_ID', align: 'left', hidden: true },
            { name: 'Fabric_ID', index: 'Fabric_ID', align: 'left', hidden: true },
            { name: 'print_ID', index: 'print_ID', align: 'left', hidden: true },
            { name: 'Colour_ID', index: 'Colour_ID', align: 'left', hidden: true },
            { name: 'Quality_ID', index: 'Quality_ID', align: 'left', hidden: true },
            { name: 'Uom_ID', index: 'Uom_ID', align: 'left', hidden: true },
            { name: 'IssueId', index: 'IssueId', align: 'left', hidden: true },


        ],

        height: 280,
        width: 1050,
        rowNum: 20000,
        rowList: [20000, 40000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        shrinkToFit: false,
        forceFit: true,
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


function ChkSelectStock(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ChkselectStock' + options.rowId + '" >';
}
function TxtAllocateQty(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtAllocateQty-' + options.rowId + '" value="' + rowObject.QQty + '" onkeyup="CheckStockBalQty(' + options.rowId + ');" style="text-align:right;width:95%"  onclick="this.select();" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
}
function TransferStockIntoBuffer() {
    var GridMaindata = GetStockData();
    var Mattype = $("#HMatType").val();


    $.ajax({
        type: 'POST',
        url: URL + "/SaveStockBuffer",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) + ",MatType:" + JSON.stringify(Mattype) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alertWithoutNotice('Record saved successfully !');
            }
            else {
                alertWithoutNotice('Something going wrong  !');
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });

}
function GetStockData() {
    var Compcode = $("#HCompcode").val();
    var Po_No = $("#TxtPONo").val();

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdStock").getDataIDs();
    var Countarr = 0;
    var TotalBreakUpQty = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var BreakupQty = ($('#TxtAllocateQty-' + CurrRow).val() == "" ? "0" : $('#TxtAllocateQty-' + CurrRow).val());

        var check = $("#ChkselectStock" + CurrRow).prop('checked') == true;
        if (check == true && BreakupQty != "0") {

            TotalBreakUpQty += parseFloat(BreakupQty);

            var FabricId = $("#DvStockAllocation").data('FabricId');
            var PrintId = $("#DvStockAllocation").data('PrintId');
            var ColourId = $("#DvStockAllocation").data('ColourId');
            var QualityId = $("#DvStockAllocation").data('QualityId');

            var UOMId = $("#DvStockAllocation").data('UOMId');
            var BuyerId = $("#DvStockAllocation").data('BuyerId');
            var StyleId = $("#DvStockAllocation").data('StyleId');
            var Process = $("#DvStockAllocation").data('Process');


            GridJdata[Countarr] = {
                "Challanno": $('#GrdStock').jqGrid('getCell', idDetails[j], 'Challanno')
                , "IssueCompcode": $('#GrdStock').jqGrid('getCell', idDetails[j], 'IssueCompcode')
                , "IssueId": $('#GrdStock').jqGrid('getCell', idDetails[j], 'IssueId')
                , "Po_No": Po_No
                , "PO_Compcode": Compcode
                , "PO_Qty": $('#LblAllocatedQty').text()
                , "Fabric_ID": FabricId// $('#GrdStock').jqGrid('getCell', idDetails[j], 'Fabric_ID')
                , "print_ID": PrintId //$('#GrdStock').jqGrid('getCell', idDetails[j], 'print_ID')
                , "Colour_ID": ColourId //$('#GrdStock').jqGrid('getCell', idDetails[j], 'Colour_ID')
                , "Quality_ID": QualityId // $('#GrdStock').jqGrid('getCell', idDetails[j], 'Quality_ID')
                , "Uom_ID": UOMId //$('#GrdStock').jqGrid('getCell', idDetails[j], 'Uom_ID')
                , "Buyer_ID": BuyerId //$('#GrdStock').jqGrid('getCell', idDetails[j], 'Buyer_ID')
                , "Style_ID": StyleId //$('#GrdStock').jqGrid('getCell', idDetails[j], 'Style_ID')
                , "Process": Process// $('#GrdStock').jqGrid('getCell', idDetails[j], 'Process')
                , "Issue_Qty": BreakupQty

            }

            Countarr += 1;
        }


    }

    var CurrStockRow = $("#DvStockAllocation").data('CurrStockRow');

    $('#HAllocatedStock' + CurrStockRow).val(TotalBreakUpQty);

    return GridJdata;

}
function ValidateStockQty() {

    var idDetails = jQuery("#GrdStock").getDataIDs();
    var Countarr = 0;
    var TotalBreakQty = 0;
    var RecFound = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var BreakupQty = ($('#TxtAllocateQty-' + CurrRow).val() == "" ? "0" : $('#TxtAllocateQty-' + CurrRow).val());
        var check = $("#ChkselectStock" + CurrRow).prop('checked') == true;

        if (check == true) {
            RecFound = 1;

            if (BreakupQty != "0")
                TotalBreakQty += parseFloat(BreakupQty);
        }
    }


    var POQty = parseFloat($('#LblAllocatedQty').text());


    TotalBreakQty = TotalBreakQty.toFixed(3);
    POQty = POQty.toFixed(3);

    if (RecFound == 0) {
        alert('Please select at least one record from list !');
        return false;
    }

    if (TotalBreakQty == 0) {
        alert('Breakup Qty can`t be Zero (0). !');
        return false;
    }
    if (TotalBreakQty > POQty) {
        alert('Breakup Qty can`t be greater than PO Qty. !');
        return false;
    }

}
function CheckStockBalQty(CurrRow) {
    var Qty = parseFloat($('#GrdStock').jqGrid('getCell', CurrRow, 'Qty'));
    var BreakupQty = parseFloat($('#TxtAllocateQty-' + CurrRow).val() == "" ? "0" : $('#TxtAllocateQty-' + CurrRow).val());
    var POQty = parseFloat($('#LblAllocatedQty').text());

    if (Qty < BreakupQty) {
        alert('Can`t enter more than Bal. Qty.')
        $('#TxtAllocateQty-' + CurrRow).val(Qty);
        BreakupQty = Qty;
    }

    var BalQty = Qty - BreakupQty;

    $('#GrdStock').jqGrid('setCell', CurrRow, 'QtyBal', BalQty.toFixed(3));

    if (BreakupQty > 0)
        $('#ChkselectStock' + CurrRow).prop('checked', true);
    else
        $('#ChkselectStock' + CurrRow).prop('checked', false);

    var idDetails = jQuery("#GrdStock").getDataIDs();
    var TotalBreakUpQty = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var BreakupQty = ($('#TxtAllocateQty-' + CurrRow).val() == "" ? "0" : $('#TxtAllocateQty-' + CurrRow).val());
        TotalBreakUpQty += parseFloat(BreakupQty);
    }

    var BalToBeAllocate = POQty - TotalBreakUpQty;

    $('#LblTotalAllocated').text(TotalBreakUpQty.toFixed(3));
    $('#LblBaltoBeAllocateQty').text(BalToBeAllocate.toFixed(3));

    if (BalToBeAllocate < 0) {
        $('#LblBaltoBeAllocateQty').css("color", 'red');
    }
    else {
        $('#LblBaltoBeAllocateQty').css("color", 'black');
    }


}
function IsValidDate(myDate) {
    return filterDate.test(myDate);
}
function DateValidate(myDate) {
    // var txtTest = document.getElementById('txtTest');

    var isValid = IsValidDate(myDate);
    if (isValid) {
        alert('Correct format');
    }
    else {
        alert('Incorrect format');
    }
    return isValid
}
function OpenHelpDialog() {
    $('#ChkStyleWise').prop('checked', false);

    $("#DlgHelpRequired").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 480,
        width: 660,
        title: "Items list"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    BindHelpGrid();

}
function BindHelpGrid() {
    var Compcode = $("#HCompcode").val();
    var CurrRowId = $("#DVIssueRecord").data('RowId');
    var POType = $("#HPOType").val();
    if (POType == "Ge") {
        ItemId = $('#GrdPODetail').jqGrid('getCell', CurrRowId, 'FabricId');
        Style = $('#GrdPODetail').jqGrid('getCell', CurrRowId, 'StyleId');
    }
    else {
        ItemId = $('#GrdPODetailGrouped').jqGrid('getCell', CurrRowId, 'FabricId');
        Style = $('#GrdPODetailGrouped').jqGrid('getCell', CurrRowId, 'StyleId');
    }


    var MatType = '';
    var HeadItem = "";
    var HeadPrintType = "";
    var HeadQualitySize = "";
    var WidthHead = false;

    if ($('#LIFabricIssue').hasClass("active")) {
        MatType = 'F';
        HeadItem = "Fabric";
        HeadPrintType = "Print";
        HeadQualitySize = "Quality";
        WidthHead = false;
    }
    else {
        MatType = 'A';
        HeadItem = "Accessory";
        HeadPrintType = "Type";
        HeadQualitySize = "Size";
        WidthHead = true;

    }

    var StyleFlag = ($('#ChkStyleWise').prop('checked') == true ? 1 : 0);

    $('#GrdHelp').jqGrid('GridUnload');
    $("#GrdHelp").jqGrid({
        url: URL + "/BindHelpGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Compcode: Compcode, ItemId: ItemId, Style: Style, StyleFlag: StyleFlag, MatType: MatType },
        colNames: ['' + HeadItem + '', '' + HeadPrintType + '', 'Colour', '' + HeadQualitySize + '', 'Width', 'Process', 'UOM', '', '', '', '', ''],

        colModel: [
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 150 },
            { name: 'Print', index: 'Print', align: 'Left', width: 120 },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 130 },
            { name: 'Quality', index: 'Quality', align: 'Left', width: 80 },
            { name: 'Width', index: 'Width', align: 'right', width: 40, hidden: WidthHead },

            { name: 'Process', index: 'Process', align: 'Left', width: 70 },
            { name: 'units', index: 'units', align: 'Left', width: 50 },
            { name: 'FabricId', index: 'FabricId', align: 'Left', hidden: true },
            { name: 'PrintId', index: 'PrintId', align: 'Left', hidden: true },
            { name: 'ColourId', index: 'ColourId', align: 'Left', hidden: true },
            { name: 'QualityId', index: 'QualityId', align: 'Left', hidden: true },
            { name: 'UOMId', index: 'UOMId', align: 'Left', hidden: true },

        ],
        height: 300,
        width: 625,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

        },
        ondblClickRow: function (ids) {
            $("#DlgHelpRequired").dialog('close');

            var ItemId = $('#GrdHelp').jqGrid('getCell', ids, 'FabricId');
            var PrintId = $('#GrdHelp').jqGrid('getCell', ids, 'PrintId');
            var ColourId = $('#GrdHelp').jqGrid('getCell', ids, 'ColourId');
            var QualityId = $('#GrdHelp').jqGrid('getCell', ids, 'QualityId');
            var Process = $('#GrdHelp').jqGrid('getCell', ids, 'Process');
            var UOMId = $('#GrdHelp').jqGrid('getCell', ids, 'UOMId');
            var Width = $('#GrdHelp').jqGrid('getCell', ids, 'Width');

            if (MatType == "F") {
                $('#DDLIssueFabric').val(ItemId).find('option:selected');
                $('#DDLIssueUOM').val(UOMId).find('option:selected');
                $("#DDLIssueColour").jqxComboBox('val', ColourId);
                $("#DDLIssuePrint").jqxComboBox('val', PrintId);
                $("#DDLIssueWidth input").val(Width);
                $("#DDLIssueProcess option").each(function () {
                    if ($(this).text() == Process) {
                        $(this).attr('selected', 'selected');
                    }
                });
                setTimeout(function () {
                    BindCommonDDLForIssue("DDLIssueQuality", 2, 0, QualityId);
                }, 0);
            }
            else {

                $('#DDLIssueAccessory').val(ItemId).find('option:selected');
                $('#DDLIssueUOMAcc').val(UOMId).find('option:selected');
                $("#DDLIssueColourAcc").jqxComboBox('val', ColourId);
                BindType('DDLIssueType', 0, PrintId);

                $("#DDLIssueProcessAcc option").each(function () {
                    if ($(this).text() == Process) {
                        $(this).attr('selected', 'selected');
                    }
                });

                setTimeout(function () {
                    BindCommonDDLForIssueAcc("DDLIssueSize", 2, QualityId);
                }, 0);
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
                $('#DvVendorAddress').html(sou[0].Datavalue);
                OpenAddress();

                // $("#DDLParty").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 400, displayMember: "Party", valueMember: "id", width: 400, height: 25, placeHolder: 'Vendor ...', searchMode: 'containsignorecase', autoComplete: true });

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
    //  var StyleIds = $("#DvPrintStyle").jqxComboBox('val');
    var StyleIds = GetMultipleValue('DvPrintStyle');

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
function PrintStyleWisePrinting(Preview) {


    var Compcode = $("#HCompcode").val();
    var BuyerId = $("#DvPrintBuyer").jqxComboBox('val');
    var StyleIds = $("#DvPrintStyle").jqxComboBox('val');
    // var Key_Number =$("#DvPrintKey_Number").jqxComboBox('val');
    var Key_Number = GetMultipleValue('DvPrintKey_Number');
    var MatType = $("#HMatType").val();



    $.ajax(
        {
            type: "GET",
            url: URL + "/GetAllTypePO",
            contentType: "application/json; charset=utf-8",
            data: {
                Buyer: JSON.stringify(BuyerId), Style: JSON.stringify(StyleIds), Key_Number: JSON.stringify(Key_Number)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {

                    if (this.DataId == '' && this.DataValue == '') {
                        alert('PO. No.(S) not exists !');
                        return;
                    }

                    if (this.DataId != '') {
                        alert('PO Nos ( ' + this.DataId + ' )  Locked ! Please check !');
                    }

                    if (this.DataValue != '') {
                        PrintPOReport(this.DataValue, Preview);
                    }

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function PrintPrinting(Preview) {


    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var FPONo = $("#TxtPrintPONo").val();
    var SPONo = $("#TxtTOPrintPONo").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/GetAllFromToTypePO",
            contentType: "application/json; charset=utf-8",
            data: {
                FPONo: JSON.stringify(FPONo), SPONo: JSON.stringify(SPONo)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {

                    if (this.DataValue == '' && this.DataId == '') {
                        alert('PO. No.(S) not exists !');
                        return;
                    }

                    if (this.DataId != '') {
                        CheckPOLock(FPONo, SPONo, 0);
                    }
                    if (Preview == 1) {
                        PrintPOReport(this.DataId + ',' + this.DataValue, Preview);
                    }
                    else if (this.DataValue != '') {
                        PrintPOReport(this.DataValue, Preview);
                    }


                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function PrintVendorWise(Preview) {

    var Printvendor = $("#DvPrintvendor").jqxComboBox('val');
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetAllTypeVendorWisePO",
            contentType: "application/json; charset=utf-8",
            data: {
                Printvendor: JSON.stringify(Printvendor), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate)
                , MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    var LockedPO = this.DataId.trim();
                    var UnlockPO = this.DataValue.trim();

                    if (LockedPO == '' && UnlockPO == '') {
                        alert('PO. No.(S) not exists !');
                        return;
                    }

                    if (LockedPO != '') {
                        alert('PO Nos ( ' + LockedPO + ' )  Locked ! Please check !');
                    }
                    if (UnlockPO != '') {
                        PrintPOReport(UnlockPO, Preview);
                    }

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function CheckPOLock(PONo, ToPONo, Type) {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var AllPrintType = "";
    $("input:checkbox[class=Chkprint]:checked").each(function () {
        AllPrintType += $(this).val() + ',';
    });
    AllPrintType = AllPrintType.slice(0, -1);

    var result = true;

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckReqLock",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode), PONo: JSON.stringify(PONo), ToPONo: JSON.stringify(ToPONo), MatType: JSON.stringify(MatType), AllPrintType: JSON.stringify(AllPrintType) },
            dataType: "json",
            async: false,
            success: function (response) {

                if (response.d != '') {
                    result = false;
                    if (Type == 0) {
                        $('#LblMsg').html('');
                        $('#LblMsg').append(response.d);

                        //alert(response.d);
                        //return;
                    }

                }
                else
                    result = true;

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    if (Type == 0 && result == false) {

        $("#DVConfirm").dialog({
            title: "Warning !",
            width: 'auto',
            maxWidth: 600,
            height: 'auto',
            resizable: false,
            modal: true,
            autoOpen: true,
            create: function (event, ui) {
                // Set maxWidth
                $(this).css("maxWidth", "550px");
                $(this).css("maxheight", "300px");
            },
            buttons: {
                "Ok": function () {
                    $(this).dialog("close");
                },
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    }


    return result;

}
function BindIssueWidth(Fabric, Quality) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindIssueWidth",
            contentType: "application/json; charset=utf-8",
            data: { Fabric: JSON.stringify(Fabric), Quality: JSON.stringify(Quality) },
            dataType: "json",
            async: true,
            success: function (response) {
                var sou = response.d;
                $('#DDLIssueWidth').jqxComboBox({ selectedIndex: -1, source: sou, dropDownHeight: 300, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataValue", width: 118, height: 25, placeHolder: 'Width ...', searchMode: 'containsignorecase', autoComplete: true });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function CheckedAllItems(Ctrl, CtrlDDL) {

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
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
function OpenAddress() {
    $("#DlgVendorAddress").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['right', 'center'],
        height: 250,
        width: 400,
        title: "Party Address "
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("display", "none").css("padding-left", "15px").css("font-family", "Calibri");

}
function GetTotalQty() {

    var POType = $("#HPOType").val();
    var idDetails = "";
    var CurrQty = 0;
    if (POType != "Ge") {

        idDetails = jQuery("#GrdPODetailGrouped").getDataIDs();

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];
            CurrQty += parseFloat($('#txtCurrentPOQtyGroup' + CurrRow).val().trim() == '' ? '0' : $('#txtCurrentPOQtyGroup' + CurrRow).val());
        }

    }
    else {

        idDetails = jQuery("#GrdPODetail").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];
            CurrQty += parseFloat($('#txtGOrderQty' + CurrRow).val().trim() == '' ? '0' : $('#txtGOrderQty' + CurrRow).val());
        }
    }

    $('#LblTotalCurrQty').text(CurrQty);

}
function ValidateStockQtySaving() {

    var idDetails = jQuery("#GrdPODetailGrouped").getDataIDs();
    var Countarr = 0;
    var TotalBreakQty = 0;
    var RecFound = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var AllocatedStock = parseFloat($('#HAllocatedStock' + CurrRow).val().trim() == '' ? '0' : $('#HAllocatedStock' + CurrRow).val());
        var CurrentPOQtyGroup = parseFloat($('#txtCurrentPOQtyGroup' + CurrRow).val().trim() == '' ? '0' : $('#txtCurrentPOQtyGroup' + CurrRow).val());

        if (CurrentPOQtyGroup > 0) {
            if (AllocatedStock == 0) {
                alert('Stock allocation not Found Please allocate Stock ..');
                openstock(CurrRow);
                return false;
            }
        }

    }


}
function CheckPOExists(Type, POno) {

    //var POno = $("#TxtPONo").val();
    var Compcode = $("#HCompcode").val();
    var PODate = $("#DTPODate").val();
    var POType = $("#LblPONo").text();

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/CheckPOExists",
        dataType: 'json',
        async: false,
        data: "{POno:" + JSON.stringify(POno) +
            ",Compcode:" + JSON.stringify(Compcode) +
            ",PO_Date:" + JSON.stringify(PODate) +
            ",POType:" + JSON.stringify(POType) +
            ",Type:" + JSON.stringify(Type) +
            "}",

        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var Retval = response.d;
            if (Retval == '0') {
                Success = false;
            }
            else {
                Success = true;
            }

        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here
        }

    });
    //done after here
    return Success;

}
function ResetWindow() {
    var PrintRights = $('#HPrintRights').val();
    var SaveRights = $('#HSaveRights').val();
    $('#BtnSave').val('Save');

    if (SaveRights == 1) {
        $('#BtnSave').show();
    }
    else {
        $('#BtnSave').hide();
    }
    if (PrintRights == 1) {
        $('#BtnPrint').show();
    }
    else {
        $('#BtnPrint').hide();
    }

    $("#BtnExecute").show();

    $('#GrdPODetail').jqGrid('clearGridData');
    $('#GrdPODetailGrouped').jqGrid('clearGridData');
    $('#DvPOdetailOIssueDetDetail').jqGrid('clearGridData');
    $('#DvPOdetailOIssueDetDetailAll').jqGrid('clearGridData');
    $('#DvPOdetailOIssueDetDetailAcc').jqGrid('clearGridData');
    $('#DvPOdetailOIssueDetDetailAllAcc').jqGrid('clearGridData');

    $("#DDLParty").jqxComboBox('clearSelection');
    // $("#DVReqNO").jqxComboBox('clearSelection');
    $("#DVReqNO").igCombo("deselectAll");

    $('#TxtPORemarks').val('');
    $('#DDLPOCordinator').val(0).find('option:selected');
    $('#DDLPOConcernPerson').val(0).find('option:selected');

    $('#DDLDelAt').val(0).find('option:selected');
    $('#TxtTotalAmt').val(0);
    $('#TxtDiscountPer').val(0);
    $('#DDLCustomDutyPer').val(0).find('option:selected');
    $('#dllPaymentTerms').val('').find('option:selected');
    $('#TxtCartagerFreightTaxable').val(0);
    $('#TxtCartagerFreight').val(0);
    $('#DDLFType').val(0).find('option:selected');
    $('#TxtGrandTotal').val(0);
    $('#TxtPINo').val('');
    $('#TxtPIDate').val('');
    $('#LblTotalCurrQty').text('0');
    GeneratePONo();

    $('#DTDelDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#DTDelEndDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#DTPODate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#ChkPONO').prop('checked', false);
    $('#ChkPONO').trigger('change');

    $("#ChkPONO").prop('disabled', false);
    $("#DDLFabricType").prop('disabled', false);
    $("#DDLPurchaseType").prop('disabled', false);
    $("#DDLPurchaseStatus").prop('disabled', false);
    $('#DDLDelAt').prop('disabled', false);

    $('#LblMode').text('Add Mode');
    BindParty();
    BindReqNoNO('');
    $("#cb1").prop('checked', true);
    $("#GridFilter").slideDown();

    $("#cb1").prop('checked', false);
    $("#GridArea").slideUp();

}
function CheckJobWork(ReqNos, Type) {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();

    var result = true;

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckJobWork",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode), ReqNos: JSON.stringify(ReqNos), MatType: JSON.stringify(MatType) },
            dataType: "json",
            async: false,
            success: function (response) {
                var AllJobworkReq = response.d;
                if (AllJobworkReq != '') {
                    result = false;
                    if (Type == 0) {
                        alert('Can`t  make Job Work PO in Import ..');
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
function AutoUpDateIssueOld(Rowno) {

    var Fabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var Print = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var Colour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');
    var Quality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var Process = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var UOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var Style = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var CurrentPOQty = parseFloat($('#txtCurrentPOQtyGroup' + Rowno).val().trim() == '' ? '0' : $('#txtCurrentPOQtyGroup' + Rowno).val());

    var MainUniQueItem = Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM;

    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var GetUniqueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'UniQueItem');
        var UnitConv = parseFloat(($('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'UnitConv') == '' ? '1' : $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'UnitConv')));
        var Shrinkage = parseFloat(($('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'Shrinkage') == '' ? '1' : $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'Shrinkage')));

        if (GetUniqueItem == MainUniQueItem) {

            $('#DvPOdetailOIssueDetDetailAll').jqGrid('setCell', CurrRow, 'QtyPer', 100);
            var OrderQty = parseFloat((CurrentPOQty * 100) / 100);
            var TotalQty = OrderQty * UnitConv;
            var TotalQtyWithShrink = TotalQty + (TotalQty * Shrinkage) / 100;

            $('#DvPOdetailOIssueDetDetailAll').jqGrid('setCell', CurrRow, 'OrderQty', OrderQty);
            $('#DvPOdetailOIssueDetDetailAll').jqGrid('setCell', CurrRow, 'TotalQty', TotalQtyWithShrink);
        }
    }
}
function AutoUpDateIssue(Rowno) {

    var Req_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');
    var Fabric = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Fabric');
    var Print = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Print');
    var Colour = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Colour');
    var Quality = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Quality');
    var Process = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var UOM = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOM');
    var GroupBuyer = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Buyer');
    var Style = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Style');
    var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var Width = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Width');

    var CurrentPOQty = parseFloat($('#txtCurrentPOQtyGroup' + Rowno).val().trim() == '' ? '0' : $('#txtCurrentPOQtyGroup' + Rowno).val());

    var MainUniQueItem = Req_No + Fabric + Print + Colour + Quality + Process + Style + Key_number + UOM + Width;

    var idDetails = jQuery("#DvPOdetailOIssueDetDetailAll").getDataIDs();
    var TotalPer = 100;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var GetUniqueItem = $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'UniQueItem');
        var QtyPer = parseFloat(($('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'QtyPer') == '' ? '0' : $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'QtyPer')));
        var UnitConv = parseFloat(($('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'UnitConv') == '' ? '1' : $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'UnitConv')));
        var Shrinkage = parseFloat(($('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'Shrinkage') == '' ? '1' : $('#DvPOdetailOIssueDetDetailAll').jqGrid('getCell', CurrRow, 'Shrinkage')));

        if (GetUniqueItem == MainUniQueItem) {

            var OrderQty = parseFloat((CurrentPOQty * QtyPer) / 100);


            //$('#DvPOdetailOIssueDetDetailAll').jqGrid('setCell', CurrRow, 'QtyPer', 100);
            //var OrderQty = parseFloat((CurrentPOQty * 100) / 100);
            var TotalQty = OrderQty * UnitConv;
            var TotalQtyWithShrink = TotalQty + (TotalQty * Shrinkage) / 100;

            $('#DvPOdetailOIssueDetDetailAll').jqGrid('setCell', CurrRow, 'OrderQty', OrderQty);
            $('#DvPOdetailOIssueDetDetailAll').jqGrid('setCell', CurrRow, 'TotalQty', TotalQtyWithShrink);
        }
    }
}
function CountAlreadyMAdePO(ReqNos, Type) {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Party = $("#DDLParty").jqxComboBox('val');
    var result = true;

    $.ajax(
        {
            type: "GET",
            url: URL + "/AlreadYMadeAgainstTheseReqs",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(Compcode), ReqNos: JSON.stringify(ReqNos)
                , MatType: JSON.stringify(MatType), Party: JSON.stringify(Party)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var CountPOAlready = response.d;
                if (CountPOAlready > 0) {
                    result = false;
                    $('#HWithFab').val(1);

                }
                else {
                    $('#HWithFab').val(0);
                    result = true;
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


    return result;

}
function CheckWidthDiff(ReqNos, Type) {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();

    var result = true;

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckWidthDifferent",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode), ReqNos: JSON.stringify(ReqNos), MatType: JSON.stringify(MatType) },
            dataType: "json",
            async: false,
            success: function (response) {
                var AllReq = response.d;
                if (AllReq != '') {
                    result = false;
                    alert('Some Problem in Width & Cuttable Width. in req# ( ' + AllReq + ' )');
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
function BindMOQSplitGrid(Rowno) {

    var CurrRowId = $("#DlgMOQpopup").data('CurrRowId');

    var FabricId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'FabricId');
    var PrintId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'PrintId');
    var ColourId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'ColourId');
    var QualityId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'QualityId');
    var UOMId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'UOMId');
    var Width = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Width');
    var BuyerId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'BuyerId');
    var StyleId = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'StyleId');
    var Key_number = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Key_number');
    var Process = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Process');
    var Req_No = $('#GrdPODetailGrouped').jqGrid('getCell', Rowno, 'Req_No');

    var PONo = $("#TxtPONo").val();
    var ActualMOQQty = $("#txtCurrentMOQGroup" + Rowno).val();

    $('#LblMOQQty').text(ActualMOQQty);

    $('#GrdBindMOQSplit').jqGrid('GridUnload');
    $("#GrdBindMOQSplit").jqGrid({
        url: URL + "/GetMOQSplitData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            FabricId: FabricId, PrintId: PrintId, ColourId: ColourId, QualityId: QualityId
            , UOMId: UOMId, Width: Width, BuyerId: BuyerId, StyleId: StyleId, Key_number: Key_number, Process: Process, PONo: PONo, Req_No: Req_No
        },
        colNames: ['StyleNO', 'Key Number', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'MOQ', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'StyleNO', index: 'StyleNO', align: 'Left', width: 60 },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 50 },
            { name: 'FABRIC', index: 'FABRIC', align: 'left', width: 80 },
            { name: 'Print', index: 'Print', align: 'left', width: 70 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 70 },
            { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 60 },
            { name: 'Process', index: 'Process', align: 'left', width: 40 },
            { name: 'MOQ', index: 'MOQ', align: 'left', width: 20, formatter: txt_MOQSplitQty },
            { name: 'StyleId', index: 'StyleId', align: 'left', width: 40, hidden: true },
            { name: 'FabricId', index: 'FabricId', align: 'left', width: 40, hidden: true },
            { name: 'PrintId', index: 'PrintId', align: 'left', width: 40, hidden: true },
            { name: 'ColourId', index: 'ColourId', align: 'left', width: 40, hidden: true },
            { name: 'QualityId', index: 'QualityId', align: 'left', width: 40, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'left', width: 40, hidden: true },
            { name: 'Width', index: 'Width', align: 'left', width: 40, hidden: true },
            { name: 'UniqueName', index: 'UniqueName', align: 'left', width: 40, hidden: true },
            { name: 'Req_No', index: 'Req_No', align: 'left', width: 40, hidden: true },
        ],

        height: 350,
        width: 670,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        resizeStop: function () {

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
function BindMOQBigLocalData() {

    $('#GrdBindMOQSplitAll').jqGrid('GridUnload');
    $("#GrdBindMOQSplitAll").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['StyleNO', 'Key Number', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'MOQ', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'StyleNO', index: 'StyleNO', align: 'Left', width: 60 },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 50 },
            { name: 'FABRIC', index: 'FABRIC', align: 'left', width: 80 },
            { name: 'Print', index: 'Print', align: 'left', width: 70 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 70 },
            { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 60 },
            { name: 'Process', index: 'Process', align: 'left', width: 40 },
            { name: 'MOQ', index: 'MOQ', align: 'left', width: 20 },
            { name: 'StyleId', index: 'StyleId', align: 'left', width: 40, hidden: true },
            { name: 'FabricId', index: 'FabricId', align: 'left', width: 40, hidden: true },
            { name: 'PrintId', index: 'PrintId', align: 'left', width: 40, hidden: true },
            { name: 'ColourId', index: 'ColourId', align: 'left', width: 40, hidden: true },
            { name: 'QualityId', index: 'QualityId', align: 'left', width: 40, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'left', width: 40, hidden: true },
            { name: 'Width', index: 'Width', align: 'left', width: 40, hidden: true },
            { name: 'UniqueName', index: 'UniqueName', align: 'left', width: 40, hidden: true },
            { name: 'Req_No', index: 'Req_No', align: 'left', width: 40, hidden: true },
        ],
        height: 250,
        width: 800,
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
function txt_MOQSplitQty(cellvalue, options, rowObject) {
    return '<input type="text" id="txt_MOQSplitQty' + options.rowId + '" value=' + rowObject.MOQ + ' onkeyup="MOQSplitevent(' + options.rowId + ');"  style="text-align:right;width:90%"  onclick="this.select();" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
}
function SaveMOQSplitData() {
    var GridMaindata = GetMOQSplitData();
    $.ajax({
        type: 'POST',
        url: URL + "/SaveMOQSplitData",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            //if (parseInt(response.d) > 0) {
            //    alertWithoutNotice('Record saved successfully !');
            //}
            //else {
            //    alertWithoutNotice('Something going wrong  !');
            //}

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });

}
function GetMOQSplitData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdBindMOQSplitAll").getDataIDs();
    var Countarr = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];


        GridJdata[Countarr] = {

            "Style_ID": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'StyleId')
            , "Fabric_ID": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'FabricId')
            , "print_ID": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'PrintId')
            , "Colour_ID": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'ColourId')
            , "Quality_ID": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'QualityId')
            , "Process": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'Process')
            , "Issue_Qty": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'MOQ')
            , "Key_Number": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'Key_Number')
            , "Uom_ID": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'UOMID')
            , "Width": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'Width')
            , "Req_No": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRow, 'Req_No')
        }

        Countarr += 1;
    }


    return GridJdata;

}
function MOQSplitevent(RowNo) {
    $("#DlgMOQpopup").data('CurrMOQRow', RowNo);
}
function ValidateMOQ() {
    var CurrMOQRow = $("#DlgMOQpopup").data('CurrMOQRow');

    var idDetails = jQuery("#GrdBindMOQSplit").getDataIDs();
    var TotalMOQ = 0;

    var ActualMOQQty = parseFloat($('#LblMOQQty').text());

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        TotalMOQ += parseFloat($('#txt_MOQSplitQty' + CurrRow).val().trim() == '' ? 0 : $('#txt_MOQSplitQty' + CurrRow).val());
    }
    var _ErrorFlag = 0;
    if ((TotalMOQ !== ActualMOQQty) && idDetails.length > 0) {
        alert('Current MOQ not matched to Total MOQ !');
        // $('#txt_MOQSplitQty' + CurrMOQRow).val(0);
        _ErrorFlag = 1;

    }
    return _ErrorFlag;

}
function ExchangeMOQSmallToBig() {
    var Countarr = 0;
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdBindMOQSplitAll").getDataIDs();

    if (idDetails.length > 0) {

        var UniQueItemMain = $("#DlgMOQpopup").data('UniQueItem');
        var Req_No = $("#DlgMOQpopup").data('Req_No');

        for (var i = 0; i < idDetails.length; i++) {
            CurrRowA = idDetails[i];

            var UniqueName = $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'UniqueName');

            if (UniQueItemMain != UniqueName) {

                GridJdata[Countarr] = {
                    "StyleId": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'StyleId')
                    , "FabricId": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'FabricId')
                    , "PrintId": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'PrintId')
                    , "ColourId": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'ColourId')
                    , "QualityId": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'QualityId')
                    , "Process": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'Process')
                    , "MOQ": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'MOQ')
                    , "Key_Number": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'Key_Number')
                    , "UOMID": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'UOMID')
                    , "Width": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'Width')
                    , "UniqueName": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'UniqueName')
                    , "StyleNO": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'StyleNO')
                    , "FABRIC": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'FABRIC')
                    , "Print": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'Print')
                    , "Colour": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'Colour')
                    , "QUALITY": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'QUALITY')
                    , "Req_No": $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'Req_No')

                }
                Countarr += 1;
            }
        }

    }


    var idDetailmall = jQuery("#GrdBindMOQSplit").getDataIDs();

    if (idDetailmall.length > 0) {
        for (var j = 0; j < idDetailmall.length; j++) {
            var CurrRow = idDetailmall[j];

            var MOQSplitQty = parseFloat($('#txt_MOQSplitQty' + CurrRow).val().trim() == '' ? '0' : $('#txt_MOQSplitQty' + CurrRow).val());

            GridJdata[Countarr] = {
                "StyleId": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'StyleId')
                , "FabricId": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'FabricId')
                , "PrintId": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'PrintId')
                , "ColourId": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'ColourId')
                , "QualityId": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'QualityId')
                , "Process": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'Process')
                , "MOQ": MOQSplitQty
                , "Key_Number": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'Key_Number')
                , "UOMID": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'UOMID')
                , "Width": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'Width')
                , "UniqueName": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'UniqueName')
                , "StyleNO": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'StyleNO')
                , "FABRIC": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'FABRIC')
                , "Print": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'Print')
                , "Colour": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'Colour')
                , "QUALITY": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'QUALITY')
                , "Req_No": $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'Req_No')
            }

            Countarr += 1;
        }

    }

    var Reccount = 0;
    jQuery("#GrdBindMOQSplitAll").jqGrid("clearGridData");

    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#GrdBindMOQSplitAll").jqGrid('addRowData', Reccount, GridJdata[i]);
    }
}
function ExchangeMOQBigToSmall() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdBindMOQSplitAll").getDataIDs();
    var idDetailmall = jQuery("#GrdBindMOQSplit").getDataIDs();

    if (idDetails.length > 0) {

        var UniQueItemMain = $("#DlgMOQpopup").data('UniQueItem');
        var Countarr = 0;

        for (var i = 0; i < idDetails.length; i++) {
            var CurrRowA = idDetails[i];
            var Req_No = $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'Req_No');
            var UniqueName = $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'UniqueName');

            if (UniQueItemMain == UniqueName) {

                var MOQ = $('#GrdBindMOQSplitAll').jqGrid('getCell', CurrRowA, 'MOQ')

                for (var j = 0; j < idDetailmall.length; j++) {
                    var CurrRow = idDetailmall[j];

                    var Req_NoS = $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'Req_No');
                    var UniqueNameS = $('#GrdBindMOQSplit').jqGrid('getCell', CurrRow, 'UniqueName');

                    if (UniqueNameS == UniqueName) {
                        $('#txt_MOQSplitQty' + CurrRow).val(MOQ);
                    }
                }
            }
        }
    }
}

