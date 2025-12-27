var URL = "Schiffli.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var RefreshGrid = 0;
var mouseX;
var mouseY;
var $dialog = "";
$(document).ready(function () {

    $("#TxtPremises").click(function () {
        $('#DDL_Premise').slideDown('fast');
    });
    $("#DDLPremises").mouseleave(function () {
        $('#DDL_Premise').slideUp('fast');
    });
    $("#PremisesSelAll").change(function () {
        CheckedAllPremises();
    });

    var currentYearFrom = (new Date).getFullYear();
    var currentYearTo = (new Date).getFullYear() + 2;

    $('#FDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "01-Jan-" + currentYearFrom + "");

    $("#TDate").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "+6M");

    $("#TxtBuyer").click(function () {
        $('#DDL_Buyer').slideDown('fast');
    });
    $("#DDLBuyer").mouseleave(function () {
        $('#DDL_Buyer').slideUp('fast');
    });

    $("#DLLStaus").change(function () {
        BindBuyer();
    });
    $("#FDate").change(function () {
        BindBuyer();
    });
    $("#TDate").change(function () {
        BindBuyer();
    });
    $('input[type=radio][name=DelExfactory]').change(function () {
        BindBuyer();
        GetAllKeyNumber();
    });

    $("#BuyerSelAll").change(function () {
        CheckedAllBuyer();
    });
    $("#DLLBRand").change(function () {
        $("#txtStyle").val('');
        $("#TxtKeyNo").val('');
        BindStyle();
    });
    $("#DLLStyle").change(function () {
        var Style = $(this).find("option:selected").text();
        $("#txtStyle").val(Style)
        GetKeyNoByStyle();
        BindKey_Number();

    });

    $("#txtStyle").keypress(function (e) {

        var key = e.which;
        if (key == 13) {
            if ($(this).val() == '') {
                GetAllKeyNumber();
            }
            else {
                GetKeyNoByStyle();
            }

            return false;

        }
    });
    $("#DLLKeyNumber").change(function () {
        var KeyNumb = $(this).find("option:selected").text();
        $("#TxtKeyNo").val(KeyNumb)
        BindGrid(SelKeyText);

    });
    $("#TxtKeyNo").keypress(function (e) {
        var key = e.which;
        if (key == 13) {
            var SelKeyText = $("#TxtKeyNo").val();
            BindGrid(SelKeyText);
            return false;

        }
    });

    BindBuyer();
    GetAllKeyNumber();

    $(document).mousemove(function (e) {
        mouseX = e.pageX;
        mouseY = e.pageY;
        if (mouseX > 350) {
            $('#DDL_Premise').slideUp('fast');
        }
        if (mouseX < 225 || mouseX > 860) {
            $('#DDL_Buyer').slideUp('fast');
        }
    });


})
function OnLoadJsMethod(Compcode, UserGroupPremises, UserProfile, LoginName) {
    $("#HCompcode").val(Compcode);
    $("#HGroupCompcode").val(UserGroupPremises);
    $("#HUserProfile").val(UserProfile);
    $("#HLoginName").val(LoginName);
    BindPremises();

}
function BindPremises() {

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
                $('#DDLPremises').append($("<label><input type='checkbox' id='ChkPremises' checked='checked'  class='cPremises' name='Premises' value=" + this.Id + " onchange='GetAllPremisesText();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBP'</br>"));

            });
            GetAllPremisesText();

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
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

    BindBuyer();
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
function GetAllPremisesID() {
    var AllPremises = "";
    $('.cPremises:checked').each(function () {
        AllPremises += $(this).val().trim() + ',';
    });
    return AllPremises;
}
function BindBuyer() {

    $('#DDLBuyer').find('label').remove();
    $('#DDLBuyer').find('br').remove();
    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = "0";
    var SelPremises = GetAllPremisesID();
    var Todate = $("#TDate").val();
    var Fromdate = $("#FDate").val();
    var Datetype = $('input[name=DelExfactory]:checked').val();
    var shippedStatus = $("#DLLStaus option:selected").val();
    var LoginName = $("#HLoginName").val();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindBuyerMerchant",
        contentType: "application/json; charset=utf-8",
        async: false,

        data: {
            UserProfile: JSON.stringify(UserProfile), BuyerMer: JSON.stringify(BuyerMerchat)
            , SelPremises: JSON.stringify(SelPremises), DateFrom: JSON.stringify(Fromdate), DateTo: JSON.stringify(Todate)
            , DateFilter: JSON.stringify(Datetype), ShippedStatus: JSON.stringify(shippedStatus), Compcode: JSON.stringify(Compcode), Login: JSON.stringify(LoginName)
        },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLBuyer').append($("<br /><label class='lblDiv'><input type='checkbox' id='ChkBuyer'  class='cBuyer' name='Buyer' value=" + this.Id + "  onchange='GetAllBuyerText();'/>&nbsp;&nbsp;" + this.Value + "</label>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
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
function GetAllKeyNumber() {
    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = 0;//$("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#TDate").val();
    var Fromdate = $("#FDate").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DLLStaus option:selected").val();
    var LoginName = $("#HLoginName").val();
    var Buyers = GetAllBuyerID();
    var SelBrand = $("#DDLBrand option:selected").text();
    var SelStyle = $("#DDLStyle option:selected").text()
    var KeyNo = $("#DLLKeyNumber option:selected").text();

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
            BindGrid(response.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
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

    BindBrand();
    GetAllKeyNumber()
    $("#txtStyle").val('')
    $("#TxtKeyNo").val('')
    $('#DLLStyle').find('option').remove();
    $('#DLLKeyNumber').find('option').remove();
}
function BindGrid(SelKeyNo) {


    $('#Schiffli').jqGrid('GridUnload')
    $("#Schiffli").jqGrid({
        url: URL + "/BindSchiffil",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: SelKeyNo },
        colNames: ['Buyer Name', 'Styleno', 'FR Style', 'Brand', 'Key Number', 'Order Date', 'Order Qty', 'Shipped Dt', 'Shipped Qty', '',''],
        colModel: [
                    { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 60 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 60 },
                    { name: 'Main_Styleno', index: 'Main_Styleno', align: 'left', width: 60 },
                    { name: 'brand', index: 'brand', align: 'left', width: 80 },
                    { name: 'KEY_NUMBER', index: 'KEY_NUMBER', align: 'left', width: 60 },
                    { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 60 },
                    { name: 'ORderQty', index: 'ORderQty', align: 'right', width: 60 },
                    { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'left', width: 60 },
                    { name: 'ShippedQty', index: 'ShippedQty', align: 'right', width: 60 },
                    { name: 'ADDEdit', index: 'ADDEdit', align: 'center', width: 40, formatter: AddEdit },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 60,hidden:true }
        ],
        pager: '#Pagging',
        height: 250,
        height: 350,
        width: 1100,
        rowNum: 30,
        rowList: [100,300, 400, 500, 1000, 2000, 4000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        loadComplete: function () {
            LoadCop()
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
function AddEdit(cellvalue, options, rowObject) {
    return '<img id="AddImg' + options.rowId + '" src="../../../images/AddImange.jpg" alt="Add" style="width:20px;height:20px;display:none;" onclick="Add(' + options.rowId + ')" />'
        + '<img id="EditImg' + options.rowId + '" src="../../../images/Edit.gif" style="width:20px;height:20px;display:none;" onclick="Edit(' + options.rowId + ')" />';
}
function BindBrand() {

    $('#DLLBRand').find('option').remove();

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = "0";
    var SelPremises = GetAllPremisesID();
    var Todate = $("#TDate").val();
    var Fromdate = $("#FDate").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();
    var shippedStatus = $("#DLLStaus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindBrand",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat), SelDates: JSON.stringify(Datetype), AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers)
        },
        dataType: "json",
        success: function (response) {
            $('#DLLBRand').append($("<option></option>").attr("value", 0).text("-Select-"));
            $.each(response.d, function () {
                $('#DLLBRand').append($("<option></option>").attr("value", this.Id).text(this.Value));

            });

            // GetAllPremisesText();

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle() {

    $('#DLLStyle').find('option').remove();
    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = "0"//$("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#TDate").val();
    var Fromdate = $("#FDate").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DLLStaus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();
    var SelBrand = $("#DLLBRand option:selected").val();
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindStyle",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat), SelDates: JSON.stringify(Datetype)
            , AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers), Brand: JSON.stringify(SelBrand)
        },
        dataType: "json",
        success: function (response) {
            $('#DLLStyle').append($("<option></option>").attr("value", 0).text("-Select-"));
            $.each(response.d, function () {
                $('#DLLStyle').append($("<option></option>").attr("value", this.Id).text(this.Value));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKey_Number() {

    $('#DLLKeyNumber').find('option').remove();

    var UserGroupPremises = $("#HGroupCompcode").val();
    var Compcode = $("#HCompcode").val();
    var UserProfile = $("#HUserProfile").val();
    var BuyerMerchat = "0"//$("input[name='BuyerMerchat']:checked").val();
    var SelPremises = GetAllPremisesID();
    var Todate = $("#TDate").val();
    var Fromdate = $("#FDate").val();
    var Datetype = $("input[name='DelExfactory']:checked").val();

    var shippedStatus = $("#DLLStaus option:selected").val();
    var LoginName = $("#HLoginName").val();

    var Buyers = GetAllBuyerID();
    var SelBrand = $("#DLLBRand option:selected").val();
    var SelStyle = $("#DLLStyle option:selected").text();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindKeyNumber",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
            ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat), SelDates: JSON.stringify(Datetype)
            , AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers), Brand: JSON.stringify(SelBrand), style: JSON.stringify(SelStyle)
        },
        dataType: "json",
        success: function (response) {
            $('#DLLKeyNumber').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DLLKeyNumber').append($("<option></option>").attr("value", this.IdKey_Number).text(this.Value));

            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetKeyNoByStyle() {
    var StyleNo = $("#txtStyle").val();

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
                BindGrid(response.d);
            else
                alert("No record found !")
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function LoadCop() {
    var rows = $("#Schiffli").getDataIDs();
    for (var i = 0; i < rows.length; i++) {
        var KEY_NUMBER = $("#Schiffli").getCell(rows[i], "KEY_NUMBER");
        ChekKeynumber(KEY_NUMBER)
    }
}
function ChekKeynumber(JKeyNumber) {

    return $.ajax(
 {
     type: 'GET',
     url: URL + "/ChekKeynumber",
     contentType: "application/json; charset=utf-8",
     data: { KeyNumber: JSON.stringify(JKeyNumber) },
     dataType: "json",
     async: false,
     success: function (response) {
         var CheckKey = response.d;
         var rows = $("#Schiffli").getDataIDs();
         for (var i = 0; i < rows.length; i++) {
             var KEY_NUMBER = $("#Schiffli").getCell(rows[i], "KEY_NUMBER");
             if (CheckKey.trim() == KEY_NUMBER.trim()) {
                 $("#EditImg" + rows[i] + "").show();
             } else {
                 $("#AddImg" + rows[i] + "").show();
             }
         }

     },
     failure: function (errMsg) {
         $('#errorMessage').text(errMsg);
     }
 }).responseText;

}
function Add(id) {
    var KEY_NUMBER = $('#Schiffli').jqGrid('getCell', id, 'KEY_NUMBER')
    var Style = $('#Schiffli').jqGrid('getCell', id, 'StyleId')

    var page = "/ExportOrder/Entry/Schiffli_Calculation/Schiffli_Calculation.aspx?Key_Number=" + KEY_NUMBER + "&Style=" + Style + "&Type=ADD";
    var $dialog = $('<div id="Dailogclose" style="overflow:auto"></div>')
                   .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                   .dialog({
                       autoOpen: false,
                       modal: true,
                       height: 500,
                       width: "80%",
                       overflow: 'auto',
                       title: "Schiffli Calculation"
                   });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");


}
function Edit(id) {

    var Style = $('#Schiffli').jqGrid('getCell', id, 'StyleId')
    var KEY_NUMBER = $('#Schiffli').jqGrid('getCell', id, 'KEY_NUMBER')
    var page = "/ExportOrder/Entry/Schiffli_Calculation/Schiffli_Calculation.aspx?Key_Number=" + KEY_NUMBER + "&Style=" + Style + "&Type=EDIT";
    $dialog = $('<div id="Dailogclose" style="overflow:auto"></div>')
                   .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                   .dialog({
                       autoOpen: false,
                       modal: true,
                       height: 500,
                       width: "80%",
                       title: "Schiffli Calculation"
                   });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");
}
function CallCloseParentDialog() {
    $dialog.dialog('close');
}