var URL = "ProductionEnteryReceiving.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var STYLE_Number = "";
var Holdstyle = "";
var SetWidth = "28px";

$(document).ready(function () {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $("#DDLFromParty").change(function () {
        var DDLFromParty = $(this).find("option:selected").text();
        $("#lblAliasName").text(DDLFromParty);
        BindMaimGrid();
    });
    $('#txtPartyChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
        // minDate:0,
    }).datepicker("setDate", "0");

    $("#btnSavepop").click(function () {
        //var Check = CheckSession();
        //var number = Check.replace(/[^0-9]/g, '')
        //if (number == 0)
        //    return;

        //var txtCost = $("#txtCost").val();
        //if (txtCost == "0") {
        //    alert('Approx Cost Can not be blank');
        //    return false;
        //}
        //var HtxtoldCost = $("#HtxtoldCost").text();
        //if (((parseFloat(HtxtoldCost) + 5) < parseFloat(txtCost)) && parseFloat(HtxtoldCost) > 0) {
        //    alert('Old rate is  "' + float.Parse(HtxtoldCost) + '" for this style ');
        //    return;
        //}
        //var lblchallanno = $("#lblGenchallaneno").text();

        //if (lblchallanno == "") {
        //    alert('Challan Number Can Not Be Blank');
        //    return;
        //}
        //SaveProduction();
        //$('#PopupAwingJobWorkCost').dialog('close');
    })
    $("#DDLChno").change(function () {
        Rebindalllable();
    });
    $("#btnSave").click(function () {

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        var JDDLFromParty = $("#DDLFromParty").find("option:selected").val();
        if (JDDLFromParty == "0") {
            alert('Data Can Not Be Saved Without Jobber.Please Select Jobber From List.')
            return false;
        }
        var selRowIds = jQuery('#FabricationRecieved').jqGrid('getGridParam', 'selarrrow');
        if (selRowIds == 0) {
            alert('Please select at least one record.')
            return false;
        }
        GetApproxCostRate();
       // var LblAddEdit = $("#LblAddEdit").text();
       // var lblChalanno = $("#lblGenchallaneno").text();
        SaveProduction();
        //var HtxtoldCost = $("#HtxtoldCost").text();
        //if (HtxtoldCost == "False") {
        //    PopupAwingJobWorkCost();
        //} else {
        //    SaveProduction();
        //}
    })
    $("#cb_FabricationRecieved").click(function () {

        var idDetails = jQuery("#FabricationRecieved").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var id = j + 1;
            CheckValueCalclulate(id);
        }
    })

});
function OnLoadQueryString(CompCode, RPremises, RDate, Rdep_id, RLineNO, RHour, SloginCompCode, RProcess_code, Rpr_recieveall, Rpr_ordercode, RStyles, RtxtDeliveryDate,
    RstyleName, Rkey_number, RlblBuyer, depart, RprocessName, Username, Type, Jobber, ChOrdNo) {

    GenerateChallaneNO(CompCode, RDate, Rkey_number, Rdep_id);

    $("#HtxtSCompCode").text(CompCode);
    $("#HtxtRPremises").text(RPremises);
    $("#HtxtRDate").text(RDate);
    $("#HtxtRdep_id").text(Rdep_id);
    $("#HtxtRLineNO").text(RLineNO);
    $("#HtxtRHour").text(RHour);
    $("#HtxtSloginCompCode").text(SloginCompCode);
    $("#HtxtRProcess_code").text(RProcess_code);
    $("#HtxtRpr_recieveall").text(Rpr_recieveall);
    $("#HtxtRpr_ordercode").text(Rpr_ordercode);
    $("#HtxtRStyles").text(RStyles);
    $("#Htxtusername").text(Username);
    $("#HtxtType").text(Type);
    $("#HCHordno").text(ChOrdNo);

    $("#txtDate").val(RDate);
    $("#lblPremises").text(RPremises);
    $("#lblBuyer").text(RlblBuyer);
    $("#txtDeliveryDate").val(RtxtDeliveryDate);
    $("#lblKeynumber").text(Rkey_number);
    $("#LblOrderName").text(RprocessName);
    $("#lblStyle").text(RstyleName);


    if (Type.trim() == "Size_entry") {
        LblAddEdit = "ADD MODE";
        $("#LblAddEdit").text(LblAddEdit);
        BindFromParty();
        BindToParty();
        BindMaimGrid();
        $("#hideChallanno").show();
        $(".Jobordername").hide();
        $("#txtareaREmark").val("");
        $("#txtPartyChallanno").val("");

    }
    else {
        LblAddEdit = "EDITI MODE";
        $("#LblAddEdit").text(LblAddEdit);
        REBindFromParty();
        BindToParty();
        $('#DDLFromParty option[value=' + Jobber + ']').attr('selected', 'selected');
        BindOrderNo();
        var JDDLFromParty = $("#DDLFromParty").find("option:selected").text();
        $("#lblAliasName ").text(JDDLFromParty);
        $("#hideChallanno").hide();
        $(".Jobordername").show();
        setTimeout(function () {
            Rebindalllable();
        }, 1000)
        ReBindMaimGrid();
        $("#DDLFromParty").attr('disabled', 'disabled');
        $("#DDLChno").attr('disabled', 'disabled');
        $('#DDLChno option[value=' + ChOrdNo + ']').attr('selected', 'selected');
        $("#DDLFromPartYY").attr('disabled', 'disabled');

    }
    //

    if (Rdep_id == "45") {
        $("#lblJobber").hide();
        $("#lblfromParty").show();
        $("#lblAliasNamen").hide();
        $("#lblToParty").show();
        $("#lblAliasName").hide();
        $("#DivFromPart").show();

    } else {

        $("#lblJobber").show();
        $("#lblfromParty").hide();
        $("#lblAliasNamen").show();
        $("#lblToParty").hide();
        $("#lblAliasName").show();
        $("#DivFromPart").hide();

    }

}
function BindFromParty() {

    var JCompCode = $("#HtxtSCompCode").text();
    var JRpr_ordercode = $("#HtxtRpr_ordercode").text();
    var JRStyles = $("#HtxtRStyles").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindFromParty",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(JCompCode), pr_ordercode: JSON.stringify(JRpr_ordercode), Style: JSON.stringify(JRStyles), },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLFromParty').append($("<option></option>").attr("value", this.NAMEID).text(this.NAME));
            });
            $("#DDLFromParty").prop('selectedIndex', 1);
            BindAlliasName();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindToParty() {

    var HtxtRdep_id = $("#HtxtRdep_id").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/JobberTOParty",
        contentType: "application/json; charset=utf-8",
        data: { Dept_ID: JSON.stringify(HtxtRdep_id) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLFromPartYY').append($("<option></option>").attr("value", this.TONAME).text(this.TONAMEID));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindAlliasName() {

    var JCompCode = $("#HtxtSCompCode").text();
    var JDDLFromParty = $("#DDLFromParty").find("option:selected").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindAliasName",
        contentType: "application/json; charset=utf-8",
        data: { FormParty: JSON.stringify(JDDLFromParty), Compcode: JSON.stringify(JCompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                var AliasName = "";
                AliasName = this.Alias;
                if (AliasName != 0) {
                    $("#lblAliasName ").text(AliasName);
                } else {
                    var JDDLFromParty = $("#DDLFromParty").find("option:selected").text();
                    $("#lblAliasName ").text(JDDLFromParty);
                }

                $("#HtxtoldCost").text(this.unitinhouse);
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GenerateChallaneNO(CompCode, RDate, Rkey_number, Rdep_id) {
    $.ajax(
    {
        type: "GET",
        url: URL + "/GenerateChallanNo",
        contentType: "application/json; charset=utf-8",
        data: { compcode: JSON.stringify(CompCode), date: JSON.stringify(RDate), keyNo: JSON.stringify(Rkey_number), Dep_id: JSON.stringify(Rdep_id) },
        dataType: "json",
        async: false,
        success: function (r) {
            $("#lblGenchallaneno").text(r.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindMaimGrid() {

    var jRPremises = $("#HtxtRPremises").text();
    var jRDate = $("#HtxtRDate").text();
    var jRdep_id = $("#HtxtRdep_id").text();
    var jRLineNO = $("#HtxtRLineNO").text();
    var jRHour = $("#HtxtRHour").text();
    var jSloginCompCode = $("#HtxtSloginCompCode").text();
    var jRProcess_code = $("#HtxtRProcess_code").text();
    var jRpr_recieveall = $("#HtxtRpr_recieveall").text();
    var jRpr_ordercode = $("#HtxtRpr_ordercode").text();
    var jRStyles = $("#HtxtRStyles").text();
    var JDDLFromParty = $("#DDLFromParty").find("option:selected").val();
    var jcolor = "";
    var jprint = "";
    var JKey_number = $("#lblKeynumber").text();


    $('#FabricationRecieved').jqGrid('GridUnload')
    $("#FabricationRecieved").jqGrid({
        url: URL + '/FABRICATIONRECEIVED',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Premisess: jRPremises, Date: jRDate, Dept_ID: jRdep_id, LineNo: jRLineNO, HourNO: jRHour, styleid: jRStyles, clr: jcolor,
            prnt: jprint, LoginCompCode: jSloginCompCode, ProcessCode: jRProcess_code, prordercode: jRpr_ordercode, prrecievecode: jRpr_recieveall,
            FormParty: JDDLFromParty, Key_number: JKey_number
        },
        colNames: [
            'Order No',
            '<label class="hreader1">Style<br/><br/>Key NO</label>',
            '<label class="hreader1">PO NO<br/><br/>EDP NO</label>',
            '<label class="hreader1">Print<br/><br/>Colour</label>',
            'Ex Factory<br/> Date',
            '',
            '<label id="Hlbls1" class="GridHeaderQtylbl">S1</label><br/><label id="lbls1" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls2" class="GridHeaderQtylbl">S2</label><br/><label id="lbls2" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls3" class="GridHeaderQtylbl">S3</label><br/><label id="lbls3" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls4" class="GridHeaderQtylbl">S4</label><br/><label id="lbls4" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls5" class="GridHeaderQtylbl">S5</label><br/><label id="lbls5" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls6" class="GridHeaderQtylbl">S6</label><br/><label id="lbls6" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls7" class="GridHeaderQtylbl">S7</label><br/><label id="lbls7" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls8" class="GridHeaderQtylbl">S8</label><br/><label id="lbls8" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls9" class="GridHeaderQtylbl">S9</label><br/><label id="lbls9" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls10" class="GridHeaderQtylbl">S10</label><br/><label id="lbls10" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls11" class="GridHeaderQtylbl">S11</label><br/><label id="lbls11" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls12" class="GridHeaderQtylbl">S12</label> <br/><label id="lbls12" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls13" class="GridHeaderQtylbl">S12</label><br/><label id="lbls13" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls14" class="GridHeaderQtylbl">S14</label> <br/><label id="lbls14" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls15" class="GridHeaderQtylbl">S15</label> <br/>  <label id="lbls15" class="GridHeaderQtyTextBox">0</label>',
            '<label style=" color: #09F;">Total</label><br/><label id="lbltl" style="color:red" class="lbltotalQty">0</label>',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'ORderNO', index: 'ORderNO', align: 'left', width: 70, editable: false },
                    { name: 'styleNo', index: 'styleNo', align: 'left', width: 60, editable: false, formatter: lblStyleKeyNuber },
                    { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: 70, editable: false, formatter: lblPOEdp },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 60, editable: false, formatter: lblprintColor },
                    { name: 'New_Ex_Factory', index: 'New_Ex_Factory', align: 'center', width: 70, editable: false, },
                    { name: '', index: '', align: 'left', width: 30, editable: false, formatter: LblBalne, },
                    { name: 'BAlQTy_s1', index: 'BAlQTy_s1', align: 'center', width: 35, formatter: TextBoxS1, editable: false, },
                    { name: 'BAlQTy_s2', index: 'BAlQTy_s2', align: 'center', width: 35, formatter: TextBoxS2, editable: false, },
                    { name: 'BAlQTy_s3', index: 'BAlQTy_s3', align: 'center', width: 35, formatter: TextBoxS3, editable: false, },
                    { name: 'BAlQTy_s4', index: 'BAlQTy_s4', align: 'center', width: 35, formatter: TextBoxS4, editable: false, },
                    { name: 'BAlQTy_s5', index: 'BAlQTy_s5', align: 'center', width: 35, formatter: TextBoxS5, editable: false, },
                    { name: 'BAlQTy_s6', index: 'BAlQTy_s6', align: 'center', width: 35, formatter: TextBoxS6, editable: false, },
                    { name: 'BAlQTy_s7', index: 'BAlQTy_s7', align: 'center', width: 35, formatter: TextBoxS7, editable: false, },
                    { name: 'BAlQTy_s8', index: 'BAlQTy_s8', align: 'center', width: 35, formatter: TextBoxS8, editable: false, },
                    { name: 'BAlQTy_s9', index: 'BAlQTy_s9', align: 'center', width: 35, formatter: TextBoxS9, editable: false, },
                    { name: 'BAlQTy_s10', index: 'BAlQTy_s10', align: 'center', width: 35, formatter: TextBoxS10, editable: false, },
                    { name: 'BAlQTy_s11', index: 'BAlQTy_s11', align: 'center', width: 35, formatter: TextBoxS11, editable: false, },
                    { name: 'BAlQTy_s12', index: 'BAlQTy_s12', align: 'center', width: 35, formatter: TextBoxS12, editable: false, },
                    { name: 'BAlQTy_s13', index: 'BAlQTy_s13', align: 'center', width: 35, formatter: TextBoxS13, editable: false, },
                    { name: 'BAlQTy_s14', index: 'BAlQTy_s14', align: 'center', width: 35, formatter: TextBoxS14, editable: false, },
                    { name: 'BAlQTy_s15', index: 'BAlQTy_s15', align: 'center', width: 35, formatter: TextBoxS15, editable: false, },
                    { name: 'TotalQty', index: 'TotalQty', align: 'center', editable: false, formatter: lblTotal1, width: 45, },


                    { name: 'keyNo', index: 'keyNo', align: 'center', hidden: true, },
                    { name: 'StyleID', index: 'StyleID', align: 'center', hidden: true, editable: false, },
                    { name: 'COLOUR', index: 'COLOUR', align: 'center', hidden: true, editable: false, },
                    { name: 'PRINT', index: 'PRINT', align: 'center', hidden: true, editable: false, },
                    { name: 'ColorName', index: 'ColorName', align: 'left', width: 50, editable: false, hidden: true },
                    { name: 'CurrentQty_S1', index: 'CurrentQty_S1', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S2', index: 'CurrentQty_S2', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S3', index: 'CurrentQty_S3', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S4', index: 'CurrentQty_S4', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S5', index: 'CurrentQty_S5', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S6', index: 'CurrentQty_S6', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S7', index: 'CurrentQty_S7', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S8', index: 'CurrentQty_S8', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S9', index: 'CurrentQty_S9', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S10', index: 'CurrentQty_S10', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S11', index: 'CurrentQty_S11', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S12', index: 'CurrentQty_S12', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S13', index: 'CurrentQty_S13', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S14', index: 'CurrentQty_S14', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S15', index: 'CurrentQty_S15', align: 'center', hidden: true, editable: false, },
                    { name: 'edpNo', index: 'edpNo', align: 'left', width: 1, editable: false, hidden: true },
                    { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 1, editable: false, hidden: true, },

        ],
        pager: '#FRPagging',
        viewrecords: true,
        height: 350,
        width: 980,
        rowNum: 1200,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        multiselect: true,
        cmTemplate: { sortable: false },
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        onSelectRow: function (id) {
            CheckValueCalclulate(id);
            var check = $("#jqg_FabricationRecieved_" + id + "").prop('checked') == true;
            if (check == false) {
                $("#cb_FabricationRecieved").prop('checked', false);
            }
            var FabricationRecieved = jQuery("#FabricationRecieved").getDataIDs().length;
            var selRowIds = jQuery('#FabricationRecieved').jqGrid('getGridParam', 'selarrrow');
            if (selRowIds.length == FabricationRecieved) {
                $("#cb_FabricationRecieved").prop('checked', true);
            }
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {
            ChangeSizeOFGrid();
            CalclulateOnload();
        },
    });
}
function lblStyleKeyNuber(cellvalue, options, rowObject) {
    return '<lable styele="color:red" id="lbl1Style-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + '<lable styele="color:red" id="lbl1Key-' + options.rowId + '">' + rowObject.keyNo + '</lable> '
}
function lblPOEdp(cellvalue, options, rowObject) {
    return '<lable styele="color:red" id="lbl1Pono-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + '<lable styele="color:red" id="lbl1edpNo-' + options.rowId + '">' + rowObject.edpNo + '</lable> '
}
function lblprintColor(cellvalue, options, rowObject) {
    var Printvalue = "";
    var Obj = "";
    var Color = "";

    if (cellvalue == null) {
        Printvalue = "";
    } else {
        Printvalue = cellvalue;
    }
    Obj = rowObject.ColorName
    if (Obj == null) {
        Color = "";
    } else {
        Color = rowObject.ColorName
    }

    return '<lable styele="color:red" id="lbl1Print-' + options.rowId + '">' + Printvalue + '</lable> </Br> </Br>'
    + '<lable styele="color:red" id="lbl1Color-' + options.rowId + '">' + Color + '</lable> '
}
var Celno = 1;
function TextBoxS1(cellvalue, options, rowObject) {

    Celno = 1;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS1-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none;text-align: right;" tabindex="0" id="Txts1-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,1)"  onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';
    }
    return '<lable id="lblQtyS1-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
           + ' <input type="text" value="0"  tabindex="0" id="Txts1-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,1)"  onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';
}
function TextBoxS2(cellvalue, options, rowObject) {
    Celno = 2;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS2-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="1" id="Txts2-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,2)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';
    }
    return '<lable id="lblQtyS2-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
           + ' <input type="text" value="0" tabindex="1" id="Txts2-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,2)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';
}
function TextBoxS3(cellvalue, options, rowObject) {
    Celno = 3;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS3-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="2" id="Txts3-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,3)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS3-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" tabindex="2" id="Txts3-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,3)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

}
function TextBoxS4(cellvalue, options, rowObject) {
    Celno = 4;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS4-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="3" id="Txts4-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,4)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';
    }
    return '<lable id="lblQtyS4-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
          + ' <input type="text" value="0" tabindex="3" id="Txts4-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,4)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS5(cellvalue, options, rowObject) {
    Celno = 5;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS5-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="4" id="Txts5-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,5)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS5-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" tabindex="4" id="Txts5-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,5)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

}
function TextBoxS6(cellvalue, options, rowObject) {
    Celno = 6;
    if (cellvalue == 0) {
        return ' <lable id="lblQtyS6-' + options.rowId + '" style="display:none">' + cellvalue + '</lable></Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="5" id="Txts6-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,6)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

    }
    return ' <lable id="lblQtyS6-' + options.rowId + '">' + cellvalue + '</lable></Br> </Br>'
                + ' <input type="text"  value="0" tabindex="5" id="Txts6-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,6)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

}
function TextBoxS7(cellvalue, options, rowObject) {
    Celno = 7;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS7-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="6"  id="Txts7-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,7)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';
    }
    return '<lable id="lblQtyS7-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" tabindex="6" value="0" id="Txts7-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,7)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

}
function TextBoxS8(cellvalue, options, rowObject) {
    Celno = 8;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS8-' + options.rowId + '" style="display:none" >' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="7" id="Txts8-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,8)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';
    }
    return '<lable id="lblQtyS8-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="7" id="Txts8-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,8)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

}
function TextBoxS9(cellvalue, options, rowObject) {
    Celno = 9;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS9-' + options.rowId + '" style="display:none" >' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="8" id="Txts9-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,9)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS9-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" tabindex="8" id="Txts9-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,9)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';

}
function TextBoxS10(cellvalue, options, rowObject) {
    Celno = 10;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS10-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="9" id="Txts10-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,10)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS10-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="9" id="Txts10-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,10)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

}
function TextBoxS11(cellvalue, options, rowObject) {
    Celno = 11;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS11-' + options.rowId + '"  style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="10" id="Txts11-' + options.rowId + '" class="txtgrid" maxlength="4" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,11)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS11-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0"  tabindex="10" id="Txts11-' + options.rowId + '" class="txtgrid" maxlength="4" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,11)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

}
function TextBoxS12(cellvalue, options, rowObject) {
    Celno = 12;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS12-' + options.rowId + '"  style="display:none">' + cellvalue + '</lable></Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="11" id="Txts12-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,12)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS12-' + options.rowId + '">' + cellvalue + '</lable></Br> </Br>'
    + ' <input type="text" value="0" tabindex="11" id="Txts12-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,12)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';

}
function TextBoxS13(cellvalue, options, rowObject) {
    Celno = 13;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS13-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="12" id="Txts13-' + options.rowId + '" maxlength="4"  class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,13)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS13-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="12" id="Txts13-' + options.rowId + '" maxlength="4"  class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,13)" onkeypress="return restrictInput(this, event, integerOnly);" style="width:' + SetWidth + '" />';

}
function TextBoxS14(cellvalue, options, rowObject) {
    Celno = 14;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS14-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="13" id="Txts14-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,14)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS14-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="13" id="Txts14-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,14)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';

}
function TextBoxS15(cellvalue, options, rowObject) {
    Celno = 15;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS15-' + options.rowId + '"style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="texts15" style="display:none" tabindex="14" id="Txts15-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,15)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';

    }
    return '<lable id="lblQtyS15-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="texts15" tabindex="14" id="Txts15-' + options.rowId + '" maxlength="4" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',' + cellvalue + ', this,15)" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidth + '" />';

}
function LblBalne(cellvalue, options, rowObject) {

    return '<lable id="lbl-' + options.rowId + '" Style="color:#2E6E9E;font-weight: bold;">BQty </lable> </Br> </Br>'
    + '<lable id="lbl-' + options.rowId + '" Style="color:#2E6E9E;font-weight: bold;">CQty</lable> '
}
function lblTotal1(cellvalue, options, rowObject) {

    return '<lable style="color:red" id="lbltotal1-' + options.rowId + '">0</lable> </Br> </Br>'
    + '<lable style="color:red" id="lbltotal2-' + options.rowId + '">0</lable> '
}
function lblTotal(cellvalue, options, rowObject) {

    return '<lable styele="color:red" id="lbltotal1-' + options.rowId + '">0</lable> </Br> </Br>'
    + '<lable styele="color:red" id="lbltotal2-' + options.rowId + '">' + cellvalue + '</lable> '
}
function CalclulateOnload() {

    var idDetails = jQuery("#FabricationRecieved").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var txtId1 = $('#lblQtyS1-' + CurrRow).text() == "" ? "0" : $('#lblQtyS1-' + CurrRow).text();
        var txtId2 = $('#lblQtyS2-' + CurrRow).text() == "" ? "0" : $('#lblQtyS2-' + CurrRow).text();
        var txtId3 = $('#lblQtyS3-' + CurrRow).text() == "" ? "0" : $('#lblQtyS3-' + CurrRow).text();
        var txtId4 = $('#lblQtyS4-' + CurrRow).text() == "" ? "0" : $('#lblQtyS4-' + CurrRow).text();
        var txtId5 = $('#lblQtyS5-' + CurrRow).text() == "" ? "0" : $('#lblQtyS5-' + CurrRow).text();
        var txtId6 = $('#lblQtyS6-' + CurrRow).text() == "" ? "0" : $('#lblQtyS6-' + CurrRow).text();
        var txtId7 = $('#lblQtyS7-' + CurrRow).text() == "" ? "0" : $('#lblQtyS7-' + CurrRow).text();
        var txtId8 = $('#lblQtyS8-' + CurrRow).text() == "" ? "0" : $('#lblQtyS8-' + CurrRow).text();
        var txtId9 = $('#lblQtyS9-' + CurrRow).text() == "" ? "0" : $('#lblQtyS9-' + CurrRow).text();
        var txtId10 = $('#lblQtyS10-' + CurrRow).text() == "" ? "0" : $('#lblQtyS10-' + CurrRow).text();
        var txtId11 = $('#lblQtyS11-' + CurrRow).text() == "" ? "0" : $('#lblQtyS11-' + CurrRow).text();
        var txtId12 = $('#lblQtyS12-' + CurrRow).text() == "" ? "0" : $('#lblQtyS12-' + CurrRow).text();
        var txtId13 = $('#lblQtyS13-' + CurrRow).text() == "" ? "0" : $('#lblQtyS13-' + CurrRow).text();
        var txtId14 = $('#lblQtyS14-' + CurrRow).text() == "" ? "0" : $('#lblQtyS14-' + CurrRow).text();
        var txtId15 = $('#lblQtyS15-' + CurrRow).text() == "" ? "0" : $('#lblQtyS15-' + CurrRow).text();


        var TotalRowCurrQty = parseFloat(txtId1) + parseFloat(txtId2) + parseFloat(txtId3) + parseFloat(txtId4) + parseFloat(txtId5) + parseFloat(txtId6)
            + parseFloat(txtId7) + parseFloat(txtId8) + parseFloat(txtId9) + parseFloat(txtId10) + parseFloat(txtId11) + parseFloat(txtId12) + parseFloat(txtId13)
            + parseFloat(txtId14) + parseFloat(txtId15);
        if (TotalRowCurrQty != "") {
            var CtrlTot = '#lbltotal1-' + CurrRow;
            $(CtrlTot).text(parseFloat(TotalRowCurrQty));
        }
    }
}
function CheckValueCalclulate(id) {

    //  var selRowIds = jQuery('#FabricationRecieved').jqGrid('getGridParam', 'selarrrow');
    //  var CurrowId = jQuery('#FabricationRecieved').jqGrid('getGridParam', 'selrow');
    var CurrRow = id;
    // var idDetails = jQuery("#GridProdOrder").getDataIDs();


    // for (var i = 0; i < idDetails.length; i++) {

    //   var Currn = i + 1;

    //    alert(Currn);
    //}

    //alert(selRowIds.length);
    //   alert(checkuncke ck);
    // var selRowIds = jQuery('#FabricationRecieved').jqGrid('getGridParam', 'selrow');

    //var check = $("#jqg_FabricationRecieved_" + CurrowId + "");
    //alert(check)

    var check = $("#jqg_FabricationRecieved_" + CurrRow + "").prop('checked') == true;

    var totalcalrow1 = 0;
    var totalcalrow2 = 0;
    var totalcalrow3 = 0;
    var totalcalrow4 = 0;
    var totalcalrow5 = 0;
    var totalcalrow6 = 0;
    var totalcalrow7 = 0;
    var totalcalrow8 = 0;
    var totalcalrow9 = 0;
    var totalcalrow10 = 0;
    var totalcalrow11 = 0;
    var totalcalrow12 = 0;
    var totalcalrow13 = 0;
    var totalcalrow14 = 0;
    var totalcalrow15 = 0;

    if (check == true) {

        var txtId1 = $('#lblQtyS1-' + CurrRow).text();
        var txtId2 = $('#lblQtyS2-' + CurrRow).text();
        var txtId3 = $('#lblQtyS3-' + CurrRow).text();
        var txtId4 = $('#lblQtyS4-' + CurrRow).text();
        var txtId5 = $('#lblQtyS5-' + CurrRow).text();
        var txtId6 = $('#lblQtyS6-' + CurrRow).text();
        var txtId7 = $('#lblQtyS7-' + CurrRow).text();
        var txtId8 = $('#lblQtyS8-' + CurrRow).text();
        var txtId9 = $('#lblQtyS9-' + CurrRow).text();
        var txtId10 = $('#lblQtyS10-' + CurrRow).text();
        var txtId11 = $('#lblQtyS11-' + CurrRow).text();
        var txtId12 = $('#lblQtyS12-' + CurrRow).text();
        var txtId13 = $('#lblQtyS13-' + CurrRow).text();
        var txtId14 = $('#lblQtyS14-' + CurrRow).text();
        var txtId15 = $('#lblQtyS15-' + CurrRow).text();


        totalcalrow1 += parseFloat(txtId1);
        totalcalrow2 += parseFloat(txtId2);
        totalcalrow3 += parseFloat(txtId3);
        totalcalrow4 += parseFloat(txtId4);
        totalcalrow5 += parseFloat(txtId5);
        totalcalrow6 += parseFloat(txtId6);
        totalcalrow7 += parseFloat(txtId7);
        totalcalrow8 += parseFloat(txtId8);
        totalcalrow9 += parseFloat(txtId9);
        totalcalrow10 += parseFloat(txtId10);
        totalcalrow11 += parseFloat(txtId11);
        totalcalrow12 += parseFloat(txtId12);
        totalcalrow13 += parseFloat(txtId13);
        totalcalrow14 += parseFloat(txtId14);
        totalcalrow15 += parseFloat(txtId15);


        $('#Txts1-' + CurrRow).val(txtId1);
        $('#Txts2-' + CurrRow).val(txtId2);
        $('#Txts3-' + CurrRow).val(txtId3);
        $('#Txts4-' + CurrRow).val(txtId4);
        $('#Txts5-' + CurrRow).val(txtId5);
        $('#Txts6-' + CurrRow).val(txtId6);
        $('#Txts7-' + CurrRow).val(txtId7);
        $('#Txts8-' + CurrRow).val(txtId8);
        $('#Txts9-' + CurrRow).val(txtId9);
        $('#Txts10-' + CurrRow).val(txtId10);
        $('#Txts11-' + CurrRow).val(txtId11);
        $('#Txts12-' + CurrRow).val(txtId12);
        $('#Txts13-' + CurrRow).val(txtId13);
        $('#Txts14-' + CurrRow).val(txtId14);
        $('#Txts15-' + CurrRow).val(txtId15);


        $("#lbls1").text(totalcalrow1);
        $("#lbls2").text(totalcalrow2);
        $("#lbls3").text(totalcalrow3);
        $("#lbls4").text(totalcalrow4);
        $("#lbls5").text(totalcalrow5);
        $("#lbls6").text(totalcalrow6);
        $("#lbls7").text(totalcalrow7);
        $("#lbls8").text(totalcalrow8);
        $("#lbls9").text(totalcalrow9);
        $("#lbls10").text(totalcalrow10);
        $("#lbls11").text(totalcalrow11);
        $("#lbls12").text(totalcalrow12);
        $("#lbls13").text(totalcalrow13);
        $("#lbls14").text(totalcalrow14);
        $("#lbls15").text(totalcalrow15);


        var txtchk1 = ($('#Txts1-' + CurrRow).val() == "" ? "0" : $('#Txts1-' + CurrRow).val());
        var txtchk2 = ($('#Txts2-' + CurrRow).val() == "" ? "0" : $('#Txts2-' + CurrRow).val());
        var txtchk3 = ($('#Txts3-' + CurrRow).val() == "" ? "0" : $('#Txts3-' + CurrRow).val());
        var txtchk4 = ($('#Txts4-' + CurrRow).val() == "" ? "0" : $('#Txts4-' + CurrRow).val());
        var txtchk5 = ($('#Txts5-' + CurrRow).val() == "" ? "0" : $('#Txts5-' + CurrRow).val());
        var txtchk6 = ($('#Txts6-' + CurrRow).val() == "" ? "0" : $('#Txts6-' + CurrRow).val());
        var txtchk7 = ($('#Txts7-' + CurrRow).val() == "" ? "0" : $('#Txts7-' + CurrRow).val());
        var txtchk8 = ($('#Txts8-' + CurrRow).val() == "" ? "0" : $('#Txts8-' + CurrRow).val());
        var txtchk9 = ($('#Txts9-' + CurrRow).val() == "" ? "0" : $('#Txts9-' + CurrRow).val());
        var txtchk10 = ($('#Txts10-' + CurrRow).val() == "" ? "0" : $('#Txts10-' + CurrRow).val());
        var txtchk11 = ($('#Txts11-' + CurrRow).val() == "" ? "0" : $('#Txts11-' + CurrRow).val());
        var txtchk12 = ($('#Txts12-' + CurrRow).val() == "" ? "0" : $('#Txts12-' + CurrRow).val());
        var txtchk13 = ($('#Txts13-' + CurrRow).val() == "" ? "0" : $('#Txts13-' + CurrRow).val());
        var txtchk14 = ($('#Txts14-' + CurrRow).val() == "" ? "0" : $('#Txts14-' + CurrRow).val());
        var txtchk15 = ($('#Txts15-' + CurrRow).val() == "" ? "0" : $('#Txts15-' + CurrRow).val());

        var TotalRowCurrQty = parseFloat(txtchk1) + parseFloat(txtchk2) + parseFloat(txtchk3) + parseFloat(txtchk4) + parseFloat(txtchk5) + parseFloat(txtchk6) + parseFloat(txtchk7) + parseFloat(txtchk8) + parseFloat(txtchk9) + parseFloat(txtchk10) + parseFloat(txtchk11) + parseFloat(txtchk12) + parseFloat(txtchk13) + parseFloat(txtchk14) + parseFloat(txtchk15);
        if (TotalRowCurrQty != "") {
            var CtrlTot = '#lbltotal2-' + CurrRow;

            $(CtrlTot).text(parseFloat(TotalRowCurrQty));
        }


        var lbl1 = $("#lbls1").text();
        var lbl2 = $("#lbls2").text();
        var lbl3 = $("#lbls3").text();
        var lbl4 = $("#lbls4").text();
        var lbl5 = $("#lbls5").text();
        var lbl6 = $("#lbls6").text();
        var lbl7 = $("#lbls7").text();
        var lbl8 = $("#lbls8").text();
        var lbl9 = $("#lbls9").text();
        var lbl10 = $("#lbls10").text();
        var lbl11 = $("#lbls11").text();
        var lbl12 = $("#lbls12").text();
        var lbl13 = $("#lbls13").text();
        var lbl14 = $("#lbls14").text();
        var lbl15 = $("#lbls15").text();

        var TotalRowCurrQty = parseFloat(lbl1) + parseFloat(lbl2) + parseFloat(lbl3) + parseFloat(lbl4) + parseFloat(lbl5) + parseFloat(lbl6) + parseFloat(lbl7) + parseFloat(lbl8) + parseFloat(lbl9) + parseFloat(lbl10) + parseFloat(lbl11) + parseFloat(lbl12) + parseFloat(lbl13) + parseFloat(lbl14) + parseFloat(lbl15);

        $("#lbltl").text(TotalRowCurrQty);


    }
    else {

        $('#Txts1-' + CurrRow).val(0);
        $('#Txts2-' + CurrRow).val(0);
        $('#Txts3-' + CurrRow).val(0);
        $('#Txts4-' + CurrRow).val(0);
        $('#Txts5-' + CurrRow).val(0);
        $('#Txts6-' + CurrRow).val(0);
        $('#Txts7-' + CurrRow).val(0);
        $('#Txts8-' + CurrRow).val(0);
        $('#Txts9-' + CurrRow).val(0);
        $('#Txts10-' + CurrRow).val(0);
        $('#Txts11-' + CurrRow).val(0);
        $('#Txts12-' + CurrRow).val(0);
        $('#Txts13-' + CurrRow).val(0);
        $('#Txts14-' + CurrRow).val(0);
        $('#Txts15-' + CurrRow).val(0);
        $('#lbltotal2-' + CurrRow).text(0);

        $("#lbls1").text(0);
        $("#lbls2").text(0);
        $("#lbls3").text(0);
        $("#lbls4").text(0);
        $("#lbls5").text(0);
        $("#lbls6").text(0);
        $("#lbls7").text(0);
        $("#lbls8").text(0);
        $("#lbls9").text(0);
        $("#lbls10").text(0);
        $("#lbls11").text(0);
        $("#lbls12").text(0);
        $("#lbls13").text(0);
        $("#lbls14").text(0);
        $("#lbls15").text(0);
        $("#lbltl").text(0);
    }

    CalclulateRowwise();
}
function ChangeSizeOFGrid() {

    var idDetails = jQuery("#FabricationRecieved").getDataIDs();
    var MaxSize = 0;
    var ConEDP = "";
    for (var i = 0 ; i < idDetails.length; i++) {
        var EdpNo = $('#FabricationRecieved').jqGrid("getCell", idDetails[i], 'edpNo');
        ConEDP = ConEDP + "," + EdpNo;
        //  UpdateSizeWiseQtyonEdit(i);
    }
    ConEDP = "'" + ConEDP + "'";

    $.ajax(
    {
        type: "GET",
        url: URL + "/changeHeaderText",
        contentType: "application/json; charset=utf-8",
        data: { edp_number: ConEDP },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $("#Hlbls1").text(this.S1);
                $("#Hlbls2").text(this.S2);
                $("#Hlbls3").text(this.S3);
                $("#Hlbls4").text(this.S4);
                $("#Hlbls5").text(this.S5);
                $("#Hlbls6").text(this.S6);
                $("#Hlbls7").text(this.S7);
                $("#Hlbls8").text(this.S8);
                $("#Hlbls9").text(this.S9);
                $("#Hlbls10").text(this.S10);
                $("#Hlbls11").text(this.S11);
                $("#Hlbls12").text(this.S12);
                $("#Hlbls13").text(this.S13);
                $("#Hlbls14").text(this.S14);
                $("#Hlbls15").text(this.S15);


            });
            Hidelbltxt();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Hidelbltxt() {
    var Hlbls1 = $("#Hlbls1").text();
    if (Hlbls1 == "") {
        $("#lbls1").hide();
    }
    var Hlbls2 = $("#Hlbls2").text();
    if (Hlbls2 == "") {
        $("#lbls2").hide();
    }
    var Hlbls3 = $("#Hlbls3").text();
    if (Hlbls3 == "") {
        $("#lbls3").hide();
    }
    var Hlbls4 = $("#Hlbls4").text();
    if (Hlbls4 == "") {
        $("#lbls4").hide();
    }
    var Hlbls5 = $("#Hlbls5").text();
    if (Hlbls5 == "") {
        $("#lbls5").hide();
    }
    var Hlbls6 = $("#Hlbls6").text();
    if (Hlbls6 == "") {
        $("#lbls6").hide();
    }
    var Hlbls7 = $("#Hlbls7").text();
    if (Hlbls7 == "") {
        $("#lbls7").hide();
    }
    var Hlbls8 = $("#Hlbls8").text();
    if (Hlbls8 == "") {
        $("#lbls8").hide();
    }
    var Hlbls9 = $("#Hlbls9").text();
    if (Hlbls9 == "") {
        $("#lbls9").hide();
    }
    var Hlbls10 = $("#Hlbls10").text();
    if (Hlbls10 == "") {
        $("#lbls10").hide();
    }
    var Hlbls11 = $("#Hlbls11").text();
    if (Hlbls11 == "") {
        $("#lbls11").hide();
    }
    var Hlbls12 = $("#Hlbls12").text();
    if (Hlbls12 == "") {
        $("#lbls12").hide();
    }
    var Hlbls13 = $("#Hlbls13").text();
    if (Hlbls13 == "") {
        $("#lbls13").hide();
    }
    var Hlbls14 = $("#Hlbls14").text();
    if (Hlbls14 == "") {
        $("#lbls14").hide();
    }
    var Hlbls15 = $("#Hlbls15").text();
    if (Hlbls15 == "") {
        $("#lbls15").hide();
    }
    //
}
function ValiDateCellQty(RowId, OldValue, CurrTextBox, Cell) {

    if (OldValue < CurrTextBox.value) {
        CurrTextBox.value = '0';
        alert('Current Qty should be less than or equal to Balance Qty.')
    }


    var txtId1 = ($('#Txts1-' + RowId).val() == "" ? "0" : $('#Txts1-' + RowId).val());
    var txtId2 = ($('#Txts2-' + RowId).val() == "" ? "0" : $('#Txts2-' + RowId).val());
    var txtId3 = ($('#Txts3-' + RowId).val() == "" ? "0" : $('#Txts3-' + RowId).val());
    var txtId4 = ($('#Txts4-' + RowId).val() == "" ? "0" : $('#Txts4-' + RowId).val());
    var txtId5 = ($('#Txts5-' + RowId).val() == "" ? "0" : $('#Txts5-' + RowId).val());
    var txtId6 = ($('#Txts6-' + RowId).val() == "" ? "0" : $('#Txts6-' + RowId).val());
    var txtId7 = ($('#Txts7-' + RowId).val() == "" ? "0" : $('#Txts7-' + RowId).val());
    var txtId8 = ($('#Txts8-' + RowId).val() == "" ? "0" : $('#Txts8-' + RowId).val());
    var txtId9 = ($('#Txts9-' + RowId).val() == "" ? "0" : $('#Txts9-' + RowId).val());
    var txtId10 = ($('#Txts10-' + RowId).val() == "" ? "0" : $('#Txts10-' + RowId).val());
    var txtId11 = ($('#Txts11-' + RowId).val() == "" ? "0" : $('#Txts11-' + RowId).val());
    var txtId12 = ($('#Txts12-' + RowId).val() == "" ? "0" : $('#Txts12-' + RowId).val());
    var txtId13 = ($('#Txts13-' + RowId).val() == "" ? "0" : $('#Txts13-' + RowId).val());
    var txtId14 = ($('#Txts14-' + RowId).val() == "" ? "0" : $('#Txts14-' + RowId).val());
    var txtId15 = ($('#Txts15-' + RowId).val() == "" ? "0" : $('#Txts15-' + RowId).val());


    var TotalRowCurrQty = parseFloat(txtId1) + parseFloat(txtId2) + parseFloat(txtId3) + parseFloat(txtId4) + parseFloat(txtId5) + parseFloat(txtId6)
        + parseFloat(txtId7) + parseFloat(txtId8) + parseFloat(txtId9) + parseFloat(txtId10) + parseFloat(txtId11) + parseFloat(txtId12) + parseFloat(txtId13)
        + parseFloat(txtId14) + parseFloat(txtId15);

    CalculateRowwiseData();
    if (TotalRowCurrQty != "") {
        var CtrlTot = '#lbltotal2-' + RowId;
        $(CtrlTot).text(parseFloat(TotalRowCurrQty));

    }
}
function CalculateRowwiseData() {


    var idDetails = jQuery("#FabricationRecieved").getDataIDs();
    var totalcalrow1 = 0;
    var totalcalrow2 = 0;
    var totalcalrow3 = 0;
    var totalcalrow4 = 0;
    var totalcalrow5 = 0;
    var totalcalrow6 = 0;
    var totalcalrow7 = 0;
    var totalcalrow8 = 0;
    var totalcalrow9 = 0;
    var totalcalrow10 = 0;
    var totalcalrow11 = 0;
    var totalcalrow12 = 0;
    var totalcalrow13 = 0;
    var totalcalrow14 = 0;
    var totalcalrow15 = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var txtId1 = ($('#Txts1-' + CurrRow).val() == "" ? "0" : $('#Txts1-' + CurrRow).val());
        var txtId2 = ($('#Txts2-' + CurrRow).val() == "" ? "0" : $('#Txts2-' + CurrRow).val());
        var txtId3 = ($('#Txts3-' + CurrRow).val() == "" ? "0" : $('#Txts3-' + CurrRow).val());
        var txtId4 = ($('#Txts4-' + CurrRow).val() == "" ? "0" : $('#Txts4-' + CurrRow).val());
        var txtId5 = ($('#Txts5-' + CurrRow).val() == "" ? "0" : $('#Txts5-' + CurrRow).val());
        var txtId6 = ($('#Txts6-' + CurrRow).val() == "" ? "0" : $('#Txts6-' + CurrRow).val());
        var txtId7 = ($('#Txts7-' + CurrRow).val() == "" ? "0" : $('#Txts7-' + CurrRow).val());
        var txtId8 = ($('#Txts8-' + CurrRow).val() == "" ? "0" : $('#Txts8-' + CurrRow).val());
        var txtId9 = ($('#Txts9-' + CurrRow).val() == "" ? "0" : $('#Txts9-' + CurrRow).val());
        var txtId10 = ($('#Txts10-' + CurrRow).val() == "" ? "0" : $('#Txts10-' + CurrRow).val());
        var txtId11 = ($('#Txts11-' + CurrRow).val() == "" ? "0" : $('#Txts11-' + CurrRow).val());
        var txtId12 = ($('#Txts12-' + CurrRow).val() == "" ? "0" : $('#Txts12-' + CurrRow).val());
        var txtId13 = ($('#Txts13-' + CurrRow).val() == "" ? "0" : $('#Txts13-' + CurrRow).val());
        var txtId14 = ($('#Txts14-' + CurrRow).val() == "" ? "0" : $('#Txts14-' + CurrRow).val());
        var txtId15 = ($('#Txts15-' + CurrRow).val() == "" ? "0" : $('#Txts15-' + CurrRow).val());

        totalcalrow1 += parseFloat(txtId1);
        totalcalrow2 += parseFloat(txtId2);
        totalcalrow3 += parseFloat(txtId3);
        totalcalrow4 += parseFloat(txtId4);
        totalcalrow5 += parseFloat(txtId5);
        totalcalrow6 += parseFloat(txtId6);
        totalcalrow7 += parseFloat(txtId7);
        totalcalrow8 += parseFloat(txtId8);
        totalcalrow9 += parseFloat(txtId9);
        totalcalrow10 += parseFloat(txtId10);
        totalcalrow11 += parseFloat(txtId11);
        totalcalrow12 += parseFloat(txtId12);
        totalcalrow13 += parseFloat(txtId13);
        totalcalrow14 += parseFloat(txtId14);
        totalcalrow15 += parseFloat(txtId15);
    }
    $("#lbls1").text(totalcalrow1);
    $("#lbls2").text(totalcalrow2);
    $("#lbls3").text(totalcalrow3);
    $("#lbls4").text(totalcalrow4);
    $("#lbls5").text(totalcalrow5);
    $("#lbls6").text(totalcalrow6);
    $("#lbls7").text(totalcalrow7);
    $("#lbls8").text(totalcalrow8);
    $("#lbls9").text(totalcalrow9);
    $("#lbls10").text(totalcalrow10);
    $("#lbls11").text(totalcalrow11);
    $("#lbls12").text(totalcalrow12);
    $("#lbls13").text(totalcalrow13);
    $("#lbls14").text(totalcalrow14);
    $("#lbls15").text(totalcalrow15);


    var TotalRowCurrQty = parseFloat($("#lbls1").text()) + parseFloat($("#lbls2").text()) + parseFloat($("#lbls3").text()) + parseFloat($("#lbls4").text())
        + parseFloat($("#lbls5").text()) + parseFloat($("#lbls6").text()) + parseFloat($("#lbls7").text()) + parseFloat($("#lbls8").text()) + parseFloat($("#lbls9").text())
        + parseFloat($("#lbls10").text()) + parseFloat($("#lbls11").text()) + parseFloat($("#lbls12").text()) + parseFloat($("#lbls13").text()) + parseFloat($("#lbls14").text())
        + parseFloat($("#lbls15").text());

    $("#lbltl").text(TotalRowCurrQty);
}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    if (character == ".") { this.blur(); return false; }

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

function CalclulateRowwise() {

    var idDetails = jQuery("#FabricationRecieved").getDataIDs();

    var totalcalrow1 = 0;
    var totalcalrow2 = 0;
    var totalcalrow3 = 0;
    var totalcalrow4 = 0;
    var totalcalrow5 = 0;
    var totalcalrow6 = 0;
    var totalcalrow7 = 0;
    var totalcalrow8 = 0;
    var totalcalrow9 = 0;
    var totalcalrow10 = 0;
    var totalcalrow11 = 0;
    var totalcalrow12 = 0;
    var totalcalrow13 = 0;
    var totalcalrow14 = 0;
    var totalcalrow15 = 0;


    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;


        var txtchk1 = ($('#Txts1-' + CurrRow).val() == "" ? "0" : $('#Txts1-' + CurrRow).val());
        var txtchk2 = ($('#Txts2-' + CurrRow).val() == "" ? "0" : $('#Txts2-' + CurrRow).val());
        var txtchk3 = ($('#Txts3-' + CurrRow).val() == "" ? "0" : $('#Txts3-' + CurrRow).val());
        var txtchk4 = ($('#Txts4-' + CurrRow).val() == "" ? "0" : $('#Txts4-' + CurrRow).val());
        var txtchk5 = ($('#Txts5-' + CurrRow).val() == "" ? "0" : $('#Txts5-' + CurrRow).val());
        var txtchk6 = ($('#Txts6-' + CurrRow).val() == "" ? "0" : $('#Txts6-' + CurrRow).val());
        var txtchk7 = ($('#Txts7-' + CurrRow).val() == "" ? "0" : $('#Txts7-' + CurrRow).val());
        var txtchk8 = ($('#Txts8-' + CurrRow).val() == "" ? "0" : $('#Txts8-' + CurrRow).val());
        var txtchk9 = ($('#Txts9-' + CurrRow).val() == "" ? "0" : $('#Txts9-' + CurrRow).val());
        var txtchk10 = ($('#Txts10-' + CurrRow).val() == "" ? "0" : $('#Txts10-' + CurrRow).val());
        var txtchk11 = ($('#Txts11-' + CurrRow).val() == "" ? "0" : $('#Txts11-' + CurrRow).val());
        var txtchk12 = ($('#Txts12-' + CurrRow).val() == "" ? "0" : $('#Txts12-' + CurrRow).val());
        var txtchk13 = ($('#Txts13-' + CurrRow).val() == "" ? "0" : $('#Txts13-' + CurrRow).val());
        var txtchk14 = ($('#Txts14-' + CurrRow).val() == "" ? "0" : $('#Txts14-' + CurrRow).val());
        var txtchk15 = ($('#Txts15-' + CurrRow).val() == "" ? "0" : $('#Txts15-' + CurrRow).val());

        totalcalrow1 += parseFloat(txtchk1);
        totalcalrow2 += parseFloat(txtchk2);
        totalcalrow3 += parseFloat(txtchk3);
        totalcalrow4 += parseFloat(txtchk4);
        totalcalrow5 += parseFloat(txtchk5);
        totalcalrow6 += parseFloat(txtchk6);
        totalcalrow7 += parseFloat(txtchk7);
        totalcalrow8 += parseFloat(txtchk8);
        totalcalrow9 += parseFloat(txtchk9);
        totalcalrow10 += parseFloat(txtchk10);
        totalcalrow11 += parseFloat(txtchk11);
        totalcalrow12 += parseFloat(txtchk12);
        totalcalrow13 += parseFloat(txtchk13);
        totalcalrow14 += parseFloat(txtchk14);
        totalcalrow15 += parseFloat(txtchk15);


    }


    $("#lbls1").text(totalcalrow1);
    $("#lbls2").text(totalcalrow2);
    $("#lbls3").text(totalcalrow3);
    $("#lbls4").text(totalcalrow4);
    $("#lbls5").text(totalcalrow5);
    $("#lbls6").text(totalcalrow6);
    $("#lbls7").text(totalcalrow7);
    $("#lbls8").text(totalcalrow8);
    $("#lbls9").text(totalcalrow9);
    $("#lbls10").text(totalcalrow10);
    $("#lbls11").text(totalcalrow11);
    $("#lbls12").text(totalcalrow12);
    $("#lbls13").text(totalcalrow13);
    $("#lbls14").text(totalcalrow14);
    $("#lbls15").text(totalcalrow15);

    var lbls1 = $("#lbls1").text();
    var lbls2 = $("#lbls2").text();
    var lbls3 = $("#lbls3").text();
    var lbls4 = $("#lbls4").text();
    var lbls5 = $("#lbls5").text();
    var lbls6 = $("#lbls6").text();
    var lbls7 = $("#lbls7").text();
    var lbls8 = $("#lbls8").text();
    var lbls9 = $("#lbls9").text();
    var lbls10 = $("#lbls10").text();
    var lbls11 = $("#lbls11").text();
    var lbls12 = $("#lbls12").text();
    var lbls13 = $("#lbls13").text();
    var lbls14 = $("#lbls14").text();
    var lbls15 = $("#lbls15").text();

    var TotalRowCurrQty = parseFloat(lbls1) + parseFloat(lbls2) +
        parseFloat(lbls3) + parseFloat(lbls4) + parseFloat(lbls5) + parseFloat(lbls6) +
        parseFloat(lbls7) + parseFloat(lbls8) + parseFloat(lbls9) + parseFloat(lbls10) +
        parseFloat(lbls11) + parseFloat(lbls12) + parseFloat(lbls13) + parseFloat(lbls14) + parseFloat(lbls15);
    if (TotalRowCurrQty != "") {
        var CtrlTot = '#lbltl';
        $(CtrlTot).text(parseFloat(TotalRowCurrQty));
    }



}
function GetGridData() {

    var selRowIds = jQuery('#FabricationRecieved').jqGrid('getGridParam', 'selarrrow');
    var GridJdata = new Array();
    var idDetails = jQuery("#FabricationRecieved").getDataIDs();

    var Arrindex = 0;
    // if (selRowIds >= 1) {
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#jqg_FabricationRecieved_" + CurrRow + "").prop('checked') == true;
        if (check == true) {

            GridJdata[Arrindex] = {
                "OrderNO": $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'ORderNO')
                , "StyelID": $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'StyleID')
                , "ColorID": $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'COLOUR')
                , "PrintID": $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'PRINT')
                , "s1": ($('#Txts1-' + CurrRow).val() == "" ? "0" : $('#Txts1-' + CurrRow).val())
                , "s2": ($('#Txts2-' + CurrRow).val() == "" ? "0" : $('#Txts2-' + CurrRow).val())
                , "s3": ($('#Txts3-' + CurrRow).val() == "" ? "0" : $('#Txts3-' + CurrRow).val())
                , "s4": ($('#Txts4-' + CurrRow).val() == "" ? "0" : $('#Txts4-' + CurrRow).val())
                , "s5": ($('#Txts5-' + CurrRow).val() == "" ? "0" : $('#Txts5-' + CurrRow).val())
                , "s6": ($('#Txts6-' + CurrRow).val() == "" ? "0" : $('#Txts6-' + CurrRow).val())
                , "s7": ($('#Txts7-' + CurrRow).val() == "" ? "0" : $('#Txts7-' + CurrRow).val())
                , "s8": ($('#Txts8-' + CurrRow).val() == "" ? "0" : $('#Txts8-' + CurrRow).val())
                , "s9": ($('#Txts9-' + CurrRow).val() == "" ? "0" : $('#Txts9-' + CurrRow).val())
                , "s10": ($('#Txts10-' + CurrRow).val() == "" ? "0" : $('#Txts10-' + CurrRow).val())
                , "s11": ($('#Txts11-' + CurrRow).val() == "" ? "0" : $('#Txts11-' + CurrRow).val())
                , "s12": ($('#Txts12-' + CurrRow).val() == "" ? "0" : $('#Txts12-' + CurrRow).val())
                , "s13": ($('#Txts13-' + CurrRow).val() == "" ? "0" : $('#Txts13-' + CurrRow).val())
                , "s14": ($('#Txts14-' + CurrRow).val() == "" ? "0" : $('#Txts14-' + CurrRow).val())
                , "s15": ($('#Txts15-' + CurrRow).val() == "" ? "0" : $('#Txts15-' + CurrRow).val())
                , "EdpNO": $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'edpNo')

            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}
function SaveProduction() {


    var jRPremises = $("#lblPremises").text();
    var jRDate = $("#txtDate").val();
    var jRdep_id = $("#HtxtRdep_id").text();
    var jRLineNO = $("#HtxtRLineNO").text();
    var jRHour = $("#HtxtRHour").text();
    var jSloginCompCode = $("#HtxtSloginCompCode").text();
    var jRProcess_code = $("#HtxtRProcess_code").text();
    var jRpr_recieveall = $("#HtxtRpr_recieveall").text();
    var jRpr_ordercode = $("#HtxtRpr_ordercode").text();
    var JDDLFromParty = $("#DDLFromParty").find("option:selected").val();
    var JUsername = $("#Htxtusername").text();
    var JtxtPartyChallanDate = "0";
    var JtxtPartyChallanno = "0";
    var JtxtareaREmark = $("#txtareaREmark").val();
    var JlblKeynumber = $("#lblKeynumber").text();
    var JlblGenchallaneno = $("#lblGenchallaneno").text();
    var JMode = $("#LblAddEdit").text();
    var JOrderChalanno = $("#DDLChno").find("option:selected").val();
    if (JOrderChalanno == '0') {
        JOrderChalanno = '0';
    }
    var DDLFromPartYY = $("#DDLFromPartYY").find("option:selected").val();

    var GridJdata = GetGridData();
    $.ajax({
        type: 'POST',
        url: URL + "/InsertData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",RDate:" + JSON.stringify(jRDate) + ",RComcode:" + JSON.stringify(jRPremises) +
                ",RLineNO:" + JSON.stringify(jRLineNO) + ",RHourNO:" + JSON.stringify(jRHour) + ",Username:" + JSON.stringify(JUsername) + ",dep_id:" + JSON.stringify(jRdep_id) +
                ",RProcessCode:" + JSON.stringify(jRProcess_code) + ",RPrOrderCodeCode:" + JSON.stringify(jRpr_ordercode) + ",Rpr_recievedCode:" + JSON.stringify(jRpr_recieveall) +
                ",lblChallaneNO:" + JSON.stringify(JlblGenchallaneno) + ",Jobber:" + JSON.stringify(JDDLFromParty) + ",KeyNO:" + JSON.stringify(JlblKeynumber) +
                ",Remark:" + JSON.stringify(JtxtareaREmark) + ",PartyChallNO:" + JSON.stringify(JtxtPartyChallanno) + ",PartyChallDate:" + JSON.stringify(JtxtPartyChallanDate) +
                ",Mode:" + JSON.stringify(JMode) + ",OrderChalanno:" + JSON.stringify(JOrderChalanno) + ",ToParty:" + JSON.stringify(DDLFromPartYY) + "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d;
            if (ret != 0) {
                alert("Record saved Sucessfully !");

                var url = "";
                var Style = $("#lblStyle").text();
                var chhNO = "";
                var Type = $("#HtxtType").text();
                var Rdep_id = $("#HtxtRdep_id").text();
                if (Rdep_id == "45") {
                    if (Type.trim() == "Size_entry") {
                        chhNO = $("#lblGenchallaneno").text();

                        url = "../../../../Reports/Default.aspx?Type=edit&dep_id=" + jRdep_id + "&ProcessName=" + jRdep_id + "&Jobber=" + DDLFromPartYY + "&ChNo=" + chhNO + "&Premises=" + jRPremises + "&Process_code=" + jRProcess_code + "&pr_ordercode=" + jRpr_ordercode + "&pr_recieveall=" + jRpr_recieveall + "&style=" + Style + "&ChallanType=Cutting Return";
                        window.open(url, 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
                        self.close();
                    }
                    else {
                        BindtextraPer();
                        chhNO = $("#DDLChno").find("option:selected").val();
                        var OrderName = $("#LblOrderName").text();
                        var HExtraper = $("#HExtraper").val()
                        url = "../Entry/Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + chhNO + "&ItemName=" + OrderName + "&Extra_Per=" + HExtraper + "";
                        window.open(url, 'popup_window322ippedDetaiChallangg', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
                        self.close();
                    }
                }
                self.close();
                window.opener.location.reload();
            }
            else {
                alert('Some Error Occured, Please Try Again.');
            }
        }
    });
}
function PopupAwingJobWorkCost() {
    $("#PopupAwingJobWorkCost").dialog({
        width: 320,
        height: 200,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
    });
    $('#PopupAwingJobWorkCost').dialog('open');
    $('#PopupAwingJobWorkCost').parent().appendTo($("form:first"))
    return false;


};
function GetApproxCostRate() {

    var JDDLFromParty = $("#DDLFromParty").find("option:selected").val();
    var jRdep_id = $("#HtxtRdep_id").text();
    var JHtxtoldCost = $("#HtxtoldCost").text();
    var JlblKeynumber = $("#lblKeynumber").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetApproxCostRate",
        contentType: "application/json; charset=utf-8",
        data: { lblKeyno: JSON.stringify(JlblKeynumber), Dep_id: JSON.stringify(jRdep_id), FromParty: JSON.stringify(JDDLFromParty), HUnitInHoue: JSON.stringify(JHtxtoldCost) },
        dataType: "json",
        async: false,
        success: function (r) {
            $("#txtCost").val(r.d)
            //alert(r.d)
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Checkbalidatyion() {



    var jRdep_id = $("#HtxtRdep_id").text();
    var JlblKeynumber = $("#lblKeynumber").text();
    var Jlblmode = $("#LblAddEdit").text();
    var JlblGenchallaneno = $("#lblGenchallaneno").text();
    var JCompCode = $("#HtxtSCompCode").text();
    var jRDate = $("#HtxtRDate").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/Insert",
        contentType: "application/json; charset=utf-8",
        data: {
            lblMode: JSON.stringify(Jlblmode), lblchallanno: JSON.stringify(JlblGenchallaneno), compcode: JSON.stringify(JCompCode)
            , date: JSON.stringify(jRDate), keyNo: JSON.stringify(JlblKeynumber), Dep_id: JSON.stringify(jRdep_id)
        },
        dataType: "json",
        async: false,
        success: function (r) {

            var rat = r.d;
            if (rat != 0) {
                var url = string.Empty;
                var JlblGenchallaneno = $("#lblGenchallaneno").text();
                var LblOrderName = $("#LblOrderName").text();

                url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + JlblGenchallaneno + "&ItemName=" + LblOrderName + "&Extra_Per=" + rat + "";
                window.open(url, 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

            } else {

                //  SaveProduction();
            }

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });


}
///Rebind 
function REBindFromParty() {

    var Rdep_id = $("#HtxtRdep_id").text();
    $.ajax(
    {
        type: "GET",
        url: URL + "/REBindFromParty",
        contentType: "application/json; charset=utf-8",
        data: { Dept: JSON.stringify(Rdep_id), },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLFromParty').append($("<option></option>").attr("value", this.NAMEID).text(this.NAME));
            });
            BindAlliasName();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindOrderNo() {

    var Rdep_id = $("#HtxtRdep_id").text();
    var RPremises = $("#HtxtRPremises").text();
    var JDDLFromParty = $("#DDLFromParty").find("option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindOrderNo",
        contentType: "application/json; charset=utf-8",
        data: { Premises: JSON.stringify(RPremises), Jobber: JSON.stringify(JDDLFromParty), Dept: JSON.stringify(Rdep_id), },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                $('#DDLChno').append($("<option></option>").attr("value", this.Ch_Ord_No).text(this.Ch_Ord_No));

            });
            var ChOrdNo = $("#HCHordno").text();
            $('#DDLChno option[value=' + ChOrdNo + ']').attr('selected', 'selected');
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Rebindalllable() {


    var DDLChno = $("#DDLChno").find("option:selected").val();

    var Rdep_id = $("#HtxtRdep_id").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/Rebindalllable",
        contentType: "application/json; charset=utf-8",
        data: { ProcessCode: JSON.stringify(Rdep_id), Dep_id: JSON.stringify(Rdep_id), Ch_OrderNo: JSON.stringify(DDLChno), },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                $("#txtDate").val(this.lbl_Date);
                $("#txtDeliveryDate").val(this.txtDeliveryDate);
                $("#lblKeynumber").text(this.lblkeyNo);
                $("#lblBuyer").text(this.lblBuyer);
                $("#txtPartyChallanno").val(this.TxtPartyChallanno);
                $("#lblStyle").text(this.lblStyle);
                $("#txtPartyChallanDate").val(this.TxtPartyChallanDate);
                $("#txtareaREmark").val(this.txtremark);
                $('#DDLFromPartYY option[value=' + this.lblToParty + ']').attr('selected', 'selected');


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function ReBindMaimGrid() {

    var DDLChno = $("#DDLChno").find("option:selected").val();
    var Rdep_id = $("#HtxtRdep_id").text();

    $('#FabricationRecieved').jqGrid('GridUnload')
    $("#FabricationRecieved").jqGrid({
        url: URL + '/RebindFABRICATIONRECEIVED',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            ProcessCode: Rdep_id, Dep_id: Rdep_id, Ch_OrderNo: DDLChno,
        },
        colNames: [
               'Order No',
            '<label class="hreader1">Style<br/><br/>Key NO</label>',
            '<label class="hreader1">PO NO<br/><br/>EDP NO</label>',
            '<label class="hreader1">Print<br/><br/>Colour</label>',
            'Ex Factory<br/> Date',
            '',
            '<label id="Hlbls1" class="GridHeaderQtylbl">S1</label><br/><label id="lbls1" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls2" class="GridHeaderQtylbl">S2</label><br/><label id="lbls2" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls3" class="GridHeaderQtylbl">S3</label><br/><label id="lbls3" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls4" class="GridHeaderQtylbl">S4</label><br/><label id="lbls4" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls5" class="GridHeaderQtylbl">S5</label><br/><label id="lbls5" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls6" class="GridHeaderQtylbl">S6</label><br/><label id="lbls6" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls7" class="GridHeaderQtylbl">S7</label><br/><label id="lbls7" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls8" class="GridHeaderQtylbl">S8</label><br/><label id="lbls8" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls9" class="GridHeaderQtylbl">S9</label><br/><label id="lbls9" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls10" class="GridHeaderQtylbl">S10</label><br/><label id="lbls10" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls11" class="GridHeaderQtylbl">S11</label><br/><label id="lbls11" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls12" class="GridHeaderQtylbl">S12</label> <br/><label id="lbls12" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls13" class="GridHeaderQtylbl">S12</label><br/><label id="lbls13" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls14" class="GridHeaderQtylbl">S14</label> <br/><label id="lbls14" class="GridHeaderQtyTextBox">0</label>',
            '<label id="Hlbls15" class="GridHeaderQtylbl">S15</label> <br/>  <label id="lbls15" class="GridHeaderQtyTextBox">0</label>',
            'Total  <br/> <label id="lbltl" class="lbltotalQty">0</label>',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                   { name: 'ORderNO', index: 'ORderNO', align: 'left', width: 70, editable: false },
                    { name: 'styleNo', index: 'styleNo', align: 'left', width: 60, editable: false, formatter: lblStyleKeyNuber },
                    { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: 70, editable: false, formatter: lblPOEdp },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 60, editable: false, formatter: lblprintColor },
                    { name: 'New_Ex_Factory', index: 'New_Ex_Factory', align: 'center', width: 70, editable: false, },
                    { name: '', index: '', align: 'left', width: 30, editable: false, formatter: LblBalne, },
                    { name: 'BAlQTy_s1', index: 'BAlQTy_s1', align: 'center', width: 40, formatter: TextBoxS1, editable: false, },
                    { name: 'BAlQTy_s2', index: 'BAlQTy_s2', align: 'center', width: 40, formatter: TextBoxS2, editable: false, },
                    { name: 'BAlQTy_s3', index: 'BAlQTy_s3', align: 'center', width: 40, formatter: TextBoxS3, editable: false, },
                    { name: 'BAlQTy_s4', index: 'BAlQTy_s4', align: 'center', width: 40, formatter: TextBoxS4, editable: false, },
                    { name: 'BAlQTy_s5', index: 'BAlQTy_s5', align: 'center', width: 40, formatter: TextBoxS5, editable: false, },
                    { name: 'BAlQTy_s6', index: 'BAlQTy_s6', align: 'center', width: 40, formatter: TextBoxS6, editable: false, },
                    { name: 'BAlQTy_s7', index: 'BAlQTy_s7', align: 'center', width: 40, formatter: TextBoxS7, editable: false, },
                    { name: 'BAlQTy_s8', index: 'BAlQTy_s8', align: 'center', width: 40, formatter: TextBoxS8, editable: false, },
                    { name: 'BAlQTy_s9', index: 'BAlQTy_s9', align: 'center', width: 40, formatter: TextBoxS9, editable: false, },
                    { name: 'BAlQTy_s10', index: 'BAlQTy_s10', align: 'center', width: 40, formatter: TextBoxS10, editable: false, },
                    { name: 'BAlQTy_s11', index: 'BAlQTy_s11', align: 'center', width: 40, formatter: TextBoxS11, editable: false, },
                    { name: 'BAlQTy_s12', index: 'BAlQTy_s12', align: 'center', width: 40, formatter: TextBoxS12, editable: false, },
                    { name: 'BAlQTy_s13', index: 'BAlQTy_s13', align: 'center', width: 40, formatter: TextBoxS13, editable: false, },
                    { name: 'BAlQTy_s14', index: 'BAlQTy_s14', align: 'center', width: 40, formatter: TextBoxS14, editable: false, },
                    { name: 'BAlQTy_s15', index: 'BAlQTy_s15', align: 'center', width: 40, formatter: TextBoxS15, editable: false, },
                    { name: 'CurrentQty', index: 'CurrentQty', align: 'center', editable: false, formatter: lblTotal, width: 40, },


                    { name: 'keyNo', index: 'keyNo', align: 'center', hidden: true, },
                    { name: 'StyleID', index: 'StyleID', align: 'center', hidden: true, editable: false, },
                    { name: 'COLOUR', index: 'COLOUR', align: 'center', hidden: true, editable: false, },
                    { name: 'PRINT', index: 'PRINT', align: 'center', hidden: true, editable: false, },
                     { name: 'ColorName', index: 'ColorName', align: 'left', width: 50, editable: false, hidden: true },
                    { name: 'CurrentQty_S1', index: 'CurrentQty_S1', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S2', index: 'CurrentQty_S2', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S3', index: 'CurrentQty_S3', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S4', index: 'CurrentQty_S4', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S5', index: 'CurrentQty_S5', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S6', index: 'CurrentQty_S6', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S7', index: 'CurrentQty_S7', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S8', index: 'CurrentQty_S8', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S9', index: 'CurrentQty_S9', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S10', index: 'CurrentQty_S10', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S11', index: 'CurrentQty_S11', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S12', index: 'CurrentQty_S12', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S13', index: 'CurrentQty_S13', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S14', index: 'CurrentQty_S14', align: 'center', hidden: true, editable: false, },
                    { name: 'CurrentQty_S15', index: 'CurrentQty_S15', align: 'center', hidden: true, editable: false, },
                    { name: 'edpNo', index: 'edpNo', align: 'left', width: 1, editable: false, hidden: true },
                     { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 1, editable: false, hidden: true, },

        ],
        pager: '#FRPagging',
        viewrecords: true,
        height: 350,
        width: 980,
        rowNum: 1200,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        multiselect: true,
        cmTemplate: { sortable: false },
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        onSelectRow: function (id) {
            RECheckValueCalclulate(id)
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {


            setTimeout(function () {
                updateCurrvaluegrid()
            }, 500)

            changeHeaderTextUpdate();
            //var idDetails = jQuery("#FabricationRecieved").getDataIDs();
            //for (var j = 0; j < idDetails.length; j++) {
            //    var CurrRow = j + 1;
            //    $("#jqg_FabricationRecieved_" + CurrRow + "").attr('checked', true);
            //}
            RECalclulateOnload();

        },
    });
}
function updateCurrvaluegrid() {


    var idDetails = jQuery("#FabricationRecieved").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var CurrentQty_S1 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S1')
        var CurrentQty_S2 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S2')
        var CurrentQty_S3 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S3')
        var CurrentQty_S4 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S4')
        var CurrentQty_S5 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S5')
        var CurrentQty_S6 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S6')
        var CurrentQty_S7 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S7')
        var CurrentQty_S8 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S8')
        var CurrentQty_S9 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S9')
        var CurrentQty_S10 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S10')
        var CurrentQty_S11 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S11')
        var CurrentQty_S12 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S12')
        var CurrentQty_S13 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S13')
        var CurrentQty_S14 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S14')
        var CurrentQty_S15 = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty_S15')
        var CurrentQty = $('#FabricationRecieved').jqGrid('getCell', CurrRow, 'CurrentQty')


        $('#Txts1-' + CurrRow).val(CurrentQty_S1)
        $('#Txts2-' + CurrRow).val(CurrentQty_S2)
        $('#Txts3-' + CurrRow).val(CurrentQty_S3)
        $('#Txts4-' + CurrRow).val(CurrentQty_S4)
        $('#Txts5-' + CurrRow).val(CurrentQty_S5)
        $('#Txts6-' + CurrRow).val(CurrentQty_S6)
        $('#Txts7-' + CurrRow).val(CurrentQty_S7)
        $('#Txts8-' + CurrRow).val(CurrentQty_S8)
        $('#Txts9-' + CurrRow).val(CurrentQty_S9)
        $('#Txts10-' + CurrRow).val(CurrentQty_S10)
        $('#Txts11-' + CurrRow).val(CurrentQty_S11)
        $('#Txts12-' + CurrRow).val(CurrentQty_S12)
        $('#Txts13-' + CurrRow).val(CurrentQty_S13)
        $('#Txts14-' + CurrRow).val(CurrentQty_S14)
        $('#Txts15-' + CurrRow).val(CurrentQty_S15)


    }
}
function changeHeaderTextUpdate() {
    var DDLChno = $("#DDLChno").find("option:selected").val();
    var Rdep_id = $("#HtxtRdep_id").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/changeHeaderTextUpdate",
        contentType: "application/json; charset=utf-8",
        data: { ProcessCode: JSON.stringify(Rdep_id), Dep_id: JSON.stringify(Rdep_id), Ch_OrderNo: JSON.stringify(DDLChno), },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $("#Hlbls1").text(this.S1);
                $("#Hlbls2").text(this.S2);
                $("#Hlbls3").text(this.S3);
                $("#Hlbls4").text(this.S4);
                $("#Hlbls5").text(this.S5);
                $("#Hlbls6").text(this.S6);
                $("#Hlbls7").text(this.S7);
                $("#Hlbls8").text(this.S8);
                $("#Hlbls9").text(this.S9);
                $("#Hlbls10").text(this.S10);
                $("#Hlbls11").text(this.S11);
                $("#Hlbls12").text(this.S12);
                $("#Hlbls13").text(this.S13);
                $("#Hlbls14").text(this.S14);
                $("#Hlbls15").text(this.S15);

            });
            Hidelbltxt();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function dtextraPer() {

    var JKeyno = $("#lblKeynumber").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/dtextraPer",
        contentType: "application/json; charset=utf-8",
        data: { Keyno: JSON.stringify(JKeyno), },
        dataType: "json",
        async: false,
        success: function (response) {

            var urllink = "";
            var dtextraPer = response.d;
            var LblAddEdit = $("#LblAddEdit").text();
            var lblchallanno = $("#lblGenchallaneno").text();
            var lblordername = $("#LblOrderName").text();
            var ddl_OrderNo = $("#DDLChno").find("option:selected").val();

            if (LblAddEdit.trim() == "ADD MODE") {

                // urllink = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + lblchallanno + "&ItemName=" + lblordername + "&Extra_Per=" + dtextraPer + "";
                //  window.open(urllink, 'popup_windkow322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
                self.close();
            }
            else {

                //  urllink = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo + "&ItemName=" + lblordername + "&Extra_Per=" + dtextraPer + "";
                //  window.open(urllink, 'popup_windkow322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
                self.close();
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function ReCalclulateRowwise() {

    var idDetails = jQuery("#FabricationRecieved").getDataIDs();

    var totalcalrow1 = 0;
    var totalcalrow2 = 0;
    var totalcalrow3 = 0;
    var totalcalrow4 = 0;
    var totalcalrow5 = 0;
    var totalcalrow6 = 0;
    var totalcalrow7 = 0;
    var totalcalrow8 = 0;
    var totalcalrow9 = 0;
    var totalcalrow10 = 0;
    var totalcalrow11 = 0;
    var totalcalrow12 = 0;
    var totalcalrow13 = 0;
    var totalcalrow14 = 0;
    var totalcalrow15 = 0;


    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        //  $("#jqg_FabricationRecieved_" + CurrRow + "").prop("checked", true);

        var txtchk1 = ($('#Txts1-' + CurrRow).val() == "" ? "0" : $('#Txts1-' + CurrRow).val());
        var txtchk2 = ($('#Txts2-' + CurrRow).val() == "" ? "0" : $('#Txts2-' + CurrRow).val());
        var txtchk3 = ($('#Txts3-' + CurrRow).val() == "" ? "0" : $('#Txts3-' + CurrRow).val());
        var txtchk4 = ($('#Txts4-' + CurrRow).val() == "" ? "0" : $('#Txts4-' + CurrRow).val());
        var txtchk5 = ($('#Txts5-' + CurrRow).val() == "" ? "0" : $('#Txts5-' + CurrRow).val());
        var txtchk6 = ($('#Txts6-' + CurrRow).val() == "" ? "0" : $('#Txts6-' + CurrRow).val());
        var txtchk7 = ($('#Txts7-' + CurrRow).val() == "" ? "0" : $('#Txts7-' + CurrRow).val());
        var txtchk8 = ($('#Txts8-' + CurrRow).val() == "" ? "0" : $('#Txts8-' + CurrRow).val());
        var txtchk9 = ($('#Txts9-' + CurrRow).val() == "" ? "0" : $('#Txts9-' + CurrRow).val());
        var txtchk10 = ($('#Txts10-' + CurrRow).val() == "" ? "0" : $('#Txts10-' + CurrRow).val());
        var txtchk11 = ($('#Txts11-' + CurrRow).val() == "" ? "0" : $('#Txts11-' + CurrRow).val());
        var txtchk12 = ($('#Txts12-' + CurrRow).val() == "" ? "0" : $('#Txts12-' + CurrRow).val());
        var txtchk13 = ($('#Txts13-' + CurrRow).val() == "" ? "0" : $('#Txts13-' + CurrRow).val());
        var txtchk14 = ($('#Txts14-' + CurrRow).val() == "" ? "0" : $('#Txts14-' + CurrRow).val());
        var txtchk15 = ($('#Txts15-' + CurrRow).val() == "" ? "0" : $('#Txts15-' + CurrRow).val());

        totalcalrow1 += parseFloat(txtchk1);
        totalcalrow2 += parseFloat(txtchk2);
        totalcalrow3 += parseFloat(txtchk3);
        totalcalrow4 += parseFloat(txtchk4);
        totalcalrow5 += parseFloat(txtchk5);
        totalcalrow6 += parseFloat(txtchk6);
        totalcalrow7 += parseFloat(txtchk7);
        totalcalrow8 += parseFloat(txtchk8);
        totalcalrow9 += parseFloat(txtchk9);
        totalcalrow10 += parseFloat(txtchk10);
        totalcalrow11 += parseFloat(txtchk11);
        totalcalrow12 += parseFloat(txtchk12);
        totalcalrow13 += parseFloat(txtchk13);
        totalcalrow14 += parseFloat(txtchk14);
        totalcalrow15 += parseFloat(txtchk15);


    }


    $("#lbls1").text(totalcalrow1);
    $("#lbls2").text(totalcalrow2);
    $("#lbls3").text(totalcalrow3);
    $("#lbls4").text(totalcalrow4);
    $("#lbls5").text(totalcalrow5);
    $("#lbls6").text(totalcalrow6);
    $("#lbls7").text(totalcalrow7);
    $("#lbls8").text(totalcalrow8);
    $("#lbls9").text(totalcalrow9);
    $("#lbls10").text(totalcalrow10);
    $("#lbls11").text(totalcalrow11);
    $("#lbls12").text(totalcalrow12);
    $("#lbls13").text(totalcalrow13);
    $("#lbls14").text(totalcalrow14);
    $("#lbls15").text(totalcalrow15);

    var lbls1 = $("#lbls1").text();
    var lbls2 = $("#lbls2").text();
    var lbls3 = $("#lbls3").text();
    var lbls4 = $("#lbls4").text();
    var lbls5 = $("#lbls5").text();
    var lbls6 = $("#lbls6").text();
    var lbls7 = $("#lbls7").text();
    var lbls8 = $("#lbls8").text();
    var lbls9 = $("#lbls9").text();
    var lbls10 = $("#lbls10").text();
    var lbls11 = $("#lbls11").text();
    var lbls12 = $("#lbls12").text();
    var lbls13 = $("#lbls13").text();
    var lbls14 = $("#lbls14").text();
    var lbls15 = $("#lbls15").text();

    var TotalRowCurrQty = parseFloat(lbls1) + parseFloat(lbls2) +
        parseFloat(lbls3) + parseFloat(lbls4) + parseFloat(lbls5) + parseFloat(lbls6) +
        parseFloat(lbls7) + parseFloat(lbls8) + parseFloat(lbls9) + parseFloat(lbls10) +
        parseFloat(lbls11) + parseFloat(lbls12) + parseFloat(lbls13) + parseFloat(lbls14) + parseFloat(lbls15);
    if (TotalRowCurrQty != "") {
        var CtrlTot = '#lbltl';
        $(CtrlTot).text(parseFloat(TotalRowCurrQty));
    }



}
function RECheckValueCalclulate(id) {


    var CurrRow = id;

    var check = $("#jqg_FabricationRecieved_" + CurrRow + "").prop('checked') == true;

    var totalcalrow1 = 0;
    var totalcalrow2 = 0;
    var totalcalrow3 = 0;
    var totalcalrow4 = 0;
    var totalcalrow5 = 0;
    var totalcalrow6 = 0;
    var totalcalrow7 = 0;
    var totalcalrow8 = 0;
    var totalcalrow9 = 0;
    var totalcalrow10 = 0;
    var totalcalrow11 = 0;
    var totalcalrow12 = 0;
    var totalcalrow13 = 0;
    var totalcalrow14 = 0;
    var totalcalrow15 = 0;

    if (check == true) {

        var txtId1 = $('#lblQtyS1-' + CurrRow).text();
        var txtId2 = $('#lblQtyS2-' + CurrRow).text();
        var txtId3 = $('#lblQtyS3-' + CurrRow).text();
        var txtId4 = $('#lblQtyS4-' + CurrRow).text();
        var txtId5 = $('#lblQtyS5-' + CurrRow).text();
        var txtId6 = $('#lblQtyS6-' + CurrRow).text();
        var txtId7 = $('#lblQtyS7-' + CurrRow).text();
        var txtId8 = $('#lblQtyS8-' + CurrRow).text();
        var txtId9 = $('#lblQtyS9-' + CurrRow).text();
        var txtId10 = $('#lblQtyS10-' + CurrRow).text();
        var txtId11 = $('#lblQtyS11-' + CurrRow).text();
        var txtId12 = $('#lblQtyS12-' + CurrRow).text();
        var txtId13 = $('#lblQtyS13-' + CurrRow).text();
        var txtId14 = $('#lblQtyS14-' + CurrRow).text();
        var txtId15 = $('#lblQtyS15-' + CurrRow).text();


        totalcalrow1 += parseFloat(txtId1);
        totalcalrow2 += parseFloat(txtId2);
        totalcalrow3 += parseFloat(txtId3);
        totalcalrow4 += parseFloat(txtId4);
        totalcalrow5 += parseFloat(txtId5);
        totalcalrow6 += parseFloat(txtId6);
        totalcalrow7 += parseFloat(txtId7);
        totalcalrow8 += parseFloat(txtId8);
        totalcalrow9 += parseFloat(txtId9);
        totalcalrow10 += parseFloat(txtId10);
        totalcalrow11 += parseFloat(txtId11);
        totalcalrow12 += parseFloat(txtId12);
        totalcalrow13 += parseFloat(txtId13);
        totalcalrow14 += parseFloat(txtId14);
        totalcalrow15 += parseFloat(txtId15);


        $('#Txts1-' + CurrRow).val(txtId1);
        $('#Txts2-' + CurrRow).val(txtId2);
        $('#Txts3-' + CurrRow).val(txtId3);
        $('#Txts4-' + CurrRow).val(txtId4);
        $('#Txts5-' + CurrRow).val(txtId5);
        $('#Txts6-' + CurrRow).val(txtId6);
        $('#Txts7-' + CurrRow).val(txtId7);
        $('#Txts8-' + CurrRow).val(txtId8);
        $('#Txts9-' + CurrRow).val(txtId9);
        $('#Txts10-' + CurrRow).val(txtId10);
        $('#Txts11-' + CurrRow).val(txtId11);
        $('#Txts12-' + CurrRow).val(txtId12);
        $('#Txts13-' + CurrRow).val(txtId13);
        $('#Txts14-' + CurrRow).val(txtId14);
        $('#Txts15-' + CurrRow).val(txtId15);


        $("#lbls1").text(totalcalrow1);
        $("#lbls2").text(totalcalrow2);
        $("#lbls3").text(totalcalrow3);
        $("#lbls4").text(totalcalrow4);
        $("#lbls5").text(totalcalrow5);
        $("#lbls6").text(totalcalrow6);
        $("#lbls7").text(totalcalrow7);
        $("#lbls8").text(totalcalrow8);
        $("#lbls9").text(totalcalrow9);
        $("#lbls10").text(totalcalrow10);
        $("#lbls11").text(totalcalrow11);
        $("#lbls12").text(totalcalrow12);
        $("#lbls13").text(totalcalrow13);
        $("#lbls14").text(totalcalrow14);
        $("#lbls15").text(totalcalrow15);


        var txtchk1 = ($('#Txts1-' + CurrRow).val() == "" ? "0" : $('#Txts1-' + CurrRow).val());
        var txtchk2 = ($('#Txts2-' + CurrRow).val() == "" ? "0" : $('#Txts2-' + CurrRow).val());
        var txtchk3 = ($('#Txts3-' + CurrRow).val() == "" ? "0" : $('#Txts3-' + CurrRow).val());
        var txtchk4 = ($('#Txts4-' + CurrRow).val() == "" ? "0" : $('#Txts4-' + CurrRow).val());
        var txtchk5 = ($('#Txts5-' + CurrRow).val() == "" ? "0" : $('#Txts5-' + CurrRow).val());
        var txtchk6 = ($('#Txts6-' + CurrRow).val() == "" ? "0" : $('#Txts6-' + CurrRow).val());
        var txtchk7 = ($('#Txts7-' + CurrRow).val() == "" ? "0" : $('#Txts7-' + CurrRow).val());
        var txtchk8 = ($('#Txts8-' + CurrRow).val() == "" ? "0" : $('#Txts8-' + CurrRow).val());
        var txtchk9 = ($('#Txts9-' + CurrRow).val() == "" ? "0" : $('#Txts9-' + CurrRow).val());
        var txtchk10 = ($('#Txts10-' + CurrRow).val() == "" ? "0" : $('#Txts10-' + CurrRow).val());
        var txtchk11 = ($('#Txts11-' + CurrRow).val() == "" ? "0" : $('#Txts11-' + CurrRow).val());
        var txtchk12 = ($('#Txts12-' + CurrRow).val() == "" ? "0" : $('#Txts12-' + CurrRow).val());
        var txtchk13 = ($('#Txts13-' + CurrRow).val() == "" ? "0" : $('#Txts13-' + CurrRow).val());
        var txtchk14 = ($('#Txts14-' + CurrRow).val() == "" ? "0" : $('#Txts14-' + CurrRow).val());
        var txtchk15 = ($('#Txts15-' + CurrRow).val() == "" ? "0" : $('#Txts15-' + CurrRow).val());

        var TotalRowCurrQty = parseFloat(txtchk1) + parseFloat(txtchk2) + parseFloat(txtchk3) + parseFloat(txtchk4) + parseFloat(txtchk5) + parseFloat(txtchk6) + parseFloat(txtchk7) + parseFloat(txtchk8) + parseFloat(txtchk9) + parseFloat(txtchk10) + parseFloat(txtchk11) + parseFloat(txtchk12) + parseFloat(txtchk13) + parseFloat(txtchk14) + parseFloat(txtchk15);
        if (TotalRowCurrQty != "") {
            var CtrlTot = '#lbltotal2-' + CurrRow;

            $(CtrlTot).text(parseFloat(TotalRowCurrQty));
        }


        var lbl1 = $("#lbls1").text();
        var lbl2 = $("#lbls2").text();
        var lbl3 = $("#lbls3").text();
        var lbl4 = $("#lbls4").text();
        var lbl5 = $("#lbls5").text();
        var lbl6 = $("#lbls6").text();
        var lbl7 = $("#lbls7").text();
        var lbl8 = $("#lbls8").text();
        var lbl9 = $("#lbls9").text();
        var lbl10 = $("#lbls10").text();
        var lbl11 = $("#lbls11").text();
        var lbl12 = $("#lbls12").text();
        var lbl13 = $("#lbls13").text();
        var lbl14 = $("#lbls14").text();
        var lbl15 = $("#lbls15").text();

        var TotalRowCurrQty = parseFloat(lbl1) + parseFloat(lbl2) + parseFloat(lbl3) + parseFloat(lbl4) + parseFloat(lbl5) + parseFloat(lbl6) + parseFloat(lbl7) + parseFloat(lbl8) + parseFloat(lbl9) + parseFloat(lbl10) + parseFloat(lbl11) + parseFloat(lbl12) + parseFloat(lbl13) + parseFloat(lbl14) + parseFloat(lbl15);

        $("#lbltl").text(TotalRowCurrQty);


    }
    else {

        $('#Txts1-' + CurrRow).val(0);
        $('#Txts2-' + CurrRow).val(0);
        $('#Txts3-' + CurrRow).val(0);
        $('#Txts4-' + CurrRow).val(0);
        $('#Txts5-' + CurrRow).val(0);
        $('#Txts6-' + CurrRow).val(0);
        $('#Txts7-' + CurrRow).val(0);
        $('#Txts8-' + CurrRow).val(0);
        $('#Txts9-' + CurrRow).val(0);
        $('#Txts10-' + CurrRow).val(0);
        $('#Txts11-' + CurrRow).val(0);
        $('#Txts12-' + CurrRow).val(0);
        $('#Txts13-' + CurrRow).val(0);
        $('#Txts14-' + CurrRow).val(0);
        $('#Txts15-' + CurrRow).val(0);
        $('#lbltotal2-' + CurrRow).text(0);

        $("#lbls1").text(0);
        $("#lbls2").text(0);
        $("#lbls3").text(0);
        $("#lbls4").text(0);
        $("#lbls5").text(0);
        $("#lbls6").text(0);
        $("#lbls7").text(0);
        $("#lbls8").text(0);
        $("#lbls9").text(0);
        $("#lbls10").text(0);
        $("#lbls11").text(0);
        $("#lbls12").text(0);
        $("#lbls13").text(0);
        $("#lbls14").text(0);
        $("#lbls15").text(0);
        $("#lbltl").text(0);
    }

    ReCalclulateRowwise();
}
function RECalclulateOnload() {

    var idDetails = jQuery("#FabricationRecieved").getDataIDs();

    var totalcalrow1 = 0;
    var totalcalrow2 = 0;
    var totalcalrow3 = 0;
    var totalcalrow4 = 0;
    var totalcalrow5 = 0;
    var totalcalrow6 = 0;
    var totalcalrow7 = 0;
    var totalcalrow8 = 0;
    var totalcalrow9 = 0;
    var totalcalrow10 = 0;
    var totalcalrow11 = 0;
    var totalcalrow12 = 0;
    var totalcalrow13 = 0;
    var totalcalrow14 = 0;
    var totalcalrow15 = 0;


    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var txtId1 = $('#lblQtyS1-' + CurrRow).text() == "" ? "0" : $('#lblQtyS1-' + CurrRow).text();
        var txtId2 = $('#lblQtyS2-' + CurrRow).text() == "" ? "0" : $('#lblQtyS2-' + CurrRow).text();
        var txtId3 = $('#lblQtyS3-' + CurrRow).text() == "" ? "0" : $('#lblQtyS3-' + CurrRow).text();
        var txtId4 = $('#lblQtyS4-' + CurrRow).text() == "" ? "0" : $('#lblQtyS4-' + CurrRow).text();
        var txtId5 = $('#lblQtyS5-' + CurrRow).text() == "" ? "0" : $('#lblQtyS5-' + CurrRow).text();
        var txtId6 = $('#lblQtyS6-' + CurrRow).text() == "" ? "0" : $('#lblQtyS6-' + CurrRow).text();
        var txtId7 = $('#lblQtyS7-' + CurrRow).text() == "" ? "0" : $('#lblQtyS7-' + CurrRow).text();
        var txtId8 = $('#lblQtyS8-' + CurrRow).text() == "" ? "0" : $('#lblQtyS8-' + CurrRow).text();
        var txtId9 = $('#lblQtyS9-' + CurrRow).text() == "" ? "0" : $('#lblQtyS9-' + CurrRow).text();
        var txtId10 = $('#lblQtyS10-' + CurrRow).text() == "" ? "0" : $('#lblQtyS10-' + CurrRow).text();
        var txtId11 = $('#lblQtyS11-' + CurrRow).text() == "" ? "0" : $('#lblQtyS11-' + CurrRow).text();
        var txtId12 = $('#lblQtyS12-' + CurrRow).text() == "" ? "0" : $('#lblQtyS12-' + CurrRow).text();
        var txtId13 = $('#lblQtyS13-' + CurrRow).text() == "" ? "0" : $('#lblQtyS13-' + CurrRow).text();
        var txtId14 = $('#lblQtyS14-' + CurrRow).text() == "" ? "0" : $('#lblQtyS14-' + CurrRow).text();
        var txtId15 = $('#lblQtyS15-' + CurrRow).text() == "" ? "0" : $('#lblQtyS15-' + CurrRow).text();




        var TotalRowCurrQty = parseFloat(txtId1) + parseFloat(txtId2) + parseFloat(txtId3) + parseFloat(txtId4) + parseFloat(txtId5) + parseFloat(txtId6)
            + parseFloat(txtId7) + parseFloat(txtId8) + parseFloat(txtId9) + parseFloat(txtId10) + parseFloat(txtId11) + parseFloat(txtId12) + parseFloat(txtId13)
            + parseFloat(txtId14) + parseFloat(txtId15);
        if (TotalRowCurrQty != "") {
            var CtrlTot = '#lbltotal1-' + CurrRow;
            $(CtrlTot).text(parseFloat(TotalRowCurrQty));
        }
        totalcalrow1 += parseFloat(txtId1);
        totalcalrow2 += parseFloat(txtId2);
        totalcalrow3 += parseFloat(txtId3);
        totalcalrow4 += parseFloat(txtId4);
        totalcalrow5 += parseFloat(txtId5);
        totalcalrow6 += parseFloat(txtId6);
        totalcalrow7 += parseFloat(txtId7);
        totalcalrow8 += parseFloat(txtId8);
        totalcalrow9 += parseFloat(txtId9);
        totalcalrow10 += parseFloat(txtId10);
        totalcalrow11 += parseFloat(txtId11);
        totalcalrow12 += parseFloat(txtId12);
        totalcalrow13 += parseFloat(txtId13);
        totalcalrow14 += parseFloat(txtId14);
        totalcalrow15 += parseFloat(txtId15);

        $("#lbls1").text(totalcalrow1);
        $("#lbls2").text(totalcalrow2);
        $("#lbls3").text(totalcalrow3);
        $("#lbls4").text(totalcalrow4);
        $("#lbls5").text(totalcalrow5);
        $("#lbls6").text(totalcalrow6);
        $("#lbls7").text(totalcalrow7);
        $("#lbls8").text(totalcalrow8);
        $("#lbls9").text(totalcalrow9);
        $("#lbls10").text(totalcalrow10);
        $("#lbls11").text(totalcalrow11);
        $("#lbls12").text(totalcalrow12);
        $("#lbls13").text(totalcalrow13);
        $("#lbls14").text(totalcalrow14);
        $("#lbls15").text(totalcalrow15);

    }

    var lbl1 = $("#lbls1").text();
    var lbl2 = $("#lbls2").text();
    var lbl3 = $("#lbls3").text();
    var lbl4 = $("#lbls4").text();
    var lbl5 = $("#lbls5").text();
    var lbl6 = $("#lbls6").text();
    var lbl7 = $("#lbls7").text();
    var lbl8 = $("#lbls8").text();
    var lbl9 = $("#lbls9").text();
    var lbl10 = $("#lbls10").text();
    var lbl11 = $("#lbls11").text();
    var lbl12 = $("#lbls12").text();
    var lbl13 = $("#lbls13").text();
    var lbl14 = $("#lbls14").text();
    var lbl15 = $("#lbls15").text();

    var TotalRowCurrQty = parseFloat(lbl1) + parseFloat(lbl2) + parseFloat(lbl3) + parseFloat(lbl4) + parseFloat(lbl5) + parseFloat(lbl6) + parseFloat(lbl7) + parseFloat(lbl8) + parseFloat(lbl9) + parseFloat(lbl10) + parseFloat(lbl11) + parseFloat(lbl12) + parseFloat(lbl13) + parseFloat(lbl14) + parseFloat(lbl15);
    $("#lbltl").text(TotalRowCurrQty);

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

function BindtextraPer() {

    var JKeyno = $("#lblKeynumber").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BdtextraPer",
        contentType: "application/json; charset=utf-8",
        data: { Keynumber: JSON.stringify(JKeyno), },
        dataType: "json",
        async: false,
        success: function (response) {

            $("#HExtraper").val(response.d)

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}