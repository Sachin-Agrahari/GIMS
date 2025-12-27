var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var URL = "ProductionOrderNew.aspx";
var ServicePort = "";
var SetWidth = "31px";

$(document).ready(function () {
    BindGSTChallanHead();
    $('#TxtOrderDate').attr('disabled', 'disabled');

    $("#BtnNext").click(function () {
        CheckPOLock();       
    });

    $("#BtnChangePartyDialog").click(function () {
        BindChangeParty();

        $("#DVChangeParty").dialog({
            width: 500,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: false,
            position: ['center', 'center'],
            title: 'Change Party '
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

        $('#DVChangeParty').dialog('open');
    });

    $('#checkdate').datepicker({
        dateFormat: 'dd-M-yy',
        changeMonth: true,
        changeYear: true,
    });

    $('#checkdate').datepicker().bind("change", function () {
        TimeCheck();
    });
    //$('#TxtOrderDate').datepicker().bind("change", function () {
    //    TimeCheck();
    //});
    function TimeCheck() {
        var CurrDate = new Date();
        var NewDateCurrDate = CurrDate.toLocaleDateString("en-au", { year: "numeric", month: "short", day: "numeric" }).replace(/\s/g, '-');
        var OrderDate = $('#TxtOrderDate').val();


        var d1 = $('#checkdate').datepicker('getDate');
        var d2 = $('#TxtOrderDate').datepicker('getDate');
        var oneDay = 24 * 60 * 60 * 1000;
        var days = 0;
        if (d1 && d2) {
            days = Math.round(Math.abs((d2.getTime() - d1.getTime()) / (oneDay)));
        }
        if (days == 0 || OrderDate == NewDateCurrDate) {
            $('#BtnSave').show();
            $('#BtnAdd').show();
            $('#BtnEdit').hide();
            $('#BtnPrint').hide();
        }
        else {
            $('#BtnSave').hide();
            $('#BtnAdd').hide();
            $('#BtnEdit').hide();
            $('#BtnPrint').hide();
        }
    }

    $("#BtnPrint").click(function () {
        Report();
    });

    $("#BtnSave").click(function () {

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        if (ValidateGrid(2) == false)
            return;

        $("#BtnSave").hide();
        CheckStylewise_Entry();
        //SaveProductionsecond(); alert($('#DDJobber').find('option:selected').attr('title'));
    });

    $('#DDJobber').change(function () {
        //alert($('#DDJobber').find('option:selected').attr('title'));

        var CompCode = $("#HlblCompCode").text();
        var party = $("#DDJobber").find("option:selected").val();
        var Date = $("#TxtOrderDate").val();
        var FormType = "Production";

        Frm_MasterPartyCheck(CompCode, party, Date, FormType, "BtnNext");

        GetGSTBillHead();
        GetChallanNo();
    });

    $("#BtnChangeParty").click(function () {

        UpdateParty();
        //var lblChallanNo = $('#LblChallanNo').text();
        //var NewParty = $('#ddlChangeParty').find('option:selected').val();

        //$.ajax(
        //{
        //    type: "GET",
        //    url: URL + "/ChangeParty",
        //    contentType: "application/json; charset=utf-8",
        //    data: { Ch_Ord_no: json.stringify(lblChallanNo), NewParty: JSON.stringify(NewParty) },
        //    dataType: "json",
        //    async: false,
        //    success: function (response) {                
        //        alert(response.d);                
        //    },
        //    failure: function (errMsg) {
        //        alert(errMsg);
        //    }
        //});


    });

    $("#BtnDelete").click(function () {
        $("#dialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            show: 'blind',
            hide: 'blind',
            width: 'auto',
            title: 'Confirmation',
            buttons: {
                "Confirm": function () {
                    DeleteChallan();
                    $(this).dialog("close");
                },
                "Cancel": function () {

                    $(this).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });
    BindProcessFor();

});

function Save() {
    if (ValidateGrid(1) == false)
        return;

    debugger;
    if ($('#DDJobber').find('option:selected').attr('title').toUpperCase().trim() == "N") {
        CheckStylewise_Entry();
    }
    else {
        var ConEDP = "";
        $("#DVProdDetail").css("visibility", "hidden");
        $("#DvProdAvg").css("visibility", "visible");
        $("#DVProdDetail").css("height", "0");
        $("#BtnNext").css("visibility", "hidden");
        $("#BtnPrint").hide();
        $("#BtnDelete").hide();
        $("#BtnChangePartyDialog").hide();
        $("#DvProdAvg").css('margin-top', "-40px");

        var idDetails = jQuery("#GridProdOrder").getDataIDs();
        for (var i = 0 ; i < idDetails.length; i++) {

            var CurrRow = i + 1;

            var ch = $('#ckb' + CurrRow).prop('checked');
            // alert(ch);
            if (ch == true) {
                var EdpNo = $('#GridProdOrder').jqGrid("getCell", idDetails[i], 'EDP_NUMBERHidden');
                ConEDP = ConEDP + "," + EdpNo;
            }
        }
        var LblKey_Number = $("#LblKey_Number").text();
        BindWidthGrid(ConEDP, LblKey_Number);

        //setTimeout(function () {
        //    BindEditableWidth();

        //}, 2000);
    }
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

function alertdialog(msg) {
    msg = msg.replace("#", "@");
    $("#LblalertMsg").html(msg);


    $("#alertBox").dialog({
        title: "Alert !",
        width: 330,

        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center']
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}

function CheckPOLock() {
     
    var StyleIds = $("#HlblStyleID").text();
    var Key_Numbers = $("#HlblKey_Number").text();
 
    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckPOLock",
            contentType: "application/json; charset=utf-8",
            data: {
                Key_Numbers: JSON.stringify(Key_Numbers), StyleIds: JSON.stringify(StyleIds)                
            },
            dataType: "json",
            async: false,
            success: function (response) {
                if (response.d != '') {
                    alertdialog(response.d);
                }
                else {
                    var dvProcessFor = GetSelectedItemfromDropDown("dvProcessFor");

                    if (dvProcessFor != "") {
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
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function UpdateParty() {
    var lblChallanNo = $('#LblChallanNo').text();
    var NewParty = $('#ddlChangeParty').find('option:selected').val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/ChangeParty",
        contentType: "application/json; charset=utf-8",
        data: { ChallanNo: JSON.stringify(lblChallanNo), PartyID: JSON.stringify(NewParty) },
        dataType: "json",
        async: false,
        success: function (response) {
            alert(response.d);
        },
        failure: function (errMsg) {
            alert(errMsg);
        }
    });
}

function DeleteChallan() {
    var lblChallanNo = $('#LblChallanNo').text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/Delete",
        contentType: "application/json; charset=utf-8",
        data: { ChallanNo: JSON.stringify(lblChallanNo) },
        dataType: "json",
        async: false,
        success: function (response) {
            alert(response.d);
        },
        failure: function (errMsg) {
            alert(errMsg);
        }
    });
}

function OnLoadCallEditMethod(Mode, DeptId, ProcessNameChange, Premises, ChallanNo, StyleID, Key_Number, Date,
    Compcode, softusername, LoginName, RecCounter, MultiRequiredfor, SelectMultiRequiredfor) {

    if (MultiRequiredfor == "1")
        $(".MRequired").show();
    else
        $(".MRequired").hide();

    $("#HSelectMultiRequiredfor").val(SelectMultiRequiredfor);

    $("#BtnChangePartyDialog").hide();

    $("#Hrecieve").val(RecCounter);
    $("#HsoftUserName").text(softusername);
    $("#HLoginName").text(LoginName);
    $("#HlblCompCode").text(Compcode);
    $("#HlblMode").text(Mode);
    $("#HlblDeptId").text(DeptId);
    $("#HlblProcessNameChange").text(ProcessNameChange);
    $("#HlblPremises").text(Premises);
    SetPermission();
    $("#HlblChallanNo").text(ChallanNo);
    $("#HlblStyleID").text(StyleID);
    $("#HlblKey_Number").text(Key_Number);
    $("#HlblDate").text(Date);
    $('#TxtOrderDate').val(Date);


    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $('#LblAddEdit').text(Mode.toUpperCase());
    $("#LblDept_Id").text(DeptId);

    BindJobber();
    GetChallanNo();


    $("#LblOrderName").text(ProcessNameChange);
    if (Mode.toUpperCase() == "EDIT" && ChallanNo != "") {
        $("#LblChallanNo").text(ChallanNo);
        $('#DDJobber').attr("disabled", "disabled");
        $('#TxtDeliveryDate').attr("disabled", "disabled");

        BindGrid("", "", "", DeptId, "", ChallanNo);

        setTimeout(function () {
            debugger;
            var idDetails = jQuery("#GridProdOrder").getDataIDs();
            var StyleID = $('#GridProdOrder').jqGrid("getCell", idDetails[0], 'StyleName');
            var Key_Number = $('#GridProdOrder').jqGrid("getCell", idDetails[0], 'KeyNo');
            var Key_Number = $('#GridProdOrder').jqGrid("getCell", idDetails[0], 'KeyNo');
            var Jobber = $('#GridProdOrder').jqGrid("getCell", idDetails[0], 'Party');
            var Ch_Ord_Dt = $('#GridProdOrder').jqGrid("getCell", idDetails[0], 'Ch_Ord_Dt');
            var remark = $('#GridProdOrder').jqGrid("getCell", idDetails[0], 'remark');

            var GST_ApproxVal = $('#GridProdOrder').jqGrid("getCell", idDetails[0], 'GST_ApproxVal');
            var GST_BillNo = $('#GridProdOrder').jqGrid("getCell", idDetails[0], 'GST_BillNo');

            if (Key_Number != '') {
                GetChallanDetail(Key_Number, StyleID);
            }

            GetDeliveryDateFun();
            $("#DDJobber").val(Jobber).attr("selected", "selected");

            $("#TxtOrderDate").val(Ch_Ord_Dt);
            $("#TxtRemarks").val(remark);

            $("#txtBillHeadValue").val(GST_BillNo);
            $("#ApproxValue").val(GST_ApproxVal);

            $('#BtnPrint').show();

            GetGSTBillHead();

        }, 2000);

    }
    else {
        $('#lblBOQtyExtra').hide();
        $('#lblBOQty').hide();
        $("#BtnPrint").hide();
        $('#TxtDeliveryDate').attr("disabled", "disabled");
        $("#BtnChangePartyDialog").hide();
        GetChallanDetail(Key_Number, StyleID);
        setTimeout(function () {
            BindGrid($("#LblBuyerID").text(), $("#LblKey_Number").text(), $("#LblStyleId").text(), DeptId, Date, ChallanNo);
        }, 500);
        GetDeliveryDateFun();
        //setTimeout(function () {
        //    ChangeSizeOFGrid($("#LblSizeType").text());
        //}, 3000);




        TImeCheck();
    }


}

function SetPermission() {
    var LoginName = $("#HLoginName").text();
    var ChallanNo = $("#LblChallanNo").text();

    var FirstCol = 0;
    var SecondCol = 0;
    $.ajax(
    {

        type: "GET",
        url: URL + "/GetPermission",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { LoginName: JSON.stringify(LoginName), ChallanNo: JSON.stringify(ChallanNo) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {

                if (this.PARTYCHANGE != "1") {
                    $("#BtnChangePartyDialog").hide();
                }
                else
                    $("#BtnChangePartyDialog").show();

                if (this.DeleteChallan != "1")
                    $("#BtnDelete").hide();
                else
                    $("#BtnDelete").show();

                if (this.AVGDIFF != "1") {
                    $("#HAvgChk").text("0");
                }
                else
                    $("#HAvgChk").text("1");

                if (this.SPECIAL != "1" && $("#HlblMode").text().trim() != "add" && $("#Hrecieve").val() != "0") {
                    $("#BtnSave").hide();
                }


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function toTitleCase(str) {
    return str.replace(/\b\w/g, function (txt) { return txt.toUpperCase(); });
}

function TImeCheck() {

    var DeptId = $("#HlblDeptId").text();
    var Compcode = $("#HlblPremises").text();

    $.ajax(
   {
       type: "GET",
       url: URL + '/DatetimeCheck',
       contentType: "application/json; charset=utf-8",
       data: { Dept: JSON.stringify(DeptId), Compcode: JSON.stringify(Compcode) },
       dataType: "json",
       success: function (response) {
           $.each(response.d, function () {
               $("#HDaysDelay").text(this.CurrDate);

           });

           DisableDelayDates();


       },
       failure: function (errMsg) {
           $('#errorMessage').text(errMsg);
       }
   });
}

function DisableDelayDates() {
    var minDay = $("#HDaysDelay").text();

    $('#TxtOrderDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: -minDay,
        maxDate: 0,
    });

    CheckHolyDays();
}

function GetGSTBillHead() {

    var party = $('#DDJobber').find('option:selected').val();
    var Ccode = $("#HlblCompCode").text();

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
function CheckHolyDays() {
    CurrDate = $("#TxtOrderDate").val();

    $.ajax(
   {
       type: "GET",
       url: URL + '/chkHoliday',
       contentType: "application/json; charset=utf-8",

       data: { CDate1: JSON.stringify(CurrDate) },
       dataType: "json",
       success: function (r) {
           if (r.d == 0) {

               var CurrentDate = $('#TxtOrderDate').datepicker('getDate');
               var PrevDayDate = new Date();

               PrevDayDate.setDate(CurrentDate.getDate() - 1);


               $('#TxtOrderDate').datepicker({
                   dateFormat: 'dd-M-yy',
               }).datepicker("setDate", PrevDayDate);


               alert("Selected Date is Holiday");
               CheckHolyDays();

           }
       },

       failure: function (errMsg) {
           $('#errorMessage').text(errMsg);
       }
   });
}

function BindJobber() {

    var DeptId = $("#HlblDeptId").text();
    $('#DDJobber').find('option').remove();
    $('#ddlChangeParty').find('option').remove();
    $('#DDJFromParty').find('option').remove();
    var CompCode = $("#HlblCompCode").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/FillJobber",
        contentType: "application/json; charset=utf-8",
        data: { Dept: JSON.stringify(DeptId), CompCode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDJobber').append($("<option title='" + this.IssueChk + "'></option>").attr("value", this.ptyName).text(this.NAME));
                $('#DDJFromParty').append($("<option></option>").attr("value", this.ptyName).text(this.NAME));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindChangeParty() {

    var DeptId = $("#HlblDeptId").text();
    // $('#DDJobber').find('option').remove();
    $('#ddlChangeParty').find('option').remove();
    // $('#DDJFromParty').find('option').remove();

    var ChallanNo = $("#LblChallanNo").text();
    var CheckpartyType = (ChallanNo.indexOf('-E-') > -1 ? "External" : "Internal");
    var CompCode = $("#HlblCompCode").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/FillJobber",
        contentType: "application/json; charset=utf-8",
        data: { Dept: JSON.stringify(DeptId), CompCode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                if (this.PartyType.toUpperCase() == CheckpartyType.toUpperCase()) {
                    $('#ddlChangeParty').append($("<option title='" + this.IssueChk + "'></option>").attr("value", this.ptyName).text(this.NAME));
                }


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function GetBuyerDetail(Buyer, Keyno, StyleID, DeptId) {
    Keyno = "'" + Keyno + "'";
    $.ajax(
    {
        type: "GET",
        url: URL + "/GetdBuyer",
        contentType: "application/json; charset=utf-8",
        data: { BuyerID: Buyer, Key_Number: Keyno, StyleID: StyleID, dept: DeptId },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#LblBuyer').text(this.ByNAME);

                $('#TxtDeliveryDate').datepicker({
                    dateFormat: 'dd-M-yy',
                    changeMonth: true,
                    changeYear: true,
                }).datepicker("setDate", this.DelDate);
                $('#LblStyle').text(this.StyleName);
                $('#LblBoQty').text(this.BOQuantity);
                $('#LblBoQtyWithExtra').text(this.OrderQty);
                $('#LblTotalQty').text(this.BalQty);
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGrid(Buyer, Keyno, StyleID, DeptId, Date, ChallanNo) {

    var Premises = $("#HlblPremises").text();
    ChallanNo = "'" + ChallanNo + "'";

    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");

    $('#GridProdOrder').jqGrid('GridUnload')
    $("#GridProdOrder").jqGrid({
        url: URL + '/GetProdOrder',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { BuyerID: Buyer, Key_Number: Keyno, StyleID: StyleID, DEP_ID: DeptId, Ch_date: Date, ChallanNo: ChallanNo, PREMISES: Premises },
        colNames: ['<input type="checkbox" id="cboxAll" ' + Textcss + ' onclick="checkBox(event,this)" style="padding-right:20px" />', 'Style', 'Print </br>Colour', 'Key Number', 'EDP Number Desc', 'PO Number', 'BO Order Qty', 'PO Qty', 'Ex Factory Date', '<input type="text" id="TxtHS1" value="S1" disabled="disabled"  class="GridHeaderTextBox"/> <br/><label id="lbls1" class="GridHeaderQtyTextBox">0</label>', '<input type="text" id="TxtHS2" value="S2" disabled="disabled"  class="GridHeaderTextBox"/><br/>  <label id="lbls2" class="GridHeaderQtyTextBox">0</label>', '<input type="text" id="TxtHS3" value="S3" disabled="disabled"  class="GridHeaderTextBox"/> <br/>  <label id="lbls3" class="GridHeaderQtyTextBox">0</label>', '<input type="text" id="TxtHS4" value="S4" disabled="disabled"  class="GridHeaderTextBox"/> <br/>  <label id="lbls4" class="GridHeaderQtyTextBox">0</label>', '<input type="text" id="TxtHS5" value="S5" disabled="disabled"  class="GridHeaderTextBox"/> <br/>  <label id="lbls5" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS6" value="S6" disabled="disabled"  class="GridHeaderTextBox"/><br/><label id="lbls6" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS7" value="S7" disabled="disabled"  class="GridHeaderTextBox"/><br/><label id="lbls7" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS8" value="S8" disabled="disabled"  class="GridHeaderTextBox"/><br/><label id="lbls8" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS9" value="S9" disabled="disabled"  class="GridHeaderTextBox"/><br/><label id="lbls9" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS10" value="S10" disabled="disabled"  class="GridHeaderTextBox"/><br/><label id="lbls10" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS11" value="S11" disabled="disabled"  class="GridHeaderTextBox"/><br/><label id="lbls11" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS12" value="S12" disabled="disabled"  class="GridHeaderTextBox"/> <br/><label id="lbls12" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS13" value="S13" disabled="disabled"  class="GridHeaderTextBox"/><br/><label id="lbls13" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS14" value="S14" disabled="disabled"  class="GridHeaderTextBox"/> <br/><label id="lbls14" class="GridHeaderQtyTextBox">0</label>',
            '<input type="text" id="TxtHS15" value="S15" disabled="disabled"  class="GridHeaderTextBox"/> <br/>  <label id="lbls15" class="GridHeaderQtyTextBox">0</label>',
            'BalQty  <br/> <label id="lbltl" class="lbltotalQty">0</label>',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: '3%', align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: '10%', editable: false, },
                    { name: 'PrintColour', index: 'PrintColour', align: 'left', width: '12%', editable: false, },
                    { name: 'KeyNo', index: 'KeyNo', align: 'left', width: '8%', editable: false, },
                    { name: 'EDP_NUMBER', index: 'EDP_NUMBER', align: 'left', width: '11%', formatter: myformatter, editable: false, },
                    { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: '8%', editable: false, },
                    { name: 'OrderQty', index: 'OrderQty', align: 'right', width: '6%', editable: false, },
                    { name: 'RecQty', index: 'RecQty', align: 'right', width: '6%', editable: false, },
                    { name: 'New_Ex_Factory', index: 'New_Ex_Factory', align: 'left', width: '11%', editable: false, },
                    { name: 's1', index: 's1', align: 'center', width: '6%', formatter: TextBoxS1, editable: false, },
                    { name: 's2', index: 's2', align: 'center', width: '6%', formatter: TextBoxS2, editable: false, },
                    { name: 's3', index: 's3', align: 'center', width: '6%', formatter: TextBoxS3, editable: false, },
                    { name: 's4', index: 's4', align: 'center', width: '6%', formatter: TextBoxS4, editable: false, },
                    { name: 's5', index: 's5', align: 'center', width: '6%', formatter: TextBoxS5, editable: false, },
                    { name: 's6', index: 's6', align: 'center', width: '6%', formatter: TextBoxS6, editable: false, },
                    { name: 's7', index: 's7', align: 'center', width: '6%', formatter: TextBoxS7, editable: false, },
                    { name: 's8', index: 's8', align: 'center', width: '6%', formatter: TextBoxS8, editable: false, },
                    { name: 's9', index: 's9', align: 'center', width: '6%', formatter: TextBoxS9, editable: false, },
                    { name: 's10', index: 's10', align: 'center', width: '6%', formatter: TextBoxS10, editable: false, },
                    { name: 's11', index: 's11', align: 'center', width: '6%', formatter: TextBoxS11, editable: false, },
                    { name: 's12', index: 's12', align: 'center', width: '6%', formatter: TextBoxS12, editable: false, },
                    { name: 's13', index: 's13', align: 'center', width: '6%', formatter: TextBoxS13, editable: false, },
                    { name: 's14', index: 's14', align: 'center', width: '6%', formatter: TextBoxS14, editable: false, },
                    { name: 's15', index: 's15', align: 'center', width: '6%', formatter: TextBoxS15, editable: false, },
                    { name: 'BalQty', index: 'BalQty', align: 'center', width: '8%', formatter: lbladd, editable: false, },
                    { name: 'EDP_NUMBERHidden', jsonmap: "EDP_NUMBER", index: 'EDP_NUMBERHidden', width: 40, align: 'right', editable: false, hidden: true, editable: false, },
                    { name: 'BuyerId', index: 'BuyerId', align: 'center', hidden: true, editable: false, },
                    { name: 'StyleName', index: 'StyleName', align: 'center', hidden: true, editable: false, },
                    { name: 'PrintID', index: 'PrintID', align: 'center', hidden: true, editable: false, },
                    { name: 'ColorID', index: 'ColorID', align: 'center', hidden: true, editable: false, },
                    { name: 'Party', index: 'Party', align: 'center', hidden: true, editable: false, },
                    { name: 'Ch_Ord_Dt', index: 'Ch_Ord_Dt', align: 'center', hidden: true, editable: false, },
                    { name: 'remark', index: 'remark', align: 'center', hidden: true, editable: false, },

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
                    { name: 'TotalQty', index: 'TotalQty', align: 'center', hidden: true, editable: false, },
                    { name: 'C_RecQty', index: 'C_RecQty', align: 'center', hidden: true, editable: false, },

                    { name: 'GST_ApproxVal', index: 'GST_ApproxVal', align: 'center', hidden: true, editable: false, },
                    { name: 'GST_BillNo', index: 'GST_BillNo', align: 'center', hidden: true, editable: false, },

                    { name: 'Allow_S1', index: 'Allow_S1', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S2', index: 'Allow_S2', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S3', index: 'Allow_S3', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S4', index: 'Allow_S4', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S5', index: 'Allow_S5', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S6', index: 'Allow_S6', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S7', index: 'Allow_S7', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S8', index: 'Allow_S8', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S9', index: 'Allow_S9', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S10', index: 'Allow_S10', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S11', index: 'Allow_S11', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S12', index: 'Allow_S12', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S13', index: 'Allow_S13', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S14', index: 'Allow_S14', align: 'center', hidden: true, editable: false },
                    { name: 'Allow_S15', index: 'Allow_S15', align: 'center', hidden: true, editable: false }
        ],
        pager: '#pagingGrid',
        viewrecords: true,
        height: 250,
        // width: pageWidth,
        width: 1200,
        rowNum: 1200,
        cmTemplate: { sortable: false },
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        loadComplete: function () {
            if ($('#GridProdOrder').getGridParam('records') === 0) {
                $('#GridProdOrder tbody').html("<div style='padding:6px;background:white; text-align:center;font-size: 14px;color:red;'>No records found </div>");
            }
            ChangeSizeOFGrid($("#LblSizeType").text());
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
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");

    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<input type="checkbox" id="ckb' + options.rowId + '" ' + Textcss + ' onclick="checkBoxrow(' + options.rowId + ',this)" class="check" name="checkboxIsCC" >';
}
function checkBox(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var idDetails = jQuery("#GridProdOrder").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        if (!$('#ckb' + CurrRow).prop('disabled')) {
            if (ctrl.checked == true) {
                $('#ckb' + CurrRow).prop('checked', true);
            }
            else {

              

                if (FunTotalRowRecQty(CurrRow) == 0)
                    $('#ckb' + CurrRow).prop('checked', false);
            }
        }
        if (ctrl.checked == true)
            AssignLabelDataToTextBox(1);
        else
            AssignLabelDataToTextBox(0);
    }
}

function FunTotalRowRecQty(CurrRow) {
    var txtId1 = (($('#hdRecCut1-' + CurrRow).val() == "" || $('#hdRecCut1-' + CurrRow).val() == "NaN" || $('#hdRecCut1-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut1-' + CurrRow).val());
    var txtId2 = (($('#hdRecCut2-' + CurrRow).val() == "" || $('#hdRecCut2-' + CurrRow).val() == "NaN" || $('#hdRecCut2-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut2-' + CurrRow).val());
    var txtId3 = (($('#hdRecCut3-' + CurrRow).val() == "" || $('#hdRecCut3-' + CurrRow).val() == "NaN" || $('#hdRecCut3-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut3-' + CurrRow).val());
    var txtId4 = (($('#hdRecCut4-' + CurrRow).val() == "" || $('#hdRecCut4-' + CurrRow).val() == "NaN" || $('#hdRecCut4-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut4-' + CurrRow).val());
    var txtId5 = (($('#hdRecCut5-' + CurrRow).val() == "" || $('#hdRecCut5-' + CurrRow).val() == "NaN" || $('#hdRecCut5-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut5-' + CurrRow).val());
    var txtId6 = (($('#hdRecCut6-' + CurrRow).val() == "" || $('#hdRecCut6-' + CurrRow).val() == "NaN" || $('#hdRecCut6-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut6-' + CurrRow).val());
    var txtId7 = (($('#hdRecCut7-' + CurrRow).val() == "" || $('#hdRecCut7-' + CurrRow).val() == "NaN" || $('#hdRecCut7-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut7-' + CurrRow).val());
    var txtId8 = (($('#hdRecCut8-' + CurrRow).val() == "" || $('#hdRecCut8-' + CurrRow).val() == "NaN" || $('#hdRecCut8-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut8-' + CurrRow).val());
    var txtId9 = (($('#hdRecCut9-' + CurrRow).val() == "" || $('#hdRecCut9-' + CurrRow).val() == "NaN" || $('#hdRecCut9-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut9-' + CurrRow).val());
    var txtId10 = (($('#hdRecCut10-' + CurrRow).val() == "" || $('#hdRecCut10-' + CurrRow).val() == "NaN" || $('#hdRecCut10-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut10-' + CurrRow).val());
    var txtId11 = (($('#hdRecCut11-' + CurrRow).val() == "" || $('#hdRecCut11-' + CurrRow).val() == "NaN" || $('#hdRecCut11-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut11-' + CurrRow).val());
    var txtId12 = (($('#hdRecCut12-' + CurrRow).val() == "" || $('#hdRecCut12-' + CurrRow).val() == "NaN" || $('#hdRecCut12-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut12-' + CurrRow).val());
    var txtId13 = (($('#hdRecCut13-' + CurrRow).val() == "" || $('#hdRecCut13-' + CurrRow).val() == "NaN" || $('#hdRecCut13-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut13-' + CurrRow).val());
    var txtId14 = (($('#hdRecCut14-' + CurrRow).val() == "" || $('#hdRecCut14-' + CurrRow).val() == "NaN" || $('#hdRecCut14-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut14-' + CurrRow).val());
    var txtId15 = (($('#hdRecCut15-' + CurrRow).val() == "" || $('#hdRecCut15-' + CurrRow).val() == "NaN" || $('#hdRecCut15-' + CurrRow).val() == "null") ? "0" : $('#hdRecCut15-' + CurrRow).val());


    var TotalRowRecQty = parseFloat(txtId1) + parseFloat(txtId2) + parseFloat(txtId3) + parseFloat(txtId4) + parseFloat(txtId5) + parseFloat(txtId6)
        + parseFloat(txtId7) + parseFloat(txtId8) + parseFloat(txtId9) + parseFloat(txtId10) + parseFloat(txtId11) + parseFloat(txtId12) + parseFloat(txtId13)
        + parseFloat(txtId14) + parseFloat(txtId15);

    return TotalRowRecQty;
}

function myformatter(cellvalue, options, rowObject) {
    return '<lable id="lbledp' + options.rowId + '">' + cellvalue + '</lable></Br><lable id="lbldescs' + options.rowId + '"> ' + rowObject.ItemDesc + '</lable> '
}

var Celno = 1;
function TextBoxS1(cellvalue, options, rowObject) {
    Celno = 1;
    //var Textcss = ($("#Hrecieve").val() != "0" ? "readonly = readonly" : "");
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");

    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS1-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut1-' + options.rowId + '" type="hidden" value="' + rowObject.RecS1 + '" />'
        + ' <input type="text" tabindex="0" id="Txts1-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,1)"  onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);"  style="width:' + SetWidth + '" />';

}

function TextBoxS2(cellvalue, options, rowObject) {
    Celno = 2;

    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS2-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut2-' + options.rowId + '" type="hidden" value="' + rowObject.RecS2 + '" />'
        + ' <input type="text" tabindex="1" id="Txts2-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,2)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);"  style="width:' + SetWidth + '" />';
}
function TextBoxS3(cellvalue, options, rowObject) {
    Celno = 3;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS3-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut3-' + options.rowId + '" type="hidden" value="' + rowObject.RecS3 + '" />'
        + ' <input type="text" tabindex="2" id="Txts3-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,3)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS4(cellvalue, options, rowObject) {
    Celno = 4;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS4-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut4-' + options.rowId + '" type="hidden" value="' + rowObject.RecS4 + '" />'
        + ' <input type="text" tabindex="3" id="Txts4-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,4)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS5(cellvalue, options, rowObject) {
    Celno = 5;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS5-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut5-' + options.rowId + '" type="hidden" value="' + rowObject.RecS5 + '" />'
        + ' <input type="text" tabindex="4" id="Txts5-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,5)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS6(cellvalue, options, rowObject) {
    Celno = 6;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return ' <lable id="lblQtyS6-' + options.rowId + '">' + cellvalue + '</lable></Br> </Br>'
        + '<input id="hdRecCut6-' + options.rowId + '" type="hidden" value="' + rowObject.RecS6 + '" />'
        + ' <input type="text" tabindex="5" id="Txts6-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,6)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS7(cellvalue, options, rowObject) {
    Celno = 7;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS7-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut7-' + options.rowId + '" type="hidden" value="' + rowObject.RecS7 + '" />'
        + ' <input type="text" tabindex="6"  id="Txts7-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,7)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS8(cellvalue, options, rowObject) {
    Celno = 8;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS8-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut8-' + options.rowId + '" type="hidden" value="' + rowObject.RecS8 + '" />'
        + ' <input type="text" tabindex="7" id="Txts8-' + options.rowId + '"  ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,8)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS9(cellvalue, options, rowObject) {
    Celno = 9;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS9-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut9-' + options.rowId + '" type="hidden" value="' + rowObject.RecS9 + '" />'
        + ' <input type="text" tabindex="8" id="Txts9-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,9)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);"  style="width:' + SetWidth + '" />';
}
function TextBoxS10(cellvalue, options, rowObject) {
    Celno = 10;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS10-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut10-' + options.rowId + '" type="hidden" value="' + rowObject.RecS10 + '" />'
        + ' <input type="text" tabindex="9" id="Txts10-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,10)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS11(cellvalue, options, rowObject) {
    Celno = 11;

    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS11-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut11-' + options.rowId + '" type="hidden" value="' + rowObject.RecS11 + '" />'
        + ' <input type="text"  tabindex="10" id="Txts11-' + options.rowId + '" class="txtgrid"  ' + Textcss + ' maxlength="4" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,11)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS12(cellvalue, options, rowObject) {
    Celno = 12;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS12-' + options.rowId + '">' + cellvalue + '</lable></Br> </Br>'
        + '<input id="hdRecCut12-' + options.rowId + '" type="hidden" value="' + rowObject.RecS12 + '" />'
        + ' <input type="text" tabindex="11" id="Txts12-' + options.rowId + '" ' + Textcss + 'maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,12)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);"  style="width:' + SetWidth + '" />';
}
function TextBoxS13(cellvalue, options, rowObject) {
    Celno = 13;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS13-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut13-' + options.rowId + '" type="hidden" value="' + rowObject.RecS13 + '" />'
        + ' <input type="text" tabindex="12" id="Txts13-' + options.rowId + '" ' + Textcss + ' maxlength="4"  class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,13)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);" style="width:' + SetWidth + '" />';
}
function TextBoxS14(cellvalue, options, rowObject) {
    Celno = 14;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS14-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut14-' + options.rowId + '" type="hidden" value="' + rowObject.RecS14 + '" />'
        + ' <input type="text" tabindex="13" id="Txts14-' + options.rowId + '" ' + Textcss + 'maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,14)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);"  style="width:' + SetWidth + '" />';
}
function TextBoxS15(cellvalue, options, rowObject) {
    Celno = 15;
    var Textcss = ($("#Hrecieve").val() != "0" ? "disabled = true" : "");
    if (rowObject.Shipped_Quantity != "0")
        Textcss = "disabled = true";

    return '<lable id="lblQtyS15-' + options.rowId + '">' + cellvalue + '</lable> </Br> </Br>'
        + '<input id="hdRecCut15-' + options.rowId + '" type="hidden" value="' + rowObject.RecS15 + '" />'
        + ' <input type="texts15" tabindex="14" id="Txts15-' + options.rowId + '" ' + Textcss + ' maxlength="4" class="txtgrid" onblur="ValidDataCelQty(' + options.rowId + ',' + cellvalue + ', this,15)" onkeypress="return RestrictAndFocus(' + options.rowId + ',' + Celno + ',this, event, integerOnly);"  style="width:' + SetWidth + '" />';
}
function AddCheckBox(cellvalue, options, rowObject) {
    return '<input type=Checkbox> </input>';
}
function lbladd(cellvalue, options, rowObject) {

    return '<label id="LblOldTotal' + options.rowId + '"  style="text-align:center;padding-right:0px;color:red">  </label> ' + ' </Br> </Br>' + '<label id="callbl' + options.rowId + '"  style="text-align:center;padding-right: 6px;color:red"></label>';

}

var TotalNewQty = 0;
function ValidDataCelQty(RowId, OldValue, CurrTextBox, Cell) {


    var idDetails = jQuery("#GridProdOrder").getDataIDs();
    var diff = 0, ExtraAllow;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var BalQty = parseFloat($('#lblQtyS' + Cell + '-' + CurrRow).text() == "" ? "0" : $('#lblQtyS' + Cell + '-' + CurrRow).text());
        var EnteredQty = parseFloat($('#Txts' + Cell + '-' + CurrRow).val() == "" ? "0" : $('#Txts' + Cell + '-' + CurrRow).val());

        diff += (BalQty < EnteredQty ? (EnteredQty - BalQty) : 0);

        ExtraAllow = parseFloat($('#GridProdOrder').jqGrid('getCell', CurrRow, 'Allow_S' + Cell));
    }

    if (diff > ExtraAllow && ExtraAllow > 0) {
        CurrTextBox.value = '0';
        alert('Extra qty exceeding prescribe limit qty ' + ExtraAllow);
        return;
    }

    if (OldValue < CurrTextBox.value && ExtraAllow == 0) {
        CurrTextBox.value = '0';
        alert('Current Qty  cant not be more than Bal Qty.');
        return;
    }


    var cutrec = parseFloat($("#hdRecCut" + Cell + "-" + RowId).val() == "" ? "0" : $("#hdRecCut" + Cell + "-" + RowId).val());

    if (cutrec > CurrTextBox.value) {
        CurrTextBox.value = OldValue;
        alert('Current Qty cant not be less than Cut Rec. Qty.')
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
        var CtrlTot = '#callbl' + RowId;

        $(CtrlTot).text(parseFloat(TotalRowCurrQty));
    }
}

function RestrictAndFocus(RowNo, CellNO, myfield, e, restrictionType, checkdot) {
    if (e.keyCode == 9) {
        var nesceO = parseInt(CellNO) + 1;
        // ALERT(CellNO);
        //Alert(nesceO)
        // $('#Txts2-1').focus();

        $('#Txts' + parseInt(nesceO) + '-' + parseInt(RowNo)).focus();
    }


    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    if (code == 27) { this.blur(); return false; }
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) || code != 40) {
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

function restrictInput(myfield, e, restrictionType, checkdot) {


    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    if (code == 27) { this.blur(); return false; }
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) || code != 40) {
        if (character.match(restrictionType)) {
            if (checkdot == "checkdot") {
                return !isNaN(myfield.value.toString() + character);
            }
            else {
                return true;
            }
        }
        else {
            return false;

        }
    }


}
function WidthValueValidation() {

    $(".maxmin").each(function () {

        var thisJ = $(this);
        var max = thisJ.attr("max") * 1;
        var min = thisJ.attr("min") * 1;
        var intOnly = String(thisJ.attr("intOnly")).toLowerCase() == "true";

        var test = function (str) {
            return str == "" || /* (!intOnly && str == ".") || */
                ($.isNumeric(str) && str * 1 <= max && str * 1 >= min &&
                (!intOnly || str.indexOf(".") == -1) && str.match(/^0\d/) == null);
            // commented out code would allow entries like ".7"
        };

        thisJ.keydown(function () {
            var str = thisJ.val();
            if (test(str)) thisJ.data("dwnval", str);
        });

        thisJ.keyup(function () {
            var str = thisJ.val();
            if (!test(str)) thisJ.val(thisJ.data("dwnval"));
        })
    });
}
function checkNumeric(control) {
    if (isNaN(control.value)) {
        alert('Please Enter  Numeric Value.');
        control.value = "0";
        control.focus();
    }
}

function CalculateRowwiseData() {


    var idDetails = jQuery("#GridProdOrder").getDataIDs();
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
function ChangeSizeOFGrid(SizeType) {

    var idDetails = jQuery("#GridProdOrder").getDataIDs();
    var MaxSize = 0;
    var ConEDP = "";
    for (var i = 0 ; i < idDetails.length; i++) {
        var EdpNo = $('#GridProdOrder').jqGrid("getCell", idDetails[i], 'EDP_NUMBERHidden');
        ConEDP = ConEDP + "," + EdpNo;
        UpdateSizeWiseQtyonEdit(i);
    }
    ConEDP = "'" + ConEDP + "'";

    $.ajax(
    {
        type: "GET",
        url: URL + "/changeHeaderText",
        contentType: "application/json; charset=utf-8",
        data: { EdpNos: ConEDP },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                $("#TxtHS1").val(this.S1);
                $("#TxtHS2").val(this.S2);
                $("#TxtHS3").val(this.S3);
                $("#TxtHS4").val(this.S4);
                $("#TxtHS5").val(this.S5);
                $("#TxtHS6").val(this.S6);
                $("#TxtHS7").val(this.S7);
                $("#TxtHS8").val(this.S8);
                $("#TxtHS9").val(this.S9);
                $("#TxtHS10").val(this.S10);
                $("#TxtHS11").val(this.S11);
                $("#TxtHS12").val(this.S12);
                $("#TxtHS13").val(this.S13);
                $("#TxtHS14").val(this.S14);
                $("#TxtHS15").val(this.S15);

                $("#lblnames1").text(this.S1);
                $("#lblnames2").text(this.S2);
                $("#lblnames3").text(this.S3);
                $("#lblnames4").text(this.S4);
                $("#lblnames5").text(this.S5);
                $("#lblnames6").text(this.S6);
                $("#lblnames7").text(this.S7);
                $("#lblnames8").text(this.S8);
                $("#lblnames9").text(this.S9);
                $("#lblnames10").text(this.S10);
                $("#lblnames11").text(this.S11);
                $("#lblnames12").text(this.S12);
                $("#lblnames13").text(this.S13);
                $("#lblnames14").text(this.S14);
                $("#lblnames15").text(this.S15);
                MaxSize = this.MaxCol;
            });

            var clcount = $("#GridProdOrder").jqGrid('getGridParam', 'colNames');

            for (var j = 1 ; j <= idDetails.length; j++) {

                for (i = MaxSize; i <= clcount.length; i++) {
                    $('#lbls' + i).hide();
                    $('#Txts' + i + '-' + j).hide();
                    $('#lblQtyS' + i + '-' + j).hide();
                }

            }


            //for (i = MaxSize; i <= clcount.length; i++) {

            //    // $('#TxtHQty' + i).hide();

            //    $('#lbls' + i).hide();

            //    $('#Txts' + i + '-1').hide();
            //    $('#Txts' + i + '-2').hide();
            //    $('#Txts' + i + '-3').hide();
            //    $('#Txts' + i + '-4').hide();
            //    $('#Txts' + i + '-5').hide();
            //    $('#Txts' + i + '-6').hide();
            //    $('#Txts' + i + '-7').hide();
            //    $('#Txts' + i + '-8').hide();
            //    $('#Txts' + i + '-9').hide();
            //    $('#Txts' + i + '-10').hide();
            //    $('#Txts' + i + '-11').hide();
            //    $('#Txts' + i + '-12').hide();
            //    $('#Txts' + i + '-13').hide();
            //    $('#Txts' + i + '-14').hide();
            //    $('#Txts' + i + '-15').hide();


            //    $('#lblQtyS' + i + '-1').hide();
            //    $('#lblQtyS' + i + '-2').hide();
            //    $('#lblQtyS' + i + '-3').hide();
            //    $('#lblQtyS' + i + '-4').hide();
            //    $('#lblQtyS' + i + '-5').hide();
            //    $('#lblQtyS' + i + '-6').hide();
            //    $('#lblQtyS' + i + '-7').hide();
            //    $('#lblQtyS' + i + '-8').hide();
            //    $('#lblQtyS' + i + '-9').hide();
            //    $('#lblQtyS' + i + '-10').hide();
            //    $('#lblQtyS' + i + '-11').hide();
            //    $('#lblQtyS' + i + '-12').hide();
            //    $('#lblQtyS' + i + '-13').hide();
            //    $('#lblQtyS' + i + '-14').hide();
            //    $('#lblQtyS' + i + '-15').hide();

            //}
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetChallanNo() {

    var Compcode = $("#HlblCompCode").text();
    var DeptId = $("#HlblDeptId").text();
    var Key_Number = $("#HlblKey_Number").text();
    var Date = $("#HlblDate").text();
    var jobber = $("#DDJobber").find("option:selected").val();


    Key_Number = "'" + Key_Number + "'";
    Date = "'" + Date + "'";
    Compcode = "'" + Compcode + "'";
    DeptId = "'" + DeptId + "'";

    $.ajax(
    {
        type: "GET",
        url: URL + "/GenerateChallanNo",
        contentType: "application/json; charset=utf-8",
        data: { date: Date, keyNo: Key_Number, processType: DeptId, CmpCode: Compcode, Party: jobber },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $("#LblChallanNo").text(this.NewChallanNo);
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function AssignLabelDataToTextBox(type) {

    var idDetails = jQuery("#GridProdOrder").getDataIDs();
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



        if (type == 1) {

            if (!$('#ckb' + CurrRow).prop('disabled')) {

                var txts1 = $('#lblQtyS1-' + CurrRow).text();
                var txts2 = $('#lblQtyS2-' + CurrRow).text();
                var txts3 = $('#lblQtyS3-' + CurrRow).text();
                var txts4 = $('#lblQtyS4-' + CurrRow).text();
                var txts5 = $('#lblQtyS5-' + CurrRow).text();
                var txts6 = $('#lblQtyS6-' + CurrRow).text();
                var txts7 = $('#lblQtyS7-' + CurrRow).text();
                var txts8 = $('#lblQtyS8-' + CurrRow).text();
                var txts9 = $('#lblQtyS9-' + CurrRow).text();
                var txts10 = $('#lblQtyS10-' + CurrRow).text();
                var txts11 = $('#lblQtyS11-' + CurrRow).text();
                var txts12 = $('#lblQtyS12-' + CurrRow).text();
                var txts13 = $('#lblQtyS13-' + CurrRow).text();
                var txts14 = $('#lblQtyS14-' + CurrRow).text();
                var txts15 = $('#lblQtyS15-' + CurrRow).text();

                $('#Txts1-' + CurrRow).val(txts1);
                $('#Txts2-' + CurrRow).val(txts2);
                $('#Txts3-' + CurrRow).val(txts3);
                $('#Txts4-' + CurrRow).val(txts4);
                $('#Txts5-' + CurrRow).val(txts5);
                $('#Txts6-' + CurrRow).val(txts6);
                $('#Txts7-' + CurrRow).val(txts7);
                $('#Txts8-' + CurrRow).val(txts8);
                $('#Txts9-' + CurrRow).val(txts9);
                $('#Txts10-' + CurrRow).val(txts10);
                $('#Txts11-' + CurrRow).val(txts11);
                $('#Txts12-' + CurrRow).val(txts12);
                $('#Txts13-' + CurrRow).val(txts13);
                $('#Txts14-' + CurrRow).val(txts14);
                $('#Txts15-' + CurrRow).val(txts15);

            }

            //$("#lbls1").text(totalcalrow1);
            //$("#lbls2").text(totalcalrow2);
            //$("#lbls3").text(totalcalrow3);
            //$("#lbls4").text(totalcalrow4);
            //$("#lbls5").text(totalcalrow5);
            //$("#lbls6").text(totalcalrow6);
            //$("#lbls7").text(totalcalrow7);
            //$("#lbls8").text(totalcalrow8);
            //$("#lbls9").text(totalcalrow9);
            //$("#lbls10").text(totalcalrow10);
            //$("#lbls11").text(totalcalrow11);
            //$("#lbls12").text(totalcalrow12);
            //$("#lbls13").text(totalcalrow13);
            //$("#lbls14").text(totalcalrow14);
            //$("#lbls15").text(totalcalrow15);


            //var txtchk1 = ($('#Txts1-' + CurrRow).val() == "" ? "0" : $('#Txts1-' + CurrRow).val());
            //var txtchk2 = ($('#Txts2-' + CurrRow).val() == "" ? "0" : $('#Txts2-' + CurrRow).val());
            //var txtchk3 = ($('#Txts3-' + CurrRow).val() == "" ? "0" : $('#Txts3-' + CurrRow).val());
            //var txtchk4 = ($('#Txts4-' + CurrRow).val() == "" ? "0" : $('#Txts4-' + CurrRow).val());
            //var txtchk5 = ($('#Txts5-' + CurrRow).val() == "" ? "0" : $('#Txts5-' + CurrRow).val());
            //var txtchk6 = ($('#Txts6-' + CurrRow).val() == "" ? "0" : $('#Txts6-' + CurrRow).val());
            //var txtchk7 = ($('#Txts7-' + CurrRow).val() == "" ? "0" : $('#Txts7-' + CurrRow).val());
            //var txtchk8 = ($('#Txts8-' + CurrRow).val() == "" ? "0" : $('#Txts8-' + CurrRow).val());
            //var txtchk9 = ($('#Txts9-' + CurrRow).val() == "" ? "0" : $('#Txts9-' + CurrRow).val());
            //var txtchk10 = ($('#Txts10-' + CurrRow).val() == "" ? "0" : $('#Txts10-' + CurrRow).val());
            //var txtchk11 = ($('#Txts11-' + CurrRow).val() == "" ? "0" : $('#Txts11-' + CurrRow).val());
            //var txtchk12 = ($('#Txts12-' + CurrRow).val() == "" ? "0" : $('#Txts12-' + CurrRow).val());
            //var txtchk13 = ($('#Txts13-' + CurrRow).val() == "" ? "0" : $('#Txts13-' + CurrRow).val());
            //var txtchk14 = ($('#Txts14-' + CurrRow).val() == "" ? "0" : $('#Txts14-' + CurrRow).val());
            //var txtchk15 = ($('#Txts15-' + CurrRow).val() == "" ? "0" : $('#Txts15-' + CurrRow).val());

            //var TotalRowCurrQty = parseFloat(txtchk1) + parseFloat(txtchk2) + parseFloat(txtchk3) + parseFloat(txtchk4) + parseFloat(txtchk5)
            //    + parseFloat(txtchk6) + parseFloat(txtchk7) + parseFloat(txtchk8) + parseFloat(txtchk9) + parseFloat(txtchk10)
            //    + parseFloat(txtchk11) + parseFloat(txtchk12) + parseFloat(txtchk13) + parseFloat(txtchk14) + parseFloat(txtchk15);

            //if (TotalRowCurrQty != "") {
            //    var CtrlTot = '#callbl' + CurrRow;
            //    $(CtrlTot).text(parseFloat(TotalRowCurrQty));
            //}

            //var lbl1 = $("#lbls1").text();
            //var lbl2 = $("#lbls2").text();
            //var lbl3 = $("#lbls3").text();
            //var lbl4 = $("#lbls4").text();
            //var lbl5 = $("#lbls5").text();
            //var lbl6 = $("#lbls6").text();
            //var lbl7 = $("#lbls7").text();
            //var lbl8 = $("#lbls8").text();
            //var lbl9 = $("#lbls9").text();
            //var lbl10 = $("#lbls10").text();
            //var lbl11 = $("#lbls11").text();
            //var lbl12 = $("#lbls12").text();
            //var lbl13 = $("#lbls13").text();
            //var lbl14 = $("#lbls14").text();
            //var lbl15 = $("#lbls15").text();

            //var TotalRowCurrQty = parseFloat(lbl1) + parseFloat(lbl2) + parseFloat(lbl3) + parseFloat(lbl4) + parseFloat(lbl5)
            //    + parseFloat(lbl6) + parseFloat(lbl7) + parseFloat(lbl8) + parseFloat(lbl9) + parseFloat(lbl10)
            //    + parseFloat(lbl11) + parseFloat(lbl12) + parseFloat(lbl13) + parseFloat(lbl14) + parseFloat(lbl15);

            //$("#lbltl").text(TotalRowCurrQty);

        }
        else if (type == 0) {

            if (!$('#ckb' + CurrRow).prop('disabled')) {


                if (FunTotalRowRecQty(CurrRow) == 0) {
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
                    $('#callbl' + CurrRow).text(0);
                }
            }

            //$("#lbls1").text(0);
            //$("#lbls2").text(0);
            //$("#lbls3").text(0);
            //$("#lbls4").text(0);
            //$("#lbls5").text(0);
            //$("#lbls6").text(0);
            //$("#lbls7").text(0);
            //$("#lbls8").text(0);
            //$("#lbls9").text(0);
            //$("#lbls10").text(0);
            //$("#lbls11").text(0);
            //$("#lbls12").text(0);
            //$("#lbls13").text(0);
            //$("#lbls14").text(0);
            //$("#lbls15").text(0);
            //$("#lbltl").text(0);
        }


        var txtId1 = $('#Txts1-' + CurrRow).val();
        var txtId2 = $('#Txts2-' + CurrRow).val();
        var txtId3 = $('#Txts3-' + CurrRow).val();
        var txtId4 = $('#Txts4-' + CurrRow).val();
        var txtId5 = $('#Txts5-' + CurrRow).val();
        var txtId6 = $('#Txts6-' + CurrRow).val();
        var txtId7 = $('#Txts7-' + CurrRow).val();
        var txtId8 = $('#Txts8-' + CurrRow).val();
        var txtId9 = $('#Txts9-' + CurrRow).val();
        var txtId10 = $('#Txts10-' + CurrRow).val();
        var txtId11 = $('#Txts11-' + CurrRow).val();
        var txtId12 = $('#Txts12-' + CurrRow).val();
        var txtId13 = $('#Txts13-' + CurrRow).val();
        var txtId14 = $('#Txts14-' + CurrRow).val();
        var txtId15 = $('#Txts15-' + CurrRow).val();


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

        var TotalRowCurrQty = parseFloat(txtchk1) + parseFloat(txtchk2) + parseFloat(txtchk3) + parseFloat(txtchk4) + parseFloat(txtchk5)
            + parseFloat(txtchk6) + parseFloat(txtchk7) + parseFloat(txtchk8) + parseFloat(txtchk9) + parseFloat(txtchk10)
            + parseFloat(txtchk11) + parseFloat(txtchk12) + parseFloat(txtchk13) + parseFloat(txtchk14) + parseFloat(txtchk15);

        if (TotalRowCurrQty != "") {
            var CtrlTot = '#callbl' + CurrRow;
            $(CtrlTot).text(parseFloat(TotalRowCurrQty));
        }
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

    var TotalRowCurrQty = parseFloat(lbl1) + parseFloat(lbl2) + parseFloat(lbl3) + parseFloat(lbl4) + parseFloat(lbl5)
        + parseFloat(lbl6) + parseFloat(lbl7) + parseFloat(lbl8) + parseFloat(lbl9) + parseFloat(lbl10)
        + parseFloat(lbl11) + parseFloat(lbl12) + parseFloat(lbl13) + parseFloat(lbl14) + parseFloat(lbl15);

    $("#lbltl").text(TotalRowCurrQty);

}

function checkBoxrow(id, Ctrl) {

    var idDetails = jQuery("#GridProdOrder").getDataIDs();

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

    if (FunTotalRowRecQty(id) > 0) {
        $('#ckb' + id).prop('checked', true);
        return;
    }

    GetOldQtyToNewQty(id);

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;


        var ch = $('#ckb' + CurrRow).prop('checked');

        if (ch == true) {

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


            var TotalRowCurrQty = parseFloat(txtchk1) + parseFloat(txtchk2) + parseFloat(txtchk3) + parseFloat(txtchk4) + parseFloat(txtchk5) + parseFloat(txtchk6) + parseFloat(txtchk7) + parseFloat(txtchk8) + parseFloat(txtchk9) + parseFloat(txtchk10) + parseFloat(txtchk11) + parseFloat(txtchk12) + parseFloat(txtchk13) + parseFloat(txtchk14) + parseFloat(txtchk15);
            if (TotalRowCurrQty != "") {
                var CtrlTot = '#callbl' + CurrRow;
                $(CtrlTot).text(parseFloat(TotalRowCurrQty));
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

            // $("#TxtTotalSelQty").val(TotalRowCurrQty);

            $("#lbltl").text(TotalRowCurrQty);
        }
        else if ($('#LblAddEdit').text().toUpperCase() != "EDIT") {

            $('#callbl' + CurrRow).text(0);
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


            totalcalrow1 -= parseFloat(txtchk1);
            totalcalrow2 -= parseFloat(txtchk2);
            totalcalrow3 -= parseFloat(txtchk3);
            totalcalrow4 -= parseFloat(txtchk4);
            totalcalrow5 -= parseFloat(txtchk5);
            totalcalrow6 -= parseFloat(txtchk6);
            totalcalrow7 -= parseFloat(txtchk7);
            totalcalrow8 -= parseFloat(txtchk8);
            totalcalrow9 -= parseFloat(txtchk9);
            totalcalrow10 -= parseFloat(txtchk10);
            totalcalrow11 -= parseFloat(txtchk11);
            totalcalrow12 -= parseFloat(txtchk12);
            totalcalrow13 -= parseFloat(txtchk13);
            totalcalrow14 -= parseFloat(txtchk14);
            totalcalrow15 -= parseFloat(txtchk15);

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
            // $("#TxtTotalSelQty").val(TotalRowCurrQty);
            $("#lbltl").text(TotalRowCurrQty);
        }
    }
}

function SaveProduction() {
    //alert("HI")
    var dlljubber = $('#DDJobber').find("option:selected");
    var Seljobber = dlljubber.val();

    var dllfromparty = $('#DDJFromParty').find("option:selected");
    var Selfromparty = dllfromparty.val();

    var txtorderDate = $('#TxtOrderDate').val();
    var txtdelDate = $('#TxtDeliveryDate').val();

    var lblbuyer = $('#LblBuyer').text();
    var lblstyle = $('#LblStyle').text();
    var lblkeynumber = $('#LblKey_Number').text();

    var lblboquantity = $('#LblBoQty').text();
    var lblboqtywithExtra = $('#LblBoQtyWithExtra').text();
    var lbltotalqty = $('#LblTotalQty').text();

    var txtareaRemark = $('#txtRemarks').val();

    var lblChallanNo = $('#LblChallanNo').text();

    var lblordername = $('#LblOrderName').text();

    var Bulk = $("input:radio[name ='RDSampBulk']:checked").val();


    var LblAddEdit = $('#LblAddEdit').text();
    var LblDept_Id = $("#LblDept_Id").text();

    var GridJdata = storeTblValues();

    var DllDayNightmode = $('#DDLDayNightMode').find("option:selected");
    var SeldayNightmode = DllDayNightmode.val();
    var Compcode = $("#HlblCompCode").text();
    var softusername = $("#HsoftUserName").text();
    var LoginName = $("#HLoginName").text();

    var TimeCheckDate = $('#checkdate').datepicker('getDate');
    var issueChk = $('#DDJobber').find('option:selected').attr('title').toUpperCase().trim();
    var GST_BillHead = $("#DDLGSTChallanHead").find("option:selected").val();
    var GST_BillNo = $("#txtBillHeadValue").val();
    var GST_ApproxVal = $("#ApproxValue").val();
    var Req_TaxInvoice = $("#ddlReq_TaxInvoice").find("option:selected").val();

    var MRequired = GetSelectedItemfromDropDown('dvProcessFor');
    var HlblStyleID = $("#HlblStyleID").text();
    $.ajax({
        type: 'POST',
        url: URL + "/BindDataJQ",
        data: "{GridJdata:" + JSON.stringify(GridJdata) +
                ",dlljubber:" + JSON.stringify(Seljobber) + ",dllfromparty:" + JSON.stringify(Selfromparty) +
                ",txtorderDate:" + JSON.stringify(txtorderDate) + ",txtdelDate:" + JSON.stringify(txtdelDate) +
                ",lblbuyer:" + JSON.stringify(lblbuyer) + ",lblstyle:" + JSON.stringify(lblstyle) +
                ",lblkeynumber:" + JSON.stringify(lblkeynumber) + ",lblboquantity:" + JSON.stringify(lblboquantity) +
                ",lblboqtywithExtra:" + JSON.stringify(lblboqtywithExtra) + ",lbltotalqty:" + JSON.stringify(lbltotalqty) +
                ",txtareaRemark:" + JSON.stringify(txtareaRemark) + ",lblChallanNo:" + JSON.stringify(lblChallanNo) + ",Mode:" + JSON.stringify(LblAddEdit) +
                ",DeptId:" + JSON.stringify(LblDept_Id) + ",DayNightMode:" + JSON.stringify(SeldayNightmode) +
                ",RDBulk:" + JSON.stringify(Bulk) + ",OrderName:" + JSON.stringify(lblordername) + " ,Comp_Code:" + JSON.stringify(Compcode) +
                ",softusername:" + JSON.stringify(softusername) +
                ",LoginName:" + JSON.stringify(LoginName) +
                ",Timecheck:" + JSON.stringify(TimeCheckDate) +
                ",issueChk:" + JSON.stringify(issueChk) +
                ",GST_BillNo:" + JSON.stringify(GST_BillNo) +
                ",GST_ApproxVal:" + JSON.stringify(GST_ApproxVal) +
                ",GST_BillHead:" + JSON.stringify(GST_BillHead) +
                ",Req_TaxInvoice:" + JSON.stringify(Req_TaxInvoice) +
                ",MRequired:" + JSON.stringify(MRequired) +
                ",StyleID:" + JSON.stringify(HlblStyleID) +
                "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {
            alert("Record saved Sucessfully !");
            setTimeout(function () {

                Report();
            }, 500)
        }
    });
}
function SaveProductionsecond() {

    var dlljubber = $('#DDJobber').find("option:selected");
    var Seljobber = dlljubber.val();

    var dllfromparty = $('#DDJFromParty').find("option:selected");
    var Selfromparty = dllfromparty.val();

    var txtorderDate = $('#TxtOrderDate').val();
    var txtdelDate = $('#TxtDeliveryDate').val();

    var lblbuyer = $('#LblBuyer').text();
    var lblstyle = $('#LblStyle').text();
    var lblkeynumber = $('#LblKey_Number').text();

    var lblboquantity = $('#LblBoQty').text();
    var lblboqtywithExtra = $('#LblBoQtyWithExtra').text();
    var lbltotalqty = $('#LblTotalQty').text();

    var txtareaRemark = $('#txtRemarks').val();

    var lblChallanNo = $('#LblChallanNo').text();

    var LblAddEdit = $('#LblAddEdit').text();
    var LblDept_Id = $("#LblDept_Id").text();

    var softusername = $("#HsoftUserName").text();
    var LoginName = $("#HLoginName").text();

    var GridJdata = storeTblValueSecond();
    var TimeCheckDate = $('#checkdate').datepicker('getDate');


    $.ajax({
        type: 'POST',
        url: URL + "/Save_AfterPP",
        data: "{ProductionAvg:" + JSON.stringify(GridJdata) +
                ",dlljubber:" + JSON.stringify(Seljobber) + ",dllfromparty:" + JSON.stringify(Selfromparty) +
                ",txtorderDate:" + JSON.stringify(txtorderDate) + ",txtdelDate:" + JSON.stringify(txtdelDate) +
                ",lblbuyer:" + JSON.stringify(lblbuyer) + ",lblstyle:" + JSON.stringify(lblstyle) +
                ",lblkeynumber:" + JSON.stringify(lblkeynumber) + ",lblboquantity:" + JSON.stringify(lblboquantity) +
                ",lblboqtywithExtra:" + JSON.stringify(lblboqtywithExtra) + ",lbltotalqty:" + JSON.stringify(lbltotalqty) +
                ",txtareaRemark:" + JSON.stringify(txtareaRemark) + ",lblChallanNo:" + JSON.stringify(lblChallanNo) + ",Mode:" + JSON.stringify(LblAddEdit) +
                ",DeptId:" + JSON.stringify(LblDept_Id) +
                ",Mat_Type:" + JSON.stringify(LblDept_Id) +
                ",softusername:" + JSON.stringify(softusername) +
                ",LoginName:" + JSON.stringify(LoginName) +
                 ",Timecheck:" + JSON.stringify(TimeCheckDate) +

                " }",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            if (r.d == 1) {
                SaveProduction();
            }
            else {
                alert("NO Bom record found .please entry in BOM first and try again. !");
            }
        }
    });
}

function CheckStylewise_Entry() {

    var dlljubber = $('#DDJobber').find("option:selected");
    var Seljobber = dlljubber.val();

    var dllfromparty = $('#DDJFromParty').find("option:selected");
    var Selfromparty = dllfromparty.val();

    var txtorderDate = $('#TxtOrderDate').val();
    var txtdelDate = $('#TxtDeliveryDate').val();

    var lblbuyer = $('#LblBuyer').text();
    var lblstyle = $('#LblStyleId').text();
    var lblkeynumber = $('#LblKey_Number').text();

    var lblboquantity = $('#LblBoQty').text();
    var lblboqtywithExtra = $('#LblBoQtyWithExtra').text();
    var lbltotalqty = $('#LblTotalQty').text();

    var txtareaRemark = $('#txtRemarks').val();

    var lblChallanNo = $('#LblChallanNo').text();

    var LblAddEdit = $('#LblAddEdit').text();
    var LblDept_Id = $("#LblDept_Id").text();
    var Compcode = $("#HlblCompCode").text();

    // var GridJdata = storeTblValueSecond();

    $.ajax({
        type: 'POST',
        url: URL + "/CheckStyleWiseData",
        data: "{lblbuyer:" + JSON.stringify(lblbuyer) +
            ",lblstyle:" + JSON.stringify(lblstyle) +
            ",txtorderDate:" + JSON.stringify(txtorderDate) +
            ",Mode:" + JSON.stringify(LblAddEdit) +
            ",DeptId:" + JSON.stringify(LblDept_Id) +
            ",Comp_Code:" + JSON.stringify(Compcode) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            if (r.d == 1) {
                if ($('#DDJobber').find('option:selected').attr('title').toUpperCase().trim() == "N") {
                    SaveProduction();
                }
                else {
                    SaveProductionsecond();
                }
            }
            else {
                alert("No balance available in Style !");
                //alert("Style Not found Please check !");
            }
        }
    });
}

function storeTblValues() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GridProdOrder").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;


        GridJdata[Arrindex] = {
            "ColorID": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'ColorID')
            , "BuyerId": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'BuyerId')
            , "StyleName": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'StyleName')
            , "PrintID": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'PrintID')
            , "StyleNo": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'StyleNo')
            , "colorName": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'colorName')
            , "PrintName": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'PrintName')
            , "KeyNo": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'KeyNo')
            , "EDP_NUMBER": $('#lbledp' + CurrRow).text()
            , "PONUMBER": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'PONUMBER')
            , "OrderQty": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'OrderQty')
            , "RecQty": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'RecQty')
            , "New_Ex_Factory": $('#GridProdOrder').jqGrid('getCell', CurrRow, 'New_Ex_Factory')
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
            , "BalQty": $('#callbl' + CurrRow).text()
            , "Desc": $('#lbldescs' + CurrRow).text()


        }
        Arrindex += 1;
    }
    return GridJdata;
}

function storeTblValueSecond() {

    var GridJdata = new Array();
    var idDetails = jQuery("#grd_ProductionAvg").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;


        GridJdata[Arrindex] = {
            "Key_number": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Key_number')
                , "Fabric": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Fabric')
                , "FabricName": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'FabricName')
                , "Type": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Type')
                , "Colour": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Colour')
                , "colourName": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'colourName')
                , "print": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'print')
                , "PrintName": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'PrintName')
                , "Quality": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Quality')
                , "qualityName": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'qualityName')
                , "UOM": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'UOM')
                , "Fab_Acc_Process": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Fab_Acc_Process')
                , "Style_Fab_ID": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Style_Fab_ID')
                , "width": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'width')
                , "Fabric_type": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Fabric_type')
                , "Purchase_type": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Purchase_type')
                , "PurchaseName": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'PurchaseName')
                , "iunit": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'iunit')
                , "UNITS": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'UNITS')
                , "punit": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'punit')
                , "DESCRIPTION": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'DESCRIPTION')
                , "revised_cutting_avg": ($('#Txtrevisedcuttingavg' + CurrRow).val() == "" ? "0" : $('#Txtrevisedcuttingavg' + CurrRow).val())
                , "Cutting_Avg": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'Cutting_Avg')
                , "PP_Width": ($('#TxtPPWidth' + CurrRow).val() == "" ? "0" : $('#TxtPPWidth' + CurrRow).val())
                , "PP_Cut_Wastage": ($('#TxtPPCutwastage' + CurrRow).val() == "" ? "0" : $('#TxtPPCutwastage' + CurrRow).val())
                , "PP_CPL_Wastage": ($('#TxtPPCPLWastage' + CurrRow).val() == "" ? "0" : $('#TxtPPCPLWastage' + CurrRow).val())
                , "CplReq": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'CplReq')
                , "SIZEID": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'SIZEID')
                , "ddlCutUom": $('#DDLddlCutUom' + CurrRow).find("option:selected").val()
                , "DDLRemark": $('#DDLRemark' + CurrRow).find("option:selected").text()
                , "STYLE": $('#grd_ProductionAvg').jqGrid('getCell', CurrRow, 'STYLE')
        }
        Arrindex += 1;
    }
    return GridJdata;
}

function ValidateGrid(checkType) {
    var CurrRow = 0;

    var foptionSelected = $("#DDJobber").find("option:selected");

    if ($("#LblChallanNo").text().indexOf("-E-") > 0) {

        if ($("#ApproxValue").val() == "") {
            alert('Enter Approx Value ');
            return false;
        }

        if (parseInt($("#ApproxValue").val()) < 1) {
            alert('Enter Approx Value ');
            return false;
        }

    }


    if (foptionSelected.val() == 0) {
        alert('Please Select Jobber ');
        $('#foptionSelected').focus();
        return false;
    }
    var idDetails = jQuery("#GridProdOrder").getDataIDs();
    var checkedGrid = 0;
    for (var j = 0; j < idDetails.length; j++) {
        CurrRow = j + 1;
        var ch = $('#ckb' + CurrRow).prop('checked');
        if (ch == true) {
            checkedGrid = 1
        }
    }
    if (checkedGrid == 0) {
        alert("Please select at least one record from below data ..")
        return false;
    }

    if ($("#DDLGSTChallanHead").find("option:selected").val() != "EWAY BILL" && $("#DDLGSTChallanHead").find("option:selected").val() != "DS2" &&
        ($("#txtBillHeadValue").val() == "" || $("#ApproxValue").val() == "")) {
        alert("Enter " + $("#DDLGSTChallanHead").find("option:selected").val() + " No./Approx Value");
        return false;
    }

    CurrRow = 0;
    var TotalrowQty = 0;
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;
        var ch = $('#ckb' + CurrRow).prop('checked');
        if (ch == true) {

            TotalrowQty = parseFloat($('#Txts1-' + CurrRow).val() == "" ? "0" : $('#Txts1-' + CurrRow).val()) + parseFloat($('#Txts2-' + CurrRow).val() == "" ? "0" : $('#Txts2-' + CurrRow).val())
                  + parseFloat($('#Txts3-' + CurrRow).val() == "" ? "0" : $('#Txts3-' + CurrRow).val()) + parseFloat($('#Txts4-' + CurrRow).val() == "" ? "0" : $('#Txts4-' + CurrRow).val())
                  + parseFloat($('#Txts5-' + CurrRow).val() == "" ? "0" : $('#Txts5-' + CurrRow).val()) + parseFloat($('#Txts6-' + CurrRow).val() == "" ? "0" : $('#Txts6-' + CurrRow).val())
                  + parseFloat($('#Txts7-' + CurrRow).val() == "" ? "0" : $('#Txts7-' + CurrRow).val()) + parseFloat($('#Txts8-' + CurrRow).val() == "" ? "0" : $('#Txts8-' + CurrRow).val())
                  + parseFloat($('#Txts9-' + CurrRow).val() == "" ? "0" : $('#Txts9-' + CurrRow).val()) + parseFloat($('#Txts10-' + CurrRow).val() == "" ? "0" : $('#Txts10-' + CurrRow).val())
                  + parseFloat($('#Txts11-' + CurrRow).val() == "" ? "0" : $('#Txts11-' + CurrRow).val()) + parseFloat($('#Txts12-' + CurrRow).val() == "" ? "0" : $('#Txts12-' + CurrRow).val())
                  + parseFloat($('#Txts13-' + CurrRow).val() == "" ? "0" : $('#Txts13-' + CurrRow).val()) + parseFloat($('#Txts14-' + CurrRow).val() == "" ? "0" : $('#Txts14-' + CurrRow).val())
                  + parseFloat($('#Txts15-' + CurrRow).val() == "" ? "0" : $('#Txts15-' + CurrRow).val());
            if (TotalrowQty <= 0) {
                alert("Please enter Qty");
                return false;
            }
        }

        if (checkType == 2) {

            var idProdAvg = jQuery("#grd_ProductionAvg").getDataIDs();
            for (var j = 0; j < idProdAvg.length; j++) {
                CurrRow = j + 1;

                if ($('#TxtPPWidth' + CurrRow).val() == "" || $('#TxtPPWidth' + CurrRow).val() == "0") {
                    alert("Please enter width");
                    $('#TxtPPWidth' + CurrRow).focus();
                    return false
                }
                var DDLddlCutUom = $("#DDLddlCutUom" + CurrRow).find("option:selected");
                if (DDLddlCutUom.val() == 0) {
                    alert("Please select cutting UOM");
                    $('#DDLddlCutUom' + CurrRow).focus();
                    return false
                }

                var Cutting_Avg = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'Cutting_Avg');

                var FabricName = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'FabricName');


                if ($('#Txtrevisedcuttingavg' + CurrRow).val() == "" || $('#Txtrevisedcuttingavg' + CurrRow).val() == "0") {
                    alert("Please prod Avg(After PP)");
                    $('#Txtrevisedcuttingavg' + CurrRow).focus();
                    return false
                }

                if ($("#HAvgChk").text().trim() != "1") {
                    var per = parseFloat(Cutting_Avg) - ((parseFloat(Cutting_Avg) * 25) / 100);
                    var final_avg = $('#Txtrevisedcuttingavg' + CurrRow).val();
                    var perGreater = parseFloat(Cutting_Avg) + ((parseFloat(Cutting_Avg) * 25) / 100);

                    if (parseFloat(final_avg) < parseFloat(per)) {
                        alert(FabricName + ' Cut Avg. Is Less Than Sample Avg.(' + Cutting_Avg + ')');
                        return false;
                    }
                    else if (parseFloat(final_avg) > parseFloat(perGreater)) {
                        alert(FabricName + ' Cut Avg. Is Greater Than Sample Avg.(' + Cutting_Avg + ')');
                        return false;
                    }

                }

                if ($('#Txtrevisedcuttingavg' + CurrRow).val() == "" || $('#Txtrevisedcuttingavg' + CurrRow).val() == "0") {
                    alert("Please prod Avg(After PP)");
                    $('#Txtrevisedcuttingavg' + CurrRow).focus();
                    return false
                }

                if ($('#TxtPPCutwastage' + CurrRow).val() == "") {// || $('#TxtPPCutwastage' + CurrRow).val() == "0") {
                    alert("Please enter Layer wastage)");
                    $('#TxtPPCutwastage' + CurrRow).focus();
                    return false
                }

                if ($('#TxtPPCPLWastage' + CurrRow).val().trim() == "") {//|| $('#TxtPPCPLWastage' + CurrRow).val() == "0") {
                    $('#TxtPPCPLWastage' + CurrRow).val('0');
                }

                var Requierd = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'Requierd');
                var CplReq = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'CplReq');

                if (Requierd != "No") {

                    if (CplReq == "YES") {
                        if ($('#TxtPPCPLWastage' + CurrRow).val() == "0") {
                            alert("Please enter CPL %");
                            return false;
                        }
                    }
                    else {
                        if ($('#TxtPPCPLWastage' + CurrRow).val() == "0" && $('#DDLRemark' + CurrRow).find("option:selected").text() == "") {
                            alert("Select Remarks");
                            return false;
                        }
                    }

                }

            }
        }
        return true;
    }
}

function BindWidthGrid(edpNos, LblKey_Number) {

    var DeptId = $("#HlblDeptId").text();
    //  DeptId = "'" + DeptId + "'";

    var OrderName = "'" + $("#LblOrderName").text() + "'";
    var pageWidth = $("#grd_ProductionAvg").parent().width() - 200;
    var lblChallanNo = $('#LblChallanNo').text();
    var StyleID = $("#HlblStyleID").text();

    $('#grd_ProductionAvg').jqGrid('GridUnload')
    $("#grd_ProductionAvg").jqGrid({
        url: URL + '/BindGridWidth',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            EdpNos: edpNos, KeyNo: LblKey_Number, DeptID: DeptId
            , Ch_ord_no: lblChallanNo, StyleID: StyleID
        },
        colNames: ['Fabric', '', '', '', '', '',
               'Print', '', 'Colour', '', 'Quality', '', 'Cuttable Width', 'Fabric Type', 'Processed Fabric', 'Purchase Type', '', '', 'Cons Unit', '',
               'Purchase Unit', 'Width', '', 'Cut. UOM', 'Prod. Avg. (After PP)', '', '', 'Layer Wastage', 'CPL %', 'Remark', '', '', '', '', '', '', ''],
        colModel: [

              { name: 'FabricName', index: 'FabricName', align: 'left', width: '6%', },
              { name: 'Key_number', index: 'Key_number', align: 'left', width: '6%', hidden: true },
              { name: 'Fabric', index: 'Fabric', align: 'left', width: '6%', hidden: true },

              { name: 'Style_Fab_ID', index: 'Style_Fab_ID', align: 'left', width: '6%', hidden: true },
              { name: 'Type', index: 'Type', align: 'left', width: '6%', hidden: true },
              { name: 'SIZEID', index: 'SIZEID', align: 'left', width: '6%', hidden: true },

              { name: 'PrintName', index: 'PrintName', align: 'left', width: '6%', },
              { name: 'print', index: 'print', align: 'left', width: '6%', hidden: true },

              { name: 'colourName', index: 'colourName', align: 'Left', width: '6%', },
              { name: 'Colour', index: 'Colour', align: 'right', width: '6%', hidden: true },

              { name: 'qualityName', index: 'qualityName', align: 'left', width: '8%', },
              { name: 'Quality', index: 'Quality', align: 'left', width: '6%', hidden: true },

              { name: 'Width', index: 'Width', align: 'right', width: '6%', },
              { name: 'Fabric_type', index: 'Fabric_type', align: 'left', width: '6%', },
              { name: 'Fab_Acc_Process', index: 'Fab_Acc_Process', align: 'left', width: '6%', },
              { name: 'Purchasename', index: 'Purchasename', align: 'left', width: '6%', },

              { name: 'Purchase_type', index: 'Purchase_type', align: 'left', width: '6%', hidden: true },
              { name: 'iunit', index: 'iunit', align: 'left', width: '6%', hidden: true },

              { name: 'UNITS', index: 'UNITS', align: 'left', width: '6%', },
              { name: 'punit', index: 'punit', align: 'left', width: '6%', hidden: true },

              { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'left', width: '6%', },

              { name: 'PP_Width', index: 'PP_Width', align: 'left', width: '5%', formatter: TxtPP_Width, },
              { name: 'Final_UOM', index: 'Final_UOM', align: 'left', width: '6%', hidden: true },

               { name: 'UNITS', index: 'UNITS', align: 'center', width: '8%', formatter: DDLddl_CutUom, },

              { name: 'revised_cutting_avg', index: 'revised_cutting_avg', align: 'center', width: '6%', formatter: revisedcuttingavg, },
              { name: 'Cutting_Avg', index: 'Cutting_Avg', align: 'left', width: '5%', hidden: true },

              { name: 'CplReq', index: 'CplReq', align: 'left', width: '6%', hidden: true },

              { name: 'PP_Cut_Wastage', index: 'PP_Cut_wastage', align: 'left', width: '5%', formatter: TxtPPCutwastage, },
              { name: 'PP_CPL_Wastage', index: 'PP_CPL_Wastage', align: 'left', width: '5%', formatter: PPCPLWastage, },
              { name: 'Remark', index: 'Remark', align: 'left', width: '15%', formatter: DDLRemark, },

              { name: 'PP_WidthHidden', jsonmap: "PP_Width", index: 'PP_WidthHidden', width: 40, align: 'right', editable: false, hidden: true },
              { name: 'ddlCutUomHidden', jsonmap: "ddlCutUom", index: 'ddlCutUomHidden', width: 40, align: 'right', editable: false, hidden: true },
              { name: 'revised_cutting_avgHidden', jsonmap: "revised_cutting_avg", index: 'revised_cutting_avgHidden', width: 40, align: 'right', editable: false, hidden: true },
              { name: 'PP_Cut_wastageHidden', jsonmap: "PP_Cut_Wastage", index: 'PP_Cut_wastageHidden', width: 40, align: 'right', editable: false, hidden: true },
              { name: 'PP_CPL_WastageHidden', jsonmap: "PP_CPL_Wastage", index: 'PP_CPL_WastageHidden', width: 40, align: 'right', editable: false, hidden: true },
              { name: 'Requierd', index: 'Requierd', align: 'left', width: '6%', hidden: true },
              { name: 'STYLE', index: 'STYLE', align: 'left', width: '6%', hidden: true }
        ],
        pager: '#pagingGrid',
        viewrecords: true,
        height: 500,
        //  width: pageWidth,
        cmTemplate: { sortable: false },
        width: 1200,
        rowNum: 1000,
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        loadComplete: function () {

            if ($('#grd_ProductionAvg').getGridParam('records') === 0) {
                $('#grd_ProductionAvg tbody').html("<div style='padding:6px;background:white; text-align:center;font-size: 14px;color:red;'>No records found Please Check BOM</div>");
            }

            var idProdAvg = jQuery("#grd_ProductionAvg").getDataIDs();
            for (var j = 0; j < idProdAvg.length; j++) {
                CurrRow = idProdAvg[j];

                var CplReq = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'CplReq');
                var Requierd = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'Requierd');

                if (Requierd != 'No' && CplReq == 'NO')
                    BindCPLRemark(CplReq, CurrRow);
                else {
                    $('#DDLRemark' + CurrRow).find('option').remove();
                    $('#DDLRemark' + CurrRow).append($("<option></option>").attr("value", '').text(''));
                }

                BindEditableWidth(CurrRow);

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


function BindCPLRemark(CplReq, CurrRow) {

    // $('.cplRemarks').find('option').remove();
    $('#DDLRemark' + CurrRow).find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/FillCPLRemarks",
        contentType: "application/json; charset=utf-8",
        data: { CplReq: JSON.stringify(CplReq) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLRemark' + CurrRow).append($("<option></option>").attr("value", '').text(''));
            $.each(response.d, function () {
                //$('.cplRemarks').append($("<option></option>").attr("value", this.ptyName).text(this.NAME));
                $('#DDLRemark' + CurrRow).append($("<option></option>").attr("value", this.ptyName).text(this.NAME));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function TxtPP_Width(cellvalue, options, rowObject) {

    return ' <input type="text" tabindex="1" id="TxtPPWidth' + options.rowId + '"  class="maxmin" min="0" max="110" onblur="WidthValueValidation()"   style="width:50px;border: 1px solid #6bbad7;;border-radius:3px;margin-left:-1px;height:17px;box-shadow: 1px 1px 5px #6bbad7;text-align:center;" />';
}

function DDLRemark(cellvalue, options, rowObject) {
    var str = '<select tabindex="2"  id="DDLRemark' + options.rowId + '" class=".cplRemarks"  style="width:150px;border: 1px solid #6bbad7;border-radius:3px;margin-left:-1px;height:20px;box-shadow: 1px 1px 5px #6bbad7;text-align:center;">';
    str += ' <option  value="0"></option>  ';
    str += ' <option  value="5">CPL/Shrinkage % added in CAD master</option> ';
    str += ' <option  value="2">Washing in Fabrication</option> </select>';
    return str;
}

function DDLddl_CutUom(cellvalue, options, rowObject) {

    return '<select tabindex="2"  id="DDLddlCutUom' + options.rowId + '"  style="width:75px;border: 1px solid #6bbad7;border-radius:3px;margin-left:-1px;height:20px;box-shadow: 1px 1px 5px #6bbad7;text-align:center;"><option  value="0">-Select-</option>   <option  value="5">KGS</option>  <option  value="2">MTR</option>  <option  value="14">YRD</option> <option  value="6">PCS</option> </select>';
}

function revisedcuttingavg(cellvalue, options, rowObject) {

    return ' <input type="text" tabindex="3" id="Txtrevisedcuttingavg' + options.rowId + '"   onkeypress="checkNumeric(this);"   style="width:50px;border: 1px solid #6bbad7;border-radius:3px;margin-left:-1px;height:17px;box-shadow: 1px 1px 5px #6bbad7;text-align:center;" value=' + rowObject.revised_cutting_avg + ' />';

}
function TxtPPCutwastage(cellvalue, options, rowObject) {
    return ' <input type="text" tabindex="4" id="TxtPPCutwastage' + options.rowId + '"   onkeypress="checkNumeric(this);"   style="width:50px;border: 1px solid #6bbad7;border-radius:3px;margin-left:-1px;height:17px;box-shadow: 1px 1px 5px #6bbad7;text-align:center;" />';
}
function PPCPLWastage(cellvalue, options, rowObject) {

    return ' <input type="text" tabindex="5" id="TxtPPCPLWastage' + options.rowId + '"  onkeypress="checkNumeric(this);"  style="width:50px;border: 1px solid #6bbad7;border-radius:3px;margin-left:-1px;height:17px;box-shadow: 1px 1px 5px #6bbad7;text-align:center;" />';
}
function GetOldQtyToNewQty(RowNo) {
    var CurrRow = RowNo;
    var lblQtyS1 = $('#lblQtyS1-' + CurrRow).text();
    var lblQtyS2 = $('#lblQtyS2-' + CurrRow).text();
    var lblQtyS3 = $('#lblQtyS3-' + CurrRow).text();
    var lblQtyS4 = $('#lblQtyS4-' + CurrRow).text();
    var lblQtyS5 = $('#lblQtyS5-' + CurrRow).text();
    var lblQtyS6 = $('#lblQtyS6-' + CurrRow).text();
    var lblQtyS7 = $('#lblQtyS7-' + CurrRow).text();
    var lblQtyS8 = $('#lblQtyS8-' + CurrRow).text();
    var lblQtyS9 = $('#lblQtyS9-' + CurrRow).text();
    var lblQtyS10 = $('#lblQtyS10-' + CurrRow).text();
    var lblQtyS11 = $('#lblQtyS11-' + CurrRow).text();
    var lblQtyS12 = $('#lblQtyS12-' + CurrRow).text();
    var lblQtyS13 = $('#lblQtyS13-' + CurrRow).text();
    var lblQtyS14 = $('#lblQtyS14-' + CurrRow).text();
    var lblQtyS15 = $('#lblQtyS15-' + CurrRow).text();


    $('#Txts1-' + CurrRow).val(lblQtyS1);
    $('#Txts2-' + CurrRow).val(lblQtyS2);
    $('#Txts3-' + CurrRow).val(lblQtyS3);
    $('#Txts4-' + CurrRow).val(lblQtyS4);
    $('#Txts5-' + CurrRow).val(lblQtyS5);
    $('#Txts6-' + CurrRow).val(lblQtyS6);
    $('#Txts7-' + CurrRow).val(lblQtyS7);
    $('#Txts8-' + CurrRow).val(lblQtyS8);
    $('#Txts9-' + CurrRow).val(lblQtyS9);
    $('#Txts10-' + CurrRow).val(lblQtyS10);
    $('#Txts11-' + CurrRow).val(lblQtyS11);
    $('#Txts12-' + CurrRow).val(lblQtyS12);
    $('#Txts13-' + CurrRow).val(lblQtyS13);
    $('#Txts14-' + CurrRow).val(lblQtyS14);
    $('#Txts15-' + CurrRow).val(lblQtyS15);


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
function Report() {
    // parent.ajaxwinprodOrd.close();

    var ChallanNo = $("#LblChallanNo").text();
    var OrderName = $('#LblOrderName').text();
    window.open('../../../../../Reports/Default.aspx?Chno=' + ChallanNo + ' &ChallanType=' + OrderName + '', 'mywindow', 'width=1200,height=700,scrollbars=1')
    self.close();
}
function GetDeliveryDateFun() {
    var KeyNo = $("#LblKey_Number").text();
    KeyNo = "'" + KeyNo + "'";
    $('#TxtDeliveryDate').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetDeliveryDateFun",
        contentType: "application/json; charset=utf-8",
        data: { key_number: KeyNo },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#TxtDeliveryDate').val(this.FIRST_DELIVERY_DATE);

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function GetChallanDetail(KeyNo, Style) {

    KeyNo = "'" + KeyNo + "'";
    $.ajax(
    {
        type: "GET",
        url: URL + "/GetChallanDetail",
        contentType: "application/json; charset=utf-8",
        data: { KeyNo: KeyNo, StyleId: Style },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                $("#LblCompcode").text(this.CompCode);
                $("#LblStyleId").text(this.STYLE);
                $("#LblBuyerID").text(this.BuyerID);
                $("#LblSizeType").text(this.SIZE_TYPE);

                $("#LblBuyer").text(this.BUYERNAME);
                $("#LblKey_Number").text(this.keyNo);
                $("#LblStyle").text(this.STYLENo);
                $("#LblBoQty").text(this.BOQty);
                $("#LblBoQtyWithExtra").text(this.BOQtyWExtra);

                $("#LblBoQty").text(this.BOQty);
                $("#LblBoQtyWithExtra").text(this.BOQtyWExtra);




            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function UpdateSizeWiseQtyonEdit(RowNo) {

    var idDetails = jQuery("#GridProdOrder").getDataIDs();

    var C_s1 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s1');
    var C_s2 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s2');
    var C_s3 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s3');
    var C_s4 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s4');
    var C_s5 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s5');
    var C_s6 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s6');
    var C_s7 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s7');
    var C_s8 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s8');
    var C_s9 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s9');
    var C_s10 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s10');
    var C_s11 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s11');
    var C_s12 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s12');
    var C_s13 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s13');
    var C_s14 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s14');
    var C_s15 = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_s15');
    var currnrow = RowNo + 1

    var s1 = $("#lblQtyS1-" + currnrow).text();
    var s2 = $("#lblQtyS2-" + currnrow).text();
    var s3 = $("#lblQtyS3-" + currnrow).text();
    var s4 = $("#lblQtyS4-" + currnrow).text();
    var s5 = $("#lblQtyS5-" + currnrow).text();
    var s6 = $("#lblQtyS6-" + currnrow).text();
    var s7 = $("#lblQtyS7-" + currnrow).text();
    var s8 = $("#lblQtyS8-" + currnrow).text();
    var s9 = $("#lblQtyS9-" + currnrow).text();
    var s10 = $("#lblQtyS10-" + currnrow).text();
    var s11 = $("#lblQtyS11-" + currnrow).text();
    var s12 = $("#lblQtyS12-" + currnrow).text();
    var s13 = $("#lblQtyS13-" + currnrow).text();
    var s14 = $("#lblQtyS14-" + currnrow).text();
    var s15 = $("#lblQtyS15-" + currnrow).text();

    var TotalQty = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'TotalQty');
    var C_RecQty = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'C_RecQty');
    var KeyNo = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'KeyNo');
    var StyleNo = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'StyleNo');
    var BuyerName = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'BuyerName');
    var Ch_Ord_Dt = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'Ch_Ord_Dt');
    var remark = $('#GridProdOrder').jqGrid("getCell", idDetails[RowNo], 'remark');

    var TotalLablQty = parseInt(s1) + parseInt(s2) + parseInt(s3) + parseInt(s4) + parseInt(s5) + parseInt(s6) + parseInt(s7) + parseInt(s8) + parseInt(s9) + parseInt(s10) + parseInt(s11) + parseInt(s12) + parseInt(s13) + parseInt(s14) + parseInt(s15);

    $('#LblOldTotal' + currnrow).text(TotalLablQty);

    $('#Txts1-' + currnrow).val(C_s1);
    $('#Txts2-' + currnrow).val(C_s2);
    $('#Txts3-' + currnrow).val(C_s3);
    $('#Txts4-' + currnrow).val(C_s4);
    $('#Txts5-' + currnrow).val(C_s5);
    $('#Txts6-' + currnrow).val(C_s6);
    $('#Txts7-' + currnrow).val(C_s7);
    $('#Txts8-' + currnrow).val(C_s8);
    $('#Txts9-' + currnrow).val(C_s9);
    $('#Txts10-' + currnrow).val(C_s10);
    $('#Txts11-' + currnrow).val(C_s11);
    $('#Txts12-' + currnrow).val(C_s12);
    $('#Txts13-' + currnrow).val(C_s13);
    $('#Txts14-' + currnrow).val(C_s14);
    $('#Txts15-' + currnrow).val(C_s15);
    $('#callbl' + currnrow).text(C_RecQty);
    //  $("#LblKey_Number").text(KeyNo);
    //  $("#LblStyle").text(StyleNo);
    //  $("#LblBuyer").text(BuyerName);
    //$("#TxtOrderDate").val(Ch_Ord_Dt);
    //$("#txtRemarks").val(remark);

    if (C_RecQty > 0) {
        $('#ckb' + currnrow).prop('checked', true);
        CalculateRowwiseData()
    }
}
function BindEditableWidth(CurrRow) {

    //var idDetails = jQuery("#grd_ProductionAvg").getDataIDs();
    //  for (var i = 0; i < idDetails.length; i++) {
    var Width = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'PP_WidthHidden');
    var CUOM = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'UNITS');
    var ProdAvg = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'revised_cutting_avgHidden');
    var PP_Cut_wastage = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'PP_Cut_wastageHidden');
    var CPLPer = $('#grd_ProductionAvg').jqGrid("getCell", CurrRow, 'PP_CPL_WastageHidden');

    var rowID = CurrRow;
    $("#TxtPPWidth" + rowID).val(Width);
    $("#DDLddlCutUom" + rowID).val($("#DDLddlCutUom" + rowID + " option").filter(function () { return this.text.toUpperCase() == CUOM.toUpperCase() }).val());
    $("#Txtrevisedcuttingavg" + rowID).val(ProdAvg);
    $("#TxtPPCutwastage" + rowID).val(PP_Cut_wastage);
    $("#TxtPPCPLWastage" + rowID).val(CPLPer);


    // }
}

