var URL = "Sample_Requisition.aspx";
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
var POQtyFound = 0;
$(document).ready(function () {

    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $("#DvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {

                var BuyerId = 0;
                if ($("#DvBuyer").jqxComboBox('getSelectedItem') != null) {
                    BuyerId = $("#DvBuyer").jqxComboBox('val');
                    if ($('#HBuyer').val() != BuyerId)
                        $('#HStyle').val(0);

                    $('#HBuyer').val(BuyerId);

                }

                BuyerId = $('#HBuyer').val();
                var StyleId = $('#HStyle').val();

                BindStyle(BuyerId, StyleId);

            }
        }
    });
    //$("#DvStyle").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {

    //            //var BuyerId = 0;
    //            //if ($("#DvBuyer").jqxComboBox('getSelectedItem') != null) {
    //            //    BuyerId = $("#DvBuyer").jqxComboBox('val');
    //            //}

    //            var StyleId = 0;
    //            if ($("#DvStyle").jqxComboBox('getSelectedItem') != null) {
    //                StyleId = $("#DvStyle").jqxComboBox('val');
    //                $('#HStyle').val(StyleId);
    //            }
    //            var BuyerId = $('#HBuyer').val();
    //            StyleId = $('#HStyle').val();
    //            var Key_Number = $('#HKey_Number').val();


    //            BindKeynumber(BuyerId, StyleId, Key_Number);

    //        }
    //    }
    //});
    $("#DvItem").on('select', function (event) {
        if (event.args) {
            var Item = $("#DvItem").jqxComboBox('val');
            GetAllowedMaxQty(Item);

            var MatType = $("#HMatType").val();
            var QualityId = $('#HQuality').val();
            var Width = $('#HWidth').val();
            if (MatType == "F") {
                BindQuality(QualityId);
                BindWidth(Width);
            }
            else {
                var PrintId = $('#HType').val();
                BindType(PrintId);
                BindSize(QualityId);
            }
        }
    });
    $("#DvQualitySize").on('select', function (event) {
        if (event.args) {
            // var item = event.args.item;
            //  if (item) {
            var MatType = $("#HMatType").val();
            var Width = $('#HWidth').val();
            if (MatType == 'F') {
                BindWidth(Width);
            }
            //  }
        }
    });
    $("#CollapseExpad1").click(function () {
        if ($("#cb1").prop('checked') == true) {
            $("#DvPurchaseDet").slideUp();
        }
        else
            $("#DvPurchaseDet").slideDown();

    });
    $("#CollapseExpad2").click(function () {
        if ($("#cb2").prop('checked') == true) {
            $("#DvOrderDetail").slideUp();
        }
        else {
            $("#DvOrderDetail").slideDown();
        }
    });
    $("#CollapseExpad3").click(function () {
        if ($("#cb3").prop('checked') == true) {
            $("#DvRequisitionDet").slideUp();
        }
        else {
            $("#DvRequisitionDet").slideDown();
        }
    });
    $('#BtnAddMore').click(function () {
        $("#cb1").prop('checked', false);
        $("#DvPurchaseDet").slideUp();

        $("#cb3").prop('checked', true);
        $("#DvRequisitionDet").slideDown();

        $('#HQuality').val(0);
        $('#HWidth').val(0);
        $('#HType').val(0);

        ResetPopUpControl();

        var SelPurchaseType = '';
        if ($("#DvPurchaseType").jqxComboBox('getSelectedItem') != null) {
            SelPurchaseType = $("#DvPurchaseType").jqxComboBox('val');
        }

        if (SelPurchaseType == 2) {
            $("#DvVendor").jqxComboBox({ disabled: true });
            $('#TDVendor1').hide();
            $('#TDVendor2').hide();

            $('#TDExtra1').show();
            $('#TDExtra2').show();
            $('#TDExtra3').hide();
            $('#TDExtra4').hide();
        }
        else {
            $("#DvVendor").jqxComboBox({ disabled: false });
            $('#TDVendor1').show();
            $('#TDVendor2').show();

            $('#TDExtra1').hide();
            $('#TDExtra2').hide();

            $('#TDExtra3').show();
            $('#TDExtra4').show();
        }
        var MatType = $("#HMatType").val();

        if (MatType == 'A')
            $("#DvProcessWithFab").jqxComboBox('selectItem', 'Process');

        $('#BtnAddItemGrid').val('Add');
        $("#DvAddEditDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            width: 920,
            height: 280,
            position: ['center', 'center'],
            title: 'Add Items',

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });
    $('#BtnModify').click(function () {
        $('#TxtSearchReqEdit').focus();
        $("#HMode").val(1);
        $('#BtnAddMode').removeClass('ActiveButton').addClass('btnNew');
        $('#BtnModify').removeClass('btnNew').addClass('ActiveButton');
        $("#DvFabricType").jqxComboBox({ disabled: true });
        $("#DvPurchaseType").jqxComboBox({ disabled: true });

        OpenEditDialog();
    });
    $('#BtnAddMode').click(function () {
        // $("#HMode").val(0);
        //$('#BtnAddMode').removeClass('btnNew').addClass('ActiveButton');
        //$('#BtnModify').removeClass('ActiveButton').addClass('btnNew');
        //location.reload();

        ResetPage();
    });
    $('#BtnAddItemGrid').click(function () {
        if (ValidateAdd() == false)
            return;

        if ($(this).val() == 'Update') {
            var CurrRowNo = $("#DvAddEditDialog").data('CurrRow');
            UpdateCurrRow(CurrRowNo, 0);
            $("#DvAddEditDialog").dialog('close');

        }
        else {
            $('#HCurrSelRow').val(0);
            AddMoreDataIntoGrid(0);
        }

        ResetPopUpControl();
    });
    $('#BtnCopyRow').click(function () {
        var CurrSelRow = $('#HCurrSelRow').val();
        if (CurrSelRow == "0") {
            alert('Please Select a row to copy !');
            return;
        }

        AddMoreDataIntoGrid(0);
        $('#HCurrSelRow').val(0);
        $(this).hide();
    });
    $('#BtnDelete').click(function () {
        var CurrRow = $('#HCurrSelRow').val();
        if (CurrRow == "0") {
            alert('Please Select a row to copy !');
            return;
        }
        if ($('#BtnDelete').val() == 'Delete') {
            $('#TblRequisition').find('#' + CurrRow).css('text-decoration', 'line-through').css('color', 'red');
            $('#TblRequisition').jqGrid('setCell', CurrRow, 'DelFlag', 1)
            $('#BtnDelete').val('Undo');
        }
        else {
            $('#TblRequisition').find('#' + CurrRow).css('text-decoration', '').css('color', '');
            $('#TblRequisition').jqGrid('setCell', CurrRow, 'DelFlag', 0);
            $('#BtnDelete').val('Delete');
        }

        //UpdateCurrRow(CurrSelRow, 1)
        //  AddMoreDataIntoGrid(1);

        $('#HCurrSelRow').val(0);
        $(this).hide();
    });
    BindLocalGrid();
    var mX, mY, isOn = false;
    $(document).mousemove(function (e) {
        mX = e.pageX - 333;
        mY = e.pageY;
    }).mouseover();
    $(document).click(function (e) {
        var list = traverseChildren(DVBigRemarks);
        //var e = event.toElement || event.relatedTarget;
        //if (!!~list.indexOf(e)) {
        //    return;
        //}
        //  if (e.tagName == 'INPUT' || e.tagName == 'TEXTAREA')
        //    return;
        //       ^-----------------------------------------------------+        
        // alert(mX)

        var x = e.target || e.srcElement;
        if (x.tagName == 'INPUT' || x.tagName == 'TEXTAREA')
            return;

        $('#DVBigRemarks').css({ 'display': 'none' });
    });
    $('#BtnBigRemark').click(function () {
        //   alert(mX)

        $('#DVBigRemarks').css({
            'display': 'block',
            'left': mX,
            'top': mY
        });

    });
    $('#BTnFinalSave').click(function () {

        var Mode = $("#HMode").val();
        var CheckEdit = $('#ChkEditReq').prop('checked');

        if (Mode == 0 && CheckEdit == true) {
            CheckManualRequisition();
        }
        else {
            CheckReq = true;

        }

        if (CheckReq == false)
            return;


        if (ValidateSave() == false)
            return;

        $("#LblConfirmMsg").text('Are you sure to save ?');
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
    $("#TxtSearchReqEdit").keypress(function (e) {
        if (e.which == 13) {
            BindOpenGrid();
        }
    });
    $("#TxtSearchReqStyle").keypress(function (e) {
        if (e.keyCode == 13)
            BindOpenGrid();
    });
    $("#BtnShow").click(function () {

        $("#TxtReq_No").prop('disabled', true);
        $("#TxtReqDate").prop('disabled', true);
        $("#ChkEditReq").prop('disabled', true);

        $("#cb1").prop('checked', false);
        $("#cb2").prop('checked', false);
        $("#cb3").prop('checked', true);
        $("#DvPurchaseDet").slideUp();
        $("#DvOrderDetail").slideUp();
        $("#DvRequisitionDet").slideDown();


        var idDetails = jQuery("#TblReqOpen").getDataIDs();
        var SelCheck = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var ids = idDetails[j];
            var Checked = $("#ChkSelect-" + ids).is(':checked');

            if (Checked) {
                var Req_no = $('#TblReqOpen').jqGrid('getCell', ids, 'Req_no');
                $('#TxtReq_No').val(Req_no);

                var Req_date = $('#TblReqOpen').jqGrid('getCell', ids, 'Req_date');
                $('#TxtReqDate').val(Req_date.replace(' ', '-').replace(' ', '-'));

                BindEditableFiedls(Req_no);
                BindGrid(Req_no);
                $("#BTnFinalSave").show();
                SelCheck = 1;
                $("#DVOpenDialog").dialog('close');
                break;
            }
        }
        if (SelCheck == 0) {
            alert('Please select at least one record from List !')
            return;
        }
    });
    $("#BtnSearch").click(function () {
        BindOpenGrid();
    });
    $("#BtnPrint").click(function () {
        BindPrintBuyer();
        OpenPrintCriteria();

    });
    $("#BtnPrintReport").click(function () {
        var Style = $("#DvPrintStyle").jqxComboBox('val');
        if (Style != "") {
            PrintStyleWisePrinting();
            return;
        }

        var FReqNo = $("#TxtPrintReqNo").val();
        var SReqNo = $("#TxtTOPrintReqNo").val();

        var FromLeftReqNo = FReqNo.substring(0, 5);
        var FromRightReqNo = FReqNo.substring(6, FReqNo.length);

        var ToLeftReqNo = SReqNo.substring(0, 5);
        var ToReqNo = SReqNo.substring(6, SReqNo.length);

        var AllReqNo = "", AllLockedReq = "";
        var check = 1;
        for (var i = FromRightReqNo; i <= ToReqNo; i++) {
            var FinishedreqNo = FromLeftReqNo + '-' + i;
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

        }
    });
    $('#TxtQtyTobeOrder').blur(function () {
        var PO_Qty = parseFloat($("#DvAddEditDialog").data('PO_Qty'));
        var CurrQty = parseFloat($(this).val());
        if (CurrQty < PO_Qty) {
            alert('Po Already made so you can not Decrease less than PO Qty (' + PO_Qty + ' )');
            $('#TxtQtyTobeOrder').val(PO_Qty);
            return;
        }
        var SelProcess = '';
        if ($("#DvFabricType").jqxComboBox('getSelectedItem') != null) {
            SelProcess = $("#DvFabricType").jqxComboBox('getSelectedItem').label;

        }
        var MatType = $("#HMatType").val();
        var OrderQtyIncRight = $("#HOrderQtyIncRight").val();        
        var MaxAllowedQty = parseFloat($('#HMaxAllowedQty').val());      
        if (OrderQtyIncRight == 0) {
            if (SelProcess == 'Process' || MatType == 'A') {
                if (CurrQty > MaxAllowedQty) {
                    alert('Req. Qty can not be more than ' + MaxAllowedQty + ' !');
                    $('#TxtQtyTobeOrder').val(MaxAllowedQty);
                    return;
                }
            }
        }

        var CurrRowNo = 0;

        CurrRowNo = $("#DvAddEditDialog").data('CurrRow');
        OpenThreadTypePOpup(CurrRowNo);

    });
    $("div").click(function () {
        $(this).css('border-color', 'gray');
    });
    $('#DvPurchaseType').on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                GenerateReqNo();
            }
            var SelPurchaseType = '';
            if ($("#DvPurchaseType").jqxComboBox('getSelectedItem') != null) {
                SelPurchaseType = $("#DvPurchaseType").jqxComboBox('val');
            }
            if (SelPurchaseType == 1)
                BindParty();

            BindPOCoordinator(0);
        }
    });
    $('#DvFabricType').on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                GenerateReqNo();

                var SelProcess = '';
                if ($("#DvFabricType").jqxComboBox('getSelectedItem') != null) {
                    SelProcess = $("#DvFabricType").jqxComboBox('getSelectedItem').label;
                }

                if (SelProcess == 'Grey') {
                    var DataSource = [
                         { DataId: "Grey", DataValue: "Grey" },
                    ];

                    $("#DvProcessWithFab").jqxComboBox({ selectedIndex: 0, source: DataSource, displayMember: "DataValue", valueMember: "DataId", placeHolder: 'Process', dropDownHeight: 230, width: 150 });
                }
                else {
                    BindProcess();
                    setTimeout(function () {
                        $("#DvProcessWithFab").jqxComboBox('removeItem', 'Grey');
                    }, 1000);
                }
            }
        }
    });


});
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
function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName
    , PurchaseType, UserId, MatType, compname, CompanyUnit, PrintRight, SaveRight, OrderQtyIncRight, ActualDate) {

    $('#HActualPODate').val(ActualDate);

    $('#BtnAddMode').removeClass('btnNew').addClass('ActiveButton');

    $("#HMatType").val(MatType);
    $("#HMode").val(0);
    $("#HCompanyName").val(compname);
    $("#HCompanyUnit").val(CompanyUnit);
    $("#HOrderQtyIncRight").val(OrderQtyIncRight);
    $("#HPrintRight").val(PrintRight);
    $("#HSaveRight").val(SaveRight);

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
        $("#LblMainheader").text('Fabric Sampling Requisition');
        $('#CollapseExpad1').text('Fabric Detail');
        $('#LblFabricType').text('Fabric Type');
        $('#DvSamplingType').show();

        $('#LblFabric').text('Fabric');
        $('#LblPrint').text('Print');
        $('#LblQuality').text('Quality');
        $('#TDWidth1').show();
        $('#TDWidth2').show();
        $('#TDExtra3').hide();
        $('#TDExtra4').hide();

        BindFabric();
        BindPrint();
        //  BindProcess();
    }
    else if (MatType == 'A') {
        $("#LblMainheader").text('Accessory Sampling Requisition');
        $('#CollapseExpad1').text('Accessory Detail');
        $('#LblFabricType').text('Accessory Type');
        $('#DvSamplingType').hide();
        $('#LblFabric').text('Accessory');
        $('#LblPrint').text('Type');
        $('#LblQuality').text('Size');
        $('#TDWidth1').hide();
        $('#TDWidth2').hide();

        $('#TDExtra3').hide();
        $('#TDExtra4').hide();

        BindAccessory();
        // BindProcess();
    }
    $("#HCompcode").val(LoginCompCode);
    $("#HCompName").val(LoginCompname);
    $("#HUserName").val(LoginUserName);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HSoftUser").val(SoftUserName);
    $("#HUserId").val(UserId);

    BindProcess();

    $('#DvBuyer').jqxComboBox({ source: null, placeHolder: 'Buyer', width: 200 });
    $('#DvStyle').jqxComboBox({ source: null, placeHolder: 'Style', width: 200 });
    $('#DvKeyNumber').jqxComboBox({ source: null, placeHolder: 'Key Number', width: 150 });
    $('#DvPOFrom').jqxComboBox({ source: null, placeHolder: 'PO From', width: 100 });
    $('#DvMerchandiser').jqxComboBox({ source: null, placeHolder: 'Sample Mer...', width: 200 });
    $('#DvItem').jqxComboBox({ source: null, placeHolder: 'Item', width: 250 });
    $('#DvPrintType').jqxComboBox({ source: null, placeHolder: 'Print', width: 250 });
    $('#DvColour').jqxComboBox({ source: null, placeHolder: 'Colour', width: 250 });
    $('#DvQualitySize').jqxComboBox({ source: null, placeHolder: 'Quality', width: 250 });
    $('#DvVendor').jqxComboBox({ source: null, placeHolder: 'Vendor', width: 250 });
    $('#DvProcessWithFab').jqxComboBox({ source: null, placeHolder: 'Process with Fab', width: 150 });
    $('#DvUOM').jqxComboBox({ source: null, placeHolder: 'UOM', width: 70 });
    $('#DvQualitySize').jqxComboBox({ source: null, placeHolder: 'Quality', width: 150 });
    //   $('#DvWidth').jqxComboBox({ source: null, placeHolder: 'Width', width: 150 });
    $("#DvWidth").jqxComboBox({
        selectedIndex: 0, source: null, displayMember: "DataValue", selectionMode: "dropDownList"
               , valueMember: "DataId", dropDownWidth: 200, dropDownHeight: 230, width: 150, height: 30, placeHolder: 'Width'

    });

    $("#DvPOCoordinator").jqxComboBox({ source: null, dropDownHeight: 230, dropDownWidth: 230, width: 200, placeHolder: 'PO  Coordinator...' });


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

    var DataSource = [
            { DataId: "Process", DataValue: "Process" },
            { DataId: "Grey", DataValue: "Grey" },
    ];

    $("#DvFabricType").jqxComboBox({ selectedIndex: 0, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, width: 100, placeHolder: 'Process' });

    var DataSource = [
        { DataId: "2", DataValue: "Local" },
        { DataId: "1", DataValue: "Import" },

    ];
    $("#DvPurchaseType").jqxComboBox({ selectedIndex: 0, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, width: 100, placeHolder: 'Purchase Type' });

    var DataSource = [
           { DataId: "N", DataValue: "N" },
           { DataId: "Y", DataValue: "Y" },

    ];
    $("#DvWithFab").jqxComboBox({ selectedIndex: 0, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, width: 100 });


    GenerateReqNo();
    BindBuyer();
    BindColour();

    BindParty();
    BindSampleMerchant(UserId);
    BindPOFrom();
    BindUnits();
    BindPOCoordinator(0);
    setTimeout(function () {
        $("#DvProcessWithFab").jqxComboBox('removeItem', 'Grey');
    }, 500);

}
function GenerateReqNo() {
    var CompCode = $("#HCompcode").val();

    var SelProcess = '';
    if ($("#DvFabricType").jqxComboBox('getSelectedItem') != null) {
        SelProcess = $("#DvFabricType").jqxComboBox('getSelectedItem').label;
    }

    var SelPurchaseType = '';
    if ($("#DvPurchaseType").jqxComboBox('getSelectedItem') != null) {
        SelPurchaseType = $("#DvPurchaseType").jqxComboBox('val');
    }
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
    BindPartyApi("DvBuyer", 1, { dropDownWidth: 200, dropDownHeight: 200, width: 200, height: 25, placeHolder: 'Buyer ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindStyle(BuyerId, SelValue) {
    BindApiStyle("DvStyle", BuyerId, 0, 0, { dropDownWidth: 200, CreateStyle: true, SelectedValue: SelValue, width: 200, height: 25, placeHolder: 'Style ...', searchMode: 'startswithignorecase', autoComplete: true, StyleType: 1 });

    $(document).on("select", "#DvStyle", function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                //var BuyerId = 0;
                //if ($("#DvBuyer").jqxComboBox('getSelectedItem') != null) {
                //    BuyerId = $("#DvBuyer").jqxComboBox('val');
                //}
                var StyleId = 0;
                if ($("#DvStyle").jqxComboBox('getSelectedItem') != null) {
                    StyleId = $("#DvStyle").jqxComboBox('val');
                    $('#HStyle').val(StyleId);
                }
                var BuyerId = $('#HBuyer').val();
                StyleId = $('#HStyle').val();
                var Key_Number = $('#HKey_Number').val();
                BindKeynumber(BuyerId, StyleId, Key_Number);
            }
        }
    });

    //$("#DvStyle").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {
    //            //var BuyerId = 0;
    //            //if ($("#DvBuyer").jqxComboBox('getSelectedItem') != null) {
    //            //    BuyerId = $("#DvBuyer").jqxComboBox('val');
    //            //}
    //            var StyleId = 0;
    //            if ($("#DvStyle").jqxComboBox('getSelectedItem') != null) {
    //                StyleId = $("#DvStyle").jqxComboBox('val');
    //                $('#HStyle').val(StyleId);
    //            }
    //            var BuyerId = $('#HBuyer').val();
    //            StyleId = $('#HStyle').val();
    //            var Key_Number = $('#HKey_Number').val();


    //            BindKeynumber(BuyerId, StyleId, Key_Number);

    //        }
    //    }
    //});

}
function BindKeynumber(BuyerId, StyleId, SelValue) {
    BindKeyNoApi("DvKeyNumber", StyleId, 0, 0, { dropDownWidth: 200, SelectedValue: SelValue, OrderType: 1, width: 150, height: 25, placeHolder: 'Key Number ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindAccessory() {
    BindAccessoryApi("DvItem", { dropDownWidth: 250, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Accessory ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindSize(SelValue) {
    var AccessoryId = GetValue("DvItem");
    BindAccSizeApi("DvQualitySize", AccessoryId, { dropDownWidth: 250, SelectedValue: SelValue, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Size ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindType(SelValue) {
    var AccessoryId = GetValue("DvItem");
    BindAccTypeApi("DvPrintType", AccessoryId, { dropDownWidth: 280, SelectedValue: SelValue, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Type ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindFabric() {
    BindFabricApi("DvItem", { dropDownWidth: 280, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Fabric ...', searchMode: 'startswithignorecase', autoComplete: true });

}
function BindPrint() {
    BindPrintApi("DvPrintType", { dropDownWidth: 280, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Print ...', searchMode: 'startswithignorecase', autoComplete: false, selectionMode: 'dropDownList' });
}
function BindColour() {
    BindColourApi("DvColour", { dropDownWidth: 280, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Colour ...', searchMode: 'startswithignorecase', autoComplete: true });
}
function BindQuality(SelValue) {
    var FabricId = $("#DvItem").jqxComboBox('val');
    BindQualityApi("DvQualitySize", FabricId, { dropDownWidth: 250, SelectedValue: SelValue, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Quality ...', searchMode: 'startswithignorecase', autoComplete: true });

}
function BindProcess() {
    var MatType = $("#HMatType").val();

    BindProcessApi("DvProcessWithFab", { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Process...', searchMode: 'startswithignorecase', autoComplete: true });
    if (MatType == 'F') {
        setTimeout(function () {
            $("#DvProcessWithFab").jqxComboBox('removeItem', 'Process');
        }, 200);
    }
}
function BindParty() {
    var MatType = $("#HMatType").val();
    if (MatType == 'F')
        BindPartyApi("DvVendor", '2', { dropDownWidth: 250, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Vendor...', searchMode: 'startswithignorecase', autoComplete: true });
    else
        BindPartyApi("DvVendor", '3', { dropDownWidth: 250, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Vendor...', searchMode: 'startswithignorecase', autoComplete: true });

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
            var DataSource = response.d;
            $("#DvPOFrom").jqxComboBox({ selectedIndex: -1, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 120, placeHolder: 'PO From..' });
            $("#DvDelAt").jqxComboBox({ selectedIndex: -1, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 100, placeHolder: 'Del. At..' });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPOCoordinator(PoCoordiantor) { //1
    var MatType = $("#HMatType").val();
    var Compcode = $("#HCompcode").val();
    var PurchaseType = GetValue('DvPurchaseType');
    var POFrom = GetValue('DvPOFrom');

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
            var DataSource = response.d;
            $("#DvPOCoordinator").jqxComboBox({ selectedIndex: -1, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 200, placeHolder: 'PO  Coordinator...' });

            if (PoCoordiantor != 0 && PoCoordiantor != '')
                $("#DvPOCoordinator").jqxComboBox('val', PoCoordiantor);

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindWidth(SelValue) {

    var Fabric = $("#DvItem").jqxComboBox('val');
    //    var Quality = $("#DvQualitySize").jqxComboBox('val');
    var Quality = '0';
    if ($("#DvQualitySize").jqxComboBox('getSelectedItem') != null) {
        Quality = $("#DvQualitySize").jqxComboBox('val');
    }


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindWidth",
        contentType: "application/json; charset=utf-8",
        data: { Fabric: JSON.stringify(Fabric), Quality: JSON.stringify(Quality) },
        dataType: "json",
        success: function (response) {
            var DataSource = response.d;
            $("#DvWidth").jqxComboBox({
                selectedIndex: 0, source: DataSource, displayMember: "DataValue", selectionMode: "dropDownList", valueMember: "DataId", dropDownWidth: 200, dropDownHeight: 230, width: 150, height: 30, placeHolder: 'Width'
            });


            //$("#DvWidth").jqxComboBox({ selectedIndex: 0, source: DataSource, displayMember: "DataValue",selectionMode: "dropDownList",autoComplete:true, valueMember: "DataId", dropDownHeight: 230, width: 150, placeHolder: 'Width..' });

            if (SelValue != "0") {
                $("#DvWidth").jqxComboBox('val', SelValue);
            }


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindUnits() {
    var MatType = $("#HMatType").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindUOM",
        contentType: "application/json; charset=utf-8",
        data: { MatType: JSON.stringify(MatType) },
        dataType: "json",
        success: function (response) {
            var DataSource = response.d;
            $("#DvUOM").jqxComboBox({ selectedIndex: 0, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, width: 70, placeHolder: 'UOM..' });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindSampleMerchant(SelValue) {
    BindUserApi("DvMerchandiser", 1, { dropDownWidth: 250, dropDownHeight: 200, SelectedValue: SelValue, width: 200, height: 25, placeHolder: 'Sample Mer ...', selectionMode: "dropDownList", searchMode: 'startswithignorecase', autoComplete: true });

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

        if ($(myfield).val().trim() == '') {
            $(myfield).val('0');
            return false;
        }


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
function SaveRecord() {

    var GridSummaryJdata = GetGridSummaryDataForSave();

    var ReqNo = $("#TxtReq_No").val();
    var ReqDate = $("#TxtReqDate").val();
    var CompCode = $("#HCompcode").val();
    var CUserName = $("#HUserName").val();
    var SoftUserName = $("#HSoftUser").val();
    var Factory = $("#HFactory").val();
    var CompName = $("#HCompName").val();
    var BuyerId = GetValue('DvBuyer');
    var StyleId = GetValue('DvStyle');
    var KeyNumber = GetValue('DvKeyNumber');
    var Merchandiser = GetText('DvMerchandiser');

    var PurchaseType = GetValue('DvPurchaseType');

    var POFrom = GetValue('DvPOFrom');
    var DelAt = GetValue('DvDelAt');
    var POCoordinator = GetValue('DvPOCoordinator');
    var Remark = $("#TxtBigRemarks").val();
    var FabricType = GetValue('DvFabricType');
    var Status = 'Fresh';
    var Mode = $("#HMode").val();
    var MatType = $("#HMatType").val();
    var Company = $("#HCompany").val();
    var CompanyName = $("#HCompanyName").val();
    var CompanyUnit = $("#HCompanyUnit").val();
    var SamplingType = 0;
    SamplingType = $("input[name='SamplingType']:checked").val();
    if (typeof SamplingType === 'undefined')
        SamplingType = '0';

    var CheckEdit = ($('#ChkEditReq').prop('checked') == true ? "1" : "0");

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridJdata:" + JSON.stringify(GridSummaryJdata) +
            ",ReqNo:" + JSON.stringify(ReqNo) + ",ReqDate:" + JSON.stringify(ReqDate) +
            ",CompCode:" + JSON.stringify(CompCode) + ",CUserName:" + JSON.stringify(CUserName) + ",SoftUserName:" + JSON.stringify(SoftUserName) +
            ",Factory:" + JSON.stringify(Factory) + ",Company:" + JSON.stringify(Company) + ",CompName:" + JSON.stringify(CompName) + ",PurchaseType:" + JSON.stringify(PurchaseType) +
            ",POFrom:" + JSON.stringify(POFrom) + ",DelAt:" + JSON.stringify(DelAt) + ",POCoordinator:" + JSON.stringify(POCoordinator) +
            ",Remark:" + JSON.stringify(Remark) + ",FabricType:" + JSON.stringify(FabricType) + ",Status:" + JSON.stringify(Status) +
            ",Mode:" + JSON.stringify(Mode) + ",MatType:" + JSON.stringify(MatType) + ",CompanyName:" + JSON.stringify(CompanyName) +
            ",CompanyUnit:" + JSON.stringify(CompanyUnit) + ",BuyerId:" + JSON.stringify(BuyerId) + ",StyleId:" + JSON.stringify(StyleId) +
            ",KeyNumber:" + JSON.stringify(KeyNumber) + ",SamplingType:" + JSON.stringify(SamplingType) +
            ",Merchandiser:" + JSON.stringify(Merchandiser) + ",CheckEdit:" + JSON.stringify(CheckEdit) +


        "}",

        enctype: 'multipart/form-data',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var RetVal = response.d;
            var RetSplit = RetVal.split('$');
            var Req_No = RetSplit[0];
            var Success = RetSplit[1];
            if (Success == "3333") {
                alert('Buyer can`t be blank please check  !');
                return;
            }

            if (parseInt(Success) > 0) {
                if (ReqNo.trim() != Req_No.trim())
                    alert('Record Saved successfully !  New Req# is ( ' + Req_No + ' ) ');
                else
                    alert('Record Saved successfully ! ');

                $('#TxtReq_No').val(Req_No);
                $('#TxtPrintReqNo').val(Req_No);
                $('#TxtTOPrintReqNo').val(Req_No);
                OpenPrintCriteria();
                ResetPage();

                return;
            }
            else if (parseInt(Success) == 0) {
                alert('Oops Something wrong Please check and try again !');
                $("#BTnFinalSave").show();
                return;
            }
            else {
                alert('Oops Something wrong Please check and try again !');
                $("#BTnFinalSave").show();

            }
        }
    });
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
function BindLocalGrid() {
    var ColHide = false;
    var ColWidthHide = false;
    var MatType = $("#HMatType").val();
    var ItemName = "Fabric";
    var PritnTypeName = "Print";
    var QualitySizeName = "Quality";

    if (MatType == "A") {
        ItemName = 'Accessory';
        PritnTypeName = 'Type';
        QualitySizeName = 'Size';
        ColWidthHide = true;
    }



    var SelPurchaseType = '';
    if ($("#DvPurchaseType").jqxComboBox('getSelectedItem') != null) {
        SelPurchaseType = $("#DvPurchaseType").jqxComboBox('val');
    }
    if (SelPurchaseType == 2)
        ColHide = true;

    $('#TblRequisition').jqGrid('GridUnload');
    $("#TblRequisition").jqGrid({
        datatype: "local",
        height: 250,
        colNames: [ItemName, PritnTypeName, 'Colour', QualitySizeName, 'Width', 'Qty to be Order', 'Vendor',
                  'Process', 'With Fab', 'UOM', 'Remark',
                  '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60, },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60, },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
                    { name: 'Width', index: 'Width', align: 'left', width: 60, hidden: ColWidthHide },
                    { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 40 },
                    { name: 'Vendor', index: 'Vendor', align: 'left', width: 40, hidden: ColHide },
                    { name: 'Process', index: 'Process', align: 'left', width: 40 },
                    { name: 'WithFab', index: 'WithFab', align: 'left', width: 40 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 40 },
                    { name: 'Remarks', index: 'Remarks', align: 'left', width: 40 },

                    { name: 'FabricId', index: 'FabricId', align: 'left', hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'left', hidden: true },
                    { name: 'ColourId', index: 'ColourId', align: 'left', hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'left', hidden: true },
                    { name: 'VendorId', index: 'VendorId', align: 'left', hidden: true },
                    { name: 'UOMId', index: 'UOMId', align: 'left', hidden: true },
                    { name: 'Edit', index: 'Edit', align: 'left', width: 20, formatter: LnkEdit },
                    { name: 'ReqId', index: 'ReqId', align: 'left', hidden: true },
                    { name: 'DelFlag', index: 'DelFlag', align: 'left', hidden: true },
                    { name: 'PO_Qty', index: 'PO_Qty', align: 'left', hidden: true },
                    { name: 'ThreadType', index: 'ThreadType', align: 'left', hidden: true },

        ],
        height: 250,
        width: 1000,
        rowNum: 40000,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
        },
        onSelectRow: function (ids, e) {
            $('#HCurrSelRow').val(ids);
            $('#BtnCopyRow').show();
            $('#BtnDelete').show();

            var RowColor = $('#TblRequisition').jqGrid('getCell', ids, 'DelFlag');
            if (RowColor == 1)
                $('#BtnDelete').val('Undo');
            else
                $('#BtnDelete').val('Delete');
        }

    });

}
function LnkEdit(cellvalue, options, rowObject) {
    return '<img src="/images/EditRecord.png" id="AEditRecord' + options.rowId + '" onclick="OpenforEdit(' + options.rowId + ');" style="width:30;height:30px;" title="Click to open for Edit Record..." />';

    // return '<a herf="javascript:void(0);" id="AEditRecord' + options.rowId + '" onclick="OpenforEdit(' + options.rowId + ');">Edit</a>';
}
function OpenforEdit(CurrRowNo) {
    $("#DvAddEditDialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 860,
        height: 300,
        position: ['center', 'center'],
        title: 'Edit Item Items',

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    var FabricType = GetValue('DvFabricType');

    $('#BtnAddItemGrid').val('Update');
    $("#DvAddEditDialog").data('CurrRow', CurrRowNo);

    var PO_Qty = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'PO_Qty');
    if (PO_Qty > 0) {
        // $('#DvAddEditDialog :input').not('.btnNew').not('.btnNew').attr("disabled", true);
        $("#DvItem").jqxComboBox({ disabled: true });
        $("#DvPrintType").jqxComboBox({ disabled: true });
        $("#DvColour").jqxComboBox({ disabled: true });
        $("#DvQualitySize").jqxComboBox({ disabled: true });
        $("#DvProcessWithFab").jqxComboBox({ disabled: true });
        $("#DvWithFab").jqxComboBox({ disabled: true });
        $("#DvUOM").jqxComboBox({ disabled: true });
        $("#DvWidth").jqxComboBox({ disabled: true });
        $('#TxtQtyTobeOrder').attr("disabled", false);

    }
    $("#DvAddEditDialog").data('PO_Qty', PO_Qty);

    var SelPurchaseType = 2;
    if ($("#DvPurchaseType").jqxComboBox('getSelectedItem') != null) {
        SelPurchaseType = $("#DvPurchaseType").jqxComboBox('val');
    }

    if (SelPurchaseType == 2) {
        $("#DvVendor").jqxComboBox({ disabled: true });
        $('#TDVendor1').hide();
        $('#TDVendor2').hide();

        $('#TDExtra1').show();
        $('#TDExtra2').show();
    }
    else {
        $("#DvVendor").jqxComboBox({ disabled: false });
        $('#TDVendor1').show();
        $('#TDVendor2').show();

        $('#TDExtra1').hide();
        $('#TDExtra2').hide();
    }

    if (FabricType != 'Process') {
        $("#DvPrintType").jqxComboBox({ disabled: true });
        $("#DvColour").jqxComboBox({ disabled: true });
        $("#DvProcessWithFab").jqxComboBox({ disabled: true });
    }

    ReBindControl(CurrRowNo);



}
function ResetPopUpControl() {
    $("#DvItem").jqxComboBox('clearSelection');
    $("#DvPrintType").jqxComboBox('clearSelection');
    $("#DvColour").jqxComboBox('clearSelection');
    $("#DvQualitySize").jqxComboBox('clearSelection');
    $("#DvWidth").jqxComboBox('clearSelection');
    $("#DvVendor").jqxComboBox('clearSelection');
    $("#DvWithFab").jqxComboBox('val', 'Y');
    $("#DvProcessWithFab").jqxComboBox('clearSelection');
    $("#DvUOM").jqxComboBox('clearSelection');
    $('#TxtQtyTobeOrder').val('0');
    $('#TxtRemark').val('');


}
function ReBindControl(CurrRowNo) {

    var Fabric = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Fabric');
    var Print = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Print');
    var Colour = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Colour');
    var Quality = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Quality');
    var Width = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Width');
    var OrderQty = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'OrderQty');
    var Vendor = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Vendor');
    var Process = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Process');
    var WithFab = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'WithFab');
    var UOM = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'UOM');
    var Remarks = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'Remarks');
    var FabricId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'FabricId');
    var PrintId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'PrintId');
    var ColourId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'ColourId');
    var QualityId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'QualityId');
    var VendorId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'VendorId');
    var UOMId = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'UOMId');
    GetAllowedMaxQty(FabricId);

    $('#HQuality').val(QualityId);
    $('#HWidth').val(Width);
    $('#HType').val(PrintId);

    $("#DvItem").jqxComboBox('selectItem', FabricId);
    var MatType = $("#HMatType").val();
    if (MatType = 'F')
        $("#DvPrintType").jqxComboBox('selectItem', PrintId);

    $("#DvColour").jqxComboBox('selectItem', ColourId);

    $("#DvVendor").jqxComboBox('selectItem', VendorId);
    $("#DvProcessWithFab").jqxComboBox('selectItem', Process);
    $("#DvWithFab").jqxComboBox('selectItem', WithFab);


    $("#DvUOM").jqxComboBox('selectItem', UOMId);
    $('#TxtQtyTobeOrder').val(OrderQty);
    $('#TxtRemark').val(Remarks);

    var MatType = $("#HMatType").val();

    setTimeout(function () {
        if (MatType == "F") {
            BindQuality(QualityId);

            setTimeout(function () {
                BindWidth(Width);
            }, 500)
        }
        else {

            BindType(PrintId);
            BindSize(QualityId);
        }

    }, 500)
    // OpenThreadTypePOpup(CurrRowNo);

    var ThreadType = $('#TblRequisition').jqGrid('getCell', CurrRowNo, 'ThreadType');
    $("input[name=ThreadType][value=" + ThreadType + "]").prop('checked', true);


}
function AddMoreDataIntoGrid(DelFlag) {
    var CurrSelRow = $('#HCurrSelRow').val();
    var GridJdata = new Array();
    var idDetails = jQuery("#TblRequisition").getDataIDs();
    var ArrIndex = 0;
    var RCount = 0;
    var NewDelFlag = 0, NewReqId = 0;



    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {

            if (idDetails[j] == CurrSelRow && RCount == 0 && DelFlag != 1) {
                NewReqId = 0;
            }
            else {
                NewReqId = $('#TblRequisition').jqGrid('getCell', idDetails[j], 'ReqId');
            }

            GridJdata[ArrIndex] = {

                "Fabric": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Fabric')
                , "Print": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Print')
                , "Colour": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Colour')
                , "Quality": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Quality')
                , "Width": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Width')
                , "OrderQty": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'OrderQty')
                , "Vendor": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Vendor')
                , "Process": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Process')
                , "WithFab": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'WithFab')
                , "UOM": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'UOM')
                , "Remarks": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Remarks')
                , "FabricId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'FabricId')
                , "PrintId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'ColourId')
                , "QualityId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'QualityId')
                , "VendorId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'VendorId')
                , "UOMId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'UOMId')
                , "DelFlag": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "ReqId": NewReqId
                , "PO_Qty": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'PO_Qty')
                , "ThreadType": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'ThreadType')
            }

            if (idDetails[j] == CurrSelRow && RCount == 0 && DelFlag != 1) {
                j -= 1;
                RCount = 1;
            }

            ArrIndex += 1;
        }
    }


    var Process = '', WithFab, UOM = '', UOMId = 0, Vendor = '', VendorId = 0
            , Width = 0, QualitySize = '', QualitySizeId = 0, Colour = '', ColourId = 0, PrintType = ''
            , PrintTypeId = 0, Item = '', ItemId = 0, Merchandiser = '', MerchandiserId = 0, POFrom = '', Key_Number = ''
            , Style = '', StyleId = 0, Buyer = '', BuyerId = 0, OrderedQty = 0;

    OrderedQty = $('#TxtQtyTobeOrder').val();
    Buyer = GetText('DvBuyer');
    BuyerId = GetValue('DvBuyer');
    Style = GetText('DvStyle');
    StyleId = GetValue('DvStyle');
    Key_Number = GetText('DvKeyNumber');
    POFrom = GetText('DvPOFrom');
    Merchandiser = GetText('DvMerchandiser');
    MerchandiserId = GetValue('DvMerchandiser');
    Item = GetText('DvItem');
    ItemId = GetValue('DvItem');
    PrintType = GetText('DvPrintType');
    PrintTypeId = GetValue('DvPrintType');
    Colour = GetText('DvColour');
    ColourId = GetValue('DvColour');
    QualitySize = GetText('DvQualitySize');
    QualitySizeId = GetValue('DvQualitySize');
    Width = GetInputText('DvWidth');
    Vendor = GetText('DvVendor');
    VendorId = GetValue('DvVendor');
    Process = GetText('DvProcessWithFab');
    if (Process == "" || Process == "0")
        Process = "Process";

    WithFab = GetText('DvWithFab');
    UOM = GetText('DvUOM');
    UOMId = GetValue('DvUOM');

    var ThreadType = $('input[type=radio][name=ThreadType]:checked').val();

    var Remarks = '';
    Remarks = $('#TxtRemark').val();
    if (CurrSelRow == 0 && DelFlag != 1) {

        GridJdata[ArrIndex] = {

            "Fabric": Item
          , "Print": (PrintType == '0' ? '' : PrintType)
          , "Colour": (Colour == '0' ? '' : Colour)
          , "Quality": (QualitySizeId == '0' ? '' : QualitySize)
          , "Width": (Width == '0' ? '' : Width)
          , "OrderQty": OrderedQty
          , "Vendor": Vendor
          , "Process": (Process == "0" ? "" : Process)
          , "WithFab": WithFab
          , "UOM": (UOM == "0" ? "" : UOM)
          , "Remarks": Remarks
          , "FabricId": ItemId
          , "PrintId": PrintTypeId
          , "ColourId": ColourId
          , "QualityId": QualitySizeId
          , "VendorId": VendorId
          , "UOMId": UOMId
          , "DelFlag": 0
          , "ReqId": 0
          , "PO_Qty": 0
          , "ThreadType": ThreadType
        }
    }


    var Reccount = 0;
    jQuery("#TblRequisition").jqGrid("clearGridData");
    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#TblRequisition").jqGrid('addRowData', Reccount, GridJdata[i]);

        var RowColor = $('#TblRequisition').jqGrid('getCell', Reccount, 'DelFlag');
        if (RowColor == 1)
            $('#TblRequisition').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');

    }

}
function UpdateCurrRow(CurrRow, DelType) {

    var Process = '', WithFab, UOM = '', UOMId = 0, Vendor = '', VendorId = 0
           , Width = '', QualitySize = '', QualitySizeId = 0, Colour = '', ColourId = 0, PrintType = ''
           , PrintTypeId = 0, Item = '', ItemId = 0, Merchandiser = '', MerchandiserId = 0, POFrom = '', Key_Number = ''
           , Style = '', StyleId = 0, Buyer = '', BuyerId = 0, OrderedQty = 0, Remarks = '';

    OrderedQty = $('#TxtQtyTobeOrder').val();
    Buyer = GetText('DvBuyer');
    BuyerId = GetValue('DvBuyer');
    Style = GetText('DvStyle');
    StyleId = GetValue('DvStyle');
    Key_Number = GetText('DvKeyNumber');
    POFrom = GetText('DvPOFrom');
    Merchandiser = GetText('DvMerchandiser');
    MerchandiserId = GetValue('DvMerchandiser');
    Item = GetText('DvItem');
    ItemId = GetValue('DvItem');
    PrintType = GetText('DvPrintType');
    PrintTypeId = GetValue('DvPrintType');
    Colour = GetText('DvColour');
    ColourId = GetValue('DvColour');
    QualitySize = GetText('DvQualitySize');
    QualitySizeId = GetValue('DvQualitySize');
    Width = GetInputText('DvWidth');
    Vendor = GetText('DvVendor');
    VendorId = GetValue('DvVendor');
    Process = GetText('DvProcessWithFab');
    if (Process == "" || Process == "0")
        Process = 'Process';

    WithFab = GetText('DvWithFab');
    UOM = GetText('DvUOM');
    UOMId = GetValue('DvUOM');
    Remarks = $('#TxtRemark').val();
    var DelFlag = 0;

    if (DelType == 1 || OrderedQty == 0) {

        if ($('#BtnDelete').val() == 'Delete') {
            DelFlag = 1;
            $('#TblRequisition').find('#' + CurrRow).css('text-decoration', 'line-through').css('color', 'red');
            $('#TblRequisition').jqGrid('setCell', CurrRow, 'DelFlag', DelFlag)
        }
        else {
            DelFlag = 0;
            $('#TblRequisition').find('#' + CurrRow).css('text-decoration', '').css('color', '');
            $('#TblRequisition').jqGrid('setCell', CurrRow, 'DelFlag', DelFlag);
        }
    }

    if (DelType == 0) {

        $('#TblRequisition').jqGrid('setCell', CurrRow, 'Fabric', Item)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'Print', PrintType)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'Colour', (Colour == '0' ? '' : Colour))
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'Quality', (QualitySizeId == '0' ? '' : QualitySize))
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'Width', (Width == '0' ? '' : Width))
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'OrderQty', OrderedQty)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'Vendor', (Vendor == '0' ? '' : Vendor))
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'Process', Process)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'WithFab', WithFab)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'UOM', (UOM == '0' ? '' : UOM))
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'Remarks', Remarks)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'FabricId', ItemId)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'PrintId', PrintTypeId)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'ColourId', ColourId)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'QualityId', QualitySizeId)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'VendorId', VendorId)
        $('#TblRequisition').jqGrid('setCell', CurrRow, 'UOMId', UOMId)
    }



}
function GetGridSummaryDataForSave() {
    var idDetails = jQuery("#TblRequisition").getDataIDs();
    var GridJdata = new Array();
    var ArrIndex = 0;
    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {
            GridJdata[ArrIndex] = {

                "Fabric": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Fabric')
                , "Print": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Print')
                , "Colour": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Colour')
                , "Quality": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Quality')
                , "Width": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Width')
                , "OrderQty": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'OrderQty')
                , "Vendor": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Vendor')
                , "Process": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Process')
                , "WithFab": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'WithFab')
                , "UOM": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'UOM')
                , "Remarks": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'Remarks')
                , "FabricId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'FabricId')
                , "PrintId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'ColourId')
                , "QualityId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'QualityId')
                , "VendorId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'VendorId')
                , "UOMId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'UOMId')
                , "ReqId": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'ReqId')
                , "DelFlag": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'DelFlag')
                , "ThreadType": $('#TblRequisition').jqGrid('getCell', idDetails[j], 'ThreadType')

            }
            ArrIndex += 1;
        }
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
    var MatType = $("#HMatType").val();
    var ItemName = "Fabric";
    var PritnTypeName = "Print";
    var QualitySizeName = "Quality";

    if (MatType == "A") {
        ItemName = 'Accessory';
        PritnTypeName = 'Type';
        QualitySizeName = 'Size';
    }


    $('#TblReqOpen').jqGrid('GridUnload');
    $("#TblReqOpen").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['', 'Req#', 'Req Date', 'Buyer', 'Style', 'Key Number', ItemName],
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
    });

}
function ChkSelect(cellvalue, options, rowObject) {
    return '<input type="radio" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
}
function BindOpenGrid() {
    var MatType = $("#HMatType").val();
    var ItemName = "Fabric";
    var PritnTypeName = "Print";
    var QualitySizeName = "Quality";

    if (MatType == "A") {
        ItemName = 'Accessory';
        PritnTypeName = 'Type';
        QualitySizeName = 'Size';
    }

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
        colNames: ['', 'Req#', 'Req_date', 'Buyer', 'Style', 'Key Number', ItemName, '', '', '', '', '', ''],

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


        ],

        rowNum: 50,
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
function BindGrid(ReqNo) {
    var ColHide = false;
    var ColWidthHide = false;
    var MatType = $("#HMatType").val();
    var ItemName = "Fabric";
    var PritnTypeName = "Print";
    var QualitySizeName = "Quality";

    if (MatType == "A") {
        ItemName = 'Accessory';
        PritnTypeName = 'Type';
        QualitySizeName = 'Size';
        ColWidthHide = true;
    }


    var SelPurchaseType = '';
    if ($("#DvPurchaseType").jqxComboBox('getSelectedItem') != null) {
        SelPurchaseType = $("#DvPurchaseType").jqxComboBox('val');
    }
    if (SelPurchaseType == 2)
        ColHide = true;

    var Compcode = $("#HCompcode").val();
    var UserId = $("#HUserId").val();
    //  var ReqNo = $("#TxtSearchReqEdit").val().trim();
    var MatType = $("#HMatType").val();
    var StyleNo = $("#TxtSearchReqStyle").val().trim();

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
        postData: {
            Compcode: Compcode, UserId: UserId, ReqNo: ReqNo, Bind: 1, MatType: MatType, StyleNo: StyleNo
        },

        colNames: [ItemName, PritnTypeName, 'Colour', QualitySizeName, 'Width', 'Qty to be Order', 'Vendor',
                  'Process', 'With Fab', 'UOM', 'Remark',
                  '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60, },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60, },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
                    { name: 'Width', index: 'Width', align: 'left', width: 60, hidden: ColWidthHide },
                    { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 40 },
                    { name: 'Vendor', index: 'Vendor', align: 'left', width: 40, hidden: ColHide },
                    { name: 'Process', index: 'Process', align: 'left', width: 40 },
                    { name: 'WithFab', index: 'WithFab', align: 'left', width: 40 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 40 },
                    { name: 'Remarks', index: 'Remarks', align: 'left', width: 40 },

                    { name: 'FabricId', index: 'FabricId', align: 'left', hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'left', hidden: true },
                    { name: 'ColourId', index: 'ColourId', align: 'left', hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'left', hidden: true },
                    { name: 'VendorId', index: 'VendorId', align: 'left', hidden: true },
                    { name: 'UOMId', index: 'UOMId', align: 'left', hidden: true },
                    { name: 'Edit', index: 'Edit', align: 'left', width: 20, formatter: LnkEdit },
                    { name: 'ReqId', index: 'ReqId', align: 'left', hidden: true },
                    { name: 'DelFlag', index: 'DelFlag', align: 'left', hidden: true },
                    { name: 'PO_Qty', index: 'PO_Qty', align: 'left', hidden: true },
                    { name: 'ThreadType', index: 'ThreadType', align: 'left', hidden: true },

        ],

        height: 250,
        width: 1000,
        rowNum: 40000,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {
            var idDetails = jQuery("#TblRequisition").getDataIDs();
            $('#BtnCopyRow').show();
            $('#BtnAddMore').show();

            if (idDetails.length > 0) {
                for (var j = 0; j < idDetails.length; j++) {
                    var PO_Qty = $('#TblRequisition').jqGrid('getCell', idDetails[j], 'PO_Qty');
                    if (parseFloat(PO_Qty) > 0) {
                        $("#DvPOFrom").jqxComboBox({ disabled: true });
                        $("#DvDelAt").jqxComboBox({ disabled: true });
                        $("#DvBuyer").jqxComboBox({ disabled: true });
                        $("#DvStyle").jqxComboBox({ disabled: true });
                        $("#DvKeyNumber").jqxComboBox({ disabled: true });
                        $("#DvPOCoordinator").jqxComboBox({ disabled: true });
                        $("#DvMerchandiser").jqxComboBox({ disabled: true });
                        $('#TxtBigRemarks').prop('disabled', true);
                        $('#ChkEditReq').prop('disabled', true);
                        $('#BtnCopyRow').hide();
                        $('#BtnAddMore').hide();
                        POQtyFound = 1;
                        break;

                    }
                }
            }

        },
        onSelectRow: function (ids, e) {
            var Mode = $("#HMode").val();
            $('#HCurrSelRow').val(ids);
            if (Mode == 0) {
                $('#BtnDelete').show();

            }
            else {
                if (POQtyFound == 0)
                    $('#BtnCopyRow').show();
            }


            $("#DvOrderDetail").slideDown();
            $("#cb2").prop('checked', true);


            var RowColor = $('#TblRequisition').jqGrid('getCell', ids, 'DelFlag');
            if (RowColor == 1)
                $('#BtnDelete').val('Undo');
            else
                $('#BtnDelete').val('Delete');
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
function BindEditableFiedls(Req_No) {
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindEditableFields",
        contentType: "application/json; charset=utf-8",
        data: { Req_No: JSON.stringify(Req_No), Compcode: JSON.stringify(Compcode), MatType: JSON.stringify(MatType) },
        dataType: "json",
        success: function (response) {

            var DataSource = response.d;

            $('#HBuyer').val(DataSource[0].Buyer);
            $('#HStyle').val(DataSource[0].Style);
            $('#HKey_Number').val(DataSource[0].Key_Number);
            $("#DvBuyer").jqxComboBox('val', DataSource[0].Buyer);

            BindPOCoordinator(DataSource[0].POCoordinator);
            $("#DvMerchandiser").jqxComboBox('val', DataSource[0].Merchandiser);
            $('#TxtBigRemarks').val(DataSource[0].BigRemark);
            if (DataSource[0].PO_From != 0)
                $("#DvPOFrom").jqxComboBox('val', DataSource[0].PO_From);
            if (DataSource[0].Del_At != 0)
                $("#DvDelAt").jqxComboBox('val', DataSource[0].Del_At);

            $('input[name="SamplingType"]').prop('checked', false);
            $('input[name="SamplingType"][value="' + DataSource[0].Sample_Type + '"]').prop('checked', true);

            $("#DvFabricType").jqxComboBox('val', DataSource[0].FabricType);
            $("#DvPurchaseType").jqxComboBox('val', DataSource[0].PurchaseType);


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
        $("#TrFabric").hide();
        //  $("#TrAccessory").hide();
        $("#RdFabNormal").prop("checked", true);
    }
    else {
        $("#TrFabric").hide();
        //  $("#TrAccessory").show();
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
            $('#DvPrintBuyer').jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 130, height: 25, placeHolder: 'Buyer ...', searchMode: 'startswithignorecase', autoComplete: true });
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
            $('#DvPrintStyle').jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 130, height: 25, placeHolder: 'Style ...', searchMode: 'startswithignorecase', autoComplete: true });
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
    var StyleIds = $("#DvPrintStyle").jqxComboBox('val');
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
            $('#DvPrintKey_Number').jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 130, height: 25, placeHolder: 'Key Number ...', searchMode: 'startswithignorecase', autoComplete: true });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function PrintStyleWisePrinting() {


    var Compcode = $("#HCompcode").val();
    var BuyerId = $("#DvPrintBuyer").jqxComboBox('val');
    var StyleIds = $("#DvPrintStyle").jqxComboBox('val');
    var Key_Number = $("#DvPrintKey_Number").jqxComboBox('val');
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
                if (this.DataValue != '')
                    PrintReport(this.DataValue);

            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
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
function ValidateSave() {

    var Req_No = $('#TxtReq_No').val().split('-');

    if (parseInt(Req_No[1].trim()) == 0 || Req_No[1].trim() == '00000') {
        alert('Please Defined Series in this Premises !');
        return false;
    }


    var BuyerId = GetValue('DvBuyer');
    var StyleId = GetValue('DvStyle');
    var KeyNumber = GetValue('DvKeyNumber');

    //   alert($("#DvKeyNumber").jqxComboBox('getSelectedItem'));


    // var KeyDropLen = $("#DvKeyNumber").jqxComboBox('getItems').length;


    var POFrom = GetValue('DvPOFrom');
    var DelAt = GetValue('DvDelAt');
    var Merchandiser = GetValue('DvMerchandiser');
    var POCoordinator = GetValue('DvPOCoordinator');

    if (BuyerId == '0' || BuyerId == '') {
        alert('Please Select Buyer !');
        $('#DvBuyer').css('border-color', 'red');
        $("#DvOrderDetail").slideDown();
        $("#cb2").prop('checked', true);
        return false;
    }
    if (StyleId == '0' || StyleId == '') {
        alert('Please Select Style !');
        $('#DvStyle').css('border-color', 'red');
        $("#DvOrderDetail").slideDown();
        $("#cb2").prop('checked', true);
        return false;
    }

    //if (KeyDropLen > 0)
   
    var itemsLen = $("#DvKeyNumber").jqxComboBox('Items').length;
    console.warn(itemsLen);
    if (itemsLen > 0) {
        if (KeyNumber == '0' || KeyNumber == '') {
            alert('Please Select Key Number !');
            $('#DvKeyNumber').css('border-color', 'red');
            $("#DvOrderDetail").slideDown();
            $("#cb2").prop('checked', true);
            return false;
        }
    }

    //if ($("#DvKeyNumber").jqxComboBox('getSelectedItem') != null) {
    //    if (KeyNumber == '0' || KeyNumber == '') {
    //        alert('Please Select Key Number !');
    //        $('#DvKeyNumber').css('border-color', 'red');
    //        $("#DvOrderDetail").slideDown();
    //        $("#cb2").prop('checked', true);
    //        return false;
    //    }
    //}

    if (POFrom == '0' || POFrom == '') {
        alert('Please Select PO From  !');
        $('#DvPOFrom').css('border-color', 'red');
        $("#DvPurchaseDet").slideDown();
        $("#cb1").prop('checked', true);
        return false;
    }

    //if (DelAt == '0' || DelAt == '') {
    //    alert('Please Select Delivery  At.  !');
    //    $('#DvDelAt').css('border-color', 'red');
    //    $("#DvPurchaseDet").slideDown();
    //    $("#cb1").prop('checked', true);
    //    return false;
    //}

    var idDetails = jQuery("#TblRequisition").getDataIDs();

    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {

            var FabricId = $('#TblRequisition').jqGrid('getCell', idDetails[j], 'FabricId');
            var PrintId = $('#TblRequisition').jqGrid('getCell', idDetails[j], 'PrintId');
            var ColourId = $('#TblRequisition').jqGrid('getCell', idDetails[j], 'ColourId');
            var QualityId = $('#TblRequisition').jqGrid('getCell', idDetails[j], 'QualityId');
            var DelFlag = $('#TblRequisition').jqGrid('getCell', idDetails[j], 'DelFlag');

            if (DelFlag == 1)
                continue;

            for (var K = 0; K < idDetails.length; K++) {

                var DelFlag2 = $('#TblRequisition').jqGrid('getCell', idDetails[K], 'DelFlag');

                if (DelFlag2 == 1)
                    continue;

                if (j == K)
                    continue;

                var FabricIdCheck = $('#TblRequisition').jqGrid('getCell', idDetails[K], 'FabricId');
                var PrintIdCheck = $('#TblRequisition').jqGrid('getCell', idDetails[K], 'PrintId');
                var ColourIdCheck = $('#TblRequisition').jqGrid('getCell', idDetails[K], 'ColourId');
                var QualityIdCheck = $('#TblRequisition').jqGrid('getCell', idDetails[K], 'QualityId');


                if (FabricId == FabricIdCheck && PrintId == PrintIdCheck && ColourId == ColourIdCheck && QualityId == QualityIdCheck) {

                    alert('Duplicate Record Found Please Check  !');
                    return false;
                }

            }
        }
    }
    else {
        alert('No Record to save Please add Item !');
        $("#DvRequisitionDet").slideDown();
        $('#BtnAddMore').trigger('click');

        $("#cb3").prop('checked', true);
        $("#DvOrderDetail").slideDown();
        $("#cb2").prop('checked', true);

        return false;
    }

}
function ValidateAdd() {
    var Process = '', WithFab, UOM = '', UOMId = 0, Vendor = '', VendorId = 0
         , Width = 0, QualitySize = '', QualitySizeId = 0, Colour = '', ColourId = 0, PrintType = ''
         , PrintTypeId = 0, Item = '', ItemId = 0, Merchandiser = '', MerchandiserId = 0, POFrom = '', Key_Number = ''
         , Style = '', StyleId = 0, Buyer = '', BuyerId = 0, OrderedQty = 0, FabricType = '';

    OrderedQty = $('#TxtQtyTobeOrder').val();
    Buyer = GetText('DvBuyer');
    BuyerId = GetValue('DvBuyer');
    Style = GetText('DvStyle');
    StyleId = GetValue('DvStyle');
    Key_Number = GetText('DvKeyNumber');
    POFrom = GetText('DvPOFrom');
    Merchandiser = GetText('DvMerchandiser');
    MerchandiserId = GetValue('DvMerchandiser');
    Item = GetText('DvItem');
    ItemId = GetValue('DvItem');
    PrintType = GetText('DvPrintType');
    PrintTypeId = GetValue('DvPrintType');
    Colour = GetText('DvColour');
    ColourId = GetValue('DvColour');
    QualitySize = GetText('DvQualitySize');
    QualitySizeId = GetValue('DvQualitySize');
    Width = GetText('DvWidth');
    Vendor = GetText('DvVendor');
    VendorId = GetValue('DvVendor');
    Process = GetText('DvProcessWithFab');
    WithFab = GetText('DvWithFab');
    UOM = GetText('DvUOM');
    UOMId = GetValue('DvUOM');
    FabricType = GetValue('DvFabricType');

    var MatType = $("#HMatType").val();

    if (ItemId == 0 || ItemId == '') {
        if (MatType == 'F')
            alert('Please select Fabric !');
        else
            alert('Please select Accessory !');

        return false;
    }

    //if (PrintTypeId == 0 || PrintTypeId == '') {
    //    if (MatType = 'F')
    //        alert('Please select Print');
    //    else
    //        alert('Please select Type');
    //}

    //if (ColourId == 0 || ColourId == '') {
    //    alert('Please select Colour !');
    //    return false;
    //}
    if (MatType == 'F') {
        var items = 0, ItemLen = 0;
        items = $("#DvWidth").jqxComboBox('getItems');
        if (typeof items !== 'undefined') {
            ItemLen = items.length;
        }
        if (ItemLen > 0 || (UOMId == 2 || UOMId == 14)) {
            if (Width == "" || Width == "0") {
                alert('Please select width from List !');
                return false;
            }
        }
    }

    if ($('#BtnAddItemGrid').val() == 'Add') {

        if (OrderedQty == 0 || OrderedQty == '') {
            alert('Please Enter Order Qty !');
            return false;
        }
    }

    if (FabricType == 'Process') {
        if (MatType == "F") {
            if (Process == '0' || Process == '') {
                alert('Please select Process !');
                return false;
            }
        }
    }
    if (UOM == '0' || UOM == '') {
        alert('Please select UOM !');
        return false;
    }

}
function CheckManualRequisition() {
    var Req_No = $("#TxtReq_No").val();
    var Req_Date = $("#TxtReqDate").val();
    var ReqType = $("#LblReqno").text();
    var Compcode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Mode = $("#HMode").val();



    $.ajax(
    {
        type: "GET",
        url: URL + "/CheckRequisition",
        contentType: "application/json; charset=utf-8",
        data: { Req_No: JSON.stringify(Req_No), ReqType: JSON.stringify(ReqType), Compcode: JSON.stringify(Compcode), Req_Date: JSON.stringify(Req_Date), MatType: JSON.stringify(MatType) },
        dataType: "json",
        success: function (response) {
            var RetData = response.d;

            var RetArr = RetData.split('$');
            Retval = RetArr[0];

            if (Retval != '') {
                alert(Retval);
                GenerateReqNo();
                CheckReq = false;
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
function ResetPage() {

    var LoginCompCode = $("#HCompcode").val();
    var LoginCompname = $("#HCompName").val();
    var LoginUserName = $("#HUserName").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var SoftUserName = $("#HSoftUser").val();
    var UserId = $("#HUserId").val();

    var PrintRight = $("#HPrintRight").val();
    var SaveRight = $("#HSaveRight").val();

    $('#BtnAddMode').removeClass('btnNew').addClass('ActiveButton');
    $('#BtnModify').removeClass('ActiveButton').addClass('btnNew');
    var MatType = $("#HMatType").val();
    $("#HMode").val(0);

    var compname = $("#HCompanyName").val();
    var CompanyUnit = $("#HCompanyUnit").val();
    var OrderQtyIncRight = $("#HOrderQtyIncRight").val();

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
        $("#LblMainheader").text('Fabric Sampling Requisition');
        $('#CollapseExpad1').text('Fabric Detail');
        $('#LblFabricType').text('Fabric Type');
        $('#DvSamplingType').show();

        $('#LblFabric').text('Fabric');
        $('#LblPrint').text('Print');
        $('#LblQuality').text('Quality');
        $('#LblWidth').show();
        $('#DvWidth').show();

        BindFabric();
        BindPrint();
    }
    else if (MatType == 'A') {
        $("#LblMainheader").text('Accessory Sampling Requisition');
        $('#CollapseExpad1').text('Accessory Detail');
        $('#LblFabricType').text('Accessory Type');
        $('#DvSamplingType').hide();
        $('#LblFabric').text('Accessory');
        $('#LblPrint').text('Type');
        $('#LblQuality').text('Size');
        $('#LblWidth').hide();
        $('#DvWidth').hide();
        BindAccessory();
    }


    BindProcess();

    $("#cb1").prop('checked', true);
    $("#DvPurchaseDet").slideDown();

    $("#cb2").prop('checked', true)
    $("#DvOrderDetail").slideDown();

    $("#cb3").prop('checked', false)
    $("#DvRequisitionDet").slideUp();


    $('#DvBuyer').jqxComboBox('clearSelection');
    $('#DvStyle').jqxComboBox('clearSelection');
    $('#DvKeyNumber').jqxComboBox('clearSelection');
    $('#DvPOFrom').jqxComboBox('clearSelection');
    $('#DvMerchandiser').jqxComboBox('clearSelection');

    $('#DvItem').jqxComboBox('clearSelection');
    $('#DvPrintType').jqxComboBox('clearSelection');
    $('#DvColour').jqxComboBox('clearSelection');
    $('#DvQualitySize').jqxComboBox('clearSelection');
    $('#DvVendor').jqxComboBox('clearSelection');
    $('#DvProcessWithFab').jqxComboBox('clearSelection');
    $('#DvUOM').jqxComboBox('clearSelection');
    $('#DvQualitySize').jqxComboBox('clearSelection');
    $('#DvWidth').jqxComboBox('clearSelection');
    $("#DvPOCoordinator").jqxComboBox('clearSelection');

    $('#TxtReqDate').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");

    $("#DvFabricType").jqxComboBox('val', 'Process');
    $("#DvPurchaseType").jqxComboBox('val', 2);
    $("#DvWithFab").jqxComboBox('val', 0);

    $("#DvFabricType").jqxComboBox({ disabled: false });
    $("#DvPurchaseType").jqxComboBox({ disabled: false });

    $('#DvBuyer').jqxComboBox({ disabled: false });
    $('#DvStyle').jqxComboBox({ disabled: false });
    $('#DvKeyNumber').jqxComboBox({ disabled: false });
    $('#DvPOFrom').jqxComboBox({ disabled: false });
    $('#DvMerchandiser').jqxComboBox({ disabled: false });
    $('#DvPOCoordinator').jqxComboBox({ disabled: false });


    $('#DvAddEditDialog :input').not('.btnNew').not('.btnNew').attr("disabled", false);
    $("#DvItem").jqxComboBox({ disabled: false });
    $("#DvPrintType").jqxComboBox({ disabled: false });
    $("#DvColour").jqxComboBox({ disabled: false });
    $("#DvQualitySize").jqxComboBox({ disabled: false });
    $("#DvProcessWithFab").jqxComboBox({ disabled: false });
    $("#DvWithFab").jqxComboBox({ disabled: false });
    $("#DvUOM").jqxComboBox({ disabled: false });
    $('#TxtQtyTobeOrder').attr("disabled", false);
    $('#DvWidth').attr("disabled", false);
    $('#DvVendor').attr("disabled", false);
    $("#ChkEditReq").prop('disabled', false);
    GenerateReqNo();
    BindBuyer();
    BindColour();


    BindSampleMerchant(UserId);
    BindPOFrom();
    BindUnits();
    BindPOCoordinator(0);
    setTimeout(function () {
        $("#DvProcessWithFab").jqxComboBox('removeItem', 'Grey');
    }, 500);

    BindLocalGrid();
    var mX, mY, isOn = false;
}
function OpenThreadTypePOpup(Rowno) {

    var AccId = GetValue('DvItem');

    var curQty = parseFloat($('#TxtQtyTobeOrder').val().trim() == '' ? '0' : $('#TxtQtyTobeOrder').val());

    if (curQty > 200 && (AccId == 19 || AccId == 20 || AccId == 21)) {

        $("#DialogThreadType").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            width: 'auto',
            title: "Thread Type !",
            beforeClose: function (event, ui) {
                //var ThreadType = $('input[type=radio][name=ThreadType]:checked').val();
                //$('#TblRequisition').jqGrid('setCell', Rowno, 'ThreadType', ThreadType);

            },
            buttons: {
                "Ok": function () {
                    $(this).dialog('close');
                },
            }
        }).css("min-height", "50px").css("height", "auto").css("max-width", "500px").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

    }

}
function GetAllowedMaxQty(Item) {
    var Compcode = $("#HCompcode").val();
    //var Item = $("#DvItem").jqxComboBox('val');
    var MatType = $("#HMatType").val();
    // 
    $.ajax(
    {
        type: "GET",
        url: URL + "/_GetMaxAllowedQty",
        contentType: "application/json; charset=utf-8",
        data: { MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode), Item: JSON.stringify(Item) },
        dataType: "json",
        success: function (response) {
            var sou = response.d;
            $('#HMaxAllowedQty').val(sou);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}