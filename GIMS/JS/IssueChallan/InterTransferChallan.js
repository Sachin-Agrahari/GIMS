var URL = "IntertransferChallan.aspx";

var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    BindVendor();
    $('#DDLParty').change(function () {
        BindReqno();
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

        var AllreqNo = $("#txtReqNO").val();
        var Party = $("#DDLParty").find("Option:selected").val();
        var Qty = $("#HQty").val();
        var ChallanQty = ($("#TxtChallanQty").val() == "" ? "0" : $("#TxtChallanQty").val());
        if (Party == "0") {
            alert('Please select Party !');
            return
        }

        if (AllreqNo == "") {
            alert('Please select at least Req No !');
            return
        }

        if (ChallanQty == "0" || ChallanQty == "") {
            alert('Please Enter  Qty !.');
            return
        }

        if (parseFloat(ChallanQty) < parseFloat(Qty))
            SaveChallan();
        else {
            alert('Qty Can`t be greater than Stock Qty !')
        }
    });
    $(document).prop('title', 'Inter Transfer');

});

function OnLoadCallEditMethod(Fabric, Print, Colour, Quality, KeyNumber, Style, Rack, Bin, Width, Qty, LoginName, ComPcode
    , CompanyName, CompanyID, Process, Item, StyleNo, Buyername, UOM, Import) {

    Maximize();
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
    $("#HUOM").html(UOM);
    $("#HImport").html(Import);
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
                $('#DDLReqNO').append($("<label><input type='checkbox' id='ChkReqNo' class='cReqNo' name='ReqNo' value=" + this.Req_no + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Req_no + "</label><br id='RBS'</br>"));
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
    var Values = "";
    $('.cReqNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#txtReqNO").val(text);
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
function SaveChallan() {
  
    //  OpenBarCodePrint(response.d);
    var Fabric = $("#HFabric").val();
    var Print = $("#HPrint").val();
    var Colour = $("#HColour").val();
    var Quality = $("#HQuality").val();
    var KeyNumber = $("#HKeyNumber").val();
    var Style = $("#HStyle").val();
    var Rack = $("#HRack").val();
    var Bin = $("#HBin").val();
    var Width = $("#HWidth").val();
    var Qty = $("#HQty").val();

    var AllreqNo = $("#txtReqNO").val();
    var Party = $("#DDLParty").find("Option:selected").val();
    var ChallanQty = $("#TxtChallanQty").val();


    var Process = $("#HProcess").val();

    var CompId = $("#HComp1").val();
    var LoginName = $("#HLog").val();
    var CompanyName = $("#HComname").val();
    var CompanyID = $("#HComp").val();

    var UOM = $("#HUOM").html();
    var Import = $("#HImport").html();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveChallan",
        data: "{Party:" + JSON.stringify(Party) + ",ReqNos:" + JSON.stringify(AllreqNo) + ",ChallanQty:" + JSON.stringify(ChallanQty)
            + ",Fabric:" + JSON.stringify(Fabric) + ",Print:" + JSON.stringify(Print) + ",Colour:" + JSON.stringify(Colour) + ",Quality:" + JSON.stringify(Quality)
            + ",KeyNumber:" + JSON.stringify(KeyNumber) + ",Style:" + JSON.stringify(Style) + ",Rack:" + JSON.stringify(Rack) + ",Bin:" + JSON.stringify(Bin)
            + ",Width:" + JSON.stringify(Width) + ",Qty:" + JSON.stringify(Qty) + ",Process:" + JSON.stringify(Process) + ",CompName:" + JSON.stringify(CompId) + ",LoginName:" + JSON.stringify(LoginName)
            + ",CompId:" + JSON.stringify(CompanyName) + ",FactoryID:" + JSON.stringify(CompanyID) + ",UOM:" + JSON.stringify(UOM) + ",Import:" + JSON.stringify(Import) + "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != "") {
                alert("Request Generated Successfully ! Challan No is  " + response.d);
                //  OpenBarCodePrint(response.d);
            }
            else {
                alert("Some Error occur !");
            }
        }
    });
};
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

