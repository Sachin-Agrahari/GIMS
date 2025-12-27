var URL = "JobberChallanFab.aspx";
var PadsURL = "http://192.168.41.4:84";
PadsURL = "http://localhost:63202";

var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var dfd = jQuery.Deferred();
var Mandate = 0;

$(document).ready(function () {
    // OpenEwayBill("RC25JF2021000017", "GG239");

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
        var Party = GetSelectedValue("Dv_Party");
        if (Party == "0" || Party == "") {
            alert('Please select party !');
            $("#cb2").prop('checked', true);
            return;
        }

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

        var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
        if (idDetails.length == 0) {
            alert('No Record to Save !');
            return;
        }
        var IssueType = $("#HIssueType").val();

        if ($("#btnSave").val() === 'Save') {
            if (ValidateActualChallanDate() == false)
                return;
        }

        if (IssueType != 'DNWO') {
            if (validateSave() == false)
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
        var IssueType = $("#HIssueType").val();

        var ChallanType = $("#DDLIssueTo").find("option:selected").val();
        var Party = GetSelectedValue("Dv_Party");


        if (IssueType != 'DNWO') {
            $('#txtChallanDt').prop('disabled', true);

            if (Party == "0" || Party == "") {
                alert("Please select party .");
                return;
            }

            if (ChallanType == 0 || ChallanType == 1) {
                var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");

                if (ReferenceNo == "0" || ReferenceNo == "") {
                    alert("Please select Challan No. !");
                    return;
                }
            }

            //if (ChallanType == 2 || ChallanType == 3) {
            //    var KeyNumber = GetSelectedItemfromDropDown("Dv_KeyNumber");

            //    if (KeyNumber == "0" || KeyNumber == "") {
            //        alert("Please select Key Number. !");
            //        return;
            //    }
            //}

            var Type = $("#DDLType").igCombo('value');  //$("#DDLType").find('option:selected').text();
            var PurStatus = $("#DDLStatus").igCombo('text');
            var PurchaseType = $("#DDLPurchaseType").igCombo('value');
            var IssueTo = $("#DDLIssueTo").igCombo('text');

            var Party = GetSelectedValue("Dv_Party");
            var Buyer = GetSelectedValue("Dv_Buyer");
            var Style = GetSelectedItemfromDropDown("Dv_Style");
            var Key_Number = GetSelectedItemfromDropDown("Dv_KeyNumber");
            var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");

            var AccIds = GetSelectedItemfromDropDown("Dv_Fabric");
            var Typeids = GetSelectedItemfromDropDown("Dv_Print");
            var Sizeids = GetSelectedItemfromDropDown("Dv_Quality");
            var colourids = GetSelectedItemfromDropDown("Dv_Colour");
            var Process = GetSelectedValue("Dv_Process");

            $('#lblChallanQty').text(0);
            $('#lblChallanValue').text(0);

            //if (IssueType == 'RSFC') {
            //    $('#FirstGrid').hide();
            //    $('#SecondGrid').show();
            //}
            if (IssueType != 'RSFC') {
                BindDetailGrid(11, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, AccIds, Typeids, Sizeids, colourids, Process);
            }

            BindGrid(5, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, AccIds, Typeids, Sizeids, colourids, Process);

        }
        else {


            var NewBuyerid = $("#Dv_Buyer").igCombo('value');
            var NewBuyer = $("#Dv_Buyer").igCombo('text');
            var NewStyleId = $("#Dv_Style").igCombo('value');
            var NewStyle = $("#Dv_Style").igCombo('text');
            var NewKeyNumber = $("#Dv_KeyNumber").igCombo('value');
            var NewFabricId = $("#Dv_Fabric").igCombo('value');
            var NewFabric = $("#Dv_Fabric").igCombo('text');
            var NewPrintId = $("#Dv_Print").igCombo('value');
            var NewPrint = $("#Dv_Print").igCombo('text');
            var NewColourId = $("#Dv_Colour").igCombo('value');
            var NewColour = $("#Dv_Colour").igCombo('text');
            var NewQualityId = $("#Dv_Quality").igCombo('value');
            var NewQuality = $("#Dv_Quality").igCombo('text');
            var NewProcess = $("#Dv_Process").igCombo('text');
            var NewUOMId = $("#Dv_UOM").igCombo('value');
            var NewPO_No = $("#Dv_Reference").igCombo('text');
            var NewUOMId = $("#Dv_UOM").igCombo('value');

            if (NewBuyerid == '' || NewBuyerid == 0) {
                alert('Please select Buyer !');
                return;
            }
            if (NewStyleId == '' || NewStyleId == 0) {
                alert('Please select Style !');
                return;
            }

            if (NewFabricId == '' || NewFabricId == 0) {
                alert('Please select Fabric !');
                return;
            }
            if (NewProcess == '' || NewProcess == 0) {
                alert('Please select Process !');
                return;
            }
            if (NewUOMId == '' || NewUOMId == 0) {
                alert('Please select UOM !');
                return;
            }

            var Reccount = 0;
            if ($('#BtnExecute').val() != 'Update') {
                if (ValidateDuplicateRecord(0) == false) {
                    return;
                }

                var mydata = GetDataForGrid();
                jQuery("#GrdIssueChallan").jqGrid("clearGridData");

                for (var i = 0; i < mydata.length; i++) {
                    Reccount += 1;
                    jQuery("#GrdIssueChallan").jqGrid('addRowData', Reccount, mydata[i]);
                }

                ResetGeneralControl();
                alert('Record added successfully !');
            }
            else {
                var CurrRow = $("#GeneralItem").data('CurRow');
                if (ValidateDuplicateRecord(CurrRow) == false) {
                    return;
                }

                UpdateRecord(CurrRow);
                $("#GeneralItem").dialog('close');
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

        $('#BtnExecute').css('background', '#3498db');
        DeleteChallanLotDetailTempData();
    });

    $("#BtnToBeIssueSave").click(function () {
        var idDetails = jQuery("#GrdPendingToBeIssue").getDataIDs();
        var GridJdata = new Array();

        for (var j = 0; j < idDetails.length; j++) {
            var CurrId = j + 1;

            var IssueRemark = $('#ddlIssueRemark-' + CurrId).find("option:selected").val();

            Arrindex = 0;

            if (IssueRemark != "") {
                GridJdata[Arrindex] = {
                    "Key_Number": $('#GrdPendingToBeIssue').jqGrid('getCell', CurrId, 'Key_Number')
                    , "Remarks": IssueRemark
                }
                Arrindex++;
            }
        }

        $.ajax({
            type: 'POST',
            url: URL + "/ExcludeChallan",
            data: "{GridLotdata:" + JSON.stringify(GridJdata) + " }",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                $('#DVToBeIssueDialog').dialog("close");
                BindGdPendingToBeIssue()
            }
        });
    })

    $("#BtnToBeIssue").click(function () {
        var rowId = $('input[name="ChkB"]:checked').val();
        var BuyerID = $('#GrdPendingToBeIssue').jqGrid('getCell', rowId, 'BuyerID');
        var StyleID = $('#GrdPendingToBeIssue').jqGrid('getCell', rowId, 'StyleID');
        var PurchaseType = $('#GrdPendingToBeIssue').jqGrid('getCell', rowId, 'PurchaseType');
        var Key_Number = $('#GrdPendingToBeIssue').jqGrid('getCell', rowId, 'Key_Number');
        var party = $('#GrdPendingToBeIssue').jqGrid('getCell', rowId, 'Cutparty');
        $("#DDLPurchaseType").igCombo('value', PurchaseType);
        $("#Dv_Party").igCombo('value', party);
        $("#Dv_Buyer").igCombo("value", BuyerID);

        Mandate = 1;

        BindStyle(BuyerID, 0, StyleID)

        BindKeynumber(StyleID, Key_Number, true)
        setTimeout(function () {
            BindCommondDropDown('Dv_Reference', 4, 0, Key_Number, 5);
        }, 1600);


        //  $("#Dv_Reference").igCombo("text", RefNo);
        //  $("#Dv_KeyNumber").igCombo("text", Key_Number);

        $('#DVToBeIssueDialog').dialog("close");

    });

    $("#btnEDIT").click(function () {
        // window.history.pushState('page2', 'Title', '/ExportOrder/Entry/IssueChallan/Accessory/JobberChallan.aspx?Mode=1');
        $('#txtChallanDt').prop('disabled', false);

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
        $("#HPartyType").val('');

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

        $("#Dv_Party").igCombo({ disabled: false });
        $("#DDLStatus").igCombo({ disabled: false });

        DisableEditMode(false);


        ResetControl();

        $("#cb1").prop('checked', true);
        $("#FilterArea").slideDown();
        $("#EntryArea").slideUp();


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
                var Process = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Process');
                var ExtraFlag = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'ExtraFlag');
                var Vendor = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'Vendor');

                $('#DVDeallocation').data('Po_no', Po_no);
                if (ExtraFlag == 'Y')
                    $('#ChkExtra').prop('checked', true);
                else
                    $('#ChkExtra').prop('checked', false);

                $("#DDLType").igCombo('value', Process);

                var status = $('#GrdOpenGrid').jqGrid('getCell', CurrId, 'status');
                $("#DDLStatus").igCombo("text", status);

                ValidateEditMode(Challandt, "");

                if (Recvd_Qty > 0) {
                    alert('Already GRN Made against this challan,so you can`t edit !');
                    return;
                }

                $.when(GetMaterial(1), BindEditableControl(CurrId), AfterResolve(key_number, StyleId, STYLENO, Po_no, RefNo, Vendor)).done(function (res, res1, res2) {
                    $("#DVOpenDialog").dialog('close');
                    setTimeout(function () {
                        $("#Dv_Party").igCombo('value', Vendor);
                    }, 4000);

                });


                break;
            }
        }
        if (check == 0) {
            alert('Please select a record from list ...');
        }
        var IssueType = $("#HIssueType").val();


        $("#cb1").prop('checked', false);
        $("#cb2").prop('checked', true);
        $("#FilterArea").slideUp();
        $("#EntryArea").slideDown();
        if (IssueType != 'DNWO') {
            $('#BtnExecute').hide();
        }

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
    $(document).delegate("#DDLType", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        var Status = $("#DDLStatus").igCombo('value');
        if (Status == 5)
            $("#ddltaxJob").igCombo('value', 'Y');
        else if (Status == 3)
            $("#ddltaxJob").igCombo('value', 'D');
        else
            $("#ddltaxJob").igCombo('value', 'J');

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
    $(document).delegate("#DDLPurchaseType", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        $('#GrdIssueChallan').jqGrid('clearGridData');
        $('#GrdIssueChallanDetail').jqGrid('clearGridData');
        GenerateChallan();
        GetMaterial(1);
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
        var IssueType = $("#HIssueType").val();
        var Party = GetSelectedValue("Dv_Party");

        if ($('#btnSave').val() != 'Update') {
            $('#GrdIssueChallan').jqGrid('clearGridData');
        }

        var CompCode = $("#HCompcode").val();
        var Date = $("#txtChallanDt").val();
        var FormType = "ISSUEF";

        Frm_MasterPartyCheck(CompCode, Party, Date, FormType, "btnSave");


        GetPartyType(0, Party);
        changEvent(1);

        if (IssueType.indexOf('DNWO') > -1) {
            if (Party == "0" || Party == "") {
                $("#FilterArea").slideDown();
                $("#EntryArea").slideUp();
                $("#cb1").prop('checked', true);
                $("#cb2").prop('checked', false);
            }
            else {

                $("#FilterArea").slideUp();
                $("#EntryArea").slideDown();
                $("#cb1").prop('checked', false);
                $("#cb2").prop('checked', true);

            }
            $('#BtnAddMore').css('background', 'red');
        }

    });
    $(document).delegate("#Dv_Reference", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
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
        changEvent(5);
    });
    $(document).delegate("#Dv_Buyer", "igcombodropdownclosed", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $(document).delegate("#Dv_Style", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        changEvent(3);
        var items = $("#Dv_KeyNumber").igCombo('selectedItems');
        if (items != null)
            return;

        if (items == null) {
            changEvent(5);

        }
    });
    $(document).delegate("#Dv_KeyNumber", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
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
        if (ChallanType == 2 || ChallanType == 3)
            changEvent(5);
        else
            changEvent(4);
    });
    $(document).delegate("#Dv_Fabric", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        changEvent(6);
    });
    $(document).delegate("#Dv_Print", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        changEvent(7);
    });
    $(document).delegate("#Dv_Quality", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        changEvent(9);
    });
    $(document).delegate("#Dv_Colour", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
        changEvent(8);
    });
    $(document).delegate("#Dv_Process", "igcomboselectionchanged", function (evt, ui) {
        $('#BtnExecute').css('background', 'red');
    });
    $('#txtChallanDt').change(function () {
        GenerateChallan();
        ValidateChallan();

    });
    $('#txtHSNCode').keydown(function (e) {
        if (e.keyCode == 113) {

            var CurrRow = $("#DvRate").data('CurrRowId');

            var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
            var StyleId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId');
            var FabID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID');
            var PrintID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID');
            var QualityID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID');
            var ColorID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID');

            BindHSNHelp(StyleId, FabID, PrintID, ColorID, QualityID);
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
    $('#BtnAddMore').click(function () {
        var Party = GetSelectedValue("Dv_Party");

        if (Party == "0" || Party == "") {
            $('#txtChallanDt').prop('disabled', true);
            alert("Please select party .");
            return;
        }

        ResetGeneralControl();
        $('#BtnExecute').val('Add');

        $("#GeneralItem").dialog({
            autoOpen: true,
            modal: true,
            show: 'blind',
            hide: 'blind',
            height: 220,
            width: 1000,
            title: "Add item...",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "14px").css("font-family", "Calibri");

    });
    $("#Dv_UOM input").keyup(function (e) {
        $('#BtnExecute').focus();
    });
    BindMultiPartyApi("DvSupplier", 2, { width: 430, height: 28, dropDownHeight: 500, placeHolder: "Select Suplier" });
    $('#BtnAaddLot').click(function () {
        var AllGriddata = GetGridValue(0);
        var IdI = 1;
        jQuery("#GrdLotEntry").jqGrid("clearGridData");
        for (var i = 0; i <= AllGriddata.length; i++) {
            jQuery("#GrdLotEntry").jqGrid('addRowData', i + IdI, AllGriddata[i]);
        }

    });
    $('#Btn_deallocate').click(function () {

        var Compcode = $("#HCompcode").val();
        var Username = $("#HUsername").val();
        var ChallanNo = $("#LblChallanNo").text();

        var PO_No = $("#DVDeallocation").data('PO_No');
        var FabricId = $("#DVDeallocation").data('Fabric');
        var PrintId = $("#DVDeallocation").data('Print');
        var ColourId = $("#DVDeallocation").data('Colour');
        var QualityId = $("#DVDeallocation").data('Quality');
        var Process = $("#DVDeallocation").data('Process');
        var UOM = $("#DVDeallocation").data('UOM');
        var Import = $("#DDLPurchaseType").igCombo('value');

        var BuyerId = $("#DVDeallocation").data('BuyerId');
        var StyleId = $("#DVDeallocation").data('Style');
        var Key_number = $("#DVDeallocation").data('Key_Number');
        var PO_id = $("#DVDeallocation").data('PO_id');

        var Issue_Id = $("#DVDeallocation").data('Issue_Id');
        var PO_Fab_Issue_Id = $("#DVDeallocation").data('PO_Fab_Issue_Id');
        var CurrQty = parseFloat($("#DVDeallocation").data('CurrQty').trim() == '' ? 0 : $("#DVDeallocation").data('CurrQty'));
        var DQty = parseFloat($('#TxtDealloactedQty').val().trim() == '' ? 0 : $('#TxtDealloactedQty').val());

        var UniqueName = $("#DVDeallocation").data('UniqueName');
        var AgainstItem = $("#DVDeallocation").data('AgainstItem');


        if (DQty == 0) {
            alert('Please enter Deallocated Qty !');
            return;
        }

        if (DQty > CurrQty) {
            alert('Can`t enter more than Currrent Qty  !');
            return;
        }

        $("#DvDeallocateConfirm").dialog({
            title: "Warning !",
            width: 200,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Yes": function () {
                    $("#btnSave").hide();
                    $(this).dialog("close");
                    $('#DVDeallocation').dialog("close");

                    $.ajax({
                        type: 'POST',
                        url: URL + "/DeallocateQty",
                        data: "{Compcode:" + JSON.stringify(Compcode) + ",Username:" + JSON.stringify(Username) +
                            ",ChallanNo:" + JSON.stringify(ChallanNo) + ",PO_No:" + JSON.stringify(PO_No) +
                            ",FabricId:" + JSON.stringify(FabricId) + ",PrintId:" + JSON.stringify(PrintId) +
                            ",ColourId:" + JSON.stringify(ColourId) + ",QualityId:" + JSON.stringify(QualityId) +
                            ",Process:" + JSON.stringify(Process) + ",UOM:" + JSON.stringify(UOM) + ",Import:" + JSON.stringify(Import) +
                            ",BuyerId:" + JSON.stringify(BuyerId) + ",StyleId:" + JSON.stringify(StyleId) + ",Key_number:" + JSON.stringify(Key_number) +
                            ",Issue_Id:" + JSON.stringify(Issue_Id) + ",PO_Fab_Issue_Id:" + JSON.stringify(PO_Fab_Issue_Id) + ",CurrQty:" + JSON.stringify(CurrQty) +
                            ",DQty:" + JSON.stringify(DQty) + ",PO_id:" + JSON.stringify(PO_id) + ",UniqueName:" + JSON.stringify(UniqueName) + ",AgainstItem:" + JSON.stringify(AgainstItem) +

                            "}",
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        success: function (response) {
                            if (parseInt(response.d) > 0) {
                                alert('Record saved successfully !');
                                RebindGrid();
                            }
                            else {
                                alert('Something Wrong Try again later !');
                            }
                        }
                    });


                },
                "No": function () {
                    $(this).dialog("close");

                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");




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


});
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


function BindGdPendingToBeIssue() {

    var Compcode = $("#HCompcode").val();
    var Knits_Flag = $("#HKnits_Flag").val();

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
            Compcode: Compcode, Knits_Flag: Knits_Flag
        },
        colNames: ['', 'Party', 'Buyer', 'Key Number', 'StyleNo','Final Ship Date', 'Item', 'Process', 'Bal To Be Issue', '', '', '', '', '', ''],
        colModel: [
            { name: 'Chk', index: 'Chk', align: 'left', width: 15, search: false, formatter: CheckBoxRow },
            { name: 'party', index: 'party', align: 'left', width: 120 },
            { name: 'Buyer_Name', index: 'Buyer_Name', align: 'left', width: 100 },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 55 },
            { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 80 },
            { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'left', width: 80 },
            { name: 'Item', index: 'Item', align: 'Fab_Acc_Process', width: 160 },
            { name: 'Fab_Acc_Process', index: 'UOM_Name', align: 'left', width: 40 },
            { name: 'ToBeIssue', index: 'ToBeIssue', align: 'right', width: 50 },

            { name: 'StyleID', index: 'StyleID', align: 'right', width: 40, hidden: true },
            { name: 'Cutparty', index: 'Cutparty', align: 'right', width: 40, hidden: true },
            { name: 'BuyerID', index: 'BuyerID', align: 'right', width: 40, hidden: true },
            { name: 'PurchaseType', index: 'PurchaseType', align: 'right', width: 40, hidden: true },
            { name: 'ShippedStatus', index: 'ShippedStatus', align: 'right', width: 40, hidden: true },
            { name: 'ddlIssueRemark', index: 'ddlIssueRemark', align: 'left', width: 100, search: false, formatter: ddlIssueRemark }
        ],
        //pager: '#GrdIssueChallanpaging',
        height: 280,
        width: 900,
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
                    width: 1020,
                    height: 400,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    position: ['center', 'center'],
                    close: function () {


                        var startTime = '09:30 AM';
                        var endTime = '18:00 PM';

                        var curr_time = getval();
                        if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime)) {

                            Mandate = 1;
                            $("#Dv_Style").igCombo({ disabled: true });
                            $("#Dv_KeyNumber").igCombo({ disabled: true });
                        }


                        //$(this).dialog('destroy');

                        //var startTime = '11:59 AM';
                        //var endTime = '18:00 PM';

                        //var curr_time = getval();
                        //if (get24Hr(curr_time) > get24Hr(startTime) && get24Hr(curr_time) < get24Hr(endTime)) {

                        //    //var CntCheckIssue = 0;
                        //    //for (var j = 0; j < idDetails.length; j++) {
                        //    //    var CurrRow = idDetails[j];

                        //    //    if ($("#Chk" + CurrRow).is(':checked') == true) {
                        //    //        CntCheckIssue++;
                        //    //    }
                        //    //}


                        //    if (CloseWindow == 0) {
                        //        PopupWindow = 1;
                        //        BindGdPendingToBeIssueFix();
                        //    }
                        //    CloseWindow = 0;
                        //}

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

    BuyerOrderLeftOverClosingPopup(0);
   // var dv_fabricGD = $('#ifrmLeftOver').contents().jQuery.find("#leftOver_fabric_grid");
    //alert(dv_fabricGD.getDataIDs().length);

}

function BuyerOrderLeftOverClosingPopup(shipedonly) {
    var page = "/BuyerOrder/BuyerOrderLeftOverClosingDashboard?ShippedOnly=" + shipedonly;

   // var $dialog = $('<div id="dialog-leftOverModal1"></div>')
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
function CheckBoxRow(cellvalue, options, rowObject) {
    var ClassName = "ChkClass";
    //if (BuyerID != rowObject.BuyerID || PartyId != rowObject.PartyId) {
    //    BuyerID = rowObject.BuyerID; onChange="ChangeCheckBOX(\'' + ClassName + '\',\'' + options.rowId + '\')"
    //    PartyId = rowObject.PartyId;
    //    Rcount++;
    //}
    //ClassName = "ChkClass" + Rcount;
    var str = '<input id="Chk' + options.rowId + '"  type="radio" value="' + options.rowId + '"   name="ChkB" class="' + ClassName + '" />';
    return str;
}

function ddlIssueRemark(cellvalue, options, rowObject) {
    var ClassName = "ChkClass",dis="";
    //if (BuyerID != rowObject.BuyerID || PartyId != rowObject.PartyId) {
    //    BuyerID = rowObject.BuyerID; onChange="ChangeCheckBOX(\'' + ClassName + '\',\'' + options.rowId + '\')"
    //    PartyId = rowObject.PartyId;
    //    Rcount++;
    //}
    //ClassName = "ChkClass" + Rcount;
    if (rowObject.ShippedStatus == 1)
        dis = "disabled";
    var str = '<select id="ddlIssueRemark-' + options.rowId + '" ' + dis+' > <option value=""> </option> <option value="Not Required">Not Required</option>   </select>';
    return str;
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

function OnLoadCallEditMethod(Compcode, Mattype, Company, Factory, Username, Compname, Mode, DaysRight, SPLITGRN, TRANSFERSTOCK
    , ChallanType, DELPER, Knits_Flag, IssueType, ProdSTOCK, Deallocate, EwayBillGen, EwayBillPrint, EwayBillCancel) {
    $('#HEwayPrint').val(EwayBillPrint);
    $('#HEwaycancel').val(EwayBillCancel);
    $('#HEwayBillGen').val(EwayBillGen);

    $('#btnEwayBill').hide();
    UpdateURL();
    var OldTIle = $('title').text();
    var Count = 0;
    setInterval(function () {
        var dt = new Date();
        var time = dt.getHours() + ":" + dt.getMinutes() + ":" + dt.getSeconds();
        var NewTile = OldTIle + ' (' + Count + ')'
        $('title').text(NewTile);
        Count += 1

    }, (1000 * 60));

    $('#DDLStatus').html('');
    $('#DDLPurchaseStatusEdit').html('');
    var NewIsssueType = IssueType;

    if (IssueType.indexOf('CUT') > -1)
        NewIsssueType = 'CUT & WASTE';
    else if (IssueType.indexOf('CPL') > -1)
        NewIsssueType = 'EXCESS CPL/SHRINKAGE';
    else if (IssueType.indexOf('FRJ') > -1)
        NewIsssueType = 'FABRIC REJECT';
    else if (IssueType.indexOf('PRT') > -1)
        NewIsssueType = 'PART CHANGE';
    else if (IssueType.indexOf('BuyerLIB') > -1)
        NewIsssueType = 'LIABILITY';
    else if (IssueType.indexOf('DNWO') > -1) {
        NewIsssueType = 'Debit Note/Write Off';
        $("#Dv_UOM").igCombo({ width: 70, height: 28, enableClearButton: false, mode: "dropdown", locale: { placeHolder: "Select UOM" } });
        $('#BtnExecute').val('Add Item');
        BindUOM();
        $('#BtnAddMore').show();
        $('#BtnRemarks').css("width", "80px");
        $('#BtnExecute').css("width", "100px");
        $('#GeneralItem').hide();
        var FFF1 = $('#TR1TD1').html();
        var FFF2 = $('#TR1TD2').html();
        var FFF3 = $('#TR1TD3').html();
        var FFF4 = $('#TR1TD4').html();

        $('#TR1TD1').attr('colspan', 2);

        $('#TR1TD1').html(FFF4);

        $('#TR1TD2').html(FFF1)
        $('#TR1TD3').html(FFF2)
        $('#TR1TD4').html(FFF3)


        // $('#Tr1').replace($('#TR1TD1').html(), $('#TR1TD3').html());
        //  $('#TR1TD3').replace(FFF);

        //  $('#Tr1').empty();
        //  $('#Tr1').append(FFF3).append(FFF1).append(FFF2);

        var row1 = $('#Tr1');
        var row2 = $('#Tr2');
        row1.detach();
        row2.detach();


        $('#TblPopup').append(row1);
        $('#TblPopup').append(row2);


        $('#DvChallanType').hide();
        $('#DvTaxJob').hide();
        $('#txtEwayBillNo').hide();
    }
    else if (IssueType.indexOf('RSFC') > -1)
        NewIsssueType = 'Return to Store From Cutting';



    var Headtext = $('#LblMainHeading').text();
    if (Headtext.length < 40)
        $('#LblMainHeading').css('font-size', '20px');
    else if (Headtext.length > 50 && Headtext.length > 60)
        $('#LblMainHeading').css('font-size', '16px');


    if (ChallanType == 0) {
        if (Knits_Flag == 'N')
            $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan Against PO ( WOVEN )');
        else
            $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan Against PO ( KNITS )');

        $('#lblExtra').show();
        $('#DDLStatus').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLStatus').append($("<option></option>").attr("value", "2").text("Reprocessing"));
        $('#DDLStatus').append($("<option></option>").attr("value", "3").text("Reject"));
        $('#DDLStatus').append($("<option></option>").attr("value", "5").text("Debit Note"));

        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "2").text("Reprocessing"));
        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "3").text("Reject"));
        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "5").text("Debit Note"));
    }
    else if (ChallanType == 1) {
        if (Knits_Flag == 'N')
            $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan Against Jobber ( WOVEN )');
        else
            $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan Against Jobber ( KNITS )');

        $('#lblExtra').show();
        $('#DDLStatus').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLStatus').append($("<option></option>").attr("value", "4").text("Inter Transfer"));

        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "4").text("Inter Transfer"));

    }
    else if (ChallanType == 2) {
        if (Knits_Flag == 'N')
            $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan Against General ( WOVEN )');
        else
            $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan Against General ( KNITS )');

        if (IssueType.indexOf('DNWO') > -1) {
            $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan');
            $('#DDLStatus').append($("<option></option>").attr("value", "6").text("A/C Credit Note"));
            $('#DDLStatus').append($("<option></option>").attr("value", "7").text("A/C Debit Note"));
            $('#DDLStatus').append($("<option></option>").attr("value", "8").text("A/C Write(Cr.) Off"));
            $('#DDLStatus').append($("<option></option>").attr("value", "9").text("A/C Write(Dr.) Off"));

            $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "6").text("A/C Credit Note"));
            $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "7").text("A/C Debit Note"));
            $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "8").text("A/C Write(Cr.) Off"));
            $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "9").text("A/C Write(Dr.) Off"));

        }
        else {
            $('#DDLStatus').append($("<option></option>").attr("value", "0").text("Fresh"));
            $('#DDLStatus').append($("<option></option>").attr("value", "4").text("Inter Transfer"));
            $('#DDLStatus').append($("<option></option>").attr("value", "5").text("Debit Note"));

            $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "0").text("Fresh"));
            $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "4").text("Inter Transfer"));
            $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "5").text("Debit Note"));
        }
    }
    else if (ChallanType == 3) {
        if (IssueType.indexOf('RSFC') > -1) {
            if (Knits_Flag == 'N')
                $('#LblMainHeading').text(NewIsssueType + '');
            else
                $('#LblMainHeading').text(NewIsssueType + '');
        }
        else {
            if (Knits_Flag == 'N')
                $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan Against Other ( WOVEN )');
            else
                $('#LblMainHeading').text(NewIsssueType + ' Fabric Issue Challan Against Other ( KNITS ) ');
        }
        $('#DDLStatus').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLStatus').append($("<option></option>").attr("value", "4").text("Inter Transfer"));
        $('#DDLStatus').append($("<option></option>").attr("value", "5").text("Debit Note"));

        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "0").text("Fresh"));
        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "4").text("Inter Transfer"));
        $('#DDLPurchaseStatusEdit').append($("<option></option>").attr("value", "5").text("Debit Note"));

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
    $("#HKnits_Flag").val(Knits_Flag);
    $("#HIssueType").val(IssueType);
    $("#HDeallocate").val(Deallocate);

    if (ChallanType == 1)
        BindGdPendingToBeIssue();

    $("#DDLIssueTo").val(ChallanType).find("option:selected");
    $("#DDLType").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
    $("#DDLStatus").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
    $("#DDLIssueTo").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
    $("#ddlChallanType").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
    $("#ddltaxJob").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
    $("#DDLIssueTo").igCombo({ disabled: true });
    //  $("#DDLIssueTo").igCombo('value', ChallanType);


    BindMultiPartyApi("Dv_Buyer", 1, { width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });
    $(document).delegate("#Dv_Buyer", "igcombodropdownclosed", function (evt, ui) {
        changEvent(2);
    });
    $(document).delegate("#DDLType", "igcomboselectionchanged", function (evt, ui) {
        GenerateChallan();
    });

    var jsonData = [
        { DataValue: "", DataId: 0 }
    ]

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

    $("#Dv_Party").igCombo({ width: 357, height: 28, locale: { placeHolder: "Select Party" } });
    $("#Dv_Style").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Style" } });
    $("#Dv_KeyNumber").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select KeyNumber" } });
    $("#Dv_Fabric").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Fabric" } });
    $("#Dv_Print").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Print" } });
    $("#Dv_Quality").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Quality" } });
    $("#Dv_Colour").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Colour" } });
    $("#Dv_Process").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Process" } });
    $("#Dv_Reference").igCombo({ width: 316, height: 28, locale: { placeHolder: "Select Reference" } });
    $("#DDLFabricTypeEdit").igCombo({ width: 140, height: 28, enableClearButton: false, mode: "dropdown", locale: { placeHolder: "Select Type" } });
    $("#DDLPurchaseTypeEdit").igCombo({ width: 140, height: 28, enableClearButton: false, mode: "dropdown", locale: { placeHolder: "Purchase Type" } });
    $("#DDLPurchaseStatusEdit").igCombo({ width: 140, height: 28, enableClearButton: false, mode: "dropdown", locale: { placeHolder: "Purchase Status" } });
    $(document).delegate("#Dv_Reference", "igcombodropdownclosing", function (evt, ui) {
        changEvent(5);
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
            // beforeShowDay: function (date) {
            //   var day = date.getDay();
            //   return [day != 0, ''];
            //}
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

    if ((ChallanType == 2 && IssueType.indexOf('DNWO') == -1) || ChallanType == 3)
        $('#Dv_Reference').hide();

    BindLocalGrid();

    if (IssueType.indexOf('DNWO') > -1) {
        GetMaterial(6);
        GetMaterial(7);
        GetMaterial(8);
        GetMaterial(9);
        GetMaterial(10);
    }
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

    var DNWOHide = false;
    var DNWOPOHide = true;
    var IssueType = $("#HIssueType").val();
    if (IssueType == 'DNWO') {
        DNWOHide = true;
        DNWOPOHide = false;
    }

    $('#GrdIssueChallan').jqGrid('GridUnload');
    $("#GrdIssueChallan").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Against Item', 'Buyer', 'StyleNo', 'Key #', 'PO#', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'UOM', 'Total<br/>Required', 'Already<br/> Issue'
            , 'Qty to <br/> be Issue', 'Width', 'L-Size', 'In Stock', 'Current <br/>Issue', 'Remarks', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

            { name: 'AgainstItem', index: 'AgainstItem', align: 'left', width: 120, hidden: AgainstItemHide },
            { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 80 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 80 },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 60 },
            { name: 'Po_no', index: 'Po_no', align: 'left', width: 80, hidden: DNWOPOHide },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 41 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 30 },
            { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 60, formatter: 'number', hidden: DNWOHide },
            { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 60, formatter: 'number', hidden: DNWOHide },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 60, formatter: 'number', hidden: DNWOHide },
            { name: 'Width', index: 'Width', align: 'center', width: 30, formatter: TxtWidth },
            { name: 'L_Size', index: 'L_Size', align: 'center', width: 30, formatter: TxtL_Size },

            { name: 'GrnBalQty', index: 'GrnBalQty', align: 'right', width: 60, formatter: 'number', hidden: DNWOHide },
            { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 60, formatter: TxtCurrentIssue },
            { name: 'Remark', index: 'Remark', align: 'center', width: 50, formatter: TxtRemarks },
            { name: 'FabID', index: 'FabID', align: 'right', width: 40, hidden: true },
            { name: 'PrintID', index: 'PrintID', align: 'right', width: 40, hidden: true },
            { name: 'QualityID', index: 'QualityID', align: 'right', width: 40, hidden: true },
            { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },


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
            { name: 'PO_Fab_Issue_Id', index: 'PO_Fab_Issue_Id', align: 'right', width: 40, hidden: true },
            { name: 'UniqueName', index: 'UniqueName', align: 'right', width: 40, hidden: true },
            { name: 'IssueID', index: 'IssueID', align: 'right', width: 40, hidden: true },
            { name: 'Edp_Number', index: 'Edp_Number', align: 'left', width: 100, hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 30, formatter: ImgLotDetail },
            { name: 'challan_status', index: 'challan_status', align: 'right', width: 40, hidden: true },
            { name: 'Supp_Id', index: 'Supp_Id', align: 'right', width: 40, hidden: true },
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
            getTotalValue(0);
            ReplicateTCS(0);
        },
        ondblClickRow: function (ids, e) {
            SelectAllItemOnClick(ids);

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

function BindStyle(Buyer, Style_type, StyleID) {
    if (Mandate == 1) {
        BindApiMultiStyle("Dv_Style", '', Buyer, 0, 0, { StyleType: Style_type, SelectedValue: StyleID, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", disabled: true, checkboxes: true, selectAll: false });
        $("#Dv_Style").igCombo({ disabled: true });
    }
    else
        BindApiMultiStyle("Dv_Style", '', Buyer, 0, 0, { StyleType: Style_type, SelectedValue: StyleID, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: true, selectAll: false });

}

function BindKeynumber(Style, KeyNumber, checkboxes) {
    if (Mandate == 1) {
        BindMultiKeyNoApi('Dv_KeyNumber', Style, 0, 0, { OrderType: 1, SelectedValue: KeyNumber, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", disabled: true, checkboxes: checkboxes });
        $("#Dv_KeyNumber").igCombo({ disabled: true });
    }
    else
        BindMultiKeyNoApi('Dv_KeyNumber', Style, 0, 0, { OrderType: 1, SelectedValue: KeyNumber, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: checkboxes });
}

function SelectAllItemOnClick(CurrRow) {
    ROwHighLighted(CurrRow);

    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    $("#GeneralItem").data('CurRow', CurrRow);
    var Style_type = 0;
    if (ChallanType == 2 || ChallanType == 3) {
        Style_type = 1;
    }

    var Buyer = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Buyer');
    var StyleId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId');
    var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
    var FabID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID');
    var PrintID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID');
    var ColorID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID');
    var QualityID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID');
    var Process = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process');
    var UOMID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOMID');
    var Po_no = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Po_no');

    GetMaterial(6);
    //BindApiMultiStyle("Dv_Style", '', Buyer, 0, 0, { StyleType: Style_type, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: false, selectAll: false });
    BindStyle(Buyer, Style_type, StyleID)
    $('#Dv_Buyer').igCombo('value', Buyer);
    $('#Dv_Print').igCombo('value', PrintID);
    $('#Dv_Colour').igCombo('value', ColorID);
    $('#Dv_Process').igCombo('text', Process);
    $('#Dv_UOM').igCombo('value', UOMID);


    setTimeout(function () {

        $('#Dv_Fabric').igCombo('value', FabID);

        GetMaterial(9);
        $('#Dv_Style').igCombo('value', StyleId);

        setTimeout(function () {
            // BindMultiKeyNoApi('Dv_KeyNumber', StyleId, 0, 0, { OrderType: 1, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: false });
            BindKeynumber(StyleId, "", false)

            setTimeout(function () {
                $('#Dv_KeyNumber').igCombo('value', Key_Number);
                $('#Dv_Quality').igCombo('value', QualityID);
                if (Po_no == '')
                    $('#Dv_Reference').igCombo('value', ' ');
                else
                    $('#Dv_Reference').igCombo('value', Po_no);

                $("#GeneralItem").dialog({
                    autoOpen: true,
                    modal: true,
                    show: 'blind',
                    hide: 'blind',
                    height: 220,
                    width: 1000,
                    title: "Add item...",
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "14px").css("font-family", "Calibri");

                $('#BtnExecute').val('Update');

            }, 500);
        }, 500);
    }, 1200);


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
    var Type = $("#DDLType").igCombo('value');
    //  var PurchaseType = $("#DDLPurchaseType").igCombo('text');
    var IssueType = $("#HIssueType").val();
    var Mattype = $("#HMatType").val();
    var taxJob = $("#ddltaxJob").igCombo('value');
    var ChallanDate = $("#txtChallanDt").val();
    var Party = GetSelectedValue("Dv_Party");
    var ChallanType = $("#DDLIssueTo").find('option:selected').text();
    var Knits_Flag = $("#HKnits_Flag").val();
    var Status = $("#DDLStatus").igCombo('value');


    $.ajax({
        type: 'POST',
        url: URL + "/GenerateChallanNo",
        data: "{CompCode:" + JSON.stringify(Compcode) + ",Process:" + JSON.stringify(Type) + ",MatType:" + JSON.stringify(Mattype)
            + " ,IssueType:" + JSON.stringify(IssueType) + ",Status:" + JSON.stringify(Status)
            + ",ChallanDate:" + JSON.stringify(ChallanDate) + ",Party:" + JSON.stringify(Party) +
            ",ChallanType:" + JSON.stringify(ChallanType) + ",Knits_Flag:" + JSON.stringify(Knits_Flag) + ",taxJob:" + JSON.stringify(taxJob)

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
    //  $('#DDLPurchaseType').find('option').remove();

    var DDLCtrl = "DDLPurchaseType";

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPurchaseType",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: true,
            success: function (response) {

                var sou = response.d;

                $("#" + DDLCtrl).igCombo({
                    dataSource: sou,
                    width: 150,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 20,
                    textKey: "Purchase_type",
                    valueKey: "id",
                    virtualization: false,
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    filteringType: "local",
                    locale: { placeHolder: ("Select Purchase type"), noMatchFoundText: "Data selection Incorrect" },
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    autoSelectFirstMatch: false,
                    mode: "dropdown",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    }
                });

                setTimeout(function () {
                    //$("#DDLPurchaseType").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });
                    $("#DDLPurchaseType").igCombo('value', '2');

                }, 200);


                //$.each(response.d, function () {
                //    if (this.Purchase_type.trim() == 'LOCAL') {
                //        $('#DDLPurchaseType').append($("<option selected='selected'></option>").attr("value", this.id).text(this.Purchase_type));
                //    }
                //    else {
                //        $('#DDLPurchaseType').append($("<option></option>").attr("value", this.id).text(this.Purchase_type));
                //    }
                //});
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
function BindUOM() {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindUOM",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: true,
            success: function (response) {
                var sou = response.d;

                $("#Dv_UOM").igCombo({
                    dataSource: sou,
                    width: 70,
                    height: 28,
                    dropDownWidth: 150,
                    dropDownHeight: 20,
                    textKey: "PurchaseStatus",
                    valueKey: "id",
                    virtualization: false,
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    filteringType: "local",
                    locale: { placeHolder: ("Select Purchase type"), noMatchFoundText: "Data selection Incorrect" },
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    dropDownOrientation: "bottom",
                    autoSelectFirstMatch: false,
                    mode: "dropdown",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    }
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
    var ProcessType = $("#DDLType").igCombo('value');  //$("#DDLType").find('option:selected').text();
    var FabIds = GetSelectedItemfromDropDown("Dv_Fabric");
    var Printids = GetSelectedItemfromDropDown("Dv_Print");
    var Qualityids = GetSelectedItemfromDropDown("Dv_Quality");
    var colourids = GetSelectedItemfromDropDown("Dv_Colour");
    var Process = GetSelectedItemfromDropDown("Dv_Process");
    var IssueTo = $("#DDLIssueTo").find('option:selected').text();
    var Style = GetSelectedItemfromDropDown("Dv_Style");
    var Key_Number = GetSelectedItemfromDropDown("Dv_KeyNumber");
    var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");
    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var IssueType = $("#HIssueType").val();
    var MultiItem = false;
    var SelectAll = false;
    var Party = GetSelectedValue("Dv_Party");

    if (ChallanType == 2 || ChallanType == 3) {
        //    ReferenceNo = Key_Number;

        if (CtrlID > 5 && IssueType != 'DNWO')
            MultiItem = true;
    }

    var StyleURL = "";
    $.get('/URL.txt', function (data) {
        StyleURL = data;

        if (IssueType == 'DNWO' && (CtrlID == 6 || CtrlID == 9)) {
            if (CtrlID == 6)
                StyleURL += "/api/Fabric/";
            if (CtrlID == 9)
                StyleURL += "/api/Quality/" + FabIds.replace(",", "");
        }
        else {
            StyleURL += "/api/IssueFab/";
            StyleURL += "?Style=" + Style + "&Key_Number=" + Key_Number + "&RefNo=" + ReferenceNo + "&ProcessType=" + ProcessType + "&IssueTo=" + IssueTo + "&Bind=" + CtrlID + "&FabIds=" + FabIds + "&Printids=" + Printids;
            StyleURL += "&Qualityids=" + Qualityids + "&colourids=" + colourids + "&Process=" + Process + "&Status=" + Status + "&Compcode=" + Compcode;
            StyleURL += "&Companyid=" + Company + "&IssueType=" + IssueType + "&Party=" + Party;
        }

        $.get(StyleURL, function (data) {
            var sou = data;
            //var sou = new $.jqx.dataAdapter(data);
            Control(CtrlID, sou, 150, MultiItem, SelectAll);

        })
    });

}
function BindCommondDropDown(Ctrl, BindType, FieldName, SelValue, CtrlID) {

    var Compcode = $("#HCompcode").val();
    var Type = $("#DDLType").igCombo('value'); // $("#DDLType").find('option:selected').text();

    var PurStatus = $("#DDLStatus").igCombo('text');
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var IssueTo = $("#DDLIssueTo").igCombo('text');

    var Party = GetSelectedValue("Dv_Party");
    var Buyer = GetSelectedValue("Dv_Buyer");
    var Style = GetSelectedItemfromDropDown("Dv_Style");
    var Key_Number = GetSelectedItemfromDropDown("Dv_KeyNumber");

    var FabIds = GetSelectedItemfromDropDown("Dv_Fabric");
    var Printids = GetSelectedItemfromDropDown("Dv_Print");
    var Qualityids = GetSelectedItemfromDropDown("Dv_Quality");
    var colourids = GetSelectedItemfromDropDown("Dv_Colour");
    var Process = GetSelectedValue("Dv_Process");
    var Company = $("#HCompany").val();
    var IssueType = $("#HIssueType").val();
    var CheckBox = true;

    if (IssueType == "DNWO")
        CheckBox = false;

    if (BindType == 4) {
        if (SelValue != "" && SelValue != "0")
            Key_Number = SelValue;

        var StyleURL = "";
        $.get('/URL.txt', function (data) {
            StyleURL = data;
            StyleURL += "/api/IssueFab/";
            StyleURL += "?Compcode=" + Compcode + "&Type=" + Type + "&PurStatus=" + PurStatus + "&PurchaseType=" + PurchaseType;
            StyleURL += "&IssueTo=" + IssueTo + "&Party=" + Party + "&Buyer=" + Buyer + "&Style=" + Style;
            StyleURL += "&Key_Number=" + Key_Number + "&Bind=" + BindType + "&FabIds=" + FabIds + "&Printids=" + Printids;
            StyleURL += "&Qualityids=" + Qualityids + "&colourids=" + colourids + "&Process=" + Process;
            StyleURL += "&Companyid=" + Company + "&Challan=&IssueType=" + IssueType;//" + SelValue + "

            //  alert(StyleURL);
            $.get(StyleURL, function (data) {
                var sou = data;
                //var sou = new $.jqx.dataAdapter(data);
                if (SelValue == "")
                    Control(CtrlID, sou, 150, CheckBox, false);
                else {
                    Control(CtrlID, sou, 150, CheckBox, true);

                }

            })
        });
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
                    , FabIds: JSON.stringify(FabIds), Printids: JSON.stringify(Printids), Qualityids: JSON.stringify(Qualityids), colourids: JSON.stringify(colourids)
                    , Process: JSON.stringify(Process)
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
    var Call = 0;
    var IssueType = $("#HIssueType").val();

    if (CtrlID == 1) {
        DDLCtrl = "Dv_Party";
        TitleName = "Party";
        Width = 357;
        dropDownWidth = 357;
        dropDownHeight = 150;
        Call = 0;
    }

    if (CtrlID == 2) {
        DDLCtrl = "Dv_Buyer";
        TitleName = "Buyer";
        Call = 0;
    }

    if (CtrlID == 3) {
        DDLCtrl = "Dv_Style";
        TitleName = "Style";
        Call = 0;
    }

    if (CtrlID == 4) {
        DDLCtrl = "Dv_KeyNumber";
        TitleName = "KeyNumber";
    }

    if (CtrlID == 5) {
        DDLCtrl = "Dv_Reference";
        Width = 316;
        Call = 0;

        if (IssueType != 'DNWO')
            TitleName = "Reference";
        else
            TitleName = "PO #";
    }

    if (CtrlID == 6) {
        DDLCtrl = "Dv_Fabric";
        TitleName = "Fabric";
        Call = 0;
    }

    if (CtrlID == 7) {
        DDLCtrl = "Dv_Print";
        TitleName = "Print";
        dropDownWidth = 350;
        dropDownHeight = 150;
        Call = 0;
    }

    if (CtrlID == 8) {
        DDLCtrl = "Dv_Colour";
        TitleName = "Colour";
        Call = 0;
    }

    if (CtrlID == 9) {
        DDLCtrl = "Dv_Quality";
        TitleName = "Quality";
        Call = 0;
    }

    if (CtrlID == 10) {
        DDLCtrl = "Dv_Process";
        TitleName = "Process";
        Call = 0;
    }

    var headTemplate = "";

    if (ChkBox)
        headTemplate = " <div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll" + DDLCtrl
            + "' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div> ";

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

    //var Totitems = $("#" + DDLCtrl).igCombo("items");
    //var Selitems = $("#" + DDLCtrl).igCombo("selectedItems");
    //if (Totitems.length == Selitems.length) {
    //    $('#ChkDDlCheckAll' + DDLCtrl).prop('checked', true);
    //}
    //else {
    //    $('#ChkDDlCheckAll' + DDLCtrl).prop('checked', false);
    //}

    if (SelectAll) {
        $("#" + DDLCtrl).igCombo("selectAll");
    }

}
function changEvent(CtrlID) {
    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    var Status = $("#DDLStatus").igCombo('value');
    var IssueType = $("#HIssueType").val();

    if (CtrlID == 1) { //Party Change Event
        if ($('#btnSave').val() != 'Update') {
            GetGstType();
            GenerateChallan();
        }
        //   var IssueTo = $("#DDLIssueTo").find('option:selected').val();
        var IssueTo = $("#DDLIssueTo").igCombo('value');

        if (IssueTo == 0 || Status == 2 || Status == 3 || IssueType == "DNWO" || (IssueTo == 1 && IssueType == "Return"))
            BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
    }
    if (CtrlID == 2) { //Buyer Change Event
        var Style_type = 0;
        if (ChallanType == 2 || ChallanType == 3) {
            Style_type = 1;
        }
        var Buyer = "0";
        Buyer = GetSelectedValue("Dv_Buyer");
        //if (IssueType != "DNWO") {
        //    BindApiMultiStyle("Dv_Style", '', Buyer, 0, 0, { StyleType: Style_type, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: true, selectAll: false });
        //}
        //else {
        //    BindApiMultiStyle("Dv_Style", '', Buyer, 0, 0, { StyleType: Style_type, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: false, selectAll: false });
        //}
        BindStyle(Buyer, Style_type, 0)
    }
    if (CtrlID == 3) { //Style Change Event

        var Style = GetSelectedItemfromDropDown("Dv_Style");
        if (IssueType != "DNWO" && IssueType != "RSFC") {
            // BindMultiKeyNoApi('Dv_KeyNumber', Style, 0, 0, { OrderType: 1, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: true });
            BindKeynumber(Style, "", true)
        }
        else {
            // BindMultiKeyNoApi('Dv_KeyNumber', Style, 0, 0, { OrderType: 1, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: false });
            BindKeynumber(Style, "", false)

        }
        if (ChallanType == 1) {
            BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
        }
        if (IssueType != "DNWO") {
            if (ChallanType == 2 || ChallanType == 3) {
                GetMaterial(6);
            }
        }
    }
    if (CtrlID == 4) { //Key Number Change Event
        BindCommondDropDown('Dv_Reference', 4, 0, '', 5);
    }
    if (CtrlID == 5) { //Reference No Change Event
        //  if (IssueType != "DNWO") {
        GetMaterial(6);
        //  }
    }
    if (CtrlID == 6) { //Fabric  Change Event   
        if (IssueType == "DNWO") {

            GetMaterial(8);
            GetMaterial(7);
            GetMaterial(9);
        }
        else {
            GetMaterial(7);
            GetMaterial(8);
            GetMaterial(9);
            GetMaterial(10);
        }
    }
    if (CtrlID == 7) { //Print  Change Event
        if (IssueType != "DNWO") {
            GetMaterial(8);
        }
    }
    if (CtrlID == 8) { //Colour  Change Event
        if (IssueType != "DNWO") {
            GetMaterial(9);
            GetMaterial(10);
        }

    }
    if (CtrlID == 9) { //Quality  Change Event
        if (IssueType != "DNWO") {
            GetMaterial(10);
        }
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
        //  BindMultiKeyNoApi('Dv_KeyNumber', Style, 1, 0, { width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: true });
        BindKeynumber(Style, "", true)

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
            if (Dropdown == "Dv_Reference" || Dropdown == "Dv_Fabric" || Dropdown == "Dv_Print" || Dropdown == "Dv_Quality" || Dropdown == "Dv_Colour")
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

function BindGrid(BindType, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, FabIds, Printids, Qualityids, colourids, Process) {
    
    var FabricType = $('#DDLType').igCombo('value');

    var Compcode = $("#HCompcode").val();

    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();

    var DaysRight = $("#HdaysRight").val();
    var AgainstItemHide = true;
    var DeallocateFlag = true;
    var Knits_Flag = $("#HKnits_Flag").val();
    var IssueType = $("#HIssueType").val();
    var DeallocatePer = $("#HDeallocate").val();

    if (Mode == 0) {
        ChallanNo = "";

    }

    if (IssueTo.toString().toUpperCase() == 'PROCESSOR') {
        AgainstItemHide = false;

        if (Mode == 1 && DeallocatePer == 1) {
            DeallocateFlag = false;
        }
    }

    var DNWOHide = false;
    var IssueType = $("#HIssueType").val();
    if (IssueType == 'DNWO')
        DNWOHide = true;

    var ExtraCheck = ($('#ChkExtra').prop('checked') == true ? 1 : 0);
    var Username = $("#HUsername").val();
    var ChallanDt = $("#txtChallanDt").val();
    //var GreyType = true;
    //if (FabricType == 'Grey') {
    //    GreyType = false;

    //}

    $('#GrdIssueChallan').jqGrid('GridUnload');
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
            , Qualityids: Qualityids, colourids: colourids, Process: Process, Mode: Mode, ChallanNo: ChallanNo, DaysRight: DaysRight
            , Knits_Flag: Knits_Flag, IssueType: IssueType, ExtraCheck: ExtraCheck, Username: Username, ChallanDt: ChallanDt
        },
        colNames: ['PO#', 'Against Item', 'Buyer', 'Key #', 'StyleNo', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'UOM', 'Total<br/>Required', 'Already<br/> Issue'
            , 'Qty to <br/> be Issue', 'Width', 'L-Size', 'In Stock', 'Current <br/>Issue', 'Remarks', 'Supplier Name', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

            { name: 'Po_no', index: 'Po_no', align: 'left', width: 100, hidden: AgainstItemHide },
            { name: 'AgainstItem', index: 'AgainstItem', align: 'left', width: 120, hidden: AgainstItemHide },
            { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 80, hidden: (DNWOHide == true ? false : true) },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 60 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 80 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 41 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 30 },
            { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 60, hidden: DNWOHide },
            { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 60, hidden: DNWOHide },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 60, hidden: DNWOHide },
            { name: 'Width', index: 'Width', align: 'center', width: 30, formatter: TxtWidth },
            { name: 'L_Size', index: 'L_Size', align: 'center', width: 30, formatter: TxtL_Size },
            { name: 'GrnBalQty', index: 'GrnBalQty', align: 'right', width: 60, hidden: DNWOHide },
            { name: 'CurrQty', index: 'CurrQty', align: 'center', width: 60, formatter: TxtCurrentIssue },
            { name: 'Remark', index: 'Remark', align: 'center', width: 50, formatter: TxtRemarks },
            { name: 'Sup_Name', index: 'Sup_Name', align: 'center', width: 50, formatter: LblSupplier },

            { name: 'FabID', index: 'FabID', align: 'right', width: 40, hidden: true },
            { name: 'PrintID', index: 'PrintID', align: 'right', width: 40, hidden: true },
            { name: 'QualityID', index: 'QualityID', align: 'right', width: 40, hidden: true },
            { name: 'ColorID', index: 'ColorID', align: 'right', width: 40, hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'right', width: 40, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'right', width: 40, hidden: true },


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
            { name: 'PO_Fab_Issue_Id', index: 'PO_Fab_Issue_Id', align: 'right', width: 40, hidden: true },
            { name: 'UniqueName', index: 'UniqueName', align: 'right', width: 40, hidden: true },
            { name: 'IssueID', index: 'IssueID', align: 'right', width: 40, hidden: true },
            { name: 'Supp_Id', index: 'Supp_Id', align: 'right', width: 40, hidden: true },
            { name: 'Edp_Number', index: 'Edp_Number', align: 'right', width: 40, hidden: true },
            { name: 'Style_fab_id', index: 'Style_fab_id', align: 'right', width: 40, hidden: true },
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 30, formatter: ImgLotDetail },
            { name: 'challan_status', index: 'challan_status', align: 'right', width: 40, hidden: true },
            { name: 'TotalRequired1', index: 'TotalRequired', jsonmap: 'TotalRequired', align: 'right', hidden: true },
            { name: 'AlreadyIssue1', index: 'AlreadyIssue', jsonmap: 'AlreadyIssue', align: 'right', hidden: true },
            { name: 'Deallocate', index: 'Deallocate', align: 'center', width: 30, formatter: ImgDeallocate, hidden: DeallocateFlag },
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
            getTotalValue(0);
            ReplicateTCS(0);
        },
        ondblClickRow: function (ids, e) {
            if (IssueType == 'DNWO') {
                SelectAllItemOnClick(ids);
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
function BindDetailGrid(BindType, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, ReferenceNo, FabIds, Printids, Qualityids, colourids, Process) {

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
    var Knits_Flag = $("#HKnits_Flag").val();
    var IssueType = $("#HIssueType").val();
    var ExtraCheck = ($('#ChkExtra').prop('checked') == true ? 1 : 0);
    var Username = $("#HUsername").val();
    var ChallanDt = $("#txtChallanDt").val();

    $('#GrdIssueChallanDetail').jqGrid('GridUnload');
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
            , Qualityids: Qualityids, colourids: colourids, Process: Process, Mode: Mode, ChallanNo: ChallanNo, DaysRight: DaysRight
            , Knits_Flag: Knits_Flag, IssueType: IssueType, ExtraCheck: ExtraCheck, Username: Username, ChallanDt: ChallanDt
        },
        colNames: ['Against Item', 'Key Number', 'Edp_Number', 'StyleNo', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'UOM', 'Total Required', 'Already Issue'
            , 'Qty to be Issue', 'Width', 'L size', 'In Stock', 'Current Issue', 'Remarks', 'Supplier', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'AgainstItem', index: 'AgainstItem', align: 'left', width: 67, hidden: AgainstItemHide },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
            { name: 'Edp_Number', index: 'Edp_Number', align: 'left', width: 100 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
            { name: 'Print', index: 'Print', align: 'left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 80 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
            { name: 'Process', index: 'Process', align: 'left', width: 80 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 80 },
            { name: 'TotalRequired', index: 'TotalRequired', align: 'right', width: 40 },
            { name: 'AlreadyIssue', index: 'AlreadyIssue', align: 'right', width: 40 },
            { name: 'BalQty', index: 'BalQty', align: 'right', width: 40 },
            { name: 'Width', index: 'Width', align: 'center', width: 30, formatter: TxtWidth_Det },
            { name: 'L_Size', index: 'L_Size', align: 'center', width: 30, formatter: TxtL_Size_Det },
            { name: 'GrnBalQty', index: 'GrnBalQty', align: 'right', width: 60 },
            { name: 'CurrentIssue', index: 'CurrentIssue', align: 'center', width: 50, formatter: TxtCurrentIssueDet },
            { name: 'Remark', index: 'Remark', align: 'center', width: 120, formatter: TxtRemarksDet },
            { name: 'Sup_Name', index: 'Sup_Name', align: 'center', width: 50 },
            { name: 'FabID', index: 'FabID', align: 'right', width: 40, hidden: true },
            { name: 'PrintID', index: 'PrintID', align: 'right', width: 40, hidden: true },
            { name: 'QualityID', index: 'QualityID', align: 'right', width: 40, hidden: true },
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
            { name: 'PO_Fab_Issue_Id', index: 'PO_Fab_Issue_Id', align: 'right', width: 40, hidden: true },
            { name: 'UniqueName', index: 'UniqueName', align: 'right', width: 40, hidden: true },
            { name: 'Supp_Id', index: 'Supp_Id', align: 'right', width: 40, hidden: true },
            { name: 'LotDetail', index: 'LotDetail', align: 'center', width: 50, formatter: ImgLotDetail },
            { name: 'challan_status', index: 'challan_status', align: 'right', width: 40, hidden: true },

            { name: 'TotalRequired1', index: 'TotalRequired', jsonmap: 'TotalRequired', align: 'right', hidden: true },
            { name: 'AlreadyIssue1', index: 'AlreadyIssue', jsonmap: 'AlreadyIssue', align: 'right', hidden: true },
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
function TxtWidth(cellvalue, options, rowObject) {
    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    var Width = rowObject.Width;
    if (rowObject.GRN_Width != null)
        Width = rowObject.GRN_Width;

    var Mode = $("#HMode").val();
    var challan_status = rowObject.challan_status;
    var strdis = "";
    if (challan_status == 1) {
        strdis = " disabled=disabled";
    }

    var StrCtrl = "";
    if (Mode == 0) {
        StrCtrl = '<input type="text" id="TxtWidth' + options.rowId + '" value="' + Width + '" class="txtsmallGrid" ';
        StrCtrl += ' onBlur="ChangeOnBlurWidth(this.value,' + options.rowId + ',event)"  onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();" >';
    }
    else {
        StrCtrl = '<input type="text" id="TxtWidth' + options.rowId + '" value="' + Width + '" class="txtsmallGrid" ' + strdis + '';
        StrCtrl += ' onBlur="ChangeOnBlurWidth(this.value,' + options.rowId + ',event)"  onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();">';
    }
    return StrCtrl;
}
function TxtWidth_Det(cellvalue, options, rowObject) {
    var Width = rowObject.Width;


    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    //if (ChallanType == 1)
    //    Width = 0;

    var Mode = $("#HMode").val();
    var StrCtrl = "";
    if (Mode == 0)
        StrCtrl = '<input type="text" id="TxtWidthDet' + options.rowId + '" value="' + Width + '" class="txtsmallGrid"    onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();" >';
    else
        StrCtrl = '<input type="text" id="TxtWidthDet' + options.rowId + '" value="' + Width + '" class="txtsmallGrid"    onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();">';

    return StrCtrl;
}
function TxtL_Size(cellvalue, options, rowObject) {
    var title = "title='Please check and confirm Stock detail'";

    var L_Size = rowObject.L_Size;

    var Mode = $("#HMode").val();
    var challan_status = rowObject.challan_status;
    var strdis = "";
    if (challan_status == 1) {
        strdis = " disabled=disabled";
    }

    var StrCtrl = "";
    if (Mode == 0) {
        StrCtrl = '<input type="text" id="TxtL_Size' + options.rowId + '" value="' + L_Size + '" class="txtsmallGrid" ';
        StrCtrl += ' onBlur="ChangeOnBlurSize(this.value,' + options.rowId + ',event)"  onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();" >';
    }
    else {
        StrCtrl = '<input type="text" id="TxtL_Size' + options.rowId + '" value="' + L_Size + '" class="txtsmallGrid" ' + strdis + '';
        StrCtrl += '  onBlur="ChangeOnBlurSize(this.value,' + options.rowId + ',event)"  onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();">';
    }
    return StrCtrl;
}
function TxtL_Size_Det(cellvalue, options, rowObject) {
    var title = "title='Please check and confirm Stock detail'";
    var L_Size = rowObject.L_Size;
    var Mode = $("#HMode").val();
    var StrCtrl = "";
    if (Mode == 0)
        StrCtrl = '<input type="text" id="TxtL_SizeDet' + options.rowId + '" value="' + L_Size + '" class="txtsmallGrid"   onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();" >';
    else
        StrCtrl = '<input type="text" id="TxtL_SizeDet' + options.rowId + '" value="' + L_Size + '" class="txtsmallGrid"   onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();">';

    return StrCtrl;
}
function TxtCurrentIssue(cellvalue, options, rowObject) {
    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    var Po_no = rowObject.Po_no;
    if (ChallanType == 0) {
        if (Po_no == "") {
            alert('Deallocated Challan Found so u can`t Edit');
            $('#btnSave').hide();
        }
    }

    var title = "title='Please check and confirm Stock detail'";
    var IssueType = $("#HIssueType").val();

    var Mode = $("#HMode").val();
    var StrCtrl = "";

    var challan_status = rowObject.challan_status;
    var strdis = "";
    if (challan_status == 1) {
        strdis = " disabled=disabled";
    }

    if (Mode == 0 && IssueType != 'DNWO') {
        StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="' + rowObject.CurrQty + '" class="TextBoxGrid" ' + title + ' ';
        StrCtrl += ' onkeyup="KeyupSummarytoDetail(this.value,' + options.rowId + ',event)" onBlur="SplitSummarytoDetail(this.value,' + options.rowId + ',event)"  onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();" >';
    }
    else {
        StrCtrl = '<input type="text" id="TxtCurrentIssue' + options.rowId + '" value="' + rowObject.CurrQty + '" ' + strdis + '';
        StrCtrl += ' class="TextBoxGrid"  ' + title + ' onkeyup="KeyupSummarytoDetail(this.value,' + options.rowId + ',event)" onBlur="SplitSummarytoDetail(this.value,' + options.rowId + ',event)"  onkeypress="return restrictInput(this, event,  integerOnly,5);"  onclick="select();">';
    }

    StrCtrl += '&nbsp;&nbsp;<img src="../../../../images/Row_Add.png"  id="ImgStock' + options.rowId + '" onclick="OpenStock(' + options.rowId + ',1)" style="width:10px;height:10px;"  hidden="hidden" title="Stock Detail" />';
    StrCtrl += '<input type="hidden" id="HOldCurrQty' + options.rowId + '" value="' + rowObject.CurrQty + '">';
    return StrCtrl;
}
function ImgLotDetail(cellvalue, options, rowObject) {
    var challan_status = rowObject.challan_status;
    var StrCtrl = '';
    if (challan_status != 1) {
        StrCtrl = '<img src="/images/Allocate.png"  id="ImgLotDetail' + options.rowId + '"  onclick="OpenLotDetail(' + options.rowId + ',1)"  title="Lot Detail entry" />';
    }
    return StrCtrl;

}
function ImgDeallocate(cellvalue, options, rowObject) {
    var challan_status = rowObject.challan_status;
    var StrCtrl = '';
    if (challan_status != 1) {
        StrCtrl = '<img src="/images/Deallocate.jpg"  id="ImgLotDetail' + options.rowId + '"  onclick="OpenDeallocate(' + options.rowId + ',1)"';
        StrCtrl += ' Style="width:25px;height:25px;"';

        StrCtrl += '  title="Deallocate Qty from Challan.." />';
    }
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
            getTotalValue(RowID);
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

            var CGSTVAL = (Value * (GSTPer / 2) / 100).toFixed(3);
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
    var IssueType = $("#HIssueType").val();

    var Mode = $("#HMode").val();
    var challan_status = rowObject.challan_status;
    var strdis = "";
    if (challan_status == 1)
        strdis = "disabled=disabled";

    var strret = '';

    if (Mode == 0 && IssueType != 'DNWO') {
        strret = '<textarea cols="10" rows="1"  class="TextBox" id="TxtRemarks' + options.rowId + '"  style="width:100%" '
        strret += ' onkeyup="ChangeRemark(1,' + options.rowId + ')"> </textarea>';
    }
    else {
        strret = '<textarea cols="10" rows="1" class="TextBox" id="TxtRemarks' + options.rowId + '" ' + strdis + '';
        strret += ' value="' + rowObject.Remark + '"   style="width:100%"  onkeyup="ChangeRemark(1,' + options.rowId + ')"> ' + rowObject.Remark + ' </textarea>';
    }
    return strret;
}
function LblSupplier(cellvalue, options, rowObject) {
    var ProcessType = rowObject.Process;
    if (ProcessType == 'Grey' || ProcessType == 'E.GREY') {
        var SupName = 'Supplier Name';
        if (rowObject.Sup_Name != '')
            SupName = rowObject.Sup_Name;
        var challan_status = rowObject.challan_status;
        if (challan_status != 1)
            return '<a href=javascript:void(0); id="LblSupplier' + options.rowId + '" onclick="OpenSupplier(this,' + options.rowId + ');" >' + SupName + '</a>';
        else
            return '<a href=javascript:void(0); id="LblSupplier' + options.rowId + '" >' + SupName + '</a>';
    }
    else {
        return '';
    }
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
}
function OpenStock(Rowno, Type) {
    ROwHighLighted(Rowno);

    //var QtyTobeissue = $('#GrdIssueChallan').jqGrid('getCell', Rowno, 'BalQty');
    //var CurrQty = $("#TxtCurrentIssue" + Rowno).val();

    //var GrnBalQty = $('#GrdIssueChallan').jqGrid('getCell', Rowno, 'GrnBalQty');
    //var DependGrn = $('#GrdIssueChallan').jqGrid('getCell', Rowno, 'DependGrn');


    //if (CurrQty == 0)
    //    return;
    //if (DependGrn == 'Y') {
    //    if (parseFloat(CurrQty) > parseFloat(GrnBalQty)) {
    //        alert('Current Qty can`t be greater than Stock Qty !');
    //        $("#TxtCurrentIssue" + Rowno).val(0);
    //        $("#TxtCurrentIssue" + Rowno).focus();
    //        return;
    //    }

    //}
    //if (parseFloat(CurrQty) > parseFloat(QtyTobeissue)) {
    //    alert('Current Qty can`t be greater than Qty to Be Issue !');
    //    $("#TxtCurrentIssue" + Rowno).val(0);
    //    $("#TxtCurrentIssue" + Rowno).focus();
    //    return;
    //}

    BindStock(Rowno);
}
function BindStock(RowNo) {

    var Compcode = $("#HCompcode").val();
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var FabID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID');
    var PrintID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID');
    var QualityID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID');
    var ColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
    var Style = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
    var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();

    var UOMID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOMID');
    var Process = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SPLITGRN = $("#HSplitPer").val();
    var TRANSFERSTOCK = $("#HTransferPer").val();
    var Import = $("#DDLPurchaseType").igCombo('value');
    var CurrQty = $("#TxtCurrentIssue" + RowNo).val();
    var Knits_Flag = $("#HKnits_Flag").val();
    var IssueType = $("#HIssueType").val();
    var Width = $("#TxtWidth" + RowNo).val();
    var ProdSTOCK = $("#HProdSTOCK").val();
    var ChallanDt = $("#txtChallanDt").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStockDetail",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(Compcode), FabID: JSON.stringify(FabID), PrintID: JSON.stringify(PrintID), QualityID: JSON.stringify(QualityID), ColorID: JSON.stringify(ColorID)
                , Key_Number: JSON.stringify(Key_Number), Style: JSON.stringify(Style), CurrQty: JSON.stringify(CurrQty), Mode: JSON.stringify(Mode)
                , ChallanNo: JSON.stringify(ChallanNo), Process: JSON.stringify(Process), UOMID: JSON.stringify(UOMID), SPLITGRN: JSON.stringify(SPLITGRN)
                , TRANSFERSTOCK: JSON.stringify(TRANSFERSTOCK), ProdSTOCK: JSON.stringify(ProdSTOCK)
                , Import: JSON.stringify(Import), Knits_Flag: JSON.stringify(Knits_Flag)
                , IssueType: JSON.stringify(IssueType), Width: JSON.stringify(Width), ChallanDt: JSON.stringify(ChallanDt)
            },
            dataType: "json",
            //async: true,
            success: function (response) {
                $("#DvStock").html('');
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
    var CurrStockQty = (parseFloat($(Ctrl).val().trim() == '' ? '0' : $(Ctrl).val()));
    var StyleWiseQty = (parseFloat(StyleWiseQty == '' ? '0' : StyleWiseQty));

    if (CurrStockQty == 0)
        return;

    var QtyTobeissue = $("#DialogStock").data('QtyTobeIssue');
    var MainCurrQty = parseFloat($("#DialogStock").data('CurrQty'));

    var rowCount = $('#GrdStock tr').length;
    var SomQty = 0;
    for (var k = 1; k < rowCount; k++) {
        SomQty += parseFloat($("#TxtStockQty" + k).val());
    }

    if (StyleWiseQty < CurrStockQty) {
        alert('Can not enter more than Stock Qty !');
        $(Ctrl).val(0);
        return;
    }

    if (SomQty > MainCurrQty) {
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

    var Party = GetSelectedValue("Dv_Party");

    var Status = $("#DDLStatus").igCombo('text');
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var DIssueTo = $("#DDLIssueTo").igCombo('text');
    var Buyer = GetSelectedValue("Dv_Buyer");
    var Type = $("#DDLType").igCombo('value');
    var Ch_WiseRemarks = $("#TxtRemarks").val();
    var ChallanNo = $("#LblChallanNo").text();
    var Challandate = $("#txtChallanDt").val();
    var Compcode = $("#HCompcode").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var Mode = $("#HMode").val()

    //var taxJob = $("#ddltaxJob").find("Option:selected").val();
    var taxJob = $("#ddltaxJob").igCombo('value');
    var ChallanType = $("#ddlChallanType").find("Option:selected").val();
    var EwayBillNo = $("#txtEwayBillNo").val();
    var Knits_Flag = $("#HKnits_Flag").val();
    var IssueType = $("#HIssueType").val();
    var ExtraCheck = ($('#ChkExtra').prop('checked') == true ? 'Y' : 'N');
    var TCSPer = $("#TxtTCSPer").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Gridmaindata:" + JSON.stringify(Gridmaindata) + ",GridSummarydata:" + JSON.stringify(GridSummarydata) + ",Party:" + JSON.stringify(Party) + ",Ch_WiseRemarks:" + JSON.stringify(Ch_WiseRemarks) +
            ",ChallanNo:" + JSON.stringify(ChallanNo) + ",Challandate:" + JSON.stringify(Challandate) +
            ",Status:" + JSON.stringify(Status) + ",PurchaseType:" + JSON.stringify(PurchaseType) + ",DIssueTo:" + JSON.stringify(DIssueTo) + ",Buyer:" + JSON.stringify(Buyer) +
            ",Compcode:" + JSON.stringify(Compcode) + ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) + ",Mode:" + JSON.stringify(Mode) + ",Type:" + JSON.stringify(Type) +
            ",taxJob:" + JSON.stringify(taxJob) + ",ChallanType:" + JSON.stringify(ChallanType) + ",EwayBillNo:" + JSON.stringify(EwayBillNo) +
            ",Knits_Flag:" + JSON.stringify(Knits_Flag) + ",IssueType:" + JSON.stringify(IssueType) + ",ExtraCheck:" + JSON.stringify(ExtraCheck) + ",TCSPer:" + JSON.stringify(TCSPer) +

            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var ArrChallanwithRet = response.d.split('$');

            var RetType = ArrChallanwithRet[0];
            var ChallanNO = ArrChallanwithRet[1];
            var GrnNO = ArrChallanwithRet[2];

            if (RetType == "A") {
                alert(ChallanNO);
                $("#btnSave").show();
                return;
            }
            else if (parseInt(RetType) > 0) {
                if ($("#LblChallanNo").text() != ChallanNO)
                    $("#LblChallanNo").text(ChallanNO);

                alert("Record saved Sucessfully ! ( " + ChallanNO + " )");

                $('#TxtPrintCHNo').val(ChallanNO);
                $('#TxtTOPrintCHNo').val(ChallanNO);
                $("#DvReportDialog").dialog('open');
                $("#btnADD").trigger('click');

            }
            else {
                alert('Some Error occured !');
                $("#btnSave").show();
            }
        }
    });
}
function GetMainValue() {
    var IssueType = $("#HIssueType").val();
    var Arrindex = 0;
    var GridJdata = new Array();

    if (IssueType != 'DNWO' && IssueType != 'RSFC') {

        var idDetails = jQuery("#GrdIssueChallanDetail").getDataIDs();
        Arrindex = 0;

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;

            var Key_Number = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number');
            var StyleName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'StyleNo');
            var FabName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Fabric');
            var PrintName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Print');
            var QualityName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Quality');
            var ColourName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Colour');
            var UOM = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOM');
            var Process = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Process');
            var UOMID = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UOMID');
            var UniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
            var TCS_Value = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TCS_Value');

            var ShowItem = "" + FabName + "  " + PrintName + " " + ColourName + " " + QualityName + " in Style " + StyleName + "(" + Key_Number + ") is :=";
            var ShowItem1 = "" + FabName + "  " + PrintName + " " + ColourName + " " + QualityName + " is :=";

            if ($('#TxtCurrentIssueDet' + CurrRow).val() != 0 || $("#HMode").val() == '1') {

                GridJdata[Arrindex] = {
                    "Key_Number": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Key_Number')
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
                    , "ShowItem1": ShowItem1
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
                    , "PO_Fab_Issue_Id": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'PO_Fab_Issue_Id')
                    , "Width": $('#TxtWidthDet' + CurrRow).val()
                    , "L_Size": $('#TxtL_SizeDet' + CurrRow).val()
                    , "Supp_Id": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'Supp_Id')
                    , "TCS_Value": $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TCS_Value')
                }
                Arrindex += 1;
            }

        }
    }
    else {
        var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
        Arrindex = 0;

        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;

            var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
            var StyleName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleNo');
            var FabName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Fabric');
            var PrintName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Print');
            var QualityName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Quality');
            var ColourName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour');
            var UOM = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM');
            var Process = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process');
            var UOMID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOMID');
            var UniqueName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueName');

            var ShowItem = "" + FabName + "  " + PrintName + " " + ColourName + " " + QualityName + " in Style " + StyleName + "(" + Key_Number + ") is :=";
            var ShowItem1 = "" + FabName + "  " + PrintName + " " + ColourName + " " + QualityName + " is :=";
            if ($('#TxtCurrentIssue' + CurrRow).val() != 0 || $("#HMode").val() == '1') {

                GridJdata[Arrindex] = {
                    "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number')
                    , "StyleId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId')
                    , "FabID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID')
                    , "PrintID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID')
                    , "QualityID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID')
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
                    , "ShowItem1": ShowItem1
                    , "HSNCode": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode')
                    , "Rate": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Rate')
                    , "GSTPer": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer')
                    , "Value": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Value')
                    , "CGSTRate": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'CGSTRate')
                    , "CGSTValue": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'CGSTValue')
                    , "SGSTRate": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SGSTRate')
                    , "SGSTValue": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SGSTValue')
                    , "IGSTRate": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'IGSTRate')
                    , "IGSTValue": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'IGSTValue')
                    , "IssueID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'IssueID')
                    , "Buyer": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Buyer')
                    , "PO_id": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PO_id')
                    , "PO_Fab_Issue_Id": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PO_Fab_Issue_Id')
                    , "Width": $('#TxtWidth' + CurrRow).val()
                    , "L_Size": $('#TxtL_Size' + CurrRow).val()
                    , "Supp_Id": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Supp_Id')
                    , "TCS_Value": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TCS_Value')
                }
                Arrindex += 1;
            }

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
        var FabName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Fabric');
        var PrintName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Print');
        var ColourName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour');
        var QualityName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Quality');
        var UOM = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM');
        var Process = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process');
        var UOMID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOMID');
        var UniqueName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueName');
        var TCS_Value = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TCS_Value');

        var ShowItem = "" + FabName + "  " + PrintName + " " + ColourName + " " + QualityName + " in Style " + StyleName + "(" + Key_Number + ") is :=";
        var ShowItem1 = "" + FabName + "  " + PrintName + " " + ColourName + " " + QualityName + " is :=";

        //  var ShowItem = "Stock Available in item - " + FabName + "  " + PrintName + " " + ColourName + " " + QualityName + " in Style " + StyleName + "(" + Key_Number + ") is :=";

        if ($('#TxtCurrentIssue' + CurrRow).val() != 0 || $("#HMode").val() == '1') {

            GridJdata[Arrindex] = {

                "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number')
                , "StyleId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId')
                , "FabID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID')
                , "PrintID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID')
                , "QualityID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID')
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
                , "ShowItem1": ShowItem1
                , "Width": $('#TxtWidth' + CurrRow).val()
                , "L_Size": $('#TxtL_Size' + CurrRow).val()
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
    var Type = $("#DDLType").igCombo('value');  //$("#DDLType").find('option:selected').text();

    var PurStatus = $("#DDLStatus").igCombo('text');
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var IssueTo = $("#DDLIssueTo").igCombo('text');

    //var PurStatus = $("#DDLStatus").find('option:selected').text();
    //var PurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    //var IssueTo = $("#DDLIssueTo").find('option:selected').text();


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
function getTotalValue(CurrRowNO) {
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var Qty = 0, Value = 0;
    var ChallanTCSPEr = 0;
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
    var IssueType = $("#HIssueType").val();
    ROwHighLighted(RowNo);
    if (e.keyCode == 13) {
        OpenGSTPopUp(RowNo);
    }

    if (IssueType != 'DNWO' && IssueType != 'RSFC') {

        if (parseFloat(CurrQty) > 0) {
            $("#ImgStock" + RowNo).removeAttr('hidden');
            $("#TxtCurrentIssue" + RowNo).css('width', '65%');
        }
        else {
            $("#ImgStock" + RowNo).attr("hidden", "true");
            $("#TxtCurrentIssue" + RowNo).css('width', '100%');
        }
    }
}
function SplitSummarytoDetail(CurrQty, RowNo, e) {
    var IssueType = $("#HIssueType").val();

    if (IssueType == 'DNWO')
        return;


    var QtyTobeissue = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty'));
    var GrnBalQty = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GrnBalQty'));
    var DependGrn = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'DependGrn');

    var CurrQty = parseFloat($("#TxtCurrentIssue" + RowNo).val() == "" ? "0" : $("#TxtCurrentIssue" + RowNo).val());
    var OldCurrQty = parseFloat($("#HOldCurrQty" + RowNo).val() == "" ? "0" : $("#HOldCurrQty" + RowNo).val());
    var Width = parseFloat($("#TxtWidth" + RowNo).val() == "" ? "0" : $("#TxtWidth" + RowNo).val());

    var IssueTo = $("#DDLIssueTo").igCombo('value');

    //Dated 23-Oct-2020 Discussed With Pawan sir And Dillip  All check On Qty Be Issue except GENERAL

    if (IssueTo != 2) {

        if (CurrQty > QtyTobeissue) {
            alert('Current Qty can`t be greater than Qty to Be Issue !');
            $("#TxtCurrentIssue" + RowNo).val(0);
            $("#TxtCurrentIssue" + RowNo).focus();
            if (Width != 0) {
                $("#ImgStock" + RowNo).attr("hidden", "true");
                $("#TxtCurrentIssue" + RowNo).css('width', '100%');
            }
            CurrQty = 0;
            ExtraQty = 0;
        }
    }
    else {
        if (parseFloat(CurrQty) > parseFloat(GrnBalQty)) {
            alert('Current Qty can`t be greater than Stock Qty !');
            $("#TxtCurrentIssue" + RowNo).val(0);
            $("#TxtCurrentIssue" + RowNo).focus();

            if (Width != 0) {
                $("#ImgStock" + RowNo).attr("hidden", "true");
                $("#TxtCurrentIssue" + RowNo).css('width', '100%');
            }
            CurrQty = 0;
            ExtraQty = 0;
        }
    }


    //if (IssueType != 'RSFC' && IssueTo != 1) {

    //    if (parseFloat(CurrQty) > parseFloat(GrnBalQty)) {
    //        // Commented Because If Width Not  match then Ledger can see 

    //        alert('Current Qty can`t be greater than Stock Qty !');

    //        $("#TxtCurrentIssue" + RowNo).val(0);
    //        $("#TxtCurrentIssue" + RowNo).focus();

    //        if (Width != 0) {
    //            $("#ImgStock" + RowNo).attr("hidden", "true");
    //            $("#TxtCurrentIssue" + RowNo).css('width', '100%');
    //        }
    //        CurrQty = 0;
    //        ExtraQty = 0;
    //    }
    //}
    //else if (CurrQty > QtyTobeissue) {
    //    alert('Current Qty can`t be greater than Qty to Be Issue !');
    //    $("#TxtCurrentIssue" + RowNo).val(0);
    //    $("#TxtCurrentIssue" + RowNo).focus();
    //    if (Width != 0) {
    //        $("#ImgStock" + RowNo).attr("hidden", "true");
    //        $("#TxtCurrentIssue" + RowNo).css('width', '100%');
    //    }
    //    CurrQty = 0;
    //    ExtraQty = 0;
    //}


    var DELPER = $("#HDELPER").val();
    var Mode = $("#HMode").val();
    var OverQtycheck = 0;
    if (Mode == 1) {
        if (DELPER == 0) {
            if (parseFloat(CurrQty) == 0) {
                var BalQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty');

                alert('You are not authorised to Delete Challan Items...');
                $("#TxtCurrentIssue" + RowNo).val(OldCurrQty);
                $("#TxtCurrentIssue" + RowNo).focus();

                $("#ImgStock" + RowNo).attr("hidden", "true");
                $("#TxtCurrentIssue" + RowNo).css('width', '100%');
                CurrQty = parseFloat(OldCurrQty);
                OverQtycheck = 1;

            }
        }
    }


    if (IssueType == 'DNWO' || IssueType == 'RSFC') {
        getTotalValue(RowNo);
        ReplicateTCS(RowNo);
        return;
    }

    ROwHighLighted(RowNo);
    if (e.keyCode == 13) {
        OpenGSTPopUp(RowNo);
    }

    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();

    getTotalValue(RowNo);
    ReplicateTCS(RowNo);


    var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');

    var TotalIssuedQty = 0;
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];

        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');


        if (SUniqueName == DUniqueName) {

            var GrnBalQtyDet = parseFloat($('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'GrnBalQty'));
            var QtytobeissueDet = parseFloat($('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'BalQty'));
            if (GrnBalQtyDet > QtytobeissueDet) {
                QtytobeissueDet = GrnBalQtyDet;
            }

            if (QtytobeissueDet >= CurrQty) {
                $('#TxtCurrentIssueDet' + CurrRow).val(CurrQty.toFixed(3));
                CurrQty = 0;
            }
            else if (QtytobeissueDet <= 0) {
                $('#TxtCurrentIssueDet' + CurrRow).val(0);
            }
            else if (OverQtycheck == 1) {
                $('#TxtCurrentIssueDet' + CurrRow).val(CurrQty.toFixed(3));
                CurrQty = 0;
            }
            else {
                $('#TxtCurrentIssueDet' + CurrRow).val(QtytobeissueDet.toFixed(3));
                CurrQty = CurrQty - QtytobeissueDet;
            }
        }
    }

    OpenLotDetail(RowNo);
}
//
function ChangeRemark(CurrQty, RowNo) {



    ROwHighLighted(RowNo);
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();
    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();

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

    var SRemark = $("#TxtRemarks" + RowNo).val();
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];


        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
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

    var ChallanNo = $("#txtChallanNo").val();
    var SearchChallanStyle = $("#TxtSearchChallanStyle").val();

    var ChallanType = $("#DDLIssueTo").find("option:selected").text();
    var IssueType = $("#HIssueType").val();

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
            PurchaseStatusEdit: PurchaseStatusEdit, ChallanType: ChallanType, IssueType: IssueType
        },
        colNames: ['', 'Challan No', 'Challan dt', 'Party', 'Buyer', 'Style No', 'Key Number', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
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
            { name: 'Req_TaxInvoice', index: 'Req_TaxInvoice', align: 'left', width: 80, hidden: true },
            { name: 'ExtraFlag', index: 'ExtraFlag', align: 'left', width: 80, hidden: true },
            { name: 'IRN', index: 'IRN', align: 'left', width: 80, hidden: true },
            { name: 'TCS_PER', index: 'TCS_PER', align: 'left', width: 80, hidden: true },
            { name: 'TCS_Value', index: 'TCS_Value', align: 'left', width: 80, hidden: true },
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
        var Req_TaxInvoice = $('#GrdOpenGrid').jqGrid('getCell', RowNo, 'Req_TaxInvoice');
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


        //   setTimeout(function () {
        // $("#Dv_Party").igCombo('value', Vendor);
        GetPartyType(1, Vendor);
        //  }, 1300);


        $("#Dv_Buyer").igCombo('value', BuyerId);

        var EwayBillGen = $('#HEwayBillGen').val();
        $("#txtEwayBillNo").val(GST_BillNo);

        if (EwayBillGen == 1) {
            if (GST_BillNo != '') {
                $('#btnEwayBill').show();
            }
        }

        //$("#DDLType").igCombo('value', Process);
        $("#ddltaxJob").igCombo('value', Req_TaxInvoice);
        // $("#DDLType option").filter(function (index) { return $(this).text() === Process }).attr('selected', 'selected');      

        // $("#DDLStatus option").filter(function (index) { return $(this).text() === status }).attr('selected', 'selected');

        $("#DDLPurchaseType").igCombo('value', Import);

        // $("#DDLPurchaseType option").filter(function (index) { return $(this).val() === Import }).attr('selected', 'selected');
        //  BindApiMultiStyle("Dv_Style", '', BuyerId, 1, 0, { width: 150, height: 28, SelectedValue: StyleId, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: true });
        BindStyle(BuyerId, 0, StyleId)
        //   BindMultiKeyNoApi('Dv_KeyNumber', StyleId, 1, 0, { width: 150, height: 28, dropDownHeight: 500, SelectedValue: key_number, placeHolder: "Select KeyNumber", checkboxes: true });
        BindKeynumber(StyleId, "", true)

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

        $("#EntryArea").slideDown();

        setTimeout(function () {
            BindCommondDropDown('Dv_Reference', 4, 0, Po_no, 5);
        }, 1600);

        return d.promise();
    });


}
function AfterResolve(Key_Number, Style, STYLENO, ReferenceNo, RefNo, Vendor) {
    setTimeout(function () {
        var Type = $("#DDLType").igCombo('value');
        var PurStatus = $("#DDLStatus").igCombo('text');
        var PurchaseType = $("#DDLPurchaseType").igCombo('value');
        var IssueTo = $("#DDLIssueTo").igCombo('text');
        var IssueType = $("#HIssueType").val();

        // var Party = GetSelectedValue("Dv_Party");
        var Buyer = GetSelectedValue("Dv_Buyer");

        var FabIds = GetSelectedItemfromDropDown("Dv_Fabric");
        var Printids = GetSelectedItemfromDropDown("Dv_Print");
        var Qualityids = GetSelectedItemfromDropDown("Dv_Quality");
        var colourids = GetSelectedItemfromDropDown("Dv_Colour");
        var Process = $("#Dv_Process").igCombo('text');  //GetSelectedValue("Dv_Process");

        if (IssueType != "DNWO") {
            BindDetailGrid(11, Type, PurStatus, PurchaseType, IssueTo, Vendor, Buyer, Style, Key_Number, ReferenceNo, FabIds, Printids, Qualityids, colourids, Process);
            BindGrid(5, Type, PurStatus, PurchaseType, IssueTo, Vendor, Buyer, Style, Key_Number, ReferenceNo, FabIds, Printids, Qualityids, colourids, Process);
        }
        else {
            BindGrid(5, Type, PurStatus, PurchaseType, IssueTo, Vendor, Buyer, Style, Key_Number, ReferenceNo, FabIds, Printids, Qualityids, colourids, Process);
        }

        //  $("#Dv_Party").igCombo('value', Vendor);

        $("#Dv_Reference").igCombo("text", RefNo);
        $("#Dv_KeyNumber").igCombo("text", Key_Number);
        $("#Dv_Style").igCombo("text", STYLENO);
    }, 1000);
}
function DisableEditMode(Type) {
    var IssueType = $("#HIssueType").val();
    if (IssueType != 'DNWO') {
        $("#txtChallanDt").prop('disabled', Type);
        // $("#Dv_Party").igCombo({ disabled: Type });
        $("#Dv_Buyer").igCombo({ disabled: Type });
        if (Mandate == 0) {
            $("#Dv_Style").igCombo({ disabled: Type });
            $("#Dv_KeyNumber").igCombo({ disabled: Type });
        }
        $("#Dv_Reference").igCombo({ disabled: Type });
        $("#Dv_Fabric").igCombo({ disabled: Type });
        $("#Dv_Print").igCombo({ disabled: Type });
        $("#Dv_Quality").igCombo({ disabled: Type });
        $("#Dv_Colour").igCombo({ disabled: Type });
        $("#Dv_Process").igCombo({ disabled: Type });
        $("#ddlChallanType").igCombo({ disabled: Type });
        $("#ddltaxJob").igCombo({ disabled: Type });
        $("#txtEwayBillNo").prop('disabled', Type);
        $("#DDLPurchaseType").igCombo({ disabled: Type });
        $("#ChkExtra").prop('disabled', Type);
        $("#DDLType").igCombo({ disabled: Type });

    }
    else {
        $("#txtChallanDt").prop('disabled', Type);
        $("#DDLPurchaseType").igCombo({ disabled: Type });
        // $("#DDLStatus").igCombo({ disabled: Type });
        $("#DDLType").igCombo({ disabled: Type });
        //  $("#Dv_Party").igCombo({ disabled: Type });
    }

    var PType = $("#HPartyType").val();

    if (PType != '') {
        if (PType != "INTERNAL") {
            $("#DDLStatus").igCombo({ disabled: true });
        }
        else {
            $("#DDLStatus").igCombo({ disabled: false });
        }
    }

    $('#TxtTCSPer').prop('disabled', Type);
    $('#TxtTotalTCS').prop('disabled', Type);
    ResetControl();
}
function validateSave() {

    var Buyer = GetSelectedValue("Dv_Buyer");
    var StyleId = GetSelectedValue("Dv_Style");
    var KeyNo = GetSelectedValue("Dv_KeyNumber");

    var RefNo = GetSelectedValue("Dv_Reference");

    var Challano = $("#LblChallanNo").text();
    var Ch_date = $("#txtChallanDt").val();
    var ChallanValue = $("#lblChallanValue").text();
    var PType = $("#HPartyType").val();
    var PTypeCompnywise = $('#HPartycompwise').val();


    if (Challano == '' || Challano == 'XXXXXXXXX') {
        alert('Challan No Not found !');
        return false;
    }

    if (Ch_date == '') {
        alert('Please Select Challan Date  !');
        return false;
    }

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


        var DELPER = $("#HDELPER").val();
        var Mode = $("#HMode").val();
        if (Mode == 1) {
            if (DELPER == 0) {
                if (parseFloat(CurrQty) == 0) {
                    var BalQty = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BalQty');

                    alert('You are not authorised to Delete Challan Items...');
                    $("#TxtCurrentIssue" + RowNo).val(BalQty);
                    $("#TxtCurrentIssue" + RowNo).focus();

                    $("#ImgStock" + RowNo).attr("hidden", "true");
                    $("#TxtCurrentIssue" + RowNo).css('width', '100%');

                }
            }
        }

        if (parseFloat(CurrQty) > 0) {
            CheckGrid += 1;
            var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
            var StyleNo = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleNo');
            var Fabric = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Fabric');
            var Print = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Print');
            var Quality = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Quality');
            var Colour = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour');

            var Material = Key_Number + ' ' + StyleNo + ' ' + Fabric + ' ' + Print + ' ' + Colour + ' ' + Quality;

            var Rate = ($('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Rate').trim() == '' ? 0 : $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Rate'));
            var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');


            //if (parseFloat(Rate) == 0 || Rate == '' && HSNCode == '') {
            //    alert('Please enter GST Detail against item ( ' + Material + ')  to save !');
            //    OpenGSTPopUp(CurrRow);
            //    return false;
            //}


            if (HSNCode == '') {
                alert('Please enter HSN CODE against item  ( ' + Material + ' )  to save !');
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
                    OpenGSTPopUp(CurrRow);
                    $('#txtItemRate').focus().select();
                    return false;
                }
            }

            if (HSNCode != '' && HSNCode.length < 6) {
                HSNMsg = 1;
            }

        }

    }

    if (HSNMsg == 1) {
        alert("HSN Code should be minimum 6-Digits  ")
        return false;
    }

    if (CheckGrid == 0) {
        alert('Please enter value against any item  to save !');
        return false;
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
function PrintReport(ChallanNo, Preview, GSTTYpe) {
    var AllPrintType = "";
    var Compcode = $("#HCompcode").val();
    var RepMode = ($('#ChkReportType').prop('checked') == true ? 'F' : 'N');
    var IssueType = $("#HIssueType").val();
    $("input:checkbox[class=Chkprint]:checked").each(function () {
        AllPrintType += $(this).val() + ',';
    });

    AllPrintType = AllPrintType.slice(0, -1);

    var page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo.trim() + "&Compcode=" + Compcode + "&MatType=F&ReportName=Fabric&Option=1";
    page += "&Portrait=0&Locaton=Issue Jobber PRINTING&ReportType=" + AllPrintType + "&RepMode=" + RepMode + "&Preview=" + Preview + "&IssueType=" + IssueType + "";

    window.open(page, 'popup_window' + GSTTYpe, 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}
function PrintChallan() {
    if ($("#LblChallanNo").text() == 'XXXXXXXXX' || $("#LblChallanNo").text() == '') {
        alert('Please check Challan No.');
        return;
    }
    var url = "/Reports/PrintReport.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&Compcode=" + $("#HCompcode").val() + "&ReportName=Fabric&Option=1";

    window.open(url, 'popup_IssueFabippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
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
    NewAccId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'FabID');
    NewTypeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'PrintID');
    NewSizeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'QualityID');
    NewColourId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'ColorID');
    NewUOMID = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'UOMID');
    NewProcess = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Process');
    NewBuyer = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Buyer');

    //NewBuyer = $("#DDLBuyer").find('option:selected').val();
    //NewBuyer = GetSelectedValue("Dv_Buyer");

    var rowCount = $('#GrdReusableStock tr').length;
    for (var k = 1; k < rowCount; k++) {
        var RowNO = k;

        var Qty = $("#TxtCurrStockQtyR" + k).val();
        var OldStyleId = $("#HStyleIdR" + RowNO).val();
        var OldAccId = $("#HFabIdR" + RowNO).val();
        var OldTypeId = $("#HPrintIdR" + RowNO).val();
        var OldSizeId = $("#HQualityIdR" + RowNO).val();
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
    if (Gridmaindata.length == 0) {
        alert('No record to Split !');
        return;

    }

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
    NewAccId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'FabID');
    NewTypeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'PrintID');
    NewSizeId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'QualityID');
    NewColourId = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'ColorID');
    NewUOMID = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'UOMID');
    NewProcess = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Process');
    NewBuyer = $('#GrdIssueChallan').jqGrid('getCell', MainGridRowNo, 'Buyer');
    NewWidth = $('#TxtWidth' + MainGridRowNo).val();

    //   NewBuyer = $("#DDLBuyer").find('option:selected').val();
    //  NewBuyer = GetSelectedValue("Dv_Buyer");

    var rowCount = $('#GrdOtherStock tr').length;
    for (var k = 1; k < rowCount; k++) {
        var RowNO = k;

        // var Qty = $("#TxtStockQtyO" + k).val();
        var OldStyleId = $("#HStyleIdO" + RowNO).val();
        var OldAccId = $("#HFabIdO" + RowNO).val();
        var OldTypeId = $("#HPrintIdO" + RowNO).val();
        var OldSizeId = $("#HQualityIdO" + RowNO).val();
        var OldColourId = $("#HColourIdO" + RowNO).val();
        var OldKey_Number = $("#HKeyNumberO" + RowNO).val();
        var OldBuyerId = $("#HBuyerIDO" + RowNO).val();
        var Oldwidth = $("#HwidthIDO" + RowNO).val();
        var OldProcess = $("#HProcessIDO" + RowNO).val();
        var OldUOMID = $("#HUOMIDIDO" + RowNO).val();
        var OldChallanNo = "";
        var OldImport = $("#DDLPurchaseType").igCombo('value');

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
                , "OldImport": OldImport
                , "Oldwidth": Oldwidth
                , "NewWidth": NewWidth
                , "OldProcess": OldProcess
                , "OldUOMId": OldUOMID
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
    $("#Dv_Style").igCombo("text", '');
    $("#Dv_Style").igCombo("deselectAll");
    $("#Dv_KeyNumber").igCombo("text", '');
    $("#Dv_KeyNumber").igCombo("deselectAll");
    $("#Dv_Reference").igCombo("deselectAll");
    $("#Dv_Fabric").igCombo("deselectAll");
    $("#Dv_Print").igCombo("deselectAll");
    $("#Dv_Quality").igCombo("deselectAll");
    $("#Dv_Colour").igCombo("deselectAll");
    $("#Dv_Process").igCombo("deselectAll");
    $('#txtEwayBillNo').val('');
    $("#ddltaxJob").igCombo('value', 'J');
    $('#btnSave').show();
    $('#ChkExtra').prop('checked', false);

    $('#lblChallanQty').text(0);
    $('#lblChallanValue').text(0);

    $('#TxtTCSPer').val(0);
    $('#TxtTotalTCS').val(0);


    jQuery("#GrdIssueChallan").jqGrid("clearGridData");
    jQuery("#GrdIssueChallanDetail").jqGrid("clearGridData");
    $('#BtnExecute').show();
}
function ResetGeneralControl() {
    $("#Dv_Buyer").igCombo("deselectAll");
    $("#Dv_Style").igCombo("deselectAll");
    $("#Dv_KeyNumber").igCombo("deselectAll");
    $("#Dv_Fabric").igCombo("deselectAll");
    $("#Dv_Print").igCombo("deselectAll");
    $("#Dv_Quality").igCombo("deselectAll");
    $("#Dv_Colour").igCombo("deselectAll");
    $("#Dv_Process").igCombo("deselectAll");
    $("#Dv_Reference").igCombo("deselectAll");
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
    var IssueType = $("#HIssueType").val();
    var FromPrintChalanNo = $("#TxtPrintCHNo").val();
    var TOPrintChalanNo = $("#TxtTOPrintCHNo").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetAllTypeGRN",
            contentType: "application/json; charset=utf-8",
            data: {
                MatType: JSON.stringify(MatType), Compcode: JSON.stringify(Compcode), FromPrintChalanNo: JSON.stringify(FromPrintChalanNo),
                TOPrintChalanNo: JSON.stringify(TOPrintChalanNo), IssueType: JSON.stringify(IssueType)
            },
            dataType: "json",
            success: function (response) {

                if ((response.d).length == 0) {
                    alert('No Record to print !');
                    return;
                }

                $.each(response.d, function () {
                    if (this.DataId != '') {
                        PrintReport(this.DataId, Preview, "IGST", 0);
                    }
                    if (this.DataValue != '') {
                        PrintReport(this.DataValue, Preview, "SGST", 0);
                    }

                    if (this.LockedData != '') {
                        alert('Challan no.(s)  ( ' + this.LockedData + ')  Value Is Greater Than 50000, Pls Enter Eway Bill No., You Can Print only Store Copy.');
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
function BindHSNHelp(StyleId, FabId, PrintId, ColourId, QualityId) {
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
            Compcode: Compcode, FabId: FabId, PrintId: PrintId, ColourId: ColourId, QualityId: QualityId
        },
        colNames: ['Fabric', 'Print', 'Colour', 'Quality', 'Process', 'UOM', 'HSN Code', 'Rate'],
        colModel: [
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 150 },
            { name: 'Print', index: 'Print', align: 'left', width: 120 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 100 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 100 },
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
    var PType = $("#HPartyType").val();
    var ChallanType = '';
    if (PType == "INTERNAL") {
        ChallanType = ChallanNo.substring(0, 13);
    }
    else {
        ChallanType = ChallanNo.substring(0, 10);
    }
    var ChallanDt = $('#txtChallanDt').val();
    var Compcode = $("#HCompcode").val();
    var MatType = "F";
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
    // var Party = GetSelectedValue("Dv_Party");
    var IssueType = $("#HIssueType").val();

    $.ajax({
        type: 'POST',
        url: URL + "/GetPartyType",
        data: "{CompCode:" + JSON.stringify(Compcode) + ",Party:" + JSON.stringify(Party) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            // var PType = (response.d).toUpperCase();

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
                $("#ddltaxJob").igCombo('value', ' ');
                $("#DDLStatus").igCombo({ disabled: false });
            }
            else {
                if (IssueType.indexOf('DNWO') == -1) {
                    $('#DvTaxJob').show();
                    $("#DDLStatus").igCombo({ disabled: true });
                }
            }

        }
    });

}
function ValidateEditMode(ChallanDate, ChallanNo) {
    var IssueType = $("#HIssueType").val();

    var IssueTo = $("#DDLIssueTo").igCombo('value');
    $("#Dv_Party").igCombo({ disabled: true });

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
                if ((IssueTo == 2 || IssueTo == 3) && IssueType.indexOf('RSFC') == -1) {
                    $("#Dv_Party").igCombo({ disabled: false });
                }
                else {
                    $("#Dv_Party").igCombo({ disabled: true });
                }
            }
            else {
                Success = false;
                $('#txtEwayBillNo').prop('disabled', true);

                if ((IssueTo == 2 || IssueTo == 3) && IssueType.indexOf('RSFC') == -1) {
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
function ChangeOnBlurWidth(CurrQty, RowNo) {
    var IssueType = $("#HIssueType").val();
    if (IssueType == 'DNWO' || IssueType == 'RSFC') {
        return;
    }


    ROwHighLighted(RowNo);

    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');
    var Width = $("#TxtWidth" + RowNo).val();
    GetWidthWiseStock(RowNo);

    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];
        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
        if (SUniqueName == DUniqueName) {
            $("#TxtWidthDet" + CurrRow).val(Width);
        }
    }
}
function ChangeOnBlurSize(LSize, RowNo) {

    var IssueType = $("#HIssueType").val();
    if (IssueType == 'DNWO') {
        return;
    }

    if (LSize < 96) {
        alert('Size can`t be less than 96 !');
        $("#TxtL_Size" + RowNo).val(96);
        LSize = 96;
    }



    ROwHighLighted(RowNo);
    UpdateQtyONL_Size(RowNo);


    //var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    //var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');
    //var L_Size = $("#TxtL_Size" + RowNo).val();

    //for (var j = 0; j < idDetail.length; j++) {
    //    var CurrRow = idDetail[j];
    //    var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
    //    if (SUniqueName == DUniqueName) {
    //        $("#TxtL_SizeDet" + CurrRow).val(L_Size);
    //    }
    //}
}
function UpdateQtyONL_Size(RowNo) {
    var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');
    var TotalRequired = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalRequired1');
    var AlreadyIssue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'AlreadyIssue1');
    var L_Size1 = ($('#TxtL_Size' + RowNo).val().trim() == '' ? 100 : $('#TxtL_Size' + RowNo).val());
    if (L_Size1 == 0) {
        L_Size1 == 100;
    }

    if ($.isNumeric(L_Size1) == false)
        return;

    var ExtraSize = 100 - L_Size1;

    var ExtraQty = (parseFloat(TotalRequired) * ExtraSize) / 100;


    TotalRequired = parseFloat(TotalRequired) + parseFloat(ExtraQty);
    var BalQty = TotalRequired - parseFloat(AlreadyIssue);

    $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'TotalRequired', TotalRequired.toFixed(3));
    $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'BalQty', BalQty.toFixed(3));

    var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
    for (var j = 0; j < idDetail.length; j++) {
        var CurrRow = idDetail[j];
        var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
        var TotalRequiredDet = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'TotalRequired1');
        var AlreadyIssueDet = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'AlreadyIssue1');

        ExtraQty = (parseFloat(TotalRequiredDet) * ExtraSize) / 100;

        TotalRequiredDet = parseFloat(TotalRequiredDet) + parseFloat(ExtraQty);
        var BalQtyDet = TotalRequiredDet - parseFloat(AlreadyIssueDet);

        if (SUniqueName == DUniqueName) {
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'TotalRequired', TotalRequiredDet.toFixed(3));
            $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRow, 'BalQty', BalQtyDet.toFixed(3));
            $("#TxtL_SizeDet" + CurrRow).val(L_Size1);
        }
    }

}
function GetWidthWiseStock(RowNo) {

    var Compcode = $("#HCompcode").val();
    var FabID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID');
    var PrintID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID');
    var QualityID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID');
    var ColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
    var Style = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
    var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var Mode = $("#HMode").val();
    var ChallanNo = $("#LblChallanNo").text();

    var UOMID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOMID');
    var Process = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var SPLITGRN = $("#HSplitPer").val();
    var TRANSFERSTOCK = $("#HTransferPer").val();
    var Import = $("#DDLPurchaseType").igCombo('value');
    var CurrQty = $("#TxtCurrentIssue" + RowNo).val();
    var Knits_Flag = $("#HKnits_Flag").val();
    var IssueType = $("#HIssueType").val();
    var Width = $("#TxtWidth" + RowNo).val();
    var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');
    var ChallanDt = $("#txtChallanDt").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindWidthWiseStock",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(Compcode), FabID: JSON.stringify(FabID), PrintID: JSON.stringify(PrintID), QualityID: JSON.stringify(QualityID), ColorID: JSON.stringify(ColorID)
                , Key_Number: JSON.stringify(Key_Number), Style: JSON.stringify(Style), CurrQty: JSON.stringify(CurrQty), Mode: JSON.stringify(Mode)
                , ChallanNo: JSON.stringify(ChallanNo), Process: JSON.stringify(Process), UOMID: JSON.stringify(UOMID), SPLITGRN: JSON.stringify(SPLITGRN)
                , TRANSFERSTOCK: JSON.stringify(TRANSFERSTOCK), Import: JSON.stringify(Import), Knits_Flag: JSON.stringify(Knits_Flag)
                , IssueType: JSON.stringify(IssueType), Width: JSON.stringify(Width), ChallanDt: JSON.stringify(ChallanDt)
            },
            dataType: "json",
            //async: true,
            success: function (response) {
                var StockQty = response.d;
                $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'GrnBalQty', StockQty);
                $('#TxtCurrentIssue' + RowNo).val(0);

                var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
                for (var j = 0; j < idDetail.length; j++) {
                    var CurrRow = idDetail[j];
                    var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRow, 'UniqueName');
                    if (SUniqueName == DUniqueName) {
                        $('#GrdIssueChallanDetail').jqGrid('setCell', RowNo, 'GrnBalQty', StockQty);
                        $('#TxtCurrentIssueDet' + RowNo).val(0);
                    }
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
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
function GetDataForGrid() {
    var GridJdata = new Array();
    var LastIndex = 0;
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {
            var RowNo = j + 1;

            GridJdata[j] = {
                "AgainstItem": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'AgainstItem')
                , "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number')
                , "Edp_Number": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Edp_Number')
                , "StyleNo": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleNo')
                , "BuyerName": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BuyerName')
                , "Fabric": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Fabric')
                , "Print": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Print')
                , "Colour": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour')
                , "Quality": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Quality')
                , "Process": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process')
                , "UOM": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOM')
                , "TotalRequired": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalRequired')
                , "AlreadyIssue": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'AlreadyIssue')
                , "BalQty": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalQty')
                , "Width": $('#TxtWidth' + RowNo).val()
                , "L_Size": $('#TxtL_Size' + RowNo).val()
                , "GrnBalQty": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GrnBalQty')
                , "CurrentIssue": $('#TxtCurrentIssue' + RowNo).val()
                , "Remark": $('#TxtRemarks' + RowNo).val()
                , "FabID": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID')
                , "PrintID": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID')
                , "QualityID": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID')
                , "ColorID": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID')
                , "StyleId": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId')
                , "UOMID": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOMID')
                , "Po_no": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Po_no')
                , "Style_fab_id": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Style_fab_id')
                , "HSNCode": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'HSNCode')
                , "Rate": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Rate')
                , "GSTPer": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer')
                , "Value": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Value')
                , "CGSTRate": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'CGSTRate')
                , "CGSTValue": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'CGSTValue')
                , "SGSTRate": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SGSTRate')
                , "SGSTValue": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SGSTValue')
                , "IGSTRate": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'IGSTRate')
                , "IGSTValue": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'IGSTValue')
                , "IssueID": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'IssueID')
                , "CurrQty": $('#TxtCurrentIssue' + RowNo).val()
                , "Buyer": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Buyer')
                , "PO_id": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PO_id')
                , "PO_Fab_Issue_Id": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PO_Fab_Issue_Id')
                , "UniqueName": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName')
                , "Supp_Id": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Supp_Id')
                , "TCS_Value": $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TCS_Value')
            }
        }

        jQuery("#GrdIssueChallan").jqGrid("clearGridData");
        LastIndex = idDetails.length;
    }



    var ProcessType = $("#DDLType").igCombo('value');
    var IssueTo = $("#DDLIssueTo").igCombo('text');
    var Status = $("#DDLStatus").igCombo('value');
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var PartyId = $("#Dv_Party").igCombo('value');
    var Party = $("#Dv_Party").igCombo('text');
    var Buyerid = $("#Dv_Buyer").igCombo('value');
    var Buyer = $("#Dv_Buyer").igCombo('text');
    var StyleId = $("#Dv_Style").igCombo('value');
    var Style = $("#Dv_Style").igCombo('text');
    var KeyNumber = $("#Dv_KeyNumber").igCombo('value');
    var FabricId = $("#Dv_Fabric").igCombo('value');
    var Fabric = $("#Dv_Fabric").igCombo('text');
    var PrintId = $("#Dv_Print").igCombo('value');
    var Print = $("#Dv_Print").igCombo('text');
    var ColourId = $("#Dv_Colour").igCombo('value');
    var Colour = $("#Dv_Colour").igCombo('text');
    var QualityId = $("#Dv_Quality").igCombo('value');
    var Quality = $("#Dv_Quality").igCombo('text');
    var Process = $("#Dv_Process").igCombo('text');
    var UOMId = $("#Dv_UOM").igCombo('value');
    var UOM = $("#Dv_UOM").igCombo('text');
    var PO_No = $("#Dv_Reference").igCombo('value');


    GridJdata[LastIndex] = {
        "AgainstItem": ''
        , "Key_Number": KeyNumber
        , "Edp_Number": ''
        , "BuyerName": Buyer
        , "StyleNo": Style
        , "Fabric": Fabric
        , "Print": Print
        , "Colour": Colour
        , "Quality": Quality
        , "Process": Process
        , "UOM": UOM
        , "TotalRequired": 0
        , "AlreadyIssue": 0
        , "BalQty": 0
        , "Width": 0
        , "L_Size": 100
        , "GrnBalQty": 0
        , "CurrentIssue": 0
        , "Remark": ''
        , "FabID": FabricId
        , "PrintID": PrintId
        , "QualityID": QualityId
        , "ColorID": ColourId
        , "StyleId": StyleId
        , "UOMID": UOMId
        , "Po_no": PO_No
        , "Style_fab_id": '0'
        , "HSNCode": ''
        , "Rate": 0
        , "GSTPer": 0
        , "Value": 0
        , "CGSTRate": 0
        , "CGSTValue": 0
        , "SGSTRate": 0
        , "SGSTValue": 0
        , "IGSTRate": 0
        , "IGSTValue": 0
        , "IssueID": '0'
        , "CurrQty": 0
        , "Buyer": Buyerid
        , "PO_id": 0
        , "PO_Fab_Issue_Id": 0
        , "UniqueName": 0
        , "Supp_Id": 0
        , "TCS_Value": 0
    }


    return GridJdata;

}
function UpdateRecord(CurRowNO) {
    var ProcessType = $("#DDLType").igCombo('value');
    var IssueTo = $("#DDLIssueTo").igCombo('text');
    var Status = $("#DDLStatus").igCombo('value');
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var PartyId = $("#Dv_Party").igCombo('value');
    var Party = $("#Dv_Party").igCombo('text');
    var Buyerid = $("#Dv_Buyer").igCombo('value');
    var Buyer = $("#Dv_Buyer").igCombo('text');
    var StyleId = $("#Dv_Style").igCombo('value');
    var Style = $("#Dv_Style").igCombo('text');
    var KeyNumber = $("#Dv_KeyNumber").igCombo('value');
    var FabricId = $("#Dv_Fabric").igCombo('value');
    var Fabric = $("#Dv_Fabric").igCombo('text');
    var PrintId = $("#Dv_Print").igCombo('value');
    var Print = $("#Dv_Print").igCombo('text');
    var ColourId = $("#Dv_Colour").igCombo('value');
    var Colour = $("#Dv_Colour").igCombo('text');
    var QualityId = $("#Dv_Quality").igCombo('value');
    var Quality = $("#Dv_Quality").igCombo('text');
    var Process = $("#Dv_Process").igCombo('text');
    var UOMId = $("#Dv_UOM").igCombo('value');
    var UOM = $("#Dv_UOM").igCombo('text');
    var PO_No = $("#Dv_Reference").igCombo('value');

    if (Print == '') {
        Print = ' ';
    }

    if (Colour == '') {
        Colour = ' ';
    }
    if (Quality == '') {
        Quality = ' ';
    }

    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'Key_Number', KeyNumber);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'BuyerName', Buyer);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'StyleNo', Style);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'Fabric', Fabric);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'Print', Print);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'Colour', Colour);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'Quality', Quality);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'Process', Process);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'UOM', UOM);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'FabID', FabricId);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'PrintID', PrintId);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'QualityID', QualityId);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'ColorID', ColourId);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'StyleId', StyleId);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'UOMID', UOMId);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'Buyer', Buyerid);
    $('#GrdIssueChallan').jqGrid('setCell', CurRowNO, 'Po_no', PO_No);


}
function ValidateDuplicateRecord(CurrRow) {
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var NewProcessType = $("#DDLType").igCombo('value');
    var NewIssueTo = $("#DDLIssueTo").igCombo('text');
    var NewStatus = $("#DDLStatus").igCombo('value');
    var NewPurchaseType = $("#DDLPurchaseType").igCombo('value');
    var NewPartyId = $("#Dv_Party").igCombo('value');
    var NewParty = $("#Dv_Party").igCombo('text');
    var NewBuyerid = $("#Dv_Buyer").igCombo('value');
    var NewBuyer = $("#Dv_Buyer").igCombo('text');
    var NewStyleId = $("#Dv_Style").igCombo('value');
    var NewStyle = $("#Dv_Style").igCombo('text');
    var NewKeyNumber = $("#Dv_KeyNumber").igCombo('value');
    var NewFabricId = $("#Dv_Fabric").igCombo('value');
    var NewFabric = $("#Dv_Fabric").igCombo('text');
    var NewPrintId = $("#Dv_Print").igCombo('value');
    var NewPrint = $("#Dv_Print").igCombo('text');
    var NewColourId = $("#Dv_Colour").igCombo('value');
    var NewColour = $("#Dv_Colour").igCombo('text');
    var NewQualityId = $("#Dv_Quality").igCombo('value');
    var NewQuality = $("#Dv_Quality").igCombo('text');
    var NewProcess = $("#Dv_Process").igCombo('text');
    var NewUOMId = $("#Dv_UOM").igCombo('value');
    var NewUOM = $("#Dv_UOM").igCombo('text');


    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {
            var RowNo = idDetails[j];

            var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
            var FabID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID');
            var PrintID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID');
            var QualityID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID');
            var ColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
            var StyleId = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
            var UOMID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOMID');
            var Process = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
            if (CurrRow == RowNo)
                continue;

            if (NewKeyNumber == Key_Number && NewStyleId == StyleId && NewFabricId == FabID
                && NewPrintId == PrintID && NewColourId == ColorID && NewQualityId == QualityID && NewProcess == Process && NewUOMId == UOMID) {
                alert('Record Already Exist !');
                return false;
            }
        }
    }
}
function OpenSupplier(Ctrl, CurrRow) {


    var SupplierId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Supp_Id');
    $('#DvSupplier').igCombo('value', SupplierId);

    $("#DlgSupplier").dialog({
        title: "Supplier Detail!",
        width: 450,
        height: 150,
        resizable: false,
        modal: true,
        autoOpen: true,
        buttons: {
            "Ok": function () {
                var Suppliername = $('#DvSupplier').igCombo('text');
                var SupplierId = $('#DvSupplier').igCombo('value');

                if (Suppliername.trim() == '') {
                    Suppliername = 'Supplier Name';
                    SupplierId = 0;
                }
                $(Ctrl).text(Suppliername);
                $(Ctrl).attr('title', Suppliername);
                $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'Supp_Id', SupplierId);

                var idDetail = jQuery("#GrdIssueChallanDetail").getDataIDs();
                var SUniqueName = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueName');


                for (var j = 0; j < idDetail.length; j++) {
                    var CurrRowDet = idDetail[j];
                    var DUniqueName = $('#GrdIssueChallanDetail').jqGrid('getCell', CurrRowDet, 'UniqueName');

                    if (SUniqueName == DUniqueName) {
                        $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRowDet, 'Sup_Name', Suppliername);
                        $('#GrdIssueChallanDetail').jqGrid('setCell', CurrRowDet, 'Supp_Id', SupplierId);
                    }
                }


                $(this).dialog("close");
            },
            "Cancel": function () {
                $(this).dialog("close");

            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    setTimeout(function () {
        $(Ctrl).focus();
    }, 200);

}
function getUserIP(onNewIP) { //  onNewIp - your listener function for new IPs
    //compatibility for firefox and chrome
    var myPeerConnection = window.RTCPeerConnection || window.mozRTCPeerConnection || window.webkitRTCPeerConnection;
    var pc = new myPeerConnection({
        iceServers: []
    }),
        noop = function () { },
        localIPs = {},
        ipRegex = /([0-9]{1,3}(\.[0-9]{1,3}){3}|[a-f0-9]{1,4}(:[a-f0-9]{1,4}){7})/g,
        key;

    function iterateIP(ip) {
        if (!localIPs[ip]) onNewIP(ip);
        localIPs[ip] = true;
    }

    //create a bogus data channel
    pc.createDataChannel("");

    // create offer and set local description
    pc.createOffer(function (sdp) {
        sdp.sdp.split('\n').forEach(function (line) {
            if (line.indexOf('candidate') < 0) return;
            line.match(ipRegex).forEach(iterateIP);
        });

        pc.setLocalDescription(sdp, noop, noop);
    }, noop);

    //listen for candidate events
    pc.onicecandidate = function (ice) {
        if (!ice || !ice.candidate || !ice.candidate.candidate || !ice.candidate.candidate.match(ipRegex)) return;
        ice.candidate.candidate.match(ipRegex).forEach(iterateIP);
    };
}


//function OpenLotDetail(RowNo, Type) {
    
//    var GridJdata = new Array();
//    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

//    var Arrindex = 0;
//    var TotatQty = 0;

//    var CurrFabID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID');
//    var CurrPrintID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID');
//    var CurrQualityID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID');
//    var CurrColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');

//    for (var j = 0; j < idDetails.length; j++) {
//        var CurrRow = idDetails[j];

//        var FabID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID');
//        var PrintID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID');
//        var QualityID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID');
//        var ColorID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID');
//        var RowwiseQty = ($('#TxtCurrentIssue' + CurrRow).val().trim() == '' ? 0 : $('#TxtCurrentIssue' + CurrRow).val());

//        if (CurrFabID == FabID && CurrPrintID == PrintID && CurrColorID == ColorID && CurrQualityID == QualityID) {
//            TotatQty += parseFloat(RowwiseQty);
//        }

//    }

//    //  var CurrIssueQty = parseFloat($('#TxtCurrentIssue' + RowNo).val().trim() == '' ? '0' : $('#TxtCurrentIssue' + RowNo).val());

//    if (TotatQty == 0) {
//        alert('Please enter Qty to Decide Lot !');
//        return;
//    }

//    var FabID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID');
//    var PrintID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID');
//    var ColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
//    var QualityID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID');

//    $("#DVLotDetail").data('TotatQty', TotatQty);

//    $("#DVLotDetail").data('MainRowNo', RowNo);
//    $("#DVLotDetail").data('FabID', FabID);
//    $("#DVLotDetail").data('PrintID', PrintID);
//    $("#DVLotDetail").data('ColorID', ColorID);
//    $("#DVLotDetail").data('QualityID', QualityID);

//    BindLotGrid(FabID, PrintID, ColorID, QualityID, '');

//    $("#DVLotDetail").dialog({
//        title: "Lot Details... ! Total Qty : ( " + TotatQty + ' )',
//        width: 530,
//        height: 462,
//        resizable: false,
//        modal: true,
//        autoOpen: true,
//        buttons: {
//            "Save": function () {
//                SaveLotDetail();
//            },
//            "Cancel": function () {
//                $(this).dialog("close");

//            }
//        }, position: ['center', 'center']

//    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
//}

function OpenLotDetail(RowNo, Type) {
 
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var TotatQty = 0;
    var ChallanNo = $('#LblChallanNo').text();
    var CurrFabID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID');
    var CurrPrintID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID');
    var CurrQualityID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID');
    var CurrColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
    var CurrStyleId = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
    var CurrKey_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var FabID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabID');
        var PrintID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintID');
        var QualityID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityID');
        var ColorID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColorID');
        var StyleId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId');
        var Key_Number = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number');
        var RowwiseQty = ($('#TxtCurrentIssue' + CurrRow).val().trim() == '' ? 0 : $('#TxtCurrentIssue' + CurrRow).val());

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



function BindLotGrid(Fabric, Print, Colour, Quality, ChallanNo) {
    var Compcode = $("#HCompcode").val();
    var Compname = $("#HCompname").val();

    $('#GrdLotEntry').jqGrid('GridUnload');
    $("#GrdLotEntry").jqGrid({
        url: URL + "/BindLotEntry",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Fabric: Fabric, Print: Print, Colour: Colour, Quality: Quality, ChallanNo: ChallanNo, Compcode: Compcode, Compname: Compname },
        colNames: ['Fabric', 'Print', 'Colour', 'Quality', 'Lot No.', 'Qty'],
        colModel: [

            { name: 'Fabric', index: 'Fabric', align: 'right', width: 100, hidden: true },
            { name: 'Print', index: 'Print', align: 'right', width: 100, hidden: true },
            { name: 'Colour', index: 'Colour', align: 'right', width: 100, hidden: true },
            { name: 'Quality', index: 'Quality', align: 'right', width: 100, hidden: true },
            { name: 'Lot_No', index: 'Lot_No', align: 'right', width: 500, formatter: TxtLot_No },
            { name: 'LotQty', index: 'LotQty', align: 'right', width: 100, formatter: TxtLotQty },
        ],

        height: 280,
        width: 500,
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
            CalculateLotEntryFooter('');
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

function TxtLot_No(cellvalue, options, rowObject) {
    StrCtrl = '<input type="text" id="TxtLot_No-' + options.rowId + '" value="' + rowObject.Lot_No + '" class="txtLeftsmallGrid"  onclick="select();">';
    return StrCtrl;
}
function TxtLotQty(cellvalue, options, rowObject) {
    StrCtrl = '<input type="text" id="TxtLotQty-' + options.rowId + '" value="' + rowObject.LotQty + '" ';
    StrCtrl += 'class="txtsmallGrid"  onclick="select();" onchange="CalculateLotEntryFooter(this);">';
    return StrCtrl;
}
function GetGridValue(Type) {

    var idDetails = jQuery("#GrdLotEntry").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    var j = 0;

    if (Type == 0) {

        for (var j = 0; j < idDetails.length; j++) {
            var ids = idDetails[j];

            GridJdata[Arrindex] = {

                "Fabric": $('#GrdLotEntry').jqGrid('getCell', ids, 'Fabric')
                , "Print": $('#GrdLotEntry').jqGrid('getCell', ids, 'Print')
                , "Colour": $('#GrdLotEntry').jqGrid('getCell', ids, 'Colour')
                , "Quality": $('#GrdLotEntry').jqGrid('getCell', ids, 'Quality')
                , "Lot_No": $('#TxtLot_No-' + ids).val()
                , "LotQty": $('#TxtLotQty-' + ids).val()
            }
            Arrindex += 1;
        }
    }
    else {
        for (var j = 0; j < idDetails.length; j++) {
            var ids = idDetails[j];


            if ($('#TxtLotQty-' + ids).val().trim() != 0 && $('#TxtLotQty-' + ids).val().trim() != '') {

                GridJdata[Arrindex] = {

                    "Fabric": $('#GrdLotEntry').jqGrid('getCell', ids, 'Fabric')
                    , "Print": $('#GrdLotEntry').jqGrid('getCell', ids, 'Print')
                    , "Colour": $('#GrdLotEntry').jqGrid('getCell', ids, 'Colour')
                    , "Quality": $('#GrdLotEntry').jqGrid('getCell', ids, 'Quality')
                    , "Lot_No": $('#TxtLot_No-' + ids).val()
                    , "LotQty": $('#TxtLotQty-' + ids).val()
                }
                Arrindex += 1;
            }
        }
    }

    if (Type == 0) {

        var FabID = $("#DVLotDetail").data('FabID');
        var PrintID = $("#DVLotDetail").data('PrintID');
        var ColorID = $("#DVLotDetail").data('ColorID');
        var QualityID = $("#DVLotDetail").data('QualityID');

        GridJdata[Arrindex] = {

            "Fabric": FabID
            , "Print": PrintID
            , "Colour": ColorID
            , "Quality": QualityID
            , "Lot_No": ''
            , "LotQty": 0
        }
    }
    return GridJdata;
}
function SaveLotDetail() {
    var GridLotdata = GetGridValue(1);
    var ChallanNo = $('#LblChallanNo').text();
    var Compcode = $("#HCompcode").val();
    var Compname = $("#HCompname").val();

    var MFabID = $("#DVLotDetail").data('FabID');
    var MPrintID = $("#DVLotDetail").data('PrintID');
    var MColorID = $("#DVLotDetail").data('ColorID');
    var MQualityID = $("#DVLotDetail").data('QualityID');

    $.ajax({
        type: 'POST',
        url: URL + "/SaveLotRecord",
        data: "{GridLotdata:" + JSON.stringify(GridLotdata) + ",ChallanNo:" + JSON.stringify(ChallanNo) +
            ",Compcode:" + JSON.stringify(Compcode) + ",Compname:" + JSON.stringify(Compname) +
            ",MFabID:" + JSON.stringify(MFabID) + ",MPrintID:" + JSON.stringify(MPrintID) +
            ",MColorID:" + JSON.stringify(MColorID) + ",MQualityID:" + JSON.stringify(MQualityID) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            alert('Record saved successfully !');
        }
    });
}
function CalculateLotEntryFooter(Ctrl) {
    var idDetails = jQuery("#GrdLotEntry").getDataIDs();

    var MainRowNo = $("#DVLotDetail").data('MainRowNo');

    var Quantity = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];
        Quantity += parseFloat($('#TxtLotQty-' + CurrRow).val().trim() == '' ? '0' : $('#TxtLotQty-' + CurrRow).val());
    }

    var CurrIssueQty = $("#DVLotDetail").data('TotatQty');

    //var CurrIssueQty = parseFloat($('#TxtCurrentIssue' + MainRowNo).val().trim() == '' ? '0' : $('#TxtCurrentIssue' + MainRowNo).val());

    if (Ctrl != '') {
        if (CurrIssueQty < Quantity) {
            alert('Can`t enter more than Curr issue Qty !');
            var CurrLotQty = $(Ctrl).val();
            $(Ctrl).val(0);
            Quantity = Quantity - CurrLotQty;
            $(Ctrl).focus();
        }
    }

    $('#GrdLotEntry').jqGrid('footerData', 'set', { Lot_No: 'Total Qty' });
    $('#GrdLotEntry').jqGrid('footerData', 'set', { LotQty: Quantity });

}
function OpenDeallocate(RowNo, Type) {

    var CurrQty = $('#TxtCurrentIssue' + RowNo).val();
    var CurrFabID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'FabID');
    var CurrPrintID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PrintID');
    var CurrQualityID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'QualityID');
    var CurrColorID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'ColorID');
    var Buyer = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Buyer');
    var CurrStyleId = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleId');
    var CurrUOMID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UOMID');

    var CurrPo_no = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Po_no');
    var CurrAgainstItem = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'AgainstItem');
    var CurrKey_Number = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Key_Number');
    var CurrStyleNo = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'StyleNo');
    var CurrFabric = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Fabric');
    var CurrPrint = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Print');
    var CurrColour = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Colour');
    var CurrQuality = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Quality');
    var CurrProcess = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Process');
    var IssueID = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'IssueID');
    var PO_Fab_Issue_Id = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PO_Fab_Issue_Id');
    var PO_id = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'PO_id');

    var UniqueName = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'UniqueName');



    $("#DVDeallocation").data('PO_No', CurrPo_no);
    $("#DVDeallocation").data('Fabric', CurrFabID);
    $("#DVDeallocation").data('Print', CurrPrintID);
    $("#DVDeallocation").data('Colour', CurrColorID);
    $("#DVDeallocation").data('Quality', CurrQualityID);
    $("#DVDeallocation").data('UOM', CurrUOMID);
    $("#DVDeallocation").data('Process', CurrProcess);

    $("#DVDeallocation").data('BuyerId', Buyer);
    $("#DVDeallocation").data('Style', CurrStyleId);
    $("#DVDeallocation").data('Key_Number', CurrKey_Number);
    $("#DVDeallocation").data('Issue_Id', IssueID);
    $("#DVDeallocation").data('PO_Fab_Issue_Id', PO_Fab_Issue_Id);
    $("#DVDeallocation").data('CurrQty', CurrQty);
    $("#DVDeallocation").data('PO_id', PO_id);
    $("#DVDeallocation").data('UniqueName', UniqueName);
    $("#DVDeallocation").data('AgainstItem', CurrAgainstItem);

    var ShowItem = CurrPo_no + ' ' + CurrAgainstItem + ' ' + CurrKey_Number + ' ' + CurrStyleNo + ' ' + CurrFabric + ' ' + CurrPrint + ' ' + CurrColour + ' ';
    ShowItem += CurrQuality + ' ' + CurrProcess;

    $('#LblItem').text(ShowItem);

    $("#DVDeallocation").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 500,
        height: 'auto',
        title: 'Deallocation Qty from Challan...To be Deallocate Qty ( ' + CurrQty + ' )',
        position: ['center', 'center'],
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function RebindGrid() {
    var IssueType = $("#HIssueType").val();

    var ChallanType = $("#DDLIssueTo").find("option:selected").val();
    var Party = GetSelectedValue("Dv_Party");

    var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");
    var Type = $("#DDLType").igCombo('value');
    var PurStatus = $("#DDLStatus").igCombo('text');
    var PurchaseType = $("#DDLPurchaseType").igCombo('value');
    var IssueTo = $("#DDLIssueTo").igCombo('text');

    var Party = GetSelectedValue("Dv_Party");
    var Buyer = GetSelectedValue("Dv_Buyer");
    var Style = GetSelectedItemfromDropDown("Dv_Style");
    var Key_Number = GetSelectedItemfromDropDown("Dv_KeyNumber");
    var ReferenceNo = GetSelectedItemfromDropDown("Dv_Reference");

    var AccIds = GetSelectedItemfromDropDown("Dv_Fabric");
    var Typeids = GetSelectedItemfromDropDown("Dv_Print");
    var Sizeids = GetSelectedItemfromDropDown("Dv_Quality");
    var colourids = GetSelectedItemfromDropDown("Dv_Colour");
    var Process = GetSelectedItemfromDropDown("Dv_Process");
    var Po_no = $('#DVDeallocation').data('Po_no');


    $('#lblChallanQty').text(0);
    $('#lblChallanValue').text(0);


    //  BindDetailGrid(11, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, Po_no, AccIds, Typeids, Sizeids, colourids, Process);
    BindGrid(5, Type, PurStatus, PurchaseType, IssueTo, Party, Buyer, Style, Key_Number, Po_no, AccIds, Typeids, Sizeids, colourids, Process);


}
function OpenEwayBill(ChallanNo, EwayBillNo, TaskType) {
    var Compcode = $("#HCompcode").val();
    var page = "";
    page = PadsURL + "/Forms/GIMSEWAYBILL/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "";
    page += "&MatType=F&ChallanType=0&EwayBillNo=" + EwayBillNo + "&TaskType=" + TaskType + " ";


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


    //  window.open(page, 'popup_window' + ChallanNo, 'width=800,height=400,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,titlebar=0,location=no,scrollbars=1')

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
                    page += "&MatType=F&PrintType=" + PrintType + "";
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

    if (challanNo.indexOf('SF') > -1) {
        $('#TxtTCSPer').prop('disabled', false);
        // $('#TxtTCS').prop('disabled', false);
    }
    else {
        $('#TxtTCSPer').prop('disabled', true);
        //  $('#TxtTCS').prop('disabled', true);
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

function DeleteChallanLotDetailTempData() {
    
    $.ajax({
        type: 'POST',
        url: URL + "/DeleteChallanLotDetailTempData",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
           
        }
    });
}


window.closeLeftOverDashboard = closeLeftOverDashboard