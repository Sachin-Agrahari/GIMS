var URL = "TNA_MerchantStatus.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
 
    var jsonType = [{ DataID: "0", DataValue: "Un Shipped" }
             , { DataID: "1", DataValue: "Shipped" }
             , { DataID: "4", DataValue: "All" }]

    $("#ddl_Status").igCombo({
        width: 100, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonType,
        textKey: "DataValue",
        valueKey: "DataID",
    });

    jsonType = [{ DataID: "All", DataValue: "All" }
             , { DataID: "Wowen", DataValue: "Wowen" }
             , { DataID: "Knitted", DataValue: "Knitted" }]

    $("#ddl_Type").igCombo({
        width: 100, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonType,
        textKey: "DataValue",
        valueKey: "DataID",
    });

    BindBuyer();

    $(document).delegate("#ddl_Buyer", "igcomboselectionchanged", function (evt, ui) {
        var Item = $(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    });

    //$("#txtFromDate").datepicker({
    //    dateFormat: 'dd-M-yy',
    //}).datepicker();
    //$("#txtToDate").datepicker({
    //    dateFormat: 'dd-M-yy',
    //}).datepicker();  
    
});


function OnLoadCallMethod(Compcode)
{
    $("#HCompcode").val(Compcode);   
}

function GetSelectedItemfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataID + ",";
        });        
    }
    return checkedItems;
}

function CheckedAllItems(Ctrl, CtrlDDL) {
    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}

function BindBuyer() {

    var Status = GetSelectedItemfromDropDown("ddl_Status");
    var Compcode = $("#HCompcode").val()

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(Compcode), Status: JSON.stringify(Status) },
        dataType: "json",
        async: false,
        success: function (response) {            
            var sou = response.d;
            $('#ddl_Buyer').igCombo({
                dataSource: sou,
                width: 170,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:block'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"ddl_Buyer\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: true,
                    showCheckboxes: true,
                },
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
