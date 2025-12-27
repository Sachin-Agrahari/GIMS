var URL = "GSTCheckList.aspx";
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


    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $('#BtnExecute').click(function () {
        //$('#TrAdvanceFilter').hide();
        //GetKeyNOs(1); tblReport
        BindReport();
    });
   
    $('#BtnExport').click(function () {
        var html = $("#Printarea").html();
        window.open('data:application/vnd.ms-excel,' + escape(html));
    });

   // DropdownKeyPress();

});
function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, PurchaseType
        , UserId, MatType, compname, CompanyUnit, Style, KeyNo, Buyer, UserGroupPremises, UserProfile) {

    $("#HMatType").val(MatType);
    //$("#HMode").val(0);
    //$("#HCompanyName").val(compname);
    //$("#HCompanyUnit").val(CompanyUnit);
    //$("#HCompcode").val(LoginCompCode);
    //$("#HCompName").val(LoginCompname);
    //$("#HUserName").val(LoginUserName);
    //$("#HCompany").val(Company);
    //$("#HFactory").val(Factory);
    //$("#HSoftUser").val(SoftUserName);
    //$("#HUserId").val(UserId);
    //$("#HUserGroupPremises").val(UserGroupPremises);
    //$("#HUserProfile").val(UserProfile);
    DateFildBind();
    BindPremises();
    BindReport();
}

function DropdownKeyPress() {
    $("#dropdownlistContentdvBuyer input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvBuyer").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvBrand input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvBrand").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistWrapperdvStyle input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvStyle").jqxComboBox('val', '');       }

        var TextValue = $(this).val();
        if (e.which == 13) {
            $("#HStyles").val(TextValue)
            GetKeyNOsByStyle();
        }

    });
    $("#dropdownlistWrapperdvKeyNumber input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvKeyNumber").jqxComboBox('val', '');
        }
        if (e.which == 13) {
            var keyNo = $(this).val();
            BindReport(keyNo);
        }
    });
    $("#dropdownlistWrapperdvVendor input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvVendor").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvSamplingMerchant input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvSamplingMerchant").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvProdMerchant input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvProdMerchant").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvFabric input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvFabric").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistWrapperdvPrint input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvPrint").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvColour input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvColour").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvQuality input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvQuality").jqxComboBox('val', '');
        }
    });
    $("#dropdownlistContentdvProcess input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#dvProcess").jqxComboBox('val', '');
        }
    });
}
function DateFildBind() {
    $('#txtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-1");

    $('#txtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");  
}

function BindPremises() {

    var LoginCompCode = "";//$("#HCompcode").val();
    var UserGroupPremises = "";//$("#HUserGroupPremises").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(LoginCompCode), UserGroupPremises: JSON.stringify(UserGroupPremises) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;

            $("#dvPremises").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", checkboxes: true, width: 150, height: 25, placeHolder: 'Premises ...', searchMode: 'containsignorecase', autoComplete: true });
          //  $("#dvPremises").jqxComboBox('checkItem', Factory);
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

function BindReport() {

    var Premises = GetSelectedItemfromDropDown('dvPremises');   
    //var ShippedStatus = $("#dvStatus").jqxComboBox('val');
    //var DelExfact = $("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var MatType = $("#HMatType").val();

    var ChallanType = $("input[name='ChallanType']:checked").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            Premises: JSON.stringify(Premises), FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate)
            , ChallanType: JSON.stringify(ChallanType), MatType: JSON.stringify(MatType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $('#Printarea').html('');
            $('#Printarea').append(response.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function PrintReport() {

    var panel = document.getElementById("Printarea");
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
    printWindow.document.write('</style><title>Fabric Status Report</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write('<br/><br/>' + panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();

    // setTimeout(function () {
    printWindow.print();
    //   }, 1000);
    // setTimeout(function () {
    printWindow.close();
    //}, 500);
    return false;
}
