var URL = "IssueChallan_Acc.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    $("#TxtScanedChallan").focus();
    $("#txtGRNNoEdit").focus();
    ChangeTypeItem();



    $("#DialogRackBin").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 300,
        width: 580,
        closeOnEscape: false,
        id: 'Dialograckbin',
        open: function (event, ui) {
            $(this).closest('.ui-dialog').find('.ui-dialog-titlebar-close').hide();
        },

        title: "RACK BIN BREAKUP  <span style='width: 2%; float: right;'><img src='/images/Row_Delete.png' alt='Close' id='ImgCLose' style='cursor:pointer'> </span><br/>"
            + "<div style='width:553px;padding-left: 0px;'><label style='margin-left: -8px;' class='lblBrack'>Tot Bal.Qty:</label>"
            + " <label class='lblBrack' style='color:red' id='BalQty'></label> <label class='lblBrack'>Total Qty:</label><label class='lblBrack' style='color:red' id='TotalQty'>"
            + "</label><label class='lblBrack'>Remaining Bal Qty:</label><label class='lblBrack' style='color:red' id='LblRemBalQty'></label>"

            + " <table style='width: 545px;'><tr>"
            + "<td style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold; width: 10%'>Rack No</td>"
            + "<td style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold; width: 11%'>Bin No</td>"
            + "<td style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold; width: 13%'>Bale No</td>"
            + "<td style='text-align: left; font-family: Calibri; font-size: 12px; font-weight: bold; width: 8%'>Status</td>"
            + "<td style='text-align: right; font-family: Calibri; font-size: 12px; font-weight: bold; width: 13%'>Rec. Qty</td>"
            + "<td style='text-align: right; font-family: Calibri; font-size: 12px; font-weight: bold; width: 11%'>Cal.Qty</td></tr></table></div>",

    });

    // BindGrid();
    BindMainGrid();
    SlideUpDown();
    BindCommonControl(1, "DDLAccessory");

    BindGRNNO(6, '');
    BindStyle(7, '');
    ControlEvens();
    //  BindBalGrid(0);
    $('#ImgCLose').click(function (event) {
        debugger;
        var Addedit = $("#EditID").val();
        var HCheckBeackAddEdit = $("#HCheckBeackAddEdit").val();
        var RowWiseReackBin = "";
        var CurrRowId = $("#DialogRackBin").data("CurrRowId");
        var AddEditCheck = $("#DialogRackBin").data("AddEdit");

        if ($("#LblRemBalQty").text() != 0) {
            alert('Qty Not matched ');
            $("#TxtIssueQtyEdit-" + CurrRowId).val(0);
            $('#DialogRackBin').dialog('close');
            return;
        }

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
                var HIssueId = $("#HIssueId" + CurrRow).val();

                if (Recvd_qty != "" && Recvd_qty != "0") {
                    if (Addedit == 0) //Edit
                        RowWiseReackBin += Rack + '~' + Binno + '~' + BaleNo + '~' + Grn_status + '~' + txtIssueQty + '~' + HGID + '~' + txtIssueQty + '~' + HIssueId + '@';
                    else
                        RowWiseReackBin += Rack + '~' + Binno + '~' + BaleNo + '~' + Grn_status + '~' + txtIssueQty + '~' + HGID + '~' + txtIssueQty + '~' + 0 + '@';
                }

                TotalValue += parseFloat(txtIssueQty);
            }
        }


        if (HCheckBeackAddEdit == 1)
            $("#TxtIssueQty-" + CurrRowId).val(TotalValue);
        else
            $("#AIssueQtyEdit-" + CurrRowId).text(TotalValue);

        var TotalQty = $("#TotalQty").text();
        if (RowWiseReackBin != "")
            if (HCheckBeackAddEdit == 0 && AddEditCheck != 0) {
                $("#GrdIssueChallan").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
            }
            else
                $("#GrdBalItem").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);

        if (RowWiseReackBin != "") {
            $('#DialogRackBin').dialog('close');
        }

    });

    $("#btnEdit").click(function () {

        //    jQuery("#GrdIssueChallan").jqGrid("clearGridData");

        //var mydata = GetValueSet();
        //for (var i = 0; i <= mydata.length; i++)
        //    jQuery("#GrdIssueChallan").jqGrid('addRowData', i + 1, mydata[i]);

        var RecCount = jQuery("#GrdIssueChallan").jqGrid('getGridParam', 'records');
        var mydata = GetValueSet();
        for (var i = 0; i < mydata.length; i++) {
            RecCount += 1;
            jQuery("#GrdIssueChallan").jqGrid('addRowData', RecCount, mydata[i]);
        }

        var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
        var Arrindex = 0;
        var UniqueData = "";
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            UniqueData += "," + $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueData');
        }

        $("#HallAddedUnqData").val(UniqueData);

        BindBalGrid(0);

        //$("#DVAddGRNItemPopUp").dialog("close");
    });
    $("#TxtScanedChallan").keypress(function (e) {
        if (e.which == 13) {
            var scanedType = 0;
            var ScannedText = $(this).val();
            var res = ScannedText.split("-");
            var Premises = res[0];
            var ChallanNo = res[1] + "-" + res[2];
            var MaterialGroup = res[3];
            $("#HAllChallano").val(ChallanNo);
            $("#LblChallanNo").text(ChallanNo);

            $("#HCompcode").val(Premises);
            $("#EditID").val(0);
            $("#btn_Update").show();
            $("#btn_Save").hide();
            $("#DDLVendor").attr('disabled', 'disabled');
            $("#PopupChp").text("Challan No");
            // $("#BtnAdd").attr("disabled", true);
            $("#HCheckBeackAddEdit").val(0);
            BindMainGridEdt();

            setTimeout(function () {

                var idDetails = jQuery("#GrdIssueChallan").getDataIDs();

                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = j + 1;

                    var Challanno = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Grn_no')
                    var Grn_Dt = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Grn_Dt')
                    var VendorID = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'VendorID')
                    $("#LblChallanNo").text(Challanno);
                    $("#TxtChallanDate").val(Grn_Dt);
                    $('#DDLVendor').val(VendorID).attr("selected", "selected");
                }
            }, 1000);

            $(this).val('');
            return false;
        }
    })
    $("#btn_Save").click(function () {

        var GrdIssueChallan = jQuery("#GrdIssueChallan").jqGrid('getGridParam', 'records');
        if (GrdIssueChallan == "0") {
            alert("Empty Record can't be save!")
            return;
        }
        var Add = "Add";
        SaveIssueChallane(Add);

    })
    $("#btn_Update").click(function () {
        $(this).hide();
        var GrdIssueChallan = jQuery("#GrdIssueChallan").jqGrid('getGridParam', 'records');
        if (GrdIssueChallan == "0") {
            alert("Empty Record can't be save!")
            return;
        }
        var Edit = "Edit";
        $("#upDate").val(1)
        SaveIssueChallane(Edit);
    })
    $("#BtnNew").click(function () {
        window.location.reload();
    })
    $("#btn_Edit").click(function () {
        $("#EditID").val(0);
        $("#HCheckBeackAddEdit").val(0);
        BindCommonControl(1, "DDLAccessory");
        var IssueType = $("#HIssueType").val();
        $("#DVAddGRNItemPopUpEdit").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 450,
            width: 875,
            //width: (IssueType == 2 ? 875 : 875),
            id: 'DialogAddItemPopup',
            title: "Edit Items"

        });
        BindEditChallaNO();
        BindBalGridEdit(0)
        // $("#btn_Update").hide();
        // $("#btn_Save").show();
        $("#txtGRNNoEdit").val('');
        // HolidayFrom();
    })
    $("#DDLMGRN_noEdit").change(function () {
        var GCValue = $(this).find("option:selected").val();
        $("#txtGRNNoEdit").val(GCValue);
        BindBalGridEdit(0);
    });
    $("#DDLIssueType").change(function () {
        BindVendor();
    });
    $("#txtGRNNoEdit").keypress(function (e) {
        if (e.which == 13) {
            BindBalGridEdit(0);
        }
    });
    $("#btnEditt").click(function () {
        debugger;

        var idDetails = jQuery("#GrdBalItemEdit").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            var check = $("#ckb" + CurrRow + "").prop('checked') == true;
            if (check == true) {
                var GRN_No = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'Grn_no')
                var Challanno = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'ChallanNo')
                var Grn_Dt = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'Grn_Dt')
                var VendorID = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'VendorID')
                $("#LblChallanNo").text(Challanno);
                $("#TxtChallanDate").val(Grn_Dt);
                $('#DDLVendor').val(VendorID).attr("selected", "selected");
            }
        }

        getallchallno();
        BindMainGridEdt();

        $("#DVAddGRNItemPopUpEdit").dialog("close");
        $("#btn_Update").show();
        $("#btn_Save").hide();
        $("#DDLVendor").attr('disabled', 'disabled');
        $("#PopupChp").text("Challan No");
        // $("#BtnAdd").attr("disabled", true);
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
        //})
        //    //.datepicker("setDate", "-2D");

        //$('#txtTDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    autoOpen: false,
        //    onSelect: function (dateText, inst) {
        //        BindBalGridEdit(0)
        //    }
        //})
        //.datepicker("setDate", "0");

    } else {
        $("#txtFDate").prop("disabled", true);
        $("#txtTDate").prop("disabled", true);

        //$('#txtFDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    autoOpen: false,
        //    onSelect: function (dateText, inst) {
        //        BindBalGridEdit(0)
        //    }
        //})
        //    //.datepicker("setDate", "-2D");

        //$('#txtTDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    autoOpen: false,
        //    onSelect: function (dateText, inst) {
        //        BindBalGridEdit(0)
        //    }
        //})
        //.datepicker("setDate", "0");

    }

    $("#btnPrint").click(function () {

        URL = "/Reports/PrintReport.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=A&Compcode=" + $("#HCompcode").val() + "&ReportName=ISSUECHALLANACC&Option=1&RepType=F";

        // var URL = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=A&Compcode=" + $("#HCompcode").val() + "&ReportName=ISSUECHALLANACC&Option=1&RepType=F";
        window.open(URL, 'ModalPopUp', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');


        //  var url = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=A&Compcode=" + $("#HCompcode").val() + "";
        //  window.open(url, 'popup_IssueAccippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
    });
    $("#txtGRNNo").keypress(function (e) {
        if (e.which == 13) {
            $("#HSelAllGRNs").val($("#txtGRNNo").val());
            BindBalGrid(0);
            //  BindGRNNO(6, $("#txtGRNNo").val());
            return false;
        }

    });
    $("#DDLVendor").change(function () {
        GenerateGRNNo();
    })
    $("#DDLGSTPer").change(function () {
        var Rate = 0;
        var CurrentQty = 0;

        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        //Rate = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Rate');

        Rate = parseFloat($('#TxtRate-' + RowNo).val().trim() == '' ? 0 : $('#TxtRate-' + RowNo).val());
        CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty');

        var TaxPer = $(this).find('option:selected').val();

        var totalVal = 0;
        if (TaxPer != 0) {
            totalVal = (parseFloat(CurrentQty * Rate) + parseFloat((CurrentQty * Rate * TaxPer) / 100)).toFixed(3);
        }

        $("#TxtTotalValue").val(totalVal);
    });
    BindGSTDetails();
    $("#BtnAddGSTDetail").click(function () {

        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        var GSTPer = $("#DDLGSTPer").find('option:selected').val();
        var TotalValue = parseFloat($("#TxtTotalValue").val());
        var HSNCode = $("#TxtHSNCode").val();
        var SACCode = $("#TxtSACCode").val();

        if (GSTPer == '') {
            alert('Please Selct GST%');
            return false;
        }

        if (HSNCode == '' && SACCode == '') {
            alert('Please Enter HSN Code or SAC Code !');
            return false;
        }

        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'GSTPer', GSTPer);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'TotalValue', TotalValue);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'HSNCode', HSNCode);
        $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'SACCode', SACCode);
        $("#AGSTdet" + RowNo).text(GSTPer);
        $("#DvDialogGST").dialog('close');

        ReplicateTCS(RowNo)
        //  CalcTCS();

    });
    $("#TxtTCSPer").blur(function () {
        //CalcTCS();
        ReplicateTCS(0)
    });

});
function CalculateGSTValue(RowNo) {

    var Gst_Per = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer') == '' ? 0 : $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'GSTPer'));
    var Rate = parseFloat($("#TxtRate-" + RowNo).val().trim() == '' ? '0' : $("#TxtRate-" + RowNo).val());
    var CurrentQty = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty'));

    var TotalValue = 0;
    TotalValue = (parseFloat(CurrentQty * Rate) + parseFloat((CurrentQty * Rate) * Gst_Per) / 100).toFixed(3);


    $('#GrdIssueChallan').jqGrid('setCell', RowNo, 'TotalValue', TotalValue);
}
function OnLoadCallEditMethod(CompCode, MatType, LoginName, CompName, IPAddress, CompID, IssueType, Date1, Date2) {

    $("#HCompcode").val(CompCode);
    $("#HMatType").val(MatType);
    $("#HLoginName").val(LoginName);
    $("#HCompname").val(CompName);
    $("#HIPAddress").val(IPAddress);
    $("#HComPID").val(CompID);
    $("#HIssueType").val(IssueType);

    $('#TxtChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
    })
    //.datepicker("setDate", new Date(Date1));

    $('#TxtChallanDate').val(Date1);

    GenerateGRNNo();
    $('#txtFDate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
        onSelect: function (dateText, inst) {
            BindBalGridEdit(0)
        }
    })///.datepicker("setDate", new Date(Date2));

    $('#txtTDate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
        onSelect: function (dateText, inst) {
            BindBalGridEdit(0)
        }
    })//.datepicker("setDate", new Date(Date1));

    $('#txtFDate').val(Date2);
    $('#txtTDate').val(Date1);


    SetPermission();
    BindVendor();


    $("#lblitem").text('Accessory');
    $("#lblColour").text('Colour');
    if (IssueType == 2) {
        $("#DDLType").empty();
        $("#DDLStatus").val(4).attr('selected', 'selected');
        $("#lblHead").text('IE Challan Issue');
        $("#DDLMType").prop("disabled", true);
        $("#txtType").prop("disabled", true);

        $("#LblProcess").css('display', 'none');
        $("#LblStyle").css('display', 'none');
        $("#LblGRNNO").css('display', 'none');
        $("#DDLProcess").css('display', 'none');
        $("#DVGRNHideShow").css('display', 'none');
        $("#DVStyleHideShow").css('display', 'none');
        $("#LblBarcode").css('display', 'none');
        $("#TxtScanedChallan").css('display', 'none');
        $("#lblitem").text('Item');
        $("#lblColour").text('Brand');
    }
    else {
        $("#lblHead").text('Issue Challan Accessory');
        $("#TD_IssueHead").css('display', 'none');
        $("#TD_IssueDt").css('display', 'none');
    }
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
function GenerateGRNNo() {

    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Process = "Process";
    var IssueType = $("#HIssueType").val();
    var party = $("#DDLVendor").find("option:selected").val()
    $.ajax({
        type: 'POST',
        url: URL + "/GenerateGRNNo",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Process:" + JSON.stringify(Process) + ",MatType:"
            + JSON.stringify(MatType) + ",IssueType:" + JSON.stringify(IssueType) + ",party:" + JSON.stringify(party) + "}",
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
function BindVendor() {

    $('#DDLVendor').find('option').remove();
    var Status = $("#DDLStatus").find("Option:selected").val();
    var CompCode = $("#HCompcode").val();
    var IssueType = $("#HIssueType").val();
    if (IssueType == "2")
        IssueType = "IE";
    else
        IssueType = "I";
    var ItemType = $("#DDLIssueType").find("Option:selected").val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",

        contentType: "application/json; charset=utf-8",
        data: { Status: JSON.stringify(Status), Compcode: JSON.stringify(CompCode), IssueType: JSON.stringify(IssueType) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLVendor').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                if ((ItemType == "TTDamage" && this.PID == 2233) || ItemType != "TTDamage")
                    $('#DDLVendor').append($("<option></option>").attr("value", this.PID).text(this.Vendor));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGrid() {
    var SelChallanCompcode = 'RCMAN25';
    var SelChallanNo = '';
    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var lblRowId = $("#grnID").val();

    var IssueType = $("#HIssueType").val();
    var headAccessory = 'Accessory'; var headColor = 'Colour';
    if (IssueType == '2') {
        headAccessory = 'Item';
        headColor = 'Brand';
    }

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

        colNames: ['GRN No', 'Style', headAccessory, 'Type', 'Color', headColor, 'Process', 'Quantity', 'TotalQty', 'Remarks'
                   , '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Accessory', index: 'Accessory', align: 'left', width: 100 },
                    { name: 'AType', index: 'AType', align: 'left', width: 60 },
                    { name: 'Size', index: 'Size', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: 60 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 60 },
                    { name: 'ItemWiseRemarks', index: 'ItemWiseRemarks', align: 'right', width: 60, formatter: TxtItemwiseRemark },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'AccessoryId', index: 'AccessoryId', hidden: true },
                    { name: 'TypeId', index: 'TypeId', hidden: true },
                    { name: 'SizeId', index: 'SizeId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'Delete', index: 'Delete', align: 'right', width: 45, formatter: LnkDelete },
                    { name: 'UniqueData', index: 'UniqueData', hidden: true },

        ],
        pager: '#GrdIssueChallanpaging',
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var IssueType = $("#HIssueType").val();
            if (IssueType == 2) {
                jQuery("#GrdIssueChallan").jqGrid('hideCol', "STYLENO");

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
function BindCommonControl(Filter, DropDownName) {

    debugger;

    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var Accessory = $("#DDLAccessory").find("Option:selected").val();
    var AType = $("#DDLAType").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();
    var Process = $("#DDLProcess").find("Option:selected").val();
    var AllSelGRNNos = $("#HSelAllGRNs").val();
    var AllStyles = $("#HSelAllStyles").val();
    var JCompCode = $("#HCompcode").val();
    $('#' + DropDownName).find('option').remove();
    var IssueType = $("#HIssueType").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonControlDropDown",

        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(JCompCode),
            FilterType: JSON.stringify(Filter), Type: JSON.stringify(AllSelTypeIds), Accessory: JSON.stringify(Accessory), AType: JSON.stringify(AType)
            , Size: JSON.stringify(Size), Colour: JSON.stringify(Colour), Process: JSON.stringify(Process), GRNNo: JSON.stringify(AllSelGRNNos)
            , Style: JSON.stringify(AllStyles), FilteredText: JSON.stringify(''), IssueType: JSON.stringify(IssueType)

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
function BindGRNNO(Filter, FilteredText) {

    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var Accessory = $("#DDLAccessory").find("Option:selected").val();

    var AType = $("#DDLAType").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();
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
            FilterType: JSON.stringify(Filter), Type: JSON.stringify(AllSelTypeIds), Accessory: JSON.stringify(Accessory), AType: JSON.stringify(AType)
            , Size: JSON.stringify(Size), Colour: JSON.stringify(Colour), Process: JSON.stringify(Process), GRNNo: JSON.stringify(AllSelGRNNos)
            , Style: JSON.stringify(AllStyles), FilteredText: JSON.stringify(FilteredText)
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
    var Accessory = $("#DDLAccessory").find("Option:selected").val();

    var AType = $("#DDLAType").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();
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
            FilterType: JSON.stringify(Filter), Type: JSON.stringify(AllSelTypeIds), Accessory: JSON.stringify(Accessory), AType: JSON.stringify(AType), Size: JSON.stringify(Size), Colour: JSON.stringify(Colour), Process: JSON.stringify(Process), GRNNo: JSON.stringify(AllSelGRNNos), Style: JSON.stringify(AllStyles), FilteredText: JSON.stringify('')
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
    debugger;
    var AllSelTypeIds = $("#HSelAllTypeIds").val();
    var Accessory = $("#DDLAccessory").find("Option:selected").val();
    var AType = $("#DDLAType").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();
    var Process = $("#DDLProcess").find("Option:selected").val();
    var AllSelGRNNos = $("#HSelAllGRNs").val();
    var AllStyles = $("#HSelAllStyles").val();
    var JCompCode = $("#HCompcode").val();
    var EditID = $("#EditID").val();

    var ItemStatus = $("#DDLItemStatus").find("Option:selected").val();

    var JFDate = "";
    var JTDate = "";

    var IssueType = $("#HIssueType").val();
    var headAccessory = 'Accessory'; var headColor = 'Colour';
    if (IssueType == '2') {
        headAccessory = 'Item';
        headColor = 'Brand';
    }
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
            FilterType: Filter, Type: AllSelTypeIds, Accessory: Accessory, AType: AType, Size: Size, Colour: Colour, Process: Process,
            GRNNo: AllSelGRNNos, Style: AllStyles, ComCode: JCompCode, EdtiType: EditID, Challanno: '', FDate: JFDate
            , TDate: JTDate, txtChallano: 0, IssueType: IssueType, ItemStatus: ItemStatus
        },
        colNames: ['<label id="lblChallanNO">GRN No</label>', 'Style No', headAccessory, 'Type', 'Size', headColor, 'Process', 'Bal. Qty'
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Accessory', index: 'Accessory', align: 'left', width: 140 },
                    { name: 'AType', index: 'AType', align: 'left', width: 80 },
                    { name: 'Size', index: 'Size', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 100 },
                    { name: 'Process', index: 'Process', align: 'left', width: 40 },
                    { name: 'BalanceQty', index: 'BalanceQty', align: 'right', width: 40 },
                    { name: 'IssueQty', index: 'IssueQty', align: 'right', width: 45, formatter: TxtIssueQty },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 45, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'AccessoryId', index: 'AccessoryId', hidden: true },
                    { name: 'TypeId', index: 'TypeId', hidden: true },
                    { name: 'SizeId', index: 'SizeId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'UOM', index: 'UOM', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'FROMBUYER', index: 'FROMBUYER', hidden: true },
                    { name: 'FROMSTYLE', index: 'FROMSTYLE', hidden: true },
                    { name: 'FromKeyNo', index: 'FromKeyNo', hidden: true },
                    { name: 'Rack', index: 'Rack', hidden: true },
                    { name: 'BinNo', index: 'BinNo', hidden: true },
                    { name: 'ROW_ID', index: 'ROW_ID', hidden: true },
                    { name: 'HiddenAllRackBin', index: 'HiddenAllRackBin', hidden: true },
                    { name: 'HChek', index: 'HChek', hidden: true },
                    { name: 'UniqueData', index: 'UniqueData', hidden: true },
                    { name: 'Rate', index: 'Rate', hidden: true },
        ],
        pager: '#GrdBalItempaging',
        height: 300,
        width: 820,
        rowNum: 200,
        rowList: [300, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var IssueType = $("#HIssueType").val();
            if (IssueType == 2) {
                jQuery("#GrdBalItem").jqGrid('hideCol', "STYLENO");
                jQuery("#GrdBalItem").jqGrid('hideCol', "Process");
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
function TxtIssueQty(cellvalue, options, rowObject) {
    var IssueType = $("#HIssueType").val();

    var UniData = $("#HallAddedUnqData").val().toString();
    if (IssueType == 2) {
        var StrReturn = '<input type="text" id="TxtIssueQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="IEAppendHallRackBin(' + options.rowId + ');" value="0"> </input> ';
    } else {

        var StrReturn = '<input type="text" id="TxtIssueQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakup(' + options.rowId + ');" value="0"> </input> ';
    }
    if (UniData != '') {
        if (UniData.indexOf(rowObject.UniqueData) > -1) {
            StrReturn = '<input type="text" id="TxtIssueQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakup(' + options.rowId + ');" value="0" disabled=disabled> </input> ';

            if (IssueType == 2) {
                StrReturn = '<input type="text" id="TxtIssueQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="IEAppendHallRackBin(' + options.rowId + ');" value="0" disabled=disabled> </input> ';
            }
        }
    }
    return StrReturn;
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


        $("#EditID").val(1);
        var party = $("#DDLVendor").find("option:selected").val();
        if (party == "0") {
            alert("Please Select Party")
            return;
        }

        var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
        var Arrindex = 0;
        var UniqueData = "";
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            UniqueData += "," + $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueData');
        }

        $("#HallAddedUnqData").val(UniqueData);

        var ItemType = $("#DDLIssueType").find("option:selected").val();
        if (ItemType == 'TTFresh') {
            $("#DDLItemStatus").val('Damage').attr('selected', 'selected');

        }
        else {
            $("#DDLItemStatus").val('').attr('selected', 'selected');
        }

        BindBalGrid(0);




        $("#DVAddGRNItemPopUp").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 500,
            width: 875,
            id: 'DialogAddItemPopup',
            title: "Add Items"

        });


    });
    $("#DDLAccessory").change(function () {
        BindCommonControl(2, "DDLAType");
        BindCommonControl(3, "DDLSize");
        BindCommonControl(4, "DDLColour");
        BindCommonControl(5, "DDLProcess");
        $("#txtGRNNo").val('');
        $("#txtStyle").val('');
        $("#HSelAllGRNs").val('');
        BindGRNNO(6, '');
        BindStyle(7, '');


        BindBalGrid(0);
    });
    ///Sushant
    $("#DDLAType").change(function () {
        BindCommonControl(3, "DDLSize");
        BindCommonControl(4, "DDLColour");
        BindCommonControl(5, "DDLProcess");
        $("#txtGRNNo").val('');
        $("#txtStyle").val('');
        $("#HSelAllGRNs").val('');
        BindGRNNO(6, '');
        BindStyle(7, '');


        BindBalGrid(0);
    });
    $("#DDLSize").change(function () {
        BindCommonControl(4, "DDLColour");
        BindCommonControl(5, "DDLProcess");
        $("#txtGRNNo").val('');
        $("#txtStyle").val('');
        $("#HSelAllGRNs").val('');
        BindGRNNO(6, '');
        BindStyle(7, '');

        BindBalGrid(0);
    });
    $("#DDLColour").change(function () {
        BindCommonControl(5, "DDLProcess");
        $("#txtGRNNo").val('');
        $("#txtStyle").val('');
        $("#HSelAllGRNs").val('');

        BindGRNNO(6, '');
        BindStyle(7, '');

        BindBalGrid(0);
    });
    $("#DDLProcess").change(function () {
        $("#txtGRNNo").val('');
        $("#txtStyle").val('');
        $("#HSelAllGRNs").val('');

        BindGRNNO(6, '');
        BindStyle(7, '');

        BindBalGrid(0);
    });

    $("#DDLItemStatus").change(function () {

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
    BindCommonControl(1, "DDLAccessory");
    BindGRNNO(6, '')
    BindBalGrid(0, '');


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
    BindGRNNO(6, '')
    BindCommonControl(1, "DDLAccessory");;
    //BindBalGrid(0);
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
    var AddEdit = $("#EditID").val();
    $("#DialogRackBin").data("CurrRowId", GridRow_Id)
    if (AddEdit == 0)
        $("#DialogRackBin").data("CurrRowId", GridRow_Id)
    else
        $("#DialogRackBin").data("AddEdit", 0)

    var CurrQty = $("#TxtIssueQty-" + GridRow_Id).val();
    var BalQty = $("#GrdBalItem").jqGrid('getCell', GridRow_Id, 'BalanceQty');
    var GRN_ID = $("#GrdBalItem").jqGrid('getCell', GridRow_Id, 'ROW_ID');

    if (parseFloat(CurrQty) > parseFloat(BalQty)) {
        alert("Balance Qty is : " + BalQty)
        $("#TxtIssueQty-" + GridRow_Id).val(0);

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
    var Status = "";
    var CurrRow = GridRow_Id;
    var ActualQty = 0;
    var RowWiseReackBin = $("#GrdBalItem").jqGrid('getCell', CurrRow, 'HAllRackBin');
    var ReckBin = RowWiseReackBin.split('@');

    if (ReckBin.length == 1)
        AppendRowOnRackBin(1, '', '', '', '', '', '', GRN_ID);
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
    // if (HChek == "") {

    for (var j = 1; j < ReckBin.length; j++) {

        var AllFields = ReckBin[j - 1].split('~');
        RackNo = AllFields[0];
        BinNo = AllFields[1];
        BaleNo = AllFields[2];
        Status = AllFields[3];
        RecQty = AllFields[4];
        GRNID = AllFields[5];
        ActualQty = AllFields[6];

        TotBaleQty += parseFloat(RecQty);
        AppendRowOnRackBin(j, RackNo, BinNo, BaleNo, Status, RecQty, ActualQty, GRNID);
    }

    $('#DialogRackBin').dialog('open').prev(".ui-dialog-titlebar-close").css("display", "none");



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
    recRow += '<input type="text" id="txtIssueQty' + Row_Id + '" style="width:50px;text-align:right" onblur="RackbinAdd(' + Row_Id + ');" onkeypress="return restrictInput(this, event, integerOnly);" value="' + mActualQty + '" ></input>';
    recRow += '</td>';
    recRow += '</tr>';
    jQuery('#TblRackBin').append(recRow);

}
function BindMainGrid() {

    var IssueType = $("#HIssueType").val();
    var headAccessory = 'Accessory'; var headColor = 'Colour';
    if (IssueType == '2') {
        headAccessory = 'Item';
        headColor = 'Brand';
    }

    $('#GrdIssueChallan').jqGrid('GridUnload');
    jQuery("#GrdIssueChallan").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['<label  id="PopupChp">GRN No</label>', 'Style', headAccessory, 'Type', 'Size', headColor, 'Process', 'Rate', 'TotalQty', 'GST', 'Remarks'
                  , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Accessory', index: 'Accessory', align: 'left', width: 100 },
                    { name: 'AType', index: 'AType', align: 'left', width: 60 },
                    { name: 'Size', index: 'Size', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 100 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 50, formatter: TxtRate },
                    { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 60 },
                    { name: 'GSTDet', index: 'GSTDet', align: 'center', width: 25, formatter: AGSTDet },
                    { name: 'ItemWiseRemarks', index: 'ItemWiseRemarks', align: 'right', width: 60, formatter: TxtItemwiseRemark },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'AccessoryId', index: 'AccessoryId', hidden: true },
                    { name: 'TypeId', index: 'TypeId', hidden: true },
                    { name: 'SizeId', index: 'SizeId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'HAllRackBin', index: 'HAllRackBin', hidden: true },
                    { name: 'UOM', index: 'UOM', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'FROMBUYER', index: 'FROMBUYER', hidden: true },
                    { name: 'FROMSTYLE', index: 'FROMSTYLE', hidden: true },
                    { name: 'FromKeyNo', index: 'FromKeyNo', hidden: true },
                    { name: 'CommbineRACKBIN', index: 'CommbineRACKBIN', hidden: true },
                    { name: 'BalanceQty', index: 'BalanceQty', hidden: true },
                    { name: 'Delete', index: 'Delete', align: 'right', width: 45, formatter: LnkDelete },
                    { name: 'UniqueData', index: 'UniqueData', hidden: true },
                    { name: 'GSTPer', index: 'GSTPer', align: 'right', width: 40, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'right', width: 40, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'right', width: 40, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'right', width: 40, hidden: true },
                    { name: 'TCS_Value', index: 'TCS_Value', align: 'Left', width: 1, hidden: true }
        ],
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var IssueType = $("#HIssueType").val();
            if (IssueType == 2) {
                jQuery("#GrdIssueChallan").jqGrid('hideCol', "STYLENO");

                //  $("#TblMain").css("width", "1040px");

            }
        },
    });
}
function AGSTDet(cellvalue, options, rowObject) {

    if (rowObject.GSTPer == '0')
        return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">GST</a>';
    else
        return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">' + rowObject.GSTPer + '</a>';

}
function OpenGSTDet(RowNo) {
    // ROwHighLighted(RowNo);

    var Rate = 0;
    var CurrentQty = 0;
    Rate = $('#TxtRate-' + RowNo).val();
    CurrentQty = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TotalQty');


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
    var Remark = $('#GrdIssueChallan').jqGrid('getCell', RowNo, 'Remark');

    var totalVal = 0;

    if (GSTPer != 0) {
        totalVal = parseFloat(CurrentQty) + parseFloat(((CurrentQty * Rate) / GSTPer).toFixed(3));
    }

    $("#DDLGSTPer").val(GSTPer).find('option:selected');
    $("#TxtTotalValue").val(totalVal);
    $("#TxtHSNCode").val(HSNCode);
    $("#TxtSACCode").val(SACCode);
    $("#txtRemark").val(Remark);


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


    var CurrRow = 0;
    for (var j = 0; j < idDetails.length; j++) {
        CurrRow = idDetails[j];

        var GSTPer = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer');
        var TotalValue = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalValue');
        var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');
        var SACCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode');

        if (GSTPer == '') {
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

function GetValueSet() {
    debugger;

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
                AccessoryId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'AccessoryId')
                    , TypeId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'TypeId')
                    , SizeId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'SizeId')
                    , ColourId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'ColourId')
                    , StyleId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'StyleId')
                    , BuyerId: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BuyerId')
                    , HAllRackBin: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'HAllRackBin')
                    , BalanceQty: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'BalanceQty')
                    , TotalQty: $("#TxtIssueQty-" + CurrRow + "").val()
                    , Process: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Process')
                    , Grn_no: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Grn_no')
                    , GRN_ID: GRNID
                    , STYLENO: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'STYLENO')
                    , Accessory: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Accessory')
                    , AType: ($('#GrdBalItem').jqGrid('getCell', CurrRow, 'AType') == "" ? "" : $('#GrdBalItem').jqGrid('getCell', CurrRow, 'AType'))
                    , Size: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Size')
                    , Colour: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Colour')
                    , UOM: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'UOM')
                    , Import: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Import')
                    , Key_Number: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Key_Number')
                    , FROMBUYER: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FROMBUYER')
                    , FROMSTYLE: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FROMSTYLE')
                    , FromKeyNo: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'FromKeyNo')
                    , CommbineRACKBIN: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'HiddenAllRackBin')
                    , UniqueData: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'UniqueData')
                    , Rate: $('#GrdBalItem').jqGrid('getCell', CurrRow, 'Rate')
                    , GSTPer: 0
            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}
function SaveIssueChallane(ADDEDIT) {

    var Challan = $("#LblChallanNo").text()

    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var HSNMsg = 0;
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;

        HiddenAllRackBin = $("#GrdIssueChallan").jqGrid('getCell', CurrRow, 'HAllRackBin');
        var ReckBin = HiddenAllRackBin.split('@');

        for (var I = 1; I < ReckBin.length; I++) {
            var AllFields = ReckBin[I - 1].split('~');
            var txtIssueQty = AllFields[4];
            if (txtIssueQty != "0") {

                var HSNCode = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode');
                if (HSNCode != '' && HSNCode.length < 6) {
                    HSNMsg = 1;
                }

            }
        }

    }




    if (HSNMsg == 1) {
        alert("HSN Code should be minimum 6-Digits  ")
        return false;
    }

    $("#btn_Save").hide();


    var GridJdata = GetGridValue(ADDEDIT);
    //DDLIssueType
    var JCompCode = $("#HCompcode").val();
    var Req_TaxInvoice = $("#ddlReq_TaxInvoice").find("option:selected").val();
    var IssueType = $("#HIssueType").val();
    var TCSPer = $("#TxtTCSPer").val();


    $.ajax({
        type: 'POST',
        url: URL + "/SavedIssueChallane",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",CompCode:" + JSON.stringify(JCompCode) + ",ADDEDIT:" + JSON.stringify(ADDEDIT)
            + ",Req_TaxInvoice:" + JSON.stringify(Req_TaxInvoice) + ",IssueType:" + JSON.stringify(IssueType) + ",TCSPer:" + JSON.stringify(TCSPer) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {

                //  alert("Request Generated Successfully ! Challan No is  " + response.d);
                // var url = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=A";
                var url = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + $("#LblChallanNo").text() + "&MatType=A&Compcode=" + $("#HCompcode").val() + "";
                window.open(url, 'popup_IssueAccippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

            }
            else {
                alert("Some Error occur !");
            }
        }

    });
}
function GetGridValue(ADDEDIT) {

    debugger;
    var Rack = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var tatus = 0;
    var txtIssueQty = 0;
    var GRNID = 0;
    var OldGRNID = 0;
    var CurrIssueId = 0;
    var RecQty = 0;
    var upDate = $("#upDate").val();
    var HiddenAllRackBin = "";
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdIssueChallan").getDataIDs();
    var Arrindex = 0;
    ADDEDIT = ADDEDIT.toString().toUpperCase();

    if (ADDEDIT == "ADD") {
        GenerateGRNNo();
    }

    var DDLIssueType = $("#DDLIssueType").find("option:selected").val();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        HiddenAllRackBin = $("#GrdIssueChallan").jqGrid('getCell', CurrRow, 'HAllRackBin');
        var ItemWiseRemarks = $("#txtRemark-" + CurrRow).val();


        var ReckBin = HiddenAllRackBin.split('@');
        for (var I = 1; I < ReckBin.length; I++) {
            var AllFields = ReckBin[I - 1].split('~');
            if (ADDEDIT == 1) {
                Rack = AllFields[0];
                BinNo = AllFields[1];
                BaleNo = AllFields[2];
                tatus = AllFields[3];
                txtIssueQty = AllFields[4];
                GRNID = AllFields[5];
                RecQty = AllFields[6];
                OldGRNID = AllFields[5];
            }
            else {
                Rack = AllFields[0];
                BinNo = AllFields[1];
                BaleNo = AllFields[2];
                tatus = AllFields[3];
                txtIssueQty = AllFields[4];
                GRNID = AllFields[5];
                RecQty = AllFields[4];
                OldGRNID = AllFields[5];
            }

            if (typeof AllFields[7] === "undefined" || AllFields[7] == "undefined") {
                CurrIssueId = 1;
            }
            else
                CurrIssueId = 0;



            if (txtIssueQty != "0") {
                GridJdata[Arrindex] = {

                    "ChallanNo": $("#LblChallanNo").text()
                    , "ChallanDate": $("#TxtChallanDate").val()
                    , "Accessory": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AccessoryId')
                    , "AType": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TypeId')
                    , "Size": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SizeId')
                    , "Colour": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColourId')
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
                    , "CompName": $("#HIPAddress").val()
                    , "CompCode": $("#HCompcode").val()
                    , "Factory": $("#HComPID").val()
                    , "CompID": $("#HComPID").val()
                    , "Edp_number": ''
                    , "Status": $("#DDLStatus").find("option:selected").text()
                    , "Grn_ID": GRNID
                    , "FROMBUYER": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FROMBUYER')
                    , "FROMSTYLE": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FROMSTYLE')
                    , "FromKeyNo": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FromKeyNo')
                    , "Rack": Rack
                    , "BinNo": BinNo
                    , "Bale_no": BaleNo
                    , "Iss_type": DDLIssueType //tatus
                    , "OldGRNID": OldGRNID
                    , "CurrIssueId": CurrIssueId
                    , "ItemWiseRemarks": ItemWiseRemarks
                    , "Rate": $('#TxtRate-' + CurrRow).val()
                    , "GSTPer": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer')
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
function RackbinEdit(id) {
    var LessValue = 0;

    //var ConRecQty = $("#LblRecvdQty" + id).text();

    var TotalQty = $("#TotalQty").text();

    var GridRow_Id = $("#DialogRackBin").data("CurrRowId");

    var ConRecQty = $('#GrdIssueChallan').jqGrid('getCell', GridRow_Id, 'BalanceQty')

    var GRN_ID = $("#GRNID").val();
    var idDetails = jQuery("#GrdBalItem").getDataIDs();
    var rowCount = $('#TblRackBin tr').length;
    var AllRackBin = "";
    var RackRow = 1;
    var TotRaKQty = 0;

    var CInsertQty = $("#txtIssueQty" + id).val();
    var RecRacktQty = $("#LblRecvdQty" + id).text();

    if (parseFloat(RecRacktQty) < parseFloat(CInsertQty)) {
        alert("Can't enter more than Bal.Qty: " + RecRacktQty)
        $("#txtIssueQty" + id).val(0);

        return;
    }

    for (var j = 2; j <= rowCount; j++) {

        var RecQty = $("#txtIssueQty" + RackRow).val();
        TotRaKQty += parseFloat(RecQty);
        RackRow += 1;
    }
    // $("#TotalQty").text(ConRecQty);
    // CalBreackRackBinc(id);

    var remBal = parseFloat(TotalQty) - parseFloat(TotRaKQty);
    $("#LblRemBalQty").text(remBal);

    if (parseFloat(TotRaKQty) > parseFloat(TotalQty)) {
        alert("Can't enter more than Bal.Qty: " + TotalQty)
        $("#txtIssueQty" + id).val(0);
        for (var j = 2; j <= rowCount; j++) {

            var RecQty = $("#txtIssueQty" + RackRow).val();
            TotRaKQty += parseFloat(RecQty);
            RackRow += 1;
        }
        var remBal = parseFloat(TotalQty) - parseFloat(TotRaKQty);
        $("#LblRemBalQty").text(remBal);

        // $("#TotalQty").text(ConRecQty);
        CalBreackRackBinc(id);

        return;

    }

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
            $("#GrdBalItem").jqGrid('setCell', CurrRow, 'HAllRackBin', AllRackBin);
            $("#GrdBalItem").jqGrid('setCell', CurrRow, 'HChek', 1);
            $("#GrdIssueChallan").jqGrid('setCell', CurrRow, 'HChek', 1);
        }
    }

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

    //if (parseFloat(TotalQty) < parseFloat(TotRec)) {
    //    alert("Can't enter more than Bal.Qty: " + TotalQty)
    //    $("#txtIssueQty" + id).val(0);
    //    return;
    //}

    MinusValue = parseFloat(TotalQty) - parseFloat(TotRec);
    $("#LblRemBalQty").text(parseFloat(MinusValue));





}
////Edit
function BindBalGridEdit(Filter) {
    var AllSelTypeIds = 0;
    var Accessory = 0;
    var AType = 0;
    var Size = 0;
    var Colour = 0;
    var Process = 0;
    var AllSelGRNNos = "";

    AllSelGRNNos = $("#txtGRNNoEdit").val(); //$("#DDLMGRN_noEdit").find("Option:selected").val();
    var AllStyles = 0;
    var JCompCode = $("#HCompcode").val();
    var EditID = $("#EditID").val();
    var JFDate = $("#txtFDate").val();
    var JTDate = $("#txtTDate").val();
    var IssueType = $("#HIssueType").val();

    var headAccessory = 'Accessory';
    var headColor = 'Colour';

    if (IssueType == '2') {
        headAccessory = 'Item';
        headColor = 'Brand';
    }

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
            FilterType: Filter, Type: AllSelTypeIds, Accessory: Accessory, AType: AType, Size: Size, Colour: Colour, Process: Process,
            GRNNo: '', Style: AllStyles, ComCode: JCompCode, EdtiType: EditID, Challanno: AllSelGRNNos
            , FDate: JFDate, TDate: JTDate, txtChallano: Filter, IssueType: IssueType, ItemStatus: ''
        },
        colNames: [' ', '<label id="lblChallanNO">Grn No</label>', 'Style No'
            , headAccessory, 'Type', 'Size', headColor, 'Process', 'Issue Qty'
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Check_Box', index: 'Check_Box', editable: false, width: 25, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Accessory', index: 'Accessory', align: 'left', width: 140 },
                    { name: 'AType', index: 'AType', align: 'left', width: 80 },
                    { name: 'Size', index: 'Size', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 100 },
                    { name: 'Process', index: 'Process', align: 'left', width: 40 },
                    { name: 'BalanceQty', index: 'BalanceQty', align: 'right', width: 40 },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 45, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'AccessoryId', index: 'AccessoryId', hidden: true },
                    { name: 'TypeId', index: 'TypeId', hidden: true },
                    { name: 'SizeId', index: 'SizeId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'UOM', index: 'UOM', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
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
                    { name: 'ChallanNo', index: 'ChallanNo', align: 'Left', width: 60, hidden: true },
                    { name: 'UniqueData', index: 'UniqueData', align: 'Left', width: 60, hidden: true },

        ],
        pager: '#GrdBalItempagingEdit',
        height: 300,
        width: 820,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var IssueType = $("#HIssueType").val();
            if (IssueType == 2) {
                jQuery("#GrdBalItemEdit").jqGrid('hideCol', "STYLENO");
                jQuery("#GrdBalItemEdit").jqGrid('hideCol', "Process");
            }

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
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="radio" id="ckb' + options.rowId + '" onclick="checkBoxrow(' + options.rowId + ',this)" class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
}
function checkBoxrow(id) {
    //CheckValueCalclulate(id);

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
            var Challanno = $('#GrdBalItemEdit').jqGrid('getCell', CurrRow, 'ChallanNo')
            //AllChallanno += Challanno + ',';
        }
        $("#HAllChallano").val(Challanno)
    }
}
function BindMainGridEdt() {

    var AllSelTypeIds = 0;
    var Accessory = 0;
    var AType = 0;
    var Size = 0;
    var Colour = 0;
    var Process = 0;
    var AllSelGRNNos = $("#HAllChallano").val();
    var AllStyles = 0;
    var JCompCode = $("#HCompcode").val();
    var EditID = $("#EditID").val();

    var JFDate = "";
    var JTDate = "";

    var IssueType = $("#HIssueType").val();
    var headAccessory = 'Accessory'; var headColor = 'Colour';
    if (IssueType == '2') {
        headAccessory = 'Item';
        headColor = 'Brand';
    }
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
            FilterType: 0, Type: AllSelTypeIds, Accessory: Accessory, AType: AType, Size: Size, Colour: Colour, Process: Process,
            GRNNo: AllSelGRNNos, Style: AllStyles, ComCode: JCompCode, EdtiType: EditID, Challanno: AllSelGRNNos, FDate: JFDate
            , TDate: JTDate, txtChallano: 0, IssueType: IssueType, ItemStatus: ''
        },
        colNames: ['<label id="lblChallanNO">Challan No</label>', 'Style No', headAccessory, 'Type', 'Size', headColor, 'Process', 'Issue Qty', ''
            , 'Remarks', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

                    { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Accessory', index: 'Accessory', align: 'left', width: 140 },
                    { name: 'AType', index: 'AType', align: 'left', width: 80 },
                    { name: 'Size', index: 'Size', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 100 },
                    { name: 'Process', index: 'Process', align: 'left', width: 40 },
                    { name: 'BalanceQty', index: 'BalanceQty', align: 'right', width: 40 },
                    { name: 'IssueQty', index: 'IssueQty', align: 'right', width: 45, formatter: TxtIssueQtyEdit },
                    { name: 'ItemWiseRemarks', index: 'ItemWiseRemarks', align: 'right', width: 60, formatter: TxtItemwiseRemark },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 45, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', hidden: true },
                    { name: 'AccessoryId', index: 'AccessoryId', hidden: true },
                    { name: 'TypeId', index: 'TypeId', hidden: true },
                    { name: 'SizeId', index: 'SizeId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'StyleId', index: 'StyleId', hidden: true },
                    { name: 'GRN_ID', index: 'GRN_ID', hidden: true },
                    { name: 'UOM', index: 'UOM', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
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
                    { name: 'HBalanceQty', jsonmap: "BalanceQty", index: 'HBalanceQty', hidden: true },
                    { name: 'UniqueData', index: 'UniqueData', hidden: true },
                         //{ name: 'Delete', index: 'Delete', align: 'right', width: 45, formatter: LnkDelete },

        ],
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var IssueType = $("#HIssueType").val();
            if (IssueType == 2) {
                jQuery("#GrdIssueChallan").jqGrid('hideCol', "STYLENO");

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
function TxtIssueQtyEdit(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtIssueQtyEdit-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakupEdit(' + options.rowId + ');" value="0"> </input> ';
}
function OpenrackBinBreakupEdit(GridRow_Id) {

    $('#TblRackBin').find("tr:gt(0)").remove();
    $("#DialogRackBin").data("CurrRowId", GridRow_Id)
    var CurrQty = $("#TxtIssueQtyEdit-" + GridRow_Id).val();
    var BalQty = $("#GrdIssueChallan").jqGrid('getCell', GridRow_Id, 'BalanceQty');

    //  var CurrQty = $("#AIssueQtyEdit-" + GridRow_Id).text();

    var BalQty = $("#GrdIssueChallan").jqGrid('getCell', GridRow_Id, 'BalanceQty');
    var GRN_ID = $("#GrdIssueChallan").jqGrid('getCell', GridRow_Id, 'ROW_ID');

    var TCurrQty = parseFloat(CurrQty).toFixed(2);
    var TBalQty = parseFloat(BalQty).toFixed(2);

    if (TCurrQty - TBalQty > 0) {
        // if (parseFloat(CurrQty) > parseFloat(BalQty)) {
        alert("Can't enter more than Bal.Qty " + BalQty)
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

    var IssueId = 0;

    var RowWiseReackBin = $("#GrdIssueChallan").jqGrid('getCell', CurrRow, 'HAllRackBin');
    var ReckBin = RowWiseReackBin.split('@');

    //if (ReckBin.length == 1)
    //     AppendRowOnRackBin(1, '', '', '', '', '');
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
        //if (RowWiseReackBin == "")
        //    AppendRowOnRackBinEdit(1, 0, 0, 0, 0, CurrQty, CurrQty, 0, 0, 0);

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
            ActualQty = AllFields[4];
            IssueId = AllFields[7];
            //  ActualQty = AllBalQty[j - 1];
            AppendRowOnRackBinEdit(j, RackNo, BinNo, BaleNo, Status, RecQty, ActualQty, GRNID, OldGRNID, IssueId);
        }
    } else {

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
            RecQty = AllFields[4];
            OldGRNID = AllFields[6];
            AppendRowOnRackBinEdit(I, RackNo, BinNo, BaleNo, Status, RecQty, ActualQty, GRNID, OldGRNID);

        }
    }
    $('#DialogRackBin').dialog('open');
    //$('#DialogRackBin').dialog('open').prev(".ui-dialog-titlebar-close").css("display", "none");


}
function AppendRowOnRackBinEdit(Row_Id, Rack, Bin, BaleNo, Status, Qty, ActualQty, GRNID, OldGRNID, IssueId) {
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
    recRow += '<label id="LblRecvdQty' + Row_Id + '" class="PopLabel" style="text-align:right">' + Qty + '</label> <input id="HIssueId' + Row_Id + '" type="hidden" value="' + IssueId + '"/>'
    recRow += '</td>';
    recRow += '<td style="text-align:right;width: 11%"><input id="HGID' + Row_Id + '" type="hidden" value="' + GRNID + '"/><input id="OldGRNID' + Row_Id + '" type="hidden" value="' + OldGRNID + '"/>';
    recRow += '<input type="text" id="txtIssueQty' + Row_Id + '" style="width:50px;text-align:right" onblur="RackbinEdit(' + Row_Id + ');" onkeypress="return restrictInput(this, event, integerOnly);" value="' + mActualQty + '" ></input>';
    recRow += '</td>';
    recRow += '</tr>';
    jQuery('#TblRackBin').append(recRow);

}
function BindEditChallaNO() {

    var JCompCode = $("#HCompcode").val();
    var EditID = $("#EditID").val();

    var JFDate = $("#txtFDate").val();
    var JTDate = $("#txtTDate").val();
    var IssueType = $("#HIssueType").val();
    $('#DDLMGRN_noEdit').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindChallNOEdit",

        contentType: "application/json; charset=utf-8",
        data: { EdtiType: JSON.stringify(EditID), compCode: JSON.stringify(JCompCode), FDate: JSON.stringify(JFDate), TDate: JSON.stringify(JTDate), IssueType: JSON.stringify(IssueType) },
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
}//////
function HolidayFrom() {
    var txtFDate = $("#txtFDate").val();

    $.ajax({
        type: 'POST',
        url: URL + "/Holiday",
        data: "{CDate:" + JSON.stringify(txtFDate) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var nextDate = "";
            var Ince = 3;

            if (response.d == "1") {
                $('#txtFDate').datepicker({
                    dateFormat: 'dd-M-yy',
                    autoOpen: false,
                }).datepicker("setDate", "-3D");

                var date = new Date($("#txtFDate").datepicker("getDate"));
                date.setDate(date.getDate() + 1)
                if (response.d == 1) {
                    txtFDate = $("#txtFDate").val();
                    HolidayFromAgain(txtFDate, Ince)
                } else {
                    nextDate = $.datepicker.formatDate('dd M yy', date)
                    HolidayFromAgain(nextDate, Ince)
                }
            } else {
                HolidayFromAgain(txtFDate, Ince)
            }
        }
    });
}
function HolidayFromAgain(nextDate, Ince) {
    $.ajax({
        type: 'POST',
        url: URL + "/Holiday",
        data: "{CDate:" + JSON.stringify(nextDate) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var nextDate = "";
            if (response.d == "1") {
                $('#txtFDate').datepicker({
                    dateFormat: 'dd-M-yy',
                    autoOpen: false,
                }).datepicker("setDate", "-4D");
            }
        }
    });
}
function RackbinAdd(id) {
    var LessValue = 0;

    //var ConRecQty = $("#LblRecvdQty" + id).text();

    var TotalQty = $("#TotalQty").text();

    var GridRow_Id = $("#DialogRackBin").data("CurrRowId");

    var AddEdit = $("#EditID").val();
    var ConRecQty = 0;

    if (AddEdit == 0)
        ConRecQty = $('#GrdIssueChallan').jqGrid('getCell', GridRow_Id, 'BalanceQty');
    else
        ConRecQty = $('#GrdBalItem').jqGrid('getCell', GridRow_Id, 'BalanceQty');

    var GRN_ID = $("#GRNID").val();
    var idDetails = jQuery("#GrdBalItem").getDataIDs();
    var rowCount = $('#TblRackBin tr').length;
    var AllRackBin = "";
    var RackRow = 1;
    var TotRaKQty = 0;

    var CInsertQty = $("#txtIssueQty" + id).val();
    var RecRacktQty = $("#LblRecvdQty" + id).text();

    if (parseFloat(RecRacktQty) < parseFloat(CInsertQty)) {
        alert("Can't enter more than Bal.Qty: " + RecRacktQty)
        $("#txtIssueQty" + id).val(0);

        return;
    }

    for (var j = 2; j <= rowCount; j++) {

        var RecQty = $("#txtIssueQty" + RackRow).val();
        TotRaKQty += parseFloat(RecQty);
        RackRow += 1;
    }
    // $("#TotalQty").text(TotRaKQty);
    CalBreackRackBinc(id);

    if (parseFloat(TotRaKQty) > parseFloat(TotalQty)) {
        alert("Can't enter more than Bal.Qty: " + TotalQty)
        $("#txtIssueQty" + id).val(0);
        for (var j = 2; j <= rowCount; j++) {

            var RecQty = $("#txtIssueQty" + RackRow).val();
            TotRaKQty += parseFloat(RecQty);
            RackRow += 1;
        }
        // $("#TotalQty").text(TotRaKQty);
        CalBreackRackBinc(id);

        return;

    }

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
            $("#GrdBalItem").jqGrid('setCell', CurrRow, 'HAllRackBin', AllRackBin);
            $("#GrdBalItem").jqGrid('setCell', CurrRow, 'HChek', 1);
            $("#GrdIssueChallan").jqGrid('setCell', CurrRow, 'HChek', 1);
        }
    }

}
function LnkDelete(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0);" id="Adelete-' + options.rowId + '" onclick="DeleteCurrentRow(' + options.rowId + ');">Delete</a>';
}
function TxtItemwiseRemark(cellvalue, options, rowObject) {
    return '<input type="text" id="txtRemark-' + options.rowId + '" style="width:80px;font-family:callibery;text-transform: uppercase;"/>';
}
function TxtRate(cellvalue, options, rowObject) {
    var strRate = "";
    strRate = '<input type="text" id="TxtRate-' + options.rowId + '" value=' + rowObject.Rate + '';
    strRate += ' onkeyup="OnRateChange(' + options.rowId + ');"';
    strRate += ' onkeypress="return restrictInput(this, event, integerOnly);"  style="width:40px;font-family:callibery;text-align:right;text-transform: uppercase;"/>';

    return strRate;
}
function DeleteCurrentRow(CurrentRowId) {
    $('#GrdIssueChallan').jqGrid('delRowData', CurrentRowId);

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
        var AccessoryId = $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AccessoryId')
        if (AccessoryId == false)
            continue;



        GridJdata[Arrindex] = {
            "Grn_no": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Grn_no')
                            , "STYLENO": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'STYLENO')
                            , "Accessory": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Accessory')
                            , "AType": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AType')
                            , "Size": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Size')
                            , "Colour": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Colour')
                            , "Process": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Process')
                            , "TotalQty": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalQty')
                            , "BuyerId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BuyerId')
                            , "AccessoryId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'AccessoryId')
                            , "TypeId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TypeId')
                            , "SizeId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SizeId')
                            , "ColourId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'ColourId')
                            , "StyleId": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'StyleId')
                            , "HAllRackBin": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HAllRackBin')
                            , "UOM": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UOM')
                            , "Import": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Import')
                            , "GRN_ID": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GRN_ID')
                            , "Key_Number": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Key_Number')
                            , "FROMBUYER": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FROMBUYER')
                            , "FROMSTYLE": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FROMSTYLE')
                            , "FromKeyNo": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'FromKeyNo')
                            , "CommbineRACKBIN": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'CommbineRACKBIN')
                            , "BalanceQty": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'BalanceQty')
                            , "Delete": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'Delete')
                            , "UniqueData": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'UniqueData')
                            , "Rate": $('#TxtRate-' + CurrRow).val()
                            , "GSTPer": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'GSTPer')
                            , "TotalValue": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TotalValue')
                            , "HSNCode": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'HSNCode')
                            , "SACCode": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'SACCode')
                            , "TCS_Value": $('#GrdIssueChallan').jqGrid('getCell', CurrRow, 'TCS_Value')
        }
        Arrindex += 1;

    }
    return GridJdata;
}
function IEAppendHallRackBin(CurrRow) {
    var AddEditCheck = $("#DialogRackBin").data("AddEdit");
    var txtIssueQty = $("#TxtIssueQty-" + CurrRow).val();
    var Addedit = $("#EditID").val();
    var RowWiseReackBin = "";
    var OldHallrackBin = $("#GrdBalItem").jqGrid('getCell', CurrRow, 'HAllRackBin');
    var BalanceQty = $("#GrdBalItem").jqGrid('getCell', CurrRow, 'BalanceQty');

    var SplitArr = OldHallrackBin.split("~");

    if (txtIssueQty != "" && txtIssueQty != "0") {

        if (txtIssueQty > BalanceQty) {
            alert('Current Qty can`t more than Balance Qty !');
            $("#TxtIssueQty-" + CurrRow).val(BalanceQty);
            return;
        }

        var Rack = SplitArr[0];
        var Binno = SplitArr[1];
        var BaleNo = SplitArr[2];
        var GrnNo = SplitArr[3];
        var GRNQty = SplitArr[4];
        var GRNID = SplitArr[5];
        var IssueQty = txtIssueQty;
        var IssueId = SplitArr[7];

        if (IssueQty != "" && IssueQty != "0") {
            if (Addedit == 0)
                RowWiseReackBin += Rack + '~' + Binno + '~' + BaleNo + '~' + GrnNo + '~' + IssueQty + '~' + GRNID + '~' + GRNQty + '~' + IssueId + '@';
            else
                RowWiseReackBin += Rack + '~' + Binno + '~' + BaleNo + '~' + GrnNo + '~' + IssueQty + '~' + GRNID + '~' + GRNQty + '~' + 0 + '@';
        }

        var HCheckBeackAddEdit = $("#HCheckBeackAddEdit").val();

        if (RowWiseReackBin != "")
            if (HCheckBeackAddEdit == 0 && AddEditCheck != 0) {
                $("#GrdIssueChallan").jqGrid('setCell', CurrRow, 'HAllRackBin', RowWiseReackBin);
            }
            else
                $("#GrdBalItem").jqGrid('setCell', CurrRow, 'HAllRackBin', RowWiseReackBin);
    }


}
function ConvertFloat(Value, Dec) {
    if (Value == "" || Value == "NaN")
        return 0;
    else
        return parseFloat(Value);
}
function ReplicateTCS(SRowNo) {
    var TCSPer = parseFloat($('#TxtTCSPer').val().trim() == '' ? '0' : $('#TxtTCSPer').val());
    var Value = 0;
    var idSummary = jQuery("#GrdIssueChallan").getDataIDs();

    if (SRowNo != 0) {

        //  TCSPer = $('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'TCSPer')
        Value = ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRowNo, 'TotalValue'), 0);
        var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);

        $('#GrdIssueChallan').jqGrid('setCell', SRowNo, 'TCS_Value', RowTCSPEr);


    }
    else {
        for (var j = 0; j < idSummary.length; j++) {
            SRow = idSummary[j];
            Value = 0;
            Value = ConvertFloat($('#GrdIssueChallan').jqGrid('getCell', SRow, 'TotalValue'), 0);
            var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);
            $('#GrdIssueChallan').jqGrid('setCell', SRow, 'TCS_Value', RowTCSPEr);


        }
    }

    var ChallanTCSPEr = 0;

    for (var j = 0; j < idSummary.length; j++) {
        var RowNo = idSummary[j];
        var TCS_Value = 0;
        if ($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TCS_Value') != '') {
            TCS_Value = parseFloat($('#GrdIssueChallan').jqGrid('getCell', RowNo, 'TCS_Value'));
        }

        ChallanTCSPEr += TCS_Value;

    }

    $('#TxtTotalTCS').val(ChallanTCSPEr.toFixed(3));


}
function OnRateChange(RowNo) {
    CalculateGSTValue(RowNo);
    ReplicateTCS(RowNo);

}