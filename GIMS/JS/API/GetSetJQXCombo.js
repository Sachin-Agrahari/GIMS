function GetValue(Ctrl) {
    var Ret = 0;
    if ($("#" + Ctrl).jqxComboBox('getSelectedItem') != null) {
        Ret = $("#" + Ctrl).jqxComboBox('getSelectedItem').value;
    }
    return Ret;
}

function GetText(Ctrl) {

    var RetText = 0;
    if ($("#" + Ctrl).jqxComboBox('getSelectedItem') != null)
        RetText = $("#" + Ctrl).jqxComboBox('getSelectedItem').label;

    return RetText;
}

function GetInputText(Ctrl) {

    var RetText = '';
    RetText = $("#" + Ctrl + " input").val();

    return RetText;
}


function GetMultipleValue(Ctrl) {
    var items = $("#" + Ctrl).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    var checkedText = "";
    $.each(items, function (index) {
        checkedItems += this.value + ",";
        checkedText += this.label + ",";
    });

    $("#" + Ctrl).attr('title', checkedText);
    return checkedItems;

}
function GetMultipleText(Ctrl) {
    var items = $("#" + Ctrl).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    var checkedText = "";
    $.each(items, function (index) {
        checkedItems += this.value + ",";
        checkedText += this.label + ",";
    });

    $("#" + Ctrl).attr('title', checkedText);
    return checkedText;

}