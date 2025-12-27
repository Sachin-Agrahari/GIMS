var URL = "IssueChallan_Fab.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
    ChangeTypeItem();

    $("#DialogRackBin").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 300,
        width: 580,
        closeOnEscape: true,
        id: 'Dialograckbin',
        title: "RACK BIN BREAKUP <br/>"
            + "<div style='width:553px;padding-left: 0px;'><label style='margin-left: -8px;' class='lblBrack'>Tot Bal.Qty:</label>"
            + " <label class='lblBrack' style='color:red' id='BalQty'></label> <label class='lblBrack'>Total Qty:</label><label class='lblBrack' style='color:red' id='TotalQty'>"
            + "</label><label class='lblBrack'>Remaining Bal Qty:</label><label class='lblBrack' style='color:red' id='LblRemBalQty'>0</label>"
            + " <table style='width: 545px;'><tr>"
            + "<td style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold; width: 10%'>Rack No</td>"
            + "<td style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold; width: 11%'>Bin No</td>"
            + "<td style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold; width: 13%'>Bale No</td>"
            + "<td style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold; width: 8%'>Status</td>"
            + "<td style='text-align: right; font-family: Calibri; font-size: 12px; font-weight: bold; width: 13%'>Rec. Qty</td>"
            + "<td style='text-align: right; font-family: Calibri; font-size: 12px; font-weight: bold; width: 11%'>Cal.Qty</td></tr></table></div>",
        beforeClose: function () {
            return CallOnrackBinclose();
        }

    });

    GenerateGRNNo();
    // BindGrid();
    BindMainGrid();
    SlideUpDown();
    BindCommonControl(1, "DDLFabric");
    BindGRNNO(6);
    BindStyle(7);
    ControlEvens();
    BindBalGrid(0);


    $("#btnEdit").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var RecCount = jQuery("#GrdIssueChallan").jqGrid('getGridParam', 'records');
        var mydata = GetValueSet();
        for (var i = 0; i <= mydata.length; i++) {
            RecCount += 1;
            jQuery("#GrdIssueChallan").jqGrid('addRowData', RecCount, mydata[i]);
        }


        // jQuery("#GrdIssueChallan").trigger("reloadGrid");

        $("#DVAddGRNItemPopUp").dialog("close");
    });
    $("#chkAssorted").change(function () {
        if ($("#chkAssorted").is(':checked')) {
            BindVendor('A', 0);
        }
        else {
            BindVendor('I', 0);
        }
    })
    $("#DDLStatus").change(function () {
        BindVendor('I', 0);
    })
    $("#btn_Save").click(function () {


        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        var VendorId = $("#DDLVendor").find('option:selected').val();
        if (VendorId == 0) {
            alert('Please select party !');
            return;
        }

        var GrdIssueChallan = jQuery("#GrdIssueChallan").jqGrid('getGridParam', 'records');
        if (GrdIssueChallan == "0") {
            alert("Empty Record can't be save!")
            return;
        }

        if (ValidateQty() == false)
            return;

        //if ($("#chkAssorted").is(':checked')) {
        //    if (ValidateGST() == false)
        //        return;
        //}


        $("#DvConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            show: 'blind',
            hide: 'blind',
            title: 'Confirmation',
            buttons: {
                "Confirm": function () {
                    $("#btn_Save").hide();
                    var Add = "Add";
                    SaveIssueChallane(Add);
                    $(this).dialog("close");
                },
                "Close": function () {
                    $(this).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background-color", "SkyBlue !important").css("padding-left", "15px").css("font-family", "Calibri");


    })
    $("#btn_Update").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var VendorId = $("#DDLVendor").find('option:selected').val();
        if (VendorId == 0) {
            alert('Please select party !');
            return;
        }

        var GrdIssueChallan = jQuery("#GrdIssueChallan").jqGrid('getGridParam', 'records');
        if (GrdIssueChallan == "0") {
            alert("Empty Record can't be save!")
            return;
        }
        //if ($("#chkAssorted").is(':checked')) {

            if (ValidateGST() == false)
                return;
     //   }

        $("#DvConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            show: 'blind',
            hide: 'blind',
            title: 'Confirmation',
            buttons: {
                "Confirm": function () {
                    var Edit = "Edit";
                    $("#upDate").val(1)
                    SaveIssueChallane(Edit);
                    $(this).dialog("close");
                },
                "Close": function () {
                    $(this).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background-color", "SkyBlue !important").css("padding-left", "15px").css("font-family", "Calibri");


    })
    $("#BtnNew").click(function () {
        window.location.reload();
    })
    $("#btn_Edit").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        $("#EditID").val(0);
        $("#HCheckBeackAddEdit").val(0);
        BindCommonControl(1, "DDLFabric");
        $("#DVAddGRNItemPopUpEdit").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            height: 450,
            width: 875,
            id: 'DialogAddItemPopup',
            title: "Edit Items"

        });
        BindEditChallaNO();
        BindBalGridEdit(0)
        //   $("#btn_Update").hide();
        //  $("#btn_Save").show();

    })
    $("#DDLMGRN_noEdit").change(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var GCValue = $(this).find("option:selected").val();
        $("#txtGRNNoEdit").val(GCValue);
        BindBalGridEdit(0);

    })
    $("#btnEditt").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        getallchallno();
        BindMainGridEdt();
        var idDetails = jQuery("#GrdBalItemEdit").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            var check = $("#ckb" + CurrRow + "").prop('checked') == true;
            if (check == true) {
                var Challanno = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'Grn_no');
                var Grn_Dt = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'Grn_Dt');
                var VendorID = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'VendorID');
                var HAllRackBin = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'HAllRackBin');

                if (HAllRackBin.indexOf('Assorted') > -1) {
                    $("#chkAssorted").prop('checked', true);
                    BindVendor('A', VendorID);
                }
                else {
                    $("#chkAssorted").prop('checked', false);
                    BindVendor('I', VendorID);
                }

                $("#LblChallanNo").text(Challanno);
                $("#TxtChallanDate").val(Grn_Dt);
                $('#DDLVendor').val(VendorID).attr("selected", "selected");
            }
        }
        $("#DVAddGRNItemPopUpEdit").dialog("close");
        $("#btn_Update").show();
        $("#btn_Save").hide();
        $("#DDLVendor").attr('disabled', 'disabled');
        $("#PopupChp").text("Challan No");
        $("#BtnAdd").attr("disabled", true);
        $("#btnPrint").css("display", "");
    });

    var UserRights = $("#HUserRights").val();
    if (UserRights == 1) {
        //$('#txtFDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    autoOpen: false,
        //    onSelect: function (dateText, inst) {
        //        BindBalGridEdit(0)
        //    }
        //}).datepicker("setDate", "-10D");

        //$('#txtTDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    autoOpen: false,
        //    onSelect: function (dateText, inst) {
        //        BindBalGridEdit(0)
        //    }
        //}).datepicker("setDate", "0");
    } else {
        $("#txtFDate").prop("disabled", true);
        $("#txtTDate").prop("disabled", true);
        //$('#txtFDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    autoOpen: false,
        //    onSelect: function (dateText, inst) {
        //        BindBalGridEdit(0)
        //    }
        //}).datepicker("setDate", "-2D");

        //$('#txtTDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    autoOpen: false,
        //    onSelect: function (dateText, inst) {
        //        BindBalGridEdit(0)
        //    }
        //}).datepicker("setDate", "0");
    }

    $("#TxtScanedChallan").keypress(function (e) {


        if (e.which == 13) {

            var ScannedText = $(this).val();
            var res = ScannedText.split("-");
            var MID = res[3];
            var Premises = res[0];
            var ChallanNo = res[1] + "-" + res[2];
            $("#ScanChallno").val(ChallanNo);
            $("#MScanChallno").val(MID);

            var AllChallanno = "";
            var ScanChallno = $("#ScanChallno").val();
            var MScanChallno = $("#MScanChallno").val();
            var MaterialGroup = 0;
            var idDetails = jQuery("#GrdBalItem").getDataIDs();
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var Challanno = $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Grn_no')
                if (Challanno == ScanChallno) {
                    var RowWiseReackBin = $("#GrdBalItem").jqGrid('getCell', CurrRow, 'HAllRackBin');
                    var ReckBin = RowWiseReackBin.split('@');
                    for (var I = 1; I < ReckBin.length; I++) {
                        var AllFields = ReckBin[I - 1].split('~');
                        MaterialGroup = AllFields[6];
                        if (Challanno == ScanChallno.trim() && MScanChallno == MaterialGroup) {
                            var TValue = $("#GrdBalItem").jqGrid('getCell', CurrRow, 'BalanceQty');
                            $("#TxtIssueQty-" + CurrRow).val(TValue)
                            $("#GrdBalItem").jqGrid('setCell', CurrRow, 'SortField', TValue);
                        }
                    }
                }
            }
            $("input[name='GRNNO']").each(function () {
                var ChallanNoG = $(this).val();
                if (ChallanNo.trim() == ChallanNoG.trim()) {
                    $(":checkbox[value=" + ChallanNoG + "]").attr("checked", "true");
                    $("#txtGRNNo").val(ChallanNoG);
                }
            });


            setTimeout(function () {

                var mydata = GetValueSetScann();
                var mydataNEW = GetValueSetScannRebind();
                jQuery("#GrdBalItem").jqGrid("clearGridData");
                for (var i = 0; i <= mydata.length; i++)
                    jQuery("#GrdBalItem").jqGrid('addRowData', i + 1, mydata[i]);

                for (var j = 0; j <= mydataNEW.length; j++)
                    jQuery("#GrdBalItem").jqGrid('addRowData', j + 1, mydataNEW[j]);
                if (mydata == "") {
                    alert("Already Issue")
                }
            }, 200)
            setTimeout(function () {
                var idDetails = jQuery("#GrdBalItem").getDataIDs();
                for (var K = 0; K < idDetails.length; K++) {
                    var CurrRow = K + 1;
                    var SortField = $("#GrdBalItem").jqGrid('getCell', CurrRow, 'SortField');
                    $("#TxtIssueQty-" + CurrRow).val(SortField)
                }
            }, 300)

            $("#ScanChallno").val('');
            return false;
        }

    });
    $("#TxtScanedChallan").keyup(function (e) {
        var ScannedText1 = $(this).val();
        if (ScannedText1 == "") {
            BindBalGrid(0)
        }
    })
    $("#btnPrint").click(function () {

        //  var url = "/Reports/IssueChallan.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&Compcode=" + $("#HCompcode").val() + "";
        var url = "/Reports/PrintReport.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&Compcode=" + $("#HCompcode").val() + "&Portrait=0&ReportName=FabricIssue&Option=1";
        window.open(url, 'popup_windkowissueippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
    });
    BindGSTDetails();
    $("#DDLGSTPer").change(function () {

        var Rate = 0;
        var CurrentQty = 0;

        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        if ($("#btn_Save").is(":visible")) {
            Rate = parseFloat($("#txtissueRate-" + RowNo).val());
            CurrentQty = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty'));
        }
        else {
            Rate = parseFloat(($("#TxtRateEdit-" + RowNo).val() == '' ? '0' : $("#TxtRateEdit-" + RowNo).val()));
            CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalanceQty');
        }
        var TaxPer = $(this).find('option:selected').val();
        var totalVal = 0;
        if (TaxPer != 0) {
            totalVal = (parseFloat(CurrentQty * Rate) + parseFloat((CurrentQty * Rate) * TaxPer) / 100).toFixed(3);
        }

        $("#TxtTotalValue").val(totalVal);
    });
    $("#DDLVendor").change(function () {
        GenerateGRNNo();
    });
    $("#BtnAddGSTDetail").click(function () {

        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        var GSTPer = $("#DDLGSTPer").find('option:selected').val();
        var TotalValue = parseFloat($("#TxtTotalValue").val());
        var HSNCode = $("#TxtHSNCode").val();
        var SACCode = $("#TxtSACCode").val();
        var CuurrRecQty = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty'));

        //if (GSTPer == 0) {
        //    alert('Please Select GST%');
        //    return false;
        //}

        if (HSNCode == '' && SACCode == '') {
            alert('Please Enter HSN Code or SAC Code !');
            return false;
        }

        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'GSTPer', GSTPer);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'TotalValue', TotalValue);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'HSNCode', HSNCode);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'SACCode', SACCode);

        $("#AGSTdet" + RowNo).text(GSTPer);
        ReplicateTCS(RowNo)

        $("#DvDialogGST").dialog('close');

    });
    $("#TxtTCSPer").blur(function () {
        ReplicateTCS(0)
    });
});
function CalculateGSTValue(RowNo) {

    var Gst_Per = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer') == '' ? 0 : $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer'));

    if ($("#btn_Save").is(":visible")) {
        Rate = parseFloat($("#txtissueRate-" + RowNo).val().trim() == '' ? '0' : $("#txtissueRate-" + RowNo).val());
        CurrentQty = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty'));
    }
    else {
        Rate = parseFloat(($("#TxtRateEdit-" + RowNo).val().trim() == '' ? '0' : $("#TxtRateEdit-" + RowNo).val()));
        CurrentQty = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalanceQty'));
    }

    var TotalValue = 0;
    TotalValue = (parseFloat(CurrentQty * Rate) + parseFloat((CurrentQty * Rate) * Gst_Per) / 100).toFixed(3);


    $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'TotalValue', TotalValue);
}
function OnLoadCallEditMethod(CompCode, MatType, LoginName, CompName, IPAddress, CompID, IssueChallanNo, YarnType, Date1, Date2) {
    $("#HCompcode").val(CompCode);
    $("#HMatType").val(MatType);
    $("#HLoginName").val(LoginName);
    $("#HCompname").val(CompName);
    $("#HIPAddress").val(IPAddress);
    $("#HComPID").val(CompID);
    $("#HIssueType").val(IssueChallanNo);
    $("#HYarnType").val(YarnType);
    if (YarnType == 0)
        $('#LblMainHeading').text('Issue Challan Fabric')
    else
        $('#LblMainHeading').text('Issue Challan YARN')

    $('#TxtChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtFDate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
        onSelect: function (dateText, inst) {
            BindBalGridEdit(0)
        }
    }).datepicker("setDate", "-10D");

    $('#txtTDate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
        onSelect: function (dateText, inst) {
            BindBalGridEdit(0)
        }
    }).datepicker("setDate", "0");

    $('#TxtChallanDate').val(Date1);
    $('#txtTDate').val(Date1);
    $('#txtFDate').val(Date2);

    $('#DDLVendor').change(function () {
        GetGSTBillHead();
    });

    BindVendor('I', 0);
    SetPermission();

    BindGSTChallanHead();

}
function CallOnrackBinclose() {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return false;

    var CurrRowId = $("#DialogRackBin").data("CurrRowId");
    var CheckToQty = $("#TotalQty").text();
    var CheckBalQty = $("#LblRemBalQty").text();

    if (parseFloat(CheckToQty) == parseFloat(CheckBalQty)) {
        $("#TxtIssueQty-" + CurrRowId).val(0);
        //    $('#DialogRackBin').dialog('close');
        return true;
    }

    var HCheckBeackAddEdit = $("#HCheckBeackAddEdit").val();
    var RowWiseReackBin = "";

    if (HCheckBeackAddEdit == 0) {
        var TotalValue = 0;

        var rowCount = $('#TblRackBin tr').length;
        for (var j = 2; j <= rowCount; j++) {
            var CurrRow = j - 1;
            var txtIssueQty = $("#txtIssueQty" + CurrRow).val();
            if (txtIssueQty != "" && txtIssueQty != "0") {
                var Rack = $("#LblRack" + CurrRow).text();
                var Binno = $("#LblBin" + CurrRow).text();
                var BaleNo = $("#LblBaleNo" + CurrRow).text();
                var Grn_status = $("#LblStatus" + CurrRow).text();
                var Recvd_qty = $("#LblRecvdQty" + CurrRow).text();
                var txtIssueQty = $("#txtIssueQty" + CurrRow).val();
                var HGID = $("#HGID" + CurrRow).val();
                var OldGRNID = $("#OldGRNID" + CurrRow).val();

                if (Binno != "" && Recvd_qty != "" && Recvd_qty != "0" && BaleNo != "0" && BaleNo != "")
                    RowWiseReackBin += Rack + '~' + Binno + '~' + BaleNo + '~' + Grn_status + '~' + txtIssueQty + '~' + HGID + '~' + Recvd_qty + '~' + OldGRNID + '@';

                TotalValue += parseFloat(txtIssueQty);
            }
        }

        var TotalQty = $("#TotalQty").text();
        debugger;
        if (parseFloat(TotalQty).toFixed(2) != parseFloat(TotalValue).toFixed(2)) {
            alert(" Total Qty:-" + TotalQty)
            // setTimeout(function () {
            //  $('#DialogRackBin').dialog('open');
            $("#TblRackBin").show();
            //  }, 500)
            return false;
        }
        if (RowWiseReackBin != "") {
            $("#GrdBalItem").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
            $("#GrdBalItem").jqGrid('setCell', CurrRowId, 'HiddenAllRackBin', RowWiseReackBin);
            //$("#GrdIssueChallan").jqGrid('setCell', CurrRowId, 'HiddenAllRackBin', RowWiseReackBin);
        }
    } else {
        var CurrRowId = $("#DialogRackBin").data("CurrRowId");
        var TotalValue = 0;
        var RowWiseReackBin = 0;
        var rowCount = $('#TblRackBin tr').length;

        for (var j = 2; j <= rowCount; j++) {
            var CurrRow = j - 1;
            var txtIssueQty = $("#txtIssueQty" + CurrRow).val();
            if (txtIssueQty != "" && txtIssueQty != "0") {
                var Rack = $("#LblRack" + CurrRow).text();
                var Binno = $("#LblBin" + CurrRow).text();
                var BaleNo = $("#LblBaleNo" + CurrRow).text();
                var Grn_status = $("#LblStatus" + CurrRow).text();
                var Recvd_qty = $("#LblRecvdQty" + CurrRow).text();
                var txtIssueQty = $("#txtIssueQty" + CurrRow).val();
                var HGID = $("#HGID" + CurrRow).val();
                if (Binno != "" && Recvd_qty != "" && Recvd_qty != "0" && BaleNo != "0" && BaleNo != "")
                    RowWiseReackBin += Rack + '~' + Binno + '~' + BaleNo + '~' + Grn_status + '~' + txtIssueQty + '~' + HGID + '~' + Recvd_qty + '@';

                TotalValue += parseFloat(txtIssueQty);
            }
        }

        var TotalQty = $("#TotalQty").text();
        if (parseFloat(TotalQty).toFixed(2) != parseFloat(TotalValue).toFixed(2)) {
            alert(" Total Qty:-" + TotalQty)
            ///// setTimeout(function () {
            //   $('#DialogRackBin').dialog('open');
            //  }, 500)
            return false;
        }

        if (RowWiseReackBin != "") {
            $("#GrdBalItem").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
            $("#GrdBalItem").jqGrid('setCell', CurrRowId, 'HiddenAllRackBin', RowWiseReackBin);
            $("#GrdBalItem").jqGrid('setCell', CurrRowId, 'HChek', 1);
        }
    }

    return true;

}
function GenerateGRNNo() {

    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Process = "Process";
    var Party = $("#DDLVendor").find('option:selected').val();
    var YarnType = $("#HYarnType").val();
    var DDLStatus = $("#DDLStatus").find('option:selected').val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateGRNNo",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Process:" + JSON.stringify(Process) + ",MatType:"
            + JSON.stringify(MatType) + ",Party:" + JSON.stringify(Party) + ",YarnType:" + JSON.stringify(YarnType) + ",DDLStatus:" + JSON.stringify(DDLStatus) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblChallanNo").text(response.d);

        }
    });

}
function SetPermission() {

    $.ajax({
        type: 'POST',
        url: URL + "/SetPermission",
        data: {},
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $.each(response.d, function () {
                $("#HUserRights").val(this.SPLPermission);
                $("#HUserEdit").val(this.Edit);
            });
        }
    });

}
function GetGSTBillHead() {
    var party = $("#DDLVendor").find("option:selected").val();

    var Ccode = $("#HCompcode").val();
    $.ajax(
    {
        type: "GET",
        url: URL + '/GetGST_BillHead',
        contentType: "application/json; charset=utf-8",

        data: { compcode: JSON.stringify(Ccode), partyid: JSON.stringify(party) },
        dataType: "json",
        success: function (r) {

            //$("#DDLGSTChallanHead").find("option:selected").val(r.d.toString().trim());
            var required = r.d.toString().trim();
            $('#DDLGSTChallanHead option').map(function () {
                if ($(this).text() == required) return this;
            }).attr('selected', 'selected');

        },

        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindVendor(Type, Vendor) {
    $('#DDLVendor').find('option').remove();
    var Status = $("#DDLStatus").find("Option:selected").val();
    var CompCode = $("#HCompcode").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",

        contentType: "application/json; charset=utf-8",
        data: {
            Status: JSON.stringify(Status), Compcode: JSON.stringify(CompCode), Type: JSON.stringify(Type), Vendor: JSON.stringify(Vendor)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLVendor').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLVendor').append($("<option></option>").attr("value", this.PID).text(this.Vendor));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGSTChallanHead() {

    $('#DDLGSTChallanHead').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGST_ChallanType",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLGSTChallanHead').append($("<option></option>").attr("value", this.Id).text(this.Challan_Type));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGrid() {
    var SelChallanCompcode = $("#HCompcode").val();
    var SelChallanNo = '';
    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var lblRowId = $("#grnID").val();

    $('#GrdIssueChallan').jqGrid('GridUnload')
    $("#GrdIssueChallan").jqGrid({

        url: URL + "/GetIssueData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challanno: SelChallanNo, ChallanCompcode: SelChallanCompcode, GRnID: lblRowId, Type: AllSelTypeIds },

        colNames: ['GRN No', 'Style', 'Fabric', 'Print', 'Color', 'Quality', 'Process', 'Quantity', 'TotalQty', 'Remark'
                   , '', '', '', '', '', '', '', 'GST', '', '', '', ''
        ],
        colModel: [
                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colourname', index: 'Colourname', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 60 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: 60 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 60 },
                    { name: 'ItemWiseRemarks', index: 'ItemWiseRemarks', align: 'right', width: 60, formatter: TxtItemwiseRemark },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'FabricId', index: 'FabricId', hidden: true },
                    { name: 'PrintId', index: 'PrintId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'QualityId', index: 'QualityId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },

                    { name: 'GSTDet', index: 'GSTDet', align: 'center', width: 25, formatter: AGSTDet },
                    { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },

        ],
        pager: '#GrdIssueChallanpaging',
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 500,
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
function AGSTDet(cellvalue, options, rowObject) {

    if (rowObject.GSTPer == '0')
        return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">GST</a>';
    else
        return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">' + rowObject.GSTPer + '</a>';

}
function TxtItemwiseRemark(cellvalue, options, rowObject) {
    return '<input type="text" id="txtRemark-' + options.rowId + '" style="width:80px;font-family:callibery;text-transform: uppercase;"/>';
}
function BindCommonControl(Filter, DropDownName) {


    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var Fabric = $("#DDLFabric").find("Option:selected").val();

    var Print = $("#DDLPrint").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();
    var Quality = $("#DDLQuality").find("Option:selected").val();
    var Process = $("#DDLProcess").find("Option:selected").val();
    var AllSelGRNNos = $("#HSelAllGRNs").val();
    var AllStyles = $("#HSelAllStyles").val();
    var JCompCode = $("#HCompcode").val();
    $('#' + DropDownName).find('option').remove();
    var YarnType = $("#HYarnType").val();
    //if (Filter == 1)
    //    Fabric = 0;

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonControlDropDown",

        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(JCompCode),
            FilterType: JSON.stringify(Filter), Type: JSON.stringify(AllSelTypeIds), Fabric: JSON.stringify(Fabric), Print: JSON.stringify(Print), Colour: JSON.stringify(Colour)
            , Quality: JSON.stringify(Quality), Process: JSON.stringify(Process), GRNNo: JSON.stringify(AllSelGRNNos), Style: JSON.stringify(AllStyles), YarnType: JSON.stringify(YarnType)

        },
        dataType: "json",
        async: false,
        success: function (response) {
            // $('#' + DropDownName).append($("<option selected='true'></option>").attr("value", "").text("-Select-"));
            $.each(response.d, function () {
                $('#' + DropDownName).append($("<option></option>").attr("value", this.DataId).text(this.Datavalue));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGRNNO(Filter) {

    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var Fabric = $("#DDLFabric").find("Option:selected").val();

    var Print = $("#DDLPrint").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();
    var Quality = $("#DDLQuality").find("Option:selected").val();
    var Process = $("#DDLProcess").find("Option:selected").val();
    var AllSelGRNNos = $("#HSelAllGRNs").val();
    var AllStyles = $("#HSelAllStyles").val();
    var JCompCode = $("#HCompcode").val();

    $('#DDLGRNno').find('label').remove();
    $('#DDLGRNno').find('#RBRNNO').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindCommonControlDropDown",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(JCompCode),
            FilterType: JSON.stringify(Filter), Type: JSON.stringify(AllSelTypeIds), Fabric: JSON.stringify(Fabric), Print: JSON.stringify(Print)
            , Colour: JSON.stringify(Colour), Quality: JSON.stringify(Quality), Process: JSON.stringify(Process), GRNNo: JSON.stringify(AllSelGRNNos)
            , Style: JSON.stringify(AllStyles)
        },
        dataType: "json",
        success: function (response) {
            $('#DDLGRNno').append($("<label><input type='checkbox' id='ChkGRNNoAll' class='CGRNNo1' name='GRNNO' value=0 onchange='CheckedGRNAll()' />&nbsp;&nbsp;-Select All-</label><br id='RBRNNO'</br>"));
            $.each(response.d, function () {
                $('#DDLGRNno').append($("<label><input type='checkbox' id='ChkGRNNo' class='CGRNNo' name='GRNNO' value=" + this.DataId + " onchange='ChangeGRNItem()' />&nbsp;&nbsp;" + this.Datavalue + "</label><br id='RBRNNO'</br>"));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle(Filter) {
    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var Fabric = $("#DDLFabric").find("Option:selected").val();

    var Print = $("#DDLPrint").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();
    var Quality = $("#DDLQuality").find("Option:selected").val();
    var Process = $("#DDLProcess").find("Option:selected").val();
    var AllSelGRNNos = $("#HSelAllGRNs").val();
    var AllStyles = $("#HSelAllStyles").val();
    var JCompCode = $("#HCompcode").val();

    $('#DDLStyle').find('label').remove();
    $('#DDLStyle').find('#RBStyle').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindCommonControlDropDown",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(JCompCode),
            FilterType: JSON.stringify(Filter), Type: JSON.stringify(AllSelTypeIds), Fabric: JSON.stringify(Fabric), Print: JSON.stringify(Print), Colour: JSON.stringify(Colour), Quality: JSON.stringify(Quality), Process: JSON.stringify(Process), GRNNo: JSON.stringify(AllSelGRNNos), Style: JSON.stringify(AllStyles)
        },
        dataType: "json",
        success: function (response) {
            $('#DDLStyle').append($("<label><input type='checkbox' id='ChkStyleAll' class='cStyle1' name='Style' value=0 onchange='CheckedStyleAll()' />&nbsp;&nbsp;-Select All-</label><br id='RBStyle'</br>"));

            $.each(response.d, function () {
                $('#DDLStyle').append($("<label><input type='checkbox' id='ChkStyle' class='cStyle' name='Style' value=" + this.DataId + " onchange='ChangeStyleItem()' />&nbsp;&nbsp;" + this.Datavalue + "</label><br id='RBStyle'</br>"));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBalGrid(Filter) {

    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var Fabric = $("#DDLFabric").find("Option:selected").val();
    var Print = $("#DDLPrint").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();
    var Quality = $("#DDLQuality").find("Option:selected").val();
    var Process = $("#DDLProcess").find("Option:selected").val();
    var ScanedChallan = $("#TxtScanedChallan").val();
    var AllSelGRNNos = "";
    if (ScanedChallan == "") {
        AllSelGRNNos = $("#HSelAllGRNs").val();
    } else {
        AllSelGRNNos = $("#ScanChallno").val();
    }
    var AllStyles = $("#HSelAllStyles").val();
    var JCompCode = $("#HCompcode").val();
    var EditID = $("#EditID").val();

    var JFDate = "";
    var JTDate = "";
    var JMID = $("#MScanChallno").val();
    var YarnType = $("#HYarnType").val();

    $('#GrdBalItem').jqGrid('GridUnload')
    $("#GrdBalItem").jqGrid({
        url: URL + "/GetBalanceData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            FilterType: Filter, Type: AllSelTypeIds, Fabric: Fabric, Print: Print, Colour: Colour, Quality: Quality, Process: Process,
            GRNNo: AllSelGRNNos, Style: AllStyles, ComCode: JCompCode, EdtiType: EditID, Challanno: AllSelGRNNos, FDate: JFDate
            , TDate: JTDate, txtChallano: 0, MID: JMID, YarnType: YarnType
        },
        colNames: ['<label id="lblChallanNO">GRN No  </label>', 'Style No', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Bal. Qty'
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [

                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 140 },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 80 },
                    { name: 'Colourname', index: 'Colourname', align: 'left', width: 80 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 100 },
                    { name: 'Process', index: 'Process', align: 'left', width: 40 },
                    { name: 'BalanceQty', index: 'BalanceQty', align: 'right', width: 40 },
                    { name: 'IssueQty', index: 'IssueQty', align: 'right', width: 45, formatter: TxtIssueQty },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 45, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'FabricId', index: 'FabricId', hidden: true },
                    { name: 'PrintId', index: 'PrintId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'QualityId', index: 'QualityId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'UOM', index: 'UOM', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'width', index: 'width', hidden: true },
                    { name: 'l_size', index: 'l_size', hidden: true },
                    { name: 'FROMBUYER', index: 'FROMBUYER', hidden: true },
                    { name: 'FROMSTYLE', index: 'FROMSTYLE', hidden: true },
                    { name: 'FromKeyNo', index: 'FromKeyNo', hidden: true },
                    { name: 'Rack', index: 'Rack', hidden: true },
                    { name: 'BinNo', index: 'BinNo', hidden: true },
                    { name: 'ROW_ID', index: 'ROW_ID', hidden: true },
                    { name: 'HiddenAllRackBin', index: 'HiddenAllRackBin', hidden: true },
                    { name: 'HChek', index: 'HChek', hidden: true },
                    { name: 'MaterialGroup', index: 'MaterialGroup', hidden: true },
                    { name: 'SortField', index: 'SortField', hidden: true },
                    { name: 'UniqueData', index: 'UniqueData', hidden: true },

        ],
        pager: '#GrdBalItempaging',
        height: 280,
        width: 820,
        rowNum: 2000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortname: 'Grn_no',
        sortorder: "desc",
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

        },
        gridComplete: function () {


            var gridScroll = $('div.ui-jqgrid-bdiv');
            gridScroll.scrollTop(gridScroll[0].scrollHeight - gridScroll.height());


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
function TxtIssueQty(cellvalue, options, rowObject) {

    var UniqueData = $("#HallAddedUnqData").val().toString();
    var StrReturn = '<input type="text" id="TxtIssueQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakup(' + options.rowId + ');" value="0"> </input> ';
    if (UniqueData != '') {
        if (UniqueData.indexOf(rowObject.UniqueData) > -1)
            StrReturn = '<input type="text" id="TxtIssueQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakup(' + options.rowId + ');" value="0" disabled=disabled> </input> ';
    }

    return StrReturn;

    //if (UniqueData.contains(rowObject.UniqueData))
    //    return '<input type="text" id="TxtIssueQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakup(' + options.rowId + ');" value="0" disabled=disabled> </input> ';
    //else
    //    return 
}
function SlideUpDown() {
    $("#DDLMType").click(function () {
        $('#DDL_Type').slideDown('fast');
    });
    $("#txtType").click(function () {
        $('#DDL_Type').slideDown('fast');
    });

    $("#DDLType").mouseleave(function () {
        $('#DDL_Type').slideUp('fast');
    });

    $("#DDLMGRN_no").click(function () {
        $('#DDLGRN_no').slideDown('fast');
    });
    $("#txtGRNNo").click(function () {
        $('#DDLGRN_no').slideDown('fast');
    });

    $("#DDLGRNno").mouseleave(function () {
        $('#DDLGRN_no').slideUp('fast');
    });

    $("#DDLMStyle").click(function () {
        $('#DDL_Style').slideDown('fast');
    });
    $("#txtStyle").click(function () {
        $('#DDL_Style').slideDown('fast');
    });

    $("#DDLStyle").mouseleave(function () {
        $('#DDL_Style').slideUp('fast');
    });
}
function ControlEvens() {

    $('#DDLVendor').change(function () {

        $('#DDLVendor').prop('title', $(this).find("Option:selected").text().trim());
    });
    $("#BtnAdd").click(function () {
        setTimeout(function () { $("#TxtScanedChallan").focus() }, 500);
        var party = $("#DDLVendor").find("option:selected").val();
        if (party == "0") {
            alert("Please Select Party")
            return;
        }

        var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
        var Arrindex = 0;
        var UniqueData = "";
        for (var j = 0; j <= idDetails.length; j++) {
            var CurrRow = j + 1;
            UniqueData += "," + $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueData');
        }

        $("#HallAddedUnqData").val(UniqueData);

        BindBalGrid(0);

        $("#DVAddGRNItemPopUp").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            height: 500,
            width: 875,
            id: 'DialogAddItemPopup',
            title: "Add Items"

        });


    });
    $("#DDLFabric").change(function () {
        BindCommonControl(2, "DDLPrint");
        BindCommonControl(3, "DDLColour");
        BindCommonControl(4, "DDLQuality");
        BindCommonControl(5, "DDLProcess");
        BindGRNNO(6);
        BindStyle(7);
        BindBalGrid(0);
    });
    ///Sushant
    $("#DDLPrint").change(function () {
        BindCommonControl(3, "DDLColour");
        BindCommonControl(4, "DDLQuality");
        BindCommonControl(5, "DDLProcess");
        BindGRNNO(6);
        BindStyle(7);
        BindBalGrid(0);
    });
    $("#DDLColour").change(function () {
        BindCommonControl(4, "DDLQuality");
        BindCommonControl(5, "DDLProcess");
        BindGRNNO(6);
        BindStyle(7);
        BindBalGrid(0);
    });
    $("#DDLQuality").change(function () {
        BindCommonControl(5, "DDLProcess");
        BindGRNNO(6);
        BindStyle(7);
        BindBalGrid(0);
    });
    $("#DDLProcess").change(function () {
        BindGRNNO(6);
        BindStyle(7);
        BindBalGrid(0);
    });

}
function CheckedTypeAll() {
    $(".cType").prop('checked', $("#TypeSelAll").prop('checked'));

    var text = "";
    var Values = "";
    $('.cType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllTypeIds").val(Values);
    $("#txtType").val(text);
    $('#txtType').prop('title', text);
    $('#DDLMType').prop('title', text);

    BindBalGrid(0);
}
function ChangeTypeItem() {

    var Checkedref = $(".cType:checked").length;
    var AllRefNo = $(".cType").length;

    if (Checkedref == AllRefNo) {
        $("#TypeSelAll").prop("checked", true);
    }
    else {
        $("#TypeSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';

    });
    var NewValue = Values.substring(0, Values.length - 1);;

    $("#HSelAllTypeIds").val(NewValue);
    $("#txtType").val(text);
    $('#txtType').prop('title', text);
    $('#DDLMType').prop('title', text);
    BindCommonControl(1, "DDLFabric");
    BindBalGrid(0);

    BindGRNNO(6);
    BindStyle(7);
}
function CheckedGRNAll() {
    $(".CGRNNo").prop('checked', $("#ChkGRNNoAll").prop('checked'));

    var text = "";
    var Values = "";
    $('.CGRNNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllGRNs").val(Values);
    $("#txtGRNNo").val(text);
    $('#txtGRNNo').prop('title', text);
    $('#DDLMGRN_no').prop('title', text);
    BindCommonControl(1, "DDLFabric");
    BindBalGrid(0);
}
function ChangeGRNItem() {

    var Checkedref = $(".CGRNNo:checked").length;
    var AllRefNo = $(".CGRNNo").length;

    if (Checkedref == AllRefNo) {
        $("#ChkGRNNoAll").prop("checked", true);
    }
    else {
        $("#ChkGRNNoAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.CGRNNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';

    });
    var NewValue = Values.substring(0, Values.length - 1);;

    $("#HSelAllGRNs").val(NewValue);
    $("#txtGRNNo").val(text);
    $('#txtGRNNo').prop('title', text);
    $('#DDLMGRN_no').prop('title', text);

    BindBalGrid(0);
}
function CheckedStyleAll() {
    $(".cStyle").prop('checked', $("#ChkStyleAll").prop('checked'));

    var text = "";
    var Values = "";
    $('.cStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#HSelAllStyles").val(Values);
    $("#txtStyle").val(text);
    $('#txtStyle').prop('title', text);
    $('#DDLMStyle').prop('title', text);

    BindBalGrid(0);
}
function ChangeStyleItem() {

    var Checkedref = $(".cStyle:checked").length;
    var AllRefNo = $(".cStyle").length;

    if (Checkedref == AllRefNo) {
        $("#ChkStyleAll").prop("checked", true);
    }
    else {
        $("#ChkStyleAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';

    });
    var NewValue = Values.substring(0, Values.length - 1);;

    $("#HSelAllStyles").val(NewValue);
    $("#txtStyle").val(text);
    $('#txtStyle').prop('title', text);
    $('#DDLMStyle').prop('title', text);

    BindBalGrid(0);
}
function OpenrackBinBreakup(GridRow_Id) {


    $('#TblRackBin').find("tr:gt(0)").remove();
    $("#DialogRackBin").data("CurrRowId", GridRow_Id)
    var CurrQty = $("#TxtIssueQty-" + GridRow_Id).val();
    var BalQty = $("#GrdBalItem").jqGrid('getCell', GridRow_Id, 'BalanceQty');
    var GRN_ID = $("#GrdBalItem").jqGrid('getCell', GridRow_Id, 'ROW_ID');

    if (parseFloat(CurrQty) > parseFloat(BalQty)) {
        alert("Balance Qty is :" + BalQty)
        $("#TxtIssueQty-" + GridRow_Id).val(0);

        return;
    }
    if (CurrQty == "0" || CurrQty == "")
        return;
    $("#BalQty").text(BalQty);
    $("#TotalQty").text(CurrQty);
    // var CurrExtraQty = (parseFloat(CurrQty) + (parseFloat(CurrQty) * 10) / 100);
    var CurrExtraQty = (parseFloat(0));

    $("#GRNID").val(GridRow_Id);
    var RecQty = 0;
    var RackNo = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var GRNID = 0;
    var GGGG = 0;
    var Status = "";
    var CurrRow = GridRow_Id;
    var ActualQty = 0;
    var RowWiseReackBin = $("#GrdBalItem").jqGrid('getCell', CurrRow, 'HAllRackBin');
    var ReckBin = RowWiseReackBin.split('@');

    if (ReckBin.length == 1)
        AppendRowOnRackBin(1, '', '', '', '', '');

    var TotBaleQty = 0;
    var AllBalQty = [];

    for (var j = 1; j < ReckBin.length; j++) {
        var AllFields = ReckBin[j - 1].split('~');
        RecQty = AllFields[5];
        if (parseFloat(RecQty) >= parseFloat(CurrExtraQty))
            AllBalQty[j] = RecQty;
    }

    AllBalQty.sort(function (a, b) { return a - b });
    var ActualQty = CurrExtraQty;

    if (parseFloat(AllBalQty[1]) < parseFloat(CurrExtraQty))
        ActualQty = AllBalQty[1];

    var HChek = $("#GrdBalItem").jqGrid('getCell', GridRow_Id, 'HChek');

    if (HChek == "") {
        for (var j = 1; j < ReckBin.length; j++) {

            var AllFields = ReckBin[j - 1].split('~');
            RackNo = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            Status = AllFields[3];
            RecQty = AllFields[4];
            GRNID = AllFields[5];
            GGGG = AllFields[6];

            TotBaleQty += parseFloat(RecQty);
            AppendRowOnRackBin(j, RackNo, BinNo, BaleNo, Status, RecQty, ActualQty, GRNID);
        }
    } else {
        // HAllRackBin HiddenAllRackBin
        var HiddenAllRackBin = $("#GrdBalItem").jqGrid('getCell', GridRow_Id, 'HiddenAllRackBin');
        var ReckBin = HiddenAllRackBin.split('@');
        for (var I = 1; I < ReckBin.length; I++) {
            var AllFields = ReckBin[I - 1].split('~');
            RackNo = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            Status = AllFields[3];
            ActualQty = AllFields[4];
            GRNID = AllFields[5];
            RecQty = AllFields[6];
            AppendRowOnRackBin(I, RackNo, BinNo, BaleNo, Status, RecQty, ActualQty, GRNID);
        }
    }
    $('#DialogRackBin').dialog('open');



}
function AppendRowOnRackBin(Row_Id, Rack, Bin, BaleNo, Status, Qty, ActualQty, GRNID) {
    var mActualQty = 0;
    if (ActualQty == 0) {
        mActualQty == "0"
    } else {
        mActualQty = ActualQty;
    }

    var recRow = '<tr id="rowCount' + Row_Id + '">';
    recRow += '<td style="width: 11%">';
    recRow += '<label  id="LblRack' + Row_Id + '" name="LblRack" class="PopLabel">' + Rack + '</Label>';
    recRow += '</td>';
    recRow += '<td style="width: 11%">';
    recRow += '<Label  id="LblBin' + Row_Id + '" name="LblBin"   class="PopLabel">' + Bin + '</Label>';
    recRow += '</td>';
    recRow += '<td style="width: 11%">';
    recRow += '<Label id="LblBaleNo' + Row_Id + '" name="LblBaleNo"  class="PopLabel">' + BaleNo + '</Label>';
    recRow += '</td>';
    recRow += '<td style="width: 11%">';
    recRow += '<Label  id="LblStatus' + Row_Id + '" name="LblStatus" class="PopLabel">' + Status + '</Label>';
    recRow += '</td>';
    recRow += '<td style="text-align:right;width: 11%">';
    recRow += '<label id="LblRecvdQty' + Row_Id + '" class="PopLabel" style="text-align:right">' + Qty + '</label>'
    recRow += '</td>';
    recRow += '<td style="text-align:right;width: 11%"><input id="HGID' + Row_Id + '" type="hidden" value="' + GRNID + '"/>';
    recRow += '<input type="text" id="txtIssueQty' + Row_Id + '" style="width:50px;text-align:right" onblur="Rackbin(' + Row_Id + ');" onkeypress="return restrictInput(this, event, integerOnly);" value="' + mActualQty + '" ></input>';
    recRow += '</td>';
    recRow += '</tr>';
    jQuery('#TblRackBin').append(recRow);

}
function BindMainGrid() {

    $('#GrdIssueChallan').jqGrid('GridUnload');
    jQuery("#GrdIssueChallan").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['<label  id="PopupChp">GRN No</label>', 'Style', 'Fabric', 'Print', 'Color', 'Quality', 'Process', 'TotalQty', 'Rate <br/><input type="checkbox" onclick="CopyRate(event,this);"> ', 'Remark'
                  , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',
                  'GST<br/><input type="checkbox" onclick="CopyGST(event,this)" />', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colourname', index: 'Colourname', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 100 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 60 },

                    { name: 'Rate', index: 'Rate', align: 'right', width: 60, formatter: txtissuerate },
                    { name: 'Remark', index: 'Remark', align: 'Left', width: 60, formatter: txtissueRemark },

                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'FabricId', index: 'FabricId', hidden: true },
                    { name: 'PrintId', index: 'PrintId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'QualityId', index: 'QualityId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'HAllRackBin', index: 'HAllRackBin', hidden: true },
                    { name: 'UOM', index: 'UOM', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'width', index: 'width', hidden: true },
                    { name: 'l_size', index: 'l_size', hidden: true },
                    { name: 'FROMBUYER', index: 'FROMBUYER', hidden: true },
                    { name: 'FROMSTYLE', index: 'FROMSTYLE', hidden: true },
                    { name: 'FromKeyNo', index: 'FromKeyNo', hidden: true },
                    { name: 'CommbineRACKBIN', index: 'CommbineRACKBIN', hidden: true },
                    { name: 'UniqueData', index: 'UniqueData', hidden: true },
                    { name: 'BalanceQty', index: 'BalanceQty', hidden: true },
                    { name: 'GSTDet', index: 'GSTDet', align: 'center', width: 25, formatter: AGSTDet },
                    { name: 'Delete', index: 'Delete', align: 'right', width: 45, formatter: LnkDelete },
                    { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },
                    { name: 'TCS_Per', index: 'TCS_Per', align: 'Left', width: 1, hidden: true },
                    { name: 'TCS_Value', index: 'TCS_Value', align: 'Left', width: 1, hidden: true },


        ],
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 500,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            //  var TCS_Per = $('#GrdIssueChallan').jqGrid("getCell", 1, 'TCS_Per');

            // $("#TxtTCSPer").val(TCS_Per);

            //  ReplicateTCS(0);
        },
    });
}
function CopyRate(e, ctrl) {
    e = e || event;

    var CtrlRate;

    if ($("#btn_Save").is(":visible") == true)
        CtrlRate = "txtissueRate-";
    else
        CtrlRate = "TxtRateEdit-";



    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var FRate = $('#' + CtrlRate + '1').val();


    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        $('#' + CtrlRate + CurrRow).val(FRate);
    }
}
function CopyGST(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    var FGSTPer = $('#GrdIssueChallan').jqGrid('getCell', 1, 'GSTPer');
    var FTotalValue = $('#GrdIssueChallan').jqGrid('getCell', 1, 'TotalValue');
    var FHSNCode = $('#GrdIssueChallan').jqGrid('getCell', 1, 'HSNCode');
    var FSACCode = $('#GrdIssueChallan').jqGrid('getCell', 1, 'SACCode');

    var FCurrGSTPer = $("#AGSTdet1").text();


    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'GSTPer', FGSTPer);
        $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'TotalValue', FTotalValue);
        $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'HSNCode', FHSNCode);
        $('#GrdIssueChallan').jqGrid('setCell', CurrRow, 'SACCode', FSACCode);
        $("#AGSTdet" + CurrRow).text(FCurrGSTPer);

    }

}
function txtissuerate(cellvalue, options, rowObject) {
    return '<input type="text" id="txtissueRate-' + options.rowId + '" style="width:50px;text-align:right;font-family:callibery;text-transform: uppercase;" onkeyup="RateChange(' + options.rowId + ');" />';
}
function txtissueRemark(cellvalue, options, rowObject) {
    return '<input type="text" id="txtissueRemark-' + options.rowId + '" style="width:80px;font-family:callibery;text-transform: uppercase;"/>';
}
function GetValueSet() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdBalItem").getDataIDs();
    var MainGridIds = jQuery("#GrdIssueChallan").getDataIDs();


    var Arrindex = 0;
    var IDD = 0;
    var Rack = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var tatus = 0;
    var RecQty = 0;
    var GRNID = 0;
    var RecQty = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var CheckAlreadyExists = 0;
        var CurrUniqid = $('#GrdBalItem').jqGrid('getCell', CurrRow, 'UniqueData');

        for (var k = 0; k < MainGridIds.length; k++) {
            var AlreadyAddedUniqid = $('#GrdIssueChallan').jqGrid('getCell', MainGridIds[k], 'UniqueData');
            if (CurrUniqid == AlreadyAddedUniqid) {
                CheckAlreadyExists = 1;
                break;
            }
        }

        if (CheckAlreadyExists == 1)
            continue;

        var checkQty = $("#TxtIssueQty-" + CurrRow + "").val()
        if (checkQty != "0" && checkQty != "") {

            GridJdata[Arrindex] = {
                FabricId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FabricId')
                    , PrintId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'PrintId')
                    , ColourId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'ColourId')
                    , QualityId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'QualityId')
                    , StyleId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'StyleId')
                    , BuyerId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BuyerId')
                    , HAllRackBin: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'HAllRackBin')
                    , BalanceQty: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BalanceQty')
                    , TotalQty: $("#TxtIssueQty-" + CurrRow + "").val()
                    , Process: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Process')
                    , Grn_no: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Grn_no')
                    , GRN_ID: GRNID
                    , STYLENO: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'STYLENO')
                    , Fabric: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Fabric')
                    , Print: ($('#GrdBalItem').jqGrid('getCell', CurrRow, 'PrintName') == "" ? "" : $('#GrdBalItem').jqGrid('getCell', CurrRow, 'PrintName'))
                    , Colourname: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Colourname')
                    , QUALITY: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'QUALITY')
                    , UOM: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'UOM')
                    , Import: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Import')
                    , Key_Number: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Key_Number')
                    , width: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'width')
                    , l_size: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'l_size')
                    , FROMBUYER: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FROMBUYER')
                    , FROMSTYLE: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FROMSTYLE')
                    , FromKeyNo: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FromKeyNo')
                    , CommbineRACKBIN: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'HiddenAllRackBin')
                    , UniqueData: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'UniqueData')
                    , GSTPer: 0
                    , TotalValue: 0
                    , HSNCode: ''
                    , SACCode: ''

            }
            Arrindex += 1;

        }
    }
    return GridJdata;
}
function SaveIssueChallane(ADDEDIT) {

    var YarnType = $("#HYarnType").val();
    var GridJdata = GetGridValue(ADDEDIT);
    var JCompCode = $("#HCompcode").val();
    var TCSPer = $("#TxtTCSPer").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SavedIssueChallane",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",CompCode:" + JSON.stringify(JCompCode)
                   + ",ADDEDIT:" + JSON.stringify(ADDEDIT) + ",YarnType:" + JSON.stringify(YarnType) + ",TCSPer:" + JSON.stringify(TCSPer) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != "") {
                //   alert("Record saved Sucessfully !");
                $("#LblChallanNo").text(response.d);
                //var url = "/Reports/IssueChallan.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&Compcode=" + $("#HCompcode").val() + "";
                var url = "/Reports/PrintReport.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&Compcode=" + $("#HCompcode").val() + "&Portrait=0&ReportName=FabricIssue&Option=1";
                window.open(url, 'popup_windkowissueippedDetaiChallan'
                        , 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
            }
            else {
                alert("Some Error occur !");
            }
        }
    });
}
function RateUpdate(ADDEDIT) {

    var GridJdata = GetGridValue(ADDEDIT);
    var JCompCode = $("#HCompcode").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SavedIssueChallane",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",CompCode:" + JSON.stringify(JCompCode) + ",ADDEDIT:" + JSON.stringify(ADDEDIT) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                //   alert("Record saved Sucessfully !");

                var url = "/Reports/IssueChallan.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=F&Compcode=" + $("#HCompcode").val() + "";
                window.open(url, 'popup_windkowissueippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

            }
            else {
                alert("Some Error occur !");
            }
        }

    });
}
function GetGridValue(ADDEDIT) {

    var Rack = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var tatus = 0;
    var txtIssueQty = 0;
    var GRNID = 0;
    var OldGRNID = 0;
    var RecQty = 0;
    var upDate = $("#upDate").val();
    var HiddenAllRackBin = "";
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

    if (ADDEDIT.toString().toLowerCase() == "ADD") {
        GenerateGRNNo();
    }

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];


        if (upDate == 1) {
            HiddenAllRackBin = $("#GrdIssueChallan").jqGrid('getCell', CurrRow, 'HAllRackBin');
        } else {
            HiddenAllRackBin = $("#GrdIssueChallan").jqGrid('getCell', CurrRow, 'HAllRackBin');
        }


        var ReckBin = HiddenAllRackBin.split('@');
        for (var I = 1; I < ReckBin.length; I++) {

            var AllFields = ReckBin[I - 1].split('~');

            Rack = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            tatus = AllFields[3];
            txtIssueQty = AllFields[4];
            GRNID = AllFields[5];
            RecQty = AllFields[6];
            OldGRNID = AllFields[7];

            var Rate = 0;
            var Remark = "";

            if (upDate == 0) {
                Rate = $("#txtissueRate-" + (j + 1)).val();
                Remark = $("#txtissueRemark-" + (j + 1)).val();
            }
            else {
                Rate = $("#TxtRateEdit-" + (j + 1)).val();
            }

            if (txtIssueQty != "0") {

                GridJdata[Arrindex] = {
                    "ChallanNo": $("#LblChallanNo").text()
                    , "ChallanDate": $("#TxtChallanDate").val()
                    , "Fabric": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabricId')
                    , "Print": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintId')
                    , "Colour": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColourId')
                    , "Quality": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityId')
                    , "Process": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process')
                    , "BalQty": RecQty
                    , "TotalQty": txtIssueQty
                    , "Import": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Import')
                    , "UOM": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM')
                    , "Vendor": $("#DDLVendor").find("option:selected").val()
                    , "Buyer": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BuyerId')
                    , "Style": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId')
                    , "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number')
                    , "LoginName": $("#HLoginName").val()
                    , "CompName": $("#HCompname").val()
                    , "CompCode": $("#HCompcode").val()
                    , "Factory": $("#HComPID").val()
                    , "CompID": $("#HComPID").val()
                    , "Edp_number": ''
                    , "Status": $("#DDLStatus").find("option:selected").text()
                    , "Grn_ID": GRNID
                    , "width": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'width')
                    , "l_size": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'l_size')
                    , "FROMBUYER": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FROMBUYER')
                    , "FROMSTYLE": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FROMSTYLE')
                    , "FromKeyNo": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FromKeyNo')
                    , "Rack": Rack
                    , "BinNo": BinNo
                    , "Bale_no": BaleNo
                    , "Iss_type": tatus
                    , "OldGRNID": OldGRNID

                    , "GST_HEADNAME": $("#DDLGSTChallanHead").find("option:selected").val()
                    , "GSTChallanValue": $("#txtGSTChallanValue").val()
                    , "Rate": Rate
                    , "Remark": Remark

                    , "GSTPer": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer')
                    , "TotalValue": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalValue')
                    , "HSNCode": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode')
                    , "SACCode": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode')
                    , "TCS_Value": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TCS_Value')

                }
                Arrindex += 1;
            }
        }
    }
    return GridJdata;
}
function Rackbin(id) {
    var LessValue = 0;
    var RecQty = $("#txtIssueQty" + id).val();
    var ConRecQty = $("#LblRecvdQty" + id).text();
    var TotalQty = $("#TotalQty").text();
    var TRecQty = parseFloat(RecQty).toFixed(2);
    var TConRecQty = parseFloat(ConRecQty).toFixed(2);

    if (TRecQty - TConRecQty > 0) {
        alert("Can't enter more than Bal.Qty:-" + ConRecQty)
        $("#txtIssueQty" + id).val(0);
        return;
    }


    var GRN_ID = $("#GRNID").val();
    var idDetails = jQuery("#GrdBalItem").getDataIDs();
    var rowCount = $('#TblRackBin tr').length;
    var AllRackBin = "";
    for (var j = 2; j <= rowCount; j++) {
        var CurrRow = j - 1;
        var txtIssueQty = $("#txtIssueQty" + CurrRow).val();
        if (txtIssueQty != "") {
            var Rack = $("#LblRack" + CurrRow).text();
            var Binno = $("#LblBin" + CurrRow).text();
            var BaleNo = $("#LblBaleNo" + CurrRow).text();
            var Grn_status = $("#LblStatus" + CurrRow).text();
            var Recvd_qty = $("#LblRecvdQty" + CurrRow).text();
            var txtIssueQty = $("#txtIssueQty" + CurrRow).val();
            var HGID = $("#HGID" + CurrRow).val();
            AllRackBin += Rack + '~' + Binno + '~' + BaleNo + '~' + Grn_status + '~' + txtIssueQty + '~' + HGID + '~' + Recvd_qty + '@';
        }
    }

    for (var I = 0; I < idDetails.length; I++) {
        var CurrRow = I + 1;
        var GRnID1 = $('#GrdBalItem').jqGrid('getCell', CurrRow, 'ROW_ID')
        if (GRN_ID == GRnID1) {
            $("#GrdBalItem").jqGrid('setCell', CurrRow, 'HiddenAllRackBin', AllRackBin);
            //  $("#GrdBalItem").jqGrid('setCell', CurrRow, 'HChek', 1);
            $("#GrdIssueChallan").jqGrid('setCell', CurrRow, 'HChek', 1);
        }
    }
    CalBreackRackBinc(id);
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
function CalBreackRackBinc(id) {
    var rowCount = $('#TblRackBin tr').length;
    var TotRec = 0;
    var MinusValue = 0;
    var TotalQty = $("#TotalQty").text();
    for (var j = 2; j <= rowCount; j++) {
        var CurrRow = j - 1;
        var txtIssueQty = $("#txtIssueQty" + CurrRow).val();
        TotRec += parseFloat(txtIssueQty);

    }

    var TTotalQty = parseFloat(TotalQty).toFixed(2);
    var TRecQty = parseFloat(TotRec).toFixed(2)

    if (TTotalQty - TRecQty < 0) {
        alert("Can't enter more than Bal.Qty:-" + TotalQty)
        $("#txtIssueQty" + id).val(0);
        return;
    }
    debugger;
    MinusValue = parseFloat(TotalQty).toFixed(2) - parseFloat(TotRec).toFixed(2);
    $("#LblRemBalQty").text(MinusValue);

}
//Edit
function BindBalGridEdit(Filter) {
    var AllSelTypeIds = 0;
    var Fabric = 0;
    var Print = 0;
    var Colour = 0;
    var Quality = 0;
    var Process = 0;
    var AllSelGRNNos = "";
    AllSelGRNNos = $("#DDLMGRN_noEdit").find("Option:selected").val();
    var AllStyles = 0;
    var JCompCode = $("#HCompcode").val();
    var EditID = $("#EditID").val();
    var JFDate = $("#txtFDate").val();
    var JTDate = $("#txtTDate").val();
    var JMID = "";
    var YarnType = $("#HYarnType").val();

    $('#GrdBalItemEdit').jqGrid('GridUnload')
    $("#GrdBalItemEdit").jqGrid({
        url: URL + "/GetBalanceData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            FilterType: Filter, Type: AllSelTypeIds, Fabric: Fabric, Print: Print, Colour: Colour, Quality: Quality, Process: Process,
            GRNNo: AllSelGRNNos, Style: AllStyles, ComCode: JCompCode, EdtiType: EditID, Challanno: AllSelGRNNos
            , FDate: JFDate, TDate: JTDate, txtChallano: Filter, MID: JMID, YarnType: YarnType
        },
        colNames: [' ', '<label id="lblChallanNO">Challan No</label>', 'Style No'
            , 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Issue Qty'
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Check_Box', index: 'Check_Box', editable: false, width: 25, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 100 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 80 },
                    { name: 'Colourname', index: 'Colourname', align: 'left', width: 80 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 100 },
                    { name: 'Process', index: 'Process', align: 'left', width: 40 },
                    { name: 'BalanceQty', index: 'BalanceQty', align: 'right', width: 40 },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 45, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'FabricId', index: 'FabricId', hidden: true },
                    { name: 'PrintId', index: 'PrintId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'QualityId', index: 'QualityId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'UOM', index: 'UOM', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'width', index: 'width', hidden: true },
                    { name: 'l_size', index: 'l_size', hidden: true },
                    { name: 'FROMBUYER', index: 'FROMBUYER', hidden: true },
                    { name: 'FROMSTYLE', index: 'FROMSTYLE', hidden: true },
                    { name: 'FromKeyNo', index: 'FromKeyNo', hidden: true },
                    { name: 'Rack', index: 'Rack', hidden: true },
                    { name: 'BinNo', index: 'BinNo', hidden: true },
                    { name: 'ROW_ID', index: 'ROW_ID', hidden: true },
                    { name: 'HiddenAllRackBin', index: 'HiddenAllRackBin', hidden: true },
                    { name: 'HChek', index: 'HChek', hidden: true },
                    { name: 'Grn_Dt', index: 'Grn_Dt', hidden: true },
                    { name: 'VendorID', index: 'VendorID', hidden: true },
                    { name: 'VendorName', index: 'VendorName', hidden: true },

        ],
        pager: '#GrdBalItempagingEdit',
        height: 280,
        width: 820,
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
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="radio" id="ckb' + options.rowId + '" onclick="checkBoxrow(' + options.rowId + ',this)" class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
}
function checkBoxrow(id) {
  //  CheckValueCalclulate(id);

    var check = $("#ckb" + id + "").prop('checked') == true;
    if (check == false) {
        $("#cboxAll").prop('checked', false);
    }
}
function checkBox(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdBalItemEdit").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;
        if (ctrl.checked == true) {
            $('#ckb' + CurrRow).prop('checked', true);
        }
        else {
            $('#ckb' + CurrRow).prop('checked', false);
        }
    }
}
function getallchallno() {
    var AllChallanno = "";
    var idDetails = jQuery("#GrdBalItemEdit").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ckb" + CurrRow + "").prop('checked') == true;
        if (check == true) {
            var Challanno = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'Grn_no')
            //AllChallanno += Challanno + ',';
        }
        $("#HAllChallano").val(Challanno)
    }
}
function BindMainGridEdt() {

    var AllSelTypeIds = 0;
    var Fabric = 0;
    var Print = 0;
    var Colour = 0;
    var Quality = 0;
    var Process = 0;
    var AllSelGRNNos = $("#HAllChallano").val();
    var AllStyles = 0;
    var JCompCode = $("#HCompcode").val();
    var EditID = $("#EditID").val();

    var JFDate = "";
    var JTDate = "";
    var JMID = "";
    var YarnType = $("#HYarnType").val();

    $('#GrdIssueChallan').jqGrid('GridUnload')
    $("#GrdIssueChallan").jqGrid({
        url: URL + "/GetBalanceData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            FilterType: 0, Type: AllSelTypeIds, Fabric: Fabric, Print: Print, Colour: Colour, Quality: Quality, Process: Process,
            GRNNo: AllSelGRNNos, Style: AllStyles, ComCode: JCompCode, EdtiType: EditID, Challanno: AllSelGRNNos, FDate: JFDate
            , TDate: JTDate, txtChallano: 0, MID: JMID, YarnType: YarnType
        },
        colNames: ['<label id="lblChallanNO">Challan No</label>', 'Style No', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Rate <br/><input type="checkbox" onclick="CopyRate(event,this);"> ', 'Issue Qty'
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , 'GST<br/><input type="checkbox" onclick="CopyGST(event,this)" />', '', '', '', '', '', ''],
        colModel: [

                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 140 },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 80 },
                    { name: 'Colourname', index: 'Colourname', align: 'left', width: 80 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 100 },
                    { name: 'Process', index: 'Process', align: 'left', width: 40 },
                    { name: 'rate', index: 'rate', align: 'right', width: 45, formatter: TxtRate },
                    { name: 'BalanceQty', index: 'BalanceQty', align: 'right', width: 40 },
                    { name: 'IssueQty', index: 'IssueQty', align: 'right', width: 45, hidden: true, formatter: TxtIssueQtyEdit },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 45, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'FabricId', index: 'FabricId', hidden: true },
                    { name: 'PrintId', index: 'PrintId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'QualityId', index: 'QualityId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'UOM', index: 'UOM', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'width', index: 'width', hidden: true },
                    { name: 'l_size', index: 'l_size', hidden: true },
                    { name: 'FROMBUYER', index: 'FROMBUYER', hidden: true },
                    { name: 'FROMSTYLE', index: 'FROMSTYLE', hidden: true },
                    { name: 'FromKeyNo', index: 'FromKeyNo', hidden: true },
                    { name: 'Rack', index: 'Rack', hidden: true },
                    { name: 'BinNo', index: 'BinNo', hidden: true },
                    { name: 'ROW_ID', index: 'ROW_ID', hidden: true },
                    { name: 'HiddenAllRackBin', index: 'HiddenAllRackBin', hidden: true },
                    { name: 'HChek', index: 'HChek', hidden: true },
                    { name: 'Grn_Dt', index: 'Grn_Dt', hidden: true },
                    { name: 'VendorID', index: 'VendorID', hidden: true },
                    { name: 'VendorName', index: 'VendorName', hidden: true },
                    { name: 'TotalQty', index: 'TotalQty', jsonmap: 'BalanceQty', hidden: true },
                    { name: 'GSTDet', index: 'GSTDet', align: 'center', width: 25, formatter: AGSTDet },
                    { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },
                    { name: 'TCS_Per', index: 'TCS_Per', align: 'Left', width: 1, hidden: true },
                    { name: 'TCS_Value', index: 'TCS_Value', align: 'Left', width: 1, hidden: true },

        ],
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 500,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var TCS_Per = $('#GrdIssueChallan').jqGrid("getCell", 1, 'TCS_Per');
            $("#TxtTCSPer").val(TCS_Per);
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
function TxtRate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtRateEdit-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" value="' + rowObject.rate + '" onkeyup="RateChange(' + options.rowId + ');"> </input> ';
}
function TxtIssueQtyEdit(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtIssueQtyEdit-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakupEdit(' + options.rowId + ');" value="0"> </input> ';
}
function OpenrackBinBreakupEdit(GridRow_Id) {

    alert('fsfs');
    $('#TblRackBin').find("tr:gt(0)").remove();
    $("#DialogRackBin").data("CurrRowId", GridRow_Id)
    var CurrQty = $("#TxtIssueQtyEdit-" + GridRow_Id).val();
    var BalQty = $("#GrdIssueChallan").jqGrid('getCell', GridRow_Id, 'BalanceQty');
    var GRN_ID = $("#GrdIssueChallan").jqGrid('getCell', GridRow_Id, 'ROW_ID');

    var TCurrQty = parseFloat(CurrQty).toFixed(2);
    var TBalQty = parseFloat(BalQty).toFixed(2);

    if (TCurrQty - TBalQty > 0) {
        alert("Can't enter more than Bal.Qty-" + BalQty)
        $("#TxtIssueQtyEdit-" + GridRow_Id).val(0);

        return;
    }
    if (CurrQty == "0" || CurrQty == "")
        return;
    $("#BalQty").text(BalQty);
    $("#TotalQty").text(CurrQty);
    // var CurrExtraQty = (parseFloat(CurrQty) + (parseFloat(CurrQty) * 10) / 100);
    var CurrExtraQty = (parseFloat(0));

    $("#GRNID").val(GRN_ID);
    var RecQty = 0;
    var RackNo = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var GRNID = 0;
    var OldGRNID = 0;
    var Status = "";
    var CurrRow = GridRow_Id;
    var ActualQty = 0;
    var RowWiseReackBin = $("#GrdIssueChallan").jqGrid('getCell', CurrRow, 'HAllRackBin');
    var ReckBin = RowWiseReackBin.split('@');

    if (ReckBin.length == 1)
        AppendRowOnRackBin(1, '', '', '', '', '');
    var TotBaleQty = 0;
    var AllBalQty = [];

    for (var j = 1; j < ReckBin.length; j++) {
        var AllFields = ReckBin[j - 1].split('~');
        RecQty = AllFields[5];
        if (parseFloat(RecQty) >= parseFloat(CurrExtraQty))
            AllBalQty[j] = RecQty;
    }
    AllBalQty.sort(function (a, b) { return a - b });
    var ActualQty = CurrExtraQty;

    if (parseFloat(AllBalQty[1]) < parseFloat(CurrExtraQty))
        ActualQty = AllBalQty[1];
    var HChek = $("#GrdIssueChallan").jqGrid('getCell', GridRow_Id, 'HChek');
    if (HChek == "") {

        for (var j = 1; j < ReckBin.length; j++) {

            var AllFields = ReckBin[j - 1].split('~');
            RackNo = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            Status = AllFields[3];
            RecQty = AllFields[4];
            GRNID = AllFields[5];
            OldGRNID = AllFields[6];
            TotBaleQty += parseFloat(RecQty);
            AppendRowOnRackBinEdit(j, RackNo, BinNo, BaleNo, Status, RecQty, ActualQty, GRNID, OldGRNID);
        }
    } else {
        // HAllRackBin HiddenAllRackBin
        var HiddenAllRackBin = $("#GrdIssueChallan").jqGrid('getCell', GridRow_Id, 'HiddenAllRackBin');
        var ReckBin = HiddenAllRackBin.split('@');
        for (var I = 1; I < ReckBin.length; I++) {
            var AllFields = ReckBin[I - 1].split('~');
            RackNo = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            Status = AllFields[3];
            ActualQty = AllFields[4];
            GRNID = AllFields[5];
            RecQty = AllFields[6];
            OldGRNID = AllFields[6];
            AppendRowOnRackBinEdit(I, RackNo, BinNo, BaleNo, Status, RecQty, ActualQty, GRNID, OldGRNID);
        }
    }
    $('#DialogRackBin').dialog('open');


}
function AppendRowOnRackBinEdit(Row_Id, Rack, Bin, BaleNo, Status, Qty, ActualQty, GRNID, OldGRNID) {
    var mActualQty = 0;
    if (ActualQty == 0) {
        mActualQty == "0"
    } else {
        mActualQty = ActualQty;
    }

    var recRow = '<tr id="rowCount' + Row_Id + '">';
    recRow += '<td style="width: 11%">';
    recRow += '<label  id="LblRack' + Row_Id + '" name="LblRack" class="PopLabel">' + Rack + '</Label>';
    recRow += '</td>';
    recRow += '<td style="width: 11%">';
    recRow += '<Label  id="LblBin' + Row_Id + '" name="LblBin"   class="PopLabel">' + Bin + '</Label>';
    recRow += '</td>';
    recRow += '<td style="width: 11%">';
    recRow += '<Label id="LblBaleNo' + Row_Id + '" name="LblBaleNo"  class="PopLabel">' + BaleNo + '</Label>';
    recRow += '</td>';
    recRow += '<td style="width: 11%">';
    recRow += '<Label  id="LblStatus' + Row_Id + '" name="LblStatus" class="PopLabel">' + Status + '</Label>';
    recRow += '</td>';
    recRow += '<td style="text-align:right;width: 11%">';
    recRow += '<label id="LblRecvdQty' + Row_Id + '" class="PopLabel" style="text-align:right">' + Qty + '</label>'
    recRow += '</td>';
    recRow += '<td style="text-align:right;width: 11%"><input id="HGID' + Row_Id + '" type="hidden" value="' + GRNID + '"/><input id="OldGRNID' + Row_Id + '" type="hidden" value="' + OldGRNID + '"/>';
    recRow += '<input type="text" id="txtIssueQty' + Row_Id + '" style="width:50px;text-align:right" onblur="Rackbin(' + Row_Id + ');" onkeypress="return restrictInput(this, event, integerOnly);" value="' + mActualQty + '" ></input>';
    recRow += '</td>';
    recRow += '</tr>';
    jQuery('#TblRackBin').append(recRow);

}
function BindEditChallaNO() {

    var JCompCode = $("#HCompcode").val();
    var EditID = $("#EditID").val();

    var JFDate = $("#txtFDate").val();
    var JTDate = $("#txtTDate").val();
    var YarnType = $("#HYarnType").val();


    $('#DDLMGRN_noEdit').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindChallNOEdit",

        contentType: "application/json; charset=utf-8",
        data: {
            EdtiType: JSON.stringify(EditID), compCode: JSON.stringify(JCompCode), FDate: JSON.stringify(JFDate), TDate: JSON.stringify(JTDate), YarnType: JSON.stringify(YarnType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLMGRN_noEdit').append($("<option selected='true'></option>").attr("value", "").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLMGRN_noEdit').append($("<option></option>").attr("value", this.EDataId).text(this.EDatavalue));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function ChallaNoFilter() {
    var Challan = $("#txtGRNNoEdit").val()
    BindBalGridEdit(Challan);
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
function GetValueSetScann() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdBalItem").getDataIDs();
    var Arrindex = 0;
    var IDD = 0;
    var Rack = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var tatus = 0;
    var RecQty = 0;
    var GRNID = 0;
    var RecQty = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var checkQty = $("#TxtIssueQty-" + CurrRow + "").val()

        if (checkQty != "0" && checkQty != "") {

            GridJdata[Arrindex] = {
                FabricId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FabricId')
                    , PrintId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'PrintId')
                    , ColourId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'ColourId')
                    , QualityId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'QualityId')
                    , StyleId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'StyleId')
                    , BuyerId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BuyerId')
                    , HAllRackBin: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'HAllRackBin')
                    , BalanceQty: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BalanceQty')
                    , TotalQty: $("#TxtIssueQty-" + CurrRow + "").val()
                    , Process: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Process')
                    , Grn_no: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Grn_no')
                    , GRN_ID: GRNID
                    , STYLENO: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'STYLENO')
                    , Fabric: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Fabric')
                    , Print: ($('#GrdBalItem').jqGrid('getCell', CurrRow, 'Print') == "" ? "" : $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Print'))
                    , Colourname: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Colourname')
                    , QUALITY: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'QUALITY')
                    , UOM: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'UOM')
                    , Import: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Import')
                    , Key_Number: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Key_Number')
                    , width: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'width')
                    , l_size: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'l_size')
                    , FROMBUYER: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FROMBUYER')
                    , FROMSTYLE: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FROMSTYLE')
                    , FromKeyNo: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FromKeyNo')
                    , CommbineRACKBIN: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'HiddenAllRackBin')
                    , SortField: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BalanceQty')
                    , ROW_ID: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'ROW_ID')
            }
        }
        Arrindex += 1;

    }
    return GridJdata;


}
function GetValueSetScannRebind() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdBalItem").getDataIDs();
    var Arrindex = 0;
    var IDD = 0;
    var Rack = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var tatus = 0;
    var RecQty = 0;
    var GRNID = 0;
    var RecQty = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var checkQty = $("#TxtIssueQty-" + CurrRow + "").val()
        if (checkQty == "0") {
            GridJdata[Arrindex] = {
                FabricId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FabricId')
                    , PrintId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'PrintId')
                    , ColourId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'ColourId')
                    , QualityId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'QualityId')
                    , StyleId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'StyleId')
                    , BuyerId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BuyerId')
                    , HAllRackBin: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'HAllRackBin')
                    , BalanceQty: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BalanceQty')
                    , TotalQty: $("#TxtIssueQty-" + CurrRow + "").val()
                    , Process: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Process')
                    , Grn_no: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Grn_no')
                    , GRN_ID: GRNID
                    , STYLENO: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'STYLENO')
                    , Fabric: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Fabric')
                    , Print: ($('#GrdBalItem').jqGrid('getCell', CurrRow, 'Print') == "" ? "" : $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Print'))
                    , Colourname: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Colourname')
                    , QUALITY: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'QUALITY')
                    , UOM: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'UOM')
                    , Import: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Import')
                    , Key_Number: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Key_Number')
                    , width: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'width')
                    , l_size: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'l_size')
                    , FROMBUYER: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FROMBUYER')
                    , FROMSTYLE: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FROMSTYLE')
                    , FromKeyNo: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FromKeyNo')
                    , CommbineRACKBIN: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'HiddenAllRackBin')
                    , SortField: ""
                    , ROW_ID: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'ROW_ID')
            }
        }
        Arrindex += 1;

    }
    return GridJdata;


}
function LnkDelete(cellvalue, options, rowObject) {

    return '<a href="javascript:void(0);" id="Adelete-' + options.rowId + '" onclick="DeleteCurrentRow(' + options.rowId + ');">Delete</a>';
}
function DeleteCurrentRow(Currentoptions) {

    $('#GrdIssueChallan').jqGrid('delRowData', Currentoptions);

    var RecCount = 0;
    var mydata = HoldOldGridData();
    $("#GrdIssueChallan").jqGrid("clearGridData");

    for (var i = 0; i <= mydata.length; i++) {
        RecCount += 1;
        jQuery("#GrdIssueChallan").jqGrid('addRowData', RecCount, mydata[i]);
    }

}
function HoldOldGridData() {
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var Arrindex = 0;
    var GridJdata = new Array();

    for (var j = 0; j <= idDetails.length; j++) {
        var CurrRow = j + 1;
        var FabricId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabricId')
        if (FabricId == false)
            continue;

        GridJdata[Arrindex] = {
            "FabricId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FabricId')
            , "PrintId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'PrintId')
            , "ColourId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColourId')
            , "QualityId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QualityId')
            , "StyleId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId')
            , "BuyerId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BuyerId')
            , "HAllRackBin": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HAllRackBin')
            , "BalanceQty": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BalanceQty')
            , "TotalQty": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalQty')
            , "Process": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process')
            , "Grn_no": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Grn_no')
            , "GRN_ID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GRN_ID')
            , "STYLENO": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'STYLENO')
            , "Fabric": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Fabric')
            , "Print": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Print')
            , "Colourname": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colourname')
            , "QUALITY": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'QUALITY')
            , "UOM": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM')
            , "Import": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Import')
            , "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number')
            , "width": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'width')
            , "l_size": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'l_size')
            , "FROMBUYER": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FROMBUYER')
            , "FROMSTYLE": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FROMSTYLE')
            , "FromKeyNo": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FromKeyNo')
            , "CommbineRACKBIN": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'CommbineRACKBIN')
            , "UniqueData": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueData')
            , "GSTPer": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer')

        }
        Arrindex += 1;

    }
    return GridJdata;
}
function ROwHighLighted(RowId) {

    $('.ui-state-highlight').css('background', 'none');
    $('.ui-widget-content').css('background', 'white');
    $('.jqgrow ui-row-ltr').css('background', 'none');
    $('.ui-state-highlight').css('background', 'none');
    $('#GrdIssueChallan').find('#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');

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
function OpenGSTDet(RowNo) {
    ROwHighLighted(RowNo);

    var Rate = 0;
    var CurrentQty = 0;
    if ($("#btn_Save").is(":visible")) {
        Rate = parseFloat(($("#txtissueRate-" + RowNo).val() == '' ? '0' : $("#txtissueRate-" + RowNo).val()));
        CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty');
    }
    else {
        Rate = parseFloat(($("#TxtRateEdit-" + RowNo).val() == '' ? '0' : $("#TxtRateEdit-" + RowNo).val()));
        CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'BalanceQty');
    }

    //  var CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty');

    if (Rate == 0) {
        alert('Please Enter Rate !');
        return false;
    }
    if (CurrentQty == '' || CurrentQty == '0') {
        alert('Please Enter Qty to Rec.  !');
        return false;
    }

    var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer');
    var TotalValue = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalValue');
    var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'HSNCode');
    var SACCode = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'SACCode');

    //var CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty');

    var totalVal = 0;

    if (GSTPer != 0) {
        totalVal = (parseFloat(CurrentQty * Rate) + parseFloat(((CurrentQty * Rate) * GSTPer) / 100)).toFixed(3);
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
function ValidateGST() {
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var CheckGSTPer = 1;
    var CheckHSNCode = 1;
    var CheckSACCode = 1;

    var HSNMsg = 0;

    var CurrRow = 0;
    for (var j = 0; j < idDetails.length; j++) {
        CurrRow = idDetails[j];

        var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer');
        var TotalValue = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalValue');
        var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');
        var SACCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode');

        if (GSTPer == '' || GSTPer == '0') {
            CheckGSTPer = 0;
            break;
        }

        if (HSNCode == '' || HSNCode == '0') {
            CheckHSNCode = 0;
            break;
        }

        if (SACCode == '' || SACCode == '0') {
            CheckSACCode = 0;
            break;
        }


        if (HSNCode != '' && HSNCode.length < 6) {
            HSNMsg = 1;
        }

    }

    if (HSNMsg == 1) {
        alert("HSN Code should be minimum 6-Digits  ")
        return false;
    }

    if (CheckGSTPer == 0) {
        alert('Enter GST % !');
        $("#DvDialogGST").data('CurrGSTRowNo', CurrRow);
        OpenGSTDet(CurrRow);

        return false;

    }


    if (CheckHSNCode == 0 && CheckSACCode == 0) {
        alert('Enter HSN or SAC Code!');
        $("#DvDialogGST").data('CurrGSTRowNo', CurrRow);
        OpenGSTDet(CurrRow);
        return false;
    }


}
function ValidateQty() {

    var Rack = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var tatus = 0;
    var txtIssueQty = 0;
    var GRNID = 0;
    var OldGRNID = 0;
    var RecQty = 0;
    var upDate = $("#upDate").val();
    var HiddenAllRackBin = "";
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var TotalQty = 0;
    var Arrindex = 0;
    var HSNCode = "";
    var HSNMsg = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        HiddenAllRackBin = $("#GrdIssueChallan").jqGrid('getCell', CurrRow, 'HAllRackBin');
        TotalQty = parseFloat($("#GrdIssueChallan").jqGrid('getCell', CurrRow, 'TotalQty'));

        HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');

        var Rate = $("#txtissueRate-" + CurrRow).val();
        if (Rate == '' || Rate == '0') {
            alert("Please Enter Rate");
            return false;
        }

        txtIssueQty = 0;
        var ReckBin = HiddenAllRackBin.split('@');
        for (var I = 1; I < ReckBin.length; I++) {
            var AllFields = ReckBin[I - 1].split('~');
            txtIssueQty += parseFloat(AllFields[4]);
        }
        txtIssueQty = txtIssueQty.toFixed(2);
        TotalQty = TotalQty.toFixed(2);

        if (txtIssueQty != TotalQty) {
            alert('Please check Qty !');
            return false;
        }

        if (HSNCode != '' && HSNCode.length < 6) {
            HSNMsg = 1;
        }

    }

    if (HSNMsg == 1) {
        alert("HSN Code should be minimum 6-Digits  ")
        return false;
    }


}
function RateChange(SRowNo) {
    CalculateGSTValue(SRowNo);
    ReplicateTCS(SRowNo)
}
function ReplicateTCS(SRowNo) {
    var TCSPer = parseFloat($('#TxtTCSPer').val().trim() == '' ? '0' : $('#TxtTCSPer').val());
    var Value = 0;
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();

    if (SRowNo != 0) {
        Value = parseFloat($('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'TotalValue'), 0);
        var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);

        $('#GrdIssueChallan').jqGrid('setCell', SRowNo, 'TCS_Per', TCSPer);
        $('#GrdIssueChallan').jqGrid('setCell', SRowNo, 'TCS_Value', RowTCSPEr);
    }
    else {
        for (var j = 0; j < idSummary.length; j++) {
            SRow = idSummary[j];

            var Qty = parseFloat($('#TxtCurrentIssue' + SRow).val(), 0);
            Value = 0;

            if (Qty != 0) {

                Value = parseFloat($('#GrdIssueChallan').jqGrid('getCell', SRow, 'TotalValue'), 0);
                var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);

                $('#GrdIssueChallan').jqGrid('setCell', SRow, 'TCS_Per', TCSPer);
                $('#GrdIssueChallan').jqGrid('setCell', SRow, 'TCS_Value', RowTCSPEr);

            }

        }
    }

    var ChallanTCSPEr = 0;

    for (var j = 0; j < idSummary.length; j++) {
        var RowNo = idSummary[j];

        var TCSValue = ($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TCS_Value').trim() == '' ? 0 : $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TCS_Value'));
        var TCS_Value = parseFloat(TCSValue);
        ChallanTCSPEr += TCS_Value;

    }

    $('#TxtTotalTCS').val(ChallanTCSPEr.toFixed(3));


}
