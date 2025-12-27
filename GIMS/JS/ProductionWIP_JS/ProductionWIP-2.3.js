var URL = "ProductionWIP.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var CheckHoverStyleEvent = 0;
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

    //$("#DDLPremises").change(function () {
    //    $("#TxtPremises").val($(this).find('option:selected').text());
    //    BindBuyer();
    //    BindBrand();
    //    J("#BtnExecute").removeClass();
    //    J("#BtnExecute").addClass('HighLightBtn');

    //    //  BindReport("");
    //});


    $('#DivBuyer').hover(function () {
        //$('#DDL_Buyer').slideDown();
        $('#DDL_Buyer').stop(true, false).slideDown();
    },
       function () {
           $('#DDL_Buyer').stop(true, false).slideUp();
           if (CheckHoverBuyerEvent == 1) {
               CheckHoverBuyerEvent = 0;
               BindMerchant();
               BindBrand();
               // BindReport("");
               BindStyle();
               $("#TxtKeyNo").val('');
               $("#TxtStyle").val('');

               $("#DDLKey_Number").val(0).find('option:selected');
               // $("#DDLStyle").val(0).find('option:selected');
               $("#DDLMerchant").val(0).find('option:selected');
               $("#DDLBrand").val(0).find('option:selected');


               J("#BtnExecute").removeClass();
               J("#BtnExecute").addClass('HighLightBtn');

           }
       });


    $('#DivPremises').hover(function () {
        $('#DDL_Premise').stop(true, false).slideDown();
    },
      function () {
          $('#DDL_Premise').stop(true, false).slideUp();
          J("#BtnExecute").removeClass();
          J("#BtnExecute").addClass('HighLightBtn');
          if (CheckHoverPremisesEvent == 1) {
              $("#TxtKeyNo").val('');
              $('#DDLKey_Number').val(0).find('option:selected');

              CheckHoverPremisesEvent = 0;
              BindBuyer();
          }
      });
    $("#BtnExecute").click(function () {
        J("#BtnExecute").removeClass();
        J("#BtnExecute").addClass('btn');

        var KeyNo = $("#TxtKeyNo").val();
        BindReport(KeyNo);
        //GetKeyNos();
        //return false;
    });

    $('#DDLBrand').change(function () {
        $("#BtnExecute").removeClass();
        $("#BtnExecute").addClass('HighLightBtn');

        //   $("#TxtKeyNo").val('');
        //  $('#DDLKey_Number').find('option').remove();

        BindStyle();
        // BindReport("");
    });

    $('#DDLStyle').change(function () {
        $("#BtnExecute").removeClass();
        $("#BtnExecute").addClass('HighLightBtn');

        $("#TxtStyleNo").val($(this).find('option:selected').text());

        $("#TxtKeyNo").val('');
        $('#DDLKey_Number').find('option').remove();
        BindKey_Number();
        //  BindReport("");
    });

    $("#DDLKey_Number").change(function () {
        J("#BtnExecute").removeClass();
        J("#BtnExecute").addClass('HighLightBtn');

        var SelKeyText = $("#DDLKey_Number option:selected").text();
        $("#TxtKeyNo").val(SelKeyText);
        var SelKeyNo = $("#DDLKey_Number option:selected").val();
        //  //BindReport(SelKeyNo);
        //var JOrderReport = $('input[name=OrderReport]:checked').val();
        //if (JOrderReport == 1) {
        //    BindOrderReportSummery(SelKeyNo)
        //}
    });

    $("#TxtKeyNo").keypress(function (e) {
        //var key = e.which;
        //if (key == 13) {
        //    var SelKeyText = $("#TxtKeyNo").val();

        //    BindReport(SelKeyText);
        //    var JOrderReport = $('input[name=OrderReport]:checked').val();
        //    if (JOrderReport == 1) {
        //        OrderReportSummery(SelKeyText)
        //    }

        //    return false;

        //}
    });
    $("#Txt_DateFrom").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#Txt_DateTo").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#PremisesSelAll").change(function () {
        CheckedAllPremises();
    });

    $("#DDLShippedStatus").change(function () {
        if ($(this).find('option:selected').val() == 0 || $(this).find('option:selected').val() == 6) {
            $("#Txt_DateFrom").datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");


            $("#LblasOn").show();
            $("#Txt_DateTo").hide();

            $("#LblExDate").hide();
            $("#LblDelDate").hide();
        }

        else {
            $("#Txt_DateFrom").datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "-20");

            $("#LblasOn").hide();
            $("#LblExDate").show();
            $("#LblDelDate").show();
            $("#Txt_DateTo").show();
          
        }

        //if ($(this).find('option:selected').val() == 4) {
        //    $("#LblDelDate").text("From ExFact Date");
        //    $("#LblExDate").text("To Date");
        //}
        //else {
        //    $("#LblDelDate").text("From Date");
        //    $("#LblExDate").text("To Date");
        //}

        J("#BtnExecute").removeClass();
        J("#BtnExecute").addClass('HighLightBtn');
        BindBuyer();
    });
    $("#Txt_DateFrom").change(function () {

        var ReportType = $("#HReportType").val();
        if (ReportType == "0") {
            J("#BtnExecute").removeClass();
            J("#BtnExecute").addClass('HighLightBtn');

            BindBuyer();
        }
    });
    $("#Txt_DateTo").change(function () {
        var ReportType = $("#HReportType").val();
        if (ReportType == "0") {
            J("#BtnExecute").removeClass();
            J("#BtnExecute").addClass('HighLightBtn');
            BindBuyer();
        }
    });
    $("#BuyerSelAll").change(function () {
        J("#BtnExecute").removeClass();
        J("#BtnExecute").addClass('HighLightBtn');

        CheckedAllBuyer();
    });
    $('input[type=radio][name=BuyerMerchat]').change(function () {
        J("#BtnExecute").removeClass();
        J("#BtnExecute").addClass('HighLightBtn');

        BindBuyer();
        // BindReport("");
    });
    $('input[type=radio][name=DelExfactory]').change(function () {
        J("#BtnExecute").removeClass();
        J("#BtnExecute").addClass('HighLightBtn');
        BindBuyer();
        //  BindReport("");
    });

    BindBuyer();
    BindReport("");

    //  BindBuyer();

    //GetKeyNos();

    $("#BtnExport").click(function () {
        //var Pr = $('#DvPrint').append();

        window.open('data:application/vnd.ms-excel;filename=WIP; ,' + encodeURIComponent($('#DvPrint').html()));

    });

    $('input[type=radio][name=OrderReport]').change(function () {
        //    GetKeyNos();
        BindReport("");
    });
    $("#TxtStyleNo").keypress(function (e) {
        // BindReport("");
        //var key = e.which;
        //if (key == 13) {
        //    if ($(this).val() == '') {
        //        //GetKeyNos();
        //        BindReport("");
        //    }
        //    else {

        //        GetKeyNoByStyle();
        //    }

        //    return false;

        //}
    });
    $("#BtnSave").click(function () {
        InsertDataOrderReport();
    })
    $("#btnPrint").click(function () {
        printpage();
    });

    $("#DDLMerchant").change(function () {
        J("#BtnExecute").removeClass();
        J("#BtnExecute").addClass('HighLightBtn');
    });


    $('#DivStyle').hover(function () {
        //$('#DDL_Buyer').slideDown();
        $('#DDL_Style').stop(true, false).slideDown();
    },
     function () {
         $('#DDL_Style').stop(true, false).slideUp();
         if (CheckHoverStyleEvent == 1) {
             CheckHoverStyleEvent = 0;
             // BindMerchant();
             //  BindBrand();
             //  BindStyle();
             $("#TxtKeyNo").val('');
             // $("#TxtStyle").val('');
             BindKey_Number();

             $("#DDLKey_Number").val(0).find('option:selected');

             J("#BtnExecute").removeClass();
             J("#BtnExecute").addClass('HighLightBtn');

         }
     });
});


function OnLoadCallEditMethod(Compcode, UserGroupPremises, UserProfile, LoginName, ReportType) {
    $("#DDL_Premise").hide();
    $("#DDL_Buyer").hide();
    $("#HCompcode").val(Compcode);
    $("#HGroupCompcode").val(UserGroupPremises);
    $("#HUserProfile").val(UserProfile);
    $("#HLoginName").val(LoginName);

    $("#HReportType").val(ReportType);


    $("#LblasOn").show();
    $("#Txt_DateTo").hide();

    $("#LblExDate").hide();
    $("#LblDelDate").hide();

    BindPremises(Compcode);

    if (ReportType == "0" || ReportType == "2") {
        $(".RptType").show();
        $("#lblRptHead").text("Production WIP Report");
    }
    else {
        $(".RptType").hide();
        $("#Txt_DateTo").show();
        $("#LblasOn").hide();
        $("#lblRptHead").text("Production Summary");
    }
    //$("#BtnExport").hide();
    if (ReportType == "2") {
        $("#lblPO").hide();
        $("#BtnExport").show();
    }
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
                    $('#DDLPremises').append($("<label><input type='checkbox' id='ChkPremises' checked='checked'  class='cPremises' name='Premises' value=" + this.Compcode + " onchange='GetAllPremisesText();' />&nbsp;&nbsp;" + this.PREMISES + "</label><br id='RBP'</br>"));
                else
                    $('#DDLPremises').append($("<label><input type='checkbox' id='ChkPremises' class='cPremises' name='Premises' value=" + this.Compcode + " onchange='GetAllPremisesText();' />&nbsp;&nbsp;" + this.PREMISES + "</label><br id='RBP'</br>"));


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


    var UserGroupPremises = $("#HGroupCompcode").val();

    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = 0;
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $('input[name=DelExfactory]:checked').val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var JProdPremises = $("#TxtPremises").val();
    var Buyers = GetAllBuyerID();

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
            , Login: JSON.stringify(LoginName), ProdPremises: JSON.stringify(JProdPremises), Buyers: JSON.stringify(Buyers)
        },
        dataType: "json",
        success: function (response) {
            $('#DDLBuyer').find('label').remove();
            $('#DDLBuyer').find('br').remove();

            $.each(response.d, function () {
                $('#DDLBuyer').append('<br/>');
                $('#DDLBuyer').append($("<label><input type='checkbox' id='ChkBuyer'  class='cBuyer' name='Buyer' value=" + this.Id + "  onchange='GetAllBuyerText();'/>&nbsp;&nbsp;" + this.Buyer + "</label>"));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindMerchant() {

    $('#DDLMerchant').find('option').remove();
    var UserGroupPremises = $("#HGroupCompcode").val();

    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = 1;
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $('input[name=DelExfactory]:checked').val();
    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();
    var JProdPremises = $("#TxtPremises").val();
    // var JProdPremises = $("#DDLPremises").find('option:selected').attr('title');
    var Buyers = GetAllBuyerID();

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
            , Login: JSON.stringify(LoginName), ProdPremises: JSON.stringify(JProdPremises), Buyers: JSON.stringify(Buyers)
        },
        dataType: "json",
        success: function (response) {
            $('#DDLMerchant').append($("<option></option>").attr("value", 0).text("-Select-"));
            $.each(response.d, function () {
                $('#DDLMerchant').append($("<option></option>").attr("value", this.Id).text(this.Buyer));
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
    var BuyerMerchat = 0;// $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();
    var Buyers = GetAllBuyerID();
    var JProdPremises = $("#TxtPremises").val();
    // var JProdPremises = $("#DDLPremises").find('option:selected').attr('title');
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

            //   GetAllPremisesText();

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
    var BuyerMerchat = 0;// $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();
    var SelBrand = $("#DDLBrand option:selected").val();
    var JProdPremises = $("#TxtPremises").val();

    //  var JProdPremises = $("#DDLPremises").find('option:selected').attr('title');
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

            $('#DDLStyle').find('label').remove();
            $('#DDLStyle').find('br').remove();

            $.each(response.d, function () {
                $('#DDLStyle').append('<br/>');
                $('#DDLStyle').append($("<label><input type='checkbox' id='ChkStyle'  class='cStyle' name='Style' value=" + this.Id + "  onchange='GetAllStyleText();'/>&nbsp;&nbsp;" + this.STYLENO + "</label>"));
            });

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
    var BuyerMerchat = 0;// $("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#Txt_DateTo").val();
    var Fromdate = $("#Txt_DateFrom").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();
    var SelBrand = $("#DDLBrand option:selected").val();
    var SelStyle = $("#HAllStyle").val();// $("#DDLStyle option:selected").val();

    var JProdPremises = $("#TxtPremises").val();
    //var JProdPremises = $("#DDLPremises").find('option:selected').attr('title');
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
function GetAllStyleText() {
    CheckHoverStyleEvent = 1;
    var text = "";

    var CheckedStyle = $(".cStyle:checked").length;
    var AllBuyer = $(".cStyle").length;

    if (AllBuyer == CheckedStyle) {
        $("#StyleSelAll").prop("checked", true);
    }
    else {
        $("#StyleSelAll").prop("checked", false);
    }

    var AllStyle = '';
    $('.cStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        AllStyle += $(this).val().trim() + ',';

    });

    $("#TxtStyle").val(text);
    $('#TxtStyle').prop('title', text);
    $('#DDLSt').prop('title', text);
    $("#HAllStyle").val(AllStyle);

}
function CheckedAllStyle() {
    CheckHoverStyleEvent = 1;
    var text = "";
    var AllPLength = $(".cBuyer").length;
    for (var i = 0; i < AllPLength; i++) {

        if ($('#StyleSelAll').is(':checked'))
            $('.cStyle').prop('checked', true);
        else
            $('.cStyle').prop('checked', false);
    }
    var AllStyle = '';
    $('.cStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        AllStyle += $(this).val().trim() + ',';
    });
    $("#TxtStyle").val(text);
    $('#TxtStyle').prop('title', text);
    $('#DDLSt').prop('title', text);
    $("#HAllStyle").val(AllStyle);

}

function BindReport(SelKeyNo) {

    var JProdPremises = $("#TxtPremises").val();
    var JFromDate = $("#Txt_DateFrom").val();
    var JTodate = $("#Txt_DateTo").val();
    var JOrderReport = $('input[name=OrderReport]:checked').val();

    var BuyerMerchat = 0;// $("input[name='BuyerMerchat']:checked").val();
    var Buyers = GetAllBuyerID();
    var Brand = $("#DDLBrand").find('option:selected').val();
    var Style = $("#HAllStyle").val();// $("#DDLStyle").find('option:selected').val();
    var Key_Number = '';

    if (SelKeyNo == '') {
        Key_Number = $("#DDLKey_Number").find('option:selected').val();
    }
    else {
        Key_Number = SelKeyNo;
    }

    //var Compcode = $("#DDLPremises").find('option:selected').attr('title');
    var Compcode = GetAllPremisesID();
    var shippedStatus = $("#DDLShippedStatus option:selected").val();
    var ChkpoWise = $("#ChkpoWise").prop("checked") == true ? 1 : 0;

    var ReportType = $("#HReportType").val();
    var BreakType = $("#ddlRportType option:selected").val();

    var ChkRateAvgWise = $("#ChkRateAvgWise").prop("checked") == true ? 1 : 0;

    var poSummary = $("#ChkpoSummary").prop("checked") == true ? 1 : 0;

    var ProdReport = $("#ChkProductionSummary").prop("checked") == true ? 1 : 0;

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            KeyNumber: JSON.stringify(Key_Number), ProdPremises: JSON.stringify(JProdPremises)
            , FromDate: JSON.stringify(JFromDate)
            , Todate: JSON.stringify(JTodate), OrderReport: JSON.stringify(JOrderReport)
            , Compcode: JSON.stringify(Compcode), BuyerMerchat: JSON.stringify(BuyerMerchat)
            , Buyers: JSON.stringify(Buyers), Brand: JSON.stringify(Brand), Style: JSON.stringify(Style), shippedStatus: JSON.stringify(shippedStatus)
            , PoWise: JSON.stringify(ChkpoWise), ReportType: JSON.stringify(ReportType), BreakType: JSON.stringify(BreakType)
            , ChkRateAvgWise: JSON.stringify(ChkRateAvgWise), poSummary: JSON.stringify(poSummary), ProdReport: JSON.stringify(ProdReport)
        },
        dataType: "json",
        success: function (response) {
            $('#print-area-2').empty();
            $('#DvPrint').empty();
            $('#print-area-2').append(response.d);
            $('#DvPrint').append(response.d);
            $('#TblMain').DataTable({
                "scrollY": "400px",
                "scrollX": true,
                "scrollCollapse": true,
                "paging": false,
                "bFilter": false,
                "bInfo": false,
                "ordering": false,
                "autoWidth": false,
            });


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
    var SelStyle = $("#HAllStyle").val();// $("#DDLStyle option:selected").text();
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
    var StyleNo = $("#TxtStyle").val();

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
function BindOrderReportSummery(SelKeyNo) {

    var JProdPremises = $("#TxtPremises").val();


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
function printpage() {

    var ReportName = "ProductionWIP";
    var panel = document.getElementById("DvPrint");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin:10px;  }');
    printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
    printWindow.document.write('  #TblMain td{  word-wrap: break-word;    } .table {');
    printWindow.document.write('font: normal 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('border-collapse: collapse;font-size:12px;font-family:Calibri;  ');
    printWindow.document.write('width: 100%;');
    printWindow.document.write('}');


    printWindow.document.write('</style><title>' + ReportName + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML.replace('width: 100%;display:none', 'width:100%;'));
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    $("#TrHeading1").css('display', 'none');
    $("#TrHeading2").css('display', 'none');
    return false;
}
function OpenPopup(KeyNo, Buyer, DepartMent) {
    var URL = "../ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + KeyNo + "&Department=" + DepartMent + "&IE=1&Buyer=" + Buyer + "&ItemDesc=&detail=1";
    window.open(URL, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;

}
function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {
    StyleIds = StyleIds.slice(0, -1);
    $("#HAllStyle").val(StyleIds);
    BindReport('');
}