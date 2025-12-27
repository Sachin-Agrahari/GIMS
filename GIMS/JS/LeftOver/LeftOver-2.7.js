var URL = "leftOver.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var RefreshGrid = 0;
$(document).ready(function () {

    $('#TxtOcrRemark').jqxEditor({
        height: "300px",
        width: '670px'
    });

    $('#DivBuyer').hover(function () {
        $('#DDL_Buyer').slideDown({ direction: "Left" }, 5);
    },
        function () {
            $('#DDL_Buyer').slideUp({ direction: "Left" }, "fast");
            if (CheckHoverBuyerEvent == 1) {
                CheckHoverBuyerEvent = 0;
                BindBrand();
                GetKeyNos();
            }
        });
    $('#DivPremises').hover(function () {
        $('#DDL_Premise').slideDown({ direction: "Left" }, 5);
    },
        function () {
            $('#DDL_Premise').slideUp({ direction: "Left" }, "fast");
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
        $('#TxtStyleNo').val($(this).find('option:selected').text());

        $("#TxtKeyNo").val('');
        $('#DDLKey_Number').find('option').remove();

        BindKey_Number();
        GetKeyNos();
    });
    $("#DDLKey_Number").change(function () {
        var SelKeyText = $("#DDLKey_Number option:selected").text();
        $("#TxtKeyNo").val(SelKeyText);
        var SelKeyNo = $("#DDLKey_Number option:selected").val();
        BindGrid(SelKeyNo);
    });
    $("#TxtKeyNo").keypress(function (e) {
        var key = e.which;
        if (key == 13) {
            var SelKeyText = $("#TxtKeyNo").val();
            BindGrid(SelKeyText);

            return false;

        }
    });

    $("#Txt_DateFrom").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-2");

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

    $('#BtnSaveOCRRemark').click(function () {
        SaveOCRRemark();
    });

    $('#TxtOcrRemark').keypress(function (event) {
        if ((event.which == 99 && event.ctrlKey)) {
            SaveOCRRemark();
        }
    });

    var handleCheckChange = true;
    $("#dvCombo_Premises").bind('checkChange', function (event) {
        if (!handleCheckChange)
            return;
        if (event.args.label != 'Select All / None') {
            handleCheckChange = false;
            $("#dvCombo_Premises").jqxComboBox('checkIndex', 0);
            var checkedItems = $("#dvCombo_Premises").jqxComboBox('getCheckedItems');
            var items = $("#dvCombo_Premises").jqxComboBox('getItems');
            if (checkedItems.length == 1) {
                $("#dvCombo_Premises").jqxComboBox('uncheckIndex', 0);
            }
            else if (items.length != checkedItems.length) {
                $("#dvCombo_Premises").jqxComboBox('indeterminateIndex', 0);
            }
            handleCheckChange = true;
        }
        else {
            handleCheckChange = false;
            if (event.args.checked) {
                $("#dvCombo_Premises").jqxComboBox('checkAll');
            }
            else {
                $("#dvCombo_Premises").jqxComboBox('uncheckAll');
            }
            handleCheckChange = true;
        }
    });

});
function OnLoadCallEditMethod(Compcode, UserGroupPremises, UserProfile, LoginName, OcrPending) {
    $("#DDL_Premise").hide();
    $("#DDL_Buyer").hide();
    $("#HOcrPending").val(OcrPending);
    $("#HCompcode").val(Compcode);
    $("#HGroupCompcode").val(UserGroupPremises);
    $("#HUserProfile").val(UserProfile);
    $("#HLoginName").val(LoginName);
    BindPremises(Compcode);
}
function BindPremises(Compcode) {

    //$('#DDLPremises').find('label').remove();
    //$('#DDLPremises').find('#RBS').remove();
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

                var sou = response.d;
                $("#dvCombo_Premises").jqxComboBox({
                    dropDownWidth: 200, dropDownHeight: 130, selectedIndex: 0, checkboxes: true, source: sou, displayMember: "PREMISES", valueMember: "Id", width: 185, height: 25
                });
                $("#dvCombo_Premises").jqxComboBox('checkItem', Compcode);

                //$.each(response.d, function () {
                //    if(Compcode == this.compcode)
                //        $('#DDLPremises').append($("<label><input type='checkbox' id='ChkPremises' checked='checked'  class='cPremises' name='Premises' value=" + this.Id + " onchange='GetAllPremisesText();' />&nbsp;&nbsp;" + this.PREMISES + "</label><br id='RBP'</br>"));
                //    else
                //        $('#DDLPremises').append($("<label><input type='checkbox' id='ChkPremises'  class='cPremises' name='Premises' value=" + this.Id + " onchange='GetAllPremisesText();' />&nbsp;&nbsp;" + this.PREMISES + "</label><br id='RBP'</br>"));


                //});

                //  GetAllPremisesText();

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

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindKeyNumber",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {
                Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
                ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat), SelDates: JSON.stringify(Datetype)
                , AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers), Brand: JSON.stringify(SelBrand)
                , style: JSON.stringify(SelStyle)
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

    var items = $("#dvCombo_Premises").jqxComboBox('getCheckedItems');
    var checkedItems = "";
    $.each(items, function (index) {
        checkedItems += this.value + ", ";
    });
    return checkedItems;


    //var AllPremises = "";
    //$('.cPremises:checked').each(function () {
    //    AllPremises += $(this).val().trim() + ',';
    //});
    //return AllPremises;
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
function BindGrid(SelKeyNo) {
    var OcrPending = $("#HOcrPending").val();
    var KeyNo = $("#TxtKeyNo").val();
    if (KeyNo != "")
        OcrPending = 0;

    $('#GrdLeftOver').jqGrid('GridUnload')
    $("#GrdLeftOver").jqGrid({
        url: URL + "/GetLeftOverData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: SelKeyNo, OcrPending: OcrPending },
        colNames: ['Buyer Name', 'Styleno', 'FR Style', 'Brand', 'Key Number', 'Order Date', 'Order Qty', 'Shipped Dt', 'Shipped Qty', 'DeadStock',
            'Fabric Diff', 'Fab Left Over', 'Acc Left Over', '', '', ''],
        colModel: [
            { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 60 },
            { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 80 },
            { name: 'Main_Styleno', index: 'Main_Styleno', align: 'left', width: 60 },
            { name: 'brand', index: 'brand', align: 'left', width: 80 },
            { name: 'KEY_NUMBER', index: 'KEY_NUMBER', align: 'left', width: 60 },
            { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 60 },
            { name: 'ORderQty', index: 'ORderQty', align: 'right', width: 60 },
            { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'left', width: 60 },
            { name: 'ShippedQty', index: 'ShippedQty', align: 'right', width: 60 },
            { name: 'DeadStockAmount', index: 'DeadStockAmount', align: 'right', width: 60, formatter: DeadStockLink },
            { name: 'FabCutAvg', index: 'FabCutAvg', align: 'right', width: 60, formatter: FabricLink },
            //{ name: 'LeftOverAmt', index: 'LeftOverAmt', align: 'right', width: 50, formatter: LeftOverLink },
            { name: 'FabricLeftOverAmt', index: 'LeftOverAmt', align: 'right', width: 80, formatter: LeftOverLinkFab },
            { name: 'AccessoryLeftOverAmt', index: 'LeftOverAmt', align: 'right', width: 80, formatter: LeftOverLinkAcc },
            { name: 'Link', index: 'Link', align: 'left', width: 100, formatter: AllLink },
            { name: 'Link1', index: 'Link1', align: 'right', width: 60, formatter: AllLink1 },
            { name: 'OCR_Remark', index: 'OCR_Remark', align: 'right', hidden: true },
        ],
        pager: '#GrdLeftOverpaging',
        height: 350,
        width: 1200,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        loadComplete: function () {
            if ($('#GrdLeftOver').getGridParam('records') === 0) {
                //alert("Record not found !");
            }
            SetPermission();
            $("#GrdLeftOver").jqGrid('setGridWidth', 1200);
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
function AllLink(cellvalue, options, rowObject) {
    var keyNO = rowObject.KEY_NUMBER;

    var fabricStyle = "style='color:red;'";
    if (rowObject.OCR_Fab == 'Y')
        fabricStyle = "style='color:Green;'";

    var AccStyle = "style='color:red;'";
    if (rowObject.OCR_acc == 'Y')
        AccStyle = "style='color:Green;'";

    var str = '<a href="javascript:void(0)" class="AFABRIC" ' + fabricStyle + ' onclick=OpenFabric("' + keyNO + '");>Fabric</a> <a href="javascript:void(0)" class="FABRICSUMMARY" onclick=OpenFabricSummary("' + keyNO + '");>Summary</a>';
    str += '<br/><a href="javascript:void(0)" ' + AccStyle + ' onclick=OpenAccessory("' + keyNO + '"); class="AACCESSORY">Accessory</a> <a href="javascript:void(0)" onclick=OpenAccSummary("' + keyNO + '"); class="ACCSUMMARY">Summary</a> <br/>';
    str += '<a href="javascript:void(0)"   onclick=OpenProduction("' + keyNO + '"); class="AProduction">Production</a> <br/>';
    str += '<a href="javascript:void(0)" ' + AccStyle + ' onclick=Openbudgeting("' + keyNO + '"); class="Abudgeting">Budgeting</a> ';
    str += '<a href="javascript:void(0)" ' + fabricStyle + ' onclick=OpenKeySetting("' + keyNO + '"); class="AKEYSETTING">Alert Setting</a>';
    return str;
}

function OpenProduction(keyNo) { 
    window.open('/Production/Report/ProductionDetails/Production_detail.aspx?Key=' + keyNo + '&PopupEnable=1', 'mywindow', 'width=1200,height=500,scrollbars=1');
}

function OpenFabricSummary(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('/TandAapproval/FabricPop.aspx?Key=' + keyNo + '&Key1=F', 'mywindow', 'width=800,height=500,scrollbars=1');
}
function OpenAccSummary(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('/TandAapproval/FabricPop.aspx?Key=' + keyNo + '&Key1=A', 'mywindow', 'width=1200,height=500,scrollbars=1');
}

function AllLink1(cellvalue, options, rowObject) {
    var keyNO = rowObject.KEY_NUMBER;
    var OCR_Remark = rowObject.OCR_Remark;
    //return '<a href="javascript:void(0)" onclick=OpenExcel("' + keyNO + '"); class="AExcel">Excel</a><br/><a href="javascript:void(0)" onclick=OpenDetail("' + keyNO + '"); class="ADetail">Detail</a><br/>'

    var Linkstring = '<a href="javascript:void(0)" onclick=OpenExcel("' + keyNO + '"); class="AExcel"><font color="red"> Excel</font></a>';
    Linkstring += ' <a href="javascript:void(0)" onclick=OpenDetail("' + keyNO + '"); class="ADetail"><font color="green">Detail</font></a><br/>'
    Linkstring += ' <a href="javascript:void(0)" onclick=RefreshAcc("' + keyNO + '"); class="ARefresh"><font color="green">Refresh</font></a><br/>'
    Linkstring += ' <a href="javascript:void(0)" onclick=OpenShipRemark("' + keyNO + '"); class="AShipRemark" ><font color="green">Ship Remark</font></a><br/>'

    Linkstring += ' <a href="javascript:void(0)" onclick=OpenDebitRemark("' + keyNO + '"); class="DebitRemark"><font color="red">Short Ship Debit </font></a>'
    Linkstring += ' <a href="javascript:void(0)" onclick=OpenOCRRemark("' + keyNO + '","' + options.rowId + '"); class="AOCRRemark"><font color="Blue">Remark</font></a>'

    return Linkstring;
    //class="ARefresh"
}

function OpenShipRemark(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('/ExportOrder/UpDation/ShippedRemarksUpdation/RemarkUpdation.aspx?KeyNo=' + keyNo + '&RemarkType=2', 'mywindow', 'width=1200,height=500,scrollbars=1');
}

function FabricLink(cellvalue, options, rowObject) {
    var keyNO = rowObject.KEY_NUMBER;
    return '<a href="javascript:void(0)" onclick=OpenFabricDif("' + keyNO + '");>' + cellvalue + '</a>'
}
function LeftOverLinkFab(cellvalue, options, rowObject) {
    var keyNO = rowObject.KEY_NUMBER;
    return '<a href="javascript:void(0)" onclick=OpenLeftOverFabric("' + keyNO + '");>' + cellvalue + '</a>'
}
function LeftOverLinkAcc(cellvalue, options, rowObject) {
    var keyNO = rowObject.KEY_NUMBER;
    return '<a href="javascript:void(0)" onclick=OpenLeftOverAccessory("' + keyNO + '");>' + cellvalue + '</a>'
}
function DeadStockLink(cellvalue, options, rowObject) {
    var keyNO = rowObject.KEY_NUMBER;
    return '<a href="javascript:void(0)" onclick=OpenDeadstock("' + keyNO + '");>' + cellvalue + '</a>'
}
function GetKeyNos() {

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
    var SelBrand = $("#DDLBrand option:selected").text();
    var SelStyle = $("#DDLStyle option:selected").text();
    var KeyNo = $("#TxtKeyNo").val();
    var OcrPending = $("#HOcrPending").val();
    $.ajax(
        {

            type: "GET",
            url: URL + "/GetKeyNumber",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {
                Compcode: JSON.stringify(Compcode), LoginName: JSON.stringify(LoginName), FromDate: JSON.stringify(Fromdate),
                ToDate: JSON.stringify(Todate), ShippedStatus: JSON.stringify(shippedStatus), SelBuyerMerch: JSON.stringify(BuyerMerchat), SelDates: JSON.stringify(Datetype)
                , AllSelPremises: JSON.stringify(SelPremises), AllBuyer: JSON.stringify(Buyers), Brand: JSON.stringify(SelBrand), style: JSON.stringify(SelStyle)
                , Key_number: JSON.stringify(KeyNo), OcrPending: JSON.stringify(OcrPending)

            },
            dataType: "json",
            success: function (response) {
                BindGrid(response.d);
                //   alert(response.d);


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function OpenDeadstock(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('../../../Production/Report/DeadStock/DefaultPopup.aspx?KeyNumber=' + keyNo + '&Compcode=' + Compcode + '&MatType=F', 'mywindow', 'width=1200,height=700,scrollbars=1')

}
function OpenFabric(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=' + keyNo
        + '&Compcode=' + Compcode + '&PrintID=&ColorID=&MaterialID=&Type=1&MatType=F', 'mywindow', 'width=1200,height=700,scrollbars=1');
}
function OpenAccessory(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber='
        + keyNo + '&Compcode=' + Compcode + '&MatType=F&PrintID=&ColorID=&MaterialID=&Type=2&AccID=', 'mywindow', 'width=1200,height=700,scrollbars=1');
}
function OpenKeySetting(keyNo) {

    var page = "";
    page = "/BuyerOrder/Key_numberSettings?Key_number=" + keyNo + "";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 400,
            width: 600,
            position: ['center', 'center'],
            title: "Buyer Order (Alert Setting)",
            id: "DialogAddProcess",
        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function Openbudgeting(keyNo) {

    var Compcode = $("#HCompcode").val();
    window.open('../../../ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=' + keyNo + '', 'mywindow', 'width=800,height=700,scrollbars=1');
}

function OpenExcel(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=' + keyNo + '&Compcode=' + Compcode + '&MatType=F&PrintID=&ColorID=&MaterialID=&Type=1&DataType=3', 'mywindow', 'width=1200,height=700,scrollbars=1')

}
function OpenDetail(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('../../../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricComplete.aspx?Key_Number=' + keyNo + '&Compcode=' + Compcode + '&MatType=F', 'mywindow', 'width=1200,height=700,scrollbars=1')

}
function OpenLeftOverFabric(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=' + keyNo + '&PrintID=&ColorID=&MaterialID=&Type=3&MatType=F', 'mywindow', 'width=1200,height=700,scrollbars=1')

}
function OpenLeftOverAccessory(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=' + keyNo + '&PrintID=&ColorID=&MaterialID=&Type=3&MatType=A', 'mywindow', 'width=1200,height=700,scrollbars=1')

}
function OpenFabricDif(keyNo) {
    var Compcode = $("#HCompcode").val();
    window.open('../../../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricDet.aspx?Key_Number=' + keyNo + '&PrintID=&ColorID=&MaterialID=&Type=3', 'mywindow', 'width=1200,height=700,scrollbars=1')

}

function OpenDebitRemark(keyNo) {
    var Compcode = $("#HCompcode").val();
    //window.open('../../../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricDet.aspx?Key_Number=' + keyNo + '&PrintID=&ColorID=&MaterialID=&Type=3', 'mywindow', 'width=1200,height=700,scrollbars=1')
    window.open('/ExportOrder/UpDation/ShippedRemarksUpdation/RemarkUpdation.aspx?KeyNo=' + keyNo + '&RemarkType=1', 'mywindow', 'width=1000,height=600,scrollbars=1');
}

function OpenOCRRemark(keyNo, CurrRow) {

    var OCR_Remark = $('#GrdLeftOver').jqGrid('getCell', CurrRow, 'OCR_Remark');
    $('#TxtOcrRemark').val(OCR_Remark);
    $('#HRowID').val(CurrRow);
    $("#DVOCRRemark").data('Key_Number', keyNo);

    $("#DVOCRRemark").dialog({
        autoOpen: true,
        modal: true,
        width: 700,
        heigh: 500,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        title: 'OCR Remark',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}

function RefreshAcc(KeyNo) {

    $.ajax({
        type: "GET",
        url: URL + "/RefreshAcc",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { KeyNumber: JSON.stringify(KeyNo) },
        dataType: "json",
        success: function (response) {
            alert("Done");
        }
    })
}

function SetPermission() {
    var LoginName = $("#HLoginName").val();
    var FirstCol = 0;
    var SecondCol = 0;
    $.ajax({

        type: "GET",
        url: URL + "/GetPermission",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { LoginName: JSON.stringify(LoginName) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {

                var ShowF = 0;
                var ShowS = 0;

                if (this.Fabric != "1") {
                    FirstCol += 1;
                    $('a.AFABRIC').hide();
                }
                else {
                    ShowF = 1;
                    $('a.AFABRIC').show();
                }

                if (this.Production != "1")
                    $('a.AProduction').hide();
                else { 
                    $('a.AProduction').show();
                }

                if (this.FABRICSUMMARY != "1")
                    $('a.FABRICSUMMARY').hide();
                else {
                    ShowF = 1;
                    $('a.FABRICSUMMARY').show();
                }

                if (this.ARefresh != "1") {
                    $('a.ARefresh').hide();
                    SecondCol += 1;
                }
                else {
                    ShowS = 1;
                    $('a.ARefresh').show();
                }

                if (this.SHIPPEDREMARK != "1") {
                    $('a.AShipRemark').hide();
                    SecondCol += 1;
                }
                else {
                    ShowS = 1;
                    $('a.AShipRemark').show();
                }

                if (this.ACCSUMMARY != "1")
                    $('a.ACCSUMMARY').hide();
                else {
                    $('a.ACCSUMMARY').show();
                }

                if (this.Accessory != "1") {
                    FirstCol += 1;
                    $('a.AACCESSORY').hide();
                }
                else {
                    ShowF = 1;
                    $('a.AACCESSORY').show();
                }

                if (this.Budgeting != "1") {
                    FirstCol += 1;
                    $('a.Abudgeting').hide();
                }
                else {
                    ShowF = 1;
                    $('a.Abudgeting').show();
                }

                if (this.Excel != "1") {
                    SecondCol += 1;
                    $('a.AExcel').hide();
                }
                else {
                    ShowS = 1;
                    $('a.AExcel').show();
                }

                if (this.Detail != "1") {
                    SecondCol += 1;
                    $('a.ADetail').hide();
                }
                else {
                    ShowS = 1;
                    $('a.ADetail').show();
                }

                if (this.OCRRemark != "1") {
                    SecondCol += 1;
                    $('a.AOCRRemark').hide();
                }
                else {
                    ShowS = 1;
                    $('a.AOCRRemark').show();
                }

                if (this.DebitRemark != "1") {
                    SecondCol += 6;
                    $('a.DebitRemark').hide();
                }
                else {
                    ShowS = 1;
                    $('a.DebitRemark').show();
                }

                if (this.KEYSETTING != "1") {
                    SecondCol += 6;
                    $('a.AKEYSETTING').hide();
                }
                else {
                    ShowS = 1;
                    $('a.AKEYSETTING').show();
                }

                if (FirstCol == 3)
                    jQuery("#GrdLeftOver").jqGrid('hideCol', ["Link"]);
                if (SecondCol == 5)
                    jQuery("#GrdLeftOver").jqGrid('hideCol', ["Link1"]);

                if (ShowF == 1)
                    jQuery("#GrdLeftOver").jqGrid('showCol', ["Link"]);

                if (ShowS == 1)
                    jQuery("#GrdLeftOver").jqGrid('showCol', ["Link1"]);

                jQuery("#GrdLeftOver").jqGrid('hideCol', "FabricLeftOverAmt");
                jQuery("#GrdLeftOver").jqGrid('hideCol', "AccessoryLeftOverAmt");

                if (this.FabricLeftOver == "1") {
                    jQuery("#GrdLeftOver").jqGrid('showCol', "FabricLeftOverAmt");
                }

                if (this.AccLeftOver == "1") {
                    jQuery("#GrdLeftOver").jqGrid('showCol', "AccessoryLeftOverAmt");
                }

                var Login = $("#HLoginName").val().toString().toUpperCase();

                if (Login != "AJAYGUPTA") {
                    jQuery("#GrdLeftOver").jqGrid('hideCol', "DeadStockAmount");
                    jQuery("#GrdLeftOver").jqGrid('hideCol', "FabCutAvg");
                   // $("#DDLShippedStatus").attr("disabled", "disabled");
                    $("input[name='DelExfactory']").hide();
                    $("#LblDelDate").hide();
                    $("#LblExDate").hide();
                    $("#LblMerchant").hide();
                    $("#RdMerchant").hide();
                }

                // jQuery("#GrdLeftOver").jqGrid('hideCol', ["Link", "Link1"]);
                //   jQuery("#GrdLeftOver").jqGrid('showCol', ["colModel1_name", "colModel2_name"]);

            });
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
                    BindGrid(response.d);
                else
                    alert("No record found !")

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function SaveOCRRemark() {

    var Key_Number = $("#DVOCRRemark").data('Key_Number');
    var Remark = $('#TxtOcrRemark').val();
    var LoginName = $("#HLoginName").val();


    var data = {
        Key_Number: Key_Number, Remark: Remark, LoginName: LoginName
    };

    var json_data = JSON.stringify(data);

    $.ajax({
        type: "POST",
        url: URL + "/SaveOCRRemark",
        data: json_data,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record Successfully Saved !');
                $("#DVOCRRemark").dialog('close');
                //  BindGrid(Key_Number);

                var CurrRow = $('#HRowID').val();

                $('#GrdLeftOver').jqGrid('setCell', CurrRow, 'OCR_Remark', Remark);

                return;
            }
            else {
                alert('Some error occured  please try again !');
                $("#DVOCRRemark").dialog('open');
                return;
            }

        },
        error: function () {
            alert("Failed to load Item");
        }
    });


}