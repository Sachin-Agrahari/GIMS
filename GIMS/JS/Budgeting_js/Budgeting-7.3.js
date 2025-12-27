var URL = "BudgetingJS.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
//RowColor Explain
//0 For  Save 
//2 For  Delete
//3 For  Cancelled
var Count = 0;
var oldRate = 0;
$(document).ready(function () {
    ReadyEvent();
});

function OnLoadCallEditMethod(CompCode, Company, Factory, Username, Compname, Key_number, MatType, PCDDate, SamePremises, Style, POLOCKPer, POREFRESH) {
    //loadJS('/JS/API/Party_Js.js');

    $("#jqxBudReport").jqxMenu({ width: '70', height: '23px' });
    //  exploreFolder();

    $('#DDL_Item').jqxComboBox({ source: null, placeHolder: 'Item...', width: 125 });
    $('#DDL_Item_detail').jqxComboBox({ source: null, placeHolder: 'Item...', width: 125 });

    if (Key_number == '') {
        alert('Key Number Not Found !');
        return;
    }

    if (CompCode == '') {
        alert('Session Expired !');
        return;
    }

    $("#Dv_Warning").dialog({
        autoOpen: false,
        height: 'auto',
        width: 350,
        modal: true,
        resizable: false,
        buttons: {
            "Show History": function () {

                var page = "/ExportOrder/Report/History/CostComparisionHistory.aspx?KeyNo=" + Key_number + "&MatType=A&Accessory=FINISHING&Top=10";
                window.open(page, 'popup_windowHistory', 'width=800,height=600,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

                return false;
            },
            Cancel: function () {
                $(this).dialog("close");
            }
        },
        close: {}
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    $("#HPOLockPer").val(POLOCKPer);
    $("#HMatType").val(MatType);
    $("#HCompcode").val(CompCode);
    $("#HKey_Number").val(Key_number);

    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);

    $("#HStyle").val(Style);

    BindHeader();
    //BindBudgetingGrid(0, MatType);
    ActiveTab(MatType, 0);

    BindAuthPerson(0);
    BindUOM(0);
    BindProcess(0)
    var PCDDate = new Date(PCDDate);

    $('#txtpcdDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", PCDDate);

    $('#txtApprovedDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtApprovedDate_detail').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#BtnShowPO").hide();

    if (SamePremises == "0") {
        $("#BtnFinalSave").hide();
        $("#BTNAddEDp").hide();
        $(":input").attr("disabled", "disabled");
    }

    if (POREFRESH == "1" && SamePremises == "1")
        $("#BtnShowPO").show();

    BindBreakupColour();
    BindBreakupPrint();

    $('#_DVBuyerImport').jqxComboBox({ source: null, placeHolder: 'Buyer', width: 150 });
    $('#_DVStyleImport').jqxComboBox({ source: null, placeHolder: 'Style', width: 150 });
    $('#_DVKey_NumberImport').jqxComboBox({ source: null, placeHolder: 'Key Number', width: 150 });

    $("#BtnUpload").click(function () {

        var Style = $("#HStyle").val();
        var Key_number = $("#LblKey_number").text();
        var StyleName = $("#LblStyle").text();

        var page = "/UploadDocument/UploadDocNew.aspx?KeyNo=" + Key_number + "&StyleNo=" + Style + "&StyleName=" + StyleName;

        //page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=";
        $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
            .dialog({
                autoOpen: false,
                modal: false,
                resizable: true,
                position: ['center', 'center'],
                height: 500,
                width: 650,
                title: "Document Uploader",
                of: window,
                collision: "none"
                , create: function (event, ui) {
                    $(event.target).parent().css('position', 'fixed');
                }

            });

        $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });
    // BindBudgetingGrid();
}

function ReadyEvent() {

    $('#txtRequired_In_house_Date').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $('#txtMustOrderDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $('#txtpcdDate_detail').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#DDLMatType").change(function () {
        BindItem($(this).find('option:selected').val(), 0, 1, 0);
    });
    // $('#DDL_Item').change(function () {
    //    $('#TxtItem').val($(this).find('option:selected').text());
    //});
    $('#DDL_AuthPer').change(function () {
        $('#TxtAuthPer').val($(this).find('option:selected').text());
    });

    $('#DDL_Approved').change(function () {
        $('#TxtApproved').val($(this).find('option:selected').text());
    });

    $('#DDL_Approved_detail').change(function () {
        $('#TxtApproved_detail').val($(this).find('option:selected').text());
    });

    $('#DDL_Purchasetype').change(function () {
        var Matype = $("#HMatType").val();
        if (Matype == "F") {
            if ($('#DDL_Purchasetype').find('option:selected').val() == "1")
                $("#txtLeadTime").val("60");
            else
                $("#txtLeadTime").val("45");
        }
        else {
            GetLeadTime();
        }

    });
    //$("#TxtItem").bind("keyup click", function (e) {
    //    SearchFromDropDown("#DDL_Item", $(this).val());
    //    ExpandDropdown("#DDL_Item", "#TxtItem");
    //});
    $("#TxtAuthPer").bind("keyup click", function (e) {
        SearchFromDropDown("#DDL_AuthPer", $(this).val());
        ExpandDropdown("#DDL_AuthPer", "#TxtAuthPer");
    });

    $("#TxtApproved").bind("keyup click", function (e) {
        SearchFromDropDown("#DDL_Approved", $(this).val());
        ExpandDropdown("#DDL_Approved", "#TxtApproved");
    });

    $("#TxtApproved_detail").bind("keyup click", function (e) {
        SearchFromDropDown("#DDL_Approved_detail", $(this).val());
        ExpandDropdown("#DDL_Approved_detail", "#TxtApproved");
    });

    $("#TxtAuthPer_detail").bind("keyup click", function (e) {
        SearchFromDropDown("#DDL_AuthPer_detail", $(this).val());
        ExpandDropdown("#DDL_AuthPer_detail", "#TxtAuthPer_detail");
    });

    $("#BTNAddEDp").click(function () {
        $("#BTNUpdate").val('Add');
        $("#BtnDelete").hide();
        $(".TbLPanel").show();
        $("#HSelectedRow").val(0);
        var MatType = $("#HMatType").val();
        BindItem(MatType, 0, 1, 0);
        Refresh();
        $('#ChkFabaccBreakup').prop('checked', false);
        $("#GridBreakup").hide();
        $("#DDL_Item").jqxComboBox({ disabled: false });
    });

    $("#btnAddBud").click(function () {

        $("#HSelectedRowdetail").val(0);

        $("#BTNUpdateBreakup").val('Add');
        $(".TbLPanelDetail").show();
        var MatType = "A";// $("#HMatType").val();
        //        $("#HMatType").val(MatType);     
        var GroupAccessory = $("#dv_BudDetail").data('GroupAccessory');
        BindItem(MatType, 0, 2, GroupAccessory);
        RefreshBreakup();
        $("#DDLMatType_detail").val(MatType).find('option:selected');

    });

    $("#BtnShowPO").click(function () {
        $("#dv_PO_popup").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 380,
            width: 1030,
            title: "PO LIST"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        BindPOLockGrid()

    });

    $("#BTNUpdate").click(function () {


        var CurrRowNo = $("#HSelectedRow").val();

        var CurrBudId = $('#GrdMainBudgeting').jqGrid('getCell', CurrRowNo, 'BudId');
        var Matype = $("#HMatType").val();
        var TxtRate = $("#TxtRate").val();

        if ($("#BTNUpdate").val() == 'Update' && CurrBudId != '0' && oldRate != '0' && Matype != "F") {
            alert("Updation not allowed");
            return;
        }

        var ItemType = $('#DDLMatType').find('option:selected').text();
        var Item = "0";
        if ($("#DDL_Item").jqxComboBox('getSelectedItem') != null) {
            Item = $("#DDL_Item").jqxComboBox('val');
        }
        var Key_Number = $('#LblKey_number').text();
        GetGridSave();

        if ($("#DDL_TBC").find('option:selected').val() == 1 && $("#txtTBC_Date").val() == "") {
            alert("Please Enter To Be Confirmed Date");
            return;
        }


        if (GetAvg(Key_Number) == false)
            return;

        if (validate() == false)
            return;

        if (ValidateAddGrid() == false)
            return;

        if (MinRate(ItemType, $("#DDL_Item").jqxComboBox('getSelectedItem').label, Key_Number) == false) {
            return;
        }


        if ($('#HPOLockPer').val() == "0") {

            if (ValidateRate(ItemType, Item, Key_Number) == false) {
                return;
            }
            // if (ValidateCost(1) == false)
            //      return;
        }
        else {

            var ApprovedRemark = $('#txtApprovedRemark')
            var DDL_Approved = $("#DDL_Approved");
            var ExtraQtyLock = $("#HExtraQtyLock").val();

            if (ExtraQtyLock == "1") {

                if (DDL_Approved.find('option:selected').val() == "0") {
                    alert("Please Select Approved by !");
                    DDL_Approved.focus();
                    DDL_Approved.addClass('Error');
                    return false;
                }
                else {
                    DDL_Approved.removeClass('Error');
                }

                if (ApprovedRemark.val() == "") {
                    alert("Enter Approved Remark");
                    ApprovedRemark.focus();
                    ApprovedRemark.addClass('Error');
                    return;
                }
                else {
                    ApprovedRemark.removeClass('Error');
                }
            }

            //if (ExtraQtyLock == "1") {
            //    var DDL_Approved = $('#DDL_Approved').val();
            //    var ApprovedRemark = $('#txtApprovedRemark').val();
            //    alert(DDL_Approved);
            //    if (DDL_Approved == "" || DDL_Approved == "-Select-") {
            //        alert("Select Approved By");
            //        return;
            //    }
            //    if (ApprovedRemark == "") {
            //        alert("Enter Approved Remark");
            //        return;
            //    }
            //}
        }

        var ItemId = $("#DDL_Item").jqxComboBox('val');
        if (ItemId == 925) {
            $("#Lblmsg").text('O/H already included in FACTORY OVERHEAD');
            $("#DVConfirm").dialog({
                title: "Warning !",
                width: 380,
                height: 140,
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 'center'],
                buttons: {
                    "Add More O/H": function () {
                        $("#HLoseFlag").val(1);
                        GetGridData();

                        var Matype = $("#HMatType").val();
                        BindItem(Matype, 0, 1, 0);
                        $("#BTNUpdate").val('Add');
                        $("#BtnDelete").hide();
                        Refresh();
                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");
                        return;
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri")
                .css("padding-left", "7px").css("font-weight", "bold");
        }
        else {
            $("#HLoseFlag").val(1);
            GetGridData();

            var Matype = $("#HMatType").val();
            BindItem(Matype, 0, 1, 0);
            $("#BTNUpdate").val('Add');
            $("#BtnDelete").hide();
            Refresh();
        }
    });

    $("#BTNUpdateBreakup").click(function () {

        if (ValidateAddGrid_Detail() == false)
            return;

        if (validateBreakup() == false)
            return;
        GetGridDataBreakup();
        RefreshBreakup();
    });
    $("#btnSaveDetail").click(function () {

        SaveGridDataBreakup();
    });
    $("#BtnDelete").click(function () {

        if (ValidateAddGrid() == false)
            return;

        var Fabric = ""
        if ($("#DDL_Item").jqxComboBox('getSelectedItem') != null) {
            Fabric = $("#DDL_Item").jqxComboBox('getSelectedItem').value;
        }

        var Matype = $("#HMatType").val();

        if (Fabric == "858" && Matype != "F") {
            alert("Finishing can't be delete");
            return;
        }

        if (Fabric == "857" && Matype != "F") {
            alert("Sewing can't be delete");
            return;
        }

        DeleteSigned();
        $("#HLoseFlag").val(1);

        if ($('#BtnDelete').val() == 'Delete')
            $('#BtnDelete').val('Undo');
        else
            $('#BtnDelete').val('Delete');

        BindItem(Matype, 0, 1, 0);
        $("#BTNUpdate").val('Add');
        $("#BtnDelete").hide();
        Refresh();

    });

    $("#BtnFinalSave").click(function () {
        if (ValidateGrid() == false)
            return;

        GetGridSave();

        var Matype = $("#HMatType").val();
        var TRate = $("#HT_Rate").val();
        var FOB = $("#HT_FOB").val();

        var AccCount = $("#HAccFlag").val();
        var FabCount = $("#HFabFlag").val();
        var ProCount = $("#HProdFlag").val();
        var OtherCount = $("#HOtherFlag").val();

        if (FabCount == 0) {
            alert('Please Add Fabric Record !');
            return;
        }

        if (AccCount == 0) {
            alert('Please Add Accessory Record !');
            return;
        }
        if (ProCount == 0) {
            alert('Please Add Production Record !');
            return;
        }

        if (OtherCount == 0) {
            alert('Please Add Other Record !');
            return;
        }




        // if (ValidateCost(0) == false)
        //  return;
        ValidateCost(0);

        //var Fabric_Cost = parseFloat($("#HFabric_Cost").val() == "" ? "0" : $("#HFabric_Cost").val());
        //var Accessory_Cost = parseFloat($("#HAccessory_Cost").val() == "" ? "0" : $("#HAccessory_Cost").val());
        //var Production_Cost = parseFloat($("#HProduction_Cost").val() == "" ? "0" : $("#HProduction_Cost").val());
        //var Other_Cost = parseFloat($("#HOther_Cost").val() == "" ? "0" : $("#HOther_Cost").val());
        //var SEGMENTS = $("#HSEGMENTS").val(this.SEGMENTS);

        //if (Matype == "F") {
        //    var FRate = parseFloat(TRate) > parseFloat(Fabric_Cost) ? parseFloat(TRate) : parseFloat(Fabric_Cost)
        //    if (FOB < (FRate + Accessory_Cost + Production_Cost + Other_Cost)) {
        //        alert("Total Budgeting Cost Exceding FOB " + FOB);
        //        return;
        //    }
        //}

        //if (Matype == "A") {
        //    var FRate = parseFloat(TRate) > parseFloat(Accessory_Cost) ? parseFloat(TRate) : parseFloat(Accessory_Cost)
        //    if (FOB < (FRate + Fabric_Cost + Production_Cost + Other_Cost)) {
        //        alert("Total Budgeting Cost Exceding FOB " + FOB);
        //        return;
        //    }
        //}

        //if (Matype == "P") {
        //    var FRate = parseFloat(TRate) > parseFloat(Production_Cost) ? parseFloat(TRate) : parseFloat(Production_Cost)
        //    if (FOB < (FRate + Fabric_Cost + Accessory_Cost + Other_Cost)) {
        //        alert("Total Budgeting Cost Exceding FOB " + FOB);
        //        return;
        //    }
        //}

        //if (Matype == "O") {
        //    var FRate = parseFloat(TRate) > parseFloat(Other_Cost) ? parseFloat(TRate) : parseFloat(Other_Cost)
        //    if (FOB < (FRate + Fabric_Cost + Accessory_Cost + Production_Cost)) {
        //        alert("Total Budgeting Cost Exceding FOB " + FOB);
        //        return;
        //    }
        //}

        var FOB = $("#HT_FOB").val();
        var FRate = $("#HT_FRate").val();
        var FabPer = (FRate * 100.0) / FOB;
        if (FabPer > 40) {

            $("#Lblmsg").html('Fabric budgeting > <span style="color:red;" >' + FabPer.toFixed(2) + '%</span> you still want to continue');
            $("#DVConfirm").dialog({
                title: "Warning !",
                width: 380,
                height: 140,
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 'center'],
                buttons: {
                    "Confirm": function () {
                        $(this).dialog("close");
                        Save()
                    },
                    "Cancel": function () {
                        $(this).dialog("close");
                        return;
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri")
                .css("padding-left", "7px").css("font-weight", "bold");

        }
        else {
            Save();
        }






    });

    function Save() {

        if (ValidateBudgetingCost() == true) {
            $("#Lblmsg").text('Are you want to Final Save !');
        }


        var idDetails = $('#GrdMainBudgeting').getGridParam('data');

        var Style_Category = $("#HStyle_Category").val();

        if (Style_Category == 1) {
            var CheckThread = 0, CheckEmb = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var currRow = idDetails[j]._id_;
                var MatType = idDetails[j].MatType;
                var FabricID = idDetails[j].FabricID;

                if (GetRequireSubAccessory(idDetails[j].Fabric, FabricID, MatType, idDetails[j].BreakupData) == false) {
                    var r = confirm($("#Lblmsg").text());
                    $("#Lblmsg").text('');
                    if (r == true) {
                        OpenBreakupPopup(currRow, FabricID, FabricID);
                        return;
                    }
                }

                if (idDetails[j].MatType.toString().toUpperCase() != "FABRIC") {
                    if (idDetails[j].FabricID == "1025")
                        CheckThread = 1;

                    if (idDetails[j].FabricID == "266" || idDetails[j].FabricID == "923" || idDetails[j].FabricID == "924")
                        CheckEmb = 1;
                }

            }

            if (CheckThread == 0) {
                alert("Thread Cost Required in Embroidery Style");
                return;
            }

            if (CheckEmb == 0) {
                alert("Embroidery Cost Required in Embroidery Style");
                return;
            }
        }


        $("#Lblmsg").text('Are you want to Final Save !');

        $("#DVConfirm").dialog({
            title: "Warning !",
            width: 380,
            height: 140,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            buttons: {
                "Yes": function () {
                    SaveRecord(0);
                    $("#HLoseFlag").val(0);
                    $(this).dialog("close");
                },
                "No": function () {
                    $(this).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    }

    $('#nav #liAccessory').click(function () {
        $(".TbLPanel").hide();
        ActiveTab('A', 1);
        FilteredGrid();
    });
    $('#nav #liFabric').click(function () {
        $(".TbLPanel").hide();
        ActiveTab('F', 1);
        FilteredGrid();

    });
    $('#nav #liProduction').click(function () {
        $(".TbLPanel").hide();
        ActiveTab('P', 1);
        FilteredGrid();

    });
    $('#nav #liOther').click(function () {
        $(".TbLPanel").hide();
        ActiveTab('O', 1);
        FilteredGrid();
    });

    $("#DDL_TBC").click(function () {
        if ($(this).find('option:selected').val() == 0) {
            $("#DDL_AuthPer").prop('disabled', true);
            $("#TxtAuthPer").prop('disabled', true);
            $("#DDL_AuthPer").val(0).find('option:selected');
            $("#TxtAuthPer").val('-Select-');
            $("#txtTBC_Date").prop('disabled', true);
        }
        else {
            $("#DDL_AuthPer").prop('disabled', false);
            $("#TxtAuthPer").prop('disabled', false);
            $("#DDL_AuthPer").val(0).find('option:selected');
            $("#txtTBC_Date").prop('disabled', false);
        }
    });

    $("#TxtBudQty").keyup(function () {
        if ($("#TxtRate").val() != "" && $("#TxtRate").val() != "0" && $("#TxtBudQty").val() != "" && $("#TxtBudQty").val() != "0") {// && $("#TxtBudRate").val() != "" && $("#TxtBudRate").val() != "0") {
            var rate = parseFloat($("#TxtRate").val());
            var TxtBudQty = parseFloat($("#TxtBudQty").val());
            $("#TxtBudRate").val(isValue(rate * TxtBudQty));
        }
        if ($("#TxtBudRate").val() != "" && $("#TxtBudRate").val() != "0" && $("#TxtBudQty").val() != "" && $("#TxtBudQty").val() != "0") {
            var TxtBudQty = parseFloat($("#TxtBudQty").val());
            var TxtBudRate = parseFloat($("#TxtBudRate").val());
            $("#TxtRate").val(isValue(TxtBudRate / TxtBudQty, 0));
            CalCostPer();
        }
    });

    $("#TxtRate").keyup(function () {
        if ($("#TxtBudQty").val() != "" && $("#TxtBudQty").val() != "0") {
            var rate = parseFloat($("#TxtRate").val());
            var TxtBudQty = parseFloat($("#TxtBudQty").val());
            $("#TxtBudRate").val(isValue(rate * TxtBudQty, 0));
            CalCostPer();
        }
    });

    $("#TxtBudRate").keyup(function () {
        if ($("#TxtBudQty").val() != "" && $("#TxtBudQty").val() != "0") {
            var TxtBudQty = parseFloat($("#TxtBudQty").val());
            var TxtBudRate = parseFloat($("#TxtBudRate").val());
            $("#TxtRate").val(isValue(TxtBudRate / TxtBudQty, 0));
            CalCostPer();
        }
    });

    $('#txtRequired_In_house_Date_detail').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtMustOrderDate_detail').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtTBC_Date').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#DDLMatType_detail").change(function () {
        var GroupAccessory = $("#dv_BudDetail").data('GroupAccessory');
        BindItem($(this).find('option:selected').val(), 0, 2, GroupAccessory);
    });
    //$('#DDL_Item_detail').change(function () {
    //    $('#TxtItem_detail').val($(this).find('option:selected').text());
    //});
    $('#DDL_AuthPer_detail').change(function () {
        $('#TxtAuthPer_detail').val($(this).find('option:selected').text());
    });
    //$("#TxtItem_detail").bind("keyup click", function (e) {
    //    SearchFromDropDown("#DDL_Item_detail", $(this).val());
    //    ExpandDropdown("#DDL_Item_detail", "#TxtItem");
    //});

    $("#DDL_TBC_detail").click(function () {
        if ($(this).find('option:selected').val() == 0) {
            $("#DDL_AuthPer_detail").prop('disabled', true);
            $("#TxtAuthPer_detail").prop('disabled', true);
            $("#DDL_AuthPer_detail").val(0).find('option:selected');
            $("#TxtAuthPer_detail").val('-Select-');

        }
        else {
            $("#DDL_AuthPer_detail").prop('disabled', false);
            $("#TxtAuthPer_detail").prop('disabled', false);

        }
    });
    $("#TxtBudQty_detail").keyup(function () {
        if ($("#TxtRate_detail").val() != "" && $("#TxtRate_detail").val() != "0" && $("#TxtBudQty_detail").val() != "" && $("#TxtBudQty_detail").val() != "0") {// && $("#TxtBudRate").val() != "" && $("#TxtBudRate").val() != "0") {
            var rate = parseFloat($("#TxtRate_detail").val());
            var TxtBudQty = parseFloat($("#TxtBudQty_detail").val());
            $("#TxtBudRate_detail").val(rate * TxtBudQty);
        }
        if ($("#TxtBudRate_detail").val() != "" && $("#TxtBudRate_detail").val() != "0" && $("#TxtBudQty_detail").val() != "" && $("#TxtBudQty_detail").val() != "0") {
            var TxtBudQty = parseFloat($("#TxtBudQty_detail").val());
            var TxtBudRate = parseFloat($("#TxtBudRate_detail").val());
            $("#TxtRate_detail").val(TxtBudRate / TxtBudQty);
        }
        CalCostPer_Detail();
    })
    $("#TxtRate_detail").keyup(function () {
        if ($("#TxtBudQty_detail").val() != "" && $("#TxtBudQty_detail").val() != "0") {
            var rate = parseFloat($("#TxtRate_detail").val());
            var TxtBudQty = parseFloat($("#TxtBudQty_detail").val());
            $("#TxtBudRate_detail").val(rate * TxtBudQty);
            CalCostPer_Detail();
        }
    });
    $("#TxtBudRate_detail").keyup(function () {
        if ($("#TxtBudQty_detail").val() != "" && $("#TxtBudQty_detail").val() != "0") {
            var TxtBudQty = parseFloat($("#TxtBudQty_detail").val());
            var TxtBudRate = parseFloat($("#TxtBudRate_detail").val());
            $("#TxtRate_detail").val(TxtBudRate / TxtBudQty);
            CalCostPer_Detail();
        }
    });
    $("#ChkFabaccBreakup").change(function () {
        var Check = $(this).is(':checked');
        if (Check) {
            $("#GridBreakup").show();
        } else {
            $("#Lblmsg").text('Are you sure to remove Breakup ?');
            $("#DVConfirm").dialog({
                title: "Warning !",
                width: 250,
                height: 140,
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 'center'],
                buttons: {
                    "Yes": function () {
                        $("#GridBreakup").hide();
                        $('.CBreakColour').prop('checked', false);
                        $('.cPrint').prop('checked', false);

                        $(this).dialog("close");
                    },
                    "No": function () {
                        $("#ChkFabaccBreakup").prop('checked', true);
                        $(this).dialog("close");
                    }
                }

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

        }
    });
    $('#BtnImport').click(function () {
        BindBuyer();
        BindImportableItems();

        $("#DVExportData").dialog({
            title: "Import Data from another style",
            width: 900,
            height: 300,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });
    $("#_DVBuyerImport").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {

                var BuyerId = 0;
                if ($("#_DVBuyerImport").jqxComboBox('getSelectedItem') != null) {
                    BuyerId = $("#_DVBuyerImport").jqxComboBox('val');
                    $('#HIBuyer').val(BuyerId);
                }

                BuyerId = $('#HIBuyer').val();
                var StyleId = $('#HIStyle').val();

                BindStyle(BuyerId, StyleId);

            }
        }
    });
    $("#_DVStyleImport").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {

                var StyleId = 0;
                if ($("#_DVStyleImport").jqxComboBox('getSelectedItem') != null) {
                    StyleId = $("#_DVStyleImport").jqxComboBox('val');
                    $('#HIStyle').val(StyleId);
                }

                var BuyerId = $('#HIBuyer').val();
                // var StyleId = $('#HIStyle').val();
                var Key_Number = $('#HIKey_Number').val();

                BindKeynumber(BuyerId, StyleId, Key_Number);

            }
        }
    });
    $('#BtnShow').click(function () {
        BindImportableItems();
    });
    $("#_BtnImport").click(function () {
        if (ValidateImportGrid() == false)
            return;

        ImportBudgeting();
    });
    $('#DDL_Item').on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                var Item = $("#DDL_Item").jqxComboBox('val');
                BindGroupType(Item, 'A');
            }
        }
    });

}

function BindBudgetingGrid() {
    var KeyNo = $("#HKey_Number").val();
    var MatType = $("#HMatType").val();
    var CompCode = $("#HCompcode").val();
    var Style = $("#HStyle").val();

    var Fillter_Buyer = "F";
    if (MatType == "F")
        Fillter_Buyer = "FABRIC";
    else if (MatType == "A")
        Fillter_Buyer = "ACCESSORY";
    else if (MatType == "P")
        Fillter_Buyer = "PRODUCTION";
    else
        Fillter_Buyer = "OTHER";


    $('#GrdMainBudgeting').jqGrid('GridUnload');
    $("#GrdMainBudgeting").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNo: KeyNo, MatType: MatType, CompCode: CompCode, Style: Style },
        colNames: ['Item Type', 'Item', 'Process', 'Purchase Type', 'TBC', 'Authorized Person', 'Budgeted Qty Per Garment', 'UOM', 'Rate', 'Rate Allowed Per Grmt(In Rs.)', 'Cost(In %)', 'Lead Time'
            , 'PCD', 'RIH Type', 'RIH Date', 'MOD',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'MatType', index: 'MatType', align: 'left', width: 50 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 85, search: true },
            { name: 'Process', index: 'Process', align: 'left', width: 40 },
            { name: 'Import', index: 'Import', align: 'left', width: 35 },
            { name: 'Confirmed', index: 'Confirmed', align: 'left', width: 20 },
            { name: 'Authorised_By', index: 'Authorised_By', align: 'left', width: 40 },
            { name: 'Consumption', index: 'Consumption', align: 'right', width: 30 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 30 },
            { name: 'ItemRate', index: 'ItemRate', align: 'right', width: 20 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 20 },
            { name: 'Cost', index: 'Cost', align: 'right', width: 20 },
            { name: 'LeadTime', index: 'LeadTime', align: 'right', width: 20 },
            { name: 'pcd_Min', index: 'pcd_Min', align: 'left', width: 45 },
            { name: 'DaysType', index: 'DaysType', align: 'left', width: 35, formatter: RIHDaysType },
            { name: 'RIH', index: 'RIH', align: 'left', width: 45 },
            { name: 'mod', index: 'mod', align: 'left', width: 45 },
            { name: 'BudId', index: 'BudId', align: 'left', width: 1, hidden: true },
            { name: 'Rate_FOC', index: 'Rate_FOC', align: 'left', width: 1, hidden: true },
            { name: 'FabricID', index: 'FabricID', align: 'left', width: 1, hidden: true },
            { name: 'importID', index: 'importID', align: 'left', width: 1, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'left', width: 1, hidden: true },
            { name: 'AuthID', index: 'AuthID', align: 'left', width: 1, hidden: true },
            { name: 'OldRate', index: 'OldRate', jsonmap: 'Rate', align: 'left', width: 1, hidden: true },
            { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', width: 1, hidden: true },
            { name: 'RowColor', index: 'RowColor', align: 'left', width: 1, hidden: true },
            { name: 'SamePremises', index: 'SamePremises', align: 'left', width: 1, hidden: true },
            { name: 'BreakupLink', index: 'BreakupLink', align: 'left', width: 35, formatter: BreakupLink },
            { name: 'BreakupData', index: 'BreakupData', align: 'left', width: 1, hidden: true },
            { name: 'FabCost', index: 'FabCost', align: 'left', width: 1, hidden: true },
            { name: 'AccCost', index: 'AccCost', align: 'left', width: 1, hidden: true },
            { name: 'ProdCost', index: 'ProdCost', align: 'left', width: 1, hidden: true },
            { name: 'AllColorBreakup', index: 'AllColorBreakup', hidden: true },
            { name: 'AllPrintBreakup', index: 'AllPrintBreakup', hidden: true },
            { name: 'AllCountryBreakup', index: 'AllCountryBreakup', hidden: true },
            { name: 'AllPONOBreakup', index: 'AllPONOBreakup', hidden: true },
            { name: 'AllItemBreakup', index: 'AllItemBreakup', hidden: true },
            { name: 'AllEDPNOBreakup', index: 'AllEDPNOBreakup', hidden: true },
            { name: 'AllStyleBreakup', index: 'AllStyleBreakup', hidden: true },
            { name: 'Breakup', index: 'Breakup', hidden: true },
            { name: 'FabricDays', index: 'FabricDays', hidden: true },
            { name: 'MinRate', index: 'MinRate', hidden: true },
            { name: 'ItemGroup', index: 'ItemGroup', hidden: true },
            { name: 'BudGroup', index: 'BudGroup', hidden: true },
            { name: 'GroupAccessory', index: 'GroupAccessory', hidden: true },
            { name: 'ExtraQtyLock', index: 'ExtraQtyLock', hidden: true },
            { name: 'ApprovedBY', index: 'ApprovedBY', hidden: true },
            { name: 'ApprovedDate', index: 'ApprovedDate', hidden: true },
            { name: 'ApprovedRemark', index: 'ApprovedRemark', hidden: true },
            { name: 'Budget_Lock', index: 'Budget_Lock', hidden: true },
            { name: 'OldProcess', index: 'OldProcess', hidden: true },
            { name: 'Brk_Avg_rate', index: 'Brk_Avg_rate', hidden: true },
            // { name: 'Brk_Avg_rate', index: 'Brk_Avg_rate', hidden: true },
            { name: 'Approx_dt', index: 'Approx_dt', hidden: true },
            { name: 'BOMLink', index: 'BOMLink', align: 'left', width: 35, formatter: BOMLink }
        ],

        height: 200,
        width: 980,
        rowNum: 1000,
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        loadonce: true,
        ignoreCase: true,
        cmTemplate: { sortable: true },
        loadComplete: function () {
            var MatType = $("#HMatType").val();

            if (MatType != 'P' && MatType != 'A')
                $("#GrdMainBudgeting").jqGrid('hideCol', ["BreakupLink"]);
            else
                $("#GrdMainBudgeting").jqGrid('showCol', ["BreakupLink"]);

            if (MatType == 'F') {
                $('#TrBreakup').show();
                $("#GrdMainBudgeting").jqGrid('showCol', ["Process"]);
            }
            else {
                $('#TrBreakup').hide();
                $('#GridBreakup').hide();
                $("#GrdMainBudgeting").jqGrid('hideCol', ["Process"]);
            }

            $("#GrdMainBudgeting").jqGrid('setGridWidth', 980);
            var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();

            for (var i = 0; i < idDetails.length; i++) {
                var Reccount = i + 1;
                var RowColor = $('#GrdMainBudgeting').jqGrid('getCell', Reccount, 'RowColor');
                if (RowColor == 2 || RowColor == 3)
                    $('#GrdMainBudgeting').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
            }

            if (Count == 0) {

                Count += 1;


                if (idDetails.length > 0) {

                    var ShippedStatus = $('#GrdMainBudgeting').jqGrid('getCell', 1, 'ShippedStatus');
                    var SamePremises = $('#GrdMainBudgeting').jqGrid('getCell', 1, 'SamePremises');


                    if ((ShippedStatus == 1 || ShippedStatus == true) || (SamePremises == 0 || SamePremises == false))
                        EnableDisable(0); //Disabled
                    else
                        EnableDisable(1);// Enabled
                }

                setTimeout(function () {
                    FilteredGrid();
                }, 0);

            }

        },
        onSelectRow: function (ids) {
            var MatType = $("#HMatType").val();

            if (MatType == 'F') {
                $('#TrBreakup').show();
            }
            else {
                $('#TrBreakup').hide();
                $('#GridBreakup').hide();
            }
            RowClick(ids);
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

    //jQuery("#GrdMainBudgeting").jqGrid('filterToolbar', {
    //    autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn"
    //});

}
function RIHDaysType(cellvalue, options, rowObject) {
    return '<label id="lblDaysType-' + options.rowId + '">' + rowObject.DaysType + '</label> <label id="lblFabricDays-' + options.rowId + '">' + rowObject.FabricDays + '</label>';
}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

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
function GetLeadTime() {

    var Item = "", ItemId = 0;
    if ($("#DDL_Item").jqxComboBox('getSelectedItem') != null) {
        Item = $("#DDL_Item").jqxComboBox('getSelectedItem').label;
        ItemId = $("#DDL_Item").jqxComboBox('val');
    }

    //  var Item = $('#DDL_Item').find('option:selected').val();
    var RIHDays = $("#DDL_DaysType").find("option:selected").text();
    var Import = $("#DDL_Purchasetype").find("option:selected").val();
    var Matype = $("#HMatType").val();
    var CompCode = $("#HCompcode").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetLeadTime",
            contentType: "application/json; charset=utf-8",
            data: {
                Item: JSON.stringify(Item), Import: JSON.stringify(Import), RIHDays: JSON.stringify(RIHDays), Matype: JSON.stringify(Matype)
                , CompCode: JSON.stringify(CompCode)
            },
            dataType: "json",
            async: true,
            success: function (response) {
                $.each(response.d, function () {
                    $("#txtLeadTime").val(this.LeadTime);
                    $("#txtRIH_Days").val(this.RIH);
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindHeader() {
    var Key_Number = $("#HKey_Number").val();
    var Style = $("#HStyle").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/GetHeaderDetail",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(Key_Number), Style: JSON.stringify(Style) },
            dataType: "json",
            async: true,
            success: function (response) {

                $.each(response.d, function () {

                    $("#LblKey_number").text(Key_Number);
                    $("#LblBuyerName").text(this.Buyer);
                    $("#LblStyle").text(this.Style);
                    $("#LblCurrencyType").text(this.CurrencyType);
                    $("#LblorderQty").text(this.OrderQty);
                    $("#LblOrderType").text(this.TypeName);

                    $("#HFabric_Cost").val(this.Fabric_Cost);
                    $("#HAccessory_Cost").val(this.Accessory_Cost);
                    $("#HProduction_Cost").val(this.Production_Cost);
                    $("#HOther_Cost").val(this.Other_Cost);
                    $("#HT_FOB").val(this.FOB);
                    $("#HSEGMENTS").val(this.SEGMENTS);
                    $("#HSewingCost").val(this.SewingCost);
                    $("#HStyle_Category").val(this.Style_Category);

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function CalCostPer() {
    var FOB = parseFloat($("#HT_FOB").val());
    var BudRate = parseFloat($("#TxtBudRate").val());

    var CostPer = (BudRate * 100) / FOB;

    $("#txtCost").val(isValue(CostPer, 0).toFixed(2));
}
function CalCostPer_Detail() {
    var FOB = parseFloat($("#HT_FOB").val());
    var BudRate = parseFloat($("#TxtBudRate_detail").val());

    var CostPer = (BudRate * 100) / FOB;

    $("#txtCost_detail").val(isValue(CostPer, 0).toFixed(2));
}

function BindProcess(Selval) {

    $.ajax({
        type: "GET",
        url: URL + "/BindMainProcess",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $('#DDL_Process').jqxComboBox({
                selectedIndex: -1, source: sou, dropDownWidth: 250, dropDownVerticalAlignment: 'top'
                , displayMember: "DataValue", valueMember: "DataId", width: 125, height: 25, placeHolder: 'Process ...', searchMode: 'startswithignorecase', autoComplete: true
            });

            if (Selval != 0) {
                $('#DDL_Process').jqxComboBox('val', Selval);
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}

function BindItem(MatType, Selval, Type, GroupAccessory) {
    var ActMat = $("#HMatType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindItem",
            contentType: "application/json; charset=utf-8",
            data: { MatType: JSON.stringify(MatType), Type: JSON.stringify(Type), GroupAccessory: JSON.stringify(GroupAccessory), ActMat: JSON.stringify(ActMat) },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                if (Type == 1)
                    $('#DDL_Item').jqxComboBox({ selectedIndex: -1, dropDownVerticalAlignment: 'top', source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 125, height: 25, placeHolder: 'Item ...', searchMode: 'startswithignorecase', autoComplete: true });
                else if (Type == 2)
                    $('#DDL_Item_detail').jqxComboBox({ selectedIndex: -1, dropDownVerticalAlignment: 'top', source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 125, height: 25, placeHolder: 'Item ...', searchMode: 'startswithignorecase', autoComplete: true });

                if (Selval != 0) {
                    if (Type == 1) {
                        $('#DDL_Item').jqxComboBox('val', Selval);
                    }
                    else {
                        $('#DDL_Item_detail').jqxComboBox('val', Selval);
                    }
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindAuthPerson(Selval) {
    $('#DDL_AuthPer').find('option').remove();
    $('#DDL_Approved').find('option').remove();
    $('#DDL_Approved_detail').find('option').remove();
    $('#DDL_AuthPer_detail').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindAuthorisedPer",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: true,
            success: function (response) {
                var Count = 1;
                $('#DDL_AuthPer').append($("<option></option>").attr("value", '0').text('-Select-'));
                $('#DDL_AuthPer_detail').append($("<option></option>").attr("value", '0').text('-Select-'));
                $('#DDL_Approved').append($("<option></option>").attr("value", '0').text('-Select-'));
                $('#DDL_Approved_detail').append($("<option></option>").attr("value", '0').text('-Select-'));

                $.each(response.d, function () {
                    if (Selval == this.DataId) {
                        $('#DDL_AuthPer').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                        $('#DDL_AuthPer_detail').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                        $('#DDL_Approved').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                        $('#DDL_Approved_detail').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                    }
                    else {
                        $('#DDL_AuthPer').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                        $('#DDL_AuthPer_detail').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                        $('#DDL_Approved').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                        $('#DDL_Approved_detail').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    }

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindUOM(Selval) {
    $('#DDL_UOM').find('option').remove();
    $('#DDL_UOM_detail').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/Bindunits",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: true,
            success: function (response) {
                var Count = 1;
                $('#DDL_UOM').append($("<option></option>").attr("value", '0').text('-Select-'));
                $('#DDL_UOM_detail').append($("<option></option>").attr("value", '0').text('-Select-'));

                $.each(response.d, function () {
                    if (Selval == this.DataId) {
                        $('#DDL_UOM').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                        $('#DDL_UOM_detail').append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                    }
                    else {
                        $('#DDL_UOM').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                        $('#DDL_UOM_detail').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    }

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

$(document).click(function (e) {
    $("#Clone1").remove();
});
function ExpandDropdown(DDlCtrl, TxtCtrl) {
    setTimeout(function () {
        $("#Clone1").remove();

        var $target = $(DDlCtrl);// $("#DDLParty");
        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });
        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        $clone.val($target.val()).css({
            overflow: "auto",
            position: 'absolute',
            'z-index': 2012,
            left: $target.offset().left,
            top: $target.offset().top + $target.outerHeight(),
            width: $target.outerWidth() + 50,
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            return false;

        }).on('click blur', function () {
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
function SearchFromDropDown(DDLCtrl, SearchText) {
    $(DDLCtrl).find('option').each(function () {
        if ($(this).text().toUpperCase().indexOf(SearchText.toUpperCase()) == -1) {
            $(this).hide();
        }
        else {
            $(this).show();
        }
    });
}

function validate() {
    var DDLMatType = $("#DDLMatType");
    //  var DDL_Item = $("#DDL_Item");

    var Item = "", ItemId = 0;
    if ($("#DDL_Item").jqxComboBox('getSelectedItem') != null) {
        Item = $("#DDL_Item").jqxComboBox('getSelectedItem').label;
        ItemId = $("#DDL_Item").jqxComboBox('val');
    }

    var DDL_Purchasetype = $("#DDL_Purchasetype");
    var TxtBudQty = $("#TxtBudQty");
    var DDL_UOM = $("#DDL_UOM");
    var DDLFreeOfCost = $("#DDLFreeOfCost");
    var TxtRate = $("#TxtRate");
    var TxtBudRate = $("#TxtBudRate");
    var txtCost = $("#txtCost");
    var txtLeadTime = $("#txtLeadTime");
    var txtpcdDate = $("#txtpcdDate");
    var DDL_DaysType = $("#DDL_DaysType");
    var HExtraQtyLock = $("#HExtraQtyLock");



    if (DDLMatType.find('option:selected').val() == "0") {
        alert("Please Select Type !");
        DDLMatType.focus();
        DDLMatType.addClass('Error');
        return false;
    }
    else {
        DDLMatType.removeClass('Error');
    }

    if (ItemId == "0") {
        alert("Please Select Item !");
        $("#DDL_Item").focus();
        $("#DDL_Item").addClass('Error');
        return false;
    }
    else {
        $("#DDL_Item").removeClass('Error');
    }

    if (DDL_Purchasetype.find('option:selected').val() == "0") {
        alert("Please Select Purchase type !");
        DDL_Purchasetype.focus();
        DDL_Purchasetype.addClass('Error');
        return false;
    }
    else {
        DDL_Purchasetype.removeClass('Error');
    }



    if (TxtBudQty.val() == "0" || TxtBudQty.val() == "") {
        alert("Please enter BudQty Per Garment !");
        TxtBudQty.focus();
        TxtBudQty.addClass('Error');
        return false;
    }
    else {
        TxtBudQty.removeClass('Error');
    }


    if (DDL_UOM.find('option:selected').val() == "0") {
        alert("Please Select UOM !");
        DDL_UOM.focus();
        DDL_UOM.addClass('Error');
        return false;
    }
    else {
        DDL_UOM.removeClass('Error');
    }

    if (TxtBudRate.val() == "0" || TxtBudRate.val() == "") {
        alert("Please enter Rate Per Garment !");
        TxtBudRate.focus();
        TxtBudRate.addClass('Error');
        return false;
    }
    else {
        TxtBudRate.removeClass('Error');
    }




    //if (TxtRate.val() == "0" || TxtRate.val() == "") {
    //    alert("Please enter Rate  !");
    //    TxtRate.focus();
    //    TxtRate.addClass('Error');
    //    return false;
    //}
    //else {
    //    TxtRate.removeClass('Error');
    //}

    //if (txtCost.val() == "0" || txtCost.val() == "") {
    //    alert("Please enter Cost(In %)  !");
    //    txtCost.focus();
    //    txtCost.addClass('Error');
    //    return false;
    //}
    //else {
    //    txtCost.removeClass('Error');
    //}
    //if (txtLeadTime.val() == "0" || txtLeadTime.val() == "") {
    //    alert("Please enter Lead Time  !");
    //    txtLeadTime.focus();
    //    txtLeadTime.addClass('Error');
    //    return false;
    //}
    //else {
    //    txtLeadTime.removeClass('Error');
    //}
    //if (txtpcdDate.val() == "0" || txtpcdDate.val() == "") {
    //    alert("Please select PCD Date  !");
    //    txtpcdDate.focus();
    //    txtpcdDate.addClass('Error');
    //    return false;
    //}
    //else {
    //    txtpcdDate.removeClass('Error');
    //}
    //if (txtRIH_Days.val() == "0" || txtRIH_Days.val() == "") {
    //    alert("Please select PCD Date  !");
    //    txtRIH_Days.focus();
    //    txtRIH_Days.addClass('Error');
    //    return false;
    //}
    //else {
    //    txtRIH_Days.removeClass('Error');
    //}

}
function GetGridData() {

    var GridJdata = new Array();
    //var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();

    //  var idDetails = $("#GrdMainBudgeting").jqGrid('getGridParam', 'data');
    var idDetails = $('#GrdMainBudgeting').getGridParam('data');

    var ArrCount = 0;
    var CurrRowNo = $("#HSelectedRow").val();

    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {

            if (CurrRowNo == 0 || CurrRowNo != idDetails[j]._id_) {

                GridJdata[ArrCount] = {
                    "MatType": idDetails[j].MatType
                    , "Fabric": idDetails[j].Fabric
                    , "Import": idDetails[j].Import
                    , "Confirmed": idDetails[j].Confirmed
                    , "Authorised_By": idDetails[j].Authorised_By
                    , "Consumption": idDetails[j].Consumption
                    , "UOM": idDetails[j].UOM
                    , "ItemRate": idDetails[j].ItemRate
                    , "Rate": idDetails[j].Rate
                    , "Cost": idDetails[j].Cost
                    , "LeadTime": idDetails[j].LeadTime
                    , "pcd_Min": idDetails[j].pcd_Min
                    , "DaysType": idDetails[j].DaysType// $('#lblDaysType-' + (j + 1)).text()
                    , "FabricDays": idDetails[j].FabricDays// $('#lblFabricDays-' + (j + 1)).text()
                    , "RIH": idDetails[j].RIH
                    , "mod": idDetails[j].mod
                    , "BudId": idDetails[j].BudId
                    , "Rate_FOC": idDetails[j].Rate_FOC
                    , "FabricID": idDetails[j].FabricID
                    , "importID": idDetails[j].importID
                    , "UOMID": idDetails[j].UOMID
                    , "AuthID": idDetails[j].AuthID
                    , "OldRate": idDetails[j].OldRate
                    , "ShippedStatus": idDetails[j].ShippedStatus
                    , "RowColor": idDetails[j].RowColor
                    , "SamePremises": idDetails[j].SamePremises
                    , "BreakupData": idDetails[j].BreakupData

                    , "AllColorBreakup": idDetails[j].AllColorBreakup
                    , "AllPrintBreakup": idDetails[j].AllPrintBreakup
                    , "AllCountryBreakup": idDetails[j].AllCountryBreakup
                    , "AllPONOBreakup": idDetails[j].AllPONOBreakup
                    , "AllItemBreakup": idDetails[j].AllItemBreakup
                    , "AllEDPNOBreakup": idDetails[j].AllEDPNOBreakup
                    , "AllStyleBreakup": idDetails[j].AllStyleBreakup
                    , "Breakup": idDetails[j].Breakup
                    , "ItemGroup": idDetails[j].ItemGroup
                    , "BudGroup": idDetails[j].BudGroup
                    , "GroupAccessory": idDetails[j].GroupAccessory
                    , "ApprovedBY": idDetails[j].ApprovedBY
                    , "ApprovedDate": idDetails[j].ApprovedDate
                    , "ApprovedRemark": idDetails[j].ApprovedRemark
                    , "Budget_Lock": idDetails[j].Budget_Lock
                    , "Process": idDetails[j].Process
                    , "OldProcess": idDetails[j].OldProcess
                    , "Brk_Avg_rate": idDetails[j].Brk_Avg_rate
                    , "Consumption": idDetails[j].Consumption
                    , "Approx_dt": idDetails[j].Approx_dt
                    , "ExtraQtyLock": idDetails[j].ExtraQtyLock
                }
                ArrCount += 1;
            }
        }

    }

    var Update = $("#BTNUpdate").val();

    var Reccount = 0;

    var mydata = AddNewData(ArrCount, GridJdata);

    jQuery("#GrdMainBudgeting").jqGrid("clearGridData");
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdMainBudgeting").jqGrid('addRowData', Reccount, mydata[i]);

        var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
        var RowColor = $('#GrdMainBudgeting').jqGrid('getCell', Reccount, 'RowColor');
        if (RowColor == 2 || RowColor == 3)
            $('#GrdMainBudgeting').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
    }

    var Fabric = $("#GrdMainBudgeting").jqGrid('getCell', Reccount, 'Fabric');
    var FabricID = $("#GrdMainBudgeting").jqGrid('getCell', Reccount, 'FabricID');
    var BreakupData = $("#GrdMainBudgeting").jqGrid('getCell', Reccount, 'BreakupData');
    var MatType = $("#GrdMainBudgeting").jqGrid('getCell', Reccount, 'MatType');

    if (GetRequireSubAccessory(Fabric, FabricID, MatType, BreakupData) == false) {

        var msg = $("#Lblmsg").text();
        $("#Lblmsg").text('');

        var r = confirm(msg);
        if (r == true) {
            OpenBreakupPopup(Reccount, FabricID, FabricID);
            return;
        }
    }


    //if (Update == 'Update') {
    //    var mydata = AddNewData(idDetails.length, GridJdata);

    //    jQuery("#GrdMainBudgeting").jqGrid("clearGridData");
    //    for (var i = 0; i < mydata.length; i++) {
    //        Reccount += 1;
    //        jQuery("#GrdMainBudgeting").jqGrid('addRowData', Reccount, mydata[i]);

    //        var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    //        var RowColor = $('#GrdMainBudgeting').jqGrid('getCell', Reccount, 'RowColor');
    //        if (RowColor == 2 || RowColor == 3)
    //            $('#GrdMainBudgeting').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
    //    }
    //}
    //else {
    //    var mydata = AddNewData(idDetails.length + 1, GridJdata);

    //    jQuery("#GrdMainBudgeting").jqGrid("clearGridData");
    //    for (var i = 0; i < mydata.length; i++) {
    //        Reccount += 1;
    //        jQuery("#GrdMainBudgeting").jqGrid('addRowData', Reccount, mydata[i]);

    //        var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    //        var RowColor = $('#GrdMainBudgeting').jqGrid('getCell', Reccount, 'RowColor');
    //        if (RowColor == 2 || RowColor == 3)
    //            $('#GrdMainBudgeting').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
    //    }
    //}

    FilteredGrid();

}
function AddNewData(MaxRow, GridJdata) {

    var ColourBreak = GetColourBreakUpData();
    var PrintBreak = GetPrintBreakUpData();
    var CountryBreak = "";
    var PoBreak = "";
    var ItemBreak = "";
    var EDPNOBreak = "";
    var StyleBreak = "";
    var BreakupData = "";
    var LastIndex = 0;
    var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    var RowColor = ($('#DDL_Status').find('option:selected').text() == 'Cancelled' ? '3' : 1);
    var CurrBudId = 0;
    var CurrRowNo = $("#HSelectedRow").val();
    if (CurrRowNo != 0)
        CurrBudId = $('#GrdMainBudgeting').jqGrid('getCell', CurrRowNo, 'BudId');

    BreakupData = $('#GrdMainBudgeting').jqGrid('getCell', CurrRowNo, 'BreakupData');

    var ExtraQtyLock = $('#GrdMainBudgeting').jqGrid('getCell', CurrRowNo, 'ExtraQtyLock');

    var DDL_Approved = "";
    var txtApprovedDate = "";
    var txtApprovedRemark = "";

    if (ExtraQtyLock == "1") {
        DDL_Approved = ($('#DDL_Approved').find('option:selected').text() == '-Select-' ? '' : $('#DDL_Approved').find('option:selected').text());
        txtApprovedDate = $("#txtApprovedDate").val();
        txtApprovedRemark = $("#txtApprovedRemark").val();
    }

    var Item = "", ItemId = 0;
    if ($("#DDL_Item").jqxComboBox('getSelectedItem') != null) {
        Item = $("#DDL_Item").jqxComboBox('getSelectedItem').label;
        ItemId = $("#DDL_Item").jqxComboBox('val');
    }
    var GroupType = $('#HGroupType').val();

    var Process = "";
    if ($("#DDL_Process").jqxComboBox('getSelectedItem') != null) {
        Process = $("#DDL_Process").jqxComboBox('getSelectedItem').label;
    }

    //var Matype = $("#HMatType").val();
    //var ItemGroup = 0;
    //if (Matype != 'A') {
    //    ItemGroup = 0;
    //}
    //else if (GroupType == 'G') {
    //    ItemGroup ='G';
    //}

    GridJdata[MaxRow] = {
        "MatType": $('#DDLMatType').find('option:selected').text()
        , "Fabric": Item //$('#DDL_Item').find('option:selected').text()
        , "Import": $('#DDL_Purchasetype').find('option:selected').text()
        , "Confirmed": ($('#DDL_TBC').find('option:selected').text() == '-Select-' ? '' : $('#DDL_TBC').find('option:selected').text())
        , "Approx_dt": $('#txtTBC_Date').val()
        , "Authorised_By": ($('#DDL_AuthPer').find('option:selected').text() == '-Select-' ? '' : $('#DDL_AuthPer').find('option:selected').text())
        , "Consumption": $('#TxtBudQty').val()
        , "UOM": $('#DDL_UOM').find('option:selected').text()
        , "ItemRate": $('#TxtRate').val()
        , "Rate": $('#TxtBudRate').val()
        , "Cost": $('#txtCost').val()
        , "LeadTime": $('#txtLeadTime').val()
        , "pcd_Min": $('#txtpcdDate').val()
        , "DaysType": $('#DDL_DaysType').find('option:selected').text()
        , "FabricDays": $('#txtRIH_Days').val()
        , "RIH": $('#txtRequired_In_house_Date').val()
        , "mod": $('#txtMustOrderDate').val()
        , "BudId": CurrBudId
        , "Rate_FOC": $('#DDLFreeOfCost').find('option:selected').text()
        , "FabricID": ItemId //$('#DDL_Item').find('option:selected').val()
        , "importID": $('#DDL_Purchasetype').find('option:selected').val()
        , "UOMID": $('#DDL_UOM').find('option:selected').val()
        , "AuthID": $('#DDL_AuthPer').find('option:selected').val()
        , "OldRate": $('#TxtRate').val()
        , "ShippedStatus": 0
        , "RowColor": RowColor
        , "SamePremises": 1
        , "BreakupData": BreakupData
        , "AllColorBreakup": ColourBreak
        , "AllPrintBreakup": PrintBreak
        , "AllCountryBreakup": CountryBreak
        , "AllPONOBreakup": PoBreak
        , "AllItemBreakup": ItemBreak
        , "AllEDPNOBreakup": EDPNOBreak
        , "AllStyleBreakup": StyleBreak
        , "Breakup": ($('#ChkFabaccBreakup').prop('checked') == true ? 1 : 0)
        , "ItemGroup": GroupType
        , "BudGroup": GroupType
        , "GroupAccessory": $('#HAccessoryGroup').val()
        , "ApprovedBY": DDL_Approved
        , "ApprovedDate": txtApprovedDate
        , "ApprovedRemark": txtApprovedRemark
        , "Process": Process
        , "OldProcess": $("#HOldProcess").val()
        , "Brk_Avg_rate": $("#HBrk_Avg_rate").val()
        , "ExtraQtyLock": ExtraQtyLock
    }
    return GridJdata;
}

function RowClick(RowNo) {

    $("#BTNUpdate").val('Update');
     $("#BtnDelete").show();
    $(".TbLPanel").show();
    $(".TbLPanelDetail").show();

    $("#HSelectedRow").val(RowNo);

    var MatType = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'MatType');


    $("#DDLMatType  option").filter(function () {
        return this.text == MatType;
    }).attr('selected', true);

    var FabricID = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'FabricID');
    var Matype = $("#HMatType").val();

    BindItem(Matype, FabricID, 1, 0)

    BindGroupType(FabricID, Matype);

    var Process = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Process');
    if (Process != "")
        $('#DDL_Process').jqxComboBox('val', Process);
    else
        $("#DDL_Process").jqxComboBox('clearSelection');

    $("#HOldProcess").val($('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'OldProcess'));
    $("#HBrk_Avg_rate").val($('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Brk_Avg_rate'));
    var Fabric = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Fabric');
    $('#TxtItem').val(Fabric);

    var importID = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'importID');
    if ((MatType == "PRODUCTION" || MatType == "OTHER"))
        importID = 2;

    $('#DDL_Purchasetype').val(importID).find('option:selected');

    var Confirmed = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Confirmed');
    //if (Confirmed == "")
    //    Confirmed = "-Select-";

    $("#DDL_TBC  option").filter(function () {
        return this.text == Confirmed;
    }).attr('selected', true);


    var TBC_Date = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Approx_dt');
    $('#txtTBC_Date').val(TBC_Date);

    var AuthID = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'AuthID');
    $('#DDL_AuthPer').val(AuthID).find('option:selected');

    var Authorised_By = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Authorised_By');
    if (Authorised_By == '')
        Authorised_By = "-Select-";

    $('#TxtAuthPer').val(Authorised_By);

    var Consumption = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Consumption');
    $('#TxtBudQty').val(Consumption);

    var UOMID = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'UOMID');
    if ((MatType == "PRODUCTION" && UOMID == "0"))
        UOMID = 6;
    if ((MatType == "OTHER" && UOMID == "0"))
        UOMID = 8;
    $('#DDL_UOM').val(UOMID).find('option:selected');


    var ItemRate = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'ItemRate');
    $('#TxtRate').val(ItemRate);
    var Rate = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Rate');
    oldRate = Rate;
    $('#TxtBudRate').val(Rate);
    var Cost = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Cost');
    $('#txtCost').val(Cost);
    var LeadTime = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'LeadTime');
    $('#txtLeadTime').val(LeadTime);
    var pcd_Min = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'pcd_Min');

    //  $('#txtpcdDate').val(pcd_Min);

    var DaysType = $('#lblDaysType-' + RowNo).text();
    var FabricDays = $('#lblFabricDays-' + RowNo).text();

    $("#DDL_DaysType  option").filter(function () {
        return this.text == DaysType;
    }).attr('selected', true);

    $('#txtRIH_Days').val(FabricDays);
    var RIH = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'RIH').replace(' ', '-').replace(' ', '-');
    $('#txtRequired_In_house_Date').val(RIH);

    var mod = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'mod').replace(' ', '-').replace(' ', '-');
    $('#txtMustOrderDate').val(mod)

    var Rate_FOC = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Rate_FOC');

    $("#DDLFreeOfCost  option").filter(function () {
        return this.text == Rate_FOC;
    }).attr('selected', true);

    var Breakup = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Breakup');
    // BindSelectedBreakup(FabricID, Process);
    EditAllBreakUp(RowNo, 0);
    if (Breakup == 1) {
        $('#ChkFabaccBreakup').prop('checked', true);
        $("#GridBreakup").show();
    }
    else {
        $('#ChkFabaccBreakup').prop('checked', false);
        $("#GridBreakup").hide();
    }

    var ShippedStatus = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'ShippedStatus');
    var SamePremises = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'SamePremises');
    var Budget_Lock = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Budget_Lock');

    if (ShippedStatus == 1 || SamePremises == 0 || Budget_Lock == 1)
        EnableDisable(0); //Disabled
    else
        EnableDisable(1);// Enabled

    if (Budget_Lock == 1) {
        $("#DDL_Approved").prop('disabled', true);
        $("#TxtApproved").prop('disabled', true);
        $("#txtApprovedRemark").prop('disabled', true);
        $("#BTNUpdate").hide();
        $("#BtnDelete").hide();
    }
    else {
        $("#DDL_Approved").prop('disabled', false);
        $("#TxtApproved").prop('disabled', false);
        $("#txtApprovedRemark").prop('disabled', false);
        $("#BTNUpdate").show();
        $("#BtnDelete").show();
    }

    var RowColor = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'RowColor');

    if (RowColor == '2' || RowColor == '3')
        $('#BtnDelete').val('Undo');
    else
        $('#BtnDelete').val('Delete');

    if (Confirmed != "TBD" || (ShippedStatus == 1 || SamePremises == 0)) {
        $("#DDL_AuthPer").prop('disabled', true);
        $("#TxtAuthPer").prop('disabled', true);
        $("#txtTBC_Date").prop('disabled', true);
    }
    else {
        $("#DDL_AuthPer").prop('disabled', false);
        $("#TxtAuthPer").prop('disabled', false);
        $("#txtTBC_Date").prop('disabled', false);
    }

    var ApprovedBY = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'ApprovedBY');
    //$('#DDL_Approved').val(ApprovedBY).find('option:selected');
    $("#DDL_Approved  option").filter(function () {
        return this.text == ApprovedBY;
    }).attr('selected', true);

    if (ApprovedBY == '')
        ApprovedBY = "-Select-";
    $('#TxtApproved').val(ApprovedBY);

    var ApprovedDate = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'ApprovedDate');
    if (ApprovedDate != "")
        $('#txtApprovedDate').val(ApprovedDate);

    var ApprovedRemark = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'ApprovedRemark');
    $('#txtApprovedRemark').val(ApprovedRemark);

    var ExtraQtyLock = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'ExtraQtyLock');
    $("#HExtraQtyLock").val(ExtraQtyLock);

    $("#txtApprovedDate").prop('disabled', true);

    if (ExtraQtyLock == "0") {
        $("#DDL_Approved").prop('disabled', true);
        $("#TxtApproved").prop('disabled', true);
        $("#txtApprovedRemark").prop('disabled', true);
    }
    else {
        $("#DDL_Approved").prop('disabled', false);
        $("#TxtApproved").prop('disabled', false);
        $("#txtApprovedRemark").prop('disabled', false);
    }

    $("#DDL_Item").jqxComboBox({ disabled: true });

}

function DeleteSigned() {

    var Rowno = $("#HSelectedRow").val();
    if ($('#BtnDelete').val() == 'Delete') {
        $('#GrdMainBudgeting').find('#' + Rowno).css('text-decoration', 'line-through').css('color', 'red');
        $('#GrdMainBudgeting').jqGrid('setCell', Rowno, 'RowColor', 2);
    }
    else {
        $('#GrdMainBudgeting').find('#' + Rowno).css('text-decoration', '').css('color', '');
        $('#GrdMainBudgeting').jqGrid('setCell', Rowno, 'RowColor', 0);
    }
    //var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    //var EDpNo = $("#TxtEDPNo").val();
    //var Type = $("#DDL_Type").find('option:selected').text();

    //var ProdQty = $('#GrdMainOrderBreakup').jqGrid('getCell', Rowno, 'ProdQty');
    //var RCcount = $('#GrdMainOrderBreakup').jqGrid('getCell', Rowno, 'RCcount');
    //var RFcount = $('#GrdMainOrderBreakup').jqGrid('getCell', Rowno, 'RFcount');
    //if (ProdQty == 0 && RCcount == 0 && RFcount == 0) {

    //}
    //else {
    //    if (ProdQty != 0) {
    //        alert('Sorry can`t be delete Production already made !');
    //        return;
    //    }
    //    if (RCcount != 0) {
    //        alert('Sorry can`t be delete Accessory Requisition already made !');
    //        return;
    //    }
    //    if (RFcount != 0) {
    //        alert('Sorry can`t be delete Fabric Requisition already made !');
    //        return;
    //    }
    //}
}

function SaveRecord(UConfirm) {

    var Grddata = GetGridSave();
    var CompCode = $("#HCompcode").val();
    var Key_number = $("#HKey_Number").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Grddata:" + JSON.stringify(Grddata) + ",CompCode:" + JSON.stringify(CompCode) + ",Key_number:" + JSON.stringify(Key_number) +
            ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) + ",UConfirm:" + JSON.stringify(UConfirm) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record Saved successfully ! ');
                Count = 0;
                BindBudgetingGrid();
                return;
            }
            else {
                alert('Oops Some Error occur Please check  ! ');
                return;
            }
        }
    });
}
function GetGridSave() {
    var GridJdata = new Array();
    //var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    var idDetails = $('#GrdMainBudgeting').getGridParam('data');
    var ArrCount = 0;

    var AccCount = 0;
    var FabCount = 0;
    var ProCount = 0;
    var OtherCount = 0;

    var FRate = 0;
    var ARate = 0;
    var PRate = 0;
    var ORate = 0;

    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {

            GridJdata[ArrCount] = {

                "MatType": idDetails[j].MatType
                , "Fabric": isValue(idDetails[j].Fabric, 1)
                , "Process": idDetails[j].Process
                , "Import": isValue(idDetails[j].Import, 1)
                , "Confirmed": isValue(idDetails[j].Confirmed, 1)
                , "Approx_dt": isValue(idDetails[j].Approx_dt, 1)
                , "Authorised_By": isValue(idDetails[j].Authorised_By, 1)
                , "Consumption": isValue(idDetails[j].Consumption, 1)
                , "UOM": isValue(idDetails[j].UOM, 1)
                , "ItemRate": isValue(idDetails[j].ItemRate, 1)
                , "Rate": isValue(idDetails[j].Rate, 1)
                , "Cost": isValue(idDetails[j].Cost, 1)
                , "LeadTime": isValue(idDetails[j].LeadTime, 1)
                , "pcd_Min": isValue(idDetails[j].pcd_Min, 1)
                , "DaysType": isValue(idDetails[j].DaysType, 1)
                , "FabricDays": isValue(idDetails[j].FabricDays, 1)
                , "RIH": isValue(idDetails[j].RIH, 1)
                , "mod": isValue(idDetails[j].mod, 1)
                , "BudId": isValue(idDetails[j].BudId, 1)
                , "Rate_FOC": isValue(idDetails[j].Rate_FOC, 1)
                , "FabricID": isValue(idDetails[j].FabricID, 0)
                , "importID": isValue(idDetails[j].importID, 0)
                , "UOMID": isValue(idDetails[j].UOMID, 0)
                , "AuthID": isValue(idDetails[j].AuthID, 0)
                , "OldRate": isValue(idDetails[j].OldRate, 0)
                , "ShippedStatus": isValue(idDetails[j].ShippedStatus, 0)
                , "RowColor": isValue(idDetails[j].RowColor, 0)
                , "SamePremises": isValue(idDetails[j].SamePremises, 0)
                , "BreakupData": isValue(idDetails[j].BreakupData, 1)
                , "Style": isValue(idDetails[j].Style, 0)
                , "AllColorBreakup": isValue(idDetails[j].AllColorBreakup, 1)
                , "AllPrintBreakup": isValue(idDetails[j].AllPrintBreakup, 1)
                , "AllCountryBreakup": isValue(idDetails[j].AllCountryBreakup, 1)
                , "AllPONOBreakup": isValue(idDetails[j].AllPONOBreakup, 1)
                , "AllItemBreakup": isValue(idDetails[j].AllItemBreakup, 1)
                , "AllEDPNOBreakup": isValue(idDetails[j].AllEDPNOBreakup, 1)
                , "AllStyleBreakup": isValue(idDetails[j].AllStyleBreakup, 1)
                , "Breakup": isValue(idDetails[j].Breakup, 1)
                , "ApprovedBY": isValue(idDetails[j].ApprovedBY, 1)
                , "ApprovedDate": isValue(idDetails[j].ApprovedDate, 1)
                , "ApprovedRemark": isValue(idDetails[j].ApprovedRemark, 1)
                , "OldProcess": idDetails[j].OldProcess
                , "Brk_Avg_rate": idDetails[j].Brk_Avg_rate
                , "ExtraQtyLock": idDetails[j].ExtraQtyLock
            }

            ArrCount += 1;

            var RowColor = idDetails[j].RowColor;
            var Rate = idDetails[j].Rate;
            var Brk_Avg_rate = idDetails[j].Brk_Avg_rate;

            if (RowColor != 2) {

                var MatName = idDetails[j].MatType;
                if (MatName.toUpperCase() == 'ACCESSORY') {
                    AccCount += 1;
                    ARate += parseFloat(Rate);

                }
                if (MatName.toUpperCase() == 'FABRIC') {
                    FabCount += 1;
                    if (parseFloat(Brk_Avg_rate) == 0)
                        FRate += parseFloat(Rate);
                    else
                        FRate += parseFloat(Brk_Avg_rate);
                }
                if (MatName.toUpperCase() == 'PRODUCTION') {
                    ProCount += 1;
                    PRate += parseFloat(Rate);
                }
                if (MatName.toUpperCase() == 'OTHER') {
                    OtherCount += 1;
                    ORate += parseFloat(Rate);
                }
            }
            $("#HAccFlag").val(AccCount);
            $("#HFabFlag").val(FabCount);
            $("#HProdFlag").val(ProCount);
            $("#HOtherFlag").val(OtherCount);
        }

        $("#HT_FRate").val(FRate);
        $("#HT_ARate").val(ARate);
        $("#HT_PRate").val(PRate);
        $("#HT_ORate").val(ORate);
    }
    return GridJdata;
}

function ActiveTab(Matype, Type) {

    $('#nav #liAccessory a').removeClass("active");
    $('#nav #liFabric a').removeClass("active");
    $('#nav #liOther a').removeClass("active");
    $('#nav #liProduction a').removeClass("active");

    if (Matype == 'A')
        $('#nav #liAccessory a').addClass("active");
    else if (Matype == 'F')
        $('#nav #liFabric a').addClass("active");
    else if (Matype == 'P')
        $('#nav #liProduction a').addClass("active");
    else if (Matype == 'O') {
        $('#nav #liOther a').addClass("active");
    }
    $("#HMatType").val(Matype);
    $("#DDLMatType").val(Matype).find('option:selected');

    if (Type == 0) {
        BindBudgetingGrid();
    }
}
function EnableDisable(Type) {
    var CheckType = true;
    if (Type == 0)
        CheckType = true;
    else
        CheckType = false;

    // $('#DDL_Item').prop('disabled', CheckType);
    $("#DDL_Item").jqxComboBox({ disabled: CheckType });
    // $("#DDL_Process").jqxComboBox({ disabled: CheckType });

    var Matype = $("#HMatType").val();
    if (Matype != 'F')
        $("#DDL_Process").jqxComboBox({ disabled: true });
    else
        $("#DDL_Process").jqxComboBox({ disabled: CheckType });

    $('#TxtItem').prop('disabled', CheckType);
    $('#DDL_Purchasetype').prop('disabled', CheckType);
    $('#DDL_TBC').prop('disabled', CheckType);
    $('#DDL_AuthPer').prop('disabled', CheckType);
    $('#TxtAuthPer').prop('disabled', CheckType);

    $('#TxtBudQty').prop('disabled', CheckType);
    $('#DDL_UOM').prop('disabled', CheckType);
    $('#DDLFreeOfCost').prop('disabled', CheckType);
    $('#TxtRate').prop('disabled', CheckType);
    $('#TxtBudRate').prop('disabled', CheckType);
    $('#txtCost').prop('disabled', CheckType);
    $('#txtLeadTime').prop('disabled', CheckType);
    $('#txtpcdDate').prop('disabled', CheckType);
    $('#DDL_DaysType').prop('disabled', CheckType);
    $('#txtRIH_Days').prop('disabled', CheckType);
    $('#txtRequired_In_house_Date').prop('disabled', CheckType);
    $('#txtMustOrderDate').prop('disabled', CheckType);
    if (Type == 0)
        $('#BTNUpdate').hide();
    else
        $('#BTNUpdate').show();

    if (Type == 0) {
        $('#BtnFinalSave').hide();
        $('#BtnShowPO').hide();
    }
    else {
        $('#BtnFinalSave').show();
        //$('#BtnShowPO').show();
    }

    if (Type == 0)
        $('#BTNAddEDp').hide();
    else
        $('#BTNAddEDp').show();

    if (Type == 0)
        $('#BtnDelete').hide();
    else
        $('#BtnDelete').show();

    if (Type == 0)
        $('#BtnImport').hide();
    else
        $('#BtnImport').show();


    //$('#BtnFinalSave').prop('hidden', CheckType);
    //$('#BTNAddEDp').prop('hidden', CheckType);

    //$('#BtnDelete').prop('hidden', CheckType);

    // $('#BtnImport').prop('hidden', CheckType);

    $('.CBreakColour').prop('disabled', CheckType);
    $('.cPrint').prop('disabled', CheckType);

}
function Refresh() {

    //  $('#DDL_Item').find("option:selected").val("0");

    var Matype = $("#HMatType").val();
    if (Matype != 'F')
        $("#DDL_Process").jqxComboBox({ disabled: true });
    else
        $("#DDL_Process").jqxComboBox({ disabled: false });

    $("#DDL_Item").jqxComboBox('clearSelection');
    $("#DDL_Process").jqxComboBox('clearSelection');
    $('#TxtItem').val('');
    $('#DDL_Purchasetype').val("0");
    $('#DDL_TBC').val("0");
    $('#DDL_AuthPer').find("option:selected").val("0");
    $('#TxtAuthPer').val('');
    $('#TxtBudQty').val('');
    $('#DDL_UOM').val("0");
    $('#DDLFreeOfCost').find("option:selected").val("0");
    $('#TxtRate').val('');
    $('#TxtBudRate').val('');
    $('#txtCost').val('');
    $('#txtLeadTime').val('');
    $('#txtpcdDate').val('');
    $('#DDL_DaysType').find("option:selected").val("0");
    $('#txtRIH_Days').val('');
    $('#txtRequired_In_house_Date').val('');
    $('#txtMustOrderDate').val('');
    $("#HSelectedRow").val(0);
    $('#txtApprovedRemark').val('');

    $('#txtApprovedDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtApproved').val('');
    $('#DDL_Approved').find("option:selected").val("0");

    ResetBreakUp();
}

function BindBudgetingBreakupLocalGrid() {

    $('#GrdDetailBudgeting').jqGrid('GridUnload');
    $("#GrdDetailBudgeting").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: "local",
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {},
        colNames: ['Item Type', 'Item', 'Purchase Type', 'TBC', 'Authorized Person', 'Budgeted Qty Per Garment', 'UOM', 'Rate', 'Rate Allowed Per Grmt(In Rs.)', 'Cost(In %)', 'Lead Time'
            , 'PCD', 'RIH Type', 'RIH Date', 'MOD',
            '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'MatType', index: 'MatType', align: 'left', width: 50 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 85 },
            { name: 'Import', index: 'Import', align: 'left', width: 35 },
            { name: 'Confirmed', index: 'Confirmed', align: 'left', width: 20 },
            { name: 'Authorised_By', index: 'Authorised_By', align: 'left', width: 40 },
            { name: 'Consumption', index: 'Consumption', align: 'right', width: 30 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 30 },
            { name: 'ItemRate', index: 'ItemRate', align: 'right', width: 20 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 20 },
            { name: 'Cost', index: 'Cost', align: 'right', width: 20 },
            { name: 'LeadTime', index: 'LeadTime', align: 'right', width: 20 },
            { name: 'pcd_Min', index: 'pcd_Min', align: 'left', width: 45 },
            { name: 'DaysType', index: 'DaysType', align: 'left', width: 35, formatter: RIHDaysTypeDetail },
            { name: 'RIH', index: 'RIH', align: 'left', width: 45 },
            { name: 'mod', index: 'mod', align: 'left', width: 45 },
            { name: 'BudId', index: 'BudId', align: 'left', width: 1, hidden: true },
            { name: 'Rate_FOC', index: 'Rate_FOC', align: 'left', width: 1, hidden: true },
            { name: 'FabricID', index: 'FabricID', align: 'left', width: 1, hidden: true },
            { name: 'importID', index: 'importID', align: 'left', width: 1, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'left', width: 1, hidden: true },
            { name: 'AuthID', index: 'AuthID', align: 'left', width: 1, hidden: true },
            { name: 'OldRate', index: 'OldRate', jsonmap: 'Rate', align: 'left', width: 1, hidden: true },
            { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', width: 1, hidden: true },
            { name: 'RowColor', index: 'RowColor', align: 'left', width: 1, hidden: true },
            { name: 'SamePremises', index: 'SamePremises', align: 'left', width: 1, hidden: true },
            { name: 'Approx_dt', index: 'Approx_dt', align: 'left', width: 1, hidden: true },
        ],

        height: 200,
        width: 950,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

        },
        //onSelectRow ondblClickRow
        onSelectRow: function (ids) {
            RowClickBreakup(ids);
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
function RIHDaysTypeDetail(cellvalue, options, rowObject) {
    return '<label id="lblDaysType_detail-' + options.rowId + '">' + rowObject.DaysType + '</label> <label id="lblFabricDays_detail-' + options.rowId + '">' + rowObject.FabricDays + '</label>';
}
function BreakupLink(cellvalue, options, rowObject) {
    var Matype = $("#HMatType").val();
    var RetText = '';
    if ((Matype == 'A' && rowObject.ItemGroup == 'G') || Matype == 'P')
        RetText = '<a id="lnkBreakup-' + options.rowId + '" onClick="OpenBreakupPopup(' + options.rowId + ',' + rowObject.GroupAccessory + ',' + rowObject.FabricID + ')" >Breakup</a> ';

    return RetText;
}

function BOMLink(cellvalue, options, rowObject) {
    var Matype = $("#HMatType").val();




    var RetText = '';
    if ((Matype == 'A') || Matype == 'F')
        RetText = '<a id="lnkBOM-' + options.rowId + '" onClick="OpenBomPopup(' + options.rowId + ',' + rowObject.GroupAccessory + ',\'' + Matype + '\')" ><u>BOM</u></a> ';

    return RetText;
}

function OpenBomPopup(row, GroupAccessory, MatType) {

    var MatID = $('#GrdMainBudgeting').jqGrid('getCell', row, 'FabricID');

    var Key_number = $("#HKey_Number").val();
    var Style = $("#HStyle").val();

    var page = "/ExportOrder/Entry/BOM/Fabric/Default/Fabric_Default_New.aspx?Key_Number=" + Key_number + "&BuyerId=0&RepType=0&StyleId=" + Style + "&FinId=" + MatID;

    if (MatType == 'A')
        page = "/ExportOrder/Entry/BOM/Accessory/Default/Acc_Default_New.aspx?Key_Number=" + Key_number + "&BuyerId=0&RepType=0&StyleId=" + Style + "&FinId=" + MatID;

    window.open(page, 'popup_window' + MatType, 'width=1000,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

    //page = "/ExportOrder/Entry/BOM/Fabric/Default/Fabric_Default_New.aspx?Key_Number=" + Key_number + "&BuyerId=0&RepType=0&StyleId=" + Style;
    //var $dialog = $('<div Style="padding:0px !important "></div>')
    //             .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
    //             .dialog({
    //                 autoOpen: false,
    //                 modal: true,
    //                 resizable: false,
    //                 position: ['center', 'center'],
    //                 //show: 'blind',
    //                 //hide: 'blind',
    //                 height: 690,
    //                 width: "100%",
    //                 minWidth: "1000",
    //                 maxWidth: "1100",
    //                 title: "<span Style='padding-left:10px  !important;'>BOM</span>",                     
    //             });
    //$dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "7px !important").css("font-family", "Calibri");

}

function OpenBreakupPopup(row, GroupAccessory, FabricID) {
    $("#HSelectedRow").val(row);
    $(".TbLPanelDetail").hide();

    $("#dv_BudDetail").data('GroupAccessory', GroupAccessory);

    $("#dv_BudDetail").dialog({
        autoOpen: true,
        modal: false,
        draggable: true,
        resizable: false,
        width: 980,
        height: 500,
        position: ['center', 'center'],
        title: 'Breakup',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "0px").css("font-family", "Calibri");

    // var FabricID = $('#GrdDetailBudgeting').jqGrid('getCell', row, 'FabricID')

    var Matype = $("#HMatType").val();
    BindItem(Matype, FabricID, 1, GroupAccessory)

    BindBudgetingBreakupLocalGrid();
    GetDataForBreakupComposition(row);
}

function GetDataForBreakupComposition(CurrRowId) {

    var BreakupDetail = $('#GrdMainBudgeting').jqGrid('getCell', CurrRowId, 'BreakupData');

    var Splitdet = BreakupDetail.split('@');

    var GridJdata = new Array();
    var Arrindex = 0;

    for (var j = 0; j < Splitdet.length; j++) {

        var ItemsDet = Splitdet[j].split('~');
        if (ItemsDet[1] != '' && ItemsDet[1] !== undefined) {
            GridJdata[Arrindex] = {
                "MatType": ItemsDet[0]
                , "Fabric": ItemsDet[1]
                , "Import": ItemsDet[2]
                , "Confirmed": ItemsDet[3]
                , "Authorised_By": ItemsDet[4]
                , "Consumption": ItemsDet[5]
                , "UOM": ItemsDet[6]
                , "ItemRate": ItemsDet[7]
                , "Rate": ItemsDet[8]
                , "Cost": ItemsDet[9]
                , "LeadTime": ItemsDet[10]
                , "pcd_Min": ItemsDet[11]
                , "DaysType": ItemsDet[12]
                , "FabricDays": ItemsDet[13]
                , "RIH": ItemsDet[14]
                , "mod": ItemsDet[15]
                , "BudId": ItemsDet[16]
                , "Rate_FOC": ItemsDet[17]
                , "FabricID": ItemsDet[18]
                , "importID": ItemsDet[19]
                , "UOMID": ItemsDet[20]
                , "AuthID": ItemsDet[21]
                , "OldRate": ItemsDet[22]
                , "ShippedStatus": ItemsDet[23]
                , "RowColor": ItemsDet[24]
                , "SamePremises": ItemsDet[25]
                //, "TBC_Date": ItemsDet["TBC_Date"]
            }

            Arrindex += 1;
        }


    }



    var Reccount = 0;

    jQuery("#GrdDetailBudgeting").jqGrid("clearGridData");
    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#GrdDetailBudgeting").jqGrid('addRowData', Reccount, GridJdata[i]);
        var idDetails = jQuery("#GrdDetailBudgeting").getDataIDs();
        var RowColor = $('#GrdDetailBudgeting').jqGrid('getCell', Reccount, 'RowColor');
        if (RowColor == 2 || RowColor == 3)
            $('#GrdDetailBudgeting').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
    }



}
function RefreshBreakup() {
    $("#DDL_Item_detail").jqxComboBox('clearSelection');
    //$('#DDL_Item_detail').find("option:selected").val("0");
    $('#TxtItem_detail').val('');
    $('#DDL_Purchasetype_detail').val("0");
    $('#DDL_TBC_detail').val("0");
    $('#DDL_AuthPer_detail').find("option:selected").val("0");
    $('#TxtAuthPer_detail').val('');
    $('#TxtBudQty_detail').val('');
    $('#DDL_UOM_detail').val("0");
    $('#DDLFreeOfCost_detail').find("option:selected").val("0");
    $('#TxtRate_detail').val('');
    $('#TxtBudRate_detail').val('');
    $('#txtCost_detail').val('');
    $('#txtLeadTime_detail').val('');
    $('#txtpcdDate_detail').val('');
    $('#DDL_DaysType_detail').find("option:selected").val("0");
    $('#txtRIH_Days_detail').val('');
    $('#txtRequired_In_house_Date_detail').val('');
    $('#txtMustOrderDate_detail').val('');
}
function validateBreakup() {
    var DDLMatType = $("#DDLMatType_detail");
    // var DDL_Item = $("#DDL_Item_detail");

    var Item = "", ItemId = 0;
    if ($("#DDL_Item_detail").jqxComboBox('getSelectedItem') != null) {
        Item = $("#DDL_Item_detail").jqxComboBox('getSelectedItem').label;
        ItemId = $("#DDL_Item_detail").jqxComboBox('val');
    }

    var DDL_Purchasetype = $("#DDL_Purchasetype_detail");
    var TxtBudQty = $("#TxtBudQty_detail");
    var DDL_UOM = $("#DDL_UOM_detail");
    var DDLFreeOfCost = $("#DDLFreeOfCost_detail");
    var TxtRate = $("#TxtRate_detail");
    var txtCost = $("#txtCost_detail");
    var txtLeadTime = $("#txtLeadTime_detail");
    var txtpcdDate = $("#txtpcdDate_detail");
    var DDL_DaysType = $("#DDL_DaysType_detail");

    if (DDLMatType.find('option:selected').val() == "0") {
        alert("Please Select Type !");
        DDLMatType.focus();
        DDLMatType.addClass('Error');
        return false;
    }
    else {
        DDLMatType.removeClass('Error');

    }

    if (ItemId == "0") {
        alert("Please Select Item !");
        $("#DDL_Item_detail").focus();
        $("#DDL_Item_detail").addClass('Error');
        return false;
    }
    else {
        $("#DDL_Item_detail").removeClass('Error');

    }
    if (DDL_Purchasetype.find('option:selected').val() == "0") {
        alert("Please Select Purchase type !");
        DDL_Purchasetype.focus();
        DDL_Purchasetype.addClass('Error');
        return false;
    }
    else {
        DDL_Purchasetype.removeClass('Error');

    }

    if (TxtBudQty.val() == "0" || TxtBudQty.val() == "") {
        alert("Please enter BudQty Per Garment !");
        TxtBudQty.focus();
        TxtBudQty.addClass('Error');
        return false;
    }
    else {
        TxtBudQty.removeClass('Error');

    }
    if (DDL_UOM.find('option:selected').val() == "0") {
        alert("Please Select UOM !");
        DDL_UOM.focus();
        DDL_UOM.addClass('Error');
        return false;
    }
    else {
        DDL_UOM.removeClass('Error');
    }



    //if (TxtRate.val() == "0" || TxtRate.val() == "") {
    //    alert("Please enter Rate  !");
    //    TxtRate.focus();
    //    TxtRate.addClass('Error');
    //    return false;
    //}
    //else {
    //    TxtRate.removeClass('Error');
    //}

    //if (txtCost.val() == "0" || txtCost.val() == "") {
    //    alert("Please enter Cost(In %)  !");
    //    txtCost.focus();
    //    txtCost.addClass('Error');
    //    return false;
    //}
    //else {
    //    txtCost.removeClass('Error');
    //}
    //if (txtLeadTime.val() == "0" || txtLeadTime.val() == "") {
    //    alert("Please enter Lead Time  !");
    //    txtLeadTime.focus();
    //    txtLeadTime.addClass('Error');
    //    return false;
    //}
    //else {
    //    txtLeadTime.removeClass('Error');
    //}
    //if (txtpcdDate.val() == "0" || txtpcdDate.val() == "") {
    //    alert("Please select PCD Date  !");
    //    txtpcdDate.focus();
    //    txtpcdDate.addClass('Error');
    //    return false;
    //}
    //else {
    //    txtpcdDate.removeClass('Error');
    //}
    //if (txtRIH_Days.val() == "0" || txtRIH_Days.val() == "") {
    //    alert("Please select PCD Date  !");
    //    txtRIH_Days.focus();
    //    txtRIH_Days.addClass('Error');
    //    return false;
    //}
    //else {
    //    txtRIH_Days.removeClass('Error');
    //}

}
function SaveGridDataBreakup() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdDetailBudgeting").getDataIDs();
    var ArrCount = 0;
    var Data = "";

    var TotalItemRate = 0;

    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {

            if ($('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Fabric') != '') {

                TotalItemRate += parseFloat($('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'ItemRate'));

                Data += $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'MatType')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Fabric')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Import')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Confirmed')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Authorised_By')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Consumption')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'UOM')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'ItemRate')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Rate')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Cost')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'LeadTime')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'pcd_Min')
                    + "~" + $('#lblDaysType_detail-' + idDetails[j]).text()
                    + "~" + $('#lblFabricDays_detail-' + idDetails[j]).text()
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'RIH')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'mod')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'BudId')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Rate_FOC')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'FabricID')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'importID')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'UOMID')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'AuthID')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'OldRate')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'ShippedStatus')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'RowColor')
                    + "~" + $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'SamePremises') + "@";
            }
            ArrCount += 1;
        }
    }
    var RW = $("#HSelectedRow").val();
    var MatType = $("#HMatType").val();
    var GroupItemRate = $('#GrdMainBudgeting').jqGrid('getCell', RW, 'ItemRate');
    if (MatType == 'A') {

        if (TotalItemRate > GroupItemRate) {
            alert('Breakup Cost Can`t be more than Group Cost !');
            return;
        }
    }

    $('#GrdMainBudgeting').jqGrid('setCell', RW, 'BreakupData', Data);
    $("#dv_BudDetail").dialog('close');
}
function GetGridDataBreakup() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdDetailBudgeting").getDataIDs();
    var ArrCount = 0;
    var CurrRowNo = $("#HSelectedRowdetail").val();


    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {
            if ((CurrRowNo == 0 || CurrRowNo != idDetails[j]) && $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Fabric') != '') {

                GridJdata[ArrCount] = {
                    "MatType": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'MatType')
                    , "Fabric": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Fabric')
                    , "Import": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Import')
                    , "Confirmed": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Confirmed')
                    , "Authorised_By": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Authorised_By')
                    , "Consumption": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Consumption')
                    , "UOM": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'UOM')
                    , "ItemRate": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'ItemRate')
                    , "Rate": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Rate')
                    , "Cost": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Cost')
                    , "LeadTime": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'LeadTime')
                    , "pcd_Min": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'pcd_Min')
                    , "DaysType": $('#lblDaysType_detail-' + idDetails[j]).text()
                    , "FabricDays": $('#lblFabricDays_detail-' + idDetails[j]).text()
                    , "RIH": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'RIH')
                    , "mod": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'mod')
                    , "BudId": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'BudId')
                    , "Rate_FOC": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'Rate_FOC')
                    , "FabricID": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'FabricID')
                    , "importID": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'importID')
                    , "UOMID": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'UOMID')
                    , "AuthID": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'AuthID')
                    , "OldRate": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'OldRate')
                    , "ShippedStatus": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'ShippedStatus')
                    , "RowColor": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'RowColor')
                    , "SamePremises": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'SamePremises')
                    , "ItemGroup": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'ItemGroup')
                    , "BudGroup": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'BudGroup')
                    , "GroupAccessory": $('#GrdDetailBudgeting').jqGrid('getCell', idDetails[j], 'GroupAccessory')
                }
                ArrCount += 1;
            }
        }

    }

    var mydata = AddNewDataBreakup(ArrCount, GridJdata);

    var Reccount = 0;

    //var mydata = AddNewDataBreakup(idDetails.length + 1, GridJdata);

    jQuery("#GrdDetailBudgeting").jqGrid("clearGridData");
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdDetailBudgeting").jqGrid('addRowData', Reccount, mydata[i]);
        var idDetails = jQuery("#GrdDetailBudgeting").getDataIDs();
        var RowColor = $('#GrdDetailBudgeting').jqGrid('getCell', Reccount, 'RowColor');
        if (RowColor == 2 || RowColor == 3)
            $('#GrdDetailBudgeting').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
    }
}
function AddNewDataBreakup(MaxRow, GridJdata) {

    var LastIndex = 0;
    var idDetails = jQuery("#GrdDetailBudgeting").getDataIDs();
    var RowColor = ($('#DDL_Status_detail').find('option:selected').text() == 'Cancelled' ? '3' : 1);
    var CurrBudId = 0;
    var CurrRowNo = $("#HSelectedRowdetail").val();
    if (CurrRowNo != 0)
        CurrBudId = $('#GrdDetailBudgeting').jqGrid('getCell', CurrRowNo, 'BudId');

    var Item = "", ItemId = 0;
    if ($("#DDL_Item_detail").jqxComboBox('getSelectedItem') != null) {
        Item = $("#DDL_Item_detail").jqxComboBox('getSelectedItem').label;
        ItemId = $("#DDL_Item_detail").jqxComboBox('val');
    }

    GridJdata[MaxRow] = {
        "MatType": $('#DDLMatType_detail').find('option:selected').text()
        , "Fabric": Item// $('#DDL_Item_detail').find('option:selected').text()
        , "Import": $('#DDL_Purchasetype_detail').find('option:selected').text()
        , "Confirmed": ($('#DDL_TBC_detail').find('option:selected').text() == '-Select-' ? '' : $('#DDL_TBC_detail').find('option:selected').text())
        , "Authorised_By": ($('#DDL_AuthPer_detail').find('option:selected').text() == '-Select-' ? '' : $('#DDL_AuthPer_detail').find('option:selected').text())
        , "Consumption": $('#TxtBudQty_detail').val()
        , "UOM": $('#DDL_UOM_detail').find('option:selected').text()
        , "ItemRate": $('#TxtRate_detail').val()
        , "Rate": $('#TxtBudRate_detail').val()
        , "Cost": $('#txtCost_detail').val()
        , "LeadTime": $('#txtLeadTime_detail').val()
        , "pcd_Min": $('#txtpcdDate_detail').val()
        , "DaysType": $('#DDL_DaysType_detail').find('option:selected').text()
        , "FabricDays": $('#txtRIH_Days_detail').val()
        , "RIH": $('#txtRequired_In_house_Date_detail').val()
        , "mod": $('#txtMustOrderDate_detail').val()
        , "BudId": CurrBudId
        , "Rate_FOC": $('#DDLFreeOfCost_detail').find('option:selected').text()
        , "FabricID": ItemId// $('#DDL_Item_detail').find('option:selected').val()
        , "importID": $('#DDL_Purchasetype_detail').find('option:selected').val()
        , "UOMID": $('#DDL_UOM_detail').find('option:selected').val()
        , "AuthID": $('#DDL_AuthPer_detail').find('option:selected').val()
        , "OldRate": $('#TxtRate_detail').val()
        , "ShippedStatus": 0
        , "RowColor": RowColor
        , "SamePremises": 1
    }
    return GridJdata;
}
function RowClickBreakup(RowNo) {
    $("#BTNUpdateBreakup").val('Update');
      $("#BtnDelete").show(); 
    $(".TbLPanelDetail").show();

    $("#HSelectedRowdetail").val(RowNo);

    var MatType = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'MatType');

    $("#DDLMatType_detail  option").filter(function () {
        return this.text == MatType;
    }).attr('selected', true);

    var FabricID = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'FabricID');
    var Matype = $("#HMatType").val();
    var GroupAccessory = $("#dv_BudDetail").data('GroupAccessory');

    BindItem('A', FabricID, 2, GroupAccessory);
    var Fabric = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'Fabric');
    $('#TxtItem_detail').val(Fabric);

    var importID = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'importID');
    $('#DDL_Purchasetype_detail').val(importID).find('option:selected');

    var Confirmed = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'Confirmed');
    if (Confirmed == "")
        Confirmed = "-Select-";

    $("#DDL_TBC_detail  option").filter(function () {
        return this.text == Confirmed;
    }).attr('selected', true);

    if (Confirmed != "TBC") {
        $("#DDL_AuthPer_detail").prop('disabled', true);
        $("#TxtAuthPer_detail").prop('disabled', true);
    }
    else {
        $("#DDL_AuthPer_detail").prop('disabled', false);
        $("#TxtAuthPer_detail").prop('disabled', false);
    }

    var AuthID = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'AuthID');
    $('#DDL_AuthPer_detail').val(AuthID).find('option:selected');

    var Authorised_By = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'Authorised_By');
    if (Authorised_By == '')
        Authorised_By = "-Select-";

    $('#TxtAuthPer_detail').val(Authorised_By);

    var Consumption = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'Consumption');
    $('#TxtBudQty_detail').val(Consumption);

    var UOMID = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'UOMID');
    $('#DDL_UOM_detail').val(UOMID).find('option:selected');
    var ItemRate = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'ItemRate');
    $('#TxtRate_detail').val(ItemRate);
    var Rate = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'Rate');
    $('#TxtBudRate_detail').val(Rate);
    var Cost = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'Cost');
    $('#txtCost_detail').val(Cost);
    var LeadTime = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'LeadTime');
    $('#txtLeadTime_detail').val(LeadTime);

    var pcd_Min = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'pcd_Min');
    $('#txtpcdDate_detail').val(pcd_Min);

    var DaysType = $('#lblDaysType_detail-' + RowNo).text();
    var FabricDays = $('#lblFabricDays_detail-' + RowNo).text();

    $("#DDL_DaysType_detail  option").filter(function () {
        return this.text == DaysType;
    }).attr('selected', true);

    $('#txtRIH_Days_detail').val(FabricDays);
    var RIH = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'RIH');
    $('#txtRequired_In_house_Date_detail').val(RIH);

    var mod = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'mod');
    $('#txtMustOrderDate_detail').val(mod)

    var Rate_FOC = $('#GrdDetailBudgeting').jqGrid('getCell', RowNo, 'Rate_FOC');

    $("#DDLFreeOfCost_detail  option").filter(function () {
        return this.text == Rate_FOC;
    }).attr('selected', true);

    //var ShippedStatus = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'ShippedStatus');
    //var SamePremises = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'SamePremises');
    //if (ShippedStatus == 1 || SamePremises == 0)
    //    EnableDisable(0); //Disabled
    //else
    //    EnableDisable(1);// Enabled

}
function ValidateBudgetingCost() {

    var CompCode = $("#HCompcode").val();
    var Key_number = $("#HKey_Number").val();
    //  var TRate = $("#HT_Rate").val();
    var Active = $('#DDLMatType').find('option:selected').val();


    var FRate = $("#HT_FRate").val();
    var ARate = $("#HT_ARate").val();
    var PRate = $("#HT_PRate").val();
    var ORate = $("#HT_ORate").val();


    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/ValidateBudgeting",
        dataType: 'json',
        async: false,
        data: "{Key_number:" + JSON.stringify(Key_number) + ",CompCode:" + JSON.stringify(CompCode) +
            ",FRate:" + JSON.stringify(FRate) +
            ",ARate:" + JSON.stringify(ARate) +
            ",PRate:" + JSON.stringify(PRate) +
            ",ORate:" + JSON.stringify(ORate) +
            ",Active:" + JSON.stringify(Active) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {

            if (response.d == "") {
                Success = true;//doesnt goes here                
            }
            else {
                //  alert(response.d);
                $("#Lblmsg").text(response.d);
                Success = false;
            }
        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }
    });
    //done after here
    return Success;
}
function BindBreakupColour() {

    $('#DivColour').find('label').remove();
    $('#DivColour').find('br').remove();
    var JKey_Number = $("#HKey_Number").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupColour",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number) },
            dataType: "json",
            async: false,
            success: function (response) {
                var CtrlId = 1;
                $('#DivColour').append("<br/>");
                $.each(response.d, function () {
                    $('#DivColour').append($("<label><input type='checkbox' id='ChkColour-" + CtrlId + "' class='CBreakColour' name='color' value=" + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));
                    CtrlId += 1;
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBreakupPrint() {

    $('#DivPrint').find('label').remove();
    $('#DivPrint').find('br').remove();
    var JKey_Number = $("#HKey_Number").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupPrint",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DivPrint').append("<br/>");
                $.each(response.d, function () {
                    $('#DivPrint').append($("<label><input type='checkbox' id='ChkPrint' class='cPrint' name='Print' value=" + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function GetColourBreakUpData() {

    var ValuesColour = "";
    $('.CBreakColour:checked').each(function () {
        ValuesColour += $(this).val() + ',';
    });

    ValuesColour = ValuesColour.slice(0, -1);

    return ValuesColour;

}
function GetPrintBreakUpData() {
    var ValuesPrint = "";
    $('.cPrint:checked').each(function () {
        ValuesPrint += $(this).val() + ',';
    });

    ValuesPrint = ValuesPrint.slice(0, -1);

    return ValuesPrint;
}
function BindSelectedBreakup(FabricId, Process) {
    var JKey_Number = $("#HKey_Number").val();

    $('.CBreakColour').prop('checked', false);
    $('.cPrint').prop('checked', false);

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSelectedBreakup",
            contentType: "application/json; charset=utf-8",
            data: { FabricId: JSON.stringify(FabricId), Key_Number: JSON.stringify(JKey_Number), Process: JSON.stringify(Process) },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {

                    if (this.BreakType.indexOf("COLOUR") > -1) {
                        var Values = "";
                        var MainItem = this.BreakValue;

                        $('.CBreakColour').each(function () {
                            Values = $(this).val();
                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);
                            }
                        });
                    }

                    if (this.BreakType.indexOf("PRINT") > -1) {
                        var MainItem = this.BreakValue;
                        var Values = "";
                        $('.cPrint').each(function () {
                            Values = $(this).val();
                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);
                            }
                        });

                    }
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBuyer() {
    BindPartyApi("_DVBuyerImport", 1, {
        dropDownWidth: 200, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Buyer ...'
        , searchMode: 'containsignorecase', autoComplete: true
    });
}
function BindStyle(BuyerId, SelValue) {
    BindApiStyle("_DVStyleImport", BuyerId, 0, 0, {
        dropDownWidth: 200, SelectedValue: SelValue, width: 150, height: 25, placeHolder: 'Style ...'
        , searchMode: 'containsignorecase', autoComplete: true
    });
}

function BindKeynumber(BuyerId, StyleId, SelValue) {
    BindKeyNoApi("_DVKey_NumberImport", StyleId, 0, 0, { dropDownWidth: 200, SelectedValue: SelValue, OrderType: 1, width: 150, height: 25, placeHolder: 'Key Number ...', searchMode: 'containsignorecase', autoComplete: true });
}

function BindPOLockGrid() {
    var JKey_Number = $("#HKey_Number").val();

    $('#GrdPOLock').jqGrid('GridUnload');
    $("#GrdPOLock").jqGrid({
        url: URL + "/BindPOLockGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_number: JKey_Number },
        colNames: ['PO Type', 'PO NO', 'PO Date', 'Vendor', 'Unit', 'Material', 'Type/Print', 'Colour', 'Size/Quality', 'Process'
            , 'Unlock type', 'Unlock remark', '', '', ''
            , '', '', '', '', ''],
        colModel: [
            { name: 'POType', index: 'POType', align: 'left', width: 35 },
            { name: 'po_no', index: 'po_no', align: 'left', width: 35 },
            { name: 'Po_date', index: 'Po_date', align: 'left', width: 35 },
            { name: 'Vendor', index: 'Vendor', align: 'left', width: 100 },
            { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 35 },
            { name: 'ACCESSORY', index: 'N_CompCode', align: 'left', width: 50 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 35 },
            { name: 'Color', index: 'Color', align: 'left', width: 35 },
            { name: 'SIZEs', index: 'SIZEs', align: 'left', width: 35 },
            { name: 'process', index: 'process', align: 'left', width: 35 },

            { name: 'UnclockType', index: 'UnclockType', align: 'left', width: 50, formatter: POUnclockType },
            { name: 'UnclockRemark', index: 'UnclockRemark', align: 'left', width: 60, formatter: POUnclockRemark },

            { name: 'Refresh', index: 'Refresh', align: 'left', width: 30, formatter: PORefreshLink },
            { name: 'Unclock', index: 'Unclock', align: 'left', width: 30, formatter: POUnclockLink },

            { name: 'CompCode', index: 'CompCode', hidden: true },
            { name: 'MatType', index: 'MatType', hidden: true },

            { name: 'AccID', index: 'AccID', hidden: true },
            { name: 'TypePrintID', index: 'TypePrintID', hidden: true },
            { name: 'ColourID', index: 'ColourID', hidden: true },
            { name: 'SizeQualityID', index: 'SizeQualityID', hidden: true }
        ],
        height: 280,
        width: 1000,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        gridComplete: function () {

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
function POUnclockType(cellvalue, options, rowObject) {
    var str = "<select id='ddlUnclockType-" + options.rowId + "' style='width:80px;' >";
    str += "<option value=''></option>";
    str += "<option value='GRN LOCK'>GRN LOCK</option>";
    str += "<option value='BILLPASSING LOCK'>BILLPASSING LOCK</option>";
    str += "</select>";
    return str;
}
function POUnclockRemark(cellvalue, options, rowObject) {
    var str = "<input id='txtUnclockRemark-" + options.rowId + "' Type='text' />";
    return str;
}
function PORefreshLink(cellvalue, options, rowObject) {
    var str = "<a id='lnkPORefresh-" + options.rowId + "' onClick='PORefresh(" + options.rowId + ")' ><u>Refresh</u></a>";
    return str;
}
function POUnclockLink(cellvalue, options, rowObject) {
    var str = "<a id='lnkPOunlock-" + options.rowId + "' onClick='POUnlock(" + options.rowId + ")' ><u>Unlock</u></a>";
    return str;
}
function PORefresh(RowID) {

    var po_no = $('#GrdPOLock').jqGrid('getCell', RowID, 'po_no');
    var CompCode = $('#GrdPOLock').jqGrid('getCell', RowID, 'CompCode');
    var MatType = $('#GrdPOLock').jqGrid('getCell', RowID, 'MatType');

    $.ajax({
        type: 'POST',
        url: URL + "/RefreshPO",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",PoNO:" + JSON.stringify(po_no) +
            ",MatType:" + JSON.stringify(MatType) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            alert(response.d);
            BindPOLockGrid();
        }
    });
}
function POUnlock(RowID) {

    var po_no = $('#GrdPOLock').jqGrid('getCell', RowID, 'po_no');
    var CompCode = $('#GrdPOLock').jqGrid('getCell', RowID, 'CompCode');
    var MatType = $('#GrdPOLock').jqGrid('getCell', RowID, 'MatType');

    var AccID = $('#GrdPOLock').jqGrid('getCell', RowID, 'AccID');
    var TypePrintID = $('#GrdPOLock').jqGrid('getCell', RowID, 'TypePrintID');
    var ColourID = $('#GrdPOLock').jqGrid('getCell', RowID, 'ColourID');
    var SizeQualityID = $('#GrdPOLock').jqGrid('getCell', RowID, 'SizeQualityID');
    var process = $('#GrdPOLock').jqGrid('getCell', RowID, 'process');

    var UnclockType = $('#ddlUnclockType-' + RowID).find("option:selected").val();
    var UnclockRemark = $('#txtUnclockRemark-' + RowID).val();

    $.ajax({
        type: 'POST',
        url: URL + "/UnlockPO",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",PoNO:" + JSON.stringify(po_no) +
            ",MatType:" + JSON.stringify(MatType) + ",AccID:" + JSON.stringify(AccID)
            + ",TypePrintID:" + JSON.stringify(TypePrintID) + ",ColourID:" + JSON.stringify(ColourID)
            + ",SizeQualityID:" + JSON.stringify(SizeQualityID) + ",process:" + JSON.stringify(process)
            + ",UnclockType:" + JSON.stringify(UnclockType) + ",UnclockRemark:" + JSON.stringify(UnclockRemark) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            // alert(response.d);
            BindPOLockGrid();
        }
    });
}
function BindImportableItems() {
    //   var JKey_Number = $("#HKey_Number").val();

    var JKeyNumber = $('#_DVKey_NumberImport').jqxComboBox('val');
    var MatType = $("#HMatType").val();
    var CompCode = $("#HCompcode").val();
    var Style = $("#HStyle").val();

    $('#GrdImportableItem').jqGrid('GridUnload');
    $("#GrdImportableItem").jqGrid({
        url: URL + "/BindImportedGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_number: JKeyNumber, MatType: MatType, CompCode: CompCode, Style: Style },
        colNames: ['<input type="checkbox" onclick="CheckedAllItem(event,this);"/>'
            , 'Item Type', 'Item', 'Purchase Type', 'TBC', 'Authorized Person', 'Budgeted Qty Per Garment', 'UOM', 'Rate', 'Rate Allowed Per Grmt(In Rs.)', 'Cost(In %)', 'Lead Time'
            , 'PCD', 'RIH Type', 'RIH Date', 'MOD',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 25, formatter: ChkImportItem },
            { name: 'MatType', index: 'MatType', align: 'left', width: 50 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 85, search: true },
            { name: 'Import', index: 'Import', align: 'left', width: 35 },
            { name: 'Confirmed', index: 'Confirmed', align: 'left', width: 20 },
            { name: 'Authorised_By', index: 'Authorised_By', align: 'left', width: 40 },
            { name: 'Consumption', index: 'Consumption', align: 'right', width: 30 },
            { name: 'UOM', index: 'UOM', align: 'left', width: 30 },
            { name: 'ItemRate', index: 'ItemRate', align: 'right', width: 20 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 20 },
            { name: 'Cost', index: 'Cost', align: 'right', width: 20 },
            { name: 'LeadTime', index: 'LeadTime', align: 'right', width: 20 },
            { name: 'pcd_Min', index: 'pcd_Min', align: 'left', width: 45 },
            { name: 'DaysType', index: 'DaysType', align: 'left', width: 35, formatter: RIHDaysType },
            { name: 'RIH', index: 'RIH', align: 'left', width: 45 },
            { name: 'mod', index: 'mod', align: 'left', width: 45 },
            { name: 'BudId', index: 'BudId', align: 'left', width: 1, hidden: true },
            { name: 'Rate_FOC', index: 'Rate_FOC', align: 'left', width: 1, hidden: true },
            { name: 'FabricID', index: 'FabricID', align: 'left', width: 1, hidden: true },
            { name: 'importID', index: 'importID', align: 'left', width: 1, hidden: true },
            { name: 'UOMID', index: 'UOMID', align: 'left', width: 1, hidden: true },
            { name: 'AuthID', index: 'AuthID', align: 'left', width: 1, hidden: true },
            { name: 'OldRate', index: 'OldRate', jsonmap: 'Rate', align: 'left', width: 1, hidden: true },
            { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', width: 1, hidden: true },
            { name: 'RowColor', index: 'RowColor', align: 'left', width: 1, hidden: true },
            { name: 'SamePremises', index: 'SamePremises', align: 'left', width: 1, hidden: true },
            { name: 'BreakupLink', index: 'BreakupLink', align: 'left', width: 35, formatter: BreakupLink },
            { name: 'BreakupData', index: 'BreakupData', align: 'left', width: 1, hidden: true },
            { name: 'FabCost', index: 'FabCost', align: 'left', width: 1, hidden: true },
            { name: 'AccCost', index: 'AccCost', align: 'left', width: 1, hidden: true },
            { name: 'ProdCost', index: 'ProdCost', align: 'left', width: 1, hidden: true },
            { name: 'AllColorBreakup', index: 'AllColorBreakup', hidden: true },
            { name: 'AllPrintBreakup', index: 'AllPrintBreakup', hidden: true },
            { name: 'AllCountryBreakup', index: 'AllCountryBreakup', hidden: true },
            { name: 'AllPONOBreakup', index: 'AllPONOBreakup', hidden: true },
            { name: 'AllItemBreakup', index: 'AllItemBreakup', hidden: true },
            { name: 'AllEDPNOBreakup', index: 'AllEDPNOBreakup', hidden: true },
            { name: 'AllStyleBreakup', index: 'AllStyleBreakup', hidden: true },
            { name: 'Breakup', index: 'Breakup', hidden: true },
            { name: 'FabricDays', index: 'FabricDays', hidden: true },
            { name: 'GroupAccessory', index: 'GroupAccessory', hidden: true },
            { name: 'Process', index: 'Process', hidden: true },
        ],

        height: 180,
        width: 850,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        gridComplete: function () {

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
function ChkImportItem(cellvalue, options, rowObject) {
    return '<input type="checkbox" class="CChildBox" id="ChkImportedItem-' + options.rowId + '" >';
}
function ImportBudgeting() {
    AddImportedData();
}
function GetGridImportDataBreakup() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdImportableItem").getDataIDs();
    var ArrCount = 0;


    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {

            if ($('#ChkImportedItem-' + idDetails[j]).prop('checked')) {

                GridJdata[ArrCount] = {
                    "Key_Number": $('#GrdImportableItem').jqGrid('getCell', idDetails[j], 'Key_Number')
                    , "FabricID": $('#GrdImportableItem').jqGrid('getCell', idDetails[j], 'FabricId')
                }
                ArrCount += 1;
            }
        }

    }

    return GridJdata;


}

function GetRequireSubAccessory(AccessoryName, Accessory, Mattype, BreakupData) {


    var row = BreakupData == null ? "" : BreakupData.toString().split('@');
    var result = true;

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetRequireSubAccessory",
            contentType: "application/json; charset=utf-8",
            data: { Mattype: JSON.stringify(Mattype), Accessory: JSON.stringify(Accessory) },
            dataType: "json",
            async: false,
            success: function (response) {
                var msg = "";
                $.each(response.d, function () {

                    var found = false;
                    for (var i = 0; i < row.length; i++) {
                        var col = row[i].split('~');
                        if (col[1] == this.DataValue) {
                            found = true;
                        }
                    }
                    if (found == false)
                        msg += this.DataValue + ",";


                });
                if (msg != "") {

                    $("#Lblmsg").text(msg + "Breakup Not exists against " + AccessoryName + ". Please Add");
                    result = false;
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    return result;
}

function ValidateGrid() {
    //    var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    var idDetails = $('#GrdMainBudgeting').getGridParam('data');

    if (idDetails.length <= 0) {
        alert('No Record to save ! ');
        return false;
    }
    var CheckGrpnum = "";
    var CheckDesc = "";
    var CheckSetPCS = "0";
    var FirstSetPCS = "";
    var Result = true;

    for (var j = 0; j < idDetails.length; j++) {
        var MatType = idDetails[j].MatType;
        var Fabric = idDetails[j].Fabric;
        var Import = idDetails[j].Import;
        var Confirmed = idDetails[j].Confirmed;
        var UOM = idDetails[j].UOM;
        var Process = idDetails[j].Process;
        var ItemRate = idDetails[j].ItemRate;

        if (idDetails[j].FabricID == 857) {

            if (idDetails[j].FabricID == 857 && parseFloat($("#HSewingCost").val()) > parseFloat(ItemRate)) {
                alert("Sewing Cost can't be less than " + parseFloat($("#HSewingCost").val()).toFixed(2));
                return false;
            }
        }


        for (var k = 0; k < idDetails.length; k++) {
            if (j != k) {
                var MatType1 = idDetails[k].MatType;
                var Fabric1 = idDetails[k].Fabric;
                var Import1 = idDetails[k].Import;
                var Confirmed1 = idDetails[k].Confirmed;
                var UOM1 = idDetails[k].UOM;
                var Process1 = idDetails[k].Process;

                //&& Import == Import1 && Confirmed == Confirmed1 && UOM == UOM1  Commented By Dillip And Pawan sir
                if (MatType == MatType1 && Fabric == Fabric1 && Process == Process1) {
                    Result = false;
                    if (Result == false) {
                        alert('Duplicate Record Found Please check !');
                        return false;
                    }

                } else {
                    Result = true;
                }
            }
        }
    }
}

function ValidateAddGrid() {
    var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    //var idDetails = $('#GrdMainBudgeting').getGridParam('data');

    //if (idDetails.length <= 0) {
    //    alert('No Record to save ! ');
    //    return false;
    //}
    var CheckGrpnum = "";
    var CheckDesc = "";
    var CheckSetPCS = "0";
    var FirstSetPCS = "";
    var Result = true;
    var GroupAlready = false;
    var GroupChildAlready = false;
    var MatType = $('#DDLMatType').find('option:selected').text();

    // var MatType= $("#HMatType").val();

    var Fabric = ""
    if ($("#DDL_Item").jqxComboBox('getSelectedItem') != null) {
        Fabric = $("#DDL_Item").jqxComboBox('getSelectedItem').label;
    }

    var Process = "";
    if ($("#DDL_Process").jqxComboBox('getSelectedItem') != null) {
        Process = $("#DDL_Process").jqxComboBox('getSelectedItem').label;
    }

    //    var Fabric = $('#DDL_Item').find('option:selected').text();

    var Import = $('#DDL_Purchasetype').find('option:selected').text();
    var Confirmed = ($('#DDL_TBC').find('option:selected').text() == '-Select-' ? '' : $('#DDL_TBC').find('option:selected').text());
    var UOM = $('#DDL_UOM').find('option:selected').text();

    var SelRowNo = $("#HSelectedRow").val();
    var ItemGroup = $('#HGroupType').val();
    var AccessoryGroupId = $('#HAccessoryGroup').val();
    var BudGroup_Prod = $('#HBudGroup_Prod').val();

    for (var k = 0; k < idDetails.length; k++) {

        var RowNo = idDetails[k];

        var MatType1 = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'MatType');
        var Fabric1 = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Fabric');
        var Import1 = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Import');
        var Confirmed1 = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Confirmed');
        var UOM1 = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'UOM');
        var ItemGroup1 = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'ItemGroup');
        var GroupAccessory1 = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'GroupAccessory');
        var RowColor = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'RowColor');
        var Process1 = $('#GrdMainBudgeting').jqGrid('getCell', RowNo, 'Process');

        //var MatType1 = idDetails[k].MatType;
        //var Fabric1 = idDetails[k].Fabric;
        //var Import1 = idDetails[k].Import;
        //var Confirmed1 = idDetails[k].Confirmed;
        //var UOM1 = idDetails[k].UOM;
        //var ItemGroup1 = idDetails[k].ItemGroup;
        //var GroupAccessory1 = idDetails[k].GroupAccessory;

        //alert(idDetails[k]);

        if (SelRowNo == RowNo || RowColor == "2")
            continue;

        //if (SelRowNo == idDetails[k]._id_ || idDetails[k].RowColor == "2")
        //    continue;

        if (ItemGroup == 'G' && AccessoryGroupId == GroupAccessory1 && RowColor != "2")
            GroupChildAlready = true;

        if ((ItemGroup == 'A' && (ItemGroup1 == 'G' && AccessoryGroupId == GroupAccessory1)) && RowColor != "2")
            GroupAlready = true;


        //&& Import == Import1 && Confirmed == Confirmed1 && UOM == UOM1  Discussed By Dillip Ji And Pawan Sir



        if (MatType == MatType1 && Fabric == Fabric1 && Process == Process1) {
            Result = false;
            if (Result == false) {
                alert('Duplicate Record Found Please check !');
                return false;
            }

        } else {
            Result = true;
        }

    }
    if (MatType.toUpperCase() == "ACCESSORY") {
        if (GroupAlready == true) {
            alert('Group Alredy added So you can`t add its Child  !');
            return false;
        }

        if (GroupChildAlready == true) {
            alert('Child Record Alredy added So you can`t add Group  !');
            return false;
        }
    }
}

function ValidateAddGrid_Detail() {
    //    var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    var idDetails = $('#GrdDetailBudgeting').getGridParam('data');

    //if (idDetails.length <= 0) {
    //    alert('No Record to save ! ');
    //    return false;
    //}
    var CheckGrpnum = "";
    var CheckDesc = "";
    var CheckSetPCS = "0";
    var FirstSetPCS = "";
    var Result = true;
    var GroupAlready = false;
    var GroupChildAlready = false;

    var MatType = $('#DDLMatType_detail').find('option:selected').text();


    var Fabric = ""
    if ($("#DDL_Item_detail").jqxComboBox('getSelectedItem') != null) {
        Fabric = $("#DDL_Item_detail").jqxComboBox('getSelectedItem').label;
    }


    var Import = $('#DDL_Purchasetype_detail').find('option:selected').text();
    var Confirmed = ($('#DDL_TBC_detail').find('option:selected').text() == '-Select-' ? '' : $('#DDL_TBC_detail').find('option:selected').text());
    var UOM = $('#DDL_UOM_detail').find('option:selected').text();

    var SelRowNo = $("#HSelectedRowdetail").val();


    for (var k = 0; k < idDetails.length; k++) {

        var MatType1 = idDetails[k].MatType;
        var Fabric1 = idDetails[k].Fabric;
        var Import1 = idDetails[k].Import;
        var Confirmed1 = idDetails[k].Confirmed;
        var UOM1 = idDetails[k].UOM;
        var ItemGroup1 = idDetails[k].ItemGroup;
        var GroupAccessory1 = idDetails[k].GroupAccessory;



        if (SelRowNo == idDetails[k].id || idDetails[k].RowColor == "2")
            continue;


        //&& Import == Import1 && Confirmed == Confirmed1 && UOM == UOM1  Discussed By Dillip Ji And Pawan Sir

        if (MatType == MatType1 && Fabric == Fabric1) {
            Result = false;
            if (Result == false) {
                alert('Duplicate Record Found Please check !');
                return false;
            }

        } else {
            Result = true;
        }

    }

}
function ValidateImportGrid() {
    var idImportDetails = jQuery("#GrdImportableItem").getDataIDs();
    var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    var MatType = '';

    var ActiveTab = $("#HMatType").val();
    if (ActiveTab == 'F')
        MatType = 'FABRIC';
    else if (ActiveTab == 'A')
        MatType = 'ACCESSORY';
    else if (ActiveTab == 'P')
        MatType = 'PRODUCTION';
    else
        MatType = 'OTHER';

    if (idImportDetails.length <= 0) {
        alert('No Record to Import ! ');
        return false;
    }
    var CheckGrpnum = "";
    var CheckDesc = "";
    var CheckSetPCS = "0";
    var FirstSetPCS = "";
    var Result = true;

    for (var j = 0; j < idImportDetails.length; j++) {

        var Fabric = $('#GrdImportableItem').jqGrid('getCell', idImportDetails[j], 'FABRIC');
        var Import = $('#GrdImportableItem').jqGrid('getCell', idImportDetails[j], 'PurchaseType');
        var Confirmed = $('#GrdImportableItem').jqGrid('getCell', idImportDetails[j], 'TBC');
        var UOM = $('#GrdImportableItem').jqGrid('getCell', idImportDetails[j], 'UOM');
        var Process = $('#GrdImportableItem').jqGrid('getCell', idImportDetails[j], 'Process');

        for (var k = 0; k < idDetails.length; k++) {
            var MatType1 = $('#GrdMainBudgeting').jqGrid('getCell', idDetails[k], 'MatType');
            var Fabric1 = $('#GrdMainBudgeting').jqGrid('getCell', idDetails[k], 'Fabric');
            var Import1 = $('#GrdMainBudgeting').jqGrid('getCell', idDetails[k], 'Import');
            var Confirmed1 = $('#GrdMainBudgeting').jqGrid('getCell', idDetails[k], 'Confirmed');
            var UOM1 = $('#GrdMainBudgeting').jqGrid('getCell', idDetails[k], 'UOM');
            var Process = $('#GrdMainBudgeting').jqGrid('getCell', idDetails[k], 'Process');
            // && Import == Import1 && Confirmed == Confirmed1 && UOM == UOM1 Commented BY PAwan sir and Dillip
            if (MatType == MatType1 && Fabric == Fabric1 && Process == Process1) {
                Result = false;
                if (Result == false) {
                    alert('Duplicate Record Found Please check !');
                    return false;
                }

            } else {
                Result = true;
            }

        }
    }
}
function FilteredGrid() {
    var MatType = $("#HMatType").val();



    var Fillter_Item = "F";
    if (MatType == "F")
        Fillter_Item = "FABRIC";
    else if (MatType == "A")
        Fillter_Item = "ACCESSORY";
    else if (MatType == "P")
        Fillter_Item = "PRODUCTION";
    else
        Fillter_Item = "OTHER";

    $("#gs_MatType").val(Fillter_Item);

    var grid = $("#GrdMainBudgeting");
    var postdata = grid.jqGrid('getGridParam', 'postData');

    var filterArray = new Array();
    var filterConidtion;

    filterConidtion = new Object();
    filterConidtion.field = "MatType";
    filterConidtion.op = "cn";
    filterConidtion.data = Fillter_Item;
    filterArray.push(filterConidtion);

    jQuery.extend(postdata, {
        filters: {
            "groupOp": "and",
            "rules": filterArray
        }
    });

    grid.jqGrid('setGridParam', {
        search: true,
        postData: postdata
    });

    grid.trigger("reloadGrid", [{
        page: 1
    }]);

    //var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
    var idDetails = $('#GrdMainBudgeting').getGridParam('data');

    for (var i = 0; i < idDetails.length; i++) {
        var Reccount = idDetails[i]._id_;
        var RowColor = idDetails[i].RowColor;// $('#GrdMainBudgeting').jqGrid('getCell', Reccount, 'RowColor');
        if (RowColor == 2 || RowColor == 3)
            $('#GrdMainBudgeting').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
    }

    if (MatType != 'P' && MatType != 'A')
        $("#GrdMainBudgeting").jqGrid('hideCol', ["BreakupLink"]);
    else
        $("#GrdMainBudgeting").jqGrid('showCol', ["BreakupLink"]);


}
function isValue(value, Type) {
    if (Type == 1) {

        if (typeof value === 'undefined' || value == null || value.toString().trim() == '') {
            return '';
        }
        else
            return value;
    }
    if (Type == 0) {
        if (typeof value === 'undefined' || value == null || isNaN(value) || value.toString().trim() == '') {
            return 0;
        }
        else
            return value;
    }

}
function loadJS(file) {

    // DOM: Create the script element
    var jsElm = document.createElement("script");
    // set the type attribute
    jsElm.type = "application/javascript";
    // make the script element load file
    jsElm.src = file;
    // finally insert the element to the body element in order to load the script
    document.body.appendChild(jsElm);
}

function exploreFolder() {
    var URL = "";
    $.get('/URL.txt', function (data) {
        var srcArr = data.split('\r\n');
        loadJS(srcArr[1])
        loadJS(srcArr[2])
    });
}

function ValidateCost(Type) {
    var Matype = $("#HMatType").val();
    //var TRate = $("#HT_Rate").val();
    var FOB = $("#HT_FOB").val();

    var FRate = $("#HT_FRate").val();
    var ARate = $("#HT_ARate").val();
    var PRate = $("#HT_PRate").val();
    var ORate = $("#HT_ORate").val();


    var Fabric_Cost = parseFloat($("#HFabric_Cost").val() == "" ? "0" : $("#HFabric_Cost").val());
    var Accessory_Cost = parseFloat($("#HAccessory_Cost").val() == "" ? "0" : $("#HAccessory_Cost").val());
    var Production_Cost = 0;// parseFloat($("#HProduction_Cost").val() == "" ? "0" : $("#HProduction_Cost").val());
    var Other_Cost = 0;//parseFloat($("#HOther_Cost").val() == "" ? "0" : $("#HOther_Cost").val());
    var SEGMENTS = $("#HSEGMENTS").val(this.SEGMENTS);


    FRate = parseFloat(FRate) > parseFloat(Fabric_Cost) ? parseFloat(FRate) : parseFloat(Fabric_Cost);
    ARate = parseFloat(ARate) > parseFloat(Accessory_Cost) ? parseFloat(ARate) : parseFloat(Accessory_Cost);
    PRate = parseFloat(PRate) > parseFloat(Production_Cost) ? parseFloat(PRate) : parseFloat(Production_Cost);
    ORate = parseFloat(ORate) > parseFloat(Other_Cost) ? parseFloat(ORate) : parseFloat(Other_Cost);

    if (parseFloat(FOB) < parseFloat(FRate + ARate + PRate + ORate) && Type == 0) {
        alert("Total Budgeting(" + parseFloat(FRate + ARate + PRate + ORate).toFixed(2) + ") Cost Exceeding FOB " + FOB);
        return false;
    }

    var FOBLimit = FOB * 95 / 100;
    if (parseFloat(FOBLimit) < parseFloat(FRate + ARate + PRate + ORate)) {//&& Type == 1
        alert("Total Budgeting(" + parseFloat(FRate + ARate + PRate + ORate).toFixed(2) + ") Cost Exceeding 95% FOB " + FOB);// FOBLimit.toFixed(2));
        return true;
    }

    //if (Matype == "A") {
    //    var ARate = parseFloat(TRate) > parseFloat(Accessory_Cost) ? parseFloat(TRate) : parseFloat(Accessory_Cost)
    //    if (FOB < (ARate + Fabric_Cost + Production_Cost + Other_Cost)) {
    //        alert("Total Budgeting Cost Exceding FOB " + FOB);
    //        return false;
    //    }
    //}

    //if (Matype == "P") {
    //    var FRate = parseFloat(TRate) > parseFloat(Production_Cost) ? parseFloat(TRate) : parseFloat(Production_Cost)
    //    if (FOB < (FRate + Fabric_Cost + Accessory_Cost + Other_Cost)) {
    //        alert("Total Budgeting Cost Exceding FOB " + FOB);
    //        return false;
    //    }
    //}

    //if (Matype == "O") {
    //    var FRate = parseFloat(TRate) > parseFloat(Other_Cost) ? parseFloat(TRate) : parseFloat(Other_Cost)
    //    if (FOB < (FRate + Fabric_Cost + Accessory_Cost + Production_Cost)) {
    //        alert("Total Budgeting Cost Exceding FOB " + FOB);
    //        return false;
    //    }
    //}
}

function AddImportedData() {

    var GridJdata = new Array();
    var idDetails = $('#GrdMainBudgeting').getGridParam('data');
    var ArrCount = 0;

    var Import_idDetails = $('#GrdImportableItem').getGridParam('data');
    var ty = 0;
    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {

            ty = 0;

            for (var k = 0; k < Import_idDetails.length; k++) {
                var Fabric1 = Import_idDetails[k].Fabric;
                if (Fabric1 == idDetails[j].Fabric && $('#ChkImportedItem-' + Import_idDetails[k]._id_).prop('checked') && idDetails[j].Rate == "0") {
                    ty = 1;
                }
            }

            if (ty == 0) {

                GridJdata[ArrCount] = {
                    "MatType": idDetails[j].MatType
                    , "Fabric": idDetails[j].Fabric
                    , "Import": idDetails[j].Import
                    , "Confirmed": idDetails[j].Confirmed
                    , "Authorised_By": idDetails[j].Authorised_By
                    , "Consumption": idDetails[j].Consumption
                    , "UOM": idDetails[j].UOM
                    , "ItemRate": idDetails[j].ItemRate
                    , "Rate": idDetails[j].Rate
                    , "Cost": idDetails[j].Cost
                    , "LeadTime": idDetails[j].LeadTime
                    , "pcd_Min": idDetails[j].pcd_Min
                    , "DaysType": idDetails[j].DaysType
                    , "FabricDays": idDetails[j].FabricDays
                    , "RIH": idDetails[j].RIH
                    , "mod": idDetails[j].mod
                    , "BudId": idDetails[j].BudId
                    , "Rate_FOC": idDetails[j].Rate_FOC
                    , "FabricID": idDetails[j].FabricID
                    , "importID": idDetails[j].importID
                    , "UOMID": idDetails[j].UOMID
                    , "AuthID": idDetails[j].AuthID
                    , "OldRate": idDetails[j].OldRate
                    , "ShippedStatus": 0
                    , "RowColor": idDetails[j].RowColor
                    , "SamePremises": 1
                    , "BreakupData": idDetails[j].BreakupData
                    , "Breakup": idDetails[j].Breakup
                    , "FabricDays": idDetails[j].FabricDays
                    , "MinRate": idDetails[j].MinRate
                    , "ItemGroup": idDetails[j].ItemGroup
                    , "BudGroup": idDetails[j].BudGroup
                    , "GroupAccessory": idDetails[j].GroupAccessory
                    , "Process": idDetails[j].Process
                }

                ArrCount += 1;

            }

        }

    }


    var MainDetails = $('#GrdMainBudgeting').getGridParam('data');


    var CurrRowNo = $("#HSelectedRow").val();

    if (Import_idDetails.length > 0) {

        for (var j = 0; j < Import_idDetails.length; j++) {
            if ($('#ChkImportedItem-' + Import_idDetails[j]._id_).prop('checked')) {

                ty = 0;

                for (var k = 0; k < MainDetails.length; k++) {
                    //var GroupAccessory1 = MainDetails[k].GroupAccessory;
                    //if (GroupAccessory1 == idDetails[j].GroupAccessory) {
                    //    ty = 1;
                    //}
                    var Fabric1 = MainDetails[k].Fabric;
                    if (Fabric1 == Import_idDetails[j].Fabric && MainDetails[k].Rate != "0") {
                        ty = 1;
                    }
                }

                if (ty == 0) {

                    GridJdata[ArrCount] = {
                        "MatType": Import_idDetails[j].MatType
                        , "Fabric": Import_idDetails[j].Fabric
                        , "Import": Import_idDetails[j].Import
                        , "Confirmed": Import_idDetails[j].Confirmed
                        , "Authorised_By": Import_idDetails[j].Authorised_By
                        , "Consumption": Import_idDetails[j].Consumption
                        , "UOM": Import_idDetails[j].UOM
                        , "ItemRate": Import_idDetails[j].ItemRate
                        , "Rate": Import_idDetails[j].Rate
                        , "Cost": Import_idDetails[j].Cost
                        , "LeadTime": Import_idDetails[j].LeadTime
                        , "pcd_Min": Import_idDetails[j].pcd_Min
                        , "DaysType": Import_idDetails[j].DaysType// $('#lblDaysType-' + (j + 1)).text()
                        , "FabricDays": Import_idDetails[j].FabricDays// $('#lblFabricDays-' + (j + 1)).text()
                        , "RIH": Import_idDetails[j].RIH
                        , "mod": Import_idDetails[j].mod
                        , "BudId": 0//idDetails[j].BudId
                        , "Rate_FOC": Import_idDetails[j].Rate_FOC
                        , "FabricID": Import_idDetails[j].FabricID
                        , "importID": Import_idDetails[j].importID
                        , "UOMID": Import_idDetails[j].UOMID
                        , "AuthID": Import_idDetails[j].AuthID
                        , "OldRate": Import_idDetails[j].OldRate
                        , "ShippedStatus": 0
                        , "RowColor": Import_idDetails[j].RowColor
                        , "SamePremises": 1
                        , "BreakupData": Import_idDetails[j].BreakupData

                        //, "AllColorBreakup": idDetails[j].AllColorBreakup
                        //, "AllPrintBreakup": idDetails[j].AllPrintBreakup
                        //, "AllCountryBreakup": idDetails[j].AllCountryBreakup
                        //, "AllPONOBreakup": idDetails[j].AllPONOBreakup
                        //, "AllItemBreakup": idDetails[j].AllItemBreakup
                        //, "AllEDPNOBreakup": idDetails[j].AllEDPNOBreakup
                        //, "AllStyleBreakup": idDetails[j].AllStyleBreakup
                        , "Breakup": Import_idDetails[j].Breakup
                        , "GroupAccessory": Import_idDetails[j].GroupAccessory
                        , "FabricDays": Import_idDetails[j].FabricDays
                        , "MinRate": Import_idDetails[j].MinRate
                        , "ItemGroup": Import_idDetails[j].ItemGroup
                        , "BudGroup": Import_idDetails[j].BudGroup
                        , "Process": Import_idDetails[j].Process
                    }
                    ArrCount += 1;
                }
            }
        }

    }


    var Reccount = 0;
    var mydata = GridJdata;

    jQuery("#GrdMainBudgeting").jqGrid("clearGridData");
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdMainBudgeting").jqGrid('addRowData', Reccount, mydata[i]);

        var idDetails = jQuery("#GrdMainBudgeting").getDataIDs();
        var RowColor = $('#GrdMainBudgeting').jqGrid('getCell', Reccount, 'RowColor');
        if (RowColor == 2 || RowColor == 3)
            $('#GrdMainBudgeting').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
    }

    FilteredGrid();
}

function CheckedAllItem(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdImportableItem").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;
        if (ctrl.checked == true) {
            $('#ChkImportedItem-' + CurrRow).prop('checked', true);
        }
        else {
            $('#ChkImportedItem-' + CurrRow).prop('checked', false);
        }


    }
}

function ValidateRate(ItemType, Item, Key_Number) {
    var CurrRate = $("#TxtRate").val();

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/ValidateRate",
        dataType: 'json',
        async: false,
        data: "{ItemType:" + JSON.stringify(ItemType) + ",Item:" + JSON.stringify(Item) + ",Key_Number:" + JSON.stringify(Key_Number) + ",CurrRate:" + JSON.stringify(CurrRate) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var ArrResult = response.d.split('$');
            if (parseInt(ArrResult[1]) > 0) {
                alert('PO Locked ! can`t update Budgeting of this item !');
                Success = false;//doesnt goes here              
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


function MinRate(ItemType, Item, Key_Number) {
    var CurrRate = $("#TxtRate").val();

    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/MinRate",
        dataType: 'json',
        async: false,
        data: "{ItemType:" + JSON.stringify(ItemType) + ",Item:" + JSON.stringify(Item) + ",Key_Number:" + JSON.stringify(Key_Number) + ",CurrRate:" + JSON.stringify(CurrRate) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var ArrResult = response.d.split('$');
            if (parseFloat(ArrResult[0]) <= CurrRate && parseFloat(ArrResult[1]) >= CurrRate) {
                Success = true;//doesnt goes here              
            }
            else {
                $("#lblWarning").text("As per history " + Item + " cost can't less then " + ArrResult[0]);
                $("#Dv_Warning").dialog("open");
                // alert("As per history " + Item + " cost can't less then " + ArrResult[0]);
                Success = false;
            }
        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here
        }
    });
    //done after here
    return Success;
}



function GetAvg(Key_Number) {
    $("#HBrk_Avg_rate").val(0);
    var CurrRate = $("#TxtRate").val();
    var ColourBreak = GetColourBreakUpData();
    var PrintBreak = GetPrintBreakUpData();
    var Success = false;
    if (ColourBreak != "" || PrintBreak != "")
        Success = true;

    $.ajax({
        type: "POST",
        url: URL + "/GetAvg",
        dataType: 'json',
        async: false,
        data: "{Colour:" + JSON.stringify(ColourBreak) + ",Print:" + JSON.stringify(PrintBreak) + ",Key_Number:"
            + JSON.stringify(Key_Number) + ",CurrRate:" + JSON.stringify(CurrRate) + "}",
        contentType: "application/json; charset=utf-8",
        success: function (response) {

            $("#HBrk_Avg_rate").val(response.d);
            Success = true;

        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here
        }
    });
    //done after here
    return Success;
}

function OpenBudgetingReport(Type) {
    //var Check = CheckSession();
    //var number = Check.replace(/[^0-9]/g, '')
    //if (number == 0)
    //    return;

    var page = "";

    //page = "/Reports/BudgetingReport.aspx?KeyNo=" + $("#lblkeyNumber").text() + "";
    if (Type == 0)
        page = "/ExportOrder/Report/Export_Order_Report/SummaryPopup.aspx?KeyNo=" + $("#LblKey_number").text() + "";
    else
        page = "/ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + $("#LblKey_number").text() + "";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            resizable: false,
            position: ['center', 'center'],
            //show: 'blind',
            //hide: 'blind',
            height: 550,
            width: "92%",
            title: "Budgeting Report"

        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function BindGroupType(Accessory, Mattype) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindGroupDetail",
            contentType: "application/json; charset=utf-8",
            data: { Mattype: JSON.stringify(Mattype), Accessory: JSON.stringify(Accessory) },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {
                    $('#HGroupType').val(this.DataId);
                    $('#HBudGroup_Prod').val(this.DataValue);
                    $('#HAccessoryGroup').val(this.Title);

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


}


function EditAllBreakUp(rowId, disStatus) {
    ResetBreakUp();

    var AllColourBreak = $("#GrdMainBudgeting").jqGrid('getCell', rowId, 'AllColorBreakup');
    var AllSelColour = AllColourBreak.split(',');
    for (var j = 0; j <= AllSelColour.length; j++) {
        var Values = "";
        var MainItem = AllSelColour[j];
        $('.CBreakColour').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }

    var AllPrintBreakup = $("#GrdMainBudgeting").jqGrid('getCell', rowId, 'AllPrintBreakup');
    var AllSelPrint = AllPrintBreakup.split(',');
    for (var j = 0; j <= AllSelPrint.length; j++) {
        var Values = "";
        var MainItem = AllSelPrint[j];
        $('.cPrint').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }
}


function ResetBreakUp() {

    var Values = "";
    $('.CBreakColour').each(function () {
        Values = $(this).val();
        $(":checkbox[value='" + Values + "']").attr("checked", false);
    });


    $('.cPrint').each(function () {
        Values = $(this).val();
        $(":checkbox[value='" + Values + "']").attr("checked", false);
    });


}