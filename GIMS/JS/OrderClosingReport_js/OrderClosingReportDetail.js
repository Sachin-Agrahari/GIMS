var URL = "OrderClosingReportDetails.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var RefreshGrid = 0;
$(document).ready(function () {

    $('#DivBuyer').hover(function () {
        //$('#DDL_Buyer').slideDown();
        $('#DDL_Buyer').stop(true, false).slideDown();
    },
   function () {
       $('#DDL_Buyer').stop(true, false).slideUp();
       if (CheckHoverBuyerEvent == 1) {
           CheckHoverBuyerEvent = 0;
           BindBrand();
           GetKeyNos();
       }
   });
    $('#DivPremises').hover(function () {
        $('#DDL_Premise').stop(true, false).slideDown();
    },
   function () {
       $('#DDL_Premise').stop(true, false).slideUp();
       if (CheckHoverPremisesEvent == 1) {
           $("#TxtKeyNo").val('');
           $('#DDLKey_Number').find('option').remove();

           CheckHoverPremisesEvent = 0;
           BindBuyer();
       }
   });
    $('#DDLBrand').change(function () {
        $("#TxtKeyNo").val('');
        $('#DDLKey_Number').find('option').remove();

        BindStyle();
        GetKeyNos();


    });
    $('#DDLStyle').change(function () {
        $("#TxtKeyNo").val('');
        $('#DDLKey_Number').find('option').remove();
        BindKey_Number();
        GetKeyNos();
    });
    $("#DDLKey_Number").change(function () {
        var SelKeyText = $("#DDLKey_Number option:selected").text();
        $("#TxtKeyNo").val(SelKeyText);
        var SelKeyNo = $("#DDLKey_Number option:selected").val();
        BindReport(SelKeyNo);
    });
    $("#TxtKeyNo").keypress(function (e) {
        var key = e.which;
        if (key == 13) {
            var SelKeyText = $("#TxtKeyNo").val();
            BindReport(SelKeyText);

            return false;

        }
    });
    $("#Txt_DateFrom").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-20");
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
    });
    $("#Txt_DateTo").change(function () {
        BindBuyer();
    });
    $("#BuyerSelAll").change(function () {
        CheckedAllBuyer();
    });
    $('input[type=radio][name=BuyerMerchat]').change(function () {
        BindBuyer();
        GetKeyNos();
    });
    $('input[type=radio][name=DelExfactory]').change(function () {
        BindBuyer();
        GetKeyNos();
    });

    BindBuyer();
    GetKeyNos();

    $("#BtnExecute").click(function () {
        GetKeyNos();
        return false;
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

});
function OnLoadCallEditMethod(Compcode, UserGroupPremises, UserProfile, LoginName) {
    $("#DDL_Premise").hide();
    $("#DDL_Buyer").hide();
    $("#HCompcode").val(Compcode);
    $("#HGroupCompcode").val(UserGroupPremises);
    $("#HUserProfile").val(UserProfile);
    $("#HLoginName").val(LoginName);
    BindPremises(Compcode);
}

function BindPremises(Compcode) {

    $('#DDLPremises').find('label').remove();
    $('#DDLPremises').find('#RBS').remove();
    var UserGroupPremises = $("#HGroupCompcode").val();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { GroupPremises: JSON.stringify(UserGroupPremises) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                if (this.Compcode == Compcode)
                    $('#DDLPremises').append($("<label><input type='checkbox' id='ChkPremises' checked='checked'  class='cPremises' name='Premises' value=" + this.Id + " onchange='GetAllPremisesText();' />&nbsp;&nbsp;" + this.PREMISES + "</label><br id='RBP'</br>"));
                else
                    $('#DDLPremises').append($("<label><input type='checkbox' id='ChkPremises' class='cPremises' name='Premises' value=" + this.Id + " onchange='GetAllPremisesText();' />&nbsp;&nbsp;" + this.PREMISES + "</label><br id='RBP'</br>"));


            });

            GetAllPremisesText();

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBuyer() {
    $("#TxtBuyer").val('');
    $('#TxtBuyer').prop('title', '');

    $('#DDLBuyer').find('label').remove();
    $('#DDLBuyer').find('#RBB').remove();
    var UserGroupPremises = $("#HGroupCompcode").val();

    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $('input[name=BuyerMerchat]:checked').val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $('input[name=DelExfactory]:checked').val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var JProdPremises = $("#TxtPremises").val();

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
            $.each(response.d, function () {
                $('#DDLBuyer').append($("<label><input type='checkbox' id='ChkBuyer'  class='cBuyer' name='Buyer' value=" + this.Id + "  onchange='GetAllBuyerText();'/>&nbsp;&nbsp;" + this.Buyer + "</label><br id='RBB'</br>"));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBrand() {

    $('#DDLBrand').find('option').remove();

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();

    var JProdPremises = $("#TxtPremises").val();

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
            $('#DDLBrand').append($("<option></option>").attr("value", 0).text("-Select-"));
            $.each(response.d, function () {
                $('#DDLBrand').append($("<option></option>").attr("value", this.Id).text(this.Brand));


            });

            GetAllPremisesText();

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle() {

    $('#DDLStyle').find('option').remove();

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();
    var SelBrand = $("#DDLBrand option:selected").val();
    var JProdPremises = $("#TxtPremises").val();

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
            $('#DDLStyle').append($("<option></option>").attr("value", 0).text("-Select-"));
            $.each(response.d, function () {
                $('#DDLStyle').append($("<option></option>").attr("value", this.Id).text(this.STYLENO));


            });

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
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();
    var SelBrand = $("#DDLBrand option:selected").val();
    var SelStyle = $("#DDLStyle option:selected").text();

    var JProdPremises = $("#TxtPremises").val();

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
            $('#DDLKey_Number').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLKey_Number').append($("<option></option>").attr("value", this.IdKey_Number).text(this.Key_Number));


            });

            //  GetAllPremisesText();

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
    var JProdPremises = $("#TxtPremises").val();
    var JFromDate = $("#Txt_DateFrom").val();
    var JTodate = $("#Txt_DateTo").val();
    $('#print-area-2').empty();
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        async: false,

        data: {
            KeyNumber: JSON.stringify(SelKeyNo), ProdPremises: JSON.stringify(JProdPremises)
            , FromDate: JSON.stringify(JFromDate)
            , Todate: JSON.stringify(JTodate)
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
    var SelPremises = $("#TxtPremises").val();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();
    var SelBrand = $("#DDLBrand option:selected").text();
    var SelStyle = $("#DDLStyle option:selected").text();
    var KeyNo = $("#TxtKeyNo").val();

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

            if (response.d != "")
                BindReport(response.d);
            else
                alert("No record found !")

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}