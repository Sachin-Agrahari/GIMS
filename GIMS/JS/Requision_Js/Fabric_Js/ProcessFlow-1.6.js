var URL = "ProcessFlow.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var BindProcessFlowCount = 0;
var FilterPopup = 0;
var Collapse1 = 0;
var ContentBind = 0;
var Globalsearch = 0;
$(document).ready(function () {

    $("#TxtglobalSearch").show();
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    BindReqNo(0, '');
    $("#dvReqNo").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                $("#ImgPrint").hide();
                $("#CollapseExpad2").css('width', '97%')
                $("#cb2").prop('checked', false);
                // Globalsearch = 0;
                $("#GridSummary").slideUp();
                BindGrid(item.value);
                $("#GridDetail").slideDown();
                $("#cb3").prop('checked', true);

            }
        }
    });
    $("#BtnProcessFlowClose").click(function () {
        $("#dv_FabricProcessFlow").dialog('close');
    });
    $("#BtnYarnExit").click(function () {
        $("#dv_YarnComposition").dialog('close');
    });
    $("#BtnYarnSave").click(function () {
        var idDetails = jQuery("#tblYarnComposition").getDataIDs();
        var RowString = '';
        var CurDialogRowNo = $("#dv_YarnComposition").data('CurrRow');
        //$('#tblProcessFlow').jqGrid('setCell', CurDialogRowNo, 'YarnDetail', RowString);


        var ProcessFlow_Process = $("#DDLProcess-" + CurDialogRowNo).jqxComboBox('val');
        var Key_Number = $('#DDlProcessFlowKey_number').find('option:selected').text();

        for (var i = 0; i < idDetails.length; i++) {
            var CurrRowNo = idDetails[i];

            //    var Key_Number = $('#tblYarnComposition').jqGrid('getCell', CurrRowNo, 'Key_Number');
            var ProcessCode = $('#tblYarnComposition').jqGrid('getCell', CurrRowNo, 'ProcessCode');
            var Req_No = $('#tblYarnComposition').jqGrid('getCell', CurrRowNo, 'Req_No');
            var Req_Fabric = $('#tblYarnComposition').jqGrid('getCell', CurrRowNo, 'Req_Fabric');
            var Req_Print = $('#tblYarnComposition').jqGrid('getCell', CurrRowNo, 'Req_Print');
            var Req_Colour = $('#tblYarnComposition').jqGrid('getCell', CurrRowNo, 'Req_Colour');
            var Req_Quality = $('#tblYarnComposition').jqGrid('getCell', CurrRowNo, 'Req_Quality');
            var Fabric = $("#DDLYarnFabric-" + CurrRowNo).jqxComboBox('val'); // $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Fabric');
            var Print = $("#DDLYarnPrint-" + CurrRowNo).jqxComboBox('val'); //$('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Print');
            var Colour = $("#DDLYarnColour-" + CurrRowNo).jqxComboBox('val'); //$('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Colour');
            var Quality = $("#DDLYarnQuality-" + CurrRowNo).jqxComboBox('val'); //$('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Quality');

            var Yarn_per = $('#TxtYarnPer-' + CurrRowNo).val();
            var Cost = $('#TxtYarnRate-' + CurrRowNo).val();
            var Process = $("#DDLYarnProcess-" + CurrRowNo).jqxComboBox('val'); //$('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Process');
            //  var ProcessFlow_Process = $('#tblYarnComposition').jqGrid('getCell', CurrRowNo, 'ProcessFlow_Process');





            var UsedbyVendor = ($("#ChkUsedbyVendor-" + CurrRowNo).prop('checked') == true ? 'Y' : 'N');

            if (Fabric == "0" || Fabric == "") {
                continue;
            }
            else {
                if (Yarn_per == "0" || Yarn_per == "") {
                    alert('Yarn(%) can`t be blank or zero !');
                    return;
                }
                if (Cost == "0" || Cost == "") {
                    alert('Rate(Approx) can`t be blank or zero !');
                    return;
                }
            }

            if (i != 0) {
                RowString += '@';
            }


            RowString += Key_Number + '~' + ProcessCode + '~' + Req_No + '~' + Req_Fabric + '~' + Req_Print + '~' + Req_Colour + '~' + Req_Quality + '~' + Fabric + '~' + Print + '~';
            RowString += Colour + '~' + Quality + '~' + Yarn_per + '~' + Cost + '~' + Process + '~' + ProcessFlow_Process + '~' + UsedbyVendor;


        }



        $('#tblProcessFlow').jqGrid('setCell', CurDialogRowNo, 'YarnDetail', RowString);
        $("#dv_YarnComposition").dialog('close');

    });
    $("#DDlProcessTemplateName").change(function () {
        ReplicateProcessFlowByTemplate(0);
    });
    $("#BtnAddMore").click(function () {
        ReplicateProcessFlowByTemplate(1);
    });
    $("#BtnAddYarnMore").click(function () {
        AddMoreYarnComposition();
    });
    $("#BtnProcessFlowSave").click(function () {
        //  $("#BtnProcessFlowSave").hide();
        if (ValidateProcessFlow() == false)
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
                    $("#BtnProcessFlowSave").hide();
                    SaveRecord();
                },
                "Cancel": function () {
                    $('#DvConfirm').dialog("close");
                    return false;
                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });
    $("#BTnFinalSave").click(function () {

        var GridJdataRequisition = GetdataRequision();
        if (GridJdataRequisition.length <= 0) {
            alert('No record to save Please select at least one record !');
            $("#BTnFinalSave").show();
            return;
        }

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
                    SaveRequisitionRecord();
                },
                "Cancel": function () {
                    $('#DvConfirm').dialog("close");
                    return false;
                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });
    $("#BtnAddMode").click(function () {
        location.reload();
    });
    $("#BtnPrintReport").click(function () {
        //PrintReport();
        var ReqType = $("#DvReportDialog").data('ReqType');
        if (ReqType != 'Yarn')
            CheckRequisitionLock();
        else
            PrintReport();
    });
    $("#BtnProcessFlowPrint").click(function () {
        ProcessFlowPrintReport();
    });
    $("#BtnReqRemarkQuit").click(function () {
        $("#DVReqRemarks").dialog('close');
    });
    $("#BtnReqRemarkSave").click(function () {
        SaveReqRemarks();
    });
    $("#dropdownlistContentdvReqNo input").keyup(function (e) {
        var TextValue = $(this).val();
        if (e.which == 13) {

            $("#GridSummary").slideUp();
            $("#ImgPrint").hide();
            $("#CollapseExpad2").css('width', '97%')

            $('#tblReqGrid').jqGrid('GridUnload');
            BindGrid(TextValue);
            BindRequisitionSummary('', TextValue.trim(), '');

            $("#GridDetail").slideDown();
            $("#cb3").prop('checked', true);
        }

    });
    $("#CollapseExpad1").click(function () {
        if ($("#cb1").prop('checked') == true) {
            $("#FilterArea").slideUp();
        }
        else
            $("#FilterArea").slideDown();
    });
    $("#CollapseExpad2").click(function () {

        if ($("#cb2").prop('checked') == true) {//|| Globalsearch == 1
            $("#GridSummary").slideUp();
            $("#ImgPrint").hide();
            $("#CollapseExpad2").css('width', '97%');
            // Globalsearch = 0;
        }
        else {
            $("#CollapseExpad2").css('width', '95%');
            $("#ImgPrint").show();
            var Req_No = $("#dropdownlistContentdvReqNo input").val();
            var StyleId = $("#dvStyle").jqxComboBox('val');

            //  if (Req_No != '') {
            BindRequisitionSummary(Req_No.trim(), StyleId, '');
            $("#GridSummary").slideDown();
            //  }
        }
    });
    $("#CollapseExpad3").click(function () {

        if ($("#cb3").prop('checked') == true) {
            $("#GridDetail").slideUp();
        }
        else
            $("#GridDetail").slideDown();

    });
    $("#dvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindStyle(item.value);
                $("#dvStyle").jqxComboBox({ disabled: false });

            }
        }
    });
    $("#dvStyle").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                var BuyerId = $("#dvBuyer").jqxComboBox('val');
                BindKeyNo(BuyerId, item.value);
                $("#dvKeyNo").jqxComboBox({ disabled: false });
            }
        }
    });

    $("#dvKeyNo").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                $("#ImgPrint").hide();
                $("#CollapseExpad2").css('width', '97%');
                var StyleId = $("#dvStyle").jqxComboBox('val');
                BindReqNo(StyleId, item.value);
            }
        }
    });

    $("#dropdownlistWrapperdvStyle input").keyup(function (e) {
        var TextValue = $(this).val();
        if (TextValue == "") {
            BindReqNo(0, '');
        }
    });
    $("#ImgPrint").click(function () {
        PrintSummary();
    });


});
function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, PurchaseType
        , UserId, MatType, compname, CompanyUnit, Style, KeyNo) {

    $("#HMatType").val(MatType);
    $("#HMode").val(0);
    $("#HCompanyName").val(compname);
    $("#HCompanyUnit").val(CompanyUnit);
    $("#HCompcode").val(LoginCompCode);
    $("#HCompName").val(LoginCompname);
    $("#HUserName").val(LoginUserName);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HSoftUser").val(SoftUserName);
    $("#HUserId").val(UserId);

    BindBuyer();
    BindStyle(0);

    $("#dvStyle").jqxComboBox({ disabled: true });
    $("#dvKeyNo").jqxComboBox({ width: 150, disabled: true, placeHolder: 'KeyNo ...' });

    if (KeyNo != '')
        GlobalMasterSearchByStyle(Style, KeyNo)
}

function GenerateReqNo() {
    var CompCode = $("#HCompcode").val();
    var SelProcess = $("#DDLFabricType").find('option:selected').text();
    var SelPurchaseType = $("#DDLPurchaseType").find('option:selected').val();
    var MatType = $("#HMatType").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/GenerateReqNo",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode), PurchaseType: JSON.stringify(SelPurchaseType), process: JSON.stringify(SelProcess), MatType: JSON.stringify(MatType) },
        dataType: "json",
        success: function (response) {
            $('#LblReqno').text(response.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReqNo(StyleId, KeyNo) {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReqNo",
        contentType: "application/json; charset=utf-8",
        data: { StyleId: JSON.stringify(StyleId), KeyNo: JSON.stringify(KeyNo) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvReqNo").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataValue", width: 170, height: 25, placeHolder: 'Req# ...', });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function ChangeProcessType(id) {
    var CheckProcessType = $('#tblReqGrid').jqGrid('getCell', id, 'CheckProcessType');
    var t = $("#ddlProcessType-" + id).find("option:selected").val();
    if (CheckProcessType != t && CheckProcessType == "Without-Fab")
        $("#ChkreqSelect-" + id).prop('checked', 'checked');
    else
        $("#ChkreqSelect-" + id).prop('checked', false);

    if (t == "Without-Fab")
        BindProcess(id, 0);
    else {
        BindProcess(id, 1)
        var Process = $('#tblReqGrid').jqGrid('getCell', id, 'Process');
        $("#ddlProcessCode-" + id).val(Process).find('option:selected');
    }
}
function BindProcess(id, Type) {
    $("#ddlProcessCode-" + id).empty();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindProcess",
        contentType: "application/json; charset=utf-8",
        data: { Search: '', IDVal: '', BindType: 1 },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            if (Type == 0)
                sou = "";
            //$("#ddlProcessCode-" + id).jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataValue", width: 60, height: 25 });

            $.each(sou, function () {
                $("#ddlProcessCode-" + id).append(" <option value='" + this.DataValue + "'> " + this.DataValue + "</option>");//.text(this.Ord_rate);
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGrid(Req_No) {
    $('#tblReqGrid').jqGrid('GridUnload');
    $("#tblReqGrid").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            BindType: 1, Req_No: Req_No, KeyNo: "", FabricID: 0, PrintID: 0, ColorID: 0, QualityID: 0, Process: ""
        },
        colNames: ['', 'Premises', 'Req No', 'Req Date', 'Buyer', 'Style', 'Item', 'Process', 'Requisition<br/> Qty', 'UOM', 'Cuttable <br/>Width<br/>Required'
            , 'Available<br/> Width', 'Comments', 'Process <br/>Type', 'Process  <br/>Code', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Select', index: 'Select', align: 'Left', width: 20, formatter: ChkSelect },
                    { name: 'PREMISES', index: 'PREMISES', align: 'Left', width: 80 },
                    { name: 'Req_no', index: 'Req_no', align: 'Left', width: 70 },
                    { name: 'Req_date', index: 'Req_date', align: 'Left', width: 70 },
                    { name: 'Buyer', index: 'Buyer', align: 'Left', width: 120 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 100 },
                    { name: 'Item', index: 'Item', align: 'Left', width: 150 },
                    { name: 'Process', index: 'Process', align: 'Left', width: 60 },
                    { name: 'Ordered_Qty', index: 'Ordered_Qty', align: 'right', width: 70 },
                    { name: 'UNITS', index: 'UNITS', align: 'Left', width: 40 },
                    { name: 'Fin_Width', index: 'Fin_Width', align: 'right', width: 60 },
                    { name: 'Acp_Width', index: 'Acp_Width', align: 'right', width: 55 },
                    { name: 'Acp_Width_Comments', index: 'Acp_Width_Comments', align: 'Left', width: 70 },
                    { name: 'ProcessType', index: 'ProcessType', align: 'Left', width: 80, formatter: ProcessType },
                    { name: 'ProcessCode', index: 'ProcessCode', align: 'Left', width: 80, formatter: ProcessCode },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 55, hidden: true },
                    { name: 'FabID', index: 'FabID', align: 'right', width: 55, hidden: true },
                    { name: 'PrintID', index: 'PrintID', align: 'right', width: 55, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 55, hidden: true },
                    { name: 'QualityID', index: 'QualityID', align: 'right', width: 55, hidden: true },
                    { name: 'StyleID', index: 'StyleID', align: 'right', width: 55, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'right', width: 55, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 55, hidden: true },
                    { name: 'ProcessWF', index: 'ProcessWF', align: 'right', width: 55, hidden: true },
                    { name: 'MainProcess', index: 'MainProcess', align: 'right', width: 55, hidden: true },
                    { name: 'CheckProcessType', index: 'CheckProcessType', jsonmap: 'ProcessType', align: 'right', width: 55, hidden: true },
                    { name: 'Compcode', index: 'Compcode', align: 'right', width: 55, hidden: true },
        ],

        rowNum: 50,
        height: 210,
        width: 1100,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {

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
}
function ChkSelect(cellvalue, options, rowObject) {
    var ob = ' <input type="checkbox" id="ChkreqSelect-' + options.rowId + '" > ';
    return ob;
}
function ProcessType(cellvalue, options, rowObject) {
    var ob = ' <select id="ddlProcessType-' + options.rowId + '" onchange="ChangeProcessType(' + options.rowId + ')" > ';
    if (rowObject.ProcessType == 'With-Fab') {
        ob += ' <option value="Without-Fab">Without-Fab</option> ';
        ob += ' <option value="With-Fab" selected="selected" >With-Fab</option> ';

    }
    else {
        ob += ' <option value="Without-Fab" selected="selected">Without-Fab</option> ';
        ob += ' <option value="With-Fab"  >With-Fab</option> ';
    }
    ob += ' </select>';
    return ob;
}
function ProcessCode(cellvalue, options, rowObject) {
    //var ob = ' <div id="ddlProcessCode-' + options.rowId + '" Class="BProcess"> ';
    //ob += ' </div>';

    var ob = ' <select id="ddlProcessCode-' + options.rowId + '"  onclick="OpenFabricProcessFlow(' + options.rowId + ');" style="width:100%;height:20px;">';
    if (rowObject.ProcessType == 'With-Fab')
        ob += ' <option value=' + rowObject.Process + ' selected="selected" >' + rowObject.Process + '</option> ';
    else
        ob += ' <option value=' + rowObject.ProcessCode + ' selected="selected" >' + rowObject.ProcessCode + ' </option> ';

    ob += ' </select>';

    //   $("#ddlProcessCode-" + options.rowId).append(" <option value='" + rowObject.Process + "'> " + rowObject.Process + "</option>");

    return ob;
}
function OpenFabricProcessFlow(CurrRowNo) {

    var t = $("#ddlProcessType-" + CurrRowNo).find("option:selected").val();
    if (t != "Without-Fab") {
        $("#ChkreqSelect-" + CurrRowNo).prop('checked', 'checked');
        var Codelen = $("#ddlProcessCode-" + CurrRowNo).find('option').length;
        if (Codelen < 2)
            BindProcess(CurrRowNo, 1);

        return;
    }

    var Req_No = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Req_no');
    var Key_Number = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Key_Number');
    var FabID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'FabID');
    var PrintID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'PrintID');
    var ColourID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'ColourID');
    var QualityID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'QualityID');
    var Process = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Process');
    BindProcessFlowCount = 0;

    BindFlowTemplateName(Req_No);

    BindProcessFlowGrid(Req_No, Key_Number, FabID, PrintID, ColourID, QualityID, Process, CurrRowNo);

}

function BindProcessFlowGrid(Req_No, KeyNo, FabricID, PrintID, ColorID, QualityID, Process, CurrRowNo) {


    $('#tblProcessFlow').jqGrid('GridUnload');
    $("#tblProcessFlow").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            BindType: 2, Req_No: Req_No, KeyNo: KeyNo, FabricID: FabricID, PrintID: PrintID, ColorID: ColorID, QualityID: QualityID, Process: Process
        },
        colNames: ['Process', 'Process Type', 'Print', 'Colour', 'Cuttable <br/> Width', 'Finish <br/> Width', 'Req.<br/> Qty', 'Wastage'
            , 'Total<br/> Required <br/>Qty', 'Requisition<br/> Already<br/>Raised', 'Generate<br/>Req.', 'Current<br/>Requisition<br/>Qty', '', 'Req No.'
            , 'Po From', 'Reqd<br/>Days', 'Rate<br/>(Approx)', 'Item', '', '', '', '', '', '', '', '', '', '', '', '', 'Req.Remarks'],
        colModel: [
                    { name: 'Process', index: 'Process', align: 'Left', width: 110, formatter: DDLProcess },
                    { name: 'Fab_Type', index: 'Fab_Type', align: 'Left', width: 100, formatter: DDLProcessType },
                    { name: 'Print', index: 'Print', align: 'Left', width: 140, formatter: DDLPrint },
                    { name: 'Colour', index: 'Colour', align: 'Left', width: 140, formatter: DDLColour },
                    { name: 'Width', index: 'Width', align: 'center', width: 30, formatter: TxtCutWidth },
                    { name: 'Fin_Width', index: 'Fin_Width', align: 'right', width: 30, formatter: TxtFinishWidth },
                    { name: 'Req_Qty', index: 'Req_Qty', align: 'right', width: 50 },
                    { name: 'Wastage', index: 'Wastage', align: 'right', width: 40, formatter: TxtWastage },
                    { name: 'Total_Qty', index: 'Total_Qty', align: 'right', width: 65 },
                    { name: 'requisitionAlready', index: 'requisitionAlready', align: 'right', width: 80 },
                    { name: 'GenerateReq', index: 'GenerateReq', align: 'center', width: 30, formatter: TxtGenerateReq },
                    { name: 'CurrentReq', index: 'CurrentReq', align: 'center', width: 60, formatter: TxtCurrentReq },
                    { name: 'New_Req_no', index: 'New_Req_no', align: 'Left', width: 10, hidden: true },
                    { name: 'New_Req_noShow', index: 'New_Req_noShow', jsonmap: 'New_Req_no', align: 'Left', width: 85, formatter: AnchNewReq },
                    { name: 'PoFrom', index: 'PoFrom', align: 'Left', width: 130, formatter: DDLPOFrom },
                    { name: 'ReqdDays', index: 'ReqdDays', align: 'right', width: 50, formatter: TxtReqdDays },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 50, formatter: TxtRate },
                    { name: 'Item', index: 'Item', align: 'Left', width: 40, formatter: LnkItem },
                    { name: 'Processval', index: 'Processval', jsonmap: 'Process', hidden: true },
                    { name: 'Fab_Typeval', index: 'Fab_Typeval', jsonmap: 'Fab_Type', hidden: true },
                    { name: 'PrintId', index: 'PrintId', hidden: true },
                    { name: 'ColourId', index: 'ColourId', hidden: true },
                    { name: 'QualityId', index: 'QualityId', hidden: true },
                    { name: 'PoFromval', index: 'PoFromval', jsonmap: 'PoFrom', hidden: true },
                    { name: 'OldReqNo', index: 'OldReqNo', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'FabId', index: 'FabId', hidden: true },
                    { name: 'YarnDetail', index: 'YarnDetail', hidden: true },
                    { name: 'ProcessCode', index: 'ProcessCode', hidden: true },
                    { name: 'PORowWiseQty', index: 'PORowWiseQty', hidden: true },
                    { name: 'Req_Remarks', index: 'Req_Remarks', align: 'Left', width: 50, formatter: LnkReq_Remarks },


        ],

        rowNum: 50,
        height: 210,
        width: 1100,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {
            var idDetails = jQuery("#tblProcessFlow").getDataIDs();

            var UNITS = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'UNITS');

            var ItemName = (UNITS == 'KGS' ? 'Yarn' : 'Fabric');

            if (BindProcessFlowCount == 0) {
                $("#dv_FabricProcessFlow").data('ProcessFlowCurrRow', CurrRowNo);

                $("#DDlProcessFlowKey_number").html('');
                $("#DDlProcessFlowKey_number").append($("<option selected='selected'></option>").attr("value", KeyNo).text(KeyNo));

                $("#dv_FabricProcessFlow").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: true,
                    resizable: false,
                    width: 1130,
                    height: 400,
                    position: ['center', 'center'],
                    title: 'Fabric Process Flow',
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


            }

            if (idDetails.length > 0) {
                //$(".CProcess").jqxComboBox('destroy');
                //  BindFlowProcess();             
                //  BindFlowPrint();
                //  BindFlowColour();
                BindFlowPOFrom();

            }

            $("#DDlProcessTemplateName").prop('disabled', false);
            $("#DDlProcessFlowKey_number").prop('disabled', false);


            for (var j = 0; j < idDetails.length; j++) {
                var ids = idDetails[j];
                var Processval = $('#tblProcessFlow').jqGrid('getCell', ids, 'Processval');
                var Fab_Typeval = $('#tblProcessFlow').jqGrid('getCell', ids, 'Fab_Typeval');
                var PrintId = $('#tblProcessFlow').jqGrid('getCell', ids, 'PrintId');
                var ColourId = $('#tblProcessFlow').jqGrid('getCell', ids, 'ColourId');
                var PoFromval = $('#tblProcessFlow').jqGrid('getCell', ids, 'PoFromval');

                BindFlowProcess("#DDLProcess", ids, Processval);

                $("#DDLProcess-" + ids).jqxComboBox('val', Processval);
                $("#DDLProcessType-" + ids + " option").filter(function () { return this.text.toUpperCase() == Fab_Typeval.toUpperCase() });

                if (Processval.toUpperCase() == "GREY") {
                    BindFlowPrint("#DDLPrint", ids, 0);
                    BindFlowColour("#DDLColour", ids, 0);
                    $("#DDLPrint-" + ids).jqxComboBox({ disabled: true });
                    $("#DDLColour-" + ids).jqxComboBox({ disabled: true });
                }
                else {
                    BindFlowPrint("#DDLPrint", ids, PrintId);
                    BindFlowColour("#DDLColour", ids, ColourId);
                    $("#DDLPrint-" + ids).jqxComboBox({ disabled: false });
                    $("#DDLColour-" + ids).jqxComboBox({ disabled: false });
                }




                //  $("#DDLPrint-" + ids).jqxComboBox('val', PrintId);
                // $("#DDLColour-" + ids).jqxComboBox('val', ColourId);
                if (UNITS == "KGS" && Processval.toUpperCase() == "GREY")
                    $("#DDLPOFrom-" + ids).jqxComboBox('selectItem', "GG239");
                else
                    $("#DDLPOFrom-" + ids).jqxComboBox('selectItem', PoFromval);

                var New_Req_no = $('#tblProcessFlow').jqGrid('getCell', ids, 'New_Req_no');
                var PORowWiseQty = $('#tblProcessFlow').jqGrid('getCell', ids, 'PORowWiseQty');

                if (PORowWiseQty > 0) {
                    $("#DDLProcess-" + ids).jqxComboBox({ disabled: true });
                    $("#DDLProcessType-" + ids).prop('disabled', true);
                    $("#DDLPrint-" + ids).jqxComboBox({ disabled: true });
                    $("#DDLColour-" + ids).jqxComboBox({ disabled: true });
                    $("#TxtCuttableWidth-" + ids).prop('disabled', true);
                    $("#TxtFinishWidth-" + ids).prop('disabled', true);
                    $("#TxtWastage-" + ids).prop('disabled', true);
                    $("#TxtGenerateReq-" + ids).prop('disabled', true);
                    $("#TxtCurrentReq-" + ids).prop('disabled', true);
                    $("#DDLPOFrom-" + ids).jqxComboBox({ disabled: true });
                    $("#TxtRate-" + ids).prop('disabled', true);

                    $("#DDlProcessTemplateName").prop('disabled', 'disabled');
                    $("#DDlProcessFlowKey_number").prop('disabled', 'disabled');

                    //  if (New_Req_no != '' && Req_No == New_Req_no) {
                    $("#BtnAddMore").prop('disabled', true);
                    $("#BtnReqRemarkSave").prop('disabled', true);
                    $("#BtnYarnSave").prop('disabled', true);
                    $("#BtnAddYarnMore").prop('disabled', true);
                    $("#BtnProcessFlowSave").prop('disabled', true);

                    // }
                }
                else {
                    if (New_Req_no != '' && Req_No == New_Req_no) {
                        $("#BtnAddMore").prop('disabled', false);
                        $("#BtnReqRemarkSave").prop('disabled', false);
                        $("#BtnYarnSave").prop('disabled', false);
                        $("#BtnAddYarnMore").prop('disabled', false);
                        $("#BtnProcessFlowSave").prop('disabled', false);
                    }
                }

                //if (New_Req_no != '' && Req_No != New_Req_no) {
                //    $("#DDlProcessTemplateName").prop('disabled', 'disabled');
                //    $("#DDlProcessFlowKey_number").prop('disabled', 'disabled');
                //}

                var ProcessCode = $('#tblProcessFlow').jqGrid('getCell', 1, 'ProcessCode').toString().trim();
                $("#DDlProcessTemplateName").val(ProcessCode).find('option:selected');


                $("#AlinkItem-" + ids).text(ItemName);
            }

            CalWastage();

            BindProcessFlowCount += 1;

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

}
function DDLProcess(cellvalue, options, rowObject) {
    //return '<select id="DDLProcess-' + options.rowId + '" style="width:100%;"  ></select>';
    return '<div id="DDLProcess-' + options.rowId + '" class="CProcess" style="width:100%;"  onselect="ChangeProcessFlow(event,' + options.rowId + ');"></div>';
}
function DDLProcessType(cellvalue, options, rowObject) {
    var s = '<select id="DDLProcessType-' + options.rowId + '" style="width:100%;"  >';
    s += '<option value="0">With-Fab</option>';
    s += '<option value="1">Without-Fab</option> </select>';
    return s;
}
function DDLPrint(cellvalue, options, rowObject) {
    return '<div id="DDLPrint-' + options.rowId + '" class="CPrint" style="width:100%;"  ></div>';
}
function DDLPOFrom(cellvalue, options, rowObject) {
    return '<div id="DDLPOFrom-' + options.rowId + '" class="CPOFrom" style="width:100%;"  ></div>';

}
function DDLColour(cellvalue, options, rowObject) {
    return '<div id="DDLColour-' + options.rowId + '" style="width:100%;" class="CColour" ></div>';
}
function TxtCutWidth(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtCuttableWidth-' + options.rowId + '" style="width:90%;text-align:right" value=' + rowObject.Width + '  onkeypress="return restrictInput(this, event, integerOnly);"   >';
}
function TxtFinishWidth(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtFinishWidth-' + options.rowId + '" style="width:90%;text-align:right" value=' + rowObject.Fin_Width + '  onkeypress="return restrictInput(this, event, integerOnly);"   >';
}
function TxtWastage(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtWastage-' + options.rowId + '" onkeyup="ChangeWastage(this.value,' + options.rowId + ')" style="width:80%;text-align:right" value=' + rowObject.Wastage + '  onkeypress="return restrictInput(this, event, integerOnly);"   >';
}
function TxtReqdDays(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtReqdDays-' + options.rowId + '" style="width:90%;text-align:right" value=' + rowObject.ReqdDays + '  onkeypress="return restrictInput(this, event, integerOnly);"   >';
}
function TxtRate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtRate-' + options.rowId + '" style="width:90%;text-align:right" value=' + rowObject.Rate + '  onkeypress="return restrictInput(this, event, integerOnly);"   >';
}
function TxtGenerateReq(cellvalue, options, rowObject) {
    if (rowObject.GenerateReq == "0" || rowObject.GenerateReq == false || rowObject.GenerateReq == 'N')
        return '<input type="checkbox" id="TxtGenerateReq-' + options.rowId + '"  style="width:20px;text-align:left"  >';
    else
        return '<input type="checkbox" id="TxtGenerateReq-' + options.rowId + '" checked="checked" style="width:20px;text-align:left"  >';

}
function LnkItem(cellvalue, options, rowObject) {
    // if (rowObject.Item == "Yarn")
    return '<a href="javascript:void(0);" id="AlinkItem-' + options.rowId + '" onclick="OpenYarnComposition(' + options.rowId + ')">' + rowObject.Item + ' </a>';
    // else
    //    return '<a href="javascript:void(0);" id="AlinkItem-' + options.rowId + '">' + rowObject.Item + ' </a>';
}
function LnkReq_Remarks(cellvalue, options, rowObject) {
    //  if (rowObject.New_Req_no != '' && typeof rowObject.New_Req_no !== null && typeof rowObject.New_Req_no === "undefined")
    return '<a href="javascript:void(0);" id="LnkReq_Remarks-' + options.rowId + '" onclick="OpenReqRemarks(' + options.rowId + ')">Remarks </a>';
}
function AnchNewReq(cellvalue, options, rowObject) {
    if (rowObject.New_Req_no != '' && rowObject.New_Req_no !== null && typeof rowObject.New_Req_no !== "undefined")
        return '<a href="javascript:void(0);" id="AlinkReqNo-' + options.rowId + '" onclick="PrintReqwise(' + options.rowId + ')">' + rowObject.New_Req_no + ' </a>';
    else
        return '<span id="AlinkReqNo-' + options.rowId + '"></span>';
}
function TxtCurrentReq(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtCurrentReq-' + options.rowId + '" value=' + rowObject.CurrentReq + ' disabled="disabled" style="width:40px;text-align:right"  onkeypress="return restrictInput(this, event, integerOnly);" >';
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
function BindFlowProcess(ObjectName, ids, IDVal) {

    var Search = "";

    var source = {
        datatype: 'json',
        cache: true,
        datafields: [
            { name: 'DataValue' },
            { name: 'DataId' }
        ],
        data: {
            Search: JSON.stringify(Search), IDVal: JSON.stringify(IDVal), BindType: 2
        },
        url: URL + '/BindProcess'
    };

    // data adapter
    var dataAdapter = new jQuery.jqx.dataAdapter(source, {
        loadServerData: function (serverdata, source, callback) {
            if (jQuery(ObjectName + "-" + ids).jqxComboBox('searchString') != undefined) {
                Search = jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
            }

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindProcess",
                contentType: "application/json; charset=utf-8",
                data: {
                    Search: JSON.stringify(Search), IDVal: JSON.stringify(IDVal), BindType: 2
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    callback({
                        records: response.d
                    });
                }
            });
        },
        formatData: function (data) {
            if (jQuery(ObjectName + "-" + ids).jqxComboBox('searchString') != undefined) {
                str = jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
                return jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
            }
        }
    });

    // comboBox
    jQuery(ObjectName + "-" + ids).jqxComboBox({
        width: 90,
        height: 22,
        dropDownWidth: 250,
        source: dataAdapter,
        //remoteAutoComplete: true,
        selectedIndex: 0,
        placeHolder: 'Process ...',
        displayMember: 'DataValue',
        valueMember: 'DataId',
        //renderer: function (index, label, value) {
        //    var item = dataAdapter.records[index];
        //    if (item != null) {
        //        var label = item.DataValue;
        //        return label;
        //    }
        //    return '';
        //},
        //renderSelectedItem: function (index, item) {
        //    var item = dataAdapter.records[index];
        //    if (item != null) {
        //        var label = item.DataValue;
        //        return label;
        //    }
        //    return '';
        //},
        //search: function (searchString) {
        //    dataAdapter.dataBind();
        //}
    });
    //dataAdapter.dataBind();

    $(ObjectName + "-" + ids).jqxComboBox('selectItem', IDVal);


}
function BindFlowPrint(ObjectName, ids, IDVal) {

    var Search = "";

    var source = {
        datatype: 'json',
        cache: true,
        datafields: [
            { name: 'DataValue' },
            { name: 'DataId' }
        ],
        data: {
            Search: JSON.stringify(Search), IDVal: JSON.stringify(IDVal)
        },
        url: URL + '/BindPrint'
    };

    // data adapter
    var dataAdapter = new jQuery.jqx.dataAdapter(source, {
        loadServerData: function (serverdata, source, callback) {
            if (jQuery(ObjectName + "-" + ids).jqxComboBox('searchString') != undefined) {
                Search = jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
            }

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPrint",
                contentType: "application/json; charset=utf-8",
                data: {
                    Search: JSON.stringify(Search), IDVal: JSON.stringify(IDVal)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    callback({
                        records: response.d
                    });
                }
            });
        },
        formatData: function (data) {
            if (jQuery(ObjectName + "-" + ids).jqxComboBox('searchString') != undefined) {
                str = jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
                return jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
            }
        }
    });

    // comboBox
    jQuery(ObjectName + "-" + ids).jqxComboBox({
        width: 120,
        height: 22,
        dropDownWidth: 250,
        source: dataAdapter,
        remoteAutoComplete: true,
        selectedIndex: 0,
        placeHolder: 'Print ...',
        displayMember: 'DataValue',
        valueMember: 'DataId',
        renderer: function (index, label, value) {
            var item = dataAdapter.records[index];
            if (item != null) {
                var label = item.DataValue;
                return label;
            }
            return '';
        },
        renderSelectedItem: function (index, item) {
            var item = dataAdapter.records[index];
            if (item != null) {
                var label = item.DataValue;
                return label;
            }
            return '';
        },
        search: function (searchString) {
            dataAdapter.dataBind();
        }
    });
    dataAdapter.dataBind();

    $(ObjectName + "-" + ids).jqxComboBox('selectItem', IDVal);

}
function BindFlowColour(ObjectName, ids, IDVal) {

    var Search = "";

    var source = {
        datatype: 'json',
        cache: true,
        datafields: [
            { name: 'DataValue' },
            { name: 'DataId' }
        ],
        data: {
            Search: JSON.stringify(Search), IDVal: JSON.stringify(IDVal)
        },
        url: URL + '/BindColour'
    };

    // data adapter
    var dataAdapter = new jQuery.jqx.dataAdapter(source, {
        loadServerData: function (serverdata, source, callback) {
            if (jQuery(ObjectName + "-" + ids).jqxComboBox('searchString') != undefined) {
                Search = jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
            }

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindColour",
                contentType: "application/json; charset=utf-8",
                data: {
                    Search: JSON.stringify(Search), IDVal: JSON.stringify(IDVal)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    callback({
                        records: response.d
                    });
                }
            });
        },
        formatData: function (data) {
            if (jQuery(ObjectName + "-" + ids).jqxComboBox('searchString') != undefined) {
                str = jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
                return jQuery(ObjectName + "-" + ids).jqxComboBox('searchString');
            }
        }
    });

    // comboBox
    jQuery(ObjectName + "-" + ids).jqxComboBox({
        width: 120,
        height: 22,
        dropDownWidth: 250,
        source: dataAdapter,
        remoteAutoComplete: true,
        selectedIndex: 0,
        placeHolder: 'Colour ...',
        displayMember: 'DataValue',
        valueMember: 'DataId',
        renderer: function (index, label, value) {
            var item = dataAdapter.records[index];
            if (item != null) {
                var label = item.DataValue;
                return label;
            }
            return '';
        },
        renderSelectedItem: function (index, item) {
            var item = dataAdapter.records[index];
            if (item != null) {
                var label = item.DataValue;
                return label;
            }
            return '';
        },
        search: function (searchString) {
            dataAdapter.dataBind();
        }
    });
    dataAdapter.dataBind();

    $(ObjectName + "-" + ids).jqxComboBox('selectItem', IDVal);



}
function BindFlowPOFrom() {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPOFrom",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $(".CPOFrom").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 100, height: 25 });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindFlowTemplateName(Req_No) {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindFlowTemplateName",
        contentType: "application/json; charset=utf-8",
        data: { Req_No: JSON.stringify(Req_No) },
        dataType: "json",
        async: false,
        success: function (response) {
            $("#DDlProcessTemplateName").html('');
            $("#DDlProcessTemplateName").append(" <option value=' '>  </option>");
            $.each(response.d, function () {
                $("#DDlProcessTemplateName").append(" <option value='" + this.DataValue + "'> " + this.DataValue + "</option>");
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function OpenYarnComposition(CurrRowNo) {

    $("#dv_YarnComposition").data('CurrRow', CurrRowNo);

    var ItemType = $("#AlinkItem-" + CurrRowNo).text();
    if (ItemType == "Fabric")
        return;

    //var Req_No = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'OldReqNo');
    //var Key_Number = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Key_Number');
    //var FabID = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'FabId');
    //var PrintID = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'PrintId');
    //var ColourID = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'ColourId');
    //var QualityID = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'QualityId');
    //var Process = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Processval');

    var MainCurrRowNo = $("#dv_FabricProcessFlow").data('ProcessFlowCurrRow');
    var Item = $('#tblReqGrid').jqGrid('getCell', MainCurrRowNo, 'Item');


    $("#LblItemdet").text(Item);

    BindYarnComposition()
    GetDataForYarnComposition(CurrRowNo);

}
function BindYarnComposition() {

    $('#tblYarnComposition').jqGrid('GridUnload');
    $("#tblYarnComposition").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Yarn(%)', 'Rate (Approx)', 'Used By Vendor', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Fabric', index: 'Fabric', align: 'Left', width: 150, formatter: DDLYarnFabric },
                    { name: 'Print', index: 'Print', align: 'Left', width: 100, formatter: DDLYarnPrint },
                    { name: 'Colour', index: 'Colour', align: 'Left', width: 100, formatter: DDLYarnColour },
                    { name: 'Quality', index: 'Quality', align: 'Left', width: 150, formatter: DDLYarnQuality },
                    { name: 'Process', index: 'Process', align: 'Left', width: 150, formatter: DDLYarnProcess },
                    { name: 'Yarn_per', index: 'Yarn_per', align: 'Left', width: 60, formatter: TxtYarnPer },
                    { name: 'Cost', index: 'Cost', align: 'Left', width: 60, formatter: TxtYarnRate },
                    { name: 'UsedbyVendor', index: 'UsedbyVendor', align: 'center', width: 60, formatter: ChkUsedbyVendor },

                    { name: 'FabricId', index: 'FabricId', jsonmap: 'Fabric', align: 'Left', width: 1, hidden: true },
                    { name: 'PrintId', index: 'PrintId', jsonmap: 'Print', align: 'Left', width: 1, hidden: true },
                    { name: 'ColourId', index: 'ColourId', jsonmap: 'Colour', align: 'Left', width: 1, hidden: true },
                    { name: 'QualityId', index: 'QualityId', jsonmap: 'Quality', align: 'Left', width: 1, hidden: true },
                    { name: 'Processval', index: 'Processval', jsonmap: 'Process', align: 'Left', width: 1, hidden: true },

                    { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 1, hidden: true },
                    { name: 'ProcessCode', index: 'ProcessCode', align: 'Left', width: 1, hidden: true },
                    { name: 'Req_No', index: 'Req_No', align: 'Left', width: 1, hidden: true },
                    { name: 'Req_Fabric', index: 'Req_Fabric', align: 'Left', width: 1, hidden: true },
                    { name: 'Req_Print', index: 'Req_Print', align: 'Left', width: 1, hidden: true },
                    { name: 'Req_Colour', index: 'Req_Colour', align: 'Left', width: 1, hidden: true },
                    { name: 'Req_Quality', index: 'Req_Quality', align: 'Left', width: 1, hidden: true },
                    { name: 'UsedbyVendorVal', index: 'UsedbyVendorVal', align: 'Left', width: 1, hidden: true },

        ],

        rowNum: 50,
        height: 280,
        width: 1100,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {


            $("#dv_YarnComposition").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                width: 1130,
                height: 420,
                position: ['center', 'center'],
                title: 'Yarn Composition',
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


            //var idDetails = jQuery("#tblYarnComposition").getDataIDs();
            //if (idDetails.length > 0) {

            //    BindYarnFabric();
            //    BindYarnPrint();
            //    BindYarnColour();
            //    BindYarnProcess();
            //}

            //for (var j = 0; j < idDetails.length; j++) {
            //    var ids = idDetails[j];
            //    var FabricId = $('#tblYarnComposition').jqGrid('getCell', ids, 'FabricId');
            //    var PrintId = $('#tblYarnComposition').jqGrid('getCell', ids, 'PrintId');
            //    var ColourId = $('#tblYarnComposition').jqGrid('getCell', ids, 'ColourId');
            //    var QualityId = $('#tblYarnComposition').jqGrid('getCell', ids, 'QualityId');
            //    var Processval = $('#tblYarnComposition').jqGrid('getCell', ids, 'Processval');

            //    $("#DDLYarnFabric-" + ids).jqxComboBox('selectItem', FabricId);
            //    $("#DDLYarnPrint-" + ids).jqxComboBox('selectItem', PrintId);
            //    $("#DDLYarnColour-" + ids).jqxComboBox('selectItem', ColourId);
            //    $("#DDLYarnQuality-" + ids).jqxComboBox('selectItem', QualityId);
            //    $("#DDLYarnProcess-" + ids).jqxComboBox('selectItem', Processval);
            //}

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
function DDLYarnFabric(cellvalue, options, rowObject) {
    return '<div id="DDLYarnFabric-' + options.rowId + '" class="CYarnFabric" style="width:100%;" onselect="BindYarnQuality(event,' + options.rowId + ');"  ></div>';
}
function DDLYarnPrint(cellvalue, options, rowObject) {
    return '<div id="DDLYarnPrint-' + options.rowId + '" class="CYarnPrint" style="width:100%;"  ></div>';
}
function DDLYarnColour(cellvalue, options, rowObject) {
    return '<div id="DDLYarnColour-' + options.rowId + '" class="CYarnColour" style="width:100%;"  ></div>';
}
function DDLYarnQuality(cellvalue, options, rowObject) {
    return '<div id="DDLYarnQuality-' + options.rowId + '" class="CYarnQuality" style="width:100%;"  ></div>';
}
function DDLYarnProcess(cellvalue, options, rowObject) {
    return '<div id="DDLYarnProcess-' + options.rowId + '" class="CYarnProcess" style="width:100%;"  ></div>';
}
function TxtYarnPer(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtYarnPer-' + options.rowId + '" style="width:90%;text-align:right" value=' + rowObject.Yarn_per + '  onkeypress="return restrictInput(this, event, integerOnly);"   >';
}
function TxtYarnRate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtYarnRate-' + options.rowId + '" style="width:90%;text-align:right" value=' + rowObject.Cost + '  onkeypress="return restrictInput(this, event, integerOnly);"   >';
}
function ChkUsedbyVendor(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ChkUsedbyVendor-' + options.rowId + '" onchange="ChangeByFromVendor(' + options.rowId + ');">';
}
function BindYarnFabric() {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindYarnFabric",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $(".CYarnFabric").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 150, height: 25, placeHolder: 'Fabric...' });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindYarnQuality(event, CurrRow) {
    var item = event.args.item;
    var Fabric = item.originalItem.DataId;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindQuality",
        contentType: "application/json; charset=utf-8",
        data: { Fabric: JSON.stringify(Fabric) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#DDLYarnQuality-" + CurrRow).jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 150, height: 25, placeHolder: 'Quality ...', });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindYarnProcess(BindType) {
    var ProcessTempname = $("#DDlProcessTemplateName").find('option:selected').val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindYarnProcess",
        contentType: "application/json; charset=utf-8",
        data: { ProcessTempname: JSON.stringify(ProcessTempname), BindType: JSON.stringify(BindType) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#DDLHideTemp").html('');
            if (BindType == 1) {
                $.each(sou, function () {
                    $("#DDLHideTemp").append(" <option value='" + this.DataId + "'> " + this.DataValue + "</option>");
                });
            }
            else {

                $(".CYarnProcess").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 150, height: 25, placeHolder: 'Process ...', });
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetDataForYarnComposition(CurrRowId) {

    var YarnDetail = $('#tblProcessFlow').jqGrid('getCell', CurrRowId, 'YarnDetail');
    var PORowWiseQty = $('#tblProcessFlow').jqGrid('getCell', CurrRowId, 'PORowWiseQty');

    var Splitdet = YarnDetail.split('@');

    var GridJdata = new Array();
    var Arrindex = 0;

    for (var j = 0; j < Splitdet.length; j++) {

        var ItemsDet = Splitdet[j].split('~');

        GridJdata[Arrindex] = {

            "Key_Number": ItemsDet[0]
            , "ProcessCode": ItemsDet[1]
            , "Req_No": ItemsDet[2]
            , "Req_Fabric": ItemsDet[3]
            , "Req_Print": ItemsDet[4]
            , "Req_Colour": ItemsDet[5]
            , "Req_Quality": ItemsDet[6]
            , "Fabric": ItemsDet[7]
            , "Print": ItemsDet[8]
            , "Colour": ItemsDet[9]
            , "Quality": ItemsDet[10]
            , "Yarn_per": ItemsDet[11]
            , "Cost": ItemsDet[12]
            , "Process": ItemsDet[13]
            , "ProcessFlow_Process": ItemsDet[14]
            , "FabricId": ItemsDet[7]
            , "PrintId": ItemsDet[8]
            , "ColourId": ItemsDet[9]
            , "QualityId": ItemsDet[10]
            , "Processval": ItemsDet[13]
            , "UsedbyVendorVal": ItemsDet[15]
        }

        Arrindex += 1;

    }

    if (Splitdet.length > 0 && YarnDetail != '') {

        jQuery("#tblYarnComposition").jqGrid("clearGridData");
        var Reccount = 0;
        var mydata = GridJdata;
        for (var i = 0; i < mydata.length; i++) {
            Reccount += 1;
            jQuery("#tblYarnComposition").jqGrid('addRowData', Reccount, mydata[i]);
        }
    }

    var idDetails = jQuery("#tblYarnComposition").getDataIDs();
    if (idDetails.length > 0) {

        BindYarnFabric();
        // BindYarnPrint();
        //  BindYarnColour();
        BindYarnProcess(0);
    }

    for (var j = 0; j < idDetails.length; j++) {
        var ids = idDetails[j];
        var FabricId = $('#tblYarnComposition').jqGrid('getCell', ids, 'FabricId');
        var PrintId = $('#tblYarnComposition').jqGrid('getCell', ids, 'PrintId');
        var ColourId = $('#tblYarnComposition').jqGrid('getCell', ids, 'ColourId');
        var QualityId = $('#tblYarnComposition').jqGrid('getCell', ids, 'QualityId');
        var Processval = $('#tblYarnComposition').jqGrid('getCell', ids, 'Processval').toUpperCase();
        var UsedbyVendorVal = $('#tblYarnComposition').jqGrid('getCell', ids, 'UsedbyVendorVal').toUpperCase();

        BindFlowPrint("#DDLYarnPrint", ids, PrintId);
        BindFlowColour("#DDLYarnColour", ids, ColourId);

        $("#DDLYarnFabric-" + ids).jqxComboBox('selectItem', FabricId);
        //   $("#DDLYarnPrint-" + ids).jqxComboBox('selectItem', PrintId);
        //  $("#DDLYarnColour-" + ids).jqxComboBox('selectItem', ColourId);
        $("#DDLYarnQuality-" + ids).jqxComboBox('selectItem', QualityId);
        $("#DDLYarnProcess-" + ids).jqxComboBox('selectItem', Processval);
        $("#ChkUsedbyVendor-" + ids).prop('checked', (UsedbyVendorVal == 'Y' ? true : false));



        if (PORowWiseQty > 0) {
            $("#tblYarnComposition").find("input,button,textarea,select,div").attr("disabled", "disabled");
            $("#DDLYarnFabric-" + ids).jqxComboBox({ disabled: true });
            $("#DDLYarnPrint-" + ids).jqxComboBox({ disabled: true });
            $("#DDLYarnColour-" + ids).jqxComboBox({ disabled: true });
            $("#DDLYarnQuality-" + ids).jqxComboBox({ disabled: true });
            $("#DDLYarnProcess-" + ids).jqxComboBox({ disabled: true });

        }

    }
}
function ReplicateProcessFlowByTemplate(BindType) {
    BindYarnProcess(1);

    var CurrRowNo = $("#dv_FabricProcessFlow").data('ProcessFlowCurrRow');

    var Req_no = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Req_no');
    var Key_Number = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Key_Number');
    var UNITS = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'UNITS');
    var FabID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'FabID');
    var PrintID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'PrintID');
    var ColourID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'ColourID');
    var QualityID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'QualityID');
    var StyleID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'StyleID');

    var Ordered_Qty = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Ordered_Qty');


    var GridJdata = new Array();
    var Arrindex = 0;

    if (BindType == 1) {
        var idDetails = jQuery("#tblProcessFlow").getDataIDs();
        for (var j = 0; j < idDetails.length - 1 ; j++) {
            var GrowId = idDetails[j];

            GridJdata[Arrindex] =
            {
                "Process": $("#DDLProcess-" + GrowId).jqxComboBox('val')
                   , "Fab_Type": $("#DDLProcessType-" + GrowId).jqxComboBox('val')
                    , "Print": $("#DDLPrint-" + GrowId).jqxComboBox('val')
                    , "Colour": $("#DDLColour-" + GrowId).jqxComboBox('val')
                    , "Width": $("#TxtCuttableWidth-" + GrowId).val()
                    , "Fin_Width": $("#TxtFinishWidth-" + GrowId).val()
                    , "Req_Qty": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'Req_Qty')
                    , "Wastage": $("#TxtWastage-" + GrowId).val()
                    , "Total_Qty": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'Wastage')
                    , "requisitionAlready": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'requisitionAlready')
                    , "GenerateReq": $('#TxtGenerateReq-' + GrowId).prop('checked')
                    , "CurrentReq": $('#TxtCurrentReq-' + GrowId).val()
                    , "New_Req_no": $('#AlinkReqNo-' + GrowId).text() //''
                    , "PoFrom": $("#DDLPOFrom-" + GrowId).jqxComboBox('val')
                    , "ReqdDays": $('#TxtReqdDays-' + GrowId).val()
                    , "Rate": $('#TxtRate-' + GrowId).val()
                    , "Item": (UNITS == 'KGS' ? 'Yarn' : 'Fabric')
                    , "Processval": $("#DDLProcess-" + GrowId).jqxComboBox('val')
                    , "Fab_Typeval": $("#DDLProcessType-" + GrowId).jqxComboBox('val')
                    , "PrintId": $("#DDLPrint-" + GrowId).jqxComboBox('val')
                    , "ColourId": $("#DDLColour-" + GrowId).jqxComboBox('val')
                    , "QualityId": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'QualityId')
                    , "PoFromval": $("#DDLPOFrom-" + GrowId).jqxComboBox('val')
                    , "OldReqNo": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'OldReqNo')
                    , "Key_Number": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'Key_Number')
                    , "FabId": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'FabId')
                    , "YarnDetail": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'YarnDetail')
                   , "ProcessCode": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'ProcessCode')
                  , "PORowWiseQty": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'PORowWiseQty')
            }
            Arrindex += 1;

        }

        GridJdata[Arrindex] =
           {

               "Process": $('#DDLHideTemp option').eq(0).val()
                  , "Fab_Type": 'Width-Fab'
                   , "Print": PrintID
                   , "Colour": ColourID
                   , "Width": 0
                   , "Fin_Width": 0
                   , "Req_Qty": parseFloat(Ordered_Qty).toFixed(0)
                   , "Wastage": 0
                   , "Total_Qty": 0
                   , "requisitionAlready": 0
                   , "GenerateReq": 0
                   , "CurrentReq": 0
                   , "New_Req_no": ''
                   , "PoFrom": ''
                   , "ReqdDays": 0
                   , "Rate": 0
                   , "Item": (UNITS == 'KGS' ? 'Yarn' : 'Fabric')
                   , "Processval": $('#DDLHideTemp option').eq(0).val()
                   , "Fab_Typeval": 'Width-Fab'
                   , "PrintId": PrintID
                   , "ColourId": ColourID
                   , "QualityId": QualityID
                   , "PoFromval": ''
                   , "OldReqNo": Req_no
                   , "Key_Number": ''
                   , "FabId": FabID
                   , "YarnDetail": ''
                   , "ProcessCode": $("#DDlProcessTemplateName").find('option:selected').text()
                   , "PORowWiseQty": "0"
           }
        Arrindex += 1

        for (var j = idDetails.length - 1; j < idDetails.length ; j++) {
            var GrowId = idDetails[j];

            GridJdata[Arrindex] =
            {
                "Process": $("#DDLProcess-" + GrowId).jqxComboBox('val')
                   , "Fab_Type": $("#DDLProcessType-" + GrowId).jqxComboBox('val')
                    , "Print": $("#DDLPrint-" + GrowId).jqxComboBox('val')
                    , "Colour": $("#DDLColour-" + GrowId).jqxComboBox('val')
                    , "Width": $("#TxtCuttableWidth-" + GrowId).val()
                    , "Fin_Width": $("#TxtFinishWidth-" + GrowId).val()
                    , "Req_Qty": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'Req_Qty')
                    , "Wastage": $("#TxtWastage-" + GrowId).val()
                    , "Total_Qty": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'Wastage')
                    , "requisitionAlready": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'requisitionAlready')
                    , "GenerateReq": $('#TxtGenerateReq-' + GrowId).prop('checked')
                    , "CurrentReq": $('#TxtCurrentReq-' + GrowId).val()
                    , "New_Req_no": $('#AlinkReqNo-' + GrowId).text() //''
                    , "PoFrom": $("#DDLPOFrom-" + GrowId).jqxComboBox('val')
                    , "ReqdDays": $('#TxtReqdDays-' + GrowId).val()
                    , "Rate": $('#TxtRate-' + GrowId).val()
                    , "Item": (UNITS == 'KGS' ? 'Yarn' : 'Fabric')
                    , "Processval": $("#DDLProcess-" + GrowId).jqxComboBox('val')
                    , "Fab_Typeval": $("#DDLProcessType-" + GrowId).jqxComboBox('val')
                    , "PrintId": $("#DDLPrint-" + GrowId).jqxComboBox('val')
                    , "ColourId": $("#DDLColour-" + GrowId).jqxComboBox('val')
                    , "QualityId": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'QualityId')
                    , "PoFromval": $("#DDLPOFrom-" + GrowId).jqxComboBox('val')
                    , "OldReqNo": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'OldReqNo')
                    , "Key_Number": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'Key_Number')
                    , "FabId": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'FabId')
                    , "YarnDetail": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'YarnDetail')
                   , "ProcessCode": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'ProcessCode')
                  , "PORowWiseQty": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'PORowWiseQty')
            }
            Arrindex += 1;

        }

    }


    if (BindType == 0) {

        for (var j = 0; j < $("#DDLHideTemp").find('option').length ; j++) {

            GridJdata[Arrindex] =
            {

                "Process": $('#DDLHideTemp option').eq(j).val()
                   , "Fab_Type": 'Width-Fab'
                    , "Print": ($('#DDLHideTemp option').eq(j).val().toUpperCase() == "GREY" ? '0' : PrintID)
                    , "Colour": ($('#DDLHideTemp option').eq(j).val().toUpperCase() == "GREY" ? '0' : ColourID)
                    , "Width": 0
                    , "Fin_Width": 0
                    , "Req_Qty": parseFloat(Ordered_Qty).toFixed(0)
                    , "Wastage": 0
                    , "Total_Qty": 0
                    , "requisitionAlready": 0
                    , "GenerateReq": 0
                    , "CurrentReq": 0
                    , "New_Req_no": ''
                    , "PoFrom": ''
                    , "ReqdDays": 0
                    , "Rate": 0
                    , "Item": (UNITS == 'KGS' ? 'Yarn' : 'Fabric')
                    , "Processval": $('#DDLHideTemp option').eq(j).val()
                    , "Fab_Typeval": 'Width-Fab'
                    , "PrintId": ($('#DDLHideTemp option').eq(j).val().toUpperCase() == "GREY" ? '0' : PrintID)
                    , "ColourId": ($('#DDLHideTemp option').eq(j).val().toUpperCase() == "GREY" ? '0' : ColourID)
                    , "QualityId": QualityID
                    , "PoFromval": ''
                    , "OldReqNo": Req_no
                    , "Key_Number": ''
                    , "FabId": FabID
                    , "YarnDetail": ''
                    , "ProcessCode": $("#DDlProcessTemplateName").find('option:selected').text()
                    , "PORowWiseQty": "0"
            }
            Arrindex += 1;

        }
    }

    var Reccount = 0;

    var idDetails = jQuery("#tblProcessFlow").getDataIDs();
    if (idDetails.length > 0)
        jQuery("#tblProcessFlow").jqGrid("clearGridData");

    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#tblProcessFlow").jqGrid('addRowData', Reccount, GridJdata[i]);
    }

}
function AddMoreYarnComposition() {
    var CurrRowNo = $("#dv_YarnComposition").data('CurrRow');

    var Req_No = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'OldReqNo');
    var Key_Number = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Key_Number');
    var FabID = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'FabId');
    var PrintID = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'PrintId');
    var ColourID = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'ColourId');
    var QualityID = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'QualityId');
    var Process = $('#tblProcessFlow').jqGrid('getCell', CurrRowNo, 'Processval');
    var FlowRow = $("#dv_FabricProcessFlow").data('ProcessFlowCurrRow');

    var Req_fabric = $('#tblReqGrid').jqGrid('getCell', FlowRow, 'FabID');
    var Req_Print = $('#tblReqGrid').jqGrid('getCell', FlowRow, 'PrintID');
    var Req_Colour = $('#tblReqGrid').jqGrid('getCell', FlowRow, 'ColourID');
    var Req_Quality = $('#tblReqGrid').jqGrid('getCell', FlowRow, 'QualityID');

    var GridJdata = new Array();
    var Arrindex = 0;

    var idDetails = jQuery("#tblYarnComposition").getDataIDs();
    for (var k = 0; k < idDetails.length; k++) {
        var YarRowNo = idDetails[k];
        GridJdata[Arrindex] = {
            "Key_Number": $('#tblYarnComposition').jqGrid('getCell', YarRowNo, 'Key_Number')
                   , "ProcessCode": $('#tblYarnComposition').jqGrid('getCell', YarRowNo, 'ProcessCode')
                   , "Req_No": $('#tblYarnComposition').jqGrid('getCell', YarRowNo, 'Req_No')
                   , "Req_Fabric": $('#tblYarnComposition').jqGrid('getCell', YarRowNo, 'Req_Fabric')
                   , "Req_Print": $('#tblYarnComposition').jqGrid('getCell', YarRowNo, 'Req_Print')
                   , "Req_Colour": $('#tblYarnComposition').jqGrid('getCell', YarRowNo, 'Req_Colour')
                   , "Req_Quality": $('#tblYarnComposition').jqGrid('getCell', YarRowNo, 'Req_Quality')
                   , "Fabric": $("#DDLYarnFabric-" + YarRowNo).jqxComboBox('val')
                   , "Print": $("#DDLYarnPrint-" + YarRowNo).jqxComboBox('val')
                   , "Colour": $("#DDLYarnColour-" + YarRowNo).jqxComboBox('val')
                   , "Quality": $("#DDLYarnQuality-" + YarRowNo).jqxComboBox('val')
                   , "Yarn_per": $('#TxtYarnPer-' + YarRowNo).val()
                   , "Cost": $('#TxtYarnRate-' + YarRowNo).val()
                   , "Process": $("#DDLYarnProcess-" + YarRowNo).jqxComboBox('val')
                   , "ProcessFlow_Process": $("#DDLYarnProcess-" + YarRowNo).jqxComboBox('val')
                   , "FabricId": $("#DDLYarnFabric-" + YarRowNo).jqxComboBox('val')
                   , "PrintId": $("#DDLYarnPrint-" + YarRowNo).jqxComboBox('val')
                   , "ColourId": $("#DDLYarnColour-" + YarRowNo).jqxComboBox('val')
                   , "QualityId": $("#DDLYarnQuality-" + YarRowNo).jqxComboBox('val')
                   , "Processval": $("#DDLYarnProcess-" + YarRowNo).jqxComboBox('val')
                   , "UsedbyVendorVal": ($("#ChkUsedbyVendor-" + YarRowNo).prop('checked') == true ? 'Y' : 'N')


        }

        Arrindex += 1;
    }

    GridJdata[Arrindex] = {

        "Key_Number": Key_Number
        , "ProcessCode": $("#DDlProcessTemplateName").find('option:selected').text()
        , "Req_No": Req_No
        , "Req_Fabric": Req_fabric
        , "Req_Print": Req_Print
        , "Req_Colour": Req_Colour
        , "Req_Quality": Req_Quality
        , "Fabric": FabID
        , "Print": PrintID
        , "Colour": ColourID
        , "Quality": QualityID
        , "Yarn_per": 0
        , "Cost": 0
        , "Process": Process
        , "ProcessFlow_Process": Process
        , "FabricId": FabID
        , "PrintId": PrintID
        , "ColourId": ColourID
        , "QualityId": QualityID
        , "Processval": Process
        , "UsedbyVendorVal": 'N'
    }

    jQuery("#tblYarnComposition").jqGrid("clearGridData");
    var Reccount = 0;
    var mydata = GridJdata;
    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#tblYarnComposition").jqGrid('addRowData', Reccount, mydata[i]);
    }

    var idDetails = jQuery("#tblYarnComposition").getDataIDs();

    if (idDetails.length > 0) {

        BindYarnFabric();
        //  BindYarnPrint();
        //  BindYarnColour();
        BindYarnProcess(0);
    }

    for (var j = 0; j < idDetails.length; j++) {
        var ids = idDetails[j];
        var FabricId = $('#tblYarnComposition').jqGrid('getCell', ids, 'FabricId');
        var PrintId = $('#tblYarnComposition').jqGrid('getCell', ids, 'PrintId');
        var ColourId = $('#tblYarnComposition').jqGrid('getCell', ids, 'ColourId');
        var QualityId = $('#tblYarnComposition').jqGrid('getCell', ids, 'QualityId');
        var Processval = $('#tblYarnComposition').jqGrid('getCell', ids, 'Processval').toUpperCase();
        var UsedbyVendorVal = $('#tblYarnComposition').jqGrid('getCell', ids, 'UsedbyVendorVal').toUpperCase();

        BindFlowPrint("#DDLYarnPrint", ids, PrintId);
        BindFlowColour("#DDLYarnColour", ids, ColourId);

        $("#DDLYarnFabric-" + ids).jqxComboBox('selectItem', FabricId);
        //  $("#DDLYarnPrint-" + ids).jqxComboBox('selectItem', PrintId);
        //  $("#DDLYarnColour-" + ids).jqxComboBox('selectItem', ColourId);
        $("#DDLYarnQuality-" + ids).jqxComboBox('selectItem', QualityId);
        $("#DDLYarnProcess-" + ids).jqxComboBox('selectItem', Processval);
        $("#ChkUsedbyVendor-" + ids).prop('checked', (UsedbyVendorVal == 'Y' ? true : false));
    }
}
function SaveRecord() {

    var GridJdataProcessflow = GetdataProcessFlowSave();

    var CompCode = $("#HCompcode").val();
    var CUserName = $("#HUserName").val();
    var SoftUserName = $("#HSoftUser").val();
    var Factory = $("#HFactory").val();
    var CompName = $("#HCompName").val();
    var Company = $("#HCompany").val();
    var CompanyName = $("#HCompanyName").val();
    var CompanyUnit = $("#HCompanyUnit").val();


    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridJdataProcessflow:" + JSON.stringify(GridJdataProcessflow) +
            ",CompCode:" + JSON.stringify(CompCode) + ",CUserName:" + JSON.stringify(CUserName) + ",SoftUserName:" + JSON.stringify(SoftUserName) +
            ",Factory:" + JSON.stringify(Factory) + ",Company:" + JSON.stringify(Company) + ",CompName:" + JSON.stringify(CompName) +
            ",CompanyName:" + JSON.stringify(CompanyName) + ",CompanyUnit:" + JSON.stringify(CompanyUnit) +
        "}",

        enctype: 'multipart/form-data',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record Saved successfully ! ');

                var CurrRowNo = $("#dv_FabricProcessFlow").data('ProcessFlowCurrRow');
                var Req_No = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Req_no');
                var Key_Number = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Key_Number');
                var FabID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'FabID');
                var PrintID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'PrintID');
                var ColourID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'ColourID');
                var QualityID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'QualityID');
                var Process = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Process');

                BindProcessFlowGrid(Req_No, Key_Number, FabID, PrintID, ColourID, QualityID, Process, CurrRowNo)
                $("#BtnProcessFlowSave").show();
                return;
            }
            else {
                $("#BtnProcessFlowSave").show();

            }
        }
    });
}
function GetdataProcessFlowSave() {
    var GridJdata = new Array();
    var Arrindex = 0;
    var idDetails = jQuery("#tblProcessFlow").getDataIDs();

    var CurrRowNo = $("#dv_FabricProcessFlow").data('ProcessFlowCurrRow');

    var ProcessCode = $("#DDlProcessTemplateName").find('option:selected').text()
    $("#ddlProcessCode-" + CurrRowNo).html('');
    $("#ddlProcessCode-" + CurrRowNo).append(" <option value='" + ProcessCode + "'> " + ProcessCode + "</option>");

    var Req_No = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Req_no');
    var Key_Number = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Key_Number');
    var Req_Fabric = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'FabID');
    var Req_Print = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'PrintID');
    var Req_Colour = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'ColourID');
    var Req_Quality = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'QualityID');
    var Process = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Process');
    var BuyerId = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'BuyerId');
    var UOM = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'UOM');
    var StyleID = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'StyleID');
    var ProcessWF = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'ProcessWF');
    var MainProcessType = $("#ddlProcessType-" + CurrRowNo).find('option:selected').text();
    var MainProcess = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'MainProcess');
    var Compcode = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Compcode');

    for (var j = 0; j < idDetails.length ; j++) {
        var GrowId = idDetails[j];

        var Yarn_Process_Data = ($("#DDLProcess-" + GrowId).jqxComboBox('val') == 'GREY' ? '1' : 0);

        GridJdata[Arrindex] =
        {

            "Process": $("#DDLProcess-" + GrowId).jqxComboBox('val')
               , "Fab_Type": $("#DDLProcessType-" + GrowId).find('option:selected').text()
                , "Print": $("#DDLPrint-" + GrowId).jqxComboBox('val')
                , "Colour": $("#DDLColour-" + GrowId).jqxComboBox('val')
                , "Width": $("#TxtCuttableWidth-" + GrowId).val()
                , "Fin_Width": $("#TxtFinishWidth-" + GrowId).val()
                , "Req_Qty": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'Req_Qty')
                , "Wastage": $("#TxtWastage-" + GrowId).val()
                , "Total_Qty": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'Total_Qty')
                , "requisitionAlready": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'requisitionAlready')
                , "grn_Req": $('#TxtGenerateReq-' + GrowId).prop('checked')
                , "CurrentReq": $('#TxtCurrentReq-' + GrowId).val()
                , "New_Req_no": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'New_Req_no')
                , "Delv_at": $("#DDLPOFrom-" + GrowId).jqxComboBox('val')
                , "ReqdDays": $('#TxtReqdDays-' + GrowId).val()
                , "Cost": $('#TxtRate-' + GrowId).val()
                , "Item": $('#AlinkItem-' + GrowId).text()
                , "Processval": $("#DDLProcess-" + GrowId).jqxComboBox('val')
                , "Fab_Typeval": $("#DDLProcessType-" + GrowId).find('option:selected').text()
                , "PrintId": $("#DDLPrint-" + GrowId).jqxComboBox('val')
                , "ColourId": $("#DDLColour-" + GrowId).jqxComboBox('val')
                , "QualityId": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'QualityId')
                , "PoFromval": $("#DDLPOFrom-" + GrowId).jqxComboBox('val')
                , "Req_No": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'OldReqNo')
                , "Key_Number": Key_Number
                , "FabId": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'FabId')
                , "YarnDetail": $('#tblProcessFlow').jqGrid('getCell', GrowId, 'YarnDetail')
                , "ProcessCode": $("#DDlProcessTemplateName").find('option:selected').text()
                , "Req_Fabric": Req_Fabric
                , "Req_Print": Req_Print
                , "Req_Colour": Req_Colour
                , "Req_Quality": Req_Quality
                , "Old_Print": Req_Print
                , "Old_Colour": Req_Colour
                , "Yarn_Process": ''
                , "Yarn_Process_Data": Yarn_Process_Data
                , "BuyerId": BuyerId
                , "StyleID": StyleID
                , "ProcessWF": ProcessWF
                , "UOM": UOM
                , "MainProcess": MainProcess
                , "MainProcessType": MainProcessType
               , "Compcode": Compcode

        }
        Arrindex += 1;

    }

    return GridJdata;

}
function ChangeWastage(Wastage, CurrRowId) {
    //var idDetails = jQuery("#tblProcessFlow").getDataIDs();
    //for (var j = idDetails.length; j >= 0 ; j--) {

    //    var Wastage = parseFloat($("#TxtWastage-" + j).val());

    //    var Req_Qty = parseFloat($('#tblProcessFlow').jqGrid('getCell', j, 'Req_Qty'));
    //    var TotalQty = (Req_Qty * 100) / (100 - parseFloat(Wastage));

    //    $('#tblProcessFlow').jqGrid('setCell', (j - 1), 'Total_Qty', TotalQty.toFixed(3));
    //    $('#tblProcessFlow').jqGrid('setCell', (j - 1), 'Req_Qty', TotalQty.toFixed(3));
    //    $('#tblProcessFlow').jqGrid('setCell', (j - 1), 'requisitionAlready', TotalQty.toFixed(3));
    //}



    //var CurrReq_Qty = parseFloat($('#tblProcessFlow').jqGrid('getCell', CurrRowId, 'Req_Qty'));
    //$('#tblProcessFlow').jqGrid('setCell', CurrRowId, 'Total_Qty', CurrReq_Qty);
    //$('#tblProcessFlow').jqGrid('setCell', CurrRowId, 'requisitionAlready', CurrReq_Qty);


    CalWastage();

}
function CalWastage() {
    var idDetails = jQuery("#tblProcessFlow").getDataIDs();
    for (var j = idDetails.length; j >= 0 ; j--) {

        var Wastage = parseFloat($("#TxtWastage-" + j).val());

        var Req_Qty = parseFloat($('#tblProcessFlow').jqGrid('getCell', j, 'Req_Qty'));
        var TotalQty = (Req_Qty * 100) / (100 - parseFloat(Wastage));

        $('#tblProcessFlow').jqGrid('setCell', (j - 1), 'Total_Qty', TotalQty.toFixed(0));
        $('#tblProcessFlow').jqGrid('setCell', (j - 1), 'Req_Qty', TotalQty.toFixed(0));
        //   $('#tblProcessFlow').jqGrid('setCell', (j - 1), 'requisitionAlready', TotalQty.toFixed(3));

        var CurrReq_Qty = parseFloat($('#tblProcessFlow').jqGrid('getCell', j, 'Req_Qty'));
        $('#tblProcessFlow').jqGrid('setCell', j, 'Total_Qty', CurrReq_Qty.toFixed(0));
        //   $('#tblProcessFlow').jqGrid('setCell', j, 'requisitionAlready', CurrReq_Qty.toFixed(3));

    }

}
function ValidateProcessFlow() {
    var CurrRowNo = $("#dv_FabricProcessFlow").data('ProcessFlowCurrRow');
    var mainProcess = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Process');
    var idDetails = jQuery("#tblProcessFlow").getDataIDs();
    var FlowProcess = $("#DDLProcess-" + idDetails.length).jqxComboBox('val');

    if (mainProcess.toUpperCase() != FlowProcess.toUpperCase()) {
        alert('Please Check Process ! Last process always same as main Process. ');
        return false;
    }

    var ArrProcess = new Array();

    var CheckCutWidth = 1;
    var CheckFinishWidth = 1;
    var CheckApproxRate = 1;

    var StrProcess = "", LastProcess = "", MaxCutWidth = 100, MaxFinWidth = 100;
    for (var k = 0; k < idDetails.length; k++) {
        var MainRow = idDetails[k];
        var MainProcess = $("#DDLProcess-" + MainRow).jqxComboBox('val');

        var CuttWidth = ($("#TxtCuttableWidth-" + MainRow).val() == '' ? '0' : $("#TxtCuttableWidth-" + MainRow).val());
        var FinishWidth = ($("#TxtFinishWidth-" + MainRow).val() == '' ? '0' : $("#TxtFinishWidth-" + MainRow).val());
        var ApproxRate = ($("#TxtRate-" + MainRow).val() == '' ? '0' : $("#TxtRate-" + MainRow).val());

        if (CuttWidth == 0) {
            CheckCutWidth = 0;
            alert('Cuttable Width can`t be Zero !');
            return false;
        }
        if (FinishWidth == 0) {
            CheckFinishWidth = 0;
            alert('Finish Width can`t be Zero !');
            return false;
        }

        if (ApproxRate == 0) {
            CheckApproxRate = 0;
            alert('Approx Rate can`t be Zero !');
            return false;
        }


        var ArrProcess = ArrProcess.sort();

        for (var i = 0; i < ArrProcess.length - 1; i++) {
            if (ArrProcess[i + 1] == ArrProcess[i]) {
                alert('Duplicate Process not Allowed !');
                return false;
            }
        }

        ArrProcess[k] = MainProcess.toUpperCase();

        if (parseInt(MaxCutWidth) < parseInt(CuttWidth)) {
            alert('Cuttable Width  ' + CuttWidth + ' of ' + MainProcess + ' Can`t be  Greater than Cuttable Width ' + MaxCutWidth + ' of ' + LastProcess);
            return false;
        }
        MaxCutWidth = CuttWidth;


        if (parseFloat(MaxFinWidth) < parseFloat(FinishWidth)) {
            alert('Finish  Width  ' + FinishWidth + ' of ' + MainProcess + ' Can`t be  Greater than Finish  Width ' + MaxFinWidth + ' of ' + LastProcess);
            return false;
        }

        MaxFinWidth = FinishWidth;
        LastProcess = MainProcess;
    }

}
function SaveRequisitionRecord() {

    var GridJdataRequisition = GetdataRequision();


    var CompCode = $("#HCompcode").val();
    var CUserName = $("#HUserName").val();
    var SoftUserName = $("#HSoftUser").val();
    var Factory = $("#HFactory").val();
    var CompName = $("#HCompName").val();
    var Company = $("#HCompany").val();
    var CompanyName = $("#HCompanyName").val();
    var CompanyUnit = $("#HCompanyUnit").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveReqRecord",
        data: "{GridJdataRequisition:" + JSON.stringify(GridJdataRequisition) +
            ",CompCode:" + JSON.stringify(CompCode) + ",CUserName:" + JSON.stringify(CUserName) + ",SoftUserName:" + JSON.stringify(SoftUserName) +
            ",Factory:" + JSON.stringify(Factory) + ",Company:" + JSON.stringify(Company) + ",CompName:" + JSON.stringify(CompName) +
            ",CompanyName:" + JSON.stringify(CompanyName) + ",CompanyUnit:" + JSON.stringify(CompanyUnit) +
        "}",

        enctype: 'multipart/form-data',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record Saved successfully ! ');
                var Req_No = $("#dvReqNo").jqxComboBox('val');
                BindGrid(Req_No);

                return;
            }
            else {
                alert('Some error Occurred !please check and try again ');
                $("#BTnFinalSave").show();

            }
        }
    });
}
function GetdataRequision() {
    var GridJdata = new Array();
    var Arrindex = 0;
    var idDetails = jQuery("#tblReqGrid").getDataIDs();

    for (var j = 0; j < idDetails.length ; j++) {
        var GrowId = idDetails[j];

        if ($("#ChkreqSelect-" + GrowId).prop('checked')) {

            GridJdata[Arrindex] =
            {

                "Req_no": $('#tblReqGrid').jqGrid('getCell', GrowId, 'Req_no')
                , "BuyerId": $('#tblReqGrid').jqGrid('getCell', GrowId, 'BuyerId')
                , "StyleID": $('#tblReqGrid').jqGrid('getCell', GrowId, 'StyleID')
                , "Key_Number": $('#tblReqGrid').jqGrid('getCell', GrowId, 'Key_Number')
                , "FabID": $('#tblReqGrid').jqGrid('getCell', GrowId, 'FabID')
                , "PrintID": $('#tblReqGrid').jqGrid('getCell', GrowId, 'PrintID')
                , "ColourID": $('#tblReqGrid').jqGrid('getCell', GrowId, 'ColourID')
                , "QualityID": $('#tblReqGrid').jqGrid('getCell', GrowId, 'QualityID')
                , "UOM": $('#tblReqGrid').jqGrid('getCell', GrowId, 'UOM')
                , "Process": $('#tblReqGrid').jqGrid('getCell', GrowId, 'Process')
                , "ProcessWF": $('#tblReqGrid').jqGrid('getCell', GrowId, 'ProcessWF')
                , "ProcessType": $('#ddlProcessType-' + GrowId).find('option:selected').text()
                , "ProcessCode": $('#ddlProcessCode-' + GrowId).find('option:selected').text()

            }
            Arrindex += 1;
        }

    }

    return GridJdata;

}
function PrintReqwise(RowNo) {
    var Req_No = $('#AlinkReqNo-' + RowNo).text();
    var ReqType = $('#AlinkItem-' + RowNo).text();

    $("#DvReportDialog").data('PrintReqNo', Req_No);

    $("#DvReportDialog").data('ReqType', ReqType);

    $("#DvReportDialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        width: 600,
        height: 200,
        position: ['center', 'center'],
        title: 'Print Requisition',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function CheckRequisitionLock() {
    var Compcode = $("#HCompcode").val();
    var MatType = "F";
    var ReqNo = $("#DvReportDialog").data('PrintReqNo');

    $.ajax(
    {
        type: "GET",
        url: URL + "/CheckReqLock",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(Compcode), ReqNo: JSON.stringify(ReqNo), MatType: JSON.stringify(MatType) },
        dataType: "json",
        success: function (response) {
            if (response.d != '') {
                alert(response.d);
                return;
            }
            else {
                PrintReport();
            }

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function PrintReport() {

    var radioValue = $("input[name='Prinradio']:checked").val();

    var ReqNo = $("#DvReportDialog").data('PrintReqNo');
    var MatType = "F";
    var LoginCompCode = $("#HCompcode").val();
    var URl = "";
    if (MatType == "F")
        URl = "/Reports/PrintReport.aspx?ChallanNo=" + ReqNo + "&MatType=" + MatType + "&Compcode=" + LoginCompCode + "&ReportName=ReqFab&Option=1&RepType=" + radioValue + "";
    else
        URl = "/Reports/PrintReport.aspx?ChallanNo=" + ReqNo + "&MatType=" + MatType + "&Compcode=" + LoginCompCode + "&ReportName=ReqAcc&Option=1&RepType=" + radioValue + "";

    window.open(URl, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;

}
function ProcessFlowPrintReport() {

    //  var radioValue = $("input[name='Prinradio']:checked").val();
    var ReqNo = $("#dvReqNo").jqxComboBox('val');
    var MatType = "F";
    var LoginCompCode = $("#HCompcode").val();
    var URl = "";
    URl = "/Reports/PrintReport.aspx?ChallanNo=" + ReqNo + "&MatType=" + MatType + "&Compcode=" + LoginCompCode + "&ReportName=ReqProcessFlow&Option=0&RepType=1";

    window.open(URl, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;

}
function ChangeProcessFlow(event, CurrRow) {
    var item = event.args.item;
    var Process = item.originalItem.DataId;
    var CurrRowNo = $("#dv_FabricProcessFlow").data('ProcessFlowCurrRow');
    var MainProcess = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Process');
    var MainReq_No = $('#tblReqGrid').jqGrid('getCell', CurrRowNo, 'Req_no');

    if (Process.toUpperCase() == MainProcess.toUpperCase()) {
        $("#DDLProcessType-" + CurrRow).val(1).find('option:selected');
        $("#DDLProcessType-" + CurrRow).prop('disabled', true);
        $("#DDLPrint-" + CurrRow).jqxComboBox({ disabled: true });
        $("#DDLColour-" + CurrRow).jqxComboBox({ disabled: true });
        $("#TxtGenerateReq-" + CurrRow).prop('disabled', true);
        $('#tblProcessFlow').jqGrid('setCell', CurrRow, 'New_Req_no', MainReq_No);
        $("#AlinkReqNo-" + CurrRow).text(MainReq_No);

    }
    else if (Process.toUpperCase() == 'GREY') {
        $("#DDLPrint-" + CurrRow).jqxComboBox('selectItem', '0');
        $("#DDLColour-" + CurrRow).jqxComboBox('selectItem', '0');
        $("#DDLPrint-" + CurrRow).jqxComboBox({ disabled: true });
        $("#DDLColour-" + CurrRow).jqxComboBox({ disabled: true });
    }
    else {
        $("#DDLProcessType-" + CurrRow).prop('disabled', false);
        $("#DDLPrint-" + CurrRow).jqxComboBox({ disabled: false });
        $("#DDLColour-" + CurrRow).jqxComboBox({ disabled: false });
        $("#TxtGenerateReq-" + CurrRow).prop('disabled', false);

        var Fab_Typeval = $('#tblProcessFlow').jqGrid('getCell', CurrRow, 'Fab_Typeval');
        if (Fab_Typeval == 'Without-Fab')
            $("#DDLProcessType-" + CurrRow).val(1).find('option:selected');
        else
            $("#DDLProcessType-" + CurrRow).val(0).find('option:selected');

        var New_Req_no = $('#tblProcessFlow').jqGrid('setCell', CurrRow, 'New_Req_no');
        if (New_Req_no == '') {

            $('#tblProcessFlow').jqGrid('setCell', CurrRow, 'New_Req_no', '');
            $("#AlinkReqNo-" + CurrRow).text('');
        }

    }



}
function OpenReqRemarks(CurrRow) {


    //  var MainReq_No = $('#tblProcessFlow').jqGrid('getCell', CurrRow, 'New_Req_no');

    var MainReq_No = $('#AlinkReqNo-' + CurrRow).text();
    var LoginCompCode = $("#HCompcode").val();
    if (MainReq_No == '')
        return;

    $("#DVReqRemarks").data('ReqRemarkReq_No', MainReq_No);

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindReqRemarks",
      contentType: "application/json; charset=utf-8",
      data: { Req_No: JSON.stringify(MainReq_No), Compcode: JSON.stringify(LoginCompCode) },
      dataType: "json",
      async: false,
      success: function (response) {
          $("#TxtReqRemarks").val(response.d);
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

    $("#DVReqRemarks").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        width: 1020,
        height: 440,
        position: ['center', 'center'],
        title: 'Requisition Remarks',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function SaveReqRemarks() {

    var CompCode = $("#HCompcode").val();
    var CUserName = $("#HUserName").val();
    var SoftUserName = $("#HSoftUser").val();
    var Factory = $("#HFactory").val();
    var CompName = $("#HCompName").val();
    var Company = $("#HCompany").val();
    var CompanyName = $("#HCompanyName").val();
    var CompanyUnit = $("#HCompanyUnit").val();
    var ReqRemarks = $("#TxtReqRemarks").val();
    var MainReq_No = $("#DVReqRemarks").data('ReqRemarkReq_No');

    $.ajax({
        type: 'POST',
        url: URL + "/SaveReqRemarks",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",CUserName:" + JSON.stringify(CUserName) + ",SoftUserName:" + JSON.stringify(SoftUserName) +
            ",Factory:" + JSON.stringify(Factory) + ",Company:" + JSON.stringify(Company) + ",CompName:" + JSON.stringify(CompName) +
            ",CompanyName:" + JSON.stringify(CompanyName) + ",CompanyUnit:" + JSON.stringify(CompanyUnit) + ",ReqRemarks:" + JSON.stringify(ReqRemarks) + ",ReqNo:" + JSON.stringify(MainReq_No) +
        "}",

        enctype: 'multipart/form-data',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record Saved successfully ! ');
                return;
            }
            else {
                alert('Some error Occurred !please check and try again ');

            }
        }
    });
}
function BindBuyer() {
    var MatType = "F";
    var LoginCompCode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: { Filtertext: '', Compcode: JSON.stringify(LoginCompCode), MatType: JSON.stringify(MatType) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvBuyer").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle(BuyerId) {
    var MatType = "F";
    var LoginCompCode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStyle",
        contentType: "application/json; charset=utf-8",
        data: { Filtertext: '', BuyerId: JSON.stringify(BuyerId), Compcode: JSON.stringify(LoginCompCode), MatType: JSON.stringify(MatType) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvStyle").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 170, height: 25, placeHolder: 'Style ...', autoComplete: true });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKeyNo(BuyerId, Style) {
    var MatType = "F";
    var LoginCompCode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindKeyNumber",
        contentType: "application/json; charset=utf-8",
        data: {
            Filtertext: '', BuyerId: JSON.stringify(BuyerId), StyleIds: JSON.stringify(Style), Compcode: JSON.stringify(LoginCompCode)
                , MatType: JSON.stringify(MatType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvKeyNo").jqxComboBox({
                selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId",
                width: 150, height: 25, placeHolder: 'KeyNo ...', autoComplete: true
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GlobalMasterSearchByStyle(AllStyle, AllKeyNO) {

    $("#CollapseExpad2").css('width', '95%')
    $("#ImgPrint").show();
    BindRequisitionSummary('', AllStyle, AllKeyNO);
    $("#GridSummary").slideDown();
    //$("#cb2").prop('checked') = false;
    Globalsearch = 1;
}
function BindRequisitionSummary(Req_No, StyleId, KeyNO) {
    var LoginCompCode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReqSummary",
        contentType: "application/json; charset=utf-8",
        data: {
            Req_No: JSON.stringify(Req_No), StyleId: JSON.stringify(StyleId)
            , Compcode: JSON.stringify(LoginCompCode), KeyNo: JSON.stringify(KeyNO)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DvReqSummary').html('');
            var sou = response.d;
            $('#DvReqSummary').append(sou);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function OpenReqReport(Req_No) {
    var MatType = "F";
    var LoginCompCode = $("#HCompcode").val();
    var URl = "";
    URl = "/Reports/PrintReport.aspx?ChallanNo=" + Req_No + "&MatType=" + MatType + "&Compcode=" + LoginCompCode + "&ReportName=ReqProcessFlow&Option=0&RepType=1";

    window.open(URl, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;
}
function PrintSummary() {

    $('.AncherTagClass').removeClass('anchertag');
    $('.AncherTagClass').addClass('anchertag');

    $("#TRHeader").show();
    var panel = document.getElementById("DvReqSummary");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
    printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
    printWindow.document.write('.btnNew {');
    printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('color: #FFFFFF;');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('width: 75px;');
    printWindow.document.write('height: 25px; cursor: pointer;');
    printWindow.document.write(' background: url(/images/btn1.png);');
    printWindow.document.write('}');
    printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
    printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }');
    printWindow.document.write('</style><title>Requisition Summary</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
        $('.AncherTagClass').removeClass('anchertag');
        $("#TRHeader").hide();
    }, 500);
    return false;
}
function ChangeByFromVendor() {

}
