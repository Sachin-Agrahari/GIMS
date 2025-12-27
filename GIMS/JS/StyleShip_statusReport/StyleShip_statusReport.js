var URL = "StyleShip_Status.aspx";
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
    $("#dvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindBrand(item.value);
                BindStyle();
            }
        }
    });
    $("#dvStyle").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                var BuyerId = $("#dvBuyer").jqxComboBox('val');
                var StyleId = $("#dvStyle").jqxComboBox('val');


                BindKeyNo(BuyerId, StyleId);
                $("#dvKeyNumber").jqxComboBox({ disabled: false });
            }
        }
    });
    $("#dvKeyNumber").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                $("#HKeyNumbers").val(item.label);
                //   BindVendor();
            }
        }
    });
    $('#txtFromDate').change(function () {
        BindBuyer();

    });
    $('#txtToDate').change(function () {
        BindBuyer();

    });
    $('#dvPremises').on('select', function (event) {
        BindBuyer();
    });
    $('#BtnExecute').click(function () {
        BindReport('');
    });

});
function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, PurchaseType
        , UserId, MatType, compname, CompanyUnit, Style, KeyNo, Buyer, UserGroupPremises, UserProfile) {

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
    $("#HUserGroupPremises").val(UserGroupPremises);
    $("#HUserProfile").val(UserProfile);
    DateFildBind();
    BindPremises();
    BindBuyer();

    $("#dvBrand").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Brand ...' });
    $("#dvStyle").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Style ...' });
    $("#dvKeyNumber").jqxComboBox({ width: 100, dropDownWidth: 200, placeHolder: 'KeyNo ...' });


}
function ExportReport() {
    var html = $("#Printarea").html();
    window.open('data:application/vnd.ms-excel,' + escape(html));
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
            $("#dvStyle").jqxComboBox('val', '');
        }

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

    var LoginCompCode = $("#HCompcode").val();
    var UserGroupPremises = $("#HUserGroupPremises").val();
    var Factory = $("#HFactory").val();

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

            $("#dvPremises").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", width: 100, height: 25, placeHolder: 'Premises ...', searchMode: 'containsignorecase', autoComplete: true });
            $("#dvPremises").jqxComboBox('val', LoginCompCode);

            //   $("#dvPremises").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", checkboxes: true, width: 100, height: 25, placeHolder: 'Premises ...', searchMode: 'containsignorecase', autoComplete: true });
            //$("#dvPremises").jqxComboBox('checkItem', Factory);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBuyer() {
    BindPartyApi("dvBuyer", 1, { dropDownWidth: 200, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindBrand(BuyerId) {

    BindBrandApi("dvBrand", BuyerId, { dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Brand ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindStyle() {
    var BuyerId = $("#dvBuyer").jqxComboBox('val');
    BindApiStyle("dvStyle", BuyerId, 0, 0, { dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true });


}
function BindKeyNo(BuyerId, Style) {
    BindKeyNoApi("dvKeyNumber", Style, 0, 0, { dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Key Number ...', searchMode: 'containsignorecase', autoComplete: true });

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
function GetKeyNOs(RepType) {
    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var LoginCompCode = $("#HCompcode").val();
    var Status = $("#dvStatus").jqxComboBox('val');
    var DelExfact = 0;//$("input[name='ExfacDelDate']:checked").val();
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var BuyerMerchant = 0//$("input[name='BuyerMerchant']:checked").val();
    var UserProfile = $("#HUserProfile").val();
    var LoginUser = $("#HSoftUser").val();
    var BuyerId = $("#dvBuyer").jqxComboBox('val');
    var Brand = "";
    if ($("#dvBrand").jqxComboBox('getSelectedItem') != null)
        Brand = $("#dvBrand").jqxComboBox('getSelectedItem').label;

    var Style = "";
    if ($("#dvStyle").jqxComboBox('getSelectedItem') != null)
        Style = $("#dvStyle").jqxComboBox('getSelectedItem').label;

    var KeyNumbers = $("#HKeyNumbers").val();
    // var Style = $("#HStyles").val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/GetKeyNumber",
        contentType: "application/json; charset=utf-8",
        data: {
            Premises: JSON.stringify(Premises), Status: JSON.stringify(Status), DelExfact: JSON.stringify(DelExfact), FDate: JSON.stringify(FDate)
            , TDate: JSON.stringify(TDate), BuyerMerchant: JSON.stringify(BuyerMerchant), Compcode: JSON.stringify(LoginCompCode)
            , LoginUser: JSON.stringify(LoginUser), UserProfile: JSON.stringify(UserProfile), BuyerId: JSON.stringify(BuyerId)
            , Brand: JSON.stringify(Brand), Style: JSON.stringify(Style), Key_Number: JSON.stringify(KeyNumbers)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#HKeyNumbers").val(sou);

            if (RepType == 0 || RepType == 3) {
                BindVendor("#dvVendor", 0, 0);

                //   BindVendor(sou)

                BindProcess();
                BindSampleMerchant();
                BindProdMerchant();
            }

            if (RepType == 1 || RepType == 3) {
                BindReport(sou);
            }

            // BindVendor(sou);
            //  BindReport(sou);

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetKeyNOsByStyle() {

    var Style = $("#HStyles").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetKeyNumberByStyle",
        contentType: "application/json; charset=utf-8",
        data: {
            Style: JSON.stringify(Style)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            //BindVendor(sou);
            BindReport(sou);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReport(KeyNos) {

    var Units = $("#HCompcode").val();
    var FromDate = $('#txtFromDate').val();
    var ToDate = $('#txtToDate').val();
    //var Premises = GetSelectedItemfromDropDown('dvPremises');

    var Premises = GetValue("dvPremises");
    var BuyerId = GetValue("dvBuyer");

    var Brand = "";
    Brand = GetValue("dvBrand");

    var Style = "";
    Style = GetValue("dvStyle");
    var KeyNumbers = "";
    KeyNumbers = GetValue("dvKeyNumber");

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            Units: JSON.stringify(Units), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate)
            , Premises: JSON.stringify(Premises), BuyerId: JSON.stringify(BuyerId), Brand: JSON.stringify(Brand), Style: JSON.stringify(Style)
            , KeyNumbers: JSON.stringify(KeyNumbers)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $('#MainDiv').html('');
            $('#Printarea').html('');
            $('#MainDiv').append(response.d);
            $('#Printarea').append(response.d);


            $('#Tblmain').DataTable({
                "scrollY": "400px",
                "scrollCollapse": true,
                "paging": false,
                "scrollX": false,
                "ordering": false,

            });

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


