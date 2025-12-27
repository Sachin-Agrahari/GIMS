var URL = "Tna_generation.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
//0 fror add 1 for edit HaddEdit

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $("#DialogCopy").data('CopyFlag', 0);
   
   

    $('#DivUnit').hover(function () {
        $('#DDL_Unit').stop(true, false).slideDown();
    },
function () {
    $('#DDL_Unit').stop(true, false).slideUp();
});


})
function OnloadJsTnaGeneration(Compcode, UName, CompanyName, softUserName, CompID, UId, Mode, DeletePer, Temp_Type, KeyNo, StyleID, BuyerID, Temp_Name, AutoSave) {
    ReadyEventChangeEvent();
    DatePicker();
    $("#HaddEdit").val(Mode);

    $("#HCompcode").val(Compcode);
    $("#HUName").val(UName);
    $("#HCompanyName").val(CompanyName);
    $("#HsoftUserName").val(softUserName);
    $("#HCompID").val(CompID);
    $("#HUId").val(UId);
    $("#HDelPer").val(DeletePer);
    $("#HTemp_Type").val(Temp_Type);

    $("#HKeyNo").val(KeyNo);
    $("#HStyleID").val(StyleID);
    $("#HBuyerID").val(BuyerID);
    $("#HTemp_Name").val(Temp_Name);
    $("#HAutoSave").val(AutoSave);

    // Bindpremises();
    BindBuyer(BuyerID);
    $("#DDLStyleNo").jqxComboBox({
        selectedIndex: 0, selectionMode: "dropDownList", displayMember: "values", dropDownVerticalAlignment: 'bottom', autoComplete: true, searchMode: 'contains', placeHolder: 'Style ...'
              , valueMember: "idval", dropDownWidth: 400, width: 130, height: 20, searchMode: 'containsignorecase',
    });

    if (BuyerID != "0") {
        BindStyle(BuyerID, StyleID);
        BindKeyNumber(BuyerID, StyleID, KeyNo)
        KeyNoEvent();
    }

    Bindtemplate(Temp_Name);


    OrderWiseTimeandAction1();

    if (BuyerID != "0") {
        TemplateEvent();
    }

    if (Mode == 0) {
        $(".BtnActive").removeClass('BtnActive').addClass('ButtonNormal');
        $("#btnADD").removeClass('ButtonNormal').addClass('BtnActive');
        $("#btnCopy").show();
    }
    else {
        $(".BtnActive").removeClass('BtnActive').addClass('ButtonNormal');
        $("#btnEDIT").removeClass('ButtonNormal').addClass('BtnActive');
        $("#btnCopy").hide();
    }
    OrderWiseTimeandAction(0);
}

function OrderWiseTimeandAction(Edit) {
    $(".ColourPrint").prop("disabled", true);


    var CopyFlag = 0;
    var Template = $("#DDLTemplate").find('option:selected').val();
    CopyFlag = $("#DialogCopy").data('CopyFlag');
    var Buyer = 0;
    var Style = 0;
    var KEY_NO = 0;


    if (CopyFlag != 1) {
        Buyer = $("#DDLBuyer").find('option:selected').val();
        //Style = $("#DDLStyleNo").find('option:selected').val();
        var Style = "0";
        if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
            Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;

        KEY_NO = $("#DDLKeyNo").find('option:selected').val();
        CopyFlag = 0
    }
    else {
        Buyer = $("#DDLCopyBuyer").find('option:selected').val();
        Style = $("#DDLCopyStyle").find('option:selected').val();
        KEY_NO = $("#DDLCopyKeyNUmber").find('option:selected').val();
    }

    var Temp_Type = $("#HTemp_Type").val();

    $('#tnaGeneration').jqGrid('GridUnload')
    $("#tnaGeneration").jqGrid({

        url: URL + "/OrderWiseTimeandAction",
        mtype: 'POST',
        datatype: 'json',
        async: false,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Template: Template, BUYER: Buyer, STYLE_NO: Style, KEY_NO: KEY_NO, Edit: Edit, CopyFlag: CopyFlag, Temp_Type: Temp_Type },

        colNames: ['Sr<br>No.', 'Activity Name', 'Dependent', 'Default<br>Status', 'Dept', 'Person', 'Days', 'Target<br>Date', 'Status', 'Day Type', 'Print', 'Colour',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'sLNO', index: 'sLNO', align: 'center', width: 30, },
                    { name: 'ACt_Name', index: 'ACt_Name', align: 'Left', width: 140, formatter: ACt_Name },
                    { name: 'Dependent', index: 'Dependent', align: 'Left', width: 140, formatter: Dependent },
                    { name: 'Default_Status', index: 'Default_Status', align: 'left', width: 60, formatter: Default_Status },
                    { name: 'DeptName', index: 'DeptName', align: 'left', width: 100, formatter: DeptName },
                    { name: 'Person', index: 'Person', align: 'right', width: 100, formatter: Person },
                    { name: 'dAYS', index: 'dAYS', align: 'right', width: 40, formatter: dAYS },
                    { name: 'TARGETDATE', index: 'TARGETDATE', align: 'right', width: 70, formatter: TargetDate },
                    { name: 'Status', index: 'Status', align: 'right', width: 50, },
                    { name: 'DaysType', index: 'DaysType', align: 'left', width: 80, formatter: DaysType },
                    { name: 'Print', index: 'Print', align: 'left', width: 80, },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80, },
                    { name: 'Create', index: 'Create', align: 'center', width: 20, formatter: Create },
                    { name: 'Delete', index: 'Delete', align: 'center', width: 20, formatter: Delete },
                    { name: 'ACT_NM', index: 'ACT_NM', align: 'right', width: 80, hidden: true },
                    { name: 'DeptId', index: 'DeptId', align: 'right', width: 80, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'right', width: 80, hidden: true },
                    { name: 'ColourId', index: 'ColourId', align: 'right', width: 80, hidden: true },
                    { name: 'USER_NM', index: 'USER_NM', align: 'right', width: 80, hidden: true },
                    { name: 'Dependentm', index: 'Dependentm', jsonmap: "Dependent", align: 'right', width: 80, hidden: true },
                    { name: 'TARGETDATEm', index: 'TARGETDATEm', jsonmap: "TARGETDATE", align: 'right', width: 80, hidden: true },
                    { name: 'dAYSm', index: 'dAYSEm', jsonmap: "dAYS", align: 'right', width: 80, hidden: true },
                    { name: 'Res_Per_Type', index: 'Res_Per_Type', align: 'right', width: 80, hidden: true },
                    { name: 'Colour_Wise', index: 'Colour_Wise', align: 'right', width: 80, hidden: true },
                    { name: 'RBD', index: 'RBD', align: 'right', width: 80, hidden: true },
                    { name: 'CAD', index: 'CAD', align: 'right', width: 80, hidden: true },
                    { name: 'TEM_NM', index: 'TEM_NM', align: 'right', width: 80, hidden: true },
                    { name: 'Default_Status', index: 'Default_Status', align: 'right', width: 80, hidden: true },
                    { name: 'DaysTypeM', index: 'DaysTypeM', jsonmap: "DaysType", align: 'right', width: 80, hidden: true },
                    { name: 'OrderID', index: 'OrderID', align: 'right', width: 80, hidden: true },
                    { name: 'PD_DepndDt', index: 'PD_DepndDt', align: 'right', width: 80, hidden: true }

        ],

        height: 205,
        width: 1020,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        cmTemplate: { sortable: false },
        loadComplete: function () {
            $('.CREATE').hide();
            $('.DeleteRow').hide();

            ActivityName();
            BindDepartment();

            var HTMDAys = "<option value='DAO'>DAO </option><option value='DAS'>DAS</option><option value='DBS'>DBS</option>";
            HTMDAys += " <option value='DAPCD'>DAPCD</option> <option value='DBPCD'>DBPCD</option><option value='FDT'>FDT</option>";

            $(".DDLDaysType").html(HTMDAys);

            $('.txttargetdate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            BindMerchant(".PdMerchant", "PD", "0");
            BindMerchant(".ProdMerchant", "Prod", "0");
            BindMerchant(".Fabric", "Fabric", "0");
            BindMerchant(".Acc", "Acc", "0");
            BindMerchant(".FACTORYQA", "FACTORY QA", "0");
            BindMerchant(".DQA", "DQA", "0");

            setTimeout(function () {

                var idDetails = jQuery("#tnaGeneration").getDataIDs();
                var Arrindex = 0;

                var CountPROD = 0;
                var CountPD = 0;
                var CountACC = 0;
                var CountFAB = 0;
                var CountFACTORYQA = 0;
                var CountDQA = 0;

                for (var j = 0; j < idDetails.length; j++) {
                    var rowno = j + 1;
                    SelectAutoGridData(rowno);

                    if (Edit == 1) {

                        var Res_Per_Type = $("#tnaGeneration").jqGrid('getCell', rowno, 'Res_Per_Type');
                        var USER_NM = $('#tnaGeneration').jqGrid('getCell', rowno, 'USER_NM');

                        if (Res_Per_Type == 'PROD MERCHANT' && CountPROD == 0) {
                            $('#DDLProduction').val(USER_NM).find('option:selected');
                            CountPROD = 1;
                        }
                        else if (Res_Per_Type == 'PD MERCHANT' && CountPD == 0) {
                            $('#DDLSampling').val(USER_NM).find('option:selected');
                            CountPD = 1;
                        }
                        else if (Res_Per_Type == 'ACC CORDINATOR' && CountACC == 0) {
                            $('#DDLAccCordinator').val(USER_NM).find('option:selected');
                            CountACC = 1;
                        }
                        else if (Res_Per_Type == 'FAB CORDINATOR' && CountFAB == 0) {
                            $('#DDLFabcCordinator').val(USER_NM).find('option:selected');
                            CountFAB = 1;
                        }
                        else if (Res_Per_Type == 'FACTORY QA' && CountFACTORYQA == 0) {
                            $('#DDLFabcCordinator').val(USER_NM).find('option:selected');
                            CountFACTORYQA = 1;
                        }
                        else if (Res_Per_Type == 'DQA' && CountDQA == 0) {
                            $('#DDLFabcCordinator').val(USER_NM).find('option:selected');
                            CountDQA = 1;
                        }


                    }
                }

                TargetDateChange();
                TargetDateChange();
                TargetDateChange();
                TargetDateChange();
                $('.CREATE').show();
                $('.DeleteRow').show();
                $(".ColourPrint").prop("disabled", false);
                if (Edit == 1) {
                    var TEM_NM = $("#tnaGeneration").jqGrid('getCell', 1, 'TEM_NM');
                    $('#DDLTemplate').val(TEM_NM).find('option:Selected');
                }

                var AutoSave = $("#HAutoSave").val();
                if (AutoSave == "1") {
                    if ($("#txtexfactorydateBulk").val() == "") {                        
                        $("#txtexfactorydateBulk").val($("#txtexfactorydate").val());
                    }
                  saveAuto();
                }

            }, 3000);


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
    })

}

function ACt_Name(cellvalue, options, rowObject) {
    return '<label class="custom-select"><select id="DDLACt_Name-' + options.rowId + '" onchange="ChangeACt_Name(this,' + options.rowId + ')"  style="width: 100%;border: 1px solid Grey;" class="DDLACt_Name"></select></label>';

}
function Dependent(cellvalue, options, rowObject) {
    return '<label class="custom-select"><select id="DDLDependent-' + options.rowId + '" onchange="ChangeDependent(this,' + options.rowId + ')"  style="width: 100%;border: 1px solid Grey;" class="DDLDependent"></select></label>';
}
function DeptName(cellvalue, options, rowObject) {
    return '<label class="custom-select"><select id="DDLDeptName-' + options.rowId + '" onchange="ChangeDeptName(this,' + options.rowId + ')"  style="width: 87px;border: 1px solid Grey;" class="DDLDeptName"></select></label>';

}
function Person(cellvalue, options, rowObject) {
    var ClassName = "";
    if (rowObject.Res_Per_Type == 'PROD MERCHANT') {
        ClassName = "ProdMerchant";
    }
    if (rowObject.Res_Per_Type == 'PD MERCHANT') {
        ClassName = "PdMerchant";
    }
    if (rowObject.Res_Per_Type == 'ACC CORDINATOR') {
        ClassName = "Acc";
    }
    if (rowObject.Res_Per_Type == 'FAB CORDINATOR') {
        ClassName = "Fabric";
    }
    if (rowObject.Res_Per_Type == 'FACTORY QA') {
        ClassName = "FACTORYQA";
    }
    if (rowObject.Res_Per_Type == 'DQA') {
        ClassName = "DQA";
    }

    return '<label class="custom-select"><select id="DDLPerson-' + options.rowId + '" onchange="ChangePerson(this,' + options.rowId + ')"  style="width: 87px;border: 1px solid Grey;" class="' + ClassName + '"></select></label>';

}
function dAYS(cellvalue, options, rowObject) {
    return '<input type="text" id="TextdAYS-' + options.rowId + '" value="' + cellvalue + '" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="daysChange(this,' + options.rowId + ')" maxlength="5" style="width: 31px;border: 1px solid Grey;;text-align:right" />';
}

function Default_Status(cellvalue, options, rowObject) {
    var str = '<label class="custom-select"><select id="DDLDefaultStatus-' + options.rowId + '"  style="width: 70px;border: 1px solid Grey;" >';
    if (cellvalue == "YES")
        str = str + '<option value="YES" Selected="Selected">YES</option>';
    else
        str = str + '<option value="YES" >YES</option>';

    if (cellvalue == "NO")
        str = str + '<option value="NO"  Selected="Selected" >NO</option></select>';
    else
        str = str + '<option value="NO">NO</option></select>';

    str = str + '</label>';
    return str;

}
function DaysType(cellvalue, options, rowObject) {
    return '<label class="custom-select"><select id="DDLDaysType-' + options.rowId + '" onchange="ChangeDaysType(this,' + options.rowId + ')"  style="width: 70px;border: 1px solid Grey;" class="DDLDaysType"><option>DAO</option></select></label>';

}

function TargetDate(cellvalue, options, rowObject) {
    return '<input type="text" class="txttargetdate" id="TextTargetDate-' + options.rowId + '" value="' + cellvalue + '"  onchange="targetDateChange(this,' + options.rowId + ');" style="width: 60px;border: 1px solid Grey;text-align:right;font-size: 11px;" />';
}

function Create(cellvalue, options, rowObject) {
    return '<img id="ImgCreate' + options.rowId + '" src="/images/Crt.png" title="Create"  class="CREATE" onclick="CopyNewRow(' + options.rowId + ',this);" />';
}
function CopyNewRow(ID, thisEl) {
    $("#HDeleteColorFlag").val(1);
    var mydata = CreateDuplicate(ID);
    ActivityName();
    BindDepartment();
    // BindUSER_RIGHT();


    BindMerchant(".PdMerchant", "PD", "0");
    BindMerchant(".ProdMerchant", "Prod", "0");
    BindMerchant(".Fabric", "Fabric", "0");
    BindMerchant(".Acc", "Acc", "0");
    BindMerchant(".FACTORYQA", "FACTORY QA", "0");
    BindMerchant(".DQA", "DQA", "0");

    var HTMDAys = "<option value='DAO'>DAO </option><option value='DAS'>DAS</option><option value='DBS'>DBS</option>";
    HTMDAys += " <option value='DAPCD'>DAPCD</option> <option value='DBPCD'>DBPCD</option><option value='FDT'>FDT</option>";

    $(".DDLDaysType").html(HTMDAys);

    $("#tnaGeneration").jqGrid("clearGridData");
    for (var i = 1; i <= mydata.length; i++) {
        jQuery("#tnaGeneration").jqGrid('addRowData', i, mydata[i - 1]);
    }

    $('.CREATE').hide();
    $('.DeleteRow').hide();
    $(".ColourPrint").prop("disabled", true);
    $('.txttargetdate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");


    setTimeout(function () {

        var idDetails = jQuery("#tnaGeneration").getDataIDs();
        var Arrindex = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var rowno = j + 1;
            SelectAutoGridData(rowno);
        }
        $('.CREATE').show();
        $('.DeleteRow').show();
        $(".ColourPrint").prop("disabled", false);

    }, 3000);
    TargetDateChange();

}
function CreateDuplicate(row) {

    var GridJdata = new Array();
    var idDetails = jQuery("#tnaGeneration").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        GridJdata[Arrindex] = {
            "sLNO": parseFloat(Arrindex) + parseFloat(1)
                        , "ACt_Name": $("#DDLACt_Name-" + CurrRow).find('option:selected').text()
                        , "Dependent": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                        , "Default_Status": $("#DDLDefaultStatus-" + CurrRow).find('option:selected').text()//$('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                        , "DeptName": $("#DDLDeptName-" + CurrRow).find('option:selected').text()
                        , "Person": $("#DDLPerson-" + CurrRow).find('option:selected').text()
                        , "dAYS": $("#TextdAYS-" + CurrRow).val()
                        , "TARGETDATE": $("#TextTargetDate-" + CurrRow).val()
                        , "Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Status')
                        , "DaysType": $("#DDLDaysType-" + CurrRow).find('option:selected').val()
                        , "Print": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Print')
                        , "Colour": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour')
                        , "ACT_NM": $("#DDLACt_Name-" + CurrRow).find('option:selected').val()
                        , "DeptId": $("#DDLDeptName-" + CurrRow).find('option:selected').val()
                        , "PrintId": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'PrintId')
                        , "ColourId": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'ColourId')
                        , "USER_NM": $("#DDLPerson-" + CurrRow).find('option:selected').val()
                        , "Dependentm": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                        , "TARGETDATEm": $("#TextTargetDate-" + CurrRow).val()
                        , "dAYSm": $("#TextdAYS-" + CurrRow).val()
                        , "Res_Per_Type": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Res_Per_Type')
                        , "Colour_Wise": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour_Wise')
                        , "RBD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'RBD')
                        , "CAD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'CAD')
                        , "TEM_NM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'TEM_NM')
                        , "Default_Status": $("#DDLDefaultStatus-" + CurrRow).find('option:selected').val()//$('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                        , "DaysTypeM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DaysTypeM')
                        , "OrderID": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'OrderID')


        }

        if (row == CurrRow && RCount == 0) {
            j -= 1;
            RCount = 1;
        }

        Arrindex += 1;

    }
    return GridJdata;
}
function Delete(cellvalue, options, rowObject) {
    return '<img src="/images/del.png" title="DELETE" class="DeleteRow" onclick="DeleteRows(this,' + options.rowId + ')" />';
}
function DeleteRows(Ctrl, row) {


    $(".DeleteRow").hide();

    var GridJdata = new Array();
    var idDetails = jQuery("#tnaGeneration").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;

    $("#HDeleteColorFlag").val(1);

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        if (row == CurrRow) {
            continue;
        }

        GridJdata[Arrindex] = {
            "sLNO": parseFloat(Arrindex) + parseFloat(1)
                        , "ACt_Name": $("#DDLACt_Name-" + CurrRow).find('option:selected').text()
                        , "Dependent": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                        , "Default_Status": $("#DDLDefaultStatus-" + CurrRow).find('option:selected').val()//$('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                        , "DeptName": $("#DDLDeptName-" + CurrRow).find('option:selected').text()
                        , "Person": $("#DDLPerson-" + CurrRow).find('option:selected').text()
                        , "dAYS": $("#TextdAYS-" + CurrRow).val()
                        , "TARGETDATE": $("#TextTargetDate-" + CurrRow).val()
                        , "Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Status')
                        , "DaysType": $("#DDLDaysType-" + CurrRow).find('option:selected').val()
                        , "Print": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Print')
                        , "Colour": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour')
                        , "ACT_NM": $("#DDLACt_Name-" + CurrRow).find('option:selected').val()
                        , "DeptId": $("#DDLDeptName-" + CurrRow).find('option:selected').val()
                        , "PrintId": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'PrintId')
                        , "ColourId": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'ColourId')
                        , "USER_NM": $("#DDLPerson-" + CurrRow).find('option:selected').val()
                        , "Dependentm": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                        , "TARGETDATEm": $("#TextTargetDate-" + CurrRow).val()
                        , "dAYSm": $("#TextdAYS-" + CurrRow).val()
                        , "Res_Per_Type": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Res_Per_Type')
                        , "Colour_Wise": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour_Wise')
                        , "RBD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'RBD')
                        , "CAD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'CAD')
                        , "TEM_NM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'TEM_NM')
            // , "Default_Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                        , "DaysTypeM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DaysTypeM')
                        , "OrderID": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'OrderID')

        }


        Arrindex += 1;

    }


    $("#tnaGeneration").jqGrid("clearGridData");
    for (var i = 1; i <= GridJdata.length; i++) {
        jQuery("#tnaGeneration").jqGrid('addRowData', i, GridJdata[i - 1]);
    }

    $('.CREATE').hide();
    $('.DeleteRow').hide();
    $(".ColourPrint").prop("disabled", true);


    ActivityName();
    BindDepartment();
    //  BindUSER_RIGHT();


    BindMerchant(".PdMerchant", "PD", "0");
    BindMerchant(".ProdMerchant", "Prod", "0");
    BindMerchant(".Fabric", "Fabric", "0");
    BindMerchant(".Acc", "Acc", "0");
    BindMerchant(".FACTORYQA", "FACTORY QA", "0");
    BindMerchant(".DQA", "DQA", "0");

    var HTMDAys = "<option value='DAO'>DAO </option><option value='DAS'>DAS</option><option value='DBS'>DBS</option>";
    HTMDAys += " <option value='DAPCD'>DAPCD</option> <option value='DBPCD'>DBPCD</option><option value='FDT'>FDT</option>";

    $(".DDLDaysType").html(HTMDAys);


    $('.txttargetdate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    setTimeout(function () {

        var idDetails = jQuery("#tnaGeneration").getDataIDs();
        var Arrindex = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var rowno = j + 1;
            SelectAutoGridData(rowno);
        }

        $('.CREATE').show();
        $('.DeleteRow').show();
        $(".ColourPrint").prop("disabled", false);
    }, 3000);
    TargetDateChange();

}
function AddNewRowAddMode(InCurrRow) {

    var GridJdata = new Array();
    var idDetails = jQuery("#tnaGeneration").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];


        GridJdata[Arrindex] = {
            "sLNO": parseFloat(Arrindex) + parseFloat(1)
                        , "ACt_Name": $("#DDLACt_Name-" + CurrRow).find('option:selected').text()
                        , "Dependent": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                        , "Default_Status": $("#DDLDefaultStatus-" + CurrRow).find('option:selected').val()//$('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                        , "DeptName": $("#DDLDeptName-" + CurrRow).find('option:selected').text()
                        , "Person": $("#DDLPerson-" + CurrRow).find('option:selected').text()
                        , "dAYS": $("#TextdAYS-" + CurrRow).val()
                        , "TARGETDATE": $("#TextTargetDate-" + CurrRow).val()
                        , "Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Status')
                        , "DaysType": $("#DDLDaysType-" + CurrRow).find('option:selected').val()
                        , "Print": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Print')
                        , "Colour": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour')
                        , "ACT_NM": $("#DDLACt_Name-" + CurrRow).find('option:selected').val()
                        , "DeptId": $("#DDLDeptName-" + CurrRow).find('option:selected').val()
                        , "PrintId": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'PrintId')
                        , "ColourId": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'ColourId')
                        , "USER_NM": $("#DDLPerson-" + CurrRow).find('option:selected').val()
                        , "Dependentm": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                        , "TARGETDATEm": $("#TextTargetDate-" + CurrRow).val()
                        , "dAYSm": $("#TextdAYS-" + CurrRow).val()
                        , "Res_Per_Type": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Res_Per_Type')
                        , "Colour_Wise": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour_Wise')
                        , "RBD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'RBD')
                        , "CAD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'CAD')
                        , "TEM_NM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'TEM_NM')
            // , "Default_Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                        , "DaysTypeM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DaysTypeM')
                        , "OrderID": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'OrderID')
        }


        Arrindex += 1;

    }

    GridJdata[Arrindex] = {
        "sLNO": parseFloat(Arrindex) + parseFloat(1)
                       , "ACt_Name": $("#DDLActivity").find('option:selected').text()
                       , "Dependent": $("#DDLDependant").find('option:selected').val()
                       , "Default_Status": $("#DDLStatus").find('option:selected').text()
                       , "DeptName": $("#DDLDeptName").find('option:selected').text()
                       , "Person": $("#DDLMerchandiser").find('option:selected').val()
                       , "dAYS": $("#TxtDays").val()
                       , "TARGETDATE": $("#TextTargetDate").val()
                       , "Status": ''
                       , "DaysType": $("#DDLDaysType").find('option:selected').val()
                       , "Print": ''
                       , "Colour": ''
                       , "ACT_NM": $("#DDLActivity").find('option:selected').val()
                       , "DeptId": $("#DDLDeptName").find('option:selected').val()
                       , "PrintId": 0
                       , "ColourId": 0
                       , "USER_NM": $("#DDLMerchandiser").find('option:selected').val()
                       , "Dependentm": $("#DDLDependant").find('option:selected').val()
                       , "TARGETDATEm": $("#TextTargetDate").val()
                       , "dAYSm": $("#TxtDays").val()
                       , "Res_Per_Type": $("#DDLResPersonType").find('option:selected').val()
                       , "Colour_Wise": "0"
                       , "RBD": 1
                       , "CAD": 2
                       , "TEM_NM": ""
                       , "DaysTypeM": $("#DDLDaysType").find('option:selected').val()
                       , "OrderID": "0"

    }

    $("#tnaGeneration").jqGrid("clearGridData");
    for (var i = 1; i <= GridJdata.length; i++) {
        jQuery("#tnaGeneration").jqGrid('addRowData', i, GridJdata[i - 1]);
    }
    ActivityName();
    BindDepartment();

    BindMerchant(".PdMerchant", "PD", "0");
    BindMerchant(".ProdMerchant", "Prod", "0");
    BindMerchant(".Fabric", "Fabric", "0");
    BindMerchant(".Acc", "Acc", "0");
    BindMerchant(".FACTORYQA", "FACTORY QA", "0");
    BindMerchant(".DQA", "DQA", "0");

    //BindUSER_RIGHT();
    var HTMDAys = "<option value='DAO'>DAO </option><option value='DAS'>DAS</option><option value='DBS'>DBS</option>";
    HTMDAys += " <option value='DAPCD'>DAPCD</option> <option value='DBPCD'>DBPCD</option><option value='FDT'>FDT</option>";

    $(".DDLDaysType").html(HTMDAys);

    $('.txttargetdate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    setTimeout(function () {

        var idDetails = jQuery("#tnaGeneration").getDataIDs();
        var Arrindex = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var rowno = j + 1;
            SelectAutoGridData(rowno);
        }

    }, 3000);
    TargetDateChange();
}
//
function OrderWiseTimeandAction1() {

    var KEY_NO = $("#DDLKeyNo").find('option:selected').val();

    var Style = "0";
    if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
        Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;


    $('#tnaGenerationg').jqGrid('GridUnload')
    $("#tnaGenerationg").jqGrid({

        url: URL + "/OrderWiseTimeandAction1",
        mtype: 'POST',
        datatype: 'json',
        async: false,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KEY_NO: KEY_NO, Style: Style },

        colNames: ['Fabric', 'Print', 'Sel', 'Color', 'Sel', '', ''

        ],
        colModel: [
                    { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100, },
                    { name: 'Print', index: 'Print', align: 'Left', width: 100, },
                    { name: 'SelCheckFab', index: 'SelCheckFab', align: 'Left', width: 20, formatter: SelCheckFab },
                    { name: 'Color', index: 'Color', align: 'Left', width: 100, },
                    { name: 'SelCheckColour', index: 'SelCheckColour', align: 'Left', width: 20, formatter: SelCheckColour },
                    { name: 'PrintID', index: 'PrintID', align: 'Left', hidden: true, },
                    { name: 'ColourID', index: 'ColourID', align: 'Left', hidden: true, },

        ],

        height: 175,
        width: 415,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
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
    })

}
function Bindpremises() {

    $.ajax(
    {
        type: "GET",
        url: URL + "/Bindpremises",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {

            $.each(response.d, function () {
                $('#DDUnit').append($("<input type='checkbox' style='margin-left: 5px' id='ChkDivUNIT' onchange='CheckUnit(this)' class='cDivUNIT' name='DivUNIT'   value=" + this.values + " />&nbsp;&nbsp;" + this.idval + "<br/>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    }).done(function () {

        var val = $("#HCompcode").val();
        $(":checkbox").filter(function () {
            return this.value == val;
        }).prop("checked", "true");
        PremisesCheckBox()
    })
}
function CheckUnit(thisvalk) {
    PremisesCheckBox()
}
function PremisesCheckBox() {
    var text = "";
    var UNIT = "";
    $('.cDivUNIT:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        UNIT += $(this).val() + ',';
    });
    $("#TxUnit").val(text);
    $('#HMultiCompcode').val(UNIT)
    BindBuyer(0);
}
function BindBuyer(Buyer) {
    //var HCompcode = $('#HMultiCompcode').val();
    $("#DDLStyleNo").jqxComboBox('val', 0);
    //$("#DDLStyleNo").val(0).find('option:selected');
    $("#DDLKeyNo").val(0).find('option:selected');
    $("#DDLTemplate").val(0).find('option:selected');

    var HCompcode = $("#HCompcode").val();
    var ShippedStatus = $('input[type=radio][name=shipped]:checked').val()
    var Mode = $("#HaddEdit").val();
    var Temp_Type = $("#HTemp_Type").val();

    $('#DDLBuyer').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(HCompcode), ShippedStatus: JSON.stringify(ShippedStatus), Mode: JSON.stringify(Mode), Temp_Type: JSON.stringify(Temp_Type) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLBuyer').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                if (Buyer == this.idval)
                    $('#DDLBuyer').append($("<option></option>").attr("value", this.idval).text(this.values).attr("selected", "selected"));
                else
                    $('#DDLBuyer').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindStyle(BuyerID, StyleID) {
    //   var HCompcode = $('#HMultiCompcode').val();
    var SelStyle = '';//($("#TxtStyleNO").val() == "-Select-" ? "" : $("#TxtStyleNO").val());

    var HCompcode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Mode = $("#HaddEdit").val();
    var Temp_Type = $("#HTemp_Type").val();

    if (BuyerID != "0") {
        Buyer = BuyerID;
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStyle",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(HCompcode), Buyer: JSON.stringify(Buyer), Mode: JSON.stringify(Mode), SelStyle: JSON.stringify(SelStyle), Temp_Type: JSON.stringify(Temp_Type) },
        dataType: "json",
        async: false,
        success: function (response) {

            var sou = response.d;
            $("#DDLStyleNo").jqxComboBox({
                selectedIndex: 0, source: sou, selectionMode: "dropDownList", displayMember: "values", dropDownVerticalAlignment: 'bottom', autoComplete: true, searchMode: 'contains', placeHolder: 'Style ...'
                    , valueMember: "idval", dropDownWidth: 400, width: 130, height: 20, searchMode: 'containsignorecase',
            });

            //$('#DDLStyleNo').find('option').remove();
            //$('#DDLStyleNo').append($("<option></option>").attr("value", 0).text('-Select-'));
            //$.each(response.d, function () {
            //    $('#DDLStyleNo').append($("<option></option>").attr("value", this.idval).text(this.values));
            //});
            //ExpandDropdown("#DDLStyleNo", "#TxtStyleNO", "Style");

            if (StyleID != "0") {
                $("#DDLStyleNo").jqxComboBox('val', StyleID);
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindKeyNumber(BuyerID, StyleID, KeyNo) {
    var HCompcode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Temp_Type = $("#HTemp_Type").val();
    var Style = "0";
    if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
        Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;

    //  var Style = $("#DDLStyleNo").find('option:selected').val();
    var Mode = $("#HaddEdit").val();
    $('#DDLKeyNo').find('option').remove();

    if (BuyerID != "0") {
        Buyer = BuyerID;
        Style = StyleID;
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindKeyNumber",
        contentType: "application/json; charset=utf-8",
        data: {
            CompCode: JSON.stringify(HCompcode), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style)
            , Mode: JSON.stringify(Mode), Temp_Type: JSON.stringify(Temp_Type)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLKeyNo').find('option').remove();

            $('#DDLKeyNo').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                if (KeyNo == this.values)
                    $('#DDLKeyNo').append($("<option></option>").attr("value", this.idval).text(this.values).attr("selected", "selected"));
                else
                    $('#DDLKeyNo').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function Bindtemplate(Temp_Name) {

    $('#DDLTemplate').find('option').remove();
    var Temp_Type = $("#HTemp_Type").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/Bindtemplate",
        contentType: "application/json; charset=utf-8",
        data: { Temp_Type: JSON.stringify(Temp_Type) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLTemplate').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                if (Temp_Name.trim() == this.values.trim())
                    $('#DDLTemplate').append($("<option></option>").attr("value", this.idval).text(this.values).attr("selected", "selected"));
                else
                    $('#DDLTemplate').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function ActivityName() {

    $('.DDLACt_Name').find('option').remove();
    $('.DDLDependent').find('option').remove();
    var Temp_Type = $("#HTemp_Type").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/ActivityName",
        contentType: "application/json; charset=utf-8",
        data: { Temp_Type: JSON.stringify(Temp_Type) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('.DDLACt_Name').append($("<option></option>").attr("value", 0).text('-Select-'));
            $('.DDLDependent').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('.DDLACt_Name').append($("<option></option>").attr("value", this.idval).text(this.values));
                $('.DDLDependent').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindDepartment() {

    $('.DDLDeptName').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDepartment",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('.DDLDeptName').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('.DDLDeptName').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindUSER_RIGHT(UserclassName) {

    $('.' + UserclassName).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindUSER_RIGHT",
        contentType: "application/json; charset=utf-8",
        data: { UserclassName: JSON.stringify(UserclassName) },
        dataType: "json",
        async: false,
        success: function (response) {

            $('.' + UserclassName).append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('.' + UserclassName).append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
/// Ready Event
function DatePicker() {
    $('#txtorderdttac').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");

    $('#txtorderpcddt').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");
    $('#txtexfactorydate').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");
    $('#txtorderdate').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");
    $('#txtexcountrydate').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");

    $('#txtpcddateforbulk').datepicker({
        dateFormat: 'dd-M-yy',
        //beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");

    $('#txtexfactorydateBulk').datepicker({
        dateFormat: 'dd-M-yy',
        //beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");

    $('.txttargetdate').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");

}
function ReadyEventChangeEvent() {
    $('input[type=radio][name=shipped]').click(function () {
        BindBuyer(0);
    })
    $("#btnAddnew").click(function () {

        $("#DivAddNewRow").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 200,
            width: 800,
            title: "Add New Rows",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");
    });
    $("#BtnaddRow").click(function () {
        $("#HDeleteColorFlag").val(1);

        if (ValidateNewrecord() == false)
            return;
        $("#DivAddNewRow").dialog('close');

        var idDetails = jQuery("#tnaGeneration").getDataIDs().length;
        var Incren = idDetails + 1;
        AddNewRowAddMode(Incren);
    });
    function getQueryString(param) {
        var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');

        for (var i = 0; i < url.length; i++) {
            var urlparam = url[i].split('=');
            if (urlparam[0] == param) {
                return urlparam[1];
            }
        }
        return '';

    }

    $("#btnADD").click(function () {
        var Temp_Type = getQueryString('Temp_Type');
        if (Temp_Type != "")
            Temp_Type = "&Temp_Type=" + Temp_Type;

        window.location = '/TNA/TnaGeneration/Tna_generation.aspx?Mode=0' + Temp_Type;
        $("#HaddEdit").val(0);
        $(".BtnActive").removeClass('BtnActive').addClass('ButtonNormal');
        $(this).removeClass('ButtonNormal').addClass('BtnActive');

    })
    $("#btnEDIT").click(function () {

        var Temp_Type = getQueryString('Temp_Type');
        if (Temp_Type != "")
            Temp_Type = "&Temp_Type=" + Temp_Type;

        window.location = '/TNA/TnaGeneration/Tna_generation.aspx?Mode=1' + Temp_Type;
        $("#HaddEdit").val(1);
        $(".BtnActive").removeClass('BtnActive').addClass('ButtonNormal');
        $(this).removeClass('ButtonNormal').addClass('BtnActive');
    })
    $("#DDLBuyer").change(function () {
        $("#TxtStyleNO").val('-Select-');
        BindStyle(0, 0);
    })
    $("#DDLKeyNo").change(function () {
        KeyNoEvent();
    })
    $("#DDLTemplate").change(function () {
        TemplateEvent();
    })
    $("#DDLSampling").change(function () {
        ChangePersonAccoDept("PD MERCHANT", $(this).val());
    });
    $("#DDLProduction").change(function () {
        ChangePersonAccoDept("PROD MERCHANT", $(this).val());
    });
    $("#DDLFabcCordinator").change(function () {
        ChangePersonAccoDept("FAB CORDINATOR", $(this).val());
    });
    $("#DDLAccCordinator").change(function () {
        ChangePersonAccoDept("ACC CORDINATOR", $(this).val());
    });
    $("#btnViewSktch").click(function () {

        var DDLBuyer = $("#DDLBuyer").find('option:selected').val();
        if (DDLBuyer == "0" || DDLBuyer == "-Select-") {
            alert("Please Select Buyer")
            return;
        }
        var Style = "0";
        if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
            Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;

        //  var DDLStyle = $("#DDLStyleNo").find('option:selected').val();
        if (Style == "0" || Style == "-Select-") {
            alert("Please Select Style")
            return;
        }

        var url = "/ExportOrder/UpDation/IEStyleSMVUpdation/StyleSMVPopup.aspx?Buyer=" + DDLBuyer + "&Style=" + Style + "&OBGarments=1";
        var $dialog = $('<div id="ifrmaAddMode" ></div>')
               .html('<iframe id="ifrmaAddMode" style="border: 0px; " src="' + url + '" width="100%" height="100%"></iframe>')
               .dialog({
                   autoOpen: false,
                   modal: true,
                   height: 500,
                   width: 560,
                   title: '<label id="LblAddEdit" style="Padding-left:10px">View Sketch / Garments Pic</label>',
                   id: "ifrmaAddMode",
               });
        $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

    })
    $("#ImgeditTNAOrderDate").click(function () {

        var BuyerName = $("#DDLBuyer").find('option:selected').text();
        //   var StyleNo = $("#DDLStyleNo").find('option:selected').text();
        var StyleNo = "0";
        if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
            StyleNo = $("#DDLStyleNo").jqxComboBox('getSelectedItem').text;


        var KeyNo = $("#DDLKeyNo").find('option:selected').text();
        var OrderDate = $("#txtorderdttac").val();
        OrderDate = OrderDate.replace(' ', '-').replace(' ', '-');
        setTimeout(function () {
            $('#TxtConfirmOrderdate').datepicker({
                dateFormat: 'dd-M-yy',
                minDate: OrderDate,
                beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
            }).datepicker("setDate", OrderDate);

            $("#TxtConfirmBuyer").val(BuyerName);
            $("#TxtConfirmBuyer").attr('title', BuyerName);
            $("#TxtConfirmStyleNo").val(StyleNo);
            $("#TxtConfirmKeyNo").val(KeyNo);
            $("#TxtConfirmRecOrderdate").val(OrderDate);
            // $("#TxtConfirmOrderdate").val(OrderDate);
        }, 200);


        $("#DVOrderConfirmation").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 230,
            width: 320,
            title: "Order Confirmation Date",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

    });
    $("#BtnQuitConfirm").click(function () {
        $("#DVOrderConfirmation").dialog('close');
    });
    $("#BtnSaveConfirm").click(function () {
        if (Validatesave() == false)
            return;


        SaveConfirmationDate();
    });
    $("#btnSave").click(function () {
        if (Validatesave() == false)
            return;
        if (GridValidate() == false)
            return;

        $('<div></div>').appendTo('body')
    .html('<div><h4>Are you sure to save ?</h4></div>')
    .dialog({
        modal: true,
        title: 'Warning',
        zIndex: 10000,
        autoOpen: true,
        width: 200,
        resizable: false,
        buttons: {
            Confirm: function () {
                $("#btnSave").hide();
                SaveMainData();
                $(this).dialog("close");
                $("#btnPrint").show();
            },
            No: function () {
                $(this).dialog("close");
            }
        },
        close: function (event, ui) {
            $(this).remove();
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");


    });
    $("#btnCopy").click(function () {

        $("#DDLCopyStyle").val(0).find('option:selected');
        $("#DDLCopyKeyNUmber").val(0).find('option:selected');

        BindBuyerCopy();

        $("#DialogCopy").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 150,
            width: 400,
            title: "Copy Old Entry",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

    });
    $("#DDLCopyBuyer").change(function () {
        BindStyleCopy();
    });
    $("#DDLCopyStyle").change(function () {
        BindKeyNumberCopy();
    });
    $("#BtnCopyShow").click(function () {
        $("#DialogCopy").data('CopyFlag', 1);
        OrderWiseTimeandAction(0);
        $("#DialogCopy").dialog('close');

        BindMerchant("#DDLSampling", "PD", "0");
        BindMerchant("#DDLProduction", "Prod", "0");
        BindMerchant("#DDLFabcCordinator", "Fabric", "0");
        BindMerchant("#DDLAccCordinator", "Acc", "0");

    });
    $("#btnRepresh").click(function () {
        //  window.location = '/TNA/TnaGeneration/Tna_generation.aspx?Mode=0';
        location.reload();
    });
    $("#btnPrint").click(function () {
        PrintReport();
    });
    $("#btnDel").click(function () {

        $('<div></div>').appendTo('body')
              .html('<div><h4>Are you sure to Delete TNA ?</h4></div>')
              .dialog({
                  modal: true,
                  title: 'Warning',
                  zIndex: 10000,
                  autoOpen: true,
                  width: 210,
                  resizable: false,
                  buttons: {
                      Confirm: function () {
                          DeleteFromDatabase();
                          $(this).dialog("close");
                      },
                      No: function () {
                          $(this).dialog("close");
                      }
                  },
                  close: function (event, ui) {
                      $(this).remove();
                  }
              }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");


    });
    $("#DDLResPersonType").change(function () {
        var ResPerson = $("#DDLResPersonType").find('option:selected').val();
        if (ResPerson == 'PROD MERCHANT')
            BindMerchant("#DDLMerchandiser", "Prod", "0");
        if (ResPerson == 'PD MERCHANT')
            BindMerchant("#DDLMerchandiser", "PD", "0");
        if (ResPerson == 'FAB CORDINATOR')
            BindMerchant("#DDLMerchandiser", "Fabric", "0");
        if (ResPerson == 'ACC CORDINATOR')
            BindMerchant("#DDLMerchandiser", "Acc", "0");
    });
    //$("#TxtStyleNO").bind("keyup", function (e) {
    //    BindStyle();

    //});
    //$("#TxtStyleNO").bind("click", function (e) {
    //    ExpandDropdown("#DDLStyleNo", "#TxtStyleNO", "Style");
    //});
    //$("#DDLStyleNo").change(function () {
    //    $("#TxtStyleNO").val($(this).find('option:selected').text());
    //    BindKeyNumber();
    //})

    $("#DDLStyleNo").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindKeyNumber(0, 0, "");
            }
        }
    });

}

var AddDay = 0;
function SelectAutoGridData(CurrRow) {

    var ActVityId = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'ACT_NM');
    var Dependent = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Dependentm');
    var DeptId = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DeptId');
    var USER_NM = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'USER_NM');
    var DaysType = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DaysTypeM').trim();
    var dAYS = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'dAYSm');
    var TARGETDATE = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'TARGETDATEm');
    var Res_Per_Type = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Res_Per_Type')

    $("#TextTargetDate-" + CurrRow).val(TARGETDATE);

    $("#DDLACt_Name-" + CurrRow).val(ActVityId).find('option:selected');
    $("#DDLDependent-" + CurrRow).val(Dependent).find('option:selected');
    $("#DDLDeptName-" + CurrRow).val(DeptId).find('option:selected');

    $("#DDLDaysType-" + CurrRow).val(DaysType).find('option:selected');
    $("#TextdAYS-" + CurrRow).val(dAYS);

    var HaddEdit = $("#HaddEdit").val();
    var ColordelFlag = $("#HDeleteColorFlag").val();

    if (USER_NM != "0" && USER_NM != "") {
        $("#DDLPerson-" + CurrRow).val(USER_NM.trim()).find('option:selected');
    }
    else {
        //if (HaddEdit == 0 && ColordelFlag == 0) {
        //    var prodMerchandiser = $("#HProdMerchant").val();
        //    var MERCHANDISER = $("#HPMerchant").val();
        //    ChangePersonAccoDept("PD MERCHANT", MERCHANDISER);
        //    ChangePersonAccoDept("PROD MERCHANT", prodMerchandiser);
        //}
        //else {
        //    //  $("#DDLPerson-" + CurrRow).val(USER_NM).find('option:selected');
        //    ChangePersonAccoDept(Res_Per_Type, USER_NM);
        //}

        var prodMerchandiser = $("#HProdMerchant").val();
        var MERCHANDISER = $("#HPMerchant").val();
        ChangePersonAccoDept("PD MERCHANT", MERCHANDISER);
        ChangePersonAccoDept("PROD MERCHANT", prodMerchandiser);
    }
}

Date.prototype.AddDays = function (noOfDays) {
    this.setTime(this.getTime() + (noOfDays * (1000 * 60 * 60 * 24)));
    return this;
}
function restrictInput(myfield, e, restrictionType, checkdot) {

    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    if (e.keyCode == 37 || e.keyCode == 38 || e.keyCode == 39 || e.keyCode == 40 || e.keyCode == 45 || e.keyCode == 46)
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
function SelCheckFab(cellvalue, options, rowObject) {
    if (rowObject.ChkPrint == 1)
        return '<input type="checkbox" id="ChkSelPrint-' + options.rowId + '" Checked="Checked" class="ColourPrint" onchange="return ChangeColourPrint(this);"/>';
    else
        return '<input type="checkbox" id="ChkSelPrint-' + options.rowId + '" class="ColourPrint" onchange="return ChangeColourPrint(this);"/>';
}
function SelCheckColour(cellvalue, options, rowObject) {
    if (rowObject.ChkColor == 1)
        return '<input type="checkbox" id="ChkSelColour-' + options.rowId + '" Checked="Checked" onchange="return ChangeColourPrint(this);" />';
    else
        return '<input type="checkbox" id="ChkSelColour-' + options.rowId + '" class="ColourPrint" onchange="return ChangeColourPrint(this);" />';
}
function BindMerchant(Ctrl, Type, SelVal) {

    var KeyNo = $("#DDLKeyNo").find('option:selected').val();

    $(Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMerchant",
        contentType: "application/json; charset=utf-8",
        data: { KeyNo: JSON.stringify(KeyNo), Type: JSON.stringify(Type) },
        dataType: "json",
        async: false,
        success: function (response) {
            $(Ctrl).append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                if (SelVal == this.idval)
                    $(Ctrl).append($("<option selected='true'></option>").attr("value", this.idval).text(this.values));
                else
                    $(Ctrl).append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindTNADetails() {

    var KeyNo = $("#DDLKeyNo").find('option:selected').val();
    var Compcode = $("#HCompcode").val();
    var Style = "0";
    if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
        Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindTNADetail",
        contentType: "application/json; charset=utf-8",
        data: { KeyNo: JSON.stringify(KeyNo), Compcode: JSON.stringify(Compcode), Style: JSON.stringify(Style) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $("#txtorderdttac").val(this.ORDER_DATE);
                $("#txtorderpcddt").val(this.pcd);
                $("#txtexfactorydate").val(this.ExfactoryDAte);
                $("#txtorderdate").val(this.ORDER_DATE);
                $("#txtexcountrydate").val(this.ExCountryDate);

                $("#txtpcddateforbulk").val(this.pcd_Bulk);
                $("#txtexfactorydateBulk").val(this.ExfactoryDate_Bulk);

                $("#txtquantity").val(this.Qty);
                $("#lblfrStyle").text(this.FRStyle);

                $("#HProdMerchant").val(this.prodMerchandiser);
                $("#HPMerchant").val(this.MERCHANDISER);
                $("#txtDays").val(this.Days);

            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}

function ChangePersonAccoDept(Dept, selValue) {
    var GridJdata = new Array();
    var idDetails = jQuery("#tnaGeneration").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var Res_Per_Type = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Res_Per_Type')
        if (Dept == Res_Per_Type) {
            $("#DDLPerson-" + CurrRow).val(selValue).find('option:selected');
        }
    }
}

function ChangeColourPrint(Ctrl) {
    $(".ColourPrint").prop("disabled", true);


    var GridJdata = new Array();
    var idDetails = jQuery("#tnaGeneration").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;
    var Actid = 0;
    var ColorCount = 0;
    $("#HDeleteColorFlag").val(1);

    var OrderWiseIDArray = "";

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var idDetailssmall = jQuery("#tnaGenerationg").getDataIDs();

        if (Actid != $("#DDLACt_Name-" + CurrRow).find('option:selected').val()) {
            Actid = $("#DDLACt_Name-" + CurrRow).find('option:selected').val();

            if ($('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour_Wise') == 0) {

                GridJdata[Arrindex] = {
                    "sLNO": parseFloat(Arrindex) + parseFloat(1)
                                , "ACt_Name": $("#DDLACt_Name-" + CurrRow).find('option:selected').text()
                                , "Dependent": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                                , "Default_Status": $("#DDLDefaultStatus-" + CurrRow).find('option:selected').val()// $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                                , "DeptName": $("#DDLDeptName-" + CurrRow).find('option:selected').text()
                                , "Person": $("#DDLPerson-" + CurrRow).find('option:selected').text()
                                , "dAYS": $("#TextdAYS-" + CurrRow).val()
                                , "TARGETDATE": $("#TextTargetDate-" + CurrRow).val()
                                , "Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Status')
                                , "DaysType": $("#DDLDaysType-" + CurrRow).find('option:selected').val()
                                , "Print": ""
                                , "Colour": ""
                                , "ACT_NM": $("#DDLACt_Name-" + CurrRow).find('option:selected').val()
                                , "DeptId": $("#DDLDeptName-" + CurrRow).find('option:selected').val()
                                , "PrintId": 0
                                , "ColourId": 0
                                , "USER_NM": $("#DDLPerson-" + CurrRow).find('option:selected').val()
                                , "Dependentm": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                                , "TARGETDATEm": $("#TextTargetDate-" + CurrRow).val()
                                , "dAYSm": $("#TextdAYS-" + CurrRow).val()
                                , "Res_Per_Type": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Res_Per_Type')
                                , "Colour_Wise": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour_Wise')
                                , "RBD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'RBD')
                                , "CAD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'CAD')
                                , "TEM_NM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'TEM_NM')
                    // , "Default_Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                                , "DaysTypeM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DaysTypeM')
                                , "OrderID": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'OrderID')

                }
                Arrindex += 1;
            }
            else {


                //if (j == 0 || ColorCount != 0) {

                ColorCount = 0;
                for (var k = 0; k < idDetailssmall.length; k++) {
                    var Curr1 = idDetailssmall[k];
                    var ColorWise = "";
                    var PrintWise = "";
                    var ColorIDWise = "0";
                    var PrintIDWise = "0";

                    if ($("#ChkSelColour-" + Curr1).is(':checked') || $("#ChkSelPrint-" + Curr1).is(':checked')) {

                        ColorCount = ColorCount + 1;
                        if ($("#ChkSelColour-" + Curr1).is(':checked')) {
                            ColorWise = $('#tnaGenerationg').jqGrid('getCell', Curr1, 'Color')
                            ColorIDWise = $('#tnaGenerationg').jqGrid('getCell', Curr1, 'ColourID')
                            ColorIDWise = ColorIDWise == "" ? "0" : ColorIDWise;
                        }
                        if ($("#ChkSelPrint-" + Curr1).is(':checked')) {
                            PrintWise = $('#tnaGenerationg').jqGrid('getCell', Curr1, 'Print')
                            PrintIDWise = $('#tnaGenerationg').jqGrid('getCell', Curr1, 'PrintID')
                            PrintIDWise = PrintIDWise == "" ? "0" : PrintIDWise;
                        }

                        if ($('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour_Wise') != 0) {
                            var OrderID = 0;
                            OrderID = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'OrderID');

                            if (OrderWiseIDArray.indexOf(OrderID) < 0 && OrderID != 0)
                                OrderWiseIDArray = OrderWiseIDArray + "," + OrderID;
                            else
                                OrderID = 0;

                            GridJdata[Arrindex] = {
                                "sLNO": parseFloat(Arrindex) + parseFloat(1)
                                           , "ACt_Name": $("#DDLACt_Name-" + CurrRow).find('option:selected').text()
                                           , "Dependent": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                                           , "Default_Status": $("#DDLDefaultStatus-" + CurrRow).find('option:selected').val() //$('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                                           , "DeptName": $("#DDLDeptName-" + CurrRow).find('option:selected').text()
                                           , "Person": $("#DDLPerson-" + CurrRow).find('option:selected').text()
                                           , "dAYS": $("#TextdAYS-" + CurrRow).val()
                                           , "TARGETDATE": $("#TextTargetDate-" + CurrRow).val()
                                           , "Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Status')
                                           , "DaysType": $("#DDLDaysType-" + CurrRow).find('option:selected').val()
                                           , "Print": PrintWise
                                           , "Colour": ColorWise
                                           , "ACT_NM": $("#DDLACt_Name-" + CurrRow).find('option:selected').val()
                                           , "DeptId": $("#DDLDeptName-" + CurrRow).find('option:selected').val()
                                           , "PrintId": PrintIDWise
                                           , "ColourId": ColorIDWise
                                           , "USER_NM": $("#DDLPerson-" + CurrRow).find('option:selected').val()
                                           , "Dependentm": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                                           , "TARGETDATEm": $("#TextTargetDate-" + CurrRow).val()
                                           , "dAYSm": $("#TextdAYS-" + CurrRow).val()
                                           , "Res_Per_Type": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Res_Per_Type')
                                           , "Colour_Wise": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour_Wise')
                                           , "RBD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'RBD')
                                           , "CAD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'CAD')
                                           , "TEM_NM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'TEM_NM')
                                // , "Default_Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                                           , "DaysTypeM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DaysTypeM')
                                           , "OrderID": OrderID

                            }
                        }
                        Arrindex += 1;
                    }

                }
                //}

                if (ColorCount == 0) {
                    GridJdata[Arrindex] = {
                        "sLNO": parseFloat(Arrindex) + parseFloat(1)
                                         , "ACt_Name": $("#DDLACt_Name-" + CurrRow).find('option:selected').text()
                                         , "Dependent": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                                         , "Default_Status": $("#DDLDefaultStatus-" + CurrRow).find('option:selected').val()//$('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                                         , "DeptName": $("#DDLDeptName-" + CurrRow).find('option:selected').text()
                                         , "Person": $("#DDLPerson-" + CurrRow).find('option:selected').text()
                                         , "dAYS": $("#TextdAYS-" + CurrRow).val()
                                         , "TARGETDATE": $("#TextTargetDate-" + CurrRow).val()
                                         , "Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Status')
                                         , "DaysType": $("#DDLDaysType-" + CurrRow).find('option:selected').val()
                                         , "Print": ''
                                         , "Colour": ''
                                         , "ACT_NM": $("#DDLACt_Name-" + CurrRow).find('option:selected').val()
                                         , "DeptId": $("#DDLDeptName-" + CurrRow).find('option:selected').val()
                                         , "PrintId": '0'
                                         , "ColourId": '0'
                                         , "USER_NM": $("#DDLPerson-" + CurrRow).find('option:selected').val()
                                         , "Dependentm": $("#DDLDependent-" + CurrRow).find('option:selected').val()
                                         , "TARGETDATEm": $("#TextTargetDate-" + CurrRow).val()
                                         , "dAYSm": $("#TextdAYS-" + CurrRow).val()
                                         , "Res_Per_Type": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Res_Per_Type')
                                         , "Colour_Wise": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Colour_Wise')
                                         , "RBD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'RBD')
                                         , "CAD": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'CAD')
                                         , "TEM_NM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'TEM_NM')
                        //, "Default_Status": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'Default_Status')
                                         , "DaysTypeM": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DaysTypeM')
                                         , "OrderID": $('#tnaGeneration').jqGrid('getCell', CurrRow, 'OrderID')


                    }
                    Arrindex += 1;
                }
            }

        }
    }

    $("#tnaGeneration").jqGrid("clearGridData");
    for (var i = 1; i <= GridJdata.length; i++) {
        jQuery("#tnaGeneration").jqGrid('addRowData', i, GridJdata[i - 1]);
    }
    $('.CREATE').hide();
    $('.DeleteRow').hide();
    ActivityName();
    BindDepartment();
    // BindUSER_RIGHT();


    BindMerchant(".PdMerchant", "PD", "0");
    BindMerchant(".ProdMerchant", "Prod", "0");
    BindMerchant(".Fabric", "Fabric", "0");
    BindMerchant(".Acc", "Acc", "0");
    BindMerchant(".FACTORYQA", "FACTORY QA", "0");
    BindMerchant(".DQA", "DQA", "0");

    var HTMDAys = "<option value='DAO'>DAO </option><option value='DAS'>DAS</option><option value='DBS'>DBS</option>";
    HTMDAys += " <option value='DAPCD'>DAPCD</option> <option value='DBPCD'>DBPCD</option><option value='FDT'>FDT</option>";

    $(".DDLDaysType").html(HTMDAys);

    $('.txttargetdate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");


    var prodMerchandiser = $("#HProdMerchant").val();
    var MERCHANDISER = $("#HPMerchant").val();

    setTimeout(function () {
        var idDetails = jQuery("#tnaGeneration").getDataIDs();
        var Arrindex = 0;



        for (var j = 0; j < idDetails.length; j++) {
            var rowno = j + 1;
            SelectAutoGridData(rowno);
        }


        TargetDateChange();
        $(".ColourPrint").prop("disabled", false);
        $('.CREATE').show();
        $('.DeleteRow').show();

    }, 3000);

    ChangePersonAccoDept("PD MERCHANT", MERCHANDISER);
    ChangePersonAccoDept("PROD MERCHANT", prodMerchandiser);

}
function TargetDateChange() {

    var OrderDate = "";
    var idDetails = jQuery("#tnaGeneration").getDataIDs();
    for (var k = 0; k < idDetails.length; k++) {
        CurrRow = k + 1;
        var Dependent = $("#DDLDependent-" + CurrRow).find('option:selected').text();
        var DaysType = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'DaysTypeM');
        var PD_DepndDt = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'PD_DepndDt');

        AddDay = $("#TextdAYS-" + CurrRow).val();
        if (PD_DepndDt.trim() != '') {

            var dateNew = new Date(PD_DepndDt);
            dateNew.AddDays(AddDay);
            dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
            $("#TextTargetDate-" + CurrRow).val(dateNew);
        }
        else if ((DaysType.trim() == 'DAO' || DaysType.trim() == 'DAS')) {

            if (Dependent != '' && Dependent != '-Select-') {
                if (Dependent == 'ORDER CONFIRMATION')
                    OrderDate = $("#txtorderdttac").val().replace('-', ' ').replace('-', ' ');
                else {
                    for (var i = 0; i < idDetails.length; i++) {
                        var CurrsecRow = i + 1;
                        var ActivitysecName = $("#DDLACt_Name-" + CurrsecRow).find('option:selected').text();
                        if (Dependent == ActivitysecName)
                            OrderDate = $("#TextTargetDate-" + CurrsecRow).val().replace('-', ' ').replace('-', ' ');
                    }
                }
                if (OrderDate != "") {
                    var dateNew = new Date(OrderDate);
                    dateNew.AddDays(AddDay);
                    dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
                    $("#TextTargetDate-" + CurrRow).val(dateNew);
                }
            }
        }
        else if (DaysType.trim() == 'DBS') {
            var ExfactoryDate = $("#txtexfactorydate").val().replace('-', ' ').replace('-', ' ');
            var dateNew = new Date(ExfactoryDate);
            dateNew.AddDays(-AddDay);
            dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
            $("#TextTargetDate-" + CurrRow).val(dateNew);
        }

        else if (DaysType.trim() == 'DBO') {
            var OrderDate = $("#TextTargetDate-" + CurrRow).val().replace('-', ' ').replace('-', ' ');
            var dateNew = new Date(OrderDate);
            dateNew.AddDays(-AddDay);
            dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
            $("#TextTargetDate-" + CurrRow).val(dateNew);
        }
        else if (DaysType.trim() == 'DAPCD') {
            var PCD = $("#txtorderpcddt").val().replace('-', ' ').replace('-', ' ');
            var dateNew = new Date(PCD);
            dateNew.AddDays(AddDay);
            dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
            $("#TextTargetDate-" + CurrRow).val(dateNew);
        }

        else if (DaysType.trim() == 'DBPCD') {
            var PCD = $("#txtorderpcddt").val().replace('-', ' ').replace('-', ' ');
            var dateNew = new Date(PCD);
            dateNew.AddDays(-AddDay);
            dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
            $("#TextTargetDate-" + CurrRow).val(dateNew);
        }

        else if (DaysType.trim() == 'FDT') {
            var OLdTARGETDATE = $('#tnaGeneration').jqGrid('getCell', CurrRow, 'TARGETDATEm');
            $("#TextTargetDate-" + CurrRow).val(OLdTARGETDATE);
        }
    }
}
function ChangeACt_Name(Ctrl, rOWiD) {
    TargetDateChange();
}
function ChangeDependent(Ctrl, rOWiD) {
    TargetDateChange();
}
function targetDateChange(Ctrl, rOWiD) {
    TargetDateChange();
}
function daysChange(Ctrl, rOWiD) {
    TargetDateChange();
}
function SaveConfirmationDate() {

    var Compcode = $("#HCompcode").val();
    var KeyNumber = $("#TxtConfirmKeyNo").val();
    var Confirmdate = $("#TxtConfirmOrderdate").val();
    if (Confirmdate == '') {
        alert('Please enter valid Confirm Date !');
        return;
    }
    var Style = "0";
    if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
        Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;

    $.ajax({
        type: 'POST',
        url: URL + "/SaveConfirmDate",
        data: "{KeyNumber:" + JSON.stringify(KeyNumber) + ",Style:" + JSON.stringify(Style) + ",Compcode:" + JSON.stringify(Compcode) + ",ConfirmationDate:" + JSON.stringify(Confirmdate) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != 0) {
                alert('Confirmation Date Updated successfully !');
                $("#txtorderdttac").val(Confirmdate);
                TargetDateChange();
            }
        },
        error: function (textStatus, errorThrown) {
            alert('Something going wrong  !');
        }

    });
}
function SaveMainData() {

    var GridMaindata = GetMainGridJsonData();
    var Temp_Type = $("#HTemp_Type").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) + ",Temp_Type:" + JSON.stringify(Temp_Type) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != 0) {
                alert('Record Saved Successfully !');
                var AutoSave = $("#HAutoSave").val();
                if (AutoSave == 0)
                    PrintReport();

            }
        },
        error: function (textStatus, errorThrown) {
            alert('Something going wrong  !');
        }

    });
}
function GetMainGridJsonData() {
    var GridJdata = new Array();
    var idDetails = jQuery("#tnaGeneration").getDataIDs();


    var Countarr = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRownO = idDetails[j];
        if ($("#DDLDefaultStatus-" + CurrRownO).find('option:selected').val().trim() == "YES") {
            //if ($('#tnaGeneration').jqGrid('getCell', idDetails[j], 'Default_Status').trim() == "YES") {

            var Style = "0";
            if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
                Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;

            GridJdata[Countarr] = {

                "KEY_NO": $("#DDLKeyNo").find('option:selected').text()
                , "EDPNO": ""
                , "COMPANY": $("#HCompID").val()
                , "BUYER": $("#DDLBuyer").find("option:selected").val()
                , "MERCHANDISER": $("#DDLPerson-" + CurrRownO).find('option:selected').val()
                , "QUANTITY": $('#txtquantity').val()
                , "STYLE_NO": Style //$('#DDLStyleNo').find("option:selected").val()
                , "PONO": ""
                , "ORDERDATE": $('#txtorderdttac').val()
                , "SHIPMENTDATE": $('#txtexfactorydate').val()
                , "TEM_NM": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'TEM_NM')
                , "SRNO": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'sLNO')
                , "ACT_NAME": $('#DDLACt_Name-' + CurrRownO).find('option:selected').val()
                , "DEPT_NM": $('#DDLDeptName-' + CurrRownO).find('option:selected').val()
                , "USER_NM": $("#HUId").val()
                , "TARGETDATE": $('#TextTargetDate-' + CurrRownO).val()
                , "RBD": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'RBD')
                , "CAD": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'CAD')
                , "CDATE": ""
                , "DAYS": $('#TextdAYS-' + CurrRownO).val()
                , "start_date": ""
                , "reminddate": ""
                , "Status": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'Status')
                , "First_Del_Date": $('#txtexfactorydate').val()
                , "Second_Del_Date": $('#txtexcountrydate').val()
                , "Act_Complete_Date": ""
                , "ActPlannedDate": ""
                , "PCD": $('#txtorderpcddt').val()
                , "DaysType": $('#DDLDaysType-' + CurrRownO).find('option:selected').val()
                , "CompCode": $("#HCompcode").val()
                , "D_Dependent": $('#DDLDependent-' + CurrRownO).find('option:selected').val()
                , "Colour": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'ColourId')
                , "Print": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'PrintId')
                , "Pcd_Bulk": $('#txtpcddateforbulk').val()
                , "Ex_Factory_Bulk": $('#txtexfactorydateBulk').val()
                , "Res_per_type": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'Res_Per_Type')
                , "OrderID": $('#tnaGeneration').jqGrid('getCell', idDetails[j], 'OrderID')
            }
            Countarr += 1;
        }
    }

    return GridJdata;
}
function BindBuyerCopy() {
    //var HCompcode = $('#HMultiCompcode').val();
    var HCompcode = $("#HCompcode").val();
    var ShippedStatus = $('input[type=radio][name=shipped]:checked').val()
    var Mode = 1;
    $('#DDLCopyBuyer').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(HCompcode), ShippedStatus: JSON.stringify(ShippedStatus), Mode: JSON.stringify(Mode) },
        dataType: "json",
        success: function (response) {
            $('#DDLCopyBuyer').append($("<option selected='selected'></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('#DDLCopyBuyer').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindStyleCopy() {
    //   var HCompcode = $('#HMultiCompcode').val();
    var HCompcode = $("#HCompcode").val();
    var Buyer = $("#DDLCopyBuyer").find('option:selected').val();
    var Mode = 1;
    $('#DDLCopyStyle').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStyle",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(HCompcode), Buyer: JSON.stringify(Buyer), Mode: JSON.stringify(Mode), SelStyle: JSON.stringify('') },
        dataType: "json",
        success: function (response) {
            $('#DDLCopyStyle').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('#DDLCopyStyle').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindKeyNumberCopy() {
    var HCompcode = $("#HCompcode").val();
    var Buyer = $("#DDLCopyBuyer").find('option:selected').val();
    var Style = $("#DDLCopyStyle").find('option:selected').val();
    var Mode = 1;
    $('#DDLCopyKeyNUmber').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindKeyNumber",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(HCompcode), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Mode: JSON.stringify(Mode) },
        dataType: "json",
        success: function (response) {
            $('#DDLCopyKeyNUmber').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('#DDLCopyKeyNUmber').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function Validatesave() {
    var Buyer = $("#DDLBuyer").find('option:selected').val();
    var Style = "0";
    if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
        Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;

    //   var Style = $("#DDLStyleNo").find('option:selected').val();
    var KeyNo = $("#DDLKeyNo").find('option:selected').val();
    var OrderDateTNa = $("#txtorderdttac").val();
    var PCDDate = $("#txtorderpcddt").val();
    var ExFactoryDate = $("#txtexfactorydate").val();
    var OrderDate = $("#txtorderdate").val();
    var ExCountryDate = $("#txtexcountrydate").val();
    var PCDBulk = $("#txtpcddateforbulk").val();
    var ExfactoryBulk = $("#txtexfactorydateBulk").val();
    var Quantity = $("#txtquantity").val();
    if (Buyer == 0 || Buyer == '-Select-' || Buyer == '') {
        alert('Please select Buyer !');
        return false;
    }

    if (Style == 0 || Style == '-Select-' || Style == '') {
        alert('Please select Style !');
        return false;
    }

    if (KeyNo == 0 || KeyNo == '-Select-' || KeyNo == '') {
        alert('Please select Key Number !');
        return false;
    }

    if (OrderDateTNa == '') {
        alert('Please select Order TNA Date !');
        return false;
    }

    if (PCDDate == '') {
        alert('Please select Order PCD Date !');
        return false;
    }

    if (ExFactoryDate == '') {
        alert('Please select Order Ex-Factory Date !');
        return false;
    }
    if (OrderDate == '') {
        alert('Please select  Order Date !');
        return false;
    }
    if (ExCountryDate == '') {
        alert('Please select Ex-Country Date !');
        return false;
    }
    if (PCDBulk == '') {
        alert('Please select PCD Bulk Date !');
        return false;
    }
    if (ExfactoryBulk == '') {
        alert('Please select Ex-Factory Bulk Date !');
        return false;
    }
    if (Quantity == '' || Quantity == 0) {
        alert('Please enter Quantity !');
        return false;
    }
}
function GridValidate() {
    var idDetails = jQuery("#tnaGeneration").getDataIDs();
    var Arrindex = 0;
    var CheckActivity = 1;
    var CheckDependant = 1;
    var CheckDept = 1;
    var CheckPerson = 1;
    var CheckDays = 1;
    var CheckTargetDate = 1;
    var CheckDaysType = 1;
    if (idDetails.length == 0) {
        alert('Nothing to save !');
        return false;
    }
    for (var j = 0; j < idDetails.length; j++) {
        var RowNO = j + 1;
        var ActivityId = $("#DDLACt_Name-" + RowNO).find('option:selected').val();
        var DepenDant = $("#DDLDependent-" + RowNO).find('option:selected').val();
        var DeptName = $("#DDLDeptName-" + RowNO).find('option:selected').val();
        var Person = $("#DDLPerson-" + RowNO).find('option:selected').val();
        var Days = $("#TextdAYS-" + RowNO).val();
        var TargetDate = $("#TextTargetDate-" + RowNO).val();
        var DaysType = $("#DDLDaysType-" + RowNO).find('option:selected').val();
        if (ActivityId == 0) {
            CheckActivity = 0;
        }
        if (DepenDant == 0) {
            CheckDependant = 0;
        }
        if (DeptName == 0) {
            CheckDept = 0;
        }
        if (Person == 0) {
            CheckPerson = 0;
        }
        if (Days == '') {
            CheckDays = 0;
        }
        if (TargetDate == '') {
            CheckTargetDate = 0;
        }
        if (DaysType == "") {
            CheckDaysType = 0;
        }

    }
    if (CheckActivity == 0) {
        alert('Please select Activity !');
        return false;
    }

    //if (CheckDependant == 0) {
    //    alert('Please select Dependant !');
    //    return false;
    //}
    if (CheckDept == 0) {
        alert('Please select Department !');
        return false;
    }
    if (CheckPerson == 0) {
        alert('Please select Merchandiser !');
        return false;
    }
    if (CheckDays == 0) {
        alert('Please enter Days !');
        return false;
    }
    if (CheckTargetDate == 0 && ActivityId != 1160 && ActivityId != 1161) {
        alert('Please enter Target Date !');
        return false;
    }
    if (CheckDaysType == 0) {
        alert('Please Select Days Type !');
        return false;
    }



}
function SetHiddenActivityDetail(RowNo, ActivityId) {


    $.ajax(
    {
        type: "GET",
        url: URL + "/ActivityDetail",
        contentType: "application/json; charset=utf-8",
        data: { ActivityId: JSON.stringify(ActivityId) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLCopyKeyNUmber').append($("<option></option>").attr("value", this.idval).text(this.values));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function PrintReport() {
    var KeyNo = $("#DDLKeyNo").find('option:selected').text();

    var URL = "";

    if (KeyNo == '') {
        alertWithoutNotice('Please select Key Number !');
        return;
    }

    var Temp_Type = $("#HTemp_Type").val();

    var Style = "0";
    if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
        Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;

    URL = "/Reports/TNAReport.aspx?KeyNo=" + KeyNo + "&Style=" + Style + "&Temp_Type=" + Temp_Type;

    var $dialog = $('<div></div>')
                  .html('<iframe style="border: 0px; " src="' + URL + '" width="100%" height="100%"></iframe>')
                  .dialog({
                      autoOpen: true,
                      modal: true,
                      height: 800,
                      width: 900,
                      title: "TNA Report"
                  }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");



}
function DeleteFromDatabase() {
    var Key_No = $("#DDLKeyNo").find('option:selected').text();
    var Compcode = $("#HCompcode").val();

    var Style = "0";
    if ($("#DDLStyleNo").jqxComboBox('getSelectedItem') != null)
        Style = $("#DDLStyleNo").jqxComboBox('getSelectedItem').value;

    var Temp_Type = $("#HTemp_Type").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/Deleterecord",
        contentType: "application/json; charset=utf-8",
        data: { KeyNo: JSON.stringify(Key_No), Style: JSON.stringify(Style), Compcode: JSON.stringify(Compcode), Temp_Type: JSON.stringify(Temp_Type) },
        dataType: "json",
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record deleted successfully !');
            }
            else {
                alert('Some error occured !');
            }

        },
        failure: function (errMsg) {
            alert('Some error occured !');
        }
    });

}
function ValidateNewrecord() {
    var Activity = $("#DDLActivity").find('option:selected').val();
    var Dependant = $("#DDLDependant").find('option:selected').val();
    var Department = $("#DDLDeptName").find('option:selected').val();
    var Merchant = $("#DDLMerchandiser").find('option:selected').val();
    var Days = $("#TxtDays").val();
    var TargetDate = $("#TextTargetDate").val();
    var Resperson = $("#DDLResPersonType").find('option:selected').val();

    if (Activity == 0) {
        alert('Please select Activity !');
        return false;
    }

    if (Dependant == 0) {
        alert('Please select Dependant  !');
        return false;
    }

    if (Department == 0) {
        alert('Please select Department  !');
        return false;
    }

    if (Merchant == 0) {
        alert('Please select Merchant  !');
        return false;
    }
    if (Days == 0 || Days == '') {
        alert('Please enter Days  !');
        return false;
    }

    if (TargetDate == '') {
        alert('Please enter Target Date  !');
        return false;
    }

    if (Resperson == 0) {
        alert('Please select Res. Per. Type  !');
        return false;
    }
}
$(document).click(function (e) {
    $("#Clone1").remove();
    //  $("select[name*='Clone1']").remove();

});
function ExpandDropdown(DDlCtrl, TxtCtrl, Eventtype) {
    setTimeout(function () {
        $("#Clone1").remove();
        $("#Clone1").remove();
        var $target = $(DDlCtrl);// $("#DDLParty");
        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });

        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        $clone.val($target.val()).css({
            overflow: "auto",
            position: 'absolute',
            'z-index': 9999,
            left: $target.offset().left,
            top: $target.offset().top + $target.outerHeight(),
            width: $target.outerWidth() + 50,
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            CallingFunction(Eventtype);
            return false;

        }).on('click blur', function () {
            $(this).remove();
        }).on('click keypress', function () {
            $target.val($clone.val());
            CallingFunction(Eventtype);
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


    }, 500);

}
function CallingFunction(EventType) {
    if (EventType == "Style") {
        BindKeyNumber();
        $("#DDLKeyNo").find('option:selected');
    }


}
function KeyNoEvent() {
    $("#DDLSampling").val(0).find('option:selected');
    $("#DDLProduction").val(0).find('option:selected');
    $("#DDLFabcCordinator").val(0).find('option:selected');
    $("#DDLAccCordinator").val(0).find('option:selected');

    var HaddEdit = $("#HaddEdit").val()
    if (HaddEdit == 1) {
        OrderWiseTimeandAction(HaddEdit);
        $("#btnPrint").show();
        var DeletePer = $("#HDelPer").val();
        if (DeletePer == 1) {
            $("#btnDel").show();
        }
    }
    OrderWiseTimeandAction1();
    BindTNADetails();

    BindMerchant("#DDLSampling", "PD", "0");
    BindMerchant("#DDLProduction", "Prod", "0");
    BindMerchant("#DDLFabcCordinator", "Fabric", "0");
    BindMerchant("#DDLAccCordinator", "Acc", "0");
   

    if ($("#DDLKeyNo").find('option:selected').val() != "0") {
        $("#ImgeditTNAOrderDate").show();
    }
    else {
        $("#ImgeditTNAOrderDate").hide();
    }

}

function TemplateEvent() {
    $("#HDeleteColorFlag").val(0);
    $("#DDLSampling").val(0).find('option:selected');
    $("#DDLProduction").val(0).find('option:selected');
    $("#DDLFabcCordinator").val(0).find('option:selected');
    $("#DDLAccCordinator").val(0).find('option:selected');
    var HaddEdit = $("#HaddEdit").val()
    if (HaddEdit == 0) {
        OrderWiseTimeandAction(HaddEdit);
        // OrderWiseTimeandAction1();
    }
}

function saveAuto() {
    if (Validatesave() == false)
        return;
    if (GridValidate() == false)
        return;

    SaveMainData();
}
