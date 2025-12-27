var URL = "ProductionPallaEntryOrder.aspx";
var BtnCount = 0;
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    BindProcessFor();
    BindGSTChallanHead();

    $(function () {
        $("#confirm-message-dialog").dialog({
            autoOpen: false,
            modal: true,
            closeOnEscape: false,
            buttons: {
                Yes: function () {
                    $(this).dialog("close");
                    $(this).data("callback")(true);
                },
                No: function () {
                    $(this).dialog("close");
                    PopupAwingJobWorkCost();
                    $("#BtnSaveRate").show();
                    BtnCount = 0;
                    // $(this).data("callback")(false);
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");
    });

    $('#DDlJobber').change(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var CompCode = $("#HCompcode").val();
        var party = $("#DDlJobber").find("option:selected").val();
        var Date = $("#DDLChallanDate").find("option:selected").val();
        var FormType = "Production";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "btnSaveRateCheck");



        GetGSTBillHead();
        GetProduction_TaxInvoiceYN();
        BindAlias()
        BindJobCostRate();
        BindChallanDate();
        //  BindGenerateChallanNo();
    });

    $('#txtCost').keypress(function (e) {
        if (e.which == 13) {//Enter key pressed
            $('#BtnSaveRate').click();
            //   return false;
        }
    });

    $("#btnSaveRateCheck").click(function () {

        var dvProcessFor = GetSelectedItemfromDropDown("dvProcessFor");

        if (dvProcessFor != "" || $("#HMultiRequiredfor").val() != "1") {
            Save();
        }
        else {
            $("#dialog").empty();
            $("#dialog").append("No process set. Do you want continue");
            $("#dialog").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                buttons: {
                    "Yes": function () {
                        Save();
                        $("#dialog").dialog("close");
                    },
                    "No": function () {
                        $("#dvProcessFor").jqxComboBox("Open");
                        $("#dialog").dialog("close");
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }

    });

    $("#BtnSaveRate").click(function () {

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var txtCost = $("#txtCost").val();
        var HtextRate = $("#HtextRate").val();
        if (txtCost == "0" || txtCost == "" || HtextRate == "0") {
            alert("Rate Can't be 0");
            return false;
        }

        var JobberType = $('#DDlJobber').find('option:selected').attr("data-title");

        var txtApproxRate = $("#txtApproxRate").val();
        if ((txtApproxRate == "0" || txtApproxRate == "") && JobberType == "External") {
            alert("Garment Rate Can't be 0");
            return false;
        }

        var HSNCODE = $("#txtHSNCODE").val();
        if ((HSNCODE == "0" || HSNCODE == "") && JobberType == "External") {
            alert("Enter HSN CODE..");
            return false;
        }

        $("#BtnSaveRate").hide();
        var party = $('#DDlJobber').find('option:selected').val();
        var dept_id = $("#Hdept_id").val();

        if (BtnCount == 0) {
            BtnCount = 1;

            if (JobberType == "External") {
                $.ajax(
                {
                    type: "GET",
                    url: URL + '/GetMaxRate',
                    contentType: "application/json; charset=utf-8",
                    data: { vendor: JSON.stringify(party), PoProcessType: JSON.stringify(dept_id) },
                    dataType: "json",
                    success: function (r) {

                        var required = r.d.toString().trim();
                        var Cost = $("#txtCost").val();
                        if (parseFloat(Cost) > parseFloat(required) && parseFloat(required) > 0) {
                            confirmMessageDialog("Maximum Order Price of Existing Challan is " + required, SaveRecordOtherProcess);
                        }
                        else {
                            SaveRecordOtherProcess();
                        }

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
            }
            else
                SaveRecordOtherProcess();
        }

        var lblordername = $("#lblProcessName").text();


        $('#PopupAwingJobWorkCost').dialog("option", "hide", { effect: "explode", duration: 1000 }).dialog("close");

        $('#PopupAwingJobWorkCost').parent().$('#ifrmaAddMode').dialog("close");

        $("#txtCost").val(0);

    });

    function confirmMessageDialog(message, callback) {
        $('#confirm-message-dialog-message').text(message);
        $('#confirm-message-dialog').data("callback", callback).dialog("open");
    };

    $("#BtnCancelRate").click(function () {
        $('#PopupAwingJobWorkCost').dialog("option", "hide", { effect: "explode", duration: 1000 }).dialog("close");
        $("#btnSaveRateCheck").show();
    })

    //if ($(window).width() < 1024) {
    //    $(window).bind('resize', function () {
    //        $("#BindGridPallaOrder").setGridWidth($(window).width() - 50);
    //    }).trigger('resize');
    //} else {
    //    $(window).bind('resize', function () {
    //        $("#BindGridPallaOrder").setGridWidth($(window).width() - 60);
    //    }).trigger('resize');
    //}

    $("#BrnPtint").click(function () {
        Print();
    })
    $('#DDLChallanDate').change(function () {

        var SelChallanDate = $('#DDLChallanDate').find('option:selected').val();
        $('#lblDate').text(SelChallanDate);
        $("#HDate").val(SelChallanDate);

        BindGenerateChallanNo();
    });
});
function cal_GarmentValue() {
    var txtApproxRate = $("#txtApproxRate").val()
    var lbltl = $("#lbltl").text()
    $("#ApproxValue").val("0");

    $("#ApproxValue").val(parseFloat(txtApproxRate) * parseFloat(lbltl));
}
function Save() {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var JDDlJobber = $('#DDlJobber').find("option:selected").val();
    if (JDDlJobber == 0) {
        alert("Please Select Jobber From List.")
        return false;
    }

    if ($("#lblGenchallaneno").text().indexOf("-E-") > 0) {
        if ($("#ApproxValue").val() == "") {
            alert('Enter Approx Value ');
            return false;
        }

        if (parseInt($("#ApproxValue").val()) < 1) {
            alert('Enter Approx Value ');
            return false;
        }
    }

    if ($("#DDLGSTChallanHead").find("option:selected").val() != "EWAY BILL" && $("#DDLGSTChallanHead").find("option:selected").val() != "DS2" &&
        ($("#txtBillHeadValue").val() == "" || $("#ApproxValue").val() == "")) {

        alert("Enter " + $("#DDLGSTChallanHead").find("option:selected").val() + " No./Approx Value");
        return false;
    }


    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();
    var CheckGrid = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ckb" + CurrRow + "").prop('checked') == false;
        if (check == false) {
            CheckGrid = 1

        }
    }
    if (CheckGrid != 1) {
        alert("Please Select At least One Record")
        return false;
    }

    var GrandTotal = ($("#lbltl").text() == '' ? '0' : $("#lbltl").text());

    if (GrandTotal == 0) {
        alert("Please enter Qty !");
        return false;
    }

    var edit = $("#Hedit").val();
    //if (edit == "add") {
    //    GetCheckAllData();
    //} else {
    $("#btnSaveRateCheck").hide();
    PopupAwingJobWorkCost();
    //}

}
function BindProcessFor() {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindProcessFor",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;

            $("#dvProcessFor").jqxComboBox({
                selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "NAME"
                , valueMember: "NAME", checkboxes: true, width: 150, height: 25, placeHolder: 'Process ...'
                , searchMode: 'containsignorecase', autoComplete: true
            });

            //$("#dvProcessFor").jqxComboBox('checkItem', Factory);
            SetSelectedItemfromDropDown('dvProcessFor', $("#HSelectMultiRequiredfor").val());
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

    $("#dvProcessFor").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {

            }
        }
    });
}
function toDate(dateStr) {
    var parts = dateStr.split("-");
    return new Date(parts[2], parts[1] - 1, parts[0]);
}
function GetProduction_TaxInvoiceYN() {

    var party = $('#DDlJobber').find('option:selected').val();
    var Ccode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + '/GetProduction_TaxInvoiceYN',
        contentType: "application/json; charset=utf-8",

        data: { compcode: JSON.stringify(Ccode), partyid: JSON.stringify(party) },
        dataType: "json",
        success: function (r) {
            var required = r.d.toString().trim();
            $('#ddlReq_TaxInvoice option').map(function () {
                if ($(this).val() == required) return this;
            }).attr('selected', 'selected');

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
function GetGSTBillHead() {

    var party = $('#DDlJobber').find('option:selected').val();
    var Ccode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + '/GetGST_BillHead',
        contentType: "application/json; charset=utf-8",

        data: { compcode: JSON.stringify(Ccode), partyid: JSON.stringify(party) },
        dataType: "json",
        success: function (r) {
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
function JSLoadMethod(edit, StyleName, StyleID, Date, dept_id, OrderType, KeyNo, Buyer, ComcodePremises, ProcessName
    , Jobber, challanNo, EmbType, ProcessType, CompCode, LoginName, DConvertDate, RecCounter, MultiRequiredfor, SelectMultiRequiredfor, SpecialPer, GST_BillNo, IRNNO) {

    if (MultiRequiredfor == "1")
        $(".MRequired").show();
    else
        $(".MRequired").hide();

    $("#HMultiRequiredfor").val(MultiRequiredfor);
    $("#HSelectMultiRequiredfor").val(SelectMultiRequiredfor);
    $("#HSpecialPer").val(SpecialPer);

    $("#HReceived").val(RecCounter);
    if (parseInt(RecCounter) != 0 || GST_BillNo.trim() != '' || IRNNO.trim() != '') {
        $("#btnSaveRateCheck").hide();
    }


    BtnCount = 0;

    $("#Hedit").val(edit);
    $("#HStyleName").val(StyleName);
    $("#HStyleID").val(StyleID);
    $("#HDate").val(Date);
    $("#HKeyNo").val(KeyNo);
    $("#Hdept_id").val(dept_id);
    $("#HOrderType").val(OrderType);
    $("#HBuyer").val(Buyer);
    $("#HPremises").val(ComcodePremises);
    $("#HProcessName").val(ProcessName);
    $("#HCompcode").val(CompCode);
    $("#HJobber").val(Jobber);
    $("#HchallanNo").val(challanNo);
    $("#HProcessType").val(ProcessType);
    $("#HLoginname").val(LoginName);
    if (EmbType != "") {
        $("#lblEmbTypeTxt").show();
        $("#lblEmbType").show();
    }
    else {
        $("#lblEmbTypeTxt").hide();
        $("#lblEmbType").hide();
    }
    $("#lblEmbType").text(EmbType);

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    BindJobber();
    BindFloor();

    if (edit.trim() == "add") {

        $("#LblAddEdit").text("Add Mode");
        $("#lblProcessName").text(ProcessName);
        $("#lblBuyer").text(Buyer);
        $("#lblStyle").text(StyleName);
        $("#lblKeynumber").text(KeyNo);
        $("#lblDeliveryDate").text(DConvertDate);
        $("#lblDate").text(Date);

        BindGenerateChallanNo();
        BindGridPallaOrder();


    } else {

        $("#lblGenchallaneno").text(challanNo);
        $("#HProcessName").val(ProcessName);

        $("#DDlJobber").val(Jobber).attr("selected", "selected");
        $("#DDlJobber").attr('disabled', 'disabled');

        AllEditiField();
        BindMaimGrid1();
        GetGSTBillHead();
        $("#BrnPtint").show();

    }
    BindAlias();

    if (SpecialPer == 1)
        $("#btnSaveRateCheck").show();

}
function BindJobber() {

    var Jdep_id = $("#Hdept_id").val();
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
              $('#DDlJobber').append($("<option></option>").attr("value", this.ptyName).text(this.NAME).attr("title", this.ptytitle).attr("data-title", this.PartyType));
          });
          BindChallanDate();
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }

  });



}
function BindAlias() {


    $("#lblAliasName").text('');
    var CompCode = $("#HPremises").val();
    var JJobber = $("#DDlJobber").find("option:selected").val();
    var JJobberText = $("#DDlJobber").find("option:selected").text();
    $("#lblJobberAddress").text($("#DDlJobber").find("option:selected").attr("title"));
    $.ajax(
  {
      type: "GET",
      url: URL + "/BindAlias",
      contentType: "application/json; charset=utf-8",
      data: {
          CompCode: JSON.stringify(CompCode), Jobber: JSON.stringify(JJobber)
      },
      dataType: "json",
      async: false,
      success: function (response) {
          if (response.d != "0")
              $("#lblAliasName").text(response.d)
          //if (response.d == "0") {
          //    $("#lblAliasName").text(JJobberText)
          //} else {
          //    $("#lblAliasName").text(response.d)
          //}

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}

function BindGenerateChallanNo() {
    var JCompCode = $("#HPremises").val();
    var JDept = $("#Hdept_id").val();
    var JEmbType = $("#lblEmbType").text();
    var JDate = $("#HDate").val();
    var Jobber = $('#DDlJobber').find('option:selected').val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/GenerateChallanNo",
      contentType: "application/json; charset=utf-8",
      data: {
          compcode: JSON.stringify(JCompCode), date: JSON.stringify(JDate), EmbType: JSON.stringify(JEmbType), Dept: JSON.stringify(JDept), Jobber: JSON.stringify(Jobber),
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

function BindGridPallaOrder() {

    var Jdep_id = $("#Hdept_id").val();
    var JStyleID = $("#HStyleID").val();
    var JPremises = $("#HPremises").val();
    var JKeyNo = $("#HKeyNo").val();
    var JDate = $("#HDate").val();
    var EmbType = $("#lblEmbType").text();
    var JProcessType = $("#HProcessType").val();
    $('#BindGridPallaOrder').jqGrid('GridUnload')
    $("#BindGridPallaOrder").jqGrid({
        url: URL + '/BindGridPallaOrder',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Dept: Jdep_id, StyleID: JStyleID, Premises: JPremises, key_number: JKeyNo, EmbType: EmbType, ProcessType: JProcessType
        },
        colNames:
            [
            '<input type="checkbox" id="cboxAll" onclick="checkBox(event,this)" style="" />',
            '<label class="hreader1">Style<br/><br/>Key Number</label>',
            '<label class="hreader1">Print</label><br/><br/><label class="hreader1">Color</label>',
            '<label class="hreader1">EDP Number</label><br/><br/><label class="hreader1">Ex Factory DT</label>',
            '<label class="hreader1">PO Number</label><br/><br/><label class="hreader1">Desc</label>',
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
                    { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100, editable: false, formatter: lblStyleKeynumber, hidden: true },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 70, editable: false, formatter: lblcolprint, },
                    { name: 'EDP_NUMBER', index: 'EDP_NUMBER', align: 'left', width: 70, editable: false, formatter: lblEDPDesc, },
                    { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: 70, editable: false, formatter: lblPONUMBERDesc, },
                    { name: 's1', index: 's1', align: 'center', width: 30, formatter: TextBoxS1, editable: false, },
                    { name: 's2', index: 's2', align: 'center', width: 30, formatter: TextBoxS2, editable: false, },
                    { name: 's3', index: 's3', align: 'center', width: 30, formatter: TextBoxS3, editable: false, },
                    { name: 's4', index: 's4', align: 'center', width: 30, formatter: TextBoxS4, editable: false, },
                    { name: 's5', index: 's5', align: 'center', width: 30, formatter: TextBoxS5, editable: false, },
                    { name: 's6', index: 's6', align: 'center', width: 30, formatter: TextBoxS6, editable: false, },
                    { name: 's7', index: 's7', align: 'center', width: 30, formatter: TextBoxS7, editable: false, },
                    { name: 's8', index: 's8', align: 'center', width: 30, formatter: TextBoxS8, editable: false, },
                    { name: 's9', index: 's9', align: 'center', width: 30, formatter: TextBoxS9, editable: false, },
                    { name: 's10', index: 's10', align: 'center', width: 30, formatter: TextBoxS10, editable: false, },
                    { name: 's11', index: 's11', align: 'center', width: 30, formatter: TextBoxS11, editable: false, },
                    { name: 's12', index: 's12', align: 'center', width: 30, formatter: TextBoxS12, editable: false, },
                    { name: 's13', index: 's13', align: 'center', width: 30, formatter: TextBoxS13, editable: false, },
                    { name: 's14', index: 's14', align: 'center', width: 30, formatter: TextBoxS14, editable: false, },
                    { name: 's15', index: 's15', align: 'center', width: 30, formatter: TextBoxS15, editable: false, },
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
        height: 330,
        width: 935,
        rowNum: 1000,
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
            BindGridHeaderText();
        },
    });
}
var Celno = 1;
function checkboxFormatter(cellvalue, options, rowObject) {

    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    return '<input type="checkbox" id="ckb' + options.rowId + '" ' + _Disabled + ' onclick="checkBoxrow(' + options.rowId + ',this)" class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
}
function checkBoxrow(id) {


    CheckValueCalclulate(id);

    var check = $("#ckb" + id + "").prop('checked') == true;
    if (check == false) {
        $("#cboxAll").prop('checked', false);
    }
    CheckUncheck();
    cal_GarmentValue();
}
function checkBox(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();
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

    return '<lable style="font-size: 9px !important;" id="lbl1Style-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
     + '<lable style="font-size: 9px !important;" id="lbl1KeyNum-' + options.rowId + '">' + rowObject.KeyNo + '</lable> '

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

    return '<lable style="font-size: 9px !important;" id="lbl1Print-' + options.rowId + '">' + Printvalue + '</lable> </Br> </Br>'
    + '<lable style="font-size: 9px !important;" id="lbl1Color-' + options.rowId + '">' + ColourValue + '</lable> '

}
function lblEDPDesc(cellvalue, options, rowObject) {

    return '<lable style="font-size: 9px !important;" id="lbl1Edp-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
  + '<lable style="font-size: 9px !important;" id="lbl1New_Ex_Factory-' + options.rowId + '">' + rowObject.New_Ex_Factory + '</lable> '
    //  lbl1Desc
}
function lblPONUMBERDesc(cellvalue, options, rowObject) {

    return '<lable style="font-size: 9px !important;" id="lbl1PONO-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
  + '<lable style="font-size: 9px !important;" id="lbl1ItemDesc-' + options.rowId + '">' + rowObject.ItemDesc + '</lable> '
    //  lbl1Desc
}
function TextBoxS1(cellvalue, options, rowObject) {

    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    Celno = 1;
    var tabIndex = options.rowId + '0' + 1;

    if (cellvalue == 0) {
        return '<lable id="lblQtyS1-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + '  id="Txts1-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',1)"  onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS1-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
           + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts1-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',1)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';
}
function TextBoxS2(cellvalue, options, rowObject) {

    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    Celno = 2;
    var tabIndex = options.rowId + '0' + 2;

    if (cellvalue == 0) {
        return '<lable id="lblQtyS2-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts2-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',2)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS2-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
           + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts2-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',2)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);" />';
}
function TextBoxS3(cellvalue, options, rowObject) {

    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 3;
    Celno = 3;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS3-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts3-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',3)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);" />';

    }
    return '<lable id="lblQtyS3-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts3-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',3)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);" />';

}
function TextBoxS4(cellvalue, options, rowObject) {

    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 4;
    Celno = 4;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS4-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts4-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',4)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS4-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
          + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts4-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',4)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function TextBoxS5(cellvalue, options, rowObject) {
    var tabIndex = options.rowId + '0' + 5;
    Celno = 5;
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    if (cellvalue == 0) {
        return '<lable id="lblQtyS5-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts5-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',5)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return '<lable id="lblQtyS5-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts5-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',5)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS6(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 6;
    Celno = 6;
    if (cellvalue == 0) {
        return ' <lable id="lblQtyS6-' + options.rowId + '" style="display:none">' + cellvalue + '</lable></Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts6-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',6)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return ' <lable id="lblQtyS6-' + options.rowId + '">' + cellvalue + '</lable></Br> </Br>'
                + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts6-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',6)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS7(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 7;
    Celno = 7;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS7-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + '  id="Txts7-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',7)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS7-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" title="0" tabindex=' + tabIndex + ' ' + _Disabled + '  id="Txts7-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',7)"  onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS8(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";


    var tabIndex = options.rowId + '0' + 8;
    Celno = 8;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS8-' + options.rowId + '" style="display:none" >' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts8-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',8)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    }
    return '<lable id="lblQtyS8-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" title="0" tabindex=' + tabIndex + ' ' + _Disabled + ' id="Txts8-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',8)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS9(cellvalue, options, rowObject) {

    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 9;
    Celno = 9;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS9-' + options.rowId + '" style="display:none" >' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts9-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',9)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';

    }
    return '<lable id="lblQtyS9-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts9-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',9)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';

}
function TextBoxS10(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 10;
    Celno = 10;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS10-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts10-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',10)" onfocus="this.select();"onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return '<lable id="lblQtyS10-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts10-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',10)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS11(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 11;
    Celno = 11;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS11-' + options.rowId + '"  style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts11-' + options.rowId + '" class="txtgrid" maxlength="5" onkeyup="ValiDateCellQty(' + options.rowId + ',11)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return '<lable id="lblQtyS11-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0"  title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts11-' + options.rowId + '" class="txtgrid" maxlength="5" onkeyup="ValiDateCellQty(' + options.rowId + ',11)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS12(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 12;
    Celno = 12;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS12-' + options.rowId + '"  style="display:none">' + cellvalue + '</lable></Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts12-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',12)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';

    }
    return '<lable id="lblQtyS12-' + options.rowId + '">' + cellvalue + '</lable></Br> </Br>'
    + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts12-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',12)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';

}
function TextBoxS13(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 13;
    Celno = 13;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS13-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts13-' + options.rowId + '" maxlength="5"  class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',13)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

    }
    return '<lable id="lblQtyS13-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts13-' + options.rowId + '" maxlength="5"  class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',13)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"  />';

}
function TextBoxS14(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 14;
    Celno = 14;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS14-' + options.rowId + '" style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="text" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts14-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',14)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';

    }
    return '<lable id="lblQtyS14-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="text" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts14-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',14)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';

}
function TextBoxS15(cellvalue, options, rowObject) {
    var RecCounter = $("#HReceived").val();
    var _Disabled = "";
    if (RecCounter != "0")
        _Disabled = "disabled=disabled";

    var tabIndex = options.rowId + '0' + 15;
    Celno = 15;
    if (cellvalue == 0) {
        return '<lable id="lblQtyS15-' + options.rowId + '"style="display:none">' + cellvalue + '</lable> </Br> </Br>'
            + ' <input type="texts15" value="0" style="display:none" tabindex=' + tabIndex + ' id="Txts15-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',15)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';

    }
    return '<lable id="lblQtyS15-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
    + ' <input type="texts15" value="0" title="0" ' + _Disabled + ' tabindex=' + tabIndex + ' id="Txts15-' + options.rowId + '" maxlength="5" class="txtgrid" onkeyup="ValiDateCellQty(' + options.rowId + ',15)" onfocus="this.select();" onkeypress="return restrictInput(this, event, integerOnly);"   />';

}
function lblTotal1(cellvalue, options, rowObject) {

    return '<lable styele="color:red" id="lbltotal1-' + options.rowId + '">0</lable> </Br> </Br>'
    + '<lable styele="color:red" id="lbltotal2-' + options.rowId + '" title="0">0</lable> '
}
// validation
function ValiDateCellQty(id, index) {

    var lblQty = $("#lblQtyS" + index + "-" + id + "").text();
    var txtQty = $("#Txts" + index + "-" + id + "").val();
    $("#Txts" + index + "-" + id + "").attr('title', txtQty)

    if (parseFloat(lblQty) < parseFloat(txtQty)) {
        alert("Current Qty should be less than or equal to Balance Qty.");
        $("#Txts" + index + "-" + id + "").val(lblQty);
        $("#Txts" + index + "-" + id + "").attr('title', lblQty)
    } else if (txtQty == "") {
        $("#Txts" + index + "-" + id + "").val(0);
        $("#Txts" + index + "-" + id + "").attr('title', 0)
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
        $(CtrlTot).attr('title', parseFloat(TotalRowCurrQty))

    } else {
        var CtrlTot = '#lbltotal2-' + id;
        $(CtrlTot).text(parseFloat(0));
        $(CtrlTot).attr('title', 0)
    }

    if (txtId1 != 0 || txtId2 != 0 || txtId3 != 0 || txtId4 != 0 || txtId5 != 0 || txtId6 != 0 || txtId7 != 0 || txtId8 != 0 || txtId9 != 0 || txtId10 != 0 || txtId11 != 0 || txtId12 != 0 || txtId13 != 0 || txtId14 != 0 || txtId15 != 0)
        $('#ckb' + id + '').attr('checked', true);
    else
        $('#ckb' + id + '').attr('checked', false);

}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //alert(e.which)
    if (character == "." && e.which == 46) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40 || e.which == 46) {
        if (character.match(restrictionType) || code == 39) {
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
        $('#Txts1-' + CurrRow).attr('title', txtId1)
        $('#Txts2-' + CurrRow).val(txtId2);
        $('#Txts2-' + CurrRow).attr('title', txtId2)
        $('#Txts3-' + CurrRow).val(txtId3);
        $('#Txts3-' + CurrRow).attr('title', txtId3)
        $('#Txts4-' + CurrRow).val(txtId4);
        $('#Txts4-' + CurrRow).attr('title', txtId4)
        $('#Txts5-' + CurrRow).val(txtId5);
        $('#Txts5-' + CurrRow).attr('title', txtId5)
        $('#Txts6-' + CurrRow).val(txtId6);
        $('#Txts6-' + CurrRow).attr('title', txtId6)
        $('#Txts7-' + CurrRow).val(txtId7);
        $('#Txts7-' + CurrRow).attr('title', txtId7)
        $('#Txts8-' + CurrRow).val(txtId8);
        $('#Txts8-' + CurrRow).attr('title', txtId8)
        $('#Txts9-' + CurrRow).val(txtId9);
        $('#Txts9-' + CurrRow).attr('title', txtId9)
        $('#Txts10-' + CurrRow).val(txtId10);
        $('#Txts10-' + CurrRow).attr('title', txtId10)
        $('#Txts11-' + CurrRow).val(txtId11);
        $('#Txts11-' + CurrRow).attr('title', txtId11)
        $('#Txts12-' + CurrRow).val(txtId12);
        $('#Txts12-' + CurrRow).attr('title', txtId12)
        $('#Txts13-' + CurrRow).val(txtId13);
        $('#Txts13-' + CurrRow).attr('title', txtId13)
        $('#Txts14-' + CurrRow).val(txtId14);
        $('#Txts14-' + CurrRow).attr('title', txtId14)
        $('#Txts15-' + CurrRow).val(txtId15);
        $('#Txts15-' + CurrRow).attr('title', txtId15)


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
            $(CtrlTot).attr('title', parseFloat(TotalRowCurrQty))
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
        $('#Txts1-' + CurrRow).attr('title', 0)
        $('#Txts2-' + CurrRow).val(0);
        $('#Txts2-' + CurrRow).attr('title', 0)
        $('#Txts3-' + CurrRow).val(0);
        $('#Txts3-' + CurrRow).attr('title', 0)
        $('#Txts4-' + CurrRow).val(0);
        $('#Txts4-' + CurrRow).attr('title', 0)
        $('#Txts5-' + CurrRow).val(0);
        $('#Txts5-' + CurrRow).attr('title', 0)
        $('#Txts6-' + CurrRow).val(0);
        $('#Txts6-' + CurrRow).attr('title', 0)
        $('#Txts7-' + CurrRow).val(0);
        $('#Txts7-' + CurrRow).attr('title', 0)
        $('#Txts8-' + CurrRow).val(0);
        $('#Txts8-' + CurrRow).attr('title', 0)
        $('#Txts9-' + CurrRow).val(0);
        $('#Txts9-' + CurrRow).attr('title', 0)
        $('#Txts10-' + CurrRow).val(0);
        $('#Txts10-' + CurrRow).attr('title', 0)
        $('#Txts11-' + CurrRow).val(0);
        $('#Txts11-' + CurrRow).attr('title', 0)
        $('#Txts12-' + CurrRow).val(0);
        $('#Txts12-' + CurrRow).attr('title', 0)
        $('#Txts13-' + CurrRow).val(0);
        $('#Txts13-' + CurrRow).attr('title', 0)
        $('#Txts14-' + CurrRow).val(0);
        $('#Txts14-' + CurrRow).attr('title', 0)
        $('#Txts15-' + CurrRow).val(0);
        $('#Txts15-' + CurrRow).attr('title', 0)
        $('#lbltotal2-' + CurrRow).text(0);
        $('#lbltotal2-' + CurrRow).attr('title', 0)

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

    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();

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

    cal_GarmentValue();

}
function CalculateRowwiseData() {


    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();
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
    $("#lbltl").attr('title', TotalRowCurrQty);

    cal_GarmentValue();
}
function CalclulateOnload() {

    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();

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
            $(CtrlTot).attr('title', parseFloat(TotalRowCurrQty))
        }
    }
}
// Bind  Headertext
function BindGridHeaderText() {


    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();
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
        url: URL + "/BindGridHeaderText",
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
function BindJobCostRate() {


    var DDlJobber = $('#DDlJobber').find("option:selected").val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindJobCostRate",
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
function GetSelectedItemfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    var checkedText = "";
    $.each(items, function (index) {
        checkedItems += this.value + ", ";
        checkedText += this.label + ", ";
    });
    $("#" + Dropdown).attr('title', checkedText);
    return checkedItems;
}
function SetSelectedItemfromDropDown(Dropdown, Val) {
    var items = Val.split(',');
    var i = 0;
    for (i; i < items.length; i++) {
        $("#" + Dropdown).jqxComboBox('checkItem', items[i]);
    }
    $("#" + Dropdown).attr('title', Val);
}

// Saving Data
function SaveRecordOtherProcess() {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var JMode = $("#LblAddEdit").text();
    var JchallanNo = $("#lblGenchallaneno").text();
    var JCompcode = $("#HPremises").val();
    var JKeyNo = $("#lblKeynumber").text();
    var JStyleID = $("#HStyleID").val();
    var JDate = $("#lblDate").text();
    var JLoginName = $("#HLoginname").val();
    var Jdep_id = $("#Hdept_id").val();
    var Jlbledpnumber = "0";
    var JJobber = $("#DDlJobber").find("option:selected").val();
    var JtxtareaREmark = $("#txtareaREmark").val();
    var JDllJobwork = $("#DllJobwork").find("option:selected").val();
    var JDllcosttype = $("#Dllcosttype").find("option:selected").val();
    var JtxtCost = $("#txtCost").val();
    var JProcessName = $("#HProcessName").val();
    var Jlbl_ColorID = "0";
    var Jlbl_PrintID = "0";
    var JEmbType = $("#lblEmbType").text();
    var GridJdata = GetGridData();

    var GSTBillNo = $("#txtBillHeadValue").val();
    var GSTApproxVal = $("#ApproxValue").val();
    var ApproxRate = $("#txtApproxRate").val();

    var GST_Bill_Type = $("#DDLGSTChallanHead").find("option:selected").val();
    var Req_TaxInvoice = $("#ddlReq_TaxInvoice").find("option:selected").val();

    var MRequired = GetSelectedItemfromDropDown('dvProcessFor');
    var ddlFloor = $("#ddlFloor").find("option:selected").val();

    var HSNCODE = $("#txtHSNCODE").val();
    if (HSNCODE.length < 6) {
        alert("HSN Code should be minimum 6-Digits  ")
        return false;
    }

    $.ajax({
        type: 'POST',
        url: URL + "/InsertData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",lblMode:" + JSON.stringify(JMode) + ",challanno:" + JSON.stringify(JchallanNo)
            + ",RPremises:" + JSON.stringify(JCompcode) + ",lblkeyNo:" + JSON.stringify(JKeyNo) + ",RDate:" + JSON.stringify(JDate)
            + ",lbl_StyleID:" + JSON.stringify(JStyleID) + ",lbl_ColorID:" + JSON.stringify(Jlbl_ColorID) + ",lbl_PrintID:" + JSON.stringify(Jlbl_PrintID)
            + ",LoginName:" + JSON.stringify(JLoginName) + ",dep_id:" + JSON.stringify(Jdep_id) + ",lbledpnumber:" + JSON.stringify(Jlbledpnumber)
            + ",ddlJobber:" + JSON.stringify(JJobber) + ",txtremark:" + JSON.stringify(JtxtareaREmark) + ",DDLWorkType:" + JSON.stringify(JDllJobwork)
            + ",DDLCostType:" + JSON.stringify(JDllcosttype) + ",TxtCost:" + JSON.stringify(JtxtCost) + ",lblProcessName:" + JSON.stringify(JProcessName)
            + ",EmbType:" + JSON.stringify(JEmbType) + ",GST_BillNo:" + JSON.stringify(GSTBillNo)
            + ",GST_ApproxVal:" + JSON.stringify(GSTApproxVal) + ",GST_Bill_Type:" + JSON.stringify(GST_Bill_Type)
            + ",Req_TaxInvoice:" + JSON.stringify(Req_TaxInvoice) + ",MRequired:" + JSON.stringify(MRequired)
            + ",ApproxRate:" + JSON.stringify(ApproxRate) + ",HSN_CODE:" + JSON.stringify(HSNCODE) + ",Floor:" + JSON.stringify(ddlFloor) + "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert("Record saved Sucessfully !");
                var OrderType = $("#HOrderType").val();
                if (OrderType.trim().toUpperCase() == 'ORDER') {
                    Print();

                    window.parent.$("#ifrmaAddMode").dialog('close');
                    setTimeout(function () {
                        //parent.location.reload();
                    }, 2000)

                }
            } else {
                alert("Session Expired.Please Re-Login ...");
                $("#btnSaveRateCheck").show();
                return;
            }
        }
    });


}
function GetGridData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ckb" + CurrRow + "").prop('checked') == true;
        if (check == true) {
            //  jqg_CommonProdutionGRid_
            GridJdata[Arrindex] = {


                // "colorName": $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'colorName')
                "StyelID": $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'StyleName')
                , "ColorID": $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'ColorID')
                , "PrintID": $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'PrintID')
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
function PopupAwingJobWorkCost() {
    $("#PopupAwingJobWorkCost").dialog({
        width: 290,
        height: 189,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
        title: 'Sewing Job Work Cost '

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

    $('#PopupAwingJobWorkCost').dialog('open');
    $('#PopupAwingJobWorkCost').parent().appendTo($("form:first"))
    return false;


};
function CheckSession() {
    var JCompCode = $("#HCompcode").val();
    var JLoginName = $("#HLoginname").val();

    return $.ajax(
  {
      type: "GET",
      url: URL + "/CountSession",
      contentType: "application/json; charset=utf-8",
      data: { CompCode: JSON.stringify(JCompCode), LoginName: JSON.stringify(JLoginName) },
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

function Print() {

    var Print = $("#HPrint").val();


    var lblProcessName = $("#HProcessName").val();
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
// Check Balance Produciton
function GetCheckAllData() {

    var Hlbls1, Hlbls2, Hlbls3, Hlbls4, Hlbls5, Hlbls6, Hlbls7, Hlbls8, Hlbls9, Hlbls10, Hlbls11, Hlbls12, Hlbls13, Hlbls14, Hlbls15
    var s1, s2, s3, s4, s5, s6, s7, s8, s9, s10, s11, s12, s13, s14, s15, Qty
    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();
    var AllValue = "";
    var Edpnos = "", Edpqtys = "", EdpSqtys = "";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ckb" + CurrRow + "").prop('checked') == true;
        if (check == true) {
            var EdpNO = $('#lbl1Edp-' + CurrRow).text();
            s1 = $('#Txts1-' + CurrRow).val();
            if (s1 != "0") {
                Hlbls1 = $("#Hlbls1").text();
                s1 = s1
            }
            s2 = $('#Txts2-' + CurrRow).val()
            if (s2 != "0") {
                Hlbls2 = $("#Hlbls2").text();
                s2 = s2
            }
            s3 = $('#Txts3-' + CurrRow).val()
            if (s3 != "0") {
                Hlbls3 = $("#Hlbls3").text();
                s3 = s3
            }
            s4 = $('#Txts4-' + CurrRow).val()
            if (s4 != "0") {
                Hlbls4 = $("#Hlbls4").text();
                s4 = s4
            }
            s5 = $('#Txts5-' + CurrRow).val()
            if (s5 != "0") {
                Hlbls5 = $("#Hlbls5").text();
                s5 = s5
            }
            s6 = $('#Txts6-' + CurrRow).val()
            if (s6 != "0") {
                Hlbls6 = $("#Hlbls6").text();
                s6 = s6
            }
            s7 = $('#Txts7-' + CurrRow).val()
            if (s7 != "0") {
                Hlbls7 = $("#Hlbls7").text();
                s7 = s7
            }
            s8 = $('#Txts8-' + CurrRow).val()
            if (s8 != "0") {
                Hlbls8 = $("#Hlbls8").text();
                s8 = s8
            }
            s9 = $('#Txts9-' + CurrRow).val()
            if (s9 != "0") {
                Hlbls9 = $("#Hlbls9").text();
                s9 = s9
            }
            s10 = $('#Txts10-' + CurrRow).val()
            if (s10 != "0") {
                Hlbls10 = $("#Hlbls10").text();
                s10 = s10
            }
            s11 = $('#Txts11-' + CurrRow).val()
            if (s11 != "0") {
                Hlbls11 = $("#Hlbls11").text();
                s11 = s11
            }
            s12 = $('#Txts12-' + CurrRow).val()
            if (s12 != "0") {
                Hlbls12 = $("#Hlbls12").text();
                s12 = s12
            }
            var s13 = $('#Txts13-' + CurrRow).val()
            if (s13 != "0") {
                Hlbls13 = $("#Hlbls13").text();
                s13 = s13
            }
            s14 = $('#Txts14-' + CurrRow).val()
            if (s14 != "0") {
                Hlbls14 = $("#Hlbls14").text();
                s14 = s14
            }
            s15 = $('#Txts15-' + CurrRow).val()
            if (s15 != "0") {
                Hlbls15 = $("#Hlbls15").text();
                s15 = s15
            }

            Edpnos = Edpnos + "," + EdpNO;

            Qty = parseFloat(s1) + parseFloat(s2) + parseFloat(s3) + parseFloat(s4) + parseFloat(s5) + parseFloat(s6) + parseFloat(s7) + parseFloat(s8)
                + parseFloat(s9) + parseFloat(s10) + parseFloat(s11) + parseFloat(s12) + parseFloat(s13) + parseFloat(s14) + parseFloat(s15);

            Edpqtys = Edpqtys + " union all Select '" + EdpNO + "' as EDpno," + Qty + " as qty  ";

            EdpSqtys = EdpSqtys + " union all Select '" + EdpNO + "' as EDpno," + s1 + " as S1," + s2 + " as S2," + s3 + " as S3," + s4 + " as S4," + s5 + " as S5," + s6
                + " as S6," + s7 + " as S7," + s8 + " as S8," + s9 + " as S9," + s10 + " as S10," + s11 + " as S11," + s12 + " as S12," + s13 + " as S13," + s14 + " as S14,"
                + s15 + " as S15";



        }
    }
    BindGridProdIssue(Edpqtys, EdpSqtys, Edpnos)

}
function BindGridProdIssue(JStrParam, JStrParam_2, Edpnos) {


    var JKeyNumber = $("#lblKeynumber").text();
    var JCompCode = $("#HCompcode").val();
    var JStrParam_1 = Edpnos;
    var JStrParam = JStrParam;
    var JStrParam_2 = JStrParam_2;
    var JCh_Ord_No = $('#lblGenchallaneno').text();
    var JPartyID = $('#DDlJobber').find("option:selected").val();
    var Jrequired_for = $('#HProcessName').val();
    var JDepTId = $("#Hdept_id").val();

    $('#BindGridProdIssue').jqGrid('GridUnload')
    $("#BindGridProdIssue").jqGrid
        ({
            url: URL + "/BindGridProdIssue",
            mtype: 'POST',
            datatype: 'json',
            serializeGridData: function (getData) {
                return JSON.stringify(getData);
            },
            ajaxGridOptions: { contentType: "application/json" },
            postData:
                {
                    KeyNumber: JKeyNumber, CompCode: JCompCode, StrParam_1: JStrParam_1, StrParam: JStrParam, StrParam_2: JStrParam_2,
                    Ch_Ord_No: JCh_Ord_No, PartyID: JPartyID, required_for: Jrequired_for, DepTId: JDepTId
                },
            colNames:
                ['Item', 'UOM', 'Order Qty', 'Prod. Qty Including</br> Current'
                , 'Avg.', 'Total to be Issued</br> As Per Avg', 'Already</br> Issued'
                , 'Balance </br>To Be Issued', ''],
            colModel: [

                            { name: 'Item', index: 'Item', align: 'left', width: 200, search: false },
                            { name: 'UOM_Name', index: 'UOM_Name', align: 'left', width: 30, search: false },
                            { name: 'Edp_Qty', index: 'Edp_Qty', align: 'right', width: 40, search: false },
                            { name: 'Prod_Qty', index: 'Prod_Qty', align: 'right', width: 50, search: false },
                            { name: 'Final_Avg', index: 'Final_Avg', align: 'right', width: 30, search: false },
                            { name: 'Qty_To_Be_Issue', index: 'Qty_To_Be_Issue', align: 'right', width: 50, search: false },
                            { name: 'Issue_Qty', index: 'Issue_Qty', align: 'right', width: 50, search: false },
                            { name: 'AbsoluteBal', index: 'AbsoluteBal', align: 'right', width: 50, search: false, formatter: lblBal_to_Issue },
                            { name: 'Bal_to_Issue', index: 'Bal_to_Issue', align: 'right', width: 50, search: false, hidden: true },

            ],

            height: 250,
            pager: '#ChekPagging',
            height: 240,
            width: 800,
            rowNum: 20,
            rowList: [10, 20, 40, 60, 100, 200, 500, 1000, 10000],
            sortorder: 'desc',
            viewrecords: true,
            multiSearch: true,
            gridview: true,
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
            loadComplete: function (data) {

                var idDetails = jQuery("#BindGridProdIssue").getDataIDs();
                if (idDetails.length == 0) {

                    PopupAwingJobWorkCost();
                    return
                } else {
                    for (var j = 0; j < idDetails.length; j++) {
                        var CurrRow = j + 1;
                        var Bal_to_Issue = $('#BindGridProdIssue').jqGrid('getCell', CurrRow, 'Bal_to_Issue')
                        if (Bal_to_Issue != 0) {
                            OpenDailogFabricIssu();
                            return;
                        } else {

                            PopupAwingJobWorkCost();
                            return
                        }
                    }
                }
            },

        });

}
function lblBal_to_Issue(cellvalue, options, rowObject) {

    var Bal_to_IssueValue = rowObject.Bal_to_Issue;
    return '<label id="LblAbsoluteBalQty' + options.rowId + '">' + (Bal_to_IssueValue > 0 ? '<font color=red>' + cellvalue + '</font>' : '<font color=green>' + cellvalue * (-1) + '</font>') + '</label>';

}
function OpenDailogFabricIssu() {
    $("#DivBindGridProdIssue").dialog({
        width: 840,
        height: 345,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center']

    });
    $('#DivBindGridProdIssue').dialog('open');

    return false;
}
// Edit  Mode 
function AllEditiField() {

    var JDept = $("#Hdept_id").val();
    var lblGenchallaneno = $("#lblGenchallaneno").text();
    var JEmbType = $("#lblEmbType").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/Alleditfield",
        contentType: "application/json; charset=utf-8",
        data: { DDLChalanNO: JSON.stringify(lblGenchallaneno), Dept_Id: JSON.stringify(JDept), EmbType: JSON.stringify(JEmbType) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $("#lblBuyer").text(this.Buyer);
                $("#lblStyle").text(this.Style);
                $("#lblKeynumber").text(this.KeyNo);
                $("#txtareaREmark").val(this.remark);
                $("#lblDeliveryDate").text(this.DeliveryDate);
                $("#lblDate").text(this.Date);
                $("#lblEmbType").text(this.embType);
                $("#txtApproxRate").val(this.GarmentRate);
                $("#txtCost").val(this.Cost);
                $("#txtHSNCODE").val(this.HSN_CODE);
                $("#txtBillHeadValue").val(this.GST_BillNo);
                $("#DDLChallanDate").hide();
                $("#lblDate").show();
            });
            cal_GarmentValue();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindMaimGrid1() {

    var JDept = $("#Hdept_id").val();
    var lblGenchallaneno = $("#lblGenchallaneno").text();
    var JEmbType = $("#lblEmbType").text();

    $('#BindGridPallaOrder').jqGrid('GridUnload')
    $("#BindGridPallaOrder").jqGrid({
        url: URL + '/BindGridPallaOrderEdit',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            DDLChalanNO: lblGenchallaneno, Dept_Id: JDept, EmbType: JEmbType,
        },
        colNames: [
            '<input type="checkbox" id="cboxAll" onclick="checkBox(event,this)" style="" />',
            '<label class="hreader1">Style<br/><br/>Key Number</label>',
            '<label class="hreader1">Print</label><br/><br/><label class="hreader1">Color</label>',
            '<label class="hreader1">EDP Number</label><br/><br/><label class="hreader1">Ex Factory DT</label>',
            '<label class="hreader1">PO Number</label><br/><br/><label class="hreader1">Desc</label>',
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
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
                   { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },

                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100, editable: false, formatter: lblStyleKeynumber, hidden: true, },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 70, editable: false, formatter: lblcolprint, },
                    { name: 'EDP_NUMBER', index: 'EDP_NUMBER', align: 'left', width: 70, editable: false, formatter: lblEDPDesc, },
                    { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: 70, editable: false, formatter: lblPONUMBERDesc, },
                    { name: 's1', index: 's1', align: 'center', width: 35, formatter: TextBoxS1, editable: false, },
                    { name: 's2', index: 's2', align: 'center', width: 35, formatter: TextBoxS2, editable: false, },
                    { name: 's3', index: 's3', align: 'center', width: 35, formatter: TextBoxS3, editable: false, },
                    { name: 's4', index: 's4', align: 'center', width: 35, formatter: TextBoxS4, editable: false, },
                    { name: 's5', index: 's5', align: 'center', width: 35, formatter: TextBoxS5, editable: false, },
                    { name: 's6', index: 's6', align: 'center', width: 35, formatter: TextBoxS6, editable: false, },
                    { name: 's7', index: 's7', align: 'center', width: 35, formatter: TextBoxS7, editable: false, },
                    { name: 's8', index: 's8', align: 'center', width: 35, formatter: TextBoxS8, editable: false, },
                    { name: 's9', index: 's9', align: 'center', width: 35, formatter: TextBoxS9, editable: false, },
                    { name: 's10', index: 's10', align: 'center', width: 35, formatter: TextBoxS10, editable: false, },
                    { name: 's11', index: 's11', align: 'center', width: 35, formatter: TextBoxS11, editable: false, },
                    { name: 's12', index: 's12', align: 'center', width: 35, formatter: TextBoxS12, editable: false, },
                    { name: 's13', index: 's13', align: 'center', width: 35, formatter: TextBoxS13, editable: false, },
                    { name: 's14', index: 's14', align: 'center', width: 35, formatter: TextBoxS14, editable: false, },
                    { name: 's15', index: 's15', align: 'center', width: 35, formatter: TextBoxS15, editable: false, },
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
                    { name: 'GST_BillNo', index: 'GST_BillNo', align: 'left', width: 1, hidden: true },
                    { name: 'GST_ApproxVal', index: 'GST_ApproxVal', align: 'left', width: 1, hidden: true },
                    { name: 'GST_Bill_Type', index: 'GST_ApproxVal', align: 'left', width: 1, hidden: true },

        ],
        pager: '#Pagging',
        viewrecords: true,
        height: 330,
        width: 935,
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

            var GST_BillNo = $('#BindGridPallaOrder').jqGrid('getCell', 1, 'GST_BillNo');
            var GST_ApproxVal = $('#BindGridPallaOrder').jqGrid('getCell', 1, 'GST_ApproxVal');
            var GST_Bill_Type = $('#BindGridPallaOrder').jqGrid('getCell', 1, 'GST_Bill_Type');

            $("#txtBillHeadValue").val(GST_BillNo);

            $("#ApproxValue").val(GST_ApproxVal);

            $('#DDLGSTChallanHead option').map(function () {
                if ($(this).text() == GST_Bill_Type) return this;
            }).attr('selected', 'selected');

            BindGridHeaderText();
            EditiCurrentValur();
            CalclulateOnload();
            CalculateRowwiseData()
            var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                $('#ckb' + CurrRow + '').attr('checked', true);
                $('#cboxAll').attr('checked', true);
            }



        },
    });
}
function EditiCurrentValur() {

    var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var C_s1 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s1')
        var C_s2 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s2')
        var C_s3 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s3')
        var C_s4 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s4')
        var C_s5 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s5')
        var C_s6 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s6')
        var C_s7 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s7')
        var C_s8 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s8')
        var C_s9 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s9')
        var C_s10 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s10')
        var C_s11 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s11')
        var C_s12 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s12')
        var C_s13 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s13')
        var C_s14 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s14')
        var C_s15 = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_s15')
        var CurrentQty = $('#BindGridPallaOrder').jqGrid('getCell', CurrRow, 'C_RecQty')

        $('#Txts1-' + CurrRow).val(C_s1)
        $('#Txts1-' + CurrRow).attr('title', C_s1)
        $('#Txts2-' + CurrRow).val(C_s2)
        $('#Txts2-' + CurrRow).attr('title', C_s2)
        $('#Txts3-' + CurrRow).val(C_s3)
        $('#Txts3-' + CurrRow).attr('title', C_s3)
        $('#Txts4-' + CurrRow).val(C_s4)
        $('#Txts4-' + CurrRow).attr('title', C_s4)
        $('#Txts5-' + CurrRow).val(C_s5)
        $('#Txts5-' + CurrRow).attr('title', C_s5)
        $('#Txts6-' + CurrRow).val(C_s6)
        $('#Txts6-' + CurrRow).attr('title', C_s6)
        $('#Txts7-' + CurrRow).val(C_s7)
        $('#Txts7-' + CurrRow).attr('title', C_s7)
        $('#Txts8-' + CurrRow).val(C_s8)
        $('#Txts8-' + CurrRow).attr('title', C_s8)
        $('#Txts9-' + CurrRow).val(C_s9)
        $('#Txts9-' + CurrRow).attr('title', C_s9)
        $('#Txts10-' + CurrRow).val(C_s10)
        $('#Txts10-' + CurrRow).attr('title', C_s10)
        $('#Txts11-' + CurrRow).val(C_s11)
        $('#Txts11-' + CurrRow).attr('title', C_s11)
        $('#Txts12-' + CurrRow).val(C_s12)
        $('#Txts12-' + CurrRow).attr('title', C_s12)
        $('#Txts13-' + CurrRow).val(C_s13)
        $('#Txts13-' + CurrRow).attr('title', C_s13)
        $('#Txts14-' + CurrRow).val(C_s14)
        $('#Txts14-' + CurrRow).attr('title', C_s14)
        $('#Txts15-' + CurrRow).val(C_s15)
        $('#Txts15-' + CurrRow).attr('title', C_s15)
        $('#lbltotal2-' + CurrRow).text(CurrentQty)
        $('#lbltotal2-' + CurrRow).attr('title', CurrentQty)
    }
}
function CheckUncheck() {

    var CheckLength = $('.check:checkbox:checked').length;
    var CheckALength = $('.check').length;
    if (CheckLength == CheckALength)
        $('#cboxAll').attr('checked', true);
    else
        $('#cboxAll').attr('checked', false);


}
function BindChallanDate() {

    var Party = $('#DDlJobber').find('option:selected').val();
    var CompCode = $("#HCompcode").val();
    var dept_id = $("#Hdept_id").val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindChallanDate",
      contentType: "application/json; charset=utf-8",
      data: { Party: JSON.stringify(Party), CompCode: JSON.stringify(CompCode), dept_id: JSON.stringify(dept_id) },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#DDLChallanDate').find('option').remove();

          $.each(response.d, function () {
              $('#DDLChallanDate').append($("<option></option>").attr("value", this.DataId).text(this.DataId).attr("title", this.DataId));
          });

          var SelChallanDate = $('#DDLChallanDate').find('option:selected').val();

          $('#lblDate').text(SelChallanDate);
          $("#HDate").val(SelChallanDate);


          BindGenerateChallanNo();
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}


function BindFloor() {

    var CompCode = $("#HCompcode").val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindFloor",
      contentType: "application/json; charset=utf-8",
      data: { CompCode: JSON.stringify(CompCode) },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#ddlFloor').find('option').remove();

          $.each(response.d, function () {
              $('#ddlFloor').append($("<option></option>").attr("value", this.DataId).text(this.DataId).attr("title", this.DataId));
          });

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}