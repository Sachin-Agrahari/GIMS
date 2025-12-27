var URL = "OrderClosingReport.aspx";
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

    //BindBuyer();

    var DataSegment = [
        { DataId: "", DataValue: "" },
        { DataId: "0", DataValue: "Accessories" },
        { DataId: "1", DataValue: "Home Furnishing" },
        { DataId: "2", DataValue: "Knitted" },
        { DataId: "3", DataValue: "Woven " },
    ];

    $("#DDLSegment").jqxComboBox({
        selectedIndex: 0, source: DataSegment, displayMember: "DataValue", valueMember: "DataId"
        , dropDownWidth: 250, dropDownHeight: 250, width: 120, placeHolder: 'Segment..'
    });


    $('#DDLPremises').on('select', function (event) {
        BindBuyer();
    });

    $("#DDLBuyer").on('select', function (event) {
        BindBrand();
    });

    $("#DDLBrand").on('select', function (event) {
        BindStyle();
    });

    $("#DDLStyle").on('select', function (event) {
        BindKey_Number();
        GetKeyNos();
    });

    $("#DDLKey_Number").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;

            if (item) {

                BindReport(item.value);
                var JOrderReport = $('input[name=OrderReport]:checked').val();
                if (JOrderReport == 1) {
                    BindOrderReportSummery(item.value)
                }
            }
        }
    });

    //$("#DDLKey_Number").change(function () {
    //    var SelKeyText = $("#DDLKey_Number option:selected").text();
    //    $("#TxtKeyNo").val(SelKeyText);
    //    var SelKeyNo = $("#DDLKey_Number option:selected").val();
    //    BindReport(SelKeyNo);
    //    var JOrderReport = $('input[name=OrderReport]:checked').val();
    //    if (JOrderReport == 1) {
    //        BindOrderReportSummery(SelKeyNo)
    //    }
    //});
    //$("#TxtKeyNo").keypress(function (e) {
    //    var key = e.which;
    //    if (key == 13) {
    //        var SelKeyText = $("#TxtKeyNo").val();

    //        BindReport(SelKeyText);
    //        var JOrderReport = $('input[name=OrderReport]:checked').val();
    //        if (JOrderReport == 1) {
    //            OrderReportSummery(SelKeyText)
    //        }

    //        return false;

    //    }
    //});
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
        var KeyNo = "";
        if ($("#DDLKey_Number").jqxComboBox('getSelectedItem') != null)
            KeyNo = $("#DDLKey_Number").jqxComboBox('getSelectedItem').label;

        if (KeyNo == '') {
            GetKeyNos();
        }
        else {
            BindReport(KeyNo);
        }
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
            width: 900,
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

function OnLoadCallEditMethod(Compcode, UserGroupPremises, UserProfile, LoginName, Factory, Audit) {
    $("#DDL_Premise").hide();
    $("#DDL_Buyer").hide();
    $("#HCompcode").val(Compcode);
    $("#HGroupCompcode").val(UserGroupPremises);
    $("#HUserProfile").val(UserProfile);
    $("#HLoginName").val(LoginName);
    $("#HPremisesId").val(Factory);
    $("#HAudit").val(Audit);

    BindPremises(Compcode);

    $("#DDLBrand").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Brand ...' });
    $("#DDLStyle").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Style ...' });
    $("#DDLKey_Number").jqxComboBox({ width: 120, dropDownWidth: 200, placeHolder: 'Key Number ...' });

}
function BindPremises(Compcode) {

    // $('#DDLPremises').find('label').remove();
    //  $('#DDLPremises').find('#RBS').remove();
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


                var Factory = $("#HPremisesId").val();
                var sou = response.d;

                $("#DDLPremises").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "PREMISES", valueMember: "Id", checkboxes: true, width: 100, height: 25, placeHolder: 'Premises ...', searchMode: 'containsignorecase', autoComplete: true });
                $("#DDLPremises").jqxComboBox('checkItem', Factory);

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

    var SelBrand = $("#DDLBrand").jqxComboBox('val');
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
                $("#DDLStyle").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "STYLENO", valueMember: "Id", checkboxes: true, width: 120, height: 25, placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true });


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
    var SelBrand = $("#DDLBrand").jqxComboBox('val');
    //   var SelStyle = $("#DDLStyle").jqxComboBox('val');

    var SelStyle = "";
    if ($("#DDLStyle").jqxComboBox('getSelectedItem') != null)
        SelStyle = GetSelectedItemfromDropDown('DDLStyle', 0);

    //SelStyle = $("#DDLStyle").jqxComboBox('getSelectedItem').label;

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
    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);

    var JFromDate = $("#Txt_DateFrom").val();
    var JTodate = $("#Txt_DateTo").val();
    var JOrderReport = $('input[name=OrderReport]:checked').val();

    var DDLSegment = "";
    if ($("#DDLSegment").jqxComboBox('getSelectedItem') != null)
        DDLSegment = $("#DDLSegment").jqxComboBox('getSelectedItem').label;
    var SurPlus = $("#txtSurPlus").val();
    var valueType = $("#ddlvalueType").find("option:selected").val();
    $('#print-area-2').empty();

    $.ajax(
        {
            type: "POST",
            url: URL + "/BindReport",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: '{KeyNumber:' + JSON.stringify(SelKeyNo) + ', ProdPremises:' + JSON.stringify(JProdPremises)
                + ', FromDate:' + JSON.stringify(JFromDate)
                + ', Todate:' + JSON.stringify(JTodate) + ', OrderReport:' + JSON.stringify(JOrderReport)
                + ', segment:' + JSON.stringify(DDLSegment) + ', valueType:' + JSON.stringify(valueType) + ', SurPlus:' + JSON.stringify(SurPlus) + '}',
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
    //if ($("#DDLStyle").jqxComboBox('getSelectedItem') != null)
    //    SelStyle = $("#DDLStyle").jqxComboBox('getSelectedItem').label;

    var SelStyleID = "";
    if ($("#DDLStyle").jqxComboBox('getSelectedItem') != null)
        SelStyleID = GetSelectedItemfromDropDown('DDLStyle', 0);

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
                , AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers), Brand: JSON.stringify(SelBrand)
                , style: JSON.stringify(SelStyle), Key_number: JSON.stringify(KeyNo), StyleID: JSON.stringify(SelStyleID)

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


function BindOrderReportSummeryAudit(SelKeyNo) {

    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);

    var DDLSegment = "";
    if ($("#DDLSegment").jqxComboBox('getSelectedItem') != null)
        DDLSegment = $("#DDLSegment").jqxComboBox('getSelectedItem').label;
    // var JProdPremises = $("#TxtPremises").val();
    var SurPlus = $("#txtSurPlus").val();
    var valueType = $("#ddlvalueType").find("option:selected").val();


    $('#OrderReportSummery').jqGrid('GridUnload')
    $("#OrderReportSummery").jqGrid({
        url: URL + "/OrderReportSummaryEdit",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: SelKeyNo, ProdPremises: JProdPremises, segment: DDLSegment, valueType: valueType, SurPlus: SurPlus },
        colNames: ['<label class="headerGrid">Premises</label>', '<label class="headerGrid">Style No</label>', '<label class="headerGrid">Key Number</label>'
            , ''
            , '<label class="headerGridtxt">Fresh (First)</label>', '<label class="headerGridtxt">Fresh (Second)</label>', 'Reject'
            , '<label class="headerGridtxt">P/C Reject</label>', '<label class="headerGrid">Top /Sample</label>', 'Other', 'Short', 'Remarks', 'Image', '', ''
            , '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'Premises', index: 'Premises', align: 'left', width: 100 },
            { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 100 },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
            { name: 'Header_Audit', index: 'Header_Audit', align: 'left', width: 80, formatter: txtHeader_Audit, hidden: ($("#HAudit").val() != "1" ? true : false) },
            { name: 'Fresh_First', index: 'Fresh_First', align: 'center', width: 100, formatter: txtFresh_First_Audit },
            { name: 'Fresh_Second', index: 'Fresh_Second', align: 'center', width: 100, formatter: txtFresh_Second_Audit },
            { name: 'Reject', index: 'Reject', align: 'center', width: 100, formatter: txtReject_Audit },
            { name: 'PCS_Reject', index: 'PCS_Reject', align: 'center', width: 100, formatter: txtPCS_Reject_Audit },
            { name: 'Top_Sample', index: 'Top_Sample', align: 'center', width: 100, formatter: txtTop_Sample_Audit },
            { name: 'Others', index: 'Others', align: 'center', width: 100, formatter: txtOthers_Audit },
            { name: 'Short', index: 'Short', align: 'center', width: 100, formatter: txtShort_Audit },
            { name: 'Remarks', index: 'Remarks', align: 'center', width: 100, formatter: Remarks_Audit },
            { name: 'Image', index: 'Image', align: 'center', width: 130, formatter: Image_Audit },
            { name: 'StyleId', index: 'StyleId', align: 'left', width: 100, hidden: true },
            { name: 'CompCode', index: 'CompCode', align: 'left', width: 100, hidden: true },

            { name: 'Fresh_First_Audit', index: 'Fresh_First_Audit', align: 'left', width: 100, hidden: true },
            { name: 'Fresh_Second_Audit', index: 'Fresh_Second_Audit', align: 'left', width: 100, hidden: true },
            { name: 'Reject_Audit', index: 'Reject_Audit', align: 'left', width: 100, hidden: true },
            { name: 'PCS_Reject_Audit', index: 'PCS_Reject_Audit', align: 'left', width: 100, hidden: true },
            { name: 'Others_Audit', index: 'Others_Audit', align: 'left', width: 100, hidden: true },
            { name: 'Short_Audit', index: 'Short_Audit', align: 'left', width: 100, hidden: true },
            { name: 'Remarks_Audit', index: 'Remarks_Audit', align: 'left', width: 100, hidden: true },
            { name: 'Top_Sample_Audit', index: 'Top_Sample_Audit', align: 'left', width: 100, hidden: true },
            { name: 'ImageUploaded', index: 'ImageUploaded', align: 'left', width: 100, hidden: true }

        ],
        height: 250,
        pager: '#Pagging',
        height: 240,
        width: 860,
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

function txtHeader_Audit(cellvalue, options, rowObject) {
    var str = '<b> <label>User</label><br/>';
    str += ' <label>Audit</label></b>';
    return str;
}

function txtFresh_First_Audit(cellvalue, options, rowObject) {
    var clss = "style='background-color: aqua;' ";
    //if (cellvalue == "")
    //    clss = "disabled";

    var br = "<br/>";
    var User = "disabled";
    if ($("#HAudit").val() != "1") {
        clss = "style='display:none;' ";
        User = "";
        br = "";
    }

    var str = ' <input type="text" value="' + cellvalue + '" style="" id="txtFresh_First-' + options.rowId + '" ' + User + ' class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  /> ' + br;
    str += ' <input type="text" value="' + rowObject.Fresh_First_Audit + '"  ' + clss + ' id="txtFresh_First_Audit-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    return str;
}

function txtFresh_Second_Audit(cellvalue, options, rowObject) {
    var clss = "style='background-color: aqua;' ";
    //if (cellvalue == "")
    //    clss = "disabled";

    var br = "<br/>";
    var User = "disabled";
    if ($("#HAudit").val() != "1") {
        clss = "style='display:none;' ";
        User = "";
        br = "";
    }

    var str = ' <input type="text" value="' + cellvalue + '" style="" id="txtFresh_Second-' + options.rowId + '" ' + User + ' class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  /> ' + br;
    str += ' <input type="text" value="' + rowObject.Fresh_Second_Audit + '"  ' + clss + ' id="txtFresh_Second_Audit-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    return str;
}

function txtReject_Audit(cellvalue, options, rowObject) {
    var clss = "style='background-color: aqua;' ";
    //if (cellvalue == "")
    //    clss = "disabled";

    var br = "<br/>";
    var User = "disabled";
    if ($("#HAudit").val() != "1") {
        clss = "style='display:none;' ";
        User = "";
        br = "";
    }

    var str = ' <input type="text" value="' + cellvalue + '" style="" id="txtReject-' + options.rowId + '" ' + User + '  class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  /> ' + br;
    str += ' <input type="text" value="' + rowObject.Reject_Audit + '" ' + clss + ' id="txtReject_Audit-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    return str;
}
function txtPCS_Reject_Audit(cellvalue, options, rowObject) {
    var clss = "style='background-color: aqua;' ";
    //if (cellvalue == "")
    //    clss = "disabled";

    var br = "<br/>";
    var User = "disabled";
    if ($("#HAudit").val() != "1") {
        clss = "style='display:none;' ";
        User = "";
        br = "";
    }

    var str = ' <input type="text" value="' + cellvalue + '" style="" id="txtPCS_Reject-' + options.rowId + '" ' + User + '  class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  /> ' + br;
    str += ' <input type="text" value="' + rowObject.PCS_Reject_Audit + '"  ' + clss + ' id="txtPCS_Reject_Audit-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    return str;
}
function txtTop_Sample_Audit(cellvalue, options, rowObject) {
    var clss = "style='background-color: aqua;' ";
    //if (cellvalue == "")
    //    clss = "disabled";

    var br = "<br/>";
    var User = "disabled";
    if ($("#HAudit").val() != "1") {
        clss = "style='display:none;' ";
        User = "";
        br = "";
    }

    var str = ' <input type="text" value="' + cellvalue + '" style="" id="txtTop_Sample-' + options.rowId + '" ' + User + '  class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  /> ' + br;
    str += ' <input type="text" value="' + rowObject.Top_Sample_Audit + '"   ' + clss + ' id="txtTop_Sample_Audit-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    return str;
}
function txtOthers_Audit(cellvalue, options, rowObject) {
    var clss = "style='background-color: aqua;' ";
    //if (cellvalue == "")
    //    clss = "disabled";

    var br = "<br/>";
    var User = "disabled";
    if ($("#HAudit").val() != "1") {
        clss = "style='display:none;' ";
        User = "";
        br = "";
    }

    var str = ' <input type="text" value="' + cellvalue + '" style="" id="txtOthers-' + options.rowId + '" ' + User + '  class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  /> ' + br;
    str += ' <input type="text" value="' + rowObject.Others_Audit + '"   ' + clss + ' id="txtOthers_Audit-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    return str;
}
function txtShort_Audit(cellvalue, options, rowObject) {
    var clss = "style='background-color: aqua;' ";
    //if (cellvalue == "")
    //    clss = "disabled";

    var br = "<br/>";
    var User = "disabled";
    if ($("#HAudit").val() != "1") {
        clss = "style='display:none;' ";
        User = "";
        br = "";
    }

    var str = ' <input type="text" value="' + cellvalue + '" style="" id="txtShort-' + options.rowId + '" ' + User + '  class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  /> ' + br;
    str += ' <input type="text" value="' + rowObject.Short_Audit + '"   ' + clss + ' id="txtShort_Audit-' + options.rowId + '" class="txtgrid" onkeypress="return restrictInput(this, event, integerOnly);"  />';
    return str;
}

function Image_Audit(cellvalue, options, rowObject) {
    var str = "";
    if (rowObject.ImageUploaded == 0)
        str = " <a href='javascript:void(0);' onclick='ShowDocumentUpload(\"" + rowObject.Key_Number + "\", \"" + rowObject.StyleId + "\",\"" + rowObject.STYLENO + "\")' >Upload Image</a> ";
    else
        str = " <a href='javascript:void(0);' onclick='ShowDocumentUpload(\"" + rowObject.Key_Number + "\", \"" + rowObject.StyleId + "\",\"" + rowObject.STYLENO + "\")' >Show Image</a> ";
    return str;
}

function ShowDocumentUpload(keyNo, StyleID, StyleNo) {
    var page = "/UploadDocument/UploadDocNew.aspx?KeyNo=" + keyNo + "&StyleNo=" + StyleID + "&StyleName=" + StyleNo + "&DocumentType=Surplus Image"
    $dialog = $('<div id="DialogOrderBreakup" ></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
        .dialog({
            autoOpen: true,
            modal: false,
            resizable: true,
            position: ['center', 'center'],
            height: 500,
            width: 900,
            title: "Upload Image",
            id: "DialogOrderBreakup"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");
}

function Remarks_Audit(cellvalue, options, rowObject) {
    var clss = "style='background-color: aqua;' ";
    //if (cellvalue == "")
    //    clss = "disabled";

    var br = "<br/>";
    var User = "disabled";
    if ($("#HAudit").val() != "1") {
        clss = "style='display:none;' ";
        User = "";
        br = "";
    }

    var str = ' <input type="text" value="' + cellvalue + '" ' + User + '  style="width:60px;font-size:10px" id="Remarks-' + options.rowId + '" class="txtgrid"   /> ' + br;
    str += ' <input type="text" value="' + rowObject.Remarks_Audit + '"  ' + clss + ' style="width:60px;font-size:10px" id="Remarks_Audit-' + options.rowId + '" class="txtgrid"   />';
    return str;
}


function BindOrderReportSummery(SelKeyNo) {
    BindOrderReportSummeryAudit(SelKeyNo);

    return;
    var JProdPremises = GetSelectedItemfromDropDown('DDLPremises', 1);

    var DDLSegment = "";
    if ($("#DDLSegment").jqxComboBox('getSelectedItem') != null)
        DDLSegment = $("#DDLSegment").jqxComboBox('getSelectedItem').label;
    // var JProdPremises = $("#TxtPremises").val();
    var SurPlus = $("#txtSurPlus").val();
    var valueType = $("#ddlvalueType").find("option:selected").val();


    $('#OrderReportSummery').jqGrid('GridUnload')
    $("#OrderReportSummery").jqGrid({
        url: URL + "/OrderReportSummaryEdit",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: SelKeyNo, ProdPremises: JProdPremises, segment: DDLSegment, valueType: valueType, SurPlus: SurPlus },
        colNames: ['<label class="headerGrid">Premises</label>', '<label class="headerGrid">Style No</label>', '<label class="headerGrid">Key Number</label>'
            , '<label class="headerGridtxt">Fresh (First)</label>', '<label class="headerGridtxt">Fresh (Second)</label>', 'Reject'
            , '<label class="headerGridtxt">P/C Reject</label>', '<label class="headerGrid">Top /Sample</label>', 'Other', 'Short', 'Remarks', '', ''],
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
            { name: 'StyleId', index: 'StyleId', align: 'left', width: 100, hidden: true },
            { name: 'CompCode', index: 'CompCode', align: 'left', width: 100, hidden: true },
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
            , "StyleId": $('#OrderReportSummery').jqGrid('getCell', CurrRow, 'StyleId')

            , "Fresh_First_Audit": ($('#txtFresh_First_Audit-' + CurrRow).val() == "" ? "0" : $('#txtFresh_First_Audit-' + CurrRow).val())
            , "Fresh_Second_Audit": ($('#txtFresh_Second_Audit-' + CurrRow).val() == "" ? "0" : $('#txtFresh_Second_Audit-' + CurrRow).val())
            , "Reject_Audit": ($('#txtReject_Audit-' + CurrRow).val() == "" ? "0" : $('#txtReject_Audit-' + CurrRow).val())
            , "PCS_Reject_Audit": ($('#txtPCS_Reject_Audit-' + CurrRow).val() == "" ? "0" : $('#txtPCS_Reject_Audit-' + CurrRow).val())
            , "Top_Sample_Audit": ($('#txtTop_Sample_Audit-' + CurrRow).val() == "" ? "0" : $('#txtTop_Sample_Audit-' + CurrRow).val())
            , "Others_Audit": ($('#txtOthers_Audit-' + CurrRow).val() == "" ? "0" : $('#txtOthers_Audit-' + CurrRow).val())
            , "Short_Audit": ($('#txtShort_Audit-' + CurrRow).val() == "" ? "0" : $('#txtShort_Audit-' + CurrRow).val())
            , "Remarks_Audit": $('#Remarks_Audit-' + CurrRow).val()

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
        checkedItems += this.value + ",";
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
function OpenStylePopUp(Key_number, Buyer, Style, ItemDesc) {
    $('#LblStyle').text(Style);

    $("#DvStyleWisepopup").data('Key_number', Key_number);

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

    $.ajax(
        {

            type: "GET",
            url: URL + "/ExportData",
            contentType: "application/json; charset=utf-8",
            async: false,

            data: {
                Key_number: JSON.stringify(Key_number), MatType: JSON.stringify(MatType), Type: JSON.stringify(Type)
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