var URL = "CommonProductionOrderEntry.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $('#DDlJobber').change(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        Bindaliasname();
        BindRate();
    });

    $('#txtCost').keypress(function (e) {
        if (e.which == 13) {//Enter key pressed
            $('#BtnSaveRate').click();
            //   return false;
        }
    });

    $("#BtnSaveRate").click(function () {
       
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;


        var txtCost = $("#txtCost").val();
        var HtextRate = $("#HtextRate").val();

        if (txtCost == "0" || HtextRate == "0") {
            alert("Rate Can't be 0");
            return false;
        }
        $("#BtnSaveRate").hide();
        var lblordername = $("#lblProcessName").text();
        if (lblordername.trim().toUpperCase() != "CUTTING ORDER" && lblordername.trim().toUpperCase() != "CUTTING ORDER (TOP)" && lblordername.trim().toUpperCase() != "CUTTING ORDER (SIZE SET)") {
            SaveRecordOtherProcess();
            //  $('#PopupAwingJobWorkCost').dialog('close');
            $('#PopupAwingJobWorkCost').dialog("option", "hide", { effect: "explode", duration: 1000 }).dialog("close");
        }
        else {
            Insert();
            $('#PopupAwingJobWorkCost').dialog("option", "hide", { effect: "explode", duration: 1000 }).dialog("close");
        }
        // $("#txtareaREmark").val('');
        $("#txtCost").val(0);
    })
    $("#BtnCancelRate").click(function () {
        $('#PopupAwingJobWorkCost').dialog("option", "hide", { effect: "explode", duration: 1000 }).dialog("close");
    })

    $("#btnSave").click(function () {
       
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var JDDlJobber = $('#DDlJobber').find("option:selected").val();
        if (JDDlJobber == 0) {
            alert("Please Select Jobber From List.")
            return false;
        }
        var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();
        var CheckGrid = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            var check = $("#ckb" + CurrRow + "").prop('checked') == false;
            if (check == false) {
                CheckGrid = 1;
            }
        }
        if (CheckGrid != 1) {
            alert("Please Select At least One Record")
            return false;
        }
        $("#btnSave").hide();
        PopupAwingJobWorkCost();
    })
    $("#btnFinalSave").click(function () {

        var idDetails = jQuery("#grdProductionAvg").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            var TxtsCutUOM1 = $('#TxtsCutUOM1-' + CurrRow).find("option:selected").val();
            if (TxtsCutUOM1 == "0" || TxtsCutUOM1 == "") {
                alert('Please Select Cut. UOM');
                return false;
            }
            var TxtWidth1 = $("#TxtWidth1-" + CurrRow).val();
            if (TxtWidth1 == "0" || TxtWidth1 == "") {
                alert('Please Enter Width');
                return false;
            }
            var Txtscutting1 = $("#Txtscutting1-" + CurrRow).val();
            if (Txtscutting1 == "0" || Txtscutting1 == "") {
                alert('Please Enter Production Avg.');
                return false;
            }
        }
        Save_AfterPP();
        $('#grd_ProductionAvg').dialog('close');
    })


});
function CommonLoad(dep_id, edit, Dept, StyleID, Premises, KeyNo, StyleName, Buyer, ProcessName, Jobber, challanNo, Date, DeliveryDate, CompCode, LoginName, Print) {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;


    $("#Hdep_id").val(dep_id);
    $("#Hedit").val(edit);
    $("#HDept").val(Dept);
    $("#HStyleID").val(StyleID);
    $("#HPremises").val(Premises);
    $("#HKeyNo").val(KeyNo);
    $("#HStyleName").val(StyleName);
    $("#HBuyer").val(Buyer);
    $("#HProcessName").val(ProcessName);
    $("#HJobber").val(Jobber);
    $("#HchallanNo").val(challanNo);
    $("#HDate").val(Date);
    $("#HCompcode").val(CompCode);
    $("#HLoginname").val(LoginName);
    $("#HPrint").val(Print);

    if (edit.trim() == "add") {
        $("#LblAddEdit").text("Add Mode");
        $(".Jobordername").hide();
        $("#lblProcessName").text(ProcessName);
        $("#lblBuyer").text(Buyer);
        $("#lblStyle").text(StyleName);
        $("#lblKeynumber").text(KeyNo);
        $("#txtDeliveryDate").val(DeliveryDate);
        $("#hideChallanno").show();
        $("#txtDate").val(Date);

        BindMaimGrid();
        BindJobber();
        BindGenerateChallanNo();

    } else {

        $("#LblAddEdit").text("Edit Mode");
        $("#hideChallanno").hide();
        $(".Jobordername").show();
        $("#lblProcessName").text(ProcessName);
        BindJobber();
        $("#DDlJobber").val(Jobber).attr("selected", "selected");
        $("#DDlJobber").attr('disabled', 'disabled');
        ReBindChallenOrderNO();
        $("#DDLChno").val(challanNo).attr("selected", "selected");
        $("#DDLChno").attr('disabled', 'disabled');

        BindMaimGrid1();
        AllEditiField();
    }
}
function BindJobber() {

    var Jdep_id = $("#HDept").val();
    $('#DDlJobber').find('option').remove();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindJobber",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(Jdep_id),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $.each(response.d, function () {
              $('#DDlJobber').append($("<option></option>").attr("value", this.ptyName).text(this.NAME));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function Bindaliasname() {

    var JDDlJobber = $('#DDlJobber').find("option:selected").val();
    var JCompCode = $("#HCompcode").val();

    $('#Jobbername').text('');

    $.ajax(
  {
      type: "GET",
      url: URL + "/aliasname",
      contentType: "application/json; charset=utf-8",
      data: {
          CompCode: JSON.stringify(JCompCode), ddlJobber: JSON.stringify(JDDlJobber),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          var name = response.d;
          if (name == 0) {
              var DDlJobber = $('#DDlJobber').find("option:selected").text();
              $('#Jobbername').text(DDlJobber);

          } else {
              $('#Jobbername').text(response.d);
          }
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function BindGenerateChallanNo() {


    var JCompCode = $("#HCompcode").val();
    var JDept = $("#HDept").val();
    var JKeyNo = $("#HKeyNo").val();
    var JDate = $("#HDate").val();


    $.ajax(
  {
      type: "GET",
      url: URL + "/GenerateChallanNo",
      contentType: "application/json; charset=utf-8",
      data: {
          compcode: JSON.stringify(JCompCode), date: JSON.stringify(JDate), keyNo: JSON.stringify(JKeyNo), Dept: JSON.stringify(JDept),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#lblGenchallaneno').text(response.d);
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
    
}
function BindMaimGrid() {

    var Jdep_id = $("#Hdep_id").val();
    var JDept = $("#HDept").val();
    var JStyleID = $("#HStyleID").val();
    var JPremises = $("#HPremises").val();
    var JKeyNo = $("#HKeyNo").val();
    var JDate = $("#HDate").val();

    $('#CommonProdutionGRid').jqGrid('GridUnload')
    $("#CommonProdutionGRid").jqGrid({
        url: URL + '/CommProductionGrd',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Dept: JDept, Date: JDate, StyleID: JStyleID, Premises: JPremises, key_number: JKeyNo,
        },
        colNames: [
            '<input type="checkbox" id="cboxAll" onclick="checkBox(event,this)" style="" />',
            '<label class="hreader1">Style<br/><br/>Key Number</label>',
            '<label class="hreader1">Print<br/><br/>Color</label>',
            '<label class="hreader1">EDP Number<br/><br/>Ex Factory DT</label>',
            '<label class="hreader1">PO Number<br/><br/>Desc</label>',
            '<label align="center" id="Hlbls1" class="GridHeaderQtylbl">S1</label><br/><label align="center" id="lbls1" class="GridHeaderQtyTextBox">0</label>',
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
            '<label style="color: #0099FF;float: right;">Total<label><br/><label id="lbltl" class="lbltotalQty">0</label>',
            '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                    { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 25, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 80, editable: false, formatter: lblStyleKeynumber, },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 60, editable: false, formatter: lblcolprint, },
                    { name: 'EDP_NUMBER', index: 'EDP_NUMBER', align: 'left', width: 90, editable: false, formatter: lblEDPDesc, },
                    { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: 80, editable: false, formatter: lblPONUMBERDesc, },
                    { name: 's1', index: 's1', align: 'center', width: 40, formatter: TextBoxS1, editable: false, },
                    { name: 's2', index: 's2', align: 'center', width: 40, formatter: TextBoxS2, editable: false, },
                    { name: 's3', index: 's3', align: 'center', width: 40, formatter: TextBoxS3, editable: false, },
                    { name: 's4', index: 's4', align: 'center', width: 40, formatter: TextBoxS4, editable: false, },
                    { name: 's5', index: 's5', align: 'center', width: 40, formatter: TextBoxS5, editable: false, },
                    { name: 's6', index: 's6', align: 'center', width: 40, formatter: TextBoxS6, editable: false, },
                    { name: 's7', index: 's7', align: 'center', width: 40, formatter: TextBoxS7, editable: false, },
                    { name: 's8', index: 's8', align: 'center', width: 40, formatter: TextBoxS8, editable: false, },
                    { name: 's9', index: 's9', align: 'center', width: 40, formatter: TextBoxS9, editable: false, },
                    { name: 's10', index: 's10', align: 'center', width: 40, formatter: TextBoxS10, editable: false, },
                    { name: 's11', index: 's11', align: 'center', width: 40, formatter: TextBoxS11, editable: false, },
                    { name: 's12', index: 's12', align: 'center', width: 40, formatter: TextBoxS12, editable: false, },
                    { name: 's13', index: 's13', align: 'center', width: 40, formatter: TextBoxS13, editable: false, },
                    { name: 's14', index: 's14', align: 'center', width: 40, formatter: TextBoxS14, editable: false, },
                    { name: 's15', index: 's15', align: 'center', width: 40, formatter: TextBoxS15, editable: false, },
                    { name: 'cTotalQty', index: 'cTotalQty', align: 'center', editable: false, formatter: lblTotal1, width: 40, },

                    { name: 'KeyNo', index: 'KeyNo', align: 'center', hidden: true, },
                    { name: 'StyleName', index: 'StyleName', align: 'center', hidden: true, editable: false, },
                    { name: 'ItemDesc', index: 'ItemDesc', align: 'center', hidden: true, editable: false, },
                    { name: 'ColorID', index: 'ColorID', align: 'center', hidden: true, editable: false, },
                    { name: 'PrintID', index: 'PrintID', align: 'center', hidden: true, editable: false, },
                    { name: 'colorName', index: 'colorName', align: 'center', hidden: true, editable: false, },
                    { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 1, editable: false, hidden: true, },
                    { name: 'RecQty', index: 'RecQty', align: 'right', width: 1, editable: false, hidden: true, },
                    { name: 'New_Ex_Factory', index: 'New_Ex_Factory', align: 'left', width: 1, hidden: true, editable: false, },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 1, hidden: true },

        ],
        pager: '#Pagging',
        viewrecords: true,
        height: 350,
        width: 970,
        rowNum: 1000,
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        gridview: true,
        multiselect: false,
        sortorder: 'desc',
        multiboxonly: false,
        cmTemplate: { sortable: false },
        viewrecords: true,
        gridview: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {
            // ChangeSizeOFGrid();
            CalclulateOnload();
            changeHeaderText();
        },
    });
}
var Celno = 1;
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ckb' + options.rowId + '" onclick="checkBoxrow(' + options.rowId + ',this)" class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
}
function checkBoxrow(id) {
    CheckValueCalclulate(id);

    var check = $("#ckb" + id + "").prop('checked') == true;
    if (check == false) {
        $("#cboxAll").prop('checked', false);
    }
}
function checkBox(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;
        if (ctrl.checked == true) {
            $('#ckb' + CurrRow).prop('checked', true);
        }
        else {
            $('#ckb' + CurrRow).prop('checked', false);
        }
        if (ctrl.checked == true)
            CheckValueCalclulate(CurrRow);
        else
            CheckValueCalclulate(CurrRow);
    }
}
function lblStyleKeynumber(cellvalue, options, rowObject) {

    var lblordername = $("#lblProcessName").text();
    if (lblordername.trim().toUpperCase() == "CUTTING ORDER" || lblordername.trim().toUpperCase() == "CUTTING ORDER (TOP)" || lblordername.trim().toUpperCase() == "CUTTING ORDER (SIZE SET)") {
        return '<lable styele="color:red" id="lbl1Style-' + options.rowId + '">' + rowObject.STYLENO + '</lable> </Br> </Br>'
         + '<lable styele="color:red" id="lbl1KeyNum-' + options.rowId + '">' + rowObject.KeyNo + '</lable> '
    } else {
        return '<lable styele="color:red" id="lbl1Style-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
         + '<lable styele="color:red" id="lbl1KeyNum-' + options.rowId + '">' + rowObject.KeyNo + '</lable> '
    }
}
function lblcolprint(cellvalue, options, rowObject) {
    var Printvalue = "";
    var ColourValue = "";
    if (cellvalue == null) {
        Printvalue = "";
    } else {
        Printvalue = cellvalue;
    }

    var cOlurName = rowObject.colorName;
    if (cOlurName == null) {
        ColourValue = "";
    } else {
        ColourValue = cOlurName;
    }

    return '<lable styele="color:red" id="lbl1Print-' + options.rowId + '">' + Printvalue + '</lable> </Br> </Br>'
    + '<lable styele="color:red" id="lbl1Color-' + options.rowId + '">' + ColourValue + '</lable> '

}
function lblEDPDesc(cellvalue, options, rowObject) {

    return '<lable styele="color:red" id="lbl1Edp-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
  + '<lable styele="color:red" id="lbl1New_Ex_Factory-' + options.rowId + '">' + rowObject.New_Ex_Factory + '</lable> '
    //  lbl1Desc
}
function lblPONUMBERDesc(cellvalue, options, rowObject) {

    return '<lable styele="color:red" id="lbl1PONO-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
  + '<lable styele="color:red" id="lbl1ItemDesc-' + options.rowId + '">' + rowObject.ItemDesc + '</lable> '
    //  lbl1Desc
}
function TextBoxS1(cellvalue, options, rowObject) {

    Celno = 1;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS1-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="0" id="Txts1-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',1)"  onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS1-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
           + ' <input type="text" value="0" tabindex="0" id="Txts1-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',1)"  onkeypress="return restrictInput(this, event, integerOnly);"   />';
}
function TextBoxS2(cellvalue, options, rowObject) {
    Celno = 2;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS2-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="1" id="Txts2-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',2)" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS2-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
           + ' <input type="text" value="0" tabindex="1" id="Txts2-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',2)" onkeypress="return restrictInput(this, event, integerOnly);" />';
}
function TextBoxS3(cellvalue, options, rowObject) {
    Celno = 3;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS3-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="2" id="Txts3-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',3)" onkeypress="return restrictInput(this, event, integerOnly);" />';

    }
    return '<lable id="lblQtyS3-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" tabindex="2" id="Txts3-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',3)" onkeypress="return restrictInput(this, event, integerOnly);" />';

}
function TextBoxS4(cellvalue, options, rowObject) {
    Celno = 4;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS4-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="3" id="Txts4-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',4)" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS4-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
          + ' <input type="text" value="0" tabindex="3" id="Txts4-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',4)" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function TextBoxS5(cellvalue, options, rowObject) {
    Celno = 5;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS5-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="4" id="Txts5-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',5)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return '<lable id="lblQtyS5-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" tabindex="4" id="Txts5-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',5)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS6(cellvalue, options, rowObject) {
    Celno = 6;
    if (cellvalue == 0) {
        return ' <lable id="lblQtyS6-' + options.rowId + '" style="display:none">' + cellvalue + '</lable></Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="5" id="Txts6-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',6)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return ' <lable id="lblQtyS6-' + options.rowId + '">' + cellvalue + '</lable></Br> </Br>'
                + ' <input type="text" value="0" tabindex="5" id="Txts6-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',6)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS7(cellvalue, options, rowObject) {
    Celno = 7;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS7-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="6"  id="Txts7-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',7)" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS7-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="6"  id="Txts7-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',7)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS8(cellvalue, options, rowObject) {
    Celno = 8;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS8-' + options.rowId + '" style="display:none" >' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="7" id="Txts8-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',8)" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS8-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="7" id="Txts8-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',8)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS9(cellvalue, options, rowObject) {
    Celno = 9;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS9-' + options.rowId + '" style="display:none" >' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="8" id="Txts9-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',9)" onkeypress="return restrictInput(this, event, integerOnly);"   />';

    }
    return '<lable id="lblQtyS9-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" tabindex="8" id="Txts9-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',9)" onkeypress="return restrictInput(this, event, integerOnly);"   />';

}
function TextBoxS10(cellvalue, options, rowObject) {
    Celno = 10;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS10-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="9" id="Txts10-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',10)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return '<lable id="lblQtyS10-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="9" id="Txts10-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',10)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS11(cellvalue, options, rowObject) {
    Celno = 11;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS11-' + options.rowId + '"  style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="10" id="Txts11-' + options.rowId + '" class="txtgrid" maxlength="5" onblur="ValiDateCellQty(' + options.rowId + ',11)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return '<lable id="lblQtyS11-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0"  tabindex="10" id="Txts11-' + options.rowId + '" class="txtgrid" maxlength="5" onblur="ValiDateCellQty(' + options.rowId + ',11)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS12(cellvalue, options, rowObject) {
    Celno = 12;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS12-' + options.rowId + '"  style="display:none">' + cellvalue + '</lable></Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="11" id="Txts12-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',12)" onkeypress="return restrictInput(this, event, integerOnly);"   />';

    }
    return '<lable id="lblQtyS12-' + options.rowId + '">' + cellvalue + '</lable></Br> </Br>'
    + ' <input type="text" value="0" tabindex="11" id="Txts12-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',12)" onkeypress="return restrictInput(this, event, integerOnly);"   />';

}
function TextBoxS13(cellvalue, options, rowObject) {
    Celno = 13;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS13-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="12" id="Txts13-' + options.rowId + '" maxlength="5"  class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',13)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return '<lable id="lblQtyS13-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="12" id="Txts13-' + options.rowId + '" maxlength="5"  class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',13)" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS14(cellvalue, options, rowObject) {
    Celno = 14;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS14-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex="13" id="Txts14-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',14)" onkeypress="return restrictInput(this, event, integerOnly);"   />';

    }
    return '<lable id="lblQtyS14-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" tabindex="13" id="Txts14-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',14)" onkeypress="return restrictInput(this, event, integerOnly);"   />';

}
function TextBoxS15(cellvalue, options, rowObject) {
    Celno = 15;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS15-' + options.rowId + '"style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="texts15" value="0" style="display:none" tabindex="14" id="Txts15-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',15)" onkeypress="return restrictInput(this, event, integerOnly);"   />';

    }
    return '<lable id="lblQtyS15-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="texts15" value="0" tabindex="14" id="Txts15-' + options.rowId + '" maxlength="5" class="txtgrid" onblur="ValiDateCellQty(' + options.rowId + ',15)" onkeypress="return restrictInput(this, event, integerOnly);"   />';

}
function lblTotal1(cellvalue, options, rowObject) {

    return '<lable styele="color:red" id="lbltotal1-' + options.rowId + '">0</lable> </Br> </Br>'
    + '<lable styele="color:red" id="lbltotal2-' + options.rowId + '">0</lable> '
}
//validation
function ValiDateCellQty(id, index) {

    var lblQty = $("#lblQtyS" + index + "-" + id + "").text();
    var txtQty = $("#Txts" + index + "-" + id + "").val();

    if (parseFloat(lblQty) < parseFloat(txtQty)) {
        alert("Current Qty should be less than or equal to Balance Qty.");
        $("#Txts" + index + "-" + id + "").val(lblQty);
    }


    var txtId1 = ($('#Txts1-' + id).val() == "" ? "0" : $('#Txts1-' + id).val());
    var txtId2 = ($('#Txts2-' + id).val() == "" ? "0" : $('#Txts2-' + id).val());
    var txtId3 = ($('#Txts3-' + id).val() == "" ? "0" : $('#Txts3-' + id).val());
    var txtId4 = ($('#Txts4-' + id).val() == "" ? "0" : $('#Txts4-' + id).val());
    var txtId5 = ($('#Txts5-' + id).val() == "" ? "0" : $('#Txts5-' + id).val());
    var txtId6 = ($('#Txts6-' + id).val() == "" ? "0" : $('#Txts6-' + id).val());
    var txtId7 = ($('#Txts7-' + id).val() == "" ? "0" : $('#Txts7-' + id).val());
    var txtId8 = ($('#Txts8-' + id).val() == "" ? "0" : $('#Txts8-' + id).val());
    var txtId9 = ($('#Txts9-' + id).val() == "" ? "0" : $('#Txts9-' + id).val());
    var txtId10 = ($('#Txts10-' + id).val() == "" ? "0" : $('#Txts10-' + id).val());
    var txtId11 = ($('#Txts11-' + id).val() == "" ? "0" : $('#Txts11-' + id).val());
    var txtId12 = ($('#Txts12-' + id).val() == "" ? "0" : $('#Txts12-' + id).val());
    var txtId13 = ($('#Txts13-' + id).val() == "" ? "0" : $('#Txts13-' + id).val());
    var txtId14 = ($('#Txts14-' + id).val() == "" ? "0" : $('#Txts14-' + id).val());
    var txtId15 = ($('#Txts15-' + id).val() == "" ? "0" : $('#Txts15-' + id).val());


    var TotalRowCurrQty = parseFloat(txtId1) + parseFloat(txtId2) + parseFloat(txtId3) + parseFloat(txtId4) + parseFloat(txtId5) + parseFloat(txtId6)
        + parseFloat(txtId7) + parseFloat(txtId8) + parseFloat(txtId9) + parseFloat(txtId10) + parseFloat(txtId11) + parseFloat(txtId12) + parseFloat(txtId13)
        + parseFloat(txtId14) + parseFloat(txtId15);

    CalculateRowwiseData();
    if (TotalRowCurrQty != "") {
        var CtrlTot = '#lbltotal2-' + id;
        $(CtrlTot).text(parseFloat(TotalRowCurrQty));

    }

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
// Calclulation
function CheckValueCalclulate(id) {

    var CurrRow = id;
    var check = $("#ckb" + CurrRow + "").prop('checked') == true;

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
function CalclulateRowwise() {

    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();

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
function CalculateRowwiseData() {


    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();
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
/// Bind Headertext
function changeHeaderText() {


    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();
    var EdpNo = "";
    for (var j = 0; j < idDetails.length; j++) {
        var id = j + 1;
        var EdpNumber = $("#lbl1Edp-" + id + "").text();
        EdpNo = EdpNo + "," + EdpNumber;
        $("#HEdpNumber").val(EdpNo);
    }
    var LblAddEdit = $("#LblAddEdit").text();

    EdpNo = "'" + EdpNo + "'";
    LblAddEdit = "'" + LblAddEdit + "'";

    $.ajax(
    {
        type: "GET",
        url: URL + "/changeHeaderText",
        contentType: "application/json; charset=utf-8",
        data: { edp_number: EdpNo, Mode: LblAddEdit },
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
function BindRate() {


    var DDlJobber = $('#DDlJobber').find("option:selected").val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/Rate",
      contentType: "application/json; charset=utf-8",
      data: {
          ddlJobber: JSON.stringify(DDlJobber),
      },
      dataType: "json",
      async: false,
      success: function (response) {

          $('#HtextRate').val(response.d);
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}
//Saving Data
function SaveRecordOtherProcess() {

    var JMode = $("#LblAddEdit").text();
    var JchallanNo = $("#lblGenchallaneno").text();
    var JPremises = $("#HPremises").val();
    var JKeyNo = $("#lblKeynumber").text();
    var JDept = $("#HDept").val();
    var JStyleID = $("#HStyleID").val();
    var JDate = $("#txtDate").val();
    var JLoginName = $("#HLoginname").val();
    var Jdep_id = $("#Hdep_id").val();
    var Jlbledpnumber = "0";
    var JJobber = $("#DDlJobber").find("option:selected").val();
    var JtxtareaREmark = $("#txtareaREmark").val();
    var JDllJobwork = $("#DllJobwork").find("option:selected").val();
    var JDllcosttype = $("#Dllcosttype").find("option:selected").val();
    var JtxtCost = $("#txtCost").val();
    var JProcessName = $("#lblProcessName").text();
    var JOrderChalanno = $("#DDLChno").find("option:selected").val();
    var Jlbl_ColorID = "0";
    var Jlbl_PrintID = "0";

    if (JOrderChalanno == '0') {
        JOrderChalanno = '0';
    }
    var GridJdata = GetGridData();

    $.ajax({
        type: 'POST',
        url: URL + "/InsertData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",lblMode:" + JSON.stringify(JMode) + ",lblchallanno:" + JSON.stringify(JchallanNo) +
                ",RPremises:" + JSON.stringify(JPremises) + ",lblkeyNo:" + JSON.stringify(JKeyNo) + ",RDept:" + JSON.stringify(JDept) + ",RDate:" + JSON.stringify(JDate) +
                ",lbl_StyleID:" + JSON.stringify(JStyleID) + ",lbl_ColorID:" + JSON.stringify(Jlbl_ColorID) + ",lbl_PrintID:" + JSON.stringify(Jlbl_PrintID) +
                ",LoginName:" + JSON.stringify(JLoginName) + ",Rdep_id:" + JSON.stringify(Jdep_id) + ",lbledpnumber:" + JSON.stringify(Jlbledpnumber) +
                 ",ddlJobber:" + JSON.stringify(JJobber) + ",txtremark:" + JSON.stringify(JtxtareaREmark) + ",DDLWorkType:" + JSON.stringify(JDllJobwork) +
                 ",DDLCostType:" + JSON.stringify(JDllcosttype) + ",TxtCost:" + JSON.stringify(JtxtCost) +
                 ",lblProcessName:" + JSON.stringify(JProcessName) + ",ddl_OrderNo:" + JSON.stringify(JOrderChalanno) + "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert("Record saved Sucessfully !");
                //window.opener.location.reload();
                Print();
            } else {

                alert('Some Error Occured, Please Try Again.');
                return;
            }
        }
    });


}
function GetGridData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ckb" + CurrRow + "").prop('checked') == true;
        if (check == true) {
            //  jqg_CommonProdutionGRid_
            GridJdata[Arrindex] = {


                // "colorName": $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'colorName')
                "StyelID": $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'StyleName')
                , "ColorID": $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'ColorID')
                , "PrintID": $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'PrintID')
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
                , "EdpNO": $('#lbl1Edp-' + CurrRow).text()
            }
            Arrindex += 1;
        }
    }
    return GridJdata;

}
function SaveProFinalSave() {

    var JMode = $("#LblAddEdit").text();
    var JchallanNo = $("#lblGenchallaneno").text();
    var JPremises = $("#HPremises").val();
    var JKeyNo = $("#lblKeynumber").text();
    var JDept = $("#HDept").val();
    var JStyleID = $("#HStyleID").val();
    var JDate = $("#txtDate").val();
    var JLoginName = $("#HLoginname").val();
    var Jdep_id = $("#Hdep_id").val();
    var Jlbledpnumber = "0";
    var JJobber = $("#DDlJobber").find("option:selected").val();
    var JtxtareaREmark = $("#txtareaREmark").val();
    var JDllJobwork = $("#DllJobwork").find("option:selected").val();
    var JDllcosttype = $("#Dllcosttype").find("option:selected").val();
    var JtxtCost = $("#txtCost").val();
    var JProcessName = $("#lblProcessName").text();
    var JOrderChalanno = $("#DDLChno").find("option:selected").val();
    var Jlbl_ColorID = "0";
    var Jlbl_PrintID = "0";

    if (JOrderChalanno == '0') {
        JOrderChalanno = '0';
    }
    var GridJdata = GetGridData();

    $.ajax({
        type: 'POST',
        url: URL + "/FinalSave",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",lblMode:" + JSON.stringify(JMode) + ",lblchallanno:" + JSON.stringify(JchallanNo) +
                ",RPremises:" + JSON.stringify(JPremises) + ",lblkeyNo:" + JSON.stringify(JKeyNo) + ",RDept:" + JSON.stringify(JDept) + ",RDate:" + JSON.stringify(JDate) +
                ",lbl_StyleID:" + JSON.stringify(JStyleID) + ",lbl_ColorID:" + JSON.stringify(Jlbl_ColorID) + ",lbl_PrintID:" + JSON.stringify(Jlbl_PrintID) +
                ",LoginName:" + JSON.stringify(JLoginName) + ",Rdep_id:" + JSON.stringify(Jdep_id) + ",lbledpnumber:" + JSON.stringify(Jlbledpnumber) +
                 ",ddlJobber:" + JSON.stringify(JJobber) + ",txtremark:" + JSON.stringify(JtxtareaREmark) + ",DDLWorkType:" + JSON.stringify(JDllJobwork) +
                 ",DDLCostType:" + JSON.stringify(JDllcosttype) + ",TxtCost:" + JSON.stringify(JtxtCost) +
                 ",lblProcessName:" + JSON.stringify(JProcessName) + ",ddl_OrderNo:" + JSON.stringify(JOrderChalanno) + "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d;
            if (ret != 0) {
                alert("Record saved Sucessfully !");
                window.opener.location.reload();
                Print();
            } else {

                alert('Some Error Occured, Please Try Again.');
                return;
            }
        }
    });


}
function Save_AfterPP() {

    var GridJdata = Save_AfterPPGrid();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveFinalSave",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d;
            if (ret != 0) {
                alert("Record saved Sucessfully !");
              
                SaveProFinalSave();
            } else {

                alert('No BOM Record Found.Please Entry In BOM First And Try Again.');
            }
        }
    });
}
function Save_AfterPPGrid() {

    var GridJdata = new Array();
    var idDetails = jQuery("#grdProductionAvg").getDataIDs();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        GridJdata[Arrindex] = {

            "lblStyleId": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Style_Fab_ID')
            , "lblWidth": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Width')
            , "ddl_CutUom": $('#TxtsCutUOM1-' + CurrRow).find("option:selected").val()
            , "txtPrdAvg": ($('#Txtscutting1-' + CurrRow).val() == "" ? "0" : $('#Txtscutting1-' + CurrRow).val())
            , "lblprdAvg": ($('#lblcutting1--' + CurrRow).text() == "" ? "0" : $('#lblcutting1--' + CurrRow).text())
            , "lblCutAvg": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Cutting_Avg')
            , "lblprintid": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'print')
            , "lblcolourid": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Colour')
            , "lblqualityId": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Quality')
            , "lblfabid": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Fabric')
            , "lblProcessFabric": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Fab_Acc_Process')
            , "lblkeyNoPP": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Key_number')
            , "lblPurchaseUnit": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'punit')
            , "lblMatType": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'Type')
            , "lblSizeID": $('#grdProductionAvg').jqGrid('getCell', CurrRow, 'SIZEID')
            , "txtLayerWastage": $('#TxtsCut1-' + CurrRow).val()
            , "txtCplPer": $('#TxtsCPL1-' + CurrRow).val()
        }
        Arrindex += 1;
    }
    return GridJdata;
}
function Insert() {

    var LblAddEdit = $("#LblAddEdit").text();
    var lblGenchallaneno = $("#lblGenchallaneno").text();
    var lblProcessName = $("#lblProcessName").text();
    var lblKeynumber = $("#lblKeynumber").text();
    BindGridProduction();
    Popgrd_ProductionAvg();
    if (LblAddEdit.trim().toUpperCase() == "ADD MODE") {
        if (lblGenchallaneno == "") {
            alert('Challan Number Can Not Be Blank');
            return;
        }
        if (lblProcessName.trim().toUpperCase() == "CUTTING ORDER" || lblProcessName.trim().toUpperCase() == "CUTTING ORDER (TOP)" || lblProcessName.trim().toUpperCase() == "CUTTING ORDER (SIZE SET)") {
            BindGridProduction();
            Popgrd_ProductionAvg();
        }
    }
    else  //Edit Mode
    {

        if (lblKeynumber != "") {
            if (lblProcessName.trim().toUpperCase() == "CUTTING ORDER" || lblProcessName.trim().toUpperCase() == "CUTTING ORDER (TOP)" || lblProcessName.trim().toUpperCase() == "CUTTING ORDER (SIZE SET)") {

                BindGridProduction();
                Popgrd_ProductionAvg();
            }
        }
    }
}
// Editi
function ReBindChallenOrderNO() {

    var JDept = $("#HDept").val();
    var HCompcode = $("#HCompcode").val();
    var JDDlJobber = $('#DDlJobber').find("option:selected").val();

    $('#DDLChno').find('option').remove();

    $.ajax(
  {
      type: "GET",
      url: URL + "/Ch_Ord_No",
      contentType: "application/json; charset=utf-8",
      data: {
          Compcode: JSON.stringify(HCompcode), DDlJobber: JSON.stringify(JDDlJobber), Dept: JSON.stringify(JDept),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $.each(response.d, function () {
              $('#DDLChno').append($("<option></option>").attr("value", this.Ch_Ord_No).text(this.Ch_Ord_No));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });


}
function BindMaimGrid1() {

    var JDept = $("#HDept").val();
    var JDate = $("#HDate").val();
    var Jlblordername = $("#lblProcessName").text();
    var Jddl_OrderNo = $('#DDLChno').find("option:selected").val();

    $('#CommonProdutionGRid').jqGrid('GridUnload')
    $("#CommonProdutionGRid").jqGrid({
        url: URL + '/CommProductionGrdEdit',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Dept: JDept, Date: JDate, lblordername: Jlblordername, ddl_OrderNo: Jddl_OrderNo,
        },
        colNames: [
            '<input type="checkbox" id="cboxAll" onclick="checkBox(event,this)" style="" />',
             '<label class="hreader1">Style<br/><br/>Key Number</label>',
            '<label class="hreader1">Print<br/><br/>Color</label>',
            '<label class="hreader1">EDP Number<br/><br/>Ex Factory DT</label>',
            '<label class="hreader1">PO Number<br/><br/>Desc</label>',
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
            '<label style="color: #0099FF;float: right;">Total<label><br/><label id="lbltl" class="lbltotalQty">0</label>',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',''
        ],
        colModel: [
                   { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 25, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },

                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 80, editable: false, formatter: lblStyleKeynumber, },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 60, editable: false, formatter: lblcolprint, },
                    { name: 'EDP_NUMBER', index: 'EDP_NUMBER', align: 'left', width: 90, editable: false, formatter: lblEDPDesc, },
                    { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: 80, editable: false, formatter: lblPONUMBERDesc, },

                    { name: 's1', index: 's1', align: 'center', width: 40, formatter: TextBoxS1, editable: false, },
                    { name: 's2', index: 's2', align: 'center', width: 40, formatter: TextBoxS2, editable: false, },
                    { name: 's3', index: 's3', align: 'center', width: 40, formatter: TextBoxS3, editable: false, },
                    { name: 's4', index: 's4', align: 'center', width: 40, formatter: TextBoxS4, editable: false, },
                    { name: 's5', index: 's5', align: 'center', width: 40, formatter: TextBoxS5, editable: false, },
                    { name: 's6', index: 's6', align: 'center', width: 40, formatter: TextBoxS6, editable: false, },
                    { name: 's7', index: 's7', align: 'center', width: 40, formatter: TextBoxS7, editable: false, },
                    { name: 's8', index: 's8', align: 'center', width: 40, formatter: TextBoxS8, editable: false, },
                    { name: 's9', index: 's9', align: 'center', width: 40, formatter: TextBoxS9, editable: false, },
                    { name: 's10', index: 's10', align: 'center', width: 40, formatter: TextBoxS10, editable: false, },
                    { name: 's11', index: 's11', align: 'center', width: 40, formatter: TextBoxS11, editable: false, },
                    { name: 's12', index: 's12', align: 'center', width: 40, formatter: TextBoxS12, editable: false, },
                    { name: 's13', index: 's13', align: 'center', width: 40, formatter: TextBoxS13, editable: false, },
                    { name: 's14', index: 's14', align: 'center', width: 40, formatter: TextBoxS14, editable: false, },
                    { name: 's15', index: 's15', align: 'center', width: 40, formatter: TextBoxS15, editable: false, },
                    { name: 'cTotalQty', index: 'cTotalQty', align: 'center', editable: false, formatter: lblTotal1, width: 40, },




                    { name: 'KeyNo', index: 'KeyNo', align: 'center', hidden: true, },
                    { name: 'StyleName', index: 'StyleName', align: 'center', hidden: true, editable: false, },
                    { name: 'ItemDesc', index: 'ItemDesc', align: 'center', hidden: true, editable: false, },
                    { name: 'ColorID', index: 'ColorID', align: 'center', hidden: true, editable: false, },
                    { name: 'PrintID', index: 'PrintID', align: 'center', hidden: true, editable: false, },
                    { name: 'colorName', index: 'colorName', align: 'center', hidden: true, editable: false, },
                    { name: 'C_RecQty', index: 'C_RecQty', align: 'center', hidden: true, editable: false, },
                    { name: 'Ch_Ord_Dt', index: 'Ch_Ord_Dt', align: 'center', hidden: true, editable: false, },
                    { name: 'TotalQty', index: 'TotalQty', align: 'center', hidden: true, editable: false, },
                    { name: 'remark', index: 'TotalQty', align: 'center', hidden: true, editable: false, },
                    { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 1, editable: false, hidden: true, },
                    { name: 'RecQty', index: 'RecQty', align: 'right', width: 1, editable: false, hidden: true, },
                    { name: 'New_Ex_Factory', index: 'New_Ex_Factory', align: 'left', width: 1, hidden: true, editable: false, },

                    { name: 'C_s1', index: 'C_s1', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s2', index: 'C_s2', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s3', index: 'C_s3', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s4', index: 'C_s4', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s5', index: 'C_s5', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s6', index: 'C_s6', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s7', index: 'C_s7', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s8', index: 'C_s8', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s9', index: 'C_s9', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s10', index: 'C_s10', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s11', index: 'C_s11', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s12', index: 'C_s12', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s13', index: 'C_s13', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s14', index: 'C_s14', align: 'center', hidden: true, editable: false, },
                    { name: 'C_s15', index: 'C_s15', align: 'center', hidden: true, editable: false, },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 1, hidden: true },



        ],
        pager: '#Pagging',
        viewrecords: true,
        height: 350,
        width: 980,
        rowNum: 1000,
        gridview: true,
        multiselect: false,
        sortorder: 'desc',
        cmTemplate: { sortable: false },
        gridview: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {
            // ChangeSizeOFGrid();
            //  CalclulateOnload();
            changeHeaderText();
            CalclulateOnload();
            EditiCurrentValur();
            //  RECalclulateOnload();
        },
    });
}
function AllEditiField() {

    var JDept = $("#HDept").val();
    var JDate = $("#HDate").val();
    var Jlblordername = $("#lblProcessName").text();
    var Jddl_OrderNo = $('#DDLChno').find("option:selected").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/Alleditfield",
        contentType: "application/json; charset=utf-8",
        data: { Dept: JSON.stringify(JDept), Date: JSON.stringify(JDate), lblordername: JSON.stringify(Jlblordername), ddl_OrderNo: JSON.stringify(Jddl_OrderNo), },
        dataType: "json",
        async: false,
        success: function (response) {

            $.each(response.d, function () {
                $("#lblBuyer").text(this.Buyer);
                $("#lblStyle").text(this.Style);
                $("#lblKeynumber").text(this.KeyNo);
                $("#txtareaREmark").val(this.remark);
                $("#txtDeliveryDate").val(this.DeliveryDate);
                $("#txtDate").val(this.Date);
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function CalclulateOnload() {

    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();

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
function EditiCurrentValur() {

    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var C_s1 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s1')
        var C_s2 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s2')
        var C_s3 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s3')
        var C_s4 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s4')
        var C_s5 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s5')
        var C_s6 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s6')
        var C_s7 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s7')
        var C_s8 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s8')
        var C_s9 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s9')
        var C_s10 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s10')
        var C_s11 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s11')
        var C_s12 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s12')
        var C_s13 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s13')
        var C_s14 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s14')
        var C_s15 = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_s15')
        var CurrentQty = $('#CommonProdutionGRid').jqGrid('getCell', CurrRow, 'C_RecQty')

        $('#Txts1-' + CurrRow).val(C_s1)
        $('#Txts2-' + CurrRow).val(C_s2)
        $('#Txts3-' + CurrRow).val(C_s3)
        $('#Txts4-' + CurrRow).val(C_s4)
        $('#Txts5-' + CurrRow).val(C_s5)
        $('#Txts6-' + CurrRow).val(C_s6)
        $('#Txts7-' + CurrRow).val(C_s7)
        $('#Txts8-' + CurrRow).val(C_s8)
        $('#Txts9-' + CurrRow).val(C_s9)
        $('#Txts10-' + CurrRow).val(C_s10)
        $('#Txts11-' + CurrRow).val(C_s11)
        $('#Txts12-' + CurrRow).val(C_s12)
        $('#Txts13-' + CurrRow).val(C_s13)
        $('#Txts14-' + CurrRow).val(C_s14)
        $('#Txts15-' + CurrRow).val(C_s15)
        $('#lbltotal2-' + CurrRow).text(CurrentQty)

    }
}
function RECalclulateOnload() {

    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();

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
function PopupAwingJobWorkCost() {
    $("#PopupAwingJobWorkCost").dialog({
        width: 290,
        height: 189,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
    });
    $('#PopupAwingJobWorkCost').dialog('open');
    $('#PopupAwingJobWorkCost').parent().appendTo($("form:first"))
    return false;


};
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
function CheckQty() {

    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();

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

        var tot_qty = 0;
        tot_qty = (parseFloat(partxtId1)) + (parseFloat(txtId2)) + (parseFloat(txtId3)) + (parseFloat(txtId4)) + (parseFloat(txtId5)) +
            (parseFloat(txtId6)) + (parseFloat(txtId7)) + (parseFloat(txtId8)) + (parseFloat(txtId9)) + (parseFloat(txtId10)) + (parseFloat(txtId11)) +
            (parseFloat(txtId12)) + (parseFloat(txtId13)) + (parseFloat(txtId14)) + (parseFloat(txtId15));
        if (txtId1 != "0" || txtId2 != "0" || txtId3 != "0" || txtId4 != "0" || txtId5 != "0" || txtId6 != "0" || txtId7 != "0" || txtId8 != "0" || txtId9 != "0" || txtId10 != "0" || txtId11 != "0" || txtId12 != "0" || txtId13 != "0" || txtId14 != "0" || txtId15 != "0") {
            if (tot_qty > parseFloat($('#lbltotal2-' + CurrRow).text())) {
                alert('Entered Quantity Can Not Be More than Balance Quantity.');
                return;
            }
        }
    }
}
function Print() {

    var Print = $("#HPrint").val();


    var lblProcessName = $("#lblProcessName").text();
    var LblAddEdit = $("#LblAddEdit").text();
    var lblGenchallaneno = $("#lblGenchallaneno").text();
    var Jddl_OrderNo = $("#DDLChno").find("option:selected").val();


    //if (Print != 0) {
    var url = "";
    if (LblAddEdit.trim().toUpperCase() == "EDIT MODE") {

        url = "../../../../../Reports/Default.aspx?Chno=" + Jddl_OrderNo + "&ChallanType=" + lblProcessName;
        window.open(url, 'popup_windkow322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
        self.close();

    }
    else {

        url = "../../../../../Reports/Default.aspx?Chno=" + lblGenchallaneno + "&ChallanType=" + lblProcessName;
        window.open(url, 'popup_windkow322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
        self.close();
        //  }
    }
}
////check Production
function BindGridProduction() {

    var Edpno = "";
    var HDept = $("#HDept").val();
    var JlblKeynumber = $("#lblKeynumber").text();
    var idDetails = jQuery("#CommonProdutionGRid").getDataIDs();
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
        var EdpnoGRid = $('#lbl1Edp-' + CurrRow).text()
        if (txtId1 != "0" || txtId2 != "0" || txtId3 != "0" || txtId4 != "0" || txtId5 != "0" || txtId6 != "0" || txtId7 != "0" || txtId8 != "0" || txtId9 != "0" || txtId10 != "0" || txtId11 != "0" || txtId12 != "0" || txtId13 != "0" || txtId14 != "0" || txtId15 != "0") {

            Edpno += EdpnoGRid + ",";
        }
    }



    $('#grdProductionAvg').jqGrid('GridUnload')
    $("#grdProductionAvg").jqGrid({
        url: URL + '/grdCommProductionAvg',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            key_number: JlblKeynumber, Dept: HDept, EDP_Number: Edpno,
        },
        colNames: ['Fabric', 'Print <br/> Colour', 'Quality', 'Cuttable<br/>Width', 'Fabric<br/>Type', 'Processed<br/>Fabric', 'Purchase<br/>Type', 'Cons<br/>Unit'
            , 'Purchase<br/> Unit', 'Width', 'Cut. UOM', 'Prod. <br/>Avg. (After PP)', 'Layer<br/> Wastage', 'CPL %', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',
            '', '', '', '',
        ],
        colModel: [
                    { name: 'FabricName', index: 'fabricName', align: 'left', width: 60, editable: false },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 50, editable: false, formatter: lblPrintColourName },
                    { name: 'qualityName', index: 'qualityName', align: 'left', width: 70, editable: false, },
                    { name: 'Width', index: 'Width', align: 'right', width: 50, editable: false, },
                    { name: 'Fabric_type', index: 'Fabric_type', align: 'right', width: 50, editable: false, },
                    { name: 'Fab_Acc_Process', index: 'Fab_Acc_Process', align: 'right', width: 60, editable: false, },
                    { name: 'Purchasename', index: 'Purchasename', align: 'left', width: 70, editable: false, },
                    { name: 'UNITS', index: 'UNITS', align: 'center', width: 40, editable: false, },
                    { name: 'punit', index: 'Punit', align: 'center', width: 40, editable: false, },
                    { name: 'PP_Width', index: 'PP_Width', align: 'center', width: 40, formatter: TextPP_Width, editable: false, },
                    { name: 'CutUOM', index: 'CutUOM', align: 'center', width: 50, formatter: DllCutUOM, editable: false, },
                    { name: 'revised_cutting_avg', index: 'revised_cutting_avg', align: 'center', width: 50, formatter: Textrevised_cutting_avg, editable: false, },
                    { name: 'PP_Cut_Wastage', index: 'PP_Cut_Wastage', align: 'center', width: 50, formatter: TextPP_Cut_wastage, editable: false, },
                    { name: 'PP_CPL_Wastage', index: 'PP_CPL_Wastage', align: 'center', width: 40, formatter: TextPP_CPL_Wastage, editable: false, },

                    { name: 'Fabric', index: 'Fabric', align: 'center', hidden: true, },
                    { name: 'Key_number', index: 'Key_number', align: 'center', hidden: true, editable: false, },
                    { name: 'Fabric', index: 'Fabric', align: 'center', hidden: true, editable: false, },
                    { name: 'Style_Fab_ID', index: 'Style_Fab_ID', align: 'center', hidden: true, editable: false, },
                    { name: 'Type', index: 'Type', align: 'center', hidden: true, editable: false, },
                    { name: 'SIZEID', index: 'SIZEID', align: 'center', hidden: true, editable: false, },
                    { name: 'print', index: 'print', align: 'center', hidden: true, editable: false, },
                    { name: 'Colour', index: 'Colour', align: 'center', hidden: true, editable: false, },
                    { name: 'Quality', index: 'Quality', align: 'center', hidden: true, editable: false, },
                    { name: 'Purchase_type', index: 'Purchase_type', align: 'center', hidden: true, editable: false, },
                    { name: 'iunit', index: 'iunit', align: 'center', hidden: true, editable: false, },
                    { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'center', hidden: true, editable: false, },
                    { name: 'Final_UOM', index: 'Final_UOM', align: 'center', hidden: true, editable: false, },
                    { name: 'revised_cutting_avg', index: 'revised_cutting_avg', align: 'center', hidden: true, editable: false, },
                    { name: 'revised_cutting_avg', index: 'revised_cutting_avg', align: 'center', hidden: true, editable: false, },
                    { name: 'Cutting_Avg', index: 'Cutting_Avg', align: 'center', hidden: true, editable: false, },
                    { name: 'CplReq', index: 'CplReq', align: 'center', hidden: true, editable: false, },
                    { name: 'PP_Cut_wastage', index: 'PP_Cut_wastage', align: 'center', hidden: true, editable: false, },
                    { name: 'PP_CPL_Wastage', index: 'PP_CPL_Wastage', align: 'center', hidden: true, editable: false, },
                    { name: 'colourName', index: 'colourName', align: 'left', width: 50, editable: false, hidden: true, },



        ],
        pager: '#Pagging',
        viewrecords: true,
        height: 350,
        width: 970,
        rowNum: 1000,
        sortorder: 'desc',
        gridview: true,
        multiselect: false,
        sortorder: 'desc',
        cmTemplate: { sortable: false },
        viewrecords: true,
        gridview: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {

        },
    });
}
function lblPrintColourName(cellvalue, options, rowObject) {
    var Printvalue = "";
    var CName = "";
    if (cellvalue == null) {
        Printvalue = "";
    } else {
        Printvalue = cellvalue;
    }

    var ColourName = rowObject.colourName;
    if (ColourName == null) {
        CName = "";
    } else {
        CName = ColourName;
    }

    return '<lable styele="color:red" id="lbl1Print1-' + options.rowId + '">' + Printvalue + '</lable> </Br> </Br>'
    + '<lable styele="color:red" id="lbl1Color1-' + options.rowId + '">' + CName + '</lable> '


}
function TextPP_CPL_Wastage(cellvalue, options, rowObject) {
    return '<input type="text" value="' + cellvalue + '"  tabindex="10" id="TxtsCPL1-' + options.rowId + '" class="txtgrid" maxlength="5" onblur="ValidatePP(' + options.rowId + ',1)" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function TextPP_Cut_wastage(cellvalue, options, rowObject) {

    return '<input type="text" value="' + cellvalue + '"  tabindex="10" id="TxtsCut1-' + options.rowId + '" class="txtgrid" maxlength="5" onblur="ValidatePP(' + options.rowId + ',2)" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function Textrevised_cutting_avg(cellvalue, options, rowObject) {
    return '<input type="text" value="' + cellvalue + '"  tabindex="10" id="Txtscutting1-' + options.rowId + '" class="txtgrid" maxlength="5" onblur="ValidatePP(' + options.rowId + ',3)" onkeypress="return restrictInput(this, event, integerOnly);"  />'
        + '<label style="display:none" id="lblcutting1-' + options.rowId + '">' + cellvalue + '</label>';
}
function DllCutUOM(cellvalue, options, rowObject) {
    return '<select id="TxtsCutUOM1-' + options.rowId + '"><option value="0">--Select--</option>'
        + '<option value="5">KGS</option>'
        + '<option value="2">MTR</option>'
        + '<option value="14">YRD</option></select>';
}
function TextPP_Width(cellvalue, options, rowObject) {
    return '<input type="text" value="' + cellvalue + '"  tabindex="10" id="TxtWidth1-' + options.rowId + '" class="txtgrid" maxlength="5" onblur="ValidatePP(' + options.rowId + ',4)" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function Popgrd_ProductionAvg() {
    $("#grd_ProductionAvg").dialog({
        width: 1010,
        height: 490,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
    });
    $('#grd_ProductionAvg').dialog('open');
    $('#grd_ProductionAvg').parent().appendTo($("form:first"))
    return false;

};

