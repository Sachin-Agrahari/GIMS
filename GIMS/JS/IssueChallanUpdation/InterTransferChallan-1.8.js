var URL = "IntertransferChallan.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {

    GetPremisesID();
    $('#DDLParty').change(function () {
    });
    $("#DDLMReqNo").click(function () {
        $('#DDL_ReqNo').slideDown('fast');
    });
    $("#txtReqNO").click(function () {
        $('#DDL_ReqNo').slideDown('fast');
    });
    $("#DDLReqNO").mouseleave(function () {
        $('#DDL_ReqNo').slideUp('fast');
    });
    $("#BtnTransfer").click(function () {
        SaveINCart();
    });
    $(document).prop('title', 'Inter Transfer');
    $('#RDWR').click(function () {

    });
    $('#RDWOR').click(function () {


    });

    $("#DllType").change(function () {
        var DllType = $(this).find('option:selected').val();
        if (DllType == "1") {
            $("#HideGrid").show();
            $("#Hname").show();
            BindReqNO();
        } else {
            $("#HideGrid").hide();
            $("#Hname").hide();
        }
    })

    $("#dgAddmoreChallan").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        buttons: {
            "Confirm": function () {
                $("#dgAddmoreChallan").dialog("close");
                window.parent.CallCloseParentDialog();
            },
            "Cancel": function () {
                //FinalSaveChallan();
                var url = "";

                $("#dgAddmoreChallan").dialog("close");


            }
        }
    });

});
function OnLoadCallEditMethod(Fabric, Print, Colour, Quality, KeyNumber, Style, Rack, Bin, Width, Qty, LoginName, ComPcode
    , CompanyName, CompanyID, Process, Item, StyleNo, Buyername, UOM, Import) {


    Maximize();
    BindVendor();



    if (StyleNo == "" && KeyNumber == "" && Buyername == "") {
        $(".trHide").hide();
    }
    $("#HFabric").val(Fabric);
    $("#HPrint").val(Print);
    $("#HColour").val(Colour);
    $("#HQuality").val(Quality);
    $("#HKeyNumber").val(KeyNumber);
    $("#HStyle").val(Style);
    $("#HRack").val(Rack);
    $("#HBin").val(Bin);
    $("#HWidth").val(Width);
    $("#HQty").val(Qty);
    $("#HComp1").val(ComPcode);
    $("#HLog").val(LoginName);
    $("#HComname").val(CompanyName);
    $("#HComp").val(CompanyID);
    $("#HProcess").val(Process);
    $("#LblChallanQty").text(Qty);
    $("#LblKey_Number").text(KeyNumber);
    $("#LblStyle").text(StyleNo);
    $("#LblBuyer").text(Buyername);


    Item = Item.replace('(0', '<font color="black">');
    Item = Item.replace('(1', '</font> <font color="red">');
    Item = Item.replace('(2', '</font> <font color="blue">');
    Item = Item.replace('(3', '</font> <font color="red"> ');
    $("#LblItem").html(Item);
    $("#HUOM").val(UOM);
    $("#HImport").val(Import);

    CheckCartBalanceIssue();
}
function BindVendor() {

    $('#DDLParty').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLParty').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLParty').append($("<option></option>").attr("value", this.Id).text(this.Vendor));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReqno() {

    $('#DDLReqNO').find('label').remove();
    $('#DDLReqNO').find('br').remove();

    var CompCode = $("#HComp1").val();
    var Vendor = $("#DDLParty").find("Option:selected").val();

    var Fabric = $("#HFabric").val();
    var Print = $("#HPrint").val();
    var Colour = $("#HColour").val();
    var Quality = $("#HQuality").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReqNO",

        contentType: "application/json; charset=utf-8",
        data: { Vendor: JSON.stringify(Vendor), Compcode: JSON.stringify(CompCode), Fabric: JSON.stringify(Fabric), Print: JSON.stringify(Print), Colour: JSON.stringify(Colour), Quality: JSON.stringify(Quality) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLReqNO').append("<br/>");
            $.each(response.d, function () {
                $('#DDLReqNO').append($("<label><input type='checkbox' id='ChkReqNo' class='cReqNo' name='ReqNo' value=" + this.ReqQty + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Req_no + "</label><br id='RBS'</br>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function CheckSelect() {


    var CheckedreqNo = $(".cReqNo:checked").length;
    var AllReqNo = $(".cReqNo").length;

    if (CheckedreqNo == AllReqNo) {
        $("#ReqNOSelAll").prop("checked", true);
    }
    else {
        $("#ReqNOSelAll").prop("checked", false);
    }

    var text = "";
    var text11 = "";
    var Values = "";
    $('.cReqNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        text11 += $(this)[0].nextSibling.nodeValue.trim() + ',' + '@';
        Values += $(this).val() + ',' + '@';
    });
    // var AllReq = 
    $("#txtReqNO").val(text);
    $("#HReqNO").val(text11);
    $('#txtReqNO').prop('title', text);
    $('#DDLMReqNo').prop('title', text);

}
function CheckedAll() {
    $(".cReqNo").prop('checked', $("#ReqNOSelAll").prop('checked'));

    var text = "";
    $('.cReqNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });

    $("#txtReqNO").val(text);
    $('#txtReqNO').prop('title', text);
    $('#DDLMReqNo').prop('title', text);

}
function SaveChallan() {
    
    var GridJdata = GetGridValue();
    $.ajax({
        type: 'POST',
        url: URL + "/SaveChallan",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",Cart:" + JSON.stringify(0) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != "") {
                // $("#dgAddmoreChallan").dialog('open');
                window.parent.CallParent();
                window.parent.CloseAllDialogs();
                //window.parent.CallCloseParentDialog();
                //$dialog.dialog('close');
                //     opener.CallParent();
            }
            else {
                alert("Some Error occur !");
            }
        }
    });
};
function GetGridValue() {
    
    var Requisition = $("#DllType").find("option:selected").val();
    var GridJdata = new Array();
    var idDetails = jQuery("#tblReqNO").getDataIDs();
    var Arrindex = 0;
    var AllRow = jQuery("#tblReqNO").jqGrid('getGridParam', 'records');
    if (Requisition == 1) {
        if (AllRow == 0) {
            alert("Please Select Sampling")
            return;
        }
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            var check = $("#ckb" + CurrRow + "").prop('checked') == true;
            if (check == true) {
                GridJdata[Arrindex] = {
                    "Fabric": $("#HFabric").val()
                    , "Print": $("#HPrint").val()
                    , "Colour": $("#HColour").val()
                    , "Quality": $("#HQuality").val()
                    , "KeyNumber": $("#HKeyNumber").val()
                    , "Style": $("#HStyle").val()
                    , "Rack": $("#HRack").val()
                    , "Bin": $("#HBin").val()
                    , "Width": $("#HWidth").val()
                    , "Qty": $("#HQty").val()
                    , "AllreqNo": $('#tblReqNO').jqGrid('getCell', CurrRow, 'Req_no')
                    , "Party": $("#DDLParty").find("Option:selected").val()
                    , "ChallanQty": $("#TxtChallanQty").val()
                    , "Process": $("#HProcess").val()
                    , "CompId": $("#HComp1").val()
                    , "LoginName": $("#HLog").val()
                    , "CompanyName": $("#HComname").val()
                    , "CompanyID": $("#HComp").val()
                    , "UOM": $("#HUOM").val()
                    , "Import": $("#HImport").val()
                    , "CoureirType": $("#DDLCour").find("Option:selected").text()
                    , "Remark": $("#TxtARemark").val()
                }
                Arrindex += 1;
            }
        }
    } else {
        GridJdata[Arrindex] = {
            "Fabric": $("#HFabric").val()
            , "Print": $("#HPrint").val()
            , "Colour": $("#HColour").val()
            , "Quality": $("#HQuality").val()
            , "KeyNumber": $("#HKeyNumber").val()
            , "Style": $("#HStyle").val()
            , "Rack": $("#HRack").val()
            , "Bin": $("#HBin").val()
            , "Width": $("#HWidth").val()
            , "Qty": $("#HQty").val()
            , "AllreqNo": ''
            , "Party": $("#DDLParty").find("Option:selected").val()
            , "ChallanQty": $("#TxtChallanQty").val()
            , "Process": $("#HProcess").val()
            , "CompId": $("#HComp1").val()
            , "LoginName": $("#HLog").val()
            , "CompanyName": $("#HComname").val()
            , "CompanyID": $("#HComp").val()
            , "UOM": $("#HUOM").val()
            , "Import": $("#HImport").val()
            , "CoureirType": $("#DDLCour").find("Option:selected").text()
            , "Remark": $("#TxtARemark").val()
        }
        Arrindex += 1;
    }
    return GridJdata;

}
function Validation() {
    var TxtChallanQty = $("#TxtChallanQty").val()
    var LblChallanQty = $("#LblChallanQty").text()
    if (parseFloat(LblChallanQty) < parseFloat(TxtChallanQty)) {
        alert('Qty Can`t be greater than Stock Qty !')
        $("#TxtChallanQty").val(LblChallanQty)
    }

}
function Minimize() {

    window.innerWidth = 100;
    window.innerHeight = 100;
    window.screenX = screen.width;
    window.screenY = screen.height;
    alwaysLowered = true;

}
function Maximize() {
    window.innerWidth = 620;
    window.innerHeight = 470;
    window.screenX = 350;
    window.screenY = 100;
    alwaysLowered = false;
}
function BindReqNO() {

    var CompCode = $("#HComp1").val();
    var Vendor = $("#DDLParty").find("Option:selected").val();

    var Fabric = $("#HFabric").val();
    var Print = $("#HPrint").val();
    var Colour = $("#HColour").val();
    var Quality = $("#HQuality").val();


    $('#tblReqNO').jqGrid('GridUnload')
    $("#tblReqNO").jqGrid({
        url: URL + "/BindReqNO",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Vendor: Vendor, Fabric: Fabric, Print: Print, Colour: Colour, Quality: Quality,
        },
        colNames: ['<input type="checkbox" id="cboxAll" onclick="checkBox(event,this)" style="" />', 'Reference No'],
        colModel: [

                  { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 25, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'Req_no', index: 'Req_no', align: 'Left', width: 50 },
        ],
        height: 200,
        width: 180,
        rowNum: 100,
        rowList: [50],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        loadComplete: function () {
            var ExtraVal = 0;
            var AllRow = jQuery("#tblReqNO").jqGrid('getGridParam', 'records');

            var LblChallanQty = $("#LblChallanQty").text();
            var Divide = parseFloat(LblChallanQty) / parseFloat(AllRow);
            var idDetails = jQuery("#tblReqNO").getDataIDs();
            if (AllRow > 1) {
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = j + 1;
                    if (j != AllRow - 1) {
                        $("#TxtIssueQty-" + CurrRow).val(Divide.toFixed(2));
                        var EQty = $("#TxtIssueQty-" + CurrRow).val();
                        ExtraVal += parseFloat(EQty);
                    }
                }
                var AB = ExtraVal.toFixed(2)
                var ABC = parseFloat(LblChallanQty) - parseFloat(AB);
                $("#TxtIssueQty-" + AllRow).val(ABC.toFixed(2));
            } else {
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = j + 1;
                    $("#TxtIssueQty-" + CurrRow).val(Divide.toFixed(2));
                }
            }
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        cmTemplate: { sortable: false },
    });
}
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ckb' + options.rowId + '" onclick="checkBoxrow(' + options.rowId + ',this)" class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
}
function checkBoxrow(id) {
    var check = $("#ckb" + id + "").prop('checked') == true;
    if (check == false) {
        $("#cboxAll").prop('checked', false);
    }
}
function checkBox(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#tblReqNO").getDataIDs();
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
function GetPremisesID() {
    var CompCode = $("#HComp1").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/GetPremisesID",

        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $("#HPremises").val(response.d);
            $('#DDLParty').val(response.d).attr("selected", "selected");
            $('#DllType').val(0).attr("selected", "selected");
            $("#Hname").hide();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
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
function SaveINCart() {
    var Party = $("#DDLParty").find("Option:selected").val();
    var Qty = $("#LblChallanQty").text()
    var ChallanQty = ($("#TxtChallanQty").val() == "" ? "0" : $("#TxtChallanQty").val());
    if (Party == "0") {
        alert('Please select Party !');
        return
    }
    if (ChallanQty == "0" || ChallanQty == "") {
        alert('Please Enter  Qty !.');
        return
    }

    if ($("#TxtARemark").val() == "") {
        alert('Please Enter Purpose !.');
        return
    }

    if (parseFloat(ChallanQty) <= parseFloat(Qty)) {
        $("#BtnTransfer").hide();
        SaveChallan();
    }
    else {
        alert('Qty Can`t be greater than Stock Qty !')
    }
}
function FinalSaveChallan() {
    var GridJdata = GetGridValue();
    $.ajax({
        type: 'POST',
        url: URL + "/FinalSaveChallan",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",Cart:" + JSON.stringify(1) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != "") {
                //  self.close();
                // window.opener.location.reload();             

                alert("Request Generated Successfully ! Challan No is  " + response.d);
                url = "/Reports/IssueChallan.aspx?ChallanNo=" + response.d + "&MatType=F&Compcode=RCMAN403&PrintCopy=Record Copy";
                window.open(url, 'popup_windkow322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
                window.top.location.reload();;
                window.parent.CallCloseParentDialog();


            }
            else {
                alert("Some Error occur !");
            }
        }
    });
};

function CheckCartBalanceIssue() {
    var Fabric = $("#HFabric").val();
    var Print = $("#HPrint").val();
    var Colour = $("#HColour").val();
    var Quality = $("#HQuality").val();
    var KeyNumber = $("#HKeyNumber").val();
    var Style = $("#HStyle").val();
    var Process = $("#HProcess").val();
    var Width = $("#HWidth").val();

    var UOM = $("#HUOM").val();
    var Import = $("#HImport").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetIssueBalanceWithCart",

        contentType: "application/json; charset=utf-8",//,  Process: JSON.stringify(Process), Width: JSON.stringify(Width), Import: JSON.stringify(Import), UOM: JSON.stringify(UOM) 
        data: { Key_Number: JSON.stringify(KeyNumber), Style: JSON.stringify(Style), Fabric: JSON.stringify(Fabric), Print: JSON.stringify(Print), Colour: JSON.stringify(Colour), Quality: JSON.stringify(Quality), Process: JSON.stringify(Process), Width: JSON.stringify(Width), Import: JSON.stringify(Import), UOM: JSON.stringify(UOM) },
        dataType: "json",
        async: false,
        success: function (response) {

            var OldQty = $("#LblChallanQty").text();
            OldQty = OldQty - parseFloat(response.d);
            $("#LblChallanQty").text(OldQty);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}