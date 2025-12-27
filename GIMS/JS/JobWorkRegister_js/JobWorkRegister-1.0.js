var URL = "JobWorkRegister.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var RefreshGrid = 0;

var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {

    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");

    });
    $('#DDLPremises').on('select', function (event) {
        BindBuyer();
        BindRefNo();
    });

    $("#DDLBuyer").on('select', function (event) {
        //   BindBrand();
        setTimeout(function () {
            BindStyle();
        }, 500);

        BindRefNo();


    });

    $("#DDLBrand").on('select', function (event) {
        BindStyle();
    });

    $("#DDLStyle").on('select', function (event) {
        BindKey_Number();
        BindRefNo();
        //  GetKeyNos();
    });

    $("#DDLStyle input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#DDLStyle").jqxComboBox('val', '');
        }
    });

    $("#DDLKey_Number").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;

            if (item) {

                //     BindReport(item.value);
                BindRefNo();

                //var JOrderReport = $('input[name=OrderReport]:checked').val();
                //if (JOrderReport == 1) {
                //    BindRefNo();
                //    BindOrderReportSummery(item.value)
                //}
            }
        }
    });
    $("#DDLRefNo input").keyup(function (e) {
        if ($(this).val().trim() == '') {
            $("#DDLRefNo").jqxComboBox('val', '');
            //BindReport('');
        }
    });

    $("#Txt_DateFrom").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-60");
    $("#Txt_DateTo").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $("#PremisesSelAll").change(function () {
        CheckedAllPremises();
    });
    $("#DDLShippedStatus").change(function () {
        BindBuyer();
    });
    $("#Txt_DateFrom").change(function () {
        BindBuyer();
        BindRefNo();
    });
    $("#Txt_DateTo").change(function () {
        BindBuyer();
        BindRefNo();
    });
    $("#BuyerSelAll").change(function () {
        CheckedAllBuyer();
    });
    $('input[type=radio][name=BuyerMerchat]').change(function () {
        BindBuyer();
        BindReport('');
        //GetKeyNos();
    });
    $('input[type=radio][name=DelExfactory]').change(function () {
        BindBuyer();
        BindReport('');
        // GetKeyNos();
    });

    BindBuyer();
    BindReport('');
    BindRefNo();

    //GetKeyNos();

    $("#BtnExecute").click(function () {
        // var KeyNo = "";
        // if ($("#DDLKey_Number").jqxComboBox('getSelectedItem') != null)
        //    KeyNo = $("#DDLKey_Number").jqxComboBox('getSelectedItem').label;

        // if (KeyNo == '') {
        //    GetKeyNos();
        // }
        //    else {
        BindReport('');
        //}
        return false;
    });

    $('input[type=radio][name=OrderReport]').change(function () {

        GetKeyNos();




    });
    $("#TxtStyleNo").keypress(function (e) {

        var key = e.which;
        if (key == 13) {
            if ($(this).val() == '') {
                GetKeyNos();
            }
            else {

                GetKeyNoByStyle();
            }

            return false;

        }
    });
    var JOrderReport = $('input[name=OrderReport]:checked').val();
    if (JOrderReport == 1) {
        $("#BtnEdit").show();
    } else {
        $("#BtnEdit").hide();
    }

    $("#BtnEdit").click(function () {


        $("#DivEditOrderReport").dialog({
            width: 840,
            height: 380,
            resizable: false,
            modal: true,
            autoOpen: false,
            position: ['center', 'center'],
            title: 'Order Report Summary'

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

        $('#DivEditOrderReport').dialog('open');
        $('#DivEditOrderReport').parent().appendTo($("form:first"))
        return false;

    })
    $("#BtnSave").click(function () {
        InsertDataOrderReport();
    })
});
function OnLoadCallEditMethod(Compcode, UserGroupPremises, UserProfile, LoginName, Factory) {
    $("#DDL_Premise").hide();
    $("#DDL_Buyer").hide();
    $("#HCompcode").val(Compcode);
    $("#HGroupCompcode").val(UserGroupPremises);
    $("#HUserProfile").val(UserProfile);
    $("#HLoginName").val(LoginName);
    $("#HPremisesId").val(Factory);

    BindPremises(Compcode);

    $("#DDLBrand").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Brand ...' });
    $("#DDLStyle").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Style ...' });
    $("#DDLKey_Number").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Key Number ...' });
    $("#DDLRefNo").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Ref # ...' });

}
function BindPremises(Compcode) {

    // $('#DDLPremises').find('label').remove();
    //  $('#DDLPremises').find('#RBS').remove();
    var UserGroupPremises = $("#HGroupCompcode").val();
    var LoginName = $("#HLoginName").val();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { GroupPremises: JSON.stringify(UserGroupPremises), LoginName: JSON.stringify(LoginName) },
        dataType: "json",
        success: function (response) {
            var Factory = $("#HPremisesId").val();
            var sou = response.d;

            $("#DDLPremises").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "PREMISES", valueMember: "Compcode", checkboxes: true, width: 100, height: 25, placeHolder: 'Company ...', searchMode: 'containsignorecase', autoComplete: true });
            // $("#DDLPremises").jqxComboBox('checkItem', Factory);

            $("#DDLPremises").jqxComboBox('checkAll');
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBuyer() {

    var UserGroupPremises = $("#HGroupCompcode").val();

    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $('input[name=BuyerMerchat]:checked').val();
    var SelPremises = GetSelectedItemfromDropDown('DDLPremises', 0);
    // var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $('input[name=DelExfactory]:checked').val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindBuyerMerchant",
        contentType: "application/json; charset=utf-8",
        async: false,

        data: {
            UserProfile: JSON.stringify(UserProfile), BuyerMer: JSON.stringify(BuyerMerchat)
            , SelPremises: JSON.stringify(SelPremises), DateFrom: JSON.stringify(Fromdate), DateTo: JSON.stringify(Todate)
            , DateFilter: JSON.stringify(Datetype), ShippedStatus: JSON.stringify(shippedStatus), Compcode: JSON.stringify(Compcode)
            , Login: JSON.stringify(LoginName), ProdPremises: JSON.stringify(JProdPremises)
        },
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            $("#DDLBuyer").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "Buyer", valueMember: "Id", checkboxes: true, width: 120, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBrand() {

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetSelectedItemfromDropDown('DDLPremises', 0);
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();
    var Buyers = GetSelectedItemfromDropDown('DDLBuyer', 0);
    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindBrand",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat)
            , SelDates: JSON.stringify(Datetype), AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers), ProdPremises: JSON.stringify(JProdPremises)
        },
        dataType: "json",
        success: function (response) {
            var sou = response.d;
            $("#DDLBrand").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "Brand", valueMember: "Id", width: 120, height: 25, placeHolder: 'Brand ...', searchMode: 'containsignorecase', autoComplete: true });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle() {

    // $('#DDLStyle').find('option').remove();

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetSelectedItemfromDropDown('DDLPremises', 0);
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();
    var Buyers = GetSelectedItemfromDropDown('DDLBuyer', 0);

    var SelBrand = 0;//$("#DDLBrand").jqxComboBox('val');
    //var SelBrand = $("#DDLBrand option:selected").val();
    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindStyle",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat), SelDates: JSON.stringify(Datetype)
            , AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers), Brand: JSON.stringify(SelBrand), ProdPremises: JSON.stringify(JProdPremises)
        },
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            $("#DDLStyle").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "STYLENO", valueMember: "Id", width: 120, height: 25, placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true });


            //$('#DDLStyle').append($("<option></option>").attr("value", 0).text("-Select-"));
            //$.each(response.d, function () {
            //    $('#DDLStyle').append($("<option></option>").attr("value", this.Id).text(this.STYLENO));


            //});

            //  GetAllPremisesText();

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKey_Number() {

    $('#DDLKey_Number').find('option').remove();

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetSelectedItemfromDropDown('DDLPremises', 0);

    //var SelPremises = GetAllPremisesID();

    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetSelectedItemfromDropDown('DDLBuyer', 0);

    //var Buyers = GetAllBuyerID();
    var SelBrand = 0;//$("#DDLBrand").jqxComboBox('val');
    //   var SelStyle = $("#DDLStyle").jqxComboBox('val');

    var SelStyle = $("#DDLStyle").jqxComboBox('val');

    //var SelStyle = "";
    //if ($("#DDLStyle").jqxComboBox('getSelectedItem') != null)
    //    SelStyle = $("#DDLStyle").jqxComboBox('getSelectedItem').label;


    //  var SelBrand = $("#DDLBrand option:selected").val();
    //  var SelStyle = $("#DDLStyle option:selected").text();

    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindKeyNumber",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat)
            , SelDates: JSON.stringify(Datetype), AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers)
            , Brand: JSON.stringify(SelBrand), style: JSON.stringify(SelStyle), ProdPremises: JSON.stringify(JProdPremises)
        },
        dataType: "json",
        success: function (response) {

            var sou = response.d;
            $("#DDLKey_Number").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "IdKey_Number", valueMember: "IdKey_Number", width: 120, height: 25, placeHolder: 'Key number ...', searchMode: 'containsignorecase', autoComplete: true });


            //$('#DDLKey_Number').append($("<option></option>").attr("value", "0").text("-Select-"));
            //$.each(response.d, function () {
            //    $('#DDLKey_Number').append($("<option></option>").attr("value", this.IdKey_Number).text(this.Key_Number));


            //});

            //  GetAllPremisesText();

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindRefNo() {

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetSelectedItemfromDropDown('DDLPremises', 0);

    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();
    var Buyers = GetSelectedItemfromDropDown('DDLBuyer', 0);
    var SelBrand = 0;
    var SelStyle = "";

   // if ($("#DDLStyle").jqxComboBox('getSelectedItem') != null)
       // SelStyle = $("#DDLStyle").jqxComboBox('getSelectedItem').label;

    var SelStyle = $("#DDLStyle").jqxComboBox('val');
    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);
    var Key_Number = $("#DDLKey_Number").jqxComboBox('val');

    var Company = "";


    $.ajax(
    {

        type: "GET",
        url: URL + "/BindRefNo",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat)
            , SelDates: JSON.stringify(Datetype), AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers)
            , Brand: JSON.stringify(SelBrand), style: JSON.stringify(SelStyle), ProdPremises: JSON.stringify(JProdPremises)
            , Company: JSON.stringify(Company), Key_Number: JSON.stringify(Key_Number)
        },
        dataType: "json",
        success: function (response) {
            var sou = response.d;
            $("#DDLRefNo").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "Ref_No", valueMember: "Ref_No", width: 120, height: 25, placeHolder: 'Ref # ...', searchMode: 'containsignorecase', autoComplete: true });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetAllPremisesID() {
    var AllPremises = "";
    $('.cPremises:checked').each(function () {
        AllPremises += $(this).val().trim() + ',';
    });
    return AllPremises;
}
function GetAllPremisesText() {
    CheckHoverPremisesEvent = 1;
    var text = "";

    var CheckedPremises = $(".cPremises:checked").length;
    var AllPremises = $(".cPremises").length;

    if (AllPremises == CheckedPremises) {
        $("#PremisesSelAll").prop("checked", true);
    }
    else {
        $("#PremisesSelAll").prop("checked", false);
    }
    $('.cPremises:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });

    $("#TxtPremises").val(text);
    $('#TxtPremises').prop('title', text);
    $('#ImgPremises').prop('title', text);


}
function CheckedAllPremises() {
    CheckHoverPremisesEvent = 1;
    var text = "";
    var AllPLength = $(".cPremises").length;
    for (var i = 0; i < AllPLength; i++) {

        if ($('#PremisesSelAll').is(':checked'))
            $('.cPremises').prop('checked', true);
        else
            $('.cPremises').prop('checked', false);
    }
    $('.cPremises:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';

    });
    $("#TxtPremises").val(text);
    $('#TxtPremises').prop('title', text);
    $('#ImgPremises').prop('title', text);


}
function GetAllBuyerID() {
    var AllBuyer = "";
    $('.cBuyer:checked').each(function () {
        AllBuyer += $(this).val().trim() + ',';
    });
    return AllBuyer;
}
function GetAllBuyerText() {
    CheckHoverBuyerEvent = 1;
    var text = "";

    var CheckedBuyer = $(".cBuyer:checked").length;
    var AllBuyer = $(".cBuyer").length;

    if (AllBuyer == CheckedBuyer) {
        $("#BuyerSelAll").prop("checked", true);
    }
    else {
        $("#BuyerSelAll").prop("checked", false);
    }


    $('.cBuyer:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';

    });

    $("#TxtBuyer").val(text);
    $('#TxtBuyer').prop('title', text);
    $('#ImgBuyer').prop('title', text);


}
function CheckedAllBuyer() {
    CheckHoverBuyerEvent = 1;
    var text = "";
    var AllPLength = $(".cBuyer").length;
    for (var i = 0; i < AllPLength; i++) {

        if ($('#BuyerSelAll').is(':checked'))
            $('.cBuyer').prop('checked', true);
        else
            $('.cBuyer').prop('checked', false);
    }
    $('.cBuyer:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';

    });
    $("#TxtBuyer").val(text);
    $('#TxtBuyer').prop('title', text);
    $('#ImgBuyer').prop('title', text);


}
function BindReport(SelKeyNo) {
    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetSelectedItemfromDropDown('DDLPremises', 0);

    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();
    var Buyers = GetSelectedItemfromDropDown('DDLBuyer', 0);
    var SelBrand = 0;
    var SelStyle = "";

    var SelStyle = $("#DDLStyle").jqxComboBox('val');

    //if ($("#DDLStyle").jqxComboBox('getSelectedItem') != null)
    //    SelStyle = $("#DDLStyle").jqxComboBox('getSelectedItem').label;

    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);
    var RefNO = $("#DDLRefNo").jqxComboBox('val');
    var SelKeyNo = $("#DDLKey_Number").jqxComboBox('val');

    var Company = "";


    $('#print-area-2').empty();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindReportSummary",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat)
            , SelDates: JSON.stringify(Datetype), AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers)
            , Brand: JSON.stringify(SelBrand), style: JSON.stringify(SelStyle), ProdPremises: JSON.stringify(JProdPremises)
            , Company: JSON.stringify(Company), KeyNumber: JSON.stringify(SelKeyNo), RefNO: JSON.stringify(RefNO)
        },
        dataType: "json",
        success: function (response) {
            $('#print-area-2').append(response.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function GetKeyNos() {

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetSelectedItemfromDropDown('DDLPremises', 1);
    //  var SelPremises = $("#TxtPremises").val();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetSelectedItemfromDropDown('DDLBuyer', 0);
    // var Buyers = GetAllBuyerID();
    var SelBrand = $("#DDLBrand").jqxComboBox('val');
    //   var SelBrand = $("#DDLBrand option:selected").text();

    var SelStyle = "";
    if ($("#DDLStyle").jqxComboBox('getSelectedItem') != null)
        SelStyle = $("#DDLStyle").jqxComboBox('getSelectedItem').label;

    //  var SelStyle = $("#DDLStyle option:selected").text();
    var KeyNo = "";
    if ($("#DDLKey_Number").jqxComboBox('getSelectedItem') != null)
        KeyNo = $("#DDLKey_Number").jqxComboBox('getSelectedItem').label;

    // var KeyNo = $("#TxtKeyNo").val();

    $.ajax(
    {

        type: "GET",
        url: URL + "/GetKeyNumber",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat), SelDates: JSON.stringify(Datetype)
            , AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers), Brand: JSON.stringify(SelBrand), style: JSON.stringify(SelStyle), Key_number: JSON.stringify(KeyNo)

        },
        dataType: "json",
        success: function (response) {

            BindReport(response.d);
            var JOrderReport = $('input[name=OrderReport]:checked').val();
            if (JOrderReport == 1) {
                BindOrderReportSummery(response.d)
            }


            //   alert(response.d);


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetKeyNoByStyle() {
    var StyleNo = $("#TxtStyleNo").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetKeyNoStyleWise",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { StyleNo: JSON.stringify(StyleNo) },
        dataType: "json",
        success: function (response) {
            var JOrderReport = $('input[name=OrderReport]:checked').val();

            if (response.d != "")
                BindReport(response.d);
            if (JOrderReport == 1) {
                BindOrderReportSummery(response.d)
            }

            else
                alert("No record found !")

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function CheckOrderReport(thisID) {

    var Thisvalue = $(thisID).val();
    if (Thisvalue == 1) {
        $("#BtnEdit").show();
    } else {
        $("#BtnEdit").hide();
    }

}
function BindOrderReportSummery(SelKeyNo) {

    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);

    // var JProdPremises = $("#TxtPremises").val();


    $('#OrderReportSummery').jqGrid('GridUnload')
    $("#OrderReportSummery").jqGrid({
        url: URL + "/OrderReportSummaryEdit",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: SelKeyNo, ProdPremises: JProdPremises },
        colNames: ['<label class="headerGrid">Premises</label>', '<label class="headerGrid">Style No</label>', '<label class="headerGrid">Key Number</label>'
            , '<label class="headerGridtxt">Fresh (First)</label>', '<label class="headerGridtxt">Fresh (Second)</label>', 'Reject'
            , '<label class="headerGridtxt">P/C Reject</label>', '<label class="headerGrid">Top /Sample</label>', 'Other', 'Short', 'Remarks'],
        colModel: [

                    { name: 'Premises', index: 'Premises', align: 'left', width: 100 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 100 },
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                    { name: 'Fresh_First', index: 'Fresh_First', align: 'center', width: 100, formatter: txtFresh_First },
                    { name: 'Fresh_Second', index: 'Fresh_Second', align: 'center', width: 100, formatter: txtFresh_Second },
                    { name: 'Reject', index: 'Reject', align: 'center', width: 100, formatter: txtReject },
                    { name: 'PCS_Reject', index: 'PCS_Reject', align: 'center', width: 100, formatter: txtPCS_Reject },
                    { name: 'Top_Sample', index: 'Top_Sample', align: 'center', width: 100, formatter: txtTop_Sample },
                    { name: 'Others', index: 'Others', align: 'center', width: 100, formatter: txtOthers },
                    { name: 'Short', index: 'Short', align: 'center', width: 100, formatter: txtShort },
                    { name: 'Remarks', index: 'Remarks', align: 'center', width: 100, formatter: Remarks },


        ],

        height: 250,
        pager: '#Pagging',
        height: 240,
        width: 800,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 200, 500, 1000, 10000],
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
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

        },
        loadComplete: function (data) {


        },
    });

}
function txtFresh_First(cellvalue, options, rowObject) {


    return ' <input type="text" value="' + cellvalue + '" style="" id="txtFresh_First-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtFresh_Second(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtFresh_Second-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtReject(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtReject-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtPCS_Reject(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtPCS_Reject-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtTop_Sample(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtTop_Sample-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtOthers(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtOthers-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function txtShort(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="" id="txtShort-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
}
function Remarks(cellvalue, options, rowObject) {

    return ' <input type="text" value="' + cellvalue + '" style="width:60px;font-size:10px" id="Remarks-' + options.rowId + '" class="txtgrid"   />';
}
function GetGridData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#OrderReportSummery").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;


        GridJdata[Arrindex] = {

            "Key_Number": $('#OrderReportSummery').jqGrid('getCell', CurrRow, 'Key_Number')
            , "Premises": $('#OrderReportSummery').jqGrid('getCell', CurrRow, 'Premises')
            , "Fresh_First": ($('#txtFresh_First-' + CurrRow).val() == "" ? "0" : $('#txtFresh_First-' + CurrRow).val())
            , "Fresh_Second": ($('#txtFresh_Second-' + CurrRow).val() == "" ? "0" : $('#txtFresh_Second-' + CurrRow).val())
            , "Reject": ($('#txtReject-' + CurrRow).val() == "" ? "0" : $('#txtReject-' + CurrRow).val())
            , "PCS_Reject": ($('#txtPCS_Reject-' + CurrRow).val() == "" ? "0" : $('#txtPCS_Reject-' + CurrRow).val())
            , "Top_Sample": ($('#txtTop_Sample-' + CurrRow).val() == "" ? "0" : $('#txtTop_Sample-' + CurrRow).val())
            , "Others": ($('#txtOthers-' + CurrRow).val() == "" ? "0" : $('#txtOthers-' + CurrRow).val())
            , "Short": ($('#txtShort-' + CurrRow).val() == "" ? "0" : $('#txtShort-' + CurrRow).val())
            , "Remarks": $('#Remarks-' + CurrRow).val()

        }
        Arrindex += 1;

    }
    return GridJdata;

}
function InsertDataOrderReport() {

    var GridJdata = GetGridData();

    $.ajax({
        type: 'POST',
        url: URL + "/InsertData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert("Record saved Sucessfully !");

            } else {
                alert('Some Error Occured, Please Try Again.');

            }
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
function GetSelectedItemfromDropDown(Dropdown, RetType) {
    var items = $("#" + Dropdown).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    var checkedText = "";
    $.each(items, function (index) {
        checkedItems += this.value + ", ";
        checkedText += this.label + ", ";
    });

    $("#" + Dropdown).attr('title', checkedText);
    var RetValue = '';
    if (RetType == 0) {
        RetValue = checkedItems;
    }
    else {
        RetValue = checkedText;
    }
    return RetValue;

}
function OpenPopup(Key_number, Buyer, Department, ItemDesc) {

    var url = "../ProductionDetails_IE/DefaultPopup.aspx?UserControlID=0&Key_Number=" + Key_number + "&Department=" + Department + "&IE=1&Buyer=" + Buyer + "&ItemDesc=" + ItemDesc + "&detail=1";
    window.open(url, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;
}
function OpenStylePopUp(Key_number, Buyer, Style, ItemDesc, Ref_NO) {
    $('#LblStyle').text(Style);

    $("#DvStyleWisepopup").data('Key_number', Key_number);
    $("#DvStyleWisepopup").data('Ref_NO', Ref_NO);

    $("#DvStyleWisepopup").dialog({
        width: 200,
        height: 200,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        title: 'Style Detail'

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");


}
function ExportExcel(MatType, Type) {
    var Key_number = $("#DvStyleWisepopup").data('Key_number');
    var Ref_NO = $("#DvStyleWisepopup").data('Ref_NO');

    $.ajax(
   {

       type: "GET",
       url: URL + "/ExportData",
       contentType: "application/json; charset=utf-8",
       async: false,

       data: {
           Key_number: JSON.stringify(Key_number), MatType: JSON.stringify(MatType), Type: JSON.stringify(Type), Ref_NO: JSON.stringify(Ref_NO)
       },
       dataType: "json",
       success: function (response) {
           var sou = response.d;
           //  $('#DvExcel').append(sou);
           // var html = $("#DvExcel").html();
           window.open('data:application/vnd.ms-excel,' + escape(sou));

       },
       failure: function (errMsg) {
           $('#errorMessage').text(errMsg);
       }
   });

}